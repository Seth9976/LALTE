using System;

namespace Pathfinding
{
	// Token: 0x02000063 RID: 99
	public interface INavmeshHolder : ITransformedGraph, INavmesh
	{
		// Token: 0x06000545 RID: 1349
		Int3 GetVertex(int i);

		// Token: 0x06000546 RID: 1350
		Int3 GetVertexInGraphSpace(int i);

		// Token: 0x06000547 RID: 1351
		int GetVertexArrayIndex(int index);

		// Token: 0x06000548 RID: 1352
		void GetTileCoordinates(int tileIndex, out int x, out int z);
	}
}
