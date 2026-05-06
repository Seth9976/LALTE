using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000048 RID: 72
	[Serializable]
	public sealed class Vector3Parameter : ParameterOverride<Vector3>
	{
		// Token: 0x060000DB RID: 219 RVA: 0x00009C20 File Offset: 0x00007E20
		public override void Interp(Vector3 from, Vector3 to, float t)
		{
			this.value.x = from.x + (to.x - from.x) * t;
			this.value.y = from.y + (to.y - from.y) * t;
			this.value.z = from.z + (to.z - from.z) * t;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00009C90 File Offset: 0x00007E90
		public static implicit operator Vector2(Vector3Parameter prop)
		{
			return prop.value;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00009C9D File Offset: 0x00007E9D
		public static implicit operator Vector4(Vector3Parameter prop)
		{
			return prop.value;
		}
	}
}
