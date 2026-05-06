using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x0200012C RID: 300
[RequireComponent(typeof(PuzzleView))]
public class MusicBoxLogic : PuzzleViewLogicShared, IPuzzleViewLogic
{
	// Token: 0x06000E67 RID: 3687 RVA: 0x0006ED00 File Offset: 0x0006CF00
	protected override bool WantsControllerAudio()
	{
		return false;
	}

	// Token: 0x06000E68 RID: 3688 RVA: 0x0006ED04 File Offset: 0x0006CF04
	public void Init(out List<SelectableObject> hSelectableObjects)
	{
		this.m_hPuzzleView = base.GetComponent<PuzzleView>();
		this.m_hPuzzleView.GetMenuNavigator().SetNumOptions(0, 0);
		hSelectableObjects = new List<SelectableObject>();
		this.m_hArmWheel = new MusicBoxLogic.BoxWheel();
		this.m_hArmWheel.hGameObject = this.armWheel;
		if (this.m_hArmWheel.hGameObject != null)
		{
			this.m_hArmWheel.fInitialRotation = this.armWheelInitialRotation;
			this.m_hArmWheel.fCurrentRotation = this.m_hArmWheel.fInitialRotation;
		}
		this.m_hArmLever = new MusicBoxLogic.BoxLever();
		this.m_hArmLever.hGameObject = this.armObject;
		if (this.m_hArmLever.hGameObject != null)
		{
			Quaternion localRotation = this.m_hArmLever.hGameObject.transform.localRotation;
			this.m_hArmLever.fInitialRotation = Vector3.SignedAngle(Vector3.up, localRotation * Vector3.up, Vector3.right);
			this.m_hArmLever.fCurrentRotation = this.m_hArmLever.fInitialRotation;
		}
		this.m_hKeyWheel = new MusicBoxLogic.BoxWheel();
		this.m_hKeyWheel.hGameObject = this.keyWheel;
		if (this.m_hKeyWheel.hGameObject != null)
		{
			this.m_hKeyWheel.fInitialRotation = this.keyWheelInitialRotation;
			this.m_hKeyWheel.fCurrentRotation = this.m_hKeyWheel.fInitialRotation;
		}
		this.m_hKeyLever = new MusicBoxLogic.BoxLever();
		this.m_hKeyLever.hGameObject = this.keyObject;
		if (this.m_hKeyLever.hGameObject != null)
		{
			Quaternion localRotation2 = this.m_hKeyLever.hGameObject.transform.localRotation;
			this.m_hKeyLever.fInitialRotation = Vector3.SignedAngle(Vector3.up, localRotation2 * Vector3.up, Vector3.forward);
			this.m_hKeyLever.fCurrentRotation = this.m_hKeyLever.fInitialRotation;
		}
		this.OnPuzzleViewReset(false);
	}

	// Token: 0x06000E69 RID: 3689 RVA: 0x0006EEEC File Offset: 0x0006D0EC
	public void OnPuzzleViewReset(bool bLoadState = false)
	{
		base.SharedPuzzleViewReset();
		this.m_bConfirmIsPushed = false;
		this.m_fSolvedSpinStateTime = 0f;
		this.m_nSolvedSpinState = MusicBoxLogic.SolvedSpinState.None;
		this.armObjectLoopSound.Stop(true, 0f, true);
		this.keyObjectLoopSound.Stop(true, 0f, true);
		if (this.m_hArmWheel.hGameObject != null)
		{
			this.m_hArmWheel.nLastPlayedKeySound = -1;
			this.m_hArmWheel.fCurrentRotateSpeed = 0f;
			if (!bLoadState)
			{
				this.m_hArmWheel.fCurrentRotation = this.m_hArmWheel.fInitialRotation;
			}
			this.m_hArmWheel.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, this.m_hArmWheel.fCurrentRotation);
			if (this.armWheelSceneObject != null)
			{
				this.armWheelSceneObject.transform.localRotation = this.m_hArmWheel.hGameObject.transform.localRotation;
			}
		}
		if (this.m_hArmLever.hGameObject != null)
		{
			this.m_hArmLever.fCurrentRotateSpeed = 0f;
			if (!bLoadState)
			{
				this.m_hArmLever.fCurrentRotation = this.m_hArmLever.fInitialRotation;
			}
			this.m_hArmLever.hGameObject.transform.localRotation = Quaternion.Euler(this.m_hArmLever.fCurrentRotation, 0f, 0f);
			if (this.armLeverSceneObject != null)
			{
				this.armLeverSceneObject.transform.localRotation = this.m_hArmLever.hGameObject.transform.localRotation;
			}
		}
		if (this.m_hKeyWheel.hGameObject != null)
		{
			this.m_hKeyWheel.nLastPlayedKeySound = -1;
			this.m_hKeyWheel.fCurrentRotateSpeed = 0f;
			if (!bLoadState)
			{
				this.m_hKeyWheel.fCurrentRotation = this.m_hKeyWheel.fInitialRotation;
			}
			this.m_hKeyWheel.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, this.m_hKeyWheel.fCurrentRotation);
			if (this.keyWheelSceneObject != null)
			{
				this.keyWheelSceneObject.transform.localRotation = this.m_hKeyWheel.hGameObject.transform.localRotation;
			}
		}
		if (this.m_hKeyLever.hGameObject != null)
		{
			this.m_hKeyLever.fCurrentRotateSpeed = 0f;
			if (!bLoadState)
			{
				this.m_hKeyLever.fCurrentRotation = this.m_hKeyLever.fInitialRotation;
			}
			this.m_hKeyLever.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, this.m_hKeyLever.fCurrentRotation);
			if (this.keyLeverSceneObject != null)
			{
				this.keyLeverSceneObject.transform.localRotation = this.m_hKeyLever.hGameObject.transform.localRotation;
			}
		}
	}

	// Token: 0x06000E6A RID: 3690 RVA: 0x0006F1D8 File Offset: 0x0006D3D8
	public void OnPuzzleViewLoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			MusicBoxLogic.MUSICBOXSTATE musicboxstate = (MusicBoxLogic.MUSICBOXSTATE)objectstate;
			this.m_hArmWheel.fCurrentRotation = musicboxstate.fArmWheelCurrentRotation;
			this.m_hArmLever.fCurrentRotation = musicboxstate.fArmLeverCurrentRotation;
			this.m_hKeyWheel.fCurrentRotation = musicboxstate.fKeyWheelCurrentRotation;
			this.m_hKeyLever.fCurrentRotation = musicboxstate.fKeyLeverCurrentRotation;
			this.OnPuzzleViewReset(true);
		}
	}

	// Token: 0x06000E6B RID: 3691 RVA: 0x0006F248 File Offset: 0x0006D448
	public void OnPuzzleViewSaveState(SaveHandler.SAVESLOT hSaveData)
	{
		MusicBoxLogic.MUSICBOXSTATE musicboxstate = new MusicBoxLogic.MUSICBOXSTATE();
		musicboxstate.fArmWheelCurrentRotation = this.m_hArmWheel.fCurrentRotation;
		musicboxstate.fArmLeverCurrentRotation = this.m_hArmLever.fCurrentRotation;
		musicboxstate.fKeyWheelCurrentRotation = this.m_hKeyWheel.fCurrentRotation;
		musicboxstate.fKeyLeverCurrentRotation = this.m_hKeyLever.fCurrentRotation;
		hSaveData.hObjectStates.Add(this, musicboxstate);
	}

	// Token: 0x06000E6C RID: 3692 RVA: 0x0006F2AC File Offset: 0x0006D4AC
	public void OnPuzzleViewActivate()
	{
		base.SharedPuzzleViewActivate();
		this.m_hArmLever.fLoopSoundVolume = 0f;
		this.m_hArmLever.fCurrentRotateSpeed = 0f;
		this.m_hKeyLever.fLoopSoundVolume = 0f;
		this.m_hKeyLever.fCurrentRotateSpeed = 0f;
		if (this.armObjectLoopSound.CanPlay())
		{
			this.armObjectLoopSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
			this.armObjectLoopSound.PlayDedicated(0f, 0f);
			this.armObjectLoopSound.SetVolume(0f);
		}
		if (this.keyObjectLoopSound.CanPlay())
		{
			this.keyObjectLoopSound.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.Unaffected, false);
			this.keyObjectLoopSound.PlayDedicated(0f, 0f);
			this.keyObjectLoopSound.SetVolume(0f);
		}
	}

	// Token: 0x06000E6D RID: 3693 RVA: 0x0006F380 File Offset: 0x0006D580
	public void OnPuzzleViewDeactivate()
	{
		base.SharedPuzzleViewDeactivate();
		this.m_bConfirmIsPushed = false;
		this.m_fSolvedSpinStateTime = 0f;
		this.m_nSolvedSpinState = MusicBoxLogic.SolvedSpinState.None;
		this.armObjectLoopSound.Stop(true, 0f, false);
		this.keyObjectLoopSound.Stop(true, 0f, false);
		if (this.m_hArmWheel.hGameObject != null && this.armWheelSceneObject != null)
		{
			this.armWheelSceneObject.transform.localRotation = this.m_hArmWheel.hGameObject.transform.localRotation;
		}
		if (this.m_hArmLever.hGameObject != null && this.armLeverSceneObject != null)
		{
			this.armLeverSceneObject.transform.localRotation = this.m_hArmLever.hGameObject.transform.localRotation;
		}
		if (this.m_hKeyWheel.hGameObject != null && this.keyWheelSceneObject != null)
		{
			this.keyWheelSceneObject.transform.localRotation = this.m_hKeyWheel.hGameObject.transform.localRotation;
		}
		if (this.m_hKeyLever.hGameObject != null && this.keyLeverSceneObject != null)
		{
			this.keyLeverSceneObject.transform.localRotation = this.m_hKeyLever.hGameObject.transform.localRotation;
		}
	}

	// Token: 0x06000E6E RID: 3694 RVA: 0x0006F4E8 File Offset: 0x0006D6E8
	public bool OnPuzzleViewConfirm(SelectableObject hSelection)
	{
		if (this.m_bSolved || this.m_bFailed || this.m_bConfirmIsPushed)
		{
			return false;
		}
		this.m_bConfirmIsPushed = true;
		if (this.confirmButton != null && this.pushDownPreset != null)
		{
			this.m_hReactHandler.RequestEvents(this.confirmButton, this.pushDownPreset, 0f, false, false, false, false);
		}
		return true;
	}

	// Token: 0x06000E6F RID: 3695 RVA: 0x0006F553 File Offset: 0x0006D753
	public void OnPuzzleViewSelectInput(SGMenuNavigator.INPUTDIR nInput, SelectableObject hSelection = null)
	{
	}

	// Token: 0x06000E70 RID: 3696 RVA: 0x0006F558 File Offset: 0x0006D758
	private void UpdateMusicWheel(float fDeltaTime)
	{
		if (this.m_hPuzzleView.GetTimeSinceActivate() < 0.3f || this.m_nSolvedSpinState != MusicBoxLogic.SolvedSpinState.None)
		{
			return;
		}
		float num = 0f;
		float num2 = 0f;
		if (!this.m_bConfirmIsPushed)
		{
			num = FuzzyGameState.LoreleiState.l_hLoreleiInput.m_hMove.m_vInput.x;
			num2 = FuzzyGameState.LoreleiState.l_hLoreleiInput.m_hMove.m_vInput.y;
		}
		if (Mathf.Abs(num) < 0.1f)
		{
			num = 0f;
		}
		else
		{
			num = (Mathf.Abs(num) - 0.1f) / 0.9f * Mathf.Sign(num);
		}
		if (Mathf.Abs(num2) < 0.1f)
		{
			num2 = 0f;
		}
		else
		{
			num2 = (Mathf.Abs(num2) - 0.1f) / 0.9f * Mathf.Sign(num2);
		}
		if (Mathf.Abs(num) > Mathf.Abs(num2))
		{
			num2 = 0f;
		}
		else
		{
			num = 0f;
		}
		if (this.m_hArmWheel.hGameObject != null)
		{
			this.m_hArmWheel.fCurrentRotateSpeed = Mathf.Lerp(this.m_hArmWheel.fCurrentRotateSpeed, this.armWheelRotateSpeed * num2, fDeltaTime * 20f);
			float num3 = this.m_hArmWheel.fCurrentRotateSpeed * fDeltaTime;
			this.m_hArmWheel.fCurrentRotation += num3;
			this.m_hArmWheel.hGameObject.transform.Rotate(Vector3.forward, num3);
		}
		if (this.m_hArmLever.hGameObject != null)
		{
			this.m_hArmLever.fCurrentRotateSpeed = Mathf.Lerp(this.m_hArmLever.fCurrentRotateSpeed, this.armObjectRotateSpeed * num2, fDeltaTime * this.armObjectRotateLerp);
			float num4 = this.m_hArmLever.fCurrentRotateSpeed * fDeltaTime;
			this.m_hArmLever.fCurrentRotation -= num4;
			this.m_hArmLever.hGameObject.transform.Rotate(Vector3.right, -num4);
			float num5 = Mathf.Abs(this.m_hArmLever.fCurrentRotateSpeed);
			float num6 = ((num5 > 1f) ? Mathf.Min(num5 / this.armObjectRotateSpeed, 1f) : 0f);
			this.m_hArmLever.fLoopSoundVolume = Mathf.Lerp(this.m_hArmLever.fLoopSoundVolume, num6, fDeltaTime * 20f);
			this.armObjectLoopSound.SetVolume(this.m_hArmLever.fLoopSoundVolume);
		}
		if (this.m_hKeyWheel.hGameObject != null)
		{
			this.m_hKeyWheel.fCurrentRotateSpeed = Mathf.Lerp(this.m_hKeyWheel.fCurrentRotateSpeed, this.keyWheelRotateSpeed * num, fDeltaTime * 20f);
			float num7 = this.m_hKeyWheel.fCurrentRotateSpeed * fDeltaTime;
			this.m_hKeyWheel.fCurrentRotation += num7;
			this.m_hKeyWheel.hGameObject.transform.Rotate(Vector3.forward, num7);
		}
		if (this.m_hKeyLever.hGameObject != null)
		{
			this.m_hKeyLever.fCurrentRotateSpeed = Mathf.Lerp(this.m_hKeyLever.fCurrentRotateSpeed, this.keyObjectRotateSpeed * num, fDeltaTime * this.keyObjectRotateLerp);
			float num8 = this.m_hKeyLever.fCurrentRotateSpeed * fDeltaTime;
			this.m_hKeyLever.fCurrentRotation += num8;
			this.m_hKeyLever.hGameObject.transform.Rotate(Vector3.forward, num8);
			float num9 = Mathf.Abs(this.m_hKeyLever.fCurrentRotateSpeed);
			float num10 = ((num9 > 1f) ? Mathf.Min(num9 / this.keyObjectRotateSpeed, 1f) : 0f);
			this.m_hKeyLever.fLoopSoundVolume = Mathf.Lerp(this.m_hKeyLever.fLoopSoundVolume, num10, fDeltaTime * 20f);
			this.keyObjectLoopSound.SetVolume(this.m_hKeyLever.fLoopSoundVolume);
		}
	}

	// Token: 0x06000E71 RID: 3697 RVA: 0x0006F910 File Offset: 0x0006DB10
	private void PlayKeySounds(float fDeltaTime)
	{
		if (this.m_hArmWheel.hGameObject != null && this.whiteKeySounds.Count > 0)
		{
			float num = 360f / (float)(this.whiteKeyRepeatCount * this.whiteKeySounds.Count);
			float num2 = Vector3.SignedAngle(Vector3.up, this.m_hArmWheel.hGameObject.transform.localRotation * Vector3.up, Vector3.forward);
			if (num2 < 0f)
			{
				num2 += 360f;
			}
			int num3 = (int)(num2 / num) % this.whiteKeySounds.Count;
			if (num3 != this.m_hArmWheel.nLastPlayedKeySound)
			{
				if (this.m_hArmWheel.nLastPlayedKeySound != -1 && this.m_nSolvedSpinState != MusicBoxLogic.SolvedSpinState.Adjust)
				{
					this.whiteKeySounds[num3].PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				}
				this.m_hArmWheel.nLastPlayedKeySound = num3;
			}
		}
		if (this.m_hKeyWheel.hGameObject != null && this.blackKeySounds.Count > 0)
		{
			float num4 = 360f / (float)(this.blackKeyRepeatCount * this.blackKeySounds.Count);
			float num5 = Vector3.SignedAngle(Vector3.up, this.m_hKeyWheel.hGameObject.transform.localRotation * Vector3.up, Vector3.forward);
			if (num5 < 0f)
			{
				num5 += 360f;
			}
			int num6 = (int)(num5 / num4) % this.blackKeySounds.Count;
			if (num6 != this.m_hKeyWheel.nLastPlayedKeySound)
			{
				if (this.m_hKeyWheel.nLastPlayedKeySound != -1 && this.m_nSolvedSpinState != MusicBoxLogic.SolvedSpinState.Adjust)
				{
					this.blackKeySounds[num6].PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				}
				this.m_hKeyWheel.nLastPlayedKeySound = num6;
			}
		}
	}

	// Token: 0x06000E72 RID: 3698 RVA: 0x0006FB0C File Offset: 0x0006DD0C
	private bool CheckSolution(out float fArmWheelDiff, out float fKeyWheelDiff)
	{
		float num = (fArmWheelDiff = Vector3.SignedAngle(Vector3.up, this.m_hArmWheel.hGameObject.transform.localRotation * Vector3.up, Vector3.forward));
		float num2 = (fKeyWheelDiff = Vector3.SignedAngle(Vector3.up, this.m_hKeyWheel.hGameObject.transform.localRotation * Vector3.up, Vector3.forward));
		if (num < 0f)
		{
			num += 360f;
		}
		if (num2 < 0f)
		{
			num2 += 360f;
		}
		return (num < 8f || num > 352f) && (num2 < 8f || num2 > 352f);
	}

	// Token: 0x06000E73 RID: 3699 RVA: 0x0006FBC8 File Offset: 0x0006DDC8
	public void OnPuzzleViewUpdate(float fDeltaTime)
	{
		this.UpdateMusicWheel(fDeltaTime);
		this.m_fSolvedSpinStateTime += fDeltaTime;
		this.m_fTimeSinceSolutionAttempt += fDeltaTime;
		MusicBoxLogic.SolvedSpinState nSolvedSpinState = this.m_nSolvedSpinState;
		if (nSolvedSpinState != MusicBoxLogic.SolvedSpinState.Adjust)
		{
			if (nSolvedSpinState == MusicBoxLogic.SolvedSpinState.Play)
			{
				float num = Mathf.Clamp01(this.m_fSolvedSpinStateTime / Mathf.Max(Mathf.Epsilon, this.solvedSpinDuration));
				float fCurrentRotation = this.m_hArmWheel.fCurrentRotation;
				float fCurrentRotation2 = this.m_hKeyWheel.fCurrentRotation;
				this.m_hArmWheel.fCurrentRotation = Mathf.Lerp(this.m_hArmWheel.fSolvedSpinStartRotation, this.m_hArmWheel.fSolvedSpinTargetRotation, this.solvedSpinCurve.Evaluate(num));
				this.m_hKeyWheel.fCurrentRotation = Mathf.Lerp(this.m_hKeyWheel.fSolvedSpinStartRotation, this.m_hKeyWheel.fSolvedSpinTargetRotation, this.solvedSpinCurve.Evaluate(num));
				this.m_hArmWheel.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, this.m_hArmWheel.fCurrentRotation);
				this.m_hKeyWheel.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, this.m_hKeyWheel.fCurrentRotation);
				this.m_hArmLever.fCurrentRotation = Mathf.Lerp(this.m_hArmLever.fSolvedSpinStartRotation, this.m_hArmLever.fSolvedSpinTargetRotation, this.solvedSpinCurve.Evaluate(num));
				this.m_hKeyLever.fCurrentRotation = Mathf.Lerp(this.m_hKeyLever.fSolvedSpinStartRotation, this.m_hKeyLever.fSolvedSpinTargetRotation, this.solvedSpinCurve.Evaluate(num));
				this.m_hArmLever.hGameObject.transform.localRotation = Quaternion.Euler(this.m_hArmLever.fCurrentRotation, 0f, 0f);
				this.m_hKeyLever.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, this.m_hKeyLever.fCurrentRotation);
				if (Mathf.Abs(this.m_hArmWheel.fCurrentRotation - fCurrentRotation) > 0.1f)
				{
					this.m_hArmLever.fLoopSoundVolume = Mathf.Lerp(this.m_hArmLever.fLoopSoundVolume, 1f, fDeltaTime * 20f);
				}
				else
				{
					this.m_hArmLever.fLoopSoundVolume = Mathf.Lerp(this.m_hArmLever.fLoopSoundVolume, 0f, fDeltaTime * 20f);
				}
				if (Mathf.Abs(this.m_hKeyWheel.fCurrentRotation - fCurrentRotation2) > 0.1f)
				{
					this.m_hKeyLever.fLoopSoundVolume = Mathf.Lerp(this.m_hKeyLever.fLoopSoundVolume, 1f, fDeltaTime * 20f);
				}
				else
				{
					this.m_hKeyLever.fLoopSoundVolume = Mathf.Lerp(this.m_hKeyLever.fLoopSoundVolume, 0f, fDeltaTime * 20f);
				}
				this.armObjectLoopSound.SetVolume(this.m_hArmLever.fLoopSoundVolume);
				this.keyObjectLoopSound.SetVolume(this.m_hKeyLever.fLoopSoundVolume);
				if (this.m_fSolvedSpinStateTime > this.solvedSpinDuration)
				{
					this.m_bSolved = true;
					this.m_bFailed = !this.m_bSolved;
					this.m_nSolvedSpinState = MusicBoxLogic.SolvedSpinState.None;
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
		else
		{
			float num2 = Mathf.Clamp01(this.m_fSolvedSpinStateTime / Mathf.Max(Mathf.Epsilon, this.solvedAdjustDuration));
			this.m_hArmWheel.fCurrentRotation = Mathf.Lerp(this.m_hArmWheel.fSolvedSpinStartRotation, this.m_hArmWheel.fSolvedSpinTargetRotation, this.solvedAdjustCurve.Evaluate(num2));
			this.m_hKeyWheel.fCurrentRotation = Mathf.Lerp(this.m_hKeyWheel.fSolvedSpinStartRotation, this.m_hKeyWheel.fSolvedSpinTargetRotation, this.solvedAdjustCurve.Evaluate(num2));
			this.m_hArmWheel.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, this.m_hArmWheel.fCurrentRotation);
			this.m_hKeyWheel.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, this.m_hKeyWheel.fCurrentRotation);
			this.m_hArmLever.fCurrentRotation = Mathf.Lerp(this.m_hArmLever.fSolvedSpinStartRotation, this.m_hArmLever.fSolvedSpinTargetRotation, this.solvedAdjustCurve.Evaluate(num2));
			this.m_hKeyLever.fCurrentRotation = Mathf.Lerp(this.m_hKeyLever.fSolvedSpinStartRotation, this.m_hKeyLever.fSolvedSpinTargetRotation, this.solvedAdjustCurve.Evaluate(num2));
			this.m_hArmLever.hGameObject.transform.localRotation = Quaternion.Euler(this.m_hArmLever.fCurrentRotation, 0f, 0f);
			this.m_hKeyLever.hGameObject.transform.localRotation = Quaternion.Euler(0f, 0f, this.m_hKeyLever.fCurrentRotation);
			if (this.m_fSolvedSpinStateTime > this.solvedAdjustDuration)
			{
				this.m_fSolvedSpinStateTime = 0f;
				this.m_nSolvedSpinState = MusicBoxLogic.SolvedSpinState.Play;
				this.m_hArmWheel.nLastPlayedKeySound = int.MaxValue;
				this.m_hKeyWheel.nLastPlayedKeySound = int.MaxValue;
				this.m_hArmWheel.fSolvedSpinStartRotation = this.m_hArmWheel.fCurrentRotation;
				this.m_hArmWheel.fSolvedSpinTargetRotation = this.m_hArmWheel.fSolvedSpinStartRotation + 359f;
				this.m_hKeyWheel.fSolvedSpinStartRotation = this.m_hKeyWheel.fCurrentRotation;
				this.m_hKeyWheel.fSolvedSpinTargetRotation = this.m_hKeyWheel.fSolvedSpinStartRotation + 359f;
				this.m_hArmLever.fSolvedSpinStartRotation = this.m_hArmLever.fCurrentRotation;
				this.m_hArmLever.fSolvedSpinTargetRotation = this.m_hArmLever.fSolvedSpinStartRotation - 359f * (this.armObjectRotateSpeed / this.armWheelRotateSpeed);
				this.m_hKeyLever.fSolvedSpinStartRotation = this.m_hKeyLever.fCurrentRotation;
				this.m_hKeyLever.fSolvedSpinTargetRotation = this.m_hKeyLever.fSolvedSpinStartRotation + 359f * (this.keyObjectRotateSpeed / this.keyWheelRotateSpeed);
			}
		}
		this.PlayKeySounds(fDeltaTime);
		if (this.m_nSolvedSpinState == MusicBoxLogic.SolvedSpinState.None && this.m_hReactHandler.UpdateEvents(fDeltaTime) && !this.m_bSolved && !this.m_bFailed && this.m_bConfirmIsPushed)
		{
			float num3;
			float num4;
			if (this.CheckSolution(out num3, out num4))
			{
				this.m_nSolvedSpinState = MusicBoxLogic.SolvedSpinState.Adjust;
				this.m_hArmWheel.fSolvedSpinStartRotation = this.m_hArmWheel.fCurrentRotation;
				this.m_hArmWheel.fSolvedSpinTargetRotation = this.m_hArmWheel.fSolvedSpinStartRotation - num3;
				this.m_hKeyWheel.fSolvedSpinStartRotation = this.m_hKeyWheel.fCurrentRotation;
				this.m_hKeyWheel.fSolvedSpinTargetRotation = this.m_hKeyWheel.fSolvedSpinStartRotation - num4;
				this.m_hArmLever.fSolvedSpinStartRotation = this.m_hArmLever.fCurrentRotation;
				this.m_hArmLever.fSolvedSpinTargetRotation = this.m_hArmLever.fSolvedSpinStartRotation + num3 * (this.armObjectRotateSpeed / this.armWheelRotateSpeed);
				this.m_hKeyLever.fSolvedSpinStartRotation = this.m_hKeyLever.fCurrentRotation;
				this.m_hKeyLever.fSolvedSpinTargetRotation = this.m_hKeyLever.fSolvedSpinStartRotation - num4 * (this.keyObjectRotateSpeed / this.keyWheelRotateSpeed);
				this.solvedSpinOnceSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			}
			if (this.m_nSolvedSpinState != MusicBoxLogic.SolvedSpinState.None)
			{
				this.m_fSolvedSpinStateTime = 0f;
			}
			else
			{
				this.m_bSolved = false;
				this.m_bFailed = !this.m_bSolved;
			}
			base.OnSolutionAttempt();
		}
	}

	// Token: 0x04001000 RID: 4096
	[HideInInspector]
	public GameObject confirmButton;

	// Token: 0x04001001 RID: 4097
	[HideInInspector]
	public ReactPreset pushDownPreset;

	// Token: 0x04001002 RID: 4098
	[HideInInspector]
	public GameObject armObject;

	// Token: 0x04001003 RID: 4099
	[HideInInspector]
	public float armObjectRotateSpeed = 360f;

	// Token: 0x04001004 RID: 4100
	[HideInInspector]
	[SGClampFloat(1f, 60f)]
	public float armObjectRotateLerp = 16f;

	// Token: 0x04001005 RID: 4101
	[HideInInspector]
	public SGScriptAudio armObjectLoopSound = new SGScriptAudio();

	// Token: 0x04001006 RID: 4102
	[HideInInspector]
	public GameObject armWheel;

	// Token: 0x04001007 RID: 4103
	[HideInInspector]
	public float armWheelRotateSpeed = 60f;

	// Token: 0x04001008 RID: 4104
	[HideInInspector]
	public float armWheelInitialRotation = -70f;

	// Token: 0x04001009 RID: 4105
	[HideInInspector]
	public GameObject keyObject;

	// Token: 0x0400100A RID: 4106
	[HideInInspector]
	public float keyObjectRotateSpeed = 1080f;

	// Token: 0x0400100B RID: 4107
	[HideInInspector]
	[SGClampFloat(1f, 60f)]
	public float keyObjectRotateLerp = 16f;

	// Token: 0x0400100C RID: 4108
	[HideInInspector]
	public SGScriptAudio keyObjectLoopSound = new SGScriptAudio();

	// Token: 0x0400100D RID: 4109
	[HideInInspector]
	public GameObject keyWheel;

	// Token: 0x0400100E RID: 4110
	[HideInInspector]
	public float keyWheelRotateSpeed = 60f;

	// Token: 0x0400100F RID: 4111
	[HideInInspector]
	public float keyWheelInitialRotation = 108f;

	// Token: 0x04001010 RID: 4112
	[HideInInspector]
	[SGClampInt(1, 100, false)]
	public int whiteKeyRepeatCount = 1;

	// Token: 0x04001011 RID: 4113
	[HideInInspector]
	public List<SGScriptAudio> whiteKeySounds = new List<SGScriptAudio>();

	// Token: 0x04001012 RID: 4114
	[HideInInspector]
	[SGClampInt(1, 100, false)]
	public int blackKeyRepeatCount = 1;

	// Token: 0x04001013 RID: 4115
	[HideInInspector]
	public List<SGScriptAudio> blackKeySounds = new List<SGScriptAudio>();

	// Token: 0x04001014 RID: 4116
	[HideInInspector]
	public GameObject armLeverSceneObject;

	// Token: 0x04001015 RID: 4117
	[HideInInspector]
	public GameObject armWheelSceneObject;

	// Token: 0x04001016 RID: 4118
	[HideInInspector]
	public GameObject keyLeverSceneObject;

	// Token: 0x04001017 RID: 4119
	[HideInInspector]
	public GameObject keyWheelSceneObject;

	// Token: 0x04001018 RID: 4120
	[HideInInspector]
	public float solvedAdjustDuration = 3f;

	// Token: 0x04001019 RID: 4121
	[HideInInspector]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve solvedAdjustCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x0400101A RID: 4122
	[HideInInspector]
	public float solvedSpinDuration = 7f;

	// Token: 0x0400101B RID: 4123
	[HideInInspector]
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve solvedSpinCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x0400101C RID: 4124
	[HideInInspector]
	public SGScriptAudio solvedSpinOnceSound = new SGScriptAudio();

	// Token: 0x0400101D RID: 4125
	private MusicBoxLogic.BoxWheel m_hArmWheel;

	// Token: 0x0400101E RID: 4126
	private MusicBoxLogic.BoxLever m_hArmLever;

	// Token: 0x0400101F RID: 4127
	private MusicBoxLogic.BoxWheel m_hKeyWheel;

	// Token: 0x04001020 RID: 4128
	private MusicBoxLogic.BoxLever m_hKeyLever;

	// Token: 0x04001021 RID: 4129
	private bool m_bConfirmIsPushed;

	// Token: 0x04001022 RID: 4130
	private float m_fSolvedSpinStateTime;

	// Token: 0x04001023 RID: 4131
	private MusicBoxLogic.SolvedSpinState m_nSolvedSpinState;

	// Token: 0x0200038C RID: 908
	protected class BoxWheel
	{
		// Token: 0x0400276C RID: 10092
		public int nLastPlayedKeySound = -1;

		// Token: 0x0400276D RID: 10093
		public float fInitialRotation;

		// Token: 0x0400276E RID: 10094
		public float fCurrentRotation;

		// Token: 0x0400276F RID: 10095
		public float fCurrentRotateSpeed;

		// Token: 0x04002770 RID: 10096
		public float fSolvedSpinStartRotation;

		// Token: 0x04002771 RID: 10097
		public float fSolvedSpinTargetRotation;

		// Token: 0x04002772 RID: 10098
		public GameObject hGameObject;
	}

	// Token: 0x0200038D RID: 909
	protected class BoxLever
	{
		// Token: 0x04002773 RID: 10099
		public float fLoopSoundVolume;

		// Token: 0x04002774 RID: 10100
		public float fInitialRotation;

		// Token: 0x04002775 RID: 10101
		public float fCurrentRotation;

		// Token: 0x04002776 RID: 10102
		public float fCurrentRotateSpeed;

		// Token: 0x04002777 RID: 10103
		public float fSolvedSpinStartRotation;

		// Token: 0x04002778 RID: 10104
		public float fSolvedSpinTargetRotation;

		// Token: 0x04002779 RID: 10105
		public GameObject hGameObject;
	}

	// Token: 0x0200038E RID: 910
	private enum SolvedSpinState
	{
		// Token: 0x0400277B RID: 10107
		None,
		// Token: 0x0400277C RID: 10108
		Adjust,
		// Token: 0x0400277D RID: 10109
		Play
	}

	// Token: 0x0200038F RID: 911
	public class MUSICBOXSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E43 RID: 7747 RVA: 0x000EEB76 File Offset: 0x000ECD76
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.fArmWheelCurrentRotation = hBinaryReader.ReadSingle();
			this.fArmLeverCurrentRotation = hBinaryReader.ReadSingle();
			this.fKeyWheelCurrentRotation = hBinaryReader.ReadSingle();
			this.fKeyLeverCurrentRotation = hBinaryReader.ReadSingle();
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x000EEBA8 File Offset: 0x000ECDA8
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.fArmWheelCurrentRotation);
			hBinaryWriter.Write(this.fArmLeverCurrentRotation);
			hBinaryWriter.Write(this.fKeyWheelCurrentRotation);
			hBinaryWriter.Write(this.fKeyLeverCurrentRotation);
		}

		// Token: 0x0400277E RID: 10110
		public float fArmWheelCurrentRotation;

		// Token: 0x0400277F RID: 10111
		public float fArmLeverCurrentRotation;

		// Token: 0x04002780 RID: 10112
		public float fKeyWheelCurrentRotation;

		// Token: 0x04002781 RID: 10113
		public float fKeyLeverCurrentRotation;
	}
}
