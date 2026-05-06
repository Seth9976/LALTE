using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001D1 RID: 465
	[Serializable]
	public class IKSolverFABRIKRoot : IKSolver
	{
		// Token: 0x06000D18 RID: 3352 RVA: 0x00018F24 File Offset: 0x00017124
		public override bool IsValid(ref string message)
		{
			if (this.chains.Length == 0)
			{
				message = "IKSolverFABRIKRoot contains no chains.";
				return false;
			}
			FABRIKChain[] array = this.chains;
			for (int i = 0; i < array.Length; i++)
			{
				if (!array[i].IsValid(ref message))
				{
					return false;
				}
			}
			for (int j = 0; j < this.chains.Length; j++)
			{
				for (int k = 0; k < this.chains.Length; k++)
				{
					if (j != k && this.chains[j].ik == this.chains[k].ik)
					{
						message = this.chains[j].ik.name + " is represented more than once in IKSolverFABRIKRoot chain.";
						return false;
					}
				}
			}
			for (int l = 0; l < this.chains.Length; l++)
			{
				for (int m = 0; m < this.chains[l].children.Length; m++)
				{
					int num = this.chains[l].children[m];
					if (num < 0)
					{
						message = this.chains[l].ik.name + "IKSolverFABRIKRoot chain at index " + l.ToString() + " has invalid children array. Child index is < 0.";
						return false;
					}
					if (num == l)
					{
						message = this.chains[l].ik.name + "IKSolverFABRIKRoot chain at index " + l.ToString() + " has invalid children array. Child index is referencing to itself.";
						return false;
					}
					if (num >= this.chains.Length)
					{
						message = this.chains[l].ik.name + "IKSolverFABRIKRoot chain at index " + l.ToString() + " has invalid children array. Child index > number of chains";
						return false;
					}
					for (int n = 0; n < this.chains.Length; n++)
					{
						if (num == n)
						{
							for (int num2 = 0; num2 < this.chains[n].children.Length; num2++)
							{
								if (this.chains[n].children[num2] == l)
								{
									message = string.Concat(new string[]
									{
										"Circular parenting. ",
										this.chains[n].ik.name,
										" already has ",
										this.chains[l].ik.name,
										" listed as it's child."
									});
									return false;
								}
							}
						}
					}
					for (int num3 = 0; num3 < this.chains[l].children.Length; num3++)
					{
						if (m != num3 && this.chains[l].children[num3] == num)
						{
							message = "Chain number " + num.ToString() + " is represented more than once in the children of " + this.chains[l].ik.name;
							return false;
						}
					}
				}
			}
			return true;
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x000191DC File Offset: 0x000173DC
		public override void StoreDefaultLocalState()
		{
			this.rootDefaultPosition = this.root.localPosition;
			for (int i = 0; i < this.chains.Length; i++)
			{
				this.chains[i].ik.solver.StoreDefaultLocalState();
			}
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x00019224 File Offset: 0x00017424
		public override void FixTransforms()
		{
			if (!base.initiated)
			{
				return;
			}
			this.root.localPosition = this.rootDefaultPosition;
			for (int i = 0; i < this.chains.Length; i++)
			{
				this.chains[i].ik.solver.FixTransforms();
			}
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x00019278 File Offset: 0x00017478
		protected override void OnInitiate()
		{
			for (int i = 0; i < this.chains.Length; i++)
			{
				this.chains[i].Initiate();
			}
			this.isRoot = new bool[this.chains.Length];
			for (int j = 0; j < this.chains.Length; j++)
			{
				this.isRoot[j] = this.IsRoot(j);
			}
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x000192DC File Offset: 0x000174DC
		private bool IsRoot(int index)
		{
			for (int i = 0; i < this.chains.Length; i++)
			{
				for (int j = 0; j < this.chains[i].children.Length; j++)
				{
					if (this.chains[i].children[j] == index)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x0001932C File Offset: 0x0001752C
		protected override void OnUpdate()
		{
			if (this.IKPositionWeight <= 0f && this.zeroWeightApplied)
			{
				return;
			}
			this.IKPositionWeight = Mathf.Clamp(this.IKPositionWeight, 0f, 1f);
			for (int i = 0; i < this.chains.Length; i++)
			{
				this.chains[i].ik.solver.IKPositionWeight = this.IKPositionWeight;
			}
			if (this.IKPositionWeight <= 0f)
			{
				this.zeroWeightApplied = true;
				return;
			}
			this.zeroWeightApplied = false;
			for (int j = 0; j < this.iterations; j++)
			{
				for (int k = 0; k < this.chains.Length; k++)
				{
					if (this.isRoot[k])
					{
						this.chains[k].Stage1(this.chains);
					}
				}
				Vector3 centroid = this.GetCentroid();
				this.root.position = centroid;
				for (int l = 0; l < this.chains.Length; l++)
				{
					if (this.isRoot[l])
					{
						this.chains[l].Stage2(centroid, this.chains);
					}
				}
			}
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x00019444 File Offset: 0x00017644
		public override IKSolver.Point[] GetPoints()
		{
			IKSolver.Point[] array = new IKSolver.Point[0];
			for (int i = 0; i < this.chains.Length; i++)
			{
				this.AddPointsToArray(ref array, this.chains[i]);
			}
			return array;
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x0001947C File Offset: 0x0001767C
		public override IKSolver.Point GetPoint(Transform transform)
		{
			for (int i = 0; i < this.chains.Length; i++)
			{
				IKSolver.Point point = this.chains[i].ik.solver.GetPoint(transform);
				if (point != null)
				{
					return point;
				}
			}
			return null;
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x000194C0 File Offset: 0x000176C0
		private void AddPointsToArray(ref IKSolver.Point[] array, FABRIKChain chain)
		{
			IKSolver.Point[] points = chain.ik.solver.GetPoints();
			Array.Resize<IKSolver.Point>(ref array, array.Length + points.Length);
			int num = 0;
			for (int i = array.Length - points.Length; i < array.Length; i++)
			{
				array[i] = points[num];
				num++;
			}
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x00019510 File Offset: 0x00017710
		private Vector3 GetCentroid()
		{
			Vector3 vector = this.root.position;
			if (this.rootPin >= 1f)
			{
				return vector;
			}
			float num = 0f;
			for (int i = 0; i < this.chains.Length; i++)
			{
				if (this.isRoot[i])
				{
					num += this.chains[i].pull;
				}
			}
			for (int j = 0; j < this.chains.Length; j++)
			{
				if (this.isRoot[j] && num > 0f)
				{
					vector += (this.chains[j].ik.solver.bones[0].solverPosition - this.root.position) * (this.chains[j].pull / Mathf.Clamp(num, 1f, num));
				}
			}
			return Vector3.Lerp(vector, this.root.position, this.rootPin);
		}

		// Token: 0x04000931 RID: 2353
		public int iterations = 4;

		// Token: 0x04000932 RID: 2354
		[Range(0f, 1f)]
		public float rootPin;

		// Token: 0x04000933 RID: 2355
		public FABRIKChain[] chains = new FABRIKChain[0];

		// Token: 0x04000934 RID: 2356
		private bool zeroWeightApplied;

		// Token: 0x04000935 RID: 2357
		private bool[] isRoot;

		// Token: 0x04000936 RID: 2358
		private Vector3 rootDefaultPosition;
	}
}
