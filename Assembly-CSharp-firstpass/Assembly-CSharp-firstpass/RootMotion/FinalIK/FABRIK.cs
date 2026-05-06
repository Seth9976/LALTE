using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001B8 RID: 440
	[HelpURL("http://www.root-motion.com/finalikdox/html/page6.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/FABRIK")]
	public class FABRIK : IK
	{
		// Token: 0x06000C19 RID: 3097 RVA: 0x00011EC4 File Offset: 0x000100C4
		[ContextMenu("User Manual")]
		protected override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page6.html");
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x00011ED0 File Offset: 0x000100D0
		[ContextMenu("Scrpt Reference")]
		protected override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_f_a_b_r_i_k.html");
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x00011EDC File Offset: 0x000100DC
		[ContextMenu("Support Group")]
		private void SupportGroup()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x00011EE8 File Offset: 0x000100E8
		[ContextMenu("Asset Store Thread")]
		private void ASThread()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x00011EF4 File Offset: 0x000100F4
		public override IKSolver GetIKSolver()
		{
			return this.solver;
		}

		// Token: 0x04000860 RID: 2144
		public IKSolverFABRIK solver = new IKSolverFABRIK();
	}
}
