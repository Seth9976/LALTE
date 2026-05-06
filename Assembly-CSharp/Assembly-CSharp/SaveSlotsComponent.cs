using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

// Token: 0x02000179 RID: 377
public class SaveSlotsComponent : SGGameProfile.SaveGameComponent
{
	// Token: 0x060012E4 RID: 4836 RVA: 0x000A0432 File Offset: 0x0009E632
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void RegisterTestSaveData()
	{
		SGGameProfile.SaveGameComponent.RegisterComponentType<SaveSlotsComponent>();
	}

	// Token: 0x060012E5 RID: 4837 RVA: 0x000A0439 File Offset: 0x0009E639
	protected override int GetComponentDataVersion()
	{
		return 3;
	}

	// Token: 0x060012E6 RID: 4838 RVA: 0x000A043C File Offset: 0x0009E63C
	public override int GetComponentUniqueID()
	{
		return 1417564423;
	}

	// Token: 0x060012E7 RID: 4839 RVA: 0x000A0444 File Offset: 0x0009E644
	public override void Reset()
	{
		int i = 0;
		int count = this.m_hSaveSlots.Count;
		while (i < count)
		{
			this.m_hSaveSlots[i].Clear();
			i++;
		}
		this.SetNumSaveSlots(SaveSlotsComponent.NUMBER_OF_SAVE_SLOTS);
	}

	// Token: 0x060012E8 RID: 4840 RVA: 0x000A0488 File Offset: 0x0009E688
	protected override int GetComponentSizeBytes()
	{
		int num = 4;
		int i = 0;
		int count = this.m_hSaveSlots.Count;
		while (i < count)
		{
			num += 4;
			num += 4;
			num += 8;
			num += 4;
			num += 4;
			SaveSlotsComponent.SaveSlot saveSlot = this.m_hSaveSlots[i];
			num += SGHelpers.Serialization.GetSerializedStringByteSize(saveSlot.m_sDescription);
			num += 4;
			if (saveSlot.m_hLevelStateBytes != null)
			{
				num += saveSlot.m_hLevelStateBytes.Length;
			}
			i++;
		}
		return num;
	}

	// Token: 0x060012E9 RID: 4841 RVA: 0x000A04F8 File Offset: 0x0009E6F8
	protected override bool Serialize_Internal(int nDataVersion, BinaryReader hBinaryReader)
	{
		this.Reset();
		int num = hBinaryReader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			SaveSlotsComponent.SaveSlot saveSlot = new SaveSlotsComponent.SaveSlot();
			saveSlot.m_sDescription = hBinaryReader.ReadString();
			saveSlot.m_nDateTimeTicks = hBinaryReader.ReadInt64();
			saveSlot.m_fPlayTime = hBinaryReader.ReadSingle();
			saveSlot.m_fTruthRecovered = hBinaryReader.ReadSingle();
			saveSlot.m_nLevelID = hBinaryReader.ReadInt32();
			saveSlot.m_nLevelSaveID = hBinaryReader.ReadUInt32();
			saveSlot.m_hLevelStateBytes = SaveSlotsComponent.ReadByteData(hBinaryReader);
			saveSlot.FormatPlayTimeString();
			saveSlot.FormatTruthRecoveredString();
			if (i < SaveSlotsComponent.NUMBER_OF_SAVE_SLOTS)
			{
				this.m_hSaveSlots[i] = saveSlot;
			}
		}
		return true;
	}

	// Token: 0x060012EA RID: 4842 RVA: 0x000A05A0 File Offset: 0x0009E7A0
	protected override void Serialize_Internal(BinaryWriter hBinaryWriter)
	{
		int count = this.m_hSaveSlots.Count;
		hBinaryWriter.Write(count);
		for (int i = 0; i < count; i++)
		{
			SaveSlotsComponent.SaveSlot saveSlot = this.m_hSaveSlots[i];
			hBinaryWriter.Write(saveSlot.m_sDescription);
			hBinaryWriter.Write(saveSlot.m_nDateTimeTicks);
			hBinaryWriter.Write(saveSlot.m_fPlayTime);
			hBinaryWriter.Write(saveSlot.m_fTruthRecovered);
			hBinaryWriter.Write(saveSlot.m_nLevelID);
			hBinaryWriter.Write(saveSlot.m_nLevelSaveID);
			SaveSlotsComponent.WriteByteData(hBinaryWriter, saveSlot.m_hLevelStateBytes);
		}
	}

	// Token: 0x060012EB RID: 4843 RVA: 0x000A0630 File Offset: 0x0009E830
	private static void WriteByteData(BinaryWriter hBinaryWriter, byte[] hBytes)
	{
		if (hBytes == null)
		{
			hBinaryWriter.Write(0);
			return;
		}
		int num = hBytes.Length;
		hBinaryWriter.Write(num);
		hBinaryWriter.Write(hBytes, 0, num);
	}

	// Token: 0x060012EC RID: 4844 RVA: 0x000A065C File Offset: 0x0009E85C
	private static byte[] ReadByteData(BinaryReader hBinaryReader)
	{
		int num = hBinaryReader.ReadInt32();
		if (num == 0)
		{
			return null;
		}
		byte[] array = new byte[num];
		hBinaryReader.Read(array, 0, num);
		return array;
	}

	// Token: 0x060012ED RID: 4845 RVA: 0x000A0688 File Offset: 0x0009E888
	public int GetLatestSaveSlotIndex()
	{
		int num = -1;
		long num2 = 0L;
		int i = 0;
		int count = this.m_hSaveSlots.Count;
		while (i < count)
		{
			SaveSlotsComponent.SaveSlot saveSlot = this.m_hSaveSlots[i];
			if (saveSlot.m_nDateTimeTicks > num2)
			{
				num2 = saveSlot.m_nDateTimeTicks;
				num = i;
			}
			i++;
		}
		return num;
	}

	// Token: 0x060012EE RID: 4846 RVA: 0x000A06D5 File Offset: 0x0009E8D5
	public int GetSaveSlotCount()
	{
		return this.m_hSaveSlots.Count;
	}

	// Token: 0x060012EF RID: 4847 RVA: 0x000A06E2 File Offset: 0x0009E8E2
	public SaveSlotsComponent.SaveSlot GetSaveSlot(int nIndex)
	{
		return this.m_hSaveSlots[nIndex];
	}

	// Token: 0x060012F0 RID: 4848 RVA: 0x000A06F0 File Offset: 0x0009E8F0
	public void SetNumSaveSlots(int nCount)
	{
		while (this.m_hSaveSlots.Count < nCount)
		{
			this.m_hSaveSlots.Add(new SaveSlotsComponent.SaveSlot());
		}
		while (this.m_hSaveSlots.Count > nCount)
		{
			this.m_hSaveSlots.RemoveAt(this.m_hSaveSlots.Count - 1);
		}
	}

	// Token: 0x060012F1 RID: 4849 RVA: 0x000A0745 File Offset: 0x0009E945
	public int FindSaveSlot(SaveSlotsComponent.SaveSlot hSaveSlot)
	{
		return this.m_hSaveSlots.IndexOf(hSaveSlot);
	}

	// Token: 0x060012F2 RID: 4850 RVA: 0x000A0753 File Offset: 0x0009E953
	public bool DeleteSaveGame(int nIndex)
	{
		if (nIndex < this.m_hSaveSlots.Count)
		{
			this.m_hSaveSlots[nIndex].Clear();
			return true;
		}
		return false;
	}

	// Token: 0x060012F3 RID: 4851 RVA: 0x000A0778 File Offset: 0x0009E978
	public SaveSlotsComponent.SaveSlot InsertSaveSlot(int nIndex)
	{
		SaveSlotsComponent.SaveSlot saveSlot = new SaveSlotsComponent.SaveSlot();
		this.m_hSaveSlots.Insert(nIndex, saveSlot);
		return saveSlot;
	}

	// Token: 0x04001693 RID: 5779
	public static readonly int NUMBER_OF_SAVE_SLOTS = 5;

	// Token: 0x04001694 RID: 5780
	private List<SaveSlotsComponent.SaveSlot> m_hSaveSlots = new List<SaveSlotsComponent.SaveSlot>(SGHelpers.AllocateArrayWithInstances<SaveSlotsComponent.SaveSlot>(SaveSlotsComponent.NUMBER_OF_SAVE_SLOTS));

	// Token: 0x02000422 RID: 1058
	public class SaveSlot
	{
		// Token: 0x06001F4F RID: 8015 RVA: 0x000F39C0 File Offset: 0x000F1BC0
		public static string GetEmptyPlayTimeString()
		{
			return "00:00";
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x000F39C8 File Offset: 0x000F1BC8
		public void FormatPlayTimeString()
		{
			int num = (int)this.m_fPlayTime;
			int num2 = num / 3600;
			int num3 = (num - num2 * 3600) / 60;
			this.m_sPlayTimeString = string.Format("{0:00}:{1:00}", num2, num3);
		}

		// Token: 0x06001F51 RID: 8017 RVA: 0x000F3A0C File Offset: 0x000F1C0C
		public void FormatTruthRecoveredString()
		{
			if (SaveSlotsComponent.SaveSlot.l_hNumberFormatInfo == null)
			{
				SaveSlotsComponent.SaveSlot.l_hNumberFormatInfo = new NumberFormatInfo();
				SaveSlotsComponent.SaveSlot.l_hNumberFormatInfo.NumberDecimalSeparator = ".";
			}
			this.m_sTruthRecoveredString = string.Format("{0}%", this.m_fTruthRecovered.ToString("00.0", SaveSlotsComponent.SaveSlot.l_hNumberFormatInfo));
		}

		// Token: 0x06001F52 RID: 8018 RVA: 0x000F3A60 File Offset: 0x000F1C60
		public void Clear()
		{
			this.m_nDateTimeTicks = 0L;
			this.m_sDescription = string.Empty;
			this.m_nLevelID = 0;
			this.m_nLevelSaveID = 0U;
			this.m_hLevelStateBytes = null;
			this.m_fPlayTime = 0f;
			this.m_fTruthRecovered = 0f;
			this.m_sPlayTimeString = SaveSlotsComponent.SaveSlot.GetEmptyPlayTimeString();
			this.m_sTruthRecoveredString = string.Empty;
		}

		// Token: 0x04002A30 RID: 10800
		public string m_sDescription;

		// Token: 0x04002A31 RID: 10801
		public long m_nDateTimeTicks;

		// Token: 0x04002A32 RID: 10802
		public float m_fPlayTime;

		// Token: 0x04002A33 RID: 10803
		public float m_fTruthRecovered;

		// Token: 0x04002A34 RID: 10804
		public int m_nLevelID;

		// Token: 0x04002A35 RID: 10805
		public uint m_nLevelSaveID;

		// Token: 0x04002A36 RID: 10806
		public byte[] m_hLevelStateBytes;

		// Token: 0x04002A37 RID: 10807
		public string m_sPlayTimeString;

		// Token: 0x04002A38 RID: 10808
		public string m_sTruthRecoveredString;

		// Token: 0x04002A39 RID: 10809
		public static NumberFormatInfo l_hNumberFormatInfo;
	}
}
