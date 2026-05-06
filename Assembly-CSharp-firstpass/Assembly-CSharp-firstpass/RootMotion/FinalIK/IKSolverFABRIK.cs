using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001D0 RID: 464
	[Serializable]
	public class IKSolverFABRIK : IKSolverHeuristic
	{
		// Token: 0x06000CFF RID: 3327 RVA: 0x000182BA File Offset: 0x000164BA
		public void SolveForward(Vector3 position)
		{
			if (!base.initiated)
			{
				if (!Warning.logged)
				{
					base.LogWarning("Trying to solve uninitiated FABRIK chain.");
				}
				return;
			}
			this.OnPreSolve();
			this.ForwardReach(position);
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x000182E4 File Offset: 0x000164E4
		public void SolveBackward(Vector3 position)
		{
			if (!base.initiated)
			{
				if (!Warning.logged)
				{
					base.LogWarning("Trying to solve uninitiated FABRIK chain.");
				}
				return;
			}
			this.BackwardReach(position);
			this.OnPostSolve();
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x0001830E File Offset: 0x0001650E
		public override Vector3 GetIKPosition()
		{
			if (this.target != null)
			{
				return this.target.position;
			}
			return this.IKPosition;
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x00018330 File Offset: 0x00016530
		protected override void OnInitiate()
		{
			if (this.firstInitiation || !Application.isPlaying)
			{
				this.IKPosition = this.bones[this.bones.Length - 1].transform.position;
			}
			for (int i = 0; i < this.bones.Length; i++)
			{
				this.bones[i].solverPosition = this.bones[i].transform.position;
				this.bones[i].solverRotation = this.bones[i].transform.rotation;
			}
			this.limitedBones = new bool[this.bones.Length];
			this.solverLocalPositions = new Vector3[this.bones.Length];
			base.InitiateBones();
			for (int j = 0; j < this.bones.Length; j++)
			{
				this.solverLocalPositions[j] = Quaternion.Inverse(this.GetParentSolverRotation(j)) * (this.bones[j].transform.position - this.GetParentSolverPosition(j));
			}
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x00018438 File Offset: 0x00016638
		protected override void OnUpdate()
		{
			if (this.IKPositionWeight <= 0f)
			{
				return;
			}
			this.IKPositionWeight = Mathf.Clamp(this.IKPositionWeight, 0f, 1f);
			this.OnPreSolve();
			if (this.target != null)
			{
				this.IKPosition = this.target.position;
			}
			if (this.XY)
			{
				this.IKPosition.z = this.bones[0].transform.position.z;
			}
			Vector3 vector = ((this.maxIterations > 1) ? base.GetSingularityOffset() : Vector3.zero);
			int num = 0;
			while (num < this.maxIterations && (!(vector == Vector3.zero) || num < 1 || this.tolerance <= 0f || base.positionOffset >= this.tolerance * this.tolerance))
			{
				this.lastLocalDirection = this.localDirection;
				if (this.OnPreIteration != null)
				{
					this.OnPreIteration(num);
				}
				this.Solve(this.IKPosition + ((num == 0) ? vector : Vector3.zero));
				num++;
			}
			this.OnPostSolve();
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000D04 RID: 3332 RVA: 0x0001855A File Offset: 0x0001675A
		protected override bool boneLengthCanBeZero
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x00018560 File Offset: 0x00016760
		private Vector3 SolveJoint(Vector3 pos1, Vector3 pos2, float length)
		{
			if (this.XY)
			{
				pos1.z = pos2.z;
			}
			return pos2 + (pos1 - pos2).normalized * length;
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x000185A0 File Offset: 0x000167A0
		private void OnPreSolve()
		{
			this.chainLength = 0f;
			for (int i = 0; i < this.bones.Length; i++)
			{
				this.bones[i].solverPosition = this.bones[i].transform.position;
				this.bones[i].solverRotation = this.bones[i].transform.rotation;
				if (i < this.bones.Length - 1)
				{
					this.bones[i].length = (this.bones[i].transform.position - this.bones[i + 1].transform.position).magnitude;
					this.bones[i].axis = Quaternion.Inverse(this.bones[i].transform.rotation) * (this.bones[i + 1].transform.position - this.bones[i].transform.position);
					this.chainLength += this.bones[i].length;
				}
				if (this.useRotationLimits)
				{
					this.solverLocalPositions[i] = Quaternion.Inverse(this.GetParentSolverRotation(i)) * (this.bones[i].transform.position - this.GetParentSolverPosition(i));
				}
			}
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x00018710 File Offset: 0x00016910
		private void OnPostSolve()
		{
			if (!this.useRotationLimits)
			{
				this.MapToSolverPositions();
			}
			else
			{
				this.MapToSolverPositionsLimited();
			}
			this.lastLocalDirection = this.localDirection;
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x00018734 File Offset: 0x00016934
		private void Solve(Vector3 targetPosition)
		{
			this.ForwardReach(targetPosition);
			this.BackwardReach(this.bones[0].transform.position);
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x00018758 File Offset: 0x00016958
		private void ForwardReach(Vector3 position)
		{
			this.bones[this.bones.Length - 1].solverPosition = Vector3.Lerp(this.bones[this.bones.Length - 1].solverPosition, position, this.IKPositionWeight);
			for (int i = 0; i < this.limitedBones.Length; i++)
			{
				this.limitedBones[i] = false;
			}
			for (int j = this.bones.Length - 2; j > -1; j--)
			{
				this.bones[j].solverPosition = this.SolveJoint(this.bones[j].solverPosition, this.bones[j + 1].solverPosition, this.bones[j].length);
				this.LimitForward(j, j + 1);
			}
			this.LimitForward(0, 0);
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x0001881C File Offset: 0x00016A1C
		private void SolverMove(int index, Vector3 offset)
		{
			for (int i = index; i < this.bones.Length; i++)
			{
				this.bones[i].solverPosition += offset;
			}
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x00018858 File Offset: 0x00016A58
		private void SolverRotate(int index, Quaternion rotation, bool recursive)
		{
			for (int i = index; i < this.bones.Length; i++)
			{
				this.bones[i].solverRotation = rotation * this.bones[i].solverRotation;
				if (!recursive)
				{
					return;
				}
			}
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x0001889C File Offset: 0x00016A9C
		private void SolverRotateChildren(int index, Quaternion rotation)
		{
			for (int i = index + 1; i < this.bones.Length; i++)
			{
				this.bones[i].solverRotation = rotation * this.bones[i].solverRotation;
			}
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x000188E0 File Offset: 0x00016AE0
		private void SolverMoveChildrenAroundPoint(int index, Quaternion rotation)
		{
			for (int i = index + 1; i < this.bones.Length; i++)
			{
				Vector3 vector = this.bones[i].solverPosition - this.bones[index].solverPosition;
				this.bones[i].solverPosition = this.bones[index].solverPosition + rotation * vector;
			}
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x00018948 File Offset: 0x00016B48
		private Quaternion GetParentSolverRotation(int index)
		{
			if (index > 0)
			{
				return this.bones[index - 1].solverRotation;
			}
			if (this.bones[0].transform.parent == null)
			{
				return Quaternion.identity;
			}
			return this.bones[0].transform.parent.rotation;
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x000189A0 File Offset: 0x00016BA0
		private Vector3 GetParentSolverPosition(int index)
		{
			if (index > 0)
			{
				return this.bones[index - 1].solverPosition;
			}
			if (this.bones[0].transform.parent == null)
			{
				return Vector3.zero;
			}
			return this.bones[0].transform.parent.position;
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x000189F8 File Offset: 0x00016BF8
		private Quaternion GetLimitedRotation(int index, Quaternion q, out bool changed)
		{
			changed = false;
			Quaternion parentSolverRotation = this.GetParentSolverRotation(index);
			Quaternion quaternion = Quaternion.Inverse(parentSolverRotation) * q;
			Quaternion limitedLocalRotation = this.bones[index].rotationLimit.GetLimitedLocalRotation(quaternion, out changed);
			if (!changed)
			{
				return q;
			}
			return parentSolverRotation * limitedLocalRotation;
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x00018A40 File Offset: 0x00016C40
		private void LimitForward(int rotateBone, int limitBone)
		{
			if (!this.useRotationLimits)
			{
				return;
			}
			if (this.bones[limitBone].rotationLimit == null)
			{
				return;
			}
			Vector3 solverPosition = this.bones[this.bones.Length - 1].solverPosition;
			int num = rotateBone;
			while (num < this.bones.Length - 1 && !this.limitedBones[num])
			{
				Quaternion quaternion = Quaternion.FromToRotation(this.bones[num].solverRotation * this.bones[num].axis, this.bones[num + 1].solverPosition - this.bones[num].solverPosition);
				this.SolverRotate(num, quaternion, false);
				num++;
			}
			bool flag = false;
			Quaternion limitedRotation = this.GetLimitedRotation(limitBone, this.bones[limitBone].solverRotation, out flag);
			if (flag)
			{
				if (limitBone < this.bones.Length - 1)
				{
					Quaternion quaternion2 = QuaTools.FromToRotation(this.bones[limitBone].solverRotation, limitedRotation);
					this.bones[limitBone].solverRotation = limitedRotation;
					this.SolverRotateChildren(limitBone, quaternion2);
					this.SolverMoveChildrenAroundPoint(limitBone, quaternion2);
					Quaternion quaternion3 = Quaternion.FromToRotation(this.bones[this.bones.Length - 1].solverPosition - this.bones[rotateBone].solverPosition, solverPosition - this.bones[rotateBone].solverPosition);
					this.SolverRotate(rotateBone, quaternion3, true);
					this.SolverMoveChildrenAroundPoint(rotateBone, quaternion3);
					this.SolverMove(rotateBone, solverPosition - this.bones[this.bones.Length - 1].solverPosition);
				}
				else
				{
					this.bones[limitBone].solverRotation = limitedRotation;
				}
			}
			this.limitedBones[limitBone] = true;
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x00018BE8 File Offset: 0x00016DE8
		private void BackwardReach(Vector3 position)
		{
			if (this.useRotationLimits)
			{
				this.BackwardReachLimited(position);
				return;
			}
			this.BackwardReachUnlimited(position);
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x00018C04 File Offset: 0x00016E04
		private void BackwardReachUnlimited(Vector3 position)
		{
			this.bones[0].solverPosition = position;
			for (int i = 1; i < this.bones.Length; i++)
			{
				this.bones[i].solverPosition = this.SolveJoint(this.bones[i].solverPosition, this.bones[i - 1].solverPosition, this.bones[i - 1].length);
			}
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x00018C70 File Offset: 0x00016E70
		private void BackwardReachLimited(Vector3 position)
		{
			this.bones[0].solverPosition = position;
			for (int i = 0; i < this.bones.Length - 1; i++)
			{
				Vector3 vector = this.SolveJoint(this.bones[i + 1].solverPosition, this.bones[i].solverPosition, this.bones[i].length);
				Quaternion quaternion = Quaternion.FromToRotation(this.bones[i].solverRotation * this.bones[i].axis, vector - this.bones[i].solverPosition) * this.bones[i].solverRotation;
				if (this.bones[i].rotationLimit != null)
				{
					bool flag = false;
					quaternion = this.GetLimitedRotation(i, quaternion, out flag);
				}
				Quaternion quaternion2 = QuaTools.FromToRotation(this.bones[i].solverRotation, quaternion);
				this.bones[i].solverRotation = quaternion;
				this.SolverRotateChildren(i, quaternion2);
				this.bones[i + 1].solverPosition = this.bones[i].solverPosition + this.bones[i].solverRotation * this.solverLocalPositions[i + 1];
			}
			for (int j = 0; j < this.bones.Length; j++)
			{
				this.bones[j].solverRotation = Quaternion.LookRotation(this.bones[j].solverRotation * Vector3.forward, this.bones[j].solverRotation * Vector3.up);
			}
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x00018E08 File Offset: 0x00017008
		private void MapToSolverPositions()
		{
			this.bones[0].transform.position = this.bones[0].solverPosition;
			for (int i = 0; i < this.bones.Length - 1; i++)
			{
				if (this.XY)
				{
					this.bones[i].Swing2D(this.bones[i + 1].solverPosition, 1f);
				}
				else
				{
					this.bones[i].Swing(this.bones[i + 1].solverPosition, 1f);
				}
			}
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x00018E98 File Offset: 0x00017098
		private void MapToSolverPositionsLimited()
		{
			this.bones[0].transform.position = this.bones[0].solverPosition;
			for (int i = 0; i < this.bones.Length; i++)
			{
				if (i < this.bones.Length - 1)
				{
					this.bones[i].transform.rotation = this.bones[i].solverRotation;
				}
			}
		}

		// Token: 0x0400092E RID: 2350
		public IKSolver.IterationDelegate OnPreIteration;

		// Token: 0x0400092F RID: 2351
		private bool[] limitedBones = new bool[0];

		// Token: 0x04000930 RID: 2352
		private Vector3[] solverLocalPositions = new Vector3[0];
	}
}
