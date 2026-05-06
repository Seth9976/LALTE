using System;
using System.Collections.Generic;
using Rewired.ControllerExtensions;
using UnityEngine;

namespace Rewired.Interfaces
{
	// Token: 0x02000217 RID: 535
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	internal interface ISteamControllerInternal
	{
		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06001948 RID: 6472
		int MaxActionSourceCount { get; }

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06001949 RID: 6473
		bool IsConnected { get; }

		// Token: 0x0600194A RID: 6474
		string GetActionSetName(ulong handle);

		// Token: 0x0600194B RID: 6475
		string GetDigitalActionName(ulong handle);

		// Token: 0x0600194C RID: 6476
		string GetAnalogActionName(ulong handle);

		// Token: 0x0600194D RID: 6477
		ulong GetActionSetHandle(ref string actionSetName);

		// Token: 0x0600194E RID: 6478
		ulong GetDigitalActionHandle(ref string actionName);

		// Token: 0x0600194F RID: 6479
		ulong GetAnalogActionHandle(ref string actionName);

		// Token: 0x06001950 RID: 6480
		bool GetDigitalActionValue(ulong actionHandle);

		// Token: 0x06001951 RID: 6481
		bool GetDigitalActionValue(ref string actionName);

		// Token: 0x06001952 RID: 6482
		Vector2 GetAnalogActionValue(ulong actionHandle);

		// Token: 0x06001953 RID: 6483
		Vector2 GetAnalogActionValue(ref string actionName);

		// Token: 0x06001954 RID: 6484
		bool SetActiveActionSet(ulong actionSetHandle);

		// Token: 0x06001955 RID: 6485
		bool SetActiveActionSet(ref string actionSetName);

		// Token: 0x06001956 RID: 6486
		ulong GetActiveActionSetHandle();

		// Token: 0x06001957 RID: 6487
		string GetActiveActionSetName();

		// Token: 0x06001958 RID: 6488
		void ShowBindingPanel();

		// Token: 0x06001959 RID: 6489
		void SetHapticPulse(SteamControllerPadType targetPad, float durationSeconds);

		// Token: 0x0600195A RID: 6490
		void SetHapticPulse(SteamControllerPadType targetPad, ushort durationMicroSeconds);

		// Token: 0x0600195B RID: 6491
		IList<SteamControllerActionOrigin> GetDigitalActionOrigins(ref string actionSetName, ref string actionName);

		// Token: 0x0600195C RID: 6492
		IList<SteamControllerActionOrigin> GetDigitalActionOrigins(ulong actionSetHandle, ulong actionHandle);

		// Token: 0x0600195D RID: 6493
		IList<SteamControllerActionOrigin> GetAnalogActionOrigins(ref string actionSetName, ref string actionName);

		// Token: 0x0600195E RID: 6494
		IList<SteamControllerActionOrigin> GetAnalogActionOrigins(ulong actionSetHandle, ulong actionHandle);
	}
}
