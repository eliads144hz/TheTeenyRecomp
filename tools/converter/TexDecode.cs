// Mobile texture formats of the APK -> RGBA32, for the Windows player (Direct3D 11 has no ETC/PVRTC and Unity
// uploads them anyway, drawing garbage). Row order is kept as stored. Checked against AssetRipper's PNGs: scripts/tex_check.py
using System;

static class TexDecode
{
	public const int PVRTC_RGBA4 = 33, ETC_RGB4 = 34, ETC2_RGBA8 = 47, RGBA32 = 4;
	public static bool Handles(int fmt) { return fmt == PVRTC_RGBA4 || fmt == ETC_RGB4 || fmt == ETC2_RGBA8; }

	// bytes of one mip level in the source format
	public static int LevelSize(int fmt, int w, int h)
	{
		if (fmt == PVRTC_RGBA4) return Math.Max(w, 8) * Math.Max(h, 8) / 2;
		return (w + 3) / 4 * ((h + 3) / 4) * (fmt == ETC2_RGBA8 ? 16 : 8);
	}

	// one mip level -> w*h*4 bytes RGBA
	public static byte[] Level(int fmt, byte[] d, int o, int w, int h)
	{
		byte[] img = new byte[w * h * 4];
		if (fmt == PVRTC_RGBA4) { Pvrtc4(d, o, w, h, img); return img; }
		int bw = (w + 3) / 4, bh = (h + 3) / 4, bpb = fmt == ETC2_RGBA8 ? 16 : 8;
		byte[] px = new byte[64];
		for (int by = 0; by < bh; by++)
			for (int bx = 0; bx < bw; bx++)
			{
				int b = o + (by * bw + bx) * bpb;
				if (fmt == ETC2_RGBA8) { EtcRgb(d, b + 8, px); EacAlpha(d, b, px); }
				else { EtcRgb(d, b, px); for (int i = 0; i < 16; i++) px[i * 4 + 3] = 255; }
				for (int y = 0; y < 4; y++)
					for (int x = 0; x < 4; x++)
					{
						int ix = bx * 4 + x, iy = by * 4 + y;
						if (ix < w && iy < h) Buffer.BlockCopy(px, (y * 4 + x) * 4, img, (iy * w + ix) * 4, 4);
					}
			}
		return img;
	}

	static uint BE32(byte[] b, int o) { return (uint)(b[o] << 24 | b[o + 1] << 16 | b[o + 2] << 8 | b[o + 3]); }
	static int Cl(int v) { return v < 0 ? 0 : v > 255 ? 255 : v; }
	static int Sx3(int v) { return v >= 4 ? v - 8 : v; }
	static int X5(int v) { return v << 3 | v >> 2; }

	static readonly int[,] Etc1Mod = { { 2, 8, -2, -8 }, { 5, 17, -5, -17 }, { 9, 29, -9, -29 }, { 13, 42, -13, -42 },
		{ 18, 60, -18, -60 }, { 24, 80, -24, -80 }, { 33, 106, -33, -106 }, { 47, 183, -47, -183 } };
	static readonly int[] EtcDist = { 3, 6, 11, 16, 23, 32, 41, 64 };
	static readonly int[,] EacMod = {
		{ -3, -6, -9, -15, 2, 5, 8, 14 }, { -3, -7, -10, -13, 2, 6, 9, 12 }, { -2, -5, -8, -13, 1, 4, 7, 12 }, { -2, -4, -6, -13, 1, 3, 5, 12 },
		{ -3, -6, -8, -12, 2, 5, 7, 11 }, { -3, -7, -9, -11, 2, 6, 8, 10 }, { -4, -7, -8, -11, 3, 6, 7, 10 }, { -3, -5, -8, -11, 2, 4, 7, 10 },
		{ -2, -6, -8, -10, 1, 5, 7, 9 }, { -2, -5, -8, -10, 1, 4, 7, 9 }, { -2, -4, -8, -10, 1, 3, 7, 9 }, { -2, -5, -7, -10, 1, 4, 6, 9 },
		{ -3, -4, -7, -10, 2, 3, 6, 9 }, { -1, -2, -3, -10, 0, 1, 2, 9 }, { -4, -6, -8, -9, 3, 5, 7, 8 }, { -3, -5, -7, -9, 2, 4, 6, 8 } };

	// ETC1 / ETC2 RGB block (8 bytes, big-endian) -> px RGB, pixel (x,y) at (y*4+x)*4; texel index bits are by column (x*4+y)
	static void EtcRgb(byte[] d, int o, byte[] px)
	{
		uint h = BE32(d, o), l = BE32(d, o + 4);
		int[][] paint = null; int[] c1 = null, c2 = null; int cw1 = (int)(h >> 5) & 7, cw2 = (int)(h >> 2) & 7;
		bool flip = (h & 1) != 0;
		if ((h & 2) != 0)
		{
			int r = (int)(h >> 27) & 31, dr = Sx3((int)(h >> 24) & 7), g = (int)(h >> 19) & 31, dg = Sx3((int)(h >> 16) & 7);
			int b = (int)(h >> 11) & 31, db = Sx3((int)(h >> 8) & 7);
			if (r + dr < 0 || r + dr > 31) // T mode
			{
				int[] a = X4((int)((h >> 27) & 3) << 2 | (int)(h >> 24) & 3, (int)(h >> 20) & 15, (int)(h >> 16) & 15);
				int[] z = X4((int)(h >> 12) & 15, (int)(h >> 8) & 15, (int)(h >> 4) & 15);
				int dist = EtcDist[(int)((h >> 2) & 3) << 1 | (int)(h & 1)];
				paint = new[] { a, Add(z, dist), z, Add(z, -dist) };
			}
			else if (g + dg < 0 || g + dg > 31) // H mode
			{
				int r1 = (int)(h >> 27) & 15, g1 = (int)((h >> 24) & 7) << 1 | (int)(h >> 20) & 1, b1 = (int)((h >> 19) & 1) << 3 | (int)(h >> 15) & 7;
				int r2 = (int)(h >> 11) & 15, g2 = (int)(h >> 7) & 15, b2 = (int)(h >> 3) & 15;
				int di = (int)((h >> 2) & 1) << 2 | (int)(h & 1) << 1 | ((r1 << 8 | g1 << 4 | b1) >= (r2 << 8 | g2 << 4 | b2) ? 1 : 0);
				int[] a = X4(r1, g1, b1), z = X4(r2, g2, b2); int dist = EtcDist[di];
				paint = new[] { Add(a, dist), Add(a, -dist), Add(z, dist), Add(z, -dist) };
			}
			else if (b + db < 0 || b + db > 31) // planar mode
			{
				int ro = (int)(h >> 25) & 63, go = (int)((h >> 24) & 1) << 6 | (int)(h >> 17) & 63;
				int bo = (int)((h >> 16) & 1) << 5 | (int)((h >> 11) & 3) << 3 | (int)(h >> 7) & 7;
				int rh = (int)((h >> 2) & 31) << 1 | (int)(h & 1), gh = (int)(l >> 25) & 127, bh = (int)(l >> 19) & 63;
				int rv = (int)(l >> 13) & 63, gv = (int)(l >> 6) & 127, bv = (int)l & 63;
				int[] O = { X6(ro), X7(go), X6(bo) }, Hc = { X6(rh), X7(gh), X6(bh) }, V = { X6(rv), X7(gv), X6(bv) };
				for (int y = 0; y < 4; y++)
					for (int x = 0; x < 4; x++)
						for (int c = 0; c < 3; c++)
							px[(y * 4 + x) * 4 + c] = (byte)Cl((x * (Hc[c] - O[c]) + y * (V[c] - O[c]) + 4 * O[c] + 2) >> 2);
				return;
			}
			else { c1 = new[] { X5(r), X5(g), X5(b) }; c2 = new[] { X5(r + dr), X5(g + dg), X5(b + db) }; }
		}
		else
		{
			c1 = X4((int)(h >> 28) & 15, (int)(h >> 20) & 15, (int)(h >> 12) & 15);
			c2 = X4((int)(h >> 24) & 15, (int)(h >> 16) & 15, (int)(h >> 8) & 15);
		}
		for (int x = 0; x < 4; x++)
			for (int y = 0; y < 4; y++)
			{
				int p = x * 4 + y, idx = (int)((l >> (16 + p)) & 1) << 1 | (int)((l >> p) & 1);
				int[] col;
				if (paint != null) col = paint[idx];
				else
				{
					bool second = flip ? y >= 2 : x >= 2;
					col = Add(second ? c2 : c1, Etc1Mod[second ? cw2 : cw1, idx]);
				}
				for (int c = 0; c < 3; c++) px[(y * 4 + x) * 4 + c] = (byte)col[c];
			}
	}

	static int[] X4(int r, int g, int b) { return new[] { r * 17, g * 17, b * 17 }; }
	static int X6(int v) { return v << 2 | v >> 4; }
	static int X7(int v) { return v << 1 | v >> 6; }
	static int[] Add(int[] c, int d) { return new[] { Cl(c[0] + d), Cl(c[1] + d), Cl(c[2] + d) }; }

	// EAC alpha block (8 bytes, big-endian): base, multiplier, table, 16 x 3-bit indices by column
	static void EacAlpha(byte[] d, int o, byte[] px)
	{
		ulong a = (ulong)BE32(d, o) << 32 | BE32(d, o + 4);
		int bas = (int)(a >> 56), mul = (int)(a >> 52) & 15, tbl = (int)(a >> 48) & 15;
		for (int x = 0; x < 4; x++)
			for (int y = 0; y < 4; y++)
				px[(y * 4 + x) * 4 + 3] = (byte)Cl(bas + EacMod[tbl, (int)(a >> (45 - 3 * (x * 4 + y))) & 7] * mul);
	}

	// PVRTC1 4bpp, after Imagination's PVRTDecompress: blocks in Morton order, colours A/B bilinearly
	// interpolated between the 4 nearest blocks, 2-bit modulation per texel (mode 1: punch-through alpha)
	static void Pvrtc4(byte[] d, int o, int w, int h, byte[] img)
	{
		int W = Math.Max(w, 8), H = Math.Max(h, 8), nx = W / 4, ny = H / 4;
		var mods = new int[8, 8]; var modes = new int[8, 8];
		var ua = new int[16][]; var ub = new int[16][];
		for (int wy = 0; wy < ny; wy++)
			for (int wx = 0; wx < nx; wx++)
			{
				int[] at = { Tw(wx, wy, nx, ny), Tw((wx + 1) % nx, wy, nx, ny), Tw(wx, (wy + 1) % ny, nx, ny), Tw((wx + 1) % nx, (wy + 1) % ny, nx, ny) };
				var colA = new int[4][]; var colB = new int[4][];
				for (int k = 0; k < 4; k++)
				{
					int p = o + at[k] * 8;
					uint mod = BitConverter.ToUInt32(d, p), col = BitConverter.ToUInt32(d, p + 4);
					colA[k] = ColA(col); colB[k] = ColB(col);
					int ox = (k & 1) * 4, oy = (k >> 1) * 4;
					for (int y = 0; y < 4; y++)
						for (int x = 0; x < 4; x++) { modes[x + ox, y + oy] = (int)(col & 1); mods[x + ox, y + oy] = (int)(mod & 3); mod >>= 2; }
				}
				Interp(colA, ua); Interp(colB, ub);
				for (int y = 0; y < 4; y++)
					for (int x = 0; x < 4; x++)
					{
						int v = mods[x + 2, y + 2], m = modes[x + 2, y + 2] == 0 ? new[] { 0, 3, 5, 8 }[v] : new[] { 0, 4, 4, 8 }[v];
						bool punch = modes[x + 2, y + 2] == 1 && v == 2;
						int ix = (wx * 4 + 2 + x) % W, iy = (wy * 4 + 2 + y) % H;
						if (ix >= w || iy >= h) continue;
						int[] A = ua[y * 4 + x], B = ub[y * 4 + x]; int q = (iy * w + ix) * 4;
						for (int c = 0; c < 4; c++) img[q + c] = (byte)Cl((A[c] * (8 - m) + B[c] * m) / 8);
						if (punch) img[q + 3] = 0;
					}
			}
	}

	static int Tw(int x, int y, int nx, int ny)
	{
		int min = Math.Min(nx, ny), t = 0, bit = 1, dst = 1, shift = 0;
		while (bit < min) { if ((y & bit) != 0) t |= dst; if ((x & bit) != 0) t |= dst << 1; bit <<= 1; dst <<= 2; shift++; }
		return t | ((nx < ny ? y : x) >> shift) << 2 * shift;
	}

	// colours as 5-bit RGB + 4-bit alpha
	static int[] ColA(uint c)
	{
		if ((c & 0x8000) != 0) return new[] { (int)(c & 0x7c00) >> 10, (int)(c & 0x3e0) >> 5, (int)(c & 0x1e) | (int)(c & 0x1e) >> 4, 0xf };
		return new[] { (int)(c & 0xf00) >> 7 | (int)(c & 0xf00) >> 11, (int)(c & 0xf0) >> 3 | (int)(c & 0xf0) >> 7, (int)(c & 0xe) << 1 | (int)(c & 0xe) >> 2, (int)(c & 0x7000) >> 11 };
	}
	static int[] ColB(uint c)
	{
		if ((c & 0x80000000) != 0) return new[] { (int)((c & 0x7c000000) >> 26), (int)((c & 0x3e00000) >> 21), (int)((c & 0x1f0000) >> 16), 0xf };
		return new[] { (int)((c & 0xf000000) >> 23 | (c & 0xf000000) >> 27), (int)((c & 0xf00000) >> 19 | (c & 0xf00000) >> 23),
			(int)((c & 0xf0000) >> 15 | (c & 0xf0000) >> 19), (int)((c & 0x70000000) >> 27) };
	}

	// P Q / R S (4 blocks) -> 16 upscaled 8-bit RGBA colours for the 4x4 texels between their centres
	static void Interp(int[][] k, int[][] outc)
	{
		int[] hP = new int[4], hR = new int[4], QmP = new int[4], SmR = new int[4];
		for (int c = 0; c < 4; c++) { hP[c] = k[0][c] * 4; hR[c] = k[2][c] * 4; QmP[c] = k[1][c] - k[0][c]; SmR[c] = k[3][c] - k[2][c]; }
		for (int x = 0; x < 4; x++)
		{
			int[] res = new int[4], dY = new int[4];
			for (int c = 0; c < 4; c++) { res[c] = 4 * hP[c]; dY[c] = hR[c] - hP[c]; }
			for (int y = 0; y < 4; y++)
			{
				outc[y * 4 + x] = new[] { (res[0] >> 6) + (res[0] >> 1), (res[1] >> 6) + (res[1] >> 1), (res[2] >> 6) + (res[2] >> 1), (res[3] >> 4) + res[3] }; // 4bpp: 16c -> 8-bit (c<<3 | c>>2), alpha a*17
				for (int c = 0; c < 4; c++) res[c] += dY[c];
			}
			for (int c = 0; c < 4; c++) { hP[c] += QmP[c]; hR[c] += SmR[c]; }
		}
	}

	// ---- RGBA32 -> DXT1 (BC1, opaque, 1/8 of RGBA) / DXT5 (BC3, with alpha, 1/4): the Setup's "compressed textures" choice ----
	public const int DXT1 = 10, DXT5 = 12;

	// px: w*h RGBA rows as stored; blocks follow the same row order. Edge blocks repeat the last row/column.
	public static byte[] EncodeDxt(byte[] px, int w, int h, bool alpha)
	{
		int bw = (w + 3) / 4, bh = (h + 3) / 4, bs = alpha ? 16 : 8; byte[] o = new byte[bw * bh * bs];
		int[] blk = new int[64];
		for (int by = 0; by < bh; by++)
			for (int bx = 0; bx < bw; bx++)
			{
				for (int y = 0; y < 4; y++)
					for (int x = 0; x < 4; x++)
					{
						int s = (Math.Min(by * 4 + y, h - 1) * w + Math.Min(bx * 4 + x, w - 1)) * 4, d = (y * 4 + x) * 4;
						blk[d] = px[s]; blk[d + 1] = px[s + 1]; blk[d + 2] = px[s + 2]; blk[d + 3] = px[s + 3];
					}
				int q = (by * bw + bx) * bs;
				if (alpha) { AlphaBlock(blk, o, q); q += 8; }
				ColorBlock(blk, o, q);
			}
		return o;
	}

	// endpoints at the ends of the block's main colour axis (PCA by power iteration), then the nearest of the 4 colours per texel
	static void ColorBlock(int[] b, byte[] o, int q)
	{
		double mr = 0, mg = 0, mb = 0;
		for (int i = 0; i < 16; i++) { mr += b[i * 4]; mg += b[i * 4 + 1]; mb += b[i * 4 + 2]; }
		mr /= 16; mg /= 16; mb /= 16;
		double rr = 0, rg = 0, rb = 0, gg = 0, gb = 0, bb = 0;
		for (int i = 0; i < 16; i++)
		{
			double r = b[i * 4] - mr, g = b[i * 4 + 1] - mg, c = b[i * 4 + 2] - mb;
			rr += r * r; rg += r * g; rb += r * c; gg += g * g; gb += g * c; bb += c * c;
		}
		double vr = 1, vg = 1, vb = 1;
		for (int it = 0; it < 8; it++)
		{
			double x = rr * vr + rg * vg + rb * vb, y = rg * vr + gg * vg + gb * vb, z = rb * vr + gb * vg + bb * vb;
			double n = Math.Max(Math.Abs(x), Math.Max(Math.Abs(y), Math.Abs(z))); if (n < 1e-9) break;
			vr = x / n; vg = y / n; vb = z / n;
		}
		double lo = 0, hi = 0, n2 = vr * vr + vg * vg + vb * vb;
		for (int i = 0; i < 16; i++) { double t = (b[i * 4] - mr) * vr + (b[i * 4 + 1] - mg) * vg + (b[i * 4 + 2] - mb) * vb; lo = Math.Min(lo, t); hi = Math.Max(hi, t); }
		int c0 = To565(mr + vr * hi / n2, mg + vg * hi / n2, mb + vb * hi / n2), c1 = To565(mr + vr * lo / n2, mg + vg * lo / n2, mb + vb * lo / n2);
		if (c0 < c1) { int t = c0; c0 = c1; c1 = t; }
		o[q] = (byte)c0; o[q + 1] = (byte)(c0 >> 8); o[q + 2] = (byte)c1; o[q + 3] = (byte)(c1 >> 8);
		if (c0 == c1) return; // one colour: every index 0
		int[] p = new int[12]; From565(c0, p, 0); From565(c1, p, 3);
		for (int c = 0; c < 3; c++) { p[6 + c] = (2 * p[c] + p[3 + c]) / 3; p[9 + c] = (p[c] + 2 * p[3 + c]) / 3; }
		uint idx = 0;
		for (int i = 0; i < 16; i++)
		{
			int best = 0, bd = int.MaxValue;
			for (int k = 0; k < 4; k++)
			{
				int dr = b[i * 4] - p[k * 3], dg = b[i * 4 + 1] - p[k * 3 + 1], db = b[i * 4 + 2] - p[k * 3 + 2], dd = dr * dr + dg * dg + db * db;
				if (dd < bd) { bd = dd; best = k; }
			}
			idx |= (uint)best << (2 * i);
		}
		o[q + 4] = (byte)idx; o[q + 5] = (byte)(idx >> 8); o[q + 6] = (byte)(idx >> 16); o[q + 7] = (byte)(idx >> 24);
	}
	static int To565(double r, double g, double b)
	{
		int R5 = (int)Math.Round(Math.Max(0, Math.Min(255, r)) * 31 / 255), G6 = (int)Math.Round(Math.Max(0, Math.Min(255, g)) * 63 / 255), B5 = (int)Math.Round(Math.Max(0, Math.Min(255, b)) * 31 / 255);
		return R5 << 11 | G6 << 5 | B5;
	}
	static void From565(int c, int[] p, int o) { int r = c >> 11 & 31, g = c >> 5 & 63, b = c & 31; p[o] = r << 3 | r >> 2; p[o + 1] = g << 2 | g >> 4; p[o + 2] = b << 3 | b >> 2; }

	// DXT5 alpha: block min/max as the two ends (8-value mode), nearest value per texel, 3 bits each
	static void AlphaBlock(int[] b, byte[] o, int q)
	{
		int lo = 255, hi = 0;
		for (int i = 0; i < 16; i++) { lo = Math.Min(lo, b[i * 4 + 3]); hi = Math.Max(hi, b[i * 4 + 3]); }
		o[q] = (byte)hi; o[q + 1] = (byte)lo;
		if (hi == lo) return;
		int[] pal = new int[8]; pal[0] = hi; pal[1] = lo;
		for (int i = 1; i < 7; i++) pal[i + 1] = ((7 - i) * hi + i * lo + 3) / 7;
		ulong bits = 0;
		for (int i = 0; i < 16; i++)
		{
			int best = 0, bd = int.MaxValue;
			for (int k = 0; k < 8; k++) { int d = Math.Abs(b[i * 4 + 3] - pal[k]); if (d < bd) { bd = d; best = k; } }
			bits |= (ulong)best << (3 * i);
		}
		for (int k = 0; k < 6; k++) o[q + 2 + k] = (byte)(bits >> (8 * k));
	}
}
