using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000060 RID: 96
public class SGGlyphCache
{
	// Token: 0x060003C9 RID: 969 RVA: 0x00017ADC File Offset: 0x00015CDC
	public static SGGlyphCache RegisterGlyphCache(SGLocalization.FontType nFontType, SGGlyphCache.FontScaling nFontScaling)
	{
		SGTextHandler.GlyphCaching hGlyphCaching = SGFW.TextHandler.m_hGlyphCaching;
		int i = 0;
		int count = hGlyphCaching.m_hGlyphCaches.Count;
		while (i < count)
		{
			SGGlyphCache sgglyphCache = hGlyphCaching.m_hGlyphCaches[i];
			if (sgglyphCache.IsGlyphCacheOfType(nFontType, nFontScaling))
			{
				if (sgglyphCache.m_nRequestTextInFontActiveCacheCount != hGlyphCaching.m_nRequestTextInFontActiveCacheCount)
				{
					sgglyphCache.m_nRequestTextInFontActiveCacheCount = hGlyphCaching.m_nRequestTextInFontActiveCacheCount;
					sgglyphCache.RequestCharactersInFont(null);
				}
				sgglyphCache.ApplyPendingChanges();
				if ((sgglyphCache.m_nFontScaling & (SGGlyphCache.FontScaling)7936) != SGGlyphCache.FontScaling.Static && sgglyphCache.m_nAutoReleaseCounter < 0)
				{
					sgglyphCache.m_nAutoReleaseCounter = 5;
					hGlyphCaching.m_hAutoReleaseCaches.Add(sgglyphCache);
				}
				sgglyphCache.m_nInstanceCount++;
				return sgglyphCache;
			}
			i++;
		}
		SGGlyphCache sgglyphCache2 = new SGGlyphCache(nFontType, nFontScaling);
		sgglyphCache2.m_nInstanceCount++;
		hGlyphCaching.m_hGlyphCaches.Add(sgglyphCache2);
		if ((sgglyphCache2.m_nFontScaling & (SGGlyphCache.FontScaling)7936) != SGGlyphCache.FontScaling.Static)
		{
			sgglyphCache2.m_nAutoReleaseCounter = 5;
			hGlyphCaching.m_hAutoReleaseCaches.Add(sgglyphCache2);
		}
		return sgglyphCache2;
	}

	// Token: 0x060003CA RID: 970 RVA: 0x00017BDC File Offset: 0x00015DDC
	public static void OnResolutionChanged_Active()
	{
		SGTextHandler.GlyphCaching hGlyphCaching = SGFW.TextHandler.m_hGlyphCaching;
		hGlyphCaching.m_nRequestTextInFontActiveCacheCount++;
		SGGlyphCache.l_nPendingChangeFlags = (SGGlyphCache.ChangeTypeFlags)3;
		bool flag = true;
		SGGlyphCache.l_hTempFontList.Clear();
		List<SGGlyphCache> hTempGlyphCacheList = hGlyphCaching.m_hTempGlyphCacheList;
		for (SGGlyphString sgglyphString = hGlyphCaching.m_hActiveGlyphStrings.m_hRoot; sgglyphString != null; sgglyphString = sgglyphString.m_hNextLink)
		{
			SGGlyphCache glyphCache = sgglyphString.GetGlyphCache();
			if (glyphCache != null && glyphCache.NeedsResolutionRefresh() && glyphCache.m_nRequestTextInFontActiveCacheCount != hGlyphCaching.m_nRequestTextInFontActiveCacheCount)
			{
				hTempGlyphCacheList.Add(glyphCache);
				glyphCache.SetDirty();
				if (flag)
				{
					SGGlyphCache.l_hTempFontList.AddUnique(glyphCache.GetFont());
				}
				glyphCache.m_nRequestTextInFontActiveCacheCount = hGlyphCaching.m_nRequestTextInFontActiveCacheCount;
			}
		}
		if (flag)
		{
			int i = 0;
			int count = hGlyphCaching.m_hGlyphCaches.Count;
			while (i < count)
			{
				SGGlyphCache sgglyphCache = hGlyphCaching.m_hGlyphCaches[i];
				if (sgglyphCache.m_nRequestTextInFontActiveCacheCount != hGlyphCaching.m_nRequestTextInFontActiveCacheCount && SGGlyphCache.l_hTempFontList.Contains(sgglyphCache.GetFont()))
				{
					sgglyphCache.SetDirty();
				}
				i++;
			}
		}
		else
		{
			int j = 0;
			int count2 = hGlyphCaching.m_hGlyphCaches.Count;
			while (j < count2)
			{
				SGGlyphCache sgglyphCache2 = hGlyphCaching.m_hGlyphCaches[j];
				if (sgglyphCache2.NeedsResolutionRefresh())
				{
					sgglyphCache2.SetDirty();
				}
				j++;
			}
		}
		SGGlyphCache.l_hTempFontList.Clear();
		int k = 0;
		int count3 = hTempGlyphCacheList.Count;
		while (k < count3)
		{
			hTempGlyphCacheList[k].RequestCharactersInFont(null);
			k++;
		}
		int l = 0;
		int count4 = hTempGlyphCacheList.Count;
		while (l < count4)
		{
			hTempGlyphCacheList[l].ApplyPendingChanges();
			l++;
		}
		hTempGlyphCacheList.Clear();
		SGGlyphCache.PostChangeFlags();
	}

	// Token: 0x060003CB RID: 971 RVA: 0x00017D84 File Offset: 0x00015F84
	public static void OnFontTextureRebuilt(Font hFont)
	{
		SGTextHandler.GlyphCaching hGlyphCaching = SGFW.TextHandler.m_hGlyphCaching;
		SGGlyphMesh.MaterialCache.RebuildTextureReferences();
		SGGlyphCache.l_nPendingChangeFlags |= SGGlyphCache.ChangeTypeFlags.FontTextureRebuilt;
		if ((SGGlyphCache.l_nPendingChangeFlags & SGGlyphCache.ChangeTypeFlags.ResolutionChanged) != SGGlyphCache.ChangeTypeFlags.None)
		{
			int i = 0;
			int count = hGlyphCaching.m_hGlyphCaches.Count;
			while (i < count)
			{
				SGGlyphCache sgglyphCache = hGlyphCaching.m_hGlyphCaches[i];
				if (sgglyphCache.GetFont() == hFont)
				{
					sgglyphCache.SetDirty();
				}
				i++;
			}
			SGGlyphCache.l_nPendingChangeFlags |= SGGlyphCache.ChangeTypeFlags.GlyphsUpdated;
			return;
		}
		SGGlyphCache.l_nFontTextureRecursion++;
		int j = 0;
		int count2 = hGlyphCaching.m_hGlyphCaches.Count;
		while (j < count2)
		{
			SGGlyphCache sgglyphCache2 = hGlyphCaching.m_hGlyphCaches[j];
			if (sgglyphCache2.GetFont() == hFont)
			{
				sgglyphCache2.SetDirty();
				if (sgglyphCache2.IsActive())
				{
					sgglyphCache2.RequestCharactersInFont(null);
				}
			}
			j++;
		}
		SGGlyphCache.l_nFontTextureRecursion--;
		if (SGGlyphCache.l_nFontTextureRecursion == 0)
		{
			for (SGGlyphString sgglyphString = hGlyphCaching.m_hActiveGlyphStrings.m_hRoot; sgglyphString != null; sgglyphString = sgglyphString.m_hNextLink)
			{
				SGGlyphCache glyphCache = sgglyphString.GetGlyphCache();
				if (glyphCache != null)
				{
					glyphCache.ApplyPendingChanges();
				}
			}
			SGGlyphCache.l_nPendingChangeFlags |= SGGlyphCache.ChangeTypeFlags.GlyphsUpdated;
			if (!SGGlyphCache.l_bIsInLanguageChange)
			{
				SGGlyphCache.PostChangeFlags();
			}
		}
	}

	// Token: 0x060003CC RID: 972 RVA: 0x00017EBC File Offset: 0x000160BC
	public static void OnPreLanguageChanged(SGTextHandler hTextHandler)
	{
		SGTextHandler.GlyphCaching hGlyphCaching = hTextHandler.m_hGlyphCaching;
		SGGlyphCache.InvalidateUnscaledCharacterInfoCache();
		int i = 0;
		int count = hGlyphCaching.m_hAutoReleaseCaches.Count;
		while (i < count)
		{
			hGlyphCaching.m_hAutoReleaseCaches[i].m_nAutoReleaseCounter = -1;
			i++;
		}
		hGlyphCaching.m_hAutoReleaseCaches.Clear();
		SGGlyphCache.l_bIsInLanguageChange = true;
		int j = 0;
		int count2 = hGlyphCaching.m_hGlyphCaches.Count;
		while (j < count2)
		{
			hGlyphCaching.m_hGlyphCaches[j].PrepareLanguageChange();
			j++;
		}
		SGGlyphCache.InitCacheData(hTextHandler);
		DocumentAssetRenderer.GlobalOnPreLanguageChange();
		UIElement_DocumentAssetRenderer.GlobalOnPreLanguageChange();
		SGGlyphCache.l_nPendingChangeFlags |= SGGlyphCache.ChangeTypeFlags.GlyphsInvalidated;
		SGGlyphCache.PostChangeFlags();
	}

	// Token: 0x060003CD RID: 973 RVA: 0x00017F5C File Offset: 0x0001615C
	private static void InitCacheData(SGTextHandler hTextHandler)
	{
		SGLocalization localizationInstance = hTextHandler.GetLocalizationInstance();
		if (localizationInstance != null && localizationInstance.localizationCache != null)
		{
			SGLocalizationCache localizationCache = localizationInstance.localizationCache;
			int i = 0;
			int count = localizationCache.unscaledCharacterCache.Count;
			while (i < count)
			{
				SGLocalizationCache.FontAndUnscaledCharacterInfo fontAndUnscaledCharacterInfo = localizationCache.unscaledCharacterCache[i];
				Dictionary<uint, CharacterInfo> cachedUnscaledCharacterInfoLookup = SGGlyphCache.GetCachedUnscaledCharacterInfoLookup(fontAndUnscaledCharacterInfo.font);
				int j = 0;
				int count2 = fontAndUnscaledCharacterInfo.unscaledCharacterInfos.Count;
				while (j < count2)
				{
					SGLocalizationCache.CachedUnscaledCharacterInfo cachedUnscaledCharacterInfo = fontAndUnscaledCharacterInfo.unscaledCharacterInfos[j];
					cachedUnscaledCharacterInfoLookup.Add(cachedUnscaledCharacterInfo.key, cachedUnscaledCharacterInfo.GetCharacterInfo());
					j++;
				}
				i++;
			}
			int k = 0;
			int count3 = localizationCache.cacheWarmup.Count;
			while (k < count3)
			{
				localizationCache.cacheWarmup[k].RuntimeWarmup();
				k++;
			}
		}
	}

	// Token: 0x060003CE RID: 974 RVA: 0x0001803C File Offset: 0x0001623C
	public static void OnPostLanguageChanged(SGTextHandler hTextHandler)
	{
		SGGlyphCache.l_bIsInLanguageChange = false;
		SGGlyphCache.PostChangeFlags();
	}

	// Token: 0x060003CF RID: 975 RVA: 0x0001804C File Offset: 0x0001624C
	private static void PostChangeFlags()
	{
		if (SGGlyphCache.l_nPendingChangeFlags != SGGlyphCache.ChangeTypeFlags.None)
		{
			SGTextHandler textHandler = SGFW.TextHandler;
			SGGlyphCache.ChangeTypeFlags changeTypeFlags = SGGlyphCache.l_nPendingChangeFlags;
			SGGlyphCache.l_nPendingChangeFlags = SGGlyphCache.ChangeTypeFlags.None;
			textHandler.OnGlyphsChanged(changeTypeFlags);
		}
	}

	// Token: 0x060003D0 RID: 976 RVA: 0x00018077 File Offset: 0x00016277
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static uint EncodeSizeKey(int nFontSize, FontStyle nFontType)
	{
		return (uint)((4095 & nFontSize) | (int)((int)nFontType << 12));
	}

	// Token: 0x060003D1 RID: 977 RVA: 0x00018085 File Offset: 0x00016285
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void DecodeSizeKey(uint nKey, out int nFontSize, out FontStyle nFontStype)
	{
		nFontSize = (int)(4095U & nKey);
		nFontStype = (FontStyle)((61440U & nKey) >> 12);
	}

	// Token: 0x060003D2 RID: 978 RVA: 0x0001809C File Offset: 0x0001629C
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static uint EncodeInstanceKey(int nFontSize, char nCharacter, FontStyle nFontStyle)
	{
		return SGGlyphCache.EncodeSizeKey(nFontSize, nFontStyle) | (uint)((uint)nCharacter << 16);
	}

	// Token: 0x060003D3 RID: 979 RVA: 0x000180AA File Offset: 0x000162AA
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void DecodeInstanceKey(uint nInstanceKey, out int nFontSize, out char nCharacter, out FontStyle nFontStyle)
	{
		SGGlyphCache.DecodeSizeKey(nInstanceKey, out nFontSize, out nFontStyle);
		nCharacter = (char)((4294901760U & nInstanceKey) >> 16);
	}

	// Token: 0x060003D4 RID: 980 RVA: 0x000180C4 File Offset: 0x000162C4
	public int GetNumCharactersInCache()
	{
		int num = 0;
		foreach (KeyValuePair<uint, string> keyValuePair in this.m_hPerSizeAndStyleString)
		{
			num += keyValuePair.Value.Length;
		}
		return num;
	}

	// Token: 0x060003D5 RID: 981 RVA: 0x00018124 File Offset: 0x00016324
	public bool IsActive()
	{
		return this.m_nInstanceCount > 0;
	}

	// Token: 0x060003D6 RID: 982 RVA: 0x00018130 File Offset: 0x00016330
	public void Release()
	{
		this.m_nInstanceCount--;
		if (this.m_nInstanceCount == 0 && this.m_nAutoReleaseCounter < 0 && this.m_CachedhGlyphInfos.Count >= 150)
		{
			this.m_nAutoReleaseCounter = 5;
			this.m_hGlyphCaching.m_hAutoReleaseCaches.Add(this);
		}
	}

	// Token: 0x060003D7 RID: 983 RVA: 0x00018186 File Offset: 0x00016386
	public void SetDirty()
	{
		this.m_bGlyphsDirty = true;
	}

	// Token: 0x060003D8 RID: 984 RVA: 0x0001818F File Offset: 0x0001638F
	public bool ApplyPendingChanges()
	{
		if (this.m_bGlyphsDirty || this.NeedsResolutionRefresh())
		{
			this.RebuildGlyphs(null);
			return true;
		}
		return false;
	}

	// Token: 0x060003D9 RID: 985 RVA: 0x000181AB File Offset: 0x000163AB
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Font GetFont()
	{
		return this.m_hFont;
	}

	// Token: 0x060003DA RID: 986 RVA: 0x000181B4 File Offset: 0x000163B4
	private static int GetFontScalerReferenceHeight(SGGlyphCache.FontScaling nFontScaling)
	{
		switch (nFontScaling & SGGlyphCache.FontScaling.FontScalingValuesMask)
		{
		case SGGlyphCache.FontScaling.GameViewResolution:
			return SGFW.DeviceSpecific.GAMEVIEW_RENDER_HEIGHT;
		case SGGlyphCache.FontScaling.GameViewScreenSize:
			return SGFW.DeviceSpecific.GAMEVIEW_HEIGHT;
		case SGGlyphCache.FontScaling.ScreenResolution:
			return SGFW.DeviceSpecific.UI_SCREEN_HEIGHT;
		case SGGlyphCache.FontScaling.InventoryUI:
		{
			int gameview_RENDER_HEIGHT = SGFW.DeviceSpecific.GAMEVIEW_RENDER_HEIGHT;
			int num = Mathf.Max(1, Mathf.FloorToInt((float)gameview_RENDER_HEIGHT / 180f));
			return 180 * num;
		}
		case SGGlyphCache.FontScaling.AdventureGameUI:
		{
			int gameview_RENDER_HEIGHT2 = SGFW.DeviceSpecific.GAMEVIEW_RENDER_HEIGHT;
			int num2 = Mathf.Max(1, Mathf.FloorToInt((float)gameview_RENDER_HEIGHT2 / 180f));
			return 180 * num2;
		}
		default:
			return 0;
		}
	}

	// Token: 0x060003DB RID: 987 RVA: 0x0001825C File Offset: 0x0001645C
	private static float GetFontScaler(SGGlyphCache.FontScaling nFontScaling)
	{
		switch (nFontScaling & SGGlyphCache.FontScaling.FontScalingValuesMask)
		{
		case SGGlyphCache.FontScaling.GameViewResolution:
			return SGFW.DeviceSpecific.GAMEVIEW_RESOLUTION_SCALER;
		case SGGlyphCache.FontScaling.GameViewScreenSize:
			return (float)SGFW.DeviceSpecific.GAMEVIEW_HEIGHT / 1080f;
		case SGGlyphCache.FontScaling.ScreenResolution:
			return (float)SGFW.DeviceSpecific.UI_SCREEN_HEIGHT / 1080f;
		case SGGlyphCache.FontScaling.InventoryUI:
		{
			int gameview_RENDER_HEIGHT = SGFW.DeviceSpecific.GAMEVIEW_RENDER_HEIGHT;
			int num = Mathf.Max(1, Mathf.FloorToInt((float)gameview_RENDER_HEIGHT / 180f));
			return (float)(180 * num) / 1080f;
		}
		case SGGlyphCache.FontScaling.AdventureGameUI:
		{
			int gameview_RENDER_HEIGHT2 = SGFW.DeviceSpecific.GAMEVIEW_RENDER_HEIGHT;
			int num2 = Mathf.Max(1, Mathf.FloorToInt((float)gameview_RENDER_HEIGHT2 / 180f));
			return (float)(180 * num2) / 1080f;
		}
		default:
			return 1f;
		}
	}

	// Token: 0x060003DC RID: 988 RVA: 0x00018324 File Offset: 0x00016524
	public float GetFontScaler()
	{
		return SGGlyphCache.GetFontScaler(this.m_nFontScaling);
	}

	// Token: 0x060003DD RID: 989 RVA: 0x00018331 File Offset: 0x00016531
	private bool IsGlyphCacheOfType(SGLocalization.FontType nFontType, SGGlyphCache.FontScaling nFontScaling)
	{
		return this.m_nFontType == nFontType && this.m_nFontScaling == nFontScaling;
	}

	// Token: 0x060003DE RID: 990 RVA: 0x00018348 File Offset: 0x00016548
	private SGGlyphCache(SGLocalization.FontType nFontType, SGGlyphCache.FontScaling nFontScaling)
	{
		SGGlyph.InitPoolsIfNeeded();
		this.m_nFontType = nFontType;
		this.m_hTextHandler = SGFW.TextHandler;
		this.m_hGlyphCaching = this.m_hTextHandler.m_hGlyphCaching;
		this.m_hFont = this.m_hTextHandler.GetFont(this.m_nFontType);
		this.m_fFontSizeScaling = this.m_hTextHandler.GetFontSizeScaling(this.m_nFontType);
		this.m_nDefaultFontSize = this.m_hFont.fontSize;
		this.m_bIsStaticFont = !this.m_hFont.dynamic;
		this.m_hFontMaterialCache = SGGlyphMesh.MaterialCache.GetMaterialCache(nFontType);
		this.m_nFontScaling = nFontScaling;
		this.m_nCachedFontScalerReferenceHeight = SGGlyphCache.GetFontScalerReferenceHeight(this.m_nFontScaling);
		this.m_hUnscaledCharacterInfos = SGGlyphCache.GetCachedUnscaledCharacterInfoLookup(this.m_hFont);
	}

	// Token: 0x060003DF RID: 991 RVA: 0x00018474 File Offset: 0x00016674
	public SGGlyphCache.FontScaling GetFontScalingMode()
	{
		return this.m_nFontScaling;
	}

	// Token: 0x060003E0 RID: 992 RVA: 0x0001847C File Offset: 0x0001667C
	public SGLocalization.FontType GetFontType()
	{
		return this.m_nFontType;
	}

	// Token: 0x060003E1 RID: 993 RVA: 0x00018484 File Offset: 0x00016684
	public SGGlyphMesh GetGlyphMesh_Mesh(SGGlyph hGlyph)
	{
		SGGlyphMesh sgglyphMesh = this.m_hGlyphCaching.m_hCachedMeshInstances.Pop(hGlyph);
		if ((hGlyph.m_nMeshFlags & SGGlyph.MeshFlags.HasMesh) == SGGlyph.MeshFlags.None)
		{
			hGlyph.m_nMeshFlags |= SGGlyph.MeshFlags.WantsMesh;
			hGlyph.UpdateMesh();
		}
		return sgglyphMesh;
	}

	// Token: 0x060003E2 RID: 994 RVA: 0x000184B5 File Offset: 0x000166B5
	public SGGlyphMesh GetGlyphMesh_DynamicMesh(SGGlyph hGlyph)
	{
		SGGlyphMesh sgglyphMesh = this.m_hGlyphCaching.m_hCachedMeshInstances.Pop(hGlyph);
		if ((hGlyph.m_nMeshFlags & SGGlyph.MeshFlags.HasDynamicMesh) == SGGlyph.MeshFlags.None)
		{
			hGlyph.m_nMeshFlags |= SGGlyph.MeshFlags.WantsDynamicMesh;
			hGlyph.UpdateDynamicMesh();
		}
		return sgglyphMesh;
	}

	// Token: 0x060003E3 RID: 995 RVA: 0x000184E6 File Offset: 0x000166E6
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public SGGlyphMesh GetGlyphMesh_NoMesh(SGGlyph hGlyph)
	{
		return this.m_hGlyphCaching.m_hCachedMeshInstances.Pop(hGlyph);
	}

	// Token: 0x060003E4 RID: 996 RVA: 0x000184F9 File Offset: 0x000166F9
	public void ReturnGlyphMesh(SGGlyphMesh hGlyphMesh)
	{
		if (this.m_hGlyphCaching != null)
		{
			this.m_hGlyphCaching.m_hCachedMeshInstances.Push(hGlyphMesh);
			hGlyphMesh.m_hGlyph = null;
			hGlyphMesh.m_hPropertyBlock = null;
		}
	}

	// Token: 0x060003E5 RID: 997 RVA: 0x00018524 File Offset: 0x00016724
	public static void InvalidateUnscaledCharacterInfoCache()
	{
		int i = 0;
		int count = SGGlyphCache.l_hFontToCharacterInfoDictionary.Count;
		while (i < count)
		{
			SGGlyphCache.UnscaledCharacterInfosHolder unscaledCharacterInfosHolder = SGGlyphCache.l_hFontToCharacterInfoDictionary[i];
			unscaledCharacterInfosHolder.m_hFont = null;
			unscaledCharacterInfosHolder.m_hUnscaledCharacterInfos.Clear();
			i++;
		}
	}

	// Token: 0x060003E6 RID: 998 RVA: 0x00018564 File Offset: 0x00016764
	public static Dictionary<uint, CharacterInfo> GetCachedUnscaledCharacterInfoLookup(Font hFont)
	{
		int i = 0;
		int count = SGGlyphCache.l_hFontToCharacterInfoDictionary.Count;
		while (i < count)
		{
			SGGlyphCache.UnscaledCharacterInfosHolder unscaledCharacterInfosHolder = SGGlyphCache.l_hFontToCharacterInfoDictionary[i];
			if (unscaledCharacterInfosHolder.m_hFont == null)
			{
				unscaledCharacterInfosHolder.m_hFont = hFont;
			}
			if (unscaledCharacterInfosHolder.m_hFont == hFont)
			{
				return unscaledCharacterInfosHolder.m_hUnscaledCharacterInfos;
			}
			i++;
		}
		SGGlyphCache.UnscaledCharacterInfosHolder unscaledCharacterInfosHolder2 = new SGGlyphCache.UnscaledCharacterInfosHolder();
		SGGlyphCache.l_hFontToCharacterInfoDictionary.Add(unscaledCharacterInfosHolder2);
		unscaledCharacterInfosHolder2.m_hFont = hFont;
		return unscaledCharacterInfosHolder2.m_hUnscaledCharacterInfos;
	}

	// Token: 0x060003E7 RID: 999 RVA: 0x000185DC File Offset: 0x000167DC
	private void Destroy()
	{
		SGGlyphMesh.MaterialCache.ReleaseCache(this.m_hFontMaterialCache);
		SGFW.TextHandler.m_hGlyphCaching.m_hGlyphCaches.Remove(this);
	}

	// Token: 0x060003E8 RID: 1000 RVA: 0x00018600 File Offset: 0x00016800
	private void PrepareLanguageChange()
	{
		this.m_hFont = SGFW.TextHandler.GetFont(this.m_nFontType);
		this.m_fFontSizeScaling = SGFW.TextHandler.GetFontSizeScaling(this.m_nFontType);
		this.m_nDefaultFontSize = this.m_hFont.fontSize;
		this.m_bIsStaticFont = !this.m_hFont.dynamic;
		this.InvalidateCache();
	}

	// Token: 0x060003E9 RID: 1001 RVA: 0x00018664 File Offset: 0x00016864
	public void ReleaseKeepAliveCache()
	{
		int i = 0;
		int count = this.m_CachedhGlyphInfos.Count;
		while (i < count)
		{
			this.m_CachedhGlyphInfos[i].m_hGlyphInstance.Release();
			i++;
		}
		this.m_hPerSizeAndStyleString.Clear();
		this.m_hGlyphDictionary.Clear();
		this.m_CachedhGlyphInfos.Clear();
		this.m_bGlyphsDirty = false;
	}

	// Token: 0x060003EA RID: 1002 RVA: 0x000186C8 File Offset: 0x000168C8
	private void InvalidateCache()
	{
		this.ReleaseKeepAliveCache();
		foreach (KeyValuePair<SGGlyphCache.ImageGlyphKey, SGSpecialGlyph.Image> keyValuePair in this.m_hImageGlyphDictionary)
		{
			keyValuePair.Value.Release();
		}
		this.m_hImageGlyphDictionary.Clear();
		this.m_hUnscaledCharacterInfos.Clear();
		this.m_hUnscaledCharacterInfos = SGGlyphCache.GetCachedUnscaledCharacterInfoLookup(this.m_hFont);
		this.m_bGlyphsDirty = false;
	}

	// Token: 0x060003EB RID: 1003 RVA: 0x00018754 File Offset: 0x00016954
	public bool NeedsResolutionRefresh()
	{
		return this.m_nCachedFontScalerReferenceHeight != SGGlyphCache.GetFontScalerReferenceHeight(this.m_nFontScaling);
	}

	// Token: 0x060003EC RID: 1004 RVA: 0x0001876C File Offset: 0x0001696C
	public bool RequestCharactersInFont(Font hFont)
	{
		if (this.m_hPerSizeAndStyleString.Count == 0)
		{
			return false;
		}
		if (hFont == null || this.m_hFont == hFont)
		{
			foreach (KeyValuePair<uint, string> keyValuePair in this.m_hPerSizeAndStyleString)
			{
				int num;
				FontStyle fontStyle;
				SGGlyphCache.DecodeSizeKey(keyValuePair.Key, out num, out fontStyle);
				int num2 = this.Internal_GetScaledFontSize(num);
				this.m_hFont.RequestCharactersInTexture(keyValuePair.Value, num2, fontStyle);
			}
			return true;
		}
		return false;
	}

	// Token: 0x060003ED RID: 1005 RVA: 0x00018810 File Offset: 0x00016A10
	private int Internal_GetScaledFontSize(int nFontSize)
	{
		return (int)((float)nFontSize * this.GetFontSizeScaler_Internal() + 0.5f);
	}

	// Token: 0x060003EE RID: 1006 RVA: 0x00018822 File Offset: 0x00016A22
	public int GetRebuildCount()
	{
		return this.m_nGlyphRebuildCount;
	}

	// Token: 0x060003EF RID: 1007 RVA: 0x0001882C File Offset: 0x00016A2C
	private void RebuildGlyphs(Font hFont)
	{
		if (hFont == null || this.m_hFont == hFont)
		{
			this.m_nCachedFontScalerReferenceHeight = SGGlyphCache.GetFontScalerReferenceHeight(this.m_nFontScaling);
			this.m_nGlyphRebuildCount++;
			float fontSizeScaler_Internal = this.GetFontSizeScaler_Internal();
			int i = 0;
			int count = this.m_CachedhGlyphInfos.Count;
			while (i < count)
			{
				SGGlyphCache.CachedGlyphInfo cachedGlyphInfo = this.m_CachedhGlyphInfos[i];
				int num;
				char c;
				FontStyle fontStyle;
				SGGlyphCache.DecodeInstanceKey(cachedGlyphInfo.m_nCode, out num, out c, out fontStyle);
				int num2 = (int)((float)num * fontSizeScaler_Internal + 0.5f);
				CharacterInfo characterInfo;
				if (this.m_hFont.GetCharacterInfo(c, out characterInfo, num2, fontStyle))
				{
					this.UpdateGlyph(cachedGlyphInfo.m_hGlyphInstance, ref characterInfo, num, num2);
				}
				i++;
			}
			foreach (KeyValuePair<SGGlyphCache.ImageGlyphKey, SGSpecialGlyph.Image> keyValuePair in this.m_hImageGlyphDictionary)
			{
				keyValuePair.Value.RebuildGlyph(fontSizeScaler_Internal);
			}
			this.m_bGlyphsDirty = false;
		}
	}

	// Token: 0x060003F0 RID: 1008 RVA: 0x0001893C File Offset: 0x00016B3C
	public void WarmupFontTexture(int nFontSize, string sText, FontStyle nFontStyle)
	{
		int num = this.Internal_GetScaledFontSize(nFontSize);
		int num2 = (this.m_bIsStaticFont ? this.m_nDefaultFontSize : num);
		this.m_hFont.RequestCharactersInTexture(sText, num2, nFontStyle);
	}

	// Token: 0x060003F1 RID: 1009 RVA: 0x00018974 File Offset: 0x00016B74
	private SGGlyph CreateGlyphCacheEntry(uint nKey, int nFontSize, char nCharacter, FontStyle nFontStyle)
	{
		int num = this.Internal_GetScaledFontSize(nFontSize);
		uint num2 = SGGlyphCache.EncodeSizeKey(nFontSize, nFontStyle);
		string text;
		if (!this.m_hPerSizeAndStyleString.TryGetValue(num2, out text))
		{
			this.m_hPerSizeAndStyleString.Add(num2, string.Empty);
		}
		string text2 = nCharacter.ToString();
		this.m_hPerSizeAndStyleString[num2] = text + text2;
		int num3 = (this.m_bIsStaticFont ? this.m_nDefaultFontSize : num);
		bool flag = false;
		CharacterInfo characterInfo;
		if (!this.m_hUnscaledCharacterInfos.TryGetValue(nKey, out characterInfo))
		{
			this.m_hFont.RequestCharactersInTexture(text2, nFontSize, nFontStyle);
			if (this.m_hFont.GetCharacterInfo(nCharacter, out characterInfo, nFontSize, nFontStyle))
			{
				flag = true;
				this.m_hUnscaledCharacterInfos[nKey] = characterInfo;
			}
		}
		else
		{
			flag = true;
		}
		SGGlyph sgglyph = null;
		CharacterInfo characterInfo2;
		if (this.m_hFont.GetCharacterInfo(nCharacter, out characterInfo2, num3, nFontStyle))
		{
			sgglyph = this.CreateInitialGlyphInstance(nKey, nCharacter, nFontStyle, flag, ref characterInfo2, ref characterInfo, nFontSize, num);
		}
		if (sgglyph == null)
		{
			this.m_hFont.RequestCharactersInTexture(text2, num3, nFontStyle);
			if (this.m_hFont.GetCharacterInfo(nCharacter, out characterInfo2, num3, nFontStyle))
			{
				sgglyph = this.CreateInitialGlyphInstance(nKey, nCharacter, nFontStyle, flag, ref characterInfo2, ref characterInfo, nFontSize, num);
			}
		}
		return sgglyph;
	}

	// Token: 0x060003F2 RID: 1010 RVA: 0x00018A9C File Offset: 0x00016C9C
	private SGGlyph CreateInitialGlyphInstance(uint nKey, char nCharacter, FontStyle nFontStyle, bool bHasUnscaledInfo, ref CharacterInfo characterInfo, ref CharacterInfo unscaledInfo, int nFontSize, int nUsedFontSize)
	{
		SGGlyph glyphInstance = SGGlyph.GetGlyphInstance();
		glyphInstance.m_character = nCharacter;
		glyphInstance.m_fontStyle = nFontStyle;
		if (bHasUnscaledInfo)
		{
			glyphInstance.m_fMaxXDynamic = (float)unscaledInfo.maxX;
			glyphInstance.m_fAdvanceDynamic = (float)unscaledInfo.advance;
			glyphInstance.m_bHasDynamicData = true;
		}
		else
		{
			glyphInstance.m_fMaxXDynamic = (float)characterInfo.maxX;
			glyphInstance.m_fAdvanceDynamic = (float)characterInfo.advance;
		}
		this.UpdateGlyph(glyphInstance, ref characterInfo, nFontSize, nUsedFontSize);
		this.m_hGlyphDictionary[nKey] = glyphInstance;
		this.m_CachedhGlyphInfos.Add(new SGGlyphCache.CachedGlyphInfo(nKey, glyphInstance));
		return glyphInstance;
	}

	// Token: 0x060003F3 RID: 1011 RVA: 0x00018B2F File Offset: 0x00016D2F
	public int GetScaledFontSize(int nOriginalSize)
	{
		return this.Internal_GetScaledFontSize((int)((float)nOriginalSize * this.m_fFontSizeScaling));
	}

	// Token: 0x060003F4 RID: 1012 RVA: 0x00018B41 File Offset: 0x00016D41
	private void UpdateGlyph(SGGlyph hGlyph, ref CharacterInfo characterInfo, int nFontSize, int nUsedFontSize)
	{
		hGlyph.SetCharacterInfo(ref characterInfo, (float)nFontSize / (float)nUsedFontSize);
		if (hGlyph.m_nMeshFlags != SGGlyph.MeshFlags.None)
		{
			if ((hGlyph.m_nMeshFlags & SGGlyph.MeshFlags.WantsMesh) != SGGlyph.MeshFlags.None)
			{
				hGlyph.UpdateMesh();
			}
			if ((hGlyph.m_nMeshFlags & SGGlyph.MeshFlags.WantsDynamicMesh) != SGGlyph.MeshFlags.None)
			{
				hGlyph.UpdateDynamicMesh();
			}
		}
	}

	// Token: 0x060003F5 RID: 1013 RVA: 0x00018B78 File Offset: 0x00016D78
	public SGGlyph GetImageGlyphInstance(int nFontSize, SGGlyph hImageGlyph, FontStyle nFontStyle)
	{
		nFontStyle = FontStyle.Normal;
		if (hImageGlyph.m_nSpecialGlyphType != SGGlyph.SpecialGlyphType.Image)
		{
			return this.GetGlyphInstance(nFontSize, '|', FontStyle.BoldAndItalic);
		}
		uint num = SGGlyphCache.EncodeInstanceKey(nFontSize, '\0', nFontStyle);
		SGSpecialGlyph.Image image = (SGSpecialGlyph.Image)hImageGlyph;
		SGGlyphCache.ImageGlyphKey imageGlyphKey = new SGGlyphCache.ImageGlyphKey(num, image.m_hImageGlyphAsset);
		SGSpecialGlyph.Image image2;
		if (!this.m_hImageGlyphDictionary.TryGetValue(imageGlyphKey, out image2))
		{
			image2 = this.CreateImageGlyphCacheEntry(ref imageGlyphKey, nFontSize, image, nFontStyle);
		}
		return image2;
	}

	// Token: 0x060003F6 RID: 1014 RVA: 0x00018BD8 File Offset: 0x00016DD8
	private SGSpecialGlyph.Image CreateImageGlyphCacheEntry(ref SGGlyphCache.ImageGlyphKey cacheKey, int nFontSize, SGSpecialGlyph.Image hImageGlyph, FontStyle nFontStyle)
	{
		int num = this.Internal_GetScaledFontSize(nFontSize);
		SGSpecialGlyph.Image image = hImageGlyph.MakeInstance(nFontSize, num);
		image.RebuildCharacterInfo(nFontSize, num);
		this.m_hImageGlyphDictionary.Add(cacheKey, image);
		return image;
	}

	// Token: 0x060003F7 RID: 1015 RVA: 0x00018C14 File Offset: 0x00016E14
	public SGGlyph GetGlyphInstance(int nFontSize, char nCharacter, FontStyle nFontStyle)
	{
		nFontSize = (int)((float)nFontSize * this.m_fFontSizeScaling);
		nFontStyle &= SGTextHandler.l_nAllowedFontStyle;
		uint num = SGGlyphCache.EncodeInstanceKey(nFontSize, nCharacter, nFontStyle);
		SGGlyph sgglyph;
		if (!this.m_hGlyphDictionary.TryGetValue(num, out sgglyph))
		{
			sgglyph = this.CreateGlyphCacheEntry(num, nFontSize, nCharacter, nFontStyle);
		}
		return sgglyph;
	}

	// Token: 0x060003F8 RID: 1016 RVA: 0x00018C5B File Offset: 0x00016E5B
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private float GetFontSizeScaler_Internal()
	{
		return SGGlyphCache.GetFontScaler(this.m_nFontScaling);
	}

	// Token: 0x060003F9 RID: 1017 RVA: 0x00018C68 File Offset: 0x00016E68
	public Texture GetFontTexture()
	{
		return this.m_hFontMaterialCache.GetFontTexture();
	}

	// Token: 0x060003FA RID: 1018 RVA: 0x00018C75 File Offset: 0x00016E75
	public Material GetMaterialInstance(Material hBaseMaterial)
	{
		return this.m_hFontMaterialCache.GetMaterialInstance(hBaseMaterial);
	}

	// Token: 0x060003FB RID: 1019 RVA: 0x00018C83 File Offset: 0x00016E83
	public void ReturnMaterialInstance(Material hBaseMaterial, Material hMaterialInstance)
	{
		this.m_hFontMaterialCache.ReturnMaterialInstance(hBaseMaterial, hMaterialInstance);
	}

	// Token: 0x0400058E RID: 1422
	public const SGGlyphCache.FontScaling FontScaling_AutoReleaseGroups = (SGGlyphCache.FontScaling)7936;

	// Token: 0x0400058F RID: 1423
	private static bool l_bIsInLanguageChange = false;

	// Token: 0x04000590 RID: 1424
	private static SGGlyphCache.ChangeTypeFlags l_nPendingChangeFlags = SGGlyphCache.ChangeTypeFlags.None;

	// Token: 0x04000591 RID: 1425
	private static List<Font> l_hTempFontList = new List<Font>();

	// Token: 0x04000592 RID: 1426
	private static int l_nFontTextureRecursion = 0;

	// Token: 0x04000593 RID: 1427
	private Font m_hFont;

	// Token: 0x04000594 RID: 1428
	private SGTextHandler m_hTextHandler;

	// Token: 0x04000595 RID: 1429
	private SGTextHandler.GlyphCaching m_hGlyphCaching;

	// Token: 0x04000596 RID: 1430
	private float m_fFontSizeScaling = 1f;

	// Token: 0x04000597 RID: 1431
	private SGLocalization.FontType m_nFontType;

	// Token: 0x04000598 RID: 1432
	private Dictionary<uint, SGGlyph> m_hGlyphDictionary = new Dictionary<uint, SGGlyph>(256);

	// Token: 0x04000599 RID: 1433
	private List<SGGlyphCache.CachedGlyphInfo> m_CachedhGlyphInfos = new List<SGGlyphCache.CachedGlyphInfo>(256);

	// Token: 0x0400059A RID: 1434
	private Dictionary<uint, CharacterInfo> m_hUnscaledCharacterInfos = new Dictionary<uint, CharacterInfo>(256);

	// Token: 0x0400059B RID: 1435
	private Dictionary<SGGlyphCache.ImageGlyphKey, SGSpecialGlyph.Image> m_hImageGlyphDictionary = new Dictionary<SGGlyphCache.ImageGlyphKey, SGSpecialGlyph.Image>(64);

	// Token: 0x0400059C RID: 1436
	private Dictionary<uint, string> m_hPerSizeAndStyleString = new Dictionary<uint, string>(8);

	// Token: 0x0400059D RID: 1437
	private SGGlyphMesh.MaterialCache m_hFontMaterialCache;

	// Token: 0x0400059E RID: 1438
	private int m_nDefaultFontSize;

	// Token: 0x0400059F RID: 1439
	private int m_nGlyphRebuildCount;

	// Token: 0x040005A0 RID: 1440
	private SGGlyphCache.FontScaling m_nFontScaling;

	// Token: 0x040005A1 RID: 1441
	private bool m_bIsStaticFont;

	// Token: 0x040005A2 RID: 1442
	private int m_nCachedFontScalerReferenceHeight = -1;

	// Token: 0x040005A3 RID: 1443
	public int m_nRequestTextInFontActiveCacheCount = -1;

	// Token: 0x040005A4 RID: 1444
	public int m_nAutoReleaseCounter = -1;

	// Token: 0x040005A5 RID: 1445
	public const int AUTO_RELEASE_FRAMES = 5;

	// Token: 0x040005A6 RID: 1446
	public const int AUTO_RELEASE_THRESHOLD = 150;

	// Token: 0x040005A7 RID: 1447
	private bool m_bGlyphsDirty;

	// Token: 0x040005A8 RID: 1448
	private int m_nInstanceCount;

	// Token: 0x040005A9 RID: 1449
	private static List<SGGlyphCache.UnscaledCharacterInfosHolder> l_hFontToCharacterInfoDictionary = new List<SGGlyphCache.UnscaledCharacterInfosHolder>(SGHelpers.AllocateArrayWithInstances<SGGlyphCache.UnscaledCharacterInfosHolder>(9));

	// Token: 0x02000243 RID: 579
	public enum FontScaling
	{
		// Token: 0x04002124 RID: 8484
		Static,
		// Token: 0x04002125 RID: 8485
		GameViewResolution,
		// Token: 0x04002126 RID: 8486
		GameViewScreenSize,
		// Token: 0x04002127 RID: 8487
		ScreenResolution,
		// Token: 0x04002128 RID: 8488
		InventoryUI,
		// Token: 0x04002129 RID: 8489
		AdventureGameUI,
		// Token: 0x0400212A RID: 8490
		FontScalingValuesMask = 255,
		// Token: 0x0400212B RID: 8491
		GroupDocuments,
		// Token: 0x0400212C RID: 8492
		GroupAdventure = 512,
		// Token: 0x0400212D RID: 8493
		GroupMaps = 1024,
		// Token: 0x0400212E RID: 8494
		GroupInventoryInspect = 2048,
		// Token: 0x0400212F RID: 8495
		GroupNotebook = 4096
	}

	// Token: 0x02000244 RID: 580
	public enum ChangeTypeFlags
	{
		// Token: 0x04002131 RID: 8497
		None,
		// Token: 0x04002132 RID: 8498
		GlyphsUpdated,
		// Token: 0x04002133 RID: 8499
		ResolutionChanged,
		// Token: 0x04002134 RID: 8500
		GlyphsInvalidated = 4,
		// Token: 0x04002135 RID: 8501
		FontTextureRebuilt = 8
	}

	// Token: 0x02000245 RID: 581
	private struct CachedGlyphInfo
	{
		// Token: 0x06001B6D RID: 7021 RVA: 0x000E2A76 File Offset: 0x000E0C76
		public CachedGlyphInfo(uint nCode, SGGlyph hGlyphInstance)
		{
			this.m_nCode = nCode;
			this.m_hGlyphInstance = hGlyphInstance;
		}

		// Token: 0x04002136 RID: 8502
		public uint m_nCode;

		// Token: 0x04002137 RID: 8503
		public SGGlyph m_hGlyphInstance;
	}

	// Token: 0x02000246 RID: 582
	private class UnscaledCharacterInfosHolder
	{
		// Token: 0x04002138 RID: 8504
		public Font m_hFont;

		// Token: 0x04002139 RID: 8505
		public Dictionary<uint, CharacterInfo> m_hUnscaledCharacterInfos = new Dictionary<uint, CharacterInfo>(512);
	}

	// Token: 0x02000247 RID: 583
	public struct ImageGlyphKey : IEquatable<SGGlyphCache.ImageGlyphKey>
	{
		// Token: 0x06001B6F RID: 7023 RVA: 0x000E2A9E File Offset: 0x000E0C9E
		public ImageGlyphKey(uint nInstanceKey, SGImageGlyph hImageGlyph)
		{
			this.m_nInstanceKey = nInstanceKey;
			this.m_hImageGlyph = hImageGlyph;
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x000E2AAE File Offset: 0x000E0CAE
		public bool Equals(SGGlyphCache.ImageGlyphKey other)
		{
			return this.m_nInstanceKey == other.m_nInstanceKey && this.m_hImageGlyph == other.m_hImageGlyph;
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x000E2AD4 File Offset: 0x000E0CD4
		public override bool Equals(object obj)
		{
			if (obj == null || !(obj is SGGlyphCache.ImageGlyphKey))
			{
				return false;
			}
			SGGlyphCache.ImageGlyphKey imageGlyphKey = (SGGlyphCache.ImageGlyphKey)obj;
			return this.m_nInstanceKey == imageGlyphKey.m_nInstanceKey && this.m_hImageGlyph == imageGlyphKey.m_hImageGlyph;
		}

		// Token: 0x06001B72 RID: 7026 RVA: 0x000E2B18 File Offset: 0x000E0D18
		public override int GetHashCode()
		{
			int num = ((this.m_hImageGlyph != null) ? this.m_hImageGlyph.GetHashCode() : 305419896);
			return this.m_nInstanceKey.GetHashCode() ^ num;
		}

		// Token: 0x0400213A RID: 8506
		public uint m_nInstanceKey;

		// Token: 0x0400213B RID: 8507
		public SGImageGlyph m_hImageGlyph;
	}
}
