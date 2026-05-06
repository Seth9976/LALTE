using System;
using System.IO;
using UnityEngine;

// Token: 0x020000CC RID: 204
public class ConsoleIssue05 : MonoBehaviour, IConsoleIssue
{
	// Token: 0x060009AB RID: 2475 RVA: 0x0004390C File Offset: 0x00041B0C
	public void Init()
	{
		this.m_hCrashInteract = base.GetComponent<Interact>();
	}

	// Token: 0x060009AC RID: 2476 RVA: 0x0004391C File Offset: 0x00041B1C
	public void OnReset()
	{
		this.m_bSuspended = false;
		this.m_bOppositeDirectionFulfilled = false;
		if (this.renatePointing != null)
		{
			this.renatePointing.SetActive(true);
		}
		if (this.renateCorrupt != null)
		{
			this.renateCorrupt.SetActive(false);
		}
		if (this.triggerCrashInteract != null)
		{
			this.triggerCrashInteract.gameObject.SetActive(false);
		}
	}

	// Token: 0x060009AD RID: 2477 RVA: 0x0004398C File Offset: 0x00041B8C
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			ConsoleIssue05.CONSOLEISSUE05STATE consoleissue05STATE = (ConsoleIssue05.CONSOLEISSUE05STATE)objectstate;
			this.m_bSuspended = consoleissue05STATE.bSuspended;
			this.m_bOppositeDirectionFulfilled = consoleissue05STATE.bOppositeDirectionFulfilled;
			if (this.renatePointing != null)
			{
				this.renatePointing.SetActive(consoleissue05STATE.bRenatePointingActive);
			}
			if (this.renateCorrupt != null)
			{
				this.renateCorrupt.SetActive(consoleissue05STATE.bRenateCorruptActive);
			}
			if (this.triggerCrashInteract != null)
			{
				this.triggerCrashInteract.gameObject.SetActive(consoleissue05STATE.bTriggerCrashInteractActive);
			}
		}
	}

	// Token: 0x060009AE RID: 2478 RVA: 0x00043A30 File Offset: 0x00041C30
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		ConsoleIssue05.CONSOLEISSUE05STATE consoleissue05STATE = new ConsoleIssue05.CONSOLEISSUE05STATE();
		consoleissue05STATE.bSuspended = this.m_bSuspended;
		consoleissue05STATE.bOppositeDirectionFulfilled = this.m_bOppositeDirectionFulfilled;
		consoleissue05STATE.bRenatePointingActive = this.renatePointing != null && this.renatePointing.activeSelf;
		consoleissue05STATE.bRenateCorruptActive = this.renateCorrupt != null && this.renateCorrupt.activeSelf;
		consoleissue05STATE.bTriggerCrashInteractActive = this.triggerCrashInteract != null && this.triggerCrashInteract.gameObject.activeSelf;
		hSaveData.hObjectStates.Add(this, consoleissue05STATE);
	}

	// Token: 0x060009AF RID: 2479 RVA: 0x00043AD3 File Offset: 0x00041CD3
	public void OnStart()
	{
		if (this.m_bSuspended)
		{
			this.m_bSuspended = false;
			return;
		}
		this.OnReset();
	}

	// Token: 0x060009B0 RID: 2480 RVA: 0x00043AEB File Offset: 0x00041CEB
	public void OnSuspend()
	{
		this.m_bSuspended = true;
	}

	// Token: 0x060009B1 RID: 2481 RVA: 0x00043AF4 File Offset: 0x00041CF4
	public void OnAnimTrigger(ConsoleLogic.ConsoleIssueAnimTrigger nAnimEvent)
	{
		if (nAnimEvent == ConsoleLogic.ConsoleIssueAnimTrigger.RenateCorruptLoop && this.corruptLoopTransition != null)
		{
			SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.corruptLoopTransition, FuzzyTransition.TransitionType.Generic, 0f);
		}
	}

	// Token: 0x060009B2 RID: 2482 RVA: 0x00043B24 File Offset: 0x00041D24
	public bool IsDebugMenuBlocked()
	{
		return this.renatePointing != null && (FuzzyGameState.LoreleiState.l_vPosition - this.renatePointing.transform.position).magnitude < this.standingCloseDistance;
	}

	// Token: 0x060009B3 RID: 2483 RVA: 0x00043B6B File Offset: 0x00041D6B
	public Interact GetCrashInteract()
	{
		return this.m_hCrashInteract;
	}

	// Token: 0x060009B4 RID: 2484 RVA: 0x00043B73 File Offset: 0x00041D73
	public bool IsCrashPending(Interact hInteract)
	{
		if (hInteract == this.triggerCrashInteract)
		{
			ConsoleLogic.Instance.OnIssueReproduced(this, this.m_hCrashInteract, false);
			return true;
		}
		return false;
	}

	// Token: 0x060009B5 RID: 2485 RVA: 0x00043B98 File Offset: 0x00041D98
	public void OnUpdate(float fDeltaTime)
	{
		if (this.renatePointing != null && !this.m_bOppositeDirectionFulfilled && this.IsDebugMenuBlocked() && FuzzyGameState.LoreleiState.l_hLoreleiInput.GetActionDown(LoreleiInput.Action.Interact))
		{
			Plane plane = new Plane(this.renatePointing.transform.forward, this.renatePointing.transform.position);
			if (!plane.GetSide(FuzzyGameState.LoreleiState.l_vPosition) && Mathf.Abs(Vector3.SignedAngle(plane.normal, -FuzzyGameState.LoreleiState.l_vForward, Vector3.up)) < this.facingOppositeHalfAngle)
			{
				this.m_bOppositeDirectionFulfilled = true;
				if (this.renatePointing != null)
				{
					this.renatePointing.SetActive(false);
				}
				if (this.renateCorrupt != null)
				{
					this.renateCorrupt.SetActive(true);
				}
				if (this.triggerCrashInteract != null)
				{
					this.triggerCrashInteract.gameObject.SetActive(true);
				}
				SGFW.GameLogic.LevelLogic.RequestInteract(this.interactWhenCorrupted, false);
			}
		}
	}

	// Token: 0x060009B6 RID: 2486 RVA: 0x00043CAC File Offset: 0x00041EAC
	public void OnPassiveUpdate(float fDeltaTime)
	{
	}

	// Token: 0x04000A80 RID: 2688
	[Space(10f)]
	public GameObject renatePointing;

	// Token: 0x04000A81 RID: 2689
	public GameObject renateCorrupt;

	// Token: 0x04000A82 RID: 2690
	public Interact triggerCrashInteract;

	// Token: 0x04000A83 RID: 2691
	[Space(10f)]
	public float standingCloseDistance = 0.8f;

	// Token: 0x04000A84 RID: 2692
	public float facingOppositeHalfAngle = 20f;

	// Token: 0x04000A85 RID: 2693
	public Interact interactWhenCorrupted;

	// Token: 0x04000A86 RID: 2694
	public TransitionSettings corruptLoopTransition;

	// Token: 0x04000A87 RID: 2695
	private bool m_bOppositeDirectionFulfilled;

	// Token: 0x04000A88 RID: 2696
	private bool m_bSuspended;

	// Token: 0x04000A89 RID: 2697
	private Interact m_hCrashInteract;

	// Token: 0x020002D2 RID: 722
	public class CONSOLEISSUE05STATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001CD0 RID: 7376 RVA: 0x000E8FD0 File Offset: 0x000E71D0
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.bSuspended = hBinaryReader.ReadBoolean();
			this.bOppositeDirectionFulfilled = hBinaryReader.ReadBoolean();
			this.bRenatePointingActive = hBinaryReader.ReadBoolean();
			this.bRenateCorruptActive = hBinaryReader.ReadBoolean();
			this.bTriggerCrashInteractActive = hBinaryReader.ReadBoolean();
		}

		// Token: 0x06001CD1 RID: 7377 RVA: 0x000E900E File Offset: 0x000E720E
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.bSuspended);
			hBinaryWriter.Write(this.bOppositeDirectionFulfilled);
			hBinaryWriter.Write(this.bRenatePointingActive);
			hBinaryWriter.Write(this.bRenateCorruptActive);
			hBinaryWriter.Write(this.bTriggerCrashInteractActive);
		}

		// Token: 0x0400242D RID: 9261
		public bool bSuspended;

		// Token: 0x0400242E RID: 9262
		public bool bOppositeDirectionFulfilled;

		// Token: 0x0400242F RID: 9263
		public bool bRenatePointingActive;

		// Token: 0x04002430 RID: 9264
		public bool bRenateCorruptActive;

		// Token: 0x04002431 RID: 9265
		public bool bTriggerCrashInteractActive;
	}
}
