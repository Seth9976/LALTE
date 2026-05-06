using System;

namespace Rewired
{
	// Token: 0x020001BC RID: 444
	public sealed class HOTASTemplate : ControllerTemplate, IHOTASTemplate, IControllerTemplate
	{
		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06001850 RID: 6224 RVA: 0x000D9546 File Offset: 0x000D7746
		IControllerTemplateButton IHOTASTemplate.stickTrigger
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(3);
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06001851 RID: 6225 RVA: 0x000D954F File Offset: 0x000D774F
		IControllerTemplateButton IHOTASTemplate.stickTriggerStage2
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(4);
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06001852 RID: 6226 RVA: 0x000D9558 File Offset: 0x000D7758
		IControllerTemplateButton IHOTASTemplate.stickPinkyButton
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(5);
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06001853 RID: 6227 RVA: 0x000D9561 File Offset: 0x000D7761
		IControllerTemplateButton IHOTASTemplate.stickPinkyTrigger
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(154);
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06001854 RID: 6228 RVA: 0x000D956E File Offset: 0x000D776E
		IControllerTemplateButton IHOTASTemplate.stickButton1
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(6);
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06001855 RID: 6229 RVA: 0x000D9577 File Offset: 0x000D7777
		IControllerTemplateButton IHOTASTemplate.stickButton2
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(7);
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06001856 RID: 6230 RVA: 0x000D9580 File Offset: 0x000D7780
		IControllerTemplateButton IHOTASTemplate.stickButton3
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(8);
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06001857 RID: 6231 RVA: 0x000D9589 File Offset: 0x000D7789
		IControllerTemplateButton IHOTASTemplate.stickButton4
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(9);
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06001858 RID: 6232 RVA: 0x000D9593 File Offset: 0x000D7793
		IControllerTemplateButton IHOTASTemplate.stickButton5
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(10);
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06001859 RID: 6233 RVA: 0x000D959D File Offset: 0x000D779D
		IControllerTemplateButton IHOTASTemplate.stickButton6
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(11);
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600185A RID: 6234 RVA: 0x000D95A7 File Offset: 0x000D77A7
		IControllerTemplateButton IHOTASTemplate.stickButton7
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(12);
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600185B RID: 6235 RVA: 0x000D95B1 File Offset: 0x000D77B1
		IControllerTemplateButton IHOTASTemplate.stickButton8
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(13);
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600185C RID: 6236 RVA: 0x000D95BB File Offset: 0x000D77BB
		IControllerTemplateButton IHOTASTemplate.stickButton9
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(14);
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600185D RID: 6237 RVA: 0x000D95C5 File Offset: 0x000D77C5
		IControllerTemplateButton IHOTASTemplate.stickButton10
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(15);
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600185E RID: 6238 RVA: 0x000D95CF File Offset: 0x000D77CF
		IControllerTemplateButton IHOTASTemplate.stickBaseButton1
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(18);
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600185F RID: 6239 RVA: 0x000D95D9 File Offset: 0x000D77D9
		IControllerTemplateButton IHOTASTemplate.stickBaseButton2
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(19);
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06001860 RID: 6240 RVA: 0x000D95E3 File Offset: 0x000D77E3
		IControllerTemplateButton IHOTASTemplate.stickBaseButton3
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(20);
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06001861 RID: 6241 RVA: 0x000D95ED File Offset: 0x000D77ED
		IControllerTemplateButton IHOTASTemplate.stickBaseButton4
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(21);
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06001862 RID: 6242 RVA: 0x000D95F7 File Offset: 0x000D77F7
		IControllerTemplateButton IHOTASTemplate.stickBaseButton5
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(22);
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06001863 RID: 6243 RVA: 0x000D9601 File Offset: 0x000D7801
		IControllerTemplateButton IHOTASTemplate.stickBaseButton6
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(23);
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06001864 RID: 6244 RVA: 0x000D960B File Offset: 0x000D780B
		IControllerTemplateButton IHOTASTemplate.stickBaseButton7
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(24);
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06001865 RID: 6245 RVA: 0x000D9615 File Offset: 0x000D7815
		IControllerTemplateButton IHOTASTemplate.stickBaseButton8
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(25);
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06001866 RID: 6246 RVA: 0x000D961F File Offset: 0x000D781F
		IControllerTemplateButton IHOTASTemplate.stickBaseButton9
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(26);
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06001867 RID: 6247 RVA: 0x000D9629 File Offset: 0x000D7829
		IControllerTemplateButton IHOTASTemplate.stickBaseButton10
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(27);
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06001868 RID: 6248 RVA: 0x000D9633 File Offset: 0x000D7833
		IControllerTemplateButton IHOTASTemplate.stickBaseButton11
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(161);
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06001869 RID: 6249 RVA: 0x000D9640 File Offset: 0x000D7840
		IControllerTemplateButton IHOTASTemplate.stickBaseButton12
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(162);
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600186A RID: 6250 RVA: 0x000D964D File Offset: 0x000D784D
		IControllerTemplateButton IHOTASTemplate.mode1
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(44);
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600186B RID: 6251 RVA: 0x000D9657 File Offset: 0x000D7857
		IControllerTemplateButton IHOTASTemplate.mode2
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(45);
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600186C RID: 6252 RVA: 0x000D9661 File Offset: 0x000D7861
		IControllerTemplateButton IHOTASTemplate.mode3
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(46);
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600186D RID: 6253 RVA: 0x000D966B File Offset: 0x000D786B
		IControllerTemplateButton IHOTASTemplate.throttleButton1
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(50);
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600186E RID: 6254 RVA: 0x000D9675 File Offset: 0x000D7875
		IControllerTemplateButton IHOTASTemplate.throttleButton2
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(51);
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600186F RID: 6255 RVA: 0x000D967F File Offset: 0x000D787F
		IControllerTemplateButton IHOTASTemplate.throttleButton3
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(52);
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06001870 RID: 6256 RVA: 0x000D9689 File Offset: 0x000D7889
		IControllerTemplateButton IHOTASTemplate.throttleButton4
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(53);
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06001871 RID: 6257 RVA: 0x000D9693 File Offset: 0x000D7893
		IControllerTemplateButton IHOTASTemplate.throttleButton5
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(54);
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06001872 RID: 6258 RVA: 0x000D969D File Offset: 0x000D789D
		IControllerTemplateButton IHOTASTemplate.throttleButton6
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(55);
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06001873 RID: 6259 RVA: 0x000D96A7 File Offset: 0x000D78A7
		IControllerTemplateButton IHOTASTemplate.throttleButton7
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(56);
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06001874 RID: 6260 RVA: 0x000D96B1 File Offset: 0x000D78B1
		IControllerTemplateButton IHOTASTemplate.throttleButton8
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(57);
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06001875 RID: 6261 RVA: 0x000D96BB File Offset: 0x000D78BB
		IControllerTemplateButton IHOTASTemplate.throttleButton9
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(58);
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06001876 RID: 6262 RVA: 0x000D96C5 File Offset: 0x000D78C5
		IControllerTemplateButton IHOTASTemplate.throttleButton10
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(59);
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06001877 RID: 6263 RVA: 0x000D96CF File Offset: 0x000D78CF
		IControllerTemplateButton IHOTASTemplate.throttleBaseButton1
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(60);
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06001878 RID: 6264 RVA: 0x000D96D9 File Offset: 0x000D78D9
		IControllerTemplateButton IHOTASTemplate.throttleBaseButton2
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(61);
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06001879 RID: 6265 RVA: 0x000D96E3 File Offset: 0x000D78E3
		IControllerTemplateButton IHOTASTemplate.throttleBaseButton3
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(62);
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600187A RID: 6266 RVA: 0x000D96ED File Offset: 0x000D78ED
		IControllerTemplateButton IHOTASTemplate.throttleBaseButton4
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(63);
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600187B RID: 6267 RVA: 0x000D96F7 File Offset: 0x000D78F7
		IControllerTemplateButton IHOTASTemplate.throttleBaseButton5
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(64);
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x0600187C RID: 6268 RVA: 0x000D9701 File Offset: 0x000D7901
		IControllerTemplateButton IHOTASTemplate.throttleBaseButton6
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(65);
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x0600187D RID: 6269 RVA: 0x000D970B File Offset: 0x000D790B
		IControllerTemplateButton IHOTASTemplate.throttleBaseButton7
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(66);
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x0600187E RID: 6270 RVA: 0x000D9715 File Offset: 0x000D7915
		IControllerTemplateButton IHOTASTemplate.throttleBaseButton8
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(67);
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600187F RID: 6271 RVA: 0x000D971F File Offset: 0x000D791F
		IControllerTemplateButton IHOTASTemplate.throttleBaseButton9
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(68);
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06001880 RID: 6272 RVA: 0x000D9729 File Offset: 0x000D7929
		IControllerTemplateButton IHOTASTemplate.throttleBaseButton10
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(69);
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06001881 RID: 6273 RVA: 0x000D9733 File Offset: 0x000D7933
		IControllerTemplateButton IHOTASTemplate.throttleBaseButton11
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(132);
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06001882 RID: 6274 RVA: 0x000D9740 File Offset: 0x000D7940
		IControllerTemplateButton IHOTASTemplate.throttleBaseButton12
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(133);
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06001883 RID: 6275 RVA: 0x000D974D File Offset: 0x000D794D
		IControllerTemplateButton IHOTASTemplate.throttleBaseButton13
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(134);
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06001884 RID: 6276 RVA: 0x000D975A File Offset: 0x000D795A
		IControllerTemplateButton IHOTASTemplate.throttleBaseButton14
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(135);
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06001885 RID: 6277 RVA: 0x000D9767 File Offset: 0x000D7967
		IControllerTemplateButton IHOTASTemplate.throttleBaseButton15
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(136);
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06001886 RID: 6278 RVA: 0x000D9774 File Offset: 0x000D7974
		IControllerTemplateAxis IHOTASTemplate.throttleSlider1
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(70);
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06001887 RID: 6279 RVA: 0x000D977E File Offset: 0x000D797E
		IControllerTemplateAxis IHOTASTemplate.throttleSlider2
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(71);
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06001888 RID: 6280 RVA: 0x000D9788 File Offset: 0x000D7988
		IControllerTemplateAxis IHOTASTemplate.throttleSlider3
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(72);
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06001889 RID: 6281 RVA: 0x000D9792 File Offset: 0x000D7992
		IControllerTemplateAxis IHOTASTemplate.throttleSlider4
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(73);
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x0600188A RID: 6282 RVA: 0x000D979C File Offset: 0x000D799C
		IControllerTemplateAxis IHOTASTemplate.throttleDial1
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(74);
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600188B RID: 6283 RVA: 0x000D97A6 File Offset: 0x000D79A6
		IControllerTemplateAxis IHOTASTemplate.throttleDial2
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(142);
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600188C RID: 6284 RVA: 0x000D97B3 File Offset: 0x000D79B3
		IControllerTemplateAxis IHOTASTemplate.throttleDial3
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(143);
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600188D RID: 6285 RVA: 0x000D97C0 File Offset: 0x000D79C0
		IControllerTemplateAxis IHOTASTemplate.throttleDial4
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(144);
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600188E RID: 6286 RVA: 0x000D97CD File Offset: 0x000D79CD
		IControllerTemplateButton IHOTASTemplate.throttleWheel1Forward
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(145);
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x0600188F RID: 6287 RVA: 0x000D97DA File Offset: 0x000D79DA
		IControllerTemplateButton IHOTASTemplate.throttleWheel1Back
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(146);
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06001890 RID: 6288 RVA: 0x000D97E7 File Offset: 0x000D79E7
		IControllerTemplateButton IHOTASTemplate.throttleWheel1Press
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(147);
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06001891 RID: 6289 RVA: 0x000D97F4 File Offset: 0x000D79F4
		IControllerTemplateButton IHOTASTemplate.throttleWheel2Forward
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(148);
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06001892 RID: 6290 RVA: 0x000D9801 File Offset: 0x000D7A01
		IControllerTemplateButton IHOTASTemplate.throttleWheel2Back
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(149);
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06001893 RID: 6291 RVA: 0x000D980E File Offset: 0x000D7A0E
		IControllerTemplateButton IHOTASTemplate.throttleWheel2Press
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(150);
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06001894 RID: 6292 RVA: 0x000D981B File Offset: 0x000D7A1B
		IControllerTemplateButton IHOTASTemplate.throttleWheel3Forward
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(151);
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06001895 RID: 6293 RVA: 0x000D9828 File Offset: 0x000D7A28
		IControllerTemplateButton IHOTASTemplate.throttleWheel3Back
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(152);
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06001896 RID: 6294 RVA: 0x000D9835 File Offset: 0x000D7A35
		IControllerTemplateButton IHOTASTemplate.throttleWheel3Press
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(153);
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06001897 RID: 6295 RVA: 0x000D9842 File Offset: 0x000D7A42
		IControllerTemplateAxis IHOTASTemplate.leftPedal
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(168);
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06001898 RID: 6296 RVA: 0x000D984F File Offset: 0x000D7A4F
		IControllerTemplateAxis IHOTASTemplate.rightPedal
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(169);
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06001899 RID: 6297 RVA: 0x000D985C File Offset: 0x000D7A5C
		IControllerTemplateAxis IHOTASTemplate.slidePedals
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(170);
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x0600189A RID: 6298 RVA: 0x000D9869 File Offset: 0x000D7A69
		IControllerTemplateStick IHOTASTemplate.stick
		{
			get
			{
				return base.GetElement<IControllerTemplateStick>(171);
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x0600189B RID: 6299 RVA: 0x000D9876 File Offset: 0x000D7A76
		IControllerTemplateThumbStick IHOTASTemplate.stickMiniStick1
		{
			get
			{
				return base.GetElement<IControllerTemplateThumbStick>(172);
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x0600189C RID: 6300 RVA: 0x000D9883 File Offset: 0x000D7A83
		IControllerTemplateThumbStick IHOTASTemplate.stickMiniStick2
		{
			get
			{
				return base.GetElement<IControllerTemplateThumbStick>(173);
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x0600189D RID: 6301 RVA: 0x000D9890 File Offset: 0x000D7A90
		IControllerTemplateHat IHOTASTemplate.stickHat1
		{
			get
			{
				return base.GetElement<IControllerTemplateHat>(174);
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x0600189E RID: 6302 RVA: 0x000D989D File Offset: 0x000D7A9D
		IControllerTemplateHat IHOTASTemplate.stickHat2
		{
			get
			{
				return base.GetElement<IControllerTemplateHat>(175);
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x0600189F RID: 6303 RVA: 0x000D98AA File Offset: 0x000D7AAA
		IControllerTemplateHat IHOTASTemplate.stickHat3
		{
			get
			{
				return base.GetElement<IControllerTemplateHat>(176);
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060018A0 RID: 6304 RVA: 0x000D98B7 File Offset: 0x000D7AB7
		IControllerTemplateHat IHOTASTemplate.stickHat4
		{
			get
			{
				return base.GetElement<IControllerTemplateHat>(177);
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060018A1 RID: 6305 RVA: 0x000D98C4 File Offset: 0x000D7AC4
		IControllerTemplateThrottle IHOTASTemplate.throttle1
		{
			get
			{
				return base.GetElement<IControllerTemplateThrottle>(178);
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060018A2 RID: 6306 RVA: 0x000D98D1 File Offset: 0x000D7AD1
		IControllerTemplateThrottle IHOTASTemplate.throttle2
		{
			get
			{
				return base.GetElement<IControllerTemplateThrottle>(179);
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060018A3 RID: 6307 RVA: 0x000D98DE File Offset: 0x000D7ADE
		IControllerTemplateThumbStick IHOTASTemplate.throttleMiniStick
		{
			get
			{
				return base.GetElement<IControllerTemplateThumbStick>(180);
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060018A4 RID: 6308 RVA: 0x000D98EB File Offset: 0x000D7AEB
		IControllerTemplateHat IHOTASTemplate.throttleHat1
		{
			get
			{
				return base.GetElement<IControllerTemplateHat>(181);
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060018A5 RID: 6309 RVA: 0x000D98F8 File Offset: 0x000D7AF8
		IControllerTemplateHat IHOTASTemplate.throttleHat2
		{
			get
			{
				return base.GetElement<IControllerTemplateHat>(182);
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060018A6 RID: 6310 RVA: 0x000D9905 File Offset: 0x000D7B05
		IControllerTemplateHat IHOTASTemplate.throttleHat3
		{
			get
			{
				return base.GetElement<IControllerTemplateHat>(183);
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060018A7 RID: 6311 RVA: 0x000D9912 File Offset: 0x000D7B12
		IControllerTemplateHat IHOTASTemplate.throttleHat4
		{
			get
			{
				return base.GetElement<IControllerTemplateHat>(184);
			}
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x000D991F File Offset: 0x000D7B1F
		public HOTASTemplate(object payload)
			: base(payload)
		{
		}

		// Token: 0x04001D2C RID: 7468
		public static readonly Guid typeGuid = new Guid("061a00cf-d8c2-4f8d-8cb5-a15a010bc53e");

		// Token: 0x04001D2D RID: 7469
		public const int elementId_stickX = 0;

		// Token: 0x04001D2E RID: 7470
		public const int elementId_stickY = 1;

		// Token: 0x04001D2F RID: 7471
		public const int elementId_stickRotate = 2;

		// Token: 0x04001D30 RID: 7472
		public const int elementId_stickMiniStick1X = 78;

		// Token: 0x04001D31 RID: 7473
		public const int elementId_stickMiniStick1Y = 79;

		// Token: 0x04001D32 RID: 7474
		public const int elementId_stickMiniStick1Press = 80;

		// Token: 0x04001D33 RID: 7475
		public const int elementId_stickMiniStick2X = 81;

		// Token: 0x04001D34 RID: 7476
		public const int elementId_stickMiniStick2Y = 82;

		// Token: 0x04001D35 RID: 7477
		public const int elementId_stickMiniStick2Press = 83;

		// Token: 0x04001D36 RID: 7478
		public const int elementId_stickTrigger = 3;

		// Token: 0x04001D37 RID: 7479
		public const int elementId_stickTriggerStage2 = 4;

		// Token: 0x04001D38 RID: 7480
		public const int elementId_stickPinkyButton = 5;

		// Token: 0x04001D39 RID: 7481
		public const int elementId_stickPinkyTrigger = 154;

		// Token: 0x04001D3A RID: 7482
		public const int elementId_stickButton1 = 6;

		// Token: 0x04001D3B RID: 7483
		public const int elementId_stickButton2 = 7;

		// Token: 0x04001D3C RID: 7484
		public const int elementId_stickButton3 = 8;

		// Token: 0x04001D3D RID: 7485
		public const int elementId_stickButton4 = 9;

		// Token: 0x04001D3E RID: 7486
		public const int elementId_stickButton5 = 10;

		// Token: 0x04001D3F RID: 7487
		public const int elementId_stickButton6 = 11;

		// Token: 0x04001D40 RID: 7488
		public const int elementId_stickButton7 = 12;

		// Token: 0x04001D41 RID: 7489
		public const int elementId_stickButton8 = 13;

		// Token: 0x04001D42 RID: 7490
		public const int elementId_stickButton9 = 14;

		// Token: 0x04001D43 RID: 7491
		public const int elementId_stickButton10 = 15;

		// Token: 0x04001D44 RID: 7492
		public const int elementId_stickBaseButton1 = 18;

		// Token: 0x04001D45 RID: 7493
		public const int elementId_stickBaseButton2 = 19;

		// Token: 0x04001D46 RID: 7494
		public const int elementId_stickBaseButton3 = 20;

		// Token: 0x04001D47 RID: 7495
		public const int elementId_stickBaseButton4 = 21;

		// Token: 0x04001D48 RID: 7496
		public const int elementId_stickBaseButton5 = 22;

		// Token: 0x04001D49 RID: 7497
		public const int elementId_stickBaseButton6 = 23;

		// Token: 0x04001D4A RID: 7498
		public const int elementId_stickBaseButton7 = 24;

		// Token: 0x04001D4B RID: 7499
		public const int elementId_stickBaseButton8 = 25;

		// Token: 0x04001D4C RID: 7500
		public const int elementId_stickBaseButton9 = 26;

		// Token: 0x04001D4D RID: 7501
		public const int elementId_stickBaseButton10 = 27;

		// Token: 0x04001D4E RID: 7502
		public const int elementId_stickBaseButton11 = 161;

		// Token: 0x04001D4F RID: 7503
		public const int elementId_stickBaseButton12 = 162;

		// Token: 0x04001D50 RID: 7504
		public const int elementId_stickHat1Up = 28;

		// Token: 0x04001D51 RID: 7505
		public const int elementId_stickHat1UpRight = 29;

		// Token: 0x04001D52 RID: 7506
		public const int elementId_stickHat1Right = 30;

		// Token: 0x04001D53 RID: 7507
		public const int elementId_stickHat1DownRight = 31;

		// Token: 0x04001D54 RID: 7508
		public const int elementId_stickHat1Down = 32;

		// Token: 0x04001D55 RID: 7509
		public const int elementId_stickHat1DownLeft = 33;

		// Token: 0x04001D56 RID: 7510
		public const int elementId_stickHat1Left = 34;

		// Token: 0x04001D57 RID: 7511
		public const int elementId_stickHat1Up_Left = 35;

		// Token: 0x04001D58 RID: 7512
		public const int elementId_stickHat2Up = 36;

		// Token: 0x04001D59 RID: 7513
		public const int elementId_stickHat2Up_right = 37;

		// Token: 0x04001D5A RID: 7514
		public const int elementId_stickHat2Right = 38;

		// Token: 0x04001D5B RID: 7515
		public const int elementId_stickHat2Down_Right = 39;

		// Token: 0x04001D5C RID: 7516
		public const int elementId_stickHat2Down = 40;

		// Token: 0x04001D5D RID: 7517
		public const int elementId_stickHat2Down_Left = 41;

		// Token: 0x04001D5E RID: 7518
		public const int elementId_stickHat2Left = 42;

		// Token: 0x04001D5F RID: 7519
		public const int elementId_stickHat2Up_Left = 43;

		// Token: 0x04001D60 RID: 7520
		public const int elementId_stickHat3Up = 84;

		// Token: 0x04001D61 RID: 7521
		public const int elementId_stickHat3Up_Right = 85;

		// Token: 0x04001D62 RID: 7522
		public const int elementId_stickHat3Right = 86;

		// Token: 0x04001D63 RID: 7523
		public const int elementId_stickHat3Down_Right = 87;

		// Token: 0x04001D64 RID: 7524
		public const int elementId_stickHat3Down = 88;

		// Token: 0x04001D65 RID: 7525
		public const int elementId_stickHat3Down_Left = 89;

		// Token: 0x04001D66 RID: 7526
		public const int elementId_stickHat3Left = 90;

		// Token: 0x04001D67 RID: 7527
		public const int elementId_stickHat3Up_Left = 91;

		// Token: 0x04001D68 RID: 7528
		public const int elementId_stickHat4Up = 92;

		// Token: 0x04001D69 RID: 7529
		public const int elementId_stickHat4Up_Right = 93;

		// Token: 0x04001D6A RID: 7530
		public const int elementId_stickHat4Right = 94;

		// Token: 0x04001D6B RID: 7531
		public const int elementId_stickHat4Down_Right = 95;

		// Token: 0x04001D6C RID: 7532
		public const int elementId_stickHat4Down = 96;

		// Token: 0x04001D6D RID: 7533
		public const int elementId_stickHat4Down_Left = 97;

		// Token: 0x04001D6E RID: 7534
		public const int elementId_stickHat4Left = 98;

		// Token: 0x04001D6F RID: 7535
		public const int elementId_stickHat4Up_Left = 99;

		// Token: 0x04001D70 RID: 7536
		public const int elementId_mode1 = 44;

		// Token: 0x04001D71 RID: 7537
		public const int elementId_mode2 = 45;

		// Token: 0x04001D72 RID: 7538
		public const int elementId_mode3 = 46;

		// Token: 0x04001D73 RID: 7539
		public const int elementId_throttle1Axis = 49;

		// Token: 0x04001D74 RID: 7540
		public const int elementId_throttle2Axis = 155;

		// Token: 0x04001D75 RID: 7541
		public const int elementId_throttle1MinDetent = 166;

		// Token: 0x04001D76 RID: 7542
		public const int elementId_throttle2MinDetent = 167;

		// Token: 0x04001D77 RID: 7543
		public const int elementId_throttleButton1 = 50;

		// Token: 0x04001D78 RID: 7544
		public const int elementId_throttleButton2 = 51;

		// Token: 0x04001D79 RID: 7545
		public const int elementId_throttleButton3 = 52;

		// Token: 0x04001D7A RID: 7546
		public const int elementId_throttleButton4 = 53;

		// Token: 0x04001D7B RID: 7547
		public const int elementId_throttleButton5 = 54;

		// Token: 0x04001D7C RID: 7548
		public const int elementId_throttleButton6 = 55;

		// Token: 0x04001D7D RID: 7549
		public const int elementId_throttleButton7 = 56;

		// Token: 0x04001D7E RID: 7550
		public const int elementId_throttleButton8 = 57;

		// Token: 0x04001D7F RID: 7551
		public const int elementId_throttleButton9 = 58;

		// Token: 0x04001D80 RID: 7552
		public const int elementId_throttleButton10 = 59;

		// Token: 0x04001D81 RID: 7553
		public const int elementId_throttleBaseButton1 = 60;

		// Token: 0x04001D82 RID: 7554
		public const int elementId_throttleBaseButton2 = 61;

		// Token: 0x04001D83 RID: 7555
		public const int elementId_throttleBaseButton3 = 62;

		// Token: 0x04001D84 RID: 7556
		public const int elementId_throttleBaseButton4 = 63;

		// Token: 0x04001D85 RID: 7557
		public const int elementId_throttleBaseButton5 = 64;

		// Token: 0x04001D86 RID: 7558
		public const int elementId_throttleBaseButton6 = 65;

		// Token: 0x04001D87 RID: 7559
		public const int elementId_throttleBaseButton7 = 66;

		// Token: 0x04001D88 RID: 7560
		public const int elementId_throttleBaseButton8 = 67;

		// Token: 0x04001D89 RID: 7561
		public const int elementId_throttleBaseButton9 = 68;

		// Token: 0x04001D8A RID: 7562
		public const int elementId_throttleBaseButton10 = 69;

		// Token: 0x04001D8B RID: 7563
		public const int elementId_throttleBaseButton11 = 132;

		// Token: 0x04001D8C RID: 7564
		public const int elementId_throttleBaseButton12 = 133;

		// Token: 0x04001D8D RID: 7565
		public const int elementId_throttleBaseButton13 = 134;

		// Token: 0x04001D8E RID: 7566
		public const int elementId_throttleBaseButton14 = 135;

		// Token: 0x04001D8F RID: 7567
		public const int elementId_throttleBaseButton15 = 136;

		// Token: 0x04001D90 RID: 7568
		public const int elementId_throttleSlider1 = 70;

		// Token: 0x04001D91 RID: 7569
		public const int elementId_throttleSlider2 = 71;

		// Token: 0x04001D92 RID: 7570
		public const int elementId_throttleSlider3 = 72;

		// Token: 0x04001D93 RID: 7571
		public const int elementId_throttleSlider4 = 73;

		// Token: 0x04001D94 RID: 7572
		public const int elementId_throttleDial1 = 74;

		// Token: 0x04001D95 RID: 7573
		public const int elementId_throttleDial2 = 142;

		// Token: 0x04001D96 RID: 7574
		public const int elementId_throttleDial3 = 143;

		// Token: 0x04001D97 RID: 7575
		public const int elementId_throttleDial4 = 144;

		// Token: 0x04001D98 RID: 7576
		public const int elementId_throttleMiniStickX = 75;

		// Token: 0x04001D99 RID: 7577
		public const int elementId_throttleMiniStickY = 76;

		// Token: 0x04001D9A RID: 7578
		public const int elementId_throttleMiniStickPress = 77;

		// Token: 0x04001D9B RID: 7579
		public const int elementId_throttleWheel1Forward = 145;

		// Token: 0x04001D9C RID: 7580
		public const int elementId_throttleWheel1Back = 146;

		// Token: 0x04001D9D RID: 7581
		public const int elementId_throttleWheel1Press = 147;

		// Token: 0x04001D9E RID: 7582
		public const int elementId_throttleWheel2Forward = 148;

		// Token: 0x04001D9F RID: 7583
		public const int elementId_throttleWheel2Back = 149;

		// Token: 0x04001DA0 RID: 7584
		public const int elementId_throttleWheel2Press = 150;

		// Token: 0x04001DA1 RID: 7585
		public const int elementId_throttleWheel3Forward = 151;

		// Token: 0x04001DA2 RID: 7586
		public const int elementId_throttleWheel3Back = 152;

		// Token: 0x04001DA3 RID: 7587
		public const int elementId_throttleWheel3Press = 153;

		// Token: 0x04001DA4 RID: 7588
		public const int elementId_throttleHat1Up = 100;

		// Token: 0x04001DA5 RID: 7589
		public const int elementId_throttleHat1Up_Right = 101;

		// Token: 0x04001DA6 RID: 7590
		public const int elementId_throttleHat1Right = 102;

		// Token: 0x04001DA7 RID: 7591
		public const int elementId_throttleHat1Down_Right = 103;

		// Token: 0x04001DA8 RID: 7592
		public const int elementId_throttleHat1Down = 104;

		// Token: 0x04001DA9 RID: 7593
		public const int elementId_throttleHat1Down_Left = 105;

		// Token: 0x04001DAA RID: 7594
		public const int elementId_throttleHat1Left = 106;

		// Token: 0x04001DAB RID: 7595
		public const int elementId_throttleHat1Up_Left = 107;

		// Token: 0x04001DAC RID: 7596
		public const int elementId_throttleHat2Up = 108;

		// Token: 0x04001DAD RID: 7597
		public const int elementId_throttleHat2Up_Right = 109;

		// Token: 0x04001DAE RID: 7598
		public const int elementId_throttleHat2Right = 110;

		// Token: 0x04001DAF RID: 7599
		public const int elementId_throttleHat2Down_Right = 111;

		// Token: 0x04001DB0 RID: 7600
		public const int elementId_throttleHat2Down = 112;

		// Token: 0x04001DB1 RID: 7601
		public const int elementId_throttleHat2Down_Left = 113;

		// Token: 0x04001DB2 RID: 7602
		public const int elementId_throttleHat2Left = 114;

		// Token: 0x04001DB3 RID: 7603
		public const int elementId_throttleHat2Up_Left = 115;

		// Token: 0x04001DB4 RID: 7604
		public const int elementId_throttleHat3Up = 116;

		// Token: 0x04001DB5 RID: 7605
		public const int elementId_throttleHat3Up_Right = 117;

		// Token: 0x04001DB6 RID: 7606
		public const int elementId_throttleHat3Right = 118;

		// Token: 0x04001DB7 RID: 7607
		public const int elementId_throttleHat3Down_Right = 119;

		// Token: 0x04001DB8 RID: 7608
		public const int elementId_throttleHat3Down = 120;

		// Token: 0x04001DB9 RID: 7609
		public const int elementId_throttleHat3Down_Left = 121;

		// Token: 0x04001DBA RID: 7610
		public const int elementId_throttleHat3Left = 122;

		// Token: 0x04001DBB RID: 7611
		public const int elementId_throttleHat3Up_Left = 123;

		// Token: 0x04001DBC RID: 7612
		public const int elementId_throttleHat4Up = 124;

		// Token: 0x04001DBD RID: 7613
		public const int elementId_throttleHat4Up_Right = 125;

		// Token: 0x04001DBE RID: 7614
		public const int elementId_throttleHat4Right = 126;

		// Token: 0x04001DBF RID: 7615
		public const int elementId_throttleHat4Down_Right = 127;

		// Token: 0x04001DC0 RID: 7616
		public const int elementId_throttleHat4Down = 128;

		// Token: 0x04001DC1 RID: 7617
		public const int elementId_throttleHat4Down_Left = 129;

		// Token: 0x04001DC2 RID: 7618
		public const int elementId_throttleHat4Left = 130;

		// Token: 0x04001DC3 RID: 7619
		public const int elementId_throttleHat4Up_Left = 131;

		// Token: 0x04001DC4 RID: 7620
		public const int elementId_leftPedal = 168;

		// Token: 0x04001DC5 RID: 7621
		public const int elementId_rightPedal = 169;

		// Token: 0x04001DC6 RID: 7622
		public const int elementId_slidePedals = 170;

		// Token: 0x04001DC7 RID: 7623
		public const int elementId_stick = 171;

		// Token: 0x04001DC8 RID: 7624
		public const int elementId_stickMiniStick1 = 172;

		// Token: 0x04001DC9 RID: 7625
		public const int elementId_stickMiniStick2 = 173;

		// Token: 0x04001DCA RID: 7626
		public const int elementId_stickHat1 = 174;

		// Token: 0x04001DCB RID: 7627
		public const int elementId_stickHat2 = 175;

		// Token: 0x04001DCC RID: 7628
		public const int elementId_stickHat3 = 176;

		// Token: 0x04001DCD RID: 7629
		public const int elementId_stickHat4 = 177;

		// Token: 0x04001DCE RID: 7630
		public const int elementId_throttle1 = 178;

		// Token: 0x04001DCF RID: 7631
		public const int elementId_throttle2 = 179;

		// Token: 0x04001DD0 RID: 7632
		public const int elementId_throttleMiniStick = 180;

		// Token: 0x04001DD1 RID: 7633
		public const int elementId_throttleHat1 = 181;

		// Token: 0x04001DD2 RID: 7634
		public const int elementId_throttleHat2 = 182;

		// Token: 0x04001DD3 RID: 7635
		public const int elementId_throttleHat3 = 183;

		// Token: 0x04001DD4 RID: 7636
		public const int elementId_throttleHat4 = 184;
	}
}
