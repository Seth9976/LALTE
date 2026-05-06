using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001E9 RID: 489
	[HelpURL("http://www.root-motion.com/finalikdox/html/page14.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Rotation Limits/Rotation Limit Hinge")]
	public class RotationLimitHinge : RotationLimit
	{
		// Token: 0x06000EA3 RID: 3747 RVA: 0x000239F5 File Offset: 0x00021BF5
		[ContextMenu("User Manual")]
		private void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page14.html");
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x00023A01 File Offset: 0x00021C01
		[ContextMenu("Scrpt Reference")]
		private void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_rotation_limit_hinge.html");
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x00023A0D File Offset: 0x00021C0D
		[ContextMenu("Support Group")]
		private void SupportGroup()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x00023A19 File Offset: 0x00021C19
		[ContextMenu("Asset Store Thread")]
		private void ASThread()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x00023A25 File Offset: 0x00021C25
		protected override Quaternion LimitRotation(Quaternion rotation)
		{
			this.lastRotation = this.LimitHinge(rotation);
			return this.lastRotation;
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x00023A3C File Offset: 0x00021C3C
		private Quaternion LimitHinge(Quaternion rotation)
		{
			if (this.min == 0f && this.max == 0f && this.useLimits)
			{
				return Quaternion.AngleAxis(0f, this.axis);
			}
			Quaternion quaternion = RotationLimit.Limit1DOF(rotation, this.axis);
			if (!this.useLimits)
			{
				return quaternion;
			}
			Quaternion quaternion2 = quaternion * Quaternion.Inverse(this.lastRotation);
			float num = Quaternion.Angle(Quaternion.identity, quaternion2);
			Vector3 vector = new Vector3(this.axis.z, this.axis.x, this.axis.y);
			Vector3 vector2 = Vector3.Cross(vector, this.axis);
			if (Vector3.Dot(quaternion2 * vector, vector2) > 0f)
			{
				num = -num;
			}
			this.lastAngle = Mathf.Clamp(this.lastAngle + num, this.min, this.max);
			return Quaternion.AngleAxis(this.lastAngle, this.axis);
		}

		// Token: 0x04000A40 RID: 2624
		public bool useLimits = true;

		// Token: 0x04000A41 RID: 2625
		public float min = -45f;

		// Token: 0x04000A42 RID: 2626
		public float max = 90f;

		// Token: 0x04000A43 RID: 2627
		[HideInInspector]
		public float zeroAxisDisplayOffset;

		// Token: 0x04000A44 RID: 2628
		private Quaternion lastRotation = Quaternion.identity;

		// Token: 0x04000A45 RID: 2629
		private float lastAngle;
	}
}
