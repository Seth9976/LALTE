using System;
using Pathfinding.Serialization;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200004C RID: 76
	public abstract class MeshNode : GraphNode
	{
		// Token: 0x06000389 RID: 905 RVA: 0x00013526 File Offset: 0x00011726
		protected MeshNode(AstarPath astar)
			: base(astar)
		{
		}

		// Token: 0x0600038A RID: 906
		public abstract Int3 GetVertex(int i);

		// Token: 0x0600038B RID: 907
		public abstract int GetVertexCount();

		// Token: 0x0600038C RID: 908
		public abstract Vector3 ClosestPointOnNodeXZ(Vector3 p);

		// Token: 0x0600038D RID: 909 RVA: 0x00013530 File Offset: 0x00011730
		public override void ClearConnections(bool alsoReverse)
		{
			if (alsoReverse && this.connections != null)
			{
				for (int i = 0; i < this.connections.Length; i++)
				{
					if (this.connections[i].node != null)
					{
						this.connections[i].node.RemoveConnection(this);
					}
				}
			}
			ArrayPool<Connection>.Release(ref this.connections, true);
			AstarPath.active.hierarchicalGraph.AddDirtyNode(this);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x000135A4 File Offset: 0x000117A4
		public override void GetConnections(Action<GraphNode> action)
		{
			if (this.connections == null)
			{
				return;
			}
			for (int i = 0; i < this.connections.Length; i++)
			{
				action(this.connections[i].node);
			}
		}

		// Token: 0x0600038F RID: 911 RVA: 0x000135E4 File Offset: 0x000117E4
		public override bool ContainsConnection(GraphNode node)
		{
			for (int i = 0; i < this.connections.Length; i++)
			{
				if (this.connections[i].node == node)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0001361C File Offset: 0x0001181C
		public override void UpdateRecursiveG(Path path, PathNode pathNode, PathHandler handler)
		{
			pathNode.UpdateG(path);
			handler.heap.Add(pathNode);
			for (int i = 0; i < this.connections.Length; i++)
			{
				GraphNode node = this.connections[i].node;
				PathNode pathNode2 = handler.GetPathNode(node);
				if (pathNode2.parent == pathNode && pathNode2.pathID == handler.PathID)
				{
					node.UpdateRecursiveG(path, pathNode2, handler);
				}
			}
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00013689 File Offset: 0x00011889
		public override void AddConnection(GraphNode node, uint cost)
		{
			this.AddConnection(node, cost, -1);
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00013694 File Offset: 0x00011894
		public void AddConnection(GraphNode node, uint cost, int shapeEdge)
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
						this.connections[i].shapeEdge = ((shapeEdge >= 0) ? ((byte)shapeEdge) : this.connections[i].shapeEdge);
						return;
					}
				}
			}
			int num = ((this.connections != null) ? this.connections.Length : 0);
			Connection[] array = ArrayPool<Connection>.ClaimWithExactLength(num + 1);
			for (int j = 0; j < num; j++)
			{
				array[j] = this.connections[j];
			}
			array[num] = new Connection(node, cost, (byte)shapeEdge);
			if (this.connections != null)
			{
				ArrayPool<Connection>.Release(ref this.connections, true);
			}
			this.connections = array;
			AstarPath.active.hierarchicalGraph.AddDirtyNode(this);
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00013790 File Offset: 0x00011990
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
					Connection[] array = ArrayPool<Connection>.ClaimWithExactLength(num - 1);
					for (int j = 0; j < i; j++)
					{
						array[j] = this.connections[j];
					}
					for (int k = i + 1; k < num; k++)
					{
						array[k - 1] = this.connections[k];
					}
					if (this.connections != null)
					{
						ArrayPool<Connection>.Release(ref this.connections, true);
					}
					this.connections = array;
					AstarPath.active.hierarchicalGraph.AddDirtyNode(this);
					return;
				}
			}
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0001385C File Offset: 0x00011A5C
		public virtual bool ContainsPoint(Int3 point)
		{
			return this.ContainsPoint((Vector3)point);
		}

		// Token: 0x06000395 RID: 917
		public abstract bool ContainsPoint(Vector3 point);

		// Token: 0x06000396 RID: 918
		public abstract bool ContainsPointInGraphSpace(Int3 point);

		// Token: 0x06000397 RID: 919 RVA: 0x0001386C File Offset: 0x00011A6C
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
			return num;
		}

		// Token: 0x06000398 RID: 920 RVA: 0x000138BC File Offset: 0x00011ABC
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
				ctx.writer.Write(this.connections[i].shapeEdge);
			}
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00013954 File Offset: 0x00011B54
		public override void DeserializeReferences(GraphSerializationContext ctx)
		{
			int num = ctx.reader.ReadInt32();
			if (num == -1)
			{
				this.connections = null;
				return;
			}
			this.connections = ArrayPool<Connection>.ClaimWithExactLength(num);
			for (int i = 0; i < num; i++)
			{
				this.connections[i] = new Connection(ctx.DeserializeNodeReference(), ctx.reader.ReadUInt32(), (ctx.meta.version < AstarSerializer.V4_1_0) ? byte.MaxValue : ctx.reader.ReadByte());
			}
		}

		// Token: 0x04000244 RID: 580
		public Connection[] connections;
	}
}
