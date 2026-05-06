using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x0200007E RID: 126
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class BlurPostEffect : MonoBehaviour, SGPostProcessingBlur.BlurPostEffectInfo.Interface
{
	// Token: 0x060005E7 RID: 1511 RVA: 0x00027678 File Offset: 0x00025878
	public string GetQualityDisplayString()
	{
		switch (this.GetQuality())
		{
		case BlurPostEffect.Quality.EvenEvenLower:
			return "EvenEvenLower";
		case BlurPostEffect.Quality.EvenLower:
			return "EvenLower";
		case BlurPostEffect.Quality.Low:
			return "Low";
		default:
			return "Disabled";
		}
	}

	// Token: 0x060005E8 RID: 1512 RVA: 0x000276BC File Offset: 0x000258BC
	public string GetQualityKeyword()
	{
		switch (this.GetQuality())
		{
		case BlurPostEffect.Quality.EvenEvenLower:
			return "QUALITY_EVEN_EVEN_LOWER";
		case BlurPostEffect.Quality.EvenLower:
			return "QUALITY_EVEN_LOWER";
		case BlurPostEffect.Quality.Low:
			return "QUALITY_LOW";
		default:
			return "";
		}
	}

	// Token: 0x060005E9 RID: 1513 RVA: 0x000276FE File Offset: 0x000258FE
	public int GetNumSamples()
	{
		return this.m_nNumSamples;
	}

	// Token: 0x060005EA RID: 1514 RVA: 0x00027706 File Offset: 0x00025906
	public SGPostProcessingBlur.BlurPostEffectInfo.BlurMode GetBlurMode()
	{
		return this.m_nBlurMode;
	}

	// Token: 0x060005EB RID: 1515 RVA: 0x0002770E File Offset: 0x0002590E
	public bool UsePostProcessingBlur()
	{
		return this.WantPostProcessingStackBlur() && this.m_nBlurMode > SGPostProcessingBlur.BlurPostEffectInfo.BlurMode.None;
	}

	// Token: 0x060005EC RID: 1516 RVA: 0x00027723 File Offset: 0x00025923
	public float GetBlurSize()
	{
		return this.blurSize + this.m_fAdditiveBlur;
	}

	// Token: 0x060005ED RID: 1517 RVA: 0x00027732 File Offset: 0x00025932
	public void GetPassData(bool bHorizontal, float fStandardDeviation, float fWidth, float fHeight, ref Vector4[] vBlurDataOut)
	{
		BlurPostEffect.GetPassData_Internal(bHorizontal, this.m_nNumSamples, fStandardDeviation, this.GetBlurSize(), fWidth, fHeight, ref vBlurDataOut);
	}

	// Token: 0x060005EE RID: 1518 RVA: 0x0002774C File Offset: 0x0002594C
	public bool WantPostProcessingStackBlur()
	{
		return this.m_hGlobalRenderSettings != null && this.m_hGlobalRenderSettings.usePostProcessingStackBlur;
	}

	// Token: 0x060005EF RID: 1519 RVA: 0x0002776C File Offset: 0x0002596C
	public void SetAdditiveGameViewBlur(float fAdditiveBlur)
	{
		this.m_fAdditiveBlur = fAdditiveBlur;
	}

	// Token: 0x060005F0 RID: 1520 RVA: 0x00027778 File Offset: 0x00025978
	public void Init()
	{
		if (this.m_hMaterial == null)
		{
			this.m_hMaterial = new Material(Shader.Find("Hidden/SGBlur"));
		}
		if (this.m_hCamera == null)
		{
			this.m_hCamera = base.GetComponent<Camera>();
		}
		if (this.m_hGlobalRenderSettings == null)
		{
			this.m_hGlobalRenderSettings = SGGlobalRenderSettings.GetInstance();
		}
		this.m_hCamera.TryGetComponent<GameViewPostEffect>(out this.m_hGameViewPostEffect);
		this.UpdateQuality();
	}

	// Token: 0x060005F1 RID: 1521 RVA: 0x000277F3 File Offset: 0x000259F3
	private void OnEnable()
	{
		this.m_bTargetedGameView = this.IsGameViewTarget();
		this.Init();
	}

	// Token: 0x060005F2 RID: 1522 RVA: 0x00027807 File Offset: 0x00025A07
	private bool IsGameViewTarget()
	{
		return this.targetsGameView && !BlurPostEffect.l_bUIElementBlocksGameViewTargetOptimization;
	}

	// Token: 0x060005F3 RID: 1523 RVA: 0x0002781B File Offset: 0x00025A1B
	private void OnDestroy()
	{
		if (this.m_hMaterial == null)
		{
			if (Application.isPlaying)
			{
				global::UnityEngine.Object.Destroy(this.m_hMaterial);
				return;
			}
			global::UnityEngine.Object.DestroyImmediate(this.m_hMaterial);
		}
	}

	// Token: 0x060005F4 RID: 1524 RVA: 0x00027849 File Offset: 0x00025A49
	private void OnDisable()
	{
		if (this.m_bTargetedGameView)
		{
			SGGameView.GetInstance().SetBlurQuality(BlurPostEffect.Quality.Disabled, this.GetQualityKeyword());
		}
		this.m_bTargetedGameView = false;
	}

	// Token: 0x060005F5 RID: 1525 RVA: 0x00027870 File Offset: 0x00025A70
	private static void GetPassData_Internal(bool bHorizontal, int nNumSamples, float fStandardDeviation, float fBlurSize, float fWidth, float fHeight, ref Vector4[] vBlurDataOut)
	{
		float num = fStandardDeviation * fStandardDeviation;
		float num2 = (bHorizontal ? (fHeight / fWidth) : 1f);
		float num3 = fHeight * (1080f / fHeight);
		float num4 = 0f;
		for (int i = 0; i < nNumSamples; i++)
		{
			float num5 = ((float)i / ((float)nNumSamples - 1f) - 0.5f) * (fBlurSize / num3) * num2;
			Vector4 zero = Vector4.zero;
			if (bHorizontal)
			{
				zero.x = num5;
			}
			else
			{
				zero.y = num5;
			}
			zero.z = 1f / Mathf.Sqrt(6.2831855f * num) * Mathf.Pow(2.7182817f, -(num5 * num5 / (2f * num)));
			vBlurDataOut[i] = zero;
			num4 += zero.z;
		}
		Vector4 vector = vBlurDataOut[0];
		vector.w = num4;
		vBlurDataOut[0] = vector;
		vector = vBlurDataOut[1];
		vector.w = 1f / num4;
		vBlurDataOut[1] = vector;
	}

	// Token: 0x060005F6 RID: 1526 RVA: 0x0002797C File Offset: 0x00025B7C
	private void SetupPass(bool bHorizontal)
	{
		this.GetPassData(bHorizontal, this.standardDeviation, (float)this.m_hCamera.pixelWidth, (float)this.m_hCamera.pixelHeight, ref this.m_vBlurData);
		this.m_hMaterial.SetVectorArray("_BlurData", this.m_vBlurData);
	}

	// Token: 0x060005F7 RID: 1527 RVA: 0x000279CA File Offset: 0x00025BCA
	public void SetupPass(bool bHorizontal, Material hTargetMaterial)
	{
		this.GetPassData(bHorizontal, this.standardDeviation, (float)this.m_hCamera.pixelWidth, (float)this.m_hCamera.pixelHeight, ref this.m_vBlurData);
		hTargetMaterial.SetVectorArray("_BlurData", this.m_vBlurData);
	}

	// Token: 0x060005F8 RID: 1528 RVA: 0x00027A08 File Offset: 0x00025C08
	private void UpdateQuality()
	{
		if (this.m_hMaterial != null)
		{
			switch (this.GetQuality())
			{
			case BlurPostEffect.Quality.EvenEvenLower:
				this.m_nNumSamples = 4;
				this.m_hMaterial.EnableKeyword("QUALITY_EVEN_EVEN_LOWER");
				return;
			case BlurPostEffect.Quality.EvenLower:
				this.m_nNumSamples = 6;
				this.m_hMaterial.EnableKeyword("QUALITY_EVEN_LOWER");
				return;
			case BlurPostEffect.Quality.Low:
				this.m_nNumSamples = 8;
				this.m_hMaterial.EnableKeyword("QUALITY_LOW");
				break;
			default:
				return;
			}
		}
	}

	// Token: 0x060005F9 RID: 1529 RVA: 0x00027A88 File Offset: 0x00025C88
	public BlurPostEffect.Quality GetQuality()
	{
		float num = this.GetBlurSize();
		if (num <= 0f)
		{
			return BlurPostEffect.Quality.Disabled;
		}
		BlurPostEffect.Quality quality = this.quality;
		if (Application.isPlaying && this.m_hGlobalRenderSettings != null)
		{
			if (num < this.m_hGlobalRenderSettings.evenEvenLowerBlurCutOff)
			{
				quality = BlurPostEffect.Quality.EvenEvenLower;
			}
			else if (num < this.m_hGlobalRenderSettings.evenLowerBlurCutOff)
			{
				quality = BlurPostEffect.Quality.EvenLower;
			}
			if (this.m_hGameViewPostEffect != null && SGFW.DeviceSpecific.MINIVIEW_RESOLUTION == GameplaySettings.MiniViewResolution.VeryLow)
			{
				switch (quality)
				{
				case BlurPostEffect.Quality.EvenEvenLower:
					quality = BlurPostEffect.Quality.Disabled;
					break;
				case BlurPostEffect.Quality.EvenLower:
					quality = BlurPostEffect.Quality.EvenEvenLower;
					break;
				case BlurPostEffect.Quality.Low:
					quality = BlurPostEffect.Quality.EvenLower;
					break;
				}
			}
		}
		return quality;
	}

	// Token: 0x060005FA RID: 1530 RVA: 0x00027B2C File Offset: 0x00025D2C
	public bool PrepareFrameCheckEnabled()
	{
		this.UpdateQuality();
		bool flag = this.standardDeviation != 0f && this.GetBlurSize() > 0f && this.GetQuality() != BlurPostEffect.Quality.Disabled;
		if (this.WantPostProcessingStackBlur())
		{
			this.m_bTargetedGameView = false;
			SGGameView sggameView = ((this.targetsGameView && Application.isPlaying) ? SGGameView.GetInstance() : null);
			if (sggameView != null && this.targetsGameView)
			{
				sggameView.SetBlurQuality(BlurPostEffect.Quality.Disabled, this.GetQualityKeyword());
			}
			if (flag)
			{
				this.m_nBlurMode = SGPostProcessingBlur.BlurPostEffectInfo.BlurMode.Horizontal;
				if (BlurPostEffect.l_bUIElementBlocksGameViewTargetOptimization || !this.targetsGameView)
				{
					if (this.m_hGameViewPostEffect == null)
					{
						this.m_nBlurMode |= SGPostProcessingBlur.BlurPostEffectInfo.BlurMode.Vertical;
					}
					if (sggameView != null)
					{
						sggameView.SetBlurQuality(BlurPostEffect.Quality.Disabled, this.GetQualityKeyword());
					}
				}
				else if (sggameView != null)
				{
					sggameView.SetBlurQuality(this.GetQuality(), this.GetQualityKeyword());
					this.SetupPass(false);
					sggameView.SetBlurResolveParams(this.m_vBlurData);
				}
			}
			return false;
		}
		this.m_nBlurMode = SGPostProcessingBlur.BlurPostEffectInfo.BlurMode.None;
		return flag;
	}

	// Token: 0x060005FB RID: 1531 RVA: 0x00027C30 File Offset: 0x00025E30
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		bool flag = this.IsGameViewTarget();
		if (this.m_bTargetedGameView && !flag)
		{
			SGGameView.GetInstance().SetBlurQuality(BlurPostEffect.Quality.Disabled, this.GetQualityKeyword());
		}
		this.m_bTargetedGameView = flag;
		if (this.standardDeviation == 0f || this.GetBlurSize() <= 0f || this.GetQuality() == BlurPostEffect.Quality.Disabled)
		{
			if (flag)
			{
				SGGameView.GetInstance().SetBlurQuality(BlurPostEffect.Quality.Disabled, this.GetQualityKeyword());
			}
			Graphics.Blit(source, destination);
			return;
		}
		if (this.m_hMaterial == null)
		{
			this.m_hMaterial = new Material(Shader.Find("Hidden/SGBlur"));
		}
		if (this.m_hCamera == null)
		{
			this.m_hCamera = base.GetComponent<Camera>();
		}
		this.m_hMaterial.DisableKeyword("QUALITY_EVEN_EVEN_LOWER");
		this.m_hMaterial.DisableKeyword("QUALITY_EVEN_LOWER");
		this.m_hMaterial.DisableKeyword("QUALITY_LOW");
		this.m_hMaterial.DisableKeyword("QUALITY_MEDIUM");
		this.m_hMaterial.DisableKeyword("QUALITY_HIGH");
		this.UpdateQuality();
		if (flag)
		{
			this.SetupPass(true);
			Graphics.Blit(source, destination, this.m_hMaterial);
			this.SetupPass(false);
			SGGameView instance = SGGameView.GetInstance();
			instance.SetBlurQuality(this.GetQuality(), this.GetQualityKeyword());
			instance.SetBlurResolveParams(this.m_vBlurData);
			return;
		}
		RenderTexture temporary = RenderTexture.GetTemporary(source.width, source.height, 0, source.format);
		this.SetupPass(true);
		Graphics.Blit(source, temporary, this.m_hMaterial);
		this.SetupPass(false);
		Graphics.Blit(temporary, destination, this.m_hMaterial);
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x04000729 RID: 1833
	private const float CONSTANT_EULER = 2.7182817f;

	// Token: 0x0400072A RID: 1834
	public BlurPostEffect.Quality quality;

	// Token: 0x0400072B RID: 1835
	public float standardDeviation = 1f;

	// Token: 0x0400072C RID: 1836
	public float blurSize = 2f;

	// Token: 0x0400072D RID: 1837
	public bool targetsGameView = true;

	// Token: 0x0400072E RID: 1838
	private bool m_bTargetedGameView;

	// Token: 0x0400072F RID: 1839
	private Material m_hMaterial;

	// Token: 0x04000730 RID: 1840
	private Camera m_hCamera;

	// Token: 0x04000731 RID: 1841
	[NonSerialized]
	private Vector4[] m_vBlurData = new Vector4[32];

	// Token: 0x04000732 RID: 1842
	[NonSerialized]
	private int m_nNumSamples = 16;

	// Token: 0x04000733 RID: 1843
	private float m_fAdditiveBlur;

	// Token: 0x04000734 RID: 1844
	private SGPostProcessingBlur.BlurPostEffectInfo.BlurMode m_nBlurMode = (SGPostProcessingBlur.BlurPostEffectInfo.BlurMode)3;

	// Token: 0x04000735 RID: 1845
	private SGGlobalRenderSettings m_hGlobalRenderSettings;

	// Token: 0x04000736 RID: 1846
	private GameViewPostEffect m_hGameViewPostEffect;

	// Token: 0x04000737 RID: 1847
	public static bool l_bUIElementBlocksGameViewTargetOptimization;

	// Token: 0x0200027A RID: 634
	public enum Quality
	{
		// Token: 0x0400224F RID: 8783
		Disabled = -1000,
		// Token: 0x04002250 RID: 8784
		EvenEvenLower = -2,
		// Token: 0x04002251 RID: 8785
		EvenLower,
		// Token: 0x04002252 RID: 8786
		Low
	}
}
