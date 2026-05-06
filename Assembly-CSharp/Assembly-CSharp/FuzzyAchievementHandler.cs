using System;
using UnityEngine;

// Token: 0x0200007B RID: 123
public class FuzzyAchievementHandler : MonoBehaviour
{
	// Token: 0x06000530 RID: 1328 RVA: 0x00020CE1 File Offset: 0x0001EEE1
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void SetAchievementIDCallback()
	{
		SGPlatformServices.SGAchievementHandler.MapAchievementsCallback = new SGPlatformServices.SGAchievementHandler.MapAchievementsCallbackHandler(FuzzyAchievementHandler.MapAchievementIDs);
	}

	// Token: 0x06000531 RID: 1329 RVA: 0x00020CF4 File Offset: 0x0001EEF4
	private static void MapAchievementIDs(SGPlatformServices.SGAchievementHandler hAchievementHandler)
	{
		int num = 0;
		hAchievementHandler.SetAchievementTag(num++, "ACH_TRUE_AMERICAN");
		hAchievementHandler.SetAchievementTag(num++, "ACH_EUTERPE_OF_THE_YEAR");
		hAchievementHandler.SetAchievementTag(num++, "ACH_KNOWLEDGEABLE_OF_THE_YEAR");
		hAchievementHandler.SetAchievementTag(num++, "ACH_TAIL_WAGGING");
		hAchievementHandler.SetAchievementTag(num++, "ACH_SC_BOLT_GENIUS");
		hAchievementHandler.SetAchievementTag(num++, "ACH_SUPER_GAMER_OF_THE_MONTH");
		hAchievementHandler.SetAchievementTag(num++, "ACH_SIMOGO_CONSUMER_OF_THE_YEAR");
		hAchievementHandler.SetAchievementTag(num++, "ACH_STRIGIFORMES_AWARD");
		hAchievementHandler.SetAchievementTag(num++, "ACH_CUTTER_OF_THE_WEEK");
		hAchievementHandler.SetAchievementTag(num++, "ACH_THESEUS_AWARD");
		hAchievementHandler.SetAchievementTag(num++, "ACH_ILONA_AND_MILTON_GRAND_PRIZE");
		hAchievementHandler.SetAchievementTag(num++, "ACH_COATRACK_CONNEUSSEUR_OF_THE_YEAR");
		hAchievementHandler.SetAchievementTag(num++, "ACH_HERTZMULLERS_COMPUTING_PRIZE");
		hAchievementHandler.SetAchievementTag(num++, "ACH_BLACK_ARTS_COFFE_CLUB");
		hAchievementHandler.SetAchievementTag(num++, "ACH_ENTOMOLOGIST_OF_THE_YEAR");
		hAchievementHandler.SetAchievementTag(num++, "ACH_TROPAEUM_EX_FRATERNITATE_OCULI");
		hAchievementHandler.SetAchievementTag(num++, "ACH_AUGENWALDBURG_RACE_WINNER");
		hAchievementHandler.SetAchievementTag(num++, "ACH_JW_ARKITEKTONTOR_EMPLOYEE_OF_THE_MONTH");
		hAchievementHandler.SetAchievementTag(num++, "ACH_CALL_ALL_ROOMS");
		hAchievementHandler.SetAchievementTag(num++, "ACH_TOTTLE_AHLA_SANNINGEN");
	}

	// Token: 0x06000532 RID: 1330 RVA: 0x00020E44 File Offset: 0x0001F044
	private void Awake()
	{
		this.m_hPlatformServices = SGPlatformServices.Instance;
		this.m_hPlatformServices.Init();
		this.m_hAchievementHandler = SGPlatformServices.AchievementHandler;
		int i = 0;
		int num = this.achievements.Length;
		while (i < num)
		{
			FuzzyAchievementHandler.AchievementConfig achievementConfig = this.achievements[i];
			if (!string.IsNullOrEmpty(achievementConfig.achievementTag))
			{
				achievementConfig.m_nAchievementID = this.m_hAchievementHandler.GetAchievementID(achievementConfig.achievementTag);
			}
			i++;
		}
		if (!string.IsNullOrEmpty(this.musicAchievementTag))
		{
			this.m_nMusicAchievementID = this.m_hAchievementHandler.GetAchievementID(this.musicAchievementTag);
		}
		if (!string.IsNullOrEmpty(this.dollarAchievementTag))
		{
			this.m_nDollarAchievementID = this.m_hAchievementHandler.GetAchievementID(this.dollarAchievementTag);
		}
		if (!string.IsNullOrEmpty(this.speedRunAchievementTag))
		{
			this.m_nSpeedRunAchievementID = this.m_hAchievementHandler.GetAchievementID(this.speedRunAchievementTag);
		}
		if (!string.IsNullOrEmpty(this.progressionCompleteTag))
		{
			this.m_nProgressionCompleteAchievementID = this.m_hAchievementHandler.GetAchievementID(this.progressionCompleteTag);
		}
		this.InitAchievementID(ref this.iloMiloAchievement);
		this.InitAchievementID(ref this.split2Achievement);
		this.InitAchievementID(ref this.mazeAchievement);
	}

	// Token: 0x06000533 RID: 1331 RVA: 0x00020F68 File Offset: 0x0001F168
	private void InitAchievementID(ref FuzzyAchievementHandler.MiniGameAchievement miniGameAchievement)
	{
		if (!string.IsNullOrEmpty(miniGameAchievement.achievementTag))
		{
			miniGameAchievement.m_nAchievementID = this.m_hAchievementHandler.GetAchievementID(miniGameAchievement.achievementTag);
		}
	}

	// Token: 0x06000534 RID: 1332 RVA: 0x00020F8E File Offset: 0x0001F18E
	private void OnEnable()
	{
		FuzzyAchievementHandler.l_hInstance = this;
	}

	// Token: 0x06000535 RID: 1333 RVA: 0x00020F96 File Offset: 0x0001F196
	private void OnDisable()
	{
		FuzzyAchievementHandler.l_hInstance = null;
	}

	// Token: 0x06000536 RID: 1334 RVA: 0x00020F9E File Offset: 0x0001F19E
	public static void OnReset()
	{
		if (FuzzyAchievementHandler.l_hInstance != null)
		{
			FuzzyAchievementHandler.l_hInstance.iloMiloAchievement.m_nReportedScore = 0;
			FuzzyAchievementHandler.l_hInstance.split2Achievement.m_nReportedScore = 0;
			FuzzyAchievementHandler.l_hInstance.mazeAchievement.m_nReportedScore = 0;
		}
	}

	// Token: 0x06000537 RID: 1335 RVA: 0x00020FDD File Offset: 0x0001F1DD
	public static void CheckAchievementState()
	{
		if (FuzzyAchievementHandler.l_hInstance != null)
		{
			FuzzyAchievementHandler.l_hInstance.CheckAchievementState_Internal();
		}
	}

	// Token: 0x06000538 RID: 1336 RVA: 0x00020FF8 File Offset: 0x0001F1F8
	private void CheckAchievementState_Internal()
	{
		SGGameProfile gameProfile = SGFW.GameProfile;
		InteractHandler instance = InteractHandler.Instance;
		bool flag = true;
		int i = 0;
		int num = this.achievements.Length;
		while (i < num)
		{
			FuzzyAchievementHandler.AchievementConfig achievementConfig = this.achievements[i];
			int nAchievementID = achievementConfig.m_nAchievementID;
			if (nAchievementID != -1 && !gameProfile.IsAchievementCompleted(nAchievementID))
			{
				if (achievementConfig.CheckState(instance))
				{
					gameProfile.SetAchievement(nAchievementID, true);
				}
				else
				{
					flag = false;
				}
			}
			i++;
		}
		if (this.m_nMusicAchievementID != -1 && !gameProfile.IsAchievementCompleted(this.m_nMusicAchievementID))
		{
			if (MusicHandler.Instance.HasAllPhonographsBeenPlayed())
			{
				gameProfile.SetAchievement(this.m_nMusicAchievementID, true);
			}
			else
			{
				flag = false;
			}
		}
		if (this.m_nDollarAchievementID != -1 && !gameProfile.IsAchievementCompleted(this.m_nDollarAchievementID))
		{
			if (instance.GetTotalDollarsFound() == 100)
			{
				gameProfile.SetAchievement(this.m_nDollarAchievementID, true);
			}
			else
			{
				flag = false;
			}
		}
		if (this.m_nSpeedRunAchievementID != -1 && !gameProfile.IsAchievementCompleted(this.m_nSpeedRunAchievementID))
		{
			flag = false;
		}
		if (this.m_nProgressionCompleteAchievementID != -1 && !gameProfile.IsAchievementCompleted(this.m_nProgressionCompleteAchievementID))
		{
			ProgressHandler instance2 = ProgressHandler.Instance;
			if (instance2.IsRecalculatePending())
			{
				instance2.RecalculateProgress(true);
			}
			if (instance2.GetProgressInterpolator() == 1f)
			{
				gameProfile.SetAchievement(this.m_nProgressionCompleteAchievementID, true);
			}
			else
			{
				flag = false;
			}
		}
		this.CheckAchievementCompletion(gameProfile, ref this.iloMiloAchievement, ref flag);
		this.CheckAchievementCompletion(gameProfile, ref this.split2Achievement, ref flag);
		this.CheckAchievementCompletion(gameProfile, ref this.mazeAchievement, ref flag);
	}

	// Token: 0x06000539 RID: 1337 RVA: 0x0002115D File Offset: 0x0001F35D
	private void CheckAchievementCompletion(SGGameProfile hGameProfile, ref FuzzyAchievementHandler.MiniGameAchievement miniGame, ref bool bAllComplete)
	{
		if (miniGame.m_nAchievementID != -1 && !hGameProfile.IsAchievementCompleted(miniGame.m_nAchievementID))
		{
			if (miniGame.m_nReportedScore >= miniGame.scoreValue)
			{
				hGameProfile.SetAchievement(miniGame.m_nAchievementID, true);
				return;
			}
			bAllComplete = false;
		}
	}

	// Token: 0x0600053A RID: 1338 RVA: 0x00021198 File Offset: 0x0001F398
	public static void OnGameComplete(float fTime)
	{
		if (FuzzyAchievementHandler.l_hInstance != null && fTime < (float)(3600 * FuzzyAchievementHandler.l_hInstance.speedRunAchievementHours))
		{
			if (FuzzyAchievementHandler.l_hInstance.speedRunRoomRequirement != null && !FuzzyAchievementHandler.l_hInstance.speedRunRoomRequirement.HasVisitedRoom())
			{
				return;
			}
			if (FuzzyAchievementHandler.l_hInstance.m_nSpeedRunAchievementID != -1)
			{
				SGFW.GameProfile.SetAchievement(FuzzyAchievementHandler.l_hInstance.m_nSpeedRunAchievementID, true);
				FuzzyAchievementHandler.l_hInstance.CheckAchievementState_Internal();
			}
		}
	}

	// Token: 0x0600053B RID: 1339 RVA: 0x00021216 File Offset: 0x0001F416
	public static void ReportIlomiloScore(int nScore, bool bCheckAchievements)
	{
		if (FuzzyAchievementHandler.l_hInstance != null)
		{
			FuzzyAchievementHandler.l_hInstance.UpdateMiniGameScore(ref FuzzyAchievementHandler.l_hInstance.iloMiloAchievement, nScore, bCheckAchievements);
		}
	}

	// Token: 0x0600053C RID: 1340 RVA: 0x0002123B File Offset: 0x0001F43B
	public static void ReportSplit2Score(int nScore, bool bCheckAchievements)
	{
		if (FuzzyAchievementHandler.l_hInstance != null)
		{
			FuzzyAchievementHandler.l_hInstance.UpdateMiniGameScore(ref FuzzyAchievementHandler.l_hInstance.split2Achievement, nScore, bCheckAchievements);
		}
	}

	// Token: 0x0600053D RID: 1341 RVA: 0x00021260 File Offset: 0x0001F460
	public static void ReportMazeScore(int nScore, bool bCheckAchievements)
	{
		if (FuzzyAchievementHandler.l_hInstance != null)
		{
			FuzzyAchievementHandler.l_hInstance.UpdateMiniGameScore(ref FuzzyAchievementHandler.l_hInstance.mazeAchievement, nScore, bCheckAchievements);
		}
	}

	// Token: 0x0600053E RID: 1342 RVA: 0x00021288 File Offset: 0x0001F488
	private void UpdateMiniGameScore(ref FuzzyAchievementHandler.MiniGameAchievement miniGameAchievement, int nScore, bool bCheckAchievements)
	{
		miniGameAchievement.m_nReportedScore = Mathf.Max(miniGameAchievement.m_nReportedScore, nScore);
		if (bCheckAchievements && miniGameAchievement.m_nAchievementID != -1 && miniGameAchievement.m_nReportedScore >= miniGameAchievement.scoreValue && !SGFW.GameProfile.IsAchievementCompleted(miniGameAchievement.m_nAchievementID))
		{
			this.CheckAchievementState_Internal();
		}
	}

	// Token: 0x040006AE RID: 1710
	private static FuzzyAchievementHandler l_hInstance;

	// Token: 0x040006AF RID: 1711
	private SGPlatformServices m_hPlatformServices;

	// Token: 0x040006B0 RID: 1712
	private SGPlatformServices.SGAchievementHandler m_hAchievementHandler;

	// Token: 0x040006B1 RID: 1713
	public FuzzyAchievementHandler.AchievementConfig[] achievements = new FuzzyAchievementHandler.AchievementConfig[0];

	// Token: 0x040006B2 RID: 1714
	public FuzzyAchievementHandler.MiniGameAchievement iloMiloAchievement;

	// Token: 0x040006B3 RID: 1715
	public FuzzyAchievementHandler.MiniGameAchievement split2Achievement;

	// Token: 0x040006B4 RID: 1716
	public FuzzyAchievementHandler.MiniGameAchievement mazeAchievement;

	// Token: 0x040006B5 RID: 1717
	[SGReadOnly]
	public string musicAchievementTag;

	// Token: 0x040006B6 RID: 1718
	private int m_nMusicAchievementID = -1;

	// Token: 0x040006B7 RID: 1719
	[SGReadOnly]
	public string dollarAchievementTag;

	// Token: 0x040006B8 RID: 1720
	private int m_nDollarAchievementID = -1;

	// Token: 0x040006B9 RID: 1721
	[SGReadOnly]
	public string speedRunAchievementTag;

	// Token: 0x040006BA RID: 1722
	public int speedRunAchievementHours = 10;

	// Token: 0x040006BB RID: 1723
	public RoomParent speedRunRoomRequirement;

	// Token: 0x040006BC RID: 1724
	private int m_nSpeedRunAchievementID = -1;

	// Token: 0x040006BD RID: 1725
	[SGReadOnly]
	public string progressionCompleteTag;

	// Token: 0x040006BE RID: 1726
	private int m_nProgressionCompleteAchievementID = -1;

	// Token: 0x040006BF RID: 1727
	[SGReadOnly]
	public string completeAllAchievementTag;

	// Token: 0x040006C0 RID: 1728
	private int m_nCompleteAllAchievementID = -1;

	// Token: 0x0200026B RID: 619
	[Serializable]
	public class AchievementConfig
	{
		// Token: 0x06001BF4 RID: 7156 RVA: 0x000E4F1C File Offset: 0x000E311C
		public bool CheckState(InteractHandler hInteractHandler)
		{
			if (string.IsNullOrEmpty(this.achievementTag) || this.m_nAchievementID == -1)
			{
				return false;
			}
			bool flag = false;
			int i = 0;
			int num = this.interactConditions.Length;
			while (i < num)
			{
				FuzzyAchievementHandler.AchievementConfig.InteractCondition interactCondition = this.interactConditions[i];
				if (interactCondition.interact == null)
				{
					return false;
				}
				if (interactCondition.interact.GetTotalShownCount() < interactCondition.showCount)
				{
					return false;
				}
				flag = true;
				i++;
			}
			int j = 0;
			int num2 = this.flagsSetConditions.Length;
			while (j < num2)
			{
				if (!hInteractHandler.HasFlag(this.flagsSetConditions[j]))
				{
					return false;
				}
				flag = true;
				j++;
			}
			int k = 0;
			int num3 = this.inventoryItems.Length;
			while (k < num3)
			{
				InventoryItem inventoryItem = this.inventoryItems[k];
				if (inventoryItem == null)
				{
					return false;
				}
				if (!hInteractHandler.HasItem(inventoryItem))
				{
					return false;
				}
				flag = true;
				k++;
			}
			return flag;
		}

		// Token: 0x040021E4 RID: 8676
		[SGReadOnly]
		public string achievementTag;

		// Token: 0x040021E5 RID: 8677
		public FuzzyAchievementHandler.AchievementConfig.InteractCondition[] interactConditions = new FuzzyAchievementHandler.AchievementConfig.InteractCondition[0];

		// Token: 0x040021E6 RID: 8678
		public string[] flagsSetConditions = new string[0];

		// Token: 0x040021E7 RID: 8679
		public InventoryItem[] inventoryItems = new InventoryItem[0];

		// Token: 0x040021E8 RID: 8680
		[NonSerialized]
		public int m_nAchievementID = -1;

		// Token: 0x020004F7 RID: 1271
		[Serializable]
		public class InteractCondition
		{
			// Token: 0x04002EB9 RID: 11961
			public Interact interact;

			// Token: 0x04002EBA RID: 11962
			public int showCount = 1;
		}
	}

	// Token: 0x0200026C RID: 620
	[Serializable]
	public struct MiniGameAchievement
	{
		// Token: 0x040021E9 RID: 8681
		[SGReadOnly]
		public string achievementTag;

		// Token: 0x040021EA RID: 8682
		public int scoreValue;

		// Token: 0x040021EB RID: 8683
		[NonSerialized]
		public int m_nAchievementID;

		// Token: 0x040021EC RID: 8684
		[NonSerialized]
		public int m_nReportedScore;
	}
}
