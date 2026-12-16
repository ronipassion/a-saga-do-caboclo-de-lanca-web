#!/usr/bin/env python3
"""Converte o projeto Unity exportado (AssetRipper) para dados JSON da recomp web."""
import os, sys, json, re, hashlib, shutil
sys.path.insert(0, os.path.dirname(__file__))
from unity_yaml import parse_unity_yaml, guid_map

BASE = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
ASSETS = os.path.join(BASE, 'extraido/unity-project/ExportedProject/Assets')
OUT = os.path.join(BASE, 'recomp')
GM = guid_map(ASSETS)          # guid -> caminho relativo em Assets
GUID_BY_PATH = {v: k for k, v in GM.items()}

SORTING = {3167744283:0, 603989623:1, 1727794997:2, 1853827359:3, 83033729:4, 0:5, 1345553663:6, 2313139789:7,
           -1127223013:0, -1981827507:7}  # ids com sinal (int32)
UI_CLASSES = {-765806418:'Image', 708705254:'Text', 1392445389:'Button', -619905303:'EventSystem',
              1077351063:'StandaloneInputModule', 1301386320:'GraphicRaycaster', 1980459831:'CanvasScaler',
              1997211142:'TouchInputModule'}

def r3(x):
    return round(float(x), 4) if isinstance(x, (int, float)) else x

def conv(v):
    """Converte valor YAML: referencias viram {'$g':guid} (asset) ou {'$i':fileID} (cena)."""
    if isinstance(v, dict):
        if 'fileID' in v and set(v.keys()) <= {'fileID','guid','type'}:
            if v['fileID'] == 0:
                return None
            if v.get('guid'):
                return {'$g': v['guid']}
            return {'$i': v['fileID']}
        return {k: conv(x) for k, x in v.items() if k not in ('serializedVersion',)}
    if isinstance(v, list):
        return [conv(x) for x in v]
    if isinstance(v, float):
        return r3(v)
    return v

def script_name(mb):
    s = mb.get('m_Script') or {}
    path = GM.get(s.get('guid'))
    if path:
        return os.path.splitext(os.path.basename(path))[0]
    return 'UI:' + UI_CLASSES.get(s.get('fileID'), str(s.get('fileID')))

def convert_scene(path):
    docs = parse_unity_yaml(path)
    by_id = {d['fileID']: d for d in docs}
    # transform -> gameobject, pai/filhos
    objects = {}
    for d in docs:
        if d['class'] == 1:
            go = d['data']['GameObject']
            objects[d['fileID']] = {
                'id': d['fileID'], 'name': go.get('m_Name') or '', 'tag': go.get('m_TagString') or 'Untagged',
                'layer': go.get('m_Layer', 0), 'active': bool(go.get('m_IsActive', 1)),
                'parent': None, 'pos': [0,0,0], 'rot': 0, 'scale': [1,1,1], 'rect': None, 'comps': [],
                '_comp_ids': [c['component']['fileID'] for c in go.get('m_Component') or []],
            }
    comp_owner = {}
    for oid, o in objects.items():
        for cid in o['_comp_ids']:
            comp_owner[cid] = oid
    for d in docs:
        cls, data = d['class'], d['data']
        if not isinstance(data, dict) or not data:
            continue
        root = next(iter(data.values())) if len(data) == 1 else None
        if root is None or not isinstance(root, dict):
            continue
        owner = comp_owner.get(d['fileID'])
        if cls in (4, 224):  # Transform / RectTransform
            if owner is None: continue
            o = objects[owner]
            o['tid'] = d['fileID']
            p = root.get('m_LocalPosition') or {}
            o['pos'] = [r3(p.get('x',0)), r3(p.get('y',0)), r3(p.get('z',0))]
            s = root.get('m_LocalScale') or {}
            o['scale'] = [r3(s.get('x',1)), r3(s.get('y',1)), r3(s.get('z',1))]
            q = root.get('m_LocalRotation') or {}
            # rotacao em Z a partir do quaternion (jogo 2D)
            import math
            o['rot'] = r3(math.degrees(2 * math.atan2(q.get('z',0), q.get('w',1))) if q else 0)
            father = (root.get('m_Father') or {}).get('fileID', 0)
            o['parent'] = comp_owner.get(father)
            if cls == 224:
                o['rect'] = {
                    'anchorMin': conv(root.get('m_AnchorMin')), 'anchorMax': conv(root.get('m_AnchorMax')),
                    'anchoredPos': conv(root.get('m_AnchoredPosition')), 'sizeDelta': conv(root.get('m_SizeDelta')),
                    'pivot': conv(root.get('m_Pivot')),
                }
            continue
        if owner is None:
            continue
        o = objects[owner]
        if cls == 212:  # SpriteRenderer
            c = root.get('m_Color') or {}
            o['comps'].append({'t':'sprite','id':d['fileID'],'enabled':bool(root.get('m_Enabled',1)),
                'sprite': conv(root.get('m_Sprite')), 'color':[r3(c.get(k,1)) for k in 'rgba'],
                'sort': SORTING.get(root.get('m_SortingLayerID',0), 5), 'order': root.get('m_SortingOrder',0),
                'flipX': bool(root.get('m_FlipX')), 'flipY': bool(root.get('m_FlipY'))})
        elif cls == 95:  # Animator
            o['comps'].append({'t':'animator','id':d['fileID'],'enabled':bool(root.get('m_Enabled',1)),
                'controller': conv(root.get('m_Controller')), 'speed': r3(root.get('m_Speed',1))})
        elif cls == 82:  # AudioSource
            o['comps'].append({'t':'audio','id':d['fileID'],'enabled':bool(root.get('m_Enabled',1)),
                'clip': conv(root.get('m_audioClip')), 'playOnAwake': bool(root.get('m_PlayOnAwake')),
                'loop': bool(root.get('m_Loop')), 'volume': r3(root.get('m_Volume',1)), 'pitch': r3(root.get('m_Pitch',1))})
        elif cls == 61:  # BoxCollider2D
            o['comps'].append({'t':'box','id':d['fileID'],'enabled':bool(root.get('m_Enabled',1)),
                'trigger': bool(root.get('m_IsTrigger')), 'offset': conv(root.get('m_Offset')), 'size': conv(root.get('m_Size'))})
        elif cls == 58:  # CircleCollider2D
            o['comps'].append({'t':'circle','id':d['fileID'],'enabled':bool(root.get('m_Enabled',1)),
                'trigger': bool(root.get('m_IsTrigger')), 'offset': conv(root.get('m_Offset')), 'radius': r3(root.get('m_Radius',0.5))})
        elif cls == 60:  # PolygonCollider2D
            pts = []
            for path_ in (root.get('m_Points') or {}).get('m_Paths') or root.get('m_Paths') or []:
                pts.append([[r3(p['x']), r3(p['y'])] for p in path_])
            o['comps'].append({'t':'poly','id':d['fileID'],'enabled':bool(root.get('m_Enabled',1)),
                'trigger': bool(root.get('m_IsTrigger')), 'offset': conv(root.get('m_Offset')), 'paths': pts})
        elif cls == 50:  # Rigidbody2D
            o['comps'].append({'t':'rb','id':d['fileID'],'gravity': r3(root.get('m_GravityScale',1)),
                'kinematic': bool(root.get('m_IsKinematic')), 'constraints': root.get('m_Constraints',0),
                'mass': r3(root.get('m_Mass',1))})
        elif cls == 20:  # Camera
            o['comps'].append({'t':'camera','id':d['fileID'],'enabled':bool(root.get('m_Enabled',1)),
                'ortho': bool(root.get('orthographic')), 'size': r3(root.get('orthographic size',5)),
                'depth': r3(root.get('m_Depth',0)), 'bg': conv(root.get('m_BackGroundColor')),
                'clear': root.get('m_ClearFlags',1), 'fov': r3(root.get('field of view',60))})
        elif cls == 223:  # Canvas
            o['comps'].append({'t':'canvas','id':d['fileID'],'enabled':bool(root.get('m_Enabled',1)),
                'mode': root.get('m_RenderMode',0), 'order': root.get('m_SortingOrder',0),
                'camera': conv(root.get('m_Camera')), 'plane': r3(root.get('m_PlaneDistance',100))})
        elif cls == 114:  # MonoBehaviour
            fields = {k: conv(v) for k, v in root.items()
                      if k not in ('m_ObjectHideFlags','m_PrefabParentObject','m_PrefabInternal','m_GameObject',
                                   'm_Enabled','m_EditorHideFlags','m_Script','m_Name','m_EditorClassIdentifier')}
            o['comps'].append({'t':'mono','id':d['fileID'],'enabled':bool(root.get('m_Enabled',1)),
                'script': script_name(root), 'fields': fields})
        elif cls == 96:  # TrailRenderer
            o['comps'].append({'t':'trail','id':d['fileID'],'enabled':bool(root.get('m_Enabled',1)),
                'time': r3(root.get('m_Time',1)), 'startWidth': r3(root.get('m_StartWidth',1)),
                'endWidth': r3(root.get('m_EndWidth',0))})
    for o in objects.values():
        o.pop('_comp_ids', None)
    return list(objects.values())

def main():
    os.makedirs(os.path.join(OUT,'data'), exist_ok=True)
    # --- sprites + texturas
    sprites = {}
    textures = {}   # guid -> arquivo png
    for guid, rel in GM.items():
        if rel.startswith('Texture2D/') and rel.lower().endswith(('.png','.jpg')):
            textures[guid] = rel
    for guid, rel in GM.items():
        if rel.startswith('Sprite/') and rel.endswith('.asset'):
            docs = parse_unity_yaml(os.path.join(ASSETS, rel))
            sp = docs[0]['data']['Sprite']
            rect = sp.get('m_Rect') or {}
            tex = (sp.get('m_RD') or {}).get('texture') or {}
            sprites[guid] = {
                'name': sp.get('m_Name'), 'tex': tex.get('guid'),
                'rect': [r3(rect.get('x',0)), r3(rect.get('y',0)), r3(rect.get('width',0)), r3(rect.get('height',0))],
                'pivot': [r3((sp.get('m_Pivot') or {}).get('x',.5)), r3((sp.get('m_Pivot') or {}).get('y',.5))],
                'ppu': r3(sp.get('m_PixelsToUnits',100)),
                'border': conv(sp.get('m_Border')),
            }
    # --- audio
    audio = {g: rel for g, rel in GM.items() if rel.startswith('AudioClip/')}
    # --- animation clips
    clips = {}
    for guid, rel in GM.items():
        if rel.startswith('AnimationClip/') and rel.endswith('.anim'):
            d = parse_unity_yaml(os.path.join(ASSETS, rel))[0]['data']['AnimationClip']
            curves = []
            dur = 0
            for c in d.get('m_PPtrCurves') or []:
                keys = [[r3(k['time']), (k['value'] or {}).get('guid')] for k in c.get('curve') or []]
                if keys: dur = max(dur, keys[-1][0])
                curves.append({'kind':'sprite','path':c.get('path') or '','keys':keys})
            for c in d.get('m_FloatCurves') or []:
                keys = [[r3(k['time']), r3(k['value'])] for k in c.get('curve',{}).get('m_Curve') or []]
                if keys: dur = max(dur, keys[-1][0])
                curves.append({'kind':'float','path':c.get('path') or '','class':c.get('classID'),
                               'attr':c.get('attribute'),'keys':keys})
            for kind, field in (('pos','m_PositionCurves'),('scale','m_ScaleCurves'),('euler','m_EulerCurves')):
                for c in d.get(field) or []:
                    keys = []
                    for k in c.get('curve',{}).get('m_Curve') or []:
                        v = k['value']; keys.append([r3(k['time']), r3(v.get('x',0)), r3(v.get('y',0)), r3(v.get('z',0))])
                    if keys: dur = max(dur, keys[-1][0])
                    curves.append({'kind':kind,'path':c.get('path') or '','keys':keys})
            events = [{'time':r3(e.get('time',0)),'fn':e.get('functionName')} for e in d.get('m_Events') or []]
            settings = d.get('m_AnimationClipSettings') or {}
            clips[guid] = {'name': d.get('m_Name'), 'dur': r3(settings.get('m_StopTime') or dur),
                           'loop': bool(settings.get('m_LoopTime')), 'curves': curves, 'events': events}
    # --- animator controllers
    controllers = {}
    for guid, rel in GM.items():
        if rel.startswith('AnimatorController/') and rel.endswith('.controller'):
            docs = parse_unity_yaml(os.path.join(ASSETS, rel))
            states = {}; default = None; name = None; params = []
            state_by_id = {}
            for doc in docs:
                if doc['class'] == 91:
                    c = doc['data']['AnimatorController']; name = c.get('m_Name')
                    params = [{'name':p.get('m_Name'),'type':p.get('m_Type')} for p in c.get('m_AnimatorParameters') or []]
                elif doc['class'] == 1102:
                    st = doc['data']['AnimatorState']
                    motion = st.get('m_Motion') or {}
                    entry = {'clip': motion.get('guid'), 'speed': r3(st.get('m_Speed',1)), 'transitions': []}
                    for tr in st.get('m_Transitions') or []:
                        entry['transitions'].append(conv(tr))
                    states[st.get('m_Name')] = entry
                    state_by_id[doc['fileID']] = st.get('m_Name')
                elif doc['class'] == 1107:
                    sm = doc['data']['AnimatorStateMachine']
                    ds = (sm.get('m_DefaultState') or {}).get('fileID')
                    if ds: default = ds  # resolve depois
            if isinstance(default, int):
                default = state_by_id.get(default)
            # transicoes: destino fileID -> nome do estado
            for entry in states.values():
                for tr in entry['transitions']:
                    dst = (tr.get('m_DstState') or {})
                    if isinstance(dst, dict) and '$i' in dst:
                        tr['dst'] = state_by_id.get(dst['$i'])
            controllers[guid] = {'name': name, 'default': default, 'states': states, 'params': params}
    # --- cenas (ordem do BuildSettings)
    scene_order = ['cenaobb','logos','logos2','logos3','menu','loadingmapa','mapa','casa','loading',
        'nazare1','nazare2','nazare3','nazare4','loadingbosspapa','nazareluta','loading 4','caruaru',
        'loading 1','olinda1','olinda2','olinda3','loadingbossboneco','olindaluta','loading 2',
        'noronha1','noronha2','noronha3','noronha4','noronha5','loadingbosscaldo','noronhaluta',
        'loading 3','recife1','recife2','recife3','loading 5','recife4','loadingbosscabula',
        'recifeluta','final','creditos']
    scenes = {}
    for name in scene_order:
        p = os.path.join(ASSETS, 'caboclo/assets/Cenas', name + '.unity')
        if os.path.exists(p):
            scenes[name] = convert_scene(p)
            print(name, len(scenes[name]), 'objetos')
    # --- prefabs
    prefabs = {}
    for guid, rel in GM.items():
        if rel.endswith('.prefab'):
            prefabs[guid] = {'name': os.path.splitext(os.path.basename(rel))[0],
                             'objects': convert_scene(os.path.join(ASSETS, rel))}
    data = {'sceneOrder': scene_order, 'scenes': scenes, 'prefabs': prefabs,
            'sprites': sprites, 'textures': textures, 'audio': audio,
            'clips': clips, 'controllers': controllers}
    with open(os.path.join(OUT,'data','jogo.json'),'w',encoding='utf-8') as f:
        json.dump(data, f, ensure_ascii=False, separators=(',',':'))
    print('sprites',len(sprites),'texturas',len(textures),'audio',len(audio),
          'clips',len(clips),'controllers',len(controllers),'prefabs',len(prefabs))
    print('jogo.json MB', round(os.path.getsize(os.path.join(OUT,'data','jogo.json'))/1e6,2))

if __name__ == '__main__':
    main()
