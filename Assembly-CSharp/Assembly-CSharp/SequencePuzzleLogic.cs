using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x020000E5 RID: 229
public class SequencePuzzleLogic : MonoBehaviour
{
	// Token: 0x06000B27 RID: 2855 RVA: 0x0004FE04 File Offset: 0x0004E004
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			SequencePuzzleLogic.SEQUENCEPUZZLESTATE sequencepuzzlestate = (SequencePuzzleLogic.SEQUENCEPUZZLESTATE)objectstate;
			this.m_hEnteredCode.Clear();
			for (int i = 0; i < sequencepuzzlestate.hEnteredCode.Count; i++)
			{
				this.m_hEnteredCode.Add(sequencepuzzlestate.hEnteredCode[i]);
			}
			this.OnReset(true);
		}
	}

	// Token: 0x06000B28 RID: 2856 RVA: 0x0004FE68 File Offset: 0x0004E068
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		SequencePuzzleLogic.SEQUENCEPUZZLESTATE sequencepuzzlestate = new SequencePuzzleLogic.SEQUENCEPUZZLESTATE();
		for (int i = 0; i < this.m_hEnteredCode.Count; i++)
		{
			sequencepuzzlestate.hEnteredCode.Add(this.m_hEnteredCode[i]);
		}
		hSaveData.hObjectStates.Add(this, sequencepuzzlestate);
	}

	// Token: 0x06000B29 RID: 2857 RVA: 0x0004FEB8 File Offset: 0x0004E0B8
	public virtual void Init()
	{
		if (this.enterFirstRoomInteract != null)
		{
			Interact interact = this.enterFirstRoomInteract;
			interact.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Remove(interact.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
			Interact interact2 = this.enterFirstRoomInteract;
			interact2.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(interact2.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
		}
		for (int i = 0; i < this.sequenceRooms.Count; i++)
		{
			SequencePuzzleLogic.SequenceRoom sequenceRoom = this.sequenceRooms[i];
			if (sequenceRoom.exitDoorInteract != null)
			{
				Interact exitDoorInteract = sequenceRoom.exitDoorInteract;
				exitDoorInteract.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Remove(exitDoorInteract.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
				Interact exitDoorInteract2 = sequenceRoom.exitDoorInteract;
				exitDoorInteract2.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(exitDoorInteract2.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
			}
			for (int j = 0; j < sequenceRoom.sequenceDoors.Count; j++)
			{
				SequencePuzzleLogic.SequenceDoor sequenceDoor = sequenceRoom.sequenceDoors[j];
				if (sequenceDoor.doorInteract != null)
				{
					Interact doorInteract = sequenceDoor.doorInteract;
					doorInteract.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Remove(doorInteract.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
					Interact doorInteract2 = sequenceDoor.doorInteract;
					doorInteract2.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(doorInteract2.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
				}
			}
		}
		this.m_hCorrectCode.Clear();
		for (int k = 0; k < this.correctCode.Length; k++)
		{
			this.m_hCorrectCode.Add((int)(this.correctCode[k] - '0'));
		}
		this.OnReset(false);
	}

	// Token: 0x06000B2A RID: 2858 RVA: 0x00050072 File Offset: 0x0004E272
	public virtual void OnReset(bool bLoadState = false)
	{
		if (!bLoadState)
		{
			this.m_hEnteredCode.Clear();
		}
	}

	// Token: 0x06000B2B RID: 2859 RVA: 0x00050084 File Offset: 0x0004E284
	private bool CheckSolution()
	{
		if (this.m_hEnteredCode.Count == this.m_hCorrectCode.Count)
		{
			bool flag = true;
			for (int i = 0; i < this.m_hEnteredCode.Count; i++)
			{
				if (this.m_hEnteredCode[i] != this.m_hCorrectCode[i])
				{
					flag = false;
				}
			}
			return flag;
		}
		return false;
	}

	// Token: 0x06000B2C RID: 2860 RVA: 0x000500E0 File Offset: 0x0004E2E0
	public bool IsSolutionPending(Interact hInteract)
	{
		if (this.m_hEnteredCode.Count == this.m_hCorrectCode.Count - 1)
		{
			bool flag = true;
			for (int i = 0; i < this.m_hEnteredCode.Count - 1; i++)
			{
				if (this.m_hEnteredCode[i] != this.m_hCorrectCode[i])
				{
					flag = false;
				}
			}
			if (flag)
			{
				bool flag2 = false;
				for (int j = 0; j < this.sequenceRooms.Count; j++)
				{
					SequencePuzzleLogic.SequenceRoom sequenceRoom = this.sequenceRooms[j];
					int k = 0;
					while (k < sequenceRoom.sequenceDoors.Count)
					{
						SequencePuzzleLogic.SequenceDoor sequenceDoor = sequenceRoom.sequenceDoors[k];
						if (sequenceDoor.doorInteract == hInteract)
						{
							if (sequenceDoor.doorValue == this.m_hCorrectCode[this.m_hEnteredCode.Count])
							{
								flag2 = true;
								break;
							}
							break;
						}
						else
						{
							k++;
						}
					}
				}
				if (!flag2)
				{
					flag = false;
				}
			}
			return flag;
		}
		return false;
	}

	// Token: 0x06000B2D RID: 2861 RVA: 0x000501D4 File Offset: 0x0004E3D4
	protected virtual void OnInteractComplete(Interact hInteract)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		if (hInteract == this.enterFirstRoomInteract)
		{
			this.OnReset(false);
			return;
		}
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < this.sequenceRooms.Count; i++)
		{
			SequencePuzzleLogic.SequenceRoom sequenceRoom = this.sequenceRooms[i];
			if (hInteract == sequenceRoom.exitDoorInteract)
			{
				flag2 = true;
				break;
			}
			for (int j = 0; j < sequenceRoom.sequenceDoors.Count; j++)
			{
				SequencePuzzleLogic.SequenceDoor sequenceDoor = sequenceRoom.sequenceDoors[j];
				if (sequenceDoor.doorInteract == hInteract)
				{
					flag = true;
					if (this.pinCodeStyle && this.m_hCorrectCode.Count > 0 && (this.m_hEnteredCode.Count <= 0 || sequenceDoor.doorValue != this.m_hCorrectCode[this.m_hEnteredCode.Count]))
					{
						if (sequenceDoor.doorValue == this.m_hCorrectCode[0])
						{
							this.m_hEnteredCode.Clear();
						}
						else if (this.m_hEnteredCode.Count > 0 && sequenceDoor.doorValue != this.m_hCorrectCode[this.m_hEnteredCode.Count])
						{
							this.m_hEnteredCode.Clear();
						}
					}
					this.m_hEnteredCode.Add(sequenceDoor.doorValue);
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		if (flag2)
		{
			this.OnReset(false);
			return;
		}
		if (flag && this.m_hEnteredCode.Count == this.m_hCorrectCode.Count)
		{
			if (this.CheckSolution())
			{
				levelLogic.RequestInteract(this.solvedInteract, false);
			}
			else
			{
				levelLogic.RequestInteract(this.failedInteract, false);
			}
			this.OnReset(false);
		}
	}

	// Token: 0x04000C25 RID: 3109
	[HideInInspector]
	public bool includeInProgress;

	// Token: 0x04000C26 RID: 3110
	[HideInInspector]
	public string puzzleDescription = string.Empty;

	// Token: 0x04000C27 RID: 3111
	[HideInInspector]
	public string solutionDescription = string.Empty;

	// Token: 0x04000C28 RID: 3112
	[HideInInspector]
	public FuzzyLogic.RandomSolution randomSolution;

	// Token: 0x04000C29 RID: 3113
	public Interact solvedInteract;

	// Token: 0x04000C2A RID: 3114
	public Interact failedInteract;

	// Token: 0x04000C2B RID: 3115
	public string correctCode = "1847";

	// Token: 0x04000C2C RID: 3116
	public bool pinCodeStyle;

	// Token: 0x04000C2D RID: 3117
	public Interact enterFirstRoomInteract;

	// Token: 0x04000C2E RID: 3118
	public List<SequencePuzzleLogic.SequenceRoom> sequenceRooms = new List<SequencePuzzleLogic.SequenceRoom>();

	// Token: 0x04000C2F RID: 3119
	private List<int> m_hCorrectCode = new List<int>();

	// Token: 0x04000C30 RID: 3120
	private List<int> m_hEnteredCode = new List<int>();

	// Token: 0x02000300 RID: 768
	[Serializable]
	public class SequenceRoom
	{
		// Token: 0x040024F4 RID: 9460
		public Interact exitDoorInteract;

		// Token: 0x040024F5 RID: 9461
		public List<SequencePuzzleLogic.SequenceDoor> sequenceDoors = new List<SequencePuzzleLogic.SequenceDoor>();
	}

	// Token: 0x02000301 RID: 769
	[Serializable]
	public class SequenceDoor
	{
		// Token: 0x040024F6 RID: 9462
		public Interact doorInteract;

		// Token: 0x040024F7 RID: 9463
		public int doorValue;
	}

	// Token: 0x02000302 RID: 770
	public class SEQUENCEPUZZLESTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001D46 RID: 7494 RVA: 0x000EA3E8 File Offset: 0x000E85E8
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			int num = hBinaryReader.ReadInt32();
			this.hEnteredCode.Clear();
			this.hEnteredCode.Capacity = num;
			for (int i = 0; i < num; i++)
			{
				int num2 = hBinaryReader.ReadInt32();
				this.hEnteredCode.Add(num2);
			}
		}

		// Token: 0x06001D47 RID: 7495 RVA: 0x000EA434 File Offset: 0x000E8634
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			int count = this.hEnteredCode.Count;
			hBinaryWriter.Write(count);
			for (int i = 0; i < count; i++)
			{
				hBinaryWriter.Write(this.hEnteredCode[i]);
			}
		}

		// Token: 0x040024F8 RID: 9464
		public List<int> hEnteredCode = new List<int>();
	}
}
