using System;

// Token: 0x020000E7 RID: 231
public class Cutscene
{
	// Token: 0x06000B3D RID: 2877 RVA: 0x00050874 File Offset: 0x0004EA74
	public static float FrameToTime(int nFrame)
	{
		return (float)nFrame * 0.016666668f;
	}

	// Token: 0x06000B3E RID: 2878 RVA: 0x00050880 File Offset: 0x0004EA80
	public static bool PatchCutsceneVersion(CutsceneAsset hAsset)
	{
		if (hAsset.m_nCutsceneDataVersion == 3)
		{
			return false;
		}
		foreach (CutsceneClip cutsceneClip in hAsset.clips)
		{
			cutsceneClip.PatchVersion(hAsset.m_nCutsceneDataVersion);
		}
		if (hAsset.m_nCutsceneDataVersion < 3 && hAsset.m_nCutsceneDataVersion < 2)
		{
			int i = 0;
			int count = hAsset.objects.Count;
			while (i < count)
			{
				hAsset.objects[i].identifierName = hAsset.objects[i].name;
				i++;
			}
			int j = 0;
			int count2 = hAsset.paths.Count;
			while (j < count2)
			{
				hAsset.paths[j].identifierName = hAsset.paths[j].name;
				j++;
			}
			int k = 0;
			int count3 = hAsset.cameras.Count;
			while (k < count3)
			{
				hAsset.cameras[k].identifierName = hAsset.cameras[k].name;
				k++;
			}
		}
		hAsset.m_nCutsceneDataVersion = 3;
		return true;
	}

	// Token: 0x04000C3E RID: 3134
	public const float CutsceneFPS = 60f;

	// Token: 0x04000C3F RID: 3135
	public const float CutscenePerFrameMS = 0.016666668f;

	// Token: 0x04000C40 RID: 3136
	public const int CURRENT_CUTSCENE_VERSION = 3;

	// Token: 0x02000304 RID: 772
	public enum TransformTargetType
	{
		// Token: 0x04002501 RID: 9473
		Object,
		// Token: 0x04002502 RID: 9474
		Camera
	}

	// Token: 0x02000305 RID: 773
	public enum Character
	{
		// Token: 0x04002504 RID: 9476
		None,
		// Token: 0x04002505 RID: 9477
		Lorelei,
		// Token: 0x04002506 RID: 9478
		Renzo,
		// Token: 0x04002507 RID: 9479
		Lorenzo = 4,
		// Token: 0x04002508 RID: 9480
		Renate = 8,
		// Token: 0x04002509 RID: 9481
		Rudi = 16,
		// Token: 0x0400250A RID: 9482
		LoreleiOld = 32,
		// Token: 0x0400250B RID: 9483
		OwlGirl = 64
	}

	// Token: 0x02000306 RID: 774
	public static class CutsceneVersionChange
	{
		// Token: 0x0400250C RID: 9484
		public const int AddedPrivateNames = 2;

		// Token: 0x0400250D RID: 9485
		public const int ResetAnimationIntParam = 3;
	}
}
