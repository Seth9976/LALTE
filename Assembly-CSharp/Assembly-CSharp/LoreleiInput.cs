using System;

// Token: 0x02000012 RID: 18
public class LoreleiInput : CharacterInputBase
{
	// Token: 0x06000086 RID: 134 RVA: 0x00003EC4 File Offset: 0x000020C4
	public void SetBlockFlags(LoreleiInput.InputBlockType nType, int nFlags)
	{
		this.m_nInputBlockFlags[(int)nType] = nFlags;
		this.m_nCurrentExternalBlockFlags.SetBits(0);
		int i = 0;
		int num = 5;
		while (i < num)
		{
			this.m_nCurrentExternalBlockFlags.AddBits(this.m_nInputBlockFlags[i]);
			i++;
		}
		if (this.m_nCurrentExternalBlockFlags[3])
		{
			this.m_hMove.Clear();
		}
	}

	// Token: 0x06000087 RID: 135 RVA: 0x00003F20 File Offset: 0x00002120
	public int GetAbilityFlags()
	{
		return this.m_nAbilityActionFlags;
	}

	// Token: 0x06000088 RID: 136 RVA: 0x00003F28 File Offset: 0x00002128
	public LoreleiInput()
	{
		this.m_nAbilityActionFlags = 0;
		this.m_nAbilityActionFlags |= 1;
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00003F5C File Offset: 0x0000215C
	public override void ReadInputState()
	{
		SGGameInput gameInput = SGFW.GameInput;
		if (!this.m_nCurrentExternalBlockFlags[3])
		{
			bool flag = this.m_nCurrentExternalBlockFlags[4];
			bool flag2 = this.m_nCurrentExternalBlockFlags[5];
			CharacterInputBase.UpdateAnalogRawInput(ref this.m_hMove, gameInput, flag2, flag, "HInput_MOVE", "VInput_MOVE", "HInput_D_MOVE", "VInput_D_MOVE");
		}
		base.UpdateActionFlagFromInput(gameInput, 0, "Shoot");
		base.UpdateActionFlagFromInput(gameInput, 1, "Interact");
		base.UpdateActionFlagFromInput(gameInput, 2, "Dialog_Confirm");
	}

	// Token: 0x0600008A RID: 138 RVA: 0x00003FE0 File Offset: 0x000021E0
	public void BlockActionThisFrame(LoreleiInput.Action nAction)
	{
		base.BlockActionsThisFrame_Base(1 << (int)nAction);
	}

	// Token: 0x0600008B RID: 139 RVA: 0x00003FF0 File Offset: 0x000021F0
	public bool IsActionAllowed(LoreleiInput.Action nAction)
	{
		return !this.m_nCurrentExternalBlockFlags[(int)nAction] && base.IsActionAllowed_Base((int)nAction);
	}

	// Token: 0x0600008C RID: 140 RVA: 0x00004016 File Offset: 0x00002216
	public bool GetAction(LoreleiInput.Action nAction)
	{
		return this.IsActionAllowed(nAction) && base.GetAction_Base((int)nAction);
	}

	// Token: 0x0600008D RID: 141 RVA: 0x0000402A File Offset: 0x0000222A
	public bool GetActionDown(LoreleiInput.Action nAction)
	{
		return this.IsActionAllowed(nAction) && base.GetActionDown_Base((int)nAction);
	}

	// Token: 0x0600008E RID: 142 RVA: 0x0000403E File Offset: 0x0000223E
	public override void ResetAnalogInput()
	{
		this.m_hMove.Clear();
	}

	// Token: 0x0600008F RID: 143 RVA: 0x0000404B File Offset: 0x0000224B
	public bool IsAnalogInputAllowed()
	{
		return !this.m_nCurrentExternalBlockFlags[3];
	}

	// Token: 0x04000072 RID: 114
	public CharacterInputBase.AnalogInput m_hMove = new CharacterInputBase.AnalogInput();

	// Token: 0x04000073 RID: 115
	[NonSerialized]
	private int[] m_nInputBlockFlags = new int[5];

	// Token: 0x04000074 RID: 116
	private SGBitSet32 m_nCurrentExternalBlockFlags;

	// Token: 0x020001D1 RID: 465
	public enum Action
	{
		// Token: 0x04001EF6 RID: 7926
		Shoot,
		// Token: 0x04001EF7 RID: 7927
		Interact,
		// Token: 0x04001EF8 RID: 7928
		DialogConfirm,
		// Token: 0x04001EF9 RID: 7929
		Count
	}

	// Token: 0x020001D2 RID: 466
	public enum AnalogActions
	{
		// Token: 0x04001EFB RID: 7931
		Move = 3,
		// Token: 0x04001EFC RID: 7932
		BlockVertical,
		// Token: 0x04001EFD RID: 7933
		BlockHorizontal,
		// Token: 0x04001EFE RID: 7934
		AllAsFlag = 8,
		// Token: 0x04001EFF RID: 7935
		BlockVerticalAsFlag = 16,
		// Token: 0x04001F00 RID: 7936
		BlockHorizontalAsFlag = 32
	}

	// Token: 0x020001D3 RID: 467
	public enum InputBlockType
	{
		// Token: 0x04001F02 RID: 7938
		Cutscene,
		// Token: 0x04001F03 RID: 7939
		CameraZone,
		// Token: 0x04001F04 RID: 7940
		Respawn,
		// Token: 0x04001F05 RID: 7941
		Puzzle,
		// Token: 0x04001F06 RID: 7942
		InteractBlockEvent,
		// Token: 0x04001F07 RID: 7943
		Count
	}
}
