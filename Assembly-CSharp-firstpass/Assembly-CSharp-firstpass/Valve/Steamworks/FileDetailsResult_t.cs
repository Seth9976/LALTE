using System;
using System.Runtime.InteropServices;

namespace Valve.Steamworks
{
	// Token: 0x02000139 RID: 313
	public struct FileDetailsResult_t
	{
		// Token: 0x040005C4 RID: 1476
		public EResult m_eResult;

		// Token: 0x040005C5 RID: 1477
		public ulong m_ulFileSize;

		// Token: 0x040005C6 RID: 1478
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 20, ArraySubType = UnmanagedType.U1)]
		public byte[] m_FileSHA;

		// Token: 0x040005C7 RID: 1479
		public uint m_unFlags;
	}
}
