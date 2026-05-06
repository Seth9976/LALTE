using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000168 RID: 360
public class DocumentAssetRenderer_Internal
{
	// Token: 0x0600118B RID: 4491 RVA: 0x0008FB40 File Offset: 0x0008DD40
	public float GetDocumentTotalHeight()
	{
		return this.m_fDocumentTotalHeight;
	}

	// Token: 0x0600118C RID: 4492 RVA: 0x0008FB48 File Offset: 0x0008DD48
	private Vector2 GetDocumentSizeUnscaled()
	{
		Vector2 vector = Vector2.zero;
		if (this.documentAsset != null)
		{
			vector = this.documentAsset.GetDocumentSize();
		}
		return vector;
	}

	// Token: 0x0600118D RID: 4493 RVA: 0x0008FB78 File Offset: 0x0008DD78
	private Vector2 GetDocumentSize()
	{
		Vector2 vector = Vector2.zero;
		if (this.documentAsset != null)
		{
			vector = this.documentAsset.GetDocumentSize();
			if (!this.m_bUseDynamicScaling)
			{
				float gameview_RESOLUTION_SCALER = SGFW.DeviceSpecific.GAMEVIEW_RESOLUTION_SCALER;
				vector.x *= gameview_RESOLUTION_SCALER;
				vector.y *= gameview_RESOLUTION_SCALER;
			}
		}
		return vector;
	}

	// Token: 0x0600118E RID: 4494 RVA: 0x0008FBD4 File Offset: 0x0008DDD4
	private Bounds GetUnscaledBounds()
	{
		Bounds bounds = default(Bounds);
		if (this.documentAsset != null)
		{
			Vector2 documentSizeUnscaled = this.GetDocumentSizeUnscaled();
			bounds.size = new Vector3(documentSizeUnscaled.x, documentSizeUnscaled.y, 1f);
			Vector3 zero = Vector3.zero;
			if (this.documentAsset.documentHorizontalAlignment == SGAlignmentHorizontal.Left)
			{
				zero.x = documentSizeUnscaled.x * 0.5f;
			}
			else if (this.documentAsset.documentHorizontalAlignment == SGAlignmentHorizontal.Right)
			{
				zero.x = -documentSizeUnscaled.x * 0.5f;
			}
			if (this.documentAsset.documentVerticalAlignment == SGAlignmentVertical.Top)
			{
				zero.y = -documentSizeUnscaled.y * 0.5f;
			}
			else if (this.documentAsset.documentVerticalAlignment == SGAlignmentVertical.Bottom)
			{
				zero.y = documentSizeUnscaled.y * 0.5f;
			}
			bounds.center = zero;
		}
		return bounds;
	}

	// Token: 0x0600118F RID: 4495 RVA: 0x0008FCB8 File Offset: 0x0008DEB8
	public void RecalculateBounds()
	{
		if (this.documentAsset != null)
		{
			Vector2 documentSize = this.GetDocumentSize();
			this.m_bounds.size = new Vector3(documentSize.x, documentSize.y, 1f);
			Vector3 zero = Vector3.zero;
			if (this.documentAsset.documentHorizontalAlignment == SGAlignmentHorizontal.Left)
			{
				zero.x = documentSize.x * 0.5f;
			}
			else if (this.documentAsset.documentHorizontalAlignment == SGAlignmentHorizontal.Right)
			{
				zero.x = -documentSize.x * 0.5f;
			}
			if (this.documentAsset.documentVerticalAlignment == SGAlignmentVertical.Top)
			{
				zero.y = -documentSize.y * 0.5f;
			}
			else if (this.documentAsset.documentVerticalAlignment == SGAlignmentVertical.Bottom)
			{
				zero.y = documentSize.y * 0.5f;
			}
			this.m_bounds.center = zero;
		}
	}

	// Token: 0x06001190 RID: 4496 RVA: 0x0008FD9C File Offset: 0x0008DF9C
	public void ReleaseStrings()
	{
		int i = 0;
		int count = this.m_hGlyphStrings.Count;
		while (i < count)
		{
			this.m_hGlyphStrings[i].Release();
			i++;
		}
		this.m_hContentData.Clear();
		this.m_hStringOffsets.Clear();
		this.m_hGlyphStringToContentIndex.Clear();
		this.m_hGlyphStrings.Clear();
		this.m_hImageDatas.Clear();
		this.m_fDocumentContentOverflow = -1f;
		this.m_fLastContentOffsetY = 0f;
	}

	// Token: 0x06001191 RID: 4497 RVA: 0x0008FE20 File Offset: 0x0008E020
	public void Refresh(Transform hTransform)
	{
		this.RecalculateBounds();
		this.m_fDocumentTotalHeight = 0f;
		if (this.documentAsset == null)
		{
			this.ReleaseStrings();
			return;
		}
		float num = 0f;
		int num2;
		int num3;
		this.documentAsset.GetContentCount(out num2, out num3);
		bool flag = this.m_hGlyphStrings.Count != num2 || this.m_hImageDatas.Count != num3 || this.documentAsset.content.Count != this.m_hContentData.Count;
		flag |= this.m_fLastContentOffsetY != this.documentAsset.contentOffsetY;
		if (!flag)
		{
			int num4 = 0;
			int num5 = 0;
			float documentWidth = this.documentAsset.GetDocumentWidth();
			int i = 0;
			int count = this.documentAsset.content.Count;
			while (i < count)
			{
				DocumentAsset.DocumentContent documentContent = this.documentAsset.content[i];
				DocumentAssetRenderer_Internal.ContentData contentData = this.m_hContentData[i];
				if (!contentData.Compare(documentContent))
				{
					flag = true;
					break;
				}
				DocumentAsset.DocumentContent.Type type = documentContent.type;
				if (type != DocumentAsset.DocumentContent.Type.Text)
				{
					if (type == DocumentAsset.DocumentContent.Type.Image)
					{
						DocumentAssetRenderer_Internal.DocumentImage documentImage = this.m_hImageDatas[num5++];
						if (documentImage.NeedsRefresh(documentContent))
						{
							flag = true;
						}
						else if (contentData.m_nLayoutType == DocumentAsset.DocumentContent.LayoutType.Normal)
						{
							num += documentImage.m_vSize.y;
						}
					}
				}
				else
				{
					SGGlyphString sgglyphString = this.m_hGlyphStrings[num4++];
					sgglyphString.SetUseDynamicScaling(this.m_bUseDynamicScaling);
					if (sgglyphString.NeedsRefresh(documentContent.GetText(), documentContent.textPreset, documentWidth, this.m_nFontScaling))
					{
						flag = true;
					}
					else if (contentData.m_nLayoutType == DocumentAsset.DocumentContent.LayoutType.Normal)
					{
						num += Mathf.Max(contentData.m_fMinHeight, sgglyphString.GetTextHeightDynamic());
					}
				}
				num += documentContent.postContentOffset;
				i++;
			}
		}
		if (flag)
		{
			int j = 0;
			int count2 = this.m_hGlyphStrings.Count;
			while (j < count2)
			{
				this.m_hGlyphStrings[j].Release();
				j++;
			}
			this.m_hContentData.Clear();
			this.m_hStringOffsets.Clear();
			this.m_hGlyphStringToContentIndex.Clear();
			this.m_hGlyphStrings.Clear();
			this.m_hImageDatas.Clear();
			num = 0f;
			this.m_fLastContentOffsetY = this.documentAsset.contentOffsetY;
			int k = 0;
			int count3 = this.documentAsset.content.Count;
			while (k < count3)
			{
				DocumentAsset.DocumentContent documentContent2 = this.documentAsset.content[k];
				DocumentAsset.DocumentContent.Type type = documentContent2.type;
				if (type != DocumentAsset.DocumentContent.Type.Text)
				{
					if (type == DocumentAsset.DocumentContent.Type.Image)
					{
						DocumentAssetRenderer_Internal.DocumentImage documentImage2 = this.m_hImageDatas.AddInstance();
						documentImage2.m_nLayoutType = documentContent2.layoutType;
						float num6 = -num;
						if (documentContent2.layoutType == DocumentAsset.DocumentContent.LayoutType.Free)
						{
							num6 = 0f;
						}
						documentImage2.CreateFromContent(num6, this.documentAsset, documentContent2);
						if (documentContent2.layoutType == DocumentAsset.DocumentContent.LayoutType.Normal)
						{
							num += documentImage2.m_vSize.y;
						}
						DocumentAssetRenderer_Internal.DocumentImage documentImage3 = documentImage2;
						documentImage3.m_vPosition.x = documentImage3.m_vPosition.x + documentContent2.offset.x;
						DocumentAssetRenderer_Internal.DocumentImage documentImage4 = documentImage2;
						documentImage4.m_vPosition.y = documentImage4.m_vPosition.y - documentContent2.offset.y;
					}
				}
				else
				{
					SGGlyphString sgglyphString2 = SGGlyphString.CreateGlyphString(this.documentAsset, documentContent2, this.m_nFontScaling);
					if (sgglyphString2 != null)
					{
						sgglyphString2.SetAlphaScalerNoApply(this.m_fAlphaScaler);
						if (this.m_bHasEmissiveOverride)
						{
							sgglyphString2.SetEmissiveColorsNoApply(this.m_cEmissiveColor, this.m_cEmissiveColor2);
						}
						sgglyphString2.SetUseDynamicScaling(this.m_bUseDynamicScaling);
						sgglyphString2.Apply(false);
						this.m_hGlyphStrings.Add(sgglyphString2);
						this.m_hGlyphStringToContentIndex.Add(k);
						if (documentContent2.layoutType == DocumentAsset.DocumentContent.LayoutType.Free)
						{
							this.m_hStringOffsets.Add(0f);
						}
						else
						{
							this.m_hStringOffsets.Add(-num);
						}
						if (documentContent2.layoutType == DocumentAsset.DocumentContent.LayoutType.Normal)
						{
							num += Mathf.Max(documentContent2.minHeight, sgglyphString2.GetTextHeightDynamic());
						}
					}
				}
				this.m_hContentData.Add(new DocumentAssetRenderer_Internal.ContentData(documentContent2));
				num += documentContent2.postContentOffset;
				k++;
			}
		}
		float num7 = 1f;
		if (!this.m_bUseDynamicScaling)
		{
			num7 = SGFW.DeviceSpecific.GAMEVIEW_RESOLUTION_SCALER;
		}
		Vector3 zero = Vector3.zero;
		Vector2 documentSizeUnscaled = this.GetDocumentSizeUnscaled();
		SGAlignmentVertical sgalignmentVertical = this.documentAsset.contentVerticalAlignment;
		if (sgalignmentVertical != SGAlignmentVertical.Center)
		{
			if (sgalignmentVertical == SGAlignmentVertical.Bottom)
			{
				zero.y = -(documentSizeUnscaled.y - num);
			}
		}
		else
		{
			zero.y = -(documentSizeUnscaled.y * 0.5f - num * 0.5f);
		}
		sgalignmentVertical = this.documentAsset.documentVerticalAlignment;
		if (sgalignmentVertical != SGAlignmentVertical.Center)
		{
			if (sgalignmentVertical == SGAlignmentVertical.Bottom)
			{
				zero.y += documentSizeUnscaled.y;
			}
		}
		else
		{
			zero.y += documentSizeUnscaled.y * 0.5f;
		}
		if (this.documentAsset.documentHorizontalAlignment == SGAlignmentHorizontal.Left)
		{
			zero.x = documentSizeUnscaled.x * 0.5f;
		}
		else if (this.documentAsset.documentHorizontalAlignment == SGAlignmentHorizontal.Right)
		{
			zero.x = -documentSizeUnscaled.y * 0.5f;
		}
		Bounds unscaledBounds = this.GetUnscaledBounds();
		float num8 = unscaledBounds.max.y;
		if (this.documentAsset.contentVerticalAlignment == SGAlignmentVertical.Top)
		{
			zero.y -= this.documentAsset.contentOffsetY;
			num += this.documentAsset.contentOffsetY;
			if (this.documentAsset.contentOffsetY < 0f)
			{
				num8 -= this.documentAsset.contentOffsetY;
			}
		}
		zero.y = Mathf.Min(zero.y, num8);
		if (DocumentAssetRenderer_Internal.l_bUseDocumentDefinedScrolling)
		{
			this.m_fDocumentContentOverflow = num - unscaledBounds.size.y;
		}
		else
		{
			this.m_fDocumentContentOverflow = 540f - unscaledBounds.max.y + num - 970f;
		}
		if (this.documentAsset.GetForceNoScroll() || this.documentAsset.manualForceNoScroll)
		{
			this.m_fDocumentContentOverflow = 0f;
		}
		if (LevelConfig.Active.interactShared != null && this.m_fDocumentContentOverflow < LevelConfig.Active.interactShared.documentMinOverflowForScroll)
		{
			this.m_fDocumentContentOverflow = 0f;
		}
		this.m_fDocumentContentOverflow = Mathf.Max(this.m_fDocumentContentOverflow, 0f);
		zero.x = Mathf.Round(zero.x);
		zero.y = Mathf.Round(zero.y);
		if (flag)
		{
			float num9 = -zero.y + documentSizeUnscaled.y * 0.5f;
			int l = 0;
			int count4 = this.m_hImageDatas.Count;
			while (l < count4)
			{
				DocumentAssetRenderer_Internal.DocumentImage documentImage5 = this.m_hImageDatas[l];
				if (documentImage5.m_nLayoutType == DocumentAsset.DocumentContent.LayoutType.Free)
				{
					DocumentAssetRenderer_Internal.DocumentImage documentImage6 = documentImage5;
					documentImage6.m_vPosition.y = documentImage6.m_vPosition.y + num9;
				}
				l++;
			}
			int m = 0;
			int count5 = this.m_hGlyphStrings.Count;
			while (m < count5)
			{
				if (this.m_hContentData[this.m_hGlyphStringToContentIndex[m]].m_nLayoutType == DocumentAsset.DocumentContent.LayoutType.Free)
				{
					this.m_hStringOffsets[m] = num9;
				}
				m++;
			}
		}
		Matrix4x4 localToWorldMatrix = hTransform.localToWorldMatrix;
		zero.x = Mathf.Floor(zero.x * num7);
		zero.y = Mathf.Floor(zero.y * num7);
		zero.z = Mathf.Floor(zero.z * num7);
		float num10 = this.m_fScrolling * num7;
		if (this.m_bScrollingIsStatic)
		{
			zero.y += Mathf.Round(num10);
		}
		else
		{
			zero.y += num10;
		}
		SGFW.GameUtils.MatrixMultiply_TranslateInPlace(ref localToWorldMatrix, zero);
		Vector3 vector;
		SGFW.GameUtils.Matrix4x4_GetTranslation(ref localToWorldMatrix, out vector);
		Vector3 vector2 = Vector3.zero;
		int n = 0;
		int count6 = this.m_hGlyphStrings.Count;
		while (n < count6)
		{
			vector2.x = 0f;
			vector2.y = this.m_hStringOffsets[n];
			vector2.z = 0f;
			Vector3 vOffset = this.m_hContentData[this.m_hGlyphStringToContentIndex[n]].m_vOffset;
			vOffset.y = -vOffset.y;
			vector2 += vOffset;
			vector2.x = Mathf.Floor(vector2.x * num7);
			vector2.y = Mathf.Floor(vector2.y * num7);
			vector2.z = Mathf.Floor(vector2.z * num7);
			SGFW.GameUtils.Matrix4x4_SetTranslation(ref localToWorldMatrix, vector);
			SGFW.GameUtils.MatrixMultiply_TranslateInPlace(ref localToWorldMatrix, vector2);
			this.m_hGlyphStrings[n].UpdateWorldTransform(ref localToWorldMatrix);
			n++;
		}
		SGFW.GameUtils.Matrix4x4_SetTranslation(ref localToWorldMatrix, vector);
		int num11 = 0;
		int count7 = this.m_hImageDatas.Count;
		while (num11 < count7)
		{
			this.m_hImageDatas[num11].UpdateWorldTransform(ref localToWorldMatrix, num7);
			num11++;
		}
		this.m_fDocumentTotalHeight = num;
	}

	// Token: 0x06001192 RID: 4498 RVA: 0x00090710 File Offset: 0x0008E910
	public void SetEmissiveColors(Color cEmissive, Color cEmissive2)
	{
		this.m_bHasEmissiveOverride = true;
		this.m_cEmissiveColor = cEmissive;
		this.m_cEmissiveColor2 = cEmissive2;
		int i = 0;
		int count = this.m_hGlyphStrings.Count;
		while (i < count)
		{
			this.m_hGlyphStrings[i].SetEmissiveColors(this.m_cEmissiveColor, this.m_cEmissiveColor2);
			i++;
		}
	}

	// Token: 0x06001193 RID: 4499 RVA: 0x00090768 File Offset: 0x0008E968
	public void SetAlphaScaler(float fAlphaScaler)
	{
		this.m_fAlphaScaler = fAlphaScaler;
		int i = 0;
		int count = this.m_hGlyphStrings.Count;
		while (i < count)
		{
			this.m_hGlyphStrings[i].SetAlphaScaler(this.m_fAlphaScaler);
			i++;
		}
	}

	// Token: 0x06001194 RID: 4500 RVA: 0x000907AC File Offset: 0x0008E9AC
	private void UpdateColors()
	{
		int i = 0;
		int count = this.m_hGlyphStrings.Count;
		while (i < count)
		{
			SGGlyphString sgglyphString = this.m_hGlyphStrings[i];
			if (this.m_bHasEmissiveOverride)
			{
				sgglyphString.SetEmissiveColors(this.m_cEmissiveColor, this.m_cEmissiveColor2);
			}
			sgglyphString.SetAlphaScaler(this.m_fAlphaScaler);
			i++;
		}
	}

	// Token: 0x06001195 RID: 4501 RVA: 0x00090804 File Offset: 0x0008EA04
	private float GetFadeDistance()
	{
		float num = ((LevelConfig.Active.interactShared != null) ? LevelConfig.Active.interactShared.documentFadeDistance : 50f);
		if (this.documentAsset != null && this.documentAsset.customDocumentFade)
		{
			num = this.documentAsset.customDocumentFadeDistance;
		}
		float num2 = Mathf.Min(540f - this.GetDocumentSizeUnscaled().y * 0.5f, num);
		if (!this.m_bUseDynamicScaling)
		{
			num2 *= SGFW.DeviceSpecific.GAMEVIEW_RESOLUTION_SCALER;
		}
		return num2;
	}

	// Token: 0x06001196 RID: 4502 RVA: 0x0009088C File Offset: 0x0008EA8C
	public void Draw(Camera hCamera, Transform hTransform, int nLayer)
	{
		this.m_nFrameRenderStamp = Time.renderedFrameCount;
		this.UpdateColors();
		float fadeDistance = this.GetFadeDistance();
		Vector4 vector;
		Vector4 vector2;
		float num;
		this.CalculateFadeShaderParams(hTransform, fadeDistance, out vector, out vector2, out num);
		int i = 0;
		int count = this.m_hGlyphStrings.Count;
		while (i < count)
		{
			SGGlyphString sgglyphString = this.m_hGlyphStrings[i];
			sgglyphString.SetRenderLayer(nLayer);
			sgglyphString.SetFadeParams(vector, vector2, num);
			sgglyphString.Draw(hCamera, -1, -1);
			i++;
		}
		int count2 = this.m_hImageDatas.Count;
		if (count2 > 0)
		{
			MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			shared.SetFloat(SGShaderParam.AlphaScaler, this.m_fAlphaScaler);
			shared.SetColor(SGShaderParam.EmissiveColor, new Color(0f, 0f, 0f, 0f));
			shared.SetColor(SGShaderParam.EmissiveColor2, new Color(0f, 0f, 0f, 0f));
			shared.SetVector(SGGlyphString.ShaderParams.FadePlane0, vector);
			shared.SetVector(SGGlyphString.ShaderParams.FadePlane1, vector2);
			shared.SetFloat(SGGlyphString.ShaderParams.FadePlaneDistance0, num);
			shared.SetFloat(SGGlyphString.ShaderParams.FadePlaneDistance1, num);
			shared.SetFloat(SGShaderParam.FontDistortionFix_Disable, 1f);
			Mesh imageMesh = SGHelpers.Rendering.Meshes.GetImageMesh();
			for (int j = 0; j < count2; j++)
			{
				DocumentAssetRenderer_Internal.DocumentImage documentImage = this.m_hImageDatas[j];
				if (documentImage.m_hImage != null)
				{
					shared.SetTexture(SGShaderParam.MainTex, documentImage.m_hImage);
					Graphics.DrawMesh(imageMesh, documentImage.m_mWorldTransform, documentImage.m_hMaterial, nLayer, null, 0, shared);
				}
			}
		}
	}

	// Token: 0x06001197 RID: 4503 RVA: 0x00090A22 File Offset: 0x0008EC22
	public float GetScrollNormalized()
	{
		return Mathf.InverseLerp(0f, this.m_fDocumentContentOverflow, this.m_fScrolling);
	}

	// Token: 0x06001198 RID: 4504 RVA: 0x00090A3C File Offset: 0x0008EC3C
	private void CalculateFadeShaderParams(Transform hTransform, float fFadeDistance, out Vector4 vTopPlane, out Vector4 vBottomPlane, out float fWorldFadeDistance)
	{
		Vector3 center = this.m_bounds.center;
		Matrix4x4 localToWorldMatrix = hTransform.localToWorldMatrix;
		Vector3 vector = new Vector3(0f, this.m_bounds.extents.y + fFadeDistance, 0f);
		SGHelpers.Rendering.Utils.CalculateFadePlane(center + vector, Vector3.down, fFadeDistance, localToWorldMatrix, out vTopPlane, out fWorldFadeDistance);
		SGHelpers.Rendering.Utils.CalculateFadePlane(center - vector, Vector3.up, fFadeDistance, localToWorldMatrix, out vBottomPlane, out fWorldFadeDistance);
		if (this.m_fDocumentContentOverflow <= 0f)
		{
			fWorldFadeDistance = 0f;
		}
	}

	// Token: 0x06001199 RID: 4505 RVA: 0x00090AC0 File Offset: 0x0008ECC0
	public void DrawInCommandBuffer(Transform hTransform, CommandBuffer hCommandBuffer)
	{
		this.UpdateColors();
		this.Refresh(hTransform);
		float fadeDistance = this.GetFadeDistance();
		Vector4 vector;
		Vector4 vector2;
		float num;
		this.CalculateFadeShaderParams(hTransform, fadeDistance, out vector, out vector2, out num);
		int i = 0;
		int count = this.m_hGlyphStrings.Count;
		while (i < count)
		{
			SGGlyphString sgglyphString = this.m_hGlyphStrings[i];
			sgglyphString.SetFadeParams(vector, vector2, num);
			sgglyphString.DrawInCommandBuffer(hCommandBuffer, -1, -1);
			i++;
		}
		int count2 = this.m_hImageDatas.Count;
		if (count2 > 0)
		{
			MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			shared.SetFloat(SGShaderParam.AlphaScaler, this.m_fAlphaScaler);
			shared.SetColor(SGShaderParam.EmissiveColor, new Color(0f, 0f, 0f, 0f));
			shared.SetColor(SGShaderParam.EmissiveColor2, new Color(0f, 0f, 0f, 0f));
			shared.SetVector(SGGlyphString.ShaderParams.FadePlane0, vector);
			shared.SetVector(SGGlyphString.ShaderParams.FadePlane1, vector2);
			shared.SetFloat(SGGlyphString.ShaderParams.FadePlaneDistance0, num);
			shared.SetFloat(SGGlyphString.ShaderParams.FadePlaneDistance1, num);
			shared.SetFloat(SGShaderParam.FontDistortionFix_Disable, 1f);
			Mesh imageMesh = SGHelpers.Rendering.Meshes.GetImageMesh();
			for (int j = 0; j < count2; j++)
			{
				DocumentAssetRenderer_Internal.DocumentImage documentImage = this.m_hImageDatas[j];
				if (documentImage.m_hImage != null)
				{
					shared.SetTexture(SGShaderParam.MainTex, documentImage.m_hImage);
					hCommandBuffer.DrawMesh(imageMesh, documentImage.m_mWorldTransform, documentImage.m_hMaterial, 0, 0, shared);
				}
			}
		}
	}

	// Token: 0x0600119A RID: 4506 RVA: 0x00090C4C File Offset: 0x0008EE4C
	public void Destroy()
	{
		int i = 0;
		int count = this.m_hGlyphStrings.Count;
		while (i < count)
		{
			this.m_hGlyphStrings[i].Release();
			i++;
		}
		this.m_hContentData.Clear();
		this.m_hStringOffsets.Clear();
		this.m_hGlyphStringToContentIndex.Clear();
		this.m_hGlyphStrings.Clear();
		this.m_hImageDatas.Clear();
	}

	// Token: 0x04001467 RID: 5223
	public DocumentAsset documentAsset;

	// Token: 0x04001468 RID: 5224
	private static SGObjectPool<DocumentAssetRenderer_Internal.DocumentImage> l_hImageDataPool = new SGObjectPool<DocumentAssetRenderer_Internal.DocumentImage>(64, null);

	// Token: 0x04001469 RID: 5225
	private List<SGGlyphString> m_hGlyphStrings = new List<SGGlyphString>(16);

	// Token: 0x0400146A RID: 5226
	private SGPooledList<DocumentAssetRenderer_Internal.DocumentImage> m_hImageDatas = new SGPooledList<DocumentAssetRenderer_Internal.DocumentImage>(DocumentAssetRenderer_Internal.l_hImageDataPool);

	// Token: 0x0400146B RID: 5227
	private List<DocumentAssetRenderer_Internal.ContentData> m_hContentData = new List<DocumentAssetRenderer_Internal.ContentData>(16);

	// Token: 0x0400146C RID: 5228
	private List<float> m_hStringOffsets = new List<float>(16);

	// Token: 0x0400146D RID: 5229
	private List<int> m_hGlyphStringToContentIndex = new List<int>(16);

	// Token: 0x0400146E RID: 5230
	public Bounds m_bounds;

	// Token: 0x0400146F RID: 5231
	public int m_nFrameRenderStamp = -1;

	// Token: 0x04001470 RID: 5232
	public float m_fAlphaScaler = 1f;

	// Token: 0x04001471 RID: 5233
	public Color m_cEmissiveColor = new Color(0f, 0f, 0f, 0f);

	// Token: 0x04001472 RID: 5234
	public Color m_cEmissiveColor2 = new Color(0f, 0f, 0f, 0f);

	// Token: 0x04001473 RID: 5235
	public float m_fDocumentContentOverflow = -1f;

	// Token: 0x04001474 RID: 5236
	private float m_fLastContentOffsetY;

	// Token: 0x04001475 RID: 5237
	public bool m_bScrollingIsStatic;

	// Token: 0x04001476 RID: 5238
	public float m_fScrolling;

	// Token: 0x04001477 RID: 5239
	private float m_fDocumentTotalHeight;

	// Token: 0x04001478 RID: 5240
	public bool m_bUseDynamicScaling = true;

	// Token: 0x04001479 RID: 5241
	public SGGlyphCache.FontScaling m_nFontScaling = (SGGlyphCache.FontScaling)257;

	// Token: 0x0400147A RID: 5242
	private bool m_bHasEmissiveOverride;

	// Token: 0x0400147B RID: 5243
	private static bool l_bUseDocumentDefinedScrolling = true;

	// Token: 0x020003FC RID: 1020
	private class DocumentImage
	{
		// Token: 0x06001EE9 RID: 7913 RVA: 0x000F0AA0 File Offset: 0x000EECA0
		public void CreateFromContent(float fCurrentOffset, DocumentAsset hDocumentAsset, DocumentAsset.DocumentContent hContent)
		{
			this.m_hImage = hContent.GetImage();
			this.m_vSize = hContent.imageSize;
			this.m_fPostContentOffset = hContent.postContentOffset;
			this.m_hTextPreset = hContent.textPreset;
			this.m_vScale = new Vector3(this.m_vSize.x, this.m_vSize.y, 1f);
			this.m_vPosition.x = (this.m_vPosition.y = (this.m_vPosition.z = 0f));
			this.m_vPosition.y = fCurrentOffset;
			this.m_nAlignment = hContent.GetImageAlignment();
			if (this.m_hTextPreset != null)
			{
				if ((this.m_nAlignment & SGAlignment.VTop) != SGAlignment.Invalid)
				{
					this.m_vPosition.y = fCurrentOffset - this.m_vSize.y * 0.5f;
				}
				else if ((this.m_nAlignment & SGAlignment.VBottom) != SGAlignment.Invalid)
				{
					this.m_vPosition.y = fCurrentOffset + this.m_vSize.y * 0.5f;
				}
				Vector2 vector = new Vector2(Mathf.Max(0f, this.m_hTextPreset.textRectMarginLeft), Mathf.Max(0f, this.m_hTextPreset.textRectMarginRight));
				float documentWidth = hDocumentAsset.GetDocumentWidth();
				float num = SGAlignmentHelper.CalculateMarginOffset(this.m_nAlignment, documentWidth, vector);
				float alignmentOffsetHorizontal = SGAlignmentHelper.GetAlignmentOffsetHorizontal(this.m_vSize.x, documentWidth, this.m_nAlignment);
				this.m_vPosition.x = alignmentOffsetHorizontal + num + this.m_vSize.x * 0.5f;
			}
			if (this.m_hTextPreset != null && this.m_hTextPreset.fontMaterialOverride != null)
			{
				this.m_hMaterial = this.m_hTextPreset.fontMaterialOverride;
				return;
			}
			this.m_hMaterial = SGFW.TextHandler.GetFontMaterial(SGLocalization.FontType.Default);
		}

		// Token: 0x06001EEA RID: 7914 RVA: 0x000F0C70 File Offset: 0x000EEE70
		public bool NeedsRefresh(DocumentAsset.DocumentContent hContent)
		{
			return this.m_hImage != hContent.GetImage() || this.m_vSize != hContent.imageSize || this.m_fPostContentOffset != hContent.postContentOffset || this.m_hTextPreset != hContent.textPreset || this.m_nAlignment != hContent.GetImageAlignment();
		}

		// Token: 0x06001EEB RID: 7915 RVA: 0x000F0CE0 File Offset: 0x000EEEE0
		public void UpdateWorldTransform(ref Matrix4x4 mParentTransform, float fScaling)
		{
			Vector3 vector;
			vector.x = Mathf.Floor(this.m_vPosition.x * fScaling);
			vector.y = Mathf.Floor(this.m_vPosition.y * fScaling);
			vector.z = Mathf.Floor(this.m_vPosition.z * fScaling);
			Vector3 vScale = this.m_vScale;
			vScale.x *= fScaling;
			vScale.y *= fScaling;
			vScale.z *= fScaling;
			Matrix4x4 matrix4x = Matrix4x4.TRS(vector, Quaternion.identity, vScale);
			SGFW.GameUtils.MatrixMultiply_4x3(ref mParentTransform, ref matrix4x, out this.m_mWorldTransform);
		}

		// Token: 0x04002922 RID: 10530
		public Texture2D m_hImage;

		// Token: 0x04002923 RID: 10531
		public TextPreset m_hTextPreset;

		// Token: 0x04002924 RID: 10532
		public Vector2 m_vSize;

		// Token: 0x04002925 RID: 10533
		public DocumentAsset.DocumentContent.LayoutType m_nLayoutType;

		// Token: 0x04002926 RID: 10534
		public float m_fPostContentOffset;

		// Token: 0x04002927 RID: 10535
		public Vector3 m_vPosition;

		// Token: 0x04002928 RID: 10536
		public Vector3 m_vScale;

		// Token: 0x04002929 RID: 10537
		public Material m_hMaterial;

		// Token: 0x0400292A RID: 10538
		public SGAlignment m_nAlignment;

		// Token: 0x0400292B RID: 10539
		public Matrix4x4 m_mWorldTransform;
	}

	// Token: 0x020003FD RID: 1021
	private struct ContentData
	{
		// Token: 0x06001EED RID: 7917 RVA: 0x000F0D88 File Offset: 0x000EEF88
		public ContentData(DocumentAsset.DocumentContent hContent)
		{
			this.m_nLayoutType = hContent.layoutType;
			this.m_fPostContentOffset = hContent.postContentOffset;
			this.m_vOffset = hContent.offset;
			if (hContent.type == DocumentAsset.DocumentContent.Type.Image)
			{
				this.m_fMinHeight = 0f;
				return;
			}
			this.m_fMinHeight = hContent.minHeight;
		}

		// Token: 0x06001EEE RID: 7918 RVA: 0x000F0DE0 File Offset: 0x000EEFE0
		public bool Compare(DocumentAsset.DocumentContent hContent)
		{
			return this.m_nLayoutType == hContent.layoutType && this.m_vOffset.x == hContent.offset.x && this.m_vOffset.y == hContent.offset.y && this.m_fMinHeight == hContent.minHeight && this.m_fPostContentOffset == hContent.postContentOffset;
		}

		// Token: 0x0400292C RID: 10540
		public Vector3 m_vOffset;

		// Token: 0x0400292D RID: 10541
		public float m_fPostContentOffset;

		// Token: 0x0400292E RID: 10542
		public float m_fMinHeight;

		// Token: 0x0400292F RID: 10543
		public DocumentAsset.DocumentContent.LayoutType m_nLayoutType;
	}
}
