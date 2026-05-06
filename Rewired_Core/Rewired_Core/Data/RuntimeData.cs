using System;
using System.Collections.Generic;
using Rewired.Platforms;
using UnityEngine;

namespace Rewired.Data
{
	// Token: 0x0200025E RID: 606
	public class RuntimeData : ScriptableObject
	{
		// Token: 0x06001AD3 RID: 6867 RVA: 0x00023F5D File Offset: 0x0002215D
		public void SetPlatform(Platform platform, WebplayerPlatform webplayerPlatform, EditorPlatform editorPlatform, List<TextAsset> libraries)
		{
			this.libraries = libraries;
			this.platform = platform;
			this.webplayerPlatform = webplayerPlatform;
			this.editorPlatform = editorPlatform;
		}

		// Token: 0x0400114E RID: 4430
		[CustomObfuscation(rename = false)]
		public Platform platform;

		// Token: 0x0400114F RID: 4431
		[CustomObfuscation(rename = false)]
		public WebplayerPlatform webplayerPlatform;

		// Token: 0x04001150 RID: 4432
		[CustomObfuscation(rename = false)]
		public EditorPlatform editorPlatform;

		// Token: 0x04001151 RID: 4433
		[CustomObfuscation(rename = false)]
		public List<TextAsset> libraries;
	}
}
