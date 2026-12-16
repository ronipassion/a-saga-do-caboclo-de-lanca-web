#!/usr/bin/env python3
"""Gera recomp/js/tabela-scripts.js a partir do codigo decompilado:
sequencia de acoes (esperar/ativar/desativar/destruir/instanciar/trocar cena)
de cada script simples, na ordem em que aparecem no fonte."""
import os, re, json, glob
BASE = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
CODE = os.path.join(BASE, 'extraido/codigo')
data = json.load(open(os.path.join(BASE, 'recomp/data/jogo.json')))
scene_scripts = set()
for scene in list(data['scenes'].values()) + [p['objects'] for p in data['prefabs'].values()]:
    for o in scene:
        for c in o['comps']:
            if c['t'] == 'mono':
                scene_scripts.add(c['script'])
def norm(s): return re.sub(r'[^a-z0-9]', '', s.lower())
by_norm = {norm(s): s for s in scene_scripts}

EXCLUDE = {'bts','bts1','bts2','bts3','pause','ScoreMoeda','ScoreMoeda1','ScoreMoeda2',
 'MenuLevelLockChip','pegandoCAJU','Enemy1Fire','Enemy1Fire1','Enemy1Fire2',
 'MasterSpawnScript','Trilha','DestroyTrilha','DestroyTrilha1','DestroyTrilha2',
 'DestroyTrilha3','mapa1','municawo','zigzag','Enemy1LaserMov','Enemy1LaserMov1',
 'timer','timer1','changee','AiZ','waitaiz','adrenalina-da-gordinha',
 'carangaaparece','carangaaparece1','carangaaparece2','carangaaparece3'}

ACTION_RE = re.compile(r'''
    WaitForSeconds\((?P<wait>[\d.]+)f?\)
  | (?P<field>\w+)(?:\.gameObject)?\.active\s*=\s*(?P<act>true|false)
  | (?P<field2>\w+)\.SetActive\((?:value:\s*)?(?P<act2>true|false)\)
  | Object\.Destroy\((?P<destroy>[\w.]+)\)
  | Object\.Instantiate\((?P<inst>\w+)
  | (?:Application\.LoadLevel|SceneManager\.LoadScene)\("(?P<scene>[^"]+)"\)
  | PlayerPrefs\.SetInt\("(?P<pref>[^"]+)",\s*(?P<prefv>-?\d+)\)
  | (?P<compfield>\w+)\.GetComponent<(?P<comp>\w+)>\(\)\.enabled\s*=\s*(?P<compact>true|false)
  | GetComponent<(?P<comp2>\w+)>\(\)\.enabled\s*=\s*(?P<compact2>true|false)
''', re.X)

def _repeat(src):
    # corrotina disparada de dentro de Update/FixedUpdate = repeticao continua
    for m in re.finditer(r'void (?:FixedUpdate|Update)\s*\(\)\s*\{(.*?)\n\t\}', src, re.S):
        if 'StartCoroutine' in m.group(1) or 'dbug()' in m.group(1):
            return True
    return False

table = {}
for folder in ['Assembly-UnityScript', 'Assembly-CSharp']:
    for path in sorted(glob.glob(os.path.join(CODE, folder, '*.cs'))):
        name = os.path.basename(path)[:-3]
        if name in EXCLUDE or name.startswith('AP') or name.startswith('ETC'):
            continue
        scene_name = by_norm.get(norm(name))
        if not scene_name:
            continue
        src = open(path, encoding='utf-8', errors='ignore').read()
        # gatilho
        if 'OnTriggerEnter2D' in src: trigger = 'trigger'
        elif 'OnTriggerStay2D' in src: trigger = 'triggerStay'
        elif 'OnCollisionEnter2D' in src: trigger = 'collision'
        elif 'OnSelect' in src: trigger = 'select'
        elif _repeat(src): trigger = 'repeat'
        else: trigger = 'start'
        actions = []
        for m in ACTION_RE.finditer(src):
            d = m.groupdict()
            if d['wait'] is not None: actions.append(['wait', float(d['wait'])])
            elif d['field']: actions.append(['active', d['field'], d['act'] == 'true'])
            elif d['field2']: actions.append(['active', d['field2'], d['act2'] == 'true'])
            elif d['destroy']: actions.append(['destroy', d['destroy'].split('.')[-1]])
            elif d['inst']: actions.append(['instantiate', d['inst']])
            elif d['scene']: actions.append(['scene', d['scene']])
            elif d['pref']: actions.append(['pref', d['pref'], int(d['prefv'])])
            elif d['comp']: actions.append(['compEnabled', d['compfield'], d['comp'], d['compact'] == 'true'])
            elif d['comp2']: actions.append(['compEnabled', None, d['comp2'], d['compact2'] == 'true'])
        # remove waits iniciais duplicados de corrotinas aninhadas nao; mantem ordem
        if actions:
            table[scene_name] = {'trigger': trigger, 'actions': actions}

out = os.path.join(BASE, 'recomp/js/tabela-scripts.js')
with open(out, 'w') as f:
    f.write("'use strict';\n/* Gerado por tools/gerar_tabela_scripts.py a partir do codigo decompilado. */\n")
    f.write('window.TabelaScripts = ' + json.dumps(table, ensure_ascii=False, separators=(',', ':')) + ';\n')
print(len(table), 'scripts na tabela')
for k in sorted(table)[:20]: print(k, table[k])
