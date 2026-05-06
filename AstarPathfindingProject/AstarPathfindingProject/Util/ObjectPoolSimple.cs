using System;
using System.Collections.Generic;

namespace Pathfinding.Util
{
	// Token: 0x020000BB RID: 187
	public static class ObjectPoolSimple<T> where T : class, new()
	{
		// Token: 0x06000804 RID: 2052 RVA: 0x00035944 File Offset: 0x00033B44
		public static T Claim()
		{
			List<T> list = ObjectPoolSimple<T>.pool;
			T t2;
			lock (list)
			{
				if (ObjectPoolSimple<T>.pool.Count > 0)
				{
					T t = ObjectPoolSimple<T>.pool[ObjectPoolSimple<T>.pool.Count - 1];
					ObjectPoolSimple<T>.pool.RemoveAt(ObjectPoolSimple<T>.pool.Count - 1);
					ObjectPoolSimple<T>.inPool.Remove(t);
					t2 = t;
				}
				else
				{
					t2 = new T();
				}
			}
			return t2;
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x000359D0 File Offset: 0x00033BD0
		public static void Release(ref T obj)
		{
			List<T> list = ObjectPoolSimple<T>.pool;
			lock (list)
			{
				ObjectPoolSimple<T>.pool.Add(obj);
			}
			obj = default(T);
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x00035A20 File Offset: 0x00033C20
		public static void Clear()
		{
			List<T> list = ObjectPoolSimple<T>.pool;
			lock (list)
			{
				ObjectPoolSimple<T>.pool.Clear();
			}
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x00035A64 File Offset: 0x00033C64
		public static int GetSize()
		{
			return ObjectPoolSimple<T>.pool.Count;
		}

		// Token: 0x040004BB RID: 1211
		private static List<T> pool = new List<T>();

		// Token: 0x040004BC RID: 1212
		private static readonly HashSet<T> inPool = new HashSet<T>();
	}
}
