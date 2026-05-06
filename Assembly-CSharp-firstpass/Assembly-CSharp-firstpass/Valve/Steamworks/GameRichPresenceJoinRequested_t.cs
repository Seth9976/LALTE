using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x020000ED RID: 237
	public struct GameRichPresenceJoinRequested_t
	{
		// Token: 0x040004BF RID: 1215
		public ulong m_steamIDFriend;

		// Token: 0x040004C0 RID: 1216
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string m_rgchConnect;
	}
}
