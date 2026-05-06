using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001EE RID: 494
	public class Amplifier : OffsetModifier
	{
		// Token: 0x06000ECC RID: 3788 RVA: 0x00024AA0 File Offset: 0x00022CA0
		protected override void OnModifyOffset()
		{
			if (!this.ik.fixTransforms)
			{
				if (!Warning.logged)
				{
					Warning.Log("Amplifier needs the Fix Transforms option of the FBBIK to be set to true. Otherwise it might amplify to infinity, should the animator of the character stop because of culling.", base.transform, false);
				}
				return;
			}
			Amplifier.Body[] array = this.bodies;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Update(this.ik.solver, this.weight, base.deltaTime);
			}
		}

		// Token: 0x04000A6A RID: 2666
		[Tooltip("The amplified bodies.")]
		public Amplifier.Body[] bodies;

		// Token: 0x02000298 RID: 664
		[Serializable]
		public class Body
		{
			// Token: 0x060012CA RID: 4810 RVA: 0x00038468 File Offset: 0x00036668
			public void Update(IKSolverFullBodyBiped solver, float w, float deltaTime)
			{
				if (this.transform == null || this.relativeTo == null)
				{
					return;
				}
				Vector3 vector = this.relativeTo.InverseTransformDirection(this.transform.position - this.relativeTo.position);
				if (this.firstUpdate)
				{
					this.lastRelativePos = vector;
					this.firstUpdate = false;
				}
				Vector3 vector2 = (vector - this.lastRelativePos) / deltaTime;
				this.smoothDelta = ((this.speed <= 0f) ? vector2 : Vector3.Lerp(this.smoothDelta, vector2, deltaTime * this.speed));
				Vector3 vector3 = this.relativeTo.TransformDirection(this.smoothDelta);
				Vector3 vector4 = V3Tools.ExtractVertical(vector3, solver.GetRoot().up, this.verticalWeight) + V3Tools.ExtractHorizontal(vector3, solver.GetRoot().up, this.horizontalWeight);
				for (int i = 0; i < this.effectorLinks.Length; i++)
				{
					solver.GetEffector(this.effectorLinks[i].effector).positionOffset += vector4 * w * this.effectorLinks[i].weight;
				}
				this.lastRelativePos = vector;
			}

			// Token: 0x060012CB RID: 4811 RVA: 0x000385AE File Offset: 0x000367AE
			private static Vector3 Multiply(Vector3 v1, Vector3 v2)
			{
				v1.x *= v2.x;
				v1.y *= v2.y;
				v1.z *= v2.z;
				return v1;
			}

			// Token: 0x04000D1D RID: 3357
			[Tooltip("The Transform that's motion we are reading.")]
			public Transform transform;

			// Token: 0x04000D1E RID: 3358
			[Tooltip("Amplify the 'transform's' position relative to this Transform.")]
			public Transform relativeTo;

			// Token: 0x04000D1F RID: 3359
			[Tooltip("Linking the body to effectors. One Body can be used to offset more than one effector.")]
			public Amplifier.Body.EffectorLink[] effectorLinks;

			// Token: 0x04000D20 RID: 3360
			[Tooltip("Amplification magnitude along the up axis of the character.")]
			public float verticalWeight = 1f;

			// Token: 0x04000D21 RID: 3361
			[Tooltip("Amplification magnitude along the horizontal axes of the character.")]
			public float horizontalWeight = 1f;

			// Token: 0x04000D22 RID: 3362
			[Tooltip("Speed of the amplifier. 0 means instant.")]
			public float speed = 3f;

			// Token: 0x04000D23 RID: 3363
			private Vector3 lastRelativePos;

			// Token: 0x04000D24 RID: 3364
			private Vector3 smoothDelta;

			// Token: 0x04000D25 RID: 3365
			private bool firstUpdate;

			// Token: 0x020002BC RID: 700
			[Serializable]
			public class EffectorLink
			{
				// Token: 0x04000DFE RID: 3582
				[Tooltip("Type of the FBBIK effector to use")]
				public FullBodyBipedEffector effector;

				// Token: 0x04000DFF RID: 3583
				[Tooltip("Weight of using this effector")]
				public float weight;
			}
		}
	}
}
