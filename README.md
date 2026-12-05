<p align="center"><img src="logo.png" alt="TheTeenyRecomp" width="480"></p>

# TheTeenyRecomp

**TheTeenyRecomp** is a free, non-profit fan project created to preserve the game **Teeny Titans** and make it playable on computers, after it was removed from the mobile app stores.

The project uses a process of **recompiling the original game**, which lets it run on computers. For that, users must provide their own original copy of the game, from which the setup prepares and builds the PC version. **The project does not include or distribute the original game files.**

This is an independent project, with no official affiliation or support from Cartoon Network, Warner Bros. Discovery, DC or Grumpyface Studios. All rights to the original game, including its characters, names, trademarks, images and other protected elements, belong to their respective owners.

**Important:** this project is meant for preservation and does not replace owning the original files. Do not share the recompiled game, the extracted files or any other copyrighted content through this project.

> Português e Español: [mais abaixo](#português) · [más abajo](#español)

---

## Requirements

- Windows 10 or 11, 64-bit.
- Your own copy of **Teeny Titans 1.2.7** for Android, one of:
  - the original store APK **plus** its OBB (on the phone: `Android/obb/com.turner.ttgfigures/`), or
  - the Teeny Titans Recomp APK, which already contains everything.
- About 12 GB of free disk space during installation (the finished game takes about 2.3 GB).
- Internet on the first install: the setup downloads AssetRipper 2.0.0 and Unity 2017.4.36f1 from their official sites (exact versions, checked by SHA-256), unless they are already on the computer.
- Unity 2017.4.36f1, optional to install beforehand: [official installer](https://download.unity3d.com/download_unity/c663def8414c/Windows64EditorInstaller/UnitySetup64-2017.4.36f1.exe) (also in Unity's [download archive](https://unity.com/releases/editor/archive)). If you install it yourself, tick "I already have Unity 2017.4.36f1" in the setup and pick its `Unity.exe`.
- A free Unity account. If the computer has no Unity license yet, the setup opens Unity's own sign-in window once; choose **Unity Personal** and the setup continues on its own.

No APK, OBB or game file can be downloaded here, and none will be linked.

## Installing

1. Download `TheTeenyRecomp-v1.0.0.zip` from [Releases](../../releases) and extract it (do not run the setup from inside the zip): you get a `TheTeenyRecomp` folder with `Setup.exe` and `camada.zip` side by side.
2. Run `Setup.exe` and choose the setup language (Português, English, Español).
3. Choose your APK (and the OBB, for the original APK). The setup checks the files by their content and tells you if something is missing or unsupported.
4. Read the notice, choose the language the game opens in and the install folder.
5. Wait about an hour. The setup extracts your copy, prepares it in Unity, applies the port changes and builds the game.
6. Open the game from the last screen or from the desktop shortcut.

If something goes wrong, the full log is `setup-log.txt` in the game folder. Please attach it when you open an issue.

## Where things are

- Saves: `Documents\Teeny Titans\saves`.
- Game starting language: `TeenyTitans_Data\lang.txt` (delete it to follow the Windows language).
- Display settings (window / fullscreen, landscape / portrait): from the title screen and the pause menu.

## Known issues (v1)

- The tutorials are off: the game's tutorial scripts were not recovered yet, so new players get no guided steps. The game plays normally without them.
- The first install takes about an hour and needs Unity's free licence (see above).
- Some antivirus programs flag `Setup.exe` with generic "machine learning" detections. It is a false positive: the setup is small, not code-signed yet, and downloads and runs AssetRipper and the Unity installer, which looks like a "downloader" to those models. Its full source is in `setup/`, and you can build it yourself with `setup/build-setup.sh`.

Please report anything else in the [issues](../../issues), with `setup-log.txt` and, for in-game problems, `output_log.txt` from `%USERPROFILE%\AppData\LocalLow\Grumpyface Studios\Teeny Titans`.

## What is in this repository

- `setup/`: the installer (C#, .NET Framework 4.8, a single small exe).
- `camada/`: the port layer applied on top of your extracted copy: the game's code translated to C# so it runs on PC (it is derived from the original game's code; we do not claim otherwise), shaders written for PC, and small line patches to scenes, prefabs and animation controllers. No textures, models, sounds, scenes or other game assets.
- `PROCESS.md`: how the port was made, step by step: tools, decompiling, translating the code to C#, shaders, the layer and the setup (also in [Português](PROCESS.pt.md) and [Español](PROCESS.es.md)).
- `unity-project/PORT-CHANGES.md`: every port change, script by script.
- `scripts/`: the tools that make and check the layer (`recipe_layer.py`, `recipe_base.sh`, `recipe_diff.py`).

## Licence and the legal bit

The setup, the tools and the port changes we wrote are MIT licensed, see [LICENSE](LICENSE). The C# game code in `camada/` is a translation of the original game's code made to run on PC, so it is not ours to license and the MIT licence does not cover it. Nothing here covers Teeny Titans or any of its data. Bring your own game.

Not affiliated with or endorsed by Cartoon Network, Warner Bros. Discovery, DC or Grumpyface Studios.

**There are no donations.** Nothing here is sold, and nobody should be asking you for money for it.

Questions or problems: open an [issue](../../issues).

Built by Claude & eliasds.

---

## Português

**TheTeenyRecomp** é um projeto de fãs, gratuito e sem fins lucrativos, criado com o objetivo de preservar e tornar jogável no computador o game **Teeny Titans** (Mini Titãs), que foi removido das lojas de aplicativos para dispositivos móveis. O projeto **não inclui nem distribui os arquivos originais do jogo**: você fornece a sua própria cópia (APK + OBB originais da versão 1.2.7, ou o APK do Teeny Titans Recomp) e o `Setup.exe` monta a versão de PC no seu computador. Sem vínculo oficial ou apoio da Cartoon Network, Warner Bros. Discovery, DC ou Grumpyface Studios; todos os direitos pertencem aos respectivos detentores. Não compartilhe o jogo recompilado nem os arquivos extraídos.

### Requisitos

- Windows 10 ou 11, 64 bits, e uns 12 GB livres.
- A sua cópia do Teeny Titans 1.2.7: APK + OBB originais da loja, ou o APK do Teeny Titans Recomp.
- Internet na primeira instalação (o Setup baixa o AssetRipper e a Unity dos sites oficiais) e uma conta Unity gratuita (licença Personal).
- Unity 2017.4.36f1, se quiser instalar antes: [instalador oficial](https://download.unity3d.com/download_unity/c663def8414c/Windows64EditorInstaller/UnitySetup64-2017.4.36f1.exe) (também no [arquivo de versões da Unity](https://unity.com/releases/editor/archive)). Depois marque "Já tenho a Unity 2017.4.36f1 instalada" no Setup e escolha o `Unity.exe`.

### Instalação

Baixe o `TheTeenyRecomp-v1.0.0.zip` em [Releases](../../releases) e extraia (não rode o Setup de dentro do zip); na pasta extraída, rode o `Setup.exe`, escolha o seu APK (e o OBB, se for o original), leia o aviso, escolha o idioma do jogo e a pasta, e aguarde cerca de 1 hora. Se der erro, mande o `setup-log.txt` da pasta do jogo. Alguns antivírus acusam o `Setup.exe` por "machine learning": é falso positivo (ele baixa e roda o AssetRipper e o instalador da Unity, e ainda não tem assinatura digital); o código está em `setup/`.

## Español

**TheTeenyRecomp** es un proyecto de fans, gratuito y sin fines de lucro, creado con el objetivo de preservar y hacer jugable en la computadora el juego **Teeny Titans** (Mini Titanes), que fue retirado de las tiendas de aplicaciones para dispositivos móviles. El proyecto **no incluye ni distribuye los archivos originales del juego**: tú proporcionas tu propia copia (APK + OBB originales de la versión 1.2.7, o el APK de Teeny Titans Recomp) y `Setup.exe` arma la versión de PC en tu computadora. Sin vínculo oficial ni apoyo de Cartoon Network, Warner Bros. Discovery, DC o Grumpyface Studios; todos los derechos pertenecen a sus respectivos titulares. No compartas el juego recompilado ni los archivos extraídos.

### Requisitos

- Windows 10 u 11 de 64 bits y unos 12 GB libres.
- Tu copia de Teeny Titans 1.2.7: APK + OBB originales de la tienda, o el APK de Teeny Titans Recomp.
- Internet en la primera instalación (el Setup descarga AssetRipper y Unity de sus sitios oficiales) y una cuenta gratuita de Unity (licencia Personal).
- Unity 2017.4.36f1, si quieres instalarlo antes: [instalador oficial](https://download.unity3d.com/download_unity/c663def8414c/Windows64EditorInstaller/UnitySetup64-2017.4.36f1.exe) (también en el [archivo de versiones de Unity](https://unity.com/releases/editor/archive)). Luego marca "Ya tengo Unity 2017.4.36f1" en el Setup y elige `Unity.exe`.

### Instalación

Descarga `TheTeenyRecomp-v1.0.0.zip` en [Releases](../../releases) y extráelo (no ejecutes el Setup desde dentro del zip); en la carpeta extraída, ejecuta `Setup.exe`, elige tu APK (y el OBB, si es el original), lee el aviso, elige el idioma del juego y la carpeta, y espera alrededor de 1 hora. Si hay un error, envía el `setup-log.txt` de la carpeta del juego. Algunos antivirus marcan `Setup.exe` por "machine learning": es un falso positivo (descarga y ejecuta AssetRipper y el instalador de Unity, y aún no tiene firma digital); el código está en `setup/`.
