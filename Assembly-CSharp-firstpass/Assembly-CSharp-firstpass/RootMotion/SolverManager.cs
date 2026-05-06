using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x0200019F RID: 415
	public class SolverManager : MonoBehaviour
	{
		// Token: 0x06000B27 RID: 2855 RVA: 0x0000D340 File Offset: 0x0000B540
		public void Disable()
		{
			Debug.Log("IK.Disable() is deprecated. Use enabled = false instead", base.transform);
			base.enabled = false;
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x0000D359 File Offset: 0x0000B559
		protected virtual void InitiateSolver()
		{
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x0000D35B File Offset: 0x0000B55B
		protected virtual void UpdateSolver()
		{
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x0000D35D File Offset: 0x0000B55D
		protected virtual void FixTransforms()
		{
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x0000D35F File Offset: 0x0000B55F
		private void OnDisable()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			this.Initiate();
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x0000D36F File Offset: 0x0000B56F
		private void Start()
		{
			this.Initiate();
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x0000D377 File Offset: 0x0000B577
		private bool animatePhysics
		{
			get
			{
				if (this.animator != null)
				{
					return this.animator.updateMode == AnimatorUpdateMode.AnimatePhysics;
				}
				return this.legacy != null && this.legacy.animatePhysics;
			}
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x0000D3B1 File Offset: 0x0000B5B1
		private void Initiate()
		{
			if (this.componentInitiated)
			{
				return;
			}
			this.FindAnimatorRecursive(base.transform, true);
			this.InitiateSolver();
			this.componentInitiated = true;
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x0000D3D6 File Offset: 0x0000B5D6
		private void Update()
		{
			if (this.skipSolverUpdate)
			{
				return;
			}
			if (this.animatePhysics)
			{
				return;
			}
			if (this.fixTransforms)
			{
				this.FixTransforms();
			}
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x0000D3F8 File Offset: 0x0000B5F8
		private void FindAnimatorRecursive(Transform t, bool findInChildren)
		{
			if (this.isAnimated)
			{
				return;
			}
			this.animator = t.GetComponent<Animator>();
			this.legacy = t.GetComponent<Animation>();
			if (this.isAnimated)
			{
				return;
			}
			if (this.animator == null && findInChildren)
			{
				this.animator = t.GetComponentInChildren<Animator>();
			}
			if (this.legacy == null && findInChildren)
			{
				this.legacy = t.GetComponentInChildren<Animation>();
			}
			if (!this.isAnimated && t.parent != null)
			{
				this.FindAnimatorRecursive(t.parent, false);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000B31 RID: 2865 RVA: 0x0000D48A File Offset: 0x0000B68A
		private bool isAnimated
		{
			get
			{
				return this.animator != null || this.legacy != null;
			}
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x0000D4A8 File Offset: 0x0000B6A8
		private void FixedUpdate()
		{
			if (this.skipSolverUpdate)
			{
				this.skipSolverUpdate = false;
			}
			this.updateFrame = true;
			if (this.animatePhysics && this.fixTransforms)
			{
				this.FixTransforms();
			}
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x0000D4D6 File Offset: 0x0000B6D6
		private void LateUpdate()
		{
			if (this.skipSolverUpdate)
			{
				return;
			}
			if (!this.animatePhysics)
			{
				this.updateFrame = true;
			}
			if (!this.updateFrame)
			{
				return;
			}
			this.updateFrame = false;
			this.UpdateSolver();
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x0000D506 File Offset: 0x0000B706
		public void UpdateSolverExternal()
		{
			if (!base.enabled)
			{
				return;
			}
			this.skipSolverUpdate = true;
			this.UpdateSolver();
		}

		// Token: 0x040007B7 RID: 1975
		[Tooltip("If true, will fix all the Transforms used by the solver to their initial state in each Update. This prevents potential problems with unanimated bones and animator culling with a small cost of performance. Not recommended for CCD and FABRIK solvers.")]
		public bool fixTransforms = true;

		// Token: 0x040007B8 RID: 1976
		private Animator animator;

		// Token: 0x040007B9 RID: 1977
		private Animation legacy;

		// Token: 0x040007BA RID: 1978
		private bool updateFrame;

		// Token: 0x040007BB RID: 1979
		private bool componentInitiated;

		// Token: 0x040007BC RID: 1980
		private bool skipSolverUpdate;
	}
}
