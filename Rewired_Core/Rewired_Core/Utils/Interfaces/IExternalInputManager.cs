using System;
using Rewired.Platforms;

namespace Rewired.Utils.Interfaces
{
	// Token: 0x020004E6 RID: 1254
	public interface IExternalInputManager
	{
		// Token: 0x060033C4 RID: 13252
		object Initialize(Platform platform, object configVars);

		// Token: 0x060033C5 RID: 13253
		void Deinitialize();
	}
}
