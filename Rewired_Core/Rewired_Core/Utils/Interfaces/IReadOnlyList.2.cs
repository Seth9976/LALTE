using System;

namespace Rewired.Utils.Interfaces
{
	// Token: 0x020004E9 RID: 1257
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal interface IReadOnlyList<T> : IReadOnlyList
	{
		// Token: 0x17000B18 RID: 2840
		T this[int index] { get; }

		// Token: 0x060033CD RID: 13261
		int IndexOf(T value);

		// Token: 0x060033CE RID: 13262
		bool Contains(T value);
	}
}
