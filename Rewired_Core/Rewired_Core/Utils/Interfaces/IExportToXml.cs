using System;
using System.Xml;

namespace Rewired.Utils.Interfaces
{
	// Token: 0x020004EA RID: 1258
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal interface IExportToXml
	{
		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x060033CF RID: 13263
		bool writesOwnElementTag { get; }

		// Token: 0x060033D0 RID: 13264
		void WriteXml(XmlWriter writer);
	}
}
