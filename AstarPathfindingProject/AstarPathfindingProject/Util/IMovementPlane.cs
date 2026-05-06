using System;
using UnityEngine;

namespace Pathfinding.Util
{
	// Token: 0x020000BE RID: 190
	public interface IMovementPlane
	{
		// Token: 0x06000822 RID: 2082
		Vector2 ToPlane(Vector3 p);

		// Token: 0x06000823 RID: 2083
		Vector2 ToPlane(Vector3 p, out float elevation);

		// Token: 0x06000824 RID: 2084
		Vector3 ToWorld(Vector2 p, float elevation = 0f);
	}
}
