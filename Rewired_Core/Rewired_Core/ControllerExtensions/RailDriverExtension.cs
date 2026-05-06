using System;
using Rewired.HID.Drivers;
using Rewired.Interfaces;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003CF RID: 975
	public sealed class RailDriverExtension : Controller.Extension, IHIDControllerExtension
	{
		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x0600264B RID: 9803 RVA: 0x00023228 File Offset: 0x00021428
		private Joystick nUOYpiiUKIotbOtcaxBnfOogqSbW
		{
			get
			{
				return base.GetController<Joystick>();
			}
		}

		// Token: 0x0600264C RID: 9804 RVA: 0x0002A7F5 File Offset: 0x000289F5
		internal RailDriverExtension(IDriver_RailDriver A_1)
			: base(new RailDriverExtension.qOXRqMdLNVXndzOhHHpxhBWchPkIA(A_1))
		{
		}

		// Token: 0x0600264D RID: 9805 RVA: 0x0002A45B File Offset: 0x0002865B
		private RailDriverExtension(RailDriverExtension A_1)
			: base(A_1)
		{
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x0600264E RID: 9806 RVA: 0x0002A803 File Offset: 0x00028A03
		// (set) Token: 0x0600264F RID: 9807 RVA: 0x0002A83F File Offset: 0x00028A3F
		public bool speakerEnabled
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return false;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA != null && this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.SpeakerEnabled;
			}
			set
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return;
				}
				if (this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA == null)
				{
					return;
				}
				this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.SpeakerEnabled = value;
			}
		}

		// Token: 0x06002650 RID: 9808 RVA: 0x000A1028 File Offset: 0x0009F228
		public void SetLEDDisplay(int digitIndex, byte digitBitValues)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA == null || !base.enabled)
			{
				return;
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.SetLEDDisplay(digitIndex, digitBitValues);
		}

		// Token: 0x06002651 RID: 9809 RVA: 0x000A1078 File Offset: 0x0009F278
		public void SetLEDDisplay(byte digit1BitValues, byte digit2BitValues, byte digit3BitValues)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA == null || !base.enabled)
			{
				return;
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.SetLEDDisplay(digit1BitValues, digit2BitValues, digit3BitValues);
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06002652 RID: 9810 RVA: 0x0002A87A File Offset: 0x00028A7A
		ushort IHIDControllerExtension.vendorId
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.vendorId;
			}
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06002653 RID: 9811 RVA: 0x0002A8A7 File Offset: 0x00028AA7
		ushort IHIDControllerExtension.productId
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.productId;
			}
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06002654 RID: 9812 RVA: 0x0002A8D4 File Offset: 0x00028AD4
		string IHIDControllerExtension.productName
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return string.Empty;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.productName;
			}
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06002655 RID: 9813 RVA: 0x0002A905 File Offset: 0x00028B05
		string IHIDControllerExtension.manufacturer
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return string.Empty;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.manufacturer;
			}
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06002656 RID: 9814 RVA: 0x0002A936 File Offset: 0x00028B36
		ushort IHIDControllerExtension.usagePage
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.usagePage;
			}
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06002657 RID: 9815 RVA: 0x0002A963 File Offset: 0x00028B63
		ushort IHIDControllerExtension.usage
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.LiFptmsSiiAUKHDPBqyAaeiFanHjA.usage;
			}
		}

		// Token: 0x06002658 RID: 9816 RVA: 0x00011D31 File Offset: 0x0000FF31
		internal override void OicMCWIVGBeRHNWpUanMWQUIFeoy(UpdateLoopType A_1)
		{
		}

		// Token: 0x06002659 RID: 9817 RVA: 0x0002A990 File Offset: 0x00028B90
		internal override void ZWRQOykhQoLMdeppwupQTTdHkAAM(IControllerExtensionSource A_1)
		{
			this.hMLncridNvodxaJbGlkcSYRGdtgb = A_1 as RailDriverExtension.qOXRqMdLNVXndzOhHHpxhBWchPkIA;
		}

		// Token: 0x0600265A RID: 9818 RVA: 0x0002A99E File Offset: 0x00028B9E
		internal override Controller.Extension sZhDNsbIbWdgAmGcBgachXIyfPjSA()
		{
			return new RailDriverExtension(this);
		}

		// Token: 0x040017A1 RID: 6049
		private RailDriverExtension.qOXRqMdLNVXndzOhHHpxhBWchPkIA hMLncridNvodxaJbGlkcSYRGdtgb;

		// Token: 0x020003D0 RID: 976
		private class qOXRqMdLNVXndzOhHHpxhBWchPkIA : IControllerExtensionSource
		{
			// Token: 0x0600265B RID: 9819 RVA: 0x0002A9A6 File Offset: 0x00028BA6
			public qOXRqMdLNVXndzOhHHpxhBWchPkIA(IDriver_RailDriver A_1)
			{
				this.LiFptmsSiiAUKHDPBqyAaeiFanHjA = A_1;
			}

			// Token: 0x040017A2 RID: 6050
			public readonly IDriver_RailDriver LiFptmsSiiAUKHDPBqyAaeiFanHjA;
		}
	}
}
