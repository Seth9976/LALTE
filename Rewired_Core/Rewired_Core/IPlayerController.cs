using System;
using System.Collections.Generic;

namespace Rewired
{
	// Token: 0x02000092 RID: 146
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal interface IPlayerController
	{
		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060005FD RID: 1533
		// (set) Token: 0x060005FE RID: 1534
		bool enabled { get; set; }

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060005FF RID: 1535
		// (set) Token: 0x06000600 RID: 1536
		int playerId { get; set; }

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000601 RID: 1537
		IList<PlayerController.Button> buttons { get; }

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000602 RID: 1538
		IList<PlayerController.Axis> axes { get; }

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000603 RID: 1539
		IList<PlayerController.Element> elements { get; }

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000604 RID: 1540
		int buttonCount { get; }

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000605 RID: 1541
		int axisCount { get; }

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000606 RID: 1542
		int elementCount { get; }

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000607 RID: 1543
		// (remove) Token: 0x06000608 RID: 1544
		event Action<int, bool> ButtonStateChangedEvent;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000609 RID: 1545
		// (remove) Token: 0x0600060A RID: 1546
		event Action<int, float> AxisValueChangedEvent;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x0600060B RID: 1547
		// (remove) Token: 0x0600060C RID: 1548
		event Action<bool> EnabledStateChangedEvent;

		// Token: 0x0600060D RID: 1549
		bool GetButton(int index);

		// Token: 0x0600060E RID: 1550
		bool GetButtonDown(int index);

		// Token: 0x0600060F RID: 1551
		bool GetButtonUp(int index);

		// Token: 0x06000610 RID: 1552
		float GetAxis(int index);

		// Token: 0x06000611 RID: 1553
		float GetAxisRaw(int index);

		// Token: 0x06000612 RID: 1554
		PlayerController.Element GetElement(int index);

		// Token: 0x06000613 RID: 1555
		T GetElement<T>(int index) where T : PlayerController.Element;
	}
}
