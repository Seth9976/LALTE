using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding.Util
{
	// Token: 0x020000C8 RID: 200
	public class RetainedGizmos
	{
		// Token: 0x06000881 RID: 2177 RVA: 0x000396B0 File Offset: 0x000378B0
		public GraphGizmoHelper GetSingleFrameGizmoHelper(AstarPath active)
		{
			RetainedGizmos.Hasher hasher = default(RetainedGizmos.Hasher);
			hasher.AddHash(Time.realtimeSinceStartup.GetHashCode());
			this.Draw(hasher);
			return this.GetGizmoHelper(active, hasher);
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x000396E9 File Offset: 0x000378E9
		public GraphGizmoHelper GetGizmoHelper(AstarPath active, RetainedGizmos.Hasher hasher)
		{
			GraphGizmoHelper graphGizmoHelper = ObjectPool<GraphGizmoHelper>.Claim();
			graphGizmoHelper.Init(active, hasher, this);
			return graphGizmoHelper;
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x000396F9 File Offset: 0x000378F9
		private void PoolMesh(Mesh mesh)
		{
			mesh.Clear();
			this.cachedMeshes.Push(mesh);
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0003970D File Offset: 0x0003790D
		private Mesh GetMesh()
		{
			if (this.cachedMeshes.Count > 0)
			{
				return this.cachedMeshes.Pop();
			}
			return new Mesh
			{
				hideFlags = HideFlags.DontSave
			};
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x00039736 File Offset: 0x00037936
		public bool HasCachedMesh(RetainedGizmos.Hasher hasher)
		{
			return this.existingHashes.Contains(hasher.Hash);
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x0003974A File Offset: 0x0003794A
		public bool Draw(RetainedGizmos.Hasher hasher)
		{
			this.usedHashes.Add(hasher.Hash);
			return this.HasCachedMesh(hasher);
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00039768 File Offset: 0x00037968
		public void DrawExisting()
		{
			for (int i = 0; i < this.meshes.Count; i++)
			{
				this.usedHashes.Add(this.meshes[i].hash);
			}
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x000397A8 File Offset: 0x000379A8
		public void FinalizeDraw()
		{
			this.RemoveUnusedMeshes(this.meshes);
			Plane[] array = GeometryUtility.CalculateFrustumPlanes(Camera.current);
			if (this.surfaceMaterial == null || this.lineMaterial == null)
			{
				return;
			}
			for (int i = 0; i <= 1; i++)
			{
				Material material = ((i == 0) ? this.surfaceMaterial : this.lineMaterial);
				for (int j = 0; j < material.passCount; j++)
				{
					material.SetPass(j);
					for (int k = 0; k < this.meshes.Count; k++)
					{
						if (this.meshes[k].lines == (material == this.lineMaterial) && GeometryUtility.TestPlanesAABB(array, this.meshes[k].mesh.bounds))
						{
							Graphics.DrawMeshNow(this.meshes[k].mesh, Matrix4x4.identity);
						}
					}
				}
			}
			this.usedHashes.Clear();
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x000398AC File Offset: 0x00037AAC
		public void ClearCache()
		{
			this.usedHashes.Clear();
			this.RemoveUnusedMeshes(this.meshes);
			while (this.cachedMeshes.Count > 0)
			{
				global::UnityEngine.Object.DestroyImmediate(this.cachedMeshes.Pop());
			}
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x000398E8 File Offset: 0x00037AE8
		private void RemoveUnusedMeshes(List<RetainedGizmos.MeshWithHash> meshList)
		{
			int i = 0;
			int num = 0;
			while (i < meshList.Count)
			{
				if (num == meshList.Count)
				{
					num--;
					meshList.RemoveAt(num);
				}
				else if (this.usedHashes.Contains(meshList[num].hash))
				{
					meshList[i] = meshList[num];
					i++;
					num++;
				}
				else
				{
					this.PoolMesh(meshList[num].mesh);
					this.existingHashes.Remove(meshList[num].hash);
					num++;
				}
			}
		}

		// Token: 0x040004FA RID: 1274
		private List<RetainedGizmos.MeshWithHash> meshes = new List<RetainedGizmos.MeshWithHash>();

		// Token: 0x040004FB RID: 1275
		private HashSet<ulong> usedHashes = new HashSet<ulong>();

		// Token: 0x040004FC RID: 1276
		private HashSet<ulong> existingHashes = new HashSet<ulong>();

		// Token: 0x040004FD RID: 1277
		private Stack<Mesh> cachedMeshes = new Stack<Mesh>();

		// Token: 0x040004FE RID: 1278
		public Material surfaceMaterial;

		// Token: 0x040004FF RID: 1279
		public Material lineMaterial;

		// Token: 0x0200014F RID: 335
		public struct Hasher
		{
			// Token: 0x06000AD4 RID: 2772 RVA: 0x00043C88 File Offset: 0x00041E88
			public Hasher(AstarPath active)
			{
				this.hash = 0UL;
				this.debugData = active.debugPathData;
				this.includePathSearchInfo = this.debugData != null && (active.debugMode == GraphDebugMode.F || active.debugMode == GraphDebugMode.G || active.debugMode == GraphDebugMode.H || active.showSearchTree);
				this.includeAreaInfo = active.debugMode == GraphDebugMode.Areas;
				this.AddHash((int)active.debugMode);
				this.AddHash(active.debugFloor.GetHashCode());
				this.AddHash(active.debugRoof.GetHashCode());
				this.AddHash(AstarColor.ColorHash());
			}

			// Token: 0x06000AD5 RID: 2773 RVA: 0x00043D26 File Offset: 0x00041F26
			public void AddHash(int hash)
			{
				this.hash = (1572869UL * this.hash) ^ (ulong)((long)hash);
			}

			// Token: 0x06000AD6 RID: 2774 RVA: 0x00043D40 File Offset: 0x00041F40
			public void HashNode(GraphNode node)
			{
				this.AddHash(node.GetGizmoHashCode());
				if (this.includeAreaInfo)
				{
					this.AddHash((int)node.Area);
				}
				if (this.includePathSearchInfo)
				{
					PathNode pathNode = this.debugData.GetPathNode(node.NodeIndex);
					this.AddHash((int)pathNode.pathID);
					this.AddHash((pathNode.pathID == this.debugData.PathID) ? 1 : 0);
					this.AddHash((int)pathNode.F);
				}
			}

			// Token: 0x17000182 RID: 386
			// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x00043DBC File Offset: 0x00041FBC
			public ulong Hash
			{
				get
				{
					return this.hash;
				}
			}

			// Token: 0x04000784 RID: 1924
			private ulong hash;

			// Token: 0x04000785 RID: 1925
			private bool includePathSearchInfo;

			// Token: 0x04000786 RID: 1926
			private bool includeAreaInfo;

			// Token: 0x04000787 RID: 1927
			private PathHandler debugData;
		}

		// Token: 0x02000150 RID: 336
		public class Builder : IAstarPooledObject
		{
			// Token: 0x06000AD8 RID: 2776 RVA: 0x00043DC4 File Offset: 0x00041FC4
			public void DrawMesh(RetainedGizmos gizmos, Vector3[] vertices, List<int> triangles, Color[] colors)
			{
				Mesh mesh = gizmos.GetMesh();
				mesh.vertices = vertices;
				mesh.SetTriangles(triangles, 0);
				mesh.colors = colors;
				mesh.UploadMeshData(false);
				this.meshes.Add(mesh);
			}

			// Token: 0x06000AD9 RID: 2777 RVA: 0x00043E04 File Offset: 0x00042004
			public void DrawWireCube(GraphTransform tr, Bounds bounds, Color color)
			{
				Vector3 min = bounds.min;
				Vector3 max = bounds.max;
				this.DrawLine(tr.Transform(new Vector3(min.x, min.y, min.z)), tr.Transform(new Vector3(max.x, min.y, min.z)), color);
				this.DrawLine(tr.Transform(new Vector3(max.x, min.y, min.z)), tr.Transform(new Vector3(max.x, min.y, max.z)), color);
				this.DrawLine(tr.Transform(new Vector3(max.x, min.y, max.z)), tr.Transform(new Vector3(min.x, min.y, max.z)), color);
				this.DrawLine(tr.Transform(new Vector3(min.x, min.y, max.z)), tr.Transform(new Vector3(min.x, min.y, min.z)), color);
				this.DrawLine(tr.Transform(new Vector3(min.x, max.y, min.z)), tr.Transform(new Vector3(max.x, max.y, min.z)), color);
				this.DrawLine(tr.Transform(new Vector3(max.x, max.y, min.z)), tr.Transform(new Vector3(max.x, max.y, max.z)), color);
				this.DrawLine(tr.Transform(new Vector3(max.x, max.y, max.z)), tr.Transform(new Vector3(min.x, max.y, max.z)), color);
				this.DrawLine(tr.Transform(new Vector3(min.x, max.y, max.z)), tr.Transform(new Vector3(min.x, max.y, min.z)), color);
				this.DrawLine(tr.Transform(new Vector3(min.x, min.y, min.z)), tr.Transform(new Vector3(min.x, max.y, min.z)), color);
				this.DrawLine(tr.Transform(new Vector3(max.x, min.y, min.z)), tr.Transform(new Vector3(max.x, max.y, min.z)), color);
				this.DrawLine(tr.Transform(new Vector3(max.x, min.y, max.z)), tr.Transform(new Vector3(max.x, max.y, max.z)), color);
				this.DrawLine(tr.Transform(new Vector3(min.x, min.y, max.z)), tr.Transform(new Vector3(min.x, max.y, max.z)), color);
			}

			// Token: 0x06000ADA RID: 2778 RVA: 0x00044130 File Offset: 0x00042330
			public void DrawLine(Vector3 start, Vector3 end, Color color)
			{
				this.lines.Add(start);
				this.lines.Add(end);
				Color32 color2 = color;
				this.lineColors.Add(color2);
				this.lineColors.Add(color2);
			}

			// Token: 0x06000ADB RID: 2779 RVA: 0x00044174 File Offset: 0x00042374
			public void Submit(RetainedGizmos gizmos, RetainedGizmos.Hasher hasher)
			{
				this.SubmitLines(gizmos, hasher.Hash);
				this.SubmitMeshes(gizmos, hasher.Hash);
			}

			// Token: 0x06000ADC RID: 2780 RVA: 0x00044194 File Offset: 0x00042394
			private void SubmitMeshes(RetainedGizmos gizmos, ulong hash)
			{
				for (int i = 0; i < this.meshes.Count; i++)
				{
					gizmos.meshes.Add(new RetainedGizmos.MeshWithHash
					{
						hash = hash,
						mesh = this.meshes[i],
						lines = false
					});
					gizmos.existingHashes.Add(hash);
				}
			}

			// Token: 0x06000ADD RID: 2781 RVA: 0x000441FC File Offset: 0x000423FC
			private void SubmitLines(RetainedGizmos gizmos, ulong hash)
			{
				int num = (this.lines.Count + 32766 - 1) / 32766;
				for (int i = 0; i < num; i++)
				{
					int num2 = 32766 * i;
					int num3 = Mathf.Min(num2 + 32766, this.lines.Count);
					int num4 = num3 - num2;
					List<Vector3> list = ListPool<Vector3>.Claim(num4 * 2);
					List<Color32> list2 = ListPool<Color32>.Claim(num4 * 2);
					List<Vector3> list3 = ListPool<Vector3>.Claim(num4 * 2);
					List<Vector2> list4 = ListPool<Vector2>.Claim(num4 * 2);
					List<int> list5 = ListPool<int>.Claim(num4 * 3);
					for (int j = num2; j < num3; j++)
					{
						Vector3 vector = this.lines[j];
						list.Add(vector);
						list.Add(vector);
						Color32 color = this.lineColors[j];
						list2.Add(color);
						list2.Add(color);
						list4.Add(new Vector2(0f, 0f));
						list4.Add(new Vector2(1f, 0f));
					}
					for (int k = num2; k < num3; k += 2)
					{
						Vector3 vector2 = this.lines[k + 1] - this.lines[k];
						list3.Add(vector2);
						list3.Add(vector2);
						list3.Add(vector2);
						list3.Add(vector2);
					}
					int l = 0;
					int num5 = 0;
					while (l < num4 * 3)
					{
						list5.Add(num5);
						list5.Add(num5 + 1);
						list5.Add(num5 + 2);
						list5.Add(num5 + 1);
						list5.Add(num5 + 3);
						list5.Add(num5 + 2);
						l += 6;
						num5 += 4;
					}
					Mesh mesh = gizmos.GetMesh();
					mesh.SetVertices(list);
					mesh.SetTriangles(list5, 0);
					mesh.SetColors(list2);
					mesh.SetNormals(list3);
					mesh.SetUVs(0, list4);
					mesh.UploadMeshData(false);
					ListPool<Vector3>.Release(ref list);
					ListPool<Color32>.Release(ref list2);
					ListPool<Vector3>.Release(ref list3);
					ListPool<Vector2>.Release(ref list4);
					ListPool<int>.Release(ref list5);
					gizmos.meshes.Add(new RetainedGizmos.MeshWithHash
					{
						hash = hash,
						mesh = mesh,
						lines = true
					});
					gizmos.existingHashes.Add(hash);
				}
			}

			// Token: 0x06000ADE RID: 2782 RVA: 0x0004445F File Offset: 0x0004265F
			void IAstarPooledObject.OnEnterPool()
			{
				this.lines.Clear();
				this.lineColors.Clear();
				this.meshes.Clear();
			}

			// Token: 0x04000788 RID: 1928
			private List<Vector3> lines = new List<Vector3>();

			// Token: 0x04000789 RID: 1929
			private List<Color32> lineColors = new List<Color32>();

			// Token: 0x0400078A RID: 1930
			private List<Mesh> meshes = new List<Mesh>();
		}

		// Token: 0x02000151 RID: 337
		private struct MeshWithHash
		{
			// Token: 0x0400078B RID: 1931
			public ulong hash;

			// Token: 0x0400078C RID: 1932
			public Mesh mesh;

			// Token: 0x0400078D RID: 1933
			public bool lines;
		}
	}
}
