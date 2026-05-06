using System;
using System.Text;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000043 RID: 67
	public class CSteamAppList : ISteamAppList
	{
		// Token: 0x0600057B RID: 1403 RVA: 0x00005F78 File Offset: 0x00004178
		public CSteamAppList(IntPtr SteamAppList)
		{
			this.m_pSteamAppList = SteamAppList;
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x00005F87 File Offset: 0x00004187
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamAppList;
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00005F8F File Offset: 0x0000418F
		private void CheckIfUsable()
		{
			if (this.m_pSteamAppList == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00005FAE File Offset: 0x000041AE
		public override uint GetNumInstalledApps()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamAppList_GetNumInstalledApps(this.m_pSteamAppList);
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00005FC1 File Offset: 0x000041C1
		public override uint GetInstalledApps(ref uint pvecAppID, uint unMaxAppIDs)
		{
			this.CheckIfUsable();
			pvecAppID = 0U;
			return NativeEntrypoints.SteamAPI_ISteamAppList_GetInstalledApps(this.m_pSteamAppList, ref pvecAppID, unMaxAppIDs);
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00005FD9 File Offset: 0x000041D9
		public override int GetAppName(uint nAppID, StringBuilder pchName, int cchNameMax)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamAppList_GetAppName(this.m_pSteamAppList, nAppID, pchName, cchNameMax);
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00005FEF File Offset: 0x000041EF
		public override int GetAppInstallDir(uint nAppID, string pchDirectory, int cchNameMax)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamAppList_GetAppInstallDir(this.m_pSteamAppList, nAppID, pchDirectory, cchNameMax);
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00006005 File Offset: 0x00004205
		public override int GetAppBuildId(uint nAppID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamAppList_GetAppBuildId(this.m_pSteamAppList, nAppID);
		}

		// Token: 0x04000040 RID: 64
		private IntPtr m_pSteamAppList;
	}
}
