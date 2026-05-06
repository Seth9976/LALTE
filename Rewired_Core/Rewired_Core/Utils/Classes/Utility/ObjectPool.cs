using System;
using System.Collections.Generic;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x0200049A RID: 1178
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal class ObjectPool<T> : IObjectPool<T>, IObjectPool where T : class
	{
		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06002F63 RID: 12131 RVA: 0x000326E4 File Offset: 0x000308E4
		protected ulong InstanceCount
		{
			get
			{
				return this.HeAkTMGjYgCnwQrrSHfBuMYBMocm;
			}
		}

		// Token: 0x06002F64 RID: 12132 RVA: 0x000326EC File Offset: 0x000308EC
		public ObjectPool(int A_1, Func<T> A_2, Action<T> A_3 = null)
		{
			if (A_2 == null)
			{
				throw new ArgumentNullException("instancerDelegate");
			}
			this._processOnReturnDelegate = A_3;
			this._pool = ((A_1 > 0) ? new Queue<T>(A_1) : new Queue<T>());
			this._createInstanceDelegate = A_2;
		}

		// Token: 0x06002F65 RID: 12133 RVA: 0x00032727 File Offset: 0x00030927
		public ObjectPool(Func<T> A_1)
			: this(0, A_1, null)
		{
		}

		// Token: 0x06002F66 RID: 12134 RVA: 0x000B5354 File Offset: 0x000B3554
		public void Clear(bool reduceSize = false)
		{
			Queue<T> pool = this._pool;
			lock (pool)
			{
				this._pool.Clear();
				if (reduceSize)
				{
					this._pool.TrimExcess();
				}
			}
		}

		// Token: 0x06002F67 RID: 12135 RVA: 0x000B53A0 File Offset: 0x000B35A0
		public T Get()
		{
			Queue<T> pool = this._pool;
			T t;
			lock (pool)
			{
				if (this._pool.Count == 0)
				{
					t = this.CreateInstance();
				}
				else
				{
					T t2 = this._pool.Dequeue();
					if (t2 is IPoolableObject_Internal)
					{
						(t2 as IPoolableObject_Internal).pool = this;
					}
					t = t2;
				}
			}
			return t;
		}

		// Token: 0x06002F68 RID: 12136 RVA: 0x000B5418 File Offset: 0x000B3618
		public bool Return(T item)
		{
			if (item == null)
			{
				return false;
			}
			if (this._processOnReturnDelegate != null)
			{
				this._processOnReturnDelegate.Invoke(item);
			}
			if (item is IPoolableObject_Internal)
			{
				(item as IPoolableObject_Internal).Clear();
			}
			Queue<T> pool = this._pool;
			lock (pool)
			{
				this._pool.Enqueue(item);
			}
			return true;
		}

		// Token: 0x06002F69 RID: 12137 RVA: 0x00032732 File Offset: 0x00030932
		object IObjectPool.LEBWwhmjIiOGdQmABEroQTvpiqTt()
		{
			return this.Get();
		}

		// Token: 0x06002F6A RID: 12138 RVA: 0x0003273F File Offset: 0x0003093F
		bool IObjectPool.NCDmDfuzkzDxQAzzifBpoKEvAWwd(object A_1)
		{
			return this.Return(A_1 as T);
		}

		// Token: 0x06002F6B RID: 12139 RVA: 0x000B5494 File Offset: 0x000B3694
		protected T CreateInstance()
		{
			T t = this._createInstanceDelegate.Invoke();
			if (t is IPoolableObject_Internal)
			{
				(t as IPoolableObject_Internal).pool = this;
			}
			this.IncrementInstanceCount();
			return t;
		}

		// Token: 0x06002F6C RID: 12140 RVA: 0x00032752 File Offset: 0x00030952
		protected ulong IncrementInstanceCount()
		{
			this.HeAkTMGjYgCnwQrrSHfBuMYBMocm = ((this.HeAkTMGjYgCnwQrrSHfBuMYBMocm < ulong.MaxValue) ? (this.HeAkTMGjYgCnwQrrSHfBuMYBMocm + 1UL) : 0UL);
			return this.HeAkTMGjYgCnwQrrSHfBuMYBMocm;
		}

		// Token: 0x04001BF7 RID: 7159
		protected readonly Queue<T> _pool;

		// Token: 0x04001BF8 RID: 7160
		protected readonly Func<T> _createInstanceDelegate;

		// Token: 0x04001BF9 RID: 7161
		protected readonly Action<T> _processOnReturnDelegate;

		// Token: 0x04001BFA RID: 7162
		private ulong HeAkTMGjYgCnwQrrSHfBuMYBMocm;
	}
}
