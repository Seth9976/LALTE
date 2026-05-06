using System;

namespace Pathfinding.Voxels
{
	// Token: 0x020000A3 RID: 163
	public struct CompactVoxelSpan
	{
		// Token: 0x0600073F RID: 1855 RVA: 0x0002CF89 File Offset: 0x0002B189
		public CompactVoxelSpan(ushort bottom, uint height)
		{
			this.con = 24U;
			this.y = bottom;
			this.h = height;
			this.reg = 0;
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x0002CFA8 File Offset: 0x0002B1A8
		public void SetConnection(int dir, uint value)
		{
			int num = dir * 6;
			this.con = (uint)(((ulong)this.con & (ulong)(~(63L << (num & 31)))) | (ulong)((ulong)(value & 63U) << num));
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0002CFDC File Offset: 0x0002B1DC
		public int GetConnection(int dir)
		{
			return ((int)this.con >> dir * 6) & 63;
		}

		// Token: 0x04000455 RID: 1109
		public ushort y;

		// Token: 0x04000456 RID: 1110
		public uint con;

		// Token: 0x04000457 RID: 1111
		public uint h;

		// Token: 0x04000458 RID: 1112
		public int reg;
	}
}
