using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000047 RID: 71
	public class CSteamParentalSettings : ISteamParentalSettings
	{
		// Token: 0x060005D9 RID: 1497 RVA: 0x0000688D File Offset: 0x00004A8D
		public CSteamParentalSettings(IntPtr SteamParentalSettings)
		{
			this.m_pSteamParentalSettings = SteamParentalSettings;
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0000689C File Offset: 0x00004A9C
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamParentalSettings;
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x000068A4 File Offset: 0x00004AA4
		private void CheckIfUsable()
		{
			if (this.m_pSteamParentalSettings == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x000068C3 File Offset: 0x00004AC3
		public override bool BIsParentalLockEnabled()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamParentalSettings_BIsParentalLockEnabled(this.m_pSteamParentalSettings);
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x000068D6 File Offset: 0x00004AD6
		public override bool BIsParentalLockLocked()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamParentalSettings_BIsParentalLockLocked(this.m_pSteamParentalSettings);
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x000068E9 File Offset: 0x00004AE9
		public override bool BIsAppBlocked(uint nAppID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamParentalSettings_BIsAppBlocked(this.m_pSteamParentalSettings, nAppID);
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x000068FD File Offset: 0x00004AFD
		public override bool BIsAppInBlockList(uint nAppID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamParentalSettings_BIsAppInBlockList(this.m_pSteamParentalSettings, nAppID);
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00006911 File Offset: 0x00004B11
		public override bool BIsFeatureBlocked(uint eFeature)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamParentalSettings_BIsFeatureBlocked(this.m_pSteamParentalSettings, eFeature);
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00006925 File Offset: 0x00004B25
		public override bool BIsFeatureInBlockList(uint eFeature)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamParentalSettings_BIsFeatureInBlockList(this.m_pSteamParentalSettings, eFeature);
		}

		// Token: 0x04000044 RID: 68
		private IntPtr m_pSteamParentalSettings;
	}
}
