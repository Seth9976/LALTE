using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001DA RID: 474
	[Serializable]
	public class IKSolverTrigonometric : IKSolver
	{
		// Token: 0x06000DA4 RID: 3492 RVA: 0x0001D210 File Offset: 0x0001B410
		public void SetBendGoalPosition(Vector3 goalPosition, float weight)
		{
			if (!base.initiated)
			{
				return;
			}
			if (weight <= 0f)
			{
				return;
			}
			Vector3 vector = Vector3.Cross(goalPosition - this.bone1.transform.position, this.IKPosition - this.bone1.transform.position);
			if (vector != Vector3.zero)
			{
				if (weight >= 1f)
				{
					this.bendNormal = vector;
					return;
				}
				this.bendNormal = Vector3.Lerp(this.bendNormal, vector, weight);
			}
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x0001D298 File Offset: 0x0001B498
		public void SetBendPlaneToCurrent()
		{
			if (!base.initiated)
			{
				return;
			}
			Vector3 vector = Vector3.Cross(this.bone2.transform.position - this.bone1.transform.position, this.bone3.transform.position - this.bone2.transform.position);
			if (vector != Vector3.zero)
			{
				this.bendNormal = vector;
			}
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x0001D312 File Offset: 0x0001B512
		public void SetIKRotation(Quaternion rotation)
		{
			this.IKRotation = rotation;
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x0001D31B File Offset: 0x0001B51B
		public void SetIKRotationWeight(float weight)
		{
			this.IKRotationWeight = Mathf.Clamp(weight, 0f, 1f);
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x0001D333 File Offset: 0x0001B533
		public Quaternion GetIKRotation()
		{
			return this.IKRotation;
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x0001D33B File Offset: 0x0001B53B
		public float GetIKRotationWeight()
		{
			return this.IKRotationWeight;
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x0001D343 File Offset: 0x0001B543
		public override IKSolver.Point[] GetPoints()
		{
			return new IKSolver.Point[] { this.bone1, this.bone2, this.bone3 };
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x0001D368 File Offset: 0x0001B568
		public override IKSolver.Point GetPoint(Transform transform)
		{
			if (this.bone1.transform == transform)
			{
				return this.bone1;
			}
			if (this.bone2.transform == transform)
			{
				return this.bone2;
			}
			if (this.bone3.transform == transform)
			{
				return this.bone3;
			}
			return null;
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x0001D3C4 File Offset: 0x0001B5C4
		public override void StoreDefaultLocalState()
		{
			this.bone1.StoreDefaultLocalState();
			this.bone2.StoreDefaultLocalState();
			this.bone3.StoreDefaultLocalState();
		}

		// Token: 0x06000DAD RID: 3501 RVA: 0x0001D3E7 File Offset: 0x0001B5E7
		public override void FixTransforms()
		{
			if (!base.initiated)
			{
				return;
			}
			this.bone1.FixTransform();
			this.bone2.FixTransform();
			this.bone3.FixTransform();
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x0001D414 File Offset: 0x0001B614
		public override bool IsValid(ref string message)
		{
			if (this.bone1.transform == null || this.bone2.transform == null || this.bone3.transform == null)
			{
				message = "Please assign all Bones to the IK solver.";
				return false;
			}
			global::UnityEngine.Object[] array = new Transform[]
			{
				this.bone1.transform,
				this.bone2.transform,
				this.bone3.transform
			};
			Transform transform = (Transform)Hierarchy.ContainsDuplicate(array);
			if (transform != null)
			{
				message = transform.name + " is represented multiple times in the Bones.";
				return false;
			}
			if (this.bone1.transform.position == this.bone2.transform.position)
			{
				message = "first bone position is the same as second bone position.";
				return false;
			}
			if (this.bone2.transform.position == this.bone3.transform.position)
			{
				message = "second bone position is the same as third bone position.";
				return false;
			}
			return true;
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x0001D51E File Offset: 0x0001B71E
		public bool SetChain(Transform bone1, Transform bone2, Transform bone3, Transform root)
		{
			this.bone1.transform = bone1;
			this.bone2.transform = bone2;
			this.bone3.transform = bone3;
			base.Initiate(root);
			return base.initiated;
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x0001D554 File Offset: 0x0001B754
		public static void Solve(Transform bone1, Transform bone2, Transform bone3, Vector3 targetPosition, Vector3 bendNormal, float weight)
		{
			if (weight <= 0f)
			{
				return;
			}
			targetPosition = Vector3.Lerp(bone3.position, targetPosition, weight);
			Vector3 vector = targetPosition - bone1.position;
			float magnitude = vector.magnitude;
			if (magnitude == 0f)
			{
				return;
			}
			float sqrMagnitude = (bone2.position - bone1.position).sqrMagnitude;
			float sqrMagnitude2 = (bone3.position - bone2.position).sqrMagnitude;
			Vector3 vector2 = Vector3.Cross(vector, bendNormal);
			Vector3 directionToBendPoint = IKSolverTrigonometric.GetDirectionToBendPoint(vector, magnitude, vector2, sqrMagnitude, sqrMagnitude2);
			Quaternion quaternion = Quaternion.FromToRotation(bone2.position - bone1.position, directionToBendPoint);
			if (weight < 1f)
			{
				quaternion = Quaternion.Lerp(Quaternion.identity, quaternion, weight);
			}
			bone1.rotation = quaternion * bone1.rotation;
			Quaternion quaternion2 = Quaternion.FromToRotation(bone3.position - bone2.position, targetPosition - bone2.position);
			if (weight < 1f)
			{
				quaternion2 = Quaternion.Lerp(Quaternion.identity, quaternion2, weight);
			}
			bone2.rotation = quaternion2 * bone2.rotation;
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x0001D67C File Offset: 0x0001B87C
		private static Vector3 GetDirectionToBendPoint(Vector3 direction, float directionMag, Vector3 bendDirection, float sqrMag1, float sqrMag2)
		{
			float num = (directionMag * directionMag + (sqrMag1 - sqrMag2)) / 2f / directionMag;
			float num2 = (float)Math.Sqrt((double)Mathf.Clamp(sqrMag1 - num * num, 0f, float.PositiveInfinity));
			if (direction == Vector3.zero)
			{
				return Vector3.zero;
			}
			return Quaternion.LookRotation(direction, bendDirection) * new Vector3(0f, num2, num);
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x0001D6E4 File Offset: 0x0001B8E4
		protected override void OnInitiate()
		{
			if (this.bendNormal == Vector3.zero)
			{
				this.bendNormal = Vector3.right;
			}
			this.OnInitiateVirtual();
			this.IKPosition = this.bone3.transform.position;
			this.IKRotation = this.bone3.transform.rotation;
			this.InitiateBones();
			this.directHierarchy = this.IsDirectHierarchy();
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x0001D754 File Offset: 0x0001B954
		private bool IsDirectHierarchy()
		{
			return !(this.bone3.transform.parent != this.bone2.transform) && !(this.bone2.transform.parent != this.bone1.transform);
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x0001D7AC File Offset: 0x0001B9AC
		private void InitiateBones()
		{
			this.bone1.Initiate(this.bone2.transform.position, this.bendNormal);
			this.bone2.Initiate(this.bone3.transform.position, this.bendNormal);
			this.SetBendPlaneToCurrent();
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x0001D804 File Offset: 0x0001BA04
		protected override void OnUpdate()
		{
			this.IKPositionWeight = Mathf.Clamp(this.IKPositionWeight, 0f, 1f);
			this.IKRotationWeight = Mathf.Clamp(this.IKRotationWeight, 0f, 1f);
			if (this.target != null)
			{
				this.IKPosition = this.target.position;
				this.IKRotation = this.target.rotation;
			}
			this.OnUpdateVirtual();
			if (this.IKPositionWeight > 0f)
			{
				if (!this.directHierarchy)
				{
					this.bone1.Initiate(this.bone2.transform.position, this.bendNormal);
					this.bone2.Initiate(this.bone3.transform.position, this.bendNormal);
				}
				this.bone1.sqrMag = (this.bone2.transform.position - this.bone1.transform.position).sqrMagnitude;
				this.bone2.sqrMag = (this.bone3.transform.position - this.bone2.transform.position).sqrMagnitude;
				if (this.bendNormal == Vector3.zero && !Warning.logged)
				{
					base.LogWarning("IKSolverTrigonometric Bend Normal is Vector3.zero.");
				}
				this.weightIKPosition = Vector3.Lerp(this.bone3.transform.position, this.IKPosition, this.IKPositionWeight);
				Vector3 vector = Vector3.Lerp(this.bone1.GetBendNormalFromCurrentRotation(), this.bendNormal, this.IKPositionWeight);
				Vector3 vector2 = Vector3.Lerp(this.bone2.transform.position - this.bone1.transform.position, this.GetBendDirection(this.weightIKPosition, vector), this.IKPositionWeight);
				if (vector2 == Vector3.zero)
				{
					vector2 = this.bone2.transform.position - this.bone1.transform.position;
				}
				this.bone1.transform.rotation = this.bone1.GetRotation(vector2, vector);
				this.bone2.transform.rotation = this.bone2.GetRotation(this.weightIKPosition - this.bone2.transform.position, this.bone2.GetBendNormalFromCurrentRotation());
			}
			if (this.IKRotationWeight > 0f)
			{
				this.bone3.transform.rotation = Quaternion.Slerp(this.bone3.transform.rotation, this.IKRotation, this.IKRotationWeight);
			}
			this.OnPostSolveVirtual();
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x0001DAC2 File Offset: 0x0001BCC2
		protected virtual void OnInitiateVirtual()
		{
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x0001DAC4 File Offset: 0x0001BCC4
		protected virtual void OnUpdateVirtual()
		{
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x0001DAC6 File Offset: 0x0001BCC6
		protected virtual void OnPostSolveVirtual()
		{
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x0001DAC8 File Offset: 0x0001BCC8
		protected Vector3 GetBendDirection(Vector3 IKPosition, Vector3 bendNormal)
		{
			Vector3 vector = IKPosition - this.bone1.transform.position;
			if (vector == Vector3.zero)
			{
				return Vector3.zero;
			}
			float sqrMagnitude = vector.sqrMagnitude;
			float num = (float)Math.Sqrt((double)sqrMagnitude);
			float num2 = (sqrMagnitude + this.bone1.sqrMag - this.bone2.sqrMag) / 2f / num;
			float num3 = (float)Math.Sqrt((double)Mathf.Clamp(this.bone1.sqrMag - num2 * num2, 0f, float.PositiveInfinity));
			Vector3 vector2 = Vector3.Cross(vector / num, bendNormal);
			return Quaternion.LookRotation(vector, vector2) * new Vector3(0f, num3, num2);
		}

		// Token: 0x0400098E RID: 2446
		public Transform target;

		// Token: 0x0400098F RID: 2447
		[Range(0f, 1f)]
		public float IKRotationWeight = 1f;

		// Token: 0x04000990 RID: 2448
		public Quaternion IKRotation = Quaternion.identity;

		// Token: 0x04000991 RID: 2449
		public Vector3 bendNormal = Vector3.right;

		// Token: 0x04000992 RID: 2450
		public IKSolverTrigonometric.TrigonometricBone bone1 = new IKSolverTrigonometric.TrigonometricBone();

		// Token: 0x04000993 RID: 2451
		public IKSolverTrigonometric.TrigonometricBone bone2 = new IKSolverTrigonometric.TrigonometricBone();

		// Token: 0x04000994 RID: 2452
		public IKSolverTrigonometric.TrigonometricBone bone3 = new IKSolverTrigonometric.TrigonometricBone();

		// Token: 0x04000995 RID: 2453
		protected Vector3 weightIKPosition;

		// Token: 0x04000996 RID: 2454
		protected bool directHierarchy = true;

		// Token: 0x0200027B RID: 635
		[Serializable]
		public class TrigonometricBone : IKSolver.Bone
		{
			// Token: 0x0600120B RID: 4619 RVA: 0x00032A9C File Offset: 0x00030C9C
			public void Initiate(Vector3 childPosition, Vector3 bendNormal)
			{
				Quaternion quaternion = Quaternion.LookRotation(childPosition - this.transform.position, bendNormal);
				this.targetToLocalSpace = QuaTools.RotationToLocalSpace(this.transform.rotation, quaternion);
				this.defaultLocalBendNormal = Quaternion.Inverse(this.transform.rotation) * bendNormal;
			}

			// Token: 0x0600120C RID: 4620 RVA: 0x00032AF4 File Offset: 0x00030CF4
			public Quaternion GetRotation(Vector3 direction, Vector3 bendNormal)
			{
				return Quaternion.LookRotation(direction, bendNormal) * this.targetToLocalSpace;
			}

			// Token: 0x0600120D RID: 4621 RVA: 0x00032B08 File Offset: 0x00030D08
			public Vector3 GetBendNormalFromCurrentRotation()
			{
				return this.transform.rotation * this.defaultLocalBendNormal;
			}

			// Token: 0x04000C19 RID: 3097
			private Quaternion targetToLocalSpace;

			// Token: 0x04000C1A RID: 3098
			private Vector3 defaultLocalBendNormal;
		}
	}
}
