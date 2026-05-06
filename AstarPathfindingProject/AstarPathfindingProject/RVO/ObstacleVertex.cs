using System;
using UnityEngine;

namespace Pathfinding.RVO
{
	// Token: 0x020000C9 RID: 201
	public class ObstacleVertex
	{
		// Token: 0x04000500 RID: 1280
		public bool ignore;

		// Token: 0x04000501 RID: 1281
		public Vector3 position;

		// Token: 0x04000502 RID: 1282
		public Vector2 dir;

		// Token: 0x04000503 RID: 1283
		public float height;

		// Token: 0x04000504 RID: 1284
		public RVOLayer layer = RVOLayer.DefaultObstacle;

		// Token: 0x04000505 RID: 1285
		public ObstacleVertex next;

		// Token: 0x04000506 RID: 1286
		public ObstacleVertex prev;
	}
}
