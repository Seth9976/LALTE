using System;

namespace FIMSpace
{
	// Token: 0x02000201 RID: 513
	public static class FStringMethods
	{
		// Token: 0x06000F34 RID: 3892 RVA: 0x00027EB8 File Offset: 0x000260B8
		public static string IntToString(this int value, int signs)
		{
			string text = value.ToString();
			int num = signs - text.Length;
			if (num > 0)
			{
				string text2 = "0";
				for (int i = 1; i < num; i++)
				{
					text2 += 0.ToString();
				}
				text = text2 + text;
			}
			return text;
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x00027F08 File Offset: 0x00026108
		public static string CapitalizeOnlyFirstLetter(this string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return text;
			}
			return text[0].ToString().ToUpper() + ((text.Length > 1) ? text.Substring(1) : "");
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x00027F50 File Offset: 0x00026150
		public static string CapitalizeFirstLetter(this string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return text;
			}
			return text[0].ToString().ToUpper() + text.Substring(1);
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x00027F87 File Offset: 0x00026187
		public static string ReplaceSpacesWithUnderline(this string text)
		{
			if (text.Contains(" "))
			{
				text = text.Replace(" ", "_");
			}
			return text;
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x00027FAC File Offset: 0x000261AC
		public static string GetEndOfStringFromSeparator(this string source, char[] separators, int which = 1, bool fromEnd = false)
		{
			bool flag = false;
			int num = 0;
			int num2 = 0;
			int i;
			for (i = source.Length - 1; i >= 0; i--)
			{
				num2++;
				for (int j = 0; j < separators.Length; j++)
				{
					if (source[i] == separators[j])
					{
						num++;
						if (num == which)
						{
							i++;
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					break;
				}
			}
			if (!flag)
			{
				return "";
			}
			if (!fromEnd)
			{
				return source.Substring(0, source.Length - num2);
			}
			return source.Substring(i, source.Length - i);
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x00028038 File Offset: 0x00026238
		public static string GetEndOfStringFromStringSeparator(this string source, string[] separators, int which = 1, bool rest = false)
		{
			bool flag = false;
			int num = 0;
			int num2 = 0;
			int i;
			for (i = 0; i < source.Length; i++)
			{
				num2++;
				int num3 = 0;
				while (num3 < separators.Length && i + separators[num3].Length <= source.Length)
				{
					if (source.Substring(i, separators[num3].Length) == separators[num3])
					{
						num++;
						if (num == which)
						{
							i++;
							i += separators[num3].Length - 1;
							flag = true;
							break;
						}
					}
					num3++;
				}
				if (flag)
				{
					break;
				}
			}
			if (!flag)
			{
				return "";
			}
			if (rest)
			{
				return source.Substring(0, source.Length - num2);
			}
			return source.Substring(i, source.Length - i);
		}
	}
}
