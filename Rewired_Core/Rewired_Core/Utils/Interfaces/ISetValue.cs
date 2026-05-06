using System;

namespace Rewired.Utils.Interfaces
{
	// Token: 0x020004EF RID: 1263
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface ISetValue<T>
	{
		// Token: 0x060033D5 RID: 13269
		void SetValue(T value);
	}
}
