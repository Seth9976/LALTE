using System;

namespace Rewired
{
	// Token: 0x020001BD RID: 445
	public sealed class FlightYokeTemplate : ControllerTemplate, IFlightYokeTemplate, IControllerTemplate
	{
		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060018AA RID: 6314 RVA: 0x000D9939 File Offset: 0x000D7B39
		IControllerTemplateButton IFlightYokeTemplate.leftPaddle
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(59);
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060018AB RID: 6315 RVA: 0x000D9943 File Offset: 0x000D7B43
		IControllerTemplateButton IFlightYokeTemplate.rightPaddle
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(60);
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060018AC RID: 6316 RVA: 0x000D994D File Offset: 0x000D7B4D
		IControllerTemplateButton IFlightYokeTemplate.leftGripButton1
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(7);
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060018AD RID: 6317 RVA: 0x000D9956 File Offset: 0x000D7B56
		IControllerTemplateButton IFlightYokeTemplate.leftGripButton2
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(8);
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060018AE RID: 6318 RVA: 0x000D995F File Offset: 0x000D7B5F
		IControllerTemplateButton IFlightYokeTemplate.leftGripButton3
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(9);
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060018AF RID: 6319 RVA: 0x000D9969 File Offset: 0x000D7B69
		IControllerTemplateButton IFlightYokeTemplate.leftGripButton4
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(10);
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060018B0 RID: 6320 RVA: 0x000D9973 File Offset: 0x000D7B73
		IControllerTemplateButton IFlightYokeTemplate.leftGripButton5
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(11);
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060018B1 RID: 6321 RVA: 0x000D997D File Offset: 0x000D7B7D
		IControllerTemplateButton IFlightYokeTemplate.leftGripButton6
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(12);
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060018B2 RID: 6322 RVA: 0x000D9987 File Offset: 0x000D7B87
		IControllerTemplateButton IFlightYokeTemplate.rightGripButton1
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(13);
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060018B3 RID: 6323 RVA: 0x000D9991 File Offset: 0x000D7B91
		IControllerTemplateButton IFlightYokeTemplate.rightGripButton2
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(14);
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060018B4 RID: 6324 RVA: 0x000D999B File Offset: 0x000D7B9B
		IControllerTemplateButton IFlightYokeTemplate.rightGripButton3
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(15);
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060018B5 RID: 6325 RVA: 0x000D99A5 File Offset: 0x000D7BA5
		IControllerTemplateButton IFlightYokeTemplate.rightGripButton4
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(16);
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060018B6 RID: 6326 RVA: 0x000D99AF File Offset: 0x000D7BAF
		IControllerTemplateButton IFlightYokeTemplate.rightGripButton5
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(17);
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060018B7 RID: 6327 RVA: 0x000D99B9 File Offset: 0x000D7BB9
		IControllerTemplateButton IFlightYokeTemplate.rightGripButton6
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(18);
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060018B8 RID: 6328 RVA: 0x000D99C3 File Offset: 0x000D7BC3
		IControllerTemplateButton IFlightYokeTemplate.centerButton1
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(19);
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060018B9 RID: 6329 RVA: 0x000D99CD File Offset: 0x000D7BCD
		IControllerTemplateButton IFlightYokeTemplate.centerButton2
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(20);
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060018BA RID: 6330 RVA: 0x000D99D7 File Offset: 0x000D7BD7
		IControllerTemplateButton IFlightYokeTemplate.centerButton3
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(21);
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060018BB RID: 6331 RVA: 0x000D99E1 File Offset: 0x000D7BE1
		IControllerTemplateButton IFlightYokeTemplate.centerButton4
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(22);
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060018BC RID: 6332 RVA: 0x000D99EB File Offset: 0x000D7BEB
		IControllerTemplateButton IFlightYokeTemplate.centerButton5
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(23);
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060018BD RID: 6333 RVA: 0x000D99F5 File Offset: 0x000D7BF5
		IControllerTemplateButton IFlightYokeTemplate.centerButton6
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(24);
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060018BE RID: 6334 RVA: 0x000D99FF File Offset: 0x000D7BFF
		IControllerTemplateButton IFlightYokeTemplate.centerButton7
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(25);
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060018BF RID: 6335 RVA: 0x000D9A09 File Offset: 0x000D7C09
		IControllerTemplateButton IFlightYokeTemplate.centerButton8
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(26);
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060018C0 RID: 6336 RVA: 0x000D9A13 File Offset: 0x000D7C13
		IControllerTemplateButton IFlightYokeTemplate.wheel1Up
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(53);
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060018C1 RID: 6337 RVA: 0x000D9A1D File Offset: 0x000D7C1D
		IControllerTemplateButton IFlightYokeTemplate.wheel1Down
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(54);
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060018C2 RID: 6338 RVA: 0x000D9A27 File Offset: 0x000D7C27
		IControllerTemplateButton IFlightYokeTemplate.wheel1Press
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(55);
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060018C3 RID: 6339 RVA: 0x000D9A31 File Offset: 0x000D7C31
		IControllerTemplateButton IFlightYokeTemplate.wheel2Up
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(56);
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x060018C4 RID: 6340 RVA: 0x000D9A3B File Offset: 0x000D7C3B
		IControllerTemplateButton IFlightYokeTemplate.wheel2Down
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(57);
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x060018C5 RID: 6341 RVA: 0x000D9A45 File Offset: 0x000D7C45
		IControllerTemplateButton IFlightYokeTemplate.wheel2Press
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(58);
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x060018C6 RID: 6342 RVA: 0x000D9A4F File Offset: 0x000D7C4F
		IControllerTemplateButton IFlightYokeTemplate.consoleButton1
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(43);
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x060018C7 RID: 6343 RVA: 0x000D9A59 File Offset: 0x000D7C59
		IControllerTemplateButton IFlightYokeTemplate.consoleButton2
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(44);
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x060018C8 RID: 6344 RVA: 0x000D9A63 File Offset: 0x000D7C63
		IControllerTemplateButton IFlightYokeTemplate.consoleButton3
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(45);
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x060018C9 RID: 6345 RVA: 0x000D9A6D File Offset: 0x000D7C6D
		IControllerTemplateButton IFlightYokeTemplate.consoleButton4
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(46);
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x060018CA RID: 6346 RVA: 0x000D9A77 File Offset: 0x000D7C77
		IControllerTemplateButton IFlightYokeTemplate.consoleButton5
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(47);
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x060018CB RID: 6347 RVA: 0x000D9A81 File Offset: 0x000D7C81
		IControllerTemplateButton IFlightYokeTemplate.consoleButton6
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(48);
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x060018CC RID: 6348 RVA: 0x000D9A8B File Offset: 0x000D7C8B
		IControllerTemplateButton IFlightYokeTemplate.consoleButton7
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(49);
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x060018CD RID: 6349 RVA: 0x000D9A95 File Offset: 0x000D7C95
		IControllerTemplateButton IFlightYokeTemplate.consoleButton8
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(50);
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x060018CE RID: 6350 RVA: 0x000D9A9F File Offset: 0x000D7C9F
		IControllerTemplateButton IFlightYokeTemplate.consoleButton9
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(51);
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060018CF RID: 6351 RVA: 0x000D9AA9 File Offset: 0x000D7CA9
		IControllerTemplateButton IFlightYokeTemplate.consoleButton10
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(52);
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x060018D0 RID: 6352 RVA: 0x000D9AB3 File Offset: 0x000D7CB3
		IControllerTemplateButton IFlightYokeTemplate.mode1
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(61);
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060018D1 RID: 6353 RVA: 0x000D9ABD File Offset: 0x000D7CBD
		IControllerTemplateButton IFlightYokeTemplate.mode2
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(62);
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060018D2 RID: 6354 RVA: 0x000D9AC7 File Offset: 0x000D7CC7
		IControllerTemplateButton IFlightYokeTemplate.mode3
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(63);
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060018D3 RID: 6355 RVA: 0x000D9AD1 File Offset: 0x000D7CD1
		IControllerTemplateYoke IFlightYokeTemplate.yoke
		{
			get
			{
				return base.GetElement<IControllerTemplateYoke>(69);
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060018D4 RID: 6356 RVA: 0x000D9ADB File Offset: 0x000D7CDB
		IControllerTemplateThrottle IFlightYokeTemplate.lever1
		{
			get
			{
				return base.GetElement<IControllerTemplateThrottle>(70);
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060018D5 RID: 6357 RVA: 0x000D9AE5 File Offset: 0x000D7CE5
		IControllerTemplateThrottle IFlightYokeTemplate.lever2
		{
			get
			{
				return base.GetElement<IControllerTemplateThrottle>(71);
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060018D6 RID: 6358 RVA: 0x000D9AEF File Offset: 0x000D7CEF
		IControllerTemplateThrottle IFlightYokeTemplate.lever3
		{
			get
			{
				return base.GetElement<IControllerTemplateThrottle>(72);
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060018D7 RID: 6359 RVA: 0x000D9AF9 File Offset: 0x000D7CF9
		IControllerTemplateThrottle IFlightYokeTemplate.lever4
		{
			get
			{
				return base.GetElement<IControllerTemplateThrottle>(73);
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060018D8 RID: 6360 RVA: 0x000D9B03 File Offset: 0x000D7D03
		IControllerTemplateThrottle IFlightYokeTemplate.lever5
		{
			get
			{
				return base.GetElement<IControllerTemplateThrottle>(74);
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060018D9 RID: 6361 RVA: 0x000D9B0D File Offset: 0x000D7D0D
		IControllerTemplateHat IFlightYokeTemplate.leftGripHat
		{
			get
			{
				return base.GetElement<IControllerTemplateHat>(75);
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060018DA RID: 6362 RVA: 0x000D9B17 File Offset: 0x000D7D17
		IControllerTemplateHat IFlightYokeTemplate.rightGripHat
		{
			get
			{
				return base.GetElement<IControllerTemplateHat>(76);
			}
		}

		// Token: 0x060018DB RID: 6363 RVA: 0x000D9B21 File Offset: 0x000D7D21
		public FlightYokeTemplate(object payload)
			: base(payload)
		{
		}

		// Token: 0x04001DD5 RID: 7637
		public static readonly Guid typeGuid = new Guid("f311fa16-0ccc-41c0-ac4b-50f7100bb8ff");

		// Token: 0x04001DD6 RID: 7638
		public const int elementId_rotateYoke = 0;

		// Token: 0x04001DD7 RID: 7639
		public const int elementId_yokeZ = 1;

		// Token: 0x04001DD8 RID: 7640
		public const int elementId_leftPaddle = 59;

		// Token: 0x04001DD9 RID: 7641
		public const int elementId_rightPaddle = 60;

		// Token: 0x04001DDA RID: 7642
		public const int elementId_lever1Axis = 2;

		// Token: 0x04001DDB RID: 7643
		public const int elementId_lever1MinDetent = 64;

		// Token: 0x04001DDC RID: 7644
		public const int elementId_lever2Axis = 3;

		// Token: 0x04001DDD RID: 7645
		public const int elementId_lever2MinDetent = 65;

		// Token: 0x04001DDE RID: 7646
		public const int elementId_lever3Axis = 4;

		// Token: 0x04001DDF RID: 7647
		public const int elementId_lever3MinDetent = 66;

		// Token: 0x04001DE0 RID: 7648
		public const int elementId_lever4Axis = 5;

		// Token: 0x04001DE1 RID: 7649
		public const int elementId_lever4MinDetent = 67;

		// Token: 0x04001DE2 RID: 7650
		public const int elementId_lever5Axis = 6;

		// Token: 0x04001DE3 RID: 7651
		public const int elementId_lever5MinDetent = 68;

		// Token: 0x04001DE4 RID: 7652
		public const int elementId_leftGripButton1 = 7;

		// Token: 0x04001DE5 RID: 7653
		public const int elementId_leftGripButton2 = 8;

		// Token: 0x04001DE6 RID: 7654
		public const int elementId_leftGripButton3 = 9;

		// Token: 0x04001DE7 RID: 7655
		public const int elementId_leftGripButton4 = 10;

		// Token: 0x04001DE8 RID: 7656
		public const int elementId_leftGripButton5 = 11;

		// Token: 0x04001DE9 RID: 7657
		public const int elementId_leftGripButton6 = 12;

		// Token: 0x04001DEA RID: 7658
		public const int elementId_rightGripButton1 = 13;

		// Token: 0x04001DEB RID: 7659
		public const int elementId_rightGripButton2 = 14;

		// Token: 0x04001DEC RID: 7660
		public const int elementId_rightGripButton3 = 15;

		// Token: 0x04001DED RID: 7661
		public const int elementId_rightGripButton4 = 16;

		// Token: 0x04001DEE RID: 7662
		public const int elementId_rightGripButton5 = 17;

		// Token: 0x04001DEF RID: 7663
		public const int elementId_rightGripButton6 = 18;

		// Token: 0x04001DF0 RID: 7664
		public const int elementId_centerButton1 = 19;

		// Token: 0x04001DF1 RID: 7665
		public const int elementId_centerButton2 = 20;

		// Token: 0x04001DF2 RID: 7666
		public const int elementId_centerButton3 = 21;

		// Token: 0x04001DF3 RID: 7667
		public const int elementId_centerButton4 = 22;

		// Token: 0x04001DF4 RID: 7668
		public const int elementId_centerButton5 = 23;

		// Token: 0x04001DF5 RID: 7669
		public const int elementId_centerButton6 = 24;

		// Token: 0x04001DF6 RID: 7670
		public const int elementId_centerButton7 = 25;

		// Token: 0x04001DF7 RID: 7671
		public const int elementId_centerButton8 = 26;

		// Token: 0x04001DF8 RID: 7672
		public const int elementId_wheel1Up = 53;

		// Token: 0x04001DF9 RID: 7673
		public const int elementId_wheel1Down = 54;

		// Token: 0x04001DFA RID: 7674
		public const int elementId_wheel1Press = 55;

		// Token: 0x04001DFB RID: 7675
		public const int elementId_wheel2Up = 56;

		// Token: 0x04001DFC RID: 7676
		public const int elementId_wheel2Down = 57;

		// Token: 0x04001DFD RID: 7677
		public const int elementId_wheel2Press = 58;

		// Token: 0x04001DFE RID: 7678
		public const int elementId_leftGripHatUp = 27;

		// Token: 0x04001DFF RID: 7679
		public const int elementId_leftGripHatUpRight = 28;

		// Token: 0x04001E00 RID: 7680
		public const int elementId_leftGripHatRight = 29;

		// Token: 0x04001E01 RID: 7681
		public const int elementId_leftGripHatDownRight = 30;

		// Token: 0x04001E02 RID: 7682
		public const int elementId_leftGripHatDown = 31;

		// Token: 0x04001E03 RID: 7683
		public const int elementId_leftGripHatDownLeft = 32;

		// Token: 0x04001E04 RID: 7684
		public const int elementId_leftGripHatLeft = 33;

		// Token: 0x04001E05 RID: 7685
		public const int elementId_leftGripHatUpLeft = 34;

		// Token: 0x04001E06 RID: 7686
		public const int elementId_rightGripHatUp = 35;

		// Token: 0x04001E07 RID: 7687
		public const int elementId_rightGripHatUpRight = 36;

		// Token: 0x04001E08 RID: 7688
		public const int elementId_rightGripHatRight = 37;

		// Token: 0x04001E09 RID: 7689
		public const int elementId_rightGripHatDownRight = 38;

		// Token: 0x04001E0A RID: 7690
		public const int elementId_rightGripHatDown = 39;

		// Token: 0x04001E0B RID: 7691
		public const int elementId_rightGripHatDownLeft = 40;

		// Token: 0x04001E0C RID: 7692
		public const int elementId_rightGripHatLeft = 41;

		// Token: 0x04001E0D RID: 7693
		public const int elementId_rightGripHatUpLeft = 42;

		// Token: 0x04001E0E RID: 7694
		public const int elementId_consoleButton1 = 43;

		// Token: 0x04001E0F RID: 7695
		public const int elementId_consoleButton2 = 44;

		// Token: 0x04001E10 RID: 7696
		public const int elementId_consoleButton3 = 45;

		// Token: 0x04001E11 RID: 7697
		public const int elementId_consoleButton4 = 46;

		// Token: 0x04001E12 RID: 7698
		public const int elementId_consoleButton5 = 47;

		// Token: 0x04001E13 RID: 7699
		public const int elementId_consoleButton6 = 48;

		// Token: 0x04001E14 RID: 7700
		public const int elementId_consoleButton7 = 49;

		// Token: 0x04001E15 RID: 7701
		public const int elementId_consoleButton8 = 50;

		// Token: 0x04001E16 RID: 7702
		public const int elementId_consoleButton9 = 51;

		// Token: 0x04001E17 RID: 7703
		public const int elementId_consoleButton10 = 52;

		// Token: 0x04001E18 RID: 7704
		public const int elementId_mode1 = 61;

		// Token: 0x04001E19 RID: 7705
		public const int elementId_mode2 = 62;

		// Token: 0x04001E1A RID: 7706
		public const int elementId_mode3 = 63;

		// Token: 0x04001E1B RID: 7707
		public const int elementId_yoke = 69;

		// Token: 0x04001E1C RID: 7708
		public const int elementId_lever1 = 70;

		// Token: 0x04001E1D RID: 7709
		public const int elementId_lever2 = 71;

		// Token: 0x04001E1E RID: 7710
		public const int elementId_lever3 = 72;

		// Token: 0x04001E1F RID: 7711
		public const int elementId_lever4 = 73;

		// Token: 0x04001E20 RID: 7712
		public const int elementId_lever5 = 74;

		// Token: 0x04001E21 RID: 7713
		public const int elementId_leftGripHat = 75;

		// Token: 0x04001E22 RID: 7714
		public const int elementId_rightGripHat = 76;
	}
}
