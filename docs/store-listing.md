# Material de submissão às lojas

Textos prontos para colar nos formulários da Microsoft Edge Add-ons, Chrome Web
Store e Firefox AMO, mais o roteiro dos screenshots.

> **O que já vem do código.** O nome e a descrição curta que as lojas exibem são
> lidos do `manifest.json` via `__MSG_appName__` e `__MSG_appDesc__`, ou seja,
> saem dos 11 dicionários em `extension/_locales/`. Você não digita isso no formulário
> em nenhuma das três lojas — já está localizado.
>
> **Limites de caracteres mudam.** Os que aparecem aqui são os que valiam quando
> este documento foi escrito. Confirme no formulário; se um campo reclamar, o
> texto abaixo tem folga para cortar.

---

## 1. Metadados comuns

| Campo | Valor |
|---|---|
| Nome | `SnapLocal` |
| Categoria | Produtividade (Edge/Chrome) · Photos & Media (AMO) |
| Site | `https://github.com/Peiterc/snaplocal` |
| Política de privacidade | `https://peiterc.github.io/snaplocal/privacy.html` |
| Suporte | `https://github.com/Peiterc/snaplocal/issues` |
| Licença | GPL-3.0 |
| Idiomas | en, pt_BR, pt, es, fr, it, de, ru, pl, tr, id |

### Propósito único (exigido pela Chrome Web Store)

> SnapLocal captures screenshots of web pages and lets the user annotate, blur or
> redact them locally, then copy or save the result. It does not transmit any
> data.

---

## 2. Descrição longa — inglês

```
SnapLocal is a screenshot tool that never phones home.

Capture, annotate, blur — and nothing leaves your computer. No account, no
cloud, no tracking, and not a single network request.

── FOUR WAYS TO CAPTURE ──

• Select area — drag over any part of the page
• Visible part — exactly what is on screen right now
• Full page — scrolls the page and stitches it into one image
• Delayed — a countdown before the shot, for menus and hover states

── A REAL EDITOR ──

Rectangle, ellipse, arrow, line, pencil, highlighter and text, with colour,
thickness and font controls. Undo and redo everything, including the crop:
cropping is non-destructive, so undo brings the discarded pixels back.

Copy straight to the clipboard, or save as PNG.

── BLUR THAT TELLS YOU THE TRUTH ──

Blur and pixelate are here. But blurred text can sometimes be reconstructed,
so SnapLocal also gives you Redact: a solid block that cannot be reversed.
The first time you blur something, it says so, and offers to convert that
region to a redaction.

A privacy tool that quietly lets you leak a password is not a privacy tool.

── PRIVATE BY CONSTRUCTION, NOT BY PROMISE ──

• No network requests at all. No analytics, no crash reporting, no CDN,
  no remote code
• No account and no sign-in
• No host permissions: it can only read a page at the moment you start a
  capture on it
• Your settings stay in this browser, on this computer
• Open source under GPL-3.0 — read the code yourself, and any published fork
  has to stay open too

── AVAILABLE IN 11 LANGUAGES ──

English, Português (Brasil), Português, Español, Français, Italiano, Deutsch,
Русский, Polski, Türkçe, Bahasa Indonesia. You can pick the interface language
independently of your browser language.

── KEYBOARD SHORTCUTS ──

Alt+Shift+S — select area
Alt+Shift+V — visible part
Alt+Shift+F — full page

All three can be changed in your browser's shortcut settings.

── FREE, AND STAYING THAT WAY ──

No paid tier, no upsell, no watermark. Source code, issue tracker and
translation guide: https://github.com/Peiterc/snaplocal
```

---

## 3. Descrição longa — português

```
SnapLocal é uma ferramenta de captura de tela que nunca liga para casa.

Capture, anote, borre — e nada sai do seu computador. Sem conta, sem nuvem, sem
rastreamento e sem uma única requisição de rede.

── QUATRO FORMAS DE CAPTURAR ──

• Selecionar área — arraste sobre qualquer parte da página
• Parte visível — exatamente o que está na tela agora
• Página inteira — rola a página e junta tudo numa imagem só
• Com atraso — contagem regressiva antes do disparo, para menus e estados de
  hover

── UM EDITOR DE VERDADE ──

Retângulo, elipse, seta, linha, lápis, marca-texto e texto, com controle de cor,
espessura e fonte. Desfaz e refaz tudo, inclusive o recorte: ele é
não-destrutivo, então desfazer devolve os pixels descartados.

Copie direto para a área de transferência ou salve em PNG.

── UM BORRÃO QUE FALA A VERDADE ──

Borrar e pixelizar estão aqui. Mas texto borrado às vezes pode ser
reconstruído, então a SnapLocal também oferece a Tarja: um bloco sólido que não
pode ser revertido. Na primeira vez que você borra algo, ela avisa — e oferece
converter aquela região em tarja.

Uma ferramenta de privacidade que deixa você vazar uma senha em silêncio não é
uma ferramenta de privacidade.

── PRIVADA POR CONSTRUÇÃO, NÃO POR PROMESSA ──

• Nenhuma requisição de rede. Sem analytics, sem relatório de erros, sem CDN,
  sem código remoto
• Sem conta e sem login
• Sem permissão de host: ela só consegue ler uma página no momento em que você
  inicia uma captura nela
• Suas configurações ficam neste navegador, neste computador
• Código aberto sob GPL-3.0 — leia o código, e qualquer fork publicado também
  precisa ficar aberto

── DISPONÍVEL EM 11 IDIOMAS ──

Português (Brasil), Português, English, Español, Français, Italiano, Deutsch,
Русский, Polski, Türkçe, Bahasa Indonesia. Você pode escolher o idioma da
interface independentemente do idioma do navegador.

── ATALHOS DE TECLADO ──

Alt+Shift+S — selecionar área
Alt+Shift+V — parte visível
Alt+Shift+F — página inteira

Os três podem ser trocados nas configurações de atalhos do navegador.

── GRATUITA, E VAI CONTINUAR ──

Sem versão paga, sem upsell, sem marca d'água. Código-fonte, relato de problemas
e guia de tradução: https://github.com/Peiterc/snaplocal
```

---

## 4. Justificativa das permissões

É o campo que mais atrasa revisão. Seja literal: diga o que a permissão faz na
extensão, não o que ela permite em tese.

| Permissão | Justificativa (EN) | Justificativa (PT) |
|---|---|---|
| `activeTab` | Required to photograph the tab the user is looking at, only at the moment they invoke the extension. This is what replaces a broad host permission. | Necessária para fotografar a aba que o usuário está vendo, apenas no momento em que ele aciona a extensão. É o que substitui uma permissão ampla de host. |
| `scripting` | Required to draw the region-selection overlay on the page, and to scroll the page step by step during a full-page capture. | Necessária para desenhar o overlay de seleção sobre a página e para rolar a página passo a passo durante a captura de página inteira. |
| `storage` | Required to remember the user's preferences and to hand the capture from the background worker to the editor tab. Nothing is synced or transmitted. | Necessária para guardar as preferências e para entregar a captura do service worker à aba do editor. Nada é sincronizado nem transmitido. |
| `downloads` | Required to write the image to disk when the user clicks Save. | Necessária para gravar a imagem no disco quando o usuário clica em Salvar. |
| `contextMenus` | Required to add the right-click entries that start a capture. | Necessária para adicionar os itens de menu do botão direito que iniciam uma captura. |

**Ausência que vale destacar no formulário:** não há `host_permissions`. Se
houver campo livre, diga isso — é incomum numa extensão de captura e joga a
favor na revisão.

### Declaração de uso de dados (Chrome Web Store)

O formulário lista categorias de dados. **Nenhuma se aplica.** Marque as três
certificações finais:

- ☑️ Não vendo nem transfiro dados de usuário a terceiros, fora dos casos de uso aprovados
- ☑️ Não uso nem transfiro dados de usuário para propósitos alheios à funcionalidade principal
- ☑️ Não uso nem transfiro dados de usuário para determinar solvência ou conceder crédito

---

## 5. Roteiro dos screenshots

### Dimensões

| Loja | Tamanho | Quantidade |
|---|---|---|
| Chrome Web Store | 1280×800 | até 5 |
| Edge Add-ons | **1280×800** ou 640×400 | até 6 |
| Firefox AMO | livre; 1280×800 serve | até 10 |

As três aceitam **1280×800**, então um jogo só serve para todas. O formulário do
Edge é explícito: 1280×800 ou 640×400 — o 1366×768 que já circulou em
documentação antiga não é o que ele pede hoje.

O Edge tem ainda três campos opcionais: bloco promocional pequeno (440×280),
grande (1400×560) e URL de vídeo no YouTube. Dá para publicar sem eles, mas os
blocos são o que a loja usa ao destacar uma extensão em carrossel ou coleção.

Os dois blocos já existem, gerados por `tools/make-promo-tiles.py` a partir do
mesmo logo dos ícones:

| Arquivo | Onde entra |
|---|---|
| `docs/store-assets/promo-440x280.png` | bloco promocional pequeno |
| `docs/store-assets/promo-1400x560.png` | bloco promocional grande |

> ⚠️ **Nunca use dado real.** Screenshot de loja é público e permanente. Use
> uma página fictícia — `tools/harness.html` do próprio repositório tem um
> painel de conta falso, com CPF, token e conta bancária inventados, feito
> exatamente para isso.

### Os cinco quadros

**1. A seleção de área em ação** ← este vira a miniatura, é o mais importante

Overlay ativo sobre uma página, com o retângulo puxado, a área de fora
escurecida e a leitura `1024 × 768` visível. Vende a função principal em um
olhar.

**2. Tarja e borrão sobre dados sensíveis**

O editor com o painel de conta falso, uma região borrada e outra com tarja
sólida — lado a lado, para a diferença ficar óbvia. É o diferencial do produto.

**3. O diálogo de aviso do blur**

O modal "Borrar nem sempre é seguro" aberto. Nenhum concorrente mostra isso;
é a prova visual de que a privacidade aqui é levada a sério.

**4. O editor anotando de verdade**

Seta, retângulo, texto com contorno e marca-texto sobre uma captura, com a barra
de ferramentas inteira visível. Mostra que é editor, não só captura.

**5. A seção de privacidade nas Configurações**

As três promessas na tela, mais o seletor de idioma aberto mostrando os 11
idiomas. Fecha o argumento e sinaliza alcance internacional.

### Como regenerar

Cada quadro é montado por URL, então não é preciso lembrar onde arrastar nem
que ferramenta escolher. Abra cada uma no navegador com a extensão instalada,
pressione o atalho de **Parte visível** e salve:

| Quadro | URL |
|---|---|
| 1 | `tools/overlay-harness.html?shot=area` |
| 2 | `tools/harness.html?shot=blur` |
| 3 | `tools/harness.html?shot=warn` |
| 4 | `tools/harness.html?shot=annotate` |
| 5 | a tela de Opções da extensão, via `Win+Shift+S` |

O quadro 5 precisa da ferramenta do sistema: a SnapLocal se recusa a fotografar
páginas de extensão, incluindo as próprias.

Depois, com os arquivos numa pasta:

```bash
python -m http.server 8712
python tools/make-store-shots.py <pasta>
```

O processador corta o rodapé morto, encaixa pelo menor fator (a tela de Opções
é uma coluna em pé e seria cortada se escalasse pela largura), centraliza numa
moldura da cor do próprio fundo e gera os dois formatos.

### Termos de pesquisa

Até sete termos, 30 caracteres cada, no máximo 21 palavras somadas.

**Inglês:** `screenshot` · `screen capture` · `full page screenshot` ·
`blur and redact` · `annotate screenshot` · `scrolling screenshot` ·
`privacy screenshot tool`

**Português:** `captura de tela` · `print de tela` · `screenshot` ·
`borrar dados` · `tarja` · `pagina inteira` · `anotar captura`

Não use nome de concorrente como termo: é marca de terceiro e motivo de
rejeição.

---

## 6. Antes de submeter

```bash
python tools/build.py
```

- [x] `GECKO_ID` definitivo em `tools/build.py` — **permanente na AMO**
- [x] Ícones definitivos e logo 300×300 em `docs/store-assets/`
- [x] Versão certa no `extension/manifest.json` — sobe no primeiro commit de código
      *depois* de uma publicação, não na hora de submeter
- [x] Pacote do Firefox carregado num Firefox real (155.0.1) — o ES module no
      background funciona
- [x] Política de privacidade respondendo na URL
- [x] Screenshots sem nenhum dado real, em `docs/store-assets/screenshots/`

---

## 6b. Identificadores da submissão

Gerados pelo Partner Center no primeiro envio e **permanentes**. São públicos:
o CRX ID aparece em qualquer instalação e a chave pública vem embutida no
pacote assinado — nada aqui é segredo.

| Campo | Valor |
|---|---|
| ID da Store (Edge) | `0RDCKCZ8LVFX` |
| CRX ID | `bpenklkjkfmcmkbeggldokggnjpgfndn` |
| ID do Produto | `cf22f64d-4084-4214-8a01-8bd7c7facf10` |
| Chave pública | no Partner Center, em *Visão geral da extensão* |

O CRX ID é o que identifica a extensão instalada no Edge — use-o ao pedir
detalhes num relato de problema, e é ele que forma a URL pública da loja.

**Chrome Web Store**

| Campo | Valor |
|---|---|
| ID da extensão | `lbiffdmehabmombfigmpmfgidngiphnh` |

URL pública no Chrome:
<https://chromewebstore.google.com/detail/lbiffdmehabmombfigmpmfgidngiphnh>

**Firefox AMO**

| Campo | Valor |
|---|---|
| ID da extensão (definido por nós) | `snaplocal@peiterc.github.io` |
| ID numérico da AMO | `3070629` |
| Slug | `snaplocal` |

URL pública no Firefox:
<https://addons.mozilla.org/firefox/addon/snaplocal/>

Sem o prefixo de idioma (`/en-US/`): a AMO redireciona cada visitante para o
próprio idioma.

> Cada loja gera a sua ID, por isso a do Chrome difere do CRX ID do Edge. Só o
> `browser_specific_settings.gecko.id` do Firefox é definido por nós, em
> `tools/build.py`.
>
> **"Not trusted by Enhanced Safe Browsing"** aparece na instalação para quem
> usa a Proteção reforçada do Chrome. Não é defeito: o Google só dá o selo a
> desenvolvedores com histórico, e para contas novas isso "geralmente leva
> alguns meses". A conta foi criada em 18/09/2026. Não há pedido a fazer; uma
> violação de política nesse período é o que atrasaria.

> **O pacote do app não sobe por automação de navegador.** São 55 MB, e a
> ponte do Chrome aceita 10 MB por envio; pelo controle de desktop o navegador
> é somente-leitura. O arraste do `.msix` é sempre manual — o resto do envio
> não é.

### Envio da 1.2.0 do app — barra de captura

Só o app do Windows; a extensão continua na 1.1.2. As 11 chaves novas em
`extension/_locales` são do app (descrição "Desktop app only") e não pedem
versão nova da extensão. O recurso está no commit `ba73cc4` e o plano em
`docs/roadmap-app-barra-captura.md`.

| Pacote | Observação |
|---|---|
| `app/snaplocal-1.2.0.0.msix` (Microsoft Store) | `make-msix.py` **sem** `--sign`; identidade `Peiterc.Snaplocal`, não reproduzível byte a byte |

- **Microsoft Store — "Novidades nesta versão"**: desta vez cada uma das 11
  fichas levou o texto no próprio idioma, com os nomes que o Windows usa
  naquele idioma para a Ferramenta de Captura e a Área de Trabalho Remota.
  Inglês e português do Brasil:

```
New: capture bar, similar to the Snipping Tool. Open SnapLocal from the Start menu to show it, and capture an Area, a Window or a whole Screen with one click, with an optional 3, 5 or 10 second delay. It can stay open on any monitor, remembers its position and can be kept on top — useful when the tray icon or the keyboard shortcut is out of reach, such as with Remote Desktop in full screen.
Fixed: opening SnapLocal while it was already running started a second copy. It now brings up the capture bar.
```

```
Novo: barra de captura, parecida com a Ferramenta de Captura. Abra o SnapLocal pelo menu Iniciar para mostrá-la e capture uma Área, uma Janela ou a Tela inteira com um clique, com atraso opcional de 3, 5 ou 10 segundos. Ela pode ficar aberta em qualquer monitor, lembra onde estava e pode ficar sempre por cima — útil quando o ícone da bandeja ou o atalho de teclado não estão ao alcance, como na Área de Trabalho Remota em tela cheia.
Corrigido: abrir o SnapLocal com ele já aberto iniciava uma segunda cópia. Agora ele mostra a barra de captura.
```

- **Capturas da ficha**: as três de sempre, sem uma da barra. Trocar exige 11
  fichas × imagem nova; fica para um envio em que valha a pena.

### Envio da 1.1.2 — cursor visível e blur firme na borda

| Pacote | SHA-256 |
|---|---|
| `snaplocal-chrome-1.1.2.zip` / `snaplocal-edge-1.1.2.zip` (iguais) | `4af47041d8c118a9619b3e3df0420d2a0d9896f62b4df59c81aae8efc2d36dde` |
| `snaplocal-firefox-1.1.2.zip` | `06fe0d67d0b9b01722e32fa6b153656cba8ce4022398493a110de8fb99441e70` |
| `snaplocal-source-1.1.2.zip` (só AMO) | `07acf29896fc1784a174e8cceb8f5e4aace32a7b047aff6bf8280af9970b3249` |
| `app/snaplocal-1.1.2.0.msix` (Microsoft Store) | gerado pelo `make-msix.py`, identidade `Peiterc.Snaplocal`; não é reproduzível byte a byte, por isso sem hash aqui |

Sem mudança de permissões. As correções estão no commit `62cff61`; os testes
estão na mensagem dele.

**A 1.1.1 ainda estava em análise nas três lojas** quando a 1.1.2 foi
preparada. A 1.1.2 contém a 1.1.1 inteira, então não há perda em trocar:
- **Chrome** e **Edge**: cancelar a análise pendente da 1.1.1 no painel e
  enviar a 1.1.2 no lugar (ou esperar a 1.1.1 sair e enviar em seguida).
- **Firefox**: a AMO aceita a versão nova com a anterior na fila; as duas são
  analisadas.

**O app do Windows vai da 1.1.0 direto para a 1.1.2**, para alinhar com a
extensão: o cursor nativo da seleção de área (`CrossCursor.cs`) e o editor,
que é o mesmo `shapes.js`/`editor.css` da extensão. Conferido que o `.msix`
leva os arquivos novos do editor.

- **Firefox — notas da versão** (e "Novidades" do Edge/Chrome, se pedirem):

```
Improved: The crosshair pointer for selecting an area, and in the editor, is now white with a black outline, so it no longer disappears against dark or light backgrounds.
Fixed: A blurred region that reached the edge of the image let the original text show through near that edge.
```

- **Microsoft Store — "Novidades nesta versão"** (pt-BR; as outras fichas
  podem levar o texto em inglês acima):

```
Melhorado: a cruz do ponteiro na seleção de área e no editor agora é branca com contorno preto e não some mais em fundos escuros ou claros.
Corrigido: o desfoque que chegava até a borda da imagem deixava o texto original aparecer perto da borda.
```

- **Firefox — notas ao revisor**: no formato da 1.1.0 (build, hash do pacote,
  o que mudou: só CSS de cursor no overlay e no editor, e o preenchimento das
  bordas antes do blur em `editor/shapes.js`).

### Envio da 1.1.1 — página inteira em páginas longas

| Pacote | SHA-256 |
|---|---|
| `snaplocal-chrome-1.1.1.zip` / `snaplocal-edge-1.1.1.zip` (iguais) | `68b9cc159008d3efffeef0bb174dafe7321633e9b40d251836056c79edf2dd9c` |
| `snaplocal-firefox-1.1.1.zip` | `060296eb5f95c6d9846138388308d3bd87c6e314618e798c523b8184e03ae42d` |
| `snaplocal-source-1.1.1.zip` (só AMO) | `393f6f402fe9d57a19b13ceab44712bbe370ed978b12d44925b70b6c0c79575b` |

Sem mudança de permissões. A correção está no commit `d482d06`; os testes
estão na mensagem dele.

**O app do Windows não muda e continua na 1.1.0** — nada a enviar à
Microsoft Store. A correção mexe em `background/service-worker.js`, que o app
não usa, e em `lib/platform.js`, que o `sync-app-assets.py` substitui pela
versão de desktop (`windows-app/platform-desktop.js`); conferido que
`pending-capture` não aparece nos assets do app. Os textos de `_locales` que
entraram na 1.1.1 da extensão são os do próprio app 1.1.0, já publicado.

- **Chrome**: enviado pelo autor. O Chrome bloqueia extensões na Web Store
  ("The extensions gallery cannot be scripted"), então o Claude in Chrome não
  opera aquele painel.
- **Edge**: só o pacote; "testador precisa de credenciais?" = **Não**, campo
  de notas desabilitado.
- **Firefox — notas da versão**:

```
Fixed: Full page capture on long pages. On long or image-heavy pages the editor did not open and the icon only showed a "!" - the stitched image was larger than the browser's temporary storage allows. It now opens with the whole page.
```

- **Firefox — notas ao revisor**: no formato da 1.1.0 (build, hash do pacote,
  o que mudou: a captura também na memória da página de fundo e a mensagem
  `pending-capture`, respondida só às páginas da própria extensão).

### Envio da 1.1.0 — "Colar imagem" e a permissão opcional `clipboardRead`

| Pacote | SHA-256 |
|---|---|
| `snaplocal-chrome-1.1.0.zip` / `snaplocal-edge-1.1.0.zip` (iguais) | `05f064a57d58d7733bd00e6e1a8ed533c0c195397af4a1c794c2e1c3c5d3ce24` |
| `snaplocal-firefox-1.1.0.zip` | `4b09a4e489a1aef5188a82a62bf813ffbb2d55f565d80ac47bf1148b3f702377` |
| `snaplocal-source-1.1.0.zip` (só AMO) | `b3d35d6985f7cc8fd272ebc64d78bcc78f8a50d4b9539aa3815ba5f3df29d810` |

As permissões **obrigatórias não mudam**; a `clipboardRead` é só opcional, então
a atualização não desativa a extensão nem mostra aviso a quem já tem. A política
de privacidade já a descreve (no ar desde 13/11/2026).

**Chrome — justificativa da permissão `clipboardRead`** (523 caracteres):

```
Optional, never requested at install. It is asked for only when the user clicks "Paste image" in the popup, to open an image from the clipboard in the editor - typically a screenshot taken with another tool, such as the Windows Snipping Tool. The extension checks the clipboard only on that click, and reads only image data: copied text is never read. Nothing is stored or transmitted; the extension makes no network requests at all. The user can revoke the permission at any time in the extension's Options, under Privacy.
```

**Edge** — só o pacote. No formulário de envio, "o testador precisa de
credenciais?" = **Não**; com isso o campo de notas fica desabilitado.

> **O fluxo de envio da AMO pode pular a etapa do código-fonte e depois
> encerrar o envio por ela.** Em 13/11/2026 o "Continuar" após a validação
> foi direto para a descrição da versão; aberta pelo endereço
> `.../versions/submit/<id>/source`, a etapa do código-fonte tinha um
> "Continuar" que **finalizou o envio** sem passar de novo pela descrição.
> As notas foram acrescentadas depois, em "Gerenciar versão", que aceita
> editá-las enquanto a versão aguarda análise. Da próxima vez: preencher a
> descrição antes de tocar no código-fonte, ou ir direto à página da versão
> depois. Ali, os cliques por referência não pegavam — só por posição.

**Firefox — notas da versão** (526 caracteres):

```
New: Paste image. Take a screenshot with any tool - the Windows Snipping Tool, for example - then click the SnapLocal icon and choose Paste image. The editor opens with the image from your clipboard, ready to annotate, blur or redact.

The first time, Firefox asks for permission to read the clipboard. SnapLocal only looks for an image, only when you click the button, and never reads copied text. You can take the permission back at any time in Options > Privacy.

If the editor opens empty, press Ctrl+V to paste the image.
```

**Firefox — notas ao revisor** (2361 caracteres, limite 3000):

```
SOURCE AND BUILD

Source package snaplocal-source-1.1.0.zip is attached; BUILD.md at its root repeats this.

Requirements: Python 3.8+, nothing else - no package manager, no dependencies, no network access; standard library only.

  unzip snaplocal-source-1.1.0.zip -d snaplocal
  cd snaplocal
  python tools/build.py firefox

The build is byte-reproducible, also from a git clone of the repository. Your file should match:

  SHA-256 4b09a4e489a1aef5188a82a62bf813ffbb2d55f565d80ac47bf1148b3f702377

extension/ is copied byte for byte; the Firefox target only reserialises manifest.json (event page, gecko settings, no "incognito" key), adds a short lib/browser-polyfill.js aliasing chrome to browser, and one <script> line in three HTML files. diff -r extension dist/firefox shows exactly that.

WHAT IS NEW SINCE 1.0.5: OPTIONAL clipboardRead

A "Paste image" button in the popup opens an image from the clipboard in the editor, so users can annotate screenshots taken with other tools.

clipboardRead is declared under optional_permissions only. It is requested with permissions.request() inside the button's click handler, never at install, so existing users are not prompted by the update. Required permissions are unchanged.

What is read, and when:
- popup/popup.js, on that click only: navigator.clipboard.read(), then only item.types is inspected, to tell the user if there is no image. No content is read there.
- extension/lib/platform.js readClipboardImage(), in the editor: getType() is called only for a type starting with "image/". Text types are never read.
- Nothing is stored or transmitted. The image goes straight into the editor canvas.
- Options > Privacy shows whether access is granted and has a Revoke button (permissions.remove).

If reading fails, the editor waits for a regular Ctrl+V paste event instead.

Tested on Firefox 160 with this exact package, including the permission request and the revoke.

Also since 1.0.5: Escape closes the window in the desktop build of the shared editor; in the browser it does nothing new.

PERMISSIONS AND PRIVACY

No host permissions. No network requests of any kind - no analytics, no remote code. The only fetch() calls read the add-on's own _locales via runtime.getURL(). The privacy policy covers clipboardRead: https://peiterc.github.io/snaplocal/privacy.html

GPL-3.0 - https://github.com/Peiterc/snaplocal
```

> **Trocar a grafia do nome na Microsoft Store.** Em *Gerenciar nomes de
> apps*, reservar o nome com a grafia nova: o Partner Center aceitou
> "SnapLocal" sendo que "Snaplocal" estava em uso, e **substituiu no lugar** —
> não ficou nome duplicado. O efeito colateral é que cada ficha de idioma perde
> o nome escolhido ("O nome selecionado anteriormente não está mais
> reservado") e precisa ter "SnapLocal" escolhido de novo no campo *Nome do
> produto*, nas 11. A justificativa do `runFullTrust` não foi pedida no envio
> seguinte: a capacidade já estava aprovada para o produto.

**Histórico de envios**

| Versão | Loja | Enviada | Situação |
|---|---|---|---|
| 1.2.0 (app) | Microsoft Store | 11/12/2026 | **publicada** em 11/12/2026 — conferido no catálogo da loja (mercado BR): o pacote servido é o `1.2.0.0`, com as "Novidades" em pt-BR. Certificação e publicação no mesmo dia — envio 7: pacote `1.2.0.0` arrastado pelo autor e validado (o `1.1.2.0` saiu sozinho ao salvar, por ter versão menor para os mesmos clientes); "Novidades" no idioma de cada uma das 11 fichas, conferidas depois de salvar; o resto inalterado. Publica assim que passar. Barra de captura (Área, Janela, Tela, atraso) e instância única |
| 1.1.2 | Chrome Web Store | 20/11/2026 | **em análise** — enviada pelo autor no painel, depois de cancelar a análise da 1.1.1 (a 1.1.2 a contém). Cursor visível e blur firme na borda; mesmas permissões |
| 1.1.2 | Firefox AMO | 20/11/2026 | **aguardando análise** — cursor visível e blur firme na borda. Validada sem erros (3 avisos, os de sempre), só Firefox desktop. Notas da versão e ao revisor na descrição; o fluxo de novo pulou o código-fonte e o pediu depois do "Submit Version", e o `snaplocal-source-1.1.2.zip` foi junto. Conferido em "Gerenciar versão": notas e código-fonte salvos |
| 1.1.2 | Edge Add-ons | 20/11/2026 | **em análise** ("In review", até 7 dias úteis) — enviada no lugar da 1.1.1, cuja análise foi cancelada (o cancelamento abre uma caixa de confirmação do navegador, que o autor respondeu, e leva uns minutos até o envio voltar a rascunho). Pacote verificado com as mesmas permissões e 11 idiomas; "testadores não precisam de credenciais", sem nota |
| 1.1.2 (app) | Microsoft Store | 20/11/2026 | **publicada** — envio 6, enviado pelo autor; o envio 7 partiu dele com o pacote `1.1.2.0` (conferido em 11/12/2026 no Partner Center) |
| 1.1.1 | Chrome Web Store | 19/11/2026 | **substituída pela 1.1.2** — análise cancelada em 20/11/2026 — enviada pelo autor no painel (o Chrome não deixa extensões operarem a Web Store, nem o Claude in Chrome). Corrige a captura de página inteira em páginas longas: o editor não abria quando a imagem passava dos 10 MB do `storage.session`. Mesmas permissões da 1.1.0 |
| 1.1.0 | Chrome Web Store | 13/11/2026 | **publicada** — conferida pelo endpoint de atualização do Chrome, que serve `..._1_1_0_0.crx`. Justificativa da permissão opcional `clipboardRead` na aba Privacidade |
| 1.1.1 | Firefox AMO | 19/11/2026 | **aprovada** (vista como "Listed Version" no painel em 20/11/2026) — correção da página inteira em páginas longas. Validada sem erros (3 avisos, os de sempre do `data_collection_permissions`), só Firefox desktop. Notas da versão e ao revisor no próprio envio; desta vez o fluxo passou pela etapa do código-fonte depois da descrição, e o `snaplocal-source-1.1.1.zip` foi junto |
| 1.1.0 | Firefox AMO | 13/11/2026 | **publicada** em 13/11/2026 — conferida pela API pública da AMO: versão 1.1.0, `clipboardRead` só como opcional. Enviada com código-fonte; as notas entraram logo depois do envio, pela página da versão (ver a nota sobre o fluxo da AMO) |
| 1.1.1 | Edge Add-ons | 19/11/2026 | **substituída pela 1.1.2** — análise cancelada em 20/11/2026 — correção da página inteira em páginas longas; pacote verificado pelo Partner Center com as mesmas permissões e 11 idiomas. Marcado "testadores não precisam de credenciais", e com isso o campo de notas fica desativado: foi sem nota |
| 1.1.0 | Edge Add-ons | 13/11/2026 | **publicada** — confirmada em 18/11/2026 pela API pública do Edge Add-ons: versão 1.1.0 (`lastUpdateDate` de 13/11/2026), mesmos 10 idiomas da 1.0.6, 7 instalações ativas e 1 avaliação (5 estrelas). "Colar imagem", com a permissão opcional `clipboardRead`; as obrigatórias são as mesmas da 1.0.6, conferido na verificação do pacote |
| 1.0.6 | Edge Add-ons | 05/10/2026 | **publicada** — confirmada em 13/11/2026 pela API pública do Edge Add-ons. A ficha aparece em 10 idiomas (`availableLanguages`): en-US, pt-BR, de-DE, id-ID, it-IT, es-ES, fr-CA, ru-RU, pl-PL, tr-TR. **Português (Portugal) não consta**, embora tenha sido enviado — a conferir no painel. Mesmas permissões da 1.0.4; primeira versão reproduzível a partir de um clone |
| 1.1.0 (app) | Microsoft Store | 13/11/2026 | **publicada** — conferido em 18/11/2026 no catálogo da loja: o pacote servido é o `1.1.0.0` (catálogo atualizado em 13/11/2026, 18:04 no horário local). Submission 5: item da bandeja "Editar imagem da área de transferência", aviso do Print Screen falando em sair da conta ou reiniciar, e o nome corrigido para "SnapLocal" nas 11 fichas |
| 1.0.2 (app) | Microsoft Store | 02/10/2026 | **publicada** — conferido no catálogo da loja: o pacote servido é o `1.0.2.0`. Avisa quando a Ferramenta de Captura é dona do Print Screen, e o log volta a ser gravado no app instalado, em `%LOCALAPPDATA%\SnapLocal` |
| 1.0.1 (app) | Microsoft Store | 02/10/2026 | **publicada** em 02/10/2026 — Esc fecha as janelas e seleção cobre todos os monitores. Conferido no catálogo da loja: o pacote servido é o `1.0.1.0`. Enviada sem teste em dois monitores, por decisão do autor; **testada em dois monitores depois de publicada, em 02/10/2026, e funcionou** |
| 1.0.0 (app) | Microsoft Store | 01/10/2026 | **em certificação** — Submission 2: só as capturas, a 1 tinha ido em branco; pacote inalterado |
| 1.0.5 | Chrome Web Store | 30/09/2026 | **publicada** em 30/09/2026 — conferido: o endpoint de atualização serve `..._1_0_5_0.crx` |
| 1.0.5 | Firefox AMO | 30/09/2026 | **publicada** em 30/09/2026, com código-fonte — conferido na ficha pública |
| 1.0.0 (app) | Microsoft Store | 30/09/2026 | **publicada** em 01/10/2026 — ID `9P5KCCGM2BK7`; a busca da loja ainda não indexou |
| 1.0.4 | Edge Add-ons | 30/09/2026 | **publicada** — confirmada em 05/10/2026 pela API pública do Edge Add-ons, que reporta a versão 1.0.4 (com `lastUpdateDate` de 25/09/2026). InPrivate corrigido |
| 1.0.4 | Chrome Web Store | 25/09/2026 | substituída pela 1.0.5 |
| 1.0.4 | Firefox AMO | 25/09/2026 | publicada em 25/09/2026; substituída pela 1.0.5 |
| 1.0.3 | Edge Add-ons | 21/09/2026 | **publicada** — é a que está no ar hoje |
| 1.0.3 | Firefox AMO | 21/09/2026 | **publicada** em 21/09/2026 — primeira versão no Firefox |
| 1.0.3 | Chrome Web Store | 21/09/2026 | **publicada** em 21/09/2026 — primeira versão no Chrome |
| 1.0.2 | Firefox AMO | 11/09/2026 | enviada com código-fonte; substituída pela 1.0.3 na fila |
| 1.0.1 | Edge Add-ons | 11/09/2026 | substituída na fila por versão posterior |
| 1.0.0 | Edge Add-ons | 09/09/2026 | publicada em 11/09/2026 |
| 1.0.2 | Chrome Web Store | — | só carregada no rascunho; nunca publicada |

A AMO exige dois itens que as outras lojas não pedem, ambos já no build:

- `data_collection_permissions` em `browser_specific_settings.gecko`,
  obrigatório para toda extensão nova. O valor é `{"required": ["none"]}` — a
  declaração de que não se coleta nada, que aqui é literalmente verdade.
- Nenhuma atribuição a `innerHTML`. A validação sinaliza mesmo template
  estático, então o overlay monta o shadow root nó a nó.

**Dois avisos da validação são esperados e não devem ser "corrigidos".** O
`data_collection_permissions` só é entendido a partir do Firefox 140 (142 no
Android), e o piso declarado é 115. A chave é inerte nas versões anteriores —
por isso o validador a trata como aviso e não erro. Subir o piso para 140
limparia o relatório ao custo de excluir todo mundo entre 115 e 139, incluindo
quem usa ESR.

URL pública no Edge:
<https://microsoftedge.microsoft.com/addons/detail/bpenklkjkfmcmkbeggldokggnjpgfndn>

Use a forma só com o CRX ID, sem o slug: ela vem do Partner Center e não
depende do nome legível, que pode mudar.

---

## 7. Onde criar as contas

| Loja | Onde se cadastrar | Conta | Custo |
|---|---|---|---|
| **Edge Add-ons** | [partner.microsoft.com/dashboard/microsoftedge](https://partner.microsoft.com/dashboard/microsoftedge/public/login) | Microsoft | grátis |
| **Chrome Web Store** | [chrome.google.com/webstore/devconsole](https://chrome.google.com/webstore/devconsole) | Google | US$ 5, uma vez |
| **Firefox AMO** | [addons.mozilla.org/developers](https://addons.mozilla.org/developers/) | Mozilla | grátis |

Documentação oficial de cada processo, se travar em algum passo:

- Edge — [learn.microsoft.com/microsoft-edge/extensions/publish/create-dev-account](https://learn.microsoft.com/microsoft-edge/extensions/publish/create-dev-account)
- Chrome — [developer.chrome.com/docs/webstore/register](https://developer.chrome.com/docs/webstore/register)
- Firefox — [extensionworkshop.com/documentation/publish/submitting-an-add-on](https://extensionworkshop.com/documentation/publish/submitting-an-add-on/)

Não é preciso e-mail corporativo, CNPJ nem empresa: as três aceitam cadastro de
pessoa física com conta comum. Vale criar um e-mail dedicado ao projeto, porque
o endereço de contato do desenvolvedor costuma aparecer na página pública.

### Particularidades por loja

**Edge Add-ons** — grátis. A verificação de identidade do publisher leva alguns
dias e trava a submissão, então **comece por ela** mesmo que o resto não esteja
pronto. Logo da loja em 300×300: já gerado em `docs/store-assets/logo-300.png`.

**Chrome Web Store** — taxa única de US$ 5, paga no próprio cadastro. Contas
novas passam por um período de confiança maior antes da primeira publicação. O
formulário de Privacy Practices é obrigatório (respostas na seção 4).

**Firefox AMO** — grátis. Mesmo sem minificação, a resposta à pergunta de
código-fonte é **Sim**: o build gera o polyfill, injeta uma tag nos HTMLs e
reescreve o manifesto, e isso basta para a Mozilla pedir o fonte. Envie
`dist/snaplocal-source-<versão>.zip`, gerado por `tools/make-source-zip.py`; as
instruções para o revisor estão no `BUILD.md`. O `GECKO_ID` é permanente.

---

## 8. Microsoft Store — o app de desktop

Produto diferente das extensões, mesma promessa. O que muda na ficha é o que a
palavra "extensão" não cobre: aqui ele captura qualquer coisa na tela.

### Identidade do pacote

| Campo | Valor |
|---|---|
| Nome | `Peiterc.Snaplocal` |
| Publisher | `CN=4AB02EBA-4C2A-4CC0-BDE6-1DB25547AE4F` |
| Nome de exibição | `Peiterc` |
| Nome reservado na loja | `SnapLocal` — era `Snaplocal`; trocado em 13/11/2026 |
| ID na Store | `9P5KCCGM2BK7` |
| Ficha pública | <https://apps.microsoft.com/detail/9p5kccgm2bk7> |

Gerado por `python tools/make-msix.py`, **sem assinar** — a Store assina.

### Descrição — inglês

```
SnapLocal is a screenshot tool that never phones home.

Capture, annotate, blur — and nothing leaves your computer. No account, no
cloud, no tracking, and not a single network request.

── CAPTURE ANYTHING ON SCREEN ──

• Select area — drag over any part of the screen, not just a browser tab
• This screen — the whole display, in one keystroke
• Global shortcut — Alt+Shift+S, or the Print Screen key if you prefer

── A REAL EDITOR ──

Rectangle, ellipse, arrow, line, pencil, highlighter and text, with colour,
thickness and font controls. Undo and redo everything, including the crop:
cropping is non-destructive, so undo brings the discarded pixels back.

Copy straight to the clipboard, or save as PNG.

── BLUR THAT TELLS YOU THE TRUTH ──

Blur and pixelate are here. But blurred text can sometimes be reconstructed,
so SnapLocal also gives you Redact: a solid block that cannot be reversed.
The first time you blur something, it says so, and offers to convert that
region to a redaction.

A privacy tool that quietly lets you leak a password is not a privacy tool.

── PRIVATE BY CONSTRUCTION, NOT BY PROMISE ──

• No network requests at all. No analytics, no crash reporting, no remote code
• No account and no sign-in
• Your settings stay on this computer
• Open source under GPL-3.0 — read the code yourself

── AVAILABLE IN 11 LANGUAGES ──

English, Português (Brasil), Português, Español, Français, Italiano, Deutsch,
Русский, Polski, Türkçe, Bahasa Indonesia.

── FREE, AND STAYING THAT WAY ──

No paid tier, no upsell, no watermark. Source code and issue tracker:
https://github.com/Peiterc/snaplocal
```

### Capturas

Geradas por `python tools/make-app-shots.py`, em
`docs/store-assets/app-shots/`. O mínimo da Store é 1366×768.

| Arquivo | O que mostra |
|---|---|
| `01-selecao.png` | a seleção de área sobre um documento, com as dimensões |
| `02-editor.png` | o editor com um CPF borrado e um token com tarja |
| `03-opcoes.png` | as Opções: privacidade, idiomas e as opções do Windows |

**Nada de tela real.** O documento que aparece é desenhado pela própria
ferramenta, com nome, CPF e token inventados — a mesma regra das capturas da
extensão. As janelas são fotografadas pelo próprio retângulo, com
`PrintWindow`: `CopyFromScreen` devolve preto em janela desenhada por
composição de hardware, e o WebView2 é uma delas.

**As capturas são por idioma.** Não há "copiar para todos os idiomas" como no
Edge: são 11 listagens × 3 imagens, cada uma enviada na sua página. O campo de
arquivo de cada cartão substitui a imagem **no lugar**, mantendo a ordem — não
é preciso apagar e subir de novo. Trocar qualquer imagem exige um envio novo e
nova certificação; não dá para mexer na ficha que já está no ar.

### Descrição — português

```
SnapLocal é uma ferramenta de captura de tela que nunca liga para casa.

Capture, anote, borre — e nada sai do seu computador. Sem conta, sem nuvem, sem
rastreamento e sem uma única requisição de rede.

── CAPTURE QUALQUER COISA NA TELA ──

• Selecionar área — arraste sobre qualquer parte da tela, e não só sobre uma
  aba de navegador
• Esta tela — o monitor inteiro, com um toque
• Atalho global — Alt+Shift+S, ou a tecla Print Screen, se você preferir

── UM EDITOR DE VERDADE ──

Retângulo, elipse, seta, linha, lápis, marca-texto e texto, com controle de cor,
espessura e fonte. Desfaz e refaz tudo, inclusive o recorte: ele é
não-destrutivo, então desfazer devolve os pixels descartados.

Copie direto para a área de transferência ou salve em PNG.

── UM BORRÃO QUE FALA A VERDADE ──

Borrar e pixelizar estão aqui. Mas texto borrado às vezes pode ser
reconstruído, então o SnapLocal também oferece a Tarja: um bloco sólido que não
pode ser revertido. Na primeira vez que você borra algo, ele avisa — e oferece
converter aquela região em tarja.

Uma ferramenta de privacidade que deixa você vazar uma senha em silêncio não é
uma ferramenta de privacidade.

── PRIVADO POR CONSTRUÇÃO, NÃO POR PROMESSA ──

• Nenhuma requisição de rede. Sem analytics, sem relatório de erros, sem código
  remoto
• Sem conta e sem login
• Suas configurações ficam neste computador
• Código aberto sob GPL-3.0 — leia o código, e qualquer fork publicado também
  precisa ficar aberto

── DISPONÍVEL EM 11 IDIOMAS ──

Português (Brasil), Português, English, Español, Français, Italiano, Deutsch,
Русский, Polski, Türkçe, Bahasa Indonesia. Você escolhe o idioma da interface
independentemente do idioma do Windows.

── GRATUITO, E VAI CONTINUAR ──

Sem versão paga, sem upsell, sem marca d'água. Código-fonte e relato de
problemas: https://github.com/Peiterc/snaplocal
```

### Idiomas

São duas coisas com o mesmo nome, e elas não andam juntas:

- **Idiomas do pacote** — o que a Store mostra em "Idiomas com suporte". Saem
  das pastas de `extension/_locales`, lidas por `tools/make-msix.py`, então os 11
  idiomas da interface aparecem sem ninguém digitar nada.
- **Idiomas da ficha** — o texto da loja. Cada um exige uma descrição escrita
  naquele idioma. Há texto pronto em inglês e português; os outros nove ficam
  de fora até existir tradução de verdade, porque descrição malfeita afasta
  mais do que a falta dela.

### Como a ficha foi preenchida

O envio de 30/09/2026 saiu assim:

| Campo | Valor |
|---|---|
| Preço | 0 (gratuito), todos os mercados, público e detectável |
| Categoria | Produtividade · secundária Utilitários e ferramentas |
| Privacidade | "acessa informações pessoais": **sim**, com a política informada |
| Declarações | instalar em mídia removível e gravar clipes; backup no OneDrive **desmarcado** |
| Requisitos | teclado e mouse como *recomendados*, nada como mínimo |
| Classificação | IARC, livre / 3+ em todos os sistemas |
| Publicação | assim que passar na certificação |

Três coisas que só apareceram preenchendo:

- **O aviso "atualize suas informações de impostos e pagamentos" vinha do preço
  em branco**, não de cadastro fiscal faltando. Ao marcar 0, sumiu. App
  gratuito continua sem precisar de perfil fiscal.
- **A pergunta sobre informações pessoais foi respondida "sim"**, e não "não".
  Responder "não" esconde o campo da política de privacidade — que um app de
  desktop empacotado é obrigado a fornecer de qualquer forma. E é verdade que o
  app *acessa* o que está na tela; o que ele não faz é coletar ou transmitir,
  que é exatamente o que a política diz.
- **A justificativa da capacidade `runFullTrust` fica em *Opções de envio*, e
  tem limite de 500 caracteres.** O primeiro texto entrou cortado no meio de
  uma frase sem aviso nenhum. O texto abaixo tem 453 e é o que está em uso —
  copiar daqui em vez de reescrever, e conferir o tamanho depois de salvar:

  ```
  SnapLocal is a Win32 desktop app packaged as MSIX, not a UWP app. runFullTrust declares exactly that, and is required for it to run.
  Used for Win32 APIs with no UWP equivalent: RegisterHotKey for the global capture shortcut, GDI screen capture (BitBlt/PrintWindow), a tray icon, and WebView2 in a WinForms window for the editor.
  No other restricted capability is declared. The app makes no network requests and writes only PNGs the user chooses to save.
  ```

**As capturas não são herdadas entre idiomas.** Cada uma das 11 fichas precisou
das três imagens; uma ficha sem imagem fica "Incompleta" mesmo com a descrição
preenchida.

### O resto da ficha

| Campo | Valor |
|---|---|
| Política de privacidade | `https://peiterc.github.io/snaplocal/privacy.html` |
| Site | `https://peiterc.github.io/snaplocal/` |
| Suporte | `https://github.com/Peiterc/snaplocal/issues` |
| Classificação etária | questionário IARC, automático |
| Preço | grátis |

