using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001BF RID: 447
	[HelpURL("http://www.root-motion.com/finalikdox/html/page13.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/Look At IK")]
	public class LookAtIK : IK
	{
		// Token: 0x06000C4C RID: 3148 RVA: 0x0001242F File Offset: 0x0001062F
		[ContextMenu("User Manual")]
		protected override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page13.html");
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x0001243B File Offset: 0x0001063B
		[ContextMenu("Scrpt Reference")]
		protected override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_look_at_i_k.html");
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x00012447 File Offset: 0x00010647
		[ContextMenu("Support Group")]
		private void SupportGroup()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x00012453 File Offset: 0x00010653
		[ContextMenu("Asset Store Thread")]
		private void ASThread()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x0001245F File Offset: 0x0001065F
		public override IKSolver GetIKSolver()
		{
			return this.solver;
		}

		// Token: 0x04000869 RID: 2153
		public IKSolverLookAt solver = new IKSolverLookAt();
	}
}
