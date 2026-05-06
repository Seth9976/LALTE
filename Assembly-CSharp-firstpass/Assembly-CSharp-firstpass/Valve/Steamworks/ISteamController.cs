using System;

namespace Valve.Steamworks
{
	// Token: 0x02000026 RID: 38
	public abstract class ISteamController
	{
		// Token: 0x0600020C RID: 524
		public abstract IntPtr GetIntPtr();

		// Token: 0x0600020D RID: 525
		public abstract bool Init();

		// Token: 0x0600020E RID: 526
		public abstract bool Shutdown();

		// Token: 0x0600020F RID: 527
		public abstract void RunFrame();

		// Token: 0x06000210 RID: 528
		public abstract int GetConnectedControllers(ref ulong handlesOut);

		// Token: 0x06000211 RID: 529
		public abstract bool ShowBindingPanel(ulong controllerHandle);

		// Token: 0x06000212 RID: 530
		public abstract ulong GetActionSetHandle(string pszActionSetName);

		// Token: 0x06000213 RID: 531
		public abstract void ActivateActionSet(ulong controllerHandle, ulong actionSetHandle);

		// Token: 0x06000214 RID: 532
		public abstract ulong GetCurrentActionSet(ulong controllerHandle);

		// Token: 0x06000215 RID: 533
		public abstract void ActivateActionSetLayer(ulong controllerHandle, ulong actionSetLayerHandle);

		// Token: 0x06000216 RID: 534
		public abstract void DeactivateActionSetLayer(ulong controllerHandle, ulong actionSetLayerHandle);

		// Token: 0x06000217 RID: 535
		public abstract void DeactivateAllActionSetLayers(ulong controllerHandle);

		// Token: 0x06000218 RID: 536
		public abstract int GetActiveActionSetLayers(ulong controllerHandle, ref ulong handlesOut);

		// Token: 0x06000219 RID: 537
		public abstract ulong GetDigitalActionHandle(string pszActionName);

		// Token: 0x0600021A RID: 538
		public abstract ControllerDigitalActionData_t GetDigitalActionData(ulong controllerHandle, ulong digitalActionHandle);

		// Token: 0x0600021B RID: 539
		public abstract int GetDigitalActionOrigins(ulong controllerHandle, ulong actionSetHandle, ulong digitalActionHandle, ref uint originsOut);

		// Token: 0x0600021C RID: 540
		public abstract ulong GetAnalogActionHandle(string pszActionName);

		// Token: 0x0600021D RID: 541
		public abstract ControllerAnalogActionData_t GetAnalogActionData(ulong controllerHandle, ulong analogActionHandle);

		// Token: 0x0600021E RID: 542
		public abstract int GetAnalogActionOrigins(ulong controllerHandle, ulong actionSetHandle, ulong analogActionHandle, ref uint originsOut);

		// Token: 0x0600021F RID: 543
		public abstract void StopAnalogActionMomentum(ulong controllerHandle, ulong eAction);

		// Token: 0x06000220 RID: 544
		public abstract void TriggerHapticPulse(ulong controllerHandle, uint eTargetPad, char usDurationMicroSec);

		// Token: 0x06000221 RID: 545
		public abstract void TriggerRepeatedHapticPulse(ulong controllerHandle, uint eTargetPad, char usDurationMicroSec, char usOffMicroSec, char unRepeat, uint nFlags);

		// Token: 0x06000222 RID: 546
		public abstract void TriggerVibration(ulong controllerHandle, char usLeftSpeed, char usRightSpeed);

		// Token: 0x06000223 RID: 547
		public abstract void SetLEDColor(ulong controllerHandle, byte nColorR, byte nColorG, byte nColorB, uint nFlags);

		// Token: 0x06000224 RID: 548
		public abstract int GetGamepadIndexForController(ulong ulControllerHandle);

		// Token: 0x06000225 RID: 549
		public abstract ulong GetControllerForGamepadIndex(int nIndex);

		// Token: 0x06000226 RID: 550
		public abstract ControllerMotionData_t GetMotionData(ulong controllerHandle);

		// Token: 0x06000227 RID: 551
		public abstract bool ShowDigitalActionOrigins(ulong controllerHandle, ulong digitalActionHandle, float flScale, float flXPosition, float flYPosition);

		// Token: 0x06000228 RID: 552
		public abstract bool ShowAnalogActionOrigins(ulong controllerHandle, ulong analogActionHandle, float flScale, float flXPosition, float flYPosition);

		// Token: 0x06000229 RID: 553
		public abstract string GetStringForActionOrigin(uint eOrigin);

		// Token: 0x0600022A RID: 554
		public abstract string GetGlyphForActionOrigin(uint eOrigin);

		// Token: 0x0600022B RID: 555
		public abstract uint GetInputTypeForHandle(ulong controllerHandle);
	}
}
