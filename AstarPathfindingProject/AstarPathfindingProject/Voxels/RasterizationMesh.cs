using System;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding.Voxels
{
	// Token: 0x0200009D RID: 157
	public class RasterizationMesh
	{
		// Token: 0x06000737 RID: 1847 RVA: 0x0002CD39 File Offset: 0x0002AF39
		public RasterizationMesh()
		{
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x0002CD44 File Offset: 0x0002AF44
		public RasterizationMesh(Vector3[] vertices, int[] triangles, Bounds bounds)
		{
			this.matrix = Matrix4x4.identity;
			this.vertices = vertices;
			this.numVertices = vertices.Length;
			this.triangles = triangles;
			this.numTriangles = triangles.Length;
			this.bounds = bounds;
			this.original = null;
			this.area = 0;
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x0002CD98 File Offset: 0x0002AF98
		public RasterizationMesh(Vector3[] vertices, int[] triangles, Bounds bounds, Matrix4x4 matrix)
		{
			this.matrix = matrix;
			this.vertices = vertices;
			this.numVertices = vertices.Length;
			this.triangles = triangles;
			this.numTriangles = triangles.Length;
			this.bounds = bounds;
			this.original = null;
			this.area = 0;
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x0002CDE8 File Offset: 0x0002AFE8
		public void RecalculateBounds()
		{
			Bounds bounds = new Bounds(this.matrix.MultiplyPoint3x4(this.vertices[0]), Vector3.zero);
			for (int i = 1; i < this.numVertices; i++)
			{
				bounds.Encapsulate(this.matrix.MultiplyPoint3x4(this.vertices[i]));
			}
			this.bounds = bounds;
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x0002CE4E File Offset: 0x0002B04E
		public void Pool()
		{
			if (this.pool)
			{
				ArrayPool<int>.Release(ref this.triangles, false);
				ArrayPool<Vector3>.Release(ref this.vertices, false);
			}
		}

		// Token: 0x0400043F RID: 1087
		public MeshFilter original;

		// Token: 0x04000440 RID: 1088
		public int area;

		// Token: 0x04000441 RID: 1089
		public Vector3[] vertices;

		// Token: 0x04000442 RID: 1090
		public int[] triangles;

		// Token: 0x04000443 RID: 1091
		public int numVertices;

		// Token: 0x04000444 RID: 1092
		public int numTriangles;

		// Token: 0x04000445 RID: 1093
		public Bounds bounds;

		// Token: 0x04000446 RID: 1094
		public Matrix4x4 matrix;

		// Token: 0x04000447 RID: 1095
		public bool pool;
	}
}
