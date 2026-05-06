using System;
using UnityEngine;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004D0 RID: 1232
	[Serializable]
	public class IntVector4
	{
		// Token: 0x06003290 RID: 12944 RVA: 0x000354D7 File Offset: 0x000336D7
		public IntVector4()
		{
			this.x = 0;
			this.y = 0;
			this.z = 0;
			this.q = 0;
		}

		// Token: 0x06003291 RID: 12945 RVA: 0x000354FB File Offset: 0x000336FB
		public IntVector4(int A_1, int A_2, int A_3, int A_4)
		{
			this.x = A_1;
			this.y = A_2;
			this.z = A_3;
			this.q = A_4;
		}

		// Token: 0x06003292 RID: 12946 RVA: 0x00035520 File Offset: 0x00033720
		public IntVector4 Clone()
		{
			return new IntVector4(this.x, this.y, this.z, this.q);
		}

		// Token: 0x06003293 RID: 12947 RVA: 0x0003553F File Offset: 0x0003373F
		public static IntVector4 operator +(IntVector4 value1, IntVector4 value2)
		{
			return new IntVector4(value1.x + value2.x, value1.y + value2.y, value1.z + value2.z, value1.q + value2.q);
		}

		// Token: 0x06003294 RID: 12948 RVA: 0x0003557A File Offset: 0x0003377A
		public static IntVector4 operator -(IntVector4 value1, IntVector4 value2)
		{
			return new IntVector4(value1.x - value2.x, value1.y - value2.y, value1.z - value2.z, value1.q - value2.q);
		}

		// Token: 0x06003295 RID: 12949 RVA: 0x000355B5 File Offset: 0x000337B5
		public static IntVector4 operator *(IntVector4 value1, IntVector4 value2)
		{
			return new IntVector4(value1.x * value2.x, value1.y * value2.y, value1.z * value2.z, value1.q * value2.q);
		}

		// Token: 0x06003296 RID: 12950 RVA: 0x000355F0 File Offset: 0x000337F0
		public static IntVector4 operator /(IntVector4 value1, IntVector4 value2)
		{
			return new IntVector4(value1.x / value2.x, value1.y / value2.y, value1.z / value2.z, value1.q / value2.q);
		}

		// Token: 0x06003297 RID: 12951 RVA: 0x0003562B File Offset: 0x0003382B
		public static IntVector4 operator +(IntVector4 value1, int value2)
		{
			return new IntVector4(value1.x + value2, value1.y + value2, value1.z + value2, value1.q + value2);
		}

		// Token: 0x06003298 RID: 12952 RVA: 0x00035652 File Offset: 0x00033852
		public static IntVector4 operator -(IntVector4 value1, int value2)
		{
			return new IntVector4(value1.x - value2, value1.y - value2, value1.z - value2, value1.q - value2);
		}

		// Token: 0x06003299 RID: 12953 RVA: 0x00035679 File Offset: 0x00033879
		public static IntVector4 operator *(IntVector4 value1, int value2)
		{
			return new IntVector4(value1.x * value2, value1.y * value2, value1.z * value2, value1.q * value2);
		}

		// Token: 0x0600329A RID: 12954 RVA: 0x000356A0 File Offset: 0x000338A0
		public static IntVector4 operator /(IntVector4 value1, int value2)
		{
			return new IntVector4(value1.x / value2, value1.y / value2, value1.z / value2, value1.q / value2);
		}

		// Token: 0x0600329B RID: 12955 RVA: 0x000356C7 File Offset: 0x000338C7
		public static Vector4 operator +(IntVector4 value1, float value2)
		{
			return new Vector4((float)value1.x + value2, (float)value1.y + value2, (float)value1.z + value2, (float)value1.q + value2);
		}

		// Token: 0x0600329C RID: 12956 RVA: 0x000356F2 File Offset: 0x000338F2
		public static Vector4 operator -(IntVector4 value1, float value2)
		{
			return new Vector4((float)value1.x - value2, (float)value1.y - value2, (float)value1.z - value2, (float)value1.q - value2);
		}

		// Token: 0x0600329D RID: 12957 RVA: 0x0003571D File Offset: 0x0003391D
		public static Vector4 operator *(IntVector4 value1, float value2)
		{
			return new Vector4((float)value1.x * value2, (float)value1.y * value2, (float)value1.z * value2, (float)value1.q * value2);
		}

		// Token: 0x0600329E RID: 12958 RVA: 0x00035748 File Offset: 0x00033948
		public static Vector4 operator /(IntVector4 value1, float value2)
		{
			return new Vector4((float)value1.x / value2, (float)value1.y / value2, (float)value1.z / value2, (float)value1.q / value2);
		}

		// Token: 0x04001CDA RID: 7386
		public int x;

		// Token: 0x04001CDB RID: 7387
		public int y;

		// Token: 0x04001CDC RID: 7388
		public int z;

		// Token: 0x04001CDD RID: 7389
		public int q;
	}
}
