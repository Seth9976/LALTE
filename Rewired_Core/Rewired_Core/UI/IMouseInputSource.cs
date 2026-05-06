using System;
using UnityEngine;

namespace Rewired.UI
{
	// Token: 0x0200043E RID: 1086
	public interface IMouseInputSource
	{
		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x06002B39 RID: 11065
		int playerId { get; }

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x06002B3A RID: 11066
		bool enabled { get; }

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x06002B3B RID: 11067
		bool locked { get; }

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x06002B3C RID: 11068
		int buttonCount { get; }

		// Token: 0x06002B3D RID: 11069
		bool GetButtonDown(int button);

		// Token: 0x06002B3E RID: 11070
		bool GetButtonUp(int button);

		// Token: 0x06002B3F RID: 11071
		bool GetButton(int button);

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x06002B40 RID: 11072
		Vector2 screenPosition { get; }

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06002B41 RID: 11073
		Vector2 screenPositionDelta { get; }

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06002B42 RID: 11074
		Vector2 wheelDelta { get; }
	}
}
