using System;
using System.Text;

namespace Valve.Steamworks
{
	// Token: 0x02000028 RID: 40
	public abstract class ISteamAppList
	{
		// Token: 0x06000279 RID: 633
		public abstract IntPtr GetIntPtr();

		// Token: 0x0600027A RID: 634
		public abstract uint GetNumInstalledApps();

		// Token: 0x0600027B RID: 635
		public abstract uint GetInstalledApps(ref uint pvecAppID, uint unMaxAppIDs);

		// Token: 0x0600027C RID: 636
		public abstract int GetAppName(uint nAppID, StringBuilder pchName, int cchNameMax);

		// Token: 0x0600027D RID: 637
		public abstract int GetAppInstallDir(uint nAppID, string pchDirectory, int cchNameMax);

		// Token: 0x0600027E RID: 638
		public abstract int GetAppBuildId(uint nAppID);
	}
}
