using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x020000E2 RID: 226
public class OwlGirlStoryLogic : MonoBehaviour
{
	// Token: 0x06000AFE RID: 2814 RVA: 0x0004EC28 File Offset: 0x0004CE28
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			OwlGirlStoryLogic.OWLGIRLSTORYSTATE owlgirlstorystate = (OwlGirlStoryLogic.OWLGIRLSTORYSTATE)objectstate;
			this.m_hLorenzoLookup.Clear();
			for (int i = 0; i < owlgirlstorystate.hLorenzoLookup.Count; i++)
			{
				this.m_hLorenzoLookup.Add(owlgirlstorystate.hLorenzoLookup[i]);
			}
			this.OnReset(true);
		}
	}

	// Token: 0x06000AFF RID: 2815 RVA: 0x0004EC8C File Offset: 0x0004CE8C
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		OwlGirlStoryLogic.OWLGIRLSTORYSTATE owlgirlstorystate = new OwlGirlStoryLogic.OWLGIRLSTORYSTATE();
		for (int i = 0; i < this.m_hLorenzoLookup.Count; i++)
		{
			owlgirlstorystate.hLorenzoLookup.Add(this.m_hLorenzoLookup[i]);
		}
		hSaveData.hObjectStates.Add(this, owlgirlstorystate);
	}

	// Token: 0x06000B00 RID: 2816 RVA: 0x0004ECDC File Offset: 0x0004CEDC
	public void Init()
	{
		for (int i = 0; i < this.lorenzosInTheatre.Count; i++)
		{
			Interact interact = this.lorenzosInTheatre[i];
			if (interact != null)
			{
				Interact interact2 = interact;
				interact2.OnInteractDialogShowCallback = (Interact.InteractDialogShow)Delegate.Combine(interact2.OnInteractDialogShowCallback, new Interact.InteractDialogShow(this.OnInteractDialogShow));
				for (int j = interact.hDialogs.Count - 1; j >= 0; j--)
				{
					List<Interact.EVENT> eventsOfType = interact.hDialogs[j].GetEventsOfType(Interact.EVENT.TYPE.Interact, false);
					for (int k = 0; k < eventsOfType.Count; k++)
					{
						Interact interact3;
						if (eventsOfType[k].GetReferenceAs<Interact>(out interact3) && this.owlGirlsInWoods.Contains(interact3))
						{
							this.m_hOwlGirlInteractEvents[i] = eventsOfType[k];
							break;
						}
					}
					if (this.m_hOwlGirlInteractEvents[i] != null)
					{
						break;
					}
				}
			}
		}
		for (int l = 0; l < this.sideShowStories.Count; l++)
		{
			Interact interact4 = this.sideShowStories[l];
			if (interact4 != null)
			{
				for (int m = interact4.hDialogs.Count - 1; m >= 0; m--)
				{
					List<Interact.EVENT> eventsOfType2 = interact4.hDialogs[m].GetEventsOfType(Interact.EVENT.TYPE.Interact, false);
					for (int n = 0; n < eventsOfType2.Count; n++)
					{
						Interact interact5;
						if (eventsOfType2[n].GetReferenceAs<Interact>(out interact5) && this.exitsToTheatre.Contains(interact5))
						{
							this.m_hExitInteractEvents[l] = eventsOfType2[n];
							break;
						}
					}
					if (this.m_hExitInteractEvents[l] != null)
					{
						break;
					}
				}
			}
		}
		for (int num = 0; num < this.exitsToTheatre.Count; num++)
		{
			if (this.exitsToTheatre[num] != null)
			{
				Interact interact6 = this.exitsToTheatre[num];
				interact6.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(interact6.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnExitToTheatreBegin));
			}
		}
	}

	// Token: 0x06000B01 RID: 2817 RVA: 0x0004EEE2 File Offset: 0x0004D0E2
	public virtual void OnReset(bool bLoadState = false)
	{
		if (!bLoadState)
		{
			this.m_hLorenzoLookup.Clear();
			return;
		}
		this.ApplyStoryEvents();
	}

	// Token: 0x06000B02 RID: 2818 RVA: 0x0004EEFC File Offset: 0x0004D0FC
	private void OnExitToTheatreBegin(Interact hInteract)
	{
		for (int i = 0; i < this.lorenzosInTheatre.Count; i++)
		{
			Interact interact = this.lorenzosInTheatre[i];
			if (interact != null)
			{
				interact.CancelHighlight(false);
				List<Poser> posersInHierarchy = interact.GetPosersInHierarchy();
				for (int j = 0; j < posersInHierarchy.Count; j++)
				{
					posersInHierarchy[j].ResetHighlight();
				}
			}
		}
	}

	// Token: 0x06000B03 RID: 2819 RVA: 0x0004EF60 File Offset: 0x0004D160
	private void OnInteractDialogShow(Interact hInteract, Interact.DIALOG hActiveDialog)
	{
		if (hInteract.hDialogs.IndexOf(hActiveDialog) == hInteract.hDialogs.Count - 1)
		{
			int num = this.lorenzosInTheatre.IndexOf(hInteract);
			if (num != -1)
			{
				if (!this.m_hLorenzoLookup.Contains(num))
				{
					this.m_hLorenzoLookup.Add(num);
				}
				this.ApplyStoryEvents();
			}
		}
	}

	// Token: 0x06000B04 RID: 2820 RVA: 0x0004EFBC File Offset: 0x0004D1BC
	private void ApplyStoryEvents()
	{
		for (int i = 0; i < this.m_hLorenzoLookup.Count; i++)
		{
			int num = this.m_hLorenzoLookup[i];
			this.m_hOwlGirlInteractEvents[num].hReference = this.owlGirlsInWoods[i];
			this.m_hExitInteractEvents[i].hReference = this.exitsToTheatre[num];
		}
	}

	// Token: 0x04000C08 RID: 3080
	public List<Interact> lorenzosInTheatre = new List<Interact>(4);

	// Token: 0x04000C09 RID: 3081
	public List<Interact> owlGirlsInWoods = new List<Interact>(4);

	// Token: 0x04000C0A RID: 3082
	public List<Interact> sideShowStories = new List<Interact>(4);

	// Token: 0x04000C0B RID: 3083
	public List<Interact> exitsToTheatre = new List<Interact>(4);

	// Token: 0x04000C0C RID: 3084
	private List<int> m_hLorenzoLookup = new List<int>();

	// Token: 0x04000C0D RID: 3085
	private Interact.EVENT[] m_hExitInteractEvents = new Interact.EVENT[4];

	// Token: 0x04000C0E RID: 3086
	private Interact.EVENT[] m_hOwlGirlInteractEvents = new Interact.EVENT[4];

	// Token: 0x020002FA RID: 762
	public class OWLGIRLSTORYSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001D34 RID: 7476 RVA: 0x000E9FE0 File Offset: 0x000E81E0
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			int num = hBinaryReader.ReadInt32();
			this.hLorenzoLookup.Clear();
			this.hLorenzoLookup.Capacity = num;
			for (int i = 0; i < num; i++)
			{
				int num2 = hBinaryReader.ReadInt32();
				this.hLorenzoLookup.Add(num2);
			}
		}

		// Token: 0x06001D35 RID: 7477 RVA: 0x000EA02C File Offset: 0x000E822C
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			int count = this.hLorenzoLookup.Count;
			hBinaryWriter.Write(count);
			for (int i = 0; i < count; i++)
			{
				hBinaryWriter.Write(this.hLorenzoLookup[i]);
			}
		}

		// Token: 0x040024CF RID: 9423
		public List<int> hLorenzoLookup = new List<int>();
	}
}
