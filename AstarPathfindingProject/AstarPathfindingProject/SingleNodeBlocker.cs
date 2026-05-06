using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000092 RID: 146
	[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_single_node_blocker.php")]
	public class SingleNodeBlocker : VersionedMonoBehaviour
	{
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x0002A2FF File Offset: 0x000284FF
		// (set) Token: 0x060006E4 RID: 1764 RVA: 0x0002A307 File Offset: 0x00028507
		public GraphNode lastBlocked { get; private set; }

		// Token: 0x060006E5 RID: 1765 RVA: 0x0002A310 File Offset: 0x00028510
		public void BlockAtCurrentPosition()
		{
			this.BlockAt(base.transform.position);
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0002A324 File Offset: 0x00028524
		public void BlockAt(Vector3 position)
		{
			this.Unblock();
			GraphNode node = AstarPath.active.GetNearest(position, NNConstraint.None).node;
			if (node != null)
			{
				this.Block(node);
			}
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0002A357 File Offset: 0x00028557
		public void Block(GraphNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			this.manager.InternalBlock(node, this);
			this.lastBlocked = node;
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x0002A37B File Offset: 0x0002857B
		public void Unblock()
		{
			if (this.lastBlocked == null || this.lastBlocked.Destroyed)
			{
				this.lastBlocked = null;
				return;
			}
			this.manager.InternalUnblock(this.lastBlocked, this);
			this.lastBlocked = null;
		}

		// Token: 0x04000406 RID: 1030
		public BlockManager manager;
	}
}
