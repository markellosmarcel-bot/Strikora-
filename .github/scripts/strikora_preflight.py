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
workflow = require(".github/workflows/strikora-native-build.yml")

if manifest:
    try:
        data = json.loads(manifest.read_text(encoding="utf-8"))
        if not isinstance(data.get("dependencies"), dict):
            errors.append("Unity package manifest has no dependencies object.")
    except Exception as exc:
        errors.append(f"Invalid Unity/Packages/manifest.json: {exc}")

if version:
    text = version.read_text(encoding="utf-8")
    if "m_EditorVersion: 6000.0.65f1" not in text:
        warnings.append("Unity editor version differs from the workflow's pinned version.")

if builder:
    src = builder.read_text(encoding="utf-8")
    for token in ("BuildFromCI", "STRIKORA_BUILD_TARGET", "STRIKORA_BUILD_OUTPUT"):
        if token not in src:
            errors.append(f"Build entry point is missing {token}.")

if workflow:
    src = workflow.read_text(encoding="utf-8")
    for token in ("workflow_dispatch", "UNITY_LICENSE", "game-ci/unity-builder@v4"):
        if token not in src:
            errors.append(f"Native build workflow is missing {token}.")

for scene in (
    "Unity/Assets/STRIKORA/Scenes/STRIKORA_Football.unity",
    "Unity/Assets/STRIKORA/Scenes/STRIKORA_Basketball.unity",
):
    if not (ROOT / scene).is_file():
        warnings.append(f"Scene will need to be generated in Unity during CI: {scene}")

for folder in ("Unity/Assets", "Unity/ProjectSettings", "Unity/Packages"):
    if not (ROOT / folder).is_dir():
        errors.append(f"Unity project folder missing: {folder}")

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
