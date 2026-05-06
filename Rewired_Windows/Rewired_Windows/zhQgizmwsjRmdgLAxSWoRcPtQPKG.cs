using System;
using System.Runtime.InteropServices;
using Rewired.Utils;

// Token: 0x0200004C RID: 76
internal static class zhQgizmwsjRmdgLAxSWoRcPtQPKG
{
	// Token: 0x060002CF RID: 719 RVA: 0x0001A138 File Offset: 0x00018338
	public static string xYHfbtaxrmaFyIhXqyaybmAzMyAoA(IntPtr A_0, int A_1)
	{
		if (A_1 <= 0)
		{
			return null;
		}
		if (A_1 < 2 || Marshal.ReadByte(A_0, A_1 - 1) != 0 || Marshal.ReadByte(A_0, A_1 - 2) != 0)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(A_1 + 2);
			NativeTools.CopyMemory(A_0, intPtr, 0, 0, A_1, true);
			Marshal.WriteInt16(intPtr, A_1, 0);
			string text = Marshal.PtrToStringUni(intPtr);
			Marshal.FreeHGlobal(intPtr);
			return text;
		}
		return zhQgizmwsjRmdgLAxSWoRcPtQPKG.qRfPjvDupqLKitqVQitTmjUZICvj(Marshal.PtrToStringUni(A_0));
	}

	// Token: 0x060002D0 RID: 720 RVA: 0x00003DCF File Offset: 0x00001FCF
	public static string YDJVUdJQUjaZmjIHhzUVDLtnlsjd(IntPtr A_0, int A_1)
	{
		return zhQgizmwsjRmdgLAxSWoRcPtQPKG.qRfPjvDupqLKitqVQitTmjUZICvj(Marshal.PtrToStringUni(A_0, A_1));
	}

	// Token: 0x060002D1 RID: 721 RVA: 0x00003DDD File Offset: 0x00001FDD
	public static string qRfPjvDupqLKitqVQitTmjUZICvj(string A_0)
	{
		if (string.IsNullOrEmpty(A_0))
		{
			return A_0;
		}
		if (A_0.Length == 0)
		{
			return A_0;
		}
		if (A_0.get_Chars(A_0.Length - 1) != '\0')
		{
			return A_0;
		}
		return A_0.Substring(0, A_0.Length - 1);
	}
}
