using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000066 RID: 102
public class SGGlyphString
{
	// Token: 0x06000411 RID: 1041 RVA: 0x000199BF File Offset: 0x00017BBF
	public SGGlyphCache GetGlyphCache()
	{
		return this.m_hGlyphCache;
	}

	// Token: 0x06000412 RID: 1042 RVA: 0x000199C7 File Offset: 0x00017BC7
	public void WarmupBatchedMesh()
	{
		if (this.m_hBatchedMesh == null)
		{
			this.m_hBatchedMesh = new Mesh();
			this.m_hBatchedMesh.name = "SGGlyphString Mesh";
		}
	}

	// Token: 0x06000413 RID: 1043 RVA: 0x000199F4 File Offset: 0x00017BF4
	private float GetTextPresetAlpha()
	{
		switch (this.m_nTextPresetAlphaMode)
		{
		case SGGlyphString.TextPresetAlphaMode.UseDefault:
			return this.m_hTextPreset.alphaMultiplier;
		case SGGlyphString.TextPresetAlphaMode.UseSelected:
			return this.m_hTextPreset.selectedAlphaMultiplier;
		case SGGlyphString.TextPresetAlphaMode.UseUnselected:
			return this.m_hTextPreset.unselectedAlphaMultiplier;
		default:
			return 1f;
		}
	}

	// Token: 0x06000414 RID: 1044 RVA: 0x00019A45 File Offset: 0x00017C45
	public void SetTextPresetAlphaMode(SGGlyphString.TextPresetAlphaMode nTextPresetAlphaMode)
	{
		if (this.m_nTextPresetAlphaMode != nTextPresetAlphaMode)
		{
			this.m_nTextPresetAlphaMode = nTextPresetAlphaMode;
			this.SetAlphaScaler(this.m_fAlphaScaler);
		}
	}

	// Token: 0x06000415 RID: 1045 RVA: 0x00019A63 File Offset: 0x00017C63
	public float GetAscentDynamic()
	{
		return this.m_fAscentDynamic;
	}

	// Token: 0x06000416 RID: 1046 RVA: 0x00019A6C File Offset: 0x00017C6C
	private bool NeedsRefresh_CheckState(TextPreset hTextPreset, float fTextRectWidth, SGGlyphCache.FontScaling nFontScalingMode)
	{
		if (hTextPreset != this.m_hTextPreset)
		{
			return true;
		}
		if (hTextPreset == null)
		{
			return true;
		}
		if (nFontScalingMode != this.m_hGlyphCache.GetFontScalingMode())
		{
			return true;
		}
		float num = ((hTextPreset.maxLineWidth > 0f) ? hTextPreset.maxLineWidth : fTextRectWidth);
		if (this.m_hTextPreset.textRectWidthMode == TextPreset.TextRectWidthMode.GameView)
		{
			num = SGGlyphString.GetGameViewWidthAdapted();
		}
		if (num < 0f)
		{
			num = 0f;
		}
		if (Mathf.Abs(num - this.m_fAppliedMaxLineWidth) > 1f)
		{
			return true;
		}
		this.RefreshMetrics();
		return false;
	}

	// Token: 0x06000417 RID: 1047 RVA: 0x00019AFC File Offset: 0x00017CFC
	public bool NeedsRefresh(List<string> hTexts, TextPreset hTextPreset, float fTextRectWidth, SGGlyphCache.FontScaling nFontScalingMode)
	{
		if (this.m_bUsedDynamicScaling != this.m_bUseDynamicScaling)
		{
			return true;
		}
		if (hTexts.Count != this.m_hStrings.Count)
		{
			return true;
		}
		bool flag = true;
		int i = 0;
		int count = this.m_hStrings.Count;
		while (i < count)
		{
			string text = hTexts[i];
			string text2 = this.m_hStrings[i];
			if (text != text2)
			{
				return true;
			}
			if (!string.IsNullOrEmpty(text))
			{
				flag = false;
			}
			i++;
		}
		return !flag && this.NeedsRefresh_CheckState(hTextPreset, fTextRectWidth, nFontScalingMode);
	}

	// Token: 0x06000418 RID: 1048 RVA: 0x00019B84 File Offset: 0x00017D84
	public bool NeedsRefresh(string sText, TextPreset hTextPreset, float fTextRectWidth, SGGlyphCache.FontScaling nFontScalingMode)
	{
		if (this.m_bUsedDynamicScaling != this.m_bUseDynamicScaling)
		{
			return true;
		}
		if (1 != this.m_hStrings.Count)
		{
			return true;
		}
		bool flag = true;
		if (this.m_hStrings.Count == 1)
		{
			string text = this.m_hStrings[0];
			if (sText != text)
			{
				return true;
			}
			if (!string.IsNullOrEmpty(sText))
			{
				flag = false;
			}
		}
		return !flag && this.NeedsRefresh_CheckState(hTextPreset, fTextRectWidth, nFontScalingMode);
	}

	// Token: 0x06000419 RID: 1049 RVA: 0x00019BF2 File Offset: 0x00017DF2
	public int GetNumLineWidths()
	{
		return this.m_hLineWidths.Count;
	}

	// Token: 0x0600041A RID: 1050 RVA: 0x00019BFF File Offset: 0x00017DFF
	public float GetLineWidth(int nLineIndex)
	{
		return this.m_hLineWidths[nLineIndex];
	}

	// Token: 0x0600041B RID: 1051 RVA: 0x00019C0D File Offset: 0x00017E0D
	public float GetLineHeightDynamic()
	{
		return this.m_fLineHeightDynamic;
	}

	// Token: 0x0600041C RID: 1052 RVA: 0x00019C15 File Offset: 0x00017E15
	public SGGlyphMesh GetGlyphMeshFromIndex(int nIndex)
	{
		return this.m_hGlyphMeshes[nIndex];
	}

	// Token: 0x0600041D RID: 1053 RVA: 0x00019C23 File Offset: 0x00017E23
	public int GetNumGlyphMeshes()
	{
		return this.m_hGlyphMeshes.Count;
	}

	// Token: 0x0600041E RID: 1054 RVA: 0x00019C30 File Offset: 0x00017E30
	public SGGlyphMesh GetGlyphMeshFromCharacterIndex(int nIndex)
	{
		int i = 0;
		int count = this.m_hGlyphMeshes.Count;
		while (i < count)
		{
			SGGlyphMesh sgglyphMesh = this.m_hGlyphMeshes[i];
			if (sgglyphMesh.m_nCharacterInString == nIndex)
			{
				return sgglyphMesh;
			}
			i++;
		}
		return null;
	}

	// Token: 0x0600041F RID: 1055 RVA: 0x00019C6E File Offset: 0x00017E6E
	public int GetNumCharacters()
	{
		return this.m_nNumCharacters;
	}

	// Token: 0x06000420 RID: 1056 RVA: 0x00019C76 File Offset: 0x00017E76
	public int GetNumLines()
	{
		return this.m_nNumLines;
	}

	// Token: 0x06000421 RID: 1057 RVA: 0x00019C7E File Offset: 0x00017E7E
	public Bounds GetBounds()
	{
		return this.m_bounds;
	}

	// Token: 0x06000422 RID: 1058 RVA: 0x00019C86 File Offset: 0x00017E86
	public bool UsesDynamicScaling()
	{
		return this.m_bUseDynamicScaling;
	}

	// Token: 0x06000423 RID: 1059 RVA: 0x00019C90 File Offset: 0x00017E90
	public void GetCharacterIndicesForLines(int nNumLines, out int nStartCharacterIndex, out int nEndCharacterIndex)
	{
		nStartCharacterIndex = (nEndCharacterIndex = -1);
		if (nNumLines < this.m_nNumLines)
		{
			nStartCharacterIndex = 0;
			nEndCharacterIndex = 0;
			int i = 0;
			int count = this.m_hGlyphMeshes.Count;
			while (i < count)
			{
				if (this.m_hGlyphMeshes[i].m_nLineIndex < nNumLines)
				{
					nEndCharacterIndex = this.m_hGlyphMeshes[i].m_nCharacterInString;
				}
				i++;
			}
		}
	}

	// Token: 0x06000424 RID: 1060 RVA: 0x00019CF4 File Offset: 0x00017EF4
	public float GetTextHeightAtIndexDynamic(int nIndex)
	{
		float num = 0f;
		int num2 = -1;
		int i = 0;
		int count = this.m_hGlyphMeshes.Count;
		while (i < count)
		{
			SGGlyphMesh sgglyphMesh = this.m_hGlyphMeshes[i];
			if (sgglyphMesh.m_nCharacterInString > nIndex)
			{
				break;
			}
			num2 = sgglyphMesh.m_nLineIndex;
			i++;
		}
		for (int j = 0; j <= num2; j++)
		{
			num += this.m_hLineHeightsDynamic[j];
		}
		return num;
	}

	// Token: 0x06000425 RID: 1061 RVA: 0x00019D62 File Offset: 0x00017F62
	public void SetUseDynamicScaling(bool bUseDynamicScaling)
	{
		this.m_bUseDynamicScaling = bUseDynamicScaling;
	}

	// Token: 0x06000426 RID: 1062 RVA: 0x00019D6B File Offset: 0x00017F6B
	private float GetTextRectWidth()
	{
		if (this.m_hTextPreset.textRectWidthMode == TextPreset.TextRectWidthMode.GameView)
		{
			return SGGlyphString.GetGameViewWidthAdapted();
		}
		return this.m_fTextRectWidth;
	}

	// Token: 0x06000427 RID: 1063 RVA: 0x00019D87 File Offset: 0x00017F87
	public void SetTextRectWidth(float fTextRectWidth)
	{
		this.m_fTextRectWidth = fTextRectWidth;
	}

	// Token: 0x06000428 RID: 1064 RVA: 0x00019D90 File Offset: 0x00017F90
	public float GetTextHeightDynamic()
	{
		return this.m_fTextHeightDynamic;
	}

	// Token: 0x06000429 RID: 1065 RVA: 0x00019D98 File Offset: 0x00017F98
	public TextPreset GetTextPreset()
	{
		return this.m_hTextPreset;
	}

	// Token: 0x0600042A RID: 1066 RVA: 0x00019DA0 File Offset: 0x00017FA0
	public float GetTextWidthDynamic()
	{
		return this.m_fTextWidthDynamic;
	}

	// Token: 0x0600042B RID: 1067 RVA: 0x00019DA8 File Offset: 0x00017FA8
	public Matrix4x4 GetWorldTransform()
	{
		return this.m_mParentWorldTransform;
	}

	// Token: 0x0600042C RID: 1068 RVA: 0x00019DB0 File Offset: 0x00017FB0
	private SGGlyphString()
	{
		this.m_hBackgroundRanges.Alloc();
		this.m_hCensorRanges.Alloc();
		this.m_hStrikeRanges.Alloc();
		this.m_hUnderlineRanges.Alloc();
	}

	// Token: 0x0600042D RID: 1069 RVA: 0x00019FF0 File Offset: 0x000181F0
	private void ReleaseGlyphs()
	{
		int i = 0;
		int count = this.m_hPropertyOverrides.Count;
		while (i < count)
		{
			this.m_hGlyphCaching.ReturnMaterialPropertyBlock(this.m_hPropertyOverrides[i]);
			i++;
		}
		int j = 0;
		int count2 = this.m_hGlyphMeshes.Count;
		while (j < count2)
		{
			this.m_hGlyphCache.ReturnGlyphMesh(this.m_hGlyphMeshes[j]);
			j++;
		}
		if (this.m_hUnselectedOverride != null)
		{
			this.m_hGlyphCaching.ReturnMaterialPropertyBlock(this.m_hUnselectedOverride);
		}
		if (this.m_hSelectedOverride != null)
		{
			this.m_hGlyphCaching.ReturnMaterialPropertyBlock(this.m_hSelectedOverride);
		}
		this.m_hUnselectedOverride = null;
		this.m_hSelectedOverride = null;
		this.m_hGlyphMeshes.Clear();
		this.m_hImageGlyphs.Clear();
		this.m_hBatchedGlyphs.Clear();
		this.m_hNonBatchedGlyphs.Clear();
		this.m_hCursorMesh = null;
		this.m_hCensorAreas.Clear();
		this.m_hStrikeAreas.Clear();
		this.m_hUnderlineAreas.Clear();
		this.m_hBackgroundAreas.Clear();
		this.m_hPropertyOverrides.Clear();
		this.m_hCensorRanges.Clear();
		this.m_hStrikeRanges.Clear();
		this.m_hUnderlineRanges.Clear();
		this.m_hBackgroundRanges.Clear();
		this.m_hLineWidths.Clear();
		this.m_hLineHeightsDynamic.Clear();
		this.m_hPauseIndices.Clear();
	}

	// Token: 0x0600042E RID: 1070 RVA: 0x0001A152 File Offset: 0x00018352
	public void SetColor(Color cColor)
	{
		this.m_bHasCustomColor = true;
		this.m_cColor = cColor;
		this.m_hPropertyBlock.SetColor(SGShaderParam.Color, this.m_cColor);
	}

	// Token: 0x0600042F RID: 1071 RVA: 0x0001A178 File Offset: 0x00018378
	public void SetEmissiveColorsNoApply(Color cEmissive, Color cEmissive2)
	{
		this.m_bHasCustomEmissive = true;
		this.m_cEmissiveColor = cEmissive;
		this.m_cEmissiveColor2 = cEmissive2;
	}

	// Token: 0x06000430 RID: 1072 RVA: 0x0001A190 File Offset: 0x00018390
	public void SetEmissiveColors(Color cEmissive, Color cEmissive2)
	{
		this.m_bHasCustomEmissive = true;
		this.m_cEmissiveColor = cEmissive;
		this.m_cEmissiveColor2 = cEmissive2;
		this.m_hPropertyBlock.SetColor(SGShaderParam.EmissiveColor, this.m_cEmissiveColor);
		this.m_hPropertyBlock.SetColor(SGShaderParam.EmissiveColor2, this.m_cEmissiveColor2);
	}

	// Token: 0x06000431 RID: 1073 RVA: 0x0001A1DE File Offset: 0x000183DE
	public void SetAlphaScalerNoApply(float fAlphaScaler)
	{
		this.m_fAlphaScaler = fAlphaScaler;
	}

	// Token: 0x06000432 RID: 1074 RVA: 0x0001A1E8 File Offset: 0x000183E8
	public void SetAlphaScaler(float fAlphaScaler)
	{
		this.m_fAlphaScaler = fAlphaScaler;
		float num = this.m_fAlphaScaler * this.GetTextPresetAlpha();
		this.m_hPropertyBlock.SetFloat(SGShaderParam.AlphaScaler, num);
		int i = 0;
		int count = this.m_hPropertyOverrides.Count;
		while (i < count)
		{
			this.m_hPropertyOverrides[i].SetFloat(SGShaderParam.AlphaScaler, num);
			i++;
		}
		if (this.m_hUnselectedOverride != null)
		{
			this.m_hUnselectedOverride.SetFloat(SGShaderParam.AlphaScaler, this.m_hTextPreset.unselectedAlphaMultiplier * this.m_fAlphaScaler);
		}
		if (this.m_hSelectedOverride != null)
		{
			this.m_hSelectedOverride.SetFloat(SGShaderParam.AlphaScaler, this.m_hTextPreset.selectedAlphaMultiplier * this.m_fAlphaScaler);
		}
	}

	// Token: 0x06000433 RID: 1075 RVA: 0x0001A2A0 File Offset: 0x000184A0
	public void UpdateWorldTransform(ref Matrix4x4 mParentWorldTransform)
	{
		this.m_mParentWorldTransform = mParentWorldTransform;
		int i = 0;
		int count = this.m_hNonBatchedGlyphs.Count;
		while (i < count)
		{
			this.m_hNonBatchedGlyphs[i].UpdateWorldTransform(ref this.m_mParentWorldTransform);
			i++;
		}
		int j = 0;
		int count2 = this.m_hImageGlyphs.Count;
		while (j < count2)
		{
			this.m_hImageGlyphs[j].UpdateWorldTransform(ref this.m_mParentWorldTransform);
			j++;
		}
		if (this.m_hCursorMesh != null)
		{
			this.m_hCursorMesh.UpdateWorldTransform(ref mParentWorldTransform);
		}
	}

	// Token: 0x06000434 RID: 1076 RVA: 0x0001A32B File Offset: 0x0001852B
	public void ApplyWithTransform(ref Matrix4x4 mParentWorldTransform)
	{
		this.m_mParentWorldTransform = mParentWorldTransform;
		this.Apply(true);
	}

	// Token: 0x06000435 RID: 1077 RVA: 0x0001A340 File Offset: 0x00018540
	public static void ReleaseInstance(ref SGGlyphString hGlyphString)
	{
		if (hGlyphString != null)
		{
			hGlyphString.Release();
		}
		hGlyphString = null;
	}

	// Token: 0x06000436 RID: 1078 RVA: 0x0001A350 File Offset: 0x00018550
	public static void ReleaseInstances(List<SGGlyphString> hGlyphStrings, bool bClearList)
	{
		int i = 0;
		int count = hGlyphStrings.Count;
		while (i < count)
		{
			SGGlyphString sgglyphString = hGlyphStrings[i];
			SGGlyphString.ReleaseInstance(ref sgglyphString);
			hGlyphStrings[i] = null;
			i++;
		}
		if (bClearList)
		{
			hGlyphStrings.Clear();
		}
	}

	// Token: 0x06000437 RID: 1079 RVA: 0x0001A390 File Offset: 0x00018590
	public void SetCursorTime(float fTime)
	{
		this.m_fCursorTime = fTime;
	}

	// Token: 0x06000438 RID: 1080 RVA: 0x0001A399 File Offset: 0x00018599
	public void SetShowCursor(bool bValue)
	{
		if (bValue)
		{
			this.m_nCursorFlags |= SGGlyphString.CursorFlags.Show;
			return;
		}
		this.m_nCursorFlags &= (SGGlyphString.CursorFlags)(-2);
	}

	// Token: 0x06000439 RID: 1081 RVA: 0x0001A3BC File Offset: 0x000185BC
	public void Release()
	{
		this.ReleaseGlyphs();
		this.m_nRenderModeFlags = SGGlyphString.RenderModeFlags.All;
		this.m_nNumLines = 0;
		this.m_nNumCharacters = 0;
		this.m_nCursorFlags = SGGlyphString.CursorFlags.Show;
		this.m_fCursorTime = -1f;
		this.m_hStrings.Clear();
		this.m_hGlyphCache.ReturnMaterialInstance(this.m_hMaterial, this.m_hMaterialInstance);
		this.m_hGlyphCache.Release();
		this.m_hGlyphCache = null;
		this.m_hMaterial = (this.m_hMaterialInstance = null);
		this.m_hTextPreset = null;
		if (this.m_hTextHandler != null)
		{
			this.m_hGlyphCaching.ReturnGlyphString(this);
			this.m_hGlyphCaching.ReturnMaterialPropertyBlock(this.m_hPropertyBlock);
			this.m_hPropertyBlock = null;
			this.m_hTextHandler = null;
			this.m_hGlyphCaching = null;
		}
		this.m_cColor = Color.white;
		this.m_cEmissiveColor = new Color(0f, 0f, 0f, 0f);
		this.m_cEmissiveColor2 = new Color(0f, 0f, 0f, 0f);
		this.m_bounds = default(Bounds);
		this.m_nRenderLayer = 0;
		this.m_fAlphaScaler = 1f;
		this.m_fTextRectWidth = -1f;
		this.m_vFadePlane1 = Vector4.zero;
		this.m_vFadePlane0 = Vector4.zero;
		this.m_fFadeDistance0 = -1f;
		this.m_fFadeDistance1 = -1f;
		this.m_bHasFadeParams = false;
		this.m_bAdditivePlane1 = false;
		this.m_fDynamicToUiScaler = 1f;
		this.m_fTextWidthDynamic = 0f;
		this.m_fTextHeightDynamic = 0f;
		this.m_fLineHeightDynamic = 0f;
		this.m_fAscentDynamic = 0f;
		this.m_nTextPresetAlphaMode = SGGlyphString.TextPresetAlphaMode.UseDefault;
		this.m_bHasCustomColor = false;
		this.m_bHasCustomEmissive = false;
		this.m_bUseDynamicScaling = true;
		this.m_bUsedDynamicScaling = true;
		this.m_vCurrentMargins = Vector2.zero;
	}

	// Token: 0x0600043A RID: 1082 RVA: 0x0001A594 File Offset: 0x00018794
	private static float GetGameViewWidthAdapted()
	{
		SGDeviceSpecific deviceSpecific = SGFW.DeviceSpecific;
		float num = (float)deviceSpecific.GAMEVIEW_HEIGHT / 1080f;
		return (float)deviceSpecific.GAMEVIEW_WIDTH / num;
	}

	// Token: 0x0600043B RID: 1083 RVA: 0x0001A5BC File Offset: 0x000187BC
	private float GetMaxLineWidthDynamic()
	{
		if (this.m_hTextPreset.textRectWidthMode == TextPreset.TextRectWidthMode.GameView)
		{
			return SGGlyphString.GetGameViewWidthAdapted();
		}
		if (this.m_hTextPreset.maxLineWidth >= 0f)
		{
			return this.m_hTextPreset.maxLineWidth;
		}
		return this.m_fTextRectWidth;
	}

	// Token: 0x0600043C RID: 1084 RVA: 0x0001A5F6 File Offset: 0x000187F6
	private void CalculateHorizontalOffset(SGAlignment nStringAlignment, out float fHorizontalOffset)
	{
		fHorizontalOffset = SGAlignmentHelper.CalculateMarginOffset(nStringAlignment, this.GetTextRectWidth(), this.m_vCurrentMargins);
	}

	// Token: 0x0600043D RID: 1085 RVA: 0x0001A60C File Offset: 0x0001880C
	private float GetScaling()
	{
		if (!this.m_bUseDynamicScaling)
		{
			return this.m_hGlyphCache.GetFontScaler();
		}
		return 1f;
	}

	// Token: 0x0600043E RID: 1086 RVA: 0x0001A627 File Offset: 0x00018827
	private void UpdateScaling()
	{
		this.m_fDynamicToUiScaler = this.GetScaling();
	}

	// Token: 0x0600043F RID: 1087 RVA: 0x0001A635 File Offset: 0x00018835
	private void SetCurrentMargins(float fLeftMargin, float fRightMargin)
	{
		this.m_vCurrentMargins.x = Mathf.Max(0f, fLeftMargin);
		this.m_vCurrentMargins.y = Mathf.Max(0f, fRightMargin);
	}

	// Token: 0x06000440 RID: 1088 RVA: 0x0001A664 File Offset: 0x00018864
	private void GetActualTexts(List<string> hStrings)
	{
		hStrings.Clear();
		SGTextHandler textHandler = SGFW.TextHandler;
		int i = 0;
		int count = this.m_hStrings.Count;
		while (i < count)
		{
			string text = this.m_hStrings[i];
			if (!string.IsNullOrEmpty(text))
			{
				if (SGTextHandler.IsTag(text))
				{
					text = textHandler.GetText(text);
				}
				hStrings.Add(text);
			}
			i++;
		}
	}

	// Token: 0x06000441 RID: 1089 RVA: 0x0001A6C4 File Offset: 0x000188C4
	public void Apply(bool bUpdateWorldTransform)
	{
		this.UpdateScaling();
		this.m_fTextHeightDynamic = 0f;
		this.m_fTextWidthDynamic = 0f;
		this.m_fLineHeightDynamic = 0f;
		this.m_fAscentDynamic = 0f;
		this.ReleaseGlyphs();
		this.GetActualTexts(SGGlyphString.l_hApplyTempList);
		this.m_bUsedDynamicScaling = this.m_bUseDynamicScaling;
		this.m_fAppliedMaxLineWidth = 0f;
		if (SGGlyphString.l_hApplyTempList.Count == 0 || this.m_hTextPreset == null)
		{
			this.m_bounds = default(Bounds);
			return;
		}
		this.m_bBatchedMeshIsDirty = true;
		this.m_nBatchedMeshRangeStartIndex = -1;
		this.m_nBatchedMeshRangeEndIndex = -1;
		this.m_bRectsDirty = true;
		this.m_nRectsRangeStartIndex = -1;
		this.m_nRectsRangeEndIndex = -1;
		this.m_vMinDynamic = new Vector3(float.MaxValue, float.MaxValue, 0f);
		this.m_vMaxDynamic = new Vector3(float.MinValue, float.MinValue, 0f);
		this.m_hPropertyBlock.SetColor(SGShaderParam.Color, this.m_cColor);
		this.m_hPropertyBlock.SetFloat(SGShaderParam.AlphaScaler, this.m_fAlphaScaler * this.GetTextPresetAlpha());
		this.m_hPropertyBlock.SetColor(SGShaderParam.EmissiveColor, this.m_cEmissiveColor);
		this.m_hPropertyBlock.SetColor(SGShaderParam.EmissiveColor2, this.m_cEmissiveColor2);
		List<SGGlyph> list = SGGlyphString.l_hTempGlyphList;
		SGTextProcessing.GetGlyphs(this.m_hGlyphCache, this.m_hTextPreset, SGGlyphString.l_hApplyTempList, list);
		SGGlyphString.l_hApplyTempList.Clear();
		int count = list.Count;
		if (this.m_hGlyphMeshes.Capacity < count)
		{
			this.m_hGlyphMeshes.Capacity = count;
		}
		if (this.m_hBatchedGlyphs.Capacity < count)
		{
			this.m_hBatchedGlyphs.Capacity = count;
		}
		this.m_nNumLines = 0;
		this.m_nNumCharacters = 0;
		int num = 0;
		this.m_fTextWidthDynamic = 0f;
		int num2 = this.m_hTextPreset.fontSize;
		float num3 = (float)num2;
		float num4 = 0f;
		float num5 = this.GetMaxLineWidthDynamic();
		float num6 = 0f;
		Font font = this.m_hGlyphCache.GetFont();
		float num7 = this.m_hTextHandler.GetFontSizeScaling(this.m_hTextPreset.fontType) * num3 / (float)font.fontSize;
		this.m_fAscentDynamic = Mathf.Round((float)font.ascent * num7);
		this.m_fAppliedMaxLineWidth = num5;
		if (this.m_fAppliedMaxLineWidth < 0f)
		{
			this.m_fAppliedMaxLineWidth = 0f;
		}
		this.m_fLineHeightDynamic = Mathf.Round((float)num2 * this.m_hTextPreset.GetLineHeightScaling() * this.m_hTextHandler.GetLineHeightScaling(this.m_hTextPreset.fontType));
		float num8 = this.m_fLineHeightDynamic;
		int i = 0;
		int num9 = -1;
		bool flag = true;
		float num10 = 0f;
		SGAlignment textAlignment = this.m_hTextPreset.GetTextAlignment();
		SGAlignment sgalignment = textAlignment;
		SGAlignment pivotAlignment = this.m_hTextPreset.GetPivotAlignment();
		bool flag2 = pivotAlignment != (SGAlignment.HLeft | SGAlignment.VBottom);
		float textRectWidth = this.GetTextRectWidth();
		this.SetCurrentMargins(this.m_hTextPreset.textRectMarginLeft, this.m_hTextPreset.textRectMarginRight);
		if (textRectWidth > 0f)
		{
			num5 = SGAlignmentHelper.CalculateMaxWidthWithMargins(textRectWidth, this.m_vCurrentMargins);
		}
		this.CalculateHorizontalOffset(sgalignment, out num6);
		SGGlyph sgglyph = null;
		float num11 = 0f;
		float num12 = 0f;
		bool flag3 = this.m_hTextPreset.justifyText;
		MaterialPropertyBlock materialPropertyBlock = this.m_hPropertyBlock;
		List<SGGlyphMesh> list2 = this.m_hBatchedGlyphs;
		bool flag4 = true;
		bool flag5 = false;
		this.m_hCensorRanges.Clear();
		this.m_hStrikeRanges.Clear();
		this.m_hUnderlineRanges.Clear();
		this.m_hBackgroundRanges.Clear();
		SGGlyphString.l_hSpaceIndices.Clear();
		bool flag6 = false;
		while (i < count)
		{
			if (SGTextProcessing.GetNextWordRangeDynamic(list, count, num10, num5, i, out num9) == SGTextProcessing.WordRangeResult.GlyphsNeedLineBreak)
			{
				if (!flag)
				{
					if (flag3)
					{
						float num13 = num5 - num10;
						float num14 = 0f;
						int count2 = SGGlyphString.l_hSpaceIndices.Count;
						if (count2 > 0)
						{
							if ((sgalignment & SGAlignment.HLeft) == SGAlignment.Invalid)
							{
								num14 = num13;
							}
							num13 /= (float)count2;
						}
						SGGlyphString.l_hCharacterOffset.Clear();
						int num15 = 0;
						int j = num;
						int count3 = this.m_hGlyphMeshes.Count;
						while (j < count3)
						{
							SGGlyphString.l_hCharacterOffset.Add(num13 * (float)num15);
							if (num15 < count2)
							{
								int num16 = SGGlyphString.l_hSpaceIndices[num15];
								if (j >= num16)
								{
									while (num16 == SGGlyphString.l_hSpaceIndices[num15])
									{
										num15++;
										if (num15 == SGGlyphString.l_hSpaceIndices.Count)
										{
											break;
										}
									}
								}
							}
							j++;
						}
						this.BreakLine(this.m_hGlyphMeshes, num4 + num14, num8, sgalignment, ref num, SGGlyphString.l_hCharacterOffset);
						if ((sgalignment & SGAlignment.HLeft) != SGAlignment.Invalid)
						{
							this.m_vMaxDynamic.x = Mathf.Max(this.m_vMaxDynamic.x, this.m_vMinDynamic.x + num5);
						}
					}
					else
					{
						this.BreakLine(this.m_hGlyphMeshes, num4, num8, sgalignment, ref num, null);
					}
					SGGlyphString.l_hSpaceIndices.Clear();
					this.m_nNumLines++;
					num4 = (num10 = 0f);
				}
				while (i < count && SGTextProcessing.IsSpace(list[i]))
				{
					i++;
				}
				if (i < count && list[i] == SGSpecialGlyph.l_hNewLineGlyph)
				{
					i++;
				}
			}
			else
			{
				flag = false;
			}
			for (int k = i; k <= num9; k++)
			{
				SGGlyph sgglyph2 = list[k];
				SGGlyph.SpecialGlyphType nSpecialGlyphType = sgglyph2.m_nSpecialGlyphType;
				if (nSpecialGlyphType != SGGlyph.SpecialGlyphType.Invalid && nSpecialGlyphType != SGGlyph.SpecialGlyphType.Image)
				{
					switch (nSpecialGlyphType)
					{
					case SGGlyph.SpecialGlyphType.NewLine:
						this.BreakLine(this.m_hGlyphMeshes, num4, num8, sgalignment, ref num, null);
						SGGlyphString.l_hSpaceIndices.Clear();
						sgalignment = textAlignment;
						this.CalculateHorizontalOffset(sgalignment, out num6);
						flag3 = this.m_hTextPreset.justifyText;
						this.m_nNumLines++;
						this.m_nNumCharacters++;
						num4 = (num10 = 0f);
						num8 = this.m_fLineHeightDynamic;
						flag = true;
						while (num9 + 1 < count)
						{
							if (!SGTextProcessing.IsSpace(list[num9 + 1]))
							{
								break;
							}
							num9++;
						}
						break;
					case SGGlyph.SpecialGlyphType.Tab:
					{
						if (sgglyph == null)
						{
							sgglyph = this.m_hGlyphCache.GetGlyphInstance(num2, ' ', FontStyle.Normal);
							this.GetGlyphMaxXAndAdvance(sgglyph, out num11, out num12);
						}
						for (int l = 0; l < 4; l++)
						{
							num4 = num10 + num11;
							num10 += num12;
						}
						this.m_nNumCharacters++;
						break;
					}
					case SGGlyph.SpecialGlyphType.LeftAlign:
						sgalignment = (sgalignment & ~(SGAlignment.HLeft | SGAlignment.HCenter | SGAlignment.HRight)) | SGAlignment.HLeft;
						this.CalculateHorizontalOffset(sgalignment, out num6);
						break;
					case SGGlyph.SpecialGlyphType.CenterAlign:
						sgalignment = (sgalignment & ~(SGAlignment.HLeft | SGAlignment.HCenter | SGAlignment.HRight)) | SGAlignment.HCenter;
						this.CalculateHorizontalOffset(sgalignment, out num6);
						break;
					case SGGlyph.SpecialGlyphType.RightAlign:
						sgalignment = (sgalignment & ~(SGAlignment.HLeft | SGAlignment.HCenter | SGAlignment.HRight)) | SGAlignment.HRight;
						this.CalculateHorizontalOffset(sgalignment, out num6);
						break;
					case SGGlyph.SpecialGlyphType.MarginModifier:
					{
						Vector2 vector;
						this.m_hTextPreset.GetMargins(SGSpecialGlyph.GetModifierIndex(sgglyph2), out vector);
						this.SetCurrentMargins(vector.x, vector.y);
						if (textRectWidth > 0f)
						{
							num5 = SGAlignmentHelper.CalculateMaxWidthWithMargins(textRectWidth, this.m_vCurrentMargins);
						}
						this.CalculateHorizontalOffset(sgalignment, out num6);
						break;
					}
					case SGGlyph.SpecialGlyphType.Justify:
						flag3 = true;
						break;
					case SGGlyph.SpecialGlyphType.ColorModifier:
					{
						materialPropertyBlock = this.m_hGlyphCaching.GetMaterialPropertyBlock();
						Color colorModifierColor = SGSpecialGlyph.GetColorModifierColor(sgglyph2);
						materialPropertyBlock.SetFloat(SGShaderParam.AlphaScaler, this.m_fAlphaScaler * this.GetTextPresetAlpha());
						materialPropertyBlock.SetColor(SGShaderParam.EmissiveColor, colorModifierColor);
						materialPropertyBlock.SetColor(SGShaderParam.EmissiveColor2, colorModifierColor);
						this.m_hPropertyOverrides.Add(materialPropertyBlock);
						list2 = this.m_hNonBatchedGlyphs;
						flag4 = false;
						break;
					}
					case SGGlyph.SpecialGlyphType.EndColorModifier:
						materialPropertyBlock = this.m_hPropertyBlock;
						list2 = this.m_hBatchedGlyphs;
						flag4 = true;
						break;
					case SGGlyph.SpecialGlyphType.NonBreakableSpace:
						if (sgglyph == null)
						{
							sgglyph = this.m_hGlyphCache.GetGlyphInstance(num2, ' ', FontStyle.Normal);
							this.GetGlyphMaxXAndAdvance(sgglyph, out num11, out num12);
						}
						SGGlyphString.l_hSpaceIndices.Add(this.m_hGlyphMeshes.Count - 1);
						num4 = num10 + num11;
						num10 += num12;
						this.m_nNumCharacters++;
						break;
					case SGGlyph.SpecialGlyphType.StartCensor:
						this.m_hCensorRanges.Begin(this.m_hGlyphMeshes.Count);
						flag5 = true;
						break;
					case SGGlyph.SpecialGlyphType.EndCensor:
						this.m_hCensorRanges.End(this.m_hGlyphMeshes.Count);
						flag5 = false;
						break;
					case SGGlyph.SpecialGlyphType.LineUp:
						if (this.m_nNumLines > 0)
						{
							this.m_nNumLines--;
							this.m_hLineHeightsDynamic.RemoveAt(this.m_hLineHeightsDynamic.Count - 1);
							this.m_hLineWidths.RemoveAt(this.m_hLineWidths.Count - 1);
						}
						break;
					case SGGlyph.SpecialGlyphType.LineDown:
						this.m_nNumLines++;
						this.m_hLineHeightsDynamic.Add(num8);
						this.m_hLineWidths.Add(num10);
						break;
					case SGGlyph.SpecialGlyphType.StartUnderline:
						this.m_hUnderlineRanges.Begin(this.m_hGlyphMeshes.Count);
						break;
					case SGGlyph.SpecialGlyphType.EndUnderline:
						this.m_hUnderlineRanges.End(this.m_hGlyphMeshes.Count);
						break;
					case SGGlyph.SpecialGlyphType.StartStrike:
						this.m_hStrikeRanges.Begin(this.m_hGlyphMeshes.Count);
						break;
					case SGGlyph.SpecialGlyphType.EndStrike:
						this.m_hStrikeRanges.End(this.m_hGlyphMeshes.Count);
						break;
					case SGGlyph.SpecialGlyphType.ZeroWidthSpace:
						SGGlyphString.l_hSpaceIndices.Add(this.m_hGlyphMeshes.Count - 1);
						break;
					case SGGlyph.SpecialGlyphType.StartUnselectedColor:
						if (this.m_hUnselectedOverride == null)
						{
							this.m_hUnselectedOverride = this.m_hGlyphCaching.GetMaterialPropertyBlock();
							this.m_hUnselectedOverride.SetFloat(SGShaderParam.AlphaScaler, this.m_hTextPreset.unselectedAlphaMultiplier * this.m_fAlphaScaler);
							this.m_hUnselectedOverride.SetColor(SGShaderParam.EmissiveColor, this.m_hTextPreset.unselectedColorEmissive);
							this.m_hUnselectedOverride.SetColor(SGShaderParam.EmissiveColor2, this.m_hTextPreset.unselectedColorEmissive2);
						}
						materialPropertyBlock = this.m_hUnselectedOverride;
						list2 = this.m_hNonBatchedGlyphs;
						flag4 = false;
						break;
					case SGGlyph.SpecialGlyphType.EndUnselectedColor:
						materialPropertyBlock = this.m_hPropertyBlock;
						list2 = this.m_hBatchedGlyphs;
						flag4 = true;
						break;
					case SGGlyph.SpecialGlyphType.StartSelectedColor:
						if (this.m_hSelectedOverride == null)
						{
							this.m_hSelectedOverride = this.m_hGlyphCaching.GetMaterialPropertyBlock();
							this.m_hSelectedOverride.SetFloat(SGShaderParam.AlphaScaler, this.m_hTextPreset.selectedAlphaMultiplier * this.m_fAlphaScaler);
							this.m_hSelectedOverride.SetColor(SGShaderParam.EmissiveColor, this.m_hTextPreset.selectedColorEmissive);
							this.m_hSelectedOverride.SetColor(SGShaderParam.EmissiveColor2, this.m_hTextPreset.selectedColorEmissive2);
						}
						materialPropertyBlock = this.m_hSelectedOverride;
						list2 = this.m_hNonBatchedGlyphs;
						flag4 = false;
						break;
					case SGGlyph.SpecialGlyphType.EndSelectedColor:
						materialPropertyBlock = this.m_hPropertyBlock;
						list2 = this.m_hBatchedGlyphs;
						flag4 = true;
						break;
					case SGGlyph.SpecialGlyphType.Pause:
						this.m_hPauseIndices.Add(this.m_nNumCharacters - 1);
						break;
					case SGGlyph.SpecialGlyphType.StartBackground:
						this.m_hBackgroundRanges.Begin(this.m_hGlyphMeshes.Count);
						break;
					case SGGlyph.SpecialGlyphType.EndBackgound:
						this.m_hBackgroundRanges.End(this.m_hGlyphMeshes.Count);
						break;
					case SGGlyph.SpecialGlyphType.Cursor:
						flag6 = true;
						break;
					case SGGlyph.SpecialGlyphType.NonBreakableZeroWidthSpace:
						SGGlyphString.l_hSpaceIndices.Add(this.m_hGlyphMeshes.Count - 1);
						break;
					case SGGlyph.SpecialGlyphType.LineScalingModifier:
						num8 = this.m_fLineHeightDynamic * this.m_hTextPreset.GetLineHeightScaling(SGSpecialGlyph.GetModifierIndex(sgglyph2));
						break;
					}
				}
				else
				{
					float num17;
					float num18;
					if (sgglyph2.m_character == ' ')
					{
						sgglyph = sgglyph2;
						this.GetGlyphMaxXAndAdvance(sgglyph, out num11, out num12);
						num17 = num11;
						num18 = num12;
						SGGlyphString.l_hSpaceIndices.Add(this.m_hGlyphMeshes.Count - 1);
					}
					else
					{
						Vector2 vector2;
						vector2.x = (vector2.y = 0f);
						bool flag7 = flag4;
						if (nSpecialGlyphType == SGGlyph.SpecialGlyphType.Image || flag6)
						{
							flag7 = false;
						}
						SGGlyphMesh sgglyphMesh;
						if (this.m_bUseDynamicScaling)
						{
							num17 = sgglyph2.m_fMaxXDynamic;
							num18 = sgglyph2.m_fAdvanceDynamic;
							if (flag2)
							{
								sgglyph2.GetPivotAdjustDynamic(pivotAlignment, out vector2);
							}
							if (flag7)
							{
								sgglyphMesh = this.m_hGlyphCache.GetGlyphMesh_NoMesh(sgglyph2);
							}
							else
							{
								sgglyphMesh = this.m_hGlyphCache.GetGlyphMesh_DynamicMesh(sgglyph2);
							}
						}
						else
						{
							num17 = sgglyph2.m_fMaxXDynamic;
							num18 = sgglyph2.m_fAdvanceDynamic;
							if (flag2)
							{
								sgglyph2.GetPivotAdjust(pivotAlignment, out vector2);
							}
							if (flag7)
							{
								sgglyphMesh = this.m_hGlyphCache.GetGlyphMesh_NoMesh(sgglyph2);
							}
							else
							{
								sgglyphMesh = this.m_hGlyphCache.GetGlyphMesh_Mesh(sgglyph2);
							}
						}
						sgglyphMesh.m_hPropertyBlock = materialPropertyBlock;
						sgglyphMesh.m_nLineIndex = this.m_nNumLines;
						sgglyphMesh.m_nCharacterInString = this.m_nNumCharacters;
						sgglyphMesh.m_bUseDynamicScaling = this.m_bUseDynamicScaling;
						sgglyphMesh.InitTransform(num10 + num6, vector2);
						this.m_hGlyphMeshes.Add(sgglyphMesh);
						if (flag6)
						{
							flag6 = false;
							this.m_hCursorMesh = sgglyphMesh;
						}
						else if (!flag5)
						{
							if (nSpecialGlyphType == SGGlyph.SpecialGlyphType.Image)
							{
								this.m_hImageGlyphs.Add(sgglyphMesh);
							}
							else
							{
								list2.Add(sgglyphMesh);
							}
						}
					}
					num4 = num10 + num17;
					num10 += num18;
					this.m_nNumCharacters++;
				}
			}
			i = num9 + 1;
		}
		this.BreakLine(this.m_hGlyphMeshes, num4, num8, sgalignment, ref num, null);
		SGGlyphString.l_hSpaceIndices.Clear();
		sgalignment = textAlignment;
		this.m_nNumLines++;
		SGGlyphString.l_fLineOffsets.Clear();
		float num19 = 0f;
		int m = 0;
		int count4 = this.m_hLineHeightsDynamic.Count;
		while (m < count4)
		{
			SGGlyphString.l_fLineOffsets.Add(num19);
			num19 += this.m_hLineHeightsDynamic[m];
			m++;
		}
		float num20 = -num3 * 0.75f;
		float num21 = num20;
		if ((sgalignment & SGAlignment.VBottom) != SGAlignment.Invalid)
		{
			num21 = num19 + num21;
		}
		else if ((sgalignment & SGAlignment.VCenter) != SGAlignment.Invalid)
		{
			num21 = num19 * 0.5f + num21;
		}
		int n = 0;
		int count5 = this.m_hGlyphMeshes.Count;
		while (n < count5)
		{
			SGGlyphMesh sgglyphMesh2 = this.m_hGlyphMeshes[n];
			sgglyphMesh2.m_vInitialPos.y = num21 - SGGlyphString.l_fLineOffsets[sgglyphMesh2.m_nLineIndex];
			n++;
		}
		this.m_fTextHeightDynamic = Mathf.Floor(num19);
		if ((sgalignment & SGAlignment.VBottom) != SGAlignment.Invalid)
		{
			this.m_vMaxDynamic.y = this.m_fTextHeightDynamic;
		}
		else if ((sgalignment & SGAlignment.VCenter) != SGAlignment.Invalid)
		{
			this.m_vMaxDynamic.y = this.m_fTextHeightDynamic * 0.5f;
		}
		else
		{
			this.m_vMaxDynamic.y = 0f;
		}
		this.m_vMinDynamic.y = this.m_vMaxDynamic.y - this.m_fTextHeightDynamic;
		this.m_vMaxDynamic.y = this.m_vMaxDynamic.y - num20;
		num2 = this.m_hTextPreset.fontSize;
		num3 = (float)num2;
		if (!this.m_bUseDynamicScaling)
		{
			num3 = (float)this.m_hGlyphCache.GetScaledFontSize(num2);
		}
		num7 = num3 / (float)font.fontSize;
		this.m_nCacheRebuildCount = -1;
		this.RefreshMetrics();
		if (bUpdateWorldTransform)
		{
			int num22 = 0;
			int count6 = this.m_hNonBatchedGlyphs.Count;
			while (num22 < count6)
			{
				this.m_hNonBatchedGlyphs[num22].UpdateWorldTransform(ref this.m_mParentWorldTransform);
				num22++;
			}
			int num23 = 0;
			int count7 = this.m_hImageGlyphs.Count;
			while (num23 < count7)
			{
				this.m_hImageGlyphs[num23].UpdateWorldTransform(ref this.m_mParentWorldTransform);
				num23++;
			}
			if (this.m_hCursorMesh != null)
			{
				this.m_hCursorMesh.UpdateWorldTransform(ref this.m_mParentWorldTransform);
			}
		}
	}

	// Token: 0x06000442 RID: 1090 RVA: 0x0001B608 File Offset: 0x00019808
	private void RefreshMetrics()
	{
		int rebuildCount = this.m_hGlyphCache.GetRebuildCount();
		if (this.m_nCacheRebuildCount == rebuildCount)
		{
			return;
		}
		this.UpdateScaling();
		this.m_nCacheRebuildCount = rebuildCount;
		this.m_bRectsDirty = true;
		this.m_bBatchedMeshIsDirty = true;
		int i = 0;
		int count = this.m_hGlyphMeshes.Count;
		while (i < count)
		{
			SGGlyphMesh sgglyphMesh = this.m_hGlyphMeshes[i];
			sgglyphMesh.m_vLocalPosition.x = Mathf.Floor(sgglyphMesh.m_vInitialPos.x * this.m_fDynamicToUiScaler);
			sgglyphMesh.m_vLocalPosition.y = Mathf.Floor(sgglyphMesh.m_vInitialPos.y * this.m_fDynamicToUiScaler);
			i++;
		}
		this.m_vMin = this.m_vMinDynamic * this.m_fDynamicToUiScaler;
		this.m_vMax = this.m_vMaxDynamic * this.m_fDynamicToUiScaler;
		if (this.m_hGlyphMeshes.Count > 0)
		{
			this.m_bounds.min = this.m_vMin;
			this.m_bounds.max = this.m_vMax;
			return;
		}
		this.m_bounds = default(Bounds);
	}

	// Token: 0x06000443 RID: 1091 RVA: 0x0001B71C File Offset: 0x0001991C
	private bool ShowCursor()
	{
		if ((this.m_nCursorFlags & SGGlyphString.CursorFlags.Show) == SGGlyphString.CursorFlags.None || this.m_hCursorMesh == null)
		{
			return false;
		}
		bool flag = true;
		float num;
		if (SGHelpers.Jitter.GetCyclicDataFromFrequency((this.m_fCursorTime >= 0f) ? this.m_fCursorTime : Time.time, this.m_hTextPreset.cursorBlinkFrequency, out num))
		{
			flag = (int)num % 2 == 0;
		}
		return flag;
	}

	// Token: 0x06000444 RID: 1092 RVA: 0x0001B778 File Offset: 0x00019978
	private void CreateRectsFromRanges(SGGlyphString.RectSizeMode nRectSizeMode, List<Vector2Int> hIndexRanges, List<Rect> hRectsOut)
	{
		hRectsOut.Clear();
		if (hIndexRanges.Count > 0)
		{
			Rect rect = default(Rect);
			float num = 0f;
			float num2 = 0f;
			if (nRectSizeMode == SGGlyphString.RectSizeMode.MinMaxGlyph)
			{
				bool flag = true;
				int i = 0;
				int count = hIndexRanges.Count;
				while (i < count)
				{
					Vector2Int vector2Int = hIndexRanges[i];
					int j = vector2Int.x;
					int y = vector2Int.y;
					while (j < y)
					{
						SGGlyphMesh sgglyphMesh = this.m_hGlyphMeshes[j];
						Rect rect2 = (this.m_bUseDynamicScaling ? sgglyphMesh.m_hGlyph.m_characterRectDynamic : sgglyphMesh.m_hGlyph.m_characterRect);
						if (flag)
						{
							flag = false;
							num2 = rect2.yMin;
							num = rect2.yMax;
						}
						else
						{
							num2 = Mathf.Min(rect2.yMin, num2);
							num = Mathf.Max(rect2.yMax, num);
						}
						j++;
					}
					i++;
				}
			}
			int k = 0;
			int count2 = hIndexRanges.Count;
			while (k < count2)
			{
				Vector2Int vector2Int2 = hIndexRanges[k];
				SGGlyphMesh sgglyphMesh2 = this.m_hGlyphMeshes[vector2Int2.x];
				float num3 = 0f;
				float num4 = 0f;
				bool flag2 = false;
				float num5 = 0f;
				int l = vector2Int2.x;
				int y2 = vector2Int2.y;
				while (l < y2)
				{
					sgglyphMesh2 = this.m_hGlyphMeshes[l];
					if (this.m_nRectsRangeStartIndex < 0 || this.m_nRectsRangeEndIndex < 0)
					{
						goto IL_017F;
					}
					if (sgglyphMesh2.m_nCharacterInString > this.m_nRectsRangeEndIndex)
					{
						break;
					}
					if (sgglyphMesh2.m_nCharacterInString >= this.m_nRectsRangeStartIndex)
					{
						goto IL_017F;
					}
					IL_0216:
					l++;
					continue;
					IL_017F:
					Rect rect3 = (this.m_bUseDynamicScaling ? sgglyphMesh2.m_hGlyph.m_characterRectDynamic : sgglyphMesh2.m_hGlyph.m_characterRect);
					if (!flag2)
					{
						num3 = sgglyphMesh2.m_vLocalPosition.x + rect3.xMin;
						num4 = num3 + rect3.width;
						num5 = sgglyphMesh2.m_vLocalPosition.y;
					}
					else
					{
						num3 = Mathf.Min(num3, sgglyphMesh2.m_vLocalPosition.x + rect3.xMin);
						num4 = Mathf.Max(num4, sgglyphMesh2.m_vLocalPosition.x + rect3.xMax);
					}
					flag2 = true;
					goto IL_0216;
				}
				if (flag2)
				{
					rect.xMin = num3;
					rect.xMax = num4;
					switch (nRectSizeMode)
					{
					case SGGlyphString.RectSizeMode.MinMaxGlyph:
						rect.yMin = num5 + num2;
						rect.yMax = num5 + num;
						break;
					case SGGlyphString.RectSizeMode.Underline:
					{
						float num6 = Mathf.Max((float)this.m_hTextPreset.fontSize / 30f, 1f);
						float num7 = this.m_hTextPreset.underlineHeight * num6 * this.m_fDynamicToUiScaler;
						float num8 = this.m_hTextPreset.GetUnderlineOffset() * num6 * this.m_fDynamicToUiScaler;
						float num9 = sgglyphMesh2.m_vLocalPosition.y - (num8 + num7 * 0.5f);
						rect.yMin = num9 - num7 * 0.5f;
						rect.yMax = num9 + num7 * 0.5f;
						break;
					}
					case SGGlyphString.RectSizeMode.Strike:
					{
						float num10 = Mathf.Max((float)this.m_hTextPreset.fontSize / 30f, 1f);
						float num11 = this.m_hTextPreset.strikeHeight * num10 * this.m_fDynamicToUiScaler;
						float num12 = this.m_hTextPreset.strikeOffset * num10 * this.m_fDynamicToUiScaler;
						float num13 = sgglyphMesh2.m_vLocalPosition.y - num12;
						rect.yMin = num13 - num11 * 0.5f;
						rect.yMax = num13 + num11 * 0.5f;
						break;
					}
					}
					hRectsOut.Add(rect);
				}
				k++;
			}
		}
	}

	// Token: 0x06000445 RID: 1093 RVA: 0x0001BB1B File Offset: 0x00019D1B
	private void GetGlyphMaxXAndAdvance(SGGlyph hGlyph, out float fMaxX, out float fAdvance)
	{
		fMaxX = hGlyph.m_fMaxXDynamic;
		fAdvance = hGlyph.m_fAdvanceDynamic;
	}

	// Token: 0x06000446 RID: 1094 RVA: 0x0001BB30 File Offset: 0x00019D30
	private void BreakLine(List<SGGlyphMesh> hGlyphMeshes, float fLineWidth, float fLineHeight, SGAlignment nStringAlignment, ref int nLastLineGlyphStart, List<float> hCharacterOffset = null)
	{
		this.m_hLineWidths.Add(fLineWidth);
		this.m_hLineHeightsDynamic.Add(fLineHeight);
		int count = hGlyphMeshes.Count;
		if (nLastLineGlyphStart >= count)
		{
			return;
		}
		this.m_fTextWidthDynamic = Mathf.Max(this.m_fTextWidthDynamic, fLineWidth);
		float alignmentOffsetHorizontal = SGAlignmentHelper.GetAlignmentOffsetHorizontal(fLineWidth, this.GetTextRectWidth(), nStringAlignment);
		if (hCharacterOffset == null)
		{
			for (int i = nLastLineGlyphStart; i < count; i++)
			{
				SGGlyphMesh sgglyphMesh = hGlyphMeshes[i];
				sgglyphMesh.m_vInitialPos.x = sgglyphMesh.m_vInitialPos.x + alignmentOffsetHorizontal;
			}
		}
		else
		{
			int num = 0;
			for (int j = nLastLineGlyphStart; j < count; j++)
			{
				SGGlyphMesh sgglyphMesh2 = hGlyphMeshes[j];
				sgglyphMesh2.m_vInitialPos.x = sgglyphMesh2.m_vInitialPos.x + alignmentOffsetHorizontal;
				sgglyphMesh2.m_vInitialPos.x = sgglyphMesh2.m_vInitialPos.x + hCharacterOffset[num++];
			}
		}
		float x = hGlyphMeshes[nLastLineGlyphStart].m_vInitialPos.x;
		this.m_vMinDynamic.x = Mathf.Min(this.m_vMinDynamic.x, x);
		this.m_vMaxDynamic.x = Mathf.Max(this.m_vMaxDynamic.x, x + fLineWidth);
		nLastLineGlyphStart = count;
		this.m_hCensorRanges.OnBreakLine(nLastLineGlyphStart);
		this.m_hStrikeRanges.OnBreakLine(nLastLineGlyphStart);
		this.m_hUnderlineRanges.OnBreakLine(nLastLineGlyphStart);
		this.m_hBackgroundRanges.OnBreakLine(nLastLineGlyphStart);
	}

	// Token: 0x06000447 RID: 1095 RVA: 0x0001BC81 File Offset: 0x00019E81
	public void SetRenderLayer(int nLayer)
	{
		this.m_nRenderLayer = nLayer;
	}

	// Token: 0x06000448 RID: 1096 RVA: 0x0001BC8C File Offset: 0x00019E8C
	private void ApplyFadeParams(MaterialPropertyBlock hPropertyBlock)
	{
		if (this.m_bHasFadeParams)
		{
			hPropertyBlock.SetVector(SGGlyphString.ShaderParams.FadePlane0, this.m_vFadePlane0);
			hPropertyBlock.SetVector(SGGlyphString.ShaderParams.FadePlane1, this.m_vFadePlane1);
			hPropertyBlock.SetFloat(SGGlyphString.ShaderParams.FadePlaneDistance0, this.m_fFadeDistance0);
			hPropertyBlock.SetFloat(SGGlyphString.ShaderParams.FadePlaneDistance1, this.m_fFadeDistance1);
			hPropertyBlock.SetFloat(SGGlyphString.ShaderParams.FadePlane1Additive, this.m_bAdditivePlane1 ? 1f : 0f);
		}
	}

	// Token: 0x06000449 RID: 1097 RVA: 0x0001BD04 File Offset: 0x00019F04
	public void SetFadeParams(Vector4 vFadePlane0, Vector4 vFadePlane1, float fFadeDistance)
	{
		this.SetFadeParams(vFadePlane0, fFadeDistance, vFadePlane1, fFadeDistance, false);
	}

	// Token: 0x0600044A RID: 1098 RVA: 0x0001BD14 File Offset: 0x00019F14
	public void SetFadeParams(Vector4 vFadePlane0, float fFadeDistance0, Vector4 vFadePlane1, float fFadeDistance1, bool bPlane1Additive = false)
	{
		this.m_bHasFadeParams = true;
		this.m_bAdditivePlane1 = bPlane1Additive;
		this.m_vFadePlane0 = vFadePlane0;
		this.m_vFadePlane1 = vFadePlane1;
		this.m_fFadeDistance0 = fFadeDistance0;
		this.m_fFadeDistance1 = fFadeDistance1;
		if (this.m_hPropertyBlock != null)
		{
			this.ApplyFadeParams(this.m_hPropertyBlock);
		}
		int i = 0;
		int count = this.m_hPropertyOverrides.Count;
		while (i < count)
		{
			this.ApplyFadeParams(this.m_hPropertyOverrides[i]);
			i++;
		}
		if (this.m_hUnselectedOverride != null)
		{
			this.ApplyFadeParams(this.m_hUnselectedOverride);
		}
		if (this.m_hSelectedOverride != null)
		{
			this.ApplyFadeParams(this.m_hSelectedOverride);
		}
	}

	// Token: 0x0600044B RID: 1099 RVA: 0x0001BDB3 File Offset: 0x00019FB3
	public bool GetFadeParams(out Vector4 vFadePlane0, out float fFadeDistance0, out Vector4 vFadePlane1, out float fFadeDistance1, out bool bPlane1Additive)
	{
		bPlane1Additive = this.m_bAdditivePlane1;
		vFadePlane0 = this.m_vFadePlane0;
		vFadePlane1 = this.m_vFadePlane1;
		fFadeDistance0 = this.m_fFadeDistance0;
		fFadeDistance1 = this.m_fFadeDistance1;
		return this.m_bHasFadeParams;
	}

	// Token: 0x0600044C RID: 1100 RVA: 0x0001BDF0 File Offset: 0x00019FF0
	public bool SetString(List<string> hStrings)
	{
		if (hStrings.Count == this.m_hStrings.Count)
		{
			bool flag = true;
			int i = 0;
			int count = this.m_hStrings.Count;
			while (i < count)
			{
				if (hStrings[i] == null)
				{
					hStrings[i] = string.Empty;
				}
				if (this.m_hStrings[i] != hStrings[i])
				{
					flag = false;
					break;
				}
				i++;
			}
			if (flag)
			{
				return false;
			}
		}
		this.m_hStrings.Clear();
		this.m_hStrings.AddRange(hStrings);
		return true;
	}

	// Token: 0x0600044D RID: 1101 RVA: 0x0001BE7A File Offset: 0x0001A07A
	public bool IsPauseCharacter(int nIndex)
	{
		return this.m_hPauseIndices.Contains(nIndex);
	}

	// Token: 0x0600044E RID: 1102 RVA: 0x0001BE88 File Offset: 0x0001A088
	public void OnGlyphsChanged(SGGlyphCache.ChangeTypeFlags nChangeFlags)
	{
		if (this.m_hStrings.Count == 0 || this.m_hGlyphCache == null)
		{
			return;
		}
		if ((nChangeFlags & SGGlyphCache.ChangeTypeFlags.GlyphsInvalidated) != SGGlyphCache.ChangeTypeFlags.None)
		{
			this.Apply(true);
			return;
		}
		if ((nChangeFlags & SGGlyphCache.ChangeTypeFlags.GlyphsUpdated) != SGGlyphCache.ChangeTypeFlags.None)
		{
			if ((nChangeFlags & SGGlyphCache.ChangeTypeFlags.ResolutionChanged) != SGGlyphCache.ChangeTypeFlags.None)
			{
				return;
			}
			if (!this.m_bBatchedMeshIsDirty)
			{
				int rebuildCount = this.m_hGlyphCache.GetRebuildCount();
				if (rebuildCount != this.m_nCacheRebuildCount)
				{
					this.m_bBatchedMeshIsDirty = true;
					this.m_nCacheRebuildCount = rebuildCount;
					this.UpdateBatchedMesh(this.m_nBatchedMeshRangeStartIndex, this.m_nBatchedMeshRangeEndIndex);
				}
			}
		}
	}

	// Token: 0x0600044F RID: 1103 RVA: 0x0001BF00 File Offset: 0x0001A100
	private void UpdateBatchedMesh(int nStartCharacterIndex, int nEndCharacterIndex)
	{
		if (this.m_hBatchedMesh == null)
		{
			this.m_hBatchedMesh = new Mesh();
			this.m_hBatchedMesh.name = "SGGlyphString Mesh";
		}
		if (this.m_bBatchedMeshIsDirty)
		{
			List<SGGlyphMesh> hBatchedGlyphs = this.m_hBatchedGlyphs;
			if (this.m_bUseDynamicScaling)
			{
				SGGlyphMesh.CreateMeshFromGlyphMeshesDynamic(this.m_hBatchedMesh, hBatchedGlyphs);
			}
			else
			{
				SGGlyphMesh.CreateMeshFromGlyphMeshes(this.m_hBatchedMesh, hBatchedGlyphs);
			}
			if (this.m_hBatchedGlyphs.Count == 0)
			{
				this.m_hBatchedMesh.bounds = default(Bounds);
			}
			else
			{
				this.m_hBatchedMesh.bounds = this.m_bounds;
			}
			this.m_bBatchedMeshIsDirty = false;
			SGGlyphString.l_hTempGlyphMeshes.Clear();
		}
		if (this.m_hBatchedGlyphs.Count == 0)
		{
			nEndCharacterIndex = (nStartCharacterIndex = -1);
		}
		if (nEndCharacterIndex >= 0)
		{
			nEndCharacterIndex = Mathf.Min(nEndCharacterIndex, this.m_hBatchedGlyphs[this.m_hBatchedGlyphs.Count - 1].m_nCharacterInString);
		}
		if (this.m_nBatchedMeshRangeStartIndex != nStartCharacterIndex || this.m_nBatchedMeshRangeEndIndex != nEndCharacterIndex)
		{
			this.m_nBatchedMeshRangeStartIndex = nStartCharacterIndex;
			this.m_nBatchedMeshRangeEndIndex = nEndCharacterIndex;
			if (this.m_nBatchedMeshRangeStartIndex >= 0 && this.m_nBatchedMeshRangeEndIndex >= 0)
			{
				int num = -1;
				int num2 = this.m_hBatchedGlyphs.Count - 1;
				int i = 0;
				int count = this.m_hBatchedGlyphs.Count;
				while (i < count)
				{
					SGGlyphMesh sgglyphMesh = this.m_hBatchedGlyphs[i];
					if (sgglyphMesh.m_nCharacterInString > this.m_nBatchedMeshRangeEndIndex)
					{
						break;
					}
					num2 = i;
					if (sgglyphMesh.m_nCharacterInString >= this.m_nBatchedMeshRangeStartIndex && num == -1)
					{
						num = i;
					}
					i++;
				}
				int num3 = num2 - num + 1;
				if (num >= 0 && num3 > 0)
				{
					SGGlyphString.l_hReusedDescriptor.indexStart = num;
					SGGlyphString.l_hReusedDescriptor.indexCount = num3 * 6;
				}
				else
				{
					SGGlyphString.l_hReusedDescriptor.indexStart = 0;
					SGGlyphString.l_hReusedDescriptor.indexCount = 0;
				}
				this.m_hBatchedMesh.SetSubMesh(0, SGGlyphString.l_hReusedDescriptor, SGGlyphMesh.SilentMeshUpdateFlags);
				return;
			}
			SGGlyphString.l_hReusedDescriptor.indexStart = 0;
			SGGlyphString.l_hReusedDescriptor.indexCount = this.m_hBatchedGlyphs.Count * 6;
			this.m_hBatchedMesh.SetSubMesh(0, SGGlyphString.l_hReusedDescriptor, SGGlyphMesh.SilentMeshUpdateFlags);
		}
	}

	// Token: 0x06000450 RID: 1104 RVA: 0x0001C118 File Offset: 0x0001A318
	public bool HasTextData()
	{
		return this.m_hGlyphMeshes.Count > 0;
	}

	// Token: 0x06000451 RID: 1105 RVA: 0x0001C128 File Offset: 0x0001A328
	public float GetVerticalAlignToTopOffsetDynamic()
	{
		SGAlignmentVertical textAligmentV = this.m_hTextPreset.textAligmentV;
		if (textAligmentV == SGAlignmentVertical.Center)
		{
			return -this.m_fTextHeightDynamic * 0.5f;
		}
		if (textAligmentV != SGAlignmentVertical.Bottom)
		{
			return 0f;
		}
		return -this.m_fTextHeightDynamic;
	}

	// Token: 0x06000452 RID: 1106 RVA: 0x0001C168 File Offset: 0x0001A368
	private Material GetRectMaterial()
	{
		return this.m_hTextHandler.GetRectMaterial();
	}

	// Token: 0x06000453 RID: 1107 RVA: 0x0001C178 File Offset: 0x0001A378
	private void SetupCommonRectParams(MaterialPropertyBlock hMaterialBlock)
	{
		float num = (this.m_hMaterialInstance.HasProperty(SGShaderParam.EmissiveInterpolationFrequency) ? this.m_hMaterialInstance.GetFloat(SGShaderParam.EmissiveInterpolationFrequency) : 0f);
		hMaterialBlock.SetFloat(SGShaderParam.EmissiveInterpolationFrequency, num);
		this.ApplyFadeParams(hMaterialBlock);
	}

	// Token: 0x06000454 RID: 1108 RVA: 0x0001C1C4 File Offset: 0x0001A3C4
	private void SetupBackgroundMaterialBlock(MaterialPropertyBlock hMaterialBlock)
	{
		hMaterialBlock.SetColor(SGShaderParam.EmissiveColor, this.m_hTextPreset.backgroundColorEmissive);
		hMaterialBlock.SetColor(SGShaderParam.EmissiveColor2, this.m_hTextPreset.backgroundColorEmissive2);
		hMaterialBlock.SetFloat(SGShaderParam.AlphaScaler, this.m_hTextPreset.backgroundAlphaMultiplier * this.m_fAlphaScaler);
		hMaterialBlock.SetTexture(SGShaderParam.MainTex, this.m_hTextHandler.GetBlackTextureFullAlpha());
		hMaterialBlock.SetFloat("_UvScalerU", 1f);
	}

	// Token: 0x06000455 RID: 1109 RVA: 0x0001C240 File Offset: 0x0001A440
	private void SetupCensorshipMaterialBlock(MaterialPropertyBlock hMaterialBlock)
	{
		hMaterialBlock.SetColor(SGShaderParam.EmissiveColor, this.m_hTextPreset.censoredColorEmissive);
		hMaterialBlock.SetColor(SGShaderParam.EmissiveColor2, this.m_hTextPreset.censoredColorEmissive2);
		hMaterialBlock.SetFloat(SGShaderParam.AlphaScaler, this.m_hTextPreset.censoredAlphaMultiplier * this.m_fAlphaScaler);
		hMaterialBlock.SetTexture(SGShaderParam.MainTex, this.m_hTextHandler.GetBlackTextureFullAlpha());
		hMaterialBlock.SetFloat("_UvScalerU", 1f);
	}

	// Token: 0x06000456 RID: 1110 RVA: 0x0001C2BC File Offset: 0x0001A4BC
	private void SetupUnderlineMaterialBlock(MaterialPropertyBlock hMaterialBlock)
	{
		hMaterialBlock.SetColor(SGShaderParam.EmissiveColor, this.m_hTextPreset.underlineColorEmissive);
		hMaterialBlock.SetColor(SGShaderParam.EmissiveColor2, this.m_hTextPreset.underlineColorEmissive2);
		hMaterialBlock.SetFloat(SGShaderParam.AlphaScaler, this.m_hTextPreset.underlineAlphaMultiplier * this.m_fAlphaScaler);
		if (this.m_hTextPreset.underlineTexture == null)
		{
			hMaterialBlock.SetTexture(SGShaderParam.MainTex, this.m_hTextHandler.GetBlackTextureFullAlpha());
		}
		else
		{
			hMaterialBlock.SetTexture(SGShaderParam.MainTex, this.m_hTextPreset.underlineTexture);
		}
		hMaterialBlock.SetFloat("_UvScalerU", this.m_hTextPreset.underlineScaleU);
	}

	// Token: 0x06000457 RID: 1111 RVA: 0x0001C36C File Offset: 0x0001A56C
	private void SetupStrikeMaterialBlock(MaterialPropertyBlock hMaterialBlock)
	{
		hMaterialBlock.SetColor(SGShaderParam.EmissiveColor, this.m_hTextPreset.strikeColorEmissive);
		hMaterialBlock.SetColor(SGShaderParam.EmissiveColor2, this.m_hTextPreset.strikeColorEmissive2);
		hMaterialBlock.SetFloat(SGShaderParam.AlphaScaler, this.m_hTextPreset.strikeAlphaMultiplier * this.m_fAlphaScaler);
		if (this.m_hTextPreset.strikeTexture == null)
		{
			hMaterialBlock.SetTexture(SGShaderParam.MainTex, this.m_hTextHandler.GetBlackTextureFullAlpha());
		}
		else
		{
			hMaterialBlock.SetTexture(SGShaderParam.MainTex, this.m_hTextPreset.strikeTexture);
		}
		hMaterialBlock.SetFloat("_UvScalerU", this.m_hTextPreset.strikeScaleU);
	}

	// Token: 0x06000458 RID: 1112 RVA: 0x0001C41C File Offset: 0x0001A61C
	private void DrawRange(Camera hCamera, List<SGGlyphMesh> hMeshes, int nStartCharacterIndex, int nEndCharacterIndex)
	{
		if (nStartCharacterIndex >= 0 && nEndCharacterIndex >= 0)
		{
			int i = 0;
			int count = hMeshes.Count;
			while (i < count)
			{
				SGGlyphMesh sgglyphMesh = hMeshes[i];
				if (sgglyphMesh.m_nCharacterInString > nEndCharacterIndex)
				{
					break;
				}
				if (sgglyphMesh.m_nCharacterInString >= nStartCharacterIndex)
				{
					sgglyphMesh.DrawMesh(hCamera, this.m_hMaterialInstance, this.m_nRenderLayer);
				}
				i++;
			}
			return;
		}
	}

	// Token: 0x06000459 RID: 1113 RVA: 0x0001C474 File Offset: 0x0001A674
	private void DrawRangeImage(Camera hCamera, List<SGGlyphMesh> hMeshes, int nStartCharacterIndex, int nEndCharacterIndex)
	{
		if (nStartCharacterIndex >= 0 && nEndCharacterIndex >= 0)
		{
			int i = 0;
			int count = hMeshes.Count;
			while (i < count)
			{
				SGGlyphMesh sgglyphMesh = hMeshes[i];
				if (sgglyphMesh.m_nCharacterInString > nEndCharacterIndex)
				{
					break;
				}
				if (sgglyphMesh.m_nCharacterInString >= nStartCharacterIndex)
				{
					sgglyphMesh.DrawImageMesh(hCamera, this.m_hMaterialInstance, this.m_nRenderLayer, this.m_hTextHandler);
				}
				i++;
			}
			return;
		}
	}

	// Token: 0x0600045A RID: 1114 RVA: 0x0001C4D4 File Offset: 0x0001A6D4
	private void DrawRangeInCommandBuffer(CommandBuffer hCommandBuffer, List<SGGlyphMesh> hMeshes, int nStartCharacterIndex, int nEndCharacterIndex)
	{
		if (nStartCharacterIndex >= 0 && nEndCharacterIndex >= 0)
		{
			int i = 0;
			int count = hMeshes.Count;
			while (i < count)
			{
				SGGlyphMesh sgglyphMesh = hMeshes[i];
				if (sgglyphMesh.m_nCharacterInString > nEndCharacterIndex)
				{
					break;
				}
				if (sgglyphMesh.m_nCharacterInString >= nStartCharacterIndex)
				{
					sgglyphMesh.DrawInCommandBuffer(hCommandBuffer, this.m_hMaterialInstance);
				}
				i++;
			}
		}
	}

	// Token: 0x0600045B RID: 1115 RVA: 0x0001C525 File Offset: 0x0001A725
	public void SetRenderMode(SGGlyphString.RenderModeFlags nFlags)
	{
		this.m_nRenderModeFlags = nFlags;
	}

	// Token: 0x0600045C RID: 1116 RVA: 0x0001C530 File Offset: 0x0001A730
	private void UpdateRects(int nStartCharacterIndex, int nEndCharacterIndex)
	{
		if (this.m_nRectsRangeStartIndex != nStartCharacterIndex || this.m_nRectsRangeEndIndex != nEndCharacterIndex)
		{
			this.m_bRectsDirty = true;
		}
		if (this.m_bRectsDirty)
		{
			this.m_nRectsRangeStartIndex = nStartCharacterIndex;
			this.m_nRectsRangeEndIndex = nEndCharacterIndex;
			this.m_bRectsDirty = false;
			this.CreateRectsFromRanges(SGGlyphString.RectSizeMode.MinMaxGlyph, this.m_hCensorRanges.GetIndices(), this.m_hCensorAreas);
			this.CreateRectsFromRanges(SGGlyphString.RectSizeMode.Strike, this.m_hStrikeRanges.GetIndices(), this.m_hStrikeAreas);
			this.CreateRectsFromRanges(SGGlyphString.RectSizeMode.Underline, this.m_hUnderlineRanges.GetIndices(), this.m_hUnderlineAreas);
			this.CreateRectsFromRanges(SGGlyphString.RectSizeMode.MinMaxGlyph, this.m_hBackgroundRanges.GetIndices(), this.m_hBackgroundAreas);
		}
	}

	// Token: 0x0600045D RID: 1117 RVA: 0x0001C5D4 File Offset: 0x0001A7D4
	public void Draw(Camera hCamera, int nStartCharacterIndex = -1, int nEndCharacterIndex = -1)
	{
		if (this.m_fAlphaScaler <= 0f)
		{
			return;
		}
		if ((hCamera.cullingMask & (1 << this.m_nRenderLayer)) == 0)
		{
			return;
		}
		if (this.m_hMaterialInstance == null)
		{
			this.m_hMaterialInstance = this.m_hGlyphCache.GetMaterialInstance(this.m_hMaterial);
		}
		this.UpdateRects(nStartCharacterIndex, nEndCharacterIndex);
		this.UpdateBatchedMesh(nStartCharacterIndex, nEndCharacterIndex);
		if ((this.m_nRenderModeFlags & SGGlyphString.RenderModeFlags.Background) != SGGlyphString.RenderModeFlags.None && this.m_hBackgroundAreas.Count > 0)
		{
			Material rectMaterial = this.GetRectMaterial();
			MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			this.SetupCommonRectParams(shared);
			this.SetupBackgroundMaterialBlock(shared);
			this.DrawRectsWithMaterial(this.m_hBackgroundAreas, rectMaterial, shared, this.GetBackgroundStep());
		}
		if (nStartCharacterIndex >= 0 && nEndCharacterIndex >= 0)
		{
			if (this.m_hUnderlineAreas.Count > 0)
			{
				Material rectMaterial2 = this.GetRectMaterial();
				MaterialPropertyBlock shared2 = SGHelpers.Rendering.TempMaterialBlock.GetShared();
				this.SetupCommonRectParams(shared2);
				if ((this.m_nRenderModeFlags & SGGlyphString.RenderModeFlags.Underline) != SGGlyphString.RenderModeFlags.None)
				{
					this.SetupUnderlineMaterialBlock(shared2);
					this.DrawRectsWithMaterial(this.m_hUnderlineAreas, rectMaterial2, shared2, this.GetUnderlineStep());
				}
			}
			if ((this.m_nRenderModeFlags & SGGlyphString.RenderModeFlags.Content) != SGGlyphString.RenderModeFlags.None)
			{
				this.DrawRange(hCamera, this.m_hNonBatchedGlyphs, nStartCharacterIndex, nEndCharacterIndex);
				this.DrawRangeImage(hCamera, this.m_hImageGlyphs, nStartCharacterIndex, nEndCharacterIndex);
				if (this.ShowCursor() && this.m_hCursorMesh.m_nCharacterInString >= nStartCharacterIndex && this.m_hCursorMesh.m_nCharacterInString < nEndCharacterIndex)
				{
					this.m_hCursorMesh.DrawMesh(hCamera, this.m_hMaterialInstance, this.m_nRenderLayer);
				}
				if (this.m_hBatchedGlyphs.Count > 0)
				{
					Graphics.DrawMesh(this.m_hBatchedMesh, this.m_mParentWorldTransform, this.m_hMaterialInstance, this.m_nRenderLayer, hCamera, 0, this.m_hPropertyBlock, ShadowCastingMode.Off, false, null, LightProbeUsage.Off);
				}
			}
			if (this.m_hCensorAreas.Count > 0 || this.m_hStrikeAreas.Count > 0)
			{
				Material rectMaterial3 = this.GetRectMaterial();
				MaterialPropertyBlock shared3 = SGHelpers.Rendering.TempMaterialBlock.GetShared();
				this.SetupCommonRectParams(shared3);
				if ((this.m_nRenderModeFlags & SGGlyphString.RenderModeFlags.Censor) != SGGlyphString.RenderModeFlags.None)
				{
					this.SetupCensorshipMaterialBlock(shared3);
					this.DrawRectsWithMaterial(this.m_hCensorAreas, rectMaterial3, shared3, this.GetCensorStep());
				}
				if ((this.m_nRenderModeFlags & SGGlyphString.RenderModeFlags.Strike) != SGGlyphString.RenderModeFlags.None)
				{
					this.SetupStrikeMaterialBlock(shared3);
					this.DrawRectsWithMaterial(this.m_hStrikeAreas, rectMaterial3, shared3, this.GetStrikeStep());
				}
			}
			return;
		}
		if (this.m_hUnderlineAreas.Count > 0)
		{
			Material rectMaterial4 = this.GetRectMaterial();
			MaterialPropertyBlock shared4 = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			this.SetupCommonRectParams(shared4);
			if ((this.m_nRenderModeFlags & SGGlyphString.RenderModeFlags.Underline) != SGGlyphString.RenderModeFlags.None)
			{
				this.SetupUnderlineMaterialBlock(shared4);
				this.DrawRectsWithMaterial(this.m_hUnderlineAreas, rectMaterial4, shared4, this.GetUnderlineStep());
			}
		}
		if ((this.m_nRenderModeFlags & SGGlyphString.RenderModeFlags.Content) != SGGlyphString.RenderModeFlags.None)
		{
			if (this.m_hBatchedGlyphs.Count > 0)
			{
				Graphics.DrawMesh(this.m_hBatchedMesh, this.m_mParentWorldTransform, this.m_hMaterialInstance, this.m_nRenderLayer, hCamera, 0, this.m_hPropertyBlock, ShadowCastingMode.Off, false, null, LightProbeUsage.Off);
			}
			int i = 0;
			int count = this.m_hNonBatchedGlyphs.Count;
			while (i < count)
			{
				this.m_hNonBatchedGlyphs[i].DrawMesh(hCamera, this.m_hMaterialInstance, this.m_nRenderLayer);
				i++;
			}
			int j = 0;
			int count2 = this.m_hImageGlyphs.Count;
			while (j < count2)
			{
				this.m_hImageGlyphs[j].DrawImageMesh(hCamera, this.m_hMaterialInstance, this.m_nRenderLayer, this.m_hTextHandler);
				j++;
			}
			if (this.ShowCursor())
			{
				this.m_hCursorMesh.DrawMesh(hCamera, this.m_hMaterialInstance, this.m_nRenderLayer);
			}
		}
		if (this.m_hCensorAreas.Count > 0 || this.m_hStrikeAreas.Count > 0)
		{
			Material rectMaterial5 = this.GetRectMaterial();
			MaterialPropertyBlock shared5 = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			this.SetupCommonRectParams(shared5);
			if ((this.m_nRenderModeFlags & SGGlyphString.RenderModeFlags.Censor) != SGGlyphString.RenderModeFlags.None)
			{
				this.SetupCensorshipMaterialBlock(shared5);
				this.DrawRectsWithMaterial(this.m_hCensorAreas, rectMaterial5, shared5, this.GetCensorStep());
			}
			if ((this.m_nRenderModeFlags & SGGlyphString.RenderModeFlags.Strike) != SGGlyphString.RenderModeFlags.None)
			{
				this.SetupStrikeMaterialBlock(shared5);
				this.DrawRectsWithMaterial(this.m_hStrikeAreas, rectMaterial5, shared5, this.GetStrikeStep());
			}
		}
	}

	// Token: 0x0600045E RID: 1118 RVA: 0x0001C9AC File Offset: 0x0001ABAC
	private void DrawRectsWithMaterial(List<Rect> hRects, Material hMaterial, MaterialPropertyBlock hPropertyBlock, Vector2 vStep)
	{
		float num = Mathf.Max((float)this.m_hTextPreset.fontSize / 30f, 1f);
		vStep *= num;
		int i = 0;
		int count = hRects.Count;
		while (i < count)
		{
			Rect rect = hRects[i];
			Vector3 vector = rect.size;
			vector.z = 0.01f;
			Vector3 vector2 = rect.center;
			vector2.z = -0.01f;
			hPropertyBlock.SetVector("_RectWidthHeightStep", vStep);
			hPropertyBlock.SetVector("_RectWidthHeight", vector);
			hPropertyBlock.SetFloat("_UvOffsetU", (float)i * 0.635f);
			Matrix4x4 matrix4x = this.m_mParentWorldTransform * Matrix4x4.TRS(vector2, Quaternion.identity, vector);
			Graphics.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMesh(), matrix4x, hMaterial, this.m_nRenderLayer, null, 0, hPropertyBlock, ShadowCastingMode.Off, false, null, LightProbeUsage.Off);
			i++;
		}
	}

	// Token: 0x0600045F RID: 1119 RVA: 0x0001CAA4 File Offset: 0x0001ACA4
	public void DrawInCommandBuffer(CommandBuffer hCommandBuffer, int nStartCharacterIndex = -1, int nEndCharacterIndex = -1)
	{
		if (this.m_fAlphaScaler <= 0f)
		{
			return;
		}
		if (nStartCharacterIndex >= 0 && nEndCharacterIndex < 0)
		{
			return;
		}
		if (this.m_hMaterialInstance == null)
		{
			this.m_hMaterialInstance = this.m_hGlyphCache.GetMaterialInstance(this.m_hMaterial);
		}
		this.UpdateRects(nStartCharacterIndex, nEndCharacterIndex);
		this.UpdateBatchedMesh(nStartCharacterIndex, nEndCharacterIndex);
		if ((this.m_nRenderModeFlags & SGGlyphString.RenderModeFlags.Background) != SGGlyphString.RenderModeFlags.None && this.m_hBackgroundAreas.Count > 0)
		{
			Material rectMaterial = this.GetRectMaterial();
			MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			this.SetupCommonRectParams(shared);
			this.SetupBackgroundMaterialBlock(shared);
			this.DrawRectsInCommandBufferWithMaterial(hCommandBuffer, this.m_hBackgroundAreas, rectMaterial, shared, this.GetBackgroundStep());
		}
		if (nStartCharacterIndex >= 0 && nEndCharacterIndex >= 0)
		{
			if (this.m_hUnderlineAreas.Count > 0)
			{
				Material rectMaterial2 = this.GetRectMaterial();
				MaterialPropertyBlock shared2 = SGHelpers.Rendering.TempMaterialBlock.GetShared();
				this.SetupCommonRectParams(shared2);
				if ((this.m_nRenderModeFlags & SGGlyphString.RenderModeFlags.Underline) != SGGlyphString.RenderModeFlags.None)
				{
					this.SetupUnderlineMaterialBlock(shared2);
					this.DrawRectsInCommandBufferWithMaterial(hCommandBuffer, this.m_hUnderlineAreas, rectMaterial2, shared2, this.GetUnderlineStep());
				}
			}
			if ((this.m_nRenderModeFlags & SGGlyphString.RenderModeFlags.Content) != SGGlyphString.RenderModeFlags.None)
			{
				this.DrawRangeInCommandBuffer(hCommandBuffer, this.m_hNonBatchedGlyphs, nStartCharacterIndex, nEndCharacterIndex);
				SGGlyphMesh.GlyphImageRendererHelper.DrawRangeInCommandBuffer(this.m_hImageGlyphs, this.m_bUseDynamicScaling, this.m_hMaterialInstance, this.m_hTextHandler, hCommandBuffer, nStartCharacterIndex, nEndCharacterIndex);
				if (this.ShowCursor() && this.m_hCursorMesh.m_nCharacterInString >= nStartCharacterIndex && this.m_hCursorMesh.m_nCharacterInString < nEndCharacterIndex)
				{
					this.m_hCursorMesh.DrawInCommandBuffer(hCommandBuffer, this.m_hMaterialInstance);
				}
				if (this.m_hBatchedGlyphs.Count > 0)
				{
					hCommandBuffer.DrawMesh(this.m_hBatchedMesh, this.m_mParentWorldTransform, this.m_hMaterialInstance, 0, 0, this.m_hPropertyBlock);
				}
			}
			if (this.m_hCensorAreas.Count > 0 || this.m_hStrikeAreas.Count > 0)
			{
				Material rectMaterial3 = this.GetRectMaterial();
				MaterialPropertyBlock shared3 = SGHelpers.Rendering.TempMaterialBlock.GetShared();
				this.SetupCommonRectParams(shared3);
				if ((this.m_nRenderModeFlags & SGGlyphString.RenderModeFlags.Censor) != SGGlyphString.RenderModeFlags.None)
				{
					this.SetupCensorshipMaterialBlock(shared3);
					this.DrawRectsInCommandBufferWithMaterial(hCommandBuffer, this.m_hCensorAreas, rectMaterial3, shared3, this.GetCensorStep());
				}
				if ((this.m_nRenderModeFlags & SGGlyphString.RenderModeFlags.Strike) != SGGlyphString.RenderModeFlags.None)
				{
					this.SetupStrikeMaterialBlock(shared3);
					this.DrawRectsInCommandBufferWithMaterial(hCommandBuffer, this.m_hStrikeAreas, rectMaterial3, shared3, this.GetStrikeStep());
				}
			}
			return;
		}
		if (this.m_hUnderlineAreas.Count > 0)
		{
			Material rectMaterial4 = this.GetRectMaterial();
			MaterialPropertyBlock shared4 = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			this.SetupCommonRectParams(shared4);
			if ((this.m_nRenderModeFlags & SGGlyphString.RenderModeFlags.Underline) != SGGlyphString.RenderModeFlags.None)
			{
				this.SetupUnderlineMaterialBlock(shared4);
				this.DrawRectsInCommandBufferWithMaterial(hCommandBuffer, this.m_hUnderlineAreas, rectMaterial4, shared4, this.GetUnderlineStep());
			}
		}
		if ((this.m_nRenderModeFlags & SGGlyphString.RenderModeFlags.Content) != SGGlyphString.RenderModeFlags.None)
		{
			if (this.m_hBatchedGlyphs.Count > 0)
			{
				hCommandBuffer.DrawMesh(this.m_hBatchedMesh, this.m_mParentWorldTransform, this.m_hMaterialInstance, 0, 0, this.m_hPropertyBlock);
			}
			int i = 0;
			int count = this.m_hNonBatchedGlyphs.Count;
			while (i < count)
			{
				this.m_hNonBatchedGlyphs[i].DrawInCommandBuffer(hCommandBuffer, this.m_hMaterialInstance);
				i++;
			}
			if (this.ShowCursor())
			{
				this.m_hCursorMesh.DrawInCommandBuffer(hCommandBuffer, this.m_hMaterialInstance);
			}
			SGGlyphMesh.GlyphImageRendererHelper.DrawInCommandBuffer(this.m_hImageGlyphs, this.m_bUseDynamicScaling, this.m_hMaterial, this.m_hTextHandler, hCommandBuffer);
		}
		if (this.m_hCensorAreas.Count > 0 || this.m_hStrikeAreas.Count > 0)
		{
			Material rectMaterial5 = this.GetRectMaterial();
			MaterialPropertyBlock shared5 = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			this.SetupCommonRectParams(shared5);
			if ((this.m_nRenderModeFlags & SGGlyphString.RenderModeFlags.Censor) != SGGlyphString.RenderModeFlags.None)
			{
				this.SetupCensorshipMaterialBlock(shared5);
				this.DrawRectsInCommandBufferWithMaterial(hCommandBuffer, this.m_hCensorAreas, rectMaterial5, shared5, this.GetCensorStep());
			}
			if ((this.m_nRenderModeFlags & SGGlyphString.RenderModeFlags.Strike) != SGGlyphString.RenderModeFlags.None)
			{
				this.SetupStrikeMaterialBlock(shared5);
				this.DrawRectsInCommandBufferWithMaterial(hCommandBuffer, this.m_hStrikeAreas, rectMaterial5, shared5, this.GetStrikeStep());
			}
		}
	}

	// Token: 0x06000460 RID: 1120 RVA: 0x0001CE3F File Offset: 0x0001B03F
	private Vector2 GetCensorStep()
	{
		return new Vector2(2f, 2f);
	}

	// Token: 0x06000461 RID: 1121 RVA: 0x0001CE50 File Offset: 0x0001B050
	private Vector2 GetBackgroundStep()
	{
		return new Vector2(2f, 2f);
	}

	// Token: 0x06000462 RID: 1122 RVA: 0x0001CE61 File Offset: 0x0001B061
	private Vector2 GetStrikeStep()
	{
		return new Vector2(Mathf.Max(2f, this.m_hTextPreset.strikeFade), 2f);
	}

	// Token: 0x06000463 RID: 1123 RVA: 0x0001CE82 File Offset: 0x0001B082
	private Vector2 GetUnderlineStep()
	{
		return new Vector2(Mathf.Max(2f, this.m_hTextPreset.underlineFade), 2f);
	}

	// Token: 0x06000464 RID: 1124 RVA: 0x0001CEA4 File Offset: 0x0001B0A4
	private void DrawRectsInCommandBufferWithMaterial(CommandBuffer hCommandBuffer, List<Rect> hRects, Material hMaterial, MaterialPropertyBlock hPropertyBlock, Vector2 vStep)
	{
		int i = 0;
		int count = hRects.Count;
		while (i < count)
		{
			Rect rect = hRects[i];
			Vector3 vector = rect.size;
			vector.z = 0.01f;
			Vector3 vector2 = rect.center;
			vector2.z = -0.01f;
			hPropertyBlock.SetVector("_RectWidthHeightStep", vStep);
			hPropertyBlock.SetVector("_RectWidthHeight", vector);
			hPropertyBlock.SetFloat("_UvOffsetU", (float)i * 0.635f);
			Matrix4x4 matrix4x = this.m_mParentWorldTransform * Matrix4x4.TRS(vector2, Quaternion.identity, vector);
			hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMesh(), matrix4x, hMaterial, 0, 0, hPropertyBlock);
			i++;
		}
	}

	// Token: 0x06000465 RID: 1125 RVA: 0x0001CF6C File Offset: 0x0001B16C
	public static bool RefreshGlyphStringNoApply(ref SGGlyphString hGlyphString, List<string> hStrings, TextPreset hTextPreset, float fTextRectWidth, SGGlyphCache.FontScaling nFontScaling)
	{
		bool flag = false;
		if (hGlyphString != null && hGlyphString.NeedsRefresh(hStrings, hTextPreset, fTextRectWidth, nFontScaling))
		{
			hGlyphString.Release();
			hGlyphString = null;
		}
		if (hStrings.Count > 0 && hGlyphString == null)
		{
			hGlyphString = SGGlyphString.CreateGlyphString(hStrings, hTextPreset, nFontScaling);
			if (hGlyphString != null)
			{
				hGlyphString.SetTextRectWidth(fTextRectWidth);
				flag = true;
			}
		}
		return flag;
	}

	// Token: 0x06000466 RID: 1126 RVA: 0x0001CFBE File Offset: 0x0001B1BE
	public static bool RefreshGlyphStringNoApply(ref SGGlyphString hGlyphString, string sString, TextPreset hTextPreset, float fTextRectWidth, SGGlyphCache.FontScaling nFontScaling)
	{
		SGGlyphString.l_hRefreshGlyphStringNoApplyTempList.Clear();
		SGGlyphString.l_hRefreshGlyphStringNoApplyTempList.Add(sString);
		bool flag = SGGlyphString.RefreshGlyphStringNoApply(ref hGlyphString, SGGlyphString.l_hRefreshGlyphStringNoApplyTempList, hTextPreset, fTextRectWidth, nFontScaling);
		SGGlyphString.l_hRefreshGlyphStringNoApplyTempList.Clear();
		return flag;
	}

	// Token: 0x06000467 RID: 1127 RVA: 0x0001CFF0 File Offset: 0x0001B1F0
	private static SGGlyphString Internal_CreateGlyphString(List<string> hStrings, Material hMaterial, TextPreset hTextPreset, SGGlyphCache.FontScaling nFontScaling)
	{
		if (hTextPreset == null)
		{
			return null;
		}
		SGGlyphCache sgglyphCache = SGGlyphCache.RegisterGlyphCache(hTextPreset.fontType, nFontScaling);
		SGTextHandler textHandler = SGFW.TextHandler;
		SGTextHandler.GlyphCaching hGlyphCaching = textHandler.m_hGlyphCaching;
		SGGlyphString glyphString = hGlyphCaching.GetGlyphString();
		glyphString.m_hTextHandler = textHandler;
		glyphString.m_hGlyphCaching = hGlyphCaching;
		glyphString.m_hTextPreset = hTextPreset;
		glyphString.m_hGlyphCache = sgglyphCache;
		glyphString.m_hMaterial = hMaterial;
		glyphString.m_hMaterialInstance = glyphString.m_hGlyphCache.GetMaterialInstance(glyphString.m_hMaterial);
		glyphString.m_cColor = glyphString.m_hTextPreset.color;
		glyphString.m_cEmissiveColor = glyphString.m_hTextPreset.colorEmissive;
		glyphString.m_cEmissiveColor2 = glyphString.m_hTextPreset.colorEmissive2;
		glyphString.m_hPropertyBlock = hGlyphCaching.GetMaterialPropertyBlock();
		glyphString.SetString(hStrings);
		return glyphString;
	}

	// Token: 0x06000468 RID: 1128 RVA: 0x0001D0AC File Offset: 0x0001B2AC
	public static SGGlyphString CreateGlyphString(List<string> hStrings, TextPreset hTextPreset, SGGlyphCache.FontScaling nFontScaling)
	{
		if (hTextPreset == null)
		{
			return null;
		}
		Material material = hTextPreset.fontMaterialOverride;
		if (material == null)
		{
			material = SGFW.TextHandler.GetFontMaterial(hTextPreset.fontType);
		}
		return SGGlyphString.Internal_CreateGlyphString(hStrings, material, hTextPreset, nFontScaling);
	}

	// Token: 0x06000469 RID: 1129 RVA: 0x0001D0EE File Offset: 0x0001B2EE
	public static SGGlyphString CreateGlyphString(string sString, TextPreset hTextPreset, SGGlyphCache.FontScaling nFontScaling)
	{
		SGGlyphString.l_hCreateGlyphStringTempList.Clear();
		SGGlyphString.l_hCreateGlyphStringTempList.Add(sString);
		SGGlyphString sgglyphString = SGGlyphString.CreateGlyphString(SGGlyphString.l_hCreateGlyphStringTempList, hTextPreset, nFontScaling);
		SGGlyphString.l_hCreateGlyphStringTempList.Clear();
		return sgglyphString;
	}

	// Token: 0x0600046A RID: 1130 RVA: 0x0001D11C File Offset: 0x0001B31C
	public static SGGlyphString CreateGlyphString(DocumentAsset hDocument, DocumentAsset.DocumentContent hContent, SGGlyphCache.FontScaling nFontScaling)
	{
		if (hContent == null || hDocument == null || hContent.textPreset == null)
		{
			return null;
		}
		Material material = hContent.textPreset.fontMaterialOverride;
		if (material == null)
		{
			material = SGFW.TextHandler.GetFontMaterial(hContent.textPreset.fontType);
		}
		SGGlyphString.l_hCreateGlyphStringTempList.Clear();
		SGGlyphString.l_hCreateGlyphStringTempList.Add(hContent.GetText());
		SGGlyphString sgglyphString = SGGlyphString.Internal_CreateGlyphString(SGGlyphString.l_hCreateGlyphStringTempList, material, hContent.textPreset, nFontScaling);
		SGGlyphString.l_hCreateGlyphStringTempList.Clear();
		sgglyphString.SetTextRectWidth(hDocument.GetDocumentWidth());
		return sgglyphString;
	}

	// Token: 0x040005CD RID: 1485
	private Matrix4x4 m_mParentWorldTransform;

	// Token: 0x040005CE RID: 1486
	private SGTextHandler m_hTextHandler;

	// Token: 0x040005CF RID: 1487
	private SGTextHandler.GlyphCaching m_hGlyphCaching;

	// Token: 0x040005D0 RID: 1488
	private SGGlyphCache m_hGlyphCache;

	// Token: 0x040005D1 RID: 1489
	private SGGlyphString.RenderModeFlags m_nRenderModeFlags = SGGlyphString.RenderModeFlags.All;

	// Token: 0x040005D2 RID: 1490
	private List<string> m_hStrings = new List<string>(4);

	// Token: 0x040005D3 RID: 1491
	private List<int> m_hPauseIndices = new List<int>(2);

	// Token: 0x040005D4 RID: 1492
	private Material m_hMaterial;

	// Token: 0x040005D5 RID: 1493
	private Material m_hMaterialInstance;

	// Token: 0x040005D6 RID: 1494
	private TextPreset m_hTextPreset;

	// Token: 0x040005D7 RID: 1495
	private MaterialPropertyBlock m_hPropertyBlock;

	// Token: 0x040005D8 RID: 1496
	public List<SGGlyphMesh> m_hGlyphMeshes = new List<SGGlyphMesh>(128);

	// Token: 0x040005D9 RID: 1497
	private List<Rect> m_hCensorAreas = new List<Rect>(16);

	// Token: 0x040005DA RID: 1498
	private List<Rect> m_hStrikeAreas = new List<Rect>(16);

	// Token: 0x040005DB RID: 1499
	private List<Rect> m_hUnderlineAreas = new List<Rect>(16);

	// Token: 0x040005DC RID: 1500
	private List<Rect> m_hBackgroundAreas = new List<Rect>(16);

	// Token: 0x040005DD RID: 1501
	private List<SGGlyphMesh> m_hBatchedGlyphs = new List<SGGlyphMesh>(128);

	// Token: 0x040005DE RID: 1502
	private List<SGGlyphMesh> m_hNonBatchedGlyphs = new List<SGGlyphMesh>(128);

	// Token: 0x040005DF RID: 1503
	private List<SGGlyphMesh> m_hImageGlyphs = new List<SGGlyphMesh>(128);

	// Token: 0x040005E0 RID: 1504
	private SGGlyphMesh m_hCursorMesh;

	// Token: 0x040005E1 RID: 1505
	private SGGlyphString.CursorFlags m_nCursorFlags = SGGlyphString.CursorFlags.Show;

	// Token: 0x040005E2 RID: 1506
	private float m_fCursorTime = -1f;

	// Token: 0x040005E3 RID: 1507
	private List<float> m_hLineWidths = new List<float>(16);

	// Token: 0x040005E4 RID: 1508
	private List<float> m_hLineHeightsDynamic = new List<float>(16);

	// Token: 0x040005E5 RID: 1509
	private Mesh m_hBatchedMesh;

	// Token: 0x040005E6 RID: 1510
	private bool m_bBatchedMeshIsDirty = true;

	// Token: 0x040005E7 RID: 1511
	private int m_nCacheRebuildCount = -1;

	// Token: 0x040005E8 RID: 1512
	private int m_nBatchedMeshRangeStartIndex = -1;

	// Token: 0x040005E9 RID: 1513
	private int m_nBatchedMeshRangeEndIndex = -1;

	// Token: 0x040005EA RID: 1514
	private bool m_bRectsDirty = true;

	// Token: 0x040005EB RID: 1515
	private int m_nRectsRangeStartIndex = -1;

	// Token: 0x040005EC RID: 1516
	private int m_nRectsRangeEndIndex = -1;

	// Token: 0x040005ED RID: 1517
	private List<MaterialPropertyBlock> m_hPropertyOverrides = new List<MaterialPropertyBlock>();

	// Token: 0x040005EE RID: 1518
	private MaterialPropertyBlock m_hUnselectedOverride;

	// Token: 0x040005EF RID: 1519
	private MaterialPropertyBlock m_hSelectedOverride;

	// Token: 0x040005F0 RID: 1520
	private Color m_cColor = Color.white;

	// Token: 0x040005F1 RID: 1521
	private Color m_cEmissiveColor = new Color(0f, 0f, 0f, 0f);

	// Token: 0x040005F2 RID: 1522
	private Color m_cEmissiveColor2 = new Color(0f, 0f, 0f, 0f);

	// Token: 0x040005F3 RID: 1523
	private Bounds m_bounds;

	// Token: 0x040005F4 RID: 1524
	private int m_nRenderLayer;

	// Token: 0x040005F5 RID: 1525
	private float m_fAlphaScaler = 1f;

	// Token: 0x040005F6 RID: 1526
	private float m_fTextRectWidth = -1f;

	// Token: 0x040005F7 RID: 1527
	private Vector4 m_vFadePlane1 = Vector4.zero;

	// Token: 0x040005F8 RID: 1528
	private Vector4 m_vFadePlane0 = Vector4.zero;

	// Token: 0x040005F9 RID: 1529
	private float m_fFadeDistance0 = -1f;

	// Token: 0x040005FA RID: 1530
	private float m_fFadeDistance1 = -1f;

	// Token: 0x040005FB RID: 1531
	private bool m_bHasFadeParams;

	// Token: 0x040005FC RID: 1532
	private bool m_bAdditivePlane1;

	// Token: 0x040005FD RID: 1533
	private float m_fDynamicToUiScaler = 1f;

	// Token: 0x040005FE RID: 1534
	private float m_fTextWidthDynamic;

	// Token: 0x040005FF RID: 1535
	private float m_fTextHeightDynamic;

	// Token: 0x04000600 RID: 1536
	private float m_fLineHeightDynamic;

	// Token: 0x04000601 RID: 1537
	private float m_fAscentDynamic;

	// Token: 0x04000602 RID: 1538
	private int m_nNumLines;

	// Token: 0x04000603 RID: 1539
	private int m_nNumCharacters;

	// Token: 0x04000604 RID: 1540
	private Vector3 m_vMinDynamic = new Vector3(float.MaxValue, float.MaxValue, 0f);

	// Token: 0x04000605 RID: 1541
	private Vector3 m_vMaxDynamic = new Vector3(float.MinValue, float.MinValue, 0f);

	// Token: 0x04000606 RID: 1542
	private Vector3 m_vMin = Vector3.zero;

	// Token: 0x04000607 RID: 1543
	private Vector3 m_vMax = Vector3.zero;

	// Token: 0x04000608 RID: 1544
	private float m_fAppliedMaxLineWidth = -1f;

	// Token: 0x04000609 RID: 1545
	private SGGlyphString.TextPresetAlphaMode m_nTextPresetAlphaMode;

	// Token: 0x0400060A RID: 1546
	private bool m_bHasCustomColor;

	// Token: 0x0400060B RID: 1547
	private bool m_bHasCustomEmissive;

	// Token: 0x0400060C RID: 1548
	private bool m_bUseDynamicScaling = true;

	// Token: 0x0400060D RID: 1549
	private bool m_bUsedDynamicScaling = true;

	// Token: 0x0400060E RID: 1550
	private Vector2 m_vCurrentMargins = Vector2.zero;

	// Token: 0x0400060F RID: 1551
	public SGGlyphString m_hNextLink;

	// Token: 0x04000610 RID: 1552
	private static List<SGGlyph> l_hTempGlyphList = new List<SGGlyph>(2048);

	// Token: 0x04000611 RID: 1553
	private static List<int> l_hSpaceIndices = new List<int>(512);

	// Token: 0x04000612 RID: 1554
	private static List<float> l_hCharacterOffset = new List<float>(512);

	// Token: 0x04000613 RID: 1555
	private static List<float> l_fLineOffsets = new List<float>(64);

	// Token: 0x04000614 RID: 1556
	private SGGlyphString.TextIndexRange m_hBackgroundRanges;

	// Token: 0x04000615 RID: 1557
	private SGGlyphString.TextIndexRange m_hCensorRanges;

	// Token: 0x04000616 RID: 1558
	private SGGlyphString.TextIndexRange m_hStrikeRanges;

	// Token: 0x04000617 RID: 1559
	private SGGlyphString.TextIndexRange m_hUnderlineRanges;

	// Token: 0x04000618 RID: 1560
	private static List<string> l_hApplyTempList = new List<string>(16);

	// Token: 0x04000619 RID: 1561
	private static List<SGGlyphMesh> l_hTempGlyphMeshes = new List<SGGlyphMesh>(32);

	// Token: 0x0400061A RID: 1562
	private static SubMeshDescriptor l_hReusedDescriptor = new SubMeshDescriptor(0, 0, MeshTopology.Triangles);

	// Token: 0x0400061B RID: 1563
	private static List<string> l_hRefreshGlyphStringNoApplyTempList = new List<string>(8);

	// Token: 0x0400061C RID: 1564
	private static List<string> l_hCreateGlyphStringTempList = new List<string>(8);

	// Token: 0x0200024B RID: 587
	public enum CursorFlags
	{
		// Token: 0x0400214C RID: 8524
		None,
		// Token: 0x0400214D RID: 8525
		Show
	}

	// Token: 0x0200024C RID: 588
	public enum RenderModeFlags
	{
		// Token: 0x0400214F RID: 8527
		None,
		// Token: 0x04002150 RID: 8528
		Content,
		// Token: 0x04002151 RID: 8529
		Strike,
		// Token: 0x04002152 RID: 8530
		Censor = 4,
		// Token: 0x04002153 RID: 8531
		Underline = 8,
		// Token: 0x04002154 RID: 8532
		Background = 16,
		// Token: 0x04002155 RID: 8533
		All = -1
	}

	// Token: 0x0200024D RID: 589
	public static class ShaderParams
	{
		// Token: 0x04002156 RID: 8534
		public static int FadePlane0 = Shader.PropertyToID("_FadePlane0");

		// Token: 0x04002157 RID: 8535
		public static int FadePlane1 = Shader.PropertyToID("_FadePlane1");

		// Token: 0x04002158 RID: 8536
		public static int FadePlaneDistance0 = Shader.PropertyToID("_FadePlane0Distance");

		// Token: 0x04002159 RID: 8537
		public static int FadePlaneDistance1 = Shader.PropertyToID("_FadePlane1Distance");

		// Token: 0x0400215A RID: 8538
		public static int FadePlane1Additive = Shader.PropertyToID("_FadePlane1Additive");
	}

	// Token: 0x0200024E RID: 590
	private struct TextIndexRange
	{
		// Token: 0x06001B8A RID: 7050 RVA: 0x000E3504 File Offset: 0x000E1704
		public void Alloc()
		{
			this.m_hIndices = new List<Vector2Int>(8);
			this.m_vProcessingIndices = new Vector2Int(-1, -1);
		}

		// Token: 0x06001B8B RID: 7051 RVA: 0x000E351F File Offset: 0x000E171F
		public List<Vector2Int> GetIndices()
		{
			return this.m_hIndices;
		}

		// Token: 0x06001B8C RID: 7052 RVA: 0x000E3527 File Offset: 0x000E1727
		public bool IsProcessingRange()
		{
			return this.m_vProcessingIndices.x >= 0;
		}

		// Token: 0x06001B8D RID: 7053 RVA: 0x000E353A File Offset: 0x000E173A
		public void Begin(int nIndex)
		{
			this.m_vProcessingIndices.x = nIndex;
		}

		// Token: 0x06001B8E RID: 7054 RVA: 0x000E3548 File Offset: 0x000E1748
		public void End(int nIndex)
		{
			if (this.m_vProcessingIndices.x >= 0)
			{
				this.m_vProcessingIndices.y = nIndex;
				this.m_hIndices.Add(this.m_vProcessingIndices);
			}
			this.m_vProcessingIndices.x = -1;
		}

		// Token: 0x06001B8F RID: 7055 RVA: 0x000E3581 File Offset: 0x000E1781
		public void OnBreakLine(int nLastLineGlyphStart)
		{
			if (this.m_vProcessingIndices.x >= 0)
			{
				this.m_vProcessingIndices.y = nLastLineGlyphStart;
				this.m_hIndices.Add(this.m_vProcessingIndices);
				this.m_vProcessingIndices.x = nLastLineGlyphStart;
			}
		}

		// Token: 0x06001B90 RID: 7056 RVA: 0x000E35BA File Offset: 0x000E17BA
		public void Clear()
		{
			this.m_hIndices.Clear();
			this.m_vProcessingIndices = new Vector2Int(-1, -1);
		}

		// Token: 0x0400215B RID: 8539
		private List<Vector2Int> m_hIndices;

		// Token: 0x0400215C RID: 8540
		private Vector2Int m_vProcessingIndices;
	}

	// Token: 0x0200024F RID: 591
	public enum TextPresetAlphaMode
	{
		// Token: 0x0400215E RID: 8542
		Ignore = -1,
		// Token: 0x0400215F RID: 8543
		UseDefault,
		// Token: 0x04002160 RID: 8544
		UseSelected,
		// Token: 0x04002161 RID: 8545
		UseUnselected
	}

	// Token: 0x02000250 RID: 592
	public struct LinkedStack
	{
		// Token: 0x06001B91 RID: 7057 RVA: 0x000E35D4 File Offset: 0x000E17D4
		public LinkedStack(int nInitialInstances)
		{
			this.m_hRoot = null;
			for (int i = 0; i < nInitialInstances; i++)
			{
				this.Push(new SGGlyphString());
			}
		}

		// Token: 0x06001B92 RID: 7058 RVA: 0x000E3600 File Offset: 0x000E1800
		public SGGlyphString Pop()
		{
			if (this.m_hRoot == null)
			{
				for (int i = 0; i < 15; i++)
				{
					this.Push(new SGGlyphString());
				}
				return new SGGlyphString();
			}
			SGGlyphString hRoot = this.m_hRoot;
			this.m_hRoot = this.m_hRoot.m_hNextLink;
			hRoot.m_hNextLink = null;
			return hRoot;
		}

		// Token: 0x06001B93 RID: 7059 RVA: 0x000E3651 File Offset: 0x000E1851
		public void Push(SGGlyphString hGlyphString)
		{
			hGlyphString.m_hNextLink = this.m_hRoot;
			this.m_hRoot = hGlyphString;
		}

		// Token: 0x06001B94 RID: 7060 RVA: 0x000E3668 File Offset: 0x000E1868
		public void Remove(SGGlyphString hGlyphString)
		{
			if (this.m_hRoot == hGlyphString)
			{
				this.m_hRoot = hGlyphString.m_hNextLink;
			}
			for (SGGlyphString sgglyphString = this.m_hRoot; sgglyphString != null; sgglyphString = sgglyphString.m_hNextLink)
			{
				if (sgglyphString.m_hNextLink == hGlyphString)
				{
					sgglyphString.m_hNextLink = hGlyphString.m_hNextLink;
					break;
				}
			}
			hGlyphString.m_hNextLink = null;
		}

		// Token: 0x04002162 RID: 8546
		public SGGlyphString m_hRoot;
	}

	// Token: 0x02000251 RID: 593
	private enum RectSizeMode
	{
		// Token: 0x04002164 RID: 8548
		MinMaxGlyph,
		// Token: 0x04002165 RID: 8549
		Underline,
		// Token: 0x04002166 RID: 8550
		Strike
	}

	// Token: 0x02000252 RID: 594
	public class DynamicDrawString
	{
		// Token: 0x06001B95 RID: 7061 RVA: 0x000E36BB File Offset: 0x000E18BB
		public bool HasStringInstance()
		{
			return this.m_hGlyphString != null;
		}

		// Token: 0x06001B96 RID: 7062 RVA: 0x000E36C6 File Offset: 0x000E18C6
		public void SetAlpha(float fAlpha)
		{
			if (this.m_hGlyphString != null)
			{
				this.m_hGlyphString.SetAlphaScaler(fAlpha);
			}
		}

		// Token: 0x06001B97 RID: 7063 RVA: 0x000E36DC File Offset: 0x000E18DC
		public void UpdateWorldTransform(ref Matrix4x4 mWorldTransform, float fScaler = 1f)
		{
			if (this.m_hGlyphString != null)
			{
				float m = mWorldTransform.m03;
				float m2 = mWorldTransform.m13;
				float m3 = mWorldTransform.m23;
				Vector3 vOffset = this.m_vOffset;
				vOffset.x = Mathf.Floor(vOffset.x * fScaler);
				vOffset.y = Mathf.Floor(vOffset.y * fScaler);
				vOffset.z = Mathf.Floor(vOffset.z * fScaler);
				SGFW.GameUtils.MatrixMultiply_TranslateInPlace(ref mWorldTransform, vOffset);
				this.m_hGlyphString.UpdateWorldTransform(ref mWorldTransform);
				mWorldTransform.m03 = m;
				mWorldTransform.m13 = m2;
				mWorldTransform.m23 = m3;
			}
		}

		// Token: 0x06001B98 RID: 7064 RVA: 0x000E3774 File Offset: 0x000E1974
		public void DrawInCommandBuffer(CommandBuffer hCommandBuffer)
		{
			if (this.m_hGlyphString != null)
			{
				this.m_hGlyphString.DrawInCommandBuffer(hCommandBuffer, -1, -1);
			}
		}

		// Token: 0x06001B99 RID: 7065 RVA: 0x000E378C File Offset: 0x000E198C
		public SGGlyphString GetGlyphStringInstance()
		{
			return this.m_hGlyphString;
		}

		// Token: 0x06001B9A RID: 7066 RVA: 0x000E3794 File Offset: 0x000E1994
		public void SetEmissiveColors(Color colorA, Color colorB)
		{
			if (this.m_hGlyphString != null)
			{
				this.m_hGlyphString.SetEmissiveColors(colorA, colorB);
			}
		}

		// Token: 0x06001B9B RID: 7067 RVA: 0x000E37AB File Offset: 0x000E19AB
		public float GetTextWidth()
		{
			if (this.m_hGlyphString == null)
			{
				return 0f;
			}
			return this.m_hGlyphString.GetTextWidthDynamic();
		}

		// Token: 0x06001B9C RID: 7068 RVA: 0x000E37C6 File Offset: 0x000E19C6
		public float GetAscentDynamic()
		{
			if (this.m_hGlyphString == null)
			{
				return 0f;
			}
			return this.m_hGlyphString.GetAscentDynamic();
		}

		// Token: 0x06001B9D RID: 7069 RVA: 0x000E37E1 File Offset: 0x000E19E1
		public float GetTextHeightDynamic()
		{
			if (this.m_hGlyphString == null)
			{
				return 0f;
			}
			return this.m_hGlyphString.GetTextHeightDynamic();
		}

		// Token: 0x06001B9E RID: 7070 RVA: 0x000E37FC File Offset: 0x000E19FC
		public void SetOffsetX(float fOffsetX)
		{
			this.m_vOffset.x = fOffsetX;
		}

		// Token: 0x06001B9F RID: 7071 RVA: 0x000E380C File Offset: 0x000E1A0C
		public void UpdateString(List<string> hText, ref float fOffset, TextPreset hTextPreset, float fTextRectWidth, SGGlyphCache.FontScaling nFontScaling, bool bUseDynamicScaling = true)
		{
			this.m_vOffset.x = 0f;
			this.m_vOffset.y = -fOffset;
			if (hTextPreset == null)
			{
				SGGlyphString.ReleaseInstance(ref this.m_hGlyphString);
				return;
			}
			if (this.m_hGlyphString != null)
			{
				if (this.m_hGlyphString.UsesDynamicScaling() == bUseDynamicScaling && !this.m_hGlyphString.NeedsRefresh(hText, hTextPreset, fTextRectWidth, nFontScaling))
				{
					float textHeightDynamic = this.m_hGlyphString.GetTextHeightDynamic();
					fOffset += textHeightDynamic;
					this.m_vOffset.y = this.m_vOffset.y + this.m_hGlyphString.GetVerticalAlignToTopOffsetDynamic();
					return;
				}
				SGGlyphString.ReleaseInstance(ref this.m_hGlyphString);
			}
			if (this.m_hGlyphString == null)
			{
				this.m_hGlyphString = SGGlyphString.CreateGlyphString(hText, hTextPreset, nFontScaling);
				this.m_hGlyphString.SetUseDynamicScaling(bUseDynamicScaling);
				this.m_hGlyphString.SetTextRectWidth(fTextRectWidth);
				this.m_hGlyphString.Apply(false);
				float textHeightDynamic2 = this.m_hGlyphString.GetTextHeightDynamic();
				fOffset += textHeightDynamic2;
				this.m_vOffset.y = this.m_vOffset.y + this.m_hGlyphString.GetVerticalAlignToTopOffsetDynamic();
			}
		}

		// Token: 0x06001BA0 RID: 7072 RVA: 0x000E3918 File Offset: 0x000E1B18
		public void UpdateString(string sText, ref float fOffset, TextPreset hTextPreset, float fTextRectWidth, SGGlyphCache.FontScaling nFontScaling, bool bUseDynamicScaling = true)
		{
			this.m_vOffset.x = 0f;
			this.m_vOffset.y = -fOffset;
			if (hTextPreset == null)
			{
				SGGlyphString.ReleaseInstance(ref this.m_hGlyphString);
				return;
			}
			if (this.m_hGlyphString != null)
			{
				if (this.m_hGlyphString.UsesDynamicScaling() == bUseDynamicScaling && !this.m_hGlyphString.NeedsRefresh(sText, hTextPreset, fTextRectWidth, nFontScaling))
				{
					float textHeightDynamic = this.m_hGlyphString.GetTextHeightDynamic();
					fOffset += textHeightDynamic;
					this.m_vOffset.y = this.m_vOffset.y + this.m_hGlyphString.GetVerticalAlignToTopOffsetDynamic();
					return;
				}
				SGGlyphString.ReleaseInstance(ref this.m_hGlyphString);
			}
			if (this.m_hGlyphString == null)
			{
				this.m_hGlyphString = SGGlyphString.CreateGlyphString(sText, hTextPreset, nFontScaling);
				this.m_hGlyphString.SetUseDynamicScaling(bUseDynamicScaling);
				this.m_hGlyphString.SetTextRectWidth(fTextRectWidth);
				this.m_hGlyphString.Apply(false);
				float textHeightDynamic2 = this.m_hGlyphString.GetTextHeightDynamic();
				fOffset += textHeightDynamic2;
				this.m_vOffset.y = this.m_vOffset.y + this.m_hGlyphString.GetVerticalAlignToTopOffsetDynamic();
			}
		}

		// Token: 0x06001BA1 RID: 7073 RVA: 0x000E3A23 File Offset: 0x000E1C23
		public void ReleaseString()
		{
			SGGlyphString.ReleaseInstance(ref this.m_hGlyphString);
		}

		// Token: 0x04002167 RID: 8551
		public Vector3 m_vOffset = Vector3.zero;

		// Token: 0x04002168 RID: 8552
		private SGGlyphString m_hGlyphString;
	}
}
