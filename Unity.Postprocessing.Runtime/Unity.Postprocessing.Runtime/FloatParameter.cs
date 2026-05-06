using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000043 RID: 67
	[Serializable]
	public sealed class FloatParameter : ParameterOverride<float>
	{
		// Token: 0x060000CF RID: 207 RVA: 0x00009AC8 File Offset: 0x00007CC8
		public override void Interp(float from, float to, float t)
		{
			this.value = from + (to - from) * t;
		}
	}
}
