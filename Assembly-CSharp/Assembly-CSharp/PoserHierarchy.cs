using System;
using System.Collections.Generic;
using RootMotion.FinalIK;
using UnityEngine;

// Token: 0x02000017 RID: 23
public class PoserHierarchy : MonoBehaviour
{
	// Token: 0x060000D8 RID: 216 RVA: 0x00005AC8 File Offset: 0x00003CC8
	public void Init(global::Poser.ID nID, PoserSettings hSettings, bool bIsSharedHierarchy = false)
	{
		this.m_nPoserID = nID;
		this.m_hPoserSettings = hSettings;
		this.m_hAnimator = base.GetComponentInChildren<Animator>(true);
		this.m_hRenderers = base.GetComponentsInChildren<Renderer>(true);
		this.m_hGradientOverlayOverrides = base.GetComponentsInChildren<SGGradientOverlayCenterOverride>(true);
		if (nID == global::Poser.ID.Lorelei)
		{
			InteractFlagResponder component = base.GetComponent<InteractFlagResponder>();
			if (component != null)
			{
				for (int i = 0; i < component.flagActions.Count; i++)
				{
					if (component.flagActions[i].flag.CompareTo("JACKET") == 0)
					{
						this.m_bJacketFlagResponderInHierarchy = true;
						break;
					}
				}
			}
		}
		GameObject gameObject = SGFW.GameUtils.GameObjectHelpers.FindChildInGameObject(base.gameObject, "Head", true);
		if (gameObject != null)
		{
			this.m_hHeadTransform = gameObject.transform;
		}
		if (base.GetComponentInChildren<LimbIK>() != null)
		{
			this.m_hRightArmIK = base.GetComponentsInChildren<LimbIK>(true)[0];
			this.m_hRightArmIK.enabled = false;
			this.m_hLeftArmIK = base.GetComponentsInChildren<LimbIK>(true)[1];
			this.m_hLeftArmIK.enabled = false;
		}
		if (this.m_hAnimator != null && this.m_hAnimator.gameObject.activeInHierarchy)
		{
			this.m_bAnimatorLayersPending = false;
			this.m_nAdditiveLayerIndex = this.m_hAnimator.GetLayerIndex("Add");
			this.m_nExpressionLayerIndex = this.m_hAnimator.GetLayerIndex("FaceExpressions");
		}
		this.m_nDefaultExpressionID = this.m_hPoserSettings.GetDefaultExpressionID();
		this.m_nGetFromPoseExpressionID = Animator.StringToHash("- GET FROM POSE -");
		if (bIsSharedHierarchy)
		{
			if (this.m_hAnimator != null)
			{
				this.m_hAnimator.enabled = false;
			}
			this.m_hInteractFlagResponderInSharedHierarchy = base.gameObject.GetOrAddComponent<InteractFlagResponder>();
			this.m_hInteractFlagResponderInSharedHierarchy.GroupRespondersFromHierarchy();
			this.m_hInteractFlagResponderInSharedHierarchy.OnInteractFlagsChanged(InteractHandler.Instance, true);
			PoserHandler instance = PoserHandler.Instance;
			instance.OnInteractFlagsChangedCallback = (PoserHandler.InteractFlagsChangedCallback)Delegate.Combine(instance.OnInteractFlagsChangedCallback, new PoserHandler.InteractFlagsChangedCallback(this.m_hInteractFlagResponderInSharedHierarchy.OnInteractFlagsChanged));
			this.m_hMoveOnBeatInSharedHierarchy = new List<MoveOnBeat>(base.GetComponentsInChildren<MoveOnBeat>(true));
			for (int j = 0; j < this.m_hMoveOnBeatInSharedHierarchy.Count; j++)
			{
				this.m_hMoveOnBeatInSharedHierarchy[j].Init();
			}
		}
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x00005CEA File Offset: 0x00003EEA
	public global::Poser.ID GetPoserID()
	{
		return this.m_nPoserID;
	}

	// Token: 0x060000DA RID: 218 RVA: 0x00005CF2 File Offset: 0x00003EF2
	public Animator GetAnimator()
	{
		return this.m_hAnimator;
	}

	// Token: 0x060000DB RID: 219 RVA: 0x00005CFA File Offset: 0x00003EFA
	public LimbIK GetLeftArmIK()
	{
		return this.m_hLeftArmIK;
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00005D02 File Offset: 0x00003F02
	public LimbIK GetRightArmIK()
	{
		return this.m_hRightArmIK;
	}

	// Token: 0x060000DD RID: 221 RVA: 0x00005D0A File Offset: 0x00003F0A
	public Transform GetHeadTransform()
	{
		return this.m_hHeadTransform;
	}

	// Token: 0x060000DE RID: 222 RVA: 0x00005D14 File Offset: 0x00003F14
	public void ApplyRenderParams()
	{
		int i = 0;
		int num = this.m_hGradientOverlayOverrides.Length;
		while (i < num)
		{
			this.m_hGradientOverlayOverrides[i].ApplyRenderParams();
			i++;
		}
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00005D44 File Offset: 0x00003F44
	public void AppendHighlightAndCulling(ref int nCullingMask, ref HighlightModifier hHighlightModifier)
	{
		int i = 0;
		int num = this.m_hRenderers.Length;
		while (i < num)
		{
			nCullingMask |= 1 << this.m_hRenderers[i].gameObject.layer;
			hHighlightModifier.AddRenderer(this.m_hRenderers[i]);
			i++;
		}
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x00005D91 File Offset: 0x00003F91
	public bool IsJacketFlagResponderInHierarchy()
	{
		return this.m_bJacketFlagResponderInHierarchy;
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x00005D9C File Offset: 0x00003F9C
	public void PlayAnimation(int nAnimID)
	{
		if (this.m_bAnimatorLayersPending)
		{
			this.m_bAnimatorLayersPending = false;
			this.m_nAdditiveLayerIndex = this.m_hAnimator.GetLayerIndex("Add");
			this.m_nExpressionLayerIndex = this.m_hAnimator.GetLayerIndex("FaceExpressions");
		}
		this.m_hAnimator.Play(nAnimID, 0, 0f);
		if (this.m_nAdditiveLayerIndex != -1)
		{
			PoserSettings.PoseData stateSettings = this.m_hPoserSettings.GetStateSettings(nAnimID);
			if (stateSettings != null && stateSettings.additiveName.Length > 0)
			{
				this.m_hAnimator.Play(stateSettings.additiveName, this.m_nAdditiveLayerIndex, 0f);
			}
		}
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x00005E3C File Offset: 0x0000403C
	public void PlayExpression(int nExpressionID)
	{
		if (this.m_nExpressionLayerIndex != -1)
		{
			if (nExpressionID == this.m_nGetFromPoseExpressionID)
			{
				this.m_hAnimator.SetLayerWeight(this.m_nExpressionLayerIndex, 0f);
				return;
			}
			this.m_hAnimator.SetLayerWeight(this.m_nExpressionLayerIndex, 1f);
			if (nExpressionID != 0)
			{
				this.m_hAnimator.Play(nExpressionID, this.m_nExpressionLayerIndex, 0f);
				return;
			}
			this.m_hAnimator.Play(this.m_nDefaultExpressionID, this.m_nExpressionLayerIndex, 0f);
		}
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x00005EBF File Offset: 0x000040BF
	public void SetAdditiveLayerWeight(float fAdditiveLayerWeight)
	{
		if (this.m_nAdditiveLayerIndex != -1)
		{
			this.m_hAnimator.SetLayerWeight(this.m_nAdditiveLayerIndex, fAdditiveLayerWeight);
		}
		this.m_hAnimator.Ext_ForceUpdate(Mathf.Epsilon);
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x00005EEC File Offset: 0x000040EC
	public void ResetSpecialStates()
	{
		for (int i = 0; i < this.specialStates.Count; i++)
		{
			PoserHierarchy.SpecialState specialState = this.specialStates[i];
			for (int j = 0; j < specialState.stateDescs.Count; j++)
			{
				PoserHierarchy.SpecialStateDesc specialStateDesc = specialState.stateDescs[j];
				PoserHierarchy.SpecialStateDesc.Type descType = specialStateDesc.descType;
				if (descType != PoserHierarchy.SpecialStateDesc.Type.Mesh)
				{
					if (descType == PoserHierarchy.SpecialStateDesc.Type.Occlusion)
					{
						if (specialStateDesc.renderMaterialProp != null)
						{
							specialStateDesc.renderMaterialProp.occlusionTexture = specialStateDesc.defaultOcclusion;
						}
					}
				}
				else if (specialStateDesc.meshFilter != null)
				{
					specialStateDesc.meshFilter.sharedMesh = specialStateDesc.defaultMesh;
				}
			}
		}
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x00005F98 File Offset: 0x00004198
	private PoserHierarchy.SpecialState GetSpecialState(string sStateName)
	{
		PoserHierarchy.SpecialState specialState = null;
		for (int i = 0; i < this.specialStates.Count; i++)
		{
			PoserHierarchy.SpecialState specialState2 = this.specialStates[i];
			if (specialState2.stateName == sStateName)
			{
				specialState = specialState2;
				break;
			}
		}
		return specialState;
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x00005FE0 File Offset: 0x000041E0
	public void ApplySpecialState(string sStateName)
	{
		this.ResetSpecialStates();
		PoserHierarchy.SpecialState specialState = this.GetSpecialState(sStateName);
		if (specialState != null)
		{
			for (int i = 0; i < specialState.stateDescs.Count; i++)
			{
				PoserHierarchy.SpecialStateDesc specialStateDesc = specialState.stateDescs[i];
				PoserHierarchy.SpecialStateDesc.Type descType = specialStateDesc.descType;
				if (descType != PoserHierarchy.SpecialStateDesc.Type.Mesh)
				{
					if (descType == PoserHierarchy.SpecialStateDesc.Type.Occlusion)
					{
						if (specialStateDesc.renderMaterialProp != null)
						{
							specialStateDesc.renderMaterialProp.occlusionTexture = specialStateDesc.replaceOcclusion;
						}
					}
				}
				else if (specialStateDesc.meshFilter != null)
				{
					specialStateDesc.meshFilter.sharedMesh = specialStateDesc.replaceMesh;
				}
			}
		}
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00006074 File Offset: 0x00004274
	public void OnSharedHierarchyUpdate(float fDeltaTime)
	{
		if (this.m_hMoveOnBeatInSharedHierarchy.Count > 0)
		{
			this.m_fMoveOnBeatTime += fDeltaTime;
			for (int i = 0; i < this.m_hMoveOnBeatInSharedHierarchy.Count; i++)
			{
				this.m_hMoveOnBeatInSharedHierarchy[i].ApplyTransform(this.m_fMoveOnBeatTime);
			}
		}
	}

	// Token: 0x040000BF RID: 191
	public bool poserSync = true;

	// Token: 0x040000C0 RID: 192
	public Transform bodyNoJacket;

	// Token: 0x040000C1 RID: 193
	public Transform bodyWithJacket;

	// Token: 0x040000C2 RID: 194
	public Transform leftWristTransform;

	// Token: 0x040000C3 RID: 195
	public Transform rightWristTransform;

	// Token: 0x040000C4 RID: 196
	public List<Transform> ikTargetParents = new List<Transform>();

	// Token: 0x040000C5 RID: 197
	public List<Transform> itemsInHierarchy = new List<Transform>();

	// Token: 0x040000C6 RID: 198
	public List<PoserHierarchy.SpecialState> specialStates = new List<PoserHierarchy.SpecialState>();

	// Token: 0x040000C7 RID: 199
	private global::Poser.ID m_nPoserID;

	// Token: 0x040000C8 RID: 200
	private PoserSettings m_hPoserSettings;

	// Token: 0x040000C9 RID: 201
	private Animator m_hAnimator;

	// Token: 0x040000CA RID: 202
	private int m_nAdditiveLayerIndex = -1;

	// Token: 0x040000CB RID: 203
	private int m_nExpressionLayerIndex = -1;

	// Token: 0x040000CC RID: 204
	private bool m_bAnimatorLayersPending = true;

	// Token: 0x040000CD RID: 205
	private int m_nDefaultExpressionID;

	// Token: 0x040000CE RID: 206
	private int m_nGetFromPoseExpressionID;

	// Token: 0x040000CF RID: 207
	private LimbIK m_hLeftArmIK;

	// Token: 0x040000D0 RID: 208
	private LimbIK m_hRightArmIK;

	// Token: 0x040000D1 RID: 209
	private Transform m_hHeadTransform;

	// Token: 0x040000D2 RID: 210
	private Renderer[] m_hRenderers;

	// Token: 0x040000D3 RID: 211
	private SGGradientOverlayCenterOverride[] m_hGradientOverlayOverrides;

	// Token: 0x040000D4 RID: 212
	private bool m_bJacketFlagResponderInHierarchy;

	// Token: 0x040000D5 RID: 213
	private InteractFlagResponder m_hInteractFlagResponderInSharedHierarchy;

	// Token: 0x040000D6 RID: 214
	private float m_fMoveOnBeatTime;

	// Token: 0x040000D7 RID: 215
	private List<MoveOnBeat> m_hMoveOnBeatInSharedHierarchy = new List<MoveOnBeat>();

	// Token: 0x020001DD RID: 477
	[Serializable]
	public class SpecialStateDesc
	{
		// Token: 0x04001F2A RID: 7978
		public PoserHierarchy.SpecialStateDesc.Type descType;

		// Token: 0x04001F2B RID: 7979
		public MeshFilter meshFilter;

		// Token: 0x04001F2C RID: 7980
		public Mesh replaceMesh;

		// Token: 0x04001F2D RID: 7981
		public Mesh defaultMesh;

		// Token: 0x04001F2E RID: 7982
		public RendererMaterialProperties renderMaterialProp;

		// Token: 0x04001F2F RID: 7983
		public Texture2D replaceOcclusion;

		// Token: 0x04001F30 RID: 7984
		public Texture2D defaultOcclusion;

		// Token: 0x020004DB RID: 1243
		public enum Type
		{
			// Token: 0x04002E5C RID: 11868
			Mesh,
			// Token: 0x04002E5D RID: 11869
			Occlusion
		}
	}

	// Token: 0x020001DE RID: 478
	[Serializable]
	public class SpecialState
	{
		// Token: 0x04001F31 RID: 7985
		[NonSerialized]
		public bool foldOut;

		// Token: 0x04001F32 RID: 7986
		public string stateName = string.Empty;

		// Token: 0x04001F33 RID: 7987
		public List<PoserHierarchy.SpecialStateDesc> stateDescs = new List<PoserHierarchy.SpecialStateDesc>();
	}
}
