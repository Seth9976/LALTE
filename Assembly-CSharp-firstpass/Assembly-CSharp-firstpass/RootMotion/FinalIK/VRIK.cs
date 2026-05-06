using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001C1 RID: 449
	[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/VR IK")]
	public class VRIK : IK
	{
		// Token: 0x06000C58 RID: 3160 RVA: 0x000124C5 File Offset: 0x000106C5
		[ContextMenu("User Manual")]
		protected override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page16.html");
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x000124D1 File Offset: 0x000106D1
		[ContextMenu("Scrpt Reference")]
		protected override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_v_r_i_k.html");
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x000124DD File Offset: 0x000106DD
		[ContextMenu("TUTORIAL VIDEO (STEAMVR SETUP)")]
		private void OpenSetupTutorial()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=6Pfx7lYQiIA&feature=youtu.be");
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x000124E9 File Offset: 0x000106E9
		[ContextMenu("Auto-detect References")]
		public void AutoDetectReferences()
		{
			VRIK.References.AutoDetectReferences(base.transform, out this.references);
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x000124FD File Offset: 0x000106FD
		[ContextMenu("Guess Hand Orientations")]
		public void GuessHandOrientations()
		{
			this.solver.GuessHandOrientations(this.references, false);
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x00012511 File Offset: 0x00010711
		public override IKSolver GetIKSolver()
		{
			return this.solver;
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x00012519 File Offset: 0x00010719
		protected override void InitiateSolver()
		{
			if (this.references.isEmpty)
			{
				this.AutoDetectReferences();
			}
			if (this.references.isFilled)
			{
				this.solver.SetToReferences(this.references);
			}
			base.InitiateSolver();
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x00012554 File Offset: 0x00010754
		protected override void UpdateSolver()
		{
			if (this.references.root != null && this.references.root.localScale == Vector3.zero)
			{
				Debug.LogError("VRIK Root Transform's scale is zero, can not update VRIK. Make sure you have not calibrated the character to a zero scale.", base.transform);
				base.enabled = false;
				return;
			}
			base.UpdateSolver();
		}

		// Token: 0x0400086B RID: 2155
		[ContextMenuItem("Auto-detect References", "AutoDetectReferences")]
		[Tooltip("Bone mapping. Right-click on the component header and select 'Auto-detect References' of fill in manually if not a Humanoid character. Chest, neck, shoulder and toe bones are optional. VRIK also supports legless characters. If you do not wish to use legs, leave all leg references empty.")]
		public VRIK.References references = new VRIK.References();

		// Token: 0x0400086C RID: 2156
		[Tooltip("The VRIK solver.")]
		public IKSolverVR solver = new IKSolverVR();

		// Token: 0x0200026D RID: 621
		[Serializable]
		public class References
		{
			// Token: 0x060011BF RID: 4543 RVA: 0x000317E4 File Offset: 0x0002F9E4
			public Transform[] GetTransforms()
			{
				return new Transform[]
				{
					this.root, this.pelvis, this.spine, this.chest, this.neck, this.head, this.leftShoulder, this.leftUpperArm, this.leftForearm, this.leftHand,
					this.rightShoulder, this.rightUpperArm, this.rightForearm, this.rightHand, this.leftThigh, this.leftCalf, this.leftFoot, this.leftToes, this.rightThigh, this.rightCalf,
					this.rightFoot, this.rightToes
				};
			}

			// Token: 0x1700009A RID: 154
			// (get) Token: 0x060011C0 RID: 4544 RVA: 0x000318CC File Offset: 0x0002FACC
			public bool isFilled
			{
				get
				{
					return !(this.root == null) && !(this.pelvis == null) && !(this.spine == null) && !(this.head == null) && !(this.leftUpperArm == null) && !(this.leftForearm == null) && !(this.leftHand == null) && !(this.rightUpperArm == null) && !(this.rightForearm == null) && !(this.rightHand == null) && ((this.leftThigh == null && this.leftCalf == null && this.leftFoot == null && this.rightThigh == null && this.rightCalf == null && this.rightFoot == null) || (!(this.leftThigh == null) && !(this.leftCalf == null) && !(this.leftFoot == null) && !(this.rightThigh == null) && !(this.rightCalf == null) && !(this.rightFoot == null)));
				}
			}

			// Token: 0x1700009B RID: 155
			// (get) Token: 0x060011C1 RID: 4545 RVA: 0x00031A1C File Offset: 0x0002FC1C
			public bool isEmpty
			{
				get
				{
					return !(this.root != null) && !(this.pelvis != null) && !(this.spine != null) && !(this.chest != null) && !(this.neck != null) && !(this.head != null) && !(this.leftShoulder != null) && !(this.leftUpperArm != null) && !(this.leftForearm != null) && !(this.leftHand != null) && !(this.rightShoulder != null) && !(this.rightUpperArm != null) && !(this.rightForearm != null) && !(this.rightHand != null) && !(this.leftThigh != null) && !(this.leftCalf != null) && !(this.leftFoot != null) && !(this.leftToes != null) && !(this.rightThigh != null) && !(this.rightCalf != null) && !(this.rightFoot != null) && !(this.rightToes != null);
				}
			}

			// Token: 0x060011C2 RID: 4546 RVA: 0x00031B84 File Offset: 0x0002FD84
			public static bool AutoDetectReferences(Transform root, out VRIK.References references)
			{
				references = new VRIK.References();
				Animator componentInChildren = root.GetComponentInChildren<Animator>();
				if (componentInChildren == null || !componentInChildren.isHuman)
				{
					Debug.LogWarning("VRIK needs a Humanoid Animator to auto-detect biped references. Please assign references manually.");
					return false;
				}
				references.root = root;
				references.pelvis = componentInChildren.GetBoneTransform(HumanBodyBones.Hips);
				references.spine = componentInChildren.GetBoneTransform(HumanBodyBones.Spine);
				references.chest = componentInChildren.GetBoneTransform(HumanBodyBones.Chest);
				references.neck = componentInChildren.GetBoneTransform(HumanBodyBones.Neck);
				references.head = componentInChildren.GetBoneTransform(HumanBodyBones.Head);
				references.leftShoulder = componentInChildren.GetBoneTransform(HumanBodyBones.LeftShoulder);
				references.leftUpperArm = componentInChildren.GetBoneTransform(HumanBodyBones.LeftUpperArm);
				references.leftForearm = componentInChildren.GetBoneTransform(HumanBodyBones.LeftLowerArm);
				references.leftHand = componentInChildren.GetBoneTransform(HumanBodyBones.LeftHand);
				references.rightShoulder = componentInChildren.GetBoneTransform(HumanBodyBones.RightShoulder);
				references.rightUpperArm = componentInChildren.GetBoneTransform(HumanBodyBones.RightUpperArm);
				references.rightForearm = componentInChildren.GetBoneTransform(HumanBodyBones.RightLowerArm);
				references.rightHand = componentInChildren.GetBoneTransform(HumanBodyBones.RightHand);
				references.leftThigh = componentInChildren.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
				references.leftCalf = componentInChildren.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
				references.leftFoot = componentInChildren.GetBoneTransform(HumanBodyBones.LeftFoot);
				references.leftToes = componentInChildren.GetBoneTransform(HumanBodyBones.LeftToes);
				references.rightThigh = componentInChildren.GetBoneTransform(HumanBodyBones.RightUpperLeg);
				references.rightCalf = componentInChildren.GetBoneTransform(HumanBodyBones.RightLowerLeg);
				references.rightFoot = componentInChildren.GetBoneTransform(HumanBodyBones.RightFoot);
				references.rightToes = componentInChildren.GetBoneTransform(HumanBodyBones.RightToes);
				return true;
			}

			// Token: 0x04000BBE RID: 3006
			public Transform root;

			// Token: 0x04000BBF RID: 3007
			public Transform pelvis;

			// Token: 0x04000BC0 RID: 3008
			public Transform spine;

			// Token: 0x04000BC1 RID: 3009
			[Tooltip("Optional")]
			public Transform chest;

			// Token: 0x04000BC2 RID: 3010
			[Tooltip("Optional")]
			public Transform neck;

			// Token: 0x04000BC3 RID: 3011
			public Transform head;

			// Token: 0x04000BC4 RID: 3012
			[Tooltip("Optional")]
			public Transform leftShoulder;

			// Token: 0x04000BC5 RID: 3013
			public Transform leftUpperArm;

			// Token: 0x04000BC6 RID: 3014
			public Transform leftForearm;

			// Token: 0x04000BC7 RID: 3015
			public Transform leftHand;

			// Token: 0x04000BC8 RID: 3016
			[Tooltip("Optional")]
			public Transform rightShoulder;

			// Token: 0x04000BC9 RID: 3017
			public Transform rightUpperArm;

			// Token: 0x04000BCA RID: 3018
			public Transform rightForearm;

			// Token: 0x04000BCB RID: 3019
			public Transform rightHand;

			// Token: 0x04000BCC RID: 3020
			[Tooltip("VRIK also supports legless characters.If you do not wish to use legs, leave all leg references empty.")]
			public Transform leftThigh;

			// Token: 0x04000BCD RID: 3021
			[Tooltip("VRIK also supports legless characters.If you do not wish to use legs, leave all leg references empty.")]
			public Transform leftCalf;

			// Token: 0x04000BCE RID: 3022
			[Tooltip("VRIK also supports legless characters.If you do not wish to use legs, leave all leg references empty.")]
			public Transform leftFoot;

			// Token: 0x04000BCF RID: 3023
			[Tooltip("Optional")]
			public Transform leftToes;

			// Token: 0x04000BD0 RID: 3024
			[Tooltip("VRIK also supports legless characters.If you do not wish to use legs, leave all leg references empty.")]
			public Transform rightThigh;

			// Token: 0x04000BD1 RID: 3025
			[Tooltip("VRIK also supports legless characters.If you do not wish to use legs, leave all leg references empty.")]
			public Transform rightCalf;

			// Token: 0x04000BD2 RID: 3026
			[Tooltip("VRIK also supports legless characters.If you do not wish to use legs, leave all leg references empty.")]
			public Transform rightFoot;

			// Token: 0x04000BD3 RID: 3027
			[Tooltip("Optional")]
			public Transform rightToes;
		}
	}
}
