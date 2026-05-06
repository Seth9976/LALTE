using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x02000117 RID: 279
[RequireComponent(typeof(PuzzleView))]
public class ConsoleControllerLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000D27 RID: 3367 RVA: 0x0005E530 File Offset: 0x0005C730
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPuzzleView.GetMenuNavigator().SetCustomInputRepeatTime(float.MaxValue, float.MaxValue);
		hSelectableObjects = new List<SelectableObject>();
		this.m_hCurrentHintTexts = new string[8];
		for (int i = 0; i < this.m_hCurrentHintTexts.Length; i++)
		{
			this.m_hCurrentHintTexts[i] = string.Empty;
		}
		this.m_hCurrentCorrectCode.Clear();
		for (int j = 0; j < this.correctCode.Length; j++)
		{
			char c = this.correctCode[j];
			if (c <= 'L')
			{
				if (c != 'D')
				{
					if (c == 'L')
					{
						this.m_hCurrentCorrectCode.Add(SGMenuNavigator.INPUTDIR.LEFT);
					}
				}
				else
				{
					this.m_hCurrentCorrectCode.Add(SGMenuNavigator.INPUTDIR.DOWN);
				}
			}
			else if (c != 'R')
			{
				if (c == 'U')
				{
					this.m_hCurrentCorrectCode.Add(SGMenuNavigator.INPUTDIR.UP);
				}
			}
			else
			{
				this.m_hCurrentCorrectCode.Add(SGMenuNavigator.INPUTDIR.RIGHT);
			}
		}
	}

	// Token: 0x06000D28 RID: 3368 RVA: 0x0005E628 File Offset: 0x0005C828
	public override void ApplyCustomSolution(string sCode)
	{
		this.correctCode = sCode;
		this.m_hCurrentCorrectCode.Clear();
		for (int i = 0; i < this.correctCode.Length; i++)
		{
			char c = this.correctCode[i];
			if (c <= 'L')
			{
				if (c != 'D')
				{
					if (c == 'L')
					{
						this.m_hCurrentCorrectCode.Add(SGMenuNavigator.INPUTDIR.LEFT);
					}
				}
				else
				{
					this.m_hCurrentCorrectCode.Add(SGMenuNavigator.INPUTDIR.DOWN);
				}
			}
			else if (c != 'R')
			{
				if (c == 'U')
				{
					this.m_hCurrentCorrectCode.Add(SGMenuNavigator.INPUTDIR.UP);
				}
			}
			else
			{
				this.m_hCurrentCorrectCode.Add(SGMenuNavigator.INPUTDIR.RIGHT);
			}
		}
	}

	// Token: 0x06000D29 RID: 3369 RVA: 0x0005E6BC File Offset: 0x0005C8BC
	public override void RandomizeSolution()
	{
		switch (this.hintID)
		{
		case ConsoleControllerLogic.HintID.Numbers:
		{
			List<int> list = new List<int>();
			List<int> list2 = new List<int>(9) { 0, 1, 2, 3, 4, 5, 6, 7 };
			PuzzleViewLogicShared.GetValidatedScramble(list2.Count, list2, ref list, 1);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < list.Count; i++)
			{
				switch (list[i])
				{
				case 0:
				case 1:
					stringBuilder.Append('U');
					break;
				case 2:
				case 3:
					stringBuilder.Append('D');
					break;
				case 4:
				case 5:
					stringBuilder.Append('L');
					break;
				case 6:
				case 7:
					stringBuilder.Append('R');
					break;
				}
			}
			this.ApplyCustomSolution(stringBuilder.ToString());
			this.m_hCurrentHintTexts[0] = (this.m_hCurrentCorrectCode.IndexOf(SGMenuNavigator.INPUTDIR.UP) + 1).ToString();
			this.m_hCurrentHintTexts[1] = (this.m_hCurrentCorrectCode.LastIndexOf(SGMenuNavigator.INPUTDIR.UP) + 1).ToString();
			this.m_hCurrentHintTexts[2] = (this.m_hCurrentCorrectCode.IndexOf(SGMenuNavigator.INPUTDIR.DOWN) + 1).ToString();
			this.m_hCurrentHintTexts[3] = (this.m_hCurrentCorrectCode.LastIndexOf(SGMenuNavigator.INPUTDIR.DOWN) + 1).ToString();
			this.m_hCurrentHintTexts[4] = (this.m_hCurrentCorrectCode.IndexOf(SGMenuNavigator.INPUTDIR.LEFT) + 1).ToString();
			this.m_hCurrentHintTexts[5] = (this.m_hCurrentCorrectCode.LastIndexOf(SGMenuNavigator.INPUTDIR.LEFT) + 1).ToString();
			this.m_hCurrentHintTexts[6] = (this.m_hCurrentCorrectCode.IndexOf(SGMenuNavigator.INPUTDIR.RIGHT) + 1).ToString();
			this.m_hCurrentHintTexts[7] = (this.m_hCurrentCorrectCode.LastIndexOf(SGMenuNavigator.INPUTDIR.RIGHT) + 1).ToString();
			return;
		}
		case ConsoleControllerLogic.HintID.Dots:
			if (this.hintDocument != null && this.hintDocument.content.Count == 24)
			{
				List<int> list3 = new List<int>();
				while (list3.Count < 6)
				{
					int num = global::UnityEngine.Random.Range(0, 4);
					if (list3.GetItemCount(num) < 3)
					{
						list3.Add(num);
					}
					if (list3.Count == 6)
					{
						List<int> list4 = new List<int>();
						for (int j = 0; j < 6; j++)
						{
							list4.AddUnique(list3[j]);
						}
						if (list4.Count < 4)
						{
							list3.Clear();
						}
					}
				}
				StringBuilder stringBuilder2 = new StringBuilder();
				List<int> list5 = new List<int> { 0, 0, 0, 0 };
				for (int k = 0; k < 6; k++)
				{
					int num2 = k * 4;
					List<int> list6 = list5;
					int num3 = list3[k];
					int num4 = list6[num3];
					list6[num3] = num4 + 1;
					for (int l = 0; l < 4; l++)
					{
						if (list5[l] > 0)
						{
							this.hintDocument.content[num2 + l].SetOverrideImage(this.hintTextures[l * 3 + list5[l] - 1]);
						}
						else
						{
							this.hintDocument.content[num2 + l].SetOverrideImage(null);
						}
					}
					switch (list3[k])
					{
					case 0:
						stringBuilder2.Append('U');
						break;
					case 1:
						stringBuilder2.Append('D');
						break;
					case 2:
						stringBuilder2.Append('L');
						break;
					case 3:
						stringBuilder2.Append('R');
						break;
					}
				}
				this.ApplyCustomSolution(stringBuilder2.ToString());
				return;
			}
			break;
		case ConsoleControllerLogic.HintID.Lines:
			if (this.hintDocument != null)
			{
				DocumentAsset.DocumentContent documentContent = this.hintDocument.FindDocumentContentForImage(this.hintTextures[0]);
				if (documentContent != null)
				{
					int num5 = global::UnityEngine.Random.Range(0, this.hintTextures.Count);
					documentContent.SetOverrideImage(this.hintTextures[num5]);
					switch (num5)
					{
					case 0:
						this.ApplyCustomSolution("DRDDRUR");
						return;
					case 1:
						this.ApplyCustomSolution("DRDRRDL");
						return;
					case 2:
						this.ApplyCustomSolution("DRDRUUL");
						return;
					case 3:
						this.ApplyCustomSolution("URUURDR");
						return;
					case 4:
						this.ApplyCustomSolution("URURRUL");
						return;
					case 5:
						this.ApplyCustomSolution("URURDDL");
						return;
					case 6:
						this.ApplyCustomSolution("RURRULU");
						return;
					case 7:
						this.ApplyCustomSolution("LULUULD");
						return;
					case 8:
						this.ApplyCustomSolution("LDLDRRU");
						return;
					case 9:
						this.ApplyCustomSolution("LULLURU");
						return;
					case 10:
						this.ApplyCustomSolution("RURUURD");
						return;
					case 11:
						this.ApplyCustomSolution("RDRDLLU");
						break;
					default:
						return;
					}
				}
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x06000D2A RID: 3370 RVA: 0x0005EBA8 File Offset: 0x0005CDA8
	public string GetConsoleControllerHint(FuzzyLogic.GameplayTextID nID)
	{
		string text = string.Empty;
		if (this.hintID == ConsoleControllerLogic.HintID.Numbers)
		{
			switch (nID)
			{
			case FuzzyLogic.GameplayTextID.ConsoleControllerHint01:
				text = this.m_hCurrentHintTexts[0];
				break;
			case FuzzyLogic.GameplayTextID.ConsoleControllerHint02:
				text = this.m_hCurrentHintTexts[1];
				break;
			case FuzzyLogic.GameplayTextID.ConsoleControllerHint03:
				text = this.m_hCurrentHintTexts[2];
				break;
			case FuzzyLogic.GameplayTextID.ConsoleControllerHint04:
				text = this.m_hCurrentHintTexts[3];
				break;
			case FuzzyLogic.GameplayTextID.ConsoleControllerHint05:
				text = this.m_hCurrentHintTexts[4];
				break;
			case FuzzyLogic.GameplayTextID.ConsoleControllerHint06:
				text = this.m_hCurrentHintTexts[5];
				break;
			case FuzzyLogic.GameplayTextID.ConsoleControllerHint07:
				text = this.m_hCurrentHintTexts[6];
				break;
			case FuzzyLogic.GameplayTextID.ConsoleControllerHint08:
				text = this.m_hCurrentHintTexts[7];
				break;
			}
		}
		return text;
	}

	// Token: 0x06000D2B RID: 3371 RVA: 0x0005EC48 File Offset: 0x0005CE48
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_nEnteredCount = 0;
		this.m_nCorrectCount = 0;
		this.m_bConfirmIsPushed = false;
	}

	// Token: 0x06000D2C RID: 3372 RVA: 0x0005EC65 File Offset: 0x0005CE65
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000D2D RID: 3373 RVA: 0x0005EC67 File Offset: 0x0005CE67
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000D2E RID: 3374 RVA: 0x0005EC69 File Offset: 0x0005CE69
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_nEnteredCount = 0;
		this.m_nCorrectCount = 0;
	}

	// Token: 0x06000D2F RID: 3375 RVA: 0x0005EC7F File Offset: 0x0005CE7F
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.m_bConfirmIsPushed = false;
	}

	// Token: 0x06000D30 RID: 3376 RVA: 0x0005EC90 File Offset: 0x0005CE90
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmIsPushed)
		{
			return false;
		}
		this.m_bConfirmIsPushed = true;
		if (this.faceButton != null)
		{
			if (this.faceButtonPushPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.faceButton, this.faceButtonPushPreset, 0f, false, false, false, false);
			}
			if (this.controllerObject != null && this.shakeFaceButtonPresets.Count > 0)
			{
				int num = global::UnityEngine.Random.Range(0, this.shakeFaceButtonPresets.Count);
				if (this.shakeFaceButtonPresets[num] != null)
				{
					this.m_hReactHandler.RequestEvents(this.controllerObject, this.shakeFaceButtonPresets[num], 0f, false, false, false, false);
				}
			}
		}
		return false;
	}

	// Token: 0x06000D31 RID: 3377 RVA: 0x0005ED68 File Offset: 0x0005CF68
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmIsPushed || !this.m_hReactHandler.IsEventsFinished(this.dpadButton))
		{
			return;
		}
		switch (nInput)
		{
		case SGMenuNavigator.INPUTDIR.UP:
			this.OnDpadInput(nInput);
			if (this.dpadButton != null)
			{
				if (this.dpadUpPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.dpadButton, this.dpadUpPreset, 0f, false, false, false, false);
				}
				if (this.controllerObject != null && this.shakeDpadUpPresets.Count > 0)
				{
					int num = global::UnityEngine.Random.Range(0, this.shakeDpadUpPresets.Count);
					if (this.shakeDpadUpPresets[num] != null)
					{
						this.m_hReactHandler.RequestEvents(this.controllerObject, this.shakeDpadUpPresets[num], 0f, false, false, false, false);
						return;
					}
				}
			}
			break;
		case SGMenuNavigator.INPUTDIR.RIGHT:
			this.OnDpadInput(nInput);
			if (this.dpadButton != null)
			{
				if (this.dpadRightPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.dpadButton, this.dpadRightPreset, 0f, false, false, false, false);
				}
				if (this.controllerObject != null && this.shakeDpadRightPresets.Count > 0)
				{
					int num2 = global::UnityEngine.Random.Range(0, this.shakeDpadRightPresets.Count);
					if (this.shakeDpadRightPresets[num2] != null)
					{
						this.m_hReactHandler.RequestEvents(this.controllerObject, this.shakeDpadRightPresets[num2], 0f, false, false, false, false);
					}
				}
			}
			break;
		case SGMenuNavigator.INPUTDIR.DOWN:
			this.OnDpadInput(nInput);
			if (this.dpadButton != null)
			{
				if (this.dpadDownPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.dpadButton, this.dpadDownPreset, 0f, false, false, false, false);
				}
				if (this.controllerObject != null && this.shakeDpadDownPresets.Count > 0)
				{
					int num3 = global::UnityEngine.Random.Range(0, this.shakeDpadDownPresets.Count);
					if (this.shakeDpadDownPresets[num3] != null)
					{
						this.m_hReactHandler.RequestEvents(this.controllerObject, this.shakeDpadDownPresets[num3], 0f, false, false, false, false);
						return;
					}
				}
			}
			break;
		case SGMenuNavigator.INPUTDIR.LEFT:
			this.OnDpadInput(nInput);
			if (this.dpadButton != null)
			{
				if (this.dpadLeftPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.dpadButton, this.dpadLeftPreset, 0f, false, false, false, false);
				}
				if (this.controllerObject != null && this.shakeDpadLeftPresets.Count > 0)
				{
					int num4 = global::UnityEngine.Random.Range(0, this.shakeDpadLeftPresets.Count);
					if (this.shakeDpadLeftPresets[num4] != null)
					{
						this.m_hReactHandler.RequestEvents(this.controllerObject, this.shakeDpadLeftPresets[num4], 0f, false, false, false, false);
						return;
					}
				}
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x06000D32 RID: 3378 RVA: 0x0005F098 File Offset: 0x0005D298
	private void OnDpadInput(SGMenuNavigator.INPUTDIR nInput)
	{
		if (this.m_nEnteredCount < this.m_hCurrentCorrectCode.Count && this.m_hCurrentCorrectCode[this.m_nEnteredCount] == nInput)
		{
			this.m_nCorrectCount++;
			this.m_nEnteredCount++;
			return;
		}
		if (this.m_hCurrentCorrectCode.Count > 0 && this.m_hCurrentCorrectCode[0] == nInput)
		{
			this.m_nCorrectCount = 1;
			this.m_nEnteredCount = 1;
			return;
		}
		this.m_nEnteredCount++;
	}

	// Token: 0x06000D33 RID: 3379 RVA: 0x0005F124 File Offset: 0x0005D324
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime) && ((!this.m_bSolved && !this.m_bFailed && this.m_bConfirmIsPushed) || SGFW.IsDebugSolveRequested()))
		{
			this.m_bSolved = true;
			if (!SGFW.IsDebugSolveRequested() && this.m_hCurrentCorrectCode.Count > 0)
			{
				this.m_bSolved = this.m_nEnteredCount == this.m_nCorrectCount && this.m_nCorrectCount == this.m_hCurrentCorrectCode.Count;
			}
			this.m_bFailed = !this.m_bSolved;
			base.OnSolutionAttempt();
			this.m_hPuzzleView.RequestSelection(null, false, false);
			if (this.m_bSolved)
			{
				for (int i = 0; i < this.solvedEvents.Count; i++)
				{
					PuzzleViewLogicShared.PuzzleSolutionEvent puzzleSolutionEvent = this.solvedEvents[i];
					if (puzzleSolutionEvent.hReactPreset != null)
					{
						this.m_hReactHandler.RequestEvents(puzzleSolutionEvent.hTarget, puzzleSolutionEvent.hReactPreset, 0f, false, false, false, false);
					}
				}
			}
		}
	}

	// Token: 0x04000E53 RID: 3667
	[HideInInspector]
	public ConsoleControllerLogic.HintID hintID;

	// Token: 0x04000E54 RID: 3668
	[HideInInspector]
	public DocumentAsset hintDocument;

	// Token: 0x04000E55 RID: 3669
	[HideInInspector]
	public List<Texture2D> hintTextures = new List<Texture2D>();

	// Token: 0x04000E56 RID: 3670
	[HideInInspector]
	public string correctCode = "UDLR";

	// Token: 0x04000E57 RID: 3671
	[HideInInspector]
	public GameObject dpadButton;

	// Token: 0x04000E58 RID: 3672
	[HideInInspector]
	public ReactPreset dpadUpPreset;

	// Token: 0x04000E59 RID: 3673
	[HideInInspector]
	public ReactPreset dpadDownPreset;

	// Token: 0x04000E5A RID: 3674
	[HideInInspector]
	public ReactPreset dpadLeftPreset;

	// Token: 0x04000E5B RID: 3675
	[HideInInspector]
	public ReactPreset dpadRightPreset;

	// Token: 0x04000E5C RID: 3676
	[HideInInspector]
	public GameObject faceButton;

	// Token: 0x04000E5D RID: 3677
	[HideInInspector]
	public ReactPreset faceButtonPushPreset;

	// Token: 0x04000E5E RID: 3678
	[HideInInspector]
	public GameObject controllerObject;

	// Token: 0x04000E5F RID: 3679
	[HideInInspector]
	public List<ReactPreset> shakeDpadUpPresets;

	// Token: 0x04000E60 RID: 3680
	[HideInInspector]
	public List<ReactPreset> shakeDpadDownPresets;

	// Token: 0x04000E61 RID: 3681
	[HideInInspector]
	public List<ReactPreset> shakeDpadLeftPresets;

	// Token: 0x04000E62 RID: 3682
	[HideInInspector]
	public List<ReactPreset> shakeDpadRightPresets;

	// Token: 0x04000E63 RID: 3683
	[HideInInspector]
	public List<ReactPreset> shakeFaceButtonPresets;

	// Token: 0x04000E64 RID: 3684
	private int m_nEnteredCount;

	// Token: 0x04000E65 RID: 3685
	private int m_nCorrectCount;

	// Token: 0x04000E66 RID: 3686
	private bool m_bConfirmIsPushed;

	// Token: 0x04000E67 RID: 3687
	private string[] m_hCurrentHintTexts;

	// Token: 0x04000E68 RID: 3688
	private List<SGMenuNavigator.INPUTDIR> m_hCurrentCorrectCode = new List<SGMenuNavigator.INPUTDIR>();

	// Token: 0x0200035C RID: 860
	public enum HintID
	{
		// Token: 0x040026BD RID: 9917
		Numbers,
		// Token: 0x040026BE RID: 9918
		Dots,
		// Token: 0x040026BF RID: 9919
		Lines
	}
}
