using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x020000CD RID: 205
public class ConsoleIssue06 : MonoBehaviour, IConsoleIssue
{
	// Token: 0x060009B8 RID: 2488 RVA: 0x00043CCC File Offset: 0x00041ECC
	public void Init()
	{
		this.m_hCrashInteract = base.GetComponent<Interact>();
		this.m_hSequencePuzzleLogic = base.GetComponent<SequencePuzzleLogic>();
		if (this.m_hSequencePuzzleLogic != null && this.m_hSequencePuzzleLogic.sequenceRooms.Count == 1)
		{
			for (int i = 0; i < this.m_hSequencePuzzleLogic.sequenceRooms[0].sequenceDoors.Count; i++)
			{
				SequencePuzzleLogic.SequenceDoor sequenceDoor = this.m_hSequencePuzzleLogic.sequenceRooms[0].sequenceDoors[i];
				if (sequenceDoor.doorInteract != null)
				{
					this.m_hSequenceDoorInteracts.Add(sequenceDoor.doorInteract);
				}
			}
			if (this.m_hSequencePuzzleLogic.solvedInteract != null)
			{
				Interact solvedInteract = this.m_hSequencePuzzleLogic.solvedInteract;
				solvedInteract.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(solvedInteract.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
			}
		}
	}

	// Token: 0x060009B9 RID: 2489 RVA: 0x00043DB9 File Offset: 0x00041FB9
	public void OnReset()
	{
		this.m_bSuspended = false;
		if (this.m_hSequencePuzzleLogic != null)
		{
			this.m_hSequencePuzzleLogic.OnReset(false);
		}
	}

	// Token: 0x060009BA RID: 2490 RVA: 0x00043DDC File Offset: 0x00041FDC
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			ConsoleIssue06.CONSOLEISSUE06STATE consoleissue06STATE = (ConsoleIssue06.CONSOLEISSUE06STATE)objectstate;
			this.m_bSuspended = consoleissue06STATE.bSuspended;
		}
	}

	// Token: 0x060009BB RID: 2491 RVA: 0x00043E0C File Offset: 0x0004200C
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		ConsoleIssue06.CONSOLEISSUE06STATE consoleissue06STATE = new ConsoleIssue06.CONSOLEISSUE06STATE();
		consoleissue06STATE.bSuspended = this.m_bSuspended;
		hSaveData.hObjectStates.Add(this, consoleissue06STATE);
	}

	// Token: 0x060009BC RID: 2492 RVA: 0x00043E38 File Offset: 0x00042038
	public void OnStart()
	{
		if (this.m_bSuspended)
		{
			this.m_bSuspended = false;
			return;
		}
		this.OnReset();
	}

	// Token: 0x060009BD RID: 2493 RVA: 0x00043E50 File Offset: 0x00042050
	public void OnSuspend()
	{
		this.m_bSuspended = true;
	}

	// Token: 0x060009BE RID: 2494 RVA: 0x00043E59 File Offset: 0x00042059
	public void OnAnimTrigger(ConsoleLogic.ConsoleIssueAnimTrigger nAnimEvent)
	{
	}

	// Token: 0x060009BF RID: 2495 RVA: 0x00043E5B File Offset: 0x0004205B
	public bool IsDebugMenuBlocked()
	{
		return false;
	}

	// Token: 0x060009C0 RID: 2496 RVA: 0x00043E5E File Offset: 0x0004205E
	public Interact GetCrashInteract()
	{
		return this.m_hCrashInteract;
	}

	// Token: 0x060009C1 RID: 2497 RVA: 0x00043E66 File Offset: 0x00042066
	public bool IsCrashPending(Interact hInteract)
	{
		if (this.m_hSequenceDoorInteracts.Contains(hInteract) && this.m_hSequencePuzzleLogic.IsSolutionPending(hInteract))
		{
			SGFW.GameLogic.LevelLogic.RequestInteract(this.m_hSequencePuzzleLogic.solvedInteract, false);
			return true;
		}
		return false;
	}

	// Token: 0x060009C2 RID: 2498 RVA: 0x00043EA2 File Offset: 0x000420A2
	private void OnInteractComplete(Interact hInteract)
	{
		if (this.m_hSequencePuzzleLogic != null && this.m_hSequencePuzzleLogic.solvedInteract == hInteract)
		{
			ConsoleLogic.Instance.OnIssueReproduced(this, this.m_hCrashInteract, true);
		}
	}

	// Token: 0x060009C3 RID: 2499 RVA: 0x00043ED7 File Offset: 0x000420D7
	public void OnUpdate(float fDeltaTime)
	{
	}

	// Token: 0x060009C4 RID: 2500 RVA: 0x00043ED9 File Offset: 0x000420D9
	public void OnPassiveUpdate(float fDeltaTime)
	{
	}

	// Token: 0x04000A8A RID: 2698
	private SequencePuzzleLogic m_hSequencePuzzleLogic;

	// Token: 0x04000A8B RID: 2699
	private List<Interact> m_hSequenceDoorInteracts = new List<Interact>();

	// Token: 0x04000A8C RID: 2700
	private bool m_bSuspended;

	// Token: 0x04000A8D RID: 2701
	private Interact m_hCrashInteract;

	// Token: 0x020002D3 RID: 723
	public class CONSOLEISSUE06STATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001CD3 RID: 7379 RVA: 0x000E9054 File Offset: 0x000E7254
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.bSuspended = hBinaryReader.ReadBoolean();
		}

		// Token: 0x06001CD4 RID: 7380 RVA: 0x000E9062 File Offset: 0x000E7262
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.bSuspended);
		}

		// Token: 0x04002432 RID: 9266
		public bool bSuspended;
	}
}
