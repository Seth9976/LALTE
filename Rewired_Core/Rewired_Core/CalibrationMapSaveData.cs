using System;

namespace Rewired
{
	// Token: 0x02000106 RID: 262
	public class CalibrationMapSaveData
	{
		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060009A7 RID: 2471 RVA: 0x00018C93 File Offset: 0x00016E93
		public CalibrationMap map
		{
			get
			{
				return this.dyxXRftIeUYdgNpWoykTaeykHtrA;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060009A8 RID: 2472 RVA: 0x00018C9B File Offset: 0x00016E9B
		public ControllerType controllerType
		{
			get
			{
				return this.VvKMhqlCmZMKieqmrpvBkjjVjVkf;
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060009A9 RID: 2473 RVA: 0x00018CA3 File Offset: 0x00016EA3
		public string hardwareIdentifier
		{
			get
			{
				return this.iBdHFCRDAfxwyOcJRtlbMNilUNjc;
			}
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x00018CAB File Offset: 0x00016EAB
		public CalibrationMapSaveData(CalibrationMap A_1, ControllerType A_2, string A_3)
		{
			this.dyxXRftIeUYdgNpWoykTaeykHtrA = A_1;
			this.VvKMhqlCmZMKieqmrpvBkjjVjVkf = A_2;
			this.iBdHFCRDAfxwyOcJRtlbMNilUNjc = A_3;
		}

		// Token: 0x04000713 RID: 1811
		private CalibrationMap dyxXRftIeUYdgNpWoykTaeykHtrA;

		// Token: 0x04000714 RID: 1812
		private ControllerType VvKMhqlCmZMKieqmrpvBkjjVjVkf;

		// Token: 0x04000715 RID: 1813
		private string iBdHFCRDAfxwyOcJRtlbMNilUNjc;
	}
}
