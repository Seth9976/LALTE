using System;
using System.IO;
using UnityEngine;

// Token: 0x0200014E RID: 334
[DisallowMultipleComponent]
public class RoomAudio : MonoBehaviour
{
	// Token: 0x06001040 RID: 4160 RVA: 0x00084F74 File Offset: 0x00083174
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		this.OnReset();
		RoomAudio.ROOMAUDIOSTATE roomaudiostate;
		if (hLoadData.TryGetObjectState<RoomAudio.ROOMAUDIOSTATE>(this, out roomaudiostate))
		{
			this.m_bConsumedOnPlay = roomaudiostate.bConsumedOnPlay;
			this.m_fConsumedTimeStamp = -1f;
			if (!this.m_bConsumedOnPlay)
			{
				if (this.m_bResumePlayback && this.play == RoomAudio.PLAY.OnActivate && base.gameObject.activeInHierarchy)
				{
					this.m_fResumePlaybackTimeStamp = SGGameAudio.DSPTIME;
					return;
				}
			}
			else
			{
				this.m_bResumePlayback = false;
				if (roomaudiostate.fConsumedTimeLeft > 0f)
				{
					this.m_fConsumedTimeStamp = SGGameAudio.DSPTIME + roomaudiostate.fConsumedTimeLeft;
				}
			}
		}
	}

	// Token: 0x06001041 RID: 4161 RVA: 0x00085004 File Offset: 0x00083204
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		RoomAudio.ROOMAUDIOSTATE roomaudiostate = new RoomAudio.ROOMAUDIOSTATE();
		roomaudiostate.bConsumedOnPlay = this.IsConsumedOnPlay();
		if (roomaudiostate.bConsumedOnPlay && this.m_fConsumedTimeStamp > 0f)
		{
			roomaudiostate.fConsumedTimeLeft = this.m_fConsumedTimeStamp - SGGameAudio.DSPTIME;
		}
		else
		{
			roomaudiostate.fConsumedTimeLeft = -1f;
		}
		hSaveData.hObjectStates.Add(this, roomaudiostate);
	}

	// Token: 0x06001042 RID: 4162 RVA: 0x00085064 File Offset: 0x00083264
	public void Init(RoomParent hRoom, Vector3 vRoomParentPos)
	{
		this.m_hCurrentRoom = hRoom;
		this.m_hTransform = base.transform;
		this.m_hZoneBounds = this.zoneBounds;
		this.m_hZoneBounds.center = this.m_hZoneBounds.center + vRoomParentPos;
		if (!this.audioAsset.IsSimpleClip())
		{
			this.pitchMin = (this.pitchMax = 1f);
			this.volumeMin = (this.volumeMax = 1f);
		}
		RoomAudio.SPATIAL spatial = this.spatial;
		if (spatial - RoomAudio.SPATIAL.CustomFalloffCamera <= 2)
		{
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
		}
		else
		{
			this.falloffCurve = new AnimationCurve();
		}
		this.OnReset();
		this.m_bInitiated = true;
		if (this.m_hCurrentRoom == FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom)
		{
			this.OnEnterRoom();
		}
	}

	// Token: 0x06001043 RID: 4163 RVA: 0x0008518C File Offset: 0x0008338C
	public void OnReset()
	{
		this.m_bConsumedOnPlay = false;
		this.m_fConsumedTimeStamp = -1f;
		this.m_fCurrentPitch = 1f;
		this.m_fCurrentVolume = 0f;
		this.m_bResumePlayback = false;
		this.m_fResumePlaybackOffset = 0f;
		this.m_fResumePlaybackTimeStamp = -1f;
		if (base.gameObject.activeInHierarchy)
		{
			RoomAudio.PLAY play = this.play;
			if (play != RoomAudio.PLAY.EnterRoom)
			{
				if (play == RoomAudio.PLAY.OnActivate)
				{
					this.m_bResumePlayback = this.loop;
				}
			}
			else if (this.loop && this.trackTime == RoomAudio.TRACKTIME.ResumeAsIfTimePassed)
			{
				this.m_bResumePlayback = true;
				this.m_fResumePlaybackTimeStamp = SGGameAudio.DSPTIME;
			}
		}
		this.ResetPlay();
		this.audioAsset.Stop(true, 0f, true);
	}

	// Token: 0x06001044 RID: 4164 RVA: 0x00085244 File Offset: 0x00083444
	private void ResetPlay()
	{
		this.m_bIsInsideZone = false;
		this.m_bZoneTriggered = false;
		this.m_bPlaybackRequested = false;
		this.m_fPlaybackDelay = global::UnityEngine.Random.Range(this.delayMin, this.delayMax);
	}

	// Token: 0x06001045 RID: 4165 RVA: 0x00085272 File Offset: 0x00083472
	private bool IsConsumedOnPlay()
	{
		if (this.consumeMode == RoomAudio.CONSUME.DuringPeriodOfTime && this.m_fConsumedTimeStamp <= SGGameAudio.DSPTIME)
		{
			this.m_bConsumedOnPlay = false;
		}
		return this.m_bConsumedOnPlay;
	}

	// Token: 0x06001046 RID: 4166 RVA: 0x00085298 File Offset: 0x00083498
	private void OnEnable()
	{
		if (!this.m_bInitiated)
		{
			return;
		}
		bool flag = this.m_hCurrentRoom == FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom;
		RoomAudio.PLAY play = this.play;
		if (play != RoomAudio.PLAY.EnterZone)
		{
			if (play == RoomAudio.PLAY.OnActivate)
			{
				if (flag)
				{
					this.audioAsset.PrepareDedicated(this.loop, SGGameAudio.CHANNEL.ID.SFX, false);
					if (this.audioAsset.IsSimpleClip())
					{
						this.audioAsset.SetReverbMix(this.reverb ? 1f : 0f);
					}
					if (this.m_bResumePlayback)
					{
						this.ResumePlayback(false);
						return;
					}
					this.m_bPlaybackRequested = !this.IsConsumedOnPlay() && !this.audioAsset.IsPlaying();
					return;
				}
				else if (!this.IsConsumedOnPlay())
				{
					this.m_bResumePlayback = this.loop;
					if (this.m_fResumePlaybackTimeStamp < 0f || this.trackTime == RoomAudio.TRACKTIME.ResumeLastPlayback)
					{
						this.m_fResumePlaybackTimeStamp = SGGameAudio.DSPTIME;
						return;
					}
					if (this.trackTime == RoomAudio.TRACKTIME.AlwaysRestartPlayback)
					{
						this.m_fResumePlaybackOffset = 0f;
						this.m_fResumePlaybackTimeStamp = SGGameAudio.DSPTIME;
						return;
					}
				}
			}
		}
		else if (flag)
		{
			this.audioAsset.PrepareDedicated(this.loop, SGGameAudio.CHANNEL.ID.SFX, false);
			if (this.audioAsset.IsSimpleClip())
			{
				this.audioAsset.SetReverbMix(this.reverb ? 1f : 0f);
			}
		}
	}

	// Token: 0x06001047 RID: 4167 RVA: 0x000853E0 File Offset: 0x000835E0
	private void OnDisable()
	{
		if (!this.m_bInitiated)
		{
			return;
		}
		bool flag = this.m_hCurrentRoom == FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom;
		if (this.audioAsset.HasDedicatedInstance())
		{
			if (this.audioAsset.IsPlaying())
			{
				this.OnStopPlayback(false);
			}
			this.audioAsset.Stop(true, 0.1f, false);
		}
		this.ResetPlay();
		if (!flag && this.play == RoomAudio.PLAY.OnActivate)
		{
			RoomAudio.TRACKTIME tracktime = this.trackTime;
			if (tracktime == RoomAudio.TRACKTIME.AlwaysRestartPlayback)
			{
				this.m_bResumePlayback = false;
				return;
			}
			if (tracktime != RoomAudio.TRACKTIME.ResumeLastPlayback)
			{
				return;
			}
			this.m_fResumePlaybackTimeStamp = -1f;
		}
	}

	// Token: 0x06001048 RID: 4168 RVA: 0x0008546C File Offset: 0x0008366C
	private void OnDestroy()
	{
		if (this.audioAsset.HasDedicatedInstance())
		{
			this.audioAsset.Stop(true, 0f, true);
		}
	}

	// Token: 0x06001049 RID: 4169 RVA: 0x00085490 File Offset: 0x00083690
	public void OnEnterRoom()
	{
		if (!this.m_bInitiated)
		{
			return;
		}
		if (this.audioAsset.CanPlay() && base.gameObject.activeInHierarchy)
		{
			if (this.play != RoomAudio.PLAY.OnActivate || this.m_bResumePlayback)
			{
				this.audioAsset.PrepareDedicated(this.loop, SGGameAudio.CHANNEL.ID.SFX, false);
			}
			if (this.audioAsset.IsSimpleClip())
			{
				this.audioAsset.SetReverbMix(this.reverb ? 1f : 0f);
			}
			if (this.m_bResumePlayback)
			{
				this.ResumePlayback(true);
				return;
			}
			if (this.play == RoomAudio.PLAY.EnterRoom)
			{
				this.m_bPlaybackRequested = !this.IsConsumedOnPlay() && !this.audioAsset.IsPlaying();
			}
		}
	}

	// Token: 0x0600104A RID: 4170 RVA: 0x00085550 File Offset: 0x00083750
	public void OnLeaveRoom()
	{
		if (!this.m_bInitiated)
		{
			return;
		}
		if (this.audioAsset.HasDedicatedInstance())
		{
			if (this.audioAsset.IsPlaying())
			{
				this.OnStopPlayback(true);
			}
			this.audioAsset.Stop(true, 0.1f, false);
		}
		this.ResetPlay();
	}

	// Token: 0x0600104B RID: 4171 RVA: 0x000855A0 File Offset: 0x000837A0
	private void RequestPlay(float fPlaybackOffset = 0f)
	{
		if (!this.audioAsset.HasDedicatedInstance())
		{
			return;
		}
		this.m_fCurrentPitch = global::UnityEngine.Random.Range(this.pitchMin, this.pitchMax);
		this.m_fCurrentVolume = global::UnityEngine.Random.Range(this.volumeMin, this.volumeMax);
		this.audioAsset.SetPitch(this.m_fCurrentPitch);
		RoomAudio.SPATIAL spatial = this.spatial;
		if (spatial > RoomAudio.SPATIAL.DefaultFalloffCamera)
		{
			if (spatial != RoomAudio.SPATIAL.CustomFalloffCamera)
			{
				this.audioAsset.SetVolume(0f);
			}
			else
			{
				this.audioAsset.SetVolume(this.m_fCurrentVolume);
				this.audioAsset.SetCustomFalloff(this.falloffCurve, this.falloffMinDistance, this.falloffMaxDistance);
			}
		}
		else
		{
			this.audioAsset.SetVolume(this.m_fCurrentVolume);
		}
		this.audioAsset.PlayDedicated(0f, fPlaybackOffset);
		if (this.consumeOnPlay)
		{
			this.m_bConsumedOnPlay = true;
			this.m_fConsumedTimeStamp = -1f;
			if (this.consumeMode == RoomAudio.CONSUME.DuringPeriodOfTime)
			{
				this.m_fConsumedTimeStamp = SGGameAudio.DSPTIME + global::UnityEngine.Random.Range(this.consumeTimeMin, this.consumeTimeMax);
			}
		}
	}

	// Token: 0x0600104C RID: 4172 RVA: 0x000856B0 File Offset: 0x000838B0
	private void ResumePlayback(bool bEnterRoom)
	{
		if (this.m_bResumePlayback)
		{
			this.m_bResumePlayback = false;
			if (this.m_fResumePlaybackTimeStamp < 0f)
			{
				this.m_fResumePlaybackTimeStamp = SGGameAudio.DSPTIME;
			}
			switch (this.trackTime)
			{
			case RoomAudio.TRACKTIME.AlwaysRestartPlayback:
			{
				float num = 0f;
				if (bEnterRoom && this.play == RoomAudio.PLAY.OnActivate)
				{
					num = Mathf.Max(this.m_fResumePlaybackOffset + (SGGameAudio.DSPTIME - this.m_fResumePlaybackTimeStamp), 0f);
				}
				this.RequestPlay(num);
				return;
			}
			case RoomAudio.TRACKTIME.ResumeLastPlayback:
			{
				float num2 = this.m_fResumePlaybackOffset;
				if (bEnterRoom && this.play == RoomAudio.PLAY.OnActivate)
				{
					num2 = Mathf.Max(this.m_fResumePlaybackOffset + (SGGameAudio.DSPTIME - this.m_fResumePlaybackTimeStamp), 0f);
				}
				this.RequestPlay(num2);
				return;
			}
			case RoomAudio.TRACKTIME.ResumeAsIfTimePassed:
			{
				float num3 = Mathf.Max(SGGameAudio.DSPTIME - this.m_fResumePlaybackTimeStamp, 0f);
				this.RequestPlay(num3);
				break;
			}
			default:
				return;
			}
		}
	}

	// Token: 0x0600104D RID: 4173 RVA: 0x00085790 File Offset: 0x00083990
	private void OnStopPlayback(bool bLeaveRoom)
	{
		switch (this.trackTime)
		{
		case RoomAudio.TRACKTIME.AlwaysRestartPlayback:
			if (bLeaveRoom && this.play == RoomAudio.PLAY.OnActivate)
			{
				this.m_bResumePlayback = true;
				this.m_fResumePlaybackTimeStamp = SGGameAudio.DSPTIME;
				this.m_fResumePlaybackOffset = this.audioAsset.GetCurrentTime();
				return;
			}
			break;
		case RoomAudio.TRACKTIME.ResumeLastPlayback:
			this.m_bResumePlayback = true;
			if (bLeaveRoom && this.play == RoomAudio.PLAY.OnActivate)
			{
				this.m_fResumePlaybackTimeStamp = SGGameAudio.DSPTIME;
			}
			this.m_fResumePlaybackOffset = this.audioAsset.GetCurrentTime();
			return;
		case RoomAudio.TRACKTIME.ResumeAsIfTimePassed:
			this.m_bResumePlayback = true;
			this.m_fResumePlaybackOffset = 0f;
			break;
		default:
			return;
		}
	}

	// Token: 0x0600104E RID: 4174 RVA: 0x00085829 File Offset: 0x00083A29
	public void OnHibernateResume(float fTimeStampDiff)
	{
		if (this.m_fConsumedTimeStamp > 0f)
		{
			this.m_fConsumedTimeStamp += fTimeStampDiff;
		}
		if (this.m_fResumePlaybackTimeStamp > 0f)
		{
			this.m_fResumePlaybackTimeStamp += fTimeStampDiff;
		}
	}

	// Token: 0x0600104F RID: 4175 RVA: 0x00085864 File Offset: 0x00083A64
	public void OnUpdate(float fDeltaTime, Vector3 vLoreleiWorldPos, Vector3 vLoreleiListenerPos)
	{
		if (!base.gameObject.activeInHierarchy || !this.audioAsset.HasDedicatedInstance() || Time.frameCount < 4)
		{
			return;
		}
		SGGameAudio gameAudio = SGFW.GameAudio;
		if (this.play == RoomAudio.PLAY.EnterZone)
		{
			bool flag = this.m_hZoneBounds.Contains(vLoreleiWorldPos + Vector3.up * 0.01f);
			if (!this.m_bZoneTriggered)
			{
				if (flag && !this.m_bIsInsideZone)
				{
					this.m_bZoneTriggered = true;
					this.m_bPlaybackRequested = !this.IsConsumedOnPlay() && !this.audioAsset.IsPlaying();
				}
			}
			else if (!flag && this.m_bIsInsideZone)
			{
				this.m_bZoneTriggered = false;
				this.m_fPlaybackDelay = global::UnityEngine.Random.Range(this.delayMin, this.delayMax);
			}
			this.m_bIsInsideZone = flag;
		}
		if (this.m_bPlaybackRequested)
		{
			this.m_fPlaybackDelay -= fDeltaTime;
			if (this.m_fPlaybackDelay < 0f)
			{
				this.m_bPlaybackRequested = false;
				if (global::UnityEngine.Random.value <= (float)this.chanceOfPlay / 100f)
				{
					if (this.m_fResumePlaybackTimeStamp < 0f)
					{
						this.m_fResumePlaybackTimeStamp = SGGameAudio.DSPTIME;
					}
					this.RequestPlay(0f);
				}
			}
		}
		if (this.audioAsset.IsPlaying())
		{
			RoomAudio.SPATIAL spatial = this.spatial;
			if (spatial - RoomAudio.SPATIAL.DefaultFalloffCamera <= 1)
			{
				this.audioAsset.SetPosition(new Vector3?(this.m_hTransform.position), 1f);
				return;
			}
			if (spatial - RoomAudio.SPATIAL.SphereFalloffLorelei > 1)
			{
				return;
			}
			float falloffVolumeScaler = this.GetFalloffVolumeScaler(vLoreleiListenerPos);
			this.audioAsset.SetVolume(this.m_fCurrentVolume * falloffVolumeScaler);
		}
	}

	// Token: 0x06001050 RID: 4176 RVA: 0x000859F0 File Offset: 0x00083BF0
	private float GetFalloffVolumeScaler(Vector3 vLoreleiListenerPos)
	{
		float num = 0f;
		RoomAudio.SPATIAL spatial = this.spatial;
		if (spatial != RoomAudio.SPATIAL.SphereFalloffLorelei)
		{
			if (spatial == RoomAudio.SPATIAL.BoundsFalloffLorelei)
			{
				float num2 = this.spatialBounds.size.x * -0.5f;
				float num3 = this.spatialBounds.size.x * 0.5f;
				float num4 = this.spatialBounds.size.y * -0.5f;
				float num5 = this.spatialBounds.size.y * 0.5f;
				float num6 = this.spatialBounds.size.z * -0.5f;
				float num7 = this.spatialBounds.size.z * 0.5f;
				Vector3 vector = vLoreleiListenerPos - this.m_hTransform.position;
				vector.x = Mathf.Clamp(vector.x, num2, num3);
				vector.y = Mathf.Clamp(vector.y, num4, num5);
				vector.z = Mathf.Clamp(vector.z, num6, num7);
				float num8 = Mathf.InverseLerp(num2, -this.falloffMinDistance, vector.x);
				if (vector.x > 0f)
				{
					num8 = Mathf.InverseLerp(num3, this.falloffMinDistance, vector.x);
				}
				float num9 = 1f;
				if (Mathf.Abs(this.spatialBounds.size.y) > 0f)
				{
					num9 = Mathf.InverseLerp(num4, -this.falloffMinDistance, vector.y);
					if (vector.y > 0f)
					{
						num9 = Mathf.InverseLerp(num5, this.falloffMinDistance, vector.y);
					}
				}
				float num10 = Mathf.InverseLerp(num6, -this.falloffMinDistance, vector.z);
				if (vector.z > 0f)
				{
					num10 = Mathf.InverseLerp(num7, this.falloffMinDistance, vector.z);
				}
				float num11 = 1f - Mathf.Max(num8 * num9 * num10, 0f);
				num = Mathf.Clamp01(this.falloffCurve.Evaluate(num11));
			}
		}
		else
		{
			float num12 = Mathf.Clamp01(((vLoreleiListenerPos - this.m_hTransform.position).magnitude - this.falloffMinDistance) / Mathf.Max(Mathf.Epsilon, this.falloffMaxDistance - this.falloffMinDistance));
			num = Mathf.Clamp01(this.falloffCurve.Evaluate(num12));
		}
		return num;
	}

	// Token: 0x06001051 RID: 4177 RVA: 0x00085C58 File Offset: 0x00083E58
	public void External_SetVolume(float fValue)
	{
		this.m_fCurrentVolume = (this.volumeMin = (this.volumeMax = Mathf.Clamp01(fValue)));
	}

	// Token: 0x06001052 RID: 4178 RVA: 0x00085C84 File Offset: 0x00083E84
	public bool GetFalloffModifiers(Vector3 vLoreleiListenerPos, out RoomParent hMusicRoom, out float fAdditiveVolume, out float fAdditiveReverb, out float fAdditiveLowPass)
	{
		if (base.gameObject.activeInHierarchy)
		{
			hMusicRoom = ((this.falloffMusicRoom != null) ? this.falloffMusicRoom : this.m_hCurrentRoom);
			float falloffVolumeScaler = this.GetFalloffVolumeScaler(vLoreleiListenerPos);
			fAdditiveVolume = falloffVolumeScaler * this.falloffMusicModifier;
			fAdditiveReverb = falloffVolumeScaler * this.falloffMusicReverb;
			fAdditiveLowPass = this.falloffMusicLowPass;
			return falloffVolumeScaler > 0f || Mathf.Abs(this.falloffMusicLowPass) > 0.001f;
		}
		hMusicRoom = null;
		fAdditiveVolume = 0f;
		fAdditiveReverb = 0f;
		fAdditiveLowPass = 0f;
		return false;
	}

	// Token: 0x0400129D RID: 4765
	public SGScriptAudio audioAsset;

	// Token: 0x0400129E RID: 4766
	[Space(10f)]
	[CustomLabel("Play Trigger")]
	public RoomAudio.PLAY play;

	// Token: 0x0400129F RID: 4767
	public bool loop;

	// Token: 0x040012A0 RID: 4768
	[SGClampInt(1, 100, false)]
	public int chanceOfPlay = 100;

	// Token: 0x040012A1 RID: 4769
	public RoomAudio.TRACKTIME trackTime;

	// Token: 0x040012A2 RID: 4770
	public bool consumeOnPlay;

	// Token: 0x040012A3 RID: 4771
	public RoomAudio.CONSUME consumeMode;

	// Token: 0x040012A4 RID: 4772
	public float consumeTimeMin;

	// Token: 0x040012A5 RID: 4773
	public float consumeTimeMax;

	// Token: 0x040012A6 RID: 4774
	[Space(10f)]
	public RoomAudio.SPATIAL spatial;

	// Token: 0x040012A7 RID: 4775
	[SGClampFloat(0f, 1.1f)]
	public float spatialBlend = 1f;

	// Token: 0x040012A8 RID: 4776
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve falloffCurve;

	// Token: 0x040012A9 RID: 4777
	public float falloffMinDistance;

	// Token: 0x040012AA RID: 4778
	public float falloffMaxDistance = 10f;

	// Token: 0x040012AB RID: 4779
	public float falloffMusicModifier;

	// Token: 0x040012AC RID: 4780
	public RoomParent falloffMusicRoom;

	// Token: 0x040012AD RID: 4781
	public float falloffMusicReverb;

	// Token: 0x040012AE RID: 4782
	public float falloffMusicLowPass;

	// Token: 0x040012AF RID: 4783
	public bool reverb = true;

	// Token: 0x040012B0 RID: 4784
	public float delayMin;

	// Token: 0x040012B1 RID: 4785
	public float delayMax;

	// Token: 0x040012B2 RID: 4786
	public float volumeMin = 1f;

	// Token: 0x040012B3 RID: 4787
	public float volumeMax = 1f;

	// Token: 0x040012B4 RID: 4788
	public float pitchMin = 1f;

	// Token: 0x040012B5 RID: 4789
	public float pitchMax = 1f;

	// Token: 0x040012B6 RID: 4790
	[HideInInspector]
	public Bounds zoneBounds = new Bounds(Vector3.up, new Vector3(1f, 2f, 1f));

	// Token: 0x040012B7 RID: 4791
	public Bounds spatialBounds = new Bounds(Vector3.up, new Vector3(1f, 0f, 1f));

	// Token: 0x040012B8 RID: 4792
	private bool m_bInitiated;

	// Token: 0x040012B9 RID: 4793
	private Bounds m_hZoneBounds;

	// Token: 0x040012BA RID: 4794
	private bool m_bIsInsideZone;

	// Token: 0x040012BB RID: 4795
	private bool m_bZoneTriggered;

	// Token: 0x040012BC RID: 4796
	private Transform m_hTransform;

	// Token: 0x040012BD RID: 4797
	private RoomParent m_hCurrentRoom;

	// Token: 0x040012BE RID: 4798
	private float m_fCurrentPitch = 1f;

	// Token: 0x040012BF RID: 4799
	private float m_fCurrentVolume = 1f;

	// Token: 0x040012C0 RID: 4800
	private bool m_bConsumedOnPlay;

	// Token: 0x040012C1 RID: 4801
	private float m_fConsumedTimeStamp = -1f;

	// Token: 0x040012C2 RID: 4802
	private float m_fPlaybackDelay;

	// Token: 0x040012C3 RID: 4803
	private bool m_bPlaybackRequested;

	// Token: 0x040012C4 RID: 4804
	private bool m_bResumePlayback;

	// Token: 0x040012C5 RID: 4805
	private float m_fResumePlaybackOffset;

	// Token: 0x040012C6 RID: 4806
	private float m_fResumePlaybackTimeStamp = -1f;

	// Token: 0x020003D0 RID: 976
	public enum PLAY
	{
		// Token: 0x04002871 RID: 10353
		EnterRoom,
		// Token: 0x04002872 RID: 10354
		EnterZone,
		// Token: 0x04002873 RID: 10355
		OnActivate
	}

	// Token: 0x020003D1 RID: 977
	public enum CONSUME
	{
		// Token: 0x04002875 RID: 10357
		Forever,
		// Token: 0x04002876 RID: 10358
		DuringPeriodOfTime
	}

	// Token: 0x020003D2 RID: 978
	public enum SPATIAL
	{
		// Token: 0x04002878 RID: 10360
		NoFalloff,
		// Token: 0x04002879 RID: 10361
		DefaultFalloffCamera,
		// Token: 0x0400287A RID: 10362
		CustomFalloffCamera,
		// Token: 0x0400287B RID: 10363
		SphereFalloffLorelei,
		// Token: 0x0400287C RID: 10364
		BoundsFalloffLorelei
	}

	// Token: 0x020003D3 RID: 979
	public enum TRACKTIME
	{
		// Token: 0x0400287E RID: 10366
		AlwaysRestartPlayback,
		// Token: 0x0400287F RID: 10367
		ResumeLastPlayback,
		// Token: 0x04002880 RID: 10368
		ResumeAsIfTimePassed
	}

	// Token: 0x020003D4 RID: 980
	public class ROOMAUDIOSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E9B RID: 7835 RVA: 0x000EF718 File Offset: 0x000ED918
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.bConsumedOnPlay = hBinaryReader.ReadBoolean();
			this.fConsumedTimeLeft = hBinaryReader.ReadSingle();
		}

		// Token: 0x06001E9C RID: 7836 RVA: 0x000EF732 File Offset: 0x000ED932
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.bConsumedOnPlay);
			hBinaryWriter.Write(this.fConsumedTimeLeft);
		}

		// Token: 0x04002881 RID: 10369
		public bool bConsumedOnPlay;

		// Token: 0x04002882 RID: 10370
		public float fConsumedTimeLeft = -1f;
	}
}
