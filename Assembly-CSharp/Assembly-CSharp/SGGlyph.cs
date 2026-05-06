using System;
using UnityEngine;

// Token: 0x0200005F RID: 95
public class SGGlyph
{
	// Token: 0x060003BF RID: 959 RVA: 0x00017654 File Offset: 0x00015854
	public static void InitPoolsIfNeeded()
	{
		if (SGGlyph.l_hGlyphPool == null)
		{
			SGGlyph.l_hGlyphPool = new SGObjectPool<SGGlyph>(1024, null);
		}
		if (SGGlyph.l_hImageInstancePool == null)
		{
			SGGlyph.l_hImageInstancePool = new SGObjectPool<SGSpecialGlyph.Image>(128, new SGObjectPool<SGSpecialGlyph.Image>.ResetFunction(SGSpecialGlyph.Image.ResetInstance));
		}
		if (SGGlyph.l_hMeshPool == null)
		{
			SGGlyph.l_hMeshPool = new SGObjectPool<Mesh>(512, null);
		}
	}

	// Token: 0x060003C0 RID: 960 RVA: 0x000176B1 File Offset: 0x000158B1
	public static SGGlyph GetGlyphInstance()
	{
		SGGlyph instance = SGGlyph.l_hGlyphPool.GetInstance();
		instance.m_nPoolType = SGGlyph.PoolType.Glyphs;
		return instance;
	}

	// Token: 0x060003C1 RID: 961 RVA: 0x000176C4 File Offset: 0x000158C4
	public void GetPivotAdjust(SGAlignment nPivotAlignment, out Vector2 vPivotAdjust)
	{
		vPivotAdjust.x = (vPivotAdjust.y = 0f);
		if ((nPivotAlignment & SGAlignment.HCenter) != SGAlignment.Invalid)
		{
			vPivotAdjust.x = this.m_fHCenterPivot;
		}
		else if ((nPivotAlignment & SGAlignment.HRight) != SGAlignment.Invalid)
		{
			vPivotAdjust.x = this.m_fHRightPivot;
		}
		if ((nPivotAlignment & SGAlignment.VCenter) != SGAlignment.Invalid)
		{
			vPivotAdjust.y = this.m_fVCenterPivot;
			return;
		}
		if ((nPivotAlignment & SGAlignment.VTop) != SGAlignment.Invalid)
		{
			vPivotAdjust.y = this.m_fVTopPivot;
		}
	}

	// Token: 0x060003C2 RID: 962 RVA: 0x00017730 File Offset: 0x00015930
	public void GetPivotAdjustDynamic(SGAlignment nPivotAlignment, out Vector2 vPivotAdjust)
	{
		vPivotAdjust.x = (vPivotAdjust.y = 0f);
		if ((nPivotAlignment & SGAlignment.HCenter) != SGAlignment.Invalid)
		{
			vPivotAdjust.x = this.m_fHCenterPivotDynamic;
		}
		else if ((nPivotAlignment & SGAlignment.HRight) != SGAlignment.Invalid)
		{
			vPivotAdjust.x = this.m_fHRightPivotDynamic;
		}
		if ((nPivotAlignment & SGAlignment.VCenter) != SGAlignment.Invalid)
		{
			vPivotAdjust.y = this.m_fVCenterPivotDynamic;
			return;
		}
		if ((nPivotAlignment & SGAlignment.VTop) != SGAlignment.Invalid)
		{
			vPivotAdjust.y = this.m_fVTopPivotDynamic;
		}
	}

	// Token: 0x060003C3 RID: 963 RVA: 0x00017799 File Offset: 0x00015999
	public SGGlyph()
	{
		this.m_nSpecialGlyphType = SGGlyph.SpecialGlyphType.Invalid;
	}

	// Token: 0x060003C4 RID: 964 RVA: 0x000177A8 File Offset: 0x000159A8
	public void SetCharacterInfo(ref CharacterInfo characterInfo, float fDynamicScaling)
	{
		this.m_characterRect.xMin = (float)characterInfo.minX;
		this.m_characterRect.xMax = (float)characterInfo.maxX;
		this.m_characterRect.yMin = (float)characterInfo.minY;
		this.m_characterRect.yMax = (float)characterInfo.maxY;
		this.m_vUVTopLeft = characterInfo.uvTopLeft;
		this.m_vUVTopRight = characterInfo.uvTopRight;
		this.m_vUVBottomRight = characterInfo.uvBottomRight;
		this.m_vUVBottomLeft = characterInfo.uvBottomLeft;
		this.m_fMaxX = (float)characterInfo.maxX;
		this.m_fAdvance = (float)characterInfo.advance;
		this.m_fHCenterPivot = (float)(characterInfo.minX - characterInfo.maxX) * 0.5f;
		this.m_fHRightPivot = (float)(characterInfo.minX - characterInfo.maxX);
		this.m_fVCenterPivot = (float)(characterInfo.minY - characterInfo.maxY) * 0.5f;
		this.m_fVTopPivot = (float)(characterInfo.minY - characterInfo.maxY);
		if (!this.m_bHasDynamicData)
		{
			fDynamicScaling = 1f;
			this.m_fMaxXDynamic = this.m_fMaxX;
			this.m_fAdvanceDynamic = this.m_fAdvance;
		}
		this.m_characterRectDynamic.xMin = (float)characterInfo.minX * fDynamicScaling;
		this.m_characterRectDynamic.xMax = (float)characterInfo.maxX * fDynamicScaling;
		this.m_characterRectDynamic.yMin = (float)characterInfo.minY * fDynamicScaling;
		this.m_characterRectDynamic.yMax = (float)characterInfo.maxY * fDynamicScaling;
		this.m_fHCenterPivotDynamic = (this.m_characterRectDynamic.xMin - this.m_characterRectDynamic.xMax) * 0.5f;
		this.m_fHRightPivotDynamic = this.m_characterRectDynamic.xMin - this.m_characterRectDynamic.xMax;
		this.m_fVCenterPivotDynamic = (this.m_characterRectDynamic.yMin - this.m_characterRectDynamic.yMax) * 0.5f;
		this.m_fVTopPivotDynamic = this.m_characterRectDynamic.yMin - this.m_characterRectDynamic.yMax;
	}

	// Token: 0x060003C5 RID: 965 RVA: 0x0001799A File Offset: 0x00015B9A
	public void UpdateMesh()
	{
		if (this.m_hGlyphMesh == null)
		{
			this.m_hGlyphMesh = SGGlyph.l_hMeshPool.GetInstance();
		}
		SGFW.GameUtils.CharHelpers.SetCharMeshData(this.m_hGlyphMesh, this, ref this.m_characterRect);
		this.m_nMeshFlags |= SGGlyph.MeshFlags.HasMesh;
	}

	// Token: 0x060003C6 RID: 966 RVA: 0x000179DA File Offset: 0x00015BDA
	public void UpdateDynamicMesh()
	{
		if (this.m_hGlyphMeshDynamic == null)
		{
			this.m_hGlyphMeshDynamic = SGGlyph.l_hMeshPool.GetInstance();
		}
		SGFW.GameUtils.CharHelpers.SetCharMeshData(this.m_hGlyphMeshDynamic, this, ref this.m_characterRectDynamic);
		this.m_nMeshFlags |= SGGlyph.MeshFlags.HasDynamicMesh;
	}

	// Token: 0x060003C7 RID: 967 RVA: 0x00017A1C File Offset: 0x00015C1C
	public void Release()
	{
		if (this.m_nMeshFlags != SGGlyph.MeshFlags.None)
		{
			this.m_nMeshFlags = SGGlyph.MeshFlags.None;
			if (this.m_hGlyphMesh != null)
			{
				SGGlyph.l_hMeshPool.ReturnInstance(this.m_hGlyphMesh);
				this.m_hGlyphMesh = null;
			}
			if (this.m_hGlyphMeshDynamic != null)
			{
				SGGlyph.l_hMeshPool.ReturnInstance(this.m_hGlyphMeshDynamic);
				this.m_hGlyphMeshDynamic = null;
			}
		}
		SGGlyph.PoolType nPoolType = this.m_nPoolType;
		if (nPoolType == SGGlyph.PoolType.Glyphs)
		{
			SGGlyph.l_hGlyphPool.ReturnInstance(this);
			return;
		}
		if (nPoolType != SGGlyph.PoolType.ImageGlyphs)
		{
			return;
		}
		SGGlyph.l_hImageInstancePool.ReturnInstance(this as SGSpecialGlyph.Image);
	}

	// Token: 0x04000570 RID: 1392
	protected static SGObjectPool<SGGlyph> l_hGlyphPool = new SGObjectPool<SGGlyph>(1024, null);

	// Token: 0x04000571 RID: 1393
	protected static SGObjectPool<SGSpecialGlyph.Image> l_hImageInstancePool = new SGObjectPool<SGSpecialGlyph.Image>(128, new SGObjectPool<SGSpecialGlyph.Image>.ResetFunction(SGSpecialGlyph.Image.ResetInstance));

	// Token: 0x04000572 RID: 1394
	private static SGObjectPool<Mesh> l_hMeshPool;

	// Token: 0x04000573 RID: 1395
	public Mesh m_hGlyphMesh;

	// Token: 0x04000574 RID: 1396
	public Mesh m_hGlyphMeshDynamic;

	// Token: 0x04000575 RID: 1397
	public Vector2 m_vUVTopLeft;

	// Token: 0x04000576 RID: 1398
	public Vector2 m_vUVTopRight;

	// Token: 0x04000577 RID: 1399
	public Vector2 m_vUVBottomRight;

	// Token: 0x04000578 RID: 1400
	public Vector2 m_vUVBottomLeft;

	// Token: 0x04000579 RID: 1401
	public float m_fAdvance;

	// Token: 0x0400057A RID: 1402
	public float m_fMaxX;

	// Token: 0x0400057B RID: 1403
	public float m_fHCenterPivot;

	// Token: 0x0400057C RID: 1404
	public float m_fHRightPivot;

	// Token: 0x0400057D RID: 1405
	public float m_fVCenterPivot;

	// Token: 0x0400057E RID: 1406
	public float m_fVTopPivot;

	// Token: 0x0400057F RID: 1407
	public Rect m_characterRect;

	// Token: 0x04000580 RID: 1408
	public Rect m_characterRectDynamic;

	// Token: 0x04000581 RID: 1409
	public float m_fAdvanceDynamic;

	// Token: 0x04000582 RID: 1410
	public float m_fMaxXDynamic;

	// Token: 0x04000583 RID: 1411
	public float m_fHCenterPivotDynamic;

	// Token: 0x04000584 RID: 1412
	public float m_fHRightPivotDynamic;

	// Token: 0x04000585 RID: 1413
	public float m_fVCenterPivotDynamic;

	// Token: 0x04000586 RID: 1414
	public float m_fVTopPivotDynamic;

	// Token: 0x04000587 RID: 1415
	public char m_character;

	// Token: 0x04000588 RID: 1416
	public FontStyle m_fontStyle;

	// Token: 0x04000589 RID: 1417
	public SGGlyph.SpecialGlyphType m_nSpecialGlyphType;

	// Token: 0x0400058A RID: 1418
	public SGGlyph.MeshFlags m_nMeshFlags;

	// Token: 0x0400058B RID: 1419
	public bool m_bHasDynamicData;

	// Token: 0x0400058C RID: 1420
	public bool m_bAllowImageBatchingByTextureRepeat;

	// Token: 0x0400058D RID: 1421
	protected SGGlyph.PoolType m_nPoolType;

	// Token: 0x02000240 RID: 576
	public enum PoolType
	{
		// Token: 0x040020F8 RID: 8440
		None,
		// Token: 0x040020F9 RID: 8441
		Glyphs,
		// Token: 0x040020FA RID: 8442
		ImageGlyphs
	}

	// Token: 0x02000241 RID: 577
	public enum MeshFlags : byte
	{
		// Token: 0x040020FC RID: 8444
		None,
		// Token: 0x040020FD RID: 8445
		WantsMesh,
		// Token: 0x040020FE RID: 8446
		HasMesh,
		// Token: 0x040020FF RID: 8447
		WantsDynamicMesh = 4,
		// Token: 0x04002100 RID: 8448
		HasDynamicMesh = 8
	}

	// Token: 0x02000242 RID: 578
	public enum SpecialGlyphType : byte
	{
		// Token: 0x04002102 RID: 8450
		Invalid,
		// Token: 0x04002103 RID: 8451
		NewLine,
		// Token: 0x04002104 RID: 8452
		Tab,
		// Token: 0x04002105 RID: 8453
		LeftAlign,
		// Token: 0x04002106 RID: 8454
		CenterAlign,
		// Token: 0x04002107 RID: 8455
		RightAlign,
		// Token: 0x04002108 RID: 8456
		MarginModifier,
		// Token: 0x04002109 RID: 8457
		Justify,
		// Token: 0x0400210A RID: 8458
		ColorModifier,
		// Token: 0x0400210B RID: 8459
		EndColorModifier,
		// Token: 0x0400210C RID: 8460
		NonBreakableSpace,
		// Token: 0x0400210D RID: 8461
		StartCensor,
		// Token: 0x0400210E RID: 8462
		EndCensor,
		// Token: 0x0400210F RID: 8463
		LineUp,
		// Token: 0x04002110 RID: 8464
		LineDown,
		// Token: 0x04002111 RID: 8465
		StartUnderline,
		// Token: 0x04002112 RID: 8466
		EndUnderline,
		// Token: 0x04002113 RID: 8467
		StartStrike,
		// Token: 0x04002114 RID: 8468
		EndStrike,
		// Token: 0x04002115 RID: 8469
		Image,
		// Token: 0x04002116 RID: 8470
		ZeroWidthSpace,
		// Token: 0x04002117 RID: 8471
		StartUnselectedColor,
		// Token: 0x04002118 RID: 8472
		EndUnselectedColor,
		// Token: 0x04002119 RID: 8473
		StartSelectedColor,
		// Token: 0x0400211A RID: 8474
		EndSelectedColor,
		// Token: 0x0400211B RID: 8475
		Pause,
		// Token: 0x0400211C RID: 8476
		StartBackground,
		// Token: 0x0400211D RID: 8477
		EndBackgound,
		// Token: 0x0400211E RID: 8478
		Cursor,
		// Token: 0x0400211F RID: 8479
		DoNotTranslate,
		// Token: 0x04002120 RID: 8480
		DoNotTranslateEnd,
		// Token: 0x04002121 RID: 8481
		NonBreakableZeroWidthSpace,
		// Token: 0x04002122 RID: 8482
		LineScalingModifier
	}
}
