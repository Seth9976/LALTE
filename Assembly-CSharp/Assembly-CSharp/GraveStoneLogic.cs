using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000121 RID: 289
[RequireComponent(typeof(PuzzleView))]
public class GraveStoneLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000DBC RID: 3516 RVA: 0x000667C1 File Offset: 0x000649C1
	protected override bool WantsControllerAudio()
	{
		return false;
	}

	// Token: 0x06000DBD RID: 3517 RVA: 0x000667C4 File Offset: 0x000649C4
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		if (this.inventoryInteract != null && this.useItemInteract != null)
		{
			this.inventoryInteract.SetOverrideUseItemInteract(this.useItemInteract);
			Interact interact = this.inventoryInteract;
			interact.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(interact.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
			Interact interact2 = this.useItemInteract;
			interact2.OnRequiredItemCallback = (Interact.RequiredItemCallback)Delegate.Combine(interact2.OnRequiredItemCallback, new Interact.RequiredItemCallback(this.OnUseRequiredItem));
			Interact interact3 = this.useItemInteract;
			interact3.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(interact3.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
			for (int i = 0; i < this.useItemInteract.hDialogs.Count; i++)
			{
				if (this.useItemInteract.hDialogs[i].sDesc.CompareTo("Inventory Screen") == 0)
				{
					this.m_hAddRemoveItemEvents = this.useItemInteract.hDialogs[i].hEventLists[0].hEvents;
					break;
				}
			}
		}
		this.m_hGraveStoneSlots = new List<GraveStoneLogic.GraveStoneSlot>();
		hSelectableObjects = new List<SelectableObject>();
		this.m_hConfirmButton = new GraveStoneLogic.ConfirmButton();
		this.m_hConfirmButton.hGameObject = this.confirmButton;
		if (this.m_hConfirmButton.hGameObject != null)
		{
			this.m_hConfirmButton.hSelectableObject = this.m_hConfirmButton.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(this.m_hConfirmButton.hSelectableObject);
		for (int j = 0; j < this.graveStoneSlots.Length; j++)
		{
			GraveStoneLogic.GraveStoneSlot graveStoneSlot = new GraveStoneLogic.GraveStoneSlot();
			graveStoneSlot.hGameObject = this.graveStoneSlots[j];
			if (graveStoneSlot.hGameObject != null)
			{
				graveStoneSlot.hSelectableObject = graveStoneSlot.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hGraveStoneSlots.Add(graveStoneSlot);
			hSelectableObjects.Add(graveStoneSlot.hSelectableObject);
		}
		this.m_hGraveStoneSlabs = new List<GraveStoneLogic.GraveStoneSlab>();
		this.m_hSlabInRoomInitialTransforms = new List<SGTransitionData>();
		this.m_hSlabInQuizInitialTransforms = new List<SGTransitionData>();
		for (int k = 0; k < this.graveStoneSlabs.Length; k++)
		{
			GraveStoneLogic.GraveStoneSlab graveStoneSlab = new GraveStoneLogic.GraveStoneSlab();
			graveStoneSlab.hGameObject = this.graveStoneSlabs[k];
			if (graveStoneSlab.hGameObject != null)
			{
				graveStoneSlab.hSelectableObject = graveStoneSlab.hGameObject.AddComponent<SelectableObject>();
				graveStoneSlab.hSelectableObject.Init(null);
				graveStoneSlab.hGameObject.GetComponentsInChildren<Renderer>(true, graveStoneSlab.hRenderers);
			}
			this.m_hGraveStoneSlabs.Add(graveStoneSlab);
			SGTransitionData sgtransitionData = new SGTransitionData();
			if (this.slabObjectInRoom[k] != null)
			{
				sgtransitionData.CopyFromTransform(this.slabObjectInRoom[k].transform);
			}
			this.m_hSlabInRoomInitialTransforms.Add(sgtransitionData);
			SGTransitionData sgtransitionData2 = new SGTransitionData();
			if (this.slabObjectInQuiz[k] != null)
			{
				sgtransitionData2.CopyFromTransform(this.slabObjectInQuiz[k].transform);
			}
			this.m_hSlabInQuizInitialTransforms.Add(sgtransitionData2);
		}
		this.m_hGraveStoneItems = new List<InventoryItem>(this.graveStoneItems);
	}

	// Token: 0x06000DBE RID: 3518 RVA: 0x00066AEB File Offset: 0x00064CEB
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		hNonBatchableObjects.AddRange(this.slabObjectInRoom);
		hNonBatchableObjects.AddRange(this.slabObjectInQuiz);
	}

	// Token: 0x06000DBF RID: 3519 RVA: 0x00066B08 File Offset: 0x00064D08
	private void OnUseRequiredItem(InventoryItem hItem)
	{
		if (this.m_nSelectedSlotIndex != -1)
		{
			GraveStoneLogic.GraveStoneSlot graveStoneSlot = this.m_hGraveStoneSlots[this.m_nSelectedSlotIndex];
			graveStoneSlot.nSlabIndex = this.m_hGraveStoneItems.IndexOf(hItem);
			if (graveStoneSlot.nSlabIndex != -1)
			{
				GraveStoneLogic.GraveStoneSlab graveStoneSlab = this.m_hGraveStoneSlabs[graveStoneSlot.nSlabIndex];
				for (int i = 0; i < graveStoneSlab.hRenderers.Count; i++)
				{
					graveStoneSlab.hRenderers[i].enabled = true;
				}
				graveStoneSlab.hGameObject.transform.localPosition = graveStoneSlot.hGameObject.transform.localPosition;
				if (this.placeSlabPresets.Length != 0)
				{
					int num = this.placeSlabPresets.Length;
					int num2 = global::UnityEngine.Random.Range(0, num);
					while (num2 == this.m_nLastPlaceSlabPresetIndex && num > 1)
					{
						num2 = global::UnityEngine.Random.Range(0, num);
					}
					this.m_hReactHandler.RequestEvents(graveStoneSlab.hGameObject, this.placeSlabPresets[num2], 0f, false, true, false, false);
					this.m_hReactHandler.UpdateEvents(0f);
					this.m_nLastPlaceSlabPresetIndex = num2;
				}
				if (this.m_hAddRemoveItemEvents != null)
				{
					graveStoneSlot.nAction = GraveStoneLogic.GraveStoneSlot.ACTION.Place;
				}
			}
		}
	}

	// Token: 0x06000DC0 RID: 3520 RVA: 0x00066C2C File Offset: 0x00064E2C
	private void OnInteractComplete(Interact hInteract)
	{
		if (hInteract == this.inventoryInteract)
		{
			if (this.m_nSelectedSlotIndex != -1)
			{
				InventoryItem inventoryItem;
				bool flag = InteractHandler.Instance.IsUseItemInteractPending(out inventoryItem);
				GraveStoneLogic.GraveStoneSlot graveStoneSlot = this.m_hGraveStoneSlots[this.m_nSelectedSlotIndex];
				if (!flag || !this.m_hGraveStoneItems.Contains(inventoryItem))
				{
					this.m_bSkipInventoryIntro = true;
					this.m_nPendingSelectIndex = this.m_nSelectedSlotIndex;
					this.m_nSelectedSlotIndex = -1;
					SGFW.GameLogic.LevelLogic.RequestPuzzleView(this.m_hPuzzleView);
					return;
				}
			}
		}
		else if (this.m_nSelectedSlotIndex != -1)
		{
			GraveStoneLogic.GraveStoneSlot graveStoneSlot2 = this.m_hGraveStoneSlots[this.m_nSelectedSlotIndex];
			GraveStoneLogic.GraveStoneSlot.ACTION nAction = graveStoneSlot2.nAction;
			if (nAction == GraveStoneLogic.GraveStoneSlot.ACTION.Take)
			{
				this.m_hAddRemoveItemEvents.Clear();
				this.m_nPendingSelectIndex = this.m_nSelectedSlotIndex;
				this.m_nSelectedSlotIndex = -1;
				graveStoneSlot2.nAction = GraveStoneLogic.GraveStoneSlot.ACTION.None;
				SGFW.GameLogic.LevelLogic.RequestPuzzleView(this.m_hPuzzleView);
				return;
			}
			if (nAction != GraveStoneLogic.GraveStoneSlot.ACTION.Place)
			{
				return;
			}
			this.m_bSkipInventoryIntro = true;
			SGFW.GameLogic.LevelLogic.RequestPuzzleView(this.m_hPuzzleView);
		}
	}

	// Token: 0x06000DC1 RID: 3521 RVA: 0x00066D38 File Offset: 0x00064F38
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_bSkipInventoryIntro = false;
		this.m_hConfirmButton.bIsPushed = false;
		this.m_nLastSlotIndex = -1;
		this.m_nSelectedSlotIndex = -1;
		this.m_nPendingSelectIndex = -1;
		this.m_hAddRemoveItemEvents.Clear();
		for (int i = 0; i < this.m_hGraveStoneSlabs.Count; i++)
		{
			GraveStoneLogic.GraveStoneSlab graveStoneSlab = this.m_hGraveStoneSlabs[i];
			for (int j = 0; j < graveStoneSlab.hRenderers.Count; j++)
			{
				graveStoneSlab.hRenderers[j].enabled = false;
			}
			if (graveStoneSlab.hSelectableObject != null)
			{
				graveStoneSlab.hSelectableObject.OnReset();
			}
		}
		for (int k = 0; k < this.m_hGraveStoneSlots.Count; k++)
		{
			GraveStoneLogic.GraveStoneSlot graveStoneSlot = this.m_hGraveStoneSlots[k];
			graveStoneSlot.nAction = GraveStoneLogic.GraveStoneSlot.ACTION.None;
			if (graveStoneSlot.hSelectableObject != null)
			{
				graveStoneSlot.hSelectableObject.OnReset();
			}
			if (this.slabObjectInRoom[k] != null)
			{
				this.slabObjectInRoom[k].SetActive(false);
			}
			if (this.slabObjectInQuiz[k] != null)
			{
				this.slabObjectInQuiz[k].SetActive(false);
			}
			if (!bLoadState)
			{
				graveStoneSlot.nSlabIndex = -1;
			}
			else if (graveStoneSlot.nSlabIndex != -1)
			{
				GraveStoneLogic.GraveStoneSlab graveStoneSlab2 = this.m_hGraveStoneSlabs[graveStoneSlot.nSlabIndex];
				for (int l = 0; l < graveStoneSlab2.hRenderers.Count; l++)
				{
					graveStoneSlab2.hRenderers[l].enabled = true;
				}
				graveStoneSlab2.hGameObject.transform.localPosition = graveStoneSlot.hGameObject.transform.localPosition;
				GameObject gameObject = this.slabObjectInRoom[graveStoneSlot.nSlabIndex];
				if (gameObject != null)
				{
					gameObject.SetActive(true);
					this.m_hSlabInRoomInitialTransforms[k].CopyToTransform(gameObject.transform);
				}
				GameObject gameObject2 = this.slabObjectInQuiz[graveStoneSlot.nSlabIndex];
				if (gameObject2 != null)
				{
					gameObject2.SetActive(true);
					this.m_hSlabInQuizInitialTransforms[k].CopyToTransform(gameObject2.transform);
				}
			}
		}
	}

	// Token: 0x06000DC2 RID: 3522 RVA: 0x00066F64 File Offset: 0x00065164
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			GraveStoneLogic.GRAVESTONESTATE gravestonestate = (GraveStoneLogic.GRAVESTONESTATE)objectstate;
			for (int i = 0; i < this.m_hGraveStoneSlots.Count; i++)
			{
				this.m_hGraveStoneSlots[i].nSlabIndex = gravestonestate.hSlotSlabIndices[i];
			}
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06000DC3 RID: 3523 RVA: 0x00066FC4 File Offset: 0x000651C4
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		GraveStoneLogic.GRAVESTONESTATE gravestonestate = new GraveStoneLogic.GRAVESTONESTATE();
		gravestonestate.hSlotSlabIndices.Clear();
		for (int i = 0; i < this.m_hGraveStoneSlots.Count; i++)
		{
			GraveStoneLogic.GraveStoneSlot graveStoneSlot = this.m_hGraveStoneSlots[i];
			gravestonestate.hSlotSlabIndices.Add(graveStoneSlot.nSlabIndex);
		}
		hSaveData.hObjectStates.Add(this, gravestonestate);
	}

	// Token: 0x06000DC4 RID: 3524 RVA: 0x00067024 File Offset: 0x00065224
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		if (this.m_nPendingSelectIndex != -1)
		{
			this.m_nLastSlotIndex = this.m_nPendingSelectIndex;
			this.m_nPendingSelectIndex = -1;
		}
		else
		{
			this.m_nLastSlotIndex = ((this.m_nSelectedSlotIndex != -1) ? this.m_nSelectedSlotIndex : 0);
		}
		GraveStoneLogic.GraveStoneSlot graveStoneSlot = this.m_hGraveStoneSlots[this.m_nLastSlotIndex];
		this.m_hPuzzleView.RequestSelection(graveStoneSlot.hSelectableObject, true, true);
		if (graveStoneSlot.nSlabIndex != -1)
		{
			this.m_hGraveStoneSlabs[graveStoneSlot.nSlabIndex].hSelectableObject.SetSelected(true, true);
		}
	}

	// Token: 0x06000DC5 RID: 3525 RVA: 0x000670B8 File Offset: 0x000652B8
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.m_hConfirmButton.bIsPushed = false;
		for (int i = 0; i < this.slabObjectInRoom.Length; i++)
		{
			if (this.slabObjectInRoom[i] != null)
			{
				this.slabObjectInRoom[i].SetActive(false);
			}
		}
		for (int j = 0; j < this.slabObjectInQuiz.Length; j++)
		{
			if (this.slabObjectInQuiz[j] != null)
			{
				this.slabObjectInQuiz[j].SetActive(false);
			}
		}
		for (int k = 0; k < this.m_hGraveStoneSlots.Count; k++)
		{
			GraveStoneLogic.GraveStoneSlot graveStoneSlot = this.m_hGraveStoneSlots[k];
			if (graveStoneSlot.nSlabIndex != -1)
			{
				GameObject gameObject = this.slabObjectInRoom[graveStoneSlot.nSlabIndex];
				if (gameObject != null)
				{
					gameObject.SetActive(true);
					this.m_hSlabInRoomInitialTransforms[k].CopyToTransform(gameObject.transform);
				}
				GameObject gameObject2 = this.slabObjectInQuiz[graveStoneSlot.nSlabIndex];
				if (gameObject2 != null)
				{
					gameObject2.SetActive(true);
					this.m_hSlabInQuizInitialTransforms[k].CopyToTransform(gameObject2.transform);
				}
			}
		}
		for (int l = 0; l < this.m_hGraveStoneSlabs.Count; l++)
		{
			GraveStoneLogic.GraveStoneSlab graveStoneSlab = this.m_hGraveStoneSlabs[l];
			for (int m = 0; m < graveStoneSlab.hRenderers.Count; m++)
			{
				graveStoneSlab.hRenderers[m].enabled = this.IsSlabPlacedInSlot(l);
			}
			graveStoneSlab.hSelectableObject.SetSelected(false, true);
		}
	}

	// Token: 0x06000DC6 RID: 3526 RVA: 0x0006724C File Offset: 0x0006544C
	public override SelectableObject GetLookAtSelection()
	{
		SelectableObject currentSelection = this.m_hPuzzleView.GetCurrentSelection();
		if (currentSelection != null)
		{
			return currentSelection;
		}
		return this.m_hGraveStoneSlots[this.m_nLastSlotIndex].hSelectableObject;
	}

	// Token: 0x06000DC7 RID: 3527 RVA: 0x00067286 File Offset: 0x00065486
	private bool IsReactEventsFinished(GraveStoneLogic.GraveStoneSlot hSlot)
	{
		return hSlot.nSlabIndex == -1 || this.m_hReactHandler.IsEventsFinished(this.m_hGraveStoneSlabs[hSlot.nSlabIndex].hGameObject);
	}

	// Token: 0x06000DC8 RID: 3528 RVA: 0x000672B4 File Offset: 0x000654B4
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_nSelectedSlotIndex != -1 || this.m_hConfirmButton.bIsPushed)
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
				this.m_hPuzzleView.RequestSelection(null, false, false);
				return true;
			}
		}
		else
		{
			int i = 0;
			while (i < this.m_hGraveStoneSlots.Count)
			{
				GraveStoneLogic.GraveStoneSlot graveStoneSlot = this.m_hGraveStoneSlots[i];
				if (!(graveStoneSlot.hSelectableObject != hSelection))
				{
					if (this.IsReactEventsFinished(graveStoneSlot))
					{
						this.m_nSelectedSlotIndex = i;
						graveStoneSlot.nAction = GraveStoneLogic.GraveStoneSlot.ACTION.None;
						if (graveStoneSlot.nSlabIndex != -1)
						{
							if (this.takeSlabPresets.Length != 0)
							{
								int num = this.takeSlabPresets.Length;
								int num2 = global::UnityEngine.Random.Range(0, num);
								while (num2 == this.m_nLastTakeSlabPresetIndex && num > 1)
								{
									num2 = global::UnityEngine.Random.Range(0, num);
								}
								this.m_hReactHandler.RequestEvents(this.m_hGraveStoneSlabs[graveStoneSlot.nSlabIndex].hGameObject, this.takeSlabPresets[num2], 0f, false, false, false, false);
								this.m_hReactHandler.UpdateEvents(0f);
								this.m_nLastTakeSlabPresetIndex = num2;
							}
							if (this.m_hAddRemoveItemEvents != null)
							{
								graveStoneSlot.nAction = GraveStoneLogic.GraveStoneSlot.ACTION.Take;
								this.m_hAddRemoveItemEvents.Clear();
								this.m_hAddRemoveItemEvents.Add(new Interact.EVENT
								{
									nType = Interact.EVENT.TYPE.ItemAdd,
									hReference = this.m_hGraveStoneItems[graveStoneSlot.nSlabIndex]
								});
							}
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

	// Token: 0x06000DC9 RID: 3529 RVA: 0x00067498 File Offset: 0x00065698
	public override bool IsPuzzleViewFinished(out Interact hInteract)
	{
		GraveStoneLogic.GraveStoneSlot graveStoneSlot = ((this.m_nSelectedSlotIndex != -1) ? this.m_hGraveStoneSlots[this.m_nSelectedSlotIndex] : null);
		if (graveStoneSlot != null && this.IsReactEventsFinished(graveStoneSlot))
		{
			hInteract = null;
			switch (graveStoneSlot.nAction)
			{
			case GraveStoneLogic.GraveStoneSlot.ACTION.None:
				hInteract = this.inventoryInteract;
				this.inventoryInteract.hDialogs[0].bDialogIsConsumed = this.m_bSkipInventoryIntro;
				break;
			case GraveStoneLogic.GraveStoneSlot.ACTION.Take:
				graveStoneSlot.nSlabIndex = -1;
				hInteract = this.useItemInteract;
				break;
			case GraveStoneLogic.GraveStoneSlot.ACTION.Place:
			{
				InventoryItem inventoryItem = this.m_hGraveStoneItems[graveStoneSlot.nSlabIndex];
				InteractHandler.Instance.External_RemoveItem(inventoryItem);
				SGFW.GameLogic.LevelLogic.OnInventoryItemRemoved(inventoryItem);
				this.m_nSelectedSlotIndex = -1;
				break;
			}
			}
			return hInteract != null;
		}
		return base.IsPuzzleViewFinished(out hInteract);
	}

	// Token: 0x06000DCA RID: 3530 RVA: 0x00067570 File Offset: 0x00065770
	private bool IsSlabPlacedInSlot(int nSlabIndex)
	{
		for (int i = 0; i < this.m_hGraveStoneSlots.Count; i++)
		{
			if (this.m_hGraveStoneSlots[i].nSlabIndex == nSlabIndex)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000DCB RID: 3531 RVA: 0x000675AC File Offset: 0x000657AC
	private int GetSelectedSlotIndex(GameObject hSelectedObject)
	{
		for (int i = 0; i < this.graveStoneSlots.Length; i++)
		{
			if (this.graveStoneSlots[i] != null && this.graveStoneSlots[i] == hSelectedObject)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000DCC RID: 3532 RVA: 0x000675F0 File Offset: 0x000657F0
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_nSelectedSlotIndex != -1 || this.m_hConfirmButton.bIsPushed)
		{
			return;
		}
		if (hSelection != null)
		{
			if (this.m_hConfirmButton.hSelectableObject == hSelection)
			{
				if (nInput != SGMenuNavigator.INPUTDIR.DOWN)
				{
					interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					return;
				}
				GraveStoneLogic.GraveStoneSlot graveStoneSlot = this.m_hGraveStoneSlots[this.m_nLastSlotIndex];
				this.m_hPuzzleView.RequestSelection(graveStoneSlot.hSelectableObject, false, false);
				if (graveStoneSlot.nSlabIndex != -1)
				{
					this.m_hGraveStoneSlabs[graveStoneSlot.nSlabIndex].hSelectableObject.SetSelected(true, false);
					return;
				}
			}
			else
			{
				int selectedSlotIndex = this.GetSelectedSlotIndex(hSelection.gameObject);
				int num = selectedSlotIndex;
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
					if (this.m_nLastSlotIndex != -1)
					{
						GraveStoneLogic.GraveStoneSlot graveStoneSlot2 = this.m_hGraveStoneSlots[this.m_nLastSlotIndex];
						if (graveStoneSlot2.nSlabIndex != -1)
						{
							this.m_hGraveStoneSlabs[graveStoneSlot2.nSlabIndex].hSelectableObject.SetSelected(false, false);
						}
					}
					this.m_hPuzzleView.RequestSelection(this.m_hConfirmButton.hSelectableObject, false, false);
					return;
				}
				if (num == selectedSlotIndex)
				{
					interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					return;
				}
				if (this.m_nLastSlotIndex != -1)
				{
					GraveStoneLogic.GraveStoneSlot graveStoneSlot3 = this.m_hGraveStoneSlots[this.m_nLastSlotIndex];
					if (graveStoneSlot3.nSlabIndex != -1)
					{
						this.m_hGraveStoneSlabs[graveStoneSlot3.nSlabIndex].hSelectableObject.SetSelected(false, false);
					}
				}
				this.m_nLastSlotIndex = num;
				GraveStoneLogic.GraveStoneSlot graveStoneSlot4 = this.m_hGraveStoneSlots[this.m_nLastSlotIndex];
				this.m_hPuzzleView.RequestSelection(graveStoneSlot4.hSelectableObject, false, false);
				if (graveStoneSlot4.nSlabIndex != -1)
				{
					this.m_hGraveStoneSlabs[graveStoneSlot4.nSlabIndex].hSelectableObject.SetSelected(true, false);
					return;
				}
			}
		}
		else
		{
			this.m_hPuzzleView.RequestSelection(this.m_hGraveStoneSlots[0].hSelectableObject, false, false);
		}
	}

	// Token: 0x06000DCD RID: 3533 RVA: 0x0006788C File Offset: 0x00065A8C
	private bool CheckSolution()
	{
		int num = 0;
		for (int i = 0; i < this.m_hGraveStoneSlots.Count; i++)
		{
			if (this.m_hGraveStoneSlots[i].nSlabIndex == i)
			{
				num++;
			}
		}
		return num == this.m_hGraveStoneSlots.Count;
	}

	// Token: 0x06000DCE RID: 3534 RVA: 0x000678D8 File Offset: 0x00065AD8
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime) && ((!this.m_bSolved && !this.m_bFailed && this.m_hConfirmButton.bIsPushed) || SGFW.IsDebugSolveRequested()))
		{
			this.m_bSolved = this.CheckSolution() || SGFW.IsDebugSolveRequested();
			this.m_bFailed = !this.m_bSolved;
			base.OnSolutionAttempt();
			this.m_nSelectedSlotIndex = -1;
			this.m_nPendingSelectIndex = -1;
			this.m_bSkipInventoryIntro = false;
			this.m_hPuzzleView.RequestSelection(null, false, false);
			if (SGFW.IsDebugSolveRequested())
			{
				this.m_hAddRemoveItemEvents.Clear();
				for (int i = 0; i < this.m_hGraveStoneSlots.Count; i++)
				{
					this.m_hGraveStoneSlots[i].nAction = GraveStoneLogic.GraveStoneSlot.ACTION.None;
				}
				for (int j = 0; j < this.m_hGraveStoneSlabs.Count; j++)
				{
					this.m_hGraveStoneSlabs[j].hSelectableObject.SetSelected(false, true);
				}
			}
			for (int k = 0; k < this.solvedEvents.Count; k++)
			{
				PuzzleViewLogicShared.PuzzleSolutionEvent puzzleSolutionEvent = this.solvedEvents[k];
				if (puzzleSolutionEvent.hReactPreset != null)
				{
					this.m_hReactHandler.RequestEvents(puzzleSolutionEvent.hTarget, puzzleSolutionEvent.hReactPreset, 0f, false, false, false, false);
				}
			}
		}
	}

	// Token: 0x04000F2A RID: 3882
	[HideInInspector]
	public Interact inventoryInteract;

	// Token: 0x04000F2B RID: 3883
	[HideInInspector]
	public Interact useItemInteract;

	// Token: 0x04000F2C RID: 3884
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x04000F2D RID: 3885
	[HideInInspector]
	public ReactPreset confirmPushPreset;

	// Token: 0x04000F2E RID: 3886
	[HideInInspector]
	public GameObject[] graveStoneSlots = new GameObject[9];

	// Token: 0x04000F2F RID: 3887
	[HideInInspector]
	public GameObject[] graveStoneSlabs = new GameObject[9];

	// Token: 0x04000F30 RID: 3888
	[HideInInspector]
	public InventoryItem[] graveStoneItems = new InventoryItem[9];

	// Token: 0x04000F31 RID: 3889
	[HideInInspector]
	public ReactPreset[] takeSlabPresets;

	// Token: 0x04000F32 RID: 3890
	[HideInInspector]
	public ReactPreset[] placeSlabPresets;

	// Token: 0x04000F33 RID: 3891
	[HideInInspector]
	public GameObject[] slabObjectInRoom = new GameObject[9];

	// Token: 0x04000F34 RID: 3892
	[HideInInspector]
	public GameObject[] slabObjectInQuiz = new GameObject[9];

	// Token: 0x04000F35 RID: 3893
	private bool m_bSkipInventoryIntro;

	// Token: 0x04000F36 RID: 3894
	private GraveStoneLogic.ConfirmButton m_hConfirmButton;

	// Token: 0x04000F37 RID: 3895
	private int m_nLastSlotIndex = -1;

	// Token: 0x04000F38 RID: 3896
	private int m_nSelectedSlotIndex = -1;

	// Token: 0x04000F39 RID: 3897
	private int m_nPendingSelectIndex = -1;

	// Token: 0x04000F3A RID: 3898
	private List<GraveStoneLogic.GraveStoneSlot> m_hGraveStoneSlots;

	// Token: 0x04000F3B RID: 3899
	private int m_nLastTakeSlabPresetIndex = -1;

	// Token: 0x04000F3C RID: 3900
	private int m_nLastPlaceSlabPresetIndex = -1;

	// Token: 0x04000F3D RID: 3901
	private List<GraveStoneLogic.GraveStoneSlab> m_hGraveStoneSlabs;

	// Token: 0x04000F3E RID: 3902
	private List<SGTransitionData> m_hSlabInRoomInitialTransforms;

	// Token: 0x04000F3F RID: 3903
	private List<SGTransitionData> m_hSlabInQuizInitialTransforms;

	// Token: 0x04000F40 RID: 3904
	private List<InventoryItem> m_hGraveStoneItems;

	// Token: 0x04000F41 RID: 3905
	private List<Interact.EVENT> m_hAddRemoveItemEvents;

	// Token: 0x02000371 RID: 881
	protected class ConfirmButton
	{
		// Token: 0x04002709 RID: 9993
		public bool bIsPushed;

		// Token: 0x0400270A RID: 9994
		public GameObject hGameObject;

		// Token: 0x0400270B RID: 9995
		public SelectableObject hSelectableObject;
	}

	// Token: 0x02000372 RID: 882
	protected class GraveStoneSlot
	{
		// Token: 0x0400270C RID: 9996
		public GraveStoneLogic.GraveStoneSlot.ACTION nAction;

		// Token: 0x0400270D RID: 9997
		public int nSlabIndex = -1;

		// Token: 0x0400270E RID: 9998
		public GameObject hGameObject;

		// Token: 0x0400270F RID: 9999
		public SelectableObject hSelectableObject;

		// Token: 0x0200051A RID: 1306
		public enum ACTION
		{
			// Token: 0x04002F91 RID: 12177
			None,
			// Token: 0x04002F92 RID: 12178
			Take,
			// Token: 0x04002F93 RID: 12179
			Place
		}
	}

	// Token: 0x02000373 RID: 883
	protected class GraveStoneSlab
	{
		// Token: 0x04002710 RID: 10000
		public GameObject hGameObject;

		// Token: 0x04002711 RID: 10001
		public SelectableObject hSelectableObject;

		// Token: 0x04002712 RID: 10002
		public List<Renderer> hRenderers = new List<Renderer>();
	}

	// Token: 0x02000374 RID: 884
	public class GRAVESTONESTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E1B RID: 7707 RVA: 0x000EE5D0 File Offset: 0x000EC7D0
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.hSlotSlabIndices.Clear();
			for (int i = 0; i < 9; i++)
			{
				this.hSlotSlabIndices.Add(hBinaryReader.ReadInt32());
			}
		}

		// Token: 0x06001E1C RID: 7708 RVA: 0x000EE608 File Offset: 0x000EC808
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			for (int i = 0; i < 9; i++)
			{
				hBinaryWriter.Write(this.hSlotSlabIndices[i]);
			}
		}

		// Token: 0x04002713 RID: 10003
		public List<int> hSlotSlabIndices = new List<int>(9);
	}
}
