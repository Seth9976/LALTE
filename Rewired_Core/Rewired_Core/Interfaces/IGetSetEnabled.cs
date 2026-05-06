using System;

namespace Rewired.Interfaces
{
	// Token: 0x0200020D RID: 525
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IGetSetEnabled
	{
		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x0600191B RID: 6427
		// (set) Token: 0x0600191C RID: 6428
		bool enabled { get; set; }
	}
}
