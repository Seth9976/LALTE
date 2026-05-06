using System;
using System.Collections;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001E6 RID: 486
	[RequireComponent(typeof(Animator))]
	public class RagdollUtility : MonoBehaviour
	{
		// Token: 0x06000E79 RID: 3705 RVA: 0x0002309E File Offset: 0x0002129E
		public void EnableRagdoll()
		{
			if (this.isRagdoll)
			{
				return;
			}
			base.StopAllCoroutines();
			this.enableRagdollFlag = true;
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x000230B6 File Offset: 0x000212B6
		public void DisableRagdoll()
		{
			if (!this.isRagdoll)
			{
				return;
			}
			this.StoreLocalState();
			base.StopAllCoroutines();
			base.StartCoroutine(this.DisableRagdollSmooth());
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x000230DC File Offset: 0x000212DC
		public void Start()
		{
			this.animator = base.GetComponent<Animator>();
			this.allIKComponents = base.GetComponentsInChildren<IK>();
			this.disabledIKComponents = new bool[this.allIKComponents.Length];
			this.fixTransforms = new bool[this.allIKComponents.Length];
			if (this.ik != null)
			{
				IKSolver iksolver = this.ik.GetIKSolver();
				iksolver.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(iksolver.OnPostUpdate, new IKSolver.UpdateDelegate(this.AfterLastIK));
			}
			Rigidbody[] componentsInChildren = base.GetComponentsInChildren<Rigidbody>();
			int num = ((componentsInChildren[0].gameObject == base.gameObject) ? 1 : 0);
			this.rigidbones = new RagdollUtility.Rigidbone[(num == 0) ? componentsInChildren.Length : (componentsInChildren.Length - 1)];
			for (int i = 0; i < this.rigidbones.Length; i++)
			{
				this.rigidbones[i] = new RagdollUtility.Rigidbone(componentsInChildren[i + num]);
			}
			Transform[] componentsInChildren2 = base.GetComponentsInChildren<Transform>();
			this.children = new RagdollUtility.Child[componentsInChildren2.Length - 1];
			for (int j = 0; j < this.children.Length; j++)
			{
				this.children[j] = new RagdollUtility.Child(componentsInChildren2[j + 1]);
			}
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x00023201 File Offset: 0x00021401
		private IEnumerator DisableRagdollSmooth()
		{
			for (int i = 0; i < this.rigidbones.Length; i++)
			{
				this.rigidbones[i].r.isKinematic = true;
			}
			for (int j = 0; j < this.allIKComponents.Length; j++)
			{
				this.allIKComponents[j].fixTransforms = this.fixTransforms[j];
				if (this.disabledIKComponents[j])
				{
					this.allIKComponents[j].enabled = true;
				}
			}
			this.animator.updateMode = this.animatorUpdateMode;
			this.animator.enabled = true;
			while (this.ragdollWeight > 0f)
			{
				this.ragdollWeight = Mathf.SmoothDamp(this.ragdollWeight, 0f, ref this.ragdollWeightV, this.ragdollToAnimationTime);
				if (this.ragdollWeight < 0.001f)
				{
					this.ragdollWeight = 0f;
				}
				yield return null;
			}
			yield return null;
			yield break;
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x00023210 File Offset: 0x00021410
		private void Update()
		{
			if (!this.isRagdoll)
			{
				return;
			}
			if (!this.applyIkOnRagdoll)
			{
				bool flag = false;
				for (int i = 0; i < this.allIKComponents.Length; i++)
				{
					if (this.allIKComponents[i].enabled)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					for (int j = 0; j < this.allIKComponents.Length; j++)
					{
						this.disabledIKComponents[j] = false;
					}
				}
				for (int k = 0; k < this.allIKComponents.Length; k++)
				{
					if (this.allIKComponents[k].enabled)
					{
						this.allIKComponents[k].enabled = false;
						this.disabledIKComponents[k] = true;
					}
				}
				return;
			}
			bool flag2 = false;
			for (int l = 0; l < this.allIKComponents.Length; l++)
			{
				if (this.disabledIKComponents[l])
				{
					flag2 = true;
					break;
				}
			}
			if (flag2)
			{
				for (int m = 0; m < this.allIKComponents.Length; m++)
				{
					if (this.disabledIKComponents[m])
					{
						this.allIKComponents[m].enabled = true;
					}
				}
				for (int n = 0; n < this.allIKComponents.Length; n++)
				{
					this.disabledIKComponents[n] = false;
				}
			}
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x00023332 File Offset: 0x00021532
		private void FixedUpdate()
		{
			if (this.isRagdoll && this.applyIkOnRagdoll)
			{
				this.FixTransforms(1f);
			}
			this.fixedFrame = true;
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x00023358 File Offset: 0x00021558
		private void LateUpdate()
		{
			if (this.animator.updateMode != AnimatorUpdateMode.AnimatePhysics || (this.animator.updateMode == AnimatorUpdateMode.AnimatePhysics && this.fixedFrame))
			{
				this.AfterAnimation();
			}
			this.fixedFrame = false;
			if (!this.ikUsed)
			{
				this.OnFinalPose();
			}
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x000233A4 File Offset: 0x000215A4
		private void AfterLastIK()
		{
			if (this.ikUsed)
			{
				this.OnFinalPose();
			}
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x000233B4 File Offset: 0x000215B4
		private void AfterAnimation()
		{
			if (this.isRagdoll)
			{
				this.StoreLocalState();
				return;
			}
			this.FixTransforms(this.ragdollWeight);
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x000233D1 File Offset: 0x000215D1
		private void OnFinalPose()
		{
			if (!this.isRagdoll)
			{
				this.RecordVelocities();
			}
			if (this.enableRagdollFlag)
			{
				this.RagdollEnabler();
			}
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x000233F0 File Offset: 0x000215F0
		private void RagdollEnabler()
		{
			this.StoreLocalState();
			for (int i = 0; i < this.allIKComponents.Length; i++)
			{
				this.disabledIKComponents[i] = false;
			}
			if (!this.applyIkOnRagdoll)
			{
				for (int j = 0; j < this.allIKComponents.Length; j++)
				{
					if (this.allIKComponents[j].enabled)
					{
						this.allIKComponents[j].enabled = false;
						this.disabledIKComponents[j] = true;
					}
				}
			}
			this.animatorUpdateMode = this.animator.updateMode;
			this.animator.updateMode = AnimatorUpdateMode.AnimatePhysics;
			this.animator.enabled = false;
			for (int k = 0; k < this.rigidbones.Length; k++)
			{
				this.rigidbones[k].WakeUp(this.applyVelocity, this.applyAngularVelocity);
			}
			for (int l = 0; l < this.fixTransforms.Length; l++)
			{
				this.fixTransforms[l] = this.allIKComponents[l].fixTransforms;
				this.allIKComponents[l].fixTransforms = false;
			}
			this.ragdollWeight = 1f;
			this.ragdollWeightV = 0f;
			this.enableRagdollFlag = false;
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000E84 RID: 3716 RVA: 0x00023508 File Offset: 0x00021708
		private bool isRagdoll
		{
			get
			{
				return !this.rigidbones[0].r.isKinematic && !this.animator.enabled;
			}
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x00023530 File Offset: 0x00021730
		private void RecordVelocities()
		{
			RagdollUtility.Rigidbone[] array = this.rigidbones;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].RecordVelocity();
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000E86 RID: 3718 RVA: 0x0002355C File Offset: 0x0002175C
		private bool ikUsed
		{
			get
			{
				if (this.ik == null)
				{
					return false;
				}
				if (this.ik.enabled && this.ik.GetIKSolver().IKPositionWeight > 0f)
				{
					return true;
				}
				foreach (IK ik in this.allIKComponents)
				{
					if (ik.enabled && ik.GetIKSolver().IKPositionWeight > 0f)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x000235D8 File Offset: 0x000217D8
		private void StoreLocalState()
		{
			RagdollUtility.Child[] array = this.children;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].StoreLocalState();
			}
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x00023604 File Offset: 0x00021804
		private void FixTransforms(float weight)
		{
			RagdollUtility.Child[] array = this.children;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].FixTransform(weight);
			}
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x0002362F File Offset: 0x0002182F
		private void OnDestroy()
		{
			if (this.ik != null)
			{
				IKSolver iksolver = this.ik.GetIKSolver();
				iksolver.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(iksolver.OnPostUpdate, new IKSolver.UpdateDelegate(this.AfterLastIK));
			}
		}

		// Token: 0x04000A28 RID: 2600
		[Tooltip("If you have multiple IK components, then this should be the one that solves last each frame.")]
		public IK ik;

		// Token: 0x04000A29 RID: 2601
		[Tooltip("How long does it take to blend from ragdoll to animation?")]
		public float ragdollToAnimationTime = 0.2f;

		// Token: 0x04000A2A RID: 2602
		[Tooltip("If true, IK can be used on top of physical ragdoll simulation.")]
		public bool applyIkOnRagdoll;

		// Token: 0x04000A2B RID: 2603
		[Tooltip("How much velocity transfer from animation to ragdoll?")]
		public float applyVelocity = 1f;

		// Token: 0x04000A2C RID: 2604
		[Tooltip("How much angular velocity to transfer from animation to ragdoll?")]
		public float applyAngularVelocity = 1f;

		// Token: 0x04000A2D RID: 2605
		private Animator animator;

		// Token: 0x04000A2E RID: 2606
		private RagdollUtility.Rigidbone[] rigidbones = new RagdollUtility.Rigidbone[0];

		// Token: 0x04000A2F RID: 2607
		private RagdollUtility.Child[] children = new RagdollUtility.Child[0];

		// Token: 0x04000A30 RID: 2608
		private bool enableRagdollFlag;

		// Token: 0x04000A31 RID: 2609
		private AnimatorUpdateMode animatorUpdateMode;

		// Token: 0x04000A32 RID: 2610
		private IK[] allIKComponents = new IK[0];

		// Token: 0x04000A33 RID: 2611
		private bool[] fixTransforms = new bool[0];

		// Token: 0x04000A34 RID: 2612
		private float ragdollWeight;

		// Token: 0x04000A35 RID: 2613
		private float ragdollWeightV;

		// Token: 0x04000A36 RID: 2614
		private bool fixedFrame;

		// Token: 0x04000A37 RID: 2615
		private bool[] disabledIKComponents = new bool[0];

		// Token: 0x02000291 RID: 657
		public class Rigidbone
		{
			// Token: 0x060012AD RID: 4781 RVA: 0x00037D18 File Offset: 0x00035F18
			public Rigidbone(Rigidbody r)
			{
				this.r = r;
				this.t = r.transform;
				this.joint = this.t.GetComponent<Joint>();
				this.collider = this.t.GetComponent<Collider>();
				if (this.joint != null)
				{
					this.c = this.joint.connectedBody;
					this.updateAnchor = this.c != null;
				}
				this.lastPosition = this.t.position;
				this.lastRotation = this.t.rotation;
			}

			// Token: 0x060012AE RID: 4782 RVA: 0x00037DB4 File Offset: 0x00035FB4
			public void RecordVelocity()
			{
				this.deltaPosition = this.t.position - this.lastPosition;
				this.lastPosition = this.t.position;
				this.deltaRotation = QuaTools.FromToRotation(this.lastRotation, this.t.rotation);
				this.lastRotation = this.t.rotation;
				this.deltaTime = Time.deltaTime;
			}

			// Token: 0x060012AF RID: 4783 RVA: 0x00037E28 File Offset: 0x00036028
			public void WakeUp(float velocityWeight, float angularVelocityWeight)
			{
				if (this.updateAnchor)
				{
					this.joint.connectedAnchor = this.t.InverseTransformPoint(this.c.position);
				}
				this.r.isKinematic = false;
				if (velocityWeight != 0f)
				{
					this.r.velocity = this.deltaPosition / this.deltaTime * velocityWeight;
				}
				if (angularVelocityWeight != 0f)
				{
					float num = 0f;
					Vector3 vector = Vector3.zero;
					this.deltaRotation.ToAngleAxis(out num, out vector);
					num *= 0.017453292f;
					num /= this.deltaTime;
					vector *= num * angularVelocityWeight;
					this.r.angularVelocity = Vector3.ClampMagnitude(vector, this.r.maxAngularVelocity);
				}
				this.r.WakeUp();
			}

			// Token: 0x04000CFD RID: 3325
			public Rigidbody r;

			// Token: 0x04000CFE RID: 3326
			public Transform t;

			// Token: 0x04000CFF RID: 3327
			public Collider collider;

			// Token: 0x04000D00 RID: 3328
			public Joint joint;

			// Token: 0x04000D01 RID: 3329
			public Rigidbody c;

			// Token: 0x04000D02 RID: 3330
			public bool updateAnchor;

			// Token: 0x04000D03 RID: 3331
			public Vector3 deltaPosition;

			// Token: 0x04000D04 RID: 3332
			public Quaternion deltaRotation;

			// Token: 0x04000D05 RID: 3333
			public float deltaTime;

			// Token: 0x04000D06 RID: 3334
			public Vector3 lastPosition;

			// Token: 0x04000D07 RID: 3335
			public Quaternion lastRotation;
		}

		// Token: 0x02000292 RID: 658
		public class Child
		{
			// Token: 0x060012B0 RID: 4784 RVA: 0x00037EF9 File Offset: 0x000360F9
			public Child(Transform transform)
			{
				this.t = transform;
				this.localPosition = this.t.localPosition;
				this.localRotation = this.t.localRotation;
			}

			// Token: 0x060012B1 RID: 4785 RVA: 0x00037F2C File Offset: 0x0003612C
			public void FixTransform(float weight)
			{
				if (weight <= 0f)
				{
					return;
				}
				if (weight >= 1f)
				{
					this.t.localPosition = this.localPosition;
					this.t.localRotation = this.localRotation;
					return;
				}
				this.t.localPosition = Vector3.Lerp(this.t.localPosition, this.localPosition, weight);
				this.t.localRotation = Quaternion.Lerp(this.t.localRotation, this.localRotation, weight);
			}

			// Token: 0x060012B2 RID: 4786 RVA: 0x00037FB1 File Offset: 0x000361B1
			public void StoreLocalState()
			{
				this.localPosition = this.t.localPosition;
				this.localRotation = this.t.localRotation;
			}

			// Token: 0x04000D08 RID: 3336
			public Transform t;

			// Token: 0x04000D09 RID: 3337
			public Vector3 localPosition;

			// Token: 0x04000D0A RID: 3338
			public Quaternion localRotation;
		}
	}
}
