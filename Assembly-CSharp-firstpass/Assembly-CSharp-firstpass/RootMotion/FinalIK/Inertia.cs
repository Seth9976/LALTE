using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001F3 RID: 499
	public class Inertia : OffsetModifier
	{
		// Token: 0x06000EDB RID: 3803 RVA: 0x00024EFC File Offset: 0x000230FC
		public void ResetBodies()
		{
			this.lastTime = Time.time;
			Inertia.Body[] array = this.bodies;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Reset();
			}
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x00024F34 File Offset: 0x00023134
		protected override void OnModifyOffset()
		{
			Inertia.Body[] array = this.bodies;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Update(this.ik.solver, this.weight, base.deltaTime);
			}
			base.ApplyLimits(this.limits);
		}

		// Token: 0x04000A77 RID: 2679
		[Tooltip("The array of Bodies")]
		public Inertia.Body[] bodies;

		// Token: 0x04000A78 RID: 2680
		[Tooltip("The array of OffsetLimits")]
		public OffsetModifier.OffsetLimits[] limits;

		// Token: 0x0200029F RID: 671
		[Serializable]
		public class Body
		{
			// Token: 0x060012FA RID: 4858 RVA: 0x00038E26 File Offset: 0x00037026
			public void Reset()
			{
				if (this.transform == null)
				{
					return;
				}
				this.lazyPoint = this.transform.position;
				this.lastPosition = this.transform.position;
				this.direction = Vector3.zero;
			}

			// Token: 0x060012FB RID: 4859 RVA: 0x00038E64 File Offset: 0x00037064
			public void Update(IKSolverFullBodyBiped solver, float weight, float deltaTime)
			{
				if (this.transform == null)
				{
					return;
				}
				if (this.firstUpdate)
				{
					this.Reset();
					this.firstUpdate = false;
				}
				this.direction = Vector3.Lerp(this.direction, (this.transform.position - this.lazyPoint) / deltaTime * 0.01f, deltaTime * this.acceleration);
				this.lazyPoint += this.direction * deltaTime * this.speed;
				this.delta = this.transform.position - this.lastPosition;
				this.lazyPoint += this.delta * this.matchVelocity;
				this.lazyPoint.y = this.lazyPoint.y + this.gravity * deltaTime;
				foreach (Inertia.Body.EffectorLink effectorLink in this.effectorLinks)
				{
					solver.GetEffector(effectorLink.effector).positionOffset += (this.lazyPoint - this.transform.position) * effectorLink.weight * weight;
				}
				this.lastPosition = this.transform.position;
			}

			// Token: 0x04000D46 RID: 3398
			[Tooltip("The Transform to follow, can be any bone of the character")]
			public Transform transform;

			// Token: 0x04000D47 RID: 3399
			[Tooltip("Linking the body to effectors. One Body can be used to offset more than one effector")]
			public Inertia.Body.EffectorLink[] effectorLinks;

			// Token: 0x04000D48 RID: 3400
			[Tooltip("The speed to follow the Transform")]
			public float speed = 10f;

			// Token: 0x04000D49 RID: 3401
			[Tooltip("The acceleration, smaller values means lazyer following")]
			public float acceleration = 3f;

			// Token: 0x04000D4A RID: 3402
			[Tooltip("Matching target velocity")]
			[Range(0f, 1f)]
			public float matchVelocity;

			// Token: 0x04000D4B RID: 3403
			[Tooltip("gravity applied to the Body")]
			public float gravity;

			// Token: 0x04000D4C RID: 3404
			private Vector3 delta;

			// Token: 0x04000D4D RID: 3405
			private Vector3 lazyPoint;

			// Token: 0x04000D4E RID: 3406
			private Vector3 direction;

			// Token: 0x04000D4F RID: 3407
			private Vector3 lastPosition;

			// Token: 0x04000D50 RID: 3408
			private bool firstUpdate = true;

			// Token: 0x020002C1 RID: 705
			[Serializable]
			public class EffectorLink
			{
				// Token: 0x04000E10 RID: 3600
				[Tooltip("Type of the FBBIK effector to use")]
				public FullBodyBipedEffector effector;

				// Token: 0x04000E11 RID: 3601
				[Tooltip("Weight of using this effector")]
				public float weight;
			}
		}
	}
}
