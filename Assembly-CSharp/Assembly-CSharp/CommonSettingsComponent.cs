using System;
using System.IO;
using UnityEngine;

// Token: 0x02000176 RID: 374
public class CommonSettingsComponent : SGGameProfile.SaveGameComponent
{
	// Token: 0x060012AF RID: 4783 RVA: 0x0009F556 File Offset: 0x0009D756
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void RegisterTestSaveData()
	{
		SGGameProfile.SaveGameComponent.RegisterComponentType<CommonSettingsComponent>();
	}

	// Token: 0x1700004E RID: 78
	// (get) Token: 0x060012B0 RID: 4784 RVA: 0x0009F55D File Offset: 0x0009D75D
	// (set) Token: 0x060012B1 RID: 4785 RVA: 0x0009F565 File Offset: 0x0009D765
	public bool AudioCaptions
	{
		get
		{
			return this.m_bAudioCaptionsEnabled;
		}
		set
		{
			this.m_bAudioCaptionsEnabled = value;
		}
	}

	// Token: 0x1700004F RID: 79
	// (get) Token: 0x060012B2 RID: 4786 RVA: 0x0009F56E File Offset: 0x0009D76E
	// (set) Token: 0x060012B3 RID: 4787 RVA: 0x0009F576 File Offset: 0x0009D776
	public CommonSettingsComponent.VibrationSetting Vibration
	{
		get
		{
			return this.m_nVibration;
		}
		set
		{
			this.m_nVibration = value;
		}
	}

	// Token: 0x060012B4 RID: 4788 RVA: 0x0009F57F File Offset: 0x0009D77F
	protected override int GetComponentDataVersion()
	{
		return 1;
	}

	// Token: 0x060012B5 RID: 4789 RVA: 0x0009F582 File Offset: 0x0009D782
	public override int GetComponentUniqueID()
	{
		return 1417564431;
	}

	// Token: 0x060012B6 RID: 4790 RVA: 0x0009F589 File Offset: 0x0009D789
	public override void Reset()
	{
		this.m_bAudioCaptionsEnabled = false;
		this.m_nVibration = CommonSettingsComponent.VibrationSetting.High;
	}

	// Token: 0x060012B7 RID: 4791 RVA: 0x0009F599 File Offset: 0x0009D799
	protected override int GetComponentSizeBytes()
	{
		return 0 + 4 + 1 + 4 + 4 + 4 + 4 + 4 + 4 + 4 + 4;
	}

	// Token: 0x060012B8 RID: 4792 RVA: 0x0009F5B0 File Offset: 0x0009D7B0
	protected override bool Serialize_Internal(int nDataVersion, BinaryReader hBinaryReader)
	{
		this.m_nVibration = (CommonSettingsComponent.VibrationSetting)hBinaryReader.ReadInt32();
		if (this.m_nVibration == CommonSettingsComponent.VibrationSetting.Low)
		{
			this.m_nVibration = CommonSettingsComponent.VibrationSetting.High;
		}
		this.m_bAudioCaptionsEnabled = hBinaryReader.ReadBoolean();
		this.m_nUnused00 = hBinaryReader.ReadInt32();
		this.m_nUnused01 = hBinaryReader.ReadInt32();
		this.m_nUnused02 = hBinaryReader.ReadInt32();
		this.m_nUnused03 = hBinaryReader.ReadInt32();
		this.m_nUnused04 = hBinaryReader.ReadInt32();
		this.m_nUnused05 = hBinaryReader.ReadInt32();
		this.m_nUnused06 = hBinaryReader.ReadInt32();
		this.m_nUnused07 = hBinaryReader.ReadInt32();
		return true;
	}

	// Token: 0x060012B9 RID: 4793 RVA: 0x0009F648 File Offset: 0x0009D848
	protected override void Serialize_Internal(BinaryWriter hBinaryWriter)
	{
		hBinaryWriter.Write((int)this.m_nVibration);
		hBinaryWriter.Write(this.m_bAudioCaptionsEnabled);
		hBinaryWriter.Write(this.m_nUnused00);
		hBinaryWriter.Write(this.m_nUnused01);
		hBinaryWriter.Write(this.m_nUnused02);
		hBinaryWriter.Write(this.m_nUnused03);
		hBinaryWriter.Write(this.m_nUnused04);
		hBinaryWriter.Write(this.m_nUnused05);
		hBinaryWriter.Write(this.m_nUnused06);
		hBinaryWriter.Write(this.m_nUnused07);
	}

	// Token: 0x04001677 RID: 5751
	private CommonSettingsComponent.VibrationSetting m_nVibration = CommonSettingsComponent.VibrationSetting.High;

	// Token: 0x04001678 RID: 5752
	private bool m_bAudioCaptionsEnabled;

	// Token: 0x04001679 RID: 5753
	private int m_nUnused00;

	// Token: 0x0400167A RID: 5754
	private int m_nUnused01;

	// Token: 0x0400167B RID: 5755
	private int m_nUnused02;

	// Token: 0x0400167C RID: 5756
	private int m_nUnused03;

	// Token: 0x0400167D RID: 5757
	private int m_nUnused04;

	// Token: 0x0400167E RID: 5758
	private int m_nUnused05;

	// Token: 0x0400167F RID: 5759
	private int m_nUnused06;

	// Token: 0x04001680 RID: 5760
	private int m_nUnused07;

	// Token: 0x0200041A RID: 1050
	public enum VibrationSetting
	{
		// Token: 0x04002A11 RID: 10769
		Off,
		// Token: 0x04002A12 RID: 10770
		Low,
		// Token: 0x04002A13 RID: 10771
		High
	}
}
