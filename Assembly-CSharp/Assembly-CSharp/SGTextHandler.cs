using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200006E RID: 110
[ExecuteInEditMode]
public class SGTextHandler : MonoBehaviour
{
	// Token: 0x060004B4 RID: 1204 RVA: 0x0001E6C5 File Offset: 0x0001C8C5
	public static SGTextHandler.Language GetCurrentLanguage()
	{
		return SGTextHandler.l_nCurrentLanguage;
	}

	// Token: 0x060004B5 RID: 1205 RVA: 0x0001E6CC File Offset: 0x0001C8CC
	public static SGTextHandler.Language GetSystemLanguage()
	{
		return SGLocalizationConfig.GetValidatedLanguage(SGPlatformServices.Instance.GetLanguage());
	}

	// Token: 0x060004B6 RID: 1206 RVA: 0x0001E6DD File Offset: 0x0001C8DD
	public static SGLocalization LoadLocalization(SGTextHandler.Language nLanguage)
	{
		return Resources.Load<SGLocalization>(SGLocalizationConfig.GetLanguageResourcePath(nLanguage));
	}

	// Token: 0x060004B7 RID: 1207 RVA: 0x0001E6EA File Offset: 0x0001C8EA
	public static string GetEmptyTimeStampString()
	{
		return "0000-00-00 00:00";
	}

	// Token: 0x060004B8 RID: 1208 RVA: 0x0001E6F4 File Offset: 0x0001C8F4
	public static string GetTimeStampString(DateTime? dateTime = null)
	{
		if (dateTime == null)
		{
			dateTime = new DateTime?(DateTime.Now);
		}
		return dateTime.Value.ToString("yyyy-MM-dd HH:mm");
	}

	// Token: 0x060004B9 RID: 1209 RVA: 0x0001E72C File Offset: 0x0001C92C
	public static string GetMonthAndDayString(DateTime dateTime)
	{
		int num = dateTime.Month - 1;
		string text = SGTextHandler.l_sMonths[num];
		string text2 = "{0} {1}";
		if (Application.isPlaying)
		{
			text = SGFW.TextHandler.GetText(SGTextHandler.l_sMonthTags[num]);
			switch (SGTextHandler.l_nCurrentLanguage)
			{
			case SGTextHandler.Language.French:
				text = SGTextHandler.l_sMonths_French[num];
				text2 = "{1} {0}";
				break;
			case SGTextHandler.Language.Italian:
				text = SGTextHandler.l_sMonths_Italian[num];
				text2 = "{1} {0}";
				break;
			case SGTextHandler.Language.German:
				text2 = "{1}. {0}";
				break;
			case SGTextHandler.Language.Spanish:
				text = SGTextHandler.l_sMonths_Spanish[num];
				text2 = "{1} de {0}";
				break;
			case SGTextHandler.Language.Spanish_Latam:
				text = SGTextHandler.l_sMonths_Spanish[num];
				text2 = "{1} de {0}";
				break;
			}
		}
		return string.Format(text2, text, dateTime.Day);
	}

	// Token: 0x060004BA RID: 1210 RVA: 0x0001E7EE File Offset: 0x0001C9EE
	public static bool IsForcedNonLocalizedString(string sString)
	{
		return !string.IsNullOrEmpty(sString) && sString[0] == '¤';
	}

	// Token: 0x060004BB RID: 1211 RVA: 0x0001E808 File Offset: 0x0001CA08
	public static bool IsTag(string sString)
	{
		return ((sString != null) ? sString.Length : (-1)) >= 4 && sString[0] == 'S' && sString[1] == 'G' && sString[2] == 'T' && sString[3] == '_';
	}

	// Token: 0x14000001 RID: 1
	// (add) Token: 0x060004BC RID: 1212 RVA: 0x0001E85C File Offset: 0x0001CA5C
	// (remove) Token: 0x060004BD RID: 1213 RVA: 0x0001E894 File Offset: 0x0001CA94
	public event SGTextHandler.OnLanguageChangeHandler OnPreLanguageChanged;

	// Token: 0x14000002 RID: 2
	// (add) Token: 0x060004BE RID: 1214 RVA: 0x0001E8CC File Offset: 0x0001CACC
	// (remove) Token: 0x060004BF RID: 1215 RVA: 0x0001E904 File Offset: 0x0001CB04
	public event SGTextHandler.OnLanguageChangeHandler OnLanguageChanged;

	// Token: 0x14000003 RID: 3
	// (add) Token: 0x060004C0 RID: 1216 RVA: 0x0001E93C File Offset: 0x0001CB3C
	// (remove) Token: 0x060004C1 RID: 1217 RVA: 0x0001E974 File Offset: 0x0001CB74
	public event SGTextHandler.OnLanguageChangeHandler OnPostLanguageChanged;

	// Token: 0x060004C2 RID: 1218 RVA: 0x0001E9A9 File Offset: 0x0001CBA9
	public void AddActiveText(SGText hActiveText)
	{
		this.m_hActiveTexts.Add(hActiveText);
	}

	// Token: 0x060004C3 RID: 1219 RVA: 0x0001E9B7 File Offset: 0x0001CBB7
	public void RemoveActiveText(SGText hActiveText)
	{
		this.m_hActiveTexts.Remove(hActiveText);
	}

	// Token: 0x060004C4 RID: 1220 RVA: 0x0001E9C8 File Offset: 0x0001CBC8
	private void CallLanguageChangeCallbacks()
	{
		SGGlyphCache.OnPreLanguageChanged(this);
		if (this.OnPreLanguageChanged != null)
		{
			this.OnPreLanguageChanged(this);
		}
		if (this.OnLanguageChanged != null)
		{
			this.OnLanguageChanged(this);
		}
		SGGlyphCache.OnPostLanguageChanged(this);
		if (this.OnPostLanguageChanged != null)
		{
			this.OnPostLanguageChanged(this);
		}
		GC.Collect();
	}

	// Token: 0x060004C5 RID: 1221 RVA: 0x0001EA22 File Offset: 0x0001CC22
	public bool HasLocalizationSet()
	{
		return this.m_hLocalization != null;
	}

	// Token: 0x060004C6 RID: 1222 RVA: 0x0001EA30 File Offset: 0x0001CC30
	public void SetLanguage(SGTextHandler.Language nLanguage)
	{
		SGTextHandler.l_nCurrentLanguage = nLanguage;
		SGLocalization sglocalization = Resources.Load<SGLocalization>(SGLocalizationConfig.GetLanguageResourcePath(nLanguage));
		this.SetLocalization(sglocalization);
	}

	// Token: 0x060004C7 RID: 1223 RVA: 0x0001EA58 File Offset: 0x0001CC58
	private void SetLocalization(SGLocalization hLocalization)
	{
		if (this.m_hLocalization != hLocalization)
		{
			if (this.m_hLocalization != null)
			{
				this.m_hLocalization.UnloadResources(hLocalization);
				Resources.UnloadAsset(this.m_hLocalization);
			}
			this.m_hLocalization = hLocalization;
			SGTextHandler.l_nAllowedFontStyle = FontStyle.Normal;
			if (this.m_hLocalization.enableBoldCharacters)
			{
				SGTextHandler.l_nAllowedFontStyle |= FontStyle.Bold;
			}
			if (this.m_hLocalization.enableItalicCharacters)
			{
				SGTextHandler.l_nAllowedFontStyle |= FontStyle.Italic;
			}
			if (this.m_hLocalization != null)
			{
				this.m_hLocalization.OnLanguageApplied();
			}
			this.CallLanguageChangeCallbacks();
		}
	}

	// Token: 0x060004C8 RID: 1224 RVA: 0x0001EAFC File Offset: 0x0001CCFC
	public void OnGlyphsChanged(SGGlyphCache.ChangeTypeFlags nChangeFlags)
	{
		for (SGGlyphString sgglyphString = this.m_hGlyphCaching.m_hActiveGlyphStrings.m_hRoot; sgglyphString != null; sgglyphString = sgglyphString.m_hNextLink)
		{
			sgglyphString.OnGlyphsChanged(nChangeFlags);
		}
	}

	// Token: 0x060004C9 RID: 1225 RVA: 0x0001EB2D File Offset: 0x0001CD2D
	public void BackupPropertyBlock(MaterialPropertyBlock hPropertyBlock)
	{
		this.m_hMeshRenderer.SetPropertyBlock(hPropertyBlock);
	}

	// Token: 0x060004CA RID: 1226 RVA: 0x0001EB3B File Offset: 0x0001CD3B
	public void RestorePropertyBlock(MaterialPropertyBlock hPropertyBlock)
	{
		this.m_hMeshRenderer.GetPropertyBlock(hPropertyBlock);
	}

	// Token: 0x060004CB RID: 1227 RVA: 0x0001EB4C File Offset: 0x0001CD4C
	protected virtual void OnEnable()
	{
		if (this.m_hMeshRenderer == null)
		{
			this.m_hMeshRenderer = base.gameObject.GetOrAddComponent<MeshRenderer>();
			this.m_hMeshRenderer.enabled = false;
		}
		SGSpecialGlyph.InitImageGlyphs();
		SGGlyph.InitPoolsIfNeeded();
		this.GetBlackTextureFullAlpha();
		if (this.m_hRectMaterial == null)
		{
			this.m_hRectMaterial = new Material(Shader.Find("Hidden/GlyphStringCensorShader"));
		}
		if (Application.isPlaying)
		{
			SGDeviceSpecific deviceSpecific = SGFW.DeviceSpecific;
			deviceSpecific.OnResolutionChanged = (SGDeviceSpecific.OnResolutionChangedCallback)Delegate.Combine(deviceSpecific.OnResolutionChanged, new SGDeviceSpecific.OnResolutionChangedCallback(this.OnResolutionChanged));
		}
		Font.textureRebuilt += SGGlyphCache.OnFontTextureRebuilt;
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.OnCameraPreCull));
	}

	// Token: 0x060004CC RID: 1228 RVA: 0x0001EC18 File Offset: 0x0001CE18
	protected virtual void OnDisable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.OnCameraPreCull));
		Font.textureRebuilt -= SGGlyphCache.OnFontTextureRebuilt;
		SGDeviceSpecific deviceSpecific = SGFW.DeviceSpecific;
		deviceSpecific.OnResolutionChanged = (SGDeviceSpecific.OnResolutionChangedCallback)Delegate.Remove(deviceSpecific.OnResolutionChanged, new SGDeviceSpecific.OnResolutionChangedCallback(this.OnResolutionChanged));
	}

	// Token: 0x060004CD RID: 1229 RVA: 0x0001EC7C File Offset: 0x0001CE7C
	public SGLocalization GetLocalizationInstance()
	{
		return this.m_hLocalization;
	}

	// Token: 0x060004CE RID: 1230 RVA: 0x0001EC84 File Offset: 0x0001CE84
	public Texture2D GetBlackTextureFullAlpha()
	{
		if (this.m_hBlackTextureFullAlpha == null)
		{
			this.m_hBlackTextureFullAlpha = new Texture2D(1, 1);
			this.m_hBlackTextureFullAlpha.SetPixel(0, 0, new Color(0f, 0f, 0f, 1f));
			this.m_hBlackTextureFullAlpha.Apply();
		}
		return this.m_hBlackTextureFullAlpha;
	}

	// Token: 0x060004CF RID: 1231 RVA: 0x0001ECE3 File Offset: 0x0001CEE3
	public Material GetRectMaterial()
	{
		if (this.m_hRectMaterial == null)
		{
			this.m_hRectMaterial = new Material(Shader.Find("Hidden/GlyphStringCensorShader"));
		}
		return this.m_hRectMaterial;
	}

	// Token: 0x060004D0 RID: 1232 RVA: 0x0001ED10 File Offset: 0x0001CF10
	private void OnCameraPreCull(Camera hCamera)
	{
		if (hCamera.CompareTag("GameViewCamera"))
		{
			return;
		}
		int cullingMask = hCamera.cullingMask;
		int i = 0;
		int count = this.m_hActiveTexts.Count;
		while (i < count)
		{
			SGText sgtext = this.m_hActiveTexts[i];
			if ((cullingMask & (1 << sgtext.gameObject.layer)) != 0)
			{
				sgtext.Draw(hCamera);
			}
			i++;
		}
	}

	// Token: 0x060004D1 RID: 1233 RVA: 0x0001ED72 File Offset: 0x0001CF72
	protected void OnResolutionChanged()
	{
		SGGlyphCache.OnResolutionChanged_Active();
	}

	// Token: 0x060004D2 RID: 1234 RVA: 0x0001ED79 File Offset: 0x0001CF79
	public void RequestTextInFont_ActiveCaches()
	{
		this.m_hGlyphCaching.m_nRequestTextInFontActiveCacheCount++;
	}

	// Token: 0x060004D3 RID: 1235 RVA: 0x0001ED90 File Offset: 0x0001CF90
	public void RequestTextInFont()
	{
		this.m_hGlyphCaching.m_nRequestTextInFontActiveCacheCount++;
		int i = 0;
		int count = this.m_hGlyphCaching.m_hGlyphCaches.Count;
		while (i < count)
		{
			SGGlyphCache sgglyphCache = this.m_hGlyphCaching.m_hGlyphCaches[i];
			sgglyphCache.RequestCharactersInFont(null);
			sgglyphCache.m_nRequestTextInFontActiveCacheCount = this.m_hGlyphCaching.m_nRequestTextInFontActiveCacheCount;
			i++;
		}
	}

	// Token: 0x060004D4 RID: 1236 RVA: 0x0001EDF6 File Offset: 0x0001CFF6
	public string GetText(string sTag)
	{
		if (SGTextHandler.IsTag(sTag))
		{
			if (this.m_hLocalization == null)
			{
				this.SetLanguage(SGTextHandler.GetSystemLanguage());
			}
			return this.m_hLocalization.GetLocalizedString(sTag);
		}
		return sTag;
	}

	// Token: 0x060004D5 RID: 1237 RVA: 0x0001EE27 File Offset: 0x0001D027
	public Material GetFontMaterial(SGLocalization.FontType nFontType)
	{
		if (this.m_hLocalization == null)
		{
			this.SetLanguage(SGTextHandler.GetSystemLanguage());
		}
		if (this.m_hLocalization != null)
		{
			return this.m_hLocalization.GetFontMaterial(nFontType);
		}
		return null;
	}

	// Token: 0x060004D6 RID: 1238 RVA: 0x0001EE60 File Offset: 0x0001D060
	public static bool BlockFontDistortion()
	{
		SGTextHandler.Language language = SGTextHandler.l_nCurrentLanguage;
		return language == SGTextHandler.Language.Japanese || language - SGTextHandler.Language.Korean <= 2;
	}

	// Token: 0x060004D7 RID: 1239 RVA: 0x0001EE80 File Offset: 0x0001D080
	public Font GetFont(SGLocalization.FontType nFontType)
	{
		if (this.m_hLocalization == null)
		{
			this.SetLanguage(SGTextHandler.GetSystemLanguage());
		}
		if (this.m_hLocalization != null)
		{
			return this.m_hLocalization.GetFont(nFontType);
		}
		return null;
	}

	// Token: 0x060004D8 RID: 1240 RVA: 0x0001EEB7 File Offset: 0x0001D0B7
	public float GetFontSizeScaling(SGLocalization.FontType nFontType)
	{
		if (this.m_hLocalization == null)
		{
			this.SetLanguage(SGTextHandler.GetSystemLanguage());
		}
		if (this.m_hLocalization != null)
		{
			return this.m_hLocalization.GetFontSizeScaling(nFontType);
		}
		return 1f;
	}

	// Token: 0x060004D9 RID: 1241 RVA: 0x0001EEF2 File Offset: 0x0001D0F2
	public float GetLineHeightScaling(SGLocalization.FontType nFontType)
	{
		if (this.m_hLocalization == null)
		{
			this.SetLanguage(SGTextHandler.GetSystemLanguage());
		}
		if (this.m_hLocalization != null)
		{
			return this.m_hLocalization.GetLineHeightScaling(nFontType);
		}
		return 1.12f;
	}

	// Token: 0x060004DA RID: 1242 RVA: 0x0001EF2D File Offset: 0x0001D12D
	public float GetLineHeightScalingFromFont(SGLocalization.FontType nFontType)
	{
		if (this.m_hLocalization == null)
		{
			this.SetLanguage(SGTextHandler.GetSystemLanguage());
		}
		if (this.m_hLocalization != null)
		{
			return this.m_hLocalization.GetLineHeightScalingFromFont(nFontType);
		}
		return 1.12f;
	}

	// Token: 0x060004DB RID: 1243 RVA: 0x0001EF68 File Offset: 0x0001D168
	private void OnDestroy()
	{
		SGHelpers.SmartDestroy<Material>(ref this.m_hRectMaterial);
	}

	// Token: 0x0400067A RID: 1658
	public static SGTextHandler.Language l_nCurrentLanguage = SGTextHandler.Language.English;

	// Token: 0x0400067B RID: 1659
	private static string[] l_sMonths = new string[]
	{
		"January", "February", "March", "April", "May", "June", "July", "August", "September", "October",
		"November", "December"
	};

	// Token: 0x0400067C RID: 1660
	public static readonly string[] l_sMonthTags = new string[]
	{
		"SGT_MONTH_JANUARY", "SGT_MONTH_FEBRUARY", "SGT_MONTH_MARCH", "SGT_MONTH_APRIL", "SGT_MONTH_MAY", "SGT_MONTH_JUNE", "SGT_MONTH_JULY", "SGT_MONTH_AUGUST", "SGT_MONTH_SEPTEMBER", "SGT_MONTH_OCTOBER",
		"SGT_MONTH_NOVEMBER", "SGT_MONTH_DECEMBER"
	};

	// Token: 0x0400067D RID: 1661
	private static string[] l_sMonths_French = new string[]
	{
		"janvier", "février", "mars", "avril", "mai", "juin", "juillet", "août", "septembre", "octobre",
		"novembre", "décembre"
	};

	// Token: 0x0400067E RID: 1662
	private static string[] l_sMonths_Spanish = new string[]
	{
		"enero", "febrero", "marzo", "abril", "mayo", "junio", "julio", "agosto", "septiembre", "octubre",
		"noviembre", "diciembre"
	};

	// Token: 0x0400067F RID: 1663
	private static string[] l_sMonths_Italian = new string[]
	{
		"gennaio", "febbraio", "marzo", "aprile", "maggio", "giugno", "luglio", "agosto", "settembre", "ottobre",
		"novembre", "dicembre"
	};

	// Token: 0x04000680 RID: 1664
	public const char NonLocalizedStringMarker = '¤';

	// Token: 0x04000681 RID: 1665
	public static readonly string NonLocalizedStringMarker_AsString = '¤'.ToString();

	// Token: 0x04000682 RID: 1666
	protected SGLocalization m_hLocalization;

	// Token: 0x04000686 RID: 1670
	public SGTextHandler.GlyphCaching m_hGlyphCaching = new SGTextHandler.GlyphCaching();

	// Token: 0x04000687 RID: 1671
	private List<SGText> m_hActiveTexts = new List<SGText>();

	// Token: 0x04000688 RID: 1672
	public static FontStyle l_nAllowedFontStyle = FontStyle.BoldAndItalic;

	// Token: 0x04000689 RID: 1673
	private Material m_hRectMaterial;

	// Token: 0x0400068A RID: 1674
	protected MeshRenderer m_hMeshRenderer;

	// Token: 0x0400068B RID: 1675
	private Texture2D m_hBlackTextureFullAlpha;

	// Token: 0x0200025E RID: 606
	public class GlyphCaching
	{
		// Token: 0x06001BBD RID: 7101 RVA: 0x000E4198 File Offset: 0x000E2398
		public void UpdateAutoReleaseCaches()
		{
			for (int i = this.m_hAutoReleaseCaches.Count - 1; i >= 0; i--)
			{
				SGGlyphCache sgglyphCache = this.m_hAutoReleaseCaches[i];
				if (sgglyphCache.IsActive())
				{
					sgglyphCache.m_nAutoReleaseCounter = 5;
				}
				else
				{
					SGGlyphCache sgglyphCache2 = sgglyphCache;
					int num = sgglyphCache2.m_nAutoReleaseCounter - 1;
					sgglyphCache2.m_nAutoReleaseCounter = num;
					if (num < 0)
					{
						sgglyphCache.ReleaseKeepAliveCache();
						this.m_hAutoReleaseCaches.RemoveAt(i);
					}
				}
			}
		}

		// Token: 0x06001BBE RID: 7102 RVA: 0x000E4204 File Offset: 0x000E2404
		public SGGlyphString GetGlyphString()
		{
			SGGlyphString sgglyphString = this.m_hGlyphStringCache.Pop();
			this.m_hActiveGlyphStrings.Push(sgglyphString);
			return sgglyphString;
		}

		// Token: 0x06001BBF RID: 7103 RVA: 0x000E422A File Offset: 0x000E242A
		public void ReturnGlyphString(SGGlyphString hGlyphString)
		{
			this.m_hActiveGlyphStrings.Remove(hGlyphString);
			this.m_hGlyphStringCache.Push(hGlyphString);
		}

		// Token: 0x06001BC0 RID: 7104 RVA: 0x000E4244 File Offset: 0x000E2444
		public void WarmupMaterialBlockCache(int nCount)
		{
			for (int i = 0; i < nCount; i++)
			{
				this.m_hMaterialPropertyBlockInstances.Push(new MaterialPropertyBlock());
			}
		}

		// Token: 0x06001BC1 RID: 7105 RVA: 0x000E4270 File Offset: 0x000E2470
		public MaterialPropertyBlock GetMaterialPropertyBlock()
		{
			if (this.m_hMaterialPropertyBlockInstances.Count == 0)
			{
				for (int i = 0; i < 8; i++)
				{
					this.m_hMaterialPropertyBlockInstances.Push(new MaterialPropertyBlock());
				}
			}
			return this.m_hMaterialPropertyBlockInstances.Pop();
		}

		// Token: 0x06001BC2 RID: 7106 RVA: 0x000E42B1 File Offset: 0x000E24B1
		public void ReturnMaterialPropertyBlock(MaterialPropertyBlock hBlock)
		{
			hBlock.Clear();
			this.m_hMaterialPropertyBlockInstances.Push(hBlock);
		}

		// Token: 0x040021A3 RID: 8611
		public List<SGGlyphCache> m_hTempGlyphCacheList = new List<SGGlyphCache>();

		// Token: 0x040021A4 RID: 8612
		public List<SGGlyphMesh.MaterialCache> m_hMaterialCaches = new List<SGGlyphMesh.MaterialCache>(16);

		// Token: 0x040021A5 RID: 8613
		public SGGlyphMesh.LinkedStack m_hCachedMeshInstances = new SGGlyphMesh.LinkedStack(256);

		// Token: 0x040021A6 RID: 8614
		private Stack<MaterialPropertyBlock> m_hMaterialPropertyBlockInstances = new Stack<MaterialPropertyBlock>(256);

		// Token: 0x040021A7 RID: 8615
		public List<SGGlyphCache> m_hGlyphCaches = new List<SGGlyphCache>(16);

		// Token: 0x040021A8 RID: 8616
		public List<SGGlyphCache> m_hAutoReleaseCaches = new List<SGGlyphCache>(8);

		// Token: 0x040021A9 RID: 8617
		public SGGlyphString.LinkedStack m_hActiveGlyphStrings;

		// Token: 0x040021AA RID: 8618
		public SGGlyphString.LinkedStack m_hGlyphStringCache = new SGGlyphString.LinkedStack(256);

		// Token: 0x040021AB RID: 8619
		public int m_nRequestTextInFontActiveCacheCount;
	}

	// Token: 0x0200025F RID: 607
	public enum Language
	{
		// Token: 0x040021AD RID: 8621
		Invalid = -1,
		// Token: 0x040021AE RID: 8622
		English,
		// Token: 0x040021AF RID: 8623
		French,
		// Token: 0x040021B0 RID: 8624
		Italian,
		// Token: 0x040021B1 RID: 8625
		German,
		// Token: 0x040021B2 RID: 8626
		Spanish,
		// Token: 0x040021B3 RID: 8627
		Japanese,
		// Token: 0x040021B4 RID: 8628
		Spanish_Latam,
		// Token: 0x040021B5 RID: 8629
		Korean,
		// Token: 0x040021B6 RID: 8630
		Traditional_Chinese,
		// Token: 0x040021B7 RID: 8631
		Simplified_Chinese,
		// Token: 0x040021B8 RID: 8632
		Swedish = 1000
	}

	// Token: 0x02000260 RID: 608
	// (Invoke) Token: 0x06001BC5 RID: 7109
	public delegate void OnLanguageChangeHandler(SGTextHandler hTextHandler);
}
