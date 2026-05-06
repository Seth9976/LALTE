using System;
using System.Collections.Generic;
using Rewired.Interfaces;

namespace Rewired.Data.Mapping
{
	// Token: 0x020003A7 RID: 935
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IHardwareControllerMap_Internal
	{
		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06002519 RID: 9497
		IEnumerable<IControllerElementIdentifierCommon_Internal> ElementIdentifiers { get; }

		// Token: 0x0600251A RID: 9498
		IControllerElementIdentifierCommon_Internal GetElementIdentifier(int id);
	}
}
