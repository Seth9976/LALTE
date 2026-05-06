using System;

namespace Rewired.Interfaces
{
	// Token: 0x02000212 RID: 530
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IControllerTemplateElementIdentifier : IControllerElementIdentifierCommon_Internal
	{
		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06001932 RID: 6450
		ControllerTemplateElementType elementType { get; }
	}
}
