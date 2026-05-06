using System;
using System.IO;
using UnityEngine;

// Token: 0x020000CB RID: 203
public class ConsoleIssue04 : MonoBehaviour, IConsoleIssue
{
	// Token: 0x0600099D RID: 2461 RVA: 0x000435C4 File Offset: 0x000417C4
	public void Init()
	{
		this.m_hCrashInteract = base.GetComponent<Interact>();
		if (this.poserMagician != null)
		{
			Interact interact = this.poserMagician;
			interact.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(interact.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
		}
		if (this.poserLorelei != null)
		{
			Interact interact2 = this.poserLorelei;
			interact2.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(interact2.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
		}
	}

	// Token: 0x0600099E RID: 2462 RVA: 0x00043648 File Offset: 0x00041848
	public void OnReset()
	{
		this.m_bSuspended = false;
		if (this.poserMagician != null)
		{
			this.poserMagician.gameObject.SetActive(true);
			for (int i = 0; i < this.poserMagician.hDialogs.Count; i++)
			{
				this.poserMagician.hDialogs[i].bDialogIsConsumed = false;
			}
		}
		if (this.poserLorelei != null)
		{
			this.poserLorelei.gameObject.SetActive(false);
		}
	}

	// Token: 0x0600099F RID: 2463 RVA: 0x000436CC File Offset: 0x000418CC
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			ConsoleIssue04.CONSOLEISSUE04STATE consoleissue04STATE = (ConsoleIssue04.CONSOLEISSUE04STATE)objectstate;
			this.m_bSuspended = consoleissue04STATE.bSuspended;
			if (this.poserMagician != null)
			{
				this.poserMagician.gameObject.SetActive(consoleissue04STATE.bPoserMagicianActive);
			}
			if (this.poserLorelei != null)
			{
				this.poserLorelei.gameObject.SetActive(consoleissue04STATE.bPoserLoreleiActive);
			}
		}
	}

	// Token: 0x060009A0 RID: 2464 RVA: 0x00043744 File Offset: 0x00041944
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		ConsoleIssue04.CONSOLEISSUE04STATE consoleissue04STATE = new ConsoleIssue04.CONSOLEISSUE04STATE();
		consoleissue04STATE.bSuspended = this.m_bSuspended;
		consoleissue04STATE.bPoserMagicianActive = this.poserMagician != null && this.poserMagician.gameObject.activeSelf;
		consoleissue04STATE.bPoserLoreleiActive = this.poserLorelei != null && this.poserLorelei.gameObject.activeSelf;
		hSaveData.hObjectStates.Add(this, consoleissue04STATE);
	}

	// Token: 0x060009A1 RID: 2465 RVA: 0x000437BE File Offset: 0x000419BE
	public void OnStart()
	{
		if (this.m_bSuspended)
		{
			this.m_bSuspended = false;
			return;
		}
		this.OnReset();
	}

	// Token: 0x060009A2 RID: 2466 RVA: 0x000437D6 File Offset: 0x000419D6
	public void OnSuspend()
	{
		this.m_bSuspended = true;
	}

	// Token: 0x060009A3 RID: 2467 RVA: 0x000437DF File Offset: 0x000419DF
	public void OnAnimTrigger(ConsoleLogic.ConsoleIssueAnimTrigger nAnimEvent)
	{
	}

	// Token: 0x060009A4 RID: 2468 RVA: 0x000437E1 File Offset: 0x000419E1
	public bool IsDebugMenuBlocked()
	{
		return false;
	}

	// Token: 0x060009A5 RID: 2469 RVA: 0x000437E4 File Offset: 0x000419E4
	public Interact GetCrashInteract()
	{
		return this.m_hCrashInteract;
	}

	// Token: 0x060009A6 RID: 2470 RVA: 0x000437EC File Offset: 0x000419EC
	public bool IsCrashPending(Interact hInteract)
	{
		if (hInteract == this.poserLorelei)
		{
			ConsoleLogic.Instance.OnIssueReproduced(this, this.m_hCrashInteract, false);
			return true;
		}
		return false;
	}

	// Token: 0x060009A7 RID: 2471 RVA: 0x00043814 File Offset: 0x00041A14
	private void OnInteractComplete(Interact hInteract)
	{
		if (hInteract == this.poserMagician)
		{
			bool flag = true;
			for (int i = 0; i < this.poserMagician.hDialogs.Count; i++)
			{
				if (!this.poserMagician.hDialogs[i].bDialogIsConsumed)
				{
					flag = false;
				}
			}
			if (flag)
			{
				if (this.poserMagician != null)
				{
					this.poserMagician.gameObject.SetActive(false);
					for (int j = 0; j < this.poserMagician.hDialogs.Count; j++)
					{
						this.poserMagician.hDialogs[j].bDialogIsConsumed = false;
					}
				}
				if (this.poserLorelei != null)
				{
					this.poserLorelei.gameObject.SetActive(true);
					return;
				}
			}
		}
		else if (hInteract == this.poserLorelei)
		{
			ConsoleLogic.Instance.OnIssueReproduced(this, this.m_hCrashInteract, false);
		}
	}

	// Token: 0x060009A8 RID: 2472 RVA: 0x00043900 File Offset: 0x00041B00
	public void OnUpdate(float fDeltaTime)
	{
	}

	// Token: 0x060009A9 RID: 2473 RVA: 0x00043902 File Offset: 0x00041B02
	public void OnPassiveUpdate(float fDeltaTime)
	{
	}

	// Token: 0x04000A7C RID: 2684
	public Interact poserMagician;

	// Token: 0x04000A7D RID: 2685
	public Interact poserLorelei;

	// Token: 0x04000A7E RID: 2686
	private bool m_bSuspended;

	// Token: 0x04000A7F RID: 2687
	private Interact m_hCrashInteract;

	// Token: 0x020002D1 RID: 721
	public class CONSOLEISSUE04STATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001CCD RID: 7373 RVA: 0x000E8F7C File Offset: 0x000E717C
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.bSuspended = hBinaryReader.ReadBoolean();
			this.bPoserMagicianActive = hBinaryReader.ReadBoolean();
			this.bPoserLoreleiActive = hBinaryReader.ReadBoolean();
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x000E8FA2 File Offset: 0x000E71A2
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.bSuspended);
			hBinaryWriter.Write(this.bPoserMagicianActive);
			hBinaryWriter.Write(this.bPoserLoreleiActive);
		}

		// Token: 0x0400242A RID: 9258
		public bool bSuspended;

		// Token: 0x0400242B RID: 9259
		public bool bPoserMagicianActive;

		// Token: 0x0400242C RID: 9260
		public bool bPoserLoreleiActive;
	}
}
