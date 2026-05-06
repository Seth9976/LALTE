using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001B7 RID: 439
	[HelpURL("http://www.root-motion.com/finalikdox/html/page5.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/CCD IK")]
	public class CCDIK : IK
	{
		// Token: 0x06000C13 RID: 3091 RVA: 0x00011E79 File Offset: 0x00010079
		[ContextMenu("User Manual")]
		protected override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page5.html");
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x00011E85 File Offset: 0x00010085
		[ContextMenu("Scrpt Reference")]
		protected override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_c_c_d_i_k.html");
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x00011E91 File Offset: 0x00010091
		[ContextMenu("Support Group")]
		private void SupportGroup()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x00011E9D File Offset: 0x0001009D
		[ContextMenu("Asset Store Thread")]
		private void ASThread()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x00011EA9 File Offset: 0x000100A9
		public override IKSolver GetIKSolver()
		{
			return this.solver;
		}

		// Token: 0x0400085F RID: 2143
		public IKSolverCCD solver = new IKSolverCCD();
	}
}
