using System;
using System.Collections.Generic;

// Token: 0x020000D9 RID: 217
public class InterrogationMusic
{
	// Token: 0x06000A6D RID: 2669 RVA: 0x00047854 File Offset: 0x00045A54
	public void Init(MazeManLogic hMazeManLogic)
	{
		this.m_hMusicEventLookup.Clear();
		for (int i = 0; i < hMazeManLogic.musicScenarios.Count; i++)
		{
			for (int j = 0; j < hMazeManLogic.musicScenarios[i].activeTracks.Count; j++)
			{
				MazeManLogic.ScenarioTrack scenarioTrack = hMazeManLogic.musicScenarios[i].activeTracks[j];
				InterrogationMusic.InterrogationMusicEvent interrogationMusicEvent;
				if (scenarioTrack.musicPreset != null && !this.m_hMusicEventLookup.TryGetValue(scenarioTrack.musicPreset, out interrogationMusicEvent))
				{
					interrogationMusicEvent = new InterrogationMusic.InterrogationMusicEvent();
					interrogationMusicEvent.hMusicTrack.SetAudioPreset(scenarioTrack.musicPreset);
					this.m_hMusicEvents.Add(interrogationMusicEvent);
					this.m_hMusicEventLookup.Add(scenarioTrack.musicPreset, interrogationMusicEvent);
				}
			}
		}
	}

	// Token: 0x06000A6E RID: 2670 RVA: 0x0004791C File Offset: 0x00045B1C
	public void OnReset()
	{
		this.m_bFirstPlaybackPending = true;
		for (int i = 0; i < this.m_hMusicEvents.Count; i++)
		{
			InterrogationMusic.InterrogationMusicEvent interrogationMusicEvent = this.m_hMusicEvents[i];
			interrogationMusicEvent.hMusicTrack.Stop(true);
			interrogationMusicEvent.fAdjustVolumeDuration = 0f;
			interrogationMusicEvent.fCurrentVolume = (interrogationMusicEvent.fTargetVolume = 0f);
		}
	}

	// Token: 0x06000A6F RID: 2671 RVA: 0x0004797C File Offset: 0x00045B7C
	public void OnScenarioChanged(MazeManLogic.MusicScenario hScenario)
	{
		for (int i = 0; i < this.m_hMusicEvents.Count; i++)
		{
			InterrogationMusic.InterrogationMusicEvent interrogationMusicEvent = this.m_hMusicEvents[i];
			interrogationMusicEvent.fTargetVolume = 0f;
			interrogationMusicEvent.fAdjustVolumeDuration = MazeManLogic.Instance.musicTrackFadeOut;
			if (this.m_bFirstPlaybackPending)
			{
				interrogationMusicEvent.hMusicTrack.Play(true);
			}
		}
		for (int j = 0; j < hScenario.activeTracks.Count; j++)
		{
			MazeManLogic.ScenarioTrack scenarioTrack = hScenario.activeTracks[j];
			InterrogationMusic.InterrogationMusicEvent interrogationMusicEvent2;
			if (this.m_hMusicEventLookup.TryGetValue(scenarioTrack.musicPreset, out interrogationMusicEvent2))
			{
				interrogationMusicEvent2.fTargetVolume = scenarioTrack.targetVolume;
				interrogationMusicEvent2.fAdjustVolumeDuration = MazeManLogic.Instance.musicTrackFadeIn;
			}
		}
		this.m_bFirstPlaybackPending = false;
	}

	// Token: 0x06000A70 RID: 2672 RVA: 0x00047A38 File Offset: 0x00045C38
	public void OnUpdate(float fDeltaTime)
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
			InterrogationMusic.InterrogationMusicEvent interrogationMusicEvent = this.m_hMusicEvents[k];
			if (interrogationMusicEvent.fAdjustVolumeDuration > 0.001f)
			{
				if (interrogationMusicEvent.fTargetVolume >= interrogationMusicEvent.fCurrentVolume)
				{
					interrogationMusicEvent.fCurrentVolume += fDeltaTime / interrogationMusicEvent.fAdjustVolumeDuration;
					if (interrogationMusicEvent.fCurrentVolume >= interrogationMusicEvent.fTargetVolume)
					{
						interrogationMusicEvent.fAdjustVolumeDuration = 0f;
						interrogationMusicEvent.fCurrentVolume = interrogationMusicEvent.fTargetVolume;
					}
				}
				else if (interrogationMusicEvent.fTargetVolume < interrogationMusicEvent.fCurrentVolume)
				{
					interrogationMusicEvent.fCurrentVolume -= fDeltaTime / interrogationMusicEvent.fAdjustVolumeDuration;
					if (interrogationMusicEvent.fCurrentVolume <= interrogationMusicEvent.fTargetVolume)
					{
						interrogationMusicEvent.fAdjustVolumeDuration = 0f;
						interrogationMusicEvent.fCurrentVolume = interrogationMusicEvent.fTargetVolume;
					}
				}
			}
			if (interrogationMusicEvent.fCurrentVolume > 0f)
			{
				if (!interrogationMusicEvent.hMusicTrack.IsPlaying())
				{
					interrogationMusicEvent.hMusicTrack.Play(false);
				}
				else
				{
					interrogationMusicEvent.hMusicTrack.SetVolume(interrogationMusicEvent.fCurrentVolume);
				}
			}
			else if (!interrogationMusicEvent.hMusicTrack.IsStopped())
			{
				interrogationMusicEvent.hMusicTrack.Stop(false);
			}
		}
	}

	// Token: 0x04000B10 RID: 2832
	private bool m_bFirstPlaybackPending = true;

	// Token: 0x04000B11 RID: 2833
	private List<InterrogationMusic.InterrogationMusicEvent> m_hMusicEvents = new List<InterrogationMusic.InterrogationMusicEvent>();

	// Token: 0x04000B12 RID: 2834
	private Dictionary<AudioPreset, InterrogationMusic.InterrogationMusicEvent> m_hMusicEventLookup = new Dictionary<AudioPreset, InterrogationMusic.InterrogationMusicEvent>();

	// Token: 0x020002E0 RID: 736
	public class InterrogationTrack
	{
		// Token: 0x06001CEC RID: 7404 RVA: 0x000E9375 File Offset: 0x000E7575
		public void SetAudioPreset(AudioPreset hPreset)
		{
			this.m_hScriptAudio.audioPreset = hPreset;
		}

		// Token: 0x06001CED RID: 7405 RVA: 0x000E9383 File Offset: 0x000E7583
		public string GetAudioPresetName()
		{
			if (!(this.m_hScriptAudio.audioPreset != null))
			{
				return null;
			}
			return this.m_hScriptAudio.audioPreset.name;
		}

		// Token: 0x06001CEE RID: 7406 RVA: 0x000E93AA File Offset: 0x000E75AA
		public void SetVolume(float fVolume)
		{
			this.m_hScriptAudio.SetVolume(LevelConfig.Active.audioSettings.audioFadeInOutCurve.Evaluate(fVolume));
		}

		// Token: 0x06001CEF RID: 7407 RVA: 0x000E93C7 File Offset: 0x000E75C7
		public void SetLowPass(float fLowPass)
		{
			this.m_hScriptAudio.SetLowPass(fLowPass);
		}

		// Token: 0x06001CF0 RID: 7408 RVA: 0x000E93D5 File Offset: 0x000E75D5
		public void SetReverbMix(float fReverbMix)
		{
			this.m_hScriptAudio.SetReverbMix(fReverbMix);
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x000E93E3 File Offset: 0x000E75E3
		public bool CanPlay()
		{
			return this.m_hScriptAudio.CanPlay();
		}

		// Token: 0x06001CF2 RID: 7410 RVA: 0x000E93F0 File Offset: 0x000E75F0
		public bool IsStopped()
		{
			return this.m_nTrackState == InterrogationMusic.InterrogationTrack.State.Stopped;
		}

		// Token: 0x06001CF3 RID: 7411 RVA: 0x000E93FB File Offset: 0x000E75FB
		public bool IsPlaying()
		{
			return this.m_nTrackState == InterrogationMusic.InterrogationTrack.State.Playing;
		}

		// Token: 0x06001CF4 RID: 7412 RVA: 0x000E9408 File Offset: 0x000E7608
		public void Stop(bool bRewind = false)
		{
			if (bRewind || this.m_nTrackState == InterrogationMusic.InterrogationTrack.State.AwaitStop)
			{
				if (bRewind)
				{
					this.m_fTimeStamp = -1f;
					SGScriptAudio hScriptAudio = this.m_hScriptAudio;
					hScriptAudio.OnHibernateResumeCallback = (SGScriptAudio.HibernateResumeCallback)Delegate.Remove(hScriptAudio.OnHibernateResumeCallback, new SGScriptAudio.HibernateResumeCallback(this.OnHibernateSync));
				}
				this.m_nTrackState = InterrogationMusic.InterrogationTrack.State.Stopped;
				if (this.m_hScriptAudio.HasDedicatedInstance())
				{
					this.m_hScriptAudio.Stop(true, 0f, true);
				}
				float dsptime = SGGameAudio.DSPTIME;
				float fTimeStamp = this.m_fTimeStamp;
				return;
			}
			this.m_hScriptAudio.SetVolume(0f);
			this.m_nTrackState = InterrogationMusic.InterrogationTrack.State.AwaitStop;
		}

		// Token: 0x06001CF5 RID: 7413 RVA: 0x000E94A4 File Offset: 0x000E76A4
		public void Play(bool bSilent = false)
		{
			if (this.m_nTrackState < InterrogationMusic.InterrogationTrack.State.Playing && this.m_hScriptAudio.CanPlay())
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
					this.m_hScriptAudio.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
					this.m_hScriptAudio.PlayDedicated(0f, num);
					this.m_hScriptAudio.SetVolume(0f);
					this.m_nTrackState = InterrogationMusic.InterrogationTrack.State.Playing;
				}
			}
		}

		// Token: 0x06001CF6 RID: 7414 RVA: 0x000E9552 File Offset: 0x000E7752
		public bool IsSynchronizePending(out float fSynchronizeTimeStamp)
		{
			fSynchronizeTimeStamp = this.m_fSynchronizeTimeStamp;
			return this.m_bSynchronizePending;
		}

		// Token: 0x06001CF7 RID: 7415 RVA: 0x000E9564 File Offset: 0x000E7764
		public void SynchronizePlayback(float fSynchronizeTimeStamp)
		{
			this.m_fTimeStamp = fSynchronizeTimeStamp;
			if (this.m_nTrackState != InterrogationMusic.InterrogationTrack.State.Stopped)
			{
				if (this.m_hScriptAudio.HasDedicatedInstance())
				{
					this.m_hScriptAudio.Stop(true, 0f, true);
				}
				float num = SGGameAudio.DSPTIME - this.m_fTimeStamp;
				this.m_hScriptAudio.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
				this.m_hScriptAudio.PlayDedicated(0f, num);
				this.m_hScriptAudio.SetVolume(0f);
			}
			this.m_bSynchronizePending = false;
			this.m_fSynchronizeTimeStamp = -1f;
		}

		// Token: 0x06001CF8 RID: 7416 RVA: 0x000E95ED File Offset: 0x000E77ED
		private void OnHibernateSync(SGScriptAudio hScriptAudio, float fPlaybackTimeStamp)
		{
			this.m_bSynchronizePending = true;
			this.m_fSynchronizeTimeStamp = fPlaybackTimeStamp;
		}

		// Token: 0x04002463 RID: 9315
		private float m_fTimeStamp = -1f;

		// Token: 0x04002464 RID: 9316
		private InterrogationMusic.InterrogationTrack.State m_nTrackState;

		// Token: 0x04002465 RID: 9317
		private bool m_bSynchronizePending;

		// Token: 0x04002466 RID: 9318
		private float m_fSynchronizeTimeStamp = -1f;

		// Token: 0x04002467 RID: 9319
		private SGScriptAudio m_hScriptAudio = new SGScriptAudio();

		// Token: 0x02000505 RID: 1285
		public enum State
		{
			// Token: 0x04002EF5 RID: 12021
			Stopped,
			// Token: 0x04002EF6 RID: 12022
			AwaitStop,
			// Token: 0x04002EF7 RID: 12023
			Playing
		}
	}

	// Token: 0x020002E1 RID: 737
	public class InterrogationMusicEvent
	{
		// Token: 0x04002468 RID: 9320
		public float fTargetVolume;

		// Token: 0x04002469 RID: 9321
		public float fCurrentVolume;

		// Token: 0x0400246A RID: 9322
		public float fAdjustVolumeDuration;

		// Token: 0x0400246B RID: 9323
		public InterrogationMusic.InterrogationTrack hMusicTrack = new InterrogationMusic.InterrogationTrack();
	}
}
