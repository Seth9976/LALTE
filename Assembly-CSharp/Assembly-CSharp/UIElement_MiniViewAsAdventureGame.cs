using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000198 RID: 408
public class UIElement_MiniViewAsAdventureGame : UIElement
{
	// Token: 0x060014C0 RID: 5312 RVA: 0x000AF5E0 File Offset: 0x000AD7E0
	private void UpdateParentMatrix()
	{
		this.m_mParentMatrix = base.transform.localToWorldMatrix;
		int scale = this.GetScale();
		this.m_mParentMatrix *= Matrix4x4.Scale(new Vector3((float)scale, (float)scale, 1f));
	}

	// Token: 0x060014C1 RID: 5313 RVA: 0x000AF62C File Offset: 0x000AD82C
	public int GetScale()
	{
		int gameview_RENDER_HEIGHT = SGFW.DeviceSpecific.GAMEVIEW_RENDER_HEIGHT;
		return Mathf.Max(1, Mathf.FloorToInt((float)gameview_RENDER_HEIGHT / 180f));
	}

	// Token: 0x060014C2 RID: 5314 RVA: 0x000AF657 File Offset: 0x000AD857
	public override bool WantsUpdateElement()
	{
		return true;
	}

	// Token: 0x060014C3 RID: 5315 RVA: 0x000AF65A File Offset: 0x000AD85A
	public override void UpdateElement(float fDeltaTime)
	{
		if (base.gameObject.activeInHierarchy)
		{
			this.SetDescriptionText(this.descriptionText);
			if (ContemplateLogic.IsInitiated && ContemplateLogic.Instance.IsContemplateInProgress())
			{
				this.ReleaseDescriptionText();
				return;
			}
			this.UpdateDescriptionTextPrinting(fDeltaTime);
		}
	}

	// Token: 0x060014C4 RID: 5316 RVA: 0x000AF697 File Offset: 0x000AD897
	public void ReleaseDescriptionText()
	{
		SGGlyphString.ReleaseInstance(ref this.m_hDescriptionTextGlyphString);
	}

	// Token: 0x060014C5 RID: 5317 RVA: 0x000AF6A4 File Offset: 0x000AD8A4
	private void OnDisable()
	{
		this.ReleaseDescriptionText();
	}

	// Token: 0x060014C6 RID: 5318 RVA: 0x000AF6AC File Offset: 0x000AD8AC
	protected override void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		if (this.config.commonMaterial == null || (ContemplateLogic.IsInitiated && ContemplateLogic.Instance.IsContemplateInProgress()))
		{
			return;
		}
		this.m_hActiveCommandBuffer = hCommandBuffer;
		this.UpdateParentMatrix();
		this.RefreshDescriptionText();
		if (this.config.imageFrame != null)
		{
			this.DrawSceneFrame(this.config.imageFrame);
		}
		if (this.miniViewTexture != null)
		{
			this.DrawMiniView();
		}
		this.DrawHotSpot(this.config.quitButton);
		this.DrawGraphic(ref this.turnLeft);
		this.DrawGraphic(ref this.forward);
		this.DrawGraphic(ref this.turnRight);
		this.DrawGraphic(ref this.map);
		this.DrawDescriptionText();
		this.m_hActiveCommandBuffer = null;
	}

	// Token: 0x060014C7 RID: 5319 RVA: 0x000AF77C File Offset: 0x000AD97C
	private void DrawGraphic(ref UIElement_MiniViewAsAdventureGame.AdventureGraphic graphic)
	{
		if (graphic.image != null)
		{
			MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			shared.SetTexture(SGShaderParam.MainTex, graphic.image);
			shared.SetFloat(SGShaderParam.AlphaScaler, this.m_fBaseAlpha * this.m_fAlphaScaler + this.m_fAdditiveAlpha);
			shared.SetColor(SGShaderParam.EmissiveColor, this.config.imageEmissive);
			shared.SetColor(SGShaderParam.EmissiveColor2, this.config.imageEmissive2);
			shared.SetFloat(UIElement_AdventureGame.AdventureGameMaskActive, 3000f);
			float num = (float)graphic.image.width;
			float num2 = (float)graphic.image.height;
			Matrix4x4 matrix4x;
			UIElement_AdventureGame.UIElementPositionHelpers.GetCanvasImageMatrix(SGAlignmentHelper.GetAlignment(SGAlignmentHorizontal.Right, SGAlignmentVertical.Bottom), (float)this.config.nativeWidth, 180f, graphic.position.x, graphic.position.y, num, num2, out matrix4x);
			UIElement.DrawPropertyBlockWithImageMesh(this.m_hActiveCommandBuffer, this.m_mParentMatrix * matrix4x, this.config.commonMaterial, shared);
		}
	}

	// Token: 0x060014C8 RID: 5320 RVA: 0x000AF884 File Offset: 0x000ADA84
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

	// Token: 0x060014C9 RID: 5321 RVA: 0x000AF9EC File Offset: 0x000ADBEC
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

	// Token: 0x060014CA RID: 5322 RVA: 0x000AFAE4 File Offset: 0x000ADCE4
	private void DrawMiniView()
	{
		Matrix4x4 matrix4x;
		UIElement_AdventureGame.UIElementPositionHelpers.GetCanvasImageMatrix(SGAlignmentHelper.GetAlignment(this.config.imageAlignH, this.config.imageAlignV), (float)this.config.nativeWidth, 180f, (float)this.config.imageOffsetX, (float)this.config.imageOffsetY, (float)this.config.imageWidth, (float)this.config.imageHeight, out matrix4x);
		this.m_hActiveCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMesh(), this.m_mParentMatrix * matrix4x, this.miniViewMaterial, 0, 0);
	}

	// Token: 0x060014CB RID: 5323 RVA: 0x000AFB78 File Offset: 0x000ADD78
	private void DrawSceneImage(Texture hSceneImage, Material hMaterial = null)
	{
		if (hMaterial == null)
		{
			hMaterial = this.config.commonMaterial;
		}
		MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
		shared.SetTexture(SGShaderParam.MainTex, hSceneImage);
		shared.SetFloat(SGShaderParam.AlphaScaler, this.m_fBaseAlpha * this.m_fAlphaScaler + this.m_fAdditiveAlpha);
		shared.SetColor(SGShaderParam.EmissiveColor, this.config.imageEmissive);
		shared.SetColor(SGShaderParam.EmissiveColor2, this.config.imageEmissive2);
		Matrix4x4 matrix4x;
		UIElement_AdventureGame.UIElementPositionHelpers.GetCanvasImageMatrix(SGAlignmentHelper.GetAlignment(this.config.imageAlignH, this.config.imageAlignV), (float)this.config.nativeWidth, 180f, (float)this.config.imageOffsetX, (float)this.config.imageOffsetY, (float)this.config.imageWidth, (float)this.config.imageHeight, out matrix4x);
		UIElement.DrawPropertyBlockWithImageMesh(this.m_hActiveCommandBuffer, this.m_mParentMatrix * matrix4x, hMaterial, shared);
	}

	// Token: 0x060014CC RID: 5324 RVA: 0x000AFC74 File Offset: 0x000ADE74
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

	// Token: 0x060014CD RID: 5325 RVA: 0x000AFD03 File Offset: 0x000ADF03
	public bool SetDescriptionText(string sText)
	{
		if (sText != this.m_sDescriptionText)
		{
			this.m_sDescriptionText = sText;
			this.ResetDescriptionPrintTime();
			return true;
		}
		return false;
	}

	// Token: 0x060014CE RID: 5326 RVA: 0x000AFD23 File Offset: 0x000ADF23
	private void ResetDescriptionPrintTime()
	{
		this.m_fPrintTime = 0f;
		this.m_nLastPrintedIndex = 0;
	}

	// Token: 0x060014CF RID: 5327 RVA: 0x000AFD37 File Offset: 0x000ADF37
	private void UpdateDescriptionTextPrinting(float fDeltaTime)
	{
		this.m_fPrintTime += fDeltaTime;
	}

	// Token: 0x060014D0 RID: 5328 RVA: 0x000AFD48 File Offset: 0x000ADF48
	private void RecalulcateDescriptionTextPrintTiming()
	{
		this.m_hCharacterPrintTiming.Clear();
		this.m_fTotalPrintTime = 0f;
		if (this.m_hDescriptionTextGlyphString != null)
		{
			float num = -1f;
			if (this.useAdventureGameTextPrinting)
			{
				num = this.config.perCharacterPrintTime;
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

	// Token: 0x060014D1 RID: 5329 RVA: 0x000AFE48 File Offset: 0x000AE048
	private void RefreshDescriptionText()
	{
		Vector3 one = Vector3.one;
		one.x = (one.y = 0.16666667f);
		TextPreset textPreset = this.config.textPreset;
		float num = (float)(this.config.imageWidth + 2) / one.x;
		if (string.IsNullOrEmpty(this.m_sDescriptionText))
		{
			this.ReleaseDescriptionText();
		}
		if (textPreset == null)
		{
			this.ReleaseDescriptionText();
			return;
		}
		if (!string.IsNullOrEmpty(this.m_sDescriptionText))
		{
			if (this.m_hDescriptionTextGlyphString != null)
			{
				this.m_hDescriptionTextGlyphString.SetUseDynamicScaling(this.useDynamicTextScaling);
				if (this.m_hDescriptionTextGlyphString.NeedsRefresh(this.m_sDescriptionText, textPreset, num, SGGlyphCache.FontScaling.AdventureGameUI))
				{
					this.ReleaseDescriptionText();
				}
			}
			if (this.m_hDescriptionTextGlyphString == null)
			{
				this.m_hDescriptionTextGlyphString = SGGlyphString.CreateGlyphString(this.m_sDescriptionText, textPreset, SGGlyphCache.FontScaling.AdventureGameUI);
				this.m_hDescriptionTextGlyphString.SetUseDynamicScaling(this.useDynamicTextScaling);
				this.m_hDescriptionTextGlyphString.SetTextRectWidth(num);
				this.m_hDescriptionTextGlyphString.Apply(false);
				this.RecalulcateDescriptionTextPrintTiming();
			}
		}
		Vector3 zero = Vector3.zero;
		zero.x = (float)(-(float)(this.config.nativeWidth / 2) + (this.config.imageOffsetX - 1) + (this.config.imageWidth + 2) / 2);
		zero.y = (float)(90 - (this.config.imageOffsetY - 1 + (this.config.imageHeight + 2) + this.config.descriptionTextFrameOffsetY));
		if (this.m_hDescriptionTextGlyphString != null)
		{
			Matrix4x4 textTransform = this.GetTextTransform(zero);
			this.m_hDescriptionTextGlyphString.UpdateWorldTransform(ref textTransform);
		}
	}

	// Token: 0x060014D2 RID: 5330 RVA: 0x000AFFD0 File Offset: 0x000AE1D0
	private void GetDescriptionTextDrawRange(out int nStartCharacterIndex, out int nEndCharacterIndex)
	{
		nStartCharacterIndex = (nEndCharacterIndex = -1);
		if (string.IsNullOrEmpty(this.m_sDescriptionText) || this.m_hCharacterPrintTiming.Count == 0)
		{
			return;
		}
		int num = (nEndCharacterIndex = this.m_nLastPrintedIndex);
		int num2 = this.m_hCharacterPrintTiming.Count - 1;
		if (num == num2)
		{
			return;
		}
		float num3 = this.m_fPrintTime;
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
			this.m_nLastPrintedIndex = num5;
			num5++;
		}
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

	// Token: 0x060014D3 RID: 5331 RVA: 0x000B0130 File Offset: 0x000AE330
	private void DrawDescriptionText()
	{
		if (this.m_hDescriptionTextGlyphString != null)
		{
			int num;
			int num2;
			this.GetDescriptionTextDrawRange(out num, out num2);
			this.m_hDescriptionTextGlyphString.DrawInCommandBuffer(this.m_hActiveCommandBuffer, num, num2);
		}
	}

	// Token: 0x040018EF RID: 6383
	public UIElement_MiniViewAsAdventureGame.AdventureGraphic map;

	// Token: 0x040018F0 RID: 6384
	public UIElement_MiniViewAsAdventureGame.AdventureGraphic turnLeft;

	// Token: 0x040018F1 RID: 6385
	public UIElement_MiniViewAsAdventureGame.AdventureGraphic forward;

	// Token: 0x040018F2 RID: 6386
	public UIElement_MiniViewAsAdventureGame.AdventureGraphic turnRight;

	// Token: 0x040018F3 RID: 6387
	public bool useAdventureGameTextPrinting;

	// Token: 0x040018F4 RID: 6388
	public string descriptionText;

	// Token: 0x040018F5 RID: 6389
	public Material miniViewMaterial;

	// Token: 0x040018F6 RID: 6390
	public AdventureGameConfig config;

	// Token: 0x040018F7 RID: 6391
	public RenderTexture miniViewTexture;

	// Token: 0x040018F8 RID: 6392
	private bool useDynamicTextScaling;

	// Token: 0x040018F9 RID: 6393
	private CommandBuffer m_hActiveCommandBuffer;

	// Token: 0x040018FA RID: 6394
	private Matrix4x4 m_mParentMatrix = Matrix4x4.identity;

	// Token: 0x040018FB RID: 6395
	private SGGlyphString m_hDescriptionTextGlyphString;

	// Token: 0x040018FC RID: 6396
	private string m_sDescriptionText;

	// Token: 0x040018FD RID: 6397
	private const SGGlyphCache.FontScaling m_nFontScaling = SGGlyphCache.FontScaling.AdventureGameUI;

	// Token: 0x040018FE RID: 6398
	private List<float> m_hCharacterPrintTiming = new List<float>(256);

	// Token: 0x040018FF RID: 6399
	private float m_fTotalPrintTime;

	// Token: 0x04001900 RID: 6400
	private float m_fPrintTime;

	// Token: 0x04001901 RID: 6401
	private int m_nLastPrintedIndex;

	// Token: 0x02000453 RID: 1107
	[Serializable]
	public struct AdventureGraphic
	{
		// Token: 0x04002B8C RID: 11148
		public Texture2D image;

		// Token: 0x04002B8D RID: 11149
		public Vector2 position;
	}
}
