using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020000AC RID: 172
public static class SGHelpers
{
	// Token: 0x0600079C RID: 1948 RVA: 0x0002F269 File Offset: 0x0002D469
	public static bool TryCastObject<CastType>(global::UnityEngine.Object hObject, out CastType hCastedType) where CastType : global::UnityEngine.Object
	{
		hCastedType = hObject as CastType;
		return hCastedType != null;
	}

	// Token: 0x0600079D RID: 1949 RVA: 0x0002F28D File Offset: 0x0002D48D
	public static void SmartDestroy<ObjectType>(ref ObjectType hObject) where ObjectType : global::UnityEngine.Object
	{
		if (hObject != null)
		{
			global::UnityEngine.Object.Destroy(hObject);
			hObject = default(ObjectType);
		}
	}

	// Token: 0x0600079E RID: 1950 RVA: 0x0002F2BC File Offset: 0x0002D4BC
	public static float GetFramerateIndependentLerp(float fDeltaTime, float fSmoothing)
	{
		if (fSmoothing <= 0f)
		{
			return 0f;
		}
		if (fSmoothing >= 60f)
		{
			return 1f;
		}
		return Mathf.Pow(-(-60f * Mathf.Log(1f - fSmoothing * 0.016666668f, 2f)) * fDeltaTime, 2f);
	}

	// Token: 0x0600079F RID: 1951 RVA: 0x0002F310 File Offset: 0x0002D510
	public static string GenerateShortGUIDString()
	{
		string text = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
		return text.Substring(0, text.Length - 2);
	}

	// Token: 0x060007A0 RID: 1952 RVA: 0x0002F33F File Offset: 0x0002D53F
	public static Guid DecodeShortGUIDString(string sGUID)
	{
		return new Guid(Convert.FromBase64String(sGUID + "=="));
	}

	// Token: 0x060007A1 RID: 1953 RVA: 0x0002F356 File Offset: 0x0002D556
	public static int GetNextRandomIndexNoRepeat(int nCurrentIndex, int nCount)
	{
		return (nCurrentIndex + global::UnityEngine.Random.Range(1, nCount)) % nCount;
	}

	// Token: 0x060007A2 RID: 1954 RVA: 0x0002F364 File Offset: 0x0002D564
	public static void ClearChildrenFromGameObjectList(GameObject[] hGameObjectsList, Transform hParent)
	{
		int i = 0;
		int childCount = hParent.childCount;
		while (i < childCount)
		{
			Transform child = hParent.GetChild(i);
			int num = Array.IndexOf<GameObject>(hGameObjectsList, child.gameObject);
			if (num != -1)
			{
				hGameObjectsList[num] = null;
			}
			SGHelpers.ClearChildrenFromGameObjectList(hGameObjectsList, child);
			i++;
		}
	}

	// Token: 0x060007A3 RID: 1955 RVA: 0x0002F3A8 File Offset: 0x0002D5A8
	public static ArrayDataType[] AllocateArrayWithInstances<ArrayDataType>(int nNumInstances) where ArrayDataType : class, new()
	{
		ArrayDataType[] array = new ArrayDataType[nNumInstances];
		for (int i = 0; i < nNumInstances; i++)
		{
			array[i] = new ArrayDataType();
		}
		return array;
	}

	// Token: 0x060007A4 RID: 1956 RVA: 0x0002F3D8 File Offset: 0x0002D5D8
	public static Bounds GetBounds(GameObject[] hGameObjects)
	{
		Bounds bounds = default(Bounds);
		bool flag = true;
		foreach (GameObject gameObject in hGameObjects)
		{
			if (!(gameObject == null))
			{
				Transform transform = gameObject.transform;
				foreach (Renderer renderer in gameObject.GetComponentsInChildren<Renderer>())
				{
					if (flag)
					{
						bounds = renderer.bounds;
					}
					else
					{
						bounds.Encapsulate(renderer.bounds);
					}
					flag = false;
				}
			}
		}
		return bounds;
	}

	// Token: 0x060007A5 RID: 1957 RVA: 0x0002F458 File Offset: 0x0002D658
	public static Rect GetRectWithAspect(Rect areaRect, float fAspect)
	{
		if (fAspect < 0f)
		{
			return areaRect;
		}
		Rect rect = areaRect;
		Vector2 size = areaRect.size;
		if (areaRect.width / areaRect.height > fAspect)
		{
			size.x = size.y * fAspect;
		}
		else
		{
			size.y = size.x / fAspect;
		}
		rect.center += (rect.size - size) * 0.5f;
		rect.size = size;
		return rect;
	}

	// Token: 0x060007A6 RID: 1958 RVA: 0x0002F4E0 File Offset: 0x0002D6E0
	public static T GetFirstSceneObjectOfType<T>(Scene scene, bool bIncludeInactive = false)
	{
		T t = default(T);
		scene.GetRootGameObjects(SGHelpers.l_hRootObjectsCache);
		int i = 0;
		int count = SGHelpers.l_hRootObjectsCache.Count;
		while (i < count)
		{
			t = SGHelpers.l_hRootObjectsCache[i].GetComponentInChildren<T>(bIncludeInactive);
			if (t != null)
			{
				break;
			}
			i++;
		}
		SGHelpers.l_hRootObjectsCache.Clear();
		return t;
	}

	// Token: 0x060007A7 RID: 1959 RVA: 0x0002F540 File Offset: 0x0002D740
	public static List<T> GetSceneObjectsOfType<T>(Scene scene, bool bIncludeInactive = false)
	{
		scene.GetRootGameObjects(SGHelpers.l_hRootObjectsCache);
		List<T> list = new List<T>();
		int i = 0;
		int count = SGHelpers.l_hRootObjectsCache.Count;
		while (i < count)
		{
			list.AddRange(SGHelpers.l_hRootObjectsCache[i].GetComponentsInChildren<T>(bIncludeInactive));
			i++;
		}
		SGHelpers.l_hRootObjectsCache.Clear();
		return list;
	}

	// Token: 0x060007A8 RID: 1960 RVA: 0x0002F598 File Offset: 0x0002D798
	public static void GetSceneObjectsOfType<T>(Scene scene, List<T> hObjectList, bool bIncludeInactive = false)
	{
		scene.GetRootGameObjects(SGHelpers.l_hRootObjectsCache);
		hObjectList.Clear();
		int i = 0;
		int count = SGHelpers.l_hRootObjectsCache.Count;
		while (i < count)
		{
			hObjectList.AddRange(SGHelpers.l_hRootObjectsCache[i].GetComponentsInChildren<T>(bIncludeInactive));
			i++;
		}
		SGHelpers.l_hRootObjectsCache.Clear();
	}

	// Token: 0x060007A9 RID: 1961 RVA: 0x0002F5F0 File Offset: 0x0002D7F0
	public static void StripComponentsAndChildren(GameObject hInst)
	{
		if (hInst == null)
		{
			return;
		}
		for (int i = hInst.transform.childCount - 1; i >= 0; i--)
		{
			global::UnityEngine.Object.Destroy(hInst.transform.GetChild(i).gameObject);
		}
		Component[] components = hInst.GetComponents<Component>();
		for (int j = components.Length - 1; j >= 0; j--)
		{
			if (components[j].GetType() != typeof(Transform))
			{
				global::UnityEngine.Object.Destroy(components[j]);
			}
		}
	}

	// Token: 0x060007AA RID: 1962 RVA: 0x0002F670 File Offset: 0x0002D870
	public static void Swap<T>(ref T a, ref T b)
	{
		T t = a;
		a = b;
		b = t;
	}

	// Token: 0x060007AB RID: 1963 RVA: 0x0002F698 File Offset: 0x0002D898
	public static void SwapByIndices<T>(List<T> hList, int nIndexA, int nIndexB) where T : class
	{
		T t = hList[nIndexA];
		hList[nIndexA] = hList[nIndexB];
		hList[nIndexB] = t;
	}

	// Token: 0x060007AC RID: 1964 RVA: 0x0002F6C4 File Offset: 0x0002D8C4
	public static void LinearAdjustOverTime(float fDeltaTime, float fAdjustSpeed, float fAdjustTimeDecrease, float fAdjustTimeIncrease, ref float fCurrent, float fTarget, float fAdjustThreshold = 0.001f)
	{
		if (Mathf.Abs(fTarget - fCurrent) <= fAdjustThreshold)
		{
			fCurrent = fTarget;
			return;
		}
		if (fCurrent > fTarget)
		{
			fCurrent -= fDeltaTime / Mathf.Max(Mathf.Epsilon, fAdjustTimeDecrease) * fAdjustSpeed;
			fCurrent = Mathf.Max(fCurrent, fTarget);
			return;
		}
		fCurrent += fDeltaTime / Mathf.Max(Mathf.Epsilon, fAdjustTimeIncrease) * fAdjustSpeed;
		fCurrent = Mathf.Min(fCurrent, fTarget);
	}

	// Token: 0x04000864 RID: 2148
	private const float LerpBaseFPS = 60f;

	// Token: 0x04000865 RID: 2149
	private const float InvLerpBaseFPS = 0.016666668f;

	// Token: 0x04000866 RID: 2150
	private static List<GameObject> l_hRootObjectsCache = new List<GameObject>(128);

	// Token: 0x0200029F RID: 671
	public static class Serialization
	{
		// Token: 0x06001C46 RID: 7238 RVA: 0x000E671F File Offset: 0x000E491F
		public static int GetSerializedStringByteSize(string sString)
		{
			if (sString == null)
			{
				sString = string.Empty;
			}
			SGHelpers.Serialization.l_hTempBinaryWriter.Seek(0, SeekOrigin.Begin);
			SGHelpers.Serialization.l_hTempBinaryWriter.Write(sString);
			return (int)SGHelpers.Serialization.l_hTempStream.Length;
		}

		// Token: 0x04002337 RID: 9015
		private static MemoryStream l_hTempStream = new MemoryStream(512);

		// Token: 0x04002338 RID: 9016
		private static BinaryWriter l_hTempBinaryWriter = new BinaryWriter(SGHelpers.Serialization.l_hTempStream);
	}

	// Token: 0x020002A0 RID: 672
	public static class Atlasing
	{
		// Token: 0x06001C48 RID: 7240 RVA: 0x000E6770 File Offset: 0x000E4970
		public static Rect GetPixelRect(int nAtlasX, int nAtlasY, int nIconWidth, int nIconHeight)
		{
			return new Rect
			{
				width = (float)nIconWidth,
				height = (float)nIconHeight,
				x = (float)(nAtlasX * nIconWidth),
				y = (float)(nAtlasY * nIconHeight)
			};
		}

		// Token: 0x06001C49 RID: 7241 RVA: 0x000E67B0 File Offset: 0x000E49B0
		public static Vector4 GetUVTransformFromPixelRect(Rect rect, float fTextureWidth, float fTextureHeight)
		{
			Vector4 vector;
			vector.x = rect.width / fTextureWidth;
			vector.y = rect.height / fTextureHeight;
			vector.z = rect.x / fTextureWidth;
			vector.w = 1f - rect.y / fTextureHeight - vector.y;
			return vector;
		}

		// Token: 0x06001C4A RID: 7242 RVA: 0x000E680C File Offset: 0x000E4A0C
		public static Vector4 GetUVTransformFromPixelRect(RectInt rect, float fTextureWidth, float fTextureHeight)
		{
			Vector4 vector;
			vector.x = (float)rect.width / fTextureWidth;
			vector.y = (float)rect.height / fTextureHeight;
			vector.z = (float)rect.x / fTextureWidth;
			vector.w = 1f - (float)rect.y / fTextureHeight - vector.y;
			return vector;
		}
	}

	// Token: 0x020002A1 RID: 673
	public static class Curves
	{
		// Token: 0x06001C4B RID: 7243 RVA: 0x000E686C File Offset: 0x000E4A6C
		public static float CubicHermitNormalizedEstimateLinearLength(Vector3 vPointA, Vector3 vPointA_TangentOut, Vector3 vPointB, Vector3 vPointB_TangentOut)
		{
			float num = 0f;
			Vector3 vector = vPointA;
			SGHelpers.Curves.l_fResampledLerpValues[0] = 0f;
			for (int i = 1; i < 128; i++)
			{
				float num2 = (float)i / 127f;
				float num3 = num2 * num2;
				float num4 = num3 * num2;
				float num5 = 2f * num4 - 3f * num3 + 1f;
				float num6 = num4 - 2f * num3 + num2;
				float num7 = num4 - num3;
				float num8 = -2f * num4 + 3f * num3;
				Vector3 vector2;
				vector2.x = num5 * vPointA.x + num6 * vPointA_TangentOut.x + num7 * vPointB_TangentOut.x + num8 * vPointB.x;
				vector2.y = num5 * vPointA.y + num6 * vPointA_TangentOut.y + num7 * vPointB_TangentOut.y + num8 * vPointB.y;
				vector2.z = num5 * vPointA.z + num6 * vPointA_TangentOut.z + num7 * vPointB_TangentOut.z + num8 * vPointB.z;
				float num9 = vector2.x - vector.x;
				float num10 = vector2.y - vector.y;
				float num11 = vector2.z - vector.z;
				num += Mathf.Sqrt(num9 * num9 + num10 * num10 + num11 * num11);
				SGHelpers.Curves.l_fResampledLerpValues[i] = num;
				vector.x = vector2.x;
				vector.y = vector2.y;
				vector.z = vector2.z;
			}
			return num;
		}

		// Token: 0x06001C4C RID: 7244 RVA: 0x000E6A00 File Offset: 0x000E4C00
		public static float GetCubicHermitLinearLerpValueEstimate(Vector3 vPointA, Vector3 vPointA_TangentOut, Vector3 vPointB, Vector3 vPointB_TangentOut, float fLerp)
		{
			float num = fLerp * SGHelpers.Curves.CubicHermitNormalizedEstimateLinearLength(vPointA, vPointA_TangentOut, vPointB, vPointB_TangentOut);
			for (int i = 1; i < 128; i++)
			{
				if (SGHelpers.Curves.l_fResampledLerpValues[i] >= num)
				{
					fLerp = Mathf.InverseLerp(SGHelpers.Curves.l_fResampledLerpValues[i - 1], SGHelpers.Curves.l_fResampledLerpValues[i], num);
					fLerp = ((float)(i - 1) + fLerp) / 127f;
					break;
				}
			}
			return fLerp;
		}

		// Token: 0x06001C4D RID: 7245 RVA: 0x000E6A60 File Offset: 0x000E4C60
		public static Vector3 CubicHermitNormalized(Vector3 vPointA, Vector3 vPointA_TangentOut, Vector3 vPointB, Vector3 vPointB_TangentOut, float fLerp)
		{
			float num;
			float num2;
			float num3;
			float num4;
			SGHelpers.Curves.CubicHermitNormalizedDoPrecalcParams(fLerp, out num, out num2, out num3, out num4);
			Vector3 vector;
			vector.x = num * vPointA.x + num2 * vPointA_TangentOut.x + num3 * vPointB_TangentOut.x + num4 * vPointB.x;
			vector.y = num * vPointA.y + num2 * vPointA_TangentOut.y + num3 * vPointB_TangentOut.y + num4 * vPointB.y;
			vector.z = num * vPointA.z + num2 * vPointA_TangentOut.z + num3 * vPointB_TangentOut.z + num4 * vPointB.z;
			return vector;
		}

		// Token: 0x06001C4E RID: 7246 RVA: 0x000E6B00 File Offset: 0x000E4D00
		public static Vector3 CubicHermitNormalizedTangent(Vector3 vPointA, Vector3 vPointA_TangentOut, Vector3 vPointB, Vector3 vPointB_TangentOut, float fLerp)
		{
			if (fLerp < 0.0001f && vPointA_TangentOut.x != 0f && vPointA_TangentOut.y != 0f && vPointA_TangentOut.z != 0f)
			{
				return vPointA_TangentOut;
			}
			if (fLerp > 0.9999f && vPointB_TangentOut.x != 0f && vPointB_TangentOut.y != 0f && vPointB_TangentOut.z != 0f)
			{
				return vPointB_TangentOut;
			}
			fLerp = Mathf.Clamp(fLerp, 0.0001f, 0.9999f);
			float num;
			float num2;
			float num3;
			float num4;
			SGHelpers.Curves.CubicHermitNormalizedDoPrecalcTangentParams(fLerp, out num, out num2, out num3, out num4);
			Vector3 vector;
			vector.x = num * vPointA.x + num2 * vPointA_TangentOut.x + num3 * vPointB_TangentOut.x + num4 * vPointB.x;
			vector.y = num * vPointA.y + num2 * vPointA_TangentOut.y + num3 * vPointB_TangentOut.y + num4 * vPointB.y;
			vector.z = num * vPointA.z + num2 * vPointA_TangentOut.z + num3 * vPointB_TangentOut.z + num4 * vPointB.z;
			return vector;
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x000E6C18 File Offset: 0x000E4E18
		public static Vector2 CubicHermitNormalized(Vector2 vPointA, Vector2 vPointA_TangentOut, Vector2 vPointB, Vector2 vPointB_TangentOut, float fLerp)
		{
			Vector2 vector;
			vector.x = SGHelpers.Curves.CubicHermitNormalized(vPointA.x, vPointA_TangentOut.x, vPointB.x, vPointB_TangentOut.x, fLerp);
			vector.y = SGHelpers.Curves.CubicHermitNormalized(vPointA.y, vPointA_TangentOut.y, vPointB.y, vPointB_TangentOut.y, fLerp);
			return vector;
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x000E6C74 File Offset: 0x000E4E74
		private static void CubicHermitNormalizedDoPrecalcTangentParams(float t, out float a, out float b, out float c, out float d)
		{
			float num = t * t;
			a = 6f * num - 6f * t;
			b = 3f * num - 4f * t + 1f;
			c = 3f * num - 2f * t;
			d = -6f * num + 6f * t;
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x000E6CD0 File Offset: 0x000E4ED0
		private static void CubicHermitNormalizedDoPrecalcParams(float t, out float a, out float b, out float c, out float d)
		{
			float num = t * t;
			float num2 = num * t;
			a = 2f * num2 - 3f * num + 1f;
			b = num2 - 2f * num + t;
			c = num2 - num;
			d = -2f * num2 + 3f * num;
		}

		// Token: 0x06001C52 RID: 7250 RVA: 0x000E6D20 File Offset: 0x000E4F20
		private static float CubicHermitNormalizedWithPrecalcParams(float fPointA, float fPointA_TangentOut, float fPointB, float fPointB_TangentOut, float a, float b, float c, float d)
		{
			return a * fPointA + b * fPointA_TangentOut + c * fPointB_TangentOut + d * fPointB;
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x000E6D38 File Offset: 0x000E4F38
		public static float CubicHermitNormalized(float fPointA, float fPointA_TangentOut, float fPointB, float fPointB_TangetIn, float fLerp)
		{
			float num = fLerp * fLerp;
			float num2 = num * fLerp;
			float num3 = 2f * num2 - 3f * num + 1f;
			float num4 = num2 - 2f * num + fLerp;
			float num5 = num2 - num;
			float num6 = -2f * num2 + 3f * num;
			return num3 * fPointA + num4 * fPointA_TangentOut + num5 * fPointB_TangetIn + num6 * fPointB;
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x000E6DA0 File Offset: 0x000E4FA0
		public static Vector3 CubicHermit(Vector3 vPointA, float fPointATime, Vector3 vPointA_TangentOut, Vector3 vPointB, float fPointBTime, Vector3 vPointB_TangentOut, float fTime)
		{
			Vector3 vector;
			vector.x = SGHelpers.Curves.CubicHermit(vPointA.x, fPointATime, vPointA_TangentOut.x, vPointB.x, fPointBTime, vPointB_TangentOut.x, fTime);
			vector.y = SGHelpers.Curves.CubicHermit(vPointA.y, fPointATime, vPointA_TangentOut.y, vPointB.y, fPointBTime, vPointB_TangentOut.y, fTime);
			vector.z = SGHelpers.Curves.CubicHermit(vPointA.z, fPointATime, vPointA_TangentOut.z, vPointB.z, fPointBTime, vPointB_TangentOut.z, fTime);
			return vector;
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x000E6E2C File Offset: 0x000E502C
		public static Vector2 CubicHermit(Vector2 VPointA, float fPointATime, Vector2 vPointA_TangentOut, Vector2 vPointB, float fPointBTime, Vector2 vPointB_TangentOut, float fTime)
		{
			Vector2 vector;
			vector.x = SGHelpers.Curves.CubicHermit(VPointA.x, fPointATime, vPointA_TangentOut.x, vPointB.x, fPointBTime, vPointB_TangentOut.x, fTime);
			vector.y = SGHelpers.Curves.CubicHermit(VPointA.y, fPointATime, vPointA_TangentOut.y, vPointB.y, fPointBTime, vPointB_TangentOut.y, fTime);
			return vector;
		}

		// Token: 0x06001C56 RID: 7254 RVA: 0x000E6E90 File Offset: 0x000E5090
		public static float CubicHermit(float fPointA, float fPointA_Time, float fPointA_TangentOut, float fPointB, float fPointB_Time, float fPointB_TangentOut, float fTime)
		{
			float num = fPointB_Time - fPointA_Time;
			float num2 = fPointA_TangentOut * num;
			float num3 = fPointB_TangentOut * num;
			float num4 = fTime * fTime;
			float num5 = num4 * fTime;
			float num6 = 2f * num5 - 3f * num4 + 1f;
			float num7 = num5 - 2f * num4 + fTime;
			float num8 = num5 - num4;
			float num9 = -2f * num5 + 3f * num4;
			return num6 * fPointA + num7 * num2 + num8 * num3 + num9 * fPointB;
		}

		// Token: 0x04002339 RID: 9017
		public const int LinearEstimateResolution = 128;

		// Token: 0x0400233A RID: 9018
		public const int LastLinearEstimate = 127;

		// Token: 0x0400233B RID: 9019
		[NonSerialized]
		private static float[] l_fResampledLerpValues = new float[128];
	}

	// Token: 0x020002A2 RID: 674
	public static class SharedLists
	{
		// Token: 0x0400233C RID: 9020
		public static List<int> l_hIntList = new List<int>(64);

		// Token: 0x0400233D RID: 9021
		public static List<string> l_hStringList = new List<string>(64);

		// Token: 0x0400233E RID: 9022
		public static List<Material> l_hMaterialList = new List<Material>(32);

		// Token: 0x0400233F RID: 9023
		public static List<Renderer> l_hRendererList = new List<Renderer>(32);

		// Token: 0x04002340 RID: 9024
		public static List<Interact> l_hInteractList = new List<Interact>(32);

		// Token: 0x04002341 RID: 9025
		public static List<GameObject> l_hGameObjectList = new List<GameObject>(32);
	}

	// Token: 0x020002A3 RID: 675
	public static class Jitter
	{
		// Token: 0x06001C59 RID: 7257 RVA: 0x000E6F6D File Offset: 0x000E516D
		public static bool GetCyclicData(float fTime, float fCycleLength, out float fNumCyclesOut)
		{
			if (fCycleLength == 0f)
			{
				fNumCyclesOut = 0f;
				return false;
			}
			fNumCyclesOut = Mathf.Floor(fTime / fCycleLength);
			return true;
		}

		// Token: 0x06001C5A RID: 7258 RVA: 0x000E6F8C File Offset: 0x000E518C
		public static bool GetCyclicData(float fTime, float fCycleLength, out float fNumCyclesOut, out float fNextCyclePercentage)
		{
			if (fCycleLength == 0f)
			{
				fNumCyclesOut = 0f;
				fNextCyclePercentage = 0f;
				return false;
			}
			float num = Mathf.Repeat(fTime, fCycleLength);
			fNumCyclesOut = Mathf.Floor(fTime / fCycleLength);
			fNextCyclePercentage = num / fCycleLength;
			return true;
		}

		// Token: 0x06001C5B RID: 7259 RVA: 0x000E6FCC File Offset: 0x000E51CC
		public static bool GetRandomValuesWithFromFrequency(float fTime, float fJitterFrequency, float fRandomStrengthX, float fRandomStrengthY, out Vector2 vRandomValues)
		{
			vRandomValues.x = (vRandomValues.y = 0f);
			if (fJitterFrequency <= 0f)
			{
				return false;
			}
			float num;
			SGHelpers.Jitter.GetCyclicDataFromFrequency(fTime, fJitterFrequency, out num);
			global::UnityEngine.Random.State state = global::UnityEngine.Random.state;
			global::UnityEngine.Random.InitState((int)num);
			vRandomValues.x = global::UnityEngine.Random.Range(0f, 1f) * fRandomStrengthX;
			vRandomValues.y = global::UnityEngine.Random.Range(0f, 1f) * fRandomStrengthY;
			global::UnityEngine.Random.state = state;
			return true;
		}

		// Token: 0x06001C5C RID: 7260 RVA: 0x000E7048 File Offset: 0x000E5248
		public static bool GetCyclicDataFromFrequency(float fTime, float fFrequency, out float fNumCyclesOut)
		{
			if (fFrequency == 0f)
			{
				fNumCyclesOut = 0f;
				return false;
			}
			float num = 1f / fFrequency;
			return SGHelpers.Jitter.GetCyclicData(fTime, num, out fNumCyclesOut);
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x000E7078 File Offset: 0x000E5278
		public static bool GetRandomValueFromFrequency(float fTime, float fFrequency, float fMin, float fMax, out float fValue)
		{
			float num;
			if (SGHelpers.Jitter.GetCyclicDataFromFrequency(fTime, fFrequency, out num))
			{
				global::UnityEngine.Random.State state = global::UnityEngine.Random.state;
				global::UnityEngine.Random.InitState((int)num);
				fValue = global::UnityEngine.Random.Range(fMin, fMax);
				global::UnityEngine.Random.state = state;
				return true;
			}
			fValue = 0f;
			return false;
		}

		// Token: 0x06001C5E RID: 7262 RVA: 0x000E70B8 File Offset: 0x000E52B8
		public static bool GetInterpolatedRandomValueFromFrequency(float fTime, float fFrequency, float fMin, float fMax, out float fValue)
		{
			float num;
			float num2;
			if (SGHelpers.Jitter.GetCyclicDataFromFrequency(fTime, fFrequency, out num, out num2))
			{
				global::UnityEngine.Random.State state = global::UnityEngine.Random.state;
				global::UnityEngine.Random.InitState((int)num - 1);
				float num3 = global::UnityEngine.Random.Range(fMin, fMax);
				global::UnityEngine.Random.InitState((int)num);
				float num4 = global::UnityEngine.Random.Range(fMin, fMax);
				global::UnityEngine.Random.state = state;
				fValue = Mathf.Lerp(num3, num4, num2);
				return true;
			}
			fValue = 0f;
			return false;
		}

		// Token: 0x06001C5F RID: 7263 RVA: 0x000E7114 File Offset: 0x000E5314
		public static bool GetCyclicDataFromFrequency(float fTime, float fFrequency, out float fNumCyclesOut, out float fNextCyclePercentage)
		{
			if (fFrequency == 0f)
			{
				fFrequency = 0f;
				fNextCyclePercentage = 0f;
				fNumCyclesOut = 0f;
				return false;
			}
			float num = 1f / fFrequency;
			return SGHelpers.Jitter.GetCyclicData(fTime, num, out fNumCyclesOut, out fNextCyclePercentage);
		}
	}

	// Token: 0x020002A4 RID: 676
	public static class Interpolation
	{
		// Token: 0x06001C60 RID: 7264 RVA: 0x000E7154 File Offset: 0x000E5354
		public static float LerpWithMaxDelta(float fFrom, float fTo, float fLerpValue, float fMaxDelta)
		{
			float num = Mathf.Lerp(fFrom, fTo, fLerpValue);
			if (fMaxDelta > 0f)
			{
				float num2 = Mathf.Abs(num - fFrom);
				if (num2 > fMaxDelta)
				{
					fLerpValue *= fMaxDelta / num2;
					num = Mathf.Lerp(fFrom, fTo, fLerpValue);
				}
			}
			return num;
		}

		// Token: 0x06001C61 RID: 7265 RVA: 0x000E7190 File Offset: 0x000E5390
		public static float GetEaseInEaseOutLerp(float fEaseInPercent, float fEaseOutPercent, float fLerp)
		{
			float num = 1f;
			float num2 = SGHelpers.Interpolation.GetEaseDeltaAtTimeFromVelocity(fEaseInPercent, num) + SGHelpers.Interpolation.GetEaseDeltaAtTimeFromVelocity(fEaseOutPercent, num) + num * (1f - (fEaseInPercent + fEaseOutPercent));
			float num3 = 1f / num2;
			float num4 = Mathf.Clamp(fLerp, fEaseInPercent, 1f - fEaseOutPercent) - fEaseInPercent;
			return (SGHelpers.Interpolation.GetEaseInDelta(num, fEaseInPercent, fLerp) + num * num4 + SGHelpers.Interpolation.GetLerpOutDelta(num, fEaseOutPercent, fLerp)) * num3;
		}

		// Token: 0x06001C62 RID: 7266 RVA: 0x000E71F0 File Offset: 0x000E53F0
		private static float GetEaseInDelta(float fVelocity, float fEaseInPercent, float fLerp)
		{
			if (fEaseInPercent <= 0f)
			{
				return 0f;
			}
			float num = SGHelpers.Interpolation.CalculateEaseAcceleration(fEaseInPercent, fVelocity);
			return SGHelpers.Interpolation.GetEaseDeltaAtTime(Mathf.Min(fLerp, fEaseInPercent), num);
		}

		// Token: 0x06001C63 RID: 7267 RVA: 0x000E7220 File Offset: 0x000E5420
		private static float GetLerpOutDelta(float fVelocity, float fEaseOutPercent, float fLerp)
		{
			if (fEaseOutPercent <= 0f)
			{
				return 0f;
			}
			float num = 1f - fEaseOutPercent;
			if (fLerp >= num)
			{
				float num2 = SGHelpers.Interpolation.CalculateEaseAcceleration(fEaseOutPercent, fVelocity);
				return SGHelpers.Interpolation.GetEaseDeltaAtTime(fEaseOutPercent, num2) - SGHelpers.Interpolation.GetEaseDeltaAtTime(fEaseOutPercent - (fLerp - num), num2);
			}
			return 0f;
		}

		// Token: 0x06001C64 RID: 7268 RVA: 0x000E7268 File Offset: 0x000E5468
		private static float GetEaseDeltaAtTimeFromVelocity(float fTime, float fVelocityAtTime)
		{
			if (fTime <= 0f)
			{
				return 0f;
			}
			float num = SGHelpers.Interpolation.CalculateEaseAcceleration(fTime, fVelocityAtTime);
			return SGHelpers.Interpolation.GetEaseDeltaAtTime(fTime, num);
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x000E7292 File Offset: 0x000E5492
		private static float GetEaseDeltaAtTime(float fTime, float fAcceleration)
		{
			return 0.5f * fAcceleration * (fTime * fTime);
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x000E729F File Offset: 0x000E549F
		private static float CalculateEaseAcceleration(float fTime, float fVelocityAtTime)
		{
			return fVelocityAtTime / fTime;
		}
	}

	// Token: 0x020002A5 RID: 677
	public static class Audio
	{
		// Token: 0x06001C67 RID: 7271 RVA: 0x000E72A4 File Offset: 0x000E54A4
		public static AudioClip RandomizeNextSound(List<AudioClip> hSoundList, ref int nLastSoundIndex)
		{
			AudioClip audioClip = null;
			if (hSoundList != null)
			{
				int num = -1;
				if (hSoundList.Count > 1)
				{
					for (num = global::UnityEngine.Random.Range(0, hSoundList.Count); num == nLastSoundIndex; num = global::UnityEngine.Random.Range(0, hSoundList.Count))
					{
					}
					nLastSoundIndex = num;
				}
				else if (hSoundList.Count == 1)
				{
					num = 0;
				}
				audioClip = ((num != -1) ? hSoundList[num] : null);
			}
			return audioClip;
		}
	}

	// Token: 0x020002A6 RID: 678
	public static class CameraUtils
	{
		// Token: 0x06001C68 RID: 7272 RVA: 0x000E7304 File Offset: 0x000E5504
		public static void GetFrustumCornersAtDistanceOrtho(float fOrthoSize, float fAspect, float fDistance, Vector3[] hCorners)
		{
			hCorners[0] = new Vector3(-fOrthoSize * fAspect, -fOrthoSize, fDistance);
			hCorners[1] = new Vector3(-fOrthoSize * fAspect, fOrthoSize, fDistance);
			hCorners[2] = new Vector3(fOrthoSize * fAspect, fOrthoSize, fDistance);
			hCorners[3] = new Vector3(fOrthoSize * fAspect, -fOrthoSize, fDistance);
		}

		// Token: 0x06001C69 RID: 7273 RVA: 0x000E735C File Offset: 0x000E555C
		public static void GetFrustumCornersNearFarOrtho(float fOrthoSize, float fAspect, float fNear, float fFar, Vector3[] hCorners)
		{
			if (hCorners.Length < 8)
			{
				Debug.LogError("GetFrustumCornersNearFarOrtho invalid hCorners array length");
				return;
			}
			SGHelpers.CameraUtils.GetFrustumCornersAtDistanceOrtho(fOrthoSize, fAspect, fNear, SGHelpers.CameraUtils.l_hCacheNear);
			SGHelpers.CameraUtils.GetFrustumCornersAtDistanceOrtho(fOrthoSize, fAspect, fFar, SGHelpers.CameraUtils.l_hCacheFar);
			for (int i = 0; i < 4; i++)
			{
				hCorners[i] = SGHelpers.CameraUtils.l_hCacheNear[i];
				hCorners[i + 4] = SGHelpers.CameraUtils.l_hCacheFar[i];
			}
		}

		// Token: 0x06001C6A RID: 7274 RVA: 0x000E73CC File Offset: 0x000E55CC
		public static Vector2 GetFrustumSizeAtDistance(float fFOV, float fAspect, float fDistance)
		{
			Vector2 vector;
			vector.y = 2f * fDistance * Mathf.Tan(fFOV * 0.5f * 0.017453292f);
			vector.x = vector.y * fAspect;
			return vector;
		}

		// Token: 0x06001C6B RID: 7275 RVA: 0x000E740C File Offset: 0x000E560C
		public static void GetFrustumCornersAtDistancePerspective(float fFOV, float fAspect, float fDistance, Vector3[] hCorners)
		{
			Vector2 frustumSizeAtDistance = SGHelpers.CameraUtils.GetFrustumSizeAtDistance(fFOV, fAspect, fDistance);
			Vector3 vector = new Vector3(0.5f, 0.5f, fDistance);
			hCorners[0] = new Vector3(-vector.x * frustumSizeAtDistance.x, -vector.y * frustumSizeAtDistance.y, vector.z);
			hCorners[1] = new Vector3(-vector.x * frustumSizeAtDistance.x, vector.y * frustumSizeAtDistance.y, vector.z);
			hCorners[2] = new Vector3(vector.x * frustumSizeAtDistance.x, vector.y * frustumSizeAtDistance.y, vector.z);
			hCorners[3] = new Vector3(vector.x * frustumSizeAtDistance.x, -vector.y * frustumSizeAtDistance.y, vector.z);
		}

		// Token: 0x06001C6C RID: 7276 RVA: 0x000E74E8 File Offset: 0x000E56E8
		public static void GetFrustumCornersNearFarPerspective(float fFOV, float fAspect, float fNear, float fFar, Vector3[] hCorners)
		{
			if (hCorners.Length < 8)
			{
				Debug.LogError("GetFrustumCornersNearFarPerspective invalid hCorners array length");
				return;
			}
			SGHelpers.CameraUtils.GetFrustumCornersAtDistancePerspective(fFOV, fAspect, fNear, SGHelpers.CameraUtils.l_hCacheNear);
			SGHelpers.CameraUtils.GetFrustumCornersAtDistancePerspective(fFOV, fAspect, fFar, SGHelpers.CameraUtils.l_hCacheFar);
			for (int i = 0; i < 4; i++)
			{
				hCorners[i] = SGHelpers.CameraUtils.l_hCacheNear[i];
				hCorners[i + 4] = SGHelpers.CameraUtils.l_hCacheFar[i];
			}
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x000E7558 File Offset: 0x000E5758
		public static void DrawFrustumOrtho(float fOrthoSize, float fAspect, float fNear, float fFar, bool bShowNear, bool bShowFar, bool bShowCorners)
		{
			if (bShowNear || bShowCorners)
			{
				SGHelpers.CameraUtils.GetFrustumCornersAtDistanceOrtho(fOrthoSize, fAspect, fNear, SGHelpers.CameraUtils.l_hCacheNear);
			}
			if (bShowNear)
			{
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheNear[0], SGHelpers.CameraUtils.l_hCacheNear[1]);
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheNear[1], SGHelpers.CameraUtils.l_hCacheNear[2]);
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheNear[2], SGHelpers.CameraUtils.l_hCacheNear[3]);
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheNear[3], SGHelpers.CameraUtils.l_hCacheNear[0]);
			}
			if (bShowFar || bShowCorners)
			{
				SGHelpers.CameraUtils.GetFrustumCornersAtDistanceOrtho(fOrthoSize, fAspect, fNear, SGHelpers.CameraUtils.l_hCacheFar);
			}
			if (bShowFar)
			{
				SGHelpers.CameraUtils.GetFrustumCornersAtDistanceOrtho(fOrthoSize, fAspect, fFar, SGHelpers.CameraUtils.l_hCacheFar);
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheFar[0], SGHelpers.CameraUtils.l_hCacheFar[1]);
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheFar[1], SGHelpers.CameraUtils.l_hCacheFar[2]);
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheFar[2], SGHelpers.CameraUtils.l_hCacheFar[3]);
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheFar[3], SGHelpers.CameraUtils.l_hCacheFar[0]);
			}
			if (bShowCorners)
			{
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheNear[0], SGHelpers.CameraUtils.l_hCacheFar[0]);
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheNear[1], SGHelpers.CameraUtils.l_hCacheFar[1]);
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheNear[2], SGHelpers.CameraUtils.l_hCacheFar[2]);
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheNear[3], SGHelpers.CameraUtils.l_hCacheFar[3]);
			}
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x000E76EC File Offset: 0x000E58EC
		public static void DrawFrustumPerspective(float fFov, float fAspect, float fNear, float fFar, bool bShowNear, bool bShowFar, bool bShowCorners)
		{
			if (bShowNear || bShowCorners)
			{
				SGHelpers.CameraUtils.GetFrustumCornersAtDistancePerspective(fFov, fAspect, fNear, SGHelpers.CameraUtils.l_hCacheNear);
			}
			if (bShowNear)
			{
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheNear[0], SGHelpers.CameraUtils.l_hCacheNear[1]);
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheNear[1], SGHelpers.CameraUtils.l_hCacheNear[2]);
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheNear[2], SGHelpers.CameraUtils.l_hCacheNear[3]);
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheNear[3], SGHelpers.CameraUtils.l_hCacheNear[0]);
			}
			if (bShowFar || bShowCorners)
			{
				SGHelpers.CameraUtils.GetFrustumCornersAtDistancePerspective(fFov, fAspect, fNear, SGHelpers.CameraUtils.l_hCacheFar);
			}
			if (bShowFar)
			{
				SGHelpers.CameraUtils.GetFrustumCornersAtDistancePerspective(fFov, fAspect, fFar, SGHelpers.CameraUtils.l_hCacheFar);
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheFar[0], SGHelpers.CameraUtils.l_hCacheFar[1]);
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheFar[1], SGHelpers.CameraUtils.l_hCacheFar[2]);
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheFar[2], SGHelpers.CameraUtils.l_hCacheFar[3]);
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheFar[3], SGHelpers.CameraUtils.l_hCacheFar[0]);
			}
			if (bShowCorners)
			{
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheNear[0], SGHelpers.CameraUtils.l_hCacheFar[0]);
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheNear[1], SGHelpers.CameraUtils.l_hCacheFar[1]);
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheNear[2], SGHelpers.CameraUtils.l_hCacheFar[2]);
				Gizmos.DrawLine(SGHelpers.CameraUtils.l_hCacheNear[3], SGHelpers.CameraUtils.l_hCacheFar[3]);
			}
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x000E7880 File Offset: 0x000E5A80
		public static void GetOrthoProjectionForUI(Vector3 vPosition, float fOrthoSize, float fAspect, out Matrix4x4 mView, out Matrix4x4 mProjection)
		{
			mView = Matrix4x4.TRS(vPosition, Quaternion.identity, new Vector3(1f, 1f, -1f));
			mProjection = Matrix4x4.Ortho(-fOrthoSize * fAspect, fOrthoSize * fAspect, -fOrthoSize, fOrthoSize, 0.3f, Mathf.Max(1000f, fOrthoSize * 2f));
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x000E78E0 File Offset: 0x000E5AE0
		public static void GetOrthoProjectionForUI(float fOrthoSize, float fAspect, out Matrix4x4 mView, out Matrix4x4 mProjection)
		{
			mView = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(1f, 1f, -1f));
			mProjection = Matrix4x4.Ortho(-fOrthoSize * fAspect, fOrthoSize * fAspect, -fOrthoSize, fOrthoSize, 0.3f, Mathf.Max(1000f, fOrthoSize * 2f));
		}

		// Token: 0x06001C71 RID: 7281 RVA: 0x000E7944 File Offset: 0x000E5B44
		public static void GetOrthoProjectionForUI(float fOrthoSize, float fAspect, float fNearPlane, float fFarPlane, out Matrix4x4 mView, out Matrix4x4 mProjection)
		{
			mView = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(1f, 1f, -1f));
			mProjection = Matrix4x4.Ortho(-fOrthoSize * fAspect, fOrthoSize * fAspect, -fOrthoSize, fOrthoSize, fNearPlane, fFarPlane);
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x000E7994 File Offset: 0x000E5B94
		public static void GetFullscreenQuadTransform(Camera hCamera, out Matrix4x4 mTransformOut, float fFarClipPlaneDelta = 0.01f)
		{
			Vector3 one = Vector3.one;
			float farClipPlane = hCamera.farClipPlane;
			hCamera.CalculateFrustumCorners(hCamera.rect, farClipPlane, Camera.MonoOrStereoscopicEye.Mono, SGHelpers.CameraUtils.l_vTempFrustumCorners);
			one.x = SGHelpers.CameraUtils.l_vTempFrustumCorners[3].x - SGHelpers.CameraUtils.l_vTempFrustumCorners[0].x;
			one.y = SGHelpers.CameraUtils.l_vTempFrustumCorners[1].y - SGHelpers.CameraUtils.l_vTempFrustumCorners[0].y;
			Transform transform = hCamera.transform;
			mTransformOut = Matrix4x4.TRS(transform.position + transform.forward * (farClipPlane - fFarClipPlaneDelta), transform.rotation, one);
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x000E7A44 File Offset: 0x000E5C44
		public static bool WorldToViewport(Camera hCamera, Vector3 vPoint, out Vector3 vViewportPos)
		{
			vViewportPos = hCamera.WorldToViewportPoint(vPoint);
			return vViewportPos.x >= 0f && vViewportPos.x <= 1f && vViewportPos.y >= 0f && vViewportPos.y <= 1f && vViewportPos.z >= hCamera.nearClipPlane && vViewportPos.z <= hCamera.farClipPlane;
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x000E7AB4 File Offset: 0x000E5CB4
		public static bool WorldToViewport(Camera hCamera, Vector3 vPoint, out Vector3 vViewportPos, out Vector3 vDistanceToFrustum)
		{
			bool flag = SGHelpers.CameraUtils.WorldToViewport(hCamera, vPoint, out vViewportPos);
			vDistanceToFrustum = Vector3.zero;
			GeometryUtility.CalculateFrustumPlanes(hCamera, SGHelpers.CameraUtils.l_hFrustumPlanesCache);
			if (vViewportPos.x < 0f)
			{
				vDistanceToFrustum.x = SGHelpers.CameraUtils.l_hFrustumPlanesCache[0].GetDistanceToPoint(vPoint);
			}
			else if (vViewportPos.x > 1f)
			{
				vDistanceToFrustum.x = -SGHelpers.CameraUtils.l_hFrustumPlanesCache[1].GetDistanceToPoint(vPoint);
			}
			if (vViewportPos.y < 0f)
			{
				vDistanceToFrustum.y = SGHelpers.CameraUtils.l_hFrustumPlanesCache[2].GetDistanceToPoint(vPoint);
			}
			else if (vViewportPos.y > 1f)
			{
				vDistanceToFrustum.y = -SGHelpers.CameraUtils.l_hFrustumPlanesCache[3].GetDistanceToPoint(vPoint);
			}
			float nearClipPlane = hCamera.nearClipPlane;
			float farClipPlane = hCamera.farClipPlane;
			if (vViewportPos.z < nearClipPlane)
			{
				vDistanceToFrustum.z = -(nearClipPlane - vViewportPos.z);
				return flag;
			}
			if (vViewportPos.z > farClipPlane)
			{
				vDistanceToFrustum.z = vViewportPos.z - farClipPlane;
			}
			return flag;
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x000E7BB3 File Offset: 0x000E5DB3
		public static Vector2 GetClampedViewportPos(Vector2 vViewportPos)
		{
			vViewportPos.x = Mathf.Clamp(vViewportPos.x, 0f, 1f);
			vViewportPos.y = Mathf.Clamp(vViewportPos.y, 0f, 1f);
			return vViewportPos;
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x000E7BF0 File Offset: 0x000E5DF0
		public static Vector2 GetViewportPosForOffscreenIndicator(Vector3 vViewportPos)
		{
			if (vViewportPos.x >= 0f && vViewportPos.x <= 1f && vViewportPos.y >= 0f && vViewportPos.y <= 1f && vViewportPos.z > 0f)
			{
				return vViewportPos;
			}
			Vector2 vector = vViewportPos;
			vector -= SGHelpers.CameraUtils.l_vCenter;
			if (vViewportPos.z < 0f)
			{
				vector *= -1f;
			}
			float num = Mathf.Atan2(vector.y, vector.x) - 1.5707964f;
			float num2 = Mathf.Cos(num);
			float num3 = -Mathf.Sin(num);
			vector = SGHelpers.CameraUtils.l_vCenter + new Vector2(num3 * 150f, num2 * 150f);
			float num4 = num2 / num3;
			if (num2 > 0f)
			{
				vector = new Vector2(SGHelpers.CameraUtils.l_vCenter.y / num4, SGHelpers.CameraUtils.l_vCenter.y);
			}
			else
			{
				vector = new Vector2(-SGHelpers.CameraUtils.l_vCenter.y / num4, -SGHelpers.CameraUtils.l_vCenter.y);
			}
			if (vector.x > SGHelpers.CameraUtils.l_vCenter.x)
			{
				vector = new Vector2(SGHelpers.CameraUtils.l_vCenter.x, SGHelpers.CameraUtils.l_vCenter.x * num4);
			}
			else if (vector.x < -SGHelpers.CameraUtils.l_vCenter.x)
			{
				vector = new Vector2(-SGHelpers.CameraUtils.l_vCenter.x, -SGHelpers.CameraUtils.l_vCenter.x * num4);
			}
			vector += SGHelpers.CameraUtils.l_vCenter;
			vector.x = Mathf.Clamp(vector.x, 0f, 1f);
			vector.y = Mathf.Clamp(vector.y, 0f, 1f);
			return vector;
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x000E7DA6 File Offset: 0x000E5FA6
		public static Vector2 GetPixelPosition(Camera hCamera, Vector2 vViewportPos)
		{
			vViewportPos.x *= (float)hCamera.pixelWidth;
			vViewportPos.y = (-vViewportPos.y + 1f) * (float)hCamera.pixelHeight;
			return vViewportPos;
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x000E7DD8 File Offset: 0x000E5FD8
		public static float GetDistanceToPoint(Camera hCamera, Vector3 vWorldPos)
		{
			return new Plane(hCamera.transform.forward, hCamera.transform.position).GetDistanceToPoint(vWorldPos);
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x000E7E09 File Offset: 0x000E6009
		public static Vector3 GetXZDirection(Camera hCamera)
		{
			return SGHelpers.CameraUtils.GetForwardXZDirection(hCamera.transform);
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x000E7E18 File Offset: 0x000E6018
		public static Vector3 GetForwardXZDirection(Transform hCameraTransform)
		{
			Vector3 vector = Vector3.zero;
			if (SGAngleHelpers.CleanupRelativeEulerAngle(hCameraTransform.localRotation.eulerAngles.x) >= 90f)
			{
				vector = hCameraTransform.up;
			}
			else
			{
				vector = hCameraTransform.forward;
			}
			vector.y = 0f;
			return vector.normalized;
		}

		// Token: 0x04002342 RID: 9026
		private static Plane[] l_hFrustumPlanesCache = new Plane[6];

		// Token: 0x04002343 RID: 9027
		private const int FRUSTUM_LEFT = 0;

		// Token: 0x04002344 RID: 9028
		private const int FRUSTUM_RIGHT = 1;

		// Token: 0x04002345 RID: 9029
		private const int FRUSTUM_DOWN = 2;

		// Token: 0x04002346 RID: 9030
		private const int FRUSTUM_UP = 3;

		// Token: 0x04002347 RID: 9031
		private const int FRUSTUM_NEAR = 4;

		// Token: 0x04002348 RID: 9032
		private const int FRUSTUM_FAR = 5;

		// Token: 0x04002349 RID: 9033
		private static Vector3[] l_hCacheNear = new Vector3[4];

		// Token: 0x0400234A RID: 9034
		private static Vector3[] l_hCacheFar = new Vector3[4];

		// Token: 0x0400234B RID: 9035
		private static Vector3[] l_vTempFrustumCorners = new Vector3[4];

		// Token: 0x0400234C RID: 9036
		private static readonly Vector2 l_vCenter = new Vector2(0.5f, 0.5f);
	}

	// Token: 0x020002A7 RID: 679
	public static class Physics
	{
		// Token: 0x06001C7C RID: 7292 RVA: 0x000E7EC0 File Offset: 0x000E60C0
		public static bool IsInsideAABB(Vector3 vPosition, Vector3 vAABBCenter, Vector3 vAABBHalfSize)
		{
			Vector3 vector = vPosition - vAABBCenter;
			return vector.x <= vAABBHalfSize.x && vector.x >= -vAABBHalfSize.x && vector.y <= vAABBHalfSize.y && vector.y >= -vAABBHalfSize.y && vector.z <= vAABBHalfSize.z && vector.z >= -vAABBHalfSize.z;
		}

		// Token: 0x06001C7D RID: 7293 RVA: 0x000E7F30 File Offset: 0x000E6130
		public static bool IsPosInsideBoxCollider(Vector3 vPos, BoxCollider hBox)
		{
			vPos = hBox.transform.InverseTransformPoint(vPos) - hBox.center;
			float num = Mathf.Abs(hBox.size.x * 0.5f);
			float num2 = Mathf.Abs(hBox.size.y * 0.5f);
			float num3 = Mathf.Abs(hBox.size.z * 0.5f);
			return vPos.x <= num && vPos.x >= -num && vPos.y <= num2 && vPos.y >= -num2 && vPos.z <= num3 && vPos.z >= -num3;
		}

		// Token: 0x06001C7E RID: 7294 RVA: 0x000E7FD7 File Offset: 0x000E61D7
		public static bool CapsuleIntersect(SGHelpers.Physics.Capsule capsule0, SGHelpers.Physics.Capsule capsule1, out Vector3 vIntersectionNormal, out float fIntersectionDepth)
		{
			return SGHelpers.Physics.CapsuleIntersectFromPoints(capsule0.m_v0, capsule0.m_v1, capsule0.m_fRadius, capsule1.m_v0, capsule1.m_v1, capsule1.m_fRadius, out vIntersectionNormal, out fIntersectionDepth);
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x000E8004 File Offset: 0x000E6204
		private static void GetDirectionAndLength(Vector3 v0, Vector3 v1, out Vector3 vDirection, out float fLength)
		{
			vDirection = v1 - v0;
			fLength = vDirection.magnitude;
			vDirection /= Mathf.Max(fLength, 1E-05f);
		}

		// Token: 0x06001C80 RID: 7296 RVA: 0x000E8038 File Offset: 0x000E6238
		private static bool CapsuleIntersectFromPoints(Vector3 vCap0_v0, Vector3 vCap0_v1, float fCap0_Radius, Vector3 vCap1_v0, Vector3 vCap1_v1, float fCap1_Radius, out Vector3 vIntersectionNormal, out float fIntersectionDepth)
		{
			Vector3 vector;
			float num;
			SGHelpers.Physics.GetDirectionAndLength(vCap0_v0, vCap0_v1, out vector, out num);
			Vector3 vector2;
			float num2;
			SGHelpers.Physics.GetDirectionAndLength(vCap1_v0, vCap1_v1, out vector2, out num2);
			Vector3 vector3 = vCap0_v0 + vector * fCap0_Radius;
			Vector3 vector4 = vCap0_v1 - vector * fCap0_Radius;
			Vector3 vector5 = vCap1_v0 + vector2 * fCap1_Radius;
			Vector3 vector6 = vCap1_v1 - vector2 * fCap1_Radius;
			Vector3 vector7 = vector5 - vector3;
			Vector3 vector8 = vector6 - vector3;
			Vector3 vector9 = vector5 - vector4;
			Vector3 vector10 = vector6 - vector4;
			float num3 = Vector3.Dot(vector7, vector7);
			float num4 = Vector3.Dot(vector8, vector8);
			float num5 = Vector3.Dot(vector9, vector9);
			float num6 = Vector3.Dot(vector10, vector10);
			Vector3 vector11 = vector3;
			if (num5 < num3 || num5 < num4 || num6 < num3 || num6 < num4)
			{
				vector11 = vector4;
			}
			Vector3 vector12 = SGLineTools.ClosestPointOnLine(vector5, vector6, vector11);
			vector11 = SGLineTools.ClosestPointOnLine(vector3, vector4, vector12);
			vIntersectionNormal = vector12 - vector11;
			fIntersectionDepth = vIntersectionNormal.magnitude;
			vIntersectionNormal /= fIntersectionDepth;
			fIntersectionDepth = fCap0_Radius + fCap1_Radius - fIntersectionDepth;
			return fIntersectionDepth > 0f;
		}

		// Token: 0x020004FC RID: 1276
		public struct Capsule
		{
			// Token: 0x060021D7 RID: 8663 RVA: 0x000FE3A0 File Offset: 0x000FC5A0
			public Capsule(Vector3 vWorldCenter, Vector3 vUp, float fHeight, float fRadius)
			{
				Vector3 vector = vUp * (fHeight * 0.5f);
				this.m_v0 = vWorldCenter - vector;
				this.m_v1 = vWorldCenter + vector;
				this.m_fRadius = fRadius;
			}

			// Token: 0x060021D8 RID: 8664 RVA: 0x000FE3E0 File Offset: 0x000FC5E0
			public Capsule(CharacterController hCaracterController)
			{
				Transform transform = hCaracterController.transform;
				Vector3 vector = transform.position + hCaracterController.center;
				Vector3 vector2 = transform.up * (hCaracterController.height * 0.5f);
				this.m_v0 = vector - vector2;
				this.m_v1 = vector + vector2;
				this.m_fRadius = hCaracterController.radius;
			}

			// Token: 0x060021D9 RID: 8665 RVA: 0x000FE444 File Offset: 0x000FC644
			public void Set(Vector3 vWorldCenter, Vector3 vUp, float fHeight, float fRadius)
			{
				Vector3 vector = vUp * (fHeight * 0.5f);
				this.m_v0 = vWorldCenter - vector;
				this.m_v1 = vWorldCenter + vector;
				this.m_fRadius = fRadius;
			}

			// Token: 0x04002ECC RID: 11980
			public Vector3 m_v0;

			// Token: 0x04002ECD RID: 11981
			public Vector3 m_v1;

			// Token: 0x04002ECE RID: 11982
			public float m_fRadius;
		}
	}

	// Token: 0x020002A8 RID: 680
	public static class Rendering
	{
		// Token: 0x06001C81 RID: 7297 RVA: 0x000E8167 File Offset: 0x000E6367
		public static void Init()
		{
			SGHelpers.Rendering.Meshes.Init();
			SGHelpers.Rendering.Textures.Init();
		}

		// Token: 0x020004FD RID: 1277
		public static class Utils
		{
			// Token: 0x060021DA RID: 8666 RVA: 0x000FE484 File Offset: 0x000FC684
			public static void CalculateFadePlane(Vector3 vPlanePosition, Vector3 vPlaneNormal, float fFadeDistance, Matrix4x4 mTransform, out Vector4 vShaderPlane, out float fShaderDistance)
			{
				Vector3 vector = mTransform.MultiplyVector(vPlaneNormal);
				Vector3 vector2 = mTransform.MultiplyPoint3x4(vPlanePosition + vPlaneNormal * fFadeDistance);
				Vector3 vector3 = mTransform.MultiplyPoint3x4(vPlanePosition);
				Plane plane = new Plane(vector, vector3);
				vShaderPlane = plane.normal;
				vShaderPlane.w = plane.distance;
				fShaderDistance = plane.GetDistanceToPoint(vector2);
			}
		}

		// Token: 0x020004FE RID: 1278
		public static class Meshes
		{
			// Token: 0x060021DB RID: 8667 RVA: 0x000FE4F0 File Offset: 0x000FC6F0
			public static Mesh GetImageMesh()
			{
				if (SGHelpers.Rendering.Meshes.l_hImageMesh == null)
				{
					Vector2[] array = new Vector2[]
					{
						new Vector2(0f, 1f),
						new Vector2(0f, 0f),
						new Vector2(1f, 0f),
						new Vector2(1f, 1f)
					};
					int[] array2 = new int[] { 2, 1, 0, 0, 3, 2 };
					SGHelpers.Rendering.Meshes.l_hImageMesh = new Mesh();
					SGHelpers.Rendering.Meshes.l_hImageMesh.subMeshCount = 1;
					SGHelpers.Rendering.Meshes.l_hImageMesh.vertices = SGHelpers.Rendering.Meshes.l_vCornerVertices;
					SGHelpers.Rendering.Meshes.l_hImageMesh.uv = array;
					SGHelpers.Rendering.Meshes.l_hImageMesh.colors32 = SGHelpers.Rendering.Meshes.l_cColors;
					SGHelpers.Rendering.Meshes.l_hImageMesh.SetIndices(array2, MeshTopology.Triangles, 0);
					SGHelpers.Rendering.Meshes.l_hImageMesh.UploadMeshData(true);
				}
				return SGHelpers.Rendering.Meshes.l_hImageMesh;
			}

			// Token: 0x060021DC RID: 8668 RVA: 0x000FE5DC File Offset: 0x000FC7DC
			public static Mesh GetImageMeshTopLeft()
			{
				if (SGHelpers.Rendering.Meshes.l_hImageMeshTopLeft == null)
				{
					Vector2[] array = new Vector2[]
					{
						new Vector2(0f, 0f),
						new Vector2(0f, 1f),
						new Vector2(1f, 1f),
						new Vector2(1f, 0f)
					};
					int[] array2 = new int[] { 0, 1, 2, 2, 3, 0 };
					SGHelpers.Rendering.Meshes.l_hImageMeshTopLeft = new Mesh();
					SGHelpers.Rendering.Meshes.l_hImageMeshTopLeft.subMeshCount = 1;
					SGHelpers.Rendering.Meshes.l_hImageMeshTopLeft.vertices = SGHelpers.Rendering.Meshes.l_vCornerVerticesTopLeft;
					SGHelpers.Rendering.Meshes.l_hImageMeshTopLeft.uv = array;
					SGHelpers.Rendering.Meshes.l_hImageMeshTopLeft.colors32 = SGHelpers.Rendering.Meshes.l_cColors;
					SGHelpers.Rendering.Meshes.l_hImageMeshTopLeft.SetIndices(array2, MeshTopology.Triangles, 0);
					SGHelpers.Rendering.Meshes.l_hImageMeshTopLeft.UploadMeshData(true);
				}
				return SGHelpers.Rendering.Meshes.l_hImageMeshTopLeft;
			}

			// Token: 0x060021DD RID: 8669 RVA: 0x000FE6C8 File Offset: 0x000FC8C8
			public static Mesh GetImageMeshMiddleLeft()
			{
				if (SGHelpers.Rendering.Meshes.l_hImageMeshMiddleLeft == null)
				{
					Vector2[] array = new Vector2[]
					{
						new Vector2(0f, 1f),
						new Vector2(0f, 0f),
						new Vector2(1f, 0f),
						new Vector2(1f, 1f)
					};
					int[] array2 = new int[] { 2, 1, 0, 0, 3, 2 };
					SGHelpers.Rendering.Meshes.l_hImageMeshMiddleLeft = new Mesh();
					SGHelpers.Rendering.Meshes.l_hImageMeshMiddleLeft.subMeshCount = 1;
					SGHelpers.Rendering.Meshes.l_hImageMeshMiddleLeft.vertices = SGHelpers.Rendering.Meshes.l_vCornerVerticesMiddleLeft;
					SGHelpers.Rendering.Meshes.l_hImageMeshMiddleLeft.uv = array;
					SGHelpers.Rendering.Meshes.l_hImageMeshMiddleLeft.colors32 = SGHelpers.Rendering.Meshes.l_cColors;
					SGHelpers.Rendering.Meshes.l_hImageMeshMiddleLeft.SetIndices(array2, MeshTopology.Triangles, 0);
					SGHelpers.Rendering.Meshes.l_hImageMeshMiddleLeft.UploadMeshData(true);
				}
				return SGHelpers.Rendering.Meshes.l_hImageMeshMiddleLeft;
			}

			// Token: 0x060021DE RID: 8670 RVA: 0x000FE7B4 File Offset: 0x000FC9B4
			public static Mesh GetLineMeshForward()
			{
				if (SGHelpers.Rendering.Meshes.l_hLineMeshForward == null)
				{
					int[] array = new int[] { 0, 1 };
					SGHelpers.Rendering.Meshes.l_hLineMeshForward = new Mesh();
					SGHelpers.Rendering.Meshes.l_hLineMeshForward.subMeshCount = 1;
					SGHelpers.Rendering.Meshes.l_hLineMeshForward.vertices = new Vector3[]
					{
						new Vector3(0f, 0f, 0f),
						new Vector3(0f, 0f, 1f)
					};
					SGHelpers.Rendering.Meshes.l_hLineMeshForward.colors32 = new Color32[]
					{
						new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue),
						new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue)
					};
					SGHelpers.Rendering.Meshes.l_hLineMeshForward.SetIndices(array, MeshTopology.Lines, 0);
					SGHelpers.Rendering.Meshes.l_hLineMeshForward.UploadMeshData(true);
				}
				return SGHelpers.Rendering.Meshes.l_hLineMeshForward;
			}

			// Token: 0x060021DF RID: 8671 RVA: 0x000FE8A4 File Offset: 0x000FCAA4
			public static Mesh GetOutlineMesh()
			{
				if (SGHelpers.Rendering.Meshes.l_hOutlineMesh == null)
				{
					int[] array = new int[] { 0, 1, 1, 2, 2, 3, 3, 0 };
					SGHelpers.Rendering.Meshes.l_hOutlineMesh = new Mesh();
					SGHelpers.Rendering.Meshes.l_hOutlineMesh.subMeshCount = 1;
					SGHelpers.Rendering.Meshes.l_hOutlineMesh.vertices = SGHelpers.Rendering.Meshes.l_vCornerVertices;
					SGHelpers.Rendering.Meshes.l_hOutlineMesh.colors32 = SGHelpers.Rendering.Meshes.l_cColors;
					SGHelpers.Rendering.Meshes.l_hOutlineMesh.SetIndices(array, MeshTopology.Lines, 0);
					SGHelpers.Rendering.Meshes.l_hOutlineMesh.UploadMeshData(true);
				}
				return SGHelpers.Rendering.Meshes.l_hOutlineMesh;
			}

			// Token: 0x060021E0 RID: 8672 RVA: 0x000FE920 File Offset: 0x000FCB20
			public static void Init()
			{
				SGHelpers.Rendering.Meshes.GetImageMesh();
				SGHelpers.Rendering.Meshes.GetImageMeshMiddleLeft();
				SGHelpers.Rendering.Meshes.GetImageMeshTopLeft();
				SGHelpers.Rendering.Meshes.GetOutlineMesh();
			}

			// Token: 0x04002ECF RID: 11983
			private static Vector3[] l_vCornerVerticesTopLeft = new Vector3[]
			{
				new Vector3(0f, -1f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(1f, 0f, 0f),
				new Vector3(1f, -1f, 0f)
			};

			// Token: 0x04002ED0 RID: 11984
			private static Vector3[] l_vCornerVerticesMiddleLeft = new Vector3[]
			{
				new Vector3(0f, 0.5f, 0f),
				new Vector3(0f, -0.5f, 0f),
				new Vector3(1f, -0.5f, 0f),
				new Vector3(1f, 0.5f, 0f)
			};

			// Token: 0x04002ED1 RID: 11985
			private static Vector3[] l_vCornerVertices = new Vector3[]
			{
				new Vector3(-0.5f, 0.5f, 0f),
				new Vector3(-0.5f, -0.5f, 0f),
				new Vector3(0.5f, -0.5f, 0f),
				new Vector3(0.5f, 0.5f, 0f)
			};

			// Token: 0x04002ED2 RID: 11986
			private static Color32[] l_cColors = new Color32[]
			{
				new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue),
				new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue),
				new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue),
				new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue)
			};

			// Token: 0x04002ED3 RID: 11987
			private static Mesh l_hImageMesh;

			// Token: 0x04002ED4 RID: 11988
			private static Mesh l_hImageMeshTopLeft;

			// Token: 0x04002ED5 RID: 11989
			private static Mesh l_hImageMeshMiddleLeft;

			// Token: 0x04002ED6 RID: 11990
			private static Mesh l_hLineMeshForward = null;

			// Token: 0x04002ED7 RID: 11991
			private static Mesh l_hOutlineMesh = null;
		}

		// Token: 0x020004FF RID: 1279
		public static class Textures
		{
			// Token: 0x060021E2 RID: 8674 RVA: 0x000FEB48 File Offset: 0x000FCD48
			public static Texture2D GetBlackTextureFullAlpha()
			{
				if (SGHelpers.Rendering.Textures.l_hBlackTextureFullAlpha == null)
				{
					SGHelpers.Rendering.Textures.l_hBlackTextureFullAlpha = new Texture2D(1, 1, TextureFormat.RGBA32, false);
					SGHelpers.Rendering.Textures.l_hBlackTextureFullAlpha.SetPixel(0, 0, new Color(0f, 0f, 0f, 1f));
					SGHelpers.Rendering.Textures.l_hBlackTextureFullAlpha.Apply();
				}
				return SGHelpers.Rendering.Textures.l_hBlackTextureFullAlpha;
			}

			// Token: 0x060021E3 RID: 8675 RVA: 0x000FEBA4 File Offset: 0x000FCDA4
			public static Texture2D GetWhiteTextureFullAlpha()
			{
				if (SGHelpers.Rendering.Textures.l_hWhiteTextureFullAlpha == null)
				{
					SGHelpers.Rendering.Textures.l_hWhiteTextureFullAlpha = new Texture2D(1, 1, TextureFormat.RGBA32, false);
					SGHelpers.Rendering.Textures.l_hWhiteTextureFullAlpha.SetPixel(0, 0, new Color(1f, 1f, 1f, 1f));
					SGHelpers.Rendering.Textures.l_hWhiteTextureFullAlpha.Apply();
				}
				return SGHelpers.Rendering.Textures.l_hWhiteTextureFullAlpha;
			}

			// Token: 0x060021E4 RID: 8676 RVA: 0x000FEC00 File Offset: 0x000FCE00
			public static void Init()
			{
				SGHelpers.Rendering.Textures.GetBlackTextureFullAlpha();
				SGHelpers.Rendering.Textures.GetWhiteTextureFullAlpha();
			}

			// Token: 0x04002ED8 RID: 11992
			private static Texture2D l_hBlackTextureFullAlpha;

			// Token: 0x04002ED9 RID: 11993
			private static Texture2D l_hWhiteTextureFullAlpha;
		}

		// Token: 0x02000500 RID: 1280
		public static class TempMaterialBlock
		{
			// Token: 0x060021E6 RID: 8678 RVA: 0x000FEC30 File Offset: 0x000FCE30
			public static MaterialPropertyBlock GetShared()
			{
				SGHelpers.Rendering.TempMaterialBlock.l_hSharedPropertyBlock.Clear();
				return SGHelpers.Rendering.TempMaterialBlock.l_hSharedPropertyBlock;
			}

			// Token: 0x060021E7 RID: 8679 RVA: 0x000FEC41 File Offset: 0x000FCE41
			public static MaterialPropertyBlock BeginOverwrite(Renderer hRenderer, int nMaterialIndex = -1)
			{
				SGHelpers.Rendering.TempMaterialBlock.l_hCurrentRenderer = hRenderer;
				SGHelpers.Rendering.TempMaterialBlock.l_nCurrentMaterialIndex = nMaterialIndex;
				SGHelpers.Rendering.TempMaterialBlock.l_hTempMaterialPropertyBlock.Clear();
				return SGHelpers.Rendering.TempMaterialBlock.l_hTempMaterialPropertyBlock;
			}

			// Token: 0x060021E8 RID: 8680 RVA: 0x000FEC5E File Offset: 0x000FCE5E
			public static MaterialPropertyBlock BeginModify(Renderer hRenderer, int nMaterialIndex = -1)
			{
				if (nMaterialIndex == -1)
				{
					hRenderer.GetPropertyBlock(SGHelpers.Rendering.TempMaterialBlock.l_hTempMaterialPropertyBlock);
				}
				else
				{
					hRenderer.GetPropertyBlock(SGHelpers.Rendering.TempMaterialBlock.l_hTempMaterialPropertyBlock, nMaterialIndex);
				}
				SGHelpers.Rendering.TempMaterialBlock.l_hCurrentRenderer = hRenderer;
				SGHelpers.Rendering.TempMaterialBlock.l_nCurrentMaterialIndex = nMaterialIndex;
				return SGHelpers.Rendering.TempMaterialBlock.l_hTempMaterialPropertyBlock;
			}

			// Token: 0x060021E9 RID: 8681 RVA: 0x000FEC8E File Offset: 0x000FCE8E
			public static void Cancel()
			{
				SGHelpers.Rendering.TempMaterialBlock.l_hCurrentRenderer = null;
				SGHelpers.Rendering.TempMaterialBlock.l_nCurrentMaterialIndex = -1;
			}

			// Token: 0x060021EA RID: 8682 RVA: 0x000FEC9C File Offset: 0x000FCE9C
			public static void End()
			{
				if (SGHelpers.Rendering.TempMaterialBlock.l_nCurrentMaterialIndex == -1)
				{
					SGHelpers.Rendering.TempMaterialBlock.l_hCurrentRenderer.SetPropertyBlock(SGHelpers.Rendering.TempMaterialBlock.l_hTempMaterialPropertyBlock);
				}
				else
				{
					SGHelpers.Rendering.TempMaterialBlock.l_hCurrentRenderer.SetPropertyBlock(SGHelpers.Rendering.TempMaterialBlock.l_hTempMaterialPropertyBlock, SGHelpers.Rendering.TempMaterialBlock.l_nCurrentMaterialIndex);
				}
				SGHelpers.Rendering.TempMaterialBlock.Cancel();
			}

			// Token: 0x04002EDA RID: 11994
			private static MaterialPropertyBlock l_hSharedPropertyBlock = new MaterialPropertyBlock();

			// Token: 0x04002EDB RID: 11995
			private static MaterialPropertyBlock l_hTempMaterialPropertyBlock = new MaterialPropertyBlock();

			// Token: 0x04002EDC RID: 11996
			private static Renderer l_hCurrentRenderer = null;

			// Token: 0x04002EDD RID: 11997
			private static int l_nCurrentMaterialIndex = -1;
		}
	}
}
