using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001E5 RID: 485
	public abstract class Poser : SolverManager
	{
		// Token: 0x06000E70 RID: 3696
		public abstract void AutoMapping();

		// Token: 0x06000E71 RID: 3697 RVA: 0x00023030 File Offset: 0x00021230
		public void UpdateManual()
		{
			this.UpdatePoser();
		}

		// Token: 0x06000E72 RID: 3698
		protected abstract void InitiatePoser();

		// Token: 0x06000E73 RID: 3699
		protected abstract void UpdatePoser();

		// Token: 0x06000E74 RID: 3700
		protected abstract void FixPoserTransforms();

		// Token: 0x06000E75 RID: 3701 RVA: 0x00023038 File Offset: 0x00021238
		protected override void UpdateSolver()
		{
			if (!this.initiated)
			{
				this.InitiateSolver();
			}
			if (!this.initiated)
			{
				return;
			}
			this.UpdatePoser();
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x00023057 File Offset: 0x00021257
		protected override void InitiateSolver()
		{
			if (this.initiated)
			{
				return;
			}
			this.InitiatePoser();
			this.initiated = true;
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x0002306F File Offset: 0x0002126F
		protected override void FixTransforms()
		{
			if (!this.initiated)
			{
				return;
			}
			this.FixPoserTransforms();
		}

		// Token: 0x04000A23 RID: 2595
		public Transform poseRoot;

		// Token: 0x04000A24 RID: 2596
		[Range(0f, 1f)]
		public float weight = 1f;

		// Token: 0x04000A25 RID: 2597
		[Range(0f, 1f)]
		public float localRotationWeight = 1f;

		// Token: 0x04000A26 RID: 2598
		[Range(0f, 1f)]
		public float localPositionWeight;

		// Token: 0x04000A27 RID: 2599
		private bool initiated;
	}
}
