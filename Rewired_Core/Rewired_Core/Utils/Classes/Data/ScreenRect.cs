using System;
using UnityEngine;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004DB RID: 1243
	[Serializable]
	public struct ScreenRect
	{
		// Token: 0x06003360 RID: 13152 RVA: 0x000365B8 File Offset: 0x000347B8
		public ScreenRect(float A_1, float A_2, float A_3, float A_4)
		{
			this.xMin = A_1;
			this.yMin = A_2;
			this.width = A_3;
			this.height = A_4;
		}

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06003361 RID: 13153 RVA: 0x000365D7 File Offset: 0x000347D7
		// (set) Token: 0x06003362 RID: 13154 RVA: 0x000365E6 File Offset: 0x000347E6
		public float xMax
		{
			get
			{
				return this.xMin + this.width;
			}
			set
			{
				this.width = value - this.xMin;
			}
		}

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x06003363 RID: 13155 RVA: 0x000365F6 File Offset: 0x000347F6
		// (set) Token: 0x06003364 RID: 13156 RVA: 0x00036605 File Offset: 0x00034805
		public float yMax
		{
			get
			{
				return this.yMin + this.height;
			}
			set
			{
				this.height = value - this.yMin;
			}
		}

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x06003365 RID: 13157 RVA: 0x00036615 File Offset: 0x00034815
		public Vector2 center
		{
			get
			{
				return new Vector2(this.xMin + 0.5f * this.width, this.yMin + 0.5f * this.height);
			}
		}

		// Token: 0x06003366 RID: 13158 RVA: 0x000BE414 File Offset: 0x000BC614
		public override string ToString()
		{
			return string.Format("xMin: {0}, yMin: {1}, width: {2}, height: {3}", new object[] { this.xMin, this.xMax, this.width, this.height });
		}

		// Token: 0x06003367 RID: 13159 RVA: 0x00036642 File Offset: 0x00034842
		public static implicit operator Rect(ScreenRect o)
		{
			return new Rect(o.xMin, o.yMax, o.width, o.height);
		}

		// Token: 0x06003368 RID: 13160 RVA: 0x00036662 File Offset: 0x00034862
		public static implicit operator ScreenRect(Rect o)
		{
			return new ScreenRect(o.xMin, o.yMax, o.width, o.height);
		}

		// Token: 0x04001D19 RID: 7449
		public float xMin;

		// Token: 0x04001D1A RID: 7450
		public float yMin;

		// Token: 0x04001D1B RID: 7451
		public float width;

		// Token: 0x04001D1C RID: 7452
		public float height;
	}
}
