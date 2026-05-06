using System;

namespace Valve.Steamworks
{
	// Token: 0x02000093 RID: 147
	public enum EAppType
	{
		// Token: 0x04000157 RID: 343
		k_EAppType_Invalid,
		// Token: 0x04000158 RID: 344
		k_EAppType_Game,
		// Token: 0x04000159 RID: 345
		k_EAppType_Application,
		// Token: 0x0400015A RID: 346
		k_EAppType_Tool = 4,
		// Token: 0x0400015B RID: 347
		k_EAppType_Demo = 8,
		// Token: 0x0400015C RID: 348
		k_EAppType_Media_DEPRECATED = 16,
		// Token: 0x0400015D RID: 349
		k_EAppType_DLC = 32,
		// Token: 0x0400015E RID: 350
		k_EAppType_Guide = 64,
		// Token: 0x0400015F RID: 351
		k_EAppType_Driver = 128,
		// Token: 0x04000160 RID: 352
		k_EAppType_Config = 256,
		// Token: 0x04000161 RID: 353
		k_EAppType_Hardware = 512,
		// Token: 0x04000162 RID: 354
		k_EAppType_Franchise = 1024,
		// Token: 0x04000163 RID: 355
		k_EAppType_Video = 2048,
		// Token: 0x04000164 RID: 356
		k_EAppType_Plugin = 4096,
		// Token: 0x04000165 RID: 357
		k_EAppType_Music = 8192,
		// Token: 0x04000166 RID: 358
		k_EAppType_Series = 16384,
		// Token: 0x04000167 RID: 359
		k_EAppType_Comic = 32768,
		// Token: 0x04000168 RID: 360
		k_EAppType_Shortcut = 1073741824,
		// Token: 0x04000169 RID: 361
		k_EAppType_DepotOnly = -2147483648
	}
}
