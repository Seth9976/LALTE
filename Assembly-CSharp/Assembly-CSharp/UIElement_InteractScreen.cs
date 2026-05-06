using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000191 RID: 401
public class UIElement_InteractScreen : UIElement
{
	// Token: 0x06001434 RID: 5172 RVA: 0x000AA108 File Offset: 0x000A8308
	public void Clear()
	{
		this.SetHeader(string.Empty);
		this.SetNumOptions(0);
		base.SetAnimationOffset(Vector2.zero);
	}

	// Token: 0x06001435 RID: 5173 RVA: 0x000AA127 File Offset: 0x000A8327
	public void SetScrollEnabled(bool bEnabled)
	{
		this.m_bEnableScrolling = bEnabled;
	}

	// Token: 0x06001436 RID: 5174 RVA: 0x000AA130 File Offset: 0x000A8330
	public string GetHeaderText()
	{
		return this.m_hHeader.m_sText;
	}

	// Token: 0x06001437 RID: 5175 RVA: 0x000AA13D File Offset: 0x000A833D
	public override void SetTextPresetOverride(TextPreset hTextPreset)
	{
		this.m_hTextPresetOverride = hTextPreset;
	}

	// Token: 0x06001438 RID: 5176 RVA: 0x000AA146 File Offset: 0x000A8346
	public TextPreset GetTextPreset()
	{
		if (this.m_hTextPresetOverride != null)
		{
			return this.m_hTextPresetOverride;
		}
		return this.textPreset;
	}

	// Token: 0x06001439 RID: 5177 RVA: 0x000AA163 File Offset: 0x000A8363
	public void SetSelectedOption(int nIndex)
	{
		this.m_nSelectedOptionIndex = nIndex;
	}

	// Token: 0x0600143A RID: 5178 RVA: 0x000AA16C File Offset: 0x000A836C
	public void SetTimeSinceOptionChanged(float fTime)
	{
		this.m_fTimeSinceOptionChanged = fTime;
	}

	// Token: 0x0600143B RID: 5179 RVA: 0x000AA178 File Offset: 0x000A8378
	public void SetNumOptions(int nOptions)
	{
		for (int i = Mathf.Max(nOptions - 1, 0); i < this.m_nNumOptions; i++)
		{
			this.m_hOptions[i].Release();
		}
		this.m_nNumOptions = nOptions;
		while (this.m_hOptions.Count < this.m_nNumOptions)
		{
			this.m_hOptions.Add(new UIElement_InteractScreen.InteractOption());
		}
	}

	// Token: 0x0600143C RID: 5180 RVA: 0x000AA1DB File Offset: 0x000A83DB
	public void SetOption(int nIndex, string sText)
	{
		UIElement_InteractScreen.InteractOption interactOption = this.m_hOptions[nIndex];
		interactOption.m_sText = sText;
		interactOption.m_hImage = null;
		interactOption.m_hDocumentAsset = null;
	}

	// Token: 0x0600143D RID: 5181 RVA: 0x000AA200 File Offset: 0x000A8400
	public void SetOption(int nIndex, DocumentAsset hDocumentAsset)
	{
		UIElement_InteractScreen.InteractOption interactOption = this.m_hOptions[nIndex];
		interactOption.m_sText = string.Empty;
		interactOption.m_hImage = null;
		interactOption.m_hDocumentAsset = hDocumentAsset;
		if (interactOption.m_hDocumentAsset != null)
		{
			interactOption.m_sText = interactOption.m_hDocumentAsset.GetTitle();
		}
	}

	// Token: 0x0600143E RID: 5182 RVA: 0x000AA252 File Offset: 0x000A8452
	public void SetOption(int nIndex, Texture2D hImage, Vector2 vImageSize)
	{
		UIElement_InteractScreen.InteractOption interactOption = this.m_hOptions[nIndex];
		interactOption.m_sText = string.Empty;
		interactOption.m_hDocumentAsset = null;
		interactOption.m_hImage = hImage;
		interactOption.m_vImageSize = vImageSize;
		interactOption.m_vImageUvScaleTranslate = UIElement_InteractScreen.InteractOption.l_vDefaultImageUvScaleTranslate;
	}

	// Token: 0x0600143F RID: 5183 RVA: 0x000AA28A File Offset: 0x000A848A
	public void SetOption(int nIndex, Texture2D hImage, Vector2 vSize, Vector4 vUvScaleTranslate)
	{
		UIElement_InteractScreen.InteractOption interactOption = this.m_hOptions[nIndex];
		interactOption.m_sText = string.Empty;
		interactOption.m_hDocumentAsset = null;
		interactOption.m_hImage = hImage;
		interactOption.m_vImageSize = vSize;
		interactOption.m_vImageUvScaleTranslate = vUvScaleTranslate;
	}

	// Token: 0x06001440 RID: 5184 RVA: 0x000AA2BF File Offset: 0x000A84BF
	public void SetOption(int nIndex, SGSprite hSprite, Vector2 vSize)
	{
		this.SetOption(nIndex, hSprite.spriteSheet.spriteAtlas, vSize, hSprite.spriteSheet.GetUVTransform(hSprite.spriteIndex));
	}

	// Token: 0x06001441 RID: 5185 RVA: 0x000AA2E5 File Offset: 0x000A84E5
	public void SetOption(int nIndex, SGSpriteSheet hSpriteSheet, int nSpriteIndex, Vector2 vSize)
	{
		this.SetOption(nIndex, hSpriteSheet.spriteAtlas, vSize, hSpriteSheet.GetUVTransform(nSpriteIndex));
	}

	// Token: 0x06001442 RID: 5186 RVA: 0x000AA2FD File Offset: 0x000A84FD
	public void SetOptionRenderData(int nIndex, float fAlphaScaler, Color cColorEmissive, Color cColorEmissive2)
	{
		UIElement_InteractScreen.InteractOption interactOption = this.m_hOptions[nIndex];
		interactOption.m_fAlphaScaler = fAlphaScaler;
		interactOption.m_cEmissiveColor = cColorEmissive;
		interactOption.m_cEmissiveColor2 = cColorEmissive2;
	}

	// Token: 0x06001443 RID: 5187 RVA: 0x000AA320 File Offset: 0x000A8520
	public void SetHeader(string sHeader)
	{
		this.m_hHeader.m_sText = sHeader;
		if (string.IsNullOrEmpty(this.m_hHeader.m_sText))
		{
			this.m_hHeader.Release();
		}
	}

	// Token: 0x06001444 RID: 5188 RVA: 0x000AA34B File Offset: 0x000A854B
	public void SetHeaderRenderData(float fAlphaScaler, Color cColorEmissive, Color cColorEmissive2)
	{
		this.m_hHeader.m_fAlphaScaler = fAlphaScaler;
		this.m_hHeader.m_cEmissiveColor = cColorEmissive;
		this.m_hHeader.m_cEmissiveColor2 = cColorEmissive2;
	}

	// Token: 0x06001445 RID: 5189 RVA: 0x000AA374 File Offset: 0x000A8574
	private void UpdateInteractOption(UIElement_InteractScreen.InteractOption hOption, TextPreset hTextPreset, SGGlyphString.TextPresetAlphaMode nAlphaMode, ref float fOffset, float fAdditionalOffset, string sPreText = null)
	{
		hOption.m_vOffset.x = 0f;
		hOption.m_vOffset.y = -fOffset;
		hOption.m_hTextPreset = hTextPreset;
		float fWidth = UIElement.GetViewResolutionInfo(true, base.GetParentView()).m_fWidth;
		if (hOption.IsValid())
		{
			List<string> list;
			using (new SGScopedTempList<string>(out list))
			{
				if (hOption.m_hDocumentAsset != null)
				{
					hOption.m_sText = hOption.m_hDocumentAsset.GetTitle();
				}
				if (!string.IsNullOrEmpty(sPreText))
				{
					list.Add(sPreText);
				}
				list.Add(hOption.m_sText);
				if (hOption.m_hGlyphString != null)
				{
					hOption.m_hGlyphString.SetUseDynamicScaling(this.autoScaleContent);
					if (!hOption.m_hGlyphString.NeedsRefresh(list, hTextPreset, fWidth, this.m_nFontScaling))
					{
						float textHeightDynamic = hOption.m_hGlyphString.GetTextHeightDynamic();
						fOffset += textHeightDynamic;
						fOffset += fAdditionalOffset;
						hOption.m_vOffset.y = hOption.m_vOffset.y + hOption.m_hGlyphString.GetVerticalAlignToTopOffsetDynamic();
						return;
					}
					hOption.ReleaseGlyphString();
				}
				if (!string.IsNullOrEmpty(hOption.m_sText))
				{
					SGGlyphString sgglyphString = SGGlyphString.CreateGlyphString(list, hTextPreset, this.m_nFontScaling);
					if (sgglyphString != null)
					{
						sgglyphString.SetTextPresetAlphaMode(nAlphaMode);
						sgglyphString.SetTextRectWidth(fWidth);
						sgglyphString.SetUseDynamicScaling(this.autoScaleContent);
						sgglyphString.Apply(false);
						float textHeightDynamic2 = sgglyphString.GetTextHeightDynamic();
						fOffset += textHeightDynamic2;
						fOffset += fAdditionalOffset;
						hOption.m_hGlyphString = sgglyphString;
						hOption.m_vOffset.y = hOption.m_vOffset.y + hOption.m_hGlyphString.GetVerticalAlignToTopOffsetDynamic();
					}
				}
				else if (hOption.m_hImage != null)
				{
					SGAlignment textAlignment = hTextPreset.GetTextAlignment();
					hOption.m_vOffset.y = hOption.m_vOffset.y - hOption.m_vImageSize.y * 0.5f;
					float num = 0f;
					if ((textAlignment & SGAlignment.HCenter) == SGAlignment.Invalid)
					{
						num = fWidth * 0.5f;
					}
					if ((textAlignment & SGAlignment.HLeft) != SGAlignment.Invalid)
					{
						hOption.m_vOffset.x = hOption.m_vOffset.x + hOption.m_vImageSize.x * 0.5f;
						hOption.m_vOffset.x = hOption.m_vOffset.x - num;
						hOption.m_vOffset.x = hOption.m_vOffset.x + hTextPreset.textRectMarginLeft;
					}
					else if ((textAlignment & SGAlignment.HRight) != SGAlignment.Invalid)
					{
						hOption.m_vOffset.x = hOption.m_vOffset.x - hOption.m_vImageSize.x * 0.5f;
						hOption.m_vOffset.x = hOption.m_vOffset.x + num;
						hOption.m_vOffset.x = hOption.m_vOffset.x - hTextPreset.textRectMarginRight;
					}
					fOffset += hOption.m_vImageSize.y;
					fOffset += fAdditionalOffset;
				}
				return;
			}
		}
		hOption.Release();
	}

	// Token: 0x06001446 RID: 5190 RVA: 0x000AA63C File Offset: 0x000A883C
	private void OnEnable()
	{
		this.m_nSelectedOptionIndex = 0;
		this.m_fCurrentScrollOffset = 0f;
	}

	// Token: 0x06001447 RID: 5191 RVA: 0x000AA650 File Offset: 0x000A8850
	public void SetTextAndOptionsMode(Interact.DIALOG.TEXTSANDOPTIONSMODE nMode)
	{
		this.m_nTextAndOptionsMode = nMode;
	}

	// Token: 0x06001448 RID: 5192 RVA: 0x000AA659 File Offset: 0x000A8859
	public void SetTextAndOptionsPrintMode(Interact.DIALOG.TEXTANDOPTIONSPRINTMODE nPrintMode)
	{
		this.m_nTextAndOptionsPrintMode = nPrintMode;
	}

	// Token: 0x06001449 RID: 5193 RVA: 0x000AA662 File Offset: 0x000A8862
	public void SetCurrentInteractScreenTime(float fTime)
	{
		this.m_fTime = fTime;
	}

	// Token: 0x0600144A RID: 5194 RVA: 0x000AA66B File Offset: 0x000A886B
	public void SetTimeSinceTextChange(float fTime)
	{
		this.m_fTimeSinceTextChange = fTime;
	}

	// Token: 0x0600144B RID: 5195 RVA: 0x000AA674 File Offset: 0x000A8874
	public void Refresh()
	{
		float num = 0f;
		TextPreset textPreset = this.GetTextPreset();
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		Interact.DIALOG.TEXTSANDOPTIONSMODE textsandoptionsmode = this.m_nTextAndOptionsMode;
		SGAlignmentVertical sgalignmentVertical;
		if (textsandoptionsmode != Interact.DIALOG.TEXTSANDOPTIONSMODE.None)
		{
			if (textsandoptionsmode - Interact.DIALOG.TEXTSANDOPTIONSMODE.ObservationQuestion <= 1)
			{
				float num2 = Mathf.Max(this.m_fTime - (interactShared.observationQuestionFadeInTime + interactShared.observationQuestionAnimationDelay), 0f);
				float num3 = ((interactShared.observationQuestionAnimationTime > 0f) ? Mathf.Clamp01(num2 / interactShared.observationQuestionAnimationTime) : 1f);
				num = 0f;
				TextPreset textPreset2 = ((interactShared.observationQuestionTextPreset != null) ? interactShared.observationQuestionTextPreset : textPreset);
				this.UpdateInteractOption(this.m_hHeader, textPreset2, SGGlyphString.TextPresetAlphaMode.UseDefault, ref num, 0f, null);
				float num4 = interactShared.observationQuestionAnimationTranslateY.Evaluate(1f);
				float num5 = Mathf.InverseLerp(0f, num4, interactShared.observationQuestionAnimationTranslateY.Evaluate(num3));
				float num6 = 0f;
				sgalignmentVertical = textPreset2.textAligmentV;
				if (sgalignmentVertical != SGAlignmentVertical.Top)
				{
					if (sgalignmentVertical == SGAlignmentVertical.Bottom)
					{
						num6 = num * 0.5f;
					}
				}
				else
				{
					num6 = -num * 0.5f;
				}
				if (this.m_nTextAndOptionsMode == Interact.DIALOG.TEXTSANDOPTIONSMODE.ObservationQuestionPreview)
				{
					num5 = 1f;
				}
				float num7 = Mathf.Lerp(num6, num4, num5);
				UIElement_InteractScreen.InteractOption hHeader = this.m_hHeader;
				hHeader.m_vOffset.y = hHeader.m_vOffset.y - num7;
				num = 0f;
			}
		}
		else
		{
			this.UpdateInteractOption(this.m_hHeader, textPreset, SGGlyphString.TextPresetAlphaMode.UseDefault, ref num, (this.m_nNumOptions > 0) ? ((float)interactShared.dialogSpaceBetweenHeader) : 0f, null);
		}
		string text = null;
		textsandoptionsmode = this.m_nTextAndOptionsMode;
		if (textsandoptionsmode - Interact.DIALOG.TEXTSANDOPTIONSMODE.ObservationQuestion <= 1)
		{
			text = UIElement_InteractScreen.MAZEMANANSWER_PREFIX;
		}
		int i = 0;
		int nNumOptions = this.m_nNumOptions;
		while (i < nNumOptions)
		{
			this.UpdateInteractOption(this.m_hOptions[i], textPreset, SGGlyphString.TextPresetAlphaMode.Ignore, ref num, (i != nNumOptions - 1) ? ((float)interactShared.dialogSpaceBetweenOptions) : 0f, text);
			i++;
		}
		Vector3 zero = Vector3.zero;
		zero.y = num * 0.5f;
		sgalignmentVertical = textPreset.textAligmentV;
		if (sgalignmentVertical != SGAlignmentVertical.Top)
		{
			if (sgalignmentVertical == SGAlignmentVertical.Bottom)
			{
				float num8 = 864f * 0.5f;
				zero.y = -num8 + num;
			}
		}
		else
		{
			float num9 = 864f * 0.5f;
			zero.y = num9;
		}
		textsandoptionsmode = this.m_nTextAndOptionsMode;
		if (textsandoptionsmode - Interact.DIALOG.TEXTSANDOPTIONSMODE.ObservationQuestion <= 1)
		{
			zero.y -= interactShared.observationAnswersOffset;
		}
		if (interactShared.wipSupportScrollingInteractMenu || this.m_bEnableScrolling)
		{
			float num10 = 864f;
			float num11 = num10 * 0.5f;
			zero.y = Mathf.Min(num11, zero.y);
			Vector2 optionStartEndPos = this.m_hOptions[this.m_nSelectedOptionIndex].GetOptionStartEndPos();
			if (this.m_nSelectedOptionIndex == 0 && this.m_hHeader != null && this.m_hHeader.m_hGlyphString != null)
			{
				optionStartEndPos.x = 0f;
			}
			if (optionStartEndPos.x < this.m_fCurrentScrollOffset)
			{
				this.m_fCurrentScrollOffset = optionStartEndPos.x;
			}
			else if (optionStartEndPos.y > this.m_fCurrentScrollOffset + num10)
			{
				this.m_fCurrentScrollOffset = optionStartEndPos.y - num10;
			}
			zero.y += this.m_fCurrentScrollOffset;
		}
		else
		{
			this.m_fCurrentScrollOffset = 0f;
		}
		zero.x = Mathf.Floor(zero.x);
		zero.y = Mathf.Floor(zero.y);
		Matrix4x4 matrix4x = base.GetWorldTransform_Translate(zero);
		this.m_hHeader.UpdateWorldTransform(ref matrix4x, this.m_fResolutionScaler);
		float m = matrix4x.m03;
		float m2 = matrix4x.m13;
		float m3 = matrix4x.m23;
		if (this.m_hHeader != null && this.m_hHeader.IsValid())
		{
			textsandoptionsmode = this.m_nTextAndOptionsMode;
			if (textsandoptionsmode - Interact.DIALOG.TEXTSANDOPTIONSMODE.ObservationQuestion <= 1)
			{
				matrix4x = base.transform.localToWorldMatrix;
				if (this.m_hHeader.m_hGlyphString != null)
				{
					TextPreset textPreset3 = ((interactShared.observationQuestionTextPreset != null) ? interactShared.observationQuestionTextPreset : textPreset);
					float num12 = 0.5f;
					sgalignmentVertical = textPreset3.textAligmentV;
					if (sgalignmentVertical != SGAlignmentVertical.Top)
					{
						if (sgalignmentVertical == SGAlignmentVertical.Bottom)
						{
							num12 = 1f;
						}
					}
					else
					{
						num12 = 0f;
					}
					matrix4x = base.GetWorldTransform_Translate(new Vector3(0f, this.m_hHeader.m_hGlyphString.GetTextHeightDynamic() * num12, 0f));
				}
			}
			Vector3 vector;
			vector.x = Mathf.Floor(this.m_hHeader.m_vOffset.x * this.m_fResolutionScaler);
			vector.y = Mathf.Floor(this.m_hHeader.m_vOffset.y * this.m_fResolutionScaler);
			vector.z = Mathf.Floor(this.m_hHeader.m_vOffset.z * this.m_fResolutionScaler);
			SGFW.GameUtils.MatrixMultiply_TranslateInPlace(ref matrix4x, vector);
			this.m_hHeader.UpdateWorldTransform(ref matrix4x, this.m_fResolutionScaler);
		}
		int j = 0;
		int nNumOptions2 = this.m_nNumOptions;
		while (j < nNumOptions2)
		{
			matrix4x.m03 = m;
			matrix4x.m13 = m2;
			matrix4x.m23 = m3;
			UIElement_InteractScreen.InteractOption interactOption = this.m_hOptions[j];
			Vector3 vector2;
			vector2.x = Mathf.Floor(interactOption.m_vOffset.x * this.m_fResolutionScaler);
			vector2.y = Mathf.Floor(interactOption.m_vOffset.y * this.m_fResolutionScaler);
			vector2.z = Mathf.Floor(interactOption.m_vOffset.z * this.m_fResolutionScaler);
			SGFW.GameUtils.MatrixMultiply_TranslateInPlace(ref matrix4x, vector2);
			interactOption.UpdateWorldTransform(ref matrix4x, this.m_fResolutionScaler);
			j++;
		}
	}

	// Token: 0x0600144C RID: 5196 RVA: 0x000AABF0 File Offset: 0x000A8DF0
	private void CalculateFadeShaderParams(Transform hTransform, out Vector4 vTopPlane, out Vector4 vBottomPlane, out float fWorldFadeDistance)
	{
		float num = 540f;
		float num2 = 432f;
		Vector3 vector = hTransform.TransformPoint(new Vector3(0f, -num * this.m_fResolutionScaler, 0f));
		Vector3 vector2 = hTransform.TransformDirection(Vector3.up);
		Vector3 vector3 = hTransform.TransformPoint(new Vector3(0f, -num2 * this.m_fResolutionScaler, 0f));
		Vector3 vector4 = hTransform.TransformPoint(new Vector3(0f, num * this.m_fResolutionScaler, 0f));
		Vector3 vector5 = hTransform.TransformDirection(Vector3.down);
		Plane plane = new Plane(vector2, vector);
		vBottomPlane = plane.normal;
		vBottomPlane.w = plane.distance;
		fWorldFadeDistance = plane.GetDistanceToPoint(vector3);
		plane = new Plane(vector5, vector4);
		vTopPlane = plane.normal;
		vTopPlane.w = plane.distance;
	}

	// Token: 0x0600144D RID: 5197 RVA: 0x000AACE0 File Offset: 0x000A8EE0
	public void OnDestroy()
	{
		this.m_hHeader.Release();
		int i = 0;
		int count = this.m_hOptions.Count;
		while (i < count)
		{
			this.m_hOptions[i].Release();
			i++;
		}
	}

	// Token: 0x0600144E RID: 5198 RVA: 0x000AAD24 File Offset: 0x000A8F24
	public override void PreDrawUpdate()
	{
		TextPreset textPreset = this.GetTextPreset();
		if (textPreset != null)
		{
			base.SetupRenderingForUIMode(textPreset.uiRenderMode);
		}
		base.PreDrawUpdate();
	}

	// Token: 0x0600144F RID: 5199 RVA: 0x000AAD54 File Offset: 0x000A8F54
	private void UpdateFade()
	{
		Vector4 zero = Vector4.zero;
		Vector4 zero2 = Vector4.zero;
		float num = 0f;
		if (LevelConfig.Active.interactShared.wipSupportScrollingInteractMenu)
		{
			this.CalculateFadeShaderParams(this.m_hTransform, out zero, out zero2, out num);
		}
		if (this.m_hHeader != null)
		{
			this.m_hHeader.SetFadeParams(zero, zero2, num);
		}
		int i = 0;
		int nNumOptions = this.m_nNumOptions;
		while (i < nNumOptions)
		{
			this.m_hOptions[i].SetFadeParams(zero, zero2, num);
			i++;
		}
	}

	// Token: 0x06001450 RID: 5200 RVA: 0x000AADD0 File Offset: 0x000A8FD0
	protected override void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		this.Refresh();
		this.UpdateFade();
		float num = this.m_fAlphaScaler * this.m_fBaseAlpha;
		float num2 = -1f;
		TextPreset textPreset = this.GetTextPreset();
		if (this.m_nNumOptions == 0)
		{
			this.m_hHeader.SetShowCursor(true);
			this.m_hHeader.PreDrawUpdateCursor(this.m_fTimeSinceTextChange);
		}
		else
		{
			this.m_hHeader.SetShowCursor(false);
			for (int i = 0; i < this.m_nNumOptions; i++)
			{
				UIElement_InteractScreen.InteractOption interactOption = this.m_hOptions[i];
				interactOption.SetShowCursor(i == this.m_nSelectedOptionIndex);
				interactOption.PreDrawUpdateCursor(this.m_fTimeSinceOptionChanged);
			}
		}
		Interact.DIALOG.TEXTANDOPTIONSPRINTMODE textandoptionsprintmode = this.m_nTextAndOptionsPrintMode;
		Interact.DIALOG.TEXTANDOPTIONSPRINTMODE nTextAndOptionsPrintMode = this.m_nTextAndOptionsPrintMode;
		if (nTextAndOptionsPrintMode != Interact.DIALOG.TEXTANDOPTIONSPRINTMODE.PrintCharacterByCharacter)
		{
			if (nTextAndOptionsPrintMode == Interact.DIALOG.TEXTANDOPTIONSPRINTMODE.PrintLineByLine)
			{
				num2 = ((textPreset != null) ? textPreset.printLineByLineTime : 0f);
				if (num2 <= 0f)
				{
					textandoptionsprintmode = Interact.DIALOG.TEXTANDOPTIONSPRINTMODE.Instant;
				}
			}
		}
		else
		{
			num2 = ((textPreset != null) ? textPreset.printPerCharacterTime : 0f);
			if (num2 <= 0f)
			{
				textandoptionsprintmode = Interact.DIALOG.TEXTANDOPTIONSPRINTMODE.Instant;
			}
		}
		switch (textandoptionsprintmode)
		{
		case Interact.DIALOG.TEXTANDOPTIONSPRINTMODE.Instant:
		{
			this.m_hHeader.SetRenderData(num);
			this.m_hHeader.DrawInCommandBuffer(hCommandBuffer, -1, -1);
			int j = 0;
			int nNumOptions = this.m_nNumOptions;
			while (j < nNumOptions)
			{
				UIElement_InteractScreen.InteractOption interactOption2 = this.m_hOptions[j];
				interactOption2.SetRenderData(num);
				interactOption2.DrawInCommandBuffer(hCommandBuffer, -1, -1);
				j++;
			}
			return;
		}
		case Interact.DIALOG.TEXTANDOPTIONSPRINTMODE.PrintCharacterByCharacter:
		{
			int num3 = Mathf.FloorToInt(this.m_fTimeSinceTextChange * (1f / Mathf.Max(float.Epsilon, num2)));
			if (num3 > 0)
			{
				this.m_hHeader.SetRenderData(num);
				this.m_hHeader.DrawInCommandBuffer(hCommandBuffer, 0, num3);
			}
			num3 -= this.m_hHeader.GetNumCharacters();
			int k = 0;
			int nNumOptions2 = this.m_nNumOptions;
			while (k < nNumOptions2)
			{
				if (num3 > 0)
				{
					UIElement_InteractScreen.InteractOption interactOption3 = this.m_hOptions[k];
					interactOption3.SetRenderData(num);
					interactOption3.DrawInCommandBuffer(hCommandBuffer, 0, num3);
					num3 -= interactOption3.GetNumCharacters();
				}
				k++;
			}
			return;
		}
		case Interact.DIALOG.TEXTANDOPTIONSPRINTMODE.PrintLineByLine:
		{
			int num4 = Mathf.FloorToInt(this.m_fTimeSinceTextChange * (1f / Mathf.Max(float.Epsilon, num2)));
			if (num4 > 0)
			{
				SGGlyphString glyphString = this.m_hHeader.GetGlyphString();
				int num5 = -1;
				int num6 = -1;
				if (glyphString != null)
				{
					glyphString.GetCharacterIndicesForLines(num4, out num5, out num6);
				}
				this.m_hHeader.SetRenderData(num);
				this.m_hHeader.DrawInCommandBuffer(hCommandBuffer, num5, num6);
				num4 -= this.m_hHeader.GetNumLines();
			}
			int l = 0;
			int nNumOptions3 = this.m_nNumOptions;
			while (l < nNumOptions3)
			{
				if (num4 > 0)
				{
					UIElement_InteractScreen.InteractOption interactOption4 = this.m_hOptions[l];
					SGGlyphString glyphString2 = interactOption4.GetGlyphString();
					int num7 = -1;
					int num8 = -1;
					if (glyphString2 != null)
					{
						glyphString2.GetCharacterIndicesForLines(num4, out num7, out num8);
					}
					interactOption4.SetRenderData(num);
					interactOption4.DrawInCommandBuffer(hCommandBuffer, num7, num8);
					num4 -= interactOption4.GetNumLines();
				}
				l++;
			}
			return;
		}
		default:
			return;
		}
	}

	// Token: 0x04001880 RID: 6272
	private static readonly string MAZEMANANSWER_PREFIX = "{MAZEMANANSWER}" + SGSpecialGlyph.NonBreakableSpaceString;

	// Token: 0x04001881 RID: 6273
	[InlineEditableScriptableObject]
	public TextPreset textPreset;

	// Token: 0x04001882 RID: 6274
	private TextPreset m_hTextPresetOverride;

	// Token: 0x04001883 RID: 6275
	private UIElement_InteractScreen.InteractOption m_hHeader = new UIElement_InteractScreen.InteractOption();

	// Token: 0x04001884 RID: 6276
	private List<UIElement_InteractScreen.InteractOption> m_hOptions = new List<UIElement_InteractScreen.InteractOption>(SGHelpers.AllocateArrayWithInstances<UIElement_InteractScreen.InteractOption>(8));

	// Token: 0x04001885 RID: 6277
	private int m_nNumOptions;

	// Token: 0x04001886 RID: 6278
	private SGGlyphCache.FontScaling m_nFontScaling = SGGlyphCache.FontScaling.GameViewResolution;

	// Token: 0x04001887 RID: 6279
	private float m_fCurrentScrollOffset;

	// Token: 0x04001888 RID: 6280
	private int m_nSelectedOptionIndex;

	// Token: 0x04001889 RID: 6281
	private float m_fTimeSinceOptionChanged;

	// Token: 0x0400188A RID: 6282
	private bool m_bEnableScrolling;

	// Token: 0x0400188B RID: 6283
	private float m_fTime;

	// Token: 0x0400188C RID: 6284
	private float m_fTimeSinceTextChange;

	// Token: 0x0400188D RID: 6285
	private Interact.DIALOG.TEXTSANDOPTIONSMODE m_nTextAndOptionsMode;

	// Token: 0x0400188E RID: 6286
	private Interact.DIALOG.TEXTANDOPTIONSPRINTMODE m_nTextAndOptionsPrintMode;

	// Token: 0x02000448 RID: 1096
	private class InteractOption
	{
		// Token: 0x06001FD2 RID: 8146 RVA: 0x000F67BC File Offset: 0x000F49BC
		public Vector2 GetOptionStartEndPos()
		{
			Vector2 vector = new Vector2(0f, 0f);
			vector.x = -this.m_vOffset.y;
			vector.y = vector.x;
			if (this.m_hGlyphString != null)
			{
				vector.y = vector.x + this.m_hGlyphString.GetTextHeightDynamic();
			}
			else if (this.m_hImage != null)
			{
				vector.y = vector.x + this.m_vImageSize.y;
			}
			return vector;
		}

		// Token: 0x06001FD3 RID: 8147 RVA: 0x000F6845 File Offset: 0x000F4A45
		public void SetFadeParams(Vector4 vFadeInPlane, Vector4 vFadeOutPlane, float fFadeDistance)
		{
			this.m_vFadeInPlane = vFadeInPlane;
			this.m_vFadeOutPlane = vFadeOutPlane;
			this.m_fFadeDistance = fFadeDistance;
			if (this.m_hGlyphString != null)
			{
				this.m_hGlyphString.SetFadeParams(vFadeInPlane, vFadeOutPlane, fFadeDistance);
			}
		}

		// Token: 0x06001FD4 RID: 8148 RVA: 0x000F6872 File Offset: 0x000F4A72
		public void SetRenderData(float fParentAlphaScaler)
		{
			this.m_fActiveAlphaScaler = fParentAlphaScaler * this.m_fAlphaScaler;
			if (this.m_hGlyphString != null)
			{
				this.m_hGlyphString.SetAlphaScaler(this.m_fActiveAlphaScaler);
				this.m_hGlyphString.SetEmissiveColors(this.m_cEmissiveColor, this.m_cEmissiveColor2);
			}
		}

		// Token: 0x06001FD5 RID: 8149 RVA: 0x000F68B2 File Offset: 0x000F4AB2
		public int GetNumCharacters()
		{
			if (this.m_hGlyphString != null)
			{
				return this.m_hGlyphString.GetNumCharacters();
			}
			if (this.m_hImage != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001FD6 RID: 8150 RVA: 0x000F68D9 File Offset: 0x000F4AD9
		public int GetNumLines()
		{
			if (this.m_hGlyphString != null)
			{
				return this.m_hGlyphString.GetNumLines();
			}
			if (this.m_hImage != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001FD7 RID: 8151 RVA: 0x000F6900 File Offset: 0x000F4B00
		public SGGlyphString GetGlyphString()
		{
			return this.m_hGlyphString;
		}

		// Token: 0x06001FD8 RID: 8152 RVA: 0x000F6908 File Offset: 0x000F4B08
		public void PreDrawUpdateCursor(float fTime)
		{
			if (this.m_hGlyphString != null)
			{
				this.m_hGlyphString.SetCursorTime(fTime);
				this.m_hGlyphString.SetShowCursor(this.m_bShowCursor);
			}
		}

		// Token: 0x06001FD9 RID: 8153 RVA: 0x000F6930 File Offset: 0x000F4B30
		public void DrawInCommandBuffer(CommandBuffer hCommandBuffer, int nStartCharacterIndex = -1, int nEndCharacterIndex = -1)
		{
			if (this.m_hImage != null && this.m_hTextPreset != null)
			{
				Material material = this.m_hTextPreset.fontMaterialOverride;
				if (material == null)
				{
					material = SGFW.TextHandler.GetFontMaterial(this.m_hTextPreset.fontType);
					MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
					shared.SetTexture(SGShaderParam.MainTex, this.m_hImage);
					shared.SetColor(SGShaderParam.EmissiveColor, this.m_cEmissiveColor);
					shared.SetColor(SGShaderParam.EmissiveColor2, this.m_cEmissiveColor2);
					shared.SetFloat(SGShaderParam.AlphaScaler, this.m_fActiveAlphaScaler);
					shared.SetVector(SGShaderParam.MainTex_ST, this.m_vImageUvScaleTranslate);
					shared.SetVector(SGGlyphString.ShaderParams.FadePlane0, this.m_vFadeInPlane);
					shared.SetVector(SGGlyphString.ShaderParams.FadePlane1, this.m_vFadeOutPlane);
					shared.SetFloat(SGGlyphString.ShaderParams.FadePlaneDistance0, this.m_fFadeDistance);
					shared.SetFloat(SGGlyphString.ShaderParams.FadePlaneDistance1, this.m_fFadeDistance);
					Matrix4x4 matrix4x = this.mWorldTransform * Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(this.m_vImageSize.x * this.m_fResolutionScaler, this.m_vImageSize.y * this.m_fResolutionScaler, 1f));
					hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMesh(), matrix4x, material, 0, 0, shared);
				}
			}
			if (this.m_hGlyphString != null)
			{
				this.m_hGlyphString.DrawInCommandBuffer(hCommandBuffer, nStartCharacterIndex, nEndCharacterIndex);
			}
		}

		// Token: 0x06001FDA RID: 8154 RVA: 0x000F6A9B File Offset: 0x000F4C9B
		public void UpdateWorldTransform(ref Matrix4x4 mWorldTransform, float fResolutionScaler)
		{
			this.mWorldTransform = mWorldTransform;
			this.m_fResolutionScaler = fResolutionScaler;
			if (this.m_hGlyphString != null)
			{
				this.m_hGlyphString.UpdateWorldTransform(ref this.mWorldTransform);
			}
		}

		// Token: 0x06001FDB RID: 8155 RVA: 0x000F6AC9 File Offset: 0x000F4CC9
		public void ReleaseGlyphString()
		{
			if (this.m_hGlyphString != null)
			{
				this.m_hGlyphString.Release();
				this.m_hGlyphString = null;
			}
		}

		// Token: 0x06001FDC RID: 8156 RVA: 0x000F6AE5 File Offset: 0x000F4CE5
		public void Release()
		{
			this.ReleaseGlyphString();
			this.m_hImage = null;
			this.m_sText = string.Empty;
			this.m_hDocumentAsset = null;
			this.m_vImageSize = Vector2.zero;
		}

		// Token: 0x06001FDD RID: 8157 RVA: 0x000F6B11 File Offset: 0x000F4D11
		public bool IsValid()
		{
			return !string.IsNullOrEmpty(this.m_sText) || this.m_hImage != null || this.m_hDocumentAsset != null;
		}

		// Token: 0x06001FDE RID: 8158 RVA: 0x000F6B3C File Offset: 0x000F4D3C
		public void SetShowCursor(bool bShowCursor)
		{
			this.m_bShowCursor = bShowCursor;
		}

		// Token: 0x04002B2F RID: 11055
		public static readonly Vector4 l_vDefaultImageUvScaleTranslate = new Vector4(1f, 1f, 0f, 0f);

		// Token: 0x04002B30 RID: 11056
		public string m_sText;

		// Token: 0x04002B31 RID: 11057
		public DocumentAsset m_hDocumentAsset;

		// Token: 0x04002B32 RID: 11058
		public Texture2D m_hImage;

		// Token: 0x04002B33 RID: 11059
		public Vector2 m_vImageSize;

		// Token: 0x04002B34 RID: 11060
		public Vector4 m_vImageUvScaleTranslate = UIElement_InteractScreen.InteractOption.l_vDefaultImageUvScaleTranslate;

		// Token: 0x04002B35 RID: 11061
		public Color m_cEmissiveColor = new Color(0f, 0f, 0f, 0f);

		// Token: 0x04002B36 RID: 11062
		public Color m_cEmissiveColor2 = new Color(0f, 0f, 0f, 0f);

		// Token: 0x04002B37 RID: 11063
		public float m_fAlphaScaler = 1f;

		// Token: 0x04002B38 RID: 11064
		private float m_fActiveAlphaScaler = 1f;

		// Token: 0x04002B39 RID: 11065
		private Matrix4x4 mWorldTransform = Matrix4x4.identity;

		// Token: 0x04002B3A RID: 11066
		public TextPreset m_hTextPreset;

		// Token: 0x04002B3B RID: 11067
		public Vector3 m_vOffset = Vector3.zero;

		// Token: 0x04002B3C RID: 11068
		public SGGlyphString m_hGlyphString;

		// Token: 0x04002B3D RID: 11069
		private Vector4 m_vFadeInPlane;

		// Token: 0x04002B3E RID: 11070
		private Vector4 m_vFadeOutPlane;

		// Token: 0x04002B3F RID: 11071
		private float m_fFadeDistance;

		// Token: 0x04002B40 RID: 11072
		private bool m_bShowCursor = true;

		// Token: 0x04002B41 RID: 11073
		private float m_fResolutionScaler = 1f;
	}
}
