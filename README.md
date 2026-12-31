<p align="center"><img src="logo.png" alt="TheTeenyRecomp" width="480"></p>

# TheTeenyRecomp

**TheTeenyRecomp** is a free, non-profit fan project created to preserve the game **Teeny Titans** and make it playable on computers, after it was removed from the mobile app stores.

The project uses a process of **recompiling the original game**, which lets it run on computers. For that, users must provide their own original copy of the game, from which the setup prepares and builds the PC version. **The project does not include or distribute the original game files.**

This is an independent project, with no official affiliation or support from Cartoon Network, Warner Bros. Discovery, DC or Grumpyface Studios. All rights to the original game, including its characters, names, trademarks, images and other protected elements, belong to their respective owners.

**Important:** this project is meant for preservation and does not replace owning the original files. Do not share the recompiled game, the extracted files or any other copyrighted content through this project.

> Português e Español: [mais abaixo](#português) · [más abajo](#español)

> **New in v1.1: Unity is no longer needed.** Up to v1.0.0 the setup downloaded Unity 2017.4 and AssetRipper, needed a free Unity account, internet, about 12 GB free and about an hour. From v1.1.0 on it converts your copy by itself: no Unity, no account, no internet, about 4 GB free and about a minute. Already on v1.0.0? Run the new `Setup.exe`, press **Update the game…** and pick your game folder: your save is kept.

---

## Requirements

- Windows 10 or 11, 64-bit.
- Your own copy of **Teeny Titans 1.2.7** for Android, one of:
  - the original store APK **plus** its OBB (on the phone: `Android/obb/com.turner.ttgfigures/`), or
  - the Teeny Titans Recomp APK, which already contains everything, or
  - a modified (fan mod) Teeny Titans 1.2.7 APK, for the quick install.
- To play: a 64-bit dual-core CPU (~2 GHz), 4 GB of RAM and a DirectX 11 GPU (Intel HD 4000, Radeon HD 7000, GeForce 400 or newer). Recommended: quad-core, 8 GB of RAM, a GPU with 2 GB (or Intel UHD 620+) and an SSD.
- To install: about 4 GB of free disk space while installing; the finished game takes about 1 GB (compressed textures, the default) or 2.3 GB (full-quality textures). The install uses about 250 MB of RAM and takes a few minutes. No internet, no Unity and no account needed.

No APK, OBB or game file can be downloaded here, and none will be linked.

## Installing

Using [RecompLauncher](https://recomplauncher.com)? Add TheTeenyRecomp there and pick your APK (and OBB): it does the steps below for you.

1. Download `TheTeenyRecomp-v1.5.6-Windows-x64.zip` from [Releases](../../releases) and extract it (do not run it from inside the zip): the folder has `TheTeenyRecomp.exe` and `shell.zip` side by side.
2. Run `TheTeenyRecomp.exe` (the setup; `Setup.exe` up to v1.5.5) and choose the setup language (Português, English, Español).
3. Choose your APK (and the OBB, for the original APK). The setup checks the files by their content and tells you if something is missing or unsupported.
4. Read the notice, choose the language the game opens in, the install folder and whether to compress the textures.
5. Wait a few minutes. The setup reads your copy, converts it for PC (textures, shaders, Direct3D 11) and puts it in the player shell.
6. Open the game from the last screen or from the desktop shortcut.

To update an earlier install, press **Update the game…** on the setup's first screen and pick the game folder: the setup shows the installed version, reuses your APK/OBB and keeps your save.

If something goes wrong, the full log is `setup-log.txt` in the game folder. Please attach it when you open an issue.

## Where things are

- Saves: `Documents\Teeny Titans\saves`.
- Game starting language: `TeenyTitans_Data\lang.txt` (delete it to follow the Windows language).
- Display settings (window / fullscreen, landscape / portrait, FPS limit, tips on / off): from the title screen and the pause menu.

## Game Link file (gamelink.txt)

On the phone, Game Link (Settings) opened the Go Figure app with the bonus figure to unlock. On PC, tapping a figure there writes `Documents\Teeny Titans\gamelink.txt` instead (no Go Figure for PC exists yet, so the file just waits for it). Format: plain UTF-8 text, one figure per line, the same values the phone game sent to Go Figure (`unlockfig`): `hooded_hood` (always), `mr_chibi` (only after you own Mr. Chibi, UID 81, by finishing the game). The file is rewritten on every tap. A Go Figure PC port should read it at start and unlock each listed figure the same way the original `unlockfig` did.

## Known issues (v1.5.5)

- Some antivirus programs flag `Setup.exe` with generic "machine learning" detections. It is a false positive: the setup is small, not code-signed yet, and unpacks and converts files, which looks suspicious to those models. Its full source is in `setup/`, and you can build it yourself with `setup/build-setup.sh`. Since v1.5.5 the release `Setup.exe` downloads nothing (quick install only), which cleared almost all of those flags.
- Red X's Smokescreen can turn the battle screen flat blue on wide screens (planned for v1.5.6).
- The controller highlight and guide arrow still need polish, mostly in the shop (planned for v1.5.6).

Please report anything else in the [issues](../../issues), with `setup-log.txt` and, for in-game problems, `output_log.txt` from `%USERPROFILE%\AppData\LocalLow\Grumpyface Studios\Teeny Titans`.

## What is in this repository

- `setup/`: the installer (C#, .NET Framework 4.8, a single small exe).
- `tools/converter/`: the converter the setup runs on your copy: Android textures to PC, the PC shaders, the Direct3D 11 settings.
- `shell.zip` (in the release only): the player shell, built by us: Unity's runtime, the port's compiled code and its PC shaders. No game files; see [UNITY-NOTICE.txt](UNITY-NOTICE.txt).
- `layer/` (aka **source**, the port's source code): the port layer applied on top of your extracted copy: the game's code translated to C# so it runs on PC (it is derived from the original game's code; we do not claim otherwise), shaders written for PC, and small line patches to scenes, prefabs and animation controllers. No textures, models, sounds, scenes or other game assets.
- `PROCESS.md`: how the port was made, step by step: tools, decompiling, translating the code to C#, shaders, the layer (aka source) and the setup (also in [Português](PROCESS.pt.md) and [Español](PROCESS.es.md)).
- `unity-project/PORT-CHANGES.md`: every port change, script by script.
- `scripts/`: the tools that make and check the layer, aka source (`recipe_layer.py`, `recipe_base.sh`, `recipe_diff.py`).

## Licence and the legal bit

The setup, the tools and the port changes we wrote are MIT licensed, see [LICENSE](LICENSE). The C# game code in `layer/` (the source) is a translation of the original game's code made to run on PC, so it is not ours to license and the MIT licence does not cover it. Nothing here covers Teeny Titans or any of its data. Bring your own game.

`shell.zip` contains the Unity runtime (Unity 2017.4), distributed as part of this project under the Unity terms; see [UNITY-NOTICE.txt](UNITY-NOTICE.txt). "Unity" is a trademark of Unity Technologies.

Not affiliated with or endorsed by Cartoon Network, Warner Bros. Discovery, DC or Grumpyface Studios.

**There are no donations.** Nothing here is sold, and nobody should be asking you for money for it.

Questions or problems: open an [issue](../../issues).

Built by Claude & eliasds.

---

## Português

**TheTeenyRecomp** é um projeto de fãs, gratuito e sem fins lucrativos, criado com o objetivo de preservar e tornar jogável no computador o game **Teeny Titans** (Mini Titãs), que foi removido das lojas de aplicativos para dispositivos móveis. O projeto **não inclui nem distribui os arquivos originais do jogo**: você fornece a sua própria cópia (APK + OBB originais da versão 1.2.7, ou o APK do Teeny Titans Recomp) e o `Setup.exe` monta a versão de PC no seu computador. Sem vínculo oficial ou apoio da Cartoon Network, Warner Bros. Discovery, DC ou Grumpyface Studios; todos os direitos pertencem aos respectivos detentores. Não compartilhe o jogo recompilado nem os arquivos extraídos.

> **Novo na v1.1: não precisa mais da Unity.** Até a v1.0.0 o setup baixava a Unity 2017.4 e o AssetRipper, pedia uma conta Unity gratuita, internet, uns 12 GB livres e cerca de 1 hora. A partir da v1.1.0 ele converte a sua cópia sozinho: sem Unity, sem conta, sem internet, uns 4 GB livres e cerca de 1 minuto. Já tem a v1.0.0? Rode o novo `Setup.exe`, clique em **Atualizar o jogo…** e escolha a pasta do jogo: o seu save é mantido.

### Requisitos

- Windows 10 ou 11, 64 bits. Para jogar: CPU dual-core ~2 GHz, 4 GB de RAM e GPU DirectX 11 (Intel HD 4000, Radeon HD 7000, GeForce 400 ou mais novas). Recomendado: quad-core, 8 GB, GPU com 2 GB (ou Intel UHD 620+) e SSD.
- A sua cópia do Teeny Titans 1.2.7: APK + OBB originais da loja, ou o APK do Teeny Titans Recomp.
- Uns 4 GB livres durante a instalação; o jogo pronto ocupa cerca de 1 GB (texturas comprimidas, o padrão) ou 2,3 GB (qualidade máxima). Sem internet, sem Unity e sem conta.

### Instalação

Usa o [RecompLauncher](https://recomplauncher.com)? Adicione o TheTeenyRecomp lá e escolha o seu APK (e o OBB): ele faz os passos abaixo por você.

Baixe o `TheTeenyRecomp-v1.5.6-Windows-x64.zip` em [Releases](../../releases) e extraia (não rode de dentro do zip); na pasta extraída (`TheTeenyRecomp.exe` e `shell.zip` lado a lado), rode o `TheTeenyRecomp.exe` (o setup; `Setup.exe` até a v1.5.5), escolha o seu APK (e o OBB, se for o original), leia o aviso, escolha o idioma do jogo, a pasta e se quer texturas comprimidas, e aguarde alguns minutos. Se der erro, mande o `setup-log.txt` da pasta do jogo. Alguns antivírus acusam o `Setup.exe` por "machine learning": é falso positivo (ele ainda não tem assinatura digital); o código está em `setup/` e `tools/converter/`. O `shell.zip` traz o runtime da Unity sob os termos da Unity (veja [UNITY-NOTICE.txt](UNITY-NOTICE.txt)) e nenhum arquivo do jogo.

### Arquivo do Game Link (gamelink.txt)

No celular, o Game Link (Configurações) abria o app Go Figure com a figura bônus a liberar. No PC, tocar numa figura ali grava `Documentos\Teeny Titans\gamelink.txt` (ainda não existe Go Figure para PC; o arquivo fica guardado para ele). Formato: texto UTF-8, uma figura por linha, os mesmos valores que o jogo do celular mandava ao Go Figure (`unlockfig`): `hooded_hood` (sempre) e `mr_chibi` (só depois de ganhar o Mr. Chibi, UID 81, zerando o jogo). O arquivo é regravado a cada toque.

## Español

**TheTeenyRecomp** es un proyecto de fans, gratuito y sin fines de lucro, creado con el objetivo de preservar y hacer jugable en la computadora el juego **Teeny Titans** (Mini Titanes), que fue retirado de las tiendas de aplicaciones para dispositivos móviles. El proyecto **no incluye ni distribuye los archivos originales del juego**: tú proporcionas tu propia copia (APK + OBB originales de la versión 1.2.7, o el APK de Teeny Titans Recomp) y `Setup.exe` arma la versión de PC en tu computadora. Sin vínculo oficial ni apoyo de Cartoon Network, Warner Bros. Discovery, DC o Grumpyface Studios; todos los derechos pertenecen a sus respectivos titulares. No compartas el juego recompilado ni los archivos extraídos.

> **Nuevo en la v1.1: ya no hace falta Unity.** Hasta la v1.0.0 el instalador descargaba Unity 2017.4 y AssetRipper, pedía una cuenta de Unity gratuita, internet, unos 12 GB libres y cerca de 1 hora. Desde la v1.1.0 convierte tu copia por sí solo: sin Unity, sin cuenta, sin internet, unos 4 GB libres y cerca de 1 minuto. ¿Ya tienes la v1.0.0? Ejecuta el nuevo `Setup.exe`, pulsa **Actualizar el juego…** y elige la carpeta del juego: tu partida se mantiene.

### Requisitos

- Windows 10 u 11 de 64 bits. Para jugar: CPU dual-core ~2 GHz, 4 GB de RAM y GPU DirectX 11 (Intel HD 4000, Radeon HD 7000, GeForce 400 o más nuevas). Recomendado: quad-core, 8 GB, GPU con 2 GB (o Intel UHD 620+) y SSD.
- Tu copia de Teeny Titans 1.2.7: APK + OBB originales de la tienda, o el APK de Teeny Titans Recomp.
- Unos 4 GB libres durante la instalación; el juego listo ocupa cerca de 1 GB (texturas comprimidas, por defecto) o 2,3 GB (calidad máxima). Sin internet, sin Unity y sin cuenta.

### Instalación

¿Usas [RecompLauncher](https://recomplauncher.com)? Agrega TheTeenyRecomp allí y elige tu APK (y el OBB): hace los pasos de abajo por ti.

Descarga `TheTeenyRecomp-v1.5.6-Windows-x64.zip` en [Releases](../../releases) y extráelo (no lo ejecutes desde dentro del zip); en la carpeta extraída (`TheTeenyRecomp.exe` y `shell.zip` juntos), ejecuta `TheTeenyRecomp.exe` (el instalador; `Setup.exe` hasta la v1.5.5), elige tu APK (y el OBB, si es el original), lee el aviso, elige el idioma del juego, la carpeta y si quieres texturas comprimidas, y espera unos minutos. Si hay un error, envía el `setup-log.txt` de la carpeta del juego. Algunos antivirus marcan `Setup.exe` por "machine learning": es un falso positivo (aún no tiene firma digital); el código está en `setup/` y `tools/converter/`. `shell.zip` trae el runtime de Unity bajo los términos de Unity (ver [UNITY-NOTICE.txt](UNITY-NOTICE.txt)) y ningún archivo del juego.

### Archivo de Game Link (gamelink.txt)

En el teléfono, Game Link (Ajustes) abría la app Go Figure con la figura extra a desbloquear. En PC, tocar una figura ahí escribe `Documentos\Teeny Titans\gamelink.txt` (todavía no existe Go Figure para PC; el archivo queda guardado para él). Formato: texto UTF-8, una figura por línea, los mismos valores que el juego del teléfono enviaba a Go Figure (`unlockfig`): `hooded_hood` (siempre) y `mr_chibi` (solo después de conseguir a Mr. Chibi, UID 81, al terminar el juego). El archivo se reescribe en cada toque.
