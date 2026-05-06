using System;

namespace Rewired.Interfaces
{
	// Token: 0x02000211 RID: 529
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	internal interface IControllerElementIdentifierCommon_Internal
	{
		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x0600192B RID: 6443
		int id { get; }

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x0600192C RID: 6444
		string name { get; }

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x0600192D RID: 6445
		string positiveName { get; }

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x0600192E RID: 6446
		string negativeName { get; }

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x0600192F RID: 6447
		object elementType { get; }

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06001930 RID: 6448
		bool useEditorElementTypeOverride { get; }

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06001931 RID: 6449
		ControllerElementType editorElementTypeOverride { get; }
	}
}
