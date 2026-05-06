using System;
using System.Collections.Generic;

namespace Pathfinding.Util
{
	// Token: 0x020000C1 RID: 193
	public class GridLookup<T> where T : class
	{
		// Token: 0x06000839 RID: 2105 RVA: 0x00036C68 File Offset: 0x00034E68
		public GridLookup(Int2 size)
		{
			this.size = size;
			this.cells = new GridLookup<T>.Item[size.x * size.y];
			for (int i = 0; i < this.cells.Length; i++)
			{
				this.cells[i] = new GridLookup<T>.Item();
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600083A RID: 2106 RVA: 0x00036CDB File Offset: 0x00034EDB
		public GridLookup<T>.Root AllItems
		{
			get
			{
				return this.all.next;
			}
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x00036CE8 File Offset: 0x00034EE8
		public void Clear()
		{
			this.rootLookup.Clear();
			this.all.next = null;
			GridLookup<T>.Item[] array = this.cells;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].next = null;
			}
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00036D2C File Offset: 0x00034F2C
		public GridLookup<T>.Root GetRoot(T item)
		{
			GridLookup<T>.Root root;
			this.rootLookup.TryGetValue(item, out root);
			return root;
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00036D4C File Offset: 0x00034F4C
		public GridLookup<T>.Root Add(T item, IntRect bounds)
		{
			GridLookup<T>.Root root = new GridLookup<T>.Root
			{
				obj = item,
				prev = this.all,
				next = this.all.next
			};
			this.all.next = root;
			if (root.next != null)
			{
				root.next.prev = root;
			}
			this.rootLookup.Add(item, root);
			this.Move(item, bounds);
			return root;
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x00036DBC File Offset: 0x00034FBC
		public void Remove(T item)
		{
			GridLookup<T>.Root root;
			if (!this.rootLookup.TryGetValue(item, out root))
			{
				return;
			}
			this.Move(item, new IntRect(0, 0, -1, -1));
			this.rootLookup.Remove(item);
			root.prev.next = root.next;
			if (root.next != null)
			{
				root.next.prev = root.prev;
			}
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x00036E24 File Offset: 0x00035024
		public void Move(T item, IntRect bounds)
		{
			GridLookup<T>.Root root;
			if (!this.rootLookup.TryGetValue(item, out root))
			{
				throw new ArgumentException("The item has not been added to this object");
			}
			if (root.previousBounds == bounds)
			{
				return;
			}
			for (int i = 0; i < root.items.Count; i++)
			{
				GridLookup<T>.Item item2 = root.items[i];
				item2.prev.next = item2.next;
				if (item2.next != null)
				{
					item2.next.prev = item2.prev;
				}
			}
			root.previousBounds = bounds;
			int num = 0;
			for (int j = bounds.ymin; j <= bounds.ymax; j++)
			{
				for (int k = bounds.xmin; k <= bounds.xmax; k++)
				{
					GridLookup<T>.Item item3;
					if (num < root.items.Count)
					{
						item3 = root.items[num];
					}
					else
					{
						item3 = ((this.itemPool.Count > 0) ? this.itemPool.Pop() : new GridLookup<T>.Item());
						item3.root = root;
						root.items.Add(item3);
					}
					num++;
					item3.prev = this.cells[k + j * this.size.x];
					item3.next = item3.prev.next;
					item3.prev.next = item3;
					if (item3.next != null)
					{
						item3.next.prev = item3;
					}
				}
			}
			for (int l = root.items.Count - 1; l >= num; l--)
			{
				GridLookup<T>.Item item4 = root.items[l];
				item4.root = null;
				item4.next = null;
				item4.prev = null;
				root.items.RemoveAt(l);
				this.itemPool.Push(item4);
			}
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x00037000 File Offset: 0x00035200
		public List<U> QueryRect<U>(IntRect r) where U : class, T
		{
			List<U> list = ListPool<U>.Claim();
			for (int i = r.ymin; i <= r.ymax; i++)
			{
				int num = i * this.size.x;
				for (int j = r.xmin; j <= r.xmax; j++)
				{
					GridLookup<T>.Item item = this.cells[j + num];
					while (item.next != null)
					{
						item = item.next;
						U u = item.root.obj as U;
						if (!item.root.flag && u != null)
						{
							item.root.flag = true;
							list.Add(u);
						}
					}
				}
			}
			for (int k = r.ymin; k <= r.ymax; k++)
			{
				int num2 = k * this.size.x;
				for (int l = r.xmin; l <= r.xmax; l++)
				{
					GridLookup<T>.Item item2 = this.cells[l + num2];
					while (item2.next != null)
					{
						item2 = item2.next;
						item2.root.flag = false;
					}
				}
			}
			return list;
		}

		// Token: 0x040004D0 RID: 1232
		private Int2 size;

		// Token: 0x040004D1 RID: 1233
		private GridLookup<T>.Item[] cells;

		// Token: 0x040004D2 RID: 1234
		private GridLookup<T>.Root all = new GridLookup<T>.Root();

		// Token: 0x040004D3 RID: 1235
		private Dictionary<T, GridLookup<T>.Root> rootLookup = new Dictionary<T, GridLookup<T>.Root>();

		// Token: 0x040004D4 RID: 1236
		private Stack<GridLookup<T>.Item> itemPool = new Stack<GridLookup<T>.Item>();

		// Token: 0x02000146 RID: 326
		internal class Item
		{
			// Token: 0x04000758 RID: 1880
			public GridLookup<T>.Root root;

			// Token: 0x04000759 RID: 1881
			public GridLookup<T>.Item prev;

			// Token: 0x0400075A RID: 1882
			public GridLookup<T>.Item next;
		}

		// Token: 0x02000147 RID: 327
		public class Root
		{
			// Token: 0x0400075B RID: 1883
			public T obj;

			// Token: 0x0400075C RID: 1884
			public GridLookup<T>.Root next;

			// Token: 0x0400075D RID: 1885
			internal GridLookup<T>.Root prev;

			// Token: 0x0400075E RID: 1886
			internal IntRect previousBounds = new IntRect(0, 0, -1, -1);

			// Token: 0x0400075F RID: 1887
			internal List<GridLookup<T>.Item> items = new List<GridLookup<T>.Item>();

			// Token: 0x04000760 RID: 1888
			internal bool flag;
		}
	}
}
