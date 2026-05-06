using System;
using UnityEngine;

// Token: 0x02000102 RID: 258
[CreateAssetMenu(fileName = "New Inventory Item", menuName = "Perspective Asset/Inventory Item", order = -500)]
public class InventoryItem : ScriptableObject
{
	// Token: 0x06000C79 RID: 3193 RVA: 0x0005A281 File Offset: 0x00058481
	public InventoryItem.LocalizationTags GetLocalizationTags()
	{
		if (!this.m_hLocalizationTags.isInitialized)
		{
			this.m_hLocalizationTags.Init(this);
		}
		return this.m_hLocalizationTags;
	}

	// Token: 0x06000C7A RID: 3194 RVA: 0x0005A2A2 File Offset: 0x000584A2
	public bool IsComputerDisc()
	{
		return this.isComputerDisc;
	}

	// Token: 0x06000C7B RID: 3195 RVA: 0x0005A2AA File Offset: 0x000584AA
	public bool GetInteract(out Interact hInteractOut)
	{
		return InteractHandler.Instance.GetInventoryInteract(this, out hInteractOut);
	}

	// Token: 0x06000C7C RID: 3196 RVA: 0x0005A2B8 File Offset: 0x000584B8
	public string GetName()
	{
		return LevelLocalizationTools.SelectString(this.itemName, this.GetLocalizationTags().itemName);
	}

	// Token: 0x06000C7D RID: 3197 RVA: 0x0005A2D0 File Offset: 0x000584D0
	public string GetDescription()
	{
		return LevelLocalizationTools.SelectString(this.itemDescription, this.GetLocalizationTags().itemDescription);
	}

	// Token: 0x06000C7E RID: 3198 RVA: 0x0005A2E8 File Offset: 0x000584E8
	public string GetReceivedText()
	{
		return LevelLocalizationTools.SelectString(this.itemReceivedText, this.GetLocalizationTags().itemReceivedText);
	}

	// Token: 0x06000C7F RID: 3199 RVA: 0x0005A300 File Offset: 0x00058500
	public string GetReceivedTextMulti()
	{
		return LevelLocalizationTools.SelectString(this.itemReceivedTextMulti, this.GetLocalizationTags().itemReceivedTextMulti);
	}

	// Token: 0x06000C80 RID: 3200 RVA: 0x0005A318 File Offset: 0x00058518
	public string GetReceivedHistoryText()
	{
		return LevelLocalizationTools.SelectString(this.itemReceivedHistoryText, this.GetLocalizationTags().itemReceivedHistoryText);
	}

	// Token: 0x06000C81 RID: 3201 RVA: 0x0005A330 File Offset: 0x00058530
	public string GetItemRemovedText()
	{
		return LevelLocalizationTools.SelectString(this.itemRemovedText, this.GetLocalizationTags().itemRemovedText);
	}

	// Token: 0x06000C82 RID: 3202 RVA: 0x0005A348 File Offset: 0x00058548
	public string GetItemRemovedTextMulti()
	{
		return LevelLocalizationTools.SelectString(this.itemRemovedTextMulti, this.GetLocalizationTags().itemRemovedTextMulti);
	}

	// Token: 0x06000C83 RID: 3203 RVA: 0x0005A360 File Offset: 0x00058560
	public string GetFileDescription()
	{
		return LevelLocalizationTools.SelectString(this.fileDescription, this.GetLocalizationTags().fileDescription);
	}

	// Token: 0x06000C84 RID: 3204 RVA: 0x0005A378 File Offset: 0x00058578
	public string GetFileDescription2()
	{
		return LevelLocalizationTools.SelectString(this.fileDescription2, this.GetLocalizationTags().fileDescription2);
	}

	// Token: 0x04000D83 RID: 3459
	public string itemName = string.Empty;

	// Token: 0x04000D84 RID: 3460
	[TextArea(16, 16)]
	public string itemDescription = string.Empty;

	// Token: 0x04000D85 RID: 3461
	public string itemReceivedText = string.Empty;

	// Token: 0x04000D86 RID: 3462
	public string itemReceivedTextMulti = string.Empty;

	// Token: 0x04000D87 RID: 3463
	public string itemReceivedHistoryText = string.Empty;

	// Token: 0x04000D88 RID: 3464
	public TransitionSettings itemReceivedOverrideTransition;

	// Token: 0x04000D89 RID: 3465
	public TransitionSettings itemRemovedOverrideTransition;

	// Token: 0x04000D8A RID: 3466
	public string itemRemovedText = string.Empty;

	// Token: 0x04000D8B RID: 3467
	public string itemRemovedTextMulti = string.Empty;

	// Token: 0x04000D8C RID: 3468
	public int iconAtlasIndex;

	// Token: 0x04000D8D RID: 3469
	public GameObject interactPrefab;

	// Token: 0x04000D8E RID: 3470
	public bool isComputerDisc;

	// Token: 0x04000D8F RID: 3471
	public string fileDescription = "";

	// Token: 0x04000D90 RID: 3472
	public string fileDescription2 = "";

	// Token: 0x04000D91 RID: 3473
	public int fileYear;

	// Token: 0x04000D92 RID: 3474
	public int fileMonth;

	// Token: 0x04000D93 RID: 3475
	public int fileDay;

	// Token: 0x04000D94 RID: 3476
	public int fileHour;

	// Token: 0x04000D95 RID: 3477
	public int fileMinute;

	// Token: 0x04000D96 RID: 3478
	public int fileSecond;

	// Token: 0x04000D97 RID: 3479
	private InventoryItem.LocalizationTags m_hLocalizationTags = new InventoryItem.LocalizationTags();

	// Token: 0x02000342 RID: 834
	public enum MODE
	{
		// Token: 0x04002663 RID: 9827
		Always,
		// Token: 0x04002664 RID: 9828
		AsRequiredItem
	}

	// Token: 0x02000343 RID: 835
	public class LocalizationTags
	{
		// Token: 0x06001DD3 RID: 7635 RVA: 0x000ED6B8 File Offset: 0x000EB8B8
		public void Init(InventoryItem hInventoryItem)
		{
			string text = LevelLocalizationTools.CreateGeneratedTagBase(hInventoryItem.name.ToUpper());
			this.itemName = text + "_NAME";
			this.itemDescription = text + "_DESC";
			this.itemReceivedText = text + "_RECEIVED";
			this.itemReceivedTextMulti = text + "_RECEIVED_MULTI";
			this.itemReceivedHistoryText = text + "_RECEIVED_HISTORY";
			this.itemRemovedText = text + "_REMOVED";
			this.itemRemovedTextMulti = text + "_REMOVED_MULTI";
			this.fileDescription = text + "_FILEDESC";
			this.fileDescription2 = text + "_FILEDESC2";
			this.isInitialized = true;
		}

		// Token: 0x04002665 RID: 9829
		public string itemName = string.Empty;

		// Token: 0x04002666 RID: 9830
		public string itemDescription = string.Empty;

		// Token: 0x04002667 RID: 9831
		public string itemReceivedText = string.Empty;

		// Token: 0x04002668 RID: 9832
		public string itemReceivedTextMulti = string.Empty;

		// Token: 0x04002669 RID: 9833
		public string itemReceivedHistoryText = string.Empty;

		// Token: 0x0400266A RID: 9834
		public string itemRemovedText = string.Empty;

		// Token: 0x0400266B RID: 9835
		public string itemRemovedTextMulti = string.Empty;

		// Token: 0x0400266C RID: 9836
		public string fileDescription = string.Empty;

		// Token: 0x0400266D RID: 9837
		public string fileDescription2 = string.Empty;

		// Token: 0x0400266E RID: 9838
		public bool isInitialized;
	}
}
