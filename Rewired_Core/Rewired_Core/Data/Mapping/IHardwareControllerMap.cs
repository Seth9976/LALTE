using System;

namespace Rewired.Data.Mapping
{
	// Token: 0x020003A5 RID: 933
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
	public interface IHardwareControllerMap
	{
		// Token: 0x06002515 RID: 9493
		string[] GetElementIdentifierNames();

		// Token: 0x06002516 RID: 9494
		int[] GetElementIdentifierIds();

		// Token: 0x06002517 RID: 9495
		bool ContainsElementIdentifier(int id);

		// Token: 0x06002518 RID: 9496
		int GetMappableElementIdentifierInfo(out string[] names, out int[] ids);
	}
}
