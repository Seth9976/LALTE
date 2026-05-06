using System;
using UnityEngine;

namespace Rewired.Utils
{
	// Token: 0x02000448 RID: 1096
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal static class ExtensionMethods
	{
		// Token: 0x06002B59 RID: 11097 RVA: 0x0002F968 File Offset: 0x0002DB68
		public static bool IsNullOrDestroyed(this object @object)
		{
			return @object == null || (@object is Object && (Object)@object == null);
		}
	}
}
