#!/usr/bin/env python3
"""Offline preflight checks for the STRIKORA Unity cloud build."""
from pathlib import Path
import json
import re
import sys

ROOT = Path(__file__).resolve().parents[2]
PROJECT = ROOT / "Unity"
errors = []
warnings = []

def require(path, label=None):
    p = ROOT / path
    if not p.is_file():
        errors.append(f"MISSING: {label or path}")
    return p

manifest = require("Unity/Packages/manifest.json")
version = require("Unity/ProjectSettings/ProjectVersion.txt")
builder = require("Unity/Assets/Editor/StrikoraBuildAutomation.cs")
scene_builder = require("Unity/Assets/Editor/StrikoraArenaSceneBuilder.cs")
workflow = require(".github/workflows/strikora-native-build.yml")

if manifest:
    try:
        data = json.loads(manifest.read_text(encoding="utf-8"))
        if not isinstance(data.get("dependencies"), dict):
            errors.append("Unity package manifest has no dependencies object.")
    except Exception as exc:
        errors.append(f"Invalid Unity/Packages/manifest.json: {exc}")

if version:
    version_text = version.read_text(encoding="utf-8")
    match = re.search(r"m_EditorVersion:\\s*(.+)", version_text)
    if not match:
        errors.append("Unity editor version is not declared.")
    elif match.group(1).strip() != "6000.0.65f1":
        warnings.append("Unity editor version differs from the workflow's pinned version.")

if builder:
    src = builder.read_text(encoding="utf-8")
    for token in ("BuildFromCI", "STRIKORA_BUILD_TARGET", "STRIKORA_BUILD_OUTPUT",
                  "StrikoraArenaSceneBuilder.GenerateBoth", "BuildPipeline.BuildPlayer"):
        if token not in src:
            errors.append(f"Build entry point is missing {token}.")

if scene_builder:
    src = scene_builder.read_text(encoding="utf-8")
    for token in ("GenerateBoth", "STRIKORA_Football", "STRIKORA_Basketball"):
        if token not in src:
            errors.append(f"Arena scene builder is missing {token}.")

if workflow:
    src = workflow.read_text(encoding="utf-8")
    for token in ("workflow_dispatch", "UNITY_LICENSE", "UNITY_EMAIL",
                  "UNITY_PASSWORD", "game-ci/unity-builder@v4",
                  "Strikora.Editor.StrikoraBuildAutomation.BuildFromCI"):
        if token not in src:
            errors.append(f"Native build workflow is missing {token}.")

for scene in (
    "Unity/Assets/STRIKORA/Scenes/STRIKORA_Football.unity",
    "Unity/Assets/STRIKORA/Scenes/STRIKORA_Basketball.unity",
):
    if not (ROOT / scene).is_file():
        warnings.append(f"Scene will be generated in Unity during CI: {scene}")

for folder in ("Unity/Assets", "Unity/ProjectSettings", "Unity/Packages"):
    if not (ROOT / folder).is_dir():
        errors.append(f"Unity project folder missing: {folder}")

# Do not claim production-ready human characters unless valid source assets exist.
prefab_root = PROJECT / "Assets"
human_prefabs = list(prefab_root.rglob("*.prefab")) if prefab_root.exists() else []
if not human_prefabs:
    warnings.append("No athlete prefab assets found in the repository; realistic human characters and animations are still a release blocker.")

print("STRIKORA CLOUD PREFLIGHT")
print(f"Repository root: {ROOT}")
print(f"Unity project: {PROJECT}")
print(f"Required file checks: {'OK' if not errors else 'FAILED'}")
for item in warnings:
    print(f"WARNING: {item}")
for item in errors:
    print(f"ERROR: {item}")
if errors:
    sys.exit(1)
print("Preflight passed. This does NOT replace Unity compilation or device testing.")
