"""
NeoForge 报告生成系统

生成格式化的分析报告:
- Markdown 报告
- JSON 摘要
- HTML 仪表板
- 终端表格
"""

from __future__ import annotations
from dataclasses import dataclass, field
from datetime import datetime
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple
import json


@dataclass
class ReportSection:
    """报告章节"""
    title: str
    content: str = ""
    subsections: List[ReportSection] = field(default_factory=list)
    metadata: Dict[str, Any] = field(default_factory=dict)
    
    def add_subsection(self, title: str, content: str = "") -> ReportSection:
        sub = ReportSection(title=title, content=content)
        self.subsections.append(sub)
        return sub


class ReportGenerator:
    """报告生成器"""
    
    def __init__(self, title: str = "NeoForge Report"):
        self.title = title
        self.sections: List[ReportSection] = []
        self.metadata: Dict[str, Any] = {
            "generator": "NeoForge",
            "version": "1.0.0",
            "generated_at": datetime.utcnow().isoformat(),
        }
    
    def add_section(self, title: str, content: str = "") -> ReportSection:
        section = ReportSection(title=title, content=content)
        self.sections.append(section)
        return section
    
    def to_markdown(self) -> str:
        """生成 Markdown 报告"""
        lines = [
            f"# {self.title}",
            "",
            f"> Generated: {self.metadata['generated_at']}",
            f"> Generator: {self.metadata['generator']} v{self.metadata['version']}",
            "",
            "---",
            "",
        ]
        
        for section in self.sections:
            self._render_section_md(section, lines, level=2)
        
        return "\n".join(lines)
    
    def _render_section_md(self, section: ReportSection, lines: List[str], level: int):
        prefix = "#" * min(level, 6)
        lines.append(f"{prefix} {section.title}")
        lines.append("")
        
        if section.content:
            lines.append(section.content)
            lines.append("")
        
        if section.metadata:
            for key, value in section.metadata.items():
                lines.append(f"- **{key}**: {value}")
            lines.append("")
        
        for sub in section.subsections:
            self._render_section_md(sub, lines, level + 1)
    
    def to_json(self) -> str:
        """生成 JSON 报告"""
        def section_to_dict(section: ReportSection) -> Dict:
            return {
                "title": section.title,
                "content": section.content,
                "metadata": section.metadata,
                "subsections": [section_to_dict(s) for s in section.subsections],
            }
        
        return json.dumps({
            "title": self.title,
            "metadata": self.metadata,
            "sections": [section_to_dict(s) for s in self.sections],
        }, indent=2, ensure_ascii=False)
    
    def to_html(self) -> str:
        """生成 HTML 报告"""
        html = [
            '<!DOCTYPE html>',
            '<html lang="zh">',
            '<head>',
            '<meta charset="UTF-8">',
            f'<title>{self.title}</title>',
            '<style>',
            '  body { font-family: -apple-system, sans-serif; max-width: 900px; margin: 0 auto; padding: 20px; background: #1a1a2e; color: #eee; }',
            '  h1 { color: #00d4ff; border-bottom: 2px solid #333; padding-bottom: 10px; }',
            '  h2 { color: #7cff6b; margin-top: 30px; }',
            '  h3 { color: #ffb86c; }',
            '  .meta { color: #888; font-size: 0.9em; }',
            '  table { border-collapse: collapse; width: 100%; margin: 15px 0; }',
            '  th { background: #16213e; color: #00d4ff; padding: 10px; text-align: left; }',
            '  td { padding: 8px 10px; border-bottom: 1px solid #333; }',
            '  tr:hover { background: #16213e; }',
            '  .badge { display: inline-block; padding: 3px 8px; border-radius: 4px; font-size: 0.8em; }',
            '  .badge-success { background: #2d6a4f; color: #7cff6b; }',
            '  .badge-warning { background: #6b5e00; color: #ffd60a; }',
            '  .badge-error { background: #6b2020; color: #ff6b6b; }',
            '  pre { background: #0d1117; padding: 15px; border-radius: 8px; overflow-x: auto; }',
            '  code { color: #7cff6b; }',
            '</style>',
            '</head>',
            '<body>',
            f'<h1>{self.title}</h1>',
            f'<p class="meta">Generated: {self.metadata["generated_at"]} | v{self.metadata["version"]}</p>',
        ]
        
        for section in self.sections:
            self._render_section_html(section, html, level=2)
        
        html.append('</body></html>')
        return "\n".join(html)
    
    def _render_section_html(self, section: ReportSection, lines: List[str], level: int):
        tag = f"h{min(level, 6)}"
        lines.append(f'<{tag}>{section.title}</{tag}>')
        
        if section.content:
            lines.append(f'<p>{section.content}</p>')
        
        if section.metadata:
            lines.append('<table>')
            for key, value in section.metadata.items():
                lines.append(f'<tr><td><strong>{key}</strong></td><td>{value}</td></tr>')
            lines.append('</table>')
        
        for sub in section.subsections:
            self._render_section_html(sub, lines, level + 1)
    
    def to_terminal_table(self) -> str:
        """生成终端表格"""
        width = 60
        lines = [
            "=" * width,
            f"  {self.title}",
            "=" * width,
            f"  Generated: {self.metadata['generated_at']}",
            "-" * width,
        ]
        
        for section in self.sections:
            lines.append(f"\n  ▸ {section.title}")
            if section.content:
                for line in section.content.split('\n')[:5]:
                    lines.append(f"    {line}")
            if section.metadata:
                for k, v in section.metadata.items():
                    lines.append(f"    {k}: {v}")
        
        lines.append("\n" + "=" * width)
        return "\n".join(lines)
    
    def save(self, output_path: str, format: str = "md"):
        """保存报告"""
        path = Path(output_path)
        path.parent.mkdir(parents=True, exist_ok=True)
        
        formatters = {
            "md": self.to_markdown,
            "json": self.to_json,
            "html": self.to_html,
            "txt": self.to_terminal_table,
        }
        
        formatter = formatters.get(format, self.to_markdown)
        path.write_text(formatter(), encoding='utf-8')
        return str(path)


class GameAnalysisReport:
    """游戏分析专用报告"""
    
    @staticmethod
    def generate(game_info: Dict[str, Any]) -> ReportGenerator:
        report = ReportGenerator(f"Game Analysis: {game_info.get('name', 'Unknown')}")
        
        # 引擎信息
        engine = report.add_section("Engine Detection")
        engine.metadata = {
            "Family": game_info.get("engine_family", "Unknown"),
            "Variant": game_info.get("engine_variant", "N/A"),
            "Confidence": f"{game_info.get('engine_confidence', 0):.0%}",
            ".NET Version": game_info.get("dotnet_version", "N/A"),
        }
        
        # 类分析
        classes = report.add_section("Code Analysis")
        classes.metadata = {
            "Total Classes": game_info.get("total_classes", 0),
            "Total Methods": game_info.get("total_methods", 0),
            "Key Classes": ", ".join(game_info.get("key_classes", [])[:10]),
        }
        
        # 物品
        items = game_info.get("item_ids", [])
        if items:
            item_section = report.add_section("Items & Props")
            item_section.content = f"Found {len(items)} items:\n" + \
                "\n".join(f"- {i}" for i in items[:20])
        
        # 注入点
        injection = report.add_section("Injection Targets")
        for pt in game_info.get("injection_points", []):
            sub = injection.add_subsection(
                f"{pt.get('class', '?')}.{pt.get('method', '?')}"
            )
            sub.metadata = {
                "Strategy": pt.get("strategy", "N/A"),
                "Priority": pt.get("priority", 0),
            }
        
        return report


class PipelineReport:
    """Pipeline 执行报告"""
    
    @staticmethod
    def generate(pipeline_data: Dict[str, Any]) -> ReportGenerator:
        report = ReportGenerator(f"Pipeline: {pipeline_data.get('game', 'Unknown')}")
        
        summary = report.add_section("Summary")
        summary.metadata = {
            "Status": pipeline_data.get("status", "unknown"),
            "Progress": pipeline_data.get("progress", "0%"),
            "Duration": pipeline_data.get("duration", "0s"),
        }
        
        steps = report.add_section("Steps")
        for step_info in pipeline_data.get("steps", []):
            sub = steps.add_subsection(step_info.get("name", "Unknown"))
            sub.metadata = {
                "Agent": step_info.get("agent", ""),
                "Status": step_info.get("status", ""),
                "Duration": f"{step_info.get('duration_ms', 0):.0f}ms",
            }
            if step_info.get("error"):
                sub.content = f"Error: {step_info['error']}"
        
        return report


class ModReport:
    """Mod 报告"""
    
    @staticmethod
    def generate(mod_info: Dict[str, Any]) -> ReportGenerator:
        report = ReportGenerator(f"Mod: {mod_info.get('name', 'Unknown')}")
        
        info = report.add_section("Information")
        info.metadata = {
            "Version": mod_info.get("version", "1.0.0"),
            "Type": mod_info.get("mod_type", "unknown"),
            "Status": mod_info.get("build_status", "pending"),
            "Verified": mod_info.get("verify_status", "pending"),
        }
        
        features = mod_info.get("features", [])
        if features:
            feat_section = report.add_section("Features")
            for f in features:
                if isinstance(f, dict):
                    feat_section.add_subsection(
                        f.get("name", f.get("key", "?")),
                        f"Hotkey: {f.get('hotkey', 'N/A')}"
                    )
        
        return report
