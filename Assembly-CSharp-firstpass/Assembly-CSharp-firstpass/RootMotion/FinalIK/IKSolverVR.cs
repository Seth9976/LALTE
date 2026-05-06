using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace RootMotion.FinalIK
{
	// Token: 0x020001DB RID: 475
	[Serializable]
	public class IKSolverVR : IKSolver
	{
		// Token: 0x06000DBB RID: 3515 RVA: 0x0001DBDC File Offset: 0x0001BDDC
		public void SetToReferences(VRIK.References references)
		{
			if (!references.isFilled)
			{
				Debug.LogError("Invalid references, one or more Transforms are missing.");
				return;
			}
			this.solverTransforms = references.GetTransforms();
			this.hasChest = this.solverTransforms[3] != null;
			this.hasNeck = this.solverTransforms[4] != null;
			this.hasShoulders = this.solverTransforms[6] != null && this.solverTransforms[10] != null;
			this.hasToes = this.solverTransforms[17] != null && this.solverTransforms[21] != null;
			this.hasLegs = this.solverTransforms[14] != null;
			this.readPositions = new Vector3[this.solverTransforms.Length];
			this.readRotations = new Quaternion[this.solverTransforms.Length];
			this.DefaultAnimationCurves();
			this.GuessHandOrientations(references, true);
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x0001DCCC File Offset: 0x0001BECC
		public void GuessHandOrientations(VRIK.References references, bool onlyIfZero)
		{
			if (!references.isFilled)
			{
				Debug.LogWarning("VRIK References are not filled in, can not guess hand orientations. Right-click on VRIK header and slect 'Guess Hand Orientations' when you have filled in the References.", references.root);
				return;
			}
			if (this.leftArm.wristToPalmAxis == Vector3.zero || !onlyIfZero)
			{
				this.leftArm.wristToPalmAxis = this.GuessWristToPalmAxis(references.leftHand, references.leftForearm);
			}
			if (this.leftArm.palmToThumbAxis == Vector3.zero || !onlyIfZero)
			{
				this.leftArm.palmToThumbAxis = this.GuessPalmToThumbAxis(references.leftHand, references.leftForearm);
			}
			if (this.rightArm.wristToPalmAxis == Vector3.zero || !onlyIfZero)
			{
				this.rightArm.wristToPalmAxis = this.GuessWristToPalmAxis(references.rightHand, references.rightForearm);
			}
			if (this.rightArm.palmToThumbAxis == Vector3.zero || !onlyIfZero)
			{
				this.rightArm.palmToThumbAxis = this.GuessPalmToThumbAxis(references.rightHand, references.rightForearm);
			}
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x0001DDD0 File Offset: 0x0001BFD0
		public void DefaultAnimationCurves()
		{
			if (this.locomotion.stepHeight == null)
			{
				this.locomotion.stepHeight = new AnimationCurve();
			}
			if (this.locomotion.heelHeight == null)
			{
				this.locomotion.heelHeight = new AnimationCurve();
			}
			if (this.locomotion.stepHeight.keys.Length == 0)
			{
				this.locomotion.stepHeight.keys = IKSolverVR.GetSineKeyframes(0.03f);
			}
			if (this.locomotion.heelHeight.keys.Length == 0)
			{
				this.locomotion.heelHeight.keys = IKSolverVR.GetSineKeyframes(0.03f);
			}
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x0001DE74 File Offset: 0x0001C074
		public void AddPositionOffset(IKSolverVR.PositionOffset positionOffset, Vector3 value)
		{
			switch (positionOffset)
			{
			case IKSolverVR.PositionOffset.Pelvis:
				this.spine.pelvisPositionOffset += value;
				return;
			case IKSolverVR.PositionOffset.Chest:
				this.spine.chestPositionOffset += value;
				return;
			case IKSolverVR.PositionOffset.Head:
				this.spine.headPositionOffset += value;
				return;
			case IKSolverVR.PositionOffset.LeftHand:
				this.leftArm.handPositionOffset += value;
				return;
			case IKSolverVR.PositionOffset.RightHand:
				this.rightArm.handPositionOffset += value;
				return;
			case IKSolverVR.PositionOffset.LeftFoot:
				this.leftLeg.footPositionOffset += value;
				return;
			case IKSolverVR.PositionOffset.RightFoot:
				this.rightLeg.footPositionOffset += value;
				return;
			case IKSolverVR.PositionOffset.LeftHeel:
				this.leftLeg.heelPositionOffset += value;
				return;
			case IKSolverVR.PositionOffset.RightHeel:
				this.rightLeg.heelPositionOffset += value;
				return;
			default:
				return;
			}
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x0001DF83 File Offset: 0x0001C183
		public void AddRotationOffset(IKSolverVR.RotationOffset rotationOffset, Vector3 value)
		{
			this.AddRotationOffset(rotationOffset, Quaternion.Euler(value));
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x0001DF94 File Offset: 0x0001C194
		public void AddRotationOffset(IKSolverVR.RotationOffset rotationOffset, Quaternion value)
		{
			switch (rotationOffset)
			{
			case IKSolverVR.RotationOffset.Pelvis:
				this.spine.pelvisRotationOffset = value * this.spine.pelvisRotationOffset;
				return;
			case IKSolverVR.RotationOffset.Chest:
				this.spine.chestRotationOffset = value * this.spine.chestRotationOffset;
				return;
			case IKSolverVR.RotationOffset.Head:
				this.spine.headRotationOffset = value * this.spine.headRotationOffset;
				return;
			default:
				return;
			}
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x0001E00C File Offset: 0x0001C20C
		public void AddPlatformMotion(Vector3 deltaPosition, Quaternion deltaRotation, Vector3 platformPivot)
		{
			this.locomotion.AddDeltaPosition(deltaPosition);
			this.raycastOriginPelvis += deltaPosition;
			this.locomotion.AddDeltaRotation(deltaRotation, platformPivot);
			this.spine.faceDirection = deltaRotation * this.spine.faceDirection;
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x0001E060 File Offset: 0x0001C260
		public void Reset()
		{
			if (!base.initiated)
			{
				return;
			}
			this.UpdateSolverTransforms();
			this.Read(this.readPositions, this.readRotations, this.hasChest, this.hasNeck, this.hasShoulders, this.hasToes, this.hasLegs);
			this.spine.faceDirection = this.rootBone.readRotation * Vector3.forward;
			if (this.hasLegs)
			{
				this.locomotion.Reset(this.readPositions, this.readRotations);
				this.raycastOriginPelvis = this.spine.pelvis.readPosition;
			}
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x0001E104 File Offset: 0x0001C304
		public override void StoreDefaultLocalState()
		{
			for (int i = 1; i < this.solverTransforms.Length; i++)
			{
				if (this.solverTransforms[i] != null)
				{
					this.defaultLocalPositions[i - 1] = this.solverTransforms[i].localPosition;
					this.defaultLocalRotations[i - 1] = this.solverTransforms[i].localRotation;
				}
			}
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x0001E16C File Offset: 0x0001C36C
		public override void FixTransforms()
		{
			if (!base.initiated)
			{
				return;
			}
			if (this.LOD >= 2)
			{
				return;
			}
			for (int i = 1; i < this.solverTransforms.Length; i++)
			{
				if (this.solverTransforms[i] != null)
				{
					bool flag = i == 1;
					bool flag2 = i == 8 || i == 9 || i == 12 || i == 13;
					bool flag3 = (i >= 15 && i <= 17) || (i >= 19 && i <= 21);
					if (flag || flag2 || flag3)
					{
						this.solverTransforms[i].localPosition = this.defaultLocalPositions[i - 1];
					}
					this.solverTransforms[i].localRotation = this.defaultLocalRotations[i - 1];
				}
			}
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x0001E22A File Offset: 0x0001C42A
		public override IKSolver.Point[] GetPoints()
		{
			Debug.LogError("GetPoints() is not applicable to IKSolverVR.");
			return null;
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x0001E237 File Offset: 0x0001C437
		public override IKSolver.Point GetPoint(Transform transform)
		{
			Debug.LogError("GetPoint is not applicable to IKSolverVR.");
			return null;
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x0001E244 File Offset: 0x0001C444
		public override bool IsValid(ref string message)
		{
			if (this.solverTransforms == null || this.solverTransforms.Length == 0)
			{
				message = "Trying to initiate IKSolverVR with invalid bone references.";
				return false;
			}
			if (this.leftArm.wristToPalmAxis == Vector3.zero)
			{
				message = "Left arm 'Wrist To Palm Axis' needs to be set in VRIK. Please select the hand bone, set it to the axis that points from the wrist towards the palm. If the arrow points away from the palm, axis must be negative.";
				return false;
			}
			if (this.rightArm.wristToPalmAxis == Vector3.zero)
			{
				message = "Right arm 'Wrist To Palm Axis' needs to be set in VRIK. Please select the hand bone, set it to the axis that points from the wrist towards the palm. If the arrow points away from the palm, axis must be negative.";
				return false;
			}
			if (this.leftArm.palmToThumbAxis == Vector3.zero)
			{
				message = "Left arm 'Palm To Thumb Axis' needs to be set in VRIK. Please select the hand bone, set it to the axis that points from the palm towards the thumb. If the arrow points away from the thumb, axis must be negative.";
				return false;
			}
			if (this.rightArm.palmToThumbAxis == Vector3.zero)
			{
				message = "Right arm 'Palm To Thumb Axis' needs to be set in VRIK. Please select the hand bone, set it to the axis that points from the palm towards the thumb. If the arrow points away from the thumb, axis must be negative.";
				return false;
			}
			return true;
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x0001E2EC File Offset: 0x0001C4EC
		private Vector3 GetNormal(Transform[] transforms)
		{
			Vector3 vector = Vector3.zero;
			Vector3 vector2 = Vector3.zero;
			for (int i = 0; i < transforms.Length; i++)
			{
				vector2 += transforms[i].position;
			}
			vector2 /= (float)transforms.Length;
			for (int j = 0; j < transforms.Length - 1; j++)
			{
				vector += Vector3.Cross(transforms[j].position - vector2, transforms[j + 1].position - vector2).normalized;
			}
			return vector;
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x0001E374 File Offset: 0x0001C574
		private Vector3 GuessWristToPalmAxis(Transform hand, Transform forearm)
		{
			Vector3 vector = forearm.position - hand.position;
			Vector3 vector2 = AxisTools.ToVector3(AxisTools.GetAxisToDirection(hand, vector));
			if (Vector3.Dot(vector, hand.rotation * vector2) > 0f)
			{
				vector2 = -vector2;
			}
			return vector2;
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x0001E3C4 File Offset: 0x0001C5C4
		private Vector3 GuessPalmToThumbAxis(Transform hand, Transform forearm)
		{
			if (hand.childCount == 0)
			{
				Debug.LogWarning("Hand " + hand.name + " does not have any fingers, VRIK can not guess the hand bone's orientation. Please assign 'Wrist To Palm Axis' and 'Palm To Thumb Axis' manually for both arms in VRIK settings.", hand);
				return Vector3.zero;
			}
			float num = float.PositiveInfinity;
			int num2 = 0;
			for (int i = 0; i < hand.childCount; i++)
			{
				float num3 = Vector3.SqrMagnitude(hand.GetChild(i).position - hand.position);
				if (num3 < num)
				{
					num = num3;
					num2 = i;
				}
			}
			Vector3 vector = Vector3.Cross(Vector3.Cross(hand.position - forearm.position, hand.GetChild(num2).position - hand.position), hand.position - forearm.position);
			Vector3 vector2 = AxisTools.ToVector3(AxisTools.GetAxisToDirection(hand, vector));
			if (Vector3.Dot(vector, hand.rotation * vector2) < 0f)
			{
				vector2 = -vector2;
			}
			return vector2;
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x0001E4B4 File Offset: 0x0001C6B4
		private static Keyframe[] GetSineKeyframes(float mag)
		{
			Keyframe[] array = new Keyframe[3];
			array[0].time = 0f;
			array[0].value = 0f;
			array[1].time = 0.5f;
			array[1].value = mag;
			array[2].time = 1f;
			array[2].value = 0f;
			return array;
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x0001E52C File Offset: 0x0001C72C
		private void UpdateSolverTransforms()
		{
			for (int i = 0; i < this.solverTransforms.Length; i++)
			{
				if (this.solverTransforms[i] != null)
				{
					this.readPositions[i] = this.solverTransforms[i].position;
					this.readRotations[i] = this.solverTransforms[i].rotation;
				}
			}
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x0001E58E File Offset: 0x0001C78E
		protected override void OnInitiate()
		{
			this.UpdateSolverTransforms();
			this.Read(this.readPositions, this.readRotations, this.hasChest, this.hasNeck, this.hasShoulders, this.hasToes, this.hasLegs);
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x0001E5C8 File Offset: 0x0001C7C8
		protected override void OnUpdate()
		{
			if (this.IKPositionWeight > 0f)
			{
				if (this.LOD < 2)
				{
					bool flag = false;
					if (this.lastLOD != this.LOD && this.lastLOD == 2)
					{
						this.spine.faceDirection = this.rootBone.readRotation * Vector3.forward;
						if (this.hasLegs)
						{
							if (this.locomotion.weight > 0f)
							{
								this.root.position = new Vector3(this.spine.headTarget.position.x, this.root.position.y, this.spine.headTarget.position.z);
								Vector3 faceDirection = this.spine.faceDirection;
								faceDirection.y = 0f;
								this.root.rotation = Quaternion.LookRotation(faceDirection, this.root.up);
								this.UpdateSolverTransforms();
								this.Read(this.readPositions, this.readRotations, this.hasChest, this.hasNeck, this.hasShoulders, this.hasToes, this.hasLegs);
								flag = true;
								this.locomotion.Reset(this.readPositions, this.readRotations);
							}
							this.raycastOriginPelvis = this.spine.pelvis.readPosition;
						}
					}
					if (!flag)
					{
						this.UpdateSolverTransforms();
						this.Read(this.readPositions, this.readRotations, this.hasChest, this.hasNeck, this.hasShoulders, this.hasToes, this.hasLegs);
					}
					this.Solve();
					this.Write();
					this.WriteTransforms();
				}
				else if (this.locomotion.weight > 0f)
				{
					this.root.position = new Vector3(this.spine.headTarget.position.x, this.root.position.y, this.spine.headTarget.position.z);
					Vector3 vector = this.spine.headTarget.rotation * this.spine.anchorRelativeToHead * Vector3.forward;
					vector.y = 0f;
					this.root.rotation = Quaternion.LookRotation(vector, this.root.up);
				}
			}
			this.lastLOD = this.LOD;
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x0001E844 File Offset: 0x0001CA44
		private void WriteTransforms()
		{
			for (int i = 0; i < this.solverTransforms.Length; i++)
			{
				if (this.solverTransforms[i] != null)
				{
					bool flag = i < 2;
					bool flag2 = i == 8 || i == 9 || i == 12 || i == 13;
					bool flag3 = (i >= 15 && i <= 17) || (i >= 19 && i <= 21);
					if (this.LOD > 0)
					{
						flag2 = false;
						flag3 = false;
					}
					if (flag)
					{
						this.solverTransforms[i].position = V3Tools.Lerp(this.solverTransforms[i].position, this.GetPosition(i), this.IKPositionWeight);
					}
					if (flag2 || flag3)
					{
						if (this.IKPositionWeight < 1f)
						{
							Vector3 localPosition = this.solverTransforms[i].localPosition;
							this.solverTransforms[i].position = V3Tools.Lerp(this.solverTransforms[i].position, this.GetPosition(i), this.IKPositionWeight);
							this.solverTransforms[i].localPosition = Vector3.Project(this.solverTransforms[i].localPosition, localPosition);
						}
						else
						{
							this.solverTransforms[i].position = V3Tools.Lerp(this.solverTransforms[i].position, this.GetPosition(i), this.IKPositionWeight);
						}
					}
					this.solverTransforms[i].rotation = QuaTools.Lerp(this.solverTransforms[i].rotation, this.GetRotation(i), this.IKPositionWeight);
				}
			}
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x0001E9BC File Offset: 0x0001CBBC
		private void Read(Vector3[] positions, Quaternion[] rotations, bool hasChest, bool hasNeck, bool hasShoulders, bool hasToes, bool hasLegs)
		{
			if (this.rootBone == null)
			{
				this.rootBone = new IKSolverVR.VirtualBone(positions[0], rotations[0]);
			}
			else
			{
				this.rootBone.Read(positions[0], rotations[0]);
			}
			this.spine.Read(positions, rotations, hasChest, hasNeck, hasShoulders, hasToes, hasLegs, 0, 1);
			this.leftArm.Read(positions, rotations, hasChest, hasNeck, hasShoulders, hasToes, hasLegs, hasChest ? 3 : 2, 6);
			this.rightArm.Read(positions, rotations, hasChest, hasNeck, hasShoulders, hasToes, hasLegs, hasChest ? 3 : 2, 10);
			if (hasLegs)
			{
				this.leftLeg.Read(positions, rotations, hasChest, hasNeck, hasShoulders, hasToes, hasLegs, 1, 14);
				this.rightLeg.Read(positions, rotations, hasChest, hasNeck, hasShoulders, hasToes, hasLegs, 1, 18);
			}
			for (int i = 0; i < rotations.Length; i++)
			{
				this.solvedPositions[i] = positions[i];
				this.solvedRotations[i] = rotations[i];
			}
			if (!base.initiated)
			{
				if (hasLegs)
				{
					this.legs = new IKSolverVR.Leg[] { this.leftLeg, this.rightLeg };
				}
				this.arms = new IKSolverVR.Arm[] { this.leftArm, this.rightArm };
				if (hasLegs)
				{
					this.locomotion.Initiate(positions, rotations, hasToes);
				}
				this.raycastOriginPelvis = this.spine.pelvis.readPosition;
				this.spine.faceDirection = this.readRotations[0] * Vector3.forward;
			}
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x0001EB5C File Offset: 0x0001CD5C
		private void Solve()
		{
			this.spine.SetLOD(this.LOD);
			IKSolverVR.Arm[] array = this.arms;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetLOD(this.LOD);
			}
			if (this.hasLegs)
			{
				IKSolverVR.Leg[] array2 = this.legs;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].SetLOD(this.LOD);
				}
			}
			this.spine.PreSolve();
			array = this.arms;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].PreSolve();
			}
			if (this.hasLegs)
			{
				IKSolverVR.Leg[] array2 = this.legs;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].PreSolve();
				}
			}
			array = this.arms;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ApplyOffsets();
			}
			this.spine.ApplyOffsets();
			this.spine.Solve(this.rootBone, this.legs, this.arms);
			if (this.hasLegs && this.spine.pelvisPositionWeight > 0f && this.plantFeet)
			{
				Warning.Log("If VRIK 'Pelvis Position Weight' is > 0, 'Plant Feet' should be disabled to improve performance and stability.", this.root, false);
			}
			if (this.hasLegs && this.locomotion.weight > 0f)
			{
				Vector3 vector = Vector3.zero;
				Vector3 vector2 = Vector3.zero;
				Quaternion identity = Quaternion.identity;
				Quaternion identity2 = Quaternion.identity;
				float num = 0f;
				float num2 = 0f;
				float num3 = 0f;
				float num4 = 0f;
				this.locomotion.Solve(this.rootBone, this.spine, this.leftLeg, this.rightLeg, this.leftArm, this.rightArm, this.supportLegIndex, out vector, out vector2, out identity, out identity2, out num, out num2, out num3, out num4);
				vector += this.root.up * num;
				vector2 += this.root.up * num2;
				this.leftLeg.footPositionOffset += (vector - this.leftLeg.lastBone.solverPosition) * this.IKPositionWeight * (1f - this.leftLeg.positionWeight) * this.locomotion.weight;
				this.rightLeg.footPositionOffset += (vector2 - this.rightLeg.lastBone.solverPosition) * this.IKPositionWeight * (1f - this.rightLeg.positionWeight) * this.locomotion.weight;
				this.leftLeg.heelPositionOffset += this.root.up * num3 * this.locomotion.weight;
				this.rightLeg.heelPositionOffset += this.root.up * num4 * this.locomotion.weight;
				Quaternion quaternion = QuaTools.FromToRotation(this.leftLeg.lastBone.solverRotation, identity);
				Quaternion quaternion2 = QuaTools.FromToRotation(this.rightLeg.lastBone.solverRotation, identity2);
				quaternion = Quaternion.Lerp(Quaternion.identity, quaternion, this.IKPositionWeight * (1f - this.leftLeg.rotationWeight) * this.locomotion.weight);
				quaternion2 = Quaternion.Lerp(Quaternion.identity, quaternion2, this.IKPositionWeight * (1f - this.rightLeg.rotationWeight) * this.locomotion.weight);
				this.leftLeg.footRotationOffset = quaternion * this.leftLeg.footRotationOffset;
				this.rightLeg.footRotationOffset = quaternion2 * this.rightLeg.footRotationOffset;
				Vector3 vector3 = Vector3.Lerp(this.leftLeg.position + this.leftLeg.footPositionOffset, this.rightLeg.position + this.rightLeg.footPositionOffset, 0.5f);
				vector3 = V3Tools.PointToPlane(vector3, this.rootBone.solverPosition, this.root.up);
				Vector3 vector4 = this.rootBone.solverPosition + this.rootVelocity * Time.deltaTime * 2f * this.locomotion.weight;
				vector4 = Vector3.Lerp(vector4, vector3, Time.deltaTime * this.locomotion.rootSpeed * this.locomotion.weight);
				this.rootBone.solverPosition = vector4;
				this.rootVelocity += (vector3 - this.rootBone.solverPosition) * Time.deltaTime * 10f;
				Vector3 vector5 = V3Tools.ExtractVertical(this.rootVelocity, this.root.up, 1f);
				this.rootVelocity -= vector5;
				float num5 = num + num2;
				this.bodyOffset = Vector3.Lerp(this.bodyOffset, this.root.up * num5, Time.deltaTime * 3f);
				this.bodyOffset = Vector3.Lerp(Vector3.zero, this.bodyOffset, this.locomotion.weight);
			}
			if (this.hasLegs)
			{
				IKSolverVR.Leg[] array2 = this.legs;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].ApplyOffsets();
				}
				if (!this.plantFeet || this.LOD > 0)
				{
					this.spine.InverseTranslateToHead(this.legs, false, false, this.bodyOffset, 1f);
					array2 = this.legs;
					for (int i = 0; i < array2.Length; i++)
					{
						array2[i].TranslateRoot(this.spine.pelvis.solverPosition, this.spine.pelvis.solverRotation);
					}
					array2 = this.legs;
					for (int i = 0; i < array2.Length; i++)
					{
						array2[i].Solve(true);
					}
				}
				else
				{
					for (int j = 0; j < 2; j++)
					{
						this.spine.InverseTranslateToHead(this.legs, true, true, this.bodyOffset, 1f);
						array2 = this.legs;
						for (int i = 0; i < array2.Length; i++)
						{
							array2[i].TranslateRoot(this.spine.pelvis.solverPosition, this.spine.pelvis.solverRotation);
						}
						array2 = this.legs;
						for (int i = 0; i < array2.Length; i++)
						{
							array2[i].Solve(j == 0);
						}
					}
				}
			}
			else
			{
				this.spine.InverseTranslateToHead(this.legs, false, false, this.bodyOffset, 1f);
			}
			for (int k = 0; k < this.arms.Length; k++)
			{
				this.arms[k].TranslateRoot(this.spine.chest.solverPosition, this.spine.chest.solverRotation);
			}
			for (int l = 0; l < this.arms.Length; l++)
			{
				this.arms[l].Solve(l == 0);
			}
			this.spine.ResetOffsets();
			if (this.hasLegs)
			{
				IKSolverVR.Leg[] array2 = this.legs;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].ResetOffsets();
				}
			}
			array = this.arms;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ResetOffsets();
			}
			if (this.hasLegs)
			{
				this.spine.pelvisPositionOffset += this.GetPelvisOffset();
				this.spine.chestPositionOffset += this.spine.pelvisPositionOffset;
			}
			this.Write();
			if (this.hasLegs)
			{
				this.supportLegIndex = -1;
				float num6 = float.PositiveInfinity;
				for (int m = 0; m < this.legs.Length; m++)
				{
					float num7 = Vector3.SqrMagnitude(this.legs[m].lastBone.solverPosition - this.legs[m].bones[0].solverPosition);
					if (num7 < num6)
					{
						this.supportLegIndex = m;
						num6 = num7;
					}
				}
			}
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x0001F3CB File Offset: 0x0001D5CB
		private Vector3 GetPosition(int index)
		{
			return this.solvedPositions[index];
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x0001F3D9 File Offset: 0x0001D5D9
		private Quaternion GetRotation(int index)
		{
			return this.solvedRotations[index];
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x0001F3E7 File Offset: 0x0001D5E7
		// (set) Token: 0x06000DD5 RID: 3541 RVA: 0x0001F3EF File Offset: 0x0001D5EF
		[HideInInspector]
		public IKSolverVR.VirtualBone rootBone { get; private set; }

		// Token: 0x06000DD6 RID: 3542 RVA: 0x0001F3F8 File Offset: 0x0001D5F8
		private void Write()
		{
			this.solvedPositions[0] = this.rootBone.solverPosition;
			this.solvedRotations[0] = this.rootBone.solverRotation;
			this.spine.Write(ref this.solvedPositions, ref this.solvedRotations);
			if (this.hasLegs)
			{
				IKSolverVR.Leg[] array = this.legs;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Write(ref this.solvedPositions, ref this.solvedRotations);
				}
			}
			IKSolverVR.Arm[] array2 = this.arms;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].Write(ref this.solvedPositions, ref this.solvedRotations);
			}
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x0001F4A4 File Offset: 0x0001D6A4
		private Vector3 GetPelvisOffset()
		{
			if (this.locomotion.weight <= 0f)
			{
				return Vector3.zero;
			}
			if (this.locomotion.blockingLayers == -1)
			{
				return Vector3.zero;
			}
			Vector3 vector = this.raycastOriginPelvis;
			vector.y = this.spine.pelvis.solverPosition.y;
			Vector3 vector2 = this.spine.pelvis.readPosition;
			vector2.y = this.spine.pelvis.solverPosition.y;
			Vector3 vector3 = vector2 - vector;
			RaycastHit raycastHit;
			if (this.locomotion.raycastRadius <= 0f)
			{
				if (Physics.Raycast(vector, vector3, out raycastHit, vector3.magnitude * 1.1f, this.locomotion.blockingLayers))
				{
					vector2 = raycastHit.point;
				}
			}
			else if (Physics.SphereCast(vector, this.locomotion.raycastRadius * 1.1f, vector3, out raycastHit, vector3.magnitude, this.locomotion.blockingLayers))
			{
				vector2 = vector + vector3.normalized * raycastHit.distance / 1.1f;
			}
			Vector3 vector4 = this.spine.pelvis.solverPosition;
			vector3 = vector4 - vector2;
			if (this.locomotion.raycastRadius <= 0f)
			{
				if (Physics.Raycast(vector2, vector3, out raycastHit, vector3.magnitude, this.locomotion.blockingLayers))
				{
					vector4 = raycastHit.point;
				}
			}
			else if (Physics.SphereCast(vector2, this.locomotion.raycastRadius, vector3, out raycastHit, vector3.magnitude, this.locomotion.blockingLayers))
			{
				vector4 = vector2 + vector3.normalized * raycastHit.distance;
			}
			this.lastOffset = Vector3.Lerp(this.lastOffset, Vector3.zero, Time.deltaTime * 3f);
			vector4 += Vector3.ClampMagnitude(this.lastOffset, 0.75f);
			vector4.y = this.spine.pelvis.solverPosition.y;
			this.lastOffset = Vector3.Lerp(this.lastOffset, vector4 - this.spine.pelvis.solverPosition, Time.deltaTime * 15f);
			return this.lastOffset;
		}

		// Token: 0x04000997 RID: 2455
		private Transform[] solverTransforms = new Transform[0];

		// Token: 0x04000998 RID: 2456
		private bool hasChest;

		// Token: 0x04000999 RID: 2457
		private bool hasNeck;

		// Token: 0x0400099A RID: 2458
		private bool hasShoulders;

		// Token: 0x0400099B RID: 2459
		private bool hasToes;

		// Token: 0x0400099C RID: 2460
		private bool hasLegs;

		// Token: 0x0400099D RID: 2461
		private Vector3[] readPositions = new Vector3[0];

		// Token: 0x0400099E RID: 2462
		private Quaternion[] readRotations = new Quaternion[0];

		// Token: 0x0400099F RID: 2463
		private Vector3[] solvedPositions = new Vector3[22];

		// Token: 0x040009A0 RID: 2464
		private Quaternion[] solvedRotations = new Quaternion[22];

		// Token: 0x040009A1 RID: 2465
		private Quaternion[] defaultLocalRotations = new Quaternion[21];

		// Token: 0x040009A2 RID: 2466
		private Vector3[] defaultLocalPositions = new Vector3[21];

		// Token: 0x040009A3 RID: 2467
		private Vector3 rootV;

		// Token: 0x040009A4 RID: 2468
		private Vector3 rootVelocity;

		// Token: 0x040009A5 RID: 2469
		private Vector3 bodyOffset;

		// Token: 0x040009A6 RID: 2470
		private int supportLegIndex;

		// Token: 0x040009A7 RID: 2471
		private int lastLOD;

		// Token: 0x040009A8 RID: 2472
		[Tooltip("LOD 0: Full quality solving. LOD 1: Shoulder solving, stretching plant feet disabled, spine solving quality reduced. This provides about 30% of performance gain. LOD 2: Culled, but updating root position and rotation if locomotion is enabled.")]
		[Range(0f, 2f)]
		public int LOD;

		// Token: 0x040009A9 RID: 2473
		[Tooltip("If true, will keep the toes planted even if head target is out of reach, so this can cause the camera to exit the head if it is too high for the model to reach. Enabling this increases the cost of the solver as the legs will have to be solved multiple times.")]
		public bool plantFeet = true;

		// Token: 0x040009AB RID: 2475
		[Tooltip("The spine solver.")]
		public IKSolverVR.Spine spine = new IKSolverVR.Spine();

		// Token: 0x040009AC RID: 2476
		[Tooltip("The left arm solver.")]
		public IKSolverVR.Arm leftArm = new IKSolverVR.Arm();

		// Token: 0x040009AD RID: 2477
		[Tooltip("The right arm solver.")]
		public IKSolverVR.Arm rightArm = new IKSolverVR.Arm();

		// Token: 0x040009AE RID: 2478
		[Tooltip("The left leg solver.")]
		public IKSolverVR.Leg leftLeg = new IKSolverVR.Leg();

		// Token: 0x040009AF RID: 2479
		[Tooltip("The right leg solver.")]
		public IKSolverVR.Leg rightLeg = new IKSolverVR.Leg();

		// Token: 0x040009B0 RID: 2480
		[Tooltip("Procedural leg shuffling for stationary VR games. Not designed for roomscale and thumbstick locomotion. For those it would be better to use a strafing locomotion blend tree to make the character follow the horizontal direction towards the HMD by root motion or script.")]
		public IKSolverVR.Locomotion locomotion = new IKSolverVR.Locomotion();

		// Token: 0x040009B1 RID: 2481
		private IKSolverVR.Leg[] legs = new IKSolverVR.Leg[2];

		// Token: 0x040009B2 RID: 2482
		private IKSolverVR.Arm[] arms = new IKSolverVR.Arm[2];

		// Token: 0x040009B3 RID: 2483
		private Vector3 headPosition;

		// Token: 0x040009B4 RID: 2484
		private Vector3 headDeltaPosition;

		// Token: 0x040009B5 RID: 2485
		private Vector3 raycastOriginPelvis;

		// Token: 0x040009B6 RID: 2486
		private Vector3 lastOffset;

		// Token: 0x040009B7 RID: 2487
		private Vector3 debugPos1;

		// Token: 0x040009B8 RID: 2488
		private Vector3 debugPos2;

		// Token: 0x040009B9 RID: 2489
		private Vector3 debugPos3;

		// Token: 0x040009BA RID: 2490
		private Vector3 debugPos4;

		// Token: 0x0200027C RID: 636
		[Serializable]
		public class Arm : IKSolverVR.BodyPart
		{
			// Token: 0x170000A3 RID: 163
			// (get) Token: 0x0600120F RID: 4623 RVA: 0x00032B28 File Offset: 0x00030D28
			// (set) Token: 0x06001210 RID: 4624 RVA: 0x00032B30 File Offset: 0x00030D30
			public Vector3 position { get; private set; }

			// Token: 0x170000A4 RID: 164
			// (get) Token: 0x06001211 RID: 4625 RVA: 0x00032B39 File Offset: 0x00030D39
			// (set) Token: 0x06001212 RID: 4626 RVA: 0x00032B41 File Offset: 0x00030D41
			public Quaternion rotation { get; private set; }

			// Token: 0x170000A5 RID: 165
			// (get) Token: 0x06001213 RID: 4627 RVA: 0x00032B4A File Offset: 0x00030D4A
			private IKSolverVR.VirtualBone shoulder
			{
				get
				{
					return this.bones[0];
				}
			}

			// Token: 0x170000A6 RID: 166
			// (get) Token: 0x06001214 RID: 4628 RVA: 0x00032B54 File Offset: 0x00030D54
			private IKSolverVR.VirtualBone upperArm
			{
				get
				{
					return this.bones[this.hasShoulder ? 1 : 0];
				}
			}

			// Token: 0x170000A7 RID: 167
			// (get) Token: 0x06001215 RID: 4629 RVA: 0x00032B69 File Offset: 0x00030D69
			private IKSolverVR.VirtualBone forearm
			{
				get
				{
					return this.bones[this.hasShoulder ? 2 : 1];
				}
			}

			// Token: 0x170000A8 RID: 168
			// (get) Token: 0x06001216 RID: 4630 RVA: 0x00032B7E File Offset: 0x00030D7E
			private IKSolverVR.VirtualBone hand
			{
				get
				{
					return this.bones[this.hasShoulder ? 3 : 2];
				}
			}

			// Token: 0x06001217 RID: 4631 RVA: 0x00032B94 File Offset: 0x00030D94
			protected override void OnRead(Vector3[] positions, Quaternion[] rotations, bool hasChest, bool hasNeck, bool hasShoulders, bool hasToes, bool hasLegs, int rootIndex, int index)
			{
				Vector3 vector = positions[index];
				Quaternion quaternion = rotations[index];
				Vector3 vector2 = positions[index + 1];
				Quaternion quaternion2 = rotations[index + 1];
				Vector3 vector3 = positions[index + 2];
				Quaternion quaternion3 = rotations[index + 2];
				Vector3 vector4 = positions[index + 3];
				Quaternion quaternion4 = rotations[index + 3];
				if (!this.initiated)
				{
					this.IKPosition = vector4;
					this.IKRotation = quaternion4;
					this.rotation = this.IKRotation;
					this.hasShoulder = hasShoulders;
					this.bones = new IKSolverVR.VirtualBone[this.hasShoulder ? 4 : 3];
					if (this.hasShoulder)
					{
						this.bones[0] = new IKSolverVR.VirtualBone(vector, quaternion);
						this.bones[1] = new IKSolverVR.VirtualBone(vector2, quaternion2);
						this.bones[2] = new IKSolverVR.VirtualBone(vector3, quaternion3);
						this.bones[3] = new IKSolverVR.VirtualBone(vector4, quaternion4);
					}
					else
					{
						this.bones[0] = new IKSolverVR.VirtualBone(vector2, quaternion2);
						this.bones[1] = new IKSolverVR.VirtualBone(vector3, quaternion3);
						this.bones[2] = new IKSolverVR.VirtualBone(vector4, quaternion4);
					}
					Vector3 vector5 = rotations[0] * Vector3.forward;
					this.chestForwardAxis = Quaternion.Inverse(this.rootRotation) * vector5;
					this.chestUpAxis = Quaternion.Inverse(this.rootRotation) * (rotations[0] * Vector3.up);
					Vector3 vector6 = AxisTools.GetAxisVectorToDirection(quaternion2, vector5);
					if (Vector3.Dot(quaternion2 * vector6, vector5) < 0f)
					{
						vector6 = -vector6;
					}
					this.upperArmBendAxis = Vector3.Cross(Quaternion.Inverse(quaternion2) * (vector3 - vector2), vector6);
				}
				if (this.hasShoulder)
				{
					this.bones[0].Read(vector, quaternion);
					this.bones[1].Read(vector2, quaternion2);
					this.bones[2].Read(vector3, quaternion3);
					this.bones[3].Read(vector4, quaternion4);
					return;
				}
				this.bones[0].Read(vector2, quaternion2);
				this.bones[1].Read(vector3, quaternion3);
				this.bones[2].Read(vector4, quaternion4);
			}

			// Token: 0x06001218 RID: 4632 RVA: 0x00032DD0 File Offset: 0x00030FD0
			public override void PreSolve()
			{
				if (this.target != null)
				{
					this.IKPosition = this.target.position;
					this.IKRotation = this.target.rotation;
				}
				this.position = V3Tools.Lerp(this.hand.solverPosition, this.IKPosition, this.positionWeight);
				this.rotation = QuaTools.Lerp(this.hand.solverRotation, this.IKRotation, this.rotationWeight);
				this.shoulder.axis = this.shoulder.axis.normalized;
				this.forearmRelToUpperArm = Quaternion.Inverse(this.upperArm.solverRotation) * this.forearm.solverRotation;
			}

			// Token: 0x06001219 RID: 4633 RVA: 0x00032E92 File Offset: 0x00031092
			public override void ApplyOffsets()
			{
				this.position += this.handPositionOffset;
			}

			// Token: 0x0600121A RID: 4634 RVA: 0x00032EAC File Offset: 0x000310AC
			private void Stretching()
			{
				float num = this.upperArm.length + this.forearm.length;
				Vector3 vector = Vector3.zero;
				Vector3 vector2 = Vector3.zero;
				if (this.armLengthMlp != 1f)
				{
					num *= this.armLengthMlp;
					vector = (this.forearm.solverPosition - this.upperArm.solverPosition) * (this.armLengthMlp - 1f);
					vector2 = (this.hand.solverPosition - this.forearm.solverPosition) * (this.armLengthMlp - 1f);
					this.forearm.solverPosition += vector;
					this.hand.solverPosition += vector + vector2;
				}
				float num2 = Vector3.Distance(this.upperArm.solverPosition, this.position) / num;
				float num3 = this.stretchCurve.Evaluate(num2);
				num3 *= this.positionWeight;
				vector = (this.forearm.solverPosition - this.upperArm.solverPosition) * num3;
				vector2 = (this.hand.solverPosition - this.forearm.solverPosition) * num3;
				this.forearm.solverPosition += vector;
				this.hand.solverPosition += vector + vector2;
			}

			// Token: 0x0600121B RID: 4635 RVA: 0x00033030 File Offset: 0x00031230
			public void Solve(bool isLeft)
			{
				this.chestRotation = Quaternion.LookRotation(this.rootRotation * this.chestForwardAxis, this.rootRotation * this.chestUpAxis);
				this.chestForward = this.chestRotation * Vector3.forward;
				this.chestUp = this.chestRotation * Vector3.up;
				Vector3 vector = Vector3.zero;
				if (this.hasShoulder && this.shoulderRotationWeight > 0f && this.LOD < 1)
				{
					IKSolverVR.Arm.ShoulderRotationMode shoulderRotationMode = this.shoulderRotationMode;
					if (shoulderRotationMode != IKSolverVR.Arm.ShoulderRotationMode.YawPitch)
					{
						if (shoulderRotationMode == IKSolverVR.Arm.ShoulderRotationMode.FromTo)
						{
							Quaternion solverRotation = this.shoulder.solverRotation;
							Quaternion quaternion = Quaternion.FromToRotation((this.upperArm.solverPosition - this.shoulder.solverPosition).normalized + this.chestForward, this.position - this.shoulder.solverPosition);
							quaternion = Quaternion.Slerp(Quaternion.identity, quaternion, 0.5f * this.shoulderRotationWeight * this.positionWeight);
							IKSolverVR.VirtualBone.RotateBy(this.bones, quaternion);
							this.Stretching();
							IKSolverVR.VirtualBone.SolveTrigonometric(this.bones, 0, 2, 3, this.position, Vector3.Cross(this.forearm.solverPosition - this.shoulder.solverPosition, this.hand.solverPosition - this.shoulder.solverPosition), 0.5f * this.shoulderRotationWeight * this.positionWeight);
							vector = this.GetBendNormal(this.position - this.upperArm.solverPosition);
							IKSolverVR.VirtualBone.SolveTrigonometric(this.bones, 1, 2, 3, this.position, vector, this.positionWeight);
							Quaternion quaternion2 = Quaternion.Inverse(Quaternion.LookRotation(this.chestUp, this.chestForward));
							Vector3 vector2 = quaternion2 * (solverRotation * this.shoulder.axis);
							Vector3 vector3 = quaternion2 * (this.shoulder.solverRotation * this.shoulder.axis);
							float num = Mathf.Atan2(vector2.x, vector2.z) * 57.29578f;
							float num2 = Mathf.Atan2(vector3.x, vector3.z) * 57.29578f;
							float num3 = Mathf.DeltaAngle(num, num2);
							if (isLeft)
							{
								num3 = -num3;
							}
							num3 = Mathf.Clamp(num3 * this.shoulderRotationWeight * this.shoulderTwistWeight * 2f * this.positionWeight, 0f, 180f);
							this.shoulder.solverRotation = Quaternion.AngleAxis(num3, this.shoulder.solverRotation * (isLeft ? this.shoulder.axis : (-this.shoulder.axis))) * this.shoulder.solverRotation;
							this.upperArm.solverRotation = Quaternion.AngleAxis(num3, this.upperArm.solverRotation * (isLeft ? this.upperArm.axis : (-this.upperArm.axis))) * this.upperArm.solverRotation;
						}
					}
					else
					{
						Vector3 vector4 = (this.position - this.shoulder.solverPosition).normalized;
						float num4 = (isLeft ? 45f : (-45f));
						Quaternion quaternion3 = Quaternion.AngleAxis((isLeft ? (-90f) : 90f) + num4, this.chestUp) * this.chestRotation;
						Vector3 vector5 = Quaternion.Inverse(quaternion3) * vector4;
						float num5 = Mathf.Atan2(vector5.x, vector5.z) * 57.29578f;
						float num6 = Vector3.Dot(vector5, Vector3.up);
						num6 = 1f - Mathf.Abs(num6);
						num5 *= num6;
						num5 -= num4;
						float num7 = (isLeft ? (-20f) : (-50f));
						float num8 = (isLeft ? 50f : 20f);
						num5 = this.DamperValue(num5, num7 - num4, num8 - num4, 0.7f);
						Vector3 vector6 = this.shoulder.solverRotation * this.shoulder.axis;
						Vector3 vector7 = quaternion3 * (Quaternion.AngleAxis(num5, Vector3.up) * Vector3.forward);
						Quaternion quaternion4 = Quaternion.FromToRotation(vector6, vector7);
						quaternion3 = Quaternion.AngleAxis(isLeft ? (-90f) : 90f, this.chestUp) * this.chestRotation;
						quaternion3 = Quaternion.AngleAxis(isLeft ? (-30f) : 30f, this.chestForward) * quaternion3;
						vector4 = this.position - (this.shoulder.solverPosition + this.chestRotation * (isLeft ? Vector3.right : Vector3.left) * base.mag);
						vector5 = Quaternion.Inverse(quaternion3) * vector4;
						float num9 = Mathf.Atan2(vector5.y, vector5.z) * 57.29578f;
						num9 -= -30f;
						num9 = this.DamperValue(num9, -15f, 75f, 1f);
						Quaternion quaternion5 = Quaternion.AngleAxis(-num9, quaternion3 * Vector3.right) * quaternion4;
						if (this.shoulderRotationWeight * this.positionWeight < 1f)
						{
							quaternion5 = Quaternion.Lerp(Quaternion.identity, quaternion5, this.shoulderRotationWeight * this.positionWeight);
						}
						IKSolverVR.VirtualBone.RotateBy(this.bones, quaternion5);
						this.Stretching();
						vector = this.GetBendNormal(this.position - this.upperArm.solverPosition);
						IKSolverVR.VirtualBone.SolveTrigonometric(this.bones, 1, 2, 3, this.position, vector, this.positionWeight);
						float num10 = Mathf.Clamp(num9 * this.positionWeight * this.shoulderRotationWeight * this.shoulderTwistWeight * 2f, 0f, 180f);
						this.shoulder.solverRotation = Quaternion.AngleAxis(num10, this.shoulder.solverRotation * (isLeft ? this.shoulder.axis : (-this.shoulder.axis))) * this.shoulder.solverRotation;
						this.upperArm.solverRotation = Quaternion.AngleAxis(num10, this.upperArm.solverRotation * (isLeft ? this.upperArm.axis : (-this.upperArm.axis))) * this.upperArm.solverRotation;
					}
				}
				else
				{
					if (this.LOD < 1)
					{
						this.Stretching();
					}
					vector = this.GetBendNormal(this.position - this.upperArm.solverPosition);
					if (this.hasShoulder)
					{
						IKSolverVR.VirtualBone.SolveTrigonometric(this.bones, 1, 2, 3, this.position, vector, this.positionWeight);
					}
					else
					{
						IKSolverVR.VirtualBone.SolveTrigonometric(this.bones, 0, 1, 2, this.position, vector, this.positionWeight);
					}
				}
				if (this.LOD < 1)
				{
					Vector3 vector8 = Quaternion.Inverse(Quaternion.LookRotation(this.upperArm.solverRotation * this.upperArmBendAxis, this.forearm.solverPosition - this.upperArm.solverPosition)) * vector;
					float num11 = Mathf.Atan2(vector8.x, vector8.z) * 57.29578f;
					this.upperArm.solverRotation = Quaternion.AngleAxis(num11, this.forearm.solverPosition - this.upperArm.solverPosition) * this.upperArm.solverRotation;
					Quaternion quaternion6 = this.upperArm.solverRotation * this.forearmRelToUpperArm;
					Quaternion quaternion7 = Quaternion.FromToRotation(quaternion6 * this.forearm.axis, this.hand.solverPosition - this.forearm.solverPosition);
					base.RotateTo(this.forearm, quaternion7 * quaternion6, this.positionWeight);
				}
				if (this.rotationWeight >= 1f)
				{
					this.hand.solverRotation = this.rotation;
					return;
				}
				if (this.rotationWeight > 0f)
				{
					this.hand.solverRotation = Quaternion.Lerp(this.hand.solverRotation, this.rotation, this.rotationWeight);
				}
			}

			// Token: 0x0600121C RID: 4636 RVA: 0x000338A1 File Offset: 0x00031AA1
			public override void ResetOffsets()
			{
				this.handPositionOffset = Vector3.zero;
			}

			// Token: 0x0600121D RID: 4637 RVA: 0x000338B0 File Offset: 0x00031AB0
			public override void Write(ref Vector3[] solvedPositions, ref Quaternion[] solvedRotations)
			{
				if (this.hasShoulder)
				{
					solvedPositions[this.index] = this.shoulder.solverPosition;
					solvedRotations[this.index] = this.shoulder.solverRotation;
				}
				solvedPositions[this.index + 1] = this.upperArm.solverPosition;
				solvedPositions[this.index + 2] = this.forearm.solverPosition;
				solvedPositions[this.index + 3] = this.hand.solverPosition;
				solvedRotations[this.index + 1] = this.upperArm.solverRotation;
				solvedRotations[this.index + 2] = this.forearm.solverRotation;
				solvedRotations[this.index + 3] = this.hand.solverRotation;
			}

			// Token: 0x0600121E RID: 4638 RVA: 0x00033994 File Offset: 0x00031B94
			private float DamperValue(float value, float min, float max, float weight = 1f)
			{
				float num = max - min;
				if (weight < 1f)
				{
					float num2 = max - num * 0.5f;
					float num3 = value - num2;
					num3 *= 0.5f;
					value = num2 + num3;
				}
				value -= min;
				float num4 = Interp.Float(Mathf.Clamp(value / num, 0f, 1f), InterpolationMode.InOutQuintic);
				return Mathf.Lerp(min, max, num4);
			}

			// Token: 0x0600121F RID: 4639 RVA: 0x000339F0 File Offset: 0x00031BF0
			private Vector3 GetBendNormal(Vector3 dir)
			{
				if (this.bendGoal != null)
				{
					this.bendDirection = this.bendGoal.position - this.bones[1].solverPosition;
				}
				Vector3 vector = this.bones[0].solverRotation * this.bones[0].axis;
				Vector3 down = Vector3.down;
				Vector3 vector2 = Quaternion.Inverse(this.chestRotation) * dir.normalized + Vector3.forward;
				Vector3 vector3 = Quaternion.FromToRotation(down, vector2) * Vector3.back;
				Vector3 vector4 = Quaternion.Inverse(this.chestRotation) * vector;
				vector2 = Quaternion.Inverse(this.chestRotation) * dir;
				vector3 = Quaternion.FromToRotation(vector4, vector2) * vector3;
				vector3 = this.chestRotation * vector3;
				vector3 += vector;
				vector3 -= this.rotation * this.wristToPalmAxis;
				vector3 -= this.rotation * this.palmToThumbAxis * 0.5f;
				if (this.bendGoalWeight > 0f)
				{
					vector3 = Vector3.Slerp(vector3, this.bendDirection, this.bendGoalWeight);
				}
				if (this.swivelOffset != 0f)
				{
					vector3 = Quaternion.AngleAxis(this.swivelOffset, -dir) * vector3;
				}
				return Vector3.Cross(vector3, dir);
			}

			// Token: 0x06001220 RID: 4640 RVA: 0x00033B51 File Offset: 0x00031D51
			private void Visualize(IKSolverVR.VirtualBone bone1, IKSolverVR.VirtualBone bone2, IKSolverVR.VirtualBone bone3, Color color)
			{
				Debug.DrawLine(bone1.solverPosition, bone2.solverPosition, color);
				Debug.DrawLine(bone2.solverPosition, bone3.solverPosition, color);
			}

			// Token: 0x04000C1B RID: 3099
			[Tooltip("The hand target. This should not be the hand controller itself, but a child GameObject parented to it so you could adjust it's position/rotation to match the orientation of the hand bone. The best practice for setup would be to move the hand controller to the avatar's hand as it it was held by the avatar, duplicate the avatar's hand bone and parent it to the hand controller. Then assign the duplicate to this slot.")]
			public Transform target;

			// Token: 0x04000C1C RID: 3100
			[Tooltip("The elbow will be bent towards this Transform if 'Bend Goal Weight' > 0.")]
			public Transform bendGoal;

			// Token: 0x04000C1D RID: 3101
			[Tooltip("Positional weight of the hand target. Note that if you have nulled the target, the hand will still be pulled to the last position of the target until you set this value to 0.")]
			[Range(0f, 1f)]
			public float positionWeight = 1f;

			// Token: 0x04000C1E RID: 3102
			[Tooltip("Rotational weight of the hand target. Note that if you have nulled the target, the hand will still be rotated to the last rotation of the target until you set this value to 0.")]
			[Range(0f, 1f)]
			public float rotationWeight = 1f;

			// Token: 0x04000C1F RID: 3103
			[Tooltip("Different techniques for shoulder bone rotation.")]
			public IKSolverVR.Arm.ShoulderRotationMode shoulderRotationMode;

			// Token: 0x04000C20 RID: 3104
			[Tooltip("The weight of shoulder rotation")]
			[Range(0f, 1f)]
			public float shoulderRotationWeight = 1f;

			// Token: 0x04000C21 RID: 3105
			[Tooltip("The weight of twisting the shoulders backwards when arms are lifted up.")]
			[Range(0f, 1f)]
			public float shoulderTwistWeight = 1f;

			// Token: 0x04000C22 RID: 3106
			[Tooltip("If greater than 0, will bend the elbow towards the 'Bend Goal' Transform.")]
			[Range(0f, 1f)]
			public float bendGoalWeight;

			// Token: 0x04000C23 RID: 3107
			[Tooltip("Angular offset of the elbow bending direction.")]
			[Range(-180f, 180f)]
			public float swivelOffset;

			// Token: 0x04000C24 RID: 3108
			[Tooltip("Local axis of the hand bone that points from the wrist towards the palm. Used for defining hand bone orientation. If you have copied VRIK component from another avatar that has different bone orientations, right-click on VRIK header and select 'Guess Hand Orientations' from the context menu.")]
			public Vector3 wristToPalmAxis = Vector3.zero;

			// Token: 0x04000C25 RID: 3109
			[Tooltip("Local axis of the hand bone that points from the palm towards the thumb. Used for defining hand bone orientation. If you have copied VRIK component from another avatar that has different bone orientations, right-click on VRIK header and select 'Guess Hand Orientations' from the context menu.")]
			public Vector3 palmToThumbAxis = Vector3.zero;

			// Token: 0x04000C26 RID: 3110
			[Tooltip("Use this to make the arm shorter/longer. Works by displacement of hand and forearm localPosition.")]
			[Range(0.01f, 2f)]
			public float armLengthMlp = 1f;

			// Token: 0x04000C27 RID: 3111
			[Tooltip("Evaluates stretching of the arm by target distance relative to arm length. Value at time 1 represents stretching amount at the point where distance to the target is equal to arm length. Value at time 2 represents stretching amount at the point where distance to the target is double the arm length. Value represents the amount of stretching. Linear stretching would be achieved with a linear curve going up by 45 degrees. Increase the range of stretching by moving the last key up and right at the same amount. Smoothing in the curve can help reduce elbow snapping (start stretching the arm slightly before target distance reaches arm length). To get a good optimal value for this curve, please go to the 'VRIK (Basic)' demo scene and copy the stretch curve over from the Pilot character.")]
			public AnimationCurve stretchCurve = new AnimationCurve();

			// Token: 0x04000C28 RID: 3112
			[HideInInspector]
			[NonSerialized]
			public Vector3 IKPosition;

			// Token: 0x04000C29 RID: 3113
			[HideInInspector]
			[NonSerialized]
			public Quaternion IKRotation = Quaternion.identity;

			// Token: 0x04000C2A RID: 3114
			[HideInInspector]
			[NonSerialized]
			public Vector3 bendDirection = Vector3.back;

			// Token: 0x04000C2B RID: 3115
			[HideInInspector]
			[NonSerialized]
			public Vector3 handPositionOffset;

			// Token: 0x04000C2E RID: 3118
			private bool hasShoulder;

			// Token: 0x04000C2F RID: 3119
			private Vector3 chestForwardAxis;

			// Token: 0x04000C30 RID: 3120
			private Vector3 chestUpAxis;

			// Token: 0x04000C31 RID: 3121
			private Quaternion chestRotation = Quaternion.identity;

			// Token: 0x04000C32 RID: 3122
			private Vector3 chestForward;

			// Token: 0x04000C33 RID: 3123
			private Vector3 chestUp;

			// Token: 0x04000C34 RID: 3124
			private Quaternion forearmRelToUpperArm = Quaternion.identity;

			// Token: 0x04000C35 RID: 3125
			private Vector3 upperArmBendAxis;

			// Token: 0x04000C36 RID: 3126
			private const float yawOffsetAngle = 45f;

			// Token: 0x04000C37 RID: 3127
			private const float pitchOffsetAngle = -30f;

			// Token: 0x020002B9 RID: 697
			[Serializable]
			public enum ShoulderRotationMode
			{
				// Token: 0x04000DED RID: 3565
				YawPitch,
				// Token: 0x04000DEE RID: 3566
				FromTo
			}
		}

		// Token: 0x0200027D RID: 637
		[Serializable]
		public abstract class BodyPart
		{
			// Token: 0x06001222 RID: 4642
			protected abstract void OnRead(Vector3[] positions, Quaternion[] rotations, bool hasChest, bool hasNeck, bool hasShoulders, bool hasToes, bool hasLegs, int rootIndex, int index);

			// Token: 0x06001223 RID: 4643
			public abstract void PreSolve();

			// Token: 0x06001224 RID: 4644
			public abstract void Write(ref Vector3[] solvedPositions, ref Quaternion[] solvedRotations);

			// Token: 0x06001225 RID: 4645
			public abstract void ApplyOffsets();

			// Token: 0x06001226 RID: 4646
			public abstract void ResetOffsets();

			// Token: 0x170000A9 RID: 169
			// (get) Token: 0x06001227 RID: 4647 RVA: 0x00033C13 File Offset: 0x00031E13
			// (set) Token: 0x06001228 RID: 4648 RVA: 0x00033C1B File Offset: 0x00031E1B
			public float sqrMag { get; private set; }

			// Token: 0x170000AA RID: 170
			// (get) Token: 0x06001229 RID: 4649 RVA: 0x00033C24 File Offset: 0x00031E24
			// (set) Token: 0x0600122A RID: 4650 RVA: 0x00033C2C File Offset: 0x00031E2C
			public float mag { get; private set; }

			// Token: 0x0600122B RID: 4651 RVA: 0x00033C35 File Offset: 0x00031E35
			public void SetLOD(int LOD)
			{
				this.LOD = LOD;
			}

			// Token: 0x0600122C RID: 4652 RVA: 0x00033C40 File Offset: 0x00031E40
			public void Read(Vector3[] positions, Quaternion[] rotations, bool hasChest, bool hasNeck, bool hasShoulders, bool hasToes, bool hasLegs, int rootIndex, int index)
			{
				this.index = index;
				this.rootPosition = positions[rootIndex];
				this.rootRotation = rotations[rootIndex];
				this.OnRead(positions, rotations, hasChest, hasNeck, hasShoulders, hasToes, hasLegs, rootIndex, index);
				this.mag = IKSolverVR.VirtualBone.PreSolve(ref this.bones);
				this.sqrMag = this.mag * this.mag;
				this.initiated = true;
			}

			// Token: 0x0600122D RID: 4653 RVA: 0x00033CB4 File Offset: 0x00031EB4
			public void MovePosition(Vector3 position)
			{
				Vector3 vector = position - this.bones[0].solverPosition;
				IKSolverVR.VirtualBone[] array = this.bones;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].solverPosition += vector;
				}
			}

			// Token: 0x0600122E RID: 4654 RVA: 0x00033D00 File Offset: 0x00031F00
			public void MoveRotation(Quaternion rotation)
			{
				Quaternion quaternion = QuaTools.FromToRotation(this.bones[0].solverRotation, rotation);
				IKSolverVR.VirtualBone.RotateAroundPoint(this.bones, 0, this.bones[0].solverPosition, quaternion);
			}

			// Token: 0x0600122F RID: 4655 RVA: 0x00033D3B File Offset: 0x00031F3B
			public void Translate(Vector3 position, Quaternion rotation)
			{
				this.MovePosition(position);
				this.MoveRotation(rotation);
			}

			// Token: 0x06001230 RID: 4656 RVA: 0x00033D4C File Offset: 0x00031F4C
			public void TranslateRoot(Vector3 newRootPos, Quaternion newRootRot)
			{
				Vector3 vector = newRootPos - this.rootPosition;
				this.rootPosition = newRootPos;
				IKSolverVR.VirtualBone[] array = this.bones;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].solverPosition += vector;
				}
				Quaternion quaternion = QuaTools.FromToRotation(this.rootRotation, newRootRot);
				this.rootRotation = newRootRot;
				IKSolverVR.VirtualBone.RotateAroundPoint(this.bones, 0, newRootPos, quaternion);
			}

			// Token: 0x06001231 RID: 4657 RVA: 0x00033DB8 File Offset: 0x00031FB8
			public void RotateTo(IKSolverVR.VirtualBone bone, Quaternion rotation, float weight = 1f)
			{
				if (weight <= 0f)
				{
					return;
				}
				Quaternion quaternion = QuaTools.FromToRotation(bone.solverRotation, rotation);
				if (weight < 1f)
				{
					quaternion = Quaternion.Slerp(Quaternion.identity, quaternion, weight);
				}
				for (int i = 0; i < this.bones.Length; i++)
				{
					if (this.bones[i] == bone)
					{
						IKSolverVR.VirtualBone.RotateAroundPoint(this.bones, i, this.bones[i].solverPosition, quaternion);
						return;
					}
				}
			}

			// Token: 0x06001232 RID: 4658 RVA: 0x00033E2C File Offset: 0x0003202C
			public void Visualize(Color color)
			{
				for (int i = 0; i < this.bones.Length - 1; i++)
				{
					Debug.DrawLine(this.bones[i].solverPosition, this.bones[i + 1].solverPosition, color);
				}
			}

			// Token: 0x06001233 RID: 4659 RVA: 0x00033E70 File Offset: 0x00032070
			public void Visualize()
			{
				this.Visualize(Color.white);
			}

			// Token: 0x04000C3A RID: 3130
			[HideInInspector]
			public IKSolverVR.VirtualBone[] bones = new IKSolverVR.VirtualBone[0];

			// Token: 0x04000C3B RID: 3131
			protected bool initiated;

			// Token: 0x04000C3C RID: 3132
			protected Vector3 rootPosition;

			// Token: 0x04000C3D RID: 3133
			protected Quaternion rootRotation = Quaternion.identity;

			// Token: 0x04000C3E RID: 3134
			protected int index = -1;

			// Token: 0x04000C3F RID: 3135
			protected int LOD;
		}

		// Token: 0x0200027E RID: 638
		[Serializable]
		public class Footstep
		{
			// Token: 0x170000AB RID: 171
			// (get) Token: 0x06001235 RID: 4661 RVA: 0x00033EA3 File Offset: 0x000320A3
			public bool isStepping
			{
				get
				{
					return this.stepProgress < 1f;
				}
			}

			// Token: 0x170000AC RID: 172
			// (get) Token: 0x06001236 RID: 4662 RVA: 0x00033EB2 File Offset: 0x000320B2
			// (set) Token: 0x06001237 RID: 4663 RVA: 0x00033EBA File Offset: 0x000320BA
			public float stepProgress { get; private set; }

			// Token: 0x06001238 RID: 4664 RVA: 0x00033EC4 File Offset: 0x000320C4
			public Footstep(Quaternion rootRotation, Vector3 footPosition, Quaternion footRotation, Vector3 characterSpaceOffset)
			{
				this.characterSpaceOffset = characterSpaceOffset;
				this.Reset(rootRotation, footPosition, footRotation);
				this.footRelativeToRoot = Quaternion.Inverse(rootRotation) * this.rotation;
			}

			// Token: 0x06001239 RID: 4665 RVA: 0x00033F44 File Offset: 0x00032144
			public void Reset(Quaternion rootRotation, Vector3 footPosition, Quaternion footRotation)
			{
				this.position = footPosition;
				this.rotation = footRotation;
				this.stepFrom = this.position;
				this.stepTo = this.position;
				this.stepFromRot = this.rotation;
				this.stepToRot = this.rotation;
				this.stepToRootRot = rootRotation;
				this.stepProgress = 1f;
			}

			// Token: 0x0600123A RID: 4666 RVA: 0x00033FA4 File Offset: 0x000321A4
			public void StepTo(Vector3 p, Quaternion rootRotation, float stepThreshold)
			{
				if (Vector3.Magnitude(p - this.stepTo) < stepThreshold && Quaternion.Angle(rootRotation, this.stepToRootRot) < 25f)
				{
					return;
				}
				this.stepFrom = this.position;
				this.stepTo = p;
				this.stepFromRot = this.rotation;
				this.stepToRootRot = rootRotation;
				this.stepToRot = rootRotation * this.footRelativeToRoot;
				this.stepProgress = 0f;
			}

			// Token: 0x0600123B RID: 4667 RVA: 0x0003401C File Offset: 0x0003221C
			public void UpdateStepping(Vector3 p, Quaternion rootRotation, float speed)
			{
				this.stepTo = Vector3.Lerp(this.stepTo, p, Time.deltaTime * speed);
				this.stepToRot = Quaternion.Lerp(this.stepToRot, rootRotation * this.footRelativeToRoot, Time.deltaTime * speed);
				this.stepToRootRot = this.stepToRot * Quaternion.Inverse(this.footRelativeToRoot);
			}

			// Token: 0x0600123C RID: 4668 RVA: 0x00034084 File Offset: 0x00032284
			public void UpdateStanding(Quaternion rootRotation, float minAngle, float speed)
			{
				if (speed <= 0f || minAngle >= 180f)
				{
					return;
				}
				Quaternion quaternion = rootRotation * this.footRelativeToRoot;
				float num = Quaternion.Angle(this.rotation, quaternion);
				if (num > minAngle)
				{
					this.rotation = Quaternion.RotateTowards(this.rotation, quaternion, Mathf.Min(Time.deltaTime * speed * (1f - this.supportLegW), num - minAngle));
				}
			}

			// Token: 0x0600123D RID: 4669 RVA: 0x000340F0 File Offset: 0x000322F0
			public void Update(InterpolationMode interpolation, UnityEvent onStep)
			{
				float num = (this.isSupportLeg ? 1f : 0f);
				this.supportLegW = Mathf.SmoothDamp(this.supportLegW, num, ref this.supportLegWV, 0.2f);
				if (!this.isStepping)
				{
					return;
				}
				this.stepProgress = Mathf.MoveTowards(this.stepProgress, 1f, Time.deltaTime * this.stepSpeed);
				if (this.stepProgress >= 1f)
				{
					onStep.Invoke();
				}
				float num2 = Interp.Float(this.stepProgress, interpolation);
				this.position = Vector3.Lerp(this.stepFrom, this.stepTo, num2);
				this.rotation = Quaternion.Lerp(this.stepFromRot, this.stepToRot, num2);
			}

			// Token: 0x04000C40 RID: 3136
			public float stepSpeed = 3f;

			// Token: 0x04000C41 RID: 3137
			public Vector3 characterSpaceOffset;

			// Token: 0x04000C42 RID: 3138
			public Vector3 position;

			// Token: 0x04000C43 RID: 3139
			public Quaternion rotation = Quaternion.identity;

			// Token: 0x04000C44 RID: 3140
			public Quaternion stepToRootRot = Quaternion.identity;

			// Token: 0x04000C45 RID: 3141
			public bool isSupportLeg;

			// Token: 0x04000C47 RID: 3143
			public Vector3 stepFrom;

			// Token: 0x04000C48 RID: 3144
			public Vector3 stepTo;

			// Token: 0x04000C49 RID: 3145
			public Quaternion stepFromRot = Quaternion.identity;

			// Token: 0x04000C4A RID: 3146
			public Quaternion stepToRot = Quaternion.identity;

			// Token: 0x04000C4B RID: 3147
			private Quaternion footRelativeToRoot = Quaternion.identity;

			// Token: 0x04000C4C RID: 3148
			private float supportLegW;

			// Token: 0x04000C4D RID: 3149
			private float supportLegWV;
		}

		// Token: 0x0200027F RID: 639
		[Serializable]
		public class Leg : IKSolverVR.BodyPart
		{
			// Token: 0x170000AD RID: 173
			// (get) Token: 0x0600123E RID: 4670 RVA: 0x000341AA File Offset: 0x000323AA
			// (set) Token: 0x0600123F RID: 4671 RVA: 0x000341B2 File Offset: 0x000323B2
			public Vector3 position { get; private set; }

			// Token: 0x170000AE RID: 174
			// (get) Token: 0x06001240 RID: 4672 RVA: 0x000341BB File Offset: 0x000323BB
			// (set) Token: 0x06001241 RID: 4673 RVA: 0x000341C3 File Offset: 0x000323C3
			public Quaternion rotation { get; private set; }

			// Token: 0x170000AF RID: 175
			// (get) Token: 0x06001242 RID: 4674 RVA: 0x000341CC File Offset: 0x000323CC
			// (set) Token: 0x06001243 RID: 4675 RVA: 0x000341D4 File Offset: 0x000323D4
			public bool hasToes { get; private set; }

			// Token: 0x170000B0 RID: 176
			// (get) Token: 0x06001244 RID: 4676 RVA: 0x000341DD File Offset: 0x000323DD
			public IKSolverVR.VirtualBone thigh
			{
				get
				{
					return this.bones[0];
				}
			}

			// Token: 0x170000B1 RID: 177
			// (get) Token: 0x06001245 RID: 4677 RVA: 0x000341E7 File Offset: 0x000323E7
			private IKSolverVR.VirtualBone calf
			{
				get
				{
					return this.bones[1];
				}
			}

			// Token: 0x170000B2 RID: 178
			// (get) Token: 0x06001246 RID: 4678 RVA: 0x000341F1 File Offset: 0x000323F1
			private IKSolverVR.VirtualBone foot
			{
				get
				{
					return this.bones[2];
				}
			}

			// Token: 0x170000B3 RID: 179
			// (get) Token: 0x06001247 RID: 4679 RVA: 0x000341FB File Offset: 0x000323FB
			private IKSolverVR.VirtualBone toes
			{
				get
				{
					return this.bones[3];
				}
			}

			// Token: 0x170000B4 RID: 180
			// (get) Token: 0x06001248 RID: 4680 RVA: 0x00034205 File Offset: 0x00032405
			public IKSolverVR.VirtualBone lastBone
			{
				get
				{
					return this.bones[this.bones.Length - 1];
				}
			}

			// Token: 0x170000B5 RID: 181
			// (get) Token: 0x06001249 RID: 4681 RVA: 0x00034218 File Offset: 0x00032418
			// (set) Token: 0x0600124A RID: 4682 RVA: 0x00034220 File Offset: 0x00032420
			public Vector3 thighRelativeToPelvis { get; private set; }

			// Token: 0x0600124B RID: 4683 RVA: 0x0003422C File Offset: 0x0003242C
			protected override void OnRead(Vector3[] positions, Quaternion[] rotations, bool hasChest, bool hasNeck, bool hasShoulders, bool hasToes, bool hasLegs, int rootIndex, int index)
			{
				Vector3 vector = positions[index];
				Quaternion quaternion = rotations[index];
				Vector3 vector2 = positions[index + 1];
				Quaternion quaternion2 = rotations[index + 1];
				Vector3 vector3 = positions[index + 2];
				Quaternion quaternion3 = rotations[index + 2];
				Vector3 vector4 = positions[index + 3];
				Quaternion quaternion4 = rotations[index + 3];
				if (!this.initiated)
				{
					this.hasToes = hasToes;
					this.bones = new IKSolverVR.VirtualBone[hasToes ? 4 : 3];
					if (hasToes)
					{
						this.bones[0] = new IKSolverVR.VirtualBone(vector, quaternion);
						this.bones[1] = new IKSolverVR.VirtualBone(vector2, quaternion2);
						this.bones[2] = new IKSolverVR.VirtualBone(vector3, quaternion3);
						this.bones[3] = new IKSolverVR.VirtualBone(vector4, quaternion4);
						this.IKPosition = vector4;
						this.IKRotation = quaternion4;
					}
					else
					{
						this.bones[0] = new IKSolverVR.VirtualBone(vector, quaternion);
						this.bones[1] = new IKSolverVR.VirtualBone(vector2, quaternion2);
						this.bones[2] = new IKSolverVR.VirtualBone(vector3, quaternion3);
						this.IKPosition = vector3;
						this.IKRotation = quaternion3;
					}
					this.bendNormal = Vector3.Cross(vector2 - vector, vector3 - vector2);
					this.bendNormalRelToPelvis = Quaternion.Inverse(this.rootRotation) * this.bendNormal;
					this.bendNormalRelToTarget = Quaternion.Inverse(this.IKRotation) * this.bendNormal;
					this.rotation = this.IKRotation;
				}
				if (hasToes)
				{
					this.bones[0].Read(vector, quaternion);
					this.bones[1].Read(vector2, quaternion2);
					this.bones[2].Read(vector3, quaternion3);
					this.bones[3].Read(vector4, quaternion4);
					return;
				}
				this.bones[0].Read(vector, quaternion);
				this.bones[1].Read(vector2, quaternion2);
				this.bones[2].Read(vector3, quaternion3);
			}

			// Token: 0x0600124C RID: 4684 RVA: 0x00034420 File Offset: 0x00032620
			public override void PreSolve()
			{
				if (this.target != null)
				{
					this.IKPosition = this.target.position;
					this.IKRotation = this.target.rotation;
				}
				this.footPosition = this.foot.solverPosition;
				this.footRotation = this.foot.solverRotation;
				this.position = this.lastBone.solverPosition;
				this.rotation = this.lastBone.solverRotation;
				if (this.rotationWeight > 0f)
				{
					this.ApplyRotationOffset(QuaTools.FromToRotation(this.rotation, this.IKRotation), this.rotationWeight);
				}
				if (this.positionWeight > 0f)
				{
					this.ApplyPositionOffset(this.IKPosition - this.position, this.positionWeight);
				}
				this.thighRelativeToPelvis = Quaternion.Inverse(this.rootRotation) * (this.thigh.solverPosition - this.rootPosition);
				this.calfRelToThigh = Quaternion.Inverse(this.thigh.solverRotation) * this.calf.solverRotation;
				this.thighRelToFoot = Quaternion.Inverse(this.lastBone.solverRotation) * this.thigh.solverRotation;
				if (this.useAnimatedBendNormal)
				{
					this.bendNormal = Vector3.Cross(this.calf.solverPosition - this.thigh.solverPosition, this.foot.solverPosition - this.calf.solverPosition);
					return;
				}
				if (this.bendToTargetWeight <= 0f)
				{
					this.bendNormal = this.rootRotation * this.bendNormalRelToPelvis;
					return;
				}
				if (this.bendToTargetWeight >= 1f)
				{
					this.bendNormal = this.rotation * this.bendNormalRelToTarget;
					return;
				}
				this.bendNormal = Vector3.Slerp(this.rootRotation * this.bendNormalRelToPelvis, this.rotation * this.bendNormalRelToTarget, this.bendToTargetWeight);
			}

			// Token: 0x0600124D RID: 4685 RVA: 0x00034634 File Offset: 0x00032834
			public override void ApplyOffsets()
			{
				this.ApplyPositionOffset(this.footPositionOffset, 1f);
				this.ApplyRotationOffset(this.footRotationOffset, 1f);
				Quaternion quaternion = Quaternion.FromToRotation(this.footPosition - this.position, this.footPosition + this.heelPositionOffset - this.position);
				this.footPosition = this.position + quaternion * (this.footPosition - this.position);
				this.footRotation = quaternion * this.footRotation;
				float num = 0f;
				if (this.bendGoal != null && this.bendGoalWeight > 0f)
				{
					Vector3 vector = Vector3.Cross(this.bendGoal.position - this.thigh.solverPosition, this.position - this.thigh.solverPosition);
					Vector3 vector2 = Quaternion.Inverse(Quaternion.LookRotation(this.bendNormal, this.thigh.solverPosition - this.foot.solverPosition)) * vector;
					num = Mathf.Atan2(vector2.x, vector2.z) * 57.29578f * this.bendGoalWeight;
				}
				float num2 = this.swivelOffset + num;
				if (num2 != 0f)
				{
					this.bendNormal = Quaternion.AngleAxis(num2, this.thigh.solverPosition - this.lastBone.solverPosition) * this.bendNormal;
					this.thigh.solverRotation = Quaternion.AngleAxis(-num2, this.thigh.solverRotation * this.thigh.axis) * this.thigh.solverRotation;
				}
			}

			// Token: 0x0600124E RID: 4686 RVA: 0x00034802 File Offset: 0x00032A02
			private void ApplyPositionOffset(Vector3 offset, float weight)
			{
				if (weight <= 0f)
				{
					return;
				}
				offset *= weight;
				this.footPosition += offset;
				this.position += offset;
			}

			// Token: 0x0600124F RID: 4687 RVA: 0x0003483C File Offset: 0x00032A3C
			private void ApplyRotationOffset(Quaternion offset, float weight)
			{
				if (weight <= 0f)
				{
					return;
				}
				if (weight < 1f)
				{
					offset = Quaternion.Lerp(Quaternion.identity, offset, weight);
				}
				this.footRotation = offset * this.footRotation;
				this.rotation = offset * this.rotation;
				this.bendNormal = offset * this.bendNormal;
				this.footPosition = this.position + offset * (this.footPosition - this.position);
			}

			// Token: 0x06001250 RID: 4688 RVA: 0x000348C8 File Offset: 0x00032AC8
			public void Solve(bool stretch)
			{
				if (stretch && this.LOD < 1)
				{
					this.Stretching();
				}
				IKSolverVR.VirtualBone.SolveTrigonometric(this.bones, 0, 1, 2, this.footPosition, this.bendNormal, 1f);
				base.RotateTo(this.foot, this.footRotation, 1f);
				if (!this.hasToes)
				{
					this.FixTwistRotations();
					return;
				}
				Vector3 vector = Vector3.Cross(this.foot.solverPosition - this.thigh.solverPosition, this.toes.solverPosition - this.foot.solverPosition);
				IKSolverVR.VirtualBone.SolveTrigonometric(this.bones, 0, 2, 3, this.position, vector, 1f);
				this.FixTwistRotations();
				this.toes.solverRotation = this.rotation;
			}

			// Token: 0x06001251 RID: 4689 RVA: 0x0003499C File Offset: 0x00032B9C
			private void FixTwistRotations()
			{
				if (this.LOD < 1)
				{
					if (this.bendToTargetWeight > 0f)
					{
						Quaternion quaternion = this.rotation * this.thighRelToFoot;
						Quaternion quaternion2 = Quaternion.FromToRotation(quaternion * this.thigh.axis, this.calf.solverPosition - this.thigh.solverPosition);
						if (this.bendToTargetWeight < 1f)
						{
							this.thigh.solverRotation = Quaternion.Slerp(this.thigh.solverRotation, quaternion2 * quaternion, this.bendToTargetWeight);
						}
						else
						{
							this.thigh.solverRotation = quaternion2 * quaternion;
						}
					}
					Quaternion quaternion3 = this.thigh.solverRotation * this.calfRelToThigh;
					Quaternion quaternion4 = Quaternion.FromToRotation(quaternion3 * this.calf.axis, this.foot.solverPosition - this.calf.solverPosition);
					this.calf.solverRotation = quaternion4 * quaternion3;
				}
			}

			// Token: 0x06001252 RID: 4690 RVA: 0x00034AB0 File Offset: 0x00032CB0
			private void Stretching()
			{
				float num = this.thigh.length + this.calf.length;
				Vector3 vector = Vector3.zero;
				Vector3 vector2 = Vector3.zero;
				if (this.legLengthMlp != 1f)
				{
					num *= this.legLengthMlp;
					vector = (this.calf.solverPosition - this.thigh.solverPosition) * (this.legLengthMlp - 1f) * this.positionWeight;
					vector2 = (this.foot.solverPosition - this.calf.solverPosition) * (this.legLengthMlp - 1f) * this.positionWeight;
					this.calf.solverPosition += vector;
					this.foot.solverPosition += vector + vector2;
					if (this.hasToes)
					{
						this.toes.solverPosition += vector + vector2;
					}
				}
				float num2 = Vector3.Distance(this.thigh.solverPosition, this.footPosition) / num;
				float num3 = this.stretchCurve.Evaluate(num2) * this.positionWeight;
				vector = (this.calf.solverPosition - this.thigh.solverPosition) * num3;
				vector2 = (this.foot.solverPosition - this.calf.solverPosition) * num3;
				this.calf.solverPosition += vector;
				this.foot.solverPosition += vector + vector2;
				if (this.hasToes)
				{
					this.toes.solverPosition += vector + vector2;
				}
			}

			// Token: 0x06001253 RID: 4691 RVA: 0x00034C90 File Offset: 0x00032E90
			public override void Write(ref Vector3[] solvedPositions, ref Quaternion[] solvedRotations)
			{
				solvedRotations[this.index] = this.thigh.solverRotation;
				solvedRotations[this.index + 1] = this.calf.solverRotation;
				solvedRotations[this.index + 2] = this.foot.solverRotation;
				solvedPositions[this.index] = this.thigh.solverPosition;
				solvedPositions[this.index + 1] = this.calf.solverPosition;
				solvedPositions[this.index + 2] = this.foot.solverPosition;
				if (this.hasToes)
				{
					solvedRotations[this.index + 3] = this.toes.solverRotation;
					solvedPositions[this.index + 3] = this.toes.solverPosition;
				}
			}

			// Token: 0x06001254 RID: 4692 RVA: 0x00034D71 File Offset: 0x00032F71
			public override void ResetOffsets()
			{
				this.footPositionOffset = Vector3.zero;
				this.footRotationOffset = Quaternion.identity;
				this.heelPositionOffset = Vector3.zero;
			}

			// Token: 0x04000C4E RID: 3150
			[Tooltip("The foot/toe target. This should not be the foot tracker itself, but a child GameObject parented to it so you could adjust it's position/rotation to match the orientation of the foot/toe bone. If a toe bone is assigned in the References, the solver will match the toe bone to this target. If no toe bone assigned, foot bone will be used instead.")]
			public Transform target;

			// Token: 0x04000C4F RID: 3151
			[Tooltip("The knee will be bent towards this Transform if 'Bend Goal Weight' > 0.")]
			public Transform bendGoal;

			// Token: 0x04000C50 RID: 3152
			[Tooltip("Positional weight of the toe/foot target. Note that if you have nulled the target, the foot will still be pulled to the last position of the target until you set this value to 0.")]
			[Range(0f, 1f)]
			public float positionWeight;

			// Token: 0x04000C51 RID: 3153
			[Tooltip("Rotational weight of the toe/foot target. Note that if you have nulled the target, the foot will still be rotated to the last rotation of the target until you set this value to 0.")]
			[Range(0f, 1f)]
			public float rotationWeight;

			// Token: 0x04000C52 RID: 3154
			[Tooltip("If greater than 0, will bend the knee towards the 'Bend Goal' Transform.")]
			[Range(0f, 1f)]
			public float bendGoalWeight;

			// Token: 0x04000C53 RID: 3155
			[Tooltip("Angular offset of knee bending direction.")]
			[Range(-180f, 180f)]
			public float swivelOffset;

			// Token: 0x04000C54 RID: 3156
			[Tooltip("If 0, the bend plane will be locked to the rotation of the pelvis and rotating the foot will have no effect on the knee direction. If 1, to the target rotation of the leg so that the knee will bend towards the forward axis of the foot. Values in between will be slerped between the two.")]
			[Range(0f, 1f)]
			public float bendToTargetWeight = 0.5f;

			// Token: 0x04000C55 RID: 3157
			[Tooltip("Use this to make the leg shorter/longer. Works by displacement of foot and calf localPosition.")]
			[Range(0.01f, 2f)]
			public float legLengthMlp = 1f;

			// Token: 0x04000C56 RID: 3158
			[Tooltip("Evaluates stretching of the leg by target distance relative to leg length. Value at time 1 represents stretching amount at the point where distance to the target is equal to leg length. Value at time 1 represents stretching amount at the point where distance to the target is double the leg length. Value represents the amount of stretching. Linear stretching would be achieved with a linear curve going up by 45 degrees. Increase the range of stretching by moving the last key up and right at the same amount. Smoothing in the curve can help reduce knee snapping (start stretching the arm slightly before target distance reaches leg length). To get a good optimal value for this curve, please go to the 'VRIK (Basic)' demo scene and copy the stretch curve over from the Pilot character.")]
			public AnimationCurve stretchCurve = new AnimationCurve();

			// Token: 0x04000C57 RID: 3159
			[HideInInspector]
			[NonSerialized]
			public Vector3 IKPosition;

			// Token: 0x04000C58 RID: 3160
			[HideInInspector]
			[NonSerialized]
			public Quaternion IKRotation = Quaternion.identity;

			// Token: 0x04000C59 RID: 3161
			[HideInInspector]
			[NonSerialized]
			public Vector3 footPositionOffset;

			// Token: 0x04000C5A RID: 3162
			[HideInInspector]
			[NonSerialized]
			public Vector3 heelPositionOffset;

			// Token: 0x04000C5B RID: 3163
			[HideInInspector]
			[NonSerialized]
			public Quaternion footRotationOffset = Quaternion.identity;

			// Token: 0x04000C5C RID: 3164
			[HideInInspector]
			[NonSerialized]
			public float currentMag;

			// Token: 0x04000C5D RID: 3165
			[HideInInspector]
			public bool useAnimatedBendNormal;

			// Token: 0x04000C62 RID: 3170
			private Vector3 footPosition;

			// Token: 0x04000C63 RID: 3171
			private Quaternion footRotation = Quaternion.identity;

			// Token: 0x04000C64 RID: 3172
			private Vector3 bendNormal;

			// Token: 0x04000C65 RID: 3173
			private Quaternion calfRelToThigh = Quaternion.identity;

			// Token: 0x04000C66 RID: 3174
			private Quaternion thighRelToFoot = Quaternion.identity;

			// Token: 0x04000C67 RID: 3175
			private Vector3 bendNormalRelToPelvis;

			// Token: 0x04000C68 RID: 3176
			private Vector3 bendNormalRelToTarget;
		}

		// Token: 0x02000280 RID: 640
		[Serializable]
		public class Locomotion
		{
			// Token: 0x170000B6 RID: 182
			// (get) Token: 0x06001256 RID: 4694 RVA: 0x00034DFF File Offset: 0x00032FFF
			// (set) Token: 0x06001257 RID: 4695 RVA: 0x00034E07 File Offset: 0x00033007
			public Vector3 centerOfMass { get; private set; }

			// Token: 0x06001258 RID: 4696 RVA: 0x00034E10 File Offset: 0x00033010
			public void Initiate(Vector3[] positions, Quaternion[] rotations, bool hasToes)
			{
				this.leftFootIndex = (hasToes ? 17 : 16);
				this.rightFootIndex = (hasToes ? 21 : 20);
				this.footsteps = new IKSolverVR.Footstep[]
				{
					new IKSolverVR.Footstep(rotations[0], positions[this.leftFootIndex], rotations[this.leftFootIndex], this.footDistance * Vector3.left),
					new IKSolverVR.Footstep(rotations[0], positions[this.rightFootIndex], rotations[this.rightFootIndex], this.footDistance * Vector3.right)
				};
			}

			// Token: 0x06001259 RID: 4697 RVA: 0x00034EB8 File Offset: 0x000330B8
			public void Reset(Vector3[] positions, Quaternion[] rotations)
			{
				this.lastComPosition = Vector3.Lerp(positions[1], positions[5], 0.25f) + rotations[0] * this.offset;
				this.comVelocity = Vector3.zero;
				this.footsteps[0].Reset(rotations[0], positions[this.leftFootIndex], rotations[this.leftFootIndex]);
				this.footsteps[1].Reset(rotations[0], positions[this.rightFootIndex], rotations[this.rightFootIndex]);
			}

			// Token: 0x0600125A RID: 4698 RVA: 0x00034F60 File Offset: 0x00033160
			public void AddDeltaRotation(Quaternion delta, Vector3 pivot)
			{
				Vector3 vector = this.lastComPosition - pivot;
				this.lastComPosition = pivot + delta * vector;
				foreach (IKSolverVR.Footstep footstep in this.footsteps)
				{
					footstep.rotation = delta * footstep.rotation;
					footstep.stepFromRot = delta * footstep.stepFromRot;
					footstep.stepToRot = delta * footstep.stepToRot;
					footstep.stepToRootRot = delta * footstep.stepToRootRot;
					Vector3 vector2 = footstep.position - pivot;
					footstep.position = pivot + delta * vector2;
					Vector3 vector3 = footstep.stepFrom - pivot;
					footstep.stepFrom = pivot + delta * vector3;
					Vector3 vector4 = footstep.stepTo - pivot;
					footstep.stepTo = pivot + delta * vector4;
				}
			}

			// Token: 0x0600125B RID: 4699 RVA: 0x0003505C File Offset: 0x0003325C
			public void AddDeltaPosition(Vector3 delta)
			{
				this.lastComPosition += delta;
				foreach (IKSolverVR.Footstep footstep in this.footsteps)
				{
					footstep.position += delta;
					footstep.stepFrom += delta;
					footstep.stepTo += delta;
				}
			}

			// Token: 0x0600125C RID: 4700 RVA: 0x000350C8 File Offset: 0x000332C8
			public void Solve(IKSolverVR.VirtualBone rootBone, IKSolverVR.Spine spine, IKSolverVR.Leg leftLeg, IKSolverVR.Leg rightLeg, IKSolverVR.Arm leftArm, IKSolverVR.Arm rightArm, int supportLegIndex, out Vector3 leftFootPosition, out Vector3 rightFootPosition, out Quaternion leftFootRotation, out Quaternion rightFootRotation, out float leftFootOffset, out float rightFootOffset, out float leftHeelOffset, out float rightHeelOffset)
			{
				if (this.weight <= 0f)
				{
					leftFootPosition = Vector3.zero;
					rightFootPosition = Vector3.zero;
					leftFootRotation = Quaternion.identity;
					rightFootRotation = Quaternion.identity;
					leftFootOffset = 0f;
					rightFootOffset = 0f;
					leftHeelOffset = 0f;
					rightHeelOffset = 0f;
					return;
				}
				Vector3 vector = rootBone.solverRotation * Vector3.up;
				Vector3 vector2 = spine.pelvis.solverPosition + spine.pelvis.solverRotation * leftLeg.thighRelativeToPelvis;
				Vector3 vector3 = spine.pelvis.solverPosition + spine.pelvis.solverRotation * rightLeg.thighRelativeToPelvis;
				this.footsteps[0].characterSpaceOffset = this.footDistance * Vector3.left;
				this.footsteps[1].characterSpaceOffset = this.footDistance * Vector3.right;
				Vector3 faceDirection = spine.faceDirection;
				Vector3 vector4 = V3Tools.ExtractVertical(faceDirection, vector, 1f);
				Quaternion quaternion = Quaternion.LookRotation(faceDirection - vector4, vector);
				if (spine.rootHeadingOffset != 0f)
				{
					quaternion = Quaternion.AngleAxis(spine.rootHeadingOffset, vector) * quaternion;
				}
				float num = 1f;
				float num2 = 1f;
				float num3 = 0.2f;
				float num4 = num + num2 + 2f * num3;
				this.centerOfMass = Vector3.zero;
				this.centerOfMass += spine.pelvis.solverPosition * num;
				this.centerOfMass += spine.head.solverPosition * num2;
				this.centerOfMass += leftArm.position * num3;
				this.centerOfMass += rightArm.position * num3;
				this.centerOfMass /= num4;
				this.centerOfMass += rootBone.solverRotation * this.offset;
				this.comVelocity = ((Time.deltaTime > 0f) ? ((this.centerOfMass - this.lastComPosition) / Time.deltaTime) : Vector3.zero);
				this.lastComPosition = this.centerOfMass;
				this.comVelocity = Vector3.ClampMagnitude(this.comVelocity, this.maxVelocity) * this.velocityFactor;
				Vector3 vector5 = this.centerOfMass + this.comVelocity;
				Vector3 vector6 = V3Tools.PointToPlane(spine.pelvis.solverPosition, rootBone.solverPosition, vector);
				Vector3 vector7 = V3Tools.PointToPlane(vector5, rootBone.solverPosition, vector);
				Vector3 vector8 = Vector3.Lerp(this.footsteps[0].position, this.footsteps[1].position, 0.5f);
				float num5 = Vector3.Angle(vector5 - vector8, rootBone.solverRotation * Vector3.up) * this.comAngleMlp;
				for (int i = 0; i < this.footsteps.Length; i++)
				{
					this.footsteps[i].isSupportLeg = supportLegIndex == i;
				}
				for (int j = 0; j < this.footsteps.Length; j++)
				{
					if (this.footsteps[j].isStepping)
					{
						Vector3 vector9 = vector7 + rootBone.solverRotation * this.footsteps[j].characterSpaceOffset;
						if (!this.StepBlocked(this.footsteps[j].stepFrom, vector9, rootBone.solverPosition))
						{
							this.footsteps[j].UpdateStepping(vector9, quaternion, 10f);
						}
					}
					else
					{
						this.footsteps[j].UpdateStanding(quaternion, this.relaxLegTwistMinAngle, this.relaxLegTwistSpeed);
					}
				}
				if (this.CanStep())
				{
					int num6 = -1;
					float num7 = float.NegativeInfinity;
					for (int k = 0; k < this.footsteps.Length; k++)
					{
						if (!this.footsteps[k].isStepping)
						{
							Vector3 vector10 = vector7 + rootBone.solverRotation * this.footsteps[k].characterSpaceOffset;
							float num8 = ((k == 0) ? leftLeg.mag : rightLeg.mag);
							Vector3 vector11 = ((k == 0) ? vector2 : vector3);
							float num9 = Vector3.Distance(this.footsteps[k].position, vector11);
							bool flag = false;
							if (num9 >= num8 * this.maxLegStretch)
							{
								vector10 = vector6 + rootBone.solverRotation * this.footsteps[k].characterSpaceOffset;
								flag = true;
							}
							bool flag2 = false;
							for (int l = 0; l < this.footsteps.Length; l++)
							{
								if (l != k && !flag)
								{
									if (Vector3.Distance(this.footsteps[k].position, this.footsteps[l].position) >= 0.25f || (this.footsteps[k].position - vector10).sqrMagnitude >= (this.footsteps[l].position - vector10).sqrMagnitude)
									{
										flag2 = IKSolverVR.Locomotion.GetLineSphereCollision(this.footsteps[k].position, vector10, this.footsteps[l].position, 0.25f);
									}
									if (flag2)
									{
										break;
									}
								}
							}
							float num10 = Quaternion.Angle(quaternion, this.footsteps[k].stepToRootRot);
							if (!flag2 || num10 > this.angleThreshold)
							{
								float num11 = Vector3.Distance(this.footsteps[k].position, vector10);
								float num12 = Mathf.Lerp(this.stepThreshold, this.stepThreshold * 0.1f, num5 * 0.015f);
								if (flag)
								{
									num12 *= 0.5f;
								}
								if (k == 0)
								{
									num12 *= 0.9f;
								}
								if (!this.StepBlocked(this.footsteps[k].position, vector10, rootBone.solverPosition) && (num11 > num12 || num10 > this.angleThreshold))
								{
									float num13 = 0f;
									num13 -= num11;
									if (num13 > num7)
									{
										num6 = k;
										num7 = num13;
									}
								}
							}
						}
					}
					if (num6 != -1)
					{
						Vector3 vector12 = vector7 + rootBone.solverRotation * this.footsteps[num6].characterSpaceOffset;
						this.footsteps[num6].stepSpeed = global::UnityEngine.Random.Range(this.stepSpeed, this.stepSpeed * 1.5f);
						this.footsteps[num6].StepTo(vector12, quaternion, this.stepThreshold);
					}
				}
				this.footsteps[0].Update(this.stepInterpolation, this.onLeftFootstep);
				this.footsteps[1].Update(this.stepInterpolation, this.onRightFootstep);
				leftFootPosition = this.footsteps[0].position;
				rightFootPosition = this.footsteps[1].position;
				leftFootPosition = V3Tools.PointToPlane(leftFootPosition, leftLeg.lastBone.readPosition, vector);
				rightFootPosition = V3Tools.PointToPlane(rightFootPosition, rightLeg.lastBone.readPosition, vector);
				leftFootOffset = this.stepHeight.Evaluate(this.footsteps[0].stepProgress);
				rightFootOffset = this.stepHeight.Evaluate(this.footsteps[1].stepProgress);
				leftHeelOffset = this.heelHeight.Evaluate(this.footsteps[0].stepProgress);
				rightHeelOffset = this.heelHeight.Evaluate(this.footsteps[1].stepProgress);
				leftFootRotation = this.footsteps[0].rotation;
				rightFootRotation = this.footsteps[1].rotation;
			}

			// Token: 0x170000B7 RID: 183
			// (get) Token: 0x0600125D RID: 4701 RVA: 0x00035895 File Offset: 0x00033A95
			public Vector3 leftFootstepPosition
			{
				get
				{
					return this.footsteps[0].position;
				}
			}

			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x0600125E RID: 4702 RVA: 0x000358A4 File Offset: 0x00033AA4
			public Vector3 rightFootstepPosition
			{
				get
				{
					return this.footsteps[1].position;
				}
			}

			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x0600125F RID: 4703 RVA: 0x000358B3 File Offset: 0x00033AB3
			public Quaternion leftFootstepRotation
			{
				get
				{
					return this.footsteps[0].rotation;
				}
			}

			// Token: 0x170000BA RID: 186
			// (get) Token: 0x06001260 RID: 4704 RVA: 0x000358C2 File Offset: 0x00033AC2
			public Quaternion rightFootstepRotation
			{
				get
				{
					return this.footsteps[1].rotation;
				}
			}

			// Token: 0x06001261 RID: 4705 RVA: 0x000358D4 File Offset: 0x00033AD4
			private bool StepBlocked(Vector3 fromPosition, Vector3 toPosition, Vector3 rootPosition)
			{
				if (this.blockingLayers == -1 || !this.blockingEnabled)
				{
					return false;
				}
				Vector3 vector = fromPosition;
				vector.y = rootPosition.y + this.raycastHeight + this.raycastRadius;
				Vector3 vector2 = toPosition - vector;
				vector2.y = 0f;
				RaycastHit raycastHit;
				if (this.raycastRadius <= 0f)
				{
					return Physics.Raycast(vector, vector2, out raycastHit, vector2.magnitude, this.blockingLayers);
				}
				return Physics.SphereCast(vector, this.raycastRadius, vector2, out raycastHit, vector2.magnitude, this.blockingLayers);
			}

			// Token: 0x06001262 RID: 4706 RVA: 0x00035974 File Offset: 0x00033B74
			private bool CanStep()
			{
				foreach (IKSolverVR.Footstep footstep in this.footsteps)
				{
					if (footstep.isStepping && footstep.stepProgress < 0.8f)
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x06001263 RID: 4707 RVA: 0x000359B4 File Offset: 0x00033BB4
			private static bool GetLineSphereCollision(Vector3 lineStart, Vector3 lineEnd, Vector3 sphereCenter, float sphereRadius)
			{
				Vector3 vector = lineEnd - lineStart;
				Vector3 vector2 = sphereCenter - lineStart;
				float num = vector2.magnitude - sphereRadius;
				if (num > vector.magnitude)
				{
					return false;
				}
				Vector3 vector3 = Quaternion.Inverse(Quaternion.LookRotation(vector, vector2)) * vector2;
				if (vector3.z < 0f)
				{
					return num < 0f;
				}
				return vector3.y - sphereRadius < 0f;
			}

			// Token: 0x04000C69 RID: 3177
			[Tooltip("Used for blending in/out of procedural locomotion.")]
			[Range(0f, 1f)]
			public float weight = 1f;

			// Token: 0x04000C6A RID: 3178
			[Tooltip("Tries to maintain this distance between the legs.")]
			public float footDistance = 0.3f;

			// Token: 0x04000C6B RID: 3179
			[Tooltip("Makes a step only if step target position is at least this far from the current footstep or the foot does not reach the current footstep anymore or footstep angle is past the 'Angle Threshold'.")]
			public float stepThreshold = 0.4f;

			// Token: 0x04000C6C RID: 3180
			[Tooltip("Makes a step only if step target position is at least 'Step Threshold' far from the current footstep or the foot does not reach the current footstep anymore or footstep angle is past this value.")]
			public float angleThreshold = 60f;

			// Token: 0x04000C6D RID: 3181
			[Tooltip("Multiplies angle of the center of mass - center of pressure vector. Larger value makes the character step sooner if losing balance.")]
			public float comAngleMlp = 1f;

			// Token: 0x04000C6E RID: 3182
			[Tooltip("Maximum magnitude of head/hand target velocity used in prediction.")]
			public float maxVelocity = 0.4f;

			// Token: 0x04000C6F RID: 3183
			[Tooltip("The amount of head/hand target velocity prediction.")]
			public float velocityFactor = 0.4f;

			// Token: 0x04000C70 RID: 3184
			[Tooltip("How much can a leg be extended before it is forced to step to another position? 1 means fully stretched.")]
			[Range(0.9f, 1f)]
			public float maxLegStretch = 1f;

			// Token: 0x04000C71 RID: 3185
			[Tooltip("The speed of lerping the root of the character towards the horizontal mid-point of the footsteps.")]
			public float rootSpeed = 20f;

			// Token: 0x04000C72 RID: 3186
			[Tooltip("The speed of moving a foot to the next position.")]
			public float stepSpeed = 3f;

			// Token: 0x04000C73 RID: 3187
			[Tooltip("The height of the foot by normalized step progress (0 - 1).")]
			public AnimationCurve stepHeight;

			// Token: 0x04000C74 RID: 3188
			[Tooltip("The height offset of the heel by normalized step progress (0 - 1).")]
			public AnimationCurve heelHeight;

			// Token: 0x04000C75 RID: 3189
			[Tooltip("Rotates the foot while the leg is not stepping to relax the twist rotation of the leg if ideal rotation is past this angle.")]
			[Range(0f, 180f)]
			public float relaxLegTwistMinAngle = 20f;

			// Token: 0x04000C76 RID: 3190
			[Tooltip("The speed of rotating the foot while the leg is not stepping to relax the twist rotation of the leg.")]
			public float relaxLegTwistSpeed = 400f;

			// Token: 0x04000C77 RID: 3191
			[Tooltip("Interpolation mode of the step.")]
			public InterpolationMode stepInterpolation = InterpolationMode.InOutSine;

			// Token: 0x04000C78 RID: 3192
			[Tooltip("Offset for the approximated center of mass.")]
			public Vector3 offset;

			// Token: 0x04000C79 RID: 3193
			[HideInInspector]
			public bool blockingEnabled;

			// Token: 0x04000C7A RID: 3194
			[HideInInspector]
			public LayerMask blockingLayers;

			// Token: 0x04000C7B RID: 3195
			[HideInInspector]
			public float raycastRadius = 0.2f;

			// Token: 0x04000C7C RID: 3196
			[HideInInspector]
			public float raycastHeight = 0.2f;

			// Token: 0x04000C7D RID: 3197
			[Tooltip("Called when the left foot has finished a step.")]
			public UnityEvent onLeftFootstep = new UnityEvent();

			// Token: 0x04000C7E RID: 3198
			[Tooltip("Called when the right foot has finished a step")]
			public UnityEvent onRightFootstep = new UnityEvent();

			// Token: 0x04000C80 RID: 3200
			private IKSolverVR.Footstep[] footsteps = new IKSolverVR.Footstep[0];

			// Token: 0x04000C81 RID: 3201
			private Vector3 lastComPosition;

			// Token: 0x04000C82 RID: 3202
			private Vector3 comVelocity;

			// Token: 0x04000C83 RID: 3203
			private int leftFootIndex;

			// Token: 0x04000C84 RID: 3204
			private int rightFootIndex;
		}

		// Token: 0x02000281 RID: 641
		[Serializable]
		public class Spine : IKSolverVR.BodyPart
		{
			// Token: 0x170000BB RID: 187
			// (get) Token: 0x06001265 RID: 4709 RVA: 0x00035AF6 File Offset: 0x00033CF6
			public IKSolverVR.VirtualBone pelvis
			{
				get
				{
					return this.bones[this.pelvisIndex];
				}
			}

			// Token: 0x170000BC RID: 188
			// (get) Token: 0x06001266 RID: 4710 RVA: 0x00035B05 File Offset: 0x00033D05
			public IKSolverVR.VirtualBone firstSpineBone
			{
				get
				{
					return this.bones[this.spineIndex];
				}
			}

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x06001267 RID: 4711 RVA: 0x00035B14 File Offset: 0x00033D14
			public IKSolverVR.VirtualBone chest
			{
				get
				{
					if (this.hasChest)
					{
						return this.bones[this.chestIndex];
					}
					return this.bones[this.spineIndex];
				}
			}

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x06001268 RID: 4712 RVA: 0x00035B39 File Offset: 0x00033D39
			private IKSolverVR.VirtualBone neck
			{
				get
				{
					return this.bones[this.neckIndex];
				}
			}

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x06001269 RID: 4713 RVA: 0x00035B48 File Offset: 0x00033D48
			public IKSolverVR.VirtualBone head
			{
				get
				{
					return this.bones[this.headIndex];
				}
			}

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x0600126A RID: 4714 RVA: 0x00035B57 File Offset: 0x00033D57
			// (set) Token: 0x0600126B RID: 4715 RVA: 0x00035B5F File Offset: 0x00033D5F
			public Quaternion anchorRotation { get; private set; }

			// Token: 0x170000C1 RID: 193
			// (get) Token: 0x0600126C RID: 4716 RVA: 0x00035B68 File Offset: 0x00033D68
			// (set) Token: 0x0600126D RID: 4717 RVA: 0x00035B70 File Offset: 0x00033D70
			public Quaternion anchorRelativeToHead { get; private set; }

			// Token: 0x0600126E RID: 4718 RVA: 0x00035B7C File Offset: 0x00033D7C
			protected override void OnRead(Vector3[] positions, Quaternion[] rotations, bool hasChest, bool hasNeck, bool hasShoulders, bool hasToes, bool hasLegs, int rootIndex, int index)
			{
				Vector3 vector = positions[index];
				Quaternion quaternion = rotations[index];
				Vector3 vector2 = positions[index + 1];
				Quaternion quaternion2 = rotations[index + 1];
				Vector3 vector3 = positions[index + 2];
				Quaternion quaternion3 = rotations[index + 2];
				Vector3 vector4 = positions[index + 3];
				Quaternion quaternion4 = rotations[index + 3];
				Vector3 vector5 = positions[index + 4];
				Quaternion quaternion5 = rotations[index + 4];
				this.hasLegs = hasLegs;
				if (!hasChest)
				{
					vector3 = vector2;
					quaternion3 = quaternion2;
				}
				if (!this.initiated)
				{
					this.hasChest = hasChest;
					this.hasNeck = hasNeck;
					this.headHeight = V3Tools.ExtractVertical(vector5 - positions[0], rotations[0] * Vector3.up, 1f).magnitude;
					int num = 3;
					if (hasChest)
					{
						num++;
					}
					if (hasNeck)
					{
						num++;
					}
					this.bones = new IKSolverVR.VirtualBone[num];
					this.chestIndex = (hasChest ? 2 : 1);
					this.neckIndex = 1;
					if (hasChest)
					{
						this.neckIndex++;
					}
					if (hasNeck)
					{
						this.neckIndex++;
					}
					this.headIndex = 2;
					if (hasChest)
					{
						this.headIndex++;
					}
					if (hasNeck)
					{
						this.headIndex++;
					}
					this.bones[0] = new IKSolverVR.VirtualBone(vector, quaternion);
					this.bones[1] = new IKSolverVR.VirtualBone(vector2, quaternion2);
					if (hasChest)
					{
						this.bones[this.chestIndex] = new IKSolverVR.VirtualBone(vector3, quaternion3);
					}
					if (hasNeck)
					{
						this.bones[this.neckIndex] = new IKSolverVR.VirtualBone(vector4, quaternion4);
					}
					this.bones[this.headIndex] = new IKSolverVR.VirtualBone(vector5, quaternion5);
					this.pelvisRotationOffset = Quaternion.identity;
					this.chestRotationOffset = Quaternion.identity;
					this.headRotationOffset = Quaternion.identity;
					this.anchorRelativeToHead = Quaternion.Inverse(quaternion5) * rotations[0];
					this.anchorRelativeToPelvis = Quaternion.Inverse(quaternion) * rotations[0];
					this.faceDirection = rotations[0] * Vector3.forward;
					this.IKPositionHead = vector5;
					this.IKRotationHead = quaternion5;
					this.IKPositionPelvis = vector;
					this.IKRotationPelvis = quaternion;
					this.goalPositionChest = vector3 + rotations[0] * Vector3.forward;
				}
				this.pelvisRelativeRotation = Quaternion.Inverse(quaternion5) * quaternion;
				this.chestRelativeRotation = Quaternion.Inverse(quaternion5) * quaternion3;
				this.chestForward = Quaternion.Inverse(quaternion3) * (rotations[0] * Vector3.forward);
				this.bones[0].Read(vector, quaternion);
				this.bones[1].Read(vector2, quaternion2);
				if (hasChest)
				{
					this.bones[this.chestIndex].Read(vector3, quaternion3);
				}
				if (hasNeck)
				{
					this.bones[this.neckIndex].Read(vector4, quaternion4);
				}
				this.bones[this.headIndex].Read(vector5, quaternion5);
				float num2 = Vector3.Distance(vector, vector5);
				this.sizeMlp = num2 / 0.7f;
			}

			// Token: 0x0600126F RID: 4719 RVA: 0x00035EB8 File Offset: 0x000340B8
			public override void PreSolve()
			{
				if (this.headTarget != null)
				{
					this.IKPositionHead = this.headTarget.position;
					this.IKRotationHead = this.headTarget.rotation;
				}
				if (this.chestGoal != null)
				{
					this.goalPositionChest = this.chestGoal.position;
				}
				if (this.pelvisTarget != null)
				{
					this.IKPositionPelvis = this.pelvisTarget.position;
					this.IKRotationPelvis = this.pelvisTarget.rotation;
				}
				this.headPosition = V3Tools.Lerp(this.head.solverPosition, this.IKPositionHead, this.positionWeight);
				this.headRotation = QuaTools.Lerp(this.head.solverRotation, this.IKRotationHead, this.rotationWeight);
				this.pelvisRotation = QuaTools.Lerp(this.pelvis.solverRotation, this.IKRotationPelvis, this.rotationWeight);
			}

			// Token: 0x06001270 RID: 4720 RVA: 0x00035FAC File Offset: 0x000341AC
			public override void ApplyOffsets()
			{
				this.headPosition += this.headPositionOffset;
				Vector3 vector = this.rootRotation * Vector3.up;
				if (vector == Vector3.up)
				{
					this.headPosition.y = Math.Max(this.rootPosition.y + this.minHeadHeight, this.headPosition.y);
				}
				else
				{
					Vector3 vector2 = this.headPosition - this.rootPosition;
					Vector3 vector3 = V3Tools.ExtractHorizontal(vector2, vector, 1f);
					Vector3 vector4 = vector2 - vector3;
					if (Vector3.Dot(vector4, vector) > 0f)
					{
						if (vector4.magnitude < this.minHeadHeight)
						{
							vector4 = vector4.normalized * this.minHeadHeight;
						}
					}
					else
					{
						vector4 = -vector4.normalized * this.minHeadHeight;
					}
					this.headPosition = this.rootPosition + vector3 + vector4;
				}
				this.headRotation = this.headRotationOffset * this.headRotation;
				this.headDeltaPosition = this.headPosition - this.head.solverPosition;
				this.pelvisDeltaRotation = QuaTools.FromToRotation(this.pelvis.solverRotation, this.headRotation * this.pelvisRelativeRotation);
				if (this.pelvisRotationWeight <= 0f)
				{
					this.anchorRotation = this.headRotation * this.anchorRelativeToHead;
					return;
				}
				if (this.pelvisRotationWeight > 0f && this.pelvisRotationWeight < 1f)
				{
					this.anchorRotation = Quaternion.Lerp(this.headRotation * this.anchorRelativeToHead, this.pelvisRotation * this.anchorRelativeToPelvis, this.pelvisRotationWeight);
					return;
				}
				if (this.pelvisRotationWeight >= 1f)
				{
					this.anchorRotation = this.pelvisRotation * this.anchorRelativeToPelvis;
				}
			}

			// Token: 0x06001271 RID: 4721 RVA: 0x00036198 File Offset: 0x00034398
			private void CalculateChestTargetRotation(IKSolverVR.VirtualBone rootBone, IKSolverVR.Arm[] arms)
			{
				this.chestTargetRotation = this.headRotation * this.chestRelativeRotation;
				this.AdjustChestByHands(ref this.chestTargetRotation, arms);
				this.faceDirection = Vector3.Cross(this.anchorRotation * Vector3.right, rootBone.readRotation * Vector3.up) + this.anchorRotation * Vector3.forward;
			}

			// Token: 0x06001272 RID: 4722 RVA: 0x0003620C File Offset: 0x0003440C
			public void Solve(IKSolverVR.VirtualBone rootBone, IKSolverVR.Leg[] legs, IKSolverVR.Arm[] arms)
			{
				this.CalculateChestTargetRotation(rootBone, arms);
				if (this.maxRootAngle < 180f)
				{
					Vector3 vector = this.faceDirection;
					if (this.rootHeadingOffset != 0f)
					{
						vector = Quaternion.AngleAxis(this.rootHeadingOffset, Vector3.up) * vector;
					}
					Vector3 vector2 = Quaternion.Inverse(rootBone.solverRotation) * vector;
					float num = Mathf.Atan2(vector2.x, vector2.z) * 57.29578f;
					float num2 = 0f;
					float num3 = this.maxRootAngle;
					if (num > num3)
					{
						num2 = num - num3;
					}
					if (num < -num3)
					{
						num2 = num + num3;
					}
					rootBone.solverRotation = Quaternion.AngleAxis(num2, rootBone.readRotation * Vector3.up) * rootBone.solverRotation;
				}
				Vector3 solverPosition = this.pelvis.solverPosition;
				Vector3 vector3 = rootBone.solverRotation * Vector3.up;
				this.TranslatePelvis(legs, this.headDeltaPosition, this.pelvisDeltaRotation);
				this.FABRIKPass(solverPosition, vector3, this.positionWeight);
				this.Bend(this.bones, this.pelvisIndex, this.chestIndex, this.chestTargetRotation, this.chestRotationOffset, this.chestClampWeight, false, this.neckStiffness * this.rotationWeight);
				if (this.LOD < 1 && this.chestGoalWeight > 0f)
				{
					Quaternion quaternion = Quaternion.FromToRotation(this.bones[this.chestIndex].solverRotation * this.chestForward, this.goalPositionChest - this.bones[this.chestIndex].solverPosition) * this.bones[this.chestIndex].solverRotation;
					this.Bend(this.bones, this.pelvisIndex, this.chestIndex, quaternion, this.chestRotationOffset, this.chestClampWeight, false, this.chestGoalWeight * this.rotationWeight);
				}
				this.InverseTranslateToHead(legs, false, false, Vector3.zero, this.positionWeight);
				if (this.LOD < 1)
				{
					this.FABRIKPass(solverPosition, vector3, this.positionWeight);
				}
				this.Bend(this.bones, this.neckIndex, this.headIndex, this.headRotation, this.headClampWeight, true, this.rotationWeight);
				this.SolvePelvis();
			}

			// Token: 0x06001273 RID: 4723 RVA: 0x00036454 File Offset: 0x00034654
			private void FABRIKPass(Vector3 animatedPelvisPos, Vector3 rootUp, float weight)
			{
				Vector3 vector = Vector3.Lerp(this.pelvis.solverPosition, animatedPelvisPos, this.maintainPelvisPosition) + this.pelvisPositionOffset;
				Vector3 vector2 = this.headPosition - this.chestPositionOffset;
				Vector3 zero = Vector3.zero;
				float num = Vector3.Distance(this.bones[0].solverPosition, this.bones[this.bones.Length - 1].solverPosition);
				IKSolverVR.VirtualBone.SolveFABRIK(this.bones, vector, vector2, weight, 1f, 1, num, zero);
			}

			// Token: 0x06001274 RID: 4724 RVA: 0x000364DC File Offset: 0x000346DC
			private void SolvePelvis()
			{
				if (this.pelvisPositionWeight > 0f)
				{
					Quaternion solverRotation = this.head.solverRotation;
					Vector3 vector = (this.IKPositionPelvis + this.pelvisPositionOffset - this.pelvis.solverPosition) * this.pelvisPositionWeight;
					IKSolverVR.VirtualBone[] bones = this.bones;
					for (int i = 0; i < bones.Length; i++)
					{
						bones[i].solverPosition += vector;
					}
					Vector3 vector2 = this.anchorRotation * Vector3.right;
					if (this.hasChest && this.hasNeck)
					{
						IKSolverVR.VirtualBone.SolveTrigonometric(this.bones, this.pelvisIndex, this.spineIndex, this.headIndex, this.headPosition, vector2, this.pelvisPositionWeight * 0.6f);
						IKSolverVR.VirtualBone.SolveTrigonometric(this.bones, this.pelvisIndex, this.chestIndex, this.headIndex, this.headPosition, vector2, this.pelvisPositionWeight * 0.6f);
						IKSolverVR.VirtualBone.SolveTrigonometric(this.bones, this.pelvisIndex, this.neckIndex, this.headIndex, this.headPosition, vector2, this.pelvisPositionWeight * 1f);
					}
					else if (this.hasChest && !this.hasNeck)
					{
						IKSolverVR.VirtualBone.SolveTrigonometric(this.bones, this.pelvisIndex, this.spineIndex, this.headIndex, this.headPosition, vector2, this.pelvisPositionWeight * 0.75f);
						IKSolverVR.VirtualBone.SolveTrigonometric(this.bones, this.pelvisIndex, this.chestIndex, this.headIndex, this.headPosition, vector2, this.pelvisPositionWeight * 1f);
					}
					else if (!this.hasChest && this.hasNeck)
					{
						IKSolverVR.VirtualBone.SolveTrigonometric(this.bones, this.pelvisIndex, this.spineIndex, this.headIndex, this.headPosition, vector2, this.pelvisPositionWeight * 0.75f);
						IKSolverVR.VirtualBone.SolveTrigonometric(this.bones, this.pelvisIndex, this.neckIndex, this.headIndex, this.headPosition, vector2, this.pelvisPositionWeight * 1f);
					}
					else if (!this.hasNeck && !this.hasChest)
					{
						IKSolverVR.VirtualBone.SolveTrigonometric(this.bones, this.pelvisIndex, this.spineIndex, this.headIndex, this.headPosition, vector2, this.pelvisPositionWeight);
					}
					this.head.solverRotation = solverRotation;
				}
			}

			// Token: 0x06001275 RID: 4725 RVA: 0x0003674C File Offset: 0x0003494C
			public override void Write(ref Vector3[] solvedPositions, ref Quaternion[] solvedRotations)
			{
				solvedPositions[this.index] = this.bones[0].solverPosition;
				solvedRotations[this.index] = this.bones[0].solverRotation;
				solvedRotations[this.index + 1] = this.bones[1].solverRotation;
				if (this.hasChest)
				{
					solvedRotations[this.index + 2] = this.bones[this.chestIndex].solverRotation;
				}
				if (this.hasNeck)
				{
					solvedRotations[this.index + 3] = this.bones[this.neckIndex].solverRotation;
				}
				solvedRotations[this.index + 4] = this.bones[this.headIndex].solverRotation;
			}

			// Token: 0x06001276 RID: 4726 RVA: 0x0003681C File Offset: 0x00034A1C
			public override void ResetOffsets()
			{
				this.pelvisPositionOffset = Vector3.zero;
				this.chestPositionOffset = Vector3.zero;
				this.headPositionOffset = this.locomotionHeadPositionOffset;
				this.pelvisRotationOffset = Quaternion.identity;
				this.chestRotationOffset = Quaternion.identity;
				this.headRotationOffset = Quaternion.identity;
			}

			// Token: 0x06001277 RID: 4727 RVA: 0x0003686C File Offset: 0x00034A6C
			private void AdjustChestByHands(ref Quaternion chestTargetRotation, IKSolverVR.Arm[] arms)
			{
				if (this.LOD > 0)
				{
					return;
				}
				Quaternion quaternion = Quaternion.Inverse(this.anchorRotation);
				Vector3 vector = quaternion * (arms[0].position - this.headPosition) / this.sizeMlp;
				Vector3 vector2 = quaternion * (arms[1].position - this.headPosition) / this.sizeMlp;
				Vector3 forward = Vector3.forward;
				forward.x += vector.x * Mathf.Abs(vector.x);
				forward.x += vector.z * Mathf.Abs(vector.z);
				forward.x += vector2.x * Mathf.Abs(vector2.x);
				forward.x -= vector2.z * Mathf.Abs(vector2.z);
				forward.x *= 5f * this.rotateChestByHands;
				Quaternion quaternion2 = Quaternion.AngleAxis(Mathf.Atan2(forward.x, forward.z) * 57.29578f, this.rootRotation * Vector3.up);
				chestTargetRotation = quaternion2 * chestTargetRotation;
				Vector3 up = Vector3.up;
				up.x += vector.y;
				up.x -= vector2.y;
				up.x *= 0.5f * this.rotateChestByHands;
				quaternion2 = Quaternion.AngleAxis(Mathf.Atan2(up.x, up.y) * 57.29578f, this.rootRotation * Vector3.back);
				chestTargetRotation = quaternion2 * chestTargetRotation;
			}

			// Token: 0x06001278 RID: 4728 RVA: 0x00036A28 File Offset: 0x00034C28
			public void InverseTranslateToHead(IKSolverVR.Leg[] legs, bool limited, bool useCurrentLegMag, Vector3 offset, float w)
			{
				Vector3 vector = (this.headPosition + offset - this.head.solverPosition) * w;
				Vector3 vector2 = this.pelvis.solverPosition + vector;
				base.MovePosition(limited ? this.LimitPelvisPosition(legs, vector2, useCurrentLegMag, 2) : vector2);
			}

			// Token: 0x06001279 RID: 4729 RVA: 0x00036A84 File Offset: 0x00034C84
			private void TranslatePelvis(IKSolverVR.Leg[] legs, Vector3 deltaPosition, Quaternion deltaRotation)
			{
				Vector3 solverPosition = this.head.solverPosition;
				deltaRotation = QuaTools.ClampRotation(deltaRotation, this.chestClampWeight, 2);
				Quaternion quaternion = Quaternion.Slerp(Quaternion.identity, deltaRotation, this.bodyRotStiffness * this.rotationWeight);
				quaternion = Quaternion.Slerp(quaternion, QuaTools.FromToRotation(this.pelvis.solverRotation, this.IKRotationPelvis), this.pelvisRotationWeight);
				IKSolverVR.VirtualBone.RotateAroundPoint(this.bones, 0, this.pelvis.solverPosition, this.pelvisRotationOffset * quaternion);
				deltaPosition -= this.head.solverPosition - solverPosition;
				Vector3 vector = this.rootRotation * Vector3.forward;
				float num = V3Tools.ExtractVertical(deltaPosition, this.rootRotation * Vector3.up, 1f).magnitude * -this.moveBodyBackWhenCrouching * this.headHeight;
				deltaPosition += vector * num;
				base.MovePosition(this.LimitPelvisPosition(legs, this.pelvis.solverPosition + deltaPosition * this.bodyPosStiffness * this.positionWeight, false, 2));
			}

			// Token: 0x0600127A RID: 4730 RVA: 0x00036BB0 File Offset: 0x00034DB0
			private Vector3 LimitPelvisPosition(IKSolverVR.Leg[] legs, Vector3 pelvisPosition, bool useCurrentLegMag, int it = 2)
			{
				if (!this.hasLegs)
				{
					return pelvisPosition;
				}
				if (useCurrentLegMag)
				{
					foreach (IKSolverVR.Leg leg in legs)
					{
						leg.currentMag = Vector3.Distance(leg.thigh.solverPosition, leg.lastBone.solverPosition);
					}
				}
				for (int j = 0; j < it; j++)
				{
					foreach (IKSolverVR.Leg leg2 in legs)
					{
						Vector3 vector = pelvisPosition - this.pelvis.solverPosition;
						Vector3 vector2 = leg2.thigh.solverPosition + vector;
						Vector3 vector3 = vector2 - leg2.position;
						float num = (useCurrentLegMag ? leg2.currentMag : leg2.mag);
						Vector3 vector4 = leg2.position + Vector3.ClampMagnitude(vector3, num);
						pelvisPosition += vector4 - vector2;
					}
				}
				return pelvisPosition;
			}

			// Token: 0x0600127B RID: 4731 RVA: 0x00036CA0 File Offset: 0x00034EA0
			private void Bend(IKSolverVR.VirtualBone[] bones, int firstIndex, int lastIndex, Quaternion targetRotation, float clampWeight, bool uniformWeight, float w)
			{
				if (w <= 0f)
				{
					return;
				}
				if (bones.Length == 0)
				{
					return;
				}
				int num = lastIndex + 1 - firstIndex;
				if (num < 1)
				{
					return;
				}
				Quaternion quaternion = QuaTools.FromToRotation(bones[lastIndex].solverRotation, targetRotation);
				quaternion = QuaTools.ClampRotation(quaternion, clampWeight, 2);
				float num2 = (uniformWeight ? (1f / (float)num) : 0f);
				for (int i = firstIndex; i < lastIndex + 1; i++)
				{
					if (!uniformWeight)
					{
						num2 = Mathf.Clamp((float)((i - firstIndex + 1) / num), 0f, 1f);
					}
					IKSolverVR.VirtualBone.RotateAroundPoint(bones, i, bones[i].solverPosition, Quaternion.Slerp(Quaternion.identity, quaternion, num2 * w));
				}
			}

			// Token: 0x0600127C RID: 4732 RVA: 0x00036D40 File Offset: 0x00034F40
			private void Bend(IKSolverVR.VirtualBone[] bones, int firstIndex, int lastIndex, Quaternion targetRotation, Quaternion rotationOffset, float clampWeight, bool uniformWeight, float w)
			{
				if (w <= 0f)
				{
					return;
				}
				if (bones.Length == 0)
				{
					return;
				}
				int num = lastIndex + 1 - firstIndex;
				if (num < 1)
				{
					return;
				}
				Quaternion quaternion = QuaTools.FromToRotation(bones[lastIndex].solverRotation, targetRotation);
				quaternion = QuaTools.ClampRotation(quaternion, clampWeight, 2);
				float num2 = (uniformWeight ? (1f / (float)num) : 0f);
				for (int i = firstIndex; i < lastIndex + 1; i++)
				{
					if (!uniformWeight)
					{
						if (num == 1)
						{
							num2 = 1f;
						}
						else if (num == 2)
						{
							num2 = ((i == 0) ? 0.2f : 0.8f);
						}
						else if (num == 3)
						{
							if (i == 0)
							{
								num2 = 0.15f;
							}
							else if (i == 1)
							{
								num2 = 0.4f;
							}
							else
							{
								num2 = 0.45f;
							}
						}
						else if (num > 3)
						{
							num2 = 1f / (float)num;
						}
					}
					IKSolverVR.VirtualBone.RotateAroundPoint(bones, i, bones[i].solverPosition, Quaternion.Slerp(Quaternion.Slerp(Quaternion.identity, rotationOffset, num2), quaternion, num2 * w));
				}
			}

			// Token: 0x04000C85 RID: 3205
			[Tooltip("The head target. This should not be the camera Transform itself, but a child GameObject parented to it so you could adjust it's position/rotation  to match the orientation of the head bone. The best practice for setup would be to move the camera to the avatar's eyes, duplicate the avatar's head bone and parent it to the camera. Then assign the duplicate to this slot.")]
			public Transform headTarget;

			// Token: 0x04000C86 RID: 3206
			[Tooltip("The pelvis target (optional), useful for seated rigs or if you had an additional tracker on the backpack or belt are. The best practice for setup would be to duplicate the avatar's pelvis bone and parenting it to the pelvis tracker. Then assign the duplicate to this slot.")]
			public Transform pelvisTarget;

			// Token: 0x04000C87 RID: 3207
			[Tooltip("Positional weight of the head target. Note that if you have nulled the headTarget, the head will still be pulled to the last position of the headTarget until you set this value to 0.")]
			[Range(0f, 1f)]
			public float positionWeight = 1f;

			// Token: 0x04000C88 RID: 3208
			[Tooltip("Rotational weight of the head target. Note that if you have nulled the headTarget, the head will still be rotated to the last rotation of the headTarget until you set this value to 0.")]
			[Range(0f, 1f)]
			public float rotationWeight = 1f;

			// Token: 0x04000C89 RID: 3209
			[Tooltip("Positional weight of the pelvis target. Note that if you have nulled the pelvisTarget, the pelvis will still be pulled to the last position of the pelvisTarget until you set this value to 0.")]
			[Range(0f, 1f)]
			public float pelvisPositionWeight;

			// Token: 0x04000C8A RID: 3210
			[Tooltip("Rotational weight of the pelvis target. Note that if you have nulled the pelvisTarget, the pelvis will still be rotated to the last rotation of the pelvisTarget until you set this value to 0.")]
			[Range(0f, 1f)]
			public float pelvisRotationWeight;

			// Token: 0x04000C8B RID: 3211
			[Tooltip("If 'Chest Goal Weight' is greater than 0, the chest will be turned towards this Transform.")]
			public Transform chestGoal;

			// Token: 0x04000C8C RID: 3212
			[Tooltip("Weight of turning the chest towards the 'Chest Goal'.")]
			[Range(0f, 1f)]
			public float chestGoalWeight;

			// Token: 0x04000C8D RID: 3213
			[Tooltip("Minimum height of the head from the root of the character.")]
			public float minHeadHeight = 0.8f;

			// Token: 0x04000C8E RID: 3214
			[Tooltip("Determines how much the body will follow the position of the head.")]
			[Range(0f, 1f)]
			public float bodyPosStiffness = 0.55f;

			// Token: 0x04000C8F RID: 3215
			[Tooltip("Determines how much the body will follow the rotation of the head.")]
			[Range(0f, 1f)]
			public float bodyRotStiffness = 0.1f;

			// Token: 0x04000C90 RID: 3216
			[Tooltip("Determines how much the chest will rotate to the rotation of the head.")]
			[FormerlySerializedAs("chestRotationWeight")]
			[Range(0f, 1f)]
			public float neckStiffness = 0.2f;

			// Token: 0x04000C91 RID: 3217
			[Tooltip("The amount of rotation applied to the chest based on hand positions.")]
			[Range(0f, 1f)]
			public float rotateChestByHands = 1f;

			// Token: 0x04000C92 RID: 3218
			[Tooltip("Clamps chest rotation. Value of 0.5 allows 90 degrees of rotation for the chest relative to the head. Value of 0 allows 180 degrees and value of 1 means the chest will be locked relative to the head.")]
			[Range(0f, 1f)]
			public float chestClampWeight = 0.5f;

			// Token: 0x04000C93 RID: 3219
			[Tooltip("Clamps head rotation. Value of 0.5 allows 90 degrees of rotation for the head relative to the headTarget. Value of 0 allows 180 degrees and value of 1 means head rotation will be locked to the target.")]
			[Range(0f, 1f)]
			public float headClampWeight = 0.6f;

			// Token: 0x04000C94 RID: 3220
			[Tooltip("Moves the body horizontally along -character.forward axis by that value when the player is crouching.")]
			public float moveBodyBackWhenCrouching = 0.5f;

			// Token: 0x04000C95 RID: 3221
			[Tooltip("How much will the pelvis maintain it's animated position?")]
			[Range(0f, 1f)]
			public float maintainPelvisPosition = 0.2f;

			// Token: 0x04000C96 RID: 3222
			[Tooltip("Will automatically rotate the root of the character if the head target has turned past this angle.")]
			[Range(0f, 180f)]
			public float maxRootAngle = 25f;

			// Token: 0x04000C97 RID: 3223
			[Tooltip("Angular offset for root heading. Adjust this value to turn the root relative to the HMD around the vertical axis. Usefulf for fighting or shooting games where you would sometimes want the avatar to stand at an angled stance.")]
			[Range(-180f, 180f)]
			public float rootHeadingOffset;

			// Token: 0x04000C98 RID: 3224
			[HideInInspector]
			[NonSerialized]
			public Vector3 IKPositionHead;

			// Token: 0x04000C99 RID: 3225
			[HideInInspector]
			[NonSerialized]
			public Quaternion IKRotationHead = Quaternion.identity;

			// Token: 0x04000C9A RID: 3226
			[HideInInspector]
			[NonSerialized]
			public Vector3 IKPositionPelvis;

			// Token: 0x04000C9B RID: 3227
			[HideInInspector]
			[NonSerialized]
			public Quaternion IKRotationPelvis = Quaternion.identity;

			// Token: 0x04000C9C RID: 3228
			[HideInInspector]
			[NonSerialized]
			public Vector3 goalPositionChest;

			// Token: 0x04000C9D RID: 3229
			[HideInInspector]
			[NonSerialized]
			public Vector3 pelvisPositionOffset;

			// Token: 0x04000C9E RID: 3230
			[HideInInspector]
			[NonSerialized]
			public Vector3 chestPositionOffset;

			// Token: 0x04000C9F RID: 3231
			[HideInInspector]
			[NonSerialized]
			public Vector3 headPositionOffset;

			// Token: 0x04000CA0 RID: 3232
			[HideInInspector]
			[NonSerialized]
			public Quaternion pelvisRotationOffset = Quaternion.identity;

			// Token: 0x04000CA1 RID: 3233
			[HideInInspector]
			[NonSerialized]
			public Quaternion chestRotationOffset = Quaternion.identity;

			// Token: 0x04000CA2 RID: 3234
			[HideInInspector]
			[NonSerialized]
			public Quaternion headRotationOffset = Quaternion.identity;

			// Token: 0x04000CA3 RID: 3235
			[HideInInspector]
			[NonSerialized]
			public Vector3 faceDirection;

			// Token: 0x04000CA4 RID: 3236
			[HideInInspector]
			[NonSerialized]
			public Vector3 locomotionHeadPositionOffset;

			// Token: 0x04000CA5 RID: 3237
			[HideInInspector]
			[NonSerialized]
			public Vector3 headPosition;

			// Token: 0x04000CA8 RID: 3240
			private Quaternion headRotation = Quaternion.identity;

			// Token: 0x04000CA9 RID: 3241
			private Quaternion pelvisRotation = Quaternion.identity;

			// Token: 0x04000CAA RID: 3242
			private Quaternion anchorRelativeToPelvis = Quaternion.identity;

			// Token: 0x04000CAB RID: 3243
			private Quaternion pelvisRelativeRotation = Quaternion.identity;

			// Token: 0x04000CAC RID: 3244
			private Quaternion chestRelativeRotation = Quaternion.identity;

			// Token: 0x04000CAD RID: 3245
			private Vector3 headDeltaPosition;

			// Token: 0x04000CAE RID: 3246
			private Quaternion pelvisDeltaRotation = Quaternion.identity;

			// Token: 0x04000CAF RID: 3247
			private Quaternion chestTargetRotation = Quaternion.identity;

			// Token: 0x04000CB0 RID: 3248
			private int pelvisIndex;

			// Token: 0x04000CB1 RID: 3249
			private int spineIndex = 1;

			// Token: 0x04000CB2 RID: 3250
			private int chestIndex = -1;

			// Token: 0x04000CB3 RID: 3251
			private int neckIndex = -1;

			// Token: 0x04000CB4 RID: 3252
			private int headIndex = -1;

			// Token: 0x04000CB5 RID: 3253
			private float length;

			// Token: 0x04000CB6 RID: 3254
			private bool hasChest;

			// Token: 0x04000CB7 RID: 3255
			private bool hasNeck;

			// Token: 0x04000CB8 RID: 3256
			private bool hasLegs;

			// Token: 0x04000CB9 RID: 3257
			private float headHeight;

			// Token: 0x04000CBA RID: 3258
			private float sizeMlp;

			// Token: 0x04000CBB RID: 3259
			private Vector3 chestForward;
		}

		// Token: 0x02000282 RID: 642
		[Serializable]
		public enum PositionOffset
		{
			// Token: 0x04000CBD RID: 3261
			Pelvis,
			// Token: 0x04000CBE RID: 3262
			Chest,
			// Token: 0x04000CBF RID: 3263
			Head,
			// Token: 0x04000CC0 RID: 3264
			LeftHand,
			// Token: 0x04000CC1 RID: 3265
			RightHand,
			// Token: 0x04000CC2 RID: 3266
			LeftFoot,
			// Token: 0x04000CC3 RID: 3267
			RightFoot,
			// Token: 0x04000CC4 RID: 3268
			LeftHeel,
			// Token: 0x04000CC5 RID: 3269
			RightHeel
		}

		// Token: 0x02000283 RID: 643
		[Serializable]
		public enum RotationOffset
		{
			// Token: 0x04000CC7 RID: 3271
			Pelvis,
			// Token: 0x04000CC8 RID: 3272
			Chest,
			// Token: 0x04000CC9 RID: 3273
			Head
		}

		// Token: 0x02000284 RID: 644
		[Serializable]
		public class VirtualBone
		{
			// Token: 0x0600127E RID: 4734 RVA: 0x00036F5F File Offset: 0x0003515F
			public VirtualBone(Vector3 position, Quaternion rotation)
			{
				this.Read(position, rotation);
			}

			// Token: 0x0600127F RID: 4735 RVA: 0x00036F6F File Offset: 0x0003516F
			public void Read(Vector3 position, Quaternion rotation)
			{
				this.readPosition = position;
				this.readRotation = rotation;
				this.solverPosition = position;
				this.solverRotation = rotation;
			}

			// Token: 0x06001280 RID: 4736 RVA: 0x00036F90 File Offset: 0x00035190
			public static void SwingRotation(IKSolverVR.VirtualBone[] bones, int index, Vector3 swingTarget, float weight = 1f)
			{
				if (weight <= 0f)
				{
					return;
				}
				Quaternion quaternion = Quaternion.FromToRotation(bones[index].solverRotation * bones[index].axis, swingTarget - bones[index].solverPosition);
				if (weight < 1f)
				{
					quaternion = Quaternion.Lerp(Quaternion.identity, quaternion, weight);
				}
				for (int i = index; i < bones.Length; i++)
				{
					bones[i].solverRotation = quaternion * bones[i].solverRotation;
				}
			}

			// Token: 0x06001281 RID: 4737 RVA: 0x00037008 File Offset: 0x00035208
			public static float PreSolve(ref IKSolverVR.VirtualBone[] bones)
			{
				float num = 0f;
				for (int i = 0; i < bones.Length; i++)
				{
					if (i < bones.Length - 1)
					{
						bones[i].sqrMag = (bones[i + 1].solverPosition - bones[i].solverPosition).sqrMagnitude;
						bones[i].length = Mathf.Sqrt(bones[i].sqrMag);
						num += bones[i].length;
						bones[i].axis = Quaternion.Inverse(bones[i].solverRotation) * (bones[i + 1].solverPosition - bones[i].solverPosition);
					}
					else
					{
						bones[i].sqrMag = 0f;
						bones[i].length = 0f;
					}
				}
				return num;
			}

			// Token: 0x06001282 RID: 4738 RVA: 0x000370E0 File Offset: 0x000352E0
			public static void RotateAroundPoint(IKSolverVR.VirtualBone[] bones, int index, Vector3 point, Quaternion rotation)
			{
				for (int i = index; i < bones.Length; i++)
				{
					if (bones[i] != null)
					{
						Vector3 vector = bones[i].solverPosition - point;
						bones[i].solverPosition = point + rotation * vector;
						bones[i].solverRotation = rotation * bones[i].solverRotation;
					}
				}
			}

			// Token: 0x06001283 RID: 4739 RVA: 0x0003713C File Offset: 0x0003533C
			public static void RotateBy(IKSolverVR.VirtualBone[] bones, int index, Quaternion rotation)
			{
				for (int i = index; i < bones.Length; i++)
				{
					if (bones[i] != null)
					{
						Vector3 vector = bones[i].solverPosition - bones[index].solverPosition;
						bones[i].solverPosition = bones[index].solverPosition + rotation * vector;
						bones[i].solverRotation = rotation * bones[i].solverRotation;
					}
				}
			}

			// Token: 0x06001284 RID: 4740 RVA: 0x000371A4 File Offset: 0x000353A4
			public static void RotateBy(IKSolverVR.VirtualBone[] bones, Quaternion rotation)
			{
				for (int i = 0; i < bones.Length; i++)
				{
					if (bones[i] != null)
					{
						if (i > 0)
						{
							Vector3 vector = bones[i].solverPosition - bones[0].solverPosition;
							bones[i].solverPosition = bones[0].solverPosition + rotation * vector;
						}
						bones[i].solverRotation = rotation * bones[i].solverRotation;
					}
				}
			}

			// Token: 0x06001285 RID: 4741 RVA: 0x00037210 File Offset: 0x00035410
			public static void RotateTo(IKSolverVR.VirtualBone[] bones, int index, Quaternion rotation)
			{
				Quaternion quaternion = QuaTools.FromToRotation(bones[index].solverRotation, rotation);
				IKSolverVR.VirtualBone.RotateAroundPoint(bones, index, bones[index].solverPosition, quaternion);
			}

			// Token: 0x06001286 RID: 4742 RVA: 0x0003723C File Offset: 0x0003543C
			public static void SolveTrigonometric(IKSolverVR.VirtualBone[] bones, int first, int second, int third, Vector3 targetPosition, Vector3 bendNormal, float weight)
			{
				if (weight <= 0f)
				{
					return;
				}
				targetPosition = Vector3.Lerp(bones[third].solverPosition, targetPosition, weight);
				Vector3 vector = targetPosition - bones[first].solverPosition;
				float sqrMagnitude = vector.sqrMagnitude;
				if (sqrMagnitude == 0f)
				{
					return;
				}
				float num = Mathf.Sqrt(sqrMagnitude);
				float sqrMagnitude2 = (bones[second].solverPosition - bones[first].solverPosition).sqrMagnitude;
				float sqrMagnitude3 = (bones[third].solverPosition - bones[second].solverPosition).sqrMagnitude;
				Vector3 vector2 = Vector3.Cross(vector, bendNormal);
				Vector3 directionToBendPoint = IKSolverVR.VirtualBone.GetDirectionToBendPoint(vector, num, vector2, sqrMagnitude2, sqrMagnitude3);
				Quaternion quaternion = Quaternion.FromToRotation(bones[second].solverPosition - bones[first].solverPosition, directionToBendPoint);
				if (weight < 1f)
				{
					quaternion = Quaternion.Lerp(Quaternion.identity, quaternion, weight);
				}
				IKSolverVR.VirtualBone.RotateAroundPoint(bones, first, bones[first].solverPosition, quaternion);
				Quaternion quaternion2 = Quaternion.FromToRotation(bones[third].solverPosition - bones[second].solverPosition, targetPosition - bones[second].solverPosition);
				if (weight < 1f)
				{
					quaternion2 = Quaternion.Lerp(Quaternion.identity, quaternion2, weight);
				}
				IKSolverVR.VirtualBone.RotateAroundPoint(bones, second, bones[second].solverPosition, quaternion2);
			}

			// Token: 0x06001287 RID: 4743 RVA: 0x00037384 File Offset: 0x00035584
			private static Vector3 GetDirectionToBendPoint(Vector3 direction, float directionMag, Vector3 bendDirection, float sqrMag1, float sqrMag2)
			{
				float num = (directionMag * directionMag + (sqrMag1 - sqrMag2)) / 2f / directionMag;
				float num2 = (float)Math.Sqrt((double)Mathf.Clamp(sqrMag1 - num * num, 0f, float.PositiveInfinity));
				if (direction == Vector3.zero)
				{
					return Vector3.zero;
				}
				return Quaternion.LookRotation(direction, bendDirection) * new Vector3(0f, num2, num);
			}

			// Token: 0x06001288 RID: 4744 RVA: 0x000373EC File Offset: 0x000355EC
			public static void SolveFABRIK(IKSolverVR.VirtualBone[] bones, Vector3 startPosition, Vector3 targetPosition, float weight, float minNormalizedTargetDistance, int iterations, float length, Vector3 startOffset)
			{
				if (weight <= 0f)
				{
					return;
				}
				if (minNormalizedTargetDistance > 0f)
				{
					Vector3 vector = targetPosition - startPosition;
					float magnitude = vector.magnitude;
					Vector3 vector2 = startPosition + vector / magnitude * Mathf.Max(length * minNormalizedTargetDistance, magnitude);
					targetPosition = Vector3.Lerp(targetPosition, vector2, weight);
				}
				for (int i = 0; i < iterations; i++)
				{
					bones[bones.Length - 1].solverPosition = Vector3.Lerp(bones[bones.Length - 1].solverPosition, targetPosition, weight);
					for (int j = bones.Length - 2; j > -1; j--)
					{
						bones[j].solverPosition = IKSolverVR.VirtualBone.SolveFABRIKJoint(bones[j].solverPosition, bones[j + 1].solverPosition, bones[j].length);
					}
					if (i == 0)
					{
						for (int k = 0; k < bones.Length; k++)
						{
							bones[k].solverPosition += startOffset;
						}
					}
					bones[0].solverPosition = startPosition;
					for (int l = 1; l < bones.Length; l++)
					{
						bones[l].solverPosition = IKSolverVR.VirtualBone.SolveFABRIKJoint(bones[l].solverPosition, bones[l - 1].solverPosition, bones[l - 1].length);
					}
				}
				for (int m = 0; m < bones.Length - 1; m++)
				{
					IKSolverVR.VirtualBone.SwingRotation(bones, m, bones[m + 1].solverPosition, 1f);
				}
			}

			// Token: 0x06001289 RID: 4745 RVA: 0x00037558 File Offset: 0x00035758
			private static Vector3 SolveFABRIKJoint(Vector3 pos1, Vector3 pos2, float length)
			{
				return pos2 + (pos1 - pos2).normalized * length;
			}

			// Token: 0x0600128A RID: 4746 RVA: 0x00037580 File Offset: 0x00035780
			public static void SolveCCD(IKSolverVR.VirtualBone[] bones, Vector3 targetPosition, float weight, int iterations)
			{
				if (weight <= 0f)
				{
					return;
				}
				for (int i = 0; i < iterations; i++)
				{
					for (int j = bones.Length - 2; j > -1; j--)
					{
						Vector3 vector = bones[bones.Length - 1].solverPosition - bones[j].solverPosition;
						Vector3 vector2 = targetPosition - bones[j].solverPosition;
						Quaternion quaternion = Quaternion.FromToRotation(vector, vector2);
						if (weight >= 1f)
						{
							IKSolverVR.VirtualBone.RotateBy(bones, j, quaternion);
						}
						else
						{
							IKSolverVR.VirtualBone.RotateBy(bones, j, Quaternion.Lerp(Quaternion.identity, quaternion, weight));
						}
					}
				}
			}

			// Token: 0x04000CCA RID: 3274
			public Vector3 readPosition;

			// Token: 0x04000CCB RID: 3275
			public Quaternion readRotation;

			// Token: 0x04000CCC RID: 3276
			public Vector3 solverPosition;

			// Token: 0x04000CCD RID: 3277
			public Quaternion solverRotation;

			// Token: 0x04000CCE RID: 3278
			public float length;

			// Token: 0x04000CCF RID: 3279
			public float sqrMag;

			// Token: 0x04000CD0 RID: 3280
			public Vector3 axis;
		}
	}
}
