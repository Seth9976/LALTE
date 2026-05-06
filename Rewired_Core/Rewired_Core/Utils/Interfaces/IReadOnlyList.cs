using System;

namespace Rewired.Utils.Interfaces
{
	// Token: 0x020004E8 RID: 1256
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IReadOnlyList
	{
		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x060033C8 RID: 13256
		int Count { get; }

		// Token: 0x17000B17 RID: 2839
		object this[int index] { get; }

		// Token: 0x060033CA RID: 13258
		int IndexOf(object value);

		// Token: 0x060033CB RID: 13259
		bool Contains(object value);
	}
}
