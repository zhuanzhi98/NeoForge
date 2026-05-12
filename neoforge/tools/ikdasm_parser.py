"""
ikdasm 输出解析器

从 ikdasm IL 反汇编输出中提取结构化信息。
"""

import re
from typing import List, Dict, Optional, Set, Tuple
from pathlib import Path


class IkdasmParser:
    """ikdasm 输出解析器"""
    
    def __init__(self, il_output: str):
        self.raw = il_output
        self._classes: Optional[List[Dict]] = None
        self._methods: Optional[List[Dict]] = None
        self._strings: Optional[List[str]] = None
    
    @property
    def classes(self) -> List[Dict]:
        """提取所有类定义"""
        if self._classes is None:
            self._classes = self._parse_classes()
        return self._classes
    
    @property
    def class_names(self) -> List[str]:
        return [c["name"] for c in self.classes]
    
    @property
    def methods(self) -> List[Dict]:
        """提取所有方法"""
        if self._methods is None:
            self._methods = self._parse_methods()
        return self._methods
    
    @property
    def strings(self) -> List[str]:
        """提取所有字符串常量"""
        if self._strings is None:
            self._strings = self._parse_strings()
        return self._strings
    
    def _parse_classes(self) -> List[Dict]:
        classes = []
        # Match .class ... <name> where name is the last token before extends/{/end
        pattern = re.compile(
            r'^\.class\s+.*?(?:^|\s)([\w.`]+(?:/[\w.`]+)*)\s*(?:extends|\{|$)',
            re.MULTILINE
        )
        for m in pattern.finditer(self.raw):
            name = m.group(1)
            full = m.group(0)
            classes.append({
                "name": name,
                "full_match": full,
                "is_public": "public" in full,
                "is_abstract": "abstract" in full,
                "is_sealed": "sealed" in full,
            })
        return classes
    
    def _parse_methods(self) -> List[Dict]:
        methods = []
        pattern = re.compile(
            r'^\.method\s+(.*?)\s+(\S+)\(([^)]*)\)',
            re.MULTILINE
        )
        for m in pattern.finditer(self.raw):
            methods.append({
                "attrs": m.group(1).strip(),
                "name": m.group(2),
                "args": m.group(3),
            })
        return methods
    
    def _parse_strings(self) -> List[str]:
        """提取所有 ldstr 字符串"""
        strings = []
        pattern = re.compile(r'ldstr\s+"([^"]*)"')
        for m in pattern.finditer(self.raw):
            s = m.group(1)
            if len(s) >= 2:
                strings.append(s)
        return list(set(strings))
    
    def find_class(self, name: str) -> Optional[Dict]:
        """查找指定类"""
        for c in self.classes:
            if c["name"] == name or c["name"].endswith("." + name):
                return c
        return None
    
    def find_method(self, class_name: str, method_name: str) -> Optional[Dict]:
        """查找指定方法（需要类上下文）"""
        # 简化版：在类定义后的方法中搜索
        class_pattern = re.compile(
            rf'\.class\s+.*?{re.escape(class_name)}\s*$', 
            re.MULTILINE
        )
        method_pattern = re.compile(
            rf'\.method\s+.*?\s+{re.escape(method_name)}\(',
            re.MULTILINE
        )
        
        class_match = class_pattern.search(self.raw)
        if not class_match:
            return None
        
        # 在类定义后搜索方法
        after_class = self.raw[class_match.end():]
        method_match = method_pattern.search(after_class)
        if method_match:
            return {"name": method_name, "attrs": "", "args": ""}
        return None
    
    def find_key_classes(self, keywords: List[str]) -> List[str]:
        """查找包含关键词的类"""
        found = []
        for cls in self.classes:
            name = cls["name"]
            for kw in keywords:
                if kw.lower() in name.lower():
                    found.append(name)
                    break
        return found
    
    def stats(self) -> Dict:
        """统计信息"""
        return {
            "total_classes": len(self.classes),
            "total_methods": len(self.methods),
            "total_strings": len(self.strings),
        }


def parse_ikdasm_file(filepath: str) -> Optional[IkdasmParser]:
    """从文件加载并解析 ikdasm 输出"""
    path = Path(filepath)
    if not path.exists():
        return None
    with open(path, 'r', encoding='utf-8', errors='ignore') as f:
        content = f.read()
    return IkdasmParser(content)


def extract_item_ids(il_output: str) -> List[str]:
    """从 IL 输出中提取物品 ID"""
    parser = IkdasmParser(il_output)
    items = []
    for s in parser.strings:
        # 匹配 like "ItemFoodHam", "COSMETIC_*", "spawn_*"
        if re.match(r'^Item[A-Z]\w+$', s):
            items.append(s)
        elif re.match(r'^COSMETIC_\w+$', s):
            items.append(s)
        elif re.match(r'^(spawn_|give_|drop_)\w+$', s):
            items.append(s)
    return sorted(set(items))
