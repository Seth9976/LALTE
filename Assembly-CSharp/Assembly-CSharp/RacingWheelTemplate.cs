using System;

namespace Rewired
{
	// Token: 0x020001BB RID: 443
	public sealed class RacingWheelTemplate : ControllerTemplate, IRacingWheelTemplate, IControllerTemplate
	{
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06001824 RID: 6180 RVA: 0x000D9391 File Offset: 0x000D7591
		IControllerTemplateAxis IRacingWheelTemplate.wheel
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(0);
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06001825 RID: 6181 RVA: 0x000D939A File Offset: 0x000D759A
		IControllerTemplateAxis IRacingWheelTemplate.accelerator
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(1);
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06001826 RID: 6182 RVA: 0x000D93A3 File Offset: 0x000D75A3
		IControllerTemplateAxis IRacingWheelTemplate.brake
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(2);
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06001827 RID: 6183 RVA: 0x000D93AC File Offset: 0x000D75AC
		IControllerTemplateAxis IRacingWheelTemplate.clutch
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(3);
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06001828 RID: 6184 RVA: 0x000D93B5 File Offset: 0x000D75B5
		IControllerTemplateButton IRacingWheelTemplate.shiftDown
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(4);
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06001829 RID: 6185 RVA: 0x000D93BE File Offset: 0x000D75BE
		IControllerTemplateButton IRacingWheelTemplate.shiftUp
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(5);
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600182A RID: 6186 RVA: 0x000D93C7 File Offset: 0x000D75C7
		IControllerTemplateButton IRacingWheelTemplate.wheelButton1
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(6);
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x0600182B RID: 6187 RVA: 0x000D93D0 File Offset: 0x000D75D0
		IControllerTemplateButton IRacingWheelTemplate.wheelButton2
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(7);
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x0600182C RID: 6188 RVA: 0x000D93D9 File Offset: 0x000D75D9
		IControllerTemplateButton IRacingWheelTemplate.wheelButton3
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(8);
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600182D RID: 6189 RVA: 0x000D93E2 File Offset: 0x000D75E2
		IControllerTemplateButton IRacingWheelTemplate.wheelButton4
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(9);
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600182E RID: 6190 RVA: 0x000D93EC File Offset: 0x000D75EC
		IControllerTemplateButton IRacingWheelTemplate.wheelButton5
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(10);
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600182F RID: 6191 RVA: 0x000D93F6 File Offset: 0x000D75F6
		IControllerTemplateButton IRacingWheelTemplate.wheelButton6
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(11);
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06001830 RID: 6192 RVA: 0x000D9400 File Offset: 0x000D7600
		IControllerTemplateButton IRacingWheelTemplate.wheelButton7
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(12);
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06001831 RID: 6193 RVA: 0x000D940A File Offset: 0x000D760A
		IControllerTemplateButton IRacingWheelTemplate.wheelButton8
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(13);
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06001832 RID: 6194 RVA: 0x000D9414 File Offset: 0x000D7614
		IControllerTemplateButton IRacingWheelTemplate.wheelButton9
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(14);
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06001833 RID: 6195 RVA: 0x000D941E File Offset: 0x000D761E
		IControllerTemplateButton IRacingWheelTemplate.wheelButton10
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(15);
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06001834 RID: 6196 RVA: 0x000D9428 File Offset: 0x000D7628
		IControllerTemplateButton IRacingWheelTemplate.consoleButton1
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(16);
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06001835 RID: 6197 RVA: 0x000D9432 File Offset: 0x000D7632
		IControllerTemplateButton IRacingWheelTemplate.consoleButton2
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(17);
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06001836 RID: 6198 RVA: 0x000D943C File Offset: 0x000D763C
		IControllerTemplateButton IRacingWheelTemplate.consoleButton3
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(18);
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06001837 RID: 6199 RVA: 0x000D9446 File Offset: 0x000D7646
		IControllerTemplateButton IRacingWheelTemplate.consoleButton4
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(19);
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06001838 RID: 6200 RVA: 0x000D9450 File Offset: 0x000D7650
		IControllerTemplateButton IRacingWheelTemplate.consoleButton5
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(20);
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06001839 RID: 6201 RVA: 0x000D945A File Offset: 0x000D765A
		IControllerTemplateButton IRacingWheelTemplate.consoleButton6
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(21);
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600183A RID: 6202 RVA: 0x000D9464 File Offset: 0x000D7664
		IControllerTemplateButton IRacingWheelTemplate.consoleButton7
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(22);
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600183B RID: 6203 RVA: 0x000D946E File Offset: 0x000D766E
		IControllerTemplateButton IRacingWheelTemplate.consoleButton8
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(23);
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600183C RID: 6204 RVA: 0x000D9478 File Offset: 0x000D7678
		IControllerTemplateButton IRacingWheelTemplate.consoleButton9
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(24);
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600183D RID: 6205 RVA: 0x000D9482 File Offset: 0x000D7682
		IControllerTemplateButton IRacingWheelTemplate.consoleButton10
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(25);
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600183E RID: 6206 RVA: 0x000D948C File Offset: 0x000D768C
		IControllerTemplateButton IRacingWheelTemplate.shifter1
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(26);
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600183F RID: 6207 RVA: 0x000D9496 File Offset: 0x000D7696
		IControllerTemplateButton IRacingWheelTemplate.shifter2
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(27);
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06001840 RID: 6208 RVA: 0x000D94A0 File Offset: 0x000D76A0
		IControllerTemplateButton IRacingWheelTemplate.shifter3
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(28);
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06001841 RID: 6209 RVA: 0x000D94AA File Offset: 0x000D76AA
		IControllerTemplateButton IRacingWheelTemplate.shifter4
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(29);
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06001842 RID: 6210 RVA: 0x000D94B4 File Offset: 0x000D76B4
		IControllerTemplateButton IRacingWheelTemplate.shifter5
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(30);
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06001843 RID: 6211 RVA: 0x000D94BE File Offset: 0x000D76BE
		IControllerTemplateButton IRacingWheelTemplate.shifter6
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(31);
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06001844 RID: 6212 RVA: 0x000D94C8 File Offset: 0x000D76C8
		IControllerTemplateButton IRacingWheelTemplate.shifter7
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(32);
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06001845 RID: 6213 RVA: 0x000D94D2 File Offset: 0x000D76D2
		IControllerTemplateButton IRacingWheelTemplate.shifter8
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(33);
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06001846 RID: 6214 RVA: 0x000D94DC File Offset: 0x000D76DC
		IControllerTemplateButton IRacingWheelTemplate.shifter9
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(34);
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06001847 RID: 6215 RVA: 0x000D94E6 File Offset: 0x000D76E6
		IControllerTemplateButton IRacingWheelTemplate.shifter10
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(35);
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06001848 RID: 6216 RVA: 0x000D94F0 File Offset: 0x000D76F0
		IControllerTemplateButton IRacingWheelTemplate.reverseGear
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(44);
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06001849 RID: 6217 RVA: 0x000D94FA File Offset: 0x000D76FA
		IControllerTemplateButton IRacingWheelTemplate.select
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(36);
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600184A RID: 6218 RVA: 0x000D9504 File Offset: 0x000D7704
		IControllerTemplateButton IRacingWheelTemplate.start
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(37);
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600184B RID: 6219 RVA: 0x000D950E File Offset: 0x000D770E
		IControllerTemplateButton IRacingWheelTemplate.systemButton
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(38);
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600184C RID: 6220 RVA: 0x000D9518 File Offset: 0x000D7718
		IControllerTemplateButton IRacingWheelTemplate.horn
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(43);
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600184D RID: 6221 RVA: 0x000D9522 File Offset: 0x000D7722
		IControllerTemplateDPad IRacingWheelTemplate.dPad
		{
			get
			{
				return base.GetElement<IControllerTemplateDPad>(45);
			}
		}

		// Token: 0x0600184E RID: 6222 RVA: 0x000D952C File Offset: 0x000D772C
		public RacingWheelTemplate(object payload)
			: base(payload)
		{
		}

		// Token: 0x04001CFD RID: 7421
		public static readonly Guid typeGuid = new Guid("104e31d8-9115-4dd5-a398-2e54d35e6c83");

		// Token: 0x04001CFE RID: 7422
		public const int elementId_wheel = 0;

		// Token: 0x04001CFF RID: 7423
		public const int elementId_accelerator = 1;

		// Token: 0x04001D00 RID: 7424
		public const int elementId_brake = 2;

		// Token: 0x04001D01 RID: 7425
		public const int elementId_clutch = 3;

		// Token: 0x04001D02 RID: 7426
		public const int elementId_shiftDown = 4;

		// Token: 0x04001D03 RID: 7427
		public const int elementId_shiftUp = 5;

		// Token: 0x04001D04 RID: 7428
		public const int elementId_wheelButton1 = 6;

		// Token: 0x04001D05 RID: 7429
		public const int elementId_wheelButton2 = 7;

		// Token: 0x04001D06 RID: 7430
		public const int elementId_wheelButton3 = 8;

		// Token: 0x04001D07 RID: 7431
		public const int elementId_wheelButton4 = 9;

		// Token: 0x04001D08 RID: 7432
		public const int elementId_wheelButton5 = 10;

		// Token: 0x04001D09 RID: 7433
		public const int elementId_wheelButton6 = 11;

		// Token: 0x04001D0A RID: 7434
		public const int elementId_wheelButton7 = 12;

		// Token: 0x04001D0B RID: 7435
		public const int elementId_wheelButton8 = 13;

		// Token: 0x04001D0C RID: 7436
		public const int elementId_wheelButton9 = 14;

		// Token: 0x04001D0D RID: 7437
		public const int elementId_wheelButton10 = 15;

		// Token: 0x04001D0E RID: 7438
		public const int elementId_consoleButton1 = 16;

		// Token: 0x04001D0F RID: 7439
		public const int elementId_consoleButton2 = 17;

		// Token: 0x04001D10 RID: 7440
		public const int elementId_consoleButton3 = 18;

		// Token: 0x04001D11 RID: 7441
		public const int elementId_consoleButton4 = 19;

		// Token: 0x04001D12 RID: 7442
		public const int elementId_consoleButton5 = 20;

		// Token: 0x04001D13 RID: 7443
		public const int elementId_consoleButton6 = 21;

		// Token: 0x04001D14 RID: 7444
		public const int elementId_consoleButton7 = 22;

		// Token: 0x04001D15 RID: 7445
		public const int elementId_consoleButton8 = 23;

		// Token: 0x04001D16 RID: 7446
		public const int elementId_consoleButton9 = 24;

		// Token: 0x04001D17 RID: 7447
		public const int elementId_consoleButton10 = 25;

		// Token: 0x04001D18 RID: 7448
		public const int elementId_shifter1 = 26;

		// Token: 0x04001D19 RID: 7449
		public const int elementId_shifter2 = 27;

		// Token: 0x04001D1A RID: 7450
		public const int elementId_shifter3 = 28;

		// Token: 0x04001D1B RID: 7451
		public const int elementId_shifter4 = 29;

		// Token: 0x04001D1C RID: 7452
		public const int elementId_shifter5 = 30;

		// Token: 0x04001D1D RID: 7453
		public const int elementId_shifter6 = 31;

		// Token: 0x04001D1E RID: 7454
		public const int elementId_shifter7 = 32;

		// Token: 0x04001D1F RID: 7455
		public const int elementId_shifter8 = 33;

		// Token: 0x04001D20 RID: 7456
		public const int elementId_shifter9 = 34;

		// Token: 0x04001D21 RID: 7457
		public const int elementId_shifter10 = 35;

		// Token: 0x04001D22 RID: 7458
		public const int elementId_reverseGear = 44;

		// Token: 0x04001D23 RID: 7459
		public const int elementId_select = 36;

		// Token: 0x04001D24 RID: 7460
		public const int elementId_start = 37;

		// Token: 0x04001D25 RID: 7461
		public const int elementId_systemButton = 38;

		// Token: 0x04001D26 RID: 7462
		public const int elementId_horn = 43;

		// Token: 0x04001D27 RID: 7463
		public const int elementId_dPadUp = 39;

		// Token: 0x04001D28 RID: 7464
		public const int elementId_dPadRight = 40;

		// Token: 0x04001D29 RID: 7465
		public const int elementId_dPadDown = 41;

		// Token: 0x04001D2A RID: 7466
		public const int elementId_dPadLeft = 42;

		// Token: 0x04001D2B RID: 7467
		public const int elementId_dPad = 45;
	}
}
