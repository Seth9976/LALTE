using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001A4 RID: 420
	[HelpURL("http://www.root-motion.com/finalikdox/html/page4.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/Biped IK")]
	public class BipedIK : SolverManager
	{
		// Token: 0x06000B53 RID: 2899 RVA: 0x0000DE05 File Offset: 0x0000C005
		[ContextMenu("User Manual")]
		private void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page4.html");
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x0000DE11 File Offset: 0x0000C011
		[ContextMenu("Scrpt Reference")]
		private void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_biped_i_k.html");
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x0000DE1D File Offset: 0x0000C01D
		[ContextMenu("Support Group")]
		private void SupportGroup()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x0000DE29 File Offset: 0x0000C029
		[ContextMenu("Asset Store Thread")]
		private void ASThread()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x0000DE35 File Offset: 0x0000C035
		public float GetIKPositionWeight(AvatarIKGoal goal)
		{
			return this.GetGoalIK(goal).GetIKPositionWeight();
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x0000DE43 File Offset: 0x0000C043
		public float GetIKRotationWeight(AvatarIKGoal goal)
		{
			return this.GetGoalIK(goal).GetIKRotationWeight();
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x0000DE51 File Offset: 0x0000C051
		public void SetIKPositionWeight(AvatarIKGoal goal, float weight)
		{
			this.GetGoalIK(goal).SetIKPositionWeight(weight);
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0000DE60 File Offset: 0x0000C060
		public void SetIKRotationWeight(AvatarIKGoal goal, float weight)
		{
			this.GetGoalIK(goal).SetIKRotationWeight(weight);
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x0000DE6F File Offset: 0x0000C06F
		public void SetIKPosition(AvatarIKGoal goal, Vector3 IKPosition)
		{
			this.GetGoalIK(goal).SetIKPosition(IKPosition);
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0000DE7E File Offset: 0x0000C07E
		public void SetIKRotation(AvatarIKGoal goal, Quaternion IKRotation)
		{
			this.GetGoalIK(goal).SetIKRotation(IKRotation);
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x0000DE8D File Offset: 0x0000C08D
		public Vector3 GetIKPosition(AvatarIKGoal goal)
		{
			return this.GetGoalIK(goal).GetIKPosition();
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x0000DE9B File Offset: 0x0000C09B
		public Quaternion GetIKRotation(AvatarIKGoal goal)
		{
			return this.GetGoalIK(goal).GetIKRotation();
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x0000DEA9 File Offset: 0x0000C0A9
		public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight, float clampWeight, float clampWeightHead, float clampWeightEyes)
		{
			this.solvers.lookAt.SetLookAtWeight(weight, bodyWeight, headWeight, eyesWeight, clampWeight, clampWeightHead, clampWeightEyes);
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x0000DEC6 File Offset: 0x0000C0C6
		public void SetLookAtPosition(Vector3 lookAtPosition)
		{
			this.solvers.lookAt.SetIKPosition(lookAtPosition);
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x0000DED9 File Offset: 0x0000C0D9
		public void SetSpinePosition(Vector3 spinePosition)
		{
			this.solvers.spine.SetIKPosition(spinePosition);
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x0000DEEC File Offset: 0x0000C0EC
		public void SetSpineWeight(float weight)
		{
			this.solvers.spine.SetIKPositionWeight(weight);
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x0000DF00 File Offset: 0x0000C100
		public IKSolverLimb GetGoalIK(AvatarIKGoal goal)
		{
			switch (goal)
			{
			case AvatarIKGoal.LeftFoot:
				return this.solvers.leftFoot;
			case AvatarIKGoal.RightFoot:
				return this.solvers.rightFoot;
			case AvatarIKGoal.LeftHand:
				return this.solvers.leftHand;
			case AvatarIKGoal.RightHand:
				return this.solvers.rightHand;
			default:
				return null;
			}
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x0000DF56 File Offset: 0x0000C156
		public void InitiateBipedIK()
		{
			this.InitiateSolver();
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x0000DF5E File Offset: 0x0000C15E
		public void UpdateBipedIK()
		{
			this.UpdateSolver();
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x0000DF68 File Offset: 0x0000C168
		public void SetToDefaults()
		{
			foreach (IKSolverLimb iksolverLimb in this.solvers.limbs)
			{
				iksolverLimb.SetIKPositionWeight(0f);
				iksolverLimb.SetIKRotationWeight(0f);
				iksolverLimb.bendModifier = IKSolverLimb.BendModifier.Animation;
				iksolverLimb.bendModifierWeight = 1f;
			}
			this.solvers.leftHand.maintainRotationWeight = 0f;
			this.solvers.rightHand.maintainRotationWeight = 0f;
			this.solvers.spine.SetIKPositionWeight(0f);
			this.solvers.spine.tolerance = 0f;
			this.solvers.spine.maxIterations = 2;
			this.solvers.spine.useRotationLimits = false;
			this.solvers.aim.SetIKPositionWeight(0f);
			this.solvers.aim.tolerance = 0f;
			this.solvers.aim.maxIterations = 2;
			this.SetLookAtWeight(0f, 0.5f, 1f, 1f, 0.5f, 0.7f, 0.5f);
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x0000E094 File Offset: 0x0000C294
		protected override void FixTransforms()
		{
			this.solvers.lookAt.FixTransforms();
			for (int i = 0; i < this.solvers.limbs.Length; i++)
			{
				this.solvers.limbs[i].FixTransforms();
			}
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x0000E0DC File Offset: 0x0000C2DC
		protected override void InitiateSolver()
		{
			string text = "";
			if (BipedReferences.SetupError(this.references, ref text))
			{
				Warning.Log(text, this.references.root, false);
				return;
			}
			this.solvers.AssignReferences(this.references);
			if (this.solvers.spine.bones.Length > 1)
			{
				this.solvers.spine.Initiate(base.transform);
			}
			this.solvers.lookAt.Initiate(base.transform);
			this.solvers.aim.Initiate(base.transform);
			IKSolverLimb[] limbs = this.solvers.limbs;
			for (int i = 0; i < limbs.Length; i++)
			{
				limbs[i].Initiate(base.transform);
			}
			this.solvers.pelvis.Initiate(this.references.pelvis);
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0000E1BC File Offset: 0x0000C3BC
		protected override void UpdateSolver()
		{
			for (int i = 0; i < this.solvers.limbs.Length; i++)
			{
				this.solvers.limbs[i].MaintainBend();
				this.solvers.limbs[i].MaintainRotation();
			}
			this.solvers.pelvis.Update();
			if (this.solvers.spine.bones.Length > 1)
			{
				this.solvers.spine.Update();
			}
			this.solvers.aim.Update();
			this.solvers.lookAt.Update();
			for (int j = 0; j < this.solvers.limbs.Length; j++)
			{
				this.solvers.limbs[j].Update();
			}
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x0000E284 File Offset: 0x0000C484
		public void LogWarning(string message)
		{
			Warning.Log(message, base.transform, false);
		}

		// Token: 0x040007CD RID: 1997
		public BipedReferences references = new BipedReferences();

		// Token: 0x040007CE RID: 1998
		public BipedIKSolvers solvers = new BipedIKSolvers();
	}
}
