using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security;

// Token: 0x0200010A RID: 266
internal class ctmiurHSngbJgkDmGDhKJdTYbLDzA
{
	// Token: 0x06000A24 RID: 2596
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", EntryPoint = "PeekMessage")]
	public static extern int gnUleyzEaNaHOyHJqTTMrFmpGZFr(out nCXQkLqcbssMhWePGmTMlgAGbPOgA, IntPtr, int, int, int);

	// Token: 0x06000A25 RID: 2597
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", EntryPoint = "GetMessage")]
	public static extern int SDzBRGRQeNbrFRtGOmWONNTIhPJx(out nCXQkLqcbssMhWePGmTMlgAGbPOgA, IntPtr, int, int);

	// Token: 0x06000A26 RID: 2598
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", EntryPoint = "TranslateMessage")]
	public static extern int PUoahXFGENgbzFySBiOVZHFvfJaOB(ref nCXQkLqcbssMhWePGmTMlgAGbPOgA);

	// Token: 0x06000A27 RID: 2599
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", EntryPoint = "DispatchMessage")]
	public static extern int rnYWqVRKzYKLKTnqjzSJwJMMpTWK(ref nCXQkLqcbssMhWePGmTMlgAGbPOgA);

	// Token: 0x06000A28 RID: 2600 RVA: 0x00008B53 File Offset: 0x00006D53
	public static IntPtr oHmvgZoKxniTLVSOXOKVOJWjCaIm(HandleRef A_0, ctmiurHSngbJgkDmGDhKJdTYbLDzA.RkOXnSwNGmwdPDfYaClbyacfZjdU A_1)
	{
		if (IntPtr.Size == 4)
		{
			return ctmiurHSngbJgkDmGDhKJdTYbLDzA.WvwWKymPPZeSGmplIUQGHLSZHHrI(A_0, A_1);
		}
		return ctmiurHSngbJgkDmGDhKJdTYbLDzA.KgdnGaNKPJjdVgBuCiRbGMAcConhc(A_0, A_1);
	}

	// Token: 0x06000A29 RID: 2601
	[DllImport("user32.dll", CharSet = 3, EntryPoint = "GetFocus")]
	public static extern IntPtr zPoVhxDaQxwYTOZskeoJUTgmdFkk();

	// Token: 0x06000A2A RID: 2602
	[DllImport("user32.dll", CharSet = 3, EntryPoint = "GetWindowLong")]
	private static extern IntPtr WvwWKymPPZeSGmplIUQGHLSZHHrI(HandleRef, ctmiurHSngbJgkDmGDhKJdTYbLDzA.RkOXnSwNGmwdPDfYaClbyacfZjdU);

	// Token: 0x06000A2B RID: 2603
	[DllImport("user32.dll", CharSet = 3, EntryPoint = "GetWindowLongPtr")]
	private static extern IntPtr KgdnGaNKPJjdVgBuCiRbGMAcConhc(HandleRef, ctmiurHSngbJgkDmGDhKJdTYbLDzA.RkOXnSwNGmwdPDfYaClbyacfZjdU);

	// Token: 0x06000A2C RID: 2604 RVA: 0x00008B6C File Offset: 0x00006D6C
	public static IntPtr XlWbeXHCOMNgOYiUVVTkKzKfiySh(HandleRef A_0, ctmiurHSngbJgkDmGDhKJdTYbLDzA.RkOXnSwNGmwdPDfYaClbyacfZjdU A_1, IntPtr A_2)
	{
		if (IntPtr.Size == 4)
		{
			return ctmiurHSngbJgkDmGDhKJdTYbLDzA.wpaytqKHhYaiuKTUPnOZIXgTohXxA(A_0, A_1, A_2);
		}
		return ctmiurHSngbJgkDmGDhKJdTYbLDzA.PblgZoGxNxEqrMdBGUhXoASzKpGsA(A_0, A_1, A_2);
	}

	// Token: 0x06000A2D RID: 2605
	[DllImport("user32.dll", CharSet = 3, EntryPoint = "SetParent")]
	public static extern IntPtr iRTzmOYJDhLVKDLnrFJbgJcDVzAlA(HandleRef, IntPtr);

	// Token: 0x06000A2E RID: 2606
	[DllImport("user32.dll", CharSet = 3, EntryPoint = "SetWindowLong")]
	private static extern IntPtr wpaytqKHhYaiuKTUPnOZIXgTohXxA(HandleRef, ctmiurHSngbJgkDmGDhKJdTYbLDzA.RkOXnSwNGmwdPDfYaClbyacfZjdU, IntPtr);

	// Token: 0x06000A2F RID: 2607 RVA: 0x00008B87 File Offset: 0x00006D87
	public static bool IlESTfBJXuYYzqvXgPCROKLBMWcO(HandleRef A_0, bool A_1)
	{
		return ctmiurHSngbJgkDmGDhKJdTYbLDzA.IlESTfBJXuYYzqvXgPCROKLBMWcO(A_0, A_1 ? 1 : 0);
	}

	// Token: 0x06000A30 RID: 2608
	[DllImport("user32.dll", CharSet = 3, EntryPoint = "ShowWindow")]
	private static extern bool IlESTfBJXuYYzqvXgPCROKLBMWcO(HandleRef, int);

	// Token: 0x06000A31 RID: 2609
	[DllImport("user32.dll", CharSet = 3, EntryPoint = "SetWindowLongPtr")]
	private static extern IntPtr PblgZoGxNxEqrMdBGUhXoASzKpGsA(HandleRef, ctmiurHSngbJgkDmGDhKJdTYbLDzA.RkOXnSwNGmwdPDfYaClbyacfZjdU, IntPtr);

	// Token: 0x06000A32 RID: 2610
	[DllImport("user32.dll", CharSet = 3, EntryPoint = "CallWindowProc")]
	public static extern IntPtr tJAgiRHhUDtwkBpZGNvULNCrloEGb(IntPtr, IntPtr, int, IntPtr, IntPtr);

	// Token: 0x06000A33 RID: 2611
	[DllImport("kernel32.dll", CharSet = 3, EntryPoint = "GetModuleHandle")]
	public static extern IntPtr MPIvOmIQsXiKJXkAOOiYsOSjtQVf(string);

	// Token: 0x06000A34 RID: 2612 RVA: 0x00008B96 File Offset: 0x00006D96
	public static IntPtr oHmvgZoKxniTLVSOXOKVOJWjCaIm(IntPtr A_0, ctmiurHSngbJgkDmGDhKJdTYbLDzA.RkOXnSwNGmwdPDfYaClbyacfZjdU A_1)
	{
		if (IntPtr.Size == 4)
		{
			return ctmiurHSngbJgkDmGDhKJdTYbLDzA.WvwWKymPPZeSGmplIUQGHLSZHHrI(A_0, A_1);
		}
		return ctmiurHSngbJgkDmGDhKJdTYbLDzA.KgdnGaNKPJjdVgBuCiRbGMAcConhc(A_0, A_1);
	}

	// Token: 0x06000A35 RID: 2613
	[DllImport("user32.dll", CharSet = 3, EntryPoint = "GetWindowLong")]
	private static extern IntPtr WvwWKymPPZeSGmplIUQGHLSZHHrI(IntPtr, ctmiurHSngbJgkDmGDhKJdTYbLDzA.RkOXnSwNGmwdPDfYaClbyacfZjdU);

	// Token: 0x06000A36 RID: 2614
	[DllImport("user32.dll", CharSet = 3, EntryPoint = "GetWindowLongPtr")]
	private static extern IntPtr KgdnGaNKPJjdVgBuCiRbGMAcConhc(IntPtr, ctmiurHSngbJgkDmGDhKJdTYbLDzA.RkOXnSwNGmwdPDfYaClbyacfZjdU);

	// Token: 0x06000A37 RID: 2615
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "IsWindow")]
	public static extern bool pPvHgjSpKgCpMiJExtWDSBIBcsrl(IntPtr);

	// Token: 0x06000A38 RID: 2616
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "GetActiveWindow")]
	private static extern IntPtr wyfjfpnzjqCZTGSotinUFgXtlhct();

	// Token: 0x06000A39 RID: 2617
	[DllImport("Kernel32", EntryPoint = "GetCurrentProcessId")]
	private static extern uint ooFGztpATdswFpFMNSKwhpyrnKH();

	// Token: 0x06000A3A RID: 2618
	[DllImport("User32.dll", EntryPoint = "EnumWindows")]
	private static extern bool imoSeVrbrjByxvbzHKJSjCxKqzDP(IntPtr, IntPtr);

	// Token: 0x06000A3B RID: 2619 RVA: 0x0002BBE4 File Offset: 0x00029DE4
	private static bool PwXxYrFpLpVlGSplDPxWGUvPmray(IntPtr A_0, IntPtr A_1)
	{
		List<IntPtr> gxkrjsyOXsQOJtPPifSaJemlxFPUA = ctmiurHSngbJgkDmGDhKJdTYbLDzA.GxkrjsyOXsQOJtPPifSaJemlxFPUA;
		lock (gxkrjsyOXsQOJtPPifSaJemlxFPUA)
		{
			ctmiurHSngbJgkDmGDhKJdTYbLDzA.GxkrjsyOXsQOJtPPifSaJemlxFPUA.Add(A_0);
		}
		return true;
	}

	// Token: 0x06000A3C RID: 2620
	[DllImport("User32.dll", EntryPoint = "GetWindowThreadProcessId")]
	private static extern uint CwCdJldXodojnEkkOAxaZRgalgHwA(IntPtr, out uint);

	// Token: 0x06000A3D RID: 2621 RVA: 0x0002BC24 File Offset: 0x00029E24
	public static IntPtr CVRRqZjKLPohIzNJwImCGKQvUmKOA()
	{
		if (ctmiurHSngbJgkDmGDhKJdTYbLDzA.tPoFIPBstEDkmEtQbWxKLjCzAetF != IntPtr.Zero)
		{
			return ctmiurHSngbJgkDmGDhKJdTYbLDzA.tPoFIPBstEDkmEtQbWxKLjCzAetF;
		}
		ctmiurHSngbJgkDmGDhKJdTYbLDzA.GxkrjsyOXsQOJtPPifSaJemlxFPUA = new List<IntPtr>();
		uint num = ctmiurHSngbJgkDmGDhKJdTYbLDzA.ooFGztpATdswFpFMNSKwhpyrnKH();
		ctmiurHSngbJgkDmGDhKJdTYbLDzA.wmoTokXAtrtoLNhEBVREFbLKbyWD wmoTokXAtrtoLNhEBVREFbLKbyWD = new ctmiurHSngbJgkDmGDhKJdTYbLDzA.wmoTokXAtrtoLNhEBVREFbLKbyWD(ctmiurHSngbJgkDmGDhKJdTYbLDzA.PwXxYrFpLpVlGSplDPxWGUvPmray);
		IntPtr functionPointerForDelegate = Marshal.GetFunctionPointerForDelegate(wmoTokXAtrtoLNhEBVREFbLKbyWD);
		ctmiurHSngbJgkDmGDhKJdTYbLDzA.imoSeVrbrjByxvbzHKJSjCxKqzDP(functionPointerForDelegate, IntPtr.Zero);
		GC.KeepAlive(wmoTokXAtrtoLNhEBVREFbLKbyWD);
		GC.KeepAlive(functionPointerForDelegate);
		for (int i = 0; i < ctmiurHSngbJgkDmGDhKJdTYbLDzA.GxkrjsyOXsQOJtPPifSaJemlxFPUA.Count; i++)
		{
			if (ctmiurHSngbJgkDmGDhKJdTYbLDzA.pPvHgjSpKgCpMiJExtWDSBIBcsrl(ctmiurHSngbJgkDmGDhKJdTYbLDzA.GxkrjsyOXsQOJtPPifSaJemlxFPUA[i]))
			{
				uint num2;
				ctmiurHSngbJgkDmGDhKJdTYbLDzA.CwCdJldXodojnEkkOAxaZRgalgHwA(ctmiurHSngbJgkDmGDhKJdTYbLDzA.GxkrjsyOXsQOJtPPifSaJemlxFPUA[i], out num2);
				if (num2 == num)
				{
					ctmiurHSngbJgkDmGDhKJdTYbLDzA.tPoFIPBstEDkmEtQbWxKLjCzAetF = ctmiurHSngbJgkDmGDhKJdTYbLDzA.GxkrjsyOXsQOJtPPifSaJemlxFPUA[i];
					ctmiurHSngbJgkDmGDhKJdTYbLDzA.GxkrjsyOXsQOJtPPifSaJemlxFPUA.Clear();
					return ctmiurHSngbJgkDmGDhKJdTYbLDzA.tPoFIPBstEDkmEtQbWxKLjCzAetF;
				}
			}
		}
		return ctmiurHSngbJgkDmGDhKJdTYbLDzA.wyfjfpnzjqCZTGSotinUFgXtlhct();
	}

	// Token: 0x04000882 RID: 2178
	private static IntPtr tPoFIPBstEDkmEtQbWxKLjCzAetF = IntPtr.Zero;

	// Token: 0x04000883 RID: 2179
	private static List<IntPtr> GxkrjsyOXsQOJtPPifSaJemlxFPUA;

	// Token: 0x0200010B RID: 267
	[StructLayout(0, CharSet = 3)]
	internal class qTvckCseyXCuaniBvAoBLTpIGnPaA
	{
		// Token: 0x04000884 RID: 2180
		public int vpKaaMCIOhvUjOUvElihCnNkhgJAB;

		// Token: 0x04000885 RID: 2181
		public int IJgpVwUgFxOarkfUNvZiioKrTxgR;

		// Token: 0x04000886 RID: 2182
		public int gnLcqGfDsnRUtMmyHFvbJTjNwOWpA;

		// Token: 0x04000887 RID: 2183
		public int tAENJrUDIzqIfQDviBJAExVqcShB;

		// Token: 0x04000888 RID: 2184
		public int dPBaKGiEvYxLSWEkyoCtBldbPFEic;

		// Token: 0x04000889 RID: 2185
		public byte ZPjOPgWLYtkkwpymNIlLcAYiNIqS;

		// Token: 0x0400088A RID: 2186
		public byte XUOQPmRmTiAtKURuwdRvtLkWmiTw;

		// Token: 0x0400088B RID: 2187
		public byte IvwfITDKNbHoyEHHJcWXAkqGVAdSe;

		// Token: 0x0400088C RID: 2188
		public byte YFTGIAxgwkPucsQnCGBehVKIMZlbb;

		// Token: 0x0400088D RID: 2189
		public byte FeJrAQgqNnNUwtWJltyKPfqnFVzA;

		// Token: 0x0400088E RID: 2190
		public byte hTMZnipGjOVrvBVDcIrxYatqaFgbA;

		// Token: 0x0400088F RID: 2191
		public byte MhuLUYgpypugYjIRcVwPzTHCTceJ;

		// Token: 0x04000890 RID: 2192
		public byte ybwjjzXgVawSMEnxmYcXTehHdmGw;

		// Token: 0x04000891 RID: 2193
		[MarshalAs(23, SizeConst = 32)]
		public string aQLYOCFnYrzRrbALdCqmAawIOVShA;
	}

	// Token: 0x0200010C RID: 268
	[StructLayout(0, CharSet = 3)]
	internal struct HrAKNGIXzviIkaiItLLboFGVWjgw
	{
		// Token: 0x04000892 RID: 2194
		public int bKKdffAdqhVoEHJnzPTUnEorBoXx;

		// Token: 0x04000893 RID: 2195
		public int ZsEalGnoeoSRTjGqNdumHYdWcqsqA;

		// Token: 0x04000894 RID: 2196
		public int zUGIJMiUslkcYiDMvaepSEZNFRqH;

		// Token: 0x04000895 RID: 2197
		public int QYGftxxxVeQwRhaWxYaaRCjISxdK;

		// Token: 0x04000896 RID: 2198
		public int VhqFtidOmBqVvMlgtghPdQTdPvArA;

		// Token: 0x04000897 RID: 2199
		public int zHYieaqNBDxSgIBllBEovBDIGBgV;

		// Token: 0x04000898 RID: 2200
		public int cDhGsYzmocRkJtwEBwKjKOqWGUPGA;

		// Token: 0x04000899 RID: 2201
		public int PyLOxGyGGcFPoGcUsgMkfSNWNVgwA;

		// Token: 0x0400089A RID: 2202
		public int GRkXLFapEIlkWvbrDEltLloeQgot;

		// Token: 0x0400089B RID: 2203
		public int akyrzIKkbFQNfyiuhXKfqvMwSuBS;

		// Token: 0x0400089C RID: 2204
		public int baZxTQHaWjXkXYcUkvbSRdpkZysh;

		// Token: 0x0400089D RID: 2205
		public char fDNVznVzQklgHCLsJjnVuxjRHqMI;

		// Token: 0x0400089E RID: 2206
		public char lcWHmnhWesaJOquqNyYJmQFGLegf;

		// Token: 0x0400089F RID: 2207
		public char MgMahjedFhYOIrCPKIxAATxNzzVhA;

		// Token: 0x040008A0 RID: 2208
		public char bpeCOyFHnnleHGIiNBcVOwOTZhYl;

		// Token: 0x040008A1 RID: 2209
		public byte ewBDpeCSjXqAFRsbskAOzVdCSpunA;

		// Token: 0x040008A2 RID: 2210
		public byte hgQXcGSopcLklgZyslbFBAqryvIi;

		// Token: 0x040008A3 RID: 2211
		public byte cGMAYBpNcGcRLgQTKyEeqQMktsBO;

		// Token: 0x040008A4 RID: 2212
		public byte KFDXcTfZZdpRCwxmfYULIsxcBEOA;

		// Token: 0x040008A5 RID: 2213
		public byte aJuyQqglTCmuoiMWzIcSPMGNCItY;
	}

	// Token: 0x0200010D RID: 269
	internal enum RkOXnSwNGmwdPDfYaClbyacfZjdU
	{
		// Token: 0x040008A7 RID: 2215
		WndProc = -4,
		// Token: 0x040008A8 RID: 2216
		HInstance = -6,
		// Token: 0x040008A9 RID: 2217
		HwndParent = -8,
		// Token: 0x040008AA RID: 2218
		Style = -16,
		// Token: 0x040008AB RID: 2219
		ExtendedStyle = -20,
		// Token: 0x040008AC RID: 2220
		UserData = -21,
		// Token: 0x040008AD RID: 2221
		Id = -12
	}

	// Token: 0x0200010E RID: 270
	// (Invoke) Token: 0x06000A42 RID: 2626
	internal delegate IntPtr UQjvdLdQHJYvhgSJKntGNfbdHOyN(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

	// Token: 0x0200010F RID: 271
	// (Invoke) Token: 0x06000A46 RID: 2630
	private delegate bool wmoTokXAtrtoLNhEBVREFbLKbyWD(IntPtr hwnd, IntPtr lParam);
}
