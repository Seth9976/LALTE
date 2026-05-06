using System;
using Rewired.ControllerExtensions;
using Rewired.Interfaces;
using Rewired.Utils.Classes.Data;

namespace Rewired.HID.Drivers
{
	// Token: 0x020002D3 RID: 723
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal abstract class NintendoSwitchJoyConDriver : NintendoSwitchGamepadDriver, IHIDControllerExtension, IControllerDriver, IDriver_NintendoSwitchController, IDriver_NintendoSwitchJoyCon, IAxisCalibrationIndexMap
	{
		// Token: 0x17000369 RID: 873
		// (get) Token: 0x0600155B RID: 5467 RVA: 0x0000DB2C File Offset: 0x0000BD2C
		protected byte[] buttonAxisReadBuffer
		{
			get
			{
				return this.WkGNulaJaTcLbgRTPHfrvjxxhSOn;
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x0600155C RID: 5468
		protected abstract int byteIndexStartSticks { get; }

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x0600155D RID: 5469 RVA: 0x0000DB34 File Offset: 0x0000BD34
		public NintendoSwitchJoyConType joyConType
		{
			get
			{
				return this.nOTDmhcVgxDWzCGdhrVEWkhsssbKc;
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x0600155E RID: 5470 RVA: 0x0000DB3C File Offset: 0x0000BD3C
		// (set) Token: 0x0600155F RID: 5471 RVA: 0x0000DB44 File Offset: 0x0000BD44
		public NintendoSwitchJoyConGripStyle joyConGripStyle
		{
			get
			{
				return this.ZcRfOHBWsvKQYATMVjZyhynqUkeQ;
			}
			set
			{
				this.ZcRfOHBWsvKQYATMVjZyhynqUkeQ = value;
			}
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x0000DB4D File Offset: 0x0000BD4D
		int IAxisCalibrationIndexMap.GetMappedAxisIndex(int elementIndex)
		{
			if (elementIndex < 0 || elementIndex > 1)
			{
				return elementIndex;
			}
			if (this.ZcRfOHBWsvKQYATMVjZyhynqUkeQ != NintendoSwitchJoyConGripStyle.Vertical)
			{
				return elementIndex;
			}
			if (elementIndex == 0)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x0003EAB0 File Offset: 0x0003CCB0
		protected NintendoSwitchJoyConDriver(HIDDeviceDriver.InitArgs A_1, NintendoSwitchGamepadDriver.gtbwdcPsjRwxxJLTqcoyOiDhrnRX A_2)
			: base(A_1, A_2, 11, 2, 1)
		{
			if (A_2 != NintendoSwitchGamepadDriver.gtbwdcPsjRwxxJLTqcoyOiDhrnRX.JoyConLeft && A_2 != NintendoSwitchGamepadDriver.gtbwdcPsjRwxxJLTqcoyOiDhrnRX.JoyConRight)
			{
				throw new ArgumentException("controllerType");
			}
			this.nOTDmhcVgxDWzCGdhrVEWkhsssbKc = ((A_2 == NintendoSwitchGamepadDriver.gtbwdcPsjRwxxJLTqcoyOiDhrnRX.JoyConLeft) ? NintendoSwitchJoyConType.Left : NintendoSwitchJoyConType.Right);
			this.ZcRfOHBWsvKQYATMVjZyhynqUkeQ = NintendoSwitchJoyConGripStyle.Horizontal;
			this.nSSULPbieZarbqcYQwZotbeVBYem = new NativeBuffer(5);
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
				}, false, 32767)
			};
			base.Initialize();
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x0000DB69 File Offset: 0x0000BD69
		public override Controller.Extension CreateControllerExtension()
		{
			return new NintendoSwitchJoyConExtension(this);
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x0003EBE0 File Offset: 0x0003CDE0
		protected override void UpdateElements(naSilbgWWWNxaYcuzKEMBztgnQAf[] elements, NativeBuffer inputReport, double timestamp)
		{
			byte[] wkGNulaJaTcLbgRTPHfrvjxxhSOn = this.WkGNulaJaTcLbgRTPHfrvjxxhSOn;
			inputReport.Read(wkGNulaJaTcLbgRTPHfrvjxxhSOn, 3, this.byteIndexStartSticks, 0);
			ushort num = (ushort)((int)wkGNulaJaTcLbgRTPHfrvjxxhSOn[0] | ((int)(wkGNulaJaTcLbgRTPHfrvjxxhSOn[1] & 15) << 8));
			ushort num2 = (ushort)((wkGNulaJaTcLbgRTPHfrvjxxhSOn[1] >> 4) | ((int)wkGNulaJaTcLbgRTPHfrvjxxhSOn[2] << 4));
			ushort num3;
			ushort num4;
			base.GetCalibratedStickValue(num, num2, base.GetAxisCalibration(0), base.GetAxisCalibration(1), out num3, out num4);
			this.HandleGripStyleStickAxisSwap(ref num3, ref num4);
			this.nSSULPbieZarbqcYQwZotbeVBYem.Write(33, 0);
			this.nSSULPbieZarbqcYQwZotbeVBYem.Write(num3, 1);
			this.nSSULPbieZarbqcYQwZotbeVBYem.Write(num4, 3);
			for (int i = 0; i < elements.Length; i++)
			{
				elements[i].CwNzGKiwukgOrPrCcBDTwrHkfBDu(this.nSSULPbieZarbqcYQwZotbeVBYem, timestamp);
			}
		}

		// Token: 0x06001564 RID: 5476
		protected abstract void HandleGripStyleStickAxisSwap(ref ushort stickX, ref ushort stickY);

		// Token: 0x06001565 RID: 5477 RVA: 0x0003EC90 File Offset: 0x0003CE90
		~NintendoSwitchJoyConDriver()
		{
			this.Dispose(false);
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x0000DB71 File Offset: 0x0000BD71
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

		// Token: 0x04003029 RID: 12329
		private const int jVqJLsYShZYVfJhTCNvOVFZJFOuG = 11;

		// Token: 0x0400302A RID: 12330
		private const int hRfOgpRAcitOHDFDeNIzEipQNZmi = 2;

		// Token: 0x0400302B RID: 12331
		private const int jUTiwpYbrXGrUJUntaXoApZxvmEG = 1;

		// Token: 0x0400302C RID: 12332
		private const int dSQntOGVqDaFzKpLnZPUCUBWJDmi = 1;

		// Token: 0x0400302D RID: 12333
		private const int UWBpodBcDnETEjjdXciHBWOWtePcA = 3;

		// Token: 0x0400302E RID: 12334
		private readonly NativeBuffer nSSULPbieZarbqcYQwZotbeVBYem;

		// Token: 0x0400302F RID: 12335
		private readonly NintendoSwitchJoyConType nOTDmhcVgxDWzCGdhrVEWkhsssbKc;

		// Token: 0x04003030 RID: 12336
		private NintendoSwitchJoyConGripStyle ZcRfOHBWsvKQYATMVjZyhynqUkeQ;

		// Token: 0x04003031 RID: 12337
		private readonly byte[] WkGNulaJaTcLbgRTPHfrvjxxhSOn = new byte[3];
	}
}
