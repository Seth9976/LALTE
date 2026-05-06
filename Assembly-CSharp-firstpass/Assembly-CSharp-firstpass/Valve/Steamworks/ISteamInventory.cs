using System;

namespace Valve.Steamworks
{
	// Token: 0x0200002A RID: 42
	public abstract class ISteamInventory
	{
		// Token: 0x060002A6 RID: 678
		public abstract IntPtr GetIntPtr();

		// Token: 0x060002A7 RID: 679
		public abstract uint GetResultStatus(int resultHandle);

		// Token: 0x060002A8 RID: 680
		public abstract bool GetResultItems(int resultHandle, out SteamItemDetails_t[] pOutItemsArray);

		// Token: 0x060002A9 RID: 681
		public abstract bool GetResultItemProperty(int resultHandle, uint unItemIndex, string pchPropertyName, out string pchValueBuffer);

		// Token: 0x060002AA RID: 682
		public abstract uint GetResultTimestamp(int resultHandle);

		// Token: 0x060002AB RID: 683
		public abstract bool CheckResultSteamID(int resultHandle, ulong steamIDExpected);

		// Token: 0x060002AC RID: 684
		public abstract void DestroyResult(int resultHandle);

		// Token: 0x060002AD RID: 685
		public abstract bool GetAllItems(ref int pResultHandle);

		// Token: 0x060002AE RID: 686
		public abstract bool GetItemsByID(ref int pResultHandle, ulong[] pInstanceIDs);

		// Token: 0x060002AF RID: 687
		public abstract bool SerializeResult(int resultHandle, IntPtr pOutBuffer, ref uint punOutBufferSize);

		// Token: 0x060002B0 RID: 688
		public abstract bool DeserializeResult(ref int pOutResultHandle, IntPtr pBuffer, uint unBufferSize, bool bRESERVED_MUST_BE_FALSE);

		// Token: 0x060002B1 RID: 689
		public abstract bool GenerateItems(ref int pResultHandle, int[] pArrayItemDefs, uint[] punArrayQuantity);

		// Token: 0x060002B2 RID: 690
		public abstract bool GrantPromoItems(ref int pResultHandle);

		// Token: 0x060002B3 RID: 691
		public abstract bool AddPromoItem(ref int pResultHandle, int itemDef);

		// Token: 0x060002B4 RID: 692
		public abstract bool AddPromoItems(ref int pResultHandle, int[] pArrayItemDefs);

		// Token: 0x060002B5 RID: 693
		public abstract bool ConsumeItem(ref int pResultHandle, ulong itemConsume, uint unQuantity);

		// Token: 0x060002B6 RID: 694
		public abstract bool ExchangeItems(ref int pResultHandle, int[] pArrayGenerate, uint[] punArrayGenerateQuantity, ulong[] pArrayDestroy, uint[] punArrayDestroyQuantity);

		// Token: 0x060002B7 RID: 695
		public abstract bool TransferItemQuantity(ref int pResultHandle, ulong itemIdSource, uint unQuantity, ulong itemIdDest);

		// Token: 0x060002B8 RID: 696
		public abstract void SendItemDropHeartbeat();

		// Token: 0x060002B9 RID: 697
		public abstract bool TriggerItemDrop(ref int pResultHandle, int dropListDefinition);

		// Token: 0x060002BA RID: 698
		public abstract bool TradeItems(ref int pResultHandle, ulong steamIDTradePartner, ulong[] pArrayGive, uint[] pArrayGiveQuantity, ulong[] pArrayGet, uint[] pArrayGetQuantity);

		// Token: 0x060002BB RID: 699
		public abstract bool LoadItemDefinitions();

		// Token: 0x060002BC RID: 700
		public abstract bool GetItemDefinitionIDs(out int[] pItemDefIDs);

		// Token: 0x060002BD RID: 701
		public abstract bool GetItemDefinitionProperty(int iDefinition, string pchPropertyName, out string pchValueBuffer);

		// Token: 0x060002BE RID: 702
		public abstract ulong RequestEligiblePromoItemDefinitionsIDs(ulong steamID);

		// Token: 0x060002BF RID: 703
		public abstract bool GetEligiblePromoItemDefinitionIDs(ulong steamID, out int[] pItemDefIDs);

		// Token: 0x060002C0 RID: 704
		public abstract ulong StartPurchase(int[] pArrayItemDefs, uint[] punArrayQuantity);

		// Token: 0x060002C1 RID: 705
		public abstract ulong RequestPrices();

		// Token: 0x060002C2 RID: 706
		public abstract uint GetNumItemsWithPrices();

		// Token: 0x060002C3 RID: 707
		public abstract bool GetItemsWithPrices(out int[] pArrayItemDefs, out ulong[] pPrices, uint unArrayLength);

		// Token: 0x060002C4 RID: 708
		public abstract bool GetItemPrice(int iDefinition, ref ulong pPrice);

		// Token: 0x060002C5 RID: 709
		public abstract ulong StartUpdateProperties();

		// Token: 0x060002C6 RID: 710
		public abstract bool RemoveProperty(ulong handle, ulong nItemID, string pchPropertyName);

		// Token: 0x060002C7 RID: 711
		public abstract bool SetProperty(ulong handle, ulong nItemID, string pchPropertyName, string pchPropertyValue);

		// Token: 0x060002C8 RID: 712
		public abstract bool SetProperty0(ulong handle, ulong nItemID, string pchPropertyName, bool bValue);

		// Token: 0x060002C9 RID: 713
		public abstract bool SetProperty1(ulong handle, ulong nItemID, string pchPropertyName, long nValue);

		// Token: 0x060002CA RID: 714
		public abstract bool SetProperty2(ulong handle, ulong nItemID, string pchPropertyName, float flValue);

		// Token: 0x060002CB RID: 715
		public abstract bool SubmitUpdateProperties(ulong handle, ref int pResultHandle);
	}
}
