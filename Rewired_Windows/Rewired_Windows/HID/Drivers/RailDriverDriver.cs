using System;
using Rewired.ControllerExtensions;
using Rewired.Utils.Classes.Data;

namespace Rewired.HID.Drivers
{
	// Token: 0x020002D7 RID: 727
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal class RailDriverDriver : HIDDeviceDriver, IDisposable, IHIDControllerExtension, IControllerDriver, IDriver_RailDriver
	{
		// Token: 0x1700036F RID: 879
		// (get) Token: 0x0600157D RID: 5501 RVA: 0x0000DC3D File Offset: 0x0000BE3D
		// (set) Token: 0x0600157E RID: 5502 RVA: 0x0000DC45 File Offset: 0x0000BE45
		public bool SpeakerEnabled
		{
			get
			{
				return this.KPqGxJoPZsAosQraXdgkXkqGeURg;
			}
			set
			{
				this.KPqGxJoPZsAosQraXdgkXkqGeURg = value;
				this.NjuNrRGwaVQrbiqVSfBdidpWnHrUA(RailDriverDriver.BHcrFfEKAkGBEkdeBnpbXQGrRZVHA.Speaker, bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Synchronous);
			}
		}

		// Token: 0x0600157F RID: 5503 RVA: 0x0000DC57 File Offset: 0x0000BE57
		public void SetLEDDisplay(int digitIndex, byte digitBitValues)
		{
			if (digitIndex < 0 || digitIndex >= 3)
			{
				return;
			}
			this.razHhPUNgRcHQkuYJNIIbSEGhIPG[digitIndex] = digitBitValues;
			this.NjuNrRGwaVQrbiqVSfBdidpWnHrUA(RailDriverDriver.BHcrFfEKAkGBEkdeBnpbXQGrRZVHA.LED, bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Synchronous);
		}

		// Token: 0x06001580 RID: 5504 RVA: 0x0000DC74 File Offset: 0x0000BE74
		public void SetLEDDisplay(byte digit1BitValues, byte digit2BitValues, byte digit3BitValues)
		{
			this.razHhPUNgRcHQkuYJNIIbSEGhIPG[0] = digit1BitValues;
			this.razHhPUNgRcHQkuYJNIIbSEGhIPG[1] = digit2BitValues;
			this.razHhPUNgRcHQkuYJNIIbSEGhIPG[2] = digit3BitValues;
			this.NjuNrRGwaVQrbiqVSfBdidpWnHrUA(RailDriverDriver.BHcrFfEKAkGBEkdeBnpbXQGrRZVHA.LED, bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Synchronous);
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06001581 RID: 5505 RVA: 0x0000DC9A File Offset: 0x0000BE9A
		ushort IHIDControllerExtension.vendorId
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.vendorId;
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06001582 RID: 5506 RVA: 0x0000DCA7 File Offset: 0x0000BEA7
		ushort IHIDControllerExtension.productId
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.productId;
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06001583 RID: 5507 RVA: 0x0000DCB4 File Offset: 0x0000BEB4
		string IHIDControllerExtension.productName
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.productName;
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06001584 RID: 5508 RVA: 0x0000DCC1 File Offset: 0x0000BEC1
		string IHIDControllerExtension.manufacturer
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.manufacturer;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06001585 RID: 5509 RVA: 0x0000DCCE File Offset: 0x0000BECE
		ushort IHIDControllerExtension.usagePage
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.usagePage;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06001586 RID: 5510 RVA: 0x0000DCDB File Offset: 0x0000BEDB
		ushort IHIDControllerExtension.usage
		{
			get
			{
				return this.XUhdQQyVbUkxgURHXODvbNskDGgK.usage;
			}
		}

		// Token: 0x06001587 RID: 5511 RVA: 0x0003F4A0 File Offset: 0x0003D6A0
		public RailDriverDriver(HIDDeviceDriver.InitArgs A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("initArgs");
			}
			this.iuzhZXVciVCdTYFgjQLFpFFhNilq = A_1.hidDevice;
			this.XUhdQQyVbUkxgURHXODvbNskDGgK = this.iuzhZXVciVCdTYFgjQLFpFFhNilq.properties;
			this.zUAjwYyBztAZZkoXXqqoxqMuaUUp = new NativeBuffer(15);
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb = new NativeBuffer(9);
			this.nyanlHpXCMYyVICbSYEGOwBJyjOA = new YiAVkYfVaWwdVWmgPHVsvhMHnzrB(this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Pointer, this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Length, 9);
			this.buttons = new nLOPZBhaSIJrpeFrhJLpgMohlJfT[50];
			for (int i = 0; i < 50; i++)
			{
				this.buttons[i] = new nLOPZBhaSIJrpeFrhJLpgMohlJfT(0, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 9,
					usage = (ushort)i
				});
			}
			this.axes = new GSGocHntCvWIJrRQErqtaZTnJWMU[]
			{
				new GSGocHntCvWIJrRQErqtaZTnJWMU(0, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 1,
					usage = 48,
					dataIndex = 1,
					bitSize = 8,
					logicalMin = 0,
					logicalMax = 255,
					physicalMin = 0,
					physicalMax = 0,
					units = 0U,
					unitsExp = 0U
				}, false, 127),
				new GSGocHntCvWIJrRQErqtaZTnJWMU(0, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 1,
					usage = 49,
					dataIndex = 2,
					bitSize = 8,
					logicalMin = 0,
					logicalMax = 255,
					physicalMin = 0,
					physicalMax = 0,
					units = 0U,
					unitsExp = 0U
				}, false, 127),
				new GSGocHntCvWIJrRQErqtaZTnJWMU(0, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 1,
					usage = 49,
					dataIndex = 3,
					bitSize = 8,
					logicalMin = 0,
					logicalMax = 255,
					physicalMin = 0,
					physicalMax = 0,
					units = 0U,
					unitsExp = 0U
				}, false, 127),
				new GSGocHntCvWIJrRQErqtaZTnJWMU(0, new naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo
				{
					usagePage = 1,
					usage = 50,
					dataIndex = 4,
					bitSize = 8,
					logicalMin = 0,
					logicalMax = 255,
					physicalMin = 0,
					physicalMax = 0,
					units = 0U,
					unitsExp = 0U
				}, false, 127)
			};
		}

		// Token: 0x06001588 RID: 5512 RVA: 0x00002987 File Offset: 0x00000B87
		public override void Update(UpdateLoopType updateLoop)
		{
		}

		// Token: 0x06001589 RID: 5513 RVA: 0x0003F6E0 File Offset: 0x0003D8E0
		public override bool ParseInputReport(IntPtr inputReportPtr, int inputReportLength, double timestamp)
		{
			if (inputReportPtr == IntPtr.Zero)
			{
				return false;
			}
			if (inputReportLength < this.zUAjwYyBztAZZkoXXqqoxqMuaUUp.Length)
			{
				return false;
			}
			this.zUAjwYyBztAZZkoXXqqoxqMuaUUp.Write(inputReportPtr, inputReportLength, this.zUAjwYyBztAZZkoXXqqoxqMuaUUp.Length, 0, 0);
			this.kPgCAIisZCleKjytYcMeUvQgXrdL(this.zUAjwYyBztAZZkoXXqqoxqMuaUUp, timestamp);
			naSilbgWWWNxaYcuzKEMBztgnQAf[] axes = this.axes;
			this.OFmCPdfzcEKkOwSVPjpxAGJFxZYpB(axes, this.zUAjwYyBztAZZkoXXqqoxqMuaUUp, timestamp);
			return true;
		}

		// Token: 0x0600158A RID: 5514 RVA: 0x0000DCE8 File Offset: 0x0000BEE8
		public override Controller.Extension CreateControllerExtension()
		{
			return new RailDriverExtension(this);
		}

		// Token: 0x0600158B RID: 5515 RVA: 0x0000DCF0 File Offset: 0x0000BEF0
		private bool NjuNrRGwaVQrbiqVSfBdidpWnHrUA(RailDriverDriver.BHcrFfEKAkGBEkdeBnpbXQGrRZVHA A_1, bqbqgMtLvTiZIvoyOANqWGQrBfqHA A_2)
		{
			this.cpoYPrvylHWXEyiBkiJyuIeuuzjE(A_1);
			return this.XRUpiIwOYIDNLHGUvKnYinLCIbfBA(A_2);
		}

		// Token: 0x0600158C RID: 5516 RVA: 0x0003F74C File Offset: 0x0003D94C
		private void cpoYPrvylHWXEyiBkiJyuIeuuzjE(RailDriverDriver.BHcrFfEKAkGBEkdeBnpbXQGrRZVHA A_1)
		{
			if (A_1 == RailDriverDriver.BHcrFfEKAkGBEkdeBnpbXQGrRZVHA.Speaker)
			{
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Clear();
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[1] = 133;
				this.eZzbmajcLAtAnwXkPOduLbglPAHFb[7] = (this.KPqGxJoPZsAosQraXdgkXkqGeURg ? 1 : 0);
				return;
			}
			if (A_1 != RailDriverDriver.BHcrFfEKAkGBEkdeBnpbXQGrRZVHA.LED)
			{
				throw new NotImplementedException();
			}
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Clear();
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb[1] = 134;
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb[2] = this.razHhPUNgRcHQkuYJNIIbSEGhIPG[0];
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb[3] = this.razHhPUNgRcHQkuYJNIIbSEGhIPG[1];
			this.eZzbmajcLAtAnwXkPOduLbglPAHFb[4] = this.razHhPUNgRcHQkuYJNIIbSEGhIPG[2];
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x0000DD00 File Offset: 0x0000BF00
		private bool XRUpiIwOYIDNLHGUvKnYinLCIbfBA(bqbqgMtLvTiZIvoyOANqWGQrBfqHA A_1)
		{
			if (A_1 == bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Synchronous)
			{
				return this.iuzhZXVciVCdTYFgjQLFpFFhNilq.WriteSync(this.nyanlHpXCMYyVICbSYEGOwBJyjOA, 0);
			}
			if (A_1 == bqbqgMtLvTiZIvoyOANqWGQrBfqHA.Asynchronous)
			{
				this.iuzhZXVciVCdTYFgjQLFpFFhNilq.WriteAsync(this.nyanlHpXCMYyVICbSYEGOwBJyjOA, 1000);
				return true;
			}
			throw new NotImplementedException();
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x0003F7F8 File Offset: 0x0003D9F8
		private void kPgCAIisZCleKjytYcMeUvQgXrdL(NativeBuffer A_1, double A_2)
		{
			for (int i = 0; i < 6; i++)
			{
				byte b = A_1[8 + i];
				int num = i * 8;
				for (int j = 0; j < 8; j++)
				{
					int num2 = num + j;
					if (num2 >= 44)
					{
						break;
					}
					this.buttons[num2].JiXeOTirxUnOTGpLhmgjbwTByaxqc(((int)b & (1 << j)) != 0, A_2);
				}
			}
			byte b2 = A_1[6];
			this.buttons[44].JiXeOTirxUnOTGpLhmgjbwTByaxqc(b2 < 95, A_2);
			this.buttons[45].JiXeOTirxUnOTGpLhmgjbwTByaxqc(b2 >= 95 && b2 < 161, A_2);
			this.buttons[46].JiXeOTirxUnOTGpLhmgjbwTByaxqc(b2 >= 161, A_2);
			b2 = A_1[7];
			this.buttons[47].JiXeOTirxUnOTGpLhmgjbwTByaxqc(b2 < 95, A_2);
			this.buttons[48].JiXeOTirxUnOTGpLhmgjbwTByaxqc(b2 >= 95 && b2 < 161, A_2);
			this.buttons[49].JiXeOTirxUnOTGpLhmgjbwTByaxqc(b2 >= 161, A_2);
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x0003ACF8 File Offset: 0x00038EF8
		private void OFmCPdfzcEKkOwSVPjpxAGJFxZYpB(naSilbgWWWNxaYcuzKEMBztgnQAf[] A_1, NativeBuffer A_2, double A_3)
		{
			for (int i = 0; i < A_1.Length; i++)
			{
				A_1[i].CwNzGKiwukgOrPrCcBDTwrHkfBDu(A_2, A_3);
			}
		}

		// Token: 0x06001590 RID: 5520 RVA: 0x0003B5B0 File Offset: 0x000397B0
		~RailDriverDriver()
		{
			this.Dispose(false);
		}

		// Token: 0x06001591 RID: 5521 RVA: 0x0000DD39 File Offset: 0x0000BF39
		protected override void Dispose(bool disposing)
		{
			if (base.disposed)
			{
				return;
			}
			base.Dispose(disposing);
			if (disposing)
			{
				if (this.zUAjwYyBztAZZkoXXqqoxqMuaUUp != null)
				{
					this.zUAjwYyBztAZZkoXXqqoxqMuaUUp.Dispose();
				}
				if (this.eZzbmajcLAtAnwXkPOduLbglPAHFb != null)
				{
					this.eZzbmajcLAtAnwXkPOduLbglPAHFb.Dispose();
				}
			}
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x0000DD74 File Offset: 0x0000BF74
		public static bool Matches(int vid, int pid)
		{
			return 1523 == vid && 210 == pid;
		}

		// Token: 0x04003041 RID: 12353
		private const int THFcTpgKGBkpEHXBFvMSOCjGcJLJb = 1523;

		// Token: 0x04003042 RID: 12354
		private const int NAabNfeKbpvFPbDqUXqSHbnrmHqA = 210;

		// Token: 0x04003043 RID: 12355
		private const int jVqJLsYShZYVfJhTCNvOVFZJFOuG = 50;

		// Token: 0x04003044 RID: 12356
		private const int rKEZhHCoCgzKeOiFkjkPHIvbomhX = 44;

		// Token: 0x04003045 RID: 12357
		private const int pAkepWyViZrbVYPYQjOrwmfDeuKH = 6;

		// Token: 0x04003046 RID: 12358
		private const int NeFhaxHCpcmpzbKZIqYdQNXPuOjOA = 44;

		// Token: 0x04003047 RID: 12359
		private const int KosLimfLORSKZUDsYOPJSyNWoYKq = 45;

		// Token: 0x04003048 RID: 12360
		private const int BSQQzfixINwoiblMvjuoBxLqiCZSA = 46;

		// Token: 0x04003049 RID: 12361
		private const int KMitoHPIgzFmcbsXyzVILXDxAHioA = 47;

		// Token: 0x0400304A RID: 12362
		private const int znpLuHLenBkiWqACFqrrWPYGzcjt = 48;

		// Token: 0x0400304B RID: 12363
		private const int IKlbAPDpXgKGskukIyHhRrbZJyAgA = 49;

		// Token: 0x0400304C RID: 12364
		private const int XXmGtZgAjzLawdJBpBeOFcXClICsB = 0;

		// Token: 0x0400304D RID: 12365
		private const int WrbnnlenmxuxKpeLtZDeaMpfkStv = 15;

		// Token: 0x0400304E RID: 12366
		private const int PaQgYNbmlapyWmuGHOimlnzjxHil = 9;

		// Token: 0x0400304F RID: 12367
		private const int GiQcgKsAcpcsinfHlFXRFRcakCmwA = 1;

		// Token: 0x04003050 RID: 12368
		private const int RgRBIRjFhdofSDVlcbqiNJtuJPWKc = 2;

		// Token: 0x04003051 RID: 12369
		private const int povjojMYCcrZaChjbzhUQsQowFBH = 3;

		// Token: 0x04003052 RID: 12370
		private const int IbDygBcMyiQtNMsYxLtCRxEVmnSE = 4;

		// Token: 0x04003053 RID: 12371
		private const int hEwdaSaNXxYzfEqNweLvGdpApIe = 5;

		// Token: 0x04003054 RID: 12372
		private const int PQhjVGJHwbzOVIApXHdfpMedDrMbA = 6;

		// Token: 0x04003055 RID: 12373
		private const int kqpGzThuhnMPYMvQXhkbqpWKeUdDb = 7;

		// Token: 0x04003056 RID: 12374
		private const int EuytemoKeYikMBQPVvbnCTfZyRdx = 8;

		// Token: 0x04003057 RID: 12375
		private const int UmkUpRhVVdkseHWwxcoYphBLWQCD = 14;

		// Token: 0x04003058 RID: 12376
		private const int AVBDghwYQBkEUunITxleKMzVNyxb = 3;

		// Token: 0x04003059 RID: 12377
		private const int DpzxwyFjsSihBjIJNJZEbEfjDgEG = 7;

		// Token: 0x0400305A RID: 12378
		private readonly NativeBuffer zUAjwYyBztAZZkoXXqqoxqMuaUUp;

		// Token: 0x0400305B RID: 12379
		private readonly NativeBuffer eZzbmajcLAtAnwXkPOduLbglPAHFb;

		// Token: 0x0400305C RID: 12380
		private bool KPqGxJoPZsAosQraXdgkXkqGeURg;

		// Token: 0x0400305D RID: 12381
		private byte[] razHhPUNgRcHQkuYJNIIbSEGhIPG = new byte[3];

		// Token: 0x0400305E RID: 12382
		private readonly HIDDeviceDriver.IHIDDevice iuzhZXVciVCdTYFgjQLFpFFhNilq;

		// Token: 0x0400305F RID: 12383
		private readonly HIDDeviceDriver.HIDProperties XUhdQQyVbUkxgURHXODvbNskDGgK;

		// Token: 0x04003060 RID: 12384
		private readonly YiAVkYfVaWwdVWmgPHVsvhMHnzrB nyanlHpXCMYyVICbSYEGOwBJyjOA;

		// Token: 0x020002D8 RID: 728
		private enum BHcrFfEKAkGBEkdeBnpbXQGrRZVHA
		{
			// Token: 0x04003062 RID: 12386
			Speaker,
			// Token: 0x04003063 RID: 12387
			LED
		}
	}
}
