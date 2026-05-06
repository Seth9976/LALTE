using System;

namespace Rewired.Libraries.SharpDX.RawInput
{
	// Token: 0x02000129 RID: 297
	// (Invoke) Token: 0x06000AAA RID: 2730
	public delegate void ForwardRawInputEventsToUnityDelegate(IntPtr rawInputHeaderIndices, IntPtr rawInputDataIndices, uint indicesCount, IntPtr rawInputData, uint rawInputDataSize);
}
