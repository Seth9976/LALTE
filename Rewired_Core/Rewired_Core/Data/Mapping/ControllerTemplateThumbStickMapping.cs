using System;
using Rewired.Utils.Attributes;

namespace Rewired.Data.Mapping
{
	// Token: 0x020002AB RID: 683
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
	[Preserve]
	[Serializable]
	internal class ControllerTemplateThumbStickMapping : ControllerTemplateSpecialElementMapping
	{
		// Token: 0x040012D1 RID: 4817
		public int eid_axisX = -1;

		// Token: 0x040012D2 RID: 4818
		public int eid_axisY = -1;

		// Token: 0x040012D3 RID: 4819
		public int eid_button = -1;
	}
}
