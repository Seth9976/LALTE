using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000166 RID: 358
[Serializable]
public class TriggerCondition
{
	// Token: 0x06001175 RID: 4469 RVA: 0x0008F53A File Offset: 0x0008D73A
	public void SetTriggered(bool bValue)
	{
		if (!bValue)
		{
			this.m_bTriggered = bValue;
			return;
		}
		if (this.m_hBlockingFlags.Count > 0)
		{
			this.ResetRemainingBlockingFlags();
			return;
		}
		this.m_bTriggered = bValue;
	}

	// Token: 0x06001176 RID: 4470 RVA: 0x0008F563 File Offset: 0x0008D763
	public bool IsTriggered()
	{
		return this.m_bTriggered;
	}

	// Token: 0x06001177 RID: 4471 RVA: 0x0008F56B File Offset: 0x0008D76B
	public void ResetRemainingBlockingFlags()
	{
		if (this.m_hBlockingFlags.Count > 0)
		{
			this.m_hRemainingBlockingFlags.Clear();
			this.m_hRemainingBlockingFlags.AddRange(this.m_hBlockingFlags);
		}
	}

	// Token: 0x06001178 RID: 4472 RVA: 0x0008F597 File Offset: 0x0008D797
	public List<string> GetRemainingBlockingFlags()
	{
		return this.m_hRemainingBlockingFlags;
	}

	// Token: 0x06001179 RID: 4473 RVA: 0x0008F59F File Offset: 0x0008D79F
	public void SetRemainingBlockingFlags(List<string> hFlags)
	{
		this.m_hRemainingBlockingFlags.Clear();
		if (hFlags.Count > 0)
		{
			this.m_hRemainingBlockingFlags.AddRange(hFlags);
		}
	}

	// Token: 0x0600117A RID: 4474 RVA: 0x0008F5C4 File Offset: 0x0008D7C4
	public bool IsConditionFulfilled(ICollection<string> hCurrentFlags, ICollection<InventoryItem> hCurrentItems)
	{
		if (this.m_hRemainingBlockingFlags.Count > 0)
		{
			return false;
		}
		int num = 0;
		if (this.m_hBlockingFlags.Count > 0 && this.m_hRemainingBlockingFlags.Count == 0)
		{
			num++;
		}
		int i = 0;
		int count = this.m_hFlags.Count;
		while (i < count)
		{
			string text = this.m_hFlags[i];
			if (!string.IsNullOrEmpty(text))
			{
				num++;
				if (!hCurrentFlags.Contains(text))
				{
					return false;
				}
			}
			i++;
		}
		int j = 0;
		int count2 = this.m_hItems.Count;
		while (j < count2)
		{
			InventoryItem inventoryItem = this.m_hItems[j];
			if (inventoryItem != null)
			{
				num++;
				if (!hCurrentItems.Contains(inventoryItem))
				{
					return false;
				}
			}
			j++;
		}
		int k = 0;
		int count3 = this.m_hRooms.Count;
		while (k < count3)
		{
			RoomParent roomParent = this.m_hRooms[k];
			if (roomParent != null)
			{
				num++;
				if (!roomParent.HasVisitedRoom())
				{
					return false;
				}
			}
			k++;
		}
		int l = 0;
		int count4 = this.m_hInteracts.Count;
		while (l < count4)
		{
			Interact interact = this.m_hInteracts[l];
			if (interact != null)
			{
				num++;
				if (!interact.HasBeenShown())
				{
					return false;
				}
			}
			l++;
		}
		return num != 0;
	}

	// Token: 0x04001448 RID: 5192
	[SerializeField]
	private List<string> m_hFlags = new List<string>();

	// Token: 0x04001449 RID: 5193
	[SerializeField]
	private List<InventoryItem> m_hItems = new List<InventoryItem>();

	// Token: 0x0400144A RID: 5194
	[SerializeField]
	private List<RoomParent> m_hRooms = new List<RoomParent>();

	// Token: 0x0400144B RID: 5195
	[SerializeField]
	private List<Interact> m_hInteracts = new List<Interact>();

	// Token: 0x0400144C RID: 5196
	[SerializeField]
	private List<string> m_hBlockingFlags = new List<string>();

	// Token: 0x0400144D RID: 5197
	private bool m_bTriggered;

	// Token: 0x0400144E RID: 5198
	private List<string> m_hRemainingBlockingFlags = new List<string>();
}
