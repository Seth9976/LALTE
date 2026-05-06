using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001BC RID: 444
	public class IKExecutionOrder : MonoBehaviour
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000C39 RID: 3129 RVA: 0x0001228B File Offset: 0x0001048B
		private bool animatePhysics
		{
			get
			{
				return !(this.animator == null) && this.animator.updateMode == AnimatorUpdateMode.AnimatePhysics;
			}
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x000122AC File Offset: 0x000104AC
		private void Start()
		{
			for (int i = 0; i < this.IKComponents.Length; i++)
			{
				this.IKComponents[i].enabled = false;
			}
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x000122DA File Offset: 0x000104DA
		private void Update()
		{
			if (this.animatePhysics)
			{
				return;
			}
			this.FixTransforms();
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x000122EB File Offset: 0x000104EB
		private void FixedUpdate()
		{
			this.fixedFrame = true;
			if (this.animatePhysics)
			{
				this.FixTransforms();
			}
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x00012304 File Offset: 0x00010504
		private void LateUpdate()
		{
			if (!this.animatePhysics || this.fixedFrame)
			{
				for (int i = 0; i < this.IKComponents.Length; i++)
				{
					this.IKComponents[i].GetIKSolver().Update();
				}
				this.fixedFrame = false;
			}
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x00012350 File Offset: 0x00010550
		private void FixTransforms()
		{
			for (int i = 0; i < this.IKComponents.Length; i++)
			{
				if (this.IKComponents[i].fixTransforms)
				{
					this.IKComponents[i].GetIKSolver().FixTransforms();
				}
			}
		}

		// Token: 0x04000864 RID: 2148
		[Tooltip("The IK components, assign in the order in which you wish to update them.")]
		public IK[] IKComponents;

		// Token: 0x04000865 RID: 2149
		[Tooltip("Optional. Assign it if you are using 'Animate Physics' as the Update Mode.")]
		public Animator animator;

		// Token: 0x04000866 RID: 2150
		private bool fixedFrame;
	}
}
