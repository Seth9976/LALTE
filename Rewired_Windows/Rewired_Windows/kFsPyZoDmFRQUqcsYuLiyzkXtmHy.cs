using System;

// Token: 0x0200012D RID: 301
internal struct kFsPyZoDmFRQUqcsYuLiyzkXtmHy
{
	// Token: 0x06000ABF RID: 2751 RVA: 0x0002C5B4 File Offset: 0x0002A7B4
	public static kFsPyZoDmFRQUqcsYuLiyzkXtmHy WDWsetRZMcFRxQFCVfffbjVukjXtA(byte[] A_0, int A_1)
	{
		kFsPyZoDmFRQUqcsYuLiyzkXtmHy kFsPyZoDmFRQUqcsYuLiyzkXtmHy = default(kFsPyZoDmFRQUqcsYuLiyzkXtmHy);
		if (kFsPyZoDmFRQUqcsYuLiyzkXtmHy.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			kFsPyZoDmFRQUqcsYuLiyzkXtmHy.nnaIKrpCIKATwFGfZNnEfHKTXmwz = BitConverter.ToInt64(A_0, A_1);
		}
		else
		{
			kFsPyZoDmFRQUqcsYuLiyzkXtmHy.aCOAxooNQDJXpPAbJKTTaoYIShUL = BitConverter.ToInt32(A_0, A_1);
		}
		return kFsPyZoDmFRQUqcsYuLiyzkXtmHy;
	}

	// Token: 0x06000AC0 RID: 2752 RVA: 0x00008D9A File Offset: 0x00006F9A
	public static int WfGEyvRiPjxUePHmWkSVlGagAHSW(kFsPyZoDmFRQUqcsYuLiyzkXtmHy A_0)
	{
		if (kFsPyZoDmFRQUqcsYuLiyzkXtmHy.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			return (int)A_0.nnaIKrpCIKATwFGfZNnEfHKTXmwz;
		}
		return A_0.aCOAxooNQDJXpPAbJKTTaoYIShUL;
	}

	// Token: 0x06000AC1 RID: 2753 RVA: 0x00008DB1 File Offset: 0x00006FB1
	public static long WfGEyvRiPjxUePHmWkSVlGagAHSW(kFsPyZoDmFRQUqcsYuLiyzkXtmHy A_0)
	{
		if (kFsPyZoDmFRQUqcsYuLiyzkXtmHy.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			return A_0.nnaIKrpCIKATwFGfZNnEfHKTXmwz;
		}
		return (long)A_0.aCOAxooNQDJXpPAbJKTTaoYIShUL;
	}

	// Token: 0x06000AC2 RID: 2754 RVA: 0x00008DC8 File Offset: 0x00006FC8
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		if (kFsPyZoDmFRQUqcsYuLiyzkXtmHy.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			return this.nnaIKrpCIKATwFGfZNnEfHKTXmwz.ToString();
		}
		return this.aCOAxooNQDJXpPAbJKTTaoYIShUL.ToString();
	}

	// Token: 0x0400093B RID: 2363
	private int aCOAxooNQDJXpPAbJKTTaoYIShUL;

	// Token: 0x0400093C RID: 2364
	private long nnaIKrpCIKATwFGfZNnEfHKTXmwz;

	// Token: 0x0400093D RID: 2365
	private static readonly bool McldJEKbjTghhIxtqFHsXTqEFAZfb = IntPtr.Size == 8;

	// Token: 0x0400093E RID: 2366
	public static readonly int obMmHiIkNKZgcBKYqCrkfyVvPSwbA = (kFsPyZoDmFRQUqcsYuLiyzkXtmHy.McldJEKbjTghhIxtqFHsXTqEFAZfb ? 8 : 4);
}
