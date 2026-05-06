using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000013 RID: 19
public class NPC : MonoBehaviour
{
	// Token: 0x06000090 RID: 144 RVA: 0x0000405C File Offset: 0x0000225C
	public virtual void Init()
	{
		base.useGUILayout = false;
		this.m_hTransform = base.transform;
		this.m_hCharacterController = base.gameObject.GetComponent<CharacterController>();
		if (this.m_hCharacterController == null)
		{
			this.m_hCharacterController = base.gameObject.AddComponent<CharacterController>();
			this.m_hCharacterController.center = new Vector3(0f, 0.85f, 0f);
			this.m_hCharacterController.radius = 0.25f;
			this.m_hCharacterController.height = 1.7f;
			this.m_hCharacterController.slopeLimit = 90f;
			this.m_hCharacterController.stepOffset = 0.2f;
		}
		this.m_hCharacterController.skinWidth = this.m_hCharacterController.radius / 10f;
		GameObject gameObject = SGFW.GameUtils.GameObjectHelpers.FindChildInGameObject(base.gameObject, "Head", true);
		if (gameObject != null)
		{
			this.m_hHeadTransform = gameObject.transform;
		}
		this.m_hAnimator = base.GetComponentInChildren<Animator>(true);
		this.m_hAnimEventHandler = base.GetComponentInChildren<NPCAnimHandler>(true);
		this.m_nCurrentVisualMode = CharacterVisualMode.Mode.Normal;
		this.m_hVisualModeScript = base.GetComponentInChildren<CharacterVisualMode>(true);
		this.m_hVisualModeScript.ApplyMode(this.m_nCurrentVisualMode);
	}

	// Token: 0x06000091 RID: 145 RVA: 0x0000418D File Offset: 0x0000238D
	public virtual void OnInitComplete()
	{
	}

	// Token: 0x06000092 RID: 146 RVA: 0x0000418F File Offset: 0x0000238F
	public virtual void OnReset()
	{
		this.m_nHideMeshFlags = NPC.HideFlag.None;
		this.UpdateVisibilityState(true);
	}

	// Token: 0x06000093 RID: 147 RVA: 0x0000419F File Offset: 0x0000239F
	public virtual void OnGameOver()
	{
	}

	// Token: 0x06000094 RID: 148 RVA: 0x000041A1 File Offset: 0x000023A1
	public void SetVisible(bool bValue)
	{
		if (bValue)
		{
			this.m_nHideMeshFlags &= (NPC.HideFlag)(-3);
			return;
		}
		this.m_nHideMeshFlags |= NPC.HideFlag.External;
	}

	// Token: 0x06000095 RID: 149 RVA: 0x000041C4 File Offset: 0x000023C4
	public Transform GetTransform()
	{
		return this.m_hTransform;
	}

	// Token: 0x06000096 RID: 150 RVA: 0x000041CC File Offset: 0x000023CC
	public Transform GetHeadTransform()
	{
		return this.m_hHeadTransform;
	}

	// Token: 0x06000097 RID: 151 RVA: 0x000041D4 File Offset: 0x000023D4
	public CharacterController GetCharacterController()
	{
		return this.m_hCharacterController;
	}

	// Token: 0x06000098 RID: 152 RVA: 0x000041DC File Offset: 0x000023DC
	public virtual void OnCameraZoneStateChange()
	{
	}

	// Token: 0x06000099 RID: 153 RVA: 0x000041DE File Offset: 0x000023DE
	public virtual void OnInteractBegin()
	{
	}

	// Token: 0x0600009A RID: 154 RVA: 0x000041E0 File Offset: 0x000023E0
	public virtual void OnInteractComplete(Interact hInteract, Interact.CompleteStatus nStatus)
	{
	}

	// Token: 0x0600009B RID: 155 RVA: 0x000041E2 File Offset: 0x000023E2
	public virtual void OnInteractFlagsChanged(HashSet<string> hFlagsAdded, HashSet<string> hFlagsRemoved)
	{
	}

	// Token: 0x0600009C RID: 156 RVA: 0x000041E4 File Offset: 0x000023E4
	public virtual void OnUpdate(float fDeltaTime)
	{
		if (this.m_hAnimEventHandler != null)
		{
			this.m_hAnimEventHandler.ProcessQueue(1f);
		}
	}

	// Token: 0x0600009D RID: 157 RVA: 0x00004205 File Offset: 0x00002405
	public virtual void OnPassiveUpdate(float fDeltaTime)
	{
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00004207 File Offset: 0x00002407
	public virtual void ApplyRenderSpecific(float fDeltaTime)
	{
		this.UpdateVisibilityState(false);
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00004210 File Offset: 0x00002410
	protected virtual void UpdateVisibilityState(bool bForce = false)
	{
		Cutscene.Character characterFromNPCID = NPC.GetCharacterFromNPCID(this.npcID);
		if (CutsceneHandler.Instance.GetCharacterVisibility(characterFromNPCID))
		{
			this.m_nHideMeshFlags &= (NPC.HideFlag)(-2);
		}
		else
		{
			this.m_nHideMeshFlags |= NPC.HideFlag.Cutscene;
		}
		CharacterVisualMode.Mode mode;
		if (InteractHandler.Instance.GetCharacterVisibility(characterFromNPCID, out mode))
		{
			this.m_nHideMeshFlags &= (NPC.HideFlag)(-5);
		}
		else
		{
			this.m_nHideMeshFlags |= NPC.HideFlag.Interact;
		}
		bool flag = this.m_nHideMeshFlags == NPC.HideFlag.None;
		if (this.m_bIsMeshVisible != flag || bForce)
		{
			this.m_bIsMeshVisible = flag;
			if (this.m_bIsMeshVisible)
			{
				this.m_hVisualModeScript.ApplyMode(this.m_nCurrentVisualMode);
				return;
			}
			this.m_hVisualModeScript.HideAll();
		}
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x000042C9 File Offset: 0x000024C9
	public virtual void RequestVisualMode(CharacterVisualMode.Mode nRequestedVisualMode)
	{
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x000042CB File Offset: 0x000024CB
	public static Cutscene.Character GetCharacterFromNPCID(NPC.NPCID nNpcID)
	{
		if (nNpcID == NPC.NPCID.Renzo)
		{
			return Cutscene.Character.Renzo;
		}
		if (nNpcID == NPC.NPCID.Rudi)
		{
			return Cutscene.Character.Rudi;
		}
		return Cutscene.Character.None;
	}

	// Token: 0x04000075 RID: 117
	public NPC.NPCID npcID;

	// Token: 0x04000076 RID: 118
	protected Transform m_hTransform;

	// Token: 0x04000077 RID: 119
	protected Transform m_hHeadTransform;

	// Token: 0x04000078 RID: 120
	protected CharacterController m_hCharacterController;

	// Token: 0x04000079 RID: 121
	protected NPC.HideFlag m_nHideMeshFlags;

	// Token: 0x0400007A RID: 122
	protected bool m_bIsMeshVisible = true;

	// Token: 0x0400007B RID: 123
	protected CharacterVisualMode m_hVisualModeScript;

	// Token: 0x0400007C RID: 124
	protected CharacterVisualMode.Mode m_nCurrentVisualMode;

	// Token: 0x0400007D RID: 125
	protected Animator m_hAnimator;

	// Token: 0x0400007E RID: 126
	protected NPCAnimHandler m_hAnimEventHandler;

	// Token: 0x020001D4 RID: 468
	public enum NPCID
	{
		// Token: 0x04001F09 RID: 7945
		Unknown,
		// Token: 0x04001F0A RID: 7946
		Renzo,
		// Token: 0x04001F0B RID: 7947
		Rudi
	}

	// Token: 0x020001D5 RID: 469
	protected enum HideFlag
	{
		// Token: 0x04001F0D RID: 7949
		None,
		// Token: 0x04001F0E RID: 7950
		Cutscene,
		// Token: 0x04001F0F RID: 7951
		External,
		// Token: 0x04001F10 RID: 7952
		Interact = 4
	}
}
