using System;

namespace Rewired.Interfaces
{
	// Token: 0x02000218 RID: 536
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	internal interface IControllerAssigner
	{
		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x0600195F RID: 6495
		// (set) Token: 0x06001960 RID: 6496
		bool enabled { get; set; }

		// Token: 0x06001961 RID: 6497
		bool CanHandleAssignment(ControllerType controllerType, Controller controller);

		// Token: 0x06001962 RID: 6498
		void AssignController(ControllerType controllerType, Controller controller);
	}
}
