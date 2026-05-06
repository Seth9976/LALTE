using System;

namespace Rewired.Utils.Interfaces
{
	// Token: 0x020004EC RID: 1260
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal interface IAddValue<TValue>
	{
		// Token: 0x060033D2 RID: 13266
		void Add(TValue value);
	}
}
