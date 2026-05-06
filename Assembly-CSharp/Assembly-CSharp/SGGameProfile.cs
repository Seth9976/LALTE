using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000039 RID: 57
public class SGGameProfile
{
	// Token: 0x0600020B RID: 523 RVA: 0x00011D16 File Offset: 0x0000FF16
	private static string GetBuildGUID()
	{
		return SGGameProfile.BUILD_GUID;
	}

	// Token: 0x0600020C RID: 524 RVA: 0x00011D1D File Offset: 0x0000FF1D
	private static SGGameProfile.PersistentDataAccess CreatePersistentDataAccess()
	{
		if (SGGameProfile.CreatePlatformSpecificPersistentDataAccess != null)
		{
			return SGGameProfile.CreatePlatformSpecificPersistentDataAccess();
		}
		return new SGGameProfile.PersistentDataAccess_File();
	}

	// Token: 0x0600020D RID: 525 RVA: 0x00011D38 File Offset: 0x0000FF38
	public SGGameProfile(bool bIsDummyInstance = false)
	{
		SGGameProfile.SaveGameComponentRegistry.AddAvailableComponentsToProfile(this);
		this.m_bIsDummyInstance = bIsDummyInstance;
		this.m_nLanguage = SGTextHandler.GetSystemLanguage();
		if (!this.m_bIsDummyInstance)
		{
			this.ConnectAchievementCallbacks();
			this.m_hPersistentDataAccess = SGGameProfile.CreatePersistentDataAccess();
		}
	}

	// Token: 0x0600020E RID: 526 RVA: 0x00011D92 File Offset: 0x0000FF92
	public virtual bool IsProfileDataAvailable()
	{
		return true;
	}

	// Token: 0x0600020F RID: 527 RVA: 0x00011D95 File Offset: 0x0000FF95
	public void Update()
	{
		this.m_hPersistentDataAccess.Update();
	}

	// Token: 0x06000210 RID: 528 RVA: 0x00011DA2 File Offset: 0x0000FFA2
	public int GetProfileVersion()
	{
		return 3;
	}

	// Token: 0x06000211 RID: 529 RVA: 0x00011DA5 File Offset: 0x0000FFA5
	public int GetProfileMagicSeed()
	{
		return this.m_nLoadedProfileMagicSeed;
	}

	// Token: 0x06000212 RID: 530 RVA: 0x00011DAD File Offset: 0x0000FFAD
	public SGTextHandler.Language GetLanguage()
	{
		return this.m_nLanguage;
	}

	// Token: 0x06000213 RID: 531 RVA: 0x00011DB5 File Offset: 0x0000FFB5
	public void SetLanguage(SGTextHandler.Language nLanguage)
	{
		this.m_nLanguage = nLanguage;
	}

	// Token: 0x06000214 RID: 532 RVA: 0x00011DC0 File Offset: 0x0000FFC0
	public void Reset()
	{
		this.m_nLoadedProfileMagicSeed = global::UnityEngine.Random.Range(int.MinValue, int.MaxValue);
		this.m_nLanguage = SGTextHandler.GetSystemLanguage();
		int i = 0;
		int count = this.m_hSaveGameComponents.Count;
		while (i < count)
		{
			this.m_hSaveGameComponents[i].Reset();
			i++;
		}
	}

	// Token: 0x06000215 RID: 533 RVA: 0x00011E18 File Offset: 0x00010018
	public SaveGameComponentType GetSaveComponent<SaveGameComponentType>() where SaveGameComponentType : SGGameProfile.SaveGameComponent
	{
		int i = 0;
		int count = this.m_hSaveGameComponents.Count;
		while (i < count)
		{
			if (this.m_hSaveGameComponents[i] is SaveGameComponentType)
			{
				return (SaveGameComponentType)((object)this.m_hSaveGameComponents[i]);
			}
			i++;
		}
		return default(SaveGameComponentType);
	}

	// Token: 0x06000216 RID: 534 RVA: 0x00011E6C File Offset: 0x0001006C
	public bool GetSaveComponent<SaveGameComponentType>(out SaveGameComponentType hInstance) where SaveGameComponentType : SGGameProfile.SaveGameComponent
	{
		hInstance = default(SaveGameComponentType);
		int i = 0;
		int count = this.m_hSaveGameComponents.Count;
		while (i < count)
		{
			if (this.m_hSaveGameComponents[i] is SaveGameComponentType)
			{
				hInstance = (SaveGameComponentType)((object)this.m_hSaveGameComponents[i]);
				break;
			}
			i++;
		}
		return hInstance != null;
	}

	// Token: 0x06000217 RID: 535 RVA: 0x00011ED2 File Offset: 0x000100D2
	public bool IsSaveDataAvailable()
	{
		return this.m_hPersistentDataAccess.IsReady();
	}

	// Token: 0x06000218 RID: 536 RVA: 0x00011EE0 File Offset: 0x000100E0
	public SGGameProfile.LoadResult Load()
	{
		if (!this.IsSaveDataAvailable())
		{
			return SGGameProfile.LoadResult.LoadResult_Error;
		}
		this.m_sLastLoadedSaveIdentifier = this.GetCurrentUserSaveIdentifier();
		SGGameProfile.LoadResult loadResult = this.m_hPersistentDataAccess.LoadFromPersistentData(this);
		if (loadResult != SGGameProfile.LoadResult.LoadResult_Success)
		{
			this.Reset();
			if (!this.m_bIsDummyInstance)
			{
				this.Save();
			}
			return loadResult;
		}
		bool flag = false;
		if (this.m_nLoadedProfileVersion != this.GetProfileVersion())
		{
			flag = true;
		}
		else if (this.m_sLoadedBuildGUID != SGGameProfile.GetBuildGUID())
		{
			flag = true;
		}
		if (flag)
		{
			this.Reset();
		}
		this.OnProfileLoaded();
		return loadResult;
	}

	// Token: 0x06000219 RID: 537 RVA: 0x00011F64 File Offset: 0x00010164
	public bool Save()
	{
		if (this.m_sLastLoadedSaveIdentifier != this.GetCurrentUserSaveIdentifier())
		{
			return false;
		}
		bool flag = true;
		using (MemoryStream memoryStream = new MemoryStream(this.GetSaveGameSize()))
		{
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			try
			{
				this.Serialize(binaryWriter);
				flag = this.m_hPersistentDataAccess.SaveToPersistentData(this, memoryStream.ToArray(), memoryStream.Position);
			}
			catch (Exception)
			{
				flag = false;
			}
		}
		SGPlatformServices.SGCloudSaveHandler cloudSaveHandler = SGPlatformServices.CloudSaveHandler;
		if (cloudSaveHandler != null)
		{
			cloudSaveHandler.QueueCloudSave(this);
		}
		SGPlatformServices.Instance.OnProfileSaved(this);
		return flag;
	}

	// Token: 0x0600021A RID: 538 RVA: 0x00012008 File Offset: 0x00010208
	private void OnProfileLoaded()
	{
		if (!this.m_bIsDummyInstance && true)
		{
			this.SynchronizeAchievements();
		}
	}

	// Token: 0x0600021B RID: 539 RVA: 0x0001201C File Offset: 0x0001021C
	protected SGGameProfile.LoadResult Serialize(BinaryReader hBinaryReader)
	{
		try
		{
			this.m_nLoadedProfileVersion = hBinaryReader.ReadInt32();
			if (this.m_nLoadedProfileVersion >= this.GetProfileVersion())
			{
				this.m_nLoadedProfileMagicSeed = hBinaryReader.ReadInt32();
				this.m_sLoadedBuildGUID = hBinaryReader.ReadString();
				this.m_nLoadedGameVersionHash = hBinaryReader.ReadInt32();
				this.m_completedAchievements = hBinaryReader.ReadSGBitSet32();
				this.m_nLanguage = (SGTextHandler.Language)hBinaryReader.ReadInt32();
				if (!SGGameProfile.SaveGameComponent.SerializeComponents(this.m_hSaveGameComponents, hBinaryReader))
				{
					return SGGameProfile.LoadResult.LoadResult_Error;
				}
				return SGGameProfile.LoadResult.LoadResult_Success;
			}
		}
		catch (EndOfStreamException)
		{
			return SGGameProfile.LoadResult.LoadResult_Error;
		}
		return SGGameProfile.LoadResult.LoadResult_NoProfileData;
	}

	// Token: 0x0600021C RID: 540 RVA: 0x000120B0 File Offset: 0x000102B0
	private void Serialize(BinaryWriter hBinaryWriter)
	{
		hBinaryWriter.Write(this.GetProfileVersion());
		hBinaryWriter.Write(this.GetProfileMagicSeed());
		hBinaryWriter.Write(SGGameProfile.GetBuildGUID());
		hBinaryWriter.Write(this.m_nLoadedGameVersionHash);
		hBinaryWriter.Write(this.m_completedAchievements);
		hBinaryWriter.Write((int)this.m_nLanguage);
		SGGameProfile.SaveGameComponent.SerializeComponents(this.m_hSaveGameComponents, hBinaryWriter);
	}

	// Token: 0x0600021D RID: 541 RVA: 0x00012110 File Offset: 0x00010310
	private int GetSaveGameSize()
	{
		return 8 + SGHelpers.Serialization.GetSerializedStringByteSize(SGGameProfile.GetBuildGUID()) + 4 + 4 + 4 + SGGameProfile.SaveGameComponent.GetComponentDataSize(this.m_hSaveGameComponents);
	}

	// Token: 0x0600021E RID: 542 RVA: 0x00012130 File Offset: 0x00010330
	private string GetCurrentUserSaveIdentifier()
	{
		if (SGPlatformServices.IsInitialized())
		{
			return SGPlatformServices.UserHandler.GetCurrentUser().GetSaveFileName();
		}
		return SGGameProfile.DEFAULT_SAVE_GAME_NAME;
	}

	// Token: 0x0600021F RID: 543 RVA: 0x0001214E File Offset: 0x0001034E
	private string GetSaveGamePath()
	{
		return string.Format("{0}/{1}", Application.persistentDataPath, this.GetCurrentUserSaveIdentifier());
	}

	// Token: 0x06000220 RID: 544 RVA: 0x00012165 File Offset: 0x00010365
	public bool HasSaveIdentifierChanged()
	{
		return !string.IsNullOrEmpty(this.m_sLastLoadedSaveIdentifier) && this.m_sLastLoadedSaveIdentifier != this.GetCurrentUserSaveIdentifier();
	}

	// Token: 0x06000221 RID: 545 RVA: 0x00012187 File Offset: 0x00010387
	public void SetAchievement(int nID, bool bSetCompleted)
	{
		if (bSetCompleted)
		{
			this.m_completedAchievements[nID] = true;
			SGPlatformServices.AchievementHandler.PostAchievement(nID);
			return;
		}
		this.m_completedAchievements[nID] = false;
	}

	// Token: 0x06000222 RID: 546 RVA: 0x000121B2 File Offset: 0x000103B2
	public bool IsAchievementCompleted(int nID)
	{
		return this.m_completedAchievements[nID];
	}

	// Token: 0x06000223 RID: 547 RVA: 0x000121C0 File Offset: 0x000103C0
	public bool IsAchievementCompleted_Backend(int nID)
	{
		int num = 1 << nID;
		return (SGPlatformServices.UserHandler.GetCurrentUser().GetAchievementFlags() & num) != 0;
	}

	// Token: 0x06000224 RID: 548 RVA: 0x000121E8 File Offset: 0x000103E8
	private void ConnectAchievementCallbacks()
	{
		if (!SGPlatformServices.IsInitialized())
		{
			SGPlatformServices instance = SGPlatformServices.Instance;
			instance.OnPlatformServicesInitialized = (SGPlatformServices.OnPlatformServicesInitializedDelegate)Delegate.Combine(instance.OnPlatformServicesInitialized, new SGPlatformServices.OnPlatformServicesInitializedDelegate(this.ConnectAchievementCallbacks));
			return;
		}
		SGPlatformServices instance2 = SGPlatformServices.Instance;
		instance2.OnPlatformServicesInitialized = (SGPlatformServices.OnPlatformServicesInitializedDelegate)Delegate.Remove(instance2.OnPlatformServicesInitialized, new SGPlatformServices.OnPlatformServicesInitializedDelegate(this.ConnectAchievementCallbacks));
		SGPlatformServices.SGAchievementHandler achievementHandler = SGPlatformServices.AchievementHandler;
		if (achievementHandler != null)
		{
			achievementHandler.OnAchievementPosted += this.OnAchievementPosted;
			achievementHandler.OnAchievementPostResult += this.OnAchievementPostResult;
		}
	}

	// Token: 0x06000225 RID: 549 RVA: 0x00012278 File Offset: 0x00010478
	private void SynchronizeAchievements()
	{
		if (!SGPlatformServices.IsInitialized())
		{
			SGPlatformServices instance = SGPlatformServices.Instance;
			instance.OnPlatformServicesInitialized = (SGPlatformServices.OnPlatformServicesInitializedDelegate)Delegate.Combine(instance.OnPlatformServicesInitialized, new SGPlatformServices.OnPlatformServicesInitializedDelegate(this.SynchronizeAchievements));
			return;
		}
		this.CancelAchievementSync();
		SGPlatformServices.SGUserHandler userHandler = SGPlatformServices.UserHandler;
		if (userHandler == null)
		{
			return;
		}
		SGUser currentUser = userHandler.GetCurrentUser();
		if (currentUser.HasSynchronizedAchievements())
		{
			this.m_completedAchievements.AddBits(currentUser.GetAchievementFlags());
			this.PostMissingAchievements(currentUser);
			return;
		}
		SGPlatformServices.AchievementHandler.OnAchievementsSynchronized += this.OnAchievementsSynchronized;
		this.m_bAchievementSyncPending = true;
	}

	// Token: 0x06000226 RID: 550 RVA: 0x00012308 File Offset: 0x00010508
	private void PostMissingAchievements(SGUser hUser)
	{
		int achievementFlags = hUser.GetAchievementFlags();
		this.m_completedAchievements.Get();
		SGPlatformServices.SGAchievementHandler achievementHandler = SGPlatformServices.AchievementHandler;
		for (int i = 0; i < SGPlatformServices.SGAchievementHandler.MAX_ACHIEVEMENTS; i++)
		{
			int num = 1 << i;
			if (this.m_completedAchievements[i] && (achievementFlags & num) == 0)
			{
				achievementHandler.PostAchievement_Synchronization(i, hUser);
			}
		}
	}

	// Token: 0x06000227 RID: 551 RVA: 0x00012362 File Offset: 0x00010562
	private void OnAchievementsSynchronized(SGUser hUser)
	{
		if (hUser == SGPlatformServices.UserHandler.GetCurrentUser())
		{
			this.CancelAchievementSync();
			this.m_completedAchievements.AddBits(hUser.GetAchievementFlags());
			this.PostMissingAchievements(hUser);
		}
	}

	// Token: 0x06000228 RID: 552 RVA: 0x0001238F File Offset: 0x0001058F
	private void OnAchievementPosted(SGUser hUser, int nAchievement)
	{
		this.m_completedAchievements[nAchievement] = true;
	}

	// Token: 0x06000229 RID: 553 RVA: 0x0001239E File Offset: 0x0001059E
	private void OnAchievementPostResult(SGUser hUser, int nAchievement, bool bSuccess)
	{
		if (bSuccess)
		{
			this.m_completedAchievements[nAchievement] = true;
		}
	}

	// Token: 0x0600022A RID: 554 RVA: 0x000123B0 File Offset: 0x000105B0
	protected void CancelAchievementSync()
	{
		if (this.m_bAchievementSyncPending)
		{
			SGPlatformServices.AchievementHandler.OnAchievementsSynchronized -= this.OnAchievementsSynchronized;
		}
		this.m_bAchievementSyncPending = false;
	}

	// Token: 0x040004AC RID: 1196
	private static readonly string BUILD_GUID = "LoreleiGuid00001";

	// Token: 0x040004AD RID: 1197
	public static SGGameProfile.PersistentDataAccess.CreateDataAccessDelegate CreatePlatformSpecificPersistentDataAccess;

	// Token: 0x040004AE RID: 1198
	private SGGameProfile.PersistentDataAccess m_hPersistentDataAccess;

	// Token: 0x040004AF RID: 1199
	private string m_sLastLoadedSaveIdentifier;

	// Token: 0x040004B0 RID: 1200
	private int m_nLoadedProfileVersion;

	// Token: 0x040004B1 RID: 1201
	private int m_nLoadedProfileMagicSeed;

	// Token: 0x040004B2 RID: 1202
	private int m_nLoadedGameVersionHash;

	// Token: 0x040004B3 RID: 1203
	private string m_sLoadedBuildGUID = string.Empty;

	// Token: 0x040004B4 RID: 1204
	private SGBitSet32 m_completedAchievements;

	// Token: 0x040004B5 RID: 1205
	private SGTextHandler.Language m_nLanguage;

	// Token: 0x040004B6 RID: 1206
	private List<SGGameProfile.SaveGameComponent> m_hSaveGameComponents = new List<SGGameProfile.SaveGameComponent>();

	// Token: 0x040004B7 RID: 1207
	private bool m_bIsDummyInstance;

	// Token: 0x040004B8 RID: 1208
	private bool m_bAchievementSyncPending;

	// Token: 0x040004B9 RID: 1209
	public static string DEFAULT_SAVE_GAME_NAME = "gamedata.bin";

	// Token: 0x0200020E RID: 526
	public enum MergeResult
	{
		// Token: 0x0400204B RID: 8267
		None,
		// Token: 0x0400204C RID: 8268
		Merged
	}

	// Token: 0x0200020F RID: 527
	public enum LoadResult
	{
		// Token: 0x0400204E RID: 8270
		LoadResult_Success,
		// Token: 0x0400204F RID: 8271
		LoadResult_NoProfileData,
		// Token: 0x04002050 RID: 8272
		LoadResult_Error
	}

	// Token: 0x02000210 RID: 528
	public abstract class PersistentDataAccess
	{
		// Token: 0x06001A7E RID: 6782
		public abstract SGGameProfile.LoadResult LoadFromPersistentData(SGGameProfile hDestinationProfile);

		// Token: 0x06001A7F RID: 6783
		public abstract bool SaveToPersistentData(SGGameProfile hSourceProfile, byte[] hSaveDataBytes, long nSaveDataSize);

		// Token: 0x06001A80 RID: 6784 RVA: 0x000DF48A File Offset: 0x000DD68A
		public virtual void Update()
		{
		}

		// Token: 0x06001A81 RID: 6785 RVA: 0x000DF48C File Offset: 0x000DD68C
		public virtual bool IsReady()
		{
			return true;
		}

		// Token: 0x020004E1 RID: 1249
		// (Invoke) Token: 0x06002169 RID: 8553
		public delegate SGGameProfile.PersistentDataAccess CreateDataAccessDelegate();
	}

	// Token: 0x02000211 RID: 529
	private class PersistentDataAccess_File : SGGameProfile.PersistentDataAccess
	{
		// Token: 0x06001A83 RID: 6787 RVA: 0x000DF497 File Offset: 0x000DD697
		public static SGGameProfile.PersistentDataAccess_File Create()
		{
			return new SGGameProfile.PersistentDataAccess_File();
		}

		// Token: 0x06001A84 RID: 6788 RVA: 0x000DF4A0 File Offset: 0x000DD6A0
		public override SGGameProfile.LoadResult LoadFromPersistentData(SGGameProfile hDestinationProfile)
		{
			string saveGamePath = hDestinationProfile.GetSaveGamePath();
			if (File.Exists(saveGamePath))
			{
				using (BinaryReader binaryReader = new BinaryReader(File.Open(saveGamePath, FileMode.Open)))
				{
					return hDestinationProfile.Serialize(binaryReader);
				}
				return SGGameProfile.LoadResult.LoadResult_NoProfileData;
			}
			return SGGameProfile.LoadResult.LoadResult_NoProfileData;
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x000DF4F0 File Offset: 0x000DD6F0
		public override bool SaveToPersistentData(SGGameProfile hSourceProfile, byte[] hSaveDataBytes, long nSaveDataSize)
		{
			try
			{
				string directoryName = Path.GetDirectoryName(hSourceProfile.GetSaveGamePath());
				if (directoryName.Length > 0)
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(directoryName);
					if (!directoryInfo.Exists)
					{
						directoryInfo.Create();
					}
				}
				using (FileStream fileStream = new FileStream(hSourceProfile.GetSaveGamePath(), FileMode.Create, FileAccess.Write))
				{
					fileStream.Write(hSaveDataBytes, 0, (int)nSaveDataSize);
				}
			}
			catch (IOException)
			{
				return false;
			}
			return true;
		}
	}

	// Token: 0x02000212 RID: 530
	private class PersistentDataAccess_PlayerPrefs : SGGameProfile.PersistentDataAccess
	{
		// Token: 0x06001A87 RID: 6791 RVA: 0x000DF57C File Offset: 0x000DD77C
		public static SGGameProfile.PersistentDataAccess_PlayerPrefs Create()
		{
			return new SGGameProfile.PersistentDataAccess_PlayerPrefs();
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x000DF584 File Offset: 0x000DD784
		public override SGGameProfile.LoadResult LoadFromPersistentData(SGGameProfile hDestinationProfile)
		{
			string @string = PlayerPrefs.GetString(hDestinationProfile.GetCurrentUserSaveIdentifier(), string.Empty);
			if (string.IsNullOrEmpty(@string))
			{
				return SGGameProfile.LoadResult.LoadResult_NoProfileData;
			}
			SGGameProfile.LoadResult loadResult;
			using (MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(@string), false))
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				loadResult = hDestinationProfile.Serialize(binaryReader);
			}
			return loadResult;
		}

		// Token: 0x06001A89 RID: 6793 RVA: 0x000DF5E8 File Offset: 0x000DD7E8
		public override bool SaveToPersistentData(SGGameProfile hSourceProfile, byte[] hSaveDataBytes, long nSaveDataSize)
		{
			PlayerPrefs.SetString(hSourceProfile.GetCurrentUserSaveIdentifier(), Convert.ToBase64String(hSaveDataBytes, 0, (int)nSaveDataSize));
			PlayerPrefs.Save();
			return true;
		}
	}

	// Token: 0x02000213 RID: 531
	public abstract class SaveGameComponent
	{
		// Token: 0x06001A8B RID: 6795 RVA: 0x000DF60C File Offset: 0x000DD80C
		public static void RegisterComponentType<SaveGameComponentType>() where SaveGameComponentType : SGGameProfile.SaveGameComponent, new()
		{
			SGGameProfile.SaveGameComponentRegistry.l_hSaveGameComponentTypes.Add(typeof(SaveGameComponentType));
		}

		// Token: 0x06001A8C RID: 6796
		public abstract void Reset();

		// Token: 0x06001A8D RID: 6797
		public abstract int GetComponentUniqueID();

		// Token: 0x06001A8E RID: 6798
		protected abstract int GetComponentSizeBytes();

		// Token: 0x06001A8F RID: 6799
		protected abstract bool Serialize_Internal(int nDataVersion, BinaryReader hBinaryReader);

		// Token: 0x06001A90 RID: 6800
		protected abstract void Serialize_Internal(BinaryWriter hBinaryWriter);

		// Token: 0x06001A91 RID: 6801 RVA: 0x000DF622 File Offset: 0x000DD822
		protected virtual int GetComponentDataVersion()
		{
			return 0;
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x000DF625 File Offset: 0x000DD825
		protected virtual int GetMinDataVersion()
		{
			return this.GetComponentDataVersion();
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x000DF630 File Offset: 0x000DD830
		public static int GetComponentDataSize(List<SGGameProfile.SaveGameComponent> hSaveGameComponents)
		{
			int num = 4;
			int i = 0;
			int count = hSaveGameComponents.Count;
			while (i < count)
			{
				num += 4;
				num += 4;
				num += 4;
				num += hSaveGameComponents[i].GetComponentSizeBytes();
				i++;
			}
			return num;
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x000DF670 File Offset: 0x000DD870
		private static bool SerializeComponent(List<SGGameProfile.SaveGameComponent> hSaveGameComponents, int nComponentUniqueID, BinaryReader hBinaryReader)
		{
			int i = 0;
			int count = hSaveGameComponents.Count;
			while (i < count)
			{
				if (hSaveGameComponents[i].GetComponentUniqueID() == nComponentUniqueID)
				{
					return hSaveGameComponents[i].Serialize(hBinaryReader);
				}
				i++;
			}
			SGGameProfile.SaveGameComponent.SkipMissingComponent(hBinaryReader);
			Debug.LogWarningFormat("Skipping missing component {0}", new object[] { nComponentUniqueID });
			return true;
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x000DF6D0 File Offset: 0x000DD8D0
		public static bool SerializeComponents(List<SGGameProfile.SaveGameComponent> hSaveGameComponents, BinaryReader hBinaryReader)
		{
			int num = hBinaryReader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				int num2 = hBinaryReader.ReadInt32();
				if (!SGGameProfile.SaveGameComponent.SerializeComponent(hSaveGameComponents, num2, hBinaryReader))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001A96 RID: 6806 RVA: 0x000DF704 File Offset: 0x000DD904
		public static void SerializeComponents(List<SGGameProfile.SaveGameComponent> hSaveGameComponents, BinaryWriter hBinaryWriter)
		{
			hBinaryWriter.Write(hSaveGameComponents.Count);
			int i = 0;
			int count = hSaveGameComponents.Count;
			while (i < count)
			{
				hSaveGameComponents[i].Serialize(hBinaryWriter);
				i++;
			}
		}

		// Token: 0x06001A97 RID: 6807 RVA: 0x000DF740 File Offset: 0x000DD940
		public bool Serialize(BinaryReader hBinaryReader)
		{
			int num = hBinaryReader.ReadInt32();
			int num2 = hBinaryReader.ReadInt32();
			if (num < this.GetMinDataVersion())
			{
				this.Reset();
				hBinaryReader.BaseStream.Seek((long)num2, SeekOrigin.Current);
				return true;
			}
			return this.Serialize_Internal(num, hBinaryReader);
		}

		// Token: 0x06001A98 RID: 6808 RVA: 0x000DF783 File Offset: 0x000DD983
		public void Serialize(BinaryWriter hBinaryWriter)
		{
			hBinaryWriter.Write(this.GetComponentUniqueID());
			hBinaryWriter.Write(this.GetComponentDataVersion());
			hBinaryWriter.Write(this.GetComponentSizeBytes());
			this.Serialize_Internal(hBinaryWriter);
		}

		// Token: 0x06001A99 RID: 6809 RVA: 0x000DF7B0 File Offset: 0x000DD9B0
		public static void SkipMissingComponent(BinaryReader hBinaryReader)
		{
			hBinaryReader.ReadInt32();
			int num = hBinaryReader.ReadInt32();
			hBinaryReader.BaseStream.Seek((long)num, SeekOrigin.Current);
		}
	}

	// Token: 0x02000214 RID: 532
	private class SaveGameComponentRegistry
	{
		// Token: 0x06001A9B RID: 6811 RVA: 0x000DF7E4 File Offset: 0x000DD9E4
		private static void AddComponentToProfile(SGGameProfile hInstance, SGGameProfile.SaveGameComponent hComponent)
		{
			int i = 0;
			int count = hInstance.m_hSaveGameComponents.Count;
			while (i < count)
			{
				if (hInstance.m_hSaveGameComponents[i].GetComponentUniqueID() == hComponent.GetComponentUniqueID())
				{
					Debug.LogErrorFormat("Duplicate unique id for components {0} and {1}", new object[]
					{
						hComponent.GetType(),
						hInstance.m_hSaveGameComponents[i].GetType()
					});
					return;
				}
				i++;
			}
			hInstance.m_hSaveGameComponents.Add(hComponent);
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x000DF85C File Offset: 0x000DDA5C
		public static void AddAvailableComponentsToProfile(SGGameProfile hInstance)
		{
			int i = 0;
			int count = SGGameProfile.SaveGameComponentRegistry.l_hSaveGameComponentTypes.Count;
			while (i < count)
			{
				SGGameProfile.SaveGameComponent saveGameComponent = (SGGameProfile.SaveGameComponent)Activator.CreateInstance(SGGameProfile.SaveGameComponentRegistry.l_hSaveGameComponentTypes[i]);
				SGGameProfile.SaveGameComponentRegistry.AddComponentToProfile(hInstance, saveGameComponent);
				i++;
			}
		}

		// Token: 0x04002051 RID: 8273
		public static List<Type> l_hSaveGameComponentTypes = new List<Type>();
	}
}
