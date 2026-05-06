using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001BE RID: 446
	[HelpURL("http://www.root-motion.com/finalikdox/html/page12.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/Limb IK")]
	public class LimbIK : IK
	{
		// Token: 0x06000C46 RID: 3142 RVA: 0x000123E4 File Offset: 0x000105E4
		[ContextMenu("User Manual")]
		protected override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page12.html");
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x000123F0 File Offset: 0x000105F0
		[ContextMenu("Scrpt Reference")]
		protected override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_limb_i_k.html");
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x000123FC File Offset: 0x000105FC
		[ContextMenu("Support Group")]
		private void SupportGroup()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x00012408 File Offset: 0x00010608
		[ContextMenu("Asset Store Thread")]
		private void ASThread()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x00012414 File Offset: 0x00010614
		public override IKSolver GetIKSolver()
		{
			return this.solver;
		}

		// Token: 0x04000868 RID: 2152
		public IKSolverLimb solver = new IKSolverLimb();
	}
}
