using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000089 RID: 137
	public class FloodPathConstraint : NNConstraint
	{
		// Token: 0x060006A6 RID: 1702 RVA: 0x00028941 File Offset: 0x00026B41
		public FloodPathConstraint(FloodPath path)
		{
			if (path == null)
			{
				Debug.LogWarning("FloodPathConstraint should not be used with a NULL path");
			}
			this.path = path;
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0002895D File Offset: 0x00026B5D
		public override bool Suitable(GraphNode node)
		{
			return base.Suitable(node) && this.path.HasPathTo(node);
		}

		// Token: 0x040003E8 RID: 1000
		private readonly FloodPath path;
	}
}
