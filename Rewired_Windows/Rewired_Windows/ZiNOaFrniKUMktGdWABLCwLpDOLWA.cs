using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;

// Token: 0x02000108 RID: 264
internal static class ZiNOaFrniKUMktGdWABLCwLpDOLWA
{
	// Token: 0x060009BB RID: 2491
	[SuppressUnmanagedCodeSecurity]
	[DllImport("msvcrt.dll", CallingConvention = 2, EntryPoint = "memcpy")]
	private unsafe static extern void* uvUADXStGJIZBxvqFLjkMvTotuuf(void*, void*, UIntPtr);

	// Token: 0x060009BC RID: 2492
	[SuppressUnmanagedCodeSecurity]
	[DllImport("msvcrt.dll", CallingConvention = 2, EntryPoint = "memset")]
	private unsafe static extern void* QkelisbcFIIdYnimyNjCWquWvnie(void*, int, UIntPtr);

	// Token: 0x060009BD RID: 2493 RVA: 0x00008542 File Offset: 0x00006742
	private unsafe static void* sZpAMEdJOxQeQRQQSGkziuhKiQXoA(void* A_0, void* A_1, int A_2)
	{
		return ZiNOaFrniKUMktGdWABLCwLpDOLWA.uvUADXStGJIZBxvqFLjkMvTotuuf(A_0, A_1, new UIntPtr((uint)A_2));
	}

	// Token: 0x060009BE RID: 2494 RVA: 0x00008551 File Offset: 0x00006751
	private unsafe static void* GFwdnivMSTdoDgpJthGQUiUlpmnbb(void* A_0, byte A_1, int A_2)
	{
		return ZiNOaFrniKUMktGdWABLCwLpDOLWA.QkelisbcFIIdYnimyNjCWquWvnie(A_0, (int)A_1, new UIntPtr((uint)A_2));
	}

	// Token: 0x060009BF RID: 2495 RVA: 0x00008560 File Offset: 0x00006760
	public unsafe static void eUZhIBQoxHVnmDpPtccEqPDGZkek(IntPtr A_0, IntPtr A_1, int A_2)
	{
		ZiNOaFrniKUMktGdWABLCwLpDOLWA.sZpAMEdJOxQeQRQQSGkziuhKiQXoA((void*)A_0, (void*)A_1, A_2);
	}

	// Token: 0x060009C0 RID: 2496 RVA: 0x0002B0C0 File Offset: 0x000292C0
	public unsafe static bool RJOrGKRmRvBuaAROpUWqIlZHslsOA(IntPtr A_0, IntPtr A_1, int A_2)
	{
		byte* ptr = (byte*)(void*)A_0;
		byte* ptr2 = (byte*)(void*)A_1;
		for (int i = A_2 >> 3; i > 0; i--)
		{
			if (*(long*)ptr != *(long*)ptr2)
			{
				return false;
			}
			ptr += 8;
			ptr2 += 8;
		}
		for (int i = A_2 & 7; i > 0; i--)
		{
			if (*ptr != *ptr2)
			{
				return false;
			}
			ptr++;
			ptr2++;
		}
		return true;
	}

	// Token: 0x060009C1 RID: 2497 RVA: 0x00008575 File Offset: 0x00006775
	public unsafe static void HWNxfwqPtqWTsdnzBbmIAhlsLtklA(IntPtr A_0, byte A_1, int A_2)
	{
		ZiNOaFrniKUMktGdWABLCwLpDOLWA.GFwdnivMSTdoDgpJthGQUiUlpmnbb((void*)A_0, A_1, A_2);
	}

	// Token: 0x060009C2 RID: 2498 RVA: 0x00008585 File Offset: 0x00006785
	public static int SNuTqHkoWFBvUCQdGvCxYJjnTLvQ<\u0001>() where \u0001 : struct
	{
		return Marshal.SizeOf(typeof(\u0001));
	}

	// Token: 0x060009C3 RID: 2499 RVA: 0x00008596 File Offset: 0x00006796
	public static int SNuTqHkoWFBvUCQdGvCxYJjnTLvQ<\u0001>(\u0001[] A_0) where \u0001 : struct
	{
		if (A_0 != null)
		{
			return A_0.Length * Marshal.SizeOf(typeof(\u0001));
		}
		return 0;
	}

	// Token: 0x060009C4 RID: 2500 RVA: 0x0002B118 File Offset: 0x00029318
	public static void XENhlMoknOZVJdXzepJbitzoIfvR<\u0001>(ref \u0001 A_0, Action<IntPtr> A_1) where \u0001 : struct
	{
		GCHandle gchandle = GCHandle.Alloc(A_0, 3);
		A_1.Invoke(gchandle.AddrOfPinnedObject());
		GC.KeepAlive(gchandle);
		gchandle.Free();
	}

	// Token: 0x060009C5 RID: 2501 RVA: 0x0002B158 File Offset: 0x00029358
	public static void XENhlMoknOZVJdXzepJbitzoIfvR<\u0001>(\u0001[] A_0, Action<IntPtr> A_1) where \u0001 : struct
	{
		if (A_0 == null)
		{
			A_1.Invoke(IntPtr.Zero);
			return;
		}
		GCHandle gchandle = GCHandle.Alloc(A_0, 3);
		A_1.Invoke(gchandle.AddrOfPinnedObject());
		GC.KeepAlive(gchandle);
		gchandle.Free();
	}

	// Token: 0x060009C6 RID: 2502 RVA: 0x000085B0 File Offset: 0x000067B0
	public static Guid bMvfGlLrzqswWvwSWYsbrjMVmYEG(Type A_0)
	{
		return A_0.GUID;
	}

	// Token: 0x060009C7 RID: 2503 RVA: 0x0002B19C File Offset: 0x0002939C
	public unsafe static string AzdHqwnpflhHFfhHqflCxcEkOccv(IntPtr A_0, int A_1)
	{
		byte* ptr = (byte*)(void*)A_0;
		for (int i = 0; i < A_1; i++)
		{
			if (*(ptr++) == 0)
			{
				return new string((sbyte*)(void*)A_0);
			}
		}
		return new string((sbyte*)(void*)A_0, 0, A_1);
	}

	// Token: 0x060009C8 RID: 2504 RVA: 0x0002B1E0 File Offset: 0x000293E0
	public unsafe static string yELbsIDbOsHgGcTVBIEqkiuHjGUZB(IntPtr A_0, int A_1)
	{
		char* ptr = (char*)(void*)A_0;
		for (int i = 0; i < A_1; i++)
		{
			if (*(ptr++) == '\0')
			{
				return new string((char*)(void*)A_0);
			}
		}
		return new string((char*)(void*)A_0, 0, A_1);
	}

	// Token: 0x060009C9 RID: 2505 RVA: 0x000085B8 File Offset: 0x000067B8
	public static IntPtr kbETilMCFpbASZRZWKrgvfIEukyB(string A_0)
	{
		return Marshal.StringToHGlobalUni(A_0);
	}

	// Token: 0x060009CA RID: 2506 RVA: 0x0002B224 File Offset: 0x00029424
	public static string KkhfMhigmwqOdGFoCBAsYUOMwehhB<\u0001>(string A_0, \u0001[] A_1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (A_1 != null)
		{
			for (int i = 0; i < A_1.Length; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(A_0);
				}
				stringBuilder.Append(A_1[i]);
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x060009CB RID: 2507 RVA: 0x0002B270 File Offset: 0x00029470
	public static string KkhfMhigmwqOdGFoCBAsYUOMwehhB(string A_0, IEnumerable A_1)
	{
		List<string> list = new List<string>();
		foreach (object obj in A_1)
		{
			list.Add(obj.ToString());
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < list.Count; i++)
		{
			string text = list[i];
			if (i > 0)
			{
				stringBuilder.Append(A_0);
			}
			stringBuilder.Append(text);
		}
		return stringBuilder.ToString();
	}

	// Token: 0x060009CC RID: 2508 RVA: 0x0002B310 File Offset: 0x00029510
	public static string KkhfMhigmwqOdGFoCBAsYUOMwehhB(string A_0, IEnumerator A_1)
	{
		List<string> list = new List<string>();
		while (A_1.MoveNext())
		{
			object obj = A_1.Current;
			list.Add(obj.ToString());
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < list.Count; i++)
		{
			string text = list[i];
			if (i > 0)
			{
				stringBuilder.Append(A_0);
			}
			stringBuilder.Append(text);
		}
		return stringBuilder.ToString();
	}

	// Token: 0x060009CD RID: 2509 RVA: 0x000085C0 File Offset: 0x000067C0
	public static bool QNCNOqoFOdnaLffuiMbOPXVbUtFN(Type A_0)
	{
		return A_0.IsEnum;
	}

	// Token: 0x060009CE RID: 2510 RVA: 0x000085C8 File Offset: 0x000067C8
	public static bool wLCyWNdquDMqKydMgznxowoaoKNk(Type A_0)
	{
		return A_0.IsValueType;
	}
}
