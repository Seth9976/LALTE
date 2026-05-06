using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001E2 RID: 482
	[HelpURL("https://www.youtube.com/watch?v=-TDZpNjt2mk&index=15&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Interaction System/Interaction Trigger")]
	public class InteractionTrigger : MonoBehaviour
	{
		// Token: 0x06000E5B RID: 3675 RVA: 0x00022B58 File Offset: 0x00020D58
		[ContextMenu("User Manual")]
		private void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page10.html");
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x00022B64 File Offset: 0x00020D64
		[ContextMenu("Scrpt Reference")]
		private void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_interaction_trigger.html");
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x00022B70 File Offset: 0x00020D70
		[ContextMenu("TUTORIAL VIDEO")]
		private void OpenTutorial4()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=-TDZpNjt2mk&index=15&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6");
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x00022B7C File Offset: 0x00020D7C
		[ContextMenu("Support Group")]
		private void SupportGroup()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x00022B88 File Offset: 0x00020D88
		[ContextMenu("Asset Store Thread")]
		private void ASThread()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x00022B94 File Offset: 0x00020D94
		private void Start()
		{
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x00022B98 File Offset: 0x00020D98
		public int GetBestRangeIndex(Transform character, Transform raycastFrom, RaycastHit raycastHit)
		{
			if (base.GetComponent<Collider>() == null)
			{
				Warning.Log("Using the InteractionTrigger requires a Collider component.", base.transform, false);
				return -1;
			}
			int num = -1;
			float num2 = 180f;
			float num3 = 0f;
			for (int i = 0; i < this.ranges.Length; i++)
			{
				if (this.ranges[i].IsInRange(character, raycastFrom, raycastHit, base.transform, out num3) && num3 <= num2)
				{
					num2 = num3;
					num = i;
				}
			}
			return num;
		}

		// Token: 0x04000A1C RID: 2588
		[Tooltip("The valid ranges of the character's and/or it's camera's position for triggering interaction when the character is in contact with the collider of this trigger.")]
		public InteractionTrigger.Range[] ranges = new InteractionTrigger.Range[0];

		// Token: 0x0200028D RID: 653
		[Serializable]
		public class CharacterPosition
		{
			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x060012A0 RID: 4768 RVA: 0x00037833 File Offset: 0x00035A33
			public Vector3 offset3D
			{
				get
				{
					return new Vector3(this.offset.x, 0f, this.offset.y);
				}
			}

			// Token: 0x170000C3 RID: 195
			// (get) Token: 0x060012A1 RID: 4769 RVA: 0x00037855 File Offset: 0x00035A55
			public Vector3 direction3D
			{
				get
				{
					return Quaternion.AngleAxis(this.angleOffset, Vector3.up) * Vector3.forward;
				}
			}

			// Token: 0x060012A2 RID: 4770 RVA: 0x00037874 File Offset: 0x00035A74
			public bool IsInRange(Transform character, Transform trigger, out float error)
			{
				error = 0f;
				if (!this.use)
				{
					return true;
				}
				error = 180f;
				if (this.radius <= 0f)
				{
					return false;
				}
				if (this.maxAngle <= 0f)
				{
					return false;
				}
				Vector3 forward = trigger.forward;
				if (this.fixYAxis)
				{
					forward.y = 0f;
				}
				if (forward == Vector3.zero)
				{
					return false;
				}
				Vector3 vector = (this.fixYAxis ? Vector3.up : trigger.up);
				Quaternion quaternion = Quaternion.LookRotation(forward, vector);
				Vector3 vector2 = trigger.position + quaternion * this.offset3D;
				Vector3 vector3 = (this.orbit ? trigger.position : vector2);
				Vector3 vector4 = character.position - vector3;
				Vector3.OrthoNormalize(ref vector, ref vector4);
				vector4 *= Vector3.Project(character.position - vector3, vector4).magnitude;
				if (this.orbit)
				{
					float magnitude = this.offset.magnitude;
					float magnitude2 = vector4.magnitude;
					if (magnitude2 < magnitude - this.radius || magnitude2 > magnitude + this.radius)
					{
						return false;
					}
				}
				else if (vector4.magnitude > this.radius)
				{
					return false;
				}
				Vector3 vector5 = quaternion * this.direction3D;
				Vector3.OrthoNormalize(ref vector, ref vector5);
				if (this.orbit)
				{
					Vector3 vector6 = vector2 - trigger.position;
					if (vector6 == Vector3.zero)
					{
						vector6 = Vector3.forward;
					}
					vector4 = Quaternion.Inverse(Quaternion.LookRotation(vector6, vector)) * vector4;
					vector5 = Quaternion.AngleAxis(Mathf.Atan2(vector4.x, vector4.z) * 57.29578f, vector) * vector5;
				}
				float num = Vector3.Angle(vector5, character.forward);
				if (num > this.maxAngle)
				{
					return false;
				}
				error = num / this.maxAngle * 180f;
				return true;
			}

			// Token: 0x04000CE8 RID: 3304
			[Tooltip("If false, will not care where the character stands, as long as it is in contact with the trigger collider.")]
			public bool use;

			// Token: 0x04000CE9 RID: 3305
			[Tooltip("The offset of the character's position relative to the trigger in XZ plane. Y position of the character is unlimited as long as it is contact with the collider.")]
			public Vector2 offset;

			// Token: 0x04000CEA RID: 3306
			[Tooltip("Angle offset from the default forward direction.")]
			[Range(-180f, 180f)]
			public float angleOffset;

			// Token: 0x04000CEB RID: 3307
			[Tooltip("Max angular offset of the character's forward from the direction of this trigger.")]
			[Range(0f, 180f)]
			public float maxAngle = 45f;

			// Token: 0x04000CEC RID: 3308
			[Tooltip("Max offset of the character's position from this range's center.")]
			public float radius = 0.5f;

			// Token: 0x04000CED RID: 3309
			[Tooltip("If true, will rotate the trigger around it's Y axis relative to the position of the character, so the object can be interacted with from all sides.")]
			public bool orbit;

			// Token: 0x04000CEE RID: 3310
			[Tooltip("Fixes the Y axis of the trigger to Vector3.up. This makes the trigger symmetrical relative to the object. For example a gun will be able to be picked up from the same direction relative to the barrel no matter which side the gun is resting on.")]
			public bool fixYAxis;
		}

		// Token: 0x0200028E RID: 654
		[Serializable]
		public class CameraPosition
		{
			// Token: 0x060012A4 RID: 4772 RVA: 0x00037A80 File Offset: 0x00035C80
			public Quaternion GetRotation()
			{
				Vector3 forward = this.lookAtTarget.transform.forward;
				if (this.fixYAxis)
				{
					forward.y = 0f;
				}
				if (forward == Vector3.zero)
				{
					return Quaternion.identity;
				}
				Vector3 vector = (this.fixYAxis ? Vector3.up : this.lookAtTarget.transform.up);
				return Quaternion.LookRotation(forward, vector);
			}

			// Token: 0x060012A5 RID: 4773 RVA: 0x00037AEC File Offset: 0x00035CEC
			public bool IsInRange(Transform raycastFrom, RaycastHit hit, Transform trigger, out float error)
			{
				error = 0f;
				if (this.lookAtTarget == null)
				{
					return true;
				}
				error = 180f;
				if (raycastFrom == null)
				{
					return false;
				}
				if (hit.collider != this.lookAtTarget)
				{
					return false;
				}
				if (hit.distance > this.maxDistance)
				{
					return false;
				}
				if (this.direction == Vector3.zero)
				{
					return false;
				}
				if (this.maxDistance <= 0f)
				{
					return false;
				}
				if (this.maxAngle <= 0f)
				{
					return false;
				}
				Vector3 vector = this.GetRotation() * this.direction;
				float num = Vector3.Angle(raycastFrom.position - hit.point, vector);
				if (num > this.maxAngle)
				{
					return false;
				}
				error = num / this.maxAngle * 180f;
				return true;
			}

			// Token: 0x04000CEF RID: 3311
			[Tooltip("What the camera should be looking at to trigger the interaction? If null, this camera position will not be used.")]
			public Collider lookAtTarget;

			// Token: 0x04000CF0 RID: 3312
			[Tooltip("The direction from the lookAtTarget towards the camera (in lookAtTarget's space).")]
			public Vector3 direction = -Vector3.forward;

			// Token: 0x04000CF1 RID: 3313
			[Tooltip("Max distance from the lookAtTarget to the camera.")]
			public float maxDistance = 0.5f;

			// Token: 0x04000CF2 RID: 3314
			[Tooltip("Max angle between the direction and the direction towards the camera.")]
			[Range(0f, 180f)]
			public float maxAngle = 45f;

			// Token: 0x04000CF3 RID: 3315
			[Tooltip("Fixes the Y axis of the trigger to Vector3.up. This makes the trigger symmetrical relative to the object.")]
			public bool fixYAxis;
		}

		// Token: 0x0200028F RID: 655
		[Serializable]
		public class Range
		{
			// Token: 0x060012A7 RID: 4775 RVA: 0x00037BF4 File Offset: 0x00035DF4
			public bool IsInRange(Transform character, Transform raycastFrom, RaycastHit raycastHit, Transform trigger, out float maxError)
			{
				maxError = 0f;
				float num = 0f;
				float num2 = 0f;
				if (!this.characterPosition.IsInRange(character, trigger, out num))
				{
					return false;
				}
				if (!this.cameraPosition.IsInRange(raycastFrom, raycastHit, trigger, out num2))
				{
					return false;
				}
				maxError = Mathf.Max(num, num2);
				return true;
			}

			// Token: 0x04000CF4 RID: 3316
			[HideInInspector]
			[SerializeField]
			public string name;

			// Token: 0x04000CF5 RID: 3317
			[HideInInspector]
			[SerializeField]
			public bool show = true;

			// Token: 0x04000CF6 RID: 3318
			[Tooltip("The range for the character's position and rotation.")]
			public InteractionTrigger.CharacterPosition characterPosition;

			// Token: 0x04000CF7 RID: 3319
			[Tooltip("The range for the character camera's position and rotation.")]
			public InteractionTrigger.CameraPosition cameraPosition;

			// Token: 0x04000CF8 RID: 3320
			[Tooltip("Definitions of the interactions associated with this range.")]
			public InteractionTrigger.Range.Interaction[] interactions;

			// Token: 0x020002BB RID: 699
			[Serializable]
			public class Interaction
			{
				// Token: 0x04000DFC RID: 3580
				[Tooltip("The InteractionObject to interact with.")]
				public InteractionObject interactionObject;

				// Token: 0x04000DFD RID: 3581
				[Tooltip("The effectors to interact with.")]
				public FullBodyBipedEffector[] effectors;
			}
		}
	}
}
