using System;
using Rewired;
using Rewired.Interfaces;
using Rewired.Internal;
using Rewired.Platforms;
using Rewired.Utils;
using UnityEngine;

// Token: 0x02000507 RID: 1287
internal sealed class ISRjdsIVwwOmsyIdQZPygQBSIDnW : IElementIdentifierTool
{
	// Token: 0x06003443 RID: 13379 RVA: 0x00036E7A File Offset: 0x0003507A
	public void Initialize(GUIText text)
	{
		this.HSXygroDbgcaPgDapOoyVfITTdAu = text;
	}

	// Token: 0x06003444 RID: 13380 RVA: 0x000C36D0 File Offset: 0x000C18D0
	public void Start()
	{
		string[] joystickNames = Input.GetJoystickNames();
		string text = "Detected " + joystickNames.Length.ToString() + " attached joysticks";
		if (joystickNames.Length != 0)
		{
			text += ":\n";
		}
		foreach (string text2 in joystickNames)
		{
			text = text + "\"" + text2 + "\"\n";
		}
		Logger.Log(text);
	}

	// Token: 0x06003445 RID: 13381 RVA: 0x000C373C File Offset: 0x000C193C
	public void Update()
	{
		if (Input.GetKeyDown(KeyCode.Equals) || Input.GetKeyDown(KeyCode.Plus) || Input.GetKeyDown(KeyCode.KeypadPlus))
		{
			this.vYQGCwLGRqkxUiVwUzpnGylAuqIg++;
		}
		if (Input.GetKeyDown(KeyCode.KeypadMinus) || Input.GetKeyDown(KeyCode.Minus))
		{
			this.vYQGCwLGRqkxUiVwUzpnGylAuqIg--;
		}
		if (this.vYQGCwLGRqkxUiVwUzpnGylAuqIg <= 0)
		{
			this.vYQGCwLGRqkxUiVwUzpnGylAuqIg = 16;
		}
		else if (this.vYQGCwLGRqkxUiVwUzpnGylAuqIg > 16)
		{
			this.vYQGCwLGRqkxUiVwUzpnGylAuqIg = 1;
		}
		this.fcPUWwvLvIlkFdFmsIroOxnEaCdkA = "Unity Joystick Element Identifier:\n\n";
		string[] joystickNames = Input.GetJoystickNames();
		if (joystickNames.Length != 0)
		{
			this.fcPUWwvLvIlkFdFmsIroOxnEaCdkA += "Connected joysticks:\n";
		}
		else
		{
			this.fcPUWwvLvIlkFdFmsIroOxnEaCdkA += "No joysticks detected.\n";
		}
		for (int i = 0; i < joystickNames.Length; i++)
		{
			this.fcPUWwvLvIlkFdFmsIroOxnEaCdkA = string.Concat(new string[]
			{
				this.fcPUWwvLvIlkFdFmsIroOxnEaCdkA,
				"[",
				i.ToString(),
				"] \"",
				joystickNames[i],
				"\""
			});
			if (UnityTools.platform == Platform.Linux && UnityTools.externalTools.LinuxInput_IsJoystickPreconfigured(joystickNames[i]))
			{
				this.fcPUWwvLvIlkFdFmsIroOxnEaCdkA += " [UNITY PRE-CONFIGURED]";
			}
			this.fcPUWwvLvIlkFdFmsIroOxnEaCdkA += "\n";
		}
		this.fcPUWwvLvIlkFdFmsIroOxnEaCdkA += "\n";
		this.fcPUWwvLvIlkFdFmsIroOxnEaCdkA = this.fcPUWwvLvIlkFdFmsIroOxnEaCdkA + "Current Unity Joystick Id: " + this.vYQGCwLGRqkxUiVwUzpnGylAuqIg.ToString() + "\n";
		this.fcPUWwvLvIlkFdFmsIroOxnEaCdkA += "(Press + or - to change monitored joystick id.)\n\n";
		for (int j = 0; j < 29; j++)
		{
			string text = "Axis " + j.ToString();
			float joystickAxisValueByJoystickId = UnityInputHelper.GetJoystickAxisValueByJoystickId(this.vYQGCwLGRqkxUiVwUzpnGylAuqIg, j);
			this.mRUzXRWwKznNlaoSqcWoKSnvEIbN(text, joystickAxisValueByJoystickId);
		}
		for (int k = 0; k < 20; k++)
		{
			string text2 = "Button " + k.ToString();
			bool joystickButtonValueByJoystickId = UnityInputHelper.GetJoystickButtonValueByJoystickId(this.vYQGCwLGRqkxUiVwUzpnGylAuqIg, k);
			this.mRUzXRWwKznNlaoSqcWoKSnvEIbN(text2, joystickButtonValueByJoystickId);
		}
		this.HSXygroDbgcaPgDapOoyVfITTdAu.text = this.fcPUWwvLvIlkFdFmsIroOxnEaCdkA;
	}

	// Token: 0x06003446 RID: 13382 RVA: 0x00011D31 File Offset: 0x0000FF31
	public void OnDestroy()
	{
	}

	// Token: 0x06003447 RID: 13383 RVA: 0x00036E83 File Offset: 0x00035083
	private void mRUzXRWwKznNlaoSqcWoKSnvEIbN(string A_1, object A_2)
	{
		this.fcPUWwvLvIlkFdFmsIroOxnEaCdkA = string.Concat(new string[]
		{
			this.fcPUWwvLvIlkFdFmsIroOxnEaCdkA,
			A_1,
			" = ",
			A_2.ToString(),
			"\n"
		});
	}

	// Token: 0x04001D56 RID: 7510
	private GUIText HSXygroDbgcaPgDapOoyVfITTdAu;

	// Token: 0x04001D57 RID: 7511
	private string fcPUWwvLvIlkFdFmsIroOxnEaCdkA;

	// Token: 0x04001D58 RID: 7512
	private int vYQGCwLGRqkxUiVwUzpnGylAuqIg = 1;
}
