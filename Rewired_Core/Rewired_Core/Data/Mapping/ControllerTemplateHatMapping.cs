using System;
using Rewired.Utils.Attributes;

namespace Rewired.Data.Mapping
{
	// Token: 0x020002AF RID: 687
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
	[Preserve]
	[Serializable]
	internal class ControllerTemplateHatMapping : ControllerTemplateSpecialElementMapping
	{
		// Token: 0x040012DE RID: 4830
		public int eid_up = -1;

		// Token: 0x040012DF RID: 4831
		public int eid_upRight = -1;

		// Token: 0x040012E0 RID: 4832
		public int eid_right = -1;

		// Token: 0x040012E1 RID: 4833
		public int eid_downRight = -1;

		// Token: 0x040012E2 RID: 4834
		public int eid_down = -1;

		// Token: 0x040012E3 RID: 4835
		public int eid_downLeft = -1;

		// Token: 0x040012E4 RID: 4836
		public int eid_left = -1;

		// Token: 0x040012E5 RID: 4837
		public int eid_upLeft = -1;
	}
}
