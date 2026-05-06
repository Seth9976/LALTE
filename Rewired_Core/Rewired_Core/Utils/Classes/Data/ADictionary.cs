using System;
using System.Collections;
using System.Collections.Generic;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004A5 RID: 1189
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal class ADictionary<TKey, TValue> : IEnumerable, IDictionary, ICollection, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>
	{
		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x06002FE3 RID: 12259 RVA: 0x00032E08 File Offset: 0x00031008
		public int Count
		{
			get
			{
				return this._count - this.fDUfIlkqLyHrgEbJipRWgplQbjpvb;
			}
		}

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x06002FE4 RID: 12260 RVA: 0x00032E17 File Offset: 0x00031017
		public int TotalCount
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x06002FE5 RID: 12261 RVA: 0x00032E1F File Offset: 0x0003101F
		public ADictionary<TKey, TValue>.KeyCollection Keys
		{
			get
			{
				if (this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ == null)
				{
					this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ = new ADictionary<TKey, TValue>.KeyCollection(this);
				}
				return this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ;
			}
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x06002FE6 RID: 12262 RVA: 0x00032E3B File Offset: 0x0003103B
		public ADictionary<TKey, TValue>.ValueCollection Values
		{
			get
			{
				if (this.WPbQLgVnTZAoicpxHVoxMhyYhOHUA == null)
				{
					this.WPbQLgVnTZAoicpxHVoxMhyYhOHUA = new ADictionary<TKey, TValue>.ValueCollection(this);
				}
				return this.WPbQLgVnTZAoicpxHVoxMhyYhOHUA;
			}
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06002FE7 RID: 12263 RVA: 0x00032E57 File Offset: 0x00031057
		// (set) Token: 0x06002FE8 RID: 12264 RVA: 0x00032E5F File Offset: 0x0003105F
		public IEqualityComparer<TKey> KeyComparer
		{
			get
			{
				return this.mZvKpQPeFmyLMoVuQSqMvZUfqofC;
			}
			set
			{
				if (value == null)
				{
					value = EqualityComparerNoAlloc<TKey>.Default;
				}
				this.mZvKpQPeFmyLMoVuQSqMvZUfqofC = value;
			}
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06002FE9 RID: 12265 RVA: 0x00032E72 File Offset: 0x00031072
		// (set) Token: 0x06002FEA RID: 12266 RVA: 0x00032E7A File Offset: 0x0003107A
		public IEqualityComparer<TValue> ValueComparer
		{
			get
			{
				return this.WlwgksApbsyeduSWJoNVeeOgWIDlb;
			}
			set
			{
				if (value == null)
				{
					value = EqualityComparerNoAlloc<TValue>.Default;
				}
				this.WlwgksApbsyeduSWJoNVeeOgWIDlb = value;
			}
		}

		// Token: 0x17000A72 RID: 2674
		public TValue this[TKey key]
		{
			get
			{
				int num = this.IndexOfKey(key);
				if (num < 0)
				{
					string text = "Key \"";
					TKey tkey = key;
					throw new KeyNotFoundException(text + ((tkey != null) ? tkey.ToString() : null) + " does not exist.");
				}
				return this._entries[num].value;
			}
			set
			{
				this.EOlTtxYxcwWCmyoymcrnbqXQeNhO(key, value, false);
			}
		}

		// Token: 0x06002FED RID: 12269 RVA: 0x00032E98 File Offset: 0x00031098
		public ADictionary()
			: this(0, null, null)
		{
		}

		// Token: 0x06002FEE RID: 12270 RVA: 0x00032EA3 File Offset: 0x000310A3
		public ADictionary(IEqualityComparer<TKey> A_1)
			: this(0, A_1, null)
		{
		}

		// Token: 0x06002FEF RID: 12271 RVA: 0x00032EAE File Offset: 0x000310AE
		public ADictionary(IEqualityComparer<TKey> A_1, IEqualityComparer<TValue> A_2)
			: this(0, A_1, A_2)
		{
		}

		// Token: 0x06002FF0 RID: 12272 RVA: 0x00032EB9 File Offset: 0x000310B9
		public ADictionary(int A_1)
			: this(A_1, null, null)
		{
		}

		// Token: 0x06002FF1 RID: 12273 RVA: 0x00032EC4 File Offset: 0x000310C4
		public ADictionary(int A_1, IEqualityComparer<TKey> A_2)
			: this(A_1, A_2, null)
		{
		}

		// Token: 0x06002FF2 RID: 12274 RVA: 0x000B5AB4 File Offset: 0x000B3CB4
		public ADictionary(int A_1, IEqualityComparer<TKey> A_2, IEqualityComparer<TValue> A_3)
		{
			if (A_1 < 0)
			{
				throw new ArgumentOutOfRangeException("capacity");
			}
			if (A_1 > 0)
			{
				this.ghcFXaeluEzFoqotslqiBdlfTausB(A_1);
			}
			this.mZvKpQPeFmyLMoVuQSqMvZUfqofC = A_2 ?? EqualityComparerNoAlloc<TKey>.Default;
			this.WlwgksApbsyeduSWJoNVeeOgWIDlb = A_3 ?? EqualityComparerNoAlloc<TValue>.Default;
		}

		// Token: 0x06002FF3 RID: 12275 RVA: 0x00032ECF File Offset: 0x000310CF
		public ADictionary(IDictionary<TKey, TValue> A_1)
			: this(A_1, null, null)
		{
		}

		// Token: 0x06002FF4 RID: 12276 RVA: 0x00032EDA File Offset: 0x000310DA
		public ADictionary(IDictionary<TKey, TValue> A_1, IEqualityComparer<TKey> A_2)
			: this(A_1, A_2, null)
		{
		}

		// Token: 0x06002FF5 RID: 12277 RVA: 0x000B5B0C File Offset: 0x000B3D0C
		public ADictionary(IDictionary<TKey, TValue> A_1, IEqualityComparer<TKey> A_2, IEqualityComparer<TValue> A_3)
			: this((A_1 != null) ? A_1.Count : 0, A_2)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			foreach (KeyValuePair<TKey, TValue> keyValuePair in A_1)
			{
				this.Add(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x06002FF6 RID: 12278 RVA: 0x00032EE5 File Offset: 0x000310E5
		public void Add(TKey key, TValue value)
		{
			this.EOlTtxYxcwWCmyoymcrnbqXQeNhO(key, value, true);
		}

		// Token: 0x06002FF7 RID: 12279 RVA: 0x000B5B84 File Offset: 0x000B3D84
		public void Clear()
		{
			if (this._count > 0)
			{
				for (int i = 0; i < this.GemrKjAljYmWJpXjnbSklvAtQsSf.Length; i++)
				{
					this.GemrKjAljYmWJpXjnbSklvAtQsSf[i] = -1;
				}
				Array.Clear(this._entries, 0, this._count);
				this.vYLgysAHQXkBCQsxhsWVmegouBKSA = -1;
				this._count = 0;
				this.fDUfIlkqLyHrgEbJipRWgplQbjpvb = 0;
				this.GbErsfmQpTDLgUhXDBIsnWsSeWvR++;
				this.MnjfOyiyJDpeXZSySJUgqPMcSChc++;
			}
		}

		// Token: 0x06002FF8 RID: 12280 RVA: 0x00032EF0 File Offset: 0x000310F0
		public bool ContainsKey(TKey key)
		{
			return this.IndexOfKey(key) >= 0;
		}

		// Token: 0x06002FF9 RID: 12281 RVA: 0x00032EFF File Offset: 0x000310FF
		public bool ContainsValue(TValue value)
		{
			return this.IndexOfValue(value) >= 0;
		}

		// Token: 0x06002FFA RID: 12282 RVA: 0x00032F0E File Offset: 0x0003110E
		public ADictionary<TKey, TValue>.Enumerator GetEnumerator()
		{
			return new ADictionary<TKey, TValue>.Enumerator(this, 2);
		}

		// Token: 0x06002FFB RID: 12283 RVA: 0x000B5BFC File Offset: 0x000B3DFC
		public bool Remove(TKey key)
		{
			if (!ADictionary<TKey, TValue>.cKgjtzJxJLCNNgkDuOMmSlIJHpEy && key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (this.GemrKjAljYmWJpXjnbSklvAtQsSf != null)
			{
				int num = this.mZvKpQPeFmyLMoVuQSqMvZUfqofC.GetHashCode(key) & int.MaxValue;
				int num2 = num % this.GemrKjAljYmWJpXjnbSklvAtQsSf.Length;
				int num3 = -1;
				for (int i = this.GemrKjAljYmWJpXjnbSklvAtQsSf[num2]; i >= 0; i = this._entries[i].next)
				{
					if (this._entries[i].hashCode == num && this.mZvKpQPeFmyLMoVuQSqMvZUfqofC.Equals(this._entries[i].key, key))
					{
						if (num3 < 0)
						{
							this.GemrKjAljYmWJpXjnbSklvAtQsSf[num2] = this._entries[i].next;
						}
						else
						{
							this._entries[num3].next = this._entries[i].next;
						}
						this._entries[i].hashCode = -1;
						this._entries[i].next = this.vYLgysAHQXkBCQsxhsWVmegouBKSA;
						this._entries[i].key = default(TKey);
						this._entries[i].value = default(TValue);
						this.vYLgysAHQXkBCQsxhsWVmegouBKSA = i;
						this.fDUfIlkqLyHrgEbJipRWgplQbjpvb++;
						this.GbErsfmQpTDLgUhXDBIsnWsSeWvR++;
						return true;
					}
					num3 = i;
				}
			}
			return false;
		}

		// Token: 0x06002FFC RID: 12284 RVA: 0x000B5D70 File Offset: 0x000B3F70
		public bool TryGetValue(TKey key, out TValue value)
		{
			int num = this.IndexOfKey(key);
			if (num >= 0)
			{
				value = this._entries[num].value;
				return true;
			}
			value = default(TValue);
			return false;
		}

		// Token: 0x06002FFD RID: 12285 RVA: 0x000B5DAC File Offset: 0x000B3FAC
		public TValue GetValueSafe(TKey key)
		{
			int num = this.IndexOfKey(key);
			if (num >= 0)
			{
				return this._entries[num].value;
			}
			return default(TValue);
		}

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x06002FFE RID: 12286 RVA: 0x000B5DE0 File Offset: 0x000B3FE0
		public int IndexOfFirst
		{
			get
			{
				for (int i = 0; i < this._count; i++)
				{
					if (this._entries[i].hashCode >= 0)
					{
						return i;
					}
				}
				return -1;
			}
		}

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x06002FFF RID: 12287 RVA: 0x000B5E18 File Offset: 0x000B4018
		public int IndexOfLast
		{
			get
			{
				for (int i = this._count - 1; i >= 0; i--)
				{
					if (this._entries[i].hashCode >= 0)
					{
						return i;
					}
				}
				return -1;
			}
		}

		// Token: 0x06003000 RID: 12288 RVA: 0x000B5E50 File Offset: 0x000B4050
		public int IndexOfKey(TKey key)
		{
			if (!ADictionary<TKey, TValue>.cKgjtzJxJLCNNgkDuOMmSlIJHpEy && key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (this.GemrKjAljYmWJpXjnbSklvAtQsSf != null)
			{
				int num = this.mZvKpQPeFmyLMoVuQSqMvZUfqofC.GetHashCode(key) & int.MaxValue;
				for (int i = this.GemrKjAljYmWJpXjnbSklvAtQsSf[num % this.GemrKjAljYmWJpXjnbSklvAtQsSf.Length]; i >= 0; i = this._entries[i].next)
				{
					if (this._entries[i].hashCode == num && this.mZvKpQPeFmyLMoVuQSqMvZUfqofC.Equals(this._entries[i].key, key))
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06003001 RID: 12289 RVA: 0x000B5EF4 File Offset: 0x000B40F4
		public int IndexOfValue(TValue value)
		{
			ADictionary<TKey, TValue>.Entry[] entries = this._entries;
			if (!ADictionary<TKey, TValue>.GaEWJeLfLFNiOAbtUOCHiXkgOmke && value == null)
			{
				for (int i = 0; i < this._count; i++)
				{
					if (entries[i].hashCode >= 0 && entries[i].value == null)
					{
						return i;
					}
				}
			}
			else
			{
				IEqualityComparer<TValue> wlwgksApbsyeduSWJoNVeeOgWIDlb = this.WlwgksApbsyeduSWJoNVeeOgWIDlb;
				for (int j = 0; j < this._count; j++)
				{
					if (entries[j].hashCode >= 0 && wlwgksApbsyeduSWJoNVeeOgWIDlb.Equals(entries[j].value, value))
					{
						return j;
					}
				}
			}
			return -1;
		}

		// Token: 0x06003002 RID: 12290 RVA: 0x00032F17 File Offset: 0x00031117
		public bool IsValidAt(int index)
		{
			return index < this._count && this._entries[index].hashCode >= 0;
		}

		// Token: 0x06003003 RID: 12291 RVA: 0x000B5F90 File Offset: 0x000B4190
		public TKey GetKeyAt(int index)
		{
			if (index >= this._count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (this._entries[index].hashCode < 0)
			{
				throw new ArgumentException("index points to an invalid entry.");
			}
			return this._entries[index].key;
		}

		// Token: 0x06003004 RID: 12292 RVA: 0x000B5FE4 File Offset: 0x000B41E4
		public TValue GetValueAt(int index)
		{
			if (index >= this._count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (this._entries[index].hashCode < 0)
			{
				throw new ArgumentException("index points to an invalid entry.");
			}
			return this._entries[index].value;
		}

		// Token: 0x06003005 RID: 12293 RVA: 0x000B6038 File Offset: 0x000B4238
		public KeyValuePair<TKey, TValue> GetEntryAt(int index)
		{
			if (index >= this._count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (this._entries[index].hashCode < 0)
			{
				throw new ArgumentException("index points to an invalid entry.");
			}
			return new KeyValuePair<TKey, TValue>(this._entries[index].key, this._entries[index].value);
		}

		// Token: 0x06003006 RID: 12294 RVA: 0x00032F3B File Offset: 0x0003113B
		public bool TryGetKeyAt(int index, out TKey key)
		{
			if (index >= this._count || this._entries[index].hashCode < 0)
			{
				key = default(TKey);
				return false;
			}
			key = this._entries[index].key;
			return true;
		}

		// Token: 0x06003007 RID: 12295 RVA: 0x00032F7B File Offset: 0x0003117B
		public bool TryGetValueAt(int index, out TValue value)
		{
			if (index >= this._count || this._entries[index].hashCode < 0)
			{
				value = default(TValue);
				return false;
			}
			value = this._entries[index].value;
			return true;
		}

		// Token: 0x06003008 RID: 12296 RVA: 0x000B60A0 File Offset: 0x000B42A0
		public bool TryGetEntryAt(int index, out KeyValuePair<TKey, TValue> entry)
		{
			if (index >= this._count || this._entries[index].hashCode < 0)
			{
				entry = default(KeyValuePair<TKey, TValue>);
				return false;
			}
			entry = new KeyValuePair<TKey, TValue>(this._entries[index].key, this._entries[index].value);
			return true;
		}

		// Token: 0x06003009 RID: 12297 RVA: 0x00032FBB File Offset: 0x000311BB
		public bool GetNextIndex(ref int index)
		{
			index++;
			if (index >= this._count)
			{
				return false;
			}
			while (index < this._count)
			{
				if (this._entries[index].hashCode >= 0)
				{
					return true;
				}
				index++;
			}
			return false;
		}

		// Token: 0x0600300A RID: 12298 RVA: 0x00032FF7 File Offset: 0x000311F7
		public int GetNextIndex(int index)
		{
			index++;
			if (index >= this._count)
			{
				return -1;
			}
			while (index < this._count)
			{
				if (this._entries[index].hashCode >= 0)
				{
					return index;
				}
				index++;
			}
			return -1;
		}

		// Token: 0x0600300B RID: 12299 RVA: 0x000B6104 File Offset: 0x000B4304
		public bool GetNextKey(ref int index, out TKey key)
		{
			index++;
			if (index >= this._count)
			{
				key = default(TKey);
				return false;
			}
			while (index < this._count)
			{
				if (this._entries[index].hashCode >= 0)
				{
					key = this._entries[index].key;
					return true;
				}
				index++;
			}
			key = default(TKey);
			return false;
		}

		// Token: 0x0600300C RID: 12300 RVA: 0x000B6174 File Offset: 0x000B4374
		public bool GetNextValue(ref int index, out TValue value)
		{
			index++;
			if (index >= this._count)
			{
				value = default(TValue);
				return false;
			}
			while (index < this._count)
			{
				if (this._entries[index].hashCode >= 0)
				{
					value = this._entries[index].value;
					return true;
				}
				index++;
			}
			value = default(TValue);
			return false;
		}

		// Token: 0x0600300D RID: 12301 RVA: 0x000B61E4 File Offset: 0x000B43E4
		public bool GetNextEntry(ref int index, out KeyValuePair<TKey, TValue> entry)
		{
			index++;
			if (index >= this._count)
			{
				entry = default(KeyValuePair<TKey, TValue>);
				return false;
			}
			while (index < this._count)
			{
				if (this._entries[index].hashCode >= 0)
				{
					entry = new KeyValuePair<TKey, TValue>(this._entries[index].key, this._entries[index].value);
					return true;
				}
				index++;
			}
			entry = default(KeyValuePair<TKey, TValue>);
			return false;
		}

		// Token: 0x0600300E RID: 12302 RVA: 0x0003302E File Offset: 0x0003122E
		public bool GetPreviousIndex(ref int index)
		{
			index--;
			if (index >= this._count)
			{
				return false;
			}
			while (index >= 0)
			{
				if (this._entries[index].hashCode >= 0)
				{
					return true;
				}
				index--;
			}
			return false;
		}

		// Token: 0x0600300F RID: 12303 RVA: 0x00033065 File Offset: 0x00031265
		public int GetPreviousIndex(int index)
		{
			index--;
			if (index >= this._count)
			{
				return -1;
			}
			while (index >= 0)
			{
				if (this._entries[index].hashCode >= 0)
				{
					return index;
				}
				index--;
			}
			return -1;
		}

		// Token: 0x06003010 RID: 12304 RVA: 0x000B6268 File Offset: 0x000B4468
		public bool GetPreviousKey(ref int index, out TKey key)
		{
			index--;
			if (index >= this._count)
			{
				key = default(TKey);
				return false;
			}
			while (index >= 0)
			{
				if (this._entries[index].hashCode >= 0)
				{
					key = this._entries[index].key;
					return true;
				}
				index--;
			}
			key = default(TKey);
			return false;
		}

		// Token: 0x06003011 RID: 12305 RVA: 0x000B62D0 File Offset: 0x000B44D0
		public bool GetPreviousValue(ref int index, out TValue value)
		{
			index--;
			if (index >= this._count)
			{
				value = default(TValue);
				return false;
			}
			while (index >= 0)
			{
				if (this._entries[index].hashCode >= 0)
				{
					value = this._entries[index].value;
					return true;
				}
				index--;
			}
			value = default(TValue);
			return false;
		}

		// Token: 0x06003012 RID: 12306 RVA: 0x000B6338 File Offset: 0x000B4538
		public bool GetPreviousEntry(ref int index, out KeyValuePair<TKey, TValue> entry)
		{
			index--;
			if (index >= this._count)
			{
				entry = default(KeyValuePair<TKey, TValue>);
				return false;
			}
			while (index >= 0)
			{
				if (this._entries[index].hashCode >= 0)
				{
					entry = new KeyValuePair<TKey, TValue>(this._entries[index].key, this._entries[index].value);
					return true;
				}
				index--;
			}
			entry = default(KeyValuePair<TKey, TValue>);
			return false;
		}

		// Token: 0x06003013 RID: 12307 RVA: 0x000B63B8 File Offset: 0x000B45B8
		public bool RemoveAt(int index)
		{
			if (index >= this._count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (this._entries[index].hashCode < 0)
			{
				return false;
			}
			this.Remove(this._entries[index].key);
			return true;
		}

		// Token: 0x06003014 RID: 12308 RVA: 0x000B6408 File Offset: 0x000B4608
		private void CopyTo(KeyValuePair<TKey, TValue>[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0 || index > array.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (array.Length - index < this.Count)
			{
				throw new Exception();
			}
			int count = this._count;
			ADictionary<TKey, TValue>.Entry[] entries = this._entries;
			for (int i = 0; i < count; i++)
			{
				if (entries[i].hashCode >= 0)
				{
					array[index++] = new KeyValuePair<TKey, TValue>(entries[i].key, entries[i].value);
				}
			}
		}

		// Token: 0x06003015 RID: 12309 RVA: 0x000B64A0 File Offset: 0x000B46A0
		private void ghcFXaeluEzFoqotslqiBdlfTausB(int A_1)
		{
			int num = mjXnVADizIObBuWQuhjBnZWcRbvB.XIiUcqEzETQViIPWobbOVmxYSFJr(A_1);
			this.GemrKjAljYmWJpXjnbSklvAtQsSf = new int[num];
			for (int i = 0; i < this.GemrKjAljYmWJpXjnbSklvAtQsSf.Length; i++)
			{
				this.GemrKjAljYmWJpXjnbSklvAtQsSf[i] = -1;
			}
			this._entries = new ADictionary<TKey, TValue>.Entry[num];
			this.vYLgysAHQXkBCQsxhsWVmegouBKSA = -1;
		}

		// Token: 0x06003016 RID: 12310 RVA: 0x000B64F0 File Offset: 0x000B46F0
		private void EOlTtxYxcwWCmyoymcrnbqXQeNhO(TKey A_1, TValue A_2, bool A_3)
		{
			if (!ADictionary<TKey, TValue>.cKgjtzJxJLCNNgkDuOMmSlIJHpEy && A_1 == null)
			{
				throw new ArgumentNullException("key");
			}
			if (this.GemrKjAljYmWJpXjnbSklvAtQsSf == null)
			{
				this.ghcFXaeluEzFoqotslqiBdlfTausB(0);
			}
			int num = this.mZvKpQPeFmyLMoVuQSqMvZUfqofC.GetHashCode(A_1) & int.MaxValue;
			int num2 = num % this.GemrKjAljYmWJpXjnbSklvAtQsSf.Length;
			int i = this.GemrKjAljYmWJpXjnbSklvAtQsSf[num2];
			while (i >= 0)
			{
				if (this._entries[i].hashCode == num && this.mZvKpQPeFmyLMoVuQSqMvZUfqofC.Equals(this._entries[i].key, A_1))
				{
					if (A_3)
					{
						throw new ArgumentException("An element with the same key already exists in the dictionary.");
					}
					this._entries[i].value = A_2;
					this.GbErsfmQpTDLgUhXDBIsnWsSeWvR++;
					return;
				}
				else
				{
					i = this._entries[i].next;
				}
			}
			int count;
			if (this.fDUfIlkqLyHrgEbJipRWgplQbjpvb > 0)
			{
				count = this.vYLgysAHQXkBCQsxhsWVmegouBKSA;
				this.vYLgysAHQXkBCQsxhsWVmegouBKSA = this._entries[count].next;
				this.fDUfIlkqLyHrgEbJipRWgplQbjpvb--;
			}
			else
			{
				if (this._count == this._entries.Length)
				{
					this.mpemDVMEtgoVZltVNbFRkpZtiaWN();
					num2 = num % this.GemrKjAljYmWJpXjnbSklvAtQsSf.Length;
				}
				count = this._count;
				this._count++;
			}
			this._entries[count].hashCode = num;
			this._entries[count].next = this.GemrKjAljYmWJpXjnbSklvAtQsSf[num2];
			this._entries[count].key = A_1;
			this._entries[count].value = A_2;
			this.GemrKjAljYmWJpXjnbSklvAtQsSf[num2] = count;
			this.GbErsfmQpTDLgUhXDBIsnWsSeWvR++;
			this.MnjfOyiyJDpeXZSySJUgqPMcSChc++;
		}

		// Token: 0x06003017 RID: 12311 RVA: 0x00033097 File Offset: 0x00031297
		private void mpemDVMEtgoVZltVNbFRkpZtiaWN()
		{
			this.mpemDVMEtgoVZltVNbFRkpZtiaWN(mjXnVADizIObBuWQuhjBnZWcRbvB.lmJEalJLhDlsRAHZfyVqUBDFoMjCA(this._count), false);
		}

		// Token: 0x06003018 RID: 12312 RVA: 0x000B66A8 File Offset: 0x000B48A8
		private void mpemDVMEtgoVZltVNbFRkpZtiaWN(int A_1, bool A_2)
		{
			int[] array = new int[A_1];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = -1;
			}
			ADictionary<TKey, TValue>.Entry[] array2 = new ADictionary<TKey, TValue>.Entry[A_1];
			Array.Copy(this._entries, 0, array2, 0, this._count);
			if (A_2)
			{
				for (int j = 0; j < this._count; j++)
				{
					if (array2[j].hashCode != -1)
					{
						array2[j].hashCode = this.mZvKpQPeFmyLMoVuQSqMvZUfqofC.GetHashCode(array2[j].key) & int.MaxValue;
					}
				}
			}
			for (int k = 0; k < this._count; k++)
			{
				if (array2[k].hashCode >= 0)
				{
					int num = array2[k].hashCode % A_1;
					array2[k].next = array[num];
					array[num] = k;
				}
			}
			this.GemrKjAljYmWJpXjnbSklvAtQsSf = array;
			this._entries = array2;
		}

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x06003019 RID: 12313 RVA: 0x00032E1F File Offset: 0x0003101F
		ICollection<TKey> IDictionary<TKey, TValue>.Keys
		{
			get
			{
				if (this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ == null)
				{
					this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ = new ADictionary<TKey, TValue>.KeyCollection(this);
				}
				return this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ;
			}
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x0600301A RID: 12314 RVA: 0x00032E3B File Offset: 0x0003103B
		ICollection<TValue> IDictionary<TKey, TValue>.Values
		{
			get
			{
				if (this.WPbQLgVnTZAoicpxHVoxMhyYhOHUA == null)
				{
					this.WPbQLgVnTZAoicpxHVoxMhyYhOHUA = new ADictionary<TKey, TValue>.ValueCollection(this);
				}
				return this.WPbQLgVnTZAoicpxHVoxMhyYhOHUA;
			}
		}

		// Token: 0x0600301B RID: 12315 RVA: 0x000330AB File Offset: 0x000312AB
		IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
		{
			return new ADictionary<TKey, TValue>.Enumerator(this, 2);
		}

		// Token: 0x0600301C RID: 12316 RVA: 0x000330B9 File Offset: 0x000312B9
		void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> A_1)
		{
			this.Add(A_1.Key, A_1.Value);
		}

		// Token: 0x0600301D RID: 12317 RVA: 0x000B6790 File Offset: 0x000B4990
		bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> A_1)
		{
			int num = this.IndexOfKey(A_1.Key);
			return num >= 0 && this.WlwgksApbsyeduSWJoNVeeOgWIDlb.Equals(this._entries[num].value, A_1.Value);
		}

		// Token: 0x0600301E RID: 12318 RVA: 0x000B67D8 File Offset: 0x000B49D8
		bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> A_1)
		{
			int num = this.IndexOfKey(A_1.Key);
			if (num >= 0 && this.WlwgksApbsyeduSWJoNVeeOgWIDlb.Equals(this._entries[num].value, A_1.Value))
			{
				this.Remove(A_1.Key);
				return true;
			}
			return false;
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x0600301F RID: 12319 RVA: 0x00012B63 File Offset: 0x00010D63
		bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06003020 RID: 12320 RVA: 0x000330CF File Offset: 0x000312CF
		void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] A_1, int A_2)
		{
			this.CopyTo(A_1, A_2);
		}

		// Token: 0x06003021 RID: 12321 RVA: 0x000B6830 File Offset: 0x000B4A30
		void ICollection.CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new Exception();
			}
			if (array.GetLowerBound(0) != 0)
			{
				throw new Exception();
			}
			if (index < 0 || index > array.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (array.Length - index < this.Count)
			{
				throw new Exception();
			}
			KeyValuePair<TKey, TValue>[] array2 = array as KeyValuePair<TKey, TValue>[];
			if (array2 != null)
			{
				this.CopyTo(array2, index);
				return;
			}
			if (array is DictionaryEntry[])
			{
				DictionaryEntry[] array3 = array as DictionaryEntry[];
				ADictionary<TKey, TValue>.Entry[] entries = this._entries;
				for (int i = 0; i < this._count; i++)
				{
					if (entries[i].hashCode >= 0)
					{
						array3[index++] = new DictionaryEntry(entries[i].key, entries[i].value);
					}
				}
				return;
			}
			object[] array4 = array as object[];
			if (array4 == null)
			{
				throw new Exception();
			}
			try
			{
				int count = this._count;
				ADictionary<TKey, TValue>.Entry[] entries2 = this._entries;
				for (int j = 0; j < count; j++)
				{
					if (entries2[j].hashCode >= 0)
					{
						array4[index++] = new KeyValuePair<TKey, TValue>(entries2[j].key, entries2[j].value);
					}
				}
			}
			catch (ArrayTypeMismatchException)
			{
				throw new Exception();
			}
		}

		// Token: 0x06003022 RID: 12322 RVA: 0x000330AB File Offset: 0x000312AB
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new ADictionary<TKey, TValue>.Enumerator(this, 2);
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06003023 RID: 12323 RVA: 0x00012B63 File Offset: 0x00010D63
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06003024 RID: 12324 RVA: 0x000330D9 File Offset: 0x000312D9
		object ICollection.SyncRoot
		{
			get
			{
				return this.RaxCpRjuDMkzrWSCCEVMcFVFWbuUB;
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x06003025 RID: 12325 RVA: 0x00012B63 File Offset: 0x00010D63
		bool IDictionary.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x06003026 RID: 12326 RVA: 0x00012B63 File Offset: 0x00010D63
		bool IDictionary.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x06003027 RID: 12327 RVA: 0x000330E1 File Offset: 0x000312E1
		ICollection IDictionary.Keys
		{
			get
			{
				return this.Keys;
			}
		}

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06003028 RID: 12328 RVA: 0x000330E9 File Offset: 0x000312E9
		ICollection IDictionary.Values
		{
			get
			{
				return this.Values;
			}
		}

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x06003029 RID: 12329 RVA: 0x000B69A4 File Offset: 0x000B4BA4
		// (set) Token: 0x0600302A RID: 12330 RVA: 0x000B69E4 File Offset: 0x000B4BE4
		object IDictionary.Item
		{
			get
			{
				if (ADictionary<TKey, TValue>.hxSLDWJECPcwzCZmPbwWQkeqkdJO(key))
				{
					int num = this.IndexOfKey((TKey)((object)key));
					if (num >= 0)
					{
						return this._entries[num].value;
					}
				}
				return null;
			}
			set
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				ADictionary<TKey, TValue>.rSeHsxpOVBbFCITJWXvAxmOqGwFx<TValue>(value, "value");
				try
				{
					TKey tkey = (TKey)((object)key);
					try
					{
						this[tkey] = (TValue)((object)value);
					}
					catch (InvalidCastException)
					{
						throw new Exception();
					}
				}
				catch (InvalidCastException)
				{
					throw new Exception();
				}
			}
		}

		// Token: 0x0600302B RID: 12331 RVA: 0x000B6A4C File Offset: 0x000B4C4C
		void IDictionary.Add(object key, object value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			ADictionary<TKey, TValue>.rSeHsxpOVBbFCITJWXvAxmOqGwFx<TValue>(value, "value");
			try
			{
				TKey tkey = (TKey)((object)key);
				try
				{
					this.Add(tkey, (TValue)((object)value));
				}
				catch (InvalidCastException)
				{
					throw new Exception();
				}
			}
			catch (InvalidCastException)
			{
				throw new Exception();
			}
		}

		// Token: 0x0600302C RID: 12332 RVA: 0x000330F1 File Offset: 0x000312F1
		bool IDictionary.Contains(object key)
		{
			return ADictionary<TKey, TValue>.hxSLDWJECPcwzCZmPbwWQkeqkdJO(key) && this.ContainsKey((TKey)((object)key));
		}

		// Token: 0x0600302D RID: 12333 RVA: 0x00033109 File Offset: 0x00031309
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return new ADictionary<TKey, TValue>.Enumerator(this, 1);
		}

		// Token: 0x0600302E RID: 12334 RVA: 0x00033117 File Offset: 0x00031317
		void IDictionary.Remove(object key)
		{
			if (ADictionary<TKey, TValue>.hxSLDWJECPcwzCZmPbwWQkeqkdJO(key))
			{
				this.Remove((TKey)((object)key));
			}
		}

		// Token: 0x0600302F RID: 12335 RVA: 0x0003312E File Offset: 0x0003132E
		private static bool hxSLDWJECPcwzCZmPbwWQkeqkdJO(object A_0)
		{
			if (A_0 == null)
			{
				throw new ArgumentNullException("key");
			}
			return A_0 is TKey;
		}

		// Token: 0x06003030 RID: 12336 RVA: 0x000B6AB4 File Offset: 0x000B4CB4
		private static void rSeHsxpOVBbFCITJWXvAxmOqGwFx<\u0001>(object A_0, string A_1)
		{
			if (A_0 == null && default(\u0001) != null)
			{
				throw new ArgumentNullException(A_1);
			}
		}

		// Token: 0x04001C1F RID: 7199
		private int[] GemrKjAljYmWJpXjnbSklvAtQsSf;

		// Token: 0x04001C20 RID: 7200
		internal ADictionary<TKey, TValue>.Entry[] _entries;

		// Token: 0x04001C21 RID: 7201
		internal int _count;

		// Token: 0x04001C22 RID: 7202
		private int GbErsfmQpTDLgUhXDBIsnWsSeWvR;

		// Token: 0x04001C23 RID: 7203
		private int MnjfOyiyJDpeXZSySJUgqPMcSChc;

		// Token: 0x04001C24 RID: 7204
		private int vYLgysAHQXkBCQsxhsWVmegouBKSA;

		// Token: 0x04001C25 RID: 7205
		private int fDUfIlkqLyHrgEbJipRWgplQbjpvb;

		// Token: 0x04001C26 RID: 7206
		private IEqualityComparer<TKey> mZvKpQPeFmyLMoVuQSqMvZUfqofC;

		// Token: 0x04001C27 RID: 7207
		private IEqualityComparer<TValue> WlwgksApbsyeduSWJoNVeeOgWIDlb;

		// Token: 0x04001C28 RID: 7208
		private ADictionary<TKey, TValue>.KeyCollection zEjvwsyPGgITXSNZjpGBfmYKWzVJ;

		// Token: 0x04001C29 RID: 7209
		private ADictionary<TKey, TValue>.ValueCollection WPbQLgVnTZAoicpxHVoxMhyYhOHUA;

		// Token: 0x04001C2A RID: 7210
		private readonly object RaxCpRjuDMkzrWSCCEVMcFVFWbuUB = new object();

		// Token: 0x04001C2B RID: 7211
		private static readonly bool cKgjtzJxJLCNNgkDuOMmSlIJHpEy = ReflectionTools.IsValueType(typeof(TKey));

		// Token: 0x04001C2C RID: 7212
		private static readonly bool GaEWJeLfLFNiOAbtUOCHiXkgOmke = ReflectionTools.IsValueType(typeof(TValue));

		// Token: 0x04001C2D RID: 7213
		private const string ATbdexnBELAYlDsfZpJnhMlDnOSBb = "Version";

		// Token: 0x04001C2E RID: 7214
		private const string UciByuDtlVRpBXoyvwzTiCHphHkc = "HashSize";

		// Token: 0x04001C2F RID: 7215
		private const string UsrFrdlFRqybScHRwrhgNUlYkuqt = "KeyValuePairs";

		// Token: 0x04001C30 RID: 7216
		private const string CysmtccrrotlUNcUqgcyxktnEgfC = "Comparer";

		// Token: 0x020004A6 RID: 1190
		[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
		[CustomObfuscation(rename = false)]
		internal struct Entry
		{
			// Token: 0x04001C31 RID: 7217
			public int hashCode;

			// Token: 0x04001C32 RID: 7218
			public int next;

			// Token: 0x04001C33 RID: 7219
			public TKey key;

			// Token: 0x04001C34 RID: 7220
			public TValue value;
		}

		// Token: 0x020004A7 RID: 1191
		[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
		[CustomObfuscation(rename = false)]
		[Serializable]
		public struct Enumerator : IDisposable, IEnumerator, IDictionaryEnumerator, IEnumerator<KeyValuePair<TKey, TValue>>
		{
			// Token: 0x06003032 RID: 12338 RVA: 0x00033171 File Offset: 0x00031371
			internal Enumerator(ADictionary<TKey, TValue> A_1, int A_2)
			{
				this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp = A_1;
				this.ZHwJMtcfBxTdrPnevGCyMkutlhgs = A_1.GbErsfmQpTDLgUhXDBIsnWsSeWvR;
				this.CdxQOLislCVcByNXjErsCCmpCDOmA = 0;
				this.yhjkdnvxsQFZFYxNJoGdYIaHAAWM = A_2;
				this.VRdhmsDTgHDxxhMhuNwmSoLJNySB = default(KeyValuePair<TKey, TValue>);
			}

			// Token: 0x06003033 RID: 12339 RVA: 0x000B6ADC File Offset: 0x000B4CDC
			public bool MoveNext()
			{
				if (this.ZHwJMtcfBxTdrPnevGCyMkutlhgs != this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.GbErsfmQpTDLgUhXDBIsnWsSeWvR)
				{
					throw new Exception();
				}
				while (this.CdxQOLislCVcByNXjErsCCmpCDOmA < this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._count)
				{
					if (this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._entries[this.CdxQOLislCVcByNXjErsCCmpCDOmA].hashCode >= 0)
					{
						this.VRdhmsDTgHDxxhMhuNwmSoLJNySB = new KeyValuePair<TKey, TValue>(this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._entries[this.CdxQOLislCVcByNXjErsCCmpCDOmA].key, this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._entries[this.CdxQOLislCVcByNXjErsCCmpCDOmA].value);
						this.CdxQOLislCVcByNXjErsCCmpCDOmA++;
						return true;
					}
					this.CdxQOLislCVcByNXjErsCCmpCDOmA++;
				}
				this.CdxQOLislCVcByNXjErsCCmpCDOmA = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._count + 1;
				this.VRdhmsDTgHDxxhMhuNwmSoLJNySB = default(KeyValuePair<TKey, TValue>);
				return false;
			}

			// Token: 0x17000A7F RID: 2687
			// (get) Token: 0x06003034 RID: 12340 RVA: 0x000331A0 File Offset: 0x000313A0
			public KeyValuePair<TKey, TValue> Current
			{
				get
				{
					return this.VRdhmsDTgHDxxhMhuNwmSoLJNySB;
				}
			}

			// Token: 0x06003035 RID: 12341 RVA: 0x00011D31 File Offset: 0x0000FF31
			public void Dispose()
			{
			}

			// Token: 0x17000A80 RID: 2688
			// (get) Token: 0x06003036 RID: 12342 RVA: 0x000B6BB8 File Offset: 0x000B4DB8
			object IEnumerator.Current
			{
				get
				{
					if (this.CdxQOLislCVcByNXjErsCCmpCDOmA == 0 || this.CdxQOLislCVcByNXjErsCCmpCDOmA == this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._count + 1)
					{
						throw new Exception();
					}
					if (this.yhjkdnvxsQFZFYxNJoGdYIaHAAWM == 1)
					{
						return new DictionaryEntry(this.VRdhmsDTgHDxxhMhuNwmSoLJNySB.Key, this.VRdhmsDTgHDxxhMhuNwmSoLJNySB.Value);
					}
					return new KeyValuePair<TKey, TValue>(this.VRdhmsDTgHDxxhMhuNwmSoLJNySB.Key, this.VRdhmsDTgHDxxhMhuNwmSoLJNySB.Value);
				}
			}

			// Token: 0x06003037 RID: 12343 RVA: 0x000331A8 File Offset: 0x000313A8
			void IEnumerator.Reset()
			{
				if (this.ZHwJMtcfBxTdrPnevGCyMkutlhgs != this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.GbErsfmQpTDLgUhXDBIsnWsSeWvR)
				{
					throw new Exception();
				}
				this.CdxQOLislCVcByNXjErsCCmpCDOmA = 0;
				this.VRdhmsDTgHDxxhMhuNwmSoLJNySB = default(KeyValuePair<TKey, TValue>);
			}

			// Token: 0x17000A81 RID: 2689
			// (get) Token: 0x06003038 RID: 12344 RVA: 0x000B6C3C File Offset: 0x000B4E3C
			DictionaryEntry IDictionaryEnumerator.Entry
			{
				get
				{
					if (this.CdxQOLislCVcByNXjErsCCmpCDOmA == 0 || this.CdxQOLislCVcByNXjErsCCmpCDOmA == this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._count + 1)
					{
						throw new Exception();
					}
					return new DictionaryEntry(this.VRdhmsDTgHDxxhMhuNwmSoLJNySB.Key, this.VRdhmsDTgHDxxhMhuNwmSoLJNySB.Value);
				}
			}

			// Token: 0x17000A82 RID: 2690
			// (get) Token: 0x06003039 RID: 12345 RVA: 0x000331D6 File Offset: 0x000313D6
			object IDictionaryEnumerator.Key
			{
				get
				{
					if (this.CdxQOLislCVcByNXjErsCCmpCDOmA == 0 || this.CdxQOLislCVcByNXjErsCCmpCDOmA == this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._count + 1)
					{
						throw new Exception();
					}
					return this.VRdhmsDTgHDxxhMhuNwmSoLJNySB.Key;
				}
			}

			// Token: 0x17000A83 RID: 2691
			// (get) Token: 0x0600303A RID: 12346 RVA: 0x0003320B File Offset: 0x0003140B
			object IDictionaryEnumerator.Value
			{
				get
				{
					if (this.CdxQOLislCVcByNXjErsCCmpCDOmA == 0 || this.CdxQOLislCVcByNXjErsCCmpCDOmA == this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._count + 1)
					{
						throw new Exception();
					}
					return this.VRdhmsDTgHDxxhMhuNwmSoLJNySB.Value;
				}
			}

			// Token: 0x04001C35 RID: 7221
			private ADictionary<TKey, TValue> vDeLkTmsdUfQHwlDvBzJJtkqpiCp;

			// Token: 0x04001C36 RID: 7222
			private int ZHwJMtcfBxTdrPnevGCyMkutlhgs;

			// Token: 0x04001C37 RID: 7223
			private int CdxQOLislCVcByNXjErsCCmpCDOmA;

			// Token: 0x04001C38 RID: 7224
			private KeyValuePair<TKey, TValue> VRdhmsDTgHDxxhMhuNwmSoLJNySB;

			// Token: 0x04001C39 RID: 7225
			private int yhjkdnvxsQFZFYxNJoGdYIaHAAWM;

			// Token: 0x04001C3A RID: 7226
			internal const int DictEntry = 1;

			// Token: 0x04001C3B RID: 7227
			internal const int KeyValuePair = 2;
		}

		// Token: 0x020004A8 RID: 1192
		[CustomObfuscation(rename = false)]
		[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
		[Serializable]
		public sealed class KeyCollection : IEnumerable, IEnumerable<TKey>, ICollection, ICollection<TKey>
		{
			// Token: 0x0600303B RID: 12347 RVA: 0x00033240 File Offset: 0x00031440
			public KeyCollection(ADictionary<TKey, TValue> A_1)
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException("dictionary");
				}
				this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp = A_1;
			}

			// Token: 0x0600303C RID: 12348 RVA: 0x0003325D File Offset: 0x0003145D
			public ADictionary<TKey, TValue>.KeyCollection.Enumerator GetEnumerator()
			{
				return new ADictionary<TKey, TValue>.KeyCollection.Enumerator(this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp);
			}

			// Token: 0x0600303D RID: 12349 RVA: 0x000B6C94 File Offset: 0x000B4E94
			public void CopyTo(TKey[] array, int index)
			{
				if (array == null)
				{
					throw new ArgumentNullException("array");
				}
				if (index < 0 || index > array.Length)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				if (array.Length - index < this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.Count)
				{
					throw new Exception();
				}
				int count = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._count;
				ADictionary<TKey, TValue>.Entry[] entries = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._entries;
				for (int i = 0; i < count; i++)
				{
					if (entries[i].hashCode >= 0)
					{
						array[index++] = entries[i].key;
					}
				}
			}

			// Token: 0x17000A84 RID: 2692
			// (get) Token: 0x0600303E RID: 12350 RVA: 0x0003326A File Offset: 0x0003146A
			public int Count
			{
				get
				{
					return this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.Count;
				}
			}

			// Token: 0x17000A85 RID: 2693
			// (get) Token: 0x0600303F RID: 12351 RVA: 0x0001301E File Offset: 0x0001121E
			bool ICollection<TKey>.IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06003040 RID: 12352 RVA: 0x00033277 File Offset: 0x00031477
			void ICollection<TKey>.Add(TKey A_1)
			{
				throw new Exception();
			}

			// Token: 0x06003041 RID: 12353 RVA: 0x00033277 File Offset: 0x00031477
			void ICollection<TKey>.Clear()
			{
				throw new Exception();
			}

			// Token: 0x06003042 RID: 12354 RVA: 0x0003327E File Offset: 0x0003147E
			bool ICollection<TKey>.Contains(TKey A_1)
			{
				return this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.ContainsKey(A_1);
			}

			// Token: 0x06003043 RID: 12355 RVA: 0x00033277 File Offset: 0x00031477
			bool ICollection<TKey>.Remove(TKey A_1)
			{
				throw new Exception();
			}

			// Token: 0x06003044 RID: 12356 RVA: 0x0003328C File Offset: 0x0003148C
			IEnumerator<TKey> IEnumerable<TKey>.GetEnumerator()
			{
				return new ADictionary<TKey, TValue>.KeyCollection.Enumerator(this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp);
			}

			// Token: 0x06003045 RID: 12357 RVA: 0x0003328C File Offset: 0x0003148C
			IEnumerator IEnumerable.GetEnumerator()
			{
				return new ADictionary<TKey, TValue>.KeyCollection.Enumerator(this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp);
			}

			// Token: 0x06003046 RID: 12358 RVA: 0x000B6D28 File Offset: 0x000B4F28
			void ICollection.CopyTo(Array array, int index)
			{
				if (array == null)
				{
					throw new ArgumentNullException("array");
				}
				if (array.Rank != 1)
				{
					throw new Exception();
				}
				if (array.GetLowerBound(0) != 0)
				{
					throw new Exception();
				}
				if (index < 0 || index > array.Length)
				{
					throw new Exception();
				}
				if (array.Length - index < this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.Count)
				{
					throw new Exception();
				}
				TKey[] array2 = array as TKey[];
				if (array2 != null)
				{
					this.CopyTo(array2, index);
					return;
				}
				object[] array3 = array as object[];
				if (array3 == null)
				{
					throw new Exception();
				}
				int count = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._count;
				ADictionary<TKey, TValue>.Entry[] entries = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._entries;
				try
				{
					for (int i = 0; i < count; i++)
					{
						if (entries[i].hashCode >= 0)
						{
							array3[index++] = entries[i].key;
						}
					}
				}
				catch (ArrayTypeMismatchException)
				{
					throw new Exception();
				}
			}

			// Token: 0x17000A86 RID: 2694
			// (get) Token: 0x06003047 RID: 12359 RVA: 0x00012B63 File Offset: 0x00010D63
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000A87 RID: 2695
			// (get) Token: 0x06003048 RID: 12360 RVA: 0x0003329E File Offset: 0x0003149E
			object ICollection.SyncRoot
			{
				get
				{
					return this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.SyncRoot;
				}
			}

			// Token: 0x04001C3C RID: 7228
			private ADictionary<TKey, TValue> vDeLkTmsdUfQHwlDvBzJJtkqpiCp;

			// Token: 0x020004A9 RID: 1193
			[CustomObfuscation(rename = false)]
			[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
			[Serializable]
			public struct Enumerator : IDisposable, IEnumerator, IEnumerator<TKey>
			{
				// Token: 0x06003049 RID: 12361 RVA: 0x000332AB File Offset: 0x000314AB
				internal Enumerator(ADictionary<TKey, TValue> A_1)
				{
					this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp = A_1;
					this.ZHwJMtcfBxTdrPnevGCyMkutlhgs = A_1.GbErsfmQpTDLgUhXDBIsnWsSeWvR;
					this.CdxQOLislCVcByNXjErsCCmpCDOmA = 0;
					this.DQYIrmddIgJDPpahJzkDQKuVrsxn = default(TKey);
				}

				// Token: 0x0600304A RID: 12362 RVA: 0x00011D31 File Offset: 0x0000FF31
				public void Dispose()
				{
				}

				// Token: 0x0600304B RID: 12363 RVA: 0x000B6E20 File Offset: 0x000B5020
				public bool MoveNext()
				{
					if (this.ZHwJMtcfBxTdrPnevGCyMkutlhgs != this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.GbErsfmQpTDLgUhXDBIsnWsSeWvR)
					{
						throw new Exception();
					}
					while (this.CdxQOLislCVcByNXjErsCCmpCDOmA < this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._count)
					{
						if (this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._entries[this.CdxQOLislCVcByNXjErsCCmpCDOmA].hashCode >= 0)
						{
							this.DQYIrmddIgJDPpahJzkDQKuVrsxn = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._entries[this.CdxQOLislCVcByNXjErsCCmpCDOmA].key;
							this.CdxQOLislCVcByNXjErsCCmpCDOmA++;
							return true;
						}
						this.CdxQOLislCVcByNXjErsCCmpCDOmA++;
					}
					this.CdxQOLislCVcByNXjErsCCmpCDOmA = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._count + 1;
					this.DQYIrmddIgJDPpahJzkDQKuVrsxn = default(TKey);
					return false;
				}

				// Token: 0x17000A88 RID: 2696
				// (get) Token: 0x0600304C RID: 12364 RVA: 0x000332D3 File Offset: 0x000314D3
				public TKey Current
				{
					get
					{
						return this.DQYIrmddIgJDPpahJzkDQKuVrsxn;
					}
				}

				// Token: 0x17000A89 RID: 2697
				// (get) Token: 0x0600304D RID: 12365 RVA: 0x000332DB File Offset: 0x000314DB
				object IEnumerator.Current
				{
					get
					{
						if (this.CdxQOLislCVcByNXjErsCCmpCDOmA == 0 || this.CdxQOLislCVcByNXjErsCCmpCDOmA == this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._count + 1)
						{
							throw new Exception();
						}
						return this.DQYIrmddIgJDPpahJzkDQKuVrsxn;
					}
				}

				// Token: 0x0600304E RID: 12366 RVA: 0x0003330B File Offset: 0x0003150B
				void IEnumerator.Reset()
				{
					if (this.ZHwJMtcfBxTdrPnevGCyMkutlhgs != this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.GbErsfmQpTDLgUhXDBIsnWsSeWvR)
					{
						throw new Exception();
					}
					this.CdxQOLislCVcByNXjErsCCmpCDOmA = 0;
					this.DQYIrmddIgJDPpahJzkDQKuVrsxn = default(TKey);
				}

				// Token: 0x04001C3D RID: 7229
				private ADictionary<TKey, TValue> vDeLkTmsdUfQHwlDvBzJJtkqpiCp;

				// Token: 0x04001C3E RID: 7230
				private int CdxQOLislCVcByNXjErsCCmpCDOmA;

				// Token: 0x04001C3F RID: 7231
				private int ZHwJMtcfBxTdrPnevGCyMkutlhgs;

				// Token: 0x04001C40 RID: 7232
				private TKey DQYIrmddIgJDPpahJzkDQKuVrsxn;
			}
		}

		// Token: 0x020004AA RID: 1194
		[CustomObfuscation(rename = false)]
		[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
		[Serializable]
		public sealed class ValueCollection : IEnumerable, ICollection, ICollection<TValue>, IEnumerable<TValue>
		{
			// Token: 0x0600304F RID: 12367 RVA: 0x00033339 File Offset: 0x00031539
			public ValueCollection(ADictionary<TKey, TValue> A_1)
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException("dictionary");
				}
				this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp = A_1;
			}

			// Token: 0x06003050 RID: 12368 RVA: 0x00033356 File Offset: 0x00031556
			public ADictionary<TKey, TValue>.ValueCollection.Enumerator GetEnumerator()
			{
				return new ADictionary<TKey, TValue>.ValueCollection.Enumerator(this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp);
			}

			// Token: 0x06003051 RID: 12369 RVA: 0x000B6ED8 File Offset: 0x000B50D8
			public void CopyTo(TValue[] array, int index)
			{
				if (array == null)
				{
					throw new ArgumentNullException("array");
				}
				if (index < 0 || index > array.Length)
				{
					throw new Exception();
				}
				if (array.Length - index < this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.Count)
				{
					throw new Exception();
				}
				int count = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._count;
				ADictionary<TKey, TValue>.Entry[] entries = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._entries;
				for (int i = 0; i < count; i++)
				{
					if (entries[i].hashCode >= 0)
					{
						array[index++] = entries[i].value;
					}
				}
			}

			// Token: 0x17000A8A RID: 2698
			// (get) Token: 0x06003052 RID: 12370 RVA: 0x00033363 File Offset: 0x00031563
			public int Count
			{
				get
				{
					return this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.Count;
				}
			}

			// Token: 0x17000A8B RID: 2699
			// (get) Token: 0x06003053 RID: 12371 RVA: 0x0001301E File Offset: 0x0001121E
			bool ICollection<TValue>.IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06003054 RID: 12372 RVA: 0x00033277 File Offset: 0x00031477
			void ICollection<TValue>.Add(TValue A_1)
			{
				throw new Exception();
			}

			// Token: 0x06003055 RID: 12373 RVA: 0x00033277 File Offset: 0x00031477
			bool ICollection<TValue>.Remove(TValue A_1)
			{
				throw new Exception();
			}

			// Token: 0x06003056 RID: 12374 RVA: 0x00033277 File Offset: 0x00031477
			void ICollection<TValue>.Clear()
			{
				throw new Exception();
			}

			// Token: 0x06003057 RID: 12375 RVA: 0x00033370 File Offset: 0x00031570
			bool ICollection<TValue>.Contains(TValue A_1)
			{
				return this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.ContainsValue(A_1);
			}

			// Token: 0x06003058 RID: 12376 RVA: 0x0003337E File Offset: 0x0003157E
			IEnumerator<TValue> IEnumerable<TValue>.GetEnumerator()
			{
				return new ADictionary<TKey, TValue>.ValueCollection.Enumerator(this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp);
			}

			// Token: 0x06003059 RID: 12377 RVA: 0x0003337E File Offset: 0x0003157E
			IEnumerator IEnumerable.GetEnumerator()
			{
				return new ADictionary<TKey, TValue>.ValueCollection.Enumerator(this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp);
			}

			// Token: 0x0600305A RID: 12378 RVA: 0x000B6F68 File Offset: 0x000B5168
			void ICollection.CopyTo(Array array, int index)
			{
				if (array == null)
				{
					throw new ArgumentNullException("array");
				}
				if (array.Rank != 1)
				{
					throw new Exception();
				}
				if (array.GetLowerBound(0) != 0)
				{
					throw new Exception();
				}
				if (index < 0 || index > array.Length)
				{
					throw new Exception();
				}
				if (array.Length - index < this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.Count)
				{
					throw new Exception();
				}
				TValue[] array2 = array as TValue[];
				if (array2 != null)
				{
					this.CopyTo(array2, index);
					return;
				}
				object[] array3 = array as object[];
				if (array3 == null)
				{
					throw new Exception();
				}
				int count = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._count;
				ADictionary<TKey, TValue>.Entry[] entries = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._entries;
				try
				{
					for (int i = 0; i < count; i++)
					{
						if (entries[i].hashCode >= 0)
						{
							array3[index++] = entries[i].value;
						}
					}
				}
				catch (ArrayTypeMismatchException)
				{
					throw new Exception();
				}
			}

			// Token: 0x17000A8C RID: 2700
			// (get) Token: 0x0600305B RID: 12379 RVA: 0x00012B63 File Offset: 0x00010D63
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000A8D RID: 2701
			// (get) Token: 0x0600305C RID: 12380 RVA: 0x00033390 File Offset: 0x00031590
			object ICollection.SyncRoot
			{
				get
				{
					return this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.SyncRoot;
				}
			}

			// Token: 0x04001C41 RID: 7233
			private ADictionary<TKey, TValue> vDeLkTmsdUfQHwlDvBzJJtkqpiCp;

			// Token: 0x020004AB RID: 1195
			[CustomObfuscation(rename = false)]
			[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
			[Serializable]
			public struct Enumerator : IDisposable, IEnumerator, IEnumerator<TValue>
			{
				// Token: 0x0600305D RID: 12381 RVA: 0x0003339D File Offset: 0x0003159D
				internal Enumerator(ADictionary<TKey, TValue> A_1)
				{
					this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp = A_1;
					this.ZHwJMtcfBxTdrPnevGCyMkutlhgs = A_1.GbErsfmQpTDLgUhXDBIsnWsSeWvR;
					this.CdxQOLislCVcByNXjErsCCmpCDOmA = 0;
					this.MuADOVgCVqZepAgAMVWBBarJALaWA = default(TValue);
				}

				// Token: 0x0600305E RID: 12382 RVA: 0x00011D31 File Offset: 0x0000FF31
				public void Dispose()
				{
				}

				// Token: 0x0600305F RID: 12383 RVA: 0x000B7060 File Offset: 0x000B5260
				public bool MoveNext()
				{
					if (this.ZHwJMtcfBxTdrPnevGCyMkutlhgs != this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.GbErsfmQpTDLgUhXDBIsnWsSeWvR)
					{
						throw new Exception();
					}
					while (this.CdxQOLislCVcByNXjErsCCmpCDOmA < this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._count)
					{
						if (this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._entries[this.CdxQOLislCVcByNXjErsCCmpCDOmA].hashCode >= 0)
						{
							this.MuADOVgCVqZepAgAMVWBBarJALaWA = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._entries[this.CdxQOLislCVcByNXjErsCCmpCDOmA].value;
							this.CdxQOLislCVcByNXjErsCCmpCDOmA++;
							return true;
						}
						this.CdxQOLislCVcByNXjErsCCmpCDOmA++;
					}
					this.CdxQOLislCVcByNXjErsCCmpCDOmA = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._count + 1;
					this.MuADOVgCVqZepAgAMVWBBarJALaWA = default(TValue);
					return false;
				}

				// Token: 0x17000A8E RID: 2702
				// (get) Token: 0x06003060 RID: 12384 RVA: 0x000333C5 File Offset: 0x000315C5
				public TValue Current
				{
					get
					{
						return this.MuADOVgCVqZepAgAMVWBBarJALaWA;
					}
				}

				// Token: 0x17000A8F RID: 2703
				// (get) Token: 0x06003061 RID: 12385 RVA: 0x000333CD File Offset: 0x000315CD
				object IEnumerator.Current
				{
					get
					{
						if (this.CdxQOLislCVcByNXjErsCCmpCDOmA == 0 || this.CdxQOLislCVcByNXjErsCCmpCDOmA == this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp._count + 1)
						{
							throw new Exception();
						}
						return this.MuADOVgCVqZepAgAMVWBBarJALaWA;
					}
				}

				// Token: 0x06003062 RID: 12386 RVA: 0x000333FD File Offset: 0x000315FD
				void IEnumerator.Reset()
				{
					if (this.ZHwJMtcfBxTdrPnevGCyMkutlhgs != this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.GbErsfmQpTDLgUhXDBIsnWsSeWvR)
					{
						throw new Exception();
					}
					this.CdxQOLislCVcByNXjErsCCmpCDOmA = 0;
					this.MuADOVgCVqZepAgAMVWBBarJALaWA = default(TValue);
				}

				// Token: 0x04001C42 RID: 7234
				private ADictionary<TKey, TValue> vDeLkTmsdUfQHwlDvBzJJtkqpiCp;

				// Token: 0x04001C43 RID: 7235
				private int CdxQOLislCVcByNXjErsCCmpCDOmA;

				// Token: 0x04001C44 RID: 7236
				private int ZHwJMtcfBxTdrPnevGCyMkutlhgs;

				// Token: 0x04001C45 RID: 7237
				private TValue MuADOVgCVqZepAgAMVWBBarJALaWA;
			}
		}
	}
}
