using System;

namespace Pathfinding.Voxels
{
	// Token: 0x020000A4 RID: 164
	public class VoxelSpan
	{
		// Token: 0x06000742 RID: 1858 RVA: 0x0002CFEE File Offset: 0x0002B1EE
		public VoxelSpan(uint b, uint t, int area)
		{
			this.bottom = b;
			this.top = t;
			this.area = area;
		}

		// Token: 0x04000459 RID: 1113
		public uint bottom;

		// Token: 0x0400045A RID: 1114
		public uint top;

		// Token: 0x0400045B RID: 1115
		public VoxelSpan next;

		// Token: 0x0400045C RID: 1116
		public int area;
	}
}
