using System;
using Rewired.ControllerExtensions;
using Rewired.Utils.Classes.Data;

namespace Rewired.HID.Drivers
{
	// Token: 0x020002D6 RID: 726
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal sealed class NintendoSwitchProControllerDriver : NintendoSwitchGamepadDriver, IHIDControllerExtension, IControllerDriver, IDriver_NintendoSwitchController, IDriver_NintendoSwitchProController
	{
		// Token: 0x06001575 RID: 5493 RVA: 0x0003EFB4 File Offset: 0x0003D1B4
		public NintendoSwitchProControllerDriver(HIDDeviceDriver.InitArgs A_1)
			: base(A_1, NintendoSwitchGamepadDriver.gtbwdcPsjRwxxJLTqcoyOiDhrnRX.ProController, 18, 4, 2)
		{
			this.nSSULPbieZarbqcYQwZotbeVBYem = new NativeBuffer(9);
			this.axes = new GSGocHntCvWIJrRQErqtaZTnJWMU[]
			{
				new GSGocHntCvWIJrRQErqtaZTnJWMU(33, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 1,
					usage = 48,
					dataIndex = 1,
					bitSize = 16,
					logicalMin = 0,
					logicalMax = 65535,
					physicalMin = 0,
					physicalMax = 0,
					units = 0U,
					unitsExp = 0U
				}, false, 32767),
				new GSGocHntCvWIJrRQErqtaZTnJWMU(33, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 1,
					usage = 49,
					dataIndex = 3,
					bitSize = 16,
					logicalMin = 0,
					logicalMax = 65535,
					physicalMin = 0,
					physicalMax = 0,
					units = 0U,
					unitsExp = 0U
				}, false, 32767),
				new GSGocHntCvWIJrRQErqtaZTnJWMU(33, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 1,
					usage = 50,
					dataIndex = 5,
					bitSize = 16,
					logicalMin = 0,
					logicalMax = 65535,
					physicalMin = 0,
					physicalMax = 0,
					units = 0U,
					unitsExp = 0U
				}, false, 32767),
				new GSGocHntCvWIJrRQErqtaZTnJWMU(33, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 1,
					usage = 53,
					dataIndex = 7,
					bitSize = 16,
					logicalMin = 0,
					logicalMax = 65535,
					physicalMin = 0,
					physicalMax = 0,
					units = 0U,
					unitsExp = 0U
				}, false, 32767)
			};
			base.Initialize();
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x0000DBF0 File Offset: 0x0000BDF0
		public override void Update(UpdateLoopType updateLoop)
		{
			base.Update(updateLoop);
		}

		// Token: 0x06001577 RID: 5495 RVA: 0x0000DBF9 File Offset: 0x0000BDF9
		public override Controller.Extension CreateControllerExtension()
		{
			return new NintendoSwitchProControllerExtension(this);
		}

		// Token: 0x06001578 RID: 5496 RVA: 0x0003F17C File Offset: 0x0003D37C
		protected override void UpdateButtons(NativeBuffer inputReport, double timestamp)
		{
			inputReport.Read(this.WkGNulaJaTcLbgRTPHfrvjxxhSOn, 3, 3, 0);
			this.buttons[0].JiXeOTirxUnOTGpLhmgjbwTByaxqc((this.WkGNulaJaTcLbgRTPHfrvjxxhSOn[0] & 4) > 0, timestamp);
			this.buttons[1].JiXeOTirxUnOTGpLhmgjbwTByaxqc((this.WkGNulaJaTcLbgRTPHfrvjxxhSOn[0] & 8) > 0, timestamp);
			this.buttons[2].JiXeOTirxUnOTGpLhmgjbwTByaxqc((this.WkGNulaJaTcLbgRTPHfrvjxxhSOn[0] & 1) > 0, timestamp);
			this.buttons[3].JiXeOTirxUnOTGpLhmgjbwTByaxqc((this.WkGNulaJaTcLbgRTPHfrvjxxhSOn[0] & 2) > 0, timestamp);
			this.buttons[4].JiXeOTirxUnOTGpLhmgjbwTByaxqc((this.WkGNulaJaTcLbgRTPHfrvjxxhSOn[2] & 64) > 0, timestamp);
			this.buttons[5].JiXeOTirxUnOTGpLhmgjbwTByaxqc((this.WkGNulaJaTcLbgRTPHfrvjxxhSOn[0] & 64) > 0, timestamp);
			this.buttons[6].JiXeOTirxUnOTGpLhmgjbwTByaxqc((this.WkGNulaJaTcLbgRTPHfrvjxxhSOn[2] & 128) > 0, timestamp);
			this.buttons[7].JiXeOTirxUnOTGpLhmgjbwTByaxqc((this.WkGNulaJaTcLbgRTPHfrvjxxhSOn[0] & 128) > 0, timestamp);
			this.buttons[8].JiXeOTirxUnOTGpLhmgjbwTByaxqc((this.WkGNulaJaTcLbgRTPHfrvjxxhSOn[1] & 1) > 0, timestamp);
			this.buttons[9].JiXeOTirxUnOTGpLhmgjbwTByaxqc((this.WkGNulaJaTcLbgRTPHfrvjxxhSOn[1] & 2) > 0, timestamp);
			this.buttons[10].JiXeOTirxUnOTGpLhmgjbwTByaxqc((this.WkGNulaJaTcLbgRTPHfrvjxxhSOn[1] & 32) > 0, timestamp);
			this.buttons[11].JiXeOTirxUnOTGpLhmgjbwTByaxqc((this.WkGNulaJaTcLbgRTPHfrvjxxhSOn[1] & 16) > 0, timestamp);
			this.buttons[12].JiXeOTirxUnOTGpLhmgjbwTByaxqc((this.WkGNulaJaTcLbgRTPHfrvjxxhSOn[1] & 8) > 0, timestamp);
			this.buttons[13].JiXeOTirxUnOTGpLhmgjbwTByaxqc((this.WkGNulaJaTcLbgRTPHfrvjxxhSOn[1] & 4) > 0, timestamp);
			this.buttons[14].JiXeOTirxUnOTGpLhmgjbwTByaxqc((this.WkGNulaJaTcLbgRTPHfrvjxxhSOn[2] & 2) > 0, timestamp);
			this.buttons[15].JiXeOTirxUnOTGpLhmgjbwTByaxqc((this.WkGNulaJaTcLbgRTPHfrvjxxhSOn[2] & 4) > 0, timestamp);
			this.buttons[16].JiXeOTirxUnOTGpLhmgjbwTByaxqc((this.WkGNulaJaTcLbgRTPHfrvjxxhSOn[2] & 1) > 0, timestamp);
			this.buttons[17].JiXeOTirxUnOTGpLhmgjbwTByaxqc((this.WkGNulaJaTcLbgRTPHfrvjxxhSOn[2] & 8) > 0, timestamp);
		}

		// Token: 0x06001579 RID: 5497 RVA: 0x0003F394 File Offset: 0x0003D594
		protected override void UpdateElements(naSilbgWWWNxaYcuzKEMBztgnQAf[] elements, NativeBuffer inputReport, double timestamp)
		{
			inputReport.Read(this.WkGNulaJaTcLbgRTPHfrvjxxhSOn, 6, 6, 0);
			byte[] wkGNulaJaTcLbgRTPHfrvjxxhSOn = this.WkGNulaJaTcLbgRTPHfrvjxxhSOn;
			int num = 0;
			ushort num2 = (ushort)((int)wkGNulaJaTcLbgRTPHfrvjxxhSOn[num] | ((int)(wkGNulaJaTcLbgRTPHfrvjxxhSOn[1 + num] & 15) << 8));
			ushort num3 = (ushort)((wkGNulaJaTcLbgRTPHfrvjxxhSOn[1 + num] >> 4) | ((int)wkGNulaJaTcLbgRTPHfrvjxxhSOn[2 + num] << 4));
			num = 3;
			ushort num4 = (ushort)((int)wkGNulaJaTcLbgRTPHfrvjxxhSOn[num] | ((int)(wkGNulaJaTcLbgRTPHfrvjxxhSOn[1 + num] & 15) << 8));
			ushort num5 = (ushort)((wkGNulaJaTcLbgRTPHfrvjxxhSOn[1 + num] >> 4) | ((int)wkGNulaJaTcLbgRTPHfrvjxxhSOn[2 + num] << 4));
			ushort num6;
			ushort num7;
			base.GetCalibratedStickValue(num2, num3, base.GetAxisCalibration(0), base.GetAxisCalibration(1), out num6, out num7);
			ushort num8;
			ushort num9;
			base.GetCalibratedStickValue(num4, num5, base.GetAxisCalibration(2), base.GetAxisCalibration(3), out num8, out num9);
			this.nSSULPbieZarbqcYQwZotbeVBYem.Write(33, 0);
			this.nSSULPbieZarbqcYQwZotbeVBYem.Write(num6, 1);
			this.nSSULPbieZarbqcYQwZotbeVBYem.Write(num7, 3);
			this.nSSULPbieZarbqcYQwZotbeVBYem.Write(num8, 5);
			this.nSSULPbieZarbqcYQwZotbeVBYem.Write(num9, 7);
			for (int i = 0; i < elements.Length; i++)
			{
				elements[i].CwNzGKiwukgOrPrCcBDTwrHkfBDu(this.nSSULPbieZarbqcYQwZotbeVBYem, timestamp);
			}
		}

		// Token: 0x0600157A RID: 5498 RVA: 0x0003EC90 File Offset: 0x0003CE90
		~NintendoSwitchProControllerDriver()
		{
			this.Dispose(false);
		}

		// Token: 0x0600157B RID: 5499 RVA: 0x0000DC01 File Offset: 0x0000BE01
		protected override void Dispose(bool disposing)
		{
			if (base.disposed)
			{
				return;
			}
			if (disposing && this.nSSULPbieZarbqcYQwZotbeVBYem != null)
			{
				this.nSSULPbieZarbqcYQwZotbeVBYem.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600157C RID: 5500 RVA: 0x0000DC29 File Offset: 0x0000BE29
		public static bool Matches(int vid, int pid)
		{
			return vid == 1406 && pid == 8201;
		}

		// Token: 0x04003036 RID: 12342
		private const int jVqJLsYShZYVfJhTCNvOVFZJFOuG = 18;

		// Token: 0x04003037 RID: 12343
		private const int hRfOgpRAcitOHDFDeNIzEipQNZmi = 4;

		// Token: 0x04003038 RID: 12344
		private const int jUTiwpYbrXGrUJUntaXoApZxvmEG = 2;

		// Token: 0x04003039 RID: 12345
		private const int pjgYawHRLgVLRvbohjjWdVoTFWfy = 3;

		// Token: 0x0400303A RID: 12346
		private const int QACnlMacWsFixcydgMdGJfpDCeon = 6;

		// Token: 0x0400303B RID: 12347
		private const int FhDWSkePMwiiZxZXOoSQShjSiqSg = 1;

		// Token: 0x0400303C RID: 12348
		private const int LArKnxXDfNFgNhCDbiQcahFYQfUjb = 3;

		// Token: 0x0400303D RID: 12349
		private const int DLhkLdBbGDVKQsofwjtzLAvfHeEr = 5;

		// Token: 0x0400303E RID: 12350
		private const int kFcQMFZxMmWhHigkKSMWdiNwaXgQ = 7;

		// Token: 0x0400303F RID: 12351
		private readonly byte[] WkGNulaJaTcLbgRTPHfrvjxxhSOn = new byte[6];

		// Token: 0x04003040 RID: 12352
		private readonly NativeBuffer nSSULPbieZarbqcYQwZotbeVBYem;
	}
}
