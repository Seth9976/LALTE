using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x0200012B RID: 299
[RequireComponent(typeof(PuzzleView))]
public class MapTubeLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000E57 RID: 3671 RVA: 0x0006DD98 File Offset: 0x0006BF98
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPuzzleView.GetMenuNavigator().SetCustomInputRepeatTime(0.4f, 0.05f);
		this.m_hPuzzleView.EnableConfirmRepeatMode();
		this.m_hWheelButtons = new List<MapTubeLogic.WheelButton>();
		hSelectableObjects = new List<SelectableObject>();
		this.m_hConfirmButton = new MapTubeLogic.ConfirmButton();
		this.m_hConfirmButton.hGameObject = this.confirmButton;
		if (this.m_hConfirmButton.hGameObject != null)
		{
			this.m_hConfirmButton.hSelectableObject = this.m_hConfirmButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hConfirmButton.hSelectableObject);
		for (int i = 0; i < this.wheelButtons.Length; i++)
		{
			MapTubeLogic.WheelButton wheelButton = new MapTubeLogic.WheelButton();
			wheelButton.hGameObject = this.wheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				wheelButton.hSelectableObject = wheelButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hWheelButtons.Add(wheelButton);
			hSelectableObjects.Add(wheelButton.hSelectableObject);
		}
		this.SnapWheelRotation();
		this.m_hCurrentHintTexts = new string[18];
		for (int j = 0; j < this.m_hCurrentHintTexts.Length; j++)
		{
			this.m_hCurrentHintTexts[j] = string.Empty;
		}
		this.m_hCurrentCorrectCode.Clear();
		for (int k = 0; k < this.correctCode.Length; k++)
		{
			this.m_hCurrentCorrectCode.Add((int)(this.correctCode[k] - '0'));
		}
	}

	// Token: 0x06000E58 RID: 3672 RVA: 0x0006DF24 File Offset: 0x0006C124
	public override void ApplyCustomSolution(string sCode)
	{
		this.correctCode = sCode;
		this.m_hCurrentCorrectCode.Clear();
		for (int i = 0; i < this.correctCode.Length; i++)
		{
			this.m_hCurrentCorrectCode.Add((int)(this.correctCode[i] - '0'));
		}
	}

	// Token: 0x06000E59 RID: 3673 RVA: 0x0006DF74 File Offset: 0x0006C174
	public override void RandomizeSolution()
	{
		if (this.tubeIndex != 0)
		{
			return;
		}
		if (this.tubeScripts.Count != 5 || this.tubeSolutions.Count != 5 || this.hintStamps.Count != 5 || this.hintDocuments.Count != 5)
		{
			return;
		}
		int num = global::UnityEngine.Random.Range(2, 5) * 5;
		this.tubeSolutions[0] = (num * 13).ToString("000");
		this.m_hCurrentHintTexts[0] = num.ToString();
		List<int> list = new List<int> { 55, 210, 425, 110, 315, 80, 130 };
		list.Shuffle<int>();
		int num2 = list[1] + list[3] + list[5];
		this.tubeSolutions[1] = num2.ToString("000");
		list[6] = global::UnityEngine.Random.Range(num2 + 10, 995) / 5 * 5 - list[5];
		for (int i = 0; i < 7; i++)
		{
			this.m_hCurrentHintTexts[1 + i] = list[i].ToString();
		}
		List<int> list2 = new List<int> { 50, 150, 195, 215, 330, 85, 400, 500, 60, 275 };
		for (int j = 0; j < 10; j++)
		{
			this.m_hCurrentHintTexts[8 + j] = list2[j].ToString();
		}
		List<int> list3 = new List<int>(5) { 0, 1, 2, 3, 4 };
		List<int> list4 = new List<int>(5) { 5, 6, 7, 8, 9 };
		list3.Shuffle<int>();
		list4.Shuffle<int>();
		List<int> list5 = new List<int>(10);
		list5.AddRange(list3);
		list5.AddRange(list4);
		if (this.hintDocuments[4] != null)
		{
			for (int k = 0; k < 10; k++)
			{
				DocumentAsset.DocumentContent documentContent = this.hintDocuments[4].FindDocumentContentForImage(this.hint05Buildings[k]);
				if (documentContent != null)
				{
					documentContent.SetOverrideImage(this.hint05Buildings[list5[k]]);
				}
			}
		}
		this.tubeSolutions[4] = (list2[list5.IndexOf(0)] + list2[list5.IndexOf(5)]).ToString("000");
		List<int> list6 = new List<int>(5) { 0, 1, 2, 3, 4 };
		list6.Shuffle<int>();
		for (int l = 0; l < 5; l++)
		{
			if (this.tubeScripts[list6[l]] != null)
			{
				this.tubeScripts[list6[l]].ApplyCustomSolution(this.tubeSolutions[l]);
			}
		}
		for (int m = 0; m < 5; m++)
		{
			if (!(this.hintDocuments[m] == null))
			{
				DocumentAsset documentAsset = this.hintDocuments[m];
				for (int n = 0; n < 5; n++)
				{
					DocumentAsset.DocumentContent documentContent2 = documentAsset.FindDocumentContentForImage(this.hintStamps[n]);
					if (documentContent2 != null)
					{
						documentContent2.SetOverrideImage(this.hintStamps[list6[m]]);
						break;
					}
				}
			}
		}
	}

	// Token: 0x06000E5A RID: 3674 RVA: 0x0006E37C File Offset: 0x0006C57C
	public string GetMapTubeHint(FuzzyLogic.GameplayTextID nID)
	{
		string text = string.Empty;
		switch (nID)
		{
		case FuzzyLogic.GameplayTextID.MapTubeHint01:
			text = this.m_hCurrentHintTexts[0];
			break;
		case FuzzyLogic.GameplayTextID.MapTubeHint02_01:
			text = this.m_hCurrentHintTexts[1];
			break;
		case FuzzyLogic.GameplayTextID.MapTubeHint02_02:
			text = this.m_hCurrentHintTexts[2];
			break;
		case FuzzyLogic.GameplayTextID.MapTubeHint02_03:
			text = this.m_hCurrentHintTexts[3];
			break;
		case FuzzyLogic.GameplayTextID.MapTubeHint02_04:
			text = this.m_hCurrentHintTexts[4];
			break;
		case FuzzyLogic.GameplayTextID.MapTubeHint02_05:
			text = this.m_hCurrentHintTexts[5];
			break;
		case FuzzyLogic.GameplayTextID.MapTubeHint02_06:
			text = this.m_hCurrentHintTexts[6];
			break;
		case FuzzyLogic.GameplayTextID.MapTubeHint02_07:
			text = this.m_hCurrentHintTexts[7];
			break;
		case FuzzyLogic.GameplayTextID.MapTubeHint05_01:
			text = this.m_hCurrentHintTexts[8];
			break;
		case FuzzyLogic.GameplayTextID.MapTubeHint05_02:
			text = this.m_hCurrentHintTexts[9];
			break;
		case FuzzyLogic.GameplayTextID.MapTubeHint05_03:
			text = this.m_hCurrentHintTexts[10];
			break;
		case FuzzyLogic.GameplayTextID.MapTubeHint05_04:
			text = this.m_hCurrentHintTexts[11];
			break;
		case FuzzyLogic.GameplayTextID.MapTubeHint05_05:
			text = this.m_hCurrentHintTexts[12];
			break;
		case FuzzyLogic.GameplayTextID.MapTubeHint05_06:
			text = this.m_hCurrentHintTexts[13];
			break;
		case FuzzyLogic.GameplayTextID.MapTubeHint05_07:
			text = this.m_hCurrentHintTexts[14];
			break;
		case FuzzyLogic.GameplayTextID.MapTubeHint05_08:
			text = this.m_hCurrentHintTexts[15];
			break;
		case FuzzyLogic.GameplayTextID.MapTubeHint05_09:
			text = this.m_hCurrentHintTexts[16];
			break;
		case FuzzyLogic.GameplayTextID.MapTubeHint05_10:
			text = this.m_hCurrentHintTexts[17];
			break;
		}
		return text;
	}

	// Token: 0x06000E5B RID: 3675 RVA: 0x0006E4C8 File Offset: 0x0006C6C8
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_hConfirmButton.bIsPushed = false;
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			MapTubeLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				if (!bLoadState)
				{
					wheelButton.nCurrentStep = wheelButton.nInitialStep;
				}
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, (float)wheelButton.nCurrentStep * 36f, 0f);
			}
		}
	}

	// Token: 0x06000E5C RID: 3676 RVA: 0x0006E554 File Offset: 0x0006C754
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			MapTubeLogic.PADLOCKSTATE padlockstate = (MapTubeLogic.PADLOCKSTATE)objectstate;
			for (int i = 0; i < padlockstate.nWheelCount; i++)
			{
				this.m_hWheelButtons[i].nCurrentStep = padlockstate.hCurrentSteps[i];
			}
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06000E5D RID: 3677 RVA: 0x0006E5B0 File Offset: 0x0006C7B0
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		MapTubeLogic.PADLOCKSTATE padlockstate = new MapTubeLogic.PADLOCKSTATE();
		padlockstate.nWheelCount = this.m_hWheelButtons.Count;
		padlockstate.hCurrentSteps.Clear();
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			MapTubeLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			padlockstate.hCurrentSteps.Add(wheelButton.nCurrentStep);
		}
		hSaveData.hObjectStates.Add(this, padlockstate);
	}

	// Token: 0x06000E5E RID: 3678 RVA: 0x0006E620 File Offset: 0x0006C820
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			MapTubeLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null && wheelButton.nCurrentStep != -1)
			{
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, (float)wheelButton.nCurrentStep * 36f, 0f);
			}
		}
		this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000E5F RID: 3679 RVA: 0x0006E6B7 File Offset: 0x0006C8B7
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.m_hConfirmButton.bIsPushed = false;
	}

	// Token: 0x06000E60 RID: 3680 RVA: 0x0006E6CC File Offset: 0x0006C8CC
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_hConfirmButton.bIsPushed)
		{
			return false;
		}
		if (this.m_hConfirmButton.hSelectableObject == hSelection)
		{
			if (this.m_hReactHandler.IsEventsFinished(this.m_hConfirmButton.hGameObject))
			{
				this.m_hConfirmButton.bIsPushed = true;
				if (this.confirmPushPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hConfirmButton.hGameObject, this.confirmPushPreset, 0f, false, false, false, false);
				}
				return true;
			}
		}
		else
		{
			int i = 0;
			while (i < this.m_hWheelButtons.Count)
			{
				MapTubeLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
				if (!(wheelButton.hSelectableObject != hSelection))
				{
					if (this.m_hReactHandler.IsEventsFinished(wheelButton.hGameObject))
					{
						this.m_bSnapWheelRotation = true;
						if (this.wheelSpinPreset != null)
						{
							this.m_hReactHandler.RequestEvents(wheelButton.hGameObject, this.wheelSpinPreset, 0f, false, false, false, false);
						}
						return true;
					}
					break;
				}
				else
				{
					i++;
				}
			}
		}
		return false;
	}

	// Token: 0x06000E61 RID: 3681 RVA: 0x0006E7EC File Offset: 0x0006C9EC
	private int GetSelectedWheelIndex(GameObject hSelectedObject)
	{
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			if (this.m_hWheelButtons[i].hGameObject != null && this.m_hWheelButtons[i].hGameObject == hSelectedObject)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000E62 RID: 3682 RVA: 0x0006E844 File Offset: 0x0006CA44
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_hConfirmButton.bIsPushed)
		{
			return;
		}
		if (!(hSelection != null))
		{
			this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[0].hSelectableObject, false, false);
			return;
		}
		if (this.m_hConfirmButton.hSelectableObject == hSelection)
		{
			if (nInput == SGMenuNavigator.INPUTDIR.DOWN || nInput == SGMenuNavigator.INPUTDIR.LEFT)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[2].hSelectableObject, false, false);
				return;
			}
			interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			return;
		}
		else
		{
			int selectedWheelIndex = this.GetSelectedWheelIndex(hSelection.gameObject);
			int num = selectedWheelIndex;
			if (nInput - SGMenuNavigator.INPUTDIR.UP > 1)
			{
				if (nInput - SGMenuNavigator.INPUTDIR.DOWN <= 1 && num > 0)
				{
					num--;
				}
			}
			else if (num < this.m_hWheelButtons.Count - 1)
			{
				num++;
			}
			else
			{
				num = -1;
			}
			if (num == -1)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hConfirmButton.hSelectableObject, false, false);
				return;
			}
			if (num != selectedWheelIndex)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[num].hSelectableObject, false, false);
				return;
			}
			interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			return;
		}
	}

	// Token: 0x06000E63 RID: 3683 RVA: 0x0006E9AC File Offset: 0x0006CBAC
	private void SnapWheelRotation()
	{
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			MapTubeLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				Quaternion localRotation = wheelButton.hGameObject.transform.localRotation;
				float num;
				for (num = Vector3.SignedAngle(Vector3.forward, localRotation * Vector3.forward, Vector3.up); num < 0f; num += 360f)
				{
				}
				num -= (float)((int)(num / 360f) * 360);
				wheelButton.nCurrentStep = (int)((num + 1f) / 36f) % 10;
				if (wheelButton.nInitialStep == -1)
				{
					wheelButton.nInitialStep = wheelButton.nCurrentStep;
				}
				num = (float)wheelButton.nCurrentStep * 36f;
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(0f, num, 0f);
			}
		}
	}

	// Token: 0x06000E64 RID: 3684 RVA: 0x0006EAA0 File Offset: 0x0006CCA0
	private int InvertRotationStep(int nStep)
	{
		int num = -1;
		switch (nStep)
		{
		case 0:
			num = 0;
			break;
		case 1:
			num = 9;
			break;
		case 2:
			num = 8;
			break;
		case 3:
			num = 7;
			break;
		case 4:
			num = 6;
			break;
		case 5:
			num = 5;
			break;
		case 6:
			num = 4;
			break;
		case 7:
			num = 3;
			break;
		case 8:
			num = 2;
			break;
		case 9:
			num = 1;
			break;
		}
		return num;
	}

	// Token: 0x06000E65 RID: 3685 RVA: 0x0006EB08 File Offset: 0x0006CD08
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime))
		{
			if (this.m_bSnapWheelRotation)
			{
				this.SnapWheelRotation();
				this.m_bSnapWheelRotation = false;
			}
			if ((!this.m_bSolved && !this.m_bFailed && this.m_hConfirmButton.bIsPushed) || SGFW.IsDebugSolveRequested())
			{
				this.m_bSolved = true;
				if (!SGFW.IsDebugSolveRequested())
				{
					if (this.m_hWheelButtons.Count == this.m_hCurrentCorrectCode.Count)
					{
						for (int i = 0; i < this.m_hWheelButtons.Count; i++)
						{
							MapTubeLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
							if (this.InvertRotationStep(wheelButton.nCurrentStep) != this.m_hCurrentCorrectCode[i])
							{
								this.m_bSolved = false;
							}
						}
					}
					else
					{
						this.m_bSolved = false;
					}
				}
				this.m_bFailed = !this.m_bSolved;
				base.OnSolutionAttempt();
				this.m_hPuzzleView.RequestSelection(null, false, false);
				if (this.m_bSolved)
				{
					for (int j = 0; j < this.solvedEvents.Count; j++)
					{
						PuzzleViewLogicShared.PuzzleSolutionEvent puzzleSolutionEvent = this.solvedEvents[j];
						if (puzzleSolutionEvent.hReactPreset != null)
						{
							this.m_hReactHandler.RequestEvents(puzzleSolutionEvent.hTarget, puzzleSolutionEvent.hReactPreset, 0f, false, false, false, false);
						}
					}
					return;
				}
				if (this.confirmRestorePreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hConfirmButton.hGameObject, this.confirmRestorePreset, 0f, false, false, false, false);
				}
			}
		}
	}

	// Token: 0x04000FEF RID: 4079
	[HideInInspector]
	public int tubeIndex;

	// Token: 0x04000FF0 RID: 4080
	[HideInInspector]
	public string correctCode = string.Empty;

	// Token: 0x04000FF1 RID: 4081
	[HideInInspector]
	public GameObject[] wheelButtons = new GameObject[3];

	// Token: 0x04000FF2 RID: 4082
	[HideInInspector]
	public ReactPreset wheelSpinPreset;

	// Token: 0x04000FF3 RID: 4083
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x04000FF4 RID: 4084
	[HideInInspector]
	public ReactPreset confirmPushPreset;

	// Token: 0x04000FF5 RID: 4085
	[HideInInspector]
	public ReactPreset confirmRestorePreset;

	// Token: 0x04000FF6 RID: 4086
	[HideInInspector]
	public List<MapTubeLogic> tubeScripts = new List<MapTubeLogic>();

	// Token: 0x04000FF7 RID: 4087
	[HideInInspector]
	public List<string> tubeSolutions = new List<string>();

	// Token: 0x04000FF8 RID: 4088
	[HideInInspector]
	public List<Texture2D> hintStamps = new List<Texture2D>();

	// Token: 0x04000FF9 RID: 4089
	[HideInInspector]
	public List<Texture2D> hint05Buildings = new List<Texture2D>();

	// Token: 0x04000FFA RID: 4090
	[HideInInspector]
	public List<DocumentAsset> hintDocuments = new List<DocumentAsset>();

	// Token: 0x04000FFB RID: 4091
	private bool m_bSnapWheelRotation;

	// Token: 0x04000FFC RID: 4092
	private MapTubeLogic.ConfirmButton m_hConfirmButton;

	// Token: 0x04000FFD RID: 4093
	private List<MapTubeLogic.WheelButton> m_hWheelButtons;

	// Token: 0x04000FFE RID: 4094
	private string[] m_hCurrentHintTexts;

	// Token: 0x04000FFF RID: 4095
	private List<int> m_hCurrentCorrectCode = new List<int>();

	// Token: 0x02000389 RID: 905
	protected class WheelButton
	{
		// Token: 0x04002762 RID: 10082
		public const float STEPANGLE = 36f;

		// Token: 0x04002763 RID: 10083
		public int nCurrentStep = -1;

		// Token: 0x04002764 RID: 10084
		public int nInitialStep = -1;

		// Token: 0x04002765 RID: 10085
		public GameObject hGameObject;

		// Token: 0x04002766 RID: 10086
		public SelectableObject hSelectableObject;
	}

	// Token: 0x0200038A RID: 906
	protected class ConfirmButton
	{
		// Token: 0x04002767 RID: 10087
		public bool bIsPushed;

		// Token: 0x04002768 RID: 10088
		public GameObject hGameObject;

		// Token: 0x04002769 RID: 10089
		public SelectableObject hSelectableObject;
	}

	// Token: 0x0200038B RID: 907
	public class PADLOCKSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E3E RID: 7742 RVA: 0x000EEAC8 File Offset: 0x000ECCC8
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.nWheelCount = hBinaryReader.ReadInt32();
			this.hCurrentSteps.Clear();
			for (int i = 0; i < this.nWheelCount; i++)
			{
				this.hCurrentSteps.Add(hBinaryReader.ReadInt32());
			}
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x000EEB10 File Offset: 0x000ECD10
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.nWheelCount);
			for (int i = 0; i < this.nWheelCount; i++)
			{
				hBinaryWriter.Write(this.hCurrentSteps[i]);
			}
		}

		// Token: 0x0400276A RID: 10090
		public int nWheelCount;

		// Token: 0x0400276B RID: 10091
		public List<int> hCurrentSteps = new List<int>();
	}
}
