using System;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x02000208 RID: 520
	public class FImp_ColliderData_Capsule : FImp_ColliderData_Base
	{
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000FBD RID: 4029 RVA: 0x0002B616 File Offset: 0x00029816
		// (set) Token: 0x06000FBE RID: 4030 RVA: 0x0002B61E File Offset: 0x0002981E
		public CapsuleCollider Capsule { get; private set; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000FBF RID: 4031 RVA: 0x0002B627 File Offset: 0x00029827
		// (set) Token: 0x06000FC0 RID: 4032 RVA: 0x0002B62F File Offset: 0x0002982F
		public CapsuleCollider2D Capsule2D { get; private set; }

		// Token: 0x06000FC1 RID: 4033 RVA: 0x0002B638 File Offset: 0x00029838
		public FImp_ColliderData_Capsule(CapsuleCollider collider)
		{
			this.Is2D = false;
			base.Transform = collider.transform;
			base.Collider = collider;
			base.Transform = collider.transform;
			this.Capsule = collider;
			base.ColliderType = FImp_ColliderData_Base.EFColliderType.Capsule;
			FImp_ColliderData_Capsule.CalculateCapsuleParameters(this.Capsule, ref this.Direction, ref this.radius, ref this.scaleFactor);
			this.RefreshColliderData();
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x0002B6A4 File Offset: 0x000298A4
		public FImp_ColliderData_Capsule(CapsuleCollider2D collider)
		{
			this.Is2D = true;
			base.Transform = collider.transform;
			base.Collider2D = collider;
			base.Transform = collider.transform;
			this.Capsule2D = collider;
			base.ColliderType = FImp_ColliderData_Base.EFColliderType.Capsule;
			FImp_ColliderData_Capsule.CalculateCapsuleParameters(this.Capsule2D, ref this.Direction, ref this.radius, ref this.scaleFactor);
			this.RefreshColliderData();
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x0002B710 File Offset: 0x00029910
		public override void RefreshColliderData()
		{
			if (base.IsStatic)
			{
				return;
			}
			bool flag = false;
			if (!this.previousPosition.VIsSame(base.Transform.position))
			{
				flag = true;
			}
			else if (!base.Transform.rotation.QIsSame(this.previousRotation))
			{
				flag = true;
			}
			else if (!this.Is2D)
			{
				if (this.preRadius != this.Capsule.radius || !this.previousScale.VIsSame(base.Transform.lossyScale))
				{
					FImp_ColliderData_Capsule.CalculateCapsuleParameters(this.Capsule, ref this.Direction, ref this.radius, ref this.scaleFactor);
				}
			}
			else if (this.preRadius != FImp_ColliderData_Capsule.GetCapsule2DRadius(this.Capsule2D) || !this.previousScale.VIsSame(base.Transform.lossyScale))
			{
				FImp_ColliderData_Capsule.CalculateCapsuleParameters(this.Capsule2D, ref this.Direction, ref this.radius, ref this.scaleFactor);
			}
			if (flag)
			{
				if (!this.Is2D)
				{
					FImp_ColliderData_Capsule.GetCapsuleHeadsPositions(this.Capsule, ref this.Top, ref this.Bottom, this.Direction, this.radius, this.scaleFactor);
				}
				else
				{
					FImp_ColliderData_Capsule.GetCapsuleHeadsPositions(this.Capsule2D, ref this.Top, ref this.Bottom, this.Direction, this.radius, this.scaleFactor);
				}
			}
			base.RefreshColliderData();
			this.previousPosition = base.Transform.position;
			this.previousRotation = base.Transform.rotation;
			this.previousScale = base.Transform.lossyScale;
			if (!this.Is2D)
			{
				this.preRadius = this.Capsule.radius;
				return;
			}
			this.preRadius = FImp_ColliderData_Capsule.GetCapsule2DRadius(this.Capsule2D);
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x0002B8C3 File Offset: 0x00029AC3
		public override bool PushIfInside(ref Vector3 point, float pointRadius, Vector3 pointOffset)
		{
			return FImp_ColliderData_Capsule.PushOutFromCapsuleCollider(pointRadius, ref point, this.Top, this.Bottom, this.radius, pointOffset, this.Is2D);
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x0002B8E8 File Offset: 0x00029AE8
		public static bool PushOutFromCapsuleCollider(CapsuleCollider capsule, float segmentColliderRadius, ref Vector3 pos, Vector3 segmentOffset)
		{
			Vector3 zero = Vector3.zero;
			float num = capsule.radius;
			float num2 = 1f;
			FImp_ColliderData_Capsule.CalculateCapsuleParameters(capsule, ref zero, ref num, ref num2);
			Vector3 zero2 = Vector3.zero;
			Vector3 zero3 = Vector3.zero;
			FImp_ColliderData_Capsule.GetCapsuleHeadsPositions(capsule, ref zero2, ref zero3, zero, num, num2);
			return FImp_ColliderData_Capsule.PushOutFromCapsuleCollider(segmentColliderRadius, ref pos, zero2, zero3, num, segmentOffset, false);
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x0002B93C File Offset: 0x00029B3C
		public static bool PushOutFromCapsuleCollider(float segmentColliderRadius, ref Vector3 segmentPos, Vector3 capSphereCenter1, Vector3 capSphereCenter2, float capsuleRadius, Vector3 segmentOffset, bool is2D = false)
		{
			float num = capsuleRadius + segmentColliderRadius;
			Vector3 vector = capSphereCenter2 - capSphereCenter1;
			Vector3 vector2 = segmentPos + segmentOffset - capSphereCenter1;
			if (is2D)
			{
				vector.z = 0f;
				vector2.z = 0f;
			}
			float num2 = Vector3.Dot(vector2, vector);
			if (num2 <= 0f)
			{
				float sqrMagnitude = vector2.sqrMagnitude;
				if (sqrMagnitude > 0f && sqrMagnitude < num * num)
				{
					segmentPos = capSphereCenter1 - segmentOffset + vector2 * (num / Mathf.Sqrt(sqrMagnitude));
					return true;
				}
			}
			else
			{
				float sqrMagnitude2 = vector.sqrMagnitude;
				if (num2 >= sqrMagnitude2)
				{
					vector2 = segmentPos + segmentOffset - capSphereCenter2;
					float sqrMagnitude3 = vector2.sqrMagnitude;
					if (sqrMagnitude3 > 0f && sqrMagnitude3 < num * num)
					{
						segmentPos = capSphereCenter2 - segmentOffset + vector2 * (num / Mathf.Sqrt(sqrMagnitude3));
						return true;
					}
				}
				else if (sqrMagnitude2 > 0f)
				{
					vector2 -= vector * (num2 / sqrMagnitude2);
					float sqrMagnitude4 = vector2.sqrMagnitude;
					if (sqrMagnitude4 > 0f && sqrMagnitude4 < num * num)
					{
						float num3 = Mathf.Sqrt(sqrMagnitude4);
						segmentPos += vector2 * ((num - num3) / num3);
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x0002BA9C File Offset: 0x00029C9C
		protected static void CalculateCapsuleParameters(CapsuleCollider capsule, ref Vector3 direction, ref float trueRadius, ref float scalerFactor)
		{
			Transform transform = capsule.transform;
			float num;
			if (capsule.direction == 1)
			{
				direction = Vector3.up;
				scalerFactor = transform.lossyScale.y;
				num = ((transform.lossyScale.x > transform.lossyScale.z) ? transform.lossyScale.x : transform.lossyScale.z);
			}
			else if (capsule.direction == 0)
			{
				direction = Vector3.right;
				scalerFactor = transform.lossyScale.x;
				num = ((transform.lossyScale.y > transform.lossyScale.z) ? transform.lossyScale.y : transform.lossyScale.z);
			}
			else
			{
				direction = Vector3.forward;
				scalerFactor = transform.lossyScale.z;
				num = ((transform.lossyScale.y > transform.lossyScale.x) ? transform.lossyScale.y : transform.lossyScale.x);
			}
			trueRadius = capsule.radius * num;
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x0002BBAD File Offset: 0x00029DAD
		private static float GetCapsule2DRadius(CapsuleCollider2D capsule)
		{
			if (capsule.direction == CapsuleDirection2D.Vertical)
			{
				return capsule.size.x / 2f;
			}
			return capsule.size.y / 2f;
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x0002BBDA File Offset: 0x00029DDA
		private static float GetCapsule2DHeight(CapsuleCollider2D capsule)
		{
			if (capsule.direction == CapsuleDirection2D.Vertical)
			{
				return capsule.size.y / 2f;
			}
			return capsule.size.x / 2f;
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x0002BC08 File Offset: 0x00029E08
		protected static void CalculateCapsuleParameters(CapsuleCollider2D capsule, ref Vector3 direction, ref float trueRadius, ref float scalerFactor)
		{
			Transform transform = capsule.transform;
			if (capsule.direction == CapsuleDirection2D.Vertical)
			{
				direction = Vector3.up;
				scalerFactor = transform.lossyScale.y;
				float num = ((transform.lossyScale.x > transform.lossyScale.z) ? transform.lossyScale.x : transform.lossyScale.z);
				trueRadius = capsule.size.x / 2f * num;
				return;
			}
			if (capsule.direction == CapsuleDirection2D.Horizontal)
			{
				direction = Vector3.right;
				scalerFactor = transform.lossyScale.x;
				float num = ((transform.lossyScale.y > transform.lossyScale.z) ? transform.lossyScale.y : transform.lossyScale.z);
				trueRadius = capsule.size.y / 2f * num;
			}
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x0002BCEC File Offset: 0x00029EEC
		protected static void GetCapsuleHeadsPositions(CapsuleCollider capsule, ref Vector3 upper, ref Vector3 bottom, Vector3 direction, float radius, float scalerFactor)
		{
			Vector3 vector = direction * (capsule.height / 2f * scalerFactor - radius);
			upper = capsule.transform.position + capsule.transform.TransformDirection(vector) + capsule.transform.TransformVector(capsule.center);
			Vector3 vector2 = -direction * (capsule.height / 2f * scalerFactor - radius);
			bottom = capsule.transform.position + capsule.transform.TransformDirection(vector2) + capsule.transform.TransformVector(capsule.center);
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x0002BDA0 File Offset: 0x00029FA0
		protected static void GetCapsuleHeadsPositions(CapsuleCollider2D capsule, ref Vector3 upper, ref Vector3 bottom, Vector3 direction, float radius, float scalerFactor)
		{
			Vector3 vector = direction * (FImp_ColliderData_Capsule.GetCapsule2DHeight(capsule) * scalerFactor - radius);
			upper = capsule.transform.position + capsule.transform.TransformDirection(vector) + capsule.transform.TransformVector(capsule.offset);
			upper.z = 0f;
			Vector3 vector2 = -direction * (FImp_ColliderData_Capsule.GetCapsule2DHeight(capsule) * scalerFactor - radius);
			bottom = capsule.transform.position + capsule.transform.TransformDirection(vector2) + capsule.transform.TransformVector(capsule.offset);
			bottom.z = 0f;
		}

		// Token: 0x04000AD4 RID: 2772
		private Vector3 Top;

		// Token: 0x04000AD5 RID: 2773
		private Vector3 Bottom;

		// Token: 0x04000AD6 RID: 2774
		private Vector3 Direction;

		// Token: 0x04000AD7 RID: 2775
		private float radius;

		// Token: 0x04000AD8 RID: 2776
		private float scaleFactor;

		// Token: 0x04000AD9 RID: 2777
		private float preRadius;
	}
}
