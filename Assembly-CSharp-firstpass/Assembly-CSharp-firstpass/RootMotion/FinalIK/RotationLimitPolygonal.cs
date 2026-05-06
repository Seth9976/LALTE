using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001EA RID: 490
	[HelpURL("http://www.root-motion.com/finalikdox/html/page14.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Rotation Limits/Rotation Limit Polygonal")]
	public class RotationLimitPolygonal : RotationLimit
	{
		// Token: 0x06000EAA RID: 3754 RVA: 0x00023B5F File Offset: 0x00021D5F
		[ContextMenu("User Manual")]
		private void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page14.html");
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x00023B6B File Offset: 0x00021D6B
		[ContextMenu("Scrpt Reference")]
		private void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_rotation_limit_polygonal.html");
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x00023B77 File Offset: 0x00021D77
		[ContextMenu("Support Group")]
		private void SupportGroup()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x00023B83 File Offset: 0x00021D83
		[ContextMenu("Asset Store Thread")]
		private void ASThread()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x00023B8F File Offset: 0x00021D8F
		public void SetLimitPoints(RotationLimitPolygonal.LimitPoint[] points)
		{
			if (points.Length < 3)
			{
				base.LogWarning("The polygon must have at least 3 Limit Points.");
				return;
			}
			this.points = points;
			this.BuildReachCones();
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x00023BB0 File Offset: 0x00021DB0
		protected override Quaternion LimitRotation(Quaternion rotation)
		{
			if (this.reachCones.Length == 0)
			{
				this.Start();
			}
			return RotationLimit.LimitTwist(this.LimitSwing(rotation), this.axis, base.secondaryAxis, this.twistLimit);
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x00023BE0 File Offset: 0x00021DE0
		private void Start()
		{
			if (this.points.Length < 3)
			{
				this.ResetToDefault();
			}
			for (int i = 0; i < this.reachCones.Length; i++)
			{
				if (!this.reachCones[i].isValid)
				{
					if (this.smoothIterations <= 0)
					{
						int num;
						if (i < this.reachCones.Length - 1)
						{
							num = i + 1;
						}
						else
						{
							num = 0;
						}
						base.LogWarning(string.Concat(new string[]
						{
							"Reach Cone {point ",
							i.ToString(),
							", point ",
							num.ToString(),
							", Origin} has negative volume. Make sure Axis vector is in the reachable area and the polygon is convex."
						}));
					}
					else
					{
						base.LogWarning("One of the Reach Cones in the polygon has negative volume. Make sure Axis vector is in the reachable area and the polygon is convex.");
					}
				}
			}
			this.axis = this.axis.normalized;
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x00023CA0 File Offset: 0x00021EA0
		public void ResetToDefault()
		{
			this.points = new RotationLimitPolygonal.LimitPoint[4];
			for (int i = 0; i < this.points.Length; i++)
			{
				this.points[i] = new RotationLimitPolygonal.LimitPoint();
			}
			Quaternion quaternion = Quaternion.AngleAxis(45f, Vector3.right);
			Quaternion quaternion2 = Quaternion.AngleAxis(45f, Vector3.up);
			this.points[0].point = quaternion * quaternion2 * this.axis;
			this.points[1].point = Quaternion.Inverse(quaternion) * quaternion2 * this.axis;
			this.points[2].point = Quaternion.Inverse(quaternion) * Quaternion.Inverse(quaternion2) * this.axis;
			this.points[3].point = quaternion * Quaternion.Inverse(quaternion2) * this.axis;
			this.BuildReachCones();
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x00023D90 File Offset: 0x00021F90
		public void BuildReachCones()
		{
			this.smoothIterations = Mathf.Clamp(this.smoothIterations, 0, 3);
			this.P = new Vector3[this.points.Length];
			for (int i = 0; i < this.points.Length; i++)
			{
				this.P[i] = this.points[i].point.normalized;
			}
			for (int j = 0; j < this.smoothIterations; j++)
			{
				this.P = this.SmoothPoints();
			}
			this.reachCones = new RotationLimitPolygonal.ReachCone[this.P.Length];
			for (int k = 0; k < this.reachCones.Length - 1; k++)
			{
				this.reachCones[k] = new RotationLimitPolygonal.ReachCone(Vector3.zero, this.axis.normalized, this.P[k], this.P[k + 1]);
			}
			this.reachCones[this.P.Length - 1] = new RotationLimitPolygonal.ReachCone(Vector3.zero, this.axis.normalized, this.P[this.P.Length - 1], this.P[0]);
			for (int l = 0; l < this.reachCones.Length; l++)
			{
				this.reachCones[l].Calculate();
			}
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x00023ED8 File Offset: 0x000220D8
		private Vector3[] SmoothPoints()
		{
			Vector3[] array = new Vector3[this.P.Length * 2];
			float scalar = this.GetScalar(this.P.Length);
			for (int i = 0; i < array.Length; i += 2)
			{
				array[i] = this.PointToTangentPlane(this.P[i / 2], 1f);
			}
			for (int j = 1; j < array.Length; j += 2)
			{
				Vector3 vector = Vector3.zero;
				Vector3 vector2 = Vector3.zero;
				Vector3 vector3 = Vector3.zero;
				if (j > 1 && j < array.Length - 2)
				{
					vector = array[j - 2];
					vector3 = array[j + 1];
				}
				else if (j == 1)
				{
					vector = array[array.Length - 2];
					vector3 = array[j + 1];
				}
				else if (j == array.Length - 1)
				{
					vector = array[j - 2];
					vector3 = array[0];
				}
				if (j < array.Length - 1)
				{
					vector2 = array[j + 1];
				}
				else
				{
					vector2 = array[0];
				}
				int num = array.Length / this.points.Length;
				array[j] = 0.5f * (array[j - 1] + vector2) + scalar * this.points[j / num].tangentWeight * (vector2 - vector) + scalar * this.points[j / num].tangentWeight * (array[j - 1] - vector3);
			}
			for (int k = 0; k < array.Length; k++)
			{
				array[k] = this.TangentPointToSphere(array[k], 1f);
			}
			return array;
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x00024085 File Offset: 0x00022285
		private float GetScalar(int k)
		{
			if (k <= 3)
			{
				return 0.1667f;
			}
			if (k == 4)
			{
				return 0.1036f;
			}
			if (k == 5)
			{
				return 0.085f;
			}
			if (k == 6)
			{
				return 0.0773f;
			}
			if (k == 7)
			{
				return 0.07f;
			}
			return 0.0625f;
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x000240C0 File Offset: 0x000222C0
		private Vector3 PointToTangentPlane(Vector3 p, float r)
		{
			float num = Vector3.Dot(this.axis, p);
			float num2 = 2f * r * r / (r * r + num);
			return num2 * p + (1f - num2) * -this.axis;
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x00024110 File Offset: 0x00022310
		private Vector3 TangentPointToSphere(Vector3 q, float r)
		{
			float num = Vector3.Dot(q - this.axis, q - this.axis);
			float num2 = 4f * r * r / (4f * r * r + num);
			return num2 * q + (1f - num2) * -this.axis;
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x00024174 File Offset: 0x00022374
		private Quaternion LimitSwing(Quaternion rotation)
		{
			if (rotation == Quaternion.identity)
			{
				return rotation;
			}
			Vector3 vector = rotation * this.axis;
			int reachCone = this.GetReachCone(vector);
			if (reachCone == -1)
			{
				if (!Warning.logged)
				{
					base.LogWarning("RotationLimitPolygonal reach cones are invalid.");
				}
				return rotation;
			}
			if (Vector3.Dot(this.reachCones[reachCone].B, vector) > 0f)
			{
				return rotation;
			}
			Vector3 vector2 = Vector3.Cross(this.axis, vector);
			vector = Vector3.Cross(-this.reachCones[reachCone].B, vector2);
			return Quaternion.FromToRotation(rotation * this.axis, vector) * rotation;
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x00024218 File Offset: 0x00022418
		private int GetReachCone(Vector3 L)
		{
			float num = Vector3.Dot(this.reachCones[0].S, L);
			for (int i = 0; i < this.reachCones.Length; i++)
			{
				float num2 = num;
				if (i < this.reachCones.Length - 1)
				{
					num = Vector3.Dot(this.reachCones[i + 1].S, L);
				}
				else
				{
					num = Vector3.Dot(this.reachCones[0].S, L);
				}
				if (num2 >= 0f && num < 0f)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x04000A46 RID: 2630
		[Range(0f, 180f)]
		public float twistLimit = 180f;

		// Token: 0x04000A47 RID: 2631
		[Range(0f, 3f)]
		public int smoothIterations;

		// Token: 0x04000A48 RID: 2632
		[SerializeField]
		[HideInInspector]
		public RotationLimitPolygonal.LimitPoint[] points;

		// Token: 0x04000A49 RID: 2633
		[SerializeField]
		[HideInInspector]
		public Vector3[] P;

		// Token: 0x04000A4A RID: 2634
		[SerializeField]
		[HideInInspector]
		public RotationLimitPolygonal.ReachCone[] reachCones = new RotationLimitPolygonal.ReachCone[0];

		// Token: 0x02000294 RID: 660
		[Serializable]
		public class ReachCone
		{
			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x060012B9 RID: 4793 RVA: 0x00038130 File Offset: 0x00036330
			public Vector3 o
			{
				get
				{
					return this.tetrahedron[0];
				}
			}

			// Token: 0x170000C7 RID: 199
			// (get) Token: 0x060012BA RID: 4794 RVA: 0x0003813E File Offset: 0x0003633E
			public Vector3 a
			{
				get
				{
					return this.tetrahedron[1];
				}
			}

			// Token: 0x170000C8 RID: 200
			// (get) Token: 0x060012BB RID: 4795 RVA: 0x0003814C File Offset: 0x0003634C
			public Vector3 b
			{
				get
				{
					return this.tetrahedron[2];
				}
			}

			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x060012BC RID: 4796 RVA: 0x0003815A File Offset: 0x0003635A
			public Vector3 c
			{
				get
				{
					return this.tetrahedron[3];
				}
			}

			// Token: 0x060012BD RID: 4797 RVA: 0x00038168 File Offset: 0x00036368
			public ReachCone(Vector3 _o, Vector3 _a, Vector3 _b, Vector3 _c)
			{
				this.tetrahedron = new Vector3[4];
				this.tetrahedron[0] = _o;
				this.tetrahedron[1] = _a;
				this.tetrahedron[2] = _b;
				this.tetrahedron[3] = _c;
				this.volume = 0f;
				this.S = Vector3.zero;
				this.B = Vector3.zero;
			}

			// Token: 0x170000CA RID: 202
			// (get) Token: 0x060012BE RID: 4798 RVA: 0x000381DD File Offset: 0x000363DD
			public bool isValid
			{
				get
				{
					return this.volume > 0f;
				}
			}

			// Token: 0x060012BF RID: 4799 RVA: 0x000381EC File Offset: 0x000363EC
			public void Calculate()
			{
				Vector3 vector = Vector3.Cross(this.a, this.b);
				this.volume = Vector3.Dot(vector, this.c) / 6f;
				this.S = Vector3.Cross(this.a, this.b).normalized;
				this.B = Vector3.Cross(this.b, this.c).normalized;
			}

			// Token: 0x04000D0E RID: 3342
			public Vector3[] tetrahedron;

			// Token: 0x04000D0F RID: 3343
			public float volume;

			// Token: 0x04000D10 RID: 3344
			public Vector3 S;

			// Token: 0x04000D11 RID: 3345
			public Vector3 B;
		}

		// Token: 0x02000295 RID: 661
		[Serializable]
		public class LimitPoint
		{
			// Token: 0x060012C0 RID: 4800 RVA: 0x00038261 File Offset: 0x00036461
			public LimitPoint()
			{
				this.point = Vector3.forward;
				this.tangentWeight = 1f;
			}

			// Token: 0x04000D12 RID: 3346
			public Vector3 point;

			// Token: 0x04000D13 RID: 3347
			public float tangentWeight;
		}
	}
}
