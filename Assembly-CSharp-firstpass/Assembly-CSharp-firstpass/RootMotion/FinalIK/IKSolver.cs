using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001CC RID: 460
	[Serializable]
	public abstract class IKSolver
	{
		// Token: 0x06000CCD RID: 3277 RVA: 0x00016DF0 File Offset: 0x00014FF0
		public bool IsValid()
		{
			string empty = string.Empty;
			return this.IsValid(ref empty);
		}

		// Token: 0x06000CCE RID: 3278
		public abstract bool IsValid(ref string message);

		// Token: 0x06000CCF RID: 3279 RVA: 0x00016E0C File Offset: 0x0001500C
		public void Initiate(Transform root)
		{
			if (this.OnPreInitiate != null)
			{
				this.OnPreInitiate();
			}
			if (root == null)
			{
				Debug.LogError("Initiating IKSolver with null root Transform.");
			}
			this.root = root;
			this.initiated = false;
			string empty = string.Empty;
			if (!this.IsValid(ref empty))
			{
				Warning.Log(empty, root, false);
				return;
			}
			this.OnInitiate();
			this.StoreDefaultLocalState();
			this.initiated = true;
			this.firstInitiation = false;
			if (this.OnPostInitiate != null)
			{
				this.OnPostInitiate();
			}
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x00016E94 File Offset: 0x00015094
		public void Update()
		{
			if (this.OnPreUpdate != null)
			{
				this.OnPreUpdate();
			}
			if (this.firstInitiation)
			{
				this.Initiate(this.root);
			}
			if (!this.initiated)
			{
				return;
			}
			this.OnUpdate();
			if (this.OnPostUpdate != null)
			{
				this.OnPostUpdate();
			}
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x00016EEA File Offset: 0x000150EA
		public virtual Vector3 GetIKPosition()
		{
			return this.IKPosition;
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x00016EF2 File Offset: 0x000150F2
		public void SetIKPosition(Vector3 position)
		{
			this.IKPosition = position;
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x00016EFB File Offset: 0x000150FB
		public float GetIKPositionWeight()
		{
			return this.IKPositionWeight;
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x00016F03 File Offset: 0x00015103
		public void SetIKPositionWeight(float weight)
		{
			this.IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x00016F1B File Offset: 0x0001511B
		public Transform GetRoot()
		{
			return this.root;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x00016F23 File Offset: 0x00015123
		// (set) Token: 0x06000CD7 RID: 3287 RVA: 0x00016F2B File Offset: 0x0001512B
		public bool initiated { get; private set; }

		// Token: 0x06000CD8 RID: 3288
		public abstract IKSolver.Point[] GetPoints();

		// Token: 0x06000CD9 RID: 3289
		public abstract IKSolver.Point GetPoint(Transform transform);

		// Token: 0x06000CDA RID: 3290
		public abstract void FixTransforms();

		// Token: 0x06000CDB RID: 3291
		public abstract void StoreDefaultLocalState();

		// Token: 0x06000CDC RID: 3292
		protected abstract void OnInitiate();

		// Token: 0x06000CDD RID: 3293
		protected abstract void OnUpdate();

		// Token: 0x06000CDE RID: 3294 RVA: 0x00016F34 File Offset: 0x00015134
		protected void LogWarning(string message)
		{
			Warning.Log(message, this.root, true);
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x00016F44 File Offset: 0x00015144
		public static Transform ContainsDuplicateBone(IKSolver.Bone[] bones)
		{
			for (int i = 0; i < bones.Length; i++)
			{
				for (int j = 0; j < bones.Length; j++)
				{
					if (i != j && bones[i].transform == bones[j].transform)
					{
						return bones[i].transform;
					}
				}
			}
			return null;
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x00016F94 File Offset: 0x00015194
		public static bool HierarchyIsValid(IKSolver.Bone[] bones)
		{
			for (int i = 1; i < bones.Length; i++)
			{
				if (!Hierarchy.IsAncestor(bones[i].transform, bones[i - 1].transform))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x00016FCC File Offset: 0x000151CC
		protected static float PreSolveBones(ref IKSolver.Bone[] bones)
		{
			float num = 0f;
			for (int i = 0; i < bones.Length; i++)
			{
				bones[i].solverPosition = bones[i].transform.position;
				bones[i].solverRotation = bones[i].transform.rotation;
			}
			for (int j = 0; j < bones.Length; j++)
			{
				if (j < bones.Length - 1)
				{
					bones[j].sqrMag = (bones[j + 1].solverPosition - bones[j].solverPosition).sqrMagnitude;
					bones[j].length = Mathf.Sqrt(bones[j].sqrMag);
					num += bones[j].length;
					bones[j].axis = Quaternion.Inverse(bones[j].solverRotation) * (bones[j + 1].solverPosition - bones[j].solverPosition);
				}
				else
				{
					bones[j].sqrMag = 0f;
					bones[j].length = 0f;
				}
			}
			return num;
		}

		// Token: 0x0400090C RID: 2316
		[HideInInspector]
		public Vector3 IKPosition;

		// Token: 0x0400090D RID: 2317
		[Tooltip("The positional or the master weight of the solver.")]
		[Range(0f, 1f)]
		public float IKPositionWeight = 1f;

		// Token: 0x0400090F RID: 2319
		public IKSolver.UpdateDelegate OnPreInitiate;

		// Token: 0x04000910 RID: 2320
		public IKSolver.UpdateDelegate OnPostInitiate;

		// Token: 0x04000911 RID: 2321
		public IKSolver.UpdateDelegate OnPreUpdate;

		// Token: 0x04000912 RID: 2322
		public IKSolver.UpdateDelegate OnPostUpdate;

		// Token: 0x04000913 RID: 2323
		protected bool firstInitiation = true;

		// Token: 0x04000914 RID: 2324
		[SerializeField]
		[HideInInspector]
		protected Transform root;

		// Token: 0x02000273 RID: 627
		[Serializable]
		public class Point
		{
			// Token: 0x060011EA RID: 4586 RVA: 0x000325E3 File Offset: 0x000307E3
			public void StoreDefaultLocalState()
			{
				this.defaultLocalPosition = this.transform.localPosition;
				this.defaultLocalRotation = this.transform.localRotation;
			}

			// Token: 0x060011EB RID: 4587 RVA: 0x00032608 File Offset: 0x00030808
			public void FixTransform()
			{
				if (this.transform.localPosition != this.defaultLocalPosition)
				{
					this.transform.localPosition = this.defaultLocalPosition;
				}
				if (this.transform.localRotation != this.defaultLocalRotation)
				{
					this.transform.localRotation = this.defaultLocalRotation;
				}
			}

			// Token: 0x060011EC RID: 4588 RVA: 0x00032667 File Offset: 0x00030867
			public void UpdateSolverPosition()
			{
				this.solverPosition = this.transform.position;
			}

			// Token: 0x060011ED RID: 4589 RVA: 0x0003267A File Offset: 0x0003087A
			public void UpdateSolverLocalPosition()
			{
				this.solverPosition = this.transform.localPosition;
			}

			// Token: 0x060011EE RID: 4590 RVA: 0x0003268D File Offset: 0x0003088D
			public void UpdateSolverState()
			{
				this.solverPosition = this.transform.position;
				this.solverRotation = this.transform.rotation;
			}

			// Token: 0x060011EF RID: 4591 RVA: 0x000326B1 File Offset: 0x000308B1
			public void UpdateSolverLocalState()
			{
				this.solverPosition = this.transform.localPosition;
				this.solverRotation = this.transform.localRotation;
			}

			// Token: 0x04000C00 RID: 3072
			public Transform transform;

			// Token: 0x04000C01 RID: 3073
			[Range(0f, 1f)]
			public float weight = 1f;

			// Token: 0x04000C02 RID: 3074
			public Vector3 solverPosition;

			// Token: 0x04000C03 RID: 3075
			public Quaternion solverRotation = Quaternion.identity;

			// Token: 0x04000C04 RID: 3076
			public Vector3 defaultLocalPosition;

			// Token: 0x04000C05 RID: 3077
			public Quaternion defaultLocalRotation;
		}

		// Token: 0x02000274 RID: 628
		[Serializable]
		public class Bone : IKSolver.Point
		{
			// Token: 0x170000A1 RID: 161
			// (get) Token: 0x060011F1 RID: 4593 RVA: 0x000326F4 File Offset: 0x000308F4
			// (set) Token: 0x060011F2 RID: 4594 RVA: 0x00032742 File Offset: 0x00030942
			public RotationLimit rotationLimit
			{
				get
				{
					if (!this.isLimited)
					{
						return null;
					}
					if (this._rotationLimit == null)
					{
						this._rotationLimit = this.transform.GetComponent<RotationLimit>();
					}
					this.isLimited = this._rotationLimit != null;
					return this._rotationLimit;
				}
				set
				{
					this._rotationLimit = value;
					this.isLimited = value != null;
				}
			}

			// Token: 0x060011F3 RID: 4595 RVA: 0x00032758 File Offset: 0x00030958
			public void Swing(Vector3 swingTarget, float weight = 1f)
			{
				if (weight <= 0f)
				{
					return;
				}
				Quaternion quaternion = Quaternion.FromToRotation(this.transform.rotation * this.axis, swingTarget - this.transform.position);
				if (weight >= 1f)
				{
					this.transform.rotation = quaternion * this.transform.rotation;
					return;
				}
				this.transform.rotation = Quaternion.Lerp(Quaternion.identity, quaternion, weight) * this.transform.rotation;
			}

			// Token: 0x060011F4 RID: 4596 RVA: 0x000327E8 File Offset: 0x000309E8
			public static void SolverSwing(IKSolver.Bone[] bones, int index, Vector3 swingTarget, float weight = 1f)
			{
				if (weight <= 0f)
				{
					return;
				}
				Quaternion quaternion = Quaternion.FromToRotation(bones[index].solverRotation * bones[index].axis, swingTarget - bones[index].solverPosition);
				if (weight >= 1f)
				{
					for (int i = index; i < bones.Length; i++)
					{
						bones[i].solverRotation = quaternion * bones[i].solverRotation;
					}
					return;
				}
				for (int j = index; j < bones.Length; j++)
				{
					bones[j].solverRotation = Quaternion.Lerp(Quaternion.identity, quaternion, weight) * bones[j].solverRotation;
				}
			}

			// Token: 0x060011F5 RID: 4597 RVA: 0x00032884 File Offset: 0x00030A84
			public void Swing2D(Vector3 swingTarget, float weight = 1f)
			{
				if (weight <= 0f)
				{
					return;
				}
				Vector3 vector = this.transform.rotation * this.axis;
				Vector3 vector2 = swingTarget - this.transform.position;
				float num = Mathf.Atan2(vector.x, vector.y) * 57.29578f;
				float num2 = Mathf.Atan2(vector2.x, vector2.y) * 57.29578f;
				this.transform.rotation = Quaternion.AngleAxis(Mathf.DeltaAngle(num, num2) * weight, Vector3.back) * this.transform.rotation;
			}

			// Token: 0x060011F6 RID: 4598 RVA: 0x00032921 File Offset: 0x00030B21
			public void SetToSolverPosition()
			{
				this.transform.position = this.solverPosition;
			}

			// Token: 0x060011F7 RID: 4599 RVA: 0x00032934 File Offset: 0x00030B34
			public Bone()
			{
			}

			// Token: 0x060011F8 RID: 4600 RVA: 0x00032953 File Offset: 0x00030B53
			public Bone(Transform transform)
			{
				this.transform = transform;
			}

			// Token: 0x060011F9 RID: 4601 RVA: 0x00032979 File Offset: 0x00030B79
			public Bone(Transform transform, float weight)
			{
				this.transform = transform;
				this.weight = weight;
			}

			// Token: 0x04000C06 RID: 3078
			public float length;

			// Token: 0x04000C07 RID: 3079
			public float sqrMag;

			// Token: 0x04000C08 RID: 3080
			public Vector3 axis = -Vector3.right;

			// Token: 0x04000C09 RID: 3081
			private RotationLimit _rotationLimit;

			// Token: 0x04000C0A RID: 3082
			private bool isLimited = true;
		}

		// Token: 0x02000275 RID: 629
		[Serializable]
		public class Node : IKSolver.Point
		{
			// Token: 0x060011FA RID: 4602 RVA: 0x000329A6 File Offset: 0x00030BA6
			public Node()
			{
			}

			// Token: 0x060011FB RID: 4603 RVA: 0x000329AE File Offset: 0x00030BAE
			public Node(Transform transform)
			{
				this.transform = transform;
			}

			// Token: 0x060011FC RID: 4604 RVA: 0x000329BD File Offset: 0x00030BBD
			public Node(Transform transform, float weight)
			{
				this.transform = transform;
				this.weight = weight;
			}

			// Token: 0x04000C0B RID: 3083
			public float length;

			// Token: 0x04000C0C RID: 3084
			public float effectorPositionWeight;

			// Token: 0x04000C0D RID: 3085
			public float effectorRotationWeight;

			// Token: 0x04000C0E RID: 3086
			public Vector3 offset;
		}

		// Token: 0x02000276 RID: 630
		// (Invoke) Token: 0x060011FE RID: 4606
		public delegate void UpdateDelegate();

		// Token: 0x02000277 RID: 631
		// (Invoke) Token: 0x06001202 RID: 4610
		public delegate void IterationDelegate(int i);
	}
}
