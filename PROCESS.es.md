[English](PROCESS.md) · [Português](PROCESS.pt.md) · [Español](PROCESS.es.md)

# Cómo se portó Teeny Titans a PC

Este documento cuenta, paso a paso, cómo se hizo TheTeenyRecomp: de dónde salió cada parte, qué herramientas se usaron y por qué, qué se tradujo a mano, qué se reconstruyó y qué hace el instalador en tu computadora. El trabajo lo hicieron entre el 13/11 y el 04/12/2026 Claude (Anthropic) y eliasds, en "tandas" (etapas), con una prueba en el juego al final de cada una.

---

## 1. El punto de partida: por qué no se puede "simplemente ejecutar" el APK

Teeny Titans 1.2.7 para Android se hizo con **Unity 2017.4.36f1** y se compiló con **IL2CPP**. Esto importa mucho:

- En un juego Unity común (backend **Mono**), el código del juego está dentro de DLL de .NET (`Assembly-CSharp.dll`). Esas DLL guardan el código en IL, que un descompilador convierte de nuevo en C# casi perfecto.
- Con **IL2CPP**, Unity convierte el C# a C++ y lo compila a código máquina ARM del celular. El APK trae solo `lib/arm64-v8a/libil2cpp.so` (25 MB de código ARM64) y un archivo `global-metadata.dat` con los nombres de clases, campos y métodos. **El código C# original ya no existe en ningún lugar del APK.**

Es decir: los gráficos, sonidos, escenas y animaciones están ahí, pero la lógica del juego (batalla, tienda, misiones, guardado, torneos…) existe solo como instrucciones ARM64. No hay forma de ejecutar eso en Windows. Para tener el juego en PC hubo que **reconstruir el código en C#** y armar de nuevo un proyecto Unity que genere una versión para Windows.

## 2. Las dos mitades del juego

| Parte | De dónde viene | Cómo se trató |
|---|---|---|
| **Datos** (texturas, modelos, sonidos, escenas, prefabs, animaciones, materiales, textos) | Del propio APK/OBB | Extraídos con **AssetRipper**, que devuelve un proyecto Unity |
| **Código** (las ~900 clases del juego) | Solo existe como ARM64 en `libil2cpp.so` | **Traducido a C#** a partir del código descompilado |

La regla del proyecto desde el principio: **no se distribuye ningún archivo del juego**. Los datos vienen siempre de la copia de quien instala. El repositorio solo tiene lo que escribimos nosotros y las diferencias (parches) sobre lo que extrae AssetRipper.

## 3. Extrayendo los datos: AssetRipper

- **Herramienta:** AssetRipper 2.0.0 (código abierto).
- **Entrada:** la carpeta `assets/` del APK. Contiene `assets/bin/Data/`, con las escenas `level0…level11`, los `sharedassetsN.assets`, los `.resource` (audio) y los `.resS` (texturas). Con el APK original, los datos grandes vienen del **OBB** (`main.1151.com.turner.ttgfigures.obb`), que es otro zip con la misma estructura.
- **Salida:** un proyecto Unity completo, con escenas, prefabs, texturas en PNG, sonidos en OGG, animaciones, AnimatorControllers y materiales.
- **Lo que sale roto y necesitó trabajo:**
  - **Scripts:** salen solo como "esqueletos": clases con los campos correctos y los métodos vacíos (`return null;`). Ver la sección 4.
  - **Shaders:** los originales están compilados para OpenGL ES y no se pueden recuperar. AssetRipper pone shaders "dummy" que no dibujan nada bien. Ver la sección 6.
  - **Configuración de texturas:** las texturas se decodificaron de los formatos del celular (ETC/RGBA4444), y la importación estándar las comprimiría de nuevo. Ver la sección 6.

Después de la extracción, el proyecto se abre **una vez** en Unity 2017.4.36f1 en modo batch. La importación de Unity reescribe muchos archivos, y nuestra capa (layer, es decir, el código fuente del port, carpeta `layer/`) se aplica sobre ese proyecto ya importado (sección 9).

## 4. Recuperando el código: de ARM64 a C#

Esta es la parte principal del port. Son 1379 archivos de pseudocódigo descompilado, traducidos a **894 archivos C#, unas 125 mil líneas**.

### 4.1 Nombres, tipos y firmas: Il2CppDumper

**Il2CppDumper** lee `libil2cpp.so` y `global-metadata.dat` y genera:

- `dump.cs`: todas las clases del juego, con namespaces, campos, tipos, atributos, firmas de métodos y la **dirección de cada método** dentro del `.so`;
- `il2cpp.h`: las estructuras C de cada clase (disposición de los campos en memoria);
- `script.json`: dirección → nombre de cada método, para el descompilador;
- `stringliteral.json`: todas las cadenas literales del código;
- `DummyDll/`: DLL "falsas" con las clases y campos, pero sin código (se usan después para comparar disposiciones).

Con esto, el esqueleto de cada clase sale **exacto**: los mismos campos, en el mismo orden, con los mismos tipos. Esto es esencial porque las escenas y prefabs del juego guardan los valores de esos campos y solo cargan si la clase C# tiene la misma forma.

### 4.2 El cuerpo de los métodos: Ghidra

- **Herramienta:** Ghidra 12.2 (NSA, código abierto), ejecutado sin ventana (modo headless) con JDK 25.
- **Scripts propios** (`scripts/ghidra/`):
  - `ApplyIl2CppTypes.java` importa las estructuras de `il2cpp.h` y aplica los nombres y firmas de `script.json`. Así, el pseudocódigo dice `__this->fields.playerName` en lugar de `*(param_1 + 0x48)`.
  - `DecompByName.java` y `DecompByAddr.java` descompilan los métodos de cada clase y escriben **un archivo `.c` por clase** en `decompiled/`. Las corrutinas y lambdas quedan en archivos propios (`Clase._Metodo_c__Iterator0.c`, `Clase.<>m__0`).

El resultado es un "C" que describe exactamente lo que hace el ARM64, pero lleno de ruido del runtime de IL2CPP.

### 4.3 Limpiando el pseudocódigo

- `scripts/clean_decompiled.py` quita el ruido de IL2CPP:
  - inicialización perezosa de metadatos;
  - verificaciones de constructor estático;
  - los "throw NullReferenceException" implícitos.
- `scripts/resolve.py` lee el ELF del `.so`, aplica las reubicaciones ARM64 y descubre qué guarda cada dirección `PTR_DAT_…`/`UNK_…`:
  - una cadena literal;
  - un tipo o un método;
  - una llamada interna de Unity (por ejemplo `UnityEngine.Transform::get_position`);
  - un número de punto flotante.

  El script anota cada línea con lo que encontró (`/* "texto" */`, `/* float 0.5 */`…).

La salida va a `decompiled-clean/`: el mismo código, legible y con todas las constantes resueltas.

### 4.4 La traducción

La traducción de pseudo-C a C# la hicieron agentes de Claude clase por clase, trabajando en lotes, con instrucciones fijas (`scripts/TK2D_BRIEF.md` y `scripts/PORT_BRIEF.md`). Reglas principales:

1. **Fidelidad:** traducir lo que hace el binario, incluidos los casos límite y las constantes numéricas. No inventar comportamiento: lo que no se puede recuperar queda vacío, con `// not translated: <motivo>`.
2. **Nunca cambiar** un campo, el tipo de un campo, el orden, la firma, el atributo, la clase base ni el nombre de la clase, porque los datos del juego dependen de eso.
3. **Guardado idéntico:** las claves de PlayerPrefs, los nombres de campos JSON y los nombres de archivo son iguales a los del binario, byte a byte, para que el PC pueda leer un guardado del celular.
4. **Cadenas exactas:** toda cadena literal se resuelve, nunca se escribe de memoria.
5. **Código de celular** (anuncios, analytics, Google Play, compras, web view): traducido tal cual, con las verificaciones de plataforma del propio juego. Solo queda fuera lo que no existe en Windows, marcado `// not translated: <api> is mobile-only`.

**Orden de la traducción:**
- Primero el **2D Toolkit (tk2d)**, la biblioteca de sprites, cámara 2D, animación e interfaz que el juego usa casi en todo.
- Después las clases del juego, **por escena**. `scripts/callgraph.py` calcula, a partir de los scripts que usa cada escena, todas las clases alcanzables por las llamadas en el pseudocódigo y cuáles siguen vacías. Eso se volvió la cola de cada tanda: ciudad, tienda, batalla, torneos, Torre de los Titanes, Liga de la Justicia…
- Ayudantes automáticos:
  - `fill_trivial_getters.py` rellena propiedades que solo devuelven un campo;
  - `fill_ctor_collections.py` crea las listas y diccionarios que crea el constructor original.

**Bibliotecas de terceros** compiladas dentro del juego:
- **TextMesh Pro** se tradujo como el resto del código.
- **DOTween** y **Newtonsoft.Json** usan las DLL oficiales publicadas por sus autores.

Después de la traducción, cada clase se verificó con `tools/layoutdiff` (Mono.Cecil), que compara los campos serializados de nuestras DLL con las DummyDll del juego. El resultado: de las 599 clases con campos, solo una difiere, y de forma equivalente (un enum en lugar de un int del mismo tamaño).

### 4.5 Qué es nuestro y qué es del juego

Todo el C# en `Scripts/Assembly-CSharp/` es **derivado del código del juego** (una traducción). No decimos lo contrario, y no está bajo nuestra licencia MIT. Lo que el port agregó está marcado en el código:

- `// Port-only:` cambio hecho para el PC (145 marcas), cada uno registrado en `unity-project/PORT-CHANGES.md`;
- `// shortcut:` límite conocido;
- `PORTDEBUG-TEMP` código solo de prueba, activado por variables de entorno (todo eliminado en la v1.2).

## 5. De celular a PC: lo que agrega el port

Scripts nuevos en `Scripts/Port/`:

| Script | Para qué |
|---|---|
| `PortPointer` | El mouse se vuelve toque: clic, arrastrar, mantener, y la rueda del mouse se vuelve el "pellizco" de zoom. |
| `PortKeyMove` | Caminar por la ciudad con WASD/flechas. |
| `PortDisplaySettings` | Ventana o pantalla completa, resolución, modo horizontal o vertical, en el menú y en la pausa. |
| `PortWiden` | Pantallas pensadas para celular ajustadas a 16:9 (carga, pausa, diálogos, revelación del muñeco, VICTORY…). |
| `PortCulture` | El juego lee números de sus datos según el idioma del sistema; en el celular siempre era el formato neutro. En un Windows en portugués (coma decimal) los números salían mal, así que el port fija el formato neutro. |
| `PortFlags` | Opciones de línea de comandos para pruebas (`-skipintro`, `-portdebug`) y la consola de depuración, oculta en la versión de jugador (`TeenyTitans_Data/debug.txt`). |
| `PortDebugDump` / `PortInputLog` | Solo con `-portdebug`: registros de cámara y de toque, capturas pedidas por los scripts de prueba y toques/teclas inyectados para las pruebas automáticas. |

Otros cambios:
- Guardados en `Documentos\Teeny Titans\saves`.
- Botón de cerrar.
- Idioma inicial elegido en el instalador (`lang.txt`).
- Ícono del juego en el .exe, tomado del propio APK.
- Correcciones de errores que solo aparecían en PC: orden de dibujo entre cámaras, softlocks al final de la batalla, marcador del mapa, íconos de Silkie, título de la franja de misión en la tienda…

## 6. Shaders y texturas

- **Shaders:** los originales solo existen compilados para el celular. Los de AssetRipper declaran `unity_MatrixVP` a mano y Unity 2017 nunca rellena esa variable, así que todo se volvía un punto en la pantalla.
  - `scripts/write_shaders.py` reescribe cada shader con un cuerpo nuevo, reconstruido a partir de su **nombre** y sus **propiedades** (Toon, Unlit, partículas…).
  - `scripts/write_tmp_shaders.py` hace lo mismo con los shaders de texto de TextMesh Pro (SDF con contorno y sombra).

  Se mantienen el nombre y las propiedades, para que los materiales del juego sigan enlazados a ellos. Límite conocido: los efectos raros de TMP (bevel, glow) salen planos.
- **Texturas:** `scripts/fix_texture_import.py` deja todas sin recompresión, porque ya pasaron por una compresión de celular. Las texturas de los edificios 3D de la ciudad reciben mipmaps y filtro anisotrópico, para que no parpadeen de lejos.

## 7. Armando el juego

- **Unity 2017.4.36f1**, la misma versión del juego original, pero con backend **Mono** y destino **Windows 64 bits**. El original era IL2CPP para Android.
- `Assets/Editor/PortBuild.cs` es el build en modo batch (`PortBuild.Release` / `PortBuild.Dev`). `scripts/build.sh` llama a Unity sin ventana.
- `scripts/check.sh` compila rápidamente todo el C# para verificarlo antes de cada build.

## 8. Pruebas

- `scripts/test-city.sh` abre una copia del build con **guardados de prueba aislados** (`-savedir`); el guardado del jugador nunca se toca. Después:
  - inyecta toques y teclas dentro del propio juego (`PortInputLog`), sin tocar el mouse de la computadora;
  - toma capturas desde dentro del juego;
  - lista las excepciones del log con archivo y línea.
- Las variables `PORT_*` (solo en pruebas) llevan directo a una batalla, torneo o tienda, o fuerzan un escenario (habilidad dorada, misión, muñeco).
- Al final de cada tanda hubo una prueba jugando. Un probador terminó el juego completo en el build del 30/11 y mandó la lista de errores que cerraron la v1. Esos errores se verificaron de nuevo en el juego con una copia de un guardado avanzado.

## 9. Distribuyendo sin distribuir el juego: la capa y el Setup

### 9.1 La capa (`layer/`, la capa del port)

`scripts/recipe_layer.py make` compara nuestro proyecto con proyectos "base": lo que AssetRipper + Unity producen a partir de cada paquete compatible. Son tres bases:

1. APK original 1.2.7 + OBB;
2. APK de Teeny Titans Recomp del 12/11;
3. APK de Teeny Titans Recomp del 24/11.

El resultado:

- `files/`: solo archivos **nuestros** y completos: el código C#, los shaders reescritos, la configuración del proyecto, el build;
- `patches/`: para cada escena, prefab o AnimatorController que el port cambió, **solo las líneas modificadas**, con el SHA-256 del archivo antes y después y una variante por base;
- `guidmap.tsv`: los ID de asset de nuestro proyecto (AssetRipper sortea ID nuevos en cada extracción);
- `layer.json`: renombrados, exclusiones, la lista de parches y los archivos que vienen directo del APK del jugador (videos de apertura e ícono).

**Candados contra archivos del juego:**
- `make` **falla** si algún archivo del juego termina completo en la capa.
- `scripts/github-package.sh` verifica todo lo que va a GitHub: compara el hash de cada archivo con los del juego y rechaza tipos de asset (audio, imagen, modelo…).

**Prueba:** `scripts/proof-3bases.sh` aplica la capa, con el mismo código C# del Setup, sobre una copia limpia de cada base y la compara con nuestro proyecto. El 04/12 el resultado fue **cero diferencias** en las tres.

### 9.2 El Setup (`setup/Setup.cs`)

Un único `Setup.exe` de ~100 KB, en C# WinForms sobre .NET Framework 4.8, que ya viene con Windows. No necesita Python ni administrador, y tiene pantallas en portugués, inglés y español. Lo que hace:

1. **Identifica** el APK y el OBB por su contenido (hash de archivos clave) y rechaza versiones o archivos que no conoce.
2. **Unity 2017.4.36f1:**
   - encuentra Unity en las carpetas estándar;
   - o usa la que indiques, y solo la acepta si es exactamente esa versión;
   - o la descarga del sitio oficial y verifica el SHA-256.

   Se asegura de que esté la licencia gratuita (Personal) de Unity.
3. Extrae `assets/` y `lib/` del APK (y del OBB encima).
4. Ejecuta **AssetRipper** sin ventana (descargado del GitHub oficial, verificado por SHA-256).
5. Importa una vez en Unity y **aplica la capa**. Cada parche solo se aplica si el SHA-256 del archivo coincide.
6. Hace el **build** y copia el juego a la carpeta elegida.

El registro completo queda en `setup-log.txt`.

## 10. Línea de tiempo resumida

| Tanda | Fecha | Resultado |
|---|---|---|
| 1–2 | 13–14/11 | Extracción (AssetRipper, Il2CppDumper, Ghidra), primeros esqueletos, tk2d traducido, build de Windows abriendo |
| 3 | 15/11 | Aparece la ciudad; TextMesh Pro traducido; textos en los 9 idiomas |
| 4 / 4b | 16/11 | Interacción de la ciudad; clic, arrastre y WASD |
| 5 | 16/11 | Mundo de la ciudad, interfaz, rueda del mouse, texturas con mipmaps |
| 6–7 | 17–20/11 | Tiendas: abrir, comprar, revelar el muñeco |
| 8 | 21–23/11 | Batallas completas, torneos, bailes de victoria, guardados en Documentos |
| 9 | 24–29/11 | Liga de la Justicia, Torre de los Titanes, configuración de pantalla, 16:9 |
| 10 | 29/11–04/12 | Correcciones del probador, Setup, capa para 3 paquetes, paquete de GitHub |

## 11. Herramientas usadas

| Herramienta | Versión | Para qué | Licencia |
|---|---|---|---|
| Unity | 2017.4.36f1 | Proyecto y build de Windows | Licencia Personal gratuita (descargada del sitio oficial, nunca redistribuida) |
| AssetRipper | 2.0.0 | Extraer los datos del APK/OBB | GPL-3.0 (descargado en el momento, no incluido) |
| Il2CppDumper | — | Metadatos: clases, campos, firmas, direcciones | MIT |
| Ghidra | 12.2 | Descompilar el ARM64 a pseudo-C | Apache-2.0 |
| Eclipse Temurin JDK | 25 | Ejecutar Ghidra | GPL-2.0 con excepción de classpath |
| Mono.Cecil | (de Unity) | Comparar disposiciones de clases | MIT |
| Python 3 | — | Scripts de limpieza, traducción asistida, capa, pruebas | PSF |
| .NET Framework | 4.8 | Setup.exe | Componente de Windows |
| Titan One | — | Fuente del logo | SIL Open Font License |
| Claude (Anthropic) | — | Traducción del código, herramientas, pruebas y coordinación | — |

## 12. Después de la v1

- **Tutoriales:** los scripts de los tutoriales están traducidos pero aún no se probaron, así que quedan desactivados en la v1.
- **Conversor sin Unity:** un estudio (`scripts/convert_proto.py`, `scripts/sfile.py`) mostró que el player de Windows de Unity carga los datos de Android casi directo, cambiando el campo de plataforma de cada archivo serializado. En el futuro, esto podría eliminar la necesidad de Unity y el tiempo largo de instalación.
