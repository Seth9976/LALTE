using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x02000189 RID: 393
	public class TQ
	{
		// Token: 0x06000A74 RID: 2676 RVA: 0x00008BDE File Offset: 0x00006DDE
		public TQ(Vector3 translation, Quaternion rotation)
		{
			this.t = translation;
			this.q = rotation;
		}

		// Token: 0x04000734 RID: 1844
		public Vector3 t;

		// Token: 0x04000735 RID: 1845
		public Quaternion q;
	}
}
