using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000090 RID: 144
	public class EndingConditionProximity : ABPathEndingCondition
	{
		// Token: 0x060006DB RID: 1755 RVA: 0x0002A12A File Offset: 0x0002832A
		public EndingConditionProximity(ABPath p, float maxDistance)
			: base(p)
		{
			this.maxDistance = maxDistance;
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0002A148 File Offset: 0x00028348
		public override bool TargetFound(PathNode node)
		{
			return ((Vector3)node.node.position - this.abPath.originalEndPoint).sqrMagnitude <= this.maxDistance * this.maxDistance;
		}

		// Token: 0x04000403 RID: 1027
		public float maxDistance = 10f;
	}
}
