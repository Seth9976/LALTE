using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001C9 RID: 457
	[Serializable]
	public class IKMappingBone : IKMapping
	{
		// Token: 0x06000CAD RID: 3245 RVA: 0x00015E30 File Offset: 0x00014030
		public override bool IsValid(IKSolver solver, ref string message)
		{
			if (!base.IsValid(solver, ref message))
			{
				return false;
			}
			if (this.bone == null)
			{
				message = "IKMappingBone's bone is null.";
				return false;
			}
			return true;
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x00015E56 File Offset: 0x00014056
		public IKMappingBone()
		{
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x00015E74 File Offset: 0x00014074
		public IKMappingBone(Transform bone)
		{
			this.bone = bone;
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x00015E99 File Offset: 0x00014099
		public void StoreDefaultLocalState()
		{
			this.boneMap.StoreDefaultLocalState();
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x00015EA6 File Offset: 0x000140A6
		public void FixTransforms()
		{
			this.boneMap.FixTransform(false);
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x00015EB4 File Offset: 0x000140B4
		public override void Initiate(IKSolverFullBody solver)
		{
			if (this.boneMap == null)
			{
				this.boneMap = new IKMapping.BoneMap();
			}
			this.boneMap.Initiate(this.bone, solver);
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x00015EDB File Offset: 0x000140DB
		public void ReadPose()
		{
			this.boneMap.MaintainRotation();
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x00015EE8 File Offset: 0x000140E8
		public void WritePose(float solverWeight)
		{
			this.boneMap.RotateToMaintain(solverWeight * this.maintainRotationWeight);
		}

		// Token: 0x040008F0 RID: 2288
		public Transform bone;

		// Token: 0x040008F1 RID: 2289
		[Range(0f, 1f)]
		public float maintainRotationWeight = 1f;

		// Token: 0x040008F2 RID: 2290
		private IKMapping.BoneMap boneMap = new IKMapping.BoneMap();
	}
}
