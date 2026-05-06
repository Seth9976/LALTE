using System;
using System.Text;

namespace Rewired.Utils.Interfaces
{
	// Token: 0x020004EB RID: 1259
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal interface IExportToJson
	{
		// Token: 0x060033D1 RID: 13265
		void WriteJson(StringBuilder stringBuilder, Action<StringBuilder, object> appendValueDelegate);
	}
}
