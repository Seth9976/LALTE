using System;
using System.IO;
using UnityEngine;

// Token: 0x020000CE RID: 206
public class ConsoleIssue07 : MonoBehaviour, IConsoleIssue
{
	// Token: 0x060009C6 RID: 2502 RVA: 0x00043EF0 File Offset: 0x000420F0
	public void Init()
	{
		this.m_hCrashInteract = base.GetComponent<Interact>();
		if (this.renatePoser != null)
		{
			Interact interact = this.renatePoser;
			interact.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(interact.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
		}
	}

	// Token: 0x060009C7 RID: 2503 RVA: 0x00043F3E File Offset: 0x0004213E
	public void OnReset()
	{
		this.m_bSuspended = false;
		this.m_bInsideBackwardsCollider = false;
		this.m_fTimeSinceRenateInteract = float.MaxValue;
	}

	// Token: 0x060009C8 RID: 2504 RVA: 0x00043F5C File Offset: 0x0004215C
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			ConsoleIssue07.CONSOLEISSUE07STATE consoleissue07STATE = (ConsoleIssue07.CONSOLEISSUE07STATE)objectstate;
			this.m_bSuspended = consoleissue07STATE.bSuspended;
			this.m_bInsideBackwardsCollider = consoleissue07STATE.bInsideBackwardsCollider;
			this.m_fTimeSinceRenateInteract = consoleissue07STATE.fTimeSinceRenateInteract;
		}
	}

	// Token: 0x060009C9 RID: 2505 RVA: 0x00043FA4 File Offset: 0x000421A4
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		ConsoleIssue07.CONSOLEISSUE07STATE consoleissue07STATE = new ConsoleIssue07.CONSOLEISSUE07STATE();
		consoleissue07STATE.bSuspended = this.m_bSuspended;
		consoleissue07STATE.bInsideBackwardsCollider = this.m_bInsideBackwardsCollider;
		consoleissue07STATE.fTimeSinceRenateInteract = this.m_fTimeSinceRenateInteract;
		hSaveData.hObjectStates.Add(this, consoleissue07STATE);
	}

	// Token: 0x060009CA RID: 2506 RVA: 0x00043FE8 File Offset: 0x000421E8
	public void OnStart()
	{
		if (this.m_bSuspended)
		{
			this.m_bSuspended = false;
			return;
		}
		this.OnReset();
	}

	// Token: 0x060009CB RID: 2507 RVA: 0x00044000 File Offset: 0x00042200
	public void OnSuspend()
	{
		this.m_bSuspended = true;
	}

	// Token: 0x060009CC RID: 2508 RVA: 0x00044009 File Offset: 0x00042209
	public void OnAnimTrigger(ConsoleLogic.ConsoleIssueAnimTrigger nAnimEvent)
	{
	}

	// Token: 0x060009CD RID: 2509 RVA: 0x0004400B File Offset: 0x0004220B
	public bool IsDebugMenuBlocked()
	{
		return false;
	}

	// Token: 0x060009CE RID: 2510 RVA: 0x0004400E File Offset: 0x0004220E
	public Interact GetCrashInteract()
	{
		return this.m_hCrashInteract;
	}

	// Token: 0x060009CF RID: 2511 RVA: 0x00044016 File Offset: 0x00042216
	public bool IsCrashPending(Interact hInteract)
	{
		return false;
	}

	// Token: 0x060009D0 RID: 2512 RVA: 0x00044019 File Offset: 0x00042219
	private void OnInteractComplete(Interact hInteract)
	{
		if (hInteract == this.renatePoser)
		{
			this.m_fTimeSinceRenateInteract = 0f;
		}
	}

	// Token: 0x060009D1 RID: 2513 RVA: 0x00044034 File Offset: 0x00042234
	public void OnUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceRenateInteract += fDeltaTime;
		if (this.walkBackwardsCollider != null)
		{
			if (this.walkBackwardsCollider.bounds.Contains(FuzzyGameState.LoreleiState.l_vCenterPosition))
			{
				if (!this.m_bInsideBackwardsCollider && this.m_fTimeSinceRenateInteract < this.maxTimeSinceRenateInteract && FuzzyGameState.LoreleiState.l_hLoreleiInstance.IsTankControlWalkingBackwards() && Mathf.Abs(Vector3.SignedAngle(this.walkBackwardsCollider.transform.forward, FuzzyGameState.LoreleiState.l_vForward, Vector3.up)) < this.walkBackwardsHalfAngle)
				{
					ConsoleLogic.Instance.OnIssueReproduced(this, this.m_hCrashInteract, false);
				}
				this.m_bInsideBackwardsCollider = true;
				return;
			}
			this.m_bInsideBackwardsCollider = false;
		}
	}

	// Token: 0x060009D2 RID: 2514 RVA: 0x000440E9 File Offset: 0x000422E9
	public void OnPassiveUpdate(float fDeltaTime)
	{
		this.m_fTimeSinceRenateInteract += fDeltaTime;
	}

	// Token: 0x04000A8E RID: 2702
	public Interact renatePoser;

	// Token: 0x04000A8F RID: 2703
	[Space(10f)]
	public BoxCollider walkBackwardsCollider;

	// Token: 0x04000A90 RID: 2704
	public float walkBackwardsHalfAngle = 20f;

	// Token: 0x04000A91 RID: 2705
	public float maxTimeSinceRenateInteract = 5f;

	// Token: 0x04000A92 RID: 2706
	private bool m_bInsideBackwardsCollider;

	// Token: 0x04000A93 RID: 2707
	private float m_fTimeSinceRenateInteract = float.MaxValue;

	// Token: 0x04000A94 RID: 2708
	private bool m_bSuspended;

	// Token: 0x04000A95 RID: 2709
	private Interact m_hCrashInteract;

	// Token: 0x020002D4 RID: 724
	public class CONSOLEISSUE07STATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001CD6 RID: 7382 RVA: 0x000E9078 File Offset: 0x000E7278
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.bSuspended = hBinaryReader.ReadBoolean();
			this.bInsideBackwardsCollider = hBinaryReader.ReadBoolean();
			this.fTimeSinceRenateInteract = hBinaryReader.ReadSingle();
		}

		// Token: 0x06001CD7 RID: 7383 RVA: 0x000E909E File Offset: 0x000E729E
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.bSuspended);
			hBinaryWriter.Write(this.bInsideBackwardsCollider);
			hBinaryWriter.Write(this.fTimeSinceRenateInteract);
		}

		// Token: 0x04002433 RID: 9267
		public bool bSuspended;

		// Token: 0x04002434 RID: 9268
		public bool bInsideBackwardsCollider;

		// Token: 0x04002435 RID: 9269
		public float fTimeSinceRenateInteract = float.MaxValue;
	}
}
