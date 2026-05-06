using System;
using UnityEngine;

// Token: 0x02000099 RID: 153
public abstract class SGGradientCurveTextureInterface
{
	// Token: 0x06000705 RID: 1797 RVA: 0x0002D718 File Offset: 0x0002B918
	public SGGradientCurveTextureInterface(int nResolution = 256)
	{
		this.m_nResolution = nResolution;
	}

	// Token: 0x06000706 RID: 1798 RVA: 0x0002D739 File Offset: 0x0002B939
	public bool Initialized()
	{
		return !this.m_bTextureDirty && this.m_hTexture != null;
	}

	// Token: 0x06000707 RID: 1799 RVA: 0x0002D751 File Offset: 0x0002B951
	public void OnAwake()
	{
		this.RecreateTexture();
	}

	// Token: 0x06000708 RID: 1800 RVA: 0x0002D759 File Offset: 0x0002B959
	public void SetName(string sName)
	{
		this.GetTexture().name = sName;
	}

	// Token: 0x06000709 RID: 1801
	protected abstract SGGradientCurveTextureInterface.CurveUsage GetCurveUsage();

	// Token: 0x0600070A RID: 1802 RVA: 0x0002D767 File Offset: 0x0002B967
	public Texture2D GetTexture()
	{
		if (this.m_hTexture == null || this.m_bTextureDirty)
		{
			this.RecreateTexture();
		}
		return this.m_hTexture;
	}

	// Token: 0x0600070B RID: 1803 RVA: 0x0002D78B File Offset: 0x0002B98B
	public void MarkDirty()
	{
		this.m_bTextureDirty = true;
	}

	// Token: 0x0600070C RID: 1804 RVA: 0x0002D794 File Offset: 0x0002B994
	public virtual AnimationCurve GetAnimationCurve()
	{
		return null;
	}

	// Token: 0x0600070D RID: 1805 RVA: 0x0002D798 File Offset: 0x0002B998
	private void RecreateTexture()
	{
		TextureFormat textureFormat = TextureFormat.Alpha8;
		SGGradientCurveTextureInterface.CurveUsage curveUsage = this.GetCurveUsage();
		if (curveUsage != SGGradientCurveTextureInterface.CurveUsage.MinusOneToOne)
		{
			if (curveUsage == SGGradientCurveTextureInterface.CurveUsage.LightAttenuation)
			{
				if (SystemInfo.SupportsTextureFormat(TextureFormat.R8))
				{
					textureFormat = TextureFormat.R8;
				}
				else
				{
					textureFormat = TextureFormat.RGB24;
				}
			}
		}
		else
		{
			textureFormat = TextureFormat.RGB24;
		}
		if (this.m_hTexture == null || this.m_hTexture.width != this.m_nResolution)
		{
			this.m_hTexture = new Texture2D(this.m_nResolution, 1, textureFormat, false);
			this.m_hTexture.wrapMode = TextureWrapMode.Clamp;
			this.m_hTexture.hideFlags = HideFlags.HideAndDontSave;
		}
		AnimationCurve animationCurve = this.GetAnimationCurve();
		for (int i = 0; i < this.m_nResolution; i++)
		{
			float num = (float)i / (float)(this.m_nResolution - 1);
			float num2 = animationCurve.Evaluate(num);
			float num3 = Mathf.Clamp01(num2);
			float num4 = Mathf.Clamp01(-num2);
			this.m_hTexture.SetPixel(i, 0, new Color(num3, num4, num3, num3));
		}
		this.m_hTexture.Apply();
		this.m_bTextureDirty = false;
	}

	// Token: 0x0600070E RID: 1806 RVA: 0x0002D884 File Offset: 0x0002BA84
	public void OnDestroy()
	{
		if (this.m_hTexture != null)
		{
			global::UnityEngine.Object.Destroy(this.m_hTexture);
			this.m_hTexture = null;
		}
		this.m_bTextureDirty = true;
	}

	// Token: 0x04000802 RID: 2050
	private Texture2D m_hTexture;

	// Token: 0x04000803 RID: 2051
	private int m_nResolution = 256;

	// Token: 0x04000804 RID: 2052
	private bool m_bTextureDirty = true;

	// Token: 0x0200029B RID: 667
	public enum CurveUsage
	{
		// Token: 0x04002327 RID: 8999
		Normal,
		// Token: 0x04002328 RID: 9000
		MinusOneToOne,
		// Token: 0x04002329 RID: 9001
		LightAttenuation
	}
}
