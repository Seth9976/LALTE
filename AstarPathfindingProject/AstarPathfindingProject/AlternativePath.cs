using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000071 RID: 113
	[AddComponentMenu("Pathfinding/Modifiers/Alternative Path")]
	[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_alternative_path.php")]
	[Serializable]
	public class AlternativePath : MonoModifier
	{
		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x00023D87 File Offset: 0x00021F87
		public override int Order
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00023D8B File Offset: 0x00021F8B
		public override void Apply(Path p)
		{
			if (this == null)
			{
				return;
			}
			this.ApplyNow(p.path);
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x00023DA3 File Offset: 0x00021FA3
		protected void OnDestroy()
		{
			this.destroyed = true;
			this.ClearOnDestroy();
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x00023DB2 File Offset: 0x00021FB2
		private void ClearOnDestroy()
		{
			this.InversePrevious();
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x00023DBC File Offset: 0x00021FBC
		private void InversePrevious()
		{
			if (this.prevNodes != null)
			{
				bool flag = false;
				for (int i = 0; i < this.prevNodes.Count; i++)
				{
					if ((ulong)this.prevNodes[i].Penalty < (ulong)((long)this.prevPenalty))
					{
						flag = true;
						this.prevNodes[i].Penalty = 0U;
					}
					else
					{
						this.prevNodes[i].Penalty = (uint)((ulong)this.prevNodes[i].Penalty - (ulong)((long)this.prevPenalty));
					}
				}
				if (flag)
				{
					Debug.LogWarning("Penalty for some nodes has been reset while the AlternativePath modifier was active (possibly because of a graph update). Some penalties might be incorrect (they may be lower than expected for the affected nodes)");
				}
			}
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x00023E58 File Offset: 0x00022058
		private void ApplyNow(List<GraphNode> nodes)
		{
			this.InversePrevious();
			this.prevNodes.Clear();
			if (this.destroyed)
			{
				return;
			}
			if (nodes != null)
			{
				for (int i = this.rnd.Next(this.randomStep); i < nodes.Count; i += this.rnd.Next(1, this.randomStep))
				{
					nodes[i].Penalty = (uint)((ulong)nodes[i].Penalty + (ulong)((long)this.penalty));
					this.prevNodes.Add(nodes[i]);
				}
			}
			this.prevPenalty = this.penalty;
		}

		// Token: 0x04000370 RID: 880
		public int penalty = 1000;

		// Token: 0x04000371 RID: 881
		public int randomStep = 10;

		// Token: 0x04000372 RID: 882
		private List<GraphNode> prevNodes = new List<GraphNode>();

		// Token: 0x04000373 RID: 883
		private int prevPenalty;

		// Token: 0x04000374 RID: 884
		private readonly global::System.Random rnd = new global::System.Random();

		// Token: 0x04000375 RID: 885
		private bool destroyed;
	}
}
