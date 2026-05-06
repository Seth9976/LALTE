using System;
using System.Collections.Generic;
using Pathfinding.Serialization;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200005B RID: 91
	public class LevelGridNode : GridNodeBase
	{
		// Token: 0x060004A5 RID: 1189 RVA: 0x0001A0A8 File Offset: 0x000182A8
		public LevelGridNode(AstarPath astar)
			: base(astar)
		{
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0001A0B1 File Offset: 0x000182B1
		public static LayerGridGraph GetGridGraph(uint graphIndex)
		{
			return LevelGridNode._gridGraphs[(int)graphIndex];
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0001A0BC File Offset: 0x000182BC
		public static void SetGridGraph(int graphIndex, LayerGridGraph graph)
		{
			GridNode.SetGridGraph(graphIndex, graph);
			if (LevelGridNode._gridGraphs.Length <= graphIndex)
			{
				LayerGridGraph[] array = new LayerGridGraph[graphIndex + 1];
				for (int i = 0; i < LevelGridNode._gridGraphs.Length; i++)
				{
					array[i] = LevelGridNode._gridGraphs[i];
				}
				LevelGridNode._gridGraphs = array;
			}
			LevelGridNode._gridGraphs[graphIndex] = graph;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0001A10D File Offset: 0x0001830D
		public void ResetAllGridConnections()
		{
			this.gridConnections = ulong.MaxValue;
			AstarPath.active.hierarchicalGraph.AddDirtyNode(this);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0001A127 File Offset: 0x00018327
		public bool HasAnyGridConnections()
		{
			return this.gridConnections != ulong.MaxValue;
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x0001A136 File Offset: 0x00018336
		public override bool HasConnectionsToAllEightNeighbours
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x0001A139 File Offset: 0x00018339
		// (set) Token: 0x060004AC RID: 1196 RVA: 0x0001A144 File Offset: 0x00018344
		public int LayerCoordinateInGrid
		{
			get
			{
				return this.nodeInGridIndex >> 24;
			}
			set
			{
				this.nodeInGridIndex = (this.nodeInGridIndex & 16777215) | (value << 24);
			}
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0001A15D File Offset: 0x0001835D
		public void SetPosition(Int3 position)
		{
			this.position = position;
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0001A166 File Offset: 0x00018366
		public override int GetGizmoHashCode()
		{
			return base.GetGizmoHashCode() ^ (int)(805306457UL * this.gridConnections);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x0001A180 File Offset: 0x00018380
		public override GridNodeBase GetNeighbourAlongDirection(int direction)
		{
			if (this.GetConnection(direction))
			{
				LayerGridGraph gridGraph = LevelGridNode.GetGridGraph(base.GraphIndex);
				return gridGraph.nodes[base.NodeInGridIndex + gridGraph.neighbourOffsets[direction] + gridGraph.lastScannedWidth * gridGraph.lastScannedDepth * this.GetConnectionValue(direction)];
			}
			return null;
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0001A1D0 File Offset: 0x000183D0
		public override void ClearConnections(bool alsoReverse)
		{
			if (alsoReverse)
			{
				LayerGridGraph gridGraph = LevelGridNode.GetGridGraph(base.GraphIndex);
				int[] neighbourOffsets = gridGraph.neighbourOffsets;
				LevelGridNode[] nodes = gridGraph.nodes;
				for (int i = 0; i < 4; i++)
				{
					int connectionValue = this.GetConnectionValue(i);
					if (connectionValue != 255)
					{
						LevelGridNode levelGridNode = nodes[base.NodeInGridIndex + neighbourOffsets[i] + gridGraph.lastScannedWidth * gridGraph.lastScannedDepth * connectionValue];
						if (levelGridNode != null)
						{
							levelGridNode.SetConnectionValue((i + 2) % 4, 255);
						}
					}
				}
			}
			this.ResetAllGridConnections();
			base.ClearConnections(alsoReverse);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0001A25C File Offset: 0x0001845C
		public override void GetConnections(Action<GraphNode> action)
		{
			LayerGridGraph gridGraph = LevelGridNode.GetGridGraph(base.GraphIndex);
			int[] neighbourOffsets = gridGraph.neighbourOffsets;
			LevelGridNode[] nodes = gridGraph.nodes;
			int nodeInGridIndex = base.NodeInGridIndex;
			for (int i = 0; i < 4; i++)
			{
				int connectionValue = this.GetConnectionValue(i);
				if (connectionValue != 255)
				{
					LevelGridNode levelGridNode = nodes[nodeInGridIndex + neighbourOffsets[i] + gridGraph.lastScannedWidth * gridGraph.lastScannedDepth * connectionValue];
					if (levelGridNode != null)
					{
						action(levelGridNode);
					}
				}
			}
			base.GetConnections(action);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x0001A2DB File Offset: 0x000184DB
		public bool GetConnection(int i)
		{
			return ((this.gridConnections >> i * 8) & 255UL) != 255UL;
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0001A2FC File Offset: 0x000184FC
		public void SetConnectionValue(int dir, int value)
		{
			this.gridConnections = (this.gridConnections & ~(255UL << dir * 8)) | (ulong)((ulong)((long)value) << dir * 8);
			AstarPath.active.hierarchicalGraph.AddDirtyNode(this);
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0001A333 File Offset: 0x00018533
		public int GetConnectionValue(int dir)
		{
			return (int)((this.gridConnections >> dir * 8) & 255UL);
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x0001A34C File Offset: 0x0001854C
		public override bool GetPortal(GraphNode other, List<Vector3> left, List<Vector3> right, bool backwards)
		{
			if (backwards)
			{
				return true;
			}
			LayerGridGraph gridGraph = LevelGridNode.GetGridGraph(base.GraphIndex);
			int[] neighbourOffsets = gridGraph.neighbourOffsets;
			LevelGridNode[] nodes = gridGraph.nodes;
			int nodeInGridIndex = base.NodeInGridIndex;
			for (int i = 0; i < 4; i++)
			{
				int connectionValue = this.GetConnectionValue(i);
				if (connectionValue != 255 && other == nodes[nodeInGridIndex + neighbourOffsets[i] + gridGraph.lastScannedWidth * gridGraph.lastScannedDepth * connectionValue])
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
			return false;
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0001A454 File Offset: 0x00018654
		public override void UpdateRecursiveG(Path path, PathNode pathNode, PathHandler handler)
		{
			handler.heap.Add(pathNode);
			pathNode.UpdateG(path);
			LayerGridGraph gridGraph = LevelGridNode.GetGridGraph(base.GraphIndex);
			int[] neighbourOffsets = gridGraph.neighbourOffsets;
			LevelGridNode[] nodes = gridGraph.nodes;
			int nodeInGridIndex = base.NodeInGridIndex;
			for (int i = 0; i < 4; i++)
			{
				int connectionValue = this.GetConnectionValue(i);
				if (connectionValue != 255)
				{
					LevelGridNode levelGridNode = nodes[nodeInGridIndex + neighbourOffsets[i] + gridGraph.lastScannedWidth * gridGraph.lastScannedDepth * connectionValue];
					PathNode pathNode2 = handler.GetPathNode(levelGridNode);
					if (pathNode2 != null && pathNode2.parent == pathNode && pathNode2.pathID == handler.PathID)
					{
						levelGridNode.UpdateRecursiveG(path, pathNode2, handler);
					}
				}
			}
			base.UpdateRecursiveG(path, pathNode, handler);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0001A510 File Offset: 0x00018710
		public override void Open(Path path, PathNode pathNode, PathHandler handler)
		{
			LayerGridGraph gridGraph = LevelGridNode.GetGridGraph(base.GraphIndex);
			int[] neighbourOffsets = gridGraph.neighbourOffsets;
			uint[] neighbourCosts = gridGraph.neighbourCosts;
			LevelGridNode[] nodes = gridGraph.nodes;
			int nodeInGridIndex = base.NodeInGridIndex;
			for (int i = 0; i < 4; i++)
			{
				int connectionValue = this.GetConnectionValue(i);
				if (connectionValue != 255)
				{
					GraphNode graphNode = nodes[nodeInGridIndex + neighbourOffsets[i] + gridGraph.lastScannedWidth * gridGraph.lastScannedDepth * connectionValue];
					if (path.CanTraverse(graphNode))
					{
						PathNode pathNode2 = handler.GetPathNode(graphNode);
						if (pathNode2.pathID != handler.PathID)
						{
							pathNode2.parent = pathNode;
							pathNode2.pathID = handler.PathID;
							pathNode2.cost = neighbourCosts[i];
							pathNode2.H = path.CalculateHScore(graphNode);
							pathNode2.UpdateG(path);
							handler.heap.Add(pathNode2);
						}
						else
						{
							uint num = neighbourCosts[i];
							if (pathNode.G + num + path.GetTraversalCost(graphNode) < pathNode2.G)
							{
								pathNode2.cost = num;
								pathNode2.parent = pathNode;
								graphNode.UpdateRecursiveG(path, pathNode2, handler);
							}
						}
					}
				}
			}
			base.Open(path, pathNode, handler);
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0001A640 File Offset: 0x00018840
		public override Vector3 ClosestPointOnNode(Vector3 p)
		{
			LayerGridGraph gridGraph = LevelGridNode.GetGridGraph(base.GraphIndex);
			p = gridGraph.transform.InverseTransform(p);
			int xcoordinateInGrid = base.XCoordinateInGrid;
			int zcoordinateInGrid = base.ZCoordinateInGrid;
			float y = gridGraph.transform.InverseTransform((Vector3)this.position).y;
			Vector3 vector = new Vector3(Mathf.Clamp(p.x, (float)xcoordinateInGrid, (float)xcoordinateInGrid + 1f), y, Mathf.Clamp(p.z, (float)zcoordinateInGrid, (float)zcoordinateInGrid + 1f));
			return gridGraph.transform.Transform(vector);
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0001A6CD File Offset: 0x000188CD
		public override void SerializeNode(GraphSerializationContext ctx)
		{
			base.SerializeNode(ctx);
			ctx.SerializeInt3(this.position);
			ctx.writer.Write(this.gridFlags);
			ctx.writer.Write(this.gridConnections);
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0001A704 File Offset: 0x00018904
		public override void DeserializeNode(GraphSerializationContext ctx)
		{
			base.DeserializeNode(ctx);
			this.position = ctx.DeserializeInt3();
			this.gridFlags = ctx.reader.ReadUInt16();
			if (ctx.meta.version < AstarSerializer.V3_9_0)
			{
				this.gridConnections = (ulong)ctx.reader.ReadUInt32() | 18446744069414584320UL;
				return;
			}
			this.gridConnections = ctx.reader.ReadUInt64();
		}

		// Token: 0x040002D1 RID: 721
		private static LayerGridGraph[] _gridGraphs = new LayerGridGraph[0];

		// Token: 0x040002D2 RID: 722
		public ulong gridConnections;

		// Token: 0x040002D3 RID: 723
		protected static LayerGridGraph[] gridGraphs;

		// Token: 0x040002D4 RID: 724
		public const int NoConnection = 255;

		// Token: 0x040002D5 RID: 725
		public const int ConnectionMask = 255;

		// Token: 0x040002D6 RID: 726
		private const int ConnectionStride = 8;

		// Token: 0x040002D7 RID: 727
		public const int MaxLayerCount = 255;
	}
}
