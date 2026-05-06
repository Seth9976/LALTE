using System;

namespace UnityEngine.Pool
{
	// Token: 0x02000385 RID: 901
	public static class UnsafeGenericPool<T> where T : class, new()
	{
		// Token: 0x06001EC2 RID: 7874 RVA: 0x000320A7 File Offset: 0x000302A7
		public static T Get()
		{
			return UnsafeGenericPool<T>.s_Pool.Get();
		}

		// Token: 0x06001EC3 RID: 7875 RVA: 0x000320B3 File Offset: 0x000302B3
		public static PooledObject<T> Get(out T value)
		{
			return UnsafeGenericPool<T>.s_Pool.Get(out value);
		}

		// Token: 0x06001EC4 RID: 7876 RVA: 0x000320C0 File Offset: 0x000302C0
		public static void Release(T toRelease)
		{
			UnsafeGenericPool<T>.s_Pool.Release(toRelease);
		}

		// Token: 0x04000A1B RID: 2587
		internal static readonly ObjectPool<T> s_Pool = new ObjectPool<T>(() => new T(), null, null, null, false, 10, 10000);
	}
}
