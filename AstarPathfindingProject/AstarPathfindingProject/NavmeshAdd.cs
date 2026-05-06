using System;
using Pathfinding.Util;
using UnityEngine;
using UnityEngine.Serialization;

namespace Pathfinding
{
	// Token: 0x0200007A RID: 122
	[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_navmesh_add.php")]
	public class NavmeshAdd : NavmeshClipper
	{
		// Token: 0x0600062F RID: 1583 RVA: 0x00025CC8 File Offset: 0x00023EC8
		public override bool RequiresUpdate()
		{
			return (this.tr.position - this.lastPosition).sqrMagnitude > this.updateDistance * this.updateDistance || (this.useRotationAndScale && Quaternion.Angle(this.lastRotation, this.tr.rotation) > this.updateRotationDistance);
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x00025D2C File Offset: 0x00023F2C
		public override void ForceUpdate()
		{
			this.lastPosition = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x00025D48 File Offset: 0x00023F48
		protected override void Awake()
		{
			base.Awake();
			this.tr = base.transform;
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00025D5C File Offset: 0x00023F5C
		internal override void NotifyUpdated()
		{
			this.lastPosition = this.tr.position;
			if (this.useRotationAndScale)
			{
				this.lastRotation = this.tr.rotation;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x00025D88 File Offset: 0x00023F88
		public Vector3 Center
		{
			get
			{
				return this.tr.position + (this.useRotationAndScale ? this.tr.TransformPoint(this.center) : this.center);
			}
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00025DBC File Offset: 0x00023FBC
		[ContextMenu("Rebuild Mesh")]
		public void RebuildMesh()
		{
			if (this.type != NavmeshAdd.MeshType.CustomMesh)
			{
				if (this.verts == null || this.verts.Length != 4 || this.tris == null || this.tris.Length != 6)
				{
					this.verts = new Vector3[4];
					this.tris = new int[6];
				}
				this.tris[0] = 0;
				this.tris[1] = 1;
				this.tris[2] = 2;
				this.tris[3] = 0;
				this.tris[4] = 2;
				this.tris[5] = 3;
				this.verts[0] = new Vector3(-this.rectangleSize.x * 0.5f, 0f, -this.rectangleSize.y * 0.5f);
				this.verts[1] = new Vector3(this.rectangleSize.x * 0.5f, 0f, -this.rectangleSize.y * 0.5f);
				this.verts[2] = new Vector3(this.rectangleSize.x * 0.5f, 0f, this.rectangleSize.y * 0.5f);
				this.verts[3] = new Vector3(-this.rectangleSize.x * 0.5f, 0f, this.rectangleSize.y * 0.5f);
				return;
			}
			if (this.mesh == null)
			{
				this.verts = null;
				this.tris = null;
				return;
			}
			this.verts = this.mesh.vertices;
			this.tris = this.mesh.triangles;
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00025F6C File Offset: 0x0002416C
		public override Rect GetBounds(GraphTransform inverseTransform)
		{
			if (this.verts == null)
			{
				this.RebuildMesh();
			}
			Int3[] array = ArrayPool<Int3>.Claim((this.verts != null) ? this.verts.Length : 0);
			int[] array2;
			this.GetMesh(ref array, out array2, inverseTransform);
			Rect rect = default(Rect);
			for (int i = 0; i < array2.Length; i++)
			{
				Vector3 vector = (Vector3)array[array2[i]];
				if (i == 0)
				{
					rect = new Rect(vector.x, vector.z, 0f, 0f);
				}
				else
				{
					rect.xMax = Math.Max(rect.xMax, vector.x);
					rect.yMax = Math.Max(rect.yMax, vector.z);
					rect.xMin = Math.Min(rect.xMin, vector.x);
					rect.yMin = Math.Min(rect.yMin, vector.z);
				}
			}
			ArrayPool<Int3>.Release(ref array, false);
			return rect;
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0002606C File Offset: 0x0002426C
		public void GetMesh(ref Int3[] vbuffer, out int[] tbuffer, GraphTransform inverseTransform = null)
		{
			if (this.verts == null)
			{
				this.RebuildMesh();
			}
			if (this.verts == null)
			{
				tbuffer = ArrayPool<int>.Claim(0);
				return;
			}
			if (vbuffer == null || vbuffer.Length < this.verts.Length)
			{
				if (vbuffer != null)
				{
					ArrayPool<Int3>.Release(ref vbuffer, false);
				}
				vbuffer = ArrayPool<Int3>.Claim(this.verts.Length);
			}
			tbuffer = this.tris;
			if (this.useRotationAndScale)
			{
				Matrix4x4 matrix4x = Matrix4x4.TRS(this.tr.position + this.center, this.tr.rotation, this.tr.localScale * this.meshScale);
				for (int i = 0; i < this.verts.Length; i++)
				{
					Vector3 vector = matrix4x.MultiplyPoint3x4(this.verts[i]);
					if (inverseTransform != null)
					{
						vector = inverseTransform.InverseTransform(vector);
					}
					vbuffer[i] = (Int3)vector;
				}
				return;
			}
			Vector3 vector2 = this.tr.position + this.center;
			for (int j = 0; j < this.verts.Length; j++)
			{
				Vector3 vector3 = vector2 + this.verts[j] * this.meshScale;
				if (inverseTransform != null)
				{
					vector3 = inverseTransform.InverseTransform(vector3);
				}
				vbuffer[j] = (Int3)vector3;
			}
		}

		// Token: 0x040003A0 RID: 928
		public NavmeshAdd.MeshType type;

		// Token: 0x040003A1 RID: 929
		public Mesh mesh;

		// Token: 0x040003A2 RID: 930
		private Vector3[] verts;

		// Token: 0x040003A3 RID: 931
		private int[] tris;

		// Token: 0x040003A4 RID: 932
		public Vector2 rectangleSize = new Vector2(1f, 1f);

		// Token: 0x040003A5 RID: 933
		public float meshScale = 1f;

		// Token: 0x040003A6 RID: 934
		public Vector3 center;

		// Token: 0x040003A7 RID: 935
		[FormerlySerializedAs("useRotation")]
		public bool useRotationAndScale;

		// Token: 0x040003A8 RID: 936
		[Tooltip("Distance between positions to require an update of the navmesh\nA smaller distance gives better accuracy, but requires more updates when moving the object over time, so it is often slower.")]
		public float updateDistance = 0.4f;

		// Token: 0x040003A9 RID: 937
		[Tooltip("How many degrees rotation that is required for an update to the navmesh. Should be between 0 and 180.")]
		public float updateRotationDistance = 10f;

		// Token: 0x040003AA RID: 938
		protected Transform tr;

		// Token: 0x040003AB RID: 939
		private Vector3 lastPosition;

		// Token: 0x040003AC RID: 940
		private Quaternion lastRotation;

		// Token: 0x040003AD RID: 941
		public static readonly Color GizmoColor = new Color(0.36862746f, 0.9372549f, 0.14509805f);

		// Token: 0x02000130 RID: 304
		public enum MeshType
		{
			// Token: 0x04000706 RID: 1798
			Rectangle,
			// Token: 0x04000707 RID: 1799
			CustomMesh
		}
	}
}
