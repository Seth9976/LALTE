using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200013F RID: 319
[RequireComponent(typeof(PuzzleView))]
public class PrintKeyLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000F6E RID: 3950 RVA: 0x0007B327 File Offset: 0x00079527
	protected override bool WantsControllerAudio()
	{
		return false;
	}

	// Token: 0x06000F6F RID: 3951 RVA: 0x0007B32C File Offset: 0x0007952C
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPushButtons = new List<PrintKeyLogic.PushButton>();
		hSelectableObjects = new List<SelectableObject>();
		for (int i = 0; i < this.pushButtons.Length; i++)
		{
			PrintKeyLogic.PushButton pushButton = new PrintKeyLogic.PushButton();
			pushButton.hGameObject = this.pushButtons[i];
			if (pushButton.hGameObject != null)
			{
				pushButton.hSelectableObject = pushButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hPushButtons.Add(pushButton);
			hSelectableObjects.Add(pushButton.hSelectableObject);
		}
		this.m_hCapsButton = new PrintKeyLogic.PushButton();
		this.m_hCapsButton.hGameObject = this.capsButton;
		if (this.m_hCapsButton.hGameObject != null)
		{
			this.m_hCapsButton.hSelectableObject = this.m_hCapsButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hCapsButton.hSelectableObject);
		this.m_hPrintButton = new PrintKeyLogic.PushButton();
		this.m_hPrintButton.hGameObject = this.printButton;
		if (this.m_hPrintButton.hGameObject != null)
		{
			this.m_hPrintButton.hSelectableObject = this.m_hPrintButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hPrintButton.hSelectableObject);
		for (int j = 0; j < 3; j++)
		{
			SGTransitionData sgtransitionData = new SGTransitionData();
			if (this.hintObjectsInScene[j] != null)
			{
				sgtransitionData.CopyFromTransform(this.hintObjectsInScene[j].transform);
			}
			this.m_hHintObjectInitialTransforms.Add(sgtransitionData);
		}
		for (int k = 0; k < this.correctCode.Count; k++)
		{
			this.m_hCorrectIndices.Add(k);
		}
	}

	// Token: 0x06000F70 RID: 3952 RVA: 0x0007B4E8 File Offset: 0x000796E8
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		switch (this.deviceID)
		{
		case PrintKeyLogic.DeviceID.ThreePaintings:
			hNonBatchableObjects.AddRange(this.hintObjectsInScene);
			return;
		case PrintKeyLogic.DeviceID.FourStatues:
			break;
		case PrintKeyLogic.DeviceID.Diorama:
		{
			for (int i = 0; i < 4; i++)
			{
				if (this.dioramaNumbers[i] != null)
				{
					hNonBatchableObjects.Add(this.dioramaNumbers[i].gameObject);
				}
				if (this.dioramaNumbersInScene[i] != null)
				{
					hNonBatchableObjects.Add(this.dioramaNumbersInScene[i].gameObject);
				}
			}
			break;
		}
		default:
			return;
		}
	}

	// Token: 0x06000F71 RID: 3953 RVA: 0x0007B570 File Offset: 0x00079770
	public override void RandomizeSolution()
	{
		this.m_hCorrectIndices.Clear();
		switch (this.deviceID)
		{
		case PrintKeyLogic.DeviceID.ThreePaintings:
		{
			for (int i = 0; i < this.correctCode.Count; i++)
			{
				this.m_hCorrectIndices.Add(i);
			}
			if (this.hintObjectsInScene.Length == this.correctCode.Count)
			{
				this.m_hCorrectIndices.Shuffle<int>();
				for (int j = 0; j < 3; j++)
				{
					this.m_hHintObjectInitialTransforms[j].CopyToTransform(this.hintObjectsInScene[this.m_hCorrectIndices[j]].transform);
				}
				if (this.hintInteract != null)
				{
					Interact.DIALOG dialog = this.hintInteract.hDialogs[0];
					string text = string.Format(this.hintDialogText, this.hintObjectTexts[this.m_hCorrectIndices[2]], this.hintObjectTexts[this.m_hCorrectIndices[1]], this.hintObjectTexts[this.m_hCorrectIndices[0]]);
					text = text.Replace("“", PosterPuzzle.PRINT_POSTER_START_QUOTE);
					text = text.Replace("”", PosterPuzzle.PRINT_POSTER_END_QUOTE);
					dialog.hTexts[0].sText = text;
					return;
				}
			}
			break;
		}
		case PrintKeyLogic.DeviceID.FourStatues:
		{
			List<int> list = new List<int> { 0, 1, 2 };
			list.Shuffle<int>();
			for (int k = 0; k < 3; k++)
			{
				switch (list[k])
				{
				case 0:
					this.m_hCorrectIndices.Add(0);
					this.m_hCorrectIndices.Add(1);
					break;
				case 1:
					this.m_hCorrectIndices.Add(2);
					this.m_hCorrectIndices.Add(3);
					break;
				case 2:
					this.m_hCorrectIndices.Add(4);
					this.m_hCorrectIndices.Add(5);
					break;
				}
			}
			for (int l = 0; l < 4; l++)
			{
				if (this.statueInteractsInScene[l] != null)
				{
					string text2 = this.ReplaceStatueHintNumbers(this.statueInteractTexts[l]);
					for (int m = 0; m < 3; m++)
					{
						switch (list[m])
						{
						case 0:
							text2 = text2.Replace("?", (m + 1).ToString());
							break;
						case 1:
							text2 = text2.Replace("!", (m + 1).ToString());
							break;
						case 2:
							text2 = text2.Replace("#", (m + 1).ToString());
							break;
						}
					}
					text2 = text2.Replace("“", PosterPuzzle.PRINT_POSTER_START_QUOTE);
					text2 = text2.Replace("”", PosterPuzzle.PRINT_POSTER_END_QUOTE);
					this.statueInteractsInScene[l].hDialogs[0].hTexts[0].sText = text2;
				}
			}
			return;
		}
		case PrintKeyLogic.DeviceID.Diorama:
		{
			for (int n = 0; n < this.correctCode.Count; n++)
			{
				this.m_hCorrectIndices.Add(n);
			}
			if (this.dioramaNumbers.Length == this.correctCode.Count)
			{
				this.m_hCorrectIndices.Shuffle<int>();
				for (int num = 0; num < 4; num++)
				{
					if (this.dioramaNumbers[num] != null)
					{
						this.dioramaNumbers[num].sharedMesh = this.dioramaPossibleMeshes[num * 4 + this.m_hCorrectIndices[num]];
					}
					if (this.dioramaNumbersInScene[num] != null)
					{
						this.dioramaNumbersInScene[num].sharedMesh = this.dioramaPossibleMeshes[num * 4 + this.m_hCorrectIndices[num]];
					}
				}
			}
			break;
		}
		default:
			return;
		}
	}

	// Token: 0x06000F72 RID: 3954 RVA: 0x0007B930 File Offset: 0x00079B30
	private string ReplaceStatueHintNumbers(string sText)
	{
		string text = sText;
		for (int i = 0; i < 3; i++)
		{
			switch (i)
			{
			case 0:
				text = text.Replace("1", "?");
				break;
			case 1:
				text = text.Replace("2", "!");
				break;
			case 2:
				text = text.Replace("3", "#");
				break;
			}
		}
		return text;
	}

	// Token: 0x06000F73 RID: 3955 RVA: 0x0007B997 File Offset: 0x00079B97
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_nConfirmCount = 0;
		this.m_nCorrectCount = 0;
		this.m_bCapsIsPushed = false;
		this.m_bPrintIsPushed = false;
	}

	// Token: 0x06000F74 RID: 3956 RVA: 0x0007B9BB File Offset: 0x00079BBB
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000F75 RID: 3957 RVA: 0x0007B9BD File Offset: 0x00079BBD
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000F76 RID: 3958 RVA: 0x0007B9C0 File Offset: 0x00079BC0
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_nConfirmCount = 0;
		this.m_nCorrectCount = 0;
		this.m_bCapsIsPushed = false;
		this.m_bPrintIsPushed = false;
		this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000F77 RID: 3959 RVA: 0x0007BA0D File Offset: 0x00079C0D
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
	}

	// Token: 0x06000F78 RID: 3960 RVA: 0x0007BA18 File Offset: 0x00079C18
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_bPrintIsPushed)
		{
			return false;
		}
		if (hSelection == this.m_hCapsButton.hSelectableObject)
		{
			if (this.m_hReactHandler.IsEventsFinished(this.m_hCapsButton.hGameObject))
			{
				if (!this.m_bCapsIsPushed)
				{
					this.m_bCapsIsPushed = true;
					if (this.capsPushPreset != null)
					{
						this.m_hReactHandler.RequestEvents(this.m_hCapsButton.hGameObject, this.capsPushPreset, 0f, false, false, false, false);
					}
				}
				else
				{
					this.m_bCapsIsPushed = false;
					if (this.capsReleasePreset != null)
					{
						this.m_hReactHandler.RequestEvents(this.m_hCapsButton.hGameObject, this.capsReleasePreset, 0f, false, false, false, false);
					}
				}
			}
		}
		else if (hSelection == this.m_hPrintButton.hSelectableObject)
		{
			if (this.m_hReactHandler.IsEventsFinished(this.m_hPrintButton.hGameObject))
			{
				this.m_bPrintIsPushed = true;
				if (this.printPushPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hPrintButton.hGameObject, this.printPushPreset, 0f, false, true, false, false);
				}
			}
		}
		else
		{
			for (int i = 0; i < this.m_hPushButtons.Count; i++)
			{
				PrintKeyLogic.PushButton pushButton = this.m_hPushButtons[i];
				if (!(pushButton.hSelectableObject != hSelection))
				{
					if (this.m_hReactHandler.IsEventsFinished(pushButton.hGameObject))
					{
						if (this.pushPreset != null)
						{
							this.m_hReactHandler.RequestEvents(pushButton.hGameObject, this.pushPreset, 0f, false, true, false, false);
						}
						if (this.m_nConfirmCount < this.correctCode.Count)
						{
							if (this.deviceID == PrintKeyLogic.DeviceID.Diorama)
							{
								if (this.correctCode[this.m_hCorrectIndices.IndexOf(this.m_nConfirmCount)].correctKey == pushButton.hGameObject && this.correctCode[this.m_hCorrectIndices.IndexOf(this.m_nConfirmCount)].capsRequired == this.m_bCapsIsPushed)
								{
									this.m_nCorrectCount++;
								}
							}
							else if (this.correctCode[this.m_hCorrectIndices[this.m_nConfirmCount]].correctKey == pushButton.hGameObject && this.correctCode[this.m_hCorrectIndices[this.m_nConfirmCount]].capsRequired == this.m_bCapsIsPushed)
							{
								this.m_nCorrectCount++;
							}
						}
						this.m_nConfirmCount++;
					}
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000F79 RID: 3961 RVA: 0x0007BCF8 File Offset: 0x00079EF8
	private int GetButtonIndex(GameObject hObject)
	{
		for (int i = 0; i < this.pushButtons.Length; i++)
		{
			if (this.pushButtons[i] != null && this.pushButtons[i] == hObject)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000F7A RID: 3962 RVA: 0x0007BD3C File Offset: 0x00079F3C
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bPrintIsPushed)
		{
			return;
		}
		if (!(hSelection != null))
		{
			this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[0].hSelectableObject, false, false);
			return;
		}
		if (hSelection == this.m_hCapsButton.hSelectableObject)
		{
			int num = -1;
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.UP:
				if (this.m_nPrevButtonIndex == 1)
				{
					num = this.m_nPrevButtonIndex;
				}
				else
				{
					num = 0;
				}
				break;
			case SGMenuNavigator.INPUTDIR.RIGHT:
				num = 13;
				break;
			case SGMenuNavigator.INPUTDIR.DOWN:
				if (this.m_nPrevButtonIndex == 23)
				{
					num = this.m_nPrevButtonIndex;
				}
				else
				{
					num = 22;
				}
				break;
			}
			if (num != -1)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[num].hSelectableObject, false, false);
				return;
			}
			interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			return;
		}
		else if (hSelection == this.m_hPrintButton.hSelectableObject)
		{
			int num2 = -1;
			if (nInput != SGMenuNavigator.INPUTDIR.UP)
			{
				if (nInput == SGMenuNavigator.INPUTDIR.LEFT)
				{
					if (this.m_nPrevButtonIndex == 31)
					{
						num2 = this.m_nPrevButtonIndex;
					}
					else
					{
						num2 = 20;
					}
				}
			}
			else
			{
				num2 = 10;
			}
			if (num2 != -1)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[num2].hSelectableObject, false, false);
				return;
			}
			interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			return;
		}
		else
		{
			int buttonIndex = this.GetButtonIndex(hSelection.gameObject);
			int num3 = buttonIndex;
			int num4 = num3 / 11;
			int num5 = num3 % 11;
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.UP:
				if (num4 > 0)
				{
					num3 -= 11;
				}
				break;
			case SGMenuNavigator.INPUTDIR.RIGHT:
				if (num5 < 10)
				{
					num3++;
				}
				break;
			case SGMenuNavigator.INPUTDIR.DOWN:
				if (num4 < 2)
				{
					num3 += 11;
				}
				break;
			case SGMenuNavigator.INPUTDIR.LEFT:
				if (num5 > 0)
				{
					num3--;
				}
				break;
			}
			if (num3 == buttonIndex)
			{
				interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				return;
			}
			this.m_nPrevButtonIndex = buttonIndex;
			if (num3 - 11 <= 1)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hCapsButton.hSelectableObject, false, false);
				return;
			}
			if (num3 != 21 && num3 != 32)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hPushButtons[num3].hSelectableObject, false, false);
				return;
			}
			this.m_hPuzzleView.RequestSelection(this.m_hPrintButton.hSelectableObject, false, false);
			return;
		}
	}

	// Token: 0x06000F7B RID: 3963 RVA: 0x0007BFD8 File Offset: 0x0007A1D8
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime) && ((!this.m_bSolved && !this.m_bFailed && this.m_bPrintIsPushed) || SGFW.IsDebugSolveRequested()))
		{
			this.m_bSolved = (this.m_nCorrectCount == this.correctCode.Count && this.m_nCorrectCount == this.m_nConfirmCount) || SGFW.IsDebugSolveRequested();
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

	// Token: 0x04001164 RID: 4452
	[HideInInspector]
	public PrintKeyLogic.DeviceID deviceID;

	// Token: 0x04001165 RID: 4453
	[HideInInspector]
	public GameObject[] pushButtons = new GameObject[33];

	// Token: 0x04001166 RID: 4454
	[HideInInspector]
	public GameObject capsButton;

	// Token: 0x04001167 RID: 4455
	[HideInInspector]
	public GameObject printButton;

	// Token: 0x04001168 RID: 4456
	[HideInInspector]
	public ReactPreset pushPreset;

	// Token: 0x04001169 RID: 4457
	[HideInInspector]
	public ReactPreset capsPushPreset;

	// Token: 0x0400116A RID: 4458
	[HideInInspector]
	public ReactPreset capsReleasePreset;

	// Token: 0x0400116B RID: 4459
	[HideInInspector]
	public ReactPreset printPushPreset;

	// Token: 0x0400116C RID: 4460
	[HideInInspector]
	public List<PrintKeyLogic.CodeDesc> correctCode = new List<PrintKeyLogic.CodeDesc>();

	// Token: 0x0400116D RID: 4461
	[HideInInspector]
	public Interact hintInteract;

	// Token: 0x0400116E RID: 4462
	[HideInInspector]
	[TextArea(4, 4)]
	public string hintDialogText = "“{0}\n{1}\n{2}”";

	// Token: 0x0400116F RID: 4463
	[HideInInspector]
	public string[] hintObjectTexts = new string[] { "MMXIV", "MCMLXIII", "MDCCCXLVII" };

	// Token: 0x04001170 RID: 4464
	[HideInInspector]
	public GameObject[] hintObjectsInScene = new GameObject[3];

	// Token: 0x04001171 RID: 4465
	[HideInInspector]
	public Interact[] statueInteractsInScene = new Interact[4];

	// Token: 0x04001172 RID: 4466
	[HideInInspector]
	public string[] statueInteractTexts = new string[]
	{
		string.Empty,
		string.Empty,
		string.Empty,
		string.Empty
	};

	// Token: 0x04001173 RID: 4467
	[HideInInspector]
	public MeshFilter[] dioramaNumbers = new MeshFilter[4];

	// Token: 0x04001174 RID: 4468
	[HideInInspector]
	public MeshFilter[] dioramaNumbersInScene = new MeshFilter[4];

	// Token: 0x04001175 RID: 4469
	[HideInInspector]
	public Mesh[] dioramaPossibleMeshes = new Mesh[16];

	// Token: 0x04001176 RID: 4470
	private int m_nConfirmCount;

	// Token: 0x04001177 RID: 4471
	private int m_nCorrectCount;

	// Token: 0x04001178 RID: 4472
	private List<int> m_hCorrectIndices = new List<int>();

	// Token: 0x04001179 RID: 4473
	private bool m_bCapsIsPushed;

	// Token: 0x0400117A RID: 4474
	private bool m_bPrintIsPushed;

	// Token: 0x0400117B RID: 4475
	private int m_nPrevButtonIndex = -1;

	// Token: 0x0400117C RID: 4476
	private PrintKeyLogic.PushButton m_hCapsButton;

	// Token: 0x0400117D RID: 4477
	private PrintKeyLogic.PushButton m_hPrintButton;

	// Token: 0x0400117E RID: 4478
	private List<PrintKeyLogic.PushButton> m_hPushButtons;

	// Token: 0x0400117F RID: 4479
	private List<SGTransitionData> m_hHintObjectInitialTransforms = new List<SGTransitionData>();

	// Token: 0x020003B2 RID: 946
	public enum DeviceID
	{
		// Token: 0x040027F4 RID: 10228
		ThreePaintings,
		// Token: 0x040027F5 RID: 10229
		FourStatues,
		// Token: 0x040027F6 RID: 10230
		Diorama
	}

	// Token: 0x020003B3 RID: 947
	[Serializable]
	public class CodeDesc
	{
		// Token: 0x040027F7 RID: 10231
		public bool capsRequired;

		// Token: 0x040027F8 RID: 10232
		public GameObject correctKey;
	}

	// Token: 0x020003B4 RID: 948
	protected class PushButton
	{
		// Token: 0x040027F9 RID: 10233
		public GameObject hGameObject;

		// Token: 0x040027FA RID: 10234
		public SelectableObject hSelectableObject;
	}
}
