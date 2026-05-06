using System;
using System.Collections;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001F6 RID: 502
	public abstract class OffsetModifierVRIK : MonoBehaviour
	{
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000EEC RID: 3820 RVA: 0x000255EB File Offset: 0x000237EB
		protected float deltaTime
		{
			get
			{
				return Time.time - this.lastTime;
			}
		}

		// Token: 0x06000EED RID: 3821
		protected abstract void OnModifyOffset();

		// Token: 0x06000EEE RID: 3822 RVA: 0x000255F9 File Offset: 0x000237F9
		protected virtual void Start()
		{
			base.StartCoroutine(this.Initiate());
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x00025608 File Offset: 0x00023808
		private IEnumerator Initiate()
		{
			while (this.ik == null)
			{
				yield return null;
			}
			IKSolverVR solver = this.ik.solver;
			solver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPreUpdate, new IKSolver.UpdateDelegate(this.ModifyOffset));
			this.lastTime = Time.time;
			yield break;
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x00025618 File Offset: 0x00023818
		private void ModifyOffset()
		{
			if (!base.enabled)
			{
				return;
			}
			if (this.weight <= 0f)
			{
				return;
			}
			if (this.deltaTime <= 0f)
			{
				return;
			}
			if (this.ik == null)
			{
				return;
			}
			this.weight = Mathf.Clamp(this.weight, 0f, 1f);
			this.OnModifyOffset();
			this.lastTime = Time.time;
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x00025685 File Offset: 0x00023885
		protected virtual void OnDestroy()
		{
			if (this.ik != null)
			{
				IKSolverVR solver = this.ik.solver;
				solver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(solver.OnPreUpdate, new IKSolver.UpdateDelegate(this.ModifyOffset));
			}
		}

		// Token: 0x04000A90 RID: 2704
		[Tooltip("The master weight")]
		public float weight = 1f;

		// Token: 0x04000A91 RID: 2705
		[Tooltip("Reference to the VRIK component")]
		public VRIK ik;

		// Token: 0x04000A92 RID: 2706
		private float lastTime;
	}
}
