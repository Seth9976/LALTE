using System;
using UnityEngine;

// Token: 0x020001B3 RID: 435
public static class SplitUtils
{
	// Token: 0x020004BF RID: 1215
	public class SGGameObject
	{
		// Token: 0x060020BD RID: 8381 RVA: 0x000FA3B8 File Offset: 0x000F85B8
		public SGGameObject()
		{
			this.hTransitionData = new SplitUtils.SGTransitionData();
		}

		// Token: 0x060020BE RID: 8382 RVA: 0x000FA3F7 File Offset: 0x000F85F7
		public void Release()
		{
			if (this.hGameObject != null)
			{
				global::UnityEngine.Object.Destroy(this.hGameObject);
				this.hGameObject = null;
			}
		}

		// Token: 0x04002E1E RID: 11806
		public Vector3 vMinBounds = Vector3.zero;

		// Token: 0x04002E1F RID: 11807
		public Vector3 vMaxBounds = Vector3.zero;

		// Token: 0x04002E20 RID: 11808
		public Color[] hInitialColorData;

		// Token: 0x04002E21 RID: 11809
		public Color[] hCurrentColorData;

		// Token: 0x04002E22 RID: 11810
		public Vector3 vTransitionInitialPos = Vector3.zero;

		// Token: 0x04002E23 RID: 11811
		public Vector3 vTransitionInitialScale = Vector3.one;

		// Token: 0x04002E24 RID: 11812
		public Mesh hMesh;

		// Token: 0x04002E25 RID: 11813
		public Renderer hRenderer;

		// Token: 0x04002E26 RID: 11814
		public Transform hTransform;

		// Token: 0x04002E27 RID: 11815
		public GameObject hGameObject;

		// Token: 0x04002E28 RID: 11816
		public SplitUtils.SGTransitionData hTransitionData;
	}

	// Token: 0x020004C0 RID: 1216
	public class SGTransitionData
	{
		// Token: 0x060020BF RID: 8383 RVA: 0x000FA419 File Offset: 0x000F8619
		public SGTransitionData()
		{
			this.Reset();
		}

		// Token: 0x060020C0 RID: 8384 RVA: 0x000FA427 File Offset: 0x000F8627
		public void Reset()
		{
			this.vScale = Vector3.one;
			this.vPosition = Vector3.zero;
			this.qRotation = Quaternion.identity;
		}

		// Token: 0x060020C1 RID: 8385 RVA: 0x000FA44A File Offset: 0x000F864A
		public void CopyToTransform(Transform hTransform)
		{
			hTransform.localScale = this.vScale;
			hTransform.localPosition = this.vPosition;
			hTransform.localRotation = this.qRotation;
		}

		// Token: 0x060020C2 RID: 8386 RVA: 0x000FA470 File Offset: 0x000F8670
		public void Interpolate(SplitUtils.SGTransitionData tdA, SplitUtils.SGTransitionData tdB, float fInterpolator)
		{
			this.vScale = Vector3.Lerp(tdA.vScale, tdB.vScale, fInterpolator);
			this.vPosition = Vector3.Lerp(tdA.vPosition, tdB.vPosition, fInterpolator);
			this.qRotation = Quaternion.Lerp(tdA.qRotation, tdB.qRotation, fInterpolator);
		}

		// Token: 0x04002E29 RID: 11817
		public Vector3 vScale;

		// Token: 0x04002E2A RID: 11818
		public Vector3 vPosition;

		// Token: 0x04002E2B RID: 11819
		public Quaternion qRotation;
	}

	// Token: 0x020004C1 RID: 1217
	public static class GameObjectHandler
	{
		// Token: 0x060020C3 RID: 8387 RVA: 0x000FA4C8 File Offset: 0x000F86C8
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

		// Token: 0x060020C4 RID: 8388 RVA: 0x000FA504 File Offset: 0x000F8704
		public static SplitUtils.SGGameObject CreateSGGameObjectViaFindChildInGameObject(GameObject hInst, string sChildName)
		{
			return SplitUtils.GameObjectHandler.CreateSGGameObjectViaInstance(SplitUtils.GameObjectHandler.FindChildInGameObject(hInst, sChildName));
		}

		// Token: 0x060020C5 RID: 8389 RVA: 0x000FA514 File Offset: 0x000F8714
		public static SplitUtils.SGGameObject CreateSGGameObjectViaInstance(GameObject hInst)
		{
			if (hInst == null)
			{
				Debug.LogError("CreateSGGameObjectViaInstance with null instance");
				return null;
			}
			SplitUtils.SGGameObject sggameObject = new SplitUtils.SGGameObject();
			sggameObject.hGameObject = hInst;
			sggameObject.hRenderer = sggameObject.hGameObject.GetComponent<Renderer>();
			sggameObject.hTransform = sggameObject.hGameObject.transform;
			sggameObject.hMesh = SplitUtils.GameObjectHandler.GetMeshHandle(sggameObject.hGameObject);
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

		// Token: 0x060020C6 RID: 8390 RVA: 0x000FA6A1 File Offset: 0x000F88A1
		public static SplitUtils.SGGameObject CreateSGGameObjectViaTemplate(GameObject hTemplate)
		{
			if (hTemplate == null)
			{
				Debug.LogError("CreateSGGameObjectViaTemplate with null instance");
				return null;
			}
			return SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(hTemplate, hTemplate.name, Vector3.zero, Vector3.one, Vector3.zero, null);
		}

		// Token: 0x060020C7 RID: 8391 RVA: 0x000FA6D4 File Offset: 0x000F88D4
		public static SplitUtils.SGGameObject CreateSGGameObjectViaTemplate(GameObject hTemplate, Vector3 vPos, Vector3 vScale, Vector3 vRotation)
		{
			if (hTemplate == null)
			{
				Debug.LogError("CreateSGGameObjectViaTemplate with null instance");
				return null;
			}
			return SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(hTemplate, hTemplate.name, vPos, vScale, vRotation, null);
		}

		// Token: 0x060020C8 RID: 8392 RVA: 0x000FA6FB File Offset: 0x000F88FB
		public static SplitUtils.SGGameObject CreateSGGameObjectViaTemplate(GameObject hTemplate, string sName, Vector3 vPos, Vector3 vScale, Vector3 vRotation)
		{
			return SplitUtils.GameObjectHandler.CreateSGGameObjectViaTemplate(hTemplate, sName, vPos, vScale, vRotation, null);
		}

		// Token: 0x060020C9 RID: 8393 RVA: 0x000FA70C File Offset: 0x000F890C
		public static SplitUtils.SGGameObject CreateSGGameObjectViaTemplate(GameObject hTemplate, string sName, Vector3 vPos, Vector3 vScale, Vector3 vRotation, GameObject hParent)
		{
			if (hTemplate == null)
			{
				Debug.LogError("CreateSGGameObjectViaTemplate with null instance");
				return null;
			}
			SplitUtils.SGGameObject sggameObject = new SplitUtils.SGGameObject();
			sggameObject.hGameObject = global::UnityEngine.Object.Instantiate<GameObject>(hTemplate, Vector3.zero, Quaternion.identity);
			sggameObject.hGameObject.name = sName;
			sggameObject.hRenderer = sggameObject.hGameObject.GetComponent<Renderer>();
			sggameObject.hTransform = sggameObject.hGameObject.transform;
			if (hParent != null)
			{
				sggameObject.hTransform.parent = hParent.transform;
			}
			sggameObject.hMesh = SplitUtils.GameObjectHandler.GetMeshHandle(sggameObject.hGameObject);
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

		// Token: 0x060020CA RID: 8394 RVA: 0x000FA8CC File Offset: 0x000F8ACC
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

		// Token: 0x060020CB RID: 8395 RVA: 0x000FA8FC File Offset: 0x000F8AFC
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

		// Token: 0x060020CC RID: 8396 RVA: 0x000FA934 File Offset: 0x000F8B34
		public static void CloneMesh(SplitUtils.SGGameObject hInstance)
		{
			hInstance.hMesh = SplitUtils.GameObjectHandler.CloneMesh(hInstance.hGameObject, hInstance.hGameObject);
		}

		// Token: 0x060020CD RID: 8397 RVA: 0x000FA94D File Offset: 0x000F8B4D
		public static Mesh CloneMesh(GameObject hInstance, GameObject hTemplate)
		{
			return SplitUtils.GameObjectHandler.CloneMesh(hInstance, hTemplate, false);
		}

		// Token: 0x060020CE RID: 8398 RVA: 0x000FA958 File Offset: 0x000F8B58
		public static Mesh CloneMesh(GameObject hInstance, GameObject hTemplate, bool bFlipAxisX)
		{
			if (hInstance != null)
			{
				MeshFilter component = hInstance.GetComponent<MeshFilter>();
				if (component != null)
				{
					Mesh meshHandle = SplitUtils.GameObjectHandler.GetMeshHandle(hTemplate);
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

		// Token: 0x060020CF RID: 8399 RVA: 0x000FAA71 File Offset: 0x000F8C71
		public static bool MoveMeshPivotX(Mesh hMesh, float fOffset)
		{
			return SplitUtils.GameObjectHandler.MoveMeshPivot(hMesh, new Vector3(fOffset, 0f, 0f));
		}

		// Token: 0x060020D0 RID: 8400 RVA: 0x000FAA89 File Offset: 0x000F8C89
		public static bool MoveMeshPivotY(Mesh hMesh, float fOffset)
		{
			return SplitUtils.GameObjectHandler.MoveMeshPivot(hMesh, new Vector3(0f, fOffset, 0f));
		}

		// Token: 0x060020D1 RID: 8401 RVA: 0x000FAAA1 File Offset: 0x000F8CA1
		public static bool MoveMeshPivotZ(Mesh hMesh, float fOffset)
		{
			return SplitUtils.GameObjectHandler.MoveMeshPivot(hMesh, new Vector3(0f, 0f, fOffset));
		}

		// Token: 0x060020D2 RID: 8402 RVA: 0x000FAABC File Offset: 0x000F8CBC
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

		// Token: 0x060020D3 RID: 8403 RVA: 0x000FAB2A File Offset: 0x000F8D2A
		public static bool SetPolygonUV(Mesh hMesh, Vector4 vUV)
		{
			return SplitUtils.GameObjectHandler.SetPolygonUV(hMesh, vUV.x, vUV.y, vUV.z, vUV.w, false);
		}

		// Token: 0x060020D4 RID: 8404 RVA: 0x000FAB4B File Offset: 0x000F8D4B
		public static bool SetPolygonUV(Mesh hMesh, float tx, float ty, float offsetx, float offsety)
		{
			return SplitUtils.GameObjectHandler.SetPolygonUV(hMesh, tx, ty, offsetx, offsety, false);
		}

		// Token: 0x060020D5 RID: 8405 RVA: 0x000FAB5C File Offset: 0x000F8D5C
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
			Vector2[] array = SplitUtils.GameObjectHandler.l_vUVCache;
			if (bFlip)
			{
				offsetx += tx;
				offsety += ty;
				tx = -tx;
				ty = -ty;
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

		// Token: 0x060020D6 RID: 8406 RVA: 0x000FAC18 File Offset: 0x000F8E18
		public static bool OptimizeMeshForFrequentUpdate(Mesh hMesh)
		{
			if (hMesh == null)
			{
				return false;
			}
			hMesh.MarkDynamic();
			return true;
		}

		// Token: 0x060020D7 RID: 8407 RVA: 0x000FAC2C File Offset: 0x000F8E2C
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

		// Token: 0x060020D8 RID: 8408 RVA: 0x000FADA8 File Offset: 0x000F8FA8
		public static bool SetMeshVertexColor(SplitUtils.SGGameObject hInst, Color clr)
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

		// Token: 0x060020D9 RID: 8409 RVA: 0x000FADFF File Offset: 0x000F8FFF
		public static bool SetMeshVertexColor(SplitUtils.SGGameObject hInst, int r, int g, int b)
		{
			return SplitUtils.GameObjectHandler.SetMeshVertexColor(hInst, (float)r / 255f, (float)g / 255f, (float)b / 255f, 1f);
		}

		// Token: 0x060020DA RID: 8410 RVA: 0x000FAE24 File Offset: 0x000F9024
		public static bool SetMeshVertexColor(SplitUtils.SGGameObject hInst, float r, float g, float b, float a)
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

		// Token: 0x060020DB RID: 8411 RVA: 0x000FAEB8 File Offset: 0x000F90B8
		public static bool SetMeshVertexColorSingleValue(SplitUtils.SGGameObject hInst, float fValue)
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

		// Token: 0x060020DC RID: 8412 RVA: 0x000FAF3C File Offset: 0x000F913C
		public static bool SetMeshVertexAlphaColor(SplitUtils.SGGameObject hInst, float fValue)
		{
			return SplitUtils.GameObjectHandler.SetMeshVertexAlphaColor(hInst, fValue, true);
		}

		// Token: 0x060020DD RID: 8413 RVA: 0x000FAF48 File Offset: 0x000F9148
		public static bool SetMeshVertexAlphaColor(SplitUtils.SGGameObject hInst, float fValue, bool bIgnoreInitial)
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

		// Token: 0x04002E2C RID: 11820
		private static Vector2[] l_vUVCache = new Vector2[4];
	}
}
