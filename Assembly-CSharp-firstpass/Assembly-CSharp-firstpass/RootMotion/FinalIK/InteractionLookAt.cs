using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001DE RID: 478
	[Serializable]
	public class InteractionLookAt
	{
		// Token: 0x06000DF3 RID: 3571 RVA: 0x000209E8 File Offset: 0x0001EBE8
		public void Look(Transform target, float time)
		{
			if (this.ik == null)
			{
				return;
			}
			if (this.ik.solver.IKPositionWeight <= 0f)
			{
				this.ik.solver.IKPosition = this.ik.solver.GetRoot().position + this.ik.solver.GetRoot().forward * 3f;
			}
			this.lookAtTarget = target;
			this.stopLookTime = time;
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x00020A72 File Offset: 0x0001EC72
		public void OnFixTransforms()
		{
			if (this.ik == null)
			{
				return;
			}
			if (this.ik.fixTransforms)
			{
				this.ik.solver.FixTransforms();
			}
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x00020AA0 File Offset: 0x0001ECA0
		public void Update()
		{
			if (this.ik == null)
			{
				return;
			}
			if (this.ik.enabled)
			{
				this.ik.enabled = false;
			}
			if (this.lookAtTarget == null)
			{
				return;
			}
			if (this.isPaused)
			{
				this.stopLookTime += Time.deltaTime;
			}
			float num = ((Time.time < this.stopLookTime) ? this.weightSpeed : (-this.weightSpeed));
			this.weight = Mathf.Clamp(this.weight + num * Time.deltaTime, 0f, 1f);
			this.ik.solver.IKPositionWeight = Interp.Float(this.weight, InterpolationMode.InOutQuintic);
			this.ik.solver.IKPosition = Vector3.Lerp(this.ik.solver.IKPosition, this.lookAtTarget.position, this.lerpSpeed * Time.deltaTime);
			if (this.weight <= 0f)
			{
				this.lookAtTarget = null;
			}
			this.firstFBBIKSolve = true;
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x00020BB4 File Offset: 0x0001EDB4
		public void SolveSpine()
		{
			if (this.ik == null)
			{
				return;
			}
			if (!this.firstFBBIKSolve)
			{
				return;
			}
			float headWeight = this.ik.solver.headWeight;
			float eyesWeight = this.ik.solver.eyesWeight;
			this.ik.solver.headWeight = 0f;
			this.ik.solver.eyesWeight = 0f;
			this.ik.solver.Update();
			this.ik.solver.headWeight = headWeight;
			this.ik.solver.eyesWeight = eyesWeight;
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x00020C58 File Offset: 0x0001EE58
		public void SolveHead()
		{
			if (this.ik == null)
			{
				return;
			}
			if (!this.firstFBBIKSolve)
			{
				return;
			}
			float bodyWeight = this.ik.solver.bodyWeight;
			this.ik.solver.bodyWeight = 0f;
			this.ik.solver.Update();
			this.ik.solver.bodyWeight = bodyWeight;
			this.firstFBBIKSolve = false;
		}

		// Token: 0x040009E9 RID: 2537
		[Tooltip("(Optional) reference to the LookAtIK component that will be used to make the character look at the objects that it is interacting with.")]
		public LookAtIK ik;

		// Token: 0x040009EA RID: 2538
		[Tooltip("Interpolation speed of the LookAtIK target.")]
		public float lerpSpeed = 5f;

		// Token: 0x040009EB RID: 2539
		[Tooltip("Interpolation speed of the LookAtIK weight.")]
		public float weightSpeed = 1f;

		// Token: 0x040009EC RID: 2540
		[HideInInspector]
		public bool isPaused;

		// Token: 0x040009ED RID: 2541
		private Transform lookAtTarget;

		// Token: 0x040009EE RID: 2542
		private float stopLookTime;

		// Token: 0x040009EF RID: 2543
		private float weight;

		// Token: 0x040009F0 RID: 2544
		private bool firstFBBIKSolve;
	}
}
