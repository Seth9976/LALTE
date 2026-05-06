using System;
using Rewired.Utils.Classes.Data;

namespace Rewired.Utils
{
	// Token: 0x02000476 RID: 1142
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal static class Factory
	{
		// Token: 0x06002E75 RID: 11893 RVA: 0x00031AAC File Offset: 0x0002FCAC
		public static object CreateInstance(Type type, object[] args = null)
		{
			if (type == null)
			{
				return null;
			}
			if (type == typeof(SerializedObject))
			{
				return new SerializedObject(null, SerializedObject.ObjectType.List, (args != null && args.Length != 0) ? ((int)args[0]) : 0);
			}
			return Activator.CreateInstance(type);
		}
	}
}
