using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001B2 RID: 434
	[HelpURL("http://www.root-motion.com/finalikdox/html/page9.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Grounder/Grounder Quadruped")]
	public class GrounderQuadruped : Grounder
	{
		// Token: 0x06000BCF RID: 3023 RVA: 0x00010603 File Offset: 0x0000E803
		[ContextMenu("User Manual")]
		protected override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page9.html");
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x0001060F File Offset: 0x0000E80F
		[ContextMenu("Scrpt Reference")]
		protected override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_grounder_quadruped.html");
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x0001061B File Offset: 0x0000E81B
		public override void ResetPosition()
		{
			this.solver.Reset();
			this.forelegSolver.Reset();
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x00010634 File Offset: 0x0000E834
		private bool IsReadyToInitiate()
		{
			return !(this.pelvis == null) && !(this.lastSpineBone == null) && this.legs.Length != 0 && this.forelegs.Length != 0 && !(this.characterRoot == null) && this.IsReadyToInitiateLegs(this.legs) && this.IsReadyToInitiateLegs(this.forelegs);
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x000106A8 File Offset: 0x0000E8A8
		private bool IsReadyToInitiateLegs(IK[] ikComponents)
		{
			foreach (IK ik in ikComponents)
			{
				if (ik == null)
				{
					return false;
				}
				if (ik is FullBodyBipedIK)
				{
					base.LogWarning("GrounderIK does not support FullBodyBipedIK, use CCDIK, FABRIK, LimbIK or TrigonometricIK instead. If you want to use FullBodyBipedIK, use the GrounderFBBIK component.");
					return false;
				}
				if (ik is FABRIKRoot)
				{
					base.LogWarning("GrounderIK does not support FABRIKRoot, use CCDIK, FABRIK, LimbIK or TrigonometricIK instead.");
					return false;
				}
				if (ik is AimIK)
				{
					base.LogWarning("GrounderIK does not support AimIK, use CCDIK, FABRIK, LimbIK or TrigonometricIK instead.");
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x00010714 File Offset: 0x0000E914
		private void OnDisable()
		{
			if (!base.initiated)
			{
				return;
			}
			for (int i = 0; i < this.feet.Length; i++)
			{
				if (this.feet[i].solver != null)
				{
					this.feet[i].solver.IKPositionWeight = 0f;
				}
			}
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x0001076C File Offset: 0x0000E96C
		private void Update()
		{
			this.weight = Mathf.Clamp(this.weight, 0f, 1f);
			if (this.weight <= 0f)
			{
				return;
			}
			this.solved = false;
			if (base.initiated)
			{
				return;
			}
			if (!this.IsReadyToInitiate())
			{
				return;
			}
			this.Initiate();
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x000107C4 File Offset: 0x0000E9C4
		private void Initiate()
		{
			this.feet = new GrounderQuadruped.Foot[this.legs.Length + this.forelegs.Length];
			Transform[] array = this.InitiateFeet(this.legs, ref this.feet, 0);
			Transform[] array2 = this.InitiateFeet(this.forelegs, ref this.feet, this.legs.Length);
			this.animatedPelvisLocalPosition = this.pelvis.localPosition;
			this.animatedPelvisLocalRotation = this.pelvis.localRotation;
			if (this.head != null)
			{
				this.animatedHeadLocalRotation = this.head.localRotation;
			}
			this.forefeetRoot = new GameObject().transform;
			this.forefeetRoot.parent = base.transform;
			this.forefeetRoot.name = "Forefeet Root";
			this.solver.Initiate(base.transform, array);
			this.forelegSolver.Initiate(this.forefeetRoot, array2);
			for (int i = 0; i < array.Length; i++)
			{
				this.feet[i].leg = this.solver.legs[i];
			}
			for (int j = 0; j < array2.Length; j++)
			{
				this.feet[j + this.legs.Length].leg = this.forelegSolver.legs[j];
			}
			this.characterRootRigidbody = this.characterRoot.GetComponent<Rigidbody>();
			base.initiated = true;
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x0001092C File Offset: 0x0000EB2C
		private Transform[] InitiateFeet(IK[] ikComponents, ref GrounderQuadruped.Foot[] f, int indexOffset)
		{
			Transform[] array = new Transform[ikComponents.Length];
			for (int i = 0; i < ikComponents.Length; i++)
			{
				IKSolver.Point[] points = ikComponents[i].GetIKSolver().GetPoints();
				f[i + indexOffset] = new GrounderQuadruped.Foot(ikComponents[i].GetIKSolver(), points[points.Length - 1].transform);
				array[i] = f[i + indexOffset].transform;
				IKSolver solver = f[i + indexOffset].solver;
				solver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPreUpdate, new IKSolver.UpdateDelegate(this.OnSolverUpdate));
				IKSolver solver2 = f[i + indexOffset].solver;
				solver2.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver2.OnPostUpdate, new IKSolver.UpdateDelegate(this.OnPostSolverUpdate));
			}
			return array;
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x000109FC File Offset: 0x0000EBFC
		private void LateUpdate()
		{
			if (this.weight <= 0f)
			{
				return;
			}
			this.rootRotationWeight = Mathf.Clamp(this.rootRotationWeight, 0f, 1f);
			this.minRootRotation = Mathf.Clamp(this.minRootRotation, -90f, this.maxRootRotation);
			this.maxRootRotation = Mathf.Clamp(this.maxRootRotation, this.minRootRotation, 90f);
			this.rootRotationSpeed = Mathf.Clamp(this.rootRotationSpeed, 0f, this.rootRotationSpeed);
			this.maxLegOffset = Mathf.Clamp(this.maxLegOffset, 0f, this.maxLegOffset);
			this.maxForeLegOffset = Mathf.Clamp(this.maxForeLegOffset, 0f, this.maxForeLegOffset);
			this.maintainHeadRotationWeight = Mathf.Clamp(this.maintainHeadRotationWeight, 0f, 1f);
			this.RootRotation();
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x00010AE0 File Offset: 0x0000ECE0
		private void RootRotation()
		{
			if (this.rootRotationWeight <= 0f)
			{
				return;
			}
			if (this.rootRotationSpeed <= 0f)
			{
				return;
			}
			this.solver.rotateSolver = true;
			this.forelegSolver.rotateSolver = true;
			Vector3 forward = this.characterRoot.forward;
			Vector3 vector = -this.gravity;
			Vector3.OrthoNormalize(ref vector, ref forward);
			Quaternion quaternion = Quaternion.LookRotation(forward, -this.gravity);
			Vector3 vector2 = this.forelegSolver.rootHit.point - this.solver.rootHit.point;
			Vector3 vector3 = Quaternion.Inverse(quaternion) * vector2;
			float num = Mathf.Atan2(vector3.y, vector3.z) * 57.29578f;
			num = Mathf.Clamp(num * this.rootRotationWeight, this.minRootRotation, this.maxRootRotation);
			this.angle = Mathf.Lerp(this.angle, num, Time.deltaTime * this.rootRotationSpeed);
			if (this.characterRootRigidbody == null)
			{
				this.characterRoot.rotation = Quaternion.Slerp(this.characterRoot.rotation, Quaternion.AngleAxis(-this.angle, this.characterRoot.right) * quaternion, this.weight);
				return;
			}
			this.characterRootRigidbody.MoveRotation(Quaternion.Slerp(this.characterRoot.rotation, Quaternion.AngleAxis(-this.angle, this.characterRoot.right) * quaternion, this.weight));
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x00010C74 File Offset: 0x0000EE74
		private void OnSolverUpdate()
		{
			if (!base.enabled)
			{
				return;
			}
			if (this.weight <= 0f)
			{
				if (this.lastWeight <= 0f)
				{
					return;
				}
				this.OnDisable();
			}
			this.lastWeight = this.weight;
			if (this.solved)
			{
				return;
			}
			if (this.OnPreGrounder != null)
			{
				this.OnPreGrounder();
			}
			if (this.pelvis.localPosition != this.solvedPelvisLocalPosition)
			{
				this.animatedPelvisLocalPosition = this.pelvis.localPosition;
			}
			else
			{
				this.pelvis.localPosition = this.animatedPelvisLocalPosition;
			}
			if (this.pelvis.localRotation != this.solvedPelvisLocalRotation)
			{
				this.animatedPelvisLocalRotation = this.pelvis.localRotation;
			}
			else
			{
				this.pelvis.localRotation = this.animatedPelvisLocalRotation;
			}
			if (this.head != null)
			{
				if (this.head.localRotation != this.solvedHeadLocalRotation)
				{
					this.animatedHeadLocalRotation = this.head.localRotation;
				}
				else
				{
					this.head.localRotation = this.animatedHeadLocalRotation;
				}
			}
			for (int i = 0; i < this.feet.Length; i++)
			{
				this.feet[i].rotation = this.feet[i].transform.rotation;
			}
			if (this.head != null)
			{
				this.headRotation = this.head.rotation;
			}
			this.UpdateForefeetRoot();
			this.solver.Update();
			this.forelegSolver.Update();
			this.pelvis.position += this.solver.pelvis.IKOffset * this.weight;
			Vector3 vector = this.lastSpineBone.position - this.pelvis.position;
			Vector3 vector2 = this.lastSpineBone.position + this.forelegSolver.root.up * Mathf.Clamp(this.forelegSolver.pelvis.heightOffset, float.NegativeInfinity, 0f) - this.solver.root.up * this.solver.pelvis.heightOffset - this.pelvis.position;
			Quaternion quaternion = Quaternion.FromToRotation(vector, vector2);
			this.pelvis.rotation = Quaternion.Slerp(Quaternion.identity, quaternion, this.weight) * this.pelvis.rotation;
			for (int j = 0; j < this.feet.Length; j++)
			{
				this.SetFootIK(this.feet[j], (j < 2) ? this.maxLegOffset : this.maxForeLegOffset);
			}
			this.solved = true;
			this.solvedFeet = 0;
			if (this.OnPostGrounder != null)
			{
				this.OnPostGrounder();
			}
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x00010F60 File Offset: 0x0000F160
		private void UpdateForefeetRoot()
		{
			Vector3 vector = Vector3.zero;
			for (int i = 0; i < this.forelegSolver.legs.Length; i++)
			{
				vector += this.forelegSolver.legs[i].transform.position;
			}
			vector /= (float)this.forelegs.Length;
			Vector3 vector2 = vector - base.transform.position;
			Vector3 up = base.transform.up;
			Vector3 vector3 = vector2;
			Vector3.OrthoNormalize(ref up, ref vector3);
			this.forefeetRoot.position = base.transform.position + vector3.normalized * vector2.magnitude;
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x00011018 File Offset: 0x0000F218
		private void SetFootIK(GrounderQuadruped.Foot foot, float maxOffset)
		{
			Vector3 vector = foot.leg.IKPosition - foot.transform.position;
			foot.solver.IKPosition = foot.transform.position + Vector3.ClampMagnitude(vector, maxOffset);
			foot.solver.IKPositionWeight = this.weight;
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x00011074 File Offset: 0x0000F274
		private void OnPostSolverUpdate()
		{
			if (this.weight <= 0f)
			{
				return;
			}
			if (!base.enabled)
			{
				return;
			}
			this.solvedFeet++;
			if (this.solvedFeet < this.feet.Length)
			{
				return;
			}
			for (int i = 0; i < this.feet.Length; i++)
			{
				this.feet[i].transform.rotation = Quaternion.Slerp(Quaternion.identity, this.feet[i].leg.rotationOffset, this.weight) * this.feet[i].rotation;
			}
			if (this.head != null)
			{
				this.head.rotation = Quaternion.Lerp(this.head.rotation, this.headRotation, this.maintainHeadRotationWeight * this.weight);
			}
			this.solvedPelvisLocalPosition = this.pelvis.localPosition;
			this.solvedPelvisLocalRotation = this.pelvis.localRotation;
			if (this.head != null)
			{
				this.solvedHeadLocalRotation = this.head.localRotation;
			}
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x00011199 File Offset: 0x0000F399
		private void OnDestroy()
		{
			if (base.initiated)
			{
				this.DestroyLegs(this.legs);
				this.DestroyLegs(this.forelegs);
			}
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x000111BC File Offset: 0x0000F3BC
		private void DestroyLegs(IK[] ikComponents)
		{
			foreach (IK ik in ikComponents)
			{
				if (ik != null)
				{
					IKSolver iksolver = ik.GetIKSolver();
					iksolver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(iksolver.OnPreUpdate, new IKSolver.UpdateDelegate(this.OnSolverUpdate));
					IKSolver iksolver2 = ik.GetIKSolver();
					iksolver2.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(iksolver2.OnPostUpdate, new IKSolver.UpdateDelegate(this.OnPostSolverUpdate));
				}
			}
		}

		// Token: 0x04000826 RID: 2086
		[Tooltip("The Grounding solver for the forelegs.")]
		public Grounding forelegSolver = new Grounding();

		// Token: 0x04000827 RID: 2087
		[Tooltip("The weight of rotating the character root to the ground angle (range: 0 - 1).")]
		[Range(0f, 1f)]
		public float rootRotationWeight = 0.5f;

		// Token: 0x04000828 RID: 2088
		[Tooltip("The maximum angle of rotating the quadruped downwards (going downhill, range: -90 - 0).")]
		[Range(-90f, 0f)]
		public float minRootRotation = -25f;

		// Token: 0x04000829 RID: 2089
		[Tooltip("The maximum angle of rotating the quadruped upwards (going uphill, range: 0 - 90).")]
		[Range(0f, 90f)]
		public float maxRootRotation = 45f;

		// Token: 0x0400082A RID: 2090
		[Tooltip("The speed of interpolating the character root rotation (range: 0 - inf).")]
		public float rootRotationSpeed = 5f;

		// Token: 0x0400082B RID: 2091
		[Tooltip("The maximum IK offset for the legs (range: 0 - inf).")]
		public float maxLegOffset = 0.5f;

		// Token: 0x0400082C RID: 2092
		[Tooltip("The maximum IK offset for the forelegs (range: 0 - inf).")]
		public float maxForeLegOffset = 0.5f;

		// Token: 0x0400082D RID: 2093
		[Tooltip("The weight of maintaining the head's rotation as it was before solving the Grounding (range: 0 - 1).")]
		[Range(0f, 1f)]
		public float maintainHeadRotationWeight = 0.5f;

		// Token: 0x0400082E RID: 2094
		[Tooltip("The root Transform of the character, with the rigidbody and the collider.")]
		public Transform characterRoot;

		// Token: 0x0400082F RID: 2095
		[Tooltip("The pelvis transform. Common ancestor of both legs and the spine.")]
		public Transform pelvis;

		// Token: 0x04000830 RID: 2096
		[Tooltip("The last bone in the spine that is the common parent for both forelegs.")]
		public Transform lastSpineBone;

		// Token: 0x04000831 RID: 2097
		[Tooltip("The head (optional, if you intend to maintain it's rotation).")]
		public Transform head;

		// Token: 0x04000832 RID: 2098
		public IK[] legs;

		// Token: 0x04000833 RID: 2099
		public IK[] forelegs;

		// Token: 0x04000834 RID: 2100
		[HideInInspector]
		public Vector3 gravity = Vector3.down;

		// Token: 0x04000835 RID: 2101
		private GrounderQuadruped.Foot[] feet = new GrounderQuadruped.Foot[0];

		// Token: 0x04000836 RID: 2102
		private Vector3 animatedPelvisLocalPosition;

		// Token: 0x04000837 RID: 2103
		private Quaternion animatedPelvisLocalRotation;

		// Token: 0x04000838 RID: 2104
		private Quaternion animatedHeadLocalRotation;

		// Token: 0x04000839 RID: 2105
		private Vector3 solvedPelvisLocalPosition;

		// Token: 0x0400083A RID: 2106
		private Quaternion solvedPelvisLocalRotation;

		// Token: 0x0400083B RID: 2107
		private Quaternion solvedHeadLocalRotation;

		// Token: 0x0400083C RID: 2108
		private int solvedFeet;

		// Token: 0x0400083D RID: 2109
		private bool solved;

		// Token: 0x0400083E RID: 2110
		private float angle;

		// Token: 0x0400083F RID: 2111
		private Transform forefeetRoot;

		// Token: 0x04000840 RID: 2112
		private Quaternion headRotation;

		// Token: 0x04000841 RID: 2113
		private float lastWeight;

		// Token: 0x04000842 RID: 2114
		private Rigidbody characterRootRigidbody;

		// Token: 0x02000269 RID: 617
		public struct Foot
		{
			// Token: 0x06001192 RID: 4498 RVA: 0x00030B00 File Offset: 0x0002ED00
			public Foot(IKSolver solver, Transform transform)
			{
				this.solver = solver;
				this.transform = transform;
				this.leg = null;
				this.rotation = transform.rotation;
			}

			// Token: 0x04000B9A RID: 2970
			public IKSolver solver;

			// Token: 0x04000B9B RID: 2971
			public Transform transform;

			// Token: 0x04000B9C RID: 2972
			public Quaternion rotation;

			// Token: 0x04000B9D RID: 2973
			public Grounding.Leg leg;
		}
	}
}
