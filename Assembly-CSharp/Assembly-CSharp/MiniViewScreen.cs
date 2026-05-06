using System;
using UnityEngine;

// Token: 0x02000007 RID: 7
public class MiniViewScreen : RoomObjectBase
{
	// Token: 0x0600001A RID: 26 RVA: 0x00002911 File Offset: 0x00000B11
	public bool UseMoveLoreleiRelativeMiniView()
	{
		return this.moveLoreleiRelativeMiniView && (this.miniViewType == MiniViewScreen.MiniViewType.MiniViewCameraZone || this.miniViewType == MiniViewScreen.MiniViewType.SpecifiedCameraZone);
	}

	// Token: 0x0600001B RID: 27 RVA: 0x00002931 File Offset: 0x00000B31
	public override bool WantRoomEnterExit()
	{
		return true;
	}

	// Token: 0x0600001C RID: 28 RVA: 0x00002934 File Offset: 0x00000B34
	public override void Init()
	{
		this.m_bInitialized = true;
		this.m_hRoomParent = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<RoomParent>(base.transform);
	}

	// Token: 0x0600001D RID: 29 RVA: 0x0000294E File Offset: 0x00000B4E
	public bool IsValidAndActiveSpecifiedZone()
	{
		return this.miniViewType == MiniViewScreen.MiniViewType.SpecifiedCameraZone && !(this.specifiedCameraZone == null) && base.gameObject.activeInHierarchy;
	}

	// Token: 0x0600001E RID: 30 RVA: 0x00002978 File Offset: 0x00000B78
	private void ActivateScreen()
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		CutsceneHandler instance = CutsceneHandler.Instance;
		MiniView miniView = levelLogic.GetMiniView();
		if (miniView != null)
		{
			miniView.SetActiveMiniViewScreen(this);
		}
		switch (this.miniViewType)
		{
		case MiniViewScreen.MiniViewType.Cutscene:
		{
			levelLogic.SetFirstPersonMiniView(false);
			Transform transform = this.GetCutsceneParentTransform();
			Vector3 vector = transform.TransformPoint(this.cutscenePosition);
			Quaternion quaternion = transform.rotation * Quaternion.Euler(this.cutsceneRotation);
			this.m_nTriggeredCutscene = instance.StartCutscene(this.cutsceneAsset, vector, quaternion, -1, CutsceneHandler.StartCutsceneFlags.RunAsMiniView, new Vector3?(base.transform.position), -1, -1f);
			return;
		}
		case MiniViewScreen.MiniViewType.FirstPerson:
			levelLogic.SetFirstPersonMiniView(true);
			if (instance.IsMiniViewCutsceneInProgress())
			{
				instance.OnResetMiniView();
				return;
			}
			break;
		case MiniViewScreen.MiniViewType.MiniViewCameraZone:
		case MiniViewScreen.MiniViewType.SpecifiedCameraZone:
			levelLogic.SetFirstPersonMiniView(false);
			if (instance.IsMiniViewCutsceneInProgress())
			{
				instance.OnResetMiniView();
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x0600001F RID: 31 RVA: 0x00002A54 File Offset: 0x00000C54
	private void DeactivateScreen()
	{
		SGGameLogic gameLogic = SGFW.NoLazyCreate.GameLogic;
		FuzzyLogic fuzzyLogic = ((gameLogic != null) ? gameLogic.LevelLogic : null);
		MiniView miniView = ((fuzzyLogic != null) ? fuzzyLogic.GetMiniView() : null);
		if (miniView != null)
		{
			miniView.SetActiveMiniViewScreen(null);
		}
		MiniViewScreen.MiniViewType miniViewType = this.miniViewType;
		if (miniViewType == MiniViewScreen.MiniViewType.Cutscene)
		{
			CutsceneHandler instance = CutsceneHandler.Instance;
			if (instance.IsCutsceneInProgress(this.m_nTriggeredCutscene))
			{
				instance.OnResetMiniView();
			}
			this.m_nTriggeredCutscene = uint.MaxValue;
			return;
		}
		if (miniViewType != MiniViewScreen.MiniViewType.FirstPerson)
		{
			return;
		}
		InteractHandler.Instance.External_RemoveFlag("MINIVIEW", false);
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00002AD8 File Offset: 0x00000CD8
	private void OnEnable()
	{
		Lorelei l_hLoreleiInstance = FuzzyGameState.LoreleiState.l_hLoreleiInstance;
		if (!this.m_bInitialized || FuzzyGameState.l_bIsLoading || l_hLoreleiInstance == null)
		{
			return;
		}
		if (l_hLoreleiInstance.GetCurrentRoom() != this.m_hRoomParent)
		{
			return;
		}
		this.ActivateScreen();
	}

	// Token: 0x06000021 RID: 33 RVA: 0x00002B1E File Offset: 0x00000D1E
	private void OnDisable()
	{
		if (FuzzyGameState.l_bIsLoading)
		{
			return;
		}
		this.DeactivateScreen();
	}

	// Token: 0x06000022 RID: 34 RVA: 0x00002B2E File Offset: 0x00000D2E
	public override void OnEnterRoom()
	{
		if (base.gameObject.activeInHierarchy)
		{
			this.ActivateScreen();
		}
	}

	// Token: 0x06000023 RID: 35 RVA: 0x00002B44 File Offset: 0x00000D44
	public override void OnLeaveRoom()
	{
		if (FuzzyGameState.l_bIsLoading)
		{
			this.m_nTriggeredCutscene = uint.MaxValue;
			return;
		}
		if (base.gameObject.activeInHierarchy && this.miniViewType == MiniViewScreen.MiniViewType.Cutscene && CutsceneHandler.Instance.IsCutsceneInProgress(this.m_nTriggeredCutscene))
		{
			this.DeactivateScreen();
		}
		this.m_nTriggeredCutscene = uint.MaxValue;
	}

	// Token: 0x06000024 RID: 36 RVA: 0x00002B94 File Offset: 0x00000D94
	public Transform GetCutsceneParentTransform()
	{
		if (!(this.cutsceneParentTransform != null))
		{
			return base.transform;
		}
		return this.cutsceneParentTransform;
	}

	// Token: 0x04000023 RID: 35
	public MiniViewScreen.MiniViewType miniViewType;

	// Token: 0x04000024 RID: 36
	public CutsceneAsset cutsceneAsset;

	// Token: 0x04000025 RID: 37
	public Transform cutsceneParentTransform;

	// Token: 0x04000026 RID: 38
	public Vector3 cutscenePosition;

	// Token: 0x04000027 RID: 39
	public Vector3 cutsceneRotation;

	// Token: 0x04000028 RID: 40
	public RoomCameraZone specifiedCameraZone;

	// Token: 0x04000029 RID: 41
	public FogSettings renderSettings;

	// Token: 0x0400002A RID: 42
	public bool moveLoreleiRelativeMiniView;

	// Token: 0x0400002B RID: 43
	private RoomParent m_hRoomParent;

	// Token: 0x0400002C RID: 44
	private bool m_bInitialized;

	// Token: 0x0400002D RID: 45
	private uint m_nTriggeredCutscene = uint.MaxValue;

	// Token: 0x020001CB RID: 459
	public enum MiniViewType
	{
		// Token: 0x04001EDC RID: 7900
		Cutscene,
		// Token: 0x04001EDD RID: 7901
		FirstPerson,
		// Token: 0x04001EDE RID: 7902
		MiniViewCameraZone,
		// Token: 0x04001EDF RID: 7903
		SpecifiedCameraZone,
		// Token: 0x04001EE0 RID: 7904
		MainCamera
	}
}
