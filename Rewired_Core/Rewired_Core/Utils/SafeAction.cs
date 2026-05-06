using System;

namespace Rewired.Utils
{
	// Token: 0x0200044C RID: 1100
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal sealed class SafeAction : SafeDelegate<Action>
	{
		// Token: 0x06002B78 RID: 11128 RVA: 0x0002FA39 File Offset: 0x0002DC39
		public SafeAction()
		{
		}

		// Token: 0x06002B79 RID: 11129 RVA: 0x0002FA41 File Offset: 0x0002DC41
		public SafeAction(Action<Exception> A_1)
			: base(A_1)
		{
		}

		// Token: 0x06002B7A RID: 11130 RVA: 0x0002FA4A File Offset: 0x0002DC4A
		private SafeAction(SafeAction A_1)
			: base(A_1)
		{
		}

		// Token: 0x06002B7B RID: 11131 RVA: 0x000A980C File Offset: 0x000A7A0C
		public void Invoke()
		{
			try
			{
				base.Invoke(SafeAction.invokeDelegate);
			}
			catch (Exception ex)
			{
				string text = "Error invoking SafeAction base class.\n";
				Exception ex2 = ex;
				Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x06002B7C RID: 11132 RVA: 0x0002FA53 File Offset: 0x0002DC53
		public override object Clone()
		{
			return new SafeAction(this);
		}

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x06002B7D RID: 11133 RVA: 0x0002FA5B File Offset: 0x0002DC5B
		private static Action<object, Action> invokeDelegate
		{
			get
			{
				Action<object, Action> action;
				if ((action = SafeAction.lMmGGKGuaoIYZcbYxlvdnEALtesI) == null)
				{
					action = (SafeAction.lMmGGKGuaoIYZcbYxlvdnEALtesI = new Action<object, Action>(SafeAction.ZsgrRNXzBHOoVFlnMbyITGSaFCpu));
				}
				return action;
			}
		}

		// Token: 0x06002B7E RID: 11134 RVA: 0x0002FA78 File Offset: 0x0002DC78
		private static void ZsgrRNXzBHOoVFlnMbyITGSaFCpu(object A_0, Action A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			A_1.Invoke();
		}

		// Token: 0x06002B7F RID: 11135 RVA: 0x0002FA84 File Offset: 0x0002DC84
		public static SafeAction operator +(SafeAction eventList, Action listener)
		{
			if (eventList == null)
			{
				eventList = new SafeAction();
			}
			eventList.AddDelegate(listener);
			return eventList;
		}

		// Token: 0x06002B80 RID: 11136 RVA: 0x0002FA98 File Offset: 0x0002DC98
		public static SafeAction operator -(SafeAction eventList, Action listener)
		{
			if (eventList == null)
			{
				return null;
			}
			eventList.RemoveDelegate(listener);
			return eventList;
		}

		// Token: 0x06002B81 RID: 11137 RVA: 0x0002FAA7 File Offset: 0x0002DCA7
		public static implicit operator Action(SafeAction obj)
		{
			if (obj == null)
			{
				return null;
			}
			return obj.GetCombinedDelegate();
		}

		// Token: 0x06002B82 RID: 11138 RVA: 0x0002FAB4 File Offset: 0x0002DCB4
		public static implicit operator SafeAction(Action obj)
		{
			if (obj == null)
			{
				return null;
			}
			SafeAction safeAction = new SafeAction();
			safeAction.AddDelegate(obj);
			return safeAction;
		}

		// Token: 0x04001A7A RID: 6778
		private static Action<object, Action> lMmGGKGuaoIYZcbYxlvdnEALtesI;
	}
}
