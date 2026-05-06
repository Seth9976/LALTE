using System;
using Rewired.Utils.Classes.Data;

namespace Rewired.Data
{
	// Token: 0x020002A3 RID: 675
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IConfigVars_Internal
	{
		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06001DC4 RID: 7620
		KeyedGetSetValueStore<string> values { get; }
	}
}
