using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Rewired.Utils
{
	// Token: 0x02000463 RID: 1123
	public static class StringTools
	{
		// Token: 0x06002D2D RID: 11565 RVA: 0x000AE760 File Offset: 0x000AC960
		public static string ToString(int[] inArray)
		{
			string text = "";
			for (int i = 0; i < inArray.Length; i++)
			{
				text += inArray[i].ToString();
				if (i < inArray.Length - 1)
				{
					text += ", ";
				}
			}
			return text;
		}

		// Token: 0x06002D2E RID: 11566 RVA: 0x000AE7AC File Offset: 0x000AC9AC
		public static string ToString(float[] inArray)
		{
			string text = "";
			for (int i = 0; i < inArray.Length; i++)
			{
				text += inArray[i].ToString();
				if (i < inArray.Length - 1)
				{
					text += ", ";
				}
			}
			return text;
		}

		// Token: 0x06002D2F RID: 11567 RVA: 0x000AE7F8 File Offset: 0x000AC9F8
		public static string ToString(string[] inArray)
		{
			string text = "";
			for (int i = 0; i < inArray.Length; i++)
			{
				text += inArray[i];
				if (i < inArray.Length - 1)
				{
					text += ", ";
				}
			}
			return text;
		}

		// Token: 0x06002D30 RID: 11568 RVA: 0x000AE838 File Offset: 0x000ACA38
		public static string ToString(bool[] inArray)
		{
			string text = "";
			for (int i = 0; i < inArray.Length; i++)
			{
				text += inArray[i].ToString();
				if (i < inArray.Length - 1)
				{
					text += ", ";
				}
			}
			return text;
		}

		// Token: 0x06002D31 RID: 11569 RVA: 0x000AE884 File Offset: 0x000ACA84
		public static string ToString(byte[] inArray)
		{
			string text = "";
			for (int i = 0; i < inArray.Length; i++)
			{
				text += inArray[i].ToString();
				if (i < inArray.Length - 1)
				{
					text += ", ";
				}
			}
			return text;
		}

		// Token: 0x06002D32 RID: 11570 RVA: 0x000AE8D0 File Offset: 0x000ACAD0
		public static string ToString(byte[] inArray, string stringOptions, int maxItemsPerLine = 0)
		{
			string text = "";
			for (int i = 0; i < inArray.Length; i++)
			{
				text += inArray[i].ToString(stringOptions);
				if (maxItemsPerLine > 0)
				{
					if ((i + 1) % maxItemsPerLine == 0)
					{
						text += "\n";
					}
					else if (i < inArray.Length - 1)
					{
						text += ", ";
					}
				}
				else if (i < inArray.Length - 1)
				{
					text += ", ";
				}
			}
			return text;
		}

		// Token: 0x06002D33 RID: 11571 RVA: 0x000AE94C File Offset: 0x000ACB4C
		public static string ToString(Vector3[] inArray)
		{
			string text = "";
			for (int i = 0; i < inArray.Length; i++)
			{
				string text2 = text;
				Vector3 vector = inArray[i];
				text = text2 + vector.ToString();
				if (i < inArray.Length - 1)
				{
					text += ", ";
				}
			}
			return text;
		}

		// Token: 0x06002D34 RID: 11572 RVA: 0x000AE9A0 File Offset: 0x000ACBA0
		public static string ToString(List<object> list)
		{
			string text = "";
			for (int i = 0; i < list.Count; i++)
			{
				string text2 = text;
				object obj = list[i];
				text = text2 + ((obj != null) ? obj.ToString() : null);
				if (i < list.Count - 1)
				{
					text += ", ";
				}
			}
			return text;
		}

		// Token: 0x06002D35 RID: 11573 RVA: 0x00030A38 File Offset: 0x0002EC38
		public static string ToString(Vector2 v)
		{
			return v.x.ToString() + ", " + v.y.ToString();
		}

		// Token: 0x06002D36 RID: 11574 RVA: 0x000AE9F8 File Offset: 0x000ACBF8
		public static string ToString(Vector3 v)
		{
			return string.Concat(new string[]
			{
				v.x.ToString(),
				", ",
				v.y.ToString(),
				", ",
				v.z.ToString()
			});
		}

		// Token: 0x06002D37 RID: 11575 RVA: 0x000AEA50 File Offset: 0x000ACC50
		public static string ToString<T>(T[] inArray)
		{
			string text = "";
			int num = inArray.Length - 1;
			for (int i = 0; i < inArray.Length; i++)
			{
				text += inArray[i].ToString();
				if (i < num)
				{
					text += ", ";
				}
			}
			return text;
		}

		// Token: 0x06002D38 RID: 11576 RVA: 0x000AEAA4 File Offset: 0x000ACCA4
		public static string ToString<T>(List<T> inList)
		{
			string text = "";
			int num = inList.Count - 1;
			for (int i = 0; i < inList.Count; i++)
			{
				string text2 = text;
				T t = inList[i];
				text = text2 + t.ToString();
				if (i < num)
				{
					text += ", ";
				}
			}
			return text;
		}

		// Token: 0x06002D39 RID: 11577 RVA: 0x000AEB00 File Offset: 0x000ACD00
		public static string[] Split(string str, string delimiter)
		{
			if (str == null)
			{
				return null;
			}
			return str.Split(new char[] { delimiter.get_Chars(0) });
		}

		// Token: 0x06002D3A RID: 11578 RVA: 0x000AEB2C File Offset: 0x000ACD2C
		public static string[] SplitAndTrim(string str, string delimiter)
		{
			if (str == null)
			{
				return null;
			}
			string[] array = StringTools.Split(str, delimiter);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i];
				array[i] = text.Trim();
			}
			return array;
		}

		// Token: 0x06002D3B RID: 11579 RVA: 0x00030A5C File Offset: 0x0002EC5C
		public static string DecodeNewlines(string s)
		{
			return s.Replace("\\r\\n", "\n");
		}

		// Token: 0x06002D3C RID: 11580 RVA: 0x00030A6E File Offset: 0x0002EC6E
		public static string EncodeNewlines(string s)
		{
			return s.Replace("\n", "\\r\\n");
		}

		// Token: 0x06002D3D RID: 11581 RVA: 0x000AEB64 File Offset: 0x000ACD64
		public static string ArrayToText(string[] sA)
		{
			string text = "";
			for (int i = 0; i < sA.Length; i++)
			{
				string text2 = sA[i];
				if (i != 0)
				{
					text += "\n";
				}
				text += text2;
			}
			return text;
		}

		// Token: 0x06002D3E RID: 11582 RVA: 0x00030A80 File Offset: 0x0002EC80
		public static string[] TextToArray(string s)
		{
			return s.Split(new char[] { "\n".get_Chars(0) });
		}

		// Token: 0x06002D3F RID: 11583 RVA: 0x00030A9C File Offset: 0x0002EC9C
		public static string StringToString(string s)
		{
			if (s == null)
			{
				return "";
			}
			return s;
		}

		// Token: 0x06002D40 RID: 11584 RVA: 0x000AEBA4 File Offset: 0x000ACDA4
		public static int StringToInt(string s)
		{
			int num;
			int.TryParse(s, ref num);
			return num;
		}

		// Token: 0x06002D41 RID: 11585 RVA: 0x000AEBBC File Offset: 0x000ACDBC
		public static float StringToFloat(string s)
		{
			float num;
			float.TryParse(s, 511, CultureInfo.InvariantCulture, ref num);
			return num;
		}

		// Token: 0x06002D42 RID: 11586 RVA: 0x000AEBE0 File Offset: 0x000ACDE0
		public static bool StringToBoolean(string s)
		{
			bool flag;
			bool.TryParse(s, ref flag);
			return flag;
		}

		// Token: 0x06002D43 RID: 11587 RVA: 0x00030AA8 File Offset: 0x0002ECA8
		public static KeyCode StringToKeyCode(string s)
		{
			return (KeyCode)Enum.Parse(typeof(KeyCode), s);
		}

		// Token: 0x06002D44 RID: 11588 RVA: 0x00030ABF File Offset: 0x0002ECBF
		public static Enum StringToEnum(string str, Type type)
		{
			return (Enum)Enum.Parse(type, str);
		}

		// Token: 0x06002D45 RID: 11589 RVA: 0x000AEBF8 File Offset: 0x000ACDF8
		public static string ToStringWithCount(string s)
		{
			if (s == "" || s == null)
			{
				return "0|";
			}
			s = s.Replace("|".get_Chars(0), "".get_Chars(0));
			if (s == "" || s == null)
			{
				return "0|";
			}
			s = s.Length.ToString() + "|" + s;
			return s;
		}

		// Token: 0x06002D46 RID: 11590 RVA: 0x00030ACD File Offset: 0x0002ECCD
		public static char[] StringToCharArray(string s)
		{
			if (s == null)
			{
				return null;
			}
			return s.ToCharArray();
		}

		// Token: 0x06002D47 RID: 11591 RVA: 0x00030ADA File Offset: 0x0002ECDA
		public static string CharArrayToString(char[] c)
		{
			if (c == null)
			{
				return null;
			}
			return new string(c);
		}

		// Token: 0x06002D48 RID: 11592 RVA: 0x000AEC6C File Offset: 0x000ACE6C
		public static string CSVEncode(string s)
		{
			if (s == null || s == "")
			{
				return ",";
			}
			s = s.Replace("\\", "\\\\");
			s = s.Replace(",", "\\,");
			return s + ",";
		}

		// Token: 0x06002D49 RID: 11593 RVA: 0x000AECC0 File Offset: 0x000ACEC0
		public static string CSVDecode(string s)
		{
			if (s == null || s == "")
			{
				return "";
			}
			char c = ",".get_Chars(0);
			char c2 = "\\".get_Chars(0);
			bool flag = false;
			string text = "";
			for (int i = 0; i < s.Length; i++)
			{
				bool flag2 = false;
				if (s.get_Chars(i) == c2)
				{
					if (flag)
					{
						flag2 = true;
					}
					flag = !flag;
				}
				else if (s.get_Chars(i) == c && flag)
				{
					flag2 = true;
					flag = false;
				}
				else
				{
					flag = false;
				}
				if (flag2)
				{
					text = text.Substring(0, text.Length - 1);
				}
				text += s.get_Chars(i).ToString();
			}
			return text;
		}

		// Token: 0x06002D4A RID: 11594 RVA: 0x000AED80 File Offset: 0x000ACF80
		public static string[] CSVToArray(string s)
		{
			if (s == null || s == "")
			{
				return null;
			}
			char c = ",".get_Chars(0);
			char c2 = "\\".get_Chars(0);
			List<object> list = new List<object>();
			string text = "";
			bool flag = false;
			bool flag2 = false;
			for (int i = 0; i < s.Length; i++)
			{
				if (s.get_Chars(i) == c2)
				{
					flag = !flag;
				}
				else
				{
					if (s.get_Chars(i) == c && !flag)
					{
						flag2 = true;
					}
					flag = false;
				}
				if (!flag2)
				{
					text += s.get_Chars(i).ToString();
				}
				else
				{
					text = StringTools.CSVDecode(text);
					list.Add(text);
					text = "";
					flag2 = false;
				}
			}
			string[] array = new string[list.Count];
			for (int j = 0; j < list.Count; j++)
			{
				array[j] = (string)list[j];
			}
			return array;
		}

		// Token: 0x06002D4B RID: 11595 RVA: 0x000AEE74 File Offset: 0x000AD074
		public static bool TryParseEnum<TEnum>(string value, out TEnum enumeration)
		{
			enumeration = default(TEnum);
			if (string.IsNullOrEmpty(value))
			{
				return false;
			}
			Type typeFromHandle = typeof(TEnum);
			try
			{
				enumeration = (TEnum)((object)Enum.Parse(typeFromHandle, value, true));
			}
			catch (ArgumentException)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06002D4C RID: 11596 RVA: 0x00030AE7 File Offset: 0x0002ECE7
		public static string TimeToString(int seconds)
		{
			return StringTools.TimeToString((float)seconds);
		}

		// Token: 0x06002D4D RID: 11597 RVA: 0x000AEECC File Offset: 0x000AD0CC
		public static string TimeToString(float seconds)
		{
			if (seconds == 0f)
			{
				return seconds.ToString() + " seconds";
			}
			float num = MathTools.Abs(seconds);
			int num2 = MathTools.FloorToInt(num / 3600f);
			float num3 = num - (float)(num2 * 3600);
			int num4 = MathTools.FloorToInt(num3 / 60f);
			float num5 = num3 - (float)(num4 * 60);
			string text = "";
			if (num2 > 0)
			{
				text = text + num2.ToString() + " h";
			}
			if (num4 > 0)
			{
				if (text != "")
				{
					text += ", ";
				}
				text = text + num4.ToString() + " m";
			}
			if (num5 > 0f)
			{
				if (text != "")
				{
					text += ", ";
				}
				text = text + num5.ToString() + " s";
			}
			return text;
		}

		// Token: 0x06002D4F RID: 11599 RVA: 0x000AEFA8 File Offset: 0x000AD1A8
		public static string CleanUpFileName(string name)
		{
			name = name.Trim();
			string text = "[ ~`,:;'\\.\\$\\^\\{\\}\\[\\]\\(\\|\\)\\*\\+\\?\\\\" + StringTools.rezQBzXnaKnKMxDSvimcLqXIDXKm + "]";
			name = Regex.Replace(name, text, "_");
			return name;
		}

		// Token: 0x06002D50 RID: 11600 RVA: 0x000AEFE4 File Offset: 0x000AD1E4
		public static string StripTrailingNumbers(string name)
		{
			int num;
			return StringTools.StripTrailingNumbers(name, out num);
		}

		// Token: 0x06002D51 RID: 11601 RVA: 0x000AEFFC File Offset: 0x000AD1FC
		public static string StripTrailingNumbers(string name, out int number)
		{
			Match match = Regex.Match(name, "[0-9]+$");
			if (!match.Success)
			{
				number = -1;
				return name;
			}
			if (!int.TryParse(match.Value, ref number))
			{
				throw new Exception("Could not parse string to Int32! " + match.Value);
			}
			int index = match.Index;
			if (index == 0)
			{
				return "";
			}
			return name.Substring(0, index);
		}

		// Token: 0x06002D52 RID: 11602 RVA: 0x00030B06 File Offset: 0x0002ED06
		public static string VerifyName(string name, int indexInNameList, string[] names, bool cleanUpIllegalFileChars)
		{
			return StringTools.VerifyName(name, indexInNameList, names, cleanUpIllegalFileChars, false);
		}

		// Token: 0x06002D53 RID: 11603 RVA: 0x000AF060 File Offset: 0x000AD260
		public static string VerifyName(string name, int indexInNameList, string[] names, bool cleanUpIllegalFileChars, bool allowBlank)
		{
			if (cleanUpIllegalFileChars)
			{
				name = StringTools.CleanUpFileName(name);
			}
			else if (name != null)
			{
				name = name.Trim();
			}
			if (!allowBlank && string.IsNullOrEmpty(name))
			{
				name = "0";
			}
			if (allowBlank && string.IsNullOrEmpty(name))
			{
				return name;
			}
			int num = ((names != null) ? names.Length : 0);
			if (num == 0)
			{
				return name;
			}
			for (int i = 0; i < num; i++)
			{
				if (i != indexInNameList && names[i] != null && name.Equals(names[i], 5))
				{
					return StringTools.IterateName(name, indexInNameList, names);
				}
			}
			return name;
		}

		// Token: 0x06002D54 RID: 11604 RVA: 0x000AF0E0 File Offset: 0x000AD2E0
		public static string IterateName(string name, int indexInNameList = -1, string[] names = null)
		{
			int num;
			string text = StringTools.StripTrailingNumbers(name, out num);
			if (names != null)
			{
				int num2 = -1;
				int num3 = names.Length;
				for (int i = 0; i < num3; i++)
				{
					if (i != indexInNameList && names[i] != null)
					{
						string text2 = names[i];
						int num4;
						text2 = StringTools.StripTrailingNumbers(text2, out num4);
						if (text.Equals(text2, 5) && num4 > num2)
						{
							num2 = num4;
						}
					}
				}
				return text + (num2 + 1).ToString();
			}
			return text + (num + 1).ToString();
		}

		// Token: 0x06002D55 RID: 11605 RVA: 0x000AF164 File Offset: 0x000AD364
		public static string ToString(Rect rect)
		{
			return string.Format("{0}, {1}, {2}, {3}", new object[] { rect.x, rect.y, rect.width, rect.height });
		}

		// Token: 0x06002D56 RID: 11606 RVA: 0x000AF1C0 File Offset: 0x000AD3C0
		public static Guid ToGuid(string guid)
		{
			Guid guid2;
			try
			{
				guid2 = new Guid(guid);
			}
			catch
			{
				guid2 = Guid.Empty;
			}
			return guid2;
		}

		// Token: 0x06002D57 RID: 11607 RVA: 0x000AF1F0 File Offset: 0x000AD3F0
		public static byte[] GetBytes(string str)
		{
			byte[] array = new byte[str.Length * 2];
			Buffer.BlockCopy(str.ToCharArray(), 0, array, 0, array.Length);
			return array;
		}

		// Token: 0x06002D58 RID: 11608 RVA: 0x000AF220 File Offset: 0x000AD420
		public static string GetString(byte[] bytes)
		{
			char[] array = new char[bytes.Length / 2];
			Buffer.BlockCopy(bytes, 0, array, 0, bytes.Length);
			return new string(array);
		}

		// Token: 0x06002D59 RID: 11609 RVA: 0x000AF24C File Offset: 0x000AD44C
		public static string ByteShiftEncode(string source, short shift)
		{
			if (source == null || source == string.Empty)
			{
				return string.Empty;
			}
			int num = Convert.ToInt32(char.MaxValue);
			int num2 = Convert.ToInt32('\0');
			char[] array = source.ToCharArray();
			for (int i = 0; i < array.Length; i++)
			{
				int num3 = Convert.ToInt32(array[i]) + (int)shift;
				if (num3 > num)
				{
					num3 -= num;
				}
				else if (num3 < num2)
				{
					num3 += num;
				}
				array[i] = Convert.ToChar(num3);
			}
			return new string(array);
		}

		// Token: 0x06002D5A RID: 11610 RVA: 0x000AF2CC File Offset: 0x000AD4CC
		public static string GetNullTerminatedUnicodeString(byte[] bytes)
		{
			if (bytes == null || bytes.Length < 3)
			{
				return string.Empty;
			}
			int num = -1;
			for (int i = 0; i < bytes.Length; i += 2)
			{
				if (bytes[i] == 0)
				{
					num = i - 1;
					break;
				}
			}
			if (num < 0)
			{
				return string.Empty;
			}
			int num2 = num + 1;
			return Encoding.Unicode.GetString(bytes, 0, num2);
		}

		// Token: 0x06002D5B RID: 11611 RVA: 0x000AF320 File Offset: 0x000AD520
		public static string SanitizeDeviceString(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			string text3;
			try
			{
				string text2 = "[\\x1A]";
				text3 = Regex.Replace(text, text2, "");
			}
			catch
			{
				text3 = string.Empty;
			}
			return text3;
		}

		// Token: 0x06002D5C RID: 11612 RVA: 0x00030B12 File Offset: 0x0002ED12
		public static string ReplaceChar(string @string, int index, char replacement)
		{
			if (string.IsNullOrEmpty(@string))
			{
				return @string;
			}
			if (index >= @string.Length)
			{
				return @string;
			}
			if (index < 0)
			{
				return @string;
			}
			char[] array = @string.ToCharArray();
			array[index] = replacement;
			return new string(array);
		}

		// Token: 0x06002D5D RID: 11613 RVA: 0x000AF36C File Offset: 0x000AD56C
		public static string AddSpacesToSentence(string text, bool preserveAcronyms)
		{
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(text.Length * 2);
			stringBuilder.Append(text.get_Chars(0));
			for (int i = 1; i < text.Length; i++)
			{
				if (char.IsUpper(text.get_Chars(i)) && ((text.get_Chars(i - 1) != ' ' && !char.IsUpper(text.get_Chars(i - 1))) || (preserveAcronyms && char.IsUpper(text.get_Chars(i - 1)) && i < text.Length - 1 && !char.IsUpper(text.get_Chars(i + 1)))))
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append(text.get_Chars(i));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002D5E RID: 11614 RVA: 0x00030B3E File Offset: 0x0002ED3E
		public static string WriteVar(string name, object value)
		{
			return StringTools.WriteVar(name, value, '=');
		}

		// Token: 0x06002D5F RID: 11615 RVA: 0x000AF42C File Offset: 0x000AD62C
		public static string WriteVar(string name, object value, char delimiter)
		{
			return string.Concat(new string[]
			{
				name,
				" ",
				delimiter.ToString(),
				" ",
				(value != null) ? value.ToString() : "NULL",
				"\n"
			});
		}

		// Token: 0x06002D60 RID: 11616 RVA: 0x00030B49 File Offset: 0x0002ED49
		public static void WriteVar(StringBuilder sb, string name, object value)
		{
			StringTools.WriteVar(sb, name, value, '=');
		}

		// Token: 0x06002D61 RID: 11617 RVA: 0x000AF480 File Offset: 0x000AD680
		public static void WriteVar(StringBuilder sb, string name, object value, char delimiter)
		{
			sb.Append(name);
			sb.Append(" ");
			sb.Append(delimiter);
			sb.Append(" ");
			sb.Append((value != null) ? value.ToString() : ((value is string) ? string.Empty : "NULL"));
			sb.Append("\n");
		}

		// Token: 0x06002D62 RID: 11618 RVA: 0x00030B55 File Offset: 0x0002ED55
		public static string Trim(string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				return str;
			}
			return str.Trim();
		}

		// Token: 0x06002D63 RID: 11619 RVA: 0x000AF4E8 File Offset: 0x000AD6E8
		public static string VariableNameToDisplayName(string fieldName)
		{
			if (string.IsNullOrEmpty(fieldName))
			{
				return fieldName;
			}
			fieldName = Regex.Replace(fieldName, "[^a-zA-Z0-9_]", "");
			fieldName = Regex.Replace(fieldName, "[_]{2,}", "_");
			if (fieldName.StartsWith("m_") && fieldName.Length > 2)
			{
				fieldName = fieldName.Substring(2);
			}
			fieldName = Regex.Replace(fieldName, "[_]", " ");
			fieldName = fieldName.Trim();
			MatchCollection matchCollection = Regex.Matches(fieldName, "\\b([a-z])");
			char[] array = fieldName.ToCharArray();
			for (int i = 0; i < matchCollection.Count; i++)
			{
				int index = matchCollection[i].Index;
				array[index] = array[index].ToString().ToUpper().get_Chars(0);
			}
			fieldName = StringTools.AddSpacesToSentence(new string(array), false);
			return Regex.Replace(fieldName, "([a-zA-Z_]+)([0-9]+)", "$1 $2");
		}

		// Token: 0x06002D64 RID: 11620 RVA: 0x000AF5C8 File Offset: 0x000AD7C8
		public static int CountChars(string text, char character)
		{
			if (string.IsNullOrEmpty(text))
			{
				return 0;
			}
			int num = 0;
			for (int i = 0; i < text.Length; i++)
			{
				if (text.get_Chars(i) == character)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x04001AA6 RID: 6822
		private static string rezQBzXnaKnKMxDSvimcLqXIDXKm = Regex.Escape(new string(Path.GetInvalidFileNameChars()));
	}
}
