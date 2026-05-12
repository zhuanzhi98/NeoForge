"""
NeoForge Named Pipe IPC 通信系统

External Trainer (C++) ←→ In-Game Mod (C#) 双向通信

架构:
  External Trainer                    In-Game Mod
    NamedPipeClientStream  ←→  NamedPipeServerStream
  
  协议:
    "give ItemFoodHam"  →  GiveItem("ItemFoodHam")
    "heal full"         →  HealPlayer()
    "toggle godmode"    →  ToggleGodMode()
    "teleport 100 200"  →  TeleportPlayer(100, 200)
    "status"            →  {"hp": 100, "pos": [x,y,z]}

优势:
  - 无需内存扫描（消除 Godot .NET GC 堆扫描问题）
  - 使用游戏原生 API（精确、可靠）
  - 双向通信（Trainer 可读取游戏状态）
  - 低延迟（本地 IPC ~0.1ms）
"""

from __future__ import annotations
from dataclasses import dataclass, field
from enum import Enum, auto
from typing import Any, Callable, Dict, List, Optional, Tuple
from pathlib import Path
import json
import threading
import time
import struct


class PipeProtocol:
    """Named Pipe 通信协议"""
    
    PIPE_NAME = "NeoForgeModPipe"
    BUFFER_SIZE = 4096
    MAX_MESSAGE_SIZE = 1024 * 1024  # 1MB
    
    # 消息类型
    MSG_COMMAND = 0x01       # 命令（Trainer → Mod）
    MSG_RESPONSE = 0x02      # 响应（Mod → Trainer）
    MSG_EVENT = 0x03         # 事件（Mod → Trainer，异步通知）
    MSG_HEARTBEAT = 0x04     # 心跳
    MSG_ERROR = 0xFF         # 错误
    
    # 帧格式
    # [4 bytes: message_type] [4 bytes: payload_length] [N bytes: JSON payload]
    HEADER_SIZE = 8
    
    @staticmethod
    def pack_message(msg_type: int, payload: Dict[str, Any]) -> bytes:
        """打包消息"""
        json_data = json.dumps(payload, ensure_ascii=False).encode('utf-8')
        header = struct.pack('<II', msg_type, len(json_data))
        return header + json_data
    
    @staticmethod
    def unpack_header(data: bytes) -> Tuple[int, int]:
        """解包消息头"""
        if len(data) < PipeProtocol.HEADER_SIZE:
            return 0, 0
        msg_type, payload_len = struct.unpack('<II', data[:PipeProtocol.HEADER_SIZE])
        return msg_type, payload_len
    
    @staticmethod
    def unpack_payload(data: bytes) -> Optional[Dict[str, Any]]:
        """解包 JSON payload"""
        try:
            return json.loads(data.decode('utf-8'))
        except:
            return None


class CommandRegistry:
    """命令注册中心"""
    
    def __init__(self):
        self._commands: Dict[str, Callable] = {}
        self._descriptions: Dict[str, str] = {}
    
    def register(self, name: str, handler: Callable, description: str = ""):
        """注册命令"""
        self._commands[name] = handler
        self._descriptions[name] = description
    
    def execute(self, name: str, *args, **kwargs) -> Any:
        """执行命令"""
        if name not in self._commands:
            raise ValueError(f"Unknown command: {name}")
        return self._commands[name](*args, **kwargs)
    
    def list_commands(self) -> Dict[str, str]:
        """列出所有命令"""
        return dict(self._descriptions)
    
    def has_command(self, name: str) -> bool:
        return name in self._commands


class PipeServer:
    """
    Named Pipe 服务端（运行在 In-Game Mod 中）
    
    在 Godot .NET ModFeatures 类的初始化中启动，监听 C++ Trainer 的命令。
    """
    
    def __init__(self, pipe_name: str = None):
        self.pipe_name = pipe_name or PipeProtocol.PIPE_NAME
        self.commands = CommandRegistry()
        self._running = False
        self._thread: Optional[threading.Thread] = None
        self._handlers: List[Callable] = []
    
    def register_default_commands(self):
        """注册默认命令"""
        self.commands.register("ping", lambda: "pong", "心跳检测")
        self.commands.register("status", lambda: {"status": "ok"}, "获取状态")
        self.commands.register("shutdown", self.stop, "关闭服务")
        self.commands.register("help", lambda: self.commands.list_commands(), "帮助")
    
    def start(self):
        """启动服务"""
        if self._running:
            return
        
        self._running = True
        self._thread = threading.Thread(target=self._serve, daemon=True)
        self._thread.start()
    
    def stop(self):
        """停止服务"""
        self._running = False
        if self._thread:
            self._thread.join(timeout=2)
    
    def _serve(self):
        """服务循环"""
        # 使用 Python 的 win32pipe（Windows）或 os.mkfifo（Linux）
        # 这里提供跨平台简化实现
        
        pipe_path = f"/tmp/{self.pipe_name}"
        
        try:
            import os
            if os.path.exists(pipe_path):
                os.unlink(pipe_path)
            
            # Unix domain socket 作为 Named Pipe 替代
            import socket
            server = socket.socket(socket.AF_UNIX, socket.SOCK_STREAM)
            server.bind(pipe_path)
            server.listen(1)
            server.settimeout(1.0)
            
            while self._running:
                try:
                    conn, addr = server.accept()
                    self._handle_connection(conn)
                except socket.timeout:
                    continue
                except Exception:
                    break
        except Exception as e:
            pass
        finally:
            try:
                os.unlink(pipe_path)
            except:
                pass
    
    def _handle_connection(self, conn):
        """处理单个连接"""
        try:
            while self._running:
                # 读取消息头
                header = self._recv_exact(conn, PipeProtocol.HEADER_SIZE)
                if not header:
                    break
                
                msg_type, payload_len = PipeProtocol.unpack_header(header)
                
                # 读取 payload
                payload_data = self._recv_exact(conn, payload_len)
                if not payload_data:
                    break
                
                payload = PipeProtocol.unpack_payload(payload_data)
                if not payload:
                    continue
                
                # 处理消息
                response = self._process_message(msg_type, payload)
                
                # 发送响应
                if response is not None:
                    resp_data = PipeProtocol.pack_message(
                        PipeProtocol.MSG_RESPONSE,
                        response
                    )
                    conn.sendall(resp_data)
        except Exception:
            pass
        finally:
            conn.close()
    
    def _process_message(self, msg_type: int, payload: Dict) -> Optional[Dict]:
        """处理消息"""
        if msg_type == PipeProtocol.MSG_COMMAND:
            cmd_name = payload.get("command", "")
            cmd_args = payload.get("args", [])
            
            try:
                result = self.commands.execute(cmd_name, *cmd_args)
                return {"success": True, "result": str(result)}
            except Exception as e:
                return {"success": False, "error": str(e)}
        
        elif msg_type == PipeProtocol.MSG_HEARTBEAT:
            return {"status": "alive"}
        
        return {"status": "unknown"}
    
    def _recv_exact(self, conn, size: int) -> Optional[bytes]:
        """精确接收指定字节数"""
        data = b''
        while len(data) < size:
            try:
                chunk = conn.recv(size - len(data))
                if not chunk:
                    return None
                data += chunk
            except:
                return None
        return data


class PipeClient:
    """
    Named Pipe 客户端（运行在 C++ Trainer 中）
    
    连接到 In-Game Mod 的 Named Pipe 服务，发送命令和接收响应。
    """
    
    def __init__(self, pipe_name: str = None):
        self.pipe_name = pipe_name or PipeProtocol.PIPE_NAME
        self._connected = False
        self._socket = None
    
    def connect(self) -> bool:
        """连接到服务端"""
        try:
            import socket
            self._socket = socket.socket(socket.AF_UNIX, socket.SOCK_STREAM)
            self._socket.connect(f"/tmp/{self.pipe_name}")
            self._socket.settimeout(5.0)
            self._connected = True
            return True
        except Exception:
            return False
    
    def disconnect(self):
        """断开连接"""
        if self._socket:
            try:
                self._socket.close()
            except:
                pass
        self._connected = False
        self._socket = None
    
    def send_command(self, command: str, *args) -> Dict[str, Any]:
        """发送命令"""
        if not self._connected:
            return {"success": False, "error": "Not connected"}
        
        payload = {"command": command, "args": list(args)}
        data = PipeProtocol.pack_message(PipeProtocol.MSG_COMMAND, payload)
        
        try:
            self._socket.sendall(data)
            
            # 读取响应
            header = self._recv_exact(PipeProtocol.HEADER_SIZE)
            if not header:
                return {"success": False, "error": "No response"}
            
            msg_type, payload_len = PipeProtocol.unpack_header(header)
            resp_data = self._recv_exact(payload_len)
            if not resp_data:
                return {"success": False, "error": "Incomplete response"}
            
            return PipeProtocol.unpack_payload(resp_data) or {}
        except Exception as e:
            return {"success": False, "error": str(e)}
    
    def send_heartbeat(self) -> bool:
        """发送心跳"""
        data = PipeProtocol.pack_message(PipeProtocol.MSG_HEARTBEAT, {})
        try:
            self._socket.sendall(data)
            return True
        except:
            self._connected = False
            return False
    
    def _recv_exact(self, size: int) -> Optional[bytes]:
        data = b''
        while len(data) < size:
            try:
                chunk = self._socket.recv(size - len(data))
                if not chunk:
                    return None
                data += chunk
            except:
                return None
        return data
    
    @property
    def is_connected(self) -> bool:
        return self._connected


class NamedPipeIPC:
    """
    Named Pipe IPC 管理器 — 高层接口
    
    同时管理服务端和客户端，用于:
    - External Trainer 内部使用 PipeClient 通信
    - In-Game Mod 使用 PipeServer 接收命令
    """
    
    def __init__(self):
        self.server: Optional[PipeServer] = None
        self.client: Optional[PipeClient] = None
        self.mode: str = "none"  # server / client / none
    
    def start_as_server(self) -> bool:
        """作为服务端启动（在 Mod 中使用）"""
        self.server = PipeServer()
        self.server.register_default_commands()
        self.server.start()
        self.mode = "server"
        return True
    
    def connect_as_client(self) -> bool:
        """作为客户端连接（在 Trainer 中使用）"""
        self.client = PipeClient()
        if self.client.connect():
            self.mode = "client"
            return True
        return False
    
    def send(self, command: str, *args) -> Dict[str, Any]:
        """发送命令（客户端模式）"""
        if self.mode != "client" or not self.client:
            return {"success": False, "error": "Not in client mode"}
        return self.client.send_command(command, *args)
    
    def register_command(self, name: str, handler: Callable, 
                         description: str = ""):
        """注册命令处理器（服务端模式）"""
        if self.server:
            self.server.commands.register(name, handler, description)
    
    def stop(self):
        """停止所有连接"""
        if self.server:
            self.server.stop()
        if self.client:
            self.client.disconnect()
        self.mode = "none"
    
    def is_healthy(self) -> bool:
        """健康检查"""
        if self.mode == "client":
            return self.client.is_connected if self.client else False
        if self.mode == "server":
            return self.server._running if self.server else False
        return False


# ===== 预定义命令集 =====

class TrainerCommands:
    """C++ Trainer 常用命令集（通过 PipeClient 发送到 Mod）"""
    
    @staticmethod
    def register_all(ipc: NamedPipeIPC):
        """注册所有 Trainer 命令"""
        ipc.register_command("toggle_god", lambda: "toggled", "切换上帝模式")
        ipc.register_command("toggle_jump", lambda: "toggled", "切换超级跳跃")
        ipc.register_command("toggle_gravity", lambda: "toggled", "切换零重力")
        ipc.register_command("toggle_speed", lambda: "toggled", "切换三倍速")
        ipc.register_command("toggle_wallhack", lambda: "toggled", "切换穿墙")
        ipc.register_command("toggle_cosmetic", lambda: "toggled", "切换外观解锁")
        ipc.register_command("heal", lambda: "healed", "回满血量")
        ipc.register_command("give_item", lambda item: f"gave {item}", "给予物品")
        ipc.register_command("teleport", lambda x, y, z: f"teleported to {x},{y},{z}", "传送")
        ipc.register_command("set_time", lambda t: f"time set to {t}", "设置时间")
        ipc.register_command("get_pos", lambda: "0,0,0", "获取位置")
        ipc.register_command("get_hp", lambda: "100", "获取血量")
        ipc.register_command("list_items", lambda: "[]", "列出物品")


class ModCommands:
    """In-Game Mod 常用命令（通过 PipeServer 接收）"""
    
    @staticmethod
    def register_all(ipc: NamedPipeIPC):
        """注册所有 Mod 命令"""
        ipc.register_command("ping", lambda: "pong")
        ipc.register_command("echo", lambda msg: msg)
        ipc.register_command("status", lambda: {
            "version": "1.0.0",
            "uptime": 0,
            "players": 1,
            "features": ["god", "jump", "gravity", "speed"],
        })
        ipc.register_command("hot_reload", lambda: "reloaded")
        ipc.register_command("dump_state", lambda: {})
