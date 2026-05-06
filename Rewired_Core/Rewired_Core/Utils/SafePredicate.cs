using System;

namespace Rewired.Utils
{
	// Token: 0x02000450 RID: 1104
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal class SafePredicate<T> : SafeDelegate<Predicate<T>>
	{
		// Token: 0x06002BA4 RID: 11172 RVA: 0x0002FC4D File Offset: 0x0002DE4D
		public SafePredicate()
		{
		}

		// Token: 0x06002BA5 RID: 11173 RVA: 0x0002FC55 File Offset: 0x0002DE55
		public SafePredicate(Action<Exception> A_1)
			: base(A_1)
		{
		}

		// Token: 0x06002BA6 RID: 11174 RVA: 0x0002FC5E File Offset: 0x0002DE5E
		protected SafePredicate(SafePredicate<T> A_1)
			: base(A_1)
		{
		}

		// Token: 0x06002BA7 RID: 11175 RVA: 0x000A9A04 File Offset: 0x000A7C04
		public bool Invoke(T arg0)
		{
			this.hOKERRcToafmbyWXIjufGhVpqHeYA = arg0;
			bool flag;
			try
			{
				base.Invoke(SafePredicate<T>.invokeDelegate);
				flag = this.yrBrMGMfjCjVxaNOJyJYhmeWErPS;
			}
			catch
			{
				Logger.LogError("Error invoking SafeDelegate base class.");
				flag = false;
			}
			finally
			{
				this.hOKERRcToafmbyWXIjufGhVpqHeYA = default(T);
				this.yrBrMGMfjCjVxaNOJyJYhmeWErPS = false;
			}
			return flag;
		}

		// Token: 0x06002BA8 RID: 11176 RVA: 0x0002FC67 File Offset: 0x0002DE67
		public override object Clone()
		{
			return new SafePredicate<T>(this);
		}

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06002BA9 RID: 11177 RVA: 0x0002FC6F File Offset: 0x0002DE6F
		private static Action<object, Predicate<T>> invokeDelegate
		{
			get
			{
				Action<object, Predicate<T>> action;
				if ((action = SafePredicate<T>.lMmGGKGuaoIYZcbYxlvdnEALtesI) == null)
				{
					action = (SafePredicate<T>.lMmGGKGuaoIYZcbYxlvdnEALtesI = new Action<object, Predicate<T>>(SafePredicate<T>.ZsgrRNXzBHOoVFlnMbyITGSaFCpu));
				}
				return action;
			}
		}

		// Token: 0x06002BAA RID: 11178 RVA: 0x000A9A6C File Offset: 0x000A7C6C
		private static void ZsgrRNXzBHOoVFlnMbyITGSaFCpu(object A_0, Predicate<T> A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			SafePredicate<T> safePredicate = A_0 as SafePredicate<T>;
			if (safePredicate == null)
			{
				return;
			}
			safePredicate.yrBrMGMfjCjVxaNOJyJYhmeWErPS = A_1.Invoke(safePredicate.hOKERRcToafmbyWXIjufGhVpqHeYA);
		}

		// Token: 0x06002BAB RID: 11179 RVA: 0x0002FC8C File Offset: 0x0002DE8C
		public static SafePredicate<T>operator +(SafePredicate<T> eventList, Predicate<T> predicate)
		{
			if (eventList == null)
			{
				eventList = new SafePredicate<T>();
			}
			eventList.AddDelegate(predicate);
			return eventList;
		}

		// Token: 0x06002BAC RID: 11180 RVA: 0x0002FCA0 File Offset: 0x0002DEA0
		public static SafePredicate<T>operator -(SafePredicate<T> eventList, Predicate<T> predicate)
		{
			if (eventList == null)
			{
				return null;
			}
			eventList.RemoveDelegate(predicate);
			return eventList;
		}

		// Token: 0x06002BAD RID: 11181 RVA: 0x0002FCAF File Offset: 0x0002DEAF
		public static implicit operator Predicate<T>(SafePredicate<T> obj)
		{
			if (obj == null)
			{
				return null;
			}
			return obj.GetCombinedDelegate();
		}

		// Token: 0x06002BAE RID: 11182 RVA: 0x0002FCBC File Offset: 0x0002DEBC
		public static implicit operator SafePredicate<T>(Predicate<T> obj)
		{
			if (obj == null)
			{
				return null;
			}
			SafePredicate<T> safePredicate = new SafePredicate<T>();
			safePredicate.AddDelegate(obj);
			return safePredicate;
		}

		// Token: 0x04001A83 RID: 6787
		private T hOKERRcToafmbyWXIjufGhVpqHeYA;

		// Token: 0x04001A84 RID: 6788
		private bool yrBrMGMfjCjVxaNOJyJYhmeWErPS;

		// Token: 0x04001A85 RID: 6789
		private static Action<object, Predicate<T>> lMmGGKGuaoIYZcbYxlvdnEALtesI;
	}
}
