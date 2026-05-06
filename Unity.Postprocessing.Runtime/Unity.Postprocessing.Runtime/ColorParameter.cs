using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000046 RID: 70
	[Serializable]
	public sealed class ColorParameter : ParameterOverride<Color>
	{
		// Token: 0x060000D4 RID: 212 RVA: 0x00009B04 File Offset: 0x00007D04
		public override void Interp(Color from, Color to, float t)
		{
			this.value.r = from.r + (to.r - from.r) * t;
			this.value.g = from.g + (to.g - from.g) * t;
			this.value.b = from.b + (to.b - from.b) * t;
			this.value.a = from.a + (to.a - from.a) * t;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00009B95 File Offset: 0x00007D95
		public static implicit operator Vector4(ColorParameter prop)
		{
			return prop.value;
		}
	}
}
