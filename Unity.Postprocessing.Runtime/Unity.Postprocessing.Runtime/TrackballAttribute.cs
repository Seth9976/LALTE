using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000007 RID: 7
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public sealed class TrackballAttribute : Attribute
	{
		// Token: 0x06000007 RID: 7 RVA: 0x000020E3 File Offset: 0x000002E3
		public TrackballAttribute(TrackballAttribute.Mode mode)
		{
			this.mode = mode;
		}

		// Token: 0x0400000B RID: 11
		public readonly TrackballAttribute.Mode mode;

		// Token: 0x0200006C RID: 108
		public enum Mode
		{
			// Token: 0x04000266 RID: 614
			None,
			// Token: 0x04000267 RID: 615
			Lift,
			// Token: 0x04000268 RID: 616
			Gamma,
			// Token: 0x04000269 RID: 617
			Gain
		}
	}
}
