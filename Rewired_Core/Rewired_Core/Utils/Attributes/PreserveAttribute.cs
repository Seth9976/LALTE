using System;

namespace Rewired.Utils.Attributes
{
	// Token: 0x020004F4 RID: 1268
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	[AttributeUsage(32767, AllowMultiple = true, Inherited = true)]
	public class PreserveAttribute : Attribute
	{
	}
}
