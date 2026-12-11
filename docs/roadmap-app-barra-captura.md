# App do Windows — barra de captura

Plano de ação e registro do que foi feito. Etapas 1, 2, 3 e os textos da 5
implementados em 11/12/2026 para a versão 1.2.0 do app; falta o teste no
cenário real (dois monitores, área de trabalho remota) e o envio à Store. A
Etapa 4 ficou de fora (§6).

---

## 1. O problema

Hoje o app só se alcança de dois jeitos: o ícone na bandeja e o atalho de
teclado. Os dois falham no caso de uso que motivou isto — tirar print de uma
**área de trabalho remota aberta no segundo monitor**:

- **A bandeja só existe na barra de tarefas do monitor principal.** A barra do
  segundo monitor mostra botões de programas, mas não a área de notificação.
  Quem está trabalhando no segundo monitor precisa atravessar a tela para
  achar o ícone.
- **O atalho de teclado não chega ao app** enquanto o cliente de Área de
  Trabalho Remota está em foco: ele captura o teclado e manda as teclas para o
  computador remoto.

E há um defeito que impede o atalho na área de trabalho de funcionar mesmo
hoje: **o app não tem trava de instância única**. Abrir o SnapLocal pelo menu
Iniciar (ou por um atalho) com ele já rodando cria um segundo processo, com um
segundo ícone na bandeja e o aviso de atalho ocupado, e nenhuma captura.

## 2. O que muda para quem usa

Parecido com a Ferramenta de Captura clássica do Windows:

1. **Clicar no ícone do SnapLocal** — área de trabalho, menu Iniciar ou barra de
   tarefas — abre uma **barra pequena** no monitor onde está o ponteiro:

   ```
   [ ⬚ Área ]  [ ▢ Janela ]  [ 🖥 Tela ]  │  [ ⏱ Sem atraso ▾ ]  │  [ 📋 ] [ ⚙ ] [ 📌 ]
   ```

2. **Um clique por modo**, sem um "Novo" antes: cada botão esconde a barra,
   espera o atraso escolhido, congela todas as telas e abre a seleção. Depois,
   o editor de sempre.
   - *Área*: arrastar um retângulo, como hoje.
   - *Janela*: a janela sob o ponteiro fica destacada e um clique a captura
     inteira — por exemplo a própria área de trabalho remota. Arrastar ainda
     seleciona uma área.
   - *Tela*: o monitor sob o ponteiro fica destacado e um clique o captura.
3. **Atraso**: nenhum, 3, 5 ou 10 segundos, num menu no botão do relógio. Uma
   contagem pequena aparece no lugar da barra (não sai no print) e um clique
   nela desiste. Serve para abrir um menu antes do print. Fica lembrado.
4. **Colar** abre a imagem da área de transferência no editor; sem imagem, o
   aviso aparece na própria barra. **⚙** abre as Opções.
5. A barra **aparece na barra de tarefas** enquanto está aberta, inclusive na
   do segundo monitor, e pode ser **fixada** nela. Fechar a barra **não encerra
   o app**: ele continua na bandeja, com o atalho de teclado funcionando.
6. A barra foi pensada para **ficar aberta o dia todo** num canto do segundo
   monitor, com a área de trabalho remota em tela cheia no outro:
   - lembra **onde estava** (monitor e posição) e volta para lá;
   - se estava aberta quando o Windows desligou, **reabre sozinha** no próximo
     início (com o "iniciar com o Windows" ligado);
   - um alfinete na própria barra a deixa **sempre por cima** das outras
     janelas daquele monitor (desligado por padrão);
   - clicar num modo com a área remota em tela cheia no outro monitor
     funciona direto, sem atraso: o print congela os dois monitores.
6. Ícone da bandeja, atalho de teclado e início com o Windows **continuam
   iguais**. Quem nunca abrir a barra não percebe diferença nenhuma.

## 3. Etapas

### Etapa 1 — Instância única (corrige o defeito de hoje)

- Trava por usuário (`Mutex` com nome local à sessão) na entrada do app.
- O segundo processo **não sobe outra bandeja**: avisa o primeiro por um canal
  nomeado (`NamedPipe`, só do próprio usuário) e sai. O primeiro mostra a barra.
- Distinguir **como** o app foi aberto: pelo início com o Windows
  (`StartupTask`, ou `--tray` na chave Run de desenvolvimento) sobe só na
  bandeja, como hoje; aberto pela pessoa (ícone), mostra a barra.
- Conferido de fora, com o app de verdade (script de teste, sete passos): dois
  cliques → um processo; fechar a barra → app na bandeja e "barra fechada"
  gravado; início com o Windows → sem barra, ou com ela se estava aberta.

### Etapa 2 — A barra de captura

- Janela WinForms nativa e pequena, não uma página no WebView2: precisa abrir
  instantânea e não pesar os ~190 MB de um editor quente.
- Posição: no alto e ao centro do monitor sob o ponteiro, na área de trabalho
  útil. Reaberta, volta para onde estava naquele monitor.
- Os botões chamam o mesmo caminho do clique na bandeja (`CaptureAsync`), com a
  barra escondida antes do congelamento da tela — senão ela sai no print.
- O aquecimento do editor começa no clique, junto com o atraso e a seleção.
  Manter um editor quente o dia todo, só porque a barra está aberta, custaria
  ~190 MB parados; o caminho atual já esconde a espera atrás da seleção.
- Cursor e cores iguais aos da seleção atual; tema claro/escuro do Windows.

### Etapa 3 — Atraso e modos

- Atraso com contagem visível discreta (um número pequeno perto do ponteiro, que
  não entra no print) e Esc para desistir.
- Modo e atraso gravados nas configurações do app (as mesmas das Opções).
- *Janela*: sobre a tela congelada, destacar a janela sob o ponteiro e
  recortar só ela ao clicar. Os limites vêm das janelas que estavam visíveis no
  instante do congelamento (`DwmGetWindowAttribute` com a moldura real, sem a
  sombra), de cima para baixo na ordem em que se sobrepõem.
- *Tela inteira*: o monitor sob o ponteiro no clique, também sobre a imagem
  congelada — com dois monitores, a pessoa escolhe qual.

### Etapa 4 — Atalho na área de trabalho (não feita, ver §6)

- Um pacote MSIX não cria atalho na área de trabalho ao instalar, e as regras da
  Store pedem que isso não aconteça sem a pessoa pedir.
- Nas **Opções**, um botão **"Criar atalho na área de trabalho"** (e "Remover",
  quando já existe), só no app. O atalho aponta para o app instalado
  (`shell:AppsFolder\<família do pacote>!SnapLocal`), então sobrevive às
  atualizações da Store.
- Na **primeira vez** que a barra abrir, uma linha discreta oferecendo o atalho,
  que some depois de respondida.
- **Fixar na barra de tarefas** o Windows não deixa um app fazer sozinho. Fica
  uma dica na barra: "clique com o botão direito no ícone da barra de tarefas →
  Fixar". Com "Mostrar meus aplicativos em todas as barras de tarefas" ligado
  no Windows, o ícone fixado aparece também no segundo monitor — é o caminho
  mais curto para o caso da área de trabalho remota.

### Etapa 5 — Textos, testes e pacote

- Textos novos (barra, modos, atraso, atalho) nos **11 idiomas**, nos mesmos
  `extension/_locales` que o app já lê; `tools/check-locales.py` tem que passar.
  A extensão não usa essas chaves e não precisa de versão nova por causa delas.
- Testes:
  - dois processos → uma bandeja só;
  - início com o Windows → sem barra; clique no ícone → barra;
  - barra e seleção em **dois monitores**, inclusive com escalas diferentes;
  - **área de trabalho remota** em janela no segundo monitor e em tela cheia
    (com atraso);
  - atalho criado, aberto, removido, e ainda válido depois de atualizar o pacote.
- Versão **1.2.0 do app** (recurso novo). Captura de tela nova da barra para a
  ficha da Store (`tools/make-app-shots.py`), notas da versão nos 11 idiomas.
- Envio à Microsoft Store: o `.msix` arrastado à mão (55 MB), o resto pelo
  navegador.

## 4. O que fica de fora

- Gravação de vídeo, captura de janela com rolagem, captura de menus abertos
  (estes últimos já funcionam com o atraso).
- Mudanças na extensão de navegador.

## 5. Riscos

| Risco | Como tratar |
|---|---|
| O cliente de Área de Trabalho Remota em tela cheia fica por cima de tudo, inclusive da barra | O atraso existe para isso; testar no cenário real antes de publicar |
| O pacote MSIX abre um processo novo a cada clique no ícone | É exatamente o que a Etapa 1 trata |
| Atalho `.lnk` para app de pacote quebrar numa atualização | Apontar para `shell:AppsFolder`, não para o caminho do `.exe` (que muda a cada versão) |
| A Store recusar o atalho criado pelo app | Só cria quando a pessoa clica; nada na instalação |

## 6. Decisões

Tomadas em 11/12/2026:

1. **Uso real**: área de trabalho remota em **tela cheia num monitor**, e a barra
   do SnapLocal **fixa no outro**. Daí o §2.6 (lembrar posição, reabrir no
   início, sempre por cima).
2. **Modo *Janela*** entra nesta versão.
3. **Fechar a barra** mantém o app na bandeja.

4. **Três botões diretos** (Área, Janela, Tela) em vez de "Novo" + lista de
   modos: um clique a menos em cada print.
5. **Atalho na área de trabalho** (Etapa 4) fica de fora: com a barra sempre
   aberta e o ícone fixado na barra de tarefas, ele seria só mais um jeito de
   reabrir a barra. Quem quiser o ícone arrasta o SnapLocal do menu Iniciar
   para a área de trabalho, o que funciona agora que há instância única.
