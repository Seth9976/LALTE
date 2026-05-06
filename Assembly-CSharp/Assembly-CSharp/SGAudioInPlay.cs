using System;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000031 RID: 49
public class SGAudioInPlay
{
	// Token: 0x0600017A RID: 378 RVA: 0x0000E198 File Offset: 0x0000C398
	public SGAudioInPlay(GameObject hPoolInst, SGAudioSettings hAudioSettings)
	{
		this.m_hTransform = hPoolInst.transform;
		this.m_hAudioSource = hPoolInst.GetComponent<AudioSource>();
		this.m_hAudioSource.clip = null;
		this.m_hAudioSource.playOnAwake = false;
		this.m_hAudioSourceTemplate = hAudioSettings.audioTemplate.GetComponent<AudioSource>();
		if (this.m_hAudioSourceTemplate.rolloffMode == AudioRolloffMode.Custom)
		{
			this.m_hAudioSourceTemplateRolloff = this.m_hAudioSourceTemplate.GetCustomCurve(AudioSourceCurveType.CustomRolloff);
		}
		this.m_hGlobalFadeInOutCurve = hAudioSettings.audioFadeInOutCurve;
	}

	// Token: 0x0600017B RID: 379 RVA: 0x0000E24C File Offset: 0x0000C44C
	private void ResetCustomFalloff()
	{
		if (this.m_bCustomFalloff)
		{
			this.m_bCustomFalloff = false;
			this.m_hAudioSource.rolloffMode = this.m_hAudioSourceTemplate.rolloffMode;
			this.m_hAudioSource.minDistance = this.m_hAudioSourceTemplate.minDistance;
			this.m_hAudioSource.maxDistance = this.m_hAudioSourceTemplate.maxDistance;
			if (this.m_hAudioSource.rolloffMode == AudioRolloffMode.Custom)
			{
				this.m_hAudioSource.SetCustomCurve(AudioSourceCurveType.CustomRolloff, this.m_hAudioSourceTemplateRolloff);
			}
		}
	}

	// Token: 0x0600017C RID: 380 RVA: 0x0000E2CC File Offset: 0x0000C4CC
	public void ReturnToPool()
	{
		this.m_bActive = false;
		this.m_bIsPlaying = false;
		this.m_bStopRequested = false;
		this.m_bStopReturnToPool = false;
		this.m_nHibernateStack = -1;
		this.m_fHibernateResumePlayTime = 0f;
		this.m_bWasPlayingBeforeHibernate = false;
		this.m_fBasePitch = 1f;
		this.m_fBaseVolume = 1f;
		this.m_fVolumeScaler = 1f;
		this.m_nPlaybackUID = 0U;
		this.m_bPlaybackFinished = false;
		this.m_fPlaybackTimeStamp = -1f;
		this.m_bPlaybackDelayPending = false;
		this.m_fPlaybackOffset = 0f;
		this.m_fPlaybackFadeIn = 0f;
		this.m_fPlaybackFadeOut = 0f;
		this.m_fPlaybackFadeOutDelay = 0f;
		this.m_hAudioSource.clip = null;
		this.m_hAudioSource.loop = false;
		this.m_hAudioSource.time = 0f;
		this.m_hAudioSource.volume = 1f;
		this.m_hAudioSource.pitch = 1f;
		this.m_hAudioSource.panStereo = 0f;
		this.m_hAudioSource.spatialBlend = 0f;
		this.m_hAudioSource.reverbZoneMix = 1f;
		this.m_hAudioSource.outputAudioMixerGroup = null;
		this.m_hTransform.Translate(100000f, 100000f, 100000f);
		if (this.m_hLowPassFilter != null)
		{
			this.m_hLowPassFilter.enabled = false;
			this.m_hLowPassFilter = null;
		}
		this.ResetCustomFalloff();
	}

	// Token: 0x0600017D RID: 381 RVA: 0x0000E440 File Offset: 0x0000C640
	public bool IsActive()
	{
		return this.m_bActive;
	}

	// Token: 0x0600017E RID: 382 RVA: 0x0000E448 File Offset: 0x0000C648
	public bool IsPlaying()
	{
		return this.m_hAudioSource.isPlaying || this.GetPlaybackDelay() > 0f;
	}

	// Token: 0x0600017F RID: 383 RVA: 0x0000E466 File Offset: 0x0000C666
	public bool IsPlaybackFinished()
	{
		return this.m_bPlaybackFinished;
	}

	// Token: 0x06000180 RID: 384 RVA: 0x0000E470 File Offset: 0x0000C670
	public void Setup(uint nPlaybackUID, AudioClip hClip, bool bLoop, bool bLowPassEnabled, AudioMixerGroup hChannel, Vector3? vWorldPos)
	{
		this.m_bActive = true;
		this.m_nPlaybackUID = nPlaybackUID;
		this.m_hAudioSource.clip = hClip;
		this.m_hAudioSource.loop = bLoop;
		this.m_hAudioSource.pitch = 1f;
		this.m_hAudioSource.volume = 1f;
		this.m_hAudioSource.panStereo = 0f;
		this.m_hAudioSource.reverbZoneMix = 1f;
		this.m_hAudioSource.outputAudioMixerGroup = hChannel;
		if (vWorldPos != null)
		{
			this.m_hAudioSource.spatialBlend = 1f;
			this.m_hTransform.localPosition = vWorldPos.Value;
		}
		else
		{
			this.m_hAudioSource.spatialBlend = 0f;
		}
		if (bLowPassEnabled && this.m_hAudioSource.TryGetComponent<AudioLowPassFilter>(out this.m_hLowPassFilter))
		{
			this.m_hLowPassFilter.enabled = true;
		}
	}

	// Token: 0x06000181 RID: 385 RVA: 0x0000E550 File Offset: 0x0000C750
	public void SetAudioClip(AudioClip hClip, bool bLoop = false)
	{
		if (this.m_bActive)
		{
			this.m_hAudioSource.clip = hClip;
			this.m_hAudioSource.loop = bLoop;
		}
	}

	// Token: 0x06000182 RID: 386 RVA: 0x0000E572 File Offset: 0x0000C772
	public bool GetAudioClip(out AudioClip hClip, out bool bLoop)
	{
		if (this.m_bActive)
		{
			hClip = this.m_hAudioSource.clip;
			bLoop = this.m_hAudioSource.loop;
			return true;
		}
		hClip = null;
		bLoop = false;
		return false;
	}

	// Token: 0x06000183 RID: 387 RVA: 0x0000E59F File Offset: 0x0000C79F
	public void SetPosition(Vector3? vWorldPos, float fSpatialBlend = 1f)
	{
		if (vWorldPos != null)
		{
			this.m_hAudioSource.spatialBlend = fSpatialBlend;
			this.m_hTransform.localPosition = vWorldPos.Value;
			return;
		}
		this.m_hAudioSource.spatialBlend = 0f;
	}

	// Token: 0x06000184 RID: 388 RVA: 0x0000E5D9 File Offset: 0x0000C7D9
	public void SetPanning(float fValue)
	{
		if (this.m_hAudioSource.spatialBlend < 0.5f)
		{
			this.m_hAudioSource.panStereo = fValue;
			return;
		}
		this.m_hAudioSource.panStereo = 0f;
	}

	// Token: 0x06000185 RID: 389 RVA: 0x0000E60A File Offset: 0x0000C80A
	public void SetReverbMix(float fValue)
	{
		this.m_hAudioSource.reverbZoneMix = fValue;
	}

	// Token: 0x06000186 RID: 390 RVA: 0x0000E618 File Offset: 0x0000C818
	public void SetCustomFalloff(AnimationCurve hFalloff, float fMinDist = 0f, float fMaxDist = 0f)
	{
		if (hFalloff == null || hFalloff.length <= 0)
		{
			this.ResetCustomFalloff();
			return;
		}
		this.m_bCustomFalloff = true;
		this.m_hAudioSource.rolloffMode = AudioRolloffMode.Custom;
		this.m_hAudioSource.minDistance = 0f;
		this.m_hAudioSource.maxDistance = fMaxDist;
		if (fMinDist > 0f)
		{
			Keyframe[] array = new Keyframe[hFalloff.length];
			float num = fMinDist / Mathf.Max(Mathf.Epsilon, fMaxDist);
			for (int i = 0; i < hFalloff.length; i++)
			{
				Keyframe keyframe = hFalloff[i];
				keyframe.time = Mathf.Lerp(num, 1f, keyframe.time);
				array[i] = keyframe;
			}
			this.m_hAudioSource.SetCustomCurve(AudioSourceCurveType.CustomRolloff, new AnimationCurve(array));
			return;
		}
		this.m_hAudioSource.SetCustomCurve(AudioSourceCurveType.CustomRolloff, hFalloff);
	}

	// Token: 0x06000187 RID: 391 RVA: 0x0000E6EC File Offset: 0x0000C8EC
	public void SetLowPass(float fValue)
	{
		if (this.m_hLowPassFilter != null)
		{
			SGAudioSettings audioSettings = LevelConfig.Active.audioSettings;
			float num = audioSettings.lowPassLinearFalloff.Evaluate(fValue);
			this.m_hLowPassFilter.cutoffFrequency = Mathf.Lerp(audioSettings.lowPassFrequencyHigh, audioSettings.lowPassFrequencyLow, num);
		}
	}

	// Token: 0x06000188 RID: 392 RVA: 0x0000E737 File Offset: 0x0000C937
	public uint GetPlaybackUID()
	{
		return this.m_nPlaybackUID;
	}

	// Token: 0x06000189 RID: 393 RVA: 0x0000E73F File Offset: 0x0000C93F
	public float GetPlaybackDelay()
	{
		return this.m_fPlaybackTimeStamp - SGGameAudio.DSPTIME;
	}

	// Token: 0x0600018A RID: 394 RVA: 0x0000E74D File Offset: 0x0000C94D
	public float GetPlaybackTimeStamp()
	{
		return this.m_fPlaybackTimeStamp;
	}

	// Token: 0x0600018B RID: 395 RVA: 0x0000E755 File Offset: 0x0000C955
	public bool IsPlaybackInMixerGroup(AudioMixerGroup hMixerGroup)
	{
		return this.m_hAudioSource.outputAudioMixerGroup == hMixerGroup;
	}

	// Token: 0x0600018C RID: 396 RVA: 0x0000E768 File Offset: 0x0000C968
	public void PlayOnce(float fVolume, float fPitch, float fDelay, float fFadeIn, float fFadeOut)
	{
		AudioSource hAudioSource = this.m_hAudioSource;
		this.m_fBasePitch = fPitch;
		hAudioSource.pitch = fPitch;
		AudioSource hAudioSource2 = this.m_hAudioSource;
		this.m_fBaseVolume = fVolume;
		hAudioSource2.volume = fVolume;
		this.m_bPlaybackDelayPending = fDelay > 0f;
		this.m_fPlaybackTimeStamp = SGGameAudio.DSPTIME + fDelay;
		if (fFadeIn > 0f)
		{
			this.m_fVolumeScaler = 0f;
			this.m_fPlaybackFadeIn = fFadeIn;
			this.m_hAudioSource.volume = 0f;
		}
		if (fFadeOut > 0f)
		{
			this.m_fPlaybackFadeOut = fFadeOut;
			this.m_fPlaybackFadeOutDelay = Mathf.Max(this.m_hAudioSource.clip.length / Mathf.Max(fPitch, Mathf.Epsilon) - fFadeOut, 0f);
		}
		if (fDelay <= 0f)
		{
			this.m_bIsPlaying = true;
			this.m_hAudioSource.time = 0f;
			this.PlayAudioSource();
			if (SGAudioInPlay.OnPlayCallback != null)
			{
				SGAudioInPlay.OnPlayCallback(this, this.m_hAudioSource);
				return;
			}
		}
		else if (this.m_hAudioSource.isPlaying)
		{
			this.m_bIsPlaying = false;
			this.m_hAudioSource.Stop();
		}
	}

	// Token: 0x0600018D RID: 397 RVA: 0x0000E883 File Offset: 0x0000CA83
	private void PlayAudioSource()
	{
		this.m_hAudioSource.Play();
	}

	// Token: 0x0600018E RID: 398 RVA: 0x0000E890 File Offset: 0x0000CA90
	public void Play(float fFadeIn, float fPlaybackOffset = 0f, float fDelay = 0f)
	{
		if (this.m_nPlaybackUID != 0U)
		{
			bool flag = false;
			this.m_bIsPlaying = false;
			this.m_bStopRequested = false;
			this.m_fPlaybackOffset = 0f;
			this.m_bPlaybackDelayPending = fDelay > 0f;
			this.m_fPlaybackTimeStamp = SGGameAudio.DSPTIME + fDelay;
			if (fPlaybackOffset > 0f)
			{
				this.m_fPlaybackOffset = fPlaybackOffset;
				float num = ((this.m_hAudioSource.clip != null) ? this.m_hAudioSource.clip.length : 0f);
				if (this.m_fPlaybackOffset < num || this.m_hAudioSource.loop)
				{
					this.m_fPlaybackOffset -= (float)((int)(this.m_fPlaybackOffset / Mathf.Max(Mathf.Epsilon, num))) * num;
					this.m_fPlaybackOffset = Mathf.Max(this.m_fPlaybackOffset, 0f);
				}
				if (this.m_fPlaybackOffset >= num)
				{
					flag = true;
				}
			}
			if (fFadeIn > 0f)
			{
				this.m_fVolumeScaler = 0f;
				this.m_fPlaybackFadeIn = fFadeIn;
				this.m_hAudioSource.volume = 0f;
			}
			else
			{
				this.m_fVolumeScaler = 1f;
				this.m_fPlaybackFadeIn = 0f;
				this.m_hAudioSource.volume = this.m_fBaseVolume;
			}
			if (!flag && fDelay <= 0f)
			{
				this.m_bIsPlaying = true;
				this.m_hAudioSource.time = this.m_fPlaybackOffset;
				this.PlayAudioSource();
				if (SGAudioInPlay.OnPlayCallback != null)
				{
					SGAudioInPlay.OnPlayCallback(this, this.m_hAudioSource);
					return;
				}
			}
			else if (flag || this.m_hAudioSource.isPlaying)
			{
				this.m_bIsPlaying = false;
				this.m_fPlaybackOffset = 0f;
				this.m_fPlaybackTimeStamp = -1f;
				this.m_bPlaybackDelayPending = false;
				if (this.m_hAudioSource.isPlaying)
				{
					this.m_hAudioSource.Stop();
				}
			}
		}
	}

	// Token: 0x0600018F RID: 399 RVA: 0x0000EA56 File Offset: 0x0000CC56
	public void SetDelayedFadeOut(float fFadeOut, float fDelay)
	{
		if (fFadeOut > 0f && this.IsPlaying())
		{
			this.m_fPlaybackFadeOut = fFadeOut;
			this.m_fPlaybackFadeOutDelay = fDelay;
		}
	}

	// Token: 0x06000190 RID: 400 RVA: 0x0000EA78 File Offset: 0x0000CC78
	public void Stop(float fFadeOut, bool bReturnToPool)
	{
		if (this.m_bIsPlaying && fFadeOut > 0f)
		{
			this.m_fPlaybackFadeOut = fFadeOut;
			this.m_bStopRequested = true;
			this.m_bStopReturnToPool = bReturnToPool;
			return;
		}
		if (this.m_hAudioSource != null)
		{
			this.m_hAudioSource.Stop();
		}
		this.m_bPlaybackFinished = this.m_nPlaybackUID == 0U || bReturnToPool;
	}

	// Token: 0x06000191 RID: 401 RVA: 0x0000EAD5 File Offset: 0x0000CCD5
	public void SetVolume(float fVolume)
	{
		this.m_fBaseVolume = Mathf.Clamp01(fVolume);
		this.m_hAudioSource.volume = this.m_fBaseVolume * this.m_hGlobalFadeInOutCurve.Evaluate(this.m_fVolumeScaler);
	}

	// Token: 0x06000192 RID: 402 RVA: 0x0000EB06 File Offset: 0x0000CD06
	public float GetVolume()
	{
		return this.m_fBaseVolume;
	}

	// Token: 0x06000193 RID: 403 RVA: 0x0000EB10 File Offset: 0x0000CD10
	public void SetPitch(float fPitch)
	{
		AudioSource hAudioSource = this.m_hAudioSource;
		this.m_fBasePitch = fPitch;
		hAudioSource.pitch = fPitch;
	}

	// Token: 0x06000194 RID: 404 RVA: 0x0000EB32 File Offset: 0x0000CD32
	public float GetPitch()
	{
		return this.m_fBasePitch;
	}

	// Token: 0x06000195 RID: 405 RVA: 0x0000EB3A File Offset: 0x0000CD3A
	public float GetCurrentTime()
	{
		if (!this.IsPlaying())
		{
			return 0f;
		}
		return this.m_hAudioSource.time;
	}

	// Token: 0x06000196 RID: 406 RVA: 0x0000EB58 File Offset: 0x0000CD58
	public bool OnHibernate(int nStack, bool bInstantStop)
	{
		if (!this.IsPlaying())
		{
			return false;
		}
		if (this.m_nHibernateStack == -1)
		{
			this.m_nHibernateStack = nStack;
			this.m_bWasPlayingBeforeHibernate = this.m_hAudioSource.isPlaying;
			if (this.m_bWasPlayingBeforeHibernate)
			{
				this.m_fHibernateResumePlayTime = this.m_hAudioSource.time;
				this.m_hAudioSource.volume = 0f;
				if (bInstantStop)
				{
					this.m_hAudioSource.Stop();
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000197 RID: 407 RVA: 0x0000EBCC File Offset: 0x0000CDCC
	public bool OnHibernateResume(int nStack, float fTimeStampDiff)
	{
		if (this.m_nHibernateStack == nStack)
		{
			this.m_fPlaybackTimeStamp += fTimeStampDiff;
			if (this.m_bWasPlayingBeforeHibernate)
			{
				this.m_hAudioSource.time = this.m_fHibernateResumePlayTime;
				this.PlayAudioSource();
				this.SetVolume(this.m_fBaseVolume);
			}
			this.m_nHibernateStack = -1;
			return true;
		}
		return false;
	}

	// Token: 0x06000198 RID: 408 RVA: 0x0000EC28 File Offset: 0x0000CE28
	public void OnUpdate(float fDeltaTime)
	{
		if (!this.IsActive())
		{
			return;
		}
		if (this.m_nHibernateStack != -1)
		{
			if (this.m_hAudioSource.isPlaying && SGFW.GameAudio.IsHibernateChannelsMuted())
			{
				this.m_hAudioSource.Stop();
			}
			return;
		}
		float playbackDelay = this.GetPlaybackDelay();
		if (this.m_bPlaybackDelayPending && playbackDelay <= 0f)
		{
			this.m_bPlaybackDelayPending = false;
			if (this.m_bStopRequested)
			{
				this.m_bPlaybackFinished = this.m_nPlaybackUID == 0U || this.m_bStopReturnToPool;
			}
			else
			{
				float num = ((this.m_hAudioSource.clip != null) ? this.m_hAudioSource.clip.length : 0f);
				if (this.m_fPlaybackOffset < num)
				{
					this.m_bIsPlaying = true;
					this.m_hAudioSource.time = this.m_fPlaybackOffset;
					this.PlayAudioSource();
					if (SGAudioInPlay.OnPlayCallback != null)
					{
						SGAudioInPlay.OnPlayCallback(this, this.m_hAudioSource);
					}
				}
				else
				{
					this.m_bPlaybackFinished = this.m_nPlaybackUID == 0U || this.m_bStopReturnToPool;
				}
			}
		}
		if (this.m_bIsPlaying)
		{
			if (!this.m_bStopRequested && this.m_fPlaybackFadeOut > 0f)
			{
				this.m_fPlaybackFadeOutDelay -= fDeltaTime;
				if (this.m_fPlaybackFadeOutDelay <= 0f)
				{
					this.m_fVolumeScaler = 1f;
					this.m_bStopRequested = true;
				}
			}
			if (this.m_nPlaybackUID == 0U && !this.m_hAudioSource.isPlaying)
			{
				this.m_bPlaybackFinished = true;
				return;
			}
			if (this.m_bStopRequested)
			{
				if (this.m_fPlaybackFadeOut > 0f)
				{
					this.m_fVolumeScaler -= fDeltaTime / this.m_fPlaybackFadeOut;
					if (this.m_fVolumeScaler < 0f)
					{
						this.m_bIsPlaying = false;
						this.m_hAudioSource.Stop();
						this.m_bStopRequested = false;
						this.m_fPlaybackFadeOut = 0f;
						this.m_bPlaybackFinished = this.m_nPlaybackUID == 0U || this.m_bStopReturnToPool;
					}
					this.m_fVolumeScaler = Mathf.Max(this.m_fVolumeScaler, 0f);
					this.m_hAudioSource.volume = this.m_fBaseVolume * this.m_hGlobalFadeInOutCurve.Evaluate(this.m_fVolumeScaler);
					return;
				}
			}
			else if (this.m_fPlaybackFadeIn > 0f)
			{
				this.m_fVolumeScaler += fDeltaTime / this.m_fPlaybackFadeIn;
				this.m_fVolumeScaler = Mathf.Min(this.m_fVolumeScaler, 1f);
				this.m_hAudioSource.volume = this.m_fBaseVolume * this.m_hGlobalFadeInOutCurve.Evaluate(this.m_fVolumeScaler);
			}
		}
	}

	// Token: 0x04000430 RID: 1072
	private bool m_bActive;

	// Token: 0x04000431 RID: 1073
	private bool m_bIsPlaying;

	// Token: 0x04000432 RID: 1074
	private bool m_bStopRequested;

	// Token: 0x04000433 RID: 1075
	private bool m_bStopReturnToPool;

	// Token: 0x04000434 RID: 1076
	private float m_fBasePitch = 1f;

	// Token: 0x04000435 RID: 1077
	private float m_fBaseVolume = 1f;

	// Token: 0x04000436 RID: 1078
	private float m_fVolumeScaler = 1f;

	// Token: 0x04000437 RID: 1079
	private uint m_nPlaybackUID;

	// Token: 0x04000438 RID: 1080
	private bool m_bPlaybackFinished;

	// Token: 0x04000439 RID: 1081
	private float m_fPlaybackTimeStamp = -1f;

	// Token: 0x0400043A RID: 1082
	private bool m_bPlaybackDelayPending;

	// Token: 0x0400043B RID: 1083
	private float m_fPlaybackOffset;

	// Token: 0x0400043C RID: 1084
	private float m_fPlaybackFadeIn;

	// Token: 0x0400043D RID: 1085
	private float m_fPlaybackFadeOut;

	// Token: 0x0400043E RID: 1086
	private float m_fPlaybackFadeOutDelay;

	// Token: 0x0400043F RID: 1087
	private Transform m_hTransform;

	// Token: 0x04000440 RID: 1088
	private AudioSource m_hAudioSource;

	// Token: 0x04000441 RID: 1089
	private bool m_bCustomFalloff;

	// Token: 0x04000442 RID: 1090
	private AudioSource m_hAudioSourceTemplate;

	// Token: 0x04000443 RID: 1091
	private AnimationCurve m_hAudioSourceTemplateRolloff;

	// Token: 0x04000444 RID: 1092
	private AudioLowPassFilter m_hLowPassFilter;

	// Token: 0x04000445 RID: 1093
	private AnimationCurve m_hGlobalFadeInOutCurve;

	// Token: 0x04000446 RID: 1094
	public static SGAudioInPlay.PlayCallback OnPlayCallback;

	// Token: 0x04000447 RID: 1095
	private int m_nHibernateStack = -1;

	// Token: 0x04000448 RID: 1096
	private float m_fHibernateResumePlayTime;

	// Token: 0x04000449 RID: 1097
	private bool m_bWasPlayingBeforeHibernate;

	// Token: 0x02000204 RID: 516
	// (Invoke) Token: 0x06001A63 RID: 6755
	public delegate void PlayCallback(SGAudioInPlay hAudio, AudioSource hAudioSource);
}
