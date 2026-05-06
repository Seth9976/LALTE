using System;

namespace Pathfinding
{
	// Token: 0x0200008F RID: 143
	public class ABPathEndingCondition : PathEndingCondition
	{
		// Token: 0x060006D9 RID: 1753 RVA: 0x0002A0F1 File Offset: 0x000282F1
		public ABPathEndingCondition(ABPath p)
		{
			if (p == null)
			{
				throw new ArgumentNullException("p");
			}
			this.abPath = p;
			this.path = p;
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0002A115 File Offset: 0x00028315
		public override bool TargetFound(PathNode node)
		{
			return node.node == this.abPath.endNode;
		}

		// Token: 0x04000402 RID: 1026
		protected ABPath abPath;
	}
}
