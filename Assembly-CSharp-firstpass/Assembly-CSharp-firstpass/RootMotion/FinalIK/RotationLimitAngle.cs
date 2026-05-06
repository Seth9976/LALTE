using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001E8 RID: 488
	[HelpURL("http://www.root-motion.com/finalikdox/html/page14.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Rotation Limits/Rotation Limit Angle")]
	public class RotationLimitAngle : RotationLimit
	{
		// Token: 0x06000E9C RID: 3740 RVA: 0x00023903 File Offset: 0x00021B03
		[ContextMenu("User Manual")]
		private void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page14.html");
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x0002390F File Offset: 0x00021B0F
		[ContextMenu("Scrpt Reference")]
		private void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_rotation_limit_angle.html");
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x0002391B File Offset: 0x00021B1B
		[ContextMenu("Support Group")]
		private void SupportGroup()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x00023927 File Offset: 0x00021B27
		[ContextMenu("Asset Store Thread")]
		private void ASThread()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x00023933 File Offset: 0x00021B33
		protected override Quaternion LimitRotation(Quaternion rotation)
		{
			return RotationLimit.LimitTwist(this.LimitSwing(rotation), this.axis, base.secondaryAxis, this.twistLimit);
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x00023954 File Offset: 0x00021B54
		private Quaternion LimitSwing(Quaternion rotation)
		{
			if (this.axis == Vector3.zero)
			{
				return rotation;
			}
			if (rotation == Quaternion.identity)
			{
				return rotation;
			}
			if (this.limit >= 180f)
			{
				return rotation;
			}
			Vector3 vector = rotation * this.axis;
			Quaternion quaternion = Quaternion.FromToRotation(this.axis, vector);
			Quaternion quaternion2 = Quaternion.RotateTowards(Quaternion.identity, quaternion, this.limit);
			return Quaternion.FromToRotation(vector, quaternion2 * this.axis) * rotation;
		}

		// Token: 0x04000A3E RID: 2622
		[Range(0f, 180f)]
		public float limit = 45f;

		// Token: 0x04000A3F RID: 2623
		[Range(0f, 180f)]
		public float twistLimit = 180f;
	}
}
