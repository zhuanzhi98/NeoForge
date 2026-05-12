# NeoForge

> **AI 驱动的 Godot .NET / Unity IL2CPP 游戏 Mod 工业化平台**

6 个 AI Agent × 6 步长链推理流水线，将游戏 Mod 开发从"手工数天"压缩为"AI 分钟级"。

---

## 架构

```
[1.源码考古师] → [2.逻辑分析官] → [3.IL织入者] → [4.Trainer工匠] → [5.质检守卫] → [6.交付专员]
  引擎识别         IL/C#反编译       Cecil注入        Mod代码生成       注入验证         安装部署
```

## 支持的引擎

| 引擎 | 状态 | Mod 方式 |
|------|------|----------|
| **Godot 4 .NET** | ✅ 完整支持 | Cecil IL 织入 + 纯反射 ModFeatures |
| Unity IL2CPP | 📋 规划中 | Native Injection |
| Godot 3 C# | 📋 规划中 | Mono.Cecil |

## 快速开始

```bash
# 安装
cd /data/neoforge
pip install -r requirements.txt

# 扫描游戏引擎
python -m neoforge scan "C:/Games/Pratfall"

# 完整流水线
python -m neoforge run "C:/Games/Pratfall"

# 仅 IL 注入
python -m neoforge inject "C:/Games/Pratfall/data/game.dll"
```

## 项目结构

```
neoforge/
├── core/           # Agent 基类 · Pipeline 编排 · 共享上下文
│   ├── agent_base.py
│   ├── context.py
│   └── pipeline.py
├── agents/         # 6 个专业 Agent
│   ├── fingerprinter.py    # 引擎识别
│   ├── decompiler.py       # IL/C# 反编译
│   ├── il_weaver.py        # Cecil IL 织入
│   ├── trainer_builder.py  # 训练器生成
│   ├── validator.py        # 质检
│   └── deliverer.py        # 交付
├── engines/        # 引擎适配层
│   └── engine_registry.py  # Godot .NET / Unity IL2CPP
├── tools/          # 工具链
│   └── ikdasm_parser.py    # ikdasm 输出解析
├── templates/      # 代码模板
└── tests/          # 测试
```

## 核心技术

### Cecil IL 织入（Route A-Plus-Embedded）

- 克隆 `ModFeatures` 类型到游戏 DLL
- 在 `LifecycleManager._Process` IL_0000 插入 `call ModFeatures.OnFrame()`
- 零外部依赖 · 零文件 I/O · 120 帧延迟初始化
- 纯 System.Reflection + GetAsyncKeyState

### 引擎指纹识别

自动识别 Godot .NET / Unity IL2CPP / Unity Mono / UE4 / RE Engine

### 反编译分析

ikdasm IL 反汇编 → 类/方法/字段提取 → 注入点识别 → 道具 ID 提取

---

**Made with NeoForge AI Lab**
