using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200003B RID: 59
[ExecuteInEditMode]
[DisallowMultipleComponent]
public class SGLineMesh : MonoBehaviour
{
	// Token: 0x06000234 RID: 564 RVA: 0x00012594 File Offset: 0x00010794
	private void OnEnable()
	{
		if (this.m_hNonSerializedMesh == null)
		{
			this.UpdateMesh();
			MeshFilter meshFilter;
			if (base.TryGetComponent<MeshFilter>(out meshFilter))
			{
				meshFilter.sharedMesh = this.m_hNonSerializedMesh;
			}
		}
	}

	// Token: 0x06000235 RID: 565 RVA: 0x000125CB File Offset: 0x000107CB
	public void OnDestroy()
	{
		SGHelpers.SmartDestroy<Mesh>(ref this.m_hNonSerializedMesh);
	}

	// Token: 0x06000236 RID: 566 RVA: 0x000125D8 File Offset: 0x000107D8
	private List<Vector3> GetCreasedVertices()
	{
		if (this.crease == 0f || this.points.Count < 3)
		{
			return this.points;
		}
		SGLineMesh.l_hGetCreasedVerticesWorkCache.Clear();
		SGLineMesh.l_hGetCreasedVerticesSharedResultList.Clear();
		List<Vector3> list = SGLineMesh.l_hGetCreasedVerticesSharedResultList;
		bool flag = false;
		int i = 0;
		int count = this.points.Count;
		while (i < count)
		{
			if (this.points[i] == SGLineMesh.NEW_LINE_VECTOR)
			{
				flag = true;
				if (SGLineMesh.l_hGetCreasedVerticesWorkCache[0] == SGLineMesh.l_hGetCreasedVerticesWorkCache[SGLineMesh.l_hGetCreasedVerticesWorkCache.Count - 1])
				{
					SGLineTools.CreasePolygon(SGLineMesh.l_hGetCreasedVerticesWorkCache, this.crease, true);
				}
				list.AddRange(SGLineMesh.l_hGetCreasedVerticesWorkCache);
				list.Add(SGLineMesh.NEW_LINE_VECTOR);
				SGLineMesh.l_hGetCreasedVerticesWorkCache.Clear();
			}
			else
			{
				SGLineMesh.l_hGetCreasedVerticesWorkCache.Add(this.points[i]);
			}
			i++;
		}
		if (SGLineMesh.l_hGetCreasedVerticesWorkCache.Count != 0)
		{
			if (flag)
			{
				if (SGLineMesh.l_hGetCreasedVerticesWorkCache[0] == SGLineMesh.l_hGetCreasedVerticesWorkCache[SGLineMesh.l_hGetCreasedVerticesWorkCache.Count - 1])
				{
					SGLineTools.CreasePolygon(SGLineMesh.l_hGetCreasedVerticesWorkCache, this.crease, true);
				}
			}
			else if (this.closedMesh)
			{
				SGLineTools.CreasePolygon(SGLineMesh.l_hGetCreasedVerticesWorkCache, this.crease, false);
			}
			list.AddRange(SGLineMesh.l_hGetCreasedVerticesWorkCache);
			SGLineMesh.l_hGetCreasedVerticesWorkCache.Clear();
		}
		return list;
	}

	// Token: 0x06000237 RID: 567 RVA: 0x00012748 File Offset: 0x00010948
	public void UpdateMesh()
	{
		if (this.m_hNonSerializedMesh == null)
		{
			this.m_hNonSerializedMesh = new Mesh();
		}
		this.m_hNonSerializedMesh.Clear();
		if (this.points.Count == 0)
		{
			return;
		}
		List<int> l_hIntList = SGHelpers.SharedLists.l_hIntList;
		l_hIntList.Clear();
		List<Vector3> creasedVertices = this.GetCreasedVertices();
		if (this.points.Count == 1)
		{
			l_hIntList.Add(0);
			l_hIntList.Add(0);
		}
		else
		{
			int i = 0;
			int num = creasedVertices.Count - 1;
			while (i < num)
			{
				if (creasedVertices[i].x != -1000000f && creasedVertices[i + 1].x != -1000000f)
				{
					l_hIntList.Add(i);
					l_hIntList.Add(i + 1);
				}
				i++;
			}
			if (this.closedMesh && creasedVertices.Count > 1)
			{
				l_hIntList.Add(creasedVertices.Count - 1);
				l_hIntList.Add(0);
			}
		}
		this.m_hNonSerializedMesh.SetVertices(creasedVertices);
		this.m_hNonSerializedMesh.SetIndices(l_hIntList, MeshTopology.Lines, 0, true, 0);
		this.m_hNonSerializedMesh.UploadMeshData(false);
		l_hIntList.Clear();
	}

	// Token: 0x040004BF RID: 1215
	public const float NEW_LINE_VALUE = -1000000f;

	// Token: 0x040004C0 RID: 1216
	public static readonly Vector3 NEW_LINE_VECTOR = new Vector3(-1000000f, 0f, 0f);

	// Token: 0x040004C1 RID: 1217
	private Mesh m_hNonSerializedMesh;

	// Token: 0x040004C2 RID: 1218
	public Mesh serializedMesh;

	// Token: 0x040004C3 RID: 1219
	public List<Vector3> points = new List<Vector3>(4);

	// Token: 0x040004C4 RID: 1220
	public int lineMeshVersion;

	// Token: 0x040004C5 RID: 1221
	public float editorSnapping = 0.25f;

	// Token: 0x040004C6 RID: 1222
	public float crease;

	// Token: 0x040004C7 RID: 1223
	public bool closedMesh;

	// Token: 0x040004C8 RID: 1224
	private static List<Vector3> l_hGetCreasedVerticesWorkCache = new List<Vector3>();

	// Token: 0x040004C9 RID: 1225
	private static List<Vector3> l_hGetCreasedVerticesSharedResultList = new List<Vector3>();
}
