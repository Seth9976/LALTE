using System;
using Pathfinding.Util;

namespace Pathfinding
{
	// Token: 0x0200006A RID: 106
	public class NavmeshTile : INavmeshHolder, ITransformedGraph, INavmesh
	{
		// Token: 0x060005C3 RID: 1475 RVA: 0x000222B1 File Offset: 0x000204B1
		public void GetTileCoordinates(int tileIndex, out int x, out int z)
		{
			x = this.x;
			z = this.z;
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x000222C3 File Offset: 0x000204C3
		public int GetVertexArrayIndex(int index)
		{
			return index & 4095;
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x000222CC File Offset: 0x000204CC
		public Int3 GetVertex(int index)
		{
			int num = index & 4095;
			return this.verts[num];
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x000222ED File Offset: 0x000204ED
		public Int3 GetVertexInGraphSpace(int index)
		{
			return this.vertsInGraphSpace[index & 4095];
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x00022301 File Offset: 0x00020501
		public GraphTransform transform
		{
			get
			{
				return this.graph.transform;
			}
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00022310 File Offset: 0x00020510
		public void GetNodes(Action<GraphNode> action)
		{
			if (this.nodes == null)
			{
				return;
			}
			for (int i = 0; i < this.nodes.Length; i++)
			{
				action(this.nodes[i]);
			}
		}

		// Token: 0x0400034F RID: 847
		public int[] tris;

		// Token: 0x04000350 RID: 848
		public Int3[] verts;

		// Token: 0x04000351 RID: 849
		public Int3[] vertsInGraphSpace;

		// Token: 0x04000352 RID: 850
		public int x;

		// Token: 0x04000353 RID: 851
		public int z;

		// Token: 0x04000354 RID: 852
		public int w;

		// Token: 0x04000355 RID: 853
		public int d;

		// Token: 0x04000356 RID: 854
		public TriangleMeshNode[] nodes;

		// Token: 0x04000357 RID: 855
		public BBTree bbTree;

		// Token: 0x04000358 RID: 856
		public bool flag;

		// Token: 0x04000359 RID: 857
		public NavmeshBase graph;
	}
}
