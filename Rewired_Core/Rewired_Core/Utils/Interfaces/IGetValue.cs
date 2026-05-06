using System;

namespace Rewired.Utils.Interfaces
{
	// Token: 0x020004EE RID: 1262
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IGetValue<T>
	{
		// Token: 0x060033D4 RID: 13268
		T GetValue();
	}
}
