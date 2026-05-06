using System;
using Rewired.Interfaces;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x02000499 RID: 1177
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IPoolableObject_Internal : IDisposable, IPoolableObject
	{
		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06002F60 RID: 12128
		// (set) Token: 0x06002F61 RID: 12129
		IObjectPool pool { get; set; }

		// Token: 0x06002F62 RID: 12130
		void Clear();
	}
}
