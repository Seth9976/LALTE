using System;

namespace Rewired.Data.Mapping
{
	// Token: 0x020003AA RID: 938
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IControllerTemplateMapSpecialElement_Internal
	{
		// Token: 0x06002524 RID: 9508
		T GetMapping<T>() where T : ControllerTemplateSpecialElementMapping;
	}
}
