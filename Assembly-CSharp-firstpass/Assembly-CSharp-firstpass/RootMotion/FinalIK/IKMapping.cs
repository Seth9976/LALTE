using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001C8 RID: 456
	[Serializable]
	public class IKMapping
	{
		// Token: 0x06000CA8 RID: 3240 RVA: 0x00015D9E File Offset: 0x00013F9E
		public virtual bool IsValid(IKSolver solver, ref string message)
		{
			return true;
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x00015DA1 File Offset: 0x00013FA1
		public virtual void Initiate(IKSolverFullBody solver)
		{
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x00015DA4 File Offset: 0x00013FA4
		protected bool BoneIsValid(Transform bone, IKSolver solver, ref string message, Warning.Logger logger = null)
		{
			if (bone == null)
			{
				message = "IKMappingLimb contains a null reference.";
				if (logger != null)
				{
					logger(message);
				}
				return false;
			}
			if (solver.GetPoint(bone) == null)
			{
				message = "IKMappingLimb is referencing to a bone '" + bone.name + "' that does not excist in the Node Chain.";
				if (logger != null)
				{
					logger(message);
				}
				return false;
			}
			return true;
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x00015E00 File Offset: 0x00014000
		protected Vector3 SolveFABRIKJoint(Vector3 pos1, Vector3 pos2, float length)
		{
			return pos2 + (pos1 - pos2).normalized * length;
		}

		// Token: 0x02000271 RID: 625
		[Serializable]
		public class BoneMap
		{
			// Token: 0x060011D0 RID: 4560 RVA: 0x00031FE8 File Offset: 0x000301E8
			public void Initiate(Transform transform, IKSolverFullBody solver)
			{
				this.transform = transform;
				solver.GetChainAndNodeIndexes(transform, out this.chainIndex, out this.nodeIndex);
			}

			// Token: 0x1700009E RID: 158
			// (get) Token: 0x060011D1 RID: 4561 RVA: 0x00032004 File Offset: 0x00030204
			public Vector3 swingDirection
			{
				get
				{
					return this.transform.rotation * this.localSwingAxis;
				}
			}

			// Token: 0x060011D2 RID: 4562 RVA: 0x0003201C File Offset: 0x0003021C
			public void StoreDefaultLocalState()
			{
				this.defaultLocalPosition = this.transform.localPosition;
				this.defaultLocalRotation = this.transform.localRotation;
			}

			// Token: 0x060011D3 RID: 4563 RVA: 0x00032040 File Offset: 0x00030240
			public void FixTransform(bool position)
			{
				if (position)
				{
					this.transform.localPosition = this.defaultLocalPosition;
				}
				this.transform.localRotation = this.defaultLocalRotation;
			}

			// Token: 0x1700009F RID: 159
			// (get) Token: 0x060011D4 RID: 4564 RVA: 0x00032067 File Offset: 0x00030267
			public bool isNodeBone
			{
				get
				{
					return this.nodeIndex != -1;
				}
			}

			// Token: 0x060011D5 RID: 4565 RVA: 0x00032075 File Offset: 0x00030275
			public void SetLength(IKMapping.BoneMap nextBone)
			{
				this.length = Vector3.Distance(this.transform.position, nextBone.transform.position);
			}

			// Token: 0x060011D6 RID: 4566 RVA: 0x00032098 File Offset: 0x00030298
			public void SetLocalSwingAxis(IKMapping.BoneMap swingTarget)
			{
				this.SetLocalSwingAxis(swingTarget, this);
			}

			// Token: 0x060011D7 RID: 4567 RVA: 0x000320A2 File Offset: 0x000302A2
			public void SetLocalSwingAxis(IKMapping.BoneMap bone1, IKMapping.BoneMap bone2)
			{
				this.localSwingAxis = Quaternion.Inverse(this.transform.rotation) * (bone1.transform.position - bone2.transform.position);
			}

			// Token: 0x060011D8 RID: 4568 RVA: 0x000320DA File Offset: 0x000302DA
			public void SetLocalTwistAxis(Vector3 twistDirection, Vector3 normalDirection)
			{
				Vector3.OrthoNormalize(ref normalDirection, ref twistDirection);
				this.localTwistAxis = Quaternion.Inverse(this.transform.rotation) * twistDirection;
			}

			// Token: 0x060011D9 RID: 4569 RVA: 0x00032104 File Offset: 0x00030304
			public void SetPlane(IKSolverFullBody solver, Transform planeBone1, Transform planeBone2, Transform planeBone3)
			{
				this.planeBone1 = planeBone1;
				this.planeBone2 = planeBone2;
				this.planeBone3 = planeBone3;
				solver.GetChainAndNodeIndexes(planeBone1, out this.plane1ChainIndex, out this.plane1NodeIndex);
				solver.GetChainAndNodeIndexes(planeBone2, out this.plane2ChainIndex, out this.plane2NodeIndex);
				solver.GetChainAndNodeIndexes(planeBone3, out this.plane3ChainIndex, out this.plane3NodeIndex);
				this.UpdatePlane(true, true);
			}

			// Token: 0x060011DA RID: 4570 RVA: 0x0003216C File Offset: 0x0003036C
			public void UpdatePlane(bool rotation, bool position)
			{
				Quaternion lastAnimatedTargetRotation = this.lastAnimatedTargetRotation;
				if (rotation)
				{
					this.defaultLocalTargetRotation = QuaTools.RotationToLocalSpace(this.transform.rotation, lastAnimatedTargetRotation);
				}
				if (position)
				{
					this.planePosition = Quaternion.Inverse(lastAnimatedTargetRotation) * (this.transform.position - this.planeBone1.position);
				}
			}

			// Token: 0x060011DB RID: 4571 RVA: 0x000321C9 File Offset: 0x000303C9
			public void SetIKPosition()
			{
				this.ikPosition = this.transform.position;
			}

			// Token: 0x060011DC RID: 4572 RVA: 0x000321DC File Offset: 0x000303DC
			public void MaintainRotation()
			{
				this.maintainRotation = this.transform.rotation;
			}

			// Token: 0x060011DD RID: 4573 RVA: 0x000321EF File Offset: 0x000303EF
			public void SetToIKPosition()
			{
				this.transform.position = this.ikPosition;
			}

			// Token: 0x060011DE RID: 4574 RVA: 0x00032204 File Offset: 0x00030404
			public void FixToNode(IKSolverFullBody solver, float weight, IKSolver.Node fixNode = null)
			{
				if (fixNode == null)
				{
					fixNode = solver.GetNode(this.chainIndex, this.nodeIndex);
				}
				if (weight >= 1f)
				{
					this.transform.position = fixNode.solverPosition;
					return;
				}
				this.transform.position = Vector3.Lerp(this.transform.position, fixNode.solverPosition, weight);
			}

			// Token: 0x060011DF RID: 4575 RVA: 0x00032264 File Offset: 0x00030464
			public Vector3 GetPlanePosition(IKSolverFullBody solver)
			{
				return solver.GetNode(this.plane1ChainIndex, this.plane1NodeIndex).solverPosition + this.GetTargetRotation(solver) * this.planePosition;
			}

			// Token: 0x060011E0 RID: 4576 RVA: 0x00032294 File Offset: 0x00030494
			public void PositionToPlane(IKSolverFullBody solver)
			{
				this.transform.position = this.GetPlanePosition(solver);
			}

			// Token: 0x060011E1 RID: 4577 RVA: 0x000322A8 File Offset: 0x000304A8
			public void RotateToPlane(IKSolverFullBody solver, float weight)
			{
				Quaternion quaternion = this.GetTargetRotation(solver) * this.defaultLocalTargetRotation;
				if (weight >= 1f)
				{
					this.transform.rotation = quaternion;
					return;
				}
				this.transform.rotation = Quaternion.Lerp(this.transform.rotation, quaternion, weight);
			}

			// Token: 0x060011E2 RID: 4578 RVA: 0x000322FA File Offset: 0x000304FA
			public void Swing(Vector3 swingTarget, float weight)
			{
				this.Swing(swingTarget, this.transform.position, weight);
			}

			// Token: 0x060011E3 RID: 4579 RVA: 0x00032310 File Offset: 0x00030510
			public void Swing(Vector3 pos1, Vector3 pos2, float weight)
			{
				Quaternion quaternion = Quaternion.FromToRotation(this.transform.rotation * this.localSwingAxis, pos1 - pos2) * this.transform.rotation;
				if (weight >= 1f)
				{
					this.transform.rotation = quaternion;
					return;
				}
				this.transform.rotation = Quaternion.Lerp(this.transform.rotation, quaternion, weight);
			}

			// Token: 0x060011E4 RID: 4580 RVA: 0x00032384 File Offset: 0x00030584
			public void Twist(Vector3 twistDirection, Vector3 normalDirection, float weight)
			{
				Vector3.OrthoNormalize(ref normalDirection, ref twistDirection);
				Quaternion quaternion = Quaternion.FromToRotation(this.transform.rotation * this.localTwistAxis, twistDirection) * this.transform.rotation;
				if (weight >= 1f)
				{
					this.transform.rotation = quaternion;
					return;
				}
				this.transform.rotation = Quaternion.Lerp(this.transform.rotation, quaternion, weight);
			}

			// Token: 0x060011E5 RID: 4581 RVA: 0x000323F9 File Offset: 0x000305F9
			public void RotateToMaintain(float weight)
			{
				if (weight <= 0f)
				{
					return;
				}
				this.transform.rotation = Quaternion.Lerp(this.transform.rotation, this.maintainRotation, weight);
			}

			// Token: 0x060011E6 RID: 4582 RVA: 0x00032428 File Offset: 0x00030628
			public void RotateToEffector(IKSolverFullBody solver, float weight)
			{
				if (!this.isNodeBone)
				{
					return;
				}
				float num = weight * solver.GetNode(this.chainIndex, this.nodeIndex).effectorRotationWeight;
				if (num <= 0f)
				{
					return;
				}
				if (num >= 1f)
				{
					this.transform.rotation = solver.GetNode(this.chainIndex, this.nodeIndex).solverRotation;
					return;
				}
				this.transform.rotation = Quaternion.Lerp(this.transform.rotation, solver.GetNode(this.chainIndex, this.nodeIndex).solverRotation, num);
			}

			// Token: 0x060011E7 RID: 4583 RVA: 0x000324C0 File Offset: 0x000306C0
			private Quaternion GetTargetRotation(IKSolverFullBody solver)
			{
				Vector3 solverPosition = solver.GetNode(this.plane1ChainIndex, this.plane1NodeIndex).solverPosition;
				Vector3 solverPosition2 = solver.GetNode(this.plane2ChainIndex, this.plane2NodeIndex).solverPosition;
				Vector3 solverPosition3 = solver.GetNode(this.plane3ChainIndex, this.plane3NodeIndex).solverPosition;
				if (solverPosition == solverPosition3)
				{
					return Quaternion.identity;
				}
				return Quaternion.LookRotation(solverPosition2 - solverPosition, solverPosition3 - solverPosition);
			}

			// Token: 0x170000A0 RID: 160
			// (get) Token: 0x060011E8 RID: 4584 RVA: 0x00032538 File Offset: 0x00030738
			private Quaternion lastAnimatedTargetRotation
			{
				get
				{
					if (this.planeBone1.position == this.planeBone3.position)
					{
						return Quaternion.identity;
					}
					return Quaternion.LookRotation(this.planeBone2.position - this.planeBone1.position, this.planeBone3.position - this.planeBone1.position);
				}
			}

			// Token: 0x04000BE5 RID: 3045
			public Transform transform;

			// Token: 0x04000BE6 RID: 3046
			public int chainIndex = -1;

			// Token: 0x04000BE7 RID: 3047
			public int nodeIndex = -1;

			// Token: 0x04000BE8 RID: 3048
			public Vector3 defaultLocalPosition;

			// Token: 0x04000BE9 RID: 3049
			public Quaternion defaultLocalRotation;

			// Token: 0x04000BEA RID: 3050
			public Vector3 localSwingAxis;

			// Token: 0x04000BEB RID: 3051
			public Vector3 localTwistAxis;

			// Token: 0x04000BEC RID: 3052
			public Vector3 planePosition;

			// Token: 0x04000BED RID: 3053
			public Vector3 ikPosition;

			// Token: 0x04000BEE RID: 3054
			public Quaternion defaultLocalTargetRotation;

			// Token: 0x04000BEF RID: 3055
			private Quaternion maintainRotation;

			// Token: 0x04000BF0 RID: 3056
			public float length;

			// Token: 0x04000BF1 RID: 3057
			public Quaternion animatedRotation;

			// Token: 0x04000BF2 RID: 3058
			private Transform planeBone1;

			// Token: 0x04000BF3 RID: 3059
			private Transform planeBone2;

			// Token: 0x04000BF4 RID: 3060
			private Transform planeBone3;

			// Token: 0x04000BF5 RID: 3061
			private int plane1ChainIndex = -1;

			// Token: 0x04000BF6 RID: 3062
			private int plane1NodeIndex = -1;

			// Token: 0x04000BF7 RID: 3063
			private int plane2ChainIndex = -1;

			// Token: 0x04000BF8 RID: 3064
			private int plane2NodeIndex = -1;

			// Token: 0x04000BF9 RID: 3065
			private int plane3ChainIndex = -1;

			// Token: 0x04000BFA RID: 3066
			private int plane3NodeIndex = -1;
		}
	}
}
