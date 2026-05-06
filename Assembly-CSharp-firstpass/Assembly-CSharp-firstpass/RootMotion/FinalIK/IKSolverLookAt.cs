using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001D9 RID: 473
	[Serializable]
	public class IKSolverLookAt : IKSolver
	{
		// Token: 0x06000D8A RID: 3466 RVA: 0x0001C415 File Offset: 0x0001A615
		public void SetLookAtWeight(float weight)
		{
			this.IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x0001C42D File Offset: 0x0001A62D
		public void SetLookAtWeight(float weight, float bodyWeight)
		{
			this.IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
			this.bodyWeight = Mathf.Clamp(bodyWeight, 0f, 1f);
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x0001C45C File Offset: 0x0001A65C
		public void SetLookAtWeight(float weight, float bodyWeight, float headWeight)
		{
			this.IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
			this.bodyWeight = Mathf.Clamp(bodyWeight, 0f, 1f);
			this.headWeight = Mathf.Clamp(headWeight, 0f, 1f);
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x0001C4AC File Offset: 0x0001A6AC
		public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight)
		{
			this.IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
			this.bodyWeight = Mathf.Clamp(bodyWeight, 0f, 1f);
			this.headWeight = Mathf.Clamp(headWeight, 0f, 1f);
			this.eyesWeight = Mathf.Clamp(eyesWeight, 0f, 1f);
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x0001C514 File Offset: 0x0001A714
		public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight, float clampWeight)
		{
			this.IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
			this.bodyWeight = Mathf.Clamp(bodyWeight, 0f, 1f);
			this.headWeight = Mathf.Clamp(headWeight, 0f, 1f);
			this.eyesWeight = Mathf.Clamp(eyesWeight, 0f, 1f);
			this.clampWeight = Mathf.Clamp(clampWeight, 0f, 1f);
			this.clampWeightHead = this.clampWeight;
			this.clampWeightEyes = this.clampWeight;
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x0001C5AC File Offset: 0x0001A7AC
		public void SetLookAtWeight(float weight, float bodyWeight = 0f, float headWeight = 1f, float eyesWeight = 0.5f, float clampWeight = 0.5f, float clampWeightHead = 0.5f, float clampWeightEyes = 0.3f)
		{
			this.IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
			this.bodyWeight = Mathf.Clamp(bodyWeight, 0f, 1f);
			this.headWeight = Mathf.Clamp(headWeight, 0f, 1f);
			this.eyesWeight = Mathf.Clamp(eyesWeight, 0f, 1f);
			this.clampWeight = Mathf.Clamp(clampWeight, 0f, 1f);
			this.clampWeightHead = Mathf.Clamp(clampWeightHead, 0f, 1f);
			this.clampWeightEyes = Mathf.Clamp(clampWeightEyes, 0f, 1f);
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x0001C658 File Offset: 0x0001A858
		public override void StoreDefaultLocalState()
		{
			for (int i = 0; i < this.spine.Length; i++)
			{
				this.spine[i].StoreDefaultLocalState();
			}
			for (int j = 0; j < this.eyes.Length; j++)
			{
				this.eyes[j].StoreDefaultLocalState();
			}
			if (this.head != null && this.head.transform != null)
			{
				this.head.StoreDefaultLocalState();
			}
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x0001C6CC File Offset: 0x0001A8CC
		public override void FixTransforms()
		{
			if (!base.initiated)
			{
				return;
			}
			if (this.IKPositionWeight <= 0f)
			{
				return;
			}
			for (int i = 0; i < this.spine.Length; i++)
			{
				this.spine[i].FixTransform();
			}
			for (int j = 0; j < this.eyes.Length; j++)
			{
				this.eyes[j].FixTransform();
			}
			if (this.head != null && this.head.transform != null)
			{
				this.head.FixTransform();
			}
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x0001C758 File Offset: 0x0001A958
		public override bool IsValid(ref string message)
		{
			if (!this.spineIsValid)
			{
				message = "IKSolverLookAt spine setup is invalid. Can't initiate solver.";
				return false;
			}
			if (!this.headIsValid)
			{
				message = "IKSolverLookAt head transform is null. Can't initiate solver.";
				return false;
			}
			if (!this.eyesIsValid)
			{
				message = "IKSolverLookAt eyes setup is invalid. Can't initiate solver.";
				return false;
			}
			if (this.spineIsEmpty && this.headIsEmpty && this.eyesIsEmpty)
			{
				message = "IKSolverLookAt eyes setup is invalid. Can't initiate solver.";
				return false;
			}
			IKSolver.Bone[] array = this.spine;
			Transform transform = IKSolver.ContainsDuplicateBone(array);
			if (transform != null)
			{
				message = transform.name + " is represented multiple times in a single IK chain. Can't initiate solver.";
				return false;
			}
			array = this.eyes;
			Transform transform2 = IKSolver.ContainsDuplicateBone(array);
			if (transform2 != null)
			{
				message = transform2.name + " is represented multiple times in a single IK chain. Can't initiate solver.";
				return false;
			}
			return true;
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x0001C810 File Offset: 0x0001AA10
		public override IKSolver.Point[] GetPoints()
		{
			IKSolver.Point[] array = new IKSolver.Point[this.spine.Length + this.eyes.Length + ((this.head.transform != null) ? 1 : 0)];
			for (int i = 0; i < this.spine.Length; i++)
			{
				array[i] = this.spine[i];
			}
			int num = 0;
			for (int j = this.spine.Length; j < this.spine.Length + this.eyes.Length; j++)
			{
				array[j] = this.eyes[num];
				num++;
			}
			if (this.head.transform != null)
			{
				array[array.Length - 1] = this.head;
			}
			return array;
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x0001C8C0 File Offset: 0x0001AAC0
		public override IKSolver.Point GetPoint(Transform transform)
		{
			foreach (IKSolverLookAt.LookAtBone lookAtBone in this.spine)
			{
				if (lookAtBone.transform == transform)
				{
					return lookAtBone;
				}
			}
			foreach (IKSolverLookAt.LookAtBone lookAtBone2 in this.eyes)
			{
				if (lookAtBone2.transform == transform)
				{
					return lookAtBone2;
				}
			}
			if (this.head.transform == transform)
			{
				return this.head;
			}
			return null;
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x0001C93A File Offset: 0x0001AB3A
		public bool SetChain(Transform[] spine, Transform head, Transform[] eyes, Transform root)
		{
			this.SetBones(spine, ref this.spine);
			this.head = new IKSolverLookAt.LookAtBone(head);
			this.SetBones(eyes, ref this.eyes);
			base.Initiate(root);
			return base.initiated;
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x0001C970 File Offset: 0x0001AB70
		protected override void OnInitiate()
		{
			if (this.firstInitiation || !Application.isPlaying)
			{
				if (this.spine.Length != 0)
				{
					this.IKPosition = this.spine[this.spine.Length - 1].transform.position + this.root.forward * 3f;
				}
				else if (this.head.transform != null)
				{
					this.IKPosition = this.head.transform.position + this.root.forward * 3f;
				}
				else if (this.eyes.Length != 0 && this.eyes[0].transform != null)
				{
					this.IKPosition = this.eyes[0].transform.position + this.root.forward * 3f;
				}
			}
			IKSolverLookAt.LookAtBone[] array = this.spine;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Initiate(this.root);
			}
			if (this.head != null)
			{
				this.head.Initiate(this.root);
			}
			array = this.eyes;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Initiate(this.root);
			}
			if (this.spineForwards == null || this.spineForwards.Length != this.spine.Length)
			{
				this.spineForwards = new Vector3[this.spine.Length];
			}
			if (this.headForwards == null)
			{
				this.headForwards = new Vector3[1];
			}
			if (this.eyeForward == null)
			{
				this.eyeForward = new Vector3[1];
			}
		}

		// Token: 0x06000D97 RID: 3479 RVA: 0x0001CB24 File Offset: 0x0001AD24
		protected override void OnUpdate()
		{
			if (this.IKPositionWeight <= 0f)
			{
				return;
			}
			this.IKPositionWeight = Mathf.Clamp(this.IKPositionWeight, 0f, 1f);
			if (this.target != null)
			{
				this.IKPosition = this.target.position;
			}
			this.SolveSpine();
			this.SolveHead();
			this.SolveEyes();
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x0001CB8C File Offset: 0x0001AD8C
		protected bool spineIsValid
		{
			get
			{
				if (this.spine == null)
				{
					return false;
				}
				if (this.spine.Length == 0)
				{
					return true;
				}
				for (int i = 0; i < this.spine.Length; i++)
				{
					if (this.spine[i] == null || this.spine[i].transform == null)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000D99 RID: 3481 RVA: 0x0001CBE3 File Offset: 0x0001ADE3
		protected bool spineIsEmpty
		{
			get
			{
				return this.spine.Length == 0;
			}
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x0001CBF0 File Offset: 0x0001ADF0
		protected void SolveSpine()
		{
			if (this.bodyWeight <= 0f)
			{
				return;
			}
			if (this.spineIsEmpty)
			{
				return;
			}
			Vector3 normalized = (this.IKPosition + this.spineTargetOffset - this.spine[this.spine.Length - 1].transform.position).normalized;
			this.GetForwards(ref this.spineForwards, this.spine[0].forward, normalized, this.spine.Length, this.clampWeight);
			for (int i = 0; i < this.spine.Length; i++)
			{
				this.spine[i].LookAt(this.spineForwards[i], this.bodyWeight * this.IKPositionWeight);
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000D9B RID: 3483 RVA: 0x0001CCB0 File Offset: 0x0001AEB0
		protected bool headIsValid
		{
			get
			{
				return this.head != null;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000D9C RID: 3484 RVA: 0x0001CCBD File Offset: 0x0001AEBD
		protected bool headIsEmpty
		{
			get
			{
				return this.head.transform == null;
			}
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x0001CCD0 File Offset: 0x0001AED0
		protected void SolveHead()
		{
			if (this.headWeight <= 0f)
			{
				return;
			}
			if (this.headIsEmpty)
			{
				return;
			}
			Vector3 vector = ((this.spine.Length != 0 && this.spine[this.spine.Length - 1].transform != null) ? this.spine[this.spine.Length - 1].forward : this.head.forward);
			Vector3 normalized = Vector3.Lerp(vector, (this.IKPosition - this.head.transform.position).normalized, this.headWeight * this.IKPositionWeight).normalized;
			this.GetForwards(ref this.headForwards, vector, normalized, 1, this.clampWeightHead);
			this.head.LookAt(this.headForwards[0], this.headWeight * this.IKPositionWeight);
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x0001CDB8 File Offset: 0x0001AFB8
		protected bool eyesIsValid
		{
			get
			{
				if (this.eyes == null)
				{
					return false;
				}
				if (this.eyes.Length == 0)
				{
					return true;
				}
				for (int i = 0; i < this.eyes.Length; i++)
				{
					if (this.eyes[i] == null || this.eyes[i].transform == null)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000D9F RID: 3487 RVA: 0x0001CE0F File Offset: 0x0001B00F
		protected bool eyesIsEmpty
		{
			get
			{
				return this.eyes.Length == 0;
			}
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x0001CE1C File Offset: 0x0001B01C
		protected void SolveEyes()
		{
			if (this.eyesWeight <= 0f)
			{
				return;
			}
			if (this.eyesIsEmpty)
			{
				return;
			}
			for (int i = 0; i < this.eyes.Length; i++)
			{
				Quaternion quaternion = ((this.head.transform != null) ? this.head.transform.rotation : ((this.spine.Length != 0) ? this.spine[this.spine.Length - 1].transform.rotation : this.root.rotation));
				Vector3 vector = ((this.head.transform != null) ? this.head.axis : ((this.spine.Length != 0) ? this.spine[this.spine.Length - 1].axis : this.root.forward));
				if (this.eyes[i].baseForwardOffsetEuler != Vector3.zero)
				{
					quaternion *= Quaternion.Euler(this.eyes[i].baseForwardOffsetEuler);
				}
				Vector3 vector2 = quaternion * vector;
				this.GetForwards(ref this.eyeForward, vector2, (this.IKPosition - this.eyes[i].transform.position).normalized, 1, this.clampWeightEyes);
				this.eyes[i].LookAt(this.eyeForward[0], this.eyesWeight * this.IKPositionWeight);
			}
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x0001CF98 File Offset: 0x0001B198
		protected Vector3[] GetForwards(ref Vector3[] forwards, Vector3 baseForward, Vector3 targetForward, int bones, float clamp)
		{
			if (clamp >= 1f || this.IKPositionWeight <= 0f)
			{
				for (int i = 0; i < forwards.Length; i++)
				{
					forwards[i] = baseForward;
				}
				return forwards;
			}
			float num = Vector3.Angle(baseForward, targetForward);
			float num2 = 1f - num / 180f;
			float num3 = ((clamp > 0f) ? Mathf.Clamp(1f - (clamp - num2) / (1f - num2), 0f, 1f) : 1f);
			float num4 = ((clamp > 0f) ? Mathf.Clamp(num2 / clamp, 0f, 1f) : 1f);
			for (int j = 0; j < this.clampSmoothing; j++)
			{
				num4 = Mathf.Sin(num4 * 3.1415927f * 0.5f);
			}
			if (forwards.Length == 1)
			{
				forwards[0] = Vector3.Slerp(baseForward, targetForward, num4 * num3);
			}
			else
			{
				float num5 = 1f / (float)(forwards.Length - 1);
				for (int k = 0; k < forwards.Length; k++)
				{
					forwards[k] = Vector3.Slerp(baseForward, targetForward, this.spineWeightCurve.Evaluate(num5 * (float)k) * num4 * num3);
				}
			}
			return forwards;
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x0001D0D4 File Offset: 0x0001B2D4
		protected void SetBones(Transform[] array, ref IKSolverLookAt.LookAtBone[] bones)
		{
			if (array == null)
			{
				bones = new IKSolverLookAt.LookAtBone[0];
				return;
			}
			if (bones.Length != array.Length)
			{
				bones = new IKSolverLookAt.LookAtBone[array.Length];
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (bones[i] == null)
				{
					bones[i] = new IKSolverLookAt.LookAtBone(array[i]);
				}
				else
				{
					bones[i].transform = array[i];
				}
			}
		}

		// Token: 0x0400097E RID: 2430
		public Transform target;

		// Token: 0x0400097F RID: 2431
		public IKSolverLookAt.LookAtBone[] spine = new IKSolverLookAt.LookAtBone[0];

		// Token: 0x04000980 RID: 2432
		public IKSolverLookAt.LookAtBone head = new IKSolverLookAt.LookAtBone();

		// Token: 0x04000981 RID: 2433
		public IKSolverLookAt.LookAtBone[] eyes = new IKSolverLookAt.LookAtBone[0];

		// Token: 0x04000982 RID: 2434
		[Range(0f, 1f)]
		public float bodyWeight = 0.5f;

		// Token: 0x04000983 RID: 2435
		[Range(0f, 1f)]
		public float headWeight = 0.5f;

		// Token: 0x04000984 RID: 2436
		[Range(0f, 1f)]
		public float eyesWeight = 1f;

		// Token: 0x04000985 RID: 2437
		[Range(0f, 1f)]
		public float clampWeight = 0.5f;

		// Token: 0x04000986 RID: 2438
		[Range(0f, 1f)]
		public float clampWeightHead = 0.5f;

		// Token: 0x04000987 RID: 2439
		[Range(0f, 1f)]
		public float clampWeightEyes = 0.5f;

		// Token: 0x04000988 RID: 2440
		[Range(0f, 2f)]
		public int clampSmoothing = 2;

		// Token: 0x04000989 RID: 2441
		public AnimationCurve spineWeightCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0.3f),
			new Keyframe(1f, 1f)
		});

		// Token: 0x0400098A RID: 2442
		public Vector3 spineTargetOffset;

		// Token: 0x0400098B RID: 2443
		protected Vector3[] spineForwards = new Vector3[0];

		// Token: 0x0400098C RID: 2444
		protected Vector3[] headForwards = new Vector3[1];

		// Token: 0x0400098D RID: 2445
		protected Vector3[] eyeForward = new Vector3[1];

		// Token: 0x0200027A RID: 634
		[Serializable]
		public class LookAtBone : IKSolver.Bone
		{
			// Token: 0x06001206 RID: 4614 RVA: 0x000329FA File Offset: 0x00030BFA
			public LookAtBone()
			{
			}

			// Token: 0x06001207 RID: 4615 RVA: 0x00032A02 File Offset: 0x00030C02
			public LookAtBone(Transform transform)
			{
				this.transform = transform;
			}

			// Token: 0x06001208 RID: 4616 RVA: 0x00032A11 File Offset: 0x00030C11
			public void Initiate(Transform root)
			{
				if (this.transform == null)
				{
					return;
				}
				this.axis = Quaternion.Inverse(this.transform.rotation) * root.forward;
			}

			// Token: 0x06001209 RID: 4617 RVA: 0x00032A44 File Offset: 0x00030C44
			public void LookAt(Vector3 direction, float weight)
			{
				Quaternion quaternion = Quaternion.FromToRotation(this.forward, direction);
				Quaternion rotation = this.transform.rotation;
				this.transform.rotation = Quaternion.Lerp(rotation, quaternion * rotation, weight);
			}

			// Token: 0x170000A2 RID: 162
			// (get) Token: 0x0600120A RID: 4618 RVA: 0x00032A83 File Offset: 0x00030C83
			public Vector3 forward
			{
				get
				{
					return this.transform.rotation * this.axis;
				}
			}

			// Token: 0x04000C18 RID: 3096
			public Vector3 baseForwardOffsetEuler;
		}
	}
}
