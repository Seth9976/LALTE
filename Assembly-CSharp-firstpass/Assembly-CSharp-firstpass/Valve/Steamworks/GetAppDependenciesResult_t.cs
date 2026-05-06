using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000154 RID: 340
	public struct GetAppDependenciesResult_t
	{
		// Token: 0x04000637 RID: 1591
		public EResult m_eResult;

		// Token: 0x04000638 RID: 1592
		public ulong m_nPublishedFileId;

		// Token: 0x04000639 RID: 1593
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.U4)]
		public uint[] m_rgAppIDs;

		// Token: 0x0400063A RID: 1594
		public uint m_nNumAppDependencies;

		// Token: 0x0400063B RID: 1595
		public uint m_nTotalNumAppDependencies;
	}
}
