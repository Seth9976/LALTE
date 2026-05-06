using System;
using System.Runtime.InteropServices;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000032 RID: 50
	public class CSteamUtils : ISteamUtils
	{
		// Token: 0x060003A3 RID: 931 RVA: 0x00003645 File Offset: 0x00001845
		public CSteamUtils(IntPtr SteamUtils)
		{
			this.m_pSteamUtils = SteamUtils;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00003654 File Offset: 0x00001854
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamUtils;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0000365C File Offset: 0x0000185C
		private void CheckIfUsable()
		{
			if (this.m_pSteamUtils == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0000367B File Offset: 0x0000187B
		public override uint GetSecondsSinceAppActive()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUtils_GetSecondsSinceAppActive(this.m_pSteamUtils);
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0000368E File Offset: 0x0000188E
		public override uint GetSecondsSinceComputerActive()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUtils_GetSecondsSinceComputerActive(this.m_pSteamUtils);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x000036A1 File Offset: 0x000018A1
		public override int GetConnectedUniverse()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUtils_GetConnectedUniverse(this.m_pSteamUtils);
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x000036B4 File Offset: 0x000018B4
		public override uint GetServerRealTime()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUtils_GetServerRealTime(this.m_pSteamUtils);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x000036C7 File Offset: 0x000018C7
		public override string GetIPCountry()
		{
			this.CheckIfUsable();
			return Marshal.PtrToStringAnsi(NativeEntrypoints.SteamAPI_ISteamUtils_GetIPCountry(this.m_pSteamUtils));
		}

		// Token: 0x060003AB RID: 939 RVA: 0x000036DF File Offset: 0x000018DF
		public override bool GetImageSize(int iImage, ref uint pnWidth, ref uint pnHeight)
		{
			this.CheckIfUsable();
			pnWidth = 0U;
			pnHeight = 0U;
			return NativeEntrypoints.SteamAPI_ISteamUtils_GetImageSize(this.m_pSteamUtils, iImage, ref pnWidth, ref pnHeight);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x000036FB File Offset: 0x000018FB
		public override bool GetImageRGBA(int iImage, IntPtr pubDest, int nDestBufferSize)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUtils_GetImageRGBA(this.m_pSteamUtils, iImage, pubDest, nDestBufferSize);
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00003711 File Offset: 0x00001911
		public override bool GetCSERIPPort(ref uint unIP, ref char usPort)
		{
			this.CheckIfUsable();
			unIP = 0U;
			usPort = '\0';
			return NativeEntrypoints.SteamAPI_ISteamUtils_GetCSERIPPort(this.m_pSteamUtils, ref unIP, ref usPort);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0000372C File Offset: 0x0000192C
		public override byte GetCurrentBatteryPower()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUtils_GetCurrentBatteryPower(this.m_pSteamUtils);
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0000373F File Offset: 0x0000193F
		public override uint GetAppID()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUtils_GetAppID(this.m_pSteamUtils);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00003752 File Offset: 0x00001952
		public override void SetOverlayNotificationPosition(uint eNotificationPosition)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamUtils_SetOverlayNotificationPosition(this.m_pSteamUtils, eNotificationPosition);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00003766 File Offset: 0x00001966
		public override bool IsAPICallCompleted(ulong hSteamAPICall, ref bool pbFailed)
		{
			this.CheckIfUsable();
			pbFailed = false;
			return NativeEntrypoints.SteamAPI_ISteamUtils_IsAPICallCompleted(this.m_pSteamUtils, hSteamAPICall, ref pbFailed);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0000377E File Offset: 0x0000197E
		public override int GetAPICallFailureReason(ulong hSteamAPICall)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUtils_GetAPICallFailureReason(this.m_pSteamUtils, hSteamAPICall);
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00003792 File Offset: 0x00001992
		public override bool GetAPICallResult(ulong hSteamAPICall, IntPtr pCallback, int cubCallback, int iCallbackExpected, ref bool pbFailed)
		{
			this.CheckIfUsable();
			pbFailed = false;
			return NativeEntrypoints.SteamAPI_ISteamUtils_GetAPICallResult(this.m_pSteamUtils, hSteamAPICall, pCallback, cubCallback, iCallbackExpected, ref pbFailed);
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x000037B0 File Offset: 0x000019B0
		public override uint GetIPCCallCount()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUtils_GetIPCCallCount(this.m_pSteamUtils);
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x000037C3 File Offset: 0x000019C3
		public override void SetWarningMessageHook(IntPtr pFunction)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamUtils_SetWarningMessageHook(this.m_pSteamUtils, pFunction);
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x000037D7 File Offset: 0x000019D7
		public override bool IsOverlayEnabled()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUtils_IsOverlayEnabled(this.m_pSteamUtils);
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x000037EA File Offset: 0x000019EA
		public override bool BOverlayNeedsPresent()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUtils_BOverlayNeedsPresent(this.m_pSteamUtils);
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x000037FD File Offset: 0x000019FD
		public override ulong CheckFileSignature(string szFileName)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUtils_CheckFileSignature(this.m_pSteamUtils, szFileName);
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00003811 File Offset: 0x00001A11
		public override bool ShowGamepadTextInput(int eInputMode, int eLineInputMode, string pchDescription, uint unCharMax, string pchExistingText)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUtils_ShowGamepadTextInput(this.m_pSteamUtils, eInputMode, eLineInputMode, pchDescription, unCharMax, pchExistingText);
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0000382B File Offset: 0x00001A2B
		public override uint GetEnteredGamepadTextLength()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUtils_GetEnteredGamepadTextLength(this.m_pSteamUtils);
		}

		// Token: 0x060003BB RID: 955 RVA: 0x0000383E File Offset: 0x00001A3E
		public override bool GetEnteredGamepadTextInput(string pchText, uint cchText)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUtils_GetEnteredGamepadTextInput(this.m_pSteamUtils, pchText, cchText);
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00003853 File Offset: 0x00001A53
		public override string GetSteamUILanguage()
		{
			this.CheckIfUsable();
			return Marshal.PtrToStringAnsi(NativeEntrypoints.SteamAPI_ISteamUtils_GetSteamUILanguage(this.m_pSteamUtils));
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0000386B File Offset: 0x00001A6B
		public override bool IsSteamRunningInVR()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUtils_IsSteamRunningInVR(this.m_pSteamUtils);
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0000387E File Offset: 0x00001A7E
		public override void SetOverlayNotificationInset(int nHorizontalInset, int nVerticalInset)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamUtils_SetOverlayNotificationInset(this.m_pSteamUtils, nHorizontalInset, nVerticalInset);
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00003893 File Offset: 0x00001A93
		public override bool IsSteamInBigPictureMode()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUtils_IsSteamInBigPictureMode(this.m_pSteamUtils);
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x000038A6 File Offset: 0x00001AA6
		public override void StartVRDashboard()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamUtils_StartVRDashboard(this.m_pSteamUtils);
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x000038B9 File Offset: 0x00001AB9
		public override bool IsVRHeadsetStreamingEnabled()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUtils_IsVRHeadsetStreamingEnabled(this.m_pSteamUtils);
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x000038CC File Offset: 0x00001ACC
		public override void SetVRHeadsetStreamingEnabled(bool bEnabled)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamUtils_SetVRHeadsetStreamingEnabled(this.m_pSteamUtils, bEnabled);
		}

		// Token: 0x0400002F RID: 47
		private IntPtr m_pSteamUtils;
	}
}
