using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x020000D0 RID: 208
public class ConsoleIssue09 : MonoBehaviour, IConsoleIssue
{
	// Token: 0x060009E1 RID: 2529 RVA: 0x000442C4 File Offset: 0x000424C4
	public void Init()
	{
		this.m_hCrashInteract = base.GetComponent<Interact>();
		if (this.normalDialogInteract != null)
		{
			Interact interact = this.normalDialogInteract;
			interact.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(interact.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBegin));
		}
	}

	// Token: 0x060009E2 RID: 2530 RVA: 0x00044312 File Offset: 0x00042512
	public void OnReset()
	{
		this.m_bSuspended = false;
		this.m_bIsTriggerDialog = false;
		this.m_bIsCorruptAnimation = false;
		this.m_fTimeSpentOnTriggerDialog = 0f;
	}

	// Token: 0x060009E3 RID: 2531 RVA: 0x00044334 File Offset: 0x00042534
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			ConsoleIssue09.CONSOLEISSUE09STATE consoleissue09STATE = (ConsoleIssue09.CONSOLEISSUE09STATE)objectstate;
			this.m_bSuspended = consoleissue09STATE.bSuspended;
			this.m_bIsCorruptAnimation = consoleissue09STATE.bIsCorruptAnimation;
		}
	}

	// Token: 0x060009E4 RID: 2532 RVA: 0x00044370 File Offset: 0x00042570
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		ConsoleIssue09.CONSOLEISSUE09STATE consoleissue09STATE = new ConsoleIssue09.CONSOLEISSUE09STATE();
		consoleissue09STATE.bSuspended = this.m_bSuspended;
		consoleissue09STATE.bIsCorruptAnimation = this.m_bIsCorruptAnimation;
		hSaveData.hObjectStates.Add(this, consoleissue09STATE);
	}

	// Token: 0x060009E5 RID: 2533 RVA: 0x000443A8 File Offset: 0x000425A8
	public void OnStart()
	{
		if (this.m_bSuspended)
		{
			this.m_bSuspended = false;
			this.m_bRequestCorruptAnimationIfNeeded = this.m_bIsCorruptAnimation;
			return;
		}
		this.OnReset();
	}

	// Token: 0x060009E6 RID: 2534 RVA: 0x000443CC File Offset: 0x000425CC
	public void OnSuspend()
	{
		this.m_bSuspended = true;
	}

	// Token: 0x060009E7 RID: 2535 RVA: 0x000443D8 File Offset: 0x000425D8
	public void OnAnimTrigger(ConsoleLogic.ConsoleIssueAnimTrigger nAnimEvent)
	{
		if (nAnimEvent == ConsoleLogic.ConsoleIssueAnimTrigger.LoreleiCorruptLoop && this.corruptLoopTransitions.Count > 0)
		{
			TransitionSettings transitionSettings = this.corruptLoopTransitions[global::UnityEngine.Random.Range(0, this.corruptLoopTransitions.Count)];
			if (transitionSettings != null)
			{
				SGFW.GameLogic.LevelLogic.SetGameViewTransition(transitionSettings, FuzzyTransition.TransitionType.Generic, 0f);
			}
		}
	}

	// Token: 0x060009E8 RID: 2536 RVA: 0x00044434 File Offset: 0x00042634
	public bool IsDebugMenuBlocked()
	{
		return false;
	}

	// Token: 0x060009E9 RID: 2537 RVA: 0x00044437 File Offset: 0x00042637
	public Interact GetCrashInteract()
	{
		return this.m_hCrashInteract;
	}

	// Token: 0x060009EA RID: 2538 RVA: 0x0004443F File Offset: 0x0004263F
	public bool IsCrashPending(Interact hInteract)
	{
		if (this.m_bIsCorruptAnimation && this.exitsInRoom.Contains(hInteract))
		{
			ConsoleLogic.Instance.OnIssueReproduced(this, this.m_hCrashInteract, false);
			return true;
		}
		return false;
	}

	// Token: 0x060009EB RID: 2539 RVA: 0x0004446C File Offset: 0x0004266C
	private void OnInteractBegin(Interact hInteract)
	{
		if (hInteract == this.normalDialogInteract)
		{
			this.m_bIsTriggerDialog = true;
			this.m_fTimeSpentOnTriggerDialog = 0f;
		}
	}

	// Token: 0x060009EC RID: 2540 RVA: 0x00044490 File Offset: 0x00042690
	public void OnUpdate(float fDeltaTime)
	{
		this.m_bIsTriggerDialog = false;
		if (this.m_bIsCorruptAnimation && this.m_bRequestCorruptAnimationIfNeeded)
		{
			if (!FuzzyGameState.LoreleiState.l_hLoreleiInstance.IsAnimationPlaying("Issue_Walk", 0))
			{
				FuzzyGameState.LoreleiState.l_hLoreleiInstance.RequestAnimation("Issue_Walk", true);
			}
			this.m_bRequestCorruptAnimationIfNeeded = false;
		}
	}

	// Token: 0x060009ED RID: 2541 RVA: 0x000444E0 File Offset: 0x000426E0
	public void OnPassiveUpdate(float fDeltaTime)
	{
		if (this.m_bIsTriggerDialog)
		{
			this.m_fTimeSpentOnTriggerDialog += fDeltaTime;
			if (!this.m_bIsCorruptAnimation && this.m_fTimeSpentOnTriggerDialog > this.timeSpentBeforeCorruptDialog)
			{
				this.m_bIsCorruptAnimation = true;
				InteractHandler.Instance.HideDialog(true);
				SGFW.GameLogic.LevelLogic.RequestInteract(this.corruptDialogInteract, false);
				FuzzyGameState.LoreleiState.l_hLoreleiInstance.RequestAnimation("Issue_Walk", true);
			}
		}
		this.m_bRequestCorruptAnimationIfNeeded = this.m_bIsCorruptAnimation;
	}

	// Token: 0x04000A9A RID: 2714
	[Space(10f)]
	public Interact normalDialogInteract;

	// Token: 0x04000A9B RID: 2715
	public Interact corruptDialogInteract;

	// Token: 0x04000A9C RID: 2716
	public float timeSpentBeforeCorruptDialog = 30f;

	// Token: 0x04000A9D RID: 2717
	public List<TransitionSettings> corruptLoopTransitions = new List<TransitionSettings>();

	// Token: 0x04000A9E RID: 2718
	[Space(10f)]
	public List<Interact> exitsInRoom = new List<Interact>();

	// Token: 0x04000A9F RID: 2719
	private bool m_bIsTriggerDialog;

	// Token: 0x04000AA0 RID: 2720
	private float m_fTimeSpentOnTriggerDialog;

	// Token: 0x04000AA1 RID: 2721
	private bool m_bIsCorruptAnimation;

	// Token: 0x04000AA2 RID: 2722
	private bool m_bRequestCorruptAnimationIfNeeded;

	// Token: 0x04000AA3 RID: 2723
	private bool m_bSuspended;

	// Token: 0x04000AA4 RID: 2724
	private Interact m_hCrashInteract;

	// Token: 0x020002D6 RID: 726
	public class CONSOLEISSUE09STATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001CDC RID: 7388 RVA: 0x000E90FB File Offset: 0x000E72FB
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.bSuspended = hBinaryReader.ReadBoolean();
			this.bIsCorruptAnimation = hBinaryReader.ReadBoolean();
		}

		// Token: 0x06001CDD RID: 7389 RVA: 0x000E9115 File Offset: 0x000E7315
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.bSuspended);
			hBinaryWriter.Write(this.bIsCorruptAnimation);
		}

		// Token: 0x04002437 RID: 9271
		public bool bSuspended;

		// Token: 0x04002438 RID: 9272
		public bool bIsCorruptAnimation;
	}
}
