using System;
using Rewired.Utils.Attributes;

namespace Rewired.Data.Mapping
{
	// Token: 0x020002AC RID: 684
	[CustomObfuscation(rename = false)]
	[Preserve]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
	[Serializable]
	internal class ControllerTemplateDPadMapping : ControllerTemplateSpecialElementMapping
	{
		// Token: 0x040012D4 RID: 4820
		public int eid_up = -1;

		// Token: 0x040012D5 RID: 4821
		public int eid_right = -1;

		// Token: 0x040012D6 RID: 4822
		public int eid_down = -1;

		// Token: 0x040012D7 RID: 4823
		public int eid_left = -1;

		// Token: 0x040012D8 RID: 4824
		public int eid_press = -1;
	}
}
