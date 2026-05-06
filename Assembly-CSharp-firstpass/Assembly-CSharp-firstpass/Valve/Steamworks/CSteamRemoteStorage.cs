using System;
using System.Runtime.InteropServices;
using System.Text;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000039 RID: 57
	public class CSteamRemoteStorage : ISteamRemoteStorage
	{
		// Token: 0x06000417 RID: 1047 RVA: 0x0000402E File Offset: 0x0000222E
		public CSteamRemoteStorage(IntPtr SteamRemoteStorage)
		{
			this.m_pSteamRemoteStorage = SteamRemoteStorage;
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0000403D File Offset: 0x0000223D
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamRemoteStorage;
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00004045 File Offset: 0x00002245
		private void CheckIfUsable()
		{
			if (this.m_pSteamRemoteStorage == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00004064 File Offset: 0x00002264
		public override bool FileWrite(string pchFile, IntPtr pvData, int cubData)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_FileWrite(this.m_pSteamRemoteStorage, pchFile, pvData, cubData);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0000407A File Offset: 0x0000227A
		public override int FileRead(string pchFile, IntPtr pvData, int cubDataToRead)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_FileRead(this.m_pSteamRemoteStorage, pchFile, pvData, cubDataToRead);
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00004090 File Offset: 0x00002290
		public override ulong FileWriteAsync(string pchFile, IntPtr pvData, uint cubData)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_FileWriteAsync(this.m_pSteamRemoteStorage, pchFile, pvData, cubData);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x000040A6 File Offset: 0x000022A6
		public override ulong FileReadAsync(string pchFile, uint nOffset, uint cubToRead)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_FileReadAsync(this.m_pSteamRemoteStorage, pchFile, nOffset, cubToRead);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x000040BC File Offset: 0x000022BC
		public override bool FileReadAsyncComplete(ulong hReadCall, IntPtr pvBuffer, uint cubToRead)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_FileReadAsyncComplete(this.m_pSteamRemoteStorage, hReadCall, pvBuffer, cubToRead);
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x000040D2 File Offset: 0x000022D2
		public override bool FileForget(string pchFile)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_FileForget(this.m_pSteamRemoteStorage, pchFile);
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x000040E6 File Offset: 0x000022E6
		public override bool FileDelete(string pchFile)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_FileDelete(this.m_pSteamRemoteStorage, pchFile);
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x000040FA File Offset: 0x000022FA
		public override ulong FileShare(string pchFile)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_FileShare(this.m_pSteamRemoteStorage, pchFile);
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0000410E File Offset: 0x0000230E
		public override bool SetSyncPlatforms(string pchFile, uint eRemoteStoragePlatform)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_SetSyncPlatforms(this.m_pSteamRemoteStorage, pchFile, eRemoteStoragePlatform);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00004123 File Offset: 0x00002323
		public override ulong FileWriteStreamOpen(string pchFile)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_FileWriteStreamOpen(this.m_pSteamRemoteStorage, pchFile);
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00004137 File Offset: 0x00002337
		public override bool FileWriteStreamWriteChunk(ulong writeHandle, IntPtr pvData, int cubData)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_FileWriteStreamWriteChunk(this.m_pSteamRemoteStorage, writeHandle, pvData, cubData);
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0000414D File Offset: 0x0000234D
		public override bool FileWriteStreamClose(ulong writeHandle)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_FileWriteStreamClose(this.m_pSteamRemoteStorage, writeHandle);
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00004161 File Offset: 0x00002361
		public override bool FileWriteStreamCancel(ulong writeHandle)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_FileWriteStreamCancel(this.m_pSteamRemoteStorage, writeHandle);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00004175 File Offset: 0x00002375
		public override bool FileExists(string pchFile)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_FileExists(this.m_pSteamRemoteStorage, pchFile);
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00004189 File Offset: 0x00002389
		public override bool FilePersisted(string pchFile)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_FilePersisted(this.m_pSteamRemoteStorage, pchFile);
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0000419D File Offset: 0x0000239D
		public override int GetFileSize(string pchFile)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_GetFileSize(this.m_pSteamRemoteStorage, pchFile);
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x000041B1 File Offset: 0x000023B1
		public override long GetFileTimestamp(string pchFile)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_GetFileTimestamp(this.m_pSteamRemoteStorage, pchFile);
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x000041C5 File Offset: 0x000023C5
		public override uint GetSyncPlatforms(string pchFile)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_GetSyncPlatforms(this.m_pSteamRemoteStorage, pchFile);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x000041D9 File Offset: 0x000023D9
		public override int GetFileCount()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_GetFileCount(this.m_pSteamRemoteStorage);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x000041EC File Offset: 0x000023EC
		public override string GetFileNameAndSize(int iFile, ref int pnFileSizeInBytes)
		{
			this.CheckIfUsable();
			pnFileSizeInBytes = 0;
			return Marshal.PtrToStringAnsi(NativeEntrypoints.SteamAPI_ISteamRemoteStorage_GetFileNameAndSize(this.m_pSteamRemoteStorage, iFile, ref pnFileSizeInBytes));
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00004209 File Offset: 0x00002409
		public override bool GetQuota(ref ulong pnTotalBytes, ref ulong puAvailableBytes)
		{
			this.CheckIfUsable();
			pnTotalBytes = 0UL;
			puAvailableBytes = 0UL;
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_GetQuota(this.m_pSteamRemoteStorage, ref pnTotalBytes, ref puAvailableBytes);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00004226 File Offset: 0x00002426
		public override bool IsCloudEnabledForAccount()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_IsCloudEnabledForAccount(this.m_pSteamRemoteStorage);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00004239 File Offset: 0x00002439
		public override bool IsCloudEnabledForApp()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_IsCloudEnabledForApp(this.m_pSteamRemoteStorage);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0000424C File Offset: 0x0000244C
		public override void SetCloudEnabledForApp(bool bEnabled)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamRemoteStorage_SetCloudEnabledForApp(this.m_pSteamRemoteStorage, bEnabled);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00004260 File Offset: 0x00002460
		public override ulong UGCDownload(ulong hContent, uint unPriority)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_UGCDownload(this.m_pSteamRemoteStorage, hContent, unPriority);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00004275 File Offset: 0x00002475
		public override bool GetUGCDownloadProgress(ulong hContent, ref int pnBytesDownloaded, ref int pnBytesExpected)
		{
			this.CheckIfUsable();
			pnBytesDownloaded = 0;
			pnBytesExpected = 0;
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_GetUGCDownloadProgress(this.m_pSteamRemoteStorage, hContent, ref pnBytesDownloaded, ref pnBytesExpected);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00004291 File Offset: 0x00002491
		public override bool GetUGCDetails(ulong hContent, ref uint pnAppID, StringBuilder ppchName, ref int pnFileSizeInBytes, out CSteamID pSteamIDOwner)
		{
			this.CheckIfUsable();
			pnAppID = 0U;
			pnFileSizeInBytes = 0;
			pSteamIDOwner = default(CSteamID);
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_GetUGCDetails(this.m_pSteamRemoteStorage, hContent, ref pnAppID, ppchName, ref pnFileSizeInBytes, ref pSteamIDOwner);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x000042BA File Offset: 0x000024BA
		public override int UGCRead(ulong hContent, IntPtr pvData, int cubDataToRead, uint cOffset, uint eAction)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_UGCRead(this.m_pSteamRemoteStorage, hContent, pvData, cubDataToRead, cOffset, eAction);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x000042D4 File Offset: 0x000024D4
		public override int GetCachedUGCCount()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_GetCachedUGCCount(this.m_pSteamRemoteStorage);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x000042E7 File Offset: 0x000024E7
		public override ulong GetCachedUGCHandle(int iCachedContent)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_GetCachedUGCHandle(this.m_pSteamRemoteStorage, iCachedContent);
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x000042FC File Offset: 0x000024FC
		public override ulong PublishWorkshopFile(string pchFile, string pchPreviewFile, uint nConsumerAppId, string pchTitle, string pchDescription, uint eVisibility, ref SteamParamStringArray_t pTags, uint eWorkshopFileType)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_PublishWorkshopFile(this.m_pSteamRemoteStorage, pchFile, pchPreviewFile, nConsumerAppId, pchTitle, pchDescription, eVisibility, ref pTags, eWorkshopFileType);
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00004327 File Offset: 0x00002527
		public override ulong CreatePublishedFileUpdateRequest(ulong unPublishedFileId)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_CreatePublishedFileUpdateRequest(this.m_pSteamRemoteStorage, unPublishedFileId);
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0000433B File Offset: 0x0000253B
		public override bool UpdatePublishedFileFile(ulong updateHandle, string pchFile)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_UpdatePublishedFileFile(this.m_pSteamRemoteStorage, updateHandle, pchFile);
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00004350 File Offset: 0x00002550
		public override bool UpdatePublishedFilePreviewFile(ulong updateHandle, string pchPreviewFile)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_UpdatePublishedFilePreviewFile(this.m_pSteamRemoteStorage, updateHandle, pchPreviewFile);
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00004365 File Offset: 0x00002565
		public override bool UpdatePublishedFileTitle(ulong updateHandle, string pchTitle)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_UpdatePublishedFileTitle(this.m_pSteamRemoteStorage, updateHandle, pchTitle);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0000437A File Offset: 0x0000257A
		public override bool UpdatePublishedFileDescription(ulong updateHandle, string pchDescription)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_UpdatePublishedFileDescription(this.m_pSteamRemoteStorage, updateHandle, pchDescription);
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0000438F File Offset: 0x0000258F
		public override bool UpdatePublishedFileVisibility(ulong updateHandle, uint eVisibility)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_UpdatePublishedFileVisibility(this.m_pSteamRemoteStorage, updateHandle, eVisibility);
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x000043A4 File Offset: 0x000025A4
		public override bool UpdatePublishedFileTags(ulong updateHandle, ref SteamParamStringArray_t pTags)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_UpdatePublishedFileTags(this.m_pSteamRemoteStorage, updateHandle, ref pTags);
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x000043B9 File Offset: 0x000025B9
		public override ulong CommitPublishedFileUpdate(ulong updateHandle)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_CommitPublishedFileUpdate(this.m_pSteamRemoteStorage, updateHandle);
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x000043CD File Offset: 0x000025CD
		public override ulong GetPublishedFileDetails(ulong unPublishedFileId, uint unMaxSecondsOld)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_GetPublishedFileDetails(this.m_pSteamRemoteStorage, unPublishedFileId, unMaxSecondsOld);
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x000043E2 File Offset: 0x000025E2
		public override ulong DeletePublishedFile(ulong unPublishedFileId)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_DeletePublishedFile(this.m_pSteamRemoteStorage, unPublishedFileId);
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x000043F6 File Offset: 0x000025F6
		public override ulong EnumerateUserPublishedFiles(uint unStartIndex)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_EnumerateUserPublishedFiles(this.m_pSteamRemoteStorage, unStartIndex);
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0000440A File Offset: 0x0000260A
		public override ulong SubscribePublishedFile(ulong unPublishedFileId)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_SubscribePublishedFile(this.m_pSteamRemoteStorage, unPublishedFileId);
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0000441E File Offset: 0x0000261E
		public override ulong EnumerateUserSubscribedFiles(uint unStartIndex)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_EnumerateUserSubscribedFiles(this.m_pSteamRemoteStorage, unStartIndex);
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00004432 File Offset: 0x00002632
		public override ulong UnsubscribePublishedFile(ulong unPublishedFileId)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_UnsubscribePublishedFile(this.m_pSteamRemoteStorage, unPublishedFileId);
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x00004446 File Offset: 0x00002646
		public override bool UpdatePublishedFileSetChangeDescription(ulong updateHandle, string pchChangeDescription)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_UpdatePublishedFileSetChangeDescription(this.m_pSteamRemoteStorage, updateHandle, pchChangeDescription);
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0000445B File Offset: 0x0000265B
		public override ulong GetPublishedItemVoteDetails(ulong unPublishedFileId)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_GetPublishedItemVoteDetails(this.m_pSteamRemoteStorage, unPublishedFileId);
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0000446F File Offset: 0x0000266F
		public override ulong UpdateUserPublishedItemVote(ulong unPublishedFileId, bool bVoteUp)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_UpdateUserPublishedItemVote(this.m_pSteamRemoteStorage, unPublishedFileId, bVoteUp);
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00004484 File Offset: 0x00002684
		public override ulong GetUserPublishedItemVoteDetails(ulong unPublishedFileId)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_GetUserPublishedItemVoteDetails(this.m_pSteamRemoteStorage, unPublishedFileId);
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00004498 File Offset: 0x00002698
		public override ulong EnumerateUserSharedWorkshopFiles(ulong steamId, uint unStartIndex, ref SteamParamStringArray_t pRequiredTags, ref SteamParamStringArray_t pExcludedTags)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_EnumerateUserSharedWorkshopFiles(this.m_pSteamRemoteStorage, steamId, unStartIndex, ref pRequiredTags, ref pExcludedTags);
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x000044B0 File Offset: 0x000026B0
		public override ulong PublishVideo(uint eVideoProvider, string pchVideoAccount, string pchVideoIdentifier, string pchPreviewFile, uint nConsumerAppId, string pchTitle, string pchDescription, uint eVisibility, ref SteamParamStringArray_t pTags)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_PublishVideo(this.m_pSteamRemoteStorage, eVideoProvider, pchVideoAccount, pchVideoIdentifier, pchPreviewFile, nConsumerAppId, pchTitle, pchDescription, eVisibility, ref pTags);
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x000044DD File Offset: 0x000026DD
		public override ulong SetUserPublishedFileAction(ulong unPublishedFileId, uint eAction)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_SetUserPublishedFileAction(this.m_pSteamRemoteStorage, unPublishedFileId, eAction);
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x000044F2 File Offset: 0x000026F2
		public override ulong EnumeratePublishedFilesByUserAction(uint eAction, uint unStartIndex)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_EnumeratePublishedFilesByUserAction(this.m_pSteamRemoteStorage, eAction, unStartIndex);
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00004507 File Offset: 0x00002707
		public override ulong EnumeratePublishedWorkshopFiles(uint eEnumerationType, uint unStartIndex, uint unCount, uint unDays, ref SteamParamStringArray_t pTags, ref SteamParamStringArray_t pUserTags)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_EnumeratePublishedWorkshopFiles(this.m_pSteamRemoteStorage, eEnumerationType, unStartIndex, unCount, unDays, ref pTags, ref pUserTags);
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00004523 File Offset: 0x00002723
		public override ulong UGCDownloadToLocation(ulong hContent, string pchLocation, uint unPriority)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamRemoteStorage_UGCDownloadToLocation(this.m_pSteamRemoteStorage, hContent, pchLocation, unPriority);
		}

		// Token: 0x04000036 RID: 54
		private IntPtr m_pSteamRemoteStorage;
	}
}
