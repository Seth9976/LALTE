using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200018B RID: 395
public class UIElement_ContemplateMain : UIElement
{
	// Token: 0x060013F4 RID: 5108 RVA: 0x000A7B4D File Offset: 0x000A5D4D
	private ContemplateConfig GetConfig()
	{
		return this.contemplateConfig;
	}

	// Token: 0x060013F5 RID: 5109 RVA: 0x000A7B55 File Offset: 0x000A5D55
	public void SetContemplateLogic(ContemplateLogic hContemplateLogic)
	{
		this.m_hContemplateLogic = hContemplateLogic;
		if (this.m_hContemplateLogic != null)
		{
			this.m_hContemplateLogic.SetMainUIInstance(this);
		}
	}

	// Token: 0x060013F6 RID: 5110 RVA: 0x000A7B78 File Offset: 0x000A5D78
	private static bool GetSpriteFromSheet(SGSpriteSheet hSpriteSheet, int nSpriteIndex, out Texture2D hCurrentSpriteAtlas, out Vector2 vSpriteSize, out Vector4 vTextureTransform)
	{
		if (hSpriteSheet == null)
		{
			hCurrentSpriteAtlas = null;
			vSpriteSize = Vector2.zero;
			vTextureTransform = new Vector4(1f, 1f, 0f, 0f);
			return false;
		}
		hCurrentSpriteAtlas = hSpriteSheet.spriteAtlas;
		vSpriteSize = new Vector2((float)hSpriteSheet.spriteWidth, (float)hSpriteSheet.spriteHeight);
		vTextureTransform = hSpriteSheet.GetUVTransform(nSpriteIndex);
		return true;
	}

	// Token: 0x060013F7 RID: 5111 RVA: 0x000A7BF0 File Offset: 0x000A5DF0
	private bool GetStatusInfo(ContemplateConfig.StatusInfo hStatusInfo, List<string> hStatusStrings, out Texture2D hCurrentSpriteAtlas, out Vector2 vSpriteSize, out Vector4 vTextureTransform, out float fPulseScroll)
	{
		hStatusStrings.Clear();
		hCurrentSpriteAtlas = null;
		vSpriteSize = Vector2.zero;
		fPulseScroll = 0f;
		vTextureTransform = Vector4.zero;
		switch (hStatusInfo.type)
		{
		case ContemplateConfig.StatusType.Progress:
			hStatusStrings.Add(ProgressHandler.Instance.GetProgressAsString());
			return true;
		case ContemplateConfig.StatusType.Location:
			if (FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom != null)
			{
				hStatusStrings.Add(FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom.GetRoomNameStatus());
			}
			else
			{
				hStatusStrings.Add("Invalid");
			}
			return true;
		case ContemplateConfig.StatusType.StressLevel:
		{
			float stressLevel = FuzzyGameState.LoreleiState.GetStressLevel();
			int num = Mathf.Clamp((int)(stressLevel * 4f), 0, 3);
			if (UIElement_ContemplateMain.GetSpriteFromSheet(hStatusInfo.spriteSheet, num, out hCurrentSpriteAtlas, out vSpriteSize, out vTextureTransform))
			{
				float num2 = Mathf.Lerp(this.contemplateConfig.statusStressScrollMinSpeed, this.contemplateConfig.statusStressScrollMaxSpeed, stressLevel);
				this.m_fPulseScroll -= num2 * Time.deltaTime;
				fPulseScroll = this.m_fPulseScroll;
				return true;
			}
			return true;
		}
		case ContemplateConfig.StatusType.Temperature:
			UIElement_ContemplateMain.GetSpriteFromSheet(hStatusInfo.spriteSheet, 0, out hCurrentSpriteAtlas, out vSpriteSize, out vTextureTransform);
			return true;
		case ContemplateConfig.StatusType.CaffeineInfluence:
		{
			float caffeineLevel = FuzzyGameState.LoreleiState.GetCaffeineLevel();
			int num3 = ((caffeineLevel > 0f) ? Mathf.Clamp((int)(caffeineLevel * 7f), 1, 6) : 0);
			UIElement_ContemplateMain.GetSpriteFromSheet(hStatusInfo.spriteSheet, num3, out hCurrentSpriteAtlas, out vSpriteSize, out vTextureTransform);
			return true;
		}
		case ContemplateConfig.StatusType.Bladder:
		{
			int num4 = Mathf.Clamp((int)(FuzzyGameState.LoreleiState.GetBladderLevel() * 8f), 0, 7);
			UIElement_ContemplateMain.GetSpriteFromSheet(hStatusInfo.spriteSheet, num4, out hCurrentSpriteAtlas, out vSpriteSize, out vTextureTransform);
			return true;
		}
		case ContemplateConfig.StatusType.EconomicSituation:
			hStatusStrings.Add("$");
			SGFW.GameUtils.AppendIntegerString(hStatusStrings, InteractHandler.Instance.GetItemDollarCount());
			return true;
		default:
			return false;
		}
	}

	// Token: 0x060013F8 RID: 5112 RVA: 0x000A7D8F File Offset: 0x000A5F8F
	public bool BlockInput()
	{
		return this.m_nByteSeyesState == UIElement_ContemplateMain.ByteSeyesState.Animation || this.m_nByteSeyesState == UIElement_ContemplateMain.ByteSeyesState.AnimationDone;
	}

	// Token: 0x060013F9 RID: 5113 RVA: 0x000A7DA8 File Offset: 0x000A5FA8
	public void RefreshByteSeyesState()
	{
		this.m_nByteSeyesState = UIElement_ContemplateMain.ByteSeyesState.Unavailable;
		if (!string.IsNullOrEmpty(this.m_hContemplateLogic.config.hasByteSeyesFlag) && InteractHandler.Instance.HasFlag(this.m_hContemplateLogic.config.hasByteSeyesFlag))
		{
			this.m_nByteSeyesState = UIElement_ContemplateMain.ByteSeyesState.Available;
		}
	}

	// Token: 0x060013FA RID: 5114 RVA: 0x000A7DF6 File Offset: 0x000A5FF6
	public void SetControllerRenderData(float fAlphaScaler, Color cColorEmissive, Color cColorEmissive2)
	{
		this.m_fControllerAlpha = fAlphaScaler;
		this.m_cControllerEmissive = cColorEmissive;
		this.m_cControllerEmissive2 = cColorEmissive2;
	}

	// Token: 0x060013FB RID: 5115 RVA: 0x000A7E10 File Offset: 0x000A6010
	public override void PreDrawUpdate()
	{
		TextPreset statusHeaderPreset = this.GetConfig().statusHeaderPreset;
		if (statusHeaderPreset != null)
		{
			base.SetupRenderingForUIMode(statusHeaderPreset.uiRenderMode);
		}
		base.PreDrawUpdate();
	}

	// Token: 0x060013FC RID: 5116 RVA: 0x000A7E44 File Offset: 0x000A6044
	private void OnEnable()
	{
		this.m_fAlphaScaler = 0f;
		if (this.m_hContemplateLogic != null && this.m_nByteSeyesState == UIElement_ContemplateMain.ByteSeyesState.Unavailable && !string.IsNullOrEmpty(this.m_hContemplateLogic.config.hasByteSeyesFlag) && InteractHandler.Instance.HasFlag(this.m_hContemplateLogic.config.hasByteSeyesFlag))
		{
			this.StartByteSeyesAnimation();
		}
	}

	// Token: 0x060013FD RID: 5117 RVA: 0x000A7EAC File Offset: 0x000A60AC
	private void OnDisable()
	{
		if (this.m_nByteSeyesState == UIElement_ContemplateMain.ByteSeyesState.AnimationDone)
		{
			this.m_nByteSeyesState = UIElement_ContemplateMain.ByteSeyesState.Available;
		}
		this.m_hHeader.ReleaseString();
		int i = 0;
		int count = this.m_hStatusItems.Count;
		while (i < count)
		{
			this.m_hStatusItems[i].Clear();
			i++;
		}
	}

	// Token: 0x060013FE RID: 5118 RVA: 0x000A7F00 File Offset: 0x000A6100
	private void Refresh()
	{
		List<string> list;
		using (new SGScopedTempList<string>(out list))
		{
			ContemplateConfig config = this.GetConfig();
			float fWidth = UIElement.GetViewResolutionInfo(true, base.GetParentView()).m_fWidth;
			float num = config.contemplateHeaderOffset;
			this.m_hHeader.UpdateString(config.GetContemplateHeader(), ref num, config.contemplateHeaderPreset, fWidth, this.m_nFontScaling, this.autoScaleContent);
			float num2 = 864f * 0.5f;
			Vector3 zero = Vector3.zero;
			zero.y = num2;
			Matrix4x4 worldTransform_Translate = base.GetWorldTransform_Translate(zero);
			this.m_hHeader.UpdateWorldTransform(ref worldTransform_Translate, this.m_fResolutionScaler);
			num = config.statusItemsStartOffset;
			bool flag = false;
			while (config.statusInfos.Count > this.m_hStatusItems.Count)
			{
				this.m_hStatusItems.Add(new UIElement_ContemplateMain.StatusItemWrapper());
			}
			int i = config.statusInfos.Count;
			int count = this.m_hStatusItems.Count;
			while (i < count)
			{
				this.m_hStatusItems[i].Clear();
				i++;
			}
			float num3 = -(fWidth * 0.5f) + config.statusTextPreset.textRectMarginLeft;
			int j = 0;
			int count2 = config.statusInfos.Count;
			while (j < count2)
			{
				UIElement_ContemplateMain.StatusItemWrapper statusItemWrapper = this.m_hStatusItems[j];
				ContemplateConfig.StatusInfo statusInfo = config.statusInfos[j];
				string header = statusInfo.GetHeader();
				Texture2D texture2D;
				Vector2 vector;
				Vector4 vector2;
				float num4;
				if (!string.IsNullOrEmpty(header) && this.GetStatusInfo(statusInfo, list, out texture2D, out vector, out vector2, out num4))
				{
					if (flag)
					{
						num += config.statusPostInfoSpacing;
					}
					flag = true;
					statusItemWrapper.m_bActive = true;
					statusItemWrapper.m_hHeader.UpdateString(header, ref num, config.statusHeaderPreset, fWidth, this.m_nFontScaling, this.autoScaleContent);
					statusItemWrapper.m_hHeader.UpdateWorldTransform(ref worldTransform_Translate, this.m_fResolutionScaler);
					num += config.statusPostHeaderSpacing;
					if (texture2D != null)
					{
						statusItemWrapper.m_hText.ReleaseString();
						statusItemWrapper.m_hTexture = texture2D;
						statusItemWrapper.m_vTextureTransform = vector2;
						statusItemWrapper.m_fPulseScrolling = num4;
						float num5 = -num - vector.y * 0.5f;
						num += vector.y * (config.statusTextPreset.GetLineHeightScaling() * SGFW.TextHandler.GetLineHeightScaling(config.statusTextPreset.fontType));
						statusItemWrapper.m_mWorldTransformTexture = worldTransform_Translate;
						statusItemWrapper.m_hImageMaterial = config.statusSpriteMaterial;
						if (statusInfo.type == ContemplateConfig.StatusType.StressLevel)
						{
							if (config.statusSpritePulseMaterial != null)
							{
								statusItemWrapper.m_hImageMaterial = config.statusSpritePulseMaterial;
							}
							statusItemWrapper.m_hPulseTexture = config.statusStressPulseGradient;
						}
						else
						{
							statusItemWrapper.m_hPulseTexture = null;
						}
						SGFW.GameUtils.MatrixMultiply_TranslateInPlace(ref statusItemWrapper.m_mWorldTransformTexture, this.m_fResolutionScaler * (num3 + vector.x * 0.5f + statusInfo.spriteScreenOffsetX), this.m_fResolutionScaler * num5, 0f);
						statusItemWrapper.m_mWorldTransformTexture *= Matrix4x4.Scale(new Vector3(this.m_fResolutionScaler * vector.x, this.m_fResolutionScaler * vector.y, 0f));
						if (statusInfo.type == ContemplateConfig.StatusType.Temperature)
						{
							this.m_mBodyTempWorldTransform = worldTransform_Translate;
							SGFW.GameUtils.MatrixMultiply_TranslateInPlace(ref this.m_mBodyTempWorldTransform, this.m_fResolutionScaler * (num3 + statusInfo.spriteScreenOffsetX), this.m_fResolutionScaler * num5, 0f);
							Vector3 vector3 = new Vector3(Mathf.Lerp(config.tempMeterMinWidth, vector.x, FuzzyGameState.LoreleiState.GetBodyTempLevel()), vector.y, 1f);
							this.m_fBodyTempTextureScaleX = vector3.x / vector.x;
							this.m_mBodyTempWorldTransform *= Matrix4x4.Scale(this.m_fResolutionScaler * vector3);
						}
					}
					else
					{
						if (!string.IsNullOrEmpty(statusInfo.debugText))
						{
							list.Clear();
							list.Add(statusInfo.debugText);
						}
						statusItemWrapper.m_hText.UpdateString(list, ref num, config.statusTextPreset, fWidth, this.m_nFontScaling, this.autoScaleContent);
						statusItemWrapper.m_hText.UpdateWorldTransform(ref worldTransform_Translate, this.m_fResolutionScaler);
						statusItemWrapper.m_hTexture = null;
						statusItemWrapper.m_hImageMaterial = null;
						statusItemWrapper.m_hPulseTexture = null;
					}
				}
				else
				{
					statusItemWrapper.Clear();
				}
				j++;
			}
			if (flag)
			{
				num -= config.statusPostInfoSpacing;
			}
			float num6 = fWidth;
			num6 -= config.contemplateHeaderPreset.textRectMarginLeft + config.contemplateHeaderPreset.textRectMarginRight;
			this.m_mLineWorldTransform = base.GetWorldTransform_NoRounding(new Vector3(0f, num2 + -config.lineOffset, 0f), Quaternion.identity, new Vector3(num6, config.lineHeight, 0f));
		}
	}

	// Token: 0x060013FF RID: 5119 RVA: 0x000A83D4 File Offset: 0x000A65D4
	private void StartByteSeyesAnimation()
	{
		this.m_fByteSeyesAnimationTime = 0f;
		this.m_nByteSeyesState = UIElement_ContemplateMain.ByteSeyesState.Animation;
		SGScriptAudio.PlayOnce(this.m_hContemplateLogic.config.byteSeyesIntroFanfare, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
	}

	// Token: 0x06001400 RID: 5120 RVA: 0x000A8428 File Offset: 0x000A6628
	public void OnUpdate(float fDeltaTime)
	{
		UIElement_ContemplateMain.ByteSeyesState nByteSeyesState = this.m_nByteSeyesState;
		if (nByteSeyesState != UIElement_ContemplateMain.ByteSeyesState.Animation)
		{
			if (nByteSeyesState != UIElement_ContemplateMain.ByteSeyesState.AnimationDone)
			{
				return;
			}
			this.m_nByteSeyesState = UIElement_ContemplateMain.ByteSeyesState.Available;
		}
		else
		{
			this.m_fByteSeyesAnimationTime += fDeltaTime;
			if (this.m_hContemplateLogic.config.byteSeyesIntroEffect == null || this.m_fByteSeyesAnimationTime > this.m_hContemplateLogic.config.byteSeyesIntroEffect.GetLengthInTime())
			{
				this.m_nByteSeyesState = UIElement_ContemplateMain.ByteSeyesState.AnimationDone;
				return;
			}
		}
	}

	// Token: 0x06001401 RID: 5121 RVA: 0x000A8498 File Offset: 0x000A6698
	public float GetOverallAnimationAlphaScaler()
	{
		if (this.m_nByteSeyesState == UIElement_ContemplateMain.ByteSeyesState.Animation && this.contemplateConfig.byteSeyesIntroEffect != null)
		{
			return this.contemplateConfig.byteSeyesIntroOverallAlphaScaler.ExtEvaluateNormalized(this.contemplateConfig.byteSeyesIntroEffect.GetLengthInTime(), this.m_fByteSeyesAnimationTime);
		}
		return 1f;
	}

	// Token: 0x06001402 RID: 5122 RVA: 0x000A84ED File Offset: 0x000A66ED
	public bool GetShowTransitionOverride(out TransitionSettings hTransitions)
	{
		hTransitions = null;
		if (this.m_nByteSeyesState == UIElement_ContemplateMain.ByteSeyesState.Animation)
		{
			hTransitions = this.m_hContemplateLogic.config.byteSeyesIntroTransition;
		}
		return hTransitions != null;
	}

	// Token: 0x06001403 RID: 5123 RVA: 0x000A8518 File Offset: 0x000A6718
	protected override void DrawInCommandBuffer_Internal(UIElementsRenderer.CommandBufferInfo hCommandBufferInfo)
	{
		CommandBuffer commandBuffer = hCommandBufferInfo.GetCommandBuffer();
		ContemplateConfig config = this.GetConfig();
		this.Refresh();
		float num = this.m_fAlphaScaler * this.m_fBaseAlpha;
		if (config.lineMaterialProperty != null && config.lineMaterial != null)
		{
			MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			config.lineMaterialProperty.ApplyToBlock(shared, config.lineMaterial);
			shared.SetFloat(SGShaderParam.AlphaScaler, num * config.lineAlphaScaler);
			commandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMesh(), this.m_mLineWorldTransform, config.lineMaterial, 0, 0, shared);
		}
		if (config.tempMeterMaterialProperty != null && config.tempMeterMaterial != null)
		{
			MaterialPropertyBlock shared2 = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			config.tempMeterMaterialProperty.ApplyToBlock(shared2, config.tempMeterMaterial);
			Vector4 vector = new Vector4(this.m_fBodyTempTextureScaleX, 1f, 0f, 0f);
			shared2.SetVector(SGShaderParam.MainTex_ST, vector);
			shared2.SetColor(SGShaderParam.EmissiveColor, config.statusTextPreset.colorEmissive);
			shared2.SetColor(SGShaderParam.EmissiveColor2, config.statusTextPreset.colorEmissive2);
			shared2.SetFloat(SGShaderParam.AlphaScaler, num * config.statusTextPreset.alphaMultiplier);
			commandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMeshMiddleLeft(), this.m_mBodyTempWorldTransform, config.tempMeterMaterial, 0, 0, shared2);
		}
		this.m_hHeader.SetAlpha(num);
		this.m_hHeader.DrawInCommandBuffer(commandBuffer);
		int i = 0;
		int count = this.m_hStatusItems.Count;
		while (i < count)
		{
			UIElement_ContemplateMain.StatusItemWrapper statusItemWrapper = this.m_hStatusItems[i];
			if (statusItemWrapper.m_bActive)
			{
				statusItemWrapper.m_hHeader.SetAlpha(num);
				statusItemWrapper.m_hHeader.DrawInCommandBuffer(commandBuffer);
				if (statusItemWrapper.m_hTexture != null)
				{
					if (statusItemWrapper.m_hImageMaterial != null)
					{
						MaterialPropertyBlock shared3 = SGHelpers.Rendering.TempMaterialBlock.GetShared();
						shared3.SetTexture(SGShaderParam.MainTex, statusItemWrapper.m_hTexture);
						shared3.SetVector(SGShaderParam.MainTex_ST, statusItemWrapper.m_vTextureTransform);
						shared3.SetFloat(SGShaderParam.AlphaScaler, num * config.statusTextPreset.alphaMultiplier);
						shared3.SetColor(SGShaderParam.EmissiveColor, config.statusTextPreset.colorEmissive);
						shared3.SetColor(SGShaderParam.EmissiveColor2, config.statusTextPreset.colorEmissive2);
						if (statusItemWrapper.m_hPulseTexture != null)
						{
							Vector4 vTextureTransform = statusItemWrapper.m_vTextureTransform;
							vTextureTransform.z += statusItemWrapper.m_fPulseScrolling;
							shared3.SetTexture(SGShaderParam.AlphaTexture, statusItemWrapper.m_hPulseTexture);
							shared3.SetVector(SGShaderParam.AlphaTexture_ST, vTextureTransform);
						}
						UIElement.DrawPropertyBlockWithImageMesh(commandBuffer, statusItemWrapper.m_mWorldTransformTexture, statusItemWrapper.m_hImageMaterial, shared3);
					}
				}
				else
				{
					statusItemWrapper.m_hText.SetAlpha(num);
					statusItemWrapper.m_hText.DrawInCommandBuffer(commandBuffer);
				}
			}
			i++;
		}
		if (config.byteSeyesTexture != null)
		{
			UIElement.ViewResolutionInfo viewResolutionInfo = UIElement.GetViewResolutionInfo(true, base.GetParentView());
			Vector3 vector2 = new Vector3((float)config.byteSeyesTexture.width, (float)config.byteSeyesTexture.height, 1f);
			Vector3 vector3 = new Vector3(viewResolutionInfo.m_fWidth * 0.5f - vector2.x * 0.5f - config.statusTextPreset.textRectMarginRight, -100f, 0f);
			float num2 = 432f;
			vector3.y = -(num2 - vector2.y * 0.5f);
			if (this.m_nByteSeyesState >= UIElement_ContemplateMain.ByteSeyesState.Animation)
			{
				Matrix4x4 worldTransform = base.GetWorldTransform(vector3, Quaternion.identity, vector2);
				float num3 = this.m_fControllerAlpha;
				if (this.m_nByteSeyesState == UIElement_ContemplateMain.ByteSeyesState.Animation && this.contemplateConfig.byteSeyesIntroEffect != null)
				{
					num3 *= this.contemplateConfig.byteSeyesIntroIconAlphaScaler.ExtEvaluateNormalized(this.contemplateConfig.byteSeyesIntroIconAlphaTime, Mathf.Max(0f, this.m_fByteSeyesAnimationTime - this.contemplateConfig.byteSeyesIntroIconAlphaDelay));
				}
				MaterialPropertyBlock shared4 = SGHelpers.Rendering.TempMaterialBlock.GetShared();
				shared4.SetTexture(SGShaderParam.MainTex, config.byteSeyesTexture);
				shared4.SetColor(SGShaderParam.EmissiveColor, this.m_cControllerEmissive);
				shared4.SetColor(SGShaderParam.EmissiveColor2, this.m_cControllerEmissive2);
				shared4.SetFloat(SGShaderParam.AlphaScaler, num3);
				UIElement.DrawPropertyBlockWithImageMesh(commandBuffer, worldTransform, config.byteSeyesMaterial, shared4);
			}
			if (this.m_nByteSeyesState == UIElement_ContemplateMain.ByteSeyesState.Animation && this.contemplateConfig.byteSeyesIntroEffect != null)
			{
				CommandBuffer commandBuffer2 = commandBuffer;
				if (this.m_hContemplateLogic.config.forceIntroEffectAfterTransition)
				{
					commandBuffer2 = hCommandBufferInfo.GetUIElementsRenderer().GetCommandBuffer(base.GetParentView(), UIElement.RenderQueue.OverViewAfterTransition).GetCommandBuffer();
				}
				GlobalKeyword globalKeyword = new GlobalKeyword("DIRECTIONAL");
				Vector3 vector4 = Quaternion.Euler(this.m_hContemplateLogic.config.byteSeyesLightDir) * Vector3.forward;
				Vector4 vector5 = new Vector4(vector4.x, vector4.y, vector4.z, 1f);
				commandBuffer2.SetKeyword(in globalKeyword, true);
				commandBuffer2.SetGlobalVector("_WorldSpaceLightPos0", vector5);
				commandBuffer2.SetGlobalColor("_LightColor0", this.m_hContemplateLogic.config.bytesSeyesLightColor);
				Matrix4x4 worldTransform2 = base.GetWorldTransform(vector3 + this.m_hContemplateLogic.config.byteSeyesIntroOffset, Quaternion.identity, Vector3.one);
				int j = 0;
				int count2 = this.contemplateConfig.byteSeyesIntroEffect.keys.Count;
				while (j < count2)
				{
					SGGameEffect3D.GameEffectKey gameEffectKey = this.contemplateConfig.byteSeyesIntroEffect.keys[j];
					if (this.m_fByteSeyesAnimationTime > SGGameEffect3D.FrameToTime(gameEffectKey.start) && gameEffectKey.keyType == SGGameEffect3D.KeyType.Mesh)
					{
						gameEffectKey.DrawInCommandBuffer(commandBuffer2, this.m_fByteSeyesAnimationTime, this.m_fBaseAlpha, ref worldTransform2, null, false);
					}
					j++;
				}
				commandBuffer2.SetKeyword(in globalKeyword, false);
			}
		}
	}

	// Token: 0x04001846 RID: 6214
	public ContemplateConfig contemplateConfig;

	// Token: 0x04001847 RID: 6215
	private ContemplateLogic m_hContemplateLogic;

	// Token: 0x04001848 RID: 6216
	private SGGlyphCache.FontScaling m_nFontScaling = SGGlyphCache.FontScaling.GameViewResolution;

	// Token: 0x04001849 RID: 6217
	private Matrix4x4 m_mLineWorldTransform = Matrix4x4.identity;

	// Token: 0x0400184A RID: 6218
	private Matrix4x4 m_mBodyTempWorldTransform = Matrix4x4.identity;

	// Token: 0x0400184B RID: 6219
	private float m_fBodyTempTextureScaleX = 1f;

	// Token: 0x0400184C RID: 6220
	private float m_fPulseScroll;

	// Token: 0x0400184D RID: 6221
	private UIElement_ContemplateMain.ByteSeyesState m_nByteSeyesState;

	// Token: 0x0400184E RID: 6222
	private float m_fByteSeyesAnimationTime;

	// Token: 0x0400184F RID: 6223
	private SGGlyphString.DynamicDrawString m_hHeader = new SGGlyphString.DynamicDrawString();

	// Token: 0x04001850 RID: 6224
	private List<UIElement_ContemplateMain.StatusItemWrapper> m_hStatusItems = new List<UIElement_ContemplateMain.StatusItemWrapper>
	{
		new UIElement_ContemplateMain.StatusItemWrapper(),
		new UIElement_ContemplateMain.StatusItemWrapper(),
		new UIElement_ContemplateMain.StatusItemWrapper(),
		new UIElement_ContemplateMain.StatusItemWrapper(),
		new UIElement_ContemplateMain.StatusItemWrapper(),
		new UIElement_ContemplateMain.StatusItemWrapper(),
		new UIElement_ContemplateMain.StatusItemWrapper(),
		new UIElement_ContemplateMain.StatusItemWrapper(),
		new UIElement_ContemplateMain.StatusItemWrapper(),
		new UIElement_ContemplateMain.StatusItemWrapper(),
		new UIElement_ContemplateMain.StatusItemWrapper(),
		new UIElement_ContemplateMain.StatusItemWrapper(),
		new UIElement_ContemplateMain.StatusItemWrapper()
	};

	// Token: 0x04001851 RID: 6225
	private float m_fControllerAlpha;

	// Token: 0x04001852 RID: 6226
	private Color m_cControllerEmissive = Color.black;

	// Token: 0x04001853 RID: 6227
	private Color m_cControllerEmissive2 = Color.black;

	// Token: 0x02000445 RID: 1093
	public enum ByteSeyesState
	{
		// Token: 0x04002B1E RID: 11038
		Unavailable,
		// Token: 0x04002B1F RID: 11039
		Animation,
		// Token: 0x04002B20 RID: 11040
		AnimationDone,
		// Token: 0x04002B21 RID: 11041
		Available
	}

	// Token: 0x02000446 RID: 1094
	private class StatusItemWrapper
	{
		// Token: 0x06001FD0 RID: 8144 RVA: 0x000F6714 File Offset: 0x000F4914
		public void Clear()
		{
			this.m_bActive = false;
			this.m_hHeader.ReleaseString();
			this.m_hText.ReleaseString();
			this.m_hTexture = null;
			this.m_hPulseTexture = null;
			this.m_hImageMaterial = null;
			this.m_fPulseScrolling = 0f;
			this.m_vTextureTransform = new Vector4(1f, 1f, 0f, 0f);
		}

		// Token: 0x04002B22 RID: 11042
		public SGGlyphString.DynamicDrawString m_hHeader = new SGGlyphString.DynamicDrawString();

		// Token: 0x04002B23 RID: 11043
		public SGGlyphString.DynamicDrawString m_hText = new SGGlyphString.DynamicDrawString();

		// Token: 0x04002B24 RID: 11044
		public Texture m_hTexture;

		// Token: 0x04002B25 RID: 11045
		public Texture m_hPulseTexture;

		// Token: 0x04002B26 RID: 11046
		public Material m_hImageMaterial;

		// Token: 0x04002B27 RID: 11047
		public Matrix4x4 m_mWorldTransformTexture;

		// Token: 0x04002B28 RID: 11048
		public Vector4 m_vTextureTransform = new Vector4(1f, 1f, 0f, 0f);

		// Token: 0x04002B29 RID: 11049
		public float m_fPulseScrolling;

		// Token: 0x04002B2A RID: 11050
		public bool m_bActive;
	}
}
