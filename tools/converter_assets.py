#!/usr/bin/env python3
"""Otimiza texturas (WebP) e trilhas/sons (MP3) para a recomp web, com deduplicacao."""
import os, json, hashlib, subprocess, shutil
from concurrent.futures import ThreadPoolExecutor
from PIL import Image

BASE = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
ASSETS = os.path.join(BASE, 'extraido/unity-project/ExportedProject/Assets')
OUT = os.path.join(BASE, 'recomp')
data = json.load(open(os.path.join(OUT, 'data/jogo.json')))

def sha(p):
    h = hashlib.sha1()
    with open(p, 'rb') as f:
        for chunk in iter(lambda: f.read(1<<20), b''):
            h.update(chunk)
    return h.hexdigest()[:16]

os.makedirs(os.path.join(OUT,'assets/texturas'), exist_ok=True)
os.makedirs(os.path.join(OUT,'assets/audio'), exist_ok=True)

# texturas
tex_map = {}
jobs = {}
for guid, rel in data['textures'].items():
    src = os.path.join(ASSETS, rel)
    if not os.path.exists(src):
        continue
    digest = sha(src)
    name = digest + '.webp'
    tex_map[guid] = 'assets/texturas/' + name
    jobs[name] = src

def convert_tex(item):
    name, src = item
    dst = os.path.join(OUT, 'assets/texturas', name)
    if os.path.exists(dst):
        return
    im = Image.open(src)
    im = im.convert('RGBA')
    # reduz apenas texturas muito grandes (tela do jogo e 16:9 ~1280px)
    if max(im.size) > 1600:
        im.thumbnail((1600,1600), Image.LANCZOS)
    im.save(dst, 'WEBP', quality=84, method=4)

with ThreadPoolExecutor(max_workers=8) as ex:
    list(ex.map(convert_tex, jobs.items()))
print('texturas unicas', len(jobs))

# audio -> mp3
audio_map = {}
ajobs = {}
for guid, rel in data['audio'].items():
    src = os.path.join(ASSETS, rel)
    if not os.path.exists(src):
        continue
    digest = sha(src)
    name = digest + '.mp3'
    audio_map[guid] = 'assets/audio/' + name
    ajobs[name] = (src, rel)

def convert_audio(item):
    name, (src, rel) = item
    dst = os.path.join(OUT, 'assets/audio', name)
    if os.path.exists(dst):
        return
    subprocess.run(['ffmpeg','-v','error','-y','-i',src,'-codec:a','libmp3lame','-q:a','4',dst], check=True)

with ThreadPoolExecutor(max_workers=8) as ex:
    list(ex.map(convert_audio, ajobs.items()))
print('audios unicos', len(ajobs))

# fonte + icone
shutil.copyfile(os.path.join(ASSETS,'Font/SF Slapstick Comic.ttf'),
                os.path.join(OUT,'assets/fonte.ttf'))
icon_src = os.path.join(BASE,'extraido/xapk/icon.png')
if os.path.exists(icon_src):
    shutil.copyfile(icon_src, os.path.join(OUT,'assets/icone.png'))

json.dump({'textures': tex_map, 'audio': audio_map},
          open(os.path.join(OUT,'data/assets.json'),'w'))
def size(p):
    return sum(os.path.getsize(os.path.join(r,f)) for r,_,fs in os.walk(p) for f in fs)
print('texturas MB', round(size(os.path.join(OUT,'assets/texturas'))/1e6,1))
print('audio MB', round(size(os.path.join(OUT,'assets/audio'))/1e6,1))
