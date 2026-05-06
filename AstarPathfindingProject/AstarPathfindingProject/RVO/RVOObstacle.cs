using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding.RVO
{
	// Token: 0x020000D2 RID: 210
	public abstract class RVOObstacle : VersionedMonoBehaviour
	{
		// Token: 0x06000903 RID: 2307
		protected abstract void CreateObstacles();

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000904 RID: 2308
		protected abstract bool ExecuteInEditor { get; }

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000905 RID: 2309
		protected abstract bool LocalCoordinates { get; }

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000906 RID: 2310
		protected abstract bool StaticObstacle { get; }

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000907 RID: 2311
		protected abstract float Height { get; }

		// Token: 0x06000908 RID: 2312
		protected abstract bool AreGizmosDirty();

		// Token: 0x06000909 RID: 2313 RVA: 0x0003B53D File Offset: 0x0003973D
		public void OnDrawGizmos()
		{
			this.OnDrawGizmos(false);
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x0003B546 File Offset: 0x00039746
		public void OnDrawGizmosSelected()
		{
			this.OnDrawGizmos(true);
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x0003B550 File Offset: 0x00039750
		public void OnDrawGizmos(bool selected)
		{
			this.gizmoDrawing = true;
			Gizmos.color = new Color(0.615f, 1f, 0.06f, selected ? 1f : 0.7f);
			MovementPlane movementPlane = ((RVOSimulator.active != null) ? RVOSimulator.active.movementPlane : MovementPlane.XZ);
			Vector3 vector = ((movementPlane == MovementPlane.XZ) ? Vector3.up : (-Vector3.forward));
			if (this.gizmoVerts == null || this.AreGizmosDirty() || this._obstacleMode != this.obstacleMode)
			{
				this._obstacleMode = this.obstacleMode;
				if (this.gizmoVerts == null)
				{
					this.gizmoVerts = new List<Vector3[]>();
				}
				else
				{
					this.gizmoVerts.Clear();
				}
				this.CreateObstacles();
			}
			Matrix4x4 matrix = this.GetMatrix();
			for (int i = 0; i < this.gizmoVerts.Count; i++)
			{
				Vector3[] array = this.gizmoVerts[i];
				int j = 0;
				int num = array.Length - 1;
				while (j < array.Length)
				{
					Gizmos.DrawLine(matrix.MultiplyPoint3x4(array[j]), matrix.MultiplyPoint3x4(array[num]));
					num = j++;
				}
				if (selected)
				{
					int k = 0;
					int num2 = array.Length - 1;
					while (k < array.Length)
					{
						Vector3 vector2 = matrix.MultiplyPoint3x4(array[num2]);
						Vector3 vector3 = matrix.MultiplyPoint3x4(array[k]);
						if (movementPlane != MovementPlane.XY)
						{
							Gizmos.DrawLine(vector2 + vector * this.Height, vector3 + vector * this.Height);
							Gizmos.DrawLine(vector2, vector2 + vector * this.Height);
						}
						Vector3 vector4 = (vector2 + vector3) * 0.5f;
						Vector3 normalized = (vector3 - vector2).normalized;
						if (!(normalized == Vector3.zero))
						{
							Vector3 vector5 = Vector3.Cross(vector, normalized);
							Gizmos.DrawLine(vector4, vector4 + vector5);
							Gizmos.DrawLine(vector4 + vector5, vector4 + vector5 * 0.5f + normalized * 0.5f);
							Gizmos.DrawLine(vector4 + vector5, vector4 + vector5 * 0.5f - normalized * 0.5f);
						}
						num2 = k++;
					}
				}
			}
			this.gizmoDrawing = false;
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x0003B7D3 File Offset: 0x000399D3
		protected virtual Matrix4x4 GetMatrix()
		{
			if (!this.LocalCoordinates)
			{
				return Matrix4x4.identity;
			}
			return base.transform.localToWorldMatrix;
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x0003B7F0 File Offset: 0x000399F0
		public void OnDisable()
		{
			if (this.addedObstacles != null)
			{
				if (this.sim == null)
				{
					throw new Exception("This should not happen! Make sure you are not overriding the OnEnable function");
				}
				for (int i = 0; i < this.addedObstacles.Count; i++)
				{
					this.sim.RemoveObstacle(this.addedObstacles[i]);
				}
			}
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x0003B848 File Offset: 0x00039A48
		public void OnEnable()
		{
			if (this.addedObstacles != null)
			{
				if (this.sim == null)
				{
					throw new Exception("This should not happen! Make sure you are not overriding the OnDisable function");
				}
				for (int i = 0; i < this.addedObstacles.Count; i++)
				{
					ObstacleVertex obstacleVertex = this.addedObstacles[i];
					ObstacleVertex obstacleVertex2 = obstacleVertex;
					do
					{
						obstacleVertex.layer = this.layer;
						obstacleVertex = obstacleVertex.next;
					}
					while (obstacleVertex != obstacleVertex2);
					this.sim.AddObstacle(this.addedObstacles[i]);
				}
			}
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x0003B8C4 File Offset: 0x00039AC4
		public void Start()
		{
			this.addedObstacles = new List<ObstacleVertex>();
			this.sourceObstacles = new List<Vector3[]>();
			this.prevUpdateMatrix = this.GetMatrix();
			this.CreateObstacles();
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x0003B8F0 File Offset: 0x00039AF0
		public void Update()
		{
			Matrix4x4 matrix = this.GetMatrix();
			if (matrix != this.prevUpdateMatrix)
			{
				for (int i = 0; i < this.addedObstacles.Count; i++)
				{
					this.sim.UpdateObstacle(this.addedObstacles[i], this.sourceObstacles[i], matrix);
				}
				this.prevUpdateMatrix = matrix;
			}
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x0003B953 File Offset: 0x00039B53
		protected void FindSimulator()
		{
			if (RVOSimulator.active == null)
			{
				throw new InvalidOperationException("No RVOSimulator could be found in the scene. Please add one to any GameObject");
			}
			this.sim = RVOSimulator.active.GetSimulator();
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x0003B980 File Offset: 0x00039B80
		protected void AddObstacle(Vector3[] vertices, float height)
		{
			if (vertices == null)
			{
				throw new ArgumentNullException("Vertices Must Not Be Null");
			}
			if (height < 0f)
			{
				throw new ArgumentOutOfRangeException("Height must be non-negative");
			}
			if (vertices.Length < 2)
			{
				throw new ArgumentException("An obstacle must have at least two vertices");
			}
			if (this.sim == null)
			{
				this.FindSimulator();
			}
			if (this.gizmoDrawing)
			{
				Vector3[] array = new Vector3[vertices.Length];
				this.WindCorrectly(vertices);
				Array.Copy(vertices, array, vertices.Length);
				this.gizmoVerts.Add(array);
				return;
			}
			if (vertices.Length == 2)
			{
				this.AddObstacleInternal(vertices, height);
				return;
			}
			this.WindCorrectly(vertices);
			this.AddObstacleInternal(vertices, height);
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x0003BA1A File Offset: 0x00039C1A
		private void AddObstacleInternal(Vector3[] vertices, float height)
		{
			this.addedObstacles.Add(this.sim.AddObstacle(vertices, height, this.GetMatrix(), this.layer, true));
			this.sourceObstacles.Add(vertices);
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x0003BA50 File Offset: 0x00039C50
		private void WindCorrectly(Vector3[] vertices)
		{
			int num = 0;
			float num2 = float.PositiveInfinity;
			Matrix4x4 matrix = this.GetMatrix();
			for (int i = 0; i < vertices.Length; i++)
			{
				float x = matrix.MultiplyPoint3x4(vertices[i]).x;
				if (x < num2)
				{
					num = i;
					num2 = x;
				}
			}
			Vector3 vector = matrix.MultiplyPoint3x4(vertices[(num - 1 + vertices.Length) % vertices.Length]);
			Vector3 vector2 = matrix.MultiplyPoint3x4(vertices[num]);
			Vector3 vector3 = matrix.MultiplyPoint3x4(vertices[(num + 1) % vertices.Length]);
			MovementPlane movementPlane;
			if (this.sim != null)
			{
				movementPlane = this.sim.movementPlane;
			}
			else if (RVOSimulator.active)
			{
				movementPlane = RVOSimulator.active.movementPlane;
			}
			else
			{
				movementPlane = MovementPlane.XZ;
			}
			if (movementPlane == MovementPlane.XY)
			{
				vector.z = vector.y;
				vector2.z = vector2.y;
				vector3.z = vector3.y;
			}
			if (VectorMath.IsClockwiseXZ(vector, vector2, vector3) != (this.obstacleMode == RVOObstacle.ObstacleVertexWinding.KeepIn))
			{
				Array.Reverse<Vector3>(vertices);
			}
		}

		// Token: 0x04000553 RID: 1363
		public RVOObstacle.ObstacleVertexWinding obstacleMode;

		// Token: 0x04000554 RID: 1364
		public RVOLayer layer = RVOLayer.DefaultObstacle;

		// Token: 0x04000555 RID: 1365
		protected Simulator sim;

		// Token: 0x04000556 RID: 1366
		private List<ObstacleVertex> addedObstacles;

		// Token: 0x04000557 RID: 1367
		private List<Vector3[]> sourceObstacles;

		// Token: 0x04000558 RID: 1368
		private bool gizmoDrawing;

		// Token: 0x04000559 RID: 1369
		private List<Vector3[]> gizmoVerts;

		// Token: 0x0400055A RID: 1370
		private RVOObstacle.ObstacleVertexWinding _obstacleMode;

		// Token: 0x0400055B RID: 1371
		private Matrix4x4 prevUpdateMatrix;

		// Token: 0x02000158 RID: 344
		public enum ObstacleVertexWinding
		{
			// Token: 0x040007AE RID: 1966
			KeepOut,
			// Token: 0x040007AF RID: 1967
			KeepIn
		}
	}
}
