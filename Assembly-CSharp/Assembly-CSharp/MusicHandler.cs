using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000171 RID: 369
public class MusicHandler
{
	// Token: 0x1700004B RID: 75
	// (get) Token: 0x06001271 RID: 4721 RVA: 0x0009C6EA File Offset: 0x0009A8EA
	public static MusicHandler Instance
	{
		get
		{
			if (MusicHandler.l_hInstance == null)
			{
				MusicHandler.l_hInstance = new MusicHandler();
			}
			return MusicHandler.l_hInstance;
		}
	}

	// Token: 0x06001272 RID: 4722 RVA: 0x0009C704 File Offset: 0x0009A904
	public void Init(Scene hScene, List<RoomParent> hRoomParentsInScene)
	{
		this.OnUnload();
		Dictionary<AudioPreset, MusicHandler.MusicEvent> dictionary = new Dictionary<AudioPreset, MusicHandler.MusicEvent>();
		for (int i = 0; i < hRoomParentsInScene.Count; i++)
		{
			RoomParent roomParent = hRoomParentsInScene[i];
			if (roomParent.musicPreset != null && roomParent.musicPreset.mainTrack != null)
			{
				MusicHandler.MusicEvent musicEvent;
				if (!dictionary.TryGetValue(roomParent.musicPreset.mainTrack, out musicEvent))
				{
					musicEvent = new MusicHandler.MusicEvent();
					musicEvent.hMusicPreset = roomParent.musicPreset;
					musicEvent.hMainTrack.SetAudioPreset(musicEvent.hMusicPreset.mainTrack, false);
					if (musicEvent.hMusicPreset.subTrack != null)
					{
						musicEvent.bSilentPlay = !musicEvent.hMusicPreset.IsPlayOnAwake();
						musicEvent.hSubTrack.SetAudioPreset(musicEvent.hMusicPreset.subTrack, true);
					}
					else
					{
						musicEvent.bStopped = !musicEvent.hMusicPreset.IsPlayOnAwake();
					}
					if (!musicEvent.bStopped && !musicEvent.bSilentPlay)
					{
						musicEvent.fRequestedTargetFade = 1f;
						musicEvent.fRequestedCurrentFade = 1f;
					}
					if (musicEvent.hPhonograph == null)
					{
						musicEvent.hPhonograph = roomParent.GetComponentInChildren<Phonograph>(true);
						if (musicEvent.hPhonograph != null)
						{
							musicEvent.bHasBeenPlayedOnPhonograph = musicEvent.hPhonograph.phonographOn != null && musicEvent.hPhonograph.phonographOn.activeSelf;
						}
					}
					this.m_hMusicEvents.Add(musicEvent);
					dictionary.Add(musicEvent.hMusicPreset.mainTrack, musicEvent);
				}
				else if (musicEvent.hPhonograph == null)
				{
					musicEvent.hPhonograph = roomParent.GetComponentInChildren<Phonograph>(true);
					if (musicEvent.hPhonograph != null)
					{
						musicEvent.bHasBeenPlayedOnPhonograph = musicEvent.hPhonograph.phonographOn != null && musicEvent.hPhonograph.phonographOn.activeSelf;
					}
				}
				this.m_hMusicEventLookup.Add(roomParent.GetRoomID(), musicEvent);
			}
		}
	}

	// Token: 0x06001273 RID: 4723 RVA: 0x0009C8FC File Offset: 0x0009AAFC
	public void OnInitComplete()
	{
		MusicHandler.MusicEvent musicEvent;
		if (this.m_hCurrentRoom != null && this.m_hMusicEventLookup.TryGetValue(this.m_hCurrentRoom.GetRoomID(), out musicEvent))
		{
			this.m_hInitialRoomEvent = musicEvent;
		}
		for (int i = 0; i < this.m_hMusicEvents.Count; i++)
		{
			MusicHandler.MusicEvent musicEvent2 = this.m_hMusicEvents[i];
			if (!musicEvent2.bStopped)
			{
				musicEvent2.hMainTrack.Play(true);
				musicEvent2.hSubTrack.Play(true);
			}
		}
		this.m_bMusicEventSnapProperties = true;
	}

	// Token: 0x06001274 RID: 4724 RVA: 0x0009C984 File Offset: 0x0009AB84
	public void OnNewGameRequest()
	{
		MusicPreset musicPreset;
		float num;
		if (BootScript.Instance.IsSynchronizeTitleScreenMusicPending(out musicPreset, out num))
		{
			for (int i = 0; i < this.m_hMusicEvents.Count; i++)
			{
				MusicHandler.MusicEvent musicEvent = this.m_hMusicEvents[i];
				if (!(musicEvent.hMusicPreset != musicPreset) && !musicEvent.bStopped)
				{
					musicEvent.hMainTrack.SynchronizePlayback(num);
					musicEvent.hSubTrack.SynchronizePlayback(num);
				}
			}
		}
		if (this.m_hInitialRoomEvent != null)
		{
			this.m_bKeepInitialRoomEvent = true;
			this.m_hInitialRoomEvent.fSubTrackCurrentVolume = (this.m_hInitialRoomEvent.fSubTrackTargetVolume = 1f);
			if (!this.m_hInitialRoomEvent.hSubTrack.IsPlaying())
			{
				this.m_hInitialRoomEvent.hSubTrack.Play(false);
			}
			this.m_hInitialRoomEvent.hSubTrack.SetVolume(this.m_hInitialRoomEvent.fSubTrackCurrentVolume);
		}
	}

	// Token: 0x06001275 RID: 4725 RVA: 0x0009CA60 File Offset: 0x0009AC60
	public void OnReset(bool bLoadState = false)
	{
		this.m_hCurrentRoom = null;
		this.m_nCurrentMusicEventIndex = -1;
		this.m_bHasRoomChangeModifiers = false;
		this.m_fTimeSinceRoomChange = float.MaxValue;
		this.m_bMusicEventDirtyFlag = false;
		this.m_bMusicEventSnapProperties = true;
		this.m_hActiveRoomMusicModifiers.Clear();
		for (int i = 0; i < this.m_hMusicEvents.Count; i++)
		{
			MusicHandler.MusicEvent musicEvent = this.m_hMusicEvents[i];
			musicEvent.hMainTrack.Stop(true);
			musicEvent.bRewindPending = false;
			musicEvent.bSameTrackPending = false;
			musicEvent.fVolumeModifiers = 0f;
			musicEvent.fAdjustVolumeDuration = 0f;
			musicEvent.fRequestedTargetFade = 0f;
			musicEvent.fRequestedCurrentFade = 0f;
			musicEvent.fRequestedFadeDuration = 0f;
			musicEvent.fCurrentVolume = (musicEvent.fTargetVolume = 0f);
			musicEvent.fCurrentReverb = (musicEvent.fTargetReverb = 1f);
			musicEvent.bKeepLowPass = false;
			musicEvent.fCurrentLowPass = (musicEvent.fTargetLowPass = 0f);
			if (this.m_bKeepInitialRoomEvent && musicEvent != this.m_hInitialRoomEvent)
			{
				musicEvent.hSubTrack.Stop(true);
				musicEvent.fSubTrackCurrentVolume = (musicEvent.fSubTrackTargetVolume = 0f);
			}
			if (!bLoadState)
			{
				musicEvent.bStopped = !musicEvent.hMusicPreset.IsPlayOnAwake() && !musicEvent.hSubTrack.CanPlay();
				musicEvent.bSilentPlay = !musicEvent.hMusicPreset.IsPlayOnAwake() && musicEvent.hSubTrack.CanPlay();
			}
			if (!musicEvent.bStopped)
			{
				if (!musicEvent.bSilentPlay)
				{
					musicEvent.fRequestedTargetFade = 1f;
					musicEvent.fRequestedCurrentFade = 1f;
				}
				musicEvent.hMainTrack.Play(true);
				musicEvent.hSubTrack.Play(true);
			}
		}
		this.m_bKeepInitialRoomEvent = false;
		MusicPreset musicPreset;
		float num;
		if (BootScript.Instance.IsSynchronizeTitleScreenMusicPending(out musicPreset, out num))
		{
			for (int j = 0; j < this.m_hMusicEvents.Count; j++)
			{
				MusicHandler.MusicEvent musicEvent2 = this.m_hMusicEvents[j];
				if (!(musicEvent2.hMusicPreset != musicPreset) && !musicEvent2.bStopped)
				{
					musicEvent2.hMainTrack.SynchronizePlayback(num);
					musicEvent2.hSubTrack.SynchronizePlayback(num);
				}
			}
		}
	}

	// Token: 0x06001276 RID: 4726 RVA: 0x0009CC94 File Offset: 0x0009AE94
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		if (this.m_hMusicEvents.Count != hLoadData.hMusicEventStates.Count)
		{
			return;
		}
		for (int i = 0; i < this.m_hMusicEvents.Count; i++)
		{
			this.m_hMusicEvents[i].bStopped = hLoadData.hMusicEventStates[i].bStopped;
			this.m_hMusicEvents[i].bSilentPlay = hLoadData.hMusicEventStates[i].bSilentPlay;
			this.m_hMusicEvents[i].bHasBeenPlayedOnPhonograph = hLoadData.hMusicEventStates[i].bHasBeenPlayedOnPhonograph;
		}
		this.OnReset(true);
	}

	// Token: 0x06001277 RID: 4727 RVA: 0x0009CD40 File Offset: 0x0009AF40
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		hSaveData.hMusicEventStates.Clear();
		for (int i = 0; i < this.m_hMusicEvents.Count; i++)
		{
			MusicHandler.MUSICEVENTSTATE musiceventstate = new MusicHandler.MUSICEVENTSTATE();
			musiceventstate.bStopped = this.m_hMusicEvents[i].bStopped;
			musiceventstate.bSilentPlay = this.m_hMusicEvents[i].bSilentPlay;
			musiceventstate.bHasBeenPlayedOnPhonograph = this.m_hMusicEvents[i].bHasBeenPlayedOnPhonograph;
			hSaveData.hMusicEventStates.Add(musiceventstate);
		}
	}

	// Token: 0x06001278 RID: 4728 RVA: 0x0009CDC8 File Offset: 0x0009AFC8
	public void OnUnload()
	{
		this.m_hCurrentRoom = null;
		this.m_nCurrentMusicEventIndex = -1;
		this.m_bHasRoomChangeModifiers = false;
		this.m_fTimeSinceRoomChange = float.MaxValue;
		this.m_bMusicEventDirtyFlag = false;
		this.m_bMusicEventSnapProperties = true;
		for (int i = 0; i < this.m_hMusicEvents.Count; i++)
		{
			MusicHandler.MusicEvent musicEvent = this.m_hMusicEvents[i];
			musicEvent.hMainTrack.Stop(true);
			musicEvent.hSubTrack.Stop(true);
		}
		this.m_hMusicEvents.Clear();
		this.m_hMusicEventLookup.Clear();
	}

	// Token: 0x06001279 RID: 4729 RVA: 0x0009CE54 File Offset: 0x0009B054
	public void ApplyVolumeToAllMusic(float fVolume)
	{
		for (int i = 0; i < this.m_hMusicEvents.Count; i++)
		{
			MusicHandler.MusicEvent musicEvent = this.m_hMusicEvents[i];
			if (!musicEvent.bSilentPlay && musicEvent.fCurrentVolume > fVolume)
			{
				musicEvent.fCurrentVolume = fVolume;
				musicEvent.hMainTrack.SetVolume(musicEvent.fCurrentVolume);
			}
		}
	}

	// Token: 0x0600127A RID: 4730 RVA: 0x0009CEB0 File Offset: 0x0009B0B0
	public void ApplyVolumeToAllSubTracks(float fVolume)
	{
		for (int i = 0; i < this.m_hMusicEvents.Count; i++)
		{
			MusicHandler.MusicEvent musicEvent = this.m_hMusicEvents[i];
			if (musicEvent.hSubTrack.CanPlay() && musicEvent.fSubTrackCurrentVolume > fVolume)
			{
				musicEvent.fSubTrackCurrentVolume = fVolume;
				musicEvent.hSubTrack.SetVolume(musicEvent.fSubTrackCurrentVolume);
			}
		}
	}

	// Token: 0x0600127B RID: 4731 RVA: 0x0009CF10 File Offset: 0x0009B110
	public bool HasAllPhonographsBeenPlayed()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < this.m_hMusicEvents.Count; i++)
		{
			MusicHandler.MusicEvent musicEvent = this.m_hMusicEvents[i];
			if (musicEvent.hPhonograph != null)
			{
				num++;
				if (musicEvent.bHasBeenPlayedOnPhonograph)
				{
					num2++;
				}
				if (musicEvent.hPhonograph.phonographOn != null && musicEvent.hPhonograph.phonographOn.activeSelf)
				{
					num3++;
				}
			}
		}
		return num == num3;
	}

	// Token: 0x0600127C RID: 4732 RVA: 0x0009CF98 File Offset: 0x0009B198
	public void RequestPlayInRoom(int nRoomID, float fFadeDuration)
	{
		SGAudioSettings audioSettings = LevelConfig.Active.audioSettings;
		MusicHandler.MusicEvent musicEvent = ((this.m_nCurrentMusicEventIndex != -1) ? this.m_hMusicEvents[this.m_nCurrentMusicEventIndex] : null);
		MusicHandler.MusicEvent musicEvent2;
		if (this.m_hMusicEventLookup.TryGetValue(nRoomID, out musicEvent2) && (musicEvent2.bStopped || musicEvent2.bSilentPlay))
		{
			if (this.m_hCurrentRoom != null && this.m_hCurrentRoom.GetRoomID() == nRoomID)
			{
				musicEvent2.fAdjustVolumeDuration = 0f;
				musicEvent2.fCurrentVolume = (musicEvent2.fTargetVolume = this.m_hCurrentRoom.musicVolume);
				musicEvent2.fRequestedTargetFade = 1f;
				musicEvent2.fRequestedFadeDuration = ((fFadeDuration <= 0f) ? audioSettings.musicPlayEventFadeIn : fFadeDuration);
				if (!musicEvent2.hMainTrack.IsPlaying())
				{
					musicEvent2.fRequestedCurrentFade = 0f;
					musicEvent2.hMainTrack.Play(true);
				}
				else if (musicEvent2.bSilentPlay && this.m_bMusicEventDirtyFlag)
				{
					if (musicEvent != musicEvent2)
					{
						musicEvent2.fRequestedFadeDuration = audioSettings.musicFadeInTrackChange;
					}
					else
					{
						musicEvent2.fRequestedFadeDuration = audioSettings.musicFadeSameTrack;
					}
				}
				musicEvent2.fRequestedFadeDuration = Mathf.Max(musicEvent2.fRequestedFadeDuration, Mathf.Epsilon);
				if (this.m_bMusicEventDirtyFlag)
				{
					if (musicEvent != null)
					{
						musicEvent.fTargetVolume = 0f;
						musicEvent.fAdjustVolumeDuration = Mathf.Max(audioSettings.musicFadeOutTrackChange, Mathf.Epsilon);
					}
					this.m_bMusicEventDirtyFlag = false;
				}
				this.m_nCurrentMusicEventIndex = this.m_hMusicEvents.IndexOf(musicEvent2);
			}
			musicEvent2.bStopped = false;
			musicEvent2.bSilentPlay = false;
			musicEvent2.bRewindPending = false;
			musicEvent2.bSameTrackPending = false;
			if (musicEvent2.hPhonograph != null)
			{
				musicEvent2.bHasBeenPlayedOnPhonograph = true;
			}
		}
	}

	// Token: 0x0600127D RID: 4733 RVA: 0x0009D138 File Offset: 0x0009B338
	public void RequestStopInRoom(int nRoomID, float fFadeDuration, bool bRewind)
	{
		SGAudioSettings audioSettings = LevelConfig.Active.audioSettings;
		MusicHandler.MusicEvent musicEvent = ((this.m_nCurrentMusicEventIndex != -1) ? this.m_hMusicEvents[this.m_nCurrentMusicEventIndex] : null);
		MusicHandler.MusicEvent musicEvent2;
		if (this.m_hMusicEventLookup.TryGetValue(nRoomID, out musicEvent2) && !musicEvent2.bStopped && !musicEvent2.bSilentPlay)
		{
			if (!musicEvent2.hSubTrack.CanPlay())
			{
				musicEvent2.bStopped = true;
				musicEvent2.bRewindPending = bRewind;
			}
			else
			{
				musicEvent2.bSilentPlay = true;
			}
			musicEvent2.fRequestedTargetFade = 0f;
			musicEvent2.fRequestedFadeDuration = ((fFadeDuration <= 0f) ? audioSettings.musicStopEventFadeOut : fFadeDuration);
			musicEvent2.fRequestedFadeDuration = Mathf.Max(musicEvent2.fRequestedFadeDuration, Mathf.Epsilon);
			if (musicEvent2 == musicEvent && !musicEvent2.bSilentPlay)
			{
				this.m_nCurrentMusicEventIndex = -1;
			}
		}
	}

	// Token: 0x0600127E RID: 4734 RVA: 0x0009D1F8 File Offset: 0x0009B3F8
	public void OnInteractFlagsChanged(InteractHandler hInteractHandler)
	{
		this.m_bForceMuteAll = InteractHandler.Instance.HasFlag("MIRRORMODE") || InteractHandler.Instance.HasFlag("OCU3_SOLVED");
	}

	// Token: 0x0600127F RID: 4735 RVA: 0x0009D224 File Offset: 0x0009B424
	public void OnLoreleiRoomChange(RoomParent hLeaveRoom, RoomParent hEnterRoom, Vector3? vTeleportPos = null)
	{
		SGAudioSettings audioSettings = LevelConfig.Active.audioSettings;
		if (this.m_hCurrentRoom != hEnterRoom)
		{
			this.m_bHasRoomChangeModifiers = false;
			if (hEnterRoom != null)
			{
				MusicHandler.MusicEvent musicEvent;
				if (this.m_hMusicEventLookup.TryGetValue(hEnterRoom.GetRoomID(), out musicEvent) && !musicEvent.bStopped)
				{
					musicEvent.bSameTrackPending = hLeaveRoom != null && hLeaveRoom.musicPreset == hEnterRoom.musicPreset;
				}
				for (int i = 0; i < this.m_hActiveRoomMusicModifiers.Count; i++)
				{
					RoomParent.RoomMusicModifier roomMusicModifier = this.m_hActiveRoomMusicModifiers[i];
					MusicHandler.MusicEvent musicEvent2;
					if (this.m_hMusicEventLookup.TryGetValue(roomMusicModifier.hRoomParent.GetRoomID(), out musicEvent2) && !musicEvent2.bStopped && !musicEvent2.bSilentPlay)
					{
						musicEvent2.fCurrentVolume = Mathf.Clamp01(musicEvent2.fCurrentVolume + roomMusicModifier.fAdditiveVolume);
						if (musicEvent2 != musicEvent)
						{
							musicEvent2.bKeepLowPass = true;
							musicEvent2.fTargetVolume = 0f;
							musicEvent2.fAdjustVolumeDuration = Mathf.Max(audioSettings.musicFadeOutNoTrack, Mathf.Epsilon);
						}
					}
				}
				if (hEnterRoom.GetRoomMusicModifiers((vTeleportPos != null) ? vTeleportPos.Value : FuzzyGameState.LoreleiState.l_vPosition, ref this.m_hActiveRoomMusicModifiers))
				{
					for (int j = 0; j < this.m_hActiveRoomMusicModifiers.Count; j++)
					{
						RoomParent.RoomMusicModifier roomMusicModifier2 = this.m_hActiveRoomMusicModifiers[j];
						MusicHandler.MusicEvent musicEvent3;
						if (this.m_hMusicEventLookup.TryGetValue(roomMusicModifier2.hRoomParent.GetRoomID(), out musicEvent3) && !musicEvent3.bStopped)
						{
							musicEvent3.fCurrentVolume -= roomMusicModifier2.fAdditiveVolume;
							musicEvent3.fCurrentVolume = Mathf.Clamp01(musicEvent3.fCurrentVolume);
						}
					}
				}
				if (musicEvent != null && !musicEvent.bSameTrackPending)
				{
					MusicHandler.MusicEvent musicEvent4 = ((this.m_nCurrentMusicEventIndex != -1) ? this.m_hMusicEvents[this.m_nCurrentMusicEventIndex] : null);
					if (musicEvent4 != null)
					{
						musicEvent4.bKeepLowPass = true;
					}
				}
				this.m_bHasRoomChangeModifiers = this.m_hActiveRoomMusicModifiers.Count > 0;
			}
			this.m_hCurrentRoom = hEnterRoom;
			this.m_fTimeSinceRoomChange = 0f;
			this.m_bMusicEventDirtyFlag = true;
		}
	}

	// Token: 0x06001280 RID: 4736 RVA: 0x0009D438 File Offset: 0x0009B638
	public void OnUpdate(float fDeltaTime, bool bInteractInProgress)
	{
		SGAudioSettings audioSettings = LevelConfig.Active.audioSettings;
		if (this.m_bMusicEventDirtyFlag)
		{
			MusicHandler.MusicEvent musicEvent = ((this.m_nCurrentMusicEventIndex != -1) ? this.m_hMusicEvents[this.m_nCurrentMusicEventIndex] : null);
			MusicHandler.MusicEvent musicEvent2;
			if (this.m_hCurrentRoom != null && this.m_hMusicEventLookup.TryGetValue(this.m_hCurrentRoom.GetRoomID(), out musicEvent2) && !musicEvent2.bStopped)
			{
				if (musicEvent != musicEvent2)
				{
					if (musicEvent != null)
					{
						musicEvent.fTargetVolume = 0f;
						musicEvent.fAdjustVolumeDuration = Mathf.Max(audioSettings.musicFadeOutTrackChange, Mathf.Epsilon);
					}
					musicEvent2.fTargetVolume = (musicEvent2.bSilentPlay ? 0f : this.m_hCurrentRoom.musicVolume);
					if (musicEvent2.hMainTrack.IsPlaying())
					{
						if (musicEvent2.bSameTrackPending)
						{
							musicEvent2.fAdjustVolumeDuration = audioSettings.musicFadeSameTrack;
						}
						else
						{
							musicEvent2.fAdjustVolumeDuration = ((musicEvent != null) ? audioSettings.musicFadeInTrackChange : audioSettings.musicFadeInNoTrack);
						}
					}
					else
					{
						musicEvent2.fCurrentVolume = 0f;
						musicEvent2.fAdjustVolumeDuration = (musicEvent2.bSameTrackPending ? audioSettings.musicFadeSameTrack : audioSettings.musicFadeInNewTrack);
						musicEvent2.hMainTrack.Play(true);
						musicEvent2.hSubTrack.Play(true);
					}
					musicEvent2.bSameTrackPending = false;
					musicEvent2.fAdjustVolumeDuration = Mathf.Max(musicEvent2.fAdjustVolumeDuration, Mathf.Epsilon);
					this.m_nCurrentMusicEventIndex = this.m_hMusicEvents.IndexOf(musicEvent2);
				}
				else
				{
					musicEvent.bSameTrackPending = false;
					musicEvent.fTargetVolume = (musicEvent.bSilentPlay ? 0f : this.m_hCurrentRoom.musicVolume);
					musicEvent.fAdjustVolumeDuration = Mathf.Max(audioSettings.musicFadeSameTrack, Mathf.Epsilon);
				}
			}
			else if (musicEvent != null)
			{
				musicEvent.fTargetVolume = 0f;
				musicEvent.fAdjustVolumeDuration = Mathf.Max(audioSettings.musicFadeOutNoTrack, Mathf.Epsilon);
				this.m_nCurrentMusicEventIndex = -1;
			}
			this.m_bMusicEventDirtyFlag = false;
		}
		else
		{
			this.m_fTimeSinceRoomChange += fDeltaTime;
		}
		for (int i = 0; i < this.m_hMusicEvents.Count; i++)
		{
			MusicHandler.MusicEvent musicEvent3 = this.m_hMusicEvents[i];
			musicEvent3.fTargetReverb = 1f;
			if (i == this.m_nCurrentMusicEventIndex)
			{
				musicEvent3.bKeepLowPass = false;
				musicEvent3.fTargetLowPass = this.m_hCurrentRoom.musicLowPass;
			}
			else if (!musicEvent3.bKeepLowPass)
			{
				musicEvent3.fTargetLowPass = 0f;
			}
			musicEvent3.fVolumeModifiers = 0f;
			if (musicEvent3.fAdjustVolumeDuration > 0.001f)
			{
				if (musicEvent3.fTargetVolume >= musicEvent3.fCurrentVolume)
				{
					musicEvent3.fCurrentVolume += fDeltaTime / musicEvent3.fAdjustVolumeDuration;
					if (musicEvent3.fCurrentVolume >= musicEvent3.fTargetVolume)
					{
						musicEvent3.fAdjustVolumeDuration = 0f;
						musicEvent3.fCurrentVolume = musicEvent3.fTargetVolume;
					}
				}
				else if (musicEvent3.fTargetVolume < musicEvent3.fCurrentVolume)
				{
					musicEvent3.fCurrentVolume -= fDeltaTime / musicEvent3.fAdjustVolumeDuration;
					if (musicEvent3.fCurrentVolume <= musicEvent3.fTargetVolume)
					{
						musicEvent3.fAdjustVolumeDuration = 0f;
						musicEvent3.fCurrentVolume = musicEvent3.fTargetVolume;
					}
				}
			}
			if (musicEvent3.fRequestedFadeDuration > 0.001f)
			{
				if (musicEvent3.fRequestedTargetFade >= musicEvent3.fRequestedCurrentFade)
				{
					musicEvent3.fRequestedCurrentFade += fDeltaTime / musicEvent3.fRequestedFadeDuration;
					if (musicEvent3.fRequestedCurrentFade >= musicEvent3.fRequestedTargetFade)
					{
						musicEvent3.fRequestedFadeDuration = 0f;
						musicEvent3.fRequestedCurrentFade = musicEvent3.fRequestedTargetFade;
					}
				}
				else if (musicEvent3.fRequestedTargetFade < musicEvent3.fRequestedCurrentFade)
				{
					musicEvent3.fRequestedCurrentFade -= fDeltaTime / musicEvent3.fRequestedFadeDuration;
					if (musicEvent3.fRequestedCurrentFade <= musicEvent3.fRequestedTargetFade)
					{
						if (musicEvent3.fRequestedCurrentFade <= 0f)
						{
							if (musicEvent3.bRewindPending)
							{
								musicEvent3.bRewindPending = false;
								musicEvent3.hMainTrack.Stop(true);
								musicEvent3.hSubTrack.Stop(true);
							}
							musicEvent3.fCurrentVolume = (musicEvent3.fTargetVolume = 0f);
						}
						musicEvent3.fRequestedFadeDuration = 0f;
						musicEvent3.fRequestedCurrentFade = musicEvent3.fRequestedTargetFade;
					}
				}
			}
			if (musicEvent3.hSubTrack.CanPlay())
			{
				musicEvent3.fSubTrackTargetVolume = ((i == this.m_nCurrentMusicEventIndex) ? 1f : 0f);
			}
		}
		if (this.m_hCurrentRoom != null && (this.m_bHasRoomChangeModifiers || this.m_hCurrentRoom.GetRoomMusicModifiers(FuzzyGameState.LoreleiState.l_vPosition, ref this.m_hActiveRoomMusicModifiers)))
		{
			if (!bInteractInProgress)
			{
				this.m_bHasRoomChangeModifiers = false;
			}
			MusicHandler.MusicEvent musicEvent4 = ((this.m_nCurrentMusicEventIndex != -1) ? this.m_hMusicEvents[this.m_nCurrentMusicEventIndex] : null);
			float num = ((musicEvent4 != null) ? musicEvent4.fSubTrackTargetVolume : 0f);
			float num2 = 0f;
			for (int j = 0; j < this.m_hActiveRoomMusicModifiers.Count; j++)
			{
				RoomParent.RoomMusicModifier roomMusicModifier = this.m_hActiveRoomMusicModifiers[j];
				MusicHandler.MusicEvent musicEvent5;
				if (this.m_hMusicEventLookup.TryGetValue(roomMusicModifier.hRoomParent.GetRoomID(), out musicEvent5))
				{
					if (!musicEvent5.bStopped)
					{
						if (!musicEvent5.bSilentPlay)
						{
							musicEvent5.fVolumeModifiers += roomMusicModifier.fAdditiveVolume;
						}
						if (musicEvent5.hSubTrack.CanPlay())
						{
							if (this.m_bForceMuteAll)
							{
								musicEvent5.fSubTrackCurrentVolume = (musicEvent5.fSubTrackTargetVolume = 0f);
							}
							else
							{
								musicEvent5.fSubTrackTargetVolume += roomMusicModifier.fSubTrackAdditiveVolume;
								musicEvent5.fSubTrackTargetVolume = Mathf.Clamp01(musicEvent5.fSubTrackTargetVolume);
							}
							if (musicEvent5 != musicEvent4)
							{
								num2 = Mathf.Max(num2, musicEvent5.fSubTrackTargetVolume);
							}
							else
							{
								num = musicEvent5.fSubTrackTargetVolume;
							}
						}
					}
					musicEvent5.fTargetReverb += roomMusicModifier.fAdditiveReverb;
					musicEvent5.fTargetReverb = Mathf.Clamp01(musicEvent5.fTargetReverb);
					if (!musicEvent5.bKeepLowPass)
					{
						musicEvent5.fTargetLowPass += roomMusicModifier.fAdditiveLowPass;
						musicEvent5.fTargetLowPass = Mathf.Clamp01(musicEvent5.fTargetLowPass);
					}
					else
					{
						musicEvent5.bKeepLowPass = false;
					}
				}
			}
			if (num2 > 0f && musicEvent4 != null && musicEvent4.hSubTrack.CanPlay())
			{
				musicEvent4.fSubTrackTargetVolume = Mathf.Clamp01(num - num2);
			}
		}
		int num3 = 0;
		int num4 = 0;
		for (int k = 0; k < this.m_hMusicEvents.Count; k++)
		{
			MusicHandler.MusicEvent musicEvent6 = this.m_hMusicEvents[k];
			SGHelpers.LinearAdjustOverTime(fDeltaTime, 1f, audioSettings.reverbAdjustTime, audioSettings.reverbAdjustTime, ref musicEvent6.fCurrentReverb, musicEvent6.fTargetReverb, 0.001f);
			SGHelpers.LinearAdjustOverTime(fDeltaTime, 1f, audioSettings.lowPassAdjustTime, audioSettings.lowPassAdjustTime, ref musicEvent6.fCurrentLowPass, musicEvent6.fTargetLowPass, 0.001f);
			if (this.m_bMusicEventSnapProperties)
			{
				musicEvent6.fCurrentReverb = musicEvent6.fTargetReverb;
				musicEvent6.fCurrentLowPass = musicEvent6.fTargetLowPass;
			}
			musicEvent6.hMainTrack.SetLowPass(musicEvent6.fCurrentLowPass);
			musicEvent6.hMainTrack.SetReverbMix(musicEvent6.fCurrentReverb);
			float num5 = Mathf.Clamp01(musicEvent6.fCurrentVolume + musicEvent6.fVolumeModifiers) * musicEvent6.fRequestedCurrentFade;
			if (!this.m_bForceMuteAll && num5 > 0f)
			{
				if (!musicEvent6.hMainTrack.IsPlaying())
				{
					musicEvent6.hMainTrack.Play(false);
				}
				else
				{
					musicEvent6.hMainTrack.SetVolume(num5);
				}
			}
			else if (!musicEvent6.hMainTrack.IsStopped())
			{
				musicEvent6.hMainTrack.Stop(false);
			}
			if (musicEvent6.hMainTrack.IsPlaying())
			{
				num4++;
			}
			if (musicEvent6.hSubTrack.CanPlay())
			{
				SGHelpers.LinearAdjustOverTime(fDeltaTime, 1f, audioSettings.subTrackChangeTime, audioSettings.subTrackChangeTime, ref musicEvent6.fSubTrackCurrentVolume, musicEvent6.fSubTrackTargetVolume, 0.001f);
				if (!this.m_bForceMuteAll && musicEvent6.fSubTrackCurrentVolume > 0f)
				{
					if (!musicEvent6.hSubTrack.IsPlaying())
					{
						musicEvent6.hSubTrack.Play(false);
					}
					else
					{
						musicEvent6.hSubTrack.SetVolume(musicEvent6.fSubTrackCurrentVolume);
					}
				}
				else if (!musicEvent6.hSubTrack.IsStopped())
				{
					musicEvent6.hSubTrack.Stop(false);
				}
				if (musicEvent6.hSubTrack.IsPlaying())
				{
					num3++;
				}
			}
		}
		this.m_bMusicEventSnapProperties = false;
	}

	// Token: 0x04001648 RID: 5704
	private static MusicHandler l_hInstance;

	// Token: 0x04001649 RID: 5705
	private RoomParent m_hCurrentRoom;

	// Token: 0x0400164A RID: 5706
	private bool m_bForceMuteAll;

	// Token: 0x0400164B RID: 5707
	private bool m_bHasRoomChangeModifiers;

	// Token: 0x0400164C RID: 5708
	private float m_fTimeSinceRoomChange = float.MaxValue;

	// Token: 0x0400164D RID: 5709
	private int m_nCurrentMusicEventIndex = -1;

	// Token: 0x0400164E RID: 5710
	private bool m_bMusicEventDirtyFlag;

	// Token: 0x0400164F RID: 5711
	private bool m_bMusicEventSnapProperties;

	// Token: 0x04001650 RID: 5712
	private bool m_bKeepInitialRoomEvent;

	// Token: 0x04001651 RID: 5713
	private MusicHandler.MusicEvent m_hInitialRoomEvent;

	// Token: 0x04001652 RID: 5714
	private List<MusicHandler.MusicEvent> m_hMusicEvents = new List<MusicHandler.MusicEvent>();

	// Token: 0x04001653 RID: 5715
	private Dictionary<int, MusicHandler.MusicEvent> m_hMusicEventLookup = new Dictionary<int, MusicHandler.MusicEvent>();

	// Token: 0x04001654 RID: 5716
	private SGPooledList<RoomParent.RoomMusicModifier> m_hActiveRoomMusicModifiers = new SGPooledList<RoomParent.RoomMusicModifier>(new SGObjectPool<RoomParent.RoomMusicModifier>(4, new SGObjectPool<RoomParent.RoomMusicModifier>.ResetFunction(RoomParent.RoomMusicModifier.Reset)));

	// Token: 0x02000413 RID: 1043
	public class MUSICEVENTSTATE
	{
		// Token: 0x040029DB RID: 10715
		public bool bStopped;

		// Token: 0x040029DC RID: 10716
		public bool bSilentPlay;

		// Token: 0x040029DD RID: 10717
		public bool bHasBeenPlayedOnPhonograph;
	}

	// Token: 0x02000414 RID: 1044
	public class MusicTrack
	{
		// Token: 0x06001F21 RID: 7969 RVA: 0x000F28A0 File Offset: 0x000F0AA0
		public void SetAudioPreset(AudioPreset hPreset, bool bIsSubTrack)
		{
			this.m_bIsSubTrack = bIsSubTrack;
			this.m_hScriptAudio.audioPreset = hPreset;
		}

		// Token: 0x06001F22 RID: 7970 RVA: 0x000F28B5 File Offset: 0x000F0AB5
		public string GetAudioPresetName()
		{
			if (!(this.m_hScriptAudio.audioPreset != null))
			{
				return null;
			}
			return this.m_hScriptAudio.audioPreset.name;
		}

		// Token: 0x06001F23 RID: 7971 RVA: 0x000F28DC File Offset: 0x000F0ADC
		public void SetVolume(float fVolume)
		{
			this.m_hScriptAudio.SetVolume(fVolume);
		}

		// Token: 0x06001F24 RID: 7972 RVA: 0x000F28EA File Offset: 0x000F0AEA
		public void SetLowPass(float fLowPass)
		{
			this.m_hScriptAudio.SetLowPass(fLowPass);
		}

		// Token: 0x06001F25 RID: 7973 RVA: 0x000F28F8 File Offset: 0x000F0AF8
		public void SetReverbMix(float fReverbMix)
		{
			this.m_hScriptAudio.SetReverbMix(fReverbMix);
		}

		// Token: 0x06001F26 RID: 7974 RVA: 0x000F2906 File Offset: 0x000F0B06
		public bool CanPlay()
		{
			return this.m_hScriptAudio.CanPlay();
		}

		// Token: 0x06001F27 RID: 7975 RVA: 0x000F2913 File Offset: 0x000F0B13
		public bool IsStopped()
		{
			return this.m_nTrackState == MusicHandler.MusicTrack.State.Stopped;
		}

		// Token: 0x06001F28 RID: 7976 RVA: 0x000F291E File Offset: 0x000F0B1E
		public bool IsPlaying()
		{
			return this.m_nTrackState == MusicHandler.MusicTrack.State.Playing;
		}

		// Token: 0x06001F29 RID: 7977 RVA: 0x000F292C File Offset: 0x000F0B2C
		public void Stop(bool bRewind = false)
		{
			if (bRewind || this.m_nTrackState == MusicHandler.MusicTrack.State.AwaitStop)
			{
				if (bRewind)
				{
					this.m_fTimeStamp = -1f;
				}
				this.m_nTrackState = MusicHandler.MusicTrack.State.Stopped;
				if (this.m_hScriptAudio.HasDedicatedInstance())
				{
					this.m_hScriptAudio.Stop(true, 0f, true);
				}
				float dsptime = SGGameAudio.DSPTIME;
				float fTimeStamp = this.m_fTimeStamp;
				return;
			}
			this.m_hScriptAudio.SetVolume(0f);
			this.m_nTrackState = MusicHandler.MusicTrack.State.AwaitStop;
		}

		// Token: 0x06001F2A RID: 7978 RVA: 0x000F29A0 File Offset: 0x000F0BA0
		public void Play(bool bSilent = false)
		{
			if (this.m_nTrackState < MusicHandler.MusicTrack.State.Playing && this.m_hScriptAudio.CanPlay())
			{
				if (this.m_fTimeStamp < 0f)
				{
					this.m_fTimeStamp = SGGameAudio.DSPTIME;
				}
				if (!bSilent)
				{
					float num = SGGameAudio.DSPTIME - this.m_fTimeStamp;
					this.m_hScriptAudio.PrepareDedicated(true, this.m_bIsSubTrack ? SGGameAudio.CHANNEL.ID.SubTrack : SGGameAudio.CHANNEL.ID.Music, true);
					this.m_hScriptAudio.PlayDedicated(0f, num);
					this.m_hScriptAudio.SetVolume(0f);
					this.m_nTrackState = MusicHandler.MusicTrack.State.Playing;
				}
			}
		}

		// Token: 0x06001F2B RID: 7979 RVA: 0x000F2A2C File Offset: 0x000F0C2C
		public void SynchronizePlayback(float fSynchronizeTimeStamp)
		{
			this.m_fTimeStamp = fSynchronizeTimeStamp;
			if (this.m_nTrackState == MusicHandler.MusicTrack.State.Playing)
			{
				if (this.m_hScriptAudio.HasDedicatedInstance())
				{
					this.m_hScriptAudio.Stop(true, 0f, true);
				}
				float num = SGGameAudio.DSPTIME - this.m_fTimeStamp;
				this.m_hScriptAudio.PrepareDedicated(true, this.m_bIsSubTrack ? SGGameAudio.CHANNEL.ID.SubTrack : SGGameAudio.CHANNEL.ID.Music, true);
				this.m_hScriptAudio.PlayDedicated(0f, num);
				this.m_hScriptAudio.SetVolume(0f);
			}
		}

		// Token: 0x040029DE RID: 10718
		private float m_fTimeStamp = -1f;

		// Token: 0x040029DF RID: 10719
		private MusicHandler.MusicTrack.State m_nTrackState;

		// Token: 0x040029E0 RID: 10720
		private bool m_bIsSubTrack;

		// Token: 0x040029E1 RID: 10721
		private SGScriptAudio m_hScriptAudio = new SGScriptAudio();

		// Token: 0x0200052B RID: 1323
		public enum State
		{
			// Token: 0x04002FE0 RID: 12256
			Stopped,
			// Token: 0x04002FE1 RID: 12257
			AwaitStop,
			// Token: 0x04002FE2 RID: 12258
			Playing
		}
	}

	// Token: 0x02000415 RID: 1045
	public class MusicEvent
	{
		// Token: 0x040029E2 RID: 10722
		public bool bStopped;

		// Token: 0x040029E3 RID: 10723
		public bool bSilentPlay;

		// Token: 0x040029E4 RID: 10724
		public bool bRewindPending;

		// Token: 0x040029E5 RID: 10725
		public bool bSameTrackPending;

		// Token: 0x040029E6 RID: 10726
		public float fTargetVolume;

		// Token: 0x040029E7 RID: 10727
		public float fCurrentVolume;

		// Token: 0x040029E8 RID: 10728
		public float fVolumeModifiers;

		// Token: 0x040029E9 RID: 10729
		public float fAdjustVolumeDuration;

		// Token: 0x040029EA RID: 10730
		public float fRequestedTargetFade;

		// Token: 0x040029EB RID: 10731
		public float fRequestedCurrentFade;

		// Token: 0x040029EC RID: 10732
		public float fRequestedFadeDuration;

		// Token: 0x040029ED RID: 10733
		public float fTargetReverb = 1f;

		// Token: 0x040029EE RID: 10734
		public float fCurrentReverb = 1f;

		// Token: 0x040029EF RID: 10735
		public bool bKeepLowPass;

		// Token: 0x040029F0 RID: 10736
		public float fTargetLowPass;

		// Token: 0x040029F1 RID: 10737
		public float fCurrentLowPass;

		// Token: 0x040029F2 RID: 10738
		public float fSubTrackTargetVolume;

		// Token: 0x040029F3 RID: 10739
		public float fSubTrackCurrentVolume;

		// Token: 0x040029F4 RID: 10740
		public MusicPreset hMusicPreset;

		// Token: 0x040029F5 RID: 10741
		public MusicHandler.MusicTrack hMainTrack = new MusicHandler.MusicTrack();

		// Token: 0x040029F6 RID: 10742
		public MusicHandler.MusicTrack hSubTrack = new MusicHandler.MusicTrack();

		// Token: 0x040029F7 RID: 10743
		public Phonograph hPhonograph;

		// Token: 0x040029F8 RID: 10744
		public bool bHasBeenPlayedOnPhonograph;
	}
}
