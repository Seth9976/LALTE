using System;
using UnityEngine;

// Token: 0x02000091 RID: 145
[Serializable]
public class SGColorGradientCurveTexture
{
	// Token: 0x060006AE RID: 1710 RVA: 0x0002BB2F File Offset: 0x00029D2F
	public bool Initialized()
	{
		return !this.m_bTextureDirty && this.m_hTexture != null;
	}

	// Token: 0x060006AF RID: 1711 RVA: 0x0002BB47 File Offset: 0x00029D47
	public void OnAwake()
	{
		this.RecreateTexture();
	}

	// Token: 0x060006B0 RID: 1712 RVA: 0x0002BB4F File Offset: 0x00029D4F
	public void SetName(string sName)
	{
		this.GetTexture().name = sName;
	}

	// Token: 0x060006B1 RID: 1713 RVA: 0x0002BB5D File Offset: 0x00029D5D
	public Texture2D GetTexture()
	{
		if (this.m_hTexture == null || this.m_bTextureDirty)
		{
			this.RecreateTexture();
		}
		return this.m_hTexture;
	}

	// Token: 0x060006B2 RID: 1714 RVA: 0x0002BB81 File Offset: 0x00029D81
	public void MarkDirty()
	{
		this.m_bTextureDirty = true;
	}

	// Token: 0x060006B3 RID: 1715 RVA: 0x0002BB8C File Offset: 0x00029D8C
	private void RecreateTexture()
	{
		int num = 256;
		if (this.m_hTexture == null)
		{
			this.m_hTexture = new Texture2D(num, 1, TextureFormat.RGB24, false);
			this.m_hTexture.wrapMode = TextureWrapMode.Clamp;
			this.m_hTexture.hideFlags = HideFlags.HideAndDontSave;
		}
		if (this.gradient.mode == GradientMode.Fixed)
		{
			this.m_hTexture.filterMode = FilterMode.Point;
		}
		else
		{
			this.m_hTexture.filterMode = FilterMode.Bilinear;
		}
		for (int i = 0; i < num; i++)
		{
			float num2 = (float)i / (float)(num - 1);
			Color color = this.gradient.Evaluate(num2);
			this.m_hTexture.SetPixel(i, 0, color);
		}
		this.m_hTexture.Apply();
		this.m_bTextureDirty = false;
	}

	// Token: 0x060006B4 RID: 1716 RVA: 0x0002BC3E File Offset: 0x00029E3E
	public void OnDestroy()
	{
		if (this.m_hTexture != null)
		{
			global::UnityEngine.Object.Destroy(this.m_hTexture);
			this.m_hTexture = null;
		}
		this.m_bTextureDirty = true;
	}

	// Token: 0x040007AF RID: 1967
	private Texture2D m_hTexture;

	// Token: 0x040007B0 RID: 1968
	private bool m_bTextureDirty = true;

	// Token: 0x040007B1 RID: 1969
	public Gradient gradient = new Gradient();
}
