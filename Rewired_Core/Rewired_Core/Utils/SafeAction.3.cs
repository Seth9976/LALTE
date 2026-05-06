using System;

namespace Rewired.Utils
{
	// Token: 0x0200044E RID: 1102
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal sealed class SafeAction<T, T2> : SafeDelegate<Action<T, T2>>
	{
		// Token: 0x06002B8E RID: 11150 RVA: 0x0002FB49 File Offset: 0x0002DD49
		public SafeAction()
		{
		}

		// Token: 0x06002B8F RID: 11151 RVA: 0x0002FB51 File Offset: 0x0002DD51
		public SafeAction(Action<Exception> A_1)
			: base(A_1)
		{
		}

		// Token: 0x06002B90 RID: 11152 RVA: 0x0002FB5A File Offset: 0x0002DD5A
		protected SafeAction(SafeAction<T, T2> A_1)
			: base(A_1)
		{
		}

		// Token: 0x06002B91 RID: 11153 RVA: 0x000A98CC File Offset: 0x000A7ACC
		public void Invoke(T arg0, T2 arg1)
		{
			this.hOKERRcToafmbyWXIjufGhVpqHeYA = arg0;
			this.GVsowQspiAaidYPmChQsDxYNahShA = arg1;
			try
			{
				base.Invoke(SafeAction<T, T2>.invokeDelegate);
			}
			catch
			{
				Logger.LogError("Error invoking SafeAction base class.");
			}
			this.hOKERRcToafmbyWXIjufGhVpqHeYA = default(T);
			this.GVsowQspiAaidYPmChQsDxYNahShA = default(T2);
		}

		// Token: 0x06002B92 RID: 11154 RVA: 0x0002FB63 File Offset: 0x0002DD63
		public override object Clone()
		{
			return new SafeAction<T, T2>(this);
		}

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06002B93 RID: 11155 RVA: 0x0002FB6B File Offset: 0x0002DD6B
		private static Action<object, Action<T, T2>> invokeDelegate
		{
			get
			{
				Action<object, Action<T, T2>> action;
				if ((action = SafeAction<T, T2>.lMmGGKGuaoIYZcbYxlvdnEALtesI) == null)
				{
					action = (SafeAction<T, T2>.lMmGGKGuaoIYZcbYxlvdnEALtesI = new Action<object, Action<T, T2>>(SafeAction<T, T2>.ZsgrRNXzBHOoVFlnMbyITGSaFCpu));
				}
				return action;
			}
		}

		// Token: 0x06002B94 RID: 11156 RVA: 0x000A992C File Offset: 0x000A7B2C
		private static void ZsgrRNXzBHOoVFlnMbyITGSaFCpu(object A_0, Action<T, T2> A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			SafeAction<T, T2> safeAction = A_0 as SafeAction<T, T2>;
			if (safeAction == null)
			{
				return;
			}
			A_1.Invoke(safeAction.hOKERRcToafmbyWXIjufGhVpqHeYA, safeAction.GVsowQspiAaidYPmChQsDxYNahShA);
		}

		// Token: 0x06002B95 RID: 11157 RVA: 0x0002FB88 File Offset: 0x0002DD88
		public static SafeAction<T, T2>operator +(SafeAction<T, T2> eventList, Action<T, T2> listener)
		{
			if (eventList == null)
			{
				eventList = new SafeAction<T, T2>();
			}
			eventList.AddDelegate(listener);
			return eventList;
		}

		// Token: 0x06002B96 RID: 11158 RVA: 0x0002FB9C File Offset: 0x0002DD9C
		public static SafeAction<T, T2>operator -(SafeAction<T, T2> eventList, Action<T, T2> listener)
		{
			if (eventList == null)
			{
				return null;
			}
			eventList.RemoveDelegate(listener);
			return eventList;
		}

		// Token: 0x06002B97 RID: 11159 RVA: 0x0002FBAB File Offset: 0x0002DDAB
		public static implicit operator Action<T, T2>(SafeAction<T, T2> obj)
		{
			if (obj == null)
			{
				return null;
			}
			return obj.GetCombinedDelegate();
		}

		// Token: 0x06002B98 RID: 11160 RVA: 0x0002FBB8 File Offset: 0x0002DDB8
		public static implicit operator SafeAction<T, T2>(Action<T, T2> obj)
		{
			if (obj == null)
			{
				return null;
			}
			SafeAction<T, T2> safeAction = new SafeAction<T, T2>();
			safeAction.AddDelegate(obj);
			return safeAction;
		}

		// Token: 0x04001A7D RID: 6781
		private T hOKERRcToafmbyWXIjufGhVpqHeYA;

		// Token: 0x04001A7E RID: 6782
		private T2 GVsowQspiAaidYPmChQsDxYNahShA;

		// Token: 0x04001A7F RID: 6783
		private static Action<object, Action<T, T2>> lMmGGKGuaoIYZcbYxlvdnEALtesI;
	}
}
