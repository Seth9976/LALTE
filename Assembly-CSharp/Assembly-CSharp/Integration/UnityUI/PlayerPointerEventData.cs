using System;
using System.Text;
using Rewired.UI;
using UnityEngine.EventSystems;

namespace Rewired.Integration.UnityUI
{
	// Token: 0x020001C5 RID: 453
	public class PlayerPointerEventData : PointerEventData
	{
		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06001993 RID: 6547 RVA: 0x000DB997 File Offset: 0x000D9B97
		// (set) Token: 0x06001994 RID: 6548 RVA: 0x000DB99F File Offset: 0x000D9B9F
		public int playerId { get; set; }

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06001995 RID: 6549 RVA: 0x000DB9A8 File Offset: 0x000D9BA8
		// (set) Token: 0x06001996 RID: 6550 RVA: 0x000DB9B0 File Offset: 0x000D9BB0
		public int inputSourceIndex { get; set; }

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06001997 RID: 6551 RVA: 0x000DB9B9 File Offset: 0x000D9BB9
		// (set) Token: 0x06001998 RID: 6552 RVA: 0x000DB9C1 File Offset: 0x000D9BC1
		public IMouseInputSource mouseSource { get; set; }

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06001999 RID: 6553 RVA: 0x000DB9CA File Offset: 0x000D9BCA
		// (set) Token: 0x0600199A RID: 6554 RVA: 0x000DB9D2 File Offset: 0x000D9BD2
		public ITouchInputSource touchSource { get; set; }

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x0600199B RID: 6555 RVA: 0x000DB9DB File Offset: 0x000D9BDB
		// (set) Token: 0x0600199C RID: 6556 RVA: 0x000DB9E3 File Offset: 0x000D9BE3
		public PointerEventType sourceType { get; set; }

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x0600199D RID: 6557 RVA: 0x000DB9EC File Offset: 0x000D9BEC
		// (set) Token: 0x0600199E RID: 6558 RVA: 0x000DB9F4 File Offset: 0x000D9BF4
		public int buttonIndex { get; set; }

		// Token: 0x0600199F RID: 6559 RVA: 0x000DB9FD File Offset: 0x000D9BFD
		public PlayerPointerEventData(EventSystem eventSystem)
			: base(eventSystem)
		{
			this.playerId = -1;
			this.inputSourceIndex = -1;
			this.buttonIndex = -1;
		}

		// Token: 0x060019A0 RID: 6560 RVA: 0x000DBA1C File Offset: 0x000D9C1C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<b>Player Id</b>: " + this.playerId.ToString());
			string text = "<b>Mouse Source</b>: ";
			IMouseInputSource mouseSource = this.mouseSource;
			stringBuilder.AppendLine(text + ((mouseSource != null) ? mouseSource.ToString() : null));
			stringBuilder.AppendLine("<b>Input Source Index</b>: " + this.inputSourceIndex.ToString());
			string text2 = "<b>Touch Source/b>: ";
			ITouchInputSource touchSource = this.touchSource;
			stringBuilder.AppendLine(text2 + ((touchSource != null) ? touchSource.ToString() : null));
			stringBuilder.AppendLine("<b>Source Type</b>: " + this.sourceType.ToString());
			stringBuilder.AppendLine("<b>Button Index</b>: " + this.buttonIndex.ToString());
			stringBuilder.Append(base.ToString());
			return stringBuilder.ToString();
		}
	}
}
