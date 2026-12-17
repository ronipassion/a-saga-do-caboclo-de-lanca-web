'use strict';
/* Comportamentos reimplementados a partir do codigo decompilado do jogo original.
   Cada entrada espelha um MonoBehaviour (kit Advanced Platformer 2D, EasyTouch
   e scripts proprios em UnityScript/C#). A engine (engine.js) chama
   start/update/onTriggerEnter/onCollisionEnter e fornece b.obj, b.fields, b.game. */
const B = {};
window.Behaviors = B;

function ref(b, v) { return b.game.ref(v); }
function setA(b, v, on) { const o = ref(b, v); if (o) o.setActive(on); }
function fieldObj(b, name) { return ref(b, b.fields[name]); }

/* ---------- scripts simples de cena/fluxo ---------- */
B['TargetFrameRate'] = {};
B['Resolution'] = {};
B['kursos'] = {};
B['DownloadObbExample'] = { start(b) { b.game.loadScene('logos'); } };

// botoes do menu/mapa (chamados pelos onClick do Unity UI)
function btsGo(b, scene, somField) {
  setA(b, b.fields.carregando, true);
  if (somField && b.fields[somField]) {
    const p = b.obj.worldPos();
    const t = b.game.instantiateRef(b.fields[somField], p.x, p.y);
    if (t) t.persist = true;
  }
  b.game.loadScene(scene);
}
B['bts'] = { methods: {
  mapa(b) { btsGo(b, 'loadingmapa'); },
  nazare(b) { btsGo(b, 'casa', 'som'); },
  olinda(b) { btsGo(b, 'loading 1', 'som2'); },
  noronha(b) { btsGo(b, 'loading 2', 'som3'); },
  recife(b) { btsGo(b, 'loading 3', 'som4'); },
  caruaru(b) { btsGo(b, 'loading 4', 'som'); },
  sair(b) { b.game.loadScene('menu'); },
  jogar(b) { btsGo(b, 'loadingmapa'); },
  opcoes(b) { b.game.openConfig(); },
  creditos(b) { b.game.loadScene('creditos'); },
}};
// lojinhas de Caruaru: bolo 30, danca 100, bacamarte 60 cajus
function loja(preco) { return { methods: {
  sim(b) { const moedas = b.game.prefs.get('moeda', 0);
    if (moedas < preco) return;
    b.game.prefs.set('moeda', moedas - preco);
    setA(b, b.fields.grupo, true); setA(b, b.fields.grupoff, false);
    setA(b, b.fields.renderon, true); setA(b, b.fields.agradece, true);
    setA(b, b.fields.renderoff, false); setA(b, b.fields.off, false);
  },
  nao(b) { setA(b, b.fields.off, false); },
}}; }
B['bts1'] = loja(30); B['bts2'] = loja(100); B['bts3'] = loja(60);

// progresso salvo (PlayerPrefs -> localStorage)
B['MenuLevelLockChip'] = { start(b) {
  const f = b.fields;
  for (let i = 1; i <= 4; i++) {
    if (b.game.prefs.get('SavedLevel' + i, 0) >= i) setA(b, f['level' + i], true);
  }
}};

// trilhas persistentes entre cenas
B['Trilha'] = { start(b) { b.obj.persist = true; } };
for (const [n, tag] of [['DestroyTrilha','xanha'],['DestroyTrilha1','xanha2'],
                        ['DestroyTrilha2','xanha3'],['DestroyTrilha3','xanha4']]) {
  B[n] = { start(b) { b.game.destroyByTag(tag, b.obj); } };
}

// pause (Esc / P / botao do controle)
B['pause'] = {
  start(b) { b.state.paused = false; },
  update(b) {
    if (b.game.input.pressed('Escape') || b.game.input.pressed('KeyP')) {
      b.state.paused = !b.state.paused;
      b.game.timeScale = b.state.paused ? 0 : 1;
      setA(b, b.fields.ligando, b.state.paused);
    }
  },
  methods: {
    voltar(b) { b.state.paused = false; b.game.timeScale = 1;
      setA(b, b.fields.ligando, false); },
    mapa(b) { b.game.timeScale = 1; b.game.loadScene('loadingmapa'); },
    menu(b) { b.game.timeScale = 1; b.game.loadScene('menu'); },
  }
};

/* Scripts simples (ativar*, ONeOFF*, Trigger*, transicoes, mudando*...) vem da
   tabela gerada do codigo decompilado; ver tools/gerar_tabela_scripts.py. */
function executarAcoes(b, actions) {
  let delay = 0;
  for (const a of actions) {
    if (a[0] === 'wait') { delay += a[1]; continue; }
    const run = () => {
      if (b.obj.destroyed && a[0] === 'instantiate') return;
      if (a[0] === 'active') setA(b, b.fields[a[1]], a[2]);
      else if (a[0] === 'destroy') {
        const o = a[1] === 'gameObject' ? b.obj : fieldObj(b, a[1]);
        if (o) b.game.destroy(o);
      } else if (a[0] === 'instantiate') {
        const p = b.obj.worldPos(); b.game.instantiateRef(b.fields[a[1]], p.x, p.y);
      } else if (a[0] === 'scene') b.game.loadScene(a[1]);
      else if (a[0] === 'pref') b.game.prefs.set(a[1], a[2]);
      else if (a[0] === 'compEnabled') {
        const o = a[1] ? fieldObj(b, a[1]) : b.obj;
        if (o) o.setCompEnabled(a[2], a[3]);
      }
    };
    if (delay > 0) b.game.after(delay, run, b.obj); else run();
  }
  return delay;
}
for (const [name, def] of Object.entries(window.TabelaScripts || {})) {
  if (B[name]) continue;
  const extra = (name === 'CENANOVO' || name === 'CENANOVO1')
    ? [['scene', null]] : [];
  const run = b => {
    const acts = def.actions.concat(extra.map(a => ['scene', b.fields.levelToLoad]));
    return executarAcoes(b, acts);
  };
  if (def.trigger === 'trigger') B[name] = { onTriggerEnter(b, o) { if (o.isPlayer) run(b); } };
  else if (def.trigger === 'triggerStay') B[name] = { onTriggerStay(b, o) { if (o.isPlayer) run(b); } };
  else if (def.trigger === 'collision') B[name] = { onCollisionEnter(b, o) { if (o.isPlayer) run(b); } };
  else if (def.trigger === 'select') B[name] = { onSelect: run };
  else if (def.trigger === 'repeat') B[name] = { start(b) {
    const total = Math.max(0.05, run(b));
    b.game.every(total, () => run(b), b.obj);
  }};
  else B[name] = { start: run };
}

/* ---------- coletaveis, moedas, HUD ---------- */
B['ScoreMoeda'] = B['ScoreMoeda1'] = B['ScoreMoeda2'] = {
  start(b) { b.state.valor = b.game.prefs.get('moeda', 0); },
  gui(b, ctx) {
    const f = b.fields;
    const tex = f.textureToDisplay && f.textureToDisplay.$g;
    if (tex) b.game.drawGuiTexture(ctx, tex, 16, 14, 44, 44);
    ctx.save();
    ctx.font = '34px Slapstick, sans-serif'; ctx.fillStyle = '#fff';
    ctx.strokeStyle = 'rgba(0,0,0,.6)'; ctx.lineWidth = 4;
    const txt = String(b.game.prefs.get('moeda', 0));
    ctx.strokeText(txt, 68, 50); ctx.fillText(txt, 68, 50);
    ctx.restore();
  }
};
B['pegandoCAJU'] = { onTriggerEnter(b, o) { if (!o.isPlayer) return;
  b.game.prefs.set('moeda', b.game.prefs.get('moeda', 0) + 1);
  if (b.fields.efeito) { const p = b.obj.worldPos(); b.game.instantiateRef(b.fields.efeito, p.x, p.y); }
  b.game.destroy(b.obj);
}};
B['municawo'] = {}; // HUD de municao e atualizado pelo jogador (fillAmount)
B['CENANOVO1'] = { onTriggerEnter(b, o) { if (!o.isPlayer) return;
  if (b.fields.levelToLoad) b.game.loadScene(b.fields.levelToLoad); } };
B['mapa1'] = { onTriggerEnter(b, o) { if (o.isPlayer) b.game.loadScene('loadingmapa'); } };
B['destroyCLONE'] = { start(b) { b.game.after(1, () => b.game.destroy(b.obj), b.obj); } };
B['ativar19'] = { update(b) { const a = fieldObj(b, 'arma');
  const c = a && a.comp('carangaaparece2'); if (c) c.enabled = false; } };
B['APSampleCollectable'] = B['APSampleCollectable1'] = {
  onTriggerEnter(b, o) { if (!o.isPlayer) return;
    const player = o.comp('APSamplePlayer');
    if (player) {
      if (b.fields.m_life) player.heal(b.fields.m_life);
      if (b.fields.m_ammo) player.addAmmo(b.fields.m_ammo);
    }
    const som = fieldObj(b, 'som'); if (som && som.audio) som.audio.play();
    b.game.destroy(b.obj);
  }
};
B['APSampleGUI'] = {};

/* ---------- camera ---------- */
B['Camera2DFollow'] = {
  start(b) { b.state.lastX = null; b.state.lookAhead = 0; },
  update(b, dt) {
    const target = fieldObj(b, 'target') || b.game.player();
    if (!target) return;
    const tp = target.worldPos();
    const f = b.fields;
    if (b.state.lastX === null) b.state.lastX = tp.x;
    const dx = tp.x - b.state.lastX;
    if (Math.abs(dx) > (f.lookAheadMoveThreshold || 0.1))
      b.state.lookAhead = (f.lookAheadFactor || 0) * Math.sign(dx);
    else {
      const step = dt * (f.lookAheadReturnSpeed || 0.5);
      b.state.lookAhead = Math.abs(b.state.lookAhead) <= step ? 0
        : b.state.lookAhead - Math.sign(b.state.lookAhead) * step;
    }
    const desiredX = tp.x + b.state.lookAhead;
    const desiredY = Math.max(tp.y, f.yPosRestriction != null ? f.yPosRestriction : -Infinity);
    const cur = b.obj.worldPos();
    const damping = f.damping || 0;
    if (damping <= 0.001) b.obj.setWorldPos(desiredX, desiredY);
    else {
      const k = 1 - Math.exp(-dt / damping);
      b.obj.setWorldPos(cur.x + (desiredX - cur.x) * k, cur.y + (desiredY - cur.y) * k);
    }
    b.state.lastX = tp.x;
  }
};
B['SmoothFollow'] = B['Camera2DFollow'];
B['Parallaxing'] = {
  start(b) { const c = b.game.cameraObj(); b.state.camX = c ? c.worldPos().x : 0;
             b.state.x = b.obj.worldPos().x; b.state.y = b.obj.worldPos().y; },
  update(b) { const c = b.game.cameraObj(); if (!c) return;
    const f = b.fields, ratio = f.parallaxEffect != null ? f.parallaxEffect : 0.5;
    const p = b.obj.worldPos();
    b.obj.setWorldPos(b.state.x + (c.worldPos().x - b.state.camX) * ratio, p.y);
  }
};
B['APParallaxScrolling'] = B['Parallaxing'];
B['CameraShake'] = {};

/* ---------- jogador ---------- */
// APCharacterController + APCharacterMotor: plataforma 2D com os parametros
// serializados da cena (velocidade, gravidade, pulo, wall jump, ataques).
B['APCharacterMotor'] = {};
B['APCharacterController'] = {
  start(b) {
    const f = b.fields, basic = f.m_basic || {};
    b.state.vx = 0; b.state.vy = 0; b.state.grounded = false;
    b.state.facing = 1; b.state.attackTime = 0; b.state.attackIndex = -1;
    b.state.coyote = 0; b.state.jumpBuffer = 0; b.state.wallDir = 0;
    b.state.ammo = (f.m_attacks.m_attacks || []).map(a => a.m_ammo);
    b.state.maxAmmo = b.state.ammo.slice();
    b.obj.isPlayer = true;
    // direcao inicial pelo sinal da escala do Render
    const render = b.obj.findChild('Render');
    if (render && render.scale.x < 0) b.state.facing = -1;
    b.game.registerPlayer(b);
  },
  update(b, dt) { b.game.updatePlayer(b, dt); }
};
B['APSamplePlayer'] = {
  start(b) {
    b.state.life = b.fields.m_life; b.state.maxLife = b.fields.m_life;
    b.state.godUntil = 0; b.state.dead = false;
    b.heal = n => { b.state.life = Math.min(b.state.maxLife, b.state.life + n); syncBars(b); };
    b.addAmmo = n => { const c = b.obj.comp('APCharacterController');
      if (c) { c.state.ammo[0] = Math.min(c.state.maxAmmo[0], c.state.ammo[0] + n); syncBars(b); } };
    b.isGodMode = () => b.game.time < b.state.godUntil;
    b.onHit = (damage, fromX) => {
      if (b.state.dead || b.isGodMode()) return;
      b.state.life -= damage; syncBars(b);
      const som = b.obj.findChild('SOM CABOCLO APANHANDO');
      if (som && som.audio) som.audio.play();
      if (b.state.life <= 0) { killPlayer(b); return; }
      b.state.godUntil = b.game.time + (b.fields.m_godModeTimeWhenHit || 0.3);
      const c = b.obj.comp('APCharacterController');
      if (c) {
        const imp = b.fields.m_hitImpulse || {x: 8, y: 12};
        const dir = b.obj.worldPos().x >= fromX ? 1 : -1;
        c.state.vx = imp.x * dir; c.state.vy = imp.y; c.state.grounded = false;
      }
      if (b.obj.animator) b.obj.animator.setBool('GodMode', true);
      b.game.after(b.fields.m_godModeTimeWhenHit || 0.3, () => {
        if (b.obj.animator) b.obj.animator.setBool('GodMode', false);
      }, b.obj);
    };
    syncBars(b);
  }
};
function syncBars(b) {
  const f = b.fields;
  const hp = ref(b, f.healthBar);
  if (hp) hp.setFillAmount(Math.max(0, b.state.life / b.state.maxLife));
  const am = ref(b, f.ammow);
  const c = b.obj.comp('APCharacterController');
  if (am && c && c.state.maxAmmo && c.state.maxAmmo[0] > 0)
    am.setFillAmount(Math.max(0, c.state.ammo[0] / c.state.maxAmmo[0]));
}
function killPlayer(b) {
  if (b.state.dead) return;
  b.state.dead = true;
  b.state.godUntil = Infinity; // morto nao leva mais dano
  setA(b, b.fields.aeer, false);
  setA(b, b.fields.renderr, false);
  setA(b, b.fields.arma, true);
  if (b.fields.amorte) { const p = b.obj.worldPos(); b.game.instantiateRef(b.fields.amorte, p.x, p.y); }
  if (b.obj.animator && b.fields.m_animDie) b.obj.animator.play(b.fields.m_animDie);
  b.game.setPlayerControl(false);
  const scene = b.game.currentScene;
  // renascimento em tempo real: nao depende de timer do jogo, pausa nem
  // do objeto continuar ativo (era o limbo invisivel levando dano)
  setTimeout(() => b.game.loadScene(scene),
    (b.fields.m_waitTimeAfterDie || 1) * 1000);
}
B['APHitZone'] = {};

/* inimigo que ja entrou no quadro nao sai dele com a camera travada
   (arena): respeita as margens para nao travar o jogo fora de alcance */
function clampCamera(b, sempre) {
  const v = b.game.view; if (!v) return;
  const cam = b.game.cameraObj(); if (!cam) return;
  const follow = cam.behaviors.find(x => x.script === 'Camera2DFollow');
  const p = b.obj.worldPos();
  const halfW = 640 / v.px;
  const dentro = Math.abs(p.x - v.camX) < halfW - 0.5;
  if (dentro) b.state.visto = true;
  if (!b.state.visto) return;
  if (!sempre && follow && follow.enabled) return;
  const x = Math.max(v.camX - halfW + 1.2, Math.min(v.camX + halfW - 1.2, p.x));
  if (x !== p.x) b.obj.setWorldPos(x, p.y);
}

/* ---------- inimigos ---------- */
function blobBehavior() {
  return {
    start(b) {
      const p = b.obj.worldPos();
      b.state.startX = p.x; b.state.startY = p.y;
      b.state.life = b.fields.m_life; b.state.maxLife = b.fields.m_life;
      b.state.dir = b.fields.m_faceRightOrUp ? 1 : -1;
      b.state.lastHit = -1; b.state.dead = false;
      b.state.spawnY = p.y;
      const bar0 = ref(b, b.fields.healthBar);
      if (bar0) { bar0.setFillAmount(1);
        if (bar0.image) bar0.image.enabled = true; }
      b.addHitDamage = amount => {
        if (b.state.dead) return false;
        b.state.life -= amount;
        const bar = ref(b, b.fields.healthBar);
        if (bar && b.state.maxLife > 0) bar.setFillAmount(Math.max(0, b.state.life / b.state.maxLife));
        setA(b, b.fields.lapadinha, true);
        // hi(): desliga o colisor de dano por 0,2s
        const off = fieldObj(b, 'offdamage');
        if (off) { off.setCollidersEnabled(false);
          b.game.after(0.2, () => off.setCollidersEnabled(true), b.obj); }
        if (b.fields.AiZ !== undefined) {}
        const aiz = b.obj.comp('AiZ'), wait = b.obj.comp('waitaiz');
        if (aiz) aiz.enabled = false;
        if (wait) wait.enabled = true;
        if (b.state.life <= 0) blobDie(b);
        return true;
      };
    },
    update(b, dt) {
      if (b.state.dead) return;
      const f = b.fields;
      // barra sempre coerente com a vida (nunca preta com vida cheia)
      const bar = ref(b, f.healthBar);
      if (bar && b.state.maxLife > 0) {
        const want = Math.max(0, b.state.life / b.state.maxLife);
        if (bar.image && Math.abs((bar.image.fields.m_FillAmount || 0) - want) > 0.01)
          bar.setFillAmount(want);
      }
      // inimigo nunca fica abaixo do solo alcancavel
      const wp = b.obj.worldPos();
      let floorY = b.state.spawnY != null ? b.state.spawnY - 4 : wp.y;
      if (!f.m_moveHorizontal && f.m_moveMinOffset && f.m_moveMinOffset < 1000)
        floorY = Math.min(floorY, b.state.startY - f.m_moveMinOffset - 0.5);
      if (wp.y < floorY) b.obj.setWorldPos(wp.x, floorY);
      clampCamera(b, false);
      if (!f.m_moveSpeed) return;
      const p = b.obj.worldPos();
      if (f.m_moveHorizontal) {
        let x = p.x + b.state.dir * f.m_moveSpeed * dt;
        if (x >= b.state.startX + f.m_moveMaxOffset) { x = b.state.startX + f.m_moveMaxOffset; flipBlob(b); }
        else if (x <= b.state.startX - f.m_moveMinOffset) { x = b.state.startX - f.m_moveMinOffset; flipBlob(b); }
        b.obj.setWorldPos(x, p.y);
      } else {
        let y = p.y + b.state.dir * f.m_moveSpeed * dt;
        if (y >= b.state.startY + f.m_moveMaxOffset) { y = b.state.startY + f.m_moveMaxOffset; b.state.dir *= -1; }
        else if (y <= b.state.startY - f.m_moveMinOffset) { y = b.state.startY - f.m_moveMinOffset; b.state.dir *= -1; }
        b.obj.setWorldPos(p.x, y);
      }
    },
    onPlayerTouch(b, player, fromAbove) {
      if (b.state.dead) return;
      const now = b.game.time;
      if (now < b.state.lastHit + 0.1) return;
      b.state.lastHit = now;
      const sp = player.comp('APSamplePlayer');
      if (sp && sp.isGodMode && sp.isGodMode()) return;
      if (fromAbove) {
        const c = player.comp('APCharacterController');
        if (c) c.state.vy = 11;
        if (sp && sp.fields.m_jumpDamage) b.addHitDamage(sp.fields.m_jumpDamage);
      } else if (sp && sp.onHit) {
        sp.onHit(b.fields.m_touchDamage || 1, b.obj.worldPos().x);
      }
    }
  };
}
function flipBlob(b) {
  b.state.dir *= -1;
  b.obj.scale.x *= -1;
}
function blobDie(b) {
  b.state.dead = true;
  const f = b.fields;
  b.obj.setCollidersEnabled(false);
  const lap = fieldObj(b, 'lapadinha'); if (lap) b.game.destroy(lap);
  if (f.ativa1) { setA(b, f.ativa, false); setA(b, f.ativa1, true); }
  else setA(b, f.ativa, true);
  setA(b, f.canvass, false);
  setA(b, f.sommorrendo, true);
  setA(b, f.parede, false);
  setA(b, f.barra, false);
  setA(b, f.controle, false);
  setA(b, f.felicidade, true);
  setA(b, f.botaofelicidade, true);
  setA(b, f.spawn, true);
  const db = fieldObj(b, 'disableboneco') || fieldObj(b, 'disablepapan');
  if (db) b.game.destroy(db);
  if (f.explosion) { const p = b.obj.worldPos(); b.game.instantiateRef(f.explosion, p.x, p.y); }
  const shake = fieldObj(b, 'camerashake');
  if (shake && shake.animator) shake.animator.enabled = true;
  // hii(): cajus aparecem 0,7s depois
  b.game.after(0.7, () => {
    for (const k of ['caju','caju2','caju3','caju4','caju5']) setA(b, f[k], true);
  }, b.obj);
  if (b.obj.animator) { /* animacao de morte do proprio controlador, se houver */ }
}
for (const n of ['APSampleBlob','APSampleBlob1','APSampleBlob2','APSampleBlob3',
  'APSampleBlob4','APSampleBlob5','APSampleBlob6','APSampleBlob7','APSampleBlob8',
  'APSampleBlob9','APSampleBlob10','APSampleBlob11','APSampleBlob12','APSampleBlob13',
  'APSampleBlob14','APSampleBlob15','APSampleBlob16']) B[n] = blobBehavior();

B['AiZ'] = { start(b) { b.state.spawnY = b.obj.worldPos().y; },
  update(b, dt) {
  const target = fieldObj(b, 'target') || b.game.player();
  if (!target) return;
  const p = b.obj.worldPos(), t = target.worldPos();
  const dx = t.x - p.x, dy = t.y - p.y;
  const dist = Math.hypot(dx, dy);
  if (dist > 1) {
    const speed = b.fields.speed || 3;
    // caboclo: 2,32 de altura; metade da altura a partir dos pes = o
    // centro dele. Mosquito nunca abaixo disso (nada de colado no chao)
    const jogador = b.game.player();
    const caixa = jogador && typeof playerAABB === 'function'
      ? playerAABB(jogador) : null;
    const piso = Math.max((caixa ? (caixa.y0 + caixa.y1) / 2 : t.y) + 0.3,
      (b.state.spawnY != null ? b.state.spawnY : p.y) - 1.7);
    const ny = Math.max(p.y + dy / dist * speed * dt, piso);
    b.obj.setWorldPos(p.x + dx / dist * speed * dt, ny);
    clampCamera(b, true);
    // sprite natural olha p/ a direita: escala +1 indo p/ direita
    if (dx !== 0) b.obj.scale.x = Math.abs(b.obj.scale.x) * (dx > 0 ? 1 : -1) *
      (b.state.flipSign || 1);
  }
}};
B['waitaiz'] = { start(b) { b.enabled = false; },
  onEnable(b) { b.game.after(0.35, () => {
    const aiz = b.obj.comp('AiZ'); if (aiz) aiz.enabled = true; b.enabled = false;
  }, b.obj); } };

B['Enemy1Fire'] = B['Enemy1Fire1'] = B['Enemy1Fire2'] = {
  start(b) { b.state.last = -10; },
  update(b) {
    const freq = b.fields.fireFreq || 2;
    if (b.game.time <= b.state.last + freq) return;
    b.state.last = b.game.time;
    const p = b.obj.worldPos();
    if (b.fields.enemyLaser) b.game.instantiateRef(b.fields.enemyLaser, p.x, p.y);
    if (b.fields.efeito) b.game.instantiateRef(b.fields.efeito, p.x, p.y);
  }
};
B['Enemy1LaserMov'] = B['Enemy1LaserMov1'] = {
  start(b) { b.state.vx = b.fields.speed || b.fields.velocidade || -6; },
  update(b, dt) { const p = b.obj.worldPos();
    b.obj.setWorldPos(p.x + b.state.vx * dt, p.y); }
};
B['APBullet'] = {
  start(b) {
    b.state.life = b.fields.m_lifeTime || 1;
    b.state.dir = b.state.dir || (b.fields.m_faceRight ? 1 : -1);
  },
  update(b, dt) {
    b.state.life -= dt;
    if (b.state.life <= 0) { b.game.destroy(b.obj); return; }
    const p = b.obj.worldPos();
    b.obj.setWorldPos(p.x + b.state.dir * (b.fields.m_velocity || 10) * dt, p.y);
  },
  onTriggerEnter(b, other) {
    if (other.isPlayer) return;
    const blob = other.blobComp && other.blobComp();
    if (blob && blob.addHitDamage) {
      blob.addHitDamage(b.fields.m_hitDamage || 1);
      b.game.destroy(b.obj);
    }
  }
};

/* ---------- objetos de fase ---------- */
B['APSampleSpikes'] = { onTriggerEnter(b, o) { if (!o.isPlayer) return;
  const sp = o.comp('APSamplePlayer');
  if (sp && sp.onHit) sp.onHit(b.fields.m_touchDamage || 1, b.obj.worldPos().x);
}};
B['APSampleCrate'] = B['APSampleCrate1'] = {
  start(b) { b.state.life = 1; b.state.dead = false;
    b.addHitDamage = () => { if (b.state.dead) return false; b.state.dead = true;
      setA(b, b.fields.coletavel, true); b.obj.setActive(false); return true; };
  }
};
B['APSampleMovingObject'] = {
  start(b) { const p = b.obj.worldPos(); b.state.x0 = p.x; b.state.y0 = p.y;
    b.state.dir = b.fields.m_moveRightOrUp ? 1 : -1; b.state.prev = p; },
  update(b, dt) {
    const f = b.fields, p = b.obj.worldPos();
    b.state.prev = {x: p.x, y: p.y};
    if (f.m_moveHorizontal) {
      let x = p.x + b.state.dir * (f.m_speedMax || 3) * dt;
      if (x >= b.state.x0 + f.m_maxOffset) { x = b.state.x0 + f.m_maxOffset; b.state.dir = -1; }
      if (x <= b.state.x0 - f.m_minOffset) { x = b.state.x0 - f.m_minOffset; b.state.dir = 1; }
      b.obj.setWorldPos(x, p.y);
    } else {
      let y = p.y + b.state.dir * (f.m_speedMax || 3) * dt;
      if (y >= b.state.y0 + f.m_maxOffset) { y = b.state.y0 + f.m_maxOffset; b.state.dir = -1; }
      if (y <= b.state.y0 - f.m_minOffset) { y = b.state.y0 - f.m_minOffset; b.state.dir = 1; }
      b.obj.setWorldPos(p.x, y);
    }
    b.state.dx = b.obj.worldPos().x - b.state.prev.x;
    b.state.dy = b.obj.worldPos().y - b.state.prev.y;
  }
};
B['APCarrier'] = {}; // movimento vem do Animator; engine carrega o jogador
B['APSampleFallingPlatform'] = {
  start(b) { b.state.falling = false; b.state.vy = 0; b.state.y0 = b.obj.worldPos().y; },
  onPlayerLand(b) { if (b.state.falling || b.state.armed) return; b.state.armed = true;
    b.game.after(b.fields.m_timeBeforeFall || 1, () => { b.state.falling = true; }, b.obj); },
  update(b, dt) { if (!b.state.falling) return;
    b.state.vy -= (b.fields.m_fallingPower || 10) * dt;
    const p = b.obj.worldPos();
    b.obj.setWorldPos(p.x, p.y + b.state.vy * dt);
    if (b.state.y0 - p.y > (b.fields.m_maxFallLength || 30)) b.obj.setActive(false);
  }
};
B['APSampleMovePlatformOnLand'] = {
  onPlayerLand(b) { if (b.state.armed) return; b.state.armed = true;
    b.game.after(b.fields.m_timeBeforeStartsMove || 1, () => {
      if (b.obj.animator) { b.obj.animator.enabled = true;
        if (b.fields.m_anim) b.obj.animator.play(b.fields.m_anim); }
    }, b.obj); }
};
B['APJumper'] = { onTriggerEnter(b, o) { if (!o.isPlayer) return;
  const c = o.comp('APCharacterController'); if (!c) return;
  const ang = (b.fields.m_impulseDirection || 90) * Math.PI / 180;
  const power = b.fields.m_impulsePower || 18;
  c.state.vx = Math.cos(ang) * power; c.state.vy = Math.sin(ang) * power;
  c.state.grounded = false;
  if (b.obj.animator && b.fields.m_animation) b.obj.animator.play(b.fields.m_animation);
}};
B['APLadder'] = { ladder: true };
B['APRailings'] = { railings: true };
B['APEdgeGrab'] = {};
B['APMaterial'] = {};
B['TeleportPad'] = { onTriggerEnter(b, o) { if (!o.isPlayer) return;
  const pads = b.game.objectsWithComp('TeleportPad').filter(x => x !== b.obj);
  if (!pads.length || b.state.cooldown > b.game.time) return;
  const dest = pads[0], p = dest.worldPos();
  const dc = dest.comp('TeleportPad'); if (dc) dc.state.cooldown = b.game.time + 1;
  o.setWorldPos(p.x, p.y + 1);
}};
B['APSampleDoor'] = {};
B['APSampleLoadLevel'] = { onTriggerEnter(b, o) { if (o.isPlayer && b.fields.m_level)
  b.game.loadScene(b.fields.m_level); } };
B['APSampleRestartOnDie'] = {};

/* ---------- chefes / sequencias ---------- */
B['timer'] = B['timer1'] = {
  start(b) { b.state.left = b.script === 'timer' ? 10 : 3; },
  update(b, dt) {
    b.state.left -= dt;
    const t = ref(b, b.fields.text);
    if (t) t.setText(String(Math.round(b.state.left)));
    if (b.state.left < (b.script === 'timer' ? -1 : 0)) setA(b, b.fields.bomba, true);
  }
};
// changee: ciclo de teletransporte/explosao do chefe (tempos do original)
B['changee'] = { start(b) {
  const seq = [[4,'teleporty',true],[0.5,'teleporty',false],[0,'explosion',true],
    [3,'teleporty',true],[0,'explosion',false],[0.5,'explosion',true],[0,'teleporty',false],
    [4,'teleporty',true],[0,'explosion',false],[0.5,'explosion',true],[0,'teleporty',false],
    [3,'teleporty',true],[0,'explosion',false],[0.5,'explosion',true],[0,'teleporty',false]];
  let delay = 0;
  for (const [wait, field, on] of seq) { delay += wait;
    b.game.after(delay, () => setA(b, b.fields[field], on), b.obj); }
  b.game.every(delay + 0.5, () => {
    let d = 0;
    for (const [wait, field, on] of seq) { d += wait;
      b.game.after(d, () => setA(b, b.fields[field], on), b.obj); }
  }, b.obj);
}};
B['MasterSpawnScript'] = { start(b) {
  const f = b.fields;
  const points = (f.spawnPoints || []).map(v => ref(b, v)).filter(Boolean);
  const enemies = f.enemyPrefabs || (f.enemy ? [f.enemy] : []);
  if (!points.length || !enemies.length) return;
  let count = 0; const total = f.defaultSpawnNumber || 5;
  const spawn = () => {
    if (count++ >= total) return;
    const pt = points[Math.floor(Math.random() * points.length)].worldPos();
    const enemy = enemies[Math.floor(Math.random() * enemies.length)];
    b.game.instantiateRef(enemy, pt.x, pt.y);
    const wait = (f.yieldTimeMin || 2) + Math.random() * ((f.yieldTimeMax || 4) - (f.yieldTimeMin || 2));
    b.game.after(wait, spawn, b.obj);
  };
  spawn();
}};
B['olindapessoas'] = { onTriggerEnter(b, o) { if (!o.isPlayer) return;
  setA(b, b.fields.some, true); setA(b, b.fields.nevoa, false);
  setA(b, b.fields.triste, false); setA(b, b.fields.feliz, true);
}};

/* ---------- EasyTouch (entrada tratada pela engine) ---------- */
B['ETCInput'] = {}; B['ETCJoystick'] = {}; B['ETCButton'] = {};
B['APEasyTouchJoystick'] = {}; B['APEasyTouchButton'] = {};

B['carangaaparece'] = { onTriggerStay(b, o) { if (!o.isPlayer) return;
  setA(b, b.fields.on, true);
  setA(b, b.fields.off, false); setA(b, b.fields.off1, false); } };
B['carangaaparece1'] = { onTriggerStay(b, o) { if (!o.isPlayer) return;
  setA(b, b.fields.on, true); setA(b, b.fields.off, false);
  setA(b, b.fields.off1, false); setA(b, b.fields.some, false);
  setA(b, b.fields.estrelas, true); } };
B['carangaaparece2'] = { update(b) {
  setA(b, b.fields.on, b.game.input.axisY() < -0.3); } };
B['carangaaparece3'] = { update(b) {
  if (b.game.input.pressed('Escape')) b.game.loadScene('menu'); } };
