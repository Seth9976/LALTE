using System;
using System.Collections.Generic;

namespace Pathfinding.Util
{
	// Token: 0x020000B7 RID: 183
	public static class ListPool<T>
	{
		// Token: 0x060007F6 RID: 2038 RVA: 0x00035258 File Offset: 0x00033458
		public static List<T> Claim()
		{
			List<List<T>> list = ListPool<T>.pool;
			List<T> list3;
			lock (list)
			{
				if (ListPool<T>.pool.Count > 0)
				{
					List<T> list2 = ListPool<T>.pool[ListPool<T>.pool.Count - 1];
					ListPool<T>.pool.RemoveAt(ListPool<T>.pool.Count - 1);
					ListPool<T>.inPool.Remove(list2);
					list3 = list2;
				}
				else
				{
					list3 = new List<T>();
				}
			}
			return list3;
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x000352E4 File Offset: 0x000334E4
		private static int FindCandidate(List<List<T>> pool, int capacity)
		{
			List<T> list = null;
			int num = -1;
			int num2 = 0;
			while (num2 < pool.Count && num2 < 8)
			{
				List<T> list2 = pool[pool.Count - 1 - num2];
				if ((list == null || list2.Capacity > list.Capacity) && list2.Capacity < capacity * 16)
				{
					list = list2;
					num = pool.Count - 1 - num2;
					if (list.Capacity >= capacity)
					{
						return num;
					}
				}
				num2++;
			}
			return num;
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00035354 File Offset: 0x00033554
		public static List<T> Claim(int capacity)
		{
			List<List<T>> list = ListPool<T>.pool;
			List<T> list3;
			lock (list)
			{
				List<List<T>> list2 = ListPool<T>.pool;
				int num = ListPool<T>.FindCandidate(ListPool<T>.pool, capacity);
				if (capacity > 5000)
				{
					int num2 = ListPool<T>.FindCandidate(ListPool<T>.largePool, capacity);
					if (num2 != -1)
					{
						list2 = ListPool<T>.largePool;
						num = num2;
					}
				}
				if (num == -1)
				{
					list3 = new List<T>(capacity);
				}
				else
				{
					List<T> list4 = list2[num];
					ListPool<T>.inPool.Remove(list4);
					list2[num] = list2[list2.Count - 1];
					list2.RemoveAt(list2.Count - 1);
					list3 = list4;
				}
			}
			return list3;
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x00035410 File Offset: 0x00033610
		public static void Warmup(int count, int size)
		{
			List<List<T>> list = ListPool<T>.pool;
			lock (list)
			{
				List<T>[] array = new List<T>[count];
				for (int i = 0; i < count; i++)
				{
					array[i] = ListPool<T>.Claim(size);
				}
				for (int j = 0; j < count; j++)
				{
					ListPool<T>.Release(array[j]);
				}
			}
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x00035480 File Offset: 0x00033680
		public static void Release(ref List<T> list)
		{
			ListPool<T>.Release(list);
			list = null;
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x0003548C File Offset: 0x0003368C
		public static void Release(List<T> list)
		{
			list.ClearFast<T>();
			List<List<T>> list2 = ListPool<T>.pool;
			lock (list2)
			{
				if (list.Capacity > 5000)
				{
					ListPool<T>.largePool.Add(list);
					if (ListPool<T>.largePool.Count > 8)
					{
						ListPool<T>.largePool.RemoveAt(0);
					}
				}
				else
				{
					ListPool<T>.pool.Add(list);
				}
			}
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x00035508 File Offset: 0x00033708
		public static void Clear()
		{
			List<List<T>> list = ListPool<T>.pool;
			lock (list)
			{
				ListPool<T>.pool.Clear();
			}
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x0003554C File Offset: 0x0003374C
		public static int GetSize()
		{
			return ListPool<T>.pool.Count;
		}

		// Token: 0x040004B5 RID: 1205
		private static readonly List<List<T>> pool = new List<List<T>>();

		// Token: 0x040004B6 RID: 1206
		private static readonly List<List<T>> largePool = new List<List<T>>();

		// Token: 0x040004B7 RID: 1207
		private static readonly HashSet<List<T>> inPool = new HashSet<List<T>>();

		// Token: 0x040004B8 RID: 1208
		private const int MaxCapacitySearchLength = 8;

		// Token: 0x040004B9 RID: 1209
		private const int LargeThreshold = 5000;

		// Token: 0x040004BA RID: 1210
		private const int MaxLargePoolSize = 8;
	}
}
