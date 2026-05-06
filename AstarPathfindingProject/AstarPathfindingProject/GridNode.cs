using System;
using System.Collections.Generic;
using Pathfinding.Serialization;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000060 RID: 96
	public class GridNode : GridNodeBase
	{
		// Token: 0x06000506 RID: 1286 RVA: 0x0001D4CC File Offset: 0x0001B6CC
		public GridNode(AstarPath astar)
			: base(astar)
		{
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0001D4D5 File Offset: 0x0001B6D5
		public static GridGraph GetGridGraph(uint graphIndex)
		{
			return GridNode._gridGraphs[(int)graphIndex];
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x0001D4E0 File Offset: 0x0001B6E0
		public static void SetGridGraph(int graphIndex, GridGraph graph)
		{
			if (GridNode._gridGraphs.Length <= graphIndex)
			{
				GridGraph[] array = new GridGraph[graphIndex + 1];
				for (int i = 0; i < GridNode._gridGraphs.Length; i++)
				{
					array[i] = GridNode._gridGraphs[i];
				}
				GridNode._gridGraphs = array;
			}
			GridNode._gridGraphs[graphIndex] = graph;
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0001D52A File Offset: 0x0001B72A
		public static void ClearGridGraph(int graphIndex, GridGraph graph)
		{
			if (graphIndex < GridNode._gridGraphs.Length && GridNode._gridGraphs[graphIndex] == graph)
			{
				GridNode._gridGraphs[graphIndex] = null;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x0001D548 File Offset: 0x0001B748
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x0001D550 File Offset: 0x0001B750
		internal ushort InternalGridFlags
		{
			get
			{
				return this.gridFlags;
			}
			set
			{
				this.gridFlags = value;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x0001D559 File Offset: 0x0001B759
		public override bool HasConnectionsToAllEightNeighbours
		{
			get
			{
				return (this.InternalGridFlags & 255) == 255;
			}
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0001D56E File Offset: 0x0001B76E
		public bool HasConnectionInDirection(int dir)
		{
			return ((this.gridFlags >> dir) & 1) != 0;
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0001D580 File Offset: 0x0001B780
		[Obsolete("Use HasConnectionInDirection")]
		public bool GetConnectionInternal(int dir)
		{
			return this.HasConnectionInDirection(dir);
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0001D589 File Offset: 0x0001B789
		public void SetConnectionInternal(int dir, bool value)
		{
			this.gridFlags = (ushort)(((int)this.gridFlags & ~(1 << dir)) | ((value ? 1 : 0) << (dir & 31)));
			AstarPath.active.hierarchicalGraph.AddDirtyNode(this);
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0001D5BD File Offset: 0x0001B7BD
		public void SetAllConnectionInternal(int connections)
		{
			this.gridFlags = (ushort)(((int)this.gridFlags & -256) | connections);
			AstarPath.active.hierarchicalGraph.AddDirtyNode(this);
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0001D5E4 File Offset: 0x0001B7E4
		public void ResetConnectionsInternal()
		{
			this.gridFlags = (ushort)((int)this.gridFlags & -256);
			AstarPath.active.hierarchicalGraph.AddDirtyNode(this);
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x0001D609 File Offset: 0x0001B809
		// (set) Token: 0x06000513 RID: 1299 RVA: 0x0001D61A File Offset: 0x0001B81A
		public bool EdgeNode
		{
			get
			{
				return (this.gridFlags & 1024) > 0;
			}
			set
			{
				this.gridFlags = (ushort)(((int)this.gridFlags & -1025) | (value ? 1024 : 0));
			}
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0001D63C File Offset: 0x0001B83C
		public override GridNodeBase GetNeighbourAlongDirection(int direction)
		{
			if (this.HasConnectionInDirection(direction))
			{
				GridGraph gridGraph = GridNode.GetGridGraph(base.GraphIndex);
				return gridGraph.nodes[base.NodeInGridIndex + gridGraph.neighbourOffsets[direction]];
			}
			return null;
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0001D678 File Offset: 0x0001B878
		public override void ClearConnections(bool alsoReverse)
		{
			if (alsoReverse)
			{
				for (int i = 0; i < 8; i++)
				{
					GridNode gridNode = this.GetNeighbourAlongDirection(i) as GridNode;
					if (gridNode != null)
					{
						gridNode.SetConnectionInternal((i < 4) ? ((i + 2) % 4) : ((i - 2) % 4 + 4), false);
					}
				}
			}
			this.ResetConnectionsInternal();
			base.ClearConnections(alsoReverse);
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0001D6CC File Offset: 0x0001B8CC
		public override void GetConnections(Action<GraphNode> action)
		{
			GridGraph gridGraph = GridNode.GetGridGraph(base.GraphIndex);
			int[] neighbourOffsets = gridGraph.neighbourOffsets;
			GridNode[] nodes = gridGraph.nodes;
			for (int i = 0; i < 8; i++)
			{
				if (this.HasConnectionInDirection(i))
				{
					GridNode gridNode = nodes[base.NodeInGridIndex + neighbourOffsets[i]];
					if (gridNode != null)
					{
						action(gridNode);
					}
				}
			}
			base.GetConnections(action);
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0001D724 File Offset: 0x0001B924
		public override Vector3 ClosestPointOnNode(Vector3 p)
		{
			GridGraph gridGraph = GridNode.GetGridGraph(base.GraphIndex);
			p = gridGraph.transform.InverseTransform(p);
			int num = base.NodeInGridIndex % gridGraph.width;
			int num2 = base.NodeInGridIndex / gridGraph.width;
			float y = gridGraph.transform.InverseTransform((Vector3)this.position).y;
			Vector3 vector = new Vector3(Mathf.Clamp(p.x, (float)num, (float)num + 1f), y, Mathf.Clamp(p.z, (float)num2, (float)num2 + 1f));
			return gridGraph.transform.Transform(vector);
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0001D7C4 File Offset: 0x0001B9C4
		public override bool GetPortal(GraphNode other, List<Vector3> left, List<Vector3> right, bool backwards)
		{
			if (backwards)
			{
				return true;
			}
			GridGraph gridGraph = GridNode.GetGridGraph(base.GraphIndex);
			int[] neighbourOffsets = gridGraph.neighbourOffsets;
			GridNode[] nodes = gridGraph.nodes;
			for (int i = 0; i < 4; i++)
			{
				if (this.HasConnectionInDirection(i) && other == nodes[base.NodeInGridIndex + neighbourOffsets[i]])
				{
					Vector3 vector = (Vector3)(this.position + other.position) * 0.5f;
					Vector3 vector2 = Vector3.Cross(gridGraph.collision.up, (Vector3)(other.position - this.position));
					vector2.Normalize();
					vector2 *= gridGraph.nodeSize * 0.5f;
					left.Add(vector - vector2);
					right.Add(vector + vector2);
					return true;
				}
			}
			for (int j = 4; j < 8; j++)
			{
				if (this.HasConnectionInDirection(j) && other == nodes[base.NodeInGridIndex + neighbourOffsets[j]])
				{
					bool flag = false;
					bool flag2 = false;
					if (this.HasConnectionInDirection(j - 4))
					{
						GridNode gridNode = nodes[base.NodeInGridIndex + neighbourOffsets[j - 4]];
						if (gridNode.Walkable && gridNode.HasConnectionInDirection((j - 4 + 1) % 4))
						{
							flag = true;
						}
					}
					if (this.HasConnectionInDirection((j - 4 + 1) % 4))
					{
						GridNode gridNode2 = nodes[base.NodeInGridIndex + neighbourOffsets[(j - 4 + 1) % 4]];
						if (gridNode2.Walkable && gridNode2.HasConnectionInDirection(j - 4))
						{
							flag2 = true;
						}
					}
					Vector3 vector3 = (Vector3)(this.position + other.position) * 0.5f;
					Vector3 vector4 = Vector3.Cross(gridGraph.collision.up, (Vector3)(other.position - this.position));
					vector4.Normalize();
					vector4 *= gridGraph.nodeSize * 1.4142f;
					left.Add(vector3 - (flag2 ? vector4 : Vector3.zero));
					right.Add(vector3 + (flag ? vector4 : Vector3.zero));
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0001D9F8 File Offset: 0x0001BBF8
		public override void UpdateRecursiveG(Path path, PathNode pathNode, PathHandler handler)
		{
			GridGraph gridGraph = GridNode.GetGridGraph(base.GraphIndex);
			int[] neighbourOffsets = gridGraph.neighbourOffsets;
			GridNode[] nodes = gridGraph.nodes;
			pathNode.UpdateG(path);
			handler.heap.Add(pathNode);
			ushort pathID = handler.PathID;
			int nodeInGridIndex = base.NodeInGridIndex;
			for (int i = 0; i < 8; i++)
			{
				if (this.HasConnectionInDirection(i))
				{
					GridNode gridNode = nodes[nodeInGridIndex + neighbourOffsets[i]];
					PathNode pathNode2 = handler.GetPathNode(gridNode);
					if (pathNode2.parent == pathNode && pathNode2.pathID == pathID)
					{
						gridNode.UpdateRecursiveG(path, pathNode2, handler);
					}
				}
			}
			base.UpdateRecursiveG(path, pathNode, handler);
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0001DA94 File Offset: 0x0001BC94
		public override void Open(Path path, PathNode pathNode, PathHandler handler)
		{
			GridGraph gridGraph = GridNode.GetGridGraph(base.GraphIndex);
			ushort pathID = handler.PathID;
			int[] neighbourOffsets = gridGraph.neighbourOffsets;
			uint[] neighbourCosts = gridGraph.neighbourCosts;
			GridNode[] nodes = gridGraph.nodes;
			int nodeInGridIndex = base.NodeInGridIndex;
			for (int i = 0; i < 8; i++)
			{
				if (this.HasConnectionInDirection(i))
				{
					GridNode gridNode = nodes[nodeInGridIndex + neighbourOffsets[i]];
					if (path.CanTraverse(gridNode))
					{
						PathNode pathNode2 = handler.GetPathNode(gridNode);
						uint num = neighbourCosts[i];
						if (pathNode2.pathID != pathID)
						{
							pathNode2.parent = pathNode;
							pathNode2.pathID = pathID;
							pathNode2.cost = num;
							pathNode2.H = path.CalculateHScore(gridNode);
							pathNode2.UpdateG(path);
							handler.heap.Add(pathNode2);
						}
						else if (pathNode.G + num + path.GetTraversalCost(gridNode) < pathNode2.G)
						{
							pathNode2.cost = num;
							pathNode2.parent = pathNode;
							gridNode.UpdateRecursiveG(path, pathNode2, handler);
						}
					}
				}
			}
			base.Open(path, pathNode, handler);
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0001DBA3 File Offset: 0x0001BDA3
		public override void SerializeNode(GraphSerializationContext ctx)
		{
			base.SerializeNode(ctx);
			ctx.SerializeInt3(this.position);
			ctx.writer.Write(this.gridFlags);
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0001DBC9 File Offset: 0x0001BDC9
		public override void DeserializeNode(GraphSerializationContext ctx)
		{
			base.DeserializeNode(ctx);
			this.position = ctx.DeserializeInt3();
			this.gridFlags = ctx.reader.ReadUInt16();
		}

		// Token: 0x040002F6 RID: 758
		private static GridGraph[] _gridGraphs = new GridGraph[0];

		// Token: 0x040002F7 RID: 759
		private const int GridFlagsConnectionOffset = 0;

		// Token: 0x040002F8 RID: 760
		private const int GridFlagsConnectionBit0 = 1;

		// Token: 0x040002F9 RID: 761
		private const int GridFlagsConnectionMask = 255;

		// Token: 0x040002FA RID: 762
		private const int GridFlagsEdgeNodeOffset = 10;

		// Token: 0x040002FB RID: 763
		private const int GridFlagsEdgeNodeMask = 1024;
	}
}
