using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001B0 RID: 432
	[HelpURL("https://www.youtube.com/watch?v=9MiZiaJorws&index=6&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Grounder/Grounder Full Body Biped")]
	public class GrounderFBBIK : Grounder
	{
		// Token: 0x06000BB5 RID: 2997 RVA: 0x0000F9C7 File Offset: 0x0000DBC7
		[ContextMenu("TUTORIAL VIDEO")]
		private void OpenTutorial()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=9MiZiaJorws&index=6&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6");
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x0000F9D3 File Offset: 0x0000DBD3
		[ContextMenu("User Manual")]
		protected override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page9.html");
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x0000F9DF File Offset: 0x0000DBDF
		[ContextMenu("Scrpt Reference")]
		protected override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_grounder_f_b_b_i_k.html");
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x0000F9EB File Offset: 0x0000DBEB
		public override void ResetPosition()
		{
			this.solver.Reset();
			this.spineOffset = Vector3.zero;
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x0000FA03 File Offset: 0x0000DC03
		private bool IsReadyToInitiate()
		{
			return !(this.ik == null) && this.ik.solver.initiated;
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x0000FA2C File Offset: 0x0000DC2C
		private void Update()
		{
			this.firstSolve = true;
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

		// Token: 0x06000BBB RID: 3003 RVA: 0x0000FA81 File Offset: 0x0000DC81
		private void FixedUpdate()
		{
			this.firstSolve = true;
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x0000FA8A File Offset: 0x0000DC8A
		private void LateUpdate()
		{
			this.firstSolve = true;
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x0000FA94 File Offset: 0x0000DC94
		private void Initiate()
		{
			this.ik.solver.leftLegMapping.maintainRotationWeight = 1f;
			this.ik.solver.rightLegMapping.maintainRotationWeight = 1f;
			this.feet = new Transform[2];
			this.feet[0] = this.ik.solver.leftFootEffector.bone;
			this.feet[1] = this.ik.solver.rightFootEffector.bone;
			IKSolverFullBodyBiped solver = this.ik.solver;
			solver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPreUpdate, new IKSolver.UpdateDelegate(this.OnSolverUpdate));
			this.solver.Initiate(this.ik.references.root, this.feet);
			base.initiated = true;
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x0000FB70 File Offset: 0x0000DD70
		private void OnSolverUpdate()
		{
			if (!this.firstSolve)
			{
				return;
			}
			this.firstSolve = false;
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
			this.SetLegIK(this.ik.solver.leftFootEffector, this.solver.legs[0]);
			this.SetLegIK(this.ik.solver.rightFootEffector, this.solver.legs[1]);
			if (this.spineBend != 0f)
			{
				this.spineSpeed = Mathf.Clamp(this.spineSpeed, 0f, this.spineSpeed);
				Vector3 vector = base.GetSpineOffsetTarget() * this.weight;
				this.spineOffset = Vector3.Lerp(this.spineOffset, vector * this.spineBend, Time.deltaTime * this.spineSpeed);
				Vector3 vector2 = this.ik.references.root.up * this.spineOffset.magnitude;
				for (int i = 0; i < this.spine.Length; i++)
				{
					this.ik.solver.GetEffector(this.spine[i].effectorType).positionOffset += this.spineOffset * this.spine[i].horizontalWeight + vector2 * this.spine[i].verticalWeight;
				}
			}
			if (this.OnPostGrounder != null)
			{
				this.OnPostGrounder();
			}
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x0000FD54 File Offset: 0x0000DF54
		private void SetLegIK(IKEffector effector, Grounding.Leg leg)
		{
			effector.positionOffset += (leg.IKPosition - effector.bone.position) * this.weight;
			effector.bone.rotation = Quaternion.Slerp(Quaternion.identity, leg.rotationOffset, this.weight) * effector.bone.rotation;
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x0000FDC4 File Offset: 0x0000DFC4
		private void OnDrawGizmosSelected()
		{
			if (this.ik == null)
			{
				this.ik = base.GetComponent<FullBodyBipedIK>();
			}
			if (this.ik == null)
			{
				this.ik = base.GetComponentInParent<FullBodyBipedIK>();
			}
			if (this.ik == null)
			{
				this.ik = base.GetComponentInChildren<FullBodyBipedIK>();
			}
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0000FE20 File Offset: 0x0000E020
		private void OnDestroy()
		{
			if (base.initiated && this.ik != null)
			{
				IKSolverFullBodyBiped solver = this.ik.solver;
				solver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(solver.OnPreUpdate, new IKSolver.UpdateDelegate(this.OnSolverUpdate));
			}
		}

		// Token: 0x04000811 RID: 2065
		[Tooltip("Reference to the FBBIK componet.")]
		public FullBodyBipedIK ik;

		// Token: 0x04000812 RID: 2066
		[Tooltip("The amount of spine bending towards upward slopes.")]
		public float spineBend = 2f;

		// Token: 0x04000813 RID: 2067
		[Tooltip("The interpolation speed of spine bending.")]
		public float spineSpeed = 3f;

		// Token: 0x04000814 RID: 2068
		public GrounderFBBIK.SpineEffector[] spine = new GrounderFBBIK.SpineEffector[0];

		// Token: 0x04000815 RID: 2069
		private Transform[] feet = new Transform[2];

		// Token: 0x04000816 RID: 2070
		private Vector3 spineOffset;

		// Token: 0x04000817 RID: 2071
		private bool firstSolve;

		// Token: 0x02000268 RID: 616
		[Serializable]
		public class SpineEffector
		{
			// Token: 0x06001190 RID: 4496 RVA: 0x00030AC5 File Offset: 0x0002ECC5
			public SpineEffector()
			{
			}

			// Token: 0x06001191 RID: 4497 RVA: 0x00030AD8 File Offset: 0x0002ECD8
			public SpineEffector(FullBodyBipedEffector effectorType, float horizontalWeight, float verticalWeight)
			{
				this.effectorType = effectorType;
				this.horizontalWeight = horizontalWeight;
				this.verticalWeight = verticalWeight;
			}

			// Token: 0x04000B97 RID: 2967
			[Tooltip("The type of the effector.")]
			public FullBodyBipedEffector effectorType;

			// Token: 0x04000B98 RID: 2968
			[Tooltip("The weight of horizontal bend offset towards the slope.")]
			public float horizontalWeight = 1f;

			// Token: 0x04000B99 RID: 2969
			[Tooltip("The vertical bend offset weight.")]
			public float verticalWeight;
		}
	}
}
