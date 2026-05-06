using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001EB RID: 491
	[HelpURL("http://www.root-motion.com/finalikdox/html/page14.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Rotation Limits/Rotation Limit Spline")]
	public class RotationLimitSpline : RotationLimit
	{
		// Token: 0x06000EBA RID: 3770 RVA: 0x000242B7 File Offset: 0x000224B7
		[ContextMenu("User Manual")]
		private void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page14.html");
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x000242C3 File Offset: 0x000224C3
		[ContextMenu("Scrpt Reference")]
		private void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_rotation_limit_spline.html");
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x000242CF File Offset: 0x000224CF
		[ContextMenu("Support Group")]
		private void SupportGroup()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x000242DB File Offset: 0x000224DB
		[ContextMenu("Asset Store Thread")]
		private void ASThread()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x000242E7 File Offset: 0x000224E7
		public void SetSpline(Keyframe[] keyframes)
		{
			this.spline.keys = keyframes;
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x000242F5 File Offset: 0x000224F5
		protected override Quaternion LimitRotation(Quaternion rotation)
		{
			return RotationLimit.LimitTwist(this.LimitSwing(rotation), this.axis, base.secondaryAxis, this.twistLimit);
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x00024318 File Offset: 0x00022518
		public Quaternion LimitSwing(Quaternion rotation)
		{
			if (this.axis == Vector3.zero)
			{
				return rotation;
			}
			if (rotation == Quaternion.identity)
			{
				return rotation;
			}
			Vector3 vector = rotation * this.axis;
			float num = RotationLimit.GetOrthogonalAngle(vector, base.secondaryAxis, this.axis);
			if (Vector3.Dot(vector, base.crossAxis) < 0f)
			{
				num = 180f + (180f - num);
			}
			float num2 = this.spline.Evaluate(num);
			Quaternion quaternion = Quaternion.FromToRotation(this.axis, vector);
			Quaternion quaternion2 = Quaternion.RotateTowards(Quaternion.identity, quaternion, num2);
			return Quaternion.FromToRotation(vector, quaternion2 * this.axis) * rotation;
		}

		// Token: 0x04000A4B RID: 2635
		[Range(0f, 180f)]
		public float twistLimit = 180f;

		// Token: 0x04000A4C RID: 2636
		[SerializeField]
		[HideInInspector]
		public AnimationCurve spline;
	}
}
