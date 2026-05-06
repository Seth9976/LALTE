using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000055 RID: 85
public class SGGameAudio
{
	// Token: 0x17000024 RID: 36
	// (get) Token: 0x06000322 RID: 802 RVA: 0x000154D7 File Offset: 0x000136D7
	// (set) Token: 0x06000323 RID: 803 RVA: 0x000154DE File Offset: 0x000136DE
	public static float DSPTIME { get; private set; }

	// Token: 0x17000025 RID: 37
	// (get) Token: 0x06000324 RID: 804 RVA: 0x000154E6 File Offset: 0x000136E6
	// (set) Token: 0x06000325 RID: 805 RVA: 0x000154ED File Offset: 0x000136ED
	public static float INITIAL_DSPTIME { get; private set; }

	// Token: 0x17000026 RID: 38
	// (get) Token: 0x06000326 RID: 806 RVA: 0x000154F5 File Offset: 0x000136F5
	// (set) Token: 0x06000327 RID: 807 RVA: 0x000154FC File Offset: 0x000136FC
	public static float LASTFRAME_DSPTIME { get; private set; }

	// Token: 0x06000328 RID: 808 RVA: 0x00015504 File Offset: 0x00013704
	public void RegisterUpdateCallback(SGGameAudio.IUpdateCallback hReceiver)
	{
		this.m_hUpdateReceiver.AddUnique(hReceiver);
	}

	// Token: 0x06000329 RID: 809 RVA: 0x00015513 File Offset: 0x00013713
	public void UnregisterUpdateCallback(SGGameAudio.IUpdateCallback hReceiver)
	{
		this.m_hUpdateReceiver.Remove(hReceiver);
	}

	// Token: 0x0600032A RID: 810 RVA: 0x00015524 File Offset: 0x00013724
	public void Init()
	{
		if (this.m_bInitiated)
		{
			return;
		}
		this.m_bInitiated = true;
		this.m_hActiveMixer = LevelConfig.Active.audioSettings.mixer;
		if (this.m_hActiveMixer != null)
		{
			for (int i = 0; i < 9; i++)
			{
				this.m_hMixerChannels.Add(new SGGameAudio.CHANNEL());
				string text = (SGGameAudio.CHANNEL.ID.Master + i).ToString();
				AudioMixerGroup[] array = this.m_hActiveMixer.FindMatchingGroups(text);
				for (int j = 0; j < array.Length; j++)
				{
					if (array[j].name == text)
					{
						SGGameAudio.CHANNEL channel = this.m_hMixerChannels[i];
						channel.nID = SGGameAudio.CHANNEL.ID.Master + i;
						channel.hMixerGroup = array[j];
						channel.sExposedVolume = text + "Volume";
						this.m_hActiveMixer.GetFloat(channel.sExposedVolume, out channel.fBaseLine);
						break;
					}
				}
			}
		}
		this.m_hDefaultMixerGroup = this.m_hMixerChannels[3].hMixerGroup;
		this.m_hGameAudioRoot = new GameObject("gameaudio");
		global::UnityEngine.Object.DontDestroyOnLoad(this.m_hGameAudioRoot);
		this.m_hAudioInstancePool = new List<SGAudioInPlay>(LevelConfig.Active.audioSettings.initialPoolSize);
		this.m_hActiveManagedInstances = new List<SGAudioInPlay>(LevelConfig.Active.audioSettings.initialPoolSize);
		this.m_hActiveDedicatedInstances = new List<SGAudioInPlay>(LevelConfig.Active.audioSettings.initialPoolSize);
		this.IncreaseAudioPool(LevelConfig.Active.audioSettings.initialPoolSize);
		this.UpdateDSPTime();
		SGGameAudio.INITIAL_DSPTIME = (SGGameAudio.LASTFRAME_DSPTIME = SGGameAudio.DSPTIME);
	}

	// Token: 0x0600032B RID: 811 RVA: 0x000156B1 File Offset: 0x000138B1
	public void CheckMixerSettings(AudioSource hAudioSource)
	{
		if (hAudioSource != null && hAudioSource.outputAudioMixerGroup == null)
		{
			hAudioSource.outputAudioMixerGroup = this.m_hDefaultMixerGroup;
		}
	}

	// Token: 0x0600032C RID: 812 RVA: 0x000156D6 File Offset: 0x000138D6
	public void SetMixerChannel(AudioSource hAudioSource, SGGameAudio.CHANNEL.ID nChannel)
	{
		if (hAudioSource != null && nChannel != SGGameAudio.CHANNEL.ID.Unknown)
		{
			hAudioSource.outputAudioMixerGroup = this.m_hMixerChannels[(int)nChannel].hMixerGroup;
		}
	}

	// Token: 0x0600032D RID: 813 RVA: 0x000156FC File Offset: 0x000138FC
	private bool IncreaseAudioPool(int nSize)
	{
		GameObject audioTemplate = LevelConfig.Active.audioSettings.audioTemplate;
		if (audioTemplate != null)
		{
			int count = this.m_hAudioInstancePool.Count;
			for (int i = 0; i < nSize; i++)
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(audioTemplate);
				gameObject.name = "audiopool";
				gameObject.transform.parent = this.m_hGameAudioRoot.transform;
				gameObject.GetOrAddComponent<AudioLowPassFilter>().enabled = false;
				this.m_hAudioInstancePool.Add(new SGAudioInPlay(gameObject, LevelConfig.Active.audioSettings));
			}
			return true;
		}
		return false;
	}

	// Token: 0x0600032E RID: 814 RVA: 0x00015784 File Offset: 0x00013984
	private SGAudioInPlay GetAudioFromPool(bool bDedicated)
	{
		if (this.m_hAudioInstancePool.Count == 0)
		{
			this.IncreaseAudioPool(32);
		}
		SGAudioInPlay sgaudioInPlay = this.m_hAudioInstancePool.PopAtIndex(0);
		if (bDedicated)
		{
			this.m_hActiveDedicatedInstances.Add(sgaudioInPlay);
		}
		else
		{
			this.m_hActiveManagedInstances.Add(sgaudioInPlay);
		}
		return sgaudioInPlay;
	}

	// Token: 0x0600032F RID: 815 RVA: 0x000157D4 File Offset: 0x000139D4
	private SGAudioInPlay GetAudioFromLookup(uint nUID)
	{
		SGAudioInPlay sgaudioInPlay = null;
		if (nUID != 0U)
		{
			this.m_hDedicatedLookup.TryGetValue(nUID, out sgaudioInPlay);
		}
		return sgaudioInPlay;
	}

	// Token: 0x06000330 RID: 816 RVA: 0x000157F8 File Offset: 0x000139F8
	public void PlayOnce(AudioClip hClip, float fReverbMix, SGGameAudio.CHANNEL.ID nChannel = SGGameAudio.CHANNEL.ID.SFX)
	{
		this.PlayOnce(hClip, nChannel, 1f, 1f, 0f, null, fReverbMix, 0f, 0f, 0f, null, 0f, 0f);
	}

	// Token: 0x06000331 RID: 817 RVA: 0x00015840 File Offset: 0x00013A40
	public void PlayOnce(AudioClip hClip, Vector3 vWorldPos, SGGameAudio.CHANNEL.ID nChannel = SGGameAudio.CHANNEL.ID.SFX, float fReverbMix = 1f)
	{
		this.PlayOnce(hClip, nChannel, 1f, 1f, 0f, new Vector3?(vWorldPos), fReverbMix, 0f, 0f, 0f, null, 0f, 0f);
	}

	// Token: 0x06000332 RID: 818 RVA: 0x00015886 File Offset: 0x00013A86
	[Conditional("UNITY_PS4")]
	[Conditional("UNITY_PS5")]
	[Conditional("UNITY_EDITOR")]
	public static void PlayStation_BeginPlayOnController()
	{
	}

	// Token: 0x06000333 RID: 819 RVA: 0x00015888 File Offset: 0x00013A88
	[Conditional("UNITY_PS4")]
	[Conditional("UNITY_PS5")]
	[Conditional("UNITY_EDITOR")]
	public static void PlayStation_EndPlayOnController()
	{
	}

	// Token: 0x06000334 RID: 820 RVA: 0x0001588A File Offset: 0x00013A8A
	[Conditional("UNITY_PS4")]
	[Conditional("UNITY_PS5")]
	[Conditional("UNITY_EDITOR")]
	public static void PlayStation_BeginOnlyAllowOverrideController()
	{
	}

	// Token: 0x06000335 RID: 821 RVA: 0x0001588C File Offset: 0x00013A8C
	[Conditional("UNITY_PS4")]
	[Conditional("UNITY_PS5")]
	[Conditional("UNITY_EDITOR")]
	public static void PlayStation_EndOnlyAllowOverrideController()
	{
	}

	// Token: 0x06000336 RID: 822 RVA: 0x0001588E File Offset: 0x00013A8E
	[Conditional("UNITY_PS4")]
	[Conditional("UNITY_PS5")]
	[Conditional("UNITY_EDITOR")]
	public static void PlayStation_BeginPlayOnController_Override()
	{
	}

	// Token: 0x06000337 RID: 823 RVA: 0x00015890 File Offset: 0x00013A90
	[Conditional("UNITY_PS4")]
	[Conditional("UNITY_PS5")]
	[Conditional("UNITY_EDITOR")]
	public static void PlayStation_EndPlayOnController_Override()
	{
	}

	// Token: 0x06000338 RID: 824 RVA: 0x00015894 File Offset: 0x00013A94
	public void PlayOnce(AudioClip hClip, SGGameAudio.CHANNEL.ID nChannel = SGGameAudio.CHANNEL.ID.SFX, float fVolume = 1f, float fPitch = 1f, float fDelay = 0f, Vector3? vWorldPos = null, float fReverbMix = 1f, float fPanning = 0f, float fFadeIn = 0f, float fFadeOut = 0f, AnimationCurve hFalloff = null, float fFalloffMinDist = 0f, float fFalloffMaxDist = 0f)
	{
		if (hClip == null || fVolume <= 0f || fPitch <= 0f)
		{
			return;
		}
		SGAudioInPlay audioFromPool = this.GetAudioFromPool(false);
		audioFromPool.Setup(0U, hClip, false, false, this.m_hMixerChannels[(int)nChannel].hMixerGroup, vWorldPos);
		audioFromPool.SetReverbMix(fReverbMix);
		audioFromPool.SetPanning(fPanning);
		if (hFalloff != null)
		{
			audioFromPool.SetCustomFalloff(hFalloff, fFalloffMinDist, fFalloffMaxDist);
		}
		audioFromPool.PlayOnce(fVolume, fPitch, fDelay, fFadeIn, fFadeOut);
	}

	// Token: 0x06000339 RID: 825 RVA: 0x00015910 File Offset: 0x00013B10
	public SGDedicatedAudioHandle GetDedicatedAudioHandle(AudioClip hClip, bool bLoop, bool bLowPassEnabled = false, SGGameAudio.CHANNEL.ID nChannel = SGGameAudio.CHANNEL.ID.SFX)
	{
		return new SGDedicatedAudioHandle(this.GetAudioInPlayInstance(hClip, bLoop, bLowPassEnabled, nChannel));
	}

	// Token: 0x0600033A RID: 826 RVA: 0x00015922 File Offset: 0x00013B22
	public uint GetDedicatedAudio(AudioClip hClip, bool bLoop, bool bLowPassEnabled = false, SGGameAudio.CHANNEL.ID nChannel = SGGameAudio.CHANNEL.ID.SFX)
	{
		return this.GetAudioInPlayInstance(hClip, bLoop, bLowPassEnabled, nChannel).GetPlaybackUID();
	}

	// Token: 0x0600033B RID: 827 RVA: 0x00015934 File Offset: 0x00013B34
	private SGAudioInPlay GetAudioInPlayInstance(AudioClip hClip, bool bLoop, bool bLowPassEnabled, SGGameAudio.CHANNEL.ID nChannel)
	{
		SGAudioInPlay audioFromPool = this.GetAudioFromPool(true);
		uint num = (SGGameAudio.PLAYBACKUID += 1U);
		audioFromPool.Setup(num, hClip, bLoop, bLowPassEnabled, this.m_hMixerChannels[(int)nChannel].hMixerGroup, null);
		this.m_hDedicatedLookup.Add(num, audioFromPool);
		return audioFromPool;
	}

	// Token: 0x0600033C RID: 828 RVA: 0x0001598A File Offset: 0x00013B8A
	[Conditional("UNITY_PS4")]
	[Conditional("UNITY_PS5")]
	[Conditional("UNITY_EDITOR")]
	public void SetPlayOnController(uint nUID)
	{
	}

	// Token: 0x0600033D RID: 829 RVA: 0x0001598C File Offset: 0x00013B8C
	public void Play(uint nUID, float fFadeIn = 0f, float fPlaybackOffset = 0f)
	{
		SGAudioInPlay audioFromLookup = this.GetAudioFromLookup(nUID);
		if (audioFromLookup != null)
		{
			audioFromLookup.Play(fFadeIn, fPlaybackOffset, 0f);
		}
	}

	// Token: 0x0600033E RID: 830 RVA: 0x000159B4 File Offset: 0x00013BB4
	public void Stop(uint nUID, bool bReturnToPool = false, float fFadeOut = 0f)
	{
		SGAudioInPlay audioFromLookup = this.GetAudioFromLookup(nUID);
		if (audioFromLookup != null)
		{
			audioFromLookup.Stop(fFadeOut, bReturnToPool);
		}
	}

	// Token: 0x0600033F RID: 831 RVA: 0x000159D4 File Offset: 0x00013BD4
	public void StopAllOnce(SGGameAudio.CHANNEL.ID nChannel, float fFadeOut = 0f)
	{
		if (nChannel == SGGameAudio.CHANNEL.ID.Unknown)
		{
			return;
		}
		AudioMixerGroup hMixerGroup = this.m_hMixerChannels[(int)nChannel].hMixerGroup;
		for (int i = 0; i < this.m_hActiveManagedInstances.Count; i++)
		{
			SGAudioInPlay sgaudioInPlay = this.m_hActiveManagedInstances[i];
			if (sgaudioInPlay.IsPlaybackInMixerGroup(hMixerGroup))
			{
				sgaudioInPlay.Stop(fFadeOut, true);
			}
		}
	}

	// Token: 0x06000340 RID: 832 RVA: 0x00015A2C File Offset: 0x00013C2C
	public bool IsPlaying(uint nUID)
	{
		SGAudioInPlay audioFromLookup = this.GetAudioFromLookup(nUID);
		return audioFromLookup != null && audioFromLookup.IsPlaying();
	}

	// Token: 0x06000341 RID: 833 RVA: 0x00015A4C File Offset: 0x00013C4C
	public void SetVolume(uint nUID, float fVolume)
	{
		SGAudioInPlay audioFromLookup = this.GetAudioFromLookup(nUID);
		if (audioFromLookup != null)
		{
			audioFromLookup.SetVolume(fVolume);
		}
	}

	// Token: 0x06000342 RID: 834 RVA: 0x00015A6C File Offset: 0x00013C6C
	public void SetPosition(uint nUID, Vector3? vPosition, float fSpatialBlend = 1f)
	{
		SGAudioInPlay audioFromLookup = this.GetAudioFromLookup(nUID);
		if (audioFromLookup != null)
		{
			audioFromLookup.SetPosition(vPosition, fSpatialBlend);
		}
	}

	// Token: 0x06000343 RID: 835 RVA: 0x00015A8C File Offset: 0x00013C8C
	public void SetCustomFalloff(uint nUID, AnimationCurve hFalloff, float fMinDist = 0f, float fMaxDist = 0f)
	{
		SGAudioInPlay audioFromLookup = this.GetAudioFromLookup(nUID);
		if (audioFromLookup != null)
		{
			audioFromLookup.SetCustomFalloff(hFalloff, fMinDist, fMaxDist);
		}
	}

	// Token: 0x06000344 RID: 836 RVA: 0x00015AB0 File Offset: 0x00013CB0
	public void SetLowPass(uint nUID, float fValue)
	{
		SGAudioInPlay audioFromLookup = this.GetAudioFromLookup(nUID);
		if (audioFromLookup != null)
		{
			audioFromLookup.SetLowPass(fValue);
		}
	}

	// Token: 0x06000345 RID: 837 RVA: 0x00015AD0 File Offset: 0x00013CD0
	public float GetVolume(uint nUID)
	{
		SGAudioInPlay audioFromLookup = this.GetAudioFromLookup(nUID);
		if (audioFromLookup == null)
		{
			return 0f;
		}
		return audioFromLookup.GetVolume();
	}

	// Token: 0x06000346 RID: 838 RVA: 0x00015AF4 File Offset: 0x00013CF4
	public void SetPitch(uint nUID, float fPitch)
	{
		SGAudioInPlay audioFromLookup = this.GetAudioFromLookup(nUID);
		if (audioFromLookup != null)
		{
			audioFromLookup.SetPitch(fPitch);
		}
	}

	// Token: 0x06000347 RID: 839 RVA: 0x00015B14 File Offset: 0x00013D14
	public float GetPitch(uint nUID)
	{
		SGAudioInPlay audioFromLookup = this.GetAudioFromLookup(nUID);
		if (audioFromLookup == null)
		{
			return 1f;
		}
		return audioFromLookup.GetPitch();
	}

	// Token: 0x06000348 RID: 840 RVA: 0x00015B38 File Offset: 0x00013D38
	private float UpdateDSPTime()
	{
		SGGameAudio.DSPTIME = (float)AudioSettings.dspTime + 4096f;
		float num = SGGameAudio.DSPTIME - SGGameAudio.LASTFRAME_DSPTIME;
		SGGameAudio.LASTFRAME_DSPTIME = SGGameAudio.DSPTIME;
		return num;
	}

	// Token: 0x06000349 RID: 841 RVA: 0x00015B60 File Offset: 0x00013D60
	public void Hibernate(bool bInstantStop)
	{
		this.m_nHibernateStackID++;
		SGGameAudio.HibernateStackTrace hibernateStackTrace = this.l_hHibernateStackTraces.AddInstance();
		hibernateStackTrace.nStackID = this.m_nHibernateStackID;
		hibernateStackTrace.fTimeStamp = SGGameAudio.DSPTIME;
		for (int i = 0; i < this.m_hActiveManagedInstances.Count; i++)
		{
			if (this.m_hActiveManagedInstances[i].OnHibernate(this.m_nHibernateStackID, bInstantStop))
			{
				hibernateStackTrace.hAudioInPlay.Add(this.m_hActiveManagedInstances[i]);
			}
		}
		for (int j = 0; j < this.m_hActiveDedicatedInstances.Count; j++)
		{
			if (this.m_hActiveDedicatedInstances[j].OnHibernate(this.m_nHibernateStackID, bInstantStop))
			{
				hibernateStackTrace.hAudioInPlay.Add(this.m_hActiveDedicatedInstances[j]);
			}
		}
		for (int k = 0; k < this.m_hUpdateReceiver.Count; k++)
		{
			SGScriptAudio sgscriptAudio = this.m_hUpdateReceiver[k] as SGScriptAudio;
			if (sgscriptAudio != null && sgscriptAudio.OnHibernate(this.m_nHibernateStackID))
			{
				hibernateStackTrace.hScriptAudio.Add(sgscriptAudio);
			}
		}
	}

	// Token: 0x0600034A RID: 842 RVA: 0x00015C78 File Offset: 0x00013E78
	public void UnHibernate(bool bClearStack = false)
	{
		while (this.m_nHibernateStackID >= 0)
		{
			SGGameAudio.HibernateStackTrace hibernateStackTrace = null;
			for (int i = 0; i < this.l_hHibernateStackTraces.Count; i++)
			{
				if (this.l_hHibernateStackTraces[i].nStackID == this.m_nHibernateStackID)
				{
					hibernateStackTrace = this.l_hHibernateStackTraces[i];
					break;
				}
			}
			float num = SGGameAudio.DSPTIME - hibernateStackTrace.fTimeStamp;
			for (int j = hibernateStackTrace.hAudioInPlay.Count - 1; j >= 0; j--)
			{
				if (hibernateStackTrace.hAudioInPlay[j].OnHibernateResume(hibernateStackTrace.nStackID, num))
				{
					hibernateStackTrace.hAudioInPlay.RemoveAt(j);
				}
			}
			for (int k = hibernateStackTrace.hScriptAudio.Count - 1; k >= 0; k--)
			{
				if (hibernateStackTrace.hScriptAudio[k].OnHibernateResume(hibernateStackTrace.nStackID, num))
				{
					hibernateStackTrace.hScriptAudio.RemoveAt(k);
				}
			}
			this.m_nHibernateStackID--;
			this.l_hHibernateStackTraces.Remove(hibernateStackTrace);
			if (!bClearStack)
			{
				break;
			}
		}
	}

	// Token: 0x0600034B RID: 843 RVA: 0x00015D84 File Offset: 0x00013F84
	public bool IsHibernateChannelsMuted()
	{
		if (this.m_nHibernateStackID >= 0)
		{
			if (this.GetMixerVolume(SGGameAudio.CHANNEL.ID.Ingame) < 0.01f)
			{
				return true;
			}
			if (this.GetMixerVolume(SGGameAudio.CHANNEL.ID.SFX) < 0.01f && this.GetMixerVolume(SGGameAudio.CHANNEL.ID.Music) < 0.01f && this.GetMixerVolume(SGGameAudio.CHANNEL.ID.SubTrack) < 0.01f)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600034C RID: 844 RVA: 0x00015DD8 File Offset: 0x00013FD8
	public void OnUpdate()
	{
		float num = this.UpdateDSPTime();
		for (int i = this.m_hActiveManagedInstances.Count - 1; i >= 0; i--)
		{
			SGAudioInPlay sgaudioInPlay = this.m_hActiveManagedInstances[i];
			sgaudioInPlay.OnUpdate(num);
			if (sgaudioInPlay.IsPlaybackFinished())
			{
				sgaudioInPlay.ReturnToPool();
				this.m_hAudioInstancePool.Add(sgaudioInPlay);
				this.m_hActiveManagedInstances.RemoveAt(i);
			}
		}
		for (int j = this.m_hActiveDedicatedInstances.Count - 1; j >= 0; j--)
		{
			SGAudioInPlay sgaudioInPlay2 = this.m_hActiveDedicatedInstances[j];
			sgaudioInPlay2.OnUpdate(num);
			if (sgaudioInPlay2.IsPlaybackFinished())
			{
				this.m_hDedicatedLookup.Remove(sgaudioInPlay2.GetPlaybackUID());
				sgaudioInPlay2.ReturnToPool();
				this.m_hAudioInstancePool.Add(sgaudioInPlay2);
				this.m_hActiveDedicatedInstances.RemoveAt(j);
			}
		}
		int k = 0;
		int count = this.m_hUpdateReceiver.Count;
		while (k < count)
		{
			this.m_hUpdateReceiver[k].OnGameAudioUpdate(num);
			k++;
		}
	}

	// Token: 0x0600034D RID: 845 RVA: 0x00015EDC File Offset: 0x000140DC
	public void SetMixerVolume(SGGameAudio.CHANNEL.ID nChannel, float fValue, SGGameAudio.MixerModifier nModifier = SGGameAudio.MixerModifier.None)
	{
		switch (nModifier)
		{
		case SGGameAudio.MixerModifier.None:
			this.m_hMixerChannels[(int)nChannel].fVolume = fValue;
			break;
		case SGGameAudio.MixerModifier.Additive:
			this.m_hMixerChannels[(int)nChannel].fVolume += fValue;
			break;
		case SGGameAudio.MixerModifier.Multiply:
			this.m_hMixerChannels[(int)nChannel].fVolume *= fValue;
			break;
		}
		this.m_hMixerChannels[(int)nChannel].fVolume = Mathf.Clamp01(this.m_hMixerChannels[(int)nChannel].fVolume);
	}

	// Token: 0x0600034E RID: 846 RVA: 0x00015F6C File Offset: 0x0001416C
	public float GetMixerVolume(SGGameAudio.CHANNEL.ID nChannel)
	{
		return this.m_hMixerChannels[(int)nChannel].fVolume;
	}

	// Token: 0x0600034F RID: 847 RVA: 0x00015F80 File Offset: 0x00014180
	public void ApplyMixerValues()
	{
		for (int i = 0; i < this.m_hMixerChannels.Count; i++)
		{
			SGGameAudio.CHANNEL channel = this.m_hMixerChannels[i];
			if (channel != null)
			{
				float num = -80f + channel.fVolume * (80f + channel.fBaseLine);
				this.m_hActiveMixer.SetFloat(channel.sExposedVolume, num);
			}
		}
	}

	// Token: 0x06000350 RID: 848 RVA: 0x00015FE0 File Offset: 0x000141E0
	public bool TryGetPlayingAudioPresetTime(AudioPreset hAudioPreset, out float fPresetTime)
	{
		if (hAudioPreset != null)
		{
			int i = 0;
			int count = this.m_hUpdateReceiver.Count;
			while (i < count)
			{
				SGScriptAudio sgscriptAudio = this.m_hUpdateReceiver[i] as SGScriptAudio;
				if (sgscriptAudio != null && sgscriptAudio.audioPreset == hAudioPreset && sgscriptAudio.HasDedicatedInstance())
				{
					fPresetTime = sgscriptAudio.GetCurrentTime();
					return true;
				}
				i++;
			}
		}
		fPresetTime = -1f;
		return false;
	}

	// Token: 0x04000539 RID: 1337
	private bool m_bInitiated;

	// Token: 0x0400053A RID: 1338
	private AudioMixer m_hActiveMixer;

	// Token: 0x0400053B RID: 1339
	private AudioMixerGroup m_hDefaultMixerGroup;

	// Token: 0x0400053C RID: 1340
	private List<SGGameAudio.CHANNEL> m_hMixerChannels = new List<SGGameAudio.CHANNEL>(8);

	// Token: 0x0400053D RID: 1341
	private GameObject m_hGameAudioRoot;

	// Token: 0x0400053E RID: 1342
	private List<SGAudioInPlay> m_hAudioInstancePool;

	// Token: 0x0400053F RID: 1343
	private List<SGAudioInPlay> m_hActiveManagedInstances;

	// Token: 0x04000540 RID: 1344
	private List<SGAudioInPlay> m_hActiveDedicatedInstances;

	// Token: 0x04000541 RID: 1345
	private Dictionary<uint, SGAudioInPlay> m_hDedicatedLookup = new Dictionary<uint, SGAudioInPlay>(256);

	// Token: 0x04000542 RID: 1346
	private static uint PLAYBACKUID;

	// Token: 0x04000543 RID: 1347
	private List<SGGameAudio.IUpdateCallback> m_hUpdateReceiver = new List<SGGameAudio.IUpdateCallback>(64);

	// Token: 0x04000544 RID: 1348
	private int m_nHibernateStackID = -1;

	// Token: 0x04000545 RID: 1349
	private SGPooledList<SGGameAudio.HibernateStackTrace> l_hHibernateStackTraces = new SGPooledList<SGGameAudio.HibernateStackTrace>(new SGObjectPool<SGGameAudio.HibernateStackTrace>(4, new SGObjectPool<SGGameAudio.HibernateStackTrace>.ResetFunction(SGGameAudio.HibernateStackTrace.ReturnToPool)));

	// Token: 0x0200022F RID: 559
	public interface IUpdateCallback
	{
		// Token: 0x06001B3E RID: 6974
		void OnGameAudioUpdate(float fDeltaTime);
	}

	// Token: 0x02000230 RID: 560
	public class CHANNEL
	{
		// Token: 0x040020B3 RID: 8371
		public SGGameAudio.CHANNEL.ID nID = SGGameAudio.CHANNEL.ID.Unknown;

		// Token: 0x040020B4 RID: 8372
		public float fVolume = 1f;

		// Token: 0x040020B5 RID: 8373
		public float fBaseLine;

		// Token: 0x040020B6 RID: 8374
		public string sExposedVolume = string.Empty;

		// Token: 0x040020B7 RID: 8375
		public AudioMixerGroup hMixerGroup;

		// Token: 0x020004F3 RID: 1267
		public enum ID
		{
			// Token: 0x04002E9C RID: 11932
			Unknown = -1,
			// Token: 0x04002E9D RID: 11933
			Master,
			// Token: 0x04002E9E RID: 11934
			Menu,
			// Token: 0x04002E9F RID: 11935
			Ingame,
			// Token: 0x04002EA0 RID: 11936
			SFX,
			// Token: 0x04002EA1 RID: 11937
			InteractUI,
			// Token: 0x04002EA2 RID: 11938
			PopupUI,
			// Token: 0x04002EA3 RID: 11939
			Unaffected,
			// Token: 0x04002EA4 RID: 11940
			Music,
			// Token: 0x04002EA5 RID: 11941
			SubTrack,
			// Token: 0x04002EA6 RID: 11942
			Count
		}
	}

	// Token: 0x02000231 RID: 561
	private class HibernateStackTrace
	{
		// Token: 0x06001B40 RID: 6976 RVA: 0x000E1ABD File Offset: 0x000DFCBD
		public static void ReturnToPool(SGGameAudio.HibernateStackTrace hStackTrace)
		{
			hStackTrace.nStackID = -1;
			hStackTrace.fTimeStamp = -1f;
			hStackTrace.hAudioInPlay.Clear();
			hStackTrace.hScriptAudio.Clear();
		}

		// Token: 0x040020B8 RID: 8376
		public int nStackID;

		// Token: 0x040020B9 RID: 8377
		public float fTimeStamp;

		// Token: 0x040020BA RID: 8378
		public List<SGAudioInPlay> hAudioInPlay = new List<SGAudioInPlay>(256);

		// Token: 0x040020BB RID: 8379
		public List<SGScriptAudio> hScriptAudio = new List<SGScriptAudio>(256);
	}

	// Token: 0x02000232 RID: 562
	public enum MixerModifier
	{
		// Token: 0x040020BD RID: 8381
		None,
		// Token: 0x040020BE RID: 8382
		Additive,
		// Token: 0x040020BF RID: 8383
		Multiply
	}
}
