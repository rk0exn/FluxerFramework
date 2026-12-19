"""Compile pinned upstream samples using the local packages. Never execute sample code."""

import argparse
from pathlib import Path
import re
import subprocess
import uuid
import xml.etree.ElementTree as ET

BASELINE = "be2c8de62d27e38c4e886c209eb1fd9fe4fca1f4"
ROOT = Path(__file__).resolve().parents[1]
USING = re.compile(rb"(?m)^(\xef\xbb\xbf)?([ \t]*(?:global[ \t]+)?using[ \t]+)Discord(?=[.;])")


def git(*args):
    return subprocess.check_output(["git", *args], cwd=ROOT)


def package(name):
    return re.sub(r"^Discord\.Net(?=\.|$)", "FluxerFramework", name).replace(".Websocket", ".WebSocket")


def prepare_project(data, version):
    project = ET.fromstring(data)
    project.find("./PropertyGroup/TargetFramework").text = "net10.0"
    for item in project.iter("ProjectReference"):
        name = Path(item.attrib["Include"].replace("\\", "/")).stem
        if not name.startswith("Discord.Net."):
            raise ValueError(f"Unexpected project dependency {name}")
        item.tag = "PackageReference"
        item.attrib["Include"] = name
    for item in project.iter("PackageReference"):
        name = item.attrib["Include"]
        if name == "Discord.Net" or name.startswith("Discord.Net."):
            item.attrib.update(Include=package(name), Version=f"[{version}]")
    return ET.tostring(project, encoding="utf-8", xml_declaration=True)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--version", default="1.0.2")
    parser.add_argument("--packages", default="artifacts/packages/FluxerFramework")
    args = parser.parse_args()
    packages = (ROOT / args.packages).resolve()
    if not (packages / f"FluxerFramework.{args.version}.nupkg").is_file():
        parser.error("Run tools/pack.ps1 before compiling the samples.")
    work = ROOT / "artifacts" / "validation" / ("source-migration-" + uuid.uuid4().hex[:10])
    work.mkdir(parents=True)
    config = ET.Element("configuration")
    sources = ET.SubElement(config, "packageSources")
    ET.SubElement(sources, "clear")
    ET.SubElement(sources, "add", key="local", value=str(packages))
    ET.SubElement(sources, "add", key="nuget.org", value="https://api.nuget.org/v3/index.json")
    mapping = ET.SubElement(config, "packageSourceMapping")
    local = ET.SubElement(mapping, "packageSource", key="local")
    for pattern in ("FluxerFramework", "FluxerFramework.*"):
        ET.SubElement(local, "package", pattern=pattern)
    ET.SubElement(ET.SubElement(mapping, "packageSource", key="nuget.org"), "package", pattern="*")
    ET.ElementTree(config).write(work / "NuGet.Config", encoding="utf-8", xml_declaration=True)

    solution = ET.Element("Solution")
    projects, files, edits = [], 0, 0
    for path in git("ls-tree", "-r", "--name-only", BASELINE, "samples").decode().splitlines():
        target = work / path
        if target.suffix not in {".cs", ".csproj", ".resx"}:
            continue
        data = git("show", f"{BASELINE}:{path}")
        if target.suffix == ".cs":
            data, count = USING.subn(rb"\1\2Fluxer", data)
            edits += count
            files += 1
        if target.suffix == ".csproj":
            data = prepare_project(data, args.version)
            projects.append(path)
            folder = ET.SubElement(solution, "Folder", Name=f"/{target.parent.name}/")
            ET.SubElement(folder, "Project", Path=path)
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_bytes(data)
    if len(projects) != 9 or edits == 0:
        raise RuntimeError("Incomplete upstream sample inventory")
    ET.ElementTree(solution).write(work / "Migration.slnx", encoding="utf-8")
    print(f"Baseline {BASELINE}, {len(projects)} projects, {files} C# files, {edits} using replacements.", flush=True)
    print(f"Workspace {work}", flush=True)
    subprocess.run(["dotnet", "build", "Migration.slnx", "-c", "Release", "--nologo",
                    f"-p:RestorePackagesPath={work / 'cache'}"], cwd=work, check=True)
    print("All upstream samples compiled. No sample code was executed.")


if __name__ == "__main__":
    main()
