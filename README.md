# A Saga do Caboclo de Lança — recompilação web

Versão jogável no navegador, reconstruída a partir do APK Android original
(`A+Saga+do+Caboclo+de+Lança_1.0.3_APKPure.xapk`, Unity 5.5.0f3,
Perna Cabeluda Games / Cabra Quente Filmes).

## Jogar agora

Versão publicada e jogável no navegador:
https://muse.ai/s/a-saga-do-caboclo-de-lanca-xyo7nxwkxh7xkoq/MaOHegL0A1_KFD1GOpvXe0VlDSlpY8EJCtiWwEd1xZc

## Como rodar localmente

Sirva esta pasta com qualquer servidor estático e abra `index.html`:

```bash
python3 -m http.server 8000
# http://localhost:8000
```

Também funciona hospedando a pasta inteira em Netlify, Vercel, GitHub Pages
ou similar (é só HTML/CSS/JS + assets, sem build e sem backend).
Abrir o `index.html` direto do disco (`file://`) pode bloquear a leitura dos
JSONs em alguns navegadores; prefira um servidor local ou hospedagem.

Dica: `index.html?cena=nazare1` abre direto numa cena (menu, mapa, casa,
nazare1–4, nazareluta, caruaru, olinda1–3, olindaluta, noronha1–5,
noronhaluta, recife1–4, recifeluta, final, creditos).

## Controles

Botão ⚙ (canto superior direito) abre a **configuração de controles**, com
duas opções salvas no navegador:

- **Teclado e mouse** (adaptado): A/D ou ←/→ movem; Espaço ou W pula
  (wall jump encostando na parede); J ou clique esquerdo = lapada;
  K ou clique direito = magia da lança; L ou clique do meio = recarregar;
  W/S sobe/desce escadas e trilhos; setas + Enter navegam nos menus e no
  mapa; Esc/P pausa. Os botões de toque ficam escondidos.
- **Touchscreen** (lógica original do Android): joystick virtual e botões
  originais do EasyTouch, com os mesmos desenhos e posições do aplicativo.

Progresso (fases liberadas e cajus/moedas) é salvo em `localStorage`,
equivalente ao `PlayerPrefs` original.

## O que foi extraído e como a recomp funciona

Do XAPK foram extraídos o APK + OBB, remontados os `sharedassets` e
exportado um projeto Unity legível (AssetRipper). Daí saíram:

- 41 cenas, 1.635 sprites, 1.638 texturas, 51 trilhas/sons, 218 clipes de
  animação, 188 controladores, 26 prefabs e a fonte do jogo;
- o código C#/UnityScript decompilado das DLLs Mono (em `codigo-original/`).

Como o projeto é Unity 5.5 (2016), em vez de recompilar no editor a recomp
usa uma **engine web própria em JavaScript/Canvas2D** (`js/engine.js`) que
interpreta os dados extraídos (`data/jogo.json`, gerado por
`tools/converter.py`): hierarquia, sprites e camadas de desenho, animadores,
Canvas/UI, áudio, colisores e os campos serializados de cada script.
Os comportamentos foram reimplementados em `js/behaviors.js` a partir do
código decompilado (kit Advanced Platformer 2D, EasyTouch e scripts
próprios); os scripts simples repetidos (ativar*, ONeOFF*, Trigger*,
transições) viram uma tabela gerada do fonte em `js/tabela-scripts.js`
(`tools/gerar_tabela_scripts.py`).

Texturas foram convertidas para WebP e áudios para MP3
(`tools/converter_assets.py`), com carregamento preguiçoso por cena.
Tamanho total: ~58 MB (o XAPK tinha 138 MB).

## Estrutura

```
index.html          tela do jogo + configuração de controles
css/jogo.css
js/engine.js        engine (render, física, UI, áudio, entrada)
js/behaviors.js     comportamentos reimplementados
js/tabela-scripts.js  tabela gerada dos scripts simples
data/jogo.json      cenas/prefabs/sprites/clipes extraídos
data/assets.json    mapa GUID -> arquivo web
assets/             texturas (WebP), áudio (MP3), fonte, ícone
codigo-original/    código decompilado do APK (referência)
tools/              conversores que geraram data/ e assets/
```

## Limitações conhecidas

- Física de plataforma é uma reimplementação aproximada do kit original
  (sem edge-grab completo; escadas/trilhos simplificados).
- Alguns efeitos de chefe e sequências foram aproximados a partir dos
  tempos e campos do código decompilado.
- A barra de vida usa vida/máximo (o original decrementava por
  `2.1 * deltaTime`, um bug que quase não mexia na barra).
