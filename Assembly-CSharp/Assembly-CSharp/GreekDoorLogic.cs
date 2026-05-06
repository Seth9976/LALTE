using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000122 RID: 290
[RequireComponent(typeof(PuzzleView))]
public class GreekDoorLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000DD0 RID: 3536 RVA: 0x00067AAB File Offset: 0x00065CAB
	protected override bool WantsControllerAudio()
	{
		return false;
	}

	// Token: 0x06000DD1 RID: 3537 RVA: 0x00067AB0 File Offset: 0x00065CB0
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPuzzleView.GetMenuNavigator().SetCustomInputRepeatTime(0.4f, 0.05f);
		this.m_hPuzzleView.EnableConfirmRepeatMode();
		this.m_hWheelButtons = new List<GreekDoorLogic.WheelButton>();
		hSelectableObjects = new List<SelectableObject>();
		this.m_hConfirmButton = new GreekDoorLogic.ConfirmButton();
		this.m_hConfirmButton.hGameObject = this.confirmButton;
		if (this.m_hConfirmButton.hGameObject != null)
		{
			this.m_hConfirmButton.hSelectableObject = this.m_hConfirmButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hConfirmButton.hSelectableObject);
		for (int i = 0; i < this.wheelButtons.Length; i++)
		{
			GreekDoorLogic.WheelButton wheelButton = new GreekDoorLogic.WheelButton();
			wheelButton.hGameObject = this.wheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				wheelButton.hSelectableObject = wheelButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hWheelButtons.Add(wheelButton);
			hSelectableObjects.Add(wheelButton.hSelectableObject);
		}
		this.SnapWheelRotation();
	}

	// Token: 0x06000DD2 RID: 3538 RVA: 0x00067BD4 File Offset: 0x00065DD4
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		hNonBatchableObjects.AddRange(this.wheelButtonsInMaze);
		hNonBatchableObjects.AddRange(this.wheelButtonsInQuiz);
		for (int i = 0; i < 3; i++)
		{
			if (this.doorSymbolsInMaze[i] != null)
			{
				hNonBatchableObjects.Add(this.doorSymbolsInMaze[i].gameObject);
			}
			if (this.doorSymbolsInQuiz[i] != null)
			{
				hNonBatchableObjects.Add(this.doorSymbolsInQuiz[i].gameObject);
			}
		}
	}

	// Token: 0x06000DD3 RID: 3539 RVA: 0x00067C4C File Offset: 0x00065E4C
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_nLastWheelIndex = 0;
		this.m_hConfirmButton.bIsPushed = false;
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			GreekDoorLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				if (!bLoadState)
				{
					wheelButton.nCurrentStep = wheelButton.nInitialStep;
				}
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler((float)wheelButton.nCurrentStep * 22.5f, 0f, 0f);
			}
		}
		this.ApplyWheelRotationInScene();
	}

	// Token: 0x06000DD4 RID: 3540 RVA: 0x00067CE4 File Offset: 0x00065EE4
	private void ApplyWheelRotationInScene()
	{
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			GreekDoorLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (this.wheelButtonsInMaze[i] != null)
			{
				this.wheelButtonsInMaze[i].transform.localRotation = wheelButton.hGameObject.transform.localRotation;
			}
			if (this.wheelButtonsInQuiz[i] != null)
			{
				this.wheelButtonsInQuiz[i].transform.localRotation = wheelButton.hGameObject.transform.localRotation;
			}
		}
	}

	// Token: 0x06000DD5 RID: 3541 RVA: 0x00067D7C File Offset: 0x00065F7C
	public void SetSolution(List<int> hIssueIndices, List<string> hErrorCodesAsString)
	{
		for (int i = 0; i < hIssueIndices.Count; i++)
		{
			int num = hIssueIndices[i];
			if (this.doorSymbols[i] != null)
			{
				this.doorSymbols[i].sharedMesh = this.doorSymbolMeshes[num];
			}
			if (this.doorSymbolsInMaze[i] != null)
			{
				this.doorSymbolsInMaze[i].sharedMesh = this.doorSymbolMeshes[num];
			}
			if (this.doorSymbolsInQuiz[i] != null)
			{
				this.doorSymbolsInQuiz[i].sharedMesh = this.doorSymbolMeshes[num];
			}
			if (this.doorSymbolsPart02[i] != null)
			{
				this.doorSymbolsPart02[i].sharedMesh = this.doorSymbolPart02Meshes[num];
			}
			if (this.doorSymbolsInMazePart02[i] != null)
			{
				this.doorSymbolsInMazePart02[i].sharedMesh = this.doorSymbolPart02Meshes[num];
			}
			if (this.doorSymbolsInQuizPart02[i] != null)
			{
				this.doorSymbolsInQuizPart02[i].sharedMesh = this.doorSymbolPart02Meshes[num];
			}
		}
		this.m_hCurrentCorrectCode.Clear();
		for (int j = 0; j < hIssueIndices.Count; j++)
		{
			for (int k = 0; k < 3; k++)
			{
				this.m_hCurrentCorrectCode.Add(this.GetStepIndexFromHexCharacter(hErrorCodesAsString[hIssueIndices[j]][k]));
			}
		}
	}

	// Token: 0x06000DD6 RID: 3542 RVA: 0x00067ED4 File Offset: 0x000660D4
	private int GetStepIndexFromHexCharacter(char cHex)
	{
		switch (cHex)
		{
		case '0':
			return 0;
		case '1':
			return 1;
		case '2':
			return 2;
		case '3':
			return 3;
		case '4':
			return 4;
		case '5':
			return 5;
		case '6':
			return 6;
		case '7':
			return 7;
		case '8':
			return 8;
		case '9':
			return 9;
		case 'A':
			return 10;
		case 'B':
			return 11;
		case 'C':
			return 12;
		case 'D':
			return 13;
		case 'E':
			return 14;
		case 'F':
			return 15;
		}
		return -1;
	}

	// Token: 0x06000DD7 RID: 3543 RVA: 0x00067F70 File Offset: 0x00066170
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			GreekDoorLogic.GREEKLOCKSTATE greeklockstate = (GreekDoorLogic.GREEKLOCKSTATE)objectstate;
			for (int i = 0; i < greeklockstate.nWheelCount; i++)
			{
				this.m_hWheelButtons[i].nCurrentStep = greeklockstate.hCurrentSteps[i];
			}
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06000DD8 RID: 3544 RVA: 0x00067FCC File Offset: 0x000661CC
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		GreekDoorLogic.GREEKLOCKSTATE greeklockstate = new GreekDoorLogic.GREEKLOCKSTATE();
		greeklockstate.nWheelCount = this.m_hWheelButtons.Count;
		greeklockstate.hCurrentSteps.Clear();
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			GreekDoorLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			greeklockstate.hCurrentSteps.Add(wheelButton.nCurrentStep);
		}
		hSaveData.hObjectStates.Add(this, greeklockstate);
	}

	// Token: 0x06000DD9 RID: 3545 RVA: 0x0006803C File Offset: 0x0006623C
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			GreekDoorLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null && wheelButton.nCurrentStep != -1)
			{
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler((float)wheelButton.nCurrentStep * 22.5f, 0f, 0f);
			}
		}
		this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000DDA RID: 3546 RVA: 0x000680D3 File Offset: 0x000662D3
	public void OnPuzzleViewDeactivate()
	{
		this.ApplyWheelRotationInScene();
		base.SharedPuzzleViewDeactivate();
		this.m_nLastWheelIndex = 0;
		this.m_hConfirmButton.bIsPushed = false;
	}

	// Token: 0x06000DDB RID: 3547 RVA: 0x000680F4 File Offset: 0x000662F4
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
				GreekDoorLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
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

	// Token: 0x06000DDC RID: 3548 RVA: 0x00068214 File Offset: 0x00066414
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

	// Token: 0x06000DDD RID: 3549 RVA: 0x0006826C File Offset: 0x0006646C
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
			if (nInput == SGMenuNavigator.INPUTDIR.DOWN)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[this.m_nLastWheelIndex].hSelectableObject, false, false);
				return;
			}
			interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			return;
		}
		else
		{
			int selectedWheelIndex = this.GetSelectedWheelIndex(hSelection.gameObject);
			int num = selectedWheelIndex;
			int num2 = num / 3;
			int num3 = num % 3;
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.UP:
				if (num2 > 0)
				{
					num -= 3;
				}
				else
				{
					num = -1;
				}
				break;
			case SGMenuNavigator.INPUTDIR.RIGHT:
				if (num3 < 2)
				{
					num++;
				}
				break;
			case SGMenuNavigator.INPUTDIR.DOWN:
				if (num2 < 2)
				{
					num += 3;
				}
				break;
			case SGMenuNavigator.INPUTDIR.LEFT:
				if (num3 > 0)
				{
					num--;
				}
				break;
			}
			if (num == -1)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hConfirmButton.hSelectableObject, false, false);
				return;
			}
			if (num != selectedWheelIndex)
			{
				this.m_nLastWheelIndex = num;
				this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[num].hSelectableObject, false, false);
				return;
			}
			interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			return;
		}
	}

	// Token: 0x06000DDE RID: 3550 RVA: 0x00068400 File Offset: 0x00066600
	private void SnapWheelRotation()
	{
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			GreekDoorLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				Quaternion localRotation = wheelButton.hGameObject.transform.localRotation;
				float num;
				for (num = Vector3.SignedAngle(Vector3.up, localRotation * Vector3.up, Vector3.right); num < 0f; num += 360f)
				{
				}
				num -= (float)((int)(num / 360f) * 360);
				wheelButton.nCurrentStep = (int)((num + 1f) / 22.5f) % 16;
				if (wheelButton.nInitialStep == -1)
				{
					wheelButton.nInitialStep = wheelButton.nCurrentStep;
				}
				num = (float)wheelButton.nCurrentStep * 22.5f;
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(num, 0f, 0f);
			}
		}
	}

	// Token: 0x06000DDF RID: 3551 RVA: 0x000684F4 File Offset: 0x000666F4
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
					for (int i = 0; i < this.m_hWheelButtons.Count; i++)
					{
						if (this.m_hWheelButtons[i].nCurrentStep != this.m_hCurrentCorrectCode[i])
						{
							this.m_bSolved = false;
							break;
						}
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
				}
			}
		}
	}

	// Token: 0x04000F42 RID: 3906
	[HideInInspector]
	public GameObject[] wheelButtons = new GameObject[9];

	// Token: 0x04000F43 RID: 3907
	[HideInInspector]
	public ReactPreset wheelSpinPreset;

	// Token: 0x04000F44 RID: 3908
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x04000F45 RID: 3909
	[HideInInspector]
	public ReactPreset confirmPushPreset;

	// Token: 0x04000F46 RID: 3910
	[HideInInspector]
	public MeshFilter[] doorSymbols = new MeshFilter[3];

	// Token: 0x04000F47 RID: 3911
	[HideInInspector]
	public MeshFilter[] doorSymbolsInMaze = new MeshFilter[3];

	// Token: 0x04000F48 RID: 3912
	[HideInInspector]
	public MeshFilter[] doorSymbolsInQuiz = new MeshFilter[3];

	// Token: 0x04000F49 RID: 3913
	[HideInInspector]
	public MeshFilter[] doorSymbolsPart02 = new MeshFilter[3];

	// Token: 0x04000F4A RID: 3914
	[HideInInspector]
	public MeshFilter[] doorSymbolsInMazePart02 = new MeshFilter[3];

	// Token: 0x04000F4B RID: 3915
	[HideInInspector]
	public MeshFilter[] doorSymbolsInQuizPart02 = new MeshFilter[3];

	// Token: 0x04000F4C RID: 3916
	[HideInInspector]
	public Mesh[] doorSymbolMeshes = new Mesh[9];

	// Token: 0x04000F4D RID: 3917
	[HideInInspector]
	public Mesh[] doorSymbolPart02Meshes = new Mesh[9];

	// Token: 0x04000F4E RID: 3918
	[HideInInspector]
	public GameObject[] wheelButtonsInMaze = new GameObject[9];

	// Token: 0x04000F4F RID: 3919
	[HideInInspector]
	public GameObject[] wheelButtonsInQuiz = new GameObject[9];

	// Token: 0x04000F50 RID: 3920
	private int m_nLastWheelIndex;

	// Token: 0x04000F51 RID: 3921
	private bool m_bSnapWheelRotation;

	// Token: 0x04000F52 RID: 3922
	private GreekDoorLogic.ConfirmButton m_hConfirmButton;

	// Token: 0x04000F53 RID: 3923
	private List<GreekDoorLogic.WheelButton> m_hWheelButtons;

	// Token: 0x04000F54 RID: 3924
	private List<int> m_hCurrentCorrectCode = new List<int>();

	// Token: 0x02000375 RID: 885
	protected class WheelButton
	{
		// Token: 0x04002714 RID: 10004
		public const float STEPANGLE = 22.5f;

		// Token: 0x04002715 RID: 10005
		public int nCurrentStep = -1;

		// Token: 0x04002716 RID: 10006
		public int nInitialStep = -1;

		// Token: 0x04002717 RID: 10007
		public GameObject hGameObject;

		// Token: 0x04002718 RID: 10008
		public SelectableObject hSelectableObject;
	}

	// Token: 0x02000376 RID: 886
	protected class ConfirmButton
	{
		// Token: 0x04002719 RID: 10009
		public bool bIsPushed;

		// Token: 0x0400271A RID: 10010
		public GameObject hGameObject;

		// Token: 0x0400271B RID: 10011
		public SelectableObject hSelectableObject;
	}

	// Token: 0x02000377 RID: 887
	public class GREEKLOCKSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E20 RID: 7712 RVA: 0x000EE668 File Offset: 0x000EC868
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.nWheelCount = hBinaryReader.ReadInt32();
			this.hCurrentSteps.Clear();
			for (int i = 0; i < this.nWheelCount; i++)
			{
				this.hCurrentSteps.Add(hBinaryReader.ReadInt32());
			}
		}

		// Token: 0x06001E21 RID: 7713 RVA: 0x000EE6B0 File Offset: 0x000EC8B0
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.nWheelCount);
			for (int i = 0; i < this.nWheelCount; i++)
			{
				hBinaryWriter.Write(this.hCurrentSteps[i]);
			}
		}

		// Token: 0x0400271C RID: 10012
		public int nWheelCount;

		// Token: 0x0400271D RID: 10013
		public List<int> hCurrentSteps = new List<int>();
	}
}
