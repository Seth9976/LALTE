using System;
using System.Diagnostics;
using UnityEngine;

// Token: 0x020000AA RID: 170
public static class SGCurrentRenderSettingsTracker
{
	// Token: 0x06000791 RID: 1937 RVA: 0x0002EF12 File Offset: 0x0002D112
	[Conditional("UNITY_EDITOR")]
	public static void SetRenderSetting(Camera hCamera, SGCurrentRenderSettingsTracker.SettingType nType, global::UnityEngine.Object hRenderSetting)
	{
	}

	// Token: 0x06000792 RID: 1938 RVA: 0x0002EF14 File Offset: 0x0002D114
	[Conditional("UNITY_EDITOR")]
	public static void SetGameViewRenderSetting(SGCurrentRenderSettingsTracker.SettingType nType, global::UnityEngine.Object hRenderSetting)
	{
	}

	// Token: 0x06000793 RID: 1939 RVA: 0x0002EF16 File Offset: 0x0002D116
	[Conditional("UNITY_EDITOR")]
	public static void SetMiniViewResolution(GameplaySettings.MiniViewResolution nMiniViewResolution)
	{
	}

	// Token: 0x06000794 RID: 1940 RVA: 0x0002EF18 File Offset: 0x0002D118
	[Conditional("UNITY_EDITOR")]
	public static void SetMiniViewResolutionOverride(string sOverrideType)
	{
	}

	// Token: 0x06000795 RID: 1941 RVA: 0x0002EF1A File Offset: 0x0002D11A
	[Conditional("UNITY_EDITOR")]
	public static void OnUnload()
	{
	}

	// Token: 0x0200029D RID: 669
	public enum SettingType
	{
		// Token: 0x0400232E RID: 9006
		RenderSettings,
		// Token: 0x0400232F RID: 9007
		CameraZone,
		// Token: 0x04002330 RID: 9008
		CameraZoneMiniView,
		// Token: 0x04002331 RID: 9009
		CameraRoom,
		// Token: 0x04002332 RID: 9010
		Count
	}
}
