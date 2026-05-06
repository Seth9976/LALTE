using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001F1 RID: 497
	public class HitReaction : OffsetModifier
	{
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000ED4 RID: 3796 RVA: 0x00024CA8 File Offset: 0x00022EA8
		public bool inProgress
		{
			get
			{
				HitReaction.HitPointEffector[] array = this.effectorHitPoints;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].inProgress)
					{
						return true;
					}
				}
				HitReaction.HitPointBone[] array2 = this.boneHitPoints;
				for (int i = 0; i < array2.Length; i++)
				{
					if (array2[i].inProgress)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x00024CF8 File Offset: 0x00022EF8
		protected override void OnModifyOffset()
		{
			HitReaction.HitPointEffector[] array = this.effectorHitPoints;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Apply(this.ik.solver, this.weight);
			}
			HitReaction.HitPointBone[] array2 = this.boneHitPoints;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].Apply(this.ik.solver, this.weight);
			}
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x00024D64 File Offset: 0x00022F64
		public void Hit(Collider collider, Vector3 force, Vector3 point)
		{
			if (this.ik == null)
			{
				Debug.LogError("No IK assigned in HitReaction");
				return;
			}
			foreach (HitReaction.HitPointEffector hitPointEffector in this.effectorHitPoints)
			{
				if (hitPointEffector.collider == collider)
				{
					hitPointEffector.Hit(force, point);
				}
			}
			foreach (HitReaction.HitPointBone hitPointBone in this.boneHitPoints)
			{
				if (hitPointBone.collider == collider)
				{
					hitPointBone.Hit(force, point);
				}
			}
		}

		// Token: 0x04000A72 RID: 2674
		[Tooltip("Hit points for the FBBIK effectors")]
		public HitReaction.HitPointEffector[] effectorHitPoints;

		// Token: 0x04000A73 RID: 2675
		[Tooltip(" Hit points for bones without an effector, such as the head")]
		public HitReaction.HitPointBone[] boneHitPoints;

		// Token: 0x02000299 RID: 665
		[Serializable]
		public abstract class HitPoint
		{
			// Token: 0x170000CD RID: 205
			// (get) Token: 0x060012CD RID: 4813 RVA: 0x0003860D File Offset: 0x0003680D
			public bool inProgress
			{
				get
				{
					return this.timer < this.length;
				}
			}

			// Token: 0x170000CE RID: 206
			// (get) Token: 0x060012CE RID: 4814 RVA: 0x0003861D File Offset: 0x0003681D
			// (set) Token: 0x060012CF RID: 4815 RVA: 0x00038625 File Offset: 0x00036825
			private protected float crossFader { protected get; private set; }

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x060012D0 RID: 4816 RVA: 0x0003862E File Offset: 0x0003682E
			// (set) Token: 0x060012D1 RID: 4817 RVA: 0x00038636 File Offset: 0x00036836
			private protected float timer { protected get; private set; }

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x060012D2 RID: 4818 RVA: 0x0003863F File Offset: 0x0003683F
			// (set) Token: 0x060012D3 RID: 4819 RVA: 0x00038647 File Offset: 0x00036847
			private protected Vector3 force { protected get; private set; }

			// Token: 0x170000D1 RID: 209
			// (get) Token: 0x060012D4 RID: 4820 RVA: 0x00038650 File Offset: 0x00036850
			// (set) Token: 0x060012D5 RID: 4821 RVA: 0x00038658 File Offset: 0x00036858
			private protected Vector3 point { protected get; private set; }

			// Token: 0x060012D6 RID: 4822 RVA: 0x00038664 File Offset: 0x00036864
			public void Hit(Vector3 force, Vector3 point)
			{
				if (this.length == 0f)
				{
					this.length = this.GetLength();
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

			// Token: 0x060012D7 RID: 4823 RVA: 0x00038700 File Offset: 0x00036900
			public void Apply(IKSolverFullBodyBiped solver, float weight)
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
				this.OnApply(solver, weight);
			}

			// Token: 0x060012D8 RID: 4824
			protected abstract float GetLength();

			// Token: 0x060012D9 RID: 4825
			protected abstract void CrossFadeStart();

			// Token: 0x060012DA RID: 4826
			protected abstract void OnApply(IKSolverFullBodyBiped solver, float weight);

			// Token: 0x04000D26 RID: 3366
			[Tooltip("Just for visual clarity, not used at all")]
			public string name;

			// Token: 0x04000D27 RID: 3367
			[Tooltip("Linking this hit point to a collider")]
			public Collider collider;

			// Token: 0x04000D28 RID: 3368
			[Tooltip("Only used if this hit point gets hit when already processing another hit")]
			[SerializeField]
			private float crossFadeTime = 0.1f;

			// Token: 0x04000D2D RID: 3373
			private float length;

			// Token: 0x04000D2E RID: 3374
			private float crossFadeSpeed;

			// Token: 0x04000D2F RID: 3375
			private float lastTime;
		}

		// Token: 0x0200029A RID: 666
		[Serializable]
		public class HitPointEffector : HitReaction.HitPoint
		{
			// Token: 0x060012DC RID: 4828 RVA: 0x000387AC File Offset: 0x000369AC
			protected override float GetLength()
			{
				float num = ((this.offsetInForceDirection.keys.Length != 0) ? this.offsetInForceDirection.keys[this.offsetInForceDirection.length - 1].time : 0f);
				float num2 = ((this.offsetInUpDirection.keys.Length != 0) ? this.offsetInUpDirection.keys[this.offsetInUpDirection.length - 1].time : 0f);
				return Mathf.Clamp(num, num2, num);
			}

			// Token: 0x060012DD RID: 4829 RVA: 0x00038834 File Offset: 0x00036A34
			protected override void CrossFadeStart()
			{
				HitReaction.HitPointEffector.EffectorLink[] array = this.effectorLinks;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].CrossFadeStart();
				}
			}

			// Token: 0x060012DE RID: 4830 RVA: 0x00038860 File Offset: 0x00036A60
			protected override void OnApply(IKSolverFullBodyBiped solver, float weight)
			{
				Vector3 vector = solver.GetRoot().up * base.force.magnitude;
				Vector3 vector2 = this.offsetInForceDirection.Evaluate(base.timer) * base.force + this.offsetInUpDirection.Evaluate(base.timer) * vector;
				vector2 *= weight;
				HitReaction.HitPointEffector.EffectorLink[] array = this.effectorLinks;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Apply(solver, vector2, base.crossFader);
				}
			}

			// Token: 0x04000D30 RID: 3376
			[Tooltip("Offset magnitude in the direction of the hit force")]
			public AnimationCurve offsetInForceDirection;

			// Token: 0x04000D31 RID: 3377
			[Tooltip("Offset magnitude in the direction of character.up")]
			public AnimationCurve offsetInUpDirection;

			// Token: 0x04000D32 RID: 3378
			[Tooltip("Linking this offset to the FBBIK effectors")]
			public HitReaction.HitPointEffector.EffectorLink[] effectorLinks;

			// Token: 0x020002BD RID: 701
			[Serializable]
			public class EffectorLink
			{
				// Token: 0x0600135C RID: 4956 RVA: 0x0003A1A0 File Offset: 0x000383A0
				public void Apply(IKSolverFullBodyBiped solver, Vector3 offset, float crossFader)
				{
					this.current = Vector3.Lerp(this.lastValue, offset * this.weight, crossFader);
					solver.GetEffector(this.effector).positionOffset += this.current;
				}

				// Token: 0x0600135D RID: 4957 RVA: 0x0003A1ED File Offset: 0x000383ED
				public void CrossFadeStart()
				{
					this.lastValue = this.current;
				}

				// Token: 0x04000E00 RID: 3584
				[Tooltip("The FBBIK effector type")]
				public FullBodyBipedEffector effector;

				// Token: 0x04000E01 RID: 3585
				[Tooltip("The weight of this effector (could also be negative)")]
				public float weight;

				// Token: 0x04000E02 RID: 3586
				private Vector3 lastValue;

				// Token: 0x04000E03 RID: 3587
				private Vector3 current;
			}
		}

		// Token: 0x0200029B RID: 667
		[Serializable]
		public class HitPointBone : HitReaction.HitPoint
		{
			// Token: 0x060012E0 RID: 4832 RVA: 0x000388FF File Offset: 0x00036AFF
			protected override float GetLength()
			{
				if (this.aroundCenterOfMass.keys.Length == 0)
				{
					return 0f;
				}
				return this.aroundCenterOfMass.keys[this.aroundCenterOfMass.length - 1].time;
			}

			// Token: 0x060012E1 RID: 4833 RVA: 0x00038938 File Offset: 0x00036B38
			protected override void CrossFadeStart()
			{
				HitReaction.HitPointBone.BoneLink[] array = this.boneLinks;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].CrossFadeStart();
				}
			}

			// Token: 0x060012E2 RID: 4834 RVA: 0x00038964 File Offset: 0x00036B64
			protected override void OnApply(IKSolverFullBodyBiped solver, float weight)
			{
				if (this.rigidbody == null)
				{
					this.rigidbody = this.collider.GetComponent<Rigidbody>();
				}
				if (this.rigidbody != null)
				{
					Vector3 vector = Vector3.Cross(base.force, base.point - this.rigidbody.worldCenterOfMass);
					Quaternion quaternion = Quaternion.AngleAxis(this.aroundCenterOfMass.Evaluate(base.timer) * weight, vector);
					HitReaction.HitPointBone.BoneLink[] array = this.boneLinks;
					for (int i = 0; i < array.Length; i++)
					{
						array[i].Apply(solver, quaternion, base.crossFader);
					}
				}
			}

			// Token: 0x04000D33 RID: 3379
			[Tooltip("The angle to rotate the bone around it's rigidbody's world center of mass")]
			public AnimationCurve aroundCenterOfMass;

			// Token: 0x04000D34 RID: 3380
			[Tooltip("Linking this hit point to bone(s)")]
			public HitReaction.HitPointBone.BoneLink[] boneLinks;

			// Token: 0x04000D35 RID: 3381
			private Rigidbody rigidbody;

			// Token: 0x020002BE RID: 702
			[Serializable]
			public class BoneLink
			{
				// Token: 0x0600135F RID: 4959 RVA: 0x0003A204 File Offset: 0x00038404
				public void Apply(IKSolverFullBodyBiped solver, Quaternion offset, float crossFader)
				{
					this.current = Quaternion.Lerp(this.lastValue, Quaternion.Lerp(Quaternion.identity, offset, this.weight), crossFader);
					this.bone.rotation = this.current * this.bone.rotation;
				}

				// Token: 0x06001360 RID: 4960 RVA: 0x0003A255 File Offset: 0x00038455
				public void CrossFadeStart()
				{
					this.lastValue = this.current;
				}

				// Token: 0x04000E04 RID: 3588
				[Tooltip("Reference to the bone that this hit point rotates")]
				public Transform bone;

				// Token: 0x04000E05 RID: 3589
				[Tooltip("Weight of rotating the bone")]
				[Range(0f, 1f)]
				public float weight;

				// Token: 0x04000E06 RID: 3590
				private Quaternion lastValue = Quaternion.identity;

				// Token: 0x04000E07 RID: 3591
				private Quaternion current = Quaternion.identity;
			}
		}
	}
}
