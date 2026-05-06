using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020001A1 RID: 417
public class UIElement_WordInput : UIElement
{
	// Token: 0x0600155F RID: 5471 RVA: 0x000B6626 File Offset: 0x000B4826
	public void Awake()
	{
		this.m_hPropertyBlock = new MaterialPropertyBlock();
	}

	// Token: 0x06001560 RID: 5472 RVA: 0x000B6634 File Offset: 0x000B4834
	private void UpdateTimeSinceSelectionChangedArray()
	{
		if (this.wordInputConfig != null)
		{
			int num = Mathf.Max(this.wordInputConfig.gridColumns, 1) * Mathf.Max(this.wordInputConfig.gridRows, 1);
			while (this.m_hSelectionData.Count < num)
			{
				this.m_hSelectionData.Add(new UIElement_WordInput.SelectionData());
			}
		}
	}

	// Token: 0x06001561 RID: 5473 RVA: 0x000B6694 File Offset: 0x000B4894
	private void UpdateHighlights(float fDeltaTime, bool bSnap)
	{
		int num = 0;
		int selectedIndex = this.m_hMenuNavigator.GetSelectedIndex();
		float num2 = 1f;
		if (this.wordInputConfig.gridSelectionFadeTime > 0f && !bSnap)
		{
			num2 = fDeltaTime / this.wordInputConfig.gridSelectionFadeTime;
		}
		for (int i = 0; i < this.wordInputConfig.gridRows; i++)
		{
			for (int j = 0; j < this.wordInputConfig.gridColumns; j++)
			{
				if (num == selectedIndex)
				{
					this.m_hSelectionData[num].StepSelectionLerp(num2);
				}
				else if (this.wordInputConfig.gridSelectionFadeOut)
				{
					this.m_hSelectionData[num].StepSelectionLerp(-num2);
				}
				else
				{
					this.m_hSelectionData[num].StepSelectionLerp(-1f);
				}
				num++;
			}
		}
	}

	// Token: 0x06001562 RID: 5474 RVA: 0x000B675C File Offset: 0x000B495C
	public void OnShow()
	{
		this.SetVisible(true);
		this.wordInputConfig.showSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
	}

	// Token: 0x06001563 RID: 5475 RVA: 0x000B67A0 File Offset: 0x000B49A0
	public void OnEnable()
	{
		this.m_hMenuNavigator.Reset();
		if (this.wordInputConfig != null)
		{
			this.m_hMenuNavigator.SetNumOptions(this.wordInputConfig.gridColumns, this.wordInputConfig.gridRows);
		}
		this.UpdateTimeSinceSelectionChangedArray();
		this.UpdateHighlights(0f, true);
		this.m_hMenuNavigator.SetInputDelay(0.2f);
		this.m_hMenuNavigator.RequireReleasedInput();
	}

	// Token: 0x06001564 RID: 5476 RVA: 0x000B6814 File Offset: 0x000B4A14
	public void ClearInput()
	{
		this.m_nSelectedX = 0;
		this.m_nSelectedY = 0;
		this.m_bEnterComplete = false;
		this.m_hEnteredSpriteIndices.Clear();
		this.m_hMenuNavigator.SetSelectedIndex(0);
		if (this.wordInputConfig != null)
		{
			this.m_hMenuNavigator.SetNumOptions(this.wordInputConfig.gridColumns, this.wordInputConfig.gridRows);
		}
		this.UpdateTimeSinceSelectionChangedArray();
		this.UpdateHighlights(0f, true);
	}

	// Token: 0x06001565 RID: 5477 RVA: 0x000B688E File Offset: 0x000B4A8E
	public bool IsEnterComplete()
	{
		return this.m_bEnterComplete;
	}

	// Token: 0x06001566 RID: 5478 RVA: 0x000B6898 File Offset: 0x000B4A98
	public void GetText(ref string sText)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < this.m_hEnteredSpriteIndices.Count; i++)
		{
			stringBuilder.Append((char)(65 + this.m_hEnteredSpriteIndices[i]));
		}
		sText = stringBuilder.ToString();
	}

	// Token: 0x06001567 RID: 5479 RVA: 0x000B68E0 File Offset: 0x000B4AE0
	public void UpdateInputScreen(float fDeltaTime, bool bInteractButton)
	{
		if (this.wordInputConfig == null)
		{
			return;
		}
		this.m_hMenuNavigator.SetNumOptions(this.wordInputConfig.gridColumns, this.wordInputConfig.gridRows);
		this.m_hMenuNavigator.SetSelectionWrapMode(this.wordInputConfig.wrapGridSelection ? SGMenuNavigator.SelectionWrapMode.Wrap : SGMenuNavigator.SelectionWrapMode.Clamp);
		this.UpdateTimeSinceSelectionChangedArray();
		if (!this.m_bEnterComplete)
		{
			if (this.m_hMenuNavigator.Update(fDeltaTime))
			{
				Vector2Int selected = this.m_hMenuNavigator.GetSelected();
				this.m_nSelectedX = selected.x;
				this.m_nSelectedY = selected.y;
				this.wordInputConfig.selectSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			}
			else if (bInteractButton)
			{
				int num = this.m_nSelectedX + this.m_nSelectedY * this.wordInputConfig.gridColumns;
				if (num < 30)
				{
					if (this.m_hEnteredSpriteIndices.Count < this.wordInputConfig.textMaxLetters)
					{
						this.m_hEnteredSpriteIndices.Add(num);
						this.wordInputConfig.enterSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
					}
				}
				else if (num == 30)
				{
					if (this.m_hEnteredSpriteIndices.Count > 0)
					{
						this.m_hEnteredSpriteIndices.RemoveAt(this.m_hEnteredSpriteIndices.Count - 1);
					}
					this.wordInputConfig.eraseSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				}
				else
				{
					this.m_bEnterComplete = true;
					this.wordInputConfig.hideSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				}
			}
		}
		this.UpdateHighlights(fDeltaTime, false);
	}

	// Token: 0x06001568 RID: 5480 RVA: 0x000B6ACC File Offset: 0x000B4CCC
	private static void CheckRefresh(ref SGGlyphString hString, string sString, TextPreset hTextPreset, float fMaxWidth, SGGlyphCache.FontScaling nFontScaling)
	{
		if (hString != null && hString.NeedsRefresh(sString, hTextPreset, fMaxWidth, nFontScaling))
		{
			hString.Release();
			hString = null;
		}
		if (hString == null)
		{
			hString = SGGlyphString.CreateGlyphString(sString, hTextPreset, nFontScaling);
			hString.SetTextRectWidth(fMaxWidth);
			hString.Apply(false);
		}
	}

	// Token: 0x06001569 RID: 5481 RVA: 0x000B6B09 File Offset: 0x000B4D09
	protected override void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		if (!base.isActiveAndEnabled)
		{
			return;
		}
		if (this.wordInputConfig != null)
		{
			this.DrawInputScreen(hCommandBuffer);
		}
	}

	// Token: 0x0600156A RID: 5482 RVA: 0x000B6B2C File Offset: 0x000B4D2C
	private Matrix4x4 GetCanvasTransform()
	{
		Matrix4x4 localToWorldMatrix = base.transform.localToWorldMatrix;
		int gameview_RENDER_HEIGHT = SGFW.DeviceSpecific.GAMEVIEW_RENDER_HEIGHT;
		int num = Mathf.Max(1, Mathf.FloorToInt((float)gameview_RENDER_HEIGHT / (float)this.wordInputConfig.nativeHeightInPixels));
		return localToWorldMatrix * Matrix4x4.Scale(new Vector3((float)num, (float)num, 1f)) * Matrix4x4.Translate(new Vector3(0f, (float)(-(float)this.wordInputConfig.centerOffset), 0f));
	}

	// Token: 0x0600156B RID: 5483 RVA: 0x000B6BA8 File Offset: 0x000B4DA8
	public Texture2D GetSpriteTexture(SGSpriteSheet hSpriteSheet)
	{
		if (!(hSpriteSheet != null))
		{
			return null;
		}
		return hSpriteSheet.spriteAtlas;
	}

	// Token: 0x0600156C RID: 5484 RVA: 0x000B6BBB File Offset: 0x000B4DBB
	public Vector4 GetSpriteUVTransform(SGSpriteSheet hSpriteSheet, int nSpriteIndex)
	{
		if (hSpriteSheet != null)
		{
			return hSpriteSheet.GetUVTransform(nSpriteIndex);
		}
		return new Vector4(1f, 1f, 0f, 0f);
	}

	// Token: 0x0600156D RID: 5485 RVA: 0x000B6BE8 File Offset: 0x000B4DE8
	private void DrawSprite(int nSpriteIndex, SGSpriteSheet hSpriteSheet, Vector3 vPos, Vector3 vScale, Matrix4x4 mCanvasTransform, float fAlpha, Color cColorTarget, Mesh hImageMesh, CommandBuffer hCommandBuffer)
	{
		Texture2D spriteTexture = this.GetSpriteTexture(hSpriteSheet);
		Vector4 spriteUVTransform = this.GetSpriteUVTransform(hSpriteSheet, nSpriteIndex);
		if (spriteTexture != null)
		{
			this.m_hPropertyBlock.SetTexture("_MainTex", spriteTexture);
			this.m_hPropertyBlock.SetVector("_MainTex_ST", spriteUVTransform);
			this.m_hPropertyBlock.SetColor("_ColorTarget", cColorTarget);
			this.m_hPropertyBlock.SetFloat("_ColorTargetLerp", 1f);
			this.m_hPropertyBlock.SetFloat("_AlphaScaler", fAlpha * cColorTarget.a);
			hCommandBuffer.DrawMesh(hImageMesh, mCanvasTransform * Matrix4x4.TRS(vPos, Quaternion.identity, vScale), this.wordInputConfig.gridMaterial, 0, 0, this.m_hPropertyBlock);
		}
	}

	// Token: 0x0600156E RID: 5486 RVA: 0x000B6CA8 File Offset: 0x000B4EA8
	private void DrawInputScreen(CommandBuffer hCommandBuffer)
	{
		Matrix4x4 canvasTransform = this.GetCanvasTransform();
		float num = this.m_fBaseAlpha * this.m_fAlphaScaler;
		Mesh imageMesh = SGHelpers.Rendering.Meshes.GetImageMesh();
		if (this.wordInputConfig.backgroundImage != null && this.wordInputConfig.backgroundImageMaterial != null)
		{
			this.m_hPropertyBlock.SetTexture("_MainTex", this.wordInputConfig.backgroundImage);
			this.m_hPropertyBlock.SetVector("_MainTex_ST", new Vector4(1f, 1f, 0f, 0f));
			this.m_hPropertyBlock.SetFloat("_ColorTargetLerp", 0f);
			this.m_hPropertyBlock.SetFloat("_AlphaScaler", num);
			hCommandBuffer.DrawMesh(imageMesh, canvasTransform * Matrix4x4.Scale(new Vector3((float)this.wordInputConfig.pixelWidth, (float)this.wordInputConfig.pixelHeight, 1f)), this.wordInputConfig.backgroundImageMaterial, 0, 0, this.m_hPropertyBlock);
		}
		SGSpriteSheet spriteSheetUpperCase = this.wordInputConfig.spriteSheetUpperCase;
		if (spriteSheetUpperCase == null)
		{
			return;
		}
		float num2 = (float)spriteSheetUpperCase.spriteWidth;
		float num3 = (float)this.wordInputConfig.gridPadding;
		float num4 = -((float)(this.wordInputConfig.gridColumns - 1) * (num2 + num3) * 0.5f);
		float num5 = (float)this.wordInputConfig.pixelHeight * 0.5f - (num2 + num3) * 0.5f;
		if (this.m_nSelectedX >= this.wordInputConfig.gridColumns)
		{
			this.m_nSelectedX = this.wordInputConfig.gridColumns - 1;
		}
		else if (this.m_nSelectedX < 0)
		{
			this.m_nSelectedX = 0;
		}
		if (this.m_nSelectedY >= this.wordInputConfig.gridRows)
		{
			this.m_nSelectedY = this.wordInputConfig.gridRows - 1;
		}
		else if (this.m_nSelectedY < 0)
		{
			this.m_nSelectedY = 0;
		}
		int num6 = 0;
		for (int i = 0; i < this.wordInputConfig.gridRows; i++)
		{
			for (int j = 0; j < this.wordInputConfig.gridColumns; j++)
			{
				Vector3 zero = Vector3.zero;
				zero.x = num4 + (num2 + num3) * (float)j;
				zero.y = num5 - (num2 + num3) * (float)i;
				Vector3 vector = new Vector3(num2, num2, 1f);
				Color color = Color.Lerp(this.wordInputConfig.gridColorNotSelected, this.wordInputConfig.gridColorSelected, this.wordInputConfig.gridSelectionFade.Evaluate(this.m_hSelectionData[num6].m_fSelectionLerp));
				int num7 = j + i * this.wordInputConfig.gridColumns;
				this.DrawSprite(num7, spriteSheetUpperCase, zero, vector, canvasTransform, num, color, imageMesh, hCommandBuffer);
				num6++;
			}
		}
		this.DrawPortraits(canvasTransform, num, imageMesh, hCommandBuffer);
		this.DrawEnteredText(canvasTransform, num, imageMesh, hCommandBuffer);
	}

	// Token: 0x0600156F RID: 5487 RVA: 0x000B6F88 File Offset: 0x000B5188
	private void DrawPortraits(Matrix4x4 mCanvasTransform, float fAlpha, Mesh hImageMesh, CommandBuffer hCommandBuffer)
	{
		for (int i = 0; i < 2; i++)
		{
			SGSpriteSheet spriteSheetPortrait = this.wordInputConfig.spriteSheetPortrait;
			if (!(spriteSheetPortrait == null))
			{
				Vector3 zero = Vector3.zero;
				zero.x = (float)this.wordInputConfig.portraitOffsetX;
				zero.y = (float)this.wordInputConfig.portraitOffsetY;
				Vector3 vector = new Vector3(0f, 0f, 1f);
				vector.x = (float)spriteSheetPortrait.spriteWidth;
				vector.y = (float)spriteSheetPortrait.spriteHeight;
				Color color = ((i > 0) ? this.wordInputConfig.gridColorNotSelected : this.wordInputConfig.gridColorSelected);
				this.DrawSprite(i, spriteSheetPortrait, zero, vector, mCanvasTransform, fAlpha, color, hImageMesh, hCommandBuffer);
			}
		}
	}

	// Token: 0x06001570 RID: 5488 RVA: 0x000B704C File Offset: 0x000B524C
	private void DrawEnteredText(Matrix4x4 mCanvasTransform, float fAlpha, Mesh hImageMesh, CommandBuffer hCommandBuffer)
	{
		for (int i = 0; i < this.wordInputConfig.textBoxColumns; i++)
		{
			SGSpriteSheet spriteSheetTextBox = this.wordInputConfig.spriteSheetTextBox;
			if (!(spriteSheetTextBox == null))
			{
				for (int j = 0; j < this.wordInputConfig.textBoxRows; j++)
				{
					Vector3 zero = Vector3.zero;
					zero.x = (float)(this.wordInputConfig.textBoxOffsetX + i * spriteSheetTextBox.spriteWidth);
					zero.y = (float)(this.wordInputConfig.textBoxOffsetY - j * spriteSheetTextBox.spriteHeight);
					Vector3 vector = new Vector3((float)spriteSheetTextBox.spriteWidth, (float)spriteSheetTextBox.spriteHeight, 1f);
					if (j >= 2)
					{
						zero.y = (float)(this.wordInputConfig.textBoxOffsetY - spriteSheetTextBox.spriteHeight);
						zero.y -= (float)((j - 1) * (spriteSheetTextBox.spriteHeight / 2));
						if (j < this.wordInputConfig.textBoxRows - 1)
						{
							vector.y = (float)(spriteSheetTextBox.spriteHeight / 2);
						}
					}
					this.DrawSprite(53, spriteSheetTextBox, zero, vector, mCanvasTransform, fAlpha, Color.black, hImageMesh, hCommandBuffer);
					if (i == 0)
					{
						if (j == 0)
						{
							this.DrawSprite(48, spriteSheetTextBox, zero, vector, mCanvasTransform, fAlpha, this.wordInputConfig.gridColorSelected, hImageMesh, hCommandBuffer);
						}
						if (this.wordInputConfig.textBoxRows > 2 && j > 0 && j < this.wordInputConfig.textBoxRows - 1)
						{
							this.DrawSprite(56, spriteSheetTextBox, zero, vector, mCanvasTransform, fAlpha, this.wordInputConfig.gridColorSelected, hImageMesh, hCommandBuffer);
						}
						if (j == this.wordInputConfig.textBoxRows - 1)
						{
							this.DrawSprite(52, spriteSheetTextBox, zero, vector, mCanvasTransform, fAlpha, this.wordInputConfig.gridColorSelected, hImageMesh, hCommandBuffer);
							this.DrawSprite(60, spriteSheetTextBox, zero + new Vector3(0f, (float)(-(float)spriteSheetTextBox.spriteHeight), 0f), vector, mCanvasTransform, fAlpha, this.wordInputConfig.gridColorSelected, hImageMesh, hCommandBuffer);
						}
					}
					else if (i == this.wordInputConfig.textBoxColumns - 1)
					{
						if (j == 0)
						{
							this.DrawSprite(49, spriteSheetTextBox, zero, vector, mCanvasTransform, fAlpha, this.wordInputConfig.gridColorSelected, hImageMesh, hCommandBuffer);
						}
						if (this.wordInputConfig.textBoxRows > 2 && j > 0 && j < this.wordInputConfig.textBoxRows - 1)
						{
							this.DrawSprite(57, spriteSheetTextBox, zero, vector, mCanvasTransform, fAlpha, this.wordInputConfig.gridColorSelected, hImageMesh, hCommandBuffer);
						}
						if (j == this.wordInputConfig.textBoxRows - 1)
						{
							this.DrawSprite(51, spriteSheetTextBox, zero, vector, mCanvasTransform, fAlpha, this.wordInputConfig.gridColorSelected, hImageMesh, hCommandBuffer);
						}
					}
					else
					{
						if (j == 0)
						{
							this.DrawSprite(59, spriteSheetTextBox, zero, vector, mCanvasTransform, fAlpha, this.wordInputConfig.gridColorSelected, hImageMesh, hCommandBuffer);
						}
						if (j == this.wordInputConfig.textBoxRows - 1)
						{
							this.DrawSprite(58, spriteSheetTextBox, zero, vector, mCanvasTransform, fAlpha, this.wordInputConfig.gridColorSelected, hImageMesh, hCommandBuffer);
						}
					}
				}
			}
		}
		for (int k = 0; k < this.m_hEnteredSpriteIndices.Count; k++)
		{
			SGSpriteSheet sgspriteSheet = ((k > 0) ? this.wordInputConfig.spriteSheetLowerCase : this.wordInputConfig.spriteSheetUpperCase);
			if (!(sgspriteSheet == null))
			{
				Vector3 zero2 = Vector3.zero;
				zero2.x = (float)(this.wordInputConfig.textOffsetX + k * this.wordInputConfig.textSpaceBetween);
				zero2.y = (float)this.wordInputConfig.textOffsetY;
				Vector3 vector2 = new Vector3((float)sgspriteSheet.spriteWidth, (float)sgspriteSheet.spriteHeight, 1f);
				int num = this.m_hEnteredSpriteIndices[k];
				this.DrawSprite(num, sgspriteSheet, zero2, vector2, mCanvasTransform, fAlpha, this.wordInputConfig.gridColorSelected, hImageMesh, hCommandBuffer);
			}
		}
		SGSpriteSheet spriteSheetLowerCase = this.wordInputConfig.spriteSheetLowerCase;
		if (spriteSheetLowerCase != null && (int)(Time.realtimeSinceStartup / 0.41666666f) % 2 != 0)
		{
			Vector3 zero3 = Vector3.zero;
			zero3.x = (float)(this.wordInputConfig.textOffsetX + this.m_hEnteredSpriteIndices.Count * this.wordInputConfig.textSpaceBetween);
			zero3.y = (float)this.wordInputConfig.textOffsetY;
			Vector3 vector3 = new Vector3((float)spriteSheetLowerCase.spriteWidth, (float)spriteSheetLowerCase.spriteHeight, 1f);
			this.DrawSprite(30, spriteSheetLowerCase, zero3, vector3, mCanvasTransform, fAlpha, this.wordInputConfig.gridColorSelected, hImageMesh, hCommandBuffer);
		}
	}

	// Token: 0x04001969 RID: 6505
	[InlineEditableScriptableObject]
	public WordInputConfig wordInputConfig;

	// Token: 0x0400196A RID: 6506
	private MaterialPropertyBlock m_hPropertyBlock;

	// Token: 0x0400196B RID: 6507
	private const int ERASE_SPRITE_INDEX = 30;

	// Token: 0x0400196C RID: 6508
	private const int BLINK_SPRITE_INDEX = 30;

	// Token: 0x0400196D RID: 6509
	private int m_nSelectedX;

	// Token: 0x0400196E RID: 6510
	private int m_nSelectedY;

	// Token: 0x0400196F RID: 6511
	private bool m_bEnterComplete;

	// Token: 0x04001970 RID: 6512
	private List<int> m_hEnteredSpriteIndices = new List<int>();

	// Token: 0x04001971 RID: 6513
	private List<UIElement_WordInput.SelectionData> m_hSelectionData = new List<UIElement_WordInput.SelectionData>(SGHelpers.AllocateArrayWithInstances<UIElement_WordInput.SelectionData>(32));

	// Token: 0x04001972 RID: 6514
	private SGMenuNavigator m_hMenuNavigator = new SGMenuNavigator(SGMenuNavigator.SelectionWrapMode.Clamp);

	// Token: 0x04001973 RID: 6515
	private static int[] l_nIntegerCache = new int[16];

	// Token: 0x02000460 RID: 1120
	private class SelectionData
	{
		// Token: 0x0600202C RID: 8236 RVA: 0x000F828E File Offset: 0x000F648E
		public void StepSelectionLerp(float fAmount)
		{
			this.m_fSelectionLerp = Mathf.Clamp01(this.m_fSelectionLerp + fAmount);
		}

		// Token: 0x04002BBE RID: 11198
		public float m_fSelectionLerp;
	}
}
