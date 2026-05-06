using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001E1 RID: 481
	[HelpURL("https://www.youtube.com/watch?v=r5jiZnsDH3M")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Interaction System/Interaction Target")]
	public class InteractionTarget : MonoBehaviour
	{
		// Token: 0x06000E4F RID: 3663 RVA: 0x000228F5 File Offset: 0x00020AF5
		[ContextMenu("User Manual")]
		private void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page10.html");
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x00022901 File Offset: 0x00020B01
		[ContextMenu("Scrpt Reference")]
		private void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_interaction_target.html");
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x0002290D File Offset: 0x00020B0D
		[ContextMenu("TUTORIAL VIDEO (PART 1: BASICS)")]
		private void OpenTutorial1()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=r5jiZnsDH3M");
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x00022919 File Offset: 0x00020B19
		[ContextMenu("TUTORIAL VIDEO (PART 2: PICKING UP...)")]
		private void OpenTutorial2()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=eP9-zycoHLk");
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x00022925 File Offset: 0x00020B25
		[ContextMenu("TUTORIAL VIDEO (PART 3: ANIMATION)")]
		private void OpenTutorial3()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=sQfB2RcT1T4&index=14&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6");
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x00022931 File Offset: 0x00020B31
		[ContextMenu("TUTORIAL VIDEO (PART 4: TRIGGERS)")]
		private void OpenTutorial4()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=-TDZpNjt2mk&index=15&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6");
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x0002293D File Offset: 0x00020B3D
		[ContextMenu("Support Group")]
		private void SupportGroup()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x00022949 File Offset: 0x00020B49
		[ContextMenu("Asset Store Thread")]
		private void ASThread()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x00022958 File Offset: 0x00020B58
		public float GetValue(InteractionObject.WeightCurve.Type curveType)
		{
			for (int i = 0; i < this.multipliers.Length; i++)
			{
				if (this.multipliers[i].curve == curveType)
				{
					return this.multipliers[i].multiplier;
				}
			}
			return 1f;
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x0002299B File Offset: 0x00020B9B
		public void ResetRotation()
		{
			if (this.pivot != null)
			{
				this.pivot.localRotation = this.defaultLocalRotation;
			}
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x000229BC File Offset: 0x00020BBC
		public void RotateTo(Vector3 position)
		{
			if (this.pivot == null)
			{
				return;
			}
			if (this.pivot != this.lastPivot)
			{
				this.defaultLocalRotation = this.pivot.localRotation;
				this.lastPivot = this.pivot;
			}
			this.pivot.localRotation = this.defaultLocalRotation;
			if (this.twistWeight > 0f)
			{
				Vector3 vector = base.transform.position - this.pivot.position;
				Vector3 vector2 = this.pivot.rotation * this.twistAxis;
				Vector3 vector3 = vector2;
				Vector3.OrthoNormalize(ref vector3, ref vector);
				vector3 = vector2;
				Vector3 vector4 = position - this.pivot.position;
				Vector3.OrthoNormalize(ref vector3, ref vector4);
				Quaternion quaternion = QuaTools.FromToAroundAxis(vector, vector4, vector2);
				this.pivot.rotation = Quaternion.Lerp(Quaternion.identity, quaternion, this.twistWeight) * this.pivot.rotation;
			}
			if (this.swingWeight > 0f)
			{
				Quaternion quaternion2 = Quaternion.FromToRotation(base.transform.position - this.pivot.position, position - this.pivot.position);
				this.pivot.rotation = Quaternion.Lerp(Quaternion.identity, quaternion2, this.swingWeight) * this.pivot.rotation;
			}
		}

		// Token: 0x04000A12 RID: 2578
		[Tooltip("The type of the FBBIK effector.")]
		public FullBodyBipedEffector effectorType;

		// Token: 0x04000A13 RID: 2579
		[Tooltip("InteractionObject weight curve multipliers for this effector target.")]
		public InteractionTarget.Multiplier[] multipliers;

		// Token: 0x04000A14 RID: 2580
		[Tooltip("The interaction speed multiplier for this effector. This can be used to make interactions faster/slower for specific effectors.")]
		public float interactionSpeedMlp = 1f;

		// Token: 0x04000A15 RID: 2581
		[Tooltip("The pivot to twist/swing this interaction target about. For symmetric objects that can be interacted with from a certain angular range.")]
		public Transform pivot;

		// Token: 0x04000A16 RID: 2582
		[Tooltip("The axis of twisting the interaction target (blue line).")]
		public Vector3 twistAxis = Vector3.up;

		// Token: 0x04000A17 RID: 2583
		[Tooltip("The weight of twisting the interaction target towards the effector bone in the start of the interaction.")]
		public float twistWeight = 1f;

		// Token: 0x04000A18 RID: 2584
		[Tooltip("The weight of swinging the interaction target towards the effector bone in the start of the interaction. Swing is defined as a 3-DOF rotation around any axis, while twist is only around the twist axis.")]
		public float swingWeight;

		// Token: 0x04000A19 RID: 2585
		[Tooltip("If true, will twist/swing around the pivot only once at the start of the interaction. If false, will continue rotating throuout the whole interaction.")]
		public bool rotateOnce = true;

		// Token: 0x04000A1A RID: 2586
		private Quaternion defaultLocalRotation;

		// Token: 0x04000A1B RID: 2587
		private Transform lastPivot;

		// Token: 0x0200028C RID: 652
		[Serializable]
		public class Multiplier
		{
			// Token: 0x04000CE6 RID: 3302
			[Tooltip("The curve type (InteractionObject.WeightCurve.Type).")]
			public InteractionObject.WeightCurve.Type curve;

			// Token: 0x04000CE7 RID: 3303
			[Tooltip("Multiplier of the curve's value.")]
			public float multiplier;
		}
	}
}
