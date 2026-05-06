using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200002C RID: 44
public class ScreenCaptureCfg : ScriptableObject
{
	// Token: 0x040003EE RID: 1006
	public string outputFolderPath = "C:\\ScreenCaptures\\";

	// Token: 0x040003EF RID: 1007
	public string capturePrefix = "LATLE_Screenshot_";

	// Token: 0x040003F0 RID: 1008
	public bool captureAllLanguages;

	// Token: 0x040003F1 RID: 1009
	public bool captureNoUI;

	// Token: 0x040003F2 RID: 1010
	public List<ScreenCaptureCfg.CAPTUREDESC> captureDescs = new List<ScreenCaptureCfg.CAPTUREDESC>();

	// Token: 0x02000201 RID: 513
	public enum CaptureSteps
	{
		// Token: 0x04001FF6 RID: 8182
		SetResolution,
		// Token: 0x04001FF7 RID: 8183
		NoUI,
		// Token: 0x04001FF8 RID: 8184
		Regular,
		// Token: 0x04001FF9 RID: 8185
		Count
	}

	// Token: 0x02000202 RID: 514
	[Serializable]
	public class CAPTUREDESC
	{
		// Token: 0x04001FFA RID: 8186
		public int captureWidth = 1920;

		// Token: 0x04001FFB RID: 8187
		public int captureHeight = 1080;

		// Token: 0x04001FFC RID: 8188
		public string fileSuffix = string.Empty;
	}
}
