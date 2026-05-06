using System;
using System.Collections.Generic;
using System.ComponentModel;
using Rewired.Internal;
using Rewired.Internal.Windows;
using Rewired.Utils.Interfaces;
using Rewired.Utils.Platforms.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace Rewired.Utils
{
	// Token: 0x020001C2 RID: 450
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ExternalTools : IExternalTools
	{
		// Token: 0x1700025D RID: 605
		// (get) Token: 0x0600191A RID: 6426 RVA: 0x000D9E0D File Offset: 0x000D800D
		// (set) Token: 0x0600191B RID: 6427 RVA: 0x000D9E14 File Offset: 0x000D8014
		public static Func<object> getPlatformInitializerDelegate
		{
			get
			{
				return ExternalTools._getPlatformInitializerDelegate;
			}
			set
			{
				ExternalTools._getPlatformInitializerDelegate = value;
			}
		}

		// Token: 0x0600191D RID: 6429 RVA: 0x000D9E24 File Offset: 0x000D8024
		public void Destroy()
		{
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x0600191E RID: 6430 RVA: 0x000D9E26 File Offset: 0x000D8026
		public bool isEditorPaused
		{
			get
			{
				return this._isEditorPaused;
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600191F RID: 6431 RVA: 0x000D9E2E File Offset: 0x000D802E
		// (remove) Token: 0x06001920 RID: 6432 RVA: 0x000D9E47 File Offset: 0x000D8047
		public event Action<bool> EditorPausedStateChangedEvent
		{
			add
			{
				this._EditorPausedStateChangedEvent = (Action<bool>)Delegate.Combine(this._EditorPausedStateChangedEvent, value);
			}
			remove
			{
				this._EditorPausedStateChangedEvent = (Action<bool>)Delegate.Remove(this._EditorPausedStateChangedEvent, value);
			}
		}

		// Token: 0x06001921 RID: 6433 RVA: 0x000D9E60 File Offset: 0x000D8060
		public object GetPlatformInitializer()
		{
			return Main.GetPlatformInitializer();
		}

		// Token: 0x06001922 RID: 6434 RVA: 0x000D9E67 File Offset: 0x000D8067
		public string GetFocusedEditorWindowTitle()
		{
			return string.Empty;
		}

		// Token: 0x06001923 RID: 6435 RVA: 0x000D9E6E File Offset: 0x000D806E
		public bool IsEditorSceneViewFocused()
		{
			return false;
		}

		// Token: 0x06001924 RID: 6436 RVA: 0x000D9E71 File Offset: 0x000D8071
		public bool LinuxInput_IsJoystickPreconfigured(string name)
		{
			return false;
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06001925 RID: 6437 RVA: 0x000D9E74 File Offset: 0x000D8074
		// (remove) Token: 0x06001926 RID: 6438 RVA: 0x000D9EAC File Offset: 0x000D80AC
		public event Action<uint, bool> XboxOneInput_OnGamepadStateChange;

		// Token: 0x06001927 RID: 6439 RVA: 0x000D9EE1 File Offset: 0x000D80E1
		public int XboxOneInput_GetUserIdForGamepad(uint id)
		{
			return 0;
		}

		// Token: 0x06001928 RID: 6440 RVA: 0x000D9EE4 File Offset: 0x000D80E4
		public ulong XboxOneInput_GetControllerId(uint unityJoystickId)
		{
			return 0UL;
		}

		// Token: 0x06001929 RID: 6441 RVA: 0x000D9EE8 File Offset: 0x000D80E8
		public bool XboxOneInput_IsGamepadActive(uint unityJoystickId)
		{
			return false;
		}

		// Token: 0x0600192A RID: 6442 RVA: 0x000D9EEB File Offset: 0x000D80EB
		public string XboxOneInput_GetControllerType(ulong xboxControllerId)
		{
			return string.Empty;
		}

		// Token: 0x0600192B RID: 6443 RVA: 0x000D9EF2 File Offset: 0x000D80F2
		public uint XboxOneInput_GetJoystickId(ulong xboxControllerId)
		{
			return 0U;
		}

		// Token: 0x0600192C RID: 6444 RVA: 0x000D9EF5 File Offset: 0x000D80F5
		public void XboxOne_Gamepad_UpdatePlugin()
		{
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x000D9EF7 File Offset: 0x000D80F7
		public bool XboxOne_Gamepad_SetGamepadVibration(ulong xboxOneJoystickId, float leftMotor, float rightMotor, float leftTriggerLevel, float rightTriggerLevel)
		{
			return false;
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x000D9EFA File Offset: 0x000D80FA
		public void XboxOne_Gamepad_PulseVibrateMotor(ulong xboxOneJoystickId, int motorInt, float startLevel, float endLevel, ulong durationMS)
		{
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x000D9EFC File Offset: 0x000D80FC
		public void GetDeviceVIDPIDs(out List<int> vids, out List<int> pids)
		{
			vids = new List<int>();
			pids = new List<int>();
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x000D9F0C File Offset: 0x000D810C
		public int GetAndroidAPILevel()
		{
			return -1;
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x000D9F0F File Offset: 0x000D810F
		public void WindowsStandalone_ForwardRawInput(IntPtr rawInputHeaderIndices, IntPtr rawInputDataIndices, uint indicesCount, IntPtr rawInputData, uint rawInputDataSize)
		{
			Functions.ForwardRawInput(rawInputHeaderIndices, rawInputDataIndices, indicesCount, rawInputData, rawInputDataSize);
		}

		// Token: 0x06001932 RID: 6450 RVA: 0x000D9F1D File Offset: 0x000D811D
		public bool UnityUI_Graphic_GetRaycastTarget(object graphic)
		{
			return !(graphic as Graphic == null) && (graphic as Graphic).raycastTarget;
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x000D9F3A File Offset: 0x000D813A
		public void UnityUI_Graphic_SetRaycastTarget(object graphic, bool value)
		{
			if (graphic as Graphic == null)
			{
				return;
			}
			(graphic as Graphic).raycastTarget = value;
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06001934 RID: 6452 RVA: 0x000D9F57 File Offset: 0x000D8157
		public bool UnityInput_IsTouchPressureSupported
		{
			get
			{
				return Input.touchPressureSupported;
			}
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x000D9F5E File Offset: 0x000D815E
		public float UnityInput_GetTouchPressure(ref Touch touch)
		{
			return touch.pressure;
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x000D9F66 File Offset: 0x000D8166
		public float UnityInput_GetTouchMaximumPossiblePressure(ref Touch touch)
		{
			return touch.maximumPossiblePressure;
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x000D9F6E File Offset: 0x000D816E
		public IControllerTemplate CreateControllerTemplate(Guid typeGuid, object payload)
		{
			return ControllerTemplateFactory.Create(typeGuid, payload);
		}

		// Token: 0x06001938 RID: 6456 RVA: 0x000D9F77 File Offset: 0x000D8177
		public Type[] GetControllerTemplateTypes()
		{
			return ControllerTemplateFactory.templateTypes;
		}

		// Token: 0x06001939 RID: 6457 RVA: 0x000D9F7E File Offset: 0x000D817E
		public Type[] GetControllerTemplateInterfaceTypes()
		{
			return ControllerTemplateFactory.templateInterfaceTypes;
		}

		// Token: 0x04001E6D RID: 7789
		private static Func<object> _getPlatformInitializerDelegate;

		// Token: 0x04001E6E RID: 7790
		private bool _isEditorPaused;

		// Token: 0x04001E6F RID: 7791
		private Action<bool> _EditorPausedStateChangedEvent;
	}
}
