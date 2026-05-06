using System;

namespace Rewired.Interfaces
{
	// Token: 0x02000213 RID: 531
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IControllerTemplateElementIdentifier_Editor : IControllerElementIdentifierCommon_Internal, IControllerTemplateElementIdentifier
	{
		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06001933 RID: 6451
		string scriptingName { get; }

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06001934 RID: 6452
		string alternateScriptingName { get; }
	}
}
