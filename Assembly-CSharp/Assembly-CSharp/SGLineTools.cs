using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000074 RID: 116
public class SGLineTools
{
	// Token: 0x06000502 RID: 1282 RVA: 0x0001FE8C File Offset: 0x0001E08C
	public static bool PointOnLine(Vector3 v0, Vector3 v1, Vector3 vPoint, float fEpsilon = 0.01f)
	{
		Vector3 vector = v1 - v0;
		float magnitude = vector.magnitude;
		vector /= magnitude;
		float num = Vector3.Dot(vPoint - v0, vector);
		return num >= 0f && num <= magnitude && (vPoint - (v0 + vector * num)).magnitude < fEpsilon;
	}

	// Token: 0x06000503 RID: 1283 RVA: 0x0001FEEC File Offset: 0x0001E0EC
	public static bool PointOnLine(Vector3 v0, Vector3 v1, Vector3 vPoint, float fEpsilon, out float fNormalizedDistance)
	{
		Vector3 vector = v1 - v0;
		float magnitude = vector.magnitude;
		vector /= magnitude;
		float num = Vector3.Dot(vPoint - v0, vector);
		fNormalizedDistance = num / magnitude;
		return num >= 0f && num <= magnitude && (vPoint - (v0 + vector * num)).magnitude < fEpsilon;
	}

	// Token: 0x06000504 RID: 1284 RVA: 0x0001FF54 File Offset: 0x0001E154
	public static Vector3 ClosestPointOnLine(Vector3 v0, Vector3 v1, Vector3 vPoint)
	{
		Vector3 vector = v1 - v0;
		float magnitude = vector.magnitude;
		vector /= magnitude;
		float num = Vector3.Dot(vPoint - v0, vector);
		if (num <= 0f)
		{
			return v0;
		}
		if (num >= magnitude)
		{
			return v1;
		}
		return v0 + vector * num;
	}

	// Token: 0x06000505 RID: 1285 RVA: 0x0001FFA4 File Offset: 0x0001E1A4
	public static Vector3 ClosestPointOnLine(Vector3 v0, Vector3 v1, Vector3 vDirection, float fLength, Vector3 vPoint)
	{
		float num = Vector3.Dot(vPoint - v0, vDirection);
		if (num <= 0f)
		{
			return v0;
		}
		if (num >= fLength)
		{
			return v1;
		}
		return v0 + vDirection * num;
	}

	// Token: 0x06000506 RID: 1286 RVA: 0x0001FFDD File Offset: 0x0001E1DD
	public static float DistanceToLine(Vector3 v0, Vector3 v1, Vector3 vPoint)
	{
		return Vector3.Distance(SGLineTools.ClosestPointOnLine(v0, v1, vPoint), vPoint);
	}

	// Token: 0x06000507 RID: 1287 RVA: 0x0001FFF0 File Offset: 0x0001E1F0
	public static bool LineSegmentIntersection(Vector2 vLineAStart, Vector2 vLineAEnd, Vector2 vLineBStart, Vector2 vLineBEnd)
	{
		Vector2 vector = vLineAEnd - vLineAStart;
		Vector2 vector2 = vLineBStart - vLineBEnd;
		Vector2 vector3 = vLineAStart - vLineBStart;
		float num = vector2.y * vector3.x - vector2.x * vector3.y;
		float num2 = vector.x * vector3.y - vector.y * vector3.x;
		float num3 = vector.y * vector2.x - vector.x * vector2.y;
		if (num3 == 0f)
		{
			return false;
		}
		if (num3 > 0f)
		{
			if (num < 0f || num > num3 || num2 < 0f || num2 > num3)
			{
				return false;
			}
		}
		else if (num > 0f || num < num3 || num2 > 0f || num2 < num3)
		{
			return false;
		}
		return true;
	}

	// Token: 0x06000508 RID: 1288 RVA: 0x000200BC File Offset: 0x0001E2BC
	public static void GetLineListMeshData<LineType>(List<LineType> hLines, List<Vector3> hVertices, List<int> hIndices, float fWeldEpsilon = 0.01f) where LineType : SGLineTools.Line
	{
		int i = 0;
		int count = hLines.Count;
		while (i < count)
		{
			hIndices.Add(SGLineTools.AddToVertexList(hLines[i].m_v0, hVertices, fWeldEpsilon));
			hIndices.Add(SGLineTools.AddToVertexList(hLines[i].m_v1, hVertices, fWeldEpsilon));
			i++;
		}
	}

	// Token: 0x06000509 RID: 1289 RVA: 0x00020118 File Offset: 0x0001E318
	public static int MergeLineList<LineType>(List<LineType> hLineList) where LineType : SGLineTools.Line
	{
		int num = 0;
		bool flag = true;
		while (flag)
		{
			flag = false;
			for (int i = 0; i < hLineList.Count; i++)
			{
				int num2 = SGLineTools.MergeLines<LineType>(i, hLineList);
				flag |= num2 != 0;
				num += num2;
			}
		}
		return num;
	}

	// Token: 0x0600050A RID: 1290 RVA: 0x00020158 File Offset: 0x0001E358
	private static int MergeLines<LineType>(int nCompareIndex, List<LineType> hLines) where LineType : SGLineTools.Line
	{
		int num = 0;
		LineType lineType = hLines[nCompareIndex];
		for (int i = hLines.Count - 1; i > nCompareIndex; i--)
		{
			if (lineType.Merge(hLines[i]))
			{
				hLines.RemoveAt(i);
				num++;
			}
		}
		return num;
	}

	// Token: 0x0600050B RID: 1291 RVA: 0x000201A8 File Offset: 0x0001E3A8
	public static int AddToVertexList(Vector3 vVector, List<Vector3> hVertices, float fWeldEpsilon)
	{
		int i = 0;
		int count = hVertices.Count;
		while (i < count)
		{
			if ((hVertices[i] - vVector).magnitude < fWeldEpsilon)
			{
				return i;
			}
			i++;
		}
		hVertices.Add(vVector);
		return hVertices.Count - 1;
	}

	// Token: 0x0600050C RID: 1292 RVA: 0x000201F4 File Offset: 0x0001E3F4
	public static void CreasePolygon(List<Vector3> hPoints, float fCrease, bool bClosed = false)
	{
		int num = hPoints.Count;
		if (bClosed)
		{
			num--;
		}
		if (num < 3 || fCrease == 0f)
		{
			return;
		}
		if (num > 2)
		{
			float num2 = 0.2f;
			float num3 = Mathf.Abs(fCrease);
			for (float num4 = 0f; num4 < num3; num4 += num2)
			{
				float num5 = Mathf.Min(0.2f, num3 - num4) * Mathf.Sign(fCrease);
				int i = 0;
				int num6 = num;
				while (i < num6)
				{
					int num7 = i;
					int num8 = (num7 + 1) % num;
					int num9 = ((i > 0) ? (i - 1) : (num - 1));
					int num10 = i;
					int num11 = (num8 + 1) % num;
					int num12 = num8;
					Vector3 vector;
					Vector3 vector2;
					hPoints.GetMultiple(num7, out vector, num8, out vector2);
					Vector3 vector3;
					Vector3 vector4;
					hPoints.GetMultiple(num9, out vector3, num10, out vector4);
					Vector3 vector5;
					Vector3 vector6;
					hPoints.GetMultiple(num11, out vector5, num12, out vector6);
					Vector3 normalized = (vector2 - vector).normalized;
					Vector3 normalized2 = (vector4 - vector3).normalized;
					Vector3 normalized3 = (vector6 - vector5).normalized;
					Vector3 vector7 = Vector3.Cross(normalized, Vector3.up);
					Vector3 vector8 = Vector3.Lerp(vector + vector7 * num5, vector2 + vector7 * num5, 0.5f);
					Plane plane = new Plane(vector7, vector8);
					Ray ray = new Ray(vector3, normalized2);
					float num13;
					if (plane.Raycast(ray, out num13))
					{
						hPoints[num7] = vector3 + normalized2 * num13;
						ray.origin = vector5;
						ray.direction = normalized3;
						if (plane.Raycast(ray, out num13))
						{
							hPoints[num8] = vector5 + normalized3 * num13;
						}
					}
					i++;
				}
			}
			if (bClosed)
			{
				hPoints[num] = hPoints[0];
			}
		}
	}

	// Token: 0x02000264 RID: 612
	public class Line
	{
		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06001BCF RID: 7119 RVA: 0x000E457C File Offset: 0x000E277C
		public Vector3 Direction
		{
			get
			{
				return (this.m_v1 - this.m_v0).normalized;
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06001BD0 RID: 7120 RVA: 0x000E45A4 File Offset: 0x000E27A4
		public float Length
		{
			get
			{
				return (this.m_v1 - this.m_v0).magnitude;
			}
		}

		// Token: 0x06001BD1 RID: 7121 RVA: 0x000E45CA File Offset: 0x000E27CA
		public Line(Vector3 v0, Vector3 v1)
		{
			this.m_v0 = v0;
			this.m_v1 = v1;
		}

		// Token: 0x06001BD2 RID: 7122 RVA: 0x000E45E0 File Offset: 0x000E27E0
		public bool Compare(SGLineTools.Line hOtherLine)
		{
			if ((hOtherLine.m_v0 - this.m_v0).magnitude < 0.01f)
			{
				return (hOtherLine.m_v1 - this.m_v1).magnitude < 0.01f;
			}
			return (hOtherLine.m_v0 - this.m_v1).magnitude < 0.01f && (hOtherLine.m_v1 - this.m_v0).magnitude < 0.01f;
		}

		// Token: 0x06001BD3 RID: 7123 RVA: 0x000E4670 File Offset: 0x000E2870
		public Vector3 GetInterpolated(float t)
		{
			return this.m_v0 + this.Direction * (this.Length * t);
		}

		// Token: 0x06001BD4 RID: 7124 RVA: 0x000E4690 File Offset: 0x000E2890
		public bool PointOnLine(Vector3 vPoint, float fEpsilon)
		{
			float num = Vector3.Dot(vPoint - this.m_v0, this.Direction);
			return num >= 0f && num <= this.Length && (vPoint - (this.m_v0 + this.Direction * num)).magnitude < fEpsilon;
		}

		// Token: 0x06001BD5 RID: 7125 RVA: 0x000E46F0 File Offset: 0x000E28F0
		public bool Merge(SGLineTools.Line hOtherLine)
		{
			Vector3 vector = hOtherLine.m_v0 - this.m_v0;
			Vector3 vector2 = hOtherLine.m_v1 - this.m_v0;
			Vector3 vector3 = hOtherLine.m_v0 - this.m_v1;
			Vector3 vector4 = hOtherLine.m_v1 - this.m_v1;
			bool flag = false;
			if (vector.magnitude < 0.01f)
			{
				if (Vector3.Angle(this.Direction, -hOtherLine.Direction) < 1f)
				{
					this.m_v0 = hOtherLine.m_v1;
					flag = true;
				}
			}
			else if (vector2.magnitude < 0.01f)
			{
				if (Vector3.Angle(this.Direction, hOtherLine.Direction) < 1f)
				{
					this.m_v0 = hOtherLine.m_v0;
					flag = true;
				}
			}
			else if (vector3.magnitude < 0.01f)
			{
				if (Vector3.Angle(this.Direction, hOtherLine.Direction) < 1f)
				{
					this.m_v1 = hOtherLine.m_v1;
					flag = true;
				}
			}
			else if (vector4.magnitude < 0.01f && Vector3.Angle(this.Direction, -hOtherLine.Direction) < 1f)
			{
				this.m_v1 = hOtherLine.m_v0;
				flag = true;
			}
			return flag;
		}

		// Token: 0x040021C8 RID: 8648
		public Vector3 m_v0;

		// Token: 0x040021C9 RID: 8649
		public Vector3 m_v1;

		// Token: 0x040021CA RID: 8650
		private const float EPSILON = 0.01f;
	}

	// Token: 0x02000265 RID: 613
	public class IndexedLine
	{
		// Token: 0x06001BD6 RID: 7126 RVA: 0x000E4837 File Offset: 0x000E2A37
		public IndexedLine(int nIndex0, int nIndex1, List<Vector3> hVertices)
		{
			this.m_nIndex0 = nIndex0;
			this.m_nIndex1 = nIndex1;
			this.m_hVertices = hVertices;
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06001BD7 RID: 7127 RVA: 0x000E4854 File Offset: 0x000E2A54
		// (set) Token: 0x06001BD8 RID: 7128 RVA: 0x000E4867 File Offset: 0x000E2A67
		public Vector3 m_v0
		{
			get
			{
				return this.m_hVertices[this.m_nIndex0];
			}
			set
			{
				this.m_hVertices[this.m_nIndex0] = value;
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06001BD9 RID: 7129 RVA: 0x000E487B File Offset: 0x000E2A7B
		// (set) Token: 0x06001BDA RID: 7130 RVA: 0x000E488E File Offset: 0x000E2A8E
		public Vector3 m_v1
		{
			get
			{
				return this.m_hVertices[this.m_nIndex1];
			}
			set
			{
				this.m_hVertices[this.m_nIndex1] = value;
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06001BDB RID: 7131 RVA: 0x000E48A2 File Offset: 0x000E2AA2
		public int Index0
		{
			get
			{
				return this.m_nIndex0;
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06001BDC RID: 7132 RVA: 0x000E48AA File Offset: 0x000E2AAA
		public int Index1
		{
			get
			{
				return this.m_nIndex1;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06001BDD RID: 7133 RVA: 0x000E48B4 File Offset: 0x000E2AB4
		public Vector3 Direction
		{
			get
			{
				return (this.m_v1 - this.m_v0).normalized;
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06001BDE RID: 7134 RVA: 0x000E48DC File Offset: 0x000E2ADC
		public float Length
		{
			get
			{
				return (this.m_v1 - this.m_v0).magnitude;
			}
		}

		// Token: 0x06001BDF RID: 7135 RVA: 0x000E4902 File Offset: 0x000E2B02
		public void SetLength(float fNewLength)
		{
			this.m_v1 = this.m_v0 + this.Direction * fNewLength;
		}

		// Token: 0x06001BE0 RID: 7136 RVA: 0x000E4921 File Offset: 0x000E2B21
		public Vector3 GetInterpolated(float t)
		{
			return this.m_v0 + this.Direction * (this.Length * t);
		}

		// Token: 0x06001BE1 RID: 7137 RVA: 0x000E4944 File Offset: 0x000E2B44
		public void MakeSortedLink(SGLineTools.IndexedLine hNextLine)
		{
			if (hNextLine.m_nIndex0 != this.m_nIndex1)
			{
				int nIndex = hNextLine.m_nIndex0;
				hNextLine.m_nIndex0 = hNextLine.m_nIndex1;
				hNextLine.m_nIndex1 = nIndex;
			}
		}

		// Token: 0x06001BE2 RID: 7138 RVA: 0x000E4979 File Offset: 0x000E2B79
		public bool IsLinked(SGLineTools.IndexedLine hOtherSegment)
		{
			return hOtherSegment.m_nIndex0 == this.m_nIndex0 || hOtherSegment.m_nIndex0 == this.m_nIndex1 || hOtherSegment.m_nIndex1 == this.m_nIndex0 || hOtherSegment.m_nIndex1 == this.m_nIndex1;
		}

		// Token: 0x040021CB RID: 8651
		private int m_nIndex0;

		// Token: 0x040021CC RID: 8652
		private int m_nIndex1;

		// Token: 0x040021CD RID: 8653
		private readonly List<Vector3> m_hVertices;
	}

	// Token: 0x02000266 RID: 614
	public class IndexedLinePolygonCollection
	{
		// Token: 0x06001BE3 RID: 7139 RVA: 0x000E49B5 File Offset: 0x000E2BB5
		private IndexedLinePolygonCollection()
		{
		}

		// Token: 0x06001BE4 RID: 7140 RVA: 0x000E49BD File Offset: 0x000E2BBD
		public static SGLineTools.IndexedLinePolygonCollection CreateFromVertexBufferData(List<Vector3> hVertices, List<int> hIndices)
		{
			SGLineTools.IndexedLinePolygonCollection indexedLinePolygonCollection = new SGLineTools.IndexedLinePolygonCollection();
			indexedLinePolygonCollection.m_hVertices = hVertices;
			indexedLinePolygonCollection.m_hIndices = hIndices;
			indexedLinePolygonCollection.Init();
			indexedLinePolygonCollection.UpdateBounds();
			return indexedLinePolygonCollection;
		}

		// Token: 0x06001BE5 RID: 7141 RVA: 0x000E49E0 File Offset: 0x000E2BE0
		public static SGLineTools.IndexedLinePolygonCollection CreateFromLineList(List<SGLineTools.Line> hLines)
		{
			SGLineTools.IndexedLinePolygonCollection indexedLinePolygonCollection = new SGLineTools.IndexedLinePolygonCollection();
			indexedLinePolygonCollection.m_hVertices = new List<Vector3>();
			indexedLinePolygonCollection.m_hIndices = new List<int>();
			int i = 0;
			int count = hLines.Count;
			while (i < count)
			{
				Vector3 v = hLines[i].m_v0;
				Vector3 v2 = hLines[i].m_v1;
				int num = indexedLinePolygonCollection.m_hVertices.IndexOf(v);
				if (num == -1)
				{
					num = indexedLinePolygonCollection.m_hVertices.Count;
					indexedLinePolygonCollection.m_hVertices.Add(v);
				}
				indexedLinePolygonCollection.m_hIndices.Add(num);
				num = indexedLinePolygonCollection.m_hVertices.IndexOf(v2);
				if (num == -1)
				{
					num = indexedLinePolygonCollection.m_hVertices.Count;
					indexedLinePolygonCollection.m_hVertices.Add(v2);
				}
				indexedLinePolygonCollection.m_hIndices.Add(num);
				i++;
			}
			indexedLinePolygonCollection.Init();
			indexedLinePolygonCollection.UpdateBounds();
			return indexedLinePolygonCollection;
		}

		// Token: 0x06001BE6 RID: 7142 RVA: 0x000E4AC0 File Offset: 0x000E2CC0
		public void UpdateBounds()
		{
			if (this.m_hPolygons.Count == 0)
			{
				this.m_bounds.min = (this.m_bounds.max = Vector3.zero);
				return;
			}
			int i = 0;
			int count = this.m_hPolygons.Count;
			while (i < count)
			{
				this.m_hPolygons[i].UpdateBounds();
				if (i == 0)
				{
					this.m_bounds = this.m_hPolygons[i].m_bounds;
				}
				else
				{
					this.m_bounds.Encapsulate(this.m_hPolygons[i].m_bounds);
				}
				i++;
			}
		}

		// Token: 0x06001BE7 RID: 7143 RVA: 0x000E4B5C File Offset: 0x000E2D5C
		public void AppendVertexData(List<Vector3> hVertices, List<Vector2> hUVs, List<int> hIndices)
		{
			int count = hVertices.Count;
			hVertices.AddRange(this.m_hVertices);
			int i = 0;
			int count2 = this.m_hIndices.Count;
			while (i < count2)
			{
				hIndices.Add(this.m_hIndices[i] + count);
				i++;
			}
		}

		// Token: 0x06001BE8 RID: 7144 RVA: 0x000E4BA8 File Offset: 0x000E2DA8
		private SGLineTools.IndexedLinePolygon AddPolygon(SGLineTools.IndexedLine hFirstPoint = null)
		{
			SGLineTools.IndexedLinePolygon indexedLinePolygon = new SGLineTools.IndexedLinePolygon();
			this.m_hPolygons.Add(indexedLinePolygon);
			if (hFirstPoint != null)
			{
				indexedLinePolygon.Add(hFirstPoint);
			}
			return indexedLinePolygon;
		}

		// Token: 0x06001BE9 RID: 7145 RVA: 0x000E4BD4 File Offset: 0x000E2DD4
		public int FindPolygonIndexFromPoint(Vector3 vPoint, float fEpsilon = 0.01f)
		{
			int i = 0;
			int count = this.m_hPolygons.Count;
			while (i < count)
			{
				SGLineTools.IndexedLinePolygon indexedLinePolygon = this.m_hPolygons[i];
				Bounds bounds = indexedLinePolygon.m_bounds;
				bounds.Expand(1f);
				if (bounds.Contains(vPoint))
				{
					foreach (SGLineTools.IndexedLine indexedLine in indexedLinePolygon.m_hLines)
					{
						if ((indexedLine.m_v0 - vPoint).magnitude < fEpsilon)
						{
							return i;
						}
						if ((indexedLine.m_v1 - vPoint).magnitude < fEpsilon)
						{
							return i;
						}
					}
				}
				i++;
			}
			return -1;
		}

		// Token: 0x06001BEA RID: 7146 RVA: 0x000E4CAC File Offset: 0x000E2EAC
		private void Init()
		{
			List<SGLineTools.IndexedLine> list = new List<SGLineTools.IndexedLine>();
			int i = 0;
			int count = this.m_hIndices.Count;
			while (i < count)
			{
				list.Add(new SGLineTools.IndexedLine(this.m_hIndices[i], this.m_hIndices[i + 1], this.m_hVertices));
				i += 2;
			}
			this.m_hPolygons = new List<SGLineTools.IndexedLinePolygon>();
			SGLineTools.IndexedLine indexedLine = list.PopAtIndex(0);
			SGLineTools.IndexedLinePolygon indexedLinePolygon = this.AddPolygon(indexedLine);
			bool flag = true;
			while (list.Count > 0)
			{
				int num = SGLineTools.IndexedLinePolygonCollection.FindNextLine(list, indexedLine, flag);
				if (num == -1)
				{
					flag = true;
					indexedLine = list.PopAtIndex(0);
					indexedLinePolygon = this.AddPolygon(indexedLine);
				}
				else
				{
					SGLineTools.IndexedLine indexedLine2 = list.PopAtIndex(num);
					indexedLine.MakeSortedLink(indexedLine2);
					indexedLine = indexedLine2;
					indexedLinePolygon.Add(indexedLine);
					flag = false;
				}
			}
		}

		// Token: 0x06001BEB RID: 7147 RVA: 0x000E4D74 File Offset: 0x000E2F74
		private static int FindNextLine(List<SGLineTools.IndexedLine> hLinePool, SGLineTools.IndexedLine hLine, bool bOnlyCheckIndex1)
		{
			int i = 0;
			int count = hLinePool.Count;
			while (i < count)
			{
				if (bOnlyCheckIndex1)
				{
					if (hLine.Index1 == hLinePool[i].Index0 || hLine.Index1 == hLinePool[i].Index1)
					{
						return i;
					}
				}
				else if (hLine.IsLinked(hLinePool[i]))
				{
					return i;
				}
				i++;
			}
			return -1;
		}

		// Token: 0x040021CE RID: 8654
		private List<Vector3> m_hVertices;

		// Token: 0x040021CF RID: 8655
		private List<int> m_hIndices;

		// Token: 0x040021D0 RID: 8656
		public List<SGLineTools.IndexedLinePolygon> m_hPolygons;

		// Token: 0x040021D1 RID: 8657
		public Bounds m_bounds;
	}

	// Token: 0x02000267 RID: 615
	public class IndexedLinePolygon
	{
		// Token: 0x06001BEC RID: 7148 RVA: 0x000E4DD4 File Offset: 0x000E2FD4
		public void UpdateBounds()
		{
			if (this.m_hLines.Count == 0)
			{
				this.m_bounds.min = (this.m_bounds.max = Vector3.zero);
				return;
			}
			this.m_bounds.min = (this.m_bounds.max = this.m_hLines[0].m_v0);
			this.m_bounds.Encapsulate(this.m_hLines[0].m_v1);
			int i = 1;
			int count = this.m_hLines.Count;
			while (i < count)
			{
				this.m_bounds.Encapsulate(this.m_hLines[i].m_v0);
				this.m_bounds.Encapsulate(this.m_hLines[i].m_v1);
				i++;
			}
		}

		// Token: 0x06001BED RID: 7149 RVA: 0x000E4EA3 File Offset: 0x000E30A3
		public bool IsValidPolygon()
		{
			return this.m_bIsValidPolygon;
		}

		// Token: 0x06001BEE RID: 7150 RVA: 0x000E4EAC File Offset: 0x000E30AC
		public void Add(SGLineTools.IndexedLine hLineSegment)
		{
			this.m_hLines.Add(hLineSegment);
			if (this.m_hLines.Count > 1)
			{
				this.m_bIsValidPolygon = this.m_hLines[0].Index0 == this.m_hLines[this.m_hLines.Count - 1].Index1;
			}
		}

		// Token: 0x040021D2 RID: 8658
		public List<SGLineTools.IndexedLine> m_hLines = new List<SGLineTools.IndexedLine>();

		// Token: 0x040021D3 RID: 8659
		public Bounds m_bounds;

		// Token: 0x040021D4 RID: 8660
		private bool m_bIsValidPolygon;
	}
}
