using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rewired.Utils.Interfaces
{
	// Token: 0x020004E4 RID: 1252
	public interface IExternalTools
	{
		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x060033A5 RID: 13221
		bool isEditorPaused { get; }

		// Token: 0x14000072 RID: 114
		// (add) Token: 0x060033A6 RID: 13222
		// (remove) Token: 0x060033A7 RID: 13223
		event Action<bool> EditorPausedStateChangedEvent;

		// Token: 0x060033A8 RID: 13224
		void Destroy();

		// Token: 0x060033A9 RID: 13225
		object GetPlatformInitializer();

		// Token: 0x060033AA RID: 13226
		string GetFocusedEditorWindowTitle();

		// Token: 0x060033AB RID: 13227
		bool IsEditorSceneViewFocused();

		// Token: 0x060033AC RID: 13228
		bool LinuxInput_IsJoystickPreconfigured(string name);

		// Token: 0x060033AD RID: 13229
		int XboxOneInput_GetUserIdForGamepad(uint id);

		// Token: 0x060033AE RID: 13230
		ulong XboxOneInput_GetControllerId(uint unityJoystickId);

		// Token: 0x14000073 RID: 115
		// (add) Token: 0x060033AF RID: 13231
		// (remove) Token: 0x060033B0 RID: 13232
		event Action<uint, bool> XboxOneInput_OnGamepadStateChange;

		// Token: 0x060033B1 RID: 13233
		bool XboxOneInput_IsGamepadActive(uint unityJoystickId);

		// Token: 0x060033B2 RID: 13234
		string XboxOneInput_GetControllerType(ulong xboxControllerId);

		// Token: 0x060033B3 RID: 13235
		uint XboxOneInput_GetJoystickId(ulong xboxControllerId);

		// Token: 0x060033B4 RID: 13236
		void XboxOne_Gamepad_UpdatePlugin();

		// Token: 0x060033B5 RID: 13237
		bool XboxOne_Gamepad_SetGamepadVibration(ulong xboxOneJoystickId, float leftMotor, float rightMotor, float leftTriggerLevel, float rightTriggerLevel);

		// Token: 0x060033B6 RID: 13238
		void XboxOne_Gamepad_PulseVibrateMotor(ulong xboxOneJoystickId, int motor, float startLevel, float endLevel, ulong durationMS);

		// Token: 0x060033B7 RID: 13239
		void GetDeviceVIDPIDs(out List<int> vids, out List<int> pids);

		// Token: 0x060033B8 RID: 13240
		int GetAndroidAPILevel();

		// Token: 0x060033B9 RID: 13241
		void WindowsStandalone_ForwardRawInput(IntPtr rawInputHeaderIndices, IntPtr rawInputDataIndices, uint indicesCount, IntPtr rawInputData, uint rawInputDataSize);

		// Token: 0x060033BA RID: 13242
		bool UnityUI_Graphic_GetRaycastTarget(object graphic);

		// Token: 0x060033BB RID: 13243
		void UnityUI_Graphic_SetRaycastTarget(object graphic, bool value);

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x060033BC RID: 13244
		bool UnityInput_IsTouchPressureSupported { get; }

		// Token: 0x060033BD RID: 13245
		float UnityInput_GetTouchPressure(ref Touch touch);

		// Token: 0x060033BE RID: 13246
		float UnityInput_GetTouchMaximumPossiblePressure(ref Touch touch);

		// Token: 0x060033BF RID: 13247
		IControllerTemplate CreateControllerTemplate(Guid typeGuid, object payload);

		// Token: 0x060033C0 RID: 13248
		Type[] GetControllerTemplateTypes();

		// Token: 0x060033C1 RID: 13249
		Type[] GetControllerTemplateInterfaceTypes();
	}
}
