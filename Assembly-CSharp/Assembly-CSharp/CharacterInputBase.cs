using System;
using UnityEngine;

// Token: 0x0200000D RID: 13
public abstract class CharacterInputBase
{
	// Token: 0x06000058 RID: 88
	public abstract void ReadInputState();

	// Token: 0x06000059 RID: 89 RVA: 0x00003364 File Offset: 0x00001564
	public void BlockAbilities()
	{
		this.m_blockedActions.AddBits(this.m_nAbilityActionFlags);
	}

	// Token: 0x0600005A RID: 90 RVA: 0x00003377 File Offset: 0x00001577
	public void AllowAbilities()
	{
		this.m_blockedActions.RemoveBits(this.m_nAbilityActionFlags);
	}

	// Token: 0x0600005B RID: 91 RVA: 0x0000338A File Offset: 0x0000158A
	protected void BlockActionsThisFrame_Base(int nActionFlags)
	{
		if (this.m_nBlockedActionsFrameCount != Time.frameCount)
		{
			this.m_nBlockedActionsFrameCount = Time.frameCount;
			this.m_blockedActionsFrame.SetBits(0);
		}
		this.m_blockedActionsFrame.AddBits(nActionFlags);
	}

	// Token: 0x0600005C RID: 92 RVA: 0x000033BC File Offset: 0x000015BC
	public void BlockAbilitiesThisFrame()
	{
		if (this.m_nBlockedActionsFrameCount != Time.frameCount)
		{
			this.m_nBlockedActionsFrameCount = Time.frameCount;
			this.m_blockedActionsFrame.SetBits(0);
		}
		this.m_blockedActionsFrame.AddBits(this.m_nAbilityActionFlags);
	}

	// Token: 0x0600005D RID: 93
	public abstract void ResetAnalogInput();

	// Token: 0x0600005E RID: 94 RVA: 0x000033F4 File Offset: 0x000015F4
	protected bool IsActionAllowed_Base(int nAction)
	{
		int num = this.m_blockedActions.Get();
		if (this.m_nBlockedActionsFrameCount == Time.frameCount)
		{
			num |= this.m_blockedActionsFrame.Get();
		}
		return ((1 << nAction) & num) == 0;
	}

	// Token: 0x0600005F RID: 95 RVA: 0x00003433 File Offset: 0x00001633
	protected bool GetAction_Base(int nAction)
	{
		return this.IsActionAllowed_Base(nAction) && this.m_actionFlags[nAction];
	}

	// Token: 0x06000060 RID: 96 RVA: 0x0000344C File Offset: 0x0000164C
	protected bool GetActionDown_Base(int nAction)
	{
		return this.IsActionAllowed_Base(nAction) && this.m_actionFlagsDown[nAction];
	}

	// Token: 0x06000061 RID: 97 RVA: 0x00003468 File Offset: 0x00001668
	protected static void UpdateAnalogRawInput(ref CharacterInputBase.AnalogInput input, SGGameInput hGameInput, bool bIgnoreX, bool bIgnoreY, string sAxisX, string sAxisY, string sAxisDigitalX = "", string sAxisDigitalY = "")
	{
		Vector2 vector;
		vector.x = hGameInput.GetAxis(sAxisX, false);
		vector.y = hGameInput.GetAxis(sAxisY, false);
		float num = Mathf.Abs(vector.x) + Mathf.Abs(vector.y);
		Vector2 vector2;
		vector2.x = hGameInput.GetAxis(sAxisDigitalX, false);
		vector2.y = hGameInput.GetAxis(sAxisDigitalY, false);
		float num2 = Mathf.Abs(vector2.x) + Mathf.Abs(vector2.y);
		input.m_vRawInput.x = (input.m_vRawInput.y = 0f);
		if (num2 > 0f)
		{
			input.m_vRawInput = vector2;
			input.m_bIsDigital = true;
		}
		else if (num > 0f)
		{
			input.m_vRawInput = vector;
			input.m_bIsDigital = false;
		}
		if (bIgnoreX)
		{
			input.m_vInput.x = (input.m_vRawInput.x = 0f);
		}
		if (bIgnoreY)
		{
			input.m_vInput.y = (input.m_vRawInput.y = 0f);
		}
	}

	// Token: 0x06000062 RID: 98 RVA: 0x0000357B File Offset: 0x0000177B
	protected void UpdateActionFlagFromInput(SGGameInput hGameInput, int nAction, string sButton)
	{
		this.m_actionFlags[nAction] = hGameInput.GetButton(sButton);
		this.m_actionFlagsDown[nAction] = hGameInput.GetButtonDown(sButton);
	}

	// Token: 0x04000052 RID: 82
	protected SGBitSet32 m_actionFlagsDown;

	// Token: 0x04000053 RID: 83
	protected SGBitSet32 m_actionFlags;

	// Token: 0x04000054 RID: 84
	protected SGBitSet32 m_blockedActions;

	// Token: 0x04000055 RID: 85
	protected SGBitSet32 m_blockedActionsFrame;

	// Token: 0x04000056 RID: 86
	protected int m_nBlockedActionsFrameCount = -1;

	// Token: 0x04000057 RID: 87
	protected int m_nAbilityActionFlags;

	// Token: 0x020001CE RID: 462
	public class AnalogInput
	{
		// Token: 0x06001A20 RID: 6688 RVA: 0x000DE180 File Offset: 0x000DC380
		public void Clear()
		{
			this.m_vInput = (this.m_vRawInput = Vector2.zero);
		}

		// Token: 0x06001A21 RID: 6689 RVA: 0x000DE1A1 File Offset: 0x000DC3A1
		public Vector3 GetAsXZ(bool bIgnoreX = false, bool bIgnoreY = false)
		{
			return new Vector3(bIgnoreX ? 0f : this.m_vInput.x, 0f, bIgnoreY ? 0f : this.m_vInput.y);
		}

		// Token: 0x06001A22 RID: 6690 RVA: 0x000DE1D7 File Offset: 0x000DC3D7
		public void Snap()
		{
			this.m_vInput = this.m_vRawInput;
		}

		// Token: 0x06001A23 RID: 6691 RVA: 0x000DE1E5 File Offset: 0x000DC3E5
		public void Lerp(float fValue)
		{
			this.m_vInput = Vector2.Lerp(this.m_vInput, this.m_vRawInput, fValue);
		}

		// Token: 0x06001A24 RID: 6692 RVA: 0x000DE1FF File Offset: 0x000DC3FF
		public void Normalize()
		{
			this.m_vInput.Normalize();
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06001A25 RID: 6693 RVA: 0x000DE20C File Offset: 0x000DC40C
		public float magnitude
		{
			get
			{
				return this.m_vInput.magnitude;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06001A26 RID: 6694 RVA: 0x000DE219 File Offset: 0x000DC419
		public float sqrMagnitude
		{
			get
			{
				return this.m_vInput.sqrMagnitude;
			}
		}

		// Token: 0x04001EEA RID: 7914
		public Vector2 m_vRawInput;

		// Token: 0x04001EEB RID: 7915
		public Vector2 m_vInput;

		// Token: 0x04001EEC RID: 7916
		public bool m_bIsDigital;
	}
}
