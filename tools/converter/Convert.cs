// Converter (PLANO Leva 12, lote C1): Windows player shell + the APK's own data, no Unity editor.
// C# port of scripts/sfile.py + scripts/convert_proto.py, for .NET 4.8 like Setup.exe; must give the same bytes.
// usage: TheTeenyRecompConverter.exe <apk Data dir> <windows build dir> <out dir>
// Writes only the game data folder (<out>/TeenyTitans_Data minus Managed/Mono); the player shell (exe, dlls) is copied
// by scripts/converter-shell.sh: an unsigned tool spreading executables is what heuristic antivirus engines flag.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Reflection;
using System.Text.RegularExpressions;
using System.IO.Compression;

#if !SETUP // inside Setup.exe (setup/build-setup.sh) the Setup's own attributes apply
[assembly: AssemblyTitle("TheTeenyRecomp Converter")]
[assembly: AssemblyDescription("Converts the Android data of your own Teeny Titans copy for the Windows player.")]
[assembly: AssemblyCompany("TheTeenyRecomp (fan preservation project)")]
[assembly: AssemblyProduct("TheTeenyRecomp")]
[assembly: AssemblyCopyright("MIT licence - Claude & eliasds")]
[assembly: AssemblyVersion("0.1.0.0")]
[assembly: AssemblyFileVersion("0.1.0.0")]
#endif

// Unity SerializedFile format 17 (Unity 2017.x player data, no typetree): structure only, object bodies stay raw
class SFile
{
	public string Unity, UserInfo;
	public int Platform, DataOffset;
	public byte Big, Typetree;
	public List<Tuple<int, byte, short, byte[], byte[]>> Types = new List<Tuple<int, byte, short, byte[], byte[]>>();
	public List<Obj> Objects = new List<Obj>();
	public List<Tuple<int, long>> ScriptTypes = new List<Tuple<int, long>>();
	public List<Ext> Externals = new List<Ext>();

	public class Obj { public long Pid; public int Type, Start, Size; public byte[] Body; } // Start: keeps Unity's body order
	public class Ext { public string Tmp, Path; public byte[] Guid; public int Type; }

	public static uint BE(byte[] b, int o) { return (uint)(b[o] << 24 | b[o + 1] << 16 | b[o + 2] << 8 | b[o + 3]); }

	public SFile(byte[] d, bool bodies = true) // bodies: false = metadata only (d may stop at DataOffset)
	{
		if (BE(d, 8) != 17) throw new Exception("only format 17 (Unity 2017)");
		DataOffset = (int)BE(d, 12); Big = d[16];
		if (Big != 0) throw new Exception("big-endian metadata not handled");
		R r = new R(d, 20);
		Unity = r.CStr(); Platform = r.I32(); Typetree = r.U8();
		if (Typetree != 0) throw new Exception("typetree files not handled");
		for (int i = 0, n = r.I32(); i < n; i++)
		{
			int cid = r.I32(); byte stripped = r.U8(); short sidx = r.I16();
			byte[] script = cid == 114 ? r.Raw(16) : new byte[0];
			Types.Add(Tuple.Create(cid, stripped, sidx, script, r.Raw(16)));
		}
		for (int i = 0, n = r.I32(); i < n; i++)
		{
			r.Align(4);
			long pid = r.I64(); int start = r.I32(), size = r.I32(), tidx = r.I32();
			byte[] body = null; if (bodies) { body = new byte[size]; Buffer.BlockCopy(d, DataOffset + start, body, 0, size); }
			Objects.Add(new Obj { Pid = pid, Type = tidx, Start = start, Size = size, Body = body });
		}
		for (int i = 0, n = r.I32(); i < n; i++) { int fi = r.I32(); r.Align(4); ScriptTypes.Add(Tuple.Create(fi, r.I64())); }
		for (int i = 0, n = r.I32(); i < n; i++)
			Externals.Add(new Ext { Tmp = r.CStr(), Guid = r.Raw(16), Type = r.I32(), Path = r.CStr() });
		UserInfo = r.CStr();
	}

	public int ClassId(Obj o) { return Types[o.Type].Item1; }

	// metadata of a file on disk without reading its object data (our build is 2.3 GB, mostly textures)
	public static SFile Head(FileStream fs)
	{
		byte[] h = new byte[20]; fs.Position = 0; if (fs.Read(h, 0, 20) != 20 || BE(h, 8) != 17) return null;
		byte[] d = new byte[BE(h, 12)]; fs.Position = 0; fs.Read(d, 0, d.Length);
		return new SFile(d, false);
	}
	public byte[] ReadBody(FileStream fs, Obj o) { byte[] b = new byte[o.Size]; fs.Position = DataOffset + o.Start; fs.Read(b, 0, b.Length); return b; }

	// serializes back to a stream; objects keep their order, each body starts 8-aligned like Unity's own writer
	public void Build(Stream outs)
	{
		MemoryStream m = new MemoryStream();
		Action<byte[]> put = x => m.Write(x, 0, x.Length);
		Action<int> align = n => { while ((20 + m.Length) % n != 0) m.WriteByte(0); };
		put(Encoding.UTF8.GetBytes(Unity)); m.WriteByte(0);
		put(BitConverter.GetBytes(Platform)); m.WriteByte(Typetree);
		put(BitConverter.GetBytes(Types.Count));
		foreach (var t in Types) { put(BitConverter.GetBytes(t.Item1)); m.WriteByte(t.Item2); put(BitConverter.GetBytes(t.Item3)); put(t.Item4); put(t.Item5); }
		put(BitConverter.GetBytes(Objects.Count));
		int[] byStart = Enumerable.Range(0, Objects.Count).OrderBy(i => Objects[i].Start).ToArray();
		int[] starts = new int[Objects.Count]; long len = 0;
		foreach (int i in byStart) { len = (len + 7) / 8 * 8; starts[i] = (int)len; len += Objects[i].Body.Length; }
		for (int i = 0; i < Objects.Count; i++)
		{
			align(4); put(BitConverter.GetBytes(Objects[i].Pid)); put(BitConverter.GetBytes(starts[i])); put(BitConverter.GetBytes(Objects[i].Body.Length)); put(BitConverter.GetBytes(Objects[i].Type));
		}
		put(BitConverter.GetBytes(ScriptTypes.Count));
		foreach (var s in ScriptTypes) { put(BitConverter.GetBytes(s.Item1)); align(4); put(BitConverter.GetBytes(s.Item2)); }
		put(BitConverter.GetBytes(Externals.Count));
		foreach (Ext e in Externals) { put(Encoding.UTF8.GetBytes(e.Tmp)); m.WriteByte(0); put(e.Guid); put(BitConverter.GetBytes(e.Type)); put(Encoding.UTF8.GetBytes(e.Path)); m.WriteByte(0); }
		put(Encoding.UTF8.GetBytes(UserInfo)); m.WriteByte(0);
		int meta = (int)m.Length, off = 20 + meta;
		off = (off + 15) / 16 * 16; // Unity starts the object data 16-aligned...
		if (DataOffset >= 4096) off = Math.Max(off, 4096); // ...and pads small files to 4096
		byte[] h = new byte[off];
		Action<int, uint> be = (o, v) => { h[o] = (byte)(v >> 24); h[o + 1] = (byte)(v >> 16); h[o + 2] = (byte)(v >> 8); h[o + 3] = (byte)v; };
		be(0, (uint)meta); be(4, (uint)(off + len)); be(8, 17); be(12, (uint)off); h[16] = Big;
		Buffer.BlockCopy(m.ToArray(), 0, h, 20, meta); outs.Write(h, 0, off);
		long at = 0; byte[] zero = new byte[8];
		foreach (int i in byStart) { int pad = (int)((at + 7) / 8 * 8 - at); outs.Write(zero, 0, pad); at += pad; outs.Write(Objects[i].Body, 0, Objects[i].Body.Length); at += Objects[i].Body.Length; }
	}

	// MonoBehaviour engine prefix in a player build: m_GameObject, m_Enabled, m_Script, m_Name -> script pptr and offset of the script fields
	public static int MonoPrefix(byte[] b, out int fid, out long pid)
	{
		R r = new R(b, 0);
		r.I32(); r.I64(); r.U8(); r.Align(4);
		fid = r.I32(); pid = r.I64();
		r.Str();
		return r.O;
	}

	// MonoScript in a player build -> namespace, class name, assembly
	public static string[] MonoScript(byte[] b)
	{
		R r = new R(b, 0);
		r.Str(); r.I32(); r.Raw(16);
		string cls = r.Str(), ns = r.Str(), asm = r.Str();
		return new[] { ns, cls, asm };
	}
}

static class W
{
	public static byte[] Str(string s) // Unity string: int32 length, UTF-8 bytes, align 4
	{
		byte[] b = Encoding.UTF8.GetBytes(s), o = new byte[4 + (b.Length + 3) / 4 * 4];
		Buffer.BlockCopy(BitConverter.GetBytes(b.Length), 0, o, 0, 4); Buffer.BlockCopy(b, 0, o, 4, b.Length); return o;
	}
}

// What the converter takes from our port's Windows build: the player's own globalgamemanagers objects, the PC shaders,
// the port's lines for the menu texts and Unity's default resources. Read from a build folder, or from the release's
// shell pack (scripts/shell-pack: no game data in it; the menu texts stay the player's own, only our PORT_ lines are added).
class Shell
{
	public byte[] RuntimeInit, PlayerSettings, DefaultResources;
	public Dictionary<string, byte[]> Shaders = new Dictionary<string, byte[]>();
	public Dictionary<string, string[]> PortLines = new Dictionary<string, string[]>(); // "EN_MENUS,GUI" -> our <entry name="PORT_..."> lines

	public static Shell FromBuild(string win)
	{
		string wd = Path.Combine(win, "TeenyTitans_Data"); var sh = new Shell();
		SFile ours = new SFile(File.ReadAllBytes(Path.Combine(wd, "globalgamemanagers")));
		sh.RuntimeInit = ours.Objects.First(o => ours.ClassId(o) == 300).Body; sh.PlayerSettings = ours.Objects.First(o => ours.ClassId(o) == 129).Body;
		sh.DefaultResources = File.ReadAllBytes(Path.Combine(wd, "Resources", "unity default resources"));
		var names = Directory.GetFiles(wd).Select(Path.GetFileName).OrderBy(x => x, StringComparer.Ordinal).ToList();
		names.Add("Resources/unity_builtin_extra"); names.Add("Resources/unity default resources");
		foreach (string n in names) // through the file headers: our build is 2.3 GB, mostly textures
		{
			string p = Path.Combine(wd, n);
			if (n.EndsWith(".resS") || n.EndsWith(".resource") || !File.Exists(p) || new FileInfo(p).Length < 12) continue;
			using (var fs = File.OpenRead(p))
			{
				SFile f = SFile.Head(fs); if (f == null) continue;
				foreach (SFile.Obj o in f.Objects)
					if (f.ClassId(o) == 48) { byte[] ob = f.ReadBody(fs, o); string k = Converter.NameOf(ob); if (k != null && !sh.Shaders.ContainsKey(k)) sh.Shaders[k] = ob; }
					else if (f.ClassId(o) == 49)
					{
						byte[] ob = f.ReadBody(fs, o); R r = new R(ob, 0); string k = r.Str(); if (!k.EndsWith("_MENUS,GUI")) continue;
						sh.PortLines[k] = r.Str().Split('\n').Where(l => l.Contains("name=\"PORT_")).ToArray();
					}
			}
		}
		return sh;
	}

	public static Shell FromPack(string zip)
	{
		var sh = new Shell();
		using (var z = ZipFile.OpenRead(zip))
		{
			Func<string, byte[]> get = n => { var e = z.GetEntry(n); if (e == null) throw new Exception("shell pack without " + n); using (var s = e.Open()) { var m = new MemoryStream(); s.CopyTo(m); return m.ToArray(); } };
			sh.RuntimeInit = get("data/runtimeinit.bin"); sh.PlayerSettings = get("data/playersettings.bin"); sh.DefaultResources = get("data/unity default resources");
			string[] names = Encoding.UTF8.GetString(get("data/shaders.txt")).Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < names.Length; i++) sh.Shaders[names[i]] = get("data/shaders/" + i + ".bin");
			foreach (var e in z.Entries.Where(x => x.FullName.StartsWith("data/port-lines/")))
				sh.PortLines[e.Name.Substring(0, e.Name.Length - 4)] = Encoding.UTF8.GetString(get(e.FullName)).Split('\n');
		}
		return sh;
	}

	// the release's shell pack: these data pieces + the player (exe, UnityPlayer.dll, Mono, Managed without the .xml docs, boot.config, app.info)
	public void WritePack(string zip, string win, string playerExe)
	{
		if (File.Exists(zip)) File.Delete(zip);
		using (var z = ZipFile.Open(zip, ZipArchiveMode.Create))
		{
			Action<string, byte[]> put = (n, b) => { using (var s = z.CreateEntry(n, CompressionLevel.Optimal).Open()) s.Write(b, 0, b.Length); };
			put("data/runtimeinit.bin", RuntimeInit); put("data/playersettings.bin", PlayerSettings); put("data/unity default resources", DefaultResources);
			var names = Shaders.Keys.OrderBy(x => x, StringComparer.Ordinal).ToList();
			put("data/shaders.txt", Encoding.UTF8.GetBytes(string.Join("\n", names)));
			for (int i = 0; i < names.Count; i++) put("data/shaders/" + i + ".bin", Shaders[names[i]]);
			foreach (var kv in PortLines.Where(x => x.Value.Length > 0)) put("data/port-lines/" + kv.Key + ".txt", Encoding.UTF8.GetBytes(string.Join("\n", kv.Value)));
			// boot.config and Mono/etc/mono are byte-identical to the APK's (boot.config, Managed/etc/mono): the Setup copies the player's own
			var player = new List<string> { "UnityPlayer.dll", "TeenyTitans_Data/app.info" };
			z.CreateEntryFromFile(playerExe, "player/TeenyTitans.exe", CompressionLevel.Optimal); // Unity's stock WindowsPlayer.exe: our build's exe carries the game icon
			foreach (string d in new[] { "TeenyTitans_Data/Managed", "TeenyTitans_Data/Mono" })
				player.AddRange(Directory.GetFiles(Path.Combine(win, d), "*", SearchOption.AllDirectories).Where(x => !x.EndsWith(".xml") && !x.Replace('\\', '/').Contains("/Mono/etc/mono/")).Select(x => x.Substring(win.Length + 1).Replace('\\', '/')));
			foreach (string n in player.OrderBy(x => x, StringComparer.Ordinal)) z.CreateEntryFromFile(Path.Combine(win, n), "player/" + n, CompressionLevel.Optimal);
		}
	}

	// menu text = the player's own + our PORT_ lines before the last </entries> (what our build has, byte for byte)
	public byte[] Menu(byte[] body)
	{
		R r = new R(body, 0); string k = r.Str(); string[] add;
		if (!PortLines.TryGetValue(k, out add) || add.Length == 0) return null;
		var lines = r.Str().Split('\n').ToList(); int rest = r.O;
		int at = lines.FindLastIndex(l => l.TrimEnd('\r') == "</entries>"); if (at < 0) throw new Exception("menu text without </entries>: " + k);
		lines.InsertRange(at, add);
		return W.Str(k).Concat(W.Str(string.Join("\n", lines))).Concat(body.Skip(rest)).ToArray();
	}
}

class R
{
	readonly byte[] b; public int O;
	public R(byte[] b, int o) { this.b = b; O = o; }
	public byte U8() { return b[O++]; }
	public short I16() { short v = BitConverter.ToInt16(b, O); O += 2; return v; }
	public int I32() { int v = BitConverter.ToInt32(b, O); O += 4; return v; }
	public long I64() { long v = BitConverter.ToInt64(b, O); O += 8; return v; }
	public byte[] Raw(int n) { byte[] v = new byte[n]; Buffer.BlockCopy(b, O, v, 0, n); O += n; return v; }
	public void Align(int n) { O = (O + n - 1) / n * n; }
	public string CStr() { int e = Array.IndexOf(b, (byte)0, O); string v = Encoding.UTF8.GetString(b, O, e - O); O = e + 1; return v; }
	public string Str() { int n = I32(); string v = Encoding.UTF8.GetString(b, O, n); O += n; Align(4); return v; }
}

static class Converter
{
	const int Win64 = 19;
	static readonly HashSet<string> Gestures = new HashSet<string> { "TapGesture", "ScaleGesture", "PanGesture", "SimpleRotateGesture", "LongPressGesture", "FlickGesture",
		"PressGesture", "ReleaseGesture", "SimplePanGesture", "SimpleScaleGesture", "TransformGesture" };

	// our build's values for the fields DOTween added after the game's version; the game's own 16 values are kept
	static byte[] DotweenOurs(byte[] orig)
	{
		int[] r = new int[16]; for (int i = 0; i < 16; i++) r[i] = BitConverter.ToInt32(orig, i * 4);
		List<int> w = new List<int> { r[0], 0, 0, r[1], r[2] };                // useSafe, safeModeOptions, timeScale, smooth
		List<byte> o = new List<byte>(); Action<int> i32 = v => o.AddRange(BitConverter.GetBytes(v));
		foreach (int v in w) i32(v);
		o.AddRange(BitConverter.GetBytes(0.15f)); i32(0);                        // maxSmoothUnscaledTime, rewindCallbackMode
		for (int i = 3; i <= 13; i++) i32(r[i]);                                  // editorReport .. autoKill
		i32(r[14]); i32(0); i32(1); i32(1);                                       // loop, debugMode, debugStoreTargetId, showPreviewPanel
		i32(r[15]); foreach (int v in new[] { 0, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0 }) i32(v); // store, ModulesSetup (as in our build)
		i32(0); i32(0); i32(0);                                                   // createASMDEF, showPlayingTweens, showPausedTweens
		return o.ToArray();
	}

	// Shader name without the type tree: first length-prefixed "Group/Name" string (same rule as scripts/shader_names.py)
	static readonly Regex ShaderName = new Regex(@"^[A-Za-z][\w \-().]*(/[\w \-().]+)+$");
	// every length-prefixed ASCII string: (offset, text); the next length's low byte may look printable
	static IEnumerable<Tuple<int, string>> Strings(byte[] b)
	{
		for (int i = 0; i < b.Length;)
		{
			if (b[i] < 0x20 || b[i] > 0x7e) { i++; continue; }
			int j = i; while (j < b.Length && b[j] >= 0x20 && b[j] <= 0x7e && j - i < 120) j++;
			for (int k = i; k < j; k++)
			{
				int n = k >= 4 ? BitConverter.ToInt32(b, k - 4) : 0;
				if (n > 0 && n <= j - k) { yield return Tuple.Create(k, Encoding.ASCII.GetString(b, k, n)); break; }
			}
			i = j;
		}
	}
	public static string NameOf(byte[] b)
	{
		foreach (var s in Strings(b))
		{
			string t = s.Item2, last = t.Substring(t.LastIndexOf('/') + 1);
			bool caps = last.Any(char.IsUpper) && !last.Any(char.IsLower);
			if (t.Length >= 3 && ShaderName.IsMatch(t) && !caps) return t;
		}
		Tuple<int, string> prev = null; // names without "/" (Standard): m_Name is the string right before the custom editor ("...ShaderGUI")
		foreach (var s in Strings(b))
		{
			if (prev != null && s.Item2.EndsWith("GUI") && (prev.Item1 + prev.Item2.Length + 3) / 4 * 4 == s.Item1 - 4) return prev.Item2;
			prev = s;
		}
		return null;
	}

	static string Base(string n) { int i = n.LastIndexOfAny(new[] { '/', '\\' }); return (i < 0 ? n : n.Substring(i + 1)).ToLowerInvariant(); }

	// mobile textures (ETC/ETC2/PVRTC) -> RGBA32 with every mip level (TexDecode.cs); the APK keeps all of them inside the serialized files
	static int DecodeTextures(string n, SFile f, bool dxt)
	{
		int count = 0;
		foreach (SFile.Obj o in f.Objects)
		{
			if (f.ClassId(o) != 28) continue;
			byte[] b = o.Body; R r = new R(b, 0); r.Str(); int ne = r.O;
			int[] v = Enumerable.Range(0, 7).Select(i => BitConverter.ToInt32(b, ne + 4 * i)).ToArray(); // fallback, downscale, w, h, size, format, mips
			if (!TexDecode.Handles(v[5])) continue;
			int dOff = ne + 28 + 44, dLen = BitConverter.ToInt32(b, dOff), end = dOff + 4 + dLen;
			if (BitConverter.ToInt32(b, end + 4) != 0 || BitConverter.ToInt32(b, end + 8) != 0) throw new Exception("streamed texture: " + n + " " + o.Pid);
			var lv = new List<byte[]>(); int at = dOff + 4;
			for (int m = 0; m < v[6]; m++)
			{
				int w = Math.Max(1, v[2] >> m), h = Math.Max(1, v[3] >> m);
				if (at + TexDecode.LevelSize(v[5], w, h) > end) break;
				lv.Add(TexDecode.Level(v[5], b, at, w, h)); at += TexDecode.LevelSize(v[5], w, h);
			}
			if (at != end || lv.Count != v[6]) throw new Exception("texture size mismatch: " + n + " " + o.Pid + " " + (at - dOff - 4) + " != " + dLen);
			int fmt = TexDecode.RGBA32;
			if (dxt && v[2] % 4 == 0 && v[3] % 4 == 0) // Direct3D needs whole 4x4 blocks on the top level
			{
				bool alpha = false; byte[] top = lv[0]; for (int i = 3; i < top.Length && !alpha; i += 4) alpha = top[i] != 255;
				fmt = alpha ? TexDecode.DXT5 : TexDecode.DXT1;
				for (int m = 0; m < lv.Count; m++) lv[m] = TexDecode.EncodeDxt(lv[m], Math.Max(1, v[2] >> m), Math.Max(1, v[3] >> m), alpha);
			}
			int total = lv.Sum(x => x.Length);
			byte[] nb = new byte[dOff + 4 + total + (b.Length - end)];
			Buffer.BlockCopy(b, 0, nb, 0, dOff);
			int[] head = { v[0], v[1], v[2], v[3], total, fmt, v[6] };
			for (int i = 0; i < 7; i++) Buffer.BlockCopy(BitConverter.GetBytes(head[i]), 0, nb, ne + 4 * i, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(total), 0, nb, dOff, 4);
			int q = dOff + 4;
			foreach (byte[] x in lv) { Buffer.BlockCopy(x, 0, nb, q, x.Length); q += x.Length; }
			Buffer.BlockCopy(b, end, nb, q, b.Length - end);
			o.Body = nb; count++;
		}
		return count;
	}

	static int Main(string[] a)
	{
		try { return Run(a); }
		catch (Exception e) { Console.WriteLine("ERROR: " + e.Message); return 1; } // one line the Setup can show and log
	}

	public static int Run(string[] a)
	{
		bool noTex = a.Contains("--no-textures"), dxt = a.Contains("--dxt"); a = a.Where(x => x != "--no-textures" && x != "--dxt").ToArray(); // --dxt: compressed textures (the Setup choice); --no-textures: the parity test (the Python prototype has no texture decoder)
		if (a.Length == 4 && a[0] == "--make-shell") { Shell.FromBuild(a[1]).WritePack(a[2], a[1].TrimEnd('\\', '/'), a[3]); Console.WriteLine("shell pack: " + a[2] + " (" + new FileInfo(a[2]).Length / 1024 + " KB)"); return 0; }
		if (a.Length != 3) { Console.WriteLine("usage: TheTeenyRecompConverter.exe <apk Data dir> <shell.zip | windows build dir> <out dir> [--dxt] [--no-textures]  |  --make-shell <windows build dir> <shell.zip> <Unity's WindowsPlayer.exe>"); return 2; }
		string src = a[0], win = a[1], outd = a[2], od = Path.Combine(outd, "TeenyTitans_Data");
		if (!File.Exists(Path.Combine(src, "globalgamemanagers"))) throw new Exception("not an extracted APK Data folder (no globalgamemanagers): " + src);
		bool pack = win.EndsWith(".zip", StringComparison.OrdinalIgnoreCase);
		if (!(pack ? File.Exists(win) : File.Exists(Path.Combine(win, "TeenyTitans_Data", "globalgamemanagers")))) throw new Exception("no shell pack or Windows build of the port at " + win);
		Directory.CreateDirectory(Path.Combine(od, "Resources"));
		Shell shell = pack ? Shell.FromPack(win) : Shell.FromBuild(win); // read only
		const string Udr = "Resources/unity default resources";

		// one file in memory at a time (PCs with 4 GB): the file list, joining splits; the APK's built-in resources go last, where the Windows player looks
		List<string> names = Directory.GetFileSystemEntries(src).Select(Path.GetFileName).ToList();
		names.Sort(string.CompareOrdinal);
		var order = new List<string>(); var load = new Dictionary<string, Func<byte[]>>();
		foreach (string n0 in names)
		{
			string n = n0, p = Path.Combine(src, n);
			if (Directory.Exists(p) || n == "boot.config" || (n.Contains(".split") && !n.EndsWith(".split0"))) continue;
			if (n.Contains(".split"))
			{
				string bas = n.Substring(0, n.LastIndexOf(".split"));
				var parts = names.Where(x => x.StartsWith(bas + ".split")).OrderBy(x => int.Parse(x.Substring(x.LastIndexOf(".split") + 6))).Select(x => Path.Combine(src, x)).ToList();
				n = bas; load[n] = () => { var ms = new MemoryStream(); foreach (string x in parts) using (var fs = File.OpenRead(x)) fs.CopyTo(ms); return ms.ToArray(); };
			}
			else load[n] = () => File.ReadAllBytes(p);
			order.Add(n);
		}
		foreach (string n in new[] { "unity default resources", "unity_builtin_extra" })
		{
			string p = n == "unity_builtin_extra" ? Path.Combine(src, "Resources", n) : Path.Combine(src, n);
			if (!File.Exists(p)) continue;
			order.Remove(n); load.Remove(n); order.Add("Resources/" + n);
			load["Resources/" + n] = n == "unity default resources" ? (Func<byte[]>)(() => shell.DefaultResources) : () => File.ReadAllBytes(p); // default resources: our build's
		}
		if (!order.Contains("globalgamemanagers")) throw new Exception("not an extracted APK Data folder: " + src);
		Func<byte[], bool> serialized = b => b.Length > 24 && SFile.BE(b, 8) == 17;

		// pass 1: the script table (m_Script points across files), small; metadata + MonoScript bodies only
		Console.WriteLine("reading scripts (1/2)");
		var scripts = new Dictionary<string, string[]>();
		foreach (string n in order)
		{
			if (n.StartsWith("Resources/")) continue;
			byte[] b = load[n](); if (!serialized(b)) continue;
			SFile f = new SFile(b, false);
			foreach (SFile.Obj o in f.Objects)
				if (f.ClassId(o) == 115) { byte[] ob = new byte[o.Size]; Buffer.BlockCopy(b, f.DataOffset + o.Start, ob, 0, o.Size); scripts[Base(n) + "|" + o.Pid] = SFile.MonoScript(ob); }
		}
		if (SFile.BE(load["globalgamemanagers"](), 8) != 17) throw new Exception("unsupported game data: needs Unity 2017.x (serialized format 17)");

		// pass 2: convert and write each file, then drop it
		Console.WriteLine("converting " + order.Count + " files (2/2)");
		var fixedN = new SortedDictionary<string, int>(StringComparer.Ordinal); int changedN = 0, nSer = 0, done = 0;
		Action<string, int> count = (k, v) => fixedN[k] = (fixedN.ContainsKey(k) ? fixedN[k] : 0) + v;
		foreach (string n in order)
		{
			byte[] b = load[n](); string op = Path.Combine(od, n);
			if (!serialized(b)) { File.WriteAllBytes(op, b); done++; continue; }
			nSer++; SFile f = new SFile(b); bool ch = false;
			if (b.Length > (8 << 20)) b = null; // big files: re-read if untouched instead of holding two copies
			if (!n.StartsWith("Resources/"))
				foreach (SFile.Obj o in f.Objects)
				{
					if (f.ClassId(o) != 114) continue;
					int fid; long pid; int off = SFile.MonoPrefix(o.Body, out fid, out pid);
					string tf = fid == 0 ? Base(n) : Base(f.Externals[fid - 1].Path);
					string[] s; if (!scripts.TryGetValue(tf + "|" + pid, out s)) s = new[] { "", "", "" };
					if (s[2].StartsWith("TouchScript") && Gestures.Contains(s[1]))
						o.Body = o.Body.Take(off + 4).Concat(new byte[8]).Concat(o.Body.Skip(off + 4)).ToArray(); // minTouches, maxTouches as our build has them
					else if (s[1] == "DOTweenSettings")
						o.Body = o.Body.Take(off).Concat(DotweenOurs(o.Body.Skip(off).ToArray())).ToArray();
					else continue;
					ch = true; count(s[1], 1);
				}
			if (n == "globalgamemanagers")
			{
				// the RuntimeInitializeOnLoad list (class 300) comes from our build, so the port's hooks run (PortDisplaySettings,
				// PortFlags, PortCulture...); it only names our own classes. PlayerSettings (129) too: no resolution dialog; no references
				foreach (var cn in new[] { Tuple.Create(300, "RuntimeInitializeOnLoadManager"), Tuple.Create(129, "PlayerSettings") })
				{
					byte[] body = cn.Item1 == 300 ? shell.RuntimeInit : shell.PlayerSettings;
					foreach (SFile.Obj o in f.Objects)
						if (f.ClassId(o) == cn.Item1) { o.Body = body; ch = true; fixedN[cn.Item2] = 1; }
				}
				// Direct3D 11 (see convert_proto.py's header): graphics APIs at the end of BuildSettings (class 141): [GLES3, GLES2] -> [Direct3D11]
				byte[] apis = new byte[] { 2, 0, 0, 0, 11, 0, 0, 0, 8, 0, 0, 0 };
				foreach (SFile.Obj o in f.Objects)
					if (f.ClassId(o) == 141)
					{
						if (!o.Body.Skip(o.Body.Length - 12).SequenceEqual(apis)) throw new Exception("BuildSettings graphics APIs");
						o.Body = o.Body.Take(o.Body.Length - 12).Concat(new byte[] { 1, 0, 0, 0, 2, 0, 0, 0 }).ToArray(); fixedN["BuildSettings"] = 1;
					}
			}
			if (n != Udr)
				foreach (SFile.Obj o in f.Objects)
				{
					int c = f.ClassId(o); if (c != 48 && c != 49) continue;
					byte[] nb = null; string k = c == 48 ? NameOf(o.Body) : null;
					if (c == 49) nb = shell.Menu(o.Body);
					else if (k == null || !shell.Shaders.TryGetValue(k, out nb)) Console.WriteLine("warning: no PC version of shader " + (k ?? "(unnamed) " + n + " " + o.Pid));
					if (nb == null) continue;
					o.Body = nb; ch = true; count(c == 48 ? "Shader" : "TextAsset", 1);
				}
			int t = noTex ? 0 : DecodeTextures(n, f, dxt); // the RGBA textures are ~4x the APK's
			if (t > 0) { ch = true; count("Texture2D", t); }
			if (ch || n.StartsWith("Resources/")) { f.Platform = Win64; using (var fs = new FileStream(op, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 20)) f.Build(fs); }
			else // untouched: only the platform field, bytes otherwise identical
			{
				f = null; if (b == null) b = load[n]();
				int o = Array.IndexOf(b, (byte)0, 20) + 1;
				if (BitConverter.ToInt32(b, o) != 13) throw new Exception("not an Android file: " + n);
				Buffer.BlockCopy(BitConverter.GetBytes(Win64), 0, b, o, 4); File.WriteAllBytes(op, b);
			}
			if (ch) changedN++;
			done++; if (done % 500 == 0) Console.WriteLine("  " + done + "/" + order.Count);
			if (t > 0) GC.Collect(); // frees the decoded textures before the next file
		}
		Console.WriteLine(done + " files; " + nSer + " serialized set to Windows 64; re-serialized: {" +
			string.Join(", ", fixedN.Select(kv => "'" + kv.Key + "': " + kv.Value)) + "} in " + changedN + " files");
		return 0;
	}
}
