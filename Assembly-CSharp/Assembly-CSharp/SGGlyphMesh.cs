using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000061 RID: 97
public class SGGlyphMesh
{
	// Token: 0x060003FD RID: 1021 RVA: 0x00018CC1 File Offset: 0x00016EC1
	private SGGlyphMesh()
	{
		SGGlyphMesh.InitMeshIndices();
	}

	// Token: 0x060003FE RID: 1022 RVA: 0x00018CEC File Offset: 0x00016EEC
	private static void InitMeshIndices()
	{
		if (SGGlyphMesh.l_hMeshIndicesCache == null)
		{
			SGGlyphMesh.l_hMeshIndicesCache = new short[24576];
			for (int i = 0; i < 4096; i++)
			{
				int num = i * 4;
				int num2 = i * 6;
				SGGlyphMesh.l_hMeshIndicesCache[num2] = (short)num;
				SGGlyphMesh.l_hMeshIndicesCache[num2 + 1] = (short)(1 + num);
				SGGlyphMesh.l_hMeshIndicesCache[num2 + 2] = (short)(2 + num);
				SGGlyphMesh.l_hMeshIndicesCache[num2 + 3] = (short)num;
				SGGlyphMesh.l_hMeshIndicesCache[num2 + 4] = (short)(2 + num);
				SGGlyphMesh.l_hMeshIndicesCache[num2 + 5] = (short)(3 + num);
			}
		}
	}

	// Token: 0x060003FF RID: 1023 RVA: 0x00018D70 File Offset: 0x00016F70
	private static void SetupMesh(Mesh hMesh, ref NativeArray<SGFW.GameUtils.CharHelpers.SGTextVertex> hTextVertices, int nNumGlyphMeshes)
	{
		int length = hTextVertices.Length;
		int num = nNumGlyphMeshes * 6;
		hMesh.subMeshCount = 1;
		SGGlyphMesh.l_hReusedSubMeshDescriptor.vertexCount = length;
		SGGlyphMesh.l_hReusedSubMeshDescriptor.indexCount = num;
		hMesh.SetVertexBufferParams(length, SGFW.GameUtils.CharHelpers.CachedTextVertexFormat);
		hMesh.SetVertexBufferData<SGFW.GameUtils.CharHelpers.SGTextVertex>(hTextVertices, 0, 0, length, 0, SGGlyphMesh.SilentMeshUpdateFlags);
		hMesh.SetIndexBufferParams(num, IndexFormat.UInt16);
		hMesh.SetIndexBufferData<short>(SGGlyphMesh.l_hMeshIndicesCache, 0, 0, num, SGGlyphMesh.SilentMeshUpdateFlags);
		hMesh.SetSubMesh(0, SGGlyphMesh.l_hReusedSubMeshDescriptor, SGGlyphMesh.SilentMeshUpdateFlags);
		hMesh.UploadMeshData(false);
	}

	// Token: 0x06000400 RID: 1024 RVA: 0x00018DFC File Offset: 0x00016FFC
	private static void CreateMeshFromGlyphMeshes_Internal(bool bDynamic, Mesh hMesh, List<SGGlyphMesh> hGlyphMeshes)
	{
		hMesh.Clear();
		int num = hGlyphMeshes.Count;
		if (num == 0)
		{
			return;
		}
		SGGlyphMesh.InitMeshIndices();
		num = Mathf.Min(num, 4096);
		int num2 = num * 4;
		NativeArray<SGFW.GameUtils.CharHelpers.SGTextVertex> nativeArray = new NativeArray<SGFW.GameUtils.CharHelpers.SGTextVertex>(num2, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
		if (bDynamic)
		{
			for (int i = 0; i < num; i++)
			{
				int num3 = i * 4;
				SGGlyphMesh sgglyphMesh = hGlyphMeshes[i];
				Matrix4x4 matrix4x;
				sgglyphMesh.GetLocalTransform(out matrix4x);
				SGFW.GameUtils.CharHelpers.GetTransformedCharVertices(SGGlyphMesh.l_hCache, sgglyphMesh.m_hGlyph, ref sgglyphMesh.m_hGlyph.m_characterRectDynamic, ref matrix4x);
				nativeArray[num3] = SGGlyphMesh.l_hCache[0];
				nativeArray[num3 + 1] = SGGlyphMesh.l_hCache[1];
				nativeArray[num3 + 2] = SGGlyphMesh.l_hCache[2];
				nativeArray[num3 + 3] = SGGlyphMesh.l_hCache[3];
			}
		}
		else
		{
			for (int j = 0; j < num; j++)
			{
				int num4 = j * 4;
				SGGlyphMesh sgglyphMesh2 = hGlyphMeshes[j];
				Matrix4x4 matrix4x;
				sgglyphMesh2.GetLocalTransform(out matrix4x);
				SGFW.GameUtils.CharHelpers.GetTransformedCharVertices(SGGlyphMesh.l_hCache, sgglyphMesh2.m_hGlyph, ref sgglyphMesh2.m_hGlyph.m_characterRect, ref matrix4x);
				nativeArray[num4] = SGGlyphMesh.l_hCache[0];
				nativeArray[num4 + 1] = SGGlyphMesh.l_hCache[1];
				nativeArray[num4 + 2] = SGGlyphMesh.l_hCache[2];
				nativeArray[num4 + 3] = SGGlyphMesh.l_hCache[3];
			}
		}
		SGGlyphMesh.SetupMesh(hMesh, ref nativeArray, num);
		nativeArray.Dispose();
	}

	// Token: 0x06000401 RID: 1025 RVA: 0x00018F9C File Offset: 0x0001719C
	private static void CreateMeshFromGlyphMeshes_Internal_NoAnimSupport(bool bDynamic, Mesh hMesh, List<SGGlyphMesh> hGlyphMeshes)
	{
		hMesh.Clear();
		int num = hGlyphMeshes.Count;
		if (num == 0)
		{
			return;
		}
		SGGlyphMesh.InitMeshIndices();
		num = Mathf.Min(num, 4096);
		int num2 = num * 4;
		NativeArray<SGFW.GameUtils.CharHelpers.SGTextVertex> nativeArray = new NativeArray<SGFW.GameUtils.CharHelpers.SGTextVertex>(num2, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
		Matrix4x4 identity = Matrix4x4.identity;
		if (bDynamic)
		{
			for (int i = 0; i < num; i++)
			{
				int num3 = i * 4;
				SGGlyphMesh sgglyphMesh = hGlyphMeshes[i];
				identity.m03 = sgglyphMesh.m_vLocalPosition.x;
				identity.m13 = sgglyphMesh.m_vLocalPosition.y;
				SGFW.GameUtils.CharHelpers.GetTransformedCharVerticesStatic(ref nativeArray, num3, sgglyphMesh.m_hGlyph, ref sgglyphMesh.m_hGlyph.m_characterRectDynamic, ref identity);
			}
		}
		else
		{
			for (int j = 0; j < num; j++)
			{
				int num4 = j * 4;
				SGGlyphMesh sgglyphMesh2 = hGlyphMeshes[j];
				identity.m03 = sgglyphMesh2.m_vLocalPosition.x;
				identity.m13 = sgglyphMesh2.m_vLocalPosition.y;
				SGFW.GameUtils.CharHelpers.GetTransformedCharVerticesStatic(ref nativeArray, num4, sgglyphMesh2.m_hGlyph, ref sgglyphMesh2.m_hGlyph.m_characterRect, ref identity);
			}
		}
		SGGlyphMesh.SetupMesh(hMesh, ref nativeArray, num);
		nativeArray.Dispose();
	}

	// Token: 0x06000402 RID: 1026 RVA: 0x000190BC File Offset: 0x000172BC
	public static void CreateMeshFromGlyphMeshesDynamic(Mesh hMesh, List<SGGlyphMesh> hGlyphMeshes)
	{
		SGGlyphMesh.CreateMeshFromGlyphMeshes_Internal_NoAnimSupport(true, hMesh, hGlyphMeshes);
	}

	// Token: 0x06000403 RID: 1027 RVA: 0x000190C6 File Offset: 0x000172C6
	public static void CreateMeshFromGlyphMeshes(Mesh hMesh, List<SGGlyphMesh> hGlyphMeshes)
	{
		SGGlyphMesh.CreateMeshFromGlyphMeshes_Internal_NoAnimSupport(false, hMesh, hGlyphMeshes);
	}

	// Token: 0x06000404 RID: 1028 RVA: 0x000190D0 File Offset: 0x000172D0
	public void InitTransform(float fOffsetX, Vector2 vPivotAdjust)
	{
		this.m_vLocalPosition.x = fOffsetX;
		this.m_vInitialPos.x = fOffsetX;
		this.m_vInitialPos.y = (this.m_vLocalPosition.y = 0f);
		this.m_vLocalScale.x = (this.m_vLocalScale.y = 1f);
		this.m_qLocalRotation.x = (this.m_qLocalRotation.y = (this.m_qLocalRotation.z = 0f));
		this.m_qLocalRotation.w = 1f;
		this.m_vPivotAdjust.x = vPivotAdjust.x;
		this.m_vPivotAdjust.y = vPivotAdjust.y;
	}

	// Token: 0x06000405 RID: 1029 RVA: 0x00019191 File Offset: 0x00017391
	public void SetPivotAdjust(Vector2 vPivotAdjust)
	{
		this.m_vPivotAdjust.x = vPivotAdjust.x;
		this.m_vPivotAdjust.y = vPivotAdjust.y;
	}

	// Token: 0x06000406 RID: 1030 RVA: 0x000191B8 File Offset: 0x000173B8
	public void UpdateWorldTransform(ref Matrix4x4 mParentMatrix)
	{
		Matrix4x4 matrix4x;
		matrix4x.m30 = 0f;
		matrix4x.m31 = 0f;
		matrix4x.m32 = 0f;
		matrix4x.m33 = 1f;
		float w = this.m_qLocalRotation.w;
		float x = this.m_qLocalRotation.x;
		float y = this.m_qLocalRotation.y;
		float z = this.m_qLocalRotation.z;
		matrix4x.m00 = 2f * (w * w + x * x) - 1f;
		matrix4x.m01 = 2f * (x * y - w * z);
		matrix4x.m02 = 2f * (x * z + w * y);
		matrix4x.m10 = 2f * (x * y + w * z);
		matrix4x.m11 = 2f * (w * w + y * y) - 1f;
		matrix4x.m12 = 2f * (y * z - w * x);
		matrix4x.m20 = 2f * (x * z - w * y);
		matrix4x.m21 = 2f * (y * z + w * x);
		matrix4x.m22 = 2f * (w * w + z * z) - 1f;
		matrix4x.m00 *= this.m_vLocalScale.x;
		matrix4x.m10 *= this.m_vLocalScale.x;
		matrix4x.m20 *= this.m_vLocalScale.x;
		matrix4x.m01 *= this.m_vLocalScale.y;
		matrix4x.m11 *= this.m_vLocalScale.y;
		matrix4x.m21 *= this.m_vLocalScale.y;
		matrix4x.m03 = this.m_vLocalPosition.x - this.m_vPivotAdjust.x;
		matrix4x.m13 = this.m_vLocalPosition.y - this.m_vPivotAdjust.y;
		matrix4x.m03 = matrix4x.m00 * this.m_vPivotAdjust.x + matrix4x.m01 * this.m_vPivotAdjust.y + matrix4x.m03;
		matrix4x.m13 = matrix4x.m10 * this.m_vPivotAdjust.x + matrix4x.m11 * this.m_vPivotAdjust.y + matrix4x.m13;
		matrix4x.m23 = matrix4x.m20 * this.m_vPivotAdjust.x + matrix4x.m21 * this.m_vPivotAdjust.y;
		SGFW.GameUtils.MatrixMultiply_4x3(ref mParentMatrix, ref matrix4x, out this.m_mTransform);
	}

	// Token: 0x06000407 RID: 1031 RVA: 0x00019454 File Offset: 0x00017654
	private void GetLocalTransform(out Matrix4x4 mLocalTransform)
	{
		mLocalTransform.m30 = 0f;
		mLocalTransform.m31 = 0f;
		mLocalTransform.m32 = 0f;
		mLocalTransform.m33 = 1f;
		float w = this.m_qLocalRotation.w;
		float x = this.m_qLocalRotation.x;
		float y = this.m_qLocalRotation.y;
		float z = this.m_qLocalRotation.z;
		mLocalTransform.m00 = 2f * (w * w + x * x) - 1f;
		mLocalTransform.m01 = 2f * (x * y - w * z);
		mLocalTransform.m02 = 2f * (x * z + w * y);
		mLocalTransform.m10 = 2f * (x * y + w * z);
		mLocalTransform.m11 = 2f * (w * w + y * y) - 1f;
		mLocalTransform.m12 = 2f * (y * z - w * x);
		mLocalTransform.m20 = 2f * (x * z - w * y);
		mLocalTransform.m21 = 2f * (y * z + w * x);
		mLocalTransform.m22 = 2f * (w * w + z * z) - 1f;
		mLocalTransform.m00 *= this.m_vLocalScale.x;
		mLocalTransform.m10 *= this.m_vLocalScale.x;
		mLocalTransform.m20 *= this.m_vLocalScale.x;
		mLocalTransform.m01 *= this.m_vLocalScale.y;
		mLocalTransform.m11 *= this.m_vLocalScale.y;
		mLocalTransform.m21 *= this.m_vLocalScale.y;
		mLocalTransform.m03 = this.m_vLocalPosition.x - this.m_vPivotAdjust.x;
		mLocalTransform.m13 = this.m_vLocalPosition.y - this.m_vPivotAdjust.y;
		mLocalTransform.m03 = mLocalTransform.m00 * this.m_vPivotAdjust.x + mLocalTransform.m01 * this.m_vPivotAdjust.y + mLocalTransform.m03;
		mLocalTransform.m13 = mLocalTransform.m10 * this.m_vPivotAdjust.x + mLocalTransform.m11 * this.m_vPivotAdjust.y + mLocalTransform.m13;
		mLocalTransform.m23 = mLocalTransform.m20 * this.m_vPivotAdjust.x + mLocalTransform.m21 * this.m_vPivotAdjust.y;
	}

	// Token: 0x06000408 RID: 1032 RVA: 0x000196C4 File Offset: 0x000178C4
	private void GetLocalTransformStatic(out Matrix4x4 mLocalTransform)
	{
		mLocalTransform.m00 = 1f;
		mLocalTransform.m01 = 0f;
		mLocalTransform.m02 = 0f;
		mLocalTransform.m10 = 0f;
		mLocalTransform.m11 = 1f;
		mLocalTransform.m12 = 0f;
		mLocalTransform.m20 = 0f;
		mLocalTransform.m21 = 0f;
		mLocalTransform.m22 = 1f;
		mLocalTransform.m03 = this.m_vLocalPosition.x;
		mLocalTransform.m13 = this.m_vLocalPosition.y;
		mLocalTransform.m23 = 0f;
		mLocalTransform.m30 = 0f;
		mLocalTransform.m31 = 0f;
		mLocalTransform.m32 = 0f;
		mLocalTransform.m33 = 1f;
	}

	// Token: 0x06000409 RID: 1033 RVA: 0x00019790 File Offset: 0x00017990
	public void DrawMesh(Camera hCamera, Material hMaterial, int nRenderLayer)
	{
		Graphics.DrawMesh(this.m_bUseDynamicScaling ? this.m_hGlyph.m_hGlyphMeshDynamic : this.m_hGlyph.m_hGlyphMesh, this.m_mTransform, hMaterial, nRenderLayer, hCamera, 0, this.m_hPropertyBlock, ShadowCastingMode.Off, false, null, LightProbeUsage.Off);
	}

	// Token: 0x0600040A RID: 1034 RVA: 0x000197D6 File Offset: 0x000179D6
	public void DrawInCommandBuffer(CommandBuffer hCommandBuffer, Material hMaterial)
	{
		hCommandBuffer.DrawMesh(this.m_bUseDynamicScaling ? this.m_hGlyph.m_hGlyphMeshDynamic : this.m_hGlyph.m_hGlyphMesh, this.m_mTransform, hMaterial, 0, 0, this.m_hPropertyBlock);
	}

	// Token: 0x0600040B RID: 1035 RVA: 0x00019810 File Offset: 0x00017A10
	public void DrawImageMesh(Camera hCamera, Material hMaterial, int nRenderLayer, SGTextHandler hTextHandler)
	{
		if (this.m_hGlyph.m_nSpecialGlyphType == SGGlyph.SpecialGlyphType.Image)
		{
			SGSpecialGlyph.Image image = (SGSpecialGlyph.Image)this.m_hGlyph;
			hTextHandler.BackupPropertyBlock(this.m_hPropertyBlock);
			this.m_hPropertyBlock.SetTexture(SGShaderParam.MainTex, image.GetTexture());
			this.m_hPropertyBlock.SetFloat(SGShaderParam.FontDistortionFix_Disable, 1f);
			Graphics.DrawMesh(this.m_bUseDynamicScaling ? this.m_hGlyph.m_hGlyphMeshDynamic : this.m_hGlyph.m_hGlyphMesh, this.m_mTransform, hMaterial, nRenderLayer, hCamera, 0, this.m_hPropertyBlock, ShadowCastingMode.Off, false, null, LightProbeUsage.Off);
			hTextHandler.RestorePropertyBlock(this.m_hPropertyBlock);
		}
	}

	// Token: 0x040005AA RID: 1450
	private Matrix4x4 m_mTransform = Matrix4x4.identity;

	// Token: 0x040005AB RID: 1451
	public SGGlyph m_hGlyph;

	// Token: 0x040005AC RID: 1452
	private SGGlyphMesh m_hNextLink;

	// Token: 0x040005AD RID: 1453
	public Vector2 m_vLocalPosition;

	// Token: 0x040005AE RID: 1454
	public Vector2 m_vLocalScale;

	// Token: 0x040005AF RID: 1455
	private Vector2 m_vPivotAdjust;

	// Token: 0x040005B0 RID: 1456
	public Quaternion m_qLocalRotation;

	// Token: 0x040005B1 RID: 1457
	public Vector2 m_vInitialPos = Vector2.zero;

	// Token: 0x040005B2 RID: 1458
	public MaterialPropertyBlock m_hPropertyBlock;

	// Token: 0x040005B3 RID: 1459
	public int m_nLineIndex;

	// Token: 0x040005B4 RID: 1460
	public int m_nCharacterInString;

	// Token: 0x040005B5 RID: 1461
	public bool m_bUseDynamicScaling = true;

	// Token: 0x040005B6 RID: 1462
	public const int MAX_CHARACTERS_IN_STRING = 4096;

	// Token: 0x040005B7 RID: 1463
	private static short[] l_hMeshIndicesCache;

	// Token: 0x040005B8 RID: 1464
	private static readonly SGFW.GameUtils.CharHelpers.SGTextVertex[] l_hCache = new SGFW.GameUtils.CharHelpers.SGTextVertex[4];

	// Token: 0x040005B9 RID: 1465
	public static readonly MeshUpdateFlags SilentMeshUpdateFlags = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontResetBoneBounds | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontRecalculateBounds;

	// Token: 0x040005BA RID: 1466
	private static SubMeshDescriptor l_hReusedSubMeshDescriptor = new SubMeshDescriptor(0, 0, MeshTopology.Triangles);

	// Token: 0x02000248 RID: 584
	public struct LinkedStack
	{
		// Token: 0x06001B73 RID: 7027 RVA: 0x000E2B54 File Offset: 0x000E0D54
		public LinkedStack(int nInitialInstances)
		{
			this.m_hRoot = null;
			for (int i = 0; i < nInitialInstances; i++)
			{
				this.Push(new SGGlyphMesh());
			}
		}

		// Token: 0x06001B74 RID: 7028 RVA: 0x000E2B80 File Offset: 0x000E0D80
		public SGGlyphMesh Pop(SGGlyph hGlyph)
		{
			if (this.m_hRoot == null)
			{
				for (int i = 0; i < 15; i++)
				{
					this.Push(new SGGlyphMesh());
				}
				return new SGGlyphMesh
				{
					m_hGlyph = hGlyph
				};
			}
			SGGlyphMesh hRoot = this.m_hRoot;
			this.m_hRoot = this.m_hRoot.m_hNextLink;
			hRoot.m_hGlyph = hGlyph;
			hRoot.m_hNextLink = null;
			return hRoot;
		}

		// Token: 0x06001B75 RID: 7029 RVA: 0x000E2BDF File Offset: 0x000E0DDF
		public void Push(SGGlyphMesh hGlyphString)
		{
			hGlyphString.m_hGlyph = null;
			hGlyphString.m_hNextLink = this.m_hRoot;
			this.m_hRoot = hGlyphString;
		}

		// Token: 0x06001B76 RID: 7030 RVA: 0x000E2BFC File Offset: 0x000E0DFC
		public void Remove(SGGlyphMesh hGlyphString)
		{
			if (this.m_hRoot == hGlyphString)
			{
				this.m_hRoot = hGlyphString.m_hNextLink;
			}
			for (SGGlyphMesh sgglyphMesh = this.m_hRoot; sgglyphMesh != null; sgglyphMesh = sgglyphMesh.m_hNextLink)
			{
				if (sgglyphMesh.m_hNextLink == hGlyphString)
				{
					sgglyphMesh.m_hNextLink = hGlyphString.m_hNextLink;
					break;
				}
			}
			hGlyphString.m_hNextLink = null;
		}

		// Token: 0x0400213C RID: 8508
		public SGGlyphMesh m_hRoot;
	}

	// Token: 0x02000249 RID: 585
	public class MaterialCache
	{
		// Token: 0x06001B77 RID: 7031 RVA: 0x000E2C4F File Offset: 0x000E0E4F
		public static void OnPreLanguageChanged(SGTextHandler hTextHandler)
		{
			SGGlyphMesh.MaterialCache.RebuildTextureReferences();
		}

		// Token: 0x06001B78 RID: 7032 RVA: 0x000E2C58 File Offset: 0x000E0E58
		public static void RebuildTextureReferences()
		{
			SGTextHandler.GlyphCaching hGlyphCaching = SGFW.TextHandler.m_hGlyphCaching;
			int i = 0;
			int count = hGlyphCaching.m_hMaterialCaches.Count;
			while (i < count)
			{
				hGlyphCaching.m_hMaterialCaches[i].RebuildMaterialTextureReferences();
				i++;
			}
		}

		// Token: 0x06001B79 RID: 7033 RVA: 0x000E2C9C File Offset: 0x000E0E9C
		public static SGGlyphMesh.MaterialCache GetMaterialCache(SGLocalization.FontType nFontType)
		{
			SGTextHandler textHandler = SGFW.TextHandler;
			SGTextHandler.GlyphCaching hGlyphCaching = textHandler.m_hGlyphCaching;
			if (textHandler.m_hGlyphCaching.m_hMaterialCaches.Count == 0)
			{
				for (SGGlyphString sgglyphString = textHandler.m_hGlyphCaching.m_hGlyphStringCache.m_hRoot; sgglyphString != null; sgglyphString = sgglyphString.m_hNextLink)
				{
					sgglyphString.WarmupBatchedMesh();
				}
				textHandler.OnPreLanguageChanged += SGGlyphMesh.MaterialCache.OnPreLanguageChanged;
				hGlyphCaching.WarmupMaterialBlockCache(256);
			}
			int i = 0;
			int count = hGlyphCaching.m_hMaterialCaches.Count;
			while (i < count)
			{
				SGGlyphMesh.MaterialCache materialCache = hGlyphCaching.m_hMaterialCaches[i];
				if (materialCache.m_nFontType == nFontType)
				{
					return materialCache;
				}
				i++;
			}
			SGGlyphMesh.MaterialCache materialCache2 = new SGGlyphMesh.MaterialCache(nFontType);
			hGlyphCaching.m_hMaterialCaches.Add(materialCache2);
			return materialCache2;
		}

		// Token: 0x06001B7A RID: 7034 RVA: 0x000E2D56 File Offset: 0x000E0F56
		public static void ReleaseCache(SGGlyphMesh.MaterialCache hCache)
		{
		}

		// Token: 0x06001B7B RID: 7035 RVA: 0x000E2D58 File Offset: 0x000E0F58
		public MaterialCache(SGLocalization.FontType nFontType)
		{
			this.m_nFontType = nFontType;
			Font font = SGFW.TextHandler.GetFont(nFontType);
			this.m_hFontTexture = font.material.GetTexture(this.m_nMainTexShaderParam);
		}

		// Token: 0x06001B7C RID: 7036 RVA: 0x000E2DB0 File Offset: 0x000E0FB0
		public Texture GetFontTexture()
		{
			return this.m_hFontTexture;
		}

		// Token: 0x06001B7D RID: 7037 RVA: 0x000E2DB8 File Offset: 0x000E0FB8
		public void Destroy()
		{
			foreach (KeyValuePair<Material, SGGlyphMesh.MaterialCache.MaterialWrapper> keyValuePair in this.m_hMaterialOverrideLookup)
			{
				keyValuePair.Value.Destroy();
			}
			this.m_hMaterialOverrideLookup.Clear();
		}

		// Token: 0x06001B7E RID: 7038 RVA: 0x000E2E1C File Offset: 0x000E101C
		private void RebuildMaterialTextureReferences()
		{
			Font font = SGFW.TextHandler.GetFont(this.m_nFontType);
			if (font == null)
			{
				return;
			}
			Texture mainTexture = font.material.mainTexture;
			bool flag = SGTextHandler.BlockFontDistortion();
			int num = Shader.PropertyToID("_DistortionStrength");
			this.m_hFontTexture = mainTexture;
			foreach (KeyValuePair<Material, SGGlyphMesh.MaterialCache.MaterialWrapper> keyValuePair in this.m_hMaterialOverrideLookup)
			{
				keyValuePair.Value.m_hMaterial.SetTexture(SGShaderParam.MainTex, this.m_hFontTexture);
				if (flag)
				{
					keyValuePair.Value.m_hMaterial.SetFloat(num, 0f);
				}
				else
				{
					keyValuePair.Value.m_hMaterial.SetFloat(num, keyValuePair.Key.GetFloat(num));
				}
			}
		}

		// Token: 0x06001B7F RID: 7039 RVA: 0x000E2F00 File Offset: 0x000E1100
		public Material GetMaterialInstance(Material hBaseMaterial)
		{
			SGGlyphMesh.MaterialCache.MaterialWrapper materialWrapper;
			if (!this.m_hMaterialOverrideLookup.TryGetValue(hBaseMaterial, out materialWrapper))
			{
				materialWrapper = (this.m_hMaterialOverrideLookup[hBaseMaterial] = new SGGlyphMesh.MaterialCache.MaterialWrapper(hBaseMaterial));
				materialWrapper.m_hMaterial.SetTexture(SGShaderParam.MainTex, this.m_hFontTexture);
			}
			if (materialWrapper.m_hMaterial == null)
			{
				materialWrapper.m_hMaterial = global::UnityEngine.Object.Instantiate<Material>(hBaseMaterial);
				materialWrapper.m_hMaterial.SetTexture(SGShaderParam.MainTex, this.m_hFontTexture);
			}
			return materialWrapper.m_hMaterial;
		}

		// Token: 0x06001B80 RID: 7040 RVA: 0x000E2F7D File Offset: 0x000E117D
		public void ReturnMaterialInstance(Material hBaseMaterial, Material hInstanceMaterial)
		{
		}

		// Token: 0x0400213D RID: 8509
		private Texture m_hFontTexture;

		// Token: 0x0400213E RID: 8510
		private int m_nMainTexShaderParam = Shader.PropertyToID("_MainTex");

		// Token: 0x0400213F RID: 8511
		private SGLocalization.FontType m_nFontType;

		// Token: 0x04002140 RID: 8512
		private Dictionary<Material, SGGlyphMesh.MaterialCache.MaterialWrapper> m_hMaterialOverrideLookup = new Dictionary<Material, SGGlyphMesh.MaterialCache.MaterialWrapper>();

		// Token: 0x020004F5 RID: 1269
		private class MaterialWrapper
		{
			// Token: 0x060021CA RID: 8650 RVA: 0x000FE26E File Offset: 0x000FC46E
			public MaterialWrapper(Material hMaterial)
			{
				this.m_hMaterial = global::UnityEngine.Object.Instantiate<Material>(hMaterial);
			}

			// Token: 0x060021CB RID: 8651 RVA: 0x000FE282 File Offset: 0x000FC482
			public void Destroy()
			{
				if (Application.isPlaying)
				{
					global::UnityEngine.Object.Destroy(this.m_hMaterial);
				}
				else
				{
					global::UnityEngine.Object.DestroyImmediate(this.m_hMaterial);
				}
				this.m_hMaterial = null;
			}

			// Token: 0x04002EB5 RID: 11957
			public Material m_hMaterial;
		}
	}

	// Token: 0x0200024A RID: 586
	public struct GlyphImageRendererHelper : IDisposable
	{
		// Token: 0x06001B81 RID: 7041 RVA: 0x000E2F80 File Offset: 0x000E1180
		public static void DrawRangeInCommandBuffer(List<SGGlyphMesh> hMeshes, bool bUseDynamicScaling, Material hMaterial, SGTextHandler hTextHandler, CommandBuffer hCommandBuffer, int nStartCharacterIndex, int nEndCharacterIndex)
		{
			int count = hMeshes.Count;
			if (count > 0)
			{
				using (SGGlyphMesh.GlyphImageRendererHelper glyphImageRendererHelper = new SGGlyphMesh.GlyphImageRendererHelper(bUseDynamicScaling, hMaterial, hTextHandler, hCommandBuffer))
				{
					int num = -1;
					int num2 = -1;
					for (int i = 0; i < count; i++)
					{
						SGGlyphMesh sgglyphMesh = hMeshes[i];
						if (sgglyphMesh.m_nCharacterInString >= nStartCharacterIndex && sgglyphMesh.m_nCharacterInString >= nStartCharacterIndex)
						{
							if (num == -1)
							{
								num = i;
							}
							if (sgglyphMesh.m_nCharacterInString > nEndCharacterIndex)
							{
								break;
							}
							num2 = i;
						}
					}
					if (num2 >= 0)
					{
						num2++;
					}
					int num3;
					for (int j = num; j < num2; j += num3)
					{
						SGGlyphMesh sgglyphMesh2 = hMeshes[j];
						SGGlyph hGlyph = sgglyphMesh2.m_hGlyph;
						num3 = 1;
						if (hGlyph.m_bAllowImageBatchingByTextureRepeat)
						{
							int num4 = j + 1;
							int nLineIndex = sgglyphMesh2.m_nLineIndex;
							int num5 = sgglyphMesh2.m_nCharacterInString + 1;
							SGGlyphMesh sgglyphMesh3 = ((num4 < num2) ? hMeshes[num4] : null);
							while (sgglyphMesh3 != null && sgglyphMesh3.m_hGlyph == hGlyph && num5 == sgglyphMesh3.m_nCharacterInString && nLineIndex == sgglyphMesh3.m_nLineIndex)
							{
								num3++;
								num4++;
								num5++;
								sgglyphMesh3 = ((num4 < num2) ? hMeshes[num4] : null);
							}
						}
						glyphImageRendererHelper.DrawImage(sgglyphMesh2, num3);
					}
				}
			}
		}

		// Token: 0x06001B82 RID: 7042 RVA: 0x000E30DC File Offset: 0x000E12DC
		public static void DrawInCommandBuffer(List<SGGlyphMesh> hMeshes, bool bUseDynamicScaling, Material hMaterial, SGTextHandler hTextHandler, CommandBuffer hCommandBuffer)
		{
			int count = hMeshes.Count;
			if (count > 0)
			{
				using (SGGlyphMesh.GlyphImageRendererHelper glyphImageRendererHelper = new SGGlyphMesh.GlyphImageRendererHelper(bUseDynamicScaling, hMaterial, hTextHandler, hCommandBuffer))
				{
					int num;
					for (int i = 0; i < count; i += num)
					{
						SGGlyphMesh sgglyphMesh = hMeshes[i];
						SGGlyph hGlyph = sgglyphMesh.m_hGlyph;
						num = 1;
						if (hGlyph.m_bAllowImageBatchingByTextureRepeat)
						{
							int num2 = i + 1;
							int nLineIndex = sgglyphMesh.m_nLineIndex;
							int num3 = sgglyphMesh.m_nCharacterInString + 1;
							SGGlyphMesh sgglyphMesh2 = ((num2 < count) ? hMeshes[num2] : null);
							while (sgglyphMesh2 != null && sgglyphMesh2.m_hGlyph == hGlyph && num3 == sgglyphMesh2.m_nCharacterInString && nLineIndex == sgglyphMesh2.m_nLineIndex)
							{
								num++;
								num2++;
								num3++;
								sgglyphMesh2 = ((num2 < count) ? hMeshes[num2] : null);
							}
						}
						glyphImageRendererHelper.DrawImage(sgglyphMesh, num);
					}
				}
			}
		}

		// Token: 0x06001B83 RID: 7043 RVA: 0x000E31D0 File Offset: 0x000E13D0
		public GlyphImageRendererHelper(bool bUseDynamicScaling, Material hMaterial, SGTextHandler hTextHandler, CommandBuffer hCommandBuffer)
		{
			this.m_hTextHandler = hTextHandler;
			this.m_hCommandBuffer = hCommandBuffer;
			this.m_bUseDynamicScaling = bUseDynamicScaling;
			this.m_hMaterial = hMaterial;
			this.m_nHorizontalInstances = 1;
			this.m_hMesh = null;
			this.m_hCurrentImage = null;
			this.m_hLastSetTexture = null;
			this.m_hCurrentPropertyBlock = null;
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x000E3220 File Offset: 0x000E1420
		private void SetupRenderState(SGGlyphMesh hGlyphMesh, SGSpecialGlyph.Image hImage)
		{
			this.m_hCurrentImage = hImage;
			Texture texture = this.m_hCurrentImage.GetTexture();
			this.m_hMesh = (this.m_bUseDynamicScaling ? hGlyphMesh.m_hGlyph.m_hGlyphMeshDynamic : hGlyphMesh.m_hGlyph.m_hGlyphMesh);
			if (this.m_hLastSetTexture != texture)
			{
				this.m_hCurrentPropertyBlock.SetTexture(SGShaderParam.MainTex, texture);
				this.m_hLastSetTexture = texture;
			}
		}

		// Token: 0x06001B85 RID: 7045 RVA: 0x000E328C File Offset: 0x000E148C
		private void SetHorizontalInstances(int nInstances)
		{
			this.m_nHorizontalInstances = nInstances;
			Vector4 vector;
			vector.x = (float)this.m_nHorizontalInstances;
			vector.y = 1f;
			vector.z = 0f;
			vector.w = 0f;
			SGGlyphMesh.GlyphImageRendererHelper.l_mReusedScaleMatrix.m00 = (float)this.m_nHorizontalInstances;
			this.m_hCurrentPropertyBlock.SetVector(SGShaderParam.MainTex_ST, vector);
		}

		// Token: 0x06001B86 RID: 7046 RVA: 0x000E32F4 File Offset: 0x000E14F4
		public void DrawImage(SGGlyphMesh hGlyphMesh, int nHorizontalInstances)
		{
			if (hGlyphMesh.m_hGlyph.m_nSpecialGlyphType == SGGlyph.SpecialGlyphType.Image)
			{
				SGSpecialGlyph.Image image = (SGSpecialGlyph.Image)hGlyphMesh.m_hGlyph;
				if (this.m_hCurrentImage == image && this.m_hCurrentPropertyBlock == hGlyphMesh.m_hPropertyBlock)
				{
					if (this.m_nHorizontalInstances != nHorizontalInstances)
					{
						this.SetHorizontalInstances(nHorizontalInstances);
					}
					if (this.m_nHorizontalInstances > 1)
					{
						Matrix4x4 matrix4x;
						SGFW.GameUtils.MatrixMultiply(ref hGlyphMesh.m_mTransform, ref SGGlyphMesh.GlyphImageRendererHelper.l_mReusedScaleMatrix, out matrix4x);
						this.m_hCommandBuffer.DrawMesh(this.m_hMesh, matrix4x, this.m_hMaterial, 0, 0, this.m_hCurrentPropertyBlock);
						return;
					}
					this.m_hCommandBuffer.DrawMesh(this.m_hMesh, hGlyphMesh.m_mTransform, this.m_hMaterial, 0, 0, this.m_hCurrentPropertyBlock);
					return;
				}
				else
				{
					if (this.m_hCurrentPropertyBlock != hGlyphMesh.m_hPropertyBlock)
					{
						if (this.m_hCurrentPropertyBlock != null)
						{
							this.m_hTextHandler.RestorePropertyBlock(this.m_hCurrentPropertyBlock);
						}
						this.m_hCurrentPropertyBlock = hGlyphMesh.m_hPropertyBlock;
						this.m_hTextHandler.BackupPropertyBlock(this.m_hCurrentPropertyBlock);
						this.m_hCurrentPropertyBlock.SetFloat(SGShaderParam.FontDistortionFix_Disable, 1f);
						this.m_hLastSetTexture = null;
					}
					this.SetupRenderState(hGlyphMesh, image);
					if (this.m_nHorizontalInstances != nHorizontalInstances)
					{
						this.SetHorizontalInstances(nHorizontalInstances);
					}
					if (this.m_nHorizontalInstances > 1)
					{
						Matrix4x4 matrix4x2;
						SGFW.GameUtils.MatrixMultiply(ref hGlyphMesh.m_mTransform, ref SGGlyphMesh.GlyphImageRendererHelper.l_mReusedScaleMatrix, out matrix4x2);
						this.m_hCommandBuffer.DrawMesh(this.m_hMesh, matrix4x2, this.m_hMaterial, 0, 0, this.m_hCurrentPropertyBlock);
						return;
					}
					this.m_hCommandBuffer.DrawMesh(this.m_hMesh, hGlyphMesh.m_mTransform, this.m_hMaterial, 0, 0, this.m_hCurrentPropertyBlock);
				}
			}
		}

		// Token: 0x06001B87 RID: 7047 RVA: 0x000E3484 File Offset: 0x000E1684
		void IDisposable.Dispose()
		{
			if (this.m_hCurrentPropertyBlock != null)
			{
				this.m_hTextHandler.RestorePropertyBlock(this.m_hCurrentPropertyBlock);
			}
		}

		// Token: 0x04002141 RID: 8513
		private Mesh m_hMesh;

		// Token: 0x04002142 RID: 8514
		private SGSpecialGlyph.Image m_hCurrentImage;

		// Token: 0x04002143 RID: 8515
		private MaterialPropertyBlock m_hCurrentPropertyBlock;

		// Token: 0x04002144 RID: 8516
		private Texture m_hLastSetTexture;

		// Token: 0x04002145 RID: 8517
		private int m_nHorizontalInstances;

		// Token: 0x04002146 RID: 8518
		private readonly Material m_hMaterial;

		// Token: 0x04002147 RID: 8519
		private readonly SGTextHandler m_hTextHandler;

		// Token: 0x04002148 RID: 8520
		private readonly CommandBuffer m_hCommandBuffer;

		// Token: 0x04002149 RID: 8521
		private readonly bool m_bUseDynamicScaling;

		// Token: 0x0400214A RID: 8522
		private static Matrix4x4 l_mReusedScaleMatrix = Matrix4x4.identity;
	}
}
