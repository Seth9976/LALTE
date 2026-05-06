using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001D6 RID: 470
	[Serializable]
	public class IKSolverHeuristic : IKSolver
	{
		// Token: 0x06000D62 RID: 3426 RVA: 0x0001AF88 File Offset: 0x00019188
		public bool SetChain(Transform[] hierarchy, Transform root)
		{
			if (this.bones == null || this.bones.Length != hierarchy.Length)
			{
				this.bones = new IKSolver.Bone[hierarchy.Length];
			}
			for (int i = 0; i < hierarchy.Length; i++)
			{
				if (this.bones[i] == null)
				{
					this.bones[i] = new IKSolver.Bone();
				}
				this.bones[i].transform = hierarchy[i];
			}
			base.Initiate(root);
			return base.initiated;
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x0001AFFC File Offset: 0x000191FC
		public void AddBone(Transform bone)
		{
			Transform[] array = new Transform[this.bones.Length + 1];
			for (int i = 0; i < this.bones.Length; i++)
			{
				array[i] = this.bones[i].transform;
			}
			array[array.Length - 1] = bone;
			this.SetChain(array, this.root);
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x0001B054 File Offset: 0x00019254
		public override void StoreDefaultLocalState()
		{
			for (int i = 0; i < this.bones.Length; i++)
			{
				this.bones[i].StoreDefaultLocalState();
			}
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x0001B084 File Offset: 0x00019284
		public override void FixTransforms()
		{
			if (!base.initiated)
			{
				return;
			}
			if (this.IKPositionWeight <= 0f)
			{
				return;
			}
			for (int i = 0; i < this.bones.Length; i++)
			{
				this.bones[i].FixTransform();
			}
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x0001B0C8 File Offset: 0x000192C8
		public override bool IsValid(ref string message)
		{
			if (this.bones.Length == 0)
			{
				message = "IK chain has no Bones.";
				return false;
			}
			if (this.bones.Length < this.minBones)
			{
				message = "IK chain has less than " + this.minBones.ToString() + " Bones.";
				return false;
			}
			IKSolver.Bone[] array = this.bones;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].transform == null)
				{
					message = "One of the Bones is null.";
					return false;
				}
			}
			Transform transform = IKSolver.ContainsDuplicateBone(this.bones);
			if (transform != null)
			{
				message = transform.name + " is represented multiple times in the Bones.";
				return false;
			}
			if (!this.allowCommonParent && !IKSolver.HierarchyIsValid(this.bones))
			{
				message = "Invalid bone hierarchy detected. IK requires for it's bones to be parented to each other in descending order.";
				return false;
			}
			if (!this.boneLengthCanBeZero)
			{
				for (int j = 0; j < this.bones.Length - 1; j++)
				{
					if ((this.bones[j].transform.position - this.bones[j + 1].transform.position).magnitude == 0f)
					{
						message = "Bone " + j.ToString() + " length is zero.";
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x0001B200 File Offset: 0x00019400
		public override IKSolver.Point[] GetPoints()
		{
			return this.bones;
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x0001B218 File Offset: 0x00019418
		public override IKSolver.Point GetPoint(Transform transform)
		{
			for (int i = 0; i < this.bones.Length; i++)
			{
				if (this.bones[i].transform == transform)
				{
					return this.bones[i];
				}
			}
			return null;
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000D69 RID: 3433 RVA: 0x0001B257 File Offset: 0x00019457
		protected virtual int minBones
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000D6A RID: 3434 RVA: 0x0001B25A File Offset: 0x0001945A
		protected virtual bool boneLengthCanBeZero
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000D6B RID: 3435 RVA: 0x0001B25D File Offset: 0x0001945D
		protected virtual bool allowCommonParent
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x0001B260 File Offset: 0x00019460
		protected override void OnInitiate()
		{
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x0001B262 File Offset: 0x00019462
		protected override void OnUpdate()
		{
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x0001B264 File Offset: 0x00019464
		protected void InitiateBones()
		{
			this.chainLength = 0f;
			for (int i = 0; i < this.bones.Length; i++)
			{
				if (i < this.bones.Length - 1)
				{
					this.bones[i].length = (this.bones[i].transform.position - this.bones[i + 1].transform.position).magnitude;
					this.chainLength += this.bones[i].length;
					Vector3 position = this.bones[i + 1].transform.position;
					this.bones[i].axis = Quaternion.Inverse(this.bones[i].transform.rotation) * (position - this.bones[i].transform.position);
					if (this.bones[i].rotationLimit != null)
					{
						if (this.XY && !(this.bones[i].rotationLimit is RotationLimitHinge))
						{
							Warning.Log("Only Hinge Rotation Limits should be used on 2D IK solvers.", this.bones[i].transform, false);
						}
						this.bones[i].rotationLimit.Disable();
					}
				}
				else
				{
					this.bones[i].axis = Quaternion.Inverse(this.bones[i].transform.rotation) * (this.bones[this.bones.Length - 1].transform.position - this.bones[0].transform.position);
				}
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000D6F RID: 3439 RVA: 0x0001B410 File Offset: 0x00019610
		protected virtual Vector3 localDirection
		{
			get
			{
				return this.bones[0].transform.InverseTransformDirection(this.bones[this.bones.Length - 1].transform.position - this.bones[0].transform.position);
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000D70 RID: 3440 RVA: 0x0001B461 File Offset: 0x00019661
		protected float positionOffset
		{
			get
			{
				return Vector3.SqrMagnitude(this.localDirection - this.lastLocalDirection);
			}
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x0001B47C File Offset: 0x0001967C
		protected Vector3 GetSingularityOffset()
		{
			if (!this.SingularityDetected())
			{
				return Vector3.zero;
			}
			Vector3 normalized = (this.IKPosition - this.bones[0].transform.position).normalized;
			Vector3 vector = new Vector3(normalized.y, normalized.z, normalized.x);
			if (this.useRotationLimits && this.bones[this.bones.Length - 2].rotationLimit != null && this.bones[this.bones.Length - 2].rotationLimit is RotationLimitHinge)
			{
				vector = this.bones[this.bones.Length - 2].transform.rotation * this.bones[this.bones.Length - 2].rotationLimit.axis;
			}
			return Vector3.Cross(normalized, vector) * this.bones[this.bones.Length - 2].length * 0.5f;
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x0001B584 File Offset: 0x00019784
		private bool SingularityDetected()
		{
			if (!base.initiated)
			{
				return false;
			}
			Vector3 vector = this.bones[this.bones.Length - 1].transform.position - this.bones[0].transform.position;
			Vector3 vector2 = this.IKPosition - this.bones[0].transform.position;
			float magnitude = vector.magnitude;
			float magnitude2 = vector2.magnitude;
			return magnitude >= magnitude2 && magnitude >= this.chainLength - this.bones[this.bones.Length - 2].length * 0.1f && magnitude != 0f && magnitude2 != 0f && magnitude2 <= magnitude && Vector3.Dot(vector / magnitude, vector2 / magnitude2) >= 0.999f;
		}

		// Token: 0x0400095B RID: 2395
		public Transform target;

		// Token: 0x0400095C RID: 2396
		public float tolerance;

		// Token: 0x0400095D RID: 2397
		public int maxIterations = 4;

		// Token: 0x0400095E RID: 2398
		public bool useRotationLimits = true;

		// Token: 0x0400095F RID: 2399
		public bool XY;

		// Token: 0x04000960 RID: 2400
		public IKSolver.Bone[] bones = new IKSolver.Bone[0];

		// Token: 0x04000961 RID: 2401
		protected Vector3 lastLocalDirection;

		// Token: 0x04000962 RID: 2402
		protected float chainLength;
	}
}
