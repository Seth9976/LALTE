using System;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x02000498 RID: 1176
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IObjectPool<T>
	{
		// Token: 0x06002F5D RID: 12125
		void Clear(bool reduceSize = false);

		// Token: 0x06002F5E RID: 12126
		T Get();

		// Token: 0x06002F5F RID: 12127
		bool Return(T item);
	}
}
