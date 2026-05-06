using System;

namespace Rewired.ComponentControls.Data
{
	// Token: 0x0200042C RID: 1068
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[Serializable]
	public abstract class CustomControllerElementTargetSet
	{
		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06002A59 RID: 10841
		internal abstract int targetCount { get; }

		// Token: 0x17000989 RID: 2441
		internal abstract CustomControllerElementTarget this[int index] { get; }

		// Token: 0x06002A5B RID: 10843
		internal abstract void ClearElementCaches();
	}
}
