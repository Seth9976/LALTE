using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001C0 RID: 448
	[HelpURL("http://www.root-motion.com/finalikdox/html/page15.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/Trigonometric IK")]
	public class TrigonometricIK : IK
	{
		// Token: 0x06000C52 RID: 3154 RVA: 0x0001247A File Offset: 0x0001067A
		[ContextMenu("User Manual")]
		protected override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page15.html");
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x00012486 File Offset: 0x00010686
		[ContextMenu("Scrpt Reference")]
		protected override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_trigonometric_i_k.html");
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x00012492 File Offset: 0x00010692
		[ContextMenu("Support Group")]
		private void SupportGroup()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x0001249E File Offset: 0x0001069E
		[ContextMenu("Asset Store Thread")]
		private void ASThread()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x000124AA File Offset: 0x000106AA
		public override IKSolver GetIKSolver()
		{
			return this.solver;
		}

		// Token: 0x0400086A RID: 2154
		public IKSolverTrigonometric solver = new IKSolverTrigonometric();
	}
}
