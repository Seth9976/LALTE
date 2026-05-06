using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001C6 RID: 454
	[Serializable]
	public class IKConstraintBend
	{
		// Token: 0x06000C8D RID: 3213 RVA: 0x00014C98 File Offset: 0x00012E98
		public bool IsValid(IKSolverFullBody solver, Warning.Logger logger)
		{
			if (this.bone1 == null || this.bone2 == null || this.bone3 == null)
			{
				if (logger != null)
				{
					logger("Bend Constraint contains a null reference.");
				}
				return false;
			}
			if (solver.GetPoint(this.bone1) == null)
			{
				if (logger != null)
				{
					logger("Bend Constraint is referencing to a bone '" + this.bone1.name + "' that does not excist in the Node Chain.");
				}
				return false;
			}
			if (solver.GetPoint(this.bone2) == null)
			{
				if (logger != null)
				{
					logger("Bend Constraint is referencing to a bone '" + this.bone2.name + "' that does not excist in the Node Chain.");
				}
				return false;
			}
			if (solver.GetPoint(this.bone3) == null)
			{
				if (logger != null)
				{
					logger("Bend Constraint is referencing to a bone '" + this.bone3.name + "' that does not excist in the Node Chain.");
				}
				return false;
			}
			return true;
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000C8E RID: 3214 RVA: 0x00014D79 File Offset: 0x00012F79
		// (set) Token: 0x06000C8F RID: 3215 RVA: 0x00014D81 File Offset: 0x00012F81
		public bool initiated { get; private set; }

		// Token: 0x06000C90 RID: 3216 RVA: 0x00014D8A File Offset: 0x00012F8A
		public IKConstraintBend()
		{
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x00014DA8 File Offset: 0x00012FA8
		public IKConstraintBend(Transform bone1, Transform bone2, Transform bone3)
		{
			this.SetBones(bone1, bone2, bone3);
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x00014DCF File Offset: 0x00012FCF
		public void SetBones(Transform bone1, Transform bone2, Transform bone3)
		{
			this.bone1 = bone1;
			this.bone2 = bone2;
			this.bone3 = bone3;
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x00014DE8 File Offset: 0x00012FE8
		public void Initiate(IKSolverFullBody solver)
		{
			solver.GetChainAndNodeIndexes(this.bone1, out this.chainIndex1, out this.nodeIndex1);
			solver.GetChainAndNodeIndexes(this.bone2, out this.chainIndex2, out this.nodeIndex2);
			solver.GetChainAndNodeIndexes(this.bone3, out this.chainIndex3, out this.nodeIndex3);
			this.direction = this.OrthoToBone1(solver, this.OrthoToLimb(solver, this.bone2.position - this.bone1.position));
			if (!this.limbOrientationsSet)
			{
				this.defaultLocalDirection = Quaternion.Inverse(this.bone1.rotation) * this.direction;
				Vector3 vector = Vector3.Cross((this.bone3.position - this.bone1.position).normalized, this.direction);
				this.defaultChildDirection = Quaternion.Inverse(this.bone3.rotation) * vector;
			}
			this.initiated = true;
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x00014EE8 File Offset: 0x000130E8
		public void SetLimbOrientation(Vector3 upper, Vector3 lower, Vector3 last)
		{
			if (upper == Vector3.zero)
			{
				Debug.LogError("Attempting to set limb orientation to Vector3.zero axis");
			}
			if (lower == Vector3.zero)
			{
				Debug.LogError("Attempting to set limb orientation to Vector3.zero axis");
			}
			if (last == Vector3.zero)
			{
				Debug.LogError("Attempting to set limb orientation to Vector3.zero axis");
			}
			this.defaultLocalDirection = upper.normalized;
			this.defaultChildDirection = last.normalized;
			this.limbOrientationsSet = true;
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x00014F5C File Offset: 0x0001315C
		public void LimitBend(float solverWeight, float positionWeight)
		{
			if (!this.initiated)
			{
				return;
			}
			Vector3 vector = this.bone1.rotation * -this.defaultLocalDirection;
			Vector3 vector2 = this.bone3.position - this.bone2.position;
			bool flag = false;
			Vector3 vector3 = V3Tools.ClampDirection(vector2, vector, this.clampF * solverWeight, 0, out flag);
			Quaternion rotation = this.bone3.rotation;
			if (flag)
			{
				Quaternion quaternion = Quaternion.FromToRotation(vector2, vector3);
				this.bone2.rotation = quaternion * this.bone2.rotation;
			}
			if (positionWeight > 0f)
			{
				Vector3 vector4 = this.bone2.position - this.bone1.position;
				Vector3 vector5 = this.bone3.position - this.bone2.position;
				Vector3.OrthoNormalize(ref vector4, ref vector5);
				Quaternion quaternion2 = Quaternion.FromToRotation(vector5, vector);
				this.bone2.rotation = Quaternion.Lerp(this.bone2.rotation, quaternion2 * this.bone2.rotation, positionWeight * solverWeight);
			}
			if (flag || positionWeight > 0f)
			{
				this.bone3.rotation = rotation;
			}
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x00015094 File Offset: 0x00013294
		public Vector3 GetDir(IKSolverFullBody solver)
		{
			if (!this.initiated)
			{
				return Vector3.zero;
			}
			float num = this.weight * solver.IKPositionWeight;
			if (this.bendGoal != null)
			{
				Vector3 vector = this.bendGoal.position - solver.GetNode(this.chainIndex1, this.nodeIndex1).solverPosition;
				if (vector != Vector3.zero)
				{
					this.direction = vector;
				}
			}
			if (num >= 1f)
			{
				return this.direction.normalized;
			}
			Vector3 vector2 = solver.GetNode(this.chainIndex3, this.nodeIndex3).solverPosition - solver.GetNode(this.chainIndex1, this.nodeIndex1).solverPosition;
			Vector3 vector3 = Quaternion.FromToRotation(this.bone3.position - this.bone1.position, vector2) * (this.bone2.position - this.bone1.position);
			if (solver.GetNode(this.chainIndex3, this.nodeIndex3).effectorRotationWeight > 0f)
			{
				Vector3 vector4 = -Vector3.Cross(vector2, solver.GetNode(this.chainIndex3, this.nodeIndex3).solverRotation * this.defaultChildDirection);
				vector3 = Vector3.Lerp(vector3, vector4, solver.GetNode(this.chainIndex3, this.nodeIndex3).effectorRotationWeight);
			}
			if (this.rotationOffset != Quaternion.identity)
			{
				vector3 = Quaternion.FromToRotation(this.rotationOffset * vector2, vector2) * this.rotationOffset * vector3;
			}
			if (num <= 0f)
			{
				return vector3;
			}
			return Vector3.Lerp(vector3, this.direction.normalized, num);
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x00015250 File Offset: 0x00013450
		private Vector3 OrthoToLimb(IKSolverFullBody solver, Vector3 tangent)
		{
			Vector3 vector = solver.GetNode(this.chainIndex3, this.nodeIndex3).solverPosition - solver.GetNode(this.chainIndex1, this.nodeIndex1).solverPosition;
			Vector3.OrthoNormalize(ref vector, ref tangent);
			return tangent;
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x0001529C File Offset: 0x0001349C
		private Vector3 OrthoToBone1(IKSolverFullBody solver, Vector3 tangent)
		{
			Vector3 vector = solver.GetNode(this.chainIndex2, this.nodeIndex2).solverPosition - solver.GetNode(this.chainIndex1, this.nodeIndex1).solverPosition;
			Vector3.OrthoNormalize(ref vector, ref tangent);
			return tangent;
		}

		// Token: 0x040008BE RID: 2238
		public Transform bone1;

		// Token: 0x040008BF RID: 2239
		public Transform bone2;

		// Token: 0x040008C0 RID: 2240
		public Transform bone3;

		// Token: 0x040008C1 RID: 2241
		public Transform bendGoal;

		// Token: 0x040008C2 RID: 2242
		public Vector3 direction = Vector3.right;

		// Token: 0x040008C3 RID: 2243
		public Quaternion rotationOffset;

		// Token: 0x040008C4 RID: 2244
		[Range(0f, 1f)]
		public float weight;

		// Token: 0x040008C5 RID: 2245
		public Vector3 defaultLocalDirection;

		// Token: 0x040008C6 RID: 2246
		public Vector3 defaultChildDirection;

		// Token: 0x040008C7 RID: 2247
		[NonSerialized]
		public float clampF = 0.505f;

		// Token: 0x040008C8 RID: 2248
		private int chainIndex1;

		// Token: 0x040008C9 RID: 2249
		private int nodeIndex1;

		// Token: 0x040008CA RID: 2250
		private int chainIndex2;

		// Token: 0x040008CB RID: 2251
		private int nodeIndex2;

		// Token: 0x040008CC RID: 2252
		private int chainIndex3;

		// Token: 0x040008CD RID: 2253
		private int nodeIndex3;

		// Token: 0x040008CF RID: 2255
		private bool limbOrientationsSet;
	}
}
