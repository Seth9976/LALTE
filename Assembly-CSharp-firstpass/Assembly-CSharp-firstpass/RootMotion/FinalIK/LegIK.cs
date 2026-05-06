using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001BD RID: 445
	[HelpURL("http://www.root-motion.com/finalikdox/html/page11.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/Leg IK")]
	public class LegIK : IK
	{
		// Token: 0x06000C40 RID: 3136 RVA: 0x00012399 File Offset: 0x00010599
		[ContextMenu("User Manual")]
		protected override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page11.html");
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x000123A5 File Offset: 0x000105A5
		[ContextMenu("Scrpt Reference")]
		protected override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_leg_i_k.html");
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x000123B1 File Offset: 0x000105B1
		[ContextMenu("Support Group")]
		private void SupportGroup()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x000123BD File Offset: 0x000105BD
		[ContextMenu("Asset Store Thread")]
		private void ASThread()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x000123C9 File Offset: 0x000105C9
		public override IKSolver GetIKSolver()
		{
			return this.solver;
		}

		// Token: 0x04000867 RID: 2151
		public IKSolverLeg solver = new IKSolverLeg();
	}
}
