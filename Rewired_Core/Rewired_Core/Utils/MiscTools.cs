using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Rewired.Utils.Interfaces;

namespace Rewired.Utils
{
	// Token: 0x0200045E RID: 1118
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal static class MiscTools
	{
		// Token: 0x06002CE0 RID: 11488 RVA: 0x000306E7 File Offset: 0x0002E8E7
		public static object Clone(object obj)
		{
			if (!(obj is ICloneable))
			{
				return null;
			}
			return (obj as ICloneable).Clone();
		}

		// Token: 0x06002CE1 RID: 11489 RVA: 0x000ACCD4 File Offset: 0x000AAED4
		public static T Clone<T>(T obj) where T : class, ICloneable
		{
			if (obj == null)
			{
				return default(T);
			}
			return obj.Clone() as T;
		}

		// Token: 0x06002CE2 RID: 11490 RVA: 0x000ACD08 File Offset: 0x000AAF08
		public static T DeepClone<T>(T obj) where T : class, IDeepCloneable
		{
			if (obj == null)
			{
				return default(T);
			}
			return obj.DeepClone() as T;
		}

		// Token: 0x06002CE3 RID: 11491 RVA: 0x000306FE File Offset: 0x0002E8FE
		public static T DeepClone<T>(T obj, bool createIfNull) where T : class, IDeepCloneable, new()
		{
			if (obj == null)
			{
				return new T();
			}
			return obj.DeepClone() as T;
		}

		// Token: 0x06002CE4 RID: 11492 RVA: 0x000ACD3C File Offset: 0x000AAF3C
		public static T[] DeepClone<T>(T[] obj) where T : class, IDeepCloneable
		{
			if (obj == null)
			{
				return null;
			}
			T[] array = new T[obj.Length];
			for (int i = 0; i < obj.Length; i++)
			{
				array[i] = MiscTools.DeepClone<T>(obj[i]);
			}
			return array;
		}

		// Token: 0x06002CE5 RID: 11493 RVA: 0x000ACD7C File Offset: 0x000AAF7C
		public static List<T> DeepClone<T>(List<T> obj) where T : class, IDeepCloneable
		{
			if (obj == null)
			{
				return null;
			}
			List<T> list = new List<T>(obj.Count);
			for (int i = 0; i < obj.Count; i++)
			{
				list.Add(MiscTools.DeepClone<T>(obj[i]));
			}
			return list;
		}

		// Token: 0x06002CE6 RID: 11494 RVA: 0x000ACDC0 File Offset: 0x000AAFC0
		public static Dictionary<TKey, TValue> DeepClone<TKey, TValue>(Dictionary<TKey, TValue> dictionary) where TValue : class, IDeepCloneable
		{
			if (dictionary == null)
			{
				return null;
			}
			Dictionary<TKey, TValue> dictionary2 = new Dictionary<TKey, TValue>();
			foreach (KeyValuePair<TKey, TValue> keyValuePair in dictionary)
			{
				dictionary2.Add(keyValuePair.Key, MiscTools.DeepClone<TValue>(keyValuePair.Value));
			}
			return dictionary2;
		}

		// Token: 0x06002CE7 RID: 11495 RVA: 0x000ACE2C File Offset: 0x000AB02C
		public static Guid CreateGuidHashSHA256(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return Guid.Empty;
			}
			Array array = new SHA256Managed().ComputeHash(Encoding.UTF8.GetBytes(text));
			byte[] array2 = new byte[16];
			Array.Copy(array, array2, 16);
			return new Guid(array2);
		}

		// Token: 0x06002CE8 RID: 11496 RVA: 0x000ACE74 File Offset: 0x000AB074
		public static Guid CreateGuidHashSHA1(string text)
		{
			Guid guid;
			using (SHA1 sha = SHA1.Create())
			{
				Array array = sha.ComputeHash(Encoding.UTF8.GetBytes(text));
				byte[] array2 = new byte[16];
				Array.Copy(array, array2, 16);
				guid = new Guid(array2);
			}
			return guid;
		}

		// Token: 0x06002CE9 RID: 11497 RVA: 0x000ACECC File Offset: 0x000AB0CC
		public static Guid CreateHIDProductGuid(int vendorId, int productId)
		{
			return new Guid(((ushort)productId).ToString("x4") + ((ushort)vendorId).ToString("x4") + "-0000-0000-0000-504944564944");
		}

		// Token: 0x06002CEA RID: 11498 RVA: 0x00030723 File Offset: 0x0002E923
		public static uint Tick(uint counter)
		{
			if (counter == MiscTools.nMcGKvDZDbKbphGisUiQYGgGEFlIA)
			{
				counter = MiscTools.VdjaPmfHgGplaYAqtZrAGONzFqoY;
			}
			else
			{
				counter += 1U;
			}
			return counter;
		}

		// Token: 0x06002CEB RID: 11499 RVA: 0x0003073C File Offset: 0x0002E93C
		public static int Tick(int counter)
		{
			if (counter == MiscTools.HtdHOwZhWwfYmtvMZtDJrpSLBlPX)
			{
				counter = MiscTools.ZrrfFHpnsbRNRPCZkONQneijvWQL;
			}
			else
			{
				counter++;
			}
			return counter;
		}

		// Token: 0x06002CEC RID: 11500 RVA: 0x00030755 File Offset: 0x0002E955
		public static uint TickPrev(uint counter)
		{
			if (counter == MiscTools.VdjaPmfHgGplaYAqtZrAGONzFqoY)
			{
				counter = MiscTools.nMcGKvDZDbKbphGisUiQYGgGEFlIA;
			}
			else
			{
				counter -= 1U;
			}
			return counter;
		}

		// Token: 0x06002CED RID: 11501 RVA: 0x0003076E File Offset: 0x0002E96E
		public static int TickPrev(int counter)
		{
			if (counter <= MiscTools.xTxRRozGZNFOOinNhWXoaIYiSieX)
			{
				return MiscTools.HtdHOwZhWwfYmtvMZtDJrpSLBlPX;
			}
			if (counter == MiscTools.ZrrfFHpnsbRNRPCZkONQneijvWQL)
			{
				counter = MiscTools.HtdHOwZhWwfYmtvMZtDJrpSLBlPX;
			}
			else
			{
				counter--;
			}
			return counter;
		}

		// Token: 0x06002CEE RID: 11502 RVA: 0x00030795 File Offset: 0x0002E995
		public static bool IsTickValid(uint tick)
		{
			return tick != MiscTools.OLJXvJpccGHtJIqJRZNcKDiGGCSq;
		}

		// Token: 0x06002CEF RID: 11503 RVA: 0x000307A2 File Offset: 0x0002E9A2
		public static bool IsTickValid(int tick)
		{
			return tick > MiscTools.xTxRRozGZNFOOinNhWXoaIYiSieX;
		}

		// Token: 0x06002CF0 RID: 11504 RVA: 0x000307AC File Offset: 0x0002E9AC
		public static bool IsTickNewer(uint tick1, uint tick2)
		{
			if (tick1 == tick2)
			{
				return false;
			}
			if (tick1 == MiscTools.OLJXvJpccGHtJIqJRZNcKDiGGCSq)
			{
				return false;
			}
			if (tick2 == MiscTools.OLJXvJpccGHtJIqJRZNcKDiGGCSq)
			{
				return true;
			}
			if (tick1 < tick2)
			{
				if (tick2 - tick1 < 2147483648U)
				{
					return false;
				}
			}
			else if (tick1 > tick2 && tick1 - tick2 > 2147483648U)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06002CF1 RID: 11505 RVA: 0x000307E9 File Offset: 0x0002E9E9
		public static bool IsTickNewer(int tick1, int tick2)
		{
			if (tick1 == tick2)
			{
				return false;
			}
			if (tick1 <= MiscTools.xTxRRozGZNFOOinNhWXoaIYiSieX)
			{
				return false;
			}
			if (tick2 <= MiscTools.xTxRRozGZNFOOinNhWXoaIYiSieX)
			{
				return true;
			}
			if (tick1 < tick2)
			{
				if (tick2 - tick1 < 1073741823)
				{
					return false;
				}
			}
			else if (tick1 > tick2 && tick1 - tick2 > 1073741823)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06002CF2 RID: 11506 RVA: 0x00030826 File Offset: 0x0002EA26
		public static bool IsTickNewerOrEqualTo(uint tick1, uint tick2)
		{
			if (tick1 == tick2)
			{
				return true;
			}
			if (tick1 == MiscTools.OLJXvJpccGHtJIqJRZNcKDiGGCSq)
			{
				return false;
			}
			if (tick2 == MiscTools.OLJXvJpccGHtJIqJRZNcKDiGGCSq)
			{
				return true;
			}
			if (tick1 < tick2)
			{
				if (tick2 - tick1 < 2147483648U)
				{
					return false;
				}
			}
			else if (tick1 > tick2 && tick1 - tick2 > 2147483648U)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06002CF3 RID: 11507 RVA: 0x00030863 File Offset: 0x0002EA63
		public static bool IsTickNewerOrEqualTo(int tick1, int tick2)
		{
			if (tick1 == tick2)
			{
				return true;
			}
			if (tick1 <= MiscTools.xTxRRozGZNFOOinNhWXoaIYiSieX)
			{
				return false;
			}
			if (tick2 <= MiscTools.xTxRRozGZNFOOinNhWXoaIYiSieX)
			{
				return true;
			}
			if (tick1 < tick2)
			{
				if (tick2 - tick1 < 1073741823)
				{
					return false;
				}
			}
			else if (tick1 > tick2 && tick1 - tick2 > 1073741823)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06002CF4 RID: 11508 RVA: 0x000ACF08 File Offset: 0x000AB108
		public static long TickDifference(uint tick1, uint tick2)
		{
			if (tick1 == tick2)
			{
				return 0L;
			}
			if (tick1 == MiscTools.OLJXvJpccGHtJIqJRZNcKDiGGCSq)
			{
				return 0L;
			}
			if (tick2 == MiscTools.OLJXvJpccGHtJIqJRZNcKDiGGCSq)
			{
				return 0L;
			}
			uint num;
			uint num2;
			if (tick1 < tick2)
			{
				num = tick2;
				num2 = tick1;
			}
			else
			{
				num = tick1;
				num2 = tick2;
			}
			if (num - num2 < 2147483648U)
			{
				return (long)((ulong)tick1 - (ulong)tick2);
			}
			uint num3 = MiscTools.nMcGKvDZDbKbphGisUiQYGgGEFlIA - num + num2;
			uint vdjaPmfHgGplaYAqtZrAGONzFqoY = MiscTools.VdjaPmfHgGplaYAqtZrAGONzFqoY;
			uint num4 = num3 - vdjaPmfHgGplaYAqtZrAGONzFqoY;
			if (tick1 >= tick2)
			{
				return (long)(-(long)((ulong)num4));
			}
			return (long)((ulong)num4);
		}

		// Token: 0x06002CF5 RID: 11509 RVA: 0x000ACF6C File Offset: 0x000AB16C
		public static int TickDifference(int tick1, int tick2)
		{
			if (tick1 == tick2)
			{
				return 0;
			}
			if (tick1 <= MiscTools.xTxRRozGZNFOOinNhWXoaIYiSieX)
			{
				return 0;
			}
			if (tick2 <= MiscTools.xTxRRozGZNFOOinNhWXoaIYiSieX)
			{
				return 0;
			}
			int num;
			int num2;
			if (tick1 < tick2)
			{
				num = tick2;
				num2 = tick1;
			}
			else
			{
				num = tick1;
				num2 = tick2;
			}
			if (num - num2 < 1073741823)
			{
				return tick1 - tick2;
			}
			int num3 = MiscTools.HtdHOwZhWwfYmtvMZtDJrpSLBlPX - num + num2;
			int zrrfFHpnsbRNRPCZkONQneijvWQL = MiscTools.ZrrfFHpnsbRNRPCZkONQneijvWQL;
			int num4 = num3 - zrrfFHpnsbRNRPCZkONQneijvWQL;
			if (tick1 >= tick2)
			{
				return -num4;
			}
			return num4;
		}

		// Token: 0x06002CF6 RID: 11510 RVA: 0x000ACFCC File Offset: 0x000AB1CC
		public static void Swap<T>(ref T a, ref T b)
		{
			T t = a;
			a = b;
			b = t;
		}

		// Token: 0x06002CF7 RID: 11511 RVA: 0x000ACFF4 File Offset: 0x000AB1F4
		public static long ToLongUnchecked(object value)
		{
			if (value is int)
			{
				return (long)((int)value);
			}
			if (value is uint)
			{
				return (long)((ulong)((uint)value));
			}
			if (value is byte)
			{
				return (long)((ulong)((byte)value));
			}
			if (value is sbyte)
			{
				return (long)((sbyte)value);
			}
			if (value is short)
			{
				return (long)((short)value);
			}
			if (value is ushort)
			{
				return (long)((ulong)((ushort)value));
			}
			if (value is long)
			{
				return (long)value;
			}
			if (value is ulong)
			{
				return (long)((ulong)value);
			}
			if (value is float)
			{
				return (long)((float)value);
			}
			if (value is double)
			{
				return (long)((double)value);
			}
			if (value is decimal)
			{
				return (long)((decimal)value);
			}
			throw new ArgumentException("value must be an integral type (excluding char).");
		}

		// Token: 0x06002CF8 RID: 11512 RVA: 0x000AD0C0 File Offset: 0x000AB2C0
		public static bool IsValidGuid(string guid)
		{
			bool flag;
			try
			{
				new Guid(guid);
				flag = true;
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x04001A97 RID: 6807
		private static uint OLJXvJpccGHtJIqJRZNcKDiGGCSq = 0U;

		// Token: 0x04001A98 RID: 6808
		private static uint VdjaPmfHgGplaYAqtZrAGONzFqoY = 1U;

		// Token: 0x04001A99 RID: 6809
		private static uint nMcGKvDZDbKbphGisUiQYGgGEFlIA = uint.MaxValue;

		// Token: 0x04001A9A RID: 6810
		private static int ZrrfFHpnsbRNRPCZkONQneijvWQL = 0;

		// Token: 0x04001A9B RID: 6811
		private static int HtdHOwZhWwfYmtvMZtDJrpSLBlPX = int.MaxValue;

		// Token: 0x04001A9C RID: 6812
		private static int xTxRRozGZNFOOinNhWXoaIYiSieX = -1;
	}
}
