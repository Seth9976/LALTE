using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x0200011B RID: 283
[RequireComponent(typeof(PuzzleView))]
public class ElementPanelLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000D62 RID: 3426 RVA: 0x000612CA File Offset: 0x0005F4CA
	protected override bool WantsControllerAudio()
	{
		return false;
	}

	// Token: 0x06000D63 RID: 3427 RVA: 0x000612D0 File Offset: 0x0005F4D0
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		levelLogic.OnInitCompleteCallback = (FuzzyLogic.InitCompleteCallback)Delegate.Combine(levelLogic.OnInitCompleteCallback, new FuzzyLogic.InitCompleteCallback(this.OnInitComplete));
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(3, 3);
		this.m_hPuzzleView.GetMenuNavigator().SetSelectionWrapMode(SGMenuNavigator.SelectionWrapMode.Clamp);
		this.m_hFlipButtons = new List<ElementPanelLogic.FlipButton>();
		hSelectableObjects = new List<SelectableObject>();
		for (int i = 0; i < this.flipButtons.Length; i++)
		{
			ElementPanelLogic.FlipButton flipButton = new ElementPanelLogic.FlipButton();
			flipButton.hFlipObject = this.flipButtons[i];
			if (flipButton.hFlipObject != null)
			{
				flipButton.hRotateObject = flipButton.hFlipObject.transform.GetChild(0).gameObject;
				flipButton.hSelectableObject = flipButton.hFlipObject.AddComponent<SelectableObject>();
			}
			this.m_hFlipButtons.Add(flipButton);
			hSelectableObjects.Add(flipButton.hSelectableObject);
		}
		this.m_hConfirmButton = new ElementPanelLogic.PushButton();
		this.m_hConfirmButton.hGameObject = this.confirmButton;
		if (this.m_hConfirmButton.hGameObject != null)
		{
			this.m_hConfirmButton.hSelectableObject = this.m_hConfirmButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hConfirmButton.hSelectableObject);
	}

	// Token: 0x06000D64 RID: 3428 RVA: 0x00061420 File Offset: 0x0005F620
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		hNonBatchableObjects.AddRange(this.flipButtons);
	}

	// Token: 0x06000D65 RID: 3429 RVA: 0x0006142E File Offset: 0x0005F62E
	private void OnInitComplete()
	{
		this.ApplyHintsInMemory();
	}

	// Token: 0x06000D66 RID: 3430 RVA: 0x00061438 File Offset: 0x0005F638
	public override void RandomizeSolution()
	{
		List<int> list = new List<int>();
		while (list.Count < 8)
		{
			int num = global::UnityEngine.Random.Range(0, 4);
			if (list.GetItemCount(num) < 3)
			{
				list.Add(num);
			}
		}
		this.m_hCurrentCorrectCode.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			this.m_hCurrentCorrectCode.Add(ElementPanelLogic.FlipButton.STATE.Fire + list[i]);
		}
		if (this.hintDocument != null)
		{
			for (int j = 0; j < 4; j++)
			{
				DocumentAsset.DocumentContent documentContent = this.hintDocument.FindDocumentContentForImage(this.hintTextures[j]);
				switch (j)
				{
				case 0:
					documentContent.SetOverrideImage(this.hintTextures[list[0]]);
					break;
				case 1:
					documentContent.SetOverrideImage(this.hintTextures[list[2]]);
					break;
				case 2:
					documentContent.SetOverrideImage(this.hintTextures[list[5]]);
					break;
				case 3:
					documentContent.SetOverrideImage(this.hintTextures[list[7]]);
					break;
				}
			}
		}
		if (this.hintsInScene.Count == 4)
		{
			for (int k = 0; k < 4; k++)
			{
				if (!(this.hintsInScene[k] == null))
				{
					switch (k)
					{
					case 0:
						this.hintsInScene[k].sharedMesh = this.hintMeshes[list[1] * 4 + global::UnityEngine.Random.Range(0, 4)];
						break;
					case 1:
						this.hintsInScene[k].sharedMesh = this.hintMeshes[list[3] * 4 + global::UnityEngine.Random.Range(0, 4)];
						break;
					case 2:
						this.hintsInScene[k].sharedMesh = this.hintMeshes[list[4] * 4 + global::UnityEngine.Random.Range(0, 4)];
						break;
					case 3:
						this.hintsInScene[k].sharedMesh = this.hintMeshes[list[6] * 4 + global::UnityEngine.Random.Range(0, 4)];
						break;
					}
				}
			}
		}
		this.ApplyHintsInMemory();
	}

	// Token: 0x06000D67 RID: 3431 RVA: 0x00061680 File Offset: 0x0005F880
	private void ApplyHintsInMemory()
	{
		Interact interact;
		if (this.hintsInMemoryPrefab != null && InteractHandler.Instance.GetDynamicInteractFromPrefab(this.hintsInMemoryPrefab, out interact))
		{
			ElementPanelMemory component = interact.GetComponent<ElementPanelMemory>();
			if (component != null && component.hintsInMemory.Count == this.hintsInScene.Count)
			{
				for (int i = 0; i < component.hintsInMemory.Count; i++)
				{
					if (!(this.hintsInScene[i] == null) && !(component.hintsInMemory[i] == null))
					{
						component.hintsInMemory[i].sharedMesh = this.hintsInScene[i].sharedMesh;
					}
				}
			}
		}
	}

	// Token: 0x06000D68 RID: 3432 RVA: 0x00061740 File Offset: 0x0005F940
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_bConfirmIsPushed = false;
		if (!bLoadState)
		{
			bool flag = this.hingeObjectsInScene.Count == this.m_hFlipButtons.Count && this.buttonObjectsInScene.Count == this.m_hFlipButtons.Count;
			for (int i = 0; i < this.m_hFlipButtons.Count; i++)
			{
				this.m_hFlipButtons[i].nState = ElementPanelLogic.FlipButton.STATE.Fire;
				if (flag)
				{
					if (this.hingeObjectsInScene[i] != null)
					{
						this.hingeObjectsInScene[i].localRotation = Quaternion.identity;
					}
					if (this.buttonObjectsInScene[i] != null)
					{
						this.buttonObjectsInScene[i].localRotation = Quaternion.identity;
					}
				}
			}
		}
	}

	// Token: 0x06000D69 RID: 3433 RVA: 0x00061814 File Offset: 0x0005FA14
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			ElementPanelLogic.ELEMENTPANELSTATE elementpanelstate = (ElementPanelLogic.ELEMENTPANELSTATE)objectstate;
			bool flag = this.hingeObjectsInScene.Count == this.m_hFlipButtons.Count && this.buttonObjectsInScene.Count == this.m_hFlipButtons.Count;
			for (int i = 0; i < this.m_hFlipButtons.Count; i++)
			{
				this.m_hFlipButtons[i].nState = ElementPanelLogic.FlipButton.STATE.Fire + elementpanelstate.hButtonState[i];
				if (flag && this.hingeObjectsInScene[i] != null)
				{
					this.hingeObjectsInScene[i].localRotation = elementpanelstate.hHingeInSceneRotation[i];
				}
				if (flag && this.buttonObjectsInScene[i] != null)
				{
					this.buttonObjectsInScene[i].localRotation = elementpanelstate.hButtonInSceneRotation[i];
				}
			}
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06000D6A RID: 3434 RVA: 0x0006191C File Offset: 0x0005FB1C
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		ElementPanelLogic.ELEMENTPANELSTATE elementpanelstate = new ElementPanelLogic.ELEMENTPANELSTATE();
		bool flag = this.hingeObjectsInScene.Count == this.m_hFlipButtons.Count && this.buttonObjectsInScene.Count == this.m_hFlipButtons.Count;
		for (int i = 0; i < this.m_hFlipButtons.Count; i++)
		{
			elementpanelstate.hButtonState.Add((int)this.m_hFlipButtons[i].nState);
			if (flag && this.hingeObjectsInScene[i] != null)
			{
				elementpanelstate.hHingeInSceneRotation.Add(this.hingeObjectsInScene[i].localRotation);
			}
			else
			{
				elementpanelstate.hHingeInSceneRotation.Add(Quaternion.identity);
			}
			if (flag && this.buttonObjectsInScene[i] != null)
			{
				elementpanelstate.hButtonInSceneRotation.Add(this.buttonObjectsInScene[i].localRotation);
			}
			else
			{
				elementpanelstate.hButtonInSceneRotation.Add(Quaternion.identity);
			}
		}
		hSaveData.hObjectStates.Add(this, elementpanelstate);
	}

	// Token: 0x06000D6B RID: 3435 RVA: 0x00061A34 File Offset: 0x0005FC34
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_bConfirmIsPushed = false;
		for (int i = 0; i < this.m_hFlipButtons.Count; i++)
		{
			ElementPanelLogic.FlipButton flipButton = this.m_hFlipButtons[i];
			switch (this.m_hFlipButtons[i].nState)
			{
			case ElementPanelLogic.FlipButton.STATE.Air:
				if (this.flipPreset != null)
				{
					this.m_hReactHandler.RequestEvents(flipButton.hFlipObject, this.flipPreset, this.flipPreset.GetTotalDuration(), false, false, true, false);
				}
				break;
			case ElementPanelLogic.FlipButton.STATE.Earth:
				if (this.flipPreset != null)
				{
					this.m_hReactHandler.RequestEvents(flipButton.hFlipObject, this.flipPreset, this.flipPreset.GetTotalDuration(), false, false, true, false);
				}
				if (this.rotateInvPreset != null)
				{
					this.m_hReactHandler.RequestEvents(flipButton.hRotateObject, this.rotateInvPreset, this.rotateInvPreset.GetTotalDuration(), false, false, true, false);
				}
				break;
			case ElementPanelLogic.FlipButton.STATE.Water:
				if (this.flipPreset != null)
				{
					this.m_hReactHandler.RequestEvents(flipButton.hFlipObject, this.flipPreset, this.flipPreset.GetTotalDuration(), false, false, true, false);
				}
				if (this.rotateInvPreset != null)
				{
					this.m_hReactHandler.RequestEvents(flipButton.hRotateObject, this.rotateInvPreset, this.rotateInvPreset.GetTotalDuration(), false, false, true, false);
				}
				if (this.flipPreset != null)
				{
					this.m_hReactHandler.RequestEvents(flipButton.hFlipObject, this.flipPreset, this.flipPreset.GetTotalDuration(), false, false, true, false);
				}
				break;
			}
		}
		this.m_hPuzzleView.GetMenuNavigator().SetSelectedIndex(0);
		this.m_hPuzzleView.RequestSelection(this.m_hFlipButtons[0].hSelectableObject, true, true);
	}

	// Token: 0x06000D6C RID: 3436 RVA: 0x00061C1C File Offset: 0x0005FE1C
	public void OnPuzzleViewDeactivate()
	{
		if (this.hingeObjectsInScene.Count == this.m_hFlipButtons.Count && this.buttonObjectsInScene.Count == this.m_hFlipButtons.Count)
		{
			for (int i = 0; i < this.m_hFlipButtons.Count; i++)
			{
				if (this.hingeObjectsInScene[i] != null)
				{
					this.hingeObjectsInScene[i].localRotation = this.m_hFlipButtons[i].hFlipObject.transform.localRotation;
				}
				if (this.buttonObjectsInScene[i] != null)
				{
					this.buttonObjectsInScene[i].localRotation = this.m_hFlipButtons[i].hRotateObject.transform.localRotation;
				}
			}
		}
		base.SharedPuzzleViewDeactivate();
	}

	// Token: 0x06000D6D RID: 3437 RVA: 0x00061D04 File Offset: 0x0005FF04
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_bConfirmIsPushed)
		{
			return false;
		}
		int selectedIndex = this.m_hPuzzleView.GetMenuNavigator().GetSelectedIndex();
		if (selectedIndex == 4)
		{
			if (this.m_hReactHandler.IsEventsFinished(this.m_hConfirmButton.hGameObject))
			{
				this.m_bConfirmIsPushed = true;
				if (this.pushPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hConfirmButton.hGameObject, this.pushPreset, 0f, false, false, false, false);
				}
				return true;
			}
		}
		else
		{
			int num = ((selectedIndex > 4) ? (selectedIndex - 1) : selectedIndex);
			ElementPanelLogic.FlipButton flipButton = this.m_hFlipButtons[num];
			if (this.m_hReactHandler.IsEventsFinished(flipButton.hFlipObject) && this.m_hReactHandler.IsEventsFinished(flipButton.hRotateObject))
			{
				switch (flipButton.nState)
				{
				case ElementPanelLogic.FlipButton.STATE.Fire:
					flipButton.nState = ElementPanelLogic.FlipButton.STATE.Air;
					if (this.flipPreset != null)
					{
						this.m_hReactHandler.RequestEvents(flipButton.hFlipObject, this.flipPreset, 0f, false, false, false, false);
					}
					break;
				case ElementPanelLogic.FlipButton.STATE.Air:
					flipButton.nState = ElementPanelLogic.FlipButton.STATE.Earth;
					if (this.rotateInvPreset != null)
					{
						this.m_hReactHandler.RequestEvents(flipButton.hRotateObject, this.rotateInvPreset, 0f, false, false, false, false);
					}
					break;
				case ElementPanelLogic.FlipButton.STATE.Earth:
					flipButton.nState = ElementPanelLogic.FlipButton.STATE.Water;
					if (this.flipPreset != null)
					{
						this.m_hReactHandler.RequestEvents(flipButton.hFlipObject, this.flipPreset, 0f, false, false, false, false);
					}
					break;
				case ElementPanelLogic.FlipButton.STATE.Water:
					flipButton.nState = ElementPanelLogic.FlipButton.STATE.Fire;
					if (this.rotatePreset != null)
					{
						this.m_hReactHandler.RequestEvents(flipButton.hRotateObject, this.rotatePreset, 0f, false, false, false, false);
					}
					break;
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000D6E RID: 3438 RVA: 0x00061EEC File Offset: 0x000600EC
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmIsPushed)
		{
			return;
		}
		if (!(hSelection != null))
		{
			this.m_hPuzzleView.RequestSelection(this.m_hFlipButtons[0].hSelectableObject, false, false);
			return;
		}
		int selectedButtonIndex = this.GetSelectedButtonIndex(hSelection.gameObject);
		int selectedIndex = this.m_hPuzzleView.GetMenuNavigator().GetSelectedIndex();
		if (selectedIndex == selectedButtonIndex)
		{
			interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			return;
		}
		if (selectedIndex == 4)
		{
			this.m_hPuzzleView.RequestSelection(this.m_hConfirmButton.hSelectableObject, false, false);
			return;
		}
		int num = ((selectedIndex > 4) ? (selectedIndex - 1) : selectedIndex);
		this.m_hPuzzleView.RequestSelection(this.m_hFlipButtons[num].hSelectableObject, false, false);
	}

	// Token: 0x06000D6F RID: 3439 RVA: 0x00061FD8 File Offset: 0x000601D8
	private int GetSelectedButtonIndex(GameObject hSelectedObject)
	{
		if (this.m_hConfirmButton.hGameObject == hSelectedObject)
		{
			return 4;
		}
		int i = 0;
		while (i < this.m_hFlipButtons.Count)
		{
			if (this.m_hFlipButtons[i].hFlipObject != null && this.m_hFlipButtons[i].hFlipObject == hSelectedObject)
			{
				if (i <= 3)
				{
					return i;
				}
				return i + 1;
			}
			else
			{
				i++;
			}
		}
		return -1;
	}

	// Token: 0x06000D70 RID: 3440 RVA: 0x00062050 File Offset: 0x00060250
	private bool CheckSolution()
	{
		int num = 0;
		for (int i = 0; i < this.m_hFlipButtons.Count; i++)
		{
			if (this.m_hFlipButtons[i].nState == this.m_hCurrentCorrectCode[i])
			{
				num++;
			}
		}
		return num == this.m_hCurrentCorrectCode.Count;
	}

	// Token: 0x06000D71 RID: 3441 RVA: 0x000620A8 File Offset: 0x000602A8
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime) && ((!this.m_bSolved && !this.m_bFailed && this.m_bConfirmIsPushed) || SGFW.IsDebugSolveRequested()))
		{
			this.m_bSolved = this.CheckSolution() || SGFW.IsDebugSolveRequested();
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

	// Token: 0x04000EAD RID: 3757
	[HideInInspector]
	public GameObject[] flipButtons = new GameObject[8];

	// Token: 0x04000EAE RID: 3758
	[HideInInspector]
	public ReactPreset flipPreset;

	// Token: 0x04000EAF RID: 3759
	[HideInInspector]
	public ReactPreset rotatePreset;

	// Token: 0x04000EB0 RID: 3760
	[HideInInspector]
	public ReactPreset rotateInvPreset;

	// Token: 0x04000EB1 RID: 3761
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x04000EB2 RID: 3762
	[HideInInspector]
	public ReactPreset pushPreset;

	// Token: 0x04000EB3 RID: 3763
	[HideInInspector]
	public DocumentAsset hintDocument;

	// Token: 0x04000EB4 RID: 3764
	[HideInInspector]
	public List<Texture2D> hintTextures = new List<Texture2D>();

	// Token: 0x04000EB5 RID: 3765
	[HideInInspector]
	public List<MeshFilter> hintsInScene = new List<MeshFilter>();

	// Token: 0x04000EB6 RID: 3766
	[HideInInspector]
	public List<Mesh> hintMeshes = new List<Mesh>();

	// Token: 0x04000EB7 RID: 3767
	[HideInInspector]
	public GameObject hintsInMemoryPrefab;

	// Token: 0x04000EB8 RID: 3768
	[HideInInspector]
	public List<Transform> hingeObjectsInScene = new List<Transform>();

	// Token: 0x04000EB9 RID: 3769
	[HideInInspector]
	public List<Transform> buttonObjectsInScene = new List<Transform>();

	// Token: 0x04000EBA RID: 3770
	private bool m_bConfirmIsPushed;

	// Token: 0x04000EBB RID: 3771
	private ElementPanelLogic.PushButton m_hConfirmButton;

	// Token: 0x04000EBC RID: 3772
	private List<ElementPanelLogic.FlipButton> m_hFlipButtons;

	// Token: 0x04000EBD RID: 3773
	private List<ElementPanelLogic.FlipButton.STATE> m_hCurrentCorrectCode = new List<ElementPanelLogic.FlipButton.STATE>();

	// Token: 0x02000366 RID: 870
	private class PushButton
	{
		// Token: 0x040026DA RID: 9946
		public GameObject hGameObject;

		// Token: 0x040026DB RID: 9947
		public SelectableObject hSelectableObject;
	}

	// Token: 0x02000367 RID: 871
	private class FlipButton
	{
		// Token: 0x040026DC RID: 9948
		public ElementPanelLogic.FlipButton.STATE nState;

		// Token: 0x040026DD RID: 9949
		public GameObject hFlipObject;

		// Token: 0x040026DE RID: 9950
		public GameObject hRotateObject;

		// Token: 0x040026DF RID: 9951
		public SelectableObject hSelectableObject;

		// Token: 0x02000519 RID: 1305
		public enum STATE
		{
			// Token: 0x04002F8C RID: 12172
			Fire,
			// Token: 0x04002F8D RID: 12173
			Air,
			// Token: 0x04002F8E RID: 12174
			Earth,
			// Token: 0x04002F8F RID: 12175
			Water
		}
	}

	// Token: 0x02000368 RID: 872
	public class ELEMENTPANELSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E0C RID: 7692 RVA: 0x000EE2E8 File Offset: 0x000EC4E8
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			int num = hBinaryReader.ReadInt32();
			this.hButtonState.Clear();
			this.hButtonState.Capacity = num;
			for (int i = 0; i < num; i++)
			{
				int num2 = hBinaryReader.ReadInt32();
				this.hButtonState.Add(num2);
			}
			int num3 = hBinaryReader.ReadInt32();
			this.hHingeInSceneRotation.Clear();
			this.hHingeInSceneRotation.Capacity = num3;
			for (int j = 0; j < num3; j++)
			{
				Quaternion quaternion = hBinaryReader.ReadQuaternion();
				this.hHingeInSceneRotation.Add(quaternion);
			}
			int num4 = hBinaryReader.ReadInt32();
			this.hButtonInSceneRotation.Clear();
			this.hButtonInSceneRotation.Capacity = num4;
			for (int k = 0; k < num4; k++)
			{
				Quaternion quaternion2 = hBinaryReader.ReadQuaternion();
				this.hButtonInSceneRotation.Add(quaternion2);
			}
		}

		// Token: 0x06001E0D RID: 7693 RVA: 0x000EE3BC File Offset: 0x000EC5BC
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			int count = this.hButtonState.Count;
			hBinaryWriter.Write(count);
			for (int i = 0; i < count; i++)
			{
				hBinaryWriter.Write(this.hButtonState[i]);
			}
			int count2 = this.hHingeInSceneRotation.Count;
			hBinaryWriter.Write(count2);
			for (int j = 0; j < count2; j++)
			{
				hBinaryWriter.Write(this.hHingeInSceneRotation[j]);
			}
			int count3 = this.hButtonInSceneRotation.Count;
			hBinaryWriter.Write(count3);
			for (int k = 0; k < count3; k++)
			{
				hBinaryWriter.Write(this.hButtonInSceneRotation[k]);
			}
		}

		// Token: 0x040026E0 RID: 9952
		public List<int> hButtonState = new List<int>();

		// Token: 0x040026E1 RID: 9953
		public List<Quaternion> hHingeInSceneRotation = new List<Quaternion>();

		// Token: 0x040026E2 RID: 9954
		public List<Quaternion> hButtonInSceneRotation = new List<Quaternion>();
	}
}
