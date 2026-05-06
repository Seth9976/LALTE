using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001F8 RID: 504
	public class PenetrationAvoidance : OffsetModifier
	{
		// Token: 0x06000EF6 RID: 3830 RVA: 0x00025754 File Offset: 0x00023954
		protected override void OnModifyOffset()
		{
			PenetrationAvoidance.Avoider[] array = this.avoiders;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Solve(this.ik.solver, this.weight);
			}
		}

		// Token: 0x04000A94 RID: 2708
		[Tooltip("Definitions of penetration avoidances.")]
		public PenetrationAvoidance.Avoider[] avoiders;

		// Token: 0x020002A4 RID: 676
		[Serializable]
		public class Avoider
		{
			// Token: 0x0600130F RID: 4879 RVA: 0x000393F4 File Offset: 0x000375F4
			public void Solve(IKSolverFullBodyBiped solver, float weight)
			{
				this.offsetTarget = this.GetOffsetTarget(solver);
				float num = ((this.offsetTarget.sqrMagnitude > this.offset.sqrMagnitude) ? this.smoothTimeIn : this.smoothTimeOut);
				this.offset = Vector3.SmoothDamp(this.offset, this.offsetTarget, ref this.offsetV, num);
				foreach (PenetrationAvoidance.Avoider.EffectorLink effectorLink in this.effectors)
				{
					solver.GetEffector(effectorLink.effector).positionOffset += this.offset * weight * effectorLink.weight;
				}
			}

			// Token: 0x06001310 RID: 4880 RVA: 0x000394A0 File Offset: 0x000376A0
			private Vector3 GetOffsetTarget(IKSolverFullBodyBiped solver)
			{
				Vector3 vector = Vector3.zero;
				foreach (Transform transform in this.raycastFrom)
				{
					vector += this.Raycast(transform.position, this.raycastTo.position + vector);
				}
				return vector;
			}

			// Token: 0x06001311 RID: 4881 RVA: 0x000394F4 File Offset: 0x000376F4
			private Vector3 Raycast(Vector3 from, Vector3 to)
			{
				Vector3 vector = to - from;
				float magnitude = vector.magnitude;
				RaycastHit raycastHit;
				if (this.raycastRadius <= 0f)
				{
					Physics.Raycast(from, vector, out raycastHit, magnitude, this.layers);
				}
				else
				{
					Physics.SphereCast(from, this.raycastRadius, vector, out raycastHit, magnitude, this.layers);
				}
				if (raycastHit.collider == null)
				{
					return Vector3.zero;
				}
				return Vector3.Project(-vector.normalized * (magnitude - raycastHit.distance), raycastHit.normal);
			}

			// Token: 0x04000D66 RID: 3430
			[Tooltip("Bones to start the raycast from. Multiple raycasts can be used by assigning more than 1 bone.")]
			public Transform[] raycastFrom;

			// Token: 0x04000D67 RID: 3431
			[Tooltip("The Transform to raycast towards. Usually the body part that you want to keep from penetrating.")]
			public Transform raycastTo;

			// Token: 0x04000D68 RID: 3432
			[Tooltip("If 0, will use simple raycasting, if > 0, will use sphere casting (better, but slower).")]
			[Range(0f, 1f)]
			public float raycastRadius;

			// Token: 0x04000D69 RID: 3433
			[Tooltip("Linking this to FBBIK effectors.")]
			public PenetrationAvoidance.Avoider.EffectorLink[] effectors;

			// Token: 0x04000D6A RID: 3434
			[Tooltip("The time of smooth interpolation of the offset value to avoid penetration.")]
			public float smoothTimeIn = 0.1f;

			// Token: 0x04000D6B RID: 3435
			[Tooltip("The time of smooth interpolation of the offset value blending out of penetration avoidance.")]
			public float smoothTimeOut = 0.3f;

			// Token: 0x04000D6C RID: 3436
			[Tooltip("Layers to keep penetrating from.")]
			public LayerMask layers;

			// Token: 0x04000D6D RID: 3437
			private Vector3 offset;

			// Token: 0x04000D6E RID: 3438
			private Vector3 offsetTarget;

			// Token: 0x04000D6F RID: 3439
			private Vector3 offsetV;

			// Token: 0x020002C2 RID: 706
			[Serializable]
			public class EffectorLink
			{
				// Token: 0x04000E12 RID: 3602
				[Tooltip("Effector to apply the offset to.")]
				public FullBodyBipedEffector effector;

				// Token: 0x04000E13 RID: 3603
				[Tooltip("Multiplier of the offset value, can be negative.")]
				public float weight;
			}
		}
	}
}
