using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x02000191 RID: 401
	public class AxisTools
	{
		// Token: 0x06000A9F RID: 2719 RVA: 0x0000A630 File Offset: 0x00008830
		public static Vector3 ToVector3(Axis axis)
		{
			if (axis == Axis.X)
			{
				return Vector3.right;
			}
			if (axis == Axis.Y)
			{
				return Vector3.up;
			}
			return Vector3.forward;
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x0000A64C File Offset: 0x0000884C
		public static Axis ToAxis(Vector3 v)
		{
			float num = Mathf.Abs(v.x);
			float num2 = Mathf.Abs(v.y);
			float num3 = Mathf.Abs(v.z);
			Axis axis = Axis.X;
			if (num2 > num && num2 > num3)
			{
				axis = Axis.Y;
			}
			if (num3 > num && num3 > num2)
			{
				axis = Axis.Z;
			}
			return axis;
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x0000A694 File Offset: 0x00008894
		public static Axis GetAxisToPoint(Transform t, Vector3 worldPosition)
		{
			Vector3 axisVectorToPoint = AxisTools.GetAxisVectorToPoint(t, worldPosition);
			if (axisVectorToPoint == Vector3.right)
			{
				return Axis.X;
			}
			if (axisVectorToPoint == Vector3.up)
			{
				return Axis.Y;
			}
			return Axis.Z;
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x0000A6C8 File Offset: 0x000088C8
		public static Axis GetAxisToDirection(Transform t, Vector3 direction)
		{
			Vector3 axisVectorToDirection = AxisTools.GetAxisVectorToDirection(t, direction);
			if (axisVectorToDirection == Vector3.right)
			{
				return Axis.X;
			}
			if (axisVectorToDirection == Vector3.up)
			{
				return Axis.Y;
			}
			return Axis.Z;
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x0000A6FC File Offset: 0x000088FC
		public static Vector3 GetAxisVectorToPoint(Transform t, Vector3 worldPosition)
		{
			return AxisTools.GetAxisVectorToDirection(t, worldPosition - t.position);
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x0000A710 File Offset: 0x00008910
		public static Vector3 GetAxisVectorToDirection(Transform t, Vector3 direction)
		{
			return AxisTools.GetAxisVectorToDirection(t.rotation, direction);
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x0000A720 File Offset: 0x00008920
		public static Vector3 GetAxisVectorToDirection(Quaternion r, Vector3 direction)
		{
			direction = direction.normalized;
			Vector3 vector = Vector3.right;
			float num = Mathf.Abs(Vector3.Dot(Vector3.Normalize(r * Vector3.right), direction));
			float num2 = Mathf.Abs(Vector3.Dot(Vector3.Normalize(r * Vector3.up), direction));
			if (num2 > num)
			{
				vector = Vector3.up;
			}
			float num3 = Mathf.Abs(Vector3.Dot(Vector3.Normalize(r * Vector3.forward), direction));
			if (num3 > num && num3 > num2)
			{
				vector = Vector3.forward;
			}
			return vector;
		}
	}
}
