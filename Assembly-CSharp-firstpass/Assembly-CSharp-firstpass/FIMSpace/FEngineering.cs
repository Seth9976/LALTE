using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x02000202 RID: 514
	public static class FEngineering
	{
		// Token: 0x06000F3A RID: 3898 RVA: 0x000280EE File Offset: 0x000262EE
		public static bool VIsZero(this Vector3 vec)
		{
			return vec.sqrMagnitude == 0f;
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x00028101 File Offset: 0x00026301
		public static bool VIsSame(this Vector3 vec1, Vector3 vec2)
		{
			return vec1.x == vec2.x && vec1.y == vec2.y && vec1.z == vec2.z;
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x00028134 File Offset: 0x00026334
		public static Vector3 TransformVector(this Quaternion parentRot, Vector3 parentLossyScale, Vector3 childLocalPos)
		{
			return parentRot * Vector3.Scale(childLocalPos, parentLossyScale);
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x00028144 File Offset: 0x00026344
		public static Vector3 TransformInDirection(this Quaternion childRotation, Vector3 parentLossyScale, Vector3 childLocalPos)
		{
			return childRotation * Vector3.Scale(childLocalPos, new Vector3((float)((parentLossyScale.x > 0f) ? 1 : (-1)), (float)((parentLossyScale.y > 0f) ? 1 : (-1)), (float)((parentLossyScale.y > 0f) ? 1 : (-1))));
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x00028198 File Offset: 0x00026398
		public static Vector3 InverseTransformVector(this Quaternion tRotation, Vector3 tLossyScale, Vector3 worldPos)
		{
			worldPos = Quaternion.Inverse(tRotation) * worldPos;
			return new Vector3(worldPos.x / tLossyScale.x, worldPos.y / tLossyScale.y, worldPos.z / tLossyScale.z);
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x000281D4 File Offset: 0x000263D4
		public static Vector3 VAxis2DLimit(this Transform parent, Vector3 parentPos, Vector3 childPos, int axis = 3)
		{
			if (axis == 3)
			{
				FEngineering.axis2DProjection.SetNormalAndPosition(parent.forward, parentPos);
			}
			else if (axis == 2)
			{
				FEngineering.axis2DProjection.SetNormalAndPosition(parent.up, parentPos);
			}
			else
			{
				FEngineering.axis2DProjection.SetNormalAndPosition(parent.right, parentPos);
			}
			return FEngineering.axis2DProjection.normal * FEngineering.axis2DProjection.GetDistanceToPoint(childPos);
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x0002823A File Offset: 0x0002643A
		public static Quaternion QToLocal(this Quaternion parentRotation, Quaternion worldRotation)
		{
			return Quaternion.Inverse(parentRotation) * worldRotation;
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x00028248 File Offset: 0x00026448
		public static Quaternion QToWorld(this Quaternion parentRotation, Quaternion localRotation)
		{
			return parentRotation * localRotation;
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x00028251 File Offset: 0x00026451
		public static Quaternion QRotateChild(this Quaternion offset, Quaternion parentRot, Quaternion childLocalRot)
		{
			return offset * parentRot * childLocalRot;
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x00028260 File Offset: 0x00026460
		public static Quaternion ClampRotation(this Vector3 current, Vector3 bounds)
		{
			FEngineering.WrapVector(current);
			if (current.x < -bounds.x)
			{
				current.x = -bounds.x;
			}
			else if (current.x > bounds.x)
			{
				current.x = bounds.x;
			}
			if (current.y < -bounds.y)
			{
				current.y = -bounds.y;
			}
			else if (current.y > bounds.y)
			{
				current.y = bounds.y;
			}
			if (current.z < -bounds.z)
			{
				current.z = -bounds.z;
			}
			else if (current.z > bounds.z)
			{
				current.z = bounds.z;
			}
			return Quaternion.Euler(current);
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x00028328 File Offset: 0x00026528
		public static Vector3 QToAngularVelocity(this Quaternion deltaRotation, bool fix = false)
		{
			float num;
			Vector3 vector;
			deltaRotation.ToAngleAxis(out num, out vector);
			if (num == 0f)
			{
				return Vector3.zero;
			}
			num = Mathf.DeltaAngle(0f, num);
			vector *= num * 0.017453292f;
			if (fix)
			{
				vector /= Time.fixedDeltaTime;
			}
			if (float.IsNaN(vector.x))
			{
				return Vector3.zero;
			}
			if (float.IsNaN(vector.y))
			{
				return Vector3.zero;
			}
			if (float.IsNaN(vector.z))
			{
				return Vector3.zero;
			}
			return vector;
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x000283B3 File Offset: 0x000265B3
		public static Vector3 QToAngularVelocity(this Quaternion currentRotation, Quaternion targetRotation, bool fix = false)
		{
			return (targetRotation * Quaternion.Inverse(currentRotation)).QToAngularVelocity(fix);
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x000283C7 File Offset: 0x000265C7
		public static bool QIsZero(this Quaternion rot)
		{
			return rot.x == 0f && rot.y == 0f && rot.z == 0f;
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x000283F8 File Offset: 0x000265F8
		public static bool QIsSame(this Quaternion rot1, Quaternion rot2)
		{
			return rot1.x == rot2.x && rot1.y == rot2.y && rot1.z == rot2.z && rot1.w == rot2.w;
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x00028446 File Offset: 0x00026646
		public static float WrapAngle(float angle)
		{
			angle %= 360f;
			if (angle > 180f)
			{
				return angle - 360f;
			}
			return angle;
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x00028462 File Offset: 0x00026662
		public static Vector3 WrapVector(Vector3 angles)
		{
			return new Vector3(FEngineering.WrapAngle(angles.x), FEngineering.WrapAngle(angles.y), FEngineering.WrapAngle(angles.z));
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x0002848A File Offset: 0x0002668A
		public static float UnwrapAngle(float angle)
		{
			if (angle >= 0f)
			{
				return angle;
			}
			angle = -angle % 360f;
			return 360f - angle;
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x000284A7 File Offset: 0x000266A7
		public static Vector3 UnwrapVector(Vector3 angles)
		{
			return new Vector3(FEngineering.UnwrapAngle(angles.x), FEngineering.UnwrapAngle(angles.y), FEngineering.UnwrapAngle(angles.z));
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x000284CF File Offset: 0x000266CF
		public static Quaternion SmoothDampRotation(this Quaternion current, Quaternion target, ref Quaternion velocityRef, float duration, float delta)
		{
			return current.SmoothDampRotation(target, ref velocityRef, duration, float.PositiveInfinity, delta);
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x000284E4 File Offset: 0x000266E4
		public static Quaternion SmoothDampRotation(this Quaternion current, Quaternion target, ref Quaternion velocityRef, float duration, float maxSpeed, float delta)
		{
			float num = ((Quaternion.Dot(current, target) > 0f) ? 1f : (-1f));
			target.x *= num;
			target.y *= num;
			target.z *= num;
			target.w *= num;
			Vector4 normalized = new Vector4(Mathf.SmoothDamp(current.x, target.x, ref velocityRef.x, duration, maxSpeed, delta), Mathf.SmoothDamp(current.y, target.y, ref velocityRef.y, duration, maxSpeed, delta), Mathf.SmoothDamp(current.z, target.z, ref velocityRef.z, duration, maxSpeed, delta), Mathf.SmoothDamp(current.w, target.w, ref velocityRef.w, duration, maxSpeed, delta)).normalized;
			Vector4 vector = Vector4.Project(new Vector4(velocityRef.x, velocityRef.y, velocityRef.z, velocityRef.w), normalized);
			velocityRef.x -= vector.x;
			velocityRef.y -= vector.y;
			velocityRef.z -= vector.z;
			velocityRef.w -= vector.w;
			return new Quaternion(normalized.x, normalized.y, normalized.z, normalized.w);
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x0002863B File Offset: 0x0002683B
		public static bool SameDirection(this float a, float b)
		{
			return (a > 0f && b > 0f) || (a < 0f && b < 0f);
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x00028664 File Offset: 0x00026864
		public static float PointDisperse01(int index, int baseV = 2)
		{
			float num = 0f;
			float num2 = 1f / (float)baseV;
			int i = index;
			while (i > 0)
			{
				num += num2 * (float)(i % baseV);
				i = Mathf.FloorToInt((float)(i / baseV));
				num2 /= (float)baseV;
			}
			return num;
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x000286A4 File Offset: 0x000268A4
		public static float PointDisperse(int index, int baseV = 2)
		{
			float num = 0f;
			float num2 = 1f / (float)baseV;
			int i = index;
			while (i > 0)
			{
				num += num2 * (float)(i % baseV);
				i = Mathf.FloorToInt((float)(i / baseV));
				num2 /= (float)baseV;
			}
			return num - 0.5f;
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x000286E8 File Offset: 0x000268E8
		public static float GetScaler(this Transform transform)
		{
			float num;
			if (transform.lossyScale.x > transform.lossyScale.y)
			{
				if (transform.lossyScale.y > transform.lossyScale.z)
				{
					num = transform.lossyScale.y;
				}
				else
				{
					num = transform.lossyScale.z;
				}
			}
			else
			{
				num = transform.lossyScale.x;
			}
			return num;
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x0002874E File Offset: 0x0002694E
		public static Vector3 PosFromMatrix(this Matrix4x4 m)
		{
			return m.GetColumn(3);
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x0002875D File Offset: 0x0002695D
		public static Quaternion RotFromMatrix(this Matrix4x4 m)
		{
			return Quaternion.LookRotation(m.GetColumn(2), m.GetColumn(1));
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x00028780 File Offset: 0x00026980
		public static Vector3 ScaleFromMatrix(this Matrix4x4 m)
		{
			return new Vector3(m.GetColumn(0).magnitude, m.GetColumn(1).magnitude, m.GetColumn(2).magnitude);
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x000287C4 File Offset: 0x000269C4
		public static Bounds RotateBoundsByMatrix(this Bounds b, Quaternion rotation)
		{
			if (rotation.QIsZero())
			{
				return b;
			}
			Matrix4x4 matrix4x = Matrix4x4.Rotate(rotation);
			Bounds bounds = default(Bounds);
			Vector3 vector = matrix4x.MultiplyPoint(new Vector3(b.max.x, b.min.y, b.max.z));
			Vector3 vector2 = matrix4x.MultiplyPoint(new Vector3(b.max.x, b.min.y, b.min.z));
			Vector3 vector3 = matrix4x.MultiplyPoint(new Vector3(b.min.x, b.min.y, b.min.z));
			Vector3 vector4 = matrix4x.MultiplyPoint(new Vector3(b.min.x, b.min.y, b.max.z));
			bounds.Encapsulate(vector);
			bounds.Encapsulate(vector2);
			bounds.Encapsulate(vector3);
			bounds.Encapsulate(vector4);
			Vector3 vector5 = matrix4x.MultiplyPoint(new Vector3(b.max.x, b.max.y, b.max.z));
			Vector3 vector6 = matrix4x.MultiplyPoint(new Vector3(b.max.x, b.max.y, b.min.z));
			Vector3 vector7 = matrix4x.MultiplyPoint(new Vector3(b.min.x, b.max.y, b.min.z));
			Vector3 vector8 = matrix4x.MultiplyPoint(new Vector3(b.min.x, b.max.y, b.max.z));
			bounds.Encapsulate(vector5);
			bounds.Encapsulate(vector6);
			bounds.Encapsulate(vector7);
			bounds.Encapsulate(vector8);
			return bounds;
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x000289C0 File Offset: 0x00026BC0
		public static Bounds RotateLocalBounds(this Bounds b, Quaternion rotation)
		{
			float num = Quaternion.Angle(rotation, Quaternion.identity);
			if (num > 45f && num < 135f)
			{
				b.size = new Vector3(b.size.z, b.size.y, b.size.x);
			}
			if (num < 315f && num > 225f)
			{
				b.size = new Vector3(b.size.z, b.size.y, b.size.x);
			}
			return b;
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x00028A5C File Offset: 0x00026C5C
		public static int[] GetLayermaskValues(int mask, int optionsCount)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < optionsCount; i++)
			{
				int num = 1 << i;
				if ((mask & num) != 0)
				{
					list.Add(i);
				}
			}
			return list.ToArray();
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000F58 RID: 3928 RVA: 0x00028A94 File Offset: 0x00026C94
		public static PhysicMaterial PMSliding
		{
			get
			{
				if (FEngineering._slidingMat)
				{
					return FEngineering._slidingMat;
				}
				FEngineering._slidingMat = new PhysicMaterial("Slide");
				FEngineering._slidingMat.frictionCombine = PhysicMaterialCombine.Minimum;
				FEngineering._slidingMat.dynamicFriction = 0f;
				FEngineering._slidingMat.staticFriction = 0f;
				return FEngineering._slidingMat;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000F59 RID: 3929 RVA: 0x00028AF0 File Offset: 0x00026CF0
		public static PhysicMaterial PMFrict
		{
			get
			{
				if (FEngineering._frictMat)
				{
					return FEngineering._frictMat;
				}
				FEngineering._frictMat = new PhysicMaterial("Friction");
				FEngineering._frictMat.frictionCombine = PhysicMaterialCombine.Maximum;
				FEngineering._frictMat.dynamicFriction = 10f;
				FEngineering._frictMat.staticFriction = 10f;
				return FEngineering._frictMat;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000F5A RID: 3930 RVA: 0x00028B4C File Offset: 0x00026D4C
		public static PhysicsMaterial2D PMSliding2D
		{
			get
			{
				if (FEngineering._slidingMat2D)
				{
					return FEngineering._slidingMat2D;
				}
				FEngineering._slidingMat2D = new PhysicsMaterial2D("Slide2D");
				FEngineering._slidingMat2D.friction = 0f;
				return FEngineering._slidingMat2D;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000F5B RID: 3931 RVA: 0x00028B83 File Offset: 0x00026D83
		public static PhysicsMaterial2D PMFrict2D
		{
			get
			{
				if (FEngineering._frictMat2D)
				{
					return FEngineering._frictMat2D;
				}
				FEngineering._frictMat2D = new PhysicsMaterial2D("Friction2D");
				FEngineering._frictMat2D.friction = 5f;
				return FEngineering._frictMat2D;
			}
		}

		// Token: 0x04000ABA RID: 2746
		private static Plane axis2DProjection;

		// Token: 0x04000ABB RID: 2747
		private static PhysicMaterial _slidingMat;

		// Token: 0x04000ABC RID: 2748
		private static PhysicMaterial _frictMat;

		// Token: 0x04000ABD RID: 2749
		private static PhysicsMaterial2D _slidingMat2D;

		// Token: 0x04000ABE RID: 2750
		private static PhysicsMaterial2D _frictMat2D;
	}
}
