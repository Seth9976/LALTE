using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001F9 RID: 505
	public class Recoil : OffsetModifier
	{
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000EF8 RID: 3832 RVA: 0x00025797 File Offset: 0x00023997
		public bool isFinished
		{
			get
			{
				return Time.time > this.endTime;
			}
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x000257A6 File Offset: 0x000239A6
		public void SetHandRotations(Quaternion leftHandRotation, Quaternion rightHandRotation)
		{
			if (this.handedness == Recoil.Handedness.Left)
			{
				this.primaryHandRotation = leftHandRotation;
			}
			else
			{
				this.primaryHandRotation = rightHandRotation;
			}
			this.handRotationsSet = true;
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x000257C8 File Offset: 0x000239C8
		public void Fire(float magnitude)
		{
			float num = magnitude * global::UnityEngine.Random.value * this.magnitudeRandom;
			this.magnitudeMlp = magnitude + num;
			this.randomRotation = Quaternion.Euler(this.rotationRandom * global::UnityEngine.Random.value);
			Recoil.RecoilOffset[] array = this.offsets;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Start();
			}
			if (Time.time < this.endTime)
			{
				this.blendWeight = 0f;
			}
			else
			{
				this.blendWeight = 1f;
			}
			Keyframe[] keys = this.recoilWeight.keys;
			this.length = keys[keys.Length - 1].time;
			this.endTime = Time.time + this.length;
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x00025880 File Offset: 0x00023A80
		protected override void OnModifyOffset()
		{
			if (this.aimIK != null)
			{
				this.aimIKAxis = this.aimIK.solver.axis;
			}
			if (Time.time >= this.endTime)
			{
				this.rotationOffset = Quaternion.identity;
				return;
			}
			if (!this.initiated && this.ik != null)
			{
				this.initiated = true;
				IKSolverFullBodyBiped solver = this.ik.solver;
				solver.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPostUpdate, new IKSolver.UpdateDelegate(this.AfterFBBIK));
				if (this.aimIK != null)
				{
					IKSolverAim solver2 = this.aimIK.solver;
					solver2.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver2.OnPostUpdate, new IKSolver.UpdateDelegate(this.AfterAimIK));
				}
			}
			this.blendTime = Mathf.Max(this.blendTime, 0f);
			if (this.blendTime > 0f)
			{
				this.blendWeight = Mathf.Min(this.blendWeight + Time.deltaTime * (1f / this.blendTime), 1f);
			}
			else
			{
				this.blendWeight = 1f;
			}
			float num = this.recoilWeight.Evaluate(this.length - (this.endTime - Time.time)) * this.magnitudeMlp;
			this.w = Mathf.Lerp(this.w, num, this.blendWeight);
			Quaternion quaternion = ((this.aimIK != null && this.aimIK.solver.transform != null && !this.aimIKSolvedLast) ? Quaternion.LookRotation(this.aimIK.solver.IKPosition - this.aimIK.solver.transform.position, this.ik.references.root.up) : this.ik.references.root.rotation);
			quaternion = this.randomRotation * quaternion;
			Recoil.RecoilOffset[] array = this.offsets;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Apply(this.ik.solver, quaternion, this.w, this.length, this.endTime - Time.time);
			}
			if (!this.handRotationsSet)
			{
				this.primaryHandRotation = this.primaryHand.rotation;
			}
			this.handRotationsSet = false;
			this.rotationOffset = Quaternion.Lerp(Quaternion.identity, Quaternion.Euler(this.randomRotation * this.primaryHandRotation * this.handRotationOffset), this.w);
			this.handRotation = this.rotationOffset * this.primaryHandRotation;
			if (this.twoHanded)
			{
				Vector3 vector = Quaternion.Inverse(this.primaryHand.rotation) * (this.secondaryHand.position - this.primaryHand.position);
				this.secondaryHandRelativeRotation = Quaternion.Inverse(this.primaryHand.rotation) * this.secondaryHand.rotation;
				Vector3 vector2 = this.primaryHand.position + this.primaryHandEffector.positionOffset + this.handRotation * vector;
				this.secondaryHandEffector.positionOffset += vector2 - (this.secondaryHand.position + this.secondaryHandEffector.positionOffset);
			}
			if (this.aimIK != null && this.aimIKSolvedLast)
			{
				this.aimIK.solver.axis = Quaternion.Inverse(this.ik.references.root.rotation) * Quaternion.Inverse(this.rotationOffset) * this.aimIKAxis;
			}
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x00025C50 File Offset: 0x00023E50
		private void AfterFBBIK()
		{
			if (Time.time >= this.endTime)
			{
				return;
			}
			this.primaryHand.rotation = this.handRotation;
			if (this.twoHanded)
			{
				this.secondaryHand.rotation = this.primaryHand.rotation * this.secondaryHandRelativeRotation;
			}
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x00025CA5 File Offset: 0x00023EA5
		private void AfterAimIK()
		{
			if (this.aimIKSolvedLast)
			{
				this.aimIK.solver.axis = this.aimIKAxis;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000EFE RID: 3838 RVA: 0x00025CC5 File Offset: 0x00023EC5
		private IKEffector primaryHandEffector
		{
			get
			{
				if (this.handedness == Recoil.Handedness.Right)
				{
					return this.ik.solver.rightHandEffector;
				}
				return this.ik.solver.leftHandEffector;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000EFF RID: 3839 RVA: 0x00025CF0 File Offset: 0x00023EF0
		private IKEffector secondaryHandEffector
		{
			get
			{
				if (this.handedness == Recoil.Handedness.Right)
				{
					return this.ik.solver.leftHandEffector;
				}
				return this.ik.solver.rightHandEffector;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000F00 RID: 3840 RVA: 0x00025D1B File Offset: 0x00023F1B
		private Transform primaryHand
		{
			get
			{
				return this.primaryHandEffector.bone;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000F01 RID: 3841 RVA: 0x00025D28 File Offset: 0x00023F28
		private Transform secondaryHand
		{
			get
			{
				return this.secondaryHandEffector.bone;
			}
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x00025D38 File Offset: 0x00023F38
		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (this.ik != null && this.initiated)
			{
				IKSolverFullBodyBiped solver = this.ik.solver;
				solver.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(solver.OnPostUpdate, new IKSolver.UpdateDelegate(this.AfterFBBIK));
				if (this.aimIK != null)
				{
					IKSolverAim solver2 = this.aimIK.solver;
					solver2.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(solver2.OnPostUpdate, new IKSolver.UpdateDelegate(this.AfterAimIK));
				}
			}
		}

		// Token: 0x04000A95 RID: 2709
		[Tooltip("Reference to the AimIK component. Optional, only used to getting the aiming direction.")]
		public AimIK aimIK;

		// Token: 0x04000A96 RID: 2710
		[Tooltip("Set this true if you are using IKExecutionOrder.cs or a custom script to force AimIK solve after FBBIK.")]
		public bool aimIKSolvedLast;

		// Token: 0x04000A97 RID: 2711
		[Tooltip("Which hand is holding the weapon?")]
		public Recoil.Handedness handedness;

		// Token: 0x04000A98 RID: 2712
		[Tooltip("Check for 2-handed weapons.")]
		public bool twoHanded = true;

		// Token: 0x04000A99 RID: 2713
		[Tooltip("Weight curve for the recoil offsets. Recoil procedure is as long as this curve.")]
		public AnimationCurve recoilWeight;

		// Token: 0x04000A9A RID: 2714
		[Tooltip("How much is the magnitude randomized each time Recoil is called?")]
		public float magnitudeRandom = 0.1f;

		// Token: 0x04000A9B RID: 2715
		[Tooltip("How much is the rotation randomized each time Recoil is called?")]
		public Vector3 rotationRandom;

		// Token: 0x04000A9C RID: 2716
		[Tooltip("Rotating the primary hand bone for the recoil (in local space).")]
		public Vector3 handRotationOffset;

		// Token: 0x04000A9D RID: 2717
		[Tooltip("Time of blending in another recoil when doing automatic fire.")]
		public float blendTime;

		// Token: 0x04000A9E RID: 2718
		[Space(10f)]
		[Tooltip("FBBIK effector position offsets for the recoil (in aiming direction space).")]
		public Recoil.RecoilOffset[] offsets;

		// Token: 0x04000A9F RID: 2719
		[HideInInspector]
		public Quaternion rotationOffset = Quaternion.identity;

		// Token: 0x04000AA0 RID: 2720
		private float magnitudeMlp = 1f;

		// Token: 0x04000AA1 RID: 2721
		private float endTime = -1f;

		// Token: 0x04000AA2 RID: 2722
		private Quaternion handRotation;

		// Token: 0x04000AA3 RID: 2723
		private Quaternion secondaryHandRelativeRotation;

		// Token: 0x04000AA4 RID: 2724
		private Quaternion randomRotation;

		// Token: 0x04000AA5 RID: 2725
		private float length = 1f;

		// Token: 0x04000AA6 RID: 2726
		private bool initiated;

		// Token: 0x04000AA7 RID: 2727
		private float blendWeight;

		// Token: 0x04000AA8 RID: 2728
		private float w;

		// Token: 0x04000AA9 RID: 2729
		private Quaternion primaryHandRotation = Quaternion.identity;

		// Token: 0x04000AAA RID: 2730
		private bool handRotationsSet;

		// Token: 0x04000AAB RID: 2731
		private Vector3 aimIKAxis;

		// Token: 0x020002A5 RID: 677
		[Serializable]
		public class RecoilOffset
		{
			// Token: 0x06001313 RID: 4883 RVA: 0x000395AB File Offset: 0x000377AB
			public void Start()
			{
				if (this.additivity <= 0f)
				{
					return;
				}
				this.additiveOffset = Vector3.ClampMagnitude(this.lastOffset * this.additivity, this.maxAdditiveOffsetMag);
			}

			// Token: 0x06001314 RID: 4884 RVA: 0x000395E0 File Offset: 0x000377E0
			public void Apply(IKSolverFullBodyBiped solver, Quaternion rotation, float masterWeight, float length, float timeLeft)
			{
				this.additiveOffset = Vector3.Lerp(Vector3.zero, this.additiveOffset, timeLeft / length);
				this.lastOffset = rotation * (this.offset * masterWeight) + rotation * this.additiveOffset;
				foreach (Recoil.RecoilOffset.EffectorLink effectorLink in this.effectorLinks)
				{
					solver.GetEffector(effectorLink.effector).positionOffset += this.lastOffset * effectorLink.weight;
				}
			}

			// Token: 0x04000D70 RID: 3440
			[Tooltip("Offset vector for the associated effector when doing recoil.")]
			public Vector3 offset;

			// Token: 0x04000D71 RID: 3441
			[Tooltip("When firing before the last recoil has faded, how much of the current recoil offset will be maintained?")]
			[Range(0f, 1f)]
			public float additivity = 1f;

			// Token: 0x04000D72 RID: 3442
			[Tooltip("Max additive recoil for automatic fire.")]
			public float maxAdditiveOffsetMag = 0.2f;

			// Token: 0x04000D73 RID: 3443
			[Tooltip("Linking this recoil offset to FBBIK effectors.")]
			public Recoil.RecoilOffset.EffectorLink[] effectorLinks;

			// Token: 0x04000D74 RID: 3444
			private Vector3 additiveOffset;

			// Token: 0x04000D75 RID: 3445
			private Vector3 lastOffset;

			// Token: 0x020002C3 RID: 707
			[Serializable]
			public class EffectorLink
			{
				// Token: 0x04000E14 RID: 3604
				[Tooltip("Type of the FBBIK effector to use")]
				public FullBodyBipedEffector effector;

				// Token: 0x04000E15 RID: 3605
				[Tooltip("Weight of using this effector")]
				public float weight;
			}
		}

		// Token: 0x020002A6 RID: 678
		[Serializable]
		public enum Handedness
		{
			// Token: 0x04000D77 RID: 3447
			Right,
			// Token: 0x04000D78 RID: 3448
			Left
		}
	}
}
