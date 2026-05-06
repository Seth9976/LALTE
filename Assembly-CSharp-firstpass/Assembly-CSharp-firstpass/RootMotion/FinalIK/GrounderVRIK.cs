using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001B3 RID: 435
	[HelpURL("https://www.youtube.com/watch?v=9MiZiaJorws&index=6&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Grounder/Grounder VRIK")]
	public class GrounderVRIK : Grounder
	{
		// Token: 0x06000BE1 RID: 3041 RVA: 0x000112B6 File Offset: 0x0000F4B6
		[ContextMenu("TUTORIAL VIDEO")]
		private void OpenTutorial()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=9MiZiaJorws&index=6&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6");
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x000112C2 File Offset: 0x0000F4C2
		[ContextMenu("User Manual")]
		protected override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page9.html");
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x000112CE File Offset: 0x0000F4CE
		[ContextMenu("Scrpt Reference")]
		protected override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_grounder_v_r_i_k.html");
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x000112DA File Offset: 0x0000F4DA
		public override void ResetPosition()
		{
			this.solver.Reset();
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x000112E7 File Offset: 0x0000F4E7
		private bool IsReadyToInitiate()
		{
			return !(this.ik == null) && this.ik.solver.initiated;
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x00011310 File Offset: 0x0000F510
		private void Update()
		{
			this.weight = Mathf.Clamp(this.weight, 0f, 1f);
			if (this.weight <= 0f)
			{
				return;
			}
			if (base.initiated)
			{
				return;
			}
			if (!this.IsReadyToInitiate())
			{
				return;
			}
			this.Initiate();
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x00011360 File Offset: 0x0000F560
		private void Initiate()
		{
			this.feet = new Transform[2];
			this.feet[0] = this.ik.references.leftFoot;
			this.feet[1] = this.ik.references.rightFoot;
			IKSolverVR solver = this.ik.solver;
			solver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPreUpdate, new IKSolver.UpdateDelegate(this.OnSolverUpdate));
			IKSolverVR solver2 = this.ik.solver;
			solver2.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver2.OnPostUpdate, new IKSolver.UpdateDelegate(this.OnPostSolverUpdate));
			this.solver.Initiate(this.ik.references.root, this.feet);
			base.initiated = true;
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x0001142C File Offset: 0x0000F62C
		private void OnSolverUpdate()
		{
			if (!base.enabled)
			{
				return;
			}
			if (this.weight <= 0f)
			{
				return;
			}
			if (this.OnPreGrounder != null)
			{
				this.OnPreGrounder();
			}
			this.solver.Update();
			this.ik.references.pelvis.position += this.solver.pelvis.IKOffset * this.weight;
			this.ik.solver.AddPositionOffset(IKSolverVR.PositionOffset.LeftFoot, (this.solver.legs[0].IKPosition - this.ik.references.leftFoot.position) * this.weight);
			this.ik.solver.AddPositionOffset(IKSolverVR.PositionOffset.RightFoot, (this.solver.legs[1].IKPosition - this.ik.references.rightFoot.position) * this.weight);
			if (this.OnPostGrounder != null)
			{
				this.OnPostGrounder();
			}
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x0001154C File Offset: 0x0000F74C
		private void SetLegIK(IKSolverVR.PositionOffset positionOffset, Transform bone, Grounding.Leg leg)
		{
			this.ik.solver.AddPositionOffset(positionOffset, (leg.IKPosition - bone.position) * this.weight);
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x0001157C File Offset: 0x0000F77C
		private void OnPostSolverUpdate()
		{
			this.ik.references.leftFoot.rotation = Quaternion.Slerp(Quaternion.identity, this.solver.legs[0].rotationOffset, this.weight) * this.ik.references.leftFoot.rotation;
			this.ik.references.rightFoot.rotation = Quaternion.Slerp(Quaternion.identity, this.solver.legs[1].rotationOffset, this.weight) * this.ik.references.rightFoot.rotation;
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x0001162C File Offset: 0x0000F82C
		private void OnDrawGizmosSelected()
		{
			if (this.ik == null)
			{
				this.ik = base.GetComponent<VRIK>();
			}
			if (this.ik == null)
			{
				this.ik = base.GetComponentInParent<VRIK>();
			}
			if (this.ik == null)
			{
				this.ik = base.GetComponentInChildren<VRIK>();
			}
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x00011688 File Offset: 0x0000F888
		private void OnDestroy()
		{
			if (base.initiated && this.ik != null)
			{
				IKSolverVR solver = this.ik.solver;
				solver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(solver.OnPreUpdate, new IKSolver.UpdateDelegate(this.OnSolverUpdate));
				IKSolverVR solver2 = this.ik.solver;
				solver2.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(solver2.OnPostUpdate, new IKSolver.UpdateDelegate(this.OnPostSolverUpdate));
			}
		}

		// Token: 0x04000843 RID: 2115
		[Tooltip("Reference to the VRIK componet.")]
		public VRIK ik;

		// Token: 0x04000844 RID: 2116
		private Transform[] feet = new Transform[2];
	}
}
