using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x0200014F RID: 335
	[NativeHeader("Runtime/Camera/OcclusionPortal.h")]
	public sealed class OcclusionPortal : Component
	{
		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000E18 RID: 3608
		// (set) Token: 0x06000E19 RID: 3609
		[NativeProperty("IsOpen")]
		public extern bool open
		{
			[MethodImpl(4096)]
			get;
			[MethodImpl(4096)]
			set;
		}
	}
}
