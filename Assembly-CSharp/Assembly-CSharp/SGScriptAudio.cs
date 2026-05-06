using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000033 RID: 51
[Serializable]
public class SGScriptAudio : SGGameAudio.IUpdateCallback
{
	// Token: 0x060001AA RID: 426 RVA: 0x0000F08C File Offset: 0x0000D28C
	private bool HasFlag(SGScriptAudio.AudioFlags nFlags)
	{
		return (this.m_nExternalFlags & (int)nFlags) != 0;
	}

	// Token: 0x060001AB RID: 427 RVA: 0x0000F099 File Offset: 0x0000D299
	public void Clear()
	{
		if (this.HasDedicatedInstance())
		{
			this.Stop(true, 0f, false);
		}
		this.simpleClip = null;
		this.audioPreset = null;
	}

	// Token: 0x060001AC RID: 428 RVA: 0x0000F0BE File Offset: 0x0000D2BE
	public bool CanPlay()
	{
		return this.simpleClip != null || this.audioPreset != null;
	}

	// Token: 0x060001AD RID: 429 RVA: 0x0000F0DC File Offset: 0x0000D2DC
	public bool IsSimpleClip()
	{
		return this.simpleClip != null;
	}

	// Token: 0x060001AE RID: 430 RVA: 0x0000F0EA File Offset: 0x0000D2EA
	public bool IsAudioPreset()
	{
		return this.audioPreset != null;
	}

	// Token: 0x060001AF RID: 431 RVA: 0x0000F0F8 File Offset: 0x0000D2F8
	public bool IsSameSourceAudio(SGScriptAudio hScriptAudio)
	{
		return this.simpleClip == hScriptAudio.simpleClip && this.audioPreset == hScriptAudio.audioPreset;
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x0000F120 File Offset: 0x0000D320
	public void CopyFrom(SGScriptAudio hTemplate)
	{
		this.simpleClip = hTemplate.simpleClip;
		this.audioPreset = hTemplate.audioPreset;
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x0000F13A File Offset: 0x0000D33A
	public bool HasDedicatedInstance()
	{
		return this.m_hDedicatedPool.Count > 0 || this.m_hDedicatedInUse.Count > 0;
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x0000F15A File Offset: 0x0000D35A
	public float GetPlaybackLength()
	{
		if (this.IsSimpleClip())
		{
			return this.simpleClip.length;
		}
		if (this.IsAudioPreset())
		{
			return this.m_fPresetPlaybackLoopEnd;
		}
		return 0f;
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x0000F184 File Offset: 0x0000D384
	public int GetPlayEventCount()
	{
		if (this.IsSimpleClip())
		{
			return 1;
		}
		if (this.IsAudioPreset())
		{
			return this.audioPreset.hPlayEvents.Count;
		}
		return 0;
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x0000F1AC File Offset: 0x0000D3AC
	public static void PlayOnce(AudioPreset audioPreset, SGGameAudio.CHANNEL.ID nChannel, Vector3? vWorldPos = null, float fDelay = 0f, float fVolumeScaler = 1f, AnimationCurve hFalloff = null, float fFalloffMinDist = 0f, float fFalloffMaxDist = 0f)
	{
		if (audioPreset == null)
		{
			return;
		}
		List<AudioPreset.PlayEvent.Clip> playbackClipList = SGScriptAudio.SharedLists.GetPlaybackClipList();
		float num = 0f;
		int i = 0;
		int count = audioPreset.hPlayEvents.Count;
		while (i < count)
		{
			AudioPreset.PlayEvent.Clip nextClipInPlayEvent = audioPreset.GetNextClipInPlayEvent(i);
			if (nextClipInPlayEvent != null && nextClipInPlayEvent.hSound != null)
			{
				AudioPreset.PlayEvent playEvent = audioPreset.hPlayEvents[i];
				num = Mathf.Max(num, playEvent.fDelay + nextClipInPlayEvent.hSound.length);
			}
			playbackClipList.Add(nextClipInPlayEvent);
			i++;
		}
		if (!string.IsNullOrEmpty(audioPreset.caption))
		{
			SGFW.GameLogic.LevelLogic.GetLevelUI().TriggerAudioCaption(audioPreset.caption, audioPreset.captionDelay, audioPreset.captionDisplayTime, false);
		}
		SGGameAudio gameAudio = SGFW.GameAudio;
		SGGameRumble gameRumble = SGFW.GameRumble;
		int j = 0;
		int count2 = audioPreset.hPlayEvents.Count;
		while (j < count2)
		{
			AudioPreset.PlayEvent.Clip clip = playbackClipList[j];
			if (clip != null)
			{
				AudioPreset.PlayEvent playEvent2 = audioPreset.hPlayEvents[j];
				float num2 = fDelay + playEvent2.fDelay;
				gameAudio.PlayOnce(clip.hSound, nChannel, global::UnityEngine.Random.Range(clip.fVolumeMin, clip.fVolumeMax) * audioPreset.fGlobalVolume * fVolumeScaler, global::UnityEngine.Random.Range(clip.fPitchMin, clip.fPitchMax), num2, vWorldPos, audioPreset.fGlobalReverb, clip.fPanning, clip.fFadeIn, clip.fFadeOut, hFalloff, fFalloffMinDist, fFalloffMaxDist);
				if (playEvent2.hRumblePreset != null && gameRumble != null)
				{
					gameRumble.PushRumblePreset(playEvent2.hRumblePreset, SGGameRumble.RumbleLayerMask.Game, num2, 0f);
				}
			}
			j++;
		}
		playbackClipList.Clear();
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x0000F364 File Offset: 0x0000D564
	public void PlayOnce(SGGameAudio.CHANNEL.ID nChannel, Vector3? vWorldPos = null, float fDelay = 0f, float fVolumeScaler = 1f, AnimationCurve hFalloff = null, float fFalloffMinDist = 0f, float fFalloffMaxDist = 0f)
	{
		if (!this.IsSimpleClip())
		{
			if (this.IsAudioPreset())
			{
				SGScriptAudio.PlayOnce(this.audioPreset, nChannel, vWorldPos, fDelay, fVolumeScaler, hFalloff, fFalloffMinDist, fFalloffMaxDist);
			}
			return;
		}
		SGGameAudio gameAudio = SGFW.GameAudio;
		if (vWorldPos != null)
		{
			gameAudio.PlayOnce(this.simpleClip, nChannel, fVolumeScaler, 1f, fDelay, new Vector3?(vWorldPos.Value), 1f, 0f, 0f, 0f, hFalloff, fFalloffMinDist, fFalloffMaxDist);
			return;
		}
		gameAudio.PlayOnce(this.simpleClip, nChannel, fVolumeScaler, 1f, fDelay, null, 1f, 0f, 0f, 0f, hFalloff, fFalloffMinDist, fFalloffMaxDist);
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x0000F420 File Offset: 0x0000D620
	public void PrepareDedicated(bool bLoop, SGGameAudio.CHANNEL.ID nChannel = SGGameAudio.CHANNEL.ID.SFX, bool bLowPassEnabled = false)
	{
		if (this.HasDedicatedInstance())
		{
			return;
		}
		this.m_bDedicatedPlaybackIsLoop = bLoop;
		this.m_nDedicatedPlaybackChannel = nChannel;
		this.m_bDedicatedPlaybackLowPassEnabled = bLowPassEnabled;
		if (this.IsSimpleClip())
		{
			SGScriptAudio.DedicatedAudio instance = SGScriptAudio.l_hSharedDedicatedAudioPool.GetInstance();
			instance.hHandle = SGFW.GameAudio.GetDedicatedAudioHandle(this.simpleClip, this.m_bDedicatedPlaybackIsLoop, this.m_bDedicatedPlaybackLowPassEnabled, this.m_nDedicatedPlaybackChannel);
			this.m_hDedicatedPool.Add(instance);
			return;
		}
		if (this.IsAudioPreset())
		{
			this.m_fPresetPlaybackLoopStart = Mathf.Max(0f, this.audioPreset.fLoopStart);
			this.m_fPresetPlaybackLoopEnd = ((this.audioPreset.fLoopEnd > 0f) ? this.audioPreset.fLoopEnd : this.audioPreset.GetTotalLength());
			int num = 0;
			int i = 0;
			int count = this.audioPreset.hPlayEvents.Count;
			while (i < count)
			{
				AudioPreset.PlayEvent playEvent = this.audioPreset.hPlayEvents[i];
				if (playEvent.hClips.Count == 1 && playEvent.nEventFeature != AudioPreset.PlayEvent.EventFeature.PlayOnce)
				{
					float longestClipLength = playEvent.GetLongestClipLength();
					float num2;
					if (AudioPreset.IsPlayingAcrossLoopSpan(playEvent.fDelay, longestClipLength, this.m_fPresetPlaybackLoopStart, this.m_fPresetPlaybackLoopEnd, out num2))
					{
						if (num2 > 0.016666668f)
						{
							num += 2;
						}
						else
						{
							num++;
						}
					}
					else if (AudioPreset.IsWithinLoopSpan(playEvent.fDelay, longestClipLength, this.m_fPresetPlaybackLoopStart, this.m_fPresetPlaybackLoopEnd) && playEvent.nEventFeature == AudioPreset.PlayEvent.EventFeature.Repeat && playEvent.IsRepeatable(this.m_fPresetPlaybackLoopStart, this.m_fPresetPlaybackLoopEnd))
					{
						num++;
					}
				}
				i++;
			}
			num = Mathf.Max(1, num);
			int j = 0;
			int num3 = num;
			while (j < num3)
			{
				SGScriptAudio.DedicatedAudio instance2 = SGScriptAudio.l_hSharedDedicatedAudioPool.GetInstance();
				instance2.hHandle = SGFW.GameAudio.GetDedicatedAudioHandle(null, false, this.m_bDedicatedPlaybackLowPassEnabled, this.m_nDedicatedPlaybackChannel);
				this.m_hDedicatedPool.Add(instance2);
				j++;
			}
		}
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x0000F60C File Offset: 0x0000D80C
	private SGScriptAudio.DedicatedAudio GetDedicatedForUse()
	{
		if (this.m_hDedicatedPool.Count == 0)
		{
			SGScriptAudio.DedicatedAudio instance = SGScriptAudio.l_hSharedDedicatedAudioPool.GetInstance();
			if (this.IsSimpleClip())
			{
				instance.hHandle = SGFW.GameAudio.GetDedicatedAudioHandle(this.simpleClip, this.m_bDedicatedPlaybackIsLoop, this.m_bDedicatedPlaybackLowPassEnabled, this.m_nDedicatedPlaybackChannel);
			}
			else
			{
				instance.hHandle = SGFW.GameAudio.GetDedicatedAudioHandle(null, false, this.m_bDedicatedPlaybackLowPassEnabled, this.m_nDedicatedPlaybackChannel);
			}
			this.m_hDedicatedPool.Add(instance);
		}
		SGScriptAudio.DedicatedAudio dedicatedAudio = this.m_hDedicatedPool.PopAtIndex(this.m_hDedicatedPool.Count - 1);
		this.m_hDedicatedInUse.Add(dedicatedAudio);
		return dedicatedAudio;
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x0000F6B4 File Offset: 0x0000D8B4
	private bool SetupDedicatedForUse(AudioPreset.PlayEvent.Clip hClip, bool bLoop, out SGScriptAudio.DedicatedAudio hDedicatedAudio)
	{
		if (hClip != null && hClip.hSound != null)
		{
			hDedicatedAudio = this.GetDedicatedForUse();
			hDedicatedAudio.fClipFadeIn = hClip.fFadeIn;
			hDedicatedAudio.fClipFadeOut = hClip.fFadeOut;
			hDedicatedAudio.fClipLength = hClip.hSound.length;
			hDedicatedAudio.fPlaybackPitch = global::UnityEngine.Random.Range(hClip.fPitchMin, hClip.fPitchMax);
			hDedicatedAudio.fPlaybackVolume = global::UnityEngine.Random.Range(hClip.fVolumeMin, hClip.fVolumeMax) * this.audioPreset.fGlobalVolume;
			hDedicatedAudio.fPlaybackPanning = hClip.fPanning;
			hDedicatedAudio.fPlaybackReverbMix = this.audioPreset.fGlobalReverb;
			hDedicatedAudio.hHandle.SetAudioClip(hClip.hSound, bLoop);
			hDedicatedAudio.hHandle.SetPitch(hDedicatedAudio.fPlaybackPitch);
			hDedicatedAudio.hHandle.SetVolume(hDedicatedAudio.fPlaybackVolume);
			hDedicatedAudio.hHandle.SetPanning(hDedicatedAudio.fPlaybackPanning);
			hDedicatedAudio.hHandle.SetReverbMix(hDedicatedAudio.fPlaybackReverbMix);
			return true;
		}
		hDedicatedAudio = null;
		return false;
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x0000F7CC File Offset: 0x0000D9CC
	private bool SetupDedicatedForUse(SGScriptAudio.DedicatedAudio hTemplate, out SGScriptAudio.DedicatedAudio hDedicatedAudio)
	{
		if (hTemplate != null)
		{
			hDedicatedAudio = this.GetDedicatedForUse();
			hDedicatedAudio.CopyFrom(hTemplate);
			hDedicatedAudio.hHandle.CopyAudioClipFromHandle(hTemplate.hHandle);
			hDedicatedAudio.hHandle.SetPitch(hDedicatedAudio.fPlaybackPitch);
			hDedicatedAudio.hHandle.SetVolume(hDedicatedAudio.fPlaybackVolume);
			hDedicatedAudio.hHandle.SetPanning(hDedicatedAudio.fPlaybackPanning);
			hDedicatedAudio.hHandle.SetReverbMix(hDedicatedAudio.fPlaybackReverbMix);
			return true;
		}
		hDedicatedAudio = null;
		return false;
	}

	// Token: 0x060001BA RID: 442 RVA: 0x0000F850 File Offset: 0x0000DA50
	public void PlayDedicated(float fFadeIn = 0f, float fPlaybackOffset = 0f)
	{
		if (!this.HasDedicatedInstance())
		{
			return;
		}
		if (SGGameLogic.FRAMECOUNT == 0)
		{
			this.m_bQueuePlayDedicated = true;
			this.m_fQueuePlayDedicatedFadeIn = fFadeIn;
			this.m_fQueuePlayDedicatedPlaybackOffset = fPlaybackOffset;
			SGFW.GameAudio.RegisterUpdateCallback(this);
			return;
		}
		if (this.IsSimpleClip())
		{
			SGScriptAudio.DedicatedAudio dedicatedForUse = this.GetDedicatedForUse();
			if (dedicatedForUse != null)
			{
				dedicatedForUse.hHandle.Play(fFadeIn, fPlaybackOffset, 0f);
			}
		}
		else if (this.IsAudioPreset())
		{
			this.m_hGameRumble = SGFW.GameRumble;
			if (this.m_fPresetPlaybackTimeStamp < 0f)
			{
				float num = fPlaybackOffset;
				this.m_fPresetPlaybackTimeStamp = SGGameAudio.DSPTIME - fPlaybackOffset;
				if (!string.IsNullOrEmpty(this.audioPreset.caption))
				{
					this.m_hLevelUI = SGFW.GameLogic.LevelLogic.GetLevelUI();
					if (this.m_hLevelUI != null)
					{
						this.m_nAudioCaptionHandle = this.m_hLevelUI.TriggerAudioCaption(this.audioPreset.caption, this.audioPreset.captionDelay, this.audioPreset.captionDisplayTime, this.m_bDedicatedPlaybackIsLoop);
					}
				}
				if (this.m_bDedicatedPlaybackIsLoop)
				{
					if (this.audioPreset.rumbleLoop != null && this.m_hGameRumble != null)
					{
						this.m_hRunningRumbleHandles.Add(this.m_hGameRumble.PushRumblePresetLooped(this.audioPreset.rumbleLoop, SGGameRumble.RumbleLayerMask.Game, -fPlaybackOffset, fPlaybackOffset));
					}
					if (this.audioPreset.bLoopRandomPlayback)
					{
						fPlaybackOffset = global::UnityEngine.Random.Range(0f, this.m_fPresetPlaybackLoopEnd * 0.9f);
						num = fPlaybackOffset;
						this.m_fPresetPlaybackTimeStamp = SGGameAudio.DSPTIME - fPlaybackOffset;
					}
					else if (fPlaybackOffset >= this.m_fPresetPlaybackLoopEnd)
					{
						float num2 = fPlaybackOffset - this.m_fPresetPlaybackLoopStart;
						float num3 = this.m_fPresetPlaybackLoopEnd - this.m_fPresetPlaybackLoopStart;
						this.m_nPresetPlaybackLoopCount = (int)(num2 / Mathf.Max(Mathf.Epsilon, num3));
						fPlaybackOffset -= this.m_fPresetPlaybackLoopStart;
						fPlaybackOffset -= (float)this.m_nPresetPlaybackLoopCount * num3;
						fPlaybackOffset = Mathf.Max(fPlaybackOffset, 0f);
					}
				}
				int i = 0;
				int count = this.audioPreset.hPlayEvents.Count;
				while (i < count)
				{
					AudioPreset.PlayEvent playEvent = this.audioPreset.hPlayEvents[i];
					if (playEvent.nEventFeature == AudioPreset.PlayEvent.EventFeature.PlayOnce)
					{
						if (this.m_nPresetPlaybackLoopCount > 0)
						{
							this.m_hPresetConsumedEvents.Add(playEvent);
						}
					}
					else if (playEvent.hClips.Count == 1)
					{
						float longestClipLength = playEvent.GetLongestClipLength();
						float num4;
						if (AudioPreset.IsPlayingAcrossLoopSpan(playEvent.fDelay, longestClipLength, this.m_fPresetPlaybackLoopStart, this.m_fPresetPlaybackLoopEnd, out num4))
						{
							SGScriptAudio.DedicatedAudio dedicatedAudio3;
							if (num4 > 0.016666668f)
							{
								SGScriptAudio.DedicatedAudio dedicatedAudio;
								if (this.SetupDedicatedForUse(this.audioPreset.GetNextClipInPlayEvent(i), false, out dedicatedAudio))
								{
									SGScriptAudio.DedicatedAudio dedicatedAudio2;
									this.SetupDedicatedForUse(dedicatedAudio, out dedicatedAudio2);
									SGScriptAudio.DedicatedOverlap dedicatedOverlap = new SGScriptAudio.DedicatedOverlap(num4, dedicatedAudio, dedicatedAudio2);
									if (playEvent.nEventFeature == AudioPreset.PlayEvent.EventFeature.NoFadeDuringOverlap)
									{
										dedicatedOverlap.SetNoFadeDuringOverlap(true);
									}
									dedicatedOverlap.BeginPlayback(fFadeIn, num, playEvent.fDelay);
									this.m_hDedicatedOverlapLoops.Add(dedicatedOverlap);
								}
							}
							else if (this.SetupDedicatedForUse(this.audioPreset.GetNextClipInPlayEvent(i), this.m_bDedicatedPlaybackIsLoop, out dedicatedAudio3))
							{
								float num5 = Mathf.Max(fPlaybackOffset - playEvent.fDelay, 0f);
								float num6 = ((dedicatedAudio3.fClipFadeIn > 0f) ? dedicatedAudio3.fClipFadeIn : fFadeIn);
								dedicatedAudio3.hHandle.Play(num6, num5, playEvent.fDelay - fPlaybackOffset);
								if (!this.m_bDedicatedPlaybackIsLoop && dedicatedAudio3.fClipFadeOut > 0f && num5 < dedicatedAudio3.fClipLength)
								{
									float num7 = (dedicatedAudio3.fClipLength - num5) / dedicatedAudio3.fPlaybackPitch;
									if (num7 >= dedicatedAudio3.fClipFadeOut)
									{
										dedicatedAudio3.hHandle.SetDelayedFadeOut(dedicatedAudio3.fClipFadeOut, num7 - dedicatedAudio3.fClipFadeOut);
									}
									else
									{
										dedicatedAudio3.hHandle.SetDelayedFadeOut(num7, 0f);
									}
								}
							}
							this.m_hPresetConsumedEvents.Add(playEvent);
						}
						else if (AudioPreset.IsWithinLoopSpan(playEvent.fDelay, longestClipLength, this.m_fPresetPlaybackLoopStart, this.m_fPresetPlaybackLoopEnd) && playEvent.nEventFeature == AudioPreset.PlayEvent.EventFeature.Repeat && playEvent.IsRepeatable(this.m_fPresetPlaybackLoopStart, this.m_fPresetPlaybackLoopEnd))
						{
							SGScriptAudio.DedicatedAudio dedicatedAudio4;
							if (this.SetupDedicatedForUse(this.audioPreset.GetNextClipInPlayEvent(i), this.m_bDedicatedPlaybackIsLoop, out dedicatedAudio4))
							{
								float num8 = Mathf.Max(fPlaybackOffset - playEvent.fDelay, 0f);
								float num9 = ((dedicatedAudio4.fClipFadeIn > 0f) ? dedicatedAudio4.fClipFadeIn : fFadeIn);
								dedicatedAudio4.hHandle.Play(num9, num8, playEvent.fDelay - fPlaybackOffset);
								if (!this.m_bDedicatedPlaybackIsLoop && dedicatedAudio4.fClipFadeOut > 0f && num8 < dedicatedAudio4.fClipLength)
								{
									float num10 = (dedicatedAudio4.fClipLength - num8) / dedicatedAudio4.fPlaybackPitch;
									if (num10 >= dedicatedAudio4.fClipFadeOut)
									{
										dedicatedAudio4.hHandle.SetDelayedFadeOut(dedicatedAudio4.fClipFadeOut, num10 - dedicatedAudio4.fClipFadeOut);
									}
									else
									{
										dedicatedAudio4.hHandle.SetDelayedFadeOut(num10, 0f);
									}
								}
							}
							this.m_hPresetConsumedEvents.Add(playEvent);
						}
					}
					i++;
				}
			}
			else
			{
				this.m_nPresetPlaybackLoopCount++;
				fPlaybackOffset += this.m_fPresetPlaybackLoopStart;
			}
			int j = 0;
			int count2 = this.audioPreset.hPlayEvents.Count;
			while (j < count2)
			{
				AudioPreset.PlayEvent playEvent2 = this.audioPreset.hPlayEvents[j];
				if (!this.m_hPresetConsumedEvents.Contains(playEvent2))
				{
					if (playEvent2.hRumblePreset != null && this.m_hGameRumble != null)
					{
						this.m_hRunningRumbleHandles.Add(this.m_hGameRumble.PushRumblePreset(playEvent2.hRumblePreset, SGGameRumble.RumbleLayerMask.Game, playEvent2.fDelay - fPlaybackOffset, fPlaybackOffset));
					}
					AudioPreset.PlayEvent.Clip nextClipInPlayEvent = this.audioPreset.GetNextClipInPlayEvent(j);
					SGScriptAudio.DedicatedAudio dedicatedAudio5;
					if (this.SetupDedicatedForUse(nextClipInPlayEvent, false, out dedicatedAudio5))
					{
						float num11 = Mathf.Max(fPlaybackOffset - playEvent2.fDelay, 0f);
						float num12 = ((dedicatedAudio5.fClipFadeIn > 0f) ? dedicatedAudio5.fClipFadeIn : fFadeIn);
						dedicatedAudio5.hHandle.Play(num12, num11, playEvent2.fDelay - fPlaybackOffset);
						if (dedicatedAudio5.fClipFadeOut > 0f && num11 < dedicatedAudio5.fClipLength)
						{
							float num13 = (dedicatedAudio5.fClipLength - num11) / dedicatedAudio5.fPlaybackPitch;
							if (num13 >= dedicatedAudio5.fClipFadeOut)
							{
								dedicatedAudio5.hHandle.SetDelayedFadeOut(dedicatedAudio5.fClipFadeOut, num13 - dedicatedAudio5.fClipFadeOut);
							}
							else
							{
								dedicatedAudio5.hHandle.SetDelayedFadeOut(num13, 0f);
							}
						}
					}
					if (playEvent2.nEventFeature == AudioPreset.PlayEvent.EventFeature.PlayOnce || (this.m_fPresetPlaybackLoopStart > 0f && playEvent2.fDelay < this.m_fPresetPlaybackLoopStart - 0.016666668f))
					{
						this.m_hPresetConsumedEvents.Add(playEvent2);
					}
				}
				j++;
			}
		}
		if (this.HasDedicatedInstance())
		{
			SGFW.GameAudio.RegisterUpdateCallback(this);
			this.ApplyExternalProperties();
		}
	}

	// Token: 0x060001BB RID: 443 RVA: 0x0000FF34 File Offset: 0x0000E134
	public void Stop(bool bReturnToPool = false, float fFadeOut = 0f, bool bForceNoFadeOut = false)
	{
		if (this.HasDedicatedInstance())
		{
			SGFW.GameAudio.UnregisterUpdateCallback(this);
		}
		if (this.m_hRunningRumbleHandles.Count > 0)
		{
			if (this.m_hGameRumble != null)
			{
				this.m_hGameRumble.StopRumble(this.m_hRunningRumbleHandles, bForceNoFadeOut ? 0f : fFadeOut);
			}
			this.m_hRunningRumbleHandles.Clear();
		}
		if (this.m_nAudioCaptionHandle != 0)
		{
			if (this.m_hLevelUI != null)
			{
				this.m_hLevelUI.StopAudioCaption(this.m_nAudioCaptionHandle);
			}
			this.m_nAudioCaptionHandle = 0;
		}
		this.m_hGameRumble = null;
		this.m_nExternalFlags = 0;
		this.m_hPresetConsumedEvents.Clear();
		this.m_nPresetPlaybackLoopCount = 0;
		this.m_fPresetPlaybackTimeStamp = -1f;
		int i = 0;
		int count = this.m_hDedicatedInUse.Count;
		while (i < count)
		{
			SGScriptAudio.DedicatedAudio dedicatedAudio = this.m_hDedicatedInUse[i];
			float num = 0f;
			if (!bForceNoFadeOut)
			{
				if (fFadeOut > 0f)
				{
					num = fFadeOut;
				}
				else if (dedicatedAudio.fClipFadeOut > 0f)
				{
					num = dedicatedAudio.fClipFadeOut;
				}
			}
			dedicatedAudio.hHandle.Stop(bReturnToPool, num);
			dedicatedAudio.OnStopPlayback();
			i++;
		}
		this.m_hDedicatedPool.AddRange(this.m_hDedicatedInUse);
		this.m_hDedicatedInUse.Clear();
		this.m_hDedicatedOverlapLoops.Clear();
		if (bReturnToPool)
		{
			this.m_bDedicatedPlaybackIsLoop = false;
			this.m_bDedicatedPlaybackLowPassEnabled = false;
			this.m_fPresetPlaybackLoopStart = (this.m_fPresetPlaybackLoopEnd = -1f);
			int j = 0;
			int count2 = this.m_hDedicatedPool.Count;
			while (j < count2)
			{
				this.m_hDedicatedPool[j].hHandle.Stop(true, 0f);
				j++;
			}
			SGScriptAudio.l_hSharedDedicatedAudioPool.ReturnInstances(this.m_hDedicatedPool);
		}
	}

	// Token: 0x060001BC RID: 444 RVA: 0x000100EA File Offset: 0x0000E2EA
	public bool IsPlaying()
	{
		return this.m_hDedicatedInUse.Count > 0 || (this.m_bDedicatedPlaybackIsLoop && this.m_fPresetPlaybackTimeStamp >= 0f);
	}

	// Token: 0x060001BD RID: 445 RVA: 0x00010118 File Offset: 0x0000E318
	public float GetCurrentTime()
	{
		if (this.HasDedicatedInstance())
		{
			if (this.IsSimpleClip() && this.m_hDedicatedInUse.Count > 0)
			{
				return this.m_hDedicatedInUse[0].hHandle.GetCurrentTime();
			}
			if (this.m_fPresetPlaybackTimeStamp >= 0f)
			{
				return SGGameAudio.DSPTIME - this.m_fPresetPlaybackTimeStamp;
			}
		}
		return 0f;
	}

	// Token: 0x060001BE RID: 446 RVA: 0x0001017C File Offset: 0x0000E37C
	public float GetOverlapLoopRelativeTime()
	{
		float num = 0f;
		if (this.HasDedicatedInstance() && this.m_fPresetPlaybackTimeStamp >= 0f && this.m_hDedicatedOverlapLoops.Count == 1)
		{
			num = this.m_hDedicatedOverlapLoops[0].GetCurrentRawTime();
		}
		return num;
	}

	// Token: 0x060001BF RID: 447 RVA: 0x000101C8 File Offset: 0x0000E3C8
	public void SetVolume(float fVolume)
	{
		if (!this.HasDedicatedInstance())
		{
			return;
		}
		this.m_fExternalVolume = fVolume;
		this.m_nExternalFlags |= 1;
		int i = 0;
		int count = this.m_hDedicatedInUse.Count;
		while (i < count)
		{
			SGScriptAudio.DedicatedAudio dedicatedAudio = this.m_hDedicatedInUse[i];
			dedicatedAudio.hHandle.SetVolume(fVolume * dedicatedAudio.fPlaybackVolume);
			i++;
		}
		if (this.m_hRunningRumbleHandles.Count > 0 && this.m_hGameRumble != null)
		{
			this.m_hGameRumble.SetRumbleScaler(this.m_hRunningRumbleHandles, fVolume);
		}
		if (this.m_nAudioCaptionHandle != 0 && this.m_hLevelUI != null)
		{
			this.m_hLevelUI.SetAudioCaptionVolume(this.m_nAudioCaptionHandle, fVolume);
		}
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x00010284 File Offset: 0x0000E484
	public void SetPitch(float fPitch)
	{
		if (!this.HasDedicatedInstance())
		{
			return;
		}
		this.m_fExternalPitch = fPitch;
		this.m_nExternalFlags |= 2;
		int i = 0;
		int count = this.m_hDedicatedInUse.Count;
		while (i < count)
		{
			SGScriptAudio.DedicatedAudio dedicatedAudio = this.m_hDedicatedInUse[i];
			dedicatedAudio.hHandle.SetPitch(fPitch * dedicatedAudio.fPlaybackPitch);
			i++;
		}
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x000102E8 File Offset: 0x0000E4E8
	public void SetPanning(float fValue)
	{
		if (!this.HasDedicatedInstance())
		{
			return;
		}
		this.m_fExternalPanning = fValue;
		this.m_nExternalFlags |= 4;
		int i = 0;
		int count = this.m_hDedicatedInUse.Count;
		while (i < count)
		{
			SGScriptAudio.DedicatedAudio dedicatedAudio = this.m_hDedicatedInUse[i];
			dedicatedAudio.hHandle.SetPanning(Mathf.Clamp(fValue + dedicatedAudio.fPlaybackPanning, -1f, 1f));
			i++;
		}
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x0001035C File Offset: 0x0000E55C
	public void SetReverbMix(float fValue)
	{
		if (!this.HasDedicatedInstance())
		{
			return;
		}
		this.m_fExternalReverbMix = fValue;
		this.m_nExternalFlags |= 8;
		int i = 0;
		int count = this.m_hDedicatedInUse.Count;
		while (i < count)
		{
			SGScriptAudio.DedicatedAudio dedicatedAudio = this.m_hDedicatedInUse[i];
			dedicatedAudio.hHandle.SetReverbMix(fValue * dedicatedAudio.fPlaybackReverbMix);
			i++;
		}
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x000103C0 File Offset: 0x0000E5C0
	public void SetPosition(Vector3? vPosition, float fSpatialBlend = 1f)
	{
		if (!this.HasDedicatedInstance())
		{
			return;
		}
		this.m_vExternalPosition = vPosition;
		this.m_fExternalSpatialBlend = fSpatialBlend;
		this.m_nExternalFlags |= 16;
		int i = 0;
		int count = this.m_hDedicatedInUse.Count;
		while (i < count)
		{
			this.m_hDedicatedInUse[i].hHandle.SetPosition(vPosition, fSpatialBlend);
			i++;
		}
		int j = 0;
		int count2 = this.m_hDedicatedPool.Count;
		while (j < count2)
		{
			this.m_hDedicatedPool[j].hHandle.SetPosition(vPosition, fSpatialBlend);
			j++;
		}
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x00010454 File Offset: 0x0000E654
	public void SetCustomFalloff(AnimationCurve hFalloff, float fMinDist = 0f, float fMaxDist = 0f)
	{
		if (!this.HasDedicatedInstance())
		{
			return;
		}
		this.m_hExternalFalloff = hFalloff;
		this.m_hExternalFalloffMinDist = fMinDist;
		this.m_hExternalFalloffMaxDist = fMaxDist;
		this.m_nExternalFlags |= 32;
		int i = 0;
		int count = this.m_hDedicatedInUse.Count;
		while (i < count)
		{
			this.m_hDedicatedInUse[i].hHandle.SetCustomFalloff(hFalloff, fMinDist, fMaxDist);
			i++;
		}
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x000104C0 File Offset: 0x0000E6C0
	public void SetLowPass(float fValue)
	{
		if (!this.HasDedicatedInstance())
		{
			return;
		}
		this.m_fExternalLowPass = fValue;
		this.m_nExternalFlags |= 64;
		int i = 0;
		int count = this.m_hDedicatedInUse.Count;
		while (i < count)
		{
			this.m_hDedicatedInUse[i].hHandle.SetLowPass(fValue);
			i++;
		}
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x0001051C File Offset: 0x0000E71C
	private void ApplyExternalProperties()
	{
		if (this.HasFlag(SGScriptAudio.AudioFlags.Volume))
		{
			this.SetVolume(this.m_fExternalVolume);
		}
		if (this.HasFlag(SGScriptAudio.AudioFlags.Pitch))
		{
			this.SetPitch(this.m_fExternalPitch);
		}
		if (this.HasFlag(SGScriptAudio.AudioFlags.Panning))
		{
			this.SetPanning(this.m_fExternalPanning);
		}
		if (this.HasFlag(SGScriptAudio.AudioFlags.LowPass))
		{
			this.SetLowPass(this.m_fExternalLowPass);
		}
		if (this.HasFlag(SGScriptAudio.AudioFlags.ReverbMix))
		{
			this.SetReverbMix(this.m_fExternalReverbMix);
		}
		if (this.HasFlag(SGScriptAudio.AudioFlags.Position))
		{
			this.SetPosition(this.m_vExternalPosition, this.m_fExternalSpatialBlend);
		}
		if (this.HasFlag(SGScriptAudio.AudioFlags.CustomFalloff))
		{
			this.SetCustomFalloff(this.m_hExternalFalloff, this.m_hExternalFalloffMinDist, this.m_hExternalFalloffMaxDist);
		}
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x000105D1 File Offset: 0x0000E7D1
	public bool OnHibernate(int nStack)
	{
		if (!this.IsPlaying())
		{
			return false;
		}
		if (this.m_nHibernateStack == -1)
		{
			this.m_nHibernateStack = nStack;
			return true;
		}
		return false;
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x000105F0 File Offset: 0x0000E7F0
	public bool OnHibernateResume(int nStack, float fTimeStampDiff)
	{
		if (this.m_nHibernateStack == nStack)
		{
			if (this.HasDedicatedInstance())
			{
				this.m_fPresetPlaybackTimeStamp += fTimeStampDiff;
				for (int i = 0; i < this.m_hDedicatedOverlapLoops.Count; i++)
				{
					this.m_hDedicatedOverlapLoops[i].OnHibernateResume(fTimeStampDiff);
				}
				if (this.OnHibernateResumeCallback != null)
				{
					this.OnHibernateResumeCallback(this, this.m_fPresetPlaybackTimeStamp);
				}
			}
			this.m_nHibernateStack = -1;
			return true;
		}
		return false;
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x00010668 File Offset: 0x0000E868
	public void OnGameAudioUpdate(float fDeltaTime)
	{
		if (!this.HasDedicatedInstance() || this.m_nHibernateStack != -1)
		{
			return;
		}
		if (this.m_bQueuePlayDedicated && SGGameLogic.FRAMECOUNT > 0)
		{
			this.PlayDedicated(this.m_fQueuePlayDedicatedFadeIn, this.m_fQueuePlayDedicatedPlaybackOffset);
			this.m_bQueuePlayDedicated = false;
			return;
		}
		if (this.m_hRunningRumbleHandles.Count > 0)
		{
			if (this.m_hGameRumble != null)
			{
				this.m_hGameRumble.CleanupHandleList(this.m_hRunningRumbleHandles);
			}
			else
			{
				this.m_hRunningRumbleHandles.Clear();
			}
		}
		for (int i = 0; i < this.m_hDedicatedOverlapLoops.Count; i++)
		{
			this.m_hDedicatedOverlapLoops[i].PlaybackUpdate();
		}
		for (int j = this.m_hDedicatedInUse.Count - 1; j >= 0; j--)
		{
			if (!this.m_hDedicatedInUse[j].hHandle.IsPlaying())
			{
				this.m_hDedicatedPool.Add(this.m_hDedicatedInUse.PopAtIndex(j));
			}
		}
		if (this.m_bDedicatedPlaybackIsLoop && this.m_fPresetPlaybackTimeStamp >= 0f)
		{
			float num = SGGameAudio.DSPTIME - this.m_fPresetPlaybackTimeStamp - this.m_fPresetPlaybackLoopStart;
			float num2 = this.m_fPresetPlaybackLoopEnd - this.m_fPresetPlaybackLoopStart;
			num -= (float)this.m_nPresetPlaybackLoopCount * num2;
			if (num >= num2)
			{
				this.PlayDedicated(0f, num - num2);
			}
		}
		this.ApplyExternalProperties();
	}

	// Token: 0x0400044C RID: 1100
	public AudioClip simpleClip;

	// Token: 0x0400044D RID: 1101
	public AudioPreset audioPreset;

	// Token: 0x0400044E RID: 1102
	private int m_nExternalFlags;

	// Token: 0x0400044F RID: 1103
	private float m_fExternalVolume = 1f;

	// Token: 0x04000450 RID: 1104
	private float m_fExternalPitch = 1f;

	// Token: 0x04000451 RID: 1105
	private float m_fExternalPanning;

	// Token: 0x04000452 RID: 1106
	private float m_fExternalLowPass;

	// Token: 0x04000453 RID: 1107
	private float m_fExternalReverbMix = 1f;

	// Token: 0x04000454 RID: 1108
	private Vector3? m_vExternalPosition;

	// Token: 0x04000455 RID: 1109
	private float m_fExternalSpatialBlend = 1f;

	// Token: 0x04000456 RID: 1110
	private float m_hExternalFalloffMinDist;

	// Token: 0x04000457 RID: 1111
	private float m_hExternalFalloffMaxDist;

	// Token: 0x04000458 RID: 1112
	private AnimationCurve m_hExternalFalloff;

	// Token: 0x04000459 RID: 1113
	private SGGameRumble m_hGameRumble;

	// Token: 0x0400045A RID: 1114
	private FuzzyLogicUI m_hLevelUI;

	// Token: 0x0400045B RID: 1115
	private static SGObjectPool<SGScriptAudio.DedicatedAudio> l_hSharedDedicatedAudioPool = new SGObjectPool<SGScriptAudio.DedicatedAudio>(128, new SGObjectPool<SGScriptAudio.DedicatedAudio>.ResetFunction(SGScriptAudio.DedicatedAudio.ResetInstance));

	// Token: 0x0400045C RID: 1116
	private int m_nPresetPlaybackLoopCount;

	// Token: 0x0400045D RID: 1117
	private float m_fPresetPlaybackTimeStamp = -1f;

	// Token: 0x0400045E RID: 1118
	private float m_fPresetPlaybackLoopEnd = -1f;

	// Token: 0x0400045F RID: 1119
	private float m_fPresetPlaybackLoopStart = -1f;

	// Token: 0x04000460 RID: 1120
	private List<AudioPreset.PlayEvent> m_hPresetConsumedEvents = new List<AudioPreset.PlayEvent>();

	// Token: 0x04000461 RID: 1121
	private List<SGScriptAudio.DedicatedAudio> m_hDedicatedPool = new List<SGScriptAudio.DedicatedAudio>();

	// Token: 0x04000462 RID: 1122
	private List<SGScriptAudio.DedicatedAudio> m_hDedicatedInUse = new List<SGScriptAudio.DedicatedAudio>();

	// Token: 0x04000463 RID: 1123
	private List<int> m_hRunningRumbleHandles = new List<int>(2);

	// Token: 0x04000464 RID: 1124
	private int m_nAudioCaptionHandle;

	// Token: 0x04000465 RID: 1125
	private List<SGScriptAudio.DedicatedOverlap> m_hDedicatedOverlapLoops = new List<SGScriptAudio.DedicatedOverlap>();

	// Token: 0x04000466 RID: 1126
	private bool m_bDedicatedPlaybackIsLoop;

	// Token: 0x04000467 RID: 1127
	private bool m_bDedicatedPlaybackLowPassEnabled;

	// Token: 0x04000468 RID: 1128
	private SGGameAudio.CHANNEL.ID m_nDedicatedPlaybackChannel = SGGameAudio.CHANNEL.ID.SFX;

	// Token: 0x04000469 RID: 1129
	public SGScriptAudio.HibernateResumeCallback OnHibernateResumeCallback;

	// Token: 0x0400046A RID: 1130
	private bool m_bQueuePlayDedicated;

	// Token: 0x0400046B RID: 1131
	private float m_fQueuePlayDedicatedFadeIn;

	// Token: 0x0400046C RID: 1132
	private float m_fQueuePlayDedicatedPlaybackOffset;

	// Token: 0x0400046D RID: 1133
	private int m_nHibernateStack = -1;

	// Token: 0x02000205 RID: 517
	private static class SharedLists
	{
		// Token: 0x06001A66 RID: 6758 RVA: 0x000DEEF9 File Offset: 0x000DD0F9
		public static List<AudioPreset.PlayEvent.Clip> GetPlaybackClipList()
		{
			SGScriptAudio.SharedLists.l_hPlaybackClips.Clear();
			return SGScriptAudio.SharedLists.l_hPlaybackClips;
		}

		// Token: 0x06001A67 RID: 6759 RVA: 0x000DEF0A File Offset: 0x000DD10A
		public static List<SGScriptAudio.DedicatedAudio> GetDedicatedAudioList()
		{
			SGScriptAudio.SharedLists.l_hPlaybackDedicated.Clear();
			return SGScriptAudio.SharedLists.l_hPlaybackDedicated;
		}

		// Token: 0x04002022 RID: 8226
		private static List<AudioPreset.PlayEvent.Clip> l_hPlaybackClips = new List<AudioPreset.PlayEvent.Clip>(16);

		// Token: 0x04002023 RID: 8227
		private static List<SGScriptAudio.DedicatedAudio> l_hPlaybackDedicated = new List<SGScriptAudio.DedicatedAudio>(16);
	}

	// Token: 0x02000206 RID: 518
	private enum AudioFlags
	{
		// Token: 0x04002025 RID: 8229
		Volume = 1,
		// Token: 0x04002026 RID: 8230
		Pitch,
		// Token: 0x04002027 RID: 8231
		Panning = 4,
		// Token: 0x04002028 RID: 8232
		ReverbMix = 8,
		// Token: 0x04002029 RID: 8233
		Position = 16,
		// Token: 0x0400202A RID: 8234
		CustomFalloff = 32,
		// Token: 0x0400202B RID: 8235
		LowPass = 64
	}

	// Token: 0x02000207 RID: 519
	private class DedicatedAudio
	{
		// Token: 0x06001A69 RID: 6761 RVA: 0x000DEF38 File Offset: 0x000DD138
		public static void ResetInstance(SGScriptAudio.DedicatedAudio hAudio)
		{
			hAudio.fClipLength = 0f;
			hAudio.fClipFadeIn = 0f;
			hAudio.fClipFadeOut = 0f;
			hAudio.fPlaybackPitch = 1f;
			hAudio.fPlaybackVolume = 1f;
			hAudio.fPlaybackPanning = 0f;
			hAudio.fPlaybackReverbMix = 1f;
			hAudio.hHandle = default(SGDedicatedAudioHandle);
		}

		// Token: 0x06001A6A RID: 6762 RVA: 0x000DEFA0 File Offset: 0x000DD1A0
		public void CopyFrom(SGScriptAudio.DedicatedAudio hTemplate)
		{
			this.fClipLength = hTemplate.fClipLength;
			this.fClipFadeIn = hTemplate.fClipFadeIn;
			this.fClipFadeOut = hTemplate.fClipFadeOut;
			this.fPlaybackPitch = hTemplate.fPlaybackPitch;
			this.fPlaybackVolume = hTemplate.fPlaybackVolume;
			this.fPlaybackPanning = hTemplate.fPlaybackPanning;
			this.fPlaybackReverbMix = hTemplate.fPlaybackReverbMix;
		}

		// Token: 0x06001A6B RID: 6763 RVA: 0x000DF004 File Offset: 0x000DD204
		public void OnStopPlayback()
		{
			this.fClipLength = 0f;
			this.fClipFadeIn = 0f;
			this.fClipFadeOut = 0f;
			this.fPlaybackPitch = 1f;
			this.fPlaybackVolume = 1f;
			this.fPlaybackPanning = 0f;
			this.fPlaybackReverbMix = 1f;
		}

		// Token: 0x0400202C RID: 8236
		public float fClipLength;

		// Token: 0x0400202D RID: 8237
		public float fClipFadeIn;

		// Token: 0x0400202E RID: 8238
		public float fClipFadeOut;

		// Token: 0x0400202F RID: 8239
		public float fPlaybackPitch = 1f;

		// Token: 0x04002030 RID: 8240
		public float fPlaybackVolume = 1f;

		// Token: 0x04002031 RID: 8241
		public float fPlaybackPanning;

		// Token: 0x04002032 RID: 8242
		public float fPlaybackReverbMix = 1f;

		// Token: 0x04002033 RID: 8243
		public SGDedicatedAudioHandle hHandle;
	}

	// Token: 0x02000208 RID: 520
	private class DedicatedOverlap
	{
		// Token: 0x06001A6D RID: 6765 RVA: 0x000DF088 File Offset: 0x000DD288
		public DedicatedOverlap(float fLoopOverlap, SGScriptAudio.DedicatedAudio hOverlapA, SGScriptAudio.DedicatedAudio hOverlapB)
		{
			this.m_hDedicatedAudio[0] = hOverlapA;
			this.m_hDedicatedAudio[1] = hOverlapB;
			this.m_fOverlapRelativeLength = (hOverlapA.fClipLength - fLoopOverlap) / hOverlapA.fPlaybackPitch;
			this.m_fPlaybackRepeatDelay = this.m_fOverlapRelativeLength * 2f;
		}

		// Token: 0x06001A6E RID: 6766 RVA: 0x000DF0EC File Offset: 0x000DD2EC
		public void SetNoFadeDuringOverlap(bool bValue)
		{
			this.m_bNoFadeDuringOverlap = bValue;
		}

		// Token: 0x06001A6F RID: 6767 RVA: 0x000DF0F8 File Offset: 0x000DD2F8
		public void BeginPlayback(float fFadeIn, float fUnaffectedPlaybackOffset, float fDelay)
		{
			float num = fUnaffectedPlaybackOffset;
			float num2 = num - fDelay;
			if (num >= fDelay)
			{
				int num3 = (int)(num2 / Mathf.Max(Mathf.Epsilon, this.m_fOverlapRelativeLength));
				num2 -= (float)num3 * this.m_fOverlapRelativeLength;
				num = fDelay + num2 * this.m_hDedicatedAudio[0].fPlaybackPitch;
			}
			float num4 = Mathf.Max(num - fDelay, 0f);
			float num5 = ((this.m_hDedicatedAudio[0].fClipFadeIn > 0f) ? this.m_hDedicatedAudio[0].fClipFadeIn : fFadeIn);
			this.m_hDedicatedAudio[0].hHandle.Play(num5, num4, fDelay - num);
			this.m_hDedicatedPlaybackTimeStamps[0] = SGGameAudio.DSPTIME - num2;
			this.m_hDedicatedPlaybackTimeStamps[1] = this.m_hDedicatedPlaybackTimeStamps[0] + this.m_fOverlapRelativeLength;
			float num6;
			for (num6 = this.m_hDedicatedPlaybackTimeStamps[1] - SGGameAudio.DSPTIME; num6 < 0f; num6 += this.m_fOverlapRelativeLength)
			{
			}
			this.m_hDedicatedAudio[1].hHandle.Play(this.m_bNoFadeDuringOverlap ? 0f : this.m_hDedicatedAudio[1].fClipFadeIn, 0f, num6);
			if (!this.m_bNoFadeDuringOverlap)
			{
				for (int i = 0; i < 2; i++)
				{
					SGScriptAudio.DedicatedAudio dedicatedAudio = this.m_hDedicatedAudio[i];
					if (dedicatedAudio.fClipFadeOut > 0f && num4 < dedicatedAudio.fClipLength)
					{
						float num7 = (dedicatedAudio.fClipLength - num4) / dedicatedAudio.fPlaybackPitch;
						if (num7 >= dedicatedAudio.fClipFadeOut)
						{
							dedicatedAudio.hHandle.SetDelayedFadeOut(dedicatedAudio.fClipFadeOut, num7 - dedicatedAudio.fClipFadeOut);
						}
						else
						{
							dedicatedAudio.hHandle.SetDelayedFadeOut(num7, 0f);
						}
					}
				}
			}
		}

		// Token: 0x06001A70 RID: 6768 RVA: 0x000DF29C File Offset: 0x000DD49C
		public void PlaybackUpdate()
		{
			if (!this.m_hDedicatedAudio[0].hHandle.IsPlaying())
			{
				this.Play(0);
			}
			if (!this.m_hDedicatedAudio[1].hHandle.IsPlaying())
			{
				this.Play(1);
			}
		}

		// Token: 0x06001A71 RID: 6769 RVA: 0x000DF2D4 File Offset: 0x000DD4D4
		public float GetCurrentRawTime()
		{
			float num = 0f;
			if (this.m_hDedicatedAudio[0].hHandle.IsPlaying())
			{
				num = this.m_hDedicatedAudio[0].hHandle.GetCurrentTime();
			}
			if (this.m_hDedicatedAudio[1].hHandle.IsPlaying() && this.m_hDedicatedAudio[1].hHandle.GetCurrentTime() > 0f)
			{
				if (num > 0f)
				{
					num = Mathf.Min(num, this.m_hDedicatedAudio[1].hHandle.GetCurrentTime());
				}
				else
				{
					num = this.m_hDedicatedAudio[1].hHandle.GetCurrentTime();
				}
			}
			return num;
		}

		// Token: 0x06001A72 RID: 6770 RVA: 0x000DF374 File Offset: 0x000DD574
		private void Play(int nIndex)
		{
			SGScriptAudio.DedicatedAudio dedicatedAudio = this.m_hDedicatedAudio[nIndex];
			float num = SGGameAudio.DSPTIME - this.m_hDedicatedPlaybackTimeStamps[nIndex];
			num -= (float)((int)(num / this.m_fPlaybackRepeatDelay)) * this.m_fPlaybackRepeatDelay;
			num = this.m_fPlaybackRepeatDelay - num;
			dedicatedAudio.hHandle.Play(this.m_bNoFadeDuringOverlap ? 0f : dedicatedAudio.fClipFadeIn, 0f, num);
			dedicatedAudio.hHandle.SetPitch(dedicatedAudio.fPlaybackPitch);
			dedicatedAudio.hHandle.SetVolume(dedicatedAudio.fPlaybackVolume);
			dedicatedAudio.hHandle.SetPanning(dedicatedAudio.fPlaybackPanning);
			dedicatedAudio.hHandle.SetReverbMix(dedicatedAudio.fPlaybackReverbMix);
			if (!this.m_bNoFadeDuringOverlap && dedicatedAudio.fClipFadeOut > 0f)
			{
				dedicatedAudio.hHandle.SetDelayedFadeOut(dedicatedAudio.fClipFadeOut, dedicatedAudio.fClipLength / dedicatedAudio.fPlaybackPitch - dedicatedAudio.fClipFadeOut);
			}
		}

		// Token: 0x06001A73 RID: 6771 RVA: 0x000DF45A File Offset: 0x000DD65A
		public void OnHibernateResume(float fTimeStampDiff)
		{
			this.m_hDedicatedPlaybackTimeStamps[0] += fTimeStampDiff;
			this.m_hDedicatedPlaybackTimeStamps[1] += fTimeStampDiff;
		}

		// Token: 0x04002034 RID: 8244
		private bool m_bNoFadeDuringOverlap;

		// Token: 0x04002035 RID: 8245
		private float m_fPlaybackRepeatDelay;

		// Token: 0x04002036 RID: 8246
		private float m_fOverlapRelativeLength;

		// Token: 0x04002037 RID: 8247
		private SGScriptAudio.DedicatedAudio[] m_hDedicatedAudio = new SGScriptAudio.DedicatedAudio[2];

		// Token: 0x04002038 RID: 8248
		private float[] m_hDedicatedPlaybackTimeStamps = new float[2];
	}

	// Token: 0x02000209 RID: 521
	// (Invoke) Token: 0x06001A75 RID: 6773
	public delegate void HibernateResumeCallback(SGScriptAudio hScriptAudio, float fPlaybackTimeStamp);
}
