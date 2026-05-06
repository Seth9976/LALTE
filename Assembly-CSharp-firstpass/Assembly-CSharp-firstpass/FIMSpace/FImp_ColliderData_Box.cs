using System;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x02000207 RID: 519
	public class FImp_ColliderData_Box : FImp_ColliderData_Base
	{
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000F9F RID: 3999 RVA: 0x0002983B File Offset: 0x00027A3B
		// (set) Token: 0x06000FA0 RID: 4000 RVA: 0x00029843 File Offset: 0x00027A43
		public BoxCollider Box { get; private set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000FA1 RID: 4001 RVA: 0x0002984C File Offset: 0x00027A4C
		// (set) Token: 0x06000FA2 RID: 4002 RVA: 0x00029854 File Offset: 0x00027A54
		public BoxCollider2D Box2D { get; private set; }

		// Token: 0x06000FA3 RID: 4003 RVA: 0x00029860 File Offset: 0x00027A60
		public FImp_ColliderData_Box(BoxCollider collider)
		{
			this.Is2D = false;
			base.Collider = collider;
			base.Transform = collider.transform;
			this.Box = collider;
			base.ColliderType = FImp_ColliderData_Base.EFColliderType.Box;
			this.RefreshColliderData();
			this.previousPosition = base.Transform.position + Vector3.forward * Mathf.Epsilon;
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x000298C8 File Offset: 0x00027AC8
		public FImp_ColliderData_Box(BoxCollider2D collider2D)
		{
			this.Is2D = true;
			base.Collider2D = collider2D;
			base.Transform = collider2D.transform;
			this.Box2D = collider2D;
			base.ColliderType = FImp_ColliderData_Base.EFColliderType.Box;
			this.RefreshColliderData();
			this.previousPosition = base.Transform.position + Vector3.forward * Mathf.Epsilon;
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x00029930 File Offset: 0x00027B30
		public override void RefreshColliderData()
		{
			if (base.IsStatic)
			{
				return;
			}
			if (base.Collider2D == null)
			{
				bool flag = false;
				if (!base.Transform.position.VIsSame(this.previousPosition))
				{
					flag = true;
				}
				else if (!base.Transform.rotation.QIsSame(this.previousRotation))
				{
					flag = true;
				}
				if (flag)
				{
					this.right = this.Box.transform.TransformVector(Vector3.right / 2f * this.Box.size.x);
					this.up = this.Box.transform.TransformVector(Vector3.up / 2f * this.Box.size.y);
					this.forward = this.Box.transform.TransformVector(Vector3.forward / 2f * this.Box.size.z);
					this.rightN = this.right.normalized;
					this.upN = this.up.normalized;
					this.forwardN = this.forward.normalized;
					this.boxCenter = FImp_ColliderData_Box.GetBoxCenter(this.Box);
					this.scales = Vector3.Scale(this.Box.size, this.Box.transform.lossyScale);
					this.scales.Normalize();
				}
			}
			else
			{
				bool flag2 = false;
				if (Vector2.Distance(base.Transform.position, this.previousPosition) > Mathf.Epsilon)
				{
					flag2 = true;
				}
				else if (!base.Transform.rotation.QIsSame(this.previousRotation))
				{
					flag2 = true;
				}
				if (flag2)
				{
					this.right = this.Box2D.transform.TransformVector(Vector3.right / 2f * this.Box2D.size.x);
					this.up = this.Box2D.transform.TransformVector(Vector3.up / 2f * this.Box2D.size.y);
					this.rightN = this.right.normalized;
					this.upN = this.up.normalized;
					this.boxCenter = FImp_ColliderData_Box.GetBoxCenter(this.Box2D);
					this.boxCenter.z = 0f;
					Vector3 lossyScale = base.Transform.lossyScale;
					lossyScale.z = 1f;
					this.scales = Vector3.Scale(this.Box2D.size, lossyScale);
					this.scales.Normalize();
				}
			}
			base.RefreshColliderData();
			this.previousPosition = base.Transform.position;
			this.previousRotation = base.Transform.rotation;
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x00029C28 File Offset: 0x00027E28
		public override bool PushIfInside(ref Vector3 segmentPosition, float segmentRadius, Vector3 segmentOffset)
		{
			int num = 0;
			Vector3 vector = Vector3.zero;
			Vector3 vector2 = segmentPosition + segmentOffset;
			float num2 = FImp_ColliderData_Box.PlaneDistance(this.boxCenter + this.up, this.upN, vector2);
			if (FImp_ColliderData_Box.SphereInsidePlane(num2, segmentRadius))
			{
				num++;
			}
			else if (FImp_ColliderData_Box.SphereIntersectsPlane(num2, segmentRadius))
			{
				num++;
				vector = this.up;
			}
			num2 = FImp_ColliderData_Box.PlaneDistance(this.boxCenter - this.up, -this.upN, vector2);
			if (FImp_ColliderData_Box.SphereInsidePlane(num2, segmentRadius))
			{
				num++;
			}
			else if (FImp_ColliderData_Box.SphereIntersectsPlane(num2, segmentRadius))
			{
				num++;
				vector = -this.up;
			}
			num2 = FImp_ColliderData_Box.PlaneDistance(this.boxCenter - this.right, -this.rightN, vector2);
			if (FImp_ColliderData_Box.SphereInsidePlane(num2, segmentRadius))
			{
				num++;
			}
			else if (FImp_ColliderData_Box.SphereIntersectsPlane(num2, segmentRadius))
			{
				num++;
				vector = -this.right;
			}
			num2 = FImp_ColliderData_Box.PlaneDistance(this.boxCenter + this.right, this.rightN, vector2);
			if (FImp_ColliderData_Box.SphereInsidePlane(num2, segmentRadius))
			{
				num++;
			}
			else if (FImp_ColliderData_Box.SphereIntersectsPlane(num2, segmentRadius))
			{
				num++;
				vector = this.right;
			}
			bool flag = false;
			if (base.Collider2D == null)
			{
				num2 = FImp_ColliderData_Box.PlaneDistance(this.boxCenter + this.forward, this.forwardN, vector2);
				if (FImp_ColliderData_Box.SphereInsidePlane(num2, segmentRadius))
				{
					num++;
				}
				else if (FImp_ColliderData_Box.SphereIntersectsPlane(num2, segmentRadius))
				{
					num++;
					vector = this.forward;
				}
				num2 = FImp_ColliderData_Box.PlaneDistance(this.boxCenter - this.forward, -this.forwardN, vector2);
				if (FImp_ColliderData_Box.SphereInsidePlane(num2, segmentRadius))
				{
					num++;
				}
				else if (FImp_ColliderData_Box.SphereIntersectsPlane(num2, segmentRadius))
				{
					num++;
					vector = -this.forward;
				}
				if (num == 6)
				{
					flag = true;
				}
			}
			else if (num == 4)
			{
				flag = true;
			}
			if (flag)
			{
				bool flag2 = false;
				if (vector.sqrMagnitude == 0f)
				{
					flag2 = true;
				}
				else if (base.Collider2D == null)
				{
					if (FImp_ColliderData_Box.IsInsideBoxCollider(this.Box, vector2, false))
					{
						flag2 = true;
					}
				}
				else if (FImp_ColliderData_Box.IsInsideBoxCollider(this.Box2D, vector2))
				{
					flag2 = true;
				}
				Vector3 vector3 = this.GetNearestPoint(vector2) - vector2;
				if (flag2)
				{
					vector3 += vector3.normalized * segmentRadius;
				}
				else
				{
					vector3 -= vector3.normalized * segmentRadius;
				}
				if (flag2)
				{
					segmentPosition += vector3;
				}
				else if (vector3.sqrMagnitude > 0f)
				{
					segmentPosition += vector3;
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x00029EE0 File Offset: 0x000280E0
		public static void PushOutFromBoxCollider(BoxCollider box, Collision collision, float segmentColliderRadius, ref Vector3 segmentPosition, bool is2D = false)
		{
			Vector3 vector = box.transform.TransformVector(Vector3.right / 2f * box.size.x + box.center.x * Vector3.right);
			Vector3 vector2 = box.transform.TransformVector(Vector3.up / 2f * box.size.y + box.center.y * Vector3.up);
			Vector3 vector3 = box.transform.TransformVector(Vector3.forward / 2f * box.size.z + box.center.z * Vector3.forward);
			Vector3 vector4 = Vector3.Scale(box.size, box.transform.lossyScale);
			vector4.Normalize();
			FImp_ColliderData_Box.PushOutFromBoxCollider(box, collision, segmentColliderRadius, ref segmentPosition, vector, vector2, vector3, vector4, is2D);
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x00029FEC File Offset: 0x000281EC
		public static void PushOutFromBoxCollider(BoxCollider box, float segmentColliderRadius, ref Vector3 segmentPosition, bool is2D = false)
		{
			Vector3 vector = box.transform.TransformVector(Vector3.right / 2f * box.size.x + box.center.x * Vector3.right);
			Vector3 vector2 = box.transform.TransformVector(Vector3.up / 2f * box.size.y + box.center.y * Vector3.up);
			Vector3 vector3 = box.transform.TransformVector(Vector3.forward / 2f * box.size.z + box.center.z * Vector3.forward);
			Vector3.Scale(box.size, box.transform.lossyScale).Normalize();
			Vector3 vector4 = FImp_ColliderData_Box.GetBoxCenter(box);
			Vector3 normalized = vector2.normalized;
			Vector3 normalized2 = vector.normalized;
			Vector3 normalized3 = vector3.normalized;
			int num = 0;
			Vector3 vector5 = Vector3.zero;
			float num2 = FImp_ColliderData_Box.PlaneDistance(vector4 + vector2, normalized, segmentPosition);
			if (FImp_ColliderData_Box.SphereInsidePlane(num2, segmentColliderRadius))
			{
				num++;
			}
			else if (FImp_ColliderData_Box.SphereIntersectsPlane(num2, segmentColliderRadius))
			{
				num++;
				vector5 = vector2;
			}
			num2 = FImp_ColliderData_Box.PlaneDistance(vector4 - vector2, -normalized, segmentPosition);
			if (FImp_ColliderData_Box.SphereInsidePlane(num2, segmentColliderRadius))
			{
				num++;
			}
			else if (FImp_ColliderData_Box.SphereIntersectsPlane(num2, segmentColliderRadius))
			{
				num++;
				vector5 = -vector2;
			}
			num2 = FImp_ColliderData_Box.PlaneDistance(vector4 - vector, -normalized2, segmentPosition);
			if (FImp_ColliderData_Box.SphereInsidePlane(num2, segmentColliderRadius))
			{
				num++;
			}
			else if (FImp_ColliderData_Box.SphereIntersectsPlane(num2, segmentColliderRadius))
			{
				num++;
				vector5 = -vector;
			}
			num2 = FImp_ColliderData_Box.PlaneDistance(vector4 + vector, normalized2, segmentPosition);
			if (FImp_ColliderData_Box.SphereInsidePlane(num2, segmentColliderRadius))
			{
				num++;
			}
			else if (FImp_ColliderData_Box.SphereIntersectsPlane(num2, segmentColliderRadius))
			{
				num++;
				vector5 = vector;
			}
			num2 = FImp_ColliderData_Box.PlaneDistance(vector4 + vector3, normalized3, segmentPosition);
			if (FImp_ColliderData_Box.SphereInsidePlane(num2, segmentColliderRadius))
			{
				num++;
			}
			else if (FImp_ColliderData_Box.SphereIntersectsPlane(num2, segmentColliderRadius))
			{
				num++;
				vector5 = vector3;
			}
			num2 = FImp_ColliderData_Box.PlaneDistance(vector4 - vector3, -normalized3, segmentPosition);
			if (FImp_ColliderData_Box.SphereInsidePlane(num2, segmentColliderRadius))
			{
				num++;
			}
			else if (FImp_ColliderData_Box.SphereIntersectsPlane(num2, segmentColliderRadius))
			{
				num++;
				vector5 = -vector3;
			}
			if (num == 6)
			{
				bool flag = false;
				if (vector5.sqrMagnitude == 0f)
				{
					flag = true;
				}
				else if (FImp_ColliderData_Box.IsInsideBoxCollider(box, segmentPosition, false))
				{
					flag = true;
				}
				Vector3 vector6 = FImp_ColliderData_Box.GetNearestPoint(segmentPosition, vector4, vector, vector2, vector3, is2D) - segmentPosition;
				if (flag)
				{
					vector6 += vector6.normalized * segmentColliderRadius * 1.01f;
				}
				else
				{
					vector6 -= vector6.normalized * segmentColliderRadius * 1.01f;
				}
				if (flag)
				{
					segmentPosition += vector6;
					return;
				}
				if (vector6.sqrMagnitude > 0f)
				{
					segmentPosition += vector6;
				}
			}
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x0002A378 File Offset: 0x00028578
		public static void PushOutFromBoxCollider(BoxCollider box, Collision collision, float segmentColliderRadius, ref Vector3 pos, Vector3 right, Vector3 up, Vector3 forward, Vector3 scales, bool is2D = false)
		{
			Vector3 vector = collision.contacts[0].point;
			Vector3 vector2 = pos - vector;
			Vector3 vector3 = FImp_ColliderData_Box.GetBoxCenter(box);
			if (vector2.sqrMagnitude == 0f)
			{
				vector2 = pos - vector3;
			}
			float num = 1f;
			if (FImp_ColliderData_Box.IsInsideBoxCollider(box, pos, false))
			{
				float boxAverageScale = FImp_ColliderData_Box.GetBoxAverageScale(box);
				Vector3 targetPlaneNormal = FImp_ColliderData_Box.GetTargetPlaneNormal(box, pos, right, up, forward, scales, false);
				Vector3 normalized = targetPlaneNormal.normalized;
				RaycastHit raycastHit;
				if (box.Raycast(new Ray(pos - normalized * boxAverageScale * 3f, normalized), out raycastHit, boxAverageScale * 4f))
				{
					vector = raycastHit.point;
				}
				else
				{
					vector = FImp_ColliderData_Box.GetIntersectOnBoxFromInside(box, vector3, pos, targetPlaneNormal);
				}
				vector2 = vector - pos;
				num = 100f;
			}
			Vector3 vector4 = pos - (vector2 / num + vector2.normalized * 1.15f) / 2f * segmentColliderRadius;
			vector4 = vector - vector4;
			float sqrMagnitude = vector4.sqrMagnitude;
			if (sqrMagnitude > 0f && sqrMagnitude < segmentColliderRadius * segmentColliderRadius * num)
			{
				pos += vector4;
			}
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x0002A4DC File Offset: 0x000286DC
		public static void PushOutFromBoxCollider(BoxCollider2D box2D, float segmentColliderRadius, ref Vector3 segmentPosition)
		{
			Vector2 vector = box2D.transform.TransformVector(Vector3.right / 2f * box2D.size.x + box2D.offset.x * Vector3.right);
			Vector2 vector2 = box2D.transform.TransformVector(Vector3.up / 2f * box2D.size.y + box2D.offset.y * Vector3.up);
			Vector3 lossyScale = box2D.transform.lossyScale;
			lossyScale.z = 1f;
			Vector3.Scale(box2D.size, lossyScale).Normalize();
			Vector2 vector3 = FImp_ColliderData_Box.GetBoxCenter(box2D);
			Vector2 normalized = vector2.normalized;
			Vector2 normalized2 = vector.normalized;
			int num = 0;
			Vector3 vector4 = Vector3.zero;
			float num2 = FImp_ColliderData_Box.PlaneDistance(vector3 + vector2, normalized, segmentPosition);
			if (FImp_ColliderData_Box.SphereInsidePlane(num2, segmentColliderRadius))
			{
				num++;
			}
			else if (FImp_ColliderData_Box.SphereIntersectsPlane(num2, segmentColliderRadius))
			{
				num++;
				vector4 = vector2;
			}
			num2 = FImp_ColliderData_Box.PlaneDistance(vector3 - vector2, -normalized, segmentPosition);
			if (FImp_ColliderData_Box.SphereInsidePlane(num2, segmentColliderRadius))
			{
				num++;
			}
			else if (FImp_ColliderData_Box.SphereIntersectsPlane(num2, segmentColliderRadius))
			{
				num++;
				vector4 = -vector2;
			}
			num2 = FImp_ColliderData_Box.PlaneDistance(vector3 - vector, -normalized2, segmentPosition);
			if (FImp_ColliderData_Box.SphereInsidePlane(num2, segmentColliderRadius))
			{
				num++;
			}
			else if (FImp_ColliderData_Box.SphereIntersectsPlane(num2, segmentColliderRadius))
			{
				num++;
				vector4 = -vector;
			}
			num2 = FImp_ColliderData_Box.PlaneDistance(vector3 + vector, normalized2, segmentPosition);
			if (FImp_ColliderData_Box.SphereInsidePlane(num2, segmentColliderRadius))
			{
				num++;
			}
			else if (FImp_ColliderData_Box.SphereIntersectsPlane(num2, segmentColliderRadius))
			{
				num++;
				vector4 = vector;
			}
			if (num == 4)
			{
				bool flag = false;
				if (vector4.sqrMagnitude == 0f)
				{
					flag = true;
				}
				else if (FImp_ColliderData_Box.IsInsideBoxCollider(box2D, segmentPosition))
				{
					flag = true;
				}
				Vector3 vector5 = FImp_ColliderData_Box.GetNearestPoint2D(segmentPosition, vector3, vector, vector2) - segmentPosition;
				if (flag)
				{
					vector5 += vector5.normalized * segmentColliderRadius * 1.01f;
				}
				else
				{
					vector5 -= vector5.normalized * segmentColliderRadius * 1.01f;
				}
				if (flag)
				{
					segmentPosition += vector5;
					return;
				}
				if (vector5.sqrMagnitude > 0f)
				{
					segmentPosition += vector5;
				}
			}
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x0002A7F8 File Offset: 0x000289F8
		private Vector3 GetNearestPoint(Vector3 point)
		{
			Vector3 one = Vector3.one;
			one.x = FImp_ColliderData_Box.PlaneDistance(this.boxCenter + this.right, this.rightN, point);
			one.y = FImp_ColliderData_Box.PlaneDistance(this.boxCenter + this.up, this.upN, point);
			if (base.Collider2D == null)
			{
				one.z = FImp_ColliderData_Box.PlaneDistance(this.boxCenter + this.forward, this.forwardN, point);
			}
			Vector3 one2 = Vector3.one;
			one2.x = FImp_ColliderData_Box.PlaneDistance(this.boxCenter - this.right, -this.rightN, point);
			one2.y = FImp_ColliderData_Box.PlaneDistance(this.boxCenter - this.up, -this.upN, point);
			if (base.Collider2D == null)
			{
				one2.z = FImp_ColliderData_Box.PlaneDistance(this.boxCenter - this.forward, -this.forwardN, point);
			}
			float num;
			float num2;
			if (one.x > one2.x)
			{
				num = one.x;
				num2 = -1f;
			}
			else
			{
				num = one2.x;
				num2 = 1f;
			}
			float num3;
			float num4;
			if (one.y > one2.y)
			{
				num3 = one.y;
				num4 = -1f;
			}
			else
			{
				num3 = one2.y;
				num4 = 1f;
			}
			Vector3 vector;
			if (base.Collider2D == null)
			{
				float num5;
				float num6;
				if (one.z > one2.z)
				{
					num5 = one.z;
					num6 = -1f;
				}
				else
				{
					num5 = one2.z;
					num6 = 1f;
				}
				if (num > num5)
				{
					if (num > num3)
					{
						vector = FImp_ColliderData_Box.ProjectPointOnPlane(this.right * num2, point, num);
					}
					else
					{
						vector = FImp_ColliderData_Box.ProjectPointOnPlane(this.up * num4, point, num3);
					}
				}
				else if (num5 > num3)
				{
					vector = FImp_ColliderData_Box.ProjectPointOnPlane(this.forward * num6, point, num5);
				}
				else
				{
					vector = FImp_ColliderData_Box.ProjectPointOnPlane(this.up * num4, point, num3);
				}
			}
			else if (num > num3)
			{
				vector = FImp_ColliderData_Box.ProjectPointOnPlane(this.right * num2, point, num);
			}
			else
			{
				vector = FImp_ColliderData_Box.ProjectPointOnPlane(this.up * num4, point, num3);
			}
			return vector;
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x0002AA6C File Offset: 0x00028C6C
		private static Vector3 GetNearestPoint(Vector3 point, Vector3 boxCenter, Vector3 right, Vector3 up, Vector3 forward, bool is2D = false)
		{
			Vector3 one = Vector3.one;
			one.x = FImp_ColliderData_Box.PlaneDistance(boxCenter + right, right.normalized, point);
			one.y = FImp_ColliderData_Box.PlaneDistance(boxCenter + up, up.normalized, point);
			if (!is2D)
			{
				one.z = FImp_ColliderData_Box.PlaneDistance(boxCenter + forward, forward.normalized, point);
			}
			Vector3 one2 = Vector3.one;
			one2.x = FImp_ColliderData_Box.PlaneDistance(boxCenter - right, -right.normalized, point);
			one2.y = FImp_ColliderData_Box.PlaneDistance(boxCenter - up, -up.normalized, point);
			if (!is2D)
			{
				one2.z = FImp_ColliderData_Box.PlaneDistance(boxCenter - forward, -forward.normalized, point);
			}
			float num;
			float num2;
			if (one.x > one2.x)
			{
				num = one.x;
				num2 = -1f;
			}
			else
			{
				num = one2.x;
				num2 = 1f;
			}
			float num3;
			float num4;
			if (one.y > one2.y)
			{
				num3 = one.y;
				num4 = -1f;
			}
			else
			{
				num3 = one2.y;
				num4 = 1f;
			}
			Vector3 vector;
			if (!is2D)
			{
				float num5;
				float num6;
				if (one.z > one2.z)
				{
					num5 = one.z;
					num6 = -1f;
				}
				else
				{
					num5 = one2.z;
					num6 = 1f;
				}
				if (num > num5)
				{
					if (num > num3)
					{
						vector = FImp_ColliderData_Box.ProjectPointOnPlane(right * num2, point, num);
					}
					else
					{
						vector = FImp_ColliderData_Box.ProjectPointOnPlane(up * num4, point, num3);
					}
				}
				else if (num5 > num3)
				{
					vector = FImp_ColliderData_Box.ProjectPointOnPlane(forward * num6, point, num5);
				}
				else
				{
					vector = FImp_ColliderData_Box.ProjectPointOnPlane(up * num4, point, num3);
				}
			}
			else if (num > num3)
			{
				vector = FImp_ColliderData_Box.ProjectPointOnPlane(right * num2, point, num);
			}
			else
			{
				vector = FImp_ColliderData_Box.ProjectPointOnPlane(up * num4, point, num3);
			}
			return vector;
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x0002AC6C File Offset: 0x00028E6C
		private static Vector3 GetNearestPoint2D(Vector2 point, Vector2 boxCenter, Vector2 right, Vector2 up)
		{
			Vector3 vector = point;
			Vector3 one = Vector3.one;
			one.x = FImp_ColliderData_Box.PlaneDistance(boxCenter + right, right.normalized, point);
			one.y = FImp_ColliderData_Box.PlaneDistance(boxCenter + up, up.normalized, point);
			Vector3 one2 = Vector3.one;
			one2.x = FImp_ColliderData_Box.PlaneDistance(boxCenter - right, -right.normalized, point);
			one2.y = FImp_ColliderData_Box.PlaneDistance(boxCenter - up, -up.normalized, point);
			float num;
			float num2;
			if (one.x > one2.x)
			{
				num = one.x;
				num2 = -1f;
			}
			else
			{
				num = one2.x;
				num2 = 1f;
			}
			float num3;
			float num4;
			if (one.y > one2.y)
			{
				num3 = one.y;
				num4 = -1f;
			}
			else
			{
				num3 = one2.y;
				num4 = 1f;
			}
			if (num > num3)
			{
				vector = FImp_ColliderData_Box.ProjectPointOnPlane(right * num2, point, num);
			}
			else
			{
				vector = FImp_ColliderData_Box.ProjectPointOnPlane(up * num4, point, num3);
			}
			return vector;
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x0002ADE4 File Offset: 0x00028FE4
		public static Vector3 GetNearestPointOnBox(BoxCollider boxCollider, Vector3 point, bool is2D = false)
		{
			Vector3 vector = boxCollider.transform.TransformVector(Vector3.right / 2f);
			Vector3 vector2 = boxCollider.transform.TransformVector(Vector3.up / 2f);
			Vector3 vector3 = Vector3.forward;
			if (!is2D)
			{
				vector3 = boxCollider.transform.TransformVector(Vector3.forward / 2f);
			}
			Vector3 vector4 = FImp_ColliderData_Box.GetBoxCenter(boxCollider);
			Vector3 normalized = vector.normalized;
			Vector3 normalized2 = vector2.normalized;
			Vector3 normalized3 = vector3.normalized;
			Vector3 one = Vector3.one;
			one.x = FImp_ColliderData_Box.PlaneDistance(vector4 + vector, normalized, point);
			one.y = FImp_ColliderData_Box.PlaneDistance(vector4 + vector2, normalized2, point);
			if (!is2D)
			{
				one.z = FImp_ColliderData_Box.PlaneDistance(vector4 + vector3, normalized3, point);
			}
			Vector3 one2 = Vector3.one;
			one2.x = FImp_ColliderData_Box.PlaneDistance(vector4 - vector, -normalized, point);
			one2.y = FImp_ColliderData_Box.PlaneDistance(vector4 - vector2, -normalized2, point);
			if (!is2D)
			{
				one2.z = FImp_ColliderData_Box.PlaneDistance(vector4 - vector3, -normalized3, point);
			}
			float num;
			float num2;
			if (one.x > one2.x)
			{
				num = one.x;
				num2 = -1f;
			}
			else
			{
				num = one2.x;
				num2 = 1f;
			}
			float num3;
			float num4;
			if (one.y > one2.y)
			{
				num3 = one.y;
				num4 = -1f;
			}
			else
			{
				num3 = one2.y;
				num4 = 1f;
			}
			Vector3 vector5;
			if (!is2D)
			{
				float num5;
				float num6;
				if (one.z > one2.z)
				{
					num5 = one.z;
					num6 = -1f;
				}
				else
				{
					num5 = one2.z;
					num6 = 1f;
				}
				if (num > num5)
				{
					if (num > num3)
					{
						vector5 = FImp_ColliderData_Box.ProjectPointOnPlane(vector * num2, point, num);
					}
					else
					{
						vector5 = FImp_ColliderData_Box.ProjectPointOnPlane(vector2 * num4, point, num3);
					}
				}
				else if (num5 > num3)
				{
					vector5 = FImp_ColliderData_Box.ProjectPointOnPlane(vector3 * num6, point, num5);
				}
				else
				{
					vector5 = FImp_ColliderData_Box.ProjectPointOnPlane(vector2 * num4, point, num3);
				}
			}
			else if (num > num3)
			{
				vector5 = FImp_ColliderData_Box.ProjectPointOnPlane(vector * num2, point, num);
			}
			else
			{
				vector5 = FImp_ColliderData_Box.ProjectPointOnPlane(vector2 * num4, point, num3);
			}
			return vector5;
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x0002B057 File Offset: 0x00029257
		private static float PlaneDistance(Vector3 planeCenter, Vector3 planeNormal, Vector3 point)
		{
			return Vector3.Dot(point - planeCenter, planeNormal);
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x0002B068 File Offset: 0x00029268
		private static Vector3 ProjectPointOnPlane(Vector3 planeNormal, Vector3 point, float distance)
		{
			Vector3 vector = planeNormal.normalized * distance;
			return point + vector;
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x0002B08A File Offset: 0x0002928A
		private static bool SphereInsidePlane(float planeDistance, float pointRadius)
		{
			return -planeDistance > pointRadius;
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x0002B091 File Offset: 0x00029291
		private static bool SphereOutsidePlane(float planeDistance, float pointRadius)
		{
			return planeDistance > pointRadius;
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x0002B097 File Offset: 0x00029297
		private static bool SphereIntersectsPlane(float planeDistance, float pointRadius)
		{
			return Mathf.Abs(planeDistance) <= pointRadius;
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x0002B0A8 File Offset: 0x000292A8
		public static bool IsInsideBoxCollider(BoxCollider collider, Vector3 point, bool is2D = false)
		{
			point = collider.transform.InverseTransformPoint(point) - collider.center;
			float num = collider.size.x * 0.5f;
			float num2 = collider.size.y * 0.5f;
			float num3 = collider.size.z * 0.5f;
			return point.x < num && point.x > -num && point.y < num2 && point.y > -num2 && point.z < num3 && point.z > -num3;
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x0002B140 File Offset: 0x00029340
		public static bool IsInsideBoxCollider(BoxCollider2D collider, Vector3 point)
		{
			point = collider.transform.InverseTransformPoint(point) - collider.offset;
			float num = collider.size.x * 0.5f;
			float num2 = collider.size.y * 0.5f;
			return point.x < num && point.x > -num && point.y < num2 && point.y > -num2;
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x0002B1BC File Offset: 0x000293BC
		protected static float GetBoxAverageScale(BoxCollider box)
		{
			Vector3 vector = box.transform.lossyScale;
			vector = Vector3.Scale(vector, box.size);
			return (vector.x + vector.y + vector.z) / 3f;
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x0002B1FC File Offset: 0x000293FC
		protected static Vector3 GetBoxCenter(BoxCollider box)
		{
			return box.transform.position + box.transform.TransformVector(box.center);
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x0002B21F File Offset: 0x0002941F
		protected static Vector3 GetBoxCenter(BoxCollider2D box)
		{
			return box.transform.position + box.transform.TransformVector(box.offset);
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x0002B248 File Offset: 0x00029448
		protected static Vector3 GetTargetPlaneNormal(BoxCollider boxCollider, Vector3 point, bool is2D = false)
		{
			Vector3 vector = boxCollider.transform.TransformVector(Vector3.right / 2f * boxCollider.size.x);
			Vector3 vector2 = boxCollider.transform.TransformVector(Vector3.up / 2f * boxCollider.size.y);
			Vector3 vector3 = Vector3.forward;
			if (!is2D)
			{
				vector3 = boxCollider.transform.TransformVector(Vector3.forward / 2f * boxCollider.size.z);
			}
			Vector3 vector4 = Vector3.Scale(boxCollider.size, boxCollider.transform.lossyScale);
			vector4.Normalize();
			return FImp_ColliderData_Box.GetTargetPlaneNormal(boxCollider, point, vector, vector2, vector3, vector4, is2D);
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x0002B30C File Offset: 0x0002950C
		protected static Vector3 GetTargetPlaneNormal(BoxCollider boxCollider, Vector3 point, Vector3 right, Vector3 up, Vector3 forward, Vector3 scales, bool is2D = false)
		{
			Vector3 normalized = (FImp_ColliderData_Box.GetBoxCenter(boxCollider) - point).normalized;
			Vector3 vector;
			vector.x = Vector3.Dot(normalized, right.normalized);
			vector.y = Vector3.Dot(normalized, up.normalized);
			vector.x = vector.x * scales.y * scales.z;
			vector.y = vector.y * scales.x * scales.z;
			if (!is2D)
			{
				vector.z = Vector3.Dot(normalized, forward.normalized);
				vector.z = vector.z * scales.y * scales.x;
			}
			else
			{
				vector.z = 0f;
			}
			vector.Normalize();
			Vector3 vector2 = vector;
			if (vector.x < 0f)
			{
				vector2.x = -vector.x;
			}
			if (vector.y < 0f)
			{
				vector2.y = -vector.y;
			}
			if (vector.z < 0f)
			{
				vector2.z = -vector.z;
			}
			Vector3 vector3;
			if (vector2.x > vector2.y)
			{
				if (vector2.x > vector2.z || is2D)
				{
					vector3 = right * Mathf.Sign(vector.x);
				}
				else
				{
					vector3 = forward * Mathf.Sign(vector.z);
				}
			}
			else if (vector2.y > vector2.z || is2D)
			{
				vector3 = up * Mathf.Sign(vector.y);
			}
			else
			{
				vector3 = forward * Mathf.Sign(vector.z);
			}
			return vector3;
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x0002B4B4 File Offset: 0x000296B4
		protected static Vector3 GetTargetPlaneNormal(BoxCollider2D boxCollider, Vector2 point, Vector2 right, Vector2 up, Vector2 scales)
		{
			Vector2 normalized = (FImp_ColliderData_Box.GetBoxCenter(boxCollider) - point).normalized;
			Vector2 vector;
			vector.x = Vector3.Dot(normalized, right.normalized);
			vector.y = Vector3.Dot(normalized, up.normalized);
			vector.x *= scales.y;
			vector.y *= scales.x;
			vector.Normalize();
			Vector2 vector2 = vector;
			if (vector.x < 0f)
			{
				vector2.x = -vector.x;
			}
			if (vector.y < 0f)
			{
				vector2.y = -vector.y;
			}
			Vector3 vector3;
			if (vector2.x > vector2.y)
			{
				vector3 = right * Mathf.Sign(vector.x);
			}
			else
			{
				vector3 = up * Mathf.Sign(vector.y);
			}
			return vector3;
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x0002B5C0 File Offset: 0x000297C0
		protected static Vector3 GetIntersectOnBoxFromInside(BoxCollider boxCollider, Vector3 from, Vector3 to, Vector3 planeNormal)
		{
			Vector3 vector = to - from;
			Plane plane = new Plane(-planeNormal, FImp_ColliderData_Box.GetBoxCenter(boxCollider) + planeNormal);
			Vector3 vector2 = to;
			float num = 0f;
			Ray ray = new Ray(from, vector);
			if (plane.Raycast(ray, out num))
			{
				vector2 = ray.GetPoint(num);
			}
			return vector2;
		}

		// Token: 0x04000ACA RID: 2762
		private Vector3 boxCenter;

		// Token: 0x04000ACB RID: 2763
		private Vector3 right;

		// Token: 0x04000ACC RID: 2764
		private Vector3 up;

		// Token: 0x04000ACD RID: 2765
		private Vector3 forward;

		// Token: 0x04000ACE RID: 2766
		private Vector3 rightN;

		// Token: 0x04000ACF RID: 2767
		private Vector3 upN;

		// Token: 0x04000AD0 RID: 2768
		private Vector3 forwardN;

		// Token: 0x04000AD1 RID: 2769
		private Vector3 scales;
	}
}
