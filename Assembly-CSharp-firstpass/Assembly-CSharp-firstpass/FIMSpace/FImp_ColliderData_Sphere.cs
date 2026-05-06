using System;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x0200020A RID: 522
	public class FImp_ColliderData_Sphere : FImp_ColliderData_Base
	{
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000FD6 RID: 4054 RVA: 0x0002C666 File Offset: 0x0002A866
		// (set) Token: 0x06000FD7 RID: 4055 RVA: 0x0002C66E File Offset: 0x0002A86E
		public SphereCollider Sphere { get; private set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000FD8 RID: 4056 RVA: 0x0002C677 File Offset: 0x0002A877
		// (set) Token: 0x06000FD9 RID: 4057 RVA: 0x0002C67F File Offset: 0x0002A87F
		public CircleCollider2D Sphere2D { get; private set; }

		// Token: 0x06000FDA RID: 4058 RVA: 0x0002C688 File Offset: 0x0002A888
		public FImp_ColliderData_Sphere(SphereCollider collider)
		{
			this.Is2D = false;
			base.Transform = collider.transform;
			base.Collider = collider;
			this.Sphere = collider;
			base.ColliderType = FImp_ColliderData_Base.EFColliderType.Sphere;
			this.RefreshColliderData();
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x0002C6BE File Offset: 0x0002A8BE
		public FImp_ColliderData_Sphere(CircleCollider2D collider)
		{
			this.Is2D = true;
			base.Transform = collider.transform;
			base.Collider2D = collider;
			this.Sphere2D = collider;
			base.ColliderType = FImp_ColliderData_Base.EFColliderType.Sphere;
			this.RefreshColliderData();
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x0002C6F4 File Offset: 0x0002A8F4
		public override void RefreshColliderData()
		{
			if (base.IsStatic)
			{
				return;
			}
			if (this.Sphere2D == null)
			{
				this.SphereRadius = FImp_ColliderData_Sphere.CalculateTrueRadiusOfSphereCollider(this.Sphere.transform, this.Sphere.radius);
				base.RefreshColliderData();
				return;
			}
			this.SphereRadius = FImp_ColliderData_Sphere.CalculateTrueRadiusOfSphereCollider(this.Sphere2D.transform, this.Sphere2D.radius);
			base.RefreshColliderData();
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x0002C767 File Offset: 0x0002A967
		public override bool PushIfInside(ref Vector3 point, float pointRadius, Vector3 pointOffset)
		{
			if (!this.Is2D)
			{
				return FImp_ColliderData_Sphere.PushOutFromSphereCollider(this.Sphere, pointRadius, ref point, this.SphereRadius, pointOffset);
			}
			return FImp_ColliderData_Sphere.PushOutFromSphereCollider(this.Sphere2D, pointRadius, ref point, this.SphereRadius, pointOffset);
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x0002C79A File Offset: 0x0002A99A
		public static bool PushOutFromSphereCollider(SphereCollider sphere, float segmentColliderRadius, ref Vector3 segmentPos, Vector3 segmentOffset)
		{
			return FImp_ColliderData_Sphere.PushOutFromSphereCollider(sphere, segmentColliderRadius, ref segmentPos, FImp_ColliderData_Sphere.CalculateTrueRadiusOfSphereCollider(sphere), segmentOffset);
		}

		// Token: 0x06000FDF RID: 4063 RVA: 0x0002C7AC File Offset: 0x0002A9AC
		public static bool PushOutFromSphereCollider(SphereCollider sphere, float segmentColliderRadius, ref Vector3 segmentPos, float collidingSphereRadius, Vector3 segmentOffset)
		{
			Vector3 vector = sphere.transform.position + sphere.transform.TransformVector(sphere.center);
			float num = collidingSphereRadius + segmentColliderRadius;
			Vector3 vector2 = segmentPos + segmentOffset - vector;
			float sqrMagnitude = vector2.sqrMagnitude;
			if (sqrMagnitude > 0f && sqrMagnitude < num * num)
			{
				segmentPos = vector - segmentOffset + vector2 * (num / Mathf.Sqrt(sqrMagnitude));
				return true;
			}
			return false;
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x0002C830 File Offset: 0x0002AA30
		public static bool PushOutFromSphereCollider(CircleCollider2D sphere, float segmentColliderRadius, ref Vector3 segmentPos, float collidingSphereRadius, Vector3 segmentOffset)
		{
			Vector3 vector = sphere.transform.position + sphere.transform.TransformVector(sphere.offset);
			vector.z = 0f;
			float num = collidingSphereRadius + segmentColliderRadius;
			Vector3 vector2 = segmentPos;
			vector2.z = 0f;
			Vector3 vector3 = vector2 + segmentOffset - vector;
			float sqrMagnitude = vector3.sqrMagnitude;
			if (sqrMagnitude > 0f && sqrMagnitude < num * num)
			{
				segmentPos = vector - segmentOffset + vector3 * (num / Mathf.Sqrt(sqrMagnitude));
				return true;
			}
			return false;
		}

		// Token: 0x06000FE1 RID: 4065 RVA: 0x0002C8D4 File Offset: 0x0002AAD4
		public static float CalculateTrueRadiusOfSphereCollider(SphereCollider sphere)
		{
			return FImp_ColliderData_Sphere.CalculateTrueRadiusOfSphereCollider(sphere.transform, sphere.radius);
		}

		// Token: 0x06000FE2 RID: 4066 RVA: 0x0002C8E7 File Offset: 0x0002AAE7
		public static float CalculateTrueRadiusOfSphereCollider(CircleCollider2D sphere)
		{
			return FImp_ColliderData_Sphere.CalculateTrueRadiusOfSphereCollider(sphere.transform, sphere.radius);
		}

		// Token: 0x06000FE3 RID: 4067 RVA: 0x0002C8FC File Offset: 0x0002AAFC
		public static float CalculateTrueRadiusOfSphereCollider(Transform transform, float componentRadius)
		{
			float num;
			if (transform.lossyScale.x > transform.lossyScale.y)
			{
				if (transform.lossyScale.x > transform.lossyScale.z)
				{
					num = componentRadius * transform.lossyScale.x;
				}
				else
				{
					num = componentRadius * transform.lossyScale.z;
				}
			}
			else if (transform.lossyScale.y > transform.lossyScale.z)
			{
				num = componentRadius * transform.lossyScale.y;
			}
			else
			{
				num = componentRadius * transform.lossyScale.z;
			}
			return num;
		}

		// Token: 0x04000AE0 RID: 2784
		private float SphereRadius;
	}
}
