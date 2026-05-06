using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using Rewired.Utils;

// Token: 0x02000042 RID: 66
internal static class aPTFhcKXsMugbpYfeQRRuaRnxIuN
{
	// Token: 0x06000266 RID: 614
	[SuppressUnmanagedCodeSecurity]
	[DllImport("Kernel32.dll", EntryPoint = "GetLastError")]
	public static extern int ADrODvCXhSfagzCctmjBCeeHINmL();

	// Token: 0x06000267 RID: 615
	[SuppressUnmanagedCodeSecurity]
	[DllImport("Kernel32.dll", EntryPoint = "GetCurrentProcess")]
	public static extern IntPtr aLZLKJjqkzznaPqQzkQlwnZkGuGgA();

	// Token: 0x06000268 RID: 616
	[SuppressUnmanagedCodeSecurity]
	[DllImport("Kernel32.dll", EntryPoint = "GetCurrentProcessId")]
	public static extern uint ooFGztpATdswFpFMNSKwhpyrnKH();

	// Token: 0x06000269 RID: 617
	[SuppressUnmanagedCodeSecurity]
	[DllImport("Kernel32.dll", CharSet = 2, EntryPoint = "WaitNamedPipe")]
	public static extern int ZIJlFwiOJrWRsrJSDCQNdeudGNWcb(string, int);

	// Token: 0x0600026A RID: 618
	[SuppressUnmanagedCodeSecurity]
	[DllImport("Kernel32.dll", CharSet = 2, EntryPoint = "SetNamedPipeHandleState")]
	public static extern int ibkcPQYhhsZOmoiZvyXAvgdBHbPd(IntPtr, ref int, ref int, ref int);

	// Token: 0x0600026B RID: 619
	[SuppressUnmanagedCodeSecurity]
	[DllImport("Kernel32.dll", CharSet = 2, EntryPoint = "SetNamedPipeHandleState")]
	public static extern int ibkcPQYhhsZOmoiZvyXAvgdBHbPd(IntPtr, ref int, IntPtr, IntPtr);

	// Token: 0x0600026C RID: 620
	[SuppressUnmanagedCodeSecurity]
	[DllImport("Kernel32.dll", CharSet = 2, EntryPoint = "PeekNamedPipe")]
	public static extern bool TExCLXHkUSIhFcsNHTLPvTYUyXVA(IntPtr, byte[], int, out int, out int, out int);

	// Token: 0x0600026D RID: 621
	[SuppressUnmanagedCodeSecurity]
	[DllImport("Kernel32.dll", CharSet = 2, EntryPoint = "HeapAlloc")]
	public static extern IntPtr LqmytKoPVxnqasnlhlgHHThytEeV(IntPtr, int, UIntPtr);

	// Token: 0x0600026E RID: 622
	[SuppressUnmanagedCodeSecurity]
	[DllImport("Kernel32.dll", CharSet = 2, EntryPoint = "HeapFree")]
	public static extern IntPtr fXajRLlUjOwPEWduEzDDLoDvODWV(IntPtr, int, IntPtr);

	// Token: 0x0600026F RID: 623
	[SuppressUnmanagedCodeSecurity]
	[DllImport("Kernel32.dll", CharSet = 2, EntryPoint = "GetProcessHeap")]
	public static extern IntPtr fvfGcBitFJjosvVfdPaVJBauKpZP();

	// Token: 0x06000270 RID: 624
	[SuppressUnmanagedCodeSecurity]
	[DllImport("Kernel32.dll", CharSet = 2, EntryPoint = "GlobalAlloc")]
	public static extern IntPtr yxoOfnbJSUsAxaXlwNHRjdTIBSFW(uint, UIntPtr);

	// Token: 0x06000271 RID: 625
	[SuppressUnmanagedCodeSecurity]
	[DllImport("Kernel32.dll", CharSet = 2, EntryPoint = "GlobalLock")]
	public static extern IntPtr VXCpnVvNkdOJgjafpRPHffQtyDMF(IntPtr);

	// Token: 0x06000272 RID: 626
	[SuppressUnmanagedCodeSecurity]
	[DllImport("Kernel32.dll", CharSet = 2, EntryPoint = "GlobalUnlock")]
	public static extern bool UILFpVkxcWfkdHcVdkrqenfTAPQJ(IntPtr);

	// Token: 0x06000273 RID: 627
	[SuppressUnmanagedCodeSecurity]
	[DllImport("Kernel32.dll", CharSet = 2, EntryPoint = "GlobalFree")]
	public static extern IntPtr lRvfkXjVSQLxHUnHZMXhCDlvnwTdb(IntPtr);

	// Token: 0x06000274 RID: 628
	[SuppressUnmanagedCodeSecurity]
	[DllImport("Kernel32.dll", CharSet = 2, EntryPoint = "GetCurrentThreadId")]
	public static extern int JvUNEHrwYcsvXFMAUwPWlBIypepb();

	// Token: 0x06000275 RID: 629
	[SuppressUnmanagedCodeSecurity]
	[DllImport("Kernel32.dll", EntryPoint = "IsWow64Process")]
	public static extern bool UzDzxDVNnSZpMianWrRVrJGgmeIJ(IntPtr, out bool);

	// Token: 0x06000276 RID: 630
	[SuppressUnmanagedCodeSecurity]
	[DllImport("kernel32.dll", EntryPoint = "GetOverlappedResult", SetLastError = true)]
	internal static extern bool migyDZQppHHVJkbzeDtZcXeHkOTjA(IntPtr, [In] ref NativeOverlapped, out uint, bool);

	// Token: 0x06000277 RID: 631
	[SuppressUnmanagedCodeSecurity]
	[DllImport("kernel32.dll", EntryPoint = "GetOverlappedResult", SetLastError = true)]
	internal static extern bool migyDZQppHHVJkbzeDtZcXeHkOTjA(IntPtr, IntPtr, out uint, bool);

	// Token: 0x06000278 RID: 632
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CharSet = 2, EntryPoint = "CreateWindowEx")]
	public static extern IntPtr qXlYavfnPVALUsOiGaYgWmJopDAg(int, string, string, int, int, int, int, int, IntPtr, IntPtr, IntPtr, IntPtr);

	// Token: 0x06000279 RID: 633
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", EntryPoint = "DestroyWindow")]
	public static extern IntPtr CTgkDbtjQlqTAHimanRSlrffnzrQ(IntPtr);

	// Token: 0x0600027A RID: 634
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CharSet = 3, EntryPoint = "CallWindowProc")]
	public static extern IntPtr tJAgiRHhUDtwkBpZGNvULNCrloEGb(IntPtr, IntPtr, uint, IntPtr, IntPtr);

	// Token: 0x0600027B RID: 635
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "IsWindow")]
	public static extern bool pPvHgjSpKgCpMiJExtWDSBIBcsrl(IntPtr);

	// Token: 0x0600027C RID: 636
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "GetActiveWindow")]
	private static extern IntPtr wyfjfpnzjqCZTGSotinUFgXtlhct();

	// Token: 0x0600027D RID: 637
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "GetFocus")]
	public static extern IntPtr zPoVhxDaQxwYTOZskeoJUTgmdFkk();

	// Token: 0x0600027E RID: 638
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "GetForegroundWindow")]
	public static extern IntPtr XkASuBJHHrHhvHeEFDkHsZwVLQgtA();

	// Token: 0x0600027F RID: 639 RVA: 0x00003B74 File Offset: 0x00001D74
	public static IntPtr oHmvgZoKxniTLVSOXOKVOJWjCaIm(IntPtr A_0, int A_1)
	{
		if (IntPtr.Size == 4)
		{
			return aPTFhcKXsMugbpYfeQRRuaRnxIuN.WvwWKymPPZeSGmplIUQGHLSZHHrI(A_0, A_1);
		}
		return aPTFhcKXsMugbpYfeQRRuaRnxIuN.KgdnGaNKPJjdVgBuCiRbGMAcConhc(A_0, A_1);
	}

	// Token: 0x06000280 RID: 640
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CharSet = 3, EntryPoint = "GetWindowLongW")]
	private static extern IntPtr WvwWKymPPZeSGmplIUQGHLSZHHrI(IntPtr, int);

	// Token: 0x06000281 RID: 641
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CharSet = 3, EntryPoint = "GetWindowLongPtrW")]
	private static extern IntPtr KgdnGaNKPJjdVgBuCiRbGMAcConhc(IntPtr, int);

	// Token: 0x06000282 RID: 642 RVA: 0x00003B8D File Offset: 0x00001D8D
	public static IntPtr XlWbeXHCOMNgOYiUVVTkKzKfiySh(IntPtr A_0, int A_1, IntPtr A_2)
	{
		if (IntPtr.Size == 4)
		{
			return aPTFhcKXsMugbpYfeQRRuaRnxIuN.wpaytqKHhYaiuKTUPnOZIXgTohXxA(A_0, A_1, A_2);
		}
		return aPTFhcKXsMugbpYfeQRRuaRnxIuN.uYslRDqcINdLvfyOgjPnERFRiBIEA(A_0, A_1, A_2);
	}

	// Token: 0x06000283 RID: 643
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CharSet = 3, EntryPoint = "SetWindowLongPtrW")]
	private static extern IntPtr uYslRDqcINdLvfyOgjPnERFRiBIEA(IntPtr, int, IntPtr);

	// Token: 0x06000284 RID: 644
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CharSet = 3, EntryPoint = "SetWindowLongW")]
	private static extern IntPtr wpaytqKHhYaiuKTUPnOZIXgTohXxA(IntPtr, int, IntPtr);

	// Token: 0x06000285 RID: 645
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", EntryPoint = "DefWindowProcW", SetLastError = true)]
	public static extern IntPtr uDDBLrFyDKVWzngxOcgHmDZyYptW(IntPtr, uint, IntPtr, IntPtr);

	// Token: 0x06000286 RID: 646
	[SuppressUnmanagedCodeSecurity]
	[DllImport("User32.dll", EntryPoint = "EnumWindows")]
	private static extern bool imoSeVrbrjByxvbzHKJSjCxKqzDP(IntPtr, IntPtr);

	// Token: 0x06000287 RID: 647
	[SuppressUnmanagedCodeSecurity]
	[DllImport("User32.dll", EntryPoint = "GetWindowThreadProcessId")]
	private static extern uint CwCdJldXodojnEkkOAxaZRgalgHwA(IntPtr, out uint);

	// Token: 0x06000288 RID: 648
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "GetRawInputDeviceList")]
	public static extern uint GwmWsJyeJhrdDHNrYMNbMKpQWHMs(IntPtr, ref uint, uint);

	// Token: 0x06000289 RID: 649
	[SuppressUnmanagedCodeSecurity]
	[DllImport("User32.dll", EntryPoint = "GetRegisteredRawInputDevices")]
	public static extern uint wqUUfuVsSiFYnxKinqnqAUkbpLkK(IntPtr, ref uint, uint);

	// Token: 0x0600028A RID: 650
	[SuppressUnmanagedCodeSecurity]
	[DllImport("User32.dll", CallingConvention = 3, EntryPoint = "GetRawInputDeviceInfoW")]
	public static extern uint YrfZCATOATyKyzUvjvrslVSCURXH(IntPtr, uint, IntPtr, out uint);

	// Token: 0x0600028B RID: 651
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "GetRawInputData")]
	public static extern int xwsnJokUCzNmeBGYlxrEfIBlaNReA(IntPtr, uint, IntPtr, out uint, uint);

	// Token: 0x0600028C RID: 652
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "GetRawInputBuffer")]
	public static extern int MmHZNKOasRpYLiAOvjGCoDSbNJNL(IntPtr, ref uint, uint);

	// Token: 0x0600028D RID: 653
	[SuppressUnmanagedCodeSecurity]
	[DllImport("User32.dll", EntryPoint = "SwapMouseButton")]
	public static extern bool vnZCNLkSlAeBEEWqWZdmleFFlNJgA(bool);

	// Token: 0x0600028E RID: 654
	[SuppressUnmanagedCodeSecurity]
	[DllImport("User32.dll", EntryPoint = "SystemParametersInfo")]
	public static extern bool crxqoiiGZzPXTaYljMZCGDHLjiVE(uint, uint, ref int, uint);

	// Token: 0x0600028F RID: 655
	[SuppressUnmanagedCodeSecurity]
	[DllImport("User32.dll", EntryPoint = "GetSystemMetrics")]
	public static extern int rVELXnTcVcgHbTBUMqPcVmgGcsUz(int);

	// Token: 0x06000290 RID: 656
	[SuppressUnmanagedCodeSecurity]
	[DllImport("User32.dll", EntryPoint = "GetMessageW")]
	public static extern bool fKowCPiGISePsCbZxuhLCMvFFlmx(IntPtr, IntPtr, uint, uint);

	// Token: 0x06000291 RID: 657
	[SuppressUnmanagedCodeSecurity]
	[DllImport("User32.dll", EntryPoint = "GetMessageW")]
	public unsafe static extern bool fKowCPiGISePsCbZxuhLCMvFFlmx(void*, void*, uint, uint);

	// Token: 0x06000292 RID: 658
	[SuppressUnmanagedCodeSecurity]
	[DllImport("User32.dll", EntryPoint = "PeekMessageW")]
	[return: MarshalAs(2)]
	public unsafe static extern bool HehcskcfgTjlWxDtOiaJezyahLVqc(void*, IntPtr, uint, uint, uint);

	// Token: 0x06000293 RID: 659
	[SuppressUnmanagedCodeSecurity]
	[DllImport("User32.dll", EntryPoint = "PeekMessageW")]
	[return: MarshalAs(2)]
	public static extern bool HehcskcfgTjlWxDtOiaJezyahLVqc(byte[], IntPtr, uint, uint, uint);

	// Token: 0x06000294 RID: 660
	[SuppressUnmanagedCodeSecurity]
	[DllImport("User32.dll", EntryPoint = "DispatchMessage")]
	public static extern IntPtr rnYWqVRKzYKLKTnqjzSJwJMMpTWK(byte[]);

	// Token: 0x06000295 RID: 661
	[SuppressUnmanagedCodeSecurity]
	[DllImport("User32.dll", EntryPoint = "DispatchMessage")]
	public unsafe static extern IntPtr rnYWqVRKzYKLKTnqjzSJwJMMpTWK(void*);

	// Token: 0x06000296 RID: 662
	[SuppressUnmanagedCodeSecurity]
	[DllImport("User32.dll", EntryPoint = "TranslateMessage")]
	[return: MarshalAs(2)]
	public static extern bool PUoahXFGENgbzFySBiOVZHFvfJaOB(byte[]);

	// Token: 0x06000297 RID: 663
	[SuppressUnmanagedCodeSecurity]
	[DllImport("User32.dll", EntryPoint = "TranslateMessage")]
	[return: MarshalAs(2)]
	public unsafe static extern bool PUoahXFGENgbzFySBiOVZHFvfJaOB(void*);

	// Token: 0x06000298 RID: 664
	[SuppressUnmanagedCodeSecurity]
	[DllImport("User32.dll", EntryPoint = "SendMessage")]
	public unsafe static extern void* ZFRAXpPIyhaiEvBhcrRjveVOuZmV(void*, uint, void*, void*);

	// Token: 0x06000299 RID: 665
	[SuppressUnmanagedCodeSecurity]
	[DllImport("User32.dll", EntryPoint = "SendMessage")]
	public static extern IntPtr ZFRAXpPIyhaiEvBhcrRjveVOuZmV(IntPtr, uint, IntPtr, IntPtr);

	// Token: 0x0600029A RID: 666
	[SuppressUnmanagedCodeSecurity]
	[DllImport("User32.dll", EntryPoint = "SendMessageTimeout")]
	public static extern IntPtr INcpYjcCPDjgRMAyLvJvpsSMmmKI(IntPtr, uint, IntPtr, IntPtr, uint, uint, IntPtr);

	// Token: 0x0600029B RID: 667
	[SuppressUnmanagedCodeSecurity]
	[DllImport("User32.dll", EntryPoint = "PostMessage")]
	public static extern bool DeIFnFoqPIuZtrZLxOAGngeYfNzN(IntPtr, uint, IntPtr, IntPtr);

	// Token: 0x0600029C RID: 668
	[SuppressUnmanagedCodeSecurity]
	[DllImport("User32.dll", CallingConvention = 3, EntryPoint = "PostThreadMessage")]
	public static extern bool XTTldRDudxmqvLKbuEaKOUtlGNMm(int, uint, IntPtr, IntPtr);

	// Token: 0x0600029D RID: 669
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "SetCursorPos")]
	public static extern bool XMTqFTUdOARYjlPdLAbQQibbFDGGA(int, int);

	// Token: 0x0600029E RID: 670
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "GetCursorPos")]
	public static extern bool KFVKsMzypIBAgyypWCXDVbRauYzt(out ILdEYdzoMxqwWNORGjyxjjyMGeNH);

	// Token: 0x0600029F RID: 671
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "OpenInputDesktop")]
	public static extern IntPtr BnVfkuVnPSIqSACsZEfHcPOHapNL(uint, bool, uint);

	// Token: 0x060002A0 RID: 672
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "GetKeyState")]
	public static extern short dmPQQQNhgtxeOkmkJGzQNGEpWrNo(int);

	// Token: 0x060002A1 RID: 673
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "GetAsyncKeyState")]
	public static extern short ADbgDCEpQvdPVHqnflsMjaxrjaIDb(int);

	// Token: 0x060002A2 RID: 674
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "GetKeyboardState")]
	public static extern bool vOQaQqkEWWtmWpBmlebIzaQLFcxpA(IntPtr);

	// Token: 0x060002A3 RID: 675
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "ClientToScreen")]
	public static extern bool QeZUquwjDASnTNEbUxfmgSaUdGGN(IntPtr, out ILdEYdzoMxqwWNORGjyxjjyMGeNH);

	// Token: 0x060002A4 RID: 676
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "GetClientRect")]
	public static extern bool jzFxOIJKjNqOQaAFXfVOFotmENVBb(IntPtr, out RGsdXwGPQpmKrKTKbtWIsnXwUigv);

	// Token: 0x060002A5 RID: 677
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "GetWindowRect")]
	public static extern bool FnlWgjcHCpPIjHHQwaGsbqhtoKQp(IntPtr, out RGsdXwGPQpmKrKTKbtWIsnXwUigv);

	// Token: 0x060002A6 RID: 678
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "MapVirtualKeyW")]
	public static extern uint IUCFxeowulFZFuRFzhhikIHNDyVFb(uint, uint);

	// Token: 0x060002A7 RID: 679
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "MapVirtualKeyExW")]
	public static extern uint bzRYSvLKSePsoTQfBLPUIgkmfIMf(uint, uint, IntPtr);

	// Token: 0x060002A8 RID: 680
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "GetKeyboardLayout")]
	public static extern IntPtr CdzqabPBLxpRipuLPVnfiQTdakThA(int);

	// Token: 0x060002A9 RID: 681
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CallingConvention = 3, CharSet = 3, EntryPoint = "GetKeyboardLayoutNameW")]
	public static extern bool tCBRVqIbxTcnukXBgiXeDHhnDauZ(IntPtr);

	// Token: 0x060002AA RID: 682
	[SuppressUnmanagedCodeSecurity]
	[DllImport("msvcrt.dll", EntryPoint = "memcpy")]
	public unsafe static extern bool sZpAMEdJOxQeQRQQSGkziuhKiQXoA(void*, void*, UIntPtr);

	// Token: 0x060002AB RID: 683 RVA: 0x00003BA8 File Offset: 0x00001DA8
	public unsafe static bool sZpAMEdJOxQeQRQQSGkziuhKiQXoA(void* A_0, void* A_1, int A_2)
	{
		return aPTFhcKXsMugbpYfeQRRuaRnxIuN.sZpAMEdJOxQeQRQQSGkziuhKiQXoA(A_0, A_1, new UIntPtr((uint)A_2));
	}

	// Token: 0x060002AC RID: 684 RVA: 0x00003BB7 File Offset: 0x00001DB7
	public static IntPtr CVRRqZjKLPohIzNJwImCGKQvUmKOA()
	{
		if (!UnityTools.isEditor && aPTFhcKXsMugbpYfeQRRuaRnxIuN.tPoFIPBstEDkmEtQbWxKLjCzAetF != IntPtr.Zero)
		{
			return aPTFhcKXsMugbpYfeQRRuaRnxIuN.tPoFIPBstEDkmEtQbWxKLjCzAetF;
		}
		return aPTFhcKXsMugbpYfeQRRuaRnxIuN.tPoFIPBstEDkmEtQbWxKLjCzAetF = aPTFhcKXsMugbpYfeQRRuaRnxIuN.wyfjfpnzjqCZTGSotinUFgXtlhct();
	}

	// Token: 0x060002AD RID: 685 RVA: 0x00019D14 File Offset: 0x00017F14
	public static bool rjZkmhuXzNUerMNCDhmuJVzdGLkJA()
	{
		try
		{
			if (aPTFhcKXsMugbpYfeQRRuaRnxIuN.taFTBaGsQbDbPcNLSXiIfvvcyGYn == 0)
			{
				bool flag;
				if (IntPtr.Size == 8)
				{
					aPTFhcKXsMugbpYfeQRRuaRnxIuN.taFTBaGsQbDbPcNLSXiIfvvcyGYn = 2;
				}
				else if (aPTFhcKXsMugbpYfeQRRuaRnxIuN.UzDzxDVNnSZpMianWrRVrJGgmeIJ(aPTFhcKXsMugbpYfeQRRuaRnxIuN.aLZLKJjqkzznaPqQzkQlwnZkGuGgA(), out flag))
				{
					if (flag)
					{
						aPTFhcKXsMugbpYfeQRRuaRnxIuN.taFTBaGsQbDbPcNLSXiIfvvcyGYn = 2;
					}
					else
					{
						aPTFhcKXsMugbpYfeQRRuaRnxIuN.taFTBaGsQbDbPcNLSXiIfvvcyGYn = 1;
					}
				}
			}
		}
		catch
		{
			aPTFhcKXsMugbpYfeQRRuaRnxIuN.taFTBaGsQbDbPcNLSXiIfvvcyGYn = 1;
		}
		return aPTFhcKXsMugbpYfeQRRuaRnxIuN.taFTBaGsQbDbPcNLSXiIfvvcyGYn == 2;
	}

	// Token: 0x04000464 RID: 1124
	private static IntPtr tPoFIPBstEDkmEtQbWxKLjCzAetF = IntPtr.Zero;

	// Token: 0x04000465 RID: 1125
	private static int taFTBaGsQbDbPcNLSXiIfvvcyGYn;

	// Token: 0x02000043 RID: 67
	// (Invoke) Token: 0x060002B0 RID: 688
	[UnmanagedFunctionPointer(3)]
	private delegate bool bgeZffvhVjWEGtGqGobYxcLoWxRL(IntPtr hwnd, IntPtr lParam);
}
