using System;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004D1 RID: 1233
	[Serializable]
	public class IntRect
	{
		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x0600329F RID: 12959 RVA: 0x00035773 File Offset: 0x00033973
		// (set) Token: 0x060032A0 RID: 12960 RVA: 0x0003577B File Offset: 0x0003397B
		public int yMin
		{
			get
			{
				return this.y;
			}
			set
			{
				this.y = value;
			}
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x060032A1 RID: 12961 RVA: 0x00035784 File Offset: 0x00033984
		// (set) Token: 0x060032A2 RID: 12962 RVA: 0x00035795 File Offset: 0x00033995
		public int yMax
		{
			get
			{
				return this.y + this.height - 1;
			}
			set
			{
				this.height = value - 1;
			}
		}

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x060032A3 RID: 12963 RVA: 0x000357A0 File Offset: 0x000339A0
		// (set) Token: 0x060032A4 RID: 12964 RVA: 0x000357A8 File Offset: 0x000339A8
		public int xMin
		{
			get
			{
				return this.x;
			}
			set
			{
				this.x = value;
			}
		}

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x060032A5 RID: 12965 RVA: 0x000357B1 File Offset: 0x000339B1
		// (set) Token: 0x060032A6 RID: 12966 RVA: 0x000357C2 File Offset: 0x000339C2
		public int xMax
		{
			get
			{
				return this.x + this.width - 1;
			}
			set
			{
				this.width = value - 1;
			}
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x060032A7 RID: 12967 RVA: 0x00035773 File Offset: 0x00033973
		// (set) Token: 0x060032A8 RID: 12968 RVA: 0x0003577B File Offset: 0x0003397B
		public int top
		{
			get
			{
				return this.y;
			}
			set
			{
				this.y = value;
			}
		}

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x060032A9 RID: 12969 RVA: 0x00035784 File Offset: 0x00033984
		// (set) Token: 0x060032AA RID: 12970 RVA: 0x00035795 File Offset: 0x00033995
		public int bottom
		{
			get
			{
				return this.y + this.height - 1;
			}
			set
			{
				this.height = value - 1;
			}
		}

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x060032AB RID: 12971 RVA: 0x000357A0 File Offset: 0x000339A0
		// (set) Token: 0x060032AC RID: 12972 RVA: 0x000357A8 File Offset: 0x000339A8
		public int left
		{
			get
			{
				return this.x;
			}
			set
			{
				this.x = value;
			}
		}

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x060032AD RID: 12973 RVA: 0x000357B1 File Offset: 0x000339B1
		// (set) Token: 0x060032AE RID: 12974 RVA: 0x000357C2 File Offset: 0x000339C2
		public int right
		{
			get
			{
				return this.x + this.width - 1;
			}
			set
			{
				this.width = value - 1;
			}
		}

		// Token: 0x060032AF RID: 12975 RVA: 0x0001212C File Offset: 0x0001032C
		public IntRect()
		{
		}

		// Token: 0x060032B0 RID: 12976 RVA: 0x000357CD File Offset: 0x000339CD
		public IntRect(int A_1, int A_2, int A_3, int A_4)
		{
			this.x = A_1;
			this.y = A_2;
			this.width = A_3;
			this.height = A_4;
		}

		// Token: 0x060032B1 RID: 12977 RVA: 0x000357F2 File Offset: 0x000339F2
		public IntRect Clone()
		{
			return new IntRect(this.x, this.y, this.width, this.height);
		}

		// Token: 0x060032B2 RID: 12978 RVA: 0x00035811 File Offset: 0x00033A11
		public static IntRect Clone(IntRect intRect)
		{
			if (intRect == null)
			{
				return null;
			}
			return intRect.Clone();
		}

		// Token: 0x04001CDE RID: 7390
		public int x;

		// Token: 0x04001CDF RID: 7391
		public int y;

		// Token: 0x04001CE0 RID: 7392
		public int width;

		// Token: 0x04001CE1 RID: 7393
		public int height;
	}
}
