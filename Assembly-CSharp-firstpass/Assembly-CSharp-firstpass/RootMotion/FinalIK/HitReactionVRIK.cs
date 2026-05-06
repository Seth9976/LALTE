using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001F2 RID: 498
	public class HitReactionVRIK : OffsetModifierVRIK
	{
		// Token: 0x06000ED8 RID: 3800 RVA: 0x00024DF4 File Offset: 0x00022FF4
		protected override void OnModifyOffset()
		{
			HitReactionVRIK.PositionOffset[] array = this.positionOffsets;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Apply(this.ik, this.offsetCurves, this.weight);
			}
			HitReactionVRIK.RotationOffset[] array2 = this.rotationOffsets;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].Apply(this.ik, this.offsetCurves, this.weight);
			}
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x00024E60 File Offset: 0x00023060
		public void Hit(Collider collider, Vector3 force, Vector3 point)
		{
			if (this.ik == null)
			{
				Debug.LogError("No IK assigned in HitReaction");
				return;
			}
			foreach (HitReactionVRIK.PositionOffset positionOffset in this.positionOffsets)
			{
				if (positionOffset.collider == collider)
				{
					positionOffset.Hit(force, this.offsetCurves, point);
				}
			}
			foreach (HitReactionVRIK.RotationOffset rotationOffset in this.rotationOffsets)
			{
				if (rotationOffset.collider == collider)
				{
					rotationOffset.Hit(force, this.offsetCurves, point);
				}
			}
		}

		// Token: 0x04000A74 RID: 2676
		public AnimationCurve[] offsetCurves;

		// Token: 0x04000A75 RID: 2677
		[Tooltip("Hit points for the FBBIK effectors")]
		public HitReactionVRIK.PositionOffset[] positionOffsets;

		// Token: 0x04000A76 RID: 2678
		[Tooltip(" Hit points for bones without an effector, such as the head")]
		public HitReactionVRIK.RotationOffset[] rotationOffsets;

		// Token: 0x0200029C RID: 668
		[Serializable]
		public abstract class Offset
		{
			// Token: 0x170000D2 RID: 210
			// (get) Token: 0x060012E4 RID: 4836 RVA: 0x00038A07 File Offset: 0x00036C07
			// (set) Token: 0x060012E5 RID: 4837 RVA: 0x00038A0F File Offset: 0x00036C0F
			private protected float crossFader { protected get; private set; }

			// Token: 0x170000D3 RID: 211
			// (get) Token: 0x060012E6 RID: 4838 RVA: 0x00038A18 File Offset: 0x00036C18
			// (set) Token: 0x060012E7 RID: 4839 RVA: 0x00038A20 File Offset: 0x00036C20
			private protected float timer { protected get; private set; }

			// Token: 0x170000D4 RID: 212
			// (get) Token: 0x060012E8 RID: 4840 RVA: 0x00038A29 File Offset: 0x00036C29
			// (set) Token: 0x060012E9 RID: 4841 RVA: 0x00038A31 File Offset: 0x00036C31
			private protected Vector3 force { protected get; private set; }

			// Token: 0x170000D5 RID: 213
			// (get) Token: 0x060012EA RID: 4842 RVA: 0x00038A3A File Offset: 0x00036C3A
			// (set) Token: 0x060012EB RID: 4843 RVA: 0x00038A42 File Offset: 0x00036C42
			private protected Vector3 point { protected get; private set; }

			// Token: 0x060012EC RID: 4844 RVA: 0x00038A4C File Offset: 0x00036C4C
			public void Hit(Vector3 force, AnimationCurve[] curves, Vector3 point)
			{
				if (this.length == 0f)
				{
					this.length = this.GetLength(curves);
				}
				if (this.length <= 0f)
				{
					Debug.LogError("Hit Point WeightCurve length is zero.");
					return;
				}
				if (this.timer < 1f)
				{
					this.crossFader = 0f;
				}
				this.crossFadeSpeed = ((this.crossFadeTime > 0f) ? (1f / this.crossFadeTime) : 0f);
				this.CrossFadeStart();
				this.timer = 0f;
				this.force = force;
				this.point = point;
			}

			// Token: 0x060012ED RID: 4845 RVA: 0x00038AE8 File Offset: 0x00036CE8
			public void Apply(VRIK ik, AnimationCurve[] curves, float weight)
			{
				float num = Time.time - this.lastTime;
				this.lastTime = Time.time;
				if (this.timer >= this.length)
				{
					return;
				}
				this.timer = Mathf.Clamp(this.timer + num, 0f, this.length);
				if (this.crossFadeSpeed > 0f)
				{
					this.crossFader = Mathf.Clamp(this.crossFader + num * this.crossFadeSpeed, 0f, 1f);
				}
				else
				{
					this.crossFader = 1f;
				}
				this.OnApply(ik, curves, weight);
			}

			// Token: 0x060012EE RID: 4846
			protected abstract float GetLength(AnimationCurve[] curves);

			// Token: 0x060012EF RID: 4847
			protected abstract void CrossFadeStart();

			// Token: 0x060012F0 RID: 4848
			protected abstract void OnApply(VRIK ik, AnimationCurve[] curves, float weight);

			// Token: 0x04000D36 RID: 3382
			[Tooltip("Just for visual clarity, not used at all")]
			public string name;

			// Token: 0x04000D37 RID: 3383
			[Tooltip("Linking this hit point to a collider")]
			public Collider collider;

			// Token: 0x04000D38 RID: 3384
			[Tooltip("Only used if this hit point gets hit when already processing another hit")]
			[SerializeField]
			private float crossFadeTime = 0.1f;

			// Token: 0x04000D3D RID: 3389
			private float length;

			// Token: 0x04000D3E RID: 3390
			private float crossFadeSpeed;

			// Token: 0x04000D3F RID: 3391
			private float lastTime;
		}

		// Token: 0x0200029D RID: 669
		[Serializable]
		public class PositionOffset : HitReactionVRIK.Offset
		{
			// Token: 0x060012F2 RID: 4850 RVA: 0x00038B94 File Offset: 0x00036D94
			protected override float GetLength(AnimationCurve[] curves)
			{
				float num = ((curves[this.forceDirCurveIndex].keys.Length != 0) ? curves[this.forceDirCurveIndex].keys[curves[this.forceDirCurveIndex].length - 1].time : 0f);
				float num2 = ((curves[this.upDirCurveIndex].keys.Length != 0) ? curves[this.upDirCurveIndex].keys[curves[this.upDirCurveIndex].length - 1].time : 0f);
				return Mathf.Clamp(num, num2, num);
			}

			// Token: 0x060012F3 RID: 4851 RVA: 0x00038C28 File Offset: 0x00036E28
			protected override void CrossFadeStart()
			{
				HitReactionVRIK.PositionOffset.PositionOffsetLink[] array = this.offsetLinks;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].CrossFadeStart();
				}
			}

			// Token: 0x060012F4 RID: 4852 RVA: 0x00038C54 File Offset: 0x00036E54
			protected override void OnApply(VRIK ik, AnimationCurve[] curves, float weight)
			{
				Vector3 vector = ik.transform.up * base.force.magnitude;
				Vector3 vector2 = curves[this.forceDirCurveIndex].Evaluate(base.timer) * base.force + curves[this.upDirCurveIndex].Evaluate(base.timer) * vector;
				vector2 *= weight;
				HitReactionVRIK.PositionOffset.PositionOffsetLink[] array = this.offsetLinks;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Apply(ik, vector2, base.crossFader);
				}
			}

			// Token: 0x04000D40 RID: 3392
			[Tooltip("Offset magnitude in the direction of the hit force")]
			public int forceDirCurveIndex;

			// Token: 0x04000D41 RID: 3393
			[Tooltip("Offset magnitude in the direction of character.up")]
			public int upDirCurveIndex = 1;

			// Token: 0x04000D42 RID: 3394
			[Tooltip("Linking this offset to the VRIK position offsets")]
			public HitReactionVRIK.PositionOffset.PositionOffsetLink[] offsetLinks;

			// Token: 0x020002BF RID: 703
			[Serializable]
			public class PositionOffsetLink
			{
				// Token: 0x06001362 RID: 4962 RVA: 0x0003A281 File Offset: 0x00038481
				public void Apply(VRIK ik, Vector3 offset, float crossFader)
				{
					this.current = Vector3.Lerp(this.lastValue, offset * this.weight, crossFader);
					ik.solver.AddPositionOffset(this.positionOffset, this.current);
				}

				// Token: 0x06001363 RID: 4963 RVA: 0x0003A2B8 File Offset: 0x000384B8
				public void CrossFadeStart()
				{
					this.lastValue = this.current;
				}

				// Token: 0x04000E08 RID: 3592
				[Tooltip("The FBBIK effector type")]
				public IKSolverVR.PositionOffset positionOffset;

				// Token: 0x04000E09 RID: 3593
				[Tooltip("The weight of this effector (could also be negative)")]
				public float weight;

				// Token: 0x04000E0A RID: 3594
				private Vector3 lastValue;

				// Token: 0x04000E0B RID: 3595
				private Vector3 current;
			}
		}

		// Token: 0x0200029E RID: 670
		[Serializable]
		public class RotationOffset : HitReactionVRIK.Offset
		{
			// Token: 0x060012F6 RID: 4854 RVA: 0x00038CFE File Offset: 0x00036EFE
			protected override float GetLength(AnimationCurve[] curves)
			{
				if (curves[this.curveIndex].keys.Length == 0)
				{
					return 0f;
				}
				return curves[this.curveIndex].keys[curves[this.curveIndex].length - 1].time;
			}

			// Token: 0x060012F7 RID: 4855 RVA: 0x00038D3C File Offset: 0x00036F3C
			protected override void CrossFadeStart()
			{
				HitReactionVRIK.RotationOffset.RotationOffsetLink[] array = this.offsetLinks;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].CrossFadeStart();
				}
			}

			// Token: 0x060012F8 RID: 4856 RVA: 0x00038D68 File Offset: 0x00036F68
			protected override void OnApply(VRIK ik, AnimationCurve[] curves, float weight)
			{
				if (this.collider == null)
				{
					Debug.LogError("No collider assigned for a HitPointBone in the HitReaction component.");
					return;
				}
				if (this.rigidbody == null)
				{
					this.rigidbody = this.collider.GetComponent<Rigidbody>();
				}
				if (this.rigidbody != null)
				{
					Vector3 vector = Vector3.Cross(base.force, base.point - this.rigidbody.worldCenterOfMass);
					Quaternion quaternion = Quaternion.AngleAxis(curves[this.curveIndex].Evaluate(base.timer) * weight, vector);
					HitReactionVRIK.RotationOffset.RotationOffsetLink[] array = this.offsetLinks;
					for (int i = 0; i < array.Length; i++)
					{
						array[i].Apply(ik, quaternion, base.crossFader);
					}
				}
			}

			// Token: 0x04000D43 RID: 3395
			[Tooltip("The angle to rotate the bone around it's rigidbody's world center of mass")]
			public int curveIndex;

			// Token: 0x04000D44 RID: 3396
			[Tooltip("Linking this hit point to bone(s)")]
			public HitReactionVRIK.RotationOffset.RotationOffsetLink[] offsetLinks;

			// Token: 0x04000D45 RID: 3397
			private Rigidbody rigidbody;

			// Token: 0x020002C0 RID: 704
			[Serializable]
			public class RotationOffsetLink
			{
				// Token: 0x06001365 RID: 4965 RVA: 0x0003A2CE File Offset: 0x000384CE
				public void Apply(VRIK ik, Quaternion offset, float crossFader)
				{
					this.current = Quaternion.Lerp(this.lastValue, Quaternion.Lerp(Quaternion.identity, offset, this.weight), crossFader);
					ik.solver.AddRotationOffset(this.rotationOffset, this.current);
				}

				// Token: 0x06001366 RID: 4966 RVA: 0x0003A30A File Offset: 0x0003850A
				public void CrossFadeStart()
				{
					this.lastValue = this.current;
				}

				// Token: 0x04000E0C RID: 3596
				[Tooltip("Reference to the bone that this hit point rotates")]
				public IKSolverVR.RotationOffset rotationOffset;

				// Token: 0x04000E0D RID: 3597
				[Tooltip("Weight of rotating the bone")]
				[Range(0f, 1f)]
				public float weight;

				// Token: 0x04000E0E RID: 3598
				private Quaternion lastValue = Quaternion.identity;

				// Token: 0x04000E0F RID: 3599
				private Quaternion current = Quaternion.identity;
			}
		}
	}
}
