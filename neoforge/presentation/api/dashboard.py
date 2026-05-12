"""
NeoForge Web Dashboard — FastAPI 扩展端点

添加更多 REST API 端点用于:
- 系统监控
- Pipeline 管理
- Mod 仓库
- 游戏分析
- 实时日志
"""

from __future__ import annotations
from typing import List, Dict, Optional, Any
from datetime import datetime
from pathlib import Path
import uuid
import asyncio

from pydantic import BaseModel, Field


# ═══════════════════════════════════════════════════════════════
# 数据模型
# ═══════════════════════════════════════════════════════════════

class SystemInfo(BaseModel):
    version: str = "1.0.0"
    python_version: str = ""
    platform: str = ""
    uptime_seconds: float = 0.0
    memory_usage_mb: float = 0.0
    disk_free_gb: float = 0.0
    cpu_usage_pct: float = 0.0
    thread_count: int = 0
    process_id: int = 0


class PipelineCreate(BaseModel):
    game_path: str
    steps: Optional[List[str]] = None
    from_step: int = 0
    dry_run: bool = False


class PipelineStatusResponse(BaseModel):
    id: str
    game: str
    status: str
    progress_pct: float = 0.0
    duration_seconds: float = 0.0
    steps: List[Dict[str, Any]] = []
    logs: List[str] = []
    created_at: Optional[str] = None
    completed_at: Optional[str] = None


class ModCreateRequest(BaseModel):
    game_name: str
    mod_type: str = "cecil_embed"
    features: List[str] = Field(default_factory=lambda: [
        "god_mode", "super_jump", "zero_gravity",
        "triple_speed", "unlock_cosmetics", "wallhack"
    ])
    version: str = "1.0.0"


class ModResponse(BaseModel):
    id: str
    name: str
    version: str
    mod_type: str
    features: int
    installed: bool
    build_status: str
    verify_status: str
    created_at: str
    installed_at: Optional[str] = None


class GameDetailResponse(BaseModel):
    id: str
    name: str
    engine_family: str
    engine_variant: Optional[str] = None
    engine_confidence: float = 0.0
    dotnet_version: Optional[str] = None
    total_classes: int = 0
    total_methods: int = 0
    key_classes: List[str] = []
    item_ids: List[str] = []
    features: List[Dict] = []
    injection_points: List[Dict] = []
    mod_count: int = 0
    created_at: str = ""
    updated_at: str = ""
    install_path: Optional[str] = None


class SearchRequest(BaseModel):
    query: str = ""
    engine_family: Optional[str] = None
    has_mods: Optional[bool] = None
    limit: int = 20


class SearchResponse(BaseModel):
    total: int
    results: List[Dict[str, Any]]


class AnalyticsSummary(BaseModel):
    total_games: int = 0
    total_mods: int = 0
    total_pipelines: int = 0
    successful_pipelines: int = 0
    failed_pipelines: int = 0
    engines_detected: Dict[str, int] = {}
    mods_by_type: Dict[str, int] = {}
    recent_activity: List[Dict] = []


class LogEntry(BaseModel):
    timestamp: str
    level: str
    agent: str
    message: str
    pipeline_id: Optional[str] = None


class LogResponse(BaseModel):
    total: int
    entries: List[LogEntry]
    has_more: bool = False


# ═══════════════════════════════════════════════════════════════
# 路由注册
# ═══════════════════════════════════════════════════════════════

def register_dashboard_routes(app):
    """注册 Dashboard 路由"""
    
    @app.get("/api/v1/system", response_model=SystemInfo, tags=["系统"])
    async def system_info():
        """系统信息"""
        import os, sys, platform, psutil
        
        process = psutil.Process()
        memory = process.memory_info()
        disk = psutil.disk_usage("/data")
        
        return SystemInfo(
            version="1.0.0",
            python_version=sys.version.split()[0],
            platform=platform.platform(),
            uptime_seconds=(datetime.utcnow() - datetime.fromtimestamp(process.create_time())).total_seconds(),
            memory_usage_mb=memory.rss / (1024 * 1024),
            disk_free_gb=disk.free / (1024 ** 3),
            cpu_usage_pct=process.cpu_percent(interval=0.1),
            thread_count=process.num_threads(),
            process_id=os.getpid(),
        )
    
    @app.get("/api/v1/games/{game_id}", response_model=GameDetailResponse, tags=["游戏"])
    async def get_game_detail(game_id: str):
        """游戏详情"""
        from ...infrastructure.persistence.store import repos
        
        game = repos.games.find_by_name(game_id)
        if not game:
            raise HTTPException(404, f"游戏未找到: {game_id}")
        
        return GameDetailResponse(
            id=str(game.id),
            name=game.name,
            engine_family=game.engine.family.value,
            engine_variant=game.engine.variant,
            engine_confidence=game.engine.confidence,
            dotnet_version=str(game.engine.dotnet.version) if game.engine.dotnet else None,
            total_classes=game.total_classes,
            total_methods=game.total_methods,
            key_classes=game.key_classes,
            item_ids=game.item_ids[:50],
            features=[{"name": f.name, "key": f.key, "hotkey": f.hotkey} 
                     for f in game.features],
            injection_points=[{
                "class": p.target_class, "method": p.target_method,
                "strategy": p.strategy, "priority": p.priority,
            } for p in game.injection_points],
            mod_count=game.mod_count,
            created_at=game.created_at.isoformat(),
            updated_at=game.updated_at.isoformat(),
            install_path=str(game.install_path) if game.install_path else None,
        )
    
    @app.post("/api/v1/games/search", response_model=SearchResponse, tags=["游戏"])
    async def search_games(request: SearchRequest):
        """搜索游戏"""
        from ...infrastructure.persistence.store import repos
        
        games = repos.games.search(request.query) if request.query else repos.games.get_all()
        
        if request.engine_family:
            from ...domain.models.entities import EngineFamily
            try:
                family = EngineFamily(request.engine_family)
                games = [g for g in games if g.engine.family == family]
            except ValueError:
                pass
        
        if request.has_mods is not None:
            if request.has_mods:
                games = [g for g in games if g.mods_installed]
            else:
                games = [g for g in games if not g.mods_installed]
        
        results = [g.summary() for g in games[:request.limit]]
        
        return SearchResponse(total=len(games), results=results)
    
    @app.get("/api/v1/analytics", response_model=AnalyticsSummary, tags=["分析"])
    async def get_analytics():
        """分析摘要"""
        from ...infrastructure.persistence.store import repos
        from ...infrastructure.monitoring.health import monitor
        from collections import Counter
        
        games = repos.games.get_all()
        mods = repos.mods.get_all()
        pipelines = repos.pipelines.get_all()
        
        engines = Counter()
        for g in games:
            if g.engine.is_identified:
                engines[g.engine.family.value] += 1
        
        mod_types = Counter()
        for m in mods:
            mod_types[m.mod_type] += 1
        
        successful = sum(1 for p in pipelines 
                        if p.status.value == "completed")
        failed = sum(1 for p in pipelines 
                    if p.status.value == "failed")
        
        recent = [
            {
                "type": "pipeline",
                "name": p.game_name,
                "status": p.status.value,
                "at": p.completed_at.isoformat() if p.completed_at else None,
            }
            for p in pipelines[-5:]
        ]
        
        return AnalyticsSummary(
            total_games=len(games),
            total_mods=len(mods),
            total_pipelines=len(pipelines),
            successful_pipelines=successful,
            failed_pipelines=failed,
            engines_detected=dict(engines),
            mods_by_type=dict(mod_types),
            recent_activity=recent,
        )
    
    @app.get("/api/v1/logs", response_model=LogResponse, tags=["日志"])
    async def get_logs(limit: int = 50, agent: Optional[str] = None,
                       level: Optional[str] = None):
        """获取日志"""
        from ...infrastructure.persistence.store import repos
        
        pipelines = repos.pipelines.find_recent(5)
        
        entries = []
        for p in pipelines:
            for log_line in p.logs:
                if agent and agent not in log_line:
                    continue
                entries.append(LogEntry(
                    timestamp=datetime.utcnow().isoformat(),
                    level="INFO",
                    agent="pipeline",
                    message=log_line,
                    pipeline_id=str(p.id.value)[:8],
                ))
        
        entries.sort(key=lambda e: e.timestamp, reverse=True)
        has_more = len(entries) > limit
        entries = entries[:limit]
        
        return LogResponse(total=len(entries), entries=entries, has_more=has_more)
    
    @app.post("/api/v1/mods/generate", response_model=ModResponse, tags=["Mod"])
    async def generate_mod(request: ModCreateRequest):
        """生成 Mod"""
        from ...infrastructure.adapters.codegen import ModFeaturesGenerator
        from ...infrastructure.persistence.store import repos
        from ...domain.models.entities import Mod
        
        gen = ModFeaturesGenerator({"game_name": request.game_name})
        code = gen.generate(request.features)
        
        mod = Mod(
            name=f"{request.game_name} Mod",
            version=request.version,
            mod_type=request.mod_type,
            features=[],
            build_status="generated",
        )
        
        output_dir = Path("/data/neoforge/output") / request.game_name
        output_dir.mkdir(parents=True, exist_ok=True)
        (output_dir / "ModFeatures.cs").write_text(code)
        
        mod.source_files = [str(output_dir / "ModFeatures.cs")]
        repos.mods.add(mod)
        
        return ModResponse(
            id=str(mod.id),
            name=mod.name,
            version=mod.version,
            mod_type=mod.mod_type,
            features=len(request.features),
            installed=mod.installed,
            build_status=mod.build_status,
            verify_status=mod.verify_status,
            created_at=mod.created_at.isoformat(),
        )
    
    @app.get("/api/v1/engines/fingerprints", tags=["引擎"])
    async def get_engine_fingerprints():
        """获取引擎指纹库"""
        from ...infrastructure.adapters.fingerprints import FINGERPRINT_DATABASE
        
        return {
            "count": len(FINGERPRINT_DATABASE),
            "fingerprints": [
                {
                    "name": fp.name,
                    "family": fp.family,
                    "variant": fp.variant,
                    "description": fp.description,
                    "examples": fp.examples,
                    "tags": fp.tags,
                }
                for fp in FINGERPRINT_DATABASE
            ]
        }
    
    @app.get("/api/v1/ws/logs")
    async def websocket_logs(websocket):
        """WebSocket 实时日志推送"""
        await websocket.accept()
        
        try:
            while True:
                from ...infrastructure.persistence.store import repos
                pipelines = repos.pipelines.find_recent(3)
                
                for p in pipelines:
                    for log in p.logs[-10:]:
                        await websocket.send_json({
                            "pipeline_id": str(p.id.value)[:8],
                            "message": log,
                            "timestamp": datetime.utcnow().isoformat(),
                        })
                
                await asyncio.sleep(1)
        except:
            pass
    
    return app
