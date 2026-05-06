using System;

namespace Rewired
{
	// Token: 0x0200005B RID: 91
	public abstract class ControllerWithMap : Controller
	{
		// Token: 0x060003FB RID: 1019 RVA: 0x0003FE98 File Offset: 0x0003E098
		internal ControllerWithMap(int A_1, InputSource A_2, string A_3, string A_4, string A_5, ControllerType A_6, Guid A_7, int A_8, bool[] A_9, HardwareControllerMap_Game A_10, Controller.Extension A_11, ControllerDataUpdater A_12)
			: base(A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, A_9, A_10.hwButtonInfo, A_10, A_11, A_12)
		{
		}
	}
}
