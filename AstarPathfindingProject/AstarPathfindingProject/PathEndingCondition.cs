using System;

namespace Pathfinding
{
	// Token: 0x0200008E RID: 142
	public abstract class PathEndingCondition
	{
		// Token: 0x060006D6 RID: 1750 RVA: 0x0002A0CC File Offset: 0x000282CC
		protected PathEndingCondition()
		{
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x0002A0D4 File Offset: 0x000282D4
		public PathEndingCondition(Path p)
		{
			if (p == null)
			{
				throw new ArgumentNullException("p");
			}
			this.path = p;
		}

		// Token: 0x060006D8 RID: 1752
		public abstract bool TargetFound(PathNode node);

		// Token: 0x04000401 RID: 1025
		protected Path path;
	}
}
