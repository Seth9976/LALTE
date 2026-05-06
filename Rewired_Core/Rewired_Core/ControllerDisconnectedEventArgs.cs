using System;

namespace Rewired
{
	// Token: 0x020000DF RID: 223
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	internal class ControllerDisconnectedEventArgs : EventArgs
	{
		// Token: 0x0600071F RID: 1823 RVA: 0x00016F45 File Offset: 0x00015145
		public ControllerDisconnectedEventArgs(int A_1)
		{
			this.rewiredId = A_1;
		}

		// Token: 0x040005EE RID: 1518
		public readonly int rewiredId;
	}
}
