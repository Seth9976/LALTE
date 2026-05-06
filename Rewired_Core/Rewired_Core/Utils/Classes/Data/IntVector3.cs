using System;
using UnityEngine;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004CF RID: 1231
	[Serializable]
	public class IntVector3
	{
		// Token: 0x06003281 RID: 12929 RVA: 0x000352C8 File Offset: 0x000334C8
		public IntVector3()
		{
			this.x = 0;
			this.y = 0;
			this.z = 0;
		}

		// Token: 0x06003282 RID: 12930 RVA: 0x000352E5 File Offset: 0x000334E5
		public IntVector3(int A_1, int A_2, int A_3)
		{
			this.x = A_1;
			this.y = A_2;
			this.z = A_3;
		}

		// Token: 0x06003283 RID: 12931 RVA: 0x00035302 File Offset: 0x00033502
		public IntVector3 Clone()
		{
			return new IntVector3(this.x, this.y, this.z);
		}

		// Token: 0x06003284 RID: 12932 RVA: 0x0003531B File Offset: 0x0003351B
		public static IntVector3 operator +(IntVector3 value1, IntVector3 value2)
		{
			return new IntVector3(value1.x + value2.x, value1.y + value2.y, value1.z + value2.z);
		}

		// Token: 0x06003285 RID: 12933 RVA: 0x00035349 File Offset: 0x00033549
		public static IntVector3 operator -(IntVector3 value1, IntVector3 value2)
		{
			return new IntVector3(value1.x - value2.x, value1.y - value2.y, value1.z - value2.z);
		}

		// Token: 0x06003286 RID: 12934 RVA: 0x00035377 File Offset: 0x00033577
		public static IntVector3 operator *(IntVector3 value1, IntVector3 value2)
		{
			return new IntVector3(value1.x * value2.x, value1.y * value2.y, value1.z * value2.z);
		}

		// Token: 0x06003287 RID: 12935 RVA: 0x000353A5 File Offset: 0x000335A5
		public static IntVector3 operator /(IntVector3 value1, IntVector3 value2)
		{
			return new IntVector3(value1.x / value2.x, value1.y / value2.y, value1.z / value2.z);
		}

		// Token: 0x06003288 RID: 12936 RVA: 0x000353D3 File Offset: 0x000335D3
		public static IntVector3 operator +(IntVector3 value1, int value2)
		{
			return new IntVector3(value1.x + value2, value1.y + value2, value1.z + value2);
		}

		// Token: 0x06003289 RID: 12937 RVA: 0x000353F2 File Offset: 0x000335F2
		public static IntVector3 operator -(IntVector3 value1, int value2)
		{
			return new IntVector3(value1.x - value2, value1.y - value2, value1.z - value2);
		}

		// Token: 0x0600328A RID: 12938 RVA: 0x00035411 File Offset: 0x00033611
		public static IntVector3 operator *(IntVector3 value1, int value2)
		{
			return new IntVector3(value1.x * value2, value1.y * value2, value1.z * value2);
		}

		// Token: 0x0600328B RID: 12939 RVA: 0x00035430 File Offset: 0x00033630
		public static IntVector3 operator /(IntVector3 value1, int value2)
		{
			return new IntVector3(value1.x / value2, value1.y / value2, value1.z / value2);
		}

		// Token: 0x0600328C RID: 12940 RVA: 0x0003544F File Offset: 0x0003364F
		public static Vector3 operator +(IntVector3 value1, float value2)
		{
			return new Vector3((float)value1.x + value2, (float)value1.y + value2, (float)value1.z + value2);
		}

		// Token: 0x0600328D RID: 12941 RVA: 0x00035471 File Offset: 0x00033671
		public static Vector3 operator -(IntVector3 value1, float value2)
		{
			return new Vector3((float)value1.x - value2, (float)value1.y - value2, (float)value1.z - value2);
		}

		// Token: 0x0600328E RID: 12942 RVA: 0x00035493 File Offset: 0x00033693
		public static Vector3 operator *(IntVector3 value1, float value2)
		{
			return new Vector3((float)value1.x * value2, (float)value1.y * value2, (float)value1.z * value2);
		}

		// Token: 0x0600328F RID: 12943 RVA: 0x000354B5 File Offset: 0x000336B5
		public static Vector3 operator /(IntVector3 value1, float value2)
		{
			return new Vector3((float)value1.x / value2, (float)value1.y / value2, (float)value1.z / value2);
		}

		// Token: 0x04001CD7 RID: 7383
		public int x;

		// Token: 0x04001CD8 RID: 7384
		public int y;

		// Token: 0x04001CD9 RID: 7385
		public int z;
	}
}
