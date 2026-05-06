using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200019C RID: 412
public class UIElement_PopupBackground : UIElement
{
	// Token: 0x06001518 RID: 5400 RVA: 0x000B377B File Offset: 0x000B197B
	public void Init(PopupMessagesConfig hConfig)
	{
		this.m_hGameObject = base.gameObject;
		this.m_hMesh = SGHelpers.Rendering.Meshes.GetImageMesh();
		this.m_hMaterial = SGFW.TextHandler.GetRectMaterial();
		this.m_hPopupConfig = hConfig;
	}

	// Token: 0x06001519 RID: 5401 RVA: 0x000B37AB File Offset: 0x000B19AB
	public void SetMessageType(PopupMessagesConfig.MessageType nType)
	{
		this.m_nPopupMessageType = nType;
		this.m_hActiveMessageConfig = this.m_hPopupConfig.GetConfig(this.m_nPopupMessageType);
	}

	// Token: 0x0600151A RID: 5402 RVA: 0x000B37CC File Offset: 0x000B19CC
	public void UpdateState(bool bEnabled, float fAlphaScaler, float fTextWidth)
	{
		if (!bEnabled || this.m_hPopupConfig == null)
		{
			this.m_hGameObject.SetActive(false);
			return;
		}
		this.m_fBaseAlpha = this.m_hActiveMessageConfig.backgroundAlpha;
		TextPreset textPreset = this.m_hActiveMessageConfig.textPreset;
		this.vAlign = this.m_hActiveMessageConfig.verticalAlignment;
		this.hAlign = UIElement.HAlign.Center;
		float num = 0f;
		SGAlignmentHorizontal textAligmentH = textPreset.textAligmentH;
		if (textAligmentH != SGAlignmentHorizontal.Left)
		{
			if (textAligmentH == SGAlignmentHorizontal.Right)
			{
				this.hAlign = UIElement.HAlign.Right;
				num = this.m_hActiveMessageConfig.textPadding;
			}
		}
		else
		{
			this.hAlign = UIElement.HAlign.Left;
			num = -this.m_hActiveMessageConfig.textPadding;
		}
		base.SetOffset(num, this.m_hActiveMessageConfig.offsetY);
		base.SetParentViewOverride(true, this.m_hActiveMessageConfig.parentView);
		base.SetRenderQueueOverride(true, this.m_hActiveMessageConfig.renderQueue);
		this.m_fAlphaScaler = fAlphaScaler;
		this.m_fCurrentTextWidth = fTextWidth;
		this.m_hGameObject.SetActive(fAlphaScaler > 0f);
		base.SetAlphaScaler(fAlphaScaler);
	}

	// Token: 0x0600151B RID: 5403 RVA: 0x000B38C8 File Offset: 0x000B1AC8
	protected override void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		bool flag = true;
		float backgroundWidth = this.m_hActiveMessageConfig.backgroundWidth;
		float backgroundHeight = this.m_hActiveMessageConfig.backgroundHeight;
		float backgroundFadeDistance = this.m_hActiveMessageConfig.backgroundFadeDistance;
		float backgroundOffsetY = this.m_hActiveMessageConfig.backgroundOffsetY;
		if (backgroundWidth <= 0f)
		{
			return;
		}
		TextPreset textPreset = this.m_hActiveMessageConfig.textPreset;
		Vector3 zero = Vector3.zero;
		Vector3 vector = new Vector3(backgroundWidth, backgroundHeight, 1f);
		Vector3 zero2 = Vector3.zero;
		Vector3 zero3 = Vector3.zero;
		switch (this.hAlign)
		{
		case UIElement.HAlign.Center:
			zero2.x = -vector.x * 0.5f;
			zero3.x = -zero2.x;
			if (flag)
			{
				zero2.x = -(this.m_fCurrentTextWidth * 0.5f + backgroundFadeDistance);
				zero3.x = -zero2.x;
				vector.x = Mathf.Abs(zero3.x - zero2.x);
			}
			break;
		case UIElement.HAlign.Left:
			zero2.x = -10000f;
			zero3.x = vector.x;
			if (flag)
			{
				zero3.x = this.m_fCurrentTextWidth + textPreset.textRectMarginLeft + backgroundFadeDistance;
				vector.x = zero3.x;
				vector.x -= this.m_hActiveMessageConfig.textPadding;
			}
			zero.x += vector.x * 0.5f;
			zero.x += this.m_hActiveMessageConfig.textPadding;
			break;
		case UIElement.HAlign.Right:
			zero2.x = -vector.x;
			zero3.x = 10000f;
			if (flag)
			{
				zero2.x = -(this.m_fCurrentTextWidth + textPreset.textRectMarginRight + backgroundFadeDistance);
				vector.x = -zero2.x;
				vector.x -= this.m_hActiveMessageConfig.textPadding;
			}
			zero.x -= vector.x * 0.5f;
			zero.x -= this.m_hActiveMessageConfig.textPadding;
			break;
		}
		if (textPreset != null)
		{
			SGAlignmentVertical textAligmentV = textPreset.textAligmentV;
			if (textAligmentV != SGAlignmentVertical.Top)
			{
				if (textAligmentV == SGAlignmentVertical.Bottom)
				{
					zero.y += vector.y * 0.5f;
				}
			}
			else
			{
				zero.y -= vector.y * 0.5f;
			}
		}
		zero.y += backgroundOffsetY;
		MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
		shared.SetVector("_RectWidthHeight", vector);
		shared.SetFloat(SGShaderParam.AlphaScaler, this.m_fAlphaScaler * this.m_fBaseAlpha);
		shared.SetTexture(SGShaderParam.MainTex, SGFW.TextHandler.GetBlackTextureFullAlpha());
		Vector4 vector2;
		float num;
		SGHelpers.Rendering.Utils.CalculateFadePlane(zero3, Vector3.left, backgroundFadeDistance, base.transform.localToWorldMatrix, out vector2, out num);
		Vector4 vector3;
		float num2;
		SGHelpers.Rendering.Utils.CalculateFadePlane(zero2, Vector3.right, backgroundFadeDistance, base.transform.localToWorldMatrix, out vector3, out num2);
		shared.SetVector(SGGlyphString.ShaderParams.FadePlane0, vector3);
		shared.SetVector(SGGlyphString.ShaderParams.FadePlane1, vector2);
		shared.SetFloat(SGGlyphString.ShaderParams.FadePlaneDistance0, num);
		shared.SetFloat(SGGlyphString.ShaderParams.FadePlaneDistance1, num);
		Matrix4x4 matrix4x = Matrix4x4.TRS(zero, Quaternion.identity, vector);
		Matrix4x4 matrix4x2 = base.transform.localToWorldMatrix * matrix4x;
		hCommandBuffer.DrawMesh(this.m_hMesh, matrix4x2, this.m_hMaterial, 0, 0, shared);
	}

	// Token: 0x04001938 RID: 6456
	private float m_fCurrentTextWidth;

	// Token: 0x04001939 RID: 6457
	private GameObject m_hGameObject;

	// Token: 0x0400193A RID: 6458
	private Mesh m_hMesh;

	// Token: 0x0400193B RID: 6459
	private Material m_hMaterial;

	// Token: 0x0400193C RID: 6460
	private PopupMessagesConfig m_hPopupConfig;

	// Token: 0x0400193D RID: 6461
	private PopupMessagesConfig.MessageTypeConfig m_hActiveMessageConfig;

	// Token: 0x0400193E RID: 6462
	private PopupMessagesConfig.MessageType m_nPopupMessageType;
}
