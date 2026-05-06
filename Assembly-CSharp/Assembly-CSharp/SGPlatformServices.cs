using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using Valve.Steamworks;

// Token: 0x0200003F RID: 63
public class SGPlatformServices
{
	// Token: 0x17000005 RID: 5
	// (get) Token: 0x0600025E RID: 606 RVA: 0x000131E3 File Offset: 0x000113E3
	public static SGPlatformServices Instance
	{
		get
		{
			if (SGPlatformServices.l_hInstance == null)
			{
				return new SGPlatformServices();
			}
			return SGPlatformServices.l_hInstance;
		}
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x0600025F RID: 607 RVA: 0x000131F7 File Offset: 0x000113F7
	public static SGPlatformServices.SGUserHandler UserHandler
	{
		get
		{
			if (SGPlatformServices.l_hInstance == null)
			{
				return null;
			}
			return SGPlatformServices.l_hInstance.m_hUserHandler;
		}
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x06000260 RID: 608 RVA: 0x0001320C File Offset: 0x0001140C
	public static SGPlatformServices.SGAchievementHandler AchievementHandler
	{
		get
		{
			if (SGPlatformServices.l_hInstance == null)
			{
				return null;
			}
			return SGPlatformServices.l_hInstance.m_hAchievementHandler;
		}
	}

	// Token: 0x17000008 RID: 8
	// (get) Token: 0x06000261 RID: 609 RVA: 0x00013221 File Offset: 0x00011421
	public static SGPlatformServices.SGCloudSaveHandler CloudSaveHandler
	{
		get
		{
			if (SGPlatformServices.l_hInstance == null)
			{
				return null;
			}
			return SGPlatformServices.l_hInstance.m_hCloudSaveHandler;
		}
	}

	// Token: 0x06000262 RID: 610 RVA: 0x00013236 File Offset: 0x00011436
	public static bool IsInitialized()
	{
		return SGPlatformServices.l_hInstance != null && SGPlatformServices.l_hInstance.m_bInitialized;
	}

	// Token: 0x06000263 RID: 611 RVA: 0x0001324B File Offset: 0x0001144B
	private SGPlatformServices()
	{
		SGPlatformServices.l_hInstance = this;
	}

	// Token: 0x06000264 RID: 612 RVA: 0x0001325C File Offset: 0x0001145C
	public void Init()
	{
		if (this.m_bInitialized)
		{
			return;
		}
		this.m_hPlatformBackend = this.CreateBackend();
		this.m_hPlatformBackend.Init();
		this.m_hUserHandler = new SGPlatformServices.SGUserHandler(this);
		this.m_hAchievementHandler = new SGPlatformServices.SGAchievementHandler(this);
		this.m_hCloudSaveHandler = this.m_hPlatformBackend.CreateCloudSaveHandler();
		this.m_bInitialized = true;
		this.m_hCloudSaveHandler.Init();
		this.Update();
		if (this.OnPlatformServicesInitialized != null)
		{
			this.OnPlatformServicesInitialized();
			this.OnPlatformServicesInitialized = null;
		}
	}

	// Token: 0x06000265 RID: 613 RVA: 0x000132E4 File Offset: 0x000114E4
	public void Login()
	{
		if (!this.m_bInitialized)
		{
			return;
		}
		this.m_hPlatformBackend.Login();
	}

	// Token: 0x06000266 RID: 614 RVA: 0x000132FA File Offset: 0x000114FA
	public void Update()
	{
		if (!this.m_bInitialized)
		{
			return;
		}
		this.m_hPlatformBackend.Update();
		this.m_hUserHandler.Update();
		this.m_hAchievementHandler.Update();
		this.m_hCloudSaveHandler.Update();
		this.RunCallbacks();
	}

	// Token: 0x06000267 RID: 615 RVA: 0x00013337 File Offset: 0x00011537
	private void RunCallbacks()
	{
		if (!this.m_bInitialized)
		{
			return;
		}
		this.m_hUserHandler.RunCallbacks();
		this.m_hAchievementHandler.RunCallbacks();
	}

	// Token: 0x06000268 RID: 616 RVA: 0x00013358 File Offset: 0x00011558
	public void Destroy()
	{
		if (!this.m_bInitialized)
		{
			return;
		}
		this.m_hCloudSaveHandler.Destroy();
		this.m_hPlatformBackend.Destroy();
		this.m_bInitialized = false;
		this.m_hUserHandler = null;
		this.m_hPlatformBackend = null;
		this.m_hAchievementHandler = null;
		this.m_hCloudSaveHandler = null;
	}

	// Token: 0x06000269 RID: 617 RVA: 0x000133A7 File Offset: 0x000115A7
	public void ShowAchievementsUI()
	{
		if (!this.m_bInitialized)
		{
			return;
		}
		this.m_hPlatformBackend.ShowAchievementsUI();
	}

	// Token: 0x0600026A RID: 618 RVA: 0x000133BD File Offset: 0x000115BD
	public void OnProfileSaved(SGGameProfile hProfile)
	{
		if (!this.m_bInitialized)
		{
			return;
		}
		this.m_hPlatformBackend.OnProfileSaved(hProfile);
	}

	// Token: 0x0600026B RID: 619 RVA: 0x000133D4 File Offset: 0x000115D4
	public bool IsPlatformOverlayVisible()
	{
		return this.m_bInitialized && this.m_hPlatformBackend.IsOverlayVisible();
	}

	// Token: 0x0600026C RID: 620 RVA: 0x000133EB File Offset: 0x000115EB
	public SGPlatformServices.SGPlatformBackend GetPlatformBackend()
	{
		return this.m_hPlatformBackend;
	}

	// Token: 0x0600026D RID: 621 RVA: 0x000133F3 File Offset: 0x000115F3
	private SGPlatformServices.SGPlatformBackend CreateBackend()
	{
		if (SGPlatformServices.CreatePlatformBackend != null)
		{
			SGPlatformServices.SGPlatformBackend sgplatformBackend = SGPlatformServices.CreatePlatformBackend(this);
			SGPlatformServices.CreatePlatformBackend = null;
			return sgplatformBackend;
		}
		return new SGPlatformServices.SGPlatformBackend(this);
	}

	// Token: 0x0600026E RID: 622 RVA: 0x00013414 File Offset: 0x00011614
	[Conditional("UNITY_PS5")]
	public static void PS5_Activity_Availability(List<string> hAvailableAcitivies, List<string> hUnavailableActivities)
	{
		if (SGPlatformServices.l_hInstance != null)
		{
			SGPlatformServices.l_hInstance.GetPlatformBackend();
		}
	}

	// Token: 0x0600026F RID: 623 RVA: 0x00013428 File Offset: 0x00011628
	[Conditional("UNITY_PS5")]
	public static void PS5_Activity_Start(string sActivityID)
	{
		if (SGPlatformServices.l_hInstance != null)
		{
			SGPlatformServices.l_hInstance.GetPlatformBackend();
		}
	}

	// Token: 0x06000270 RID: 624 RVA: 0x0001343C File Offset: 0x0001163C
	[Conditional("UNITY_PS5")]
	public static void PS5_Activity_End(string sActivityID, string sOutcome = null)
	{
		if (SGPlatformServices.l_hInstance != null)
		{
			SGPlatformServices.l_hInstance.GetPlatformBackend();
		}
	}

	// Token: 0x06000271 RID: 625 RVA: 0x00013450 File Offset: 0x00011650
	[Conditional("UNITY_PS5")]
	public static void PS5_Activity_Terminate(string sActivityID)
	{
		if (SGPlatformServices.l_hInstance != null)
		{
			SGPlatformServices.l_hInstance.GetPlatformBackend();
		}
	}

	// Token: 0x06000272 RID: 626 RVA: 0x00013464 File Offset: 0x00011664
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void CreateSteamBackend()
	{
		SGPlatformServices.CreatePlatformBackend = (SGPlatformServices hPlatformServices) => new SGPlatformServices.SGSteamBackend(hPlatformServices);
	}

	// Token: 0x040004DA RID: 1242
	public static SGPlatformServices.CreatePlatformBackendDelegate CreatePlatformBackend;

	// Token: 0x040004DB RID: 1243
	private static SGPlatformServices l_hInstance;

	// Token: 0x040004DC RID: 1244
	private SGPlatformServices.SGPlatformBackend m_hPlatformBackend;

	// Token: 0x040004DD RID: 1245
	private SGPlatformServices.SGUserHandler m_hUserHandler;

	// Token: 0x040004DE RID: 1246
	private SGPlatformServices.SGAchievementHandler m_hAchievementHandler;

	// Token: 0x040004DF RID: 1247
	private SGPlatformServices.SGCloudSaveHandler m_hCloudSaveHandler;

	// Token: 0x040004E0 RID: 1248
	public SGPlatformServices.OnPlatformServicesInitializedDelegate OnPlatformServicesInitialized;

	// Token: 0x040004E1 RID: 1249
	private bool m_bInitialized;

	// Token: 0x0200021A RID: 538
	public class SGAchievementHandler
	{
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06001AA9 RID: 6825 RVA: 0x000DF9E4 File Offset: 0x000DDBE4
		// (remove) Token: 0x06001AAA RID: 6826 RVA: 0x000DFA1C File Offset: 0x000DDC1C
		public event SGPlatformServices.SGAchievementHandler.OnAchievementPostedHandler OnAchievementPosted;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06001AAB RID: 6827 RVA: 0x000DFA54 File Offset: 0x000DDC54
		// (remove) Token: 0x06001AAC RID: 6828 RVA: 0x000DFA8C File Offset: 0x000DDC8C
		public event SGPlatformServices.SGAchievementHandler.OnAchievementPostResultHandler OnAchievementPostResult;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06001AAD RID: 6829 RVA: 0x000DFAC4 File Offset: 0x000DDCC4
		// (remove) Token: 0x06001AAE RID: 6830 RVA: 0x000DFAFC File Offset: 0x000DDCFC
		public event SGPlatformServices.SGAchievementHandler.OnAchievementsSynchronizedHandler OnAchievementsSynchronized;

		// Token: 0x06001AAF RID: 6831 RVA: 0x000DFB31 File Offset: 0x000DDD31
		public void SetAchievementPostDelay(float fDelay)
		{
			this.m_fAchievementPostDelay = fDelay;
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x000DFB3C File Offset: 0x000DDD3C
		public SGAchievementHandler(SGPlatformServices hPlatformServices)
		{
			this.m_hPlatformServices = hPlatformServices;
			if (SGPlatformServices.SGAchievementHandler.MapAchievementsCallback == null)
			{
				for (int i = 0; i < SGPlatformServices.SGAchievementHandler.MAX_ACHIEVEMENTS; i++)
				{
					this.m_hAchievementTags[i] = string.Format("ACH_{0:00}", i);
				}
				return;
			}
			SGPlatformServices.SGAchievementHandler.MapAchievementsCallback(this);
			SGPlatformServices.SGAchievementHandler.MapAchievementsCallback = null;
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x000DFBE5 File Offset: 0x000DDDE5
		public void SetAchievementTag(int nID, string sTag)
		{
			this.m_hAchievementTags[nID] = sTag;
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x000DFBF0 File Offset: 0x000DDDF0
		public string GetAchievementTag(int nID)
		{
			return this.m_hAchievementTags[nID];
		}

		// Token: 0x06001AB3 RID: 6835 RVA: 0x000DFBFC File Offset: 0x000DDDFC
		public int GetAchievementID(string sTag)
		{
			for (int i = 0; i < SGPlatformServices.SGAchievementHandler.MAX_ACHIEVEMENTS; i++)
			{
				if (this.m_hAchievementTags[i] == sTag)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x000DFC2C File Offset: 0x000DDE2C
		public void PostAchievement(int nAchievement)
		{
			this.PostAchievement(nAchievement, SGPlatformServices.UserHandler.GetCurrentUser());
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x000DFC3F File Offset: 0x000DDE3F
		public void PostAchievement(int nAchievement, SGUser hUser)
		{
			if ((hUser.GetAchievementFlags() & (1 << nAchievement)) == 0)
			{
				this.m_hAchievementPostQueue.Add(new SGPlatformServices.SGAchievementHandler.AchievmentPost(nAchievement, hUser, false));
			}
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x000DFC63 File Offset: 0x000DDE63
		public void PostAchievement_Synchronization(int nAchievement, SGUser hUser)
		{
			if ((hUser.GetAchievementFlags() & (1 << nAchievement)) == 0)
			{
				this.m_hAchievementPostQueue.Add(new SGPlatformServices.SGAchievementHandler.AchievmentPost(nAchievement, hUser, true));
			}
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x000DFC87 File Offset: 0x000DDE87
		public bool IsAchievementPostingPaused()
		{
			return this.m_fAchievementPostDelay >= 0f;
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x000DFC99 File Offset: 0x000DDE99
		public void Update()
		{
			if (this.m_fAchievementPostDelay >= 0f)
			{
				this.m_fAchievementPostDelay -= Time.unscaledDeltaTime;
			}
			this.m_hPlatformServices.m_hPlatformBackend.ProcessPendingAchievements(ref this.m_hPendingAchievements);
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x000DFCD0 File Offset: 0x000DDED0
		public void RunCallbacks()
		{
			if (!this.IsAchievementPostingPaused() && this.m_hAchievementPostQueue.Count != 0)
			{
				if (this.OnAchievementPosted != null)
				{
					int i = 0;
					int count = this.m_hAchievementPostQueue.Count;
					while (i < count)
					{
						this.OnAchievementPosted(this.m_hAchievementPostQueue[i].m_hUser, this.m_hAchievementPostQueue[i].m_nAchievement);
						i++;
					}
				}
				this.m_hPendingAchievements.AddRange(this.m_hAchievementPostQueue);
				this.m_hAchievementPostQueue.Clear();
			}
			if (this.m_hAchievementPostResult.Count != 0)
			{
				if (this.OnAchievementPostResult != null)
				{
					int j = 0;
					int count2 = this.m_hAchievementPostResult.Count;
					while (j < count2)
					{
						if (this.m_hAchievementPostResult[j].m_bResult)
						{
							(this.m_hAchievementPostResult[j].m_hUser as SGPlatformServices.SGPlatformUser_Base).AddUnlockedAchievementFlags(1 << this.m_hAchievementPostResult[j].m_nAchievementID);
						}
						this.OnAchievementPostResult(this.m_hAchievementPostResult[j].m_hUser, this.m_hAchievementPostResult[j].m_nAchievementID, this.m_hAchievementPostResult[j].m_bResult);
						j++;
					}
				}
				this.m_hAchievementPostResult.Clear();
			}
			if (this.m_hBackendSynchronizedAchievementUsers.Count != 0)
			{
				if (this.OnAchievementsSynchronized != null)
				{
					int k = 0;
					int count3 = this.m_hBackendSynchronizedAchievementUsers.Count;
					while (k < count3)
					{
						this.OnAchievementsSynchronized(this.m_hBackendSynchronizedAchievementUsers[k]);
						k++;
					}
				}
				this.m_hBackendSynchronizedAchievementUsers.Clear();
			}
		}

		// Token: 0x06001ABA RID: 6842 RVA: 0x000DFE77 File Offset: 0x000DE077
		public void BackendCallback_AchievementPosted(SGUser hUser, int nAchievement, bool bResult)
		{
			this.m_hAchievementPostResult.Add(new SGPlatformServices.SGAchievementHandler.AchievementPostResult(hUser, nAchievement, bResult));
		}

		// Token: 0x06001ABB RID: 6843 RVA: 0x000DFE8C File Offset: 0x000DE08C
		public void BackendCallback_AchievementsSynchronized(SGUser hUser)
		{
			this.m_hBackendSynchronizedAchievementUsers.Add(hUser);
		}

		// Token: 0x04002064 RID: 8292
		public static readonly int MAX_ACHIEVEMENTS = 32;

		// Token: 0x04002065 RID: 8293
		private string[] m_hAchievementTags = new string[SGPlatformServices.SGAchievementHandler.MAX_ACHIEVEMENTS];

		// Token: 0x04002066 RID: 8294
		private SGPlatformServices m_hPlatformServices;

		// Token: 0x04002067 RID: 8295
		private List<SGUser> m_hBackendSynchronizedAchievementUsers = new List<SGUser>(4);

		// Token: 0x04002068 RID: 8296
		private List<SGPlatformServices.SGAchievementHandler.AchievmentPost> m_hPendingAchievements = new List<SGPlatformServices.SGAchievementHandler.AchievmentPost>(16);

		// Token: 0x04002069 RID: 8297
		private List<SGPlatformServices.SGAchievementHandler.AchievmentPost> m_hAchievementPostQueue = new List<SGPlatformServices.SGAchievementHandler.AchievmentPost>(16);

		// Token: 0x0400206A RID: 8298
		private List<SGPlatformServices.SGAchievementHandler.AchievementPostResult> m_hAchievementPostResult = new List<SGPlatformServices.SGAchievementHandler.AchievementPostResult>(16);

		// Token: 0x0400206B RID: 8299
		private float m_fAchievementPostDelay = -1f;

		// Token: 0x0400206F RID: 8303
		public static SGPlatformServices.SGAchievementHandler.MapAchievementsCallbackHandler MapAchievementsCallback;

		// Token: 0x020004E2 RID: 1250
		public struct AchievmentPost
		{
			// Token: 0x0600216C RID: 8556 RVA: 0x000FC01C File Offset: 0x000FA21C
			public AchievmentPost(int nAchievement, SGUser hUser, bool bIsSynchronizationPost)
			{
				this.m_nAchievement = nAchievement;
				this.m_hUser = hUser;
				this.m_bIsSynchronizationPost = bIsSynchronizationPost;
			}

			// Token: 0x04002E79 RID: 11897
			public SGUser m_hUser;

			// Token: 0x04002E7A RID: 11898
			public int m_nAchievement;

			// Token: 0x04002E7B RID: 11899
			public bool m_bIsSynchronizationPost;
		}

		// Token: 0x020004E3 RID: 1251
		public struct AchievementPostResult
		{
			// Token: 0x0600216D RID: 8557 RVA: 0x000FC033 File Offset: 0x000FA233
			public AchievementPostResult(SGUser hUser, int nAchievementID, bool bResult)
			{
				this.m_hUser = hUser;
				this.m_nAchievementID = nAchievementID;
				this.m_bResult = bResult;
			}

			// Token: 0x04002E7C RID: 11900
			public SGUser m_hUser;

			// Token: 0x04002E7D RID: 11901
			public int m_nAchievementID;

			// Token: 0x04002E7E RID: 11902
			public bool m_bResult;
		}

		// Token: 0x020004E4 RID: 1252
		// (Invoke) Token: 0x0600216F RID: 8559
		public delegate void OnAchievementPostedHandler(SGUser hUser, int nAchievement);

		// Token: 0x020004E5 RID: 1253
		// (Invoke) Token: 0x06002173 RID: 8563
		public delegate void OnAchievementPostResultHandler(SGUser hUser, int nAchievement, bool bSuccess);

		// Token: 0x020004E6 RID: 1254
		// (Invoke) Token: 0x06002177 RID: 8567
		public delegate void OnAchievementsSynchronizedHandler(SGUser hUser);

		// Token: 0x020004E7 RID: 1255
		// (Invoke) Token: 0x0600217B RID: 8571
		public delegate void MapAchievementsCallbackHandler(SGPlatformServices.SGAchievementHandler hAchievementHandlerInstance);
	}

	// Token: 0x0200021B RID: 539
	public class SGCloudSaveHandler
	{
		// Token: 0x06001ABD RID: 6845 RVA: 0x000DFEA3 File Offset: 0x000DE0A3
		public SGCloudSaveHandler(SGPlatformServices hPlatformServices)
		{
			this.m_hPlatformServices = hPlatformServices;
		}

		// Token: 0x06001ABE RID: 6846 RVA: 0x000DFEB9 File Offset: 0x000DE0B9
		public virtual void Init()
		{
			SGPlatformServices.UserHandler.OnUsersChanged += this.OnUsersChanged;
			this.m_hCloudUser = SGPlatformServices.UserHandler.GetCurrentUser();
		}

		// Token: 0x06001ABF RID: 6847 RVA: 0x000DFEE2 File Offset: 0x000DE0E2
		public virtual void Destroy()
		{
			SGPlatformServices.UserHandler.OnUsersChanged -= this.OnUsersChanged;
			this.CancelCurrentCloudOperations();
		}

		// Token: 0x06001AC0 RID: 6848 RVA: 0x000DFF01 File Offset: 0x000DE101
		public virtual void SetCloudSaveEnabled(bool bValue)
		{
			bool bEnableCloudSave = this.m_bEnableCloudSave;
			this.m_bEnableCloudSave = bValue;
		}

		// Token: 0x06001AC1 RID: 6849 RVA: 0x000DFF13 File Offset: 0x000DE113
		public virtual bool HasCloudSaveData()
		{
			return false;
		}

		// Token: 0x06001AC2 RID: 6850 RVA: 0x000DFF16 File Offset: 0x000DE116
		public virtual bool QueueCloudSave(SGGameProfile hGameProfile)
		{
			return this.m_bEnableCloudSave;
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x000DFF1E File Offset: 0x000DE11E
		public virtual bool HasQueuedCloudSave()
		{
			return false;
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x000DFF21 File Offset: 0x000DE121
		public virtual SGPlatformServices.SGCloudSaveHandler.Result FlushQueuedCloudSave()
		{
			return SGPlatformServices.SGCloudSaveHandler.Result.Success;
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x000DFF24 File Offset: 0x000DE124
		public virtual SGGameProfile.MergeResult MergeCloudSaveData(SGGameProfile hGameProfile)
		{
			return SGGameProfile.MergeResult.None;
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x000DFF28 File Offset: 0x000DE128
		public virtual void Update()
		{
			if (this.m_bAllowAutoFlushPendingCloudSave && this.HasQueuedCloudSave())
			{
				SGPlatformServices.SGCloudSaveHandler.Result result = this.FlushQueuedCloudSave();
				if (result != SGPlatformServices.SGCloudSaveHandler.Result.Error)
				{
				}
			}
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x000DFF53 File Offset: 0x000DE153
		public virtual bool ClearCloudData()
		{
			return true;
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x000DFF56 File Offset: 0x000DE156
		public virtual void CancelCurrentCloudOperations()
		{
		}

		// Token: 0x06001AC9 RID: 6857 RVA: 0x000DFF58 File Offset: 0x000DE158
		protected virtual void OnUsersChanged(List<SGPlatformServices.SGUserHandler.UserChange> hSignInChanges)
		{
			int i = 0;
			int count = hSignInChanges.Count;
			while (i < count)
			{
				if (hSignInChanges[i].HasFlags(SGPlatformServices.SGUserHandler.UserChange.Flags.MarkUserPrimaryUser))
				{
					this.m_hCloudUser = hSignInChanges[i].m_hUser;
					this.CancelCurrentCloudOperations();
				}
				else if (this.m_hCloudUser == hSignInChanges[i].m_hUser && hSignInChanges[i].HasFlags((SGPlatformServices.SGUserHandler.UserChange.Flags)6))
				{
					this.CancelCurrentCloudOperations();
				}
				i++;
			}
		}

		// Token: 0x04002070 RID: 8304
		protected SGPlatformServices m_hPlatformServices;

		// Token: 0x04002071 RID: 8305
		protected SGUser m_hCloudUser;

		// Token: 0x04002072 RID: 8306
		protected bool m_bEnableCloudSave;

		// Token: 0x04002073 RID: 8307
		protected bool m_bAllowAutoFlushPendingCloudSave = true;

		// Token: 0x020004E8 RID: 1256
		public enum Result
		{
			// Token: 0x04002E80 RID: 11904
			Error,
			// Token: 0x04002E81 RID: 11905
			Success,
			// Token: 0x04002E82 RID: 11906
			CloudNotAvailable,
			// Token: 0x04002E83 RID: 11907
			NoCloudSaveQueued
		}
	}

	// Token: 0x0200021C RID: 540
	public class SGPlatformBackend
	{
		// Token: 0x06001ACA RID: 6858 RVA: 0x000DFFD0 File Offset: 0x000DE1D0
		public SGPlatformBackend(SGPlatformServices hPlatformServices)
		{
			this.m_hPlatformServices = hPlatformServices;
		}

		// Token: 0x06001ACB RID: 6859 RVA: 0x000DFFEC File Offset: 0x000DE1EC
		public virtual void Init()
		{
		}

		// Token: 0x06001ACC RID: 6860 RVA: 0x000DFFEE File Offset: 0x000DE1EE
		public virtual void Login()
		{
		}

		// Token: 0x06001ACD RID: 6861 RVA: 0x000DFFF0 File Offset: 0x000DE1F0
		public void Destroy()
		{
			this.DestroyBackend();
			this.m_hPlatformServices = null;
		}

		// Token: 0x06001ACE RID: 6862 RVA: 0x000DFFFF File Offset: 0x000DE1FF
		public virtual void Update()
		{
		}

		// Token: 0x06001ACF RID: 6863 RVA: 0x000E0001 File Offset: 0x000DE201
		public virtual void DestroyBackend()
		{
		}

		// Token: 0x06001AD0 RID: 6864 RVA: 0x000E0004 File Offset: 0x000DE204
		public virtual void ProcessPendingAchievements(ref List<SGPlatformServices.SGAchievementHandler.AchievmentPost> hPendingAchievements)
		{
			if (hPendingAchievements.Count != 0)
			{
				SGPlatformServices.SGAchievementHandler achievementHandler = SGPlatformServices.AchievementHandler;
				int i = 0;
				int count = hPendingAchievements.Count;
				while (i < count)
				{
					if (hPendingAchievements[i].m_bIsSynchronizationPost)
					{
						(hPendingAchievements[i].m_hUser as SGPlatformServices.SGPlatformBackend.DummyUser).AddUnlockedAchievementFlags(1 << hPendingAchievements[i].m_nAchievement);
					}
					else
					{
						achievementHandler.BackendCallback_AchievementPosted(hPendingAchievements[i].m_hUser, hPendingAchievements[i].m_nAchievement, true);
					}
					i++;
				}
				hPendingAchievements.Clear();
			}
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x000E0098 File Offset: 0x000DE298
		public virtual void ProcessUsers(ref List<SGUser> hUsers, ref List<SGPlatformServices.SGUserHandler.UserChange> hUserChanges)
		{
			int i = 0;
			int count = hUsers.Count;
			while (i < count)
			{
				SGPlatformServices.SGUserHandler.UserChange.Flags flags = SGPlatformServices.SGUserHandler.UserChange.Flags.Blank;
				SGPlatformServices.SGPlatformBackend.DummyUser dummyUser = hUsers[i] as SGPlatformServices.SGPlatformBackend.DummyUser;
				if (!dummyUser.IsInitialized())
				{
					dummyUser.SetInitialized();
					flags = SGPlatformServices.SGUserHandler.UserChange.Flags.UserSignedIn;
					flags |= SGPlatformServices.SGUserHandler.UserChange.Flags.UserInit;
					if (i == 0)
					{
						flags |= SGPlatformServices.SGUserHandler.UserChange.Flags.MarkUserPrimaryUser;
					}
				}
				this.PostUserChangeIfNeeded(dummyUser, flags, ref hUserChanges);
				i++;
			}
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x000E00F0 File Offset: 0x000DE2F0
		protected void PostUserChangeIfNeeded(SGUser hUser, SGPlatformServices.SGUserHandler.UserChange.Flags nUserChangeFlags, ref List<SGPlatformServices.SGUserHandler.UserChange> hUserChanges)
		{
			if (nUserChangeFlags != SGPlatformServices.SGUserHandler.UserChange.Flags.Blank)
			{
				if ((nUserChangeFlags & SGPlatformServices.SGUserHandler.UserChange.Flags.MarkUserPrimaryUser) != SGPlatformServices.SGUserHandler.UserChange.Flags.Blank)
				{
					SGUser currentUser = SGPlatformServices.UserHandler.GetCurrentUser();
					if (currentUser != hUser)
					{
						this.PostUserChangeIfNeeded(currentUser, SGPlatformServices.SGUserHandler.UserChange.Flags.LostPrimaryUser, ref hUserChanges);
					}
				}
				SGPlatformServices.SGUserHandler.UserChange userChange = default(SGPlatformServices.SGUserHandler.UserChange);
				userChange.m_hUser = hUser;
				userChange.m_nFlags = nUserChangeFlags;
				hUserChanges.Add(userChange);
			}
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x000E013E File Offset: 0x000DE33E
		[Conditional("SGFWDEBUG")]
		private void DebugOutputUserChange(SGUser hUser, SGPlatformServices.SGUserHandler.UserChange.Flags nUserFlags)
		{
		}

		// Token: 0x06001AD4 RID: 6868 RVA: 0x000E0144 File Offset: 0x000DE344
		public int AddUserInstancesToCache(int nCacheSize)
		{
			for (int i = 0; i < nCacheSize; i++)
			{
				this.m_hPlatformUsersCache.Add(this.CreatePlatformUser());
			}
			return this.m_hPlatformUsersCache.Count;
		}

		// Token: 0x06001AD5 RID: 6869 RVA: 0x000E017C File Offset: 0x000DE37C
		public SGUser GetPlatformUser()
		{
			int num = this.m_hPlatformUsersCache.Count;
			if (num == 0)
			{
				num = this.AddUserInstancesToCache(8);
			}
			int num2 = num - 1;
			SGPlatformServices.SGPlatformUser_Base sgplatformUser_Base = this.m_hPlatformUsersCache[num2] as SGPlatformServices.SGPlatformUser_Base;
			sgplatformUser_Base.UpdateUniqueID();
			this.m_hPlatformUsersCache.RemoveAt(num2);
			return sgplatformUser_Base;
		}

		// Token: 0x06001AD6 RID: 6870 RVA: 0x000E01C7 File Offset: 0x000DE3C7
		public void ReleasePlatformUser(SGUser hUser)
		{
			(hUser as SGPlatformServices.SGPlatformUser_Base).ClearUniqueID();
			this.m_hPlatformUsersCache.Add(hUser);
		}

		// Token: 0x06001AD7 RID: 6871 RVA: 0x000E01E0 File Offset: 0x000DE3E0
		[Conditional("UNITY_PS5")]
		public virtual void PS5_Activity_Start(string sActivityID)
		{
		}

		// Token: 0x06001AD8 RID: 6872 RVA: 0x000E01E2 File Offset: 0x000DE3E2
		[Conditional("UNITY_PS5")]
		public virtual void PS5_Activity_End(string sActivityID, string sOutcome = null)
		{
		}

		// Token: 0x06001AD9 RID: 6873 RVA: 0x000E01E4 File Offset: 0x000DE3E4
		[Conditional("UNITY_PS5")]
		public virtual void PS5_Activity_Terminate(string sActivityID)
		{
		}

		// Token: 0x06001ADA RID: 6874 RVA: 0x000E01E6 File Offset: 0x000DE3E6
		[Conditional("UNITY_PS5")]
		public virtual void PS5_Activity_Availability(List<string> hAvailableAcitivies, List<string> hUnavailableActivities)
		{
		}

		// Token: 0x06001ADB RID: 6875 RVA: 0x000E01E8 File Offset: 0x000DE3E8
		public virtual bool GetRequestedLaunchActivity(bool bConsume, out string sActivityID)
		{
			sActivityID = string.Empty;
			return !string.IsNullOrEmpty(sActivityID);
		}

		// Token: 0x06001ADC RID: 6876 RVA: 0x000E01FB File Offset: 0x000DE3FB
		protected virtual SGUser CreatePlatformUser()
		{
			return new SGPlatformServices.SGPlatformBackend.DummyUser();
		}

		// Token: 0x06001ADD RID: 6877 RVA: 0x000E0202 File Offset: 0x000DE402
		public virtual void ShowAchievementsUI()
		{
		}

		// Token: 0x06001ADE RID: 6878 RVA: 0x000E0204 File Offset: 0x000DE404
		public virtual SGPlatformServices.SGCloudSaveHandler CreateCloudSaveHandler()
		{
			return new SGPlatformServices.SGCloudSaveHandler(this.m_hPlatformServices);
		}

		// Token: 0x06001ADF RID: 6879 RVA: 0x000E0211 File Offset: 0x000DE411
		public virtual void OnProfileSaved(SGGameProfile hGameProfile)
		{
		}

		// Token: 0x06001AE0 RID: 6880 RVA: 0x000E0213 File Offset: 0x000DE413
		public virtual bool IsOverlayVisible()
		{
			return false;
		}

		// Token: 0x04002074 RID: 8308
		protected SGPlatformServices m_hPlatformServices;

		// Token: 0x04002075 RID: 8309
		private List<SGUser> m_hPlatformUsersCache = new List<SGUser>(16);

		// Token: 0x020004E9 RID: 1257
		private class DummyUser : SGPlatformServices.SGPlatformUser_Base
		{
			// Token: 0x0600217E RID: 8574 RVA: 0x000FC04A File Offset: 0x000FA24A
			public DummyUser()
			{
				this.m_sName = Environment.UserName;
				if (string.IsNullOrEmpty(this.m_sName))
				{
					this.m_sName = "User";
				}
				this.m_nUserFlags |= 1;
			}
		}
	}

	// Token: 0x0200021D RID: 541
	// (Invoke) Token: 0x06001AE2 RID: 6882
	public delegate SGPlatformServices.SGPlatformBackend CreatePlatformBackendDelegate(SGPlatformServices hServicesInstance);

	// Token: 0x0200021E RID: 542
	// (Invoke) Token: 0x06001AE6 RID: 6886
	public delegate void OnPlatformServicesInitializedDelegate();

	// Token: 0x0200021F RID: 543
	protected class SGPlatformUser_Base : SGUser
	{
		// Token: 0x06001AE9 RID: 6889 RVA: 0x000E0216 File Offset: 0x000DE416
		protected SGPlatformUser_Base()
		{
		}

		// Token: 0x06001AEA RID: 6890 RVA: 0x000E021E File Offset: 0x000DE41E
		public void SetName(string sName)
		{
			this.m_sName = sName;
		}

		// Token: 0x06001AEB RID: 6891 RVA: 0x000E0227 File Offset: 0x000DE427
		public void AddUnlockedAchievementFlags(int nFlags)
		{
			this.m_achievements.AddBits(nFlags);
		}

		// Token: 0x06001AEC RID: 6892 RVA: 0x000E0235 File Offset: 0x000DE435
		public void SetAchievementsFetched(int nFetchedAchievementFlags)
		{
			this.AddUnlockedAchievementFlags(nFetchedAchievementFlags);
			this.m_nUserFlags |= 1;
		}

		// Token: 0x06001AED RID: 6893 RVA: 0x000E024C File Offset: 0x000DE44C
		public bool IsInitialized()
		{
			return (this.m_nUserFlags & 2) != 0;
		}

		// Token: 0x06001AEE RID: 6894 RVA: 0x000E0259 File Offset: 0x000DE459
		public void SetInitialized()
		{
			this.m_nUserFlags |= 2;
		}

		// Token: 0x06001AEF RID: 6895 RVA: 0x000E0269 File Offset: 0x000DE469
		public void AddFlag(int nFlag)
		{
			this.m_nUserFlags |= nFlag;
		}

		// Token: 0x06001AF0 RID: 6896 RVA: 0x000E0279 File Offset: 0x000DE479
		public void UpdateUniqueID()
		{
			this.m_nUniqueID = ++SGPlatformServices.SGPlatformUser_Base.l_nInstanceCounter;
		}

		// Token: 0x06001AF1 RID: 6897 RVA: 0x000E028E File Offset: 0x000DE48E
		public void ClearUniqueID()
		{
			this.m_nUniqueID = 0;
		}

		// Token: 0x04002076 RID: 8310
		private static int l_nInstanceCounter;
	}

	// Token: 0x02000220 RID: 544
	public class SGUserHandler
	{
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06001AF2 RID: 6898 RVA: 0x000E0298 File Offset: 0x000DE498
		// (remove) Token: 0x06001AF3 RID: 6899 RVA: 0x000E02D0 File Offset: 0x000DE4D0
		public event SGPlatformServices.SGUserHandler.OnUsersChangeHandler OnUsersChanged;

		// Token: 0x06001AF4 RID: 6900 RVA: 0x000E0308 File Offset: 0x000DE508
		public SGUserHandler(SGPlatformServices hPlatformServices)
		{
			this.m_hPlatformServices = hPlatformServices;
			SGPlatformServices.SGPlatformBackend hPlatformBackend = this.m_hPlatformServices.m_hPlatformBackend;
			hPlatformBackend.AddUserInstancesToCache(4);
			int i = 0;
			int num = 4;
			while (i < num)
			{
				this.m_hUsers.Add(hPlatformBackend.GetPlatformUser());
				i++;
			}
			this.m_hSystemUser = (this.m_hCurrentUser = this.m_hUsers[0]);
		}

		// Token: 0x06001AF5 RID: 6901 RVA: 0x000E0398 File Offset: 0x000DE598
		private void InitializeSystemUser()
		{
			SGPlatformServices.SGPlatformUser_Base sgplatformUser_Base = this.m_hSystemUser as SGPlatformServices.SGPlatformUser_Base;
			sgplatformUser_Base.AddFlag(10);
			sgplatformUser_Base.SetName("System");
			SGPlatformServices.SGUserHandler.UserChange userChange;
			userChange.m_hUser = this.m_hSystemUser;
			userChange.m_nFlags = (SGPlatformServices.SGUserHandler.UserChange.Flags)73;
			this.m_hUserChanges.Add(userChange);
		}

		// Token: 0x06001AF6 RID: 6902 RVA: 0x000E03E4 File Offset: 0x000DE5E4
		public bool IsCurrentUserSystemUser()
		{
			return this.m_hCurrentUser == this.m_hSystemUser;
		}

		// Token: 0x06001AF7 RID: 6903 RVA: 0x000E03F4 File Offset: 0x000DE5F4
		public int GetNumberOfUsers()
		{
			return this.m_hUsers.Count;
		}

		// Token: 0x06001AF8 RID: 6904 RVA: 0x000E0401 File Offset: 0x000DE601
		public SGUser GetUser(int nIndex)
		{
			return this.m_hUsers[nIndex];
		}

		// Token: 0x06001AF9 RID: 6905 RVA: 0x000E040F File Offset: 0x000DE60F
		public SGUser GetCurrentUser()
		{
			return this.m_hCurrentUser;
		}

		// Token: 0x06001AFA RID: 6906 RVA: 0x000E0418 File Offset: 0x000DE618
		public bool SetCurrentUser(SGUser hUser)
		{
			if (this.m_hCurrentUser == hUser)
			{
				return false;
			}
			SGPlatformServices.SGUserHandler.UserChange userChange = default(SGPlatformServices.SGUserHandler.UserChange);
			userChange.m_hUser = this.m_hCurrentUser;
			userChange.m_nFlags = SGPlatformServices.SGUserHandler.UserChange.Flags.LostPrimaryUser;
			this.m_hUserChanges.Add(userChange);
			this.m_hCurrentUser = hUser;
			SGPlatformServices.SGUserHandler.UserChange userChange2 = default(SGPlatformServices.SGUserHandler.UserChange);
			userChange2.m_hUser = this.m_hCurrentUser;
			userChange2.m_nFlags = SGPlatformServices.SGUserHandler.UserChange.Flags.MarkUserPrimaryUser;
			this.m_hUserChanges.Add(userChange2);
			return true;
		}

		// Token: 0x06001AFB RID: 6907 RVA: 0x000E048B File Offset: 0x000DE68B
		public void Update()
		{
			this.m_hPlatformServices.m_hPlatformBackend.ProcessUsers(ref this.m_hUsers, ref this.m_hUserChanges);
		}

		// Token: 0x06001AFC RID: 6908 RVA: 0x000E04AC File Offset: 0x000DE6AC
		public void RunCallbacks()
		{
			if (this.m_hUserChanges.Count != 0)
			{
				int i = 0;
				int count = this.m_hUserChanges.Count;
				while (i < count)
				{
					SGUser hUser = this.m_hUserChanges[i].m_hUser;
					if (this.m_hUserChanges[i].HasFlags(SGPlatformServices.SGUserHandler.UserChange.Flags.UserSignedOut))
					{
						hUser.OnUserSignedOut();
					}
					if (this.m_hUserChanges[i].HasFlags(SGPlatformServices.SGUserHandler.UserChange.Flags.MarkUserPrimaryUser))
					{
						this.m_hCurrentUser = hUser;
					}
					if (this.m_hUserChanges[i].HasFlags(SGPlatformServices.SGUserHandler.UserChange.Flags.UserSignedIn))
					{
						(hUser as SGPlatformServices.SGPlatformUser_Base).AddFlag(4);
					}
					if (this.m_hUserChanges[i].HasFlags(SGPlatformServices.SGUserHandler.UserChange.Flags.UserRemoved))
					{
						hUser.OnUserRemoved();
						this.m_hTempUserList.Add(hUser);
					}
					i++;
				}
				int count2 = this.m_hTempUserList.Count;
				if (count2 != 0)
				{
					for (int j = 0; j < count2; j++)
					{
						if (this.m_hCurrentUser == this.m_hTempUserList[j])
						{
							this.SetCurrentUser(this.m_hSystemUser);
							break;
						}
					}
				}
				if (this.OnUsersChanged != null)
				{
					this.OnUsersChanged(this.m_hUserChanges);
				}
				this.m_hUserChanges.Clear();
				if (count2 != 0)
				{
					for (int k = 0; k < count2; k++)
					{
						SGUser sguser = this.m_hTempUserList[k];
						this.m_hUsers.Remove(sguser);
						this.m_hPlatformServices.m_hPlatformBackend.ReleasePlatformUser(sguser);
					}
					this.m_hTempUserList.Clear();
				}
			}
		}

		// Token: 0x04002077 RID: 8311
		private SGUser m_hCurrentUser;

		// Token: 0x04002078 RID: 8312
		private SGUser m_hSystemUser;

		// Token: 0x04002079 RID: 8313
		private List<SGUser> m_hUsers = new List<SGUser>(32);

		// Token: 0x0400207A RID: 8314
		private List<SGPlatformServices.SGUserHandler.UserChange> m_hUserChanges = new List<SGPlatformServices.SGUserHandler.UserChange>(16);

		// Token: 0x0400207B RID: 8315
		private List<SGUser> m_hTempUserList = new List<SGUser>(8);

		// Token: 0x0400207C RID: 8316
		private SGPlatformServices m_hPlatformServices;

		// Token: 0x020004EA RID: 1258
		public struct UserChange
		{
			// Token: 0x0600217F RID: 8575 RVA: 0x000FC083 File Offset: 0x000FA283
			private static void NiceAppendFlag(ref string sDestination, SGPlatformServices.SGUserHandler.UserChange.Flags nFlagMask, SGPlatformServices.SGUserHandler.UserChange.Flags nCurrentCheckFlag, string sFlagText)
			{
				if ((nFlagMask & nCurrentCheckFlag) != SGPlatformServices.SGUserHandler.UserChange.Flags.Blank)
				{
					sDestination += string.Format("{0}{1}", string.IsNullOrEmpty(sDestination) ? "" : "|", sFlagText);
				}
			}

			// Token: 0x06002180 RID: 8576 RVA: 0x000FC0B4 File Offset: 0x000FA2B4
			public static string FlagsAsNiceString(SGPlatformServices.SGUserHandler.UserChange.Flags nFlags)
			{
				string empty = string.Empty;
				SGPlatformServices.SGUserHandler.UserChange.NiceAppendFlag(ref empty, nFlags, SGPlatformServices.SGUserHandler.UserChange.Flags.UserInit, "UserInit");
				SGPlatformServices.SGUserHandler.UserChange.NiceAppendFlag(ref empty, nFlags, SGPlatformServices.SGUserHandler.UserChange.Flags.UserSignedIn, "UserSignedIn");
				SGPlatformServices.SGUserHandler.UserChange.NiceAppendFlag(ref empty, nFlags, SGPlatformServices.SGUserHandler.UserChange.Flags.UserSignedOut, "UserSignedOut");
				SGPlatformServices.SGUserHandler.UserChange.NiceAppendFlag(ref empty, nFlags, SGPlatformServices.SGUserHandler.UserChange.Flags.MarkUserPrimaryUser, "MarkUserPrimaryUser");
				SGPlatformServices.SGUserHandler.UserChange.NiceAppendFlag(ref empty, nFlags, SGPlatformServices.SGUserHandler.UserChange.Flags.LostPrimaryUser, "LostPrimaryUser");
				SGPlatformServices.SGUserHandler.UserChange.NiceAppendFlag(ref empty, nFlags, SGPlatformServices.SGUserHandler.UserChange.Flags.PickedUser, "PickedUser");
				SGPlatformServices.SGUserHandler.UserChange.NiceAppendFlag(ref empty, nFlags, SGPlatformServices.SGUserHandler.UserChange.Flags.UserAdded, "UserAdded");
				SGPlatformServices.SGUserHandler.UserChange.NiceAppendFlag(ref empty, nFlags, SGPlatformServices.SGUserHandler.UserChange.Flags.UserRemoved, "UserRemoved");
				return empty;
			}

			// Token: 0x06002181 RID: 8577 RVA: 0x000FC13F File Offset: 0x000FA33F
			public bool HasFlags(SGPlatformServices.SGUserHandler.UserChange.Flags nFlags)
			{
				return (this.m_nFlags & nFlags) > SGPlatformServices.SGUserHandler.UserChange.Flags.Blank;
			}

			// Token: 0x04002E84 RID: 11908
			public SGUser m_hUser;

			// Token: 0x04002E85 RID: 11909
			public SGPlatformServices.SGUserHandler.UserChange.Flags m_nFlags;

			// Token: 0x0200053D RID: 1341
			public enum Flags
			{
				// Token: 0x0400303A RID: 12346
				Blank,
				// Token: 0x0400303B RID: 12347
				UserInit,
				// Token: 0x0400303C RID: 12348
				UserSignedIn,
				// Token: 0x0400303D RID: 12349
				UserSignedOut = 4,
				// Token: 0x0400303E RID: 12350
				MarkUserPrimaryUser = 8,
				// Token: 0x0400303F RID: 12351
				LostPrimaryUser = 16,
				// Token: 0x04003040 RID: 12352
				PickedUser = 32,
				// Token: 0x04003041 RID: 12353
				UserAdded = 64,
				// Token: 0x04003042 RID: 12354
				UserRemoved = 128
			}
		}

		// Token: 0x020004EB RID: 1259
		// (Invoke) Token: 0x06002183 RID: 8579
		public delegate void OnUsersChangeHandler(List<SGPlatformServices.SGUserHandler.UserChange> hSignInChanges);
	}

	// Token: 0x02000221 RID: 545
	public class SGSteamBackend : SGPlatformServices.SGPlatformBackend
	{
		// Token: 0x06001AFD RID: 6909 RVA: 0x000E063C File Offset: 0x000DE83C
		public SGSteamBackend(SGPlatformServices hPlatformServices)
			: base(hPlatformServices)
		{
		}

		// Token: 0x06001AFE RID: 6910 RVA: 0x000E06A9 File Offset: 0x000DE8A9
		public string GetGameLanguage()
		{
			return this.m_sGameLanguage;
		}

		// Token: 0x06001AFF RID: 6911 RVA: 0x000E06B4 File Offset: 0x000DE8B4
		public override void Init()
		{
			if (!SteamAPI.Init(this.m_nAppID))
			{
				Application.Quit();
				return;
			}
			this.m_hSteamClient = SteamAPI.SteamClient();
			if (!this.InitSteamContext())
			{
				Application.Quit();
				return;
			}
			this.m_nSteamGameID = (ulong)this.m_hSteamUtils.GetAppID();
			this.m_nSteamUserID = this.m_hSteamUser.GetSteamID();
			this.m_sGameLanguage = this.m_hSteamApps.GetCurrentGameLanguage();
			this.RegisterCallbacks();
		}

		// Token: 0x06001B00 RID: 6912 RVA: 0x000E0728 File Offset: 0x000DE928
		public override void DestroyBackend()
		{
			if (this.m_hSteamClient != null)
			{
				this.m_nSteamUserID = 0UL;
				this.m_nSteamGameID = 0UL;
				this.m_bStoreStats = false;
				this.m_nStatsState = SGPlatformServices.SGSteamBackend.StatsState.Uninitialized;
				this.m_hPendingAchievementPosts.Clear();
				this.UnregisterCallbacks();
				SteamAPI.Shutdown();
				this.m_hSteamApps = null;
				this.m_hSteamClient = null;
				this.m_hSteamUser = null;
				this.m_hSteamFriends = null;
				this.m_hSteamUserStats = null;
				this.m_hSteamUtils = null;
			}
		}

		// Token: 0x06001B01 RID: 6913 RVA: 0x000E079B File Offset: 0x000DE99B
		private bool GetSteamAchievementID(int nGameAchievementID, out string sSteamAchievementID)
		{
			sSteamAchievementID = SGPlatformServices.AchievementHandler.GetAchievementTag(nGameAchievementID);
			return true;
		}

		// Token: 0x06001B02 RID: 6914 RVA: 0x000E07AB File Offset: 0x000DE9AB
		private bool GetGameAchievementID(string sSteamAchievementID, out int nGameAchievementID)
		{
			nGameAchievementID = SGPlatformServices.AchievementHandler.GetAchievementID(sSteamAchievementID);
			return nGameAchievementID != -1;
		}

		// Token: 0x06001B03 RID: 6915 RVA: 0x000E07C4 File Offset: 0x000DE9C4
		public override void ProcessPendingAchievements(ref List<SGPlatformServices.SGAchievementHandler.AchievmentPost> hPendingAchievements)
		{
			int i = 0;
			int count = hPendingAchievements.Count;
			while (i < count)
			{
				string text;
				if (this.GetSteamAchievementID(hPendingAchievements[i].m_nAchievement, out text))
				{
					this.SetAchievement(text);
				}
				i++;
			}
			hPendingAchievements.Clear();
		}

		// Token: 0x06001B04 RID: 6916 RVA: 0x000E080C File Offset: 0x000DEA0C
		public override void ProcessUsers(ref List<SGUser> hUsers, ref List<SGPlatformServices.SGUserHandler.UserChange> hUserChanges)
		{
			if (this.m_hSteamClient == null)
			{
				return;
			}
			int i = 0;
			int count = hUsers.Count;
			while (i < count)
			{
				SGPlatformServices.SGSteamBackend.SGSteamUser sgsteamUser = hUsers[i] as SGPlatformServices.SGSteamBackend.SGSteamUser;
				SGPlatformServices.SGUserHandler.UserChange.Flags flags = SGPlatformServices.SGUserHandler.UserChange.Flags.Blank;
				if (!sgsteamUser.IsInitialized())
				{
					sgsteamUser.SetInitialized();
					sgsteamUser.SetName(this.m_hSteamFriends.GetPersonaName());
					sgsteamUser.m_nSteamUserID = this.m_nSteamUserID;
					sgsteamUser.UpdateSaveName();
					flags = SGPlatformServices.SGUserHandler.UserChange.Flags.UserSignedIn;
					flags |= SGPlatformServices.SGUserHandler.UserChange.Flags.UserInit;
				}
				base.PostUserChangeIfNeeded(sgsteamUser, flags, ref hUserChanges);
				i++;
			}
		}

		// Token: 0x06001B05 RID: 6917 RVA: 0x000E0886 File Offset: 0x000DEA86
		protected override SGUser CreatePlatformUser()
		{
			return new SGPlatformServices.SGSteamBackend.SGSteamUser();
		}

		// Token: 0x06001B06 RID: 6918 RVA: 0x000E088D File Offset: 0x000DEA8D
		public override void Update()
		{
			if (this.m_hSteamClient == null)
			{
				return;
			}
			SteamAPI.RunCallbacks();
			this.UpdateStats();
		}

		// Token: 0x06001B07 RID: 6919 RVA: 0x000E08A3 File Offset: 0x000DEAA3
		public override bool IsOverlayVisible()
		{
			return this.m_hSteamUtils != null && this.m_bIsSteamOverlayActive;
		}

		// Token: 0x06001B08 RID: 6920 RVA: 0x000E08B5 File Offset: 0x000DEAB5
		private void SetAchievement(string sAchievement)
		{
			if (this.m_hSteamUserStats == null)
			{
				return;
			}
			this.m_hPendingAchievementPosts.AddUnique(sAchievement);
		}

		// Token: 0x06001B09 RID: 6921 RVA: 0x000E08D0 File Offset: 0x000DEAD0
		private bool InitSteamContext()
		{
			if (this.m_hSteamClient == null)
			{
				return false;
			}
			uint num = (uint)SteamAPI.SteamAPI_GetHSteamUser();
			uint num2 = (uint)SteamAPI.SteamAPI_GetHSteamPipe();
			this.m_hSteamUser = this.m_hSteamClient.GetISteamUser(num, num2, this.STEAMUSER_INTERFACE_VERSION);
			if (this.m_hSteamUser.GetIntPtr() == IntPtr.Zero)
			{
				return false;
			}
			this.m_hSteamFriends = this.m_hSteamClient.GetISteamFriends(num, num2, this.STEAMFRIENDS_INTERFACE_VERSION);
			if (this.m_hSteamFriends.GetIntPtr() == IntPtr.Zero)
			{
				return false;
			}
			this.m_hSteamUserStats = this.m_hSteamClient.GetISteamUserStats(num, num2, this.STEAMUSERSTATS_INTERFACE_VERSION);
			if (this.m_hSteamUserStats.GetIntPtr() == IntPtr.Zero)
			{
				return false;
			}
			this.m_hSteamUtils = this.m_hSteamClient.GetISteamUtils(num2, this.STEAMUTILS_INTERFACE_VERSION);
			if (this.m_hSteamUtils.GetIntPtr() == IntPtr.Zero)
			{
				return false;
			}
			this.m_hSteamApps = this.m_hSteamClient.GetISteamApps(num, num2, this.STEAMAPPS_INTERFACE_VERSION);
			return !(this.m_hSteamApps.GetIntPtr() == IntPtr.Zero);
		}

		// Token: 0x06001B0A RID: 6922 RVA: 0x000E09F0 File Offset: 0x000DEBF0
		private void UpdateStats()
		{
			if (this.m_hSteamUserStats == null)
			{
				return;
			}
			switch (this.m_nStatsState)
			{
			case SGPlatformServices.SGSteamBackend.StatsState.Uninitialized:
				if (this.m_hSteamUserStats.RequestCurrentStats())
				{
					this.m_nStatsState = SGPlatformServices.SGSteamBackend.StatsState.Pending;
					return;
				}
				break;
			case SGPlatformServices.SGSteamBackend.StatsState.Pending:
				break;
			case SGPlatformServices.SGSteamBackend.StatsState.Ready:
				this.ProcessStats();
				break;
			default:
				return;
			}
		}

		// Token: 0x06001B0B RID: 6923 RVA: 0x000E0A3C File Offset: 0x000DEC3C
		private void ProcessStats()
		{
			int i = 0;
			int count = this.m_hPendingAchievementPosts.Count;
			while (i < count)
			{
				this.m_hSteamUserStats.SetAchievement(this.m_hPendingAchievementPosts[i]);
				this.m_bStoreStats = true;
				i++;
			}
			this.m_hPendingAchievementPosts.Clear();
			if (this.m_bStoreStats)
			{
				bool flag = this.m_hSteamUserStats.StoreStats();
				this.m_bStoreStats = !flag;
			}
		}

		// Token: 0x06001B0C RID: 6924 RVA: 0x000E0AA9 File Offset: 0x000DECA9
		private void OnOverlayActivated(GameOverlayActivated_t overlayActivatedData)
		{
			this.m_bIsSteamOverlayActive = overlayActivatedData.m_bActive > 0;
		}

		// Token: 0x06001B0D RID: 6925 RVA: 0x000E0ABC File Offset: 0x000DECBC
		private void OnAchievementStored(UserAchievementStored_t achievementData)
		{
			int num;
			if (this.GetGameAchievementID(achievementData.m_rgchAchievementName, out num))
			{
				SGPlatformServices.SGUserHandler userHandler = SGPlatformServices.UserHandler;
				int num2 = 1 << num;
				int i = 0;
				int numberOfUsers = userHandler.GetNumberOfUsers();
				while (i < numberOfUsers)
				{
					SGPlatformServices.SGSteamBackend.SGSteamUser sgsteamUser = userHandler.GetUser(i) as SGPlatformServices.SGSteamBackend.SGSteamUser;
					if (sgsteamUser != null)
					{
						sgsteamUser.AddUnlockedAchievementFlags(num2);
					}
					i++;
				}
				SGPlatformServices.AchievementHandler.BackendCallback_AchievementPosted(userHandler.GetCurrentUser(), num, true);
			}
		}

		// Token: 0x06001B0E RID: 6926 RVA: 0x000E0B28 File Offset: 0x000DED28
		private void OnUserStatsReceived(UserStatsReceived_t pUserStatsReceived_t)
		{
			if (pUserStatsReceived_t.m_nGameID == (ulong)this.m_nAppID)
			{
				if (pUserStatsReceived_t.m_eResult == EResult.k_EResultOK)
				{
					SGPlatformServices.SGAchievementHandler achievementHandler = SGPlatformServices.AchievementHandler;
					int num = 0;
					for (int i = 0; i < SGPlatformServices.SGAchievementHandler.MAX_ACHIEVEMENTS; i++)
					{
						bool flag = false;
						if (this.m_hSteamUserStats.GetAchievement(achievementHandler.GetAchievementTag(i), ref flag) && flag)
						{
							num |= 1 << i;
						}
					}
					SGPlatformServices.SGUserHandler userHandler = SGPlatformServices.UserHandler;
					int j = 0;
					int numberOfUsers = userHandler.GetNumberOfUsers();
					while (j < numberOfUsers)
					{
						SGPlatformServices.SGSteamBackend.SGSteamUser sgsteamUser = userHandler.GetUser(j) as SGPlatformServices.SGSteamBackend.SGSteamUser;
						if (sgsteamUser != null)
						{
							sgsteamUser.SetAchievementsFetched(num);
						}
						j++;
					}
					SGPlatformServices.AchievementHandler.BackendCallback_AchievementsSynchronized(userHandler.GetCurrentUser());
				}
				this.m_nStatsState = SGPlatformServices.SGSteamBackend.StatsState.Ready;
			}
		}

		// Token: 0x06001B0F RID: 6927 RVA: 0x000E0BE2 File Offset: 0x000DEDE2
		public bool IsInBigPictureMode()
		{
			return this.m_hSteamUtils != null && this.m_hSteamUtils.IsSteamInBigPictureMode();
		}

		// Token: 0x06001B10 RID: 6928 RVA: 0x000E0BFC File Offset: 0x000DEDFC
		private void RegisterCallbacks()
		{
			this.m_hAchievementStored = SGSteamCallback.CCallback<UserAchievementStored_t>.Create(1103, new SGSteamCallback.CCallback<UserAchievementStored_t>.CallbackFunc(this.OnAchievementStored));
			this.m_hUserStatsReceived = SGSteamCallback.CCallback<UserStatsReceived_t>.Create(1101, new SGSteamCallback.CCallback<UserStatsReceived_t>.CallbackFunc(this.OnUserStatsReceived));
			this.m_hOverlayActivated = SGSteamCallback.CCallback<GameOverlayActivated_t>.Create(331, new SGSteamCallback.CCallback<GameOverlayActivated_t>.CallbackFunc(this.OnOverlayActivated));
		}

		// Token: 0x06001B11 RID: 6929 RVA: 0x000E0C60 File Offset: 0x000DEE60
		private void UnregisterCallbacks()
		{
			if (this.m_hAchievementStored != null)
			{
				this.m_hAchievementStored.Dispose();
			}
			if (this.m_hUserStatsReceived != null)
			{
				this.m_hUserStatsReceived.Dispose();
			}
			if (this.m_hOverlayActivated != null)
			{
				this.m_hOverlayActivated.Dispose();
			}
			this.m_hAchievementStored = null;
			this.m_hUserStatsReceived = null;
			this.m_hOverlayActivated = null;
		}

		// Token: 0x0400207E RID: 8318
		private readonly string STEAMUSER_INTERFACE_VERSION = "SteamUser019";

		// Token: 0x0400207F RID: 8319
		private readonly string STEAMFRIENDS_INTERFACE_VERSION = "SteamFriends015";

		// Token: 0x04002080 RID: 8320
		private readonly string STEAMUTILS_INTERFACE_VERSION = "SteamUtils009";

		// Token: 0x04002081 RID: 8321
		private readonly string STEAMAPPS_INTERFACE_VERSION = "STEAMAPPS_INTERFACE_VERSION008";

		// Token: 0x04002082 RID: 8322
		private readonly string STEAMUSERSTATS_INTERFACE_VERSION = "STEAMUSERSTATS_INTERFACE_VERSION011";

		// Token: 0x04002083 RID: 8323
		private SGPlatformServices.SGSteamBackend.StatsState m_nStatsState;

		// Token: 0x04002084 RID: 8324
		private bool m_bStoreStats;

		// Token: 0x04002085 RID: 8325
		private List<string> m_hPendingAchievementPosts = new List<string>(4);

		// Token: 0x04002086 RID: 8326
		private ulong m_nSteamUserID;

		// Token: 0x04002087 RID: 8327
		private ulong m_nSteamGameID;

		// Token: 0x04002088 RID: 8328
		private string m_sGameLanguage = string.Empty;

		// Token: 0x04002089 RID: 8329
		private ISteamApps m_hSteamApps;

		// Token: 0x0400208A RID: 8330
		private ISteamClient m_hSteamClient;

		// Token: 0x0400208B RID: 8331
		private ISteamUser m_hSteamUser;

		// Token: 0x0400208C RID: 8332
		private ISteamFriends m_hSteamFriends;

		// Token: 0x0400208D RID: 8333
		private ISteamUserStats m_hSteamUserStats;

		// Token: 0x0400208E RID: 8334
		private ISteamUtils m_hSteamUtils;

		// Token: 0x0400208F RID: 8335
		private uint m_nAppID = 2008920U;

		// Token: 0x04002090 RID: 8336
		private bool m_bIsSteamOverlayActive;

		// Token: 0x04002091 RID: 8337
		private SGSteamCallback.CCallback<UserStatsReceived_t> m_hUserStatsReceived;

		// Token: 0x04002092 RID: 8338
		private SGSteamCallback.CCallback<UserAchievementStored_t> m_hAchievementStored;

		// Token: 0x04002093 RID: 8339
		private SGSteamCallback.CCallback<GameOverlayActivated_t> m_hOverlayActivated;

		// Token: 0x020004EC RID: 1260
		private enum StatsState
		{
			// Token: 0x04002E87 RID: 11911
			Uninitialized,
			// Token: 0x04002E88 RID: 11912
			Pending,
			// Token: 0x04002E89 RID: 11913
			Ready
		}

		// Token: 0x020004ED RID: 1261
		private class SGSteamUser : SGPlatformServices.SGPlatformUser_Base
		{
			// Token: 0x06002186 RID: 8582 RVA: 0x000FC14C File Offset: 0x000FA34C
			public void UpdateSaveName()
			{
				this.m_sSaveFileName = string.Format("{0}/gamedata.bin", this.m_nSteamUserID);
			}

			// Token: 0x04002E8A RID: 11914
			public ulong m_nSteamUserID;
		}
	}
}
