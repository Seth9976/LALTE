using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000049 RID: 73
	[Serializable]
	public sealed class Vector4Parameter : ParameterOverride<Vector4>
	{
		// Token: 0x060000DF RID: 223 RVA: 0x00009CB4 File Offset: 0x00007EB4
		public override void Interp(Vector4 from, Vector4 to, float t)
		{
			this.value.x = from.x + (to.x - from.x) * t;
			this.value.y = from.y + (to.y - from.y) * t;
			this.value.z = from.z + (to.z - from.z) * t;
			this.value.w = from.w + (to.w - from.w) * t;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00009D45 File Offset: 0x00007F45
		public static implicit operator Vector2(Vector4Parameter prop)
		{
			return prop.value;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00009D52 File Offset: 0x00007F52
		public static implicit operator Vector3(Vector4Parameter prop)
		{
			return prop.value;
		}
	}
}
