using System;

namespace Rewired
{
	// Token: 0x0200000D RID: 13
	public struct ControllerIdentifier
	{
		// Token: 0x060000F8 RID: 248 RVA: 0x00011B79 File Offset: 0x0000FD79
		internal ControllerIdentifier(Controller A_1)
		{
			this.TQMZHbJPEadKvFZBcDGCIrIKhYzU = A_1.id;
			this.VvKMhqlCmZMKieqmrpvBkjjVjVkf = A_1.type;
			this.uWTHzqvHitNGSXrSNRJmKzfnpnfX = A_1.uWTHzqvHitNGSXrSNRJmKzfnpnfX;
			this.iBdHFCRDAfxwyOcJRtlbMNilUNjc = A_1.hardwareIdentifier;
			this.bFslbVoNIhtQoHPpSYyHHyEiPjsy = A_1.deviceInstanceGuid;
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00011BB7 File Offset: 0x0000FDB7
		// (set) Token: 0x060000FA RID: 250 RVA: 0x00011BBF File Offset: 0x0000FDBF
		public int controllerId
		{
			get
			{
				return this.TQMZHbJPEadKvFZBcDGCIrIKhYzU;
			}
			set
			{
				this.TQMZHbJPEadKvFZBcDGCIrIKhYzU = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00011BC8 File Offset: 0x0000FDC8
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00011BD0 File Offset: 0x0000FDD0
		public ControllerType controllerType
		{
			get
			{
				return this.VvKMhqlCmZMKieqmrpvBkjjVjVkf;
			}
			set
			{
				this.VvKMhqlCmZMKieqmrpvBkjjVjVkf = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00011BD9 File Offset: 0x0000FDD9
		// (set) Token: 0x060000FE RID: 254 RVA: 0x00011BE1 File Offset: 0x0000FDE1
		public Guid hardwareTypeGuid
		{
			get
			{
				return this.uWTHzqvHitNGSXrSNRJmKzfnpnfX;
			}
			set
			{
				this.uWTHzqvHitNGSXrSNRJmKzfnpnfX = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00011BEA File Offset: 0x0000FDEA
		// (set) Token: 0x06000100 RID: 256 RVA: 0x00011BF2 File Offset: 0x0000FDF2
		public string hardwareIdentifier
		{
			get
			{
				return this.iBdHFCRDAfxwyOcJRtlbMNilUNjc;
			}
			set
			{
				this.iBdHFCRDAfxwyOcJRtlbMNilUNjc = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00011BFB File Offset: 0x0000FDFB
		// (set) Token: 0x06000102 RID: 258 RVA: 0x00011C03 File Offset: 0x0000FE03
		public Guid deviceInstanceGuid
		{
			get
			{
				return this.bFslbVoNIhtQoHPpSYyHHyEiPjsy;
			}
			set
			{
				this.bFslbVoNIhtQoHPpSYyHHyEiPjsy = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00038094 File Offset: 0x00036294
		public static ControllerIdentifier Blank
		{
			get
			{
				return new ControllerIdentifier
				{
					TQMZHbJPEadKvFZBcDGCIrIKhYzU = -1
				};
			}
		}

		// Token: 0x0400004A RID: 74
		private int TQMZHbJPEadKvFZBcDGCIrIKhYzU;

		// Token: 0x0400004B RID: 75
		private ControllerType VvKMhqlCmZMKieqmrpvBkjjVjVkf;

		// Token: 0x0400004C RID: 76
		private Guid uWTHzqvHitNGSXrSNRJmKzfnpnfX;

		// Token: 0x0400004D RID: 77
		private string iBdHFCRDAfxwyOcJRtlbMNilUNjc;

		// Token: 0x0400004E RID: 78
		private Guid bFslbVoNIhtQoHPpSYyHHyEiPjsy;
	}
}
