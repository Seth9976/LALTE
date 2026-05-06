using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x020000D3 RID: 211
public class ContemplateLogic : MonoBehaviour
{
	// Token: 0x06000A1D RID: 2589 RVA: 0x000458EF File Offset: 0x00043AEF
	public List<PhotographicMemoryItem> GetMemories(int nMemoryTypeIndex)
	{
		if (nMemoryTypeIndex < this.memoryTypes.Count)
		{
			return this.memoryTypes[nMemoryTypeIndex].memories;
		}
		return ContemplateLogic.l_hEmptyList;
	}

	// Token: 0x06000A1E RID: 2590 RVA: 0x00045916 File Offset: 0x00043B16
	public bool GetMemoryType(int nIndex, out ContemplateLogic.MemoryType hMemoryType)
	{
		hMemoryType = null;
		if (nIndex < this.memoryTypes.Count)
		{
			hMemoryType = this.memoryTypes[nIndex];
		}
		return hMemoryType != null;
	}

	// Token: 0x06000A1F RID: 2591 RVA: 0x0004593C File Offset: 0x00043B3C
	public int GetMemoryTypeCount()
	{
		return this.memoryTypes.Count;
	}

	// Token: 0x1700003C RID: 60
	// (get) Token: 0x06000A20 RID: 2592 RVA: 0x00045949 File Offset: 0x00043B49
	public static ContemplateLogic Instance
	{
		get
		{
			return ContemplateLogic.l_hInstance;
		}
	}

	// Token: 0x1700003D RID: 61
	// (get) Token: 0x06000A21 RID: 2593 RVA: 0x00045950 File Offset: 0x00043B50
	public static bool IsInitiated
	{
		get
		{
			return ContemplateLogic.l_hInstance != null;
		}
	}

	// Token: 0x06000A22 RID: 2594 RVA: 0x00045960 File Offset: 0x00043B60
	public void Init()
	{
		ContemplateLogic.l_hInstance = this;
		int i = 0;
		int count = this.memoryTypes.Count;
		while (i < count)
		{
			ContemplateLogic.MemoryType memoryType = this.memoryTypes[i];
			memoryType.CacheTags();
			memoryType.m_nLastRememberedIndex = -1;
			foreach (PhotographicMemoryItem photographicMemoryItem in memoryType.memories)
			{
				GameObject gameObject;
				FuzzyMap fuzzyMap;
				if (SGHelpers.TryCastObject<GameObject>(photographicMemoryItem.reference, out gameObject))
				{
					string text;
					if (gameObject.scene != base.gameObject.scene && photographicMemoryItem.GenerateInteractInfoStringTag(out text))
					{
						photographicMemoryItem.SetInteractInfoStringTag(text);
					}
				}
				else if (SGHelpers.TryCastObject<FuzzyMap>(photographicMemoryItem.reference, out fuzzyMap))
				{
					fuzzyMap.InitMeshes();
				}
			}
			i++;
		}
	}

	// Token: 0x06000A23 RID: 2595 RVA: 0x00045A3C File Offset: 0x00043C3C
	public void RequestPhotographicMemoriesOnly(Interact hReturnInteract, Interact.DIALOG hReturnDialog)
	{
		this.m_bShowMemoriesOnly = true;
		this.m_hShowMemoriesOnlyReturnInteract = hReturnInteract;
		this.m_sShowMemoriesOnlyReturnDialog = ((hReturnDialog != null) ? hReturnDialog.sDesc : string.Empty);
		if (this.config.overrideTransitionQuizShow != null)
		{
			SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.config.overrideTransitionQuizShow, FuzzyTransition.TransitionType.Contemplate, 0f);
		}
	}

	// Token: 0x06000A24 RID: 2596 RVA: 0x00045AA1 File Offset: 0x00043CA1
	public void SetMainUIInstance(UIElement_ContemplateMain hContemplateMainUI)
	{
		this.m_hMainContemplateUI = hContemplateMainUI;
	}

	// Token: 0x06000A25 RID: 2597 RVA: 0x00045AAA File Offset: 0x00043CAA
	public bool IsMainUIActive()
	{
		return this.m_bContemplateInProgress && this.m_hMainContemplateUI != null && this.m_hMainContemplateUI.IsVisible();
	}

	// Token: 0x06000A26 RID: 2598 RVA: 0x00045AD1 File Offset: 0x00043CD1
	public MaterialProperties GetMainUIBackgroundImageOverride()
	{
		if (!this.IsMainUIActive())
		{
			return null;
		}
		if (InteractHandler.Instance.HasFlag("LASEREYES"))
		{
			return this.config.laserEyesOnBackground;
		}
		return this.config.laserEyesOffBackground;
	}

	// Token: 0x06000A27 RID: 2599 RVA: 0x00045B08 File Offset: 0x00043D08
	public void OnReset()
	{
		this.m_bContemplateInProgress = false;
		this.m_bShowMemoriesOnly = false;
		this.m_hShowMemoriesOnlyReturnInteract = null;
		this.m_sShowMemoriesOnlyReturnDialog = string.Empty;
		int i = 0;
		int count = this.memoryTypes.Count;
		while (i < count)
		{
			ContemplateLogic.MemoryType memoryType = this.memoryTypes[i];
			ContemplateLogic.ClearState(memoryType.memories);
			memoryType.m_nLastRememberedIndex = -1;
			i++;
		}
		this.m_hMainContemplateUI.RefreshByteSeyesState();
	}

	// Token: 0x06000A28 RID: 2600 RVA: 0x00045B78 File Offset: 0x00043D78
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		this.OnReset();
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			ContemplateLogic.MEMORYSTATE memorystate = (ContemplateLogic.MEMORYSTATE)objectstate;
			int i = 0;
			int num = Mathf.Min(memorystate.m_hWrappers.Length, this.memoryTypes.Count);
			while (i < num)
			{
				ContemplateLogic.MemoryType memoryType = this.memoryTypes[i];
				ContemplateLogic.MEMORYSTATE.MemoryTypeWrapper memoryTypeWrapper = memorystate.m_hWrappers[i];
				memoryType.m_nLastRememberedIndex = memoryTypeWrapper.m_nLastRememberedIndex;
				ContemplateLogic.ApplyStateFromBools(memoryType.memories, ref memoryTypeWrapper.m_nStateFlags);
				i++;
			}
		}
	}

	// Token: 0x06000A29 RID: 2601 RVA: 0x00045BFC File Offset: 0x00043DFC
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		ContemplateLogic.MEMORYSTATE memorystate = new ContemplateLogic.MEMORYSTATE();
		memorystate.m_hWrappers = new ContemplateLogic.MEMORYSTATE.MemoryTypeWrapper[this.memoryTypes.Count];
		int i = 0;
		int count = this.memoryTypes.Count;
		while (i < count)
		{
			ContemplateLogic.MemoryType memoryType = this.memoryTypes[i];
			ContemplateLogic.MEMORYSTATE.MemoryTypeWrapper memoryTypeWrapper = (memorystate.m_hWrappers[i] = new ContemplateLogic.MEMORYSTATE.MemoryTypeWrapper());
			memoryTypeWrapper.m_nLastRememberedIndex = memoryType.m_nLastRememberedIndex;
			ContemplateLogic.MEMORYSTATE.SetSaveFlags(memoryType.memories, ref memoryTypeWrapper.m_nStateFlags);
			i++;
		}
		hSaveData.hObjectStates.Add(this, memorystate);
	}

	// Token: 0x06000A2A RID: 2602 RVA: 0x00045C8A File Offset: 0x00043E8A
	public void OnShow()
	{
		this.m_bContemplateInProgress = true;
		CameraAutoShaderParams.RequestResetShaderTime();
		SGFW.GameRumble.SetRumbleLayerMask(SGGameRumble.RumbleLayerMask.Contemplate);
	}

	// Token: 0x06000A2B RID: 2603 RVA: 0x00045CA4 File Offset: 0x00043EA4
	public void OnHide()
	{
		this.m_bContemplateInProgress = false;
		if (!this.m_bShowMemoriesOnly)
		{
			SGFW.GameAudio.UnHibernate(false);
		}
		else if (this.config.overrideTransitionQuizHide != null)
		{
			SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.config.overrideTransitionQuizHide, FuzzyTransition.TransitionType.Contemplate, 0f);
		}
		this.m_bShowMemoriesOnly = false;
		this.m_hShowMemoriesOnlyReturnInteract = null;
		this.m_sShowMemoriesOnlyReturnDialog = string.Empty;
		SGGameEffectHandler.Instance.StopEffectLayers(SGGameEffectHandler.EffectLayerMask.Contemplate);
		SGFW.GameRumble.SetRumbleLayerMask(SGGameRumble.RumbleLayerMask.Game);
	}

	// Token: 0x06000A2C RID: 2604 RVA: 0x00045D30 File Offset: 0x00043F30
	private void OnDestroy()
	{
		ContemplateLogic.l_hInstance = null;
	}

	// Token: 0x06000A2D RID: 2605 RVA: 0x00045D38 File Offset: 0x00043F38
	public bool IsContemplateInProgress()
	{
		return this.m_bContemplateInProgress;
	}

	// Token: 0x06000A2E RID: 2606 RVA: 0x00045D40 File Offset: 0x00043F40
	public bool IsPhotographicMemoriesOnly()
	{
		return this.m_bShowMemoriesOnly;
	}

	// Token: 0x06000A2F RID: 2607 RVA: 0x00045D48 File Offset: 0x00043F48
	public void GetMemoriesOnlyReturnInteract(out Interact hReturnInteract, out string sReturnDialog)
	{
		hReturnInteract = this.m_hShowMemoriesOnlyReturnInteract;
		sReturnDialog = this.m_sShowMemoriesOnlyReturnDialog;
	}

	// Token: 0x06000A30 RID: 2608 RVA: 0x00045D5A File Offset: 0x00043F5A
	public bool IsByteSeyesActive()
	{
		return InteractHandler.Instance.IsByteSeyesInteractRunning();
	}

	// Token: 0x06000A31 RID: 2609 RVA: 0x00045D68 File Offset: 0x00043F68
	public bool IsObjectRemembered(global::UnityEngine.Object hObject)
	{
		if (hObject == null)
		{
			return false;
		}
		int i = 0;
		int count = this.memoryTypes.Count;
		while (i < count)
		{
			List<PhotographicMemoryItem> memories = this.memoryTypes[i].memories;
			int j = 0;
			int count2 = memories.Count;
			while (j < count2)
			{
				PhotographicMemoryItem photographicMemoryItem = memories[j];
				if (photographicMemoryItem.reference == hObject)
				{
					return photographicMemoryItem.IsRemembered();
				}
				j++;
			}
			i++;
		}
		return false;
	}

	// Token: 0x06000A32 RID: 2610 RVA: 0x00045DE0 File Offset: 0x00043FE0
	public bool OnMemoryTriggered(global::UnityEngine.Object hObject)
	{
		int i = 0;
		int count = this.memoryTypes.Count;
		while (i < count)
		{
			int num;
			if (this.Internal_OnMemoryTriggered(hObject, this.memoryTypes[i].memories, out num) == ContemplateLogic.MemoryTriggerResult.NewlyRemembered)
			{
				this.memoryTypes[i].m_nLastRememberedIndex = num;
				return true;
			}
			i++;
		}
		return false;
	}

	// Token: 0x06000A33 RID: 2611 RVA: 0x00045E38 File Offset: 0x00044038
	private ContemplateLogic.MemoryTriggerResult Internal_OnMemoryTriggered(global::UnityEngine.Object hObject, List<PhotographicMemoryItem> hItems, out int nIndex)
	{
		nIndex = -1;
		int i = 0;
		int count = hItems.Count;
		while (i < count)
		{
			PhotographicMemoryItem photographicMemoryItem = hItems[i];
			if (photographicMemoryItem.reference == hObject)
			{
				nIndex = i;
				if (photographicMemoryItem.SetRemembered(true))
				{
					photographicMemoryItem.SetFlag(PhotographicMemoryItem.StateFlags.New, true);
					return ContemplateLogic.MemoryTriggerResult.NewlyRemembered;
				}
				return ContemplateLogic.MemoryTriggerResult.AlreadyRemembered;
			}
			else
			{
				i++;
			}
		}
		return ContemplateLogic.MemoryTriggerResult.MemoryNotFound;
	}

	// Token: 0x06000A34 RID: 2612 RVA: 0x00045E8C File Offset: 0x0004408C
	private static void ApplyStateFromBools(List<PhotographicMemoryItem> hList, ref PhotographicMemoryItem.StateFlags[] hStateArray)
	{
		int i = 0;
		int num = Mathf.Min(hList.Count, hStateArray.Length);
		while (i < num)
		{
			hList[i].SetFlags(hStateArray[i]);
			i++;
		}
	}

	// Token: 0x06000A35 RID: 2613 RVA: 0x00045EC8 File Offset: 0x000440C8
	private static void ClearState(List<PhotographicMemoryItem> hList)
	{
		int i = 0;
		int count = hList.Count;
		while (i < count)
		{
			hList[i].ClearState();
			i++;
		}
	}

	// Token: 0x06000A36 RID: 2614 RVA: 0x00045EF4 File Offset: 0x000440F4
	public void ApplyNoiseClearMaterialProperties(Material hMaterial, Material hOriginalMaterial)
	{
		if (hMaterial == null)
		{
			return;
		}
		Color noiseClearColor = this.config.noiseClearColor;
		noiseClearColor.a = 1f;
		hMaterial.color = noiseClearColor;
		if (this.config.noiseClearGrungeTexture.IsSet())
		{
			this.config.noiseClearGrungeTexture.ApplyToMaterial(hMaterial);
			this.config.noiseClearGrungeTilingOffset.ApplyToMaterial(hMaterial);
			this.config.noiseClearGrungeFrequency.ApplyToMaterial(hMaterial);
			this.config.noiseClearEnableFrequencyU.ApplyToMaterial(hMaterial);
			this.config.noiseClearEnableFrequencyV.ApplyToMaterial(hMaterial);
			return;
		}
		hMaterial.SetTexture(this.config.noiseClearGrungeTexture.GetParamID(), hOriginalMaterial.GetTexture(this.config.noiseClearGrungeTexture.GetParamID()));
		hMaterial.SetVector(this.config.noiseClearGrungeTilingOffset.GetParamID(), hOriginalMaterial.GetVector(this.config.noiseClearGrungeTilingOffset.GetParamID()));
		hMaterial.SetFloat(this.config.noiseClearGrungeFrequency.GetParamID(), hOriginalMaterial.GetFloat(this.config.noiseClearGrungeFrequency.GetParamID()));
		hMaterial.SetFloat(this.config.noiseClearEnableFrequencyU.GetParamID(), hOriginalMaterial.GetFloat(this.config.noiseClearEnableFrequencyU.GetParamID()));
		hMaterial.SetFloat(this.config.noiseClearEnableFrequencyV.GetParamID(), hOriginalMaterial.GetFloat(this.config.noiseClearEnableFrequencyV.GetParamID()));
	}

	// Token: 0x06000A37 RID: 2615 RVA: 0x00046070 File Offset: 0x00044270
	public int GetTotalMemories()
	{
		int num = 0;
		foreach (ContemplateLogic.MemoryType memoryType in this.memoryTypes)
		{
			foreach (PhotographicMemoryItem photographicMemoryItem in memoryType.memories)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06000A38 RID: 2616 RVA: 0x000460FC File Offset: 0x000442FC
	public void GetProgressState(out int nRemembered)
	{
		nRemembered = 0;
		foreach (ContemplateLogic.MemoryType memoryType in this.memoryTypes)
		{
			using (List<PhotographicMemoryItem>.Enumerator enumerator2 = memoryType.memories.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (enumerator2.Current.IsRemembered())
					{
						nRemembered++;
					}
				}
			}
		}
	}

	// Token: 0x04000AC8 RID: 2760
	[InlineEditableScriptableObject]
	public ContemplateConfig config;

	// Token: 0x04000AC9 RID: 2761
	public Transform memoryParent;

	// Token: 0x04000ACA RID: 2762
	public Interact byteSeyesInScene;

	// Token: 0x04000ACB RID: 2763
	private static List<PhotographicMemoryItem> l_hEmptyList = new List<PhotographicMemoryItem>();

	// Token: 0x04000ACC RID: 2764
	public List<ContemplateLogic.MemoryType> memoryTypes = new List<ContemplateLogic.MemoryType>();

	// Token: 0x04000ACD RID: 2765
	private static ContemplateLogic l_hInstance;

	// Token: 0x04000ACE RID: 2766
	private bool m_bContemplateInProgress;

	// Token: 0x04000ACF RID: 2767
	private bool m_bShowMemoriesOnly;

	// Token: 0x04000AD0 RID: 2768
	private Interact m_hShowMemoriesOnlyReturnInteract;

	// Token: 0x04000AD1 RID: 2769
	private string m_sShowMemoriesOnlyReturnDialog = string.Empty;

	// Token: 0x04000AD2 RID: 2770
	private UIElement_ContemplateMain m_hMainContemplateUI;

	// Token: 0x020002DA RID: 730
	private enum MemoryTriggerResult
	{
		// Token: 0x04002447 RID: 9287
		MemoryNotFound,
		// Token: 0x04002448 RID: 9288
		NewlyRemembered,
		// Token: 0x04002449 RID: 9289
		AlreadyRemembered
	}

	// Token: 0x020002DB RID: 731
	[Serializable]
	public class MemoryType
	{
		// Token: 0x06001CDF RID: 7391 RVA: 0x000E9137 File Offset: 0x000E7337
		public void CacheTags()
		{
			if (string.IsNullOrEmpty(this.m_sCachedNameTag))
			{
				this.m_sCachedNameTag = LevelLocalizationTools.CreateGeneratedTagBase("CONTEMPLATE_MEMORYTYPE_" + this.GetMemoryNameBaseTag());
			}
		}

		// Token: 0x06001CE0 RID: 7392 RVA: 0x000E9161 File Offset: 0x000E7361
		private string GetMemoryNameBaseTag()
		{
			if (!string.IsNullOrEmpty(this.memoryTypeNameTagBase))
			{
				return this.memoryTypeNameTagBase;
			}
			return LevelLocalizationTools.SanitizeStringForTagUsage(this.memoryTypeName);
		}

		// Token: 0x06001CE1 RID: 7393 RVA: 0x000E9182 File Offset: 0x000E7382
		public string GetNameTag()
		{
			this.CacheTags();
			return this.m_sCachedNameTag;
		}

		// Token: 0x06001CE2 RID: 7394 RVA: 0x000E9190 File Offset: 0x000E7390
		public string GetNameNotRememberedTag()
		{
			this.CacheTags();
			return this.m_sCachedNameNotRememberedTag;
		}

		// Token: 0x06001CE3 RID: 7395 RVA: 0x000E919E File Offset: 0x000E739E
		public string GetName()
		{
			return LevelLocalizationTools.SelectString(this.memoryTypeName, this.GetNameTag());
		}

		// Token: 0x0400244A RID: 9290
		public string memoryTypeName = "unknown";

		// Token: 0x0400244B RID: 9291
		public string memoryTypeNameTagBase;

		// Token: 0x0400244C RID: 9292
		public string autoDetectTypeString = string.Empty;

		// Token: 0x0400244D RID: 9293
		public List<PhotographicMemoryItem> memories = new List<PhotographicMemoryItem>();

		// Token: 0x0400244E RID: 9294
		[NonSerialized]
		public int m_nLastRememberedIndex = -1;

		// Token: 0x0400244F RID: 9295
		private string m_sCachedNameTag = string.Empty;

		// Token: 0x04002450 RID: 9296
		private string m_sCachedNameNotRememberedTag = string.Empty;
	}

	// Token: 0x020002DC RID: 732
	public class MEMORYSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001CE5 RID: 7397 RVA: 0x000E9208 File Offset: 0x000E7408
		private static void Serialize_States(BinaryReader hBinaryReader, ref PhotographicMemoryItem.StateFlags[] hStateArray)
		{
			int num = hBinaryReader.ReadInt32();
			hStateArray = new PhotographicMemoryItem.StateFlags[num];
			for (int i = 0; i < num; i++)
			{
				hStateArray[i] = (PhotographicMemoryItem.StateFlags)hBinaryReader.ReadByte();
			}
		}

		// Token: 0x06001CE6 RID: 7398 RVA: 0x000E923C File Offset: 0x000E743C
		private static void Serialize_States(BinaryWriter hBinaryWriter, ref PhotographicMemoryItem.StateFlags[] hStateArray)
		{
			int num = ((hStateArray == null) ? 0 : hStateArray.Length);
			hBinaryWriter.Write(num);
			for (int i = 0; i < num; i++)
			{
				hBinaryWriter.Write((byte)hStateArray[i]);
			}
		}

		// Token: 0x06001CE7 RID: 7399 RVA: 0x000E9274 File Offset: 0x000E7474
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			int num = hBinaryReader.ReadInt32();
			this.m_hWrappers = new ContemplateLogic.MEMORYSTATE.MemoryTypeWrapper[num];
			int i = 0;
			int num2 = this.m_hWrappers.Length;
			while (i < num2)
			{
				ContemplateLogic.MEMORYSTATE.MemoryTypeWrapper memoryTypeWrapper = (this.m_hWrappers[i] = new ContemplateLogic.MEMORYSTATE.MemoryTypeWrapper());
				memoryTypeWrapper.m_nLastRememberedIndex = hBinaryReader.ReadInt32();
				ContemplateLogic.MEMORYSTATE.Serialize_States(hBinaryReader, ref memoryTypeWrapper.m_nStateFlags);
				i++;
			}
		}

		// Token: 0x06001CE8 RID: 7400 RVA: 0x000E92D4 File Offset: 0x000E74D4
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.m_hWrappers.Length);
			int i = 0;
			int num = this.m_hWrappers.Length;
			while (i < num)
			{
				ContemplateLogic.MEMORYSTATE.MemoryTypeWrapper memoryTypeWrapper = this.m_hWrappers[i];
				hBinaryWriter.Write(memoryTypeWrapper.m_nLastRememberedIndex);
				ContemplateLogic.MEMORYSTATE.Serialize_States(hBinaryWriter, ref memoryTypeWrapper.m_nStateFlags);
				i++;
			}
		}

		// Token: 0x06001CE9 RID: 7401 RVA: 0x000E9328 File Offset: 0x000E7528
		public static void SetSaveFlags(List<PhotographicMemoryItem> hList, ref PhotographicMemoryItem.StateFlags[] hStatesArray)
		{
			hStatesArray = new PhotographicMemoryItem.StateFlags[hList.Count];
			int i = 0;
			int count = hList.Count;
			while (i < count)
			{
				hStatesArray[i] = hList[i].GetFlags();
				i++;
			}
		}

		// Token: 0x04002451 RID: 9297
		public ContemplateLogic.MEMORYSTATE.MemoryTypeWrapper[] m_hWrappers;

		// Token: 0x02000504 RID: 1284
		public class MemoryTypeWrapper
		{
			// Token: 0x04002EF2 RID: 12018
			public PhotographicMemoryItem.StateFlags[] m_nStateFlags;

			// Token: 0x04002EF3 RID: 12019
			public int m_nLastRememberedIndex;
		}
	}
}
