using System;

namespace Rewired
{
	// Token: 0x020001BF RID: 447
	public sealed class SixDofControllerTemplate : ControllerTemplate, ISixDofControllerTemplate, IControllerTemplate
	{
		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060018E2 RID: 6370 RVA: 0x000D9B70 File Offset: 0x000D7D70
		IControllerTemplateAxis ISixDofControllerTemplate.extraAxis1
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(8);
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060018E3 RID: 6371 RVA: 0x000D9B79 File Offset: 0x000D7D79
		IControllerTemplateAxis ISixDofControllerTemplate.extraAxis2
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(9);
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060018E4 RID: 6372 RVA: 0x000D9B83 File Offset: 0x000D7D83
		IControllerTemplateAxis ISixDofControllerTemplate.extraAxis3
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(10);
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060018E5 RID: 6373 RVA: 0x000D9B8D File Offset: 0x000D7D8D
		IControllerTemplateAxis ISixDofControllerTemplate.extraAxis4
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(11);
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060018E6 RID: 6374 RVA: 0x000D9B97 File Offset: 0x000D7D97
		IControllerTemplateButton ISixDofControllerTemplate.button1
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(12);
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060018E7 RID: 6375 RVA: 0x000D9BA1 File Offset: 0x000D7DA1
		IControllerTemplateButton ISixDofControllerTemplate.button2
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(13);
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060018E8 RID: 6376 RVA: 0x000D9BAB File Offset: 0x000D7DAB
		IControllerTemplateButton ISixDofControllerTemplate.button3
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(14);
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060018E9 RID: 6377 RVA: 0x000D9BB5 File Offset: 0x000D7DB5
		IControllerTemplateButton ISixDofControllerTemplate.button4
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(15);
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060018EA RID: 6378 RVA: 0x000D9BBF File Offset: 0x000D7DBF
		IControllerTemplateButton ISixDofControllerTemplate.button5
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(16);
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060018EB RID: 6379 RVA: 0x000D9BC9 File Offset: 0x000D7DC9
		IControllerTemplateButton ISixDofControllerTemplate.button6
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(17);
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060018EC RID: 6380 RVA: 0x000D9BD3 File Offset: 0x000D7DD3
		IControllerTemplateButton ISixDofControllerTemplate.button7
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(18);
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060018ED RID: 6381 RVA: 0x000D9BDD File Offset: 0x000D7DDD
		IControllerTemplateButton ISixDofControllerTemplate.button8
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(19);
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060018EE RID: 6382 RVA: 0x000D9BE7 File Offset: 0x000D7DE7
		IControllerTemplateButton ISixDofControllerTemplate.button9
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(20);
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060018EF RID: 6383 RVA: 0x000D9BF1 File Offset: 0x000D7DF1
		IControllerTemplateButton ISixDofControllerTemplate.button10
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(21);
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060018F0 RID: 6384 RVA: 0x000D9BFB File Offset: 0x000D7DFB
		IControllerTemplateButton ISixDofControllerTemplate.button11
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(22);
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060018F1 RID: 6385 RVA: 0x000D9C05 File Offset: 0x000D7E05
		IControllerTemplateButton ISixDofControllerTemplate.button12
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(23);
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060018F2 RID: 6386 RVA: 0x000D9C0F File Offset: 0x000D7E0F
		IControllerTemplateButton ISixDofControllerTemplate.button13
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(24);
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060018F3 RID: 6387 RVA: 0x000D9C19 File Offset: 0x000D7E19
		IControllerTemplateButton ISixDofControllerTemplate.button14
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(25);
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060018F4 RID: 6388 RVA: 0x000D9C23 File Offset: 0x000D7E23
		IControllerTemplateButton ISixDofControllerTemplate.button15
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(26);
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060018F5 RID: 6389 RVA: 0x000D9C2D File Offset: 0x000D7E2D
		IControllerTemplateButton ISixDofControllerTemplate.button16
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(27);
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060018F6 RID: 6390 RVA: 0x000D9C37 File Offset: 0x000D7E37
		IControllerTemplateButton ISixDofControllerTemplate.button17
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(28);
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060018F7 RID: 6391 RVA: 0x000D9C41 File Offset: 0x000D7E41
		IControllerTemplateButton ISixDofControllerTemplate.button18
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(29);
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060018F8 RID: 6392 RVA: 0x000D9C4B File Offset: 0x000D7E4B
		IControllerTemplateButton ISixDofControllerTemplate.button19
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(30);
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060018F9 RID: 6393 RVA: 0x000D9C55 File Offset: 0x000D7E55
		IControllerTemplateButton ISixDofControllerTemplate.button20
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(31);
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060018FA RID: 6394 RVA: 0x000D9C5F File Offset: 0x000D7E5F
		IControllerTemplateButton ISixDofControllerTemplate.button21
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(55);
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060018FB RID: 6395 RVA: 0x000D9C69 File Offset: 0x000D7E69
		IControllerTemplateButton ISixDofControllerTemplate.button22
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(56);
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060018FC RID: 6396 RVA: 0x000D9C73 File Offset: 0x000D7E73
		IControllerTemplateButton ISixDofControllerTemplate.button23
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(57);
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060018FD RID: 6397 RVA: 0x000D9C7D File Offset: 0x000D7E7D
		IControllerTemplateButton ISixDofControllerTemplate.button24
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(58);
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060018FE RID: 6398 RVA: 0x000D9C87 File Offset: 0x000D7E87
		IControllerTemplateButton ISixDofControllerTemplate.button25
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(59);
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060018FF RID: 6399 RVA: 0x000D9C91 File Offset: 0x000D7E91
		IControllerTemplateButton ISixDofControllerTemplate.button26
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(60);
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06001900 RID: 6400 RVA: 0x000D9C9B File Offset: 0x000D7E9B
		IControllerTemplateButton ISixDofControllerTemplate.button27
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(61);
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06001901 RID: 6401 RVA: 0x000D9CA5 File Offset: 0x000D7EA5
		IControllerTemplateButton ISixDofControllerTemplate.button28
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(62);
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06001902 RID: 6402 RVA: 0x000D9CAF File Offset: 0x000D7EAF
		IControllerTemplateButton ISixDofControllerTemplate.button29
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(63);
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06001903 RID: 6403 RVA: 0x000D9CB9 File Offset: 0x000D7EB9
		IControllerTemplateButton ISixDofControllerTemplate.button30
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(64);
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06001904 RID: 6404 RVA: 0x000D9CC3 File Offset: 0x000D7EC3
		IControllerTemplateButton ISixDofControllerTemplate.button31
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(65);
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06001905 RID: 6405 RVA: 0x000D9CCD File Offset: 0x000D7ECD
		IControllerTemplateButton ISixDofControllerTemplate.button32
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(66);
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06001906 RID: 6406 RVA: 0x000D9CD7 File Offset: 0x000D7ED7
		IControllerTemplateHat ISixDofControllerTemplate.hat1
		{
			get
			{
				return base.GetElement<IControllerTemplateHat>(48);
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06001907 RID: 6407 RVA: 0x000D9CE1 File Offset: 0x000D7EE1
		IControllerTemplateHat ISixDofControllerTemplate.hat2
		{
			get
			{
				return base.GetElement<IControllerTemplateHat>(49);
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06001908 RID: 6408 RVA: 0x000D9CEB File Offset: 0x000D7EEB
		IControllerTemplateThrottle ISixDofControllerTemplate.throttle1
		{
			get
			{
				return base.GetElement<IControllerTemplateThrottle>(52);
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06001909 RID: 6409 RVA: 0x000D9CF5 File Offset: 0x000D7EF5
		IControllerTemplateThrottle ISixDofControllerTemplate.throttle2
		{
			get
			{
				return base.GetElement<IControllerTemplateThrottle>(53);
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x0600190A RID: 6410 RVA: 0x000D9CFF File Offset: 0x000D7EFF
		IControllerTemplateStick6D ISixDofControllerTemplate.stick
		{
			get
			{
				return base.GetElement<IControllerTemplateStick6D>(54);
			}
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x000D9D09 File Offset: 0x000D7F09
		public SixDofControllerTemplate(object payload)
			: base(payload)
		{
		}

		// Token: 0x04001E27 RID: 7719
		public static readonly Guid typeGuid = new Guid("2599beb3-522b-43dd-a4ef-93fd60e5eafa");

		// Token: 0x04001E28 RID: 7720
		public const int elementId_positionX = 1;

		// Token: 0x04001E29 RID: 7721
		public const int elementId_positionY = 2;

		// Token: 0x04001E2A RID: 7722
		public const int elementId_positionZ = 0;

		// Token: 0x04001E2B RID: 7723
		public const int elementId_rotationX = 3;

		// Token: 0x04001E2C RID: 7724
		public const int elementId_rotationY = 5;

		// Token: 0x04001E2D RID: 7725
		public const int elementId_rotationZ = 4;

		// Token: 0x04001E2E RID: 7726
		public const int elementId_throttle1Axis = 6;

		// Token: 0x04001E2F RID: 7727
		public const int elementId_throttle1MinDetent = 50;

		// Token: 0x04001E30 RID: 7728
		public const int elementId_throttle2Axis = 7;

		// Token: 0x04001E31 RID: 7729
		public const int elementId_throttle2MinDetent = 51;

		// Token: 0x04001E32 RID: 7730
		public const int elementId_extraAxis1 = 8;

		// Token: 0x04001E33 RID: 7731
		public const int elementId_extraAxis2 = 9;

		// Token: 0x04001E34 RID: 7732
		public const int elementId_extraAxis3 = 10;

		// Token: 0x04001E35 RID: 7733
		public const int elementId_extraAxis4 = 11;

		// Token: 0x04001E36 RID: 7734
		public const int elementId_button1 = 12;

		// Token: 0x04001E37 RID: 7735
		public const int elementId_button2 = 13;

		// Token: 0x04001E38 RID: 7736
		public const int elementId_button3 = 14;

		// Token: 0x04001E39 RID: 7737
		public const int elementId_button4 = 15;

		// Token: 0x04001E3A RID: 7738
		public const int elementId_button5 = 16;

		// Token: 0x04001E3B RID: 7739
		public const int elementId_button6 = 17;

		// Token: 0x04001E3C RID: 7740
		public const int elementId_button7 = 18;

		// Token: 0x04001E3D RID: 7741
		public const int elementId_button8 = 19;

		// Token: 0x04001E3E RID: 7742
		public const int elementId_button9 = 20;

		// Token: 0x04001E3F RID: 7743
		public const int elementId_button10 = 21;

		// Token: 0x04001E40 RID: 7744
		public const int elementId_button11 = 22;

		// Token: 0x04001E41 RID: 7745
		public const int elementId_button12 = 23;

		// Token: 0x04001E42 RID: 7746
		public const int elementId_button13 = 24;

		// Token: 0x04001E43 RID: 7747
		public const int elementId_button14 = 25;

		// Token: 0x04001E44 RID: 7748
		public const int elementId_button15 = 26;

		// Token: 0x04001E45 RID: 7749
		public const int elementId_button16 = 27;

		// Token: 0x04001E46 RID: 7750
		public const int elementId_button17 = 28;

		// Token: 0x04001E47 RID: 7751
		public const int elementId_button18 = 29;

		// Token: 0x04001E48 RID: 7752
		public const int elementId_button19 = 30;

		// Token: 0x04001E49 RID: 7753
		public const int elementId_button20 = 31;

		// Token: 0x04001E4A RID: 7754
		public const int elementId_button21 = 55;

		// Token: 0x04001E4B RID: 7755
		public const int elementId_button22 = 56;

		// Token: 0x04001E4C RID: 7756
		public const int elementId_button23 = 57;

		// Token: 0x04001E4D RID: 7757
		public const int elementId_button24 = 58;

		// Token: 0x04001E4E RID: 7758
		public const int elementId_button25 = 59;

		// Token: 0x04001E4F RID: 7759
		public const int elementId_button26 = 60;

		// Token: 0x04001E50 RID: 7760
		public const int elementId_button27 = 61;

		// Token: 0x04001E51 RID: 7761
		public const int elementId_button28 = 62;

		// Token: 0x04001E52 RID: 7762
		public const int elementId_button29 = 63;

		// Token: 0x04001E53 RID: 7763
		public const int elementId_button30 = 64;

		// Token: 0x04001E54 RID: 7764
		public const int elementId_button31 = 65;

		// Token: 0x04001E55 RID: 7765
		public const int elementId_button32 = 66;

		// Token: 0x04001E56 RID: 7766
		public const int elementId_hat1Up = 32;

		// Token: 0x04001E57 RID: 7767
		public const int elementId_hat1UpRight = 33;

		// Token: 0x04001E58 RID: 7768
		public const int elementId_hat1Right = 34;

		// Token: 0x04001E59 RID: 7769
		public const int elementId_hat1DownRight = 35;

		// Token: 0x04001E5A RID: 7770
		public const int elementId_hat1Down = 36;

		// Token: 0x04001E5B RID: 7771
		public const int elementId_hat1DownLeft = 37;

		// Token: 0x04001E5C RID: 7772
		public const int elementId_hat1Left = 38;

		// Token: 0x04001E5D RID: 7773
		public const int elementId_hat1UpLeft = 39;

		// Token: 0x04001E5E RID: 7774
		public const int elementId_hat2Up = 40;

		// Token: 0x04001E5F RID: 7775
		public const int elementId_hat2UpRight = 41;

		// Token: 0x04001E60 RID: 7776
		public const int elementId_hat2Right = 42;

		// Token: 0x04001E61 RID: 7777
		public const int elementId_hat2DownRight = 43;

		// Token: 0x04001E62 RID: 7778
		public const int elementId_hat2Down = 44;

		// Token: 0x04001E63 RID: 7779
		public const int elementId_hat2DownLeft = 45;

		// Token: 0x04001E64 RID: 7780
		public const int elementId_hat2Left = 46;

		// Token: 0x04001E65 RID: 7781
		public const int elementId_hat2UpLeft = 47;

		// Token: 0x04001E66 RID: 7782
		public const int elementId_hat1 = 48;

		// Token: 0x04001E67 RID: 7783
		public const int elementId_hat2 = 49;

		// Token: 0x04001E68 RID: 7784
		public const int elementId_throttle1 = 52;

		// Token: 0x04001E69 RID: 7785
		public const int elementId_throttle2 = 53;

		// Token: 0x04001E6A RID: 7786
		public const int elementId_stick = 54;
	}
}
