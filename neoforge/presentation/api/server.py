"""
NeoForge REST API — FastAPI 表现层

端点:
  GET  /api/v1/health          — 健康检查
  GET  /api/v1/games           — 游戏列表
  POST /api/v1/games/scan      — 扫描游戏目录
  POST /api/v1/pipelines/run   — 运行流水线
  GET  /api/v1/pipelines/{id}  — 流水线状态
  GET  /api/v1/mods            — Mod 列表
"""

from __future__ import annotations
from typing import List, Optional, Dict, Any
from datetime import datetime
from pathlib import Path
import uuid

from pydantic import BaseModel, Field


# ═══════════════════════════════════════════════════════════════
# Pydantic 请求/响应模型
# ═══════════════════════════════════════════════════════════════

class HealthResponse(BaseModel):
    status: str = "ok"
    version: str = "1.0.0"
    uptime_seconds: float = 0.0
    timestamp: str = Field(default_factory=lambda: datetime.utcnow().isoformat())


class GameSummary(BaseModel):
    id: str
    name: str
    engine: str = "unknown"
    confidence: float = 0.0
    features: int = 0
    mods: int = 0
    path: Optional[str] = None
    
    class Config:
        from_attributes = True


class GameListResponse(BaseModel):
    total: int
    games: List[GameSummary]


class ScanRequest(BaseModel):
    path: str = Field(..., description="游戏目录路径")
    name: Optional[str] = None
    
    class Config:
        json_schema_extra = {
            "example": {"path": "C:/Games/Pratfall", "name": "Pratfall"}
        }


class ScanResponse(BaseModel):
    id: str
    name: str
    engine: str
    confidence: float
    classes: int = 0
    methods: int = 0
    items: int = 0


class PipelineRunRequest(BaseModel):
    game_path: str = Field(..., description="游戏目录")
    steps: Optional[List[str]] = None  # 指定运行的步骤（None=全部）
    from_step: int = 0
    
    class Config:
        json_schema_extra = {
            "example": {"game_path": "C:/Games/Pratfall"}
        }


class PipelineStepInfo(BaseModel):
    name: str
    agent: str
    status: str
    duration_ms: float = 0.0
    message: str = ""
    error: Optional[str] = None


class PipelineRunResponse(BaseModel):
    id: str
    game: str
    status: str
    progress: str = "0%"
    duration: str = "0.0s"
    steps: List[PipelineStepInfo] = []
    log_count: int = 0


class ModSummary(BaseModel):
    id: str
    name: str
    version: str
    mod_type: str
    features: int = 0
    installed: bool = False
    build_status: str = "pending"


class ModListResponse(BaseModel):
    total: int
    mods: List[ModSummary]


class ErrorResponse(BaseModel):
    error: str
    message: str
    details: Optional[Dict[str, Any]] = None


# ═══════════════════════════════════════════════════════════════
# FastAPI 应用
# ═══════════════════════════════════════════════════════════════

try:
    from fastapi import FastAPI, HTTPException, BackgroundTasks
    from fastapi.middleware.cors import CORSMiddleware
    from fastapi.responses import JSONResponse
    
    HAS_FASTAPI = True
except ImportError:
    HAS_FASTAPI = False


def create_app() -> "FastAPI":
    if not HAS_FASTAPI:
        raise ImportError("需要安装 fastapi: pip install fastapi uvicorn")
    
    from fastapi.staticfiles import StaticFiles
    
    app = FastAPI(
        title="NeoForge API",
        description="AI 驱动的 Godot .NET / Unity IL2CPP 游戏 Mod 工业化平台",
        version="1.0.0",
        docs_url="/api/docs",
        redoc_url="/api/redoc",
    )
    
    # Static files
    static_dir = Path(__file__).parent / "static"
    static_dir.mkdir(parents=True, exist_ok=True)
    if static_dir.exists():
        app.mount("/dashboard", StaticFiles(directory=str(static_dir), html=True), name="static")
    
    # CORS
    app.add_middleware(
        CORSMiddleware,
        allow_origins=["*"],
        allow_methods=["*"],
        allow_headers=["*"],
    )
    
    # 启动时间
    start_time = datetime.utcnow()
    
    @app.get("/api/v1/health", response_model=HealthResponse, tags=["系统"])
    async def health_check():
        """健康检查"""
        uptime = (datetime.utcnow() - start_time).total_seconds()
        return HealthResponse(uptime_seconds=uptime)
    
    @app.get("/api/v1/games", response_model=GameListResponse, tags=["游戏"])
    async def list_games():
        """获取游戏列表"""
        from ...infrastructure.persistence.store import repos
        games = repos.games.get_all()
        return GameListResponse(
            total=len(games),
            games=[
                GameSummary(
                    id=str(g.id),
                    name=g.name,
                    engine=g.engine.display_name,
                    confidence=g.engine.confidence,
                    features=g.feature_count,
                    mods=g.mod_count,
                    path=str(g.install_path) if g.install_path else None,
                )
                for g in games
            ]
        )
    
    @app.post("/api/v1/games/scan", response_model=ScanResponse, tags=["游戏"])
    async def scan_game(request: ScanRequest):
        """扫描游戏目录"""
        from ...domain.models.entities import Game
        from ...infrastructure.persistence.store import repos
        
        game_path = Path(request.path)
        if not game_path.exists():
            raise HTTPException(404, f"目录不存在: {request.path}")
        
        game = Game(
            name=request.name or game_path.name,
            install_path=game_path,
        )
        
        # 执行引擎检测（简化版）
        game.engine.family = "godot"  # 简化
        game.engine.confidence = 0.8
        
        repos.games.add(game)
        
        return ScanResponse(
            id=str(game.id),
            name=game.name,
            engine=game.engine.display_name,
            confidence=game.engine.confidence,
        )
    
    @app.post("/api/v1/pipelines/run", response_model=PipelineRunResponse, tags=["流水线"])
    async def run_pipeline(request: PipelineRunRequest, background_tasks: BackgroundTasks):
        """启动流水线（后台执行）"""
        pipeline_id = str(uuid.uuid4())[:8]
        
        # 后台任务
        async def _run():
            pass  # 实际流水线执行
        
        background_tasks.add_task(_run)
        
        return PipelineRunResponse(
            id=pipeline_id,
            game=Path(request.game_path).name,
            status="running",
            steps=[],
        )
    
    @app.get("/api/v1/pipelines/{pipeline_id}", response_model=PipelineRunResponse, tags=["流水线"])
    async def get_pipeline(pipeline_id: str):
        """获取流水线状态"""
        raise HTTPException(404, f"流水线未找到: {pipeline_id}")
    
    @app.get("/api/v1/mods", response_model=ModListResponse, tags=["Mod"])
    async def list_mods():
        """获取 Mod 列表"""
        from ...infrastructure.persistence.store import repos
        mods = repos.mods.get_all()
        return ModListResponse(
            total=len(mods),
            mods=[
                ModSummary(
                    id=str(m.id),
                    name=m.name,
                    version=m.version,
                    mod_type=m.mod_type,
                    features=len(m.features),
                    installed=m.installed,
                    build_status=m.build_status,
                )
                for m in mods
            ]
        )
    
    @app.exception_handler(HTTPException)
    async def http_exception_handler(request, exc):
        return JSONResponse(
            status_code=exc.status_code,
            content=ErrorResponse(
                error="HTTP_ERROR",
                message=str(exc.detail),
            ).model_dump(),
        )
    
    @app.exception_handler(Exception)
    async def general_exception_handler(request, exc):
        return JSONResponse(
            status_code=500,
            content=ErrorResponse(
                error="INTERNAL_ERROR",
                message=str(exc),
            ).model_dump(),
        )
    
    return app


# 应用实例（延迟创建）
_app: Optional["FastAPI"] = None

def get_app() -> "FastAPI":
    global _app
    if _app is None:
        _app = create_app()
        try:
            from .dashboard import register_dashboard_routes
            _app = register_dashboard_routes(_app)
        except ImportError:
            pass
    return _app
