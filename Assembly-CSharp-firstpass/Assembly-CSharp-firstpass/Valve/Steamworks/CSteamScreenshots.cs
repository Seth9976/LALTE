using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200003D RID: 61
	public class CSteamScreenshots : ISteamScreenshots
	{
		// Token: 0x060004B5 RID: 1205 RVA: 0x00004E21 File Offset: 0x00003021
		public CSteamScreenshots(IntPtr SteamScreenshots)
		{
			this.m_pSteamScreenshots = SteamScreenshots;
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00004E30 File Offset: 0x00003030
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamScreenshots;
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00004E38 File Offset: 0x00003038
		private void CheckIfUsable()
		{
			if (this.m_pSteamScreenshots == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00004E57 File Offset: 0x00003057
		public override uint WriteScreenshot(IntPtr pubRGB, uint cubRGB, int nWidth, int nHeight)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamScreenshots_WriteScreenshot(this.m_pSteamScreenshots, pubRGB, cubRGB, nWidth, nHeight);
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00004E6F File Offset: 0x0000306F
		public override uint AddScreenshotToLibrary(string pchFilename, string pchThumbnailFilename, int nWidth, int nHeight)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamScreenshots_AddScreenshotToLibrary(this.m_pSteamScreenshots, pchFilename, pchThumbnailFilename, nWidth, nHeight);
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00004E87 File Offset: 0x00003087
		public override void TriggerScreenshot()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamScreenshots_TriggerScreenshot(this.m_pSteamScreenshots);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00004E9A File Offset: 0x0000309A
		public override void HookScreenshots(bool bHook)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamScreenshots_HookScreenshots(this.m_pSteamScreenshots, bHook);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00004EAE File Offset: 0x000030AE
		public override bool SetLocation(uint hScreenshot, string pchLocation)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamScreenshots_SetLocation(this.m_pSteamScreenshots, hScreenshot, pchLocation);
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00004EC3 File Offset: 0x000030C3
		public override bool TagUser(uint hScreenshot, ulong steamID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamScreenshots_TagUser(this.m_pSteamScreenshots, hScreenshot, steamID);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00004ED8 File Offset: 0x000030D8
		public override bool TagPublishedFile(uint hScreenshot, ulong unPublishedFileID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamScreenshots_TagPublishedFile(this.m_pSteamScreenshots, hScreenshot, unPublishedFileID);
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00004EED File Offset: 0x000030ED
		public override bool IsScreenshotsHooked()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamScreenshots_IsScreenshotsHooked(this.m_pSteamScreenshots);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00004F00 File Offset: 0x00003100
		public override uint AddVRScreenshotToLibrary(uint eType, string pchFilename, string pchVRFilename)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamScreenshots_AddVRScreenshotToLibrary(this.m_pSteamScreenshots, eType, pchFilename, pchVRFilename);
		}

		// Token: 0x0400003A RID: 58
		private IntPtr m_pSteamScreenshots;
	}
}
