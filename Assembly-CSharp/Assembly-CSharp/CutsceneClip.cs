using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000EA RID: 234
[Serializable]
public class CutsceneClip
{
	// Token: 0x06000B4C RID: 2892 RVA: 0x00050EE8 File Offset: 0x0004F0E8
	private static int CutsceneEventSorter(CutsceneEvent a, CutsceneEvent b)
	{
		int num = a.frame - b.frame;
		if (num == 0 && a.type != b.type)
		{
			if (a.type == CutsceneEventType.ActivateObject || a.type == CutsceneEventType.ActivateObjectChild)
			{
				return -1;
			}
			if (b.type == CutsceneEventType.ActivateObject || b.type == CutsceneEventType.ActivateObjectChild)
			{
				return 1;
			}
			if (a.type == CutsceneEventType.DeactivateObject || a.type == CutsceneEventType.DeactivateObject)
			{
				return 1;
			}
			if (b.type == CutsceneEventType.DeactivateObject || b.type == CutsceneEventType.DeactivateObject)
			{
				return -1;
			}
			if (a.type == CutsceneEventType.PlayAudio)
			{
				return 1;
			}
			if (b.type == CutsceneEventType.PlayAudio)
			{
				return -1;
			}
		}
		return num;
	}

	// Token: 0x06000B4D RID: 2893 RVA: 0x00050F7D File Offset: 0x0004F17D
	public static Comparison<CutsceneEvent> GetEventComparer()
	{
		return CutsceneClip.l_hEventComparer;
	}

	// Token: 0x06000B4E RID: 2894 RVA: 0x00050F84 File Offset: 0x0004F184
	public void GetCutsceneEventsByType(List<CutsceneEvent> hCutsceneEvents, CutsceneEventType nType)
	{
		int i = 0;
		int count = this.events.Count;
		while (i < count)
		{
			if (this.events[i].type == nType)
			{
				hCutsceneEvents.Add(this.events[i]);
			}
			i++;
		}
	}

	// Token: 0x06000B4F RID: 2895 RVA: 0x00050FCF File Offset: 0x0004F1CF
	public CutsceneEvent GetEventByIndex(int nIndex)
	{
		if (nIndex < 0 || nIndex >= this.events.Count)
		{
			return null;
		}
		return this.events[nIndex];
	}

	// Token: 0x06000B50 RID: 2896 RVA: 0x00050FF4 File Offset: 0x0004F1F4
	public bool FindActiveEventForFrame(int nFrame, CutsceneEventType nEventType, out CutsceneEvent hEventOut)
	{
		int num = -1;
		CutsceneEvent cutsceneEvent = null;
		int i = 0;
		int count = this.events.Count;
		while (i < count)
		{
			CutsceneEvent cutsceneEvent2 = this.events[i];
			if (cutsceneEvent2.type == nEventType && nFrame >= cutsceneEvent2.frame && nFrame <= cutsceneEvent2.frame + cutsceneEvent2.lengthInFrames && cutsceneEvent2.frame > num)
			{
				num = cutsceneEvent2.frame;
				cutsceneEvent = cutsceneEvent2;
			}
			i++;
		}
		hEventOut = cutsceneEvent;
		return num != -1;
	}

	// Token: 0x06000B51 RID: 2897 RVA: 0x00051070 File Offset: 0x0004F270
	public bool FindActiveCameraForFrame(int nFrame, bool bMiniView, out CutsceneEvent hEventOut)
	{
		int num = -1;
		CutsceneEvent cutsceneEvent = null;
		int i = 0;
		int count = this.events.Count;
		while (i < count)
		{
			CutsceneEvent cutsceneEvent2 = this.events[i];
			if (nFrame >= cutsceneEvent2.frame && nFrame <= cutsceneEvent2.frame + cutsceneEvent2.lengthInFrames && cutsceneEvent2.frame > num && (cutsceneEvent2.type == CutsceneEventType.Camera || cutsceneEvent2.type == CutsceneEventType.Dialog || cutsceneEvent2.type == CutsceneEventType.CameraTransform))
			{
				if (cutsceneEvent2.type == CutsceneEventType.CameraTransform)
				{
					CutsceneEvent.CameraTransformActiveMode transformActiveMode = cutsceneEvent2.GetTransformActiveMode();
					if (transformActiveMode == CutsceneEvent.CameraTransformActiveMode.None)
					{
						goto IL_010F;
					}
					if (transformActiveMode == CutsceneEvent.CameraTransformActiveMode.MiniViewCamera != bMiniView)
					{
						goto IL_010F;
					}
				}
				else if (cutsceneEvent2.type != CutsceneEventType.Dialog && bMiniView != cutsceneEvent2.booleanParam)
				{
					goto IL_010F;
				}
				if (cutsceneEvent2.type == CutsceneEventType.Dialog)
				{
					if (bMiniView)
					{
						if (cutsceneEvent2.object2Name == "Not Set")
						{
							goto IL_010F;
						}
						if (string.IsNullOrEmpty(cutsceneEvent2.object2Name))
						{
							goto IL_010F;
						}
					}
					else if (cutsceneEvent2.objectName == "Not Set" || string.IsNullOrEmpty(cutsceneEvent2.objectName))
					{
						goto IL_010F;
					}
				}
				num = cutsceneEvent2.frame;
				cutsceneEvent = cutsceneEvent2;
			}
			IL_010F:
			i++;
		}
		hEventOut = cutsceneEvent;
		return num != -1;
	}

	// Token: 0x06000B52 RID: 2898 RVA: 0x000511A4 File Offset: 0x0004F3A4
	public void OnRuntimeStart(CutsceneWrapper hCutsceneWrapper)
	{
		CutsceneClip.l_hTempEventsList.Clear();
		CutsceneClip.l_hTempEventsList.AddRange(this.events);
		CutsceneClip.l_hTempEventsList.Sort(CutsceneClip.l_hEventComparer);
		int i = 0;
		int count = CutsceneClip.l_hTempEventsList.Count;
		while (i < count)
		{
			CutsceneEvent cutsceneEvent = CutsceneClip.l_hTempEventsList[i];
			CutsceneEventType type = cutsceneEvent.type;
			if (type - CutsceneEventType.Translate <= 1)
			{
				goto IL_0072;
			}
			switch (type)
			{
			case CutsceneEventType.CameraFov:
				cutsceneEvent.m_vRuntimeVectorParam.x = cutsceneEvent.vectorParam.x + cutsceneEvent.GetAdditiveRandomValues(true).x;
				cutsceneEvent.m_vRuntimeVectorParam.y = cutsceneEvent.vectorParam.y + cutsceneEvent.GetAdditiveRandomValues(false).x;
				break;
			case CutsceneEventType.CameraLookAtRotationOffset:
				cutsceneEvent.m_vRuntimeVectorParam = cutsceneEvent.vectorParam + cutsceneEvent.GetAdditiveRandomValues(true);
				cutsceneEvent.m_vRuntimeVectorParam2 = cutsceneEvent.vectorParam2 + cutsceneEvent.GetAdditiveRandomValues(false);
				break;
			case CutsceneEventType.CameraTransform:
			{
				int cameraTransformEventValuesCount = cutsceneEvent.GetCameraTransformEventValuesCount();
				if (hCutsceneWrapper.GetCameraVariation() < 0)
				{
					if (cameraTransformEventValuesCount < 2)
					{
						cutsceneEvent.m_nRuntimeInt = 0;
					}
					else
					{
						int num = global::UnityEngine.Random.Range(1, cameraTransformEventValuesCount);
						cutsceneEvent.m_nRuntimeInt = (Mathf.Max(cutsceneEvent.m_nRuntimeInt, 0) + num) % cameraTransformEventValuesCount;
					}
				}
				else
				{
					cutsceneEvent.m_nRuntimeInt = Mathf.Clamp(hCutsceneWrapper.GetCameraVariation(), 0, cameraTransformEventValuesCount - 1);
				}
				CutsceneCamera cutsceneCamera;
				if (hCutsceneWrapper.GetCutsceneCameraFromIdentifierName(cutsceneEvent.objectName, out cutsceneCamera))
				{
					CutsceneEvent.CameraTransformEventValues cameraTransformEventValues = cutsceneEvent.GetCameraTransformEventValues(cutsceneEvent.m_nRuntimeInt);
					cutsceneEvent.m_vRuntimeVectorValues[0] = cameraTransformEventValues.startPosition;
					if (cutsceneEvent.booleanParam)
					{
						cutsceneEvent.m_vRuntimeVectorValues[0] = cutsceneCamera.m_runtimeData.m_vResolvePositionEvents;
					}
					cutsceneEvent.m_vRuntimeVectorValues[1] = cameraTransformEventValues.targetPosition;
					cutsceneEvent.m_vRuntimeVectorValues[2] = cameraTransformEventValues.startRotation;
					if (cutsceneEvent.booleanParam)
					{
						cutsceneEvent.m_vRuntimeVectorValues[2] = cutsceneCamera.m_runtimeData.m_vResolveRotationEvents;
					}
					cutsceneEvent.m_vRuntimeVectorValues[3] = cameraTransformEventValues.targetRotation;
					cutsceneCamera.m_runtimeData.m_vResolvePositionEvents = cutsceneEvent.m_vRuntimeVectorValues[1];
					cutsceneCamera.m_runtimeData.m_vResolveRotationEvents = cutsceneEvent.m_vRuntimeVectorValues[3];
				}
				break;
			}
			default:
				if (type == CutsceneEventType.Scale)
				{
					goto IL_0072;
				}
				break;
			}
			IL_02CF:
			i++;
			continue;
			IL_0072:
			cutsceneEvent.m_vRuntimeVectorParam = cutsceneEvent.vectorParam + cutsceneEvent.GetAdditiveRandomValues(true);
			if (cutsceneEvent.HasFlag(CutsceneEvent.Flags.HasCameraTarget))
			{
				CutsceneCamera cutsceneCamera2;
				if (hCutsceneWrapper.GetCutsceneCameraFromIdentifierName(cutsceneEvent.objectName, out cutsceneCamera2))
				{
					CutsceneClip.ResolveEventTransform(cutsceneEvent, hCutsceneWrapper, ref cutsceneCamera2.m_runtimeData.m_vResolvePositionEvents, ref cutsceneCamera2.m_runtimeData.m_vResolveRotationEvents, ref cutsceneCamera2.m_runtimeData.m_vResolveScaleEvents);
					goto IL_02CF;
				}
				goto IL_02CF;
			}
			else
			{
				CutsceneObject cutsceneObject;
				if (hCutsceneWrapper.GetCutsceneObjectFromIdentifierName(cutsceneEvent.objectName, out cutsceneObject))
				{
					CutsceneClip.ResolveEventTransform(cutsceneEvent, hCutsceneWrapper, ref cutsceneObject.m_runtimeData.m_vResolvePositionEvents, ref cutsceneObject.m_runtimeData.m_vResolveRotationEvents, ref cutsceneObject.m_runtimeData.m_vResolveScaleEvents);
					goto IL_02CF;
				}
				goto IL_02CF;
			}
		}
		CutsceneClip.l_hTempEventsList.Clear();
	}

	// Token: 0x06000B53 RID: 2899 RVA: 0x00051498 File Offset: 0x0004F698
	private static void ResolveEventTransform(CutsceneEvent hEvent, CutsceneWrapper hCutsceneWrapper, ref Vector3 vResolvePositionEvents, ref Vector3 vResolveRotationEvents, ref Vector3 vResolveScaleEvents)
	{
		if (hEvent.type == CutsceneEventType.Translate)
		{
			CutscenePath cutscenePath = null;
			if (hEvent.HasFlag(CutsceneEvent.Flags.UsePathMovement) && !hCutsceneWrapper.GetPathFromIdentifierName(hEvent.object2Name, out cutscenePath))
			{
				cutscenePath = null;
			}
			if (hEvent.booleanParam)
			{
				hEvent.m_vRuntimeVectorParam = vResolvePositionEvents;
			}
			hEvent.m_vRuntimeVectorParam2 = hEvent.vectorParam2 + hEvent.GetAdditiveRandomValues(false);
			if (cutscenePath != null)
			{
				hEvent.m_vRuntimeVectorParam2 = cutscenePath.GetPathEndPosition(hEvent.intParam);
			}
			vResolvePositionEvents = hEvent.m_vRuntimeVectorParam2;
			hEvent.m_vRuntimeVectorParamSecondary = vResolveRotationEvents;
			if (hEvent.HasFlag(CutsceneEvent.Flags.AlignRotationToMovement))
			{
				Vector3 vector = hEvent.vectorParam2 - hEvent.m_vRuntimeVectorParam;
				if (hEvent.HasFlag(CutsceneEvent.Flags.UseCurveMovement))
				{
					vector = SGHelpers.Curves.CubicHermitNormalizedTangent(hEvent.m_vRuntimeVectorParam, hEvent.GetTranslateStartTangentOut(), hEvent.m_vRuntimeVectorParam2, hEvent.GetTranslateTargetTangentOut(), 1f);
				}
				else if (cutscenePath != null)
				{
					vector = cutscenePath.GetPathEndDirection(hEvent.intParam);
				}
				vector.y = 0f;
				vResolveRotationEvents = Quaternion.LookRotation(vector.normalized, Vector3.up).eulerAngles;
				return;
			}
		}
		else
		{
			if (hEvent.type == CutsceneEventType.Rotate)
			{
				if (hEvent.booleanParam)
				{
					hEvent.m_vRuntimeVectorParam = vResolveRotationEvents;
				}
				vResolveRotationEvents = (hEvent.m_vRuntimeVectorParam2 = hEvent.vectorParam2 + hEvent.GetAdditiveRandomValues(false));
				return;
			}
			if (hEvent.type == CutsceneEventType.Scale)
			{
				if (hEvent.booleanParam)
				{
					hEvent.m_vRuntimeVectorParam = vResolveScaleEvents;
				}
				vResolveScaleEvents = (hEvent.m_vRuntimeVectorParam2 = hEvent.vectorParam2 + hEvent.GetAdditiveRandomValues(false));
			}
		}
	}

	// Token: 0x06000B54 RID: 2900 RVA: 0x00051634 File Offset: 0x0004F834
	public void PatchVersion(int nCutsceneVersion)
	{
		if (string.IsNullOrEmpty(this.uniqueID))
		{
			this.uniqueID = SGHelpers.GenerateShortGUIDString();
		}
		int num = this.lengthInFrames;
		foreach (CutsceneEvent cutsceneEvent in this.events)
		{
			num = Mathf.Max(num, cutsceneEvent.GetEndFrame());
			if (cutsceneEvent.type == CutsceneEventType.Translate && cutsceneEvent.HasFlag(CutsceneEvent.Flags.UseTranslateSpeed))
			{
				cutsceneEvent.floatParam = Mathf.Max(0.1f, cutsceneEvent.floatParam);
			}
			if (nCutsceneVersion < 1 && cutsceneEvent.type == CutsceneEventType.PlayAnimation)
			{
				cutsceneEvent.easeIn = (short)cutsceneEvent.intParam;
			}
			if (nCutsceneVersion < 3 && cutsceneEvent.type == CutsceneEventType.PlayAnimation)
			{
				cutsceneEvent.intParam = 0;
			}
		}
		this.lengthInFrames = num;
	}

	// Token: 0x04000C6B RID: 3179
	private static Comparison<CutsceneEvent> l_hEventComparer = new Comparison<CutsceneEvent>(CutsceneClip.CutsceneEventSorter);

	// Token: 0x04000C6C RID: 3180
	public string description;

	// Token: 0x04000C6D RID: 3181
	[SGReadOnly]
	public string uniqueID;

	// Token: 0x04000C6E RID: 3182
	public int lengthInFrames = 120;

	// Token: 0x04000C6F RID: 3183
	public List<CutsceneEvent> events = new List<CutsceneEvent>();

	// Token: 0x04000C70 RID: 3184
	private static List<CutsceneEvent> l_hTempEventsList = new List<CutsceneEvent>(128);
}
