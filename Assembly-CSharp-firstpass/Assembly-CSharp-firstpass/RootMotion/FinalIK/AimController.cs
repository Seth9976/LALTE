using System;
using System.Collections;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001EC RID: 492
	public class AimController : MonoBehaviour
	{
		// Token: 0x06000EC2 RID: 3778 RVA: 0x000243E0 File Offset: 0x000225E0
		private void Start()
		{
			this.lastPosition = this.ik.solver.IKPosition;
			this.dir = this.ik.solver.IKPosition - this.pivot;
			this.ik.solver.target = null;
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x00024438 File Offset: 0x00022638
		private void LateUpdate()
		{
			if (this.target != this.lastTarget)
			{
				if (this.lastTarget == null && this.target != null && this.ik.solver.IKPositionWeight <= 0f)
				{
					this.lastPosition = this.target.position;
					this.dir = this.target.position - this.pivot;
					this.ik.solver.IKPosition = this.target.position + this.offset;
				}
				else
				{
					this.lastPosition = this.ik.solver.IKPosition;
					this.dir = this.ik.solver.IKPosition - this.pivot;
				}
				this.switchWeight = 0f;
				this.lastTarget = this.target;
			}
			this.ik.solver.IKPositionWeight = Mathf.SmoothDamp(this.ik.solver.IKPositionWeight, (this.target != null) ? this.weight : 0f, ref this.weightV, this.weightSmoothTime);
			if (this.ik.solver.IKPositionWeight >= 0.999f)
			{
				this.ik.solver.IKPositionWeight = 1f;
			}
			if (this.ik.solver.IKPositionWeight <= 0.001f)
			{
				this.ik.solver.IKPositionWeight = 0f;
			}
			if (this.ik.solver.IKPositionWeight <= 0f)
			{
				return;
			}
			this.switchWeight = Mathf.SmoothDamp(this.switchWeight, 1f, ref this.switchWeightV, this.targetSwitchSmoothTime);
			if (this.switchWeight >= 0.999f)
			{
				this.switchWeight = 1f;
			}
			if (this.target != null)
			{
				this.ik.solver.IKPosition = Vector3.Lerp(this.lastPosition, this.target.position + this.offset, this.switchWeight);
			}
			if (this.smoothTurnTowardsTarget != this.lastSmoothTowardsTarget)
			{
				this.dir = this.ik.solver.IKPosition - this.pivot;
				this.lastSmoothTowardsTarget = this.smoothTurnTowardsTarget;
			}
			if (this.smoothTurnTowardsTarget)
			{
				Vector3 vector = this.ik.solver.IKPosition - this.pivot;
				this.dir = Vector3.Slerp(this.dir, vector, Time.deltaTime * this.slerpSpeed);
				this.dir = Vector3.RotateTowards(this.dir, vector, Time.deltaTime * this.maxRadiansDelta, this.maxMagnitudeDelta);
				this.ik.solver.IKPosition = this.pivot + this.dir;
			}
			this.ApplyMinDistance();
			this.RootRotation();
			if (this.useAnimatedAimDirection)
			{
				this.ik.solver.axis = this.ik.solver.transform.InverseTransformVector(this.ik.transform.rotation * this.animatedAimDirection);
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000EC4 RID: 3780 RVA: 0x00024782 File Offset: 0x00022982
		private Vector3 pivot
		{
			get
			{
				return this.ik.transform.position + this.ik.transform.rotation * this.pivotOffsetFromRoot;
			}
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x000247B4 File Offset: 0x000229B4
		private void ApplyMinDistance()
		{
			Vector3 pivot = this.pivot;
			Vector3 vector = this.ik.solver.IKPosition - pivot;
			vector = vector.normalized * Mathf.Max(vector.magnitude, this.minDistance);
			this.ik.solver.IKPosition = pivot + vector;
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x00024818 File Offset: 0x00022A18
		private void RootRotation()
		{
			float num = Mathf.Lerp(180f, this.maxRootAngle * this.turnToTargetMlp, this.ik.solver.IKPositionWeight);
			if (num < 180f)
			{
				Vector3 vector = Quaternion.Inverse(this.ik.transform.rotation) * (this.ik.solver.IKPosition - this.pivot);
				float num2 = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
				float num3 = 0f;
				if (num2 > num)
				{
					num3 = num2 - num;
					if (!this.turningToTarget && this.turnToTarget)
					{
						base.StartCoroutine(this.TurnToTarget());
					}
				}
				if (num2 < -num)
				{
					num3 = num2 + num;
					if (!this.turningToTarget && this.turnToTarget)
					{
						base.StartCoroutine(this.TurnToTarget());
					}
				}
				this.ik.transform.rotation = Quaternion.AngleAxis(num3, this.ik.transform.up) * this.ik.transform.rotation;
			}
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x00024932 File Offset: 0x00022B32
		private IEnumerator TurnToTarget()
		{
			this.turningToTarget = true;
			while (this.turnToTargetMlp > 0f)
			{
				this.turnToTargetMlp = Mathf.SmoothDamp(this.turnToTargetMlp, 0f, ref this.turnToTargetMlpV, this.turnToTargetTime);
				if (this.turnToTargetMlp < 0.01f)
				{
					this.turnToTargetMlp = 0f;
				}
				yield return null;
			}
			this.turnToTargetMlp = 1f;
			this.turningToTarget = false;
			yield break;
		}

		// Token: 0x04000A4D RID: 2637
		[Tooltip("Reference to the AimIK component.")]
		public AimIK ik;

		// Token: 0x04000A4E RID: 2638
		[Tooltip("Master weight of the IK solver.")]
		[Range(0f, 1f)]
		public float weight = 1f;

		// Token: 0x04000A4F RID: 2639
		[Header("Target Smoothing")]
		[Tooltip("The target to aim at. Do not use the Target transform that is assigned to AimIK. Set to null if you wish to stop aiming.")]
		public Transform target;

		// Token: 0x04000A50 RID: 2640
		[Tooltip("The time it takes to switch targets.")]
		public float targetSwitchSmoothTime = 0.3f;

		// Token: 0x04000A51 RID: 2641
		[Tooltip("The time it takes to blend in/out of AimIK weight.")]
		public float weightSmoothTime = 0.3f;

		// Token: 0x04000A52 RID: 2642
		[Header("Turning Towards The Target")]
		[Tooltip("Enables smooth turning towards the target according to the parameters under this header.")]
		public bool smoothTurnTowardsTarget = true;

		// Token: 0x04000A53 RID: 2643
		[Tooltip("Speed of turning towards the target using Vector3.RotateTowards.")]
		public float maxRadiansDelta = 3f;

		// Token: 0x04000A54 RID: 2644
		[Tooltip("Speed of moving towards the target using Vector3.RotateTowards.")]
		public float maxMagnitudeDelta = 3f;

		// Token: 0x04000A55 RID: 2645
		[Tooltip("Speed of slerping towards the target.")]
		public float slerpSpeed = 3f;

		// Token: 0x04000A56 RID: 2646
		[Tooltip("The position of the pivot that the aim target is rotated around relative to the root of the character.")]
		public Vector3 pivotOffsetFromRoot = Vector3.up;

		// Token: 0x04000A57 RID: 2647
		[Tooltip("Minimum distance of aiming from the first bone. Keeps the solver from failing if the target is too close.")]
		public float minDistance = 1f;

		// Token: 0x04000A58 RID: 2648
		[Tooltip("Offset applied to the target in world space. Convenient for scripting aiming inaccuracy.")]
		public Vector3 offset;

		// Token: 0x04000A59 RID: 2649
		[Header("RootRotation")]
		[Tooltip("Character root will be rotate around the Y axis to keep root forward within this angle from the aiming direction.")]
		[Range(0f, 180f)]
		public float maxRootAngle = 45f;

		// Token: 0x04000A5A RID: 2650
		[Tooltip("If enabled, aligns the root forward to target direction after 'Max Root Angle' has been exceeded.")]
		public bool turnToTarget;

		// Token: 0x04000A5B RID: 2651
		[Tooltip("The time of turning towards the target direction if 'Max Root Angle has been exceeded and 'Turn To Target' is enabled.")]
		public float turnToTargetTime = 0.2f;

		// Token: 0x04000A5C RID: 2652
		[Header("Mode")]
		[Tooltip("If true, AimIK will consider whatever the current direction of the weapon to be the forward aiming direction and work additively on top of that. This enables you to use recoil and reloading animations seamlessly with AimIK. Adjust the Vector3 value below if the weapon is not aiming perfectly forward in the aiming animation clip.")]
		public bool useAnimatedAimDirection;

		// Token: 0x04000A5D RID: 2653
		[Tooltip("The direction of the animated weapon aiming in character space. Tweak this value to adjust the aiming. 'Use Animated Aim Direction' must be enabled for this property to work.")]
		public Vector3 animatedAimDirection = Vector3.forward;

		// Token: 0x04000A5E RID: 2654
		private Transform lastTarget;

		// Token: 0x04000A5F RID: 2655
		private float switchWeight;

		// Token: 0x04000A60 RID: 2656
		private float switchWeightV;

		// Token: 0x04000A61 RID: 2657
		private float weightV;

		// Token: 0x04000A62 RID: 2658
		private Vector3 lastPosition;

		// Token: 0x04000A63 RID: 2659
		private Vector3 dir;

		// Token: 0x04000A64 RID: 2660
		private bool lastSmoothTowardsTarget;

		// Token: 0x04000A65 RID: 2661
		private bool turningToTarget;

		// Token: 0x04000A66 RID: 2662
		private float turnToTargetMlp = 1f;

		// Token: 0x04000A67 RID: 2663
		private float turnToTargetMlpV;
	}
}
