using System;
using UnityEngine;

namespace Rewired.UI
{
	// Token: 0x0200043D RID: 1085
	public struct UIPivot
	{
		// Token: 0x06002B2D RID: 11053 RVA: 0x0002F7B4 File Offset: 0x0002D9B4
		public UIPivot(float A_1, float A_2)
		{
			if (A_1 < 0f)
			{
				A_1 = 0f;
			}
			if (A_2 < 0f)
			{
				A_2 = 0f;
			}
			this.min = A_1;
			this.max = A_2;
		}

		// Token: 0x06002B2E RID: 11054 RVA: 0x0002F7E2 File Offset: 0x0002D9E2
		public static implicit operator Vector2(UIPivot x)
		{
			return new Vector2(x.min, x.max);
		}

		// Token: 0x06002B2F RID: 11055 RVA: 0x0002F7F5 File Offset: 0x0002D9F5
		public static implicit operator UIPivot(Vector2 x)
		{
			return new UIPivot(x.x, x.y);
		}

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x06002B30 RID: 11056 RVA: 0x0002F808 File Offset: 0x0002DA08
		public static UIPivot TopLeft
		{
			get
			{
				return new UIPivot(0f, 1f);
			}
		}

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x06002B31 RID: 11057 RVA: 0x0002F819 File Offset: 0x0002DA19
		public static UIPivot TopCenter
		{
			get
			{
				return new UIPivot(0.5f, 1f);
			}
		}

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x06002B32 RID: 11058 RVA: 0x0002F82A File Offset: 0x0002DA2A
		public static UIPivot TopRight
		{
			get
			{
				return new UIPivot(0.1f, 1f);
			}
		}

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x06002B33 RID: 11059 RVA: 0x0002F83B File Offset: 0x0002DA3B
		public static UIPivot MiddleLeft
		{
			get
			{
				return new UIPivot(0f, 0.5f);
			}
		}

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x06002B34 RID: 11060 RVA: 0x0002F84C File Offset: 0x0002DA4C
		public static UIPivot MiddleCenter
		{
			get
			{
				return new UIPivot(0.5f, 0.5f);
			}
		}

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x06002B35 RID: 11061 RVA: 0x0002F85D File Offset: 0x0002DA5D
		public static UIPivot MiddleRight
		{
			get
			{
				return new UIPivot(0.1f, 0.5f);
			}
		}

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x06002B36 RID: 11062 RVA: 0x0002F86E File Offset: 0x0002DA6E
		public static UIPivot BottomLeft
		{
			get
			{
				return new UIPivot(0f, 0f);
			}
		}

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x06002B37 RID: 11063 RVA: 0x0002F87F File Offset: 0x0002DA7F
		public static UIPivot BottomCenter
		{
			get
			{
				return new UIPivot(0.5f, 0f);
			}
		}

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x06002B38 RID: 11064 RVA: 0x0002F890 File Offset: 0x0002DA90
		public static UIPivot BottomRight
		{
			get
			{
				return new UIPivot(1f, 0f);
			}
		}

		// Token: 0x04001A62 RID: 6754
		public float min;

		// Token: 0x04001A63 RID: 6755
		public float max;
	}
}
