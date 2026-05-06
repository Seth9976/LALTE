using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001B5 RID: 437
	[HelpURL("https://www.youtube.com/watch?v=wT8fViZpLmQ&index=3&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/Aim IK")]
	public class AimIK : IK
	{
		// Token: 0x06000C06 RID: 3078 RVA: 0x00011DD7 File Offset: 0x0000FFD7
		[ContextMenu("User Manual")]
		protected override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page1.html");
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x00011DE3 File Offset: 0x0000FFE3
		[ContextMenu("Scrpt Reference")]
		protected override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_aim_i_k.html");
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x00011DEF File Offset: 0x0000FFEF
		[ContextMenu("TUTORIAL VIDEO")]
		private void OpenSetupTutorial()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=wT8fViZpLmQ");
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x00011DFB File Offset: 0x0000FFFB
		[ContextMenu("Support Group")]
		private void SupportGroup()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x00011E07 File Offset: 0x00010007
		[ContextMenu("Asset Store Thread")]
		private void ASThread()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x00011E13 File Offset: 0x00010013
		public override IKSolver GetIKSolver()
		{
			return this.solver;
		}

		// Token: 0x0400085D RID: 2141
		public IKSolverAim solver = new IKSolverAim();
	}
}
