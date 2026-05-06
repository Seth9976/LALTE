using System;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x020004A2 RID: 1186
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal abstract class ValueWatcher
	{
		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06002FC9 RID: 12233
		public abstract bool changed { get; }

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06002FCA RID: 12234
		// (set) Token: 0x06002FCB RID: 12235
		public abstract bool autoTriggerEvent { get; set; }

		// Token: 0x06002FCC RID: 12236
		public abstract bool Update();

		// Token: 0x06002FCD RID: 12237
		public abstract bool Use();

		// Token: 0x06002FCE RID: 12238
		public abstract bool TriggerEvent();

		// Token: 0x06002FCF RID: 12239
		public abstract void AddEventListener(ValueWatcher.IMjJEctvEbDfgGEmKZMRTOHgIvZI eventType, Delegate listener);

		// Token: 0x06002FD0 RID: 12240
		public abstract void RemoveEventListener(ValueWatcher.IMjJEctvEbDfgGEmKZMRTOHgIvZI eventType, Delegate listener);

		// Token: 0x020004A3 RID: 1187
		public enum IMjJEctvEbDfgGEmKZMRTOHgIvZI
		{
			// Token: 0x04001C18 RID: 7192
			ValueChanged
		}
	}
}
