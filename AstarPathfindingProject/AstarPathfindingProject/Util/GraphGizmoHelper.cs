using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding.Util
{
	// Token: 0x020000C7 RID: 199
	public class GraphGizmoHelper : IAstarPooledObject, IDisposable
	{
		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x00039293 File Offset: 0x00037493
		// (set) Token: 0x06000872 RID: 2162 RVA: 0x0003929B File Offset: 0x0003749B
		public RetainedGizmos.Hasher hasher { get; private set; }

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x000392A4 File Offset: 0x000374A4
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x000392AC File Offset: 0x000374AC
		public RetainedGizmos.Builder builder { get; private set; }

		// Token: 0x06000875 RID: 2165 RVA: 0x000392B5 File Offset: 0x000374B5
		public GraphGizmoHelper()
		{
			this.drawConnection = new Action<GraphNode>(this.DrawConnection);
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x000392D0 File Offset: 0x000374D0
		public void Init(AstarPath active, RetainedGizmos.Hasher hasher, RetainedGizmos gizmos)
		{
			if (active != null)
			{
				this.debugData = active.debugPathData;
				this.debugPathID = active.debugPathID;
				this.debugMode = active.debugMode;
				this.debugFloor = active.debugFloor;
				this.debugRoof = active.debugRoof;
				this.showSearchTree = active.showSearchTree && this.debugData != null;
			}
			this.gizmos = gizmos;
			this.hasher = hasher;
			this.builder = ObjectPool<RetainedGizmos.Builder>.Claim();
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x00039358 File Offset: 0x00037558
		public void OnEnterPool()
		{
			RetainedGizmos.Builder builder = this.builder;
			ObjectPool<RetainedGizmos.Builder>.Release(ref builder);
			this.builder = null;
			this.debugData = null;
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x00039384 File Offset: 0x00037584
		public void DrawConnections(GraphNode node)
		{
			if (this.showSearchTree)
			{
				if (GraphGizmoHelper.InSearchTree(node, this.debugData, this.debugPathID) && this.debugData.GetPathNode(node).parent != null)
				{
					this.builder.DrawLine((Vector3)node.position, (Vector3)this.debugData.GetPathNode(node).parent.node.position, this.NodeColor(node));
					return;
				}
			}
			else
			{
				this.drawConnectionColor = this.NodeColor(node);
				this.drawConnectionStart = (Vector3)node.position;
				node.GetConnections(this.drawConnection);
			}
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x00039428 File Offset: 0x00037628
		private void DrawConnection(GraphNode other)
		{
			this.builder.DrawLine(this.drawConnectionStart, Vector3.Lerp((Vector3)other.position, this.drawConnectionStart, 0.5f), this.drawConnectionColor);
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0003945C File Offset: 0x0003765C
		public Color NodeColor(GraphNode node)
		{
			if (this.showSearchTree && !GraphGizmoHelper.InSearchTree(node, this.debugData, this.debugPathID))
			{
				return Color.clear;
			}
			Color color;
			if (node.Walkable)
			{
				switch (this.debugMode)
				{
				case GraphDebugMode.SolidColor:
					return AstarColor.SolidColor;
				case GraphDebugMode.Penalty:
					return Color.Lerp(AstarColor.ConnectionLowLerp, AstarColor.ConnectionHighLerp, (node.Penalty - this.debugFloor) / (this.debugRoof - this.debugFloor));
				case GraphDebugMode.Areas:
					return AstarColor.GetAreaColor(node.Area);
				case GraphDebugMode.Tags:
					return AstarColor.GetTagColor(node.Tag);
				case GraphDebugMode.HierarchicalNode:
					return AstarColor.GetTagColor((uint)node.HierarchicalNodeIndex);
				}
				if (this.debugData == null)
				{
					color = AstarColor.SolidColor;
				}
				else
				{
					PathNode pathNode = this.debugData.GetPathNode(node);
					float num;
					if (this.debugMode == GraphDebugMode.G)
					{
						num = pathNode.G;
					}
					else if (this.debugMode == GraphDebugMode.H)
					{
						num = pathNode.H;
					}
					else
					{
						num = pathNode.F;
					}
					color = Color.Lerp(AstarColor.ConnectionLowLerp, AstarColor.ConnectionHighLerp, (num - this.debugFloor) / (this.debugRoof - this.debugFloor));
				}
			}
			else
			{
				color = AstarColor.UnwalkableNode;
			}
			return color;
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x000395AF File Offset: 0x000377AF
		public static bool InSearchTree(GraphNode node, PathHandler handler, ushort pathID)
		{
			return handler.GetPathNode(node).pathID == pathID;
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x000395C0 File Offset: 0x000377C0
		public void DrawWireTriangle(Vector3 a, Vector3 b, Vector3 c, Color color)
		{
			this.builder.DrawLine(a, b, color);
			this.builder.DrawLine(b, c, color);
			this.builder.DrawLine(c, a, color);
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x000395F0 File Offset: 0x000377F0
		public void DrawTriangles(Vector3[] vertices, Color[] colors, int numTriangles)
		{
			List<int> list = ListPool<int>.Claim(numTriangles);
			for (int i = 0; i < numTriangles * 3; i++)
			{
				list.Add(i);
			}
			this.builder.DrawMesh(this.gizmos, vertices, list, colors);
			ListPool<int>.Release(ref list);
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x00039634 File Offset: 0x00037834
		public void DrawWireTriangles(Vector3[] vertices, Color[] colors, int numTriangles)
		{
			for (int i = 0; i < numTriangles; i++)
			{
				this.DrawWireTriangle(vertices[i * 3], vertices[i * 3 + 1], vertices[i * 3 + 2], colors[i * 3]);
			}
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0003967B File Offset: 0x0003787B
		public void Submit()
		{
			this.builder.Submit(this.gizmos, this.hasher);
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x00039694 File Offset: 0x00037894
		void IDisposable.Dispose()
		{
			GraphGizmoHelper graphGizmoHelper = this;
			this.Submit();
			ObjectPool<GraphGizmoHelper>.Release(ref graphGizmoHelper);
		}

		// Token: 0x040004EF RID: 1263
		private RetainedGizmos gizmos;

		// Token: 0x040004F0 RID: 1264
		private PathHandler debugData;

		// Token: 0x040004F1 RID: 1265
		private ushort debugPathID;

		// Token: 0x040004F2 RID: 1266
		private GraphDebugMode debugMode;

		// Token: 0x040004F3 RID: 1267
		private bool showSearchTree;

		// Token: 0x040004F4 RID: 1268
		private float debugFloor;

		// Token: 0x040004F5 RID: 1269
		private float debugRoof;

		// Token: 0x040004F7 RID: 1271
		private Vector3 drawConnectionStart;

		// Token: 0x040004F8 RID: 1272
		private Color drawConnectionColor;

		// Token: 0x040004F9 RID: 1273
		private readonly Action<GraphNode> drawConnection;
	}
}
