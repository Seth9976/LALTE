using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;
using Rewired.Utils.Attributes;
using Rewired.Utils.Interfaces;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine;

namespace Rewired.Utils
{
	// Token: 0x02000462 RID: 1122
	public static class SerializationTools
	{
		// Token: 0x06002D21 RID: 11553 RVA: 0x000ADB20 File Offset: 0x000ABD20
		public static string SerializeObjectToXmlString<T>(T obj)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(obj.GetType());
			string text = string.Empty;
			using (StringWriter stringWriter = new StringWriter())
			{
				xmlSerializer.Serialize(stringWriter, obj);
				text = stringWriter.ToString();
			}
			return text;
		}

		// Token: 0x06002D22 RID: 11554 RVA: 0x000ADB80 File Offset: 0x000ABD80
		public static void WriteXmlElement(XmlWriter writer, string name, object value)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			bool flag = false;
			if (value is IExportToXml && (value as IExportToXml).writesOwnElementTag)
			{
				flag = true;
			}
			if (flag)
			{
				SerializationTools.yLNVXzwDYvToAuRWZtLOyhnuDpWM(writer, value);
				return;
			}
			writer.WriteStartElement(name);
			SerializationTools.yLNVXzwDYvToAuRWZtLOyhnuDpWM(writer, value);
			writer.WriteEndElement();
		}

		// Token: 0x06002D23 RID: 11555 RVA: 0x00030A13 File Offset: 0x0002EC13
		public static void WriteXmlElement<T>(XmlWriter writer, string name, T value)
		{
			SerializationTools.WriteXmlElement(writer, name, value);
		}

		// Token: 0x06002D24 RID: 11556 RVA: 0x000ADBE8 File Offset: 0x000ABDE8
		private static void yLNVXzwDYvToAuRWZtLOyhnuDpWM(XmlWriter A_0, object A_1)
		{
			if (A_0 == null)
			{
				throw new ArgumentNullException("writer");
			}
			if (A_1 == null)
			{
				return;
			}
			Type type = A_1.GetType();
			if (ReflectionTools.DoesTypeImplement(type, typeof(IExportToXml)))
			{
				((IExportToXml)A_1).WriteXml(A_0);
				return;
			}
			if (type == typeof(string))
			{
				A_0.WriteValue(SerializationTools.CleanInvalidXmlChars((string)A_1));
				return;
			}
			if (type == typeof(char))
			{
				A_0.WriteValue(SerializationTools.CleanInvalidXmlChars(A_1.ToString()));
				return;
			}
			if (type == typeof(byte))
			{
				A_0.WriteValue((int)A_1);
				return;
			}
			if (type == typeof(sbyte))
			{
				A_0.WriteValue((int)A_1);
				return;
			}
			if (type == typeof(short))
			{
				A_0.WriteValue((int)((short)A_1));
				return;
			}
			if (type == typeof(ushort))
			{
				A_0.WriteValue((int)((ushort)A_1));
				return;
			}
			if (type == typeof(int))
			{
				A_0.WriteValue((int)A_1);
				return;
			}
			if (type == typeof(uint))
			{
				A_0.WriteValue((long)((ulong)((uint)A_1)));
				return;
			}
			if (type == typeof(long))
			{
				A_0.WriteValue((long)A_1);
				return;
			}
			if (type == typeof(ulong))
			{
				A_0.WriteValue(((ulong)A_1).ToString());
				return;
			}
			if (type == typeof(float))
			{
				A_0.WriteValue((float)A_1);
				return;
			}
			if (type == typeof(double))
			{
				A_0.WriteValue((double)A_1);
				return;
			}
			if (type == typeof(decimal))
			{
				A_0.WriteValue((decimal)A_1);
				return;
			}
			if (type == typeof(bool))
			{
				A_0.WriteValue((bool)A_1);
				return;
			}
			if (type == typeof(DateTime))
			{
				A_0.WriteValue((DateTime)A_1);
				return;
			}
			if (type == typeof(Guid))
			{
				A_0.WriteValue(((Guid)A_1).ToString());
				return;
			}
			if (ReflectionTools.DoesTypeImplement(type, typeof(Enum)))
			{
				Type underlyingType = Enum.GetUnderlyingType(type);
				A_0.WriteValue(Convert.ChangeType(A_1, underlyingType));
				return;
			}
			if (!ReflectionTools.IsDefined(type, typeof(SerializationTypeAttribute), true) || ReflectionTools.GetAttribute<SerializationTypeAttribute>(type, true).serializationType != SerializationTypeAttribute.SerializationType.Object)
			{
				if (ReflectionTools.DoesTypeImplement(type, typeof(IList)))
				{
					IList list = A_1 as IList;
					for (int i = 0; i < list.Count; i++)
					{
						SerializationTools.WriteXmlElement(A_0, (list[i] != null) ? list[i].GetType().Name : "value", list[i]);
					}
					return;
				}
				if (ReflectionTools.DoesTypeImplement(type, typeof(IDictionary)))
				{
					IDictionary dictionary = A_1 as IDictionary;
					foreach (object obj in dictionary.Keys)
					{
						SerializationTools.WriteXmlElement(A_0, obj.ToString(), dictionary[obj]);
					}
					return;
				}
				if (ReflectionTools.DoesTypeImplement(type, typeof(IEnumerable)))
				{
					foreach (object obj2 in (A_1 as IEnumerable))
					{
						SerializationTools.WriteXmlElement(A_0, (obj2 != null) ? obj2.GetType().Name : "value", obj2);
					}
					return;
				}
			}
			ISerializationCallbackReceiver serializationCallbackReceiver = A_1 as ISerializationCallbackReceiver;
			if (serializationCallbackReceiver != null)
			{
				try
				{
					serializationCallbackReceiver.OnBeforeSerialize();
				}
				catch (Exception ex)
				{
					Logger.LogError(ex.ToString(), true);
				}
			}
			foreach (FieldInfo fieldInfo in ReflectionTools.GetFields(type, ReflectionTools.BindingFlags.Instance | ReflectionTools.BindingFlags.Public | ReflectionTools.BindingFlags.NonPublic))
			{
				if (!fieldInfo.IsDefined(typeof(NonSerializedAttribute), true) && !fieldInfo.IsDefined(typeof(DoNotSerializeAttribute), true) && (fieldInfo.IsPublic || fieldInfo.IsDefined(typeof(SerializeAttribute), true) || fieldInfo.IsDefined(typeof(SerializeField), true)))
				{
					object value = fieldInfo.GetValue(A_1);
					if (value != null)
					{
						string text;
						if (!fieldInfo.IsDefined(typeof(SerializeAttribute), true) || string.IsNullOrEmpty(text = (CollectionTools.GetValue<object>(fieldInfo.GetCustomAttributes(typeof(SerializeAttribute), true), 0) as SerializeAttribute).Name))
						{
							text = fieldInfo.Name;
						}
						SerializationTools.WriteXmlElement(A_0, text, value);
					}
				}
			}
			foreach (PropertyInfo propertyInfo in ReflectionTools.GetProperties(type, ReflectionTools.BindingFlags.Instance | ReflectionTools.BindingFlags.Public | ReflectionTools.BindingFlags.NonPublic))
			{
				if (propertyInfo.CanWrite && propertyInfo.IsDefined(typeof(SerializeAttribute), true) && !propertyInfo.IsDefined(typeof(DoNotSerializeAttribute), true) && propertyInfo.CanRead)
				{
					object value2 = propertyInfo.GetValue(A_1, null);
					if (value2 != null)
					{
						string text2;
						if (!propertyInfo.IsDefined(typeof(SerializeAttribute), true) || string.IsNullOrEmpty(text2 = (CollectionTools.GetValue<object>(propertyInfo.GetCustomAttributes(typeof(SerializeAttribute), true), 0) as SerializeAttribute).Name))
						{
							text2 = propertyInfo.Name;
						}
						SerializationTools.WriteXmlElement(A_0, text2, value2);
					}
				}
			}
		}

		// Token: 0x06002D25 RID: 11557 RVA: 0x000AE1A8 File Offset: 0x000AC3A8
		public static string ReadXmlElement(XmlReader reader, string name)
		{
			string text = string.Empty;
			bool isEmptyElement = reader.IsEmptyElement;
			reader.ReadStartElement(name);
			if (!isEmptyElement)
			{
				text = reader.ReadContentAsString();
				reader.ReadEndElement();
			}
			return text;
		}

		// Token: 0x06002D26 RID: 11558 RVA: 0x000AE1D8 File Offset: 0x000AC3D8
		public static T ReadXmlElement<T>(XmlReader reader, string name)
		{
			string text = SerializationTools.ReadXmlElement(reader, name);
			Type typeFromHandle = typeof(T);
			if (typeFromHandle == typeof(int))
			{
				int num;
				if (int.TryParse(text, ref num))
				{
					return (T)((object)num);
				}
			}
			else if (typeFromHandle == typeof(float))
			{
				float num2;
				if (float.TryParse(text, 511, CultureInfo.InvariantCulture, ref num2))
				{
					return (T)((object)num2);
				}
			}
			else if (typeFromHandle == typeof(bool))
			{
				bool flag;
				if (bool.TryParse(text, ref flag))
				{
					return (T)((object)flag);
				}
			}
			else
			{
				if (typeFromHandle == typeof(string))
				{
					return (T)((object)text);
				}
				if (typeFromHandle == typeof(short))
				{
					short num3;
					if (short.TryParse(text, ref num3))
					{
						return (T)((object)num3);
					}
				}
				else if (typeFromHandle == typeof(byte))
				{
					byte b;
					if (byte.TryParse(text, ref b))
					{
						return (T)((object)b);
					}
				}
				else if (typeFromHandle == typeof(ushort))
				{
					ushort num4;
					if (ushort.TryParse(text, ref num4))
					{
						return (T)((object)num4);
					}
				}
				else if (typeFromHandle == typeof(uint))
				{
					uint num5;
					if (uint.TryParse(text, ref num5))
					{
						return (T)((object)num5);
					}
				}
				else if (typeFromHandle == typeof(long))
				{
					long num6;
					if (long.TryParse(text, ref num6))
					{
						return (T)((object)num6);
					}
				}
				else if (typeFromHandle == typeof(ulong))
				{
					ulong num7;
					if (ulong.TryParse(text, ref num7))
					{
						return (T)((object)num7);
					}
				}
				else if (typeFromHandle == typeof(double))
				{
					double num8;
					if (double.TryParse(text, 511, CultureInfo.InvariantCulture, ref num8))
					{
						return (T)((object)num8);
					}
				}
				else
				{
					if (typeFromHandle != typeof(decimal))
					{
						throw new NotImplementedException();
					}
					decimal num9;
					if (decimal.TryParse(text, 511, CultureInfo.InvariantCulture, ref num9))
					{
						return (T)((object)num9);
					}
				}
			}
			return default(T);
		}

		// Token: 0x06002D27 RID: 11559 RVA: 0x000AE3DC File Offset: 0x000AC5DC
		public static bool TryReadXmlElement(XmlReader reader, string name, out string outValue)
		{
			outValue = string.Empty;
			bool isEmptyElement = reader.IsEmptyElement;
			try
			{
				reader.ReadStartElement(name);
			}
			catch
			{
				return false;
			}
			if (!isEmptyElement)
			{
				outValue = reader.ReadContentAsString();
				reader.ReadEndElement();
			}
			return true;
		}

		// Token: 0x06002D28 RID: 11560 RVA: 0x000AE42C File Offset: 0x000AC62C
		public static bool TryReadXmlElement<T>(XmlReader reader, string name, out T outValue)
		{
			outValue = default(T);
			Type typeFromHandle = typeof(T);
			string text;
			if (!SerializationTools.TryReadXmlElement(reader, name, out text))
			{
				return false;
			}
			if (typeFromHandle == typeof(string))
			{
				outValue = (T)((object)text);
				return true;
			}
			if (typeFromHandle == typeof(byte))
			{
				byte b;
				if (byte.TryParse(text, ref b))
				{
					outValue = (T)((object)b);
					return true;
				}
			}
			else if (typeFromHandle == typeof(sbyte))
			{
				sbyte b2;
				if (sbyte.TryParse(text, ref b2))
				{
					outValue = (T)((object)b2);
					return true;
				}
			}
			else if (typeFromHandle == typeof(short))
			{
				short num;
				if (short.TryParse(text, ref num))
				{
					outValue = (T)((object)num);
					return true;
				}
			}
			else if (typeFromHandle == typeof(ushort))
			{
				ushort num2;
				if (ushort.TryParse(text, ref num2))
				{
					outValue = (T)((object)num2);
					return true;
				}
			}
			else if (typeFromHandle == typeof(int))
			{
				int num3;
				if (int.TryParse(text, ref num3))
				{
					outValue = (T)((object)num3);
					return true;
				}
			}
			else if (typeFromHandle == typeof(uint))
			{
				uint num4;
				if (uint.TryParse(text, ref num4))
				{
					outValue = (T)((object)num4);
					return true;
				}
			}
			else if (typeFromHandle == typeof(float))
			{
				float num5;
				if (float.TryParse(text, 511, CultureInfo.InvariantCulture, ref num5))
				{
					outValue = (T)((object)num5);
					return true;
				}
			}
			else if (typeFromHandle == typeof(double))
			{
				double num6;
				if (double.TryParse(text, 511, CultureInfo.InvariantCulture, ref num6))
				{
					outValue = (T)((object)num6);
					return true;
				}
			}
			else if (typeFromHandle == typeof(decimal))
			{
				decimal num7;
				if (decimal.TryParse(text, 511, CultureInfo.InvariantCulture, ref num7))
				{
					outValue = (T)((object)num7);
					return true;
				}
			}
			else if (typeFromHandle == typeof(bool))
			{
				bool flag;
				if (bool.TryParse(text, ref flag))
				{
					outValue = (T)((object)flag);
					return true;
				}
			}
			else
			{
				if (!ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(Enum)))
				{
					throw new NotImplementedException();
				}
				if (Enum.GetUnderlyingType(typeFromHandle) != typeof(int))
				{
					throw new NotImplementedException("Only INT enums are currently supported!");
				}
				int num8;
				if (int.TryParse(text, ref num8))
				{
					outValue = (T)((object)num8);
					return true;
				}
			}
			return true;
		}

		// Token: 0x06002D29 RID: 11561 RVA: 0x00030A22 File Offset: 0x0002EC22
		public static bool TryReadXmlElement<T>(XmlReader reader, string name, out T outValue, T defaultValue)
		{
			if (!SerializationTools.TryReadXmlElement<T>(reader, name, out outValue))
			{
				outValue = defaultValue;
				return false;
			}
			return true;
		}

		// Token: 0x06002D2A RID: 11562 RVA: 0x000AE6AC File Offset: 0x000AC8AC
		public static bool TryReadXmlStartElement(XmlReader reader, string name, out bool isEmpty)
		{
			isEmpty = reader.IsEmptyElement;
			try
			{
				reader.ReadStartElement(name);
			}
			catch
			{
				return false;
			}
			return true;
		}

		// Token: 0x06002D2B RID: 11563 RVA: 0x000AE6E4 File Offset: 0x000AC8E4
		public static bool TryReadXmlEndElement(XmlReader reader)
		{
			bool flag;
			try
			{
				reader.ReadEndElement();
				flag = true;
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06002D2C RID: 11564 RVA: 0x000AE714 File Offset: 0x000AC914
		public static string CleanInvalidXmlChars(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			string text3;
			try
			{
				string text2 = "[^\\x09\\x0A\\x0D\\x20-\\xD7FF\\xE000-\\xFFFD\\x10000-x10FFFF]";
				text3 = Regex.Replace(text, text2, "");
			}
			catch
			{
				text3 = string.Empty;
			}
			return text3;
		}
	}
}
