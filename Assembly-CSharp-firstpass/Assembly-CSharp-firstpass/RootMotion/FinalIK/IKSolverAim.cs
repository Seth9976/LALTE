using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001CD RID: 461
	[Serializable]
	public class IKSolverAim : IKSolverHeuristic
	{
		// Token: 0x06000CE3 RID: 3299 RVA: 0x000170F8 File Offset: 0x000152F8
		public float GetAngle()
		{
			return Vector3.Angle(this.transformAxis, this.IKPosition - this.transform.position);
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x0001711B File Offset: 0x0001531B
		public Vector3 transformAxis
		{
			get
			{
				return this.transform.rotation * this.axis;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000CE5 RID: 3301 RVA: 0x00017133 File Offset: 0x00015333
		public Vector3 transformPoleAxis
		{
			get
			{
				return this.transform.rotation * this.poleAxis;
			}
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x0001714C File Offset: 0x0001534C
		protected override void OnInitiate()
		{
			if ((this.firstInitiation || !Application.isPlaying) && this.transform != null)
			{
				this.IKPosition = this.transform.position + this.transformAxis * 3f;
				this.polePosition = this.transform.position + this.transformPoleAxis * 3f;
			}
			for (int i = 0; i < this.bones.Length; i++)
			{
				if (this.bones[i].rotationLimit != null)
				{
					this.bones[i].rotationLimit.Disable();
				}
			}
			this.step = 1f / (float)this.bones.Length;
			if (Application.isPlaying)
			{
				this.axis = this.axis.normalized;
			}
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x0001722C File Offset: 0x0001542C
		protected override void OnUpdate()
		{
			if (this.axis == Vector3.zero)
			{
				if (!Warning.logged)
				{
					base.LogWarning("IKSolverAim axis is Vector3.zero.");
				}
				return;
			}
			if (this.poleAxis == Vector3.zero && this.poleWeight > 0f)
			{
				if (!Warning.logged)
				{
					base.LogWarning("IKSolverAim poleAxis is Vector3.zero.");
				}
				return;
			}
			if (this.target != null)
			{
				this.IKPosition = this.target.position;
			}
			if (this.poleTarget != null)
			{
				this.polePosition = this.poleTarget.position;
			}
			if (this.XY)
			{
				this.IKPosition.z = this.bones[0].transform.position.z;
			}
			if (this.IKPositionWeight <= 0f)
			{
				return;
			}
			this.IKPositionWeight = Mathf.Clamp(this.IKPositionWeight, 0f, 1f);
			if (this.transform != this.lastTransform)
			{
				this.transformLimit = this.transform.GetComponent<RotationLimit>();
				if (this.transformLimit != null)
				{
					this.transformLimit.enabled = false;
				}
				this.lastTransform = this.transform;
			}
			if (this.transformLimit != null)
			{
				this.transformLimit.Apply();
			}
			if (this.transform == null)
			{
				if (!Warning.logged)
				{
					base.LogWarning("Aim Transform unassigned in Aim IK solver. Please Assign a Transform (lineal descendant to the last bone in the spine) that you want to be aimed at IKPosition");
				}
				return;
			}
			this.clampWeight = Mathf.Clamp(this.clampWeight, 0f, 1f);
			this.clampedIKPosition = this.GetClampedIKPosition();
			Vector3 vector = this.clampedIKPosition - this.transform.position;
			vector = Vector3.Slerp(this.transformAxis * vector.magnitude, vector, this.IKPositionWeight);
			this.clampedIKPosition = this.transform.position + vector;
			int num = 0;
			while (num < this.maxIterations && (num < 1 || this.tolerance <= 0f || this.GetAngle() >= this.tolerance))
			{
				this.lastLocalDirection = this.localDirection;
				if (this.OnPreIteration != null)
				{
					this.OnPreIteration(num);
				}
				this.Solve();
				num++;
			}
			this.lastLocalDirection = this.localDirection;
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x0001747C File Offset: 0x0001567C
		protected override int minBones
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x00017480 File Offset: 0x00015680
		private void Solve()
		{
			for (int i = 0; i < this.bones.Length - 1; i++)
			{
				this.RotateToTarget(this.clampedIKPosition, this.bones[i], this.step * (float)(i + 1) * this.IKPositionWeight * this.bones[i].weight);
			}
			this.RotateToTarget(this.clampedIKPosition, this.bones[this.bones.Length - 1], this.IKPositionWeight * this.bones[this.bones.Length - 1].weight);
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x00017510 File Offset: 0x00015710
		private Vector3 GetClampedIKPosition()
		{
			if (this.clampWeight <= 0f)
			{
				return this.IKPosition;
			}
			if (this.clampWeight >= 1f)
			{
				return this.transform.position + this.transformAxis * (this.IKPosition - this.transform.position).magnitude;
			}
			float num = Vector3.Angle(this.transformAxis, this.IKPosition - this.transform.position);
			float num2 = 1f - num / 180f;
			float num3 = ((this.clampWeight > 0f) ? Mathf.Clamp(1f - (this.clampWeight - num2) / (1f - num2), 0f, 1f) : 1f);
			float num4 = ((this.clampWeight > 0f) ? Mathf.Clamp(num2 / this.clampWeight, 0f, 1f) : 1f);
			for (int i = 0; i < this.clampSmoothing; i++)
			{
				num4 = Mathf.Sin(num4 * 3.1415927f * 0.5f);
			}
			return this.transform.position + Vector3.Slerp(this.transformAxis * 10f, this.IKPosition - this.transform.position, num4 * num3);
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x00017678 File Offset: 0x00015878
		private void RotateToTarget(Vector3 targetPosition, IKSolver.Bone bone, float weight)
		{
			if (this.XY)
			{
				if (weight >= 0f)
				{
					Vector3 transformAxis = this.transformAxis;
					Vector3 vector = targetPosition - this.transform.position;
					float num = Mathf.Atan2(transformAxis.x, transformAxis.y) * 57.29578f;
					float num2 = Mathf.Atan2(vector.x, vector.y) * 57.29578f;
					bone.transform.rotation = Quaternion.AngleAxis(Mathf.DeltaAngle(num, num2), Vector3.back) * bone.transform.rotation;
				}
			}
			else
			{
				if (weight >= 0f)
				{
					Quaternion quaternion = Quaternion.FromToRotation(this.transformAxis, targetPosition - this.transform.position);
					if (weight >= 1f)
					{
						bone.transform.rotation = quaternion * bone.transform.rotation;
					}
					else
					{
						bone.transform.rotation = Quaternion.Lerp(Quaternion.identity, quaternion, weight) * bone.transform.rotation;
					}
				}
				if (this.poleWeight > 0f)
				{
					Vector3 vector2 = this.polePosition - this.transform.position;
					Vector3 transformAxis2 = this.transformAxis;
					Vector3.OrthoNormalize(ref transformAxis2, ref vector2);
					Quaternion quaternion2 = Quaternion.FromToRotation(this.transformPoleAxis, vector2);
					bone.transform.rotation = Quaternion.Lerp(Quaternion.identity, quaternion2, weight * this.poleWeight) * bone.transform.rotation;
				}
			}
			if (this.useRotationLimits && bone.rotationLimit != null)
			{
				bone.rotationLimit.Apply();
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000CEC RID: 3308 RVA: 0x00017820 File Offset: 0x00015A20
		protected override Vector3 localDirection
		{
			get
			{
				return this.bones[0].transform.InverseTransformDirection(this.bones[this.bones.Length - 1].transform.forward);
			}
		}

		// Token: 0x04000915 RID: 2325
		public Transform transform;

		// Token: 0x04000916 RID: 2326
		public Vector3 axis = Vector3.forward;

		// Token: 0x04000917 RID: 2327
		public Vector3 poleAxis = Vector3.up;

		// Token: 0x04000918 RID: 2328
		public Vector3 polePosition;

		// Token: 0x04000919 RID: 2329
		[Range(0f, 1f)]
		public float poleWeight;

		// Token: 0x0400091A RID: 2330
		public Transform poleTarget;

		// Token: 0x0400091B RID: 2331
		[Range(0f, 1f)]
		public float clampWeight = 0.1f;

		// Token: 0x0400091C RID: 2332
		[Range(0f, 2f)]
		public int clampSmoothing = 2;

		// Token: 0x0400091D RID: 2333
		public IKSolver.IterationDelegate OnPreIteration;

		// Token: 0x0400091E RID: 2334
		private float step;

		// Token: 0x0400091F RID: 2335
		private Vector3 clampedIKPosition;

		// Token: 0x04000920 RID: 2336
		private RotationLimit transformLimit;

		// Token: 0x04000921 RID: 2337
		private Transform lastTransform;
	}
}
