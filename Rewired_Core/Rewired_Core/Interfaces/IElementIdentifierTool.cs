using System;
using Rewired.Internal;

namespace Rewired.Interfaces
{
	// Token: 0x0200020C RID: 524
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IElementIdentifierTool
	{
		// Token: 0x06001917 RID: 6423
		void Initialize(GUIText guiText);

		// Token: 0x06001918 RID: 6424
		void Start();

		// Token: 0x06001919 RID: 6425
		void Update();

		// Token: 0x0600191A RID: 6426
		void OnDestroy();
	}
}
