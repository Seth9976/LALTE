using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000D2 RID: 210
	[Obsolete("Use [ContractAnnotation('=> halt')] instead")]
	[AttributeUsage(64)]
	public sealed class TerminatesProgramAttribute : Attribute
	{
	}
}
