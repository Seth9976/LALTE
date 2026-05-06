using System;
using Rewired.ControllerExtensions;
using Rewired.Interfaces;

namespace Rewired.Platforms.Windows.RawInput
{
	// Token: 0x020000B1 RID: 177
	public class RawInputControllerExtension : Controller.Extension, IHIDControllerExtension
	{
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x00005698 File Offset: 0x00003898
		private Joystick GYKIuQTjKNfHXEPpHFSFfXSEdPrdb
		{
			get
			{
				return base.GetController<Joystick>();
			}
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x000056A0 File Offset: 0x000038A0
		internal RawInputControllerExtension(uiXektCXvanvmoMBfYivkPWWXhLTA A_1)
			: base(new RawInputControllerExtension.kULFixbotyITqDDWLsXpCJYPMMCfb(A_1))
		{
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x000056AE File Offset: 0x000038AE
		private RawInputControllerExtension(RawInputControllerExtension A_1)
			: base(A_1)
		{
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x00020ED8 File Offset: 0x0001F0D8
		public IntPtr hidDeviceHandle
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return IntPtr.Zero;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return IntPtr.Zero;
				}
				if (this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA == null)
				{
					return IntPtr.Zero;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.WlfXrLoaKlfpKMVWKugHIHSMCuCl.IOXdXOJmgQOCQMNjehJHqkIeHTijA;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x00020F44 File Offset: 0x0001F144
		public IntPtr rawInputDeviceHandle
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return IntPtr.Zero;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return IntPtr.Zero;
				}
				if (this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA == null)
				{
					return IntPtr.Zero;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.ZxdiLQpDKhDFAZVyNKlAKOKCsbLX;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x00020FAC File Offset: 0x0001F1AC
		public string devicePath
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
				if (this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA == null)
				{
					return string.Empty;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.WlfXrLoaKlfpKMVWKugHIHSMCuCl.KgsvvAzMqRZFFqbgTXZycJzcYMGB;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x00021018 File Offset: 0x0001F218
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
				if (this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA == null)
				{
					return string.Empty;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.VdMGFabTykCobQiZWcidgCWddSkNA;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x00021080 File Offset: 0x0001F280
		public string manufacturer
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
				if (this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA == null)
				{
					return string.Empty;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.EIdAMTkNcryTIFLRNtlXlkFKoESo;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x000210E8 File Offset: 0x0001F2E8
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
				if (this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA == null)
				{
					return 0;
				}
				return (ushort)this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.CjdcgwHeocGcDSePfNNxzYBvFqapA;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x00021144 File Offset: 0x0001F344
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
				if (this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA == null)
				{
					return 0;
				}
				return (ushort)this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.MBPZXWqVFFCkMsOIPtanBEDElLBY;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x000211A0 File Offset: 0x0001F3A0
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
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.abTrfCCKHfVNZPmhsASGYIQPGgoC;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x00021208 File Offset: 0x0001F408
		public bool isBluetoothDevice
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return false;
				}
				return this.ydKedBcjXDZumCBcfwXHepYDkvoLA && base.enabled && this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA != null && this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.vcZuztSPdZUEcboSZeJAgUBCRaBqA;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x00021264 File Offset: 0x0001F464
		public string bluetoothDeviceName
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
				if (this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA == null)
				{
					return string.Empty;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.TrCusDKGGhQuVZJIEObrBtXOmBRN;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x000212CC File Offset: 0x0001F4CC
		public int hubId
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return -1;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return -1;
				}
				if (this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA == null)
				{
					return -1;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.uVvpFXlEesgKigxcGWTXAWcmmQpH;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x00021328 File Offset: 0x0001F528
		public int portId
		{
			get
			{
				if (ReInput._id != this._reInputId)
				{
					ReInput.CheckInitialized(this._reInputId);
					return -1;
				}
				if (!this.ydKedBcjXDZumCBcfwXHepYDkvoLA || !base.enabled)
				{
					return -1;
				}
				if (this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA == null)
				{
					return -1;
				}
				return this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.YrkbCsYzUFblNQPcrfHEJQkccKZab;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x00021384 File Offset: 0x0001F584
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
				return (ushort)this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.WlfXrLoaKlfpKMVWKugHIHSMCuCl.XZfzKHaEUWDGejPVqVBtAGugtiqUA.ZTAGFhJoZuNNthNBKlmMlKYMYTVtA;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x000213E8 File Offset: 0x0001F5E8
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
				return (ushort)this.IOCuFCInxQUSPnEUUoJEapqpeQjh.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA.WlfXrLoaKlfpKMVWKugHIHSMCuCl.XZfzKHaEUWDGejPVqVBtAGugtiqUA.BsIsfLLtygZMbUfpINbgotYPqqrD;
			}
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x000056B7 File Offset: 0x000038B7
		internal override void tXsZHajUCQutjPkcjovksHiejjwU(UpdateLoopType A_1)
		{
			if (this.ydKedBcjXDZumCBcfwXHepYDkvoLA)
			{
				bool enabled = base.enabled;
			}
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x000056C8 File Offset: 0x000038C8
		internal override void atNGJADuOtIoPJqyNCaiftNCxRKMb(IControllerExtensionSource A_1)
		{
			this.IOCuFCInxQUSPnEUUoJEapqpeQjh = A_1 as RawInputControllerExtension.kULFixbotyITqDDWLsXpCJYPMMCfb;
			this.ydKedBcjXDZumCBcfwXHepYDkvoLA = this.IOCuFCInxQUSPnEUUoJEapqpeQjh != null;
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x000056E5 File Offset: 0x000038E5
		internal override Controller.Extension JPzwQMKjjZUEywqrqcrSBzcCsCjhA()
		{
			return new RawInputControllerExtension(this);
		}

		// Token: 0x0400072B RID: 1835
		private RawInputControllerExtension.kULFixbotyITqDDWLsXpCJYPMMCfb IOCuFCInxQUSPnEUUoJEapqpeQjh;

		// Token: 0x0400072C RID: 1836
		private bool ydKedBcjXDZumCBcfwXHepYDkvoLA;

		// Token: 0x020000B2 RID: 178
		private class kULFixbotyITqDDWLsXpCJYPMMCfb : IControllerExtensionSource
		{
			// Token: 0x1700011C RID: 284
			// (get) Token: 0x060005DD RID: 1501 RVA: 0x000056ED File Offset: 0x000038ED
			public uiXektCXvanvmoMBfYivkPWWXhLTA NqhaIfBTdqnXNjEQHEXHFdvtsmSlA
			{
				get
				{
					return this.VvNVJwwcSEbGMetQNfdVgqMBSKtjA;
				}
			}

			// Token: 0x060005DE RID: 1502 RVA: 0x000056F5 File Offset: 0x000038F5
			public kULFixbotyITqDDWLsXpCJYPMMCfb(uiXektCXvanvmoMBfYivkPWWXhLTA A_1)
			{
				this.VvNVJwwcSEbGMetQNfdVgqMBSKtjA = A_1;
			}

			// Token: 0x0400072D RID: 1837
			private uiXektCXvanvmoMBfYivkPWWXhLTA VvNVJwwcSEbGMetQNfdVgqMBSKtjA;
		}
	}
}
