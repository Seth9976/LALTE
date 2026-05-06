using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000EF RID: 239
[Serializable]
public class CutsceneObject
{
	// Token: 0x06000BB3 RID: 2995 RVA: 0x00054858 File Offset: 0x00052A58
	public void GetVisualModeRenderers(List<Renderer> hRenderers)
	{
		CutsceneObjectScript cutsceneObjectScript;
		if (this.m_runtimeData.m_hInstance != null && this.m_runtimeData.m_hInstance.TryGetComponent<CutsceneObjectScript>(out cutsceneObjectScript))
		{
			cutsceneObjectScript.GetVisualModeRenderers(this.visualMode, hRenderers);
			if (this.visualMode != this.visualModeMiniView)
			{
				cutsceneObjectScript.GetVisualModeRenderers(this.visualModeMiniView, hRenderers);
			}
		}
	}

	// Token: 0x06000BB4 RID: 2996 RVA: 0x000548B4 File Offset: 0x00052AB4
	public void VisibleUpdate(float fCutsceneTime, float fDeltaTime, Vector3 vLoreleiRoomPosition)
	{
		foreach (RoomObjectBase roomObjectBase in this.m_runtimeData.m_hRoomObjectsVisibleUpdate)
		{
			if (roomObjectBase.UsesVisibleFeature(RoomObjectBase.VisibleFeature.Update))
			{
				roomObjectBase.VisibleUpdate(fDeltaTime, vLoreleiRoomPosition);
			}
		}
		foreach (MoveOnBeat moveOnBeat in this.m_runtimeData.m_hMoveOnBeats)
		{
			moveOnBeat.ApplyTransform(fCutsceneTime);
		}
	}

	// Token: 0x06000BB5 RID: 2997 RVA: 0x0005495C File Offset: 0x00052B5C
	public void ApplyRenderParams()
	{
		if (this.m_runtimeData.m_hEarRingTransform != null)
		{
			this.m_runtimeData.m_hEarRingTransform.rotation = Quaternion.FromToRotation(this.m_runtimeData.m_hEarRingTransform.rotation * Vector3.up, Vector3.up) * this.m_runtimeData.m_hEarRingTransform.rotation;
		}
		foreach (RoomObjectBase roomObjectBase in this.m_runtimeData.m_hRoomObjectsRenderParams)
		{
			if (roomObjectBase.UsesVisibleFeature(RoomObjectBase.VisibleFeature.RenderParam))
			{
				roomObjectBase.ApplyRenderParams();
			}
		}
	}

	// Token: 0x04000CC8 RID: 3272
	public string name;

	// Token: 0x04000CC9 RID: 3273
	public string identifierName;

	// Token: 0x04000CCA RID: 3274
	public string initialAnimationState;

	// Token: 0x04000CCB RID: 3275
	public GameObject prefab;

	// Token: 0x04000CCC RID: 3276
	public Vector3 position;

	// Token: 0x04000CCD RID: 3277
	public Vector3 rotation;

	// Token: 0x04000CCE RID: 3278
	public Vector3 scale = Vector3.one;

	// Token: 0x04000CCF RID: 3279
	public CharacterVisualMode.Mode visualMode;

	// Token: 0x04000CD0 RID: 3280
	public CharacterVisualMode.Mode visualModeMiniView;

	// Token: 0x04000CD1 RID: 3281
	public CutsceneObject.SyncTransformData useLoreleiTransform;

	// Token: 0x04000CD2 RID: 3282
	public static CutsceneObject.ObjectRuntimeData l_hEmpty = new CutsceneObject.ObjectRuntimeData();

	// Token: 0x04000CD3 RID: 3283
	[NonSerialized]
	public CutsceneObject.ObjectRuntimeData m_runtimeData = CutsceneObject.l_hEmpty;

	// Token: 0x02000314 RID: 788
	public enum SyncTransformData
	{
		// Token: 0x0400255F RID: 9567
		None,
		// Token: 0x04002560 RID: 9568
		Position,
		// Token: 0x04002561 RID: 9569
		Rotation
	}

	// Token: 0x02000315 RID: 789
	public class ObjectRuntimeData
	{
		// Token: 0x06001D6D RID: 7533 RVA: 0x000EB958 File Offset: 0x000E9B58
		public void ClearRunningInstanceData()
		{
			this.m_vResolvePositionEvents = Vector3.zero;
			this.m_vResolveRotationEvents = Vector3.zero;
			this.m_vResolveScaleEvents = Vector3.one;
			this.m_hParentEvent = null;
			this.m_hLaserEyesModifier.ClearPropertyBlocks();
			foreach (MoveOnBeat moveOnBeat in this.m_hMoveOnBeats)
			{
				moveOnBeat.ApplyTransform(0f);
			}
			CutsceneObjectScript cutsceneObjectScript;
			if (this.m_hInstance.TryGetComponent<CutsceneObjectScript>(out cutsceneObjectScript))
			{
				cutsceneObjectScript.ResetRenderers();
			}
		}

		// Token: 0x06001D6E RID: 7534 RVA: 0x000EB9F8 File Offset: 0x000E9BF8
		public ObjectRuntimeData()
		{
			this.m_hDefaultEnabledChildStates = new bool[0];
		}

		// Token: 0x06001D6F RID: 7535 RVA: 0x000EBA5C File Offset: 0x000E9C5C
		public ObjectRuntimeData(Transform hParent, GameObject hPrefab)
		{
			this.m_hInstance = global::UnityEngine.Object.Instantiate<GameObject>(hPrefab);
			this.m_hAnimator = this.m_hInstance.GetComponentInChildren<Animator>(true);
			this.m_hNPCAnimHandler = this.m_hInstance.GetComponentInChildren<NPCAnimHandler>(true);
			this.m_hLoreleiAnimHandler = this.m_hInstance.GetComponentInChildren<LoreleiAnimHandler>(true);
			this.m_hSilhouette = this.m_hInstance.GetComponentInChildren<SGSilhouetteRendererWithRoomSupport>(true);
			this.m_hInstance.GetComponentsInChildren<MoveOnBeat>(true, this.m_hMoveOnBeats);
			foreach (MoveOnBeat moveOnBeat in this.m_hMoveOnBeats)
			{
				moveOnBeat.Init();
			}
			this.m_hInstance.GetComponentsInChildren<CameraFacing>(true, this.m_hCameraFacing);
			foreach (CameraFacing cameraFacing in this.m_hCameraFacing)
			{
				cameraFacing.Init();
			}
			if (this.m_hLoreleiAnimHandler != null)
			{
				GameObject gameObject = SGFW.GameUtils.GameObjectHelpers.FindChildInGameObject(this.m_hInstance, "EarRing", true);
				if (gameObject != null)
				{
					this.m_hEarRingTransform = gameObject.transform;
				}
				GameObject gameObject2 = SGFW.GameUtils.GameObjectHelpers.FindChildInGameObject(this.m_hInstance, "rayorigin", true);
				if (gameObject2 != null)
				{
					this.m_hLaserEyesRayOrigin = gameObject2.transform;
				}
			}
			this.m_hInstance.GetComponentsInChildren<Renderer>(true, SGHelpers.SharedLists.l_hRendererList);
			this.m_hLaserEyesModifier.AddRenderersWithMaterialToList(SGHelpers.SharedLists.l_hRendererList, CutsceneEvent.GetLoreleiEmissiveMaterial());
			SGHelpers.SharedLists.l_hRendererList.Clear();
			if (this.m_hAnimator != null)
			{
				this.m_hAnimator.Ext_SetKeepAnimatorStateOnDisable(true);
				this.m_hAnimator.Ext_ForceUpdate(Mathf.Epsilon);
				this.m_nDefaultAnimatorStates = new int[this.m_hAnimator.layerCount];
				int i = 0;
				int num = this.m_nDefaultAnimatorStates.Length;
				while (i < num)
				{
					this.m_nDefaultAnimatorStates[i] = this.m_hAnimator.GetCurrentAnimatorStateInfo(i).fullPathHash;
					i++;
				}
			}
			if (this.m_hSilhouette != null)
			{
				this.m_hSilhouette.enabled = false;
			}
			this.m_hInstance.GetComponentsInChildren<RoomObjectBase>(true, this.m_hRoomObjects);
			foreach (RoomObjectBase roomObjectBase in this.m_hRoomObjects)
			{
				roomObjectBase.Init();
				if (roomObjectBase.UsesVisibleFeature(RoomObjectBase.VisibleFeature.Update))
				{
					this.m_hRoomObjectsVisibleUpdate.Add(roomObjectBase);
				}
				if (roomObjectBase.UsesVisibleFeature(RoomObjectBase.VisibleFeature.RenderParam))
				{
					this.m_hRoomObjectsRenderParams.Add(roomObjectBase);
				}
			}
			this.m_hInstance.SetActive(false);
			this.m_hInstance.transform.SetParent(hParent, false);
			CutsceneObjectScript cutsceneObjectScript;
			if (this.m_hInstance.TryGetComponent<CutsceneObjectScript>(out cutsceneObjectScript))
			{
				this.m_hDefaultEnabledChildStates = new bool[cutsceneObjectScript.transforms.Count];
				int j = 0;
				int num2 = this.m_hDefaultEnabledChildStates.Length;
				while (j < num2)
				{
					CutsceneObjectScript.TransformReference transformReference = cutsceneObjectScript.transforms[j];
					if (transformReference != null && transformReference.reference != null)
					{
						this.m_hDefaultEnabledChildStates[j] = transformReference.reference.gameObject.activeSelf;
					}
					j++;
				}
			}
			this.m_hInstance.GetComponentsInChildren<InteractFlagResponder>(true, CutsceneObject.ObjectRuntimeData.l_hInteractFlagResponders);
			this.m_hInstance.GetComponentsInChildren<NodeInteractFlagResponder>(true, CutsceneObject.ObjectRuntimeData.l_hNodeInteractFlagResponders);
			if (CutsceneObject.ObjectRuntimeData.l_hNodeInteractFlagResponders.Count > 0 || CutsceneObject.ObjectRuntimeData.l_hInteractFlagResponders.Count > 0)
			{
				if (CutsceneObject.ObjectRuntimeData.l_hNodeInteractFlagResponders.Count == 0 && CutsceneObject.ObjectRuntimeData.l_hInteractFlagResponders.Count == 1)
				{
					this.m_hInteractFlagResponder = CutsceneObject.ObjectRuntimeData.l_hInteractFlagResponders[0];
				}
				else
				{
					this.m_hInteractFlagResponder = this.m_hInstance.AddComponent<InteractFlagResponder>();
					int k = 0;
					int count = CutsceneObject.ObjectRuntimeData.l_hNodeInteractFlagResponders.Count;
					while (k < count)
					{
						NodeInteractFlagResponder nodeInteractFlagResponder = CutsceneObject.ObjectRuntimeData.l_hNodeInteractFlagResponders[k];
						InteractFlagResponder.FlagAction flagAction = this.m_hInteractFlagResponder.Runtime_GetOrAddFlagAction(nodeInteractFlagResponder.flag);
						if (nodeInteractFlagResponder.mode == NodeInteractFlagResponder.ReponderMode.Activated)
						{
							flagAction.activateGameObjects.Add(nodeInteractFlagResponder.gameObject);
						}
						else
						{
							flagAction.deactivateGameObjects.Add(nodeInteractFlagResponder.gameObject);
						}
						global::UnityEngine.Object.DestroyImmediate(nodeInteractFlagResponder);
						k++;
					}
					int l = 0;
					int count2 = CutsceneObject.ObjectRuntimeData.l_hInteractFlagResponders.Count;
					while (l < count2)
					{
						InteractFlagResponder interactFlagResponder = CutsceneObject.ObjectRuntimeData.l_hInteractFlagResponders[l];
						int m = 0;
						int count3 = interactFlagResponder.flagActions.Count;
						while (m < count3)
						{
							InteractFlagResponder.FlagAction flagAction2 = interactFlagResponder.flagActions[m];
							InteractFlagResponder.FlagAction flagAction3 = this.m_hInteractFlagResponder.Runtime_GetOrAddFlagAction(flagAction2.flag);
							flagAction3.activateGameObjects.AddRange(flagAction2.activateGameObjects);
							flagAction3.deactivateGameObjects.AddRange(flagAction2.deactivateGameObjects);
							m++;
						}
						global::UnityEngine.Object.DestroyImmediate(interactFlagResponder);
						l++;
					}
				}
			}
			CutsceneObject.ObjectRuntimeData.l_hInteractFlagResponders.Clear();
			CutsceneObject.ObjectRuntimeData.l_hNodeInteractFlagResponders.Clear();
		}

		// Token: 0x06001D70 RID: 7536 RVA: 0x000EBF90 File Offset: 0x000EA190
		public bool GetTransformReference(string sName, out Transform hTransformReference)
		{
			hTransformReference = null;
			CutsceneObjectScript cutsceneObjectScript;
			return !(this.m_hInstance == null) && this.m_hInstance.TryGetComponent<CutsceneObjectScript>(out cutsceneObjectScript) && cutsceneObjectScript.FindTransformByName(sName, out hTransformReference);
		}

		// Token: 0x06001D71 RID: 7537 RVA: 0x000EBFC8 File Offset: 0x000EA1C8
		public bool GetRendererReference(string sName, out Renderer hRenderer)
		{
			hRenderer = null;
			CutsceneObjectScript cutsceneObjectScript;
			return !(this.m_hInstance == null) && this.m_hInstance.TryGetComponent<CutsceneObjectScript>(out cutsceneObjectScript) && cutsceneObjectScript.FindRendererByName(sName, out hRenderer);
		}

		// Token: 0x06001D72 RID: 7538 RVA: 0x000EC000 File Offset: 0x000EA200
		public void ApplyCharacterVisualMode(CharacterVisualMode.Mode nMode)
		{
			CutsceneObjectScript cutsceneObjectScript;
			if (this.m_hInstance != null && this.m_hInstance.TryGetComponent<CutsceneObjectScript>(out cutsceneObjectScript))
			{
				cutsceneObjectScript.ApplyVisualMode(nMode);
			}
		}

		// Token: 0x04002562 RID: 9570
		public GameObject m_hInstance;

		// Token: 0x04002563 RID: 9571
		public Animator m_hAnimator;

		// Token: 0x04002564 RID: 9572
		public List<RoomObjectBase> m_hRoomObjects = new List<RoomObjectBase>();

		// Token: 0x04002565 RID: 9573
		public List<RoomObjectBase> m_hRoomObjectsRenderParams = new List<RoomObjectBase>();

		// Token: 0x04002566 RID: 9574
		public List<RoomObjectBase> m_hRoomObjectsVisibleUpdate = new List<RoomObjectBase>();

		// Token: 0x04002567 RID: 9575
		public List<MoveOnBeat> m_hMoveOnBeats = new List<MoveOnBeat>();

		// Token: 0x04002568 RID: 9576
		public List<CameraFacing> m_hCameraFacing = new List<CameraFacing>();

		// Token: 0x04002569 RID: 9577
		public SGSilhouetteRendererWithRoomSupport m_hSilhouette;

		// Token: 0x0400256A RID: 9578
		public bool[] m_hDefaultEnabledChildStates;

		// Token: 0x0400256B RID: 9579
		public int[] m_nDefaultAnimatorStates;

		// Token: 0x0400256C RID: 9580
		public Vector3 m_vResolvePositionEvents;

		// Token: 0x0400256D RID: 9581
		public Vector3 m_vResolveRotationEvents;

		// Token: 0x0400256E RID: 9582
		public Vector3 m_vResolveScaleEvents;

		// Token: 0x0400256F RID: 9583
		public CutsceneEvent m_hParentEvent;

		// Token: 0x04002570 RID: 9584
		public NPCAnimHandler m_hNPCAnimHandler;

		// Token: 0x04002571 RID: 9585
		public LoreleiAnimHandler m_hLoreleiAnimHandler;

		// Token: 0x04002572 RID: 9586
		public InteractFlagResponder m_hInteractFlagResponder;

		// Token: 0x04002573 RID: 9587
		public RendererMaterialPropertyBlockModifier m_hLaserEyesModifier = RendererMaterialPropertyBlockModifier.CreateOverwriter(false);

		// Token: 0x04002574 RID: 9588
		public Transform m_hEarRingTransform;

		// Token: 0x04002575 RID: 9589
		public Transform m_hLaserEyesRayOrigin;

		// Token: 0x04002576 RID: 9590
		private static List<InteractFlagResponder> l_hInteractFlagResponders = new List<InteractFlagResponder>(10);

		// Token: 0x04002577 RID: 9591
		private static List<NodeInteractFlagResponder> l_hNodeInteractFlagResponders = new List<NodeInteractFlagResponder>(10);
	}
}
