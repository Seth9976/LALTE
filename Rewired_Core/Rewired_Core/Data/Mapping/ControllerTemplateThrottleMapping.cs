using System;
using Rewired.Utils.Attributes;

namespace Rewired.Data.Mapping
{
	// Token: 0x020002AE RID: 686
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
	[CustomObfuscation(rename = false)]
	[Preserve]
	[Serializable]
	internal class ControllerTemplateThrottleMapping : ControllerTemplateSpecialElementMapping
	{
		// Token: 0x040012DC RID: 4828
		public int eid_axis = -1;

		// Token: 0x040012DD RID: 4829
		public int eid_minDetent = -1;
	}
}
