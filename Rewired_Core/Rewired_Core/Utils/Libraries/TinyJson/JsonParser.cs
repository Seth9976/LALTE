using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using Rewired.Utils.Interfaces;
using UnityEngine;

namespace Rewired.Utils.Libraries.TinyJson
{
	// Token: 0x0200047E RID: 1150
	public static class JsonParser
	{
		// Token: 0x06002E97 RID: 11927 RVA: 0x00031C2D File Offset: 0x0002FE2D
		public static bool TryFromJson<T>(string json, out T value)
		{
			return JsonParser.TryFromJson<T>(json, out value, null);
		}

		// Token: 0x06002E98 RID: 11928 RVA: 0x000B2A2C File Offset: 0x000B0C2C
		[CustomObfuscation(rename = false)]
		internal static bool TryFromJson<T>(string json, out T value, Type preferredAnonymousObjectType)
		{
			bool flag;
			try
			{
				if (string.IsNullOrEmpty(json))
				{
					value = default(T);
					flag = false;
				}
				else
				{
					JsonParser.RVUkCKfYWFPOMIOzZKdEwAfVDpBQ.Length = 0;
					for (int i = 0; i < json.Length; i++)
					{
						char c = json.get_Chars(i);
						if (c == '"')
						{
							i = JsonParser.cNLodKTaXVgDcnDjuTeRWlTQtFAs(true, i, json);
						}
						else if (!char.IsWhiteSpace(c))
						{
							JsonParser.RVUkCKfYWFPOMIOzZKdEwAfVDpBQ.Append(c);
						}
					}
					bool flag2;
					value = (T)((object)JsonParser.MrCAWPOvBxhmchbShpXjpArAoNpz(typeof(T), JsonParser.RVUkCKfYWFPOMIOzZKdEwAfVDpBQ.ToString(), preferredAnonymousObjectType, out flag2));
					flag = true;
				}
			}
			catch
			{
				value = default(T);
				flag = false;
			}
			return flag;
		}

		// Token: 0x06002E99 RID: 11929 RVA: 0x00031C37 File Offset: 0x0002FE37
		public static T FromJson<T>(string json)
		{
			return JsonParser.FromJson<T>(json, null);
		}

		// Token: 0x06002E9A RID: 11930 RVA: 0x000B2ADC File Offset: 0x000B0CDC
		[CustomObfuscation(rename = false)]
		internal static T FromJson<T>(string json, Type preferredAnonymousObjectType)
		{
			if (string.IsNullOrEmpty(json))
			{
				return default(T);
			}
			JsonParser.RVUkCKfYWFPOMIOzZKdEwAfVDpBQ.Length = 0;
			for (int i = 0; i < json.Length; i++)
			{
				char c = json.get_Chars(i);
				if (c == '"')
				{
					i = JsonParser.cNLodKTaXVgDcnDjuTeRWlTQtFAs(true, i, json);
				}
				else if (!char.IsWhiteSpace(c))
				{
					JsonParser.RVUkCKfYWFPOMIOzZKdEwAfVDpBQ.Append(c);
				}
			}
			bool flag;
			return (T)((object)JsonParser.MrCAWPOvBxhmchbShpXjpArAoNpz(typeof(T), JsonParser.RVUkCKfYWFPOMIOzZKdEwAfVDpBQ.ToString(), preferredAnonymousObjectType, out flag));
		}

		// Token: 0x06002E9B RID: 11931 RVA: 0x00031C40 File Offset: 0x0002FE40
		public static object FromJson(Type type, string json)
		{
			return JsonParser.FromJson(type, json, null);
		}

		// Token: 0x06002E9C RID: 11932 RVA: 0x000B2B64 File Offset: 0x000B0D64
		[CustomObfuscation(rename = false)]
		internal static object FromJson(Type type, string json, Type preferredAnonymousObjectType)
		{
			if (string.IsNullOrEmpty(json))
			{
				return null;
			}
			JsonParser.RVUkCKfYWFPOMIOzZKdEwAfVDpBQ.Length = 0;
			for (int i = 0; i < json.Length; i++)
			{
				char c = json.get_Chars(i);
				if (c == '"')
				{
					i = JsonParser.cNLodKTaXVgDcnDjuTeRWlTQtFAs(true, i, json);
				}
				else if (!char.IsWhiteSpace(c))
				{
					JsonParser.RVUkCKfYWFPOMIOzZKdEwAfVDpBQ.Append(c);
				}
			}
			bool flag;
			return JsonParser.MrCAWPOvBxhmchbShpXjpArAoNpz(type, JsonParser.RVUkCKfYWFPOMIOzZKdEwAfVDpBQ.ToString(), preferredAnonymousObjectType, out flag);
		}

		// Token: 0x06002E9D RID: 11933 RVA: 0x000B2BD8 File Offset: 0x000B0DD8
		private static object MrCAWPOvBxhmchbShpXjpArAoNpz(Type A_0, string A_1, Type A_2, out bool A_3)
		{
			if (string.IsNullOrEmpty(A_1))
			{
				A_3 = false;
				return null;
			}
			if (A_0 == typeof(string))
			{
				if (A_1.Length <= 2)
				{
					A_3 = false;
					return string.Empty;
				}
				string text = A_1.Substring(1, A_1.Length - 2);
				A_3 = true;
				return text.Replace("\\", string.Empty);
			}
			else
			{
				if (A_0 == typeof(int))
				{
					int num;
					A_3 = int.TryParse(A_1, ref num);
					return num;
				}
				if (A_0 == typeof(float))
				{
					float num2;
					A_3 = float.TryParse(A_1, 511, CultureInfo.InvariantCulture, ref num2);
					return num2;
				}
				if (A_0 == typeof(double))
				{
					double num3;
					A_3 = double.TryParse(A_1, 511, CultureInfo.InvariantCulture, ref num3);
					return num3;
				}
				if (A_0 != typeof(bool))
				{
					if (A_0 == typeof(Guid))
					{
						try
						{
							bool flag;
							string text2 = (string)JsonParser.MrCAWPOvBxhmchbShpXjpArAoNpz(typeof(string), A_1, A_2, out flag);
							if (!flag)
							{
								A_3 = false;
								return Guid.Empty;
							}
							A_3 = true;
							return new Guid(text2);
						}
						catch
						{
							A_3 = false;
							return Guid.Empty;
						}
					}
					if (ReflectionTools.IsEnum(A_0))
					{
						bool flag2;
						object obj = JsonParser.MrCAWPOvBxhmchbShpXjpArAoNpz(ReflectionTools.GetUnderlyingEnumType(A_0), A_1, A_2, out flag2);
						if (flag2 && obj != null && ReflectionTools.IsValueType(obj.GetType()))
						{
							A_3 = true;
							return Enum.ToObject(A_0, obj);
						}
						try
						{
							obj = JsonParser.MrCAWPOvBxhmchbShpXjpArAoNpz(typeof(string), A_1, A_2, out flag2);
							if (flag2 && !string.IsNullOrEmpty((string)obj))
							{
								obj = Enum.Parse(A_0, (string)obj, true);
								if (obj != null)
								{
									A_3 = true;
									return obj;
								}
							}
						}
						catch
						{
						}
					}
					if (A_1 == "null")
					{
						A_3 = true;
						return null;
					}
					if (A_2 != null && ReflectionTools.DoesTypeImplement(A_2, A_0))
					{
						return JsonParser.VihypDmKqaYCFWnZYwopOmiNnuqq(A_1, A_2, out A_3);
					}
					if (ReflectionTools.IsArray(A_0))
					{
						Type elementType = A_0.GetElementType();
						if (A_1.get_Chars(0) != '[' || A_1.get_Chars(A_1.Length - 1) != ']')
						{
							A_3 = false;
							return null;
						}
						List<string> list = JsonParser.ZJNOcyQeYKWhjlCJYFAQFcmsYBFPA(A_1);
						Array array = Array.CreateInstance(elementType, list.Count);
						for (int i = 0; i < list.Count; i++)
						{
							bool flag3;
							array.SetValue(JsonParser.MrCAWPOvBxhmchbShpXjpArAoNpz(elementType, list[i], A_2, out flag3), i);
						}
						JsonParser.splitArrayPool.Push(list);
						A_3 = true;
						return array;
					}
					else
					{
						bool flag4 = ReflectionTools.IsGenericType(A_0);
						if (flag4 && A_0.GetGenericTypeDefinition() == typeof(List))
						{
							Type type = ReflectionTools.GetGenericArguments(A_0)[0];
							if (A_1.get_Chars(0) != '[' || A_1.get_Chars(A_1.Length - 1) != ']')
							{
								A_3 = false;
								return null;
							}
							IList list2 = (IList)Factory.CreateInstance(typeof(List).MakeGenericType(new Type[] { type }), null);
							List<string> list3 = JsonParser.ZJNOcyQeYKWhjlCJYFAQFcmsYBFPA(A_1);
							for (int j = 0; j < list3.Count; j++)
							{
								bool flag5;
								list2.Add(JsonParser.MrCAWPOvBxhmchbShpXjpArAoNpz(type, list3[j], A_2, out flag5));
							}
							JsonParser.splitArrayPool.Push(list3);
							A_3 = true;
							return list2;
						}
						else
						{
							if (flag4 && A_0.GetGenericTypeDefinition() == typeof(Dictionary))
							{
								Type[] genericArguments = ReflectionTools.GetGenericArguments(A_0);
								Type type2 = genericArguments[0];
								Type type3 = genericArguments[1];
								if (type2 != typeof(string))
								{
									A_3 = false;
									return null;
								}
								if (A_1.get_Chars(0) != '{' || A_1.get_Chars(A_1.Length - 1) != '}')
								{
									A_3 = false;
									return null;
								}
								List<string> list4 = JsonParser.ZJNOcyQeYKWhjlCJYFAQFcmsYBFPA(A_1);
								try
								{
									if (list4.Count % 2 != 0)
									{
										A_3 = false;
										return null;
									}
									IDictionary dictionary = (IDictionary)Factory.CreateInstance(typeof(Dictionary).MakeGenericType(new Type[] { type2, type3 }), null);
									for (int k = 0; k < list4.Count; k += 2)
									{
										if (list4[k].Length > 2)
										{
											string text3 = list4[k].Substring(1, list4[k].Length - 2);
											bool flag6;
											object obj2 = JsonParser.MrCAWPOvBxhmchbShpXjpArAoNpz(type3, list4[k + 1], A_2, out flag6);
											dictionary.Add(text3, obj2);
										}
									}
									A_3 = true;
									return dictionary;
								}
								finally
								{
									if (list4 != null)
									{
										JsonParser.splitArrayPool.Push(list4);
									}
								}
							}
							if (A_0 == typeof(object))
							{
								return JsonParser.VihypDmKqaYCFWnZYwopOmiNnuqq(A_1, A_2, out A_3);
							}
							if (A_1.get_Chars(0) == '{' && A_1.get_Chars(A_1.Length - 1) == '}')
							{
								A_3 = true;
								return JsonParser.OEbbGsbYBNBYSIMGuZrZARatuaVO(A_0, A_1, A_2);
							}
							A_3 = false;
							return null;
						}
					}
					object obj3;
					return obj3;
				}
				if (string.Equals(A_1, "true", 5))
				{
					A_3 = true;
					return true;
				}
				if (string.Equals(A_1, "false", 5))
				{
					A_3 = true;
					return false;
				}
				A_3 = false;
				return false;
			}
		}

		// Token: 0x06002E9E RID: 11934 RVA: 0x000B30F0 File Offset: 0x000B12F0
		private static object VihypDmKqaYCFWnZYwopOmiNnuqq(string A_0, Type A_1, out bool A_2)
		{
			if (A_0.Length == 0)
			{
				A_2 = false;
				return null;
			}
			if (A_0.get_Chars(0) == '{' && A_0.get_Chars(A_0.Length - 1) == '}')
			{
				List<string> list = JsonParser.ZJNOcyQeYKWhjlCJYFAQFcmsYBFPA(A_0);
				try
				{
					if (list.Count % 2 != 0)
					{
						A_2 = false;
						return null;
					}
					if (A_1 != null && ReflectionTools.DoesTypeImplement(A_1, typeof(IAddKeyValue<string, object>)))
					{
						IAddKeyValue<string, object> addKeyValue = (IAddKeyValue<string, object>)Factory.CreateInstance(A_1, new object[] { list.Count / 2 });
						for (int i = 0; i < list.Count; i += 2)
						{
							bool flag;
							addKeyValue.Add(list[i].Substring(1, list[i].Length - 2), JsonParser.VihypDmKqaYCFWnZYwopOmiNnuqq(list[i + 1], A_1, out flag));
						}
						A_2 = true;
						return addKeyValue;
					}
					Dictionary<string, object> dictionary = new Dictionary<string, object>(list.Count / 2);
					for (int j = 0; j < list.Count; j += 2)
					{
						bool flag2;
						dictionary.Add(list[j].Substring(1, list[j].Length - 2), JsonParser.VihypDmKqaYCFWnZYwopOmiNnuqq(list[j + 1], A_1, out flag2));
					}
					A_2 = true;
					return dictionary;
				}
				finally
				{
					if (list != null)
					{
						JsonParser.splitArrayPool.Push(list);
					}
				}
			}
			if (A_0.get_Chars(0) == '[' && A_0.get_Chars(A_0.Length - 1) == ']')
			{
				List<string> list2 = JsonParser.ZJNOcyQeYKWhjlCJYFAQFcmsYBFPA(A_0);
				try
				{
					if (A_1 != null && ReflectionTools.DoesTypeImplement(A_1, typeof(IAddValue<object>)))
					{
						IAddValue<object> addValue = (IAddValue<object>)Factory.CreateInstance(A_1, new object[] { list2.Count });
						for (int k = 0; k < list2.Count; k++)
						{
							bool flag3;
							addValue.Add(JsonParser.VihypDmKqaYCFWnZYwopOmiNnuqq(list2[k], A_1, out flag3));
						}
						A_2 = true;
						return addValue;
					}
					List<object> list3 = new List<object>(list2.Count);
					for (int l = 0; l < list2.Count; l++)
					{
						bool flag4;
						list3.Add(JsonParser.VihypDmKqaYCFWnZYwopOmiNnuqq(list2[l], A_1, out flag4));
					}
					A_2 = true;
					return list3;
				}
				finally
				{
					if (list2 != null)
					{
						JsonParser.splitArrayPool.Push(list2);
					}
				}
			}
			if (A_0.get_Chars(0) == '"' && A_0.get_Chars(A_0.Length - 1) == '"')
			{
				string text = A_0.Substring(1, A_0.Length - 2);
				A_2 = true;
				return text.Replace("\\", string.Empty);
			}
			if (char.IsDigit(A_0.get_Chars(0)) || A_0.get_Chars(0) == '-')
			{
				if (A_0.Contains("."))
				{
					double num;
					A_2 = double.TryParse(A_0, 511, CultureInfo.InvariantCulture, ref num);
					return num;
				}
				int num2;
				A_2 = int.TryParse(A_0, ref num2);
				return num2;
			}
			else
			{
				if (A_0 == "true")
				{
					A_2 = true;
					return true;
				}
				if (A_0 == "false")
				{
					A_2 = true;
					return false;
				}
				A_2 = true;
				return null;
			}
			object obj;
			return obj;
		}

		// Token: 0x06002E9F RID: 11935 RVA: 0x000B3434 File Offset: 0x000B1634
		private static object OEbbGsbYBNBYSIMGuZrZARatuaVO(Type A_0, string A_1, Type A_2)
		{
			object obj = Factory.CreateInstance(A_0, null);
			List<string> list = JsonParser.ZJNOcyQeYKWhjlCJYFAQFcmsYBFPA(A_1);
			object obj2;
			try
			{
				if (list.Count % 2 != 0)
				{
					obj2 = obj;
				}
				else
				{
					Dictionary<string, FieldInfo> dictionary;
					if (!JsonParser.IBuhVbAuhvpTuvseLLErprgsPJTO.TryGetValue(A_0, ref dictionary))
					{
						dictionary = Enumerable.ToDictionary<FieldInfo, string>(Enumerable.Where<FieldInfo>(ReflectionTools.GetFields(A_0, ReflectionTools.BindingFlags.Instance | ReflectionTools.BindingFlags.Public | ReflectionTools.BindingFlags.NonPublic), new Func<FieldInfo, bool>(JsonParser.NEshONfXiaDfFOULVkRzsfUiZnzu.<>9.tSUNCFrmWSfmLiHqxcwTzaGTNmKKA)), new Func<FieldInfo, string>(JsonParser.NEshONfXiaDfFOULVkRzsfUiZnzu.<>9.ZTBzyFGgVIAuKoIsimVvcUZEgvGw));
						JsonParser.IBuhVbAuhvpTuvseLLErprgsPJTO.Add(A_0, dictionary);
					}
					Dictionary<string, PropertyInfo> dictionary2;
					if (!JsonParser.istaxnJrRVRiCrGyHToLNPhnDnUW.TryGetValue(A_0, ref dictionary2))
					{
						dictionary2 = Enumerable.ToDictionary<PropertyInfo, string>(Enumerable.Where<PropertyInfo>(ReflectionTools.GetProperties(A_0, ReflectionTools.BindingFlags.Instance | ReflectionTools.BindingFlags.Public | ReflectionTools.BindingFlags.NonPublic), new Func<PropertyInfo, bool>(JsonParser.NEshONfXiaDfFOULVkRzsfUiZnzu.<>9.iunCcJKbqXAZkqNlKLUGKaNDjJSZA)), new Func<PropertyInfo, string>(JsonParser.NEshONfXiaDfFOULVkRzsfUiZnzu.<>9.XovnNFVGNVfOnbcayhhmymQjmFFdb));
						JsonParser.istaxnJrRVRiCrGyHToLNPhnDnUW.Add(A_0, dictionary2);
					}
					for (int i = 0; i < list.Count; i += 2)
					{
						if (list[i].Length > 2)
						{
							string text = list[i].Substring(1, list[i].Length - 2);
							string text2 = list[i + 1];
							FieldInfo fieldInfo;
							PropertyInfo propertyInfo;
							if (dictionary.TryGetValue(text, ref fieldInfo))
							{
								bool flag;
								fieldInfo.SetValue(obj, JsonParser.MrCAWPOvBxhmchbShpXjpArAoNpz(fieldInfo.FieldType, text2, A_2, out flag));
							}
							else if (dictionary2.TryGetValue(text, ref propertyInfo) && propertyInfo.CanWrite)
							{
								bool flag2;
								propertyInfo.SetValue(obj, JsonParser.MrCAWPOvBxhmchbShpXjpArAoNpz(propertyInfo.PropertyType, text2, A_2, out flag2), null);
							}
						}
					}
					ISerializationCallbackReceiver serializationCallbackReceiver = obj as ISerializationCallbackReceiver;
					if (serializationCallbackReceiver != null)
					{
						try
						{
							serializationCallbackReceiver.OnAfterDeserialize();
						}
						catch (Exception ex)
						{
							Logger.LogError(ex.ToString(), true);
						}
					}
					obj2 = obj;
				}
			}
			finally
			{
				if (list != null)
				{
					JsonParser.splitArrayPool.Push(list);
				}
			}
			return obj2;
		}

		// Token: 0x06002EA0 RID: 11936 RVA: 0x000B3658 File Offset: 0x000B1858
		private static int cNLodKTaXVgDcnDjuTeRWlTQtFAs(bool A_0, int A_1, string A_2)
		{
			JsonParser.RVUkCKfYWFPOMIOzZKdEwAfVDpBQ.Append(A_2.get_Chars(A_1));
			for (int i = A_1 + 1; i < A_2.Length; i++)
			{
				if (A_2.get_Chars(i) == '\\')
				{
					if (A_0)
					{
						JsonParser.RVUkCKfYWFPOMIOzZKdEwAfVDpBQ.Append(A_2.get_Chars(i));
					}
					JsonParser.RVUkCKfYWFPOMIOzZKdEwAfVDpBQ.Append(A_2.get_Chars(i + 1));
					i++;
				}
				else
				{
					if (A_2.get_Chars(i) == '"')
					{
						JsonParser.RVUkCKfYWFPOMIOzZKdEwAfVDpBQ.Append(A_2.get_Chars(i));
						return i;
					}
					JsonParser.RVUkCKfYWFPOMIOzZKdEwAfVDpBQ.Append(A_2.get_Chars(i));
				}
			}
			return A_2.Length - 1;
		}

		// Token: 0x06002EA1 RID: 11937 RVA: 0x000B3700 File Offset: 0x000B1900
		private static List<string> ZJNOcyQeYKWhjlCJYFAQFcmsYBFPA(string A_0)
		{
			List<string> list = ((JsonParser.splitArrayPool.Count > 0) ? JsonParser.splitArrayPool.Pop() : new List<string>());
			list.Clear();
			int num = 0;
			JsonParser.RVUkCKfYWFPOMIOzZKdEwAfVDpBQ.Length = 0;
			int i = 1;
			while (i < A_0.Length - 1)
			{
				char c = A_0.get_Chars(i);
				if (c > ':')
				{
					if (c <= ']')
					{
						if (c != '[')
						{
							if (c != ']')
							{
								goto IL_00AB;
							}
							goto IL_007A;
						}
					}
					else if (c != '{')
					{
						if (c != '}')
						{
							goto IL_00AB;
						}
						goto IL_007A;
					}
					num++;
					goto IL_00AB;
					IL_007A:
					num--;
					goto IL_00AB;
				}
				if (c != '"')
				{
					if (c != ',' && c != ':')
					{
						goto IL_00AB;
					}
					if (num != 0)
					{
						goto IL_00AB;
					}
					list.Add(JsonParser.RVUkCKfYWFPOMIOzZKdEwAfVDpBQ.ToString());
					JsonParser.RVUkCKfYWFPOMIOzZKdEwAfVDpBQ.Length = 0;
				}
				else
				{
					i = JsonParser.cNLodKTaXVgDcnDjuTeRWlTQtFAs(true, i, A_0);
				}
				IL_00BD:
				i++;
				continue;
				IL_00AB:
				JsonParser.RVUkCKfYWFPOMIOzZKdEwAfVDpBQ.Append(A_0.get_Chars(i));
				goto IL_00BD;
			}
			if (JsonParser.RVUkCKfYWFPOMIOzZKdEwAfVDpBQ.Length == 0)
			{
				return list;
			}
			list.Add(JsonParser.RVUkCKfYWFPOMIOzZKdEwAfVDpBQ.ToString());
			return list;
		}

		// Token: 0x04001B7F RID: 7039
		[CustomObfuscation(rename = false)]
		internal static Stack<List<string>> splitArrayPool = new Stack<List<string>>();

		// Token: 0x04001B80 RID: 7040
		private static StringBuilder RVUkCKfYWFPOMIOzZKdEwAfVDpBQ = new StringBuilder();

		// Token: 0x04001B81 RID: 7041
		private static readonly Dictionary<Type, Dictionary<string, FieldInfo>> IBuhVbAuhvpTuvseLLErprgsPJTO = new Dictionary<Type, Dictionary<string, FieldInfo>>();

		// Token: 0x04001B82 RID: 7042
		private static readonly Dictionary<Type, Dictionary<string, PropertyInfo>> istaxnJrRVRiCrGyHToLNPhnDnUW = new Dictionary<Type, Dictionary<string, PropertyInfo>>();

		// Token: 0x0200047F RID: 1151
		[CompilerGenerated]
		[Serializable]
		private sealed class NEshONfXiaDfFOULVkRzsfUiZnzu
		{
			// Token: 0x06002EA5 RID: 11941 RVA: 0x000B37FC File Offset: 0x000B19FC
			internal bool tSUNCFrmWSfmLiHqxcwTzaGTNmKKA(FieldInfo A_1)
			{
				return (A_1.IsPublic || A_1.IsDefined(typeof(SerializeAttribute), true) || A_1.IsDefined(typeof(SerializeField), true)) && !A_1.IsDefined(typeof(NonSerializedAttribute), true) && !A_1.IsDefined(typeof(DoNotSerializeAttribute), true);
			}

			// Token: 0x06002EA6 RID: 11942 RVA: 0x000B3860 File Offset: 0x000B1A60
			internal string ZTBzyFGgVIAuKoIsimVvcUZEgvGw(FieldInfo A_1)
			{
				string name;
				if (A_1.IsDefined(typeof(SerializeAttribute), true) && !string.IsNullOrEmpty(name = (CollectionTools.GetValue<object>(A_1.GetCustomAttributes(typeof(SerializeAttribute), true), 0) as SerializeAttribute).Name))
				{
					return name;
				}
				return A_1.Name;
			}

			// Token: 0x06002EA7 RID: 11943 RVA: 0x00031C80 File Offset: 0x0002FE80
			internal bool iunCcJKbqXAZkqNlKLUGKaNDjJSZA(PropertyInfo A_1)
			{
				return A_1.CanWrite && A_1.IsDefined(typeof(SerializeAttribute), true) && !A_1.IsDefined(typeof(DoNotSerializeAttribute), true);
			}

			// Token: 0x06002EA8 RID: 11944 RVA: 0x000B3860 File Offset: 0x000B1A60
			internal string XovnNFVGNVfOnbcayhhmymQjmFFdb(PropertyInfo A_1)
			{
				string name;
				if (A_1.IsDefined(typeof(SerializeAttribute), true) && !string.IsNullOrEmpty(name = (CollectionTools.GetValue<object>(A_1.GetCustomAttributes(typeof(SerializeAttribute), true), 0) as SerializeAttribute).Name))
				{
					return name;
				}
				return A_1.Name;
			}

			// Token: 0x04001B83 RID: 7043
			public static readonly JsonParser.NEshONfXiaDfFOULVkRzsfUiZnzu <>9 = new JsonParser.NEshONfXiaDfFOULVkRzsfUiZnzu();

			// Token: 0x04001B84 RID: 7044
			public static Func<FieldInfo, bool> <>9__12_0;

			// Token: 0x04001B85 RID: 7045
			public static Func<FieldInfo, string> <>9__12_1;

			// Token: 0x04001B86 RID: 7046
			public static Func<PropertyInfo, bool> <>9__12_2;

			// Token: 0x04001B87 RID: 7047
			public static Func<PropertyInfo, string> <>9__12_3;
		}
	}
}
