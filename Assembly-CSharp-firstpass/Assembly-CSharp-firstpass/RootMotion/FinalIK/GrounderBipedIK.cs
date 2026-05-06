using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001AF RID: 431
	[HelpURL("http://www.root-motion.com/finalikdox/html/page9.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Grounder/Grounder Biped")]
	public class GrounderBipedIK : Grounder
	{
		// Token: 0x06000BA9 RID: 2985 RVA: 0x0000F3AF File Offset: 0x0000D5AF
		[ContextMenu("User Manual")]
		protected override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page9.html");
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x0000F3BB File Offset: 0x0000D5BB
		[ContextMenu("Scrpt Reference")]
		protected override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_grounder_biped_i_k.html");
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x0000F3C7 File Offset: 0x0000D5C7
		public override void ResetPosition()
		{
			this.solver.Reset();
			this.spineOffset = Vector3.zero;
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x0000F3E0 File Offset: 0x0000D5E0
		private bool IsReadyToInitiate()
		{
			return !(this.ik == null) && this.ik.solvers.leftFoot.initiated && this.ik.solvers.rightFoot.initiated;
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x0000F430 File Offset: 0x0000D630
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

		// Token: 0x06000BAE RID: 2990 RVA: 0x0000F480 File Offset: 0x0000D680
		private void Initiate()
		{
			this.feet = new Transform[2];
			this.footRotations = new Quaternion[2];
			this.feet[0] = this.ik.references.leftFoot;
			this.feet[1] = this.ik.references.rightFoot;
			this.footRotations[0] = Quaternion.identity;
			this.footRotations[1] = Quaternion.identity;
			IKSolverFABRIK spine = this.ik.solvers.spine;
			spine.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(spine.OnPreUpdate, new IKSolver.UpdateDelegate(this.OnSolverUpdate));
			IKSolverLimb rightFoot = this.ik.solvers.rightFoot;
			rightFoot.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(rightFoot.OnPostUpdate, new IKSolver.UpdateDelegate(this.OnPostSolverUpdate));
			this.animatedPelvisLocalPosition = this.ik.references.pelvis.localPosition;
			this.solver.Initiate(this.ik.references.root, this.feet);
			base.initiated = true;
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0000F59C File Offset: 0x0000D79C
		private void OnDisable()
		{
			if (!base.initiated)
			{
				return;
			}
			this.ik.solvers.leftFoot.IKPositionWeight = 0f;
			this.ik.solvers.rightFoot.IKPositionWeight = 0f;
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x0000F5DC File Offset: 0x0000D7DC
		private void OnSolverUpdate()
		{
			if (!base.enabled)
			{
				return;
			}
			if (this.weight <= 0f)
			{
				if (this.lastWeight <= 0f)
				{
					return;
				}
				this.OnDisable();
			}
			this.lastWeight = this.weight;
			if (this.OnPreGrounder != null)
			{
				this.OnPreGrounder();
			}
			if (this.ik.references.pelvis.localPosition != this.solvedPelvisLocalPosition)
			{
				this.animatedPelvisLocalPosition = this.ik.references.pelvis.localPosition;
			}
			else
			{
				this.ik.references.pelvis.localPosition = this.animatedPelvisLocalPosition;
			}
			this.solver.Update();
			this.ik.references.pelvis.position += this.solver.pelvis.IKOffset * this.weight;
			this.SetLegIK(this.ik.solvers.leftFoot, 0);
			this.SetLegIK(this.ik.solvers.rightFoot, 1);
			if (this.spineBend != 0f && this.ik.references.spine.Length != 0)
			{
				this.spineSpeed = Mathf.Clamp(this.spineSpeed, 0f, this.spineSpeed);
				Vector3 vector = base.GetSpineOffsetTarget() * this.weight;
				this.spineOffset = Vector3.Lerp(this.spineOffset, vector * this.spineBend, Time.deltaTime * this.spineSpeed);
				Quaternion rotation = this.ik.references.leftUpperArm.rotation;
				Quaternion rotation2 = this.ik.references.rightUpperArm.rotation;
				Vector3 up = this.solver.up;
				Quaternion quaternion = Quaternion.FromToRotation(up, up + this.spineOffset);
				this.ik.references.spine[0].rotation = quaternion * this.ik.references.spine[0].rotation;
				this.ik.references.leftUpperArm.rotation = rotation;
				this.ik.references.rightUpperArm.rotation = rotation2;
			}
			if (this.OnPostGrounder != null)
			{
				this.OnPostGrounder();
			}
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x0000F839 File Offset: 0x0000DA39
		private void SetLegIK(IKSolverLimb limb, int index)
		{
			this.footRotations[index] = this.feet[index].rotation;
			limb.IKPosition = this.solver.legs[index].IKPosition;
			limb.IKPositionWeight = this.weight;
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x0000F878 File Offset: 0x0000DA78
		private void OnPostSolverUpdate()
		{
			if (this.weight <= 0f)
			{
				return;
			}
			if (!base.enabled)
			{
				return;
			}
			for (int i = 0; i < this.feet.Length; i++)
			{
				this.feet[i].rotation = Quaternion.Slerp(Quaternion.identity, this.solver.legs[i].rotationOffset, this.weight) * this.footRotations[i];
			}
			this.solvedPelvisLocalPosition = this.ik.references.pelvis.localPosition;
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0000F90C File Offset: 0x0000DB0C
		private void OnDestroy()
		{
			if (base.initiated && this.ik != null)
			{
				IKSolverFABRIK spine = this.ik.solvers.spine;
				spine.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(spine.OnPreUpdate, new IKSolver.UpdateDelegate(this.OnSolverUpdate));
				IKSolverLimb rightFoot = this.ik.solvers.rightFoot;
				rightFoot.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(rightFoot.OnPostUpdate, new IKSolver.UpdateDelegate(this.OnPostSolverUpdate));
			}
		}

		// Token: 0x04000808 RID: 2056
		[Tooltip("The BipedIK componet.")]
		public BipedIK ik;

		// Token: 0x04000809 RID: 2057
		[Tooltip("The amount of spine bending towards upward slopes.")]
		public float spineBend = 7f;

		// Token: 0x0400080A RID: 2058
		[Tooltip("The interpolation speed of spine bending.")]
		public float spineSpeed = 3f;

		// Token: 0x0400080B RID: 2059
		private Transform[] feet = new Transform[2];

		// Token: 0x0400080C RID: 2060
		private Quaternion[] footRotations = new Quaternion[2];

		// Token: 0x0400080D RID: 2061
		private Vector3 animatedPelvisLocalPosition;

		// Token: 0x0400080E RID: 2062
		private Vector3 solvedPelvisLocalPosition;

		// Token: 0x0400080F RID: 2063
		private Vector3 spineOffset;

		// Token: 0x04000810 RID: 2064
		private float lastWeight;
	}
}
