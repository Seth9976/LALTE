using System;
using System.Collections;
using System.Collections.Generic;
using Rewired.Utils.Interfaces;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004AC RID: 1196
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal class IndexedDictionary<TKey, TValue> : IEnumerable, IDictionary, ICollection, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IReadOnlyList<TValue>, IReadOnlyList
	{
		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06003063 RID: 12387 RVA: 0x0003342B File Offset: 0x0003162B
		public int Count
		{
			get
			{
				return this.uliEJrhGmJOuMTHkekiPVAxpQQpi._count;
			}
		}

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06003064 RID: 12388 RVA: 0x00033438 File Offset: 0x00031638
		public bool ContainsDuplicateKeys
		{
			get
			{
				return this.zCHRLagfodhibIwrvQLzQQkaejdGb && this.McqSmtUzRIhJtPtmoFpGMrILlcnC._count < this.uliEJrhGmJOuMTHkekiPVAxpQQpi._count;
			}
		}

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06003065 RID: 12389 RVA: 0x0003345C File Offset: 0x0003165C
		// (set) Token: 0x06003066 RID: 12390 RVA: 0x00033464 File Offset: 0x00031664
		public bool AllowDuplicateKeys
		{
			get
			{
				return this.zCHRLagfodhibIwrvQLzQQkaejdGb;
			}
			set
			{
				if (this.zCHRLagfodhibIwrvQLzQQkaejdGb == value)
				{
					return;
				}
				this.zCHRLagfodhibIwrvQLzQQkaejdGb = value;
				if (!value && this.ContainsDuplicateKeys)
				{
					throw new Exception("The dictionary contains duplicate keys and cannot be changed unless the keys are removed.");
				}
			}
		}

		// Token: 0x06003067 RID: 12391 RVA: 0x0003348D File Offset: 0x0003168D
		public IndexedDictionary()
			: this(0, false)
		{
		}

		// Token: 0x06003068 RID: 12392 RVA: 0x00033497 File Offset: 0x00031697
		public IndexedDictionary(int A_1)
			: this(A_1, false)
		{
		}

		// Token: 0x06003069 RID: 12393 RVA: 0x000334A1 File Offset: 0x000316A1
		public IndexedDictionary(bool A_1)
			: this(0, A_1)
		{
		}

		// Token: 0x0600306A RID: 12394 RVA: 0x000B7118 File Offset: 0x000B5318
		public IndexedDictionary(int A_1, bool A_2)
		{
			if (A_1 < 0)
			{
				throw new ArgumentOutOfRangeException("capacity");
			}
			this.zCHRLagfodhibIwrvQLzQQkaejdGb = A_2;
			this.uliEJrhGmJOuMTHkekiPVAxpQQpi = new AList<IndexedDictionary<TKey, TValue>.uzvTKaxbGtPSshSRGzwDSsrfFoZG>(A_1);
			this.McqSmtUzRIhJtPtmoFpGMrILlcnC = new ADictionary<TKey, int>(A_1);
		}

		// Token: 0x0600306B RID: 12395 RVA: 0x000334AB File Offset: 0x000316AB
		public IndexedDictionary(IDictionary<TKey, TValue> A_1)
			: this(A_1, false)
		{
		}

		// Token: 0x0600306C RID: 12396 RVA: 0x000B7170 File Offset: 0x000B5370
		public IndexedDictionary(IDictionary<TKey, TValue> A_1, bool A_2)
			: this(0, A_2)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			if (ReflectionTools.DoesTypeImplement(A_1.GetType(), typeof(IndexedDictionary<TKey, TValue>)))
			{
				IndexedDictionary<TKey, TValue> indexedDictionary = (IndexedDictionary<TKey, TValue>)A_1;
				for (int i = 0; i < indexedDictionary.uliEJrhGmJOuMTHkekiPVAxpQQpi._count; i++)
				{
					this.Add(indexedDictionary.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[i].dLGgGxcLhslIfjmiEcDLMsnsjVIOb, indexedDictionary.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[i].tkanFLmeRPeexFzEtxjzudHDkIbNA);
				}
				return;
			}
			foreach (KeyValuePair<TKey, TValue> keyValuePair in A_1)
			{
				this.Add(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x17000A93 RID: 2707
		public TValue this[int index]
		{
			get
			{
				if (index >= this.uliEJrhGmJOuMTHkekiPVAxpQQpi._count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[index].tkanFLmeRPeexFzEtxjzudHDkIbNA;
			}
			set
			{
				if (index >= this.uliEJrhGmJOuMTHkekiPVAxpQQpi._count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[index].tkanFLmeRPeexFzEtxjzudHDkIbNA = value;
			}
		}

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x0600306F RID: 12399 RVA: 0x00033518 File Offset: 0x00031718
		// (set) Token: 0x06003070 RID: 12400 RVA: 0x00033520 File Offset: 0x00031720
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

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06003071 RID: 12401 RVA: 0x00033533 File Offset: 0x00031733
		// (set) Token: 0x06003072 RID: 12402 RVA: 0x0003353B File Offset: 0x0003173B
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

		// Token: 0x06003073 RID: 12403 RVA: 0x0003354E File Offset: 0x0003174E
		public TValue GetValue(TKey key)
		{
			return this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[this.McqSmtUzRIhJtPtmoFpGMrILlcnC[key]].tkanFLmeRPeexFzEtxjzudHDkIbNA;
		}

		// Token: 0x06003074 RID: 12404 RVA: 0x000B7244 File Offset: 0x000B5444
		public bool TryGetValue(TKey key, out TValue value)
		{
			int num;
			if (!this.McqSmtUzRIhJtPtmoFpGMrILlcnC.TryGetValue(key, out num))
			{
				value = default(TValue);
				return false;
			}
			value = this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[num].tkanFLmeRPeexFzEtxjzudHDkIbNA;
			return true;
		}

		// Token: 0x06003075 RID: 12405 RVA: 0x00033571 File Offset: 0x00031771
		public TKey GetKeyAt(int index)
		{
			if (index >= this.uliEJrhGmJOuMTHkekiPVAxpQQpi._count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return this.uliEJrhGmJOuMTHkekiPVAxpQQpi[index].dLGgGxcLhslIfjmiEcDLMsnsjVIOb;
		}

		// Token: 0x06003076 RID: 12406 RVA: 0x000B7288 File Offset: 0x000B5488
		public KeyValuePair<TKey, TValue> GetEntry(TKey key)
		{
			return this.uliEJrhGmJOuMTHkekiPVAxpQQpi[this.McqSmtUzRIhJtPtmoFpGMrILlcnC[key]].plsIMmsdZwHERRUTQpXZwmnYXEcL();
		}

		// Token: 0x06003077 RID: 12407 RVA: 0x000B72B4 File Offset: 0x000B54B4
		public KeyValuePair<TKey, TValue> GetEntryAt(int index)
		{
			if (index >= this.uliEJrhGmJOuMTHkekiPVAxpQQpi._count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return this.uliEJrhGmJOuMTHkekiPVAxpQQpi[index].plsIMmsdZwHERRUTQpXZwmnYXEcL();
		}

		// Token: 0x06003078 RID: 12408 RVA: 0x000B72F0 File Offset: 0x000B54F0
		public bool TryGetEntry(TKey key, out KeyValuePair<TKey, TValue> entry)
		{
			int num;
			if (!this.McqSmtUzRIhJtPtmoFpGMrILlcnC.TryGetValue(key, out num))
			{
				entry = default(KeyValuePair<TKey, TValue>);
				return false;
			}
			entry = this.uliEJrhGmJOuMTHkekiPVAxpQQpi[num].plsIMmsdZwHERRUTQpXZwmnYXEcL();
			return true;
		}

		// Token: 0x06003079 RID: 12409 RVA: 0x000B7334 File Offset: 0x000B5534
		public void Add(TKey key, TValue value)
		{
			bool flag = this.McqSmtUzRIhJtPtmoFpGMrILlcnC.ContainsKey(key);
			if (flag && !this.zCHRLagfodhibIwrvQLzQQkaejdGb)
			{
				string text = "Key \"";
				TKey tkey = key;
				throw new ArgumentException(text + ((tkey != null) ? tkey.ToString() : null) + "\" is already in use.");
			}
			int num = this.uliEJrhGmJOuMTHkekiPVAxpQQpi.Add(new IndexedDictionary<TKey, TValue>.uzvTKaxbGtPSshSRGzwDSsrfFoZG(key, value));
			if (flag)
			{
				this.McqSmtUzRIhJtPtmoFpGMrILlcnC[key] = num;
				return;
			}
			this.McqSmtUzRIhJtPtmoFpGMrILlcnC.Add(key, num);
		}

		// Token: 0x0600307A RID: 12410 RVA: 0x000B73B8 File Offset: 0x000B55B8
		public void SetValue(TKey key, TValue value)
		{
			int num;
			if (this.McqSmtUzRIhJtPtmoFpGMrILlcnC.TryGetValue(key, out num))
			{
				this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[num].tkanFLmeRPeexFzEtxjzudHDkIbNA = value;
				this.McqSmtUzRIhJtPtmoFpGMrILlcnC[key] = num;
				return;
			}
			this.Add(key, value);
		}

		// Token: 0x0600307B RID: 12411 RVA: 0x000B7404 File Offset: 0x000B5604
		public bool Remove(TKey key)
		{
			this.McqSmtUzRIhJtPtmoFpGMrILlcnC.Remove(key);
			if (this.zCHRLagfodhibIwrvQLzQQkaejdGb)
			{
				bool flag = false;
				for (int i = this.uliEJrhGmJOuMTHkekiPVAxpQQpi._count - 1; i >= 0; i--)
				{
					if (this.mZvKpQPeFmyLMoVuQSqMvZUfqofC.Equals(this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[i].dLGgGxcLhslIfjmiEcDLMsnsjVIOb, key))
					{
						this.uliEJrhGmJOuMTHkekiPVAxpQQpi.RemoveAt(i);
						flag = true;
					}
				}
				return flag;
			}
			int num = this.IndexOfKey(key);
			if (num < 0)
			{
				return false;
			}
			this.RemoveAt(num);
			return true;
		}

		// Token: 0x0600307C RID: 12412 RVA: 0x000B748C File Offset: 0x000B568C
		public void RemoveAt(int index)
		{
			if (index >= this.uliEJrhGmJOuMTHkekiPVAxpQQpi._count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			TKey dLGgGxcLhslIfjmiEcDLMsnsjVIOb = this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[index].dLGgGxcLhslIfjmiEcDLMsnsjVIOb;
			if (index < this.uliEJrhGmJOuMTHkekiPVAxpQQpi._count - 1)
			{
				for (int i = index + 1; i < this.uliEJrhGmJOuMTHkekiPVAxpQQpi.Count; i++)
				{
					this.McqSmtUzRIhJtPtmoFpGMrILlcnC[this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[i].dLGgGxcLhslIfjmiEcDLMsnsjVIOb] = i - 1;
				}
			}
			this.uliEJrhGmJOuMTHkekiPVAxpQQpi.RemoveAt(index);
			this.McqSmtUzRIhJtPtmoFpGMrILlcnC.Remove(dLGgGxcLhslIfjmiEcDLMsnsjVIOb);
		}

		// Token: 0x0600307D RID: 12413 RVA: 0x000B7530 File Offset: 0x000B5730
		public void RemoveValue(TValue value)
		{
			int num = this.IndexOfValue(value);
			if (num < 0)
			{
				return;
			}
			IndexedDictionary<TKey, TValue>.uzvTKaxbGtPSshSRGzwDSsrfFoZG[] items = this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items;
			this.RemoveAt(num);
		}

		// Token: 0x0600307E RID: 12414 RVA: 0x000B7564 File Offset: 0x000B5764
		public int RemoveAll(TValue value)
		{
			int num = 0;
			for (int i = this.uliEJrhGmJOuMTHkekiPVAxpQQpi._count - 1; i >= 0; i--)
			{
				IndexedDictionary<TKey, TValue>.uzvTKaxbGtPSshSRGzwDSsrfFoZG[] items = this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items;
				if (this.WlwgksApbsyeduSWJoNVeeOgWIDlb.Equals(this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[i].tkanFLmeRPeexFzEtxjzudHDkIbNA, value))
				{
					this.RemoveAt(i);
					num++;
				}
			}
			return num;
		}

		// Token: 0x0600307F RID: 12415 RVA: 0x000B75D0 File Offset: 0x000B57D0
		public int IndexOfKey(TKey key)
		{
			if (!IndexedDictionary<TKey, TValue>.cKgjtzJxJLCNNgkDuOMmSlIJHpEy && key == null)
			{
				throw new ArgumentNullException("key");
			}
			int count = this.uliEJrhGmJOuMTHkekiPVAxpQQpi._count;
			for (int i = 0; i < count; i++)
			{
				if (this.mZvKpQPeFmyLMoVuQSqMvZUfqofC.Equals(this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[i].dLGgGxcLhslIfjmiEcDLMsnsjVIOb, key))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06003080 RID: 12416 RVA: 0x000B7638 File Offset: 0x000B5838
		public int IndexOfValue(TValue value)
		{
			int count = this.uliEJrhGmJOuMTHkekiPVAxpQQpi._count;
			for (int i = 0; i < count; i++)
			{
				if (this.WlwgksApbsyeduSWJoNVeeOgWIDlb.Equals(this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[i].tkanFLmeRPeexFzEtxjzudHDkIbNA, value))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06003081 RID: 12417 RVA: 0x0003359D File Offset: 0x0003179D
		public bool ContainsKey(TKey key)
		{
			return this.McqSmtUzRIhJtPtmoFpGMrILlcnC.ContainsKey(key);
		}

		// Token: 0x06003082 RID: 12418 RVA: 0x000335AB File Offset: 0x000317AB
		public bool ContainsValue(TValue value)
		{
			return this.IndexOfValue(value) >= 0;
		}

		// Token: 0x06003083 RID: 12419 RVA: 0x000335BA File Offset: 0x000317BA
		public void Clear()
		{
			this.uliEJrhGmJOuMTHkekiPVAxpQQpi.Clear();
			this.McqSmtUzRIhJtPtmoFpGMrILlcnC.Clear();
		}

		// Token: 0x06003084 RID: 12420 RVA: 0x000335D2 File Offset: 0x000317D2
		public void TrimExcess()
		{
			this.uliEJrhGmJOuMTHkekiPVAxpQQpi.TrimExcess();
		}

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06003085 RID: 12421 RVA: 0x000335DF File Offset: 0x000317DF
		public ICollection<TKey> Keys
		{
			get
			{
				return new IndexedDictionary<TKey, TValue>.KeyCollection(this);
			}
		}

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06003086 RID: 12422 RVA: 0x000335E7 File Offset: 0x000317E7
		public ICollection<TValue> Values
		{
			get
			{
				return new IndexedDictionary<TKey, TValue>.ValueCollection(this);
			}
		}

		// Token: 0x06003087 RID: 12423 RVA: 0x000335EF File Offset: 0x000317EF
		void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> A_1)
		{
			this.Add(A_1.Key, A_1.Value);
		}

		// Token: 0x06003088 RID: 12424 RVA: 0x000B7684 File Offset: 0x000B5884
		bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> A_1)
		{
			int num = this.IndexOfKey(A_1.Key);
			if (num < 0)
			{
				return false;
			}
			IndexedDictionary<TKey, TValue>.uzvTKaxbGtPSshSRGzwDSsrfFoZG uzvTKaxbGtPSshSRGzwDSsrfFoZG = this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[num];
			return this.WlwgksApbsyeduSWJoNVeeOgWIDlb.Equals(A_1.Value, uzvTKaxbGtPSshSRGzwDSsrfFoZG.tkanFLmeRPeexFzEtxjzudHDkIbNA);
		}

		// Token: 0x06003089 RID: 12425 RVA: 0x000B76D0 File Offset: 0x000B58D0
		void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] A_1, int A_2)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("array");
			}
			if (A_2 < 0 || A_2 > A_1.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (A_1.Length - A_2 < this.Count)
			{
				throw new Exception();
			}
			int count = this.uliEJrhGmJOuMTHkekiPVAxpQQpi._count;
			for (int i = 0; i < count; i++)
			{
				A_1[A_2++] = new KeyValuePair<TKey, TValue>(this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[i].dLGgGxcLhslIfjmiEcDLMsnsjVIOb, this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[i].tkanFLmeRPeexFzEtxjzudHDkIbNA);
			}
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x0600308A RID: 12426 RVA: 0x00012B63 File Offset: 0x00010D63
		bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600308B RID: 12427 RVA: 0x000B7768 File Offset: 0x000B5968
		bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> A_1)
		{
			if (this.zCHRLagfodhibIwrvQLzQQkaejdGb)
			{
				bool flag = false;
				for (int i = this.uliEJrhGmJOuMTHkekiPVAxpQQpi._count - 1; i >= 0; i--)
				{
					IndexedDictionary<TKey, TValue>.uzvTKaxbGtPSshSRGzwDSsrfFoZG uzvTKaxbGtPSshSRGzwDSsrfFoZG = this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[i];
					if (this.WlwgksApbsyeduSWJoNVeeOgWIDlb.Equals(A_1.Value, uzvTKaxbGtPSshSRGzwDSsrfFoZG.tkanFLmeRPeexFzEtxjzudHDkIbNA))
					{
						this.uliEJrhGmJOuMTHkekiPVAxpQQpi.RemoveAt(i);
						flag = true;
					}
				}
				return flag;
			}
			int num = this.IndexOfKey(A_1.Key);
			if (num < 0)
			{
				return false;
			}
			IndexedDictionary<TKey, TValue>.uzvTKaxbGtPSshSRGzwDSsrfFoZG uzvTKaxbGtPSshSRGzwDSsrfFoZG2 = this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[num];
			if (!this.WlwgksApbsyeduSWJoNVeeOgWIDlb.Equals(A_1.Value, uzvTKaxbGtPSshSRGzwDSsrfFoZG2.tkanFLmeRPeexFzEtxjzudHDkIbNA))
			{
				return false;
			}
			this.RemoveAt(num);
			return true;
		}

		// Token: 0x0600308C RID: 12428 RVA: 0x00033605 File Offset: 0x00031805
		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			return new IndexedDictionary<TKey, TValue>.Enumerator(this, 1);
		}

		// Token: 0x0600308D RID: 12429 RVA: 0x00033605 File Offset: 0x00031805
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new IndexedDictionary<TKey, TValue>.Enumerator(this, 1);
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x0600308E RID: 12430 RVA: 0x000B7820 File Offset: 0x000B5A20
		// (set) Token: 0x0600308F RID: 12431 RVA: 0x00033613 File Offset: 0x00031813
		TValue IDictionary<TKey, TValue>.Item
		{
			get
			{
				int num = this.IndexOfKey(A_1);
				if (num < 0)
				{
					string text = "Key \"";
					TKey tkey = A_1;
					throw new KeyNotFoundException(text + ((tkey != null) ? tkey.ToString() : null) + "\" does not exist.");
				}
				return this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[num].tkanFLmeRPeexFzEtxjzudHDkIbNA;
			}
			set
			{
				this.SetValue(A_1, value);
			}
		}

		// Token: 0x06003090 RID: 12432 RVA: 0x0003361D File Offset: 0x0003181D
		void IDictionary.Add(object key, object value)
		{
			this.Add((TKey)((object)key), (TValue)((object)value));
		}

		// Token: 0x06003091 RID: 12433 RVA: 0x00033631 File Offset: 0x00031831
		bool IDictionary.Contains(object key)
		{
			return this.ContainsKey((TKey)((object)key));
		}

		// Token: 0x06003092 RID: 12434 RVA: 0x0003363F File Offset: 0x0003183F
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return new IndexedDictionary<TKey, TValue>.Enumerator(this, 2);
		}

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06003093 RID: 12435 RVA: 0x00012B63 File Offset: 0x00010D63
		bool IDictionary.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06003094 RID: 12436 RVA: 0x00012B63 File Offset: 0x00010D63
		bool IDictionary.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x06003095 RID: 12437 RVA: 0x000335DF File Offset: 0x000317DF
		ICollection IDictionary.Keys
		{
			get
			{
				return new IndexedDictionary<TKey, TValue>.KeyCollection(this);
			}
		}

		// Token: 0x06003096 RID: 12438 RVA: 0x0003364D File Offset: 0x0003184D
		void IDictionary.Remove(object key)
		{
			this.Remove((TKey)((object)key));
		}

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06003097 RID: 12439 RVA: 0x000335E7 File Offset: 0x000317E7
		ICollection IDictionary.Values
		{
			get
			{
				return new IndexedDictionary<TKey, TValue>.ValueCollection(this);
			}
		}

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06003098 RID: 12440 RVA: 0x0003365C File Offset: 0x0003185C
		// (set) Token: 0x06003099 RID: 12441 RVA: 0x0003366F File Offset: 0x0003186F
		object IDictionary.Item
		{
			get
			{
				return this[(TKey)((object)key)];
			}
			set
			{
				this[(TKey)((object)key)] = (TValue)((object)value);
			}
		}

		// Token: 0x0600309A RID: 12442 RVA: 0x000B7880 File Offset: 0x000B5A80
		void ICollection.CopyTo(Array array, int index)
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
			int count = this.uliEJrhGmJOuMTHkekiPVAxpQQpi._count;
			for (int i = 0; i < count; i++)
			{
				array.SetValue(new KeyValuePair<TKey, TValue>(this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[i].dLGgGxcLhslIfjmiEcDLMsnsjVIOb, this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[i].tkanFLmeRPeexFzEtxjzudHDkIbNA), index++);
			}
		}

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x0600309B RID: 12443 RVA: 0x00033683 File Offset: 0x00031883
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.uliEJrhGmJOuMTHkekiPVAxpQQpi.IsSynchronized;
			}
		}

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x0600309C RID: 12444 RVA: 0x00033690 File Offset: 0x00031890
		object ICollection.SyncRoot
		{
			get
			{
				return this.uliEJrhGmJOuMTHkekiPVAxpQQpi.SyncRoot;
			}
		}

		// Token: 0x17000AA1 RID: 2721
		TValue IReadOnlyList<TValue>.this[int]
		{
			get
			{
				return this[A_1];
			}
		}

		// Token: 0x0600309E RID: 12446 RVA: 0x000336A6 File Offset: 0x000318A6
		int IReadOnlyList<TValue>.IndexOf(TValue A_1)
		{
			return this.IndexOfValue(A_1);
		}

		// Token: 0x0600309F RID: 12447 RVA: 0x000336AF File Offset: 0x000318AF
		bool IReadOnlyList<TValue>.Contains(TValue A_1)
		{
			return this.ContainsValue(A_1);
		}

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x060030A0 RID: 12448 RVA: 0x000336B8 File Offset: 0x000318B8
		int IReadOnlyList.Count
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x17000AA3 RID: 2723
		object IReadOnlyList.this[int]
		{
			get
			{
				return this[A_1];
			}
		}

		// Token: 0x060030A2 RID: 12450 RVA: 0x000336CE File Offset: 0x000318CE
		int IReadOnlyList.BitiAlKNwDlYWIqxcayMeUxpQptn(object A_1)
		{
			return this.IndexOfValue((TValue)((object)A_1));
		}

		// Token: 0x060030A3 RID: 12451 RVA: 0x000336DC File Offset: 0x000318DC
		bool IReadOnlyList.WbVbWnqAiOTpzXelwgnQbqKshimmA(object A_1)
		{
			return this.ContainsValue((TValue)((object)A_1));
		}

		// Token: 0x04001C46 RID: 7238
		private static readonly bool cKgjtzJxJLCNNgkDuOMmSlIJHpEy = ReflectionTools.IsValueType(typeof(TKey));

		// Token: 0x04001C47 RID: 7239
		private static readonly bool GaEWJeLfLFNiOAbtUOCHiXkgOmke = ReflectionTools.IsValueType(typeof(TValue));

		// Token: 0x04001C48 RID: 7240
		private IEqualityComparer<TKey> mZvKpQPeFmyLMoVuQSqMvZUfqofC = EqualityComparerNoAlloc<TKey>.Default;

		// Token: 0x04001C49 RID: 7241
		private IEqualityComparer<TValue> WlwgksApbsyeduSWJoNVeeOgWIDlb = EqualityComparerNoAlloc<TValue>.Default;

		// Token: 0x04001C4A RID: 7242
		private readonly AList<IndexedDictionary<TKey, TValue>.uzvTKaxbGtPSshSRGzwDSsrfFoZG> uliEJrhGmJOuMTHkekiPVAxpQQpi;

		// Token: 0x04001C4B RID: 7243
		private readonly ADictionary<TKey, int> McqSmtUzRIhJtPtmoFpGMrILlcnC;

		// Token: 0x04001C4C RID: 7244
		private bool zCHRLagfodhibIwrvQLzQQkaejdGb;

		// Token: 0x020004AD RID: 1197
		private struct uzvTKaxbGtPSshSRGzwDSsrfFoZG
		{
			// Token: 0x060030A5 RID: 12453 RVA: 0x00033714 File Offset: 0x00031914
			public uzvTKaxbGtPSshSRGzwDSsrfFoZG(\u0001 A_1, \u0002 A_2)
			{
				this.dLGgGxcLhslIfjmiEcDLMsnsjVIOb = A_1;
				this.tkanFLmeRPeexFzEtxjzudHDkIbNA = A_2;
			}

			// Token: 0x060030A6 RID: 12454 RVA: 0x00033724 File Offset: 0x00031924
			public KeyValuePair<\u0001, \u0002> plsIMmsdZwHERRUTQpXZwmnYXEcL()
			{
				return new KeyValuePair<\u0001, \u0002>(this.dLGgGxcLhslIfjmiEcDLMsnsjVIOb, this.tkanFLmeRPeexFzEtxjzudHDkIbNA);
			}

			// Token: 0x04001C4D RID: 7245
			public \u0001 dLGgGxcLhslIfjmiEcDLMsnsjVIOb;

			// Token: 0x04001C4E RID: 7246
			public \u0002 tkanFLmeRPeexFzEtxjzudHDkIbNA;
		}

		// Token: 0x020004AE RID: 1198
		[CustomObfuscation(rename = false)]
		[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
		[Serializable]
		public struct Enumerator : IDisposable, IEnumerator, IDictionaryEnumerator, IEnumerator<KeyValuePair<TKey, TValue>>
		{
			// Token: 0x060030A7 RID: 12455 RVA: 0x00033737 File Offset: 0x00031937
			internal Enumerator(IndexedDictionary<TKey, TValue> A_1, int A_2)
			{
				this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp = A_1;
				this.ZHwJMtcfBxTdrPnevGCyMkutlhgs = A_1.uliEJrhGmJOuMTHkekiPVAxpQQpi.Version;
				this.CdxQOLislCVcByNXjErsCCmpCDOmA = 0;
				this.yhjkdnvxsQFZFYxNJoGdYIaHAAWM = A_2;
				this.VRdhmsDTgHDxxhMhuNwmSoLJNySB = default(KeyValuePair<TKey, TValue>);
			}

			// Token: 0x060030A8 RID: 12456 RVA: 0x000B7924 File Offset: 0x000B5B24
			public bool MoveNext()
			{
				if (this.ZHwJMtcfBxTdrPnevGCyMkutlhgs != this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi.Version)
				{
					throw new Exception();
				}
				if (this.CdxQOLislCVcByNXjErsCCmpCDOmA < this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._count)
				{
					this.VRdhmsDTgHDxxhMhuNwmSoLJNySB = new KeyValuePair<TKey, TValue>(this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[this.CdxQOLislCVcByNXjErsCCmpCDOmA].dLGgGxcLhslIfjmiEcDLMsnsjVIOb, this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[this.CdxQOLislCVcByNXjErsCCmpCDOmA].tkanFLmeRPeexFzEtxjzudHDkIbNA);
					this.CdxQOLislCVcByNXjErsCCmpCDOmA++;
					return true;
				}
				this.CdxQOLislCVcByNXjErsCCmpCDOmA = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._count + 1;
				this.VRdhmsDTgHDxxhMhuNwmSoLJNySB = default(KeyValuePair<TKey, TValue>);
				return false;
			}

			// Token: 0x17000AA4 RID: 2724
			// (get) Token: 0x060030A9 RID: 12457 RVA: 0x0003376B File Offset: 0x0003196B
			public KeyValuePair<TKey, TValue> Current
			{
				get
				{
					return this.VRdhmsDTgHDxxhMhuNwmSoLJNySB;
				}
			}

			// Token: 0x060030AA RID: 12458 RVA: 0x00011D31 File Offset: 0x0000FF31
			public void Dispose()
			{
			}

			// Token: 0x17000AA5 RID: 2725
			// (get) Token: 0x060030AB RID: 12459 RVA: 0x000B79E8 File Offset: 0x000B5BE8
			object IEnumerator.Current
			{
				get
				{
					if (this.CdxQOLislCVcByNXjErsCCmpCDOmA == 0 || this.CdxQOLislCVcByNXjErsCCmpCDOmA == this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._count + 1)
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

			// Token: 0x060030AC RID: 12460 RVA: 0x00033773 File Offset: 0x00031973
			void IEnumerator.Reset()
			{
				if (this.ZHwJMtcfBxTdrPnevGCyMkutlhgs != this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi.Version)
				{
					throw new Exception();
				}
				this.CdxQOLislCVcByNXjErsCCmpCDOmA = 0;
				this.VRdhmsDTgHDxxhMhuNwmSoLJNySB = default(KeyValuePair<TKey, TValue>);
			}

			// Token: 0x17000AA6 RID: 2726
			// (get) Token: 0x060030AD RID: 12461 RVA: 0x000B7A74 File Offset: 0x000B5C74
			DictionaryEntry IDictionaryEnumerator.Entry
			{
				get
				{
					if (this.CdxQOLislCVcByNXjErsCCmpCDOmA == 0 || this.CdxQOLislCVcByNXjErsCCmpCDOmA == this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._count + 1)
					{
						throw new Exception();
					}
					return new DictionaryEntry(this.VRdhmsDTgHDxxhMhuNwmSoLJNySB.Key, this.VRdhmsDTgHDxxhMhuNwmSoLJNySB.Value);
				}
			}

			// Token: 0x17000AA7 RID: 2727
			// (get) Token: 0x060030AE RID: 12462 RVA: 0x000337A6 File Offset: 0x000319A6
			object IDictionaryEnumerator.Key
			{
				get
				{
					if (this.CdxQOLislCVcByNXjErsCCmpCDOmA == 0 || this.CdxQOLislCVcByNXjErsCCmpCDOmA == this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._count + 1)
					{
						throw new Exception();
					}
					return this.VRdhmsDTgHDxxhMhuNwmSoLJNySB.Key;
				}
			}

			// Token: 0x17000AA8 RID: 2728
			// (get) Token: 0x060030AF RID: 12463 RVA: 0x000337E0 File Offset: 0x000319E0
			object IDictionaryEnumerator.Value
			{
				get
				{
					if (this.CdxQOLislCVcByNXjErsCCmpCDOmA == 0 || this.CdxQOLislCVcByNXjErsCCmpCDOmA == this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._count + 1)
					{
						throw new Exception();
					}
					return this.VRdhmsDTgHDxxhMhuNwmSoLJNySB.Value;
				}
			}

			// Token: 0x04001C4F RID: 7247
			private IndexedDictionary<TKey, TValue> vDeLkTmsdUfQHwlDvBzJJtkqpiCp;

			// Token: 0x04001C50 RID: 7248
			private int ZHwJMtcfBxTdrPnevGCyMkutlhgs;

			// Token: 0x04001C51 RID: 7249
			private int CdxQOLislCVcByNXjErsCCmpCDOmA;

			// Token: 0x04001C52 RID: 7250
			private KeyValuePair<TKey, TValue> VRdhmsDTgHDxxhMhuNwmSoLJNySB;

			// Token: 0x04001C53 RID: 7251
			private int yhjkdnvxsQFZFYxNJoGdYIaHAAWM;

			// Token: 0x04001C54 RID: 7252
			internal const int DictEntry = 1;

			// Token: 0x04001C55 RID: 7253
			internal const int KeyValuePair = 2;
		}

		// Token: 0x020004AF RID: 1199
		[CustomObfuscation(rename = false)]
		[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
		[Serializable]
		public sealed class KeyCollection : IEnumerable, IEnumerable<TKey>, ICollection, ICollection<TKey>
		{
			// Token: 0x060030B0 RID: 12464 RVA: 0x0003381A File Offset: 0x00031A1A
			public KeyCollection(IndexedDictionary<TKey, TValue> A_1)
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException("dictionary");
				}
				this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp = A_1;
			}

			// Token: 0x060030B1 RID: 12465 RVA: 0x00033837 File Offset: 0x00031A37
			public IndexedDictionary<TKey, TValue>.KeyCollection.Enumerator GetEnumerator()
			{
				return new IndexedDictionary<TKey, TValue>.KeyCollection.Enumerator(this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp);
			}

			// Token: 0x060030B2 RID: 12466 RVA: 0x000B7AD0 File Offset: 0x000B5CD0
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
				int count = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._count;
				IndexedDictionary<TKey, TValue>.uzvTKaxbGtPSshSRGzwDSsrfFoZG[] items = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._items;
				for (int i = 0; i < count; i++)
				{
					array[index++] = items[i].dLGgGxcLhslIfjmiEcDLMsnsjVIOb;
				}
			}

			// Token: 0x17000AA9 RID: 2729
			// (get) Token: 0x060030B3 RID: 12467 RVA: 0x00033844 File Offset: 0x00031A44
			public int Count
			{
				get
				{
					return this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.Count;
				}
			}

			// Token: 0x17000AAA RID: 2730
			// (get) Token: 0x060030B4 RID: 12468 RVA: 0x0001301E File Offset: 0x0001121E
			bool ICollection<TKey>.IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x060030B5 RID: 12469 RVA: 0x00033277 File Offset: 0x00031477
			void ICollection<TKey>.Add(TKey A_1)
			{
				throw new Exception();
			}

			// Token: 0x060030B6 RID: 12470 RVA: 0x00033277 File Offset: 0x00031477
			void ICollection<TKey>.Clear()
			{
				throw new Exception();
			}

			// Token: 0x060030B7 RID: 12471 RVA: 0x00033851 File Offset: 0x00031A51
			bool ICollection<TKey>.Contains(TKey A_1)
			{
				return this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.ContainsKey(A_1);
			}

			// Token: 0x060030B8 RID: 12472 RVA: 0x00033277 File Offset: 0x00031477
			bool ICollection<TKey>.Remove(TKey A_1)
			{
				throw new Exception();
			}

			// Token: 0x060030B9 RID: 12473 RVA: 0x0003385F File Offset: 0x00031A5F
			IEnumerator<TKey> IEnumerable<TKey>.GetEnumerator()
			{
				return new IndexedDictionary<TKey, TValue>.KeyCollection.Enumerator(this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp);
			}

			// Token: 0x060030BA RID: 12474 RVA: 0x0003385F File Offset: 0x00031A5F
			IEnumerator IEnumerable.GetEnumerator()
			{
				return new IndexedDictionary<TKey, TValue>.KeyCollection.Enumerator(this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp);
			}

			// Token: 0x060030BB RID: 12475 RVA: 0x000B7B60 File Offset: 0x000B5D60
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
				int count = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._count;
				IndexedDictionary<TKey, TValue>.uzvTKaxbGtPSshSRGzwDSsrfFoZG[] items = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._items;
				try
				{
					for (int i = 0; i < count; i++)
					{
						array3[index++] = items[i].dLGgGxcLhslIfjmiEcDLMsnsjVIOb;
					}
				}
				catch (ArrayTypeMismatchException)
				{
					throw new Exception();
				}
			}

			// Token: 0x17000AAB RID: 2731
			// (get) Token: 0x060030BC RID: 12476 RVA: 0x00012B63 File Offset: 0x00010D63
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000AAC RID: 2732
			// (get) Token: 0x060030BD RID: 12477 RVA: 0x00033871 File Offset: 0x00031A71
			object ICollection.SyncRoot
			{
				get
				{
					return this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.SyncRoot;
				}
			}

			// Token: 0x04001C56 RID: 7254
			private IndexedDictionary<TKey, TValue> vDeLkTmsdUfQHwlDvBzJJtkqpiCp;

			// Token: 0x020004B0 RID: 1200
			[CustomObfuscation(rename = false)]
			[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
			[Serializable]
			public struct Enumerator : IDisposable, IEnumerator, IEnumerator<TKey>
			{
				// Token: 0x060030BE RID: 12478 RVA: 0x0003387E File Offset: 0x00031A7E
				internal Enumerator(IndexedDictionary<TKey, TValue> A_1)
				{
					this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp = A_1;
					this.ZHwJMtcfBxTdrPnevGCyMkutlhgs = A_1.uliEJrhGmJOuMTHkekiPVAxpQQpi.Version;
					this.CdxQOLislCVcByNXjErsCCmpCDOmA = 0;
					this.DQYIrmddIgJDPpahJzkDQKuVrsxn = default(TKey);
				}

				// Token: 0x060030BF RID: 12479 RVA: 0x00011D31 File Offset: 0x0000FF31
				public void Dispose()
				{
				}

				// Token: 0x060030C0 RID: 12480 RVA: 0x000B7C50 File Offset: 0x000B5E50
				public bool MoveNext()
				{
					if (this.ZHwJMtcfBxTdrPnevGCyMkutlhgs != this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi.Version)
					{
						throw new Exception();
					}
					if (this.CdxQOLislCVcByNXjErsCCmpCDOmA < this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._count)
					{
						this.DQYIrmddIgJDPpahJzkDQKuVrsxn = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[this.CdxQOLislCVcByNXjErsCCmpCDOmA].dLGgGxcLhslIfjmiEcDLMsnsjVIOb;
						this.CdxQOLislCVcByNXjErsCCmpCDOmA++;
						return true;
					}
					this.CdxQOLislCVcByNXjErsCCmpCDOmA = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._count + 1;
					this.DQYIrmddIgJDPpahJzkDQKuVrsxn = default(TKey);
					return false;
				}

				// Token: 0x17000AAD RID: 2733
				// (get) Token: 0x060030C1 RID: 12481 RVA: 0x000338AB File Offset: 0x00031AAB
				public TKey Current
				{
					get
					{
						return this.DQYIrmddIgJDPpahJzkDQKuVrsxn;
					}
				}

				// Token: 0x17000AAE RID: 2734
				// (get) Token: 0x060030C2 RID: 12482 RVA: 0x000338B3 File Offset: 0x00031AB3
				object IEnumerator.Current
				{
					get
					{
						if (this.CdxQOLislCVcByNXjErsCCmpCDOmA == 0 || this.CdxQOLislCVcByNXjErsCCmpCDOmA == this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._count + 1)
						{
							throw new Exception();
						}
						return this.DQYIrmddIgJDPpahJzkDQKuVrsxn;
					}
				}

				// Token: 0x060030C3 RID: 12483 RVA: 0x000338E8 File Offset: 0x00031AE8
				void IEnumerator.Reset()
				{
					if (this.ZHwJMtcfBxTdrPnevGCyMkutlhgs != this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi.Version)
					{
						throw new Exception();
					}
					this.CdxQOLislCVcByNXjErsCCmpCDOmA = 0;
					this.DQYIrmddIgJDPpahJzkDQKuVrsxn = default(TKey);
				}

				// Token: 0x04001C57 RID: 7255
				private IndexedDictionary<TKey, TValue> vDeLkTmsdUfQHwlDvBzJJtkqpiCp;

				// Token: 0x04001C58 RID: 7256
				private int CdxQOLislCVcByNXjErsCCmpCDOmA;

				// Token: 0x04001C59 RID: 7257
				private int ZHwJMtcfBxTdrPnevGCyMkutlhgs;

				// Token: 0x04001C5A RID: 7258
				private TKey DQYIrmddIgJDPpahJzkDQKuVrsxn;
			}
		}

		// Token: 0x020004B1 RID: 1201
		[CustomObfuscation(rename = false)]
		[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
		[Serializable]
		public sealed class ValueCollection : IEnumerable, ICollection, ICollection<TValue>, IEnumerable<TValue>
		{
			// Token: 0x060030C4 RID: 12484 RVA: 0x0003391B File Offset: 0x00031B1B
			public ValueCollection(IndexedDictionary<TKey, TValue> A_1)
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException("dictionary");
				}
				this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp = A_1;
			}

			// Token: 0x060030C5 RID: 12485 RVA: 0x00033938 File Offset: 0x00031B38
			public IndexedDictionary<TKey, TValue>.ValueCollection.Enumerator GetEnumerator()
			{
				return new IndexedDictionary<TKey, TValue>.ValueCollection.Enumerator(this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp);
			}

			// Token: 0x060030C6 RID: 12486 RVA: 0x000B7CF0 File Offset: 0x000B5EF0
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
				int count = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._count;
				IndexedDictionary<TKey, TValue>.uzvTKaxbGtPSshSRGzwDSsrfFoZG[] items = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._items;
				for (int i = 0; i < count; i++)
				{
					array[index++] = items[i].tkanFLmeRPeexFzEtxjzudHDkIbNA;
				}
			}

			// Token: 0x17000AAF RID: 2735
			// (get) Token: 0x060030C7 RID: 12487 RVA: 0x00033945 File Offset: 0x00031B45
			public int Count
			{
				get
				{
					return this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.Count;
				}
			}

			// Token: 0x17000AB0 RID: 2736
			// (get) Token: 0x060030C8 RID: 12488 RVA: 0x0001301E File Offset: 0x0001121E
			bool ICollection<TValue>.IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x060030C9 RID: 12489 RVA: 0x00033277 File Offset: 0x00031477
			void ICollection<TValue>.Add(TValue A_1)
			{
				throw new Exception();
			}

			// Token: 0x060030CA RID: 12490 RVA: 0x00033277 File Offset: 0x00031477
			bool ICollection<TValue>.Remove(TValue A_1)
			{
				throw new Exception();
			}

			// Token: 0x060030CB RID: 12491 RVA: 0x00033277 File Offset: 0x00031477
			void ICollection<TValue>.Clear()
			{
				throw new Exception();
			}

			// Token: 0x060030CC RID: 12492 RVA: 0x00033952 File Offset: 0x00031B52
			bool ICollection<TValue>.Contains(TValue A_1)
			{
				return this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.ContainsValue(A_1);
			}

			// Token: 0x060030CD RID: 12493 RVA: 0x00033960 File Offset: 0x00031B60
			IEnumerator<TValue> IEnumerable<TValue>.GetEnumerator()
			{
				return new IndexedDictionary<TKey, TValue>.ValueCollection.Enumerator(this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp);
			}

			// Token: 0x060030CE RID: 12494 RVA: 0x00033960 File Offset: 0x00031B60
			IEnumerator IEnumerable.GetEnumerator()
			{
				return new IndexedDictionary<TKey, TValue>.ValueCollection.Enumerator(this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp);
			}

			// Token: 0x060030CF RID: 12495 RVA: 0x000B7D7C File Offset: 0x000B5F7C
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
				int count = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._count;
				IndexedDictionary<TKey, TValue>.uzvTKaxbGtPSshSRGzwDSsrfFoZG[] items = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._items;
				try
				{
					for (int i = 0; i < count; i++)
					{
						array3[index++] = items[i].tkanFLmeRPeexFzEtxjzudHDkIbNA;
					}
				}
				catch (ArrayTypeMismatchException)
				{
					throw new Exception();
				}
			}

			// Token: 0x17000AB1 RID: 2737
			// (get) Token: 0x060030D0 RID: 12496 RVA: 0x00012B63 File Offset: 0x00010D63
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000AB2 RID: 2738
			// (get) Token: 0x060030D1 RID: 12497 RVA: 0x00033972 File Offset: 0x00031B72
			object ICollection.SyncRoot
			{
				get
				{
					return this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.SyncRoot;
				}
			}

			// Token: 0x04001C5B RID: 7259
			private IndexedDictionary<TKey, TValue> vDeLkTmsdUfQHwlDvBzJJtkqpiCp;

			// Token: 0x020004B2 RID: 1202
			[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
			[CustomObfuscation(rename = false)]
			[Serializable]
			public struct Enumerator : IDisposable, IEnumerator, IEnumerator<TValue>
			{
				// Token: 0x060030D2 RID: 12498 RVA: 0x0003397F File Offset: 0x00031B7F
				internal Enumerator(IndexedDictionary<TKey, TValue> A_1)
				{
					this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp = A_1;
					this.ZHwJMtcfBxTdrPnevGCyMkutlhgs = A_1.uliEJrhGmJOuMTHkekiPVAxpQQpi.Version;
					this.CdxQOLislCVcByNXjErsCCmpCDOmA = 0;
					this.MuADOVgCVqZepAgAMVWBBarJALaWA = default(TValue);
				}

				// Token: 0x060030D3 RID: 12499 RVA: 0x00011D31 File Offset: 0x0000FF31
				public void Dispose()
				{
				}

				// Token: 0x060030D4 RID: 12500 RVA: 0x000B7E6C File Offset: 0x000B606C
				public bool MoveNext()
				{
					if (this.ZHwJMtcfBxTdrPnevGCyMkutlhgs != this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi.Version)
					{
						throw new Exception();
					}
					if (this.CdxQOLislCVcByNXjErsCCmpCDOmA < this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._count)
					{
						this.MuADOVgCVqZepAgAMVWBBarJALaWA = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[this.CdxQOLislCVcByNXjErsCCmpCDOmA].tkanFLmeRPeexFzEtxjzudHDkIbNA;
						this.CdxQOLislCVcByNXjErsCCmpCDOmA++;
						return true;
					}
					this.CdxQOLislCVcByNXjErsCCmpCDOmA = this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._count + 1;
					this.MuADOVgCVqZepAgAMVWBBarJALaWA = default(TValue);
					return false;
				}

				// Token: 0x17000AB3 RID: 2739
				// (get) Token: 0x060030D5 RID: 12501 RVA: 0x000339AC File Offset: 0x00031BAC
				public TValue Current
				{
					get
					{
						return this.MuADOVgCVqZepAgAMVWBBarJALaWA;
					}
				}

				// Token: 0x17000AB4 RID: 2740
				// (get) Token: 0x060030D6 RID: 12502 RVA: 0x000339B4 File Offset: 0x00031BB4
				object IEnumerator.Current
				{
					get
					{
						if (this.CdxQOLislCVcByNXjErsCCmpCDOmA == 0 || this.CdxQOLislCVcByNXjErsCCmpCDOmA == this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi._count + 1)
						{
							throw new Exception();
						}
						return this.MuADOVgCVqZepAgAMVWBBarJALaWA;
					}
				}

				// Token: 0x060030D7 RID: 12503 RVA: 0x000339E9 File Offset: 0x00031BE9
				void IEnumerator.Reset()
				{
					if (this.ZHwJMtcfBxTdrPnevGCyMkutlhgs != this.vDeLkTmsdUfQHwlDvBzJJtkqpiCp.uliEJrhGmJOuMTHkekiPVAxpQQpi.Version)
					{
						throw new Exception();
					}
					this.CdxQOLislCVcByNXjErsCCmpCDOmA = 0;
					this.MuADOVgCVqZepAgAMVWBBarJALaWA = default(TValue);
				}

				// Token: 0x04001C5C RID: 7260
				private IndexedDictionary<TKey, TValue> vDeLkTmsdUfQHwlDvBzJJtkqpiCp;

				// Token: 0x04001C5D RID: 7261
				private int CdxQOLislCVcByNXjErsCCmpCDOmA;

				// Token: 0x04001C5E RID: 7262
				private int ZHwJMtcfBxTdrPnevGCyMkutlhgs;

				// Token: 0x04001C5F RID: 7263
				private TValue MuADOVgCVqZepAgAMVWBBarJALaWA;
			}
		}
	}
}
