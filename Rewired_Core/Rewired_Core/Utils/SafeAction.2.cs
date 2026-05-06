using System;

namespace Rewired.Utils
{
	// Token: 0x0200044D RID: 1101
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal sealed class SafeAction<T> : SafeDelegate<Action<T>>
	{
		// Token: 0x06002B83 RID: 11139 RVA: 0x0002FAC7 File Offset: 0x0002DCC7
		public SafeAction()
		{
		}

		// Token: 0x06002B84 RID: 11140 RVA: 0x0002FACF File Offset: 0x0002DCCF
		public SafeAction(Action<Exception> A_1)
			: base(A_1)
		{
		}

		// Token: 0x06002B85 RID: 11141 RVA: 0x0002FAD8 File Offset: 0x0002DCD8
		protected SafeAction(SafeAction<T> A_1)
			: base(A_1)
		{
		}

		// Token: 0x06002B86 RID: 11142 RVA: 0x000A9858 File Offset: 0x000A7A58
		public void Invoke(T arg0)
		{
			this.hOKERRcToafmbyWXIjufGhVpqHeYA = arg0;
			try
			{
				base.Invoke(SafeAction<T>.invokeDelegate);
			}
			catch
			{
				Logger.LogError("Error invoking SafeAction base class.");
			}
			this.hOKERRcToafmbyWXIjufGhVpqHeYA = default(T);
		}

		// Token: 0x06002B87 RID: 11143 RVA: 0x0002FAE1 File Offset: 0x0002DCE1
		public override object Clone()
		{
			return new SafeAction<T>(this);
		}

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06002B88 RID: 11144 RVA: 0x0002FAE9 File Offset: 0x0002DCE9
		private static Action<object, Action<T>> invokeDelegate
		{
			get
			{
				Action<object, Action<T>> action;
				if ((action = SafeAction<T>.lMmGGKGuaoIYZcbYxlvdnEALtesI) == null)
				{
					action = (SafeAction<T>.lMmGGKGuaoIYZcbYxlvdnEALtesI = new Action<object, Action<T>>(SafeAction<T>.ZsgrRNXzBHOoVFlnMbyITGSaFCpu));
				}
				return action;
			}
		}

		// Token: 0x06002B89 RID: 11145 RVA: 0x000A98A4 File Offset: 0x000A7AA4
		private static void ZsgrRNXzBHOoVFlnMbyITGSaFCpu(object A_0, Action<T> A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			SafeAction<T> safeAction = A_0 as SafeAction<T>;
			if (safeAction == null)
			{
				return;
			}
			A_1.Invoke(safeAction.hOKERRcToafmbyWXIjufGhVpqHeYA);
		}

		// Token: 0x06002B8A RID: 11146 RVA: 0x0002FB06 File Offset: 0x0002DD06
		public static SafeAction<T>operator +(SafeAction<T> eventList, Action<T> listener)
		{
			if (eventList == null)
			{
				eventList = new SafeAction<T>();
			}
			eventList.AddDelegate(listener);
			return eventList;
		}

		// Token: 0x06002B8B RID: 11147 RVA: 0x0002FB1A File Offset: 0x0002DD1A
		public static SafeAction<T>operator -(SafeAction<T> eventList, Action<T> listener)
		{
			if (eventList == null)
			{
				return null;
			}
			eventList.RemoveDelegate(listener);
			return eventList;
		}

		// Token: 0x06002B8C RID: 11148 RVA: 0x0002FB29 File Offset: 0x0002DD29
		public static implicit operator Action<T>(SafeAction<T> obj)
		{
			if (obj == null)
			{
				return null;
			}
			return obj.GetCombinedDelegate();
		}

		// Token: 0x06002B8D RID: 11149 RVA: 0x0002FB36 File Offset: 0x0002DD36
		public static implicit operator SafeAction<T>(Action<T> obj)
		{
			if (obj == null)
			{
				return null;
			}
			SafeAction<T> safeAction = new SafeAction<T>();
			safeAction.AddDelegate(obj);
			return safeAction;
		}

		// Token: 0x04001A7B RID: 6779
		private T hOKERRcToafmbyWXIjufGhVpqHeYA;

		// Token: 0x04001A7C RID: 6780
		private static Action<object, Action<T>> lMmGGKGuaoIYZcbYxlvdnEALtesI;
	}
}
