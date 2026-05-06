using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200006C RID: 108
public class SGText_Internal
{
	// Token: 0x0600049F RID: 1183 RVA: 0x0001E27B File Offset: 0x0001C47B
	public void ReleaseStringInstance()
	{
		if (this.m_hGlyphString != null)
		{
			this.m_hGlyphString.Release();
			this.m_hGlyphString = null;
		}
	}

	// Token: 0x060004A0 RID: 1184 RVA: 0x0001E297 File Offset: 0x0001C497
	public void SetUseDynamicScaling(bool bDynamicScaling)
	{
		this.m_bUseDynamicScaling = bDynamicScaling;
		if (this.m_hGlyphString != null)
		{
			this.m_hGlyphString.SetUseDynamicScaling(this.m_bUseDynamicScaling);
		}
	}

	// Token: 0x060004A1 RID: 1185 RVA: 0x0001E2B9 File Offset: 0x0001C4B9
	public void Refresh(string sNewText, TextPreset hTextPreset, Transform hTransform, float fTextRectWidth)
	{
		SGText_Internal.l_hRefreshList.Clear();
		if (!string.IsNullOrEmpty(sNewText))
		{
			SGText_Internal.l_hRefreshList.Add(sNewText);
		}
		this.Refresh(SGText_Internal.l_hRefreshList, hTextPreset, hTransform, fTextRectWidth);
	}

	// Token: 0x060004A2 RID: 1186 RVA: 0x0001E2E8 File Offset: 0x0001C4E8
	public void Refresh(List<string> hNewText, TextPreset hTextPreset, Transform hTransform, float fTextRectWidth)
	{
		if (this.m_hGlyphString != null)
		{
			if (!this.m_hGlyphString.NeedsRefresh(hNewText, hTextPreset, fTextRectWidth, this.m_nFontScaling))
			{
				if (hTransform != null)
				{
					Matrix4x4 localToWorldMatrix = hTransform.localToWorldMatrix;
					this.m_hGlyphString.UpdateWorldTransform(ref localToWorldMatrix);
				}
				return;
			}
			this.m_hGlyphString.Release();
			this.m_hGlyphString = null;
		}
		if (hNewText.Count > 0 && hTextPreset != null)
		{
			this.m_hGlyphString = SGGlyphString.CreateGlyphString(hNewText, hTextPreset, this.m_nFontScaling);
			this.m_hGlyphString.SetTextRectWidth(fTextRectWidth);
			this.m_hGlyphString.SetUseDynamicScaling(this.m_bUseDynamicScaling);
			if (hTransform != null)
			{
				Matrix4x4 localToWorldMatrix2 = hTransform.localToWorldMatrix;
				this.m_hGlyphString.ApplyWithTransform(ref localToWorldMatrix2);
				return;
			}
			this.m_hGlyphString.Apply(false);
		}
	}

	// Token: 0x060004A3 RID: 1187 RVA: 0x0001E3B4 File Offset: 0x0001C5B4
	public void UpdateColors(TextPreset hTextPreset)
	{
		if (this.m_hGlyphString != null)
		{
			this.m_hGlyphString.SetAlphaScaler(this.m_fAlphaScaler);
			if (this.m_bHasCustomColor)
			{
				this.m_hGlyphString.SetColor(this.m_cColor);
			}
			else
			{
				this.m_hGlyphString.SetColor(hTextPreset.color);
			}
			if (this.m_bHasCustomEmissive)
			{
				this.m_hGlyphString.SetEmissiveColors(this.m_cEmissiveColor, this.m_cEmissiveColor2);
				return;
			}
			this.m_hGlyphString.SetEmissiveColors(hTextPreset.colorEmissive, hTextPreset.colorEmissive2);
		}
	}

	// Token: 0x060004A4 RID: 1188 RVA: 0x0001E43D File Offset: 0x0001C63D
	public void SetAlphaScaler(float fAlphaScaler)
	{
		this.m_fAlphaScaler = fAlphaScaler;
		if (this.m_hGlyphString != null)
		{
			this.m_hGlyphString.SetAlphaScaler(this.m_fAlphaScaler);
		}
	}

	// Token: 0x060004A5 RID: 1189 RVA: 0x0001E45F File Offset: 0x0001C65F
	public void SetColor(Color cColor)
	{
		this.m_bHasCustomColor = true;
		this.m_cColor = cColor;
		if (this.m_hGlyphString != null)
		{
			this.m_hGlyphString.SetColor(this.m_cColor);
		}
	}

	// Token: 0x060004A6 RID: 1190 RVA: 0x0001E488 File Offset: 0x0001C688
	public void SetEmissiveColors(Color cEmissiveColor, Color cEmissiveColor2)
	{
		this.m_bHasCustomEmissive = true;
		this.m_cEmissiveColor = cEmissiveColor;
		this.m_cEmissiveColor2 = cEmissiveColor2;
		if (this.m_hGlyphString != null)
		{
			this.m_hGlyphString.SetEmissiveColors(this.m_cEmissiveColor, this.m_cEmissiveColor2);
		}
	}

	// Token: 0x060004A7 RID: 1191 RVA: 0x0001E4C0 File Offset: 0x0001C6C0
	public void Draw(Camera hCamera, Transform hParent, int nLayer)
	{
		if (this.m_hGlyphString != null)
		{
			Matrix4x4 localToWorldMatrix = hParent.localToWorldMatrix;
			this.m_hGlyphString.SetRenderLayer(nLayer);
			this.m_hGlyphString.UpdateWorldTransform(ref localToWorldMatrix);
			this.m_hGlyphString.Draw(hCamera, -1, -1);
		}
	}

	// Token: 0x060004A8 RID: 1192 RVA: 0x0001E503 File Offset: 0x0001C703
	public void DrawInCommandBuffer(CommandBuffer hCommandBuffer, ref Matrix4x4 mParentTransform, int nStartCharacterIndex = -1, int nEndCharacterIndex = -1)
	{
		if (this.m_hGlyphString != null)
		{
			this.m_hGlyphString.UpdateWorldTransform(ref mParentTransform);
			this.m_hGlyphString.DrawInCommandBuffer(hCommandBuffer, nStartCharacterIndex, nEndCharacterIndex);
		}
	}

	// Token: 0x0400066B RID: 1643
	public SGGlyphString m_hGlyphString;

	// Token: 0x0400066C RID: 1644
	public Color m_cColor = Color.white;

	// Token: 0x0400066D RID: 1645
	public Color m_cEmissiveColor = new Color(0f, 0f, 0f, 0f);

	// Token: 0x0400066E RID: 1646
	public Color m_cEmissiveColor2 = new Color(0f, 0f, 0f, 0f);

	// Token: 0x0400066F RID: 1647
	public float m_fAlphaScaler = 1f;

	// Token: 0x04000670 RID: 1648
	public bool m_bHasCustomColor;

	// Token: 0x04000671 RID: 1649
	public bool m_bHasCustomEmissive;

	// Token: 0x04000672 RID: 1650
	public bool m_bUseDynamicScaling = true;

	// Token: 0x04000673 RID: 1651
	public SGGlyphCache.FontScaling m_nFontScaling = SGGlyphCache.FontScaling.GameViewResolution;

	// Token: 0x04000674 RID: 1652
	private static List<string> l_hRefreshList = new List<string>(10);
}
