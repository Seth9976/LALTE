using System;

namespace Rewired
{
	// Token: 0x02000005 RID: 5
	public sealed class ControllerAssignmentChangedEventArgs : EventArgs
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000A RID: 10 RVA: 0x0001113C File Offset: 0x0000F33C
		public bool state
		{
			get
			{
				return this.LPnVArMOVfJktoMZDMkDJTKUmGWH;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00011144 File Offset: 0x0000F344
		public Controller controller
		{
			get
			{
				if (!ReInput.isReady)
				{
					return null;
				}
				return ReInput.controllers.GetController(this.VvKMhqlCmZMKieqmrpvBkjjVjVkf, this.TQMZHbJPEadKvFZBcDGCIrIKhYzU);
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00011165 File Offset: 0x0000F365
		public Player player
		{
			get
			{
				if (!ReInput.isReady)
				{
					return null;
				}
				return ReInput.players.GetPlayer(this.KQmbrMECOMiHTPKZaCzqyypWvGSMA);
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00011180 File Offset: 0x0000F380
		internal ControllerAssignmentChangedEventArgs(int A_1, int A_2, ControllerType A_3, bool A_4)
		{
			this.LPnVArMOVfJktoMZDMkDJTKUmGWH = A_4;
			this.KQmbrMECOMiHTPKZaCzqyypWvGSMA = A_1;
			this.TQMZHbJPEadKvFZBcDGCIrIKhYzU = A_2;
			this.VvKMhqlCmZMKieqmrpvBkjjVjVkf = A_3;
		}

		// Token: 0x04000006 RID: 6
		private bool LPnVArMOVfJktoMZDMkDJTKUmGWH;

		// Token: 0x04000007 RID: 7
		private int KQmbrMECOMiHTPKZaCzqyypWvGSMA;

		// Token: 0x04000008 RID: 8
		private int TQMZHbJPEadKvFZBcDGCIrIKhYzU;

		// Token: 0x04000009 RID: 9
		private ControllerType VvKMhqlCmZMKieqmrpvBkjjVjVkf;
	}
}
