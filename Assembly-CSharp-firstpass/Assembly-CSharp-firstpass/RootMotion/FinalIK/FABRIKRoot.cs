using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001B9 RID: 441
	[HelpURL("http://www.root-motion.com/finalikdox/html/page7.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/FABRIK Root")]
	public class FABRIKRoot : IK
	{
		// Token: 0x06000C1F RID: 3103 RVA: 0x00011F0F File Offset: 0x0001010F
		[ContextMenu("User Manual")]
		protected override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page7.html");
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x00011F1B File Offset: 0x0001011B
		[ContextMenu("Scrpt Reference")]
		protected override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_f_a_b_r_i_k_root.html");
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x00011F27 File Offset: 0x00010127
		[ContextMenu("Support Group")]
		private void SupportGroup()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x00011F33 File Offset: 0x00010133
		[ContextMenu("Asset Store Thread")]
		private void ASThread()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x00011F3F File Offset: 0x0001013F
		public override IKSolver GetIKSolver()
		{
			return this.solver;
		}

		// Token: 0x04000861 RID: 2145
		public IKSolverFABRIKRoot solver = new IKSolverFABRIKRoot();
	}
}
