using System;

namespace Valve.Steamworks
{
	// Token: 0x020000A7 RID: 167
	public enum ECheckFileSignature
	{
		// Token: 0x04000221 RID: 545
		k_ECheckFileSignatureInvalidSignature,
		// Token: 0x04000222 RID: 546
		k_ECheckFileSignatureValidSignature,
		// Token: 0x04000223 RID: 547
		k_ECheckFileSignatureFileNotFound,
		// Token: 0x04000224 RID: 548
		k_ECheckFileSignatureNoSignaturesFoundForThisApp,
		// Token: 0x04000225 RID: 549
		k_ECheckFileSignatureNoSignaturesFoundForThisFile
	}
}
