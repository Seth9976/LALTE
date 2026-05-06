using System;
using Rewired.HID.Drivers;
using Rewired.Interfaces;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003CB RID: 971
	public sealed class NintendoSwitchProControllerExtension : NintendoSwitchGamepadExtension, IControllerVibrator, IHIDControllerExtension
	{
		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x0600263B RID: 9787 RVA: 0x0002A690 File Offset: 0x00028890
		private new NintendoSwitchProControllerExtension.uAnDIloCyDStCJirbSzWwQEWTnxx uzgwjpLnNgibHHMgpFXRrWZLSxeDA
		{
			get
			{
				return base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA as NintendoSwitchProControllerExtension.uAnDIloCyDStCJirbSzWwQEWTnxx;
			}
		}

		// Token: 0x0600263C RID: 9788 RVA: 0x0002A69D File Offset: 0x0002889D
		internal NintendoSwitchProControllerExtension(IDriver_NintendoSwitchProController A_1)
			: base(new NintendoSwitchProControllerExtension.uAnDIloCyDStCJirbSzWwQEWTnxx(A_1))
		{
		}

		// Token: 0x0600263D RID: 9789 RVA: 0x0002A6B2 File Offset: 0x000288B2
		private NintendoSwitchProControllerExtension(NintendoSwitchProControllerExtension A_1)
			: base(A_1)
		{
		}

		// Token: 0x0600263E RID: 9790 RVA: 0x0002A6C2 File Offset: 0x000288C2
		internal override Controller.Extension sZhDNsbIbWdgAmGcBgachXIyfPjSA()
		{
			return new NintendoSwitchProControllerExtension(this);
		}

		// Token: 0x0400179F RID: 6047
		public int motorIndexLeft;

		// Token: 0x040017A0 RID: 6048
		public int motorIndexRight = 1;

		// Token: 0x020003CC RID: 972
		private class uAnDIloCyDStCJirbSzWwQEWTnxx : NintendoSwitchGamepadExtension.ExtSource_Base
		{
			// Token: 0x1700088D RID: 2189
			// (get) Token: 0x0600263F RID: 9791 RVA: 0x0002A6CA File Offset: 0x000288CA
			public IDriver_NintendoSwitchProController LiFptmsSiiAUKHDPBqyAaeiFanHjA
			{
				get
				{
					return base.driver as IDriver_NintendoSwitchProController;
				}
			}

			// Token: 0x06002640 RID: 9792 RVA: 0x0002A6D7 File Offset: 0x000288D7
			public uAnDIloCyDStCJirbSzWwQEWTnxx(IDriver_NintendoSwitchProController A_1)
				: base(A_1)
			{
			}
		}
	}
}
