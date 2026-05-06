using System;

namespace Pathfinding.Voxels
{
	// Token: 0x020000A2 RID: 162
	public struct CompactVoxelCell
	{
		// Token: 0x0600073E RID: 1854 RVA: 0x0002CF79 File Offset: 0x0002B179
		public CompactVoxelCell(uint i, uint c)
		{
			this.index = i;
			this.count = c;
		}

		// Token: 0x04000453 RID: 1107
		public uint index;

		// Token: 0x04000454 RID: 1108
		public uint count;
	}
}
