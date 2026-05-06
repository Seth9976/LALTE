using System;

namespace Pathfinding.Voxels
{
	// Token: 0x020000A7 RID: 167
	internal struct Int3PolygonClipper
	{
		// Token: 0x0600077E RID: 1918 RVA: 0x00031AB1 File Offset: 0x0002FCB1
		public void Init()
		{
			if (this.clipPolygonCache == null)
			{
				this.clipPolygonCache = new float[21];
				this.clipPolygonIntCache = new int[21];
			}
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x00031AD8 File Offset: 0x0002FCD8
		public int ClipPolygon(Int3[] vIn, int n, Int3[] vOut, int multi, int offset, int axis)
		{
			this.Init();
			int[] array = this.clipPolygonIntCache;
			for (int i = 0; i < n; i++)
			{
				array[i] = multi * vIn[i][axis] + offset;
			}
			int num = 0;
			int j = 0;
			int num2 = n - 1;
			while (j < n)
			{
				bool flag = array[num2] >= 0;
				bool flag2 = array[j] >= 0;
				if (flag != flag2)
				{
					double num3 = (double)array[num2] / (double)(array[num2] - array[j]);
					vOut[num] = vIn[num2] + (vIn[j] - vIn[num2]) * num3;
					num++;
				}
				if (flag2)
				{
					vOut[num] = vIn[j];
					num++;
				}
				num2 = j;
				j++;
			}
			return num;
		}

		// Token: 0x04000480 RID: 1152
		private float[] clipPolygonCache;

		// Token: 0x04000481 RID: 1153
		private int[] clipPolygonIntCache;
	}
}
