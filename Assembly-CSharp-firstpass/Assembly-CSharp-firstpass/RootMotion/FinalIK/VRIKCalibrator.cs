using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001FB RID: 507
	public static class VRIKCalibrator
	{
		// Token: 0x06000F0A RID: 3850 RVA: 0x000260B0 File Offset: 0x000242B0
		public static void RecalibrateScale(VRIK ik, VRIKCalibrator.Settings settings)
		{
			float num = (ik.solver.spine.headTarget.position.y - ik.references.root.position.y) / (ik.references.head.position.y - ik.references.root.position.y);
			ik.references.root.localScale *= num * settings.scaleMlp;
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x00026140 File Offset: 0x00024340
		public static VRIKCalibrator.CalibrationData Calibrate(VRIK ik, VRIKCalibrator.Settings settings, Transform headTracker, Transform bodyTracker = null, Transform leftHandTracker = null, Transform rightHandTracker = null, Transform leftFootTracker = null, Transform rightFootTracker = null)
		{
			if (!ik.solver.initiated)
			{
				Debug.LogError("Can not calibrate before VRIK has initiated.");
				return null;
			}
			if (headTracker == null)
			{
				Debug.LogError("Can not calibrate VRIK without the head tracker.");
				return null;
			}
			VRIKCalibrator.CalibrationData calibrationData = new VRIKCalibrator.CalibrationData();
			ik.solver.FixTransforms();
			Vector3 vector = headTracker.position + headTracker.rotation * Quaternion.LookRotation(settings.headTrackerForward, settings.headTrackerUp) * settings.headOffset;
			ik.references.root.position = new Vector3(vector.x, ik.references.root.position.y, vector.z);
			Vector3 vector2 = headTracker.rotation * settings.headTrackerForward;
			vector2.y = 0f;
			ik.references.root.rotation = Quaternion.LookRotation(vector2);
			Transform transform = ((ik.solver.spine.headTarget == null) ? new GameObject("Head Target").transform : ik.solver.spine.headTarget);
			transform.position = vector;
			transform.rotation = ik.references.head.rotation;
			transform.parent = headTracker;
			ik.solver.spine.headTarget = transform;
			float num = (transform.position.y - ik.references.root.position.y) / (ik.references.head.position.y - ik.references.root.position.y);
			ik.references.root.localScale *= num * settings.scaleMlp;
			if (bodyTracker != null)
			{
				Transform transform2 = ((ik.solver.spine.pelvisTarget == null) ? new GameObject("Pelvis Target").transform : ik.solver.spine.pelvisTarget);
				transform2.position = ik.references.pelvis.position;
				transform2.rotation = ik.references.pelvis.rotation;
				transform2.parent = bodyTracker;
				ik.solver.spine.pelvisTarget = transform2;
				ik.solver.spine.pelvisPositionWeight = settings.pelvisPositionWeight;
				ik.solver.spine.pelvisRotationWeight = settings.pelvisRotationWeight;
				ik.solver.plantFeet = false;
				ik.solver.spine.maxRootAngle = 180f;
			}
			else if (leftFootTracker != null && rightFootTracker != null)
			{
				ik.solver.spine.maxRootAngle = 0f;
			}
			if (leftHandTracker != null)
			{
				Transform transform3 = ((ik.solver.leftArm.target == null) ? new GameObject("Left Hand Target").transform : ik.solver.leftArm.target);
				transform3.position = leftHandTracker.position + leftHandTracker.rotation * Quaternion.LookRotation(settings.handTrackerForward, settings.handTrackerUp) * settings.handOffset;
				Vector3 vector3 = Vector3.Cross(ik.solver.leftArm.wristToPalmAxis, ik.solver.leftArm.palmToThumbAxis);
				transform3.rotation = QuaTools.MatchRotation(leftHandTracker.rotation * Quaternion.LookRotation(settings.handTrackerForward, settings.handTrackerUp), settings.handTrackerForward, settings.handTrackerUp, ik.solver.leftArm.wristToPalmAxis, vector3);
				transform3.parent = leftHandTracker;
				ik.solver.leftArm.target = transform3;
				ik.solver.leftArm.positionWeight = 1f;
				ik.solver.leftArm.rotationWeight = 1f;
			}
			else
			{
				ik.solver.leftArm.positionWeight = 0f;
				ik.solver.leftArm.rotationWeight = 0f;
			}
			if (rightHandTracker != null)
			{
				Transform transform4 = ((ik.solver.rightArm.target == null) ? new GameObject("Right Hand Target").transform : ik.solver.rightArm.target);
				transform4.position = rightHandTracker.position + rightHandTracker.rotation * Quaternion.LookRotation(settings.handTrackerForward, settings.handTrackerUp) * settings.handOffset;
				Vector3 vector4 = -Vector3.Cross(ik.solver.rightArm.wristToPalmAxis, ik.solver.rightArm.palmToThumbAxis);
				transform4.rotation = QuaTools.MatchRotation(rightHandTracker.rotation * Quaternion.LookRotation(settings.handTrackerForward, settings.handTrackerUp), settings.handTrackerForward, settings.handTrackerUp, ik.solver.rightArm.wristToPalmAxis, vector4);
				transform4.parent = rightHandTracker;
				ik.solver.rightArm.target = transform4;
				ik.solver.rightArm.positionWeight = 1f;
				ik.solver.rightArm.rotationWeight = 1f;
			}
			else
			{
				ik.solver.rightArm.positionWeight = 0f;
				ik.solver.rightArm.rotationWeight = 0f;
			}
			if (leftFootTracker != null)
			{
				VRIKCalibrator.CalibrateLeg(settings, leftFootTracker, ik.solver.leftLeg, (ik.references.leftToes != null) ? ik.references.leftToes : ik.references.leftFoot, ik.references.root.forward, true);
			}
			if (rightFootTracker != null)
			{
				VRIKCalibrator.CalibrateLeg(settings, rightFootTracker, ik.solver.rightLeg, (ik.references.rightToes != null) ? ik.references.rightToes : ik.references.rightFoot, ik.references.root.forward, false);
			}
			bool flag = bodyTracker != null || (leftFootTracker != null && rightFootTracker != null);
			VRIKRootController vrikrootController = ik.references.root.GetComponent<VRIKRootController>();
			if (flag)
			{
				if (vrikrootController == null)
				{
					vrikrootController = ik.references.root.gameObject.AddComponent<VRIKRootController>();
				}
				vrikrootController.Calibrate();
			}
			else if (vrikrootController != null)
			{
				global::UnityEngine.Object.Destroy(vrikrootController);
			}
			ik.solver.spine.minHeadHeight = 0f;
			ik.solver.locomotion.weight = ((bodyTracker == null && leftFootTracker == null && rightFootTracker == null) ? 1f : 0f);
			calibrationData.scale = ik.references.root.localScale.y;
			calibrationData.head = new VRIKCalibrator.CalibrationData.Target(ik.solver.spine.headTarget);
			calibrationData.pelvis = new VRIKCalibrator.CalibrationData.Target(ik.solver.spine.pelvisTarget);
			calibrationData.leftHand = new VRIKCalibrator.CalibrationData.Target(ik.solver.leftArm.target);
			calibrationData.rightHand = new VRIKCalibrator.CalibrationData.Target(ik.solver.rightArm.target);
			calibrationData.leftFoot = new VRIKCalibrator.CalibrationData.Target(ik.solver.leftLeg.target);
			calibrationData.rightFoot = new VRIKCalibrator.CalibrationData.Target(ik.solver.rightLeg.target);
			calibrationData.leftLegGoal = new VRIKCalibrator.CalibrationData.Target(ik.solver.leftLeg.bendGoal);
			calibrationData.rightLegGoal = new VRIKCalibrator.CalibrationData.Target(ik.solver.rightLeg.bendGoal);
			calibrationData.pelvisTargetRight = ((vrikrootController != null) ? vrikrootController.pelvisTargetRight : Vector3.zero);
			calibrationData.pelvisPositionWeight = ik.solver.spine.pelvisPositionWeight;
			calibrationData.pelvisRotationWeight = ik.solver.spine.pelvisRotationWeight;
			return calibrationData;
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x00026988 File Offset: 0x00024B88
		private static void CalibrateLeg(VRIKCalibrator.Settings settings, Transform tracker, IKSolverVR.Leg leg, Transform lastBone, Vector3 rootForward, bool isLeft)
		{
			string text = (isLeft ? "Left" : "Right");
			Transform transform = ((leg.target == null) ? new GameObject(text + " Foot Target").transform : leg.target);
			Quaternion quaternion = tracker.rotation * Quaternion.LookRotation(settings.footTrackerForward, settings.footTrackerUp);
			Vector3 vector = quaternion * Vector3.forward;
			vector.y = 0f;
			quaternion = Quaternion.LookRotation(vector);
			float num = (isLeft ? settings.footInwardOffset : (-settings.footInwardOffset));
			transform.position = tracker.position + quaternion * new Vector3(num, 0f, settings.footForwardOffset);
			transform.position = new Vector3(transform.position.x, lastBone.position.y, transform.position.z);
			transform.rotation = lastBone.rotation;
			Vector3 vector2 = AxisTools.GetAxisVectorToDirection(lastBone, rootForward);
			if (Vector3.Dot(lastBone.rotation * vector2, rootForward) < 0f)
			{
				vector2 = -vector2;
			}
			Vector3 vector3 = Quaternion.Inverse(Quaternion.LookRotation(transform.rotation * vector2)) * vector;
			float num2 = Mathf.Atan2(vector3.x, vector3.z) * 57.29578f;
			float num3 = (isLeft ? settings.footHeadingOffset : (-settings.footHeadingOffset));
			transform.rotation = Quaternion.AngleAxis(num2 + num3, Vector3.up) * transform.rotation;
			transform.parent = tracker;
			leg.target = transform;
			leg.positionWeight = 1f;
			leg.rotationWeight = 1f;
			Transform transform2 = ((leg.bendGoal == null) ? new GameObject(text + " Leg Bend Goal").transform : leg.bendGoal);
			transform2.position = lastBone.position + quaternion * Vector3.forward + quaternion * Vector3.up;
			transform2.parent = tracker;
			leg.bendGoal = transform2;
			leg.bendGoalWeight = 1f;
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x00026BBC File Offset: 0x00024DBC
		public static void Calibrate(VRIK ik, VRIKCalibrator.CalibrationData data, Transform headTracker, Transform bodyTracker = null, Transform leftHandTracker = null, Transform rightHandTracker = null, Transform leftFootTracker = null, Transform rightFootTracker = null)
		{
			if (!ik.solver.initiated)
			{
				Debug.LogError("Can not calibrate before VRIK has initiated.");
				return;
			}
			if (headTracker == null)
			{
				Debug.LogError("Can not calibrate VRIK without the head tracker.");
				return;
			}
			ik.solver.FixTransforms();
			Transform transform = ((ik.solver.spine.headTarget == null) ? new GameObject("Head Target").transform : ik.solver.spine.headTarget);
			transform.parent = headTracker;
			data.head.SetTo(transform);
			ik.solver.spine.headTarget = transform;
			ik.references.root.localScale = data.scale * Vector3.one;
			if (bodyTracker != null)
			{
				Transform transform2 = ((ik.solver.spine.pelvisTarget == null) ? new GameObject("Pelvis Target").transform : ik.solver.spine.pelvisTarget);
				transform2.parent = bodyTracker;
				data.pelvis.SetTo(transform2);
				ik.solver.spine.pelvisTarget = transform2;
				ik.solver.spine.pelvisPositionWeight = data.pelvisPositionWeight;
				ik.solver.spine.pelvisRotationWeight = data.pelvisRotationWeight;
				ik.solver.plantFeet = false;
				ik.solver.spine.maxRootAngle = 180f;
			}
			else if (leftFootTracker != null && rightFootTracker != null)
			{
				ik.solver.spine.maxRootAngle = 0f;
			}
			if (leftHandTracker != null)
			{
				Transform transform3 = ((ik.solver.leftArm.target == null) ? new GameObject("Left Hand Target").transform : ik.solver.leftArm.target);
				transform3.parent = leftHandTracker;
				data.leftHand.SetTo(transform3);
				ik.solver.leftArm.target = transform3;
				ik.solver.leftArm.positionWeight = 1f;
				ik.solver.leftArm.rotationWeight = 1f;
			}
			else
			{
				ik.solver.leftArm.positionWeight = 0f;
				ik.solver.leftArm.rotationWeight = 0f;
			}
			if (rightHandTracker != null)
			{
				Transform transform4 = ((ik.solver.rightArm.target == null) ? new GameObject("Right Hand Target").transform : ik.solver.rightArm.target);
				transform4.parent = rightHandTracker;
				data.rightHand.SetTo(transform4);
				ik.solver.rightArm.target = transform4;
				ik.solver.rightArm.positionWeight = 1f;
				ik.solver.rightArm.rotationWeight = 1f;
			}
			else
			{
				ik.solver.rightArm.positionWeight = 0f;
				ik.solver.rightArm.rotationWeight = 0f;
			}
			if (leftFootTracker != null)
			{
				VRIKCalibrator.CalibrateLeg(data, leftFootTracker, ik.solver.leftLeg, (ik.references.leftToes != null) ? ik.references.leftToes : ik.references.leftFoot, ik.references.root.forward, true);
			}
			if (rightFootTracker != null)
			{
				VRIKCalibrator.CalibrateLeg(data, rightFootTracker, ik.solver.rightLeg, (ik.references.rightToes != null) ? ik.references.rightToes : ik.references.rightFoot, ik.references.root.forward, false);
			}
			bool flag = bodyTracker != null || (leftFootTracker != null && rightFootTracker != null);
			VRIKRootController vrikrootController = ik.references.root.GetComponent<VRIKRootController>();
			if (flag)
			{
				if (vrikrootController == null)
				{
					vrikrootController = ik.references.root.gameObject.AddComponent<VRIKRootController>();
				}
				vrikrootController.Calibrate(data);
			}
			else if (vrikrootController != null)
			{
				global::UnityEngine.Object.Destroy(vrikrootController);
			}
			ik.solver.spine.minHeadHeight = 0f;
			ik.solver.locomotion.weight = ((bodyTracker == null && leftFootTracker == null && rightFootTracker == null) ? 1f : 0f);
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x00027054 File Offset: 0x00025254
		private static void CalibrateLeg(VRIKCalibrator.CalibrationData data, Transform tracker, IKSolverVR.Leg leg, Transform lastBone, Vector3 rootForward, bool isLeft)
		{
			string text = (isLeft ? "Left" : "Right");
			Transform transform = ((leg.target == null) ? new GameObject(text + " Foot Target").transform : leg.target);
			transform.parent = tracker;
			if (isLeft)
			{
				data.leftFoot.SetTo(transform);
			}
			else
			{
				data.rightFoot.SetTo(transform);
			}
			leg.target = transform;
			leg.positionWeight = 1f;
			leg.rotationWeight = 1f;
			Transform transform2 = ((leg.bendGoal == null) ? new GameObject(text + " Leg Bend Goal").transform : leg.bendGoal);
			transform2.parent = tracker;
			if (isLeft)
			{
				data.leftLegGoal.SetTo(transform2);
			}
			else
			{
				data.rightLegGoal.SetTo(transform2);
			}
			leg.bendGoal = transform2;
			leg.bendGoalWeight = 1f;
		}

		// Token: 0x020002A7 RID: 679
		[Serializable]
		public class Settings
		{
			// Token: 0x04000D79 RID: 3449
			[Tooltip("Multiplies character scale")]
			public float scaleMlp = 1f;

			// Token: 0x04000D7A RID: 3450
			[Tooltip("Local axis of the HMD facing forward.")]
			public Vector3 headTrackerForward = Vector3.forward;

			// Token: 0x04000D7B RID: 3451
			[Tooltip("Local axis of the HMD facing up.")]
			public Vector3 headTrackerUp = Vector3.up;

			// Token: 0x04000D7C RID: 3452
			[Tooltip("Local axis of the body tracker towards the player's forward direction.")]
			public Vector3 bodyTrackerForward = Vector3.forward;

			// Token: 0x04000D7D RID: 3453
			[Tooltip("Local axis of the body tracker towards the up direction.")]
			public Vector3 bodyTrackerUp = Vector3.up;

			// Token: 0x04000D7E RID: 3454
			[Tooltip("Local axis of the hand trackers pointing from the wrist towards the palm.")]
			public Vector3 handTrackerForward = Vector3.forward;

			// Token: 0x04000D7F RID: 3455
			[Tooltip("Local axis of the hand trackers pointing in the direction of the surface normal of the back of the hand.")]
			public Vector3 handTrackerUp = Vector3.up;

			// Token: 0x04000D80 RID: 3456
			[Tooltip("Local axis of the foot trackers towards the player's forward direction.")]
			public Vector3 footTrackerForward = Vector3.forward;

			// Token: 0x04000D81 RID: 3457
			[Tooltip("Local axis of the foot tracker towards the up direction.")]
			public Vector3 footTrackerUp = Vector3.up;

			// Token: 0x04000D82 RID: 3458
			[Space(10f)]
			[Tooltip("Offset of the head bone from the HMD in (headTrackerForward, headTrackerUp) space relative to the head tracker.")]
			public Vector3 headOffset;

			// Token: 0x04000D83 RID: 3459
			[Tooltip("Offset of the hand bones from the hand trackers in (handTrackerForward, handTrackerUp) space relative to the hand trackers.")]
			public Vector3 handOffset;

			// Token: 0x04000D84 RID: 3460
			[Tooltip("Forward offset of the foot bones from the foot trackers.")]
			public float footForwardOffset;

			// Token: 0x04000D85 RID: 3461
			[Tooltip("Inward offset of the foot bones from the foot trackers.")]
			public float footInwardOffset;

			// Token: 0x04000D86 RID: 3462
			[Tooltip("Used for adjusting foot heading relative to the foot trackers.")]
			[Range(-180f, 180f)]
			public float footHeadingOffset;

			// Token: 0x04000D87 RID: 3463
			[Range(0f, 1f)]
			public float pelvisPositionWeight = 1f;

			// Token: 0x04000D88 RID: 3464
			[Range(0f, 1f)]
			public float pelvisRotationWeight = 1f;
		}

		// Token: 0x020002A8 RID: 680
		[Serializable]
		public class CalibrationData
		{
			// Token: 0x04000D89 RID: 3465
			public float scale;

			// Token: 0x04000D8A RID: 3466
			public VRIKCalibrator.CalibrationData.Target head;

			// Token: 0x04000D8B RID: 3467
			public VRIKCalibrator.CalibrationData.Target leftHand;

			// Token: 0x04000D8C RID: 3468
			public VRIKCalibrator.CalibrationData.Target rightHand;

			// Token: 0x04000D8D RID: 3469
			public VRIKCalibrator.CalibrationData.Target pelvis;

			// Token: 0x04000D8E RID: 3470
			public VRIKCalibrator.CalibrationData.Target leftFoot;

			// Token: 0x04000D8F RID: 3471
			public VRIKCalibrator.CalibrationData.Target rightFoot;

			// Token: 0x04000D90 RID: 3472
			public VRIKCalibrator.CalibrationData.Target leftLegGoal;

			// Token: 0x04000D91 RID: 3473
			public VRIKCalibrator.CalibrationData.Target rightLegGoal;

			// Token: 0x04000D92 RID: 3474
			public Vector3 pelvisTargetRight;

			// Token: 0x04000D93 RID: 3475
			public float pelvisPositionWeight;

			// Token: 0x04000D94 RID: 3476
			public float pelvisRotationWeight;

			// Token: 0x020002C4 RID: 708
			[Serializable]
			public class Target
			{
				// Token: 0x0600136B RID: 4971 RVA: 0x0003A34E File Offset: 0x0003854E
				public Target(Transform t)
				{
					this.used = t != null;
					if (!this.used)
					{
						return;
					}
					this.localPosition = t.localPosition;
					this.localRotation = t.localRotation;
				}

				// Token: 0x0600136C RID: 4972 RVA: 0x0003A384 File Offset: 0x00038584
				public void SetTo(Transform t)
				{
					if (!this.used)
					{
						return;
					}
					t.localPosition = this.localPosition;
					t.localRotation = this.localRotation;
				}

				// Token: 0x04000E16 RID: 3606
				public bool used;

				// Token: 0x04000E17 RID: 3607
				public Vector3 localPosition;

				// Token: 0x04000E18 RID: 3608
				public Quaternion localRotation;
			}
		}
	}
}
