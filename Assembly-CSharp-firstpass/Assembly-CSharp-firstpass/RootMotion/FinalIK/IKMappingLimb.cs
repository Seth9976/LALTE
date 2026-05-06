using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001CA RID: 458
	[Serializable]
	public class IKMappingLimb : IKMapping
	{
		// Token: 0x06000CB5 RID: 3253 RVA: 0x00015F00 File Offset: 0x00014100
		public override bool IsValid(IKSolver solver, ref string message)
		{
			return base.IsValid(solver, ref message) && base.BoneIsValid(this.bone1, solver, ref message, null) && base.BoneIsValid(this.bone2, solver, ref message, null) && base.BoneIsValid(this.bone3, solver, ref message, null);
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x00015F54 File Offset: 0x00014154
		public IKMapping.BoneMap GetBoneMap(IKMappingLimb.BoneMapType boneMap)
		{
			switch (boneMap)
			{
			case IKMappingLimb.BoneMapType.Parent:
				if (this.parentBone == null)
				{
					Warning.Log("This limb does not have a parent (shoulder) bone", this.bone1, false);
				}
				return this.boneMapParent;
			case IKMappingLimb.BoneMapType.Bone1:
				return this.boneMap1;
			case IKMappingLimb.BoneMapType.Bone2:
				return this.boneMap2;
			default:
				return this.boneMap3;
			}
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x00015FB0 File Offset: 0x000141B0
		public void SetLimbOrientation(Vector3 upper, Vector3 lower)
		{
			this.boneMap1.defaultLocalTargetRotation = Quaternion.Inverse(Quaternion.Inverse(this.bone1.rotation) * Quaternion.LookRotation(this.bone2.position - this.bone1.position, this.bone1.rotation * -upper));
			this.boneMap2.defaultLocalTargetRotation = Quaternion.Inverse(Quaternion.Inverse(this.bone2.rotation) * Quaternion.LookRotation(this.bone3.position - this.bone2.position, this.bone2.rotation * -lower));
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x00016074 File Offset: 0x00014274
		public IKMappingLimb()
		{
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x000160C8 File Offset: 0x000142C8
		public IKMappingLimb(Transform bone1, Transform bone2, Transform bone3, Transform parentBone = null)
		{
			this.SetBones(bone1, bone2, bone3, parentBone);
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x00016124 File Offset: 0x00014324
		public void SetBones(Transform bone1, Transform bone2, Transform bone3, Transform parentBone = null)
		{
			this.bone1 = bone1;
			this.bone2 = bone2;
			this.bone3 = bone3;
			this.parentBone = parentBone;
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x00016143 File Offset: 0x00014343
		public void StoreDefaultLocalState()
		{
			if (this.parentBone != null)
			{
				this.boneMapParent.StoreDefaultLocalState();
			}
			this.boneMap1.StoreDefaultLocalState();
			this.boneMap2.StoreDefaultLocalState();
			this.boneMap3.StoreDefaultLocalState();
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x0001617F File Offset: 0x0001437F
		public void FixTransforms()
		{
			if (this.parentBone != null)
			{
				this.boneMapParent.FixTransform(false);
			}
			this.boneMap1.FixTransform(true);
			this.boneMap2.FixTransform(false);
			this.boneMap3.FixTransform(false);
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x000161C0 File Offset: 0x000143C0
		public override void Initiate(IKSolverFullBody solver)
		{
			if (this.boneMapParent == null)
			{
				this.boneMapParent = new IKMapping.BoneMap();
			}
			if (this.boneMap1 == null)
			{
				this.boneMap1 = new IKMapping.BoneMap();
			}
			if (this.boneMap2 == null)
			{
				this.boneMap2 = new IKMapping.BoneMap();
			}
			if (this.boneMap3 == null)
			{
				this.boneMap3 = new IKMapping.BoneMap();
			}
			if (this.parentBone != null)
			{
				this.boneMapParent.Initiate(this.parentBone, solver);
			}
			this.boneMap1.Initiate(this.bone1, solver);
			this.boneMap2.Initiate(this.bone2, solver);
			this.boneMap3.Initiate(this.bone3, solver);
			this.boneMap1.SetPlane(solver, this.boneMap1.transform, this.boneMap2.transform, this.boneMap3.transform);
			this.boneMap2.SetPlane(solver, this.boneMap2.transform, this.boneMap3.transform, this.boneMap1.transform);
			if (this.parentBone != null)
			{
				this.boneMapParent.SetLocalSwingAxis(this.boneMap1);
			}
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x000162E8 File Offset: 0x000144E8
		public void ReadPose()
		{
			this.boneMap1.UpdatePlane(this.updatePlaneRotations, true);
			this.boneMap2.UpdatePlane(this.updatePlaneRotations, false);
			this.weight = Mathf.Clamp(this.weight, 0f, 1f);
			this.boneMap3.MaintainRotation();
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x00016340 File Offset: 0x00014540
		public void WritePose(IKSolverFullBody solver, bool fullBody)
		{
			if (this.weight <= 0f)
			{
				return;
			}
			if (fullBody)
			{
				if (this.parentBone != null)
				{
					this.boneMapParent.Swing(solver.GetNode(this.boneMap1.chainIndex, this.boneMap1.nodeIndex).solverPosition, this.weight);
				}
				this.boneMap1.FixToNode(solver, this.weight, null);
			}
			this.boneMap1.RotateToPlane(solver, this.weight);
			this.boneMap2.RotateToPlane(solver, this.weight);
			this.boneMap3.RotateToMaintain(this.maintainRotationWeight * this.weight * solver.IKPositionWeight);
			this.boneMap3.RotateToEffector(solver, this.weight);
		}

		// Token: 0x040008F3 RID: 2291
		public Transform parentBone;

		// Token: 0x040008F4 RID: 2292
		public Transform bone1;

		// Token: 0x040008F5 RID: 2293
		public Transform bone2;

		// Token: 0x040008F6 RID: 2294
		public Transform bone3;

		// Token: 0x040008F7 RID: 2295
		[Range(0f, 1f)]
		public float maintainRotationWeight;

		// Token: 0x040008F8 RID: 2296
		[Range(0f, 1f)]
		public float weight = 1f;

		// Token: 0x040008F9 RID: 2297
		[NonSerialized]
		public bool updatePlaneRotations = true;

		// Token: 0x040008FA RID: 2298
		private IKMapping.BoneMap boneMapParent = new IKMapping.BoneMap();

		// Token: 0x040008FB RID: 2299
		private IKMapping.BoneMap boneMap1 = new IKMapping.BoneMap();

		// Token: 0x040008FC RID: 2300
		private IKMapping.BoneMap boneMap2 = new IKMapping.BoneMap();

		// Token: 0x040008FD RID: 2301
		private IKMapping.BoneMap boneMap3 = new IKMapping.BoneMap();

		// Token: 0x02000272 RID: 626
		[Serializable]
		public enum BoneMapType
		{
			// Token: 0x04000BFC RID: 3068
			Parent,
			// Token: 0x04000BFD RID: 3069
			Bone1,
			// Token: 0x04000BFE RID: 3070
			Bone2,
			// Token: 0x04000BFF RID: 3071
			Bone3
		}
	}
}
