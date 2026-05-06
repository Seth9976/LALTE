using System;

namespace Rewired
{
	// Token: 0x02000004 RID: 4
	public sealed class ControllerStatusChangedEventArgs : EventArgs
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000110E6 File Offset: 0x0000F2E6
		public string name
		{
			get
			{
				return this.cThpMIMwABeOIHYQbsAbNnnwbFLm;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000006 RID: 6 RVA: 0x000110EE File Offset: 0x0000F2EE
		public int controllerId
		{
			get
			{
				return this.TQMZHbJPEadKvFZBcDGCIrIKhYzU;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000110F6 File Offset: 0x0000F2F6
		public ControllerType controllerType
		{
			get
			{
				return this.VvKMhqlCmZMKieqmrpvBkjjVjVkf;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000008 RID: 8 RVA: 0x000110FE File Offset: 0x0000F2FE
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

		// Token: 0x06000009 RID: 9 RVA: 0x0001111F File Offset: 0x0000F31F
		public ControllerStatusChangedEventArgs(string A_1, int A_2, ControllerType A_3)
		{
			this.cThpMIMwABeOIHYQbsAbNnnwbFLm = A_1;
			this.TQMZHbJPEadKvFZBcDGCIrIKhYzU = A_2;
			this.VvKMhqlCmZMKieqmrpvBkjjVjVkf = A_3;
		}

		// Token: 0x04000003 RID: 3
		private string cThpMIMwABeOIHYQbsAbNnnwbFLm;

		// Token: 0x04000004 RID: 4
		private int TQMZHbJPEadKvFZBcDGCIrIKhYzU;

		// Token: 0x04000005 RID: 5
		private ControllerType VvKMhqlCmZMKieqmrpvBkjjVjVkf;
	}
}
