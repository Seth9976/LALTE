using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001C7 RID: 455
	[Serializable]
	public class IKEffector
	{
		// Token: 0x06000C99 RID: 3225 RVA: 0x000152E7 File Offset: 0x000134E7
		public IKSolver.Node GetNode(IKSolverFullBody solver)
		{
			return solver.chain[this.chainIndex].nodes[this.nodeIndex];
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000C9A RID: 3226 RVA: 0x00015302 File Offset: 0x00013502
		// (set) Token: 0x06000C9B RID: 3227 RVA: 0x0001530A File Offset: 0x0001350A
		public bool isEndEffector { get; private set; }

		// Token: 0x06000C9C RID: 3228 RVA: 0x00015314 File Offset: 0x00013514
		public void PinToBone(float positionWeight, float rotationWeight)
		{
			this.position = this.bone.position;
			this.positionWeight = Mathf.Clamp(positionWeight, 0f, 1f);
			this.rotation = this.bone.rotation;
			this.rotationWeight = Mathf.Clamp(rotationWeight, 0f, 1f);
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x00015370 File Offset: 0x00013570
		public IKEffector()
		{
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x00015418 File Offset: 0x00013618
		public IKEffector(Transform bone, Transform[] childBones)
		{
			this.bone = bone;
			this.childBones = childBones;
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x000154D0 File Offset: 0x000136D0
		public bool IsValid(IKSolver solver, ref string message)
		{
			if (this.bone == null)
			{
				message = "IK Effector bone is null.";
				return false;
			}
			if (solver.GetPoint(this.bone) == null)
			{
				message = "IK Effector is referencing to a bone '" + this.bone.name + "' that does not excist in the Node Chain.";
				return false;
			}
			Transform[] array = this.childBones;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == null)
				{
					message = "IK Effector contains a null reference.";
					return false;
				}
			}
			foreach (Transform transform in this.childBones)
			{
				if (solver.GetPoint(transform) == null)
				{
					message = "IK Effector is referencing to a bone '" + transform.name + "' that does not excist in the Node Chain.";
					return false;
				}
			}
			if (this.planeBone1 != null && solver.GetPoint(this.planeBone1) == null)
			{
				message = "IK Effector is referencing to a bone '" + this.planeBone1.name + "' that does not excist in the Node Chain.";
				return false;
			}
			if (this.planeBone2 != null && solver.GetPoint(this.planeBone2) == null)
			{
				message = "IK Effector is referencing to a bone '" + this.planeBone2.name + "' that does not excist in the Node Chain.";
				return false;
			}
			if (this.planeBone3 != null && solver.GetPoint(this.planeBone3) == null)
			{
				message = "IK Effector is referencing to a bone '" + this.planeBone3.name + "' that does not excist in the Node Chain.";
				return false;
			}
			return true;
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x00015634 File Offset: 0x00013834
		public void Initiate(IKSolverFullBody solver)
		{
			this.position = this.bone.position;
			this.rotation = this.bone.rotation;
			this.animatedPlaneRotation = Quaternion.identity;
			solver.GetChainAndNodeIndexes(this.bone, out this.chainIndex, out this.nodeIndex);
			this.childChainIndexes = new int[this.childBones.Length];
			this.childNodeIndexes = new int[this.childBones.Length];
			for (int i = 0; i < this.childBones.Length; i++)
			{
				solver.GetChainAndNodeIndexes(this.childBones[i], out this.childChainIndexes[i], out this.childNodeIndexes[i]);
			}
			this.localPositions = new Vector3[this.childBones.Length];
			this.usePlaneNodes = false;
			if (this.planeBone1 != null)
			{
				solver.GetChainAndNodeIndexes(this.planeBone1, out this.plane1ChainIndex, out this.plane1NodeIndex);
				if (this.planeBone2 != null)
				{
					solver.GetChainAndNodeIndexes(this.planeBone2, out this.plane2ChainIndex, out this.plane2NodeIndex);
					if (this.planeBone3 != null)
					{
						solver.GetChainAndNodeIndexes(this.planeBone3, out this.plane3ChainIndex, out this.plane3NodeIndex);
						this.usePlaneNodes = true;
					}
				}
				this.isEndEffector = true;
				return;
			}
			this.isEndEffector = false;
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x00015788 File Offset: 0x00013988
		public void ResetOffset(IKSolverFullBody solver)
		{
			solver.GetNode(this.chainIndex, this.nodeIndex).offset = Vector3.zero;
			for (int i = 0; i < this.childChainIndexes.Length; i++)
			{
				solver.GetNode(this.childChainIndexes[i], this.childNodeIndexes[i]).offset = Vector3.zero;
			}
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x000157E4 File Offset: 0x000139E4
		public void SetToTarget()
		{
			if (this.target == null)
			{
				return;
			}
			this.position = this.target.position;
			this.rotation = this.target.rotation;
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00015818 File Offset: 0x00013A18
		public void OnPreSolve(IKSolverFullBody solver)
		{
			this.positionWeight = Mathf.Clamp(this.positionWeight, 0f, 1f);
			this.rotationWeight = Mathf.Clamp(this.rotationWeight, 0f, 1f);
			this.maintainRelativePositionWeight = Mathf.Clamp(this.maintainRelativePositionWeight, 0f, 1f);
			this.posW = this.positionWeight * solver.IKPositionWeight;
			this.rotW = this.rotationWeight * solver.IKPositionWeight;
			solver.GetNode(this.chainIndex, this.nodeIndex).effectorPositionWeight = this.posW;
			solver.GetNode(this.chainIndex, this.nodeIndex).effectorRotationWeight = this.rotW;
			solver.GetNode(this.chainIndex, this.nodeIndex).solverRotation = this.rotation;
			if (float.IsInfinity(this.positionOffset.x) || float.IsInfinity(this.positionOffset.y) || float.IsInfinity(this.positionOffset.z))
			{
				Debug.LogError("Invalid IKEffector.positionOffset (contains Infinity)! Please make sure not to set IKEffector.positionOffset to infinite values.", this.bone);
			}
			if (float.IsNaN(this.positionOffset.x) || float.IsNaN(this.positionOffset.y) || float.IsNaN(this.positionOffset.z))
			{
				Debug.LogError("Invalid IKEffector.positionOffset (contains NaN)! Please make sure not to set IKEffector.positionOffset to NaN values.", this.bone);
			}
			if (this.positionOffset.sqrMagnitude > 1E+10f)
			{
				Debug.LogError("Additive effector positionOffset detected in Full Body IK (extremely large value). Make sure you are not circularily adding to effector positionOffset each frame.", this.bone);
			}
			if (float.IsInfinity(this.position.x) || float.IsInfinity(this.position.y) || float.IsInfinity(this.position.z))
			{
				Debug.LogError("Invalid IKEffector.position (contains Infinity)!");
			}
			solver.GetNode(this.chainIndex, this.nodeIndex).offset += this.positionOffset * solver.IKPositionWeight;
			if (this.effectChildNodes && solver.iterations > 0)
			{
				for (int i = 0; i < this.childBones.Length; i++)
				{
					this.localPositions[i] = this.childBones[i].transform.position - this.bone.transform.position;
					solver.GetNode(this.childChainIndexes[i], this.childNodeIndexes[i]).offset += this.positionOffset * solver.IKPositionWeight;
				}
			}
			if (this.usePlaneNodes && this.maintainRelativePositionWeight > 0f)
			{
				this.animatedPlaneRotation = Quaternion.LookRotation(this.planeBone2.position - this.planeBone1.position, this.planeBone3.position - this.planeBone1.position);
			}
			this.firstUpdate = true;
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00015B02 File Offset: 0x00013D02
		public void OnPostWrite()
		{
			this.positionOffset = Vector3.zero;
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x00015B10 File Offset: 0x00013D10
		private Quaternion GetPlaneRotation(IKSolverFullBody solver)
		{
			Vector3 solverPosition = solver.GetNode(this.plane1ChainIndex, this.plane1NodeIndex).solverPosition;
			Vector3 solverPosition2 = solver.GetNode(this.plane2ChainIndex, this.plane2NodeIndex).solverPosition;
			Vector3 solverPosition3 = solver.GetNode(this.plane3ChainIndex, this.plane3NodeIndex).solverPosition;
			Vector3 vector = solverPosition2 - solverPosition;
			Vector3 vector2 = solverPosition3 - solverPosition;
			if (vector == Vector3.zero)
			{
				Warning.Log("Make sure you are not placing 2 or more FBBIK effectors of the same chain to exactly the same position.", this.bone, false);
				return Quaternion.identity;
			}
			return Quaternion.LookRotation(vector, vector2);
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x00015BA0 File Offset: 0x00013DA0
		public void Update(IKSolverFullBody solver)
		{
			if (this.firstUpdate)
			{
				this.animatedPosition = this.bone.position + solver.GetNode(this.chainIndex, this.nodeIndex).offset;
				this.firstUpdate = false;
			}
			solver.GetNode(this.chainIndex, this.nodeIndex).solverPosition = Vector3.Lerp(this.GetPosition(solver, out this.planeRotationOffset), this.position, this.posW);
			if (!this.effectChildNodes)
			{
				return;
			}
			for (int i = 0; i < this.childBones.Length; i++)
			{
				solver.GetNode(this.childChainIndexes[i], this.childNodeIndexes[i]).solverPosition = Vector3.Lerp(solver.GetNode(this.childChainIndexes[i], this.childNodeIndexes[i]).solverPosition, solver.GetNode(this.chainIndex, this.nodeIndex).solverPosition + this.localPositions[i], this.posW);
			}
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x00015CA4 File Offset: 0x00013EA4
		private Vector3 GetPosition(IKSolverFullBody solver, out Quaternion planeRotationOffset)
		{
			planeRotationOffset = Quaternion.identity;
			if (!this.isEndEffector)
			{
				return solver.GetNode(this.chainIndex, this.nodeIndex).solverPosition;
			}
			if (this.maintainRelativePositionWeight <= 0f)
			{
				return this.animatedPosition;
			}
			Vector3 vector = this.bone.position;
			Vector3 vector2 = vector - this.planeBone1.position;
			planeRotationOffset = this.GetPlaneRotation(solver) * Quaternion.Inverse(this.animatedPlaneRotation);
			vector = solver.GetNode(this.plane1ChainIndex, this.plane1NodeIndex).solverPosition + planeRotationOffset * vector2;
			planeRotationOffset = Quaternion.Lerp(Quaternion.identity, planeRotationOffset, this.maintainRelativePositionWeight);
			return Vector3.Lerp(this.animatedPosition, vector + solver.GetNode(this.chainIndex, this.nodeIndex).offset, this.maintainRelativePositionWeight);
		}

		// Token: 0x040008D0 RID: 2256
		public Transform bone;

		// Token: 0x040008D1 RID: 2257
		public Transform target;

		// Token: 0x040008D2 RID: 2258
		[Range(0f, 1f)]
		public float positionWeight;

		// Token: 0x040008D3 RID: 2259
		[Range(0f, 1f)]
		public float rotationWeight;

		// Token: 0x040008D4 RID: 2260
		public Vector3 position = Vector3.zero;

		// Token: 0x040008D5 RID: 2261
		public Quaternion rotation = Quaternion.identity;

		// Token: 0x040008D6 RID: 2262
		public Vector3 positionOffset;

		// Token: 0x040008D8 RID: 2264
		public bool effectChildNodes = true;

		// Token: 0x040008D9 RID: 2265
		[Range(0f, 1f)]
		public float maintainRelativePositionWeight;

		// Token: 0x040008DA RID: 2266
		public Transform[] childBones = new Transform[0];

		// Token: 0x040008DB RID: 2267
		public Transform planeBone1;

		// Token: 0x040008DC RID: 2268
		public Transform planeBone2;

		// Token: 0x040008DD RID: 2269
		public Transform planeBone3;

		// Token: 0x040008DE RID: 2270
		public Quaternion planeRotationOffset = Quaternion.identity;

		// Token: 0x040008DF RID: 2271
		private float posW;

		// Token: 0x040008E0 RID: 2272
		private float rotW;

		// Token: 0x040008E1 RID: 2273
		private Vector3[] localPositions = new Vector3[0];

		// Token: 0x040008E2 RID: 2274
		private bool usePlaneNodes;

		// Token: 0x040008E3 RID: 2275
		private Quaternion animatedPlaneRotation = Quaternion.identity;

		// Token: 0x040008E4 RID: 2276
		private Vector3 animatedPosition;

		// Token: 0x040008E5 RID: 2277
		private bool firstUpdate;

		// Token: 0x040008E6 RID: 2278
		private int chainIndex = -1;

		// Token: 0x040008E7 RID: 2279
		private int nodeIndex = -1;

		// Token: 0x040008E8 RID: 2280
		private int plane1ChainIndex;

		// Token: 0x040008E9 RID: 2281
		private int plane1NodeIndex = -1;

		// Token: 0x040008EA RID: 2282
		private int plane2ChainIndex = -1;

		// Token: 0x040008EB RID: 2283
		private int plane2NodeIndex = -1;

		// Token: 0x040008EC RID: 2284
		private int plane3ChainIndex = -1;

		// Token: 0x040008ED RID: 2285
		private int plane3NodeIndex = -1;

		// Token: 0x040008EE RID: 2286
		private int[] childChainIndexes = new int[0];

		// Token: 0x040008EF RID: 2287
		private int[] childNodeIndexes = new int[0];
	}
}
