using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001D8 RID: 472
	[Serializable]
	public class IKSolverLimb : IKSolverTrigonometric
	{
		// Token: 0x06000D80 RID: 3456 RVA: 0x0001BC9F File Offset: 0x00019E9F
		public void MaintainRotation()
		{
			if (!base.initiated)
			{
				return;
			}
			this.maintainRotation = this.bone3.transform.rotation;
			this.maintainRotationFor1Frame = true;
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x0001BCC7 File Offset: 0x00019EC7
		public void MaintainBend()
		{
			if (!base.initiated)
			{
				return;
			}
			this.animationNormal = this.bone1.GetBendNormalFromCurrentRotation();
			this.maintainBendFor1Frame = true;
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x0001BCEC File Offset: 0x00019EEC
		protected override void OnInitiateVirtual()
		{
			this.defaultRootRotation = this.root.rotation;
			if (this.bone1.transform.parent != null)
			{
				this.parentDefaultRotation = Quaternion.Inverse(this.defaultRootRotation) * this.bone1.transform.parent.rotation;
			}
			if (this.bone3.rotationLimit != null)
			{
				this.bone3.rotationLimit.Disable();
			}
			this.bone3DefaultRotation = this.bone3.transform.rotation;
			Vector3 vector = Vector3.Cross(this.bone2.transform.position - this.bone1.transform.position, this.bone3.transform.position - this.bone2.transform.position);
			if (vector != Vector3.zero)
			{
				this.bendNormal = vector;
			}
			this.animationNormal = this.bendNormal;
			this.StoreAxisDirections(ref this.axisDirectionsLeft);
			this.StoreAxisDirections(ref this.axisDirectionsRight);
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x0001BE10 File Offset: 0x0001A010
		protected override void OnUpdateVirtual()
		{
			if (this.IKPositionWeight > 0f)
			{
				this.bendModifierWeight = Mathf.Clamp(this.bendModifierWeight, 0f, 1f);
				this.maintainRotationWeight = Mathf.Clamp(this.maintainRotationWeight, 0f, 1f);
				this._bendNormal = this.bendNormal;
				this.bendNormal = this.GetModifiedBendNormal();
			}
			if (this.maintainRotationWeight * this.IKPositionWeight > 0f)
			{
				this.bone3RotationBeforeSolve = (this.maintainRotationFor1Frame ? this.maintainRotation : this.bone3.transform.rotation);
				this.maintainRotationFor1Frame = false;
			}
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x0001BEBC File Offset: 0x0001A0BC
		protected override void OnPostSolveVirtual()
		{
			if (this.IKPositionWeight > 0f)
			{
				this.bendNormal = this._bendNormal;
			}
			if (this.maintainRotationWeight * this.IKPositionWeight > 0f)
			{
				this.bone3.transform.rotation = Quaternion.Slerp(this.bone3.transform.rotation, this.bone3RotationBeforeSolve, this.maintainRotationWeight * this.IKPositionWeight);
			}
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x0001BF2E File Offset: 0x0001A12E
		public IKSolverLimb()
		{
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x0001BF59 File Offset: 0x0001A159
		public IKSolverLimb(AvatarIKGoal goal)
		{
			this.goal = goal;
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000D87 RID: 3463 RVA: 0x0001BF8B File Offset: 0x0001A18B
		private IKSolverLimb.AxisDirection[] axisDirections
		{
			get
			{
				if (this.goal == AvatarIKGoal.LeftHand)
				{
					return this.axisDirectionsLeft;
				}
				return this.axisDirectionsRight;
			}
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x0001BFA4 File Offset: 0x0001A1A4
		private void StoreAxisDirections(ref IKSolverLimb.AxisDirection[] axisDirections)
		{
			axisDirections[0] = new IKSolverLimb.AxisDirection(Vector3.zero, new Vector3(-1f, 0f, 0f));
			axisDirections[1] = new IKSolverLimb.AxisDirection(new Vector3(0.5f, 0f, -0.2f), new Vector3(-0.5f, -1f, 1f));
			axisDirections[2] = new IKSolverLimb.AxisDirection(new Vector3(-0.5f, -1f, -0.2f), new Vector3(0f, 0.5f, -1f));
			axisDirections[3] = new IKSolverLimb.AxisDirection(new Vector3(-0.5f, -0.5f, 1f), new Vector3(-1f, -1f, -1f));
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x0001C078 File Offset: 0x0001A278
		private Vector3 GetModifiedBendNormal()
		{
			float num = this.bendModifierWeight;
			if (num <= 0f)
			{
				return this.bendNormal;
			}
			switch (this.bendModifier)
			{
			case IKSolverLimb.BendModifier.Animation:
				if (!this.maintainBendFor1Frame)
				{
					this.MaintainBend();
				}
				this.maintainBendFor1Frame = false;
				return Vector3.Lerp(this.bendNormal, this.animationNormal, num);
			case IKSolverLimb.BendModifier.Target:
			{
				Quaternion quaternion = this.IKRotation * Quaternion.Inverse(this.bone3DefaultRotation);
				return Quaternion.Slerp(Quaternion.identity, quaternion, num) * this.bendNormal;
			}
			case IKSolverLimb.BendModifier.Parent:
			{
				if (this.bone1.transform.parent == null)
				{
					return this.bendNormal;
				}
				Quaternion quaternion2 = this.bone1.transform.parent.rotation * Quaternion.Inverse(this.parentDefaultRotation);
				return Quaternion.Slerp(Quaternion.identity, quaternion2 * Quaternion.Inverse(this.defaultRootRotation), num) * this.bendNormal;
			}
			case IKSolverLimb.BendModifier.Arm:
			{
				if (this.bone1.transform.parent == null)
				{
					return this.bendNormal;
				}
				if (this.goal == AvatarIKGoal.LeftFoot || this.goal == AvatarIKGoal.RightFoot)
				{
					if (!Warning.logged)
					{
						base.LogWarning("Trying to use the 'Arm' bend modifier on a leg.");
					}
					return this.bendNormal;
				}
				Vector3 vector = (this.IKPosition - this.bone1.transform.position).normalized;
				vector = Quaternion.Inverse(this.bone1.transform.parent.rotation * Quaternion.Inverse(this.parentDefaultRotation)) * vector;
				if (this.goal == AvatarIKGoal.LeftHand)
				{
					vector.x = -vector.x;
				}
				for (int i = 1; i < this.axisDirections.Length; i++)
				{
					this.axisDirections[i].dot = Mathf.Clamp(Vector3.Dot(this.axisDirections[i].direction, vector), 0f, 1f);
					this.axisDirections[i].dot = Interp.Float(this.axisDirections[i].dot, InterpolationMode.InOutQuintic);
				}
				Vector3 vector2 = this.axisDirections[0].axis;
				for (int j = 1; j < this.axisDirections.Length; j++)
				{
					vector2 = Vector3.Slerp(vector2, this.axisDirections[j].axis, this.axisDirections[j].dot);
				}
				if (this.goal == AvatarIKGoal.LeftHand)
				{
					vector2.x = -vector2.x;
					vector2 = -vector2;
				}
				Vector3 vector3 = this.bone1.transform.parent.rotation * Quaternion.Inverse(this.parentDefaultRotation) * vector2;
				if (num >= 1f)
				{
					return vector3;
				}
				return Vector3.Lerp(this.bendNormal, vector3, num);
			}
			case IKSolverLimb.BendModifier.Goal:
			{
				if (this.bendGoal == null)
				{
					if (!Warning.logged)
					{
						base.LogWarning("Trying to use the 'Goal' Bend Modifier, but the Bend Goal is unassigned.");
					}
					return this.bendNormal;
				}
				Vector3 vector4 = Vector3.Cross(this.bendGoal.position - this.bone1.transform.position, this.IKPosition - this.bone1.transform.position);
				if (vector4 == Vector3.zero)
				{
					return this.bendNormal;
				}
				if (num >= 1f)
				{
					return vector4;
				}
				return Vector3.Lerp(this.bendNormal, vector4, num);
			}
			default:
				return this.bendNormal;
			}
		}

		// Token: 0x0400096E RID: 2414
		public AvatarIKGoal goal;

		// Token: 0x0400096F RID: 2415
		public IKSolverLimb.BendModifier bendModifier;

		// Token: 0x04000970 RID: 2416
		[Range(0f, 1f)]
		public float maintainRotationWeight;

		// Token: 0x04000971 RID: 2417
		[Range(0f, 1f)]
		public float bendModifierWeight = 1f;

		// Token: 0x04000972 RID: 2418
		public Transform bendGoal;

		// Token: 0x04000973 RID: 2419
		private bool maintainBendFor1Frame;

		// Token: 0x04000974 RID: 2420
		private bool maintainRotationFor1Frame;

		// Token: 0x04000975 RID: 2421
		private Quaternion defaultRootRotation;

		// Token: 0x04000976 RID: 2422
		private Quaternion parentDefaultRotation;

		// Token: 0x04000977 RID: 2423
		private Quaternion bone3RotationBeforeSolve;

		// Token: 0x04000978 RID: 2424
		private Quaternion maintainRotation;

		// Token: 0x04000979 RID: 2425
		private Quaternion bone3DefaultRotation;

		// Token: 0x0400097A RID: 2426
		private Vector3 _bendNormal;

		// Token: 0x0400097B RID: 2427
		private Vector3 animationNormal;

		// Token: 0x0400097C RID: 2428
		private IKSolverLimb.AxisDirection[] axisDirectionsLeft = new IKSolverLimb.AxisDirection[4];

		// Token: 0x0400097D RID: 2429
		private IKSolverLimb.AxisDirection[] axisDirectionsRight = new IKSolverLimb.AxisDirection[4];

		// Token: 0x02000278 RID: 632
		[Serializable]
		public enum BendModifier
		{
			// Token: 0x04000C10 RID: 3088
			Animation,
			// Token: 0x04000C11 RID: 3089
			Target,
			// Token: 0x04000C12 RID: 3090
			Parent,
			// Token: 0x04000C13 RID: 3091
			Arm,
			// Token: 0x04000C14 RID: 3092
			Goal
		}

		// Token: 0x02000279 RID: 633
		[Serializable]
		public struct AxisDirection
		{
			// Token: 0x06001205 RID: 4613 RVA: 0x000329D3 File Offset: 0x00030BD3
			public AxisDirection(Vector3 direction, Vector3 axis)
			{
				this.direction = direction.normalized;
				this.axis = axis.normalized;
				this.dot = 0f;
			}

			// Token: 0x04000C15 RID: 3093
			public Vector3 direction;

			// Token: 0x04000C16 RID: 3094
			public Vector3 axis;

			// Token: 0x04000C17 RID: 3095
			public float dot;
		}
	}
}
