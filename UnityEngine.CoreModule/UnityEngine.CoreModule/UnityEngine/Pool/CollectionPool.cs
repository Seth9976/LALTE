using System;
using System.Collections.Generic;

namespace UnityEngine.Pool
{
	// Token: 0x02000379 RID: 889
	public class CollectionPool<TCollection, TItem> where TCollection : class, ICollection<TItem>, new()
	{
		// Token: 0x06001E94 RID: 7828 RVA: 0x00031AC5 File Offset: 0x0002FCC5
		public static TCollection Get()
		{
			return CollectionPool<TCollection, TItem>.s_Pool.Get();
		}

		// Token: 0x06001E95 RID: 7829 RVA: 0x00031AD1 File Offset: 0x0002FCD1
		public static PooledObject<TCollection> Get(out TCollection value)
		{
			return CollectionPool<TCollection, TItem>.s_Pool.Get(out value);
		}

		// Token: 0x06001E96 RID: 7830 RVA: 0x00031ADE File Offset: 0x0002FCDE
		public static void Release(TCollection toRelease)
		{
			CollectionPool<TCollection, TItem>.s_Pool.Release(toRelease);
		}

		// Token: 0x04000A02 RID: 2562
		internal static readonly ObjectPool<TCollection> s_Pool = new ObjectPool<TCollection>(() => new TCollection(), null, delegate(TCollection l)
		{
			l.Clear();
		}, null, true, 10, 10000);
	}
}
