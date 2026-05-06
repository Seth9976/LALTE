using System;
using UnityEngine;

// Token: 0x020000BF RID: 191
public class AdventureGameForestLogic : AdventureGameCustomLogic
{
	// Token: 0x060008EA RID: 2282 RVA: 0x0003DC6D File Offset: 0x0003BE6D
	public override void SetActiveScene(AdventureGameScene hActiveScene)
	{
		base.SetActiveScene(hActiveScene);
		if (hActiveScene == this.forestScene)
		{
			this.m_nQuestionIndex = -1;
		}
	}

	// Token: 0x060008EB RID: 2283 RVA: 0x0003DC8C File Offset: 0x0003BE8C
	public override Texture2D GetSceneImageOverride(int nAnimationFrame)
	{
		AdventureGameHotSpot adventureGameHotSpot;
		AdventureGameHotSpot.State state;
		if (this.m_hActiveScene == this.questionScene && this.m_hAdventureGameLogic.GetInspectHotSpotState(out adventureGameHotSpot, out state) && adventureGameHotSpot == this.postQuestionHotSpot)
		{
			return this.lorenzoTalk;
		}
		return null;
	}

	// Token: 0x060008EC RID: 2284 RVA: 0x0003DCD4 File Offset: 0x0003BED4
	public override void OnActiveSceneSet(AdventureGameScene hActiveScene)
	{
		if (hActiveScene == this.questionScene)
		{
			this.m_nQuestionIndex++;
			if (this.m_nQuestionIndex == 0)
			{
				this.m_hAdventureGameLogic.GotoInspectHotSpot(this.questionHotSpot, this.questionHotSpot.defaultState);
				return;
			}
			if (this.m_nLastPostQuestionAnswer == -1)
			{
				this.m_nLastPostQuestionAnswer = global::UnityEngine.Random.Range(0, this.postQuestionHotSpot.additionalStates.Count + 1);
			}
			else
			{
				this.m_nLastPostQuestionAnswer = SGHelpers.GetNextRandomIndexNoRepeat(this.m_nLastPostQuestionAnswer, this.postQuestionHotSpot.additionalStates.Count + 1);
			}
			int num = this.m_nLastPostQuestionAnswer - 1;
			AdventureGameHotSpot.State state = this.postQuestionHotSpot.defaultState;
			if (num > 0)
			{
				state = this.postQuestionHotSpot.additionalStates[num - 1];
			}
			this.m_hAdventureGameLogic.GotoInspectHotSpot(this.postQuestionHotSpot, state);
		}
	}

	// Token: 0x060008ED RID: 2285 RVA: 0x0003DDB0 File Offset: 0x0003BFB0
	public override int GetOptionCount(AdventureGameScene hScene)
	{
		if (hScene == this.answerScene)
		{
			return 1 + this.answersHotSpot.defaultState.followingInspectText.Count;
		}
		return base.GetOptionCount(hScene);
	}

	// Token: 0x060008EE RID: 2286 RVA: 0x0003DDE0 File Offset: 0x0003BFE0
	public override bool GetOption(AdventureGameScene hScene, int nIndex, out string sText)
	{
		if (hScene == this.answerScene)
		{
			int num = nIndex - 1;
			sText = this.answersHotSpot.defaultState.GetInspectText(num);
			return true;
		}
		return base.GetOption(hScene, nIndex, out sText);
	}

	// Token: 0x060008EF RID: 2287 RVA: 0x0003DE20 File Offset: 0x0003C020
	public override void OnUpdate(float fDeltaTime, bool bNoInput)
	{
		AdventureGameForestLogic.IntroAnimationState nIntroAnimationState = this.m_nIntroAnimationState;
		if (nIntroAnimationState != AdventureGameForestLogic.IntroAnimationState.None && nIntroAnimationState == AdventureGameForestLogic.IntroAnimationState.Animating)
		{
			this.m_fIntroAnimationTime += fDeltaTime;
			this.m_bShowLorenzo = this.lorenzoAppearAlpha.Evaluate(this.m_fIntroAnimationTime / this.lorenzoAppearLength) > 0.5f;
			if (this.m_fIntroAnimationTime > this.lorenzoAppearLength)
			{
				this.m_nIntroAnimationState = AdventureGameForestLogic.IntroAnimationState.Done;
				this.m_bShowLorenzo = true;
				this.m_hAdventureGameLogic.SetCondition(this.introAnimationCondition, false);
				this.m_hAdventureGameLogic.GotoInspectHotSpot(this.lorenzoHotSpot, this.lorenzoHotSpot.defaultState);
			}
		}
	}

	// Token: 0x060008F0 RID: 2288 RVA: 0x0003DEBB File Offset: 0x0003C0BB
	public override void OnScenarioShow()
	{
		this.m_nIntroAnimationState = AdventureGameForestLogic.IntroAnimationState.None;
		this.m_fIntroAnimationTime = 0f;
		this.m_bShowLorenzo = false;
		this.m_nLastPostQuestionAnswer = -1;
	}

	// Token: 0x060008F1 RID: 2289 RVA: 0x0003DEE0 File Offset: 0x0003C0E0
	public override void QueueRenderItems(UIElement_AdventureGame hUIElement)
	{
		if (this.m_hAdventureGameLogic.ShowSceneGraphics())
		{
			if (this.m_hActiveScene == this.forestScene && this.m_bShowLorenzo)
			{
				hUIElement.QueueRenderTextureAtHotSpot(this.lorenzoHotSpot, this.lorenzoTexture, 1, AdventureGameRenderMode.None);
			}
			if (this.m_hActiveScene == this.forestScene && this.m_hAdventureGameLogic.IsConditionSet(this.lorenzoOverlay))
			{
				hUIElement.QueueRenderTexture(new Vector3(-9f, 19f, 0f), Texture2D.whiteTexture, 4, AdventureGameRenderMode.FillImageArea);
			}
		}
	}

	// Token: 0x060008F2 RID: 2290 RVA: 0x0003DF74 File Offset: 0x0003C174
	public override void OnHotspotEventCallback(AdventureGameHotSpot hHotSpot, AdventureGameHotSpot.State hActiveState, ref bool bNeedsReprocess)
	{
		if (hHotSpot == this.hatHotSpot)
		{
			this.m_nIntroAnimationState = AdventureGameForestLogic.IntroAnimationState.Animating;
			this.m_fIntroAnimationTime = 0f;
			this.m_bShowLorenzo = this.lorenzoAppearAlpha.Evaluate(this.m_fIntroAnimationTime / this.lorenzoAppearLength) > 0.5f;
			this.m_hAdventureGameLogic.SetCondition(this.introAnimationCondition, true);
			return;
		}
		if (hHotSpot == this.postQuestionHotSpot)
		{
			AdventureGameHotSpot.State state = this.questionHotSpot.defaultState;
			if (this.m_nQuestionIndex > 0)
			{
				state = this.questionHotSpot.additionalStates[this.m_nQuestionIndex - 1];
			}
			this.m_hAdventureGameLogic.GotoInspectHotSpot(this.questionHotSpot, state);
			bNeedsReprocess = true;
		}
	}

	// Token: 0x060008F3 RID: 2291 RVA: 0x0003E02C File Offset: 0x0003C22C
	public override void OnOptionPress(int nOption)
	{
		if (this.m_hActiveScene == this.answerScene && nOption >= 0)
		{
			int num = nOption + 1;
			if ((int)(this.correctAnswer[this.m_nQuestionIndex] - '0') != num)
			{
				this.m_hAdventureGameLogic.SetCondition(this.incorrectAnswersCondition, true);
			}
			if (this.m_hAdventureGameLogic.config.changeSceneTransition != null)
			{
				SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.m_hAdventureGameLogic.config.changeSceneTransition, FuzzyTransition.TransitionType.Interact, 0f);
			}
			if (this.m_nQuestionIndex == this.correctAnswer.Length - 1)
			{
				bool flag = !this.m_hAdventureGameLogic.IsConditionSet(this.incorrectAnswersCondition);
				this.m_nQuestionIndex = -1;
				this.m_hAdventureGameLogic.SetCondition(this.correctAnswersCondition, flag);
				this.m_hAdventureGameLogic.SetCurrentScene(this.forestScene, true);
				if (flag)
				{
					this.m_hAdventureGameLogic.AddMemory();
					this.m_hAdventureGameLogic.GotoSubScene(this.correctScene, true);
					return;
				}
				this.m_hAdventureGameLogic.GotoSubScene(this.incorrectScene, true);
				return;
			}
			else
			{
				this.m_hAdventureGameLogic.SetCurrentScene(this.questionScene, true);
			}
		}
	}

	// Token: 0x040009A0 RID: 2464
	public AdventureGameScene forestScene;

	// Token: 0x040009A1 RID: 2465
	public AdventureGameScene answerScene;

	// Token: 0x040009A2 RID: 2466
	public AdventureGameScene questionScene;

	// Token: 0x040009A3 RID: 2467
	public AdventureGameScene correctScene;

	// Token: 0x040009A4 RID: 2468
	public AdventureGameScene incorrectScene;

	// Token: 0x040009A5 RID: 2469
	public AdventureGameHotSpot lorenzoHotSpot;

	// Token: 0x040009A6 RID: 2470
	public AdventureGameHotSpot hatHotSpot;

	// Token: 0x040009A7 RID: 2471
	public Texture2D lorenzoTexture;

	// Token: 0x040009A8 RID: 2472
	public AnimationCurve lorenzoAppearAlpha = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	// Token: 0x040009A9 RID: 2473
	public float lorenzoAppearLength = 1f;

	// Token: 0x040009AA RID: 2474
	public AdventureGameCondition introAnimationCondition;

	// Token: 0x040009AB RID: 2475
	public AdventureGameCondition correctAnswersCondition;

	// Token: 0x040009AC RID: 2476
	public AdventureGameCondition incorrectAnswersCondition;

	// Token: 0x040009AD RID: 2477
	public AdventureGameCondition lorenzoOverlay;

	// Token: 0x040009AE RID: 2478
	public AdventureGameHotSpot answersHotSpot;

	// Token: 0x040009AF RID: 2479
	public AdventureGameHotSpot questionHotSpot;

	// Token: 0x040009B0 RID: 2480
	public AdventureGameHotSpot postQuestionHotSpot;

	// Token: 0x040009B1 RID: 2481
	[Header("Textures")]
	public Texture2D lorenzoTalk;

	// Token: 0x040009B2 RID: 2482
	public Texture2D lorenzoQuestion;

	// Token: 0x040009B3 RID: 2483
	public string correctAnswer = "5823";

	// Token: 0x040009B4 RID: 2484
	private int m_nQuestionIndex;

	// Token: 0x040009B5 RID: 2485
	private bool m_bShowLorenzo;

	// Token: 0x040009B6 RID: 2486
	private float m_fIntroAnimationTime;

	// Token: 0x040009B7 RID: 2487
	private AdventureGameForestLogic.IntroAnimationState m_nIntroAnimationState = AdventureGameForestLogic.IntroAnimationState.None;

	// Token: 0x040009B8 RID: 2488
	private int m_nLastPostQuestionAnswer = -1;

	// Token: 0x020002BF RID: 703
	private enum IntroAnimationState
	{
		// Token: 0x040023D9 RID: 9177
		None = -1,
		// Token: 0x040023DA RID: 9178
		Animating,
		// Token: 0x040023DB RID: 9179
		Done
	}
}
