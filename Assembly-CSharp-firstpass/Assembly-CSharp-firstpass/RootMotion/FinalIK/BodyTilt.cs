using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001EF RID: 495
	public class BodyTilt : OffsetModifier
	{
		// Token: 0x06000ECE RID: 3790 RVA: 0x00024B0F File Offset: 0x00022D0F
		protected override void Start()
		{
			base.Start();
			this.lastForward = base.transform.forward;
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x00024B28 File Offset: 0x00022D28
		protected override void OnModifyOffset()
		{
			Quaternion quaternion = Quaternion.FromToRotation(this.lastForward, base.transform.forward);
			float num = 0f;
			Vector3 zero = Vector3.zero;
			quaternion.ToAngleAxis(out num, out zero);
			if (zero.y > 0f)
			{
				num = -num;
			}
			num *= this.tiltSensitivity * 0.01f;
			num /= base.deltaTime;
			num = Mathf.Clamp(num, -1f, 1f);
			this.tiltAngle = Mathf.Lerp(this.tiltAngle, num, base.deltaTime * this.tiltSpeed);
			float num2 = Mathf.Abs(this.tiltAngle) / 1f;
			if (this.tiltAngle < 0f)
			{
				this.poseRight.Apply(this.ik.solver, num2);
			}
			else
			{
				this.poseLeft.Apply(this.ik.solver, num2);
			}
			this.lastForward = base.transform.forward;
		}

		// Token: 0x04000A6B RID: 2667
		[Tooltip("Speed of tilting")]
		public float tiltSpeed = 6f;

		// Token: 0x04000A6C RID: 2668
		[Tooltip("Sensitivity of tilting")]
		public float tiltSensitivity = 0.07f;

		// Token: 0x04000A6D RID: 2669
		[Tooltip("The OffsetPose components")]
		public OffsetPose poseLeft;

		// Token: 0x04000A6E RID: 2670
		[Tooltip("The OffsetPose components")]
		public OffsetPose poseRight;

		// Token: 0x04000A6F RID: 2671
		private float tiltAngle;

		// Token: 0x04000A70 RID: 2672
		private Vector3 lastForward;
	}
}
