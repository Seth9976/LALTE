using System;
using UnityEngine;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004CE RID: 1230
	[Serializable]
	public class IntVector2
	{
		// Token: 0x06003271 RID: 12913 RVA: 0x00035138 File Offset: 0x00033338
		public IntVector2()
		{
			this.x = 0;
			this.y = 0;
		}

		// Token: 0x06003272 RID: 12914 RVA: 0x0003514E File Offset: 0x0003334E
		public IntVector2(int A_1, int A_2)
		{
			this.x = A_1;
			this.y = A_2;
		}

		// Token: 0x06003273 RID: 12915 RVA: 0x00035164 File Offset: 0x00033364
		public IntVector2 Clone()
		{
			return new IntVector2(this.x, this.y);
		}

		// Token: 0x06003274 RID: 12916 RVA: 0x00035177 File Offset: 0x00033377
		public static IntVector2 Clone(IntVector2 intVector2)
		{
			if (intVector2 == null)
			{
				return null;
			}
			return intVector2.Clone();
		}

		// Token: 0x06003275 RID: 12917 RVA: 0x00035184 File Offset: 0x00033384
		public static IntVector2 operator +(IntVector2 value1, IntVector2 value2)
		{
			return new IntVector2(value1.x + value2.x, value1.y + value2.y);
		}

		// Token: 0x06003276 RID: 12918 RVA: 0x000351A5 File Offset: 0x000333A5
		public static IntVector2 operator -(IntVector2 value1, IntVector2 value2)
		{
			return new IntVector2(value1.x - value2.x, value1.y - value2.y);
		}

		// Token: 0x06003277 RID: 12919 RVA: 0x000351C6 File Offset: 0x000333C6
		public static IntVector2 operator *(IntVector2 value1, IntVector2 value2)
		{
			return new IntVector2(value1.x * value2.x, value1.y * value2.y);
		}

		// Token: 0x06003278 RID: 12920 RVA: 0x000351E7 File Offset: 0x000333E7
		public static IntVector2 operator /(IntVector2 value1, IntVector2 value2)
		{
			return new IntVector2(value1.x / value2.x, value1.y / value2.y);
		}

		// Token: 0x06003279 RID: 12921 RVA: 0x00035208 File Offset: 0x00033408
		public static IntVector2 operator +(IntVector2 value1, int value2)
		{
			return new IntVector2(value1.x + value2, value1.y + value2);
		}

		// Token: 0x0600327A RID: 12922 RVA: 0x0003521F File Offset: 0x0003341F
		public static IntVector2 operator -(IntVector2 value1, int value2)
		{
			return new IntVector2(value1.x - value2, value1.y - value2);
		}

		// Token: 0x0600327B RID: 12923 RVA: 0x00035236 File Offset: 0x00033436
		public static IntVector2 operator *(IntVector2 value1, int value2)
		{
			return new IntVector2(value1.x * value2, value1.y * value2);
		}

		// Token: 0x0600327C RID: 12924 RVA: 0x0003524D File Offset: 0x0003344D
		public static IntVector2 operator /(IntVector2 value1, int value2)
		{
			return new IntVector2(value1.x / value2, value1.y / value2);
		}

		// Token: 0x0600327D RID: 12925 RVA: 0x00035264 File Offset: 0x00033464
		public static Vector2 operator +(IntVector2 value1, float value2)
		{
			return new Vector2((float)value1.x + value2, (float)value1.y + value2);
		}

		// Token: 0x0600327E RID: 12926 RVA: 0x0003527D File Offset: 0x0003347D
		public static Vector2 operator -(IntVector2 value1, float value2)
		{
			return new Vector2((float)value1.x - value2, (float)value1.y - value2);
		}

		// Token: 0x0600327F RID: 12927 RVA: 0x00035296 File Offset: 0x00033496
		public static Vector2 operator *(IntVector2 value1, float value2)
		{
			return new Vector2((float)value1.x * value2, (float)value1.y * value2);
		}

		// Token: 0x06003280 RID: 12928 RVA: 0x000352AF File Offset: 0x000334AF
		public static Vector2 operator /(IntVector2 value1, float value2)
		{
			return new Vector2((float)value1.x / value2, (float)value1.y / value2);
		}

		// Token: 0x04001CD5 RID: 7381
		public int x;

		// Token: 0x04001CD6 RID: 7382
		public int y;
	}
}
