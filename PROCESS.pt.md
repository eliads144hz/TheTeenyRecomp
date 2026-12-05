[English](PROCESS.md) · [Português](PROCESS.pt.md) · [Español](PROCESS.es.md)

# Como o Teeny Titans foi portado para PC

Este documento conta, passo a passo, como o TheTeenyRecomp foi feito: de onde veio cada parte, que ferramentas foram usadas e por quê, o que foi traduzido à mão, o que foi reconstruído e o que o instalador faz no seu computador. O trabalho foi feito entre 13/11 e 04/12/2026 por Claude (Anthropic) e eliasds, em "levas" (etapas) com teste no jogo ao fim de cada uma.

---

## 1. O ponto de partida: por que não dá para "só rodar" o APK

O Teeny Titans 1.2.7 para Android foi feito com a **Unity 2017.4.36f1** e compilado com o **IL2CPP**. Isso importa muito:

- Num jogo Unity comum (backend **Mono**), o código do jogo fica dentro de DLLs .NET (`Assembly-CSharp.dll`). Essas DLLs guardam o código em IL, que se transforma de volta em C# quase perfeito com um descompilador.
- No **IL2CPP**, a Unity converte o C# em C++ e compila para código de máquina ARM do celular. O APK traz só `lib/arm64-v8a/libil2cpp.so` (25 MB de código ARM64) e um arquivo `global-metadata.dat` com os nomes das classes, campos e métodos. **O código C# original não existe mais em lugar nenhum do APK.**

Ou seja: os gráficos, sons, cenas e animações estão lá, mas a lógica do jogo (batalha, loja, missões, save, torneios…) só existe como instruções ARM64. Não há como executar isso no Windows. Para ter o jogo no PC foi preciso **reconstruir o código em C#** e montar de novo um projeto Unity que gere uma versão Windows.

## 2. As duas metades do jogo

| Parte | De onde vem | Como foi tratada |
|---|---|---|
| **Dados** (texturas, modelos, sons, cenas, prefabs, animações, materiais, textos) | Do próprio APK/OBB | Extraídos com o **AssetRipper**, que devolve um projeto Unity |
| **Código** (as ~900 classes do jogo) | Só existe como ARM64 no `libil2cpp.so` | **Traduzido para C#** a partir do código descompilado |

A regra do projeto desde o começo: **nenhum arquivo do jogo é distribuído**. Os dados vêm sempre da cópia de quem instala; o repositório só tem o que nós escrevemos e as diferenças (patches) sobre o que o AssetRipper extrai.

## 3. Extraindo os dados: AssetRipper

- **Ferramenta:** AssetRipper 2.0.0 (código aberto).
- **Entrada:** a pasta `assets/` do APK. Ela contém `assets/bin/Data/`, com as cenas `level0…level11`, os `sharedassetsN.assets`, os `.resource` (áudio) e os `.resS` (texturas). Com o APK original, os dados grandes vêm do **OBB** (`main.1151.com.turner.ttgfigures.obb`), que é outro zip com a mesma estrutura.
- **Saída:** um projeto Unity completo, com cenas, prefabs, texturas em PNG, sons em OGG, animações, AnimatorControllers e materiais.
- **O que vem quebrado e precisou de trabalho:**
  - **Scripts:** vêm só como "esqueletos": classes com os campos certos e os métodos vazios (`return null;`). Veja a seção 4.
  - **Shaders:** os originais estão compilados para OpenGL ES e não podem ser recuperados. O AssetRipper põe shaders "dummy" que não desenham nada direito. Veja a seção 6.
  - **Configurações de textura:** as texturas foram decodificadas dos formatos do celular (ETC/RGBA4444), e a importação padrão as comprimiria de novo. Veja a seção 6.

Depois da extração, o projeto é aberto **uma vez** na Unity 2017.4.36f1 em modo batch. A importação da Unity reescreve muitos arquivos, e é sobre esse projeto já importado que a nossa camada se aplica (seção 9).

## 4. Recuperando o código: do ARM64 para C#

Esta é a parte principal do port. São 1379 arquivos de pseudocódigo descompilado, traduzidos para **894 arquivos C#, cerca de 125 mil linhas**.

### 4.1 Nomes, tipos e assinaturas: Il2CppDumper

O **Il2CppDumper** lê o `libil2cpp.so` e o `global-metadata.dat` e gera:

- `dump.cs`: todas as classes do jogo, com namespaces, campos, tipos, atributos, assinaturas de métodos e o **endereço de cada método** dentro do `.so`;
- `il2cpp.h`: as estruturas C de cada classe (layout dos campos na memória);
- `script.json`: endereço → nome de cada método, para o descompilador;
- `stringliteral.json`: todas as strings literais do código;
- `DummyDll/`: DLLs "falsas" com as classes e campos, mas sem código (usadas depois para comparar layouts).

Com isso, o esqueleto de cada classe já sai **exato**: mesmos campos, na mesma ordem, com os mesmos tipos. Isso é essencial porque as cenas e prefabs do jogo guardam os valores desses campos e só carregam se a classe C# tiver o mesmo formato.

### 4.2 O corpo dos métodos: Ghidra

- **Ferramenta:** Ghidra 12.2 (NSA, código aberto), rodando sem janela (modo headless) com o JDK 25.
- **Scripts próprios** (`scripts/ghidra/`):
  - `ApplyIl2CppTypes.java` importa as estruturas do `il2cpp.h` e aplica os nomes e assinaturas do `script.json`. Assim, o pseudocódigo fala `__this->fields.playerName` em vez de `*(param_1 + 0x48)`.
  - `DecompByName.java` e `DecompByAddr.java` descompilam os métodos de cada classe e gravam **um arquivo `.c` por classe** em `decompiled/`. Corrotinas e lambdas ficam em arquivos próprios (`Classe._Metodo_c__Iterator0.c`, `Classe.<>m__0`).

O resultado é um "C" que descreve exatamente o que o ARM64 faz, mas cheio de ruído do runtime do IL2CPP.

### 4.3 Limpando o pseudocódigo

- `scripts/clean_decompiled.py` remove o ruído do IL2CPP:
  - inicialização preguiçosa de metadados;
  - checagens de construtor estático;
  - os "throw NullReferenceException" implícitos.
- `scripts/resolve.py` lê o ELF do `.so`, aplica as realocações ARM64 e descobre o que cada endereço `PTR_DAT_…`/`UNK_…` guarda:
  - uma string literal;
  - um tipo ou um método;
  - uma chamada interna da Unity (por exemplo `UnityEngine.Transform::get_position`);
  - um número em ponto flutuante.

  O script anota cada linha com o que achou (`/* "texto" */`, `/* float 0.5 */`…).

A saída vai para `decompiled-clean/`: o mesmo código, legível e com todas as constantes resolvidas.

### 4.4 A tradução

A tradução de pseudo-C para C# foi feita classe por classe por agentes do Claude, trabalhando em lotes, com instruções fixas (`scripts/TK2D_BRIEF.md` e `scripts/PORT_BRIEF.md`). Regras principais:

1. **Fidelidade:** traduzir o que o binário faz, incluindo casos de borda e constantes numéricas. Nada de inventar comportamento: o que não dá para recuperar fica vazio, com `// not translated: <motivo>`.
2. **Nunca mudar** campo, tipo de campo, ordem, assinatura, atributo, classe base ou nome de classe, porque os dados do jogo dependem disso.
3. **Save idêntico:** chaves do PlayerPrefs, nomes de campos JSON e nomes de arquivo iguais aos do binário, byte a byte, para o PC ler um save do celular.
4. **Strings exatas:** toda string literal é resolvida, nunca digitada de memória.
5. **Código de celular** (anúncios, analytics, Google Play, compras, web view): traduzido como está, com as checagens de plataforma do próprio jogo. Só o que não existe no Windows fica de fora, marcado `// not translated: <api> is mobile-only`.

**Ordem da tradução:**
- Primeiro o **2D Toolkit (tk2d)**, a biblioteca de sprites, câmera 2D, animação e interface que o jogo usa em quase tudo.
- Depois as classes do jogo, **por cena**. `scripts/callgraph.py` calcula, a partir dos scripts que cada cena usa, todas as classes alcançáveis pelas chamadas no pseudocódigo e quais ainda estão vazias. Isso virou a fila de cada leva: cidade, loja, batalha, torneios, Torre dos Titãs, Liga da Justiça…
- Ajudantes automáticos:
  - `fill_trivial_getters.py` preenche propriedades que só devolvem um campo;
  - `fill_ctor_collections.py` cria as listas e dicionários que o construtor original cria.

**Bibliotecas de terceiros** compiladas dentro do jogo:
- **TextMesh Pro** foi traduzido como o resto do código.
- **DOTween** e **Newtonsoft.Json** usam as DLLs oficiais publicadas pelos autores.

Depois da tradução, cada classe foi conferida com `tools/layoutdiff` (Mono.Cecil), que compara os campos serializados das nossas DLLs com as DummyDll do jogo. O resultado: das 599 classes com campos, só uma difere, e de forma equivalente (um enum no lugar de um int do mesmo tamanho).

### 4.5 O que é nosso e o que é do jogo

Todo o C# em `Scripts/Assembly-CSharp/` é **derivado do código do jogo** (uma tradução). Não dizemos o contrário, e ele não está sob a nossa licença MIT. O que o port acrescentou está marcado no código:

- `// Port-only:` mudança feita para o PC (145 marcas), cada uma registrada em `unity-project/PORT-CHANGES.md`;
- `// shortcut:` limite conhecido;
- `PORTDEBUG-TEMP` código só de teste, ativado por variáveis de ambiente.

## 5. De celular para PC: o que o port acrescenta

Scripts novos em `Scripts/Port/`:

| Script | Para quê |
|---|---|
| `PortPointer` | Mouse vira toque: clique, arrastar, segurar, e a roda do mouse vira o "pinça" de zoom. |
| `PortKeyMove` | Andar pela cidade com WASD/setas. |
| `PortDisplaySettings` | Janela ou tela cheia, resolução, modo horizontal ou vertical, no menu e na pausa. |
| `PortWiden` | Telas pensadas para celular ajustadas para 16:9 (loading, pausa, diálogos, revelação do boneco, VICTORY…). |
| `PortCulture` | O jogo lê números dos seus dados conforme o idioma do sistema; no celular era sempre o formato neutro. Num Windows em português (vírgula decimal) os números saíam errados, então o port fixa o formato neutro. |
| `PortFlags` | Opções de linha de comando para testes (`-skipintro`, `-portdebug`) e o console de depuração, escondido na versão de jogador (`TeenyTitans_Data/debug.txt`). |
| `PortDebugDump` / `PortInputLog` | Só com `-portdebug`: registros de câmera e de toque, prints pedidos pelos scripts de teste e toques/teclas injetados para os testes automáticos. |

Outras mudanças:
- Saves em `Documentos\Teeny Titans\saves`.
- Botão de fechar.
- Idioma inicial escolhido no instalador (`lang.txt`).
- Ícone do jogo no .exe, tirado do próprio APK.
- Correções de bugs que só apareciam no PC: ordem de desenho entre câmeras, softlocks no fim da batalha, marcador do mapa, ícones da Silkie, título da faixa de missão na loja…

## 6. Shaders e texturas

- **Shaders:** os originais só existem compilados para o celular. Os do AssetRipper declaram `unity_MatrixVP` à mão e a Unity 2017 nunca preenche essa variável, então tudo virava um ponto na tela.
  - `scripts/write_shaders.py` reescreve cada shader com um corpo novo, reconstruído a partir do **nome** e das **propriedades** dele (Toon, Unlit, partículas…).
  - `scripts/write_tmp_shaders.py` faz o mesmo com os shaders de texto do TextMesh Pro (SDF com contorno e sombra).

  Nome e propriedades são mantidos, para que os materiais do jogo continuem ligados a eles. Limite conhecido: efeitos raros do TMP (bevel, glow) saem planos.
- **Texturas:** `scripts/fix_texture_import.py` deixa todas sem nova compressão, porque já passaram por uma compressão de celular. As texturas dos prédios 3D da cidade ganham mipmaps e filtro anisotrópico, para não cintilarem de longe.

## 7. Montando o jogo

- **Unity 2017.4.36f1**, a mesma versão do jogo original, mas com backend **Mono** e alvo **Windows 64 bits**. O original era IL2CPP para Android.
- `Assets/Editor/PortBuild.cs` é o build em modo batch (`PortBuild.Release` / `PortBuild.Dev`). `scripts/build.sh` chama a Unity sem janela.
- `scripts/check.sh` compila todo o C# rapidamente para conferir antes de cada build.

## 8. Testes

- `scripts/test-city.sh` abre uma cópia da build com **saves de teste isolados** (`-savedir`); o save do jogador nunca é tocado. Depois:
  - injeta toques e teclas dentro do próprio jogo (`PortInputLog`), sem mexer no mouse do computador;
  - tira prints de dentro do jogo;
  - lista as exceções do log com arquivo e linha.
- Variáveis `PORT_*` (só em teste) levam direto a uma batalha, torneio ou loja, ou forçam um cenário (habilidade dourada, missão, boneco).
- No fim de cada leva houve teste jogando. Um testador zerou o jogo inteiro na build de 30/11 e mandou a lista de bugs que fecharam a v1. Esses bugs foram conferidos de novo no jogo com uma cópia de um save avançado.

## 9. Distribuindo sem distribuir o jogo: a camada e o Setup

### 9.1 A camada (`camada/`)

`scripts/recipe_layer.py make` compara o nosso projeto com projetos "base": o que o AssetRipper + a Unity produzem a partir de cada pacote suportado. São três bases:

1. APK original 1.2.7 + OBB;
2. APK do Teeny Titans Recomp de 12/11;
3. APK do Teeny Titans Recomp de 24/11.

O resultado:

- `files/`: só arquivos **nossos** e inteiros: o código C#, os shaders reescritos, as configurações do projeto, o build;
- `patches/`: para cada cena, prefab ou AnimatorController que o port mudou, **só as linhas alteradas**, com o SHA-256 do arquivo antes e depois e uma variante por base;
- `guidmap.tsv`: os IDs de asset do nosso projeto (o AssetRipper sorteia IDs novos a cada extração);
- `layer.json`: renomeações, exclusões, a lista de patches e os arquivos que vêm direto do APK do jogador (vídeos de abertura e ícone).

**Travas contra arquivo do jogo:**
- O `make` **falha** se algum arquivo do jogo for parar inteiro na camada.
- `scripts/github-package.sh` confere tudo o que vai para o GitHub: compara o hash de cada arquivo com os do jogo e rejeita tipos de asset (áudio, imagem, modelo…).

**Prova:** `scripts/proof-3bases.sh` aplica a camada, com o mesmo código C# do Setup, numa cópia limpa de cada base e compara com o nosso projeto. Em 04/12 o resultado foi **zero diferenças** nas três.

### 9.2 O Setup (`setup/Setup.cs`)

Um único `Setup.exe` de ~100 KB, em C# WinForms sobre o .NET Framework 4.8, que já vem no Windows. Não precisa de Python nem de admin, e tem telas em português, inglês e espanhol. O que ele faz:

1. **Identifica** o APK e o OBB pelo conteúdo (hash de arquivos-chave) e recusa versões ou arquivos que não conhece.
2. **Unity 2017.4.36f1:**
   - acha a Unity nas pastas padrão;
   - ou usa a que você indicar, e só aceita se for exatamente essa versão;
   - ou baixa do site oficial e confere o SHA-256.

   Garante a licença gratuita (Personal) da Unity.
3. Extrai `assets/` e `lib/` do APK (e do OBB por cima).
4. Roda o **AssetRipper** sem janela (baixado do GitHub oficial, conferido por SHA-256).
5. Importa uma vez na Unity e **aplica a camada**. Cada patch só é aplicado se o SHA-256 do arquivo bater.
6. Faz o **build** e copia o jogo para a pasta escolhida.

O registro completo fica em `setup-log.txt`.

## 10. Linha do tempo resumida

| Leva | Data | Resultado |
|---|---|---|
| 1–2 | 13–14/11 | Extração (AssetRipper, Il2CppDumper, Ghidra), primeiros esqueletos, tk2d traduzido, build Windows abrindo |
| 3 | 15/11 | Cidade aparece; TextMesh Pro traduzido; textos nos 9 idiomas |
| 4 / 4b | 16/11 | Interação da cidade; clique, arrasto e WASD |
| 5 | 16/11 | Mundo da cidade, interface, roda do mouse, texturas com mipmaps |
| 6–7 | 17–20/11 | Lojas: abrir, comprar, revelar o boneco |
| 8 | 21–23/11 | Batalhas completas, torneios, danças da vitória, saves em Documentos |
| 9 | 24–29/11 | Liga da Justiça, Torre dos Titãs, configurações de tela, 16:9 |
| 10 | 29/11–04/12 | Correções do testador, Setup, camada para 3 pacotes, pacote do GitHub |

## 11. Ferramentas usadas

| Ferramenta | Versão | Para quê | Licença |
|---|---|---|---|
| Unity | 2017.4.36f1 | Projeto e build Windows | Licença Personal gratuita (baixada do site oficial, nunca redistribuída) |
| AssetRipper | 2.0.0 | Extrair os dados do APK/OBB | GPL-3.0 (baixado na hora, não embutido) |
| Il2CppDumper | — | Metadados: classes, campos, assinaturas, endereços | MIT |
| Ghidra | 12.2 | Descompilar o ARM64 em pseudo-C | Apache-2.0 |
| Eclipse Temurin JDK | 25 | Rodar o Ghidra | GPL-2.0 com exceção de classpath |
| Mono.Cecil | (da Unity) | Comparar layouts de classes | MIT |
| Python 3 | — | Scripts de limpeza, tradução assistida, camada, testes | PSF |
| .NET Framework | 4.8 | Setup.exe | Componente do Windows |
| Titan One | — | Fonte do logo | SIL Open Font License |
| Claude (Anthropic) | — | Tradução do código, ferramentas, testes e coordenação | — |

## 12. Depois da v1

- **Tutoriais:** os scripts dos tutoriais estão traduzidos mas ainda não foram testados, então ficam desligados na v1.
- **Conversor sem Unity:** um estudo (`scripts/convert_proto.py`, `scripts/sfile.py`) mostrou que o player Windows da Unity carrega os dados do Android quase direto, trocando o campo de plataforma de cada arquivo serializado. Isso pode, no futuro, dispensar a Unity e a hora de instalação.
