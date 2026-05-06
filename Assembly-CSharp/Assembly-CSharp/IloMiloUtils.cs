using System;
using UnityEngine;

// Token: 0x020001AB RID: 427
public static class IloMiloUtils
{
	// Token: 0x0200047C RID: 1148
	public class SGGameObject
	{
		// Token: 0x06002036 RID: 8246 RVA: 0x000F834B File Offset: 0x000F654B
		public SGGameObject()
		{
			this.hTransitionData = new IloMiloUtils.SGTransitionData();
		}

		// Token: 0x06002037 RID: 8247 RVA: 0x000F838A File Offset: 0x000F658A
		public void Release()
		{
			if (this.hGameObject != null)
			{
				global::UnityEngine.Object.Destroy(this.hGameObject);
				this.hGameObject = null;
			}
		}

		// Token: 0x04002C65 RID: 11365
		public Vector3 vMinBounds = Vector3.zero;

		// Token: 0x04002C66 RID: 11366
		public Vector3 vMaxBounds = Vector3.zero;

		// Token: 0x04002C67 RID: 11367
		public Color[] hInitialColorData;

		// Token: 0x04002C68 RID: 11368
		public Color[] hCurrentColorData;

		// Token: 0x04002C69 RID: 11369
		public Vector3 vTransitionInitialPos = Vector3.zero;

		// Token: 0x04002C6A RID: 11370
		public Vector3 vTransitionInitialScale = Vector3.one;

		// Token: 0x04002C6B RID: 11371
		public Mesh hMesh;

		// Token: 0x04002C6C RID: 11372
		public Renderer hRenderer;

		// Token: 0x04002C6D RID: 11373
		public Transform hTransform;

		// Token: 0x04002C6E RID: 11374
		public GameObject hGameObject;

		// Token: 0x04002C6F RID: 11375
		public IloMiloUtils.SGTransitionData hTransitionData;
	}

	// Token: 0x0200047D RID: 1149
	public class SGTransitionData
	{
		// Token: 0x06002038 RID: 8248 RVA: 0x000F83AC File Offset: 0x000F65AC
		public SGTransitionData()
		{
			this.Reset();
		}

		// Token: 0x06002039 RID: 8249 RVA: 0x000F83BA File Offset: 0x000F65BA
		public void Reset()
		{
			this.vScale = Vector3.one;
			this.vPosition = Vector3.zero;
			this.qRotation = Quaternion.identity;
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x000F83DD File Offset: 0x000F65DD
		public void CopyToTransform(Transform hTransform)
		{
			hTransform.localScale = this.vScale;
			hTransform.localPosition = this.vPosition;
			hTransform.localRotation = this.qRotation;
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x000F8404 File Offset: 0x000F6604
		public void Interpolate(IloMiloUtils.SGTransitionData tdA, IloMiloUtils.SGTransitionData tdB, float fInterpolator)
		{
			this.vScale = Vector3.Lerp(tdA.vScale, tdB.vScale, fInterpolator);
			this.vPosition = Vector3.Lerp(tdA.vPosition, tdB.vPosition, fInterpolator);
			this.qRotation = Quaternion.Lerp(tdA.qRotation, tdB.qRotation, fInterpolator);
		}

		// Token: 0x04002C70 RID: 11376
		public Vector3 vScale;

		// Token: 0x04002C71 RID: 11377
		public Vector3 vPosition;

		// Token: 0x04002C72 RID: 11378
		public Quaternion qRotation;
	}

	// Token: 0x0200047E RID: 1150
	public static class GameObjectHandler
	{
		// Token: 0x0600203C RID: 8252 RVA: 0x000F845C File Offset: 0x000F665C
		public static GameObject FindChildInGameObject(GameObject hInst, string sChildName)
		{
			foreach (Transform transform in hInst.GetComponentsInChildren<Transform>())
			{
				if (transform.name == sChildName)
				{
					return transform.gameObject;
				}
			}
			return null;
		}

		// Token: 0x0600203D RID: 8253 RVA: 0x000F8498 File Offset: 0x000F6698
		public static IloMiloUtils.SGGameObject CreateSGGameObjectViaFindChildInGameObject(GameObject hInst, string sChildName)
		{
			return IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaInstance(IloMiloUtils.GameObjectHandler.FindChildInGameObject(hInst, sChildName));
		}

		// Token: 0x0600203E RID: 8254 RVA: 0x000F84A8 File Offset: 0x000F66A8
		public static IloMiloUtils.SGGameObject CreateSGGameObjectViaInstance(GameObject hInst)
		{
			if (hInst == null)
			{
				Debug.LogError("CreateSGGameObjectViaInstance with null instance");
				return null;
			}
			IloMiloUtils.SGGameObject sggameObject = new IloMiloUtils.SGGameObject();
			sggameObject.hGameObject = hInst;
			sggameObject.hRenderer = sggameObject.hGameObject.GetComponent<Renderer>();
			sggameObject.hTransform = sggameObject.hGameObject.transform;
			sggameObject.hMesh = IloMiloUtils.GameObjectHandler.GetMeshHandle(sggameObject.hGameObject);
			if (sggameObject.hMesh != null)
			{
				sggameObject.vMinBounds = sggameObject.hMesh.bounds.min;
				sggameObject.vMaxBounds = sggameObject.hMesh.bounds.max;
				sggameObject.hInitialColorData = new Color[sggameObject.hMesh.vertexCount];
				sggameObject.hCurrentColorData = new Color[sggameObject.hMesh.vertexCount];
				for (int i = 0; i < sggameObject.hMesh.vertexCount; i++)
				{
					sggameObject.hInitialColorData[i] = (sggameObject.hCurrentColorData[i] = ((sggameObject.hMesh.colors.Length != 0) ? sggameObject.hMesh.colors[i] : Color.white));
				}
			}
			sggameObject.vTransitionInitialScale = sggameObject.hTransform.localScale;
			sggameObject.vTransitionInitialPos = sggameObject.hTransform.localPosition;
			sggameObject.hTransitionData.vScale = sggameObject.hTransform.localScale;
			sggameObject.hTransitionData.vPosition = sggameObject.hTransform.localPosition;
			sggameObject.hTransitionData.qRotation = sggameObject.hTransform.localRotation;
			return sggameObject;
		}

		// Token: 0x0600203F RID: 8255 RVA: 0x000F8635 File Offset: 0x000F6835
		public static IloMiloUtils.SGGameObject CreateSGGameObjectViaTemplate(GameObject hTemplate)
		{
			if (hTemplate == null)
			{
				Debug.LogError("CreateSGGameObjectViaTemplate with null instance");
				return null;
			}
			return IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(hTemplate, hTemplate.name, Vector3.zero, Vector3.one, Vector3.zero, null);
		}

		// Token: 0x06002040 RID: 8256 RVA: 0x000F8668 File Offset: 0x000F6868
		public static IloMiloUtils.SGGameObject CreateSGGameObjectViaTemplate(GameObject hTemplate, Vector3 vPos, Vector3 vScale, Vector3 vRotation)
		{
			if (hTemplate == null)
			{
				Debug.LogError("CreateSGGameObjectViaTemplate with null instance");
				return null;
			}
			return IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(hTemplate, hTemplate.name, vPos, vScale, vRotation, null);
		}

		// Token: 0x06002041 RID: 8257 RVA: 0x000F868F File Offset: 0x000F688F
		public static IloMiloUtils.SGGameObject CreateSGGameObjectViaTemplate(GameObject hTemplate, string sName, Vector3 vPos, Vector3 vScale, Vector3 vRotation)
		{
			return IloMiloUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(hTemplate, sName, vPos, vScale, vRotation, null);
		}

		// Token: 0x06002042 RID: 8258 RVA: 0x000F86A0 File Offset: 0x000F68A0
		public static IloMiloUtils.SGGameObject CreateSGGameObjectViaTemplate(GameObject hTemplate, string sName, Vector3 vPos, Vector3 vScale, Vector3 vRotation, GameObject hParent)
		{
			if (hTemplate == null)
			{
				Debug.LogError("CreateSGGameObjectViaTemplate with null instance");
				return null;
			}
			IloMiloUtils.SGGameObject sggameObject = new IloMiloUtils.SGGameObject();
			sggameObject.hGameObject = global::UnityEngine.Object.Instantiate<GameObject>(hTemplate, Vector3.zero, Quaternion.identity);
			sggameObject.hGameObject.name = sName;
			sggameObject.hRenderer = sggameObject.hGameObject.GetComponent<Renderer>();
			sggameObject.hTransform = sggameObject.hGameObject.transform;
			if (hParent != null)
			{
				sggameObject.hTransform.parent = hParent.transform;
			}
			sggameObject.hMesh = IloMiloUtils.GameObjectHandler.GetMeshHandle(sggameObject.hGameObject);
			if (sggameObject.hMesh != null)
			{
				sggameObject.vMinBounds = sggameObject.hMesh.bounds.min;
				sggameObject.vMaxBounds = sggameObject.hMesh.bounds.max;
				sggameObject.hInitialColorData = new Color[sggameObject.hMesh.vertexCount];
				sggameObject.hCurrentColorData = new Color[sggameObject.hMesh.vertexCount];
				for (int i = 0; i < sggameObject.hMesh.vertexCount; i++)
				{
					sggameObject.hInitialColorData[i] = (sggameObject.hCurrentColorData[i] = ((sggameObject.hMesh.colors.Length != 0) ? sggameObject.hMesh.colors[i] : Color.white));
				}
			}
			sggameObject.hTransitionData.vScale = vScale;
			sggameObject.hTransitionData.vPosition = vPos;
			sggameObject.hTransitionData.qRotation = Quaternion.Euler(vRotation);
			sggameObject.vTransitionInitialScale = sggameObject.hTransitionData.vScale;
			sggameObject.vTransitionInitialPos = sggameObject.hTransitionData.vPosition;
			sggameObject.hTransitionData.CopyToTransform(sggameObject.hTransform);
			return sggameObject;
		}

		// Token: 0x06002043 RID: 8259 RVA: 0x000F8860 File Offset: 0x000F6A60
		public static Mesh GetMeshHandle(GameObject hInstance)
		{
			if (hInstance != null)
			{
				MeshFilter component = hInstance.GetComponent<MeshFilter>();
				if (component != null)
				{
					return component.sharedMesh;
				}
			}
			return null;
		}

		// Token: 0x06002044 RID: 8260 RVA: 0x000F8890 File Offset: 0x000F6A90
		public static void ReplaceMesh(GameObject hInstance, Mesh hMesh)
		{
			if (hInstance != null)
			{
				MeshFilter component = hInstance.GetComponent<MeshFilter>();
				if (component != null)
				{
					global::UnityEngine.Object.DestroyImmediate(component.sharedMesh);
					component.sharedMesh = hMesh;
				}
			}
		}

		// Token: 0x06002045 RID: 8261 RVA: 0x000F88C8 File Offset: 0x000F6AC8
		public static void CloneMesh(IloMiloUtils.SGGameObject hInstance)
		{
			hInstance.hMesh = IloMiloUtils.GameObjectHandler.CloneMesh(hInstance.hGameObject, hInstance.hGameObject);
		}

		// Token: 0x06002046 RID: 8262 RVA: 0x000F88E1 File Offset: 0x000F6AE1
		public static Mesh CloneMesh(GameObject hInstance, GameObject hTemplate)
		{
			return IloMiloUtils.GameObjectHandler.CloneMesh(hInstance, hTemplate, false);
		}

		// Token: 0x06002047 RID: 8263 RVA: 0x000F88EC File Offset: 0x000F6AEC
		public static Mesh CloneMesh(GameObject hInstance, GameObject hTemplate, bool bFlipAxisX)
		{
			if (hInstance != null)
			{
				MeshFilter component = hInstance.GetComponent<MeshFilter>();
				if (component != null)
				{
					Mesh meshHandle = IloMiloUtils.GameObjectHandler.GetMeshHandle(hTemplate);
					component.mesh = (component.sharedMesh = null);
					component.sharedMesh = global::UnityEngine.Object.Instantiate<Mesh>(meshHandle);
					component.sharedMesh.name = "clonedmesh";
					if (bFlipAxisX)
					{
						int vertexCount = component.sharedMesh.vertexCount;
						Vector3[] array = new Vector3[vertexCount];
						for (int i = 0; i < vertexCount; i++)
						{
							array[i].x = -component.sharedMesh.vertices[i].x;
							array[i].y = component.sharedMesh.vertices[i].y;
							array[i].z = component.sharedMesh.vertices[i].z;
						}
						component.sharedMesh.vertices = array;
						component.sharedMesh.RecalculateBounds();
					}
					return component.sharedMesh;
				}
			}
			return null;
		}

		// Token: 0x06002048 RID: 8264 RVA: 0x000F8A05 File Offset: 0x000F6C05
		public static bool MoveMeshPivotX(Mesh hMesh, float fOffset)
		{
			return IloMiloUtils.GameObjectHandler.MoveMeshPivot(hMesh, new Vector3(fOffset, 0f, 0f));
		}

		// Token: 0x06002049 RID: 8265 RVA: 0x000F8A1D File Offset: 0x000F6C1D
		public static bool MoveMeshPivotY(Mesh hMesh, float fOffset)
		{
			return IloMiloUtils.GameObjectHandler.MoveMeshPivot(hMesh, new Vector3(0f, fOffset, 0f));
		}

		// Token: 0x0600204A RID: 8266 RVA: 0x000F8A35 File Offset: 0x000F6C35
		public static bool MoveMeshPivotZ(Mesh hMesh, float fOffset)
		{
			return IloMiloUtils.GameObjectHandler.MoveMeshPivot(hMesh, new Vector3(0f, 0f, fOffset));
		}

		// Token: 0x0600204B RID: 8267 RVA: 0x000F8A50 File Offset: 0x000F6C50
		public static bool MoveMeshPivot(Mesh hMesh, Vector3 vPivotOffset)
		{
			if (hMesh == null)
			{
				return false;
			}
			Vector3[] array = new Vector3[hMesh.vertexCount];
			for (int i = 0; i < hMesh.vertexCount; i++)
			{
				array[i] = hMesh.vertices[i];
				array[i] += vPivotOffset;
			}
			hMesh.vertices = array;
			hMesh.RecalculateBounds();
			return true;
		}

		// Token: 0x0600204C RID: 8268 RVA: 0x000F8AC0 File Offset: 0x000F6CC0
		public static bool ConvertPBXtoSGMiniGameUVCoordinates(Material mat, float pbxWidth, float pbxHeight, float pbxAtlasStartX, float pbxAtlasStartY, ref float tx, ref float ty, ref float offsetx, ref float offsety)
		{
			if (mat && mat.mainTexture)
			{
				float num = (float)mat.mainTexture.width;
				float num2 = (float)mat.mainTexture.height;
				tx = pbxWidth / num;
				ty = pbxHeight / num2;
				offsetx = pbxAtlasStartX / num;
				offsety = (num2 - (pbxAtlasStartY + pbxHeight)) / num2;
				return true;
			}
			return false;
		}

		// Token: 0x0600204D RID: 8269 RVA: 0x000F8B1C File Offset: 0x000F6D1C
		public static bool SetPolygonUV(Mesh hMesh, Vector4 vUV)
		{
			return IloMiloUtils.GameObjectHandler.SetPolygonUV(hMesh, vUV.x, vUV.y, vUV.z, vUV.w, false);
		}

		// Token: 0x0600204E RID: 8270 RVA: 0x000F8B3D File Offset: 0x000F6D3D
		public static bool SetPolygonUV(Mesh hMesh, float tx, float ty, float offsetx, float offsety)
		{
			return IloMiloUtils.GameObjectHandler.SetPolygonUV(hMesh, tx, ty, offsetx, offsety, false);
		}

		// Token: 0x0600204F RID: 8271 RVA: 0x000F8B4C File Offset: 0x000F6D4C
		public static bool SetPolygonUV(Mesh hMesh, float tx, float ty, float offsetx, float offsety, bool bFlip)
		{
			if (hMesh == null)
			{
				return false;
			}
			if (hMesh.vertexCount != 4)
			{
				return false;
			}
			Vector2[] array = IloMiloUtils.GameObjectHandler.l_hUVCache;
			if (bFlip)
			{
				offsetx += tx;
				tx = -tx;
			}
			array[0].x = offsetx;
			array[0].y = offsety;
			array[1].x = offsetx + tx;
			array[1].y = offsety;
			array[2].x = offsetx;
			array[2].y = offsety + ty;
			array[3].x = offsetx + tx;
			array[3].y = offsety + ty;
			hMesh.uv = array;
			return true;
		}

		// Token: 0x06002050 RID: 8272 RVA: 0x000F8BFE File Offset: 0x000F6DFE
		public static bool OptimizeMeshForFrequentUpdate(Mesh hMesh)
		{
			if (hMesh == null)
			{
				return false;
			}
			hMesh.MarkDynamic();
			return true;
		}

		// Token: 0x06002051 RID: 8273 RVA: 0x000F8C14 File Offset: 0x000F6E14
		public static bool PrepareMeshToUsePolygonUV(Mesh hMesh)
		{
			if (hMesh == null)
			{
				return false;
			}
			if (hMesh.vertexCount != 4)
			{
				return false;
			}
			int[] array = new int[] { 0, 1, 2, 3 };
			for (int i = 0; i < hMesh.vertexCount - 1; i++)
			{
				for (int j = i + 1; j < hMesh.vertexCount; j++)
				{
					if (hMesh.vertices[array[i]].y > hMesh.vertices[array[j]].y)
					{
						int num = array[i];
						array[i] = array[j];
						array[j] = num;
					}
				}
			}
			if (hMesh.vertices[array[0]].x > hMesh.vertices[array[1]].x)
			{
				int num2 = array[0];
				array[0] = array[1];
				array[1] = num2;
			}
			if (hMesh.vertices[array[2]].x > hMesh.vertices[array[3]].x)
			{
				int num3 = array[2];
				array[2] = array[3];
				array[3] = num3;
			}
			Vector2[] array2 = new Vector2[4];
			Vector3[] array3 = new Vector3[4];
			for (int k = 0; k < 4; k++)
			{
				array2[k] = hMesh.uv[array[k]];
				array3[k] = hMesh.vertices[array[k]];
			}
			hMesh.uv = array2;
			hMesh.vertices = array3;
			hMesh.triangles = new int[] { 1, 0, 3, 3, 0, 2 };
			return true;
		}

		// Token: 0x06002052 RID: 8274 RVA: 0x000F8D90 File Offset: 0x000F6F90
		public static bool SetMeshVertexColor(IloMiloUtils.SGGameObject hInst, Color clr)
		{
			if (hInst.hCurrentColorData == null)
			{
				return false;
			}
			for (int i = 0; i < hInst.hCurrentColorData.Length; i++)
			{
				hInst.hCurrentColorData[i] = clr;
			}
			if (hInst.hMesh != null)
			{
				hInst.hMesh.colors = hInst.hCurrentColorData;
			}
			return true;
		}

		// Token: 0x06002053 RID: 8275 RVA: 0x000F8DE7 File Offset: 0x000F6FE7
		public static bool SetMeshVertexColor(IloMiloUtils.SGGameObject hInst, int r, int g, int b)
		{
			return IloMiloUtils.GameObjectHandler.SetMeshVertexColor(hInst, (float)r / 255f, (float)g / 255f, (float)b / 255f, 1f);
		}

		// Token: 0x06002054 RID: 8276 RVA: 0x000F8E0C File Offset: 0x000F700C
		public static bool SetMeshVertexColor(IloMiloUtils.SGGameObject hInst, float r, float g, float b, float a)
		{
			if (hInst.hCurrentColorData == null)
			{
				return false;
			}
			for (int i = 0; i < hInst.hCurrentColorData.Length; i++)
			{
				hInst.hCurrentColorData[i].r = r;
				hInst.hCurrentColorData[i].g = g;
				hInst.hCurrentColorData[i].b = b;
				hInst.hCurrentColorData[i].a = a;
			}
			if (hInst.hMesh != null)
			{
				hInst.hMesh.colors = hInst.hCurrentColorData;
			}
			return true;
		}

		// Token: 0x06002055 RID: 8277 RVA: 0x000F8EA0 File Offset: 0x000F70A0
		public static bool SetMeshVertexColorSingleValue(IloMiloUtils.SGGameObject hInst, float fValue)
		{
			if (hInst.hCurrentColorData == null)
			{
				return false;
			}
			for (int i = 0; i < hInst.hCurrentColorData.Length; i++)
			{
				Color[] hCurrentColorData = hInst.hCurrentColorData;
				int num = i;
				Color[] hCurrentColorData2 = hInst.hCurrentColorData;
				int num2 = i;
				hInst.hCurrentColorData[i].b = fValue;
				hCurrentColorData[num].r = (hCurrentColorData2[num2].g = fValue);
			}
			if (hInst.hMesh != null)
			{
				hInst.hMesh.colors = hInst.hCurrentColorData;
			}
			return true;
		}

		// Token: 0x06002056 RID: 8278 RVA: 0x000F8F24 File Offset: 0x000F7124
		public static bool SetMeshVertexAlphaColor(IloMiloUtils.SGGameObject hInst, float fValue)
		{
			return IloMiloUtils.GameObjectHandler.SetMeshVertexAlphaColor(hInst, fValue, true);
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x000F8F30 File Offset: 0x000F7130
		public static bool SetMeshVertexAlphaColor(IloMiloUtils.SGGameObject hInst, float fValue, bool bIgnoreInitial)
		{
			if (hInst.hCurrentColorData == null)
			{
				return false;
			}
			if (bIgnoreInitial)
			{
				for (int i = 0; i < hInst.hCurrentColorData.Length; i++)
				{
					hInst.hCurrentColorData[i].a = fValue;
				}
			}
			else
			{
				for (int j = 0; j < hInst.hCurrentColorData.Length; j++)
				{
					hInst.hCurrentColorData[j].a = hInst.hInitialColorData[j].a * fValue;
				}
			}
			if (hInst.hMesh != null)
			{
				hInst.hMesh.colors = hInst.hCurrentColorData;
			}
			return true;
		}

		// Token: 0x04002C73 RID: 11379
		private static Vector2[] l_hUVCache = new Vector2[4];
	}
}
