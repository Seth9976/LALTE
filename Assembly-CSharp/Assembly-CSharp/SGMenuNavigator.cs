using System;
using UnityEngine;

// Token: 0x020000B3 RID: 179
public class SGMenuNavigator
{
	// Token: 0x060007EE RID: 2030 RVA: 0x000304F8 File Offset: 0x0002E6F8
	public SGMenuNavigator(SGMenuNavigator.SelectionWrapMode nWrapMode = SGMenuNavigator.SelectionWrapMode.Clamp)
	{
		this.m_nSelectionWrapMode = nWrapMode;
	}

	// Token: 0x060007EF RID: 2031 RVA: 0x00030568 File Offset: 0x0002E768
	public SGMenuNavigator(SGMenuNavigator.SelectionWrapMode nWrapMode, Vector2Int vNumOptions)
	{
		this.m_nSelectionWrapMode = nWrapMode;
		this.SetNumOptions(vNumOptions.x, vNumOptions.y);
	}

	// Token: 0x060007F0 RID: 2032 RVA: 0x000305EA File Offset: 0x0002E7EA
	public SGMenuNavigator.SelectionWrapMode GetWrapMode()
	{
		return this.m_nSelectionWrapMode;
	}

	// Token: 0x060007F1 RID: 2033 RVA: 0x000305F2 File Offset: 0x0002E7F2
	public void SetSelectionWrapMode(SGMenuNavigator.SelectionWrapMode nSelectionWrapMode)
	{
		this.m_nSelectionWrapMode = nSelectionWrapMode;
	}

	// Token: 0x060007F2 RID: 2034 RVA: 0x000305FB File Offset: 0x0002E7FB
	public void SetAdditionalRightInput(string sAdditionalRightInput)
	{
		this.m_sAdditionalRightInput = sAdditionalRightInput;
	}

	// Token: 0x060007F3 RID: 2035 RVA: 0x00030604 File Offset: 0x0002E804
	public void ResetCustomInputRepeatTime()
	{
		this.m_bCustomInputRepeatTime = false;
	}

	// Token: 0x060007F4 RID: 2036 RVA: 0x0003060D File Offset: 0x0002E80D
	public void SetCustomInputRepeatTime(float fRepeatTimeInitial, float fRepeatTimeNext)
	{
		this.m_bCustomInputRepeatTime = true;
		this.m_fCustomInputRepeatTimeInitial = fRepeatTimeInitial;
		this.m_fCustomInputRepeatTimeNext = fRepeatTimeNext;
	}

	// Token: 0x060007F5 RID: 2037 RVA: 0x00030624 File Offset: 0x0002E824
	public void GetInputRepeatTime(out float fRepeatTimeInitial, out float fRepeatTimeNext)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bCustomInputRepeatTime)
		{
			fRepeatTimeInitial = this.m_fCustomInputRepeatTimeInitial;
			fRepeatTimeNext = this.m_fCustomInputRepeatTimeNext;
			return;
		}
		if (interactShared != null)
		{
			fRepeatTimeInitial = interactShared.inputRepeatTimeInitial;
			fRepeatTimeNext = interactShared.inputRepeatTimeNext;
			return;
		}
		fRepeatTimeInitial = (fRepeatTimeNext = float.MaxValue);
	}

	// Token: 0x060007F6 RID: 2038 RVA: 0x00030676 File Offset: 0x0002E876
	public void SetInputString(string sLeft, string sRight, string sUp, string sDown)
	{
		this.m_sUp = sUp;
		this.m_sDown = sDown;
		this.m_sLeft = sLeft;
		this.m_sRight = sRight;
	}

	// Token: 0x060007F7 RID: 2039 RVA: 0x00030698 File Offset: 0x0002E898
	public void SetNumOptions(int x, int y)
	{
		this.m_vOptions.x = x;
		this.m_vOptions.y = y;
		this.m_vOptionsClamp.x = Mathf.Max(0, x - 1);
		this.m_vOptionsClamp.y = Mathf.Max(0, y - 1);
		if (this.m_vSelected.x != -1)
		{
			this.m_vSelected.x = Mathf.Clamp(this.m_vSelected.x, 0, this.m_vOptionsClamp.x);
		}
		if (this.m_vSelected.y != -1)
		{
			this.m_vSelected.y = Mathf.Clamp(this.m_vSelected.y, 0, this.m_vOptionsClamp.y);
		}
	}

	// Token: 0x060007F8 RID: 2040 RVA: 0x00030750 File Offset: 0x0002E950
	public void SetSelected(int x, int y)
	{
		this.m_vSelected.x = x;
		this.m_vSelected.y = y;
		this.m_vSelected.Clamp(Vector2Int.zero, this.m_vOptionsClamp);
		if (x == -1)
		{
			this.m_vSelected.x = -1;
		}
		if (y == -1)
		{
			this.m_vSelected.y = -1;
		}
	}

	// Token: 0x060007F9 RID: 2041 RVA: 0x000307AC File Offset: 0x0002E9AC
	public int GetSelectedIndex()
	{
		if (this.m_vOptions.x == 0)
		{
			return this.m_vSelected.y;
		}
		if (this.m_vOptions.y == 0)
		{
			return this.m_vSelected.x;
		}
		return this.m_vSelected.x + this.m_vSelected.y * this.m_vOptions.x;
	}

	// Token: 0x060007FA RID: 2042 RVA: 0x0003080E File Offset: 0x0002EA0E
	public int GetOptionCountX()
	{
		return Mathf.Max(1, this.m_vOptions.x);
	}

	// Token: 0x060007FB RID: 2043 RVA: 0x00030821 File Offset: 0x0002EA21
	public int GetOptionCountY()
	{
		return Mathf.Max(1, this.m_vOptions.y);
	}

	// Token: 0x060007FC RID: 2044 RVA: 0x00030834 File Offset: 0x0002EA34
	public int GetOptionCount()
	{
		return Mathf.Max(this.m_vOptions.x, 1) * Mathf.Max(this.m_vOptions.y, 1);
	}

	// Token: 0x060007FD RID: 2045 RVA: 0x0003085C File Offset: 0x0002EA5C
	public void SetSelectedIndex(int nIndex)
	{
		if (this.m_vOptions.x == 0)
		{
			this.m_vSelected.y = nIndex;
			return;
		}
		if (this.m_vOptions.y == 0)
		{
			this.m_vSelected.x = nIndex;
			return;
		}
		this.m_vSelected.x = nIndex % this.m_vOptions.x;
		this.m_vSelected.y = nIndex / this.m_vOptions.x;
	}

	// Token: 0x060007FE RID: 2046 RVA: 0x000308CD File Offset: 0x0002EACD
	public void SetSelectedX(int x)
	{
		this.SetSelected(x, 0);
	}

	// Token: 0x060007FF RID: 2047 RVA: 0x000308D7 File Offset: 0x0002EAD7
	public void SetSelectedY(int y)
	{
		this.SetSelected(0, y);
	}

	// Token: 0x06000800 RID: 2048 RVA: 0x000308E1 File Offset: 0x0002EAE1
	public int GetSelectedX()
	{
		return this.m_vSelected.x;
	}

	// Token: 0x06000801 RID: 2049 RVA: 0x000308EE File Offset: 0x0002EAEE
	public int GetSelectedY()
	{
		return this.m_vSelected.y;
	}

	// Token: 0x06000802 RID: 2050 RVA: 0x000308FB File Offset: 0x0002EAFB
	public Vector2Int GetSelected()
	{
		return this.m_vSelected;
	}

	// Token: 0x06000803 RID: 2051 RVA: 0x00030903 File Offset: 0x0002EB03
	public void Reset()
	{
		this.m_nRepeatCount = 0;
		this.m_fTimeUntilRepeat = -1f;
		this.m_nLastInputDir = SGMenuNavigator.INPUTDIR.NONE;
		this.m_bWaitForAdditionalRightRelease = true;
	}

	// Token: 0x06000804 RID: 2052 RVA: 0x00030925 File Offset: 0x0002EB25
	public void SetInputDelay(float fInputDelay)
	{
		this.m_fInputDelay = fInputDelay;
	}

	// Token: 0x06000805 RID: 2053 RVA: 0x0003092E File Offset: 0x0002EB2E
	public void RequireReleasedInput()
	{
		this.m_bRequireReleasedInput = true;
	}

	// Token: 0x06000806 RID: 2054 RVA: 0x00030937 File Offset: 0x0002EB37
	public bool IsAnyInputDirHeld()
	{
		return this.IsInputDirHeld(SGMenuNavigator.INPUTDIR.UP) || this.IsInputDirHeld(SGMenuNavigator.INPUTDIR.RIGHT) || this.IsInputDirHeld(SGMenuNavigator.INPUTDIR.DOWN) || this.IsInputDirHeld(SGMenuNavigator.INPUTDIR.LEFT);
	}

	// Token: 0x06000807 RID: 2055 RVA: 0x00030960 File Offset: 0x0002EB60
	public bool IsInputDirHeld(SGMenuNavigator.INPUTDIR nInputDir)
	{
		SGGameInput gameInput = SGFW.GameInput;
		switch (nInputDir)
		{
		case SGMenuNavigator.INPUTDIR.UP:
			return gameInput.GetButton(this.m_sUp);
		case SGMenuNavigator.INPUTDIR.RIGHT:
			return gameInput.GetButton(this.m_sRight);
		case SGMenuNavigator.INPUTDIR.DOWN:
			return gameInput.GetButton(this.m_sDown);
		case SGMenuNavigator.INPUTDIR.LEFT:
			return gameInput.GetButton(this.m_sLeft);
		default:
			return false;
		}
	}

	// Token: 0x06000808 RID: 2056 RVA: 0x000309C2 File Offset: 0x0002EBC2
	public bool IsInputDirHeld(SGMenuNavigator.INPUTDIR nInputDirA, SGMenuNavigator.INPUTDIR nInputDirB)
	{
		return this.IsInputDirHeld(nInputDirA) || this.IsInputDirHeld(nInputDirB);
	}

	// Token: 0x06000809 RID: 2057 RVA: 0x000309D8 File Offset: 0x0002EBD8
	public bool Update(float fDeltaTime)
	{
		SGMenuNavigator.INPUTDIR inputdir;
		return this.Update(fDeltaTime, out inputdir);
	}

	// Token: 0x0600080A RID: 2058 RVA: 0x000309EE File Offset: 0x0002EBEE
	private bool UpdateInputDelay(float fDeltaTime)
	{
		if (this.m_fInputDelay > 0f)
		{
			this.m_fInputDelay -= fDeltaTime;
			this.m_nRepeatCount = 0;
			this.m_fTimeUntilRepeat = -1f;
			return true;
		}
		return false;
	}

	// Token: 0x0600080B RID: 2059 RVA: 0x00030A20 File Offset: 0x0002EC20
	private bool UpdateRequireReleaseInput(SGMenuNavigator.INPUTDIR nCurrentInputDir)
	{
		if (this.m_bRequireReleasedInput)
		{
			if (nCurrentInputDir == SGMenuNavigator.INPUTDIR.NONE)
			{
				this.m_bRequireReleasedInput = false;
			}
			else
			{
				this.m_nRepeatCount = 0;
				this.m_fTimeUntilRepeat = -1f;
			}
		}
		return this.m_bRequireReleasedInput;
	}

	// Token: 0x0600080C RID: 2060 RVA: 0x00030A50 File Offset: 0x0002EC50
	public bool Update(float fDeltaTime, out SGMenuNavigator.INPUTDIR nInputDirOut)
	{
		bool flag = false;
		SGGameInput gameInput = SGFW.GameInput;
		SGMenuNavigator.INPUTDIR inputdir = SGMenuNavigator.INPUTDIR.NONE;
		SGMenuNavigator.INPUTDIR inputdir2 = SGMenuNavigator.INPUTDIR.NONE;
		if (!string.IsNullOrEmpty(this.m_sAdditionalRightInput) && this.m_bWaitForAdditionalRightRelease && !gameInput.GetButton(this.m_sAdditionalRightInput))
		{
			this.m_bWaitForAdditionalRightRelease = false;
		}
		if (this.m_vOptions.x > 0)
		{
			bool flag2 = false;
			if (!this.m_bWaitForAdditionalRightRelease)
			{
				flag2 = gameInput.GetButton(this.m_sAdditionalRightInput);
			}
			if (gameInput.GetButton(this.m_sLeft))
			{
				inputdir = SGMenuNavigator.INPUTDIR.LEFT;
			}
			else if (gameInput.GetButton(this.m_sRight) || flag2)
			{
				inputdir = SGMenuNavigator.INPUTDIR.RIGHT;
			}
		}
		if (this.m_vOptions.y > 0)
		{
			if (gameInput.GetButton(this.m_sUp))
			{
				inputdir2 = SGMenuNavigator.INPUTDIR.UP;
			}
			else if (gameInput.GetButton(this.m_sDown))
			{
				inputdir2 = SGMenuNavigator.INPUTDIR.DOWN;
			}
		}
		SGMenuNavigator.INPUTDIR inputdir3;
		if (this.m_nLastInputDir == SGMenuNavigator.INPUTDIR.LEFT || this.m_nLastInputDir == SGMenuNavigator.INPUTDIR.RIGHT)
		{
			inputdir3 = inputdir;
		}
		else if (this.m_nLastInputDir == SGMenuNavigator.INPUTDIR.UP || this.m_nLastInputDir == SGMenuNavigator.INPUTDIR.DOWN)
		{
			inputdir3 = inputdir2;
		}
		else if (inputdir != SGMenuNavigator.INPUTDIR.NONE)
		{
			inputdir3 = inputdir;
		}
		else
		{
			inputdir3 = inputdir2;
		}
		if (this.UpdateInputDelay(fDeltaTime))
		{
			this.UpdateRequireReleaseInput(inputdir3);
			this.m_nLastInputDir = (nInputDirOut = SGMenuNavigator.INPUTDIR.NONE);
			return false;
		}
		if (this.UpdateRequireReleaseInput(inputdir3))
		{
			this.m_nLastInputDir = (nInputDirOut = SGMenuNavigator.INPUTDIR.NONE);
			return false;
		}
		this.m_nLastInputDir = inputdir3;
		if (this.m_fTimeUntilRepeat > 0f)
		{
			this.m_fTimeUntilRepeat -= fDeltaTime;
		}
		if (inputdir3 == SGMenuNavigator.INPUTDIR.NONE)
		{
			this.m_fTimeUntilRepeat = 0f;
			this.m_nRepeatCount = 0;
		}
		this.m_vSelected.Clamp(Vector2Int.zero, this.m_vOptionsClamp);
		float num = 0.4f;
		float num2 = 0.2f;
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bCustomInputRepeatTime)
		{
			num = this.m_fCustomInputRepeatTimeInitial;
			num2 = this.m_fCustomInputRepeatTimeNext;
		}
		else if (interactShared != null)
		{
			num = interactShared.inputRepeatTimeInitial;
			num2 = interactShared.inputRepeatTimeNext;
		}
		nInputDirOut = SGMenuNavigator.INPUTDIR.NONE;
		if (inputdir3 != SGMenuNavigator.INPUTDIR.NONE && this.m_fTimeUntilRepeat <= 0f)
		{
			nInputDirOut = inputdir3;
			this.m_nRepeatCount++;
			if (this.m_nRepeatCount == 1)
			{
				this.m_fTimeUntilRepeat = num;
			}
			else
			{
				this.m_fTimeUntilRepeat = num2;
			}
			Vector2Int vector2Int = this.m_vSelected + SGMenuNavigator.l_hInputDirOffsets[(int)inputdir3];
			SGMenuNavigator.SelectionWrapMode nSelectionWrapMode = this.m_nSelectionWrapMode;
			if (nSelectionWrapMode != SGMenuNavigator.SelectionWrapMode.Clamp)
			{
				if (nSelectionWrapMode == SGMenuNavigator.SelectionWrapMode.Wrap)
				{
					if (this.m_vSelected.x >= 0 && this.m_vOptions.x > 0)
					{
						if (vector2Int.x < 0)
						{
							vector2Int.x = this.m_vOptions.x - 1;
						}
						else
						{
							vector2Int.x %= this.m_vOptions.x;
						}
					}
					if (this.m_vSelected.y >= 0 && this.m_vOptions.y > 0)
					{
						if (vector2Int.y < 0)
						{
							vector2Int.y = this.m_vOptions.y - 1;
						}
						else
						{
							vector2Int.y %= this.m_vOptions.y;
						}
					}
				}
			}
			else
			{
				if (this.m_vSelected.x >= 0 && this.m_vOptions.x > 0)
				{
					vector2Int.x = Mathf.Clamp(vector2Int.x, 0, this.m_vOptionsClamp.x);
				}
				if (this.m_vSelected.y >= 0 && this.m_vOptions.y > 0)
				{
					vector2Int.y = Mathf.Clamp(vector2Int.y, 0, this.m_vOptionsClamp.y);
				}
			}
			flag = vector2Int != this.m_vSelected;
			this.m_vSelected = vector2Int;
		}
		return flag;
	}

	// Token: 0x04000876 RID: 2166
	private static Vector2Int[] l_hInputDirOffsets = new Vector2Int[]
	{
		new Vector2Int(0, 0),
		new Vector2Int(0, -1),
		new Vector2Int(1, 0),
		new Vector2Int(0, 1),
		new Vector2Int(-1, 0)
	};

	// Token: 0x04000877 RID: 2167
	private SGMenuNavigator.INPUTDIR m_nLastInputDir;

	// Token: 0x04000878 RID: 2168
	private int m_nRepeatCount;

	// Token: 0x04000879 RID: 2169
	private float m_fInputDelay = -1f;

	// Token: 0x0400087A RID: 2170
	private float m_fTimeUntilRepeat = -1f;

	// Token: 0x0400087B RID: 2171
	private bool m_bRequireReleasedInput;

	// Token: 0x0400087C RID: 2172
	private bool m_bWaitForAdditionalRightRelease = true;

	// Token: 0x0400087D RID: 2173
	private bool m_bCustomInputRepeatTime;

	// Token: 0x0400087E RID: 2174
	private float m_fCustomInputRepeatTimeNext;

	// Token: 0x0400087F RID: 2175
	private float m_fCustomInputRepeatTimeInitial;

	// Token: 0x04000880 RID: 2176
	private Vector2Int m_vSelected;

	// Token: 0x04000881 RID: 2177
	private Vector2Int m_vOptions;

	// Token: 0x04000882 RID: 2178
	private Vector2Int m_vOptionsClamp;

	// Token: 0x04000883 RID: 2179
	private string m_sUp = "Dialog_Up";

	// Token: 0x04000884 RID: 2180
	private string m_sDown = "Dialog_Down";

	// Token: 0x04000885 RID: 2181
	private string m_sLeft = "Dialog_Left";

	// Token: 0x04000886 RID: 2182
	private string m_sRight = "Dialog_Right";

	// Token: 0x04000887 RID: 2183
	private string m_sAdditionalRightInput = string.Empty;

	// Token: 0x04000888 RID: 2184
	private SGMenuNavigator.SelectionWrapMode m_nSelectionWrapMode;

	// Token: 0x020002A9 RID: 681
	public enum INPUTDIR
	{
		// Token: 0x0400234E RID: 9038
		NONE,
		// Token: 0x0400234F RID: 9039
		UP,
		// Token: 0x04002350 RID: 9040
		RIGHT,
		// Token: 0x04002351 RID: 9041
		DOWN,
		// Token: 0x04002352 RID: 9042
		LEFT
	}

	// Token: 0x020002AA RID: 682
	public enum SelectionWrapMode
	{
		// Token: 0x04002354 RID: 9044
		Clamp,
		// Token: 0x04002355 RID: 9045
		Wrap,
		// Token: 0x04002356 RID: 9046
		Free
	}
}
