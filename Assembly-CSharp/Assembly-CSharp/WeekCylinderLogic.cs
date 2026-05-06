using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000149 RID: 329
[RequireComponent(typeof(PuzzleView))]
public class WeekCylinderLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x0600100B RID: 4107 RVA: 0x00082070 File Offset: 0x00080270
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPuzzleView.GetMenuNavigator().SetCustomInputRepeatTime(0.4f, 0.05f);
		this.m_hPuzzleView.EnableConfirmRepeatMode();
		this.m_hWheelButtons = new List<WeekCylinderLogic.WheelButton>();
		hSelectableObjects = new List<SelectableObject>();
		this.m_hConfirmButton = new WeekCylinderLogic.ConfirmButton();
		this.m_hConfirmButton.hGameObject = this.confirmButton;
		if (this.m_hConfirmButton.hGameObject != null)
		{
			this.m_hConfirmButton.hSelectableObject = this.m_hConfirmButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hConfirmButton.hSelectableObject);
		for (int i = 0; i < this.wheelButtons.Length; i++)
		{
			WeekCylinderLogic.WheelButton wheelButton = new WeekCylinderLogic.WheelButton();
			wheelButton.hGameObject = this.wheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				wheelButton.hSelectableObject = wheelButton.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hWheelButtons.Add(wheelButton);
			hSelectableObjects.Add(wheelButton.hSelectableObject);
		}
		if (this.hintInteract != null)
		{
			Interact interact = this.hintInteract;
			interact.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(interact.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBegin));
		}
		this.m_hCurrentCorrectCode.Clear();
		for (int j = 0; j < this.correctCode.Length; j++)
		{
			this.m_hCurrentCorrectCode.Add((int)(this.correctCode[j] - '0'));
		}
		this.SnapWheelRotation();
	}

	// Token: 0x0600100C RID: 4108 RVA: 0x00082204 File Offset: 0x00080404
	private void OnInteractBegin(Interact hInteract)
	{
		if (this.m_bPuzzleCanBeSolved)
		{
			return;
		}
		List<int> list = new List<int>(7);
		for (int i = 0; i < this.correctCode.Length; i++)
		{
			list.Add(i);
		}
		bool flag = false;
		List<int> list2 = new List<int>(this.correctCode.Length);
		while (!flag)
		{
			PuzzleViewLogicShared.GetValidatedScramble(this.correctCode.Length, list, ref list2, 1);
			int num = 0;
			for (int j = 0; j < this.m_hWheelButtons.Count; j++)
			{
				if (this.m_hWheelButtons[j].nCurrentStep == list2[j])
				{
					num++;
				}
			}
			flag = num < 3;
		}
		this.m_hCurrentCorrectCode.Clear();
		for (int k = 0; k < this.correctCode.Length; k++)
		{
			this.m_hCurrentCorrectCode.Add(list2[k]);
		}
		this.ScrambleHintDocuments();
		this.m_bPuzzleCanBeSolved = true;
	}

	// Token: 0x0600100D RID: 4109 RVA: 0x000822F4 File Offset: 0x000804F4
	private void ScrambleHintDocuments()
	{
		List<DocumentAsset> list = new List<DocumentAsset>();
		for (int i = 0; i < this.correctCode.Length; i++)
		{
			list.Add(this.hintDocuments[this.m_hCurrentCorrectCode[i]]);
		}
		if (this.hintInteract != null && this.hintInteract.hDialogs.Count > 0)
		{
			for (int j = 0; j < this.hintInteract.hDialogs.Count; j++)
			{
				Interact.DIALOG dialog = this.hintInteract.hDialogs[j];
				if (dialog.nTextMode == Interact.DIALOG.TEXTMODE.Document)
				{
					for (int k = 0; k < Mathf.Min(dialog.hDocuments.Count, list.Count); k++)
					{
						dialog.hDocuments[k].hDocumentAsset = list[k];
					}
					return;
				}
			}
		}
	}

	// Token: 0x0600100E RID: 4110 RVA: 0x000823D0 File Offset: 0x000805D0
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_hConfirmButton.bIsPushed = false;
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			WeekCylinderLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				if (!bLoadState)
				{
					wheelButton.nCurrentStep = wheelButton.nInitialStep;
				}
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler((float)wheelButton.nCurrentStep * 51.42857f, 0f, 0f);
			}
		}
		if (!bLoadState)
		{
			this.m_bPuzzleCanBeSolved = false;
		}
	}

	// Token: 0x0600100F RID: 4111 RVA: 0x00082468 File Offset: 0x00080668
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			WeekCylinderLogic.WEEKCYLINDERSTATE weekcylinderstate = (WeekCylinderLogic.WEEKCYLINDERSTATE)objectstate;
			this.m_bPuzzleCanBeSolved = weekcylinderstate.bPuzzleCanBeSolved;
			for (int i = 0; i < this.m_hWheelButtons.Count; i++)
			{
				this.m_hWheelButtons[i].nCurrentStep = weekcylinderstate.hCurrentSteps[i];
			}
			this.m_hCurrentCorrectCode.Clear();
			for (int j = 0; j < weekcylinderstate.nCorrectCodeLength; j++)
			{
				this.m_hCurrentCorrectCode.Add(weekcylinderstate.hCurrentCorrectCode[j]);
			}
			if (this.m_bPuzzleCanBeSolved)
			{
				this.ScrambleHintDocuments();
			}
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06001010 RID: 4112 RVA: 0x00082518 File Offset: 0x00080718
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		WeekCylinderLogic.WEEKCYLINDERSTATE weekcylinderstate = new WeekCylinderLogic.WEEKCYLINDERSTATE();
		weekcylinderstate.bPuzzleCanBeSolved = this.m_bPuzzleCanBeSolved;
		weekcylinderstate.hCurrentSteps.Clear();
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			WeekCylinderLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			weekcylinderstate.hCurrentSteps.Add(wheelButton.nCurrentStep);
		}
		weekcylinderstate.nCorrectCodeLength = this.m_hCurrentCorrectCode.Count;
		for (int j = 0; j < weekcylinderstate.nCorrectCodeLength; j++)
		{
			weekcylinderstate.hCurrentCorrectCode.Add(this.m_hCurrentCorrectCode[j]);
		}
		hSaveData.hObjectStates.Add(this, weekcylinderstate);
	}

	// Token: 0x06001011 RID: 4113 RVA: 0x000825BC File Offset: 0x000807BC
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			WeekCylinderLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null && wheelButton.nCurrentStep != -1)
			{
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler((float)wheelButton.nCurrentStep * 51.42857f, 0f, 0f);
			}
		}
		this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06001012 RID: 4114 RVA: 0x00082653 File Offset: 0x00080853
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.m_hConfirmButton.bIsPushed = false;
	}

	// Token: 0x06001013 RID: 4115 RVA: 0x00082668 File Offset: 0x00080868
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
				WeekCylinderLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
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

	// Token: 0x06001014 RID: 4116 RVA: 0x00082788 File Offset: 0x00080988
	private int GetSelectedWheelIndex(GameObject hSelectedObject)
	{
		for (int i = 0; i < this.wheelButtons.Length; i++)
		{
			if (this.wheelButtons[i] != null && this.wheelButtons[i] == hSelectedObject)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06001015 RID: 4117 RVA: 0x000827CC File Offset: 0x000809CC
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
			if (nInput == SGMenuNavigator.INPUTDIR.LEFT)
			{
				this.m_hPuzzleView.RequestSelection(this.m_hWheelButtons[this.m_hWheelButtons.Count - 1].hSelectableObject, false, false);
				return;
			}
			interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			return;
		}
		else
		{
			int selectedWheelIndex = this.GetSelectedWheelIndex(hSelection.gameObject);
			int num = selectedWheelIndex;
			if (nInput != SGMenuNavigator.INPUTDIR.RIGHT)
			{
				if (nInput == SGMenuNavigator.INPUTDIR.LEFT && num > 0)
				{
					num--;
				}
			}
			else if (num < this.wheelButtons.Length - 1)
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

	// Token: 0x06001016 RID: 4118 RVA: 0x00082938 File Offset: 0x00080B38
	private void SnapWheelRotation()
	{
		for (int i = 0; i < this.m_hWheelButtons.Count; i++)
		{
			WeekCylinderLogic.WheelButton wheelButton = this.m_hWheelButtons[i];
			if (wheelButton.hGameObject != null)
			{
				Quaternion localRotation = wheelButton.hGameObject.transform.localRotation;
				float num;
				for (num = Vector3.SignedAngle(Vector3.up, localRotation * Vector3.up, Vector3.right); num < 0f; num += 360f)
				{
				}
				num -= (float)((int)(num / 360f) * 360);
				wheelButton.nCurrentStep = (int)((num + 1f) / 51.42857f) % 7;
				if (wheelButton.nInitialStep == -1)
				{
					wheelButton.nInitialStep = wheelButton.nCurrentStep;
				}
				num = (float)wheelButton.nCurrentStep * 51.42857f;
				wheelButton.hGameObject.transform.localRotation = Quaternion.Euler(num, 0f, 0f);
			}
		}
	}

	// Token: 0x06001017 RID: 4119 RVA: 0x00082A28 File Offset: 0x00080C28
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
				this.m_bSolved = this.m_bPuzzleCanBeSolved || SGFW.IsDebugSolveRequested();
				if (!SGFW.IsDebugSolveRequested())
				{
					if (this.m_hWheelButtons.Count == this.m_hCurrentCorrectCode.Count)
					{
						for (int i = 0; i < this.m_hWheelButtons.Count; i++)
						{
							if (this.m_hWheelButtons[i].nCurrentStep != this.m_hCurrentCorrectCode[i])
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

	// Token: 0x04001242 RID: 4674
	[HideInInspector]
	public GameObject[] wheelButtons = new GameObject[7];

	// Token: 0x04001243 RID: 4675
	[HideInInspector]
	public ReactPreset wheelSpinPreset;

	// Token: 0x04001244 RID: 4676
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x04001245 RID: 4677
	[HideInInspector]
	public ReactPreset confirmPushPreset;

	// Token: 0x04001246 RID: 4678
	[HideInInspector]
	public ReactPreset confirmRestorePreset;

	// Token: 0x04001247 RID: 4679
	[HideInInspector]
	public string correctCode = "0123456";

	// Token: 0x04001248 RID: 4680
	[HideInInspector]
	public Interact hintInteract;

	// Token: 0x04001249 RID: 4681
	[HideInInspector]
	public DocumentAsset[] hintDocuments = new DocumentAsset[7];

	// Token: 0x0400124A RID: 4682
	private bool m_bSnapWheelRotation;

	// Token: 0x0400124B RID: 4683
	private WeekCylinderLogic.ConfirmButton m_hConfirmButton;

	// Token: 0x0400124C RID: 4684
	private List<WeekCylinderLogic.WheelButton> m_hWheelButtons;

	// Token: 0x0400124D RID: 4685
	private bool m_bPuzzleCanBeSolved;

	// Token: 0x0400124E RID: 4686
	private List<int> m_hCurrentCorrectCode = new List<int>();

	// Token: 0x020003C8 RID: 968
	protected class WheelButton
	{
		// Token: 0x04002841 RID: 10305
		public const float STEPANGLE = 51.42857f;

		// Token: 0x04002842 RID: 10306
		public int nCurrentStep = -1;

		// Token: 0x04002843 RID: 10307
		public int nInitialStep = -1;

		// Token: 0x04002844 RID: 10308
		public GameObject hGameObject;

		// Token: 0x04002845 RID: 10309
		public SelectableObject hSelectableObject;
	}

	// Token: 0x020003C9 RID: 969
	protected class ConfirmButton
	{
		// Token: 0x04002846 RID: 10310
		public bool bIsPushed;

		// Token: 0x04002847 RID: 10311
		public GameObject hGameObject;

		// Token: 0x04002848 RID: 10312
		public SelectableObject hSelectableObject;
	}

	// Token: 0x020003CA RID: 970
	public class WEEKCYLINDERSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E90 RID: 7824 RVA: 0x000EF368 File Offset: 0x000ED568
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.bPuzzleCanBeSolved = hBinaryReader.ReadBoolean();
			this.hCurrentSteps.Clear();
			for (int i = 0; i < 7; i++)
			{
				this.hCurrentSteps.Add(hBinaryReader.ReadInt32());
			}
			this.hCurrentCorrectCode.Clear();
			this.nCorrectCodeLength = hBinaryReader.ReadInt32();
			for (int j = 0; j < this.nCorrectCodeLength; j++)
			{
				this.hCurrentCorrectCode.Add(hBinaryReader.ReadInt32());
			}
		}

		// Token: 0x06001E91 RID: 7825 RVA: 0x000EF3E4 File Offset: 0x000ED5E4
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.bPuzzleCanBeSolved);
			for (int i = 0; i < 7; i++)
			{
				hBinaryWriter.Write(this.hCurrentSteps[i]);
			}
			hBinaryWriter.Write(this.nCorrectCodeLength);
			for (int j = 0; j < this.nCorrectCodeLength; j++)
			{
				hBinaryWriter.Write(this.hCurrentCorrectCode[j]);
			}
		}

		// Token: 0x04002849 RID: 10313
		public bool bPuzzleCanBeSolved;

		// Token: 0x0400284A RID: 10314
		public List<int> hCurrentSteps = new List<int>();

		// Token: 0x0400284B RID: 10315
		public int nCorrectCodeLength;

		// Token: 0x0400284C RID: 10316
		public List<int> hCurrentCorrectCode = new List<int>();
	}
}
