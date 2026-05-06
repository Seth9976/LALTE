using System;
using Rewired.Platforms;
using UnityEngine;

namespace Rewired.Data
{
	// Token: 0x0200025F RID: 607
	public class EditorPlatformData : ScriptableObject
	{
		// Token: 0x06001AD5 RID: 6869 RVA: 0x00023F7C File Offset: 0x0002217C
		public TextAsset[] GetLibraries(Rewired.Platforms.Platform platform, WebplayerPlatform webplayerPlatform, EditorPlatform editorPlatform)
		{
			return this.GetPlatform(platform, webplayerPlatform, editorPlatform).libraries;
		}

		// Token: 0x06001AD6 RID: 6870 RVA: 0x0008095C File Offset: 0x0007EB5C
		public EditorPlatformData.Platform GetPlatform(Rewired.Platforms.Platform platform, WebplayerPlatform webplayerPlatform, EditorPlatform editorPlatform)
		{
			if (webplayerPlatform != WebplayerPlatform.None)
			{
				return this.webplayer;
			}
			switch (platform)
			{
			case Rewired.Platforms.Platform.Windows:
				return this.windowsStandalone;
			case Rewired.Platforms.Platform.WindowsAppStore:
				return this.windowsStore;
			case Rewired.Platforms.Platform.OSX:
				return this.osxStandalone;
			case Rewired.Platforms.Platform.Linux:
				return this.linuxStandalone;
			}
			return this.fallback;
		}

		// Token: 0x04001152 RID: 4434
		[CustomObfuscation(rename = false)]
		public EditorPlatformData.Platform windowsStandalone;

		// Token: 0x04001153 RID: 4435
		[CustomObfuscation(rename = false)]
		public EditorPlatformData.Platform windowsStore;

		// Token: 0x04001154 RID: 4436
		[CustomObfuscation(rename = false)]
		public EditorPlatformData.Platform osxStandalone;

		// Token: 0x04001155 RID: 4437
		[CustomObfuscation(rename = false)]
		public EditorPlatformData.Platform linuxStandalone;

		// Token: 0x04001156 RID: 4438
		[CustomObfuscation(rename = false)]
		public EditorPlatformData.Platform webplayer;

		// Token: 0x04001157 RID: 4439
		[CustomObfuscation(rename = false)]
		public EditorPlatformData.Platform fallback;

		// Token: 0x02000260 RID: 608
		[Serializable]
		public class Platform
		{
			// Token: 0x04001158 RID: 4440
			public TextAsset[] libraries;
		}
	}
}
