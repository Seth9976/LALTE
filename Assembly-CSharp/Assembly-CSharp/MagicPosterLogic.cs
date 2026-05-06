using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000129 RID: 297
[RequireComponent(typeof(PuzzleView))]
public class MagicPosterLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000E37 RID: 3639 RVA: 0x0006C203 File Offset: 0x0006A403
	protected override bool WantsControllerAudio()
	{
		return false;
	}

	// Token: 0x06000E38 RID: 3640 RVA: 0x0006C208 File Offset: 0x0006A408
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hMagicPosterParts = new List<MagicPosterLogic.MagicPosterPart>();
		this.m_hCurrentCorrectCode = new List<GameObject>(this.posterParts);
		hSelectableObjects = new List<SelectableObject>();
		for (int i = 0; i < this.posterParts.Length; i++)
		{
			MagicPosterLogic.MagicPosterPart magicPosterPart = new MagicPosterLogic.MagicPosterPart();
			SGTransitionData sgtransitionData = new SGTransitionData();
			magicPosterPart.nInitialIndex = i;
			magicPosterPart.hGameObject = this.posterParts[i];
			if (magicPosterPart.hGameObject != null)
			{
				magicPosterPart.hTransform = this.posterParts[i].transform;
				sgtransitionData.CopyFromTransform(magicPosterPart.hTransform);
				magicPosterPart.hSelectableObject = magicPosterPart.hGameObject.AddComponent<SelectableObject>();
				magicPosterPart.hAlphabetMaterialProperties = magicPosterPart.hTransform.GetChild(0).GetComponent<RendererMaterialProperties>();
			}
			this.m_hMagicPosterParts.Add(magicPosterPart);
			this.m_hPosterPartOrder.Add(i);
			this.m_hPosterPartOrderUnchanged.Add(i);
			this.m_hPosterPartInitialTransforms.Add(sgtransitionData);
			hSelectableObjects.Add(magicPosterPart.hSelectableObject);
			MagicPosterLogic.RoomPosterPart roomPosterPart = new MagicPosterLogic.RoomPosterPart();
			if (this.posterPartsInRoom[i] != null)
			{
				roomPosterPart.hTransform = this.posterPartsInRoom[i].transform;
				roomPosterPart.hInitialTransform.CopyFromTransform(roomPosterPart.hTransform);
				roomPosterPart.hAlphabetMaterialProperties = roomPosterPart.hTransform.GetComponent<RendererMaterialProperties>();
			}
			this.m_hPosterPartsInRoom.Add(roomPosterPart);
		}
	}

	// Token: 0x06000E39 RID: 3641 RVA: 0x0006C37C File Offset: 0x0006A57C
	public override void RandomizeSolution()
	{
		List<int> list = new List<int>(4);
		for (int i = 0; i < this.posterParts.Length; i++)
		{
			list.AddUnique(i);
		}
		List<int> list2 = new List<int>(this.posterParts.Length);
		PuzzleViewLogicShared.GetValidatedScramble(this.posterParts.Length, list, ref list2, 1);
		List<MagicPosterLogic.MagicPosterPart> list3 = new List<MagicPosterLogic.MagicPosterPart>();
		for (int j = 0; j < this.posterParts.Length; j++)
		{
			list3.Add(null);
		}
		for (int k = 0; k < this.posterParts.Length; k++)
		{
			for (int l = 0; l < this.m_hMagicPosterParts.Count; l++)
			{
				if (this.m_hMagicPosterParts[l].hGameObject == this.posterParts[k])
				{
					list3[list2[k]] = this.m_hMagicPosterParts[l];
					break;
				}
			}
		}
		this.m_hMagicPosterParts = list3;
		this.OnPuzzleViewReset(FuzzyGameState.l_bIsLoading);
	}

	// Token: 0x06000E3A RID: 3642 RVA: 0x0006C470 File Offset: 0x0006A670
	public void OnAlphabetTextureChanged()
	{
		for (int i = 0; i < this.m_hMagicPosterParts.Count; i++)
		{
			MagicPosterLogic.MagicPosterPart magicPosterPart = this.m_hMagicPosterParts[i];
			magicPosterPart.hAlphabetMaterialProperties.occlusionTexture = this.alphabetTexture;
			magicPosterPart.hAlphabetMaterialProperties.ApplyProperties();
		}
		for (int j = 0; j < this.m_hPosterPartsInRoom.Count; j++)
		{
			MagicPosterLogic.RoomPosterPart roomPosterPart = this.m_hPosterPartsInRoom[j];
			if (roomPosterPart.hAlphabetMaterialProperties != null)
			{
				roomPosterPart.hAlphabetMaterialProperties.occlusionTexture = this.alphabetTexture;
				roomPosterPart.hAlphabetMaterialProperties.ApplyProperties();
			}
		}
	}

	// Token: 0x06000E3B RID: 3643 RVA: 0x0006C508 File Offset: 0x0006A708
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_bConfirmed = false;
		if (!bLoadState)
		{
			this.m_hPosterPartOrder.Sort();
			for (int i = 0; i < this.m_hMagicPosterParts.Count; i++)
			{
				this.GotoState(i, MagicPosterLogic.PosterState.Initial);
			}
			return;
		}
		this.SyncAndPlacePosterParts();
	}

	// Token: 0x06000E3C RID: 3644 RVA: 0x0006C558 File Offset: 0x0006A758
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			MagicPosterLogic.MAGICPOSTERSTATE magicposterstate = (MagicPosterLogic.MAGICPOSTERSTATE)objectstate;
			for (int i = 0; i < magicposterstate.nPartOrderCount; i++)
			{
				this.m_hPosterPartOrder[i] = magicposterstate.hCurrentPartOrder[i];
			}
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06000E3D RID: 3645 RVA: 0x0006C5AC File Offset: 0x0006A7AC
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		MagicPosterLogic.MAGICPOSTERSTATE magicposterstate = new MagicPosterLogic.MAGICPOSTERSTATE();
		magicposterstate.nPartOrderCount = this.m_hPosterPartOrder.Count;
		magicposterstate.hCurrentPartOrder.Clear();
		for (int i = 0; i < this.m_hPosterPartOrder.Count; i++)
		{
			magicposterstate.hCurrentPartOrder.Add(this.m_hPosterPartOrder[i]);
		}
		hSaveData.hObjectStates.Add(this, magicposterstate);
	}

	// Token: 0x06000E3E RID: 3646 RVA: 0x0006C618 File Offset: 0x0006A818
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_bConfirmed = false;
		for (int i = 0; i < this.m_hPosterPartOrder.Count; i++)
		{
			this.m_hPosterPartOrderUnchanged[i] = this.m_hPosterPartOrder[i];
		}
		int num = this.m_hPosterPartOrder[4];
		this.m_hMagicPosterParts[num].hTransform.Translate(this.selectPiecePositionOffset);
		this.m_hPuzzleView.RequestSelection(this.m_hMagicPosterParts[num].hSelectableObject, true, true);
	}

	// Token: 0x06000E3F RID: 3647 RVA: 0x0006C6A7 File Offset: 0x0006A8A7
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.SyncAndPlacePosterParts();
		this.m_hPuzzleView.RequestSelection(null, false, false);
	}

	// Token: 0x06000E40 RID: 3648 RVA: 0x0006C6C4 File Offset: 0x0006A8C4
	private void SyncAndPlacePosterParts()
	{
		for (int i = 0; i < this.m_hMagicPosterParts.Count; i++)
		{
			this.m_hPosterPartInitialTransforms[this.m_hPosterPartOrder.IndexOf(i)].CopyToTransform(this.m_hMagicPosterParts[i].hTransform);
		}
		for (int j = 0; j < this.m_hPosterPartsInRoom.Count; j++)
		{
			if (!(this.m_hPosterPartsInRoom[j].hTransform == null))
			{
				int nInitialIndex = this.m_hMagicPosterParts[this.m_hPosterPartOrder[j]].nInitialIndex;
				this.m_hPosterPartsInRoom[j].hInitialTransform.CopyToTransform(this.m_hPosterPartsInRoom[nInitialIndex].hTransform);
			}
		}
		for (int k = 0; k < this.m_hMagicPosterParts.Count; k++)
		{
			this.GotoState(k, MagicPosterLogic.PosterState.Placed);
		}
	}

	// Token: 0x06000E41 RID: 3649 RVA: 0x0006C7A5 File Offset: 0x0006A9A5
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || hSelection == null || this.m_bConfirmed)
		{
			return false;
		}
		if (this.IsConfirmPossible())
		{
			this.m_bConfirmed = true;
		}
		return false;
	}

	// Token: 0x06000E42 RID: 3650 RVA: 0x0006C7E0 File Offset: 0x0006A9E0
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmed)
		{
			return;
		}
		int num;
		if (this.GetSelectedPosterPart(hSelection, out num))
		{
			MagicPosterLogic.MagicPosterPart magicPosterPart = this.m_hMagicPosterParts[num];
			switch (magicPosterPart.nState)
			{
			case MagicPosterLogic.PosterState.Initial:
			case MagicPosterLogic.PosterState.Placed:
				if (this.IsSelectPossible())
				{
					switch (nInput)
					{
					case SGMenuNavigator.INPUTDIR.UP:
					{
						int num2 = this.m_hPosterPartOrder.IndexOf(num);
						if (num2 > 0)
						{
							int num3 = this.m_hPosterPartOrder[num2 - 1];
							this.m_hPuzzleView.RequestSelection(this.m_hMagicPosterParts[num3].hSelectableObject, false, false);
							this.selectPieceSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
							return;
						}
						break;
					}
					case SGMenuNavigator.INPUTDIR.RIGHT:
						this.GotoState(num, MagicPosterLogic.PosterState.MovePending);
						interactShared.puzzleViewSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
						return;
					case SGMenuNavigator.INPUTDIR.DOWN:
					{
						int num4 = this.m_hPosterPartOrder.IndexOf(num);
						if (num4 < this.m_hPosterPartOrder.Count - 1)
						{
							int num5 = this.m_hPosterPartOrder[num4 + 1];
							this.m_hPuzzleView.RequestSelection(this.m_hMagicPosterParts[num5].hSelectableObject, false, false);
							this.selectPieceSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
							return;
						}
						break;
					}
					default:
						return;
					}
				}
				break;
			case MagicPosterLogic.PosterState.MovePending:
			case MagicPosterLogic.PosterState.PlacePending:
				break;
			case MagicPosterLogic.PosterState.Move:
				switch (nInput)
				{
				case SGMenuNavigator.INPUTDIR.UP:
				{
					int num6 = this.m_hPosterPartOrder.IndexOf(num);
					if (num6 > 0)
					{
						int num7 = this.m_hPosterPartOrder[num6 - 1];
						this.m_hPosterPartOrder[num6 - 1] = num;
						this.m_hPosterPartOrder[num6] = num7;
						if (this.moveUpSelectedPreset != null)
						{
							this.m_hReactHandler.RequestEvents(magicPosterPart.hTransform.GetChild(0).gameObject, this.moveUpSelectedPreset, 0f, false, false, false, false);
						}
						if (this.moveDownOtherPreset != null)
						{
							this.m_hReactHandler.RequestEvents(this.m_hMagicPosterParts[num7].hTransform.GetChild(0).gameObject, this.moveDownOtherPreset, 0f, false, false, false, false);
							return;
						}
					}
					break;
				}
				case SGMenuNavigator.INPUTDIR.RIGHT:
					break;
				case SGMenuNavigator.INPUTDIR.DOWN:
				{
					int num8 = this.m_hPosterPartOrder.IndexOf(num);
					if (num8 < this.m_hPosterPartOrder.Count - 1)
					{
						int num9 = this.m_hPosterPartOrder[num8 + 1];
						this.m_hPosterPartOrder[num8 + 1] = num;
						this.m_hPosterPartOrder[num8] = num9;
						if (this.moveDownSelectedPreset != null)
						{
							this.m_hReactHandler.RequestEvents(magicPosterPart.hTransform.GetChild(0).gameObject, this.moveDownSelectedPreset, 0f, false, false, false, false);
						}
						if (this.moveUpOtherPreset != null)
						{
							this.m_hReactHandler.RequestEvents(this.m_hMagicPosterParts[num9].hTransform.GetChild(0).gameObject, this.moveUpOtherPreset, 0f, false, false, false, false);
							return;
						}
					}
					break;
				}
				case SGMenuNavigator.INPUTDIR.LEFT:
					this.GotoState(num, MagicPosterLogic.PosterState.PlacePending);
					interactShared.puzzleViewSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					break;
				default:
					return;
				}
				break;
			default:
				return;
			}
		}
	}

	// Token: 0x06000E43 RID: 3651 RVA: 0x0006CB74 File Offset: 0x0006AD74
	private void GotoState(int nIndex, MagicPosterLogic.PosterState nState)
	{
		MagicPosterLogic.MagicPosterPart magicPosterPart = this.m_hMagicPosterParts[nIndex];
		switch (nState)
		{
		case MagicPosterLogic.PosterState.Initial:
			if (magicPosterPart.hTransform != null)
			{
				this.m_hPosterPartInitialTransforms[nIndex].CopyToTransform(magicPosterPart.hTransform);
			}
			if (this.m_hPosterPartsInRoom[magicPosterPart.nInitialIndex].hTransform != null)
			{
				this.m_hPosterPartsInRoom[nIndex].hInitialTransform.CopyToTransform(this.m_hPosterPartsInRoom[magicPosterPart.nInitialIndex].hTransform);
			}
			break;
		case MagicPosterLogic.PosterState.MovePending:
			if (this.pickPiecePreset != null)
			{
				this.m_hReactHandler.RequestEvents(magicPosterPart.hTransform.GetChild(0).gameObject, this.pickPiecePreset, 0f, false, false, false, false);
			}
			break;
		case MagicPosterLogic.PosterState.PlacePending:
			if (this.placePiecePreset != null)
			{
				this.m_hReactHandler.RequestEvents(magicPosterPart.hTransform.GetChild(0).gameObject, this.placePiecePreset, 0f, false, false, false, false);
			}
			break;
		}
		magicPosterPart.nState = nState;
		magicPosterPart.fStateTime = 0f;
		magicPosterPart.vStateBeginPos = magicPosterPart.hTransform.localPosition;
		magicPosterPart.qStateBeginRot = magicPosterPart.hTransform.localRotation;
	}

	// Token: 0x06000E44 RID: 3652 RVA: 0x0006CCCC File Offset: 0x0006AECC
	private bool GetSelectedPosterPart(SelectableObject hSelection, out int nPosterPartIndex)
	{
		for (int i = 0; i < this.m_hMagicPosterParts.Count; i++)
		{
			if (this.m_hMagicPosterParts[i].hSelectableObject == hSelection)
			{
				nPosterPartIndex = i;
				return true;
			}
		}
		nPosterPartIndex = -1;
		return false;
	}

	// Token: 0x06000E45 RID: 3653 RVA: 0x0006CD14 File Offset: 0x0006AF14
	private bool IsSelectPossible()
	{
		for (int i = 0; i < this.m_hMagicPosterParts.Count; i++)
		{
			MagicPosterLogic.PosterState nState = this.m_hMagicPosterParts[i].nState;
			if (nState != MagicPosterLogic.PosterState.Initial && nState != MagicPosterLogic.PosterState.Placed)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000E46 RID: 3654 RVA: 0x0006CD54 File Offset: 0x0006AF54
	private bool IsConfirmPossible()
	{
		for (int i = 0; i < this.m_hMagicPosterParts.Count; i++)
		{
			if (this.m_hMagicPosterParts[i].hSelectableObject.IsSelected())
			{
				switch (this.m_hMagicPosterParts[i].nState)
				{
				case MagicPosterLogic.PosterState.Initial:
				case MagicPosterLogic.PosterState.Move:
				case MagicPosterLogic.PosterState.Placed:
					break;
				default:
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06000E47 RID: 3655 RVA: 0x0006CDC0 File Offset: 0x0006AFC0
	private bool CheckSolution()
	{
		for (int i = 0; i < this.m_hMagicPosterParts.Count; i++)
		{
			if (this.m_hCurrentCorrectCode[i] != this.m_hMagicPosterParts[this.m_hPosterPartOrder[i]].hGameObject)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000E48 RID: 3656 RVA: 0x0006CE18 File Offset: 0x0006B018
	private bool HasOrderChanged()
	{
		for (int i = 0; i < this.m_hPosterPartOrder.Count; i++)
		{
			if (this.m_hPosterPartOrderUnchanged[i] != this.m_hPosterPartOrder[i])
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000E49 RID: 3657 RVA: 0x0006CE58 File Offset: 0x0006B058
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		for (int i = 0; i < this.m_hMagicPosterParts.Count; i++)
		{
			MagicPosterLogic.MagicPosterPart magicPosterPart = this.m_hMagicPosterParts[i];
			magicPosterPart.fStateTime += fDeltaTime;
			switch (magicPosterPart.nState)
			{
			case MagicPosterLogic.PosterState.Initial:
			case MagicPosterLogic.PosterState.Placed:
			{
				int num = this.m_hPosterPartOrder.IndexOf(i);
				Vector3 vector = this.m_hPosterPartInitialTransforms[num].vPosition;
				if (magicPosterPart.hSelectableObject.IsSelected())
				{
					vector += this.selectPiecePositionOffset;
				}
				magicPosterPart.hTransform.localPosition = Vector3.Lerp(magicPosterPart.hTransform.localPosition, vector, fDeltaTime * this.reorderPieceLerp);
				break;
			}
			case MagicPosterLogic.PosterState.MovePending:
			{
				float num2 = Mathf.Clamp01(magicPosterPart.fStateTime / Mathf.Max(Mathf.Epsilon, this.pickPieceTime));
				magicPosterPart.hTransform.localPosition = Vector3.Lerp(magicPosterPart.vStateBeginPos, magicPosterPart.vStateBeginPos + this.pickPiecePositionOffset, this.pickPieceTranslate.Evaluate(num2));
				magicPosterPart.hTransform.localRotation = Quaternion.Slerp(Quaternion.identity, Quaternion.Euler(this.pickPieceRotationOffset), this.pickPieceRotate.Evaluate(num2)) * magicPosterPart.qStateBeginRot;
				if (magicPosterPart.fStateTime > this.pickPieceTime)
				{
					this.GotoState(i, MagicPosterLogic.PosterState.Move);
				}
				break;
			}
			case MagicPosterLogic.PosterState.Move:
			{
				int num3 = this.m_hPosterPartOrder.IndexOf(i);
				Vector3 vPosition = this.m_hPosterPartInitialTransforms[num3].vPosition;
				vPosition.x = magicPosterPart.hTransform.localPosition.x;
				vPosition.y = magicPosterPart.hTransform.localPosition.y;
				magicPosterPart.hTransform.localPosition = Vector3.Lerp(magicPosterPart.hTransform.localPosition, vPosition, fDeltaTime * this.reorderPieceLerp);
				break;
			}
			case MagicPosterLogic.PosterState.PlacePending:
			{
				int num4 = this.m_hPosterPartOrder.IndexOf(i);
				Vector3 vector2 = this.m_hPosterPartInitialTransforms[num4].vPosition + this.selectPiecePositionOffset;
				Quaternion qRotation = this.m_hPosterPartInitialTransforms[num4].qRotation;
				float num5 = Mathf.Clamp01(magicPosterPart.fStateTime / Mathf.Max(Mathf.Epsilon, this.placePieceTime));
				magicPosterPart.hTransform.localPosition = Vector3.Lerp(magicPosterPart.vStateBeginPos, vector2, this.placePieceTranslate.Evaluate(num5));
				magicPosterPart.hTransform.localRotation = Quaternion.Slerp(magicPosterPart.qStateBeginRot, qRotation, this.placePieceRotate.Evaluate(num5));
				if (magicPosterPart.fStateTime > this.placePieceTime)
				{
					this.GotoState(i, MagicPosterLogic.PosterState.Placed);
				}
				break;
			}
			}
		}
		this.m_hReactHandler.UpdateEvents(fDeltaTime);
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_bConfirmed && ((!this.m_bSolved && !this.m_bFailed) || SGFW.IsDebugSolveRequested()))
		{
			this.m_bSolved = true;
			this.m_bFailed = !this.m_bSolved;
			base.OnSolutionAttempt();
			if (this.m_bSolved)
			{
				if (this.solvedInteract != null && this.solvedInteract.autoMemory != null && (this.HasOrderChanged() || !this.solvedInteract.HasBeenShown()))
				{
					InteractHandler.Instance.External_AddMemory(this.solvedInteract.autoMemory, true);
				}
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

	// Token: 0x04000FBD RID: 4029
	[HideInInspector]
	public GameObject[] posterParts = new GameObject[9];

	// Token: 0x04000FBE RID: 4030
	[HideInInspector]
	public Vector3 selectPiecePositionOffset = new Vector3(0f, 0.01f, 0f);

	// Token: 0x04000FBF RID: 4031
	[HideInInspector]
	public SGScriptAudio selectPieceSound = new SGScriptAudio();

	// Token: 0x04000FC0 RID: 4032
	[HideInInspector]
	public float pickPieceTime = 0.5f;

	// Token: 0x04000FC1 RID: 4033
	[HideInInspector]
	public Vector3 pickPiecePositionOffset = new Vector3(-0.5f, 0.04f, 0f);

	// Token: 0x04000FC2 RID: 4034
	[HideInInspector]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve pickPieceTranslate = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000FC3 RID: 4035
	[HideInInspector]
	public Vector3 pickPieceRotationOffset = new Vector3(0f, 0f, -2f);

	// Token: 0x04000FC4 RID: 4036
	[HideInInspector]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve pickPieceRotate = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000FC5 RID: 4037
	[HideInInspector]
	public ReactPreset pickPiecePreset;

	// Token: 0x04000FC6 RID: 4038
	[HideInInspector]
	[SGClampFloat(1f, 60f)]
	public float reorderPieceLerp = 6f;

	// Token: 0x04000FC7 RID: 4039
	[HideInInspector]
	public ReactPreset moveUpOtherPreset;

	// Token: 0x04000FC8 RID: 4040
	[HideInInspector]
	public ReactPreset moveDownOtherPreset;

	// Token: 0x04000FC9 RID: 4041
	[HideInInspector]
	public ReactPreset moveUpSelectedPreset;

	// Token: 0x04000FCA RID: 4042
	[HideInInspector]
	public ReactPreset moveDownSelectedPreset;

	// Token: 0x04000FCB RID: 4043
	[HideInInspector]
	public float placePieceTime = 0.5f;

	// Token: 0x04000FCC RID: 4044
	[HideInInspector]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve placePieceTranslate = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000FCD RID: 4045
	[HideInInspector]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve placePieceRotate = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000FCE RID: 4046
	[HideInInspector]
	public ReactPreset placePiecePreset;

	// Token: 0x04000FCF RID: 4047
	[HideInInspector]
	public GameObject[] posterPartsInRoom = new GameObject[9];

	// Token: 0x04000FD0 RID: 4048
	[HideInInspector]
	public Texture2D alphabetTexture;

	// Token: 0x04000FD1 RID: 4049
	private bool m_bConfirmed;

	// Token: 0x04000FD2 RID: 4050
	private List<MagicPosterLogic.MagicPosterPart> m_hMagicPosterParts;

	// Token: 0x04000FD3 RID: 4051
	private List<MagicPosterLogic.RoomPosterPart> m_hPosterPartsInRoom = new List<MagicPosterLogic.RoomPosterPart>();

	// Token: 0x04000FD4 RID: 4052
	private List<int> m_hPosterPartOrder = new List<int>();

	// Token: 0x04000FD5 RID: 4053
	private List<int> m_hPosterPartOrderUnchanged = new List<int>();

	// Token: 0x04000FD6 RID: 4054
	private List<GameObject> m_hCurrentCorrectCode = new List<GameObject>();

	// Token: 0x04000FD7 RID: 4055
	private List<SGTransitionData> m_hPosterPartInitialTransforms = new List<SGTransitionData>();

	// Token: 0x02000383 RID: 899
	protected enum PosterState
	{
		// Token: 0x0400274C RID: 10060
		Initial,
		// Token: 0x0400274D RID: 10061
		MovePending,
		// Token: 0x0400274E RID: 10062
		Move,
		// Token: 0x0400274F RID: 10063
		PlacePending,
		// Token: 0x04002750 RID: 10064
		Placed
	}

	// Token: 0x02000384 RID: 900
	protected class MagicPosterPart
	{
		// Token: 0x04002751 RID: 10065
		public int nInitialIndex;

		// Token: 0x04002752 RID: 10066
		public MagicPosterLogic.PosterState nState;

		// Token: 0x04002753 RID: 10067
		public float fStateTime;

		// Token: 0x04002754 RID: 10068
		public Vector3 vStateBeginPos = Vector3.zero;

		// Token: 0x04002755 RID: 10069
		public Quaternion qStateBeginRot = Quaternion.identity;

		// Token: 0x04002756 RID: 10070
		public Transform hTransform;

		// Token: 0x04002757 RID: 10071
		public GameObject hGameObject;

		// Token: 0x04002758 RID: 10072
		public SelectableObject hSelectableObject;

		// Token: 0x04002759 RID: 10073
		public RendererMaterialProperties hAlphabetMaterialProperties;
	}

	// Token: 0x02000385 RID: 901
	protected class RoomPosterPart
	{
		// Token: 0x0400275A RID: 10074
		public Transform hTransform;

		// Token: 0x0400275B RID: 10075
		public SGTransitionData hInitialTransform = new SGTransitionData();

		// Token: 0x0400275C RID: 10076
		public RendererMaterialProperties hAlphabetMaterialProperties;
	}

	// Token: 0x02000386 RID: 902
	public class MAGICPOSTERSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E35 RID: 7733 RVA: 0x000EE9E4 File Offset: 0x000ECBE4
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.nPartOrderCount = hBinaryReader.ReadInt32();
			this.hCurrentPartOrder.Clear();
			for (int i = 0; i < this.nPartOrderCount; i++)
			{
				this.hCurrentPartOrder.Add(hBinaryReader.ReadInt32());
			}
		}

		// Token: 0x06001E36 RID: 7734 RVA: 0x000EEA2C File Offset: 0x000ECC2C
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.nPartOrderCount);
			for (int i = 0; i < this.nPartOrderCount; i++)
			{
				hBinaryWriter.Write(this.hCurrentPartOrder[i]);
			}
		}

		// Token: 0x0400275D RID: 10077
		public int nPartOrderCount;

		// Token: 0x0400275E RID: 10078
		public List<int> hCurrentPartOrder = new List<int>();
	}
}
