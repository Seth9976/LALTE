using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x0200005D RID: 93
public class SGEastAsianTextProcessing
{
	// Token: 0x060003B8 RID: 952 RVA: 0x00017238 File Offset: 0x00015438
	private static bool EAInsertZeroSpaceAfter(char c)
	{
		return (c >= 'ᄀ' && c <= 'ᇿ') || (c >= '⺀' && c <= '\u2eff') || (c >= '\u3000' && c <= '〿') || (c >= '\u3040' && c <= 'ゟ') || (c >= '゠' && c <= 'ヿ') || (c >= '\u3130' && c <= '\u318f') || (c >= '㈀' && c <= '㋿') || (c >= '㌀' && c <= '㌀') || (c >= '㐀' && c <= '䶵') || (c >= '一' && c <= '鿿') || (c >= '豈' && c <= '\ufaff');
	}

	// Token: 0x060003B9 RID: 953 RVA: 0x0001730C File Offset: 0x0001550C
	private static StringBuilder GetStringBuilder(int nCapacity)
	{
		StringBuilder stringBuilder = null;
		List<StringBuilder> list = SGEastAsianTextProcessing.l_hStringBuilders;
		lock (list)
		{
			int count = SGEastAsianTextProcessing.l_hStringBuilders.Count;
			if (count > 0)
			{
				stringBuilder = SGEastAsianTextProcessing.l_hStringBuilders[count - 1];
				SGEastAsianTextProcessing.l_hStringBuilders.RemoveAt(count - 1);
			}
		}
		if (stringBuilder == null)
		{
			stringBuilder = new StringBuilder(Mathf.Max(nCapacity, 1024));
		}
		if (stringBuilder.Capacity < nCapacity)
		{
			stringBuilder.Capacity = nCapacity;
		}
		return stringBuilder;
	}

	// Token: 0x060003BA RID: 954 RVA: 0x00017398 File Offset: 0x00015598
	private static void ReturnStringBuilder(StringBuilder hStringBuilder)
	{
		hStringBuilder.Clear();
		List<StringBuilder> list = SGEastAsianTextProcessing.l_hStringBuilders;
		lock (list)
		{
			SGEastAsianTextProcessing.l_hStringBuilders.Add(hStringBuilder);
		}
	}

	// Token: 0x060003BB RID: 955 RVA: 0x000173E4 File Offset: 0x000155E4
	private static string CommonEastAsianProcessing(string sString, string sNoLineStart, string sNoLineEnd, string sNoSplit)
	{
		StringBuilder stringBuilder = SGEastAsianTextProcessing.GetStringBuilder(sString.Length);
		stringBuilder.Append(sString);
		int num = stringBuilder.Length;
		int i = 0;
		while (i < num)
		{
			int num2 = i;
			char c = stringBuilder[num2];
			char c2 = '\0';
			bool flag = SGEastAsianTextProcessing.EAInsertZeroSpaceAfter(c);
			bool flag2 = false;
			bool flag3 = num2 == num - 1;
			if (!flag3)
			{
				c2 = stringBuilder[num2 + 1];
			}
			if (flag && !flag3 && sNoLineEnd.IndexOf(c) == -1 && sNoSplit.IndexOf(c) == -1 && sNoSplit.IndexOf(c2) == -1 && !SGTextProcessing.IsSpace(c2) && c2 != '\n')
			{
				bool flag4 = false;
				if (c2 == '\\' && num2 + 2 < num)
				{
					flag4 = stringBuilder[num2 + 2] == 'n';
				}
				if (!flag4)
				{
					stringBuilder.Insert(i + 1, '\u200b');
					i += 2;
					num++;
					flag2 = true;
				}
			}
			if (sNoLineStart.IndexOf(c) != -1)
			{
				for (int j = num2 - 1; j >= 0; j--)
				{
					char c3 = stringBuilder[j];
					if (c3 == '\u200b')
					{
						stringBuilder.Remove(j, 1);
						num--;
						i--;
					}
					else
					{
						if (c3 != '>')
						{
							break;
						}
						int num3 = -1;
						int k = 0;
						int num4 = SGEastAsianTextProcessing.l_hIgnoreTagsInProcessing.Length;
						while (k < num4)
						{
							string text = SGEastAsianTextProcessing.l_hIgnoreTagsInProcessing[k];
							int length = text.Length;
							int num5 = j - length + 1;
							if (num5 >= 0 && stringBuilder[num5] == '<')
							{
								num5++;
								bool flag5 = true;
								int l = 1;
								while (l < length - 1)
								{
									if (text[l] != stringBuilder[num5])
									{
										flag5 = false;
										break;
									}
									l++;
									num5++;
								}
								if (flag5)
								{
									num3 = length;
								}
							}
							k++;
						}
						if (num3 == -1)
						{
							break;
						}
						j -= num3 - 1;
					}
				}
			}
			if (!flag2)
			{
				i++;
			}
		}
		string text2 = stringBuilder.ToString();
		SGEastAsianTextProcessing.ReturnStringBuilder(stringBuilder);
		return text2;
	}

	// Token: 0x0400056E RID: 1390
	private static string[] l_hIgnoreTagsInProcessing = new string[]
	{
		"</b>", "</i>", "</censor>", "</underline>", "</strike>", "</background>", "</unselected>", "</selected>", "<pause>", "<cursor>",
		"</dnt>"
	};

	// Token: 0x0400056F RID: 1391
	private static List<StringBuilder> l_hStringBuilders = new List<StringBuilder>();

	// Token: 0x0200023C RID: 572
	public static class Japanese
	{
		// Token: 0x06001B65 RID: 7013 RVA: 0x000E299A File Offset: 0x000E0B9A
		public static string Process(string sString)
		{
			return SGEastAsianTextProcessing.CommonEastAsianProcessing(sString, SGEastAsianTextProcessing.Japanese.l_sNoLineStart, SGEastAsianTextProcessing.Japanese.l_sNoLineEnd, SGEastAsianTextProcessing.Japanese.l_sNoSplit);
		}

		// Token: 0x040020EB RID: 8427
		private static readonly string l_sNoLineStart = ")]〕〉》」』】〙〗〟'\"｠»ヽヾーァィゥェォッャュョヮヵヶぁぃぅぇぉっゃゅょゎゕゖㇰㇱㇲㇳㇴㇵㇶㇷㇸㇹㇺㇻㇼㇽㇾㇿ々〻‐゠–〜？ ! ‼ ⁇ ⁈ ⁉・、:;,。.！．，―";

		// Token: 0x040020EC RID: 8428
		private static readonly string l_sNoLineEnd = "([｛〔〈《「『【〘〖〝'\"｟«—...‥〳〴〵";

		// Token: 0x040020ED RID: 8429
		private static readonly string l_sNoSplit = "—...‥〳〴〵”…";
	}

	// Token: 0x0200023D RID: 573
	public static class Korean
	{
		// Token: 0x06001B67 RID: 7015 RVA: 0x000E29D1 File Offset: 0x000E0BD1
		public static string Process(string sString)
		{
			return SGEastAsianTextProcessing.CommonEastAsianProcessing(sString, SGEastAsianTextProcessing.Korean.l_sNoLineStart, SGEastAsianTextProcessing.Korean.l_sNoLineEnd, SGEastAsianTextProcessing.Korean.l_sNoSplit);
		}

		// Token: 0x040020EE RID: 8430
		private static readonly string l_sNoLineStart = "!%),.:;?]}¢°'\"†‡℃〆〈《「『〕！％），．：；？］｝";

		// Token: 0x040020EF RID: 8431
		private static readonly string l_sNoLineEnd = "$([\\{£¥'\"々〇〉》」〔＄（［｛｠￥￦ #";

		// Token: 0x040020F0 RID: 8432
		private static readonly string l_sNoSplit = "”";
	}

	// Token: 0x0200023E RID: 574
	public static class SimplifiedChinese
	{
		// Token: 0x06001B69 RID: 7017 RVA: 0x000E2A08 File Offset: 0x000E0C08
		public static string Process(string sString)
		{
			return SGEastAsianTextProcessing.CommonEastAsianProcessing(sString, SGEastAsianTextProcessing.SimplifiedChinese.l_sNoLineStart, SGEastAsianTextProcessing.SimplifiedChinese.l_sNoLineEnd, SGEastAsianTextProcessing.SimplifiedChinese.l_sNoSplit);
		}

		// Token: 0x040020F1 RID: 8433
		private static readonly string l_sNoLineStart = "!%),.:;?]}¢°·'\"†‡›℃∶、。〃〆〕〗〞﹚﹜！＂％＇），．：；？！］｝～";

		// Token: 0x040020F2 RID: 8434
		private static readonly string l_sNoLineEnd = "$(£¥·'\"〈《「『【〔〖〝﹙﹛＄（．［｛￡￥";

		// Token: 0x040020F3 RID: 8435
		private static readonly string l_sNoSplit = "”";
	}

	// Token: 0x0200023F RID: 575
	public static class TraditionalChinese
	{
		// Token: 0x06001B6B RID: 7019 RVA: 0x000E2A3F File Offset: 0x000E0C3F
		public static string Process(string sString)
		{
			return SGEastAsianTextProcessing.CommonEastAsianProcessing(sString, SGEastAsianTextProcessing.TraditionalChinese.l_sNoLineStart, SGEastAsianTextProcessing.TraditionalChinese.l_sNoLineEnd, SGEastAsianTextProcessing.TraditionalChinese.l_sNoSplit);
		}

		// Token: 0x040020F4 RID: 8436
		private static readonly string l_sNoLineStart = "!),.:;?]}¢·–— '\"• 、。〆〞〕〉》」︰︱︲\ufe33﹐﹑﹒\ufe53﹔﹕﹖﹘﹚﹜！），．：；？︶︸︺︼︾﹀﹂﹗］｜｝､―";

		// Token: 0x040020F5 RID: 8437
		private static readonly string l_sNoLineEnd = "([{£¥'\"‵〈《「『〔〝\ufe34﹙﹛（｛︵︷︹︻︽︿﹁﹃\ufe4f";

		// Token: 0x040020F6 RID: 8438
		private static readonly string l_sNoSplit = "”";
	}
}
