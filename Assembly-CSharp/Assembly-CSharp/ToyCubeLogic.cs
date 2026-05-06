using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000146 RID: 326
[RequireComponent(typeof(PuzzleView))]
public class ToyCubeLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000FDF RID: 4063 RVA: 0x000801AA File Offset: 0x0007E3AA
	protected override bool WantsControllerAudio()
	{
		return false;
	}

	// Token: 0x06000FE0 RID: 4064 RVA: 0x000801B0 File Offset: 0x0007E3B0
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(1, 1);
		this.m_hPuzzleView.GetMenuNavigator().SetCustomInputRepeatTime(0.4f, 0.05f);
		hSelectableObjects = new List<SelectableObject>();
		ToyCubeLogic.PuzzleCube puzzleCube = new ToyCubeLogic.PuzzleCube();
		puzzleCube.hGameObject = this.cubeSpinObject;
		if (puzzleCube.hGameObject != null)
		{
			puzzleCube.hSelectableObject = puzzleCube.hGameObject.AddComponent<SelectableObject>();
		}
		hSelectableObjects.Add(puzzleCube.hSelectableObject);
		this.m_hPuzzleCube = puzzleCube;
		if (this.cubeSpinObject != null)
		{
			this.m_qSolvedRotation = this.cubeSpinObject.transform.rotation;
		}
		if (this.triggerInteractInRoom != null)
		{
			Interact interact = this.triggerInteractInRoom;
			interact.OnRequiredItemCallback = (Interact.RequiredItemCallback)Delegate.Combine(interact.OnRequiredItemCallback, new Interact.RequiredItemCallback(this.OnUseRequiredItem));
		}
		this.SnapCubeRotation();
	}

	// Token: 0x06000FE1 RID: 4065 RVA: 0x000802A0 File Offset: 0x0007E4A0
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_bConfirmIsPushed = false;
		this.m_bPuzzleCanBeSolved = false;
		this.m_fTimeSinceSpinRequest = float.MaxValue;
		if (this.m_hPuzzleCube.hGameObject != null)
		{
			this.m_hPuzzleCube.hGameObject.SetActive(false);
			this.m_hPuzzleCube.hGameObject.transform.localRotation = Quaternion.identity;
		}
	}

	// Token: 0x06000FE2 RID: 4066 RVA: 0x0008030A File Offset: 0x0007E50A
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
	}

	// Token: 0x06000FE3 RID: 4067 RVA: 0x0008030C File Offset: 0x0007E50C
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
	}

	// Token: 0x06000FE4 RID: 4068 RVA: 0x00080310 File Offset: 0x0007E510
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_bConfirmIsPushed = false;
		this.m_fTimeSinceSpinRequest = float.MaxValue;
		if (this.cubeParent != null && this.cubeIntroPreset != null)
		{
			this.m_hReactHandler.RequestEvents(this.cubeParent, this.cubeIntroPreset, 0f, false, false, false, false);
		}
		if (this.m_hPuzzleCube.hGameObject != null)
		{
			this.m_hPuzzleCube.hGameObject.SetActive(true);
			this.m_hPuzzleCube.hGameObject.transform.localRotation = Quaternion.identity;
		}
	}

	// Token: 0x06000FE5 RID: 4069 RVA: 0x000803AF File Offset: 0x0007E5AF
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
	}

	// Token: 0x06000FE6 RID: 4070 RVA: 0x000803B8 File Offset: 0x0007E5B8
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmIsPushed || this.m_fTimeSinceSpinRequest < this.cubeSpinDuration)
		{
			return false;
		}
		if (this.m_hReactHandler.GetTimeSinceReactsFinished() > 0f)
		{
			this.m_bConfirmIsPushed = true;
			if (this.cubeParent != null && this.cubePushPreset != null)
			{
				this.m_hReactHandler.RequestEvents(this.cubeParent, this.cubePushPreset, 0f, false, false, false, false);
			}
			this.m_hPuzzleView.RequestSelection(null, false, false);
			return true;
		}
		return false;
	}

	// Token: 0x06000FE7 RID: 4071 RVA: 0x00080454 File Offset: 0x0007E654
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmIsPushed || this.m_fTimeSinceSpinRequest < this.cubeSpinDuration)
		{
			return;
		}
		if (this.m_hPuzzleCube.hSelectableObject == hSelection && this.m_hReactHandler.GetTimeSinceReactsFinished() > 0f)
		{
			switch (nInput)
			{
			case SGMenuNavigator.INPUTDIR.UP:
				this.m_bSnapCubeRotation = true;
				this.m_fTimeSinceSpinRequest = 0f;
				this.m_fRequestedSpinDirection = -1f;
				this.m_fRequestedSpinAddedAngle = 0f;
				this.m_vRequestedSpinAxis = Vector3.right;
				this.cubeSpinSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				return;
			case SGMenuNavigator.INPUTDIR.RIGHT:
				this.m_bSnapCubeRotation = true;
				this.m_fTimeSinceSpinRequest = 0f;
				this.m_fRequestedSpinDirection = -1f;
				this.m_fRequestedSpinAddedAngle = 0f;
				this.m_vRequestedSpinAxis = Vector3.up;
				this.cubeSpinSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				break;
			case SGMenuNavigator.INPUTDIR.DOWN:
				this.m_bSnapCubeRotation = true;
				this.m_fTimeSinceSpinRequest = 0f;
				this.m_fRequestedSpinDirection = 1f;
				this.m_fRequestedSpinAddedAngle = 0f;
				this.m_vRequestedSpinAxis = Vector3.right;
				this.cubeSpinSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				return;
			case SGMenuNavigator.INPUTDIR.LEFT:
				this.m_bSnapCubeRotation = true;
				this.m_fTimeSinceSpinRequest = 0f;
				this.m_fRequestedSpinDirection = 1f;
				this.m_fRequestedSpinAddedAngle = 0f;
				this.m_vRequestedSpinAxis = Vector3.up;
				this.cubeSpinSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				return;
			default:
				return;
			}
		}
	}

	// Token: 0x06000FE8 RID: 4072 RVA: 0x0008064C File Offset: 0x0007E84C
	private void OnUseRequiredItem(InventoryItem hItem)
	{
		int num = -1;
		for (int i = 0; i < 5; i++)
		{
			if (this.possibleItems[i] != null && hItem == this.possibleItems[i])
			{
				num = i;
				break;
			}
		}
		this.m_bPuzzleCanBeSolved = hItem == this.solutionItem;
		if (num != -1)
		{
			if (this.cubeMeshFilter01 != null)
			{
				this.cubeMeshFilter01.sharedMesh = this.cubeMeshVariations01[num];
			}
			if (this.cubeMeshFilter02 != null)
			{
				this.cubeMeshFilter02.sharedMesh = this.cubeMeshVariations02[num];
			}
			if (this.cubeMeshFilter03 != null)
			{
				this.cubeMeshFilter03.sharedMesh = this.cubeMeshVariations03[num];
			}
		}
	}

	// Token: 0x06000FE9 RID: 4073 RVA: 0x00080704 File Offset: 0x0007E904
	private void SnapCubeRotation()
	{
		Vector3 vector = SGFW.GameUtils.SnapToClosest(this.cubeSpinObject.transform.localRotation * Vector3.up, 1f);
		Vector3 vector2 = SGFW.GameUtils.SnapToClosest(this.cubeSpinObject.transform.localRotation * Vector3.forward, 1f);
		this.cubeSpinObject.transform.localRotation = Quaternion.LookRotation(vector2, vector);
	}

	// Token: 0x06000FEA RID: 4074 RVA: 0x00080774 File Offset: 0x0007E974
	public bool CheckSolution()
	{
		bool flag = false;
		if (this.cubeSpinObject != null)
		{
			Vector3 vector = this.m_qSolvedRotation * Vector3.up;
			Vector3 vector2 = this.m_qSolvedRotation * Vector3.right;
			Vector3 vector3 = this.cubeSpinObject.transform.rotation * Vector3.up;
			Vector3 vector4 = this.cubeSpinObject.transform.rotation * Vector3.right;
			flag = Vector3.Dot(vector, vector3) > 0.99f && Vector3.Dot(vector2, vector4) > 0.99f;
		}
		return flag;
	}

	// Token: 0x06000FEB RID: 4075 RVA: 0x00080808 File Offset: 0x0007EA08
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceSpinRequest += fDeltaTime;
		if (this.m_fTimeSinceSpinRequest < this.cubeSpinDuration && this.cubeSpinObject != null)
		{
			float num = this.cubeSpinCurve.Evaluate(this.m_fTimeSinceSpinRequest / Mathf.Max(Mathf.Epsilon, this.cubeSpinDuration)) * 90f - this.m_fRequestedSpinAddedAngle;
			this.cubeSpinObject.transform.Rotate(this.m_vRequestedSpinAxis, num * this.m_fRequestedSpinDirection, Space.World);
			this.m_fRequestedSpinAddedAngle += num;
		}
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		if (this.m_hReactHandler.UpdateEvents(fDeltaTime) && this.m_fTimeSinceSpinRequest > this.cubeSpinDuration)
		{
			if (this.m_bSnapCubeRotation)
			{
				this.SnapCubeRotation();
				this.m_bSnapCubeRotation = false;
			}
			if ((!this.m_bSolved && !this.m_bFailed && this.m_bConfirmIsPushed) || SGFW.IsDebugSolveRequested())
			{
				this.m_bSolved = this.m_bPuzzleCanBeSolved && this.CheckSolution();
				if (SGFW.IsDebugSolveRequested())
				{
					this.m_bSolved = true;
				}
				this.m_bFailed = !this.m_bSolved;
				base.OnSolutionAttempt();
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
					return;
				}
				if (this.cubeParent != null && this.cubePushRestorePreset != null)
				{
					this.m_hReactHandler.RequestEvents(this.cubeParent, this.cubePushRestorePreset, 0f, false, false, false, false);
				}
			}
		}
	}

	// Token: 0x04001204 RID: 4612
	[HideInInspector]
	public Interact triggerInteractInRoom;

	// Token: 0x04001205 RID: 4613
	[HideInInspector]
	public InventoryItem[] possibleItems = new InventoryItem[5];

	// Token: 0x04001206 RID: 4614
	[HideInInspector]
	public MeshFilter cubeMeshFilter01;

	// Token: 0x04001207 RID: 4615
	[HideInInspector]
	public Mesh[] cubeMeshVariations01 = new Mesh[5];

	// Token: 0x04001208 RID: 4616
	[HideInInspector]
	public MeshFilter cubeMeshFilter02;

	// Token: 0x04001209 RID: 4617
	[HideInInspector]
	public Mesh[] cubeMeshVariations02 = new Mesh[5];

	// Token: 0x0400120A RID: 4618
	[HideInInspector]
	public MeshFilter cubeMeshFilter03;

	// Token: 0x0400120B RID: 4619
	[HideInInspector]
	public Mesh[] cubeMeshVariations03 = new Mesh[5];

	// Token: 0x0400120C RID: 4620
	[HideInInspector]
	public GameObject cubeParent;

	// Token: 0x0400120D RID: 4621
	[HideInInspector]
	public ReactPreset cubeIntroPreset;

	// Token: 0x0400120E RID: 4622
	[HideInInspector]
	public ReactPreset cubePushPreset;

	// Token: 0x0400120F RID: 4623
	[HideInInspector]
	public ReactPreset cubePushRestorePreset;

	// Token: 0x04001210 RID: 4624
	[HideInInspector]
	public GameObject cubeSpinObject;

	// Token: 0x04001211 RID: 4625
	[HideInInspector]
	public float cubeSpinDuration = 0.5f;

	// Token: 0x04001212 RID: 4626
	[HideInInspector]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve cubeSpinCurve = new AnimationCurve();

	// Token: 0x04001213 RID: 4627
	[HideInInspector]
	public SGScriptAudio cubeSpinSound = new SGScriptAudio();

	// Token: 0x04001214 RID: 4628
	[HideInInspector]
	public InventoryItem solutionItem;

	// Token: 0x04001215 RID: 4629
	private ToyCubeLogic.PuzzleCube m_hPuzzleCube;

	// Token: 0x04001216 RID: 4630
	private bool m_bConfirmIsPushed;

	// Token: 0x04001217 RID: 4631
	private bool m_bSnapCubeRotation;

	// Token: 0x04001218 RID: 4632
	private bool m_bPuzzleCanBeSolved;

	// Token: 0x04001219 RID: 4633
	private Quaternion m_qSolvedRotation = Quaternion.identity;

	// Token: 0x0400121A RID: 4634
	private float m_fRequestedSpinDirection = 1f;

	// Token: 0x0400121B RID: 4635
	private float m_fRequestedSpinAddedAngle;

	// Token: 0x0400121C RID: 4636
	private Vector3 m_vRequestedSpinAxis = Vector3.up;

	// Token: 0x0400121D RID: 4637
	private float m_fTimeSinceSpinRequest = float.MaxValue;

	// Token: 0x020003C1 RID: 961
	protected class PuzzleCube
	{
		// Token: 0x0400282A RID: 10282
		public const float STEPANGLE = 90f;

		// Token: 0x0400282B RID: 10283
		public GameObject hGameObject;

		// Token: 0x0400282C RID: 10284
		public SelectableObject hSelectableObject;
	}
}
