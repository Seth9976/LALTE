using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text;
using Rewired.Utils.Interfaces;
using UnityEngine;

namespace Rewired.Utils.Libraries.TinyJson
{
	// Token: 0x02000480 RID: 1152
	public static class JsonWriter
	{
		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x06002EA9 RID: 11945 RVA: 0x00031CB3 File Offset: 0x0002FEB3
		private static Action<StringBuilder, object> wxdeupBiXBqXGjmMxXPMlNCQbhHeb
		{
			get
			{
				Action<StringBuilder, object> action;
				if ((action = JsonWriter.mvGyQHIbgfxrFWgtBMzjhAbYtwGC) == null)
				{
					action = (JsonWriter.mvGyQHIbgfxrFWgtBMzjhAbYtwGC = new Action<StringBuilder, object>(JsonWriter.ZfDYKhZtGmdnzGVEfZqtEbcWZXTe));
				}
				return action;
			}
		}

		// Token: 0x06002EAA RID: 11946 RVA: 0x00031CD0 File Offset: 0x0002FED0
		public static string ToJson(object item)
		{
			StringBuilder stringBuilder = new StringBuilder();
			JsonWriter.ZfDYKhZtGmdnzGVEfZqtEbcWZXTe(stringBuilder, item);
			return stringBuilder.ToString();
		}

		// Token: 0x06002EAB RID: 11947 RVA: 0x000B38B4 File Offset: 0x000B1AB4
		private static void ZfDYKhZtGmdnzGVEfZqtEbcWZXTe(StringBuilder A_0, object A_1)
		{
			if (A_1 == null)
			{
				A_0.Append("null");
				return;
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
			Type type = A_1.GetType();
			if (ReflectionTools.DoesTypeImplement(type, typeof(IExportToJson)))
			{
				((IExportToJson)A_1).WriteJson(A_0, JsonWriter.wxdeupBiXBqXGjmMxXPMlNCQbhHeb);
				return;
			}
			if (type == typeof(string))
			{
				A_0.Append('"');
				A_0.Append((string)A_1);
				A_0.Append('"');
				return;
			}
			if (type == typeof(int) || type == typeof(uint) || type == typeof(long) || type == typeof(ulong) || type == typeof(short) || type == typeof(ushort) || type == typeof(byte) || type == typeof(sbyte))
			{
				A_0.Append(A_1.ToString());
				return;
			}
			if (type == typeof(float))
			{
				A_0.Append(((float)A_1).ToString(CultureInfo.InvariantCulture));
				return;
			}
			if (type == typeof(double))
			{
				A_0.Append(((double)A_1).ToString(CultureInfo.InvariantCulture));
				return;
			}
			if (type == typeof(decimal))
			{
				A_0.Append(((decimal)A_1).ToString(CultureInfo.InvariantCulture));
				return;
			}
			if (type == typeof(bool))
			{
				A_0.Append(((bool)A_1) ? "true" : "false");
				return;
			}
			if (type == typeof(Guid))
			{
				JsonWriter.ZfDYKhZtGmdnzGVEfZqtEbcWZXTe(A_0, A_1.ToString());
				return;
			}
			if (ReflectionTools.IsEnum(type))
			{
				Type underlyingType = Enum.GetUnderlyingType(type);
				JsonWriter.ZfDYKhZtGmdnzGVEfZqtEbcWZXTe(A_0, Convert.ChangeType(A_1, underlyingType));
				return;
			}
			if (ReflectionTools.DoesTypeImplement(type, typeof(IList)))
			{
				A_0.Append('[');
				bool flag = true;
				IList list = A_1 as IList;
				for (int i = 0; i < list.Count; i++)
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						A_0.Append(',');
					}
					JsonWriter.ZfDYKhZtGmdnzGVEfZqtEbcWZXTe(A_0, list[i]);
				}
				A_0.Append(']');
				return;
			}
			if (ReflectionTools.IsGenericType(type) && ReflectionTools.DoesTypeImplement(type, typeof(IDictionary)))
			{
				Type type2 = ReflectionTools.GetGenericArguments(type)[0];
				bool flag2 = false;
				Type type3 = null;
				if (ReflectionTools.IsEnum(type2))
				{
					flag2 = true;
					type3 = ReflectionTools.GetUnderlyingEnumType(type2);
				}
				A_0.Append('{');
				IDictionary dictionary = A_1 as IDictionary;
				bool flag3 = true;
				foreach (object obj in dictionary.Keys)
				{
					if (flag3)
					{
						flag3 = false;
					}
					else
					{
						A_0.Append(',');
					}
					A_0.Append('"');
					A_0.Append(flag2 ? Convert.ChangeType(obj, type3).ToString() : obj.ToString());
					A_0.Append("\":");
					JsonWriter.ZfDYKhZtGmdnzGVEfZqtEbcWZXTe(A_0, dictionary[obj]);
				}
				A_0.Append('}');
				return;
			}
			A_0.Append('{');
			bool flag4 = true;
			foreach (FieldInfo fieldInfo in ReflectionTools.GetFields(type, ReflectionTools.BindingFlags.Instance | ReflectionTools.BindingFlags.Public | ReflectionTools.BindingFlags.NonPublic))
			{
				if (!fieldInfo.IsDefined(typeof(NonSerializedAttribute), true) && !fieldInfo.IsDefined(typeof(DoNotSerializeAttribute), true) && (fieldInfo.IsPublic || fieldInfo.IsDefined(typeof(SerializeAttribute), true) || fieldInfo.IsDefined(typeof(SerializeField), true)))
				{
					object value = fieldInfo.GetValue(A_1);
					if (value != null)
					{
						if (flag4)
						{
							flag4 = false;
						}
						else
						{
							A_0.Append(',');
						}
						A_0.Append('"');
						string text;
						if (!fieldInfo.IsDefined(typeof(SerializeAttribute), true) || string.IsNullOrEmpty(text = (CollectionTools.GetValue<object>(fieldInfo.GetCustomAttributes(typeof(SerializeAttribute), true), 0) as SerializeAttribute).Name))
						{
							text = fieldInfo.Name;
						}
						A_0.Append(text);
						A_0.Append("\":");
						JsonWriter.ZfDYKhZtGmdnzGVEfZqtEbcWZXTe(A_0, value);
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
						if (flag4)
						{
							flag4 = false;
						}
						else
						{
							A_0.Append(',');
						}
						A_0.Append('"');
						string text2;
						if (!propertyInfo.IsDefined(typeof(SerializeAttribute), true) || string.IsNullOrEmpty(text2 = (CollectionTools.GetValue<object>(propertyInfo.GetCustomAttributes(typeof(SerializeAttribute), true), 0) as SerializeAttribute).Name))
						{
							text2 = propertyInfo.Name;
						}
						A_0.Append(text2);
						A_0.Append("\":");
						JsonWriter.ZfDYKhZtGmdnzGVEfZqtEbcWZXTe(A_0, value2);
					}
				}
			}
			A_0.Append('}');
		}

		// Token: 0x04001B88 RID: 7048
		private static Action<StringBuilder, object> mvGyQHIbgfxrFWgtBMzjhAbYtwGC;
	}
}
