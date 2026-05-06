using System;

namespace Valve.Steamworks
{
	// Token: 0x0200002C RID: 44
	public abstract class ISteamParentalSettings
	{
		// Token: 0x060002D3 RID: 723
		public abstract IntPtr GetIntPtr();

		// Token: 0x060002D4 RID: 724
		public abstract bool BIsParentalLockEnabled();

		// Token: 0x060002D5 RID: 725
		public abstract bool BIsParentalLockLocked();

		// Token: 0x060002D6 RID: 726
		public abstract bool BIsAppBlocked(uint nAppID);

		// Token: 0x060002D7 RID: 727
		public abstract bool BIsAppInBlockList(uint nAppID);

		// Token: 0x060002D8 RID: 728
		public abstract bool BIsFeatureBlocked(uint eFeature);

		// Token: 0x060002D9 RID: 729
		public abstract bool BIsFeatureInBlockList(uint eFeature);
	}
}
