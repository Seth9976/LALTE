using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004B9 RID: 1209
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[Serializable]
	internal sealed class MappedArray<T> : IList, IEnumerable, IEnumerable<T>, ICollection, ICollection<T>, IList<T>
	{
		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x06003176 RID: 12662 RVA: 0x00034251 File Offset: 0x00032451
		// (set) Token: 0x06003177 RID: 12663 RVA: 0x00034259 File Offset: 0x00032459
		public Func<int, int> indexMap
		{
			get
			{
				return this.sWmFtAgYEkMFlWTmQyXnICUudmCX;
			}
			set
			{
				this.sWmFtAgYEkMFlWTmQyXnICUudmCX = value;
				this.GbErsfmQpTDLgUhXDBIsnWsSeWvR++;
			}
		}

		// Token: 0x06003178 RID: 12664 RVA: 0x00034270 File Offset: 0x00032470
		public MappedArray(T[] A_1, Func<int, int> A_2)
		{
			this.guziNXFswduYALdMLlVlImffYoDk = A_1;
			this.sWmFtAgYEkMFlWTmQyXnICUudmCX = A_2;
		}

		// Token: 0x17000AD3 RID: 2771
		public T this[int index]
		{
			get
			{
				return this.guziNXFswduYALdMLlVlImffYoDk[this.kuZAGNTQiaeUuAPXpOHMHZUvJEquA(index)];
			}
			set
			{
				this.guziNXFswduYALdMLlVlImffYoDk[this.kuZAGNTQiaeUuAPXpOHMHZUvJEquA(index)] = value;
			}
		}

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x0600317B RID: 12667 RVA: 0x000342AF File Offset: 0x000324AF
		public int Length
		{
			get
			{
				return this.guziNXFswduYALdMLlVlImffYoDk.Length;
			}
		}

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x0600317C RID: 12668 RVA: 0x000342AF File Offset: 0x000324AF
		int ICollection<T>.Count
		{
			get
			{
				return this.guziNXFswduYALdMLlVlImffYoDk.Length;
			}
		}

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x0600317D RID: 12669 RVA: 0x000342B9 File Offset: 0x000324B9
		public bool IsReadOnly
		{
			get
			{
				return this.guziNXFswduYALdMLlVlImffYoDk.IsReadOnly;
			}
		}

		// Token: 0x0600317E RID: 12670 RVA: 0x0001272D File Offset: 0x0001092D
		public void Add(T item)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600317F RID: 12671 RVA: 0x000342C6 File Offset: 0x000324C6
		public void Clear()
		{
			Array.Clear(this.guziNXFswduYALdMLlVlImffYoDk, 0, this.guziNXFswduYALdMLlVlImffYoDk.Length);
		}

		// Token: 0x06003180 RID: 12672 RVA: 0x000342DC File Offset: 0x000324DC
		public bool Contains(T item)
		{
			return Enumerable.Contains<T>(this.guziNXFswduYALdMLlVlImffYoDk, item);
		}

		// Token: 0x06003181 RID: 12673 RVA: 0x000342EA File Offset: 0x000324EA
		public void CopyTo(T[] array, int arrayIndex)
		{
			this.guziNXFswduYALdMLlVlImffYoDk.CopyTo(array, arrayIndex);
		}

		// Token: 0x06003182 RID: 12674 RVA: 0x000342F9 File Offset: 0x000324F9
		public IEnumerator<T> GetEnumerator()
		{
			return new MappedArray<T>.TZDhiTmKrmXrYSRzXFtoMNAUBeuA(this);
		}

		// Token: 0x06003183 RID: 12675 RVA: 0x00034306 File Offset: 0x00032506
		public int IndexOf(T item)
		{
			return this.kuZAGNTQiaeUuAPXpOHMHZUvJEquA(this.guziNXFswduYALdMLlVlImffYoDk.IndexOf(item));
		}

		// Token: 0x06003184 RID: 12676 RVA: 0x0001272D File Offset: 0x0001092D
		void IList<T>.Insert(int A_1, T A_2)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06003185 RID: 12677 RVA: 0x0001272D File Offset: 0x0001092D
		bool ICollection<T>.Remove(T A_1)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06003186 RID: 12678 RVA: 0x0001272D File Offset: 0x0001092D
		void IList<T>.RemoveAt(int A_1)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06003187 RID: 12679 RVA: 0x0003431A File Offset: 0x0003251A
		// (set) Token: 0x06003188 RID: 12680 RVA: 0x0003432E File Offset: 0x0003252E
		object IList.Item
		{
			get
			{
				return this.guziNXFswduYALdMLlVlImffYoDk[this.kuZAGNTQiaeUuAPXpOHMHZUvJEquA(index)];
			}
			set
			{
				this.guziNXFswduYALdMLlVlImffYoDk[this.kuZAGNTQiaeUuAPXpOHMHZUvJEquA(index)] = value;
			}
		}

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06003189 RID: 12681 RVA: 0x000342AF File Offset: 0x000324AF
		int ICollection.Count
		{
			get
			{
				return this.guziNXFswduYALdMLlVlImffYoDk.Length;
			}
		}

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x0600318A RID: 12682 RVA: 0x00034343 File Offset: 0x00032543
		bool IList.IsFixedSize
		{
			get
			{
				return this.guziNXFswduYALdMLlVlImffYoDk.IsFixedSize;
			}
		}

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x0600318B RID: 12683 RVA: 0x00034350 File Offset: 0x00032550
		object ICollection.SyncRoot
		{
			get
			{
				return this.guziNXFswduYALdMLlVlImffYoDk.SyncRoot;
			}
		}

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x0600318C RID: 12684 RVA: 0x0003435D File Offset: 0x0003255D
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.guziNXFswduYALdMLlVlImffYoDk.IsSynchronized;
			}
		}

		// Token: 0x0600318D RID: 12685 RVA: 0x0001272D File Offset: 0x0001092D
		int IList.Add(object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600318E RID: 12686 RVA: 0x0003436A File Offset: 0x0003256A
		bool IList.Contains(object value)
		{
			return this.guziNXFswduYALdMLlVlImffYoDk.Contains(value);
		}

		// Token: 0x0600318F RID: 12687 RVA: 0x000342EA File Offset: 0x000324EA
		void ICollection.CopyTo(Array array, int index)
		{
			this.guziNXFswduYALdMLlVlImffYoDk.CopyTo(array, index);
		}

		// Token: 0x06003190 RID: 12688 RVA: 0x000342F9 File Offset: 0x000324F9
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new MappedArray<T>.TZDhiTmKrmXrYSRzXFtoMNAUBeuA(this);
		}

		// Token: 0x06003191 RID: 12689 RVA: 0x00034378 File Offset: 0x00032578
		int IList.IndexOf(object value)
		{
			return this.guziNXFswduYALdMLlVlImffYoDk.IndexOf(value);
		}

		// Token: 0x06003192 RID: 12690 RVA: 0x0001272D File Offset: 0x0001092D
		void IList.Insert(int index, object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06003193 RID: 12691 RVA: 0x0001272D File Offset: 0x0001092D
		void IList.Remove(object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06003194 RID: 12692 RVA: 0x0001272D File Offset: 0x0001092D
		void IList.RemoveAt(int index)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06003195 RID: 12693 RVA: 0x00034386 File Offset: 0x00032586
		private int kuZAGNTQiaeUuAPXpOHMHZUvJEquA(int A_1)
		{
			if (this.sWmFtAgYEkMFlWTmQyXnICUudmCX == null)
			{
				return A_1;
			}
			if (A_1 < 0 || A_1 >= this.guziNXFswduYALdMLlVlImffYoDk.Length)
			{
				return A_1;
			}
			return this.sWmFtAgYEkMFlWTmQyXnICUudmCX.Invoke(A_1);
		}

		// Token: 0x04001C83 RID: 7299
		private T[] guziNXFswduYALdMLlVlImffYoDk;

		// Token: 0x04001C84 RID: 7300
		private int GbErsfmQpTDLgUhXDBIsnWsSeWvR;

		// Token: 0x04001C85 RID: 7301
		private Func<int, int> sWmFtAgYEkMFlWTmQyXnICUudmCX;

		// Token: 0x020004BA RID: 1210
		[Serializable]
		public struct TZDhiTmKrmXrYSRzXFtoMNAUBeuA : IDisposable, IEnumerator, IEnumerator<\u0001>
		{
			// Token: 0x06003196 RID: 12694 RVA: 0x000343AF File Offset: 0x000325AF
			internal TZDhiTmKrmXrYSRzXFtoMNAUBeuA(MappedArray<\u0001> A_1)
			{
				this.array = A_1;
				this.index = 0;
				this.version = A_1.GbErsfmQpTDLgUhXDBIsnWsSeWvR;
				this.current = default(\u0001);
			}

			// Token: 0x06003197 RID: 12695 RVA: 0x00011D31 File Offset: 0x0000FF31
			public void Dispose()
			{
			}

			// Token: 0x06003198 RID: 12696 RVA: 0x000B9824 File Offset: 0x000B7A24
			public bool MoveNext()
			{
				MappedArray<\u0001> mappedArray = this.array;
				if (this.version == mappedArray.GbErsfmQpTDLgUhXDBIsnWsSeWvR && this.index < mappedArray.Length)
				{
					this.current = mappedArray.guziNXFswduYALdMLlVlImffYoDk[mappedArray.kuZAGNTQiaeUuAPXpOHMHZUvJEquA(this.index)];
					this.index++;
					return true;
				}
				return this.OIOPhgiaMDGjHODmusByFTUHRlZe();
			}

			// Token: 0x06003199 RID: 12697 RVA: 0x000343D7 File Offset: 0x000325D7
			private bool OIOPhgiaMDGjHODmusByFTUHRlZe()
			{
				if (this.version != this.array.GbErsfmQpTDLgUhXDBIsnWsSeWvR)
				{
					throw new InvalidOperationException("List was changed.");
				}
				this.index = this.array.Length + 1;
				this.current = default(\u0001);
				return false;
			}

			// Token: 0x17000ADC RID: 2780
			// (get) Token: 0x0600319A RID: 12698 RVA: 0x00034417 File Offset: 0x00032617
			public \u0001 Current
			{
				get
				{
					return this.current;
				}
			}

			// Token: 0x17000ADD RID: 2781
			// (get) Token: 0x0600319B RID: 12699 RVA: 0x0003441F File Offset: 0x0003261F
			object IEnumerator.Current
			{
				get
				{
					if (this.index == 0 || this.index == this.array.Length + 1)
					{
						throw new InvalidOperationException();
					}
					return this.Current;
				}
			}

			// Token: 0x0600319C RID: 12700 RVA: 0x0003444F File Offset: 0x0003264F
			void IEnumerator.Reset()
			{
				if (this.version != this.array.GbErsfmQpTDLgUhXDBIsnWsSeWvR)
				{
					throw new InvalidOperationException("List was changed.");
				}
				this.index = 0;
				this.current = default(\u0001);
			}

			// Token: 0x04001C86 RID: 7302
			private MappedArray<\u0001> array;

			// Token: 0x04001C87 RID: 7303
			private int index;

			// Token: 0x04001C88 RID: 7304
			private int version;

			// Token: 0x04001C89 RID: 7305
			private \u0001 current;
		}
	}
}
