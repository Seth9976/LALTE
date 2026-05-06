using System;
using System.Collections;
using System.Collections.Generic;
using Rewired.Utils.Interfaces;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004DD RID: 1245
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	[CustomObfuscation(rename = false)]
	internal sealed class KeyedGetSetValueStore<TKey> : IEnumerable, IDictionary<TKey, object>, ICollection<KeyValuePair<TKey, object>>, IEnumerable<KeyValuePair<TKey, object>>
	{
		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x06003370 RID: 13168 RVA: 0x000366FE File Offset: 0x000348FE
		public int Count
		{
			get
			{
				return this.mtEACfwDZjfpNNRksLMRVbcKBNYp.Count;
			}
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06003371 RID: 13169 RVA: 0x0003670B File Offset: 0x0003490B
		public bool isReadOnlyCollection
		{
			get
			{
				return this.FsHfJNunXpPcuaEOlGwTwbbEEbfFA;
			}
		}

		// Token: 0x06003372 RID: 13170 RVA: 0x00036713 File Offset: 0x00034913
		public KeyedGetSetValueStore(Dictionary<TKey, object> A_1, bool A_2)
		{
			this.mtEACfwDZjfpNNRksLMRVbcKBNYp = A_1;
			this.FsHfJNunXpPcuaEOlGwTwbbEEbfFA = A_2;
		}

		// Token: 0x06003373 RID: 13171 RVA: 0x00036729 File Offset: 0x00034929
		public KeyedGetSetValueStore(bool A_1)
		{
			this.FsHfJNunXpPcuaEOlGwTwbbEEbfFA = A_1;
			this.mtEACfwDZjfpNNRksLMRVbcKBNYp = new Dictionary<TKey, object>();
		}

		// Token: 0x06003374 RID: 13172 RVA: 0x00036743 File Offset: 0x00034943
		public void AddItem<TValue>(TKey key, IGetSetValue<TValue> item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			this.KszEynymJDXMrjDRNZmjZNFbAdxCA();
			this.mtEACfwDZjfpNNRksLMRVbcKBNYp.Add(key, item);
		}

		// Token: 0x06003375 RID: 13173 RVA: 0x000BE46C File Offset: 0x000BC66C
		public IGetSetValue<TValue> GetItem<TValue>(TKey key)
		{
			object obj;
			IGetSetValue<TValue> getSetValue;
			if (!this.mtEACfwDZjfpNNRksLMRVbcKBNYp.TryGetValue(key, ref obj) || (getSetValue = obj as IGetSetValue<TValue>) == null)
			{
				KeyedGetSetValueStore<TKey>.GPXEEFazmggPCTCvLjFSHhHbtxgjB(key, typeof(TValue));
				return null;
			}
			return getSetValue;
		}

		// Token: 0x06003376 RID: 13174 RVA: 0x00036766 File Offset: 0x00034966
		public bool RemoveItem<TValue>(TKey key)
		{
			this.KszEynymJDXMrjDRNZmjZNFbAdxCA();
			return this.mtEACfwDZjfpNNRksLMRVbcKBNYp.Remove(key);
		}

		// Token: 0x06003377 RID: 13175 RVA: 0x0003677A File Offset: 0x0003497A
		public bool ContainsKey(TKey key)
		{
			return this.mtEACfwDZjfpNNRksLMRVbcKBNYp.ContainsKey(key);
		}

		// Token: 0x06003378 RID: 13176 RVA: 0x00036788 File Offset: 0x00034988
		public void Clear()
		{
			this.KszEynymJDXMrjDRNZmjZNFbAdxCA();
			this.mtEACfwDZjfpNNRksLMRVbcKBNYp.Clear();
		}

		// Token: 0x06003379 RID: 13177 RVA: 0x000BE4A8 File Offset: 0x000BC6A8
		public bool ContainsValue<TValue>(TKey key)
		{
			object obj;
			return this.mtEACfwDZjfpNNRksLMRVbcKBNYp.TryGetValue(key, ref obj) && obj is IGetSetValue<TValue>;
		}

		// Token: 0x0600337A RID: 13178 RVA: 0x000BE4D0 File Offset: 0x000BC6D0
		public TValue GetValue<TValue>(TKey key)
		{
			TValue tvalue;
			if (!this.TryGetValue<TValue>(key, out tvalue))
			{
				KeyedGetSetValueStore<TKey>.GPXEEFazmggPCTCvLjFSHhHbtxgjB(key, typeof(TValue));
			}
			return tvalue;
		}

		// Token: 0x0600337B RID: 13179 RVA: 0x0003679B File Offset: 0x0003499B
		public void SetValue<TValue>(TKey key, TValue value)
		{
			if (!this.TrySetValue<TValue>(key, value))
			{
				KeyedGetSetValueStore<TKey>.GPXEEFazmggPCTCvLjFSHhHbtxgjB(key, typeof(TValue));
			}
		}

		// Token: 0x0600337C RID: 13180 RVA: 0x000BE4FC File Offset: 0x000BC6FC
		public bool TryGetValue<TValue>(TKey key, out TValue value)
		{
			object obj;
			IGetValue<TValue> getValue;
			if (!this.mtEACfwDZjfpNNRksLMRVbcKBNYp.TryGetValue(key, ref obj) || (getValue = obj as IGetValue<TValue>) == null)
			{
				value = default(TValue);
				Logger.LogError(KeyedGetSetValueStore<TKey>.hkHPvXFieOrByZlpzfqmOwmnmgs(key, typeof(TValue)), true);
				return false;
			}
			value = getValue.GetValue();
			return true;
		}

		// Token: 0x0600337D RID: 13181 RVA: 0x000BE550 File Offset: 0x000BC750
		public bool TrySetValue<TValue>(TKey key, TValue value)
		{
			object obj;
			ISetValue<TValue> setValue;
			if (!this.mtEACfwDZjfpNNRksLMRVbcKBNYp.TryGetValue(key, ref obj) || (setValue = obj as GetSetValue<TValue>) == null)
			{
				Logger.LogError(KeyedGetSetValueStore<TKey>.hkHPvXFieOrByZlpzfqmOwmnmgs(key, typeof(TValue)), true);
				return false;
			}
			setValue.SetValue(value);
			return true;
		}

		// Token: 0x0600337E RID: 13182 RVA: 0x000367B7 File Offset: 0x000349B7
		private void KszEynymJDXMrjDRNZmjZNFbAdxCA()
		{
			if (this.FsHfJNunXpPcuaEOlGwTwbbEEbfFA)
			{
				throw new Exception("The collection is read-only.");
			}
		}

		// Token: 0x0600337F RID: 13183 RVA: 0x000367CC File Offset: 0x000349CC
		private static void GPXEEFazmggPCTCvLjFSHhHbtxgjB(TKey A_0, Type A_1)
		{
			throw new Exception(KeyedGetSetValueStore<TKey>.hkHPvXFieOrByZlpzfqmOwmnmgs(A_0, A_1));
		}

		// Token: 0x06003380 RID: 13184 RVA: 0x000BE598 File Offset: 0x000BC798
		private static string hkHPvXFieOrByZlpzfqmOwmnmgs(TKey A_0, Type A_1)
		{
			string[] array = new string[5];
			array[0] = "Value with key ";
			int num = 1;
			TKey tkey = A_0;
			array[num] = ((tkey != null) ? tkey.ToString() : null);
			array[2] = " of type ";
			array[3] = ((A_1 != null) ? A_1.ToString() : null);
			array[4] = " not found.";
			return string.Concat(array);
		}

		// Token: 0x06003381 RID: 13185 RVA: 0x000367DA File Offset: 0x000349DA
		void IDictionary<TKey, object>.Add(TKey A_1, object A_2)
		{
			this.KszEynymJDXMrjDRNZmjZNFbAdxCA();
			this.mtEACfwDZjfpNNRksLMRVbcKBNYp.Add(A_1, A_2);
		}

		// Token: 0x06003382 RID: 13186 RVA: 0x000367EF File Offset: 0x000349EF
		bool IDictionary<TKey, object>.ContainsKey(TKey A_1)
		{
			return this.ContainsKey(A_1);
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x06003383 RID: 13187 RVA: 0x000367F8 File Offset: 0x000349F8
		ICollection<TKey> IDictionary<TKey, object>.Keys
		{
			get
			{
				return this.mtEACfwDZjfpNNRksLMRVbcKBNYp.Keys;
			}
		}

		// Token: 0x06003384 RID: 13188 RVA: 0x00036766 File Offset: 0x00034966
		bool IDictionary<TKey, object>.Remove(TKey A_1)
		{
			this.KszEynymJDXMrjDRNZmjZNFbAdxCA();
			return this.mtEACfwDZjfpNNRksLMRVbcKBNYp.Remove(A_1);
		}

		// Token: 0x06003385 RID: 13189 RVA: 0x00036805 File Offset: 0x00034A05
		bool IDictionary<TKey, object>.TryGetValue(TKey A_1, out object A_2)
		{
			return this.mtEACfwDZjfpNNRksLMRVbcKBNYp.TryGetValue(A_1, ref A_2);
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x06003386 RID: 13190 RVA: 0x00036814 File Offset: 0x00034A14
		ICollection<object> IDictionary<TKey, object>.Values
		{
			get
			{
				return this.mtEACfwDZjfpNNRksLMRVbcKBNYp.Values;
			}
		}

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x06003387 RID: 13191 RVA: 0x00036821 File Offset: 0x00034A21
		// (set) Token: 0x06003388 RID: 13192 RVA: 0x0003682F File Offset: 0x00034A2F
		object IDictionary<TKey, object>.Item
		{
			get
			{
				return this.mtEACfwDZjfpNNRksLMRVbcKBNYp[A_1];
			}
			set
			{
				this.KszEynymJDXMrjDRNZmjZNFbAdxCA();
				this.mtEACfwDZjfpNNRksLMRVbcKBNYp[A_1] = value;
			}
		}

		// Token: 0x06003389 RID: 13193 RVA: 0x00036844 File Offset: 0x00034A44
		void ICollection<KeyValuePair<TKey, object>>.Add(KeyValuePair<TKey, object> A_1)
		{
			this.KszEynymJDXMrjDRNZmjZNFbAdxCA();
			this.mtEACfwDZjfpNNRksLMRVbcKBNYp.Add(A_1);
		}

		// Token: 0x0600338A RID: 13194 RVA: 0x00036858 File Offset: 0x00034A58
		void ICollection<KeyValuePair<TKey, object>>.Clear()
		{
			this.KszEynymJDXMrjDRNZmjZNFbAdxCA();
			this.mtEACfwDZjfpNNRksLMRVbcKBNYp.Clear();
		}

		// Token: 0x0600338B RID: 13195 RVA: 0x0003686B File Offset: 0x00034A6B
		bool ICollection<KeyValuePair<TKey, object>>.Contains(KeyValuePair<TKey, object> A_1)
		{
			return this.mtEACfwDZjfpNNRksLMRVbcKBNYp.Contains(A_1);
		}

		// Token: 0x0600338C RID: 13196 RVA: 0x00036879 File Offset: 0x00034A79
		void ICollection<KeyValuePair<TKey, object>>.CopyTo(KeyValuePair<TKey, object>[] A_1, int A_2)
		{
			this.mtEACfwDZjfpNNRksLMRVbcKBNYp.CopyTo(A_1, A_2);
		}

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x0600338D RID: 13197 RVA: 0x000366FE File Offset: 0x000348FE
		int ICollection<KeyValuePair<TKey, object>>.Count
		{
			get
			{
				return this.mtEACfwDZjfpNNRksLMRVbcKBNYp.Count;
			}
		}

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x0600338E RID: 13198 RVA: 0x0003670B File Offset: 0x0003490B
		bool ICollection<KeyValuePair<TKey, object>>.IsReadOnly
		{
			get
			{
				return this.FsHfJNunXpPcuaEOlGwTwbbEEbfFA;
			}
		}

		// Token: 0x0600338F RID: 13199 RVA: 0x00036888 File Offset: 0x00034A88
		bool ICollection<KeyValuePair<TKey, object>>.Remove(KeyValuePair<TKey, object> A_1)
		{
			this.KszEynymJDXMrjDRNZmjZNFbAdxCA();
			return this.mtEACfwDZjfpNNRksLMRVbcKBNYp.Remove(A_1);
		}

		// Token: 0x06003390 RID: 13200 RVA: 0x0003689C File Offset: 0x00034A9C
		IEnumerator<KeyValuePair<TKey, object>> IEnumerable<KeyValuePair<TKey, object>>.GetEnumerator()
		{
			return this.mtEACfwDZjfpNNRksLMRVbcKBNYp.GetEnumerator();
		}

		// Token: 0x06003391 RID: 13201 RVA: 0x0003689C File Offset: 0x00034A9C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.mtEACfwDZjfpNNRksLMRVbcKBNYp.GetEnumerator();
		}

		// Token: 0x04001D1F RID: 7455
		private readonly Dictionary<TKey, object> mtEACfwDZjfpNNRksLMRVbcKBNYp;

		// Token: 0x04001D20 RID: 7456
		private readonly bool FsHfJNunXpPcuaEOlGwTwbbEEbfFA;
	}
}
