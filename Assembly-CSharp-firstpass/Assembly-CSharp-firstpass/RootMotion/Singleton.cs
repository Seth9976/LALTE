using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x0200019E RID: 414
	public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000B24 RID: 2852 RVA: 0x0000D2FC File Offset: 0x0000B4FC
		public static T instance
		{
			get
			{
				return Singleton<T>.sInstance;
			}
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x0000D303 File Offset: 0x0000B503
		protected virtual void Awake()
		{
			if (Singleton<T>.sInstance != null)
			{
				Debug.LogError(base.name + "error: already initialized", this);
			}
			Singleton<T>.sInstance = (T)((object)this);
		}

		// Token: 0x040007B6 RID: 1974
		private static T sInstance;
	}
}
