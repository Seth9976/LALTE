using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000199 RID: 409
public class UIElement_Notebook : UIElement
{
	// Token: 0x060014D5 RID: 5333 RVA: 0x000B0185 File Offset: 0x000AE385
	private NotebookConfig GetConfig()
	{
		if (this.m_nMode != UIElement_Notebook.Mode.Notebook)
		{
			return this.personalHistoryConfig;
		}
		return this.notebookConfig;
	}

	// Token: 0x060014D6 RID: 5334 RVA: 0x000B019C File Offset: 0x000AE39C
	private void Clear()
	{
		int i = 0;
		int count = this.m_hTexts.Count;
		while (i < count)
		{
			this.m_hTexts[i].Release();
			i++;
		}
		this.m_hTexts.Clear();
		if (this.m_hPageIndicator != null)
		{
			this.m_hPageIndicator.Release();
		}
		this.m_hPageIndicator = null;
		this.m_hPageEnd.Clear();
	}

	// Token: 0x060014D7 RID: 5335 RVA: 0x000B0202 File Offset: 0x000AE402
	public void OnDestroy()
	{
		this.Clear();
	}

	// Token: 0x060014D8 RID: 5336 RVA: 0x000B020A File Offset: 0x000AE40A
	public void OnReset()
	{
		this.Clear();
		this.m_nSelectedIndex = 0;
	}

	// Token: 0x060014D9 RID: 5337 RVA: 0x000B0219 File Offset: 0x000AE419
	private void OnEnable()
	{
		this.m_nLastLanguage = SGTextHandler.l_nCurrentLanguage;
	}

	// Token: 0x060014DA RID: 5338 RVA: 0x000B0226 File Offset: 0x000AE426
	public void OnDisable()
	{
		this.Clear();
	}

	// Token: 0x060014DB RID: 5339 RVA: 0x000B0230 File Offset: 0x000AE430
	public void OnOpenNotebook(UIElement_Notebook.Mode nMode = UIElement_Notebook.Mode.Notebook)
	{
		this.m_nMode = nMode;
		this.m_bUpdatePending = true;
		this.m_bSelectLastPage = true;
		this.m_nSelectedIndex = 0;
		this.GetConfig().notebookOpenSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
	}

	// Token: 0x060014DC RID: 5340 RVA: 0x000B0288 File Offset: 0x000AE488
	public void RequestPrevPage()
	{
		if (!this.IsFirstPage())
		{
			this.m_bUpdatePending = true;
			this.m_nSelectedIndex--;
			this.m_fTimeSinceChange = 0f;
			this.GetConfig().notebookPrevPageSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
		}
	}

	// Token: 0x060014DD RID: 5341 RVA: 0x000B02EC File Offset: 0x000AE4EC
	public void RequestNextPage()
	{
		if (!this.IsLastPage())
		{
			this.m_bUpdatePending = true;
			this.m_nSelectedIndex++;
			this.m_fTimeSinceChange = 0f;
			this.GetConfig().notebookNextPageSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
		}
	}

	// Token: 0x060014DE RID: 5342 RVA: 0x000B0350 File Offset: 0x000AE550
	public override void PreDrawUpdate()
	{
		TextPreset noteTextPreset = this.GetConfig().noteTextPreset;
		if (noteTextPreset != null)
		{
			base.SetupRenderingForUIMode(noteTextPreset.uiRenderMode);
		}
		base.PreDrawUpdate();
	}

	// Token: 0x060014DF RID: 5343 RVA: 0x000B0384 File Offset: 0x000AE584
	public void OnCloseNotebook()
	{
		this.GetConfig().notebookCloseSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
	}

	// Token: 0x060014E0 RID: 5344 RVA: 0x000B03C0 File Offset: 0x000AE5C0
	private void Refresh()
	{
		NotebookConfig config = this.GetConfig();
		if (config == null)
		{
			int i = 0;
			int count = this.m_hTexts.Count;
			while (i < count)
			{
				this.m_hTexts[i].Release();
				i++;
			}
			this.m_hTexts.Clear();
			return;
		}
		SGPooledList<InteractHandler.NotebookEntryState> sgpooledList = InteractHandler.Instance.GetNotebookEntries();
		SGPooledList<InteractHandler.PersonalHistoryEntry> sgpooledList2 = InteractHandler.Instance.GetPersonalHistoryEntries();
		UIElement_Notebook.Mode nMode = this.m_nMode;
		if (nMode != UIElement_Notebook.Mode.Notebook)
		{
			if (nMode == UIElement_Notebook.Mode.PersonalHistory)
			{
				sgpooledList = null;
			}
		}
		else
		{
			sgpooledList2 = null;
		}
		UIElement_Notebook.Internal_Selector internal_Selector = new UIElement_Notebook.Internal_Selector(sgpooledList, sgpooledList2, config);
		List<string> list;
		using (new SGScopedTempList<string>(out list))
		{
			SGTextHandler.Language l_nCurrentLanguage = SGTextHandler.l_nCurrentLanguage;
			bool flag = internal_Selector.Count != this.m_hTexts.Count || this.m_nLastLanguage != l_nCurrentLanguage;
			if (!flag)
			{
				int j = 0;
				int count2 = this.m_hTexts.Count;
				while (j < count2)
				{
					list.Clear();
					if (internal_Selector.SelectByIndex(j, list))
					{
						SGGlyphString sgglyphString = this.m_hTexts[j];
						sgglyphString.SetUseDynamicScaling(this.autoScaleContent);
						if (sgglyphString.NeedsRefresh(list, config.noteTextPreset, config.notebookWidth, this.m_nFontScaling))
						{
							flag = true;
							break;
						}
					}
					j++;
				}
			}
			if (flag)
			{
				this.m_nLastLanguage = l_nCurrentLanguage;
				int k = 0;
				int count3 = this.m_hTexts.Count;
				while (k < count3)
				{
					this.m_hTexts[k].Release();
					k++;
				}
				this.m_hTexts.Clear();
				this.m_hPageEnd.Clear();
				base.transform.localToWorldMatrix * Matrix4x4.Translate(new Vector3(0f, -config.notebookOffsetY, 0f));
				int num = 0;
				int l = 0;
				int count4 = internal_Selector.Count;
				while (l < count4)
				{
					list.Clear();
					if (internal_Selector.SelectByIndex(l, list))
					{
						SGGlyphString sgglyphString2 = SGGlyphString.CreateGlyphString(list, config.noteTextPreset, this.m_nFontScaling);
						this.m_hTexts.Add(sgglyphString2);
						sgglyphString2.SetUseDynamicScaling(this.autoScaleContent);
						sgglyphString2.SetTextRectWidth(config.notebookWidth);
						sgglyphString2.Apply(false);
						num += sgglyphString2.GetNumLines();
						if (num >= config.maxLinesPerPage)
						{
							this.m_hPageEnd.Add(this.m_hTexts.Count - 1);
							num = 0;
						}
					}
					l++;
				}
				if (num > 0 || this.m_hPageEnd.Count == 0)
				{
					this.m_hPageEnd.Add(this.m_hTexts.Count - 1);
				}
			}
			if (this.m_hPageEnd.Count > 0)
			{
				this.m_nSelectedIndex = Mathf.Min(this.m_nSelectedIndex, this.m_hPageEnd.Count - 1);
			}
			else
			{
				this.m_nSelectedIndex = 0;
			}
		}
	}

	// Token: 0x060014E1 RID: 5345 RVA: 0x000B06B0 File Offset: 0x000AE8B0
	public void MarkUpdatePending()
	{
		this.m_bUpdatePending = true;
	}

	// Token: 0x060014E2 RID: 5346 RVA: 0x000B06B9 File Offset: 0x000AE8B9
	public bool IsFirstPage()
	{
		return this.m_hPageEnd.Count == 1 || this.m_nSelectedIndex == 0;
	}

	// Token: 0x060014E3 RID: 5347 RVA: 0x000B06D4 File Offset: 0x000AE8D4
	public bool IsLastPage()
	{
		return this.m_hPageEnd.Count == 1 || this.m_nSelectedIndex == this.m_hPageEnd.Count - 1;
	}

	// Token: 0x060014E4 RID: 5348 RVA: 0x000B06FC File Offset: 0x000AE8FC
	private void UpdateNotebook(float fDeltaTime)
	{
		if (!this.m_bUpdatePending)
		{
			return;
		}
		NotebookConfig config = this.GetConfig();
		this.m_bUpdatePending = false;
		this.m_fTimeSinceChange += fDeltaTime;
		if (this.m_bSelectLastPage)
		{
			this.m_bSelectLastPage = false;
		}
		if (this.m_hPageIndicator != null)
		{
			this.m_hPageIndicator.SetUseDynamicScaling(this.autoScaleContent);
		}
		if (this.m_hPageIndicator == null || this.m_nPageIndicatorCount != this.m_hPageEnd.Count || this.m_nPageIndicatorIndex != this.m_nSelectedIndex || this.m_hPageIndicator.NeedsRefresh(this.m_hPageIndicatorString, config.pageIndicatorPreset, config.notebookWidth, this.m_nFontScaling))
		{
			if (this.m_hPageIndicator != null)
			{
				this.m_hPageIndicator.Release();
				this.m_hPageIndicator = null;
			}
			this.m_nPageIndicatorIndex = this.m_nSelectedIndex;
			this.m_nPageIndicatorCount = this.m_hPageEnd.Count;
			this.m_hPageIndicatorString.Clear();
			SGFW.GameUtils.AppendIntegerString(this.m_hPageIndicatorString, this.m_nPageIndicatorIndex + 1);
			this.m_hPageIndicatorString.Add("/");
			SGFW.GameUtils.AppendIntegerString(this.m_hPageIndicatorString, this.m_nPageIndicatorCount);
			this.m_hPageIndicator = SGGlyphString.CreateGlyphString(this.m_hPageIndicatorString, config.pageIndicatorPreset, this.m_nFontScaling);
			this.m_hPageIndicator.SetUseDynamicScaling(this.autoScaleContent);
			this.m_hPageIndicator.SetTextRectWidth(config.notebookWidth);
			this.m_hPageIndicator.Apply(false);
		}
		InteractHandler.NavigationElement navigationElement = InteractHandler.NavigationElement.None;
		if (this.m_nPageIndicatorIndex > 0)
		{
			navigationElement |= InteractHandler.NavigationElement.ArrowLeft;
		}
		if (this.m_nPageIndicatorCount > 0 && this.m_nPageIndicatorIndex < this.m_nPageIndicatorCount - 1)
		{
			navigationElement |= InteractHandler.NavigationElement.ArrowRight;
		}
		InteractHandler.Instance.ShowNavigationElements(navigationElement);
	}

	// Token: 0x060014E5 RID: 5349 RVA: 0x000B08A0 File Offset: 0x000AEAA0
	private bool GetDrawRange(out int nStartIndex, out int nEndIndex)
	{
		if (this.m_hPageEnd.Count == 0)
		{
			nStartIndex = (nEndIndex = 0);
			return false;
		}
		int nSelectedIndex = this.m_nSelectedIndex;
		nStartIndex = 0;
		nEndIndex = this.m_hPageEnd[nSelectedIndex];
		if (nSelectedIndex > 0)
		{
			nStartIndex = this.m_hPageEnd[nSelectedIndex - 1] + 1;
		}
		return true;
	}

	// Token: 0x060014E6 RID: 5350 RVA: 0x000B08F4 File Offset: 0x000AEAF4
	private void UpdateTransforms(int nIterStart, int nIterEnd)
	{
		NotebookConfig config = this.GetConfig();
		Matrix4x4 localToWorldMatrix = base.transform.localToWorldMatrix;
		Matrix4x4 matrix4x = localToWorldMatrix * Matrix4x4.Translate(new Vector3(0f, -config.notebookOffsetY, 0f));
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		Vector3 one = Vector3.one;
		global::UnityEngine.Random.State state = global::UnityEngine.Random.state;
		global::UnityEngine.Random.InitState(681657);
		for (int i = 0; i < nIterStart; i++)
		{
			global::UnityEngine.Random.Range(0f, 0f);
			global::UnityEngine.Random.Range(0f, 0f);
			global::UnityEngine.Random.Range(0f, 0f);
			global::UnityEngine.Random.Range(0f, 0f);
		}
		float num = 0f;
		for (int j = nIterStart; j <= nIterEnd; j++)
		{
			zero.x = global::UnityEngine.Random.Range(config.randomTranslationMinX, config.randomTranslationMaxX);
			zero.y = global::UnityEngine.Random.Range(-config.randomTranslationMaxY, -config.randomTranslationMinY);
			zero2.z = global::UnityEngine.Random.Range(-config.randomRotationMaxZ, -config.randomRotationMinZ);
			one.x = (one.y = global::UnityEngine.Random.Range(config.randomScaleMin, config.randomScaleMax));
			SGGlyphString sgglyphString = this.m_hTexts[j];
			Vector3 zero3 = Vector3.zero;
			zero3.x = config.notebookWidth * 0.5f;
			zero.x -= zero3.x;
			Matrix4x4 matrix4x2;
			SGFW.GameUtils.MatrixMultiply_Translate(ref matrix4x, new Vector3(0f, -num, 0f), out matrix4x2);
			matrix4x2 *= Matrix4x4.TRS(zero, Quaternion.Euler(zero2), one);
			SGFW.GameUtils.MatrixMultiply_TranslateInPlace(ref matrix4x2, zero3);
			matrix4x2.m03 = Mathf.Floor(matrix4x2.m03 * this.m_fResolutionScaler);
			matrix4x2.m13 = Mathf.Floor(matrix4x2.m13 * this.m_fResolutionScaler);
			sgglyphString.UpdateWorldTransform(ref matrix4x2);
			num += sgglyphString.GetTextHeightDynamic();
		}
		if (this.m_hPageIndicator != null)
		{
			Matrix4x4 matrix4x3 = localToWorldMatrix * Matrix4x4.Translate(new Vector3(config.pageIndicatorOffsetX, -config.pageIndicatorOffsetY));
			matrix4x3.m03 = Mathf.Floor(matrix4x3.m03 * this.m_fResolutionScaler);
			matrix4x3.m13 = Mathf.Floor(matrix4x3.m13 * this.m_fResolutionScaler);
			this.m_hPageIndicator.UpdateWorldTransform(ref matrix4x3);
		}
		global::UnityEngine.Random.state = state;
	}

	// Token: 0x060014E7 RID: 5351 RVA: 0x000B0B68 File Offset: 0x000AED68
	protected override void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		this.Refresh();
		this.UpdateNotebook(Time.deltaTime);
		int num;
		int num2;
		if (this.GetDrawRange(out num, out num2))
		{
			float num3 = Mathf.Clamp01(this.m_fTimeSinceChange / 0.2f);
			this.UpdateTransforms(num, num2);
			for (int i = num; i <= num2; i++)
			{
				SGGlyphString sgglyphString = this.m_hTexts[i];
				sgglyphString.SetAlphaScaler(this.m_fAlphaScaler * num3);
				sgglyphString.DrawInCommandBuffer(hCommandBuffer, -1, -1);
			}
			if (this.m_hPageIndicator != null)
			{
				this.m_hPageIndicator.SetAlphaScaler(this.m_fAlphaScaler);
				this.m_hPageIndicator.DrawInCommandBuffer(hCommandBuffer, -1, -1);
			}
		}
	}

	// Token: 0x04001902 RID: 6402
	[InlineEditableScriptableObject]
	public NotebookConfig notebookConfig;

	// Token: 0x04001903 RID: 6403
	[InlineEditableScriptableObject]
	public NotebookConfig personalHistoryConfig;

	// Token: 0x04001904 RID: 6404
	private List<int> m_hPageEnd = new List<int>();

	// Token: 0x04001905 RID: 6405
	private List<SGGlyphString> m_hTexts = new List<SGGlyphString>();

	// Token: 0x04001906 RID: 6406
	private SGGlyphString m_hPageIndicator;

	// Token: 0x04001907 RID: 6407
	private List<string> m_hPageIndicatorString = new List<string>(8);

	// Token: 0x04001908 RID: 6408
	private int m_nPageIndicatorIndex = -1;

	// Token: 0x04001909 RID: 6409
	private int m_nPageIndicatorCount = -1;

	// Token: 0x0400190A RID: 6410
	private int m_nSelectedIndex;

	// Token: 0x0400190B RID: 6411
	private float m_fTimeSinceChange;

	// Token: 0x0400190C RID: 6412
	private bool m_bUpdatePending = true;

	// Token: 0x0400190D RID: 6413
	private bool m_bSelectLastPage;

	// Token: 0x0400190E RID: 6414
	private SGGlyphCache.FontScaling m_nFontScaling = (SGGlyphCache.FontScaling)4097;

	// Token: 0x0400190F RID: 6415
	private UIElement_Notebook.Mode m_nMode;

	// Token: 0x04001910 RID: 6416
	private SGTextHandler.Language m_nLastLanguage = SGTextHandler.Language.Invalid;

	// Token: 0x02000454 RID: 1108
	public enum Mode
	{
		// Token: 0x04002B8F RID: 11151
		Notebook,
		// Token: 0x04002B90 RID: 11152
		PersonalHistory
	}

	// Token: 0x02000455 RID: 1109
	private struct Internal_Selector
	{
		// Token: 0x06002007 RID: 8199 RVA: 0x000F7754 File Offset: 0x000F5954
		public Internal_Selector(SGPooledList<InteractHandler.NotebookEntryState> hNotebookEntries, SGPooledList<InteractHandler.PersonalHistoryEntry> hHistoryEntries, NotebookConfig hConfig)
		{
			this.m_nCount = 0;
			this.m_hHistoryEntries = hHistoryEntries;
			this.m_hNotebookEntries = hNotebookEntries;
			this.m_bReverseSorting = hConfig.showNewestFirst;
			this.m_bHistoryTimeStamp = hConfig.showHistoryTimeStamp;
			if (this.m_hHistoryEntries != null)
			{
				this.m_nCount = this.m_hHistoryEntries.Count;
			}
			if (this.m_hNotebookEntries != null)
			{
				this.m_nCount = this.m_hNotebookEntries.Count;
			}
		}

		// Token: 0x06002008 RID: 8200 RVA: 0x000F77C0 File Offset: 0x000F59C0
		public bool SelectByIndex(int nIndex, List<string> hCombinedStrings)
		{
			if (this.m_bReverseSorting && this.m_nCount > 0)
			{
				nIndex = this.m_nCount - nIndex - 1;
			}
			if (this.m_hNotebookEntries != null)
			{
				InteractHandler.NotebookEntryState notebookEntryState = this.m_hNotebookEntries[nIndex];
				if ((notebookEntryState.m_nFlags & InteractHandler.NotebookEntryFlags.Strike) != InteractHandler.NotebookEntryFlags.None)
				{
					hCombinedStrings.Add("<strike>");
				}
				hCombinedStrings.Add(notebookEntryState.m_hNotebookEntry.GetText());
				return true;
			}
			if (this.m_hHistoryEntries != null)
			{
				this.m_hHistoryEntries[nIndex].GetText(hCombinedStrings, this.m_bHistoryTimeStamp);
				return true;
			}
			return false;
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06002009 RID: 8201 RVA: 0x000F784A File Offset: 0x000F5A4A
		public int Count
		{
			get
			{
				return this.m_nCount;
			}
		}

		// Token: 0x04002B91 RID: 11153
		private int m_nCount;

		// Token: 0x04002B92 RID: 11154
		private bool m_bReverseSorting;

		// Token: 0x04002B93 RID: 11155
		private bool m_bHistoryTimeStamp;

		// Token: 0x04002B94 RID: 11156
		private SGPooledList<InteractHandler.NotebookEntryState> m_hNotebookEntries;

		// Token: 0x04002B95 RID: 11157
		private SGPooledList<InteractHandler.PersonalHistoryEntry> m_hHistoryEntries;
	}
}
