using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001C5 RID: 453
	[Serializable]
	public class FBIKChain
	{
		// Token: 0x06000C79 RID: 3193 RVA: 0x00013D58 File Offset: 0x00011F58
		public FBIKChain()
		{
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x00013DC0 File Offset: 0x00011FC0
		public FBIKChain(float pin, float pull, params Transform[] nodeTransforms)
		{
			this.pin = pin;
			this.pull = pull;
			this.SetNodes(nodeTransforms);
			this.children = new int[0];
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x00013E48 File Offset: 0x00012048
		public void SetNodes(params Transform[] boneTransforms)
		{
			this.nodes = new IKSolver.Node[boneTransforms.Length];
			for (int i = 0; i < boneTransforms.Length; i++)
			{
				this.nodes[i] = new IKSolver.Node(boneTransforms[i]);
			}
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x00013E84 File Offset: 0x00012084
		public int GetNodeIndex(Transform boneTransform)
		{
			for (int i = 0; i < this.nodes.Length; i++)
			{
				if (this.nodes[i].transform == boneTransform)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x00013EBC File Offset: 0x000120BC
		public bool IsValid(ref string message)
		{
			if (this.nodes.Length == 0)
			{
				message = "FBIK chain contains no nodes.";
				return false;
			}
			IKSolver.Node[] array = this.nodes;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].transform == null)
				{
					message = "Node transform is null in FBIK chain.";
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x00013F0C File Offset: 0x0001210C
		public void Initiate(IKSolverFullBody solver)
		{
			this.initiated = false;
			foreach (IKSolver.Node node in this.nodes)
			{
				node.solverPosition = node.transform.position;
			}
			this.CalculateBoneLengths(solver);
			FBIKChain.ChildConstraint[] array2 = this.childConstraints;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].Initiate(solver);
			}
			if (this.nodes.Length == 3)
			{
				this.bendConstraint.SetBones(this.nodes[0].transform, this.nodes[1].transform, this.nodes[2].transform);
				this.bendConstraint.Initiate(solver);
			}
			this.crossFades = new float[this.children.Length];
			this.initiated = true;
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x00013FD0 File Offset: 0x000121D0
		public void ReadPose(IKSolverFullBody solver, bool fullBody)
		{
			if (!this.initiated)
			{
				return;
			}
			for (int i = 0; i < this.nodes.Length; i++)
			{
				this.nodes[i].solverPosition = this.nodes[i].transform.position + this.nodes[i].offset;
			}
			this.CalculateBoneLengths(solver);
			if (fullBody)
			{
				for (int j = 0; j < this.childConstraints.Length; j++)
				{
					this.childConstraints[j].OnPreSolve(solver);
				}
				if (this.children.Length != 0)
				{
					float num = this.nodes[this.nodes.Length - 1].effectorPositionWeight;
					for (int k = 0; k < this.children.Length; k++)
					{
						num += solver.chain[this.children[k]].nodes[0].effectorPositionWeight * solver.chain[this.children[k]].pull;
					}
					num = Mathf.Clamp(num, 1f, float.PositiveInfinity);
					for (int l = 0; l < this.children.Length; l++)
					{
						this.crossFades[l] = solver.chain[this.children[l]].nodes[0].effectorPositionWeight * solver.chain[this.children[l]].pull / num;
					}
				}
				this.pullParentSum = 0f;
				for (int m = 0; m < this.children.Length; m++)
				{
					this.pullParentSum += solver.chain[this.children[m]].pull;
				}
				this.pullParentSum = Mathf.Clamp(this.pullParentSum, 1f, float.PositiveInfinity);
				if (this.nodes.Length == 3)
				{
					this.reachForce = this.reach * Mathf.Clamp(this.nodes[2].effectorPositionWeight, 0f, 1f);
				}
				else
				{
					this.reachForce = 0f;
				}
				if (this.push > 0f && this.nodes.Length > 1)
				{
					this.distance = Vector3.Distance(this.nodes[0].transform.position, this.nodes[this.nodes.Length - 1].transform.position);
				}
			}
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x00014218 File Offset: 0x00012418
		private void CalculateBoneLengths(IKSolverFullBody solver)
		{
			this.length = 0f;
			for (int i = 0; i < this.nodes.Length - 1; i++)
			{
				this.nodes[i].length = Vector3.Distance(this.nodes[i].transform.position, this.nodes[i + 1].transform.position);
				this.length += this.nodes[i].length;
				if (this.nodes[i].length == 0f)
				{
					Warning.Log(string.Concat(new string[]
					{
						"Bone ",
						this.nodes[i].transform.name,
						" - ",
						this.nodes[i + 1].transform.name,
						" length is zero, can not solve."
					}), this.nodes[i].transform, false);
					return;
				}
			}
			for (int j = 0; j < this.children.Length; j++)
			{
				solver.chain[this.children[j]].rootLength = (solver.chain[this.children[j]].nodes[0].transform.position - this.nodes[this.nodes.Length - 1].transform.position).magnitude;
				if (solver.chain[this.children[j]].rootLength == 0f)
				{
					return;
				}
			}
			if (this.nodes.Length == 3)
			{
				this.sqrMag1 = this.nodes[0].length * this.nodes[0].length;
				this.sqrMag2 = this.nodes[1].length * this.nodes[1].length;
				this.sqrMagDif = this.sqrMag1 - this.sqrMag2;
			}
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x00014404 File Offset: 0x00012604
		public void Reach(IKSolverFullBody solver)
		{
			if (!this.initiated)
			{
				return;
			}
			for (int i = 0; i < this.children.Length; i++)
			{
				solver.chain[this.children[i]].Reach(solver);
			}
			if (this.reachForce <= 0f)
			{
				return;
			}
			Vector3 vector = this.nodes[2].solverPosition - this.nodes[0].solverPosition;
			if (vector == Vector3.zero)
			{
				return;
			}
			float magnitude = vector.magnitude;
			Vector3 vector2 = vector / magnitude * this.length;
			float num = Mathf.Clamp(magnitude / this.length, 1f - this.reachForce, 1f + this.reachForce) - 1f;
			num = Mathf.Clamp(num + this.reachForce, -1f, 1f);
			FBIKChain.Smoothing smoothing = this.reachSmoothing;
			if (smoothing != FBIKChain.Smoothing.Exponential)
			{
				if (smoothing == FBIKChain.Smoothing.Cubic)
				{
					num *= num * num;
				}
			}
			else
			{
				num *= num;
			}
			Vector3 vector3 = vector2 * Mathf.Clamp(num, 0f, magnitude);
			this.nodes[0].solverPosition += vector3 * (1f - this.nodes[0].effectorPositionWeight);
			this.nodes[2].solverPosition += vector3;
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x00014564 File Offset: 0x00012764
		public Vector3 Push(IKSolverFullBody solver)
		{
			Vector3 vector = Vector3.zero;
			for (int i = 0; i < this.children.Length; i++)
			{
				vector += solver.chain[this.children[i]].Push(solver) * solver.chain[this.children[i]].pushParent;
			}
			this.nodes[this.nodes.Length - 1].solverPosition += vector;
			if (this.nodes.Length < 2)
			{
				return Vector3.zero;
			}
			if (this.push <= 0f)
			{
				return Vector3.zero;
			}
			Vector3 vector2 = this.nodes[2].solverPosition - this.nodes[0].solverPosition;
			float magnitude = vector2.magnitude;
			if (magnitude == 0f)
			{
				return Vector3.zero;
			}
			float num = 1f - magnitude / this.distance;
			if (num <= 0f)
			{
				return Vector3.zero;
			}
			FBIKChain.Smoothing smoothing = this.pushSmoothing;
			if (smoothing != FBIKChain.Smoothing.Exponential)
			{
				if (smoothing == FBIKChain.Smoothing.Cubic)
				{
					num *= num * num;
				}
			}
			else
			{
				num *= num;
			}
			Vector3 vector3 = -vector2 * num * this.push;
			this.nodes[0].solverPosition += vector3;
			return vector3;
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x000146B4 File Offset: 0x000128B4
		public void SolveTrigonometric(IKSolverFullBody solver, bool calculateBendDirection = false)
		{
			if (!this.initiated)
			{
				return;
			}
			for (int i = 0; i < this.children.Length; i++)
			{
				solver.chain[this.children[i]].SolveTrigonometric(solver, calculateBendDirection);
			}
			if (this.nodes.Length != 3)
			{
				return;
			}
			Vector3 vector = this.nodes[2].solverPosition - this.nodes[0].solverPosition;
			float magnitude = vector.magnitude;
			if (magnitude == 0f)
			{
				return;
			}
			float num = Mathf.Clamp(magnitude, 0f, this.length * 0.99999f);
			Vector3 vector2 = vector / magnitude * num;
			Vector3 vector3 = ((calculateBendDirection && this.bendConstraint.initiated) ? this.bendConstraint.GetDir(solver) : (this.nodes[1].solverPosition - this.nodes[0].solverPosition));
			Vector3 dirToBendPoint = this.GetDirToBendPoint(vector2, vector3, num);
			this.nodes[1].solverPosition = this.nodes[0].solverPosition + dirToBendPoint;
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x000147C8 File Offset: 0x000129C8
		public void Stage1(IKSolverFullBody solver)
		{
			for (int i = 0; i < this.children.Length; i++)
			{
				solver.chain[this.children[i]].Stage1(solver);
			}
			if (this.children.Length == 0)
			{
				this.ForwardReach(this.nodes[this.nodes.Length - 1].solverPosition);
				return;
			}
			Vector3 vector = this.nodes[this.nodes.Length - 1].solverPosition;
			this.SolveChildConstraints(solver);
			for (int j = 0; j < this.children.Length; j++)
			{
				Vector3 vector2 = solver.chain[this.children[j]].nodes[0].solverPosition;
				if (solver.chain[this.children[j]].rootLength > 0f)
				{
					vector2 = this.SolveFABRIKJoint(this.nodes[this.nodes.Length - 1].solverPosition, solver.chain[this.children[j]].nodes[0].solverPosition, solver.chain[this.children[j]].rootLength);
				}
				if (this.pullParentSum > 0f)
				{
					vector += (vector2 - this.nodes[this.nodes.Length - 1].solverPosition) * (solver.chain[this.children[j]].pull / this.pullParentSum);
				}
			}
			this.ForwardReach(Vector3.Lerp(vector, this.nodes[this.nodes.Length - 1].solverPosition, this.pin));
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x00014958 File Offset: 0x00012B58
		public void Stage2(IKSolverFullBody solver, Vector3 position)
		{
			this.BackwardReach(position);
			int num = Mathf.Clamp(solver.iterations, 2, 4);
			if (this.childConstraints.Length != 0)
			{
				for (int i = 0; i < num; i++)
				{
					this.SolveConstraintSystems(solver);
				}
			}
			for (int j = 0; j < this.children.Length; j++)
			{
				solver.chain[this.children[j]].Stage2(solver, this.nodes[this.nodes.Length - 1].solverPosition);
			}
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x000149D4 File Offset: 0x00012BD4
		public void SolveConstraintSystems(IKSolverFullBody solver)
		{
			this.SolveChildConstraints(solver);
			for (int i = 0; i < this.children.Length; i++)
			{
				this.SolveLinearConstraint(this.nodes[this.nodes.Length - 1], solver.chain[this.children[i]].nodes[0], this.crossFades[i], solver.chain[this.children[i]].rootLength);
			}
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x00014A44 File Offset: 0x00012C44
		private Vector3 SolveFABRIKJoint(Vector3 pos1, Vector3 pos2, float length)
		{
			return pos2 + (pos1 - pos2).normalized * length;
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x00014A6C File Offset: 0x00012C6C
		protected Vector3 GetDirToBendPoint(Vector3 direction, Vector3 bendDirection, float directionMagnitude)
		{
			float num = (directionMagnitude * directionMagnitude + this.sqrMagDif) / 2f / directionMagnitude;
			float num2 = (float)Math.Sqrt((double)Mathf.Clamp(this.sqrMag1 - num * num, 0f, float.PositiveInfinity));
			if (direction == Vector3.zero)
			{
				return Vector3.zero;
			}
			return Quaternion.LookRotation(direction, bendDirection) * new Vector3(0f, num2, num);
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x00014AD8 File Offset: 0x00012CD8
		private void SolveChildConstraints(IKSolverFullBody solver)
		{
			for (int i = 0; i < this.childConstraints.Length; i++)
			{
				this.childConstraints[i].Solve(solver);
			}
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x00014B08 File Offset: 0x00012D08
		private void SolveLinearConstraint(IKSolver.Node node1, IKSolver.Node node2, float crossFade, float distance)
		{
			Vector3 vector = node2.solverPosition - node1.solverPosition;
			float magnitude = vector.magnitude;
			if (distance == magnitude)
			{
				return;
			}
			if (magnitude == 0f)
			{
				return;
			}
			Vector3 vector2 = vector * (1f - distance / magnitude);
			node1.solverPosition += vector2 * crossFade;
			node2.solverPosition -= vector2 * (1f - crossFade);
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x00014B88 File Offset: 0x00012D88
		public void ForwardReach(Vector3 position)
		{
			this.nodes[this.nodes.Length - 1].solverPosition = position;
			for (int i = this.nodes.Length - 2; i > -1; i--)
			{
				this.nodes[i].solverPosition = this.SolveFABRIKJoint(this.nodes[i].solverPosition, this.nodes[i + 1].solverPosition, this.nodes[i].length);
			}
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x00014C00 File Offset: 0x00012E00
		private void BackwardReach(Vector3 position)
		{
			if (this.rootLength > 0f)
			{
				position = this.SolveFABRIKJoint(this.nodes[0].solverPosition, position, this.rootLength);
			}
			this.nodes[0].solverPosition = position;
			for (int i = 1; i < this.nodes.Length; i++)
			{
				this.nodes[i].solverPosition = this.SolveFABRIKJoint(this.nodes[i].solverPosition, this.nodes[i - 1].solverPosition, this.nodes[i - 1].length);
			}
		}

		// Token: 0x040008A7 RID: 2215
		[Range(0f, 1f)]
		public float pin;

		// Token: 0x040008A8 RID: 2216
		[Range(0f, 1f)]
		public float pull = 1f;

		// Token: 0x040008A9 RID: 2217
		[Range(0f, 1f)]
		public float push;

		// Token: 0x040008AA RID: 2218
		[Range(-1f, 1f)]
		public float pushParent;

		// Token: 0x040008AB RID: 2219
		[Range(0f, 1f)]
		public float reach = 0.1f;

		// Token: 0x040008AC RID: 2220
		public FBIKChain.Smoothing reachSmoothing = FBIKChain.Smoothing.Exponential;

		// Token: 0x040008AD RID: 2221
		public FBIKChain.Smoothing pushSmoothing = FBIKChain.Smoothing.Exponential;

		// Token: 0x040008AE RID: 2222
		public IKSolver.Node[] nodes = new IKSolver.Node[0];

		// Token: 0x040008AF RID: 2223
		public int[] children = new int[0];

		// Token: 0x040008B0 RID: 2224
		public FBIKChain.ChildConstraint[] childConstraints = new FBIKChain.ChildConstraint[0];

		// Token: 0x040008B1 RID: 2225
		public IKConstraintBend bendConstraint = new IKConstraintBend();

		// Token: 0x040008B2 RID: 2226
		private float rootLength;

		// Token: 0x040008B3 RID: 2227
		private bool initiated;

		// Token: 0x040008B4 RID: 2228
		private float length;

		// Token: 0x040008B5 RID: 2229
		private float distance;

		// Token: 0x040008B6 RID: 2230
		private IKSolver.Point p;

		// Token: 0x040008B7 RID: 2231
		private float reachForce;

		// Token: 0x040008B8 RID: 2232
		private float pullParentSum;

		// Token: 0x040008B9 RID: 2233
		private float[] crossFades;

		// Token: 0x040008BA RID: 2234
		private float sqrMag1;

		// Token: 0x040008BB RID: 2235
		private float sqrMag2;

		// Token: 0x040008BC RID: 2236
		private float sqrMagDif;

		// Token: 0x040008BD RID: 2237
		private const float maxLimbLength = 0.99999f;

		// Token: 0x0200026F RID: 623
		[Serializable]
		public class ChildConstraint
		{
			// Token: 0x1700009C RID: 156
			// (get) Token: 0x060011C8 RID: 4552 RVA: 0x00031D6F File Offset: 0x0002FF6F
			// (set) Token: 0x060011C9 RID: 4553 RVA: 0x00031D77 File Offset: 0x0002FF77
			public float nominalDistance { get; private set; }

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x060011CA RID: 4554 RVA: 0x00031D80 File Offset: 0x0002FF80
			// (set) Token: 0x060011CB RID: 4555 RVA: 0x00031D88 File Offset: 0x0002FF88
			public bool isRigid { get; private set; }

			// Token: 0x060011CC RID: 4556 RVA: 0x00031D91 File Offset: 0x0002FF91
			public ChildConstraint(Transform bone1, Transform bone2, float pushElasticity = 0f, float pullElasticity = 0f)
			{
				this.bone1 = bone1;
				this.bone2 = bone2;
				this.pushElasticity = pushElasticity;
				this.pullElasticity = pullElasticity;
			}

			// Token: 0x060011CD RID: 4557 RVA: 0x00031DB6 File Offset: 0x0002FFB6
			public void Initiate(IKSolverFullBody solver)
			{
				this.chain1Index = solver.GetChainIndex(this.bone1);
				this.chain2Index = solver.GetChainIndex(this.bone2);
				this.OnPreSolve(solver);
			}

			// Token: 0x060011CE RID: 4558 RVA: 0x00031DE4 File Offset: 0x0002FFE4
			public void OnPreSolve(IKSolverFullBody solver)
			{
				this.nominalDistance = Vector3.Distance(solver.chain[this.chain1Index].nodes[0].transform.position, solver.chain[this.chain2Index].nodes[0].transform.position);
				this.isRigid = this.pushElasticity <= 0f && this.pullElasticity <= 0f;
				if (this.isRigid)
				{
					float num = solver.chain[this.chain1Index].pull - solver.chain[this.chain2Index].pull;
					this.crossFade = 1f - (0.5f + num * 0.5f);
				}
				else
				{
					this.crossFade = 0.5f;
				}
				this.inverseCrossFade = 1f - this.crossFade;
			}

			// Token: 0x060011CF RID: 4559 RVA: 0x00031EC4 File Offset: 0x000300C4
			public void Solve(IKSolverFullBody solver)
			{
				if (this.pushElasticity >= 1f && this.pullElasticity >= 1f)
				{
					return;
				}
				Vector3 vector = solver.chain[this.chain2Index].nodes[0].solverPosition - solver.chain[this.chain1Index].nodes[0].solverPosition;
				float magnitude = vector.magnitude;
				if (magnitude == this.nominalDistance)
				{
					return;
				}
				if (magnitude == 0f)
				{
					return;
				}
				float num = 1f;
				if (!this.isRigid)
				{
					float num2 = ((magnitude > this.nominalDistance) ? this.pullElasticity : this.pushElasticity);
					num = 1f - num2;
				}
				num *= 1f - this.nominalDistance / magnitude;
				Vector3 vector2 = vector * num;
				solver.chain[this.chain1Index].nodes[0].solverPosition += vector2 * this.crossFade;
				solver.chain[this.chain2Index].nodes[0].solverPosition -= vector2 * this.inverseCrossFade;
			}

			// Token: 0x04000BD7 RID: 3031
			public float pushElasticity;

			// Token: 0x04000BD8 RID: 3032
			public float pullElasticity;

			// Token: 0x04000BD9 RID: 3033
			[SerializeField]
			private Transform bone1;

			// Token: 0x04000BDA RID: 3034
			[SerializeField]
			private Transform bone2;

			// Token: 0x04000BDD RID: 3037
			private float crossFade;

			// Token: 0x04000BDE RID: 3038
			private float inverseCrossFade;

			// Token: 0x04000BDF RID: 3039
			private int chain1Index;

			// Token: 0x04000BE0 RID: 3040
			private int chain2Index;
		}

		// Token: 0x02000270 RID: 624
		[Serializable]
		public enum Smoothing
		{
			// Token: 0x04000BE2 RID: 3042
			None,
			// Token: 0x04000BE3 RID: 3043
			Exponential,
			// Token: 0x04000BE4 RID: 3044
			Cubic
		}
	}
}
