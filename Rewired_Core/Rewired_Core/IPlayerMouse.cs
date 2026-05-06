using System;
using Rewired.Utils.Classes.Data;
using UnityEngine;

namespace Rewired
{
	// Token: 0x020000AE RID: 174
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IPlayerMouse : IPlayerController
	{
		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000695 RID: 1685
		bool defaultToCenter { get; }

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000696 RID: 1686
		// (set) Token: 0x06000697 RID: 1687
		ScreenRect movementArea { get; set; }

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000698 RID: 1688
		// (set) Token: 0x06000699 RID: 1689
		PlayerMouse.MovementAreaUnit movementAreaUnit { get; set; }

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x0600069A RID: 1690
		Vector2 screenPosition { get; }

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x0600069B RID: 1691
		Vector2 screenPositionPrev { get; }

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600069C RID: 1692
		Vector2 screenPositionDelta { get; }

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600069D RID: 1693
		PlayerController.MouseAxis xAxis { get; }

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x0600069E RID: 1694
		PlayerController.MouseAxis yAxis { get; }

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x0600069F RID: 1695
		PlayerController.MouseWheel wheel { get; }

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060006A0 RID: 1696
		PlayerController.Button leftButton { get; }

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060006A1 RID: 1697
		PlayerController.Button rightButton { get; }

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060006A2 RID: 1698
		PlayerController.Button middleButton { get; }

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060006A3 RID: 1699
		float pointerSpeed { get; }

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060006A4 RID: 1700
		bool useHardwarePointerPosition { get; }

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060006A5 RID: 1701
		// (remove) Token: 0x060006A6 RID: 1702
		event Action<Vector2> ScreenPositionChangedEvent;
	}
}
