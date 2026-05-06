using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001F4 RID: 500
	public class LookAtController : MonoBehaviour
	{
		// Token: 0x06000EDE RID: 3806 RVA: 0x00024F89 File Offset: 0x00023189
		private void Start()
		{
			this.lastPosition = this.ik.solver.IKPosition;
			this.dir = this.ik.solver.IKPosition - this.pivot;
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x00024FC4 File Offset: 0x000231C4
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
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x000252C6 File Offset: 0x000234C6
		private Vector3 pivot
		{
			get
			{
				return this.ik.transform.position + this.ik.transform.rotation * this.pivotOffsetFromRoot;
			}
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x000252F8 File Offset: 0x000234F8
		private void ApplyMinDistance()
		{
			Vector3 pivot = this.pivot;
			Vector3 vector = this.ik.solver.IKPosition - pivot;
			vector = vector.normalized * Mathf.Max(vector.magnitude, this.minDistance);
			this.ik.solver.IKPosition = pivot + vector;
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x0002535C File Offset: 0x0002355C
		private void RootRotation()
		{
			float num = Mathf.Lerp(180f, this.maxRootAngle, this.ik.solver.IKPositionWeight);
			if (num < 180f)
			{
				Vector3 vector = Quaternion.Inverse(this.ik.transform.rotation) * (this.ik.solver.IKPosition - this.pivot);
				float num2 = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
				float num3 = 0f;
				if (num2 > num)
				{
					num3 = num2 - num;
				}
				if (num2 < -num)
				{
					num3 = num2 + num;
				}
				this.ik.transform.rotation = Quaternion.AngleAxis(num3, this.ik.transform.up) * this.ik.transform.rotation;
			}
		}

		// Token: 0x04000A79 RID: 2681
		public LookAtIK ik;

		// Token: 0x04000A7A RID: 2682
		[Header("Target Smoothing")]
		[Tooltip("The target to look at. Do not use the Target transform that is assigned to LookAtIK. Set to null if you wish to stop looking.")]
		public Transform target;

		// Token: 0x04000A7B RID: 2683
		[Range(0f, 1f)]
		public float weight = 1f;

		// Token: 0x04000A7C RID: 2684
		public Vector3 offset;

		// Token: 0x04000A7D RID: 2685
		[Tooltip("The time it takes to switch targets.")]
		public float targetSwitchSmoothTime = 0.3f;

		// Token: 0x04000A7E RID: 2686
		[Tooltip("The time it takes to blend in/out of LookAtIK weight.")]
		public float weightSmoothTime = 0.3f;

		// Token: 0x04000A7F RID: 2687
		[Header("Turning Towards The Target")]
		[Tooltip("Enables smooth turning towards the target according to the parameters under this header.")]
		public bool smoothTurnTowardsTarget = true;

		// Token: 0x04000A80 RID: 2688
		[Tooltip("Speed of turning towards the target using Vector3.RotateTowards.")]
		public float maxRadiansDelta = 3f;

		// Token: 0x04000A81 RID: 2689
		[Tooltip("Speed of moving towards the target using Vector3.RotateTowards.")]
		public float maxMagnitudeDelta = 3f;

		// Token: 0x04000A82 RID: 2690
		[Tooltip("Speed of slerping towards the target.")]
		public float slerpSpeed = 3f;

		// Token: 0x04000A83 RID: 2691
		[Tooltip("The position of the pivot that the look at target is rotated around relative to the root of the character.")]
		public Vector3 pivotOffsetFromRoot = Vector3.up;

		// Token: 0x04000A84 RID: 2692
		[Tooltip("Minimum distance of looking from the first bone. Keeps the solver from failing if the target is too close.")]
		public float minDistance = 1f;

		// Token: 0x04000A85 RID: 2693
		[Header("RootRotation")]
		[Tooltip("Character root will be rotate around the Y axis to keep root forward within this angle from the look direction.")]
		[Range(0f, 180f)]
		public float maxRootAngle = 45f;

		// Token: 0x04000A86 RID: 2694
		private Transform lastTarget;

		// Token: 0x04000A87 RID: 2695
		private float switchWeight;

		// Token: 0x04000A88 RID: 2696
		private float switchWeightV;

		// Token: 0x04000A89 RID: 2697
		private float weightV;

		// Token: 0x04000A8A RID: 2698
		private Vector3 lastPosition;

		// Token: 0x04000A8B RID: 2699
		private Vector3 dir;

		// Token: 0x04000A8C RID: 2700
		private bool lastSmoothTowardsTarget;
	}
}
