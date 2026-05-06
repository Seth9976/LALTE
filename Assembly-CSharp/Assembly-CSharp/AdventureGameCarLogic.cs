using System;
using UnityEngine;

// Token: 0x020000BA RID: 186
public class AdventureGameCarLogic : AdventureGameCustomLogic
{
	// Token: 0x060008A5 RID: 2213 RVA: 0x0003B174 File Offset: 0x00039374
	public override float GetBackgroundLoopVolumeScaler()
	{
		return this.m_fBackgroundLoopVolumeScaler;
	}

	// Token: 0x060008A6 RID: 2214 RVA: 0x0003B17C File Offset: 0x0003937C
	public bool IsCorrectRadioStation()
	{
		return this.m_nRadioKnobChannel[0] + 1 == this.m_nBlinkCountFirst && this.m_nRadioKnobChannel[1] + 1 == this.m_nBlinkCountSecond && this.m_nRadioKnobChannel[2] + 1 == this.m_nBlinkCountThird;
	}

	// Token: 0x060008A7 RID: 2215 RVA: 0x0003B1B6 File Offset: 0x000393B6
	public override void OnScenarioShow()
	{
		this.RandomizeRadio();
		this.m_fBackgroundLoopVolumeScaler = 1f;
		this.m_bSilenceBackgroundLoop = false;
		this.m_fBlinkStateTime = 0f;
		this.m_nBlinkState = AdventureGameCarLogic.BlinkState.Invalid;
	}

	// Token: 0x060008A8 RID: 2216 RVA: 0x0003B1E3 File Offset: 0x000393E3
	public override void OnScenarioHide()
	{
		this.m_hEngineLoop.Stop(true, 0.5f, false);
		this.m_hEngineLoop.Clear();
	}

	// Token: 0x060008A9 RID: 2217 RVA: 0x0003B202 File Offset: 0x00039402
	public override void OnReset()
	{
		this.m_hEngineLoop.Clear();
	}

	// Token: 0x060008AA RID: 2218 RVA: 0x0003B210 File Offset: 0x00039410
	public override void SetActiveScene(AdventureGameScene hActiveScene)
	{
		base.SetActiveScene(hActiveScene);
		this.m_bSilenceBackgroundLoop = false;
		AdventureGameCondition disableCursor = this.m_hAdventureGameLogic.GetActiveScenario().disableCursor;
		if (disableCursor != null)
		{
			this.m_hAdventureGameLogic.SetCondition(disableCursor, this.rearViewMirrorScene == hActiveScene);
		}
		if (this.rearViewMirrorScene == hActiveScene)
		{
			this.GotoBlinkState(AdventureGameCarLogic.BlinkState.WaitForIntro);
			this.m_bShowHeadLights = false;
			return;
		}
		this.m_nBlinkState = AdventureGameCarLogic.BlinkState.Invalid;
	}

	// Token: 0x060008AB RID: 2219 RVA: 0x0003B282 File Offset: 0x00039482
	private void GotoBlinkState(AdventureGameCarLogic.BlinkState nState)
	{
		this.m_fBlinkStateTime = 0f;
		this.m_nBlinkState = nState;
		this.UpdateBlinking();
	}

	// Token: 0x060008AC RID: 2220 RVA: 0x0003B2A0 File Offset: 0x000394A0
	private int GetNumBlinksForState()
	{
		switch (this.m_nBlinkState)
		{
		case AdventureGameCarLogic.BlinkState.First:
			return this.m_nBlinkCountFirst;
		case AdventureGameCarLogic.BlinkState.Second:
			return this.m_nBlinkCountSecond;
		case AdventureGameCarLogic.BlinkState.Third:
			return this.m_nBlinkCountThird;
		default:
			return 0;
		}
	}

	// Token: 0x060008AD RID: 2221 RVA: 0x0003B2E0 File Offset: 0x000394E0
	public static void GetBlinkCount(out int nBlinkCountFirst, out int nBlinkCountSecond, out int nBlinkCountThird)
	{
		global::UnityEngine.Random.State state = global::UnityEngine.Random.state;
		global::UnityEngine.Random.InitState(FuzzyGameState.LoreleiState.GetSessionMagicSeed());
		nBlinkCountFirst = global::UnityEngine.Random.Range(0, 8);
		nBlinkCountSecond = SGHelpers.GetNextRandomIndexNoRepeat(nBlinkCountFirst, 8);
		nBlinkCountThird = SGHelpers.GetNextRandomIndexNoRepeat(nBlinkCountSecond, 8);
		nBlinkCountFirst++;
		nBlinkCountSecond++;
		nBlinkCountThird++;
		global::UnityEngine.Random.state = state;
	}

	// Token: 0x060008AE RID: 2222 RVA: 0x0003B330 File Offset: 0x00039530
	private void RandomizeRadio()
	{
		global::UnityEngine.Random.State state = global::UnityEngine.Random.state;
		global::UnityEngine.Random.InitState(FuzzyGameState.LoreleiState.GetSessionMagicSeed());
		this.m_nBlinkCountFirst = global::UnityEngine.Random.Range(0, 8);
		this.m_nBlinkCountSecond = SGHelpers.GetNextRandomIndexNoRepeat(this.m_nBlinkCountFirst, 8);
		this.m_nBlinkCountThird = SGHelpers.GetNextRandomIndexNoRepeat(this.m_nBlinkCountSecond, 8);
		this.m_nRadioKnobChannel[0] = SGHelpers.GetNextRandomIndexNoRepeat(this.m_nBlinkCountFirst, 8);
		this.m_nRadioKnobChannel[1] = SGHelpers.GetNextRandomIndexNoRepeat(this.m_nBlinkCountSecond, 8);
		this.m_nRadioKnobChannel[2] = SGHelpers.GetNextRandomIndexNoRepeat(this.m_nBlinkCountThird, 8);
		this.m_nBlinkCountFirst++;
		this.m_nBlinkCountSecond++;
		this.m_nBlinkCountThird++;
		global::UnityEngine.Random.state = state;
	}

	// Token: 0x060008AF RID: 2223 RVA: 0x0003B3E8 File Offset: 0x000395E8
	private bool UpdateBlinking()
	{
		float num = 1f / Mathf.Max(this.blinkFrequency, 1f);
		int numBlinksForState = this.GetNumBlinksForState();
		float num2 = (float)numBlinksForState * (num * 2f);
		this.m_bShowHeadLights = false;
		if (numBlinksForState > 0 && this.m_fBlinkStateTime < num2)
		{
			this.m_bShowHeadLights = Mathf.Repeat(this.m_fBlinkStateTime, num * 2f) < num;
		}
		num2 += this.blinkSequencePause;
		if (this.m_nBlinkState == AdventureGameCarLogic.BlinkState.Third)
		{
			num2 += this.blinkSequenceRestartPause;
		}
		return this.m_fBlinkStateTime >= num2;
	}

	// Token: 0x060008B0 RID: 2224 RVA: 0x0003B474 File Offset: 0x00039674
	public override void OnUpdate(float fDeltaTime, bool bNoInput)
	{
		SGTextProcessing.SetStringParamValue(0, AdventureGameCarLogic.l_sFrequencyLabels[this.m_nRadioKnobChannel[0]]);
		SGTextProcessing.SetStringParamValue(1, AdventureGameCarLogic.l_sFrequencyLabels[this.m_nRadioKnobChannel[1]]);
		SGTextProcessing.SetStringParamValue(2, AdventureGameCarLogic.l_sFrequencyLabels[this.m_nRadioKnobChannel[2]]);
		if (this.m_bSilenceBackgroundLoop)
		{
			this.m_fBackgroundLoopVolumeScaler -= fDeltaTime * 10f;
		}
		else
		{
			this.m_fBackgroundLoopVolumeScaler += fDeltaTime * 10f;
		}
		this.m_fBackgroundLoopVolumeScaler = Mathf.Clamp01(this.m_fBackgroundLoopVolumeScaler);
		if (this.m_hAdventureGameLogic.GetState() != AdventureGameLogic.State.ScenarioIntro)
		{
			if (this.m_hEngineLoop.audioPreset != this.engineLoop)
			{
				this.m_hEngineLoop.Clear();
			}
			if (!this.m_hEngineLoop.HasDedicatedInstance() && this.engineLoop != null)
			{
				this.m_hEngineLoop.audioPreset = this.engineLoop;
				this.m_hEngineLoop.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.InteractUI, false);
				this.m_hEngineLoop.PlayDedicated(0.5f, 0f);
			}
		}
		this.m_hEngineLoop.SetVolume(this.m_hAdventureGameLogic.GetOverallAudioScaler());
		if (this.m_nBlinkState != AdventureGameCarLogic.BlinkState.Invalid)
		{
			this.m_fBlinkStateTime += fDeltaTime;
			switch (this.m_nBlinkState)
			{
			case AdventureGameCarLogic.BlinkState.WaitForIntro:
				if (this.m_hAdventureGameLogic.GetState() == AdventureGameLogic.State.OverviewInspect)
				{
					SGScriptAudio.PlayOnce(this.carHorn, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
					this.GotoBlinkState(AdventureGameCarLogic.BlinkState.WaitForFirst);
					return;
				}
				break;
			case AdventureGameCarLogic.BlinkState.WaitForFirst:
				if (this.m_fBlinkStateTime > this.initialBlinkSequencePause)
				{
					this.GotoBlinkState(AdventureGameCarLogic.BlinkState.First);
					return;
				}
				break;
			case AdventureGameCarLogic.BlinkState.First:
				if (this.UpdateBlinking())
				{
					this.GotoBlinkState(AdventureGameCarLogic.BlinkState.Second);
					return;
				}
				break;
			case AdventureGameCarLogic.BlinkState.Second:
				if (this.UpdateBlinking())
				{
					this.GotoBlinkState(AdventureGameCarLogic.BlinkState.Third);
					return;
				}
				break;
			case AdventureGameCarLogic.BlinkState.Third:
				if (this.UpdateBlinking())
				{
					this.GotoBlinkState(AdventureGameCarLogic.BlinkState.Invalid);
					this.m_hAdventureGameLogic.GotoInspectHotSpot(this.postBlinkInspect, this.postBlinkInspect.defaultState);
				}
				break;
			default:
				return;
			}
		}
	}

	// Token: 0x060008B1 RID: 2225 RVA: 0x0003B67C File Offset: 0x0003987C
	private Texture2D GetChannelTexture(int nChannel)
	{
		Texture2D texture2D = Texture2D.whiteTexture;
		if (nChannel < this.radioButtons.Length && this.radioButtons[nChannel] != null)
		{
			texture2D = this.radioButtons[nChannel];
		}
		return texture2D;
	}

	// Token: 0x060008B2 RID: 2226 RVA: 0x0003B6B4 File Offset: 0x000398B4
	public override void QueueRenderItems(UIElement_AdventureGame hUIElement)
	{
		if (this.m_hAdventureGameLogic.ShowSceneGraphics())
		{
			if (this.m_hActiveScene == this.rearViewMirrorScene)
			{
				Vector3 zero = Vector3.zero;
				if (hUIElement.GetAnimationFrameIndex() % 2 == 1)
				{
					zero.y = 1f;
				}
				if (this.carRearViewInteriorTexture != null)
				{
					Rect rect = new Rect(0f, 0f, 200f, 100f);
					rect.y += zero.y;
					hUIElement.QueueRenderTexture(hUIElement.GetImageCenterPos() + Vector3.right, this.carRearViewInteriorTexture, 100, AdventureGameRenderMode.None, rect);
				}
				Vector3 vector = Vector3.zero;
				if (this.animateRearViewCar)
				{
					vector = -zero;
				}
				if (this.carInRearViewTexture != null)
				{
					hUIElement.QueueRenderTexture(this.carPosition + vector, this.carInRearViewTexture, 100, AdventureGameRenderMode.None);
				}
				if (this.m_bShowHeadLights && this.carLightTexture != null)
				{
					hUIElement.QueueRenderTexture(this.leftCarLightPosition + vector, this.carLightTexture, 100, AdventureGameRenderMode.None);
					hUIElement.QueueRenderTexture(this.rightCarLightPosition + vector, this.carLightTexture, 100, AdventureGameRenderMode.None);
					return;
				}
			}
			else if (this.m_hActiveScene == this.interiorScene)
			{
				if (this.carInteriorTexture != null)
				{
					Rect rect2 = new Rect(0f, 0f, 200f, 100f);
					if (hUIElement.GetAnimationFrameIndex() % 2 == 1)
					{
						rect2.y += 1f;
					}
					hUIElement.QueueRenderTexture(hUIElement.GetImageCenterPos() + Vector3.right, this.carInteriorTexture, 100, AdventureGameRenderMode.None, rect2);
					return;
				}
			}
			else if (this.m_hActiveScene == this.radioScene)
			{
				int i = 0;
				int num = this.radioButtonHotspots.Length;
				while (i < num)
				{
					if (this.radioButtonHotspots[i] != null)
					{
						hUIElement.QueueRenderTextureAtHotSpot(this.radioButtonHotspots[i], this.GetChannelTexture(this.m_nRadioKnobChannel[i]), 1, AdventureGameRenderMode.None);
					}
					i++;
				}
				if (this.radioDialTexture != null)
				{
					Vector3 vector2 = Vector3.Lerp(AdventureGameCarLogic.l_vMinRadioDialPos, AdventureGameCarLogic.l_vMaxRadioDialPos, (float)(this.m_nRadioKnobChannel[0] + this.m_nRadioKnobChannel[1] + this.m_nRadioKnobChannel[2]) / 21f);
					vector2.x = Mathf.Floor(vector2.x);
					hUIElement.QueueRenderTexture(vector2, this.radioDialTexture, 1, AdventureGameRenderMode.None);
				}
			}
		}
	}

	// Token: 0x060008B3 RID: 2227 RVA: 0x0003B948 File Offset: 0x00039B48
	public override void OnHotspotEventCallback(AdventureGameHotSpot hHotSpot, AdventureGameHotSpot.State hActiveState, ref bool bNeedsReprocess)
	{
		bool flag = false;
		int i = 0;
		int num = this.radioButtonHotspots.Length;
		while (i < num)
		{
			if (hHotSpot == this.radioButtonHotspots[i])
			{
				flag = true;
				this.m_nRadioKnobChannel[i] = (this.m_nRadioKnobChannel[i] + 1) % this.radioButtons.Length;
				this.m_hAdventureGameLogic.GetUIElement().ReleaseDescriptionText();
			}
			i++;
		}
		if (flag && this.IsCorrectRadioStation())
		{
			SGScriptAudio.PlayOnce(this.radioOnMagician, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			this.m_hAdventureGameLogic.GotoInspectHotSpot(this.correctCode, this.correctCode.defaultState);
			this.m_bSilenceBackgroundLoop = true;
		}
		if (hHotSpot == this.radio)
		{
			if (this.IsCorrectRadioStation())
			{
				SGScriptAudio.PlayOnce(this.radioOnMagician, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				this.m_hAdventureGameLogic.GotoInspectHotSpot(this.correctCode, this.correctCode.defaultState);
				this.m_bSilenceBackgroundLoop = true;
			}
			else
			{
				this.m_hAdventureGameLogic.GotoInspectHotSpot(this.incorrectCode, this.incorrectCode.defaultState);
			}
		}
		if (hHotSpot == this.correctCode)
		{
			this.m_bSilenceBackgroundLoop = false;
		}
		if (hHotSpot == this.postBlinkInspect)
		{
			this.m_hAdventureGameLogic.PopScene();
			if (this.m_hAdventureGameLogic.config.changeSceneTransition != null)
			{
				SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.m_hAdventureGameLogic.config.changeSceneTransition, FuzzyTransition.TransitionType.Interact, 0f);
			}
			bNeedsReprocess = true;
		}
	}

	// Token: 0x04000928 RID: 2344
	public AdventureGameScene interiorScene;

	// Token: 0x04000929 RID: 2345
	public AdventureGameScene radioScene;

	// Token: 0x0400092A RID: 2346
	public AdventureGameScene rearViewMirrorScene;

	// Token: 0x0400092B RID: 2347
	public Texture2D carInteriorTexture;

	// Token: 0x0400092C RID: 2348
	public Texture2D radioDialTexture;

	// Token: 0x0400092D RID: 2349
	public static readonly Vector2 l_vMinRadioDialPos = new Vector2(-33f, 19f);

	// Token: 0x0400092E RID: 2350
	public static readonly Vector2 l_vMaxRadioDialPos = new Vector2(41f, 19f);

	// Token: 0x0400092F RID: 2351
	public AudioPreset carHorn;

	// Token: 0x04000930 RID: 2352
	public AudioPreset engineLoop;

	// Token: 0x04000931 RID: 2353
	public AudioPreset radioOnMagician;

	// Token: 0x04000932 RID: 2354
	private SGScriptAudio m_hEngineLoop = new SGScriptAudio();

	// Token: 0x04000933 RID: 2355
	public float initialBlinkSequencePause = 1f;

	// Token: 0x04000934 RID: 2356
	public float blinkFrequency = 4f;

	// Token: 0x04000935 RID: 2357
	public float blinkSequencePause = 1f;

	// Token: 0x04000936 RID: 2358
	public float blinkSequenceRestartPause = 2f;

	// Token: 0x04000937 RID: 2359
	private int m_nBlinkCountFirst = 3;

	// Token: 0x04000938 RID: 2360
	private int m_nBlinkCountSecond = 4;

	// Token: 0x04000939 RID: 2361
	private int m_nBlinkCountThird = 8;

	// Token: 0x0400093A RID: 2362
	public AdventureGameHotSpot[] radioButtonHotspots = new AdventureGameHotSpot[3];

	// Token: 0x0400093B RID: 2363
	public Texture2D[] radioButtons = new Texture2D[8];

	// Token: 0x0400093C RID: 2364
	public AdventureGameHotSpot radio;

	// Token: 0x0400093D RID: 2365
	public AdventureGameHotSpot correctCode;

	// Token: 0x0400093E RID: 2366
	public AdventureGameHotSpot incorrectCode;

	// Token: 0x0400093F RID: 2367
	public AdventureGameHotSpot postBlinkInspect;

	// Token: 0x04000940 RID: 2368
	[Header("Rear View Mirror")]
	public bool animateRearViewCar;

	// Token: 0x04000941 RID: 2369
	public Texture2D carRearViewInteriorTexture;

	// Token: 0x04000942 RID: 2370
	public Texture2D carInRearViewTexture;

	// Token: 0x04000943 RID: 2371
	public Texture2D carLightTexture;

	// Token: 0x04000944 RID: 2372
	public Vector3 carPosition = new Vector3(-2f, 23f, 0f);

	// Token: 0x04000945 RID: 2373
	public Vector3 leftCarLightPosition = new Vector3(-29.5f, 16.5f, 0f);

	// Token: 0x04000946 RID: 2374
	public Vector3 rightCarLightPosition = new Vector3(25.5f, 16.5f, 0f);

	// Token: 0x04000947 RID: 2375
	private float m_fBlinkStateTime;

	// Token: 0x04000948 RID: 2376
	private int[] m_nRadioKnobChannel = new int[3];

	// Token: 0x04000949 RID: 2377
	private AdventureGameCarLogic.BlinkState m_nBlinkState = AdventureGameCarLogic.BlinkState.Invalid;

	// Token: 0x0400094A RID: 2378
	private float m_fBackgroundLoopVolumeScaler = 1f;

	// Token: 0x0400094B RID: 2379
	private bool m_bSilenceBackgroundLoop;

	// Token: 0x0400094C RID: 2380
	private bool m_bShowHeadLights;

	// Token: 0x0400094D RID: 2381
	private static readonly string[] l_sFrequencyLabels = new string[] { "2", "3", "4", "5", "6", "7", "8", "1" };

	// Token: 0x020002B3 RID: 691
	private enum BlinkState
	{
		// Token: 0x04002375 RID: 9077
		Invalid = -2,
		// Token: 0x04002376 RID: 9078
		WaitForIntro,
		// Token: 0x04002377 RID: 9079
		WaitForFirst,
		// Token: 0x04002378 RID: 9080
		First,
		// Token: 0x04002379 RID: 9081
		Second,
		// Token: 0x0400237A RID: 9082
		Third
	}
}
