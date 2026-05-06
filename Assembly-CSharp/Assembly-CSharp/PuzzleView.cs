using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000140 RID: 320
public class PuzzleView : MonoBehaviour
{
	// Token: 0x06000F7D RID: 3965 RVA: 0x0007C1B4 File Offset: 0x0007A3B4
	public SGMenuNavigator GetMenuNavigator()
	{
		return this.m_hMenuNavigator;
	}

	// Token: 0x06000F7E RID: 3966 RVA: 0x0007C1BC File Offset: 0x0007A3BC
	public void Init()
	{
		this.m_hMenuNavigator.SetSelectionWrapMode(SGMenuNavigator.SelectionWrapMode.Free);
		this.m_hMenuNavigator.SetNumOptions(1, 0);
		this.m_hTransform = base.transform;
		this.m_hInteractParent = base.GetComponent<Interact>();
		if (this.m_hInteractParent == null)
		{
			this.m_hInteractParent = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<Interact>(base.transform);
		}
		this.m_hCustomLogic = base.GetComponent<IPuzzleViewLogic>();
		if (this.m_hCustomLogic != null)
		{
			this.m_hCustomLogic.Init(out this.m_hSelectableObjects);
		}
		else
		{
			base.GetComponentsInChildren<SelectableObject>(true, this.m_hSelectableObjects);
		}
		for (int i = 0; i < this.m_hSelectableObjects.Count; i++)
		{
			if (this.m_hSelectableObjects[i] != null)
			{
				this.m_hSelectableObjects[i].Init(null);
			}
		}
	}

	// Token: 0x06000F7F RID: 3967 RVA: 0x0007C28C File Offset: 0x0007A48C
	public void OnReset(bool bLoadState = false)
	{
		this.m_nActivateFrameIndex = -1;
		this.m_nSelectedIndex = -1;
		this.m_bConfirmButtonReleasePending = false;
		this.m_fConfirmButtonTimeUntilRepeat = -1f;
		this.m_hMenuNavigator.Reset();
		for (int i = 0; i < this.m_hSelectableObjects.Count; i++)
		{
			if (this.m_hSelectableObjects[i] != null)
			{
				this.m_hSelectableObjects[i].OnReset();
			}
		}
		this.backgroundLoopSound.Stop(true, 0f, true);
		if (this.m_hCustomLogic != null)
		{
			this.m_hCustomLogic.OnPuzzleViewReset(bLoadState);
		}
	}

	// Token: 0x06000F80 RID: 3968 RVA: 0x0007C325 File Offset: 0x0007A525
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		if (this.m_hCustomLogic != null)
		{
			this.m_hCustomLogic.OnPuzzleViewLoadState(hLoadData);
		}
		this.OnReset(true);
	}

	// Token: 0x06000F81 RID: 3969 RVA: 0x0007C342 File Offset: 0x0007A542
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		if (this.m_hCustomLogic != null)
		{
			this.m_hCustomLogic.OnPuzzleViewSaveState(hSaveData);
		}
	}

	// Token: 0x06000F82 RID: 3970 RVA: 0x0007C358 File Offset: 0x0007A558
	public void RandomizeSolution(int nRandomSeed)
	{
		Vector3 localPosition = base.transform.localPosition;
		global::UnityEngine.Random.InitState(nRandomSeed ^ Mathf.FloorToInt(localPosition.x) ^ Mathf.FloorToInt(localPosition.y) ^ Mathf.FloorToInt(localPosition.z));
		if (this.m_hCustomLogic != null)
		{
			this.m_hCustomLogic.RandomizeSolution();
		}
	}

	// Token: 0x06000F83 RID: 3971 RVA: 0x0007C3AE File Offset: 0x0007A5AE
	public void ApplyCustomSolution(string sCode)
	{
		if (this.m_hCustomLogic != null)
		{
			this.m_hCustomLogic.ApplyCustomSolution(sCode);
		}
	}

	// Token: 0x06000F84 RID: 3972 RVA: 0x0007C3C4 File Offset: 0x0007A5C4
	public void OnActivate()
	{
		this.m_fTimeSinceActivate = 0f;
		this.m_nActivateFrameIndex = Time.frameCount;
		PuzzleView.l_fLastSelectSoundTimeStamp = (PuzzleView.l_fSelectSoundMinTimeBetween = 0f);
		PuzzleView.l_fLastConfirmSoundTimeStamp = (PuzzleView.l_fConfirmSoundMinTimeBetween = 0f);
		this.introCamera.fGripTimer = 0f;
		this.solvedCamera.fGripTimer = 0f;
		this.lookAtCamera.fGripTimer = 0f;
		this.introCamera.qCurrentLookAtSelection = Quaternion.identity;
		this.solvedCamera.qCurrentLookAtSelection = Quaternion.identity;
		this.lookAtCamera.qCurrentLookAtSelection = Quaternion.identity;
		this.m_bConfirmButtonReleasePending = false;
		this.m_fConfirmButtonTimeUntilRepeat = -1f;
		if (this.m_hSelectableObjects.Count > 0)
		{
			this.m_nSelectedIndex = 0;
			for (int i = 0; i < this.m_hSelectableObjects.Count; i++)
			{
				if (this.m_hSelectableObjects[i] != null)
				{
					this.m_hSelectableObjects[i].SetSelected(i == this.m_nSelectedIndex, true);
				}
			}
			this.m_hMenuNavigator.SetSelectedIndex(this.m_nSelectedIndex);
		}
		if (this.backgroundLoopSound.CanPlay())
		{
			this.backgroundLoopSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
			this.backgroundLoopSound.PlayDedicated(0f, 0f);
		}
		if (this.m_hInteractParent != null)
		{
			this.m_hInteractParent.CancelHighlight(false);
		}
		if (this.m_hCustomLogic != null)
		{
			this.m_hCustomLogic.OnPuzzleViewActivate();
		}
		if (this.note != null)
		{
			InteractHandler.Instance.AddNote(this.note, -1f);
		}
	}

	// Token: 0x06000F85 RID: 3973 RVA: 0x0007C564 File Offset: 0x0007A764
	public void OnDeactivate()
	{
		this.m_nSelectedIndex = -1;
		for (int i = 0; i < this.m_hSelectableObjects.Count; i++)
		{
			if (this.m_hSelectableObjects[i] != null)
			{
				this.m_hSelectableObjects[i].OnReset();
			}
		}
		this.backgroundLoopSound.Stop(true, this.backgroundLoopSound.IsSimpleClip() ? 0.1f : 0f, false);
		if (this.m_hCustomLogic != null)
		{
			this.m_hCustomLogic.OnPuzzleViewDeactivate();
		}
	}

	// Token: 0x06000F86 RID: 3974 RVA: 0x0007C5EC File Offset: 0x0007A7EC
	public void OnSolved()
	{
		if (this.note != null)
		{
			InteractHandler.Instance.StrikeNote(this.note, -1f);
		}
	}

	// Token: 0x06000F87 RID: 3975 RVA: 0x0007C611 File Offset: 0x0007A811
	public void EnableConfirmRepeatMode()
	{
		this.m_bConfirmRepeatMode = true;
	}

	// Token: 0x06000F88 RID: 3976 RVA: 0x0007C61A File Offset: 0x0007A81A
	public bool IsConfirmButtonReleasePending()
	{
		return this.m_bConfirmButtonReleasePending;
	}

	// Token: 0x06000F89 RID: 3977 RVA: 0x0007C622 File Offset: 0x0007A822
	public float GetTimeSinceActivate()
	{
		return this.m_fTimeSinceActivate;
	}

	// Token: 0x06000F8A RID: 3978 RVA: 0x0007C62A File Offset: 0x0007A82A
	public SelectableObject GetCurrentSelection()
	{
		if (this.m_nSelectedIndex != -1)
		{
			return this.m_hSelectableObjects[this.m_nSelectedIndex];
		}
		return null;
	}

	// Token: 0x06000F8B RID: 3979 RVA: 0x0007C648 File Offset: 0x0007A848
	public void RequestSelection(SelectableObject hSelection, bool bSilent = false, bool bSnap = false)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (hSelection != null)
		{
			if (this.m_nSelectedIndex != -1 && this.m_hSelectableObjects[this.m_nSelectedIndex] != null)
			{
				this.m_hSelectableObjects[this.m_nSelectedIndex].SetSelected(false, bSnap);
			}
			this.m_nSelectedIndex = this.m_hSelectableObjects.IndexOf(hSelection);
			if (this.m_nSelectedIndex != -1)
			{
				hSelection.SetSelected(true, bSnap);
				if (!bSilent && SGGameAudio.DSPTIME - PuzzleView.l_fLastSelectSoundTimeStamp > PuzzleView.l_fSelectSoundMinTimeBetween)
				{
					PuzzleView.l_fLastSelectSoundTimeStamp = SGGameAudio.DSPTIME;
					PuzzleView.l_fSelectSoundMinTimeBetween = interactShared.puzzleViewTimeBetweenSelectSounds.GetRandom();
					interactShared.puzzleViewSelectSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					return;
				}
			}
		}
		else
		{
			this.m_nSelectedIndex = -1;
			for (int i = 0; i < this.m_hSelectableObjects.Count; i++)
			{
				if (this.m_hSelectableObjects[i] != null)
				{
					this.m_hSelectableObjects[i].SetSelected(false, bSnap);
				}
			}
		}
	}

	// Token: 0x06000F8C RID: 3980 RVA: 0x0007C76B File Offset: 0x0007A96B
	public float GetMusicVolume()
	{
		return this.musicVolume;
	}

	// Token: 0x06000F8D RID: 3981 RVA: 0x0007C773 File Offset: 0x0007A973
	public float GetSubTrackVolume()
	{
		return this.subTrackVolume;
	}

	// Token: 0x06000F8E RID: 3982 RVA: 0x0007C77B File Offset: 0x0007A97B
	public float GetSoundEffectVolume()
	{
		return this.soundEffectVolume;
	}

	// Token: 0x06000F8F RID: 3983 RVA: 0x0007C784 File Offset: 0x0007A984
	public void ApplyCamera(float fDeltaTime, float fSmoothDeltaTime, SGGameCamera hLevelCamera)
	{
		hLevelCamera.GetCamera().orthographic = this.lookAtCamera.IsOrthographic();
		Vector3 vector;
		Quaternion quaternion;
		this.GetCameraValues(fSmoothDeltaTime, this.lookAtCamera, out vector, out quaternion);
		float num;
		if (this.useSolvedCamera && this.m_hCustomLogic != null && this.m_hCustomLogic.IsPuzzleViewSolved(out num))
		{
			Vector3 vector2;
			Quaternion quaternion2;
			this.GetCameraValues(fSmoothDeltaTime, this.solvedCamera, out vector2, out quaternion2);
			float smoothInterpolator = SGFW.GameUtils.GetSmoothInterpolator((num - this.solvedCameraDelay) / Mathf.Max(this.solvedCameraDuration, Mathf.Epsilon));
			hLevelCamera.SetFOV(Mathf.Lerp(this.lookAtCamera.fFieldOfView, this.solvedCamera.fFieldOfView, smoothInterpolator));
			hLevelCamera.SetOrthoSize(Mathf.Lerp(this.lookAtCamera.fOrthoSize, this.solvedCamera.fOrthoSize, smoothInterpolator));
			hLevelCamera.SetPosition(Vector3.Lerp(vector, vector2, smoothInterpolator));
			hLevelCamera.SetRotation(Quaternion.Slerp(quaternion, quaternion2, smoothInterpolator));
			hLevelCamera.SetRevolve(Vector3.zero);
			return;
		}
		if (this.useIntroCamera)
		{
			Vector3 vector3;
			Quaternion quaternion3;
			this.GetCameraValues(fSmoothDeltaTime, this.introCamera, out vector3, out quaternion3);
			float smoothInterpolator2 = SGFW.GameUtils.GetSmoothInterpolator((this.m_fTimeSinceActivate - this.introCameraDelay) / Mathf.Max(this.introCameraDuration, Mathf.Epsilon));
			hLevelCamera.SetFOV(Mathf.Lerp(this.introCamera.fFieldOfView, this.lookAtCamera.fFieldOfView, smoothInterpolator2));
			hLevelCamera.SetOrthoSize(Mathf.Lerp(this.introCamera.fOrthoSize, this.lookAtCamera.fOrthoSize, smoothInterpolator2));
			hLevelCamera.SetPosition(Vector3.Lerp(vector3, vector, smoothInterpolator2));
			hLevelCamera.SetRotation(Quaternion.Slerp(quaternion3, quaternion, smoothInterpolator2));
			hLevelCamera.SetRevolve(Vector3.zero);
			return;
		}
		hLevelCamera.SetFOV(this.lookAtCamera.fFieldOfView);
		hLevelCamera.SetOrthoSize(this.lookAtCamera.fOrthoSize);
		hLevelCamera.SetPosition(vector);
		hLevelCamera.SetRotation(quaternion);
		hLevelCamera.SetRevolve(Vector3.zero);
	}

	// Token: 0x06000F90 RID: 3984 RVA: 0x0007C970 File Offset: 0x0007AB70
	private void GetCameraValues(float fDeltaTime, PuzzleView.PuzzleViewCamera hPuzzleCamera, out Vector3 vCameraPosition, out Quaternion qCameraRotation)
	{
		Transform hTransform = this.m_hTransform;
		vCameraPosition = Vector3.zero;
		qCameraRotation = Quaternion.identity;
		if (this.m_hCustomLogic != null && this.m_hCustomLogic.UseCustomLookAtSelection())
		{
			this.m_hCustomLogic.ApplyCustomLookAtSelection(hPuzzleCamera, out vCameraPosition, out qCameraRotation);
		}
		else
		{
			Vector3 position = this.m_hTransform.position;
			vCameraPosition = position;
			vCameraPosition += hTransform.right * hPuzzleCamera.vPositionOffset.x;
			vCameraPosition += hTransform.up * hPuzzleCamera.vPositionOffset.y;
			vCameraPosition += hTransform.forward * (hPuzzleCamera.vPositionOffset.z + Mathf.Epsilon);
			qCameraRotation = Quaternion.LookRotation(position - vCameraPosition, Vector3.up);
			if (hPuzzleCamera.fLookAtSelection > 0f)
			{
				SelectableObject selectableObject = null;
				if (this.m_hCustomLogic != null)
				{
					selectableObject = this.m_hCustomLogic.GetLookAtSelection();
				}
				if (selectableObject == null)
				{
					for (int i = 0; i < this.m_hSelectableObjects.Count; i++)
					{
						SelectableObject selectableObject2 = this.m_hSelectableObjects[i];
						if (selectableObject2 != null && selectableObject2.IsSelected())
						{
							selectableObject = selectableObject2;
							break;
						}
					}
				}
				if (selectableObject != null)
				{
					if (this.m_nActivateFrameIndex == Time.frameCount)
					{
						hPuzzleCamera.qCurrentLookAtSelection = Quaternion.LookRotation(selectableObject.GetLookAtPos() - vCameraPosition, Vector3.up);
					}
					hPuzzleCamera.qCurrentLookAtSelection = Quaternion.Slerp(hPuzzleCamera.qCurrentLookAtSelection, Quaternion.LookRotation(selectableObject.GetLookAtPos() - vCameraPosition, Vector3.up), fDeltaTime * hPuzzleCamera.fLookAtSelectionLerp);
				}
			}
			qCameraRotation = Quaternion.Slerp(qCameraRotation, hPuzzleCamera.qCurrentLookAtSelection, hPuzzleCamera.fLookAtSelection);
		}
		qCameraRotation *= Quaternion.Euler(hPuzzleCamera.vRotationOffset);
		vCameraPosition += hTransform.right * hPuzzleCamera.vRelativeTargetOffset.x;
		vCameraPosition += hTransform.up * hPuzzleCamera.vRelativeTargetOffset.y;
		vCameraPosition += hTransform.forward * hPuzzleCamera.vRelativeTargetOffset.z;
		if (hPuzzleCamera.nGripMode != CameraGripMode.Stable)
		{
			hPuzzleCamera.fGripTimer += fDeltaTime * hPuzzleCamera.fGripTimeScaling;
			Vector3 vector;
			Quaternion quaternion;
			FuzzyLogic.GetAdditiveCameraGripModeValues(hPuzzleCamera.nGripMode, hPuzzleCamera.fGripTimer, hPuzzleCamera.fGripScaling, qCameraRotation, out vector, out quaternion);
			vCameraPosition += vector;
			qCameraRotation *= quaternion;
		}
	}

	// Token: 0x06000F91 RID: 3985 RVA: 0x0007CC60 File Offset: 0x0007AE60
	public bool OnUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceActivate += fDeltaTime;
		SGMenuNavigator.INPUTDIR inputdir = SGMenuNavigator.INPUTDIR.NONE;
		bool flag = Mathf.Abs(this.m_nActivateFrameIndex - Time.frameCount) < 30;
		bool flag2 = false;
		bool flag3 = false;
		if (!flag)
		{
			this.m_hMenuNavigator.Update(fDeltaTime, out inputdir);
			float num;
			float num2;
			this.m_hMenuNavigator.GetInputRepeatTime(out num, out num2);
			if (FuzzyGameState.LoreleiState.l_hLoreleiInput.GetActionDown(LoreleiInput.Action.Interact))
			{
				flag2 = true;
				this.m_bConfirmButtonReleasePending = true;
				this.m_fConfirmButtonTimeUntilRepeat = num;
			}
			else if (this.m_bConfirmRepeatMode && this.m_fConfirmButtonTimeUntilRepeat > 0f && FuzzyGameState.LoreleiState.l_hLoreleiInput.GetAction(LoreleiInput.Action.Interact))
			{
				this.m_fConfirmButtonTimeUntilRepeat -= fDeltaTime;
				if (this.m_fConfirmButtonTimeUntilRepeat <= 0f)
				{
					flag2 = true;
					flag3 = true;
					this.m_bConfirmButtonReleasePending = true;
					this.m_fConfirmButtonTimeUntilRepeat = num2;
				}
			}
		}
		if (!flag2 && this.m_bConfirmButtonReleasePending && !FuzzyGameState.LoreleiState.l_hLoreleiInput.GetAction(LoreleiInput.Action.Interact))
		{
			this.m_bConfirmButtonReleasePending = false;
			if (this.m_nSelectedIndex != -1)
			{
				SelectableObject selectableObject = this.m_hSelectableObjects[this.m_nSelectedIndex];
				if (selectableObject != null && this.m_hCustomLogic != null)
				{
					this.m_hCustomLogic.OnPuzzleViewConfirmRelease(selectableObject);
				}
			}
		}
		Interact interact;
		if (this.m_hCustomLogic != null && this.m_hCustomLogic.IsPuzzleViewFinished(out interact))
		{
			SGFW.GameLogic.LevelLogic.RequestInteract(interact, false);
			return true;
		}
		if (flag2)
		{
			if (this.m_nSelectedIndex != -1)
			{
				SelectableObject selectableObject2 = this.m_hSelectableObjects[this.m_nSelectedIndex];
				if (selectableObject2 != null && this.m_hCustomLogic != null && !SGFW.IsDebugSolveRequested() && this.m_hCustomLogic.OnPuzzleViewConfirm(selectableObject2))
				{
					InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
					if (!flag3 || SGGameAudio.DSPTIME - PuzzleView.l_fLastConfirmSoundTimeStamp > PuzzleView.l_fConfirmSoundMinTimeBetween)
					{
						PuzzleView.l_fLastConfirmSoundTimeStamp = SGGameAudio.DSPTIME;
						PuzzleView.l_fConfirmSoundMinTimeBetween = interactShared.puzzleViewTimeBetweenConfirmSounds.GetRandom();
						interactShared.puzzleViewConfirmSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					}
				}
			}
			else if (this.m_hSelectableObjects.Count == 0)
			{
				if (this.m_hCustomLogic == null || SGFW.IsDebugSolveRequested())
				{
					return true;
				}
				this.m_hCustomLogic.OnPuzzleViewConfirm(null);
			}
		}
		else if (inputdir != SGMenuNavigator.INPUTDIR.NONE)
		{
			if (this.m_hCustomLogic != null)
			{
				if (this.m_nSelectedIndex != -1 && this.m_hSelectableObjects.Count > 0)
				{
					this.m_hCustomLogic.OnPuzzleViewSelectInput(inputdir, this.m_hSelectableObjects[this.m_nSelectedIndex]);
				}
				else
				{
					this.m_hCustomLogic.OnPuzzleViewSelectInput(inputdir, null);
				}
			}
			else if (this.m_hSelectableObjects.Count > 0 && (inputdir == SGMenuNavigator.INPUTDIR.LEFT || inputdir == SGMenuNavigator.INPUTDIR.RIGHT))
			{
				int num3;
				if (inputdir == SGMenuNavigator.INPUTDIR.RIGHT)
				{
					num3 = (this.m_nSelectedIndex + 1) % this.m_hSelectableObjects.Count;
				}
				else
				{
					num3 = (this.m_nSelectedIndex + this.m_hSelectableObjects.Count - 1) % this.m_hSelectableObjects.Count;
				}
				this.RequestSelection(this.m_hSelectableObjects[num3], false, false);
			}
		}
		if (this.m_hCustomLogic != null)
		{
			this.m_hCustomLogic.OnPuzzleViewUpdate(fDeltaTime);
		}
		return false;
	}

	// Token: 0x04001180 RID: 4480
	[CustomLabel("Render Setting")]
	public FogSettings gameViewFog;

	// Token: 0x04001181 RID: 4481
	[Space(10f)]
	[CustomLabel("Transition - Show")]
	public TransitionSettings gameViewShowTransition;

	// Token: 0x04001182 RID: 4482
	[CustomLabel("Transition - Hide")]
	public TransitionSettings gameViewHideTransition;

	// Token: 0x04001183 RID: 4483
	[Space(10f)]
	[SGClampFloat(0f, 1f)]
	public float musicVolume = 1f;

	// Token: 0x04001184 RID: 4484
	[SGClampFloat(0f, 1f)]
	public float subTrackVolume;

	// Token: 0x04001185 RID: 4485
	[SGClampFloat(0f, 1f)]
	public float soundEffectVolume = 1f;

	// Token: 0x04001186 RID: 4486
	public SGScriptAudio backgroundLoopSound = new SGScriptAudio();

	// Token: 0x04001187 RID: 4487
	[Header("Overrides")]
	public bool useMainDirectionalLightRotationOverride;

	// Token: 0x04001188 RID: 4488
	public Vector3 mainDirectionalLightRotation = new Vector3(45f, 45f, 45f);

	// Token: 0x04001189 RID: 4489
	[Header("Mini View Override")]
	public bool overrideMiniViewResolution;

	// Token: 0x0400118A RID: 4490
	public GameplaySettings.MiniViewResolution miniViewResolution = GameplaySettings.MiniViewResolution.Low;

	// Token: 0x0400118B RID: 4491
	[HideInInspector]
	public PuzzleView.PuzzleViewCamera lookAtCamera = new PuzzleView.PuzzleViewCamera();

	// Token: 0x0400118C RID: 4492
	[HideInInspector]
	public bool useIntroCamera;

	// Token: 0x0400118D RID: 4493
	[HideInInspector]
	public float introCameraDelay;

	// Token: 0x0400118E RID: 4494
	[HideInInspector]
	public float introCameraDuration = 1f;

	// Token: 0x0400118F RID: 4495
	[HideInInspector]
	public PuzzleView.PuzzleViewCamera introCamera = new PuzzleView.PuzzleViewCamera();

	// Token: 0x04001190 RID: 4496
	[HideInInspector]
	public bool useSolvedCamera;

	// Token: 0x04001191 RID: 4497
	[HideInInspector]
	public float solvedCameraDelay;

	// Token: 0x04001192 RID: 4498
	[HideInInspector]
	public float solvedCameraDuration = 1f;

	// Token: 0x04001193 RID: 4499
	[HideInInspector]
	public PuzzleView.PuzzleViewCamera solvedCamera = new PuzzleView.PuzzleViewCamera();

	// Token: 0x04001194 RID: 4500
	[HideInInspector]
	public NotebookEntry note;

	// Token: 0x04001195 RID: 4501
	private Transform m_hTransform;

	// Token: 0x04001196 RID: 4502
	private Interact m_hInteractParent;

	// Token: 0x04001197 RID: 4503
	private int m_nActivateFrameIndex = -1;

	// Token: 0x04001198 RID: 4504
	private float m_fTimeSinceActivate;

	// Token: 0x04001199 RID: 4505
	private int m_nSelectedIndex = -1;

	// Token: 0x0400119A RID: 4506
	private bool m_bConfirmRepeatMode;

	// Token: 0x0400119B RID: 4507
	private bool m_bConfirmButtonReleasePending;

	// Token: 0x0400119C RID: 4508
	private float m_fConfirmButtonTimeUntilRepeat = -1f;

	// Token: 0x0400119D RID: 4509
	private SGMenuNavigator m_hMenuNavigator = new SGMenuNavigator(SGMenuNavigator.SelectionWrapMode.Clamp);

	// Token: 0x0400119E RID: 4510
	private IPuzzleViewLogic m_hCustomLogic;

	// Token: 0x0400119F RID: 4511
	private List<SelectableObject> m_hSelectableObjects = new List<SelectableObject>();

	// Token: 0x040011A0 RID: 4512
	private static float l_fLastSelectSoundTimeStamp;

	// Token: 0x040011A1 RID: 4513
	private static float l_fSelectSoundMinTimeBetween;

	// Token: 0x040011A2 RID: 4514
	private static float l_fLastConfirmSoundTimeStamp;

	// Token: 0x040011A3 RID: 4515
	private static float l_fConfirmSoundMinTimeBetween;

	// Token: 0x020003B5 RID: 949
	[Serializable]
	public class PuzzleViewCamera
	{
		// Token: 0x06001E73 RID: 7795 RVA: 0x000EEFBA File Offset: 0x000ED1BA
		public bool IsOrthographic()
		{
			return this.nCameraType == PuzzleView.PuzzleViewCamera.CameraProjectionType.Ortho;
		}

		// Token: 0x040027FB RID: 10235
		public PuzzleView.PuzzleViewCamera.CameraProjectionType nCameraType;

		// Token: 0x040027FC RID: 10236
		public float fFieldOfView = 60f;

		// Token: 0x040027FD RID: 10237
		public float fOrthoSize = 5f;

		// Token: 0x040027FE RID: 10238
		public Vector3 vPositionOffset = new Vector3(0f, 0f, 1f);

		// Token: 0x040027FF RID: 10239
		public Vector3 vRotationOffset = Vector3.zero;

		// Token: 0x04002800 RID: 10240
		public Vector3 vRelativeTargetOffset = Vector3.zero;

		// Token: 0x04002801 RID: 10241
		public CameraGripMode nGripMode;

		// Token: 0x04002802 RID: 10242
		[NonSerialized]
		public float fGripTimer;

		// Token: 0x04002803 RID: 10243
		public float fGripScaling = 1f;

		// Token: 0x04002804 RID: 10244
		public float fGripTimeScaling = 1f;

		// Token: 0x04002805 RID: 10245
		public float fLookAtSelection;

		// Token: 0x04002806 RID: 10246
		public float fLookAtSelectionLerp = 4f;

		// Token: 0x04002807 RID: 10247
		[NonSerialized]
		public Quaternion qCurrentLookAtSelection = Quaternion.identity;

		// Token: 0x0200051B RID: 1307
		public enum CameraProjectionType
		{
			// Token: 0x04002F95 RID: 12181
			Perspective,
			// Token: 0x04002F96 RID: 12182
			Ortho
		}
	}
}
