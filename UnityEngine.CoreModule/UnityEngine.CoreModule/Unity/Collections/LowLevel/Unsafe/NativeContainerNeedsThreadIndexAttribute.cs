using System;
using UnityEngine.Scripting;

namespace Unity.Collections.LowLevel.Unsafe
{
	// Token: 0x020000A5 RID: 165
	[AttributeUsage(8)]
	[Obsolete("Use NativeSetThreadIndexAttribute instead")]
	[RequiredByNativeCode]
	public sealed class NativeContainerNeedsThreadIndexAttribute : Attribute
	{
	}
}
