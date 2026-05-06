using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000F4 RID: 244
public class CutsceneWrapper
{
	// Token: 0x06000BDA RID: 3034 RVA: 0x0005543F File Offset: 0x0005363F
	public bool HasAppliedShaderParam(CutsceneEvent.ShaderParamOverride nShaderParamOverrideType, Renderer hRenderer)
	{
		switch (nShaderParamOverrideType)
		{
		case CutsceneEvent.ShaderParamOverride.AlphaScaler:
			return this.m_hAlphaScalerApplied.Contains(hRenderer);
		case CutsceneEvent.ShaderParamOverride.EmissiveColor:
			return this.m_hEmissiveApplied.Contains(hRenderer);
		case CutsceneEvent.ShaderParamOverride.ColorMultiply:
			return this.m_hColorMultiplyApplied.Contains(hRenderer);
		default:
			return false;
		}
	}

	// Token: 0x06000BDB RID: 3035 RVA: 0x0005547D File Offset: 0x0005367D
	public void OnShaderParamApplied(CutsceneEvent.ShaderParamOverride nShaderParamOverrideType, Renderer hRenderer)
	{
		switch (nShaderParamOverrideType)
		{
		case CutsceneEvent.ShaderParamOverride.AlphaScaler:
			this.m_hAlphaScalerApplied.AddUnique(hRenderer);
			return;
		case CutsceneEvent.ShaderParamOverride.EmissiveColor:
			this.m_hEmissiveApplied.AddUnique(hRenderer);
			return;
		case CutsceneEvent.ShaderParamOverride.ColorMultiply:
			this.m_hColorMultiplyApplied.AddUnique(hRenderer);
			return;
		default:
			return;
		}
	}

	// Token: 0x06000BDC RID: 3036 RVA: 0x000554BB File Offset: 0x000536BB
	public void ClearShaderParamAppliedRenderers()
	{
		this.m_hEmissiveApplied.Clear();
		this.m_hAlphaScalerApplied.Clear();
		this.m_hColorMultiplyApplied.Clear();
	}

	// Token: 0x06000BDD RID: 3037 RVA: 0x000554E0 File Offset: 0x000536E0
	public bool GetObjectAnimator(string sObject, out Animator hAnimator)
	{
		hAnimator = null;
		CutsceneObject cutsceneObject;
		if (this.GetCutsceneObjectFromIdentifierName(sObject, out cutsceneObject))
		{
			hAnimator = cutsceneObject.m_runtimeData.m_hAnimator;
		}
		return hAnimator != null;
	}

	// Token: 0x06000BDE RID: 3038 RVA: 0x00055510 File Offset: 0x00053710
	public bool IsValid()
	{
		return this.m_nWrapperType == CutsceneWrapper.WrapperType.CutsceneAsset && this.m_hCutsceneAsset != null;
	}

	// Token: 0x06000BDF RID: 3039 RVA: 0x00055529 File Offset: 0x00053729
	public void Clear()
	{
		this.m_nWrapperType = CutsceneWrapper.WrapperType.Invalid;
		this.m_hTransform = null;
		this.m_hCutsceneAsset = null;
		this.m_nCameraVariation = -1;
		this.ClearShaderParamAppliedRenderers();
	}

	// Token: 0x06000BE1 RID: 3041 RVA: 0x00055583 File Offset: 0x00053783
	public CutsceneAsset GetCutsceneAsset()
	{
		return this.m_hCutsceneAsset;
	}

	// Token: 0x06000BE2 RID: 3042 RVA: 0x0005558B File Offset: 0x0005378B
	public int GetCameraVariation()
	{
		return this.m_nCameraVariation;
	}

	// Token: 0x06000BE3 RID: 3043 RVA: 0x00055593 File Offset: 0x00053793
	public void Init(CutsceneAsset hAsset, Transform hTransform, int nCameraVariation = -1)
	{
		this.m_hTransform = null;
		this.m_hCutsceneAsset = hAsset;
		this.m_nCameraVariation = nCameraVariation;
		this.m_nWrapperType = CutsceneWrapper.WrapperType.Invalid;
		this.ClearShaderParamAppliedRenderers();
		if (this.m_hCutsceneAsset != null)
		{
			this.m_hTransform = hTransform;
			this.m_nWrapperType = CutsceneWrapper.WrapperType.CutsceneAsset;
		}
	}

	// Token: 0x06000BE4 RID: 3044 RVA: 0x000555D3 File Offset: 0x000537D3
	public Vector3 WorldPositionToLocal(Vector3 vPoint)
	{
		if (this.m_hTransform != null)
		{
			return this.m_hTransform.InverseTransformPoint(vPoint);
		}
		return vPoint;
	}

	// Token: 0x06000BE5 RID: 3045 RVA: 0x000555F1 File Offset: 0x000537F1
	public Quaternion WorldRotationToLocal(Quaternion qRotation)
	{
		if (this.m_hTransform != null)
		{
			return Quaternion.Inverse(this.m_hTransform.rotation) * qRotation;
		}
		return qRotation;
	}

	// Token: 0x06000BE6 RID: 3046 RVA: 0x00055619 File Offset: 0x00053819
	public Vector3 LocalPositionToWorld(Vector3 vPoint)
	{
		if (this.m_hTransform != null)
		{
			return this.m_hTransform.TransformPoint(vPoint);
		}
		return vPoint;
	}

	// Token: 0x06000BE7 RID: 3047 RVA: 0x00055637 File Offset: 0x00053837
	public Quaternion LocalRotationToWorld(Quaternion qRotation)
	{
		if (this.m_hTransform != null)
		{
			return this.m_hTransform.rotation * qRotation;
		}
		return qRotation;
	}

	// Token: 0x06000BE8 RID: 3048 RVA: 0x0005565A File Offset: 0x0005385A
	public Cutscene.Character GetHiddenCharacters()
	{
		if (this.m_nWrapperType == CutsceneWrapper.WrapperType.CutsceneAsset)
		{
			return this.m_hCutsceneAsset.hiddenCharacters;
		}
		return Cutscene.Character.None;
	}

	// Token: 0x06000BE9 RID: 3049 RVA: 0x00055672 File Offset: 0x00053872
	public List<CutsceneObject> GetCutsceneObjects()
	{
		if (this.m_nWrapperType == CutsceneWrapper.WrapperType.CutsceneAsset)
		{
			return this.m_hCutsceneAsset.objects;
		}
		return CutsceneWrapper.l_hEmptyObjectsList;
	}

	// Token: 0x06000BEA RID: 3050 RVA: 0x0005568E File Offset: 0x0005388E
	public List<CutsceneCamera> GetCutsceneCameras()
	{
		if (this.m_nWrapperType == CutsceneWrapper.WrapperType.CutsceneAsset)
		{
			return this.m_hCutsceneAsset.cameras;
		}
		return CutsceneWrapper.l_hEmptyCamerasList;
	}

	// Token: 0x06000BEB RID: 3051 RVA: 0x000556AA File Offset: 0x000538AA
	public List<CutscenePath> GetCutscenePaths()
	{
		if (this.m_nWrapperType == CutsceneWrapper.WrapperType.CutsceneAsset)
		{
			return this.m_hCutsceneAsset.paths;
		}
		return CutsceneWrapper.l_hEmptyPathsList;
	}

	// Token: 0x06000BEC RID: 3052 RVA: 0x000556C6 File Offset: 0x000538C6
	public List<CutsceneClip> GetCutsceneClips()
	{
		if (this.m_nWrapperType == CutsceneWrapper.WrapperType.CutsceneAsset)
		{
			return this.m_hCutsceneAsset.clips;
		}
		return CutsceneWrapper.l_hEmptyClipsList;
	}

	// Token: 0x06000BED RID: 3053 RVA: 0x000556E4 File Offset: 0x000538E4
	public bool GetCutsceneObjectFromIdentifierName(string sIdentifierName, out CutsceneObject hCutsceneObject)
	{
		List<CutsceneObject> cutsceneObjects = this.GetCutsceneObjects();
		hCutsceneObject = null;
		int i = 0;
		int count = cutsceneObjects.Count;
		while (i < count)
		{
			CutsceneObject cutsceneObject = cutsceneObjects[i];
			if (cutsceneObject.identifierName == sIdentifierName)
			{
				hCutsceneObject = cutsceneObject;
				break;
			}
			i++;
		}
		return hCutsceneObject != null;
	}

	// Token: 0x06000BEE RID: 3054 RVA: 0x00055730 File Offset: 0x00053930
	public CutsceneObject GetCutsceneObjectByIndex(int nIndex)
	{
		List<CutsceneObject> cutsceneObjects = this.GetCutsceneObjects();
		if (nIndex < 0 || nIndex >= cutsceneObjects.Count)
		{
			return null;
		}
		return cutsceneObjects[nIndex];
	}

	// Token: 0x06000BEF RID: 3055 RVA: 0x0005575C File Offset: 0x0005395C
	public int IndexOfCutsceneCamera(string sIdentifierName)
	{
		List<CutsceneCamera> cutsceneCameras = this.GetCutsceneCameras();
		int i = 0;
		int count = cutsceneCameras.Count;
		while (i < count)
		{
			if (cutsceneCameras[i].identifierName == sIdentifierName)
			{
				return i;
			}
			i++;
		}
		return -1;
	}

	// Token: 0x06000BF0 RID: 3056 RVA: 0x0005579C File Offset: 0x0005399C
	public bool GetCutsceneCameraFromIdentifierName(string sIdentifierName, out CutsceneCamera hCutsceneCamera)
	{
		List<CutsceneCamera> cutsceneCameras = this.GetCutsceneCameras();
		int num = this.IndexOfCutsceneCamera(sIdentifierName);
		hCutsceneCamera = ((num >= 0) ? cutsceneCameras[num] : null);
		return hCutsceneCamera != null;
	}

	// Token: 0x06000BF1 RID: 3057 RVA: 0x000557D0 File Offset: 0x000539D0
	public int IndexOfPath(string sIdentifierName)
	{
		List<CutscenePath> cutscenePaths = this.GetCutscenePaths();
		int i = 0;
		int count = cutscenePaths.Count;
		while (i < count)
		{
			if (cutscenePaths[i].identifierName == sIdentifierName)
			{
				return i;
			}
			i++;
		}
		return -1;
	}

	// Token: 0x06000BF2 RID: 3058 RVA: 0x00055810 File Offset: 0x00053A10
	public bool GetPathFromIdentifierName(string sPathName, out CutscenePath hPath)
	{
		List<CutscenePath> cutscenePaths = this.GetCutscenePaths();
		int num = this.IndexOfPath(sPathName);
		hPath = ((num != -1) ? cutscenePaths[num] : null);
		return num != -1;
	}

	// Token: 0x06000BF3 RID: 3059 RVA: 0x00055843 File Offset: 0x00053A43
	public int GetNumClips()
	{
		return this.GetCutsceneClips().Count;
	}

	// Token: 0x06000BF4 RID: 3060 RVA: 0x00055850 File Offset: 0x00053A50
	public CutsceneClip GetClipByIndex(int nIndex)
	{
		List<CutsceneClip> cutsceneClips = this.GetCutsceneClips();
		if (nIndex < 0 || nIndex >= cutsceneClips.Count)
		{
			return null;
		}
		return cutsceneClips[nIndex];
	}

	// Token: 0x06000BF5 RID: 3061 RVA: 0x0005587C File Offset: 0x00053A7C
	public void OnRuntimeStart()
	{
		foreach (CutsceneObject cutsceneObject in this.GetCutsceneObjects())
		{
			CutsceneObject.ObjectRuntimeData runtimeData = cutsceneObject.m_runtimeData;
			if (runtimeData.m_hInstance != null)
			{
				Vector3 vector = cutsceneObject.position;
				Vector3 vector2 = cutsceneObject.rotation;
				Vector3 scale = cutsceneObject.scale;
				if ((cutsceneObject.useLoreleiTransform & CutsceneObject.SyncTransformData.Rotation) != CutsceneObject.SyncTransformData.None)
				{
					Quaternion rotation = FuzzyGameState.LoreleiState.l_hLoreleiInstance.transform.rotation;
					vector2 = this.WorldRotationToLocal(rotation).eulerAngles;
				}
				if ((cutsceneObject.useLoreleiTransform & CutsceneObject.SyncTransformData.Position) != CutsceneObject.SyncTransformData.None)
				{
					vector = FuzzyGameState.LoreleiState.l_hLoreleiInstance.transform.position;
					vector = this.WorldPositionToLocal(vector);
				}
				runtimeData.ClearRunningInstanceData();
				runtimeData.m_vResolvePositionEvents = vector;
				runtimeData.m_vResolveRotationEvents = vector2;
				runtimeData.m_vResolveScaleEvents = scale;
				runtimeData.m_hInstance.SetActive(true);
				Vector3 vector3 = this.LocalPositionToWorld(vector);
				Quaternion quaternion = this.LocalRotationToWorld(Quaternion.Euler(vector2));
				runtimeData.m_hInstance.transform.SetPositionAndRotation(vector3, quaternion);
				runtimeData.m_hInstance.transform.localScale = cutsceneObject.scale;
				Animator hAnimator = runtimeData.m_hAnimator;
				if (hAnimator != null)
				{
					if (!hAnimator.HasState(0, Animator.StringToHash(cutsceneObject.initialAnimationState)))
					{
						hAnimator.Play(runtimeData.m_nDefaultAnimatorStates[0], 0, 0f);
					}
					else
					{
						hAnimator.Play(cutsceneObject.initialAnimationState, 0, 0f);
					}
					int i = 1;
					int num = runtimeData.m_nDefaultAnimatorStates.Length;
					while (i < num)
					{
						hAnimator.Play(runtimeData.m_nDefaultAnimatorStates[i], i, 0f);
						i++;
					}
					hAnimator.Ext_ForceUpdate(Mathf.Epsilon);
				}
				CutsceneObjectScript cutsceneObjectScript;
				if (runtimeData.m_hInstance.TryGetComponent<CutsceneObjectScript>(out cutsceneObjectScript))
				{
					int j = 0;
					int count = cutsceneObjectScript.transforms.Count;
					while (j < count)
					{
						CutsceneObjectScript.TransformReference transformReference = cutsceneObjectScript.transforms[j];
						if (transformReference != null && transformReference.reference != null)
						{
							GameObject gameObject = transformReference.reference.gameObject;
							if (gameObject.activeSelf != runtimeData.m_hDefaultEnabledChildStates[j])
							{
								gameObject.SetActive(runtimeData.m_hDefaultEnabledChildStates[j]);
							}
						}
						j++;
					}
				}
				if (runtimeData.m_hInteractFlagResponder != null)
				{
					runtimeData.m_hInteractFlagResponder.OnInteractFlagsChanged(InteractHandler.Instance, true);
				}
			}
		}
		foreach (CutsceneCamera cutsceneCamera in this.GetCutsceneCameras())
		{
			cutsceneCamera.m_runtimeData.m_hCutsceneTransform = this.m_hTransform;
			cutsceneCamera.m_runtimeData.m_modifierData = default(RoomCameraModifierData);
			cutsceneCamera.m_runtimeData.m_vResolvePositionEvents = cutsceneCamera.position;
			cutsceneCamera.m_runtimeData.m_vResolveRotationEvents = cutsceneCamera.rotation;
			cutsceneCamera.Apply();
			cutsceneCamera.m_runtimeData.m_hCameraZone.UpdateLookAt(Vector3.zero, 1f);
		}
		foreach (CutsceneClip cutsceneClip in this.GetCutsceneClips())
		{
			cutsceneClip.OnRuntimeStart(this);
		}
	}

	// Token: 0x06000BF6 RID: 3062 RVA: 0x00055BF8 File Offset: 0x00053DF8
	public void OnRuntimeEnd()
	{
		foreach (CutsceneObject cutsceneObject in this.GetCutsceneObjects())
		{
			GameObject hInstance = cutsceneObject.m_runtimeData.m_hInstance;
			Animator hAnimator = cutsceneObject.m_runtimeData.m_hAnimator;
			if (hAnimator != null)
			{
				if (!hAnimator.isInitialized && hInstance != null)
				{
					hInstance.SetActive(true);
				}
				hAnimator.WriteDefaultValues();
			}
			if (hInstance != null)
			{
				hInstance.SetActive(false);
			}
		}
	}

	// Token: 0x06000BF7 RID: 3063 RVA: 0x00055C94 File Offset: 0x00053E94
	public bool GetCameraModifications(string sCameraName, int nClip, float fTime, ref CutsceneWrapper.CameraModifications cameraModification)
	{
		CutsceneCamera cutsceneCamera;
		if (this.GetCutsceneCameraFromIdentifierName(sCameraName, out cutsceneCamera))
		{
			cameraModification.m_fFov = cutsceneCamera.fov;
			cameraModification.m_vLookAtRotationOffset = cutsceneCamera.lookAtRotationOffset;
			cameraModification.m_hRenderSettings = cutsceneCamera.renderSettings;
			List<CutsceneClip> cutsceneClips = this.GetCutsceneClips();
			int i = 0;
			int num = Mathf.Min(cutsceneClips.Count, nClip + 1);
			while (i < num)
			{
				CutsceneWrapper.l_hTempEventsList.Clear();
				CutsceneWrapper.l_hTempEventsList.AddRange(cutsceneClips[i].events);
				CutsceneWrapper.l_hTempEventsList.Sort(CutsceneClip.GetEventComparer());
				int j = 0;
				int count = CutsceneWrapper.l_hTempEventsList.Count;
				while (j < count)
				{
					CutsceneEvent cutsceneEvent = CutsceneWrapper.l_hTempEventsList[j];
					if (i == nClip && cutsceneEvent.GetStartTime() > fTime)
					{
						break;
					}
					CutsceneEventType type = cutsceneEvent.type;
					switch (type)
					{
					case CutsceneEventType.CameraFov:
						if (cutsceneEvent.objectName == sCameraName)
						{
							Vector3 vRuntimeVectorParam = cutsceneEvent.m_vRuntimeVectorParam;
							if (i == nClip)
							{
								if (cutsceneEvent.booleanParam)
								{
									cameraModification.m_fFov = Mathf.Lerp(cameraModification.m_fFov, vRuntimeVectorParam.y, cutsceneEvent.GetMainInterpolationValue(fTime));
								}
								else
								{
									cameraModification.m_fFov = Mathf.Lerp(vRuntimeVectorParam.x, vRuntimeVectorParam.y, cutsceneEvent.GetMainInterpolationValue(fTime));
								}
							}
							else
							{
								cameraModification.m_fFov = vRuntimeVectorParam.y;
							}
						}
						break;
					case CutsceneEventType.CameraLookAtRotationOffset:
						if (cutsceneEvent.objectName == sCameraName)
						{
							Vector3 vRuntimeVectorParam2 = cutsceneEvent.m_vRuntimeVectorParam;
							Vector3 vRuntimeVectorParam3 = cutsceneEvent.m_vRuntimeVectorParam2;
							if (i == nClip)
							{
								if (cutsceneEvent.booleanParam)
								{
									cameraModification.m_vLookAtRotationOffset = Vector3.Lerp(cameraModification.m_vLookAtRotationOffset, vRuntimeVectorParam3, cutsceneEvent.GetMainInterpolationValue(fTime));
								}
								else
								{
									cameraModification.m_vLookAtRotationOffset = Vector3.Lerp(vRuntimeVectorParam2, vRuntimeVectorParam3, cutsceneEvent.GetMainInterpolationValue(fTime));
								}
							}
							else
							{
								cameraModification.m_vLookAtRotationOffset = vRuntimeVectorParam3;
							}
						}
						break;
					case CutsceneEventType.CameraTransform:
						if (cutsceneEvent.objectName == sCameraName)
						{
							int nRuntimeInt = cutsceneEvent.m_nRuntimeInt;
							CutsceneEvent.CameraTransformEventValues cameraTransformEventValues = cutsceneEvent.GetCameraTransformEventValues(nRuntimeInt);
							if (i == nClip)
							{
								float mainInterpolationValue = cutsceneEvent.GetMainInterpolationValue(fTime);
								Vector3 vector = cameraTransformEventValues.startLookAtRotationOffet;
								float num2 = cameraTransformEventValues.startFOV;
								if (cutsceneEvent.booleanParam)
								{
									vector = cameraModification.m_vLookAtRotationOffset;
									num2 = cameraModification.m_fFov;
								}
								cameraModification.m_fFov = Mathf.Lerp(num2, cameraTransformEventValues.targetFOV, mainInterpolationValue);
								cameraModification.m_vLookAtRotationOffset = Vector3.Lerp(vector, cameraTransformEventValues.targetLookAtRotationOffet, mainInterpolationValue);
							}
							else
							{
								cameraModification.m_fFov = cameraTransformEventValues.targetFOV;
								cameraModification.m_vLookAtRotationOffset = cameraTransformEventValues.targetLookAtRotationOffet;
							}
						}
						break;
					default:
						if (type == CutsceneEventType.CameraRenderSetting)
						{
							FogSettings fogSettings;
							if (i == nClip && fTime < cutsceneEvent.GetEndTime() && cutsceneEvent.objectName == sCameraName && cutsceneEvent.TryGetReferenceAs<FogSettings>(out fogSettings))
							{
								cameraModification.m_hRenderSettings = fogSettings;
							}
						}
						break;
					}
					j++;
				}
				i++;
			}
			CutsceneWrapper.l_hTempEventsList.Clear();
			return true;
		}
		return false;
	}

	// Token: 0x06000BF8 RID: 3064 RVA: 0x00055F90 File Offset: 0x00054190
	public bool GetAlternateLightOverride(int nClip, float fTime, out Vector3 vEventOverride)
	{
		if (this.m_hCutsceneAsset.overrideAlternateLight)
		{
			vEventOverride = this.m_hCutsceneAsset.alternateLightRotation;
		}
		else
		{
			vEventOverride = Vector3.zero;
		}
		bool flag = false;
		List<CutsceneClip> cutsceneClips = this.GetCutsceneClips();
		int i = 0;
		int num = Mathf.Min(cutsceneClips.Count, nClip + 1);
		while (i < num)
		{
			CutsceneWrapper.l_hTempEventsList.Clear();
			CutsceneWrapper.l_hTempEventsList.AddRange(cutsceneClips[i].events);
			CutsceneWrapper.l_hTempEventsList.Sort(CutsceneClip.GetEventComparer());
			int j = 0;
			int count = CutsceneWrapper.l_hTempEventsList.Count;
			while (j < count)
			{
				CutsceneEvent cutsceneEvent = CutsceneWrapper.l_hTempEventsList[j];
				if (i == nClip && cutsceneEvent.GetStartTime() > fTime)
				{
					break;
				}
				if (cutsceneEvent.type == CutsceneEventType.AlternateLightOverride)
				{
					if (i == nClip)
					{
						float mainInterpolationValue = cutsceneEvent.GetMainInterpolationValue(fTime);
						if (cutsceneEvent.booleanParam)
						{
							vEventOverride = Vector3.Lerp(vEventOverride, cutsceneEvent.vectorParam2, mainInterpolationValue);
						}
						else
						{
							vEventOverride = Vector3.Lerp(cutsceneEvent.vectorParam, cutsceneEvent.vectorParam2, mainInterpolationValue);
						}
					}
					else
					{
						vEventOverride = cutsceneEvent.vectorParam2;
					}
					flag = true;
				}
				j++;
			}
			i++;
		}
		CutsceneWrapper.l_hTempEventsList.Clear();
		return flag;
	}

	// Token: 0x04000CE9 RID: 3305
	private static List<CutsceneEvent> l_hTempEventsList = new List<CutsceneEvent>(64);

	// Token: 0x04000CEA RID: 3306
	public Transform m_hTransform;

	// Token: 0x04000CEB RID: 3307
	private CutsceneAsset m_hCutsceneAsset;

	// Token: 0x04000CEC RID: 3308
	private int m_nCameraVariation = -1;

	// Token: 0x04000CED RID: 3309
	private CutsceneWrapper.WrapperType m_nWrapperType;

	// Token: 0x04000CEE RID: 3310
	private List<Renderer> m_hEmissiveApplied = new List<Renderer>(32);

	// Token: 0x04000CEF RID: 3311
	private List<Renderer> m_hAlphaScalerApplied = new List<Renderer>(32);

	// Token: 0x04000CF0 RID: 3312
	private List<Renderer> m_hColorMultiplyApplied = new List<Renderer>(32);

	// Token: 0x04000CF1 RID: 3313
	private static List<CutsceneObject> l_hEmptyObjectsList = new List<CutsceneObject>();

	// Token: 0x04000CF2 RID: 3314
	private static List<CutsceneCamera> l_hEmptyCamerasList = new List<CutsceneCamera>();

	// Token: 0x04000CF3 RID: 3315
	private static List<CutscenePath> l_hEmptyPathsList = new List<CutscenePath>();

	// Token: 0x04000CF4 RID: 3316
	private static List<CutsceneClip> l_hEmptyClipsList = new List<CutsceneClip>();

	// Token: 0x0200031D RID: 797
	private enum WrapperType
	{
		// Token: 0x0400258D RID: 9613
		Invalid,
		// Token: 0x0400258E RID: 9614
		CutsceneAsset
	}

	// Token: 0x0200031E RID: 798
	public struct CameraModifications
	{
		// Token: 0x0400258F RID: 9615
		public float m_fFov;

		// Token: 0x04002590 RID: 9616
		public Vector3 m_vLookAtRotationOffset;

		// Token: 0x04002591 RID: 9617
		public FogSettings m_hRenderSettings;
	}
}
