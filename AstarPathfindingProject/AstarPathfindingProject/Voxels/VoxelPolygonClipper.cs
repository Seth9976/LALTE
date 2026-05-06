using System;
using UnityEngine;

namespace Pathfinding.Voxels
{
	// Token: 0x020000A6 RID: 166
	internal struct VoxelPolygonClipper
	{
		// Token: 0x06000779 RID: 1913 RVA: 0x00031760 File Offset: 0x0002F960
		public VoxelPolygonClipper(int capacity)
		{
			this.x = new float[capacity];
			this.y = new float[capacity];
			this.z = new float[capacity];
			this.n = 0;
		}

		// Token: 0x17000107 RID: 263
		public Vector3 this[int i]
		{
			set
			{
				this.x[i] = value.x;
				this.y[i] = value.y;
				this.z[i] = value.z;
			}
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x000317BC File Offset: 0x0002F9BC
		public void ClipPolygonAlongX(ref VoxelPolygonClipper result, float multi, float offset)
		{
			int num = 0;
			float num2 = multi * this.x[this.n - 1] + offset;
			int i = 0;
			int num3 = this.n - 1;
			while (i < this.n)
			{
				float num4 = multi * this.x[i] + offset;
				bool flag = num2 >= 0f;
				bool flag2 = num4 >= 0f;
				if (flag != flag2)
				{
					float num5 = num2 / (num2 - num4);
					result.x[num] = this.x[num3] + (this.x[i] - this.x[num3]) * num5;
					result.y[num] = this.y[num3] + (this.y[i] - this.y[num3]) * num5;
					result.z[num] = this.z[num3] + (this.z[i] - this.z[num3]) * num5;
					num++;
				}
				if (flag2)
				{
					result.x[num] = this.x[i];
					result.y[num] = this.y[i];
					result.z[num] = this.z[i];
					num++;
				}
				num2 = num4;
				num3 = i;
				i++;
			}
			result.n = num;
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x000318F4 File Offset: 0x0002FAF4
		public void ClipPolygonAlongZWithYZ(ref VoxelPolygonClipper result, float multi, float offset)
		{
			int num = 0;
			float num2 = multi * this.z[this.n - 1] + offset;
			int i = 0;
			int num3 = this.n - 1;
			while (i < this.n)
			{
				float num4 = multi * this.z[i] + offset;
				bool flag = num2 >= 0f;
				bool flag2 = num4 >= 0f;
				if (flag != flag2)
				{
					float num5 = num2 / (num2 - num4);
					result.y[num] = this.y[num3] + (this.y[i] - this.y[num3]) * num5;
					result.z[num] = this.z[num3] + (this.z[i] - this.z[num3]) * num5;
					num++;
				}
				if (flag2)
				{
					result.y[num] = this.y[i];
					result.z[num] = this.z[i];
					num++;
				}
				num2 = num4;
				num3 = i;
				i++;
			}
			result.n = num;
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x000319F0 File Offset: 0x0002FBF0
		public void ClipPolygonAlongZWithY(ref VoxelPolygonClipper result, float multi, float offset)
		{
			int num = 0;
			float num2 = multi * this.z[this.n - 1] + offset;
			int i = 0;
			int num3 = this.n - 1;
			while (i < this.n)
			{
				float num4 = multi * this.z[i] + offset;
				bool flag = num2 >= 0f;
				bool flag2 = num4 >= 0f;
				if (flag != flag2)
				{
					float num5 = num2 / (num2 - num4);
					result.y[num] = this.y[num3] + (this.y[i] - this.y[num3]) * num5;
					num++;
				}
				if (flag2)
				{
					result.y[num] = this.y[i];
					num++;
				}
				num2 = num4;
				num3 = i;
				i++;
			}
			result.n = num;
		}

		// Token: 0x0400047C RID: 1148
		public float[] x;

		// Token: 0x0400047D RID: 1149
		public float[] y;

		// Token: 0x0400047E RID: 1150
		public float[] z;

		// Token: 0x0400047F RID: 1151
		public int n;
	}
}
