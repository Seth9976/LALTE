using System;
using Rewired.ControllerExtensions;
using Rewired.Utils.Classes.Data;

namespace Rewired.HID.Drivers
{
	// Token: 0x020002D5 RID: 725
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal sealed class SwitchJoyConRightDriver : NintendoSwitchJoyConDriver
	{
		// Token: 0x1700036E RID: 878
		// (get) Token: 0x0600156E RID: 5486 RVA: 0x0000DBCE File Offset: 0x0000BDCE
		protected override int byteIndexStartSticks
		{
			get
			{
				return 9;
			}
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x0000DBD2 File Offset: 0x0000BDD2
		public SwitchJoyConRightDriver(HIDDeviceDriver.InitArgs A_1)
			: base(A_1, NintendoSwitchGamepadDriver.gtbwdcPsjRwxxJLTqcoyOiDhrnRX.JoyConRight)
		{
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x0003EE80 File Offset: 0x0003D080
		protected override void UpdateButtons(NativeBuffer inputReport, double timestamp)
		{
			byte[] buttonAxisReadBuffer = base.buttonAxisReadBuffer;
			inputReport.Read(buttonAxisReadBuffer, 2, 3, 0);
			byte b = buttonAxisReadBuffer[0];
			this.buttons[0].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 8) > 0, timestamp);
			this.buttons[1].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 2) > 0, timestamp);
			this.buttons[2].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 4) > 0, timestamp);
			this.buttons[3].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 1) > 0, timestamp);
			this.buttons[4].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 32) > 0, timestamp);
			this.buttons[5].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 16) > 0, timestamp);
			this.buttons[6].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 64) > 0, timestamp);
			this.buttons[7].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 128) > 0, timestamp);
			b = buttonAxisReadBuffer[1];
			this.buttons[8].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 2) > 0, timestamp);
			this.buttons[9].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 16) > 0, timestamp);
			this.buttons[10].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 4) > 0, timestamp);
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x0003EF8C File Offset: 0x0003D18C
		protected override void HandleGripStyleStickAxisSwap(ref ushort stickX, ref ushort stickY)
		{
			if (base.joyConGripStyle == NintendoSwitchJoyConGripStyle.Horizontal)
			{
				ushort num = stickY;
				stickY = ushort.MaxValue - stickX;
				stickX = num;
			}
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x0003EE50 File Offset: 0x0003D050
		~SwitchJoyConRightDriver()
		{
			this.Dispose(false);
		}

		// Token: 0x06001573 RID: 5491 RVA: 0x0000DBA6 File Offset: 0x0000BDA6
		protected override void Dispose(bool disposing)
		{
			if (base.disposed)
			{
				return;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x0000DBDC File Offset: 0x0000BDDC
		public static bool Matches(int vid, int pid)
		{
			return vid == 1406 && pid == 8199;
		}

		// Token: 0x04003034 RID: 12340
		private const int pjgYawHRLgVLRvbohjjWdVoTFWfy = 3;

		// Token: 0x04003035 RID: 12341
		private const int QACnlMacWsFixcydgMdGJfpDCeon = 9;
	}
}
