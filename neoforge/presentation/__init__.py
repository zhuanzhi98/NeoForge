"""NeoForge Presentation Layer — CLI + API + Reports"""
from .cli.commands import CLI
from .api.server import create_app, get_app
from .reports import ReportGenerator, GameAnalysisReport, PipelineReport, ModReport
