'use strict';
/* Engine da recompilacao web de "A Saga do Caboclo de Lanca".
   Interpreta os dados extraidos do APK (data/jogo.json): hierarquia,
   sprites, animadores, Canvas/UI, audio, colisores e campos dos scripts.
   Os comportamentos ficam em behaviors.js + tabela-scripts.js. */

const W = 1280, H = 720;
const canvas = document.getElementById('tela');
const ctx = canvas.getContext('2d');

const game = {
  data: null, assets: null, textures: new Map(), audios: new Map(),
  scene: null, currentScene: null, objects: [], byId: new Map(),
  timers: [], time: 0, timeScale: 1, started: false, loading: false,
  controlMode: localStorage.getItem('caboclo-controles') ||
    (matchMedia('(pointer: coarse)').matches ? 'touch' : 'teclado'),
  playerBehavior: null, playerControl: true,
  prefs: {
    get(k, def) { const v = localStorage.getItem('caboclo-pref-' + k);
      return v === null ? (def || 0) : parseInt(v, 10); },
    set(k, v) { localStorage.setItem('caboclo-pref-' + k, String(v | 0)); }
  }
};
window.game = game;

/* ---------------- objetos de cena ---------------- */
let nextId = 100000000;
class Obj {
  constructor(raw, scene) {
    this.id = raw.id; this.tid = raw.tid; this.name = raw.name; this.tag = raw.tag;
    this.layer = raw.layer; this.activeSelf = raw.active;
    this.pos = {x: raw.pos[0], y: raw.pos[1], z: raw.pos[2]};
    this.rot = raw.rot || 0;
    this.scale = {x: raw.scale[0], y: raw.scale[1], z: raw.scale[2]};
    this.rect = raw.rect ? JSON.parse(JSON.stringify(raw.rect)) : null;
    this.parent = null; this.children = []; this.destroyed = false;
    this.persist = false; this.isPlayer = false; this.scene = scene;
    this.behaviors = []; this.colliders = [];
    this.sprite = null; this.animator = null; this.audio = null;
    this.canvasComp = null; this.cameraComp = null; this.image = null;
    this.text = null; this.button = null; this.rawComps = raw.comps;
    for (const c of raw.comps) this.addComp(c);
  }
  addComp(c) {
    if (c.t === 'sprite') this.sprite = {...c, color: c.color.slice(),
      spriteGuid: c.sprite && c.sprite.$g};
    else if (c.t === 'animator') this.animator = new Animator(this, c);
    else if (c.t === 'audio') this.audio = new AudioSource(this, c);
    else if (c.t === 'canvas') this.canvasComp = c;
    else if (c.t === 'camera') this.cameraComp = c;
    else if (c.t === 'box' || c.t === 'circle' || c.t === 'poly')
      this.colliders.push({...c});
    else if (c.t === 'mono') {
      // conversor YAML transformou campos chamados on/off em true/false
      const fields = JSON.parse(JSON.stringify(c.fields || {}));
      (function fixKeys(o) {
        if (!o || typeof o !== 'object') return;
        if (Array.isArray(o)) { o.forEach(fixKeys); return; }
        if ('true' in o && !('on' in o)) { o.on = o['true']; delete o['true']; }
        if ('false' in o && !('off' in o)) { o.off = o['false']; delete o['false']; }
        Object.values(o).forEach(fixKeys);
      })(fields);
      const b = {script: c.script, fields,
        enabled: c.enabled !== false, obj: this, game, state: {},
        def: window.Behaviors[c.script] || {}, started: false, id: c.id};
      this.behaviors.push(b);
      if (c.script === 'UI:Image') this.image = b;
      if (c.script === 'UI:Text') this.text = b;
      if (c.script === 'UI:Button') this.button = b;
    }
  }
  comp(name) { return this.behaviors.find(b => b.script === name) || null; }
  blobComp() { return this.behaviors.find(b => /^APSampleBlob/.test(b.script) ||
    b.script === 'APSampleCrate' || b.script === 'APSampleCrate1') || null; }
  findChild(name) {
    for (const ch of this.children) {
      if (ch.name === name) return ch;
      const r = ch.findChild(name); if (r) return r;
    }
    return null;
  }
  activeInHierarchy() {
    let o = this;
    while (o) { if (!o.activeSelf || o.destroyed) return false; o = o.parent; }
    return true;
  }
  setActive(on) {
    on = !!on;
    if (this.activeSelf === on || this.destroyed) return;
    this.activeSelf = on;
    if (on) this.onActivate(); else this.onDeactivate();
  }
  onActivate() {
    if (!this.activeInHierarchy()) return;
    startBehaviors(this);
    if (this.audio && this.audio.comp.playOnAwake && this.audio.comp.enabled)
      this.audio.play();
    if (this.animator && this.animator.enabled) this.animator.restart();
    for (const ch of this.children) if (ch.activeSelf) ch.onActivate();
  }
  onDeactivate() {
    if (this.audio) this.audio.stop();
    for (const ch of this.children) ch.onDeactivate();
  }
  setCompEnabled(name, on) {
    if (name === 'Animator') { if (this.animator) this.animator.enabled = on; return; }
    if (name === 'BoxCollider2D' || name === 'CircleCollider2D' ||
        name === 'PolygonCollider2D' || name === 'Collider2D') {
      this.setCollidersEnabled(on); return;
    }
    if (name === 'SpriteRenderer') { if (this.sprite) this.sprite.enabled = on; return; }
    if (name === 'AudioSource') { if (this.audio) { this.audio.comp.enabled = on;
      if (!on) this.audio.stop(); } return; }
    const b = this.comp(name);
    if (b) { const was = b.enabled; b.enabled = on;
      if (on && !was) { startBehavior(b); if (b.def.onEnable) b.def.onEnable(b); } }
  }
  setCollidersEnabled(on) { for (const c of this.colliders) c.enabled = on; }
  setFillAmount(v) {
    if (this.image) this.image.fields.m_FillAmount = Math.max(0, Math.min(1, v));
  }
  setText(t) { if (this.text) this.text.fields.m_Text = t; }
  worldMatrix() {
    const rad = this.rot * Math.PI / 180;
    const cos = Math.cos(rad), sin = Math.sin(rad);
    let m = [cos * this.scale.x, sin * this.scale.x,
             -sin * this.scale.y, cos * this.scale.y, this.pos.x, this.pos.y];
    if (this.parent) m = multiplyMatrix(this.parent.worldMatrix(), m);
    return m;
  }
  worldPos() { const m = this.worldMatrix(); return {x: m[4], y: m[5], z: this.pos.z}; }
  worldScale() {
    let sx = this.scale.x, sy = this.scale.y, o = this.parent;
    while (o) { sx *= o.scale.x; sy *= o.scale.y; o = o.parent; }
    return {x: sx, y: sy};
  }
  setWorldPos(x, y) {
    if (!this.parent) { this.pos.x = x; this.pos.y = y; return; }
    const pm = this.parent.worldMatrix();
    const det = pm[0] * pm[3] - pm[1] * pm[2];
    if (!det) { this.pos.x = x; this.pos.y = y; return; }
    const dx = x - pm[4], dy = y - pm[5];
    this.pos.x = (pm[3] * dx - pm[2] * dy) / det;
    this.pos.y = (-pm[1] * dx + pm[0] * dy) / det;
  }
}
function multiplyMatrix(a, b) {
  return [a[0]*b[0] + a[2]*b[1], a[1]*b[0] + a[3]*b[1],
          a[0]*b[2] + a[2]*b[3], a[1]*b[2] + a[3]*b[3],
          a[0]*b[4] + a[2]*b[5] + a[4], a[1]*b[4] + a[3]*b[5] + a[5]];
}
function startBehavior(b) {
  if (b.started || !b.enabled) return;
  b.started = true;
  if (b.def.start) { try { b.def.start(b); } catch (e) { console.warn(b.script, e); } }
}
function startBehaviors(obj) { for (const b of obj.behaviors) startBehavior(b); }

/* ---------------- audio ---------------- */
game.volume = (() => { const v = parseFloat(localStorage.getItem('caboclo-volume'));
  return isNaN(v) ? 1 : Math.max(0, Math.min(1, v)); })();
game.audioSources = new Set();
game.applyVolume = function() {
  for (const a of game.audioSources)
    if (a.el) a.el.volume = Math.max(0, Math.min(1, a.comp.volume)) * game.volume;
  const btn = document.getElementById('botao-som');
  if (btn) btn.textContent = game.volume === 0 ? '🔇' : game.volume < 0.5 ? '🔉' : '🔊';
  const slider = document.getElementById('volume-slider');
  if (slider && document.activeElement !== slider) slider.value = Math.round(game.volume * 100);
};
class AudioSource {
  constructor(obj, comp) { this.obj = obj; this.comp = comp; this.el = null; }
  play() {
    const guid = this.comp.clip && this.comp.clip.$g;
    const url = guid && game.assets.audio[guid];
    if (!url || !game.started) return;
    if (!this.el) { this.el = new Audio(url); this.el.preload = 'auto';
      game.audioSources.add(this); }
    this.el.loop = !!this.comp.loop;
    this.el.volume = Math.max(0, Math.min(1, this.comp.volume)) * game.volume;
    this.el.playbackRate = this.comp.pitch || 1;
    try { this.el.currentTime = 0; } catch (e) {}
    this.el.play().catch(() => {});
  }
  stop() { if (this.el) { this.el.pause(); } }
  get isPlaying() { return this.el && !this.el.paused; }
}

/* ---------------- animador ---------------- */
class Animator {
  constructor(obj, comp) {
    this.obj = obj; this.comp = comp; this.enabled = comp.enabled !== false;
    this.speed = comp.speed || 1; this.time = 0; this.clip = null;
    this.stateName = null; this.params = {}; this.finished = false;
    const guid = comp.controller && comp.controller.$g;
    this.controller = guid ? game.data.controllers[guid] : null;
    if (this.controller && this.controller.default)
      this.setState(this.controller.default, true);
  }
  setState(name, silent) {
    if (!this.controller) return;
    const st = this.controller.states[name];
    if (!st) return;
    this.stateName = name; this.time = 0; this.finished = false;
    this.clip = st.clip ? game.data.clips[st.clip] : null;
    this.stateSpeed = st.speed || 1;
    if (!silent) this.apply(0);
  }
  play(name) { if (this.stateName !== name || this.finished) this.setState(name); }
  restart() { this.time = 0; this.finished = false; }
  setBool(k, v) { this.params[k] = v; this.checkTransitions(); }
  setFloat(k, v) { this.params[k] = v; }
  setInt(k, v) { this.params[k] = v; this.checkTransitions(); }
  checkTransitions() {
    if (!this.controller) return;
    for (const tr of this.controller.transitions || []) {
      if (tr.from !== this.stateName && tr.from !== 'AnyState') continue;
      let ok = true;
      for (const cond of tr.conditions) {
        const v = this.params[cond.param];
        if (cond.mode === 1 && v !== true) ok = false;       // If
        else if (cond.mode === 2 && v === true) ok = false;  // IfNot
        else if (cond.mode === 6 && !(v > cond.threshold)) ok = false;
        else if (cond.mode === 7 && !(v < cond.threshold)) ok = false;
        else if (cond.mode === 8 && v !== cond.threshold) ok = false;
        else if (cond.mode === 9 && v === cond.threshold) ok = false;
      }
      if (ok && tr.to !== this.stateName) { this.setState(tr.to); return; }
    }
  }
  update(dt) {
    if (!this.enabled || !this.clip || !this.obj.activeInHierarchy()) return;
    const dur = this.clip.dur || 0;
    if (dur <= 0) { this.apply(0); return; }
    this.time += dt * this.speed * (this.stateSpeed || 1);
    if (this.time >= dur) {
      if (this.clip.loop) this.time %= dur;
      else { this.time = dur; this.finished = true; }
    }
    this.apply(this.time);
  }
  apply(t) {
    if (!this.clip) return;
    for (const curve of this.clip.curves) {
      const target = curve.path ? findByPath(this.obj, curve.path) : this.obj;
      if (!target) continue;
      if (curve.kind === 'sprite') {
        const guid = sampleSpriteCurve(curve.keys, t);
        if (guid && target.sprite) target.sprite.spriteGuid = guid;
      } else if (curve.kind === 'float') {
        const v = sampleFloatCurve(curve.keys, t);
        applyFloatCurve(target, curve, v);
      } else if (curve.kind === 'pos') {
        const v = sampleVecCurve(curve.keys, t);
        target.pos.x = v[0]; target.pos.y = v[1];
      } else if (curve.kind === 'scale') {
        const v = sampleVecCurve(curve.keys, t);
        target.scale.x = v[0]; target.scale.y = v[1];
      } else if (curve.kind === 'rot') {
        const v = sampleVecCurve(curve.keys, t);
        target.rot = v[2] || 0;
      }
    }
  }
}
function findByPath(root, path) {
  let cur = root;
  for (const part of path.split('/')) {
    cur = cur.children.find(c => c.name === part);
    if (!cur) return null;
  }
  return cur;
}
function sampleSpriteCurve(keys, t) {
  let guid = keys.length ? keys[0][1] : null;
  for (const [kt, g] of keys) { if (kt <= t + 0.0001) guid = g; else break; }
  return guid;
}
function sampleFloatCurve(keys, t) {
  if (!keys.length) return 0;
  if (t <= keys[0][0]) return keys[0][1];
  for (let i = 1; i < keys.length; i++) {
    if (t <= keys[i][0]) {
      const [t0, v0] = keys[i-1], [t1, v1] = keys[i];
      // curvas de liga/desliga (0/1) sao degrau no Unity
      if ((v0 === 0 || v0 === 1) && (v1 === 0 || v1 === 1) && t1 - t0 < 0.05) return v0;
      return v0 + (v1 - v0) * (t - t0) / Math.max(0.0001, t1 - t0);
    }
  }
  return keys[keys.length - 1][1];
}
function sampleVecCurve(keys, t) {
  if (!keys.length) return [0,0,0];
  const vec = k => Array.isArray(k[1]) ? k[1] : k.slice(1);
  if (t <= keys[0][0]) return vec(keys[0]);
  for (let i = 1; i < keys.length; i++) {
    if (t <= keys[i][0]) {
      const t0 = keys[i-1][0], t1 = keys[i][0];
      const v0 = vec(keys[i-1]), v1 = vec(keys[i]);
      const k = (t - t0) / Math.max(0.0001, t1 - t0);
      return v0.map((v, j) => v + ((v1[j] || 0) - v) * k);
    }
  }
  return vec(keys[keys.length - 1]);
}
function applyFloatCurve(target, curve, v) {
  const attr = curve.attr;
  if (attr === 'm_IsActive') { target.setActive(v > 0.5); return; }
  if (attr === 'm_Enabled') {
    if (curve.comp === 'AudioSource') {
      if (target.audio) { const was = target.audio.comp.enabled;
        target.audio.comp.enabled = v > 0.5;
        if (v > 0.5 && !was) target.audio.play();
        if (v <= 0.5) target.audio.stop(); }
    } else if (curve.comp === 'SpriteRenderer') {
      if (target.sprite) target.sprite.enabled = v > 0.5;
    } else if (/Collider/.test(curve.comp)) target.setCollidersEnabled(v > 0.5);
    else target.setCompEnabled(curve.comp, v > 0.5);
    return;
  }
  if (attr === 'm_Color.a' && target.sprite) target.sprite.color[3] = v;
  else if (attr === 'm_Color.r' && target.sprite) target.sprite.color[0] = v;
  else if (attr === 'm_Color.g' && target.sprite) target.sprite.color[1] = v;
  else if (attr === 'm_Color.b' && target.sprite) target.sprite.color[2] = v;
  else if (attr === 'm_FillAmount') target.setFillAmount(v);
  else if (attr === 'm_Radius') for (const c of target.colliders) if (c.t === 'circle') c.radius = v;
}

/* ---------------- entrada (teclado/mouse x touchscreen) ---------------- */
const input = {
  keys: new Set(), pressedKeys: new Set(),
  pointers: new Map(), mouseButtons: new Set(), pressedMouse: new Set(),
  joyX: 0, joyY: 0, touchButtons: new Set(), pressedTouch: new Set(),
  uiConsumed: false,
  pressed(code) { return this.pressedKeys.has(code); },
  axisX() {
    if (game.controlMode === 'touch') return this.joyX;
    let v = 0;
    if (this.keys.has('KeyA') || this.keys.has('ArrowLeft')) v -= 1;
    if (this.keys.has('KeyD') || this.keys.has('ArrowRight')) v += 1;
    return v;
  },
  axisY() {
    if (game.controlMode === 'touch') return this.joyY;
    let v = 0;
    if (this.keys.has('KeyW') || this.keys.has('ArrowUp')) v += 1;
    if (this.keys.has('KeyS') || this.keys.has('ArrowDown')) v -= 1;
    return v;
  },
  button(name) {
    if (game.controlMode === 'touch') return this.touchButtons.has(name);
    if (name === 'Jump') return this.keys.has('Space') || this.keys.has('KeyW') ||
      this.keys.has('ArrowUp');
    if (name === 'Fire1') return this.keys.has('KeyJ') || this.keys.has('KeyZ') ||
      (this.mouseButtons.has(0) && !this.uiConsumed);
    if (name === 'Fire3') return this.keys.has('KeyK') || this.keys.has('KeyX') ||
      this.mouseButtons.has(2);
    if (name === 'Fire2') return this.keys.has('KeyL') || this.keys.has('KeyC') ||
      this.mouseButtons.has(1);
    return false;
  },
  buttonPressed(name) {
    if (game.controlMode === 'touch') return this.pressedTouch.has(name);
    if (name === 'Jump') return this.pressedKeys.has('Space') ||
      this.pressedKeys.has('KeyW') || this.pressedKeys.has('ArrowUp');
    if (name === 'Fire1') return this.pressedKeys.has('KeyJ') ||
      this.pressedKeys.has('KeyZ') || (this.pressedMouse.has(0) && !this.uiConsumed);
    if (name === 'Fire3') return this.pressedKeys.has('KeyK') ||
      this.pressedKeys.has('KeyX') || this.pressedMouse.has(2);
    if (name === 'Fire2') return this.pressedKeys.has('KeyL') ||
      this.pressedKeys.has('KeyC') || this.pressedMouse.has(1);
    return false;
  },
  endFrame() { this.pressedKeys.clear(); this.pressedMouse.clear();
    this.pressedTouch.clear(); }
};
game.input = input;
addEventListener('keydown', e => {
  if (['Space','ArrowUp','ArrowDown','ArrowLeft','ArrowRight'].includes(e.code))
    e.preventDefault();
  if (!input.keys.has(e.code)) input.pressedKeys.add(e.code);
  input.keys.add(e.code);
});
addEventListener('keyup', e => input.keys.delete(e.code));
canvas.addEventListener('contextmenu', e => e.preventDefault());

/* ---------------- referencias, instancias, destruicao ---------------- */
game.ref = function(v) {
  if (!v || typeof v !== 'object') return null;
  if (v.$i != null) return game.byId.get(v.$i) || null;
  return null;
};
game.destroy = function(obj) {
  if (!obj || obj.destroyed) return;
  obj.destroyed = true; obj.destroyedAt = game.time;
  if (obj.audio) obj.audio.stop();
  for (const ch of obj.children.slice()) game.destroy(ch);
  if (obj.parent) {
    const i = obj.parent.children.indexOf(obj);
    if (i >= 0) obj.parent.children.splice(i, 1);
  }
  const i = game.objects.indexOf(obj);
  if (i >= 0) game.objects.splice(i, 1);
};
game.destroyByTag = function(tag, except) {
  for (const o of game.objects.slice())
    if (o.tag === tag && o !== except && !o.destroyed) game.destroy(o);
};
game.objectsWithComp = function(name) {
  return game.objects.filter(o => !o.destroyed && o.comp(name));
};
game.player = function() {
  return game.playerBehavior ? game.playerBehavior.obj : null;
};
game.registerPlayer = function(b) { game.playerBehavior = b; };
game.setPlayerControl = function(on) { game.playerControl = on; };
game.cameraObj = function() {
  return game.objects.find(o => o.cameraComp && o.cameraComp.enabled &&
    o.activeInHierarchy()) || null;
};
function cloneRawObjects(rawList, rootRawId) {
  const idMap = new Map();
  const raws = rawList.map(r => JSON.parse(JSON.stringify(r)));
  for (const r of raws) { const nid = nextId++; idMap.set(r.id, nid); r.id = nid;
    if (r.tid != null) { const ntid = nextId++; idMap.set(r.tid, ntid); r.tid = ntid; } }
  for (const r of raws) {
    if (r.parent != null && idMap.has(r.parent)) r.parent = idMap.get(r.parent);
    else if (r.id !== idMap.get(rootRawId)) r.parent = r.parent;
    for (const c of r.comps) {
      const nid = nextId++; idMap.set(c.id, nid); c.id = nid;
    }
  }
  const remap = v => {
    if (Array.isArray(v)) return v.map(remap);
    if (v && typeof v === 'object') {
      if (v.$i != null && idMap.has(v.$i)) return {$i: idMap.get(v.$i)};
      const out = {};
      for (const [k, val] of Object.entries(v)) out[k] = remap(val);
      return out;
    }
    return v;
  };
  for (const r of raws) for (const c of r.comps) {
    if (c.fields) c.fields = remap(c.fields);
    if (c.sprite) c.sprite = remap(c.sprite);
    if (c.clip) c.clip = remap(c.clip);
    if (c.controller) c.controller = remap(c.controller);
  }
  return {raws, rootId: idMap.get(rootRawId)};
}
game.instantiateRef = function(v, x, y) {
  if (!v) return null;
  let rawList, rootRawId;
  if (v.$g && game.data.prefabs[v.$g]) {
    rawList = game.data.prefabs[v.$g].objects;
    rootRawId = rawList.find(r => r.parent == null).id;
  } else if (v.$i != null) {
    const src = game.byId.get(v.$i);
    if (!src) return null;
    rawList = [];
    const collect = o => { rawList.push(serializeObj(o));
      for (const ch of o.children) collect(ch); };
    collect(src); rootRawId = src.id;
  } else return null;
  const {raws, rootId} = cloneRawObjects(rawList, rootRawId);
  const built = buildObjects(raws);
  const root = built.find(o => o.id === rootId);
  if (root) {
    root.parent = null;
    if (x != null) { root.pos.x = x; root.pos.y = y; }
    root.activeSelf = true;
    root.name += ' (Clone)';
    root.onActivate();
  }
  return root;
};
function serializeObj(o) {
  return {id: o.id, tid: o.tid, name: o.name, tag: o.tag, layer: o.layer,
    active: o.activeSelf, parent: o.parent ? o.parent.id : null,
    pos: [o.pos.x, o.pos.y, o.pos.z], rot: o.rot,
    scale: [o.scale.x, o.scale.y, o.scale.z], rect: o.rect,
    comps: JSON.parse(JSON.stringify(o.rawComps))};
}
function buildObjects(raws) {
  const objs = raws.map(r => new Obj(r, game.currentScene));
  const map = new Map(objs.map(o => [o.id, o]));
  raws.forEach((r, i) => {
    const o = objs[i];
    if (r.parent != null && map.has(r.parent)) {
      o.parent = map.get(r.parent); o.parent.children.push(o);
    }
    game.objects.push(o);
    game.byId.set(o.id, o);
    if (r.tid != null) game.byId.set(r.tid, o);
    for (const c of r.comps) game.byId.set(c.id, o);
  });
  return objs;
}

/* ---------------- temporizadores (corrotinas) ---------------- */
game.after = function(seconds, fn, owner) {
  game.timers.push({at: game.time + seconds, fn, owner, repeat: 0});
};
game.every = function(seconds, fn, owner) {
  game.timers.push({at: game.time + seconds, fn, owner, repeat: seconds});
};
function updateTimers() {
  for (const t of game.timers.slice()) {
    if (game.time < t.at) continue;
    // destruido no mesmo instante do vencimento (ex.: dois ONeOFF1 no
    // mesmo spawn, um destroi o objeto) nao cancela o outro: no Unity
    // as corrotinas vencidas rodam antes da destruicao valer
    const ownerDead = t.owner &&
      ((t.owner.destroyed && (t.owner.destroyedAt || 0) < t.at - 0.001) ||
       (!t.owner.destroyed && !t.owner.activeInHierarchy() && !t.owner.persist));
    if (ownerDead) { removeTimer(t); continue; }
    if (t.repeat) t.at = game.time + t.repeat; else removeTimer(t);
    try { t.fn(); } catch (e) { console.warn('timer', e); }
  }
}
function removeTimer(t) {
  const i = game.timers.indexOf(t); if (i >= 0) game.timers.splice(i, 1);
}

/* ---------------- carregamento de cena ---------------- */
function collectSceneAssets(sceneName) {
  const texGuids = new Set(), audioGuids = new Set();
  const visitObjects = raws => {
    for (const r of raws) for (const c of r.comps) {
      if (c.t === 'sprite' && c.sprite && c.sprite.$g) addSpriteTex(c.sprite.$g);
      if (c.t === 'audio' && c.clip && c.clip.$g) audioGuids.add(c.clip.$g);
      if (c.t === 'animator' && c.controller && c.controller.$g) {
        const ctrl = game.data.controllers[c.controller.$g];
        if (ctrl) for (const st of Object.values(ctrl.states)) {
          const clip = st.clip && game.data.clips[st.clip];
          if (clip) for (const curve of clip.curves)
            if (curve.kind === 'sprite')
              for (const [, g] of curve.keys) if (g) addSpriteTex(g);
        }
      }
      if (c.t === 'mono') scanFields(c.fields);
    }
  };
  const addSpriteTex = guid => {
    const sp = game.data.sprites[guid];
    if (sp && sp.tex) texGuids.add(sp.tex);
  };
  const scanFields = v => {
    if (!v || typeof v !== 'object') return;
    if (v.$g) {
      if (game.data.sprites[v.$g]) addSpriteTex(v.$g);
      if (game.data.prefabs[v.$g]) visitObjects(game.data.prefabs[v.$g].objects);
      if (game.assets.audio[v.$g]) audioGuids.add(v.$g);
      return;
    }
    for (const val of Object.values(v)) scanFields(val);
  };
  visitObjects(game.data.scenes[sceneName] || []);
  return {texGuids, audioGuids};
}
function loadTexture(guid) {
  if (game.textures.has(guid)) return Promise.resolve();
  const url = game.assets.textures[guid];
  if (!url) return Promise.resolve();
  return new Promise(resolve => {
    const img = new Image();
    img.onload = () => { game.textures.set(guid, img); resolve(); };
    img.onerror = () => resolve();
    img.src = url;
  });
}
game.loadScene = async function(name) {
  if (!game.data.scenes[name]) { console.warn('cena desconhecida', name); return; }
  if (game.loadingScene === name) return;
  game.loadingScene = name;
  const {texGuids} = collectSceneAssets(name);
  const missing = [...texGuids].filter(g => !game.textures.has(g));
  if (missing.length) {
    showLoading(true, 0);
    let done = 0;
    const all = Promise.all(missing.map(g => loadTexture(g).then(() => {
      showLoading(true, ++done / missing.length);
    })));
    // nao trava a cena esperando textura de fundo: entra apos 1,2s e o
    // resto chega em streaming (drawSpriteImage ja carrega sob demanda)
    await Promise.race([all, new Promise(r => setTimeout(r, 1200))]);
    showLoading(false);
    all.then(() => { // pre-busca a proxima cena em segundo plano
      const order = game.data.sceneOrder || [];
      const next = order[order.indexOf(name) + 1];
      if (next && game.data.scenes[next]) {
        const {texGuids} = collectSceneAssets(next);
        for (const g of texGuids) if (!game.textures.has(g)) loadTexture(g);
      }
    });
  }
  if (game.loadingScene !== name) return;
  game.loadingScene = null;
  // mantem objetos persistentes (trilhas)
  const persistRoots = game.objects.filter(o => o.persist && !o.parent && !o.destroyed);
  const persistSet = new Set();
  const mark = o => { persistSet.add(o); o.children.forEach(mark); };
  persistRoots.forEach(mark);
  for (const o of game.objects.slice())
    if (!persistSet.has(o)) { if (o.audio) o.audio.stop(); o.destroyed = true; }
  game.objects = [...persistSet];
  game.byId = new Map();
  for (const o of game.objects) {
    game.byId.set(o.id, o);
    if (o.tid != null) game.byId.set(o.tid, o);
    for (const c of o.rawComps) game.byId.set(c.id, o);
  }
  game.timers = game.timers.filter(t => t.owner && persistSet.has(t.owner));
  game.playerBehavior = null; game.playerControl = true; game.timeScale = 1;
  game.currentScene = name;
  const raws = JSON.parse(JSON.stringify(game.data.scenes[name]));
  const objs = buildObjects(raws);
  for (const o of objs) if (!o.parent && o.activeSelf) o.onActivate();
};
function showLoading(on, frac) {
  const el = document.getElementById('carregando');
  el.hidden = !on;
  if (on) document.getElementById('carregando-preenchimento').style.width =
    Math.round((frac || 0) * 100) + '%';
}
game.drawGuiTexture = function(c, guid, x, y, w, h) {
  const img = game.textures.get(guid);
  if (img) c.drawImage(img, x, y, w, h);
  else loadTexture(guid);
};
game.openConfig = function() { openConfig(); };

/* ---------------- fisica ---------------- */
function colliderAABB(obj, col) {
  const p = obj.worldPos(), s = obj.worldScale();
  const ox = (col.offset ? col.offset.x : 0) * s.x;
  const oy = (col.offset ? col.offset.y : 0) * s.y;
  if (col.t === 'box') {
    let w = Math.abs(col.size.x * s.x), h = Math.abs(col.size.y * s.y);
    const rot = ((obj.rot % 180) + 180) % 180;
    if (rot > 45 && rot < 135) [w, h] = [h, w];
    return {x0: p.x + ox - w/2, x1: p.x + ox + w/2,
            y0: p.y + oy - h/2, y1: p.y + oy + h/2};
  }
  if (col.t === 'circle') {
    const r = col.radius * Math.max(Math.abs(s.x), Math.abs(s.y));
    return {x0: p.x + ox - r, x1: p.x + ox + r, y0: p.y + oy - r, y1: p.y + oy + r};
  }
  // poligono (ladeiras)
  let x0 = 1e9, x1 = -1e9, y0 = 1e9, y1 = -1e9;
  for (const path of col.paths || []) for (const pt of path) {
    const x = p.x + pt[0] * s.x, y = p.y + pt[1] * s.y;
    x0 = Math.min(x0, x); x1 = Math.max(x1, x);
    y0 = Math.min(y0, y); y1 = Math.max(y1, y);
  }
  if (x0 > x1) return {x0: p.x, x1: p.x, y0: p.y, y1: p.y};
  return {x0, x1, y0, y1};
}
function overlap(a, b) {
  return a.x0 < b.x1 && a.x1 > b.x0 && a.y0 < b.y1 && a.y1 > b.y0;
}
function solidColliders() {
  const out = [];
  for (const o of game.objects) {
    if (o.destroyed || !o.activeInHierarchy() || o.isPlayer) continue;
    if (o.layer === 5 || o.layer === 8 || o.layer === 9 || o.layer === 13) continue;
    for (const c of o.colliders)
      if (c.enabled && !c.trigger) out.push({obj: o, col: c, box: colliderAABB(o, c)});
  }
  return out;
}
function triggerColliders() {
  const out = [];
  for (const o of game.objects) {
    if (o.destroyed || !o.activeInHierarchy()) continue;
    for (const c of o.colliders)
      if (c.enabled && c.trigger) out.push({obj: o, col: c, box: colliderAABB(o, c)});
  }
  return out;
}
const activeTriggers = new Set();
function updateTriggers(playerBox) {
  const now = new Set();
  if (playerBox) {
    for (const t of triggerColliders()) {
      if (t.obj.isPlayer) continue;
      if (!overlap(playerBox, t.box)) continue;
      const key = t.obj.id + ':' + t.col.id;
      now.add(key);
      const enter = !activeTriggers.has(key);
      for (const b of t.obj.behaviors) {
        if (!b.enabled || !b.started) continue;
        try {
          if (enter && b.def.onTriggerEnter) b.def.onTriggerEnter(b, game.player());
          if (b.def.onTriggerStay) b.def.onTriggerStay(b, game.player());
        } catch (e) { console.warn(b.script, e); }
      }
    }
  }
  activeTriggers.clear();
  for (const k of now) activeTriggers.add(k);
}
function playerAABB(obj) {
  const p = obj.worldPos();
  const col = obj.colliders.find(c => c.t === 'box') || {size: {x: 0.68, y: 2.32}, offset: {x:0,y:0}};
  const w = col.size.x, h = col.size.y;
  return {x0: p.x + col.offset.x - w/2, x1: p.x + col.offset.x + w/2,
          y0: p.y + col.offset.y - h/2, y1: p.y + col.offset.y + h/2, w, h};
}

game.updatePlayer = function(b, dt) {
  const obj = b.obj, st = b.state, f = b.fields, basic = f.m_basic || {};
  if (dt <= 0) return;
  const steps = Math.max(1, Math.ceil(dt / (1/120)));
  const sdt = dt / steps;
  for (let i = 0; i < steps; i++) stepPlayer(b, sdt, i === 0);
  // animacao
  const anims = f.m_animations || {};
  if (obj.animator && st.attackTime <= 0) {
    if (!st.grounded && !st.climbing) obj.animator.play(anims.m_inAir || 'InAir');
    else if (Math.abs(st.vx) > 0.5) obj.animator.play(anims.m_run || 'Run');
    else obj.animator.play(anims.m_stand || 'Stand');
  }
  // virar o Render
  const render = obj.findChild('Render');
  if (render) render.scale.x = Math.abs(render.scale.x) * (st.facing > 0 ? -1 : 1);
  updateTriggers(playerAABB(obj));
  // toque em inimigos (morto nao leva dano)
  const sp = obj.comp('APSamplePlayer');
  if (sp && sp.state.dead) return;
  const pb = playerAABB(obj);
  for (const o of game.objects) {
    if (o.destroyed || !o.activeInHierarchy() || o.isPlayer) continue;
    const blob = o.blobComp();
    if (!blob || !blob.started || blob.state.dead) continue;
    if (!blob.def.onPlayerTouch) continue;
    for (const c of o.colliders) {
      if (!c.enabled) continue;
      const box = colliderAABB(o, c);
      if (overlap(pb, box)) {
        const fromAbove = st.vy < -1 && pb.y0 > box.y1 - 0.7;
        blob.def.onPlayerTouch(blob, obj, fromAbove);
        break;
      }
    }
  }
  // queda no abismo: bem abaixo do ponto de nascimento = renasce
  if (st.spawnY == null) st.spawnY = obj.worldPos().y;
  const cam = game.cameraObj();
  if (obj.worldPos().y < st.spawnY - 18 ||
      (cam && obj.worldPos().y < cam.worldPos().y - 35))
    game.loadScene(game.currentScene);
};
function stepPlayer(b, dt, freshPress) {
  const obj = b.obj, st = b.state, f = b.fields, basic = f.m_basic || {};
  const gravity = basic.m_gravity || 50;
  const runSpeed = basic.m_runSpeed || 11.5;
  const accel = basic.m_acceleration || 55;
  const decel = basic.m_deceleration || 100;
  const maxFall = basic.m_maxFallSpeed || 20;
  const control = game.playerControl && b.enabled;
  const axisX = control ? input.axisX() : 0;
  const axisY = control ? input.axisY() : 0;

  // escadas / trilhos
  const pb0 = playerAABB(obj);
  let ladder = null, railings = null;
  for (const t of triggerColliders()) {
    if (!overlap(pb0, t.box)) continue;
    if (t.obj.comp('APLadder')) ladder = t.obj;
    if (t.obj.comp('APRailings')) railings = t.obj;
  }
  if ((ladder || railings) && Math.abs(axisY) > 0.1) st.climbing = true;
  if (!ladder && !railings) st.climbing = false;
  if (st.climbing) {
    st.vy = axisY * 5;
    st.vx = railings ? axisX * 5 : axisX * 2;
    if (axisX) st.facing = Math.sign(axisX);
    if (control && freshPress && input.buttonPressed('Jump') && Math.abs(axisY) < 0.1)
      st.climbing = false;
  } else {
    // horizontal
    const targetVx = axisX * runSpeed;
    const rate = st.grounded ? (axisX ? accel : decel) : (basic.m_airPower || 11.5) * 3;
    if (st.attackTime > 0 && st.grounded && st.attackIndex !== 0) st.vx = 0;
    else if (st.vx < targetVx) st.vx = Math.min(targetVx, st.vx + rate * dt);
    else if (st.vx > targetVx) st.vx = Math.max(targetVx, st.vx - rate * dt);
    if (axisX && st.attackTime <= 0) st.facing = Math.sign(axisX);
    // gravidade
    st.vy -= gravity * dt;
    if (st.vy < -maxFall) st.vy = -maxFall;
    // pulo
    st.coyote = st.grounded ? 0.1 : Math.max(0, st.coyote - dt);
    if (control && freshPress && input.buttonPressed('Jump')) st.jumpBuffer = 0.12;
    else st.jumpBuffer = Math.max(0, st.jumpBuffer - dt);
    if (st.jumpBuffer > 0 && control) {
      const jumpH = (f.m_jump && f.m_jump.m_maxHeight) || 4;
      if (st.grounded || st.coyote > 0) {
        st.vy = Math.sqrt(2 * gravity * jumpH);
        st.grounded = false; st.coyote = 0; st.jumpBuffer = 0;
        const som = obj.findChild('SOM CABOCLO PULO');
        if (som && som.audio) som.audio.play();
      } else if (st.wallDir && f.m_wallJump && f.m_wallJump.m_enabled) {
        const power = f.m_wallJump.m_jumpPower || {x: 12, y: 15};
        st.vx = -st.wallDir * power.x; st.vy = power.y;
        st.facing = -st.wallDir; st.jumpBuffer = 0; st.wallDir = 0;
      }
    }
    if (control && !input.button('Jump') && st.vy > 6) st.vy = Math.max(6, st.vy - gravity * 1.6 * dt);
  }

  // ataques
  st.attackTime = Math.max(0, st.attackTime - dt);
  if (control) {
    const attacks = (f.m_attacks && f.m_attacks.m_attacks) || [];
    attacks.forEach((atk, idx) => {
      const name = atk.m_button && atk.m_button.m_name;
      if (!name) return;
      const want = atk.m_autoFire ? input.button(name) : (freshPress && input.buttonPressed(name));
      if (want && st.attackTime <= 0) launchAttack(b, atk, idx);
    });
  }
  if (st.attackTime > 0 && st.attackIndex === 1) meleeCheck(b);

  // movimento + colisao (eixos separados)
  const solids = solidColliders();
  const p = obj.worldPos();
  let nx = p.x + st.vx * dt, ny = p.y + st.vy * dt;
  const half = playerAABB(obj);
  const hw = half.w / 2, hh = half.h / 2;
  st.wallDir = 0;
  // X
  let box = {x0: nx - hw, x1: nx + hw, y0: p.y - hh + 0.05, y1: p.y + hh - 0.05};
  for (const s of solids) {
    if (s.obj.layer === 10) continue;
    if (!overlap(box, s.box)) continue;
    if (st.vx > 0) { nx = s.box.x0 - hw - 0.001; st.wallDir = 1; }
    else if (st.vx < 0) { nx = s.box.x1 + hw + 0.001; st.wallDir = -1; }
    else continue;
    st.vx = 0;
    box = {x0: nx - hw, x1: nx + hw, y0: box.y0, y1: box.y1};
  }
  // Y
  const wasGrounded = st.grounded;
  st.grounded = false;
  box = {x0: nx - hw + 0.04, x1: nx + hw - 0.04, y0: ny - hh, y1: ny + hh};
  for (const s of solids) {
    if (!overlap(box, s.box)) continue;
    const oneWay = s.obj.layer === 10;
    if (st.vy <= 0 && p.y - hh >= s.box.y1 - 0.35) {
      ny = s.box.y1 + hh; st.vy = 0; st.grounded = true;
      if (!wasGrounded || st.groundObj !== s.obj) {
        for (const bb of s.obj.behaviors)
          if (bb.def.onPlayerLand) bb.def.onPlayerLand(bb);
      }
      st.groundObj = s.obj;
    } else if (st.vy > 0 && !oneWay && p.y + hh <= s.box.y0 + 0.35) {
      ny = s.box.y0 - hh; st.vy = 0;
    } else if (!oneWay && st.vy <= 0 && p.y - hh < s.box.y1 - 0.35) {
      // penetrou de lado em bloco: empurra para fora na horizontal
      if (nx < (s.box.x0 + s.box.x1) / 2) nx = s.box.x0 - hw - 0.001;
      else nx = s.box.x1 + hw + 0.001;
    }
    box = {x0: nx - hw + 0.04, x1: nx + hw - 0.04, y0: ny - hh, y1: ny + hh};
  }
  // plataforma movel carrega o jogador
  if (st.grounded && st.groundObj && !st.groundObj.destroyed) {
    const gp = st.groundObj.worldPos();
    if (st.lastGroundPos && st.lastGroundObj === st.groundObj) {
      nx += gp.x - st.lastGroundPos.x;
      ny += gp.y - st.lastGroundPos.y;
    }
    st.lastGroundPos = gp; st.lastGroundObj = st.groundObj;
  } else { st.lastGroundPos = null; st.lastGroundObj = null; }
  obj.setWorldPos(nx, ny);
}
function launchAttack(b, atk, idx) {
  const obj = b.obj, st = b.state;
  if (!atk.m_infiniteAmmo && st.ammo[idx] <= 0) return;
  if (!atk.m_infiniteAmmo) st.ammo[idx]--;
  const sp = obj.comp('APSamplePlayer');
  if (sp) syncBars(sp);
  st.attackTime = atk.m_autoFire ? 0.22 : 0.38;
  st.attackIndex = idx;
  st.hitDone = new Set();
  const ctxName = !st.grounded ? 'm_contextInAir'
    : Math.abs(st.vx) > 0.5 ? 'm_contextRun' : 'm_contextStand';
  const context = atk[ctxName] || atk.m_contextStand || {};
  if (obj.animator && context.m_anim) obj.animator.play(context.m_anim);
  const ativa = game.ref(atk.ativa);
  if (ativa) ativa.setActive(true);
  const sounds = ['SOM CABOCLO ESPECIAL', 'SOM CABOCLO LAPADA', 'SOM CABOCLO PENDURADO'];
  const som = obj.findChild(sounds[idx] || '');
  if (som && som.audio) som.audio.play();
  if (atk.m_bullet) {
    const p = obj.worldPos();
    const start = context.m_bulletStartPosition || {x: 1, y: 0};
    const bullet = game.instantiateRef(atk.m_bullet,
      p.x + st.facing * start.x, p.y + start.y);
    if (bullet) {
      const bb = bullet.comp('APBullet');
      if (bb) bb.state.dir = st.facing;
      bullet.scale.x = Math.abs(bullet.scale.x) * st.facing;
    }
  }
}
function meleeCheck(b) {
  const obj = b.obj, st = b.state;
  const p = obj.worldPos();
  const zone = {x0: p.x + st.facing * 0.4 - 0.9, x1: p.x + st.facing * 0.4 + 0.9,
                y0: p.y - 1.2, y1: p.y + 1.2};
  if (st.facing > 0) { zone.x0 = p.x; zone.x1 = p.x + 1.9; }
  else { zone.x0 = p.x - 1.9; zone.x1 = p.x; }
  for (const o of game.objects) {
    if (o.destroyed || !o.activeInHierarchy() || o.isPlayer) continue;
    const blob = o.blobComp();
    if (!blob || !blob.addHitDamage || st.hitDone.has(o.id)) continue;
    for (const c of o.colliders) {
      if (overlap(zone, colliderAABB(o, c))) {
        st.hitDone.add(o.id);
        blob.addHitDamage(1);
        break;
      }
    }
  }
}

/* ---------------- renderizacao ---------------- */
let hitRects = [];   // {obj, x0,y0,x1,y1, kind} em pixels da tela
let hoverObj = null, pressedObj = null, selectedObj = null;

function canvasAncestor(obj) {
  let o = obj;
  while (o) { if (o.canvasComp) return o; o = o.parent; }
  return null;
}
function isTouchControls(obj) {
  let o = obj;
  while (o) { if (/EasyTouchControlsCanvas/.test(o.name)) return true; o = o.parent; }
  return false;
}
const tintCache = new Map();
function drawSpriteImage(guid, dx, dy, dw, dh, color, flipX, flipY) {
  const sp = game.data.sprites[guid];
  if (!sp) return;
  const img = game.textures.get(sp.tex);
  if (!img) { loadTexture(sp.tex); return; }
  const orig = game.assets.textureSizes[sp.tex] || [img.naturalWidth, img.naturalHeight];
  const kx = img.naturalWidth / orig[0], ky = img.naturalHeight / orig[1];
  const [rx, ry, rw, rh] = sp.rect;
  const sx = rx * kx, sy = (orig[1] - ry - rh) * ky, sw = rw * kx, sh = rh * ky;
  ctx.save();
  if (color) ctx.globalAlpha = color[3];
  if (flipX || flipY) {
    ctx.translate(dx + dw/2, dy + dh/2);
    ctx.scale(flipX ? -1 : 1, flipY ? -1 : 1);
    ctx.translate(-(dx + dw/2), -(dy + dh/2));
  }
  if (color && (color[0] < 0.99 || color[1] < 0.99 || color[2] < 0.99)) {
    // tinta aplicada so nos pixels do sprite (canvas auxiliar com cache);
    // multiply direto no retangulo escurecia tambem a area transparente
    const key = guid + '|' + color.slice(0, 3).map(v => v.toFixed(3)).join(',');
    let tinted = tintCache.get(key);
    if (!tinted) {
      tinted = document.createElement('canvas');
      tinted.width = Math.max(1, Math.round(sw));
      tinted.height = Math.max(1, Math.round(sh));
      const tc = tinted.getContext('2d');
      tc.drawImage(img, sx, sy, sw, sh, 0, 0, tinted.width, tinted.height);
      tc.globalCompositeOperation = 'multiply';
      tc.fillStyle = `rgb(${color[0]*255|0},${color[1]*255|0},${color[2]*255|0})`;
      tc.fillRect(0, 0, tinted.width, tinted.height);
      tc.globalCompositeOperation = 'destination-in';
      tc.drawImage(img, sx, sy, sw, sh, 0, 0, tinted.width, tinted.height);
      if (tintCache.size > 400) tintCache.clear();
      tintCache.set(key, tinted);
    }
    ctx.drawImage(tinted, 0, 0, tinted.width, tinted.height, dx, dy, dw, dh);
  } else {
    ctx.drawImage(img, sx, sy, sw, sh, dx, dy, dw, dh);
  }
  ctx.restore();
}
function render() {
  ctx.setTransform(1, 0, 0, 1, 0, 0);
  ctx.globalAlpha = 1;
  ctx.fillStyle = '#000';
  ctx.fillRect(0, 0, W, H);
  hitRects = [];
  const cam = game.cameraObj();
  if (!cam) { renderScreenUI(); return; }
  const cp = cam.worldPos();
  let halfH, perspDist = 0;
  if (cam.cameraComp.ortho) halfH = cam.cameraComp.size || 5;
  else {
    perspDist = Math.abs(cp.z);
    halfH = Math.tan((cam.cameraComp.fov || 60) * Math.PI / 360) * perspDist;
  }
  const px = H / (2 * halfH);
  const view = {camX: cp.x, camY: cp.y, px, perspDist, camZ: cp.z, halfW: W / (2 * px)};
  game.view = view;

  const drawables = [];
  const halfW = W / (2 * px), halfHv = H / (2 * px);
  for (const o of game.objects) {
    if (o.destroyed || !o.activeInHierarchy()) continue;
    // culling: fora da tela (com margem p/ sprites grandes) nao desenha
    const wp = o.worldPos(), ws = o.worldScale();
    const margem = 14 + 2 * Math.max(Math.abs(ws.x), Math.abs(ws.y));
    if (Math.abs(wp.x - cp.x) > halfW + margem || Math.abs(wp.y - cp.y) > halfHv + margem)
      continue;
    if (game.controlMode !== 'touch' && isTouchControls(o)) continue;
    const canvasRoot = canvasAncestor(o);
    if (canvasRoot && canvasRoot.canvasComp.mode === 0) continue; // tela, depois
    if (o.sprite && o.sprite.enabled && o.sprite.spriteGuid)
      drawables.push({obj: o, kind: 'sprite',
        sort: o.sprite.sort, order: o.sprite.order, z: o.worldPos().z});
    if (canvasRoot && canvasRoot.canvasComp.mode === 2 && (o.image || o.text))
      drawables.push({obj: o, kind: 'worldui',
        sort: 5, order: canvasRoot.canvasComp.order || 0, z: o.worldPos().z,
        // barra de vida padrao: fundo preto atras, barrinha branca na frente
        ui: o.name === 'bg' ? 0 : o.name === 'hp' ? 2 : 1});
  }
  drawables.sort((a, b) => a.sort - b.sort || a.order - b.order ||
    (a.ui || 0) - (b.ui || 0) || b.z - a.z);
  game.lastDrawables = drawables.map(d => [d.obj.name, d.kind, d.sort, d.order]);
  for (const d of drawables) {
    if (d.kind === 'sprite') drawWorldSprite(d.obj, view);
    else drawWorldUI(d.obj, view);
  }
  renderScreenUI();
  // HUD OnGUI (moedas)
  for (const o of game.objects) {
    if (o.destroyed || !o.activeInHierarchy()) continue;
    for (const b of o.behaviors)
      if (b.started && b.def.gui) b.def.gui(b, ctx);
  }
}
function screenMatrix(obj, view) {
  const wm = obj.worldMatrix();
  let px = view.px;
  if (view.perspDist) {
    const z = obj.worldPos().z;
    px = view.px * view.perspDist / Math.max(1, view.perspDist + z - 0);
  }
  const s = [px, 0, 0, -px, W/2 - view.camX * px, H/2 + view.camY * px];
  return multiplyMatrix(s, wm);
}
function drawWorldSprite(obj, view) {
  const sp = game.data.sprites[obj.sprite.spriteGuid];
  if (!sp) return;
  const w = sp.rect[2] / sp.ppu, h = sp.rect[3] / sp.ppu;
  const m = screenMatrix(obj, view);
  ctx.save();
  ctx.setTransform(m[0], m[1], m[2], m[3], m[4], m[5]);
  ctx.scale(1, -1);
  drawSpriteImage(obj.sprite.spriteGuid,
    -sp.pivot[0] * w, -(1 - sp.pivot[1]) * h, w, h,
    obj.sprite.color, obj.sprite.flipX, obj.sprite.flipY);
  ctx.restore();
}
function uiRectLocal(obj) {
  // tamanho do RectTransform em unidades locais
  if (!obj.rect) return {w: 1, h: 1, pivot: {x: 0.5, y: 0.5}};
  return {w: Math.abs(obj.rect.sizeDelta.x), h: Math.abs(obj.rect.sizeDelta.y),
          pivot: obj.rect.pivot};
}
function drawWorldUI(obj, view) {
  const {w, h, pivot} = uiRectLocal(obj);
  const m = screenMatrix(obj, view);
  ctx.save();
  ctx.setTransform(m[0], m[1], m[2], m[3], m[4], m[5]);
  ctx.scale(1, -1);
  const raiz = canvasAncestor(obj);
  drawUIContent(obj, -pivot.x * w, -(1 - pivot.y) * h, w, h,
    !raiz || raiz.name !== 'HP_PLAYER');
  ctx.restore();
  registerHit(obj, m, -pivot.x * w, -(1 - pivot.y) * h, w, h);
}
function drawUIContent(obj, dx, dy, dw, dh, yUp) {
  if (obj.image && obj.image.enabled) {
    const f = obj.image.fields;
    let guid = f.m_Sprite && f.m_Sprite.$g;
    if (obj.button) {
      const state = obj.button.fields.m_SpriteState || {};
      if (pressedObj === obj && state.m_PressedSprite) guid = state.m_PressedSprite.$g;
      else if ((hoverObj === obj || selectedObj === obj) && state.m_HighlightedSprite)
        guid = state.m_HighlightedSprite.$g;
    }
    const etc = obj.comp('ETCButton');
    if (etc) {
      guid = (pressedObj === obj && etc.fields.pressedSprite)
        ? etc.fields.pressedSprite.$g
        : (etc.fields.normalSprite && etc.fields.normalSprite.$g) || guid;
    }
    let color = f.m_Color ? [f.m_Color.r, f.m_Color.g, f.m_Color.b, f.m_Color.a] : null;
    if (yUp && obj.name === 'bg') color = [0, 0, 0, 1];
    if (yUp && obj.name === 'hp') color = [1, 1, 1, 1];
    if (guid) {
      let w2 = dw, x2 = dx;
      if (f.m_Type === 3) { // Filled
        const fill = Math.max(0, Math.min(1, f.m_FillAmount != null ? f.m_FillAmount : 1));
        w2 = dw * fill;
        if (f.m_FillOrigin === 1) x2 = dx + dw - w2;
      }
      if (f.m_PreserveAspect) {
        const sp = game.data.sprites[guid];
        if (sp) {
          const ar = sp.rect[2] / sp.rect[3], boxAr = dw / dh;
          if (ar > boxAr) { const nh = dw / ar; dy += (dh - nh) / 2; dh = nh; }
          else { const nw = dh * ar; dx += (dw - nw) / 2; dw = nw; }
          w2 = dw; x2 = dx;
        }
      }
      drawSpriteImage(guid, x2, dy, w2, dh, color, false, false);
    } else if (color) {
      ctx.save(); ctx.globalAlpha = color[3];
      ctx.fillStyle = `rgb(${color[0]*255|0},${color[1]*255|0},${color[2]*255|0})`;
      ctx.fillRect(dx, dy, dw, dh); ctx.restore();
    }
  }
  if (obj.text && obj.text.enabled) {
    const f = obj.text.fields, fd = f.m_FontData || {};
    const size = fd.m_FontSize || 24;
    ctx.save();
    if (yUp) ctx.scale(1, -1);
    const top = yUp ? -(dy + dh) : dy;
    ctx.font = `${size}px Slapstick, sans-serif`;
    const c = f.m_Color || {r:1,g:1,b:1,a:1};
    ctx.fillStyle = `rgba(${c.r*255|0},${c.g*255|0},${c.b*255|0},${c.a})`;
    const align = fd.m_Alignment || 0;
    ctx.textAlign = align % 3 === 1 ? 'center' : align % 3 === 2 ? 'right' : 'left';
    ctx.textBaseline = 'top';
    const lines = String(f.m_Text || '').split('\n');
    const tx = ctx.textAlign === 'center' ? dx + dw/2
      : ctx.textAlign === 'right' ? dx + dw : dx;
    lines.forEach((line, i) => ctx.fillText(line, tx, top + i * size * 1.05, dw));
    ctx.restore();
  }
}
function registerHit(obj, m, dx, dy, dw, dh) {
  if (!obj.button && !obj.comp('ETCButton') && !obj.comp('ETCJoystick')) return;
  const corners = [[dx, dy], [dx+dw, dy], [dx, dy+dh], [dx+dw, dy+dh]]
    .map(([x, y]) => [m[0]*x + m[2]*y + m[4], m[1]*x + m[3]*y + m[5]]);
  hitRects.push({obj,
    x0: Math.min(...corners.map(c => c[0])), x1: Math.max(...corners.map(c => c[0])),
    y0: Math.min(...corners.map(c => c[1])), y1: Math.max(...corners.map(c => c[1]))});
}
/* UI de tela (Canvas ScreenSpaceOverlay, referencia 800x600) */
function renderScreenUI() {
  const roots = game.objects.filter(o => o.canvasComp && o.canvasComp.mode === 0 &&
    !o.destroyed && o.activeInHierarchy() &&
    (game.controlMode === 'touch' || !isTouchControls(o)));
  roots.sort((a, b) => (a.canvasComp.order || 0) - (b.canvasComp.order || 0));
  for (const root of roots) {
    const scaler = root.comp('UI:CanvasScaler');
    const ref = scaler && scaler.fields.m_ReferenceResolution
      ? scaler.fields.m_ReferenceResolution : {x: 800, y: 600};
    const scale = W / ref.x;              // matchWidthOrHeight = 0 (largura)
    const canvasH = H / scale;            // altura em unidades de referencia
    const walk = (obj, parentRect) => {
      if (obj.destroyed || !obj.activeSelf) return;
      let rect = parentRect;
      if (obj !== root && obj.rect) {
        const r = obj.rect;
        const aw = (r.anchorMax.x - r.anchorMin.x) * parentRect.w;
        const ah = (r.anchorMax.y - r.anchorMin.y) * parentRect.h;
        const w = aw + r.sizeDelta.x, h = ah + r.sizeDelta.y;
        const anchorX = parentRect.x + r.anchorMin.x * parentRect.w;
        const anchorY = parentRect.y + r.anchorMin.y * parentRect.h;
        rect = {x: anchorX + r.anchoredPos.x - r.pivot.x * w,
                y: anchorY + r.anchoredPos.y - r.pivot.y * h, w, h};
        // escala local do objeto (joystick/botoes usam)
        const cx = rect.x + r.pivot.x * w, cy = rect.y + r.pivot.y * h;
        rect = {x: cx - (cx - rect.x) * Math.abs(obj.scale.x),
                y: cy - (cy - rect.y) * Math.abs(obj.scale.y),
                w: w * Math.abs(obj.scale.x), h: h * Math.abs(obj.scale.y)};
      }
      if (obj !== root && (obj.image || obj.text)) {
        const sx = rect.x * scale, sy = H - (rect.y + rect.h) * scale;
        ctx.save();
        ctx.translate(sx, sy); ctx.scale(scale, scale);
        drawUIContent(obj, 0, 0, rect.w, rect.h, false);
        ctx.restore();
        if (obj.button || obj.comp('ETCButton') || obj.comp('ETCJoystick'))
          hitRects.push({obj, x0: sx, y0: sy, x1: sx + rect.w * scale,
                         y1: sy + rect.h * scale});
      }
      for (const ch of obj.children) walk(ch, rect);
    };
    walk(root, {x: 0, y: 0, w: ref.x, h: canvasH});
  }
}

/* ---------------- ponteiro / botoes / joystick ---------------- */
function canvasPoint(e) {
  const r = canvas.getBoundingClientRect();
  return {x: (e.clientX - r.left) * W / r.width,
          y: (e.clientY - r.top) * H / r.height};
}
function hitAt(p) {
  for (let i = hitRects.length - 1; i >= 0; i--) {
    const h = hitRects[i];
    if (p.x >= h.x0 && p.x <= h.x1 && p.y >= h.y0 && p.y <= h.y1) return h.obj;
  }
  return null;
}
const ETC_ACTIONS = {'PULO BOTAO': 'Jump', 'LAPADA BOTAO': 'Fire1',
  'MAGIA BOTAO': 'Fire3', 'REGARREGAR BOTAO': 'Fire2'};
canvas.addEventListener('pointerdown', e => {
  const p = canvasPoint(e);
  input.pointers.set(e.pointerId, p);
  if (e.pointerType === 'mouse') {
    input.mouseButtons.add(e.button);
    input.pressedMouse.add(e.button);
  }
  const obj = hitAt(p);
  input.uiConsumed = !!obj;
  if (obj) {
    pressedObj = obj; selectObj(obj);
    const action = ETC_ACTIONS[obj.name];
    if (action) { input.touchButtons.add(action); input.pressedTouch.add(action); }
    if (obj.comp('ETCJoystick')) updateJoystick(obj, p);
  }
  canvas.setPointerCapture(e.pointerId);
});
canvas.addEventListener('pointermove', e => {
  const p = canvasPoint(e);
  if (input.pointers.has(e.pointerId)) input.pointers.set(e.pointerId, p);
  hoverObj = hitAt(p);
  if (hoverObj && hoverObj.button) selectObj(hoverObj);
  if (pressedObj && pressedObj.comp('ETCJoystick')) updateJoystick(pressedObj, p);
});
function pointerUp(e) {
  const p = canvasPoint(e);
  input.pointers.delete(e.pointerId);
  if (e.pointerType === 'mouse') input.mouseButtons.delete(e.button);
  if (pressedObj) {
    const action = ETC_ACTIONS[pressedObj.name];
    if (action) input.touchButtons.delete(action);
    if (pressedObj.comp('ETCJoystick')) {
      input.joyX = 0; input.joyY = 0;
      const thumb = pressedObj.findChild('Thumb');
      if (thumb) { thumb.pos.x = 0.8; thumb.pos.y = 0.5; }
    }
    if (pressedObj.button && hitAt(p) === pressedObj) clickButton(pressedObj);
    pressedObj = null;
  }
  input.uiConsumed = false;
}
canvas.addEventListener('pointerup', pointerUp);
canvas.addEventListener('pointercancel', pointerUp);
function updateJoystick(obj, p) {
  const hit = hitRects.find(h => h.obj === obj);
  if (!hit) return;
  const cx = (hit.x0 + hit.x1) / 2, cy = (hit.y0 + hit.y1) / 2;
  const radius = (hit.x1 - hit.x0) / 2;
  let dx = (p.x - cx) / radius, dy = (cy - p.y) / radius;
  const len = Math.hypot(dx, dy);
  if (len > 1) { dx /= len; dy /= len; }
  input.joyX = Math.abs(dx) < 0.15 ? 0 : dx;
  input.joyY = Math.abs(dy) < 0.15 ? 0 : dy;
  const thumb = obj.findChild('Thumb');
  if (thumb) { thumb.pos.x = dx * 40; thumb.pos.y = dy * 40; }
}
function selectObj(obj) {
  if (selectedObj === obj) return;
  selectedObj = obj;
  for (const b of obj.behaviors)
    if (b.def.onSelect) { try { b.def.onSelect(b); } catch (err) { console.warn(err); } }
}
function clickButton(obj) {
  const btn = obj.button;
  if (!btn || btn.fields.m_Interactable === 0) return;
  const calls = (btn.fields.m_OnClick || {}).m_PersistentCalls;
  for (const call of (calls && calls.m_Calls) || []) {
    const target = game.ref(call.m_Target);
    const method = call.m_MethodName;
    if (!target || !method) continue;
    if (method === 'SetActive') {
      const arg = call.m_Arguments && call.m_Arguments.m_BoolArgument;
      target.setActive(!!arg); continue;
    }
    let done = false;
    for (const b of target.behaviors) {
      if (b.def.methods && b.def.methods[method]) {
        try { b.def.methods[method](b); } catch (err) { console.warn(err); }
        done = true;
      }
    }
    if (!done) console.warn('metodo de botao nao implementado:', method, target.name);
  }
}
/* navegacao por teclado nos menus/mapa */
function keyboardNav() {
  const buttons = hitRects.filter(h => h.obj.button).map(h => h.obj);
  if (!buttons.length) return;
  const dirs = [['ArrowRight','m_SelectOnRight'], ['ArrowLeft','m_SelectOnLeft'],
                ['ArrowUp','m_SelectOnUp'], ['ArrowDown','m_SelectOnDown']];
  for (const [key, field] of dirs) {
    if (!input.pressed(key)) continue;
    if (!selectedObj || !buttons.includes(selectedObj)) { selectObj(buttons[0]); return; }
    const nav = selectedObj.button.fields.m_Navigation || {};
    const next = game.ref(nav[field]);
    if (next && next.button) selectObj(next);
    else {
      // vizinho mais proximo na direcao
      const cur = hitRects.find(h => h.obj === selectedObj);
      let best = null, bestScore = 1e18;
      for (const h of hitRects) {
        if (!h.obj.button || h.obj === selectedObj) continue;
        const dx = (h.x0+h.x1-cur.x0-cur.x1)/2, dy = (h.y0+h.y1-cur.y0-cur.y1)/2;
        const primary = key === 'ArrowRight' ? dx : key === 'ArrowLeft' ? -dx
          : key === 'ArrowDown' ? dy : -dy;
        if (primary <= 4) continue;
        const score = primary + Math.abs(key.includes('Right') || key.includes('Left') ? dy : dx) * 2;
        if (score < bestScore) { bestScore = score; best = h.obj; }
      }
      if (best) selectObj(best);
    }
    return;
  }
  if ((input.pressed('Enter') || input.pressed('NumpadEnter')) &&
      selectedObj && buttons.includes(selectedObj))
    clickButton(selectedObj);
}

/* ---------------- loop principal ---------------- */
let lastTs = 0;
function frame(ts) {
  requestAnimationFrame(frame);
  if (!game.started) return;
  const rawDt = Math.min(0.05, (ts - lastTs) / 1000 || 0.016);
  lastTs = ts;
  const dt = rawDt * game.timeScale;
  game.time += dt;
  updateTimers();
  keyboardNav();
  for (const o of game.objects.slice()) {
    if (o.destroyed || !o.activeInHierarchy()) continue;
    if (o.animator && (!game.view ||
        Math.abs(o.worldPos().x - game.view.camX) < game.view.halfW + 40)) o.animator.update(dt);
    for (const b of o.behaviors) {
      if (!b.enabled) continue;
      if (!b.started) startBehavior(b); // ligado depois da ativacao
      if (b.def.update) {
        try { b.def.update(b, b.script === 'pause' ? rawDt : dt); }
        catch (e) { console.warn(b.script, e); }
      }
    }
  }
  // balas contra inimigos
  for (const o of game.objects.slice()) {
    const bullet = o.comp('APBullet');
    if (!bullet || !bullet.started || o.destroyed || !o.activeInHierarchy()) continue;
    const bp = o.worldPos();
    const bbox = {x0: bp.x - 0.4, x1: bp.x + 0.4, y0: bp.y - 0.4, y1: bp.y + 0.4};
    for (const other of game.objects) {
      if (other === o || other.destroyed || !other.activeInHierarchy() || other.isPlayer)
        continue;
      const blob = other.blobComp();
      if (!blob || !blob.addHitDamage) continue;
      let hit = false;
      for (const c of other.colliders)
        if (c.enabled && overlap(bbox, colliderAABB(other, c))) hit = true;
      if (hit) { blob.addHitDamage(bullet.fields.m_hitDamage || 1);
        game.destroy(o); break; }
    }
  }
  render();
  input.endFrame();
}
requestAnimationFrame(frame);

/* ---------------- configuracao de controles ---------------- */
const configEl = document.getElementById('config');
let configPrevScale = 1;
function openConfig() {
  configPrevScale = game.timeScale;
  game.timeScale = 0;
  configEl.hidden = false;
  refreshConfig();
}
function closeConfig() {
  configEl.hidden = true;
  game.timeScale = configPrevScale;
}
function refreshConfig() {
  document.querySelectorAll('#config .opcao').forEach(el => {
    el.setAttribute('aria-checked', el.dataset.modo === game.controlMode ? 'true' : 'false');
  });
  const detail = document.getElementById('config-detalhe');
  if (game.controlMode === 'teclado') {
    detail.innerHTML = `<table>
      <tr><td>A / D ou ← →</td><td>mover o caboclo</td></tr>
      <tr><td>Espaço ou W</td><td>pular (segure para pular mais alto; encoste na parede e pule de novo para o wall jump)</td></tr>
      <tr><td>J ou clique esquerdo</td><td>lapada</td></tr>
      <tr><td>K ou clique direito</td><td>magia da lança (gasta munição)</td></tr>
      <tr><td>L ou clique do meio</td><td>recarregar / especial</td></tr>
      <tr><td>W / S ou ↑ ↓</td><td>subir e descer escadas e trilhos</td></tr>
      <tr><td>Setas + Enter</td><td>navegar nos menus e no mapa (o mouse também clica)</td></tr>
      <tr><td>Esc ou P</td><td>pausa</td></tr></table>
      <p>Os botões de toque do Android ficam escondidos neste modo.</p>`;
  } else {
    detail.innerHTML = `<p>Mesma lógica do aplicativo Android: joystick virtual
      à esquerda para mover (e subir/descer escadas) e botões à direita para
      pular, dar a lapada, soltar a magia e recarregar.</p>
      <p>Menus e mapa respondem ao toque. Com mouse também dá para arrastar o
      joystick e clicar nos botões.</p>`;
  }
}
document.querySelectorAll('#config .opcao').forEach(el => {
  el.addEventListener('click', () => {
    game.controlMode = el.dataset.modo;
    localStorage.setItem('caboclo-controles', game.controlMode);
    input.joyX = 0; input.joyY = 0; input.touchButtons.clear();
    refreshConfig();
  });
});
document.getElementById('config-fechar').addEventListener('click', closeConfig);
document.getElementById('botao-config').addEventListener('click', openConfig);
const volumeBox = document.getElementById('volume');
document.getElementById('botao-som').addEventListener('click', () => {
  volumeBox.hidden = !volumeBox.hidden;
});
document.getElementById('volume-slider').addEventListener('input', e => {
  game.volume = e.target.value / 100;
  localStorage.setItem('caboclo-volume', String(game.volume));
  game.applyVolume();
});
document.getElementById('volume-mudo').addEventListener('click', () => {
  game.volume = game.volume === 0 ? 0.8 : 0;
  localStorage.setItem('caboclo-volume', String(game.volume));
  game.applyVolume();
});
addEventListener('keydown', e => {
  if (e.code === 'KeyM') {
    game.volume = game.volume === 0 ? 0.8 : 0;
    localStorage.setItem('caboclo-volume', String(game.volume));
    game.applyVolume();
  }
});
game.applyVolume();
if ('serviceWorker' in navigator) {
  navigator.serviceWorker.register('sw.js').catch(() => {});
}
document.getElementById('botao-tela-cheia').addEventListener('click', () => {
  const el = document.getElementById('moldura');
  if (document.fullscreenElement) document.exitFullscreen();
  else el.requestFullscreen && el.requestFullscreen();
});
addEventListener('keydown', e => {
  if (e.code === 'Escape' && !configEl.hidden) closeConfig();
});

/* ---------------- boot ---------------- */
async function boot() {
  const [data, assets] = await Promise.all([
    fetch('data/jogo.json').then(r => r.json()),
    fetch('data/assets.json').then(r => r.json())
  ]);
  game.data = data; game.assets = assets;
  // pre-busca as primeiras telas enquanto o jogador esta no inicio
  for (const cena of ['cenaobb', 'logos', 'logos2', 'logos3', 'menu',
                      'loadingmapa', 'mapa', 'casa', 'nazare1']) {
    if (!data.scenes[cena]) continue;
    const {texGuids} = collectSceneAssets(cena);
    for (const g of texGuids) if (!game.textures.has(g)) loadTexture(g);
  }
  document.getElementById('botao-jogar').addEventListener('click', async () => {
    document.getElementById('inicio').hidden = true;
    game.started = true;
    const startScene = new URLSearchParams(location.search).get('cena') || 'cenaobb';
    await game.loadScene(game.data.scenes[startScene] ? startScene : 'logos');
  });
}
boot();
