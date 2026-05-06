using System;
using System.Collections.Generic;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001DD RID: 477
	[Serializable]
	public class InteractionEffector
	{
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x0001FAF5 File Offset: 0x0001DCF5
		// (set) Token: 0x06000DE0 RID: 3552 RVA: 0x0001FAFD File Offset: 0x0001DCFD
		public FullBodyBipedEffector effectorType { get; private set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000DE1 RID: 3553 RVA: 0x0001FB06 File Offset: 0x0001DD06
		// (set) Token: 0x06000DE2 RID: 3554 RVA: 0x0001FB0E File Offset: 0x0001DD0E
		public bool isPaused { get; private set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x0001FB17 File Offset: 0x0001DD17
		// (set) Token: 0x06000DE4 RID: 3556 RVA: 0x0001FB1F File Offset: 0x0001DD1F
		public InteractionObject interactionObject { get; private set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x0001FB28 File Offset: 0x0001DD28
		public bool inInteraction
		{
			get
			{
				return this.interactionObject != null;
			}
		}

		// Token: 0x06000DE6 RID: 3558 RVA: 0x0001FB36 File Offset: 0x0001DD36
		public InteractionEffector(FullBodyBipedEffector effectorType)
		{
			this.effectorType = effectorType;
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x0001FB50 File Offset: 0x0001DD50
		public void Initiate(InteractionSystem interactionSystem)
		{
			this.interactionSystem = interactionSystem;
			if (this.effector == null)
			{
				this.effector = interactionSystem.ik.solver.GetEffector(this.effectorType);
				this.poser = this.effector.bone.GetComponent<Poser>();
			}
			this.StoreDefaults();
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x0001FBA4 File Offset: 0x0001DDA4
		private void StoreDefaults()
		{
			this.defaultPositionWeight = this.interactionSystem.ik.solver.GetEffector(this.effectorType).positionWeight;
			this.defaultRotationWeight = this.interactionSystem.ik.solver.GetEffector(this.effectorType).rotationWeight;
			this.defaultPull = this.interactionSystem.ik.solver.GetChain(this.effectorType).pull;
			this.defaultReach = this.interactionSystem.ik.solver.GetChain(this.effectorType).reach;
			this.defaultPush = this.interactionSystem.ik.solver.GetChain(this.effectorType).push;
			this.defaultPushParent = this.interactionSystem.ik.solver.GetChain(this.effectorType).pushParent;
			this.defaultBendGoalWeight = this.interactionSystem.ik.solver.GetChain(this.effectorType).bendConstraint.weight;
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x0001FCC0 File Offset: 0x0001DEC0
		public bool ResetToDefaults(float speed)
		{
			if (this.inInteraction)
			{
				return false;
			}
			if (this.isPaused)
			{
				return false;
			}
			if (this.defaults)
			{
				return false;
			}
			this.resetTimer = Mathf.MoveTowards(this.resetTimer, 0f, Time.deltaTime * speed);
			if (this.effector.isEndEffector)
			{
				if (this.pullUsed)
				{
					this.interactionSystem.ik.solver.GetChain(this.effectorType).pull = Mathf.Lerp(this.defaultPull, this.interactionSystem.ik.solver.GetChain(this.effectorType).pull, this.resetTimer);
				}
				if (this.reachUsed)
				{
					this.interactionSystem.ik.solver.GetChain(this.effectorType).reach = Mathf.Lerp(this.defaultReach, this.interactionSystem.ik.solver.GetChain(this.effectorType).reach, this.resetTimer);
				}
				if (this.pushUsed)
				{
					this.interactionSystem.ik.solver.GetChain(this.effectorType).push = Mathf.Lerp(this.defaultPush, this.interactionSystem.ik.solver.GetChain(this.effectorType).push, this.resetTimer);
				}
				if (this.pushParentUsed)
				{
					this.interactionSystem.ik.solver.GetChain(this.effectorType).pushParent = Mathf.Lerp(this.defaultPushParent, this.interactionSystem.ik.solver.GetChain(this.effectorType).pushParent, this.resetTimer);
				}
				if (this.bendGoalWeightUsed)
				{
					this.interactionSystem.ik.solver.GetChain(this.effectorType).bendConstraint.weight = Mathf.Lerp(this.defaultBendGoalWeight, this.interactionSystem.ik.solver.GetChain(this.effectorType).bendConstraint.weight, this.resetTimer);
				}
			}
			if (this.positionWeightUsed)
			{
				this.effector.positionWeight = Mathf.Lerp(this.defaultPositionWeight, this.effector.positionWeight, this.resetTimer);
			}
			if (this.rotationWeightUsed)
			{
				this.effector.rotationWeight = Mathf.Lerp(this.defaultRotationWeight, this.effector.rotationWeight, this.resetTimer);
			}
			if (this.resetTimer <= 0f)
			{
				this.pullUsed = false;
				this.reachUsed = false;
				this.pushUsed = false;
				this.pushParentUsed = false;
				this.positionWeightUsed = false;
				this.rotationWeightUsed = false;
				this.bendGoalWeightUsed = false;
				this.defaults = true;
			}
			return true;
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x0001FF84 File Offset: 0x0001E184
		public bool Pause()
		{
			if (!this.inInteraction)
			{
				return false;
			}
			this.isPaused = true;
			this.pausePositionRelative = this.target.InverseTransformPoint(this.effector.position);
			this.pauseRotationRelative = Quaternion.Inverse(this.target.rotation) * this.effector.rotation;
			if (this.interactionSystem.OnInteractionPause != null)
			{
				this.interactionSystem.OnInteractionPause(this.effectorType, this.interactionObject);
			}
			return true;
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x0002000E File Offset: 0x0001E20E
		public bool Resume()
		{
			if (!this.inInteraction)
			{
				return false;
			}
			this.isPaused = false;
			if (this.interactionSystem.OnInteractionResume != null)
			{
				this.interactionSystem.OnInteractionResume(this.effectorType, this.interactionObject);
			}
			return true;
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x0002004C File Offset: 0x0001E24C
		public bool Start(InteractionObject interactionObject, string tag, float fadeInTime, bool interrupt)
		{
			if (!this.inInteraction)
			{
				this.effector.position = this.effector.bone.position;
				this.effector.rotation = this.effector.bone.rotation;
			}
			else
			{
				if (!interrupt)
				{
					return false;
				}
				this.defaults = false;
			}
			this.target = interactionObject.GetTarget(this.effectorType, tag);
			if (this.target == null)
			{
				return false;
			}
			this.interactionTarget = this.target.GetComponent<InteractionTarget>();
			this.interactionObject = interactionObject;
			if (this.interactionSystem.OnInteractionStart != null)
			{
				this.interactionSystem.OnInteractionStart(this.effectorType, interactionObject);
			}
			interactionObject.OnStartInteraction(this.interactionSystem);
			this.triggered.Clear();
			for (int i = 0; i < interactionObject.events.Length; i++)
			{
				this.triggered.Add(false);
			}
			if (this.poser != null)
			{
				if (this.poser.poseRoot == null)
				{
					this.poser.weight = 0f;
				}
				if (this.interactionTarget != null)
				{
					this.poser.poseRoot = this.target.transform;
				}
				else
				{
					this.poser.poseRoot = null;
				}
				this.poser.AutoMapping();
			}
			this.positionWeightUsed = interactionObject.CurveUsed(InteractionObject.WeightCurve.Type.PositionWeight);
			this.rotationWeightUsed = interactionObject.CurveUsed(InteractionObject.WeightCurve.Type.RotationWeight);
			this.pullUsed = interactionObject.CurveUsed(InteractionObject.WeightCurve.Type.Pull);
			this.reachUsed = interactionObject.CurveUsed(InteractionObject.WeightCurve.Type.Reach);
			this.pushUsed = interactionObject.CurveUsed(InteractionObject.WeightCurve.Type.Push);
			this.pushParentUsed = interactionObject.CurveUsed(InteractionObject.WeightCurve.Type.PushParent);
			this.bendGoalWeightUsed = interactionObject.CurveUsed(InteractionObject.WeightCurve.Type.BendGoalWeight);
			if (this.defaults)
			{
				this.StoreDefaults();
			}
			this.timer = 0f;
			this.weight = 0f;
			this.fadeInSpeed = ((fadeInTime > 0f) ? (1f / fadeInTime) : 1000f);
			this.length = interactionObject.length;
			this.isPaused = false;
			this.pickedUp = false;
			this.pickUpPosition = Vector3.zero;
			this.pickUpRotation = Quaternion.identity;
			if (this.interactionTarget != null)
			{
				this.interactionTarget.RotateTo(this.effector.bone.position);
			}
			this.started = true;
			return true;
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x000202A8 File Offset: 0x0001E4A8
		public void Update(Transform root, float speed)
		{
			if (!this.inInteraction)
			{
				if (this.started)
				{
					this.isPaused = false;
					this.pickedUp = false;
					this.defaults = false;
					this.resetTimer = 1f;
					this.started = false;
				}
				return;
			}
			if (this.interactionTarget != null && !this.interactionTarget.rotateOnce)
			{
				this.interactionTarget.RotateTo(this.effector.bone.position);
			}
			if (this.isPaused)
			{
				this.effector.position = this.target.TransformPoint(this.pausePositionRelative);
				this.effector.rotation = this.target.rotation * this.pauseRotationRelative;
				this.interactionObject.Apply(this.interactionSystem.ik.solver, this.effectorType, this.interactionTarget, this.timer, this.weight);
				return;
			}
			this.timer += Time.deltaTime * speed * ((this.interactionTarget != null) ? this.interactionTarget.interactionSpeedMlp : 1f);
			this.weight = Mathf.Clamp(this.weight + Time.deltaTime * this.fadeInSpeed * speed, 0f, 1f);
			bool flag = false;
			bool flag2 = false;
			this.TriggerUntriggeredEvents(true, out flag, out flag2);
			Vector3 vector = (this.pickedUp ? this.pickUpPosition : this.target.position);
			Quaternion quaternion = (this.pickedUp ? this.pickUpRotation : this.target.rotation);
			this.effector.position = Vector3.Lerp(this.effector.bone.position, vector, this.weight);
			this.effector.rotation = Quaternion.Lerp(this.effector.bone.rotation, quaternion, this.weight);
			this.interactionObject.Apply(this.interactionSystem.ik.solver, this.effectorType, this.interactionTarget, this.timer, this.weight);
			if (flag)
			{
				this.PickUp(root);
			}
			if (flag2)
			{
				this.Pause();
			}
			float value = this.interactionObject.GetValue(InteractionObject.WeightCurve.Type.PoserWeight, this.interactionTarget, this.timer);
			if (this.poser != null)
			{
				this.poser.weight = Mathf.Lerp(this.poser.weight, value, this.weight);
			}
			else if (value > 0f)
			{
				Warning.Log(string.Concat(new string[]
				{
					"InteractionObject ",
					this.interactionObject.name,
					" has a curve/multipler for Poser Weight, but the bone of effector ",
					this.effectorType.ToString(),
					" has no HandPoser/GenericPoser attached."
				}), this.effector.bone, false);
			}
			if (this.timer >= this.length)
			{
				this.Stop();
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x0002059D File Offset: 0x0001E79D
		public float progress
		{
			get
			{
				if (!this.inInteraction)
				{
					return 0f;
				}
				if (this.length == 0f)
				{
					return 0f;
				}
				return this.timer / this.length;
			}
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x000205D0 File Offset: 0x0001E7D0
		private void TriggerUntriggeredEvents(bool checkTime, out bool pickUp, out bool pause)
		{
			pickUp = false;
			pause = false;
			for (int i = 0; i < this.triggered.Count; i++)
			{
				if (!this.triggered[i] && (!checkTime || this.interactionObject.events[i].time < this.timer))
				{
					this.interactionObject.events[i].Activate(this.effector.bone);
					if (this.interactionObject.events[i].pickUp)
					{
						if (this.timer >= this.interactionObject.events[i].time)
						{
							this.timer = this.interactionObject.events[i].time;
						}
						pickUp = true;
					}
					if (this.interactionObject.events[i].pause)
					{
						if (this.timer >= this.interactionObject.events[i].time)
						{
							this.timer = this.interactionObject.events[i].time;
						}
						pause = true;
					}
					if (this.interactionSystem.OnInteractionEvent != null)
					{
						this.interactionSystem.OnInteractionEvent(this.effectorType, this.interactionObject, this.interactionObject.events[i]);
					}
					this.triggered[i] = true;
				}
			}
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x00020724 File Offset: 0x0001E924
		private void PickUp(Transform root)
		{
			this.pickUpPosition = this.effector.position;
			this.pickUpRotation = this.effector.rotation;
			this.pickUpOnPostFBBIK = true;
			this.pickedUp = true;
			Rigidbody component = this.interactionObject.targetsRoot.GetComponent<Rigidbody>();
			if (component != null)
			{
				if (!component.isKinematic)
				{
					component.isKinematic = true;
				}
				Collider component2 = root.GetComponent<Collider>();
				if (component2 != null)
				{
					foreach (Collider collider in this.interactionObject.targetsRoot.GetComponentsInChildren<Collider>())
					{
						if (!collider.isTrigger && collider.enabled)
						{
							Physics.IgnoreCollision(component2, collider);
						}
					}
				}
			}
			if (this.interactionSystem.OnInteractionPickUp != null)
			{
				this.interactionSystem.OnInteractionPickUp(this.effectorType, this.interactionObject);
			}
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x00020804 File Offset: 0x0001EA04
		public bool Stop()
		{
			if (!this.inInteraction)
			{
				return false;
			}
			bool flag = false;
			bool flag2 = false;
			this.TriggerUntriggeredEvents(false, out flag, out flag2);
			if (this.interactionSystem.OnInteractionStop != null)
			{
				this.interactionSystem.OnInteractionStop(this.effectorType, this.interactionObject);
			}
			if (this.interactionTarget != null)
			{
				this.interactionTarget.ResetRotation();
			}
			this.interactionObject = null;
			this.weight = 0f;
			this.timer = 0f;
			this.isPaused = false;
			this.target = null;
			this.defaults = false;
			this.resetTimer = 1f;
			if (this.poser != null && !this.pickedUp)
			{
				this.poser.weight = 0f;
			}
			this.pickedUp = false;
			this.started = false;
			return true;
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x000208E0 File Offset: 0x0001EAE0
		public void OnPostFBBIK()
		{
			if (!this.inInteraction)
			{
				return;
			}
			float num = this.interactionObject.GetValue(InteractionObject.WeightCurve.Type.RotateBoneWeight, this.interactionTarget, this.timer) * this.weight;
			if (num > 0f)
			{
				Quaternion quaternion = (this.pickedUp ? this.pickUpRotation : this.effector.rotation);
				Quaternion quaternion2 = Quaternion.Slerp(this.effector.bone.rotation, quaternion, num * num);
				this.effector.bone.localRotation = Quaternion.Inverse(this.effector.bone.parent.rotation) * quaternion2;
			}
			if (this.pickUpOnPostFBBIK)
			{
				Vector3 position = this.effector.bone.position;
				this.effector.bone.position = this.pickUpPosition;
				this.interactionObject.targetsRoot.parent = this.effector.bone;
				this.effector.bone.position = position;
				this.pickUpOnPostFBBIK = false;
			}
		}

		// Token: 0x040009C8 RID: 2504
		private Poser poser;

		// Token: 0x040009C9 RID: 2505
		private IKEffector effector;

		// Token: 0x040009CA RID: 2506
		private float timer;

		// Token: 0x040009CB RID: 2507
		private float length;

		// Token: 0x040009CC RID: 2508
		private float weight;

		// Token: 0x040009CD RID: 2509
		private float fadeInSpeed;

		// Token: 0x040009CE RID: 2510
		private float defaultPositionWeight;

		// Token: 0x040009CF RID: 2511
		private float defaultRotationWeight;

		// Token: 0x040009D0 RID: 2512
		private float defaultPull;

		// Token: 0x040009D1 RID: 2513
		private float defaultReach;

		// Token: 0x040009D2 RID: 2514
		private float defaultPush;

		// Token: 0x040009D3 RID: 2515
		private float defaultPushParent;

		// Token: 0x040009D4 RID: 2516
		private float defaultBendGoalWeight;

		// Token: 0x040009D5 RID: 2517
		private float resetTimer;

		// Token: 0x040009D6 RID: 2518
		private bool positionWeightUsed;

		// Token: 0x040009D7 RID: 2519
		private bool rotationWeightUsed;

		// Token: 0x040009D8 RID: 2520
		private bool pullUsed;

		// Token: 0x040009D9 RID: 2521
		private bool reachUsed;

		// Token: 0x040009DA RID: 2522
		private bool pushUsed;

		// Token: 0x040009DB RID: 2523
		private bool pushParentUsed;

		// Token: 0x040009DC RID: 2524
		private bool bendGoalWeightUsed;

		// Token: 0x040009DD RID: 2525
		private bool pickedUp;

		// Token: 0x040009DE RID: 2526
		private bool defaults;

		// Token: 0x040009DF RID: 2527
		private bool pickUpOnPostFBBIK;

		// Token: 0x040009E0 RID: 2528
		private Vector3 pickUpPosition;

		// Token: 0x040009E1 RID: 2529
		private Vector3 pausePositionRelative;

		// Token: 0x040009E2 RID: 2530
		private Quaternion pickUpRotation;

		// Token: 0x040009E3 RID: 2531
		private Quaternion pauseRotationRelative;

		// Token: 0x040009E4 RID: 2532
		private InteractionTarget interactionTarget;

		// Token: 0x040009E5 RID: 2533
		private Transform target;

		// Token: 0x040009E6 RID: 2534
		private List<bool> triggered = new List<bool>();

		// Token: 0x040009E7 RID: 2535
		private InteractionSystem interactionSystem;

		// Token: 0x040009E8 RID: 2536
		private bool started;
	}
}
