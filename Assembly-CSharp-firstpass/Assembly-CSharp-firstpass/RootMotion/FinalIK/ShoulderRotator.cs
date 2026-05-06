using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001FA RID: 506
	public class ShoulderRotator : MonoBehaviour
	{
		// Token: 0x06000F04 RID: 3844 RVA: 0x00025E24 File Offset: 0x00024024
		private void Start()
		{
			this.ik = base.GetComponent<FullBodyBipedIK>();
			IKSolverFullBodyBiped solver = this.ik.solver;
			solver.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPostUpdate, new IKSolver.UpdateDelegate(this.RotateShoulders));
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x00025E60 File Offset: 0x00024060
		private void RotateShoulders()
		{
			if (this.ik == null)
			{
				return;
			}
			if (this.ik.solver.IKPositionWeight <= 0f)
			{
				return;
			}
			if (this.skip)
			{
				this.skip = false;
				return;
			}
			this.RotateShoulder(FullBodyBipedChain.LeftArm, this.weight, this.offset);
			this.RotateShoulder(FullBodyBipedChain.RightArm, this.weight, this.offset);
			this.skip = true;
			this.ik.solver.Update();
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x00025EE4 File Offset: 0x000240E4
		private void RotateShoulder(FullBodyBipedChain chain, float weight, float offset)
		{
			Quaternion quaternion = Quaternion.FromToRotation(this.GetParentBoneMap(chain).swingDirection, this.ik.solver.GetEndEffector(chain).position - this.GetParentBoneMap(chain).transform.position);
			Vector3 vector = this.ik.solver.GetEndEffector(chain).position - this.ik.solver.GetLimbMapping(chain).bone1.position;
			float num = this.ik.solver.GetChain(chain).nodes[0].length + this.ik.solver.GetChain(chain).nodes[1].length;
			float num2 = vector.magnitude / num - 1f + offset;
			num2 = Mathf.Clamp(num2 * weight, 0f, 1f);
			Quaternion quaternion2 = Quaternion.Lerp(Quaternion.identity, quaternion, num2 * this.ik.solver.GetEndEffector(chain).positionWeight * this.ik.solver.IKPositionWeight);
			this.ik.solver.GetLimbMapping(chain).parentBone.rotation = quaternion2 * this.ik.solver.GetLimbMapping(chain).parentBone.rotation;
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x0002603A File Offset: 0x0002423A
		private IKMapping.BoneMap GetParentBoneMap(FullBodyBipedChain chain)
		{
			return this.ik.solver.GetLimbMapping(chain).GetBoneMap(IKMappingLimb.BoneMapType.Parent);
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x00026053 File Offset: 0x00024253
		private void OnDestroy()
		{
			if (this.ik != null)
			{
				IKSolverFullBodyBiped solver = this.ik.solver;
				solver.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(solver.OnPostUpdate, new IKSolver.UpdateDelegate(this.RotateShoulders));
			}
		}

		// Token: 0x04000AAC RID: 2732
		[Tooltip("Weight of shoulder rotation")]
		public float weight = 1.5f;

		// Token: 0x04000AAD RID: 2733
		[Tooltip("The greater the offset, the sooner the shoulder will start rotating")]
		public float offset = 0.2f;

		// Token: 0x04000AAE RID: 2734
		private FullBodyBipedIK ik;

		// Token: 0x04000AAF RID: 2735
		private bool skip;
	}
}
