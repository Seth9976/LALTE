using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x020000FE RID: 254
	public struct gameserveritem_t
	{
		// Token: 0x040004E8 RID: 1256
		public servernetadr_t m_NetAdr;

		// Token: 0x040004E9 RID: 1257
		public int m_nPing;

		// Token: 0x040004EA RID: 1258
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bHadSuccessfulResponse;

		// Token: 0x040004EB RID: 1259
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bDoNotRefresh;

		// Token: 0x040004EC RID: 1260
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string m_szGameDir;

		// Token: 0x040004ED RID: 1261
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string m_szMap;

		// Token: 0x040004EE RID: 1262
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string m_szGameDescription;

		// Token: 0x040004EF RID: 1263
		public uint m_nAppID;

		// Token: 0x040004F0 RID: 1264
		public int m_nPlayers;

		// Token: 0x040004F1 RID: 1265
		public int m_nMaxPlayers;

		// Token: 0x040004F2 RID: 1266
		public int m_nBotPlayers;

		// Token: 0x040004F3 RID: 1267
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bPassword;

		// Token: 0x040004F4 RID: 1268
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bSecure;

		// Token: 0x040004F5 RID: 1269
		public uint m_ulTimeLastPlayed;

		// Token: 0x040004F6 RID: 1270
		public int m_nServerVersion;

		// Token: 0x040004F7 RID: 1271
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string m_szServerName;

		// Token: 0x040004F8 RID: 1272
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string m_szGameTags;

		// Token: 0x040004F9 RID: 1273
		public ulong m_steamID;
	}
}
