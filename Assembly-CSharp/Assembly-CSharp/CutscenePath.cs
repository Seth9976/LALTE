using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000F1 RID: 241
[Serializable]
public class CutscenePath
{
	// Token: 0x06000BC2 RID: 3010 RVA: 0x00054D27 File Offset: 0x00052F27
	public int GetNumSections()
	{
		return Mathf.Max(this.points.Count - 2, 0);
	}

	// Token: 0x06000BC3 RID: 3011 RVA: 0x00054D3C File Offset: 0x00052F3C
	public Vector3 GetPathEndDirection(int nIndex)
	{
		if (nIndex < 0)
		{
			nIndex = this.points.Count - 2;
		}
		if (nIndex < 0 || nIndex >= this.points.Count - 1)
		{
			return Vector3.forward;
		}
		CutscenePath.PathPoint pathPoint = this.points[nIndex];
		CutscenePath.PathPoint pathPoint2 = this.points[nIndex + 1];
		return SGHelpers.Curves.CubicHermitNormalizedTangent(pathPoint.position, pathPoint.tangent, pathPoint2.position, pathPoint2.tangent, 1f).normalized;
	}

	// Token: 0x06000BC4 RID: 3012 RVA: 0x00054DBC File Offset: 0x00052FBC
	public Vector3 GetPathEndPosition(int nIndex)
	{
		if (nIndex < 0)
		{
			nIndex = this.points.Count - 2;
		}
		if (nIndex < 0 || nIndex >= this.points.Count - 1)
		{
			return Vector3.zero;
		}
		return this.points[nIndex + 1].position;
	}

	// Token: 0x06000BC5 RID: 3013 RVA: 0x00054E09 File Offset: 0x00053009
	public float GetSectionLength(int nIndex)
	{
		if (nIndex < 0)
		{
			return this.length;
		}
		if (nIndex >= this.points.Count - 1)
		{
			return 0f;
		}
		return this.points[nIndex].length;
	}

	// Token: 0x06000BC6 RID: 3014 RVA: 0x00054E40 File Offset: 0x00053040
	public bool GetCurveFromSection(int nIndex, out Vector3 vPositionA, out Vector3 vTangentA, out Vector3 vPositionB, out Vector3 vTangentB, out float fLength)
	{
		int count = this.points.Count;
		if (nIndex < 0 || nIndex >= count - 1)
		{
			vPositionA = Vector3.zero;
			vPositionB = Vector3.zero;
			vTangentA = Vector3.forward;
			vTangentB = Vector3.forward;
			fLength = 0f;
			if (count == 1)
			{
				vPositionA = (vPositionB = this.points[0].position);
			}
			return true;
		}
		CutscenePath.PathPoint pathPoint = this.points[nIndex];
		CutscenePath.PathPoint pathPoint2 = this.points[nIndex + 1];
		vPositionA = pathPoint.position;
		vTangentA = pathPoint.tangent;
		vPositionB = pathPoint2.position;
		vTangentB = pathPoint2.tangent;
		fLength = pathPoint.length;
		return true;
	}

	// Token: 0x06000BC7 RID: 3015 RVA: 0x00054F18 File Offset: 0x00053118
	public void GetCurveParamsFromDistance(float fDistance, out Vector3 vPositionA, out Vector3 vTangentA, out Vector3 vPositionB, out Vector3 vTangentB, out float fCurveLerp)
	{
		int count = this.points.Count;
		if (count < 2)
		{
			vPositionA = Vector3.zero;
			vPositionB = Vector3.zero;
			vTangentA = Vector3.forward;
			vTangentB = Vector3.forward;
			if (count == 1)
			{
				vPositionA = (vPositionB = this.points[0].position);
			}
			fCurveLerp = 0f;
			return;
		}
		int num = 0;
		for (int i = count - 2; i >= 0; i--)
		{
			if (fDistance >= this.points[i].startDistance)
			{
				num = i;
				break;
			}
		}
		CutscenePath.PathPoint pathPoint = this.points[num];
		CutscenePath.PathPoint pathPoint2 = this.points[num + 1];
		fCurveLerp = Mathf.InverseLerp(pathPoint.startDistance, pathPoint.startDistance + pathPoint.length, fDistance);
		vPositionA = pathPoint.position;
		vTangentA = pathPoint.tangent;
		vPositionB = pathPoint2.position;
		vTangentB = pathPoint2.tangent;
		fCurveLerp = SGHelpers.Curves.GetCubicHermitLinearLerpValueEstimate(vPositionA, vTangentA, vPositionB, vTangentB, fCurveLerp);
	}

	// Token: 0x06000BC8 RID: 3016 RVA: 0x00055050 File Offset: 0x00053250
	public void GetCurveParamsFromLerp(float fLerp, out Vector3 vPositionA, out Vector3 vTangentA, out Vector3 vPositionB, out Vector3 vTangentB, out float fCurveLerp)
	{
		this.GetCurveParamsFromDistance(this.length * fLerp, out vPositionA, out vTangentA, out vPositionB, out vTangentB, out fCurveLerp);
	}

	// Token: 0x06000BC9 RID: 3017 RVA: 0x00055068 File Offset: 0x00053268
	public void GetValuesFromDistance(out Vector3 vPosition, out Vector3 vTangent, float fDistance)
	{
		Vector3 vector;
		Vector3 vector2;
		Vector3 vector3;
		Vector3 vector4;
		float num;
		this.GetCurveParamsFromDistance(fDistance, out vector, out vector2, out vector3, out vector4, out num);
		vPosition = SGHelpers.Curves.CubicHermitNormalized(vector, vector2, vector3, vector4, num);
		vTangent = SGHelpers.Curves.CubicHermitNormalizedTangent(vector, vector2, vector3, vector4, num);
	}

	// Token: 0x06000BCA RID: 3018 RVA: 0x000550A8 File Offset: 0x000532A8
	public void GetValuesFromLerp(out Vector3 vPosition, out Vector3 vTangent, float fPathLerp)
	{
		Vector3 vector;
		Vector3 vector2;
		Vector3 vector3;
		Vector3 vector4;
		float num;
		this.GetCurveParamsFromLerp(fPathLerp, out vector, out vector2, out vector3, out vector4, out num);
		vPosition = SGHelpers.Curves.CubicHermitNormalized(vector, vector2, vector3, vector4, num);
		vTangent = SGHelpers.Curves.CubicHermitNormalizedTangent(vector, vector2, vector3, vector4, num);
	}

	// Token: 0x06000BCB RID: 3019 RVA: 0x000550E8 File Offset: 0x000532E8
	public void CalculateLength()
	{
		this.length = 0f;
		int i = 0;
		int num = this.points.Count - 1;
		while (i < num)
		{
			this.length += this.points[i].length;
			i++;
		}
	}

	// Token: 0x04000CD8 RID: 3288
	public string name;

	// Token: 0x04000CD9 RID: 3289
	public string identifierName;

	// Token: 0x04000CDA RID: 3290
	public float length;

	// Token: 0x04000CDB RID: 3291
	public List<CutscenePath.PathPoint> points;

	// Token: 0x02000318 RID: 792
	[Serializable]
	public struct PathPoint
	{
		// Token: 0x0400257C RID: 9596
		public Vector3 position;

		// Token: 0x0400257D RID: 9597
		public Vector3 tangent;

		// Token: 0x0400257E RID: 9598
		public float startDistance;

		// Token: 0x0400257F RID: 9599
		public float length;
	}
}
