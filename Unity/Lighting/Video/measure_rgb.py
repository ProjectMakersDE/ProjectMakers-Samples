"""Install Pillow, then run this file next to the URP and HDRP folders."""
from pathlib import Path
from PIL import Image, ImageStat

for pipeline in ("URP", "HDRP"):
    for index in range(4):
        path = Path(__file__).parent / pipeline / "Results" / f"test{index}.png"
        if not path.exists():
            print(f"Capture {path} first")
            continue
        x, y = ((390 if index < 2 else 860), 320) if pipeline == "URP" else (450, 590)
        with Image.open(path) as image:
            assert image.size == (1280, 720)
            patch = image.convert("RGB").crop((x, y, x + 32, y + 32))
            rgb = ImageStat.Stat(patch).mean
            print(pipeline, index, x, y, " ".join(f"{v:.1f}" for v in rgb))
