using System;

namespace Valve.Steamworks
{
	// Token: 0x02000017 RID: 23
	public abstract class ISteamUtils
	{
		// Token: 0x060000B2 RID: 178
		public abstract IntPtr GetIntPtr();

		// Token: 0x060000B3 RID: 179
		public abstract uint GetSecondsSinceAppActive();

		// Token: 0x060000B4 RID: 180
		public abstract uint GetSecondsSinceComputerActive();

		// Token: 0x060000B5 RID: 181
		public abstract int GetConnectedUniverse();

		// Token: 0x060000B6 RID: 182
		public abstract uint GetServerRealTime();

		// Token: 0x060000B7 RID: 183
		public abstract string GetIPCountry();

		// Token: 0x060000B8 RID: 184
		public abstract bool GetImageSize(int iImage, ref uint pnWidth, ref uint pnHeight);

		// Token: 0x060000B9 RID: 185
		public abstract bool GetImageRGBA(int iImage, IntPtr pubDest, int nDestBufferSize);

		// Token: 0x060000BA RID: 186
		public abstract bool GetCSERIPPort(ref uint unIP, ref char usPort);

		// Token: 0x060000BB RID: 187
		public abstract byte GetCurrentBatteryPower();

		// Token: 0x060000BC RID: 188
		public abstract uint GetAppID();

		// Token: 0x060000BD RID: 189
		public abstract void SetOverlayNotificationPosition(uint eNotificationPosition);

		// Token: 0x060000BE RID: 190
		public abstract bool IsAPICallCompleted(ulong hSteamAPICall, ref bool pbFailed);

		// Token: 0x060000BF RID: 191
		public abstract int GetAPICallFailureReason(ulong hSteamAPICall);

		// Token: 0x060000C0 RID: 192
		public abstract bool GetAPICallResult(ulong hSteamAPICall, IntPtr pCallback, int cubCallback, int iCallbackExpected, ref bool pbFailed);

		// Token: 0x060000C1 RID: 193
		public abstract uint GetIPCCallCount();

		// Token: 0x060000C2 RID: 194
		public abstract void SetWarningMessageHook(IntPtr pFunction);

		// Token: 0x060000C3 RID: 195
		public abstract bool IsOverlayEnabled();

		// Token: 0x060000C4 RID: 196
		public abstract bool BOverlayNeedsPresent();

		// Token: 0x060000C5 RID: 197
		public abstract ulong CheckFileSignature(string szFileName);

		// Token: 0x060000C6 RID: 198
		public abstract bool ShowGamepadTextInput(int eInputMode, int eLineInputMode, string pchDescription, uint unCharMax, string pchExistingText);

		// Token: 0x060000C7 RID: 199
		public abstract uint GetEnteredGamepadTextLength();

		// Token: 0x060000C8 RID: 200
		public abstract bool GetEnteredGamepadTextInput(string pchText, uint cchText);

		// Token: 0x060000C9 RID: 201
		public abstract string GetSteamUILanguage();

		// Token: 0x060000CA RID: 202
		public abstract bool IsSteamRunningInVR();

		// Token: 0x060000CB RID: 203
		public abstract void SetOverlayNotificationInset(int nHorizontalInset, int nVerticalInset);

		// Token: 0x060000CC RID: 204
		public abstract bool IsSteamInBigPictureMode();

		// Token: 0x060000CD RID: 205
		public abstract void StartVRDashboard();

		// Token: 0x060000CE RID: 206
		public abstract bool IsVRHeadsetStreamingEnabled();

		// Token: 0x060000CF RID: 207
		public abstract void SetVRHeadsetStreamingEnabled(bool bEnabled);
	}
}
