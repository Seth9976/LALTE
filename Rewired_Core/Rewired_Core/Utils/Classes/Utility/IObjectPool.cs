using System;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x02000497 RID: 1175
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IObjectPool
	{
		// Token: 0x06002F5A RID: 12122
		void Clear(bool reduceSize = false);

		// Token: 0x06002F5B RID: 12123
		object Get();

		// Token: 0x06002F5C RID: 12124
		bool Return(object item);
	}
}
