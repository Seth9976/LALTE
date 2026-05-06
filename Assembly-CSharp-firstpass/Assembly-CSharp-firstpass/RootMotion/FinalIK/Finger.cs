using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001AC RID: 428
	[Serializable]
	public class Finger
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x0000E8F3 File Offset: 0x0000CAF3
		// (set) Token: 0x06000B86 RID: 2950 RVA: 0x0000E8FB File Offset: 0x0000CAFB
		public bool initiated { get; private set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000B87 RID: 2951 RVA: 0x0000E904 File Offset: 0x0000CB04
		// (set) Token: 0x06000B88 RID: 2952 RVA: 0x0000E911 File Offset: 0x0000CB11
		public Vector3 IKPosition
		{
			get
			{
				return this.solver.IKPosition;
			}
			set
			{
				this.solver.IKPosition = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000B89 RID: 2953 RVA: 0x0000E91F File Offset: 0x0000CB1F
		// (set) Token: 0x06000B8A RID: 2954 RVA: 0x0000E92C File Offset: 0x0000CB2C
		public Quaternion IKRotation
		{
			get
			{
				return this.solver.IKRotation;
			}
			set
			{
				this.solver.IKRotation = value;
			}
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x0000E93A File Offset: 0x0000CB3A
		public bool IsValid(ref string errorMessage)
		{
			if (this.bone1 == null || this.bone2 == null || this.tip == null)
			{
				errorMessage = "One of the bones in the Finger Rig is null, can not initiate solvers.";
				return false;
			}
			return true;
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x0000E970 File Offset: 0x0000CB70
		public void Initiate(Transform hand, int index)
		{
			this.initiated = false;
			string empty = string.Empty;
			if (!this.IsValid(ref empty))
			{
				Warning.Log(empty, hand, false);
				return;
			}
			this.solver = new IKSolverLimb();
			this.solver.IKPositionWeight = this.weight;
			this.solver.bendModifier = IKSolverLimb.BendModifier.Target;
			this.solver.bendModifierWeight = 1f;
			Vector3 vector = Vector3.Cross(this.bone2.position - this.bone1.position, this.tip.position - this.bone1.position);
			this.bone1Axis = Quaternion.Inverse(this.bone1.rotation) * vector;
			this.tipAxis = Quaternion.Inverse(this.tip.rotation) * vector;
			Vector3 vector2 = this.bone2.position - this.bone1.position;
			Vector3 vector3 = -Vector3.Cross(this.tip.position - this.bone1.position, this.bone2.position - this.bone1.position);
			Vector3.OrthoNormalize(ref vector2, ref vector3);
			this.bone1TwistAxis = Quaternion.Inverse(this.bone1.rotation) * vector3;
			this.IKPosition = this.tip.position;
			this.IKRotation = this.tip.rotation;
			if (this.bone3 != null)
			{
				this.bone3RelativeToTarget = Quaternion.Inverse(this.IKRotation) * this.bone3.rotation;
				this.bone3DefaultLocalPosition = this.bone3.localPosition;
				this.bone3DefaultLocalRotation = this.bone3.localRotation;
			}
			this.solver.SetChain(this.bone1, this.bone2, this.tip, hand);
			this.solver.Initiate(hand);
			this.initiated = true;
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x0000EB70 File Offset: 0x0000CD70
		public void FixTransforms()
		{
			if (!this.initiated)
			{
				return;
			}
			if (this.weight <= 0f)
			{
				return;
			}
			this.solver.FixTransforms();
			if (this.bone3 != null)
			{
				this.bone3.localPosition = this.bone3DefaultLocalPosition;
				this.bone3.localRotation = this.bone3DefaultLocalRotation;
			}
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x0000EBD0 File Offset: 0x0000CDD0
		public void StoreDefaultLocalState()
		{
			if (!this.initiated)
			{
				return;
			}
			this.solver.StoreDefaultLocalState();
			if (this.bone3 != null)
			{
				this.bone3DefaultLocalPosition = this.bone3.localPosition;
				this.bone3DefaultLocalRotation = this.bone3.localRotation;
			}
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x0000EC24 File Offset: 0x0000CE24
		public void Update(float masterWeight)
		{
			if (!this.initiated)
			{
				return;
			}
			float num = this.weight * masterWeight;
			if (num <= 0f)
			{
				return;
			}
			this.solver.target = this.target;
			if (this.target != null)
			{
				this.IKPosition = this.target.position;
				this.IKRotation = this.target.rotation;
			}
			if (this.rotationDOF == Finger.DOF.One)
			{
				Quaternion quaternion = Quaternion.FromToRotation(this.IKRotation * this.tipAxis, this.bone1.rotation * this.bone1Axis);
				this.IKRotation = quaternion * this.IKRotation;
			}
			if (this.bone3 != null)
			{
				if (num * this.rotationWeight >= 1f)
				{
					this.bone3.rotation = this.IKRotation * this.bone3RelativeToTarget;
				}
				else
				{
					this.bone3.rotation = Quaternion.Lerp(this.bone3.rotation, this.IKRotation * this.bone3RelativeToTarget, num * this.rotationWeight);
				}
			}
			this.solver.bendNormal = -Vector3.Cross(this.tip.position - this.bone1.position, this.bone2.position - this.bone1.position);
			this.solver.IKPositionWeight = num;
			this.solver.IKRotationWeight = this.rotationWeight;
			this.solver.bendModifierWeight = this.rotationWeight;
			this.solver.Update();
			if (this.fixBone1Twist)
			{
				Quaternion rotation = this.bone2.rotation;
				Vector3 vector = Quaternion.Inverse(Quaternion.LookRotation(this.bone1.rotation * this.bone1TwistAxis, this.bone2.position - this.bone1.position)) * this.solver.bendNormal;
				float num2 = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
				this.bone1.rotation = Quaternion.AngleAxis(num2, this.bone2.position - this.bone1.position) * this.bone1.rotation;
				this.bone2.rotation = rotation;
			}
		}

		// Token: 0x040007EF RID: 2031
		[Tooltip("Master Weight for the finger.")]
		[Range(0f, 1f)]
		public float weight = 1f;

		// Token: 0x040007F0 RID: 2032
		[Tooltip("The weight of rotating the finger tip and bending the finger to the target.")]
		[Range(0f, 1f)]
		public float rotationWeight = 1f;

		// Token: 0x040007F1 RID: 2033
		[Tooltip("Rotational degrees of freedom. When set to 'One' the fingers will be able to be rotated only around a single axis. When 3, all 3 axes are free to rotate around.")]
		public Finger.DOF rotationDOF;

		// Token: 0x040007F2 RID: 2034
		[Tooltip("If enabled, keeps bone1 twist angle fixed relative to bone2.")]
		public bool fixBone1Twist;

		// Token: 0x040007F3 RID: 2035
		[Tooltip("The first bone of the finger.")]
		public Transform bone1;

		// Token: 0x040007F4 RID: 2036
		[Tooltip("The second bone of the finger.")]
		public Transform bone2;

		// Token: 0x040007F5 RID: 2037
		[Tooltip("The (optional) third bone of the finger. This can be ignored for thumbs.")]
		public Transform bone3;

		// Token: 0x040007F6 RID: 2038
		[Tooltip("The fingertip object. If your character doesn't have tip bones, you can create an empty GameObject and parent it to the last bone in the finger. Place it to the tip of the finger.")]
		public Transform tip;

		// Token: 0x040007F7 RID: 2039
		[Tooltip("The IK target (optional, can use IKPosition and IKRotation directly).")]
		public Transform target;

		// Token: 0x040007F9 RID: 2041
		private IKSolverLimb solver;

		// Token: 0x040007FA RID: 2042
		private Quaternion bone3RelativeToTarget;

		// Token: 0x040007FB RID: 2043
		private Vector3 bone3DefaultLocalPosition;

		// Token: 0x040007FC RID: 2044
		private Quaternion bone3DefaultLocalRotation;

		// Token: 0x040007FD RID: 2045
		private Vector3 bone1Axis;

		// Token: 0x040007FE RID: 2046
		private Vector3 tipAxis;

		// Token: 0x040007FF RID: 2047
		private Vector3 bone1TwistAxis;

		// Token: 0x02000266 RID: 614
		[Serializable]
		public enum DOF
		{
			// Token: 0x04000B95 RID: 2965
			One,
			// Token: 0x04000B96 RID: 2966
			Three
		}
	}
}
