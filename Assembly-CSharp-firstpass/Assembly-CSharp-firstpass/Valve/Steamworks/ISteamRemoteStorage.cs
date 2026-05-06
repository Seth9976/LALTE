using System;
using System.Text;

namespace Valve.Steamworks
{
	// Token: 0x0200001E RID: 30
	public abstract class ISteamRemoteStorage
	{
		// Token: 0x0600011F RID: 287
		public abstract IntPtr GetIntPtr();

		// Token: 0x06000120 RID: 288
		public abstract bool FileWrite(string pchFile, IntPtr pvData, int cubData);

		// Token: 0x06000121 RID: 289
		public abstract int FileRead(string pchFile, IntPtr pvData, int cubDataToRead);

		// Token: 0x06000122 RID: 290
		public abstract ulong FileWriteAsync(string pchFile, IntPtr pvData, uint cubData);

		// Token: 0x06000123 RID: 291
		public abstract ulong FileReadAsync(string pchFile, uint nOffset, uint cubToRead);

		// Token: 0x06000124 RID: 292
		public abstract bool FileReadAsyncComplete(ulong hReadCall, IntPtr pvBuffer, uint cubToRead);

		// Token: 0x06000125 RID: 293
		public abstract bool FileForget(string pchFile);

		// Token: 0x06000126 RID: 294
		public abstract bool FileDelete(string pchFile);

		// Token: 0x06000127 RID: 295
		public abstract ulong FileShare(string pchFile);

		// Token: 0x06000128 RID: 296
		public abstract bool SetSyncPlatforms(string pchFile, uint eRemoteStoragePlatform);

		// Token: 0x06000129 RID: 297
		public abstract ulong FileWriteStreamOpen(string pchFile);

		// Token: 0x0600012A RID: 298
		public abstract bool FileWriteStreamWriteChunk(ulong writeHandle, IntPtr pvData, int cubData);

		// Token: 0x0600012B RID: 299
		public abstract bool FileWriteStreamClose(ulong writeHandle);

		// Token: 0x0600012C RID: 300
		public abstract bool FileWriteStreamCancel(ulong writeHandle);

		// Token: 0x0600012D RID: 301
		public abstract bool FileExists(string pchFile);

		// Token: 0x0600012E RID: 302
		public abstract bool FilePersisted(string pchFile);

		// Token: 0x0600012F RID: 303
		public abstract int GetFileSize(string pchFile);

		// Token: 0x06000130 RID: 304
		public abstract long GetFileTimestamp(string pchFile);

		// Token: 0x06000131 RID: 305
		public abstract uint GetSyncPlatforms(string pchFile);

		// Token: 0x06000132 RID: 306
		public abstract int GetFileCount();

		// Token: 0x06000133 RID: 307
		public abstract string GetFileNameAndSize(int iFile, ref int pnFileSizeInBytes);

		// Token: 0x06000134 RID: 308
		public abstract bool GetQuota(ref ulong pnTotalBytes, ref ulong puAvailableBytes);

		// Token: 0x06000135 RID: 309
		public abstract bool IsCloudEnabledForAccount();

		// Token: 0x06000136 RID: 310
		public abstract bool IsCloudEnabledForApp();

		// Token: 0x06000137 RID: 311
		public abstract void SetCloudEnabledForApp(bool bEnabled);

		// Token: 0x06000138 RID: 312
		public abstract ulong UGCDownload(ulong hContent, uint unPriority);

		// Token: 0x06000139 RID: 313
		public abstract bool GetUGCDownloadProgress(ulong hContent, ref int pnBytesDownloaded, ref int pnBytesExpected);

		// Token: 0x0600013A RID: 314
		public abstract bool GetUGCDetails(ulong hContent, ref uint pnAppID, StringBuilder ppchName, ref int pnFileSizeInBytes, out CSteamID pSteamIDOwner);

		// Token: 0x0600013B RID: 315
		public abstract int UGCRead(ulong hContent, IntPtr pvData, int cubDataToRead, uint cOffset, uint eAction);

		// Token: 0x0600013C RID: 316
		public abstract int GetCachedUGCCount();

		// Token: 0x0600013D RID: 317
		public abstract ulong GetCachedUGCHandle(int iCachedContent);

		// Token: 0x0600013E RID: 318
		public abstract ulong PublishWorkshopFile(string pchFile, string pchPreviewFile, uint nConsumerAppId, string pchTitle, string pchDescription, uint eVisibility, ref SteamParamStringArray_t pTags, uint eWorkshopFileType);

		// Token: 0x0600013F RID: 319
		public abstract ulong CreatePublishedFileUpdateRequest(ulong unPublishedFileId);

		// Token: 0x06000140 RID: 320
		public abstract bool UpdatePublishedFileFile(ulong updateHandle, string pchFile);

		// Token: 0x06000141 RID: 321
		public abstract bool UpdatePublishedFilePreviewFile(ulong updateHandle, string pchPreviewFile);

		// Token: 0x06000142 RID: 322
		public abstract bool UpdatePublishedFileTitle(ulong updateHandle, string pchTitle);

		// Token: 0x06000143 RID: 323
		public abstract bool UpdatePublishedFileDescription(ulong updateHandle, string pchDescription);

		// Token: 0x06000144 RID: 324
		public abstract bool UpdatePublishedFileVisibility(ulong updateHandle, uint eVisibility);

		// Token: 0x06000145 RID: 325
		public abstract bool UpdatePublishedFileTags(ulong updateHandle, ref SteamParamStringArray_t pTags);

		// Token: 0x06000146 RID: 326
		public abstract ulong CommitPublishedFileUpdate(ulong updateHandle);

		// Token: 0x06000147 RID: 327
		public abstract ulong GetPublishedFileDetails(ulong unPublishedFileId, uint unMaxSecondsOld);

		// Token: 0x06000148 RID: 328
		public abstract ulong DeletePublishedFile(ulong unPublishedFileId);

		// Token: 0x06000149 RID: 329
		public abstract ulong EnumerateUserPublishedFiles(uint unStartIndex);

		// Token: 0x0600014A RID: 330
		public abstract ulong SubscribePublishedFile(ulong unPublishedFileId);

		// Token: 0x0600014B RID: 331
		public abstract ulong EnumerateUserSubscribedFiles(uint unStartIndex);

		// Token: 0x0600014C RID: 332
		public abstract ulong UnsubscribePublishedFile(ulong unPublishedFileId);

		// Token: 0x0600014D RID: 333
		public abstract bool UpdatePublishedFileSetChangeDescription(ulong updateHandle, string pchChangeDescription);

		// Token: 0x0600014E RID: 334
		public abstract ulong GetPublishedItemVoteDetails(ulong unPublishedFileId);

		// Token: 0x0600014F RID: 335
		public abstract ulong UpdateUserPublishedItemVote(ulong unPublishedFileId, bool bVoteUp);

		// Token: 0x06000150 RID: 336
		public abstract ulong GetUserPublishedItemVoteDetails(ulong unPublishedFileId);

		// Token: 0x06000151 RID: 337
		public abstract ulong EnumerateUserSharedWorkshopFiles(ulong steamId, uint unStartIndex, ref SteamParamStringArray_t pRequiredTags, ref SteamParamStringArray_t pExcludedTags);

		// Token: 0x06000152 RID: 338
		public abstract ulong PublishVideo(uint eVideoProvider, string pchVideoAccount, string pchVideoIdentifier, string pchPreviewFile, uint nConsumerAppId, string pchTitle, string pchDescription, uint eVisibility, ref SteamParamStringArray_t pTags);

		// Token: 0x06000153 RID: 339
		public abstract ulong SetUserPublishedFileAction(ulong unPublishedFileId, uint eAction);

		// Token: 0x06000154 RID: 340
		public abstract ulong EnumeratePublishedFilesByUserAction(uint eAction, uint unStartIndex);

		// Token: 0x06000155 RID: 341
		public abstract ulong EnumeratePublishedWorkshopFiles(uint eEnumerationType, uint unStartIndex, uint unCount, uint unDays, ref SteamParamStringArray_t pTags, ref SteamParamStringArray_t pUserTags);

		// Token: 0x06000156 RID: 342
		public abstract ulong UGCDownloadToLocation(ulong hContent, string pchLocation, uint unPriority);
	}
}
