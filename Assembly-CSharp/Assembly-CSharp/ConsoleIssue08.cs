using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x020000CF RID: 207
public class ConsoleIssue08 : MonoBehaviour, IConsoleIssue
{
	// Token: 0x060009D4 RID: 2516 RVA: 0x00044124 File Offset: 0x00042324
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
		}
	}

	// Token: 0x060009D5 RID: 2517 RVA: 0x000441CC File Offset: 0x000423CC
	public void OnReset()
	{
		this.m_bSuspended = false;
		if (this.m_hSequencePuzzleLogic != null)
		{
			this.m_hSequencePuzzleLogic.OnReset(false);
		}
	}

	// Token: 0x060009D6 RID: 2518 RVA: 0x000441F0 File Offset: 0x000423F0
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			ConsoleIssue08.CONSOLEISSUE08STATE consoleissue08STATE = (ConsoleIssue08.CONSOLEISSUE08STATE)objectstate;
			this.m_bSuspended = consoleissue08STATE.bSuspended;
		}
	}

	// Token: 0x060009D7 RID: 2519 RVA: 0x00044220 File Offset: 0x00042420
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		ConsoleIssue08.CONSOLEISSUE08STATE consoleissue08STATE = new ConsoleIssue08.CONSOLEISSUE08STATE();
		consoleissue08STATE.bSuspended = this.m_bSuspended;
		hSaveData.hObjectStates.Add(this, consoleissue08STATE);
	}

	// Token: 0x060009D8 RID: 2520 RVA: 0x0004424C File Offset: 0x0004244C
	public void OnStart()
	{
		if (this.m_bSuspended)
		{
			this.m_bSuspended = false;
			return;
		}
		this.OnReset();
	}

	// Token: 0x060009D9 RID: 2521 RVA: 0x00044264 File Offset: 0x00042464
	public void OnSuspend()
	{
		this.m_bSuspended = true;
	}

	// Token: 0x060009DA RID: 2522 RVA: 0x0004426D File Offset: 0x0004246D
	public void OnAnimTrigger(ConsoleLogic.ConsoleIssueAnimTrigger nAnimEvent)
	{
	}

	// Token: 0x060009DB RID: 2523 RVA: 0x0004426F File Offset: 0x0004246F
	public bool IsDebugMenuBlocked()
	{
		return false;
	}

	// Token: 0x060009DC RID: 2524 RVA: 0x00044272 File Offset: 0x00042472
	public Interact GetCrashInteract()
	{
		return this.m_hCrashInteract;
	}

	// Token: 0x060009DD RID: 2525 RVA: 0x0004427A File Offset: 0x0004247A
	public bool IsCrashPending(Interact hInteract)
	{
		if (this.m_hSequenceDoorInteracts.Contains(hInteract) && this.m_hSequencePuzzleLogic.IsSolutionPending(hInteract))
		{
			ConsoleLogic.Instance.OnIssueReproduced(this, this.m_hCrashInteract, false);
			return true;
		}
		return false;
	}

	// Token: 0x060009DE RID: 2526 RVA: 0x000442AD File Offset: 0x000424AD
	public void OnUpdate(float fDeltaTime)
	{
	}

	// Token: 0x060009DF RID: 2527 RVA: 0x000442AF File Offset: 0x000424AF
	public void OnPassiveUpdate(float fDeltaTime)
	{
	}

	// Token: 0x04000A96 RID: 2710
	private SequencePuzzleLogic m_hSequencePuzzleLogic;

	// Token: 0x04000A97 RID: 2711
	private List<Interact> m_hSequenceDoorInteracts = new List<Interact>();

	// Token: 0x04000A98 RID: 2712
	private bool m_bSuspended;

	// Token: 0x04000A99 RID: 2713
	private Interact m_hCrashInteract;

	// Token: 0x020002D5 RID: 725
	public class CONSOLEISSUE08STATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001CD9 RID: 7385 RVA: 0x000E90D7 File Offset: 0x000E72D7
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.bSuspended = hBinaryReader.ReadBoolean();
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x000E90E5 File Offset: 0x000E72E5
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.bSuspended);
		}

		// Token: 0x04002436 RID: 9270
		public bool bSuspended;
	}
}
