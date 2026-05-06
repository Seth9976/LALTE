using System;
using Rewired.ControllerExtensions;
using Rewired.Interfaces;

namespace Rewired.Platforms.Windows.DirectInput
{
	// Token: 0x020000CD RID: 205
	public class DirectInputControllerExtension : Controller.Extension, IHIDControllerExtension
	{
		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x00005698 File Offset: 0x00003898
		private Joystick GYKIuQTjKNfHXEPpHFSFfXSEdPrdb
		{
			get
			{
				return base.GetController<Joystick>();
			}
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00005E65 File Offset: 0x00004065
		internal DirectInputControllerExtension(yddwGWVyTZQqbsEZnaSatmDgbWDi A_1, FxLVYTyCURCrHWUkznVyLzMhKiPv A_2)
			: base(new DirectInputControllerExtension.ZhcDjdLqgKPnMpHfUOUrTHHNgrwE(A_1, A_2))
		{
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x000056AE File Offset: 0x000038AE
		private DirectInputControllerExtension(DirectInputControllerExtension A_1)
			: base(A_1)
		{
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x00025D38 File Offset: 0x00023F38
		public Guid instanceGuid
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return Guid.Empty;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return Guid.Empty;
				}
				if (this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA == null)
				{
					return Guid.Empty;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.xoLyYITAbyERppnTcTiDSgRKdGGIA.bqtgEgdBrJZwTjmTbLNqxzFWmJNO;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x00025DA0 File Offset: 0x00023FA0
		public Guid productGuid
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return Guid.Empty;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return Guid.Empty;
				}
				if (this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA == null)
				{
					return Guid.Empty;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.xoLyYITAbyERppnTcTiDSgRKdGGIA.abTrfCCKHfVNZPmhsASGYIQPGgoC;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x00025E08 File Offset: 0x00024008
		public string instanceName
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return string.Empty;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return string.Empty;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.fGNOQNBKbJKUhPARQjqxvGQqyDRT.FIBJvHkgVhYfrSDmDdWmMMfCQfqC;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060006D4 RID: 1748 RVA: 0x00025E60 File Offset: 0x00024060
		public string productName
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return string.Empty;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return string.Empty;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.fGNOQNBKbJKUhPARQjqxvGQqyDRT.VdMGFabTykCobQiZWcidgCWddSkNA;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x00025EB8 File Offset: 0x000240B8
		public Guid forceFeedbackDriverGuid
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return Guid.Empty;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return Guid.Empty;
				}
				if (this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA == null)
				{
					return Guid.Empty;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.xoLyYITAbyERppnTcTiDSgRKdGGIA.yQJEITctpJSFujiFcggSWHEGdAygA;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x00025F20 File Offset: 0x00024120
		public ushort usagePage
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return 0;
				}
				if (this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA == null)
				{
					return 0;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.xoLyYITAbyERppnTcTiDSgRKdGGIA.ZTAGFhJoZuNNthNBKlmMlKYMYTVtA;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x00025F7C File Offset: 0x0002417C
		public ushort usage
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return 0;
				}
				if (this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA == null)
				{
					return 0;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.xoLyYITAbyERppnTcTiDSgRKdGGIA.BsIsfLLtygZMbUfpINbgotYPqqrD;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x00025FD8 File Offset: 0x000241D8
		public DirectInputDeviceType deviceType
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return DirectInputDeviceType.Device;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return DirectInputDeviceType.Device;
				}
				if (this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA == null)
				{
					return DirectInputDeviceType.Device;
				}
				return (DirectInputDeviceType)this.IOCuFCInxQUSPnEUUoJEapqpeQjh.xoLyYITAbyERppnTcTiDSgRKdGGIA.OZZapMhlhfJRtEcokvdNbCQiScWH;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x00026034 File Offset: 0x00024234
		public int deviceSubtype
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return 0;
				}
				if (this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA == null)
				{
					return 0;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.xoLyYITAbyERppnTcTiDSgRKdGGIA.ZtkpnvDuAyfGfKSNYjmFfXOccEEr;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x00026090 File Offset: 0x00024290
		public int rawType
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return 0;
				}
				if (this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA == null)
				{
					return 0;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.xoLyYITAbyERppnTcTiDSgRKdGGIA.uYwWSVMebJalllBzGlkDchUWEmNZ;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x000260EC File Offset: 0x000242EC
		public bool isHumanInterfaceDevice
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return false;
				}
				return this.ydKedBcjXDZumCBcfwXHepYDkvoLA && base.enabled && this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA != null && this.IOCuFCInxQUSPnEUUoJEapqpeQjh.xoLyYITAbyERppnTcTiDSgRKdGGIA.BhYtFbkIcxwijrbaVdYSMwZOEcdY;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x00026148 File Offset: 0x00024348
		public DirectInputDeviceAxisMode axisMode
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return DirectInputDeviceAxisMode.Absolute;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return DirectInputDeviceAxisMode.Absolute;
				}
				return (DirectInputDeviceAxisMode)this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.fGNOQNBKbJKUhPARQjqxvGQqyDRT.GCQeaWCNuAmCjIAripMKrpcFtiyEB;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x00026198 File Offset: 0x00024398
		public int bufferSize
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return 0;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.fGNOQNBKbJKUhPARQjqxvGQqyDRT.vZOKuPFLwTaYhOmjtgcsecSbNiuU;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060006DE RID: 1758 RVA: 0x000261E8 File Offset: 0x000243E8
		public Guid classGuid
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return Guid.Empty;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return Guid.Empty;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.fGNOQNBKbJKUhPARQjqxvGQqyDRT.HVkaFVBKZcbtdlKCulHSSJpylmreb;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x00026240 File Offset: 0x00024440
		// (set) Token: 0x060006E0 RID: 1760 RVA: 0x00026290 File Offset: 0x00024490
		public int forceFeedbackGain
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return 0;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.fGNOQNBKbJKUhPARQjqxvGQqyDRT.KHogCqnanDoMtUzQanUpZbLCCBXF;
			}
			set
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return;
				}
				this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.fGNOQNBKbJKUhPARQjqxvGQqyDRT.KHogCqnanDoMtUzQanUpZbLCCBXF = value;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060006E1 RID: 1761 RVA: 0x000262E0 File Offset: 0x000244E0
		public string interfacePath
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return string.Empty;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return string.Empty;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.fGNOQNBKbJKUhPARQjqxvGQqyDRT.DtwCsaSUUekiyUMIbLVnHnMtvROk;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060006E2 RID: 1762 RVA: 0x00026338 File Offset: 0x00024538
		public int joystickId
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return 0;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.fGNOQNBKbJKUhPARQjqxvGQqyDRT.ktZXXPvdLDOAToJFoNWkhPbeIqgu;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x00026388 File Offset: 0x00024588
		public ushort productId
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return 0;
				}
				return (ushort)this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.fGNOQNBKbJKUhPARQjqxvGQqyDRT.MBPZXWqVFFCkMsOIPtanBEDElLBY;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060006E4 RID: 1764 RVA: 0x000263D8 File Offset: 0x000245D8
		public ushort vendorId
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return 0;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return 0;
				}
				return (ushort)this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.fGNOQNBKbJKUhPARQjqxvGQqyDRT.CjdcgwHeocGcDSePfNNxzYBvFqapA;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x00005E74 File Offset: 0x00004074
		string IHIDControllerExtension.manufacturer
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00005E7B File Offset: 0x0000407B
		internal override void tXsZHajUCQutjPkcjovksHiejjwU(UpdateLoopType A_1)
		{
			if (this.ydKedBcjXDZumCBcfwXHepYDkvoLA)
			{
				bool enabled = base.enabled;
			}
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00005E8C File Offset: 0x0000408C
		internal override void atNGJADuOtIoPJqyNCaiftNCxRKMb(IControllerExtensionSource A_1)
		{
			this.IOCuFCInxQUSPnEUUoJEapqpeQjh = A_1 as DirectInputControllerExtension.ZhcDjdLqgKPnMpHfUOUrTHHNgrwE;
			this.ydKedBcjXDZumCBcfwXHepYDkvoLA = this.IOCuFCInxQUSPnEUUoJEapqpeQjh != null;
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00005EA9 File Offset: 0x000040A9
		internal override Controller.Extension JPzwQMKjjZUEywqrqcrSBzcCsCjhA()
		{
			return new DirectInputControllerExtension(this);
		}

		// Token: 0x040007E4 RID: 2020
		private DirectInputControllerExtension.ZhcDjdLqgKPnMpHfUOUrTHHNgrwE IOCuFCInxQUSPnEUUoJEapqpeQjh;

		// Token: 0x040007E5 RID: 2021
		private bool ydKedBcjXDZumCBcfwXHepYDkvoLA;

		// Token: 0x020000CE RID: 206
		private class ZhcDjdLqgKPnMpHfUOUrTHHNgrwE : IControllerExtensionSource
		{
			// Token: 0x17000159 RID: 345
			// (get) Token: 0x060006E9 RID: 1769 RVA: 0x00005EB1 File Offset: 0x000040B1
			public yddwGWVyTZQqbsEZnaSatmDgbWDi xoLyYITAbyERppnTcTiDSgRKdGGIA
			{
				get
				{
					return this.qkNkKMpyTFADRbkmzhKQVGviJvrM;
				}
			}

			// Token: 0x1700015A RID: 346
			// (get) Token: 0x060006EA RID: 1770 RVA: 0x00005EB9 File Offset: 0x000040B9
			public FxLVYTyCURCrHWUkznVyLzMhKiPv NqhaIfBTdqnXNjEQHEXHFdvtsmSlA
			{
				get
				{
					return this.VvNVJwwcSEbGMetQNfdVgqMBSKtjA;
				}
			}

			// Token: 0x060006EB RID: 1771 RVA: 0x00005EC1 File Offset: 0x000040C1
			public ZhcDjdLqgKPnMpHfUOUrTHHNgrwE(yddwGWVyTZQqbsEZnaSatmDgbWDi A_1, FxLVYTyCURCrHWUkznVyLzMhKiPv A_2)
			{
				this.qkNkKMpyTFADRbkmzhKQVGviJvrM = A_1;
				this.VvNVJwwcSEbGMetQNfdVgqMBSKtjA = A_2;
			}

			// Token: 0x040007E6 RID: 2022
			private yddwGWVyTZQqbsEZnaSatmDgbWDi qkNkKMpyTFADRbkmzhKQVGviJvrM;

			// Token: 0x040007E7 RID: 2023
			private FxLVYTyCURCrHWUkznVyLzMhKiPv VvNVJwwcSEbGMetQNfdVgqMBSKtjA;
		}
	}
}
