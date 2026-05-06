using System;

namespace Pathfinding
{
	// Token: 0x02000086 RID: 134
	public class EndingConditionDistance : PathEndingCondition
	{
		// Token: 0x06000695 RID: 1685 RVA: 0x0002858D File Offset: 0x0002678D
		public EndingConditionDistance(Path p, int maxGScore)
			: base(p)
		{
			this.maxGScore = maxGScore;
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x000285A5 File Offset: 0x000267A5
		public override bool TargetFound(PathNode node)
		{
			return (ulong)node.G >= (ulong)((long)this.maxGScore);
		}

		// Token: 0x040003E2 RID: 994
		public int maxGScore = 100;
	}
}
