using System;

namespace UnityEngine.Pool
{
	// Token: 0x0200037E RID: 894
	public class GenericPool<T> where T : class, new()
	{
		// Token: 0x06001EA0 RID: 7840 RVA: 0x00031B5E File Offset: 0x0002FD5E
		public static T Get()
		{
			return GenericPool<T>.s_Pool.Get();
		}

		// Token: 0x06001EA1 RID: 7841 RVA: 0x00031B6A File Offset: 0x0002FD6A
		public static PooledObject<T> Get(out T value)
		{
			return GenericPool<T>.s_Pool.Get(out value);
		}

		// Token: 0x06001EA2 RID: 7842 RVA: 0x00031B77 File Offset: 0x0002FD77
		public static void Release(T toRelease)
		{
			GenericPool<T>.s_Pool.Release(toRelease);
		}

		// Token: 0x04000A04 RID: 2564
		internal static readonly ObjectPool<T> s_Pool = new ObjectPool<T>(() => new T(), null, null, null, true, 10, 10000);
	}
}
