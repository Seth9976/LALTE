using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000044 RID: 68
	[Serializable]
	public sealed class IntParameter : ParameterOverride<int>
	{
		// Token: 0x060000D1 RID: 209 RVA: 0x00009ADF File Offset: 0x00007CDF
		public override void Interp(int from, int to, float t)
		{
			this.value = (int)((float)from + (float)(to - from) * t);
		}
	}
}
