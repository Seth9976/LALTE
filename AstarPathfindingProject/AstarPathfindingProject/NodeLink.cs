using System;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200003F RID: 63
	[AddComponentMenu("Pathfinding/Link")]
	[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_node_link.php")]
	public class NodeLink : GraphModifier
	{
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x0001061C File Offset: 0x0000E81C
		public Transform Start
		{
			get
			{
				return base.transform;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x00010624 File Offset: 0x0000E824
		public Transform End
		{
			get
			{
				return this.end;
			}
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0001062C File Offset: 0x0000E82C
		public override void OnPostScan()
		{
			if (AstarPath.active.isScanning)
			{
				this.InternalOnPostScan();
				return;
			}
			AstarPath.active.AddWorkItem(new AstarWorkItem(delegate(bool force)
			{
				this.InternalOnPostScan();
				return true;
			}));
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0001065C File Offset: 0x0000E85C
		public void InternalOnPostScan()
		{
			this.Apply();
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00010664 File Offset: 0x0000E864
		public override void OnGraphsPostUpdate()
		{
			if (!AstarPath.active.isScanning)
			{
				AstarPath.active.AddWorkItem(new AstarWorkItem(delegate(bool force)
				{
					this.InternalOnPostScan();
					return true;
				}));
			}
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00010690 File Offset: 0x0000E890
		public virtual void Apply()
		{
			if (this.Start == null || this.End == null || AstarPath.active == null)
			{
				return;
			}
			GraphNode node = AstarPath.active.GetNearest(this.Start.position).node;
			GraphNode node2 = AstarPath.active.GetNearest(this.End.position).node;
			if (node == null || node2 == null)
			{
				return;
			}
			if (this.deleteConnection)
			{
				node.RemoveConnection(node2);
				if (!this.oneWay)
				{
					node2.RemoveConnection(node);
					return;
				}
			}
			else
			{
				uint num = (uint)Math.Round((double)((float)(node.position - node2.position).costMagnitude * this.costFactor));
				node.AddConnection(node2, num);
				if (!this.oneWay)
				{
					node2.AddConnection(node, num);
				}
			}
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00010764 File Offset: 0x0000E964
		public void OnDrawGizmos()
		{
			if (this.Start == null || this.End == null)
			{
				return;
			}
			Draw.Gizmos.Bezier(this.Start.position, this.End.position, this.deleteConnection ? Color.red : Color.green);
		}

		// Token: 0x040001E7 RID: 487
		public Transform end;

		// Token: 0x040001E8 RID: 488
		public float costFactor = 1f;

		// Token: 0x040001E9 RID: 489
		public bool oneWay;

		// Token: 0x040001EA RID: 490
		public bool deleteConnection;
	}
}
