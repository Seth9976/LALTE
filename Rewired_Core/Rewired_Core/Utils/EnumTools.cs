using System;

namespace Rewired.Utils
{
	// Token: 0x02000459 RID: 1113
	public static class EnumTools
	{
		// Token: 0x06002C1E RID: 11294 RVA: 0x000AB418 File Offset: 0x000A9618
		public static string GetName<TEnum>(TEnum value) where TEnum : struct, IFormattable, IComparable
		{
			string text;
			try
			{
				text = Enum.GetName(typeof(TEnum), value);
			}
			catch
			{
				text = null;
			}
			return text;
		}

		// Token: 0x06002C1F RID: 11295 RVA: 0x000AB454 File Offset: 0x000A9654
		public static bool ConvertByName<TEnumFrom, TEnumTo>(TEnumFrom convertFrom, out TEnumTo value) where TEnumFrom : struct, IComparable, IFormattable where TEnumTo : struct, IComparable, IFormattable
		{
			if (!ReflectionTools.IsEnum(typeof(TEnumFrom)))
			{
				throw new ArgumentException("TEnumFrom must be an enumerated type.");
			}
			if (!ReflectionTools.IsEnum(typeof(TEnumTo)))
			{
				throw new ArgumentException("TEnumTo must be an enumerated type.");
			}
			string[] names = Enum.GetNames(typeof(TEnumTo));
			int num = Array.IndexOf<string>(names, convertFrom.ToString());
			if (num < 0)
			{
				value = default(TEnumTo);
				return false;
			}
			value = (TEnumTo)((object)Enum.Parse(typeof(TEnumTo), names[num]));
			return true;
		}

		// Token: 0x06002C20 RID: 11296 RVA: 0x0002FFA1 File Offset: 0x0002E1A1
		public static int[] GetIntValues(Type enumType)
		{
			return ArrayTools.ConvertToIntArray(Enum.GetValues(enumType));
		}

		// Token: 0x06002C21 RID: 11297 RVA: 0x0002FFAE File Offset: 0x0002E1AE
		public static bool IsEnum(Type type)
		{
			return ReflectionTools.IsEnum(type);
		}

		// Token: 0x06002C22 RID: 11298 RVA: 0x0002FFB6 File Offset: 0x0002E1B6
		public static Type GetUnderlyingType(Type type)
		{
			return ReflectionTools.GetUnderlyingEnumType(type);
		}

		// Token: 0x06002C23 RID: 11299 RVA: 0x000AB4E8 File Offset: 0x000A96E8
		public static bool IsValidUnderlyingType(Type underlyingType)
		{
			return underlyingType == typeof(int) || underlyingType == typeof(uint) || underlyingType == typeof(byte) || underlyingType == typeof(sbyte) || underlyingType == typeof(short) || underlyingType == typeof(ushort) || underlyingType == typeof(long) || underlyingType == typeof(ulong);
		}
	}
}
