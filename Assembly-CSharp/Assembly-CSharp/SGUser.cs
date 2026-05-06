using System;

// Token: 0x02000041 RID: 65
public class SGUser
{
	// Token: 0x06000282 RID: 642 RVA: 0x00013701 File Offset: 0x00011901
	protected SGUser()
	{
	}

	// Token: 0x06000283 RID: 643 RVA: 0x00013714 File Offset: 0x00011914
	public string GetName()
	{
		return this.m_sName;
	}

	// Token: 0x06000284 RID: 644 RVA: 0x0001371C File Offset: 0x0001191C
	public string GetSaveFileName()
	{
		return this.m_sSaveFileName;
	}

	// Token: 0x06000285 RID: 645 RVA: 0x00013724 File Offset: 0x00011924
	public int GetAchievementFlags()
	{
		return this.m_achievements.Get();
	}

	// Token: 0x06000286 RID: 646 RVA: 0x00013731 File Offset: 0x00011931
	public int GetUniqueID()
	{
		return this.m_nUniqueID;
	}

	// Token: 0x06000287 RID: 647 RVA: 0x00013739 File Offset: 0x00011939
	public bool HasAchievement(int nIndex)
	{
		return this.m_achievements[nIndex];
	}

	// Token: 0x06000288 RID: 648 RVA: 0x00013747 File Offset: 0x00011947
	public bool IsSignedIn()
	{
		return (this.m_nUserFlags & 4) != 0;
	}

	// Token: 0x06000289 RID: 649 RVA: 0x00013754 File Offset: 0x00011954
	public bool IsSystemUser()
	{
		return (this.m_nUserFlags & 8) != 0;
	}

	// Token: 0x0600028A RID: 650 RVA: 0x00013761 File Offset: 0x00011961
	public bool HasSynchronizedAchievements()
	{
		return (this.m_nUserFlags & 1) != 0;
	}

	// Token: 0x0600028B RID: 651 RVA: 0x0001376E File Offset: 0x0001196E
	public void ClearFlags()
	{
		this.m_nUserFlags = 0;
		this.m_achievements.SetBits(0);
	}

	// Token: 0x0600028C RID: 652 RVA: 0x00013783 File Offset: 0x00011983
	public virtual void OnUserSignedOut()
	{
		this.m_nUserFlags &= 2;
		this.m_achievements.SetBits(0);
		this.m_sName = string.Empty;
		this.m_sSaveFileName = SGGameProfile.DEFAULT_SAVE_GAME_NAME;
	}

	// Token: 0x0600028D RID: 653 RVA: 0x000137B5 File Offset: 0x000119B5
	public virtual void OnUserRemoved()
	{
		this.OnUserSignedOut();
		this.ClearFlags();
	}

	// Token: 0x040004EB RID: 1259
	protected string m_sName;

	// Token: 0x040004EC RID: 1260
	protected string m_sSaveFileName = SGGameProfile.DEFAULT_SAVE_GAME_NAME;

	// Token: 0x040004ED RID: 1261
	protected int m_nUserFlags;

	// Token: 0x040004EE RID: 1262
	protected int m_nUniqueID;

	// Token: 0x040004EF RID: 1263
	protected SGBitSet32 m_achievements;

	// Token: 0x02000228 RID: 552
	public struct Handle
	{
		// Token: 0x06001B1B RID: 6939 RVA: 0x000E0CEA File Offset: 0x000DEEEA
		public Handle(SGUser hUser)
		{
			this.m_hUser = hUser;
			this.m_nUserUniqueID = hUser.GetUniqueID();
		}

		// Token: 0x06001B1C RID: 6940 RVA: 0x000E0CFF File Offset: 0x000DEEFF
		public void SetUser(SGUser hUser)
		{
			this.m_hUser = hUser;
			this.m_nUserUniqueID = hUser.GetUniqueID();
		}

		// Token: 0x06001B1D RID: 6941 RVA: 0x000E0D14 File Offset: 0x000DEF14
		public bool IsValid()
		{
			return this.m_hUser != null && this.m_nUserUniqueID == this.m_hUser.GetUniqueID();
		}

		// Token: 0x040020A2 RID: 8354
		public SGUser m_hUser;

		// Token: 0x040020A3 RID: 8355
		private int m_nUserUniqueID;
	}

	// Token: 0x02000229 RID: 553
	public class Flags
	{
		// Token: 0x040020A4 RID: 8356
		public const int FLAGS_USER_ACHIEVEMENTS_FETCHED = 1;

		// Token: 0x040020A5 RID: 8357
		public const int FLAGS_USER_INITIALIZED = 2;

		// Token: 0x040020A6 RID: 8358
		public const int FLAGS_USER_SIGNED_IN = 4;

		// Token: 0x040020A7 RID: 8359
		public const int FLAGS_USER_IS_SYSTEM_USER = 8;
	}
}
