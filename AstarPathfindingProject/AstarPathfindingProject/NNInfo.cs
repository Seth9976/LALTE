using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000014 RID: 20
	public struct NNInfo
	{
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00008487 File Offset: 0x00006687
		[Obsolete("This field has been renamed to 'position'")]
		public Vector3 clampedPosition
		{
			get
			{
				return this.position;
			}
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000848F File Offset: 0x0000668F
		public NNInfo(NNInfoInternal internalInfo)
		{
			this.node = internalInfo.node;
			this.position = internalInfo.clampedPosition;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x000084A9 File Offset: 0x000066A9
		public static explicit operator Vector3(NNInfo ob)
		{
			return ob.position;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000084B1 File Offset: 0x000066B1
		public static explicit operator GraphNode(NNInfo ob)
		{
			return ob.node;
		}

		// Token: 0x040000F3 RID: 243
		public readonly GraphNode node;

		// Token: 0x040000F4 RID: 244
		public readonly Vector3 position;
	}
}
