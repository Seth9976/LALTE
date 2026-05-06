using System;
using Rewired.Utils.Interfaces;

namespace Rewired.ComponentControls
{
	// Token: 0x020003EB RID: 1003
	public interface IComponentController : IRegistrar<IComponentControl>
	{
		// Token: 0x06002785 RID: 10117
		void ClearControlValues();
	}
}
