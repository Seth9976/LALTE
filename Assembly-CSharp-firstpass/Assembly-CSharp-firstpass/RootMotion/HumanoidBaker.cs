using System;
using UnityEngine;
using UnityEngine.Playables;

namespace RootMotion
{
	// Token: 0x0200018F RID: 399
	public class HumanoidBaker : Baker
	{
		// Token: 0x06000A97 RID: 2711 RVA: 0x0000A0C8 File Offset: 0x000082C8
		private void Awake()
		{
			this.animator = base.GetComponent<Animator>();
			this.director = base.GetComponent<PlayableDirector>();
			if (this.mode == Baker.Mode.AnimationStates || this.mode == Baker.Mode.AnimationClips)
			{
				if (this.animator == null || !this.animator.isHuman)
				{
					Debug.LogError("HumanoidBaker GameObject does not have a Humanoid Animator component, can not bake.");
					base.enabled = false;
					return;
				}
				this.animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			}
			else if (this.mode == Baker.Mode.PlayableDirector && this.director == null)
			{
				Debug.LogError("HumanoidBaker GameObject does not have a PlayableDirector component, can not bake.");
			}
			this.muscles = new float[HumanTrait.MuscleCount];
			this.bakerMuscles = new BakerMuscle[HumanTrait.MuscleCount];
			for (int i = 0; i < this.bakerMuscles.Length; i++)
			{
				this.bakerMuscles[i] = new BakerMuscle(i);
			}
			this.rootQT = new BakerHumanoidQT("Root");
			this.leftFootQT = new BakerHumanoidQT(this.animator.GetBoneTransform(HumanBodyBones.LeftFoot), AvatarIKGoal.LeftFoot, "LeftFoot");
			this.rightFootQT = new BakerHumanoidQT(this.animator.GetBoneTransform(HumanBodyBones.RightFoot), AvatarIKGoal.RightFoot, "RightFoot");
			this.leftHandQT = new BakerHumanoidQT(this.animator.GetBoneTransform(HumanBodyBones.LeftHand), AvatarIKGoal.LeftHand, "LeftHand");
			this.rightHandQT = new BakerHumanoidQT(this.animator.GetBoneTransform(HumanBodyBones.RightHand), AvatarIKGoal.RightHand, "RightHand");
			this.handler = new HumanPoseHandler(this.animator.avatar, this.animator.transform);
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x0000A242 File Offset: 0x00008442
		protected override Transform GetCharacterRoot()
		{
			return this.animator.transform;
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x0000A250 File Offset: 0x00008450
		protected override void OnStartBaking()
		{
			this.rootQT.Reset();
			this.leftFootQT.Reset();
			this.rightFootQT.Reset();
			this.leftHandQT.Reset();
			this.rightHandQT.Reset();
			for (int i = 0; i < this.bakerMuscles.Length; i++)
			{
				this.bakerMuscles[i].Reset();
			}
			this.mN = this.muscleFrameRateDiv;
			this.lastBodyRotation = Quaternion.identity;
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x0000A2CC File Offset: 0x000084CC
		protected override void OnSetLoopFrame(float time)
		{
			for (int i = 0; i < this.bakerMuscles.Length; i++)
			{
				this.bakerMuscles[i].SetLoopFrame(time);
			}
			this.rootQT.MoveLastKeyframes(time);
			this.leftFootQT.SetLoopFrame(time);
			this.rightFootQT.SetLoopFrame(time);
			this.leftHandQT.SetLoopFrame(time);
			this.rightHandQT.SetLoopFrame(time);
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x0000A338 File Offset: 0x00008538
		protected override void OnSetCurves(ref AnimationClip clip)
		{
			float time = this.bakerMuscles[0].curve.keys[this.bakerMuscles[0].curve.keys.Length - 1].time;
			float num = ((this.mode != Baker.Mode.Realtime) ? (base.clipLength / time) : 1f);
			for (int i = 0; i < this.bakerMuscles.Length; i++)
			{
				this.bakerMuscles[i].SetCurves(ref clip, this.keyReductionError, num);
			}
			this.rootQT.SetCurves(ref clip, this.IKKeyReductionError, num);
			this.leftFootQT.SetCurves(ref clip, this.IKKeyReductionError, num);
			this.rightFootQT.SetCurves(ref clip, this.IKKeyReductionError, num);
			if (this.bakeHandIK)
			{
				this.leftHandQT.SetCurves(ref clip, this.IKKeyReductionError, num);
				this.rightHandQT.SetCurves(ref clip, this.IKKeyReductionError, num);
			}
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x0000A420 File Offset: 0x00008620
		protected override void OnSetKeyframes(float time, bool lastFrame)
		{
			this.mN++;
			bool flag = true;
			if (this.mN < this.muscleFrameRateDiv && !lastFrame)
			{
				flag = false;
			}
			if (this.mN >= this.muscleFrameRateDiv)
			{
				this.mN = 0;
			}
			this.UpdateHumanPose();
			if (flag)
			{
				for (int i = 0; i < this.bakerMuscles.Length; i++)
				{
					this.bakerMuscles[i].SetKeyframe(time, this.muscles);
				}
			}
			this.rootQT.SetKeyframes(time, this.bodyPosition, this.bodyRotation);
			Vector3 vector = this.bodyPosition * this.animator.humanScale;
			this.leftFootQT.SetIKKeyframes(time, this.animator.avatar, this.animator.humanScale, vector, this.bodyRotation);
			this.rightFootQT.SetIKKeyframes(time, this.animator.avatar, this.animator.humanScale, vector, this.bodyRotation);
			this.leftHandQT.SetIKKeyframes(time, this.animator.avatar, this.animator.humanScale, vector, this.bodyRotation);
			this.rightHandQT.SetIKKeyframes(time, this.animator.avatar, this.animator.humanScale, vector, this.bodyRotation);
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x0000A568 File Offset: 0x00008768
		private void UpdateHumanPose()
		{
			this.handler.GetHumanPose(ref this.pose);
			this.bodyPosition = this.pose.bodyPosition;
			this.bodyRotation = this.pose.bodyRotation;
			this.bodyRotation = BakerUtilities.EnsureQuaternionContinuity(this.lastBodyRotation, this.bodyRotation);
			this.lastBodyRotation = this.bodyRotation;
			for (int i = 0; i < this.pose.muscles.Length; i++)
			{
				this.muscles[i] = this.pose.muscles[i];
			}
		}

		// Token: 0x04000758 RID: 1880
		[Tooltip("Should the hand IK curves be added to the animation? Disable this if the original hand positions are not important when using the clip on another character via Humanoid retargeting.")]
		public bool bakeHandIK = true;

		// Token: 0x04000759 RID: 1881
		[Tooltip("Max keyframe reduction error for the Root.Q/T, LeftFoot IK and RightFoot IK channels. Having a larger error value for 'Key Reduction Error' and a smaller one for this enables you to optimize clip data size without the floating feet effect by enabling 'Foot IK' in the Animator.")]
		[Range(0f, 0.1f)]
		public float IKKeyReductionError;

		// Token: 0x0400075A RID: 1882
		[Tooltip("Frame rate divider for the muscle curves. If you have 'Frame Rate' set to 30, and this value set to 3, the muscle curves will be baked at 10 fps. Only the Root Q/T and Hand and Foot IK curves will be baked at 30. This enables you to optimize clip data size without the floating feet effect by enabling 'Foot IK' in the Animator.")]
		[Range(1f, 9f)]
		public int muscleFrameRateDiv = 1;

		// Token: 0x0400075B RID: 1883
		private BakerMuscle[] bakerMuscles;

		// Token: 0x0400075C RID: 1884
		private BakerHumanoidQT rootQT;

		// Token: 0x0400075D RID: 1885
		private BakerHumanoidQT leftFootQT;

		// Token: 0x0400075E RID: 1886
		private BakerHumanoidQT rightFootQT;

		// Token: 0x0400075F RID: 1887
		private BakerHumanoidQT leftHandQT;

		// Token: 0x04000760 RID: 1888
		private BakerHumanoidQT rightHandQT;

		// Token: 0x04000761 RID: 1889
		private float[] muscles = new float[0];

		// Token: 0x04000762 RID: 1890
		private HumanPose pose;

		// Token: 0x04000763 RID: 1891
		private HumanPoseHandler handler;

		// Token: 0x04000764 RID: 1892
		private Vector3 bodyPosition;

		// Token: 0x04000765 RID: 1893
		private Quaternion bodyRotation = Quaternion.identity;

		// Token: 0x04000766 RID: 1894
		private int mN;

		// Token: 0x04000767 RID: 1895
		private Quaternion lastBodyRotation = Quaternion.identity;
	}
}
