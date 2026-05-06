using System;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x02000209 RID: 521
	public class FImp_ColliderData_Mesh : FImp_ColliderData_Base
	{
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000FCD RID: 4045 RVA: 0x0002BE68 File Offset: 0x0002A068
		// (set) Token: 0x06000FCE RID: 4046 RVA: 0x0002BE70 File Offset: 0x0002A070
		public MeshCollider Mesh { get; private set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000FCF RID: 4047 RVA: 0x0002BE79 File Offset: 0x0002A079
		// (set) Token: 0x06000FD0 RID: 4048 RVA: 0x0002BE81 File Offset: 0x0002A081
		public PolygonCollider2D Poly2D { get; private set; }

		// Token: 0x06000FD1 RID: 4049 RVA: 0x0002BE8A File Offset: 0x0002A08A
		public FImp_ColliderData_Mesh(MeshCollider collider)
		{
			this.Is2D = false;
			base.Transform = collider.transform;
			base.Collider = collider;
			this.Mesh = collider;
			base.ColliderType = FImp_ColliderData_Base.EFColliderType.Mesh;
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x0002BEBC File Offset: 0x0002A0BC
		public FImp_ColliderData_Mesh(PolygonCollider2D collider)
		{
			this.Is2D = true;
			base.Transform = collider.transform;
			this.Poly2D = collider;
			base.Collider2D = collider;
			base.ColliderType = FImp_ColliderData_Base.EFColliderType.Mesh;
			this.filter = default(ContactFilter2D);
			this.filter.useTriggers = false;
			this.filter.useDepth = false;
			this.r = new RaycastHit2D[1];
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x0002BF28 File Offset: 0x0002A128
		public override bool PushIfInside(ref Vector3 segmentPosition, float segmentRadius, Vector3 segmentOffset)
		{
			if (!this.Is2D)
			{
				if (!this.Mesh.convex)
				{
					Vector3 vector = segmentPosition + segmentOffset;
					Vector3 vector2 = this.Mesh.ClosestPointOnBounds(vector);
					float magnitude = (vector2 - this.Mesh.transform.position).magnitude;
					bool flag = false;
					float num = 1f;
					if (vector2 == vector)
					{
						flag = true;
						num = 7f;
						vector2 = this.Mesh.transform.position;
					}
					Vector3 vector3 = vector2 - vector;
					Vector3 normalized = vector3.normalized;
					Vector3 vector4 = vector - normalized * (segmentRadius * 2f + this.Mesh.bounds.extents.magnitude);
					float num2 = vector3.magnitude + segmentRadius * 2f + magnitude + this.Mesh.bounds.extents.magnitude;
					if ((vector - vector2).magnitude < segmentRadius * num)
					{
						Ray ray = new Ray(vector4, normalized);
						RaycastHit raycastHit;
						if (this.Mesh.Raycast(ray, out raycastHit, num2) && (vector - raycastHit.point).magnitude < segmentRadius * num)
						{
							Vector3 vector5 = raycastHit.point - vector;
							Vector3 vector6;
							if (flag)
							{
								vector6 = vector5 + vector5.normalized * segmentRadius;
							}
							else
							{
								vector6 = vector5 - vector5.normalized * segmentRadius;
							}
							float num3 = Vector3.Dot((raycastHit.point - vector).normalized, normalized);
							if (flag && num3 > 0f)
							{
								vector6 = vector5 - vector5.normalized * segmentRadius;
							}
							segmentPosition += vector6;
							return true;
						}
					}
					return false;
				}
				Vector3 vector7 = segmentPosition + segmentOffset;
				float num4 = 1f;
				Vector3 vector8 = Physics.ClosestPoint(vector7, this.Mesh, this.Mesh.transform.position, this.Mesh.transform.rotation);
				if (Vector3.Distance(vector8, vector7) > segmentRadius * 1.01f)
				{
					return false;
				}
				Vector2 vector9 = vector8 - vector7;
				RaycastHit raycastHit2;
				this.Mesh.Raycast(new Ray(vector7, vector9.normalized), out raycastHit2, segmentRadius * num4);
				if (raycastHit2.transform)
				{
					segmentPosition = raycastHit2.point + raycastHit2.normal * segmentRadius;
					return true;
				}
			}
			else
			{
				Vector2 vector10 = segmentPosition + segmentOffset;
				Vector2 vector12;
				if (this.Poly2D.OverlapPoint(vector10))
				{
					Vector3 vector11 = this.Poly2D.bounds.center - vector10;
					vector11.z = 0f;
					Ray ray2 = new Ray(this.Poly2D.bounds.center - vector11 * this.Poly2D.bounds.max.magnitude, vector11);
					float num5 = 0f;
					this.Poly2D.bounds.IntersectRay(ray2, out num5);
					if (num5 > 0f)
					{
						vector12 = this.Poly2D.ClosestPoint(ray2.GetPoint(num5));
					}
					else
					{
						vector12 = this.Poly2D.ClosestPoint(vector10);
					}
				}
				else
				{
					vector12 = this.Poly2D.ClosestPoint(vector10);
				}
				Vector2 normalized2 = (vector12 - vector10).normalized;
				if (Physics2D.Raycast(vector10, normalized2, this.filter, this.r, segmentRadius) > 0 && this.r[0].transform == base.Transform)
				{
					segmentPosition = vector12 + this.r[0].normal * segmentRadius;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x0002C364 File Offset: 0x0002A564
		public static void PushOutFromMeshCollider(MeshCollider mesh, Collision collision, float segmentColliderRadius, ref Vector3 pos)
		{
			Vector3 point = collision.contacts[0].point;
			Vector3 vector = collision.contacts[0].normal;
			RaycastHit raycastHit;
			if (mesh.Raycast(new Ray(pos + vector * segmentColliderRadius * 2f, -vector), out raycastHit, segmentColliderRadius * 5f))
			{
				vector = raycastHit.point - pos;
				float sqrMagnitude = vector.sqrMagnitude;
				if (sqrMagnitude > 0f && sqrMagnitude < segmentColliderRadius * segmentColliderRadius)
				{
					pos = raycastHit.point - vector * (segmentColliderRadius / Mathf.Sqrt(sqrMagnitude)) * 0.9f;
					return;
				}
			}
			else
			{
				vector = point - pos;
				float sqrMagnitude2 = vector.sqrMagnitude;
				if (sqrMagnitude2 > 0f && sqrMagnitude2 < segmentColliderRadius * segmentColliderRadius)
				{
					pos = point - vector * (segmentColliderRadius / Mathf.Sqrt(sqrMagnitude2)) * 0.9f;
				}
			}
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x0002C46C File Offset: 0x0002A66C
		public static void PushOutFromMesh(MeshCollider mesh, Collision collision, float pointRadius, ref Vector3 point)
		{
			Vector3 vector = mesh.ClosestPointOnBounds(point);
			float magnitude = (vector - mesh.transform.position).magnitude;
			bool flag = false;
			float num = 1f;
			if (vector == point)
			{
				flag = true;
				num = 7f;
				vector = mesh.transform.position;
			}
			Vector3 vector2 = vector - point;
			Vector3 normalized = vector2.normalized;
			Vector3 vector3 = point - normalized * (pointRadius * 2f + mesh.bounds.extents.magnitude);
			float num2 = vector2.magnitude + pointRadius * 2f + magnitude + mesh.bounds.extents.magnitude;
			if ((point - vector).magnitude < pointRadius * num)
			{
				Vector3 vector4;
				if (!flag)
				{
					vector4 = collision.contacts[0].point;
				}
				else
				{
					Ray ray = new Ray(vector3, normalized);
					RaycastHit raycastHit;
					if (mesh.Raycast(ray, out raycastHit, num2))
					{
						vector4 = raycastHit.point;
					}
					else
					{
						vector4 = collision.contacts[0].point;
					}
				}
				if ((point - vector4).magnitude < pointRadius * num)
				{
					Vector3 vector5 = vector4 - point;
					Vector3 vector6;
					if (flag)
					{
						vector6 = vector5 + vector5.normalized * pointRadius;
					}
					else
					{
						vector6 = vector5 - vector5.normalized * pointRadius;
					}
					float num3 = Vector3.Dot((vector4 - point).normalized, normalized);
					if (flag && num3 > 0f)
					{
						vector6 = vector5 - vector5.normalized * pointRadius;
					}
					point += vector6;
				}
			}
		}

		// Token: 0x04000ADC RID: 2780
		private ContactFilter2D filter;

		// Token: 0x04000ADD RID: 2781
		private RaycastHit2D[] r;
	}
}
