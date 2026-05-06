using System;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x0200049C RID: 1180
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal struct SetAndRestoreVar<T> : IDisposable
	{
		// Token: 0x06002F78 RID: 12152 RVA: 0x00032848 File Offset: 0x00030A48
		public SetAndRestoreVar(T A_1, T A_2, Action<T> A_3)
		{
			if (A_3 == null)
			{
				throw new ArgumentNullException("setValueDelegate");
			}
			this.veoJkMpgMwrtiJMVhzqIxnUkmHZt = A_3;
			this.jqpreDgcBntlEwzxmPedMPZPcWtcA = A_1;
			A_3.Invoke(A_2);
		}

		// Token: 0x06002F79 RID: 12153 RVA: 0x0003286D File Offset: 0x00030A6D
		public void Dispose()
		{
			this.veoJkMpgMwrtiJMVhzqIxnUkmHZt.Invoke(this.jqpreDgcBntlEwzxmPedMPZPcWtcA);
		}

		// Token: 0x04001C02 RID: 7170
		private readonly Action<T> veoJkMpgMwrtiJMVhzqIxnUkmHZt;

		// Token: 0x04001C03 RID: 7171
		private readonly T jqpreDgcBntlEwzxmPedMPZPcWtcA;
	}
}
