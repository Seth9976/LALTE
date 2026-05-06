using System;

// Token: 0x02000042 RID: 66
public static class SteamPlatformServicesExtensions
{
	// Token: 0x0600028E RID: 654 RVA: 0x000137C4 File Offset: 0x000119C4
	public static SGTextHandler.Language GetLanguage(this SGPlatformServices hPlatformServices)
	{
		SGPlatformServices.SGSteamBackend sgsteamBackend = hPlatformServices.GetPlatformBackend() as SGPlatformServices.SGSteamBackend;
		if (sgsteamBackend != null)
		{
			string gameLanguage = sgsteamBackend.GetGameLanguage();
			uint num = <PrivateImplementationDetails>.ComputeStringHash(gameLanguage);
			if (num <= 2471602315U)
			{
				if (num <= 1262725376U)
				{
					if (num != 599131013U)
					{
						if (num == 1262725376U)
						{
							if (gameLanguage == "latam")
							{
								return SGTextHandler.Language.Spanish_Latam;
							}
						}
					}
					else if (gameLanguage == "french")
					{
						return SGTextHandler.Language.French;
					}
				}
				else if (num != 1901528810U)
				{
					if (num == 2471602315U)
					{
						if (gameLanguage == "italian")
						{
							return SGTextHandler.Language.Italian;
						}
					}
				}
				else if (gameLanguage == "japanese")
				{
					return SGTextHandler.Language.Japanese;
				}
			}
			else if (num <= 3210859552U)
			{
				if (num != 2805355685U)
				{
					if (num == 3210859552U)
					{
						if (gameLanguage == "koreana")
						{
							return SGTextHandler.Language.Korean;
						}
					}
				}
				else if (gameLanguage == "schinese")
				{
					return SGTextHandler.Language.Simplified_Chinese;
				}
			}
			else if (num != 3264533134U)
			{
				if (num != 3405445907U)
				{
					if (num == 3719199419U)
					{
						if (gameLanguage == "spanish")
						{
							return SGTextHandler.Language.Spanish;
						}
					}
				}
				else if (gameLanguage == "german")
				{
					return SGTextHandler.Language.German;
				}
			}
			else if (gameLanguage == "tchinese")
			{
				return SGTextHandler.Language.Traditional_Chinese;
			}
		}
		return SGTextHandler.Language.English;
	}

	// Token: 0x0600028F RID: 655 RVA: 0x00013914 File Offset: 0x00011B14
	public static bool IsInBigPictureMode(this SGPlatformServices hPlatformServices)
	{
		SGPlatformServices.SGSteamBackend sgsteamBackend = hPlatformServices.GetPlatformBackend() as SGPlatformServices.SGSteamBackend;
		return sgsteamBackend != null && sgsteamBackend.IsInBigPictureMode();
	}
}
