using System;
using System.IO;
using UnityEngine;

// Token: 0x020000C9 RID: 201
public class ConsoleIssue02 : MonoBehaviour, IConsoleIssue
{
	// Token: 0x06000983 RID: 2435 RVA: 0x00042F36 File Offset: 0x00041136
	public void Init()
	{
		this.m_hCrashInteract = base.GetComponent<Interact>();
		if (this.poserFlipped != null)
		{
			this.m_hPoserFlippedCollider = this.poserFlipped.GetComponent<BoxCollider>();
		}
	}

	// Token: 0x06000984 RID: 2436 RVA: 0x00042F64 File Offset: 0x00041164
	public void OnReset()
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		this.m_bSuspended = false;
		this.m_bIsPoserFlipped = false;
		this.m_fTotalTurnDegrees = 0f;
		this.m_bPoserFlippedCancelHighlight = false;
		if (this.poserNormal != null)
		{
			this.poserNormal.gameObject.SetActive(true);
		}
		if (this.poserFlipped != null)
		{
			this.poserFlipped.gameObject.SetActive(false);
		}
		if (this.m_hPoserFlippedCollider != null)
		{
			this.m_hPoserFlippedCollider.enabled = false;
		}
	}

	// Token: 0x06000985 RID: 2437 RVA: 0x00042FF4 File Offset: 0x000411F4
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			ConsoleIssue02.CONSOLEISSUE02STATE consoleissue02STATE = (ConsoleIssue02.CONSOLEISSUE02STATE)objectstate;
			this.m_bSuspended = consoleissue02STATE.bSuspended;
			this.m_bIsPoserFlipped = consoleissue02STATE.bIsPoserFlipped;
			this.m_fTotalTurnDegrees = consoleissue02STATE.fTotalTurnDegrees;
			this.m_bPoserFlippedCancelHighlight = consoleissue02STATE.bPoserFlippedCancelHighlight;
			if (this.poserNormal != null)
			{
				this.poserNormal.gameObject.SetActive(consoleissue02STATE.bPoserNormalActive);
			}
			if (this.poserFlipped != null)
			{
				this.poserFlipped.gameObject.SetActive(consoleissue02STATE.bPoserFlippedActive);
			}
			if (this.m_hPoserFlippedCollider != null)
			{
				this.m_hPoserFlippedCollider.enabled = consoleissue02STATE.bPoserFlippedColliderEnabled;
			}
		}
	}

	// Token: 0x06000986 RID: 2438 RVA: 0x000430B4 File Offset: 0x000412B4
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		ConsoleIssue02.CONSOLEISSUE02STATE consoleissue02STATE = new ConsoleIssue02.CONSOLEISSUE02STATE();
		consoleissue02STATE.bSuspended = this.m_bSuspended;
		consoleissue02STATE.bIsPoserFlipped = this.m_bIsPoserFlipped;
		consoleissue02STATE.fTotalTurnDegrees = this.m_fTotalTurnDegrees;
		consoleissue02STATE.bPoserFlippedCancelHighlight = this.m_bPoserFlippedCancelHighlight;
		consoleissue02STATE.bPoserNormalActive = this.poserNormal != null && this.poserNormal.gameObject.activeSelf;
		consoleissue02STATE.bPoserFlippedActive = this.poserFlipped != null && this.poserFlipped.gameObject.activeSelf;
		consoleissue02STATE.bPoserFlippedColliderEnabled = this.m_hPoserFlippedCollider != null && this.m_hPoserFlippedCollider.enabled;
		hSaveData.hObjectStates.Add(this, consoleissue02STATE);
	}

	// Token: 0x06000987 RID: 2439 RVA: 0x00043174 File Offset: 0x00041374
	public void OnStart()
	{
		if (this.m_bSuspended)
		{
			this.m_bSuspended = false;
			return;
		}
		this.OnReset();
	}

	// Token: 0x06000988 RID: 2440 RVA: 0x0004318C File Offset: 0x0004138C
	public void OnSuspend()
	{
		this.m_bSuspended = true;
	}

	// Token: 0x06000989 RID: 2441 RVA: 0x00043195 File Offset: 0x00041395
	public void OnAnimTrigger(ConsoleLogic.ConsoleIssueAnimTrigger nAnimEvent)
	{
	}

	// Token: 0x0600098A RID: 2442 RVA: 0x00043197 File Offset: 0x00041397
	public bool IsDebugMenuBlocked()
	{
		return false;
	}

	// Token: 0x0600098B RID: 2443 RVA: 0x0004319A File Offset: 0x0004139A
	public Interact GetCrashInteract()
	{
		return this.m_hCrashInteract;
	}

	// Token: 0x0600098C RID: 2444 RVA: 0x000431A2 File Offset: 0x000413A2
	public bool IsCrashPending(Interact hInteract)
	{
		if (hInteract == this.poserFlipped && this.m_bIsPoserFlipped)
		{
			ConsoleLogic.Instance.OnIssueReproduced(this, this.m_hCrashInteract, false);
			return true;
		}
		return false;
	}

	// Token: 0x0600098D RID: 2445 RVA: 0x000431D0 File Offset: 0x000413D0
	public void OnUpdate(float fDeltaTime)
	{
		if (!this.m_bIsPoserFlipped)
		{
			if (!(this.poserNormal != null) || (FuzzyGameState.LoreleiState.l_vPosition - this.poserNormal.transform.position).magnitude >= this.standingCloseDistance)
			{
				this.m_fTotalTurnDegrees = 0f;
				return;
			}
			if (!FuzzyGameState.LoreleiState.l_bIsMoving)
			{
				this.m_fTotalTurnDegrees += FuzzyGameState.LoreleiState.l_hLoreleiInstance.GetLastFrameRotationVelocity() * fDeltaTime;
			}
			else
			{
				this.m_fTotalTurnDegrees = 0f;
			}
			if (Mathf.Abs(this.m_fTotalTurnDegrees) > (float)this.turnLapsBeforeFlip * 360f)
			{
				this.m_bIsPoserFlipped = true;
				this.m_bPoserFlippedCancelHighlight = true;
				if (this.poserNormal != null)
				{
					this.poserNormal.gameObject.SetActive(false);
				}
				if (this.poserFlipped != null)
				{
					this.poserFlipped.gameObject.SetActive(true);
				}
				SGFW.GameLogic.LevelLogic.RequestInteract(this.interactWhenFlipped, false);
				return;
			}
		}
		else if (this.m_bPoserFlippedCancelHighlight)
		{
			this.m_bPoserFlippedCancelHighlight = false;
			if (this.m_hPoserFlippedCollider != null)
			{
				this.m_hPoserFlippedCollider.enabled = true;
			}
		}
	}

	// Token: 0x0600098E RID: 2446 RVA: 0x00043308 File Offset: 0x00041508
	public void OnPassiveUpdate(float fDeltaTime)
	{
	}

	// Token: 0x04000A68 RID: 2664
	[Space(10f)]
	public Interact poserNormal;

	// Token: 0x04000A69 RID: 2665
	public Interact poserFlipped;

	// Token: 0x04000A6A RID: 2666
	public float standingCloseDistance = 1f;

	// Token: 0x04000A6B RID: 2667
	public int turnLapsBeforeFlip = 4;

	// Token: 0x04000A6C RID: 2668
	public Interact interactWhenFlipped;

	// Token: 0x04000A6D RID: 2669
	private bool m_bIsPoserFlipped;

	// Token: 0x04000A6E RID: 2670
	private bool m_bPoserFlippedCancelHighlight;

	// Token: 0x04000A6F RID: 2671
	private float m_fTotalTurnDegrees;

	// Token: 0x04000A70 RID: 2672
	private BoxCollider m_hPoserFlippedCollider;

	// Token: 0x04000A71 RID: 2673
	private bool m_bSuspended;

	// Token: 0x04000A72 RID: 2674
	private Interact m_hCrashInteract;

	// Token: 0x020002CF RID: 719
	public class CONSOLEISSUE02STATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001CC7 RID: 7367 RVA: 0x000E8E50 File Offset: 0x000E7050
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.bSuspended = hBinaryReader.ReadBoolean();
			this.bIsPoserFlipped = hBinaryReader.ReadBoolean();
			this.fTotalTurnDegrees = hBinaryReader.ReadSingle();
			this.bPoserFlippedCancelHighlight = hBinaryReader.ReadBoolean();
			this.bPoserNormalActive = hBinaryReader.ReadBoolean();
			this.bPoserFlippedActive = hBinaryReader.ReadBoolean();
			this.bPoserFlippedColliderEnabled = hBinaryReader.ReadBoolean();
		}

		// Token: 0x06001CC8 RID: 7368 RVA: 0x000E8EB4 File Offset: 0x000E70B4
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.bSuspended);
			hBinaryWriter.Write(this.bIsPoserFlipped);
			hBinaryWriter.Write(this.fTotalTurnDegrees);
			hBinaryWriter.Write(this.bPoserFlippedCancelHighlight);
			hBinaryWriter.Write(this.bPoserNormalActive);
			hBinaryWriter.Write(this.bPoserFlippedActive);
			hBinaryWriter.Write(this.bPoserFlippedColliderEnabled);
		}

		// Token: 0x04002420 RID: 9248
		public bool bSuspended;

		// Token: 0x04002421 RID: 9249
		public bool bIsPoserFlipped;

		// Token: 0x04002422 RID: 9250
		public float fTotalTurnDegrees;

		// Token: 0x04002423 RID: 9251
		public bool bPoserFlippedCancelHighlight;

		// Token: 0x04002424 RID: 9252
		public bool bPoserNormalActive;

		// Token: 0x04002425 RID: 9253
		public bool bPoserFlippedActive;

		// Token: 0x04002426 RID: 9254
		public bool bPoserFlippedColliderEnabled;
	}
}
