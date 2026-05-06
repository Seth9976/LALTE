using System;
using Rewired.HID.Drivers;
using Rewired.Interfaces;
using Rewired.Utils;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003C9 RID: 969
	public abstract class NintendoSwitchGamepadExtension : Controller.Extension, IControllerVibrator, IHIDControllerExtension
	{
		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x0600261B RID: 9755 RVA: 0x0002A442 File Offset: 0x00028642
		protected bool CgOpczmVymmvPenpeUfOYLGSEdJn
		{
			get
			{
				return this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO;
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x0600261C RID: 9756 RVA: 0x00023228 File Offset: 0x00021428
		protected Joystick nUOYpiiUKIotbOtcaxBnfOogqSbW
		{
			get
			{
				return base.GetController<Joystick>();
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x0600261D RID: 9757 RVA: 0x0002A44A File Offset: 0x0002864A
		protected object uzgwjpLnNgibHHMgpFXRrWZLSxeDA
		{
			get
			{
				return this.hMLncridNvodxaJbGlkcSYRGdtgb;
			}
		}

		// Token: 0x0600261E RID: 9758 RVA: 0x0002A452 File Offset: 0x00028652
		internal NintendoSwitchGamepadExtension(NintendoSwitchGamepadExtension.ExtSource_Base A_1)
			: base(A_1)
		{
		}

		// Token: 0x0600261F RID: 9759 RVA: 0x0002A45B File Offset: 0x0002865B
		protected NintendoSwitchGamepadExtension(NintendoSwitchGamepadExtension A_1)
			: base(A_1)
		{
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06002620 RID: 9760 RVA: 0x0002A464 File Offset: 0x00028664
		public int vibrationMotorCount
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO)
				{
					return 0;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.driver.vibrationMotorCount;
			}
		}

		// Token: 0x06002621 RID: 9761 RVA: 0x000A0CC0 File Offset: 0x0009EEC0
		public NintendoSwitchGamepadVibration GetVibration(int motorIndex)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return NintendoSwitchGamepadVibration.XBNiZyLuKHgAzhypWftzDGOGOsbgb;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return NintendoSwitchGamepadVibration.XBNiZyLuKHgAzhypWftzDGOGOsbgb;
			}
			float num;
			float num2;
			float num3;
			float num4;
			this.hMLncridNvodxaJbGlkcSYRGdtgb.driver.GetVibration(motorIndex, out num, out num2, out num3, out num4);
			return new NintendoSwitchGamepadVibration(num, num2, num3, num4);
		}

		// Token: 0x06002622 RID: 9762 RVA: 0x000A0D24 File Offset: 0x0009EF24
		public void SetVibration(int motorIndex, float amplitudeLow, float frequencyLow, float amplitudeHigh, float frequencyHigh)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return;
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb.driver.SetVibration(motorIndex, amplitudeLow, frequencyLow, amplitudeHigh, frequencyHigh);
		}

		// Token: 0x06002623 RID: 9763 RVA: 0x000A0D74 File Offset: 0x0009EF74
		public void SetVibration(int motorIndex, float amplitudeLow, float frequencyLow, float amplitudeHigh, float frequencyHigh, bool stopOtherMotors)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return;
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb.driver.SetVibration(motorIndex, amplitudeLow, frequencyLow, amplitudeHigh, frequencyHigh, stopOtherMotors);
		}

		// Token: 0x06002624 RID: 9764 RVA: 0x000A0DC8 File Offset: 0x0009EFC8
		public void SetVibration(int motorIndex, float amplitudeLow, float frequencyLow, float amplitudeHigh, float frequencyHigh, float duration)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return;
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb.driver.SetVibration(motorIndex, amplitudeLow, frequencyLow, amplitudeHigh, frequencyHigh, duration);
		}

		// Token: 0x06002625 RID: 9765 RVA: 0x000A0E1C File Offset: 0x0009F01C
		public void SetVibration(int motorIndex, float amplitudeLow, float frequencyLow, float amplitudeHigh, float frequencyHigh, float duration, bool stopOtherMotors)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return;
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb.driver.SetVibration(motorIndex, amplitudeLow, frequencyLow, amplitudeHigh, frequencyHigh, duration, stopOtherMotors);
		}

		// Token: 0x06002626 RID: 9766 RVA: 0x000A0E70 File Offset: 0x0009F070
		public void SetVibration(int motorIndex, NintendoSwitchGamepadVibration vibration)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return;
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb.driver.SetVibration(motorIndex, vibration.amplitudeLow, vibration.frequencyLow, vibration.amplitudeHigh, vibration.frequencyHigh);
		}

		// Token: 0x06002627 RID: 9767 RVA: 0x000A0ED4 File Offset: 0x0009F0D4
		public void SetVibration(int motorIndex, NintendoSwitchGamepadVibration vibration, float duration)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return;
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb.driver.SetVibration(motorIndex, vibration.amplitudeLow, vibration.frequencyLow, vibration.amplitudeHigh, vibration.frequencyHigh, duration);
		}

		// Token: 0x06002628 RID: 9768 RVA: 0x000A0F38 File Offset: 0x0009F138
		public void SetVibration(int motorIndex, NintendoSwitchGamepadVibration vibration, float duration, bool stopOtherMotors)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return;
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb.driver.SetVibration(motorIndex, vibration.amplitudeLow, vibration.frequencyLow, vibration.amplitudeHigh, vibration.frequencyHigh, duration, stopOtherMotors);
		}

		// Token: 0x06002629 RID: 9769 RVA: 0x000A0F9C File Offset: 0x0009F19C
		public void SetVibration(int motorIndex, NintendoSwitchGamepadVibration vibration, bool stopOtherMotors)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO || !base.enabled)
			{
				return;
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb.driver.SetVibration(motorIndex, vibration.amplitudeLow, vibration.frequencyLow, vibration.amplitudeHigh, vibration.frequencyHigh, stopOtherMotors);
		}

		// Token: 0x0600262A RID: 9770 RVA: 0x0002A49B File Offset: 0x0002869B
		public void StopVibration(int motorIndex)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO)
			{
				return;
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb.driver.StopVibration(motorIndex);
		}

		// Token: 0x0600262B RID: 9771 RVA: 0x0002A4D1 File Offset: 0x000286D1
		public void StopVibration()
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			if (!this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO)
			{
				return;
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb.driver.StopVibration();
		}

		// Token: 0x0600262C RID: 9772 RVA: 0x0002A506 File Offset: 0x00028706
		void IControllerVibrator.SetVibration(int motorIndex, float motorLevel)
		{
			this.SetVibration(motorIndex, motorLevel, 160f, motorLevel, 320f, 0f);
		}

		// Token: 0x0600262D RID: 9773 RVA: 0x0002A520 File Offset: 0x00028720
		void IControllerVibrator.SetVibration(int motorIndex, float motorLevel, float duration)
		{
			this.SetVibration(motorIndex, motorLevel, 160f, motorLevel, 320f, duration);
		}

		// Token: 0x0600262E RID: 9774 RVA: 0x0002A506 File Offset: 0x00028706
		void IControllerVibrator.SetVibration(int motorIndex, float motorLevel, bool stopOtherMotors)
		{
			this.SetVibration(motorIndex, motorLevel, 160f, motorLevel, 320f, 0f);
		}

		// Token: 0x0600262F RID: 9775 RVA: 0x0002A520 File Offset: 0x00028720
		void IControllerVibrator.SetVibration(int motorIndex, float motorLevel, float duration, bool stopOtherMotors)
		{
			this.SetVibration(motorIndex, motorLevel, 160f, motorLevel, 320f, duration);
		}

		// Token: 0x06002630 RID: 9776 RVA: 0x000A1000 File Offset: 0x0009F200
		float IControllerVibrator.GetVibration(int motorIndex)
		{
			NintendoSwitchGamepadVibration vibration = this.GetVibration(motorIndex);
			return MathTools.Max(vibration.amplitudeLow, vibration.amplitudeHigh);
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06002631 RID: 9777 RVA: 0x0002A536 File Offset: 0x00028736
		ushort IHIDControllerExtension.vendorId
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.driver.vendorId;
			}
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06002632 RID: 9778 RVA: 0x0002A563 File Offset: 0x00028763
		ushort IHIDControllerExtension.productId
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.driver.productId;
			}
		}

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06002633 RID: 9779 RVA: 0x0002A590 File Offset: 0x00028790
		string IHIDControllerExtension.productName
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return string.Empty;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.driver.productName;
			}
		}

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06002634 RID: 9780 RVA: 0x0002A5C1 File Offset: 0x000287C1
		string IHIDControllerExtension.manufacturer
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return string.Empty;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.driver.manufacturer;
			}
		}

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06002635 RID: 9781 RVA: 0x0002A5F2 File Offset: 0x000287F2
		ushort IHIDControllerExtension.usagePage
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.driver.usagePage;
			}
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06002636 RID: 9782 RVA: 0x0002A61F File Offset: 0x0002881F
		ushort IHIDControllerExtension.usage
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				return this.hMLncridNvodxaJbGlkcSYRGdtgb.driver.usage;
			}
		}

		// Token: 0x06002637 RID: 9783 RVA: 0x00011D31 File Offset: 0x0000FF31
		internal override void OicMCWIVGBeRHNWpUanMWQUIFeoy(UpdateLoopType A_1)
		{
		}

		// Token: 0x06002638 RID: 9784 RVA: 0x0002A64C File Offset: 0x0002884C
		internal override void ZWRQOykhQoLMdeppwupQTTdHkAAM(IControllerExtensionSource A_1)
		{
			this.hMLncridNvodxaJbGlkcSYRGdtgb = A_1 as NintendoSwitchGamepadExtension.ExtSource_Base;
			this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO = this.hMLncridNvodxaJbGlkcSYRGdtgb != null && this.hMLncridNvodxaJbGlkcSYRGdtgb.driver != null;
		}

		// Token: 0x0400179C RID: 6044
		private NintendoSwitchGamepadExtension.ExtSource_Base hMLncridNvodxaJbGlkcSYRGdtgb;

		// Token: 0x0400179D RID: 6045
		private bool DqWoyzIwBMtIYTOxEaWpZvaxBqqO;

		// Token: 0x020003CA RID: 970
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[CustomObfuscation(rename = false)]
		internal class ExtSource_Base : IControllerExtensionSource
		{
			// Token: 0x1700088B RID: 2187
			// (get) Token: 0x06002639 RID: 9785 RVA: 0x0002A679 File Offset: 0x00028879
			public IDriver_NintendoSwitchController driver
			{
				get
				{
					return this._driver;
				}
			}

			// Token: 0x0600263A RID: 9786 RVA: 0x0002A681 File Offset: 0x00028881
			public ExtSource_Base(IDriver_NintendoSwitchController A_1)
			{
				this._driver = A_1;
			}

			// Token: 0x0400179E RID: 6046
			private readonly IDriver_NintendoSwitchController _driver;
		}
	}
}
