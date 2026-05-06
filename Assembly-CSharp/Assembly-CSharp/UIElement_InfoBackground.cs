using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200018F RID: 399
public class UIElement_InfoBackground : UIElement
{
	// Token: 0x06001427 RID: 5159 RVA: 0x000A998E File Offset: 0x000A7B8E
	public void Awake()
	{
		this.m_hGameObject = base.gameObject;
		this.m_hMesh = SGHelpers.Rendering.Meshes.GetImageMesh();
		this.m_hMaterial = SGFW.TextHandler.GetRectMaterial();
	}

	// Token: 0x06001428 RID: 5160 RVA: 0x000A99B8 File Offset: 0x000A7BB8
	public void UpdateState(bool bEnabled, bool bForced = false)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (interactShared != null)
		{
			this.m_fBaseAlpha = interactShared.showInfoBackgroundAlpha;
			if (interactShared.showInfoDisplayMode != InteractSharedSettings.InfoDisplayMode.FixedPosition)
			{
				bEnabled = false;
			}
		}
		if (!bEnabled)
		{
			this.m_hGameObject.SetActive(false);
			return;
		}
		float num = 0f;
		bool flag = false;
		int i = 0;
		int count = this.m_hInfoUI.Count;
		while (i < count)
		{
			FuzzyLogicUI.InfoUI infoUI = this.m_hInfoUI[i];
			if (bForced || infoUI.m_hInteract != null)
			{
				num = (bForced ? 1f : Mathf.Max(infoUI.m_hInteract.GetHighlightValue(), num));
				if (!flag)
				{
					TextPreset textPreset = infoUI.m_hTextElement.GetTextPreset();
					this.vAlign = infoUI.m_hTextElement.vAlign;
					this.hAlign = UIElement.HAlign.Center;
					SGAlignmentHorizontal textAligmentH = textPreset.textAligmentH;
					if (textAligmentH != SGAlignmentHorizontal.Left)
					{
						if (textAligmentH == SGAlignmentHorizontal.Right)
						{
							this.hAlign = UIElement.HAlign.Right;
						}
					}
					else
					{
						this.hAlign = UIElement.HAlign.Left;
					}
					base.SetOffset(infoUI.m_hTextElement.GetOffset());
					base.SetParentViewOverride(true, infoUI.m_hTextElement.GetParentView());
					base.SetRenderQueueOverride(true, infoUI.m_hTextElement.GetRenderQueue());
				}
			}
			i++;
		}
		this.m_hGameObject.SetActive(num > 0f);
		base.SetAlphaScaler(num);
	}

	// Token: 0x06001429 RID: 5161 RVA: 0x000A9B04 File Offset: 0x000A7D04
	protected override void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		float num = 600f;
		float num2 = 35f;
		float num3 = 35f;
		float num4 = 0f;
		bool flag = false;
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (interactShared != null)
		{
			num = interactShared.showInfoBackgroundWidth;
			num2 = interactShared.showInfoBackgroundHeight;
			num3 = interactShared.showInfoFadeDistance;
			num4 = interactShared.showInfoBackgroundOffsetY;
			flag = interactShared.showInfoPerInfoBackground && interactShared.showInfoUseDynamicWidth;
			if (num <= 0f)
			{
				return;
			}
		}
		TextPreset textPreset = null;
		Vector2 vector = new Vector2(2f, 2f);
		int i = 0;
		int count = this.m_hInfoUI.Count;
		while (i < count)
		{
			UIElement_SGText hTextElement = this.m_hInfoUI[i].m_hTextElement;
			if (hTextElement != null && textPreset == null)
			{
				textPreset = hTextElement.GetTextPreset();
				if (textPreset != null)
				{
					float num5 = Mathf.Max((float)textPreset.fontSize / 30f, 1f);
					vector *= num5;
				}
			}
			i++;
		}
		Vector3 zero = Vector3.zero;
		Vector3 vector2 = new Vector3(num, num2, 1f);
		Vector3 zero2 = Vector3.zero;
		Vector3 zero3 = Vector3.zero;
		switch (this.hAlign)
		{
		case UIElement.HAlign.Center:
			zero2.x = -vector2.x * 0.5f;
			zero3.x = -zero2.x;
			if (flag)
			{
				UIElement_SGText uielement_SGText = ((this.m_hInfoUI.Count == 1) ? this.m_hInfoUI[0].m_hTextElement : null);
				if (uielement_SGText != null)
				{
					float textWidth = uielement_SGText.GetTextWidth();
					zero2.x = -(textWidth * 0.5f + num3);
					zero3.x = -zero2.x;
					vector2.x = Mathf.Abs(zero3.x - zero2.x);
				}
			}
			break;
		case UIElement.HAlign.Left:
			zero2.x = -10000f;
			zero3.x = vector2.x;
			if (flag)
			{
				UIElement_SGText uielement_SGText2 = ((this.m_hInfoUI.Count == 1) ? this.m_hInfoUI[0].m_hTextElement : null);
				if (uielement_SGText2 != null)
				{
					float textWidth2 = uielement_SGText2.GetTextWidth();
					zero3.x = textWidth2 + textPreset.textRectMarginLeft + num3;
					vector2.x = zero3.x;
				}
			}
			zero.x += vector2.x * 0.5f;
			break;
		case UIElement.HAlign.Right:
			zero2.x = -vector2.x;
			zero3.x = 10000f;
			if (flag)
			{
				UIElement_SGText uielement_SGText3 = ((this.m_hInfoUI.Count == 1) ? this.m_hInfoUI[0].m_hTextElement : null);
				if (uielement_SGText3 != null)
				{
					float textWidth3 = uielement_SGText3.GetTextWidth();
					zero2.x = -(textWidth3 + textPreset.textRectMarginRight + num3);
					vector2.x = -zero2.x;
				}
			}
			zero.x -= vector2.x * 0.5f;
			break;
		}
		if (textPreset != null)
		{
			SGAlignmentVertical textAligmentV = textPreset.textAligmentV;
			if (textAligmentV != SGAlignmentVertical.Top)
			{
				if (textAligmentV == SGAlignmentVertical.Bottom)
				{
					zero.y += vector2.y * 0.5f;
				}
			}
			else
			{
				zero.y -= vector2.y * 0.5f;
			}
		}
		zero.y += num4;
		MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
		shared.SetVector("_RectWidthHeight", vector2);
		shared.SetFloat(SGShaderParam.AlphaScaler, this.m_fAlphaScaler * this.m_fBaseAlpha);
		shared.SetTexture(SGShaderParam.MainTex, SGFW.TextHandler.GetBlackTextureFullAlpha());
		Vector4 vector3;
		float num6;
		SGHelpers.Rendering.Utils.CalculateFadePlane(zero3, Vector3.left, num3, base.transform.localToWorldMatrix, out vector3, out num6);
		Vector4 vector4;
		float num7;
		SGHelpers.Rendering.Utils.CalculateFadePlane(zero2, Vector3.right, num3, base.transform.localToWorldMatrix, out vector4, out num7);
		shared.SetVector(SGGlyphString.ShaderParams.FadePlane0, vector4);
		shared.SetVector(SGGlyphString.ShaderParams.FadePlane1, vector3);
		shared.SetFloat(SGGlyphString.ShaderParams.FadePlaneDistance0, num6);
		shared.SetFloat(SGGlyphString.ShaderParams.FadePlaneDistance1, num6);
		Matrix4x4 matrix4x = Matrix4x4.TRS(zero, Quaternion.identity, vector2);
		Matrix4x4 matrix4x2 = base.transform.localToWorldMatrix * matrix4x;
		hCommandBuffer.DrawMesh(this.m_hMesh, matrix4x2, this.m_hMaterial, 0, 0, shared);
	}

	// Token: 0x04001876 RID: 6262
	public List<FuzzyLogicUI.InfoUI> m_hInfoUI = new List<FuzzyLogicUI.InfoUI>();

	// Token: 0x04001877 RID: 6263
	private GameObject m_hGameObject;

	// Token: 0x04001878 RID: 6264
	private Mesh m_hMesh;

	// Token: 0x04001879 RID: 6265
	private Material m_hMaterial;
}
