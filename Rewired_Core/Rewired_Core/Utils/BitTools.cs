using System;
using System.Runtime.InteropServices;

namespace Rewired.Utils
{
	// Token: 0x02000457 RID: 1111
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal static class BitTools
	{
		// Token: 0x06002C0B RID: 11275 RVA: 0x0002FEE3 File Offset: 0x0002E0E3
		public static void GetBytes(short value, byte[] buffer)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("bytes");
			}
			if (buffer.Length < 2)
			{
				throw new Exception("bytes.Length must be >= 2.");
			}
			buffer[0] = (byte)value;
			buffer[1] = (byte)(value >> 8);
		}

		// Token: 0x06002C0C RID: 11276 RVA: 0x0002FF10 File Offset: 0x0002E110
		public static void GetBytes(int value, byte[] buffer)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("bytes");
			}
			if (buffer.Length < 4)
			{
				throw new Exception("bytes.Length must be >= 4.");
			}
			buffer[0] = (byte)value;
			buffer[1] = (byte)(value >> 8);
			buffer[2] = (byte)(value >> 16);
			buffer[3] = (byte)(value >> 24);
		}

		// Token: 0x06002C0D RID: 11277 RVA: 0x000AAFE8 File Offset: 0x000A91E8
		public static void GetBytes(long value, byte[] buffer)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("bytes");
			}
			if (buffer.Length < 8)
			{
				throw new Exception("bytes.Length must be >= 8.");
			}
			buffer[0] = (byte)value;
			buffer[1] = (byte)(value >> 8);
			buffer[2] = (byte)(value >> 16);
			buffer[3] = (byte)(value >> 24);
			buffer[4] = (byte)(value >> 32);
			buffer[5] = (byte)(value >> 40);
			buffer[6] = (byte)(value >> 48);
			buffer[7] = (byte)(value >> 56);
		}

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x06002C0E RID: 11278 RVA: 0x0002FF4D File Offset: 0x0002E14D
		private static byte[] intToFloatBuffer
		{
			get
			{
				byte[] array;
				if ((array = BitTools.JYbejgEhLeFkUYgpdpvhYwJPtKkpA) == null)
				{
					array = (BitTools.JYbejgEhLeFkUYgpdpvhYwJPtKkpA = new byte[4]);
				}
				return array;
			}
		}

		// Token: 0x06002C0F RID: 11279 RVA: 0x000AB050 File Offset: 0x000A9250
		public static float IntToFloat(IntPtr pointer, int offset = 0)
		{
			if (pointer == IntPtr.Zero)
			{
				throw new Exception("pointer is null");
			}
			byte[] array = BitTools.intToFloatBuffer;
			byte[] array2 = array;
			float num;
			lock (array2)
			{
				Marshal.Copy(pointer, array, offset, 4);
				num = BitConverter.ToSingle(array, 0);
			}
			return num;
		}

		// Token: 0x04001A8D RID: 6797
		private static byte[] JYbejgEhLeFkUYgpdpvhYwJPtKkpA;
	}
}
