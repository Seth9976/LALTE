using System;

namespace Rewired.Utils.Interfaces
{
	// Token: 0x020004F0 RID: 1264
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IGetSetValue<T> : IGetValue<T>, ISetValue<T>
	{
	}
}
