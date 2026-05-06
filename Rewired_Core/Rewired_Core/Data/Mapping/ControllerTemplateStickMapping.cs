using System;
using Rewired.Utils.Attributes;

namespace Rewired.Data.Mapping
{
	// Token: 0x020002AD RID: 685
	[CustomObfuscation(rename = false)]
	[Preserve]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
	[Serializable]
	internal class ControllerTemplateStickMapping : ControllerTemplateSpecialElementMapping
	{
		// Token: 0x040012D9 RID: 4825
		public int eid_axisX = -1;

		// Token: 0x040012DA RID: 4826
		public int eid_axisY = -1;

		// Token: 0x040012DB RID: 4827
		public int eid_axisZ = -1;
	}
}
