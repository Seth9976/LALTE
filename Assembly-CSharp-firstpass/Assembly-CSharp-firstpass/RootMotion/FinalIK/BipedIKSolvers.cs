using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001A5 RID: 421
	[Serializable]
	public class BipedIKSolvers
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000B6C RID: 2924 RVA: 0x0000E2B4 File Offset: 0x0000C4B4
		public IKSolverLimb[] limbs
		{
			get
			{
				if (this._limbs == null || (this._limbs != null && this._limbs.Length != 4))
				{
					this._limbs = new IKSolverLimb[] { this.leftFoot, this.rightFoot, this.leftHand, this.rightHand };
				}
				return this._limbs;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000B6D RID: 2925 RVA: 0x0000E314 File Offset: 0x0000C514
		public IKSolver[] ikSolvers
		{
			get
			{
				if (this._ikSolvers == null || (this._ikSolvers != null && this._ikSolvers.Length != 7))
				{
					this._ikSolvers = new IKSolver[] { this.leftFoot, this.rightFoot, this.leftHand, this.rightHand, this.spine, this.lookAt, this.aim };
				}
				return this._ikSolvers;
			}
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x0000E390 File Offset: 0x0000C590
		public void AssignReferences(BipedReferences references)
		{
			this.leftHand.SetChain(references.leftUpperArm, references.leftForearm, references.leftHand, references.root);
			this.rightHand.SetChain(references.rightUpperArm, references.rightForearm, references.rightHand, references.root);
			this.leftFoot.SetChain(references.leftThigh, references.leftCalf, references.leftFoot, references.root);
			this.rightFoot.SetChain(references.rightThigh, references.rightCalf, references.rightFoot, references.root);
			this.spine.SetChain(references.spine, references.root);
			this.lookAt.SetChain(references.spine, references.head, references.eyes, references.root);
			this.aim.SetChain(references.spine, references.root);
			this.leftFoot.goal = AvatarIKGoal.LeftFoot;
			this.rightFoot.goal = AvatarIKGoal.RightFoot;
			this.leftHand.goal = AvatarIKGoal.LeftHand;
			this.rightHand.goal = AvatarIKGoal.RightHand;
		}

		// Token: 0x040007CF RID: 1999
		public IKSolverLimb leftFoot = new IKSolverLimb(AvatarIKGoal.LeftFoot);

		// Token: 0x040007D0 RID: 2000
		public IKSolverLimb rightFoot = new IKSolverLimb(AvatarIKGoal.RightFoot);

		// Token: 0x040007D1 RID: 2001
		public IKSolverLimb leftHand = new IKSolverLimb(AvatarIKGoal.LeftHand);

		// Token: 0x040007D2 RID: 2002
		public IKSolverLimb rightHand = new IKSolverLimb(AvatarIKGoal.RightHand);

		// Token: 0x040007D3 RID: 2003
		public IKSolverFABRIK spine = new IKSolverFABRIK();

		// Token: 0x040007D4 RID: 2004
		public IKSolverLookAt lookAt = new IKSolverLookAt();

		// Token: 0x040007D5 RID: 2005
		public IKSolverAim aim = new IKSolverAim();

		// Token: 0x040007D6 RID: 2006
		public Constraints pelvis = new Constraints();

		// Token: 0x040007D7 RID: 2007
		private IKSolverLimb[] _limbs;

		// Token: 0x040007D8 RID: 2008
		private IKSolver[] _ikSolvers;
	}
}
