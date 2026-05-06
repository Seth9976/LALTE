using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001B6 RID: 438
	[HelpURL("http://www.root-motion.com/finalikdox/html/page2.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/Arm IK")]
	public class ArmIK : IK
	{
		// Token: 0x06000C0D RID: 3085 RVA: 0x00011E2E File Offset: 0x0001002E
		[ContextMenu("User Manual")]
		protected override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page2.html");
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x00011E3A File Offset: 0x0001003A
		[ContextMenu("Scrpt Reference")]
		protected override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_arm_i_k.html");
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x00011E46 File Offset: 0x00010046
		[ContextMenu("Support Group")]
		private void SupportGroup()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x00011E52 File Offset: 0x00010052
		[ContextMenu("Asset Store Thread")]
		private void ASThread()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x00011E5E File Offset: 0x0001005E
		public override IKSolver GetIKSolver()
		{
			return this.solver;
		}

		// Token: 0x0400085E RID: 2142
		public IKSolverArm solver = new IKSolverArm();
	}
}
