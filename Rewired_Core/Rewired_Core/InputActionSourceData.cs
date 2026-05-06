using System;

namespace Rewired
{
	// Token: 0x0200000C RID: 12
	public struct InputActionSourceData
	{
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00011B0A File Offset: 0x0000FD0A
		public Controller controller
		{
			get
			{
				return this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00011B12 File Offset: 0x0000FD12
		public ControllerType controllerType
		{
			get
			{
				return this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb.type;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00011B1F File Offset: 0x0000FD1F
		public ControllerMap controllerMap
		{
			get
			{
				return this.tFsoHCTfHePtKkQJgAyWMLArbiLv;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00011B27 File Offset: 0x0000FD27
		public ActionElementMap actionElementMap
		{
			get
			{
				return this.eThYLRzGOtsJbRZXJGSqjRHyEzKS;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00011B2F File Offset: 0x0000FD2F
		public string elementIdentifierName
		{
			get
			{
				return this.eThYLRzGOtsJbRZXJGSqjRHyEzKS.elementIdentifierName;
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00011B3C File Offset: 0x0000FD3C
		internal InputActionSourceData(Controller A_1, ControllerMap A_2, ActionElementMap A_3)
		{
			this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb = A_1;
			this.tFsoHCTfHePtKkQJgAyWMLArbiLv = A_2;
			this.eThYLRzGOtsJbRZXJGSqjRHyEzKS = A_3;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00011B53 File Offset: 0x0000FD53
		internal InputActionSourceData(JhpdQNjdGnKKlQSlIFbmXqCkBJkVA A_1)
		{
			this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb = A_1.RSWmlfbhZHOlNoAFouVXPmljbOsJA;
			this.tFsoHCTfHePtKkQJgAyWMLArbiLv = A_1.hOlhIBolmMmsCcowOfkkCMsEhYxH;
			this.eThYLRzGOtsJbRZXJGSqjRHyEzKS = A_1.JCAEHmepPZPUPNoSSDwPfUThWOuB;
		}

		// Token: 0x04000047 RID: 71
		private Controller jrvcFGeRdgfvwnPUNnLhWOITJfOgb;

		// Token: 0x04000048 RID: 72
		private ControllerMap tFsoHCTfHePtKkQJgAyWMLArbiLv;

		// Token: 0x04000049 RID: 73
		private ActionElementMap eThYLRzGOtsJbRZXJGSqjRHyEzKS;
	}
}
