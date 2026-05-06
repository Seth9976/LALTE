using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000087 RID: 135
	public class FleePath : RandomPath
	{
		// Token: 0x06000698 RID: 1688 RVA: 0x000285C2 File Offset: 0x000267C2
		public static FleePath Construct(Vector3 start, Vector3 avoid, int searchLength, OnPathDelegate callback = null)
		{
			FleePath path = PathPool.GetPath<FleePath>();
			path.Setup(start, avoid, searchLength, callback);
			return path;
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x000285D3 File Offset: 0x000267D3
		protected void Setup(Vector3 start, Vector3 avoid, int searchLength, OnPathDelegate callback)
		{
			base.Setup(start, searchLength, callback);
			this.aim = start - (avoid - start) * 10f;
		}
	}
}
