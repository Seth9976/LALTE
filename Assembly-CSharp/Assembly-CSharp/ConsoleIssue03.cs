using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x020000CA RID: 202
public class ConsoleIssue03 : MonoBehaviour, IConsoleIssue
{
	// Token: 0x06000990 RID: 2448 RVA: 0x00043324 File Offset: 0x00041524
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

	// Token: 0x06000991 RID: 2449 RVA: 0x000433CC File Offset: 0x000415CC
	public void OnReset()
	{
		this.m_bSuspended = false;
		this.m_bIsOutOfBounds = false;
		this.m_fLastDistanceToObject = float.MaxValue;
		if (this.m_hSequencePuzzleLogic != null)
		{
			this.m_hSequencePuzzleLogic.OnReset(false);
		}
	}

	// Token: 0x06000992 RID: 2450 RVA: 0x00043404 File Offset: 0x00041604
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			ConsoleIssue03.CONSOLEISSUE03STATE consoleissue03STATE = (ConsoleIssue03.CONSOLEISSUE03STATE)objectstate;
			this.m_bSuspended = consoleissue03STATE.bSuspended;
			this.m_bIsOutOfBounds = consoleissue03STATE.bIsOutOfBounds;
			this.m_fLastDistanceToObject = consoleissue03STATE.fLastDistanceToObject;
		}
	}

	// Token: 0x06000993 RID: 2451 RVA: 0x0004344C File Offset: 0x0004164C
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		ConsoleIssue03.CONSOLEISSUE03STATE consoleissue03STATE = new ConsoleIssue03.CONSOLEISSUE03STATE();
		consoleissue03STATE.bSuspended = this.m_bSuspended;
		consoleissue03STATE.bIsOutOfBounds = this.m_bIsOutOfBounds;
		consoleissue03STATE.fLastDistanceToObject = this.m_fLastDistanceToObject;
		hSaveData.hObjectStates.Add(this, consoleissue03STATE);
	}

	// Token: 0x06000994 RID: 2452 RVA: 0x00043490 File Offset: 0x00041690
	public void OnStart()
	{
		if (this.m_bSuspended)
		{
			this.m_bSuspended = false;
			if (this.m_fLastDistanceToObject < this.standingCloseDistance)
			{
				this.m_bIsOutOfBounds = true;
				if (this.suspendTeleport != null)
				{
					SGFW.GameLogic.LevelLogic.RequestInteract(this.suspendTeleport, false);
					return;
				}
			}
		}
		else
		{
			this.OnReset();
		}
	}

	// Token: 0x06000995 RID: 2453 RVA: 0x000434EC File Offset: 0x000416EC
	public void OnSuspend()
	{
		this.m_bSuspended = true;
	}

	// Token: 0x06000996 RID: 2454 RVA: 0x000434F5 File Offset: 0x000416F5
	public void OnAnimTrigger(ConsoleLogic.ConsoleIssueAnimTrigger nAnimEvent)
	{
	}

	// Token: 0x06000997 RID: 2455 RVA: 0x000434F7 File Offset: 0x000416F7
	public bool IsDebugMenuBlocked()
	{
		return false;
	}

	// Token: 0x06000998 RID: 2456 RVA: 0x000434FA File Offset: 0x000416FA
	public Interact GetCrashInteract()
	{
		return this.m_hCrashInteract;
	}

	// Token: 0x06000999 RID: 2457 RVA: 0x00043502 File Offset: 0x00041702
	public bool IsCrashPending(Interact hInteract)
	{
		if (this.m_bIsOutOfBounds && this.m_hSequenceDoorInteracts.Contains(hInteract) && this.m_hSequencePuzzleLogic.IsSolutionPending(hInteract))
		{
			ConsoleLogic.Instance.OnIssueReproduced(this, this.m_hCrashInteract, false);
			return true;
		}
		return false;
	}

	// Token: 0x0600099A RID: 2458 RVA: 0x00043540 File Offset: 0x00041740
	public void OnUpdate(float fDeltaTime)
	{
		if (this.standingCloseObject != null)
		{
			if (!this.m_bIsOutOfBounds)
			{
				this.m_fLastDistanceToObject = (FuzzyGameState.LoreleiState.l_vPosition - this.standingCloseObject.transform.position).magnitude;
				return;
			}
			this.m_fLastDistanceToObject = float.MaxValue;
		}
	}

	// Token: 0x0600099B RID: 2459 RVA: 0x00043597 File Offset: 0x00041797
	public void OnPassiveUpdate(float fDeltaTime)
	{
	}

	// Token: 0x04000A73 RID: 2675
	[Space(10f)]
	public GameObject standingCloseObject;

	// Token: 0x04000A74 RID: 2676
	public float standingCloseDistance = 1f;

	// Token: 0x04000A75 RID: 2677
	public Interact suspendTeleport;

	// Token: 0x04000A76 RID: 2678
	private bool m_bIsOutOfBounds;

	// Token: 0x04000A77 RID: 2679
	private float m_fLastDistanceToObject = float.MaxValue;

	// Token: 0x04000A78 RID: 2680
	private SequencePuzzleLogic m_hSequencePuzzleLogic;

	// Token: 0x04000A79 RID: 2681
	private List<Interact> m_hSequenceDoorInteracts = new List<Interact>();

	// Token: 0x04000A7A RID: 2682
	private bool m_bSuspended;

	// Token: 0x04000A7B RID: 2683
	private Interact m_hCrashInteract;

	// Token: 0x020002D0 RID: 720
	public class CONSOLEISSUE03STATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001CCA RID: 7370 RVA: 0x000E8F1D File Offset: 0x000E711D
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.bSuspended = hBinaryReader.ReadBoolean();
			this.bIsOutOfBounds = hBinaryReader.ReadBoolean();
			this.fLastDistanceToObject = hBinaryReader.ReadSingle();
		}

		// Token: 0x06001CCB RID: 7371 RVA: 0x000E8F43 File Offset: 0x000E7143
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.bSuspended);
			hBinaryWriter.Write(this.bIsOutOfBounds);
			hBinaryWriter.Write(this.fLastDistanceToObject);
		}

		// Token: 0x04002427 RID: 9255
		public bool bSuspended;

		// Token: 0x04002428 RID: 9256
		public bool bIsOutOfBounds;

		// Token: 0x04002429 RID: 9257
		public float fLastDistanceToObject = float.MaxValue;
	}
}
