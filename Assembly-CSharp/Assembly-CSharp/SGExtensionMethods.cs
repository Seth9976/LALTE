using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000053 RID: 83
public static class SGExtensionMethods
{
	// Token: 0x060002DC RID: 732 RVA: 0x00014800 File Offset: 0x00012A00
	public static Bounds Transform(this Bounds bounds, Matrix4x4 mMatrix)
	{
		Vector3 min = bounds.min;
		Vector3 max = bounds.max;
		SGExtensionMethods.l_vPointCache[0] = min;
		SGExtensionMethods.l_vPointCache[1] = max;
		SGExtensionMethods.l_vPointCache[2] = new Vector3(min.x, min.y, max.z);
		SGExtensionMethods.l_vPointCache[3] = new Vector3(min.x, max.y, min.z);
		SGExtensionMethods.l_vPointCache[4] = new Vector3(max.x, min.y, min.z);
		SGExtensionMethods.l_vPointCache[5] = new Vector3(min.x, max.y, max.z);
		SGExtensionMethods.l_vPointCache[6] = new Vector3(max.x, min.y, max.z);
		SGExtensionMethods.l_vPointCache[7] = new Vector3(max.x, max.y, min.z);
		return GeometryUtility.CalculateBounds(SGExtensionMethods.l_vPointCache, mMatrix);
	}

	// Token: 0x060002DD RID: 733 RVA: 0x0001490C File Offset: 0x00012B0C
	public static void MultiplyPoint4x3_Array(this Matrix4x4 mMatrix, Vector3[] hPointsInOut)
	{
		int i = 0;
		int num = hPointsInOut.Length;
		while (i < num)
		{
			hPointsInOut[i] = mMatrix.MultiplyPoint3x4(hPointsInOut[i]);
			i++;
		}
	}

	// Token: 0x060002DE RID: 734 RVA: 0x00014940 File Offset: 0x00012B40
	public static void MultiplyPoint4x3_List(this Matrix4x4 mMatrix, List<Vector3> hPointsInOut)
	{
		int i = 0;
		int count = hPointsInOut.Count;
		while (i < count)
		{
			hPointsInOut[i] = mMatrix.MultiplyPoint3x4(hPointsInOut[i]);
			i++;
		}
	}

	// Token: 0x060002DF RID: 735 RVA: 0x00014975 File Offset: 0x00012B75
	public static Vector2 TopLeft(this Rect hRect)
	{
		return new Vector2(hRect.xMin, hRect.yMin);
	}

	// Token: 0x060002E0 RID: 736 RVA: 0x0001498A File Offset: 0x00012B8A
	public static Rect ScaleSizeBy(this Rect hRect, float fScale)
	{
		return hRect.ScaleSizeBy(fScale, hRect.center);
	}

	// Token: 0x060002E1 RID: 737 RVA: 0x0001499C File Offset: 0x00012B9C
	public static Rect ScaleSizeBy(this Rect hRect, float fScale, Vector2 vPivotPoint)
	{
		Rect rect = hRect;
		rect.x -= vPivotPoint.x;
		rect.y -= vPivotPoint.y;
		rect.xMin *= fScale;
		rect.xMax *= fScale;
		rect.yMin *= fScale;
		rect.yMax *= fScale;
		rect.x += vPivotPoint.x;
		rect.y += vPivotPoint.y;
		return rect;
	}

	// Token: 0x060002E2 RID: 738 RVA: 0x00014A38 File Offset: 0x00012C38
	public static Rect ScaleSizeBy(this Rect hRect, Vector2 vScale)
	{
		return hRect.ScaleSizeBy(vScale, hRect.center);
	}

	// Token: 0x060002E3 RID: 739 RVA: 0x00014A48 File Offset: 0x00012C48
	public static Rect ScaleSizeBy(this Rect hRect, Vector2 vScale, Vector2 vPivotPoint)
	{
		Rect rect = hRect;
		rect.x -= vPivotPoint.x;
		rect.y -= vPivotPoint.y;
		rect.xMin *= vScale.x;
		rect.xMax *= vScale.x;
		rect.yMin *= vScale.y;
		rect.yMax *= vScale.y;
		rect.x += vPivotPoint.x;
		rect.y += vPivotPoint.y;
		return rect;
	}

	// Token: 0x060002E4 RID: 740 RVA: 0x00014AF8 File Offset: 0x00012CF8
	public static Vector2 ExtRotate(this Vector2 vVector, float fAngle)
	{
		float num = 0.017453292f * fAngle;
		float num2 = Mathf.Sin(num);
		float num3 = Mathf.Cos(num);
		Vector2 vector;
		vector.x = vVector.x * num3 - vVector.y * num2;
		vector.y = vVector.x * num2 + vVector.y * num3;
		return vector;
	}

	// Token: 0x060002E5 RID: 741 RVA: 0x00014B4C File Offset: 0x00012D4C
	public static void ExtRotateInPlace(this Vector2 vVector, float fAngle)
	{
		float num = 0.017453292f * fAngle;
		float num2 = Mathf.Sin(num);
		float num3 = Mathf.Cos(num);
		Vector2 vector = vVector;
		vVector.x = vector.x * num3 - vector.y * num2;
		vVector.y = vector.x * num2 + vector.y * num3;
	}

	// Token: 0x060002E6 RID: 742 RVA: 0x00014BA0 File Offset: 0x00012DA0
	public static Vector2 Ext_ClampLength(this Vector2 vVector, float fLength)
	{
		float magnitude = vVector.magnitude;
		if (magnitude > 0f && magnitude > fLength)
		{
			vVector *= fLength / magnitude;
		}
		return vVector;
	}

	// Token: 0x060002E7 RID: 743 RVA: 0x00014BCD File Offset: 0x00012DCD
	public static Vector2 ExtAbs(this Vector2 vVector)
	{
		return new Vector2(Mathf.Abs(vVector.x), Mathf.Abs(vVector.y));
	}

	// Token: 0x060002E8 RID: 744 RVA: 0x00014BEA File Offset: 0x00012DEA
	public static void ExtSwap(this Vector2 vVector, ref Vector2 vOtherVector)
	{
		Vector2 vector = vOtherVector;
		vOtherVector = vVector;
		vVector = vector;
	}

	// Token: 0x060002E9 RID: 745 RVA: 0x00014BFB File Offset: 0x00012DFB
	public static void ExtSwap(this Vector3 vVector, ref Vector3 vOtherVector)
	{
		Vector3 vector = vOtherVector;
		vOtherVector = vVector;
		vVector = vector;
	}

	// Token: 0x060002EA RID: 746 RVA: 0x00014C0C File Offset: 0x00012E0C
	public static Vector3 ExtAbs(this Vector3 vVector)
	{
		return new Vector3(Mathf.Abs(vVector.x), Mathf.Abs(vVector.y), Mathf.Abs(vVector.z));
	}

	// Token: 0x060002EB RID: 747 RVA: 0x00014C34 File Offset: 0x00012E34
	public static bool AddUnique<T>(this List<T> hList, T item)
	{
		bool flag = !hList.Contains(item);
		if (flag)
		{
			hList.Add(item);
		}
		return flag;
	}

	// Token: 0x060002EC RID: 748 RVA: 0x00014C4C File Offset: 0x00012E4C
	public static bool AddRangeUnique<T>(this List<T> hList, List<T> hAddItems)
	{
		bool flag = false;
		int i = 0;
		int count = hAddItems.Count;
		while (i < count)
		{
			flag |= hList.AddUnique(hAddItems[i]);
			i++;
		}
		return flag;
	}

	// Token: 0x060002ED RID: 749 RVA: 0x00014C80 File Offset: 0x00012E80
	public static bool RemoveRange<T>(this List<T> hList, List<T> hRemoveItems)
	{
		bool flag = false;
		int i = 0;
		int count = hRemoveItems.Count;
		while (i < count)
		{
			flag |= hList.Remove(hRemoveItems[i]);
			i++;
		}
		return flag;
	}

	// Token: 0x060002EE RID: 750 RVA: 0x00014CB3 File Offset: 0x00012EB3
	public static void GetMultiple<T>(this List<T> hList, int nIndex0, out T t0, int nIndex1, out T t1)
	{
		t0 = hList[nIndex0];
		t1 = hList[nIndex1];
	}

	// Token: 0x060002EF RID: 751 RVA: 0x00014CD0 File Offset: 0x00012ED0
	public static void GetMultiple<T>(this List<T> hList, int nIndex0, out T t0, int nIndex1, out T t1, int nIndex2, out T t2)
	{
		t0 = hList[nIndex0];
		t1 = hList[nIndex1];
		t2 = hList[nIndex2];
	}

	// Token: 0x060002F0 RID: 752 RVA: 0x00014CFC File Offset: 0x00012EFC
	public static int GetItemCount(this List<int> hList, int item)
	{
		int num = 0;
		for (int i = 0; i < hList.Count; i++)
		{
			if (hList[i] == item)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x060002F1 RID: 753 RVA: 0x00014D2C File Offset: 0x00012F2C
	public static int GetItemCount<T>(this List<T> hList, T item) where T : class
	{
		int num = 0;
		for (int i = 0; i < hList.Count; i++)
		{
			if (hList[i].Equals(item))
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x060002F2 RID: 754 RVA: 0x00014D6C File Offset: 0x00012F6C
	public static void Shuffle<T>(this IList<T> list)
	{
		int i = list.Count;
		while (i > 1)
		{
			i--;
			int num = global::UnityEngine.Random.Range(0, i + 1);
			T t = list[num];
			list[num] = list[i];
			list[i] = t;
		}
	}

	// Token: 0x060002F3 RID: 755 RVA: 0x00014DB4 File Offset: 0x00012FB4
	public static bool RemoveCyclicAt<T>(this List<T> hList, int nIndex)
	{
		if (nIndex != -1)
		{
			int num = hList.Count - 1;
			if (num != nIndex)
			{
				hList[nIndex] = hList[num];
			}
			hList.RemoveAt(num);
		}
		return nIndex != -1;
	}

	// Token: 0x060002F4 RID: 756 RVA: 0x00014DEE File Offset: 0x00012FEE
	public static bool RemoveCyclic<T>(this List<T> hList, T item)
	{
		return hList.RemoveCyclicAt(hList.IndexOf(item));
	}

	// Token: 0x060002F5 RID: 757 RVA: 0x00014DFD File Offset: 0x00012FFD
	public static T PopAtIndex<T>(this List<T> hList, int nIndex)
	{
		T t = hList[nIndex];
		hList.RemoveAt(nIndex);
		return t;
	}

	// Token: 0x060002F6 RID: 758 RVA: 0x00014E0D File Offset: 0x0001300D
	public static T PopCyclicAtIndex<T>(this List<T> hList, int nIndex)
	{
		T t = hList[nIndex];
		hList.RemoveCyclicAt(nIndex);
		return t;
	}

	// Token: 0x060002F7 RID: 759 RVA: 0x00014E20 File Offset: 0x00013020
	public static void AddRange<T>(this HashSet<T> hHashSet, List<T> hList)
	{
		int i = 0;
		int count = hList.Count;
		while (i < count)
		{
			hHashSet.Add(hList[i]);
			i++;
		}
	}

	// Token: 0x060002F8 RID: 760 RVA: 0x00014E50 File Offset: 0x00013050
	public static ComponentType GetOrAddComponent<ComponentType>(this Component hComponent) where ComponentType : Component
	{
		ComponentType componentType;
		if (!hComponent.TryGetComponent<ComponentType>(out componentType))
		{
			componentType = hComponent.gameObject.AddComponent<ComponentType>();
		}
		return componentType;
	}

	// Token: 0x060002F9 RID: 761 RVA: 0x00014E74 File Offset: 0x00013074
	public static ComponentType GetOrAddComponent<ComponentType>(this GameObject hComponent) where ComponentType : Component
	{
		ComponentType componentType;
		if (!hComponent.TryGetComponent<ComponentType>(out componentType))
		{
			componentType = hComponent.AddComponent<ComponentType>();
		}
		return componentType;
	}

	// Token: 0x060002FA RID: 762 RVA: 0x00014E93 File Offset: 0x00013093
	public static int Ext_GetNumSharedMaterials(this Renderer hRenderer)
	{
		hRenderer.GetSharedMaterials(SGExtensionMethods.l_hMaterialCache);
		int count = SGExtensionMethods.l_hMaterialCache.Count;
		SGExtensionMethods.l_hMaterialCache.Clear();
		return count;
	}

	// Token: 0x060002FB RID: 763 RVA: 0x00014EB4 File Offset: 0x000130B4
	public static int Ext_GetSharedMaterials(this Renderer hRenderer, List<Material> hMaterials)
	{
		hRenderer.GetSharedMaterials(hMaterials);
		return hMaterials.Count;
	}

	// Token: 0x060002FC RID: 764 RVA: 0x00014EC3 File Offset: 0x000130C3
	public static Animator ExtGetAnimator(this GameObject hGameObject)
	{
		return hGameObject.GetComponent<Animator>();
	}

	// Token: 0x060002FD RID: 765 RVA: 0x00014ECB File Offset: 0x000130CB
	public static Renderer ExtGetRenderer(this GameObject hGameObject)
	{
		return hGameObject.GetComponent<Renderer>();
	}

	// Token: 0x060002FE RID: 766 RVA: 0x00014ED3 File Offset: 0x000130D3
	public static MeshFilter ExtGetMeshFilter(this GameObject hGameObject)
	{
		return hGameObject.GetComponent<MeshFilter>();
	}

	// Token: 0x060002FF RID: 767 RVA: 0x00014EDB File Offset: 0x000130DB
	public static void Ext_SetKeepAnimatorStateOnDisable(this Animator hAnimator, bool bValue)
	{
		hAnimator.keepAnimatorStateOnDisable = bValue;
	}

	// Token: 0x06000300 RID: 768 RVA: 0x00014EE4 File Offset: 0x000130E4
	public static void Ext_ForceUpdate(this Animator hAnimator, float fDeltaTime)
	{
		AnimatorCullingMode cullingMode = hAnimator.cullingMode;
		hAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		hAnimator.Update(fDeltaTime);
		hAnimator.cullingMode = cullingMode;
	}

	// Token: 0x06000301 RID: 769 RVA: 0x00014F10 File Offset: 0x00013110
	public static bool ExtCompare(this AnimationCurve hThisCurve, AnimationCurve hOtherCurve)
	{
		if (hThisCurve == null || hOtherCurve == null || hThisCurve.length != hOtherCurve.length)
		{
			return false;
		}
		int length = hThisCurve.length;
		for (int i = 0; i < length; i++)
		{
			if (Mathf.Abs(hThisCurve[i].time - hOtherCurve[i].time) >= 0.001f || Mathf.Abs(hThisCurve[i].value - hOtherCurve[i].value) >= 0.001f || Mathf.Abs(hThisCurve[i].inTangent - hOtherCurve[i].inTangent) >= 0.001f || Mathf.Abs(hThisCurve[i].outTangent - hOtherCurve[i].outTangent) >= 0.001f)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000302 RID: 770 RVA: 0x00014FFE File Offset: 0x000131FE
	public static float ExtEvaluateNormalized(this AnimationCurve hThisCurve, float fAnimationLength, float fTime)
	{
		if (fAnimationLength <= 0f)
		{
			return hThisCurve.Evaluate(1f);
		}
		return hThisCurve.Evaluate(fTime / fAnimationLength);
	}

	// Token: 0x06000303 RID: 771 RVA: 0x00015020 File Offset: 0x00013220
	public static void Write(this BinaryWriter hBinaryWriter, AnimationCurve hAnimCurve)
	{
		int num = ((hAnimCurve != null) ? hAnimCurve.length : 0);
		hBinaryWriter.Write(num);
		for (int i = 0; i < num; i++)
		{
			Keyframe keyframe = hAnimCurve[i];
			hBinaryWriter.Write(keyframe.time);
			hBinaryWriter.Write(keyframe.value);
			hBinaryWriter.Write(keyframe.inTangent);
			hBinaryWriter.Write(keyframe.outTangent);
		}
	}

	// Token: 0x06000304 RID: 772 RVA: 0x0001508C File Offset: 0x0001328C
	public static AnimationCurve ReadAnimationCurve(this BinaryReader hBinaryReader)
	{
		AnimationCurve animationCurve = new AnimationCurve();
		int num = hBinaryReader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			animationCurve.AddKey(new Keyframe(hBinaryReader.ReadSingle(), hBinaryReader.ReadSingle(), hBinaryReader.ReadSingle(), hBinaryReader.ReadSingle()));
		}
		return animationCurve;
	}

	// Token: 0x06000305 RID: 773 RVA: 0x000150D7 File Offset: 0x000132D7
	public static void Write(this BinaryWriter hBinaryWriter, Vector3 vVector)
	{
		hBinaryWriter.Write(vVector.x);
		hBinaryWriter.Write(vVector.y);
		hBinaryWriter.Write(vVector.z);
	}

	// Token: 0x06000306 RID: 774 RVA: 0x000150FD File Offset: 0x000132FD
	public static Vector3 ReadVector3(this BinaryReader hBinaryReader)
	{
		return new Vector3(hBinaryReader.ReadSingle(), hBinaryReader.ReadSingle(), hBinaryReader.ReadSingle());
	}

	// Token: 0x06000307 RID: 775 RVA: 0x00015116 File Offset: 0x00013316
	public static void Write(this BinaryWriter hBinaryWriter, Color cColor)
	{
		hBinaryWriter.Write(cColor.r);
		hBinaryWriter.Write(cColor.g);
		hBinaryWriter.Write(cColor.b);
		hBinaryWriter.Write(cColor.a);
	}

	// Token: 0x06000308 RID: 776 RVA: 0x00015148 File Offset: 0x00013348
	public static Color ReadColor(this BinaryReader hBinaryReader)
	{
		return new Color(hBinaryReader.ReadSingle(), hBinaryReader.ReadSingle(), hBinaryReader.ReadSingle(), hBinaryReader.ReadSingle());
	}

	// Token: 0x06000309 RID: 777 RVA: 0x00015167 File Offset: 0x00013367
	public static void Write(this BinaryWriter hBinaryWriter, Quaternion vQuaternion)
	{
		hBinaryWriter.Write(vQuaternion.x);
		hBinaryWriter.Write(vQuaternion.y);
		hBinaryWriter.Write(vQuaternion.z);
		hBinaryWriter.Write(vQuaternion.w);
	}

	// Token: 0x0600030A RID: 778 RVA: 0x00015199 File Offset: 0x00013399
	public static Quaternion ReadQuaternion(this BinaryReader hBinaryReader)
	{
		return new Quaternion(hBinaryReader.ReadSingle(), hBinaryReader.ReadSingle(), hBinaryReader.ReadSingle(), hBinaryReader.ReadSingle());
	}

	// Token: 0x04000525 RID: 1317
	private static Vector3[] l_vPointCache = new Vector3[8];

	// Token: 0x04000526 RID: 1318
	private static List<Material> l_hMaterialCache = new List<Material>(16);
}
