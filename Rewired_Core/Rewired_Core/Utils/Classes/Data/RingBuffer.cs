using System;
using System.Collections;
using System.Collections.Generic;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004B3 RID: 1203
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[Serializable]
	internal sealed class RingBuffer<T> : IEnumerable, IEnumerable<T>, ICollection<T>
	{
		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x060030D8 RID: 12504 RVA: 0x00033A1C File Offset: 0x00031C1C
		public int Count
		{
			get
			{
				return this.EazITJXTQYtFqLQmlTHFsnkbNlsl;
			}
		}

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x060030D9 RID: 12505 RVA: 0x00033A24 File Offset: 0x00031C24
		public int Capacity
		{
			get
			{
				return this.bNvVsHFioErMByZsarmsYkrJbJBJA;
			}
		}

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x060030DA RID: 12506 RVA: 0x00033A2C File Offset: 0x00031C2C
		public int OverrunCount
		{
			get
			{
				return this.mHlFpKPdCchAjUUKUghKPyXEqzCs;
			}
		}

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x060030DB RID: 12507 RVA: 0x00033A34 File Offset: 0x00031C34
		// (set) Token: 0x060030DC RID: 12508 RVA: 0x00033A3C File Offset: 0x00031C3C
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

		// Token: 0x17000AB9 RID: 2745
		public T this[int index]
		{
			get
			{
				int num = this.GIZHMoogLEaxWLYcEpywhUyRtLbX(index);
				if (!this.gDUOhbFQGoQEMLwBYjjLhgeLdoYr(num))
				{
					throw new IndexOutOfRangeException();
				}
				return this.mtEACfwDZjfpNNRksLMRVbcKBNYp[num];
			}
			set
			{
				int num = this.GIZHMoogLEaxWLYcEpywhUyRtLbX(index);
				if (!this.gDUOhbFQGoQEMLwBYjjLhgeLdoYr(num))
				{
					throw new IndexOutOfRangeException();
				}
				this.mtEACfwDZjfpNNRksLMRVbcKBNYp[num] = value;
			}
		}

		// Token: 0x060030DF RID: 12511 RVA: 0x00033A4F File Offset: 0x00031C4F
		public RingBuffer(int A_1)
		{
			if (A_1 <= 0)
			{
				throw new ArgumentOutOfRangeException("capacity must be > 0.");
			}
			this.mtEACfwDZjfpNNRksLMRVbcKBNYp = new T[A_1];
			this.bNvVsHFioErMByZsarmsYkrJbJBJA = A_1;
			this.Clear();
		}

		// Token: 0x060030E0 RID: 12512 RVA: 0x000B7F70 File Offset: 0x000B6170
		public void Enqueue(T item)
		{
			this.pgRZEkLnchbNQnEqhuRjxqaKmmGH = ((this.pgRZEkLnchbNQnEqhuRjxqaKmmGH < this.bNvVsHFioErMByZsarmsYkrJbJBJA - 1) ? (this.pgRZEkLnchbNQnEqhuRjxqaKmmGH + 1) : 0);
			if (this.EazITJXTQYtFqLQmlTHFsnkbNlsl == 0)
			{
				this.BCAlkPTUBjjLhboHERHRAaPPonKR = 0;
			}
			else if (this.pgRZEkLnchbNQnEqhuRjxqaKmmGH == this.BCAlkPTUBjjLhboHERHRAaPPonKR)
			{
				this.BCAlkPTUBjjLhboHERHRAaPPonKR = ((this.BCAlkPTUBjjLhboHERHRAaPPonKR < this.bNvVsHFioErMByZsarmsYkrJbJBJA - 1) ? (this.BCAlkPTUBjjLhboHERHRAaPPonKR + 1) : 0);
				this.mHlFpKPdCchAjUUKUghKPyXEqzCs++;
			}
			this.mtEACfwDZjfpNNRksLMRVbcKBNYp[this.pgRZEkLnchbNQnEqhuRjxqaKmmGH] = item;
			if (this.EazITJXTQYtFqLQmlTHFsnkbNlsl < this.bNvVsHFioErMByZsarmsYkrJbJBJA)
			{
				this.EazITJXTQYtFqLQmlTHFsnkbNlsl++;
			}
		}

		// Token: 0x060030E1 RID: 12513 RVA: 0x00033A8A File Offset: 0x00031C8A
		public bool EnqueueIfUnique(T item)
		{
			if (this.Contains(item))
			{
				return false;
			}
			this.Enqueue(item);
			return true;
		}

		// Token: 0x060030E2 RID: 12514 RVA: 0x000B801C File Offset: 0x000B621C
		public T Dequeue()
		{
			if (this.EazITJXTQYtFqLQmlTHFsnkbNlsl == 0)
			{
				throw new Exception("There are no items in the buffer.");
			}
			T t = this.mtEACfwDZjfpNNRksLMRVbcKBNYp[this.BCAlkPTUBjjLhboHERHRAaPPonKR];
			if (this.BCAlkPTUBjjLhboHERHRAaPPonKR == this.pgRZEkLnchbNQnEqhuRjxqaKmmGH)
			{
				this.Clear();
				return t;
			}
			this.mtEACfwDZjfpNNRksLMRVbcKBNYp[this.BCAlkPTUBjjLhboHERHRAaPPonKR] = default(T);
			this.BCAlkPTUBjjLhboHERHRAaPPonKR = ((this.BCAlkPTUBjjLhboHERHRAaPPonKR < this.bNvVsHFioErMByZsarmsYkrJbJBJA - 1) ? (this.BCAlkPTUBjjLhboHERHRAaPPonKR + 1) : 0);
			this.mHlFpKPdCchAjUUKUghKPyXEqzCs = 0;
			this.EazITJXTQYtFqLQmlTHFsnkbNlsl--;
			this.GbErsfmQpTDLgUhXDBIsnWsSeWvR++;
			return t;
		}

		// Token: 0x060030E3 RID: 12515 RVA: 0x00033A9F File Offset: 0x00031C9F
		public T Peek()
		{
			if (this.pgRZEkLnchbNQnEqhuRjxqaKmmGH < 0)
			{
				throw new Exception("There are no items in the buffer.");
			}
			return this.mtEACfwDZjfpNNRksLMRVbcKBNYp[this.BCAlkPTUBjjLhboHERHRAaPPonKR];
		}

		// Token: 0x060030E4 RID: 12516 RVA: 0x00033AC6 File Offset: 0x00031CC6
		public bool Contains(T item)
		{
			return this.KBinSzbRMEjYbwsMPHIXQUmOLrBT(item, this.bIdfprGxOOgmqDvOUVaATNeJJKcRA) >= 0;
		}

		// Token: 0x060030E5 RID: 12517 RVA: 0x00033ADB File Offset: 0x00031CDB
		public bool Contains(T item, IEqualityComparer<T> comparer)
		{
			return this.KBinSzbRMEjYbwsMPHIXQUmOLrBT(item, comparer) >= 0;
		}

		// Token: 0x060030E6 RID: 12518 RVA: 0x00033AEB File Offset: 0x00031CEB
		public int IndexOf(T item)
		{
			return this.IndexOf(item, this.bIdfprGxOOgmqDvOUVaATNeJJKcRA);
		}

		// Token: 0x060030E7 RID: 12519 RVA: 0x00033AFA File Offset: 0x00031CFA
		public int IndexOf(T item, IEqualityComparer<T> comparer)
		{
			return this.BlfzhcYlDiCsDBncULqYaElNJEZZ(this.KBinSzbRMEjYbwsMPHIXQUmOLrBT(item, comparer));
		}

		// Token: 0x060030E8 RID: 12520 RVA: 0x00033B0A File Offset: 0x00031D0A
		public bool Remove(T item)
		{
			return this.Remove(item, this.bIdfprGxOOgmqDvOUVaATNeJJKcRA);
		}

		// Token: 0x060030E9 RID: 12521 RVA: 0x000B80C0 File Offset: 0x000B62C0
		public bool Remove(T item, IEqualityComparer<T> comparer)
		{
			if (comparer == null)
			{
				throw new ArgumentNullException("comparer");
			}
			if (this.Count == 0)
			{
				return false;
			}
			int num = this.KBinSzbRMEjYbwsMPHIXQUmOLrBT(item, comparer);
			if (num < 0)
			{
				return false;
			}
			this.qOGgISQXWnQDeRDHMnXxFCmPfMOO(num);
			return true;
		}

		// Token: 0x060030EA RID: 12522 RVA: 0x00033B19 File Offset: 0x00031D19
		public void RemoveAt(int index)
		{
			this.qOGgISQXWnQDeRDHMnXxFCmPfMOO(this.GIZHMoogLEaxWLYcEpywhUyRtLbX(index));
		}

		// Token: 0x060030EB RID: 12523 RVA: 0x00033B28 File Offset: 0x00031D28
		public int RemoveAll(T item)
		{
			return this.RemoveAll(item, this.bIdfprGxOOgmqDvOUVaATNeJJKcRA);
		}

		// Token: 0x060030EC RID: 12524 RVA: 0x000B80FC File Offset: 0x000B62FC
		public int RemoveAll(T item, IEqualityComparer<T> comparer)
		{
			if (comparer == null)
			{
				throw new ArgumentNullException("comparer");
			}
			int num = 0;
			for (int i = this.Count - 1; i >= 0; i--)
			{
				if (comparer.Equals(this[i], item))
				{
					this.RemoveAt(i);
					num++;
				}
			}
			return num;
		}

		// Token: 0x060030ED RID: 12525 RVA: 0x000B8148 File Offset: 0x000B6348
		public void Clear()
		{
			if (this.EazITJXTQYtFqLQmlTHFsnkbNlsl > 0)
			{
				if (this.pgRZEkLnchbNQnEqhuRjxqaKmmGH >= this.BCAlkPTUBjjLhboHERHRAaPPonKR)
				{
					Array.Clear(this.mtEACfwDZjfpNNRksLMRVbcKBNYp, this.BCAlkPTUBjjLhboHERHRAaPPonKR, this.pgRZEkLnchbNQnEqhuRjxqaKmmGH - this.BCAlkPTUBjjLhboHERHRAaPPonKR + 1);
				}
				else
				{
					Array.Clear(this.mtEACfwDZjfpNNRksLMRVbcKBNYp, 0, this.pgRZEkLnchbNQnEqhuRjxqaKmmGH + 1);
					Array.Clear(this.mtEACfwDZjfpNNRksLMRVbcKBNYp, this.BCAlkPTUBjjLhboHERHRAaPPonKR, this.bNvVsHFioErMByZsarmsYkrJbJBJA - this.BCAlkPTUBjjLhboHERHRAaPPonKR);
				}
				this.EazITJXTQYtFqLQmlTHFsnkbNlsl = 0;
			}
			this.pgRZEkLnchbNQnEqhuRjxqaKmmGH = -1;
			this.BCAlkPTUBjjLhboHERHRAaPPonKR = -1;
			this.mHlFpKPdCchAjUUKUghKPyXEqzCs = 0;
			this.GbErsfmQpTDLgUhXDBIsnWsSeWvR++;
		}

		// Token: 0x060030EE RID: 12526 RVA: 0x00033B37 File Offset: 0x00031D37
		private int KBinSzbRMEjYbwsMPHIXQUmOLrBT(T A_1)
		{
			return this.KBinSzbRMEjYbwsMPHIXQUmOLrBT(A_1, this.bIdfprGxOOgmqDvOUVaATNeJJKcRA);
		}

		// Token: 0x060030EF RID: 12527 RVA: 0x000B81EC File Offset: 0x000B63EC
		private int KBinSzbRMEjYbwsMPHIXQUmOLrBT(T A_1, IEqualityComparer<T> A_2)
		{
			if (A_2 == null)
			{
				throw new ArgumentNullException("comparer");
			}
			if (this.EazITJXTQYtFqLQmlTHFsnkbNlsl == 0)
			{
				return -1;
			}
			if (this.pgRZEkLnchbNQnEqhuRjxqaKmmGH >= this.BCAlkPTUBjjLhboHERHRAaPPonKR)
			{
				for (int i = this.BCAlkPTUBjjLhboHERHRAaPPonKR; i <= this.pgRZEkLnchbNQnEqhuRjxqaKmmGH; i++)
				{
					if (A_2.Equals(this.mtEACfwDZjfpNNRksLMRVbcKBNYp[i], A_1))
					{
						return i;
					}
				}
			}
			else
			{
				for (int j = 0; j <= this.pgRZEkLnchbNQnEqhuRjxqaKmmGH; j++)
				{
					if (A_2.Equals(this.mtEACfwDZjfpNNRksLMRVbcKBNYp[j], A_1))
					{
						return j;
					}
				}
				for (int k = this.BCAlkPTUBjjLhboHERHRAaPPonKR; k < this.bNvVsHFioErMByZsarmsYkrJbJBJA; k++)
				{
					if (A_2.Equals(this.mtEACfwDZjfpNNRksLMRVbcKBNYp[k], A_1))
					{
						return k;
					}
				}
			}
			return -1;
		}

		// Token: 0x060030F0 RID: 12528 RVA: 0x000B82A4 File Offset: 0x000B64A4
		private void qOGgISQXWnQDeRDHMnXxFCmPfMOO(int A_1)
		{
			if (!this.gDUOhbFQGoQEMLwBYjjLhgeLdoYr(A_1))
			{
				throw new IndexOutOfRangeException();
			}
			if (A_1 == this.BCAlkPTUBjjLhboHERHRAaPPonKR)
			{
				this.Dequeue();
				return;
			}
			if (A_1 != this.pgRZEkLnchbNQnEqhuRjxqaKmmGH)
			{
				if (this.pgRZEkLnchbNQnEqhuRjxqaKmmGH > this.BCAlkPTUBjjLhboHERHRAaPPonKR)
				{
					Array.Copy(this.mtEACfwDZjfpNNRksLMRVbcKBNYp, A_1 + 1, this.mtEACfwDZjfpNNRksLMRVbcKBNYp, A_1, this.pgRZEkLnchbNQnEqhuRjxqaKmmGH - A_1);
				}
				else if (A_1 < this.pgRZEkLnchbNQnEqhuRjxqaKmmGH)
				{
					Array.Copy(this.mtEACfwDZjfpNNRksLMRVbcKBNYp, A_1 + 1, this.mtEACfwDZjfpNNRksLMRVbcKBNYp, A_1, this.pgRZEkLnchbNQnEqhuRjxqaKmmGH - A_1);
				}
				else
				{
					Array.Copy(this.mtEACfwDZjfpNNRksLMRVbcKBNYp, A_1 + 1, this.mtEACfwDZjfpNNRksLMRVbcKBNYp, A_1, this.bNvVsHFioErMByZsarmsYkrJbJBJA - A_1 - 1);
					this.mtEACfwDZjfpNNRksLMRVbcKBNYp[this.bNvVsHFioErMByZsarmsYkrJbJBJA - 1] = this.mtEACfwDZjfpNNRksLMRVbcKBNYp[0];
					if (this.pgRZEkLnchbNQnEqhuRjxqaKmmGH > 0)
					{
						Array.Copy(this.mtEACfwDZjfpNNRksLMRVbcKBNYp, 1, this.mtEACfwDZjfpNNRksLMRVbcKBNYp, 0, this.pgRZEkLnchbNQnEqhuRjxqaKmmGH);
					}
				}
			}
			this.mtEACfwDZjfpNNRksLMRVbcKBNYp[this.pgRZEkLnchbNQnEqhuRjxqaKmmGH] = default(T);
			this.pgRZEkLnchbNQnEqhuRjxqaKmmGH = ((this.pgRZEkLnchbNQnEqhuRjxqaKmmGH > 0) ? (this.pgRZEkLnchbNQnEqhuRjxqaKmmGH - 1) : (this.bNvVsHFioErMByZsarmsYkrJbJBJA - 1));
			this.GbErsfmQpTDLgUhXDBIsnWsSeWvR++;
			this.EazITJXTQYtFqLQmlTHFsnkbNlsl--;
		}

		// Token: 0x060030F1 RID: 12529 RVA: 0x000B83EC File Offset: 0x000B65EC
		private bool gDUOhbFQGoQEMLwBYjjLhgeLdoYr(int A_1)
		{
			if (this.EazITJXTQYtFqLQmlTHFsnkbNlsl == 0)
			{
				return false;
			}
			if (this.pgRZEkLnchbNQnEqhuRjxqaKmmGH >= this.BCAlkPTUBjjLhboHERHRAaPPonKR)
			{
				return A_1 >= this.BCAlkPTUBjjLhboHERHRAaPPonKR && A_1 <= this.pgRZEkLnchbNQnEqhuRjxqaKmmGH;
			}
			return A_1 >= this.BCAlkPTUBjjLhboHERHRAaPPonKR || A_1 <= this.pgRZEkLnchbNQnEqhuRjxqaKmmGH;
		}

		// Token: 0x060030F2 RID: 12530 RVA: 0x00033B46 File Offset: 0x00031D46
		private int BlfzhcYlDiCsDBncULqYaElNJEZZ(int A_1)
		{
			if (A_1 >= this.bNvVsHFioErMByZsarmsYkrJbJBJA)
			{
				return -1;
			}
			if (!this.gDUOhbFQGoQEMLwBYjjLhgeLdoYr(A_1))
			{
				return -1;
			}
			if (A_1 >= this.BCAlkPTUBjjLhboHERHRAaPPonKR)
			{
				return A_1 - this.BCAlkPTUBjjLhboHERHRAaPPonKR;
			}
			return A_1 + this.bNvVsHFioErMByZsarmsYkrJbJBJA - this.BCAlkPTUBjjLhboHERHRAaPPonKR;
		}

		// Token: 0x060030F3 RID: 12531 RVA: 0x00033B7F File Offset: 0x00031D7F
		private int GIZHMoogLEaxWLYcEpywhUyRtLbX(int A_1)
		{
			if (A_1 >= this.EazITJXTQYtFqLQmlTHFsnkbNlsl)
			{
				return -1;
			}
			A_1 = this.BCAlkPTUBjjLhboHERHRAaPPonKR + A_1;
			if (A_1 >= this.bNvVsHFioErMByZsarmsYkrJbJBJA)
			{
				A_1 -= this.bNvVsHFioErMByZsarmsYkrJbJBJA;
			}
			return A_1;
		}

		// Token: 0x060030F4 RID: 12532 RVA: 0x00033BAA File Offset: 0x00031DAA
		void ICollection<T>.Add(T A_1)
		{
			this.Enqueue(A_1);
		}

		// Token: 0x060030F5 RID: 12533 RVA: 0x00033BB3 File Offset: 0x00031DB3
		void ICollection<T>.Clear()
		{
			this.Clear();
		}

		// Token: 0x060030F6 RID: 12534 RVA: 0x00033BBB File Offset: 0x00031DBB
		bool ICollection<T>.Contains(T A_1)
		{
			return this.Contains(A_1);
		}

		// Token: 0x060030F7 RID: 12535 RVA: 0x000B8440 File Offset: 0x000B6640
		void ICollection<T>.CopyTo(T[] A_1, int A_2)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("array");
			}
			if (A_2 < 0 || A_2 + this.Count > A_1.Length)
			{
				throw new ArgumentException("array is too small to hold the collection.");
			}
			int count = this.Count;
			for (int i = 0; i < count; i++)
			{
				A_1[A_2 + i] = this[i];
			}
		}

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x060030F8 RID: 12536 RVA: 0x00033BC4 File Offset: 0x00031DC4
		int ICollection<T>.Count
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x060030F9 RID: 12537 RVA: 0x00012B63 File Offset: 0x00010D63
		bool ICollection<T>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060030FA RID: 12538 RVA: 0x00033BCC File Offset: 0x00031DCC
		bool ICollection<T>.Remove(T A_1)
		{
			return this.Remove(A_1);
		}

		// Token: 0x060030FB RID: 12539 RVA: 0x00033BD5 File Offset: 0x00031DD5
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return new RingBuffer<T>.XiGmOlQMgZEfdTmiViupDHVEgHJf(this);
		}

		// Token: 0x060030FC RID: 12540 RVA: 0x00033BD5 File Offset: 0x00031DD5
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new RingBuffer<T>.XiGmOlQMgZEfdTmiViupDHVEgHJf(this);
		}

		// Token: 0x04001C60 RID: 7264
		private readonly T[] mtEACfwDZjfpNNRksLMRVbcKBNYp;

		// Token: 0x04001C61 RID: 7265
		private readonly int bNvVsHFioErMByZsarmsYkrJbJBJA;

		// Token: 0x04001C62 RID: 7266
		private int pgRZEkLnchbNQnEqhuRjxqaKmmGH;

		// Token: 0x04001C63 RID: 7267
		private int BCAlkPTUBjjLhboHERHRAaPPonKR;

		// Token: 0x04001C64 RID: 7268
		private int EazITJXTQYtFqLQmlTHFsnkbNlsl;

		// Token: 0x04001C65 RID: 7269
		private int mHlFpKPdCchAjUUKUghKPyXEqzCs;

		// Token: 0x04001C66 RID: 7270
		private int GbErsfmQpTDLgUhXDBIsnWsSeWvR;

		// Token: 0x04001C67 RID: 7271
		private IEqualityComparer<T> bIdfprGxOOgmqDvOUVaATNeJJKcRA = EqualityComparerNoAlloc<T>.Default;

		// Token: 0x020004B4 RID: 1204
		[Serializable]
		public struct XiGmOlQMgZEfdTmiViupDHVEgHJf : IDisposable, IEnumerator, IEnumerator<\u0001>
		{
			// Token: 0x060030FD RID: 12541 RVA: 0x00033BE2 File Offset: 0x00031DE2
			internal XiGmOlQMgZEfdTmiViupDHVEgHJf(RingBuffer<\u0001> A_1)
			{
				this.buffer = A_1;
				this.index = 0;
				this.version = A_1.GbErsfmQpTDLgUhXDBIsnWsSeWvR;
				this.current = default(\u0001);
			}

			// Token: 0x060030FE RID: 12542 RVA: 0x00011D31 File Offset: 0x0000FF31
			public void Dispose()
			{
			}

			// Token: 0x060030FF RID: 12543 RVA: 0x000B849C File Offset: 0x000B669C
			public bool MoveNext()
			{
				if (this.version == this.buffer.GbErsfmQpTDLgUhXDBIsnWsSeWvR && this.index < this.buffer.EazITJXTQYtFqLQmlTHFsnkbNlsl)
				{
					this.current = this.buffer[this.index];
					this.index++;
					return true;
				}
				return this.OIOPhgiaMDGjHODmusByFTUHRlZe();
			}

			// Token: 0x06003100 RID: 12544 RVA: 0x00033C0A File Offset: 0x00031E0A
			private bool OIOPhgiaMDGjHODmusByFTUHRlZe()
			{
				if (this.version != this.buffer.GbErsfmQpTDLgUhXDBIsnWsSeWvR)
				{
					throw new InvalidOperationException("RingBuffer was changed.");
				}
				this.index = this.buffer.EazITJXTQYtFqLQmlTHFsnkbNlsl + 1;
				this.current = default(\u0001);
				return false;
			}

			// Token: 0x17000ABC RID: 2748
			// (get) Token: 0x06003101 RID: 12545 RVA: 0x00033C4A File Offset: 0x00031E4A
			public \u0001 Current
			{
				get
				{
					return this.current;
				}
			}

			// Token: 0x17000ABD RID: 2749
			// (get) Token: 0x06003102 RID: 12546 RVA: 0x00033C52 File Offset: 0x00031E52
			object IEnumerator.Current
			{
				get
				{
					if (this.index == 0 || this.index == this.buffer.EazITJXTQYtFqLQmlTHFsnkbNlsl + 1)
					{
						throw new InvalidOperationException();
					}
					return this.Current;
				}
			}

			// Token: 0x06003103 RID: 12547 RVA: 0x00033C82 File Offset: 0x00031E82
			void IEnumerator.Reset()
			{
				if (this.version != this.buffer.GbErsfmQpTDLgUhXDBIsnWsSeWvR)
				{
					throw new InvalidOperationException("RingBuffer was changed.");
				}
				this.index = 0;
				this.current = default(\u0001);
			}

			// Token: 0x04001C68 RID: 7272
			private RingBuffer<\u0001> buffer;

			// Token: 0x04001C69 RID: 7273
			private int index;

			// Token: 0x04001C6A RID: 7274
			private int version;

			// Token: 0x04001C6B RID: 7275
			private \u0001 current;
		}
	}
}
