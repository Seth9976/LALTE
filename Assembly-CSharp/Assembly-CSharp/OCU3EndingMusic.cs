using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000E0 RID: 224
public class OCU3EndingMusic
{
	// Token: 0x06000AF2 RID: 2802 RVA: 0x0004E33C File Offset: 0x0004C53C
	public void Init(OCU3EndingLogic hOCU3EndingLogic)
	{
		this.m_hMusicEventLookup.Clear();
		for (int i = 0; i < hOCU3EndingLogic.config.endingTracks.Count; i++)
		{
			OCU3EndingConfig.ScenarioTrack scenarioTrack = hOCU3EndingLogic.config.endingTracks[i];
			OCU3EndingMusic.OCU3EndingMusicEvent ocu3EndingMusicEvent;
			if (scenarioTrack.trackPreset != null && !this.m_hMusicEventLookup.TryGetValue(scenarioTrack.trackPreset, out ocu3EndingMusicEvent))
			{
				ocu3EndingMusicEvent = new OCU3EndingMusic.OCU3EndingMusicEvent();
				ocu3EndingMusicEvent.hMusicTrack.SetAudioPreset(scenarioTrack.trackPreset);
				this.m_hMusicEvents.Add(ocu3EndingMusicEvent);
				this.m_hMusicEventLookup.Add(scenarioTrack.trackPreset, ocu3EndingMusicEvent);
			}
		}
	}

	// Token: 0x06000AF3 RID: 2803 RVA: 0x0004E3DC File Offset: 0x0004C5DC
	public void OnReset()
	{
		this.m_bFirstPlaybackPending = true;
		this.m_nLastAppliedCurveMode = OCU3EndingMusic.TrackVolumeMode.Rooms;
		this.m_fLastAppliedCurveTime = 0f;
		for (int i = 0; i < this.m_hMusicEvents.Count; i++)
		{
			OCU3EndingMusic.OCU3EndingMusicEvent ocu3EndingMusicEvent = this.m_hMusicEvents[i];
			ocu3EndingMusicEvent.hMusicTrack.Stop(true);
			ocu3EndingMusicEvent.fVolumeScaler = 1f;
			ocu3EndingMusicEvent.fAdjustVolumeDuration = 0f;
			ocu3EndingMusicEvent.fCurrentVolume = (ocu3EndingMusicEvent.fTargetVolume = 0f);
		}
	}

	// Token: 0x06000AF4 RID: 2804 RVA: 0x0004E45C File Offset: 0x0004C65C
	public void OnBeginPlayback()
	{
		if (this.m_bFirstPlaybackPending)
		{
			for (int i = 0; i < this.m_hMusicEvents.Count; i++)
			{
				this.m_hMusicEvents[i].hMusicTrack.Play(true);
			}
			this.m_bFirstPlaybackPending = false;
		}
	}

	// Token: 0x06000AF5 RID: 2805 RVA: 0x0004E4A8 File Offset: 0x0004C6A8
	public void OnTrackVolumeChange(OCU3EndingMusic.TrackVolumeMode nMode, float fCurveTime, bool bInsideEndingRoom = true)
	{
		for (int i = 0; i < this.m_hMusicEvents.Count; i++)
		{
			OCU3EndingMusic.OCU3EndingMusicEvent ocu3EndingMusicEvent = this.m_hMusicEvents[i];
			ocu3EndingMusicEvent.fTargetVolume = 0f;
			ocu3EndingMusicEvent.fAdjustVolumeDuration = OCU3EndingLogic.Instance.config.trackFadeOut;
		}
		if (bInsideEndingRoom)
		{
			for (int j = 0; j < OCU3EndingLogic.Instance.config.endingTracks.Count; j++)
			{
				OCU3EndingConfig.ScenarioTrack scenarioTrack = OCU3EndingLogic.Instance.config.endingTracks[j];
				OCU3EndingMusic.OCU3EndingMusicEvent ocu3EndingMusicEvent2;
				if (scenarioTrack.trackPreset != null && this.m_hMusicEventLookup.TryGetValue(scenarioTrack.trackPreset, out ocu3EndingMusicEvent2))
				{
					switch (nMode)
					{
					case OCU3EndingMusic.TrackVolumeMode.Rooms:
						ocu3EndingMusicEvent2.fTargetVolume = scenarioTrack.endingVolume.Evaluate(fCurveTime);
						break;
					case OCU3EndingMusic.TrackVolumeMode.Falloff:
						ocu3EndingMusicEvent2.fTargetVolume = scenarioTrack.falloffVolume.Evaluate(fCurveTime);
						break;
					case OCU3EndingMusic.TrackVolumeMode.Solved:
						ocu3EndingMusicEvent2.fTargetVolume = scenarioTrack.solvedVolume.Evaluate(fCurveTime);
						break;
					}
					ocu3EndingMusicEvent2.fAdjustVolumeDuration = OCU3EndingLogic.Instance.config.trackFadeIn;
				}
			}
		}
		this.m_nLastAppliedCurveMode = nMode;
		this.m_fLastAppliedCurveTime = fCurveTime;
	}

	// Token: 0x06000AF6 RID: 2806 RVA: 0x0004E5CC File Offset: 0x0004C7CC
	public void OnUpdate(float fDeltaTime, float fVolumeMultiplier, float fLowPassModifier)
	{
		for (int i = 0; i < this.m_hMusicEvents.Count; i++)
		{
			float num;
			if (this.m_hMusicEvents[i].hMusicTrack.IsSynchronizePending(out num))
			{
				for (int j = 0; j < this.m_hMusicEvents.Count; j++)
				{
					this.m_hMusicEvents[j].hMusicTrack.SynchronizePlayback(num);
				}
				break;
			}
		}
		for (int k = 0; k < this.m_hMusicEvents.Count; k++)
		{
			OCU3EndingMusic.OCU3EndingMusicEvent ocu3EndingMusicEvent = this.m_hMusicEvents[k];
			if (ocu3EndingMusicEvent.fAdjustVolumeDuration > 0.001f)
			{
				if (ocu3EndingMusicEvent.fTargetVolume >= ocu3EndingMusicEvent.fCurrentVolume)
				{
					ocu3EndingMusicEvent.fCurrentVolume += fDeltaTime / ocu3EndingMusicEvent.fAdjustVolumeDuration;
					if (ocu3EndingMusicEvent.fCurrentVolume >= ocu3EndingMusicEvent.fTargetVolume)
					{
						ocu3EndingMusicEvent.fAdjustVolumeDuration = 0f;
						ocu3EndingMusicEvent.fCurrentVolume = ocu3EndingMusicEvent.fTargetVolume;
					}
				}
				else if (ocu3EndingMusicEvent.fTargetVolume < ocu3EndingMusicEvent.fCurrentVolume)
				{
					ocu3EndingMusicEvent.fCurrentVolume -= fDeltaTime / ocu3EndingMusicEvent.fAdjustVolumeDuration;
					if (ocu3EndingMusicEvent.fCurrentVolume <= ocu3EndingMusicEvent.fTargetVolume)
					{
						ocu3EndingMusicEvent.fAdjustVolumeDuration = 0f;
						ocu3EndingMusicEvent.fCurrentVolume = ocu3EndingMusicEvent.fTargetVolume;
					}
				}
			}
			float num2 = Mathf.Clamp01(ocu3EndingMusicEvent.fCurrentVolume * ocu3EndingMusicEvent.fVolumeScaler);
			if (!InteractHandler.Instance.HasFlag("ENDINGMUSICOFF") && num2 > 0f)
			{
				if (!ocu3EndingMusicEvent.hMusicTrack.IsPlaying())
				{
					ocu3EndingMusicEvent.hMusicTrack.Play(false);
				}
				else
				{
					ocu3EndingMusicEvent.hMusicTrack.SetLowPass(fLowPassModifier);
					ocu3EndingMusicEvent.hMusicTrack.SetVolume(num2 * fVolumeMultiplier);
				}
			}
			else if (!ocu3EndingMusicEvent.hMusicTrack.IsStopped())
			{
				ocu3EndingMusicEvent.hMusicTrack.Stop(false);
			}
		}
	}

	// Token: 0x04000BFE RID: 3070
	private bool m_bFirstPlaybackPending = true;

	// Token: 0x04000BFF RID: 3071
	private float m_fLastAppliedCurveTime;

	// Token: 0x04000C00 RID: 3072
	private OCU3EndingMusic.TrackVolumeMode m_nLastAppliedCurveMode;

	// Token: 0x04000C01 RID: 3073
	private List<OCU3EndingMusic.OCU3EndingMusicEvent> m_hMusicEvents = new List<OCU3EndingMusic.OCU3EndingMusicEvent>();

	// Token: 0x04000C02 RID: 3074
	private Dictionary<AudioPreset, OCU3EndingMusic.OCU3EndingMusicEvent> m_hMusicEventLookup = new Dictionary<AudioPreset, OCU3EndingMusic.OCU3EndingMusicEvent>();

	// Token: 0x020002F4 RID: 756
	public class OCU3EndingTrack
	{
		// Token: 0x06001D16 RID: 7446 RVA: 0x000E9A43 File Offset: 0x000E7C43
		public void SetAudioPreset(AudioPreset hPreset)
		{
			this.m_hScriptAudio.audioPreset = hPreset;
		}

		// Token: 0x06001D17 RID: 7447 RVA: 0x000E9A51 File Offset: 0x000E7C51
		public string GetAudioPresetName()
		{
			if (!(this.m_hScriptAudio.audioPreset != null))
			{
				return null;
			}
			return this.m_hScriptAudio.audioPreset.name;
		}

		// Token: 0x06001D18 RID: 7448 RVA: 0x000E9A78 File Offset: 0x000E7C78
		public void SetVolume(float fVolume)
		{
			this.m_hScriptAudio.SetVolume(LevelConfig.Active.audioSettings.audioFadeInOutCurve.Evaluate(fVolume));
		}

		// Token: 0x06001D19 RID: 7449 RVA: 0x000E9A95 File Offset: 0x000E7C95
		public void SetLowPass(float fLowPass)
		{
			this.m_hScriptAudio.SetLowPass(fLowPass);
		}

		// Token: 0x06001D1A RID: 7450 RVA: 0x000E9AA3 File Offset: 0x000E7CA3
		public void SetReverbMix(float fReverbMix)
		{
			this.m_hScriptAudio.SetReverbMix(fReverbMix);
		}

		// Token: 0x06001D1B RID: 7451 RVA: 0x000E9AB1 File Offset: 0x000E7CB1
		public bool CanPlay()
		{
			return this.m_hScriptAudio.CanPlay();
		}

		// Token: 0x06001D1C RID: 7452 RVA: 0x000E9ABE File Offset: 0x000E7CBE
		public bool IsStopped()
		{
			return this.m_nTrackState == OCU3EndingMusic.OCU3EndingTrack.State.Stopped;
		}

		// Token: 0x06001D1D RID: 7453 RVA: 0x000E9AC9 File Offset: 0x000E7CC9
		public bool IsPlaying()
		{
			return this.m_nTrackState == OCU3EndingMusic.OCU3EndingTrack.State.Playing;
		}

		// Token: 0x06001D1E RID: 7454 RVA: 0x000E9AD4 File Offset: 0x000E7CD4
		public void Stop(bool bRewind = false)
		{
			if (bRewind || this.m_nTrackState == OCU3EndingMusic.OCU3EndingTrack.State.AwaitStop)
			{
				if (bRewind)
				{
					this.m_fTimeStamp = -1f;
					SGScriptAudio hScriptAudio = this.m_hScriptAudio;
					hScriptAudio.OnHibernateResumeCallback = (SGScriptAudio.HibernateResumeCallback)Delegate.Remove(hScriptAudio.OnHibernateResumeCallback, new SGScriptAudio.HibernateResumeCallback(this.OnHibernateSync));
				}
				this.m_nTrackState = OCU3EndingMusic.OCU3EndingTrack.State.Stopped;
				if (this.m_hScriptAudio.HasDedicatedInstance())
				{
					this.m_hScriptAudio.Stop(true, 0f, true);
				}
				float dsptime = SGGameAudio.DSPTIME;
				float fTimeStamp = this.m_fTimeStamp;
				return;
			}
			this.m_hScriptAudio.SetVolume(0f);
			this.m_nTrackState = OCU3EndingMusic.OCU3EndingTrack.State.AwaitStop;
		}

		// Token: 0x06001D1F RID: 7455 RVA: 0x000E9B70 File Offset: 0x000E7D70
		public void Play(bool bSilent = false)
		{
			if (this.m_nTrackState < OCU3EndingMusic.OCU3EndingTrack.State.Playing && this.m_hScriptAudio.CanPlay())
			{
				if (this.m_fTimeStamp < 0f)
				{
					this.m_fTimeStamp = SGGameAudio.DSPTIME;
					SGScriptAudio hScriptAudio = this.m_hScriptAudio;
					hScriptAudio.OnHibernateResumeCallback = (SGScriptAudio.HibernateResumeCallback)Delegate.Combine(hScriptAudio.OnHibernateResumeCallback, new SGScriptAudio.HibernateResumeCallback(this.OnHibernateSync));
				}
				if (!bSilent)
				{
					float num = SGGameAudio.DSPTIME - this.m_fTimeStamp;
					this.m_hScriptAudio.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Music, true);
					this.m_hScriptAudio.PlayDedicated(0f, num);
					this.m_hScriptAudio.SetVolume(0f);
					this.m_nTrackState = OCU3EndingMusic.OCU3EndingTrack.State.Playing;
				}
			}
		}

		// Token: 0x06001D20 RID: 7456 RVA: 0x000E9C1E File Offset: 0x000E7E1E
		public bool IsSynchronizePending(out float fSynchronizeTimeStamp)
		{
			fSynchronizeTimeStamp = this.m_fSynchronizeTimeStamp;
			return this.m_bSynchronizePending;
		}

		// Token: 0x06001D21 RID: 7457 RVA: 0x000E9C30 File Offset: 0x000E7E30
		public void SynchronizePlayback(float fSynchronizeTimeStamp)
		{
			this.m_fTimeStamp = fSynchronizeTimeStamp;
			if (this.m_nTrackState != OCU3EndingMusic.OCU3EndingTrack.State.Stopped)
			{
				if (this.m_hScriptAudio.HasDedicatedInstance())
				{
					this.m_hScriptAudio.Stop(true, 0f, true);
				}
				float num = SGGameAudio.DSPTIME - this.m_fTimeStamp;
				this.m_hScriptAudio.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Music, true);
				this.m_hScriptAudio.PlayDedicated(0f, num);
				this.m_hScriptAudio.SetVolume(0f);
			}
			this.m_bSynchronizePending = false;
			this.m_fSynchronizeTimeStamp = -1f;
		}

		// Token: 0x06001D22 RID: 7458 RVA: 0x000E9CB9 File Offset: 0x000E7EB9
		private void OnHibernateSync(SGScriptAudio hScriptAudio, float fPlaybackTimeStamp)
		{
			this.m_bSynchronizePending = true;
			this.m_fSynchronizeTimeStamp = fPlaybackTimeStamp;
		}

		// Token: 0x040024B4 RID: 9396
		private float m_fTimeStamp = -1f;

		// Token: 0x040024B5 RID: 9397
		private OCU3EndingMusic.OCU3EndingTrack.State m_nTrackState;

		// Token: 0x040024B6 RID: 9398
		private bool m_bSynchronizePending;

		// Token: 0x040024B7 RID: 9399
		private float m_fSynchronizeTimeStamp = -1f;

		// Token: 0x040024B8 RID: 9400
		private SGScriptAudio m_hScriptAudio = new SGScriptAudio();

		// Token: 0x02000508 RID: 1288
		public enum State
		{
			// Token: 0x04002F01 RID: 12033
			Stopped,
			// Token: 0x04002F02 RID: 12034
			AwaitStop,
			// Token: 0x04002F03 RID: 12035
			Playing
		}
	}

	// Token: 0x020002F5 RID: 757
	public class OCU3EndingMusicEvent
	{
		// Token: 0x040024B9 RID: 9401
		public float fVolumeScaler = 1f;

		// Token: 0x040024BA RID: 9402
		public float fTargetVolume;

		// Token: 0x040024BB RID: 9403
		public float fCurrentVolume;

		// Token: 0x040024BC RID: 9404
		public float fAdjustVolumeDuration;

		// Token: 0x040024BD RID: 9405
		public OCU3EndingMusic.OCU3EndingTrack hMusicTrack = new OCU3EndingMusic.OCU3EndingTrack();
	}

	// Token: 0x020002F6 RID: 758
	public enum TrackVolumeMode
	{
		// Token: 0x040024BF RID: 9407
		Rooms,
		// Token: 0x040024C0 RID: 9408
		Falloff,
		// Token: 0x040024C1 RID: 9409
		Solved
	}
}
