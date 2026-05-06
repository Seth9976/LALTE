using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200015F RID: 351
public class RotatingFloorTilePuzzle : RoomPuzzleLogicShared, IRoomPuzzleLogic
{
	// Token: 0x06001144 RID: 4420 RVA: 0x0008DD24 File Offset: 0x0008BF24
	public void Init(RoomParent hRoom)
	{
		for (int i = 0; i < this.autoSizeColliders.Count; i++)
		{
			if (this.autoSizeColliders[i] != null)
			{
				RotatingFloorTilePuzzle.AutoSizeCollider autoSizeCollider = new RotatingFloorTilePuzzle.AutoSizeCollider();
				autoSizeCollider.hCollider = this.autoSizeColliders[i];
				autoSizeCollider.hTransform = autoSizeCollider.hCollider.transform;
				autoSizeCollider.vInitialSize = autoSizeCollider.hTransform.localScale;
				autoSizeCollider.vMinimumSize = autoSizeCollider.vInitialSize;
				RotatingFloorTilePuzzle.AutoSizeCollider autoSizeCollider2 = autoSizeCollider;
				autoSizeCollider2.vMinimumSize.x = autoSizeCollider2.vMinimumSize.x - 0.5f;
				RotatingFloorTilePuzzle.AutoSizeCollider autoSizeCollider3 = autoSizeCollider;
				autoSizeCollider3.vMinimumSize.z = autoSizeCollider3.vMinimumSize.z - 0.5f;
				this.m_hActiveColliders.Add(autoSizeCollider);
			}
		}
	}

	// Token: 0x06001145 RID: 4421 RVA: 0x0008DDDC File Offset: 0x0008BFDC
	public void OnReset()
	{
		base.SharedRoomPuzzleReset();
		this.m_bAutoAdjustPending = false;
		this.m_bAutoAdjustComplete = false;
		this.m_fAutoAdjustTimer = float.MaxValue;
		this.m_vAutoAdjustOffset = Vector3.zero;
		this.m_vAutoAdjustStartPos = Vector3.zero;
		for (int i = 0; i < this.m_hActiveColliders.Count; i++)
		{
			RotatingFloorTilePuzzle.AutoSizeCollider autoSizeCollider = this.m_hActiveColliders[i];
			autoSizeCollider.bAutoSizeInProgress = false;
			autoSizeCollider.hTransform.localScale = autoSizeCollider.vInitialSize;
		}
	}

	// Token: 0x06001146 RID: 4422 RVA: 0x0008DE5C File Offset: 0x0008C05C
	public void OnActivate()
	{
		base.SharedRoomPuzzleActivate();
		this.m_bAutoAdjustPending = false;
		this.m_bAutoAdjustComplete = false;
		this.m_fAutoAdjustTimer = float.MaxValue;
		this.m_vAutoAdjustOffset = Vector3.zero;
		this.m_vAutoAdjustStartPos = Vector3.zero;
		for (int i = 0; i < this.m_hActiveColliders.Count; i++)
		{
			RotatingFloorTilePuzzle.AutoSizeCollider autoSizeCollider = this.m_hActiveColliders[i];
			autoSizeCollider.bAutoSizeInProgress = false;
			autoSizeCollider.hTransform.localScale = autoSizeCollider.vInitialSize;
		}
	}

	// Token: 0x06001147 RID: 4423 RVA: 0x0008DED9 File Offset: 0x0008C0D9
	public void OnDeactivate()
	{
		base.SharedRoomPuzzleDeactivate();
	}

	// Token: 0x06001148 RID: 4424 RVA: 0x0008DEE4 File Offset: 0x0008C0E4
	public void OnUpdate(float fDeltaTime)
	{
		if (this.rotateObject == null || this.m_hActiveColliders.Count == 0)
		{
			return;
		}
		if (FuzzyGameState.LoreleiState.l_hLoreleiInput.IsAnalogInputAllowed())
		{
			if (!this.m_bAutoAdjustPending)
			{
				for (int i = 0; i < this.m_hActiveColliders.Count; i++)
				{
					this.m_hActiveColliders[i].hCollider.enabled = true;
				}
			}
			this.m_bAutoAdjustPending = true;
			return;
		}
		if (this.m_bAutoAdjustPending)
		{
			if (!FuzzyGameState.LoreleiState.l_bIsMoving)
			{
				this.m_bAutoAdjustPending = false;
				this.m_bAutoAdjustComplete = false;
				this.m_fAutoAdjustTimer = 0f;
				this.m_vAutoAdjustOffset = Vector3.zero;
				this.m_vAutoAdjustStartPos = FuzzyGameState.LoreleiState.l_vPosition;
				for (int j = 0; j < this.m_hActiveColliders.Count; j++)
				{
					RotatingFloorTilePuzzle.AutoSizeCollider autoSizeCollider = this.m_hActiveColliders[j];
					Vector3 vector = this.rotateObject.transform.position + this.rotateObject.transform.right * ((j % 2 == 0) ? 1f : (-1f));
					Vector3 forward = this.rotateObject.transform.forward;
					autoSizeCollider.hPlane.SetNormalAndPosition(forward, vector);
					float num = 0f;
					float distanceToPoint = autoSizeCollider.hPlane.GetDistanceToPoint(FuzzyGameState.LoreleiState.l_vPosition);
					Vector3 vector2 = this.rotateObject.transform.position + this.rotateObject.transform.right * ((j % 2 == 0) ? 1f : (-1f));
					Vector3 right = this.rotateObject.transform.right;
					autoSizeCollider.hPlane.SetNormalAndPosition(right, vector2);
					float num2 = 0f;
					float distanceToPoint2 = autoSizeCollider.hPlane.GetDistanceToPoint(FuzzyGameState.LoreleiState.l_vPosition);
					if (Mathf.Abs(distanceToPoint2) <= autoSizeCollider.vInitialSize.z * 0.5f && Mathf.Abs(distanceToPoint) < autoSizeCollider.vInitialSize.x * 0.5f + 0.25f + 0.04f)
					{
						num = autoSizeCollider.vInitialSize.x * 0.5f + 0.25f + 0.04f - Mathf.Abs(distanceToPoint);
					}
					if (Mathf.Abs(distanceToPoint) <= autoSizeCollider.vInitialSize.x * 0.5f && Mathf.Abs(distanceToPoint2) < autoSizeCollider.vInitialSize.z * 0.5f + 0.25f + 0.04f)
					{
						num2 = autoSizeCollider.vInitialSize.z * 0.5f + 0.25f + 0.04f - Mathf.Abs(distanceToPoint2);
					}
					if (num > 0f && num2 > 0f)
					{
						if (num < num2)
						{
							this.m_vAutoAdjustOffset += forward * num * Mathf.Sign(distanceToPoint);
						}
						else
						{
							this.m_vAutoAdjustOffset += right * num2 * Mathf.Sign(distanceToPoint2);
						}
					}
					else
					{
						this.m_vAutoAdjustOffset += forward * num * Mathf.Sign(distanceToPoint);
						this.m_vAutoAdjustOffset += right * num2 * Mathf.Sign(distanceToPoint2);
					}
					autoSizeCollider.hCollider.enabled = false;
				}
				if (this.m_vAutoAdjustOffset.magnitude > this.adjustAnimMinDistance)
				{
					if (this.m_vAutoAdjustOffset.magnitude < 0.29f)
					{
						this.m_vAutoAdjustOffset = this.m_vAutoAdjustOffset.normalized * 0.29f;
					}
					int num3 = Mathf.Clamp((int)((Vector3.SignedAngle(FuzzyGameState.LoreleiState.l_vForward, this.m_vAutoAdjustOffset, Vector3.up) + 180f) / 22.5f), 0, 15);
					Animator animator = FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetAnimator();
					if (num3 == 0 || num3 == 15)
					{
						animator.CrossFadeInFixedTime("SmallStepBack", 0.1f, 0);
						return;
					}
					switch ((num3 - 1) / 2)
					{
					case 0:
						animator.CrossFadeInFixedTime("SmallStepBackLeft", 0.1f, 0);
						return;
					case 1:
						animator.CrossFadeInFixedTime("SmallStepLeft", 0.1f, 0);
						return;
					case 2:
						animator.CrossFadeInFixedTime("SmallStepForwardLeft", 0.1f, 0);
						return;
					case 3:
						animator.CrossFadeInFixedTime("SmallStepForward", 0.1f, 0);
						return;
					case 4:
						animator.CrossFadeInFixedTime("SmallStepForwardRight", 0.1f, 0);
						return;
					case 5:
						animator.CrossFadeInFixedTime("SmallStepRight", 0.1f, 0);
						return;
					case 6:
						animator.CrossFadeInFixedTime("SmallStepBackRight", 0.1f, 0);
						return;
					default:
						return;
					}
				}
			}
		}
		else if (!this.m_bAutoAdjustComplete)
		{
			this.m_fAutoAdjustTimer += fDeltaTime;
			if (this.m_fAutoAdjustTimer < this.autoAdjustDuration)
			{
				Vector3 vector3 = Vector3.Lerp(this.m_vAutoAdjustStartPos, this.m_vAutoAdjustStartPos + this.m_vAutoAdjustOffset, this.autoAdjustPosition.Evaluate(this.m_fAutoAdjustTimer / Mathf.Max(this.autoAdjustDuration, Mathf.Epsilon)));
				FuzzyGameState.LoreleiState.l_hLoreleiInstance.MoveToPosition(vector3);
				return;
			}
			this.m_bAutoAdjustComplete = true;
			FuzzyGameState.LoreleiState.l_hLoreleiInstance.MoveToPosition(this.m_vAutoAdjustStartPos + this.m_vAutoAdjustOffset);
		}
	}

	// Token: 0x04001414 RID: 5140
	public GameObject rotateObject;

	// Token: 0x04001415 RID: 5141
	public List<BoxCollider> autoSizeColliders = new List<BoxCollider>();

	// Token: 0x04001416 RID: 5142
	[Space(10f)]
	public float autoAdjustDuration = 1.2f;

	// Token: 0x04001417 RID: 5143
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve autoAdjustPosition = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04001418 RID: 5144
	[Space(10f)]
	public float adjustAnimMinDistance = 0.04f;

	// Token: 0x04001419 RID: 5145
	private const float LORELEI_RADIUS = 0.25f;

	// Token: 0x0400141A RID: 5146
	private const float LORELEI_SKINWIDTH = 0.04f;

	// Token: 0x0400141B RID: 5147
	private bool m_bAutoAdjustPending;

	// Token: 0x0400141C RID: 5148
	private bool m_bAutoAdjustComplete;

	// Token: 0x0400141D RID: 5149
	private float m_fAutoAdjustTimer = float.MaxValue;

	// Token: 0x0400141E RID: 5150
	private Vector3 m_vAutoAdjustOffset = Vector3.zero;

	// Token: 0x0400141F RID: 5151
	private Vector3 m_vAutoAdjustStartPos = Vector3.zero;

	// Token: 0x04001420 RID: 5152
	private List<RotatingFloorTilePuzzle.AutoSizeCollider> m_hActiveColliders = new List<RotatingFloorTilePuzzle.AutoSizeCollider>();

	// Token: 0x020003F2 RID: 1010
	private class AutoSizeCollider
	{
		// Token: 0x040028F5 RID: 10485
		public Plane hPlane;

		// Token: 0x040028F6 RID: 10486
		public Transform hTransform;

		// Token: 0x040028F7 RID: 10487
		public BoxCollider hCollider;

		// Token: 0x040028F8 RID: 10488
		public bool bAutoSizeInProgress;

		// Token: 0x040028F9 RID: 10489
		public Vector3 vInitialSize = Vector3.zero;

		// Token: 0x040028FA RID: 10490
		public Vector3 vMinimumSize = Vector3.zero;
	}
}
