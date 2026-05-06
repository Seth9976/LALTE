using System;
using System.Collections.Generic;
using System.Threading;
using Rewired.Utils.Classes.Data;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x0200049B RID: 1179
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal class ThreadSafeObjectPool<T> : IObjectPool<T>, IObjectPool where T : class
	{
		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06002F6D RID: 12141 RVA: 0x00032777 File Offset: 0x00030977
		protected ulong InstanceCount
		{
			get
			{
				return this.HeAkTMGjYgCnwQrrSHfBuMYBMocm;
			}
		}

		// Token: 0x06002F6E RID: 12142 RVA: 0x0003277F File Offset: 0x0003097F
		public ThreadSafeObjectPool(int A_1, Func<T> A_2, Action<T> A_3 = null)
		{
			if (A_2 == null)
			{
				throw new ArgumentNullException("instancerDelegate");
			}
			this._processOnReturnDelegate = A_3;
			this._pool = ((A_1 > 0) ? new AList<T>(A_1) : new AList<T>());
			this._createInstanceDelegate = A_2;
		}

		// Token: 0x06002F6F RID: 12143 RVA: 0x000327BA File Offset: 0x000309BA
		public ThreadSafeObjectPool(Func<T> A_1)
			: this(0, A_1, null)
		{
		}

		// Token: 0x06002F70 RID: 12144 RVA: 0x000327C5 File Offset: 0x000309C5
		public void Clear(bool reduceSize = false)
		{
			while (Interlocked.Exchange(ref this.pVOpCQXtlCAUHUQuVpNshENFWEYX, 1) != 0)
			{
				Thread.SpinWait(1);
			}
			this._pool.Clear();
			if (reduceSize)
			{
				this._pool.TrimExcess();
			}
			Interlocked.Exchange(ref this.pVOpCQXtlCAUHUQuVpNshENFWEYX, 0);
		}

		// Token: 0x06002F71 RID: 12145 RVA: 0x000B54D4 File Offset: 0x000B36D4
		public T Get()
		{
			while (Interlocked.Exchange(ref this.pVOpCQXtlCAUHUQuVpNshENFWEYX, 1) != 0)
			{
				Thread.SpinWait(1);
			}
			if (this._pool._count == 0)
			{
				T t = this.CreateInstance();
				Interlocked.Exchange(ref this.pVOpCQXtlCAUHUQuVpNshENFWEYX, 0);
				return t;
			}
			this._pool._count--;
			T t2 = this._pool._items[this._pool._count];
			this._pool._items[this._pool._count] = default(T);
			if (t2 is IPoolableObject_Internal)
			{
				(t2 as IPoolableObject_Internal).pool = this;
			}
			Interlocked.Exchange(ref this.pVOpCQXtlCAUHUQuVpNshENFWEYX, 0);
			return t2;
		}

		// Token: 0x06002F72 RID: 12146 RVA: 0x000B55A0 File Offset: 0x000B37A0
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
			while (Interlocked.Exchange(ref this.pVOpCQXtlCAUHUQuVpNshENFWEYX, 1) != 0)
			{
				Thread.SpinWait(1);
			}
			if (this._pool._count < this._pool._items.Length)
			{
				this._pool._items[this._pool._count] = item;
				this._pool._count++;
			}
			else
			{
				this._pool.Add(item);
			}
			Interlocked.Exchange(ref this.pVOpCQXtlCAUHUQuVpNshENFWEYX, 0);
			return true;
		}

		// Token: 0x06002F73 RID: 12147 RVA: 0x000B5668 File Offset: 0x000B3868
		public bool Return(IList<T> items)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			int count = items.Count;
			bool flag = false;
			Action<T> processOnReturnDelegate = this._processOnReturnDelegate;
			while (Interlocked.Exchange(ref this.pVOpCQXtlCAUHUQuVpNshENFWEYX, 1) != 0)
			{
				Thread.SpinWait(1);
			}
			for (int i = 0; i < count; i++)
			{
				T t = items[i];
				if (t != null)
				{
					if (processOnReturnDelegate != null)
					{
						processOnReturnDelegate.Invoke(t);
					}
					if (t is IPoolableObject_Internal)
					{
						(t as IPoolableObject_Internal).Clear();
					}
					if (this._pool._count < this._pool._items.Length)
					{
						this._pool._items[this._pool._count] = t;
						this._pool._count++;
					}
					else
					{
						this._pool.Add(t);
					}
				}
			}
			Interlocked.Exchange(ref this.pVOpCQXtlCAUHUQuVpNshENFWEYX, 0);
			items.Clear();
			return flag;
		}

		// Token: 0x06002F74 RID: 12148 RVA: 0x00032803 File Offset: 0x00030A03
		object IObjectPool.LEBWwhmjIiOGdQmABEroQTvpiqTt()
		{
			return this.Get();
		}

		// Token: 0x06002F75 RID: 12149 RVA: 0x00032810 File Offset: 0x00030A10
		bool IObjectPool.NCDmDfuzkzDxQAzzifBpoKEvAWwd(object A_1)
		{
			return this.Return(A_1 as T);
		}

		// Token: 0x06002F76 RID: 12150 RVA: 0x000B5770 File Offset: 0x000B3970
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

		// Token: 0x06002F77 RID: 12151 RVA: 0x00032823 File Offset: 0x00030A23
		protected ulong IncrementInstanceCount()
		{
			this.HeAkTMGjYgCnwQrrSHfBuMYBMocm = ((this.HeAkTMGjYgCnwQrrSHfBuMYBMocm < ulong.MaxValue) ? (this.HeAkTMGjYgCnwQrrSHfBuMYBMocm + 1UL) : 0UL);
			return this.HeAkTMGjYgCnwQrrSHfBuMYBMocm;
		}

		// Token: 0x04001BFB RID: 7163
		private const int tgJgGmaXpleQzBJxEERBGRvOQZgrA = 1;

		// Token: 0x04001BFC RID: 7164
		private const int JwOLYgVNyWHNNmLWxDNVJXPbiToRA = 0;

		// Token: 0x04001BFD RID: 7165
		protected readonly AList<T> _pool;

		// Token: 0x04001BFE RID: 7166
		protected readonly Func<T> _createInstanceDelegate;

		// Token: 0x04001BFF RID: 7167
		protected readonly Action<T> _processOnReturnDelegate;

		// Token: 0x04001C00 RID: 7168
		private ulong HeAkTMGjYgCnwQrrSHfBuMYBMocm;

		// Token: 0x04001C01 RID: 7169
		private int pVOpCQXtlCAUHUQuVpNshENFWEYX;
	}
}
