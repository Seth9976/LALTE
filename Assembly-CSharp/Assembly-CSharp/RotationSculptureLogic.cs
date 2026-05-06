using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000144 RID: 324
[RequireComponent(typeof(PuzzleView))]
public class RotationSculptureLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000FBF RID: 4031 RVA: 0x0007E570 File Offset: 0x0007C770
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		hSelectableObjects = new List<SelectableObject>();
		for (int i = 0; i < this.puzzleCubes.Length; i++)
		{
			RotationSculptureLogic.PuzzleCube puzzleCube = new RotationSculptureLogic.PuzzleCube();
			puzzleCube.hGameObject = this.puzzleCubes[i];
			if (puzzleCube.hGameObject != null)
			{
				puzzleCube.hSelectableObject = puzzleCube.hGameObject.AddComponent<SelectableObject>();
			}
			this.m_hPuzzleCubes.Add(puzzleCube);
			hSelectableObjects.Add(puzzleCube.hSelectableObject);
			RotationSculptureLogic.RoomCube roomCube = new RotationSculptureLogic.RoomCube();
			if (this.puzzleCubesInRoom[i] != null)
			{
				roomCube.hTransform = this.puzzleCubesInRoom[i].transform;
				roomCube.hInitialTransform.CopyFromTransform(roomCube.hTransform);
			}
			this.m_hPuzzleCubesInRoom.Add(roomCube);
		}
		this.SnapCubeRotation();
	}

	// Token: 0x06000FC0 RID: 4032 RVA: 0x0007E653 File Offset: 0x0007C853
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		hNonBatchableObjects.AddRange(this.puzzleCubesInRoom);
	}

	// Token: 0x06000FC1 RID: 4033 RVA: 0x0007E664 File Offset: 0x0007C864
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_bConfirmIsPushed = false;
		for (int i = 0; i < this.m_hPuzzleCubes.Count; i++)
		{
			RotationSculptureLogic.PuzzleCube puzzleCube = this.m_hPuzzleCubes[i];
			RotationSculptureLogic.RoomCube roomCube = this.m_hPuzzleCubesInRoom[i];
			if (puzzleCube.hGameObject != null)
			{
				if (!bLoadState)
				{
					puzzleCube.nCurrentStep = puzzleCube.nInitialStep;
				}
				puzzleCube.hGameObject.transform.localRotation = Quaternion.Euler(0f, (float)puzzleCube.nCurrentStep * 90f, 0f);
			}
			if (roomCube.hTransform != null)
			{
				roomCube.hInitialTransform.CopyToTransform(roomCube.hTransform);
				roomCube.hTransform.localRotation = roomCube.hTransform.localRotation * puzzleCube.hGameObject.transform.localRotation;
			}
		}
	}

	// Token: 0x06000FC2 RID: 4034 RVA: 0x0007E748 File Offset: 0x0007C948
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			RotationSculptureLogic.ROTATIONSCULPTURESTATE rotationsculpturestate = (RotationSculptureLogic.ROTATIONSCULPTURESTATE)objectstate;
			for (int i = 0; i < this.m_hPuzzleCubes.Count; i++)
			{
				this.m_hPuzzleCubes[i].nCurrentStep = rotationsculpturestate.hCurrentSteps[i];
			}
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06000FC3 RID: 4035 RVA: 0x0007E7A8 File Offset: 0x0007C9A8
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		RotationSculptureLogic.ROTATIONSCULPTURESTATE rotationsculpturestate = new RotationSculptureLogic.ROTATIONSCULPTURESTATE();
		rotationsculpturestate.hCurrentSteps.Clear();
		for (int i = 0; i < this.m_hPuzzleCubes.Count; i++)
		{
			RotationSculptureLogic.PuzzleCube puzzleCube = this.m_hPuzzleCubes[i];
			rotationsculpturestate.hCurrentSteps.Add(puzzleCube.nCurrentStep);
		}
		hSaveData.hObjectStates.Add(this, rotationsculpturestate);
	}

	// Token: 0x06000FC4 RID: 4036 RVA: 0x0007E808 File Offset: 0x0007CA08
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_bConfirmIsPushed = false;
		for (int i = 0; i < this.m_hPuzzleCubes.Count; i++)
		{
			RotationSculptureLogic.PuzzleCube puzzleCube = this.m_hPuzzleCubes[i];
			if (puzzleCube.hGameObject != null && puzzleCube.nCurrentStep != -1)
			{
				puzzleCube.hGameObject.transform.localRotation = Quaternion.Euler(0f, (float)puzzleCube.nCurrentStep * 90f, 0f);
			}
		}
		for (int j = 0; j < this.enterEvents.Count; j++)
		{
			PuzzleViewLogicShared.PuzzleSolutionEvent puzzleSolutionEvent = this.enterEvents[j];
			if (puzzleSolutionEvent.hReactPreset != null)
			{
				this.m_hReactHandler.RequestEvents(puzzleSolutionEvent.hTarget, puzzleSolutionEvent.hReactPreset, 0f, false, false, false, false);
			}
		}
	}

	// Token: 0x06000FC5 RID: 4037 RVA: 0x0007E8D9 File Offset: 0x0007CAD9
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
	}

	// Token: 0x06000FC6 RID: 4038 RVA: 0x0007E8E4 File Offset: 0x0007CAE4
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
			for (int i = 0; i < this.exitEvents.Count; i++)
			{
				PuzzleViewLogicShared.PuzzleSolutionEvent puzzleSolutionEvent = this.exitEvents[i];
				if (puzzleSolutionEvent.hReactPreset != null)
				{
					this.m_hReactHandler.RequestEvents(puzzleSolutionEvent.hTarget, puzzleSolutionEvent.hReactPreset, 0f, false, false, false, false);
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000FC7 RID: 4039 RVA: 0x0007E988 File Offset: 0x0007CB88
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmIsPushed)
		{
			return;
		}
		int i = 0;
		while (i < this.m_hPuzzleCubes.Count)
		{
			RotationSculptureLogic.PuzzleCube puzzleCube = this.m_hPuzzleCubes[i];
			if (puzzleCube.hSelectableObject == hSelection)
			{
				switch (nInput)
				{
				case SGMenuNavigator.INPUTDIR.UP:
					if (i > 0)
					{
						this.m_hPuzzleView.RequestSelection(this.m_hPuzzleCubes[i - 1].hSelectableObject, false, false);
						return;
					}
					interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					return;
				case SGMenuNavigator.INPUTDIR.RIGHT:
					if (!this.m_hReactHandler.IsEventsFinished(puzzleCube.hGameObject))
					{
						return;
					}
					this.m_bSnapCubeRotation = true;
					if (this.cubeSpinRightPreset != null)
					{
						this.m_hReactHandler.RequestEvents(puzzleCube.hGameObject, this.cubeSpinRightPreset, 0f, false, false, false, false);
						return;
					}
					return;
				case SGMenuNavigator.INPUTDIR.DOWN:
					if (i < this.m_hPuzzleCubes.Count - 1)
					{
						this.m_hPuzzleView.RequestSelection(this.m_hPuzzleCubes[i + 1].hSelectableObject, false, false);
						return;
					}
					interactShared.puzzleViewNoSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					return;
				case SGMenuNavigator.INPUTDIR.LEFT:
					if (!this.m_hReactHandler.IsEventsFinished(puzzleCube.hGameObject))
					{
						return;
					}
					this.m_bSnapCubeRotation = true;
					if (this.cubeSpinLeftPreset != null)
					{
						this.m_hReactHandler.RequestEvents(puzzleCube.hGameObject, this.cubeSpinLeftPreset, 0f, false, false, false, false);
						return;
					}
					return;
				default:
					return;
				}
			}
			else
			{
				i++;
			}
		}
	}

	// Token: 0x06000FC8 RID: 4040 RVA: 0x0007EB48 File Offset: 0x0007CD48
	private int GetStepFromRotation(Quaternion qRotation)
	{
		float num;
		for (num = Vector3.SignedAngle(Vector3.forward, qRotation * Vector3.forward, Vector3.up); num < 0f; num += 360f)
		{
		}
		num -= (float)((int)(num / 360f) * 360);
		return (int)((num + 1f) / 90f) % 4;
	}

	// Token: 0x06000FC9 RID: 4041 RVA: 0x0007EBA4 File Offset: 0x0007CDA4
	private void SnapCubeRotation()
	{
		for (int i = 0; i < this.m_hPuzzleCubes.Count; i++)
		{
			RotationSculptureLogic.PuzzleCube puzzleCube = this.m_hPuzzleCubes[i];
			if (puzzleCube.hGameObject != null)
			{
				puzzleCube.nCurrentStep = this.GetStepFromRotation(puzzleCube.hGameObject.transform.localRotation);
				if (puzzleCube.nInitialStep == -1)
				{
					puzzleCube.nInitialStep = puzzleCube.nCurrentStep;
				}
				puzzleCube.hGameObject.transform.localRotation = Quaternion.Euler(0f, (float)puzzleCube.nCurrentStep * 90f, 0f);
			}
		}
	}

	// Token: 0x06000FCA RID: 4042 RVA: 0x0007EC44 File Offset: 0x0007CE44
	public bool CheckSolution()
	{
		bool flag = false;
		int num = this.solution;
		if (num != 1)
		{
			switch (num)
			{
			case 4:
				flag = this.m_hPuzzleCubes[0].nCurrentStep == 0 && (this.m_hPuzzleCubes[1].nCurrentStep == 1 || this.m_hPuzzleCubes[1].nCurrentStep == 2);
				break;
			case 7:
				flag = this.m_hPuzzleCubes[0].nCurrentStep == 2 && this.m_hPuzzleCubes[1].nCurrentStep == 1;
				break;
			case 8:
				flag = this.m_hPuzzleCubes[0].nCurrentStep == 3 && (this.m_hPuzzleCubes[1].nCurrentStep == 0 || this.m_hPuzzleCubes[1].nCurrentStep == 3);
				break;
			}
		}
		else
		{
			flag = this.m_hPuzzleCubes[0].nCurrentStep == 1 && this.m_hPuzzleCubes[1].nCurrentStep == 1;
		}
		return flag;
	}

	// Token: 0x06000FCB RID: 4043 RVA: 0x0007ED68 File Offset: 0x0007CF68
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime))
		{
			if (this.m_bSnapCubeRotation)
			{
				this.SnapCubeRotation();
				for (int i = 0; i < this.m_hPuzzleCubes.Count; i++)
				{
					RotationSculptureLogic.PuzzleCube puzzleCube = this.m_hPuzzleCubes[i];
					RotationSculptureLogic.RoomCube roomCube = this.m_hPuzzleCubesInRoom[i];
					if (puzzleCube.hGameObject != null && roomCube.hTransform != null)
					{
						roomCube.hInitialTransform.CopyToTransform(roomCube.hTransform);
						roomCube.hTransform.localRotation = roomCube.hTransform.localRotation * puzzleCube.hGameObject.transform.localRotation;
					}
				}
				this.m_bSnapCubeRotation = false;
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
					for (int j = 0; j < this.solvedDependencies.Count; j++)
					{
						RotationSculptureLogic rotationSculptureLogic = this.solvedDependencies[j];
						if (rotationSculptureLogic != null && !rotationSculptureLogic.CheckSolution())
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

	// Token: 0x040011CF RID: 4559
	[HideInInspector]
	public int solution = 1;

	// Token: 0x040011D0 RID: 4560
	[HideInInspector]
	public GameObject[] puzzleCubes = new GameObject[2];

	// Token: 0x040011D1 RID: 4561
	[HideInInspector]
	public ReactPreset cubeSpinLeftPreset;

	// Token: 0x040011D2 RID: 4562
	[HideInInspector]
	public ReactPreset cubeSpinRightPreset;

	// Token: 0x040011D3 RID: 4563
	[HideInInspector]
	public GameObject[] puzzleCubesInRoom = new GameObject[2];

	// Token: 0x040011D4 RID: 4564
	[HideInInspector]
	public List<RotationSculptureLogic> solvedDependencies = new List<RotationSculptureLogic>();

	// Token: 0x040011D5 RID: 4565
	[HideInInspector]
	[NonSerialized]
	public bool enterEventsFoldOut;

	// Token: 0x040011D6 RID: 4566
	[HideInInspector]
	public List<PuzzleViewLogicShared.PuzzleSolutionEvent> enterEvents = new List<PuzzleViewLogicShared.PuzzleSolutionEvent>();

	// Token: 0x040011D7 RID: 4567
	[HideInInspector]
	[NonSerialized]
	public bool exitEventsFoldOut;

	// Token: 0x040011D8 RID: 4568
	[HideInInspector]
	public List<PuzzleViewLogicShared.PuzzleSolutionEvent> exitEvents = new List<PuzzleViewLogicShared.PuzzleSolutionEvent>();

	// Token: 0x040011D9 RID: 4569
	private List<RotationSculptureLogic.PuzzleCube> m_hPuzzleCubes = new List<RotationSculptureLogic.PuzzleCube>();

	// Token: 0x040011DA RID: 4570
	private List<RotationSculptureLogic.RoomCube> m_hPuzzleCubesInRoom = new List<RotationSculptureLogic.RoomCube>();

	// Token: 0x040011DB RID: 4571
	private bool m_bConfirmIsPushed;

	// Token: 0x040011DC RID: 4572
	private bool m_bSnapCubeRotation;

	// Token: 0x020003BB RID: 955
	protected class PuzzleCube
	{
		// Token: 0x04002816 RID: 10262
		public const float STEPANGLE = 90f;

		// Token: 0x04002817 RID: 10263
		public int nCurrentStep = -1;

		// Token: 0x04002818 RID: 10264
		public int nInitialStep = -1;

		// Token: 0x04002819 RID: 10265
		public GameObject hGameObject;

		// Token: 0x0400281A RID: 10266
		public SelectableObject hSelectableObject;
	}

	// Token: 0x020003BC RID: 956
	protected class RoomCube
	{
		// Token: 0x0400281B RID: 10267
		public Transform hTransform;

		// Token: 0x0400281C RID: 10268
		public SGTransitionData hInitialTransform = new SGTransitionData();
	}

	// Token: 0x020003BD RID: 957
	public class ROTATIONSCULPTURESTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E7E RID: 7806 RVA: 0x000EF13C File Offset: 0x000ED33C
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.hCurrentSteps.Clear();
			for (int i = 0; i < 2; i++)
			{
				this.hCurrentSteps.Add(hBinaryReader.ReadInt32());
			}
		}

		// Token: 0x06001E7F RID: 7807 RVA: 0x000EF174 File Offset: 0x000ED374
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			for (int i = 0; i < 2; i++)
			{
				hBinaryWriter.Write(this.hCurrentSteps[i]);
			}
		}

		// Token: 0x0400281D RID: 10269
		public List<int> hCurrentSteps = new List<int>();
	}
}
