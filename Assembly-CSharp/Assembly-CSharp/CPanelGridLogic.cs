using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000119 RID: 281
[RequireComponent(typeof(PuzzleView))]
public class CPanelGridLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000D46 RID: 3398 RVA: 0x0005FEDD File Offset: 0x0005E0DD
	protected override bool WantsControllerAudio()
	{
		return false;
	}

	// Token: 0x06000D47 RID: 3399 RVA: 0x0005FEE0 File Offset: 0x0005E0E0
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		hSelectableObjects = new List<SelectableObject>();
		this.m_hMovePiece = new CPanelGridLogic.MovePiece();
		this.m_hMovePiece.hGameObject = this.movePiece;
		if (this.m_hMovePiece.hGameObject != null)
		{
			this.m_hMovePiece.hPart02Object = this.movePiecePart02;
			this.m_hMovePiece.hSelectableObject = this.m_hMovePiece.hGameObject.AddComponent<SelectableObject>();
			float num = Mathf.Abs(this.m_hMovePiece.hGameObject.transform.localPosition.x - this.gridStartX);
			float num2 = Mathf.Abs(this.m_hMovePiece.hGameObject.transform.localPosition.y - this.gridStartY);
			this.m_hMovePiece.nCurrentGridX = Mathf.Clamp((int)((num + this.gridMove * 0.5f) / this.gridMove), 0, this.gridSize - 1);
			this.m_hMovePiece.nCurrentGridY = Mathf.Clamp((int)((num2 + this.gridMove * 0.5f) / this.gridMove), 0, this.gridSize - 1);
		}
		hSelectableObjects.Add(this.m_hMovePiece.hSelectableObject);
		this.m_hMovePieceInRoom = new CPanelGridLogic.RoomPiece();
		if (this.movePieceInRoom != null)
		{
			this.m_hMovePieceInRoom.hTransform = this.movePieceInRoom.transform;
			this.m_hMovePieceInRoom.hInitialTransform.CopyFromTransform(this.m_hMovePieceInRoom.hTransform);
		}
		this.SnapPiecePosition();
	}

	// Token: 0x06000D48 RID: 3400 RVA: 0x0006007E File Offset: 0x0005E27E
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		hNonBatchableObjects.Add(this.movePieceInRoom);
	}

	// Token: 0x06000D49 RID: 3401 RVA: 0x0006008C File Offset: 0x0005E28C
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_bConfirmIsPushed = false;
		if (this.m_hMovePiece.hGameObject != null)
		{
			if (!bLoadState)
			{
				this.m_hMovePiece.nCurrentGridX = this.m_hMovePiece.nInitialGridX;
				this.m_hMovePiece.nCurrentGridY = this.m_hMovePiece.nInitialGridY;
			}
			this.m_hMovePiece.hGameObject.transform.localPosition = new Vector3(this.gridStartX - (float)this.m_hMovePiece.nCurrentGridX * this.gridMove, this.gridStartY - (float)this.m_hMovePiece.nCurrentGridY * this.gridMove, 0f);
		}
		if (this.m_hMovePieceInRoom.hTransform != null)
		{
			this.m_hMovePieceInRoom.hTransform.localPosition = this.m_hMovePiece.hGameObject.transform.localPosition;
		}
	}

	// Token: 0x06000D4A RID: 3402 RVA: 0x00060178 File Offset: 0x0005E378
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			CPanelGridLogic.CPANELGRIDSTATE cpanelgridstate = (CPanelGridLogic.CPANELGRIDSTATE)objectstate;
			this.m_hMovePiece.nCurrentGridX = cpanelgridstate.nCurrentGridX;
			this.m_hMovePiece.nCurrentGridY = cpanelgridstate.nCurrentGridY;
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06000D4B RID: 3403 RVA: 0x000601C8 File Offset: 0x0005E3C8
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		CPanelGridLogic.CPANELGRIDSTATE cpanelgridstate = new CPanelGridLogic.CPANELGRIDSTATE();
		cpanelgridstate.nCurrentGridX = this.m_hMovePiece.nCurrentGridX;
		cpanelgridstate.nCurrentGridY = this.m_hMovePiece.nCurrentGridY;
		hSaveData.hObjectStates.Add(this, cpanelgridstate);
	}

	// Token: 0x06000D4C RID: 3404 RVA: 0x0006020C File Offset: 0x0005E40C
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_bConfirmIsPushed = false;
		if (this.m_hMovePiece.hGameObject != null)
		{
			this.m_hMovePiece.hGameObject.transform.localPosition = new Vector3(this.gridStartX - (float)this.m_hMovePiece.nCurrentGridX * this.gridMove, this.gridStartY - (float)this.m_hMovePiece.nCurrentGridY * this.gridMove, 0f);
			if (this.movePieceEnterPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.m_hMovePiece.hGameObject, this.movePieceEnterPreset, 0f, false, false, false, false);
			}
			if (this.movePiecePart02EnterPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.m_hMovePiece.hPart02Object, this.movePiecePart02EnterPreset, 0f, false, false, false, false);
			}
		}
	}

	// Token: 0x06000D4D RID: 3405 RVA: 0x000602F5 File Offset: 0x0005E4F5
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
	}

	// Token: 0x06000D4E RID: 3406 RVA: 0x00060300 File Offset: 0x0005E500
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmIsPushed)
		{
			return false;
		}
		if (this.m_hReactHandler.GetTimeSinceReactsFinished() > 0f)
		{
			this.m_bConfirmIsPushed = true;
			this.m_hPuzzleView.RequestSelection(null, false, false);
			if (this.movePieceConfirmPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.m_hMovePiece.hGameObject, this.movePieceConfirmPreset, 0f, false, false, false, false);
			}
			if (this.movePiecePart02ConfirmPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.m_hMovePiece.hPart02Object, this.movePiecePart02ConfirmPreset, 0f, false, false, false, false);
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000D4F RID: 3407 RVA: 0x000603B8 File Offset: 0x0005E5B8
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmIsPushed)
		{
			return;
		}
		if (this.m_hMovePiece.hSelectableObject == hSelection && this.m_hReactHandler.IsEventsFinished(this.m_hMovePiece.hGameObject))
		{
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.UP:
				if (this.m_hMovePiece.nCurrentGridY <= 0)
				{
					if (this.moveDeniedUpPreset != null)
					{
						this.m_hReactHandler.RequestEvents(this.m_hMovePiece.hGameObject, this.moveDeniedUpPreset, 0f, false, true, false, false);
					}
					interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					return;
				}
				this.m_bSnapPiecePosition = true;
				this.m_hMovePiece.nCurrentGridY--;
				if (this.movePieceUpPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hMovePiece.hGameObject, this.movePieceUpPreset, 0f, false, false, false, false);
				}
				if (this.movePiecePart02MovePreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hMovePiece.hPart02Object, this.movePiecePart02MovePreset, 0f, false, true, false, false);
					return;
				}
				break;
			case SGMenuNavigator.INPUTDIR.RIGHT:
				if (this.m_hMovePiece.nCurrentGridX < this.gridSize - 1)
				{
					this.m_bSnapPiecePosition = true;
					this.m_hMovePiece.nCurrentGridX++;
					if (this.movePieceRightPreset != null)
					{
						this.m_hReactHandler.RequestEvents(this.m_hMovePiece.hGameObject, this.movePieceRightPreset, 0f, false, false, false, false);
					}
					if (this.movePiecePart02MovePreset != null)
					{
						this.m_hReactHandler.RequestEvents(this.m_hMovePiece.hPart02Object, this.movePiecePart02MovePreset, 0f, false, true, false, false);
						return;
					}
				}
				else
				{
					if (this.moveDeniedRightPreset != null)
					{
						this.m_hReactHandler.RequestEvents(this.m_hMovePiece.hGameObject, this.moveDeniedRightPreset, 0f, false, true, false, false);
					}
					interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				}
				break;
			case SGMenuNavigator.INPUTDIR.DOWN:
				if (this.m_hMovePiece.nCurrentGridY >= this.gridSize - 1)
				{
					if (this.moveDeniedDownPreset != null)
					{
						this.m_hReactHandler.RequestEvents(this.m_hMovePiece.hGameObject, this.moveDeniedDownPreset, 0f, false, true, false, false);
					}
					interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					return;
				}
				this.m_bSnapPiecePosition = true;
				this.m_hMovePiece.nCurrentGridY++;
				if (this.movePieceDownPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hMovePiece.hGameObject, this.movePieceDownPreset, 0f, false, false, false, false);
				}
				if (this.movePiecePart02MovePreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hMovePiece.hPart02Object, this.movePiecePart02MovePreset, 0f, false, true, false, false);
					return;
				}
				break;
			case SGMenuNavigator.INPUTDIR.LEFT:
				if (this.m_hMovePiece.nCurrentGridX <= 0)
				{
					if (this.moveDeniedLeftPreset != null)
					{
						this.m_hReactHandler.RequestEvents(this.m_hMovePiece.hGameObject, this.moveDeniedLeftPreset, 0f, false, true, false, false);
					}
					interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					return;
				}
				this.m_bSnapPiecePosition = true;
				this.m_hMovePiece.nCurrentGridX--;
				if (this.movePieceLeftPreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hMovePiece.hGameObject, this.movePieceLeftPreset, 0f, false, false, false, false);
				}
				if (this.movePiecePart02MovePreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.m_hMovePiece.hPart02Object, this.movePiecePart02MovePreset, 0f, false, true, false, false);
					return;
				}
				break;
			default:
				return;
			}
		}
	}

	// Token: 0x06000D50 RID: 3408 RVA: 0x00060808 File Offset: 0x0005EA08
	private void SnapPiecePosition()
	{
		if (this.m_hMovePiece.hGameObject != null)
		{
			if (this.m_hMovePiece.nInitialGridX == -1)
			{
				this.m_hMovePiece.nInitialGridX = this.m_hMovePiece.nCurrentGridX;
			}
			if (this.m_hMovePiece.nInitialGridY == -1)
			{
				this.m_hMovePiece.nInitialGridY = this.m_hMovePiece.nCurrentGridY;
			}
			this.m_hMovePiece.hGameObject.transform.localPosition = new Vector3(this.gridStartX - (float)this.m_hMovePiece.nCurrentGridX * this.gridMove, this.gridStartY - (float)this.m_hMovePiece.nCurrentGridY * this.gridMove, 0f);
		}
	}

	// Token: 0x06000D51 RID: 3409 RVA: 0x000608C8 File Offset: 0x0005EAC8
	public bool CheckSolution()
	{
		if (CatacombMazeLogic.IsInitiated)
		{
			int num = CatacombMazeLogic.Instance.ResolveMazeTileIndex(this.mazeTile);
			return this.m_hMovePiece.nCurrentGridX == this.solutionX[num] && this.m_hMovePiece.nCurrentGridY == this.solutionY[num];
		}
		return false;
	}

	// Token: 0x06000D52 RID: 3410 RVA: 0x0006091C File Offset: 0x0005EB1C
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime))
		{
			if (this.m_bSnapPiecePosition)
			{
				this.SnapPiecePosition();
				if (this.m_hMovePiece.hGameObject != null && this.m_hMovePieceInRoom.hTransform != null)
				{
					this.m_hMovePieceInRoom.hTransform.localPosition = this.m_hMovePiece.hGameObject.transform.localPosition;
				}
				this.m_bSnapPiecePosition = false;
			}
			if ((!this.m_bSolved && !this.m_bFailed && this.m_bConfirmIsPushed) || SGFW.IsDebugSolveRequested())
			{
				this.m_bSolved = this.CheckSolution();
				if (SGFW.IsDebugSolveRequested())
				{
					this.m_bSolved = true;
				}
				else if (this.m_bSolved)
				{
					for (int i = 0; i < this.solvedDependencies.Count; i++)
					{
						CPanelGridLogic cpanelGridLogic = this.solvedDependencies[i];
						if (cpanelGridLogic != null && !cpanelGridLogic.CheckSolution())
						{
							this.m_bSolved = false;
						}
					}
				}
				this.m_bFailed = !this.m_bSolved;
				base.OnSolutionAttempt();
			}
		}
	}

	// Token: 0x04000E86 RID: 3718
	[HideInInspector]
	public int mazeTile;

	// Token: 0x04000E87 RID: 3719
	[HideInInspector]
	public int gridSize = 10;

	// Token: 0x04000E88 RID: 3720
	[HideInInspector]
	public float gridMove = 0.1f;

	// Token: 0x04000E89 RID: 3721
	[HideInInspector]
	public float gridStartX = 0.45f;

	// Token: 0x04000E8A RID: 3722
	[HideInInspector]
	public float gridStartY = 0.45f;

	// Token: 0x04000E8B RID: 3723
	[HideInInspector]
	public GameObject movePiece;

	// Token: 0x04000E8C RID: 3724
	[HideInInspector]
	public ReactPreset movePieceEnterPreset;

	// Token: 0x04000E8D RID: 3725
	[HideInInspector]
	public ReactPreset movePieceConfirmPreset;

	// Token: 0x04000E8E RID: 3726
	[HideInInspector]
	public ReactPreset movePieceUpPreset;

	// Token: 0x04000E8F RID: 3727
	[HideInInspector]
	public ReactPreset movePieceDownPreset;

	// Token: 0x04000E90 RID: 3728
	[HideInInspector]
	public ReactPreset movePieceLeftPreset;

	// Token: 0x04000E91 RID: 3729
	[HideInInspector]
	public ReactPreset movePieceRightPreset;

	// Token: 0x04000E92 RID: 3730
	[HideInInspector]
	public ReactPreset moveDeniedUpPreset;

	// Token: 0x04000E93 RID: 3731
	[HideInInspector]
	public ReactPreset moveDeniedDownPreset;

	// Token: 0x04000E94 RID: 3732
	[HideInInspector]
	public ReactPreset moveDeniedLeftPreset;

	// Token: 0x04000E95 RID: 3733
	[HideInInspector]
	public ReactPreset moveDeniedRightPreset;

	// Token: 0x04000E96 RID: 3734
	[HideInInspector]
	public GameObject movePiecePart02;

	// Token: 0x04000E97 RID: 3735
	[HideInInspector]
	public ReactPreset movePiecePart02EnterPreset;

	// Token: 0x04000E98 RID: 3736
	[HideInInspector]
	public ReactPreset movePiecePart02MovePreset;

	// Token: 0x04000E99 RID: 3737
	[HideInInspector]
	public ReactPreset movePiecePart02ConfirmPreset;

	// Token: 0x04000E9A RID: 3738
	[HideInInspector]
	public GameObject movePieceInRoom;

	// Token: 0x04000E9B RID: 3739
	[HideInInspector]
	public List<CPanelGridLogic> solvedDependencies = new List<CPanelGridLogic>();

	// Token: 0x04000E9C RID: 3740
	private int[] solutionX = new int[] { 5, 3, 6, 6, 4, 4, 3, 1, 3 };

	// Token: 0x04000E9D RID: 3741
	private int[] solutionY = new int[] { 1, 6, 6, 4, 1, 1, 4, 4, 6 };

	// Token: 0x04000E9E RID: 3742
	private CPanelGridLogic.MovePiece m_hMovePiece;

	// Token: 0x04000E9F RID: 3743
	private CPanelGridLogic.RoomPiece m_hMovePieceInRoom;

	// Token: 0x04000EA0 RID: 3744
	private bool m_bConfirmIsPushed;

	// Token: 0x04000EA1 RID: 3745
	private bool m_bSnapPiecePosition;

	// Token: 0x02000360 RID: 864
	protected class MovePiece
	{
		// Token: 0x040026C6 RID: 9926
		public int nCurrentGridX;

		// Token: 0x040026C7 RID: 9927
		public int nCurrentGridY;

		// Token: 0x040026C8 RID: 9928
		public int nInitialGridX = -1;

		// Token: 0x040026C9 RID: 9929
		public int nInitialGridY = -1;

		// Token: 0x040026CA RID: 9930
		public GameObject hGameObject;

		// Token: 0x040026CB RID: 9931
		public SelectableObject hSelectableObject;

		// Token: 0x040026CC RID: 9932
		public GameObject hPart02Object;
	}

	// Token: 0x02000361 RID: 865
	protected class RoomPiece
	{
		// Token: 0x040026CD RID: 9933
		public Transform hTransform;

		// Token: 0x040026CE RID: 9934
		public SGTransitionData hInitialTransform = new SGTransitionData();
	}

	// Token: 0x02000362 RID: 866
	public class CPANELGRIDSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E02 RID: 7682 RVA: 0x000EE1F0 File Offset: 0x000EC3F0
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.nCurrentGridX = hBinaryReader.ReadInt32();
			this.nCurrentGridY = hBinaryReader.ReadInt32();
		}

		// Token: 0x06001E03 RID: 7683 RVA: 0x000EE20A File Offset: 0x000EC40A
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.nCurrentGridX);
			hBinaryWriter.Write(this.nCurrentGridY);
		}

		// Token: 0x040026CF RID: 9935
		public int nCurrentGridX = -1;

		// Token: 0x040026D0 RID: 9936
		public int nCurrentGridY = -1;
	}
}
