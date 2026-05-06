using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000C5 RID: 197
public class CarRadioLogic : MonoBehaviour
{
	// Token: 0x0600095E RID: 2398 RVA: 0x0004154C File Offset: 0x0003F74C
	public void Init()
	{
		Interact component = base.GetComponent<Interact>();
		Interact.DIALOG dialog;
		if (component != null && component.HasDialog("Radio", out dialog))
		{
			this.m_hRadioDialog = dialog;
			Interact interact = component;
			interact.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(interact.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBegin));
			Interact interact2 = component;
			interact2.OnInteractDialogShowCallback = (Interact.InteractDialogShow)Delegate.Combine(interact2.OnInteractDialogShowCallback, new Interact.InteractDialogShow(this.OnInteractDialogShow));
			Interact interact3 = component;
			interact3.OnInteractDialogHideCallback = (Interact.InteractDialogHide)Delegate.Combine(interact3.OnInteractDialogHideCallback, new Interact.InteractDialogHide(this.OnInteractDialogHide));
			List<string> list = new List<string>();
			for (int i = 0; i < this.config.musicTracks.Count; i++)
			{
				if (this.config.musicTracks[i] != null)
				{
					CarRadioLogic.LibraryTrack libraryTrack = new CarRadioLogic.LibraryTrack();
					libraryTrack.hAudioPreset = this.config.musicTracks[i];
					string text = libraryTrack.hAudioPreset.name.Substring(0, libraryTrack.hAudioPreset.name.Length - 3);
					libraryTrack.nGameIdentifier = list.IndexOf(text);
					if (libraryTrack.nGameIdentifier == -1)
					{
						libraryTrack.nGameIdentifier = list.Count;
						list.Add(text);
					}
					this.m_hMusicLibrary.Add(libraryTrack);
				}
			}
			this.m_hNoiseTrack.audioPreset = this.config.noiseTrack;
			this.m_hRandomDisturbance.audioPreset = this.config.randomDisturbanceTrack;
			this.m_hRandomTransitionNoise.audioPreset = this.config.transitionRandomNoiseTrack;
		}
	}

	// Token: 0x0600095F RID: 2399 RVA: 0x000416F4 File Offset: 0x0003F8F4
	public void OnReset()
	{
		this.m_bIsPlaying = false;
		this.m_fNoiseVolume = 0f;
		this.m_fNoiseDuration = 0f;
		this.m_nNoiseState = CarRadioLogic.TrackState.StoppedOrSilent;
		this.m_hNoiseTrack.Stop(true, 0.1f, false);
		this.m_fMusicVolume = 0f;
		this.m_fMusicFadeOutBeginTime = 0f;
		this.m_nMusicState = CarRadioLogic.TrackState.StoppedOrSilent;
		this.m_hMusicTrack.Stop(true, 0.1f, false);
		this.m_hMusicTrack.audioPreset = null;
		this.m_nRandomTransitionNoiseIndex = -1;
		this.m_fTimeSinceRandomTransitionNoise = float.MaxValue;
		this.m_fRandomTransitionNoiseDuration = 0f;
		this.m_hRandomTransitionNoise.Stop(true, 0.1f, false);
		this.m_nRandomDisturbanceIndex = -1;
		this.m_fRandomDisturbanceDelay = 0f;
		this.m_fRandomDisturbanceTimer = 0f;
		this.m_fRandomDisturbanceDuration = 0f;
		this.m_hRandomDisturbance.Stop(true, 0.1f, false);
	}

	// Token: 0x06000960 RID: 2400 RVA: 0x000417DB File Offset: 0x0003F9DB
	private void OnInteractBegin(Interact hInteract)
	{
		this.m_nLastTrackIndex = -1;
		this.m_hMusicLibrary.Shuffle<CarRadioLogic.LibraryTrack>();
	}

	// Token: 0x06000961 RID: 2401 RVA: 0x000417F0 File Offset: 0x0003F9F0
	private void OnInteractDialogShow(Interact hInteract, Interact.DIALOG hActiveDialog)
	{
		if (hActiveDialog == this.m_hRadioDialog && this.m_hMusicLibrary.Count > 1)
		{
			this.m_bIsPlaying = true;
			this.m_fNoiseVolume = 1f;
			this.m_fNoiseDuration = this.config.noiseInitialDuration;
			this.m_nNoiseState = CarRadioLogic.TrackState.Playing;
			this.m_hNoiseTrack.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.InteractUI, false);
			this.m_hNoiseTrack.PlayDedicated(0.1f, 0f);
			this.m_hRandomTransitionNoise.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.InteractUI, false);
			this.m_hRandomTransitionNoise.PlayDedicated(0f, 0f);
			this.m_hRandomTransitionNoise.SetVolume(0f);
			this.m_fRandomDisturbanceDelay = this.config.timeBetweenRandomDisturbance.GetRandom();
			this.m_hRandomDisturbance.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.InteractUI, false);
			this.m_hRandomDisturbance.PlayDedicated(0f, 0f);
			this.m_hRandomDisturbance.SetVolume(0f);
		}
	}

	// Token: 0x06000962 RID: 2402 RVA: 0x000418E3 File Offset: 0x0003FAE3
	private void OnInteractDialogHide(Interact hInteract, Interact.DIALOG hActiveDialog)
	{
		if (hActiveDialog == this.m_hRadioDialog)
		{
			this.OnReset();
		}
	}

	// Token: 0x06000963 RID: 2403 RVA: 0x000418F4 File Offset: 0x0003FAF4
	public void OnUpdate(float fDeltaTime)
	{
		if (!this.m_bIsPlaying)
		{
			return;
		}
		switch (this.m_nNoiseState)
		{
		case CarRadioLogic.TrackState.FadeIn:
			this.m_fNoiseVolume += fDeltaTime / Mathf.Max(Mathf.Epsilon, this.config.noiseFadeInDuration);
			if (this.m_fNoiseVolume > 1f)
			{
				this.m_fNoiseVolume = 1f;
				this.m_fNoiseDuration = this.config.noiseRandomDuration.GetRandom();
				this.m_nNoiseState = CarRadioLogic.TrackState.Playing;
				if (this.m_nRandomTransitionNoiseIndex == -1 && this.config.transitionRandomNoiseEvents.Count > 0)
				{
					this.m_fTimeSinceRandomTransitionNoise = 0f;
					this.m_nRandomTransitionNoiseIndex = global::UnityEngine.Random.Range(0, this.config.transitionRandomNoiseEvents.Count);
					this.m_fRandomTransitionNoiseDuration = this.config.transitionRandomNoiseEvents[this.m_nRandomTransitionNoiseIndex].eventDuration.GetRandom();
				}
			}
			this.m_hNoiseTrack.SetVolume(this.config.noiseFadeInCurve.Evaluate(this.m_fNoiseVolume));
			break;
		case CarRadioLogic.TrackState.FadeOut:
			this.m_fNoiseVolume -= fDeltaTime / Mathf.Max(Mathf.Epsilon, this.config.noiseFadeOutDuration);
			if (this.m_fNoiseVolume < 0f)
			{
				this.m_fNoiseVolume = 0f;
				this.m_nNoiseState = CarRadioLogic.TrackState.StoppedOrSilent;
			}
			this.m_hNoiseTrack.SetVolume(this.config.noiseFadeOutCurve.Evaluate(1f - this.m_fNoiseVolume));
			break;
		case CarRadioLogic.TrackState.Playing:
			this.m_fNoiseDuration -= fDeltaTime;
			if (this.m_fNoiseDuration < 0f)
			{
				this.m_nNoiseState = CarRadioLogic.TrackState.FadeOut;
				if (this.m_hMusicTrack.HasDedicatedInstance())
				{
					this.m_hMusicTrack.Stop(true, 0f, true);
				}
				this.m_fMusicVolume = 0f;
				this.m_nMusicState = CarRadioLogic.TrackState.FadeIn;
				if (this.m_nLastTrackIndex != -1)
				{
					int num = (this.m_nLastTrackIndex + 1) % this.m_hMusicLibrary.Count;
					if (num == 0)
					{
						this.m_hMusicLibrary.Shuffle<CarRadioLogic.LibraryTrack>();
					}
					while (this.m_hMusicLibrary[this.m_nLastTrackIndex].nGameIdentifier == this.m_hMusicLibrary[num].nGameIdentifier)
					{
						num = (num + 1) % this.m_hMusicLibrary.Count;
					}
					this.m_nLastTrackIndex = num;
				}
				else
				{
					this.m_nLastTrackIndex = 0;
				}
				this.m_hMusicTrack.audioPreset = this.m_hMusicLibrary[this.m_nLastTrackIndex].hAudioPreset;
				float num2 = Mathf.Max(0f, Mathf.Min(this.config.musicRandomStartOffset.GetRandom(), this.m_hMusicTrack.audioPreset.GetTotalLength() - global::UnityEngine.Random.Range(8f, 12f) - this.config.musicFadeInDuration - this.config.musicFadeOutDuration));
				this.m_hMusicTrack.PrepareDedicated(false, SGGameAudio.CHANNEL.ID.InteractUI, false);
				this.m_hMusicTrack.PlayDedicated(0f, num2);
				this.m_hMusicTrack.SetVolume(this.m_fMusicVolume);
				float num3 = Mathf.Max(this.config.musicRandomEndOffset.GetRandom(), this.config.musicFadeOutDuration);
				this.m_fMusicFadeOutBeginTime = this.m_hMusicTrack.audioPreset.GetTotalLength() - num3;
			}
			break;
		}
		switch (this.m_nMusicState)
		{
		case CarRadioLogic.TrackState.StoppedOrSilent:
			if (this.m_hMusicTrack.HasDedicatedInstance())
			{
				this.m_hMusicTrack.Stop(true, 0f, true);
			}
			break;
		case CarRadioLogic.TrackState.FadeIn:
			this.m_fMusicVolume += fDeltaTime / Mathf.Max(Mathf.Epsilon, this.config.musicFadeInDuration);
			if (this.m_fMusicVolume > 1f)
			{
				this.m_fMusicVolume = 1f;
				this.m_nMusicState = CarRadioLogic.TrackState.Playing;
			}
			break;
		case CarRadioLogic.TrackState.FadeOut:
			this.m_fMusicVolume -= fDeltaTime / Mathf.Max(Mathf.Epsilon, this.config.musicFadeOutDuration);
			if (this.m_fMusicVolume < 0f)
			{
				this.m_fMusicVolume = 0f;
				this.m_nMusicState = CarRadioLogic.TrackState.StoppedOrSilent;
			}
			break;
		case CarRadioLogic.TrackState.Playing:
			if (!this.m_hMusicTrack.IsPlaying() || SGFW.GameInput.GetButton(this.m_sDirectionalInputLeft) || SGFW.GameInput.GetButton(this.m_sDirectionalInputRight) || this.m_hMusicTrack.GetCurrentTime() > this.m_fMusicFadeOutBeginTime)
			{
				CarRadioLogic.TrackState nNoiseState = this.m_nNoiseState;
				if (nNoiseState == CarRadioLogic.TrackState.StoppedOrSilent || nNoiseState == CarRadioLogic.TrackState.FadeOut)
				{
					this.m_nNoiseState = CarRadioLogic.TrackState.FadeIn;
				}
				if (this.m_hMusicTrack.IsPlaying())
				{
					this.m_nMusicState = CarRadioLogic.TrackState.FadeOut;
				}
				else
				{
					this.m_nMusicState = CarRadioLogic.TrackState.StoppedOrSilent;
				}
			}
			break;
		}
		float num4 = 0f;
		if (this.m_nRandomTransitionNoiseIndex != -1)
		{
			this.m_fTimeSinceRandomTransitionNoise += fDeltaTime;
			if (this.m_fTimeSinceRandomTransitionNoise > this.m_fRandomTransitionNoiseDuration)
			{
				this.m_nRandomTransitionNoiseIndex = -1;
				this.m_hRandomTransitionNoise.SetVolume(0f);
			}
			else
			{
				float num5 = Mathf.Clamp01(this.m_fTimeSinceRandomTransitionNoise / Mathf.Max(Mathf.Epsilon, this.m_fRandomTransitionNoiseDuration));
				float num6 = this.config.transitionRandomNoiseEvents[this.m_nRandomTransitionNoiseIndex].eventVolume.Evaluate(num5);
				this.m_hRandomTransitionNoise.SetVolume(num6);
				num4 = Mathf.Max(num4, num6);
			}
		}
		if (this.m_nRandomDisturbanceIndex != -1)
		{
			this.m_fRandomDisturbanceTimer += fDeltaTime;
			if (this.m_fRandomDisturbanceTimer > this.m_fRandomDisturbanceDuration)
			{
				this.m_nRandomDisturbanceIndex = -1;
				this.m_hRandomDisturbance.SetVolume(0f);
				this.m_fRandomDisturbanceDelay = this.config.timeBetweenRandomDisturbance.GetRandom();
			}
			else
			{
				float num7 = Mathf.Clamp01(this.m_fRandomDisturbanceTimer / Mathf.Max(Mathf.Epsilon, this.m_fRandomDisturbanceDuration));
				float num8 = this.config.randomDisturbanceEvents[this.m_nRandomDisturbanceIndex].eventVolume.Evaluate(num7);
				this.m_hRandomDisturbance.SetVolume(num8);
				num4 = Mathf.Max(num4, num8);
			}
		}
		else if (this.config.randomDisturbanceEvents.Count > 0)
		{
			this.m_fRandomDisturbanceDelay -= fDeltaTime;
			if (this.m_fRandomDisturbanceDelay < 0f)
			{
				this.m_fRandomDisturbanceTimer = 0f;
				this.m_nRandomDisturbanceIndex = global::UnityEngine.Random.Range(0, this.config.randomDisturbanceEvents.Count);
				this.m_fRandomDisturbanceDuration = this.config.randomDisturbanceEvents[this.m_nRandomDisturbanceIndex].eventDuration.GetRandom();
			}
		}
		switch (this.m_nMusicState)
		{
		case CarRadioLogic.TrackState.FadeIn:
			this.m_hMusicTrack.SetVolume(Mathf.Clamp01(this.config.musicFadeInCurve.Evaluate(this.m_fMusicVolume) - num4));
			return;
		case CarRadioLogic.TrackState.FadeOut:
			this.m_hMusicTrack.SetVolume(Mathf.Clamp01(this.config.musicFadeOutCurve.Evaluate(1f - this.m_fMusicVolume) - num4));
			return;
		case CarRadioLogic.TrackState.Playing:
			this.m_hMusicTrack.SetVolume(Mathf.Clamp01(1f - num4));
			return;
		default:
			return;
		}
	}

	// Token: 0x04000A28 RID: 2600
	[Space(10f)]
	[InlineEditableScriptableObject]
	public CarRadioConfig config;

	// Token: 0x04000A29 RID: 2601
	private bool m_bIsPlaying;

	// Token: 0x04000A2A RID: 2602
	private int m_nLastTrackIndex = -1;

	// Token: 0x04000A2B RID: 2603
	private float m_fNoiseVolume;

	// Token: 0x04000A2C RID: 2604
	private float m_fNoiseDuration;

	// Token: 0x04000A2D RID: 2605
	private CarRadioLogic.TrackState m_nNoiseState;

	// Token: 0x04000A2E RID: 2606
	private float m_fMusicVolume;

	// Token: 0x04000A2F RID: 2607
	private float m_fMusicFadeOutBeginTime;

	// Token: 0x04000A30 RID: 2608
	private CarRadioLogic.TrackState m_nMusicState;

	// Token: 0x04000A31 RID: 2609
	private SGScriptAudio m_hNoiseTrack = new SGScriptAudio();

	// Token: 0x04000A32 RID: 2610
	private SGScriptAudio m_hMusicTrack = new SGScriptAudio();

	// Token: 0x04000A33 RID: 2611
	private List<CarRadioLogic.LibraryTrack> m_hMusicLibrary = new List<CarRadioLogic.LibraryTrack>();

	// Token: 0x04000A34 RID: 2612
	private int m_nRandomTransitionNoiseIndex = -1;

	// Token: 0x04000A35 RID: 2613
	private float m_fTimeSinceRandomTransitionNoise = float.MaxValue;

	// Token: 0x04000A36 RID: 2614
	private float m_fRandomTransitionNoiseDuration;

	// Token: 0x04000A37 RID: 2615
	private SGScriptAudio m_hRandomTransitionNoise = new SGScriptAudio();

	// Token: 0x04000A38 RID: 2616
	private int m_nRandomDisturbanceIndex = -1;

	// Token: 0x04000A39 RID: 2617
	private float m_fRandomDisturbanceDelay;

	// Token: 0x04000A3A RID: 2618
	private float m_fRandomDisturbanceTimer;

	// Token: 0x04000A3B RID: 2619
	private float m_fRandomDisturbanceDuration;

	// Token: 0x04000A3C RID: 2620
	private SGScriptAudio m_hRandomDisturbance = new SGScriptAudio();

	// Token: 0x04000A3D RID: 2621
	private string m_sDirectionalInputLeft = "Dialog_Left";

	// Token: 0x04000A3E RID: 2622
	private string m_sDirectionalInputRight = "Dialog_Right";

	// Token: 0x04000A3F RID: 2623
	private Interact.DIALOG m_hRadioDialog;

	// Token: 0x020002CB RID: 715
	private enum TrackState
	{
		// Token: 0x04002415 RID: 9237
		StoppedOrSilent,
		// Token: 0x04002416 RID: 9238
		FadeIn,
		// Token: 0x04002417 RID: 9239
		FadeOut,
		// Token: 0x04002418 RID: 9240
		Playing
	}

	// Token: 0x020002CC RID: 716
	private class LibraryTrack
	{
		// Token: 0x04002419 RID: 9241
		public int nGameIdentifier = -1;

		// Token: 0x0400241A RID: 9242
		public AudioPreset hAudioPreset;
	}
}
