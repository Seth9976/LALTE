using System;
using System.IO;
using UnityEngine;

// Token: 0x020000C8 RID: 200
public class ConsoleIssue01 : MonoBehaviour, IConsoleIssue
{
	// Token: 0x06000976 RID: 2422 RVA: 0x00042D32 File Offset: 0x00040F32
	public void Init()
	{
		this.m_hCrashInteract = base.GetComponent<Interact>();
	}

	// Token: 0x06000977 RID: 2423 RVA: 0x00042D40 File Offset: 0x00040F40
	public void OnReset()
	{
		this.m_bSuspended = false;
		this.m_nGlitchRepeatCount = 0;
		this.m_bInsideGlitchCollider = false;
	}

	// Token: 0x06000978 RID: 2424 RVA: 0x00042D58 File Offset: 0x00040F58
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			ConsoleIssue01.CONSOLEISSUE01STATE consoleissue01STATE = (ConsoleIssue01.CONSOLEISSUE01STATE)objectstate;
			this.m_bSuspended = consoleissue01STATE.bSuspended;
			this.m_nGlitchRepeatCount = consoleissue01STATE.nGlitchRepeatCount;
			this.m_bInsideGlitchCollider = consoleissue01STATE.bInsideGlitchCollider;
		}
	}

	// Token: 0x06000979 RID: 2425 RVA: 0x00042DA0 File Offset: 0x00040FA0
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		ConsoleIssue01.CONSOLEISSUE01STATE consoleissue01STATE = new ConsoleIssue01.CONSOLEISSUE01STATE();
		consoleissue01STATE.bSuspended = this.m_bSuspended;
		consoleissue01STATE.nGlitchRepeatCount = this.m_nGlitchRepeatCount;
		consoleissue01STATE.bInsideGlitchCollider = this.m_bInsideGlitchCollider;
		hSaveData.hObjectStates.Add(this, consoleissue01STATE);
	}

	// Token: 0x0600097A RID: 2426 RVA: 0x00042DE4 File Offset: 0x00040FE4
	public void OnStart()
	{
		if (this.m_bSuspended)
		{
			this.m_bSuspended = false;
			return;
		}
		this.OnReset();
	}

	// Token: 0x0600097B RID: 2427 RVA: 0x00042DFC File Offset: 0x00040FFC
	public void OnSuspend()
	{
		this.m_bSuspended = true;
	}

	// Token: 0x0600097C RID: 2428 RVA: 0x00042E05 File Offset: 0x00041005
	public void OnAnimTrigger(ConsoleLogic.ConsoleIssueAnimTrigger nAnimEvent)
	{
		if (nAnimEvent == ConsoleLogic.ConsoleIssueAnimTrigger.LoreleiBindPoseEnd && this.bindPoseEndTransition != null)
		{
			SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.bindPoseEndTransition, FuzzyTransition.TransitionType.Generic, 0f);
		}
	}

	// Token: 0x0600097D RID: 2429 RVA: 0x00042E34 File Offset: 0x00041034
	public bool IsDebugMenuBlocked()
	{
		return false;
	}

	// Token: 0x0600097E RID: 2430 RVA: 0x00042E37 File Offset: 0x00041037
	public Interact GetCrashInteract()
	{
		return this.m_hCrashInteract;
	}

	// Token: 0x0600097F RID: 2431 RVA: 0x00042E3F File Offset: 0x0004103F
	public bool IsCrashPending(Interact hInteract)
	{
		return false;
	}

	// Token: 0x06000980 RID: 2432 RVA: 0x00042E44 File Offset: 0x00041044
	public void OnUpdate(float fDeltaTime)
	{
		if (this.glitchCollider != null)
		{
			if (this.glitchCollider.bounds.Contains(FuzzyGameState.LoreleiState.l_vCenterPosition))
			{
				if (!this.m_bInsideGlitchCollider && this.glitchTeleport != null && Mathf.Abs(Vector3.SignedAngle(this.glitchCollider.transform.forward, FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetLastFrameMoveDelta().normalized, Vector3.up)) < 89f)
				{
					if (this.m_nGlitchRepeatCount < this.maxGlitchesBeforeCrash)
					{
						this.m_nGlitchRepeatCount++;
						SGFW.GameLogic.LevelLogic.RequestInteract(this.glitchTeleport, false);
					}
					else
					{
						ConsoleLogic.Instance.OnIssueReproduced(this, this.m_hCrashInteract, false);
					}
				}
				this.m_bInsideGlitchCollider = true;
				return;
			}
			this.m_bInsideGlitchCollider = false;
		}
	}

	// Token: 0x06000981 RID: 2433 RVA: 0x00042F25 File Offset: 0x00041125
	public void OnPassiveUpdate(float fDeltaTime)
	{
	}

	// Token: 0x04000A60 RID: 2656
	public BoxCollider glitchCollider;

	// Token: 0x04000A61 RID: 2657
	public Interact glitchTeleport;

	// Token: 0x04000A62 RID: 2658
	public int maxGlitchesBeforeCrash = 4;

	// Token: 0x04000A63 RID: 2659
	[Space(10f)]
	public TransitionSettings bindPoseEndTransition;

	// Token: 0x04000A64 RID: 2660
	private int m_nGlitchRepeatCount;

	// Token: 0x04000A65 RID: 2661
	private bool m_bInsideGlitchCollider;

	// Token: 0x04000A66 RID: 2662
	private bool m_bSuspended;

	// Token: 0x04000A67 RID: 2663
	private Interact m_hCrashInteract;

	// Token: 0x020002CE RID: 718
	public class CONSOLEISSUE01STATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001CC4 RID: 7364 RVA: 0x000E8DFA File Offset: 0x000E6FFA
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.bSuspended = hBinaryReader.ReadBoolean();
			this.nGlitchRepeatCount = hBinaryReader.ReadInt32();
			this.bInsideGlitchCollider = hBinaryReader.ReadBoolean();
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x000E8E20 File Offset: 0x000E7020
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.bSuspended);
			hBinaryWriter.Write(this.nGlitchRepeatCount);
			hBinaryWriter.Write(this.bInsideGlitchCollider);
		}

		// Token: 0x0400241D RID: 9245
		public bool bSuspended;

		// Token: 0x0400241E RID: 9246
		public int nGlitchRepeatCount;

		// Token: 0x0400241F RID: 9247
		public bool bInsideGlitchCollider;
	}
}
