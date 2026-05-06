using System;
using System.Collections;
using System.Collections.Generic;
using Rewired.Utils.Classes.Data;
using Rewired.Utils.Classes.Utility;

namespace Rewired.Utils
{
	// Token: 0x02000458 RID: 1112
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal static class CollectionTools
	{
		// Token: 0x06002C10 RID: 11280 RVA: 0x000AB0B0 File Offset: 0x000A92B0
		public static Dictionary<TValue, TKey> CreateInverseDictionary<TKey, TValue>(Dictionary<TKey, TValue> dict)
		{
			if (dict == null)
			{
				return null;
			}
			Dictionary<TValue, TKey> dictionary = new Dictionary<TValue, TKey>();
			foreach (KeyValuePair<TKey, TValue> keyValuePair in dict)
			{
				if (!dictionary.ContainsKey(keyValuePair.Value))
				{
					dictionary.Add(keyValuePair.Value, keyValuePair.Key);
				}
			}
			return dictionary;
		}

		// Token: 0x06002C11 RID: 11281 RVA: 0x000AB128 File Offset: 0x000A9328
		public static TReturn GetDictionaryValueSafe<TReturn>(Dictionary<string, object> dictionary, string key)
		{
			bool flag;
			return CollectionTools.GetDictionaryValueSafe<TReturn>(dictionary, key, out flag);
		}

		// Token: 0x06002C12 RID: 11282 RVA: 0x000AB140 File Offset: 0x000A9340
		public static TReturn GetDictionaryValueSafe<TReturn>(Dictionary<string, object> dictionary, string key, out bool success)
		{
			success = false;
			if (dictionary == null)
			{
				return default(TReturn);
			}
			object obj;
			if (!dictionary.TryGetValue(key, ref obj))
			{
				return default(TReturn);
			}
			if (!(obj is TReturn))
			{
				return default(TReturn);
			}
			success = true;
			return (TReturn)((object)obj);
		}

		// Token: 0x06002C13 RID: 11283 RVA: 0x000AB190 File Offset: 0x000A9390
		public static TValue GetDictionaryValueSafe<TKey, TValue>(Dictionary<TKey, TValue> dictionary, TKey key)
		{
			bool flag;
			return CollectionTools.GetDictionaryValueSafe<TKey, TValue>(dictionary, key, out flag);
		}

		// Token: 0x06002C14 RID: 11284 RVA: 0x000AB1A8 File Offset: 0x000A93A8
		public static TValue GetDictionaryValueSafe<TKey, TValue>(Dictionary<TKey, TValue> dictionary, TKey key, out bool success)
		{
			success = false;
			if (dictionary == null)
			{
				return default(TValue);
			}
			TValue tvalue;
			if (!dictionary.TryGetValue(key, ref tvalue))
			{
				return default(TValue);
			}
			success = true;
			return tvalue;
		}

		// Token: 0x06002C15 RID: 11285 RVA: 0x000AB1E0 File Offset: 0x000A93E0
		public static bool GetDictionaryValueSafe<TReturn>(Dictionary<string, object> dictionary, string key, ref TReturn value)
		{
			if (dictionary == null)
			{
				return false;
			}
			object obj;
			if (!dictionary.TryGetValue(key, ref obj))
			{
				return false;
			}
			if (obj == null)
			{
				try
				{
					value = (TReturn)((object)obj);
				}
				catch
				{
					return false;
				}
			}
			if (!(obj is TReturn))
			{
				return false;
			}
			value = (TReturn)((object)obj);
			return true;
		}

		// Token: 0x06002C16 RID: 11286 RVA: 0x000AB240 File Offset: 0x000A9440
		public static bool GetDictionaryValueSafe(Dictionary<string, object> dictionary, string key, Type type, ref object value)
		{
			if (dictionary == null || type == null)
			{
				return false;
			}
			object obj;
			if (!dictionary.TryGetValue(key, ref obj))
			{
				return false;
			}
			if (obj == null)
			{
				value = obj;
				return true;
			}
			if (!ReflectionTools.DoesTypeImplement(obj.GetType(), type))
			{
				return false;
			}
			value = obj;
			return true;
		}

		// Token: 0x06002C17 RID: 11287 RVA: 0x000AB280 File Offset: 0x000A9480
		public static bool GetDictionaryValueSafe_float(Dictionary<string, object> dictionary, string key, ref float value)
		{
			if (dictionary == null)
			{
				return false;
			}
			object obj;
			if (!dictionary.TryGetValue(key, ref obj))
			{
				return false;
			}
			if (obj is float)
			{
				value = (float)obj;
				return true;
			}
			if (obj is int)
			{
				value = (float)((int)obj);
				return true;
			}
			if (obj is double)
			{
				value = (float)((double)obj);
				return true;
			}
			return false;
		}

		// Token: 0x06002C18 RID: 11288 RVA: 0x000AB2D8 File Offset: 0x000A94D8
		public static bool GetDictionaryValueSafe_int(Dictionary<string, object> dictionary, string key, ref int value)
		{
			if (dictionary == null)
			{
				return false;
			}
			object obj;
			if (!dictionary.TryGetValue(key, ref obj))
			{
				return false;
			}
			if (obj is float)
			{
				value = (int)((float)obj);
				return true;
			}
			if (obj is int)
			{
				value = (int)obj;
				return true;
			}
			if (obj is double)
			{
				value = (int)((double)obj);
				return true;
			}
			return false;
		}

		// Token: 0x06002C19 RID: 11289 RVA: 0x0002FF64 File Offset: 0x0002E164
		public static void AddValueSafe(Dictionary<string, object> data, string key, object value)
		{
			if (data == null || string.IsNullOrEmpty(key))
			{
				return;
			}
			if (value == null)
			{
				if (data.ContainsKey(key))
				{
					data.Remove(key);
				}
				return;
			}
			if (data.ContainsKey(key))
			{
				data[key] = value;
				return;
			}
			data.Add(key, value);
		}

		// Token: 0x06002C1A RID: 11290 RVA: 0x000AB330 File Offset: 0x000A9530
		public static T GetValue<T>(IEnumerable<T> enumerable, int index)
		{
			IEnumerator<T> enumerator = enumerable.GetEnumerator();
			int num = 0;
			while (enumerator.MoveNext())
			{
				if (num == index)
				{
					return enumerator.Current;
				}
				num++;
			}
			return default(T);
		}

		// Token: 0x06002C1B RID: 11291 RVA: 0x000AB368 File Offset: 0x000A9568
		public static T GetValue<T>(IEnumerable enumerable, int index)
		{
			IEnumerator enumerator = enumerable.GetEnumerator();
			int num = 0;
			while (enumerator.MoveNext())
			{
				if (num == index)
				{
					return (T)((object)enumerator.Current);
				}
				num++;
			}
			return default(T);
		}

		// Token: 0x06002C1C RID: 11292 RVA: 0x000AB3A8 File Offset: 0x000A95A8
		public static void Enqueue<T>(IObjectPool<T> pool, RingBuffer<T> buffer, T item, out bool overrun)
		{
			int count = buffer.Count;
			int capacity = buffer.Capacity;
			if (count == capacity)
			{
				pool.Return(buffer.Dequeue());
				overrun = true;
			}
			else
			{
				overrun = false;
			}
			buffer.Enqueue(item);
		}

		// Token: 0x06002C1D RID: 11293 RVA: 0x000AB3E4 File Offset: 0x000A95E4
		public static void Clear<T>(IObjectPool<T> pool, RingBuffer<T> buffer)
		{
			int count = buffer.Count;
			for (int i = 0; i < count; i++)
			{
				pool.Return(buffer[i]);
			}
			buffer.Clear();
		}
	}
}
