using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000161 RID: 353
public class RoomWallPolygon : MonoBehaviour
{
	// Token: 0x0600114B RID: 4427 RVA: 0x0008E4C1 File Offset: 0x0008C6C1
	public void Awake()
	{
		if (this.points.Count > 1)
		{
			this.BuildGameObject();
		}
	}

	// Token: 0x0600114C RID: 4428 RVA: 0x0008E4D8 File Offset: 0x0008C6D8
	public void BuildGameObject()
	{
		RoomWallPolygon.l_hTempVertices.Clear();
		RoomWallPolygon.l_hTempIndices.Clear();
		this.UpdateCollisionMesh();
		GameObject gameObject = new GameObject(base.name + "_wall");
		gameObject.layer = LayerMask.NameToLayer("Wall");
		gameObject.AddComponent<MeshCollider>().sharedMesh = this.collisionMesh;
		gameObject.transform.SetParent(base.transform, false);
	}

	// Token: 0x0600114D RID: 4429 RVA: 0x0008E548 File Offset: 0x0008C748
	public void UpdateCollisionMesh()
	{
		if (this.points.Count < 2)
		{
			if (this.collisionMesh != null)
			{
				this.collisionMesh.Clear();
			}
			return;
		}
		if (this.collisionMesh == null)
		{
			this.collisionMesh = new Mesh();
			this.collisionMesh.name = base.name + "_wallmesh";
		}
		RoomWallPolygon.l_hTempWallVertices.Clear();
		RoomWallPolygon.l_hTempWallVertices.AddRange(this.points);
		List<Vector3> list = RoomWallPolygon.l_hTempWallVertices;
		SGLineTools.CreasePolygon(list, this.crease, false);
		int num = (this.closedMesh ? list.Count : (list.Count - 1));
		int i = 0;
		int num2 = num;
		while (i < num2)
		{
			Vector3 vector = list[i];
			Vector3 vector2 = list[(i + 1) % list.Count];
			Vector3 vector3 = vector2 + Vector3.up * this.height;
			Vector3 vector4 = vector + Vector3.up * this.height;
			RoomWallPolygon.l_hTempIndices.Add(RoomWallPolygon.InsertVertex(vector, RoomWallPolygon.l_hTempVertices));
			RoomWallPolygon.l_hTempIndices.Add(RoomWallPolygon.InsertVertex(vector2, RoomWallPolygon.l_hTempVertices));
			RoomWallPolygon.l_hTempIndices.Add(RoomWallPolygon.InsertVertex(vector4, RoomWallPolygon.l_hTempVertices));
			RoomWallPolygon.l_hTempIndices.Add(RoomWallPolygon.InsertVertex(vector2, RoomWallPolygon.l_hTempVertices));
			RoomWallPolygon.l_hTempIndices.Add(RoomWallPolygon.InsertVertex(vector3, RoomWallPolygon.l_hTempVertices));
			RoomWallPolygon.l_hTempIndices.Add(RoomWallPolygon.InsertVertex(vector4, RoomWallPolygon.l_hTempVertices));
			RoomWallPolygon.l_hTempIndices.Add(RoomWallPolygon.InsertVertex(vector4, RoomWallPolygon.l_hTempVertices));
			RoomWallPolygon.l_hTempIndices.Add(RoomWallPolygon.InsertVertex(vector2, RoomWallPolygon.l_hTempVertices));
			RoomWallPolygon.l_hTempIndices.Add(RoomWallPolygon.InsertVertex(vector, RoomWallPolygon.l_hTempVertices));
			RoomWallPolygon.l_hTempIndices.Add(RoomWallPolygon.InsertVertex(vector4, RoomWallPolygon.l_hTempVertices));
			RoomWallPolygon.l_hTempIndices.Add(RoomWallPolygon.InsertVertex(vector3, RoomWallPolygon.l_hTempVertices));
			RoomWallPolygon.l_hTempIndices.Add(RoomWallPolygon.InsertVertex(vector2, RoomWallPolygon.l_hTempVertices));
			i++;
		}
		this.collisionMesh.SetVertices(RoomWallPolygon.l_hTempVertices);
		this.collisionMesh.SetIndices(RoomWallPolygon.l_hTempIndices, MeshTopology.Triangles, 0, true, 0);
		this.collisionMesh.UploadMeshData(false);
	}

	// Token: 0x0600114E RID: 4430 RVA: 0x0008E78A File Offset: 0x0008C98A
	public void OnDestroy()
	{
		if (this.collisionMesh != null)
		{
			global::UnityEngine.Object.Destroy(this.collisionMesh);
		}
		this.SetBoundsDirty();
	}

	// Token: 0x0600114F RID: 4431 RVA: 0x0008E7AC File Offset: 0x0008C9AC
	private static int InsertVertex(Vector3 vVertex, List<Vector3> hVertices)
	{
		int num = hVertices.IndexOf(vVertex);
		if (num == -1)
		{
			num = hVertices.Count;
			hVertices.Add(vVertex);
		}
		return num;
	}

	// Token: 0x06001150 RID: 4432 RVA: 0x0008E7D4 File Offset: 0x0008C9D4
	public Bounds GetLocalBounds()
	{
		if (this.m_bHasCachedBounds)
		{
			return this.m_bounds;
		}
		this.m_bHasCachedBounds = true;
		if (this.points.Count > 0)
		{
			this.m_bounds.min = (this.m_bounds.max = this.points[0]);
		}
		int i = 1;
		int count = this.points.Count;
		while (i < count)
		{
			Vector3 vector = this.points[i];
			this.m_bounds.Encapsulate(vector);
			this.m_bounds.Encapsulate(vector + Vector3.up * this.height);
			i++;
		}
		return this.m_bounds;
	}

	// Token: 0x06001151 RID: 4433 RVA: 0x0008E882 File Offset: 0x0008CA82
	public void SetBoundsDirty()
	{
		this.m_bHasCachedBounds = false;
	}

	// Token: 0x04001421 RID: 5153
	public float height = 2f;

	// Token: 0x04001422 RID: 5154
	public float crease;

	// Token: 0x04001423 RID: 5155
	public List<Vector3> points = new List<Vector3>(4);

	// Token: 0x04001424 RID: 5156
	public bool closedMesh = true;

	// Token: 0x04001425 RID: 5157
	public float editorSnapping = 0.25f;

	// Token: 0x04001426 RID: 5158
	private Mesh collisionMesh;

	// Token: 0x04001427 RID: 5159
	private static List<Vector3> l_hTempVertices = new List<Vector3>(64);

	// Token: 0x04001428 RID: 5160
	private static List<int> l_hTempIndices = new List<int>(128);

	// Token: 0x04001429 RID: 5161
	private Bounds m_bounds;

	// Token: 0x0400142A RID: 5162
	private bool m_bHasCachedBounds;

	// Token: 0x0400142B RID: 5163
	private static List<Vector3> l_hTempWallVertices = new List<Vector3>();
}
