using System;
using System.Collections.Generic;
using RootMotion.FinalIK;
using UnityEngine;

// Token: 0x02000016 RID: 22
[ExecuteInEditMode]
public class Poser : MonoBehaviour
{
	// Token: 0x060000AD RID: 173 RVA: 0x00004914 File Offset: 0x00002B14
	public static bool GetRequestHeader(global::Poser.ID nPoserID, List<global::Poser.EVENT> hEvents, out global::Poser.REQUESTHEADER hHeader)
	{
		bool flag = false;
		hHeader = new global::Poser.REQUESTHEADER();
		for (int i = 0; i < hEvents.Count; i++)
		{
			global::Poser.EVENT @event = hEvents[i];
			if (@event.nPoserID == nPoserID)
			{
				flag = true;
				global::Poser.EVENT.TYPE nType = @event.nType;
				if (nType != global::Poser.EVENT.TYPE.BaseAnim)
				{
					if (nType == global::Poser.EVENT.TYPE.FaceExpression)
					{
						hHeader.sExpressionName = @event.sAnimState;
					}
				}
				else
				{
					hHeader.sStateName = @event.sAnimState;
				}
			}
		}
		return flag;
	}

	// Token: 0x060000AE RID: 174 RVA: 0x0000497B File Offset: 0x00002B7B
	public Transform GetBodyNoJacket()
	{
		if (!(this.m_hHierarchyScript != null))
		{
			return this.bodyNoJacket;
		}
		return this.m_hHierarchyScript.bodyNoJacket;
	}

	// Token: 0x060000AF RID: 175 RVA: 0x0000499D File Offset: 0x00002B9D
	public Transform GetBodyWithJacket()
	{
		if (!(this.m_hHierarchyScript != null))
		{
			return this.bodyWithJacket;
		}
		return this.m_hHierarchyScript.bodyWithJacket;
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x000049BF File Offset: 0x00002BBF
	public Transform GetLeftWristTransform()
	{
		if (!(this.m_hHierarchyScript != null))
		{
			return this.leftWristTransform;
		}
		return this.m_hHierarchyScript.leftWristTransform;
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x000049E1 File Offset: 0x00002BE1
	public Transform GetRightWristTransform()
	{
		if (!(this.m_hHierarchyScript != null))
		{
			return this.rightWristTransform;
		}
		return this.m_hHierarchyScript.rightWristTransform;
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x00004A03 File Offset: 0x00002C03
	private List<Transform> GetIKTargetParentsList()
	{
		if (!(this.m_hHierarchyScript != null))
		{
			return this.ikTargetParents;
		}
		return this.m_hHierarchyScript.ikTargetParents;
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x00004A25 File Offset: 0x00002C25
	private List<Transform> GetItemsInHierarchyList()
	{
		if (!(this.m_hHierarchyScript != null))
		{
			return this.itemsInHierarchy;
		}
		return this.m_hHierarchyScript.itemsInHierarchy;
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x00004A48 File Offset: 0x00002C48
	public void CleanupMissingTransforms()
	{
		List<Transform> iktargetParentsList = this.GetIKTargetParentsList();
		for (int i = iktargetParentsList.Count - 1; i >= 0; i--)
		{
			if (iktargetParentsList[i] == null)
			{
				iktargetParentsList.RemoveAt(i);
			}
		}
		List<Transform> itemsInHierarchyList = this.GetItemsInHierarchyList();
		for (int j = itemsInHierarchyList.Count - 1; j >= 0; j--)
		{
			if (itemsInHierarchyList[j] == null)
			{
				itemsInHierarchyList.RemoveAt(j);
			}
		}
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00004AB8 File Offset: 0x00002CB8
	private Transform GetItem(string sName)
	{
		List<Transform> itemsInHierarchyList = this.GetItemsInHierarchyList();
		for (int i = 0; i < itemsInHierarchyList.Count; i++)
		{
			if (itemsInHierarchyList[i].name == sName)
			{
				return itemsInHierarchyList[i];
			}
		}
		return null;
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00004AFC File Offset: 0x00002CFC
	private Transform GetIKTargetParent(string sName)
	{
		List<Transform> iktargetParentsList = this.GetIKTargetParentsList();
		for (int i = 0; i < iktargetParentsList.Count; i++)
		{
			if (iktargetParentsList[i].name == sName)
			{
				return iktargetParentsList[i];
			}
		}
		return null;
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00004B40 File Offset: 0x00002D40
	public void Init()
	{
		if (this.m_hTransform != null)
		{
			return;
		}
		base.useGUILayout = false;
		this.m_hTransform = base.transform;
		this.m_hRoomParent = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<RoomParent>(this.m_hTransform);
		this.m_hCharacterController = base.gameObject.GetOrAddComponent<CharacterController>();
		this.m_hCharacterController.center = new Vector3(0f, 0.82f, 0f);
		this.m_hCharacterController.radius = 0.25f;
		this.m_hCharacterController.skinWidth = this.m_hCharacterController.radius / 10f;
		this.m_hCharacterController.height = 2f;
		this.m_hCharacterController.slopeLimit = 90f;
		this.m_hHierarchyScript = base.GetComponentInChildren<PoserHierarchy>(true);
		if (this.m_hHierarchyScript != null)
		{
			if (Application.isPlaying && this.sharedHierarchy)
			{
				global::UnityEngine.Object.DestroyImmediate(this.m_hHierarchyScript.gameObject);
				this.m_hHierarchyScript = null;
				this.m_nSharedHierarchyState = global::Poser.SharedHierarchyState.NoHierarchy;
			}
			else
			{
				this.m_hHierarchyScript.Init(this.poserID, this.settings, false);
				this.ResumeInitialPose();
				this.m_hHierarchyVisualMode = base.GetComponentInChildren<CharacterVisualMode>(true);
				if (this.m_hHierarchyVisualMode != null)
				{
					this.m_hHierarchyVisualMode.Initialize();
					this.m_hHierarchyVisualMode.ApplyMode(this.visualMode);
				}
				this.m_nCurrentVisualMode = this.visualMode;
				this.m_hHierarchyScript.ApplySpecialState(this.specialState);
			}
			base.GetComponentsInChildren<Renderer>(true, this.m_hRenderersInHierarchy);
			this.SetupHighlightAndCulling();
			return;
		}
		Debug.LogError("Invalid poser hierarchy possibly due to broken prefab connection.", base.gameObject);
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x00004CDF File Offset: 0x00002EDF
	private void OnEnable()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (this.m_nSharedHierarchyState == global::Poser.SharedHierarchyState.NoHierarchy)
		{
			this.OnActivateHierarchy();
			return;
		}
		this.ResumeInitialPose();
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00004CFF File Offset: 0x00002EFF
	private void OnDisable()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (this.m_nSharedHierarchyState == global::Poser.SharedHierarchyState.SharedFromPool)
		{
			this.OnDeactivateHierarchy();
		}
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00004D18 File Offset: 0x00002F18
	public void OnActivateHierarchy()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (this.m_nSharedHierarchyState != global::Poser.SharedHierarchyState.NoHierarchy)
		{
			return;
		}
		if (PoserHandler.Instance.AllocateSharedHierarchy(this, ref this.m_hHierarchyScript, ref this.m_hHierarchyVisualMode))
		{
			this.ResumeInitialPose();
			if (this.m_hHierarchyVisualMode != null)
			{
				this.m_hHierarchyVisualMode.ApplyMode(this.visualMode);
			}
			this.m_nCurrentVisualMode = this.visualMode;
			this.m_nSharedHierarchyState = global::Poser.SharedHierarchyState.SharedFromPool;
			this.m_hHierarchyScript.ApplySpecialState(this.specialState);
			this.SetupHighlightAndCulling();
		}
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00004DA0 File Offset: 0x00002FA0
	public void OnDeactivateHierarchy()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (this.m_nSharedHierarchyState != global::Poser.SharedHierarchyState.SharedFromPool)
		{
			return;
		}
		PoserHandler.Instance.ReturnSharedHierarchy(this);
		if (this.m_hHierarchyVisualMode != null)
		{
			this.m_hHierarchyVisualMode.ApplyMode(CharacterVisualMode.Mode.Hide);
		}
		this.m_hHierarchyScript = null;
		this.m_hHierarchyVisualMode = null;
		this.m_nCurrentVisualMode = CharacterVisualMode.Mode.Hide;
		this.m_nSharedHierarchyState = global::Poser.SharedHierarchyState.NoHierarchy;
		this.SetupHighlightAndCulling();
	}

	// Token: 0x060000BC RID: 188 RVA: 0x00004E08 File Offset: 0x00003008
	public RoomParent GetRoomParent()
	{
		return this.m_hRoomParent;
	}

	// Token: 0x060000BD RID: 189 RVA: 0x00004E10 File Offset: 0x00003010
	public Transform GetTransform()
	{
		return this.m_hTransform;
	}

	// Token: 0x060000BE RID: 190 RVA: 0x00004E18 File Offset: 0x00003018
	public Transform GetHeadTransform()
	{
		return this.m_hHierarchyScript.GetHeadTransform();
	}

	// Token: 0x060000BF RID: 191 RVA: 0x00004E28 File Offset: 0x00003028
	private void SetupHighlightAndCulling()
	{
		this.m_nCullingMask = 0;
		this.m_hHighlightModifier.Clear();
		this.m_fLastAppliedHighlightValue = -1f;
		if (this.m_hHierarchyScript != null)
		{
			int i = 0;
			int count = this.m_hRenderersInHierarchy.Count;
			while (i < count)
			{
				this.m_nCullingMask |= 1 << this.m_hRenderersInHierarchy[i].gameObject.layer;
				this.m_hHighlightModifier.AddRenderer(this.m_hRenderersInHierarchy[i]);
				i++;
			}
			if (this.m_nSharedHierarchyState == global::Poser.SharedHierarchyState.SharedFromPool)
			{
				this.m_hHierarchyScript.AppendHighlightAndCulling(ref this.m_nCullingMask, ref this.m_hHighlightModifier);
			}
		}
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x00004ED8 File Offset: 0x000030D8
	private void PlayPose(int nAnimID, int nExpressionID, float fAdditiveLayerWeight = 1f)
	{
		if (this.m_bHasBeenBaked)
		{
			return;
		}
		if (this.m_hHierarchyScript.GetAnimator().gameObject.activeInHierarchy)
		{
			this.m_hHierarchyScript.PlayAnimation(nAnimID);
			this.m_hHierarchyScript.PlayExpression(nExpressionID);
			this.m_hHierarchyScript.SetAdditiveLayerWeight(fAdditiveLayerWeight);
			this.ApplyIKSettings(nAnimID);
		}
		this.ApplyItemSettings(nAnimID);
		this.ApplyVariantPoses(nAnimID);
		this.ApplyLoreleiState(nAnimID);
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x00004F45 File Offset: 0x00003145
	public void ResumeInitialPose()
	{
		if (this.m_hHierarchyScript != null)
		{
			this.PlayPose(this.stateID, this.expressionID, 1f);
		}
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x00004F6C File Offset: 0x0000316C
	public void RequestPoseOverride(string sAnimState, string sExpressionName)
	{
		this.PlayPose(Animator.StringToHash(sAnimState), Animator.StringToHash(sExpressionName), 0.5f);
		if (this.stateOverrideIK && Animator.StringToHash(sAnimState) == this.stateID)
		{
			this.m_bIKOverrideResamplePending = true;
			this.m_nIKOverrideResampleFrameIndex = Time.frameCount;
		}
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x00004FB8 File Offset: 0x000031B8
	public void RequestPosePlaybackOffset(float fOffset)
	{
		if (this.m_hHierarchyScript != null)
		{
			this.m_hHierarchyScript.GetAnimator().Ext_ForceUpdate(fOffset);
		}
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x00004FD9 File Offset: 0x000031D9
	public void SetAllowUpdateIK(bool bValue)
	{
		this.m_bAllowIkUpdate = bValue;
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00004FE4 File Offset: 0x000031E4
	private void ApplyIKSettings(int nAnimID)
	{
		this.m_bPoseUpdateLeftArmIK = false;
		this.m_bPoseUpdateRightArmIK = false;
		LimbIK leftArmIK = this.m_hHierarchyScript.GetLeftArmIK();
		LimbIK rightArmIK = this.m_hHierarchyScript.GetRightArmIK();
		if (this.stateOverrideIK && nAnimID == this.stateID)
		{
			Transform transform = this.GetLeftWristTransform();
			if (leftArmIK != null && this.stateOverrideIKLeftArmIKParent != null && transform != null)
			{
				this.m_bPoseUpdateLeftArmIK = true;
				leftArmIK.solver.target.parent = this.stateOverrideIKLeftArmIKParent;
				leftArmIK.solver.target.localPosition = this.stateOverrideIKLeftArmIKParent.InverseTransformPoint(transform.position);
				leftArmIK.solver.target.localRotation = Quaternion.Inverse(this.stateOverrideIKLeftArmIKParent.rotation) * transform.rotation;
				leftArmIK.solver.Update();
			}
			Transform transform2 = this.GetRightWristTransform();
			if (rightArmIK != null && this.stateOverrideIKRightArmIKParent != null && transform2 != null)
			{
				this.m_bPoseUpdateRightArmIK = true;
				rightArmIK.solver.target.parent = this.stateOverrideIKRightArmIKParent;
				rightArmIK.solver.target.localPosition = this.stateOverrideIKRightArmIKParent.InverseTransformPoint(transform2.position);
				rightArmIK.solver.target.localRotation = Quaternion.Inverse(this.stateOverrideIKRightArmIKParent.rotation) * transform2.rotation;
				rightArmIK.solver.Update();
				return;
			}
		}
		else if (this.settings != null)
		{
			PoserSettings.PoseData stateSettings = this.settings.GetStateSettings(nAnimID);
			if (stateSettings != null)
			{
				if (leftArmIK != null && (this.m_bPoseUpdateLeftArmIK = stateSettings.leftArmIK))
				{
					GameObject gameObject = SGFW.GameUtils.GameObjectHelpers.FindChildInGameObject(this.m_hHierarchyScript.GetAnimator().gameObject, stateSettings.leftArmIKTargetParent, true);
					leftArmIK.solver.target.parent = ((gameObject != null) ? gameObject.transform : null);
					leftArmIK.solver.target.localPosition = stateSettings.leftArmIKPos;
					leftArmIK.solver.target.localRotation = stateSettings.leftArmIKRot;
					leftArmIK.solver.Update();
				}
				if (rightArmIK != null && (this.m_bPoseUpdateRightArmIK = stateSettings.rightArmIK))
				{
					GameObject gameObject2 = SGFW.GameUtils.GameObjectHelpers.FindChildInGameObject(this.m_hHierarchyScript.GetAnimator().gameObject, stateSettings.rightArmIKTargetParent, true);
					rightArmIK.solver.target.parent = ((gameObject2 != null) ? gameObject2.transform : null);
					rightArmIK.solver.target.localPosition = stateSettings.rightArmIKPos;
					rightArmIK.solver.target.localRotation = stateSettings.rightArmIKRot;
					rightArmIK.solver.Update();
				}
			}
		}
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x000052D0 File Offset: 0x000034D0
	private void ApplyItemSettings(int nAnimID)
	{
		if (this.settings != null)
		{
			PoserSettings.PoseData stateSettings = this.settings.GetStateSettings(nAnimID);
			if (stateSettings != null)
			{
				List<Transform> itemsInHierarchyList = this.GetItemsInHierarchyList();
				for (int i = 0; i < itemsInHierarchyList.Count; i++)
				{
					if (itemsInHierarchyList[i] != null)
					{
						itemsInHierarchyList[i].gameObject.SetActive(false);
					}
				}
				for (int j = 0; j < stateSettings.activeItems.Count; j++)
				{
					Transform item = this.GetItem(stateSettings.activeItems[j]);
					if (item != null)
					{
						item.gameObject.SetActive(true);
					}
				}
			}
		}
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x00005378 File Offset: 0x00003578
	private void ApplyLoreleiState(int nAnimID)
	{
		if (this.poserID != global::Poser.ID.Lorelei)
		{
			return;
		}
		if (this.settings != null)
		{
			PoserSettings.PoseData stateSettings = this.settings.GetStateSettings(nAnimID);
			if (stateSettings != null)
			{
				Transform transform = this.GetBodyNoJacket();
				Transform transform2 = this.GetBodyWithJacket();
				if (transform != null && transform2 != null && !this.m_hHierarchyScript.IsJacketFlagResponderInHierarchy())
				{
					transform.gameObject.SetActive(!stateSettings.loreleiState.jacketEnabled);
					transform2.gameObject.SetActive(stateSettings.loreleiState.jacketEnabled);
				}
			}
		}
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x0000540C File Offset: 0x0000360C
	private void ApplyVariantPoses(int nAnimID)
	{
		this.m_hVariantStateData.Clear();
		this.m_nVariantStateIndex = -1;
		this.m_bVariantStateIsPlaying = false;
		this.m_nVariantStateBaseAnimID = nAnimID;
		this.m_fVariantStateDelay = float.MaxValue;
		if (this.settings != null)
		{
			PoserSettings.PoseData stateSettings = this.settings.GetStateSettings(nAnimID);
			if (stateSettings != null)
			{
				for (int i = 0; i < stateSettings.variantStates.Count; i++)
				{
					global::Poser.VARIANTSTATEDATA variantstatedata = default(global::Poser.VARIANTSTATEDATA);
					variantstatedata.nChanceOfPlay = stateSettings.variantStates[i].chanceOfPlay;
					variantstatedata.nAnimID = Animator.StringToHash(stateSettings.variantStates[i].stateName);
					this.m_hVariantStateData.Add(variantstatedata);
				}
				if (this.m_hVariantStateData.Count > 0)
				{
					this.m_hVariantStateRandomMinMax = new SGRandomMinMax(stateSettings.variantStateMinDelay, stateSettings.variantStateMaxDelay);
					this.m_fVariantStateDelay = this.m_hVariantStateRandomMinMax.GetRandom();
				}
			}
		}
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x000054FD File Offset: 0x000036FD
	public void ResetHighlight()
	{
		this.m_fHighlightValue = 0f;
	}

	// Token: 0x060000CA RID: 202 RVA: 0x0000550A File Offset: 0x0000370A
	public void SnapHighlight()
	{
		if (FuzzyGameState.LoreleiState.l_hLastInteractInRange != null && FuzzyGameState.LoreleiState.l_hLastInteractInRange.IsPoserInHierarchy(this))
		{
			this.m_fHighlightValue = 1f;
			return;
		}
		this.m_fHighlightValue = 0f;
	}

	// Token: 0x060000CB RID: 203 RVA: 0x00005540 File Offset: 0x00003740
	private void UpdateIK()
	{
		if (!this.m_bAllowIkUpdate || (!this.m_bPoseUpdateLeftArmIK && !this.m_bPoseUpdateRightArmIK))
		{
			return;
		}
		LimbIK leftArmIK = this.m_hHierarchyScript.GetLeftArmIK();
		LimbIK rightArmIK = this.m_hHierarchyScript.GetRightArmIK();
		if (this.m_bPoseUpdateLeftArmIK && leftArmIK != null)
		{
			leftArmIK.solver.Update();
		}
		if (this.m_bPoseUpdateRightArmIK && rightArmIK != null)
		{
			rightArmIK.solver.Update();
		}
	}

	// Token: 0x060000CC RID: 204 RVA: 0x000055B8 File Offset: 0x000037B8
	private void UpdatePoseVariants(float fDeltaTime)
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		if (this.m_hVariantStateData.Count == 0)
		{
			return;
		}
		if (this.m_bVariantStateIsPlaying)
		{
			if (this.m_hHierarchyScript.GetAnimator().GetCurrentAnimatorStateInfo(0).shortNameHash == this.m_nVariantStateBaseAnimID)
			{
				this.m_bVariantStateIsPlaying = false;
				this.m_fVariantStateDelay = this.m_hVariantStateRandomMinMax.GetRandom();
				return;
			}
		}
		else
		{
			this.m_fVariantStateDelay -= fDeltaTime;
			if (this.m_fVariantStateDelay < 0f)
			{
				int num = global::UnityEngine.Random.Range(0, this.m_hVariantStateData.Count);
				while (this.m_hVariantStateData.Count > 2 && num == this.m_nVariantStateIndex)
				{
					num = global::UnityEngine.Random.Range(0, this.m_hVariantStateData.Count);
				}
				this.m_nVariantStateIndex = num;
				if (global::UnityEngine.Random.Range(0, 100) < this.m_hVariantStateData[this.m_nVariantStateIndex].nChanceOfPlay)
				{
					this.m_bVariantStateIsPlaying = true;
					this.m_hHierarchyScript.GetAnimator().Play(this.m_hVariantStateData[this.m_nVariantStateIndex].nAnimID);
					return;
				}
				this.m_fVariantStateDelay = this.m_hVariantStateRandomMinMax.GetRandom();
			}
		}
	}

	// Token: 0x060000CD RID: 205 RVA: 0x000056E8 File Offset: 0x000038E8
	public void OnUpdate(float fDeltaTime, bool bInteractInProgress)
	{
		if (!base.gameObject.activeInHierarchy || this.m_hHierarchyScript == null)
		{
			return;
		}
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (!this.m_bHasBeenBaked)
		{
			if (this.m_bIKOverrideResamplePending && Time.frameCount > this.m_nIKOverrideResampleFrameIndex)
			{
				this.ApplyIKSettings(this.stateID);
				this.m_bIKOverrideResamplePending = false;
			}
			this.UpdateIK();
			this.UpdatePoseVariants(fDeltaTime);
		}
		if (!bInteractInProgress)
		{
			bool flag = FuzzyGameState.LoreleiState.l_hLastInteractInRange != null && FuzzyGameState.LoreleiState.l_hLastInteractInRange.IsPoserInHierarchy(this);
			if (flag)
			{
				this.m_fHighlightValue += fDeltaTime / Mathf.Max(interactShared.inRangeFadeTime / Mathf.Max(interactShared.inRangeSnapThreshold, 0.0001f), 0.0001f);
				if (this.m_fHighlightValue > interactShared.inRangeSnapThreshold)
				{
					this.m_fHighlightValue = 1f;
				}
			}
			else
			{
				if (this.m_fHighlightValue > interactShared.inRangeSnapThreshold)
				{
					this.m_fHighlightValue = interactShared.inRangeSnapThreshold;
				}
				this.m_fHighlightValue -= fDeltaTime / Mathf.Max(interactShared.inRangeFadeTime / Mathf.Max(interactShared.inRangeSnapThreshold, 0.0001f), 0.0001f);
			}
			this.m_fHighlightValue = Mathf.Clamp01(this.m_fHighlightValue);
			this.ApplyCurrentHighlightModifier(flag);
		}
		else
		{
			this.ApplyCurrentHighlightModifier(false);
		}
		this.UpdateCollisionState();
		if (this.m_nSharedHierarchyState == global::Poser.SharedHierarchyState.SharedFromPool)
		{
			this.m_hHierarchyScript.OnSharedHierarchyUpdate(fDeltaTime);
		}
	}

	// Token: 0x060000CE RID: 206 RVA: 0x0000584A File Offset: 0x00003A4A
	public static CharacterVisualMode.Mode GetForcedOverrideForPoser(global::Poser.ID nPoserID)
	{
		return global::Poser.l_hVisualModeForcedOverrides[(int)nPoserID];
	}

	// Token: 0x060000CF RID: 207 RVA: 0x00005854 File Offset: 0x00003A54
	public static void UpdateForcedOverrides()
	{
		global::Poser.UpdateForcedOverride(global::Poser.ID.Renzo, global::Poser.l_hVisualModeForcedOverrides);
		global::Poser.UpdateForcedOverride(global::Poser.ID.Renate, global::Poser.l_hVisualModeForcedOverrides);
		global::Poser.UpdateForcedOverride(global::Poser.ID.Lorenzo, global::Poser.l_hVisualModeForcedOverrides);
		global::Poser.UpdateForcedOverride(global::Poser.ID.Lorelei, global::Poser.l_hVisualModeForcedOverrides);
		global::Poser.UpdateForcedOverride(global::Poser.ID.Rudi, global::Poser.l_hVisualModeForcedOverrides);
		global::Poser.UpdateForcedOverride(global::Poser.ID.LoreleiOld, global::Poser.l_hVisualModeForcedOverrides);
		global::Poser.UpdateForcedOverride(global::Poser.ID.OwlGirl, global::Poser.l_hVisualModeForcedOverrides);
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x000058B0 File Offset: 0x00003AB0
	private static void UpdateForcedOverride(global::Poser.ID nPoserID, CharacterVisualMode.Mode[] hVisualModes)
	{
		CharacterVisualMode.Mode mode = CharacterVisualMode.Mode.DoNotOverride;
		Cutscene.Character characterFromPoserID = global::Poser.GetCharacterFromPoserID(nPoserID);
		CharacterVisualMode.Mode mode2;
		bool flag = CutsceneHandler.Instance.GetCharacterVisibility(characterFromPoserID) & InteractHandler.Instance.GetCharacterVisibility(characterFromPoserID, out mode2);
		if (mode2 != CharacterVisualMode.Mode.DoNotOverride)
		{
			mode = mode2;
		}
		if (!flag)
		{
			mode = CharacterVisualMode.Mode.Hide;
		}
		hVisualModes[(int)nPoserID] = mode;
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x000058F0 File Offset: 0x00003AF0
	private void UpdateCollisionState()
	{
		if (this.forceNoCollision)
		{
			this.m_hCharacterController.enabled = false;
			return;
		}
		CharacterVisualMode.Mode forcedOverrideForPoser = global::Poser.GetForcedOverrideForPoser(this.poserID);
		if (forcedOverrideForPoser == CharacterVisualMode.Mode.DoNotOverride)
		{
			forcedOverrideForPoser = this.visualMode;
		}
		this.m_hCharacterController.enabled = forcedOverrideForPoser != CharacterVisualMode.Mode.Ghost && forcedOverrideForPoser != CharacterVisualMode.Mode.Hide;
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00005944 File Offset: 0x00003B44
	private void ApplyCurrentHighlightModifier(bool bForce)
	{
		if (this.poserID == global::Poser.ID.Lorelei)
		{
			bForce = true;
		}
		if (this.m_fHighlightValue != this.m_fLastAppliedHighlightValue || bForce)
		{
			this.m_fLastAppliedHighlightValue = this.m_fHighlightValue;
			this.m_hHighlightModifier.Apply(this.m_fLastAppliedHighlightValue, 0f);
		}
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00005994 File Offset: 0x00003B94
	public void ApplyRenderParams()
	{
		if (this.m_nSharedHierarchyState != global::Poser.SharedHierarchyState.SharedFromPool)
		{
			return;
		}
		if (this.m_hHierarchyScript != null)
		{
			this.m_hHierarchyScript.ApplyRenderParams();
		}
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x000059B9 File Offset: 0x00003BB9
	public void RequestVisualMode(CharacterVisualMode.Mode nRequestedVisualMode)
	{
		if (nRequestedVisualMode == CharacterVisualMode.Mode.DoNotOverride)
		{
			nRequestedVisualMode = this.visualMode;
		}
		if (this.m_nCurrentVisualMode != nRequestedVisualMode)
		{
			if (this.m_hHierarchyVisualMode != null)
			{
				this.m_hHierarchyVisualMode.ApplyMode(nRequestedVisualMode);
			}
			this.m_nCurrentVisualMode = nRequestedVisualMode;
		}
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x000059F1 File Offset: 0x00003BF1
	public static Cutscene.Character GetCharacterFromPoserID(global::Poser.ID nPoserID)
	{
		switch (nPoserID)
		{
		case global::Poser.ID.Renzo:
			return Cutscene.Character.Renzo;
		case global::Poser.ID.Renate:
			return Cutscene.Character.Renate;
		case global::Poser.ID.Lorenzo:
			return Cutscene.Character.Lorenzo;
		case global::Poser.ID.Lorelei:
			return Cutscene.Character.Lorelei;
		case global::Poser.ID.Rudi:
			return Cutscene.Character.Rudi;
		case global::Poser.ID.LoreleiOld:
			return Cutscene.Character.LoreleiOld;
		case global::Poser.ID.OwlGirl:
			return Cutscene.Character.OwlGirl;
		default:
			return Cutscene.Character.None;
		}
	}

	// Token: 0x04000091 RID: 145
	public const string FACE_EXPRESSION_GETFROMPOSE = "- GET FROM POSE -";

	// Token: 0x04000092 RID: 146
	public const int PoserIDCount = 7;

	// Token: 0x04000093 RID: 147
	[NonSerialized]
	private static CharacterVisualMode.Mode[] l_hVisualModeForcedOverrides = new CharacterVisualMode.Mode[7];

	// Token: 0x04000094 RID: 148
	public PoserSettings settings;

	// Token: 0x04000095 RID: 149
	public bool sharedHierarchy;

	// Token: 0x04000096 RID: 150
	public global::Poser.ID poserID;

	// Token: 0x04000097 RID: 151
	public global::Poser.PoserBakeMode poserBakeMode;

	// Token: 0x04000098 RID: 152
	public int stateID;

	// Token: 0x04000099 RID: 153
	public int expressionID;

	// Token: 0x0400009A RID: 154
	public string specialState = string.Empty;

	// Token: 0x0400009B RID: 155
	public CharacterVisualMode.Mode visualMode;

	// Token: 0x0400009C RID: 156
	public bool keepAllVisualModes;

	// Token: 0x0400009D RID: 157
	public bool forceNoCollision;

	// Token: 0x0400009E RID: 158
	public bool stateOverrideIK;

	// Token: 0x0400009F RID: 159
	public Transform stateOverrideIKLeftArmIKParent;

	// Token: 0x040000A0 RID: 160
	public Transform stateOverrideIKRightArmIKParent;

	// Token: 0x040000A1 RID: 161
	public Transform bodyNoJacket;

	// Token: 0x040000A2 RID: 162
	public Transform bodyWithJacket;

	// Token: 0x040000A3 RID: 163
	public Transform leftWristTransform;

	// Token: 0x040000A4 RID: 164
	public Transform rightWristTransform;

	// Token: 0x040000A5 RID: 165
	public List<Transform> ikTargetParents = new List<Transform>();

	// Token: 0x040000A6 RID: 166
	public List<Transform> itemsInHierarchy = new List<Transform>();

	// Token: 0x040000A7 RID: 167
	[NonSerialized]
	public int m_nCullingMask;

	// Token: 0x040000A8 RID: 168
	[HideInInspector]
	public bool m_bHasBeenBaked;

	// Token: 0x040000A9 RID: 169
	private int m_nVariantStateIndex = -1;

	// Token: 0x040000AA RID: 170
	private int m_nVariantStateBaseAnimID = -1;

	// Token: 0x040000AB RID: 171
	private bool m_bVariantStateIsPlaying;

	// Token: 0x040000AC RID: 172
	private SGRandomMinMax m_hVariantStateRandomMinMax;

	// Token: 0x040000AD RID: 173
	private float m_fVariantStateDelay = float.MaxValue;

	// Token: 0x040000AE RID: 174
	private List<global::Poser.VARIANTSTATEDATA> m_hVariantStateData = new List<global::Poser.VARIANTSTATEDATA>(8);

	// Token: 0x040000AF RID: 175
	private float m_fHighlightValue;

	// Token: 0x040000B0 RID: 176
	private float m_fLastAppliedHighlightValue = -1f;

	// Token: 0x040000B1 RID: 177
	private HighlightModifier m_hHighlightModifier = new HighlightModifier();

	// Token: 0x040000B2 RID: 178
	private PoserHierarchy m_hHierarchyScript;

	// Token: 0x040000B3 RID: 179
	private CharacterVisualMode m_hHierarchyVisualMode;

	// Token: 0x040000B4 RID: 180
	private List<Renderer> m_hRenderersInHierarchy = new List<Renderer>();

	// Token: 0x040000B5 RID: 181
	private global::Poser.SharedHierarchyState m_nSharedHierarchyState;

	// Token: 0x040000B6 RID: 182
	private CharacterVisualMode.Mode m_nCurrentVisualMode;

	// Token: 0x040000B7 RID: 183
	private Transform m_hTransform;

	// Token: 0x040000B8 RID: 184
	private RoomParent m_hRoomParent;

	// Token: 0x040000B9 RID: 185
	private CharacterController m_hCharacterController;

	// Token: 0x040000BA RID: 186
	private bool m_bAllowIkUpdate = true;

	// Token: 0x040000BB RID: 187
	private bool m_bPoseUpdateLeftArmIK;

	// Token: 0x040000BC RID: 188
	private bool m_bPoseUpdateRightArmIK;

	// Token: 0x040000BD RID: 189
	private bool m_bIKOverrideResamplePending;

	// Token: 0x040000BE RID: 190
	private int m_nIKOverrideResampleFrameIndex = int.MaxValue;

	// Token: 0x020001D7 RID: 471
	public enum ID
	{
		// Token: 0x04001F14 RID: 7956
		Renzo,
		// Token: 0x04001F15 RID: 7957
		Renate,
		// Token: 0x04001F16 RID: 7958
		Lorenzo,
		// Token: 0x04001F17 RID: 7959
		Lorelei,
		// Token: 0x04001F18 RID: 7960
		Rudi,
		// Token: 0x04001F19 RID: 7961
		LoreleiOld,
		// Token: 0x04001F1A RID: 7962
		OwlGirl
	}

	// Token: 0x020001D8 RID: 472
	[Serializable]
	public class EVENT
	{
		// Token: 0x04001F1B RID: 7963
		public global::Poser.EVENT.TYPE nType;

		// Token: 0x04001F1C RID: 7964
		public global::Poser.ID nPoserID;

		// Token: 0x04001F1D RID: 7965
		public string sAnimState;

		// Token: 0x020004DA RID: 1242
		public enum TYPE
		{
			// Token: 0x04002E59 RID: 11865
			BaseAnim,
			// Token: 0x04002E5A RID: 11866
			FaceExpression
		}
	}

	// Token: 0x020001D9 RID: 473
	public class REQUESTHEADER
	{
		// Token: 0x04001F1E RID: 7966
		public string sStateName = string.Empty;

		// Token: 0x04001F1F RID: 7967
		public string sExpressionName = string.Empty;
	}

	// Token: 0x020001DA RID: 474
	public enum PoserBakeMode
	{
		// Token: 0x04001F21 RID: 7969
		None,
		// Token: 0x04001F22 RID: 7970
		KeepOnlyCurrentVisualMode,
		// Token: 0x04001F23 RID: 7971
		KeepAllVisualModes
	}

	// Token: 0x020001DB RID: 475
	private enum SharedHierarchyState
	{
		// Token: 0x04001F25 RID: 7973
		Standalone,
		// Token: 0x04001F26 RID: 7974
		NoHierarchy,
		// Token: 0x04001F27 RID: 7975
		SharedFromPool
	}

	// Token: 0x020001DC RID: 476
	private struct VARIANTSTATEDATA
	{
		// Token: 0x04001F28 RID: 7976
		public int nAnimID;

		// Token: 0x04001F29 RID: 7977
		public int nChanceOfPlay;
	}
}
