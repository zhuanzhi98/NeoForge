"""NeoForge Infrastructure Adapters"""
from .tools import IkdasmAdapter, StringsAdapter, CecilAdapter, adapters
from .codegen import ModFeaturesGenerator, CppTrainerGenerator
from .fingerprints import FingerprintMatcher, FINGERPRINT_DATABASE
from .analyzer import GameAnalyzer, PatternMatcher
from .scaffolder import ProjectScaffolder
from .unity_il2cpp import Il2CppGameAdapter, GlobalMetadataParser
from .ipc import NamedPipeIPC, PipeServer, PipeClient
