using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.U2D
{
	// Token: 0x02000455 RID: 1109
	[RequiredByNativeCode]
	[NativeHeader("Runtime/2D/Renderer/SpriteRendererGroup.h")]
	[StructLayout(0)]
	internal class SpriteRendererGroup
	{
		// Token: 0x060027BD RID: 10173 RVA: 0x00041868 File Offset: 0x0003FA68
		public static void AddRenderers(NativeArray<SpriteIntermediateRendererInfo> renderers)
		{
			SpriteRendererGroup.AddRenderers(renderers.GetUnsafeReadOnlyPtr<SpriteIntermediateRendererInfo>(), renderers.Length);
		}

		// Token: 0x060027BE RID: 10174
		[MethodImpl(4096)]
		private unsafe static extern void AddRenderers(void* renderers, int count);

		// Token: 0x060027BF RID: 10175
		[MethodImpl(4096)]
		public static extern void Clear();
	}
}
