using System;

namespace Valve.Steamworks
{
	// Token: 0x02000027 RID: 39
	public abstract class ISteamUGC
	{
		// Token: 0x0600022D RID: 557
		public abstract IntPtr GetIntPtr();

		// Token: 0x0600022E RID: 558
		public abstract ulong CreateQueryUserUGCRequest(uint unAccountID, uint eListType, uint eMatchingUGCType, uint eSortOrder, uint nCreatorAppID, uint nConsumerAppID, uint unPage);

		// Token: 0x0600022F RID: 559
		public abstract ulong CreateQueryAllUGCRequest(uint eQueryType, uint eMatchingeMatchingUGCTypeFileType, uint nCreatorAppID, uint nConsumerAppID, uint unPage);

		// Token: 0x06000230 RID: 560
		public abstract ulong CreateQueryUGCDetailsRequest(ref ulong pvecPublishedFileID, uint unNumPublishedFileIDs);

		// Token: 0x06000231 RID: 561
		public abstract ulong SendQueryUGCRequest(ulong handle);

		// Token: 0x06000232 RID: 562
		public abstract bool GetQueryUGCResult(ulong handle, uint index, ref SteamUGCDetails_t pDetails);

		// Token: 0x06000233 RID: 563
		public abstract bool GetQueryUGCPreviewURL(ulong handle, uint index, out string pchURL);

		// Token: 0x06000234 RID: 564
		public abstract bool GetQueryUGCMetadata(ulong handle, uint index, out string pchMetadata);

		// Token: 0x06000235 RID: 565
		public abstract bool GetQueryUGCChildren(ulong handle, uint index, ref ulong pvecPublishedFileID, uint cMaxEntries);

		// Token: 0x06000236 RID: 566
		public abstract bool GetQueryUGCStatistic(ulong handle, uint index, uint eStatType, ref ulong pStatValue);

		// Token: 0x06000237 RID: 567
		public abstract uint GetQueryUGCNumAdditionalPreviews(ulong handle, uint index);

		// Token: 0x06000238 RID: 568
		public abstract bool GetQueryUGCAdditionalPreview(ulong handle, uint index, uint previewIndex, out string pchURLOrVideoID, out string pchOriginalFileName, uint cchOriginalFileNameSize, ref uint pPreviewType);

		// Token: 0x06000239 RID: 569
		public abstract uint GetQueryUGCNumKeyValueTags(ulong handle, uint index);

		// Token: 0x0600023A RID: 570
		public abstract bool GetQueryUGCKeyValueTag(ulong handle, uint index, uint keyValueTagIndex, out string pchKey, out string pchValue);

		// Token: 0x0600023B RID: 571
		public abstract bool ReleaseQueryUGCRequest(ulong handle);

		// Token: 0x0600023C RID: 572
		public abstract bool AddRequiredTag(ulong handle, string pTagName);

		// Token: 0x0600023D RID: 573
		public abstract bool AddExcludedTag(ulong handle, string pTagName);

		// Token: 0x0600023E RID: 574
		public abstract bool SetReturnOnlyIDs(ulong handle, bool bReturnOnlyIDs);

		// Token: 0x0600023F RID: 575
		public abstract bool SetReturnKeyValueTags(ulong handle, bool bReturnKeyValueTags);

		// Token: 0x06000240 RID: 576
		public abstract bool SetReturnLongDescription(ulong handle, bool bReturnLongDescription);

		// Token: 0x06000241 RID: 577
		public abstract bool SetReturnMetadata(ulong handle, bool bReturnMetadata);

		// Token: 0x06000242 RID: 578
		public abstract bool SetReturnChildren(ulong handle, bool bReturnChildren);

		// Token: 0x06000243 RID: 579
		public abstract bool SetReturnAdditionalPreviews(ulong handle, bool bReturnAdditionalPreviews);

		// Token: 0x06000244 RID: 580
		public abstract bool SetReturnTotalOnly(ulong handle, bool bReturnTotalOnly);

		// Token: 0x06000245 RID: 581
		public abstract bool SetReturnPlaytimeStats(ulong handle, uint unDays);

		// Token: 0x06000246 RID: 582
		public abstract bool SetLanguage(ulong handle, string pchLanguage);

		// Token: 0x06000247 RID: 583
		public abstract bool SetAllowCachedResponse(ulong handle, uint unMaxAgeSeconds);

		// Token: 0x06000248 RID: 584
		public abstract bool SetCloudFileNameFilter(ulong handle, string pMatchCloudFileName);

		// Token: 0x06000249 RID: 585
		public abstract bool SetMatchAnyTag(ulong handle, bool bMatchAnyTag);

		// Token: 0x0600024A RID: 586
		public abstract bool SetSearchText(ulong handle, string pSearchText);

		// Token: 0x0600024B RID: 587
		public abstract bool SetRankedByTrendDays(ulong handle, uint unDays);

		// Token: 0x0600024C RID: 588
		public abstract bool AddRequiredKeyValueTag(ulong handle, string pKey, string pValue);

		// Token: 0x0600024D RID: 589
		public abstract ulong RequestUGCDetails(ulong nPublishedFileID, uint unMaxAgeSeconds);

		// Token: 0x0600024E RID: 590
		public abstract ulong CreateItem(uint nConsumerAppId, uint eFileType);

		// Token: 0x0600024F RID: 591
		public abstract ulong StartItemUpdate(uint nConsumerAppId, ulong nPublishedFileID);

		// Token: 0x06000250 RID: 592
		public abstract bool SetItemTitle(ulong handle, string pchTitle);

		// Token: 0x06000251 RID: 593
		public abstract bool SetItemDescription(ulong handle, string pchDescription);

		// Token: 0x06000252 RID: 594
		public abstract bool SetItemUpdateLanguage(ulong handle, string pchLanguage);

		// Token: 0x06000253 RID: 595
		public abstract bool SetItemMetadata(ulong handle, string pchMetaData);

		// Token: 0x06000254 RID: 596
		public abstract bool SetItemVisibility(ulong handle, uint eVisibility);

		// Token: 0x06000255 RID: 597
		public abstract bool SetItemTags(ulong updateHandle, ref SteamParamStringArray_t pTags);

		// Token: 0x06000256 RID: 598
		public abstract bool SetItemContent(ulong handle, string pszContentFolder);

		// Token: 0x06000257 RID: 599
		public abstract bool SetItemPreview(ulong handle, string pszPreviewFile);

		// Token: 0x06000258 RID: 600
		public abstract bool RemoveItemKeyValueTags(ulong handle, string pchKey);

		// Token: 0x06000259 RID: 601
		public abstract bool AddItemKeyValueTag(ulong handle, string pchKey, string pchValue);

		// Token: 0x0600025A RID: 602
		public abstract bool AddItemPreviewFile(ulong handle, string pszPreviewFile, uint type);

		// Token: 0x0600025B RID: 603
		public abstract bool AddItemPreviewVideo(ulong handle, string pszVideoID);

		// Token: 0x0600025C RID: 604
		public abstract bool UpdateItemPreviewFile(ulong handle, uint index, string pszPreviewFile);

		// Token: 0x0600025D RID: 605
		public abstract bool UpdateItemPreviewVideo(ulong handle, uint index, string pszVideoID);

		// Token: 0x0600025E RID: 606
		public abstract bool RemoveItemPreview(ulong handle, uint index);

		// Token: 0x0600025F RID: 607
		public abstract ulong SubmitItemUpdate(ulong handle, string pchChangeNote);

		// Token: 0x06000260 RID: 608
		public abstract uint GetItemUpdateProgress(ulong handle, ref ulong punBytesProcessed, ref ulong punBytesTotal);

		// Token: 0x06000261 RID: 609
		public abstract ulong SetUserItemVote(ulong nPublishedFileID, bool bVoteUp);

		// Token: 0x06000262 RID: 610
		public abstract ulong GetUserItemVote(ulong nPublishedFileID);

		// Token: 0x06000263 RID: 611
		public abstract ulong AddItemToFavorites(uint nAppId, ulong nPublishedFileID);

		// Token: 0x06000264 RID: 612
		public abstract ulong RemoveItemFromFavorites(uint nAppId, ulong nPublishedFileID);

		// Token: 0x06000265 RID: 613
		public abstract ulong SubscribeItem(ulong nPublishedFileID);

		// Token: 0x06000266 RID: 614
		public abstract ulong UnsubscribeItem(ulong nPublishedFileID);

		// Token: 0x06000267 RID: 615
		public abstract uint GetNumSubscribedItems();

		// Token: 0x06000268 RID: 616
		public abstract uint GetSubscribedItems(ref ulong pvecPublishedFileID, uint cMaxEntries);

		// Token: 0x06000269 RID: 617
		public abstract uint GetItemState(ulong nPublishedFileID);

		// Token: 0x0600026A RID: 618
		public abstract bool GetItemInstallInfo(ulong nPublishedFileID, ref ulong punSizeOnDisk, out string pchFolder, ref uint punTimeStamp);

		// Token: 0x0600026B RID: 619
		public abstract bool GetItemDownloadInfo(ulong nPublishedFileID, ref ulong punBytesDownloaded, ref ulong punBytesTotal);

		// Token: 0x0600026C RID: 620
		public abstract bool DownloadItem(ulong nPublishedFileID, bool bHighPriority);

		// Token: 0x0600026D RID: 621
		public abstract bool BInitWorkshopForGameServer(uint unWorkshopDepotID, string pszFolder);

		// Token: 0x0600026E RID: 622
		public abstract void SuspendDownloads(bool bSuspend);

		// Token: 0x0600026F RID: 623
		public abstract ulong StartPlaytimeTracking(ref ulong pvecPublishedFileID, uint unNumPublishedFileIDs);

		// Token: 0x06000270 RID: 624
		public abstract ulong StopPlaytimeTracking(ref ulong pvecPublishedFileID, uint unNumPublishedFileIDs);

		// Token: 0x06000271 RID: 625
		public abstract ulong StopPlaytimeTrackingForAllItems();

		// Token: 0x06000272 RID: 626
		public abstract ulong AddDependency(ulong nParentPublishedFileID, ulong nChildPublishedFileID);

		// Token: 0x06000273 RID: 627
		public abstract ulong RemoveDependency(ulong nParentPublishedFileID, ulong nChildPublishedFileID);

		// Token: 0x06000274 RID: 628
		public abstract ulong AddAppDependency(ulong nPublishedFileID, uint nAppID);

		// Token: 0x06000275 RID: 629
		public abstract ulong RemoveAppDependency(ulong nPublishedFileID, uint nAppID);

		// Token: 0x06000276 RID: 630
		public abstract ulong GetAppDependencies(ulong nPublishedFileID);

		// Token: 0x06000277 RID: 631
		public abstract ulong DeleteItem(ulong nPublishedFileID);
	}
}
