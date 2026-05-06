using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FIMSpace.FSpine
{
	// Token: 0x02000210 RID: 528
	[AddComponentMenu("FImpossible Creations/Spine Animator 2")]
	[DefaultExecutionOrder(-11)]
	public class FSpineAnimator : MonoBehaviour, IDropHandler, IEventSystemHandler, IFHierarchyIcon
	{
		// Token: 0x0600100E RID: 4110 RVA: 0x0002D28F File Offset: 0x0002B48F
		private void RemovePivotOffset()
		{
			if (Application.isPlaying)
			{
				if (this.mainPivotOffsetTransform)
				{
					this.RestoreBasePivotChildren();
					global::UnityEngine.Object.Destroy(this.mainPivotOffsetTransform.gameObject);
					return;
				}
			}
			else if (this.mainPivotOffsetTransform)
			{
				this.RestoreBasePivotChildren();
			}
		}

		// Token: 0x0600100F RID: 4111 RVA: 0x0002D2D0 File Offset: 0x0002B4D0
		public void UpdatePivotOffsetState()
		{
			if (this.SpineBones.Count <= 1)
			{
				return;
			}
			if (this.MainPivotOffset == Vector3.zero)
			{
				if (this.mainPivotOffsetTransform && this.mainPivotOffsetTransform.childCount > 0)
				{
					this.mainPivotOffsetTransform.localPosition = this.MainPivotOffset;
					this.RestoreBasePivotChildren();
					return;
				}
			}
			else
			{
				if (!this.mainPivotOffsetTransform)
				{
					this.mainPivotOffsetTransform = new GameObject("Main Pivot Offset-Spine Animator-" + base.name).transform;
					this.mainPivotOffsetTransform.SetParent(this.GetBaseTransform(), false);
					this.mainPivotOffsetTransform.localPosition = Vector3.zero;
					this.mainPivotOffsetTransform.localRotation = Quaternion.identity;
					this.mainPivotOffsetTransform.localScale = Vector3.one;
				}
				if (this.mainPivotOffsetTransform.childCount == 0)
				{
					for (int i = this.GetBaseTransform().childCount - 1; i >= 0; i--)
					{
						if (!(this.GetBaseTransform().GetChild(i) == this.mainPivotOffsetTransform))
						{
							this.GetBaseTransform().GetChild(i).SetParent(this.mainPivotOffsetTransform, true);
						}
					}
				}
				this.mainPivotOffsetTransform.localPosition = this.MainPivotOffset;
			}
		}

		// Token: 0x06001010 RID: 4112 RVA: 0x0002D410 File Offset: 0x0002B610
		private void RestoreBasePivotChildren()
		{
			for (int i = this.mainPivotOffsetTransform.childCount - 1; i >= 0; i--)
			{
				this.mainPivotOffsetTransform.GetChild(i).SetParent(this.mainPivotOffsetTransform.parent, true);
			}
		}

		// Token: 0x06001011 RID: 4113 RVA: 0x0002D452 File Offset: 0x0002B652
		private void PreMotionBoneOffsets()
		{
			if (!this.UseCorrections)
			{
				return;
			}
			if (this.ManualAffectChain)
			{
				this.PreMotionNoHead();
				this.PreMotionHead();
			}
		}

		// Token: 0x06001012 RID: 4114 RVA: 0x0002D474 File Offset: 0x0002B674
		private void PreMotionNoHead()
		{
			if (this.SegmentsPivotOffset.sqrMagnitude != 0f)
			{
				for (int i = 1 - this.chainIndexOffset; i < this.SpineBones.Count - this.chainIndexOffset; i++)
				{
					this.SegmentPreOffsetWithPivot(i);
				}
				return;
			}
			for (int j = 1 - this.chainIndexOffset; j < this.SpineBones.Count - this.chainIndexOffset; j++)
			{
				this.SegmentPreOffset(j);
			}
		}

		// Token: 0x06001013 RID: 4115 RVA: 0x0002D4EA File Offset: 0x0002B6EA
		private void PreMotionHead()
		{
			if (this.SegmentsPivotOffset.sqrMagnitude != 0f)
			{
				this.SegmentPreOffsetWithPivot(this.leadingBoneIndex);
				return;
			}
			this.SegmentPreOffset(this.leadingBoneIndex);
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x0002D518 File Offset: 0x0002B718
		private void SegmentPreOffset(int i)
		{
			if (this.SpineBones[i].ManualPosOffset.sqrMagnitude != 0f)
			{
				this.SpineBones[i].transform.position += this.SpineBones[i].ProceduralRotation * this.SpineBones[i].ManualPosOffset;
			}
			this.SpineBones[i].transform.rotation *= this.SpineBones[i].ManualRotOffset;
		}

		// Token: 0x06001015 RID: 4117 RVA: 0x0002D5BC File Offset: 0x0002B7BC
		private void SegmentPreOffsetWithPivot(int i)
		{
			if (this.SpineBones[i].ManualPosOffset.sqrMagnitude != 0f)
			{
				this.SpineBones[i].transform.position += this.SpineBones[i].ProceduralRotation * this.SpineBones[i].ManualPosOffset;
			}
			this.SpineBones[i].transform.position += this.SpineBones[i].ProceduralRotation * (this.SegmentsPivotOffset * (this.SpineBones[i].BoneLength * this.DistancesMultiplier * this.BaseTransform.lossyScale.z));
			this.SpineBones[i].transform.rotation *= this.SpineBones[i].ManualRotOffset;
		}

		// Token: 0x06001016 RID: 4118 RVA: 0x0002D6CB File Offset: 0x0002B8CB
		private void PostMotionBoneOffsets()
		{
			if (!this.UseCorrections)
			{
				return;
			}
			if (!this.ManualAffectChain)
			{
				this.PostMotionHead();
				this.PostMotionNoHead();
			}
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x0002D6EC File Offset: 0x0002B8EC
		private void PostMotionNoHead()
		{
			if (this.SegmentsPivotOffset.sqrMagnitude != 0f)
			{
				for (int i = 1 - this.chainIndexOffset; i < this.SpineBones.Count - this.chainIndexOffset; i++)
				{
					this.SegmentPostOffsetWithPivot(i);
				}
				return;
			}
			for (int j = 1 - this.chainIndexOffset; j < this.SpineBones.Count - this.chainIndexOffset; j++)
			{
				this.SegmentPostOffset(j);
			}
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x0002D762 File Offset: 0x0002B962
		private void PostMotionHead()
		{
			if (this.SegmentsPivotOffset.sqrMagnitude != 0f)
			{
				this.SegmentPostOffsetWithPivot(this.leadingBoneIndex);
				return;
			}
			this.SegmentPostOffset(this.leadingBoneIndex);
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x0002D790 File Offset: 0x0002B990
		private void SegmentPostOffset(int i)
		{
			if (this.SpineBones[i].ManualPosOffset.sqrMagnitude != 0f)
			{
				this.SpineBones[i].FinalPosition += this.SpineBones[i].ProceduralRotation * this.SpineBones[i].ManualPosOffset;
			}
			this.SpineBones[i].FinalRotation *= this.SpineBones[i].ManualRotOffset;
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x0002D82C File Offset: 0x0002BA2C
		private void SegmentPostOffsetWithPivot(int i)
		{
			if (this.SpineBones[i].ManualPosOffset.sqrMagnitude != 0f)
			{
				this.SpineBones[i].FinalPosition += this.SpineBones[i].ProceduralRotation * this.SpineBones[i].ManualPosOffset;
			}
			this.SpineBones[i].FinalPosition += this.SpineBones[i].ProceduralRotation * (this.SegmentsPivotOffset * (this.SpineBones[i].BoneLength * this.DistancesMultiplier * this.BaseTransform.lossyScale.z));
			this.SpineBones[i].FinalRotation *= this.SpineBones[i].ManualRotOffset;
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x0002D92C File Offset: 0x0002BB2C
		private void BeginPhysicsUpdate()
		{
			this.gravityScale = this.GravityPower * this.delta;
			if (!this.UseCollisions)
			{
				return;
			}
			if (!this.collisionInitialized)
			{
				this.InitColliders();
			}
			else
			{
				this.RefreshCollidersDataList();
			}
			this.CollidersDataToCheck.Clear();
			for (int i = 0; i < this.IncludedCollidersData.Count; i++)
			{
				if (this.IncludedCollidersData[i].Collider == null)
				{
					this.forceRefreshCollidersData = true;
					return;
				}
				if (this.IncludedCollidersData[i].Collider.gameObject.activeInHierarchy)
				{
					this.IncludedCollidersData[i].RefreshColliderData();
					this.CollidersDataToCheck.Add(this.IncludedCollidersData[i]);
				}
			}
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x0002D9F8 File Offset: 0x0002BBF8
		public void RefreshCollidersDataList()
		{
			if (this.IncludedColliders.Count != this.IncludedCollidersData.Count || this.forceRefreshCollidersData)
			{
				this.IncludedCollidersData.Clear();
				for (int i = this.IncludedColliders.Count - 1; i >= 0; i--)
				{
					if (this.IncludedColliders[i] == null)
					{
						this.IncludedColliders.RemoveAt(i);
					}
					else
					{
						FImp_ColliderData_Base colliderDataFor = FImp_ColliderData_Base.GetColliderDataFor(this.IncludedColliders[i]);
						this.IncludedCollidersData.Add(colliderDataFor);
					}
				}
				this.forceRefreshCollidersData = false;
			}
		}

		// Token: 0x0600101D RID: 4125 RVA: 0x0002DA90 File Offset: 0x0002BC90
		private float GetColliderSphereRadiusFor(int i)
		{
			int num = i - 1;
			if (this.LastBoneLeading)
			{
				if (i == this.SpineBones.Count - 1)
				{
					return 0f;
				}
				num = i + 1;
			}
			else if (i == 0)
			{
				return 0f;
			}
			float num2 = 1f;
			if (this.SpineBones.Count > 1)
			{
				num2 = Vector3.Distance(this.SpineBones[1].transform.position, this.SpineBones[0].transform.position);
			}
			float num3 = Mathf.Lerp(num2, (this.SpineBones[i].transform.position - this.SpineBones[num].transform.position).magnitude * 0.5f, this.DifferenceScaleFactor);
			float num4 = (float)(this.SpineBones.Count - 1);
			if (num4 <= 0f)
			{
				num4 = 1f;
			}
			float num5 = 1f / num4;
			return 0.5f * num3 * this.CollidersScaleMul * this.CollidersScale.Evaluate(num5 * (float)i);
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x0002DBA6 File Offset: 0x0002BDA6
		public void AddCollider(Collider collider)
		{
			if (this.IncludedColliders.Contains(collider))
			{
				return;
			}
			this.IncludedColliders.Add(collider);
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x0002DBC4 File Offset: 0x0002BDC4
		private void InitColliders()
		{
			for (int i = 0; i < this.SpineBones.Count; i++)
			{
				this.SpineBones[i].CollisionRadius = this.GetColliderSphereRadiusFor(i);
			}
			this.IncludedCollidersData = new List<FImp_ColliderData_Base>();
			this.RefreshCollidersDataList();
			this.collisionInitialized = true;
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x0002DC18 File Offset: 0x0002BE18
		public void CheckForColliderDuplicates()
		{
			for (int i = 0; i < this.IncludedColliders.Count; i++)
			{
				Collider col = this.IncludedColliders[i];
				if (this.IncludedColliders.Count((Collider o) => o == col) > 1)
				{
					this.IncludedColliders.RemoveAll((Collider o) => o == col);
					this.IncludedColliders.Add(col);
				}
			}
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x0002DC98 File Offset: 0x0002BE98
		public void PushIfSegmentInsideCollider(FSpineAnimator.SpineBone bone, ref Vector3 targetPoint)
		{
			Vector3 vector2;
			if (this.UseTruePosition)
			{
				Vector3 vector = targetPoint;
				vector2 = bone.FinalPosition - vector + bone.transform.TransformVector(bone.ColliderOffset + this.OffsetAllColliders);
			}
			else
			{
				vector2 = bone.transform.TransformVector(bone.ColliderOffset + this.OffsetAllColliders);
			}
			if (!this.DetailedCollision)
			{
				for (int i = 0; i < this.CollidersDataToCheck.Count; i++)
				{
					if (this.CollidersDataToCheck[i].PushIfInside(ref targetPoint, bone.GetCollisionRadiusScaled(), vector2))
					{
						return;
					}
				}
				return;
			}
			for (int j = 0; j < this.CollidersDataToCheck.Count; j++)
			{
				this.CollidersDataToCheck[j].PushIfInside(ref targetPoint, bone.GetCollisionRadiusScaled(), vector2);
			}
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x0002DD6C File Offset: 0x0002BF6C
		private void CalculateBonesCoordinates()
		{
			if (this.LastBoneLeading)
			{
				for (int i = this.SpineBones.Count - 2; i >= 0; i--)
				{
					this.CalculateTargetBoneRotation(i);
					this.CalculateTargetBonePosition(i);
					this.SpineBones[i].CalculateDifferencePose(this.ModelUpAxis, this.ModelRightAxis);
					this.SpineBones[i].ApplyDifferencePose();
				}
				return;
			}
			for (int j = 1; j < this.SpineBones.Count; j++)
			{
				this.CalculateTargetBoneRotation(j);
				this.CalculateTargetBonePosition(j);
				this.SpineBones[j].CalculateDifferencePose(this.ModelUpAxis, this.ModelRightAxis);
				this.SpineBones[j].ApplyDifferencePose();
			}
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x0002DE28 File Offset: 0x0002C028
		private void CalculateTargetBonePosition(int index)
		{
			FSpineAnimator.SpineBone spineBone = this.SpineBones[index - this.chainIndexDirection];
			FSpineAnimator.SpineBone spineBone2 = this.SpineBones[index];
			Vector3 vector = spineBone.ProceduralPosition - spineBone2.ProceduralRotation * this.ModelForwardAxisScaled * (spineBone2.BoneLength * this.DistancesMultiplier);
			if (spineBone2.Collide)
			{
				vector += this.gravityScale;
			}
			if (this.Springiness > 0f && !this.LastBoneLeading)
			{
				Vector3 vector2 = spineBone2.ProceduralPosition - spineBone2.PreviousPosition;
				Vector3 vector3 = spineBone2.ProceduralPosition;
				spineBone2.PreviousPosition = spineBone2.ProceduralPosition;
				vector3 += vector2 * (1f - Mathf.Lerp(0.05f, 0.25f, this.Springiness));
				float magnitude = (spineBone.ProceduralPosition - vector3).magnitude;
				Matrix4x4 localToWorldMatrix = spineBone.transform.localToWorldMatrix;
				localToWorldMatrix.SetColumn(3, spineBone.ProceduralPosition);
				Vector3 vector4 = localToWorldMatrix.MultiplyPoint3x4(spineBone2.transform.localPosition);
				Vector3 vector5 = vector4 - vector3;
				vector3 += vector5 * Mathf.Lerp(0.05f, 0.2f, this.Springiness);
				vector5 = vector4 - vector3;
				float magnitude2 = vector5.magnitude;
				float num = magnitude * (1f - Mathf.Lerp(0f, 0.2f, this.Springiness)) * 2f;
				if (magnitude2 > num)
				{
					vector3 += vector5 * ((magnitude2 - num) / magnitude2);
				}
				if (this.MaxStretching < 1f)
				{
					float num2 = Vector3.Distance(spineBone2.ProceduralPosition, vector3);
					if (num2 > 0f)
					{
						float num3 = spineBone2.BoneLength * 4f * this.MaxStretching;
						if (num2 > num3)
						{
							vector3 = Vector3.Lerp(vector3, vector, Mathf.InverseLerp(num2, 0f, num3));
						}
					}
				}
				vector = Vector3.Lerp(vector, vector3, Mathf.Lerp(0.3f, 0.9f, this.Springiness));
			}
			if (this.PosSmoother > 0f && this.MaxStretching < 1f)
			{
				float num4 = Vector3.Distance(spineBone2.ProceduralPosition, vector);
				if (num4 > 0f)
				{
					float num5 = spineBone2.BoneLength * 4f * this.MaxStretching;
					if (num4 > num5)
					{
						spineBone2.ProceduralPosition = Vector3.Lerp(spineBone2.ProceduralPosition, vector, Mathf.InverseLerp(num4, 0f, num5));
					}
				}
			}
			if (this.UseCollisions && spineBone2.Collide)
			{
				this.PushIfSegmentInsideCollider(spineBone2, ref vector);
			}
			if (this.PosSmoother == 0f)
			{
				spineBone2.ProceduralPosition = vector;
				return;
			}
			spineBone2.ProceduralPosition = Vector3.LerpUnclamped(spineBone2.ProceduralPosition, vector, Mathf.LerpUnclamped(1f, this.unifiedDelta, this.PosSmoother));
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x0002E108 File Offset: 0x0002C308
		private void CalculateTargetBoneRotation(int index)
		{
			FSpineAnimator.SpineBone spineBone = this.SpineBones[index - this.chainIndexDirection];
			FSpineAnimator.SpineBone spineBone2 = this.SpineBones[index];
			Quaternion quaternion;
			if (this.Slithery >= 1f)
			{
				quaternion = spineBone.ProceduralRotation;
			}
			else if (this.Slithery > 0f)
			{
				quaternion = Quaternion.LerpUnclamped(spineBone2.ReferenceRotation, spineBone.ProceduralRotation, this.Slithery);
			}
			else
			{
				quaternion = spineBone2.ReferenceRotation;
			}
			Vector3 vector = spineBone.ProceduralPosition - spineBone2.ProceduralPosition;
			if (vector == Vector3.zero)
			{
				vector = spineBone2.transform.rotation * spineBone2.DefaultForward;
			}
			Quaternion quaternion2 = Quaternion.LookRotation(vector, spineBone.ProceduralRotation * this.ModelUpAxis);
			if (this.AngleLimit < 91f)
			{
				float num = Quaternion.Angle(quaternion2, quaternion);
				if (num > this.AngleLimit)
				{
					float num2 = Mathf.InverseLerp(0f, num, num - this.AngleLimit);
					Quaternion quaternion3 = Quaternion.LerpUnclamped(quaternion2, quaternion, num2);
					float num3 = Mathf.Min(1f, num / (this.AngleLimit / 0.75f));
					num3 = Mathf.Sqrt(Mathf.Pow(num3, 4f)) * num3;
					if (this.LimitSmoother == 0f)
					{
						quaternion2 = Quaternion.LerpUnclamped(quaternion2, quaternion3, num3);
					}
					else
					{
						quaternion2 = Quaternion.LerpUnclamped(quaternion2, quaternion3, this.unifiedDelta * (1f - this.LimitSmoother) * 50f * num3);
					}
				}
			}
			if (this.GoBackSpeed <= 0f)
			{
				if (this.StraightenSpeed > 0f)
				{
					float num4 = (spineBone2.ReferencePosition - spineBone2.PreviousReferencePosition).magnitude / spineBone2.GetUnscalledBoneLength();
					if (num4 > 0.5f)
					{
						num4 = 0.5f;
					}
					float num5 = num4 * (1f + this.StraightenSpeed / 5f);
					spineBone2.StraightenFactor = Mathf.Lerp(spineBone2.StraightenFactor, num5, this.unifiedDelta * (7f + this.StraightenSpeed));
					if (num4 > 0.0001f)
					{
						quaternion2 = Quaternion.Lerp(quaternion2, quaternion, this.unifiedDelta * spineBone2.StraightenFactor * (this.StraightenSpeed + 5f) * (this.TurboStraighten ? 6f : 1f));
					}
				}
			}
			else
			{
				float num6 = 0f;
				if (this.StraightenSpeed > 0f)
				{
					if (this.previousPos != this.RoundPosDiff(this.SpineBones[this.leadingBoneIndex].ProceduralPosition, 1))
					{
						spineBone2.TargetStraightenFactor = 1f;
					}
					else if (spineBone2.TargetStraightenFactor > 0f)
					{
						spineBone2.TargetStraightenFactor -= this.delta * (5f + this.StraightenSpeed);
					}
					spineBone2.StraightenFactor = Mathf.Lerp(spineBone2.StraightenFactor, spineBone2.TargetStraightenFactor, this.unifiedDelta * (1f + this.StraightenSpeed));
					if (spineBone2.StraightenFactor > 0.025f)
					{
						num6 = spineBone2.StraightenFactor * this.StraightenSpeed * (this.TurboStraighten ? 6f : 1f);
					}
				}
				quaternion2 = Quaternion.Lerp(quaternion2, quaternion, this.unifiedDelta * (Mathf.Lerp(0f, 55f, this.GoBackSpeed) + num6));
			}
			if (this.RotSmoother == 0f)
			{
				spineBone2.ProceduralRotation = quaternion2;
				return;
			}
			spineBone2.ProceduralRotation = Quaternion.LerpUnclamped(spineBone2.ProceduralRotation, quaternion2, Mathf.LerpUnclamped(0f, Mathf.LerpUnclamped(1f, this.unifiedDelta, this.RotSmoother), this.MotionInfluence));
		}

		// Token: 0x06001025 RID: 4133 RVA: 0x0002E4B0 File Offset: 0x0002C6B0
		private void UpdateChainIndexHelperVariables()
		{
			if (this.chainReverseFlag != this.LastBoneLeading)
			{
				this.chainReverseFlag = this.LastBoneLeading;
				if (this.LastBoneLeading)
				{
					this.leadingBoneIndex = this.SpineBones.Count - 1;
					this.chainIndexDirection = -1;
					this.chainIndexOffset = 1;
					this.headBone = this.backHead;
				}
				else
				{
					this.leadingBoneIndex = 0;
					this.chainIndexDirection = 1;
					this.chainIndexOffset = 0;
					this.headBone = this.frontHead;
				}
				if (this.LastBoneLeading)
				{
					for (int i = 0; i < this.SpineBones.Count; i++)
					{
						this.SpineBones[i].SetDistanceForFrameBackward();
					}
					return;
				}
				for (int j = 0; j < this.SpineBones.Count; j++)
				{
					this.SpineBones[j].SetDistanceForFrameForward();
				}
			}
		}

		// Token: 0x06001026 RID: 4134 RVA: 0x0002E58C File Offset: 0x0002C78C
		private void RefreshReferencePose()
		{
			if (this.HeadAnchor && !this.AnimateAnchor)
			{
				this.SpineBones[this.leadingBoneIndex].transform.localRotation = this.SpineBones[this.leadingBoneIndex].InitialLocalRotation;
			}
			if (this.LastBoneLeading)
			{
				this.headBone.SetCoordsForFrameBackward();
				if (!this.HeadAnchor)
				{
					this.SpineBones[this.leadingBoneIndex].UpdateReferencePosition(this.headBone.SnapshotPosition);
					this.SpineBones[this.leadingBoneIndex].ReferenceRotation = this.BaseTransform.rotation;
				}
				else
				{
					this.SpineBones[this.leadingBoneIndex].UpdateReferencePosition(this.headBone.transform.position);
					this.SpineBones[this.leadingBoneIndex].ReferenceRotation = this.BaseTransform.rotation;
				}
				if (this.LeadBoneRotationOffset.sqrMagnitude != 0f && this.LeadBoneOffsetReference)
				{
					this.SpineBones[this.leadingBoneIndex].ReferenceRotation *= Quaternion.Euler(this.LeadBoneRotationOffset);
				}
				if (this.ReverseForward)
				{
					this.SpineBones[this.leadingBoneIndex].ReferenceRotation *= this.Rotate180;
				}
				for (int i = this.SpineBones.Count - 2; i >= 0; i--)
				{
					this.SpineBones[i].ReferenceRotation = this.SpineBones[i + 1].ReferenceRotation;
					this.SpineBones[i].UpdateReferencePosition(this.SpineBones[i + 1].ReferencePosition - this.SpineBones[i].ReferenceRotation * this.ModelForwardAxis * (this.SpineBones[i].BoneLength * this.DistancesMultiplier * this.BaseTransform.lossyScale.x));
				}
				return;
			}
			this.headBone.SetCoordsForFrameForward();
			if (!this.HeadAnchor)
			{
				this.SpineBones[this.leadingBoneIndex].UpdateReferencePosition(this.headBone.SnapshotPosition);
				this.SpineBones[this.leadingBoneIndex].ReferenceRotation = this.BaseTransform.rotation;
			}
			else
			{
				this.SpineBones[this.leadingBoneIndex].UpdateReferencePosition(this.headBone.transform.position);
				this.SpineBones[this.leadingBoneIndex].ReferenceRotation = this.headBone.GetLocalRotationDiff();
			}
			if (this.LeadBoneRotationOffset.sqrMagnitude != 0f && this.LeadBoneOffsetReference)
			{
				this.SpineBones[this.leadingBoneIndex].ReferenceRotation *= Quaternion.Euler(this.LeadBoneRotationOffset);
			}
			if (this.ReverseForward)
			{
				this.SpineBones[this.leadingBoneIndex].ReferenceRotation *= this.Rotate180;
			}
			for (int j = 1; j < this.SpineBones.Count; j++)
			{
				this.SpineBones[j].ReferenceRotation = this.SpineBones[j - 1].ReferenceRotation;
				this.SpineBones[j].UpdateReferencePosition(this.SpineBones[j - 1].ReferencePosition - this.SpineBones[j].ReferenceRotation * this.ModelForwardAxis * (this.SpineBones[j].BoneLength * this.DistancesMultiplier * this.BaseTransform.lossyScale.x));
			}
		}

		// Token: 0x06001027 RID: 4135 RVA: 0x0002E984 File Offset: 0x0002CB84
		private void ReposeSpine()
		{
			this.UpdateChainIndexHelperVariables();
			this.RefreshReferencePose();
			for (int i = 0; i < this.SpineBones.Count; i++)
			{
				this.SpineBones[i].ProceduralPosition = this.SpineBones[i].ReferencePosition;
				this.SpineBones[i].ProceduralRotation = this.SpineBones[i].ReferenceRotation;
				this.SpineBones[i].PreviousPosition = this.SpineBones[i].ReferencePosition;
				this.SpineBones[i].FinalPosition = this.SpineBones[i].ReferencePosition;
				this.SpineBones[i].FinalRotation = this.SpineBones[i].ReferenceRotation;
			}
		}

		// Token: 0x06001028 RID: 4136 RVA: 0x0002EA64 File Offset: 0x0002CC64
		private void BeginBaseBonesUpdate()
		{
			if (this.HeadAnchor != null)
			{
				this.SpineBones[this.leadingBoneIndex].ProceduralRotation = this.headBone.GetLocalRotationDiff();
				this.SpineBones[this.leadingBoneIndex].ProceduralPosition = this.SpineBones[this.leadingBoneIndex].transform.position;
			}
			else
			{
				this.SpineBones[this.leadingBoneIndex].ProceduralPosition = this.SpineBones[this.leadingBoneIndex].ReferencePosition;
				this.SpineBones[this.leadingBoneIndex].ProceduralRotation = this.SpineBones[this.leadingBoneIndex].ReferenceRotation;
			}
			if (this.LeadBoneRotationOffset.sqrMagnitude != 0f && !this.LeadBoneOffsetReference)
			{
				this.SpineBones[this.leadingBoneIndex].ProceduralRotation *= Quaternion.Euler(this.LeadBoneRotationOffset);
			}
			this.SpineBones[this.leadingBoneIndex].CalculateDifferencePose(this.ModelUpAxis, this.ModelRightAxis);
			this.SpineBones[this.leadingBoneIndex].ApplyDifferencePose();
		}

		// Token: 0x06001029 RID: 4137 RVA: 0x0002EBA9 File Offset: 0x0002CDA9
		private IEnumerator LateFixed()
		{
			WaitForFixedUpdate fixedWait = new WaitForFixedUpdate();
			this.lateFixedIsRunning = true;
			for (;;)
			{
				yield return fixedWait;
				this.PreCalibrateBones();
				this.fixedAllow = true;
			}
			yield break;
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x0002EBB8 File Offset: 0x0002CDB8
		public void OnDestroy()
		{
			this.RemovePivotOffset();
		}

		// Token: 0x0600102B RID: 4139 RVA: 0x0002EBC0 File Offset: 0x0002CDC0
		private void OnValidate()
		{
			if (!this._CheckedPivot)
			{
				if (this.MainPivotOffset != Vector3.zero)
				{
					this.PivotOffsetOnStart = false;
				}
				this._CheckedPivot = true;
			}
			if (this.SpineBones == null)
			{
				this.SpineBones = new List<FSpineAnimator.SpineBone>();
			}
			if (!this.PivotOffsetOnStart)
			{
				this.UpdatePivotOffsetState();
			}
			if (this.UseCollisions)
			{
				this.CheckForColliderDuplicates();
			}
			if (this.UpdateRate < 0f)
			{
				this.UpdateRate = 0f;
			}
			this.ModelRightAxis = Vector3.Cross(this.ModelForwardAxis, this.ModelUpAxis);
		}

		// Token: 0x0600102C RID: 4140 RVA: 0x0002EC53 File Offset: 0x0002CE53
		public void AddConnector(FSpineBoneConnector connector)
		{
			if (this.connectors == null)
			{
				this.connectors = new List<FSpineBoneConnector>();
			}
			if (!this.connectors.Contains(connector))
			{
				this.connectors.Add(connector);
			}
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x0002EC84 File Offset: 0x0002CE84
		public void Init()
		{
			if (this.SpineBones.Count == 0)
			{
				if (this.SpineTransforms.Count <= 2)
				{
					Debug.Log("[SPINE ANIMATOR] could not initialize Spine Animator inside '" + base.name + "' because there are no bones to animate!");
					return;
				}
				this.CreateSpineChain(this.SpineTransforms[0], this.SpineTransforms[this.SpineTransforms.Count - 1]);
				Debug.Log("[SPINE ANIMATOR] Auto Bone Conversion from old version of Spine Animator! Please select your objects with Spine Animator to pre-convert it instead of automatically doing it when game Starts! (" + base.name + ")");
			}
			if (this.initialized)
			{
				Debug.Log("[Spine Animator] " + base.name + " is already initialized!");
				return;
			}
			if (this.BaseTransform == null)
			{
				this.BaseTransform = this.FindBaseTransform();
			}
			for (int i = 0; i < this.SpineBones.Count; i++)
			{
				Vector3 vector;
				if (i == this.SpineBones.Count - 1)
				{
					vector = this.SpineBones[i - 1].transform.position + (this.SpineBones[i - 1].transform.position - this.SpineBones[i].transform.position);
				}
				else
				{
					vector = this.SpineBones[i + 1].transform.position;
				}
				if (Vector3.Distance(this.SpineBones[i].transform.position, vector) < 0.01f)
				{
					float magnitude = (this.SpineBones[this.SpineBones.Count - 1].transform.position - this.SpineBones[this.SpineBones.Count - 2].transform.parent.position).magnitude;
					Vector3 vector2 = this.SpineBones[i].transform.position - this.BaseTransform.position;
					Vector3 vector3 = this.BaseTransform.InverseTransformDirection(vector2);
					vector3.y = 0f;
					vector3.Normalize();
					this.SpineBones[i + 1].DefaultForward = vector3;
					this.SpineBones[i + 1].transform.position = this.SpineBones[i + 1].transform.position + this.BaseTransform.TransformDirection(vector3) * magnitude * -0.125f;
				}
			}
			this.referenceDistance = 0f;
			for (int j = 0; j < this.SpineBones.Count; j++)
			{
				this.SpineBones[j].PrepareBone(this.BaseTransform, this.SpineBones, j);
				this.referenceDistance += this.SpineBones[j].BoneLength;
			}
			this.referenceDistance /= (float)this.SpineBones.Count;
			this.frontHead = new FSpineAnimator.HeadBone(this.SpineBones[0].transform);
			this.frontHead.PrepareBone(this.BaseTransform, this.SpineBones, 0);
			this.backHead = new FSpineAnimator.HeadBone(this.SpineBones[this.SpineBones.Count - 1].transform);
			this.backHead.PrepareBone(this.BaseTransform, this.SpineBones, this.SpineBones.Count - 1);
			if (this.LastBoneLeading)
			{
				this.headBone = this.backHead;
			}
			else
			{
				this.headBone = this.frontHead;
			}
			this.CollidersDataToCheck = new List<FImp_ColliderData_Base>();
			this.chainReverseFlag = !this.LastBoneLeading;
			this.UpdateChainIndexHelperVariables();
			this.ReposeSpine();
			this.initialized = true;
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x0002F05C File Offset: 0x0002D25C
		public void CreateSpineChain(Transform start, Transform end)
		{
			if (start == null || end == null)
			{
				Debug.Log("[SPINE ANIMATOR] Can't create spine chain if one of the bones is null!");
				return;
			}
			List<Transform> list = new List<Transform>();
			Transform transform = end;
			while (transform != null && !(transform == start))
			{
				list.Add(transform);
				transform = transform.parent;
			}
			if (transform == null)
			{
				Debug.Log(string.Concat(new string[] { "[SPINE ANIMATOR] '", start.name, "' is not child of '", end.name, "' !" }));
				return;
			}
			list.Add(start);
			list.Reverse();
			this.SpineBones = new List<FSpineAnimator.SpineBone>();
			for (int i = 0; i < list.Count; i++)
			{
				FSpineAnimator.SpineBone spineBone = new FSpineAnimator.SpineBone(list[i]);
				this.SpineBones.Add(spineBone);
			}
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x0002F138 File Offset: 0x0002D338
		private void PreCalibrateBones()
		{
			for (int i = 0; i < this.SpineBones.Count; i++)
			{
				this.SpineBones[i].transform.localPosition = this.SpineBones[i].InitialLocalPosition;
				this.SpineBones[i].transform.localRotation = this.SpineBones[i].InitialLocalRotation;
			}
			if (this.BonesFixers.Count > 0)
			{
				for (int j = 0; j < this.BonesFixers.Count; j++)
				{
					this.BonesFixers[j].Calibration();
				}
			}
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x0002F1E0 File Offset: 0x0002D3E0
		private void CalibrateBones()
		{
			if (this.BonesFixers.Count > 0)
			{
				for (int i = 0; i < this.BonesFixers.Count; i++)
				{
					this.BonesFixers[i].UpdateOnAnimator();
				}
			}
			if (this.connectors != null)
			{
				for (int j = 0; j < this.connectors.Count; j++)
				{
					this.connectors[j].RememberAnimatorState();
				}
			}
			this.ModelForwardAxisScaled = Vector3.Scale(this.ModelForwardAxis, this.BaseTransform.localScale);
			this.ModelUpAxisScaled = Vector3.Scale(this.ModelUpAxis, this.BaseTransform.localScale);
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x0002F28C File Offset: 0x0002D48C
		private void DeltaTimeCalculations()
		{
			switch (this.DeltaType)
			{
			case FSpineAnimator.EFDeltaType.DeltaTime:
				this.delta = Time.deltaTime;
				break;
			case FSpineAnimator.EFDeltaType.SmoothDeltaTime:
				this.delta = Time.smoothDeltaTime;
				break;
			case FSpineAnimator.EFDeltaType.UnscaledDeltaTime:
				this.delta = Time.unscaledDeltaTime;
				break;
			case FSpineAnimator.EFDeltaType.FixedDeltaTime:
				this.delta = Time.fixedDeltaTime;
				break;
			case FSpineAnimator.EFDeltaType.SafeDelta:
				this.delta = Mathf.Lerp(this.delta, this.GetClampedSmoothDelta(), 0.05f);
				break;
			}
			this.unifiedDelta = Mathf.Pow(this.delta, 0.1f) * 0.04f;
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x0002F328 File Offset: 0x0002D528
		private void StableUpdateRateCalculations()
		{
			this.updateLoops = 1;
			float num = 1f / this.UpdateRate;
			this.elapsedDeltaHelper += this.delta;
			this.updateLoops = 0;
			while (this.elapsedDeltaHelper >= num)
			{
				this.elapsedDeltaHelper -= num;
				int num2 = this.updateLoops + 1;
				this.updateLoops = num2;
				if (num2 >= 3)
				{
					this.elapsedDeltaHelper = 0f;
					return;
				}
			}
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x0002F39C File Offset: 0x0002D59C
		private void ApplyNewBonesCoordinates()
		{
			if (this.SpineAnimatorAmount >= 1f)
			{
				this.SpineBones[this.leadingBoneIndex].transform.position = this.SpineBones[this.leadingBoneIndex].FinalPosition;
				this.SpineBones[this.leadingBoneIndex].transform.rotation = this.SpineBones[this.leadingBoneIndex].FinalRotation;
				for (int i = 1 - this.chainIndexOffset; i < this.SpineBones.Count - this.chainIndexOffset; i++)
				{
					this.SpineBones[i].transform.position = this.SpineBones[i].FinalPosition;
					this.SpineBones[i].transform.rotation = this.SpineBones[i].FinalRotation;
					this.SpineBones[i].RefreshFinalLocalPose();
				}
				this.SpineBones[this.leadingBoneIndex].RefreshFinalLocalPose();
				return;
			}
			this.SpineBones[this.leadingBoneIndex].transform.position = Vector3.LerpUnclamped(this.SpineBones[this.leadingBoneIndex].transform.position, this.SpineBones[this.leadingBoneIndex].FinalPosition, this.SpineAnimatorAmount * this.SpineBones[this.leadingBoneIndex].MotionWeight);
			this.SpineBones[this.leadingBoneIndex].transform.rotation = Quaternion.LerpUnclamped(this.SpineBones[this.leadingBoneIndex].transform.rotation, this.SpineBones[this.leadingBoneIndex].FinalRotation, this.SpineAnimatorAmount * this.SpineBones[this.leadingBoneIndex].MotionWeight);
			for (int j = 1 - this.chainIndexOffset; j < this.SpineBones.Count - this.chainIndexOffset; j++)
			{
				this.SpineBones[j].transform.position = Vector3.LerpUnclamped(this.SpineBones[j].transform.position, this.SpineBones[j].FinalPosition, this.SpineAnimatorAmount * this.SpineBones[j].MotionWeight);
				this.SpineBones[j].transform.rotation = Quaternion.LerpUnclamped(this.SpineBones[j].transform.rotation, this.SpineBones[j].FinalRotation, this.SpineAnimatorAmount * this.SpineBones[j].MotionWeight);
				this.SpineBones[j].RefreshFinalLocalPose();
			}
			this.SpineBones[this.leadingBoneIndex].RefreshFinalLocalPose();
		}

		// Token: 0x06001034 RID: 4148 RVA: 0x0002F698 File Offset: 0x0002D898
		private void EndUpdate()
		{
			this.previousPos = this.SpineBones[this.leadingBoneIndex].ProceduralPosition;
			if (this.connectors != null)
			{
				for (int i = 0; i < this.connectors.Count; i++)
				{
					this.connectors[i].RefreshAnimatorState();
				}
			}
			if (this.BonesFixers.Count > 0)
			{
				for (int j = 0; j < this.BonesFixers.Count; j++)
				{
					this.BonesFixers[j].UpdateAfterProcedural();
				}
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06001035 RID: 4149 RVA: 0x0002F725 File Offset: 0x0002D925
		public string EditorIconPath
		{
			get
			{
				if (PlayerPrefs.GetInt("AnimsH", 1) == 0)
				{
					return "";
				}
				return "Spine Animator/SpineAnimator_SmallIcon";
			}
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x0002F73F File Offset: 0x0002D93F
		public void OnDrop(PointerEventData data)
		{
		}

		// Token: 0x06001037 RID: 4151 RVA: 0x0002F744 File Offset: 0x0002D944
		public Transform FindBaseTransform()
		{
			Transform transform = base.transform;
			Transform transform2 = base.transform.parent;
			FSpineAnimator fspineAnimator = null;
			if (transform2 != null)
			{
				for (int i = 0; i < 32; i++)
				{
					Transform parent = transform2.parent;
					fspineAnimator = transform2.GetComponent<FSpineAnimator>();
					if (fspineAnimator)
					{
						break;
					}
					transform2 = parent;
					if (parent == null)
					{
						break;
					}
				}
			}
			if (fspineAnimator != null)
			{
				if (fspineAnimator.BaseTransform != null)
				{
					transform = fspineAnimator.BaseTransform;
				}
				else
				{
					transform = fspineAnimator.transform;
				}
				if (fspineAnimator.transform != base.transform)
				{
					this.UpdateAsLast = true;
				}
			}
			return transform;
		}

		// Token: 0x06001038 RID: 4152 RVA: 0x0002F7E4 File Offset: 0x0002D9E4
		public FSpineAnimator.SpineBone GetLeadingBone()
		{
			if (this.SpineBones == null || this.SpineBones.Count == 0)
			{
				return null;
			}
			if (this.LastBoneLeading)
			{
				return this.SpineBones[this.SpineBones.Count - 1];
			}
			return this.SpineBones[0];
		}

		// Token: 0x06001039 RID: 4153 RVA: 0x0002F838 File Offset: 0x0002DA38
		public FSpineAnimator.SpineBone GetEndBone()
		{
			if (this.SpineBones == null || this.SpineBones.Count == 0)
			{
				return null;
			}
			if (this.LastBoneLeading)
			{
				return this.SpineBones[0];
			}
			return this.SpineBones[this.SpineBones.Count - 1];
		}

		// Token: 0x0600103A RID: 4154 RVA: 0x0002F88C File Offset: 0x0002DA8C
		public Transform GetHeadBone()
		{
			if (this.SpineBones.Count <= 0)
			{
				return base.transform;
			}
			if (this.LastBoneLeading)
			{
				return this.SpineBones[this.SpineBones.Count - 1].transform;
			}
			return this.SpineBones[0].transform;
		}

		// Token: 0x0600103B RID: 4155 RVA: 0x0002F8E5 File Offset: 0x0002DAE5
		public FSpineAnimator.SpineBone GetLeadBone()
		{
			if (this.LastBoneLeading)
			{
				return this.SpineBones[this.SpineBones.Count - 1];
			}
			return this.SpineBones[0];
		}

		// Token: 0x0600103C RID: 4156 RVA: 0x0002F914 File Offset: 0x0002DB14
		public Transform GetBaseTransform()
		{
			if (this.BaseTransform == null)
			{
				return base.transform;
			}
			return this.BaseTransform;
		}

		// Token: 0x0600103D RID: 4157 RVA: 0x0002F931 File Offset: 0x0002DB31
		private Vector3 RoundPosDiff(Vector3 pos, int digits = 1)
		{
			return new Vector3((float)Math.Round((double)pos.x, digits), (float)Math.Round((double)pos.y, digits), (float)Math.Round((double)pos.z, digits));
		}

		// Token: 0x0600103E RID: 4158 RVA: 0x0002F964 File Offset: 0x0002DB64
		private Vector3 RoundToBiggestValue(Vector3 vec)
		{
			int num = 0;
			if (Mathf.Abs(vec.y) > Mathf.Abs(vec.x))
			{
				num = 1;
				if (Mathf.Abs(vec.z) > Mathf.Abs(vec.y))
				{
					num = 2;
				}
			}
			else if (Mathf.Abs(vec.z) > Mathf.Abs(vec.x))
			{
				num = 2;
			}
			if (num == 0)
			{
				vec = new Vector3(Mathf.Round(vec.x), 0f, 0f);
			}
			else if (num == 1)
			{
				vec = new Vector3(0f, Mathf.Round(vec.y), 0f);
			}
			else
			{
				vec = new Vector3(0f, 0f, Mathf.Round(vec.z));
			}
			return vec;
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x0002FA23 File Offset: 0x0002DC23
		private float GetClampedSmoothDelta()
		{
			return Mathf.Clamp(Time.smoothDeltaTime, 0f, 0.1f);
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x0002FA39 File Offset: 0x0002DC39
		public List<Transform> GetOldSpineTransforms()
		{
			return this.SpineTransforms;
		}

		// Token: 0x06001041 RID: 4161 RVA: 0x0002FA41 File Offset: 0x0002DC41
		public void ClearOldSpineTransforms()
		{
			if (this.SpineTransforms != null)
			{
				this.SpineTransforms.Clear();
			}
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x0002FA56 File Offset: 0x0002DC56
		public void User_ChangeParameter(FSpineAnimator.EParamChange parameter, float to, float transitionDuration, float executionDelay = 0f)
		{
			if (transitionDuration <= 0f && executionDelay <= 0f)
			{
				this.SetValue(parameter, to);
				return;
			}
			base.StartCoroutine(this.IEChangeValue(parameter, to, transitionDuration, executionDelay));
		}

		// Token: 0x06001043 RID: 4163 RVA: 0x0002FA84 File Offset: 0x0002DC84
		public void User_ChangeParameterAndRestore(FSpineAnimator.EParamChange parameter, float to, float transitionDuration, float restoreAfter = 0f)
		{
			float value = this.GetValue(parameter);
			base.StartCoroutine(this.IEChangeValue(parameter, to, transitionDuration, 0f));
			base.StartCoroutine(this.IEChangeValue(parameter, value, transitionDuration, transitionDuration + restoreAfter));
		}

		// Token: 0x06001044 RID: 4164 RVA: 0x0002FAC2 File Offset: 0x0002DCC2
		private IEnumerator IEChangeValue(FSpineAnimator.EParamChange param, float to, float duration, float executionDelay)
		{
			if (executionDelay > 0f)
			{
				yield return new WaitForSeconds(executionDelay);
			}
			if (duration > 0f)
			{
				float elapsed = 0f;
				float startVal = this.GetValue(param);
				while (elapsed < duration)
				{
					elapsed += Time.deltaTime;
					float num = elapsed / duration;
					if (num > 1f)
					{
						num = 1f;
					}
					this.SetValue(param, Mathf.LerpUnclamped(startVal, to, num));
					yield return null;
				}
			}
			this.SetValue(param, to);
			yield break;
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x0002FAF0 File Offset: 0x0002DCF0
		private float GetValue(FSpineAnimator.EParamChange param)
		{
			switch (param)
			{
			case FSpineAnimator.EParamChange.GoBackSpeed:
				return this.GoBackSpeed;
			case FSpineAnimator.EParamChange.SpineAnimatorAmount:
				return this.SpineAnimatorAmount;
			case FSpineAnimator.EParamChange.AngleLimit:
				return this.AngleLimit;
			case FSpineAnimator.EParamChange.StraightenSpeed:
				return this.StraightenSpeed;
			case FSpineAnimator.EParamChange.PositionSmoother:
				return this.PosSmoother;
			case FSpineAnimator.EParamChange.RotationSmoother:
				return this.RotSmoother;
			default:
				return 0f;
			}
		}

		// Token: 0x06001046 RID: 4166 RVA: 0x0002FB4C File Offset: 0x0002DD4C
		private void SetValue(FSpineAnimator.EParamChange param, float val)
		{
			switch (param)
			{
			case FSpineAnimator.EParamChange.GoBackSpeed:
				this.GoBackSpeed = val;
				return;
			case FSpineAnimator.EParamChange.SpineAnimatorAmount:
				this.SpineAnimatorAmount = val;
				return;
			case FSpineAnimator.EParamChange.AngleLimit:
				this.AngleLimit = val;
				return;
			case FSpineAnimator.EParamChange.StraightenSpeed:
				this.StraightenSpeed = val;
				return;
			case FSpineAnimator.EParamChange.PositionSmoother:
				this.PosSmoother = val;
				return;
			case FSpineAnimator.EParamChange.RotationSmoother:
				this.RotSmoother = val;
				return;
			default:
				return;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06001047 RID: 4167 RVA: 0x0002FBA7 File Offset: 0x0002DDA7
		// (set) Token: 0x06001048 RID: 4168 RVA: 0x0002FBB5 File Offset: 0x0002DDB5
		[Obsolete("Use SpineAnimatorAmount instead, but remember that it works in reversed way -> SpineAnimatorAmount 1 = BlendToOriginal 0  and  SpineAnimatorAmount 0 = BlendToOriginal 1")]
		public float BlendToOriginal
		{
			get
			{
				return 1f - this.SpineAnimatorAmount;
			}
			set
			{
				this.SpineAnimatorAmount = 1f - value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06001049 RID: 4169 RVA: 0x0002FBC4 File Offset: 0x0002DDC4
		// (set) Token: 0x0600104A RID: 4170 RVA: 0x0002FBCC File Offset: 0x0002DDCC
		public bool EndBoneIsHead
		{
			get
			{
				return this.LastBoneLeading;
			}
			set
			{
				this.LastBoneLeading = this.EndBoneIsHead;
			}
		}

		// Token: 0x0600104B RID: 4171 RVA: 0x0002FBDA File Offset: 0x0002DDDA
		private void Reset()
		{
			this.BaseTransform = this.FindBaseTransform();
			this._CheckedPivot = true;
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x0002FBF0 File Offset: 0x0002DDF0
		private void Start()
		{
			if (this.UpdateAsLast)
			{
				base.enabled = false;
				base.enabled = true;
			}
			if (this.BaseTransform == null)
			{
				this.BaseTransform = base.transform;
			}
			this.initialized = false;
			if (this.PivotOffsetOnStart && this.mainPivotOffsetTransform == null)
			{
				this.UpdatePivotOffsetState();
			}
			if (!this.StartAfterTPose)
			{
				this.Init();
				return;
			}
			this.initAfterTPoseCounter = 0;
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x0002FC68 File Offset: 0x0002DE68
		internal void Update()
		{
			if (!this.initialized)
			{
				if (!this.StartAfterTPose)
				{
					this.updateSpineAnimator = false;
					return;
				}
				if (this.initAfterTPoseCounter <= 5)
				{
					this.initAfterTPoseCounter++;
					this.updateSpineAnimator = false;
					return;
				}
				this.Init();
			}
			if (this.OptimizeWithMesh != null && !this.OptimizeWithMesh.isVisible)
			{
				this.updateSpineAnimator = false;
				return;
			}
			if (this.SpineBones.Count == 0)
			{
				Debug.LogError("[SPINE ANIMATOR] No spine bones defined in " + base.name + " !");
				this.initialized = false;
				this.updateSpineAnimator = false;
				return;
			}
			if (this.BaseTransform == null)
			{
				this.BaseTransform = base.transform;
			}
			this.UpdateChainIndexHelperVariables();
			if (this.SpineAnimatorAmount <= 0.01f)
			{
				this.wasBlendedOut = true;
				this.updateSpineAnimator = false;
				return;
			}
			if (this.wasBlendedOut)
			{
				this.ReposeSpine();
				this.wasBlendedOut = false;
			}
			this.updateSpineAnimator = true;
			if (this.AnimatePhysics != FSpineAnimator.EFixedMode.None)
			{
				return;
			}
			this.PreCalibrateBones();
		}

		// Token: 0x0600104E RID: 4174 RVA: 0x0002FD74 File Offset: 0x0002DF74
		internal void FixedUpdate()
		{
			if (!this.updateSpineAnimator)
			{
				return;
			}
			if (this.AnimatePhysics != FSpineAnimator.EFixedMode.Basic)
			{
				return;
			}
			this.PreCalibrateBones();
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x0002FD90 File Offset: 0x0002DF90
		internal void LateUpdate()
		{
			if (!this.updateSpineAnimator)
			{
				return;
			}
			if (this.AnimatePhysics == FSpineAnimator.EFixedMode.Late)
			{
				if (!this.lateFixedIsRunning)
				{
					base.StartCoroutine(this.LateFixed());
				}
				if (!this.fixedAllow)
				{
					return;
				}
				this.fixedAllow = false;
			}
			else if (this.lateFixedIsRunning)
			{
				base.StopCoroutine(this.LateFixed());
				this.lateFixedIsRunning = false;
			}
			this.CalibrateBones();
			this.DeltaTimeCalculations();
			if (this.UpdateRate > 0f)
			{
				this.StableUpdateRateCalculations();
				this.unifiedDelta = this.delta;
				if (this.UseCorrections && this.ManualAffectChain)
				{
					if (this.updateLoops > 0)
					{
						this.PreMotionNoHead();
					}
					this.PreMotionHead();
				}
				this.RefreshReferencePose();
				this.BeginBaseBonesUpdate();
				for (int i = 0; i < this.updateLoops; i++)
				{
					this.BeginPhysicsUpdate();
					this.CalculateBonesCoordinates();
				}
				if (this.UseCorrections && !this.ManualAffectChain)
				{
					if (this.updateLoops > 0)
					{
						this.PostMotionNoHead();
					}
					this.PostMotionHead();
				}
			}
			else
			{
				this.RefreshReferencePose();
				this.PreMotionBoneOffsets();
				this.BeginPhysicsUpdate();
				this.BeginBaseBonesUpdate();
				this.CalculateBonesCoordinates();
				this.PostMotionBoneOffsets();
			}
			this.ApplyNewBonesCoordinates();
			this.EndUpdate();
		}

		// Token: 0x04000AED RID: 2797
		private bool collisionInitialized;

		// Token: 0x04000AEE RID: 2798
		private bool forceRefreshCollidersData;

		// Token: 0x04000AEF RID: 2799
		[FPD_Percentage(0f, 1f, false, true, "%", false)]
		[Tooltip("You can use this variable to blend intensity of spine animator motion over skeleton animation\n\nValue = 1: Animation with spine Animator motion\nValue = 0: Only skeleton animation")]
		public float SpineAnimatorAmount = 1f;

		// Token: 0x04000AF0 RID: 2800
		private Quaternion Rotate180 = Quaternion.Euler(0f, 180f, 0f);

		// Token: 0x04000AF1 RID: 2801
		private int initAfterTPoseCounter;

		// Token: 0x04000AF2 RID: 2802
		private bool lateFixedIsRunning;

		// Token: 0x04000AF3 RID: 2803
		private bool fixedAllow = true;

		// Token: 0x04000AF4 RID: 2804
		private bool chainReverseFlag;

		// Token: 0x04000AF5 RID: 2805
		public FSpineAnimator.EFSpineEditorCategory _Editor_Category;

		// Token: 0x04000AF6 RID: 2806
		public bool _Editor_PivotoffsetXYZ;

		// Token: 0x04000AF7 RID: 2807
		private int leadingBoneIndex;

		// Token: 0x04000AF8 RID: 2808
		private int chainIndexDirection = 1;

		// Token: 0x04000AF9 RID: 2809
		private int chainIndexOffset = 1;

		// Token: 0x04000AFA RID: 2810
		protected float delta = 0.016f;

		// Token: 0x04000AFB RID: 2811
		protected float unifiedDelta = 0.016f;

		// Token: 0x04000AFC RID: 2812
		protected float elapsedDeltaHelper;

		// Token: 0x04000AFD RID: 2813
		protected int updateLoops = 1;

		// Token: 0x04000AFE RID: 2814
		private bool initialized;

		// Token: 0x04000AFF RID: 2815
		private Vector3 previousPos;

		// Token: 0x04000B00 RID: 2816
		private bool wasBlendedOut;

		// Token: 0x04000B01 RID: 2817
		private List<FSpineBoneConnector> connectors;

		// Token: 0x04000B02 RID: 2818
		private float referenceDistance = 0.1f;

		// Token: 0x04000B03 RID: 2819
		public Vector3 ModelForwardAxis = Vector3.forward;

		// Token: 0x04000B04 RID: 2820
		public Vector3 ModelForwardAxisScaled = Vector3.forward;

		// Token: 0x04000B05 RID: 2821
		public Vector3 ModelUpAxis = Vector3.up;

		// Token: 0x04000B06 RID: 2822
		public Vector3 ModelUpAxisScaled = Vector3.up;

		// Token: 0x04000B07 RID: 2823
		internal Vector3 ModelRightAxis = Vector3.right;

		// Token: 0x04000B08 RID: 2824
		internal Vector3 ModelRightAxisScaled = Vector3.right;

		// Token: 0x04000B09 RID: 2825
		public List<FSpineAnimator.SpineBone> SpineBones;

		// Token: 0x04000B0A RID: 2826
		public List<Transform> SpineTransforms;

		// Token: 0x04000B0B RID: 2827
		private FSpineAnimator.HeadBone frontHead;

		// Token: 0x04000B0C RID: 2828
		private FSpineAnimator.HeadBone backHead;

		// Token: 0x04000B0D RID: 2829
		private FSpineAnimator.HeadBone headBone;

		// Token: 0x04000B0E RID: 2830
		[Tooltip("Main character object - by default it is game object to which Spine Animator is attached.\n\nYou can use it to control spine of character from different game object.")]
		public Transform BaseTransform;

		// Token: 0x04000B0F RID: 2831
		public Transform ForwardReference;

		// Token: 0x04000B10 RID: 2832
		[Tooltip("If your spine lead bone is in beggining of your hierarchy chain then toggle it.\n\nComponent's gizmos can help you out to define which bone should be leading (check head gizmo when you switch this toggle).")]
		public bool LastBoneLeading = true;

		// Token: 0x04000B11 RID: 2833
		[Tooltip("Sometimes spine chain can face in different direction than desired or you want your characters to move backward with spine motion.")]
		public bool ReverseForward;

		// Token: 0x04000B12 RID: 2834
		[Tooltip("If you're using 'Animate Physics' on animator you should set this variable to be enabled.")]
		public FSpineAnimator.EFixedMode AnimatePhysics;

		// Token: 0x04000B13 RID: 2835
		public Transform AnchorRoot;

		// Token: 0x04000B14 RID: 2836
		[Tooltip("Connecting lead bone position to given transform, useful when it is tail and you already animating spine with other Spine Animator component.")]
		public Transform HeadAnchor;

		// Token: 0x04000B15 RID: 2837
		[Tooltip("Letting head anchor to animate rotation")]
		public bool AnimateAnchor = true;

		// Token: 0x04000B16 RID: 2838
		[Tooltip("If you need to offset leading bone rotation.")]
		public Vector3 LeadBoneRotationOffset = Vector3.zero;

		// Token: 0x04000B17 RID: 2839
		[Tooltip("If Lead Bone Rotation Offset should affect reference pose or bone rotation")]
		public bool LeadBoneOffsetReference = true;

		// Token: 0x04000B18 RID: 2840
		[Tooltip("List of bone positioning/rotation fixers if using paws positioning with IK controlls disconnected out of arms/legs in the hierarchy")]
		public List<SpineAnimator_FixIKControlledBones> BonesFixers = new List<SpineAnimator_FixIKControlledBones>();

		// Token: 0x04000B19 RID: 2841
		[Tooltip("Useful when you use few spine animators and want to rely on animated position and rotation by other spine animator.")]
		public bool UpdateAsLast;

		// Token: 0x04000B1A RID: 2842
		public bool QueueToLastUpdate;

		// Token: 0x04000B1B RID: 2843
		[Tooltip("If corrections should affect spine chain children.")]
		public bool ManualAffectChain;

		// Token: 0x04000B1C RID: 2844
		[Tooltip("Often when you drop model to scene, it's initial pose is much different than animations, which causes problems, this toggle solves it at start.")]
		public bool StartAfterTPose = true;

		// Token: 0x04000B1D RID: 2845
		[Tooltip("If you want spine animator to stop computing when choosed mesh is not visible in any camera view (editor's scene camera is detecting it too)")]
		public Renderer OptimizeWithMesh;

		// Token: 0x04000B1E RID: 2846
		[Tooltip("Delta Time for Spine Animator calculations")]
		public FSpineAnimator.EFDeltaType DeltaType = FSpineAnimator.EFDeltaType.SafeDelta;

		// Token: 0x04000B1F RID: 2847
		[Tooltip("Making update rate stable for target rate.\nIf this value is = 0 then update rate is unlimited.")]
		public float UpdateRate;

		// Token: 0x04000B20 RID: 2848
		[Tooltip("In some cases you need to use chain corrections, it will cost a bit more in performance, not much but always.")]
		public bool UseCorrections;

		// Token: 0x04000B21 RID: 2849
		[Tooltip("Sometimes offsetting model's pivot position gives better results using spine animator, offset forward axis so front legs are in centrum and see the difference (generating additional transform inside hierarchy)")]
		public Vector3 MainPivotOffset = new Vector3(0f, 0f, 0f);

		// Token: 0x04000B22 RID: 2850
		[Tooltip("Generating offset runtime only, allows you to adjust it on prefabs on scene")]
		public bool PivotOffsetOnStart = true;

		// Token: 0x04000B23 RID: 2851
		[Range(0f, 1f)]
		[Tooltip("If animation of changing segments position should be smoothed - creating a little gumy effect.")]
		public float PosSmoother;

		// Token: 0x04000B24 RID: 2852
		[Range(0f, 1f)]
		[Tooltip("If animation of changing segments rotation should be smoothed - making it more soft, but don't overuse it!")]
		public float RotSmoother;

		// Token: 0x04000B25 RID: 2853
		[Range(0f, 1f)]
		[Tooltip("We stretching segments to bigger value than bones are by default to create some extra effect which looks good but sometimes it can stretch to much if you using position smoothing, you can adjust it here.")]
		public float MaxStretching = 1f;

		// Token: 0x04000B26 RID: 2854
		[Tooltip("Making algorithm referencing back to static rotation if value = 0f | at 1 motion have more range and is more slithery.")]
		[Range(0f, 1f)]
		public float Slithery = 1f;

		// Token: 0x04000B27 RID: 2855
		[Range(1f, 91f)]
		[Tooltip("Limiting rotation angle difference between each segment of spine.")]
		public float AngleLimit = 40f;

		// Token: 0x04000B28 RID: 2856
		[Range(0f, 1f)]
		[Tooltip("Smoothing how fast limiting should make segments go back to marginal pose.")]
		public float LimitSmoother = 0.35f;

		// Token: 0x04000B29 RID: 2857
		[Range(0f, 15f)]
		[Tooltip("How fast spine should be rotated to straight pose when your character moves.")]
		public float StraightenSpeed = 7.5f;

		// Token: 0x04000B2A RID: 2858
		public bool TurboStraighten;

		// Token: 0x04000B2B RID: 2859
		[Tooltip("Spine going back to straight position constantly with choosed speed intensity.")]
		[Range(0f, 1f)]
		public float GoBackSpeed;

		// Token: 0x04000B2C RID: 2860
		[Tooltip("Elastic spring effect good for tails to make them more 'meaty'.")]
		[Range(0f, 1f)]
		public float Springiness;

		// Token: 0x04000B2D RID: 2861
		[Tooltip("How much effect on spine chain should have character movement.")]
		[Range(0f, 1f)]
		public float MotionInfluence = 1f;

		// Token: 0x04000B2E RID: 2862
		[Tooltip("Useful when your creature jumps on moving platform, so when platform moves spine is not reacting, by default world space is used (null).")]
		public Transform MotionSpace;

		// Token: 0x04000B2F RID: 2863
		[SerializeField]
		[HideInInspector]
		private Transform mainPivotOffsetTransform;

		// Token: 0x04000B30 RID: 2864
		[Tooltip("<! Most models can not need this !> Offset for bones rotations, thanks to that animation is able to rotate to segments in a correct way, like from center of mass.")]
		public Vector3 SegmentsPivotOffset = new Vector3(0f, 0f, 0f);

		// Token: 0x04000B31 RID: 2865
		[Tooltip("Multiplies distance value between bones segments - can be useful for use with humanoid skeletons")]
		public float DistancesMultiplier = 1f;

		// Token: 0x04000B32 RID: 2866
		[Tooltip("Pushing segments in world direction (should have included ground collider to collide with).")]
		public Vector3 GravityPower = Vector3.zero;

		// Token: 0x04000B33 RID: 2867
		protected Vector3 gravityScale = Vector3.zero;

		// Token: 0x04000B34 RID: 2868
		[Tooltip("[Experimental] Using some simple calculations to make spine bend on colliders.")]
		public bool UseCollisions;

		// Token: 0x04000B35 RID: 2869
		public List<Collider> IncludedColliders;

		// Token: 0x04000B36 RID: 2870
		protected List<FImp_ColliderData_Base> IncludedCollidersData;

		// Token: 0x04000B37 RID: 2871
		protected List<FImp_ColliderData_Base> CollidersDataToCheck;

		// Token: 0x04000B38 RID: 2872
		[Tooltip("If disabled Colliders can be offsetted a bit in wrong way - check pink spheres in scene view (playmode, with true positions disabled colliders are fitting to stiff reference pose) - but it gives more stable collision projection! But to avoid stuttery you can increase position smoothing.")]
		public bool UseTruePosition;

		// Token: 0x04000B39 RID: 2873
		public Vector3 OffsetAllColliders = Vector3.zero;

		// Token: 0x04000B3A RID: 2874
		public AnimationCurve CollidersScale = AnimationCurve.Linear(0f, 1f, 1f, 1f);

		// Token: 0x04000B3B RID: 2875
		public float CollidersScaleMul = 6.5f;

		// Token: 0x04000B3C RID: 2876
		[Range(0f, 1f)]
		public float DifferenceScaleFactor;

		// Token: 0x04000B3D RID: 2877
		[Tooltip("If you want to continue checking collision if segment collides with one collider (very useful for example when you using gravity power with ground)")]
		public bool DetailedCollision = true;

		// Token: 0x04000B3E RID: 2878
		[SerializeField]
		[HideInInspector]
		private bool _CheckedPivot;

		// Token: 0x04000B3F RID: 2879
		private bool updateSpineAnimator;

		// Token: 0x020002AA RID: 682
		public enum EFSpineEditorCategory
		{
			// Token: 0x04000D9C RID: 3484
			Setup,
			// Token: 0x04000D9D RID: 3485
			Tweak,
			// Token: 0x04000D9E RID: 3486
			Adjust,
			// Token: 0x04000D9F RID: 3487
			Physical
		}

		// Token: 0x020002AB RID: 683
		public enum EFDeltaType
		{
			// Token: 0x04000DA1 RID: 3489
			DeltaTime,
			// Token: 0x04000DA2 RID: 3490
			SmoothDeltaTime,
			// Token: 0x04000DA3 RID: 3491
			UnscaledDeltaTime,
			// Token: 0x04000DA4 RID: 3492
			FixedDeltaTime,
			// Token: 0x04000DA5 RID: 3493
			SafeDelta
		}

		// Token: 0x020002AC RID: 684
		public enum EParamChange
		{
			// Token: 0x04000DA7 RID: 3495
			GoBackSpeed,
			// Token: 0x04000DA8 RID: 3496
			SpineAnimatorAmount,
			// Token: 0x04000DA9 RID: 3497
			AngleLimit,
			// Token: 0x04000DAA RID: 3498
			StraightenSpeed,
			// Token: 0x04000DAB RID: 3499
			PositionSmoother,
			// Token: 0x04000DAC RID: 3500
			RotationSmoother
		}

		// Token: 0x020002AD RID: 685
		public class HeadBone
		{
			// Token: 0x170000DA RID: 218
			// (get) Token: 0x06001318 RID: 4888 RVA: 0x0003972C File Offset: 0x0003792C
			// (set) Token: 0x06001319 RID: 4889 RVA: 0x00039734 File Offset: 0x00037934
			public Vector3 InitialLocalPosition { get; private set; }

			// Token: 0x170000DB RID: 219
			// (get) Token: 0x0600131A RID: 4890 RVA: 0x0003973D File Offset: 0x0003793D
			// (set) Token: 0x0600131B RID: 4891 RVA: 0x00039745 File Offset: 0x00037945
			public Quaternion InitialLocalRotation { get; private set; }

			// Token: 0x0600131C RID: 4892 RVA: 0x0003974E File Offset: 0x0003794E
			public HeadBone(Transform t)
			{
				this.transform = t;
			}

			// Token: 0x0600131D RID: 4893 RVA: 0x0003975D File Offset: 0x0003795D
			public void PrepareBone(Transform baseTransform, List<FSpineAnimator.SpineBone> bones, int index)
			{
				this.TakePoseSnapshot(baseTransform, bones, index);
				this.InitialLocalPosition = this.transform.localPosition;
				this.InitialLocalRotation = this.transform.localRotation;
			}

			// Token: 0x0600131E RID: 4894 RVA: 0x0003978A File Offset: 0x0003798A
			internal Quaternion GetLocalRotationDiff()
			{
				return this.transform.rotation * Quaternion.Inverse(this.snapshotPoseLocalRotation);
			}

			// Token: 0x0600131F RID: 4895 RVA: 0x000397A7 File Offset: 0x000379A7
			public void SetCoordsForFrameForward()
			{
				this.SnapshotPosition = this.baseTransform.TransformPoint(this.snapshotPoseBaseTrSpacePosition);
				this.SnapshotRotation = this.baseTransform.rotation * this.snapshotPoseBaseTrSpaceRotationF;
			}

			// Token: 0x06001320 RID: 4896 RVA: 0x000397DC File Offset: 0x000379DC
			public void SetCoordsForFrameBackward()
			{
				this.SnapshotPosition = this.baseTransform.TransformPoint(this.snapshotPoseBaseTrSpacePosition);
				this.SnapshotRotation = this.baseTransform.rotation * this.snapshotPoseBaseTrSpaceRotationB;
			}

			// Token: 0x06001321 RID: 4897 RVA: 0x00039814 File Offset: 0x00037A14
			public void TakePoseSnapshot(Transform targetSpace, List<FSpineAnimator.SpineBone> bones, int index)
			{
				this.baseTransform = targetSpace;
				this.snapshotPoseBaseTrSpacePosition = targetSpace.InverseTransformPoint(this.transform.position);
				Vector3 vector2;
				Vector3 vector3;
				if (index == bones.Count - 1)
				{
					Vector3 vector = targetSpace.InverseTransformPoint(this.transform.position) - targetSpace.InverseTransformPoint(bones[index - 1].transform.position);
					vector2 = this.snapshotPoseBaseTrSpacePosition + vector;
					vector3 = targetSpace.InverseTransformPoint(bones[index - 1].transform.position);
				}
				else if (index == 0)
				{
					vector2 = targetSpace.InverseTransformPoint(bones[index + 1].transform.position);
					Vector3 vector4 = targetSpace.InverseTransformPoint(this.transform.position) - targetSpace.InverseTransformPoint(bones[index + 1].transform.position);
					vector3 = this.snapshotPoseBaseTrSpacePosition + vector4;
				}
				else
				{
					vector2 = targetSpace.InverseTransformPoint(bones[index + 1].transform.position);
					vector3 = targetSpace.InverseTransformPoint(bones[index - 1].transform.position);
				}
				this.snapshotPoseBaseTrSpaceRotationF = Quaternion.Inverse(targetSpace.rotation) * Quaternion.LookRotation(vector2 - this.snapshotPoseBaseTrSpacePosition);
				this.snapshotPoseBaseTrSpaceRotationB = Quaternion.Inverse(targetSpace.rotation) * Quaternion.LookRotation(vector3 - this.snapshotPoseBaseTrSpacePosition);
				this.snapshotPoseLocalRotation = Quaternion.Inverse(targetSpace.rotation) * this.transform.rotation;
			}

			// Token: 0x04000DAD RID: 3501
			public Transform baseTransform;

			// Token: 0x04000DAE RID: 3502
			public Transform transform;

			// Token: 0x04000DB1 RID: 3505
			private Vector3 snapshotPoseBaseTrSpacePosition;

			// Token: 0x04000DB2 RID: 3506
			public Vector3 SnapshotPosition;

			// Token: 0x04000DB3 RID: 3507
			private Quaternion snapshotPoseBaseTrSpaceRotationF;

			// Token: 0x04000DB4 RID: 3508
			private Quaternion snapshotPoseBaseTrSpaceRotationB;

			// Token: 0x04000DB5 RID: 3509
			public Quaternion snapshotPoseLocalRotation;

			// Token: 0x04000DB6 RID: 3510
			public Quaternion SnapshotRotation;
		}

		// Token: 0x020002AE RID: 686
		[Serializable]
		public class SpineBone
		{
			// Token: 0x170000DC RID: 220
			// (get) Token: 0x06001322 RID: 4898 RVA: 0x000399A5 File Offset: 0x00037BA5
			// (set) Token: 0x06001323 RID: 4899 RVA: 0x000399AD File Offset: 0x00037BAD
			public float BoneLength { get; private set; }

			// Token: 0x170000DD RID: 221
			// (get) Token: 0x06001324 RID: 4900 RVA: 0x000399B6 File Offset: 0x00037BB6
			// (set) Token: 0x06001325 RID: 4901 RVA: 0x000399BE File Offset: 0x00037BBE
			public Vector3 BoneLocalOffset { get; private set; }

			// Token: 0x170000DE RID: 222
			// (get) Token: 0x06001326 RID: 4902 RVA: 0x000399C7 File Offset: 0x00037BC7
			// (set) Token: 0x06001327 RID: 4903 RVA: 0x000399CF File Offset: 0x00037BCF
			public Vector3 InitialLocalPosition { get; private set; }

			// Token: 0x170000DF RID: 223
			// (get) Token: 0x06001328 RID: 4904 RVA: 0x000399D8 File Offset: 0x00037BD8
			// (set) Token: 0x06001329 RID: 4905 RVA: 0x000399E0 File Offset: 0x00037BE0
			public Quaternion InitialLocalRotation { get; private set; }

			// Token: 0x0600132A RID: 4906 RVA: 0x000399E9 File Offset: 0x00037BE9
			public void UpdateReferencePosition(Vector3 pos)
			{
				this.PreviousReferencePosition = this.ReferencePosition;
				this.ReferencePosition = pos;
			}

			// Token: 0x0600132B RID: 4907 RVA: 0x00039A00 File Offset: 0x00037C00
			public void ZeroKeyframeCheck()
			{
				if (this.lastFinalLocalRotation.QIsSame(this.transform.localRotation))
				{
					this.transform.localRotation = this.lastKeyframeRotation;
				}
				else
				{
					this.lastKeyframeRotation = this.transform.localRotation;
				}
				if (this.lastFinalLocalPosition.VIsSame(this.transform.localPosition))
				{
					this.transform.localPosition = this.lastKeyframePosition;
					return;
				}
				this.lastKeyframePosition = this.transform.localPosition;
			}

			// Token: 0x0600132C RID: 4908 RVA: 0x00039A84 File Offset: 0x00037C84
			public void RefreshFinalLocalPose()
			{
				this.lastFinalLocalPosition = this.transform.localPosition;
				this.lastFinalLocalRotation = this.transform.localRotation;
			}

			// Token: 0x0600132D RID: 4909 RVA: 0x00039AA8 File Offset: 0x00037CA8
			public SpineBone(Transform t)
			{
				this.transform = t;
				this.ManualPosOffset = Vector3.zero;
				this.ColliderOffset = Vector3.zero;
				this.Collide = true;
				this.CollisionRadius = 1f;
			}

			// Token: 0x0600132E RID: 4910 RVA: 0x00039B28 File Offset: 0x00037D28
			public void PrepareBone(Transform baseTransform, List<FSpineAnimator.SpineBone> bones, int index)
			{
				this.InitialLocalPosition = this.transform.localPosition;
				this.InitialLocalRotation = this.transform.localRotation;
				Vector3 vector;
				if (index == bones.Count - 1)
				{
					vector = bones[index - 1].transform.position;
				}
				else
				{
					vector = bones[index + 1].transform.position;
				}
				if (index == 0)
				{
					vector = bones[index + 1].transform.position;
				}
				else
				{
					vector = bones[index - 1].transform.position;
				}
				if (Vector3.Distance(baseTransform.InverseTransformPoint(vector), baseTransform.InverseTransformPoint(bones[index].transform.position)) < 0.01f)
				{
					int num = index + 2;
					if (num < bones.Count)
					{
						this.DefaultForward = this.transform.InverseTransformPoint(bones[num].transform.position);
					}
					else
					{
						this.DefaultForward = this.transform.InverseTransformPoint(vector - baseTransform.position);
					}
				}
				else
				{
					this.DefaultForward = this.transform.InverseTransformPoint(vector);
				}
				this.boneLengthB = (baseTransform.InverseTransformPoint(this.transform.position) - baseTransform.InverseTransformPoint(vector)).magnitude;
				this.boneLocalOffsetB = baseTransform.InverseTransformPoint(vector);
				this.boneLengthF = (baseTransform.InverseTransformPoint(this.transform.position) - baseTransform.InverseTransformPoint(vector)).magnitude;
				this.boneLocalOffsetF = baseTransform.InverseTransformPoint(vector);
				if (this.ManualPosOffset.sqrMagnitude == 0f)
				{
					this.ManualPosOffset = Vector3.zero;
				}
				if (this.ManualRotOffset.eulerAngles.sqrMagnitude == 0f)
				{
					this.ManualRotOffset = Quaternion.identity;
				}
				this.SetDistanceForFrameForward();
				this.PrepareAxes(baseTransform, bones, index);
			}

			// Token: 0x0600132F RID: 4911 RVA: 0x00039D06 File Offset: 0x00037F06
			public void SetDistanceForFrameForward()
			{
				this.BoneLength = this.boneLengthF;
				this.BoneLocalOffset = this.boneLocalOffsetF;
			}

			// Token: 0x06001330 RID: 4912 RVA: 0x00039D20 File Offset: 0x00037F20
			public void SetDistanceForFrameBackward()
			{
				this.BoneLength = this.boneLengthB;
				this.BoneLocalOffset = this.boneLocalOffsetB;
			}

			// Token: 0x06001331 RID: 4913 RVA: 0x00039D3A File Offset: 0x00037F3A
			public float GetUnscalledBoneLength()
			{
				if (this.boneLengthF > this.boneLengthB)
				{
					return this.boneLengthF;
				}
				return this.boneLengthB;
			}

			// Token: 0x06001332 RID: 4914 RVA: 0x00039D58 File Offset: 0x00037F58
			private void PrepareAxes(Transform baseTransform, List<FSpineAnimator.SpineBone> bonesList, int index)
			{
				Transform transform;
				Vector3 vector;
				Vector3 vector2;
				if (index == bonesList.Count - 1)
				{
					if (this.transform.childCount == 1)
					{
						transform = this.transform;
						Transform child = this.transform.GetChild(0);
						vector = transform.position;
						vector2 = child.position;
					}
					else
					{
						transform = this.transform;
						Transform transform2 = this.transform;
						vector = bonesList[index - 1].transform.position;
						vector2 = this.transform.position;
					}
				}
				else
				{
					transform = this.transform;
					Transform transform3 = bonesList[index + 1].transform;
					vector = transform.position;
					vector2 = transform3.position;
				}
				Vector3 vector3 = transform.InverseTransformDirection(vector2) - transform.InverseTransformDirection(vector);
				Vector3 normalized = Vector3.ProjectOnPlane(baseTransform.up, this.transform.TransformDirection(vector3).normalized).normalized;
				Vector3 vector4 = transform.InverseTransformDirection(vector + normalized) - transform.InverseTransformDirection(vector);
				Vector3 vector5 = Vector3.Cross(this.transform.TransformDirection(vector3), this.transform.TransformDirection(vector4));
				this.right = (transform.InverseTransformDirection(vector + vector5) - transform.InverseTransformDirection(vector)).normalized;
				this.up = vector4.normalized;
				this.forward = vector3.normalized;
			}

			// Token: 0x06001333 RID: 4915 RVA: 0x00039EB0 File Offset: 0x000380B0
			internal void CalculateDifferencePose(Vector3 upAxis, Vector3 rightAxis)
			{
				this.HelperDiffPosition = this.ProceduralPosition - this.ReferencePosition;
				Quaternion quaternion = this.ProceduralRotation * Quaternion.FromToRotation(this.up, upAxis) * Quaternion.FromToRotation(this.right, rightAxis);
				Quaternion quaternion2 = this.ReferenceRotation * Quaternion.FromToRotation(this.up, upAxis) * Quaternion.FromToRotation(this.right, rightAxis);
				this.HelperDiffRoation = quaternion * Quaternion.Inverse(quaternion2);
			}

			// Token: 0x06001334 RID: 4916 RVA: 0x00039F38 File Offset: 0x00038138
			internal void ApplyDifferencePose()
			{
				this.FinalPosition = this.transform.position + this.HelperDiffPosition;
				this.FinalRotation = this.HelperDiffRoation * this.transform.rotation;
			}

			// Token: 0x06001335 RID: 4917 RVA: 0x00039F72 File Offset: 0x00038172
			public void Editor_SetLength(float length)
			{
				if (!Application.isPlaying)
				{
					this.BoneLength = length;
				}
			}

			// Token: 0x06001336 RID: 4918 RVA: 0x00039F82 File Offset: 0x00038182
			public float GetCollisionRadiusScaled()
			{
				return this.CollisionRadius * this.transform.lossyScale.x;
			}

			// Token: 0x04000DB7 RID: 3511
			public Transform transform;

			// Token: 0x04000DB8 RID: 3512
			public Vector3 ProceduralPosition;

			// Token: 0x04000DB9 RID: 3513
			public Quaternion ProceduralRotation;

			// Token: 0x04000DBA RID: 3514
			public Vector3 HelperDiffPosition;

			// Token: 0x04000DBB RID: 3515
			public Quaternion HelperDiffRoation;

			// Token: 0x04000DBC RID: 3516
			public Vector3 PreviousPosition;

			// Token: 0x04000DBD RID: 3517
			public Vector3 DefaultForward;

			// Token: 0x04000DBE RID: 3518
			public float StraightenFactor;

			// Token: 0x04000DBF RID: 3519
			public float TargetStraightenFactor;

			// Token: 0x04000DC1 RID: 3521
			private float boneLengthB = 0.1f;

			// Token: 0x04000DC2 RID: 3522
			private float boneLengthF = 0.1f;

			// Token: 0x04000DC4 RID: 3524
			private Vector3 boneLocalOffsetB;

			// Token: 0x04000DC5 RID: 3525
			private Vector3 boneLocalOffsetF;

			// Token: 0x04000DC6 RID: 3526
			public float MotionWeight = 1f;

			// Token: 0x04000DC7 RID: 3527
			public Quaternion FinalRotation;

			// Token: 0x04000DC8 RID: 3528
			public Vector3 FinalPosition;

			// Token: 0x04000DC9 RID: 3529
			public Vector3 ManualPosOffset;

			// Token: 0x04000DCA RID: 3530
			public Quaternion ManualRotOffset;

			// Token: 0x04000DCD RID: 3533
			public Vector3 ReferencePosition;

			// Token: 0x04000DCE RID: 3534
			public Vector3 PreviousReferencePosition;

			// Token: 0x04000DCF RID: 3535
			public Quaternion ReferenceRotation;

			// Token: 0x04000DD0 RID: 3536
			private Quaternion lastKeyframeRotation;

			// Token: 0x04000DD1 RID: 3537
			private Vector3 lastKeyframePosition;

			// Token: 0x04000DD2 RID: 3538
			private Vector3 lastFinalLocalPosition;

			// Token: 0x04000DD3 RID: 3539
			private Quaternion lastFinalLocalRotation;

			// Token: 0x04000DD4 RID: 3540
			public Vector3 forward;

			// Token: 0x04000DD5 RID: 3541
			public Vector3 right;

			// Token: 0x04000DD6 RID: 3542
			public Vector3 up;

			// Token: 0x04000DD7 RID: 3543
			public bool Collide = true;

			// Token: 0x04000DD8 RID: 3544
			public float CollisionRadius = 1f;

			// Token: 0x04000DD9 RID: 3545
			public Vector3 ColliderOffset = Vector3.zero;
		}

		// Token: 0x020002AF RID: 687
		public enum EFixedMode
		{
			// Token: 0x04000DDB RID: 3547
			None,
			// Token: 0x04000DDC RID: 3548
			Basic,
			// Token: 0x04000DDD RID: 3549
			Late
		}
	}
}
