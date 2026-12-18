from pathlib import Path
from PIL import Image, ImageDraw, ImageFilter, ImageEnhance
import math, random
import numpy as np

out = Path(r"F:\Project\OtherProject\TestDemo\Assets\Textures\BlenderTree")
out.mkdir(parents=True, exist_ok=True)

def tileable_noise(size, cells):
    rng = np.random.default_rng(2017)
    small = rng.random((cells, cells, 3)).astype(np.float32)
    img = Image.fromarray((small * 255).astype("uint8"), "RGB")
    img = img.resize((size, size), Image.BICUBIC)
    img = img.filter(ImageFilter.GaussianBlur(size / cells * 0.16))
    return np.asarray(img).astype(np.float32) / 255.0

def make_bark():
    size = 2048
    random.seed(2017)
    base = np.zeros((size, size, 3), dtype=np.float32)
    layers = [(16, 0.65, (0.22, 0.13, 0.08)), (48, 0.30, (0.32, 0.20, 0.11)), (96, 0.16, (0.49, 0.32, 0.18))]
    for cells, strength, color in layers:
        noise = tileable_noise(size, cells)
        luminance = noise.mean(axis=2, keepdims=True) - 0.5
        tint = np.array(color, dtype=np.float32)
        base += luminance * strength * tint

    # Vertical bark fissures and warm ridges.
    vertical = tileable_noise(size, 32).mean(axis=2)
    vertical_img = Image.fromarray((vertical * 255).astype("uint8"), "L").filter(ImageFilter.GaussianBlur(4))
    vertical = np.asarray(vertical_img).astype(np.float32) / 255.0
    base *= 0.68 + vertical[..., None] * 0.72

    # Fine grain.
    rng = np.random.default_rng(2022)
    grain = rng.normal(0, 0.023, (size, size, 1)).astype(np.float32)
    base += grain
    base = np.clip(base, 0, 1)
    img = Image.fromarray((base * 255).astype("uint8"), "RGB")
    img = img.filter(ImageFilter.UnsharpMask(radius=3, percent=75, threshold=2))
    img.save(out / "TreeBark_High_2K.png", "PNG")

def leaf_shape_points(size):
    cx, cy = size * 0.5, size * 0.5
    height = size * 0.86
    width = size * 0.42
    points=[]
    steps=180
    for i in range(steps):
        t = i / (steps - 1)
        ang = math.pi * t
        x = cx + math.sin(ang) * width * (0.42 + 0.58 * math.sin(ang * 0.5))
        y = cy - math.cos(ang) * height * 0.5
        points.append((x, y))
    return points

def make_leaf():
    size=2048
    random.seed(2017)
    alpha = Image.new("L",(size,size),0)
    mask_draw=ImageDraw.Draw(alpha)
    mask_draw.polygon(leaf_shape_points(size), fill=255)
    alpha = alpha.filter(ImageFilter.GaussianBlur(1.2))

    # Layered green base color inside the alpha silhouette.
    color = Image.new("RGB",(size,size),(20,48,22))
    draw = ImageDraw.Draw(color)
    # Soft upper-light and lower-shadow patches.
    draw.ellipse((size*.24,size*.10,size*.92,size*.58), fill=(76,153,66))
    draw.ellipse((size*.16,size*.45,size*.74,size*.90), fill=(28,69,30))
    color = color.filter(ImageFilter.GaussianBlur(140))

    # Fine chromatic leaf texture clipped to the leaf alpha.
    noise_img = Image.effect_noise((size,size), 38).convert("RGB")
    noise_img = noise_img.filter(ImageFilter.GaussianBlur(1.0))
    color = Image.blend(color, noise_img, 0.14)
    color = ImageEnhance.Contrast(color).enhance(1.22)
    color = ImageEnhance.Color(color).enhance(1.12)

    draw = ImageDraw.Draw(color)
    # Central vein.
    draw.line((size*.50,size*.10,size*.50,size*.92), fill=(29,65,30), width=18)
    # Side veins.
    for i in range(11):
        y = size*(0.17 + i*0.065)
        spread = size*(0.16 + i*0.018)
        draw.line((size*.50,y,size*.50+spread,y+size*.085), fill=(38,82,35), width=max(5,17-i))
        draw.line((size*.50,y,size*.50-spread,y+size*.085), fill=(38,82,35), width=max(5,17-i))
    color = color.filter(ImageFilter.GaussianBlur(0.8))

    rgba = color.convert("RGBA")
    rgba.putalpha(alpha)
    rgba.save(out / "TreeLeaf_High_2K.png", "PNG")

make_bark()
make_leaf()
print("FALLBACK_TEXTURES_OK")
