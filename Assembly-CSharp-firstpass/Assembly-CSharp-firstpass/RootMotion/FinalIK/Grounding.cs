using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001B4 RID: 436
	[Serializable]
	public class Grounding
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000BEE RID: 3054 RVA: 0x00011717 File Offset: 0x0000F917
		// (set) Token: 0x06000BEF RID: 3055 RVA: 0x0001171F File Offset: 0x0000F91F
		public Grounding.Leg[] legs { get; private set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000BF0 RID: 3056 RVA: 0x00011728 File Offset: 0x0000F928
		// (set) Token: 0x06000BF1 RID: 3057 RVA: 0x00011730 File Offset: 0x0000F930
		public Grounding.Pelvis pelvis { get; private set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000BF2 RID: 3058 RVA: 0x00011739 File Offset: 0x0000F939
		// (set) Token: 0x06000BF3 RID: 3059 RVA: 0x00011741 File Offset: 0x0000F941
		public bool isGrounded { get; private set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000BF4 RID: 3060 RVA: 0x0001174A File Offset: 0x0000F94A
		// (set) Token: 0x06000BF5 RID: 3061 RVA: 0x00011752 File Offset: 0x0000F952
		public Transform root { get; private set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x0001175B File Offset: 0x0000F95B
		// (set) Token: 0x06000BF7 RID: 3063 RVA: 0x00011763 File Offset: 0x0000F963
		public RaycastHit rootHit { get; private set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x0001176C File Offset: 0x0000F96C
		public bool rootGrounded
		{
			get
			{
				return this.rootHit.distance < this.maxStep * 2f;
			}
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x00011798 File Offset: 0x0000F998
		public RaycastHit GetRootHit(float maxDistanceMlp = 10f)
		{
			RaycastHit raycastHit = default(RaycastHit);
			Vector3 up = this.up;
			Vector3 vector = Vector3.zero;
			foreach (Grounding.Leg leg in this.legs)
			{
				vector += leg.transform.position;
			}
			vector /= (float)this.legs.Length;
			raycastHit.point = vector - up * this.maxStep * 10f;
			float num = maxDistanceMlp + 1f;
			raycastHit.distance = this.maxStep * num;
			if (this.maxStep <= 0f)
			{
				return raycastHit;
			}
			if (this.quality != Grounding.Quality.Best)
			{
				Physics.Raycast(vector + up * this.maxStep, -up, out raycastHit, this.maxStep * num, this.layers, QueryTriggerInteraction.Ignore);
			}
			else
			{
				Physics.SphereCast(vector + up * this.maxStep, this.rootSphereCastRadius, -this.up, out raycastHit, this.maxStep * num, this.layers, QueryTriggerInteraction.Ignore);
			}
			return raycastHit;
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x000118C8 File Offset: 0x0000FAC8
		public bool IsValid(ref string errorMessage)
		{
			if (this.root == null)
			{
				errorMessage = "Root transform is null. Can't initiate Grounding.";
				return false;
			}
			if (this.legs == null)
			{
				errorMessage = "Grounding legs is null. Can't initiate Grounding.";
				return false;
			}
			if (this.pelvis == null)
			{
				errorMessage = "Grounding pelvis is null. Can't initiate Grounding.";
				return false;
			}
			if (this.legs.Length == 0)
			{
				errorMessage = "Grounding has 0 legs. Can't initiate Grounding.";
				return false;
			}
			return true;
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x00011924 File Offset: 0x0000FB24
		public void Initiate(Transform root, Transform[] feet)
		{
			this.root = root;
			this.initiated = false;
			this.rootHit = default(RaycastHit);
			if (this.legs == null)
			{
				this.legs = new Grounding.Leg[feet.Length];
			}
			if (this.legs.Length != feet.Length)
			{
				this.legs = new Grounding.Leg[feet.Length];
			}
			for (int i = 0; i < feet.Length; i++)
			{
				if (this.legs[i] == null)
				{
					this.legs[i] = new Grounding.Leg();
				}
			}
			if (this.pelvis == null)
			{
				this.pelvis = new Grounding.Pelvis();
			}
			string empty = string.Empty;
			if (!this.IsValid(ref empty))
			{
				Warning.Log(empty, root, false);
				return;
			}
			if (Application.isPlaying)
			{
				for (int j = 0; j < feet.Length; j++)
				{
					this.legs[j].Initiate(this, feet[j]);
				}
				this.pelvis.Initiate(this);
				this.initiated = true;
			}
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x00011A0C File Offset: 0x0000FC0C
		public void Update()
		{
			if (!this.initiated)
			{
				return;
			}
			if (this.layers == 0)
			{
				this.LogWarning("Grounding layers are set to nothing. Please add a ground layer.");
			}
			this.maxStep = Mathf.Clamp(this.maxStep, 0f, this.maxStep);
			this.footRadius = Mathf.Clamp(this.footRadius, 0.0001f, this.maxStep);
			this.pelvisDamper = Mathf.Clamp(this.pelvisDamper, 0f, 1f);
			this.rootSphereCastRadius = Mathf.Clamp(this.rootSphereCastRadius, 0.0001f, this.rootSphereCastRadius);
			this.maxFootRotationAngle = Mathf.Clamp(this.maxFootRotationAngle, 0f, 90f);
			this.prediction = Mathf.Clamp(this.prediction, 0f, this.prediction);
			this.footSpeed = Mathf.Clamp(this.footSpeed, 0f, this.footSpeed);
			this.rootHit = this.GetRootHit(10f);
			float num = float.NegativeInfinity;
			float num2 = float.PositiveInfinity;
			this.isGrounded = false;
			foreach (Grounding.Leg leg in this.legs)
			{
				leg.Process();
				if (leg.IKOffset > num)
				{
					num = leg.IKOffset;
				}
				if (leg.IKOffset < num2)
				{
					num2 = leg.IKOffset;
				}
				if (leg.isGrounded)
				{
					this.isGrounded = true;
				}
			}
			this.pelvis.Process(-num * this.lowerPelvisWeight, -num2 * this.liftPelvisWeight, this.isGrounded);
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x00011B98 File Offset: 0x0000FD98
		public Vector3 GetLegsPlaneNormal()
		{
			if (!this.initiated)
			{
				return Vector3.up;
			}
			Vector3 up = this.up;
			Vector3 vector = up;
			for (int i = 0; i < this.legs.Length; i++)
			{
				Vector3 vector2 = this.legs[i].IKPosition - this.root.position;
				Vector3 vector3 = up;
				Vector3 vector4 = vector2;
				Vector3.OrthoNormalize(ref vector3, ref vector4);
				vector = Quaternion.FromToRotation(vector4, vector2) * vector;
			}
			return vector;
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x00011C0C File Offset: 0x0000FE0C
		public void Reset()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			this.pelvis.Reset();
			Grounding.Leg[] legs = this.legs;
			for (int i = 0; i < legs.Length; i++)
			{
				legs[i].Reset();
			}
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x00011C49 File Offset: 0x0000FE49
		public void LogWarning(string message)
		{
			Warning.Log(message, this.root, false);
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000C00 RID: 3072 RVA: 0x00011C58 File Offset: 0x0000FE58
		public Vector3 up
		{
			get
			{
				if (!this.useRootRotation)
				{
					return Vector3.up;
				}
				return this.root.up;
			}
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x00011C73 File Offset: 0x0000FE73
		public float GetVerticalOffset(Vector3 p1, Vector3 p2)
		{
			if (this.useRootRotation)
			{
				return (Quaternion.Inverse(this.root.rotation) * (p1 - p2)).y;
			}
			return p1.y - p2.y;
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x00011CAC File Offset: 0x0000FEAC
		public Vector3 Flatten(Vector3 v)
		{
			if (this.useRootRotation)
			{
				Vector3 vector = v;
				Vector3 up = this.root.up;
				Vector3.OrthoNormalize(ref up, ref vector);
				return Vector3.Project(v, vector);
			}
			v.y = 0f;
			return v;
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000C03 RID: 3075 RVA: 0x00011CED File Offset: 0x0000FEED
		private bool useRootRotation
		{
			get
			{
				return this.rotateSolver && !(this.root.up == Vector3.up);
			}
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x00011D13 File Offset: 0x0000FF13
		public Vector3 GetFootCenterOffset()
		{
			return this.root.forward * this.footRadius + this.root.forward * this.footCenterOffset;
		}

		// Token: 0x04000845 RID: 2117
		[Tooltip("Layers to ground the character to. Make sure to exclude the layer of the character controller.")]
		public LayerMask layers;

		// Token: 0x04000846 RID: 2118
		[Tooltip("Max step height. Maximum vertical distance of Grounding from the root of the character.")]
		public float maxStep = 0.5f;

		// Token: 0x04000847 RID: 2119
		[Tooltip("The height offset of the root.")]
		public float heightOffset;

		// Token: 0x04000848 RID: 2120
		[Tooltip("The speed of moving the feet up/down.")]
		public float footSpeed = 2.5f;

		// Token: 0x04000849 RID: 2121
		[Tooltip("CapsuleCast radius. Should match approximately with the size of the feet.")]
		public float footRadius = 0.15f;

		// Token: 0x0400084A RID: 2122
		[Tooltip("Offset of the foot center along character forward axis.")]
		[HideInInspector]
		public float footCenterOffset;

		// Token: 0x0400084B RID: 2123
		[Tooltip("Amount of velocity based prediction of the foot positions.")]
		public float prediction = 0.05f;

		// Token: 0x0400084C RID: 2124
		[Tooltip("Weight of rotating the feet to the ground normal offset.")]
		[Range(0f, 1f)]
		public float footRotationWeight = 1f;

		// Token: 0x0400084D RID: 2125
		[Tooltip("Speed of slerping the feet to their grounded rotations.")]
		public float footRotationSpeed = 7f;

		// Token: 0x0400084E RID: 2126
		[Tooltip("Max Foot Rotation Angle. Max angular offset from the foot's rotation.")]
		[Range(0f, 90f)]
		public float maxFootRotationAngle = 45f;

		// Token: 0x0400084F RID: 2127
		[Tooltip("If true, solver will rotate with the character root so the character can be grounded for example to spherical planets. For performance reasons leave this off unless needed.")]
		public bool rotateSolver;

		// Token: 0x04000850 RID: 2128
		[Tooltip("The speed of moving the character up/down.")]
		public float pelvisSpeed = 5f;

		// Token: 0x04000851 RID: 2129
		[Tooltip("Used for smoothing out vertical pelvis movement (range 0 - 1).")]
		[Range(0f, 1f)]
		public float pelvisDamper;

		// Token: 0x04000852 RID: 2130
		[Tooltip("The weight of lowering the pelvis to the lowest foot.")]
		public float lowerPelvisWeight = 1f;

		// Token: 0x04000853 RID: 2131
		[Tooltip("The weight of lifting the pelvis to the highest foot. This is useful when you don't want the feet to go too high relative to the body when crouching.")]
		public float liftPelvisWeight;

		// Token: 0x04000854 RID: 2132
		[Tooltip("The radius of the spherecast from the root that determines whether the character root is grounded.")]
		public float rootSphereCastRadius = 0.1f;

		// Token: 0x04000855 RID: 2133
		[Tooltip("If false, keeps the foot that is over a ledge at the root level. If true, lowers the overstepping foot and body by the 'Max Step' value.")]
		public bool overstepFallsDown = true;

		// Token: 0x04000856 RID: 2134
		[Tooltip("The raycasting quality. Fastest is a single raycast per foot, Simple is three raycasts, Best is one raycast and a capsule cast per foot.")]
		public Grounding.Quality quality = Grounding.Quality.Best;

		// Token: 0x0400085C RID: 2140
		private bool initiated;

		// Token: 0x0200026A RID: 618
		[Serializable]
		public enum Quality
		{
			// Token: 0x04000B9F RID: 2975
			Fastest,
			// Token: 0x04000BA0 RID: 2976
			Simple,
			// Token: 0x04000BA1 RID: 2977
			Best
		}

		// Token: 0x0200026B RID: 619
		public class Leg
		{
			// Token: 0x1700008C RID: 140
			// (get) Token: 0x06001193 RID: 4499 RVA: 0x00030B23 File Offset: 0x0002ED23
			// (set) Token: 0x06001194 RID: 4500 RVA: 0x00030B2B File Offset: 0x0002ED2B
			public bool isGrounded { get; private set; }

			// Token: 0x1700008D RID: 141
			// (get) Token: 0x06001195 RID: 4501 RVA: 0x00030B34 File Offset: 0x0002ED34
			// (set) Token: 0x06001196 RID: 4502 RVA: 0x00030B3C File Offset: 0x0002ED3C
			public Vector3 IKPosition { get; private set; }

			// Token: 0x1700008E RID: 142
			// (get) Token: 0x06001197 RID: 4503 RVA: 0x00030B45 File Offset: 0x0002ED45
			// (set) Token: 0x06001198 RID: 4504 RVA: 0x00030B4D File Offset: 0x0002ED4D
			public bool initiated { get; private set; }

			// Token: 0x1700008F RID: 143
			// (get) Token: 0x06001199 RID: 4505 RVA: 0x00030B56 File Offset: 0x0002ED56
			// (set) Token: 0x0600119A RID: 4506 RVA: 0x00030B5E File Offset: 0x0002ED5E
			public float heightFromGround { get; private set; }

			// Token: 0x17000090 RID: 144
			// (get) Token: 0x0600119B RID: 4507 RVA: 0x00030B67 File Offset: 0x0002ED67
			// (set) Token: 0x0600119C RID: 4508 RVA: 0x00030B6F File Offset: 0x0002ED6F
			public Vector3 velocity { get; private set; }

			// Token: 0x17000091 RID: 145
			// (get) Token: 0x0600119D RID: 4509 RVA: 0x00030B78 File Offset: 0x0002ED78
			// (set) Token: 0x0600119E RID: 4510 RVA: 0x00030B80 File Offset: 0x0002ED80
			public Transform transform { get; private set; }

			// Token: 0x17000092 RID: 146
			// (get) Token: 0x0600119F RID: 4511 RVA: 0x00030B89 File Offset: 0x0002ED89
			// (set) Token: 0x060011A0 RID: 4512 RVA: 0x00030B91 File Offset: 0x0002ED91
			public float IKOffset { get; private set; }

			// Token: 0x17000093 RID: 147
			// (get) Token: 0x060011A1 RID: 4513 RVA: 0x00030B9A File Offset: 0x0002ED9A
			// (set) Token: 0x060011A2 RID: 4514 RVA: 0x00030BA2 File Offset: 0x0002EDA2
			public RaycastHit heelHit { get; private set; }

			// Token: 0x17000094 RID: 148
			// (get) Token: 0x060011A3 RID: 4515 RVA: 0x00030BAB File Offset: 0x0002EDAB
			// (set) Token: 0x060011A4 RID: 4516 RVA: 0x00030BB3 File Offset: 0x0002EDB3
			public RaycastHit capsuleHit { get; private set; }

			// Token: 0x17000095 RID: 149
			// (get) Token: 0x060011A5 RID: 4517 RVA: 0x00030BBC File Offset: 0x0002EDBC
			public RaycastHit GetHitPoint
			{
				get
				{
					if (this.grounding.quality == Grounding.Quality.Best)
					{
						return this.capsuleHit;
					}
					return this.heelHit;
				}
			}

			// Token: 0x060011A6 RID: 4518 RVA: 0x00030BD9 File Offset: 0x0002EDD9
			public void SetFootPosition(Vector3 position)
			{
				this.doOverrideFootPosition = true;
				this.overrideFootPosition = position;
			}

			// Token: 0x060011A7 RID: 4519 RVA: 0x00030BEC File Offset: 0x0002EDEC
			public void Initiate(Grounding grounding, Transform transform)
			{
				this.initiated = false;
				this.grounding = grounding;
				this.transform = transform;
				this.up = Vector3.up;
				this.IKPosition = transform.position;
				this.rotationOffset = Quaternion.identity;
				this.initiated = true;
				this.OnEnable();
			}

			// Token: 0x060011A8 RID: 4520 RVA: 0x00030C3D File Offset: 0x0002EE3D
			public void OnEnable()
			{
				if (!this.initiated)
				{
					return;
				}
				this.lastPosition = this.transform.position;
				this.lastTime = Time.deltaTime;
			}

			// Token: 0x060011A9 RID: 4521 RVA: 0x00030C64 File Offset: 0x0002EE64
			public void Reset()
			{
				this.lastPosition = this.transform.position;
				this.lastTime = Time.deltaTime;
				this.IKOffset = 0f;
				this.IKPosition = this.transform.position;
				this.rotationOffset = Quaternion.identity;
			}

			// Token: 0x060011AA RID: 4522 RVA: 0x00030CB4 File Offset: 0x0002EEB4
			public void Process()
			{
				if (!this.initiated)
				{
					return;
				}
				if (this.grounding.maxStep <= 0f)
				{
					return;
				}
				this.transformPosition = (this.doOverrideFootPosition ? this.overrideFootPosition : this.transform.position);
				this.doOverrideFootPosition = false;
				this.deltaTime = Time.time - this.lastTime;
				this.lastTime = Time.time;
				if (this.deltaTime == 0f)
				{
					return;
				}
				this.up = this.grounding.up;
				this.heightFromGround = float.PositiveInfinity;
				this.velocity = (this.transformPosition - this.lastPosition) / this.deltaTime;
				this.velocity = this.grounding.Flatten(this.velocity);
				this.lastPosition = this.transformPosition;
				Vector3 vector = this.velocity * this.grounding.prediction;
				if (this.grounding.footRadius <= 0f)
				{
					this.grounding.quality = Grounding.Quality.Fastest;
				}
				switch (this.grounding.quality)
				{
				case Grounding.Quality.Fastest:
				{
					RaycastHit raycastHit = this.GetRaycastHit(vector);
					this.SetFootToPoint(raycastHit.normal, raycastHit.point);
					break;
				}
				case Grounding.Quality.Simple:
				{
					this.heelHit = this.GetRaycastHit(Vector3.zero);
					Vector3 vector2 = this.grounding.GetFootCenterOffset();
					if (this.invertFootCenter)
					{
						vector2 = -vector2;
					}
					RaycastHit raycastHit2 = this.GetRaycastHit(vector2 + vector);
					RaycastHit raycastHit3 = this.GetRaycastHit(this.grounding.root.right * this.grounding.footRadius * 0.5f);
					Vector3 vector3 = Vector3.Cross(raycastHit2.point - this.heelHit.point, raycastHit3.point - this.heelHit.point).normalized;
					if (Vector3.Dot(vector3, this.up) < 0f)
					{
						vector3 = -vector3;
					}
					this.SetFootToPlane(vector3, this.heelHit.point, this.heelHit.point);
					break;
				}
				case Grounding.Quality.Best:
					this.heelHit = this.GetRaycastHit(this.invertFootCenter ? (-this.grounding.GetFootCenterOffset()) : Vector3.zero);
					this.capsuleHit = this.GetCapsuleHit(vector);
					this.SetFootToPlane(this.capsuleHit.normal, this.capsuleHit.point, this.heelHit.point);
					break;
				}
				this.isGrounded = this.heightFromGround < this.grounding.maxStep;
				float num = this.stepHeightFromGround;
				if (!this.grounding.rootGrounded)
				{
					num = 0f;
				}
				this.IKOffset = Interp.LerpValue(this.IKOffset, num, this.grounding.footSpeed, this.grounding.footSpeed);
				this.IKOffset = Mathf.Lerp(this.IKOffset, num, this.deltaTime * this.grounding.footSpeed);
				float verticalOffset = this.grounding.GetVerticalOffset(this.transformPosition, this.grounding.root.position);
				float num2 = Mathf.Clamp(this.grounding.maxStep - verticalOffset, 0f, this.grounding.maxStep);
				this.IKOffset = Mathf.Clamp(this.IKOffset, -num2, this.IKOffset);
				this.RotateFoot();
				this.IKPosition = this.transformPosition - this.up * this.IKOffset;
				float footRotationWeight = this.grounding.footRotationWeight;
				this.rotationOffset = ((footRotationWeight >= 1f) ? this.r : Quaternion.Slerp(Quaternion.identity, this.r, footRotationWeight));
			}

			// Token: 0x17000096 RID: 150
			// (get) Token: 0x060011AB RID: 4523 RVA: 0x000310AF File Offset: 0x0002F2AF
			public float stepHeightFromGround
			{
				get
				{
					return Mathf.Clamp(this.heightFromGround, -this.grounding.maxStep, this.grounding.maxStep);
				}
			}

			// Token: 0x060011AC RID: 4524 RVA: 0x000310D4 File Offset: 0x0002F2D4
			private RaycastHit GetCapsuleHit(Vector3 offsetFromHeel)
			{
				RaycastHit raycastHit = default(RaycastHit);
				Vector3 vector = this.grounding.GetFootCenterOffset();
				if (this.invertFootCenter)
				{
					vector = -vector;
				}
				Vector3 vector2 = this.transformPosition + vector;
				if (this.grounding.overstepFallsDown)
				{
					raycastHit.point = vector2 - this.up * this.grounding.maxStep;
				}
				else
				{
					raycastHit.point = new Vector3(vector2.x, this.grounding.root.position.y, vector2.z);
				}
				raycastHit.normal = this.up;
				Vector3 vector3 = vector2 + this.grounding.maxStep * this.up;
				Vector3 vector4 = vector3 + offsetFromHeel;
				if (Physics.CapsuleCast(vector3, vector4, this.grounding.footRadius, -this.up, out raycastHit, this.grounding.maxStep * 2f, this.grounding.layers) && float.IsNaN(raycastHit.point.x))
				{
					raycastHit.point = vector2 - this.up * this.grounding.maxStep * 2f;
					raycastHit.normal = this.up;
				}
				if (raycastHit.point == Vector3.zero && raycastHit.normal == Vector3.zero)
				{
					if (this.grounding.overstepFallsDown)
					{
						raycastHit.point = vector2 - this.up * this.grounding.maxStep;
					}
					else
					{
						raycastHit.point = new Vector3(vector2.x, this.grounding.root.position.y, vector2.z);
					}
				}
				return raycastHit;
			}

			// Token: 0x060011AD RID: 4525 RVA: 0x000312B8 File Offset: 0x0002F4B8
			private RaycastHit GetRaycastHit(Vector3 offsetFromHeel)
			{
				RaycastHit raycastHit = default(RaycastHit);
				Vector3 vector = this.transformPosition + offsetFromHeel;
				if (this.grounding.overstepFallsDown)
				{
					raycastHit.point = vector - this.up * this.grounding.maxStep;
				}
				else
				{
					raycastHit.point = new Vector3(vector.x, this.grounding.root.position.y, vector.z);
				}
				raycastHit.normal = this.up;
				if (this.grounding.maxStep <= 0f)
				{
					return raycastHit;
				}
				Physics.Raycast(vector + this.grounding.maxStep * this.up, -this.up, out raycastHit, this.grounding.maxStep * 2f, this.grounding.layers);
				if (raycastHit.point == Vector3.zero && raycastHit.normal == Vector3.zero)
				{
					if (this.grounding.overstepFallsDown)
					{
						raycastHit.point = vector - this.up * this.grounding.maxStep;
					}
					else
					{
						raycastHit.point = new Vector3(vector.x, this.grounding.root.position.y, vector.z);
					}
				}
				return raycastHit;
			}

			// Token: 0x060011AE RID: 4526 RVA: 0x00031430 File Offset: 0x0002F630
			private Vector3 RotateNormal(Vector3 normal)
			{
				if (this.grounding.quality == Grounding.Quality.Best)
				{
					return normal;
				}
				return Vector3.RotateTowards(this.up, normal, this.grounding.maxFootRotationAngle * 0.017453292f, this.deltaTime);
			}

			// Token: 0x060011AF RID: 4527 RVA: 0x00031465 File Offset: 0x0002F665
			private void SetFootToPoint(Vector3 normal, Vector3 point)
			{
				this.toHitNormal = Quaternion.FromToRotation(this.up, this.RotateNormal(normal));
				this.heightFromGround = this.GetHeightFromGround(point);
			}

			// Token: 0x060011B0 RID: 4528 RVA: 0x0003148C File Offset: 0x0002F68C
			private void SetFootToPlane(Vector3 planeNormal, Vector3 planePoint, Vector3 heelHitPoint)
			{
				planeNormal = this.RotateNormal(planeNormal);
				this.toHitNormal = Quaternion.FromToRotation(this.up, planeNormal);
				Vector3 vector = V3Tools.LineToPlane(this.transformPosition + this.up * this.grounding.maxStep, -this.up, planeNormal, planePoint);
				this.heightFromGround = this.GetHeightFromGround(vector);
				float heightFromGround = this.GetHeightFromGround(heelHitPoint);
				this.heightFromGround = Mathf.Clamp(this.heightFromGround, float.NegativeInfinity, heightFromGround);
			}

			// Token: 0x060011B1 RID: 4529 RVA: 0x00031514 File Offset: 0x0002F714
			private float GetHeightFromGround(Vector3 hitPoint)
			{
				return this.grounding.GetVerticalOffset(this.transformPosition, hitPoint) - this.rootYOffset;
			}

			// Token: 0x060011B2 RID: 4530 RVA: 0x00031530 File Offset: 0x0002F730
			private void RotateFoot()
			{
				Quaternion rotationOffsetTarget = this.GetRotationOffsetTarget();
				this.r = Quaternion.Slerp(this.r, rotationOffsetTarget, this.deltaTime * this.grounding.footRotationSpeed);
			}

			// Token: 0x060011B3 RID: 4531 RVA: 0x00031568 File Offset: 0x0002F768
			private Quaternion GetRotationOffsetTarget()
			{
				if (this.grounding.maxFootRotationAngle <= 0f)
				{
					return Quaternion.identity;
				}
				if (this.grounding.maxFootRotationAngle >= 180f)
				{
					return this.toHitNormal;
				}
				return Quaternion.RotateTowards(Quaternion.identity, this.toHitNormal, this.grounding.maxFootRotationAngle);
			}

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x060011B4 RID: 4532 RVA: 0x000315C1 File Offset: 0x0002F7C1
			private float rootYOffset
			{
				get
				{
					return this.grounding.GetVerticalOffset(this.transformPosition, this.grounding.root.position - this.up * this.grounding.heightOffset);
				}
			}

			// Token: 0x04000BA4 RID: 2980
			public Quaternion rotationOffset = Quaternion.identity;

			// Token: 0x04000BAA RID: 2986
			public bool invertFootCenter;

			// Token: 0x04000BAD RID: 2989
			private Grounding grounding;

			// Token: 0x04000BAE RID: 2990
			private float lastTime;

			// Token: 0x04000BAF RID: 2991
			private float deltaTime;

			// Token: 0x04000BB0 RID: 2992
			private Vector3 lastPosition;

			// Token: 0x04000BB1 RID: 2993
			private Quaternion toHitNormal;

			// Token: 0x04000BB2 RID: 2994
			private Quaternion r;

			// Token: 0x04000BB3 RID: 2995
			private Vector3 up = Vector3.up;

			// Token: 0x04000BB4 RID: 2996
			private bool doOverrideFootPosition;

			// Token: 0x04000BB5 RID: 2997
			private Vector3 overrideFootPosition;

			// Token: 0x04000BB6 RID: 2998
			private Vector3 transformPosition;
		}

		// Token: 0x0200026C RID: 620
		public class Pelvis
		{
			// Token: 0x17000098 RID: 152
			// (get) Token: 0x060011B6 RID: 4534 RVA: 0x0003161D File Offset: 0x0002F81D
			// (set) Token: 0x060011B7 RID: 4535 RVA: 0x00031625 File Offset: 0x0002F825
			public Vector3 IKOffset { get; private set; }

			// Token: 0x17000099 RID: 153
			// (get) Token: 0x060011B8 RID: 4536 RVA: 0x0003162E File Offset: 0x0002F82E
			// (set) Token: 0x060011B9 RID: 4537 RVA: 0x00031636 File Offset: 0x0002F836
			public float heightOffset { get; private set; }

			// Token: 0x060011BA RID: 4538 RVA: 0x0003163F File Offset: 0x0002F83F
			public void Initiate(Grounding grounding)
			{
				this.grounding = grounding;
				this.initiated = true;
				this.OnEnable();
			}

			// Token: 0x060011BB RID: 4539 RVA: 0x00031655 File Offset: 0x0002F855
			public void Reset()
			{
				this.lastRootPosition = this.grounding.root.transform.position;
				this.lastTime = Time.deltaTime;
				this.IKOffset = Vector3.zero;
				this.heightOffset = 0f;
			}

			// Token: 0x060011BC RID: 4540 RVA: 0x00031693 File Offset: 0x0002F893
			public void OnEnable()
			{
				if (!this.initiated)
				{
					return;
				}
				this.lastRootPosition = this.grounding.root.transform.position;
				this.lastTime = Time.time;
			}

			// Token: 0x060011BD RID: 4541 RVA: 0x000316C4 File Offset: 0x0002F8C4
			public void Process(float lowestOffset, float highestOffset, bool isGrounded)
			{
				if (!this.initiated)
				{
					return;
				}
				float num = Time.time - this.lastTime;
				this.lastTime = Time.time;
				if (num <= 0f)
				{
					return;
				}
				float num2 = lowestOffset + highestOffset;
				if (!this.grounding.rootGrounded)
				{
					num2 = 0f;
				}
				this.heightOffset = Mathf.Lerp(this.heightOffset, num2, num * this.grounding.pelvisSpeed);
				Vector3 vector = this.grounding.root.position - this.lastRootPosition;
				this.lastRootPosition = this.grounding.root.position;
				this.damperF = Interp.LerpValue(this.damperF, isGrounded ? 1f : 0f, 1f, 10f);
				this.heightOffset -= this.grounding.GetVerticalOffset(vector, Vector3.zero) * this.grounding.pelvisDamper * this.damperF;
				this.IKOffset = this.grounding.up * this.heightOffset;
			}

			// Token: 0x04000BB9 RID: 3001
			private Grounding grounding;

			// Token: 0x04000BBA RID: 3002
			private Vector3 lastRootPosition;

			// Token: 0x04000BBB RID: 3003
			private float damperF;

			// Token: 0x04000BBC RID: 3004
			private bool initiated;

			// Token: 0x04000BBD RID: 3005
			private float lastTime;
		}
	}
}
