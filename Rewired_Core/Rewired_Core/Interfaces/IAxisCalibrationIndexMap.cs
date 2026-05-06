using System;

namespace Rewired.Interfaces
{
	// Token: 0x0200021C RID: 540
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	internal interface IAxisCalibrationIndexMap
	{
		// Token: 0x0600196A RID: 6506
		int GetMappedAxisIndex(int axisIndex);
	}
}
