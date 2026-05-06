using System;

namespace Rewired.Utils.Interfaces
{
	// Token: 0x020004ED RID: 1261
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal interface IAddKeyValue<TKey, TValue>
	{
		// Token: 0x060033D3 RID: 13267
		void Add(TKey key, TValue value);
	}
}
