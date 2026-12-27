"""Build local archives only. Run build.cmd and test.cmd first."""
from hashlib import sha256
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED
import json
import re

root = Path(__file__).resolve().parent
out = root / "dist"
out.mkdir(exist_ok=True)
prefix = "SteamZhuyinKeycaps-v0.2.2-beta-"
app = root / "bin/SteamZhuyinKeycaps.exe"
assert app.read_bytes()[:2] == b"MZ"
source = ["LICENSE", "README.md", "START-HERE.txt", "SECURITY.md", "CODE_SIGNING.md", "CONTRIBUTING.md",
          "CHANGELOG.md", ".gitattributes", ".gitignore", "build.cmd", "test.cmd", "package.py"]
source += ["src/" + f + ".cs" for f in ("Overlay", "Settings", "Keyboard")]
source += ["tests/Tests.cs", "assets/icon.py", "assets/keycap.ico",
           ".github/ISSUE_TEMPLATE/bug.md", ".github/PULL_REQUEST_TEMPLATE.md",
           ".github/workflows/windows.yml"]
docs = ["docs/" + f for f in ("EN.md", "TESTING.md", "RELEASE-v0.2.2-beta.md",
                               "keyboard.png", "keyboard-comparison.png", "settings.png")]
optional = ["optional/README.md", "optional/Steam Zhuyin Keycaps/theme.json",
            "optional/Steam Zhuyin Keycaps/shared.css"]
source += docs + optional
for name in source:
    path = root / name
    assert path.is_file() and not path.is_symlink(), name
    if path.suffix in (".png", ".ico"):
        continue
    text = path.read_text(encoding="utf-8-sig")
    assert not re.search(r"(?i)[a-z]:[\\/]users[\\/]|@gmail[.]com|ghp_[a-zA-Z0-9]+", text), name
    if path.suffix == ".md":
        for dest in re.findall(r"\]\(([^)]+)\)", text):
            if "://" not in dest:
                assert (path.parent / dest).resolve().relative_to(root).as_posix() in source, dest
assert "shared.css" in json.loads((root / optional[1]).read_text())["inject"]
assert (root / optional[2]).read_text(encoding="utf-8-sig").count('content: "') == 41
checks = []
def pack(kind, files):
    path = out / (prefix + kind + ".zip")
    with ZipFile(path, "w", ZIP_DEFLATED) as z:
        for src, dest in files:
            z.write(root / src, dest)
    with ZipFile(path) as z:
        assert z.testzip() is None
        assert len(z.namelist()) == len(set(z.namelist()))
        print(kind, len(z.namelist()))
    checks.append(path)

pack("Source", [(n, "SteamZhuyinKeycaps/" + n) for n in source])
portable = ["START-HERE.txt", "LICENSE", "README.md", "SECURITY.md", "CODE_SIGNING.md", "CONTRIBUTING.md",
            "CHANGELOG.md", "optional/README.md"] + docs
pack("Windows", [("bin/" + app.name, app.name)] + [(n,n) for n in portable])
pack("Optional-CSS", [(n,n[len("optional/"):]) for n in optional] + [("LICENSE","LICENSE")])
(out / "SHA256SUMS.txt").write_text("".join(
    sha256(f.read_bytes()).hexdigest() + "  " + f.name + "\n" for f in checks + [app]), encoding="ascii")
