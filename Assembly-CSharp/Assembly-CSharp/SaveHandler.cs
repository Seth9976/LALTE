using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000178 RID: 376
public class SaveHandler
{
	// Token: 0x17000050 RID: 80
	// (get) Token: 0x060012D8 RID: 4824 RVA: 0x000A0195 File Offset: 0x0009E395
	public static SaveHandler Instance
	{
		get
		{
			if (SaveHandler.l_hInstance == null)
			{
				SaveHandler.l_hInstance = new SaveHandler();
			}
			return SaveHandler.l_hInstance;
		}
	}

	// Token: 0x060012D9 RID: 4825 RVA: 0x000A01B0 File Offset: 0x0009E3B0
	public static SaveHandler.OBJECTSTATE CreateObjectStateFromObject(GameObject hObject)
	{
		ReactAppliedValues reactAppliedValues;
		SaveHandler.OBJECTSTATE objectstate;
		if (hObject.TryGetComponent<ReactAppliedValues>(out reactAppliedValues))
		{
			objectstate = new ReactAppliedValues.REACTOBJECTSTATE
			{
				fTotalAmbience = reactAppliedValues.fTotalAmbience,
				fTotalAlphaScaler = reactAppliedValues.fTotalAlphaScaler,
				fTotalColorTarget = reactAppliedValues.fTotalColorTarget,
				vAppliedPos = reactAppliedValues.vAppliedPos,
				qAppliedRot = reactAppliedValues.qAppliedRot,
				vAppliedScale = reactAppliedValues.vAppliedScale
			};
			objectstate.bActive = hObject.activeSelf;
			objectstate.vLocalPos = reactAppliedValues.vInitialLocalPos;
			objectstate.qLocalRot = reactAppliedValues.qInitialLocalRot;
		}
		else
		{
			objectstate = new SaveHandler.OBJECTSTATE();
			objectstate.bActive = hObject.activeSelf;
			objectstate.vLocalPos = hObject.transform.localPosition;
			objectstate.qLocalRot = hObject.transform.localRotation;
		}
		return objectstate;
	}

	// Token: 0x060012DA RID: 4826 RVA: 0x000A0270 File Offset: 0x0009E470
	public void Init(FuzzyLogic hActiveLevel)
	{
		this.m_hActiveLevel = hActiveLevel;
	}

	// Token: 0x060012DB RID: 4827 RVA: 0x000A0279 File Offset: 0x0009E479
	public bool HasSaveData()
	{
		return this.m_hSaveSlot != null;
	}

	// Token: 0x060012DC RID: 4828 RVA: 0x000A0284 File Offset: 0x0009E484
	public void Clear()
	{
		this.m_hSaveSlot = null;
	}

	// Token: 0x060012DD RID: 4829 RVA: 0x000A028D File Offset: 0x0009E48D
	public void OnUnload()
	{
		this.Clear();
	}

	// Token: 0x060012DE RID: 4830 RVA: 0x000A0298 File Offset: 0x0009E498
	public void LoadStateFromSaveSlot(SaveSlotsComponent.SaveSlot hSaveSlot)
	{
		if (this.m_hSaveSlot == null)
		{
			this.m_hSaveSlot = new SaveHandler.SAVESLOT();
		}
		this.m_hSaveSlot.Clear();
		if (this.m_hSaveSlot.LoadFromSlot(hSaveSlot))
		{
			this.LoadState();
			SaveSlotsComponent saveSlotsComponent;
			if (SGFW.GameProfile.GetSaveComponent<SaveSlotsComponent>(out saveSlotsComponent))
			{
				int latestSaveSlotIndex = saveSlotsComponent.GetLatestSaveSlotIndex();
				if (latestSaveSlotIndex != -1)
				{
					saveSlotsComponent.GetSaveSlot(latestSaveSlotIndex);
					return;
				}
			}
		}
		else
		{
			SaveSlotsComponent saveSlotsComponent2;
			if (SGFW.GameProfile.GetSaveComponent<SaveSlotsComponent>(out saveSlotsComponent2))
			{
				saveSlotsComponent2.Reset();
			}
			this.m_hSaveSlot = null;
		}
	}

	// Token: 0x060012DF RID: 4831 RVA: 0x000A0316 File Offset: 0x0009E516
	public void LoadState(SaveHandler.SAVESLOT hSaveSlot)
	{
		if (hSaveSlot != null)
		{
			this.m_hActiveLevel.LoadState(hSaveSlot);
		}
	}

	// Token: 0x060012E0 RID: 4832 RVA: 0x000A0327 File Offset: 0x0009E527
	public void LoadState()
	{
		this.LoadState(this.m_hSaveSlot);
	}

	// Token: 0x060012E1 RID: 4833 RVA: 0x000A0338 File Offset: 0x0009E538
	public SaveHandler.SAVESLOT CreateSaveSlot()
	{
		SaveHandler.SAVESLOT saveslot = new SaveHandler.SAVESLOT();
		this.m_hActiveLevel.SaveState(saveslot);
		return saveslot;
	}

	// Token: 0x060012E2 RID: 4834 RVA: 0x000A0358 File Offset: 0x0009E558
	public void SaveState(int nProfileSaveSlot, string sSaveGameDescription)
	{
		if (this.m_hSaveSlot == null)
		{
			this.m_hSaveSlot = new SaveHandler.SAVESLOT();
		}
		this.m_hSaveSlot.Clear();
		this.m_hActiveLevel.SaveState(this.m_hSaveSlot);
		SaveSlotsComponent saveSlotsComponent;
		if (SGFW.GameProfile.GetSaveComponent<SaveSlotsComponent>(out saveSlotsComponent))
		{
			if (nProfileSaveSlot >= saveSlotsComponent.GetSaveSlotCount())
			{
				return;
			}
			SaveSlotsComponent.SaveSlot saveSlot = saveSlotsComponent.GetSaveSlot(nProfileSaveSlot);
			if (this.m_hSaveSlot.SaveToSlot(saveSlot))
			{
				saveSlot.m_sDescription = sSaveGameDescription;
				if (string.IsNullOrEmpty(saveSlot.m_sDescription))
				{
					saveSlot.m_sDescription = ((FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom == null) ? "Invalid" : FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom.GetRoomName());
				}
				saveSlot.m_nDateTimeTicks = DateTime.UtcNow.Ticks;
				SGFW.GameProfile.Save();
				InteractHandler.Instance.UpdateLoadSave();
				GC.Collect();
			}
		}
	}

	// Token: 0x04001690 RID: 5776
	private static SaveHandler l_hInstance;

	// Token: 0x04001691 RID: 5777
	private SaveHandler.SAVESLOT m_hSaveSlot;

	// Token: 0x04001692 RID: 5778
	private FuzzyLogic m_hActiveLevel;

	// Token: 0x0200041F RID: 1055
	public class OBJECTSTATE
	{
		// Token: 0x06001F44 RID: 8004 RVA: 0x000F3070 File Offset: 0x000F1270
		public void Serialize(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup, List<Type> hStateTypes)
		{
			SGBitSet32 sgbitSet = default(SGBitSet32);
			Type type = base.GetType();
			int num = hStateTypes.IndexOf(type);
			if (num == -1)
			{
				sgbitSet[0] = false;
			}
			else
			{
				sgbitSet[0] = true;
			}
			sgbitSet[1] = this.bActive;
			sgbitSet[2] = this.vLocalPos != Vector3.zero;
			sgbitSet[3] = this.qLocalRot != Quaternion.identity;
			hBinaryWriter.Write(sgbitSet);
			if (sgbitSet[0])
			{
				hBinaryWriter.Write(num);
			}
			else
			{
				hBinaryWriter.Write(type.FullName);
				hStateTypes.Add(type);
			}
			if (sgbitSet[2])
			{
				hBinaryWriter.Write(this.vLocalPos);
			}
			if (sgbitSet[3])
			{
				hBinaryWriter.Write(this.qLocalRot);
			}
			this.Serialize_Internal(hBinaryWriter, hObjectLookup);
		}

		// Token: 0x06001F45 RID: 8005 RVA: 0x000F314C File Offset: 0x000F134C
		public void Serialize(SGBitSet32 valueFlags, BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.bActive = valueFlags[1];
			if (valueFlags[2])
			{
				this.vLocalPos = hBinaryReader.ReadVector3();
			}
			if (valueFlags[3])
			{
				this.qLocalRot = hBinaryReader.ReadQuaternion();
			}
			this.Serialize_Internal(hBinaryReader, hObjectLookup, nDataVersion);
		}

		// Token: 0x06001F46 RID: 8006 RVA: 0x000F319D File Offset: 0x000F139D
		protected virtual void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
		}

		// Token: 0x06001F47 RID: 8007 RVA: 0x000F319F File Offset: 0x000F139F
		protected virtual void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
		}

		// Token: 0x06001F48 RID: 8008 RVA: 0x000F31A4 File Offset: 0x000F13A4
		public static SaveHandler.OBJECTSTATE CreateFromSerializationStream(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, List<Type> hStateTypes, int nDataVersion)
		{
			SGBitSet32 sgbitSet = hBinaryReader.ReadSGBitSet32();
			int num;
			if (sgbitSet[0])
			{
				num = hBinaryReader.ReadInt32();
			}
			else
			{
				string text = hBinaryReader.ReadString();
				num = hStateTypes.Count;
				hStateTypes.Add(Type.GetType(text));
			}
			SaveHandler.OBJECTSTATE objectstate = Activator.CreateInstance(hStateTypes[num]) as SaveHandler.OBJECTSTATE;
			if (objectstate == null)
			{
				Debug.LogError("Load error: Failed to create object state instance!");
				return null;
			}
			try
			{
				objectstate.Serialize(sgbitSet, hBinaryReader, hObjectLookup, nDataVersion);
			}
			catch (Exception)
			{
				return null;
			}
			return objectstate;
		}

		// Token: 0x04002A1C RID: 10780
		public bool bActive;

		// Token: 0x04002A1D RID: 10781
		public Vector3 vLocalPos = Vector3.zero;

		// Token: 0x04002A1E RID: 10782
		public Quaternion qLocalRot = Quaternion.identity;

		// Token: 0x0200052C RID: 1324
		private enum ObjectStateSerializationFlags
		{
			// Token: 0x04002FE4 RID: 12260
			IsKnownType,
			// Token: 0x04002FE5 RID: 12261
			IsActive,
			// Token: 0x04002FE6 RID: 12262
			HasLocalPosition,
			// Token: 0x04002FE7 RID: 12263
			HasLocalRotation
		}
	}

	// Token: 0x02000420 RID: 1056
	public class SAVESLOT
	{
		// Token: 0x06001F4A RID: 8010 RVA: 0x000F3250 File Offset: 0x000F1450
		public void Clear()
		{
			this.fPlayTime = 0f;
			this.nLevelSaveID = 0U;
			this.hItems.Clear();
			this.hObjectStates.Clear();
			this.hInteractFlags.Clear();
			this.hNotebookEntries.Clear();
			this.hMusicEventStates.Clear();
			this.hPersonalHistoryItems.Clear();
			this.hPersonalHistoryEntries.Clear();
		}

		// Token: 0x06001F4B RID: 8011 RVA: 0x000F32BC File Offset: 0x000F14BC
		public bool TryGetObjectState<ObjectStateType>(Component hComponent, out ObjectStateType hTypedObjectState) where ObjectStateType : SaveHandler.OBJECTSTATE
		{
			SaveHandler.OBJECTSTATE objectstate;
			if (this.hObjectStates.TryGetValue(hComponent, out objectstate))
			{
				hTypedObjectState = objectstate as ObjectStateType;
			}
			else
			{
				hTypedObjectState = default(ObjectStateType);
			}
			return hTypedObjectState != null;
		}

		// Token: 0x06001F4C RID: 8012 RVA: 0x000F3304 File Offset: 0x000F1504
		public bool SaveToSlot(SaveSlotsComponent.SaveSlot hSaveSlot)
		{
			SaveGameObjectLookup levelObjectReferenceLookup = SGFW.GameLogic.LevelObjectReferenceLookup;
			if (levelObjectReferenceLookup == null)
			{
				Debug.LogError("No level object lookup present in level!?");
				return false;
			}
			hSaveSlot.Clear();
			hSaveSlot.m_nLevelSaveID = this.nLevelSaveID;
			hSaveSlot.m_fPlayTime = this.fPlayTime;
			hSaveSlot.FormatPlayTimeString();
			hSaveSlot.m_fTruthRecovered = ProgressHandler.Instance.GetProgressForSaveSlot();
			hSaveSlot.FormatTruthRecoveredString();
			List<Type> list = new List<Type>(16);
			bool flag;
			using (MemoryStream memoryStream = new MemoryStream(1024))
			{
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				binaryWriter.Write(115);
				binaryWriter.Write(this.nLevelSaveID);
				int count = this.hInteractFlags.Count;
				binaryWriter.Write(count);
				for (int i = 0; i < count; i++)
				{
					binaryWriter.Write(this.hInteractFlags[i]);
				}
				int count2 = this.hNotebookEntries.Count;
				binaryWriter.Write(count2);
				for (int j = 0; j < count2; j++)
				{
					levelObjectReferenceLookup.WriteReference_Asset(binaryWriter, this.hNotebookEntries[j].m_hNotebookEntry);
					binaryWriter.Write((int)this.hNotebookEntries[j].m_nFlags);
				}
				int count3 = this.hPersonalHistoryEntries.Count;
				binaryWriter.Write(count3);
				for (int k = 0; k < count3; k++)
				{
					binaryWriter.Write(this.hPersonalHistoryEntries[k].m_nTicks);
					binaryWriter.Write(this.hPersonalHistoryEntries[k].m_sText);
				}
				levelObjectReferenceLookup.WriteReferece_Assets<InventoryItem>(binaryWriter, this.hPersonalHistoryItems);
				levelObjectReferenceLookup.WriteReferece_Assets<InventoryItem>(binaryWriter, this.hItems);
				binaryWriter.Write(this.nItemDollarCount);
				binaryWriter.Write(this.nItemDollarsFound);
				for (int l = 0; l < 8; l++)
				{
					binaryWriter.Write(this.hItemDollarsInLocation[l]);
				}
				binaryWriter.Write(this.hObjectStates.Count);
				foreach (KeyValuePair<Component, SaveHandler.OBJECTSTATE> keyValuePair in this.hObjectStates)
				{
					levelObjectReferenceLookup.WriteReference(binaryWriter, keyValuePair.Key.gameObject);
					Type type = keyValuePair.Key.GetType();
					int num = list.IndexOf(type);
					binaryWriter.Write(num);
					if (num == -1)
					{
						if (type.FullName.StartsWith("UnityEngine."))
						{
							binaryWriter.Write(type.FullName + ", UnityEngine");
						}
						else
						{
							binaryWriter.Write(type.FullName);
						}
						list.Add(type);
					}
					keyValuePair.Value.Serialize(binaryWriter, levelObjectReferenceLookup, list);
				}
				binaryWriter.Write(this.hMusicEventStates.Count);
				for (int m = 0; m < this.hMusicEventStates.Count; m++)
				{
					MusicHandler.MUSICEVENTSTATE musiceventstate = this.hMusicEventStates[m];
					binaryWriter.Write(musiceventstate.bStopped);
					binaryWriter.Write(musiceventstate.bSilentPlay);
					binaryWriter.Write(musiceventstate.bHasBeenPlayedOnPhonograph);
				}
				binaryWriter.Flush();
				hSaveSlot.m_hLevelStateBytes = memoryStream.ToArray();
				flag = true;
			}
			return flag;
		}

		// Token: 0x06001F4D RID: 8013 RVA: 0x000F3658 File Offset: 0x000F1858
		public bool LoadFromSlot(SaveSlotsComponent.SaveSlot hSaveSlot)
		{
			byte[] hLevelStateBytes = hSaveSlot.m_hLevelStateBytes;
			if (hLevelStateBytes == null || hLevelStateBytes.Length == 0)
			{
				return false;
			}
			this.Clear();
			SaveGameObjectLookup levelObjectReferenceLookup = SGFW.GameLogic.LevelObjectReferenceLookup;
			if (levelObjectReferenceLookup == null)
			{
				Debug.LogError("Load Failed: No level object lookup present in level!?");
				return false;
			}
			this.fPlayTime = hSaveSlot.m_fPlayTime;
			using (BinaryReader binaryReader = new BinaryReader(new MemoryStream(hLevelStateBytes, false)))
			{
				List<Type> list = new List<Type>(16);
				int num = binaryReader.ReadInt32();
				if (num != 115)
				{
					return false;
				}
				this.nLevelSaveID = binaryReader.ReadUInt32();
				int num2 = binaryReader.ReadInt32();
				this.hInteractFlags.Clear();
				this.hInteractFlags.Capacity = num2;
				for (int i = 0; i < num2; i++)
				{
					this.hInteractFlags.Add(binaryReader.ReadString());
				}
				int num3 = binaryReader.ReadInt32();
				this.hNotebookEntries.Clear();
				this.hNotebookEntries.Capacity = num3;
				for (int j = 0; j < num3; j++)
				{
					InteractHandler.NotebookEntryState notebookEntryState = new InteractHandler.NotebookEntryState();
					notebookEntryState.m_hNotebookEntry = levelObjectReferenceLookup.ReadReference_Asset<NotebookEntry>(binaryReader);
					notebookEntryState.m_nFlags = (InteractHandler.NotebookEntryFlags)binaryReader.ReadInt32();
					this.hNotebookEntries.Add(notebookEntryState);
				}
				int num4 = binaryReader.ReadInt32();
				this.hPersonalHistoryEntries.Clear();
				this.hPersonalHistoryEntries.Capacity = num4;
				for (int k = 0; k < num4; k++)
				{
					InteractHandler.PersonalHistoryEntry personalHistoryEntry = new InteractHandler.PersonalHistoryEntry();
					personalHistoryEntry.m_nTicks = binaryReader.ReadInt64();
					personalHistoryEntry.m_sText = binaryReader.ReadString();
					this.hPersonalHistoryEntries.Add(personalHistoryEntry);
				}
				levelObjectReferenceLookup.ReadReference_Assets<InventoryItem>(binaryReader, this.hPersonalHistoryItems);
				levelObjectReferenceLookup.ReadReference_Assets<InventoryItem>(binaryReader, this.hItems);
				this.nItemDollarCount = binaryReader.ReadInt32();
				this.nItemDollarsFound = binaryReader.ReadInt32();
				for (int l = 0; l < 8; l++)
				{
					this.hItemDollarsInLocation[l] = binaryReader.ReadInt32();
				}
				int num5 = binaryReader.ReadInt32();
				for (int m = 0; m < num5; m++)
				{
					GameObject gameObject = levelObjectReferenceLookup.ReadReference(binaryReader);
					int num6 = binaryReader.ReadInt32();
					Type type;
					if (num6 == -1)
					{
						type = Type.GetType(binaryReader.ReadString());
						list.Add(type);
					}
					else
					{
						type = list[num6];
					}
					SaveHandler.OBJECTSTATE objectstate = SaveHandler.OBJECTSTATE.CreateFromSerializationStream(binaryReader, levelObjectReferenceLookup, list, num);
					Component component;
					if (gameObject != null && gameObject.TryGetComponent(type, out component))
					{
						if (this.hObjectStates.ContainsKey(component))
						{
							return false;
						}
						this.hObjectStates.Add(component, objectstate);
					}
				}
				int num7 = binaryReader.ReadInt32();
				for (int n = 0; n < num7; n++)
				{
					MusicHandler.MUSICEVENTSTATE musiceventstate = new MusicHandler.MUSICEVENTSTATE();
					musiceventstate.bStopped = binaryReader.ReadBoolean();
					musiceventstate.bSilentPlay = binaryReader.ReadBoolean();
					musiceventstate.bHasBeenPlayedOnPhonograph = binaryReader.ReadBoolean();
					this.hMusicEventStates.Add(musiceventstate);
				}
			}
			return true;
		}

		// Token: 0x04002A1F RID: 10783
		public const int DATAVERSION = 115;

		// Token: 0x04002A20 RID: 10784
		public float fPlayTime;

		// Token: 0x04002A21 RID: 10785
		public uint nLevelSaveID;

		// Token: 0x04002A22 RID: 10786
		public List<string> hInteractFlags = new List<string>();

		// Token: 0x04002A23 RID: 10787
		public List<InteractHandler.NotebookEntryState> hNotebookEntries = new List<InteractHandler.NotebookEntryState>();

		// Token: 0x04002A24 RID: 10788
		public List<InteractHandler.PersonalHistoryEntry> hPersonalHistoryEntries = new List<InteractHandler.PersonalHistoryEntry>();

		// Token: 0x04002A25 RID: 10789
		public List<InventoryItem> hPersonalHistoryItems = new List<InventoryItem>();

		// Token: 0x04002A26 RID: 10790
		public int nItemDollarCount;

		// Token: 0x04002A27 RID: 10791
		public int nItemDollarsFound;

		// Token: 0x04002A28 RID: 10792
		public int[] hItemDollarsInLocation = new int[8];

		// Token: 0x04002A29 RID: 10793
		public List<InventoryItem> hItems = new List<InventoryItem>();

		// Token: 0x04002A2A RID: 10794
		public Dictionary<Component, SaveHandler.OBJECTSTATE> hObjectStates = new Dictionary<Component, SaveHandler.OBJECTSTATE>();

		// Token: 0x04002A2B RID: 10795
		public List<MusicHandler.MUSICEVENTSTATE> hMusicEventStates = new List<MusicHandler.MUSICEVENTSTATE>();
	}

	// Token: 0x02000421 RID: 1057
	public enum StackLoadPreviousResult
	{
		// Token: 0x04002A2D RID: 10797
		NoPreviousState,
		// Token: 0x04002A2E RID: 10798
		Loaded,
		// Token: 0x04002A2F RID: 10799
		ResetToInitialState
	}
}
