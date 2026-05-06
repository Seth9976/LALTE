using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000046 RID: 70
	public class CSteamVideo : ISteamVideo
	{
		// Token: 0x060005D2 RID: 1490 RVA: 0x000067FF File Offset: 0x000049FF
		public CSteamVideo(IntPtr SteamVideo)
		{
			this.m_pSteamVideo = SteamVideo;
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x0000680E File Offset: 0x00004A0E
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamVideo;
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00006816 File Offset: 0x00004A16
		private void CheckIfUsable()
		{
			if (this.m_pSteamVideo == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00006835 File Offset: 0x00004A35
		public override void GetVideoURL(uint unVideoAppID)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamVideo_GetVideoURL(this.m_pSteamVideo, unVideoAppID);
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00006849 File Offset: 0x00004A49
		public override bool IsBroadcasting(ref int pnNumViewers)
		{
			this.CheckIfUsable();
			pnNumViewers = 0;
			return NativeEntrypoints.SteamAPI_ISteamVideo_IsBroadcasting(this.m_pSteamVideo, ref pnNumViewers);
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00006860 File Offset: 0x00004A60
		public override void GetOPFSettings(uint unVideoAppID)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamVideo_GetOPFSettings(this.m_pSteamVideo, unVideoAppID);
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00006874 File Offset: 0x00004A74
		public override bool GetOPFStringForApp(uint unVideoAppID, string pchBuffer, ref int pnBufferSize)
		{
			this.CheckIfUsable();
			pnBufferSize = 0;
			return NativeEntrypoints.SteamAPI_ISteamVideo_GetOPFStringForApp(this.m_pSteamVideo, unVideoAppID, pchBuffer, ref pnBufferSize);
		}

		// Token: 0x04000043 RID: 67
		private IntPtr m_pSteamVideo;
	}
}
