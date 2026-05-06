using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Rewired.Utils
{
	// Token: 0x0200045F RID: 1119
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal static class NativeTools
	{
		// Token: 0x06002CFA RID: 11514 RVA: 0x000308CA File Offset: 0x0002EACA
		public static IntPtr OffsetIntPtr(IntPtr intPtr, int offset)
		{
			if (offset == 0)
			{
				return intPtr;
			}
			if (SystemInfo.is64Bit)
			{
				return new IntPtr(intPtr.ToInt64() + (long)offset);
			}
			return new IntPtr(intPtr.ToInt32() + offset);
		}

		// Token: 0x06002CFB RID: 11515 RVA: 0x000AD0F0 File Offset: 0x000AB2F0
		public static bool CopyMemory(IntPtr source, IntPtr destination, int sourceStartIndex, int destinationStartIndex, int bytesToCopy, bool throwOnError = true)
		{
			if (throwOnError)
			{
				if (source == IntPtr.Zero)
				{
					throw new ArgumentNullException("source");
				}
				if (destination == IntPtr.Zero)
				{
					throw new ArgumentNullException("destination");
				}
				if (sourceStartIndex < 0)
				{
					throw new ArgumentOutOfRangeException("sourceStartIndex");
				}
				if (destinationStartIndex < 0)
				{
					throw new ArgumentOutOfRangeException("destinationStartIndex");
				}
				if (bytesToCopy <= 0)
				{
					throw new ArgumentOutOfRangeException("length");
				}
			}
			else
			{
				if (source == IntPtr.Zero || destination == IntPtr.Zero)
				{
					return false;
				}
				if (sourceStartIndex < 0)
				{
					sourceStartIndex = 0;
				}
				if (destinationStartIndex < 0)
				{
					destinationStartIndex = 0;
				}
				if (bytesToCopy <= 0)
				{
					return false;
				}
			}
			bool flag;
			try
			{
				int num = bytesToCopy;
				if (num >= 8)
				{
					int num2 = bytesToCopy / 8 * 8;
					for (int i = 0; i < num2; i += 8)
					{
						Marshal.WriteInt64(destination, i + destinationStartIndex, Marshal.ReadInt64(source, i + sourceStartIndex));
					}
					num %= 8;
				}
				if (num >= 4)
				{
					int num3 = bytesToCopy / 4 * 4;
					for (int j = bytesToCopy - num; j < num3; j += 4)
					{
						Marshal.WriteInt32(destination, j + destinationStartIndex, Marshal.ReadInt32(source, j + sourceStartIndex));
					}
					num %= 4;
				}
				if (num >= 2)
				{
					int num4 = bytesToCopy / 2 * 2;
					for (int k = bytesToCopy - num; k < num4; k += 2)
					{
						Marshal.WriteInt16(destination, k + destinationStartIndex, Marshal.ReadInt16(source, k + sourceStartIndex));
					}
					num %= 2;
				}
				for (int l = bytesToCopy - num; l < bytesToCopy; l++)
				{
					Marshal.WriteByte(destination, l + destinationStartIndex, Marshal.ReadByte(source, l + sourceStartIndex));
				}
				flag = true;
			}
			catch
			{
				if (throwOnError)
				{
					throw;
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x06002CFC RID: 11516 RVA: 0x000AD27C File Offset: 0x000AB47C
		public static bool CopyMemory(byte[] source, IntPtr destination, int sourceStartIndex, int destinationStartIndex, int bytesToCopy, bool throwOnError = true)
		{
			if (throwOnError)
			{
				if (source == null)
				{
					throw new ArgumentNullException("source");
				}
				if (sourceStartIndex < 0 || sourceStartIndex >= source.Length)
				{
					throw new ArgumentOutOfRangeException("sourceStartIndex");
				}
				if (destinationStartIndex < 0)
				{
					throw new ArgumentOutOfRangeException("destinationStartIndex");
				}
				if (bytesToCopy > source.Length - sourceStartIndex)
				{
					throw new Exception("source.Length + souceStartIndex must be >= bytesToCopy");
				}
			}
			else
			{
				if (source == null)
				{
					return false;
				}
				if (sourceStartIndex < 0 || sourceStartIndex >= source.Length)
				{
					return false;
				}
				if (destinationStartIndex < 0)
				{
					return false;
				}
				if (bytesToCopy > source.Length - sourceStartIndex)
				{
					return false;
				}
			}
			bool flag;
			try
			{
				if (destinationStartIndex == 0)
				{
					Marshal.Copy(source, sourceStartIndex, destination, bytesToCopy);
				}
				else
				{
					Marshal.Copy(source, sourceStartIndex, NativeTools.OffsetIntPtr(destination, destinationStartIndex), bytesToCopy);
				}
				flag = true;
			}
			catch
			{
				if (throwOnError)
				{
					throw;
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x06002CFD RID: 11517 RVA: 0x000AD338 File Offset: 0x000AB538
		public static bool CopyMemory(IntPtr source, byte[] destination, int sourceStartIndex, int destinationStartIndex, int bytesToCopy, bool throwOnError = true)
		{
			if (throwOnError)
			{
				if (destination == null)
				{
					throw new ArgumentNullException("destination");
				}
				if (sourceStartIndex < 0)
				{
					throw new ArgumentOutOfRangeException("sourceStartIndex");
				}
				if (destinationStartIndex < 0 || destinationStartIndex >= destination.Length)
				{
					throw new ArgumentOutOfRangeException("destinationStartIndex");
				}
				if (bytesToCopy > destination.Length - destinationStartIndex)
				{
					throw new Exception("destination.Length + destinationStartIndex must be >= bytesToCopy");
				}
			}
			else
			{
				if (destination == null)
				{
					return false;
				}
				if (sourceStartIndex < 0)
				{
					return false;
				}
				if (destinationStartIndex < 0 || destinationStartIndex >= destination.Length)
				{
					return false;
				}
				if (bytesToCopy > destination.Length - destinationStartIndex)
				{
					return false;
				}
			}
			bool flag;
			try
			{
				if (sourceStartIndex == 0)
				{
					Marshal.Copy(source, destination, destinationStartIndex, bytesToCopy);
				}
				else
				{
					Marshal.Copy(NativeTools.OffsetIntPtr(source, sourceStartIndex), destination, destinationStartIndex, bytesToCopy);
				}
				flag = true;
			}
			catch
			{
				if (throwOnError)
				{
					throw;
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x06002CFE RID: 11518 RVA: 0x000308F6 File Offset: 0x0002EAF6
		public static bool FillMemory(IntPtr buffer, int length, byte value, bool throwOnError = true)
		{
			return NativeTools.FillMemory(buffer, 0, length, value, throwOnError);
		}

		// Token: 0x06002CFF RID: 11519 RVA: 0x000AD3F4 File Offset: 0x000AB5F4
		public static bool FillMemory(IntPtr buffer, int startIndex, int length, byte value, bool throwOnError = true)
		{
			if (throwOnError)
			{
				if (buffer == IntPtr.Zero)
				{
					throw new ArgumentNullException("buffer");
				}
				if (startIndex < 0)
				{
					throw new ArgumentOutOfRangeException("sourceStartIndex");
				}
				if (length <= 0)
				{
					throw new ArgumentOutOfRangeException("length");
				}
			}
			else
			{
				if (buffer == IntPtr.Zero)
				{
					return false;
				}
				if (startIndex < 0)
				{
					startIndex = 0;
				}
				if (length <= 0)
				{
					return false;
				}
			}
			int num = length;
			if (value != 0)
			{
				if (NativeTools.pGVuImykgPVKeXmggSOXFNAFATeY == null)
				{
					NativeTools.pGVuImykgPVKeXmggSOXFNAFATeY = new byte[8];
				}
				bool flag = false;
				if (num >= 8)
				{
					byte[] array = NativeTools.pGVuImykgPVKeXmggSOXFNAFATeY;
					long num2;
					lock (array)
					{
						for (int i = 0; i < 8; i++)
						{
							NativeTools.pGVuImykgPVKeXmggSOXFNAFATeY[i] = value;
						}
						flag = true;
						num2 = BitConverter.ToInt64(NativeTools.pGVuImykgPVKeXmggSOXFNAFATeY, 0);
					}
					int num3 = length / 8 * 8;
					for (int j = 0; j < num3; j += 8)
					{
						Marshal.WriteInt64(buffer, j + startIndex, num2);
					}
					num %= 8;
				}
				if (num >= 4)
				{
					byte[] array = NativeTools.pGVuImykgPVKeXmggSOXFNAFATeY;
					int num4;
					lock (array)
					{
						if (!flag)
						{
							for (int k = 0; k < 4; k++)
							{
								NativeTools.pGVuImykgPVKeXmggSOXFNAFATeY[k] = value;
							}
							flag = true;
						}
						num4 = BitConverter.ToInt32(NativeTools.pGVuImykgPVKeXmggSOXFNAFATeY, 0);
					}
					int num5 = length / 4 * 4;
					for (int l = length - num; l < num5; l += 4)
					{
						Marshal.WriteInt32(buffer, l + startIndex, num4);
					}
					num %= 4;
				}
				if (num >= 2)
				{
					byte[] array = NativeTools.pGVuImykgPVKeXmggSOXFNAFATeY;
					short num6;
					lock (array)
					{
						if (!flag)
						{
							for (int m = 0; m < 2; m++)
							{
								NativeTools.pGVuImykgPVKeXmggSOXFNAFATeY[m] = value;
							}
							flag = true;
						}
						num6 = BitConverter.ToInt16(NativeTools.pGVuImykgPVKeXmggSOXFNAFATeY, 0);
					}
					int num7 = length / 2 * 2;
					for (int n = length - num; n < num7; n += 2)
					{
						Marshal.WriteInt16(buffer, n + startIndex, num6);
					}
					num %= 2;
				}
			}
			else
			{
				if (num >= 8)
				{
					int num8 = length / 8 * 8;
					for (int num9 = 0; num9 < num8; num9 += 8)
					{
						Marshal.WriteInt64(buffer, num9 + startIndex, 0L);
					}
					num %= 8;
				}
				if (num >= 4)
				{
					int num10 = length / 4 * 4;
					for (int num11 = length - num; num11 < num10; num11 += 4)
					{
						Marshal.WriteInt32(buffer, num11 + startIndex, 0);
					}
					num %= 4;
				}
				if (num >= 2)
				{
					int num12 = length / 2 * 2;
					for (int num13 = length - num; num13 < num12; num13 += 2)
					{
						Marshal.WriteInt16(buffer, num13 + startIndex, 0);
					}
					num %= 2;
				}
			}
			for (int num14 = length - num; num14 < length; num14++)
			{
				Marshal.WriteByte(buffer, num14 + startIndex, value);
			}
			return true;
		}

		// Token: 0x06002D00 RID: 11520 RVA: 0x00030902 File Offset: 0x0002EB02
		public static bool FillMemory(byte[] buffer, int length, byte value, bool throwOnError = true)
		{
			return NativeTools.FillMemory(buffer, 0, length, value, throwOnError);
		}

		// Token: 0x06002D01 RID: 11521 RVA: 0x000AD694 File Offset: 0x000AB894
		public static bool FillMemory(byte[] buffer, int startIndex, int length, byte value, bool throwOnError = true)
		{
			if (throwOnError)
			{
				if (buffer == null)
				{
					throw new ArgumentNullException("buffer");
				}
				if (startIndex < 0 || startIndex >= buffer.Length)
				{
					throw new ArgumentOutOfRangeException("startIndex");
				}
				if (length < 0 || length + startIndex > buffer.Length)
				{
					throw new ArgumentOutOfRangeException("length");
				}
			}
			else
			{
				if (buffer == null)
				{
					return false;
				}
				if (startIndex < 0 || startIndex >= buffer.Length)
				{
					return false;
				}
				if (length < 0 || length + startIndex > buffer.Length)
				{
					return false;
				}
			}
			bool flag2;
			try
			{
				bool flag;
				lock (buffer)
				{
					GCHandle gchandle = GCHandle.Alloc(buffer, 3);
					flag = NativeTools.FillMemory(gchandle.AddrOfPinnedObject(), startIndex, length, value, throwOnError);
					gchandle.Free();
				}
				flag2 = flag;
			}
			catch
			{
				if (throwOnError)
				{
					throw;
				}
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x06002D02 RID: 11522 RVA: 0x000AD760 File Offset: 0x000AB960
		public static void ZeroFillMemory(IntPtr buffer, int length)
		{
			if (buffer == IntPtr.Zero)
			{
				throw new ArgumentNullException("buffer");
			}
			if (length < 0)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			int num = length;
			if (num >= 8)
			{
				int num2 = length / 8 * 8;
				for (int i = 0; i < num2; i += 8)
				{
					Marshal.WriteInt64(buffer, i, 0L);
				}
				num %= 8;
			}
			if (num >= 4)
			{
				int num3 = length / 4 * 4;
				for (int j = length - num; j < num3; j += 4)
				{
					Marshal.WriteInt32(buffer, j, 0);
				}
				num %= 4;
			}
			if (num >= 2)
			{
				int num4 = length / 2 * 2;
				for (int k = length - num; k < num4; k += 2)
				{
					Marshal.WriteInt16(buffer, k, 0);
				}
				num %= 2;
			}
			for (int l = length - num; l < length; l++)
			{
				Marshal.WriteByte(buffer, l, 0);
			}
		}

		// Token: 0x06002D03 RID: 11523 RVA: 0x000AD828 File Offset: 0x000ABA28
		public static string DumpToString(IntPtr buffer, int length, string stringFormat = "x2")
		{
			if (buffer == IntPtr.Zero)
			{
				return "Invalid buffer!";
			}
			string text;
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < length; i++)
				{
					stringBuilder.Append(Marshal.ReadByte(buffer, i).ToString(stringFormat));
					if (i < length - 1)
					{
						stringBuilder.Append(", ");
					}
				}
				text = stringBuilder.ToString();
			}
			catch
			{
				text = "Exception!";
			}
			return text;
		}

		// Token: 0x06002D04 RID: 11524 RVA: 0x000AD8A8 File Offset: 0x000ABAA8
		public static void FreeHGlobalSafe(ref IntPtr pointer)
		{
			if (pointer == IntPtr.Zero)
			{
				return;
			}
			try
			{
				Marshal.FreeHGlobal(pointer);
			}
			catch
			{
			}
			pointer = IntPtr.Zero;
		}

		// Token: 0x04001A9D RID: 6813
		private static byte[] pGVuImykgPVKeXmggSOXFNAFATeY;
	}
}
