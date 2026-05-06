using System;
using Pathfinding.Serialization;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000061 RID: 97
	public abstract class GridNodeBase : GraphNode
	{
		// Token: 0x0600051E RID: 1310 RVA: 0x0001DBFC File Offset: 0x0001BDFC
		protected GridNodeBase(AstarPath astar)
			: base(astar)
		{
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x0001DC05 File Offset: 0x0001BE05
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x0001DC13 File Offset: 0x0001BE13
		public int NodeInGridIndex
		{
			get
			{
				return this.nodeInGridIndex & 16777215;
			}
			set
			{
				this.nodeInGridIndex = (this.nodeInGridIndex & -16777216) | value;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x0001DC29 File Offset: 0x0001BE29
		public int XCoordinateInGrid
		{
			get
			{
				return this.NodeInGridIndex % GridNode.GetGridGraph(base.GraphIndex).width;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x0001DC42 File Offset: 0x0001BE42
		public int ZCoordinateInGrid
		{
			get
			{
				return this.NodeInGridIndex / GridNode.GetGridGraph(base.GraphIndex).width;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x0001DC5B File Offset: 0x0001BE5B
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x0001DC6C File Offset: 0x0001BE6C
		public bool WalkableErosion
		{
			get
			{
				return (this.gridFlags & 256) > 0;
			}
			set
			{
				this.gridFlags = (ushort)(((int)this.gridFlags & -257) | (value ? 256 : 0));
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x0001DC8D File Offset: 0x0001BE8D
		// (set) Token: 0x06000526 RID: 1318 RVA: 0x0001DC9E File Offset: 0x0001BE9E
		public bool TmpWalkable
		{
			get
			{
				return (this.gridFlags & 512) > 0;
			}
			set
			{
				this.gridFlags = (ushort)(((int)this.gridFlags & -513) | (value ? 512 : 0));
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000527 RID: 1319
		public abstract bool HasConnectionsToAllEightNeighbours { get; }

		// Token: 0x06000528 RID: 1320 RVA: 0x0001DCC0 File Offset: 0x0001BEC0
		public override float SurfaceArea()
		{
			GridGraph gridGraph = GridNode.GetGridGraph(base.GraphIndex);
			return gridGraph.nodeSize * gridGraph.nodeSize;
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0001DCE8 File Offset: 0x0001BEE8
		public override Vector3 RandomPointOnSurface()
		{
			GridGraph gridGraph = GridNode.GetGridGraph(base.GraphIndex);
			Vector3 vector = gridGraph.transform.InverseTransform((Vector3)this.position);
			return gridGraph.transform.Transform(vector + new Vector3(global::UnityEngine.Random.value - 0.5f, 0f, global::UnityEngine.Random.value - 0.5f));
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0001DD48 File Offset: 0x0001BF48
		public override int GetGizmoHashCode()
		{
			int num = base.GetGizmoHashCode();
			if (this.connections != null)
			{
				for (int i = 0; i < this.connections.Length; i++)
				{
					num ^= 17 * this.connections[i].GetHashCode();
				}
			}
			return num ^ (int)(109 * this.gridFlags);
		}

		// Token: 0x0600052B RID: 1323
		public abstract GridNodeBase GetNeighbourAlongDirection(int direction);

		// Token: 0x0600052C RID: 1324 RVA: 0x0001DDA4 File Offset: 0x0001BFA4
		public override bool ContainsConnection(GraphNode node)
		{
			if (this.connections != null)
			{
				for (int i = 0; i < this.connections.Length; i++)
				{
					if (this.connections[i].node == node)
					{
						return true;
					}
				}
			}
			for (int j = 0; j < 8; j++)
			{
				if (node == this.GetNeighbourAlongDirection(j))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0001DDFC File Offset: 0x0001BFFC
		public void ClearCustomConnections(bool alsoReverse)
		{
			if (this.connections != null)
			{
				for (int i = 0; i < this.connections.Length; i++)
				{
					this.connections[i].node.RemoveConnection(this);
				}
			}
			this.connections = null;
			AstarPath.active.hierarchicalGraph.AddDirtyNode(this);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0001DE52 File Offset: 0x0001C052
		public override void ClearConnections(bool alsoReverse)
		{
			this.ClearCustomConnections(alsoReverse);
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0001DE5C File Offset: 0x0001C05C
		public override void GetConnections(Action<GraphNode> action)
		{
			if (this.connections != null)
			{
				for (int i = 0; i < this.connections.Length; i++)
				{
					action(this.connections[i].node);
				}
			}
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0001DE9C File Offset: 0x0001C09C
		public override void UpdateRecursiveG(Path path, PathNode pathNode, PathHandler handler)
		{
			ushort pathID = handler.PathID;
			if (this.connections != null)
			{
				for (int i = 0; i < this.connections.Length; i++)
				{
					GraphNode node = this.connections[i].node;
					PathNode pathNode2 = handler.GetPathNode(node);
					if (pathNode2.parent == pathNode && pathNode2.pathID == pathID)
					{
						node.UpdateRecursiveG(path, pathNode2, handler);
					}
				}
			}
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0001DF00 File Offset: 0x0001C100
		public override void Open(Path path, PathNode pathNode, PathHandler handler)
		{
			ushort pathID = handler.PathID;
			if (this.connections != null)
			{
				for (int i = 0; i < this.connections.Length; i++)
				{
					GraphNode node = this.connections[i].node;
					if (path.CanTraverse(node))
					{
						PathNode pathNode2 = handler.GetPathNode(node);
						uint cost = this.connections[i].cost;
						if (pathNode2.pathID != pathID)
						{
							pathNode2.parent = pathNode;
							pathNode2.pathID = pathID;
							pathNode2.cost = cost;
							pathNode2.H = path.CalculateHScore(node);
							pathNode2.UpdateG(path);
							handler.heap.Add(pathNode2);
						}
						else if (pathNode.G + cost + path.GetTraversalCost(node) < pathNode2.G)
						{
							pathNode2.cost = cost;
							pathNode2.parent = pathNode;
							node.UpdateRecursiveG(path, pathNode2, handler);
						}
					}
				}
			}
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0001DFE4 File Offset: 0x0001C1E4
		public override void AddConnection(GraphNode node, uint cost)
		{
			if (node == null)
			{
				throw new ArgumentNullException();
			}
			if (this.connections != null)
			{
				for (int i = 0; i < this.connections.Length; i++)
				{
					if (this.connections[i].node == node)
					{
						this.connections[i].cost = cost;
						return;
					}
				}
			}
			int num = ((this.connections != null) ? this.connections.Length : 0);
			Connection[] array = new Connection[num + 1];
			for (int j = 0; j < num; j++)
			{
				array[j] = this.connections[j];
			}
			array[num] = new Connection(node, cost, byte.MaxValue);
			this.connections = array;
			AstarPath.active.hierarchicalGraph.AddDirtyNode(this);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0001E0A4 File Offset: 0x0001C2A4
		public override void RemoveConnection(GraphNode node)
		{
			if (this.connections == null)
			{
				return;
			}
			for (int i = 0; i < this.connections.Length; i++)
			{
				if (this.connections[i].node == node)
				{
					int num = this.connections.Length;
					Connection[] array = new Connection[num - 1];
					for (int j = 0; j < i; j++)
					{
						array[j] = this.connections[j];
					}
					for (int k = i + 1; k < num; k++)
					{
						array[k - 1] = this.connections[k];
					}
					this.connections = array;
					AstarPath.active.hierarchicalGraph.AddDirtyNode(this);
					return;
				}
			}
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0001E15C File Offset: 0x0001C35C
		public override void SerializeReferences(GraphSerializationContext ctx)
		{
			if (this.connections == null)
			{
				ctx.writer.Write(-1);
				return;
			}
			ctx.writer.Write(this.connections.Length);
			for (int i = 0; i < this.connections.Length; i++)
			{
				ctx.SerializeNodeReference(this.connections[i].node);
				ctx.writer.Write(this.connections[i].cost);
			}
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0001E1D8 File Offset: 0x0001C3D8
		public override void DeserializeReferences(GraphSerializationContext ctx)
		{
			if (ctx.meta.version < AstarSerializer.V3_8_3)
			{
				return;
			}
			int num = ctx.reader.ReadInt32();
			if (num == -1)
			{
				this.connections = null;
				return;
			}
			this.connections = new Connection[num];
			for (int i = 0; i < num; i++)
			{
				this.connections[i] = new Connection(ctx.DeserializeNodeReference(), ctx.reader.ReadUInt32(), byte.MaxValue);
			}
		}

		// Token: 0x040002FC RID: 764
		private const int GridFlagsWalkableErosionOffset = 8;

		// Token: 0x040002FD RID: 765
		private const int GridFlagsWalkableErosionMask = 256;

		// Token: 0x040002FE RID: 766
		private const int GridFlagsWalkableTmpOffset = 9;

		// Token: 0x040002FF RID: 767
		private const int GridFlagsWalkableTmpMask = 512;

		// Token: 0x04000300 RID: 768
		protected const int NodeInGridIndexLayerOffset = 24;

		// Token: 0x04000301 RID: 769
		protected const int NodeInGridIndexMask = 16777215;

		// Token: 0x04000302 RID: 770
		protected int nodeInGridIndex;

		// Token: 0x04000303 RID: 771
		protected ushort gridFlags;

		// Token: 0x04000304 RID: 772
		public Connection[] connections;
	}
}
