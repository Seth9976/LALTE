using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000118 RID: 280
[RequireComponent(typeof(PuzzleView))]
public class CPanelFlipLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000D35 RID: 3381 RVA: 0x0005F25D File Offset: 0x0005D45D
	protected override bool WantsControllerAudio()
	{
		return false;
	}

	// Token: 0x06000D36 RID: 3382 RVA: 0x0005F260 File Offset: 0x0005D460
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hLevelReactHandler = SGFW.GameLogic.LevelLogic.GetReactHandler();
		hSelectableObjects = new List<SelectableObject>();
		this.m_hPanel = new CPanelFlipLogic.PuzzlePanel();
		this.m_hPanel.hGameObject = this.panelPush;
		if (this.m_hPanel.hGameObject != null)
		{
			this.m_hPanel.hSelectableObject = this.m_hPanel.hGameObject.AddComponent<SelectableObject>();
		}
		this.m_hPanelYaw = new CPanelFlipLogic.PuzzlePanel();
		this.m_hPanelYaw.hGameObject = this.panelYaw;
		this.m_hPanelRoll = new CPanelFlipLogic.PuzzlePanel();
		this.m_hPanelRoll.hGameObject = this.panelRoll;
		hSelectableObjects.Add(this.m_hPanel.hSelectableObject);
		this.m_hPanelYawInRoom = new CPanelFlipLogic.RoomPanel();
		if (this.panelYawInRoom != null)
		{
			this.m_hPanelYawInRoom.hTransform = this.panelYawInRoom.transform;
			this.m_hPanelYawInRoom.hInitialTransform.CopyFromTransform(this.m_hPanelYawInRoom.hTransform);
		}
		this.m_hPanelRollInRoom = new CPanelFlipLogic.RoomPanel();
		if (this.panelRollInRoom != null)
		{
			this.m_hPanelRollInRoom.hTransform = this.panelRollInRoom.transform;
			this.m_hPanelRollInRoom.hInitialTransform.CopyFromTransform(this.m_hPanelRollInRoom.hTransform);
		}
	}

	// Token: 0x06000D37 RID: 3383 RVA: 0x0005F3CF File Offset: 0x0005D5CF
	public override void GetNonBatchableObjects(List<GameObject> hNonBatchableObjects)
	{
		hNonBatchableObjects.Add(this.mazeTileInRoom);
		hNonBatchableObjects.Add(this.panelYawInRoom);
		hNonBatchableObjects.Add(this.panelRollInRoom);
	}

	// Token: 0x06000D38 RID: 3384 RVA: 0x0005F3F8 File Offset: 0x0005D5F8
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_bConfirmIsPushed = false;
		if (!bLoadState)
		{
			this.m_hPanelYaw.hGameObject.transform.localRotation = Quaternion.identity;
			this.m_hPanelRoll.hGameObject.transform.localRotation = Quaternion.identity;
		}
		if (this.m_hPanelYaw.hGameObject != null && this.m_hPanelYawInRoom.hTransform != null)
		{
			this.m_hPanelYawInRoom.hTransform.localRotation = this.m_hPanelYaw.hGameObject.transform.localRotation;
		}
		if (this.m_hPanelRoll.hGameObject != null && this.m_hPanelRollInRoom.hTransform != null)
		{
			this.m_hPanelRollInRoom.hTransform.localRotation = this.m_hPanelRoll.hGameObject.transform.localRotation;
		}
	}

	// Token: 0x06000D39 RID: 3385 RVA: 0x0005F4E0 File Offset: 0x0005D6E0
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			CPanelFlipLogic.CPANELFLIPSTATE cpanelflipstate = (CPanelFlipLogic.CPANELFLIPSTATE)objectstate;
			this.m_hPanelRoll.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, (float)cpanelflipstate.nPanelRotation * 90f);
			if (cpanelflipstate.bPanelFlipped)
			{
				this.m_hPanelYaw.hGameObject.transform.localRotation = Quaternion.Euler(180f, 0f, 0f);
			}
			else
			{
				this.m_hPanelYaw.hGameObject.transform.localRotation = Quaternion.identity;
			}
			this.OnPuzzleViewReset(true);
		}
		this.OnPuzzleViewReset(true);
	}

	// Token: 0x06000D3A RID: 3386 RVA: 0x0005F594 File Offset: 0x0005D794
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		CPanelFlipLogic.CPANELFLIPSTATE cpanelflipstate = new CPanelFlipLogic.CPANELFLIPSTATE();
		cpanelflipstate.nPanelRotation = this.GetCurrentPanelRotation();
		cpanelflipstate.bPanelFlipped = this.IsPanelFlipped();
		hSaveData.hObjectStates.Add(this, cpanelflipstate);
	}

	// Token: 0x06000D3B RID: 3387 RVA: 0x0005F5CC File Offset: 0x0005D7CC
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_bConfirmIsPushed = false;
		if (this.enterPreset != null)
		{
			this.m_hReactHandler.RequestEvents(this.m_hPanel.hGameObject, this.enterPreset, 0f, false, false, false, false);
		}
		this.m_hPuzzleView.RequestSelection(this.m_hPanel.hSelectableObject, true, true);
		int currentPanelRotation = this.GetCurrentPanelRotation();
		if (currentPanelRotation == 1 || currentPanelRotation == 3)
		{
			if (this.flipScrewInPreset != null)
			{
				float totalDuration = this.flipScrewInPreset.GetTotalDuration();
				this.m_hReactHandler.RequestEvents(this.flipScrew01, this.flipScrewInPreset, totalDuration, false, false, true, false);
				this.m_hReactHandler.RequestEvents(this.flipScrew03, this.flipScrewInPreset, totalDuration, false, false, true, false);
			}
			if (this.flipScrewOutPreset != null)
			{
				float totalDuration2 = this.flipScrewOutPreset.GetTotalDuration();
				this.m_hReactHandler.RequestEvents(this.flipScrew02, this.flipScrewOutPreset, totalDuration2, false, false, true, false);
				this.m_hReactHandler.RequestEvents(this.flipScrew04, this.flipScrewOutPreset, totalDuration2, false, false, true, false);
			}
		}
	}

	// Token: 0x06000D3C RID: 3388 RVA: 0x0005F6E7 File Offset: 0x0005D8E7
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
	}

	// Token: 0x06000D3D RID: 3389 RVA: 0x0005F6F0 File Offset: 0x0005D8F0
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmIsPushed)
		{
			return false;
		}
		if (this.IsReactsFinished())
		{
			this.m_bConfirmIsPushed = true;
			if (this.confirmPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.m_hPanel.hGameObject, this.confirmPreset, 0f, false, false, false, false);
			}
			if (this.m_hPanelYaw.hGameObject != null && this.m_hPanelYawInRoom.hTransform != null)
			{
				this.m_hPanelYawInRoom.hTransform.localRotation = this.m_hPanelYaw.hGameObject.transform.localRotation;
			}
			if (this.m_hPanelRoll.hGameObject != null && this.m_hPanelRollInRoom.hTransform != null)
			{
				this.m_hPanelRollInRoom.hTransform.localRotation = this.m_hPanelRoll.hGameObject.transform.localRotation;
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000D3E RID: 3390 RVA: 0x0005F7F8 File Offset: 0x0005D9F8
	private void ToggleScrews()
	{
		switch (this.GetCurrentPanelRotation())
		{
		case 0:
		case 2:
			if (this.flipScrewInPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.flipScrew01, this.flipScrewInPreset, 0f, false, false, false, false);
				this.m_hReactHandler.RequestEvents(this.flipScrew03, this.flipScrewInPreset, 0f, false, false, false, false);
			}
			if (this.flipScrewOutPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.flipScrew02, this.flipScrewOutPreset, 0f, false, false, false, false);
				this.m_hReactHandler.RequestEvents(this.flipScrew04, this.flipScrewOutPreset, 0f, false, false, false, false);
			}
			break;
		case 1:
		case 3:
			if (this.flipScrewInPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.flipScrew02, this.flipScrewInPreset, 0f, false, false, false, false);
				this.m_hReactHandler.RequestEvents(this.flipScrew04, this.flipScrewInPreset, 0f, false, false, false, false);
			}
			if (this.flipScrewOutPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.flipScrew01, this.flipScrewOutPreset, 0f, false, false, false, false);
				this.m_hReactHandler.RequestEvents(this.flipScrew03, this.flipScrewOutPreset, 0f, false, false, false, false);
				return;
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x06000D3F RID: 3391 RVA: 0x0005F960 File Offset: 0x0005DB60
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmIsPushed)
		{
			return;
		}
		if (this.IsReactsFinished())
		{
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.UP:
				if (Vector3.Dot(Vector3.right, this.m_hPanelYaw.hGameObject.transform.right) > 0.99f)
				{
					if (this.yawUpPreset != null)
					{
						this.m_hLevelReactHandler.RequestEvents(this.m_hPanelYaw.hGameObject, this.yawUpPreset, 0f, false, false, false, false);
						return;
					}
				}
				else if (Vector3.Dot(Vector3.left, this.m_hPanelYaw.hGameObject.transform.right) > 0.99f)
				{
					if (this.yawDownPreset != null)
					{
						this.m_hLevelReactHandler.RequestEvents(this.m_hPanelYaw.hGameObject, this.yawDownPreset, 0f, false, false, false, false);
						return;
					}
				}
				else if (Vector3.Dot(Vector3.right, this.m_hPanelYaw.hGameObject.transform.up) > 0.99f)
				{
					if (this.yawRightPreset != null)
					{
						this.m_hLevelReactHandler.RequestEvents(this.m_hPanelYaw.hGameObject, this.yawRightPreset, 0f, false, false, false, false);
						return;
					}
				}
				else if (this.yawLeftPreset != null)
				{
					this.m_hLevelReactHandler.RequestEvents(this.m_hPanelYaw.hGameObject, this.yawLeftPreset, 0f, false, false, false, false);
					return;
				}
				break;
			case SGMenuNavigator.INPUTDIR.RIGHT:
				if (this.rollRightPreset != null)
				{
					this.m_hLevelReactHandler.RequestEvents(this.m_hPanelRoll.hGameObject, this.rollRightPreset, 0f, false, false, false, false);
				}
				this.ToggleScrews();
				return;
			case SGMenuNavigator.INPUTDIR.DOWN:
				if (Vector3.Dot(Vector3.right, this.m_hPanelYaw.hGameObject.transform.right) > 0.99f)
				{
					if (this.yawDownPreset != null)
					{
						this.m_hLevelReactHandler.RequestEvents(this.m_hPanelYaw.hGameObject, this.yawDownPreset, 0f, false, false, false, false);
						return;
					}
				}
				else if (Vector3.Dot(Vector3.left, this.m_hPanelYaw.hGameObject.transform.right) > 0.99f)
				{
					if (this.yawUpPreset != null)
					{
						this.m_hLevelReactHandler.RequestEvents(this.m_hPanelYaw.hGameObject, this.yawUpPreset, 0f, false, false, false, false);
						return;
					}
				}
				else if (Vector3.Dot(Vector3.right, this.m_hPanelYaw.hGameObject.transform.up) > 0.99f)
				{
					if (this.yawLeftPreset != null)
					{
						this.m_hLevelReactHandler.RequestEvents(this.m_hPanelYaw.hGameObject, this.yawLeftPreset, 0f, false, false, false, false);
						return;
					}
				}
				else if (this.yawRightPreset != null)
				{
					this.m_hLevelReactHandler.RequestEvents(this.m_hPanelYaw.hGameObject, this.yawRightPreset, 0f, false, false, false, false);
				}
				break;
			case SGMenuNavigator.INPUTDIR.LEFT:
				if (this.rollLeftPreset != null)
				{
					this.m_hLevelReactHandler.RequestEvents(this.m_hPanelRoll.hGameObject, this.rollLeftPreset, 0f, false, false, false, false);
				}
				this.ToggleScrews();
				return;
			default:
				return;
			}
		}
	}

	// Token: 0x06000D40 RID: 3392 RVA: 0x0005FCB9 File Offset: 0x0005DEB9
	private bool IsPanelFlipped()
	{
		return Vector3.Dot(Vector3.back, this.m_hPanelYaw.hGameObject.transform.forward) > 0.99f;
	}

	// Token: 0x06000D41 RID: 3393 RVA: 0x0005FCE4 File Offset: 0x0005DEE4
	private int GetCurrentPanelRotation()
	{
		int num = 0;
		if (Vector3.Dot(Vector3.left, this.m_hPanelYaw.hGameObject.transform.up) > 0.99f)
		{
			num = 1;
		}
		else if (Vector3.Dot(Vector3.down, this.m_hPanelYaw.hGameObject.transform.up) > 0.99f)
		{
			num = 2;
		}
		else if (Vector3.Dot(Vector3.right, this.m_hPanelYaw.hGameObject.transform.up) > 0.99f)
		{
			num = 3;
		}
		return num;
	}

	// Token: 0x06000D42 RID: 3394 RVA: 0x0005FD70 File Offset: 0x0005DF70
	public bool CheckSolution()
	{
		if (CatacombMazeLogic.IsInitiated)
		{
			bool flag;
			int num;
			CatacombMazeLogic.Instance.ResolveMazeTileIndex(this.mazeTile, out flag, out num);
			return this.IsPanelFlipped() == flag && this.GetCurrentPanelRotation() == num;
		}
		return false;
	}

	// Token: 0x06000D43 RID: 3395 RVA: 0x0005FDB0 File Offset: 0x0005DFB0
	private bool IsReactsFinished()
	{
		return this.m_hReactHandler.GetTimeSinceReactsFinished() > 0f && this.m_hLevelReactHandler.IsEventsFinished(this.m_hPanelRoll.hGameObject) && this.m_hLevelReactHandler.IsEventsFinished(this.m_hPanelYaw.hGameObject);
	}

	// Token: 0x06000D44 RID: 3396 RVA: 0x0005FE00 File Offset: 0x0005E000
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime) && this.IsReactsFinished() && ((!this.m_bSolved && !this.m_bFailed && this.m_bConfirmIsPushed) || SGFW.IsDebugSolveRequested()))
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
					CPanelFlipLogic cpanelFlipLogic = this.solvedDependencies[i];
					if (cpanelFlipLogic != null && !cpanelFlipLogic.CheckSolution())
					{
						this.m_bSolved = false;
					}
				}
			}
			this.m_bFailed = !this.m_bSolved;
			base.OnSolutionAttempt();
		}
	}

	// Token: 0x04000E69 RID: 3689
	[HideInInspector]
	public int mazeTile;

	// Token: 0x04000E6A RID: 3690
	[HideInInspector]
	public GameObject panelPush;

	// Token: 0x04000E6B RID: 3691
	[HideInInspector]
	public ReactPreset enterPreset;

	// Token: 0x04000E6C RID: 3692
	[HideInInspector]
	public ReactPreset confirmPreset;

	// Token: 0x04000E6D RID: 3693
	[HideInInspector]
	public GameObject panelRoll;

	// Token: 0x04000E6E RID: 3694
	[HideInInspector]
	public ReactPreset rollLeftPreset;

	// Token: 0x04000E6F RID: 3695
	[HideInInspector]
	public ReactPreset rollRightPreset;

	// Token: 0x04000E70 RID: 3696
	[HideInInspector]
	public GameObject panelYaw;

	// Token: 0x04000E71 RID: 3697
	[HideInInspector]
	public ReactPreset yawUpPreset;

	// Token: 0x04000E72 RID: 3698
	[HideInInspector]
	public ReactPreset yawDownPreset;

	// Token: 0x04000E73 RID: 3699
	[HideInInspector]
	public ReactPreset yawLeftPreset;

	// Token: 0x04000E74 RID: 3700
	[HideInInspector]
	public ReactPreset yawRightPreset;

	// Token: 0x04000E75 RID: 3701
	[HideInInspector]
	public GameObject flipScrew01;

	// Token: 0x04000E76 RID: 3702
	[HideInInspector]
	public GameObject flipScrew02;

	// Token: 0x04000E77 RID: 3703
	[HideInInspector]
	public GameObject flipScrew03;

	// Token: 0x04000E78 RID: 3704
	[HideInInspector]
	public GameObject flipScrew04;

	// Token: 0x04000E79 RID: 3705
	[HideInInspector]
	public ReactPreset flipScrewInPreset;

	// Token: 0x04000E7A RID: 3706
	[HideInInspector]
	public ReactPreset flipScrewOutPreset;

	// Token: 0x04000E7B RID: 3707
	[HideInInspector]
	public GameObject panelRollInRoom;

	// Token: 0x04000E7C RID: 3708
	[HideInInspector]
	public GameObject panelYawInRoom;

	// Token: 0x04000E7D RID: 3709
	[HideInInspector]
	public GameObject mazeTileInRoom;

	// Token: 0x04000E7E RID: 3710
	[HideInInspector]
	public List<CPanelFlipLogic> solvedDependencies = new List<CPanelFlipLogic>();

	// Token: 0x04000E7F RID: 3711
	private CPanelFlipLogic.PuzzlePanel m_hPanel;

	// Token: 0x04000E80 RID: 3712
	private CPanelFlipLogic.PuzzlePanel m_hPanelYaw;

	// Token: 0x04000E81 RID: 3713
	private CPanelFlipLogic.PuzzlePanel m_hPanelRoll;

	// Token: 0x04000E82 RID: 3714
	private CPanelFlipLogic.RoomPanel m_hPanelYawInRoom;

	// Token: 0x04000E83 RID: 3715
	private CPanelFlipLogic.RoomPanel m_hPanelRollInRoom;

	// Token: 0x04000E84 RID: 3716
	private bool m_bConfirmIsPushed;

	// Token: 0x04000E85 RID: 3717
	private ReactHandler m_hLevelReactHandler;

	// Token: 0x0200035D RID: 861
	protected class PuzzlePanel
	{
		// Token: 0x040026C0 RID: 9920
		public GameObject hGameObject;

		// Token: 0x040026C1 RID: 9921
		public SelectableObject hSelectableObject;
	}

	// Token: 0x0200035E RID: 862
	protected class RoomPanel
	{
		// Token: 0x040026C2 RID: 9922
		public Transform hTransform;

		// Token: 0x040026C3 RID: 9923
		public SGTransitionData hInitialTransform = new SGTransitionData();
	}

	// Token: 0x0200035F RID: 863
	public class CPANELFLIPSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001DFD RID: 7677 RVA: 0x000EE18B File Offset: 0x000EC38B
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.nPanelRotation = hBinaryReader.ReadInt32();
			this.bPanelFlipped = hBinaryReader.ReadBoolean();
		}

		// Token: 0x06001DFE RID: 7678 RVA: 0x000EE1A5 File Offset: 0x000EC3A5
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.nPanelRotation);
			hBinaryWriter.Write(this.bPanelFlipped);
		}

		// Token: 0x040026C4 RID: 9924
		public int nPanelRotation;

		// Token: 0x040026C5 RID: 9925
		public bool bPanelFlipped;
	}
}
