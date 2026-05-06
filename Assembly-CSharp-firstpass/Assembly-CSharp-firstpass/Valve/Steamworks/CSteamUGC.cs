using System;
using System.Text;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000042 RID: 66
	public class CSteamUGC : ISteamUGC
	{
		// Token: 0x0600052E RID: 1326 RVA: 0x000057F6 File Offset: 0x000039F6
		public CSteamUGC(IntPtr SteamUGC)
		{
			this.m_pSteamUGC = SteamUGC;
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x00005805 File Offset: 0x00003A05
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamUGC;
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0000580D File Offset: 0x00003A0D
		private void CheckIfUsable()
		{
			if (this.m_pSteamUGC == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0000582C File Offset: 0x00003A2C
		public override ulong CreateQueryUserUGCRequest(uint unAccountID, uint eListType, uint eMatchingUGCType, uint eSortOrder, uint nCreatorAppID, uint nConsumerAppID, uint unPage)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_CreateQueryUserUGCRequest(this.m_pSteamUGC, unAccountID, eListType, eMatchingUGCType, eSortOrder, nCreatorAppID, nConsumerAppID, unPage);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0000584A File Offset: 0x00003A4A
		public override ulong CreateQueryAllUGCRequest(uint eQueryType, uint eMatchingeMatchingUGCTypeFileType, uint nCreatorAppID, uint nConsumerAppID, uint unPage)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_CreateQueryAllUGCRequest(this.m_pSteamUGC, eQueryType, eMatchingeMatchingUGCTypeFileType, nCreatorAppID, nConsumerAppID, unPage);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x00005864 File Offset: 0x00003A64
		public override ulong CreateQueryUGCDetailsRequest(ref ulong pvecPublishedFileID, uint unNumPublishedFileIDs)
		{
			this.CheckIfUsable();
			pvecPublishedFileID = 0UL;
			return NativeEntrypoints.SteamAPI_ISteamUGC_CreateQueryUGCDetailsRequest(this.m_pSteamUGC, ref pvecPublishedFileID, unNumPublishedFileIDs);
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0000587D File Offset: 0x00003A7D
		public override ulong SendQueryUGCRequest(ulong handle)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SendQueryUGCRequest(this.m_pSteamUGC, handle);
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00005891 File Offset: 0x00003A91
		public override bool GetQueryUGCResult(ulong handle, uint index, ref SteamUGCDetails_t pDetails)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_GetQueryUGCResult(this.m_pSteamUGC, handle, index, ref pDetails);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x000058A8 File Offset: 0x00003AA8
		public override bool GetQueryUGCPreviewURL(ulong handle, uint index, out string pchURL)
		{
			this.CheckIfUsable();
			StringBuilder stringBuilder = new StringBuilder(2048);
			bool flag = NativeEntrypoints.SteamAPI_ISteamUGC_GetQueryUGCPreviewURL(this.m_pSteamUGC, handle, index, stringBuilder, 2048U);
			pchURL = stringBuilder.ToString();
			return flag;
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x000058E4 File Offset: 0x00003AE4
		public override bool GetQueryUGCMetadata(ulong handle, uint index, out string pchMetadata)
		{
			this.CheckIfUsable();
			StringBuilder stringBuilder = new StringBuilder(2048);
			bool flag = NativeEntrypoints.SteamAPI_ISteamUGC_GetQueryUGCMetadata(this.m_pSteamUGC, handle, index, stringBuilder, 2048U);
			pchMetadata = stringBuilder.ToString();
			return flag;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0000591D File Offset: 0x00003B1D
		public override bool GetQueryUGCChildren(ulong handle, uint index, ref ulong pvecPublishedFileID, uint cMaxEntries)
		{
			this.CheckIfUsable();
			pvecPublishedFileID = 0UL;
			return NativeEntrypoints.SteamAPI_ISteamUGC_GetQueryUGCChildren(this.m_pSteamUGC, handle, index, ref pvecPublishedFileID, cMaxEntries);
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00005939 File Offset: 0x00003B39
		public override bool GetQueryUGCStatistic(ulong handle, uint index, uint eStatType, ref ulong pStatValue)
		{
			this.CheckIfUsable();
			pStatValue = 0UL;
			return NativeEntrypoints.SteamAPI_ISteamUGC_GetQueryUGCStatistic(this.m_pSteamUGC, handle, index, eStatType, ref pStatValue);
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00005956 File Offset: 0x00003B56
		public override uint GetQueryUGCNumAdditionalPreviews(ulong handle, uint index)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_GetQueryUGCNumAdditionalPreviews(this.m_pSteamUGC, handle, index);
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0000596C File Offset: 0x00003B6C
		public override bool GetQueryUGCAdditionalPreview(ulong handle, uint index, uint previewIndex, out string pchURLOrVideoID, out string pchOriginalFileName, uint cchOriginalFileNameSize, ref uint pPreviewType)
		{
			this.CheckIfUsable();
			pPreviewType = 0U;
			StringBuilder stringBuilder = new StringBuilder(2048);
			StringBuilder stringBuilder2 = new StringBuilder(2048);
			bool flag = NativeEntrypoints.SteamAPI_ISteamUGC_GetQueryUGCAdditionalPreview(this.m_pSteamUGC, handle, index, previewIndex, stringBuilder, 2048U, stringBuilder2, cchOriginalFileNameSize, ref pPreviewType);
			pchURLOrVideoID = stringBuilder.ToString();
			pchOriginalFileName = stringBuilder2.ToString();
			return flag;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x000059C4 File Offset: 0x00003BC4
		public override uint GetQueryUGCNumKeyValueTags(ulong handle, uint index)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_GetQueryUGCNumKeyValueTags(this.m_pSteamUGC, handle, index);
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x000059DC File Offset: 0x00003BDC
		public override bool GetQueryUGCKeyValueTag(ulong handle, uint index, uint keyValueTagIndex, out string pchKey, out string pchValue)
		{
			this.CheckIfUsable();
			StringBuilder stringBuilder = new StringBuilder(2048);
			StringBuilder stringBuilder2 = new StringBuilder(2048);
			bool flag = NativeEntrypoints.SteamAPI_ISteamUGC_GetQueryUGCKeyValueTag(this.m_pSteamUGC, handle, index, keyValueTagIndex, stringBuilder, 2048U, stringBuilder2, 2048U);
			pchKey = stringBuilder.ToString();
			pchValue = stringBuilder2.ToString();
			return flag;
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x00005A31 File Offset: 0x00003C31
		public override bool ReleaseQueryUGCRequest(ulong handle)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_ReleaseQueryUGCRequest(this.m_pSteamUGC, handle);
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00005A45 File Offset: 0x00003C45
		public override bool AddRequiredTag(ulong handle, string pTagName)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_AddRequiredTag(this.m_pSteamUGC, handle, pTagName);
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00005A5A File Offset: 0x00003C5A
		public override bool AddExcludedTag(ulong handle, string pTagName)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_AddExcludedTag(this.m_pSteamUGC, handle, pTagName);
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00005A6F File Offset: 0x00003C6F
		public override bool SetReturnOnlyIDs(ulong handle, bool bReturnOnlyIDs)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetReturnOnlyIDs(this.m_pSteamUGC, handle, bReturnOnlyIDs);
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00005A84 File Offset: 0x00003C84
		public override bool SetReturnKeyValueTags(ulong handle, bool bReturnKeyValueTags)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetReturnKeyValueTags(this.m_pSteamUGC, handle, bReturnKeyValueTags);
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00005A99 File Offset: 0x00003C99
		public override bool SetReturnLongDescription(ulong handle, bool bReturnLongDescription)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetReturnLongDescription(this.m_pSteamUGC, handle, bReturnLongDescription);
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x00005AAE File Offset: 0x00003CAE
		public override bool SetReturnMetadata(ulong handle, bool bReturnMetadata)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetReturnMetadata(this.m_pSteamUGC, handle, bReturnMetadata);
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00005AC3 File Offset: 0x00003CC3
		public override bool SetReturnChildren(ulong handle, bool bReturnChildren)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetReturnChildren(this.m_pSteamUGC, handle, bReturnChildren);
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00005AD8 File Offset: 0x00003CD8
		public override bool SetReturnAdditionalPreviews(ulong handle, bool bReturnAdditionalPreviews)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetReturnAdditionalPreviews(this.m_pSteamUGC, handle, bReturnAdditionalPreviews);
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00005AED File Offset: 0x00003CED
		public override bool SetReturnTotalOnly(ulong handle, bool bReturnTotalOnly)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetReturnTotalOnly(this.m_pSteamUGC, handle, bReturnTotalOnly);
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00005B02 File Offset: 0x00003D02
		public override bool SetReturnPlaytimeStats(ulong handle, uint unDays)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetReturnPlaytimeStats(this.m_pSteamUGC, handle, unDays);
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00005B17 File Offset: 0x00003D17
		public override bool SetLanguage(ulong handle, string pchLanguage)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetLanguage(this.m_pSteamUGC, handle, pchLanguage);
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00005B2C File Offset: 0x00003D2C
		public override bool SetAllowCachedResponse(ulong handle, uint unMaxAgeSeconds)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetAllowCachedResponse(this.m_pSteamUGC, handle, unMaxAgeSeconds);
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00005B41 File Offset: 0x00003D41
		public override bool SetCloudFileNameFilter(ulong handle, string pMatchCloudFileName)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetCloudFileNameFilter(this.m_pSteamUGC, handle, pMatchCloudFileName);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00005B56 File Offset: 0x00003D56
		public override bool SetMatchAnyTag(ulong handle, bool bMatchAnyTag)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetMatchAnyTag(this.m_pSteamUGC, handle, bMatchAnyTag);
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00005B6B File Offset: 0x00003D6B
		public override bool SetSearchText(ulong handle, string pSearchText)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetSearchText(this.m_pSteamUGC, handle, pSearchText);
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00005B80 File Offset: 0x00003D80
		public override bool SetRankedByTrendDays(ulong handle, uint unDays)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetRankedByTrendDays(this.m_pSteamUGC, handle, unDays);
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00005B95 File Offset: 0x00003D95
		public override bool AddRequiredKeyValueTag(ulong handle, string pKey, string pValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_AddRequiredKeyValueTag(this.m_pSteamUGC, handle, pKey, pValue);
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00005BAB File Offset: 0x00003DAB
		public override ulong RequestUGCDetails(ulong nPublishedFileID, uint unMaxAgeSeconds)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_RequestUGCDetails(this.m_pSteamUGC, nPublishedFileID, unMaxAgeSeconds);
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00005BC0 File Offset: 0x00003DC0
		public override ulong CreateItem(uint nConsumerAppId, uint eFileType)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_CreateItem(this.m_pSteamUGC, nConsumerAppId, eFileType);
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00005BD5 File Offset: 0x00003DD5
		public override ulong StartItemUpdate(uint nConsumerAppId, ulong nPublishedFileID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_StartItemUpdate(this.m_pSteamUGC, nConsumerAppId, nPublishedFileID);
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00005BEA File Offset: 0x00003DEA
		public override bool SetItemTitle(ulong handle, string pchTitle)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetItemTitle(this.m_pSteamUGC, handle, pchTitle);
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00005BFF File Offset: 0x00003DFF
		public override bool SetItemDescription(ulong handle, string pchDescription)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetItemDescription(this.m_pSteamUGC, handle, pchDescription);
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00005C14 File Offset: 0x00003E14
		public override bool SetItemUpdateLanguage(ulong handle, string pchLanguage)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetItemUpdateLanguage(this.m_pSteamUGC, handle, pchLanguage);
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x00005C29 File Offset: 0x00003E29
		public override bool SetItemMetadata(ulong handle, string pchMetaData)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetItemMetadata(this.m_pSteamUGC, handle, pchMetaData);
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00005C3E File Offset: 0x00003E3E
		public override bool SetItemVisibility(ulong handle, uint eVisibility)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetItemVisibility(this.m_pSteamUGC, handle, eVisibility);
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x00005C53 File Offset: 0x00003E53
		public override bool SetItemTags(ulong updateHandle, ref SteamParamStringArray_t pTags)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetItemTags(this.m_pSteamUGC, updateHandle, ref pTags);
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x00005C68 File Offset: 0x00003E68
		public override bool SetItemContent(ulong handle, string pszContentFolder)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetItemContent(this.m_pSteamUGC, handle, pszContentFolder);
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00005C7D File Offset: 0x00003E7D
		public override bool SetItemPreview(ulong handle, string pszPreviewFile)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetItemPreview(this.m_pSteamUGC, handle, pszPreviewFile);
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x00005C92 File Offset: 0x00003E92
		public override bool RemoveItemKeyValueTags(ulong handle, string pchKey)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_RemoveItemKeyValueTags(this.m_pSteamUGC, handle, pchKey);
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00005CA7 File Offset: 0x00003EA7
		public override bool AddItemKeyValueTag(ulong handle, string pchKey, string pchValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_AddItemKeyValueTag(this.m_pSteamUGC, handle, pchKey, pchValue);
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x00005CBD File Offset: 0x00003EBD
		public override bool AddItemPreviewFile(ulong handle, string pszPreviewFile, uint type)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_AddItemPreviewFile(this.m_pSteamUGC, handle, pszPreviewFile, type);
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00005CD3 File Offset: 0x00003ED3
		public override bool AddItemPreviewVideo(ulong handle, string pszVideoID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_AddItemPreviewVideo(this.m_pSteamUGC, handle, pszVideoID);
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x00005CE8 File Offset: 0x00003EE8
		public override bool UpdateItemPreviewFile(ulong handle, uint index, string pszPreviewFile)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_UpdateItemPreviewFile(this.m_pSteamUGC, handle, index, pszPreviewFile);
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x00005CFE File Offset: 0x00003EFE
		public override bool UpdateItemPreviewVideo(ulong handle, uint index, string pszVideoID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_UpdateItemPreviewVideo(this.m_pSteamUGC, handle, index, pszVideoID);
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00005D14 File Offset: 0x00003F14
		public override bool RemoveItemPreview(ulong handle, uint index)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_RemoveItemPreview(this.m_pSteamUGC, handle, index);
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x00005D29 File Offset: 0x00003F29
		public override ulong SubmitItemUpdate(ulong handle, string pchChangeNote)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SubmitItemUpdate(this.m_pSteamUGC, handle, pchChangeNote);
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00005D3E File Offset: 0x00003F3E
		public override uint GetItemUpdateProgress(ulong handle, ref ulong punBytesProcessed, ref ulong punBytesTotal)
		{
			this.CheckIfUsable();
			punBytesProcessed = 0UL;
			punBytesTotal = 0UL;
			return NativeEntrypoints.SteamAPI_ISteamUGC_GetItemUpdateProgress(this.m_pSteamUGC, handle, ref punBytesProcessed, ref punBytesTotal);
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x00005D5C File Offset: 0x00003F5C
		public override ulong SetUserItemVote(ulong nPublishedFileID, bool bVoteUp)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SetUserItemVote(this.m_pSteamUGC, nPublishedFileID, bVoteUp);
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00005D71 File Offset: 0x00003F71
		public override ulong GetUserItemVote(ulong nPublishedFileID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_GetUserItemVote(this.m_pSteamUGC, nPublishedFileID);
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00005D85 File Offset: 0x00003F85
		public override ulong AddItemToFavorites(uint nAppId, ulong nPublishedFileID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_AddItemToFavorites(this.m_pSteamUGC, nAppId, nPublishedFileID);
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x00005D9A File Offset: 0x00003F9A
		public override ulong RemoveItemFromFavorites(uint nAppId, ulong nPublishedFileID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_RemoveItemFromFavorites(this.m_pSteamUGC, nAppId, nPublishedFileID);
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00005DAF File Offset: 0x00003FAF
		public override ulong SubscribeItem(ulong nPublishedFileID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_SubscribeItem(this.m_pSteamUGC, nPublishedFileID);
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00005DC3 File Offset: 0x00003FC3
		public override ulong UnsubscribeItem(ulong nPublishedFileID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_UnsubscribeItem(this.m_pSteamUGC, nPublishedFileID);
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00005DD7 File Offset: 0x00003FD7
		public override uint GetNumSubscribedItems()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_GetNumSubscribedItems(this.m_pSteamUGC);
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x00005DEA File Offset: 0x00003FEA
		public override uint GetSubscribedItems(ref ulong pvecPublishedFileID, uint cMaxEntries)
		{
			this.CheckIfUsable();
			pvecPublishedFileID = 0UL;
			return NativeEntrypoints.SteamAPI_ISteamUGC_GetSubscribedItems(this.m_pSteamUGC, ref pvecPublishedFileID, cMaxEntries);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00005E03 File Offset: 0x00004003
		public override uint GetItemState(ulong nPublishedFileID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_GetItemState(this.m_pSteamUGC, nPublishedFileID);
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00005E18 File Offset: 0x00004018
		public override bool GetItemInstallInfo(ulong nPublishedFileID, ref ulong punSizeOnDisk, out string pchFolder, ref uint punTimeStamp)
		{
			this.CheckIfUsable();
			punSizeOnDisk = 0UL;
			punTimeStamp = 0U;
			StringBuilder stringBuilder = new StringBuilder(2048);
			bool flag = NativeEntrypoints.SteamAPI_ISteamUGC_GetItemInstallInfo(this.m_pSteamUGC, nPublishedFileID, ref punSizeOnDisk, stringBuilder, 2048U, ref punTimeStamp);
			pchFolder = stringBuilder.ToString();
			return flag;
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x00005E5B File Offset: 0x0000405B
		public override bool GetItemDownloadInfo(ulong nPublishedFileID, ref ulong punBytesDownloaded, ref ulong punBytesTotal)
		{
			this.CheckIfUsable();
			punBytesDownloaded = 0UL;
			punBytesTotal = 0UL;
			return NativeEntrypoints.SteamAPI_ISteamUGC_GetItemDownloadInfo(this.m_pSteamUGC, nPublishedFileID, ref punBytesDownloaded, ref punBytesTotal);
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00005E79 File Offset: 0x00004079
		public override bool DownloadItem(ulong nPublishedFileID, bool bHighPriority)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_DownloadItem(this.m_pSteamUGC, nPublishedFileID, bHighPriority);
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00005E8E File Offset: 0x0000408E
		public override bool BInitWorkshopForGameServer(uint unWorkshopDepotID, string pszFolder)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_BInitWorkshopForGameServer(this.m_pSteamUGC, unWorkshopDepotID, pszFolder);
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x00005EA3 File Offset: 0x000040A3
		public override void SuspendDownloads(bool bSuspend)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamUGC_SuspendDownloads(this.m_pSteamUGC, bSuspend);
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00005EB7 File Offset: 0x000040B7
		public override ulong StartPlaytimeTracking(ref ulong pvecPublishedFileID, uint unNumPublishedFileIDs)
		{
			this.CheckIfUsable();
			pvecPublishedFileID = 0UL;
			return NativeEntrypoints.SteamAPI_ISteamUGC_StartPlaytimeTracking(this.m_pSteamUGC, ref pvecPublishedFileID, unNumPublishedFileIDs);
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00005ED0 File Offset: 0x000040D0
		public override ulong StopPlaytimeTracking(ref ulong pvecPublishedFileID, uint unNumPublishedFileIDs)
		{
			this.CheckIfUsable();
			pvecPublishedFileID = 0UL;
			return NativeEntrypoints.SteamAPI_ISteamUGC_StopPlaytimeTracking(this.m_pSteamUGC, ref pvecPublishedFileID, unNumPublishedFileIDs);
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00005EE9 File Offset: 0x000040E9
		public override ulong StopPlaytimeTrackingForAllItems()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_StopPlaytimeTrackingForAllItems(this.m_pSteamUGC);
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00005EFC File Offset: 0x000040FC
		public override ulong AddDependency(ulong nParentPublishedFileID, ulong nChildPublishedFileID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_AddDependency(this.m_pSteamUGC, nParentPublishedFileID, nChildPublishedFileID);
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x00005F11 File Offset: 0x00004111
		public override ulong RemoveDependency(ulong nParentPublishedFileID, ulong nChildPublishedFileID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_RemoveDependency(this.m_pSteamUGC, nParentPublishedFileID, nChildPublishedFileID);
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x00005F26 File Offset: 0x00004126
		public override ulong AddAppDependency(ulong nPublishedFileID, uint nAppID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_AddAppDependency(this.m_pSteamUGC, nPublishedFileID, nAppID);
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00005F3B File Offset: 0x0000413B
		public override ulong RemoveAppDependency(ulong nPublishedFileID, uint nAppID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_RemoveAppDependency(this.m_pSteamUGC, nPublishedFileID, nAppID);
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00005F50 File Offset: 0x00004150
		public override ulong GetAppDependencies(ulong nPublishedFileID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_GetAppDependencies(this.m_pSteamUGC, nPublishedFileID);
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00005F64 File Offset: 0x00004164
		public override ulong DeleteItem(ulong nPublishedFileID)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamUGC_DeleteItem(this.m_pSteamUGC, nPublishedFileID);
		}

		// Token: 0x0400003F RID: 63
		private IntPtr m_pSteamUGC;
	}
}
