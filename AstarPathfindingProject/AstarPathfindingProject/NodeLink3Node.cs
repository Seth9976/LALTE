using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000041 RID: 65
	public class NodeLink3Node : PointNode
	{
		// Token: 0x06000306 RID: 774 RVA: 0x0001121B File Offset: 0x0000F41B
		public NodeLink3Node(AstarPath active)
			: base(active)
		{
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00011224 File Offset: 0x0000F424
		public override bool GetPortal(GraphNode other, List<Vector3> left, List<Vector3> right, bool backwards)
		{
			if (this.connections.Length < 2)
			{
				return false;
			}
			if (this.connections.Length != 2)
			{
				throw new Exception("Invalid NodeLink3Node. Expected 2 connections, found " + this.connections.Length.ToString());
			}
			if (left != null)
			{
				left.Add(this.portalA);
				right.Add(this.portalB);
			}
			return true;
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00011288 File Offset: 0x0000F488
		public GraphNode GetOther(GraphNode a)
		{
			if (this.connections.Length < 2)
			{
				return null;
			}
			if (this.connections.Length != 2)
			{
				throw new Exception("Invalid NodeLink3Node. Expected 2 connections, found " + this.connections.Length.ToString());
			}
			if (a != this.connections[0].node)
			{
				return (this.connections[0].node as NodeLink3Node).GetOtherInternal(this);
			}
			return (this.connections[1].node as NodeLink3Node).GetOtherInternal(this);
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0001131C File Offset: 0x0000F51C
		private GraphNode GetOtherInternal(GraphNode a)
		{
			if (this.connections.Length < 2)
			{
				return null;
			}
			if (a != this.connections[0].node)
			{
				return this.connections[0].node;
			}
			return this.connections[1].node;
		}

		// Token: 0x040001F8 RID: 504
		public NodeLink3 link;

		// Token: 0x040001F9 RID: 505
		public Vector3 portalA;

		// Token: 0x040001FA RID: 506
		public Vector3 portalB;
	}
}
