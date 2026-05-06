using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000EC RID: 236
[Serializable]
public class CutsceneEvent
{
	// Token: 0x06000B57 RID: 2903 RVA: 0x0005174C File Offset: 0x0004F94C
	public void InitRuntimeValueArrays()
	{
		if (this.type == CutsceneEventType.CameraTransform)
		{
			int num = 4;
			if (this.m_vRuntimeVectorValues == null || this.m_vRuntimeVectorValues.Length < num)
			{
				this.m_vRuntimeVectorValues = new Vector3[num];
			}
		}
	}

	// Token: 0x06000B58 RID: 2904 RVA: 0x00051784 File Offset: 0x0004F984
	public int GetCameraTransformEventValuesCount()
	{
		if (this.cameraTransformEventValues == null || this.cameraTransformEventValues.Length == 0)
		{
			return CutsceneEvent.l_hDummyCameraTransformEventValues.Length;
		}
		return this.cameraTransformEventValues.Length;
	}

	// Token: 0x06000B59 RID: 2905 RVA: 0x000517A7 File Offset: 0x0004F9A7
	public CutsceneEvent.CameraTransformEventValues GetCameraTransformEventValues(int nIndex)
	{
		if (this.cameraTransformEventValues == null || nIndex >= this.cameraTransformEventValues.Length)
		{
			return CutsceneEvent.l_hDummyCameraTransformEventValues[0];
		}
		return this.cameraTransformEventValues[nIndex];
	}

	// Token: 0x06000B5A RID: 2906 RVA: 0x000517CC File Offset: 0x0004F9CC
	public CutsceneEvent.CameraTransformActiveMode GetTransformActiveMode()
	{
		if (this.type == CutsceneEventType.CameraTransform)
		{
			return (CutsceneEvent.CameraTransformActiveMode)this.vectorParam3.x;
		}
		return CutsceneEvent.CameraTransformActiveMode.None;
	}

	// Token: 0x06000B5B RID: 2907 RVA: 0x000517E6 File Offset: 0x0004F9E6
	public string GetRuntimeTextTag()
	{
		return this.m_sRuntimeTextTag;
	}

	// Token: 0x06000B5C RID: 2908 RVA: 0x000517EE File Offset: 0x0004F9EE
	public void SetRuntimeTextTag(string sTag)
	{
		this.m_sRuntimeTextTag = sTag;
	}

	// Token: 0x06000B5D RID: 2909 RVA: 0x000517F7 File Offset: 0x0004F9F7
	public string GetText()
	{
		return LevelLocalizationTools.SelectString(this.text, this.m_sRuntimeTextTag);
	}

	// Token: 0x06000B5E RID: 2910 RVA: 0x0005180C File Offset: 0x0004FA0C
	public Vector3 GetAdditiveRandomValues(bool bStartValues)
	{
		Vector3 zero = Vector3.zero;
		CutsceneEventType cutsceneEventType = this.type;
		if (cutsceneEventType - CutsceneEventType.Translate > 1)
		{
			if (cutsceneEventType != CutsceneEventType.CameraFov)
			{
				if (cutsceneEventType == CutsceneEventType.CameraLookAtRotationOffset)
				{
					Vector3 vector = (bStartValues ? this.vectorParam3 : this.vectorParam4);
					if (!bStartValues || !this.booleanParam)
					{
						zero.x = global::UnityEngine.Random.Range(-vector.x, vector.x);
						zero.y = global::UnityEngine.Random.Range(-vector.y, vector.y);
						zero.z = global::UnityEngine.Random.Range(-vector.z, vector.z);
					}
				}
			}
			else if (!bStartValues || !this.booleanParam)
			{
				float num = (bStartValues ? this.vectorParam2.x : this.vectorParam2.y);
				zero.x = global::UnityEngine.Random.Range(-num, num);
			}
		}
		else if ((!bStartValues || !this.booleanParam) && !this.HasFlag((CutsceneEvent.Flags)66))
		{
			Vector3 vector2 = (bStartValues ? this.vectorParam3 : this.vectorParam4);
			zero.x = global::UnityEngine.Random.Range(-vector2.x, vector2.x);
			zero.y = global::UnityEngine.Random.Range(-vector2.y, vector2.y);
			zero.z = global::UnityEngine.Random.Range(-vector2.z, vector2.z);
		}
		return zero;
	}

	// Token: 0x06000B5F RID: 2911 RVA: 0x00051970 File Offset: 0x0004FB70
	public Vector3 GetTranslateStartTangentOut()
	{
		if (this.type == CutsceneEventType.Translate && this.additionalFloatParams != null && this.additionalFloatParams.Length == 6)
		{
			return new Vector3(this.additionalFloatParams[0], this.additionalFloatParams[1], this.additionalFloatParams[2]);
		}
		return Vector3.zero;
	}

	// Token: 0x06000B60 RID: 2912 RVA: 0x000519C0 File Offset: 0x0004FBC0
	public Vector3 GetTranslateTargetTangentOut()
	{
		if (this.type == CutsceneEventType.Translate && this.additionalFloatParams != null && this.additionalFloatParams.Length == 6)
		{
			return new Vector3(this.additionalFloatParams[3], this.additionalFloatParams[4], this.additionalFloatParams[5]);
		}
		return Vector3.zero;
	}

	// Token: 0x06000B61 RID: 2913 RVA: 0x00051A0D File Offset: 0x0004FC0D
	public override string ToString()
	{
		return this.type.ToString();
	}

	// Token: 0x06000B62 RID: 2914 RVA: 0x00051A20 File Offset: 0x0004FC20
	public bool HasFlag(CutsceneEvent.Flags nFlags)
	{
		return (this.flags & (int)nFlags) != 0;
	}

	// Token: 0x06000B63 RID: 2915 RVA: 0x00051A2D File Offset: 0x0004FC2D
	public void LowerBlockingFlag()
	{
		this.flags &= -2;
	}

	// Token: 0x06000B64 RID: 2916 RVA: 0x00051A3E File Offset: 0x0004FC3E
	public float GetStartTime()
	{
		return Cutscene.FrameToTime(this.frame);
	}

	// Token: 0x06000B65 RID: 2917 RVA: 0x00051A4B File Offset: 0x0004FC4B
	public float GetEndTime()
	{
		return Cutscene.FrameToTime(this.GetEndFrame());
	}

	// Token: 0x06000B66 RID: 2918 RVA: 0x00051A58 File Offset: 0x0004FC58
	public int GetEndFrame()
	{
		return this.frame + this.lengthInFrames;
	}

	// Token: 0x06000B67 RID: 2919 RVA: 0x00051A68 File Offset: 0x0004FC68
	public void OnCutsceneStart()
	{
		this.m_nRuntimeFlags.SetBits(0);
		AudioPreset audioPreset;
		if (this.type == CutsceneEventType.PlayAudio && this.TryGetReferenceAs<AudioPreset>(out audioPreset))
		{
			this.m_hRuntimeScriptAudio = CutsceneHandler.GetScriptAudioInstance(audioPreset);
		}
	}

	// Token: 0x06000B68 RID: 2920 RVA: 0x00051AA0 File Offset: 0x0004FCA0
	public void SetRuntimeObject(GameObject hRuntimeObject)
	{
		this.m_hRuntimeObject = hRuntimeObject;
		this.m_hRuntimeTransform = null;
		if (this.m_hRuntimeObject != null)
		{
			this.m_hRuntimeObject.TryGetComponent<Transform>(out this.m_hRuntimeTransform);
		}
	}

	// Token: 0x06000B69 RID: 2921 RVA: 0x00051AD0 File Offset: 0x0004FCD0
	public void SetRuntimeTransform(Transform hTransform)
	{
		this.m_hRuntimeTransform = hTransform;
	}

	// Token: 0x06000B6A RID: 2922 RVA: 0x00051AD9 File Offset: 0x0004FCD9
	public void SetRuntimeAnimator(Animator hRuntimeAnimator)
	{
		this.m_hRuntimeAnimator = hRuntimeAnimator;
	}

	// Token: 0x06000B6B RID: 2923 RVA: 0x00051AE4 File Offset: 0x0004FCE4
	public bool ShouldFreezeTime(float fCutsceneTime, out float fFreezeTimeAt)
	{
		float num = Cutscene.FrameToTime(this.frame);
		fFreezeTimeAt = 0f;
		if (fCutsceneTime < num)
		{
			return false;
		}
		CutsceneEventType cutsceneEventType = this.type;
		if (cutsceneEventType == CutsceneEventType.WaitForLoreleiPosition)
		{
			fFreezeTimeAt = Cutscene.FrameToTime(this.frame + this.lengthInFrames);
			this.m_nRuntimeFlags[1] = fCutsceneTime >= fFreezeTimeAt;
			return this.m_nRuntimeFlags[1];
		}
		if (cutsceneEventType != CutsceneEventType.Dialog)
		{
			return false;
		}
		if (!this.booleanParam)
		{
			return false;
		}
		fFreezeTimeAt = Cutscene.FrameToTime(this.frame + this.lengthInFrames);
		this.m_nRuntimeFlags[1] = fCutsceneTime >= fFreezeTimeAt;
		return this.m_nRuntimeFlags[1];
	}

	// Token: 0x06000B6C RID: 2924 RVA: 0x00051B90 File Offset: 0x0004FD90
	public void Init()
	{
		this.InitRuntimeValueArrays();
	}

	// Token: 0x06000B6D RID: 2925 RVA: 0x00051B98 File Offset: 0x0004FD98
	public void HideUI()
	{
		UIElement uielement;
		if (this.m_hRuntimeObject != null && this.m_hRuntimeObject.TryGetComponent<UIElement>(out uielement))
		{
			uielement.SetVisible(false);
		}
	}

	// Token: 0x06000B6E RID: 2926 RVA: 0x00051BCC File Offset: 0x0004FDCC
	public CutsceneEvent.InterpolationType GetInterpolationType()
	{
		CutsceneEventType cutsceneEventType = this.type;
		if (cutsceneEventType <= CutsceneEventType.CameraFov)
		{
			if (cutsceneEventType != CutsceneEventType.Translate)
			{
				if (cutsceneEventType != CutsceneEventType.Rotate && cutsceneEventType != CutsceneEventType.CameraFov)
				{
					return CutsceneEvent.InterpolationType.Linear;
				}
			}
			else
			{
				if (this.HasFlag(CutsceneEvent.Flags.UseTranslateSpeed))
				{
					return CutsceneEvent.InterpolationType.EaseInEaseOut;
				}
				return (CutsceneEvent.InterpolationType)this.intParam2;
			}
		}
		else if (cutsceneEventType != CutsceneEventType.CameraTransform && cutsceneEventType != CutsceneEventType.Scale && cutsceneEventType != CutsceneEventType.AlternateLightOverride)
		{
			return CutsceneEvent.InterpolationType.Linear;
		}
		return (CutsceneEvent.InterpolationType)this.intParam;
	}

	// Token: 0x06000B6F RID: 2927 RVA: 0x00051C24 File Offset: 0x0004FE24
	public float GetMainInterpolationValue(float fTime)
	{
		if (this.lengthInFrames == 0)
		{
			return 1f;
		}
		float num = Mathf.InverseLerp(this.GetStartTime(), this.GetEndTime(), fTime);
		switch (this.GetInterpolationType())
		{
		case CutsceneEvent.InterpolationType.SmoothStep:
			num = Mathf.SmoothStep(0f, 1f, num);
			break;
		case CutsceneEvent.InterpolationType.EaseInEaseOut:
		{
			float num2 = Cutscene.FrameToTime((int)this.easeIn) / Cutscene.FrameToTime(this.lengthInFrames);
			float num3 = Cutscene.FrameToTime((int)this.easeOut) / Cutscene.FrameToTime(this.lengthInFrames);
			num = SGHelpers.Interpolation.GetEaseInEaseOutLerp(num2, num3, num);
			break;
		}
		case CutsceneEvent.InterpolationType.AnimationCurve:
			num = this.animCurve.Evaluate(num);
			break;
		}
		return num;
	}

	// Token: 0x06000B70 RID: 2928 RVA: 0x00051CCC File Offset: 0x0004FECC
	public void RuntimeInit(float fTime, CutsceneHandler.RunningCutscene.RunningCutsceneData hCutsceneData)
	{
		CutsceneWrapper hCutsceneWrapper = hCutsceneData.m_hCutsceneWrapper;
		if (this.type != CutsceneEventType.CameraTransform && this.type != CutsceneEventType.PlayAudio)
		{
			this.m_nRuntimeInt = 0;
		}
		float num = fTime - this.GetStartTime();
		CutsceneEventType cutsceneEventType = this.type;
		switch (cutsceneEventType)
		{
		case CutsceneEventType.Dialog:
			if (hCutsceneData.m_hSubtitleElement != null)
			{
				hCutsceneData.m_hSubtitleElement.SetTextPresetOverride(this.objectReference as TextPreset);
				hCutsceneData.m_hSubtitleElement.SetText(this.GetText());
				hCutsceneData.m_hSubtitleElement.SetAlphaScaler(1f);
			}
			break;
		case CutsceneEventType.PlayAudio:
			if (this.m_nRuntimeInt == 0)
			{
				bool flag = (hCutsceneData.m_nCutsceneFlags & CutsceneHandler.RunningCutscene.CutsceneFlags.IsRunningAsMiniView) > CutsceneHandler.RunningCutscene.CutsceneFlags.None;
				bool flag2 = this.booleanParam || flag;
				Vector3 vector = Vector3.zero;
				if (flag2)
				{
					if (flag && hCutsceneData.m_vMiniViewScreenWorldPos != null)
					{
						vector = hCutsceneData.m_vMiniViewScreenWorldPos.Value;
					}
					else if (this.HasFlag(CutsceneEvent.Flags.AudioHasObjectReferenceTarget) && this.m_hRuntimeTransform != null)
					{
						vector = this.m_hRuntimeTransform.position;
					}
					else
					{
						vector = hCutsceneWrapper.LocalPositionToWorld(this.vectorParam);
					}
				}
				AudioClip audioClip;
				if (this.m_hRuntimeScriptAudio != null)
				{
					if (!this.m_hRuntimeScriptAudio.HasDedicatedInstance())
					{
						this.m_hRuntimeScriptAudio.PrepareDedicated(false, SGGameAudio.CHANNEL.ID.InteractUI, false);
					}
					if (flag2)
					{
						this.m_hRuntimeScriptAudio.SetPosition(new Vector3?(vector), 1f);
					}
					this.m_hRuntimeScriptAudio.PlayDedicated(0f, num);
				}
				else if (this.TryGetReferenceAs<AudioClip>(out audioClip))
				{
					if (flag2)
					{
						bool flag3 = false;
						if (this.HasFlag(CutsceneEvent.Flags.AudioHasObjectReferenceTarget) && this.m_hRuntimeTransform != null && this.HasFlag(CutsceneEvent.Flags.AudioFollowsTransform))
						{
							flag3 = true;
							SGGameAudio gameAudio = SGFW.GameAudio;
							this.m_nRuntimeInt = (int)gameAudio.GetDedicatedAudio(audioClip, this.HasFlag(CutsceneEvent.Flags.AudioIsLoopedBackgroundMusic), false, SGGameAudio.CHANNEL.ID.SFX);
							gameAudio.SetPosition((uint)this.m_nRuntimeInt, new Vector3?(vector), 1f);
							gameAudio.Play((uint)this.m_nRuntimeInt, 0f, num);
							this.lengthInFrames = Mathf.CeilToInt(audioClip.length * 60f);
						}
						if (!flag3)
						{
							SGGameAudio gameAudio2 = SGFW.GameAudio;
							this.m_nRuntimeInt = (int)gameAudio2.GetDedicatedAudio(audioClip, this.HasFlag(CutsceneEvent.Flags.AudioIsLoopedBackgroundMusic), false, SGGameAudio.CHANNEL.ID.SFX);
							gameAudio2.SetPosition((uint)this.m_nRuntimeInt, new Vector3?(vector), 1f);
							gameAudio2.Play((uint)this.m_nRuntimeInt, 0f, num);
						}
					}
					else
					{
						SGGameAudio gameAudio3 = SGFW.GameAudio;
						this.m_nRuntimeInt = (int)gameAudio3.GetDedicatedAudio(audioClip, this.HasFlag(CutsceneEvent.Flags.AudioIsLoopedBackgroundMusic), false, SGGameAudio.CHANNEL.ID.SFX);
						gameAudio3.Play((uint)this.m_nRuntimeInt, 0f, num);
					}
				}
			}
			break;
		case CutsceneEventType.PlayAnimation:
			if (this.m_hRuntimeAnimator != null && this.text != "Not Set")
			{
				float num2 = Cutscene.FrameToTime(this.intParam2) + num;
				float num3 = Mathf.Max(Cutscene.FrameToTime((int)this.easeIn) - num, 0f);
				if (this.easeIn > 0)
				{
					this.m_hRuntimeAnimator.CrossFadeInFixedTime(this.text, num3, this.intParam, num2);
				}
				else
				{
					this.m_hRuntimeAnimator.PlayInFixedTime(this.text, this.intParam, num2);
				}
				this.m_hRuntimeAnimator.Ext_ForceUpdate(Mathf.Epsilon);
			}
			break;
		case CutsceneEventType.ActivateObject:
		case CutsceneEventType.DeactivateObject:
			if (this.m_hRuntimeObject != null)
			{
				this.m_hRuntimeObject.SetActive(this.type == CutsceneEventType.ActivateObject);
			}
			break;
		case (CutsceneEventType)8:
		case CutsceneEventType.Translate:
		case CutsceneEventType.Rotate:
		case CutsceneEventType.ParentObject:
		case CutsceneEventType.UnparentObject:
			break;
		case CutsceneEventType.PlayTransition:
		{
			TransitionSettings transitionSettings;
			if (this.TryGetReferenceAs<TransitionSettings>(out transitionSettings))
			{
				bool flag4 = (hCutsceneData.m_nCutsceneFlags & CutsceneHandler.RunningCutscene.CutsceneFlags.IsRunningAsMiniView) != CutsceneHandler.RunningCutscene.CutsceneFlags.None || this.booleanParam;
				if (num < transitionSettings.transitionLength)
				{
					if (flag4)
					{
						SGFW.GameLogic.LevelLogic.SetMiniViewTransition(transitionSettings, FuzzyTransition.TransitionType.CutsceneTrigger, num);
					}
					else
					{
						SGFW.GameLogic.LevelLogic.SetGameViewTransition(transitionSettings, FuzzyTransition.TransitionType.CutsceneTrigger, num);
					}
				}
			}
			break;
		}
		case CutsceneEventType.ActivateObjectChild:
			if (this.m_hRuntimeOtherReferenceTransform != null)
			{
				this.m_hRuntimeOtherReferenceTransform.gameObject.SetActive(true);
			}
			break;
		case CutsceneEventType.DeactivateObjectChild:
			if (this.m_hRuntimeOtherReferenceTransform != null)
			{
				this.m_hRuntimeOtherReferenceTransform.gameObject.SetActive(false);
			}
			break;
		default:
			switch (cutsceneEventType)
			{
			case CutsceneEventType.PlayEffect:
			{
				SGGameEffect3D sggameEffect3D;
				if (this.TryGetReferenceAs<SGGameEffect3D>(out sggameEffect3D) && num < sggameEffect3D.GetLengthInTime())
				{
					SGGameEffectHandler instance = SGGameEffectHandler.Instance;
					this.m_nRuntimeInt = (int)instance.StartEffect(sggameEffect3D, SGGameEffectHandler.EffectLayerMask.Default, Matrix4x4.TRS(hCutsceneWrapper.LocalPositionToWorld(this.vectorParam), hCutsceneWrapper.LocalRotationToWorld(Quaternion.Euler(this.vectorParam2)), this.vectorParam3));
					instance.SetEffectTime((uint)this.m_nRuntimeInt, num);
				}
				break;
			}
			case CutsceneEventType.UI:
			{
				UIElement uielement;
				if (this.m_hRuntimeObject != null && this.m_hRuntimeObject.TryGetComponent<UIElement>(out uielement))
				{
					uielement.SetVisible(true);
				}
				break;
			}
			case CutsceneEventType.CameraShake:
			{
				CameraShakePreset cameraShakePreset;
				if (this.TryGetReferenceAs<CameraShakePreset>(out cameraShakePreset))
				{
					FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
					if (levelLogic != null)
					{
						CameraShakePreset.Target target = (CameraShakePreset.Target)this.intParam;
						if ((hCutsceneData.m_nCutsceneFlags & CutsceneHandler.RunningCutscene.CutsceneFlags.IsRunningAsMiniView) != CutsceneHandler.RunningCutscene.CutsceneFlags.None && (target & CameraShakePreset.Target.MainCamera) != CameraShakePreset.Target.None)
						{
							target = CameraShakePreset.Target.MiniView;
						}
						if (num < cameraShakePreset.duration)
						{
							levelLogic.TriggerCameraShake(CameraShakePreset.Layer.Cutscene, target, cameraShakePreset, num);
						}
					}
				}
				break;
			}
			}
			break;
		}
		this.m_nRuntimeFlags[0] = true;
	}

	// Token: 0x06000B71 RID: 2929 RVA: 0x00052220 File Offset: 0x00050420
	public static Material GetLoreleiEmissiveMaterial()
	{
		Lorelei l_hLoreleiInstance = FuzzyGameState.LoreleiState.l_hLoreleiInstance;
		if (l_hLoreleiInstance != null)
		{
			return l_hLoreleiInstance.loreleiSunglassesEmissive;
		}
		return null;
	}

	// Token: 0x06000B72 RID: 2930 RVA: 0x00052244 File Offset: 0x00050444
	public static LoreleiSettings GetLoreleiSettings()
	{
		return LevelConfig.Active.loreleiSettings;
	}

	// Token: 0x06000B73 RID: 2931 RVA: 0x0005224B File Offset: 0x0005044B
	public bool IsRenderParamEvent()
	{
		return this.type == CutsceneEventType.LaserEyesRenderControl || this.type == CutsceneEventType.ShaderParamOverride;
	}

	// Token: 0x06000B74 RID: 2932 RVA: 0x00052263 File Offset: 0x00050463
	public bool IsContinuousEvent()
	{
		return this.IsRenderParamEvent() || this.type == CutsceneEventType.AnimationParameter;
	}

	// Token: 0x06000B75 RID: 2933 RVA: 0x0005227C File Offset: 0x0005047C
	public void ApplyRenderParams(RendererMaterialPropertyBlockModifier hModifier, float fTime)
	{
		if (this.type == CutsceneEventType.LaserEyesRenderControl)
		{
			float num = Mathf.InverseLerp(this.GetStartTime(), this.GetEndTime(), fTime);
			float num2 = this.animCurve.Evaluate(num);
			LoreleiSettings loreleiSettings = CutsceneEvent.GetLoreleiSettings();
			if (loreleiSettings != null)
			{
				Color color = Color.Lerp(loreleiSettings.laserEyesDisabledColor01, loreleiSettings.laserEyesCutsceneIdleColor01, num2);
				Color color2 = Color.Lerp(loreleiSettings.laserEyesDisabledColor02, loreleiSettings.laserEyesCutsceneIdleColor02, num2);
				hModifier.SetColor("_EmissiveColor", color);
				hModifier.SetColor("_EmissiveColor2", color2);
				SGFW.GameInput.SetLaserEyesControllerTargetValue(num2);
			}
		}
	}

	// Token: 0x06000B76 RID: 2934 RVA: 0x00052310 File Offset: 0x00050510
	public void ApplyContinuousParam(float fTime, CutsceneWrapper hCutsceneWrapper)
	{
		Animator animator;
		if (this.type == CutsceneEventType.AnimationParameter && !string.IsNullOrEmpty(this.text) && hCutsceneWrapper.GetObjectAnimator(this.objectName, out animator))
		{
			float num = Mathf.InverseLerp(this.GetStartTime(), this.GetEndTime(), fTime);
			float num2 = this.animCurve.Evaluate(num);
			animator.SetFloat(this.text, num2);
		}
	}

	// Token: 0x06000B77 RID: 2935 RVA: 0x00052374 File Offset: 0x00050574
	public void ApplyRenderParams(float fTime, CutsceneWrapper hCutsceneWrapper)
	{
		if (this.type == CutsceneEventType.ShaderParamOverride)
		{
			Material loreleiEmissiveMaterial = CutsceneEvent.GetLoreleiEmissiveMaterial();
			List<Material> l_hMaterialList = SGHelpers.SharedLists.l_hMaterialList;
			float num = Mathf.InverseLerp(this.GetStartTime(), this.GetEndTime(), fTime);
			float num2 = this.animCurve.Evaluate(num);
			List<Renderer> l_hRendererList = SGHelpers.SharedLists.l_hRendererList;
			if (this.booleanParam)
			{
				CutsceneEvent.GetVisualModeRenderers(this.objectName, hCutsceneWrapper, l_hRendererList);
			}
			else
			{
				CutsceneEvent.GetRenderers(this.objectName, hCutsceneWrapper, this.objectReferences, l_hRendererList);
			}
			switch (this.intParam)
			{
			case 0:
			{
				int i = 0;
				int count = l_hRendererList.Count;
				while (i < count)
				{
					Renderer renderer = l_hRendererList[i];
					if (num > 0f || !hCutsceneWrapper.HasAppliedShaderParam(CutsceneEvent.ShaderParamOverride.AlphaScaler, renderer))
					{
						hCutsceneWrapper.OnShaderParamApplied(CutsceneEvent.ShaderParamOverride.AlphaScaler, renderer);
						int j = 0;
						int num3 = renderer.Ext_GetSharedMaterials(l_hMaterialList);
						while (j < num3)
						{
							SGHelpers.Rendering.TempMaterialBlock.BeginModify(renderer, j).SetFloat(SGShaderParam.AlphaScaler, num2);
							SGHelpers.Rendering.TempMaterialBlock.End();
							j++;
						}
					}
					i++;
				}
				break;
			}
			case 1:
			{
				Vector3 vector = Vector3.Lerp(this.GetVector3FromFloatArray(0), this.GetVector3FromFloatArray(6), num2);
				Vector3 vector2 = Vector3.Lerp(this.GetVector3FromFloatArray(3), this.GetVector3FromFloatArray(9), num2);
				Color color = new Color(vector.x, vector.y, vector.z, 0f);
				Color color2 = new Color(vector2.x, vector2.y, vector2.z, 0f);
				int k = 0;
				int count2 = l_hRendererList.Count;
				while (k < count2)
				{
					Renderer renderer2 = l_hRendererList[k];
					if (num > 0f || !hCutsceneWrapper.HasAppliedShaderParam(CutsceneEvent.ShaderParamOverride.EmissiveColor, renderer2))
					{
						hCutsceneWrapper.OnShaderParamApplied(CutsceneEvent.ShaderParamOverride.EmissiveColor, renderer2);
						int l = 0;
						int num4 = renderer2.Ext_GetSharedMaterials(l_hMaterialList);
						while (l < num4)
						{
							if (!(l_hMaterialList[l] == loreleiEmissiveMaterial))
							{
								MaterialPropertyBlock materialPropertyBlock = SGHelpers.Rendering.TempMaterialBlock.BeginModify(renderer2, l);
								materialPropertyBlock.SetColor(SGShaderParam.EmissiveColor, color);
								materialPropertyBlock.SetColor(SGShaderParam.EmissiveColor2, color2);
								SGHelpers.Rendering.TempMaterialBlock.End();
							}
							l++;
						}
					}
					k++;
				}
				break;
			}
			case 2:
			{
				Vector3 vector3 = Vector3.Lerp(this.GetVector3FromFloatArray(0), this.GetVector3FromFloatArray(3), num2);
				Color color3 = new Color(vector3.x, vector3.y, vector3.z, 1f);
				int m = 0;
				int count3 = l_hRendererList.Count;
				while (m < count3)
				{
					Renderer renderer3 = l_hRendererList[m];
					if (num > 0f || !hCutsceneWrapper.HasAppliedShaderParam(CutsceneEvent.ShaderParamOverride.ColorMultiply, renderer3))
					{
						hCutsceneWrapper.OnShaderParamApplied(CutsceneEvent.ShaderParamOverride.ColorMultiply, renderer3);
						int n = 0;
						int num5 = renderer3.Ext_GetSharedMaterials(l_hMaterialList);
						while (n < num5)
						{
							SGHelpers.Rendering.TempMaterialBlock.BeginModify(renderer3, n).SetColor(SGShaderParam.ColorMultiply, color3);
							SGHelpers.Rendering.TempMaterialBlock.End();
							n++;
						}
					}
					m++;
				}
				break;
			}
			}
			l_hRendererList.Clear();
			l_hMaterialList.Clear();
		}
	}

	// Token: 0x06000B78 RID: 2936 RVA: 0x0005264B File Offset: 0x0005084B
	private float GetAdditionalFloatParamValueNoNullCheck(int nIndex)
	{
		if (this.additionalFloatParams.Length <= nIndex)
		{
			return 0f;
		}
		return this.additionalFloatParams[nIndex];
	}

	// Token: 0x06000B79 RID: 2937 RVA: 0x00052668 File Offset: 0x00050868
	public Vector2 GetVector2FromFloatArray(int nOffset)
	{
		Vector2 zero = Vector2.zero;
		if (this.additionalFloatParams != null)
		{
			zero.x = this.GetAdditionalFloatParamValueNoNullCheck(nOffset);
			zero.y = this.GetAdditionalFloatParamValueNoNullCheck(nOffset + 1);
		}
		return zero;
	}

	// Token: 0x06000B7A RID: 2938 RVA: 0x000526A4 File Offset: 0x000508A4
	private Vector3 GetVector3FromFloatArray(int nOffset)
	{
		Vector3 zero = Vector3.zero;
		if (this.additionalFloatParams != null)
		{
			zero.x = this.GetAdditionalFloatParamValueNoNullCheck(nOffset);
			zero.y = this.GetAdditionalFloatParamValueNoNullCheck(nOffset + 1);
			zero.z = this.GetAdditionalFloatParamValueNoNullCheck(nOffset + 2);
		}
		return zero;
	}

	// Token: 0x06000B7B RID: 2939 RVA: 0x000526F0 File Offset: 0x000508F0
	private Vector4 GetVector4FromFloatArray(int nOffset)
	{
		Vector4 zero = Vector4.zero;
		if (this.additionalFloatParams != null)
		{
			zero.x = this.GetAdditionalFloatParamValueNoNullCheck(nOffset);
			zero.y = this.GetAdditionalFloatParamValueNoNullCheck(nOffset + 1);
			zero.z = this.GetAdditionalFloatParamValueNoNullCheck(nOffset + 2);
			zero.w = this.GetAdditionalFloatParamValueNoNullCheck(nOffset + 3);
		}
		return zero;
	}

	// Token: 0x06000B7C RID: 2940 RVA: 0x0005274C File Offset: 0x0005094C
	private static void GetRenderers(string sObjectName, CutsceneWrapper hCutsceneWrapper, string[] hObjectReferences, List<Renderer> hRenderers)
	{
		hRenderers.Clear();
		CutsceneObject cutsceneObject;
		if (hObjectReferences != null && hCutsceneWrapper.GetCutsceneObjectFromIdentifierName(sObjectName, out cutsceneObject))
		{
			int i = 0;
			int num = hObjectReferences.Length;
			while (i < num)
			{
				Renderer renderer = null;
				if ((!(renderer == null) || cutsceneObject.m_runtimeData.GetRendererReference(hObjectReferences[i], out renderer)) && renderer != null)
				{
					hRenderers.AddUnique(renderer);
				}
				i++;
			}
		}
	}

	// Token: 0x06000B7D RID: 2941 RVA: 0x000527AC File Offset: 0x000509AC
	private static void GetVisualModeRenderers(string sObjectName, CutsceneWrapper hCutsceneWrapper, List<Renderer> hRenderers)
	{
		hRenderers.Clear();
		CutsceneObject cutsceneObject;
		if (hCutsceneWrapper.GetCutsceneObjectFromIdentifierName(sObjectName, out cutsceneObject))
		{
			cutsceneObject.GetVisualModeRenderers(hRenderers);
		}
	}

	// Token: 0x06000B7E RID: 2942 RVA: 0x000527D1 File Offset: 0x000509D1
	public void LowerInitializedFlag()
	{
		if (this.type == CutsceneEventType.PlayAnimation && this.m_nRuntimeFlags[0])
		{
			this.m_nRuntimeFlags[0] = false;
		}
	}

	// Token: 0x06000B7F RID: 2943 RVA: 0x000527F8 File Offset: 0x000509F8
	public bool RuntimeUpdate(float fTime, CutsceneHandler.RunningCutscene.RunningCutsceneData hCutsceneData)
	{
		CutsceneWrapper hCutsceneWrapper = hCutsceneData.m_hCutsceneWrapper;
		if (!this.m_nRuntimeFlags[0])
		{
			this.RuntimeInit(fTime, hCutsceneData);
		}
		bool flag = fTime >= this.GetEndTime();
		CutsceneEventType cutsceneEventType = this.type;
		UIElement uielement;
		if (cutsceneEventType <= CutsceneEventType.CameraTransform)
		{
			switch (cutsceneEventType)
			{
			case CutsceneEventType.WaitForLoreleiPosition:
				if (fTime >= this.GetEndTime() || this.m_nRuntimeFlags[1])
				{
					Vector3 vector = hCutsceneData.m_vLoreleiCenterPos - this.vectorParam;
					vector.y = 0f;
					float magnitude = vector.magnitude;
					if (!this.booleanParam)
					{
						return magnitude < this.floatParam;
					}
					return magnitude > this.floatParam;
				}
				break;
			case (CutsceneEventType)2:
			case CutsceneEventType.PlayAnimation:
			case CutsceneEventType.ActivateObject:
			case CutsceneEventType.DeactivateObject:
			case (CutsceneEventType)8:
				break;
			case CutsceneEventType.Dialog:
				if (fTime < this.GetEndTime() && !this.m_nRuntimeFlags[1])
				{
					return false;
				}
				if (!this.booleanParam)
				{
					return true;
				}
				if (hCutsceneData.m_bButtonDown)
				{
					hCutsceneData.m_bButtonDown = false;
					return true;
				}
				return false;
			case CutsceneEventType.PlayAudio:
				if (this.booleanParam && this.HasFlag(CutsceneEvent.Flags.AudioHasObjectReferenceTarget) && this.m_hRuntimeTransform != null && this.HasFlag(CutsceneEvent.Flags.AudioFollowsTransform) && this.m_nRuntimeInt != 0)
				{
					SGFW.GameAudio.SetPosition((uint)this.m_nRuntimeInt, new Vector3?(this.m_hRuntimeTransform.position), 1f);
					if (flag)
					{
						this.StopAudio(false, false);
					}
				}
				break;
			case CutsceneEventType.Translate:
				if (this.m_hRuntimeTransform != null)
				{
					Vector3 zero = Vector3.zero;
					Vector3 zero2 = Vector3.zero;
					Vector3 one = Vector3.one;
					this.GetTransformValue(ref zero, ref zero2, ref one, fTime, hCutsceneWrapper);
					this.m_hRuntimeTransform.position = hCutsceneWrapper.LocalPositionToWorld(zero);
					if (this.HasFlag(CutsceneEvent.Flags.AlignRotationToMovement))
					{
						this.m_hRuntimeTransform.rotation = hCutsceneWrapper.LocalRotationToWorld(Quaternion.Euler(zero2));
					}
				}
				break;
			case CutsceneEventType.Rotate:
				if (this.m_hRuntimeTransform != null)
				{
					Vector3 zero3 = Vector3.zero;
					Vector3 zero4 = Vector3.zero;
					Vector3 one2 = Vector3.one;
					this.GetTransformValue(ref zero3, ref zero4, ref one2, fTime, hCutsceneWrapper);
					this.m_hRuntimeTransform.rotation = hCutsceneWrapper.LocalRotationToWorld(Quaternion.Euler(zero4));
				}
				break;
			case CutsceneEventType.ParentObject:
				CutsceneEvent.UpdateObjectTransform(this, this.m_hRuntimeTransform, this.m_hRuntimeOtherReferenceTransform);
				break;
			case CutsceneEventType.UnparentObject:
			{
				Vector3 vector2 = hCutsceneData.m_hCutsceneWrapper.LocalPositionToWorld(this.vectorParam);
				Quaternion quaternion = hCutsceneData.m_hCutsceneWrapper.LocalRotationToWorld(Quaternion.Euler(this.vectorParam2));
				this.m_hRuntimeTransform.SetPositionAndRotation(vector2, quaternion);
				break;
			}
			default:
				if (cutsceneEventType == CutsceneEventType.CameraTransform)
				{
					if (this.m_hRuntimeTransform != null)
					{
						Vector3 zero5 = Vector3.zero;
						Vector3 zero6 = Vector3.zero;
						Vector3 one3 = Vector3.one;
						this.GetTransformValue(ref zero5, ref zero6, ref one3, fTime, hCutsceneWrapper);
						this.m_hRuntimeTransform.SetPositionAndRotation(hCutsceneWrapper.LocalPositionToWorld(zero5), hCutsceneWrapper.LocalRotationToWorld(Quaternion.Euler(zero6)));
					}
				}
				break;
			}
		}
		else if (cutsceneEventType != CutsceneEventType.UI)
		{
			if (cutsceneEventType == CutsceneEventType.Scale)
			{
				if (this.m_hRuntimeTransform != null)
				{
					Vector3 zero7 = Vector3.zero;
					Vector3 zero8 = Vector3.zero;
					Vector3 one4 = Vector3.one;
					this.GetTransformValue(ref zero7, ref zero8, ref one4, fTime, hCutsceneWrapper);
					this.m_hRuntimeTransform.localScale = one4;
				}
			}
		}
		else if (this.m_hRuntimeObject != null && this.m_hRuntimeObject.TryGetComponent<UIElement>(out uielement))
		{
			if (flag)
			{
				uielement.SetVisible(false);
			}
			else if (this.lengthInFrames > 0)
			{
				float num = Mathf.InverseLerp(this.GetStartTime(), this.GetEndTime(), fTime);
				uielement.SetAlphaScaler(this.animCurve.Evaluate(num));
			}
		}
		return flag;
	}

	// Token: 0x06000B80 RID: 2944 RVA: 0x00052BB4 File Offset: 0x00050DB4
	public bool GetPlaybackSynchronizationTime(out float fTime)
	{
		if (!this.HasFlag(CutsceneEvent.Flags.IsPlaybackTimeController) || this.m_nRuntimeFlags[2] || this.type != CutsceneEventType.PlayAudio || this.m_hRuntimeScriptAudio == null || !this.m_hRuntimeScriptAudio.HasDedicatedInstance())
		{
			fTime = -1f;
			return false;
		}
		if (this.m_hRuntimeScriptAudio.IsPlaying())
		{
			fTime = this.m_hRuntimeScriptAudio.GetCurrentTime() + Cutscene.FrameToTime(this.frame);
			return true;
		}
		fTime = this.m_hRuntimeScriptAudio.GetPlaybackLength() + Cutscene.FrameToTime(this.frame);
		this.m_nRuntimeFlags[2] = true;
		return true;
	}

	// Token: 0x06000B81 RID: 2945 RVA: 0x00052C54 File Offset: 0x00050E54
	public void StopAudio(bool bKeepBackgroundTrack, bool bKeepAliveScriptAudio)
	{
		if (this.type == CutsceneEventType.PlayAudio)
		{
			if (this.m_nRuntimeInt != 0)
			{
				bool flag = true;
				if (this.HasFlag(CutsceneEvent.Flags.AudioIsLoopedBackgroundMusic) && bKeepBackgroundTrack)
				{
					flag = false;
				}
				if (flag)
				{
					SGFW.GameAudio.Stop((uint)this.m_nRuntimeInt, true, 0.5f);
					this.m_nRuntimeInt = 0;
				}
			}
			if (this.m_hRuntimeScriptAudio != null)
			{
				if (bKeepAliveScriptAudio)
				{
					CutsceneHandler.KeepAliveScriptAudio(this.m_hRuntimeScriptAudio);
				}
				else
				{
					CutsceneHandler.StopScriptAudio(this.m_hRuntimeScriptAudio, 0.5f);
				}
				this.m_hRuntimeScriptAudio = null;
			}
		}
	}

	// Token: 0x06000B82 RID: 2946 RVA: 0x00052CD8 File Offset: 0x00050ED8
	public Cutscene.TransformTargetType GetTransformTargetType()
	{
		Cutscene.TransformTargetType transformTargetType = Cutscene.TransformTargetType.Object;
		if ((this.flags & 4) != 0)
		{
			transformTargetType = Cutscene.TransformTargetType.Camera;
		}
		if (this.type == CutsceneEventType.CameraTransform)
		{
			transformTargetType = Cutscene.TransformTargetType.Camera;
		}
		return transformTargetType;
	}

	// Token: 0x06000B83 RID: 2947 RVA: 0x00052D00 File Offset: 0x00050F00
	public bool IsEventTransformTargetType(Cutscene.TransformTargetType nTransformTarget)
	{
		return this.GetTransformTargetType() == nTransformTarget;
	}

	// Token: 0x06000B84 RID: 2948 RVA: 0x00052D0C File Offset: 0x00050F0C
	public void GetTransformValue(ref Vector3 vPosition, ref Vector3 vRotation, ref Vector3 vScale, float fTime, CutsceneWrapper hCutsceneWrapper)
	{
		fTime = Mathf.Min(fTime, this.GetEndTime());
		float num = fTime - this.GetStartTime();
		CutsceneEventType cutsceneEventType = this.type;
		switch (cutsceneEventType)
		{
		case CutsceneEventType.Translate:
		{
			if (this.lengthInFrames <= 0)
			{
				vPosition = this.m_vRuntimeVectorParam2;
				if (this.HasFlag(CutsceneEvent.Flags.AlignRotationToMovement))
				{
					vRotation = Quaternion.LookRotation((this.m_vRuntimeVectorParam2 - this.m_vRuntimeVectorParam).normalized, Vector3.up).eulerAngles;
				}
				return;
			}
			float mainInterpolationValue = this.GetMainInterpolationValue(fTime);
			Vector3 vector = this.m_vRuntimeVectorParam2 - this.m_vRuntimeVectorParam;
			float num2 = 13f / (float)this.lengthInFrames;
			CutscenePath cutscenePath;
			if (this.HasFlag(CutsceneEvent.Flags.UseCurveMovement))
			{
				Vector3 vRuntimeVectorParam = this.m_vRuntimeVectorParam;
				Vector3 translateStartTangentOut = this.GetTranslateStartTangentOut();
				Vector3 vRuntimeVectorParam2 = this.m_vRuntimeVectorParam2;
				Vector3 translateTargetTangentOut = this.GetTranslateTargetTangentOut();
				float cubicHermitLinearLerpValueEstimate = SGHelpers.Curves.GetCubicHermitLinearLerpValueEstimate(vRuntimeVectorParam, translateStartTangentOut, vRuntimeVectorParam2, translateTargetTangentOut, mainInterpolationValue);
				float cubicHermitLinearLerpValueEstimate2 = SGHelpers.Curves.GetCubicHermitLinearLerpValueEstimate(vRuntimeVectorParam, translateStartTangentOut, vRuntimeVectorParam2, translateTargetTangentOut, Mathf.Clamp01(mainInterpolationValue + num2));
				vPosition = SGHelpers.Curves.CubicHermitNormalized(vRuntimeVectorParam, translateStartTangentOut, vRuntimeVectorParam2, translateTargetTangentOut, cubicHermitLinearLerpValueEstimate);
				vector = SGHelpers.Curves.CubicHermitNormalizedTangent(vRuntimeVectorParam, translateStartTangentOut, vRuntimeVectorParam2, translateTargetTangentOut, cubicHermitLinearLerpValueEstimate);
				vector.y = 0f;
				if (this.HasFlag(CutsceneEvent.Flags.AlignRotationToMovement))
				{
					Vector3 vector2 = SGHelpers.Curves.CubicHermitNormalizedTangent(vRuntimeVectorParam, translateStartTangentOut, vRuntimeVectorParam2, translateTargetTangentOut, cubicHermitLinearLerpValueEstimate2);
					vector2.y = 0f;
					vector = Vector3.Slerp(vector, vector2, 0.55f);
				}
			}
			else if (this.HasFlag(CutsceneEvent.Flags.UsePathMovement) && hCutsceneWrapper.GetPathFromIdentifierName(this.object2Name, out cutscenePath))
			{
				Vector3 vector3 = Vector3.zero;
				Vector3 vector4 = Vector3.zero;
				Vector3 vector5 = Vector3.zero;
				Vector3 vector6 = Vector3.zero;
				float num3 = 0f;
				Vector3 vector7;
				Vector3 vector8;
				Vector3 vector9;
				Vector3 vector10;
				float cubicHermitLinearLerpValueEstimate3;
				if (this.intParam == -1)
				{
					cutscenePath.GetCurveParamsFromLerp(mainInterpolationValue, out vector7, out vector8, out vector9, out vector10, out cubicHermitLinearLerpValueEstimate3);
					if (this.HasFlag(CutsceneEvent.Flags.AlignRotationToMovement))
					{
						cutscenePath.GetCurveParamsFromLerp(Mathf.Clamp01(mainInterpolationValue + num2), out vector3, out vector4, out vector5, out vector6, out num3);
					}
				}
				else
				{
					float num4;
					cutscenePath.GetCurveFromSection(this.intParam, out vector7, out vector8, out vector9, out vector10, out num4);
					cubicHermitLinearLerpValueEstimate3 = SGHelpers.Curves.GetCubicHermitLinearLerpValueEstimate(vector7, vector8, vector9, vector10, mainInterpolationValue);
					num3 = SGHelpers.Curves.GetCubicHermitLinearLerpValueEstimate(vector3, vector4, vector5, vector6, Mathf.Clamp01(mainInterpolationValue + num2));
					vector3 = vector7;
					vector4 = vector8;
					vector5 = vector9;
					vector6 = vector10;
				}
				vPosition = SGHelpers.Curves.CubicHermitNormalized(vector7, vector8, vector9, vector10, cubicHermitLinearLerpValueEstimate3);
				vector = SGHelpers.Curves.CubicHermitNormalizedTangent(vector7, vector8, vector9, vector10, cubicHermitLinearLerpValueEstimate3);
				vector.y = 0f;
				if (this.HasFlag(CutsceneEvent.Flags.AlignRotationToMovement))
				{
					Vector3 vector11 = SGHelpers.Curves.CubicHermitNormalizedTangent(vector3, vector4, vector5, vector6, num3);
					vector11.y = 0f;
					vector = Vector3.Slerp(vector, vector11, 0.55f);
				}
			}
			else
			{
				vPosition = Vector3.Lerp(this.m_vRuntimeVectorParam, this.m_vRuntimeVectorParam2, mainInterpolationValue);
			}
			if (this.HasFlag(CutsceneEvent.Flags.AlignRotationToMovement))
			{
				float num5 = 1f;
				if (this.easeInSecondary > 0)
				{
					num5 = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(num / Cutscene.FrameToTime((int)this.easeInSecondary)));
				}
				vector.y = 0f;
				Quaternion quaternion = Quaternion.Euler(this.m_vRuntimeVectorParamSecondary);
				Quaternion quaternion2 = Quaternion.LookRotation(vector.normalized, Vector3.up);
				vRotation = Quaternion.Slerp(quaternion, quaternion2, num5).eulerAngles;
				return;
			}
			break;
		}
		case CutsceneEventType.Rotate:
			if (this.lengthInFrames <= 0)
			{
				vRotation = this.m_vRuntimeVectorParam2;
				return;
			}
			vRotation = Vector3.Lerp(this.m_vRuntimeVectorParam, this.m_vRuntimeVectorParam2, this.GetMainInterpolationValue(fTime));
			return;
		case CutsceneEventType.ParentObject:
			break;
		case CutsceneEventType.UnparentObject:
			vPosition = this.vectorParam;
			vRotation = this.vectorParam2;
			return;
		default:
			if (cutsceneEventType != CutsceneEventType.CameraTransform)
			{
				if (cutsceneEventType != CutsceneEventType.Scale)
				{
					return;
				}
				if (this.lengthInFrames <= 0)
				{
					vScale = this.m_vRuntimeVectorParam2;
					return;
				}
				vScale = Vector3.Lerp(this.m_vRuntimeVectorParam, this.m_vRuntimeVectorParam2, this.GetMainInterpolationValue(fTime));
				return;
			}
			else
			{
				float mainInterpolationValue2 = this.GetMainInterpolationValue(fTime);
				vPosition = Vector3.Lerp(this.m_vRuntimeVectorValues[0], this.m_vRuntimeVectorValues[1], mainInterpolationValue2);
				vRotation = Vector3.Lerp(this.m_vRuntimeVectorValues[2], this.m_vRuntimeVectorValues[3], mainInterpolationValue2);
			}
			break;
		}
	}

	// Token: 0x06000B85 RID: 2949 RVA: 0x00053154 File Offset: 0x00051354
	public static void UpdateObjectTransform(CutsceneEvent hEvent, Transform hTransform, Transform hParentTransform)
	{
		if (hTransform == null)
		{
			return;
		}
		if (hEvent.type == CutsceneEventType.ParentObject)
		{
			if (hParentTransform != null)
			{
				Vector3 vector = hParentTransform.TransformPoint(hEvent.vectorParam);
				Quaternion quaternion = hParentTransform.rotation * Quaternion.Euler(hEvent.vectorParam2);
				hTransform.SetPositionAndRotation(vector, quaternion);
				return;
			}
		}
		else if (hEvent.type == CutsceneEventType.UnparentObject)
		{
			hTransform.localPosition = hEvent.vectorParam;
			hTransform.localEulerAngles = hEvent.vectorParam2;
		}
	}

	// Token: 0x06000B86 RID: 2950 RVA: 0x000531D0 File Offset: 0x000513D0
	public RoomCameraZone GetCameraZone(CutsceneWrapper hCutsceneWrapper)
	{
		CutsceneEventType cutsceneEventType = this.type;
		CutsceneCamera cutsceneCamera3;
		if (cutsceneEventType != CutsceneEventType.Dialog)
		{
			CutsceneCamera cutsceneCamera2;
			if (cutsceneEventType != CutsceneEventType.Camera)
			{
				if (cutsceneEventType == CutsceneEventType.CameraTransform)
				{
					CutsceneCamera cutsceneCamera;
					if (this.GetTransformActiveMode() == CutsceneEvent.CameraTransformActiveMode.MainCamera && hCutsceneWrapper.GetCutsceneCameraFromIdentifierName(this.objectName, out cutsceneCamera))
					{
						return cutsceneCamera.m_runtimeData.m_hCameraZone;
					}
				}
			}
			else if (hCutsceneWrapper.GetCutsceneCameraFromIdentifierName(this.objectName, out cutsceneCamera2) && !this.booleanParam)
			{
				return cutsceneCamera2.m_runtimeData.m_hCameraZone;
			}
		}
		else if (hCutsceneWrapper.GetCutsceneCameraFromIdentifierName(this.objectName, out cutsceneCamera3))
		{
			return cutsceneCamera3.m_runtimeData.m_hCameraZone;
		}
		return null;
	}

	// Token: 0x06000B87 RID: 2951 RVA: 0x0005325C File Offset: 0x0005145C
	public RoomCameraZone GetMiniViewCameraZone(CutsceneWrapper hCutsceneWrapper)
	{
		CutsceneEventType cutsceneEventType = this.type;
		CutsceneCamera cutsceneCamera3;
		if (cutsceneEventType != CutsceneEventType.Dialog)
		{
			CutsceneCamera cutsceneCamera2;
			if (cutsceneEventType != CutsceneEventType.Camera)
			{
				if (cutsceneEventType == CutsceneEventType.CameraTransform)
				{
					CutsceneCamera cutsceneCamera;
					if (this.GetTransformActiveMode() == CutsceneEvent.CameraTransformActiveMode.MiniViewCamera && hCutsceneWrapper.GetCutsceneCameraFromIdentifierName(this.objectName, out cutsceneCamera))
					{
						return cutsceneCamera.m_runtimeData.m_hCameraZone;
					}
				}
			}
			else if (hCutsceneWrapper.GetCutsceneCameraFromIdentifierName(this.objectName, out cutsceneCamera2) && this.booleanParam)
			{
				return cutsceneCamera2.m_runtimeData.m_hCameraZone;
			}
		}
		else if (hCutsceneWrapper.GetCutsceneCameraFromIdentifierName(this.object2Name, out cutsceneCamera3))
		{
			return cutsceneCamera3.m_runtimeData.m_hCameraZone;
		}
		return null;
	}

	// Token: 0x06000B88 RID: 2952 RVA: 0x000532E6 File Offset: 0x000514E6
	public bool TryGetReferenceAs<ReferenceType>(out ReferenceType hReference) where ReferenceType : global::UnityEngine.Object
	{
		hReference = this.objectReference as ReferenceType;
		return hReference != null;
	}

	// Token: 0x04000C8D RID: 3213
	public CutsceneEventType type;

	// Token: 0x04000C8E RID: 3214
	public global::UnityEngine.Object objectReference;

	// Token: 0x04000C8F RID: 3215
	public Vector3 vectorParam;

	// Token: 0x04000C90 RID: 3216
	public Vector3 vectorParam2;

	// Token: 0x04000C91 RID: 3217
	public Vector3 vectorParam3;

	// Token: 0x04000C92 RID: 3218
	public Vector3 vectorParam4;

	// Token: 0x04000C93 RID: 3219
	private static CutsceneEvent.CameraTransformEventValues[] l_hDummyCameraTransformEventValues = new CutsceneEvent.CameraTransformEventValues[1];

	// Token: 0x04000C94 RID: 3220
	public CutsceneEvent.CameraTransformEventValues[] cameraTransformEventValues;

	// Token: 0x04000C95 RID: 3221
	public string text;

	// Token: 0x04000C96 RID: 3222
	private string m_sRuntimeTextTag;

	// Token: 0x04000C97 RID: 3223
	public string objectName;

	// Token: 0x04000C98 RID: 3224
	public string object2Name;

	// Token: 0x04000C99 RID: 3225
	public string[] objectReferences;

	// Token: 0x04000C9A RID: 3226
	public int frame;

	// Token: 0x04000C9B RID: 3227
	public int lengthInFrames;

	// Token: 0x04000C9C RID: 3228
	public int intParam;

	// Token: 0x04000C9D RID: 3229
	public int intParam2;

	// Token: 0x04000C9E RID: 3230
	public int layer;

	// Token: 0x04000C9F RID: 3231
	public short easeIn;

	// Token: 0x04000CA0 RID: 3232
	public short easeOut;

	// Token: 0x04000CA1 RID: 3233
	public short easeInSecondary;

	// Token: 0x04000CA2 RID: 3234
	public short easeOutSecondary;

	// Token: 0x04000CA3 RID: 3235
	public float floatParam;

	// Token: 0x04000CA4 RID: 3236
	public int flags;

	// Token: 0x04000CA5 RID: 3237
	public bool booleanParam;

	// Token: 0x04000CA6 RID: 3238
	[CopyableAnimCurve]
	public AnimationCurve animCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x04000CA7 RID: 3239
	public float[] additionalFloatParams;

	// Token: 0x04000CA8 RID: 3240
	[NonSerialized]
	public Transform m_hRuntimeOtherReferenceTransform;

	// Token: 0x04000CA9 RID: 3241
	private GameObject m_hRuntimeObject;

	// Token: 0x04000CAA RID: 3242
	private Transform m_hRuntimeTransform;

	// Token: 0x04000CAB RID: 3243
	private Animator m_hRuntimeAnimator;

	// Token: 0x04000CAC RID: 3244
	[NonSerialized]
	public Vector3 m_vRuntimeVectorParam;

	// Token: 0x04000CAD RID: 3245
	[NonSerialized]
	public Vector3 m_vRuntimeVectorParam2;

	// Token: 0x04000CAE RID: 3246
	[NonSerialized]
	public Vector3 m_vRuntimeVectorParamSecondary;

	// Token: 0x04000CAF RID: 3247
	[NonSerialized]
	private SGScriptAudio m_hRuntimeScriptAudio;

	// Token: 0x04000CB0 RID: 3248
	[NonSerialized]
	public int m_nRuntimeInt;

	// Token: 0x04000CB1 RID: 3249
	private SGBitSet32 m_nRuntimeFlags;

	// Token: 0x04000CB2 RID: 3250
	[NonSerialized]
	public Vector3[] m_vRuntimeVectorValues;

	// Token: 0x02000308 RID: 776
	public enum Flags
	{
		// Token: 0x04002517 RID: 9495
		None,
		// Token: 0x04002518 RID: 9496
		AlignRotationToMovement,
		// Token: 0x04002519 RID: 9497
		UseTranslateSpeed,
		// Token: 0x0400251A RID: 9498
		HasCameraTarget = 4,
		// Token: 0x0400251B RID: 9499
		AudioHasObjectReferenceTarget = 8,
		// Token: 0x0400251C RID: 9500
		AudioFollowsTransform = 16,
		// Token: 0x0400251D RID: 9501
		UseCurveMovement = 32,
		// Token: 0x0400251E RID: 9502
		UsePathMovement = 64,
		// Token: 0x0400251F RID: 9503
		IsAudioPreset = 128,
		// Token: 0x04002520 RID: 9504
		AudioIsLoopedBackgroundMusic = 256,
		// Token: 0x04002521 RID: 9505
		IsPlaybackTimeController = 512
	}

	// Token: 0x02000309 RID: 777
	public enum ShaderParamOverride
	{
		// Token: 0x04002523 RID: 9507
		AlphaScaler,
		// Token: 0x04002524 RID: 9508
		EmissiveColor,
		// Token: 0x04002525 RID: 9509
		ColorMultiply
	}

	// Token: 0x0200030A RID: 778
	public enum InterpolationType
	{
		// Token: 0x04002527 RID: 9511
		SmoothStep,
		// Token: 0x04002528 RID: 9512
		EaseInEaseOut,
		// Token: 0x04002529 RID: 9513
		Linear,
		// Token: 0x0400252A RID: 9514
		AnimationCurve
	}

	// Token: 0x0200030B RID: 779
	public enum CameraTransformActiveMode
	{
		// Token: 0x0400252C RID: 9516
		MainCamera,
		// Token: 0x0400252D RID: 9517
		MiniViewCamera,
		// Token: 0x0400252E RID: 9518
		None
	}

	// Token: 0x0200030C RID: 780
	[Serializable]
	public class CameraTransformEventValues
	{
		// Token: 0x0400252F RID: 9519
		public Vector3 startPosition;

		// Token: 0x04002530 RID: 9520
		public Vector3 targetPosition;

		// Token: 0x04002531 RID: 9521
		public Vector3 startRotation;

		// Token: 0x04002532 RID: 9522
		public Vector3 targetRotation;

		// Token: 0x04002533 RID: 9523
		public float startFOV = 65f;

		// Token: 0x04002534 RID: 9524
		public float targetFOV = 65f;

		// Token: 0x04002535 RID: 9525
		public Vector3 startLookAtRotationOffet;

		// Token: 0x04002536 RID: 9526
		public Vector3 targetLookAtRotationOffet;
	}

	// Token: 0x0200030D RID: 781
	private enum RuntimeFlags
	{
		// Token: 0x04002538 RID: 9528
		Initialized,
		// Token: 0x04002539 RID: 9529
		IsBlocking,
		// Token: 0x0400253A RID: 9530
		SynchronizationTimeOver
	}
}
