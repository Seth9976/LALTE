using System;

namespace RootMotion.FinalIK
{
	// Token: 0x020001BB RID: 443
	public abstract class IK : SolverManager
	{
		// Token: 0x06000C32 RID: 3122
		public abstract IKSolver GetIKSolver();

		// Token: 0x06000C33 RID: 3123 RVA: 0x00012219 File Offset: 0x00010419
		protected override void UpdateSolver()
		{
			if (!this.GetIKSolver().initiated)
			{
				this.InitiateSolver();
			}
			if (!this.GetIKSolver().initiated)
			{
				return;
			}
			this.GetIKSolver().Update();
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x00012247 File Offset: 0x00010447
		protected override void InitiateSolver()
		{
			if (this.GetIKSolver().initiated)
			{
				return;
			}
			this.GetIKSolver().Initiate(base.transform);
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x00012268 File Offset: 0x00010468
		protected override void FixTransforms()
		{
			if (!this.GetIKSolver().initiated)
			{
				return;
			}
			this.GetIKSolver().FixTransforms();
		}

		// Token: 0x06000C36 RID: 3126
		protected abstract void OpenUserManual();

		// Token: 0x06000C37 RID: 3127
		protected abstract void OpenScriptReference();
	}
}
