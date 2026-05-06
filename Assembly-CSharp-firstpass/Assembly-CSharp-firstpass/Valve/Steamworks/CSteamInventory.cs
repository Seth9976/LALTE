using System;
using System.Text;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000045 RID: 69
	public class CSteamInventory : ISteamInventory
	{
		// Token: 0x060005AA RID: 1450 RVA: 0x0000634B File Offset: 0x0000454B
		public CSteamInventory(IntPtr SteamInventory)
		{
			this.m_pSteamInventory = SteamInventory;
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x0000635A File Offset: 0x0000455A
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamInventory;
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x00006362 File Offset: 0x00004562
		private void CheckIfUsable()
		{
			if (this.m_pSteamInventory == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x00006381 File Offset: 0x00004581
		public override uint GetResultStatus(int resultHandle)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamInventory_GetResultStatus(this.m_pSteamInventory, resultHandle);
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00006398 File Offset: 0x00004598
		public override bool GetResultItems(int resultHandle, out SteamItemDetails_t[] pOutItemsArray)
		{
			this.CheckIfUsable();
			uint num = 0U;
			NativeEntrypoints.SteamAPI_ISteamInventory_GetResultItems(this.m_pSteamInventory, resultHandle, null, ref num);
			pOutItemsArray = new SteamItemDetails_t[num];
			return NativeEntrypoints.SteamAPI_ISteamInventory_GetResultItems(this.m_pSteamInventory, resultHandle, pOutItemsArray, ref num);
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x000063D8 File Offset: 0x000045D8
		public override bool GetResultItemProperty(int resultHandle, uint unItemIndex, string pchPropertyName, out string pchValueBuffer)
		{
			this.CheckIfUsable();
			uint num = 0U;
			NativeEntrypoints.SteamAPI_ISteamInventory_GetResultItemProperty(this.m_pSteamInventory, resultHandle, unItemIndex, pchPropertyName, null, ref num);
			StringBuilder stringBuilder = new StringBuilder((int)num);
			bool flag = NativeEntrypoints.SteamAPI_ISteamInventory_GetResultItemProperty(this.m_pSteamInventory, resultHandle, unItemIndex, pchPropertyName, stringBuilder, ref num);
			pchValueBuffer = stringBuilder.ToString();
			return flag;
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x00006420 File Offset: 0x00004620
		public override uint GetResultTimestamp(int resultHandle)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamInventory_GetResultTimestamp(this.m_pSteamInventory, resultHandle);
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x00006434 File Offset: 0x00004634
		public override bool CheckResultSteamID(int resultHandle, ulong steamIDExpected)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamInventory_CheckResultSteamID(this.m_pSteamInventory, resultHandle, steamIDExpected);
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x00006449 File Offset: 0x00004649
		public override void DestroyResult(int resultHandle)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamInventory_DestroyResult(this.m_pSteamInventory, resultHandle);
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0000645D File Offset: 0x0000465D
		public override bool GetAllItems(ref int pResultHandle)
		{
			this.CheckIfUsable();
			pResultHandle = 0;
			return NativeEntrypoints.SteamAPI_ISteamInventory_GetAllItems(this.m_pSteamInventory, ref pResultHandle);
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00006474 File Offset: 0x00004674
		public override bool GetItemsByID(ref int pResultHandle, ulong[] pInstanceIDs)
		{
			this.CheckIfUsable();
			pResultHandle = 0;
			return NativeEntrypoints.SteamAPI_ISteamInventory_GetItemsByID(this.m_pSteamInventory, ref pResultHandle, pInstanceIDs, (uint)pInstanceIDs.Length);
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0000648F File Offset: 0x0000468F
		public override bool SerializeResult(int resultHandle, IntPtr pOutBuffer, ref uint punOutBufferSize)
		{
			this.CheckIfUsable();
			punOutBufferSize = 0U;
			return NativeEntrypoints.SteamAPI_ISteamInventory_SerializeResult(this.m_pSteamInventory, resultHandle, pOutBuffer, ref punOutBufferSize);
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x000064A8 File Offset: 0x000046A8
		public override bool DeserializeResult(ref int pOutResultHandle, IntPtr pBuffer, uint unBufferSize, bool bRESERVED_MUST_BE_FALSE)
		{
			this.CheckIfUsable();
			pOutResultHandle = 0;
			return NativeEntrypoints.SteamAPI_ISteamInventory_DeserializeResult(this.m_pSteamInventory, ref pOutResultHandle, pBuffer, unBufferSize, bRESERVED_MUST_BE_FALSE);
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x000064C3 File Offset: 0x000046C3
		public override bool GenerateItems(ref int pResultHandle, int[] pArrayItemDefs, uint[] punArrayQuantity)
		{
			this.CheckIfUsable();
			pResultHandle = 0;
			return NativeEntrypoints.SteamAPI_ISteamInventory_GenerateItems(this.m_pSteamInventory, ref pResultHandle, pArrayItemDefs, punArrayQuantity, (uint)punArrayQuantity.Length);
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x000064DF File Offset: 0x000046DF
		public override bool GrantPromoItems(ref int pResultHandle)
		{
			this.CheckIfUsable();
			pResultHandle = 0;
			return NativeEntrypoints.SteamAPI_ISteamInventory_GrantPromoItems(this.m_pSteamInventory, ref pResultHandle);
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x000064F6 File Offset: 0x000046F6
		public override bool AddPromoItem(ref int pResultHandle, int itemDef)
		{
			this.CheckIfUsable();
			pResultHandle = 0;
			return NativeEntrypoints.SteamAPI_ISteamInventory_AddPromoItem(this.m_pSteamInventory, ref pResultHandle, itemDef);
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0000650E File Offset: 0x0000470E
		public override bool AddPromoItems(ref int pResultHandle, int[] pArrayItemDefs)
		{
			this.CheckIfUsable();
			pResultHandle = 0;
			return NativeEntrypoints.SteamAPI_ISteamInventory_AddPromoItems(this.m_pSteamInventory, ref pResultHandle, pArrayItemDefs, (uint)pArrayItemDefs.Length);
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00006529 File Offset: 0x00004729
		public override bool ConsumeItem(ref int pResultHandle, ulong itemConsume, uint unQuantity)
		{
			this.CheckIfUsable();
			pResultHandle = 0;
			return NativeEntrypoints.SteamAPI_ISteamInventory_ConsumeItem(this.m_pSteamInventory, ref pResultHandle, itemConsume, unQuantity);
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x00006542 File Offset: 0x00004742
		public override bool ExchangeItems(ref int pResultHandle, int[] pArrayGenerate, uint[] punArrayGenerateQuantity, ulong[] pArrayDestroy, uint[] punArrayDestroyQuantity)
		{
			this.CheckIfUsable();
			pResultHandle = 0;
			return NativeEntrypoints.SteamAPI_ISteamInventory_ExchangeItems(this.m_pSteamInventory, ref pResultHandle, pArrayGenerate, punArrayGenerateQuantity, (uint)punArrayGenerateQuantity.Length, pArrayDestroy, punArrayDestroyQuantity, (uint)punArrayDestroyQuantity.Length);
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00006566 File Offset: 0x00004766
		public override bool TransferItemQuantity(ref int pResultHandle, ulong itemIdSource, uint unQuantity, ulong itemIdDest)
		{
			this.CheckIfUsable();
			pResultHandle = 0;
			return NativeEntrypoints.SteamAPI_ISteamInventory_TransferItemQuantity(this.m_pSteamInventory, ref pResultHandle, itemIdSource, unQuantity, itemIdDest);
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00006581 File Offset: 0x00004781
		public override void SendItemDropHeartbeat()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamInventory_SendItemDropHeartbeat(this.m_pSteamInventory);
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00006594 File Offset: 0x00004794
		public override bool TriggerItemDrop(ref int pResultHandle, int dropListDefinition)
		{
			this.CheckIfUsable();
			pResultHandle = 0;
			return NativeEntrypoints.SteamAPI_ISteamInventory_TriggerItemDrop(this.m_pSteamInventory, ref pResultHandle, dropListDefinition);
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x000065AC File Offset: 0x000047AC
		public override bool TradeItems(ref int pResultHandle, ulong steamIDTradePartner, ulong[] pArrayGive, uint[] pArrayGiveQuantity, ulong[] pArrayGet, uint[] pArrayGetQuantity)
		{
			this.CheckIfUsable();
			pResultHandle = 0;
			return NativeEntrypoints.SteamAPI_ISteamInventory_TradeItems(this.m_pSteamInventory, ref pResultHandle, steamIDTradePartner, pArrayGive, pArrayGiveQuantity, (uint)pArrayGiveQuantity.Length, pArrayGet, pArrayGetQuantity, (uint)pArrayGetQuantity.Length);
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x000065DE File Offset: 0x000047DE
		public override bool LoadItemDefinitions()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamInventory_LoadItemDefinitions(this.m_pSteamInventory);
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x000065F4 File Offset: 0x000047F4
		public override bool GetItemDefinitionIDs(out int[] pItemDefIDs)
		{
			this.CheckIfUsable();
			uint num = 0U;
			NativeEntrypoints.SteamAPI_ISteamInventory_GetItemDefinitionIDs(this.m_pSteamInventory, null, ref num);
			pItemDefIDs = new int[num];
			return NativeEntrypoints.SteamAPI_ISteamInventory_GetItemDefinitionIDs(this.m_pSteamInventory, pItemDefIDs, ref num);
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00006630 File Offset: 0x00004830
		public override bool GetItemDefinitionProperty(int iDefinition, string pchPropertyName, out string pchValueBuffer)
		{
			this.CheckIfUsable();
			uint num = 0U;
			NativeEntrypoints.SteamAPI_ISteamInventory_GetItemDefinitionProperty(this.m_pSteamInventory, iDefinition, pchPropertyName, null, ref num);
			StringBuilder stringBuilder = new StringBuilder((int)num);
			bool flag = NativeEntrypoints.SteamAPI_ISteamInventory_GetItemDefinitionProperty(this.m_pSteamInventory, iDefinition, pchPropertyName, stringBuilder, ref num);
			pchValueBuffer = stringBuilder.ToString();
			return flag;
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00006675 File Offset: 0x00004875
		public override ulong RequestEligiblePromoItemDefinitionsIDs(ulong steamID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamInventory_RequestEligiblePromoItemDefinitionsIDs(this.m_pSteamInventory, steamID);
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0000668C File Offset: 0x0000488C
		public override bool GetEligiblePromoItemDefinitionIDs(ulong steamID, out int[] pItemDefIDs)
		{
			this.CheckIfUsable();
			uint num = 0U;
			NativeEntrypoints.SteamAPI_ISteamInventory_GetEligiblePromoItemDefinitionIDs(this.m_pSteamInventory, steamID, null, ref num);
			pItemDefIDs = new int[num];
			return NativeEntrypoints.SteamAPI_ISteamInventory_GetEligiblePromoItemDefinitionIDs(this.m_pSteamInventory, steamID, pItemDefIDs, ref num);
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x000066C9 File Offset: 0x000048C9
		public override ulong StartPurchase(int[] pArrayItemDefs, uint[] punArrayQuantity)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamInventory_StartPurchase(this.m_pSteamInventory, pArrayItemDefs, punArrayQuantity, (uint)punArrayQuantity.Length);
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x000066E1 File Offset: 0x000048E1
		public override ulong RequestPrices()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamInventory_RequestPrices(this.m_pSteamInventory);
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x000066F4 File Offset: 0x000048F4
		public override uint GetNumItemsWithPrices()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamInventory_GetNumItemsWithPrices(this.m_pSteamInventory);
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00006707 File Offset: 0x00004907
		public override bool GetItemsWithPrices(out int[] pArrayItemDefs, out ulong[] pPrices, uint unArrayLength)
		{
			this.CheckIfUsable();
			pArrayItemDefs = null;
			pPrices = null;
			NativeEntrypoints.SteamAPI_ISteamInventory_GetItemsWithPrices(this.m_pSteamInventory, pArrayItemDefs, null, unArrayLength);
			pArrayItemDefs = new int[0];
			pPrices = new ulong[0];
			return NativeEntrypoints.SteamAPI_ISteamInventory_GetItemsWithPrices(this.m_pSteamInventory, pArrayItemDefs, pPrices, unArrayLength);
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00006745 File Offset: 0x00004945
		public override bool GetItemPrice(int iDefinition, ref ulong pPrice)
		{
			this.CheckIfUsable();
			pPrice = 0UL;
			return NativeEntrypoints.SteamAPI_ISteamInventory_GetItemPrice(this.m_pSteamInventory, iDefinition, ref pPrice);
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0000675E File Offset: 0x0000495E
		public override ulong StartUpdateProperties()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamInventory_StartUpdateProperties(this.m_pSteamInventory);
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00006771 File Offset: 0x00004971
		public override bool RemoveProperty(ulong handle, ulong nItemID, string pchPropertyName)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamInventory_RemoveProperty(this.m_pSteamInventory, handle, nItemID, pchPropertyName);
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00006787 File Offset: 0x00004987
		public override bool SetProperty(ulong handle, ulong nItemID, string pchPropertyName, string pchPropertyValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamInventory_SetProperty(this.m_pSteamInventory, handle, nItemID, pchPropertyName, pchPropertyValue);
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x0000679F File Offset: 0x0000499F
		public override bool SetProperty0(ulong handle, ulong nItemID, string pchPropertyName, bool bValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamInventory_SetProperty0(this.m_pSteamInventory, handle, nItemID, pchPropertyName, bValue);
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x000067B7 File Offset: 0x000049B7
		public override bool SetProperty1(ulong handle, ulong nItemID, string pchPropertyName, long nValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamInventory_SetProperty1(this.m_pSteamInventory, handle, nItemID, pchPropertyName, nValue);
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x000067CF File Offset: 0x000049CF
		public override bool SetProperty2(ulong handle, ulong nItemID, string pchPropertyName, float flValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamInventory_SetProperty2(this.m_pSteamInventory, handle, nItemID, pchPropertyName, flValue);
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x000067E7 File Offset: 0x000049E7
		public override bool SubmitUpdateProperties(ulong handle, ref int pResultHandle)
		{
			this.CheckIfUsable();
			pResultHandle = 0;
			return NativeEntrypoints.SteamAPI_ISteamInventory_SubmitUpdateProperties(this.m_pSteamInventory, handle, ref pResultHandle);
		}

		// Token: 0x04000042 RID: 66
		private IntPtr m_pSteamInventory;
	}
}
