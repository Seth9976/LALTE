using System;
using UnityEngine;

// Token: 0x020000C7 RID: 199
public class CCTVCameraProp : MonoBehaviour
{
	// Token: 0x0600096C RID: 2412 RVA: 0x000423FC File Offset: 0x000405FC
	public void Init(RoomParent hRoomParent)
	{
		this.m_hTransform = base.transform;
		this.m_hRoomParent = hRoomParent;
		if (this.falloffCurve == null || this.falloffCurve.length == 0)
		{
			SGAudioSettings audioSettings = LevelConfig.Active.audioSettings;
			if (audioSettings.roomAudioDefaultFalloff != null && audioSettings.roomAudioDefaultFalloff.length > 0)
			{
				this.falloffCurve = new AnimationCurve(audioSettings.roomAudioDefaultFalloff.keys);
			}
			else
			{
				this.falloffCurve = new AnimationCurve(new Keyframe[]
				{
					new Keyframe(0f, 1f)
				});
			}
		}
		if (this.m_hRoomParent != null)
		{
			RoomParent hRoomParent2 = this.m_hRoomParent;
			hRoomParent2.OnResetCallback = (RoomParent.ResetCallback)Delegate.Combine(hRoomParent2.OnResetCallback, new RoomParent.ResetCallback(this.OnReset));
			RoomParent hRoomParent3 = this.m_hRoomParent;
			hRoomParent3.OnUpdateCallback = (RoomParent.UpdateCallback)Delegate.Combine(hRoomParent3.OnUpdateCallback, new RoomParent.UpdateCallback(this.OnUpdate));
			RoomParent hRoomParent4 = this.m_hRoomParent;
			hRoomParent4.OnEnterRoomCallback = (RoomParent.EnterRoomCallback)Delegate.Combine(hRoomParent4.OnEnterRoomCallback, new RoomParent.EnterRoomCallback(this.OnEnterRoom));
			RoomParent hRoomParent5 = this.m_hRoomParent;
			hRoomParent5.OnLeaveRoomCallback = (RoomParent.LeaveRoomCallback)Delegate.Combine(hRoomParent5.OnLeaveRoomCallback, new RoomParent.LeaveRoomCallback(this.OnLeaveRoom));
			RoomParent hRoomParent6 = this.m_hRoomParent;
			hRoomParent6.OnPassiveUpdateCallback = (RoomParent.UpdateCallback)Delegate.Combine(hRoomParent6.OnPassiveUpdateCallback, new RoomParent.UpdateCallback(this.OnPassiveUpdate));
		}
		if (this.xAxis != null)
		{
			this.xAxis.localRotation = Quaternion.identity;
			this.xAxisStartOffset = Mathf.Clamp(this.xAxisStartOffset, -this.xAxisAngleSpan / 2f, this.xAxisAngleSpan / 2f);
		}
		if (this.yAxis != null)
		{
			this.yAxis.localRotation = Quaternion.identity;
			this.yAxisStartOffset = Mathf.Clamp(this.yAxisStartOffset, -this.yAxisAngleSpan / 2f, this.yAxisAngleSpan / 2f);
			this.m_vInitialForwardY = this.yAxis.forward;
		}
		this.OnReset();
	}

	// Token: 0x0600096D RID: 2413 RVA: 0x00042608 File Offset: 0x00040808
	private void OnReset()
	{
		this.m_bLoreleiInRoom = false;
		this.m_fMoveLoopVolume = 0f;
		this.moveLoopSound.Stop(true, 0f, true);
		if (this.xAxis != null)
		{
			this.xAxis.localRotation = (this.m_qTargetRotationX = Quaternion.Euler(this.xAxisStartOffset, 0f, 0f));
		}
		if (this.yAxis != null)
		{
			this.yAxis.localRotation = (this.m_qTargetRotationY = Quaternion.Euler(0f, this.yAxisStartOffset, 0f));
		}
	}

	// Token: 0x0600096E RID: 2414 RVA: 0x000426A8 File Offset: 0x000408A8
	private void OnEnterRoom(RoomParent hCurrentRoom)
	{
		this.SnapRotation();
		this.m_bLoreleiInRoom = true;
		this.m_fMoveLoopVolume = 0f;
		if (this.moveLoopSound.CanPlay())
		{
			this.moveLoopSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.SFX, false);
			this.moveLoopSound.PlayDedicated(0f, 0f);
			this.moveLoopSound.SetVolume(0f);
		}
	}

	// Token: 0x0600096F RID: 2415 RVA: 0x0004270D File Offset: 0x0004090D
	private void OnLeaveRoom(RoomParent hCurrentRoom)
	{
		this.m_bLoreleiInRoom = false;
		this.moveLoopSound.Stop(true, 0f, false);
	}

	// Token: 0x06000970 RID: 2416 RVA: 0x00042728 File Offset: 0x00040928
	private void SnapRotation()
	{
		if (this.yAxis != null)
		{
			Vector3 vector = FuzzyGameState.LoreleiState.l_vEyeHeightPosition - this.yAxis.position;
			float num = Vector3.SignedAngle(this.m_vInitialForwardY, SGFW.GameUtils.ProjectVectorOnPlane(this.yAxis.up, vector), this.yAxis.up);
			if (num < -this.yAxisAngleSpan / 2f)
			{
				this.m_qTargetRotationY = Quaternion.Euler(0f, -this.yAxisAngleSpan / 2f, 0f);
			}
			else if (num > this.yAxisAngleSpan / 2f)
			{
				this.m_qTargetRotationY = Quaternion.Euler(0f, this.yAxisAngleSpan / 2f, 0f);
			}
			else
			{
				this.m_qTargetRotationY = Quaternion.Euler(0f, num, 0f);
			}
			this.yAxis.localRotation = this.m_qTargetRotationY;
		}
		if (this.xAxis != null)
		{
			float num2 = -SGAngleHelpers.GetLookAngleX(this.xAxis.position, FuzzyGameState.LoreleiState.l_vEyeHeightPosition);
			this.xAxis.localRotation = (this.m_qTargetRotationX = Quaternion.Euler(Mathf.Clamp(num2, -this.xAxisAngleSpan / 2f, this.xAxisAngleSpan / 2f), 0f, 0f));
		}
	}

	// Token: 0x06000971 RID: 2417 RVA: 0x00042878 File Offset: 0x00040A78
	private float GetFalloffVolumeScaler(Vector3 vLoreleiPosition)
	{
		float num = Mathf.Clamp01(((vLoreleiPosition + Vector3.up * 1.5f - this.m_hTransform.position).magnitude - this.falloffMinDistance) / Mathf.Max(Mathf.Epsilon, this.falloffMaxDistance - this.falloffMinDistance));
		return Mathf.Clamp01(this.falloffCurve.Evaluate(num));
	}

	// Token: 0x06000972 RID: 2418 RVA: 0x000428E8 File Offset: 0x00040AE8
	private void UpdateMove(float fDeltaTime, out float fTargetVolume)
	{
		fTargetVolume = 0f;
		float num = 0f;
		if (this.yAxis != null)
		{
			Vector3 vector = FuzzyGameState.LoreleiState.l_vEyeHeightPosition - this.yAxis.position;
			num = Vector3.SignedAngle(this.m_qTargetRotationY * this.m_vInitialForwardY, SGFW.GameUtils.ProjectVectorOnPlane(this.yAxis.up, vector), this.yAxis.up);
			if (Mathf.Abs(num) > 0.5f)
			{
				this.m_qTargetRotationY = Quaternion.Euler(0f, fDeltaTime * this.moveSpeed * Mathf.Sign(num), 0f) * this.m_qTargetRotationY;
			}
			float num2 = Vector3.SignedAngle(this.m_vInitialForwardY, this.m_qTargetRotationY * this.m_vInitialForwardY, this.yAxis.up);
			if (num2 < -this.yAxisAngleSpan / 2f)
			{
				this.m_qTargetRotationY = Quaternion.Euler(0f, -this.yAxisAngleSpan / 2f, 0f);
			}
			else if (num2 > this.yAxisAngleSpan / 2f)
			{
				this.m_qTargetRotationY = Quaternion.Euler(0f, this.yAxisAngleSpan / 2f, 0f);
			}
			Quaternion localRotation = this.yAxis.localRotation;
			this.yAxis.localRotation = Quaternion.Slerp(this.yAxis.localRotation, this.m_qTargetRotationY, fDeltaTime * 16f);
			float num3 = Quaternion.Angle(localRotation, this.yAxis.localRotation) / Mathf.Max(fDeltaTime, Mathf.Epsilon);
			fTargetVolume = ((num3 > 0.01f) ? Mathf.Max(0.1f, Mathf.Min(num3 / this.moveSpeed, 1f)) : 0f);
		}
		if (this.xAxis != null)
		{
			float num4 = -SGAngleHelpers.GetLookAngleX(this.xAxis.position, FuzzyGameState.LoreleiState.l_vEyeHeightPosition);
			Vector3 eulerAngles = this.m_qTargetRotationX.eulerAngles;
			if (Mathf.Abs(num) < 10f && Mathf.Abs(num4 - eulerAngles.x) > 0.5f)
			{
				float num5 = eulerAngles.x + fDeltaTime * this.moveSpeed * Mathf.Sign(num4 - eulerAngles.x);
				eulerAngles.x = Mathf.Clamp(num5, -this.xAxisAngleSpan / 2f, this.xAxisAngleSpan / 2f);
				this.m_qTargetRotationX.eulerAngles = eulerAngles;
			}
			Quaternion localRotation2 = this.xAxis.localRotation;
			this.xAxis.localRotation = Quaternion.Slerp(this.xAxis.localRotation, this.m_qTargetRotationX, fDeltaTime * 16f);
			float num6 = Quaternion.Angle(localRotation2, this.xAxis.localRotation) / Mathf.Max(fDeltaTime, Mathf.Epsilon);
			fTargetVolume = Mathf.Max(fTargetVolume, (num6 > 0.01f) ? Mathf.Max(0.1f, Mathf.Min(num6 / this.moveSpeed, 1f)) : 0f);
		}
	}

	// Token: 0x06000973 RID: 2419 RVA: 0x00042BD8 File Offset: 0x00040DD8
	private void OnUpdate(float fDeltaTime)
	{
		if (!this.m_bLoreleiInRoom || !base.gameObject.activeInHierarchy)
		{
			this.m_fMoveLoopVolume = 0f;
			this.moveLoopSound.SetVolume(this.m_fMoveLoopVolume);
			return;
		}
		float num;
		this.UpdateMove(fDeltaTime, out num);
		this.m_fMoveLoopVolume = Mathf.Lerp(this.m_fMoveLoopVolume, num, fDeltaTime * 12f);
		float falloffVolumeScaler = this.GetFalloffVolumeScaler(FuzzyGameState.LoreleiState.l_vPosition);
		this.moveLoopSound.SetVolume(this.m_fMoveLoopVolume * falloffVolumeScaler);
	}

	// Token: 0x06000974 RID: 2420 RVA: 0x00042C58 File Offset: 0x00040E58
	private void OnPassiveUpdate(float fDeltaTime)
	{
		if (!this.m_bLoreleiInRoom || !base.gameObject.activeInHierarchy)
		{
			this.m_fMoveLoopVolume = 0f;
			this.moveLoopSound.SetVolume(this.m_fMoveLoopVolume);
			return;
		}
		float num;
		this.UpdateMove(fDeltaTime, out num);
		this.m_fMoveLoopVolume = 0f;
		this.moveLoopSound.SetVolume(this.m_fMoveLoopVolume);
	}

	// Token: 0x04000A4E RID: 2638
	public float moveSpeed = 30f;

	// Token: 0x04000A4F RID: 2639
	public SGScriptAudio moveLoopSound = new SGScriptAudio();

	// Token: 0x04000A50 RID: 2640
	[Header("Sphere Falloff Lorelei")]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve falloffCurve;

	// Token: 0x04000A51 RID: 2641
	public float falloffMinDistance = 1f;

	// Token: 0x04000A52 RID: 2642
	public float falloffMaxDistance = 4f;

	// Token: 0x04000A53 RID: 2643
	[Space(10f)]
	public Transform xAxis;

	// Token: 0x04000A54 RID: 2644
	[SGClampFloat(0f, 179f)]
	public float xAxisAngleSpan = 90f;

	// Token: 0x04000A55 RID: 2645
	public float xAxisStartOffset;

	// Token: 0x04000A56 RID: 2646
	[Space(10f)]
	public Transform yAxis;

	// Token: 0x04000A57 RID: 2647
	[SGClampFloat(0f, 360f)]
	public float yAxisAngleSpan = 180f;

	// Token: 0x04000A58 RID: 2648
	public float yAxisStartOffset;

	// Token: 0x04000A59 RID: 2649
	private bool m_bLoreleiInRoom;

	// Token: 0x04000A5A RID: 2650
	private float m_fMoveLoopVolume;

	// Token: 0x04000A5B RID: 2651
	private Vector3 m_vInitialForwardY = Vector3.forward;

	// Token: 0x04000A5C RID: 2652
	private Quaternion m_qTargetRotationX = Quaternion.identity;

	// Token: 0x04000A5D RID: 2653
	private Quaternion m_qTargetRotationY = Quaternion.identity;

	// Token: 0x04000A5E RID: 2654
	private Transform m_hTransform;

	// Token: 0x04000A5F RID: 2655
	private RoomParent m_hRoomParent;
}
