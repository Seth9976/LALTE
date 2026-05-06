using System;
using Rewired.Interfaces;

namespace Rewired.Data.Mapping
{
	// Token: 0x020003A8 RID: 936
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
	internal interface IHardwareControllerTemplateMap_Internal
	{
		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x0600251B RID: 9499
		string name { get; }

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x0600251C RID: 9500
		Guid typeGuid { get; }

		// Token: 0x0600251D RID: 9501
		int GetElementIdentifierCount();

		// Token: 0x0600251E RID: 9502
		IControllerTemplateElementIdentifier GetTemplateElementIdentifier(int index);

		// Token: 0x0600251F RID: 9503
		IControllerTemplateElementIdentifier GetTemplateElementIdentifierById(int elementIdentifierId);

		// Token: 0x06002520 RID: 9504
		IControllerTemplateMapSpecialElement_Internal GetSpecialTemplateElementByElementIdentifierId(int id);

		// Token: 0x06002521 RID: 9505
		AcszYJLHudCLBOTuawADctnNnqw GetAxisTarget(Controller controller, int elementIdentifierId);

		// Token: 0x06002522 RID: 9506
		AcszYJLHudCLBOTuawADctnNnqw GetButtonTarget(Controller controller, int elementIdentifierId);
	}
}
