using System;
using System.Runtime.InteropServices;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000041 RID: 65
	public class CSteamController : ISteamController
	{
		// Token: 0x0600050C RID: 1292 RVA: 0x00005510 File Offset: 0x00003710
		public CSteamController(IntPtr SteamController)
		{
			this.m_pSteamController = SteamController;
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0000551F File Offset: 0x0000371F
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamController;
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00005527 File Offset: 0x00003727
		private void CheckIfUsable()
		{
			if (this.m_pSteamController == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00005546 File Offset: 0x00003746
		public override bool Init()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamController_Init(this.m_pSteamController);
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00005559 File Offset: 0x00003759
		public override bool Shutdown()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamController_Shutdown(this.m_pSteamController);
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0000556C File Offset: 0x0000376C
		public override void RunFrame()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamController_RunFrame(this.m_pSteamController);
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0000557F File Offset: 0x0000377F
		public override int GetConnectedControllers(ref ulong handlesOut)
		{
			this.CheckIfUsable();
			handlesOut = 0UL;
			return NativeEntrypoints.SteamAPI_ISteamController_GetConnectedControllers(this.m_pSteamController, ref handlesOut);
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00005597 File Offset: 0x00003797
		public override bool ShowBindingPanel(ulong controllerHandle)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamController_ShowBindingPanel(this.m_pSteamController, controllerHandle);
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x000055AB File Offset: 0x000037AB
		public override ulong GetActionSetHandle(string pszActionSetName)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamController_GetActionSetHandle(this.m_pSteamController, pszActionSetName);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x000055BF File Offset: 0x000037BF
		public override void ActivateActionSet(ulong controllerHandle, ulong actionSetHandle)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamController_ActivateActionSet(this.m_pSteamController, controllerHandle, actionSetHandle);
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x000055D4 File Offset: 0x000037D4
		public override ulong GetCurrentActionSet(ulong controllerHandle)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamController_GetCurrentActionSet(this.m_pSteamController, controllerHandle);
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x000055E8 File Offset: 0x000037E8
		public override void ActivateActionSetLayer(ulong controllerHandle, ulong actionSetLayerHandle)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamController_ActivateActionSetLayer(this.m_pSteamController, controllerHandle, actionSetLayerHandle);
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x000055FD File Offset: 0x000037FD
		public override void DeactivateActionSetLayer(ulong controllerHandle, ulong actionSetLayerHandle)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamController_DeactivateActionSetLayer(this.m_pSteamController, controllerHandle, actionSetLayerHandle);
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00005612 File Offset: 0x00003812
		public override void DeactivateAllActionSetLayers(ulong controllerHandle)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamController_DeactivateAllActionSetLayers(this.m_pSteamController, controllerHandle);
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00005626 File Offset: 0x00003826
		public override int GetActiveActionSetLayers(ulong controllerHandle, ref ulong handlesOut)
		{
			this.CheckIfUsable();
			handlesOut = 0UL;
			return NativeEntrypoints.SteamAPI_ISteamController_GetActiveActionSetLayers(this.m_pSteamController, controllerHandle, ref handlesOut);
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0000563F File Offset: 0x0000383F
		public override ulong GetDigitalActionHandle(string pszActionName)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamController_GetDigitalActionHandle(this.m_pSteamController, pszActionName);
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00005653 File Offset: 0x00003853
		public override ControllerDigitalActionData_t GetDigitalActionData(ulong controllerHandle, ulong digitalActionHandle)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamController_GetDigitalActionData(this.m_pSteamController, controllerHandle, digitalActionHandle);
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00005668 File Offset: 0x00003868
		public override int GetDigitalActionOrigins(ulong controllerHandle, ulong actionSetHandle, ulong digitalActionHandle, ref uint originsOut)
		{
			this.CheckIfUsable();
			originsOut = 0U;
			return NativeEntrypoints.SteamAPI_ISteamController_GetDigitalActionOrigins(this.m_pSteamController, controllerHandle, actionSetHandle, digitalActionHandle, ref originsOut);
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00005684 File Offset: 0x00003884
		public override ulong GetAnalogActionHandle(string pszActionName)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamController_GetAnalogActionHandle(this.m_pSteamController, pszActionName);
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00005698 File Offset: 0x00003898
		public override ControllerAnalogActionData_t GetAnalogActionData(ulong controllerHandle, ulong analogActionHandle)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamController_GetAnalogActionData(this.m_pSteamController, controllerHandle, analogActionHandle);
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x000056AD File Offset: 0x000038AD
		public override int GetAnalogActionOrigins(ulong controllerHandle, ulong actionSetHandle, ulong analogActionHandle, ref uint originsOut)
		{
			this.CheckIfUsable();
			originsOut = 0U;
			return NativeEntrypoints.SteamAPI_ISteamController_GetAnalogActionOrigins(this.m_pSteamController, controllerHandle, actionSetHandle, analogActionHandle, ref originsOut);
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x000056C9 File Offset: 0x000038C9
		public override void StopAnalogActionMomentum(ulong controllerHandle, ulong eAction)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamController_StopAnalogActionMomentum(this.m_pSteamController, controllerHandle, eAction);
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x000056DE File Offset: 0x000038DE
		public override void TriggerHapticPulse(ulong controllerHandle, uint eTargetPad, char usDurationMicroSec)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamController_TriggerHapticPulse(this.m_pSteamController, controllerHandle, eTargetPad, usDurationMicroSec);
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x000056F4 File Offset: 0x000038F4
		public override void TriggerRepeatedHapticPulse(ulong controllerHandle, uint eTargetPad, char usDurationMicroSec, char usOffMicroSec, char unRepeat, uint nFlags)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamController_TriggerRepeatedHapticPulse(this.m_pSteamController, controllerHandle, eTargetPad, usDurationMicroSec, usOffMicroSec, unRepeat, nFlags);
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00005710 File Offset: 0x00003910
		public override void TriggerVibration(ulong controllerHandle, char usLeftSpeed, char usRightSpeed)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamController_TriggerVibration(this.m_pSteamController, controllerHandle, usLeftSpeed, usRightSpeed);
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00005726 File Offset: 0x00003926
		public override void SetLEDColor(ulong controllerHandle, byte nColorR, byte nColorG, byte nColorB, uint nFlags)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamController_SetLEDColor(this.m_pSteamController, controllerHandle, nColorR, nColorG, nColorB, nFlags);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00005740 File Offset: 0x00003940
		public override int GetGamepadIndexForController(ulong ulControllerHandle)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamController_GetGamepadIndexForController(this.m_pSteamController, ulControllerHandle);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00005754 File Offset: 0x00003954
		public override ulong GetControllerForGamepadIndex(int nIndex)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamController_GetControllerForGamepadIndex(this.m_pSteamController, nIndex);
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00005768 File Offset: 0x00003968
		public override ControllerMotionData_t GetMotionData(ulong controllerHandle)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamController_GetMotionData(this.m_pSteamController, controllerHandle);
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0000577C File Offset: 0x0000397C
		public override bool ShowDigitalActionOrigins(ulong controllerHandle, ulong digitalActionHandle, float flScale, float flXPosition, float flYPosition)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamController_ShowDigitalActionOrigins(this.m_pSteamController, controllerHandle, digitalActionHandle, flScale, flXPosition, flYPosition);
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00005796 File Offset: 0x00003996
		public override bool ShowAnalogActionOrigins(ulong controllerHandle, ulong analogActionHandle, float flScale, float flXPosition, float flYPosition)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamController_ShowAnalogActionOrigins(this.m_pSteamController, controllerHandle, analogActionHandle, flScale, flXPosition, flYPosition);
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x000057B0 File Offset: 0x000039B0
		public override string GetStringForActionOrigin(uint eOrigin)
		{
			this.CheckIfUsable();
			return Marshal.PtrToStringAnsi(NativeEntrypoints.SteamAPI_ISteamController_GetStringForActionOrigin(this.m_pSteamController, eOrigin));
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x000057C9 File Offset: 0x000039C9
		public override string GetGlyphForActionOrigin(uint eOrigin)
		{
			this.CheckIfUsable();
			return Marshal.PtrToStringAnsi(NativeEntrypoints.SteamAPI_ISteamController_GetGlyphForActionOrigin(this.m_pSteamController, eOrigin));
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x000057E2 File Offset: 0x000039E2
		public override uint GetInputTypeForHandle(ulong controllerHandle)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamController_GetInputTypeForHandle(this.m_pSteamController, controllerHandle);
		}

		// Token: 0x0400003E RID: 62
		private IntPtr m_pSteamController;
	}
}
