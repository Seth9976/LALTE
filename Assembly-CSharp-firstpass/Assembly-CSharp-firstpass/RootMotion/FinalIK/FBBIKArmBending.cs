using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001C3 RID: 451
	public class FBBIKArmBending : MonoBehaviour
	{
		// Token: 0x06000C67 RID: 3175 RVA: 0x00012818 File Offset: 0x00010A18
		private void LateUpdate()
		{
			if (this.ik == null)
			{
				return;
			}
			if (!this.initiated)
			{
				IKSolverFullBodyBiped solver = this.ik.solver;
				solver.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPostUpdate, new IKSolver.UpdateDelegate(this.OnPostFBBIK));
				this.initiated = true;
			}
			if (this.ik.solver.leftHandEffector.target != null)
			{
				Vector3 left = Vector3.left;
				this.ik.solver.leftArmChain.bendConstraint.direction = this.ik.solver.leftHandEffector.target.rotation * left + this.ik.solver.leftHandEffector.target.rotation * this.bendDirectionOffsetLeft + this.ik.transform.rotation * this.characterSpaceBendOffsetLeft;
				this.ik.solver.leftArmChain.bendConstraint.weight = 1f;
			}
			if (this.ik.solver.rightHandEffector.target != null)
			{
				Vector3 right = Vector3.right;
				this.ik.solver.rightArmChain.bendConstraint.direction = this.ik.solver.rightHandEffector.target.rotation * right + this.ik.solver.rightHandEffector.target.rotation * this.bendDirectionOffsetRight + this.ik.transform.rotation * this.characterSpaceBendOffsetRight;
				this.ik.solver.rightArmChain.bendConstraint.weight = 1f;
			}
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x00012A04 File Offset: 0x00010C04
		private void OnPostFBBIK()
		{
			if (this.ik == null)
			{
				return;
			}
			if (this.ik.solver.leftHandEffector.target != null)
			{
				this.ik.references.leftHand.rotation = this.ik.solver.leftHandEffector.target.rotation;
			}
			if (this.ik.solver.rightHandEffector.target != null)
			{
				this.ik.references.rightHand.rotation = this.ik.solver.rightHandEffector.target.rotation;
			}
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x00012AB8 File Offset: 0x00010CB8
		private void OnDestroy()
		{
			if (this.ik != null)
			{
				IKSolverFullBodyBiped solver = this.ik.solver;
				solver.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(solver.OnPostUpdate, new IKSolver.UpdateDelegate(this.OnPostFBBIK));
			}
		}

		// Token: 0x04000871 RID: 2161
		public FullBodyBipedIK ik;

		// Token: 0x04000872 RID: 2162
		public Vector3 bendDirectionOffsetLeft;

		// Token: 0x04000873 RID: 2163
		public Vector3 bendDirectionOffsetRight;

		// Token: 0x04000874 RID: 2164
		public Vector3 characterSpaceBendOffsetLeft;

		// Token: 0x04000875 RID: 2165
		public Vector3 characterSpaceBendOffsetRight;

		// Token: 0x04000876 RID: 2166
		private Quaternion leftHandTargetRotation;

		// Token: 0x04000877 RID: 2167
		private Quaternion rightHandTargetRotation;

		// Token: 0x04000878 RID: 2168
		private bool initiated;
	}
}
