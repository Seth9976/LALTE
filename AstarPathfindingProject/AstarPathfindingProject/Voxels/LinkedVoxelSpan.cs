using System;

namespace Pathfinding.Voxels
{
	// Token: 0x0200009C RID: 156
	public struct LinkedVoxelSpan
	{
		// Token: 0x06000735 RID: 1845 RVA: 0x0002CCFC File Offset: 0x0002AEFC
		public LinkedVoxelSpan(uint bottom, uint top, int area)
		{
			this.bottom = bottom;
			this.top = top;
			this.area = area;
			this.next = -1;
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x0002CD1A File Offset: 0x0002AF1A
		public LinkedVoxelSpan(uint bottom, uint top, int area, int next)
		{
			this.bottom = bottom;
			this.top = top;
			this.area = area;
			this.next = next;
		}

		// Token: 0x0400043B RID: 1083
		public uint bottom;

		// Token: 0x0400043C RID: 1084
		public uint top;

		// Token: 0x0400043D RID: 1085
		public int next;

		// Token: 0x0400043E RID: 1086
		public int area;
	}
}
