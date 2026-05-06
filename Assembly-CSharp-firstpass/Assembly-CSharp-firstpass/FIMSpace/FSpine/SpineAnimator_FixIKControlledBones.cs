using System;
using UnityEngine;

namespace FIMSpace.FSpine
{
	// Token: 0x02000215 RID: 533
	[DefaultExecutionOrder(-12)]
	[AddComponentMenu("FImpossible Creations/Spine Animator Utilities/Spine Animator IK Controlled Bone Fixer")]
	public class SpineAnimator_FixIKControlledBones : MonoBehaviour
	{
		// Token: 0x0600105D RID: 4189 RVA: 0x000303E7 File Offset: 0x0002E5E7
		private void Start()
		{
			this.initLocalPos = base.transform.localPosition;
			this.initLocalRot = base.transform.localRotation;
		}

		// Token: 0x0600105E RID: 4190 RVA: 0x0003040B File Offset: 0x0002E60B
		public void Calibration()
		{
			if (!this.Calibrate)
			{
				return;
			}
			base.transform.localPosition = this.initLocalPos;
			base.transform.localRotation = this.initLocalRot;
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x00030438 File Offset: 0x0002E638
		public void UpdateOnAnimator()
		{
			if (!base.enabled)
			{
				return;
			}
			this.localRotation = this.SkeletonParentBone.rotation.QToLocal(base.transform.rotation);
			this.localPosition = this.SkeletonParentBone.InverseTransformPoint(base.transform.position);
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x0003048C File Offset: 0x0002E68C
		public void UpdateAfterProcedural()
		{
			if (!base.enabled)
			{
				return;
			}
			base.transform.rotation = this.SkeletonParentBone.rotation.QToWorld(this.localRotation);
			base.transform.position = this.SkeletonParentBone.TransformPoint(this.localPosition);
		}

		// Token: 0x04000B4C RID: 2892
		public Transform SkeletonParentBone;

		// Token: 0x04000B4D RID: 2893
		[Tooltip("If bones are twisting with this option off you should turn it on (calibrating bone if it's animation don't use keyframes)")]
		public bool Calibrate = true;

		// Token: 0x04000B4E RID: 2894
		private Quaternion initLocalRot;

		// Token: 0x04000B4F RID: 2895
		private Vector3 initLocalPos;

		// Token: 0x04000B50 RID: 2896
		private Quaternion localRotation;

		// Token: 0x04000B51 RID: 2897
		private Vector3 localPosition;
	}
}
