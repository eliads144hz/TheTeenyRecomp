// TheTeenyRecomp setup (PLANO 10.4d). One small exe, .NET Framework 4.8 (ships with Windows 10/11), no admin.
// Build: setup/build-setup.sh. Pages 0-6 as planned on 24/11; the build pipeline (page 5) is a skeleton until the
// recipe (camada/, 10.4a/10.4c) is proven.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;

// Who this exe is: an anonymous unsigned exe that downloads and runs installers is scored as malware by heuristic antivirus engines
[assembly: AssemblyTitle("TheTeenyRecomp Setup")]
[assembly: AssemblyDescription("Builds the PC version of Teeny Titans from your own copy of the Android game (APK/OBB).")]
[assembly: AssemblyCompany("TheTeenyRecomp (fan preservation project)")]
[assembly: AssemblyProduct("TheTeenyRecomp")]
[assembly: AssemblyCopyright("MIT licence - Claude & eliasds")]
[assembly: AssemblyVersion("1.5.5.0")]
[assembly: AssemblyFileVersion("1.5.5.0")]
[assembly: AssemblyInformationalVersion("1.5.5")]

static class Program
{
	static System.Threading.Mutex one; // held for the whole run
	[STAThread]
	static void Main(string[] args)
	{
		if (args.Length == 2 && args[0] == "--identify") // self-check without the UI: Setup.exe --identify <file>
		{
			Console.WriteLine(Identify.Describe(Identify.Run(args[1]), "en"));
			return;
		}
		if (args.Length == 4 && args[0] == "--apply") // self-check: Setup.exe --apply <imported project> <camada> <apk files>
		{
			Layer.Apply(args[1], args[2], args[3], Console.WriteLine);
			return;
		}
		if (args.Length > 0 && args[0] == "--prepare") { Environment.Exit(Prepare.Run(args)); return; } // RecompLauncher's prepare step (recomplauncher.json)
		Application.EnableVisualStyles();
		if (args.Length >= 3 && args[0] == "--shots") { SetupForm.Shots(args[1], args[2], args.Length > 3 ? args[3] : null); return; }
		// one setup at a time: every run shares the work folder (%LOCALAPPDATA%\TheTeenyRecomp Setup)
		bool alone; one = new System.Threading.Mutex(true, "TheTeenyRecompSetup", out alone);
		if (!alone) { MessageBox.Show("Another TheTeenyRecomp setup is already running. / Outra instalação do TheTeenyRecomp já está aberta."); return; }
		if (args.Length >= 4 && args[0] == "--fast-install") // Setup.exe --fast-install <apk> <obb or -> <dir> [lang|-] [dxt]: the shell.zip path, no window
		{
			TextWriter con = Console.Out; // Fast redirects Console to its log while the converter runs
			Pipeline.Fast(args[1], args[2] == "-" ? null : args[2], args[3], args.Length > 4 && args[4] != "-" ? args[4] : null, args.Length > 5 && args[5] == "dxt", con.WriteLine, v => { });
			return;
		}
#if RECIPE // the Unity recipe (downloads AssetRipper + Unity): only in SetupRecipe.exe; the release Setup.exe is the quick install
		if (args.Length >= 4 && args[0] == "--install") // Setup.exe --install <apk> <obb or -> <dir> [Unity.exe [lang]]
		{
			Pipeline.Run(args[1], args[2] == "-" ? null : args[2], args[3], args.Length > 4 ? args[4] : null, args.Length > 5 ? args[5] : null, Console.WriteLine, v => { });
			return;
		}
#endif
#if !RECIPE
		if (Pipeline.ShellPack() == null) { MessageBox.Show("shell.zip must be next to Setup.exe. / O shell.zip precisa estar ao lado do Setup.exe."); return; }
#endif
		Application.Run(new SetupForm());
	}
}

static class T
{
	public static string Lang = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "es" ? "es"
		: System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "pt" ? "pt" : "en";
	static readonly Dictionary<string, string[]> S = new Dictionary<string, string[]>
	{
		// key: pt, en, es
		{ "title", new[] { "Instalação do TheTeenyRecomp", "TheTeenyRecomp setup", "Instalación de TheTeenyRecomp" } },
		{ "step", new[] { "Passo {0} de {1}", "Step {0} of {1}", "Paso {0} de {1}" } },
		{ "next", new[] { "Avançar  ›", "Next  ›", "Siguiente  ›" } },
		{ "back", new[] { "‹  Voltar", "‹  Back", "‹  Atrás" } },
		{ "h0", new[] { "Bem-vindo!", "Welcome!", "¡Bienvenido!" } },
		{ "t0", new[] {
			"Este instalador monta a versão para computador do Teeny Titans (Os Mini Titãs) a partir da sua própria cópia do jogo de Android.\n\nEscolha o idioma deste instalador:",
			"This setup builds the computer version of Teen Titans GO! Teeny Titans from your own copy of the Android game.\n\nChoose the language of this setup:",
			"Este instalador arma la versión para computadora de Teen Titans GO! Teeny Titans a partir de tu propia copia del juego de Android.\n\nElige el idioma de este instalador:" } },
		{ "h1", new[] { "Arquivos do jogo", "Game files", "Archivos del juego" } },
		{ "t1", new[] {
			"Escolha o APK do jogo (versão 1.2.7). Se for o APK original da loja, escolha também o OBB, que fica no celular em Android/obb/com.turner.ttgfigures/. O APK do Teeny Titans Recomp já traz tudo e não precisa de OBB.",
			"Choose the game APK (version 1.2.7). If it is the original store APK, also choose the OBB, found on the phone in Android/obb/com.turner.ttgfigures/. The Teeny Titans Recomp APK already has everything and needs no OBB.",
			"Elige el APK del juego (versión 1.2.7). Si es el APK original de la tienda, elige también el OBB, que está en el teléfono en Android/obb/com.turner.ttgfigures/. El APK de Teeny Titans Recomp ya trae todo y no necesita OBB." } },
		{ "apk", new[] { "APK do jogo:", "Game APK:", "APK del juego:" } },
		{ "obb", new[] { "OBB (só para o APK original):", "OBB (only for the original APK):", "OBB (solo para el APK original):" } },
		{ "browse", new[] { "Procurar…", "Browse…", "Buscar…" } },
		{ "h2", new[] { "Sobre o projeto TheTeenyRecomp", "About the TheTeenyRecomp project", "Sobre el proyecto TheTeenyRecomp" } },
		// **...** = bold (page 2 is a RichTextBox)
		{ "t2", new[] {
			"**TheTeenyRecomp** é um projeto de fãs, gratuito e sem fins lucrativos, criado com o objetivo de preservar e tornar jogável no computador o game **Teeny Titans** (Mini Titãs), que foi removido das lojas de aplicativos para dispositivos móveis.\n\nO projeto utiliza um processo de **recompilação do jogo original**, permitindo que ele seja executado em computadores. Para isso, é necessário que o próprio usuário forneça uma cópia original do jogo, a partir da qual o instalador prepara e monta a versão para PC. **O projeto não inclui nem distribui os arquivos originais do jogo.**\n\nEste é um projeto independente, sem vínculo oficial ou apoio da Cartoon Network, Warner Bros. Discovery, DC ou Grumpyface Studios.\n\nTodos os direitos sobre o jogo original, incluindo seus personagens, nomes, marcas, imagens e demais elementos protegidos, pertencem aos respectivos detentores.\n\n**Importante:** este projeto tem finalidade de preservação e não substitui a propriedade dos arquivos originais. Não compartilhe o jogo recompilado, os arquivos extraídos ou qualquer outro conteúdo protegido por direitos autorais por meio deste projeto.",
			"**TheTeenyRecomp** is a free, non-profit fan project created to preserve the game **Teeny Titans** and make it playable on computers, after it was removed from the mobile app stores.\n\nThe project uses a process of **recompiling the original game**, which lets it run on computers. For that, users must provide their own original copy of the game, from which the setup prepares and builds the PC version. **The project does not include or distribute the original game files.**\n\nThis is an independent project, with no official affiliation or support from Cartoon Network, Warner Bros. Discovery, DC or Grumpyface Studios.\n\nAll rights to the original game, including its characters, names, trademarks, images and other protected elements, belong to their respective owners.\n\n**Important:** this project is meant for preservation and does not replace owning the original files. Do not share the recompiled game, the extracted files or any other copyrighted content through this project.",
			"**TheTeenyRecomp** es un proyecto de fans, gratuito y sin fines de lucro, creado con el objetivo de preservar y hacer jugable en la computadora el juego **Teeny Titans** (Mini Titanes), que fue retirado de las tiendas de aplicaciones para dispositivos móviles.\n\nEl proyecto utiliza un proceso de **recompilación del juego original**, que permite ejecutarlo en computadoras. Para ello, es necesario que el propio usuario proporcione una copia original del juego, a partir de la cual el instalador prepara y arma la versión para PC. **El proyecto no incluye ni distribuye los archivos originales del juego.**\n\nEste es un proyecto independiente, sin vínculo oficial ni apoyo de Cartoon Network, Warner Bros. Discovery, DC o Grumpyface Studios.\n\nTodos los derechos sobre el juego original, incluidos sus personajes, nombres, marcas, imágenes y demás elementos protegidos, pertenecen a sus respectivos titulares.\n\n**Importante:** este proyecto tiene fines de preservación y no sustituye la propiedad de los archivos originales. No compartas el juego recompilado, los archivos extraídos ni ningún otro contenido protegido por derechos de autor a través de este proyecto." } },
		{ "agree", new[] { "Li e entendi", "I have read and understood", "Lo leí y lo entiendo" } },
		{ "h3", new[] { "Idioma do jogo", "Game language", "Idioma del juego" } },
		{ "t3", new[] { "Em qual idioma o jogo deve abrir?", "Which language should the game open in?", "¿En qué idioma debe abrirse el juego?" } },
		{ "syslang", new[] { "Igual ao do Windows", "Same as Windows", "Igual que Windows" } },
		{ "h4", new[] { "Onde instalar", "Install location", "Dónde instalar" } },
		{ "t4", new[] {
			"Pasta do jogo:",
			"Game folder:",
			"Carpeta del juego:" } },
		{ "t4b", new[] {
			"• O jogo ocupa cerca de 2,3 GB. Deixe uns 12 GB livres para os arquivos temporários (e a Unity, se ainda não tiver).\n• A instalação leva em torno de 1 hora e precisa de internet para baixar o AssetRipper e a Unity 2017.4 dos sites oficiais, se não estiverem no computador.\n• A Unity precisa de uma licença Personal gratuita. Se este computador ainda não tiver, o instalador abre a janela de login da Unity logo no começo: entre com a sua conta Unity (gratuita), escolha Unity Personal, e o resto continua sozinho.",
			"• The game takes about 2.3 GB. Keep about 12 GB free for temporary files (and Unity, if you don't have it yet).\n• Installing takes about 1 hour and needs internet to download AssetRipper and Unity 2017.4 from their official sites, if they are not on the computer.\n• Unity needs a free Personal license. If this computer does not have one yet, the setup opens Unity's sign-in window right at the start: sign in with your (free) Unity account, choose Unity Personal, and the rest continues on its own.",
			"• El juego ocupa unos 2,3 GB. Deja unos 12 GB libres para los archivos temporales (y Unity, si aún no la tienes).\n• La instalación tarda alrededor de 1 hora y necesita internet para descargar AssetRipper y Unity 2017.4 de sus sitios oficiales, si no están en la computadora.\n• Unity necesita una licencia Personal gratuita. Si esta computadora aún no la tiene, el instalador abre la ventana de inicio de sesión de Unity al principio: entra con tu cuenta de Unity (gratuita), elige Unity Personal, y el resto sigue solo." } },
		{ "install", new[] { "Instalar", "Install", "Instalar" } },
		{ "h5", new[] { "Instalando…", "Installing…", "Instalando…" } },
		{ "t5", new[] { "Pode deixar o computador trabalhando. Não feche esta janela.", "You can leave the computer working. Do not close this window.", "Puedes dejar la computadora trabajando. No cierres esta ventana." } },
		{ "s0", new[] { "Preparando a Unity 2017.4 e a licença gratuita", "Preparing Unity 2017.4 and the free license", "Preparando Unity 2017.4 y la licencia gratuita" } },
		{ "lic", new[] { "A Unity abriu uma janela: entre com a sua conta Unity (gratuita) e escolha Unity Personal. Quando terminar, a instalação continua sozinha.", "Unity opened a window: sign in with your (free) Unity account and choose Unity Personal. When you finish, setup continues on its own.", "Unity abrió una ventana: entra con tu cuenta de Unity (gratuita) y elige Unity Personal. Cuando termines, la instalación sigue sola." } },
		{ "s1", new[] { "Abrindo os arquivos do jogo", "Opening the game files", "Abriendo los archivos del juego" } },
		{ "s2", new[] { "Extraindo o jogo com o AssetRipper", "Extracting the game with AssetRipper", "Extrayendo el juego con AssetRipper" } },
		{ "s3", new[] { "Preparando o projeto na Unity (a parte mais longa)", "Preparing the project in Unity (the longest part)", "Preparando el proyecto en Unity (la parte más larga)" } },
		{ "s4", new[] { "Aplicando as mudanças do port", "Applying the port changes", "Aplicando los cambios del port" } },
		{ "s5", new[] { "Montando o jogo e copiando para a pasta", "Building the game and copying it to the folder", "Armando el juego y copiándolo a la carpeta" } },
		{ "t4f", new[] {
			"• Instalação rápida: leva poucos minutos e não precisa de internet nem da Unity.\n• Deixe uns 4 GB livres durante a instalação.",
			"• Quick install: it takes a few minutes and needs neither internet nor Unity.\n• Keep about 4 GB free during the installation.",
			"• Instalación rápida: tarda pocos minutos y no necesita internet ni Unity.\n• Deja unos 4 GB libres durante la instalación." } },
		{ "dxt", new[] {
			"Texturas comprimidas (recomendado): o jogo fica com cerca de 1 GB e mais leve para PCs modestos. Desmarque para a qualidade máxima (cerca de 2,3 GB).",
			"Compressed textures (recommended): the game takes about 1 GB and runs lighter on modest PCs. Untick for maximum quality (about 2.3 GB).",
			"Texturas comprimidas (recomendado): el juego ocupa cerca de 1 GB y es más liviano en PC modestas. Desmarca para la máxima calidad (cerca de 2,3 GB)." } },
		{ "upd", new[] {
			"Atualização: o TheTeenyRecomp {0} desta pasta vai para a versão {1} (os arquivos antigos do jogo são trocados). O seu progresso fica salvo em Documentos e não é tocado.",
			"Update: the TheTeenyRecomp {0} in this folder goes to version {1} (the old game files are replaced). Your progress is saved in Documents and is not touched.",
			"Actualización: el TheTeenyRecomp {0} de esta carpeta pasa a la versión {1} (se reemplazan los archivos antiguos del juego). Tu progreso está guardado en Documentos y no se toca." } },
		{ "updbtn", new[] { "Atualizar o jogo…", "Update the game…", "Actualizar el juego…" } },
		{ "updpick", new[] {
			"Escolha a pasta do TheTeenyRecomp instalado (a que tem o TeenyTitans.exe).",
			"Choose the folder of the installed TheTeenyRecomp (the one with TeenyTitans.exe).",
			"Elige la carpeta del TheTeenyRecomp instalado (la que tiene TeenyTitans.exe)." } },
		{ "updnone", new[] {
			"Não há um TheTeenyRecomp instalado nesta pasta (falta o TeenyTitans.exe ou a pasta TeenyTitans_Data).",
			"There is no TheTeenyRecomp installed in this folder (TeenyTitans.exe or the TeenyTitans_Data folder is missing).",
			"No hay un TheTeenyRecomp instalado en esta carpeta (falta TeenyTitans.exe o la carpeta TeenyTitans_Data)." } },
		{ "updask", new[] {
			"Encontrado: TheTeenyRecomp {0}.\nNova versão: {1}.\n\nInstalar a atualização? O seu progresso (save) é mantido.",
			"Found: TheTeenyRecomp {0}.\nNew version: {1}.\n\nInstall the update? Your progress (save) is kept.",
			"Encontrado: TheTeenyRecomp {0}.\nNueva versión: {1}.\n\n¿Instalar la actualización? Tu progreso (partida guardada) se mantiene." } },
		{ "updsame", new[] {
			"Este TheTeenyRecomp já está na versão {1}.\n\nReinstalar mesmo assim? O seu progresso (save) é mantido.",
			"This TheTeenyRecomp is already at version {1}.\n\nReinstall anyway? Your progress (save) is kept.",
			"Este TheTeenyRecomp ya está en la versión {1}.\n\n¿Reinstalar de todos modos? Tu progreso (partida guardada) se mantiene." } },
		{ "update", new[] { "Atualizar", "Update", "Actualizar" } },
		{ "f0", new[] { "Abrindo os arquivos do jogo", "Opening the game files", "Abriendo los archivos del juego" } },
		{ "f1", new[] { "Convertendo o jogo para PC", "Converting the game for PC", "Convirtiendo el juego para PC" } },
		{ "f2", new[] { "Copiando o jogo para a pasta", "Copying the game to the folder", "Copiando el juego a la carpeta" } },
		{ "fail", new[] { "A instalação parou com um erro. O registro completo está em setup-log.txt, na pasta do jogo; mande esse arquivo junto se for pedir ajuda.", "Setup stopped with an error. The full log is in setup-log.txt in the game folder; send that file if you ask for help.", "La instalación se detuvo con un error. El registro completo está en setup-log.txt, en la carpeta del juego; envía ese archivo si pides ayuda." } },
		{ "h6", new[] { "Pronto!", "All done!", "¡Listo!" } },
		{ "done", new[] { "O Teeny Titans foi instalado. Divirta-se!", "Teeny Titans is installed. Have fun!", "Teeny Titans está instalado. ¡Diviértete!" } },
		{ "hasunity", new[] { "Já tenho a Unity 2017.4.36f1 instalada (escolha o Unity.exe):", "I already have Unity 2017.4.36f1 (choose its Unity.exe):", "Ya tengo Unity 2017.4.36f1 (elige su Unity.exe):" } },
		{ "unityok", new[] { "✔ Unity 2017.4.36f1 encontrada", "✔ Unity 2017.4.36f1 found", "✔ Unity 2017.4.36f1 encontrada" } },
		{ "unitybad", new[] { "✖ Este não é o Unity.exe da versão 2017.4.36f1", "✖ This is not the Unity.exe of version 2017.4.36f1", "✖ Este no es el Unity.exe de la versión 2017.4.36f1" } },
		{ "shortcut", new[] { "Criar atalho na área de trabalho", "Create a desktop shortcut", "Crear un acceso directo en el escritorio" } },
		{ "play", new[] { "Abrir o jogo", "Open the game", "Abrir el juego" } },
		{ "close", new[] { "Fechar", "Close", "Cerrar" } },
		{ "unknown", new[] { "arquivo não reconhecido", "file not recognized", "archivo no reconocido" } },
		{ "badver", new[] { "versão não suportada, use a 1.2.7", "unsupported version, use 1.2.7", "versión no soportada, usa la 1.2.7" } },
		{ "modded", new[] { "APK modificado desconhecido", "unknown modified APK", "APK modificado desconocido" } },
		{ "moddedok", new[] { "modificado (instalação rápida)", "modified (quick install)", "modificado (instalación rápida)" } },
		{ "moddedfast", new[] { "arquivo modificado: só funciona na instalação rápida (shell.zip ao lado do Setup.exe)", "modified file: works only with the quick install (shell.zip next to Setup.exe)", "archivo modificado: solo funciona con la instalación rápida (shell.zip junto a Setup.exe)" } },
		{ "gofigure", new[] { "este é o Teen Titans GO Figure! (2º jogo), ainda não suportado", "this is Teen Titans GO Figure! (the 2nd game), not supported yet", "este es Teen Titans GO Figure! (2º juego), aún no soportado" } },
		{ "needobb", new[] { "falta o OBB", "the OBB is missing", "falta el OBB" } },
	};

	public static string Get(string key)
	{
		return S[key][Lang == "en" ? 1 : Lang == "es" ? 2 : 0];
	}
}

class Package
{
	public string Path, Kind, Name, Error; // Kind: apk / obb; Name: package name in markers.json
	public bool HasScenes, Modded; // Modded: a Teeny Titans 1.2.7 package with changed data (quick install only)
}

static class Identify
{
	const string Data = "assets/bin/Data/";

	static Dictionary<string, object> markers;

	static Dictionary<string, object> Markers()
	{
		if (markers == null)
		{
			using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("markers.json"))
				markers = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(new StreamReader(s).ReadToEnd());
		}
		return markers;
	}

	static string Sha(ZipArchiveEntry e)
	{
		using (Stream s = e.Open())
		using (SHA256 h = SHA256.Create())
			return BitConverter.ToString(h.ComputeHash(s)).Replace("-", "").ToLowerInvariant();
	}

	// The archive.org download is a zip holding the .obb (com.turner.ttgfigures/main.1151...obb): use the inner file,
	// copied once to the temp folder. Any other file is returned as it is.
	public static string Unwrap(string path)
	{
		using (ZipArchive z = ZipFile.OpenRead(path))
		{
			if (z.GetEntry("AndroidManifest.xml") != null || z.GetEntry(Data + "level1") != null) return path;
			ZipArchiveEntry[] obbs = z.Entries.Where(e => e.FullName.EndsWith(".obb", StringComparison.OrdinalIgnoreCase)).ToArray();
			if (obbs.Length != 1) return path;
			string tmp = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "TheTeenyRecomp-" + obbs[0].Name);
			if (!File.Exists(tmp) || new FileInfo(tmp).Length != obbs[0].Length) obbs[0].ExtractToFile(tmp, true);
			return tmp;
		}
	}

	public static Package Run(string path)
	{
		Package p = new Package { Path = path };
		try
		{
			using (ZipArchive z = ZipFile.OpenRead(Unwrap(path)))
			{
				bool manifest = z.GetEntry("AndroidManifest.xml") != null;
				p.HasScenes = z.GetEntry(Data + "level1") != null;
				if (manifest) p.Kind = "apk";
				else if (p.HasScenes) p.Kind = "obb";
				else { p.Error = "unknown"; return p; }
				// a package matches when every marker it has equals the table (APK original has only globalgamemanagers, the OBB only the scenes)
				foreach (KeyValuePair<string, object> pkg in Markers())
				{
					Dictionary<string, object> m = (Dictionary<string, object>)pkg.Value;
					bool any = false, all = true;
					foreach (KeyValuePair<string, object> kv in m)
					{
						ZipArchiveEntry e = z.GetEntry(kv.Key);
						if ((e == null) != (kv.Value == null)) { all = false; break; }
						if (e == null) continue;
						any = true;
						if (Sha(e) != (string)kv.Value) { all = false; break; }
					}
					if (any && all) { p.Name = pkg.Key; return p; }
				}
				// not in the table: a modded copy of this game (same Unity version) works with the converter, not with the layer
				ZipArchiveEntry ggm = z.GetEntry(Data + "globalgamemanagers");
				string ver = UnityVersion(ggm ?? z.GetEntry(Data + "level1"));
				if (ver == "2017.4.36f1") { p.Modded = true; p.Name = "modded"; }
				else if (ver != null && ver.StartsWith("2018.")) p.Error = "gofigure";
				else p.Error = ggm == null && p.Kind == "apk" ? "unknown" : "modded";
			}
		}
		catch (Exception)
		{
			p.Error = "unknown";
		}
		return p;
	}

	// the Unity version a SerializedFile header carries, e.g. "2017.4.36f1"
	static string UnityVersion(ZipArchiveEntry e)
	{
		if (e == null) return null;
		byte[] b = new byte[256];
		using (Stream s = e.Open())
		{
			int n = 0, r;
			while (n < b.Length && (r = s.Read(b, n, b.Length - n)) > 0) n += r;
		}
		System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(System.Text.Encoding.ASCII.GetString(b), "20[0-9][0-9]\\.[0-9]+\\.[0-9]+[abfp][0-9]+");
		return m.Success ? m.Value : null;
	}

	public static string Describe(Package p, string lang)
	{
		T.Lang = lang;
		if (p.Modded) return "✔ " + T.Get("moddedok") + " (" + p.Kind + ")";
		return p.Error != null ? "✖ " + T.Get(p.Error) : "✔ " + p.Name + " (" + p.Kind + ")";
	}
}

class SetupForm : Form
{
	const int W = 704; // content width
	static readonly string[] LangCodes = { null, "EN", "PT", "ES", "FR", "IT", "JA", "KO", "RU", "TR" };
	static readonly string[] LangNames = { null, "English", "Português (Brasil)", "Español", "Français", "Italiano", "日本語", "한국어", "Русский", "Türkçe" };
	readonly Panel[] pages = new Panel[7];
	int page, gameLang = -1;
	bool failed;
	readonly Button next = new Button(), back = new Button();
	readonly TextBox apk = new TextBox(), obb = new TextBox(), dir = new TextBox(), log = new TextBox(), unityExe = new TextBox();
	readonly CheckBox hasUnity = new CheckBox();
	readonly Label unityState = new Label();
	readonly Label heading = new Label(), stepNo = new Label(), status = new Label(), stepNow = new Label(), failText = new Label();
	readonly Label updNote = new Label { ForeColor = Color.Navy };
	readonly Button updBtn = new Button();
	readonly CheckBox agree = new CheckBox(), shortcut = new CheckBox { Checked = true }, dxt = new CheckBox { Checked = true };
	readonly bool fast = Pipeline.ShellPack() != null; // shell.zip next to Setup.exe: the quick install (converter), else the Unity recipe
	readonly ProgressBar bar = new ProgressBar();
	readonly Font body = new Font("Segoe UI", 10.5f), bold = new Font("Segoe UI", 10.5f, FontStyle.Bold);
	Package apkPkg, obbPkg;
	public static bool Shooting;

	// self-check of the layout without showing a window: Setup.exe --shots <dir> <pt|en|es> [apk]
	public static void Shots(string outDir, string lang, string apkPath)
	{
		Shooting = true;
		T.Lang = lang;
		SetupForm f = new SetupForm();
		f.StartPosition = FormStartPosition.Manual; // shown far off-screen: child controls only draw once the form is shown
		f.Location = new Point(-5000, -5000);
		f.ShowInTaskbar = false;
		f.Show();
		if (apkPath != null) f.apk.Text = apkPath;
		string gameDir = Environment.GetEnvironmentVariable("SHOTS_DIR"); // self-check of the update note: an installed game folder
		if (gameDir != null) f.dir.Text = gameDir;
		f.agree.Checked = true;
		for (int i = 0; i < f.pages.Length; i++)
		{
			f.Go(i);
			if (i == 5) { f.stepNow.Text = "4/6  " + T.Get("s3"); f.bar.Value = 45; f.log.Text = "1/5 ...\r\n2/5 AssetRipper\r\n3/5 Unity 2017.4.36f1"; }
			Application.DoEvents();
			using (Bitmap b = new Bitmap(f.Width, f.Height))
			{
				f.DrawToBitmap(b, new Rectangle(0, 0, f.Width, f.Height));
				b.Save(Path.Combine(outDir, "setup-" + lang + "-" + i + ".png"));
			}
		}
	}

	public SetupForm()
	{
		Font = body;
		ClientSize = new Size(760, 568);
		FormBorderStyle = FormBorderStyle.FixedDialog;
		MaximizeBox = false;
		StartPosition = FormStartPosition.CenterScreen;
		BackColor = Color.FromArgb(246, 246, 248);
		Icon icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		Icon = icon;

		Panel header = new Panel { Bounds = new Rectangle(0, 0, 760, 80), BackColor = Color.White };
		header.Controls.Add(new PictureBox { Image = new Icon(icon, 48, 48).ToBitmap(), SizeMode = PictureBoxSizeMode.Zoom, Bounds = new Rectangle(22, 16, 48, 48) });
		heading.Font = new Font("Segoe UI", 17f, FontStyle.Bold);
		heading.ForeColor = Color.FromArgb(70, 30, 120);
		heading.Bounds = new Rectangle(84, 10, 760 - 128 - 22 - 84 - 8, 38); // stops before the 128 px logo on the right (it drew over it);
		stepNo.ForeColor = Color.DimGray;
		stepNo.Bounds = new Rectangle(86, 48, 400, 24);
		header.Controls.Add(heading);
		header.Controls.Add(stepNo);
		using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("logo.png")) // port-assets/theteenyrecomp-logo.png at 64 px
		{
			Image logo = Image.FromStream(s);
			header.Controls.Add(new PictureBox { Image = logo, SizeMode = PictureBoxSizeMode.Zoom, Bounds = new Rectangle(760 - logo.Width - 22, 8, logo.Width, 64) });
		}
		Controls.Add(header);
		Controls.Add(new Label { Bounds = new Rectangle(0, 80, 760, 1), BackColor = Color.Gainsboro });
		Controls.Add(new Label { Bounds = new Rectangle(0, 508, 760, 1), BackColor = Color.Gainsboro });
		for (int i = 0; i < pages.Length; i++)
		{
			pages[i] = new Panel { Bounds = new Rectangle(28, 98, W, 400), Visible = false };
			Controls.Add(pages[i]);
		}
		back.Bounds = new Rectangle(486, 520, 124, 36);
		next.Bounds = new Rectangle(618, 520, 124, 36);
		next.Font = bold;
		next.Click += (s, e) => { if (failed) Close(); else Go(page + 1); };
		back.Click += (s, e) => Go(page - 1);
		Controls.Add(next);
		Controls.Add(back);
		AcceptButton = next;
		dir.Text = InstalledDir() ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TheTeenyRecomp");
		dir.TextChanged += (s, e) => { UpdNote(); if (page == 4) Go(4); };
		updBtn.Bounds = new Rectangle(18, 520, 200, 36);
		updBtn.Click += (s, e) => UpdateFlow();
		Controls.Add(updBtn);
		apk.TextChanged += (s, e) => Recheck();
		obb.TextChanged += (s, e) => Recheck();
		agree.CheckedChanged += (s, e) => { if (page == 2) next.Enabled = agree.Checked; };
		Build();
		Go(0);
	}

	// pages are rebuilt on every setup-language change so all texts follow page 0's choice
	void Build()
	{
		foreach (Panel p in pages) p.Controls.Clear();
		Text = T.Get("title");
		back.Text = T.Get("back");
		updBtn.Text = T.Get("updbtn");
		LangNames[0] = T.Get("syslang");
		if (gameLang < 0) gameLang = T.Lang == "en" ? 1 : T.Lang == "es" ? 3 : 2;

		int y = Para(0, T.Get("t0"), 0);
		foreach (string[] l in new[] { new[] { "pt", "Português (Brasil)" }, new[] { "en", "English" }, new[] { "es", "Español" } })
		{
			string code = l[0];
			RadioButton r = new RadioButton { Text = l[1], Checked = T.Lang == code, Bounds = new Rectangle(12, y, 300, 30) };
			r.CheckedChanged += (s, e) => { if (r.Checked && T.Lang != code) { T.Lang = code; Build(); Go(0); } };
			pages[0].Controls.Add(r);
			y += 34;
		}

		y = Para(1, T.Get("t1"), 0) + 6;
		y = Para(1, T.Get("apk"), y, bold) - 4;
		y = Picker(1, apk, y, "APK (*.apk)|*.apk") + 10;
		y = Para(1, T.Get("obb"), y, bold) - 4;
		y = Picker(1, obb, y, "OBB (*.obb, *.zip)|*.obb;*.zip") + 14;
		status.Bounds = new Rectangle(0, y, W, 90);
		status.Font = bold;
		pages[1].Controls.Add(status);

		RichTextBox notice = new RichTextBox { ReadOnly = true, BorderStyle = BorderStyle.None, BackColor = BackColor, Font = body, Bounds = new Rectangle(0, 0, W, 350), ScrollBars = RichTextBoxScrollBars.Vertical, TabStop = false };
		string[] runs = T.Get("t2").Split(new[] { "**" }, StringSplitOptions.None);
		for (int i = 0; i < runs.Length; i++)
		{
			notice.SelectionFont = i % 2 == 1 ? bold : body;
			notice.AppendText(runs[i]);
		}
		pages[2].Controls.Add(notice);
		agree.Text = T.Get("agree");
		agree.Font = bold;
		agree.Bounds = new Rectangle(0, 362, W, 30);
		pages[2].Controls.Add(agree);

		y = Para(3, T.Get("t3"), 0);
		ComboBox langBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Bounds = new Rectangle(0, y, 280, 30) };
		langBox.Items.AddRange(LangNames);
		langBox.SelectedIndex = gameLang;
		langBox.SelectedIndexChanged += (s, e) => gameLang = langBox.SelectedIndex;
		pages[3].Controls.Add(langBox);

		y = Para(4, T.Get("t4"), 0, bold) - 4;
		y = Picker(4, dir, y, null) + 18;
		if (fast)
		{
			y = Para(4, T.Get("t4f"), y);
			dxt.Text = T.Get("dxt");
			pages[4].Controls.Add(dxt); // first, so it measures with the page font
			dxt.CheckAlign = ContentAlignment.TopLeft; dxt.TextAlign = ContentAlignment.TopLeft; // CheckBox only wraps when not AutoSize and tall enough
			dxt.Bounds = new Rectangle(0, y, W, TextRenderer.MeasureText(dxt.Text, dxt.Font, new Size(W - 24, 0), TextFormatFlags.WordBreak).Height + 8);
			pages[4].Controls.Add(updNote);
			updNote.Bounds = new Rectangle(0, dxt.Bottom + 14, W, 64);
			UpdNote();
		}
#if RECIPE // the Unity recipe (downloads AssetRipper + Unity): only in SetupRecipe.exe; the release Setup.exe is the quick install
		else BuildUnity(y);
#endif
		Build5to6();
	}

#if RECIPE // the Unity recipe (downloads AssetRipper + Unity): only in SetupRecipe.exe; the release Setup.exe is the quick install
	void BuildUnity(int y)
	{
		y = Para(4, T.Get("t4b"), y);
		// a Unity in a folder the setup does not search: the user points to it, and the install only starts if it is 2017.4.36f1
		string known = Pipeline.KnownUnity();
		hasUnity.Text = T.Get("hasunity");
		hasUnity.Bounds = new Rectangle(0, y, W, 28);
		hasUnity.Checked = known != null;
		unityExe.Text = known ?? "";
		pages[4].Controls.Add(hasUnity);
		y = Picker(4, unityExe, y + 30, "Unity.exe|Unity.exe");
		unityState.Bounds = new Rectangle(0, y, W, 24);
		pages[4].Controls.Add(unityState);
		hasUnity.CheckedChanged += (s, e) => UnityCheck();
		unityExe.TextChanged += (s, e) => UnityCheck();
		UnityCheck();
	}
#endif

	void Build5to6()
	{
		int y = Para(5, T.Get("t5"), 0) + 4;
		stepNow.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
		stepNow.Bounds = new Rectangle(0, y, W, 28);
		bar.Bounds = new Rectangle(0, y + 34, W, 26);
		log.Multiline = true;
		log.ScrollBars = ScrollBars.Vertical;
		log.ReadOnly = true;
		log.Font = new Font("Consolas", 9f);
		log.Bounds = new Rectangle(0, y + 72, W, 400 - y - 72 - 70);
		failText.ForeColor = Color.Firebrick;
		failText.Font = bold;
		failText.Bounds = new Rectangle(0, 400 - 62, W, 62);
		failText.Text = T.Get("fail");
		failText.Visible = failed;
		pages[5].Controls.AddRange(new Control[] { stepNow, bar, log, failText });

		y = Para(6, T.Get("done"), 0) + 10;
		shortcut.Text = T.Get("shortcut");
		shortcut.Bounds = new Rectangle(0, y, W, 30);
		Button play = new Button { Text = T.Get("play"), Font = bold, Bounds = new Rectangle(0, y + 46, 200, 40) };
		play.Click += (s, e) => { Finish(); Process.Start(Path.Combine(dir.Text, "TeenyTitans.exe")); Close(); };
		Button close = new Button { Text = T.Get("close"), Bounds = new Rectangle(212, y + 46, 140, 40) };
		close.Click += (s, e) => { Finish(); Close(); };
		pages[6].Controls.AddRange(new Control[] { shortcut, play, close });
		Recheck();
	}

	// a wrapped paragraph; returns the y below it
	int Para(int p, string text, int y, Font font = null)
	{
		font = font ?? body;
		Label l = new Label { Text = text, Font = font, Location = new Point(0, y) };
		int h = l.GetPreferredSize(new Size(W, 0)).Height; // the label's own wrapping (MeasureText came out short)
		l.Size = new Size(W, h);
		pages[p].Controls.Add(l);
		return y + h + 12;
	}

	int Picker(int p, TextBox box, int y, string filter)
	{
		box.Bounds = new Rectangle(0, y + 1, W - 132, 30);
		Button b = new Button { Text = T.Get("browse"), Bounds = new Rectangle(W - 124, y, 124, 32) };
		b.Click += (s, e) =>
		{
			if (filter == null)
			{
				using (FolderBrowserDialog d = new FolderBrowserDialog { SelectedPath = box.Text })
					if (d.ShowDialog() == DialogResult.OK) box.Text = d.SelectedPath;
			}
			else
			{
				using (OpenFileDialog d = new OpenFileDialog { Filter = filter })
					if (d.ShowDialog() == DialogResult.OK) box.Text = d.FileName;
			}
		};
		pages[p].Controls.Add(box);
		pages[p].Controls.Add(b);
		return y + 36;
	}

	// page 1: shows what each file is; Next stays off until the set is complete
	void Recheck()
	{
		apkPkg = File.Exists(apk.Text) ? Identify.Run(apk.Text) : null;
		obbPkg = File.Exists(obb.Text) ? Identify.Run(obb.Text) : null;
		List<string> lines = new List<string>();
		if (apkPkg != null) lines.Add("APK: " + Identify.Describe(apkPkg, T.Lang));
		if (obbPkg != null) lines.Add("OBB: " + Identify.Describe(obbPkg, T.Lang));
		if (apkPkg != null && apkPkg.Error == null && !apkPkg.HasScenes && (obbPkg == null || obbPkg.Error != null))
			lines.Add("✖ " + T.Get("needobb"));
		if (!fast && (apkPkg != null && apkPkg.Modded || obbPkg != null && obbPkg.Modded))
			lines.Add("✖ " + T.Get("moddedfast"));
		status.Text = string.Join("\n", lines);
		status.ForeColor = FilesOk() ? Color.ForestGreen : Color.Firebrick;
		if (page == 1) next.Enabled = FilesOk();
	}

#if RECIPE // the Unity recipe (downloads AssetRipper + Unity): only in SetupRecipe.exe; the release Setup.exe is the quick install
	bool UnityOk() { return !hasUnity.Checked || Pipeline.IsUnity2017(unityExe.Text); }

	void UnityCheck()
	{
		unityExe.Enabled = hasUnity.Checked;
		unityState.Visible = hasUnity.Checked;
		unityState.Text = T.Get(UnityOk() ? "unityok" : "unitybad");
		unityState.ForeColor = UnityOk() ? Color.ForestGreen : Color.Firebrick;
		if (page == 4) next.Enabled = UnityOk();
	}
#else
	bool UnityOk() { return true; } // release build: quick install only
#endif

	bool FilesOk()
	{
		if (apkPkg == null || apkPkg.Error != null || apkPkg.Kind != "apk") return false;
		if (!fast && (apkPkg.Modded || obbPkg != null && obbPkg.Modded)) return false; // the layer patches need the exact 1.2.7 files
		return apkPkg.HasScenes || (obbPkg != null && obbPkg.Error == null && obbPkg.Kind == "obb");
	}

	void Go(int to)
	{
		if (to < 0 || to >= pages.Length) return;
		if (to == 5 && !failed && !Shooting) Install();
		page = to;
		for (int i = 0; i < pages.Length; i++) pages[i].Visible = i == page;
		heading.Text = T.Get("h" + page);
		stepNo.Text = string.Format(T.Get("step"), page + 1, pages.Length);
		back.Visible = page > 0 && page < 5;
		updBtn.Visible = page == 0 && fast; // the update reuses the quick install (shell.zip)
		next.Visible = page < 5 || failed;
		next.Text = failed ? T.Get("close") : page == 4 ? T.Get(fast && Pipeline.IsInstalled(dir.Text) ? "update" : "install") : T.Get("next");
		next.Enabled = page == 1 ? FilesOk() : page == 4 ? UnityOk() : page != 2 || agree.Checked;
	}

	void Log(string line)
	{
		BeginInvoke((Action)(() =>
		{
			log.AppendText(line + Environment.NewLine);
			if (line.StartsWith("! ")) { failText.Text = line.Substring(2); failText.ForeColor = Color.Navy; failText.Visible = true; }
			if (line.Length > 3 && line[1] == '/' && line[2] == '6') { stepNow.Text = line.Substring(0, 3) + "  " + T.Get("s" + (line[0] - '1')); failText.Visible = false; }
		}));
		try { Directory.CreateDirectory(dir.Text); File.AppendAllText(Path.Combine(dir.Text, "setup-log.txt"), line + Environment.NewLine); } catch (Exception) { }
	}

	void Install()
	{
		Directory.CreateDirectory(dir.Text);
		string lang = LangCodes[gameLang];
		new Thread(() =>
		{
			Log("APK: " + apk.Text + " -> " + (apkPkg != null ? apkPkg.Name : "?"));
			Log("OBB: " + obb.Text + " -> " + (obbPkg != null ? obbPkg.Name : "-"));
			Log("lang: " + (lang ?? "system"));
			try
			{
				// the OBB only with the original APK: the recomp APK has everything, and a recomp + OBB mix matches no layer base
				string o = !apkPkg.HasScenes && obbPkg != null && obbPkg.Error == null ? obb.Text : null;
				Action<int> prog = v => BeginInvoke((Action)(() => bar.Value = v));
				if (fast) Pipeline.Fast(apk.Text, o, dir.Text, lang, dxt.Checked, Log, prog);
#if RECIPE // the Unity recipe (downloads AssetRipper + Unity): only in SetupRecipe.exe; the release Setup.exe is the quick install
				else Pipeline.Run(apk.Text, o, dir.Text, hasUnity.Checked ? unityExe.Text : null, lang, Log, prog);
#endif
				BeginInvoke((Action)(() => Go(6)));
			}
			catch (Exception e)
			{
				for (Exception x = e; x != null; x = x.InnerException) Log((x == e ? "ERRO / ERROR: " : "   ") + x.GetType().Name + ": " + x.Message); // WebException hides the cause
				BeginInvoke((Action)(() => { failed = true; failText.Text = T.Get("fail"); failText.ForeColor = Color.Firebrick; failText.Visible = true; Go(5); }));
			}
		}) { IsBackground = true }.Start();
	}

	void UpdNote()
	{
		string v = fast ? Pipeline.InstalledVersion(dir.Text) : null;
		updNote.Visible = v != null;
		if (v != null) updNote.Text = string.Format(T.Get("upd"), v, Pipeline.Version);
	}

	// "Update the game…" (page 0): pick the installed game, show its version, then reuse the APK/OBB and game language
	// of that install (from its setup-log.txt and lang.txt) and go straight to the install page; else ask for the files.
	void UpdateFlow()
	{
		string pick;
		using (FolderBrowserDialog d = new FolderBrowserDialog { Description = T.Get("updpick"), SelectedPath = InstalledDir() ?? dir.Text })
		{
			if (d.ShowDialog(this) != DialogResult.OK) return;
			pick = d.SelectedPath;
		}
		string v = Pipeline.InstalledVersion(pick);
		if (v == null) { MessageBox.Show(this, T.Get("updnone"), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
		if (MessageBox.Show(this, string.Format(T.Get(v == Pipeline.Version ? "updsame" : "updask"), v, Pipeline.Version), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
		dir.Text = pick;
		string logFile = Path.Combine(pick, "setup-log.txt");
		if (File.Exists(logFile))
			foreach (string line in File.ReadAllLines(logFile)) // the last install's lines win
			{
				int arrow = line.IndexOf(" -> ");
				if (arrow < 5) continue;
				string f = line.Substring(5, arrow - 5);
				if (line.StartsWith("APK: ") && File.Exists(f)) apk.Text = f;
				if (line.StartsWith("OBB: ") && File.Exists(f)) obb.Text = f;
			}
		string langFile = Path.Combine(pick, "TeenyTitans_Data", "lang.txt");
		gameLang = File.Exists(langFile) ? Math.Max(0, Array.IndexOf(LangCodes, File.ReadAllText(langFile).Trim())) : 0;
		agree.Checked = true; // accepted on the first install
		Go(FilesOk() ? 4 : 1);
	}

	// the folder the desktop shortcut of an earlier install points to, if the game is still there
	static string InstalledDir()
	{
		try
		{
			string lnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Teeny Titans.lnk");
			if (!File.Exists(lnk)) return null;
			Type t = Type.GetTypeFromProgID("WScript.Shell");
			object l = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, Activator.CreateInstance(t), new object[] { lnk });
			string d = Path.GetDirectoryName((string)l.GetType().InvokeMember("TargetPath", BindingFlags.GetProperty, null, l, null));
			return Pipeline.IsInstalled(d) ? d : null;
		}
		catch (Exception) { return null; }
	}

	// desktop shortcut through the Windows Script Host (no extra reference needed)
	void Finish()
	{
		if (!shortcut.Checked) return;
		try
		{
			Type t = Type.GetTypeFromProgID("WScript.Shell");
			object sh = Activator.CreateInstance(t);
			string lnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Teeny Titans.lnk");
			object l = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, sh, new object[] { lnk });
			Type lt = l.GetType();
			lt.InvokeMember("TargetPath", BindingFlags.SetProperty, null, l, new object[] { Path.Combine(dir.Text, "TeenyTitans.exe") });
			lt.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, l, new object[] { dir.Text });
			string ico = Path.Combine(dir.Text, "TeenyTitans_Data", "icon.ico"); // the game icon from the player's own APK (Pipeline.Fast)
			if (File.Exists(ico)) lt.InvokeMember("IconLocation", BindingFlags.SetProperty, null, l, new object[] { ico + ",0" });
			lt.InvokeMember("Save", BindingFlags.InvokeMethod, null, l, null);
		}
		catch (Exception e) { Log("shortcut: " + e.Message); }
	}
}

// The recipe (PLANO "Setup", 10.4): extract with AssetRipper, one Unity import, apply camada/, Unity build, copy.
// RecompLauncher prepare step: TheTeenyRecomp.exe --prepare --apk=<file> [--obb=<file>] --dir=<install> [--lang=<code>]
// Prints "progress <0-1> <text>" lines and "wrong-input <id> <reason>"; exit 0 = built (or already built), 2 = wrong file, 1 = failed.
static class Prepare
{
	static string Id(string f) { return f == null ? "-" : Path.GetFullPath(f) + "|" + new FileInfo(f).Length; }
	public static int Run(string[] args)
	{
		TextWriter con = Console.Out; // Fast redirects Console to its log while the converter runs
		Func<string, string> arg = k => { string a = args.FirstOrDefault(x => x.StartsWith("--" + k + "=")); return a == null || a.Length == k.Length + 3 ? null : a.Substring(k.Length + 3); };
		string apk = arg("apk"), obb = arg("obb"), dir = arg("dir"), lang = arg("lang");
		try
		{
			if (dir == null) { con.WriteLine("--dir=<game folder> is missing"); return 1; }
			Package a = apk != null && File.Exists(apk) ? Identify.Run(apk) : null;
			if (a == null || a.Error != null || a.Kind != "apk") { con.WriteLine("wrong-input apk " + (a == null ? "file not found" : Identify.Describe(a, "en"))); return 2; }
			Package o = obb != null && File.Exists(obb) ? Identify.Run(obb) : null;
			if (obb != null && (o == null || o.Error != null || o.Kind != "obb")) { con.WriteLine("wrong-input obb " + (o == null ? "file not found" : Identify.Describe(o, "en"))); return 2; }
			if (!a.HasScenes && o == null) { con.WriteLine("wrong-input obb this APK keeps the game in its OBB (main.*.com.turner.ttgfigures.obb): pick it too"); return 2; }
			string stamp = Path.Combine(dir, "TeenyTitans_Data", "theteenyrecomp-input.txt"), id = Id(apk) + "|" + Id(obb) + "|" + (lang ?? "-");
			if (Pipeline.InstalledVersion(dir) == Pipeline.Version && File.Exists(stamp) && File.ReadAllText(stamp) == id) { con.WriteLine("progress 1 Already built"); return 0; }
			string tmp = Path.Combine(dir, ".recomplauncher-tmp");
			if (Directory.Exists(tmp)) Directory.Delete(tmp, true);
			Directory.CreateDirectory(tmp);
			string step = "Preparing";
			Pipeline.Fast(apk, obb, dir, lang, false, l => { if (l.Length > 0 && char.IsDigit(l[0]) && l.Contains("/ ")) step = l.Substring(l.LastIndexOf("/ ") + 2); con.WriteLine(l); },
				v => con.WriteLine("progress " + (v / 100.0).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " " + step), tmp);
			File.WriteAllText(stamp, id);
			// the launcher starts the game with -savedir {data} ({install}/recompdata): the first build there copies the
			// Documents saves (read only), so a player who used the Setup.exe install keeps the progress; the originals stay
			string docs = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Teeny Titans", "saves"), saves = Path.Combine(dir, "recompdata", "saves");
			if (Directory.Exists(docs) && !Directory.Exists(saves))
			{
				Directory.CreateDirectory(saves);
				foreach (string f in Directory.GetFiles(docs)) File.Copy(f, Path.Combine(saves, Path.GetFileName(f)));
				con.WriteLine("copied your saves from " + docs);
			}
			Directory.Delete(tmp, true);
			con.WriteLine("progress 1 Ready");
			return 0;
		}
		catch (Exception e) { con.WriteLine("failed: " + e.Message); return 1; } // the launcher shows the last lines: the reason goes last
	}
}

static class Pipeline
{
#if RECIPE // the Unity recipe (downloads AssetRipper + Unity): only in SetupRecipe.exe; the release Setup.exe is the quick install
	const string RipperUrl = "https://github.com/AssetRipper/AssetRipper/releases/download/2.0.0/AssetRipper_win_x64.zip";
	const string RipperSha = "9a7ef0e7c5c3ea5b90b4e6d855e2d98d5f7ec8c3f9e26fccbc194c6a7b01baf7";
	const string UnityUrl = "https://download.unity3d.com/download_unity/c663def8414c/Windows64EditorInstaller/UnitySetup64-2017.4.36f1.exe";
	const string UnitySha = "f0837f7126fd779daffd74826a0063e7857ab37e64f8536e57cbc0cc88ba12aa";
#endif

	static string Exe { get { return AppDomain.CurrentDomain.BaseDirectory; } }

#if RECIPE // the Unity recipe (downloads AssetRipper + Unity): only in SetupRecipe.exe; the release Setup.exe is the quick install
	public static void Run(string apk, string obb, string dir, string unity, string lang, Action<string> log, Action<int> progress)
	{
		string work = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TheTeenyRecomp Setup");
		string files = Path.Combine(work, "apk"), proj = Path.Combine(work, "p", "ExportedProject"), build = Path.Combine(work, "build");
		if (!Directory.Exists(Path.Combine(Exe, "layer")) && !File.Exists(Path.Combine(Exe, "layer.zip"))) // checked first, not after an hour of work
			throw new Exception("layer.zip não está ao lado do Setup.exe / is not next to Setup.exe (" + Exe + ")");
		// an import left by a run that stopped before the layer is reused when it came from the same APK/OBB (saves ~1 h)
		string marker = Path.Combine(work, "p", "import-ok.txt"), id = Id(apk) + "|" + Id(obb);
		bool reuse = File.Exists(marker) && File.ReadAllText(marker) == id && Directory.Exists(files);
		foreach (string d in reuse ? new[] { build } : new[] { files, Path.Combine(work, "p"), build })
			if (Directory.Exists(d)) Directory.Delete(d, true);
		NeedSpace(work, dir, reuse ? 4 : 10, 2.5); // temp files (AssetRipper export + Unity import), then the game

		log("1/6 Unity 2017.4.36f1");
		unity = unity ?? FindUnity(work, log);
		if (!IsUnity2017(unity)) throw new Exception("Unity 2017.4.36f1 not found / não encontrada: " + unity); // a wrong version would build a broken game
		EnsureLicense(unity, log);
		progress(5);

		if (reuse) log("   importação anterior reaproveitada / reusing the previous import");
		else Import(apk, obb, unity, work, files, proj, log, progress);
		File.WriteAllText(marker, id);
		progress(60);

		log("5/6 camada do port / port layer");
		string layer = Path.Combine(Exe, "layer");
		if (!Directory.Exists(layer))
		{
			layer = Path.Combine(work, "layer");
			if (Directory.Exists(layer)) Directory.Delete(layer, true);
			ZipFile.ExtractToDirectory(Path.Combine(Exe, "layer.zip"), layer);
			if (!File.Exists(Path.Combine(layer, "layer.json"))) layer = Path.Combine(layer, "layer"); // the release zip holds the layer folder itself
		}
		if (!File.Exists(Path.Combine(layer, "layer.json"))) throw new Exception("camada incompleta / incomplete layer: " + layer);
		File.Delete(marker); // the layer changes the project from here on: never reuse it after this point
		Layer.Apply(proj, layer, files, log);
		progress(70);

		log("6/6 build + copiar / build + copy");
		RunUnity(unity, proj, "PortBuild.Release", Path.Combine(work, "unity-build.log"), log);
		if (!File.Exists(Path.Combine(build, "TeenyTitans.exe"))) throw new Exception("build failed, see " + Path.Combine(work, "unity-build.log"));
		Copy(build, dir);
		File.WriteAllText(Path.Combine(dir, "TeenyTitans_Data", "debug.txt"), "false\n"); // same as scripts/build.sh
		string langFile = Path.Combine(dir, "TeenyTitans_Data", "lang.txt"); // read by Language.Setup (port-only); none = Windows language
		if (lang != null) File.WriteAllText(langFile, lang); else if (File.Exists(langFile)) File.Delete(langFile);
		Directory.Delete(Path.Combine(work, "p"), true);
		Directory.Delete(files, true);
		progress(100);
		log("OK -> " + Path.Combine(dir, "TeenyTitans.exe"));
	}

	static string Id(string f) { return f == null ? "-" : Path.GetFullPath(f) + "|" + new FileInfo(f).Length; }
#endif

	public static string ShellPack() { string p = Path.Combine(Exe, "shell.zip"); return File.Exists(p) ? p : null; }

	// Quick install (v1.1): the player's own APK/OBB data converted for the Windows player by tools/converter (built into
	// this exe), plus the player from shell.zip (our build without any game data). No Unity, no AssetRipper, no internet.
	public const string Version = "1.5.6";

	// The version of the TheTeenyRecomp in a folder: from v1.1 on in TeenyTitans_Data/theteenyrecomp-version.txt; v1.0 wrote none.
	public static string InstalledVersion(string dir)
	{
		if (!IsInstalled(dir)) return null;
		try { return File.ReadAllText(Path.Combine(dir, "TeenyTitans_Data", "theteenyrecomp-version.txt")).Trim(); }
		catch (Exception) { return "1.0.0"; }
	}

	public static bool IsInstalled(string dir)
	{
		try { return File.Exists(Path.Combine(dir, "TeenyTitans.exe")) && Directory.Exists(Path.Combine(dir, "TeenyTitans_Data")); }
		catch (Exception) { return false; } // a half-typed path
	}

	// What an install puts in the game folder (setup-log.txt stays). Saves live in Documents\Teeny Titans, never here.
	static readonly string[] GameFiles = { "TeenyTitans.exe", "UnityPlayer.dll", "WinPixEventRuntime.dll", "TeenyTitans_Data" };

	// tmp: the work folder (RecompLauncher: {install}/.recomplauncher-tmp, nothing written outside the game folder); null = %LOCALAPPDATA%
	public static void Fast(string apk, string obb, string dir, string lang, bool dxt, Action<string> log, Action<int> progress, string tmp = null)
	{
		string shell = ShellPack(); if (shell == null) throw new Exception("shell.zip não está ao lado do Setup.exe / is not next to Setup.exe (" + Exe + ")");
		// Update: build the new game beside the old one and swap at the end, so a failed run leaves the old game playable.
		string final = dir;
		if (IsInstalled(final))
		{
			foreach (Process p in Process.GetProcessesByName("TeenyTitans"))
				try { if (Path.GetDirectoryName(p.MainModule.FileName).TrimEnd('\\').Equals(Path.GetFullPath(final).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)) throw new Exception("feche o jogo antes de atualizar / close the game before updating"); }
				catch (System.ComponentModel.Win32Exception) { }
			log("atualizando o jogo de / updating the game in " + final);
			dir = tmp != null ? Path.Combine(tmp, "update") : final.TrimEnd('\\') + ".update";
			if (Directory.Exists(dir)) Directory.Delete(dir, true);
		}
		string data = tmp != null ? Path.Combine(tmp, "data") : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TheTeenyRecomp Setup", "data");
		if (Directory.Exists(data)) Directory.Delete(data, true);
		NeedSpace(data, dir, 2.5, dxt ? 1.5 : 2.5); // the extracted APK/OBB data, then the converted game
		Directory.CreateDirectory(dir);

		log("1/3 extrair os dados do jogo / extract the game data");
		foreach (string z in obb == null ? new[] { apk } : new[] { apk, obb }) // OBB last, as in the Unity recipe
			using (ZipArchive a = ZipFile.OpenRead(Identify.Unwrap(z)))
				foreach (ZipArchiveEntry e in a.Entries)
				{
					if (!e.FullName.StartsWith("assets/bin/Data/") || e.FullName.EndsWith("/")) continue;
					string dst = Path.GetFullPath(Path.Combine(data, e.FullName.Substring(16)));
					if (!dst.StartsWith(Path.GetFullPath(data))) continue; // zip-slip guard
					Directory.CreateDirectory(Path.GetDirectoryName(dst)); e.ExtractToFile(dst, true);
				}
		progress(15);

		log("2/3 converter / convert" + (dxt ? " (DXT)" : ""));
		TextWriter old = Console.Out;
		Console.SetOut(new LineWriter(l =>
		{
			log("   " + l.Trim());
			string[] f = l.Trim().Split('/'); int a, b; // the converter's "1500/6201" progress lines
			if (f.Length == 2 && int.TryParse(f[0], out a) && int.TryParse(f[1], out b) && b > 0) progress(15 + 70 * a / b);
		}));
		try
		{
			List<string> args = new List<string> { data, shell, dir }; if (dxt) args.Add("--dxt");
			if (Converter.Run(args.ToArray()) != 0) throw new Exception("converter failed");
		}
		finally { Console.SetOut(old); }
		progress(85);

		log("3/3 copiar o jogo / copy the game");
		using (ZipArchive a = ZipFile.OpenRead(shell))
			foreach (ZipArchiveEntry e in a.Entries)
			{
				if (!e.FullName.StartsWith("player/") || e.FullName.EndsWith("/")) continue;
				string dst = Path.GetFullPath(Path.Combine(dir, e.FullName.Substring(7)));
				if (!dst.StartsWith(Path.GetFullPath(dir))) continue;
				Directory.CreateDirectory(Path.GetDirectoryName(dst)); e.ExtractToFile(dst, true);
			}
		// boot.config and Mono's config files: byte-identical in every copy of the game, so taken from the player's own (not in shell.zip)
		File.Copy(Path.Combine(data, "boot.config"), Path.Combine(dir, "TeenyTitans_Data", "boot.config"), true);
		string etc = Path.Combine(data, "Managed", "etc", "mono");
		foreach (string f in Directory.GetFiles(etc, "*", SearchOption.AllDirectories))
		{
			string dst = Path.Combine(dir, "TeenyTitans_Data", "Mono", "etc", "mono", f.Substring(etc.Length + 1));
			Directory.CreateDirectory(Path.GetDirectoryName(dst)); File.Copy(f, dst, true);
		}
		foreach (string z in obb == null ? new[] { apk } : new[] { apk, obb }) // the intro and logo videos (in the OBB when the APK has one): the game plays them from StreamingAssets/Videos
			using (ZipArchive va = ZipFile.OpenRead(Identify.Unwrap(z)))
				foreach (ZipArchiveEntry v in va.Entries)
					if (v.FullName.StartsWith("assets/Videos/") && v.FullName.EndsWith(".mp4"))
					{
						string dst = Path.Combine(dir, "TeenyTitans_Data", "StreamingAssets", "Videos", Path.GetFileName(v.FullName));
						Directory.CreateDirectory(Path.GetDirectoryName(dst)); v.ExtractToFile(dst, true);
					}
		using (ZipArchive a = ZipFile.OpenRead(apk)) // shortcut icon: the game's own icon from the player's APK, wrapped as a PNG-in-ICO
		{
			ZipArchiveEntry e = a.GetEntry("res/drawable-xxxhdpi-v4/app_icon.png");
			if (e != null)
				using (Stream s = e.Open())
				{
					MemoryStream png = new MemoryStream(); s.CopyTo(png); byte[] b = png.ToArray();
					int w = b[16] << 24 | b[17] << 16 | b[18] << 8 | b[19], h = b[20] << 24 | b[21] << 16 | b[22] << 8 | b[23]; // PNG IHDR, big-endian
					MemoryStream ico = new MemoryStream(); BinaryWriter bw = new BinaryWriter(ico);
					bw.Write((short)0); bw.Write((short)1); bw.Write((short)1);
					bw.Write((byte)(w >= 256 ? 0 : w)); bw.Write((byte)(h >= 256 ? 0 : h)); bw.Write((byte)0); bw.Write((byte)0);
					bw.Write((short)1); bw.Write((short)32); bw.Write(b.Length); bw.Write(22); bw.Write(b);
					File.WriteAllBytes(Path.Combine(dir, "TeenyTitans_Data", "icon.ico"), ico.ToArray());
				}
		}
		File.WriteAllText(Path.Combine(dir, "TeenyTitans_Data", "debug.txt"), "false\n"); // same as scripts/build.sh
		File.WriteAllText(Path.Combine(dir, "TeenyTitans_Data", "theteenyrecomp-version.txt"), Version);
		string langFile = Path.Combine(dir, "TeenyTitans_Data", "lang.txt"); // read by Language.Setup (port-only); none = Windows language
		if (lang != null) File.WriteAllText(langFile, lang); else if (File.Exists(langFile)) File.Delete(langFile);
		Directory.Delete(data, true);
		if (dir != final)
		{
			foreach (string n in GameFiles)
			{
				string prev = Path.Combine(final, n);
				if (Directory.Exists(prev)) Directory.Delete(prev, true); else if (File.Exists(prev)) File.Delete(prev);
				string fresh = Path.Combine(dir, n);
				if (Directory.Exists(fresh)) Directory.Move(fresh, prev); else if (File.Exists(fresh)) File.Move(fresh, prev);
			}
			Directory.Delete(dir, true);
			dir = final;
		}
		progress(100);
		log("OK -> " + Path.Combine(dir, "TeenyTitans.exe"));
	}

	class LineWriter : TextWriter // the converter's Console lines -> the setup log
	{
		readonly Action<string> f;
		public LineWriter(Action<string> f) { this.f = f; }
		public override System.Text.Encoding Encoding { get { return System.Text.Encoding.UTF8; } }
		public override void WriteLine(string s) { f(s); }
	}

#if RECIPE // the Unity recipe (downloads AssetRipper + Unity): only in SetupRecipe.exe; the release Setup.exe is the quick install
	static void Import(string apk, string obb, string unity, string work, string files, string proj, Action<string> log, Action<int> progress)
	{
		log("2/6 extrair o APK / extract the APK");
		Unzip(apk, files);
		if (obb != null) Unzip(obb, files); // OBB last: for the recomp + OBB pair the OBB scenes win (PLANO combination B)
		progress(10);

		log("3/6 AssetRipper");
		string ripper = Path.Combine(work, "AssetRipper");
		if (!File.Exists(Path.Combine(ripper, "AssetRipper.GUI.Free.exe")))
			ZipFile.ExtractToDirectory(Fetch("AssetRipper_win_x64.zip", RipperUrl, RipperSha, work, log), ripper);
		Rip(Path.Combine(ripper, "AssetRipper.GUI.Free.exe"), files, Path.GetDirectoryName(proj), Path.Combine(work, "assetripper.log"), log);
		DiskFullCheck(Path.Combine(work, "assetripper.log")); // AssetRipper skips files it cannot write and still ends "OK"
		progress(35);

		log("4/6 Unity 2017.4.36f1: importar / import");
		RunUnity(unity, proj, null, Path.Combine(work, "unity-import.log"), log);
		DiskFullCheck(Path.Combine(work, "unity-import.log")); // its exit code is 1 anyway (the raw scripts do not compile)
	}
#endif

	// A full disk during the export or the import leaves a project with missing files; it must never be marked reusable.
	static void DiskFullCheck(string logFile)
	{
		if (File.Exists(logFile) && System.Text.RegularExpressions.Regex.IsMatch(File.ReadAllText(logFile), "not enough space on the disk|disk full|ERROR_DISK_FULL", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
			throw new IOException("disco cheio durante a instalação: libere espaço e rode de novo / the disk got full during the install: free some space and run again (" + logFile + ")");
	}

	// Checked before any work: the temp folder (LocalAppData) and the game folder may be on different drives.
	static void NeedSpace(string work, string dir, double workGb, double gameGb)
	{
		string a = Path.GetPathRoot(Path.GetFullPath(work)), b = Path.GetPathRoot(Path.GetFullPath(dir));
		foreach (KeyValuePair<string, double> need in a.Equals(b, StringComparison.OrdinalIgnoreCase)
			? new Dictionary<string, double> { { a, workGb + gameGb } } : new Dictionary<string, double> { { a, workGb }, { b, gameGb } })
		{
			double free = new DriveInfo(need.Key).AvailableFreeSpace / 1e9;
			if (free < need.Value)
				throw new IOException(string.Format("espaço insuficiente em {0}: {1:0.0} GB livres, precisa de uns {2:0} GB / not enough disk space on {0}: {1:0.0} GB free, about {2:0} GB needed", need.Key, free, need.Value));
		}
	}

	static void Unzip(string zip, string to)
	{
		using (ZipArchive z = ZipFile.OpenRead(Identify.Unwrap(zip)))
			foreach (ZipArchiveEntry e in z.Entries)
			{
				if (!(e.FullName.StartsWith("assets/") || e.FullName.StartsWith("lib/") || e.FullName == "res/drawable-xxxhdpi-v4/app_icon.png") || e.FullName.EndsWith("/")) continue; // app_icon: the game icon, from the player's copy
				string dst = Path.GetFullPath(Path.Combine(to, e.FullName));
				if (!dst.StartsWith(Path.GetFullPath(to))) continue; // zip-slip guard
				Directory.CreateDirectory(Path.GetDirectoryName(dst));
				e.ExtractToFile(dst, true);
			}
	}

	public static string Sha(string file)
	{
		using (FileStream s = File.OpenRead(file))
		using (SHA256 h = SHA256.Create())
			return BitConverter.ToString(h.ComputeHash(s)).Replace("-", "").ToLowerInvariant();
	}

#if RECIPE // the Unity recipe (downloads AssetRipper + Unity): only in SetupRecipe.exe; the release Setup.exe is the quick install
	// a copy next to Setup.exe or in the work folder is used when its hash matches; otherwise download from the official site
	static string Fetch(string name, string url, string sha, string work, Action<string> log)
	{
		foreach (string f in new[] { Path.Combine(Exe, name), Path.Combine(work, name) })
			if (File.Exists(f) && Sha(f) == sha) return f;
		string dst = Path.Combine(work, name);
		Directory.CreateDirectory(work); // the Unity download runs before the pipeline creates the work folder
		log("download " + url);
		System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
		using (System.Net.WebClient w = new System.Net.WebClient()) w.DownloadFile(url, dst);
		if (Sha(dst) != sha) { File.Delete(dst); throw new Exception("hash differs: " + name); }
		return dst;
	}

	static void Rip(string exe, string input, string output, string logFile, Action<string> log)
	{
		int port;
		System.Net.Sockets.TcpListener l = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0);
		l.Start(); port = ((System.Net.IPEndPoint)l.LocalEndpoint).Port; l.Stop();
		Process p = Process.Start(new ProcessStartInfo(exe, "--headless --port " + port + " --log-path \"" + logFile + "\"") { UseShellExecute = false, CreateNoWindow = true });
		try
		{
			string url = "http://127.0.0.1:" + port + "/";
			for (int i = 0; ; i++)
			{
				try { using (System.Net.WebClient w = new System.Net.WebClient()) w.DownloadString(url); break; }
				catch (System.Net.WebException) { if (i > 120 || p.HasExited) throw new Exception("AssetRipper did not start, see " + logFile); Thread.Sleep(1000); }
			}
			Post(url + "LoadFolder", input);
			log("   export...");
			Post(url + "Export/UnityProject", output);
			if (!Directory.Exists(Path.Combine(output, "ExportedProject", "Assets"))) throw new Exception("AssetRipper export failed, see " + logFile);
		}
		finally { if (!p.HasExited) p.Kill(); }
	}

	static void Post(string url, string path)
	{
		System.Net.HttpWebRequest r = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(url);
		r.Method = "POST";
		r.Timeout = r.ReadWriteTimeout = 3 * 3600 * 1000;
		r.ContentType = "application/x-www-form-urlencoded";
		byte[] body = System.Text.Encoding.UTF8.GetBytes("Path=" + Uri.EscapeDataString(path));
		using (Stream s = r.GetRequestStream()) s.Write(body, 0, body.Length);
		r.GetResponse().Close();
	}

	// Hub and the old installer's default folders, then the setup's own copy (installed on first use)
	// Unity 2017.4 in batch mode needs an activated Personal license (%ProgramData%\Unity\Unity_lic.ulf). The 2017.4
	// editor started normally shows its own sign-in window (no Unity Hub needed): open it, wait for the license file,
	// then close it. shortcut: only checks that the file exists; RunUnity still reports a rejected license.
	static void EnsureLicense(string unity, Action<string> log)
	{
		string ulf = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Unity", "Unity_lic.ulf");
		if (File.Exists(ulf)) return;
		log("! " + T.Get("lic"));
		Process p = Process.Start(new ProcessStartInfo(unity) { UseShellExecute = false });
		for (int i = 0; !File.Exists(ulf); i++)
		{
			if (p.HasExited || i > 3600) throw new Exception("Unity license not activated (" + ulf + ")");
			Thread.Sleep(1000);
		}
		Thread.Sleep(5000); // let Unity finish writing the license before closing it
		if (!p.HasExited) p.Kill();
		log("   license OK");
	}

	public static bool IsUnity2017(string exe)
	{
		try { return File.Exists(exe) && FileVersionInfo.GetVersionInfo(exe).FileVersion.StartsWith("2017.4.36."); } catch (Exception) { return false; }
	}

	// the standard install folders (Hub, old installer, the setup's own copy); null if none has 2017.4.36f1
	public static string KnownUnity()
	{
		string pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
		string own = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TheTeenyRecomp Setup", "Unity");
		foreach (string d in new[] { Path.Combine(pf, @"Unity\Hub\Editor\2017.4.36f1"), Path.Combine(pf, "Unity 2017.4.36f1"), Path.Combine(pf, "Unity"), own })
			if (IsUnity2017(Path.Combine(d, "Editor", "Unity.exe"))) return Path.Combine(d, "Editor", "Unity.exe");
		return null;
	}

	static string FindUnity(string work, Action<string> log)
	{
		string own = Path.Combine(work, "Unity"), known = KnownUnity();
		if (known != null) return known;
		string setup = Fetch("UnitySetup64-2017.4.36f1.exe", UnityUrl, UnitySha, work, log);
		log("   instalando a Unity / installing Unity -> " + own);
		Process.Start(new ProcessStartInfo(setup, "/S /D=" + own) { UseShellExecute = true }).WaitForExit(); // the Unity installer asks for admin itself
		string found = Path.Combine(own, "Editor", "Unity.exe");
		if (!File.Exists(found)) throw new Exception("Unity install failed");
		return found;
	}

	static void RunUnity(string unity, string proj, string method, string logFile, Action<string> log)
	{
		string args = "-batchmode -quit -projectPath \"" + proj + "\" -logFile \"" + logFile + "\"" + (method != null ? " -executeMethod " + method : "");
		Process p = Process.Start(new ProcessStartInfo(unity, args) { UseShellExecute = false, CreateNoWindow = true });
		p.WaitForExit();
		string text = File.Exists(logFile) ? File.ReadAllText(logFile) : "";
		if (text.Contains("No valid Unity Editor license") || text.Contains("LICENSE SYSTEM") && text.Contains("not activated"))
			throw new Exception("Unity license: open Unity Hub once, sign in and add a Personal license, then run the setup again");
		log("   unity exit " + p.ExitCode + " (" + logFile + ")");
		if (method != null && p.ExitCode != 0) throw new Exception("Unity build failed, see " + logFile);
	}
#endif

	static void Copy(string from, string to)
	{
		foreach (string f in Directory.GetFiles(from, "*", SearchOption.AllDirectories))
		{
			string dst = Path.Combine(to, f.Substring(from.Length + 1));
			Directory.CreateDirectory(Path.GetDirectoryName(dst));
			File.Copy(f, dst, true);
		}
	}
}

// C# copy of scripts/recipe_layer.py apply (players have no Python). Same steps, same order, same checks.
static class Layer
{
	static readonly System.Text.Encoding Latin1 = System.Text.Encoding.GetEncoding(28591); // byte <-> char 1:1 for the regexes
	static readonly System.Text.RegularExpressions.Regex Guid = new System.Text.RegularExpressions.Regex("[0-9a-f]{32}");
	static readonly System.Text.RegularExpressions.Regex Time = new System.Text.RegularExpressions.Regex("^timeCreated: [0-9]+\r?\n", System.Text.RegularExpressions.RegexOptions.Multiline);
	static readonly System.Text.RegularExpressions.Regex MetaGuid = new System.Text.RegularExpressions.Regex("^guid: ([0-9a-f]{32})", System.Text.RegularExpressions.RegexOptions.Multiline);

	static Dictionary<string, string> Files(string root)
	{
		Dictionary<string, string> o = new Dictionary<string, string>();
		foreach (string top in new[] { "Assets", "ProjectSettings" })
		{
			if (!Directory.Exists(Path.Combine(root, top))) continue;
			foreach (string f in Directory.GetFiles(Path.Combine(root, top), "*", SearchOption.AllDirectories))
			{
				string p = f.Substring(root.Length + 1).Replace('\\', '/');
				if (p.EndsWith(".meta") && Directory.Exists(f.Substring(0, f.Length - 5))) continue;
				o[p] = f;
			}
		}
		return o;
	}

	static string GuidOf(string meta)
	{
		System.Text.RegularExpressions.Match m = MetaGuid.Match(Latin1.GetString(File.ReadAllBytes(meta)));
		return m.Success ? m.Groups[1].Value : null;
	}

	static string Renamed(string p, Dictionary<string, object> renames)
	{
		foreach (KeyValuePair<string, object> r in renames)
			if (p.Contains("/languages/") && p.Contains(r.Key)) return p.Replace(r.Key, (string)r.Value);
		return p;
	}

	static bool Text(byte[] d)
	{
		return Array.IndexOf(d, (byte)0, 0, Math.Min(d.Length, 8000)) < 0;
	}

	// Python bytes.splitlines(True): ends at \n, \r or \r\n, keeping them
	static List<byte[]> Lines(byte[] d)
	{
		List<byte[]> o = new List<byte[]>();
		int s = 0;
		for (int i = 0; i < d.Length; i++)
		{
			if (d[i] == '\r' && i + 1 < d.Length && d[i + 1] == '\n') i++;
			else if (d[i] != '\n' && d[i] != '\r') continue;
			o.Add(Slice(d, s, i + 1));
			s = i + 1;
		}
		if (s < d.Length) o.Add(Slice(d, s, d.Length));
		return o;
	}

	static byte[] Slice(byte[] d, int from, int to)
	{
		byte[] o = new byte[to - from];
		Array.Copy(d, from, o, 0, o.Length);
		return o;
	}

	// reverse of Python's decode("utf-8", "surrogateescape"): U+DC80..U+DCFF are raw bytes
	static byte[] Encode(string s)
	{
		List<byte> o = new List<byte>();
		int start = 0;
		for (int i = 0; i <= s.Length; i++)
		{
			bool raw = i < s.Length && s[i] >= 0xDC80 && s[i] <= 0xDCFF && (i == 0 || !char.IsHighSurrogate(s[i - 1]));
			if (i < s.Length && !raw) continue;
			o.AddRange(System.Text.Encoding.UTF8.GetBytes(s.Substring(start, i - start)));
			if (raw) o.Add((byte)(s[i] - 0xDC00));
			start = i + 1;
		}
		return o.ToArray();
	}

	static string ShaOf(byte[] d)
	{
		using (SHA256 h = SHA256.Create()) return BitConverter.ToString(h.ComputeHash(d)).Replace("-", "").ToLowerInvariant();
	}

	public static void Apply(string proj, string layerDir, string apkFiles, Action<string> log)
	{
		JavaScriptSerializer js = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
		Dictionary<string, object> L = js.Deserialize<Dictionary<string, object>>(File.ReadAllText(Path.Combine(layerDir, "layer.json")));
		Dictionary<string, object> renames = (Dictionary<string, object>)L["renames"];
		Dictionary<string, string> ours = new Dictionary<string, string>();
		foreach (string line in File.ReadAllLines(Path.Combine(layerDir, "guidmap.tsv")))
		{
			string[] kv = line.Split('\t');
			ours[kv[0]] = kv[1];
		}
		foreach (KeyValuePair<string, string> f in Files(proj)) // 1. renames
		{
			string q = Renamed(f.Key, renames);
			if (q != f.Key) File.Move(f.Value, Path.Combine(proj, q));
		}
		Dictionary<string, string> P = Files(proj);
		Dictionary<string, string> gmap = new Dictionary<string, string>();
		foreach (KeyValuePair<string, string> f in P) // 2. GUID map raw -> ours, by path
			if (f.Key.EndsWith(".meta") && ours.ContainsKey(f.Key.Substring(0, f.Key.Length - 5)))
			{
				string g = GuidOf(f.Value);
				if (g != null) gmap[g] = ours[f.Key.Substring(0, f.Key.Length - 5)];
			}
		foreach (string f in P.Values)
		{
			byte[] data = File.ReadAllBytes(f);
			if (!Text(data)) continue;
			string s = Latin1.GetString(data);
			if (!Guid.IsMatch(s) && !Time.IsMatch(s)) continue;
			string n = Guid.Replace(Time.Replace(s, ""), m => { string g; return gmap.TryGetValue(m.Value, out g) ? g : m.Value; });
			if (n != s) File.WriteAllBytes(f, Latin1.GetBytes(n));
		}
		foreach (object p in (System.Collections.ArrayList)L["delete"]) // 3. deletions
			if (File.Exists(Path.Combine(proj, (string)p))) File.Delete(Path.Combine(proj, (string)p));
		System.Collections.ArrayList patches = (System.Collections.ArrayList)L["patches"];
		foreach (object o in patches) // 4. line patches, checked on both sides
		{
			string p = (string)o, f = Path.Combine(proj, p);
			byte[] a = File.ReadAllBytes(f);
			// one variant per supported base (original APK+OBB, recomp 12/11, recomp 24/11), picked by the base's SHA-256
			string baseSha = ShaOf(a);
			Dictionary<string, object> d = ((System.Collections.ArrayList)js.Deserialize<Dictionary<string, object>>(
				File.ReadAllText(Path.Combine(layerDir, "patches", p + ".json")))["variants"]).Cast<Dictionary<string, object>>()
				.FirstOrDefault(v => (string)v["base"] == baseSha);
			if (d == null) throw new Exception("base differs: " + p);
			List<byte[]> lines = Lines(a);
			System.Collections.ArrayList ops = (System.Collections.ArrayList)d["ops"];
			for (int i = ops.Count - 1; i >= 0; i--)
			{
				System.Collections.ArrayList op = (System.Collections.ArrayList)ops[i];
				int i1 = (int)op[0], i2 = (int)op[1];
				lines.RemoveRange(i1, i2 - i1);
				lines.InsertRange(i1, ((System.Collections.ArrayList)op[2]).Cast<string>().Select(Encode));
			}
			byte[] b = lines.SelectMany(x => x).ToArray();
			if (ShaOf(b) != (string)d["target"]) throw new Exception("patch result differs: " + p);
			File.WriteAllBytes(f, b);
		}
		System.Collections.ArrayList own = (System.Collections.ArrayList)L["files"];
		foreach (object o in own) // 5. our own files
		{
			string dst = Path.Combine(proj, (string)o);
			Directory.CreateDirectory(Path.GetDirectoryName(dst));
			File.Copy(Path.Combine(layerDir, "files", (string)o), dst, true);
		}
		foreach (KeyValuePair<string, object> c in (Dictionary<string, object>)L["apk_copies"]) // 6. files AssetRipper does not export
			File.Copy(Path.Combine(apkFiles, c.Key), Path.Combine(proj, (string)c.Value), true);
		log("   " + patches.Count + " patches, " + own.Count + " files");
	}
}
