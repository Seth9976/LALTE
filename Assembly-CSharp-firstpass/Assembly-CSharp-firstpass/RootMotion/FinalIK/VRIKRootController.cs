using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001FD RID: 509
	public class VRIKRootController : MonoBehaviour
	{
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000F13 RID: 3859 RVA: 0x000271F8 File Offset: 0x000253F8
		// (set) Token: 0x06000F14 RID: 3860 RVA: 0x00027200 File Offset: 0x00025400
		public Vector3 pelvisTargetRight { get; private set; }

		// Token: 0x06000F15 RID: 3861 RVA: 0x00027209 File Offset: 0x00025409
		private void Awake()
		{
			this.ik = base.GetComponent<VRIK>();
			IKSolverVR solver = this.ik.solver;
			solver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPreUpdate, new IKSolver.UpdateDelegate(this.OnPreUpdate));
			this.Calibrate();
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x0002724C File Offset: 0x0002544C
		public void Calibrate()
		{
			if (this.ik == null)
			{
				Debug.LogError("No VRIK found on VRIKRootController's GameObject.", base.transform);
				return;
			}
			this.pelvisTarget = this.ik.solver.spine.pelvisTarget;
			this.leftFootTarget = this.ik.solver.leftLeg.target;
			this.rightFootTarget = this.ik.solver.rightLeg.target;
			if (this.pelvisTarget != null)
			{
				this.pelvisTargetRight = Quaternion.Inverse(this.pelvisTarget.rotation) * this.ik.references.root.right;
			}
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x00027308 File Offset: 0x00025508
		public void Calibrate(VRIKCalibrator.CalibrationData data)
		{
			if (this.ik == null)
			{
				Debug.LogError("No VRIK found on VRIKRootController's GameObject.", base.transform);
				return;
			}
			this.pelvisTarget = this.ik.solver.spine.pelvisTarget;
			this.leftFootTarget = this.ik.solver.leftLeg.target;
			this.rightFootTarget = this.ik.solver.rightLeg.target;
			if (this.pelvisTarget != null)
			{
				this.pelvisTargetRight = data.pelvisTargetRight;
			}
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x000273A0 File Offset: 0x000255A0
		private void OnPreUpdate()
		{
			if (!base.enabled)
			{
				return;
			}
			if (this.pelvisTarget != null)
			{
				this.ik.references.root.position = new Vector3(this.pelvisTarget.position.x, this.ik.references.root.position.y, this.pelvisTarget.position.z);
				Vector3 vector = Vector3.Cross(this.pelvisTarget.rotation * this.pelvisTargetRight, this.ik.references.root.up);
				vector.y = 0f;
				this.ik.references.root.rotation = Quaternion.LookRotation(vector);
				this.ik.references.pelvis.position = Vector3.Lerp(this.ik.references.pelvis.position, this.pelvisTarget.position, this.ik.solver.spine.pelvisPositionWeight);
				this.ik.references.pelvis.rotation = Quaternion.Slerp(this.ik.references.pelvis.rotation, this.pelvisTarget.rotation, this.ik.solver.spine.pelvisRotationWeight);
				return;
			}
			if (this.leftFootTarget != null && this.rightFootTarget != null)
			{
				this.ik.references.root.position = Vector3.Lerp(this.leftFootTarget.position, this.rightFootTarget.position, 0.5f);
			}
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x00027563 File Offset: 0x00025763
		private void OnDestroy()
		{
			if (this.ik != null)
			{
				IKSolverVR solver = this.ik.solver;
				solver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(solver.OnPreUpdate, new IKSolver.UpdateDelegate(this.OnPreUpdate));
			}
		}

		// Token: 0x04000AB5 RID: 2741
		private Transform pelvisTarget;

		// Token: 0x04000AB6 RID: 2742
		private Transform leftFootTarget;

		// Token: 0x04000AB7 RID: 2743
		private Transform rightFootTarget;

		// Token: 0x04000AB8 RID: 2744
		private VRIK ik;
	}
}
