using System;
using UnityEngine;
using UnityEngine.Events;

namespace RootMotion.FinalIK
{
	// Token: 0x020001DF RID: 479
	[HelpURL("https://www.youtube.com/watch?v=r5jiZnsDH3M")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Interaction System/Interaction Object")]
	public class InteractionObject : MonoBehaviour
	{
		// Token: 0x06000DF9 RID: 3577 RVA: 0x00020CE9 File Offset: 0x0001EEE9
		[ContextMenu("User Manual")]
		private void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page10.html");
		}

		// Token: 0x06000DFA RID: 3578 RVA: 0x00020CF5 File Offset: 0x0001EEF5
		[ContextMenu("Scrpt Reference")]
		private void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_interaction_object.html");
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x00020D01 File Offset: 0x0001EF01
		[ContextMenu("TUTORIAL VIDEO (PART 1: BASICS)")]
		private void OpenTutorial1()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=r5jiZnsDH3M");
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x00020D0D File Offset: 0x0001EF0D
		[ContextMenu("TUTORIAL VIDEO (PART 2: PICKING UP...)")]
		private void OpenTutorial2()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=eP9-zycoHLk");
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x00020D19 File Offset: 0x0001EF19
		[ContextMenu("TUTORIAL VIDEO (PART 3: ANIMATION)")]
		private void OpenTutorial3()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=sQfB2RcT1T4&index=14&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6");
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x00020D25 File Offset: 0x0001EF25
		[ContextMenu("TUTORIAL VIDEO (PART 4: TRIGGERS)")]
		private void OpenTutorial4()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=-TDZpNjt2mk&index=15&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6");
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x00020D31 File Offset: 0x0001EF31
		[ContextMenu("Support Group")]
		private void SupportGroup()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x00020D3D File Offset: 0x0001EF3D
		[ContextMenu("Asset Store Thread")]
		private void ASThread()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000E01 RID: 3585 RVA: 0x00020D49 File Offset: 0x0001EF49
		// (set) Token: 0x06000E02 RID: 3586 RVA: 0x00020D51 File Offset: 0x0001EF51
		public float length { get; private set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000E03 RID: 3587 RVA: 0x00020D5A File Offset: 0x0001EF5A
		// (set) Token: 0x06000E04 RID: 3588 RVA: 0x00020D62 File Offset: 0x0001EF62
		public InteractionSystem lastUsedInteractionSystem { get; private set; }

		// Token: 0x06000E05 RID: 3589 RVA: 0x00020D6C File Offset: 0x0001EF6C
		public void Initiate()
		{
			for (int i = 0; i < this.weightCurves.Length; i++)
			{
				if (this.weightCurves[i].curve.length > 0)
				{
					float time = this.weightCurves[i].curve.keys[this.weightCurves[i].curve.length - 1].time;
					this.length = Mathf.Clamp(this.length, time, this.length);
				}
			}
			for (int j = 0; j < this.events.Length; j++)
			{
				this.length = Mathf.Clamp(this.length, this.events[j].time, this.length);
			}
			this.targets = this.targetsRoot.GetComponentsInChildren<InteractionTarget>();
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000E06 RID: 3590 RVA: 0x00020E32 File Offset: 0x0001F032
		public Transform lookAtTarget
		{
			get
			{
				if (this.otherLookAtTarget != null)
				{
					return this.otherLookAtTarget;
				}
				return base.transform;
			}
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x00020E50 File Offset: 0x0001F050
		public InteractionTarget GetTarget(FullBodyBipedEffector effectorType, InteractionSystem interactionSystem)
		{
			if (interactionSystem.tag == string.Empty || interactionSystem.tag == "")
			{
				foreach (InteractionTarget interactionTarget in this.targets)
				{
					if (interactionTarget.effectorType == effectorType)
					{
						return interactionTarget;
					}
				}
				return null;
			}
			foreach (InteractionTarget interactionTarget2 in this.targets)
			{
				if (interactionTarget2.effectorType == effectorType && interactionTarget2.tag == interactionSystem.tag)
				{
					return interactionTarget2;
				}
			}
			return null;
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x00020EE0 File Offset: 0x0001F0E0
		public bool CurveUsed(InteractionObject.WeightCurve.Type type)
		{
			InteractionObject.WeightCurve[] array = this.weightCurves;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].type == type)
				{
					return true;
				}
			}
			InteractionObject.Multiplier[] array2 = this.multipliers;
			for (int i = 0; i < array2.Length; i++)
			{
				if (array2[i].result == type)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x00020F32 File Offset: 0x0001F132
		public InteractionTarget[] GetTargets()
		{
			return this.targets;
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x00020F3C File Offset: 0x0001F13C
		public Transform GetTarget(FullBodyBipedEffector effectorType, string tag)
		{
			if (tag == string.Empty || tag == "")
			{
				return this.GetTarget(effectorType);
			}
			for (int i = 0; i < this.targets.Length; i++)
			{
				if (this.targets[i].effectorType == effectorType && this.targets[i].tag == tag)
				{
					return this.targets[i].transform;
				}
			}
			return base.transform;
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x00020FB7 File Offset: 0x0001F1B7
		public void OnStartInteraction(InteractionSystem interactionSystem)
		{
			this.lastUsedInteractionSystem = interactionSystem;
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x00020FC0 File Offset: 0x0001F1C0
		public void Apply(IKSolverFullBodyBiped solver, FullBodyBipedEffector effector, InteractionTarget target, float timer, float weight)
		{
			for (int i = 0; i < this.weightCurves.Length; i++)
			{
				float num = ((target == null) ? 1f : target.GetValue(this.weightCurves[i].type));
				this.Apply(solver, effector, this.weightCurves[i].type, this.weightCurves[i].GetValue(timer), weight * num);
			}
			for (int j = 0; j < this.multipliers.Length; j++)
			{
				if (this.multipliers[j].curve == this.multipliers[j].result && !Warning.logged)
				{
					Warning.Log("InteractionObject Multiplier 'Curve' " + this.multipliers[j].curve.ToString() + "and 'Result' are the same.", base.transform, false);
				}
				int weightCurveIndex = this.GetWeightCurveIndex(this.multipliers[j].curve);
				if (weightCurveIndex != -1)
				{
					float num2 = ((target == null) ? 1f : target.GetValue(this.multipliers[j].result));
					this.Apply(solver, effector, this.multipliers[j].result, this.multipliers[j].GetValue(this.weightCurves[weightCurveIndex], timer), weight * num2);
				}
				else if (!Warning.logged)
				{
					Warning.Log("InteractionObject Multiplier curve " + this.multipliers[j].curve.ToString() + "does not exist.", base.transform, false);
				}
			}
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x00021148 File Offset: 0x0001F348
		public float GetValue(InteractionObject.WeightCurve.Type weightCurveType, InteractionTarget target, float timer)
		{
			int weightCurveIndex = this.GetWeightCurveIndex(weightCurveType);
			if (weightCurveIndex != -1)
			{
				float num = ((target == null) ? 1f : target.GetValue(weightCurveType));
				return this.weightCurves[weightCurveIndex].GetValue(timer) * num;
			}
			for (int i = 0; i < this.multipliers.Length; i++)
			{
				if (this.multipliers[i].result == weightCurveType)
				{
					int weightCurveIndex2 = this.GetWeightCurveIndex(this.multipliers[i].curve);
					if (weightCurveIndex2 != -1)
					{
						float num2 = ((target == null) ? 1f : target.GetValue(this.multipliers[i].result));
						return this.multipliers[i].GetValue(this.weightCurves[weightCurveIndex2], timer) * num2;
					}
				}
			}
			return 0f;
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x00021209 File Offset: 0x0001F409
		public Transform targetsRoot
		{
			get
			{
				if (this.otherTargetsRoot != null)
				{
					return this.otherTargetsRoot;
				}
				return base.transform;
			}
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x00021226 File Offset: 0x0001F426
		private void Start()
		{
			this.Initiate();
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x00021230 File Offset: 0x0001F430
		private void Apply(IKSolverFullBodyBiped solver, FullBodyBipedEffector effector, InteractionObject.WeightCurve.Type type, float value, float weight)
		{
			switch (type)
			{
			case InteractionObject.WeightCurve.Type.PositionWeight:
				solver.GetEffector(effector).positionWeight = Mathf.Lerp(solver.GetEffector(effector).positionWeight, value, weight);
				return;
			case InteractionObject.WeightCurve.Type.RotationWeight:
				solver.GetEffector(effector).rotationWeight = Mathf.Lerp(solver.GetEffector(effector).rotationWeight, value, weight);
				return;
			case InteractionObject.WeightCurve.Type.PositionOffsetX:
				solver.GetEffector(effector).position += ((this.positionOffsetSpace != null) ? this.positionOffsetSpace.rotation : solver.GetRoot().rotation) * Vector3.right * value * weight;
				return;
			case InteractionObject.WeightCurve.Type.PositionOffsetY:
				solver.GetEffector(effector).position += ((this.positionOffsetSpace != null) ? this.positionOffsetSpace.rotation : solver.GetRoot().rotation) * Vector3.up * value * weight;
				return;
			case InteractionObject.WeightCurve.Type.PositionOffsetZ:
				solver.GetEffector(effector).position += ((this.positionOffsetSpace != null) ? this.positionOffsetSpace.rotation : solver.GetRoot().rotation) * Vector3.forward * value * weight;
				return;
			case InteractionObject.WeightCurve.Type.Pull:
				solver.GetChain(effector).pull = Mathf.Lerp(solver.GetChain(effector).pull, value, weight);
				return;
			case InteractionObject.WeightCurve.Type.Reach:
				solver.GetChain(effector).reach = Mathf.Lerp(solver.GetChain(effector).reach, value, weight);
				return;
			case InteractionObject.WeightCurve.Type.RotateBoneWeight:
			case InteractionObject.WeightCurve.Type.PoserWeight:
				return;
			case InteractionObject.WeightCurve.Type.Push:
				solver.GetChain(effector).push = Mathf.Lerp(solver.GetChain(effector).push, value, weight);
				return;
			case InteractionObject.WeightCurve.Type.PushParent:
				solver.GetChain(effector).pushParent = Mathf.Lerp(solver.GetChain(effector).pushParent, value, weight);
				return;
			case InteractionObject.WeightCurve.Type.BendGoalWeight:
				solver.GetChain(effector).bendConstraint.weight = Mathf.Lerp(solver.GetChain(effector).bendConstraint.weight, value, weight);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x00021470 File Offset: 0x0001F670
		private Transform GetTarget(FullBodyBipedEffector effectorType)
		{
			for (int i = 0; i < this.targets.Length; i++)
			{
				if (this.targets[i].effectorType == effectorType)
				{
					return this.targets[i].transform;
				}
			}
			return base.transform;
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x000214B4 File Offset: 0x0001F6B4
		private int GetWeightCurveIndex(InteractionObject.WeightCurve.Type weightCurveType)
		{
			for (int i = 0; i < this.weightCurves.Length; i++)
			{
				if (this.weightCurves[i].type == weightCurveType)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x000214E8 File Offset: 0x0001F6E8
		private int GetMultiplierIndex(InteractionObject.WeightCurve.Type weightCurveType)
		{
			for (int i = 0; i < this.multipliers.Length; i++)
			{
				if (this.multipliers[i].result == weightCurveType)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x040009F1 RID: 2545
		[Tooltip("If the Interaction System has a 'Look At' LookAtIK component assigned, will use it to make the character look at the specified Transform. If unassigned, will look at this GameObject.")]
		public Transform otherLookAtTarget;

		// Token: 0x040009F2 RID: 2546
		[Tooltip("The root Transform of the InteractionTargets. If null, will use this GameObject. GetComponentsInChildren<InteractionTarget>() will be used at initiation to find all InteractionTargets associated with this InteractionObject.")]
		public Transform otherTargetsRoot;

		// Token: 0x040009F3 RID: 2547
		[Tooltip("If assigned, all PositionOffset channels will be applied in the rotation space of this Transform. If not, they will be in the rotation space of the character.")]
		public Transform positionOffsetSpace;

		// Token: 0x040009F4 RID: 2548
		public InteractionObject.WeightCurve[] weightCurves;

		// Token: 0x040009F5 RID: 2549
		public InteractionObject.Multiplier[] multipliers;

		// Token: 0x040009F6 RID: 2550
		public InteractionObject.InteractionEvent[] events;

		// Token: 0x040009F9 RID: 2553
		private InteractionTarget[] targets = new InteractionTarget[0];

		// Token: 0x02000285 RID: 645
		[Serializable]
		public class InteractionEvent
		{
			// Token: 0x0600128B RID: 4747 RVA: 0x00037608 File Offset: 0x00035808
			public void Activate(Transform t)
			{
				this.unityEvent.Invoke();
				InteractionObject.AnimatorEvent[] array = this.animations;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Activate(this.pickUp);
				}
				InteractionObject.Message[] array2 = this.messages;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].Send(t);
				}
			}

			// Token: 0x04000CD1 RID: 3281
			[Tooltip("The time of the event since interaction start.")]
			public float time;

			// Token: 0x04000CD2 RID: 3282
			[Tooltip("If true, the interaction will be paused on this event. The interaction can be resumed by InteractionSystem.ResumeInteraction() or InteractionSystem.ResumeAll;")]
			public bool pause;

			// Token: 0x04000CD3 RID: 3283
			[Tooltip("If true, the object will be parented to the effector bone on this event. Note that picking up like this can be done by only a single effector at a time. If you wish to pick up an object with both hands, see the Interaction PickUp2Handed demo scene.")]
			public bool pickUp;

			// Token: 0x04000CD4 RID: 3284
			[Tooltip("The animations called on this event.")]
			public InteractionObject.AnimatorEvent[] animations;

			// Token: 0x04000CD5 RID: 3285
			[Tooltip("The messages sent on this event using GameObject.SendMessage().")]
			public InteractionObject.Message[] messages;

			// Token: 0x04000CD6 RID: 3286
			[Tooltip("The UnityEvent to invoke on this event.")]
			public UnityEvent unityEvent;
		}

		// Token: 0x02000286 RID: 646
		[Serializable]
		public class Message
		{
			// Token: 0x0600128D RID: 4749 RVA: 0x0003766C File Offset: 0x0003586C
			public void Send(Transform t)
			{
				if (this.recipient == null)
				{
					return;
				}
				if (this.function == string.Empty || this.function == "")
				{
					return;
				}
				this.recipient.SendMessage(this.function, t, SendMessageOptions.RequireReceiver);
			}

			// Token: 0x04000CD7 RID: 3287
			[Tooltip("The name of the function called.")]
			public string function;

			// Token: 0x04000CD8 RID: 3288
			[Tooltip("The recipient game object.")]
			public GameObject recipient;

			// Token: 0x04000CD9 RID: 3289
			private const string empty = "";
		}

		// Token: 0x02000287 RID: 647
		[Serializable]
		public class AnimatorEvent
		{
			// Token: 0x0600128F RID: 4751 RVA: 0x000376C8 File Offset: 0x000358C8
			public void Activate(bool pickUp)
			{
				if (this.animator != null)
				{
					if (pickUp)
					{
						this.animator.applyRootMotion = false;
					}
					this.Activate(this.animator);
				}
				if (this.animation != null)
				{
					this.Activate(this.animation);
				}
			}

			// Token: 0x06001290 RID: 4752 RVA: 0x00037718 File Offset: 0x00035918
			private void Activate(Animator animator)
			{
				if (this.animationState == "")
				{
					return;
				}
				if (this.resetNormalizedTime)
				{
					animator.CrossFade(this.animationState, this.crossfadeTime, this.layer, 0f);
					return;
				}
				animator.CrossFade(this.animationState, this.crossfadeTime, this.layer);
			}

			// Token: 0x06001291 RID: 4753 RVA: 0x00037778 File Offset: 0x00035978
			private void Activate(Animation animation)
			{
				if (this.animationState == "")
				{
					return;
				}
				if (this.resetNormalizedTime)
				{
					animation[this.animationState].normalizedTime = 0f;
				}
				animation[this.animationState].layer = this.layer;
				animation.CrossFade(this.animationState, this.crossfadeTime);
			}

			// Token: 0x04000CDA RID: 3290
			[Tooltip("The Animator component that will receive the AnimatorEvents.")]
			public Animator animator;

			// Token: 0x04000CDB RID: 3291
			[Tooltip("The Animation component that will receive the AnimatorEvents (Legacy).")]
			public Animation animation;

			// Token: 0x04000CDC RID: 3292
			[Tooltip("The name of the animation state.")]
			public string animationState;

			// Token: 0x04000CDD RID: 3293
			[Tooltip("The crossfading time.")]
			public float crossfadeTime = 0.3f;

			// Token: 0x04000CDE RID: 3294
			[Tooltip("The layer of the animation state (if using Legacy, the animation state will be forced to this layer).")]
			public int layer;

			// Token: 0x04000CDF RID: 3295
			[Tooltip("Should the animation always start from 0 normalized time?")]
			public bool resetNormalizedTime;

			// Token: 0x04000CE0 RID: 3296
			private const string empty = "";
		}

		// Token: 0x02000288 RID: 648
		[Serializable]
		public class WeightCurve
		{
			// Token: 0x06001293 RID: 4755 RVA: 0x000377F2 File Offset: 0x000359F2
			public float GetValue(float timer)
			{
				return this.curve.Evaluate(timer);
			}

			// Token: 0x04000CE1 RID: 3297
			[Tooltip("The type of the curve (InteractionObject.WeightCurve.Type).")]
			public InteractionObject.WeightCurve.Type type;

			// Token: 0x04000CE2 RID: 3298
			[Tooltip("The weight curve.")]
			public AnimationCurve curve;

			// Token: 0x020002BA RID: 698
			[Serializable]
			public enum Type
			{
				// Token: 0x04000DF0 RID: 3568
				PositionWeight,
				// Token: 0x04000DF1 RID: 3569
				RotationWeight,
				// Token: 0x04000DF2 RID: 3570
				PositionOffsetX,
				// Token: 0x04000DF3 RID: 3571
				PositionOffsetY,
				// Token: 0x04000DF4 RID: 3572
				PositionOffsetZ,
				// Token: 0x04000DF5 RID: 3573
				Pull,
				// Token: 0x04000DF6 RID: 3574
				Reach,
				// Token: 0x04000DF7 RID: 3575
				RotateBoneWeight,
				// Token: 0x04000DF8 RID: 3576
				Push,
				// Token: 0x04000DF9 RID: 3577
				PushParent,
				// Token: 0x04000DFA RID: 3578
				PoserWeight,
				// Token: 0x04000DFB RID: 3579
				BendGoalWeight
			}
		}

		// Token: 0x02000289 RID: 649
		[Serializable]
		public class Multiplier
		{
			// Token: 0x06001295 RID: 4757 RVA: 0x00037808 File Offset: 0x00035A08
			public float GetValue(InteractionObject.WeightCurve weightCurve, float timer)
			{
				return weightCurve.GetValue(timer) * this.multiplier;
			}

			// Token: 0x04000CE3 RID: 3299
			[Tooltip("The curve type to multiply.")]
			public InteractionObject.WeightCurve.Type curve;

			// Token: 0x04000CE4 RID: 3300
			[Tooltip("The multiplier of the curve's value.")]
			public float multiplier = 1f;

			// Token: 0x04000CE5 RID: 3301
			[Tooltip("The resulting value will be applied to this channel.")]
			public InteractionObject.WeightCurve.Type result;
		}
	}
}
