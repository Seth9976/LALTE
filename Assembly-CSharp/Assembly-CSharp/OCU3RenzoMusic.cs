using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000E1 RID: 225
public class OCU3RenzoMusic
{
	// Token: 0x06000AF8 RID: 2808 RVA: 0x0004E7C4 File Offset: 0x0004C9C4
	public void Init(OCU3EndingLogic hOCU3EndingLogic)
	{
		this.m_hMusicEventLookup.Clear();
		for (int i = 0; i < hOCU3EndingLogic.config.renzoTracks.Count; i++)
		{
			OCU3EndingConfig.RenzoTrack renzoTrack = hOCU3EndingLogic.config.renzoTracks[i];
			OCU3RenzoMusic.OCU3RenzoMusicEvent ocu3RenzoMusicEvent;
			if (renzoTrack.trackPreset != null && !this.m_hMusicEventLookup.TryGetValue(renzoTrack.trackPreset, out ocu3RenzoMusicEvent))
			{
				ocu3RenzoMusicEvent = new OCU3RenzoMusic.OCU3RenzoMusicEvent();
				ocu3RenzoMusicEvent.hMusicTrack.SetAudioPreset(renzoTrack.trackPreset);
				this.m_hMusicEvents.Add(ocu3RenzoMusicEvent);
				this.m_hMusicEventLookup.Add(renzoTrack.trackPreset, ocu3RenzoMusicEvent);
			}
		}
	}

	// Token: 0x06000AF9 RID: 2809 RVA: 0x0004E864 File Offset: 0x0004CA64
	public void OnReset()
	{
		this.m_bFirstPlaybackPending = true;
		this.m_nLastAppliedCurveMode = OCU3RenzoMusic.TrackVolumeMode.Falloff;
		this.m_fLastAppliedCurveTime = 0f;
		for (int i = 0; i < this.m_hMusicEvents.Count; i++)
		{
			OCU3RenzoMusic.OCU3RenzoMusicEvent ocu3RenzoMusicEvent = this.m_hMusicEvents[i];
			ocu3RenzoMusicEvent.hMusicTrack.Stop(true);
			ocu3RenzoMusicEvent.fVolumeScaler = 1f;
			ocu3RenzoMusicEvent.fAdjustVolumeDuration = 0f;
			ocu3RenzoMusicEvent.fCurrentVolume = (ocu3RenzoMusicEvent.fTargetVolume = 0f);
		}
	}

	// Token: 0x06000AFA RID: 2810 RVA: 0x0004E8E4 File Offset: 0x0004CAE4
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

	// Token: 0x06000AFB RID: 2811 RVA: 0x0004E930 File Offset: 0x0004CB30
	public void OnTrackVolumeChange(OCU3RenzoMusic.TrackVolumeMode nMode, float fCurveTime)
	{
		for (int i = 0; i < this.m_hMusicEvents.Count; i++)
		{
			OCU3RenzoMusic.OCU3RenzoMusicEvent ocu3RenzoMusicEvent = this.m_hMusicEvents[i];
			ocu3RenzoMusicEvent.fTargetVolume = 0f;
			ocu3RenzoMusicEvent.fAdjustVolumeDuration = OCU3EndingLogic.Instance.config.renzoTrackFadeOut;
		}
		for (int j = 0; j < OCU3EndingLogic.Instance.config.renzoTracks.Count; j++)
		{
			OCU3EndingConfig.RenzoTrack renzoTrack = OCU3EndingLogic.Instance.config.renzoTracks[j];
			OCU3RenzoMusic.OCU3RenzoMusicEvent ocu3RenzoMusicEvent2;
			if (renzoTrack.trackPreset != null && this.m_hMusicEventLookup.TryGetValue(renzoTrack.trackPreset, out ocu3RenzoMusicEvent2))
			{
				if (nMode != OCU3RenzoMusic.TrackVolumeMode.Falloff)
				{
					if (nMode == OCU3RenzoMusic.TrackVolumeMode.Interact)
					{
						ocu3RenzoMusicEvent2.fTargetVolume = renzoTrack.interactVolume.Evaluate(fCurveTime);
					}
				}
				else
				{
					ocu3RenzoMusicEvent2.fTargetVolume = renzoTrack.falloffVolume.Evaluate(fCurveTime);
				}
				ocu3RenzoMusicEvent2.fAdjustVolumeDuration = OCU3EndingLogic.Instance.config.renzoTrackFadeIn;
			}
		}
		this.m_nLastAppliedCurveMode = nMode;
		this.m_fLastAppliedCurveTime = fCurveTime;
	}

	// Token: 0x06000AFC RID: 2812 RVA: 0x0004EA30 File Offset: 0x0004CC30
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
			OCU3RenzoMusic.OCU3RenzoMusicEvent ocu3RenzoMusicEvent = this.m_hMusicEvents[k];
			if (ocu3RenzoMusicEvent.fAdjustVolumeDuration > 0.001f)
			{
				if (ocu3RenzoMusicEvent.fTargetVolume >= ocu3RenzoMusicEvent.fCurrentVolume)
				{
					ocu3RenzoMusicEvent.fCurrentVolume += fDeltaTime / ocu3RenzoMusicEvent.fAdjustVolumeDuration;
					if (ocu3RenzoMusicEvent.fCurrentVolume >= ocu3RenzoMusicEvent.fTargetVolume)
					{
						ocu3RenzoMusicEvent.fAdjustVolumeDuration = 0f;
						ocu3RenzoMusicEvent.fCurrentVolume = ocu3RenzoMusicEvent.fTargetVolume;
					}
				}
				else if (ocu3RenzoMusicEvent.fTargetVolume < ocu3RenzoMusicEvent.fCurrentVolume)
				{
					ocu3RenzoMusicEvent.fCurrentVolume -= fDeltaTime / ocu3RenzoMusicEvent.fAdjustVolumeDuration;
					if (ocu3RenzoMusicEvent.fCurrentVolume <= ocu3RenzoMusicEvent.fTargetVolume)
					{
						ocu3RenzoMusicEvent.fAdjustVolumeDuration = 0f;
						ocu3RenzoMusicEvent.fCurrentVolume = ocu3RenzoMusicEvent.fTargetVolume;
					}
				}
			}
			float num2 = Mathf.Clamp01(ocu3RenzoMusicEvent.fCurrentVolume * ocu3RenzoMusicEvent.fVolumeScaler);
			if (!InteractHandler.Instance.HasFlag("RENZOENDINGMUSICOFF") && num2 > 0f)
			{
				if (!ocu3RenzoMusicEvent.hMusicTrack.IsPlaying())
				{
					ocu3RenzoMusicEvent.hMusicTrack.Play(false);
				}
				else
				{
					ocu3RenzoMusicEvent.hMusicTrack.SetLowPass(fLowPassModifier);
					ocu3RenzoMusicEvent.hMusicTrack.SetVolume(num2 * fVolumeMultiplier);
				}
			}
			else if (!ocu3RenzoMusicEvent.hMusicTrack.IsStopped())
			{
				ocu3RenzoMusicEvent.hMusicTrack.Stop(false);
			}
		}
	}

	// Token: 0x04000C03 RID: 3075
	private bool m_bFirstPlaybackPending = true;

	// Token: 0x04000C04 RID: 3076
	private float m_fLastAppliedCurveTime;

	// Token: 0x04000C05 RID: 3077
	private OCU3RenzoMusic.TrackVolumeMode m_nLastAppliedCurveMode;

	// Token: 0x04000C06 RID: 3078
	private List<OCU3RenzoMusic.OCU3RenzoMusicEvent> m_hMusicEvents = new List<OCU3RenzoMusic.OCU3RenzoMusicEvent>();

	// Token: 0x04000C07 RID: 3079
	private Dictionary<AudioPreset, OCU3RenzoMusic.OCU3RenzoMusicEvent> m_hMusicEventLookup = new Dictionary<AudioPreset, OCU3RenzoMusic.OCU3RenzoMusicEvent>();

	// Token: 0x020002F7 RID: 759
	public class OCU3RenzoTrack
	{
		// Token: 0x06001D25 RID: 7461 RVA: 0x000E9D10 File Offset: 0x000E7F10
		public void SetAudioPreset(AudioPreset hPreset)
		{
			this.m_hScriptAudio.audioPreset = hPreset;
		}

		// Token: 0x06001D26 RID: 7462 RVA: 0x000E9D1E File Offset: 0x000E7F1E
		public string GetAudioPresetName()
		{
			if (!(this.m_hScriptAudio.audioPreset != null))
			{
				return null;
			}
			return this.m_hScriptAudio.audioPreset.name;
		}

		// Token: 0x06001D27 RID: 7463 RVA: 0x000E9D45 File Offset: 0x000E7F45
		public void SetVolume(float fVolume)
		{
			this.m_hScriptAudio.SetVolume(LevelConfig.Active.audioSettings.audioFadeInOutCurve.Evaluate(fVolume));
		}

		// Token: 0x06001D28 RID: 7464 RVA: 0x000E9D62 File Offset: 0x000E7F62
		public void SetLowPass(float fLowPass)
		{
			this.m_hScriptAudio.SetLowPass(fLowPass);
		}

		// Token: 0x06001D29 RID: 7465 RVA: 0x000E9D70 File Offset: 0x000E7F70
		public void SetReverbMix(float fReverbMix)
		{
			this.m_hScriptAudio.SetReverbMix(fReverbMix);
		}

		// Token: 0x06001D2A RID: 7466 RVA: 0x000E9D7E File Offset: 0x000E7F7E
		public bool CanPlay()
		{
			return this.m_hScriptAudio.CanPlay();
		}

		// Token: 0x06001D2B RID: 7467 RVA: 0x000E9D8B File Offset: 0x000E7F8B
		public bool IsStopped()
		{
			return this.m_nTrackState == OCU3RenzoMusic.OCU3RenzoTrack.State.Stopped;
		}

		// Token: 0x06001D2C RID: 7468 RVA: 0x000E9D96 File Offset: 0x000E7F96
		public bool IsPlaying()
		{
			return this.m_nTrackState == OCU3RenzoMusic.OCU3RenzoTrack.State.Playing;
		}

		// Token: 0x06001D2D RID: 7469 RVA: 0x000E9DA4 File Offset: 0x000E7FA4
		public void Stop(bool bRewind = false)
		{
			if (bRewind || this.m_nTrackState == OCU3RenzoMusic.OCU3RenzoTrack.State.AwaitStop)
			{
				if (bRewind)
				{
					this.m_fTimeStamp = -1f;
					SGScriptAudio hScriptAudio = this.m_hScriptAudio;
					hScriptAudio.OnHibernateResumeCallback = (SGScriptAudio.HibernateResumeCallback)Delegate.Remove(hScriptAudio.OnHibernateResumeCallback, new SGScriptAudio.HibernateResumeCallback(this.OnHibernateSync));
				}
				this.m_nTrackState = OCU3RenzoMusic.OCU3RenzoTrack.State.Stopped;
				if (this.m_hScriptAudio.HasDedicatedInstance())
				{
					this.m_hScriptAudio.Stop(true, 0f, true);
				}
				float dsptime = SGGameAudio.DSPTIME;
				float fTimeStamp = this.m_fTimeStamp;
				return;
			}
			this.m_hScriptAudio.SetVolume(0f);
			this.m_nTrackState = OCU3RenzoMusic.OCU3RenzoTrack.State.AwaitStop;
		}

		// Token: 0x06001D2E RID: 7470 RVA: 0x000E9E40 File Offset: 0x000E8040
		public void Play(bool bSilent = false)
		{
			if (this.m_nTrackState < OCU3RenzoMusic.OCU3RenzoTrack.State.Playing && this.m_hScriptAudio.CanPlay())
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
					this.m_nTrackState = OCU3RenzoMusic.OCU3RenzoTrack.State.Playing;
				}
			}
		}

		// Token: 0x06001D2F RID: 7471 RVA: 0x000E9EEE File Offset: 0x000E80EE
		public bool IsSynchronizePending(out float fSynchronizeTimeStamp)
		{
			fSynchronizeTimeStamp = this.m_fSynchronizeTimeStamp;
			return this.m_bSynchronizePending;
		}

		// Token: 0x06001D30 RID: 7472 RVA: 0x000E9F00 File Offset: 0x000E8100
		public void SynchronizePlayback(float fSynchronizeTimeStamp)
		{
			this.m_fTimeStamp = fSynchronizeTimeStamp;
			if (this.m_nTrackState != OCU3RenzoMusic.OCU3RenzoTrack.State.Stopped)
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

		// Token: 0x06001D31 RID: 7473 RVA: 0x000E9F89 File Offset: 0x000E8189
		private void OnHibernateSync(SGScriptAudio hScriptAudio, float fPlaybackTimeStamp)
		{
			this.m_bSynchronizePending = true;
			this.m_fSynchronizeTimeStamp = fPlaybackTimeStamp;
		}

		// Token: 0x040024C2 RID: 9410
		private float m_fTimeStamp = -1f;

		// Token: 0x040024C3 RID: 9411
		private OCU3RenzoMusic.OCU3RenzoTrack.State m_nTrackState;

		// Token: 0x040024C4 RID: 9412
		private bool m_bSynchronizePending;

		// Token: 0x040024C5 RID: 9413
		private float m_fSynchronizeTimeStamp = -1f;

		// Token: 0x040024C6 RID: 9414
		private SGScriptAudio m_hScriptAudio = new SGScriptAudio();

		// Token: 0x02000509 RID: 1289
		public enum State
		{
			// Token: 0x04002F05 RID: 12037
			Stopped,
			// Token: 0x04002F06 RID: 12038
			AwaitStop,
			// Token: 0x04002F07 RID: 12039
			Playing
		}
	}

	// Token: 0x020002F8 RID: 760
	public class OCU3RenzoMusicEvent
	{
		// Token: 0x040024C7 RID: 9415
		public float fVolumeScaler = 1f;

		// Token: 0x040024C8 RID: 9416
		public float fTargetVolume;

		// Token: 0x040024C9 RID: 9417
		public float fCurrentVolume;

		// Token: 0x040024CA RID: 9418
		public float fAdjustVolumeDuration;

		// Token: 0x040024CB RID: 9419
		public OCU3RenzoMusic.OCU3RenzoTrack hMusicTrack = new OCU3RenzoMusic.OCU3RenzoTrack();
	}

	// Token: 0x020002F9 RID: 761
	public enum TrackVolumeMode
	{
		// Token: 0x040024CD RID: 9421
		Falloff,
		// Token: 0x040024CE RID: 9422
		Interact
	}
}
