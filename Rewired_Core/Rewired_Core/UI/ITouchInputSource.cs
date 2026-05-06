using System;
using UnityEngine;

namespace Rewired.UI
{
	// Token: 0x0200043F RID: 1087
	public interface ITouchInputSource
	{
		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06002B43 RID: 11075
		int playerId { get; }

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06002B44 RID: 11076
		bool touchSupported { get; }

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x06002B45 RID: 11077
		int touchCount { get; }

		// Token: 0x06002B46 RID: 11078
		Touch GetTouch(int index);
	}
}
