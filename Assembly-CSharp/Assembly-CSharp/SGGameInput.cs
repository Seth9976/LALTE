using System;
using System.Collections.Generic;
using Rewired;
using Rewired.ControllerExtensions;
using UnityEngine;

// Token: 0x020000B2 RID: 178
public class SGGameInput
{
	// Token: 0x060007CF RID: 1999 RVA: 0x0002FFCA File Offset: 0x0002E1CA
	public SGGameRumble.RUMBLEDEVICE DetermineRumbleDevice()
	{
		if (this.m_hDS4Controller == null)
		{
			return SGGameRumble.RUMBLEDEVICE.DEFAULT;
		}
		if (this.m_hDS4Controller is IDualSenseExtension)
		{
			return SGGameRumble.RUMBLEDEVICE.DUALSENSE;
		}
		return SGGameRumble.RUMBLEDEVICE.DUALSHOCK;
	}

	// Token: 0x060007D0 RID: 2000 RVA: 0x0002FFE6 File Offset: 0x0002E1E6
	public bool HasActiveJoystick()
	{
		return this.m_hJoystickInst != null;
	}

	// Token: 0x060007D1 RID: 2001 RVA: 0x0002FFF1 File Offset: 0x0002E1F1
	public SGGyroInput GetGyroInput()
	{
		return this.m_hGyroInput;
	}

	// Token: 0x060007D2 RID: 2002 RVA: 0x0002FFFC File Offset: 0x0002E1FC
	public void SetMouseEnabled(bool bValue)
	{
		Mouse mouse = ReInput.controllers.Mouse;
		if (mouse != null)
		{
			mouse.enabled = bValue;
		}
	}

	// Token: 0x060007D3 RID: 2003 RVA: 0x00030020 File Offset: 0x0002E220
	public void Init()
	{
		if (this.m_bInitiated)
		{
			return;
		}
		this.m_bInitiated = true;
		this.m_hRewiredParent = global::UnityEngine.Object.Instantiate(Resources.Load("pfRewired", typeof(GameObject))) as GameObject;
		this.m_hRewiredParent.name = "gameinput";
		this.m_hRewiredPlayer = ReInput.players.GetPlayer(0);
		ReInput.ControllerConnectedEvent += this.OnControllerConnected;
		ReInput.ControllerPreDisconnectEvent += this.OnPreControllerDisconnect;
		SGFW.GameRumble.Init();
		ReInput.configuration.maxJoysticksPerPlayer = 16;
		ReInput.controllers.AutoAssignJoysticks();
		this.m_hRewiredPlayer.controllers.AddLastActiveControllerChangedDelegate(new PlayerActiveControllerChangedDelegate(this.OnPlayerActiveControllerChanged));
		this.OnPlayerActiveControllerChanged(this.m_hRewiredPlayer, this.m_hRewiredPlayer.controllers.GetLastActiveController());
		this.m_hRewiredPlayer.AddInputEventDelegate(new Action<InputActionEventData>(this.OnButtonJustPressed), UpdateLoopType.Update, InputActionEventType.ButtonJustPressed);
	}

	// Token: 0x060007D4 RID: 2004 RVA: 0x00030115 File Offset: 0x0002E315
	private static void SetControllersEnabled(IEnumerator<Controller> hControllers, bool bValue)
	{
		while (hControllers.MoveNext())
		{
			Controller controller = hControllers.Current;
			controller.enabled = bValue;
		}
	}

	// Token: 0x060007D5 RID: 2005 RVA: 0x0003012D File Offset: 0x0002E32D
	public void SetInputEnabled(bool bValue)
	{
		if (this.m_bIsInputEnabled != bValue)
		{
			this.m_bIsInputEnabled = bValue;
			SGGameInput.SetControllersEnabled(ReInput.controllers.Controllers.GetEnumerator(), bValue);
		}
	}

	// Token: 0x060007D6 RID: 2006 RVA: 0x00030154 File Offset: 0x0002E354
	private void OnControllerConnected(ControllerStatusChangedEventArgs hArgs)
	{
		Controller controller = ReInput.controllers.GetController(hArgs.controllerType, hArgs.controllerId);
		if (controller != null)
		{
			controller.enabled = this.m_bIsInputEnabled;
		}
	}

	// Token: 0x060007D7 RID: 2007 RVA: 0x00030188 File Offset: 0x0002E388
	private void OnPreControllerDisconnect(ControllerStatusChangedEventArgs hArgs)
	{
		Controller controller = ReInput.controllers.GetController(hArgs.controllerType, hArgs.controllerId);
		if (controller != null && controller == this.m_hJoystickInst)
		{
			this.SetActiveControllerConnected(false);
		}
	}

	// Token: 0x060007D8 RID: 2008 RVA: 0x000301BF File Offset: 0x0002E3BF
	private void SetActiveControllerConnected(bool bValue)
	{
		if (this.m_bActiveControllerIsConnected != bValue)
		{
			this.m_bActiveControllerIsConnected = bValue;
		}
	}

	// Token: 0x060007D9 RID: 2009 RVA: 0x000301D1 File Offset: 0x0002E3D1
	public void ResetLaserEyesControllerColor()
	{
	}

	// Token: 0x060007DA RID: 2010 RVA: 0x000301D3 File Offset: 0x0002E3D3
	public void SetLaserEyesControllerTargetValue(float fTargetValue)
	{
	}

	// Token: 0x060007DB RID: 2011 RVA: 0x000301D5 File Offset: 0x0002E3D5
	public static bool GetControllerExtension<ExtensionType>(Controller hJoyStick, out ExtensionType hControllerExtensionOut) where ExtensionType : class
	{
		hControllerExtensionOut = hJoyStick.GetExtension<ExtensionType>();
		return hControllerExtensionOut != null;
	}

	// Token: 0x060007DC RID: 2012 RVA: 0x000301F4 File Offset: 0x0002E3F4
	private void OnPlayerActiveControllerChanged(Player player, Controller controller)
	{
		if (this.m_hDS4Controller != null)
		{
			this.m_hDS4Controller.StopVibration();
		}
		else if (this.m_hJoystickInst != null)
		{
			this.m_hJoystickInst.StopVibration();
		}
		if (controller != null && controller.type == ControllerType.Joystick && controller.isConnected)
		{
			Joystick joystick = controller as Joystick;
			this.m_hJoystickInst = joystick;
			SGGameInput.GetControllerExtension<IDualShock4Extension>(this.m_hJoystickInst, out this.m_hDS4Controller);
			this.m_hGyroInput.SetJoystick(joystick);
			return;
		}
		if (controller != null && controller.type == ControllerType.Mouse)
		{
			return;
		}
		this.m_hJoystickInst = null;
		this.m_hDS4Controller = null;
		this.m_hGyroInput.SetJoystick(null);
	}

	// Token: 0x060007DD RID: 2013 RVA: 0x00030291 File Offset: 0x0002E491
	public int GetActiveControllerPlatformIndex()
	{
		if (this.m_hJoystickInst != null)
		{
			return this.m_hJoystickInst.unityId - 1;
		}
		return -1;
	}

	// Token: 0x060007DE RID: 2014 RVA: 0x000302AA File Offset: 0x0002E4AA
	public float GetAxis(string sAxis, bool bRawInput = false)
	{
		if (this.m_hRewiredPlayer == null)
		{
			return 0f;
		}
		if (bRawInput)
		{
			return this.m_hRewiredPlayer.GetAxisRaw(sAxis);
		}
		return this.m_hRewiredPlayer.GetAxis(sAxis);
	}

	// Token: 0x060007DF RID: 2015 RVA: 0x000302D6 File Offset: 0x0002E4D6
	public bool GetButtonDown(string sButton)
	{
		return this.m_hRewiredPlayer != null && this.m_hRewiredPlayer.GetButtonDown(sButton);
	}

	// Token: 0x060007E0 RID: 2016 RVA: 0x000302EE File Offset: 0x0002E4EE
	public bool GetButtonUp(string sButton)
	{
		return this.m_hRewiredPlayer != null && this.m_hRewiredPlayer.GetButtonUp(sButton);
	}

	// Token: 0x060007E1 RID: 2017 RVA: 0x00030306 File Offset: 0x0002E506
	public bool GetShowMenuButtonDown()
	{
		return this.GetButtonDown("Menu");
	}

	// Token: 0x060007E2 RID: 2018 RVA: 0x00030318 File Offset: 0x0002E518
	public bool GetButton(string sButton)
	{
		return this.m_hRewiredPlayer != null && this.m_hRewiredPlayer.GetButton(sButton);
	}

	// Token: 0x060007E3 RID: 2019 RVA: 0x00030330 File Offset: 0x0002E530
	public void Reset()
	{
	}

	// Token: 0x060007E4 RID: 2020 RVA: 0x00030332 File Offset: 0x0002E532
	private static bool IsMouseValidForNewInput(Mouse hMouse)
	{
		return hMouse.GetAnyButton();
	}

	// Token: 0x060007E5 RID: 2021 RVA: 0x0003033F File Offset: 0x0002E53F
	public void OnUpdate(float fDeltaTime, float fTimeScaleIndependentDeltaTime)
	{
		this.m_hGyroInput.Update();
	}

	// Token: 0x060007E6 RID: 2022 RVA: 0x0003034C File Offset: 0x0002E54C
	public bool IsConfirmButtonDown()
	{
		return this.m_hRewiredPlayer.GetButtonDown(SGGameInput.l_sMenuConfirm);
	}

	// Token: 0x060007E7 RID: 2023 RVA: 0x0003035E File Offset: 0x0002E55E
	public bool HasConnectedController()
	{
		if (this.m_hRewiredPlayer != null)
		{
			int joystickCount = this.m_hRewiredPlayer.controllers.joystickCount;
			return this.m_bActiveControllerIsConnected;
		}
		return true;
	}

	// Token: 0x060007E8 RID: 2024 RVA: 0x00030381 File Offset: 0x0002E581
	private void OnButtonJustPressed(InputActionEventData data)
	{
		this.SetActiveControllerConnected(true);
	}

	// Token: 0x060007E9 RID: 2025 RVA: 0x0003038C File Offset: 0x0002E58C
	public void UpdateVibrationEnabled(bool bExternalEnabled)
	{
		this.m_bIsVibrationEnabledExternal = bExternalEnabled;
		bool flag = this.m_bIsVibrationEnabledExternal;
		if (this.m_hRewiredPlayer != null)
		{
			Controller lastActiveController = this.m_hRewiredPlayer.controllers.GetLastActiveController();
			if (lastActiveController != null && lastActiveController.type == ControllerType.Keyboard)
			{
				flag = false;
			}
		}
		if (SGPlatform.Instance.GetPauseRequestState() != SGPlatform.PauseRequestState.None)
		{
			flag = false;
		}
		object hThreadLock = this.m_hThreadLock;
		lock (hThreadLock)
		{
			this.m_bIsVibrationEnabled = flag;
		}
		if (!flag)
		{
			this.StopAllVibration();
		}
	}

	// Token: 0x060007EA RID: 2026 RVA: 0x00030418 File Offset: 0x0002E618
	public void SetVibration(Vector2 vCurrentRumble)
	{
		if (!this.m_bIsVibrationEnabled)
		{
			return;
		}
		if (this.m_hDS4Controller != null)
		{
			this.m_hDS4Controller.SetVibration(vCurrentRumble.x, vCurrentRumble.y);
			return;
		}
		if (this.m_hJoystickInst != null && this.m_hJoystickInst.supportsVibration)
		{
			this.m_hJoystickInst.SetVibration(vCurrentRumble.x, vCurrentRumble.y);
		}
	}

	// Token: 0x060007EB RID: 2027 RVA: 0x0003047C File Offset: 0x0002E67C
	public void SetHDVibration(Vector4 vSignatureValue, Vector4 vSignatureValueL, Vector4 vSignatureValueR)
	{
		object hThreadLock = this.m_hThreadLock;
		lock (hThreadLock)
		{
			bool bIsVibrationEnabled = this.m_bIsVibrationEnabled;
		}
	}

	// Token: 0x060007EC RID: 2028 RVA: 0x000304C0 File Offset: 0x0002E6C0
	public void StopAllVibration()
	{
		if (this.m_hDS4Controller != null)
		{
			this.m_hDS4Controller.StopVibration();
			return;
		}
		if (this.m_hJoystickInst != null)
		{
			this.m_hJoystickInst.StopVibration();
		}
	}

	// Token: 0x0400086A RID: 2154
	private bool m_bInitiated;

	// Token: 0x0400086B RID: 2155
	private Player m_hRewiredPlayer;

	// Token: 0x0400086C RID: 2156
	private GameObject m_hRewiredParent;

	// Token: 0x0400086D RID: 2157
	private Joystick m_hJoystickInst;

	// Token: 0x0400086E RID: 2158
	private IDualShock4Extension m_hDS4Controller;

	// Token: 0x0400086F RID: 2159
	private object m_hThreadLock = new object();

	// Token: 0x04000870 RID: 2160
	private SGGyroInput m_hGyroInput = new SGGyroInput();

	// Token: 0x04000871 RID: 2161
	private bool m_bActiveControllerIsConnected = true;

	// Token: 0x04000872 RID: 2162
	private bool m_bIsInputEnabled = true;

	// Token: 0x04000873 RID: 2163
	private bool m_bIsVibrationEnabledExternal;

	// Token: 0x04000874 RID: 2164
	private bool m_bIsVibrationEnabled;

	// Token: 0x04000875 RID: 2165
	private static readonly string l_sMenuConfirm = "Dialog_Confirm";
}
