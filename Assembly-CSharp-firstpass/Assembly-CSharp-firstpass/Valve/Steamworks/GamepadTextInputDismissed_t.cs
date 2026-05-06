using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x020000FB RID: 251
	public struct GamepadTextInputDismissed_t
	{
		// Token: 0x040004E1 RID: 1249
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bSubmitted;

		// Token: 0x040004E2 RID: 1250
		public uint m_unSubmittedText;
	}
}
