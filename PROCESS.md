[English](PROCESS.md) · [Português](PROCESS.pt.md) · [Español](PROCESS.es.md)

# How Teeny Titans was ported to PC

This document tells, step by step, how TheTeenyRecomp was made: where each part came from, which tools were used and why, what was translated by hand, what was rebuilt, and what the installer does on your computer. The work was done between 13/11 and 04/12/2026 by Claude (Anthropic) and eliasds, in "batches" (stages), with a test in the game at the end of each one.

---

## 1. The starting point: why you can't just "run" the APK

Teeny Titans 1.2.7 for Android was made with **Unity 2017.4.36f1** and compiled with **IL2CPP**. This matters a lot:

- In a regular Unity game (**Mono** backend), the game code sits inside .NET DLLs (`Assembly-CSharp.dll`). These DLLs store the code as IL, which a decompiler turns back into almost perfect C#.
- With **IL2CPP**, Unity converts the C# to C++ and compiles it to ARM machine code for the phone. The APK ships only `lib/arm64-v8a/libil2cpp.so` (25 MB of ARM64 code) and a `global-metadata.dat` file with the names of classes, fields and methods. **The original C# code no longer exists anywhere in the APK.**

In other words: the graphics, sounds, scenes and animations are there, but the game logic (battle, shop, missions, save, tournaments…) exists only as ARM64 instructions. There is no way to run that on Windows. To have the game on PC, we had to **rebuild the code in C#** and assemble a Unity project again that produces a Windows version.

## 2. The two halves of the game

| Part | Where it comes from | How it was handled |
|---|---|---|
| **Data** (textures, models, sounds, scenes, prefabs, animations, materials, texts) | From the APK/OBB itself | Extracted with **AssetRipper**, which returns a Unity project |
| **Code** (the ~900 game classes) | Exists only as ARM64 in `libil2cpp.so` | **Translated to C#** from the decompiled code |

The project rule from the start: **no game file is distributed**. The data always comes from the installer's own copy. The repository holds only what we wrote and the differences (patches) over what AssetRipper extracts.

## 3. Extracting the data: AssetRipper

- **Tool:** AssetRipper 2.0.0 (open source).
- **Input:** the `assets/` folder of the APK. It contains `assets/bin/Data/`, with the scenes `level0…level11`, the `sharedassetsN.assets`, the `.resource` files (audio) and the `.resS` files (textures). With the original APK, the large data comes from the **OBB** (`main.1151.com.turner.ttgfigures.obb`), which is another zip with the same structure.
- **Output:** a complete Unity project, with scenes, prefabs, PNG textures, OGG sounds, animations, AnimatorControllers and materials.
- **What comes out broken and needed work:**
  - **Scripts:** they come only as "skeletons": classes with the right fields and empty methods (`return null;`). See section 4.
  - **Shaders:** the originals are compiled for OpenGL ES and cannot be recovered. AssetRipper puts in "dummy" shaders that don't draw anything properly. See section 6.
  - **Texture settings:** the textures were decoded from the phone formats (ETC/RGBA4444), and the default import would compress them again. See section 6.

After extraction, the project is opened **once** in Unity 2017.4.36f1 in batch mode. Unity's import rewrites many files, and our layer (aka source: the port's source code, folder `layer/`) is applied on top of this already imported project (section 9).

## 4. Recovering the code: from ARM64 to C#

This is the main part of the port. There are 1379 files of decompiled pseudocode, translated into **894 C# files, about 125 thousand lines**.

### 4.1 Names, types and signatures: Il2CppDumper

**Il2CppDumper** reads `libil2cpp.so` and `global-metadata.dat` and generates:

- `dump.cs`: all the game classes, with namespaces, fields, types, attributes, method signatures and the **address of each method** inside the `.so`;
- `il2cpp.h`: the C structs of each class (memory layout of the fields);
- `script.json`: address → name of each method, for the decompiler;
- `stringliteral.json`: all the string literals in the code;
- `DummyDll/`: "fake" DLLs with the classes and fields, but no code (used later to compare layouts).

With this, the skeleton of each class comes out **exact**: same fields, in the same order, with the same types. This is essential because the game's scenes and prefabs store the values of these fields, and they only load if the C# class has the same shape.

### 4.2 The method bodies: Ghidra

- **Tool:** Ghidra 12.2 (NSA, open source), running without a window (headless mode) with JDK 25.
- **Our own scripts** (`scripts/ghidra/`):
  - `ApplyIl2CppTypes.java` imports the structs from `il2cpp.h` and applies the names and signatures from `script.json`. This way, the pseudocode says `__this->fields.playerName` instead of `*(param_1 + 0x48)`.
  - `DecompByName.java` and `DecompByAddr.java` decompile the methods of each class and write **one `.c` file per class** into `decompiled/`. Coroutines and lambdas get their own files (`Class._Method_c__Iterator0.c`, `Class.<>m__0`).

The result is a "C" that describes exactly what the ARM64 does, but full of noise from the IL2CPP runtime.

### 4.3 Cleaning the pseudocode

- `scripts/clean_decompiled.py` removes the IL2CPP noise:
  - lazy metadata initialization;
  - static constructor checks;
  - the implicit "throw NullReferenceException" calls.
- `scripts/resolve.py` reads the ELF of the `.so`, applies the ARM64 relocations and finds out what each `PTR_DAT_…`/`UNK_…` address holds:
  - a string literal;
  - a type or a method;
  - an internal Unity call (for example `UnityEngine.Transform::get_position`);
  - a floating-point number.

  The script annotates each line with what it found (`/* "text" */`, `/* float 0.5 */`…).

The output goes to `decompiled-clean/`: the same code, readable and with all constants resolved.

### 4.4 The translation

The translation from pseudo-C to C# was done class by class by Claude agents, working in batches, with fixed instructions (`scripts/TK2D_BRIEF.md` and `scripts/PORT_BRIEF.md`). Main rules:

1. **Fidelity:** translate what the binary does, including edge cases and numeric constants. Do not invent behavior: whatever can't be recovered stays empty, with `// not translated: <reason>`.
2. **Never change** a field, field type, order, signature, attribute, base class or class name, because the game data depends on them.
3. **Identical save:** PlayerPrefs keys, JSON field names and file names are the same as in the binary, byte for byte, so the PC can read a save from the phone.
4. **Exact strings:** every string literal is resolved, never typed from memory.
5. **Phone code** (ads, analytics, Google Play, purchases, web view): translated as is, with the game's own platform checks. Only what doesn't exist on Windows is left out, marked `// not translated: <api> is mobile-only`.

**Translation order:**
- First **2D Toolkit (tk2d)**, the library for sprites, 2D camera, animation and interface that the game uses almost everywhere.
- Then the game classes, **by scene**. `scripts/callgraph.py` computes, from the scripts each scene uses, all the classes reachable through calls in the pseudocode and which ones are still empty. This became the queue for each batch: city, shop, battle, tournaments, Titans Tower, Justice League…
- Automatic helpers:
  - `fill_trivial_getters.py` fills in properties that only return a field;
  - `fill_ctor_collections.py` creates the lists and dictionaries that the original constructor creates.

**Third-party libraries** compiled into the game:
- **TextMesh Pro** was translated like the rest of the code.
- **DOTween** and **Newtonsoft.Json** use the official DLLs published by their authors.

After the translation, each class was checked with `tools/layoutdiff` (Mono.Cecil), which compares the serialized fields of our DLLs with the game's DummyDll. The result: of the 599 classes with fields, only one differs, and in an equivalent way (an enum in place of an int of the same size).

### 4.5 What is ours and what is the game's

All the C# in `Scripts/Assembly-CSharp/` is **derived from the game's code** (a translation). We do not say otherwise, and it is not under our MIT license. What the port added is marked in the code:

- `// Port-only:` a change made for the PC (145 marks), each one recorded in `unity-project/PORT-CHANGES.md`;
- `// shortcut:` a known limit;
- `PORTDEBUG-TEMP` test-only code, enabled by environment variables (all removed in v1.2).

## 5. From phone to PC: what the port adds

New scripts in `Scripts/Port/`:

| Script | Purpose |
|---|---|
| `PortPointer` | Mouse becomes touch: click, drag, hold, and the mouse wheel becomes the zoom "pinch". |
| `PortKeyMove` | Walk around the city with WASD/arrows. |
| `PortDisplaySettings` | Windowed or full screen, resolution, landscape or portrait mode, in the menu and in the pause screen. |
| `PortWiden` | Screens designed for the phone adjusted to 16:9 (loading, pause, dialogs, figure reveal, VICTORY…). |
| `PortCulture` | The game reads numbers from its data according to the system language; on the phone it was always the neutral format. On a Portuguese Windows (decimal comma) the numbers came out wrong, so the port fixes the neutral format. |
| `PortFlags` | Command-line options for tests (`-skipintro`, `-portdebug`) and the debug console, hidden in the player build (`TeenyTitans_Data/debug.txt`). |
| `PortDebugDump` / `PortInputLog` | Only with `-portdebug`: camera and touch logs, screenshots requested by the test scripts, and touches/keys injected for the automated tests. |

Other changes:
- Saves in `Documents\Teeny Titans\saves`.
- Close button.
- Initial language chosen in the installer (`lang.txt`).
- Game icon in the .exe, taken from the APK itself.
- Fixes for bugs that only showed up on PC: drawing order between cameras, softlocks at the end of battle, map marker, Silkie icons, mission banner title in the shop…

## 6. Shaders and textures

- **Shaders:** the originals exist only compiled for the phone. The AssetRipper ones declare `unity_MatrixVP` by hand, and Unity 2017 never fills in that variable, so everything became a single point on the screen.
  - `scripts/write_shaders.py` rewrites each shader with a new body, rebuilt from its **name** and its **properties** (Toon, Unlit, particles…).
  - `scripts/write_tmp_shaders.py` does the same with the TextMesh Pro text shaders (SDF with outline and shadow).

  Name and properties are kept, so the game's materials stay linked to them. Known limit: rare TMP effects (bevel, glow) come out flat.
- **Textures:** `scripts/fix_texture_import.py` leaves all of them without recompression, because they have already been through a phone compression. The textures of the 3D city buildings get mipmaps and anisotropic filtering, so they don't shimmer from a distance.

## 7. Building the game

- **Unity 2017.4.36f1**, the same version as the original game, but with the **Mono** backend and a **Windows 64-bit** target. The original was IL2CPP for Android.
- `Assets/Editor/PortBuild.cs` is the batch-mode build (`PortBuild.Release` / `PortBuild.Dev`). `scripts/build.sh` calls Unity without a window.
- `scripts/check.sh` quickly compiles all the C# to check it before each build.

## 8. Tests

- `scripts/test-city.sh` opens a copy of the build with **isolated test saves** (`-savedir`); the player's save is never touched. Then it:
  - injects touches and keys inside the game itself (`PortInputLog`), without touching the computer's mouse;
  - takes screenshots from inside the game;
  - lists the exceptions in the log with file and line.
- `PORT_*` variables (test only) go straight to a battle, tournament or shop, or force a scenario (golden ability, mission, figure).
- At the end of each batch there was a play test. A tester finished the whole game on the 30/11 build and sent the list of bugs that closed v1. These bugs were checked again in the game with a copy of an advanced save.

## 9. Distributing without distributing the game: the layer and the Setup

### 9.1 The layer (`layer/`, the port layer)

`scripts/recipe_layer.py make` compares our project with "base" projects: what AssetRipper + Unity produce from each supported package. There are three bases:

1. Original APK 1.2.7 + OBB;
2. Teeny Titans Recomp APK from 12/11;
3. Teeny Titans Recomp APK from 24/11.

The result:

- `files/`: only **our** files, whole: the C# code, the rewritten shaders, the project settings, the build;
- `patches/`: for each scene, prefab or AnimatorController that the port changed, **only the changed lines**, with the SHA-256 of the file before and after and one variant per base;
- `guidmap.tsv`: the asset IDs of our project (AssetRipper draws new IDs at each extraction);
- `layer.json`: renames, exclusions, the list of patches and the files that come directly from the player's APK (intro videos and icon).

**Locks against game files:**
- `make` **fails** if any game file ends up whole in the layer.
- `scripts/github-package.sh` checks everything that goes to GitHub: it compares the hash of each file with the game's and rejects asset types (audio, image, model…).

**Proof:** `scripts/proof-3bases.sh` applies the layer, with the same C# code as the Setup, to a clean copy of each base and compares it with our project. On 04/12 the result was **zero differences** on all three.

### 9.2 The Setup (`setup/Setup.cs`)

A single `Setup.exe` of ~100 KB, in C# WinForms on .NET Framework 4.8, which already comes with Windows. It needs no Python and no admin rights, and has screens in Portuguese, English and Spanish. What it does:

1. **Identifies** the APK and the OBB by their content (hash of key files) and refuses versions or files it doesn't know.
2. **Unity 2017.4.36f1:**
   - finds Unity in the default folders;
   - or uses the one you point to, and only accepts it if it is exactly this version;
   - or downloads it from the official site and checks the SHA-256.

   It makes sure the free Unity license (Personal) is in place.
3. Extracts `assets/` and `lib/` from the APK (and from the OBB on top).
4. Runs **AssetRipper** without a window (downloaded from the official GitHub, checked by SHA-256).
5. Imports once in Unity and **applies the layer**. Each patch is applied only if the SHA-256 of the file matches.
6. Does the **build** and copies the game to the chosen folder.

The full log stays in `setup-log.txt`.

## 10. Short timeline

| Batch | Date | Result |
|---|---|---|
| 1–2 | 13–14/11 | Extraction (AssetRipper, Il2CppDumper, Ghidra), first skeletons, tk2d translated, Windows build opening |
| 3 | 15/11 | City appears; TextMesh Pro translated; texts in the 9 languages |
| 4 / 4b | 16/11 | City interaction; click, drag and WASD |
| 5 | 16/11 | City world, interface, mouse wheel, textures with mipmaps |
| 6–7 | 17–20/11 | Shops: open, buy, reveal the figure |
| 8 | 21–23/11 | Complete battles, tournaments, victory dances, saves in Documents |
| 9 | 24–29/11 | Justice League, Titans Tower, screen settings, 16:9 |
| 10 | 29/11–04/12 | Tester fixes, Setup, layer for 3 packages, GitHub package |

## 11. Tools used

| Tool | Version | Purpose | License |
|---|---|---|---|
| Unity | 2017.4.36f1 | Project and Windows build | Free Personal license (downloaded from the official site, never redistributed) |
| AssetRipper | 2.0.0 | Extract the data from the APK/OBB | GPL-3.0 (downloaded on the spot, not bundled) |
| Il2CppDumper | — | Metadata: classes, fields, signatures, addresses | MIT |
| Ghidra | 12.2 | Decompile ARM64 into pseudo-C | Apache-2.0 |
| Eclipse Temurin JDK | 25 | Run Ghidra | GPL-2.0 with classpath exception |
| Mono.Cecil | (from Unity) | Compare class layouts | MIT |
| Python 3 | — | Cleanup scripts, assisted translation, layer, tests | PSF |
| .NET Framework | 4.8 | Setup.exe | Windows component |
| Titan One | — | Logo font | SIL Open Font License |
| Claude (Anthropic) | — | Code translation, tools, tests and coordination | — |

## 12. After v1

- **Tutorials:** the tutorial scripts are translated but not tested yet, so they are turned off in v1.
- **Converter without Unity:** a study (`scripts/convert_proto.py`, `scripts/sfile.py`) showed that Unity's Windows player loads the Android data almost directly, by swapping the platform field of each serialized file. In the future, this may remove the need for Unity and the long install time.
