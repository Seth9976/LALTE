using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200019F RID: 415
public class UIElement_QuizInput : UIElement
{
	// Token: 0x06001538 RID: 5432 RVA: 0x000B50FB File Offset: 0x000B32FB
	public void Awake()
	{
		this.m_hPropertyBlock = new MaterialPropertyBlock();
	}

	// Token: 0x06001539 RID: 5433 RVA: 0x000B5108 File Offset: 0x000B3308
	private void UpdateTimeSinceSelectionChangedArray()
	{
		if (this.m_hActiveConfig != null)
		{
			int num = Mathf.Max(this.m_hActiveConfig.gridColumns, 1) * Mathf.Max(this.m_hActiveConfig.gridRows, 1);
			while (this.m_hSelectionData.Count < num)
			{
				this.m_hSelectionData.Add(new UIElement_QuizInput.SelectionData());
			}
		}
	}

	// Token: 0x0600153A RID: 5434 RVA: 0x000B5168 File Offset: 0x000B3368
	private void UpdateHighlights(float fDeltaTime, bool bSnap)
	{
		if (this.m_hActiveConfig != null)
		{
			int num = 0;
			int selectedIndex = this.m_hMenuNavigator.GetSelectedIndex();
			float num2 = 1f;
			if (this.m_hActiveConfig.gridSelectionFadeTime > 0f && !bSnap)
			{
				num2 = fDeltaTime / this.m_hActiveConfig.gridSelectionFadeTime;
			}
			for (int i = 0; i < this.m_hActiveConfig.gridRows; i++)
			{
				for (int j = 0; j < this.m_hActiveConfig.gridColumns; j++)
				{
					if (num == selectedIndex)
					{
						this.m_hSelectionData[num].StepSelectionLerp(num2);
					}
					else if (this.m_hActiveConfig.gridSelectionFadeOut)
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
	}

	// Token: 0x0600153B RID: 5435 RVA: 0x000B5244 File Offset: 0x000B3444
	public void OnShow(Interact.DIALOG.QUIZINPUTMODE nMode)
	{
		this.SetVisible(true);
		if (nMode != Interact.DIALOG.QUIZINPUTMODE.Numbers)
		{
			if (nMode == Interact.DIALOG.QUIZINPUTMODE.Greek)
			{
				this.m_nSpriteSheetEraseIndex = 24;
				this.m_hActiveConfig = this.greekInputConfig;
			}
		}
		else
		{
			this.m_nSpriteSheetEraseIndex = 10;
			this.m_hActiveConfig = this.quizInputConfig;
		}
		this.m_hActiveConfig.showSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
	}

	// Token: 0x0600153C RID: 5436 RVA: 0x000B52BC File Offset: 0x000B34BC
	public void OnEnable()
	{
		this.m_hMenuNavigator.Reset();
		if (this.m_hActiveConfig != null)
		{
			this.m_hMenuNavigator.SetNumOptions(this.m_hActiveConfig.gridColumns, this.m_hActiveConfig.gridRows);
		}
		this.UpdateTimeSinceSelectionChangedArray();
		this.UpdateHighlights(0f, true);
		this.m_hMenuNavigator.SetInputDelay(0.2f);
		this.m_hMenuNavigator.RequireReleasedInput();
	}

	// Token: 0x0600153D RID: 5437 RVA: 0x000B5330 File Offset: 0x000B3530
	public void ClearInput()
	{
		this.m_nSelectedX = 0;
		this.m_nSelectedY = 0;
		this.m_bEnterComplete = false;
		this.m_hEnteredSpriteIndices.Clear();
		this.m_hMenuNavigator.SetSelectedIndex(0);
		if (this.m_hActiveConfig != null)
		{
			this.m_hMenuNavigator.SetNumOptions(this.m_hActiveConfig.gridColumns, this.m_hActiveConfig.gridRows);
		}
		this.UpdateTimeSinceSelectionChangedArray();
		this.UpdateHighlights(0f, true);
	}

	// Token: 0x0600153E RID: 5438 RVA: 0x000B53AA File Offset: 0x000B35AA
	public bool IsEnterComplete()
	{
		return this.m_bEnterComplete;
	}

	// Token: 0x0600153F RID: 5439 RVA: 0x000B53B4 File Offset: 0x000B35B4
	public void GetText(ref string sText, ref List<int> hEnteredIndices)
	{
		hEnteredIndices.Clear();
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < this.m_hEnteredSpriteIndices.Count; i++)
		{
			hEnteredIndices.Add(this.m_hEnteredSpriteIndices[i]);
			stringBuilder.Append((char)(48 + this.m_hEnteredSpriteIndices[i]));
		}
		sText = stringBuilder.ToString();
	}

	// Token: 0x06001540 RID: 5440 RVA: 0x000B5418 File Offset: 0x000B3618
	public void UpdateInputScreen(float fDeltaTime, bool bInteractButton)
	{
		if (this.m_hActiveConfig == null)
		{
			return;
		}
		this.m_hMenuNavigator.SetNumOptions(this.m_hActiveConfig.gridColumns, this.m_hActiveConfig.gridRows);
		this.m_hMenuNavigator.SetSelectionWrapMode(this.m_hActiveConfig.wrapGridSelection ? SGMenuNavigator.SelectionWrapMode.Wrap : SGMenuNavigator.SelectionWrapMode.Clamp);
		this.UpdateTimeSinceSelectionChangedArray();
		if (!this.m_bEnterComplete)
		{
			if (this.m_hMenuNavigator.Update(fDeltaTime))
			{
				Vector2Int selected = this.m_hMenuNavigator.GetSelected();
				this.m_nSelectedX = selected.x;
				this.m_nSelectedY = selected.y;
				this.m_hActiveConfig.selectSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			}
			else if (bInteractButton)
			{
				int num = this.m_nSelectedX + this.m_nSelectedY * this.m_hActiveConfig.gridColumns;
				if (num < this.m_nSpriteSheetEraseIndex)
				{
					if (this.m_hEnteredSpriteIndices.Count < this.m_hActiveConfig.textMaxLetters)
					{
						this.m_hEnteredSpriteIndices.Add(num);
						this.m_hActiveConfig.enterSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
					}
				}
				else if (num == this.m_nSpriteSheetEraseIndex)
				{
					if (this.m_hEnteredSpriteIndices.Count > 0)
					{
						this.m_hEnteredSpriteIndices.RemoveAt(this.m_hEnteredSpriteIndices.Count - 1);
					}
					this.m_hActiveConfig.eraseSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				}
				else
				{
					this.m_bEnterComplete = true;
					this.m_hActiveConfig.hideSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				}
			}
		}
		this.UpdateHighlights(fDeltaTime, false);
	}

	// Token: 0x06001541 RID: 5441 RVA: 0x000B560C File Offset: 0x000B380C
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

	// Token: 0x06001542 RID: 5442 RVA: 0x000B5649 File Offset: 0x000B3849
	protected override void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		if (!base.isActiveAndEnabled)
		{
			return;
		}
		if (this.m_hActiveConfig != null)
		{
			this.DrawInputScreen(hCommandBuffer);
		}
	}

	// Token: 0x06001543 RID: 5443 RVA: 0x000B566C File Offset: 0x000B386C
	private Matrix4x4 GetCanvasTransform()
	{
		Matrix4x4 localToWorldMatrix = base.transform.localToWorldMatrix;
		int gameview_RENDER_HEIGHT = SGFW.DeviceSpecific.GAMEVIEW_RENDER_HEIGHT;
		int num = Mathf.Max(1, Mathf.FloorToInt((float)gameview_RENDER_HEIGHT / (float)this.m_hActiveConfig.nativeHeightInPixels));
		return localToWorldMatrix * Matrix4x4.Scale(new Vector3((float)num, (float)num, 1f)) * Matrix4x4.Translate(new Vector3(0f, (float)(-(float)this.m_hActiveConfig.centerOffset), 0f));
	}

	// Token: 0x06001544 RID: 5444 RVA: 0x000B56E8 File Offset: 0x000B38E8
	public Texture2D GetSpriteTexture(SGSpriteSheet hSpriteSheet)
	{
		if (!(hSpriteSheet != null))
		{
			return null;
		}
		return hSpriteSheet.spriteAtlas;
	}

	// Token: 0x06001545 RID: 5445 RVA: 0x000B56FB File Offset: 0x000B38FB
	public Vector4 GetSpriteUVTransform(SGSpriteSheet hSpriteSheet, int nSpriteIndex)
	{
		if (hSpriteSheet != null)
		{
			return hSpriteSheet.GetUVTransform(nSpriteIndex);
		}
		return new Vector4(1f, 1f, 0f, 0f);
	}

	// Token: 0x06001546 RID: 5446 RVA: 0x000B5728 File Offset: 0x000B3928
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
			hCommandBuffer.DrawMesh(hImageMesh, mCanvasTransform * Matrix4x4.TRS(vPos, Quaternion.identity, vScale), this.m_hActiveConfig.gridMaterial, 0, 0, this.m_hPropertyBlock);
		}
	}

	// Token: 0x06001547 RID: 5447 RVA: 0x000B57E8 File Offset: 0x000B39E8
	private void DrawInputScreen(CommandBuffer hCommandBuffer)
	{
		Matrix4x4 canvasTransform = this.GetCanvasTransform();
		float num = this.m_fBaseAlpha * this.m_fAlphaScaler;
		Mesh imageMesh = SGHelpers.Rendering.Meshes.GetImageMesh();
		if (this.m_hActiveConfig.backgroundImage != null && this.m_hActiveConfig.backgroundImageMaterial != null)
		{
			this.m_hPropertyBlock.SetTexture("_MainTex", this.m_hActiveConfig.backgroundImage);
			this.m_hPropertyBlock.SetVector("_MainTex_ST", new Vector4(1f, 1f, 0f, 0f));
			this.m_hPropertyBlock.SetFloat("_ColorTargetLerp", 0f);
			this.m_hPropertyBlock.SetFloat("_AlphaScaler", num);
			hCommandBuffer.DrawMesh(imageMesh, canvasTransform * Matrix4x4.Scale(new Vector3((float)this.m_hActiveConfig.pixelWidth, (float)this.m_hActiveConfig.pixelHeight, 1f)), this.m_hActiveConfig.backgroundImageMaterial, 0, 0, this.m_hPropertyBlock);
		}
		SGSpriteSheet spriteSheetKeyboard = this.m_hActiveConfig.spriteSheetKeyboard;
		if (spriteSheetKeyboard == null)
		{
			return;
		}
		float num2 = (float)spriteSheetKeyboard.spriteWidth;
		float num3 = (float)this.m_hActiveConfig.gridPadding;
		float num4 = -((float)(this.m_hActiveConfig.gridColumns - 1) * (num2 + num3) * 0.5f);
		float num5 = (float)this.m_hActiveConfig.pixelHeight * 0.5f - (num2 + num3) * 0.5f;
		if (this.m_nSelectedX >= this.m_hActiveConfig.gridColumns)
		{
			this.m_nSelectedX = this.m_hActiveConfig.gridColumns - 1;
		}
		else if (this.m_nSelectedX < 0)
		{
			this.m_nSelectedX = 0;
		}
		if (this.m_nSelectedY >= this.m_hActiveConfig.gridRows)
		{
			this.m_nSelectedY = this.m_hActiveConfig.gridRows - 1;
		}
		else if (this.m_nSelectedY < 0)
		{
			this.m_nSelectedY = 0;
		}
		int num6 = 0;
		for (int i = 0; i < this.m_hActiveConfig.gridRows; i++)
		{
			for (int j = 0; j < this.m_hActiveConfig.gridColumns; j++)
			{
				Vector3 zero = Vector3.zero;
				zero.x = num4 + (num2 + num3) * (float)j;
				zero.y = num5 - (num2 + num3) * (float)i;
				Vector3 vector = new Vector3(num2, num2, 1f);
				Color color = Color.Lerp(this.m_hActiveConfig.gridColorNotSelected, this.m_hActiveConfig.gridColorSelected, this.m_hActiveConfig.gridSelectionFade.Evaluate(this.m_hSelectionData[num6].m_fSelectionLerp));
				int num7 = j + i * this.m_hActiveConfig.gridColumns;
				this.DrawSprite(num7, spriteSheetKeyboard, zero, vector, canvasTransform, num, color, imageMesh, hCommandBuffer);
				num6++;
			}
		}
		this.DrawPortraits(canvasTransform, num, imageMesh, hCommandBuffer);
		this.DrawEnteredText(canvasTransform, num, imageMesh, hCommandBuffer);
	}

	// Token: 0x06001548 RID: 5448 RVA: 0x000B5AC8 File Offset: 0x000B3CC8
	private void DrawPortraits(Matrix4x4 mCanvasTransform, float fAlpha, Mesh hImageMesh, CommandBuffer hCommandBuffer)
	{
		for (int i = 0; i < 2; i++)
		{
			SGSpriteSheet spriteSheetPortrait = this.m_hActiveConfig.spriteSheetPortrait;
			if (!(spriteSheetPortrait == null))
			{
				Vector3 zero = Vector3.zero;
				zero.x = (float)this.m_hActiveConfig.portraitOffsetX;
				zero.y = (float)this.m_hActiveConfig.portraitOffsetY;
				Vector3 vector = new Vector3(0f, 0f, 1f);
				vector.x = (float)spriteSheetPortrait.spriteWidth;
				vector.y = (float)spriteSheetPortrait.spriteHeight;
				Color color = ((i > 0) ? this.m_hActiveConfig.gridColorNotSelected : this.m_hActiveConfig.gridColorSelected);
				this.DrawSprite(i, spriteSheetPortrait, zero, vector, mCanvasTransform, fAlpha, color, hImageMesh, hCommandBuffer);
			}
		}
	}

	// Token: 0x06001549 RID: 5449 RVA: 0x000B5B8C File Offset: 0x000B3D8C
	private void DrawEnteredText(Matrix4x4 mCanvasTransform, float fAlpha, Mesh hImageMesh, CommandBuffer hCommandBuffer)
	{
		for (int i = 0; i < this.m_hActiveConfig.textBoxColumns; i++)
		{
			SGSpriteSheet spriteSheetTextBox = this.m_hActiveConfig.spriteSheetTextBox;
			if (!(spriteSheetTextBox == null))
			{
				for (int j = 0; j < this.m_hActiveConfig.textBoxRows; j++)
				{
					Vector3 zero = Vector3.zero;
					zero.x = (float)(this.m_hActiveConfig.textBoxOffsetX + i * spriteSheetTextBox.spriteWidth);
					zero.y = (float)(this.m_hActiveConfig.textBoxOffsetY - j * spriteSheetTextBox.spriteHeight);
					if (this.m_hActiveConfig.textBoxWidthPadding > 0 && i == this.m_hActiveConfig.textBoxColumns - 1)
					{
						zero.x += (float)Mathf.Min(this.m_hActiveConfig.textBoxWidthPadding, spriteSheetTextBox.spriteWidth);
					}
					Vector3 vector = new Vector3((float)spriteSheetTextBox.spriteWidth, (float)spriteSheetTextBox.spriteHeight, 1f);
					if (j >= 2)
					{
						zero.y = (float)(this.m_hActiveConfig.textBoxOffsetY - spriteSheetTextBox.spriteHeight);
						zero.y -= (float)((j - 1) * (spriteSheetTextBox.spriteHeight / 2));
						if (j < this.m_hActiveConfig.textBoxRows - 1)
						{
							vector.y = (float)(spriteSheetTextBox.spriteHeight / 2);
						}
					}
					this.DrawSprite(53, spriteSheetTextBox, zero, vector, mCanvasTransform, fAlpha, Color.black, hImageMesh, hCommandBuffer);
					if (i == 0)
					{
						if (j == 0)
						{
							this.DrawSprite(48, spriteSheetTextBox, zero, vector, mCanvasTransform, fAlpha, this.m_hActiveConfig.gridColorSelected, hImageMesh, hCommandBuffer);
						}
						if (this.m_hActiveConfig.textBoxRows > 2 && j > 0 && j < this.m_hActiveConfig.textBoxRows - 1)
						{
							this.DrawSprite(56, spriteSheetTextBox, zero, vector, mCanvasTransform, fAlpha, this.m_hActiveConfig.gridColorSelected, hImageMesh, hCommandBuffer);
						}
						if (j == this.m_hActiveConfig.textBoxRows - 1)
						{
							this.DrawSprite(52, spriteSheetTextBox, zero, vector, mCanvasTransform, fAlpha, this.m_hActiveConfig.gridColorSelected, hImageMesh, hCommandBuffer);
							this.DrawSprite(60, spriteSheetTextBox, zero + new Vector3(0f, (float)(-(float)spriteSheetTextBox.spriteHeight), 0f), vector, mCanvasTransform, fAlpha, this.m_hActiveConfig.gridColorSelected, hImageMesh, hCommandBuffer);
						}
					}
					else if (i == this.m_hActiveConfig.textBoxColumns - 1)
					{
						if (j == 0)
						{
							this.DrawSprite(49, spriteSheetTextBox, zero, vector, mCanvasTransform, fAlpha, this.m_hActiveConfig.gridColorSelected, hImageMesh, hCommandBuffer);
						}
						if (this.m_hActiveConfig.textBoxRows > 2 && j > 0 && j < this.m_hActiveConfig.textBoxRows - 1)
						{
							this.DrawSprite(57, spriteSheetTextBox, zero, vector, mCanvasTransform, fAlpha, this.m_hActiveConfig.gridColorSelected, hImageMesh, hCommandBuffer);
						}
						if (j == this.m_hActiveConfig.textBoxRows - 1)
						{
							this.DrawSprite(51, spriteSheetTextBox, zero, vector, mCanvasTransform, fAlpha, this.m_hActiveConfig.gridColorSelected, hImageMesh, hCommandBuffer);
						}
					}
					else
					{
						if (j == 0)
						{
							this.DrawSprite(59, spriteSheetTextBox, zero, vector, mCanvasTransform, fAlpha, this.m_hActiveConfig.gridColorSelected, hImageMesh, hCommandBuffer);
						}
						if (j == this.m_hActiveConfig.textBoxRows - 1)
						{
							this.DrawSprite(58, spriteSheetTextBox, zero, vector, mCanvasTransform, fAlpha, this.m_hActiveConfig.gridColorSelected, hImageMesh, hCommandBuffer);
						}
					}
				}
				if (this.m_hActiveConfig.textBoxWidthPadding > 0 && i == this.m_hActiveConfig.textBoxColumns - 2)
				{
					for (int k = 0; k < this.m_hActiveConfig.textBoxRows; k++)
					{
						Vector3 zero2 = Vector3.zero;
						zero2.x = (float)(this.m_hActiveConfig.textBoxOffsetX + (i + 1) * spriteSheetTextBox.spriteWidth - (spriteSheetTextBox.spriteWidth - Mathf.Min(this.m_hActiveConfig.textBoxWidthPadding, spriteSheetTextBox.spriteWidth)));
						zero2.y = (float)(this.m_hActiveConfig.textBoxOffsetY - k * spriteSheetTextBox.spriteHeight);
						Vector3 vector2 = new Vector3((float)spriteSheetTextBox.spriteWidth, (float)spriteSheetTextBox.spriteHeight, 1f);
						if (k >= 2)
						{
							zero2.y = (float)(this.m_hActiveConfig.textBoxOffsetY - spriteSheetTextBox.spriteHeight);
							zero2.y -= (float)((k - 1) * (spriteSheetTextBox.spriteHeight / 2));
							if (k < this.m_hActiveConfig.textBoxRows - 1)
							{
								vector2.y = (float)(spriteSheetTextBox.spriteHeight / 2);
							}
						}
						this.DrawSprite(53, spriteSheetTextBox, zero2, vector2, mCanvasTransform, fAlpha, Color.black, hImageMesh, hCommandBuffer);
						if (k == 0)
						{
							this.DrawSprite(59, spriteSheetTextBox, zero2, vector2, mCanvasTransform, fAlpha, this.m_hActiveConfig.gridColorSelected, hImageMesh, hCommandBuffer);
						}
						if (k == this.m_hActiveConfig.textBoxRows - 1)
						{
							this.DrawSprite(58, spriteSheetTextBox, zero2, vector2, mCanvasTransform, fAlpha, this.m_hActiveConfig.gridColorSelected, hImageMesh, hCommandBuffer);
						}
					}
				}
			}
		}
		for (int l = 0; l < this.m_hEnteredSpriteIndices.Count; l++)
		{
			SGSpriteSheet spriteSheetKeyboard = this.m_hActiveConfig.spriteSheetKeyboard;
			if (!(spriteSheetKeyboard == null))
			{
				Vector3 zero3 = Vector3.zero;
				zero3.x = (float)(this.m_hActiveConfig.textOffsetX + l * this.m_hActiveConfig.textSpaceBetween);
				zero3.y = (float)this.m_hActiveConfig.textOffsetY;
				Vector3 vector3 = new Vector3((float)spriteSheetKeyboard.spriteWidth, (float)spriteSheetKeyboard.spriteHeight, 1f);
				int num = this.m_hEnteredSpriteIndices[l];
				this.DrawSprite(num, spriteSheetKeyboard, zero3, vector3, mCanvasTransform, fAlpha, this.m_hActiveConfig.gridColorSelected, hImageMesh, hCommandBuffer);
			}
		}
		SGSpriteSheet spriteSheetKeyboard2 = this.quizInputConfig.spriteSheetKeyboard;
		if (spriteSheetKeyboard2 != null && (int)(Time.realtimeSinceStartup / 0.41666666f) % 2 != 0)
		{
			Vector3 zero4 = Vector3.zero;
			zero4.x = (float)(this.m_hActiveConfig.textOffsetX + this.m_hEnteredSpriteIndices.Count * this.m_hActiveConfig.textSpaceBetween);
			zero4.y = (float)this.m_hActiveConfig.textOffsetY;
			Vector3 vector4 = new Vector3((float)spriteSheetKeyboard2.spriteWidth, (float)spriteSheetKeyboard2.spriteHeight, 1f);
			this.DrawSprite(12, spriteSheetKeyboard2, zero4, vector4, mCanvasTransform, fAlpha, this.m_hActiveConfig.gridColorSelected, hImageMesh, hCommandBuffer);
		}
	}

	// Token: 0x04001954 RID: 6484
	[InlineEditableScriptableObject]
	public QuizInputConfig quizInputConfig;

	// Token: 0x04001955 RID: 6485
	[InlineEditableScriptableObject]
	public QuizInputConfig greekInputConfig;

	// Token: 0x04001956 RID: 6486
	private QuizInputConfig m_hActiveConfig;

	// Token: 0x04001957 RID: 6487
	private MaterialPropertyBlock m_hPropertyBlock;

	// Token: 0x04001958 RID: 6488
	private const int BLINK_SPRITE_INDEX = 12;

	// Token: 0x04001959 RID: 6489
	private int m_nSelectedX;

	// Token: 0x0400195A RID: 6490
	private int m_nSelectedY;

	// Token: 0x0400195B RID: 6491
	private bool m_bEnterComplete;

	// Token: 0x0400195C RID: 6492
	private int m_nSpriteSheetEraseIndex = -1;

	// Token: 0x0400195D RID: 6493
	private List<int> m_hEnteredSpriteIndices = new List<int>();

	// Token: 0x0400195E RID: 6494
	private List<UIElement_QuizInput.SelectionData> m_hSelectionData = new List<UIElement_QuizInput.SelectionData>(SGHelpers.AllocateArrayWithInstances<UIElement_QuizInput.SelectionData>(32));

	// Token: 0x0400195F RID: 6495
	private SGMenuNavigator m_hMenuNavigator = new SGMenuNavigator(SGMenuNavigator.SelectionWrapMode.Clamp);

	// Token: 0x04001960 RID: 6496
	private static int[] l_nIntegerCache = new int[16];

	// Token: 0x0200045E RID: 1118
	private class SelectionData
	{
		// Token: 0x0600202A RID: 8234 RVA: 0x000F8271 File Offset: 0x000F6471
		public void StepSelectionLerp(float fAmount)
		{
			this.m_fSelectionLerp = Mathf.Clamp01(this.m_fSelectionLerp + fAmount);
		}

		// Token: 0x04002BB9 RID: 11193
		public float m_fSelectionLerp;
	}
}
