using System;
using UnityEngine;

namespace Pathfinding.Util
{
	// Token: 0x020000BF RID: 191
	public interface ITransform
	{
		// Token: 0x06000825 RID: 2085
		Vector3 Transform(Vector3 position);

		// Token: 0x06000826 RID: 2086
		Vector3 InverseTransform(Vector3 position);
	}
}
