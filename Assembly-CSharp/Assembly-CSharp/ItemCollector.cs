using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x020000DA RID: 218
public class ItemCollector : MonoBehaviour
{
	// Token: 0x06000A72 RID: 2674 RVA: 0x00047C04 File Offset: 0x00045E04
	public void Init()
	{
		if (this.displayDigitParents.Count > 0)
		{
			for (int i = this.displayDigitParents.Count - 1; i >= 0; i--)
			{
				this.m_hDisplayDigits.Add(new ItemCollector.SGSceneDigit(this.displayDigitParents[i]));
			}
			this.SetDisplayDigits(0);
		}
	}

	// Token: 0x06000A73 RID: 2675 RVA: 0x00047C5A File Offset: 0x00045E5A
	public void OnReset(bool bLoadState = false)
	{
		if (this.displayDigitParents.Count > 0)
		{
			this.SetDisplayDigits(0);
		}
	}

	// Token: 0x06000A74 RID: 2676 RVA: 0x00047C71 File Offset: 0x00045E71
	public void LoadState(ItemCollector.ItemCollectorLoadSaveData hLoadData)
	{
		if (hLoadData == null)
		{
			this.m_nCollected = 0;
		}
		else
		{
			this.m_nCollected = hLoadData.m_nCollected;
		}
		this.SetDisplayDigits(this.m_nCollected);
	}

	// Token: 0x06000A75 RID: 2677 RVA: 0x00047C97 File Offset: 0x00045E97
	public void SaveState(ItemCollector.ItemCollectorLoadSaveData hSaveData)
	{
		hSaveData.m_nCollected = this.m_nCollected;
	}

	// Token: 0x06000A76 RID: 2678 RVA: 0x00047CA8 File Offset: 0x00045EA8
	public void CollectItem()
	{
		int num;
		this.CollectItems(1, out num);
	}

	// Token: 0x06000A77 RID: 2679 RVA: 0x00047CC0 File Offset: 0x00045EC0
	public void CollectItems(int nAmount, out int nRemaining)
	{
		if (this.m_nCollected < this.requiredCount)
		{
			if (nAmount > this.requiredCount - this.m_nCollected)
			{
				nRemaining = nAmount - (this.requiredCount - this.m_nCollected);
				this.m_nCollected = this.requiredCount;
			}
			else
			{
				nRemaining = 0;
				this.m_nCollected += nAmount;
			}
			if (this.m_hDisplayDigits.Count > 0)
			{
				this.SetDisplayDigits(this.m_nCollected);
			}
			if (this.m_nCollected == this.requiredCount && this.solvedInteract != null)
			{
				SGFW.GameLogic.LevelLogic.RequestInteract(this.solvedInteract, false);
				return;
			}
		}
		else
		{
			nRemaining = nAmount;
		}
	}

	// Token: 0x06000A78 RID: 2680 RVA: 0x00047D70 File Offset: 0x00045F70
	private void SetDisplayDigits(int nValue)
	{
		int num = SGFW.GameUtils.ExtractDigitsReversed(nValue, this.m_nExtractedDigits);
		for (int i = 0; i < this.m_hDisplayDigits.Count; i++)
		{
			if (i < num)
			{
				this.m_hDisplayDigits[i].SetDigit(this.m_nExtractedDigits[i]);
			}
			else
			{
				this.m_hDisplayDigits[i].SetDigit(0);
			}
		}
	}

	// Token: 0x04000B13 RID: 2835
	public InventoryItem item;

	// Token: 0x04000B14 RID: 2836
	public int requiredCount;

	// Token: 0x04000B15 RID: 2837
	public Interact solvedInteract;

	// Token: 0x04000B16 RID: 2838
	[Space(10f)]
	public List<GameObject> displayDigitParents = new List<GameObject>();

	// Token: 0x04000B17 RID: 2839
	private int m_nCollected;

	// Token: 0x04000B18 RID: 2840
	private List<ItemCollector.SGSceneDigit> m_hDisplayDigits = new List<ItemCollector.SGSceneDigit>();

	// Token: 0x04000B19 RID: 2841
	private int[] m_nExtractedDigits = new int[12];

	// Token: 0x020002E2 RID: 738
	private class SGSceneDigit
	{
		// Token: 0x06001CFB RID: 7419 RVA: 0x000E963C File Offset: 0x000E783C
		public SGSceneDigit(GameObject hParent)
		{
			if (hParent != null)
			{
				for (int i = 0; i < hParent.transform.childCount; i++)
				{
					GameObject gameObject = hParent.transform.GetChild(i).gameObject;
					gameObject.SetActive(false);
					this.m_hDigits.Add(gameObject);
				}
			}
		}

		// Token: 0x06001CFC RID: 7420 RVA: 0x000E96A8 File Offset: 0x000E78A8
		public void SetDigit(int nValue)
		{
			if (this.m_hDigits.Count < 10)
			{
				return;
			}
			nValue = Mathf.Clamp(nValue, 0, 9);
			if (this.m_nActiveIndex != -1)
			{
				this.m_hDigits[this.m_nActiveIndex].SetActive(false);
			}
			this.m_hDigits[nValue].SetActive(true);
			this.m_nActiveIndex = nValue;
		}

		// Token: 0x0400246C RID: 9324
		private int m_nActiveIndex = -1;

		// Token: 0x0400246D RID: 9325
		private List<GameObject> m_hDigits = new List<GameObject>(10);
	}

	// Token: 0x020002E3 RID: 739
	public class ItemCollectorLoadSaveData
	{
		// Token: 0x06001CFD RID: 7421 RVA: 0x000E9709 File Offset: 0x000E7909
		public void Serialize(BinaryWriter hBinaryWriter)
		{
			hBinaryWriter.Write(this.m_nCollected);
		}

		// Token: 0x06001CFE RID: 7422 RVA: 0x000E9717 File Offset: 0x000E7917
		public void Serialize(BinaryReader hBinaryReader)
		{
			this.m_nCollected = hBinaryReader.ReadInt32();
		}

		// Token: 0x0400246E RID: 9326
		public int m_nCollected;
	}
}
