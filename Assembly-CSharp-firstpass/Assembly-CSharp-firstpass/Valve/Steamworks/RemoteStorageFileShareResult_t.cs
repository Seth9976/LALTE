using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000110 RID: 272
	public struct RemoteStorageFileShareResult_t
	{
		// Token: 0x0400052F RID: 1327
		public EResult m_eResult;

		// Token: 0x04000530 RID: 1328
		public ulong m_hFile;

		// Token: 0x04000531 RID: 1329
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string m_rgchFilename;
	}
}
