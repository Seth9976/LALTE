using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000189 RID: 393
public class UIElement_AdventureGame : UIElement
{
	// Token: 0x060013BD RID: 5053 RVA: 0x000A4DA6 File Offset: 0x000A2FA6
	public CommandBuffer GetActiveCommandBuffer()
	{
		return this.m_hActiveCommandBuffer;
	}

	// Token: 0x060013BE RID: 5054 RVA: 0x000A4DAE File Offset: 0x000A2FAE
	public void SetActiveScene(AdventureGameScene hActiveScene)
	{
		this.m_hActiveScene = hActiveScene;
	}

	// Token: 0x060013BF RID: 5055 RVA: 0x000A4DB8 File Offset: 0x000A2FB8
	public bool IsCursorInHotSpot(AdventureGameConfig.Hotspot hHotSpot)
	{
		float num;
		float num2;
		hHotSpot.sprite.GetSize(out num, out num2);
		float num3;
		float num4;
		UIElement_AdventureGame.UIElementPositionHelpers.CalculateCanvasImagePosition(hHotSpot.GetAlignment(), (float)this.config.nativeWidth, 180f, (float)hHotSpot.offsetX, (float)hHotSpot.offsetY, num, num2, out num3, out num4);
		Rect rect = new Rect(num3 - num / 2f, num4 - num2 / 2f, num, num2);
		return rect.Contains(this.m_vCursorPos);
	}

	// Token: 0x060013C0 RID: 5056 RVA: 0x000A4E2C File Offset: 0x000A302C
	public void SetCursorPos(Vector2 vCursorPos)
	{
		this.m_vCursorPos.x = (float)Mathf.RoundToInt(vCursorPos.x);
		this.m_vCursorPos.y = (float)Mathf.RoundToInt(vCursorPos.y);
	}

	// Token: 0x060013C1 RID: 5057 RVA: 0x000A4E5C File Offset: 0x000A305C
	public void SetAdventureGameLogicInstance(AdventureGameLogic hAdventureGameLogic)
	{
		this.m_hAdventureGameLogic = hAdventureGameLogic;
		this.m_hEffectHandler = this.m_hAdventureGameLogic.GetGameEffectHandler();
	}

	// Token: 0x060013C2 RID: 5058 RVA: 0x000A4E76 File Offset: 0x000A3076
	public bool SetDescriptionText(string sText)
	{
		bool flag = sText != this.m_sDescriptionText;
		this.m_sDescriptionText = sText;
		return flag;
	}

	// Token: 0x060013C3 RID: 5059 RVA: 0x000A4E8B File Offset: 0x000A308B
	public void ReleaseDescriptionText()
	{
		SGGlyphString.ReleaseInstance(ref this.m_hDescriptionTextGlyphString);
	}

	// Token: 0x060013C4 RID: 5060 RVA: 0x000A4E98 File Offset: 0x000A3098
	public Matrix4x4 GetParentMatrix()
	{
		return this.m_mParentMatrix;
	}

	// Token: 0x060013C5 RID: 5061 RVA: 0x000A4EA0 File Offset: 0x000A30A0
	public void SetFogRect(Rect rect)
	{
		this.m_hRenderQueue.SetFogRect(rect);
	}

	// Token: 0x060013C6 RID: 5062 RVA: 0x000A4EB0 File Offset: 0x000A30B0
	public Matrix4x4 GetTextTransform(Vector3 vPosition)
	{
		vPosition.x = Mathf.Floor(vPosition.x);
		vPosition.y = Mathf.Floor(vPosition.y);
		if (this.useDynamicTextScaling)
		{
			Vector3 one = Vector3.one;
			one.x = (one.y = 0.16666667f);
			return this.m_mParentMatrix * Matrix4x4.TRS(vPosition, Quaternion.identity, one);
		}
		return base.transform.localToWorldMatrix * Matrix4x4.Translate(vPosition * (float)this.GetScale());
	}

	// Token: 0x060013C7 RID: 5063 RVA: 0x000A4F40 File Offset: 0x000A3140
	public void RefreshText()
	{
		this.m_bMoreTextCharacterPositionSetup = false;
		Vector3 one = Vector3.one;
		one.x = (one.y = 0.16666667f);
		TextPreset textPreset = this.config.textPreset;
		float num = (float)(this.config.imageWidth + 2) / one.x;
		AdventureGameLogic.State state = this.m_hAdventureGameLogic.GetState();
		if (state != AdventureGameLogic.State.ScenarioIntro)
		{
			if (state - AdventureGameLogic.State.ConfirmExit <= 1)
			{
				if (this.config.confirmExitScreenPreset != null)
				{
					textPreset = this.config.confirmExitScreenPreset;
				}
				num = (float)this.config.confirmExitTextRectWidth / one.x;
			}
		}
		else
		{
			if (this.config.scenarioIntroTextPreset != null)
			{
				textPreset = this.config.scenarioIntroTextPreset;
			}
			num = (float)this.config.scenarioIntroTextRectWidth / one.x;
		}
		if (string.IsNullOrEmpty(this.m_sDescriptionText))
		{
			this.ReleaseDescriptionText();
		}
		if (textPreset == null || LevelConfig.Active.interactShared == null)
		{
			this.ReleaseDescriptionText();
			SGGlyphString.ReleaseInstances(this.m_hTextOptions, true);
			return;
		}
		if (!string.IsNullOrEmpty(this.m_sDescriptionText))
		{
			if (this.m_hDescriptionTextGlyphString != null)
			{
				this.m_hDescriptionTextGlyphString.SetUseDynamicScaling(this.useDynamicTextScaling);
				if (this.m_hDescriptionTextGlyphString.NeedsRefresh(this.m_sDescriptionText, textPreset, num, (SGGlyphCache.FontScaling)517))
				{
					this.ReleaseDescriptionText();
				}
			}
			if (this.m_hDescriptionTextGlyphString == null)
			{
				this.m_hDescriptionTextGlyphString = SGGlyphString.CreateGlyphString(this.m_sDescriptionText, textPreset, (SGGlyphCache.FontScaling)517);
				this.m_hDescriptionTextGlyphString.SetUseDynamicScaling(this.useDynamicTextScaling);
				this.m_hDescriptionTextGlyphString.SetTextRectWidth(num);
				this.m_hDescriptionTextGlyphString.Apply(false);
				this.RecalulcateDescriptionPrintTiming();
			}
		}
		Vector3 zero = Vector3.zero;
		if (state != AdventureGameLogic.State.ScenarioIntro)
		{
			if (state - AdventureGameLogic.State.ConfirmExit > 1)
			{
				zero.x = (float)(-(float)(this.config.nativeWidth / 2) + (this.config.imageOffsetX - 1) + (this.config.imageWidth + 2) / 2);
				zero.y = (float)(90 - (this.config.imageOffsetY - 1 + (this.config.imageHeight + 2) + this.config.descriptionTextFrameOffsetY));
			}
			else
			{
				zero.y = (float)this.config.confirmExitTextOffsetY;
			}
		}
		else
		{
			zero.y = (float)this.config.scenarioIntroTextOffsetY;
		}
		float num2 = 0f;
		if (this.m_hDescriptionTextGlyphString != null)
		{
			Matrix4x4 textTransform = this.GetTextTransform(zero);
			this.m_hDescriptionTextGlyphString.UpdateWorldTransform(ref textTransform);
			num2 = this.m_hDescriptionTextGlyphString.GetTextHeightDynamic();
			num2 += (float)LevelConfig.Active.interactShared.dialogSpaceBetweenHeader;
		}
		Vector3 vector = zero;
		SGGlyphString sgglyphString = this.m_hDescriptionTextGlyphString;
		int optionCount = this.m_hAdventureGameLogic.GetOptionCount();
		if (optionCount > 0)
		{
			if (this.m_hTextOptions.Count != optionCount)
			{
				while (this.m_hTextOptions.Count > optionCount)
				{
					SGGlyphString sgglyphString2 = this.m_hTextOptions.PopAtIndex(this.m_hTextOptions.Count - 1);
					SGGlyphString.ReleaseInstance(ref sgglyphString2);
				}
				while (this.m_hTextOptions.Count < optionCount)
				{
					this.m_hTextOptions.Add(null);
				}
			}
			Vector3 vector2 = zero;
			vector2.y -= num2 * one.y;
			int selectedOptionIndex = this.m_hAdventureGameLogic.GetSelectedOptionIndex();
			for (int i = 0; i < optionCount; i++)
			{
				Vector3 vector3 = vector2;
				if (this.RefreshOptionText(i, textPreset, num, ref vector2, one) && i == selectedOptionIndex)
				{
					vector = vector3;
					sgglyphString = this.m_hTextOptions[i];
				}
			}
		}
		else
		{
			SGGlyphString.ReleaseInstances(this.m_hTextOptions, true);
		}
		if (this.m_hMoreTextGlyphString != null)
		{
			this.m_hMoreTextGlyphString.SetUseDynamicScaling(this.useDynamicTextScaling);
			if (this.m_hMoreTextGlyphString.NeedsRefresh(this.config.moreTextCharacter, textPreset, -1f, (SGGlyphCache.FontScaling)517))
			{
				SGGlyphString.ReleaseInstance(ref this.m_hMoreTextGlyphString);
				this.m_hMoreTextGlyphString = SGGlyphString.CreateGlyphString(this.config.moreTextCharacter, textPreset, (SGGlyphCache.FontScaling)517);
				this.m_hMoreTextGlyphString.SetUseDynamicScaling(this.useDynamicTextScaling);
				this.m_hMoreTextGlyphString.Apply(false);
			}
			if (sgglyphString != null)
			{
				SGGlyphMesh glyphMeshFromCharacterIndex = sgglyphString.GetGlyphMeshFromCharacterIndex(sgglyphString.GetNumCharacters() - 1);
				if (glyphMeshFromCharacterIndex != null && glyphMeshFromCharacterIndex.m_hGlyph != null)
				{
					Vector3 zero2 = Vector3.zero;
					zero2.x += glyphMeshFromCharacterIndex.m_vInitialPos.x;
					zero2.y += glyphMeshFromCharacterIndex.m_vInitialPos.y + (float)textPreset.fontSize * 0.75f;
					zero2.x += glyphMeshFromCharacterIndex.m_hGlyph.m_fAdvanceDynamic;
					if (textPreset.textAligmentH == SGAlignmentHorizontal.Center)
					{
						zero2.x += this.m_hMoreTextGlyphString.GetTextWidthDynamic() * 0.5f;
					}
					if (textPreset.textAligmentV == SGAlignmentVertical.Center)
					{
						zero2.y -= this.m_hMoreTextGlyphString.GetTextHeightDynamic() * 0.5f;
					}
					if (this.useDynamicTextScaling)
					{
						zero2.x *= one.x;
						zero2.y *= one.y;
					}
					else
					{
						zero2.x *= one.x;
						zero2.y *= one.y;
					}
					vector += zero2;
					this.m_bMoreTextCharacterPositionSetup = true;
				}
			}
			Matrix4x4 textTransform2 = this.GetTextTransform(vector);
			this.m_hMoreTextGlyphString.UpdateWorldTransform(ref textTransform2);
		}
	}

	// Token: 0x060013C8 RID: 5064 RVA: 0x000A5488 File Offset: 0x000A3688
	private bool RefreshOptionText(int nIndex, TextPreset hTextPreset, float fTextRectWidth, ref Vector3 vPosition, Vector3 vTextScale)
	{
		if (nIndex >= this.m_hTextOptions.Count)
		{
			return false;
		}
		string optionText = this.m_hAdventureGameLogic.GetOptionText(nIndex);
		SGGlyphString sgglyphString = this.m_hTextOptions[nIndex];
		if (sgglyphString != null)
		{
			sgglyphString.SetUseDynamicScaling(this.useDynamicTextScaling);
		}
		if (SGGlyphString.RefreshGlyphStringNoApply(ref sgglyphString, optionText, hTextPreset, fTextRectWidth, (SGGlyphCache.FontScaling)517))
		{
			sgglyphString.SetUseDynamicScaling(this.useDynamicTextScaling);
			sgglyphString.Apply(false);
		}
		if (sgglyphString != null)
		{
			Matrix4x4 textTransform = this.GetTextTransform(vPosition);
			sgglyphString.UpdateWorldTransform(ref textTransform);
			vPosition.y -= ((float)LevelConfig.Active.interactShared.dialogSpaceBetweenOptions + sgglyphString.GetTextHeightDynamic()) * vTextScale.y;
		}
		this.m_hTextOptions[nIndex] = sgglyphString;
		return sgglyphString != null;
	}

	// Token: 0x060013C9 RID: 5065 RVA: 0x000A5541 File Offset: 0x000A3741
	private void OnEnable()
	{
		this.m_hMoreTextGlyphString = SGGlyphString.CreateGlyphString("_", this.config.textPreset, (SGGlyphCache.FontScaling)517);
	}

	// Token: 0x060013CA RID: 5066 RVA: 0x000A5564 File Offset: 0x000A3764
	private void OnDisable()
	{
		FuzzyGameState.LoreleiState.l_hLoreleiInput.BlockActionThisFrame(LoreleiInput.Action.Shoot);
		FuzzyGameState.LoreleiState.l_hLoreleiInput.BlockActionThisFrame(LoreleiInput.Action.Interact);
		FuzzyGameState.LoreleiState.l_hLoreleiInput.BlockActionThisFrame(LoreleiInput.Action.DialogConfirm);
		this.m_hRenderQueue.Clear();
		this.m_sDescriptionText = string.Empty;
		this.RefreshText();
		SGGlyphString.ReleaseInstance(ref this.m_hMoreTextGlyphString);
		SGGlyphString.ReleaseInstances(this.m_hTextOptions, true);
	}

	// Token: 0x060013CB RID: 5067 RVA: 0x000A55C8 File Offset: 0x000A37C8
	private void UpdateParentMatrix()
	{
		this.m_mParentMatrix = base.transform.localToWorldMatrix;
		int scale = this.GetScale();
		this.m_mParentMatrix *= Matrix4x4.Scale(new Vector3((float)scale, (float)scale, 1f));
	}

	// Token: 0x060013CC RID: 5068 RVA: 0x000A5614 File Offset: 0x000A3814
	public int GetScale()
	{
		int gameview_RENDER_HEIGHT = SGFW.DeviceSpecific.GAMEVIEW_RENDER_HEIGHT;
		return Mathf.Max(1, Mathf.FloorToInt((float)gameview_RENDER_HEIGHT / 180f));
	}

	// Token: 0x060013CD RID: 5069 RVA: 0x000A5640 File Offset: 0x000A3840
	public bool IsPrintSkipAvailable(float fPrintTime)
	{
		fPrintTime -= this.m_hAdventureGameLogic.GetPrintDelay();
		if (this.m_hDescriptionTextGlyphString != null && this.m_hDescriptionTextGlyphString.IsPauseCharacter(-1))
		{
			fPrintTime -= this.config.perCharacterPauseTime;
		}
		return this.m_hCharacterPrintTiming.Count > 0 && fPrintTime < this.m_fTotalPrintTime;
	}

	// Token: 0x060013CE RID: 5070 RVA: 0x000A569C File Offset: 0x000A389C
	public bool IsPrintSkipApplicable(float fPrintTime)
	{
		fPrintTime -= this.m_hAdventureGameLogic.GetPrintDelay();
		if (this.m_hDescriptionTextGlyphString != null && this.m_hDescriptionTextGlyphString.IsPauseCharacter(-1))
		{
			fPrintTime -= this.config.perCharacterPauseTime;
		}
		return this.m_hCharacterPrintTiming.Count > 0 && fPrintTime < this.m_fTotalPrintTime && fPrintTime > 0f;
	}

	// Token: 0x060013CF RID: 5071 RVA: 0x000A5700 File Offset: 0x000A3900
	private void RecalulcateDescriptionPrintTiming()
	{
		this.m_hCharacterPrintTiming.Clear();
		this.m_fTotalPrintTime = 0f;
		if (this.m_hDescriptionTextGlyphString != null)
		{
			float num = -1f;
			if (this.m_hAdventureGameLogic.GetActiveScenario().useTextPrinting)
			{
				AdventureGameLogic.State state = this.m_hAdventureGameLogic.GetState();
				if (state == AdventureGameLogic.State.SceneIntro || state == AdventureGameLogic.State.ShowHotSpotInspectText || state == AdventureGameLogic.State.ScenarioIntro)
				{
					num = this.config.perCharacterPrintTime;
				}
				else if (state == AdventureGameLogic.State.OverviewInspect)
				{
					num = this.config.hoverPerCharacterPrintTime;
				}
			}
			if (num > 1E-05f)
			{
				int i = 0;
				int numCharacters = this.m_hDescriptionTextGlyphString.GetNumCharacters();
				while (i < numCharacters)
				{
					this.m_hCharacterPrintTiming.Add(this.m_fTotalPrintTime);
					if (this.m_hDescriptionTextGlyphString.IsPauseCharacter(i))
					{
						this.m_fTotalPrintTime += this.config.perCharacterPauseTime;
					}
					SGGlyphMesh glyphMeshFromCharacterIndex = this.m_hDescriptionTextGlyphString.GetGlyphMeshFromCharacterIndex(i);
					if (glyphMeshFromCharacterIndex != null && glyphMeshFromCharacterIndex.m_hGlyph.m_character == '.')
					{
						this.m_fTotalPrintTime += this.config.perCharacterPeriodPauseTime;
					}
					this.m_fTotalPrintTime += num;
					i++;
				}
				this.m_hCharacterPrintTiming.Add(this.m_fTotalPrintTime);
			}
		}
	}

	// Token: 0x060013D0 RID: 5072 RVA: 0x000A5834 File Offset: 0x000A3A34
	private void GetDescriptionDrawRange(out int nStartCharacterIndex, out int nEndCharacterIndex)
	{
		nStartCharacterIndex = (nEndCharacterIndex = -1);
		if (string.IsNullOrEmpty(this.m_sDescriptionText) || this.m_hCharacterPrintTiming.Count == 0)
		{
			return;
		}
		int num = (nEndCharacterIndex = this.m_hAdventureGameLogic.GetLastPrintedIndex());
		int num2 = this.m_hCharacterPrintTiming.Count - 1;
		if (num == num2)
		{
			return;
		}
		float num3 = this.m_hAdventureGameLogic.GetPrintTime() - this.m_hAdventureGameLogic.GetPrintDelay();
		if (this.m_hDescriptionTextGlyphString.IsPauseCharacter(-1))
		{
			num3 -= this.config.perCharacterPauseTime;
		}
		if (num3 < 0f)
		{
			nStartCharacterIndex = 0;
			nEndCharacterIndex = -1;
			return;
		}
		int num4 = -1;
		nStartCharacterIndex = 0;
		int num5 = num + 1;
		while (num5 <= num2 && this.m_hCharacterPrintTiming[num5] < num3)
		{
			SGGlyphMesh glyphMeshFromCharacterIndex = this.m_hDescriptionTextGlyphString.GetGlyphMeshFromCharacterIndex(num5);
			if (glyphMeshFromCharacterIndex != null && glyphMeshFromCharacterIndex.m_hGlyph.m_character == '.' && this.config.onPrintPeriodAudio != null)
			{
				num4 = 1;
			}
			if (num4 < 0)
			{
				num4 = 0;
			}
			nEndCharacterIndex = num5;
			this.m_hAdventureGameLogic.SetLastPrintedIndex(num5);
			num5++;
		}
		if (this.m_hAdventureGameLogic.GetState() != AdventureGameLogic.State.OverviewInspect)
		{
			if (num4 == 0)
			{
				SGScriptAudio.PlayOnce(this.config.onPrintCharacterAudio, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				return;
			}
			if (num4 != 1)
			{
				return;
			}
			SGScriptAudio.PlayOnce(this.config.onPrintPeriodAudio, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
		}
	}

	// Token: 0x060013D1 RID: 5073 RVA: 0x000A59BC File Offset: 0x000A3BBC
	public int GetAnimationFrameIndex()
	{
		return this.m_nAnimatonFrameIndex;
	}

	// Token: 0x060013D2 RID: 5074 RVA: 0x000A59C4 File Offset: 0x000A3BC4
	protected override void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		this.m_hRenderQueue.Clear();
		if (this.m_hAdventureGameLogic == null || this.config.commonMaterial == null)
		{
			return;
		}
		this.UpdateParentMatrix();
		this.RefreshText();
		this.m_nAnimatonFrameIndex = 0;
		if (this.config.animationFrameRate > 0)
		{
			this.m_nAnimatonFrameIndex = Mathf.FloorToInt(Mathf.Floor(this.m_hAdventureGameLogic.GetTime() * (float)this.config.animationFrameRate));
		}
		this.m_hActiveCommandBuffer = hCommandBuffer;
		if (this.m_hAdventureGameLogic.ShowSceneGraphics())
		{
			if (this.m_hActiveScene != null)
			{
				if (this.config.imageFrame != null)
				{
					this.DrawSceneFrame(this.config.imageFrame);
				}
				Texture2D sceneImage = this.m_hAdventureGameLogic.GetSceneImage(this.m_nAnimatonFrameIndex);
				if (sceneImage != null)
				{
					this.DrawSceneImage(sceneImage);
				}
			}
			int i = 0;
			int activeSceneHotSpotCount = this.m_hAdventureGameLogic.GetActiveSceneHotSpotCount();
			while (i < activeSceneHotSpotCount)
			{
				AdventureGameHotSpot activeSceneHotSpot = this.m_hAdventureGameLogic.GetActiveSceneHotSpot(i);
				AdventureGameHotSpot.State state;
				if (this.m_hAdventureGameLogic.GetActiveHotSpotState(activeSceneHotSpot, out state))
				{
					this.DrawHotSpot(activeSceneHotSpot, state);
				}
				i++;
			}
		}
		this.m_hAdventureGameLogic.QueueRenderItems(this);
		this.m_hRenderQueue.Flush(this.m_hActiveCommandBuffer, this.config, ref this.m_mParentMatrix, this.m_fBaseAlpha * this.m_fAlphaScaler + this.m_fAdditiveAlpha);
		AdventureGameLogic.State state2 = this.m_hAdventureGameLogic.GetState();
		if (state2 != AdventureGameLogic.State.ScenarioIntro && state2 != AdventureGameLogic.State.ConfirmExit && state2 != AdventureGameLogic.State.LogicControlOptionSelect)
		{
			this.DrawHotSpot(this.config.quitButton);
		}
		if (this.m_hAdventureGameLogic.IsInSubScene() && state2 != AdventureGameLogic.State.ConfirmExit && state2 != AdventureGameLogic.State.LogicControlOptionSelect)
		{
			this.DrawHotSpot(this.config.returnButton);
		}
		if (!this.config.useMoreTextCharacter && this.m_hAdventureGameLogic.ShowMoreTextInfo())
		{
			this.DrawHotSpot(this.config.moreTextSprite);
		}
		int num = -1;
		if (this.m_hDescriptionTextGlyphString != null)
		{
			int num2;
			this.GetDescriptionDrawRange(out num, out num2);
			this.m_hDescriptionTextGlyphString.DrawInCommandBuffer(this.m_hActiveCommandBuffer, num, num2);
		}
		if (num != -1 || !this.m_bMoreTextCharacterPositionSetup)
		{
			this.m_hAdventureGameLogic.ResetBlinkTime();
		}
		if (num == -1 && this.m_hAdventureGameLogic.ShowMoreTextInfo() && this.config.useMoreTextCharacter && this.m_hMoreTextGlyphString != null)
		{
			int selectedOptionIndex = this.m_hAdventureGameLogic.GetSelectedOptionIndex();
			int j = 0;
			int count = this.m_hTextOptions.Count;
			while (j < count)
			{
				SGGlyphString sgglyphString = this.m_hTextOptions[j];
				if (sgglyphString != null)
				{
					TextPreset textPreset = sgglyphString.GetTextPreset();
					if (j == selectedOptionIndex)
					{
						sgglyphString.SetTextPresetAlphaMode(SGGlyphString.TextPresetAlphaMode.UseSelected);
						sgglyphString.SetEmissiveColors(textPreset.selectedColorEmissive, textPreset.selectedColorEmissive2);
					}
					else
					{
						sgglyphString.SetTextPresetAlphaMode(SGGlyphString.TextPresetAlphaMode.UseUnselected);
						sgglyphString.SetEmissiveColors(textPreset.unselectedColorEmissive, textPreset.unselectedColorEmissive2);
					}
					sgglyphString.DrawInCommandBuffer(this.m_hActiveCommandBuffer, -1, -1);
				}
				j++;
			}
			bool flag = true;
			float num3;
			if (SGHelpers.Jitter.GetCyclicDataFromFrequency(this.m_hAdventureGameLogic.GetBlinkTime(), this.config.moreTextCharacterBlinkFrequency, out num3))
			{
				flag = (int)num3 % 2 == 0;
			}
			if (flag && this.m_bMoreTextCharacterPositionSetup)
			{
				this.m_hMoreTextGlyphString.DrawInCommandBuffer(this.m_hActiveCommandBuffer, -1, -1);
			}
		}
		float cursorAlpha = this.m_hAdventureGameLogic.GetCursorAlpha();
		if (cursorAlpha > 0f && this.config.cursorSprite.IsValid())
		{
			Texture texture;
			Vector4 vector;
			this.config.cursorSprite.GetRenderValues(out texture, out vector);
			MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			shared.SetTexture(SGShaderParam.MainTex, texture);
			shared.SetVector(SGShaderParam.MainTex_ST, vector);
			shared.SetFloat(SGShaderParam.AlphaScaler, this.m_fBaseAlpha * this.m_fAlphaScaler * cursorAlpha + this.m_fAdditiveAlpha);
			float cursorHighlightLerp = this.m_hAdventureGameLogic.GetCursorHighlightLerp();
			Color color = Color.LerpUnclamped(this.config.cursorNormalEmissive, this.config.cursorHoverEmissive, cursorHighlightLerp);
			Color color2 = Color.LerpUnclamped(this.config.cursorNormalEmissive2, this.config.cursorHoverEmissive2, cursorHighlightLerp);
			shared.SetColor(SGShaderParam.EmissiveColor, color);
			shared.SetColor(SGShaderParam.EmissiveColor2, color2);
			float num4;
			float num5;
			this.config.cursorSprite.GetSize(out num4, out num5);
			SGAlignment sgalignment = SGAlignment.HLeft | SGAlignment.VTop;
			Vector2 vector2 = this.m_vCursorPos - this.config.cursorHotSpot;
			Matrix4x4 matrix4x;
			UIElement_AdventureGame.UIElementPositionHelpers.GetCanvasImageMatrix(sgalignment, (float)this.config.nativeWidth, 180f, vector2.x, vector2.y, num4, num5, out matrix4x);
			UIElement.DrawPropertyBlockWithImageMesh(this.m_hActiveCommandBuffer, this.m_mParentMatrix * matrix4x, this.config.commonMaterial, shared);
		}
		this.m_hEffectHandler.DrawRunnersInCommandBuffer(ref this.m_mParentMatrix, hCommandBuffer, true);
		this.m_hActiveCommandBuffer = null;
	}

	// Token: 0x060013D3 RID: 5075 RVA: 0x000A5E98 File Offset: 0x000A4098
	private void DrawSceneFrame(Texture2D hSceneImage)
	{
		MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
		shared.SetTexture(SGShaderParam.MainTex, hSceneImage);
		shared.SetFloat(SGShaderParam.AlphaScaler, this.m_fBaseAlpha * this.m_fAlphaScaler + this.m_fAdditiveAlpha);
		shared.SetColor(SGShaderParam.EmissiveColor, this.config.imageEmissive);
		shared.SetColor(SGShaderParam.EmissiveColor2, this.config.imageEmissive2);
		Matrix4x4 matrix4x;
		UIElement_AdventureGame.UIElementPositionHelpers.GetCanvasImageMatrix(SGAlignmentHelper.GetAlignment(this.config.imageAlignH, this.config.imageAlignV), (float)this.config.nativeWidth, 180f, (float)(this.config.imageOffsetX - 1), (float)(this.config.imageOffsetY - 1), (float)(this.config.imageWidth + 2), (float)(this.config.imageHeight + 2), out matrix4x);
		UIElement.DrawPropertyBlockWithImageMesh(this.m_hActiveCommandBuffer, this.m_mParentMatrix * matrix4x, this.config.commonMaterial, shared);
	}

	// Token: 0x060013D4 RID: 5076 RVA: 0x000A5F90 File Offset: 0x000A4190
	private void DrawSceneImage(Texture2D hSceneImage)
	{
		MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
		shared.SetTexture(SGShaderParam.MainTex, hSceneImage);
		shared.SetFloat(SGShaderParam.AlphaScaler, this.m_fBaseAlpha * this.m_fAlphaScaler + this.m_fAdditiveAlpha);
		shared.SetColor(SGShaderParam.EmissiveColor, this.config.imageEmissive);
		shared.SetColor(SGShaderParam.EmissiveColor2, this.config.imageEmissive2);
		Matrix4x4 matrix4x;
		UIElement_AdventureGame.UIElementPositionHelpers.GetCanvasImageMatrix(SGAlignmentHelper.GetAlignment(this.config.imageAlignH, this.config.imageAlignV), (float)this.config.nativeWidth, 180f, (float)this.config.imageOffsetX, (float)this.config.imageOffsetY, (float)this.config.imageWidth, (float)this.config.imageHeight, out matrix4x);
		UIElement.DrawPropertyBlockWithImageMesh(this.m_hActiveCommandBuffer, this.m_mParentMatrix * matrix4x, this.config.commonMaterial, shared);
	}

	// Token: 0x060013D5 RID: 5077 RVA: 0x000A6080 File Offset: 0x000A4280
	public Vector3 GetImageCenterPos()
	{
		Vector3 zero = Vector3.zero;
		UIElement_AdventureGame.UIElementPositionHelpers.CalculateCanvasImageRenderPosition(SGAlignmentHelper.GetAlignment(this.config.imageAlignH, this.config.imageAlignV), (float)this.config.nativeWidth, 180f, (float)this.config.imageOffsetX, (float)this.config.imageOffsetY, (float)this.config.imageWidth, (float)this.config.imageHeight, out zero.x, out zero.y);
		return zero;
	}

	// Token: 0x060013D6 RID: 5078 RVA: 0x000A6104 File Offset: 0x000A4304
	private void DrawHotSpot(AdventureGameConfig.Hotspot hHotSpot)
	{
		if (hHotSpot.sprite.IsValid())
		{
			Vector4 vector = Vector4.zero;
			if (hHotSpot.spriteIsAnimated)
			{
				int num = hHotSpot.sprite.spriteIndex + Mathf.RoundToInt(Time.timeSinceLevelLoad / 10f);
				num %= hHotSpot.sprite.spriteSheet.GetNumSprites();
				vector = hHotSpot.sprite.spriteSheet.GetUVTransform(num);
			}
			else
			{
				Texture texture;
				hHotSpot.sprite.GetRenderValues(out texture, out vector);
			}
			MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			shared.SetTexture(SGShaderParam.MainTex, hHotSpot.sprite.spriteSheet.spriteAtlas);
			shared.SetVector(SGShaderParam.MainTex_ST, vector);
			shared.SetFloat(SGShaderParam.AlphaScaler, this.m_fBaseAlpha * this.m_fAlphaScaler + this.m_fAdditiveAlpha);
			shared.SetColor(SGShaderParam.EmissiveColor, this.config.imageEmissive);
			shared.SetColor(SGShaderParam.EmissiveColor2, this.config.imageEmissive2);
			float num2;
			float num3;
			hHotSpot.sprite.GetSize(out num2, out num3);
			Matrix4x4 matrix4x;
			UIElement_AdventureGame.UIElementPositionHelpers.GetCanvasImageMatrix(SGAlignmentHelper.GetAlignment(hHotSpot.alignH, hHotSpot.alignV), (float)this.config.nativeWidth, 180f, (float)hHotSpot.offsetX, (float)hHotSpot.offsetY, num2, num3, out matrix4x);
			UIElement.DrawPropertyBlockWithImageMesh(this.m_hActiveCommandBuffer, this.m_mParentMatrix * matrix4x, this.config.commonMaterial, shared);
		}
	}

	// Token: 0x060013D7 RID: 5079 RVA: 0x000A626A File Offset: 0x000A446A
	public Matrix4x4 GetHotSpotLocalTransform(AdventureGameHotSpot hHotSpot)
	{
		return Matrix4x4.TRS(this.m_hActiveScene.transform.InverseTransformPoint(hHotSpot.transform.position), Quaternion.identity, new Vector3(1f, 1f, 1f));
	}

	// Token: 0x060013D8 RID: 5080 RVA: 0x000A62A8 File Offset: 0x000A44A8
	public UIElement_AdventureGame.RenderItem QueueRenderTextureAtHotSpot(AdventureGameHotSpot hHotSpot, Texture2D hTexture, int nLayer, AdventureGameRenderMode nTextureFlip)
	{
		Vector3 vector = this.m_hActiveScene.transform.InverseTransformPoint(hHotSpot.transform.position);
		return this.m_hRenderQueue.QueueItem(nLayer, vector, hTexture, nTextureFlip);
	}

	// Token: 0x060013D9 RID: 5081 RVA: 0x000A62E1 File Offset: 0x000A44E1
	public UIElement_AdventureGame.RenderItem QueueRenderTexture(Vector3 vLocalPos, Texture2D hTexture, int nLayer, AdventureGameRenderMode nTextureFlip)
	{
		return this.m_hRenderQueue.QueueItem(nLayer, vLocalPos, hTexture, nTextureFlip);
	}

	// Token: 0x060013DA RID: 5082 RVA: 0x000A62F3 File Offset: 0x000A44F3
	public UIElement_AdventureGame.RenderItem QueueRenderTexture(Vector3 vLocalPos, Texture2D hTexture, int nLayer, AdventureGameRenderMode nTextureFlip, Rect customRect)
	{
		return this.m_hRenderQueue.QueueItem(nLayer, vLocalPos, hTexture, nTextureFlip, customRect);
	}

	// Token: 0x060013DB RID: 5083 RVA: 0x000A6307 File Offset: 0x000A4507
	public UIElement_AdventureGame.RenderItem QueueRenderText(SGGlyphString hGlyphString, int nLayer)
	{
		return this.m_hRenderQueue.QueueItem(nLayer, hGlyphString);
	}

	// Token: 0x060013DC RID: 5084 RVA: 0x000A6318 File Offset: 0x000A4518
	private void DrawHotSpot(AdventureGameHotSpot hHotSpot, AdventureGameHotSpot.State hHotSpotState)
	{
		List<Texture2D> list = (hHotSpotState.OverrideImages() ? hHotSpotState.images : hHotSpot.defaultState.images);
		Texture2D texture2D;
		if (list.Count > 0 && AdventureGameHotSpot.GetImageFromIndex(this.m_nAnimatonFrameIndex, list, out texture2D))
		{
			this.QueueRenderTextureAtHotSpot(hHotSpot, texture2D, hHotSpot.renderLayer, AdventureGameRenderMode.None);
		}
	}

	// Token: 0x04001822 RID: 6178
	public AdventureGameConfig config;

	// Token: 0x04001823 RID: 6179
	private bool useDynamicTextScaling;

	// Token: 0x04001824 RID: 6180
	public static readonly int AdventureGameMaskActive = Shader.PropertyToID("_AdventureGameMaskActive");

	// Token: 0x04001825 RID: 6181
	private string m_sDescriptionText = string.Empty;

	// Token: 0x04001826 RID: 6182
	private SGGlyphString m_hDescriptionTextGlyphString;

	// Token: 0x04001827 RID: 6183
	private SGGlyphString m_hMoreTextGlyphString;

	// Token: 0x04001828 RID: 6184
	private CommandBuffer m_hActiveCommandBuffer;

	// Token: 0x04001829 RID: 6185
	private Matrix4x4 m_mParentMatrix = Matrix4x4.identity;

	// Token: 0x0400182A RID: 6186
	private AdventureGameLogic m_hAdventureGameLogic;

	// Token: 0x0400182B RID: 6187
	private AdventureGameScene m_hActiveScene;

	// Token: 0x0400182C RID: 6188
	private SGGameEffectHandler m_hEffectHandler;

	// Token: 0x0400182D RID: 6189
	private const SGGlyphCache.FontScaling m_nFontScaling = (SGGlyphCache.FontScaling)517;

	// Token: 0x0400182E RID: 6190
	private float m_fTotalPrintTime;

	// Token: 0x0400182F RID: 6191
	private List<float> m_hCharacterPrintTiming = new List<float>(256);

	// Token: 0x04001830 RID: 6192
	private UIElement_AdventureGame.RenderItemQueue m_hRenderQueue = new UIElement_AdventureGame.RenderItemQueue();

	// Token: 0x04001831 RID: 6193
	private Vector2 m_vCursorPos = Vector2.zero;

	// Token: 0x04001832 RID: 6194
	private int m_nAnimatonFrameIndex;

	// Token: 0x04001833 RID: 6195
	private bool m_bMoreTextCharacterPositionSetup;

	// Token: 0x04001834 RID: 6196
	private List<SGGlyphString> m_hTextOptions = new List<SGGlyphString>(16);

	// Token: 0x0200043F RID: 1087
	public class RenderItem
	{
		// Token: 0x04002AED RID: 10989
		public int m_nLayer;

		// Token: 0x04002AEE RID: 10990
		public int m_nInternalOrder;

		// Token: 0x04002AEF RID: 10991
		public Material m_hMaterial;

		// Token: 0x04002AF0 RID: 10992
		public SGGlyphString m_hGlyphString;

		// Token: 0x04002AF1 RID: 10993
		public Texture2D m_hTexture;

		// Token: 0x04002AF2 RID: 10994
		public Vector3 m_vLocalPosition;

		// Token: 0x04002AF3 RID: 10995
		public Rect m_customRect;

		// Token: 0x04002AF4 RID: 10996
		public AdventureGameRenderMode m_nRenderMode;
	}

	// Token: 0x02000440 RID: 1088
	private class RenderItemQueue
	{
		// Token: 0x06001FBB RID: 8123 RVA: 0x000F5C38 File Offset: 0x000F3E38
		public static int CompareRenderItemFunc(UIElement_AdventureGame.RenderItem a, UIElement_AdventureGame.RenderItem b)
		{
			if (a.m_nLayer < b.m_nLayer)
			{
				return -1;
			}
			if (a.m_nLayer > b.m_nLayer)
			{
				return 1;
			}
			if (a.m_nInternalOrder < b.m_nInternalOrder)
			{
				return -1;
			}
			if (a.m_nInternalOrder > b.m_nInternalOrder)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001FBC RID: 8124 RVA: 0x000F5C88 File Offset: 0x000F3E88
		public void Clear()
		{
			for (int i = 0; i < this.m_nCount; i++)
			{
				this.m_hItems[i].m_hTexture = null;
				this.m_hItems[i].m_hMaterial = null;
				this.m_hItems[i].m_hGlyphString = null;
			}
			this.m_nCount = 0;
			this.m_hItems.Clear();
		}

		// Token: 0x06001FBD RID: 8125 RVA: 0x000F5CF0 File Offset: 0x000F3EF0
		private UIElement_AdventureGame.RenderItem AddItemToQueue(int nLayer)
		{
			if (this.m_nCount == this.m_hItemPool.Count - 1)
			{
				this.m_hItemPool.Add(new UIElement_AdventureGame.RenderItem());
				this.m_hItemPool.Add(new UIElement_AdventureGame.RenderItem());
				this.m_hItemPool.Add(new UIElement_AdventureGame.RenderItem());
				this.m_hItemPool.Add(new UIElement_AdventureGame.RenderItem());
			}
			List<UIElement_AdventureGame.RenderItem> hItemPool = this.m_hItemPool;
			int nCount = this.m_nCount;
			this.m_nCount = nCount + 1;
			UIElement_AdventureGame.RenderItem renderItem = hItemPool[nCount];
			this.m_hItems.Add(renderItem);
			renderItem.m_nLayer = nLayer;
			renderItem.m_nInternalOrder = this.m_nCount;
			renderItem.m_customRect.size = Vector2.zero;
			return renderItem;
		}

		// Token: 0x06001FBE RID: 8126 RVA: 0x000F5D9F File Offset: 0x000F3F9F
		public UIElement_AdventureGame.RenderItem QueueItem(int nLayer, Vector3 vPosition, Texture2D hTexture, AdventureGameRenderMode nTextureFlip)
		{
			UIElement_AdventureGame.RenderItem renderItem = this.AddItemToQueue(nLayer);
			renderItem.m_vLocalPosition = vPosition;
			renderItem.m_hTexture = hTexture;
			renderItem.m_nRenderMode = nTextureFlip;
			return renderItem;
		}

		// Token: 0x06001FBF RID: 8127 RVA: 0x000F5DBE File Offset: 0x000F3FBE
		public UIElement_AdventureGame.RenderItem QueueItem(int nLayer, Vector3 vPosition, Texture2D hTexture, AdventureGameRenderMode nTextureFlip, Rect customRect)
		{
			UIElement_AdventureGame.RenderItem renderItem = this.AddItemToQueue(nLayer);
			renderItem.m_vLocalPosition = vPosition;
			renderItem.m_hTexture = hTexture;
			renderItem.m_nRenderMode = nTextureFlip;
			renderItem.m_customRect = customRect;
			return renderItem;
		}

		// Token: 0x06001FC0 RID: 8128 RVA: 0x000F5DE5 File Offset: 0x000F3FE5
		public UIElement_AdventureGame.RenderItem QueueItem(int nLayer, SGGlyphString hGlyphString)
		{
			UIElement_AdventureGame.RenderItem renderItem = this.AddItemToQueue(nLayer);
			renderItem.m_hGlyphString = hGlyphString;
			return renderItem;
		}

		// Token: 0x06001FC1 RID: 8129 RVA: 0x000F5DF5 File Offset: 0x000F3FF5
		public void SetFogRect(Rect rect)
		{
			this.m_fogRect = rect;
		}

		// Token: 0x06001FC2 RID: 8130 RVA: 0x000F5E00 File Offset: 0x000F4000
		public void Flush(CommandBuffer hCommandBuffer, AdventureGameConfig hConfig, ref Matrix4x4 mParentMatrix, float fAlpha)
		{
			if (this.m_nCount == 0)
			{
				return;
			}
			this.m_hItems.Sort(UIElement_AdventureGame.RenderItemQueue.l_hItemComparison);
			Vector4 vector = new Vector4(1f, 1f, 0f, 0f);
			MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			shared.SetFloat(SGShaderParam.AlphaScaler, fAlpha);
			shared.SetVector(SGShaderParam.MainTex_ST, vector);
			shared.SetColor(SGShaderParam.EmissiveColor, hConfig.imageEmissive);
			shared.SetColor(SGShaderParam.EmissiveColor2, hConfig.imageEmissive2);
			shared.SetFloat(UIElement_AdventureGame.AdventureGameMaskActive, 3000f);
			bool flag = false;
			Mesh imageMesh = SGHelpers.Rendering.Meshes.GetImageMesh();
			AdventureGameRenderMode adventureGameRenderMode = AdventureGameRenderMode.None;
			for (int i = 0; i < this.m_nCount; i++)
			{
				UIElement_AdventureGame.RenderItem renderItem = this.m_hItems[i];
				if (renderItem.m_hGlyphString != null)
				{
					renderItem.m_hGlyphString.DrawInCommandBuffer(hCommandBuffer, -1, -1);
					renderItem.m_hGlyphString = null;
				}
				else
				{
					Vector3 zero = Vector3.zero;
					Vector3 vector2 = new Vector3((float)renderItem.m_hTexture.width, (float)renderItem.m_hTexture.height, 1f);
					shared.SetTexture(SGShaderParam.MainTex, renderItem.m_hTexture);
					if (renderItem.m_nRenderMode != adventureGameRenderMode || renderItem.m_customRect.width != 0f || flag)
					{
						flag = renderItem.m_customRect.width != 0f;
						adventureGameRenderMode = renderItem.m_nRenderMode;
						Vector4 vector3 = vector;
						if ((adventureGameRenderMode & AdventureGameRenderMode.UseFog) != AdventureGameRenderMode.None)
						{
							shared.SetVector("_AdventureFogData", new Vector4(this.m_fogRect.x, this.m_fogRect.y, this.m_fogRect.xMax, this.m_fogRect.yMax));
						}
						else
						{
							shared.SetVector("_AdventureFogData", Vector4.zero);
						}
						if (flag)
						{
							float x = vector2.x;
							float y = vector2.y;
							vector2.x = renderItem.m_customRect.width;
							vector2.y = renderItem.m_customRect.height;
							if ((adventureGameRenderMode & AdventureGameRenderMode.FlipX) != AdventureGameRenderMode.None)
							{
								vector3.x = -1f;
								vector3.z = (renderItem.m_customRect.x + renderItem.m_customRect.width) / x;
								zero.x = -renderItem.m_customRect.x + x / 2f - renderItem.m_customRect.width / 2f + 1f;
							}
							else
							{
								vector3.z = renderItem.m_customRect.x / x;
								zero.x = renderItem.m_customRect.x - (x / 2f - renderItem.m_customRect.width / 2f + 1f);
							}
							vector3.w = renderItem.m_customRect.y / y;
							vector3.x *= renderItem.m_customRect.width / x;
							vector3.y *= renderItem.m_customRect.height / y;
						}
						else
						{
							if ((adventureGameRenderMode & AdventureGameRenderMode.FlipX) != AdventureGameRenderMode.None)
							{
								vector3.x = -1f;
								vector3.z = 1f;
							}
							if ((adventureGameRenderMode & AdventureGameRenderMode.FlipY) != AdventureGameRenderMode.None)
							{
								vector3.y = -1f;
								vector3.w = 1f;
							}
						}
						shared.SetVector(SGShaderParam.MainTex_ST, vector3);
					}
					if ((adventureGameRenderMode & AdventureGameRenderMode.FillImageArea) != AdventureGameRenderMode.None)
					{
						vector2.x = 200f;
						vector2.y = 100f;
					}
					Matrix4x4 matrix4x = Matrix4x4.TRS(renderItem.m_vLocalPosition + zero, Quaternion.identity, vector2);
					hCommandBuffer.DrawMesh(imageMesh, mParentMatrix * matrix4x, (renderItem.m_hMaterial != null) ? renderItem.m_hMaterial : hConfig.commonMaterial, 0, 0, shared);
					renderItem.m_hTexture = null;
					renderItem.m_hMaterial = null;
				}
			}
			this.m_nCount = 0;
			this.m_hItems.Clear();
		}

		// Token: 0x04002AF5 RID: 10997
		private static Comparison<UIElement_AdventureGame.RenderItem> l_hItemComparison = new Comparison<UIElement_AdventureGame.RenderItem>(UIElement_AdventureGame.RenderItemQueue.CompareRenderItemFunc);

		// Token: 0x04002AF6 RID: 10998
		private List<UIElement_AdventureGame.RenderItem> m_hItemPool = new List<UIElement_AdventureGame.RenderItem>(SGHelpers.AllocateArrayWithInstances<UIElement_AdventureGame.RenderItem>(128));

		// Token: 0x04002AF7 RID: 10999
		private List<UIElement_AdventureGame.RenderItem> m_hItems = new List<UIElement_AdventureGame.RenderItem>(128);

		// Token: 0x04002AF8 RID: 11000
		private int m_nCount;

		// Token: 0x04002AF9 RID: 11001
		private Rect m_fogRect = new Rect(0f, 0f, 0f, 0f);
	}

	// Token: 0x02000441 RID: 1089
	public static class UIElementPositionHelpers
	{
		// Token: 0x06001FC5 RID: 8133 RVA: 0x000F6258 File Offset: 0x000F4458
		public static void CalculateCanvasImagePosition(SGAlignment hAlignment, float fCanvasWidth, float fCanvasHeight, float fOffsetX, float fOffsetY, float fWidth, float fHeight, out float fCanvasCenterPositionX, out float fCanvasCenterPositionY)
		{
			UIElement_AdventureGame.UIElementPositionHelpers.CalculateCanvasImageRenderPosition(hAlignment, fCanvasWidth, fCanvasHeight, fOffsetX, fOffsetY, fWidth, fHeight, out fCanvasCenterPositionX, out fCanvasCenterPositionY);
			fCanvasCenterPositionX += fCanvasWidth / 2f;
			fCanvasCenterPositionY += fCanvasHeight / 2f;
			fCanvasCenterPositionY = fCanvasHeight - fCanvasCenterPositionY;
		}

		// Token: 0x06001FC6 RID: 8134 RVA: 0x000F629C File Offset: 0x000F449C
		public static void CalculateCanvasImageRenderPosition(SGAlignment hAlignment, float fCanvasWidth, float fCanvasHeight, float fOffsetX, float fOffsetY, float fWidth, float fHeight, out float fRenderPosX, out float fRenderPosY)
		{
			fRenderPosX = fOffsetX;
			fRenderPosY = fOffsetX;
			if ((hAlignment & SGAlignment.HLeft) != SGAlignment.Invalid)
			{
				fRenderPosX = -fCanvasWidth / 2f + fWidth / 2f;
				fRenderPosX += fOffsetX;
			}
			else if ((hAlignment & SGAlignment.HRight) != SGAlignment.Invalid)
			{
				fRenderPosX = fCanvasWidth / 2f + -fWidth / 2f;
				fRenderPosX -= fOffsetX;
			}
			if ((hAlignment & SGAlignment.VTop) != SGAlignment.Invalid)
			{
				fRenderPosY = fCanvasHeight / 2f + -fHeight / 2f;
				fRenderPosY -= fOffsetY;
				return;
			}
			if ((hAlignment & SGAlignment.VBottom) != SGAlignment.Invalid)
			{
				fRenderPosY = -fCanvasHeight / 2f + fHeight / 2f;
				fRenderPosY += fOffsetY;
			}
		}

		// Token: 0x06001FC7 RID: 8135 RVA: 0x000F633C File Offset: 0x000F453C
		public static void GetCanvasImageMatrix(SGAlignment hAlignment, float fCanvasWidth, float fCanvasHeight, float fOffsetX, float fOffsetY, float fWidth, float fHeight, out Matrix4x4 mMatrix)
		{
			float num;
			float num2;
			UIElement_AdventureGame.UIElementPositionHelpers.CalculateCanvasImageRenderPosition(hAlignment, fCanvasWidth, fCanvasHeight, fOffsetX, fOffsetY, fWidth, fHeight, out num, out num2);
			mMatrix = Matrix4x4.TRS(new Vector3(num, num2, 0f), Quaternion.identity, new Vector3(fWidth, fHeight, 1f));
		}

		// Token: 0x06001FC8 RID: 8136 RVA: 0x000F6388 File Offset: 0x000F4588
		public static Matrix4x4 GetCanvasImageMatrix(SGAlignment hAlignment, float fCanvasWidth, float fCanvasHeight, float fOffsetX, float fOffsetY, float fWidth, float fHeight)
		{
			float num;
			float num2;
			UIElement_AdventureGame.UIElementPositionHelpers.CalculateCanvasImageRenderPosition(hAlignment, fCanvasWidth, fCanvasHeight, fOffsetX, fOffsetY, fWidth, fHeight, out num, out num2);
			return Matrix4x4.TRS(new Vector3(num, num2, 0f), Quaternion.identity, new Vector3(fWidth, fHeight, 1f));
		}
	}
}
