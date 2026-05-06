using System;
using UnityEngine;

namespace Rewired.UI
{
	// Token: 0x0200043C RID: 1084
	public struct UIAnchor
	{
		// Token: 0x06002B1B RID: 11035 RVA: 0x000A8E48 File Offset: 0x000A7048
		public UIAnchor(float A_1, float A_2, float A_3, float A_4)
		{
			if (A_1 < 0f)
			{
				A_1 = 0f;
			}
			if (A_2 < 0f)
			{
				A_2 = 0f;
			}
			if (A_3 < 0f)
			{
				A_3 = 0f;
			}
			if (A_4 < 0f)
			{
				A_4 = 0f;
			}
			this.min = new Vector2(A_1, A_2);
			this.max = new Vector2(A_3, A_4);
		}

		// Token: 0x06002B1C RID: 11036 RVA: 0x000A8EB0 File Offset: 0x000A70B0
		public UIAnchor(Vector2 A_1, Vector2 A_2)
		{
			if (A_1.x < 0f)
			{
				A_1.x = 0f;
			}
			if (A_1.y < 0f)
			{
				A_1.y = 0f;
			}
			if (A_2.x < 0f)
			{
				A_2.x = 0f;
			}
			if (A_2.y < 0f)
			{
				A_2.y = 0f;
			}
			this.min = A_1;
			this.max = A_2;
		}

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x06002B1D RID: 11037 RVA: 0x0002F604 File Offset: 0x0002D804
		public static UIAnchor TopLeft
		{
			get
			{
				return new UIAnchor(0f, 1f, 0f, 1f);
			}
		}

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x06002B1E RID: 11038 RVA: 0x0002F61F File Offset: 0x0002D81F
		public static UIAnchor TopCenter
		{
			get
			{
				return new UIAnchor(0.5f, 1f, 0.5f, 1f);
			}
		}

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x06002B1F RID: 11039 RVA: 0x0002F63A File Offset: 0x0002D83A
		public static UIAnchor TopRight
		{
			get
			{
				return new UIAnchor(1f, 1f, 1f, 1f);
			}
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x06002B20 RID: 11040 RVA: 0x0002F655 File Offset: 0x0002D855
		public static UIAnchor MiddleLeft
		{
			get
			{
				return new UIAnchor(0f, 0.5f, 0f, 0.5f);
			}
		}

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x06002B21 RID: 11041 RVA: 0x0002F670 File Offset: 0x0002D870
		public static UIAnchor MiddleCenter
		{
			get
			{
				return new UIAnchor(0.5f, 0.5f, 0.5f, 0.5f);
			}
		}

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x06002B22 RID: 11042 RVA: 0x0002F68B File Offset: 0x0002D88B
		public static UIAnchor MiddleRight
		{
			get
			{
				return new UIAnchor(1f, 0.5f, 1f, 0.5f);
			}
		}

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x06002B23 RID: 11043 RVA: 0x0002F6A6 File Offset: 0x0002D8A6
		public static UIAnchor BottomLeft
		{
			get
			{
				return new UIAnchor(0f, 0f, 0f, 0f);
			}
		}

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x06002B24 RID: 11044 RVA: 0x0002F6C1 File Offset: 0x0002D8C1
		public static UIAnchor BottomCenter
		{
			get
			{
				return new UIAnchor(0.5f, 0f, 0.5f, 0f);
			}
		}

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06002B25 RID: 11045 RVA: 0x0002F6DC File Offset: 0x0002D8DC
		public static UIAnchor BottomRight
		{
			get
			{
				return new UIAnchor(1f, 0f, 1f, 0f);
			}
		}

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x06002B26 RID: 11046 RVA: 0x0002F6F7 File Offset: 0x0002D8F7
		public static UIAnchor TopHStretch
		{
			get
			{
				return new UIAnchor(0f, 1f, 1f, 1f);
			}
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x06002B27 RID: 11047 RVA: 0x0002F712 File Offset: 0x0002D912
		public static UIAnchor MiddleHStretch
		{
			get
			{
				return new UIAnchor(0f, 0.5f, 1f, 0.5f);
			}
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x06002B28 RID: 11048 RVA: 0x0002F72D File Offset: 0x0002D92D
		public static UIAnchor BottomHStretch
		{
			get
			{
				return new UIAnchor(0f, 0f, 1f, 0f);
			}
		}

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x06002B29 RID: 11049 RVA: 0x0002F748 File Offset: 0x0002D948
		public static UIAnchor LeftVStretch
		{
			get
			{
				return new UIAnchor(0f, 0f, 0f, 1f);
			}
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x06002B2A RID: 11050 RVA: 0x0002F763 File Offset: 0x0002D963
		public static UIAnchor CenterVStretch
		{
			get
			{
				return new UIAnchor(0.5f, 0f, 0.5f, 1f);
			}
		}

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x06002B2B RID: 11051 RVA: 0x0002F77E File Offset: 0x0002D97E
		public static UIAnchor RightVStretch
		{
			get
			{
				return new UIAnchor(1f, 0f, 1f, 1f);
			}
		}

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x06002B2C RID: 11052 RVA: 0x0002F799 File Offset: 0x0002D999
		public static UIAnchor Stretch
		{
			get
			{
				return new UIAnchor(0f, 0f, 1f, 1f);
			}
		}

		// Token: 0x04001A60 RID: 6752
		public Vector2 min;

		// Token: 0x04001A61 RID: 6753
		public Vector2 max;
	}
}
