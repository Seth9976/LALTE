using System;

namespace Rewired.Interfaces
{
	// Token: 0x02000216 RID: 534
	public interface IControllerMapStore
	{
		// Token: 0x06001946 RID: 6470
		void SaveControllerMap(int playerId, ControllerMap controllerMap);

		// Token: 0x06001947 RID: 6471
		ControllerMap LoadControllerMap(int playerId, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId);
	}
}
