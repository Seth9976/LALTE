using System;
using UnityEngine;

// Token: 0x020000C0 RID: 192
public class AdventureGameGasStationLogic : AdventureGameCustomLogic
{
	// Token: 0x060008F5 RID: 2293 RVA: 0x0003E1B2 File Offset: 0x0003C3B2
	public override void OnActiveSceneSet(AdventureGameScene hActiveScene)
	{
		base.OnActiveSceneSet(hActiveScene);
		if (hActiveScene == this.payPhoneScene)
		{
			this.GotoRotaryAnimationState(AdventureGameGasStationLogic.RotaryAnimationState.None);
		}
	}

	// Token: 0x060008F6 RID: 2294 RVA: 0x0003E1D0 File Offset: 0x0003C3D0
	private int GetRotaryAnimationFrameRate()
	{
		if (this.rotaryAnimationFramerateOverride > 0)
		{
			return this.rotaryAnimationFramerateOverride;
		}
		return this.m_hAdventureGameLogic.config.animationFrameRate;
	}

	// Token: 0x060008F7 RID: 2295 RVA: 0x0003E1F4 File Offset: 0x0003C3F4
	public override void OnInspectTextShow(int nMultipleDescriptionTextIndex, AdventureGameHotSpot hHotSpot, AdventureGameHotSpot.State hHotSpotState)
	{
		if (hHotSpot == this.correctPhoneNumberHotspot && nMultipleDescriptionTextIndex == 1)
		{
			SGScriptAudio.PlayOnce(this.magicianHangup, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
		}
	}

	// Token: 0x060008F8 RID: 2296 RVA: 0x0003E240 File Offset: 0x0003C440
	public void OnSessionStart(PhoneBoothLogic hPhoneBoothLogic)
	{
		this.m_sPhoneNumber = "123456";
		this.m_sFormattedPhoneNumber = "12 34 56";
		this.m_hPhoneBoothLogic = hPhoneBoothLogic;
		if (this.m_hPhoneBoothLogic != null)
		{
			this.m_sPhoneNumber = this.m_hPhoneBoothLogic.GenerateUniqueSolutionNumber(out this.m_sFormattedPhoneNumber);
			this.m_hPhoneBoothLogic.SetLorenzoInPastNumber(this.m_sPhoneNumber);
		}
	}

	// Token: 0x060008F9 RID: 2297 RVA: 0x0003E2A0 File Offset: 0x0003C4A0
	private int GetPhoneDigitFromHotspot(AdventureGameHotSpot hHotSpot)
	{
		int i = 0;
		int num = this.phoneDigits.Length;
		while (i < num)
		{
			if (this.phoneDigits[i] == hHotSpot)
			{
				return i;
			}
			i++;
		}
		return -1;
	}

	// Token: 0x060008FA RID: 2298 RVA: 0x0003E2D8 File Offset: 0x0003C4D8
	private void GotoRotaryAnimationState(AdventureGameGasStationLogic.RotaryAnimationState nState)
	{
		if (nState == AdventureGameGasStationLogic.RotaryAnimationState.Done)
		{
			nState = AdventureGameGasStationLogic.RotaryAnimationState.None;
			AdventureGameHotSpot adventureGameHotSpot = this.CheckPhoneCode();
			if (adventureGameHotSpot != null)
			{
				this.m_hAdventureGameLogic.GotoInspectHotSpot(adventureGameHotSpot, adventureGameHotSpot.defaultState);
			}
		}
		this.m_nAnimationState = nState;
		AdventureGameGasStationLogic.RotaryAnimationState nAnimationState = this.m_nAnimationState;
		if (nAnimationState == AdventureGameGasStationLogic.RotaryAnimationState.None)
		{
			this.m_nRotaryFrame = 0;
			this.m_hAdventureGameLogic.SetCondition(this.phoneAnimatingCondition, false);
			return;
		}
		if (nAnimationState != AdventureGameGasStationLogic.RotaryAnimationState.Animating)
		{
			return;
		}
		this.m_nRotaryFrame = 1;
		this.m_fRotaryAnimationTime = (float)this.m_nRotaryFrame / (float)this.GetRotaryAnimationFrameRate();
		this.m_hAdventureGameLogic.SetCondition(this.phoneAnimatingCondition, true);
	}

	// Token: 0x060008FB RID: 2299 RVA: 0x0003E36C File Offset: 0x0003C56C
	private AdventureGameHotSpot CheckPhoneCode()
	{
		if (this.m_sDialedPhoneNumber == "1963")
		{
			return this.callingRenzo;
		}
		if (this.m_sPhoneNumber == this.m_sDialedPhoneNumber)
		{
			return this.correctPhoneNumberHotspot;
		}
		if (this.m_hPhoneBoothLogic != null && this.m_hPhoneBoothLogic.IsValidNumberInThePast(this.m_sDialedPhoneNumber))
		{
			return this.callingNoAnswer;
		}
		return null;
	}

	// Token: 0x060008FC RID: 2300 RVA: 0x0003E3D5 File Offset: 0x0003C5D5
	public override void OnReset()
	{
		this.m_sDialedPhoneNumber = string.Empty;
		this.m_fRotaryAnimationTime = 0f;
		this.m_nAnimationState = AdventureGameGasStationLogic.RotaryAnimationState.None;
	}

	// Token: 0x060008FD RID: 2301 RVA: 0x0003E3F4 File Offset: 0x0003C5F4
	public override float GetBackgroundLoopVolumeScaler()
	{
		return this.m_fBackgroundLoopVolumeScaler;
	}

	// Token: 0x060008FE RID: 2302 RVA: 0x0003E3FC File Offset: 0x0003C5FC
	public override void OnUpdate(float fDeltaTime, bool bNoInput)
	{
		bool flag = false;
		AdventureGameHotSpot adventureGameHotSpot;
		AdventureGameHotSpot.State state;
		if (this.m_hAdventureGameLogic.GetInspectHotSpotState(out adventureGameHotSpot, out state))
		{
			flag = adventureGameHotSpot == this.correctPhoneNumberHotspot;
		}
		if (flag)
		{
			this.m_fBackgroundLoopVolumeScaler -= fDeltaTime * 10f;
		}
		else
		{
			this.m_fBackgroundLoopVolumeScaler += fDeltaTime * 10f;
		}
		this.m_fBackgroundLoopVolumeScaler = Mathf.Clamp01(this.m_fBackgroundLoopVolumeScaler);
		SGTextProcessing.SetStringParamValue(0, this.m_sFormattedPhoneNumber);
		if (this.m_hActiveScene == this.payPhoneScene)
		{
			AdventureGameGasStationLogic.RotaryAnimationState nAnimationState = this.m_nAnimationState;
			if (nAnimationState != AdventureGameGasStationLogic.RotaryAnimationState.None && nAnimationState == AdventureGameGasStationLogic.RotaryAnimationState.Animating)
			{
				this.m_fRotaryAnimationTime += fDeltaTime;
				this.m_nRotaryFrame = Mathf.FloorToInt(this.m_fRotaryAnimationTime * (float)this.GetRotaryAnimationFrameRate());
				if (this.m_nRotaryFrame >= this.rotaryFrames.Length)
				{
					this.GotoRotaryAnimationState(AdventureGameGasStationLogic.RotaryAnimationState.Done);
				}
			}
		}
	}

	// Token: 0x060008FF RID: 2303 RVA: 0x0003E4D2 File Offset: 0x0003C6D2
	public override void OnScenarioShow()
	{
		this.m_fBackgroundLoopVolumeScaler = 1f;
	}

	// Token: 0x06000900 RID: 2304 RVA: 0x0003E4DF File Offset: 0x0003C6DF
	public override void QueueRenderItems(UIElement_AdventureGame hUIElement)
	{
		if (this.m_hAdventureGameLogic.ShowSceneGraphics() && this.m_hActiveScene == this.payPhoneScene)
		{
			hUIElement.QueueRenderTextureAtHotSpot(this.rotaryDialHotSpot, this.rotaryFrames[this.m_nRotaryFrame], 1, AdventureGameRenderMode.None);
		}
	}

	// Token: 0x06000901 RID: 2305 RVA: 0x0003E520 File Offset: 0x0003C720
	public override void OnHotspotEventCallback(AdventureGameHotSpot hHotSpot, AdventureGameHotSpot.State hActiveState, ref bool bNeedsReprocess)
	{
		int phoneDigitFromHotspot = this.GetPhoneDigitFromHotspot(hHotSpot);
		if (phoneDigitFromHotspot != -1)
		{
			if (!this.m_hAdventureGameLogic.IsConditionSet(this.coinInPhoneCondition))
			{
				this.m_hAdventureGameLogic.GotoInspectHotSpot(this.noCoinHotSpot, this.noCoinHotSpot.defaultState);
				bNeedsReprocess = true;
				return;
			}
			this.m_sDialedPhoneNumber += ((char)(48 + phoneDigitFromHotspot)).ToString();
			this.GotoRotaryAnimationState(AdventureGameGasStationLogic.RotaryAnimationState.Animating);
		}
		if (hHotSpot == this.coinSlotHotSpot)
		{
			this.m_sDialedPhoneNumber = string.Empty;
		}
		if (hHotSpot == this.phoneNumberClue && this.m_hPhoneBoothLogic != null)
		{
			this.m_hPhoneBoothLogic.SetLorenzoInPastCanBeCalled(true);
		}
	}

	// Token: 0x040009B9 RID: 2489
	public AdventureGameScene payPhoneScene;

	// Token: 0x040009BA RID: 2490
	public AdventureGameHotSpot[] phoneDigits = new AdventureGameHotSpot[10];

	// Token: 0x040009BB RID: 2491
	public AdventureGameHotSpot correctPhoneNumberHotspot;

	// Token: 0x040009BC RID: 2492
	public AdventureGameHotSpot noCoinHotSpot;

	// Token: 0x040009BD RID: 2493
	public AdventureGameHotSpot coinSlotHotSpot;

	// Token: 0x040009BE RID: 2494
	public AdventureGameCondition coinInPhoneCondition;

	// Token: 0x040009BF RID: 2495
	public AdventureGameHotSpot callingRenzo;

	// Token: 0x040009C0 RID: 2496
	public AdventureGameHotSpot callingNoAnswer;

	// Token: 0x040009C1 RID: 2497
	public AdventureGameHotSpot phoneNumberClue;

	// Token: 0x040009C2 RID: 2498
	public AudioPreset magicianHangup;

	// Token: 0x040009C3 RID: 2499
	public AdventureGameHotSpot rotaryDialHotSpot;

	// Token: 0x040009C4 RID: 2500
	public AdventureGameCondition phoneAnimatingCondition;

	// Token: 0x040009C5 RID: 2501
	public Texture2D[] rotaryFrames = new Texture2D[4];

	// Token: 0x040009C6 RID: 2502
	public int rotaryAnimationFramerateOverride;

	// Token: 0x040009C7 RID: 2503
	private string m_sPhoneNumber = "123456";

	// Token: 0x040009C8 RID: 2504
	private string m_sFormattedPhoneNumber = "12 34 56";

	// Token: 0x040009C9 RID: 2505
	private string m_sDialedPhoneNumber = string.Empty;

	// Token: 0x040009CA RID: 2506
	private AdventureGameGasStationLogic.RotaryAnimationState m_nAnimationState = AdventureGameGasStationLogic.RotaryAnimationState.Animating;

	// Token: 0x040009CB RID: 2507
	private float m_fRotaryAnimationTime;

	// Token: 0x040009CC RID: 2508
	private int m_nRotaryFrame;

	// Token: 0x040009CD RID: 2509
	private float m_fBackgroundLoopVolumeScaler = 1f;

	// Token: 0x040009CE RID: 2510
	private PhoneBoothLogic m_hPhoneBoothLogic;

	// Token: 0x020002C0 RID: 704
	private enum RotaryAnimationState
	{
		// Token: 0x040023DD RID: 9181
		None,
		// Token: 0x040023DE RID: 9182
		Animating,
		// Token: 0x040023DF RID: 9183
		Done
	}
}
