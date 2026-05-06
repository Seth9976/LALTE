using System;
using Rewired.HID.Drivers;
using Rewired.Interfaces;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003CD RID: 973
	public sealed class NintendoSwitchJoyConExtension : NintendoSwitchGamepadExtension, IControllerVibrator, IAxisCalibrationIndexMap, IHIDControllerExtension
	{
		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06002641 RID: 9793 RVA: 0x0002A6E0 File Offset: 0x000288E0
		private new NintendoSwitchJoyConExtension.TQkJQSkxeielCmjJvhkoDBrtBOOJA uzgwjpLnNgibHHMgpFXRrWZLSxeDA
		{
			get
			{
				return base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA as NintendoSwitchJoyConExtension.TQkJQSkxeielCmjJvhkoDBrtBOOJA;
			}
		}

		// Token: 0x06002642 RID: 9794 RVA: 0x0002A6ED File Offset: 0x000288ED
		internal NintendoSwitchJoyConExtension(IDriver_NintendoSwitchJoyCon A_1)
			: base(new NintendoSwitchJoyConExtension.TQkJQSkxeielCmjJvhkoDBrtBOOJA(A_1))
		{
		}

		// Token: 0x06002643 RID: 9795 RVA: 0x0002A6FB File Offset: 0x000288FB
		private NintendoSwitchJoyConExtension(NintendoSwitchJoyConExtension A_1)
			: base(A_1)
		{
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06002644 RID: 9796 RVA: 0x0002A704 File Offset: 0x00028904
		public NintendoSwitchJoyConType joyConType
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return NintendoSwitchJoyConType.Right;
				}
				if (!base.CgOpczmVymmvPenpeUfOYLGSEdJn)
				{
					return NintendoSwitchJoyConType.Left;
				}
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.LiFptmsSiiAUKHDPBqyAaeiFanHjA.joyConType;
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06002645 RID: 9797 RVA: 0x0002A73B File Offset: 0x0002893B
		// (set) Token: 0x06002646 RID: 9798 RVA: 0x0002A772 File Offset: 0x00028972
		public NintendoSwitchJoyConGripStyle joyConGripStyle
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return NintendoSwitchJoyConGripStyle.Horizontal;
				}
				if (!base.CgOpczmVymmvPenpeUfOYLGSEdJn)
				{
					return NintendoSwitchJoyConGripStyle.Horizontal;
				}
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.LiFptmsSiiAUKHDPBqyAaeiFanHjA.joyConGripStyle;
			}
			set
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return;
				}
				if (!base.CgOpczmVymmvPenpeUfOYLGSEdJn)
				{
					return;
				}
				this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.LiFptmsSiiAUKHDPBqyAaeiFanHjA.joyConGripStyle = value;
			}
		}

		// Token: 0x06002647 RID: 9799 RVA: 0x0002A7A8 File Offset: 0x000289A8
		int IAxisCalibrationIndexMap.GetMappedAxisIndex(int elementIndex)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return elementIndex;
			}
			if (!base.CgOpczmVymmvPenpeUfOYLGSEdJn)
			{
				return elementIndex;
			}
			return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.LiFptmsSiiAUKHDPBqyAaeiFanHjA.GetMappedAxisIndex(elementIndex);
		}

		// Token: 0x06002648 RID: 9800 RVA: 0x0002A7E0 File Offset: 0x000289E0
		internal override Controller.Extension sZhDNsbIbWdgAmGcBgachXIyfPjSA()
		{
			return new NintendoSwitchJoyConExtension(this);
		}

		// Token: 0x020003CE RID: 974
		private class TQkJQSkxeielCmjJvhkoDBrtBOOJA : NintendoSwitchGamepadExtension.ExtSource_Base
		{
			// Token: 0x17000891 RID: 2193
			// (get) Token: 0x06002649 RID: 9801 RVA: 0x0002A7E8 File Offset: 0x000289E8
			public IDriver_NintendoSwitchJoyCon LiFptmsSiiAUKHDPBqyAaeiFanHjA
			{
				get
				{
					return base.driver as IDriver_NintendoSwitchJoyCon;
				}
			}

			// Token: 0x0600264A RID: 9802 RVA: 0x0002A6D7 File Offset: 0x000288D7
			public TQkJQSkxeielCmjJvhkoDBrtBOOJA(IDriver_NintendoSwitchJoyCon A_1)
				: base(A_1)
			{
			}
		}
	}
}
