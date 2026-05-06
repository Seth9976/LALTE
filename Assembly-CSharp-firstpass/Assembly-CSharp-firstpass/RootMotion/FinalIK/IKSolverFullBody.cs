using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001D2 RID: 466
	[Serializable]
	public class IKSolverFullBody : IKSolver
	{
		// Token: 0x06000D23 RID: 3363 RVA: 0x00019618 File Offset: 0x00017818
		public IKEffector GetEffector(Transform t)
		{
			for (int i = 0; i < this.effectors.Length; i++)
			{
				if (this.effectors[i].bone == t)
				{
					return this.effectors[i];
				}
			}
			return null;
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x00019658 File Offset: 0x00017858
		public FBIKChain GetChain(Transform transform)
		{
			int chainIndex = this.GetChainIndex(transform);
			if (chainIndex == -1)
			{
				return null;
			}
			return this.chain[chainIndex];
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x0001967C File Offset: 0x0001787C
		public int GetChainIndex(Transform transform)
		{
			for (int i = 0; i < this.chain.Length; i++)
			{
				for (int j = 0; j < this.chain[i].nodes.Length; j++)
				{
					if (this.chain[i].nodes[j].transform == transform)
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x000196D5 File Offset: 0x000178D5
		public IKSolver.Node GetNode(int chainIndex, int nodeIndex)
		{
			return this.chain[chainIndex].nodes[nodeIndex];
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x000196E6 File Offset: 0x000178E6
		public void GetChainAndNodeIndexes(Transform transform, out int chainIndex, out int nodeIndex)
		{
			chainIndex = this.GetChainIndex(transform);
			if (chainIndex == -1)
			{
				nodeIndex = -1;
				return;
			}
			nodeIndex = this.chain[chainIndex].GetNodeIndex(transform);
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x0001970C File Offset: 0x0001790C
		public override IKSolver.Point[] GetPoints()
		{
			int num = 0;
			for (int i = 0; i < this.chain.Length; i++)
			{
				num += this.chain[i].nodes.Length;
			}
			IKSolver.Point[] array = new IKSolver.Point[num];
			int num2 = 0;
			for (int j = 0; j < this.chain.Length; j++)
			{
				for (int k = 0; k < this.chain[j].nodes.Length; k++)
				{
					array[num2] = this.chain[j].nodes[k];
					num2++;
				}
			}
			return array;
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x00019798 File Offset: 0x00017998
		public override IKSolver.Point GetPoint(Transform transform)
		{
			for (int i = 0; i < this.chain.Length; i++)
			{
				for (int j = 0; j < this.chain[i].nodes.Length; j++)
				{
					if (this.chain[i].nodes[j].transform == transform)
					{
						return this.chain[i].nodes[j];
					}
				}
			}
			return null;
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x00019800 File Offset: 0x00017A00
		public override bool IsValid(ref string message)
		{
			if (this.chain == null)
			{
				message = "FBIK chain is null, can't initiate solver.";
				return false;
			}
			if (this.chain.Length == 0)
			{
				message = "FBIK chain length is 0, can't initiate solver.";
				return false;
			}
			for (int i = 0; i < this.chain.Length; i++)
			{
				if (!this.chain[i].IsValid(ref message))
				{
					return false;
				}
			}
			IKEffector[] array = this.effectors;
			for (int j = 0; j < array.Length; j++)
			{
				if (!array[j].IsValid(this, ref message))
				{
					return false;
				}
			}
			if (!this.spineMapping.IsValid(this, ref message))
			{
				return false;
			}
			IKMappingLimb[] array2 = this.limbMappings;
			for (int j = 0; j < array2.Length; j++)
			{
				if (!array2[j].IsValid(this, ref message))
				{
					return false;
				}
			}
			IKMappingBone[] array3 = this.boneMappings;
			for (int j = 0; j < array3.Length; j++)
			{
				if (!array3[j].IsValid(this, ref message))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x000198D4 File Offset: 0x00017AD4
		public override void StoreDefaultLocalState()
		{
			this.spineMapping.StoreDefaultLocalState();
			for (int i = 0; i < this.limbMappings.Length; i++)
			{
				this.limbMappings[i].StoreDefaultLocalState();
			}
			for (int j = 0; j < this.boneMappings.Length; j++)
			{
				this.boneMappings[j].StoreDefaultLocalState();
			}
			if (this.OnStoreDefaultLocalState != null)
			{
				this.OnStoreDefaultLocalState();
			}
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x00019940 File Offset: 0x00017B40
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
			this.spineMapping.FixTransforms();
			for (int i = 0; i < this.limbMappings.Length; i++)
			{
				this.limbMappings[i].FixTransforms();
			}
			for (int j = 0; j < this.boneMappings.Length; j++)
			{
				this.boneMappings[j].FixTransforms();
			}
			if (this.OnFixTransforms != null)
			{
				this.OnFixTransforms();
			}
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x000199C4 File Offset: 0x00017BC4
		protected override void OnInitiate()
		{
			for (int i = 0; i < this.chain.Length; i++)
			{
				this.chain[i].Initiate(this);
			}
			IKEffector[] array = this.effectors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].Initiate(this);
			}
			this.spineMapping.Initiate(this);
			IKMappingBone[] array2 = this.boneMappings;
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j].Initiate(this);
			}
			IKMappingLimb[] array3 = this.limbMappings;
			for (int j = 0; j < array3.Length; j++)
			{
				array3[j].Initiate(this);
			}
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x00019A5C File Offset: 0x00017C5C
		protected override void OnUpdate()
		{
			if (this.IKPositionWeight <= 0f)
			{
				for (int i = 0; i < this.effectors.Length; i++)
				{
					this.effectors[i].positionOffset = Vector3.zero;
				}
				return;
			}
			if (this.chain.Length == 0)
			{
				return;
			}
			this.IKPositionWeight = Mathf.Clamp(this.IKPositionWeight, 0f, 1f);
			if (this.OnPreRead != null)
			{
				this.OnPreRead();
			}
			this.ReadPose();
			if (this.OnPreSolve != null)
			{
				this.OnPreSolve();
			}
			this.Solve();
			if (this.OnPostSolve != null)
			{
				this.OnPostSolve();
			}
			this.WritePose();
			for (int j = 0; j < this.effectors.Length; j++)
			{
				this.effectors[j].OnPostWrite();
			}
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x00019B2C File Offset: 0x00017D2C
		protected virtual void ReadPose()
		{
			for (int i = 0; i < this.chain.Length; i++)
			{
				if (this.chain[i].bendConstraint.initiated)
				{
					this.chain[i].bendConstraint.LimitBend(this.IKPositionWeight, this.GetEffector(this.chain[i].nodes[2].transform).positionWeight);
				}
			}
			for (int j = 0; j < this.effectors.Length; j++)
			{
				this.effectors[j].ResetOffset(this);
			}
			for (int k = 0; k < this.effectors.Length; k++)
			{
				this.effectors[k].OnPreSolve(this);
			}
			for (int l = 0; l < this.chain.Length; l++)
			{
				this.chain[l].ReadPose(this, this.iterations > 0);
			}
			if (this.iterations > 0)
			{
				this.spineMapping.ReadPose();
				for (int m = 0; m < this.boneMappings.Length; m++)
				{
					this.boneMappings[m].ReadPose();
				}
			}
			for (int n = 0; n < this.limbMappings.Length; n++)
			{
				this.limbMappings[n].ReadPose();
			}
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x00019C64 File Offset: 0x00017E64
		protected virtual void Solve()
		{
			if (this.iterations > 0)
			{
				for (int i = 0; i < (this.FABRIKPass ? this.iterations : 1); i++)
				{
					if (this.OnPreIteration != null)
					{
						this.OnPreIteration(i);
					}
					for (int j = 0; j < this.effectors.Length; j++)
					{
						if (this.effectors[j].isEndEffector)
						{
							this.effectors[j].Update(this);
						}
					}
					if (this.FABRIKPass)
					{
						this.chain[0].Push(this);
						if (this.FABRIKPass)
						{
							this.chain[0].Reach(this);
						}
						for (int k = 0; k < this.effectors.Length; k++)
						{
							if (!this.effectors[k].isEndEffector)
							{
								this.effectors[k].Update(this);
							}
						}
					}
					this.chain[0].SolveTrigonometric(this, false);
					if (this.FABRIKPass)
					{
						this.chain[0].Stage1(this);
						for (int l = 0; l < this.effectors.Length; l++)
						{
							if (!this.effectors[l].isEndEffector)
							{
								this.effectors[l].Update(this);
							}
						}
						this.chain[0].Stage2(this, this.chain[0].nodes[0].solverPosition);
					}
					if (this.OnPostIteration != null)
					{
						this.OnPostIteration(i);
					}
				}
			}
			if (this.OnPreBend != null)
			{
				this.OnPreBend();
			}
			for (int m = 0; m < this.effectors.Length; m++)
			{
				if (this.effectors[m].isEndEffector)
				{
					this.effectors[m].Update(this);
				}
			}
			this.ApplyBendConstraints();
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x00019E1A File Offset: 0x0001801A
		protected virtual void ApplyBendConstraints()
		{
			this.chain[0].SolveTrigonometric(this, true);
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x00019E2C File Offset: 0x0001802C
		protected virtual void WritePose()
		{
			if (this.IKPositionWeight <= 0f)
			{
				return;
			}
			if (this.iterations > 0)
			{
				this.spineMapping.WritePose(this);
				for (int i = 0; i < this.boneMappings.Length; i++)
				{
					this.boneMappings[i].WritePose(this.IKPositionWeight);
				}
			}
			for (int j = 0; j < this.limbMappings.Length; j++)
			{
				this.limbMappings[j].WritePose(this, this.iterations > 0);
			}
		}

		// Token: 0x04000937 RID: 2359
		[Range(0f, 10f)]
		public int iterations = 4;

		// Token: 0x04000938 RID: 2360
		public FBIKChain[] chain = new FBIKChain[0];

		// Token: 0x04000939 RID: 2361
		public IKEffector[] effectors = new IKEffector[0];

		// Token: 0x0400093A RID: 2362
		public IKMappingSpine spineMapping = new IKMappingSpine();

		// Token: 0x0400093B RID: 2363
		public IKMappingBone[] boneMappings = new IKMappingBone[0];

		// Token: 0x0400093C RID: 2364
		public IKMappingLimb[] limbMappings = new IKMappingLimb[0];

		// Token: 0x0400093D RID: 2365
		public bool FABRIKPass = true;

		// Token: 0x0400093E RID: 2366
		public IKSolver.UpdateDelegate OnPreRead;

		// Token: 0x0400093F RID: 2367
		public IKSolver.UpdateDelegate OnPreSolve;

		// Token: 0x04000940 RID: 2368
		public IKSolver.IterationDelegate OnPreIteration;

		// Token: 0x04000941 RID: 2369
		public IKSolver.IterationDelegate OnPostIteration;

		// Token: 0x04000942 RID: 2370
		public IKSolver.UpdateDelegate OnPreBend;

		// Token: 0x04000943 RID: 2371
		public IKSolver.UpdateDelegate OnPostSolve;

		// Token: 0x04000944 RID: 2372
		public IKSolver.UpdateDelegate OnStoreDefaultLocalState;

		// Token: 0x04000945 RID: 2373
		public IKSolver.UpdateDelegate OnFixTransforms;
	}
}
