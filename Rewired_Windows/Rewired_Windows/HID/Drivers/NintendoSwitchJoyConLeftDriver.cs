using System;
using Rewired.ControllerExtensions;
using Rewired.Utils.Classes.Data;

namespace Rewired.HID.Drivers
{
	// Token: 0x020002D4 RID: 724
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal sealed class NintendoSwitchJoyConLeftDriver : NintendoSwitchJoyConDriver
	{
		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06001567 RID: 5479 RVA: 0x0000DB99 File Offset: 0x0000BD99
		protected override int byteIndexStartSticks
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x0000DB9C File Offset: 0x0000BD9C
		public NintendoSwitchJoyConLeftDriver(HIDDeviceDriver.InitArgs A_1)
			: base(A_1, NintendoSwitchGamepadDriver.gtbwdcPsjRwxxJLTqcoyOiDhrnRX.JoyConLeft)
		{
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x0003ECC0 File Offset: 0x0003CEC0
		protected override void UpdateButtons(NativeBuffer inputReport, double timestamp)
		{
			byte[] buttonAxisReadBuffer = base.buttonAxisReadBuffer;
			inputReport.Read(buttonAxisReadBuffer, 2, 4, 0);
			byte b = buttonAxisReadBuffer[1];
			if (base.joyConGripStyle == NintendoSwitchJoyConGripStyle.Horizontal)
			{
				this.buttons[0].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 8) > 0, timestamp);
				this.buttons[1].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 1) > 0, timestamp);
				this.buttons[2].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 2) > 0, timestamp);
				this.buttons[3].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 4) > 0, timestamp);
			}
			else
			{
				this.buttons[0].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 1) > 0, timestamp);
				this.buttons[1].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 4) > 0, timestamp);
				this.buttons[2].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 8) > 0, timestamp);
				this.buttons[3].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 2) > 0, timestamp);
			}
			this.buttons[4].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 32) > 0, timestamp);
			this.buttons[5].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 16) > 0, timestamp);
			this.buttons[6].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 64) > 0, timestamp);
			this.buttons[7].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 128) > 0, timestamp);
			b = buttonAxisReadBuffer[0];
			this.buttons[8].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 1) > 0, timestamp);
			this.buttons[9].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 32) > 0, timestamp);
			this.buttons[10].JiXeOTirxUnOTGpLhmgjbwTByaxqc((b & 8) > 0, timestamp);
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x0003EE28 File Offset: 0x0003D028
		protected override void HandleGripStyleStickAxisSwap(ref ushort stickX, ref ushort stickY)
		{
			if (base.joyConGripStyle == NintendoSwitchJoyConGripStyle.Horizontal)
			{
				ushort num = stickY;
				stickY = stickX;
				stickX = ushort.MaxValue - num;
			}
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x0003EE50 File Offset: 0x0003D050
		~NintendoSwitchJoyConLeftDriver()
		{
			this.Dispose(false);
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x0000DBA6 File Offset: 0x0000BDA6
		protected override void Dispose(bool disposing)
		{
			if (base.disposed)
			{
				return;
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x0000DBBA File Offset: 0x0000BDBA
		public static bool Matches(int vid, int pid)
		{
			return vid == 1406 && pid == 8198;
		}

		// Token: 0x04003032 RID: 12338
		private const int pjgYawHRLgVLRvbohjjWdVoTFWfy = 4;

		// Token: 0x04003033 RID: 12339
		private const int QACnlMacWsFixcydgMdGJfpDCeon = 6;
	}
}
