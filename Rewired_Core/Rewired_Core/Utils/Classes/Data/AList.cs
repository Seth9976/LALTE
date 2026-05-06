using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using UnityEngine;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004B7 RID: 1207
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[Serializable]
	internal class AList<T> : IList, IEnumerable, IEnumerable<T>, ICollection, ICollection<T>, IList<T>
	{
		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x0600311A RID: 12570 RVA: 0x00033DA5 File Offset: 0x00031FA5
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x0600311B RID: 12571 RVA: 0x00033DAD File Offset: 0x00031FAD
		public int Capacity
		{
			get
			{
				return this.bNvVsHFioErMByZsarmsYkrJbJBJA;
			}
		}

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x0600311C RID: 12572 RVA: 0x00033DB5 File Offset: 0x00031FB5
		public int FreeSpace
		{
			get
			{
				return this.qcPUNqqBcHinNqIWTgyhtrTYXLrX - this._count;
			}
		}

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x0600311D RID: 12573 RVA: 0x00033DC4 File Offset: 0x00031FC4
		public bool IsFixedSize
		{
			get
			{
				return !this.OFFOSSKhraIemtUahNhuJIjGZmNf;
			}
		}

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x0600311E RID: 12574 RVA: 0x00033DCF File Offset: 0x00031FCF
		// (set) Token: 0x0600311F RID: 12575 RVA: 0x00033DD7 File Offset: 0x00031FD7
		public IEqualityComparer<T> EqualityComparer
		{
			get
			{
				return this.bIdfprGxOOgmqDvOUVaATNeJJKcRA;
			}
			set
			{
				if (value == null)
				{
					value = EqualityComparerNoAlloc<T>.Default;
				}
				this.bIdfprGxOOgmqDvOUVaATNeJJKcRA = value;
			}
		}

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06003120 RID: 12576 RVA: 0x00033DEA File Offset: 0x00031FEA
		public int Version
		{
			get
			{
				return this.GbErsfmQpTDLgUhXDBIsnWsSeWvR;
			}
		}

		// Token: 0x17000AC9 RID: 2761
		public T this[int index]
		{
			get
			{
				if (index >= this._count)
				{
					throw new IndexOutOfRangeException();
				}
				return this._items[index];
			}
			set
			{
				if (index >= this._count)
				{
					throw new IndexOutOfRangeException();
				}
				this._items[index] = value;
				this.GbErsfmQpTDLgUhXDBIsnWsSeWvR++;
			}
		}

		// Token: 0x06003123 RID: 12579 RVA: 0x00033E3B File Offset: 0x0003203B
		public AList()
			: this(0, 0, 0)
		{
		}

		// Token: 0x06003124 RID: 12580 RVA: 0x00033E46 File Offset: 0x00032046
		public AList(int A_1)
			: this(A_1, 0, 0)
		{
		}

		// Token: 0x06003125 RID: 12581 RVA: 0x00033E51 File Offset: 0x00032051
		public AList(int A_1, int A_2)
			: this(A_1, A_2, 0)
		{
		}

		// Token: 0x06003126 RID: 12582 RVA: 0x000B8930 File Offset: 0x000B6B30
		public AList(int A_1, int A_2, int A_3)
		{
			this.bIdfprGxOOgmqDvOUVaATNeJJKcRA = EqualityComparerNoAlloc<T>.Default;
			base..ctor();
			if (A_1 < 0)
			{
				throw new ArgumentOutOfRangeException("startingCapacity cannot be a negative value.");
			}
			if (A_3 < 0)
			{
				A_3 = 0;
			}
			if (A_2 < 0)
			{
				A_2 = 0;
			}
			if (A_1 > 0 && A_2 > 0 && A_2 < A_1)
			{
				throw new ArgumentOutOfRangeException("maxCapacity must be >= startingCapacity or zero for unlimited.");
			}
			if (A_2 == 0 || A_2 > A_1)
			{
				this.OFFOSSKhraIemtUahNhuJIjGZmNf = true;
			}
			if (!this.OFFOSSKhraIemtUahNhuJIjGZmNf && A_1 == 0)
			{
				throw new ArgumentOutOfRangeException("startingCapacity must be > 0 if non-expandable.");
			}
			if (this.OFFOSSKhraIemtUahNhuJIjGZmNf && A_3 == 0)
			{
				this.kxacHlkpApikznwFrIOcKpIbWzmz = true;
				A_3 = 1;
			}
			this.jNFGGtIGyeahaBZFNSrSdhDzniIN = A_3;
			this.bNvVsHFioErMByZsarmsYkrJbJBJA = A_1;
			this.qcPUNqqBcHinNqIWTgyhtrTYXLrX = ((A_2 == 0) ? int.MaxValue : A_2);
			this._count = 0;
			if (this.bNvVsHFioErMByZsarmsYkrJbJBJA == 0)
			{
				this._items = AList<T>.sddEBGgxHYMwAjQHYpqXsIIwqCkA;
				return;
			}
			this._items = new T[A_1];
		}

		// Token: 0x06003127 RID: 12583 RVA: 0x00033E5C File Offset: 0x0003205C
		public AList(IEnumerable<T> A_1)
			: this(A_1, 0, 0)
		{
		}

		// Token: 0x06003128 RID: 12584 RVA: 0x000B8A04 File Offset: 0x000B6C04
		public AList(IEnumerable<T> A_1, int A_2, int A_3)
		{
			this.bIdfprGxOOgmqDvOUVaATNeJJKcRA = EqualityComparerNoAlloc<T>.Default;
			base..ctor();
			if (A_1 == null)
			{
				throw new ArgumentNullException("collection");
			}
			if (A_3 < 0)
			{
				A_3 = 0;
			}
			if (A_2 < 0)
			{
				A_2 = 0;
			}
			T[] array = null;
			ICollection<T> collection = A_1 as ICollection<T>;
			if (collection != null)
			{
				int count = collection.Count;
				if (count == 0)
				{
					array = AList<T>.sddEBGgxHYMwAjQHYpqXsIIwqCkA;
				}
				else
				{
					array = new T[count];
					collection.CopyTo(array, 0);
				}
			}
			else
			{
				using (IEnumerator<T> enumerator = A_1.GetEnumerator())
				{
					List<T> list = new List<T>();
					while (enumerator.MoveNext())
					{
						T t = enumerator.Current;
						list.Add(t);
					}
					if (list.Count > 0)
					{
						array = list.ToArray();
					}
				}
			}
			int num = ((array != null) ? array.Length : 0);
			if (num > 0 && A_2 > 0 && A_2 < num)
			{
				throw new ArgumentOutOfRangeException("maxCapacity must be >= startingCapacity or zero for unlimited.");
			}
			if (A_2 == 0 || A_2 > num)
			{
				this.OFFOSSKhraIemtUahNhuJIjGZmNf = true;
			}
			if (!this.OFFOSSKhraIemtUahNhuJIjGZmNf && num == 0)
			{
				throw new ArgumentOutOfRangeException("startingCapacity must be > 0 if non-expandable.");
			}
			if (this.OFFOSSKhraIemtUahNhuJIjGZmNf && A_3 == 0)
			{
				this.kxacHlkpApikznwFrIOcKpIbWzmz = true;
				A_3 = 1;
			}
			this.jNFGGtIGyeahaBZFNSrSdhDzniIN = A_3;
			this.bNvVsHFioErMByZsarmsYkrJbJBJA = num;
			this.qcPUNqqBcHinNqIWTgyhtrTYXLrX = ((A_2 == 0) ? int.MaxValue : A_2);
			this._items = ((array != null) ? array : AList<T>.sddEBGgxHYMwAjQHYpqXsIIwqCkA);
			this._count = num;
		}

		// Token: 0x06003129 RID: 12585 RVA: 0x000B8B58 File Offset: 0x000B6D58
		public T GetRandom()
		{
			if (this._count == 0)
			{
				return default(T);
			}
			return this._items[Random.Range(0, this._count)];
		}

		// Token: 0x0600312A RID: 12586 RVA: 0x000B8B90 File Offset: 0x000B6D90
		public int Add(T item)
		{
			if (this._count == this.bNvVsHFioErMByZsarmsYkrJbJBJA && this.qQgBEGasPDvgSFiEoCpwdbquFiHM(this.jNFGGtIGyeahaBZFNSrSdhDzniIN, false) == 0)
			{
				return -1;
			}
			int count = this._count;
			this._items[count] = item;
			this._count++;
			return count;
		}

		// Token: 0x0600312B RID: 12587 RVA: 0x000B8BE0 File Offset: 0x000B6DE0
		public bool Add(T[] items, int count = 0, int startIndex = 0, bool allowPartialAdd = false)
		{
			if (items == null || items.Length == 0)
			{
				return true;
			}
			if (startIndex >= items.Length)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			if (count + startIndex > items.Length)
			{
				throw new ArgumentOutOfRangeException("count + startIndex cannot be larger than the array.");
			}
			if (count <= 0)
			{
				count = items.Length - startIndex;
			}
			if (count == 0)
			{
				return true;
			}
			int num = this.bNvVsHFioErMByZsarmsYkrJbJBJA - this._count;
			if (count > num)
			{
				int num2 = this.qQgBEGasPDvgSFiEoCpwdbquFiHM(Math.Max(num, this.jNFGGtIGyeahaBZFNSrSdhDzniIN), true);
				if (num2 == 0)
				{
					return false;
				}
				if (num2 < count && !allowPartialAdd)
				{
					return false;
				}
				count = this.qQgBEGasPDvgSFiEoCpwdbquFiHM(Math.Max(num, this.jNFGGtIGyeahaBZFNSrSdhDzniIN), false);
			}
			Array.Copy(items, startIndex, this._items, this._count, count);
			this._count += count;
			this.GbErsfmQpTDLgUhXDBIsnWsSeWvR++;
			return true;
		}

		// Token: 0x0600312C RID: 12588 RVA: 0x000B8CA8 File Offset: 0x000B6EA8
		public bool Add(AList<T> items, int count = 0, int startIndex = 0, bool allowPartialAdd = false)
		{
			if (items == null || items._count == 0)
			{
				return true;
			}
			if (startIndex >= items._count)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			if (count + startIndex > items._count)
			{
				throw new ArgumentOutOfRangeException("count + startIndex cannot be larger than the list.");
			}
			if (count <= 0)
			{
				count = items._count - startIndex;
			}
			if (count == 0)
			{
				return true;
			}
			int num = this.bNvVsHFioErMByZsarmsYkrJbJBJA - this._count;
			if (count > num)
			{
				int num2 = this.qQgBEGasPDvgSFiEoCpwdbquFiHM(Math.Max(num, this.jNFGGtIGyeahaBZFNSrSdhDzniIN), true);
				if (num2 == 0)
				{
					return false;
				}
				if (num2 < count && !allowPartialAdd)
				{
					return false;
				}
				count = this.qQgBEGasPDvgSFiEoCpwdbquFiHM(Math.Max(num, this.jNFGGtIGyeahaBZFNSrSdhDzniIN), false);
			}
			Array.Copy(items._items, startIndex, this._items, this._count, count);
			this._count += count;
			this.GbErsfmQpTDLgUhXDBIsnWsSeWvR++;
			return true;
		}

		// Token: 0x0600312D RID: 12589 RVA: 0x000B8D80 File Offset: 0x000B6F80
		public int AddIfUnique(T item)
		{
			int num = this.IndexOf(item);
			if (num >= 0)
			{
				return num;
			}
			return this.Add(item);
		}

		// Token: 0x0600312E RID: 12590 RVA: 0x000B8DA4 File Offset: 0x000B6FA4
		public int AddToFirstOpenSpace(T item)
		{
			T t = default(T);
			for (int i = 0; i < this._count; i++)
			{
				if (this.bIdfprGxOOgmqDvOUVaATNeJJKcRA.Equals(this._items[i], t))
				{
					this._items[i] = item;
					return i;
				}
			}
			if (this._count < this.qcPUNqqBcHinNqIWTgyhtrTYXLrX)
			{
				return this.Add(item);
			}
			return -1;
		}

		// Token: 0x0600312F RID: 12591 RVA: 0x000B8E0C File Offset: 0x000B700C
		public int AddToFirstOpenSpace(T item, T openSpaceEquals)
		{
			for (int i = 0; i < this._count; i++)
			{
				if (this.bIdfprGxOOgmqDvOUVaATNeJJKcRA.Equals(this._items[i], openSpaceEquals))
				{
					this._items[i] = item;
					return i;
				}
			}
			if (this._count < this.qcPUNqqBcHinNqIWTgyhtrTYXLrX)
			{
				return this.Add(item);
			}
			return -1;
		}

		// Token: 0x06003130 RID: 12592 RVA: 0x000B8E6C File Offset: 0x000B706C
		public bool Insert(int index, T item)
		{
			if (index < 0 || index > this._count)
			{
				throw new IndexOutOfRangeException();
			}
			if (this._count == this.bNvVsHFioErMByZsarmsYkrJbJBJA && this.qQgBEGasPDvgSFiEoCpwdbquFiHM(this.jNFGGtIGyeahaBZFNSrSdhDzniIN, false) == 0)
			{
				return false;
			}
			if (index < this._count)
			{
				Array.Copy(this._items, index, this._items, index + 1, this._count - index);
			}
			this._items[index] = item;
			this._count++;
			this.GbErsfmQpTDLgUhXDBIsnWsSeWvR++;
			return true;
		}

		// Token: 0x06003131 RID: 12593 RVA: 0x000B8EFC File Offset: 0x000B70FC
		public bool Remove(T item)
		{
			int num = this.IndexOf(item);
			if (num < 0)
			{
				return false;
			}
			this.RemoveAt(num);
			return true;
		}

		// Token: 0x06003132 RID: 12594 RVA: 0x000B8F20 File Offset: 0x000B7120
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= this._count)
			{
				throw new IndexOutOfRangeException();
			}
			this._count--;
			if (index < this._count)
			{
				Array.Copy(this._items, index + 1, this._items, index, this._count - index);
			}
			this._items[this._count] = default(T);
			this.GbErsfmQpTDLgUhXDBIsnWsSeWvR++;
		}

		// Token: 0x06003133 RID: 12595 RVA: 0x00033E67 File Offset: 0x00032067
		public bool Contains(T item)
		{
			return this.Contains(item, this.bIdfprGxOOgmqDvOUVaATNeJJKcRA);
		}

		// Token: 0x06003134 RID: 12596 RVA: 0x000B8F9C File Offset: 0x000B719C
		public bool Contains(T item, IEqualityComparer<T> comparer)
		{
			if (comparer == null)
			{
				throw new ArgumentNullException("comparer");
			}
			for (int i = 0; i < this._count; i++)
			{
				if (comparer.Equals(this._items[i], item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003135 RID: 12597 RVA: 0x00033E76 File Offset: 0x00032076
		public int IndexOf(T item)
		{
			return this.IndexOf(item, this.bIdfprGxOOgmqDvOUVaATNeJJKcRA);
		}

		// Token: 0x06003136 RID: 12598 RVA: 0x00033E85 File Offset: 0x00032085
		public int IndexOf(T item, int index)
		{
			return this.IndexOf(item, index, this.bIdfprGxOOgmqDvOUVaATNeJJKcRA);
		}

		// Token: 0x06003137 RID: 12599 RVA: 0x00033E95 File Offset: 0x00032095
		public int IndexOf(T item, int index, int count)
		{
			return this.IndexOf(item, index, count, this.bIdfprGxOOgmqDvOUVaATNeJJKcRA);
		}

		// Token: 0x06003138 RID: 12600 RVA: 0x000B8FE0 File Offset: 0x000B71E0
		public int IndexOf(T item, IEqualityComparer<T> comparer)
		{
			if (comparer == null)
			{
				throw new ArgumentNullException("comparer");
			}
			for (int i = 0; i < this._count; i++)
			{
				if (comparer.Equals(this._items[i], item))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06003139 RID: 12601 RVA: 0x000B9024 File Offset: 0x000B7224
		public int IndexOf(T item, int index, IEqualityComparer<T> comparer)
		{
			if (index < 0 || index >= this._count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			for (int i = index; i < this._count; i++)
			{
				if (comparer.Equals(this._items[i], item))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600313A RID: 12602 RVA: 0x000B9074 File Offset: 0x000B7274
		public int IndexOf(T item, int index, int count, IEqualityComparer<T> comparer)
		{
			if (index < 0 || index >= this._count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index + count > this._count)
			{
				throw new ArgumentOutOfRangeException();
			}
			int num = index + count;
			for (int i = index; i < num; i++)
			{
				if (comparer.Equals(this._items[i], item))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600313B RID: 12603 RVA: 0x00033EA6 File Offset: 0x000320A6
		public void Reverse()
		{
			this.Reverse(0, this.Count);
		}

		// Token: 0x0600313C RID: 12604 RVA: 0x000B90E4 File Offset: 0x000B72E4
		public void Reverse(int index, int count)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this._count - index < count)
			{
				throw new ArgumentOutOfRangeException();
			}
			Array.Reverse(this._items, index, count);
			this.GbErsfmQpTDLgUhXDBIsnWsSeWvR++;
		}

		// Token: 0x0600313D RID: 12605 RVA: 0x00033EB5 File Offset: 0x000320B5
		public void Sort()
		{
			this.Sort(0, this.Count, null);
		}

		// Token: 0x0600313E RID: 12606 RVA: 0x00033EC5 File Offset: 0x000320C5
		public void Sort(IComparer<T> comparer)
		{
			this.Sort(0, this.Count, comparer);
		}

		// Token: 0x0600313F RID: 12607 RVA: 0x000B913C File Offset: 0x000B733C
		public void Sort(int index, int count, IComparer<T> comparer)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this._count - index < count)
			{
				throw new ArgumentOutOfRangeException();
			}
			Array.Sort<T>(this._items, index, count, comparer);
			this.GbErsfmQpTDLgUhXDBIsnWsSeWvR++;
		}

		// Token: 0x06003140 RID: 12608 RVA: 0x000B9194 File Offset: 0x000B7394
		public List<T> GetRange(int index, int count)
		{
			if (index < 0 || index >= this._count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this._count - index < count)
			{
				throw new ArgumentOutOfRangeException();
			}
			T[] array = new T[count];
			Array.Copy(this._items, index, array, 0, count);
			return new List<T>(array);
		}

		// Token: 0x06003141 RID: 12609 RVA: 0x00033ED5 File Offset: 0x000320D5
		public ReadOnlyCollection<T> AsReadOnly()
		{
			return new ReadOnlyCollection<T>(this);
		}

		// Token: 0x06003142 RID: 12610 RVA: 0x00033EDD File Offset: 0x000320DD
		public bool Exists(Predicate<T> match)
		{
			return this.FindIndex(match) != -1;
		}

		// Token: 0x06003143 RID: 12611 RVA: 0x000B91F8 File Offset: 0x000B73F8
		public T Find(Predicate<T> match)
		{
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			for (int i = 0; i < this._count; i++)
			{
				if (match.Invoke(this._items[i]))
				{
					return this._items[i];
				}
			}
			return default(T);
		}

		// Token: 0x06003144 RID: 12612 RVA: 0x000B9250 File Offset: 0x000B7450
		public List<T> FindAll(Predicate<T> match)
		{
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			List<T> list = new List<T>();
			for (int i = 0; i < this._count; i++)
			{
				if (match.Invoke(this._items[i]))
				{
					list.Add(this._items[i]);
				}
			}
			return list;
		}

		// Token: 0x06003145 RID: 12613 RVA: 0x00033EEC File Offset: 0x000320EC
		public int FindIndex(Predicate<T> match)
		{
			return this.FindIndex(0, this._count, match);
		}

		// Token: 0x06003146 RID: 12614 RVA: 0x00033EFC File Offset: 0x000320FC
		public int FindIndex(int startIndex, Predicate<T> match)
		{
			return this.FindIndex(startIndex, this._count - startIndex, match);
		}

		// Token: 0x06003147 RID: 12615 RVA: 0x000B92AC File Offset: 0x000B74AC
		public int FindIndex(int startIndex, int count, Predicate<T> match)
		{
			if (startIndex > this._count)
			{
				throw new ArgumentNullException("startIndex");
			}
			if (count < 0 || startIndex > this._count - count)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			int num = startIndex + count;
			for (int i = startIndex; i < num; i++)
			{
				if (match.Invoke(this._items[i]))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06003148 RID: 12616 RVA: 0x000B9318 File Offset: 0x000B7518
		public T FindLast(Predicate<T> match)
		{
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			for (int i = this._count - 1; i >= 0; i--)
			{
				if (match.Invoke(this._items[i]))
				{
					return this._items[i];
				}
			}
			return default(T);
		}

		// Token: 0x06003149 RID: 12617 RVA: 0x00033F0E File Offset: 0x0003210E
		public int FindLastIndex(Predicate<T> match)
		{
			return this.FindLastIndex(this._count - 1, this._count, match);
		}

		// Token: 0x0600314A RID: 12618 RVA: 0x00033F25 File Offset: 0x00032125
		public int FindLastIndex(int startIndex, Predicate<T> match)
		{
			return this.FindLastIndex(startIndex, startIndex + 1, match);
		}

		// Token: 0x0600314B RID: 12619 RVA: 0x000B9370 File Offset: 0x000B7570
		public int FindLastIndex(int startIndex, int count, Predicate<T> match)
		{
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			if (this._count == 0)
			{
				if (startIndex != -1)
				{
					throw new ArgumentOutOfRangeException("startIndex");
				}
			}
			else if (startIndex >= this._count)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			if (count < 0 || startIndex - count + 1 < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			int num = startIndex - count;
			for (int i = startIndex; i > num; i--)
			{
				if (match.Invoke(this._items[i]))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600314C RID: 12620 RVA: 0x000B93F0 File Offset: 0x000B75F0
		public void ForEach(Action<T> action)
		{
			if (this._count == 0)
			{
				return;
			}
			if (action == null)
			{
				throw new ArgumentNullException("action");
			}
			int gbErsfmQpTDLgUhXDBIsnWsSeWvR = this.GbErsfmQpTDLgUhXDBIsnWsSeWvR;
			int num = 0;
			while (num < this._count && gbErsfmQpTDLgUhXDBIsnWsSeWvR == this.GbErsfmQpTDLgUhXDBIsnWsSeWvR)
			{
				action.Invoke(this._items[num]);
				num++;
			}
			if (gbErsfmQpTDLgUhXDBIsnWsSeWvR != this.GbErsfmQpTDLgUhXDBIsnWsSeWvR)
			{
				throw new Exception("List was changed.");
			}
		}

		// Token: 0x0600314D RID: 12621 RVA: 0x00033F32 File Offset: 0x00032132
		public int LastIndexOf(T item)
		{
			if (this._count == 0)
			{
				return -1;
			}
			return this.LastIndexOf(item, this._count - 1, this._count);
		}

		// Token: 0x0600314E RID: 12622 RVA: 0x00033F53 File Offset: 0x00032153
		public int LastIndexOf(T item, int index)
		{
			if (index < 0 || index >= this._count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return this.LastIndexOf(item, index, index + 1);
		}

		// Token: 0x0600314F RID: 12623 RVA: 0x000B945C File Offset: 0x000B765C
		public int LastIndexOf(T item, int index, int count)
		{
			if (this._count != 0 && index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (this._count != 0 && count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this._count == 0)
			{
				return -1;
			}
			if (index >= this._count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count > index + 1)
			{
				throw new ArgumentOutOfRangeException();
			}
			return Array.LastIndexOf<T>(this._items, item, index, count);
		}

		// Token: 0x06003150 RID: 12624 RVA: 0x000B94D0 File Offset: 0x000B76D0
		public int RemoveAll(Predicate<T> match)
		{
			if (this._count == 0)
			{
				return 0;
			}
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			int num = 0;
			while (num < this._count && !match.Invoke(this._items[num]))
			{
				num++;
			}
			if (num >= this._count)
			{
				return 0;
			}
			int i = num + 1;
			while (i < this._count)
			{
				while (i < this._count && match.Invoke(this._items[i]))
				{
					i++;
				}
				if (i < this._count)
				{
					this._items[num++] = this._items[i++];
				}
			}
			Array.Clear(this._items, num, this._count - num);
			int num2 = this._count - num;
			this._count = num;
			this.GbErsfmQpTDLgUhXDBIsnWsSeWvR++;
			return num2;
		}

		// Token: 0x06003151 RID: 12625 RVA: 0x000B95B0 File Offset: 0x000B77B0
		public bool TrueForAll(Predicate<T> match)
		{
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
			for (int i = 0; i < this._count; i++)
			{
				if (!match.Invoke(this._items[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06003152 RID: 12626 RVA: 0x000B95F4 File Offset: 0x000B77F4
		public T[] ToArray()
		{
			T[] array = new T[this._count];
			Array.Copy(this._items, 0, array, 0, this._count);
			return array;
		}

		// Token: 0x06003153 RID: 12627 RVA: 0x00033F78 File Offset: 0x00032178
		public void CopyTo(int index, T[] array, int arrayIndex, int count)
		{
			if (this._count - index < count)
			{
				throw new ArgumentOutOfRangeException();
			}
			Array.Copy(this._items, index, array, arrayIndex, count);
		}

		// Token: 0x06003154 RID: 12628 RVA: 0x00033F9C File Offset: 0x0003219C
		public void CopyTo(T[] array, int arrayIndex)
		{
			Array.Copy(this._items, 0, array, arrayIndex, this._count);
		}

		// Token: 0x06003155 RID: 12629 RVA: 0x00033FB2 File Offset: 0x000321B2
		public void Clear()
		{
			Array.Clear(this._items, 0, this._count);
			this._count = 0;
			this.GbErsfmQpTDLgUhXDBIsnWsSeWvR++;
		}

		// Token: 0x06003156 RID: 12630 RVA: 0x00033FDB File Offset: 0x000321DB
		public void TrimExcess()
		{
			if (!this.OFFOSSKhraIemtUahNhuJIjGZmNf)
			{
				return;
			}
			if (this._count == this.bNvVsHFioErMByZsarmsYkrJbJBJA)
			{
				return;
			}
			this.mpemDVMEtgoVZltVNbFRkpZtiaWN(this._count, false);
			this.GbErsfmQpTDLgUhXDBIsnWsSeWvR++;
		}

		// Token: 0x06003157 RID: 12631 RVA: 0x000B9624 File Offset: 0x000B7824
		private int qQgBEGasPDvgSFiEoCpwdbquFiHM(int A_1, bool A_2 = false)
		{
			if (!this.OFFOSSKhraIemtUahNhuJIjGZmNf)
			{
				return 0;
			}
			if (this.bNvVsHFioErMByZsarmsYkrJbJBJA >= this.qcPUNqqBcHinNqIWTgyhtrTYXLrX)
			{
				return 0;
			}
			if (this.kxacHlkpApikznwFrIOcKpIbWzmz)
			{
				A_1 = this.elmgKdigrtTSnRHDTQZJdzgGDXRA(this.bNvVsHFioErMByZsarmsYkrJbJBJA, A_1);
			}
			A_1 = Math.Min(A_1, this.qcPUNqqBcHinNqIWTgyhtrTYXLrX - this.bNvVsHFioErMByZsarmsYkrJbJBJA);
			if (A_1 <= 0)
			{
				return 0;
			}
			if (!this.mpemDVMEtgoVZltVNbFRkpZtiaWN(this.bNvVsHFioErMByZsarmsYkrJbJBJA + A_1, false))
			{
				return 0;
			}
			return A_1;
		}

		// Token: 0x06003158 RID: 12632 RVA: 0x000B9694 File Offset: 0x000B7894
		private int elmgKdigrtTSnRHDTQZJdzgGDXRA(int A_1, int A_2)
		{
			int num = A_1 + A_2;
			if (num < 4)
			{
				num = 4;
			}
			uint num2 = MathTools.RoundUpToPowerOf2((uint)num);
			if (num2 > 2147483647U)
			{
				num2 = 2147483647U;
			}
			return (int)(num2 - (uint)A_1);
		}

		// Token: 0x06003159 RID: 12633 RVA: 0x000B96C4 File Offset: 0x000B78C4
		private bool mpemDVMEtgoVZltVNbFRkpZtiaWN(int A_1, bool A_2 = false)
		{
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_1 > this.qcPUNqqBcHinNqIWTgyhtrTYXLrX)
			{
				return false;
			}
			if (A_1 == this.bNvVsHFioErMByZsarmsYkrJbJBJA)
			{
				return true;
			}
			if (A_2)
			{
				return true;
			}
			int num = this.bNvVsHFioErMByZsarmsYkrJbJBJA;
			T[] array = new T[A_1];
			if (A_1 != 0)
			{
				Array.Copy(this._items, array, Math.Min(A_1, this.bNvVsHFioErMByZsarmsYkrJbJBJA));
			}
			this.bNvVsHFioErMByZsarmsYkrJbJBJA = A_1;
			if (this._count > A_1)
			{
				this._count = A_1;
			}
			this._items = array;
			return true;
		}

		// Token: 0x0600315A RID: 12634 RVA: 0x00034011 File Offset: 0x00032211
		void IList<T>.Insert(int A_1, T A_2)
		{
			this.Insert(A_1, A_2);
		}

		// Token: 0x0600315B RID: 12635 RVA: 0x0003401C File Offset: 0x0003221C
		void ICollection<T>.Add(T A_1)
		{
			if (this.Add(A_1) < 0)
			{
				throw new Exception("List has no more space. Cannot add item.");
			}
		}

		// Token: 0x0600315C RID: 12636 RVA: 0x00034033 File Offset: 0x00032233
		void ICollection<T>.CopyTo(T[] A_1, int A_2)
		{
			if (A_1 != null && A_1.Rank != 1)
			{
				throw new ArgumentException("Multi-dimensional arrays are not supported.");
			}
			Array.Copy(this._items, 0, A_1, A_2, this._count);
		}

		// Token: 0x0600315D RID: 12637 RVA: 0x000B973C File Offset: 0x000B793C
		void ICollection.CopyTo(Array array, int index)
		{
			if (array != null && array.Rank != 1)
			{
				throw new ArgumentException("Multi-dimensional arrays are not supported.");
			}
			try
			{
				Array.Copy(this._items, 0, array, index, this._count);
			}
			catch (ArrayTypeMismatchException)
			{
				throw new ArgumentException("Invalid array type.");
			}
		}

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x0600315E RID: 12638 RVA: 0x00012B63 File Offset: 0x00010D63
		bool ICollection<T>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x0600315F RID: 12639 RVA: 0x00012B63 File Offset: 0x00010D63
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06003160 RID: 12640 RVA: 0x00034060 File Offset: 0x00032260
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return new AList<T>.YdDGMTqfPhrmJFOjQpxHWsOVnqld(this);
		}

		// Token: 0x06003161 RID: 12641 RVA: 0x00034060 File Offset: 0x00032260
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new AList<T>.YdDGMTqfPhrmJFOjQpxHWsOVnqld(this);
		}

		// Token: 0x06003162 RID: 12642 RVA: 0x0003406D File Offset: 0x0003226D
		int IList.Add(object value)
		{
			if (!AList<T>.YlNxCOhXrKuOcynCgIZqrZejmBrp(value))
			{
				throw new ArgumentException("value is an incompatible type.");
			}
			return this.Add((T)((object)value));
		}

		// Token: 0x06003163 RID: 12643 RVA: 0x0003408E File Offset: 0x0003228E
		bool IList.Contains(object value)
		{
			if (!AList<T>.YlNxCOhXrKuOcynCgIZqrZejmBrp(value))
			{
				throw new ArgumentException("value is an incompatible type.");
			}
			return this.Contains((T)((object)value));
		}

		// Token: 0x06003164 RID: 12644 RVA: 0x000340AF File Offset: 0x000322AF
		int IList.IndexOf(object value)
		{
			if (!AList<T>.YlNxCOhXrKuOcynCgIZqrZejmBrp(value))
			{
				throw new ArgumentException("value is an incompatible type.");
			}
			return this.IndexOf((T)((object)value));
		}

		// Token: 0x06003165 RID: 12645 RVA: 0x000340D0 File Offset: 0x000322D0
		void IList.Insert(int index, object value)
		{
			if (!AList<T>.YlNxCOhXrKuOcynCgIZqrZejmBrp(value))
			{
				throw new ArgumentException("value is an incompatible type.");
			}
			this.Insert(index, (T)((object)value));
		}

		// Token: 0x06003166 RID: 12646 RVA: 0x000340F3 File Offset: 0x000322F3
		void IList.Remove(object value)
		{
			if (!AList<T>.YlNxCOhXrKuOcynCgIZqrZejmBrp(value))
			{
				throw new ArgumentException("value is an incompatible type.");
			}
			this.Remove((T)((object)value));
		}

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06003167 RID: 12647 RVA: 0x00034115 File Offset: 0x00032315
		// (set) Token: 0x06003168 RID: 12648 RVA: 0x00034123 File Offset: 0x00032323
		object IList.Item
		{
			get
			{
				return this[index];
			}
			set
			{
				if (!AList<T>.YlNxCOhXrKuOcynCgIZqrZejmBrp(value))
				{
					throw new ArgumentException("value is an incompatible type.");
				}
				this[index] = (T)((object)value);
			}
		}

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x06003169 RID: 12649 RVA: 0x00033DA5 File Offset: 0x00031FA5
		int ICollection.Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x0600316A RID: 12650 RVA: 0x00012B63 File Offset: 0x00010D63
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x0600316B RID: 12651 RVA: 0x00034145 File Offset: 0x00032345
		object ICollection.SyncRoot
		{
			get
			{
				if (this.RaxCpRjuDMkzrWSCCEVMcFVFWbuUB == null)
				{
					Interlocked.CompareExchange<object>(ref this.RaxCpRjuDMkzrWSCCEVMcFVFWbuUB, new object(), null);
				}
				return this.RaxCpRjuDMkzrWSCCEVMcFVFWbuUB;
			}
		}

		// Token: 0x0600316C RID: 12652 RVA: 0x00034167 File Offset: 0x00032367
		public static AList<T> CreateFixedLengthList(int capacity)
		{
			return new AList<T>(capacity, capacity, 0);
		}

		// Token: 0x0600316D RID: 12653 RVA: 0x000B9794 File Offset: 0x000B7994
		private static bool YlNxCOhXrKuOcynCgIZqrZejmBrp(object A_0)
		{
			return A_0 is T || (A_0 == null && default(T) == null);
		}

		// Token: 0x04001C73 RID: 7283
		private const int qRrWRkXJPVYpystKUQhLlAbBDfpFA = 4;

		// Token: 0x04001C74 RID: 7284
		private static readonly T[] sddEBGgxHYMwAjQHYpqXsIIwqCkA = new T[0];

		// Token: 0x04001C75 RID: 7285
		private IEqualityComparer<T> bIdfprGxOOgmqDvOUVaATNeJJKcRA;

		// Token: 0x04001C76 RID: 7286
		public T[] _items;

		// Token: 0x04001C77 RID: 7287
		private int bNvVsHFioErMByZsarmsYkrJbJBJA;

		// Token: 0x04001C78 RID: 7288
		public int _count;

		// Token: 0x04001C79 RID: 7289
		private int jNFGGtIGyeahaBZFNSrSdhDzniIN;

		// Token: 0x04001C7A RID: 7290
		private bool kxacHlkpApikznwFrIOcKpIbWzmz;

		// Token: 0x04001C7B RID: 7291
		private readonly int qcPUNqqBcHinNqIWTgyhtrTYXLrX;

		// Token: 0x04001C7C RID: 7292
		private readonly bool OFFOSSKhraIemtUahNhuJIjGZmNf;

		// Token: 0x04001C7D RID: 7293
		private int GbErsfmQpTDLgUhXDBIsnWsSeWvR;

		// Token: 0x04001C7E RID: 7294
		[NonSerialized]
		private object RaxCpRjuDMkzrWSCCEVMcFVFWbuUB;

		// Token: 0x020004B8 RID: 1208
		[Serializable]
		public struct YdDGMTqfPhrmJFOjQpxHWsOVnqld : IDisposable, IEnumerator, IEnumerator<\u0001>
		{
			// Token: 0x0600316F RID: 12655 RVA: 0x0003417E File Offset: 0x0003237E
			internal YdDGMTqfPhrmJFOjQpxHWsOVnqld(AList<\u0001> A_1)
			{
				this.list = A_1;
				this.index = 0;
				this.version = A_1.GbErsfmQpTDLgUhXDBIsnWsSeWvR;
				this.current = default(\u0001);
			}

			// Token: 0x06003170 RID: 12656 RVA: 0x00011D31 File Offset: 0x0000FF31
			public void Dispose()
			{
			}

			// Token: 0x06003171 RID: 12657 RVA: 0x000B97C4 File Offset: 0x000B79C4
			public bool MoveNext()
			{
				AList<\u0001> alist = this.list;
				if (this.version == alist.GbErsfmQpTDLgUhXDBIsnWsSeWvR && this.index < alist._count)
				{
					this.current = alist._items[this.index];
					this.index++;
					return true;
				}
				return this.OIOPhgiaMDGjHODmusByFTUHRlZe();
			}

			// Token: 0x06003172 RID: 12658 RVA: 0x000341A6 File Offset: 0x000323A6
			private bool OIOPhgiaMDGjHODmusByFTUHRlZe()
			{
				if (this.version != this.list.GbErsfmQpTDLgUhXDBIsnWsSeWvR)
				{
					throw new InvalidOperationException("List was changed.");
				}
				this.index = this.list._count + 1;
				this.current = default(\u0001);
				return false;
			}

			// Token: 0x17000AD0 RID: 2768
			// (get) Token: 0x06003173 RID: 12659 RVA: 0x000341E6 File Offset: 0x000323E6
			public \u0001 Current
			{
				get
				{
					return this.current;
				}
			}

			// Token: 0x17000AD1 RID: 2769
			// (get) Token: 0x06003174 RID: 12660 RVA: 0x000341EE File Offset: 0x000323EE
			object IEnumerator.Current
			{
				get
				{
					if (this.index == 0 || this.index == this.list._count + 1)
					{
						throw new InvalidOperationException();
					}
					return this.Current;
				}
			}

			// Token: 0x06003175 RID: 12661 RVA: 0x0003421E File Offset: 0x0003241E
			void IEnumerator.Reset()
			{
				if (this.version != this.list.GbErsfmQpTDLgUhXDBIsnWsSeWvR)
				{
					throw new InvalidOperationException("List was changed.");
				}
				this.index = 0;
				this.current = default(\u0001);
			}

			// Token: 0x04001C7F RID: 7295
			private AList<\u0001> list;

			// Token: 0x04001C80 RID: 7296
			private int index;

			// Token: 0x04001C81 RID: 7297
			private int version;

			// Token: 0x04001C82 RID: 7298
			private \u0001 current;
		}
	}
}
