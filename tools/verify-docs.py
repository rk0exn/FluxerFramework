"""Check the complete Markdown/image migration without accessing external sites."""
from pathlib import Path
import hashlib
import json
import re
import sys
from urllib.parse import unquote, urlsplit
import xml.etree.ElementTree as ET

root = Path(__file__).resolve().parents[1]
excluded = {".git", "artifacts", "bin", "obj", "node_modules", "_site"}
markdown = sorted(p for p in root.rglob("*.md") if not excluded.intersection(p.relative_to(root).parts))
errors = []

baseline = json.loads((root / "tools/baseline/upstream-doc-resources.json").read_text(encoding="utf-8"))
if (baseline.get("schemaVersion"), baseline.get("baselineVersion"), baseline.get("baselineSourceCommit")) != (
    1, "3.20.2", "be2c8de62d27e38c4e886c209eb1fd9fe4fca1f4"
):
    raise SystemExit("Unsupported documentation baseline manifest.")
legacy_images = baseline["images"]
for entry in legacy_images:
    current = root / entry["path"]
    if current.is_file() and hashlib.sha256(current.read_bytes()).hexdigest() == entry["sha256"]:
        errors.append(f"Unchanged inherited image: {entry['path']}")

for entry in baseline["markdown"]:
    current = root / entry["targetPath"]
    if not current.is_file():
        errors.append(f"Missing rewritten Markdown: {entry['sourcePath']}")
        continue
    new = current.read_text(encoding="utf-8-sig")
    if hashlib.sha256(new.replace("\r\n", "\n").encode("utf-8")).hexdigest() == entry["normalizedUtf8Sha256"]:
        errors.append(f"Unchanged inherited Markdown: {entry['sourcePath']}")
    expected_uids = set(entry["expectedUids"])
    actual_uids = {s.strip().strip("\"'") for s in re.findall(r"(?m)^uid:\s*(.+)$", new)}
    if expected_uids - actual_uids:
        errors.append(f"Missing document UID in {current.relative_to(root)}: {expected_uids - actual_uids}")

for path in markdown:
    text = path.read_text(encoding="utf-8-sig")
    prose = re.sub(r"(?ms)^\s*(`{3,}|~{3,}).*?^\s*\1\s*$", "", text)
    prose = re.sub(r"`[^`\n]+`", "", prose)
    targets = re.findall(r"!?\[[^\]\n]*\]\(([^)\n]+)\)", prose)
    targets += re.findall(r"<(?:img|a)\b[^>]*\b(?:src|href)=[\"']([^\"']+)", prose, re.I)
    for target in targets:
        target = target.strip()
        if target.startswith("<"):
            target = target[1:target.find(">")]
        else:
            target = re.sub(r'\s+["\'].*$', "", target)
        parsed = urlsplit(target)
        if parsed.scheme or target.startswith(("#", "//")) or not parsed.path:
            continue
        relative = unquote(parsed.path)
        linked = root / relative.lstrip("/") if relative.startswith("/") else path.parent / relative
        if not linked.exists():
            errors.append(f"Broken local link: {path.relative_to(root)} -> {target}")

images = [p for base in (root / "docs", root / "assets") for p in base.rglob("*") if p.is_file() and p.suffix.lower() in {".png", ".svg", ".jpg", ".jpeg", ".gif", ".ico", ".webp", ".ai"}]
for image in images:
    if image.suffix.lower() == ".svg":
        try:
            ET.parse(image)
        except ET.ParseError as error:
            errors.append(f"Invalid SVG {image.relative_to(root)}: {error}")

result = {"markdown": len(markdown), "legacyImagesReplaced": len(legacy_images), "currentImages": len(images), "baselineSourceCommit": baseline["baselineSourceCommit"], "errors": sorted(set(errors))}
destination = root / "artifacts/validation/docs.json"
destination.parent.mkdir(parents=True, exist_ok=True)
destination.write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding="utf-8")
print(json.dumps(result, ensure_ascii=False, indent=2))
sys.exit(bool(errors))
