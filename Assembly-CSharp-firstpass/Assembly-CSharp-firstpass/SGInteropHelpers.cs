using System;
using System.Runtime.InteropServices;
using System.Text;

// Token: 0x02000013 RID: 19
internal class SGInteropHelpers
{
	// Token: 0x06000023 RID: 35 RVA: 0x000026F8 File Offset: 0x000008F8
	internal static bool IntPtrToUTF8String(IntPtr hPointer, out string sStringOut)
	{
		sStringOut = string.Empty;
		if (hPointer == IntPtr.Zero)
		{
			return false;
		}
		int num = 0;
		while (Marshal.ReadByte(hPointer, num) != 0)
		{
			num++;
		}
		if (num > 0)
		{
			byte[] array = SGInteropHelpers.l_hInternalBuffer;
			if (num > SGInteropHelpers.l_hInternalBuffer.Length)
			{
				array = new byte[num];
			}
			byte[] array2 = SGInteropHelpers.l_hInternalBuffer;
			lock (array2)
			{
				Marshal.Copy(hPointer, array, 0, num);
				sStringOut = Encoding.UTF8.GetString(array, 0, num);
			}
		}
		return true;
	}

	// Token: 0x06000024 RID: 36 RVA: 0x0000278C File Offset: 0x0000098C
	internal static string IntPtrToUTF8String(IntPtr hPointer)
	{
		string text;
		SGInteropHelpers.IntPtrToUTF8String(hPointer, out text);
		return text;
	}

	// Token: 0x0400002B RID: 43
	private static byte[] l_hInternalBuffer = new byte[1024];
}
