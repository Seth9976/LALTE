using System;

namespace Pathfinding.Util
{
	// Token: 0x020000BA RID: 186
	public static class ObjectPool<T> where T : class, IAstarPooledObject, new()
	{
		// Token: 0x06000802 RID: 2050 RVA: 0x00035926 File Offset: 0x00033B26
		public static T Claim()
		{
			return ObjectPoolSimple<T>.Claim();
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x0003592D File Offset: 0x00033B2D
		public static void Release(ref T obj)
		{
			obj.OnEnterPool();
			ObjectPoolSimple<T>.Release(ref obj);
		}
	}
}
