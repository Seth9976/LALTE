using System;
using UnityEngine;

namespace Rewired.Data
{
	// Token: 0x0200025D RID: 605
	public class EditorSettings : ScriptableObject
	{
		// Token: 0x04001149 RID: 4425
		[CustomObfuscation(rename = false)]
		public int programVersion1;

		// Token: 0x0400114A RID: 4426
		[CustomObfuscation(rename = false)]
		public int programVersion2;

		// Token: 0x0400114B RID: 4427
		[CustomObfuscation(rename = false)]
		public int programVersion3;

		// Token: 0x0400114C RID: 4428
		[CustomObfuscation(rename = false)]
		public int programVersion4;

		// Token: 0x0400114D RID: 4429
		[CustomObfuscation(rename = false)]
		public int dataVersion;
	}
}
