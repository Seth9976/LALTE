using System;

namespace Rewired
{
	// Token: 0x020001BA RID: 442
	public sealed class GamepadTemplate : ControllerTemplate, IGamepadTemplate, IControllerTemplate
	{
		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06001805 RID: 6149 RVA: 0x000D925F File Offset: 0x000D745F
		IControllerTemplateButton IGamepadTemplate.actionBottomRow1
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(4);
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06001806 RID: 6150 RVA: 0x000D9268 File Offset: 0x000D7468
		IControllerTemplateButton IGamepadTemplate.a
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(4);
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06001807 RID: 6151 RVA: 0x000D9271 File Offset: 0x000D7471
		IControllerTemplateButton IGamepadTemplate.actionBottomRow2
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(5);
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06001808 RID: 6152 RVA: 0x000D927A File Offset: 0x000D747A
		IControllerTemplateButton IGamepadTemplate.b
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(5);
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06001809 RID: 6153 RVA: 0x000D9283 File Offset: 0x000D7483
		IControllerTemplateButton IGamepadTemplate.actionBottomRow3
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(6);
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600180A RID: 6154 RVA: 0x000D928C File Offset: 0x000D748C
		IControllerTemplateButton IGamepadTemplate.c
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(6);
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600180B RID: 6155 RVA: 0x000D9295 File Offset: 0x000D7495
		IControllerTemplateButton IGamepadTemplate.actionTopRow1
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(7);
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600180C RID: 6156 RVA: 0x000D929E File Offset: 0x000D749E
		IControllerTemplateButton IGamepadTemplate.x
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(7);
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x0600180D RID: 6157 RVA: 0x000D92A7 File Offset: 0x000D74A7
		IControllerTemplateButton IGamepadTemplate.actionTopRow2
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(8);
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600180E RID: 6158 RVA: 0x000D92B0 File Offset: 0x000D74B0
		IControllerTemplateButton IGamepadTemplate.y
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(8);
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600180F RID: 6159 RVA: 0x000D92B9 File Offset: 0x000D74B9
		IControllerTemplateButton IGamepadTemplate.actionTopRow3
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(9);
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06001810 RID: 6160 RVA: 0x000D92C3 File Offset: 0x000D74C3
		IControllerTemplateButton IGamepadTemplate.z
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(9);
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06001811 RID: 6161 RVA: 0x000D92CD File Offset: 0x000D74CD
		IControllerTemplateButton IGamepadTemplate.leftShoulder1
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(10);
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06001812 RID: 6162 RVA: 0x000D92D7 File Offset: 0x000D74D7
		IControllerTemplateButton IGamepadTemplate.leftBumper
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(10);
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06001813 RID: 6163 RVA: 0x000D92E1 File Offset: 0x000D74E1
		IControllerTemplateAxis IGamepadTemplate.leftShoulder2
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(11);
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06001814 RID: 6164 RVA: 0x000D92EB File Offset: 0x000D74EB
		IControllerTemplateAxis IGamepadTemplate.leftTrigger
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(11);
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06001815 RID: 6165 RVA: 0x000D92F5 File Offset: 0x000D74F5
		IControllerTemplateButton IGamepadTemplate.rightShoulder1
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(12);
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06001816 RID: 6166 RVA: 0x000D92FF File Offset: 0x000D74FF
		IControllerTemplateButton IGamepadTemplate.rightBumper
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(12);
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06001817 RID: 6167 RVA: 0x000D9309 File Offset: 0x000D7509
		IControllerTemplateAxis IGamepadTemplate.rightShoulder2
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(13);
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06001818 RID: 6168 RVA: 0x000D9313 File Offset: 0x000D7513
		IControllerTemplateAxis IGamepadTemplate.rightTrigger
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(13);
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06001819 RID: 6169 RVA: 0x000D931D File Offset: 0x000D751D
		IControllerTemplateButton IGamepadTemplate.center1
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(14);
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600181A RID: 6170 RVA: 0x000D9327 File Offset: 0x000D7527
		IControllerTemplateButton IGamepadTemplate.back
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(14);
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600181B RID: 6171 RVA: 0x000D9331 File Offset: 0x000D7531
		IControllerTemplateButton IGamepadTemplate.center2
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(15);
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600181C RID: 6172 RVA: 0x000D933B File Offset: 0x000D753B
		IControllerTemplateButton IGamepadTemplate.start
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(15);
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600181D RID: 6173 RVA: 0x000D9345 File Offset: 0x000D7545
		IControllerTemplateButton IGamepadTemplate.center3
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(16);
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600181E RID: 6174 RVA: 0x000D934F File Offset: 0x000D754F
		IControllerTemplateButton IGamepadTemplate.guide
		{
			get
			{
				return base.GetElement<IControllerTemplateButton>(16);
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600181F RID: 6175 RVA: 0x000D9359 File Offset: 0x000D7559
		IControllerTemplateThumbStick IGamepadTemplate.leftStick
		{
			get
			{
				return base.GetElement<IControllerTemplateThumbStick>(23);
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06001820 RID: 6176 RVA: 0x000D9363 File Offset: 0x000D7563
		IControllerTemplateThumbStick IGamepadTemplate.rightStick
		{
			get
			{
				return base.GetElement<IControllerTemplateThumbStick>(24);
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06001821 RID: 6177 RVA: 0x000D936D File Offset: 0x000D756D
		IControllerTemplateDPad IGamepadTemplate.dPad
		{
			get
			{
				return base.GetElement<IControllerTemplateDPad>(25);
			}
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x000D9377 File Offset: 0x000D7577
		public GamepadTemplate(object payload)
			: base(payload)
		{
		}

		// Token: 0x04001CD5 RID: 7381
		public static readonly Guid typeGuid = new Guid("83b427e4-086f-47f3-bb06-be266abd1ca5");

		// Token: 0x04001CD6 RID: 7382
		public const int elementId_leftStickX = 0;

		// Token: 0x04001CD7 RID: 7383
		public const int elementId_leftStickY = 1;

		// Token: 0x04001CD8 RID: 7384
		public const int elementId_rightStickX = 2;

		// Token: 0x04001CD9 RID: 7385
		public const int elementId_rightStickY = 3;

		// Token: 0x04001CDA RID: 7386
		public const int elementId_actionBottomRow1 = 4;

		// Token: 0x04001CDB RID: 7387
		public const int elementId_a = 4;

		// Token: 0x04001CDC RID: 7388
		public const int elementId_actionBottomRow2 = 5;

		// Token: 0x04001CDD RID: 7389
		public const int elementId_b = 5;

		// Token: 0x04001CDE RID: 7390
		public const int elementId_actionBottomRow3 = 6;

		// Token: 0x04001CDF RID: 7391
		public const int elementId_c = 6;

		// Token: 0x04001CE0 RID: 7392
		public const int elementId_actionTopRow1 = 7;

		// Token: 0x04001CE1 RID: 7393
		public const int elementId_x = 7;

		// Token: 0x04001CE2 RID: 7394
		public const int elementId_actionTopRow2 = 8;

		// Token: 0x04001CE3 RID: 7395
		public const int elementId_y = 8;

		// Token: 0x04001CE4 RID: 7396
		public const int elementId_actionTopRow3 = 9;

		// Token: 0x04001CE5 RID: 7397
		public const int elementId_z = 9;

		// Token: 0x04001CE6 RID: 7398
		public const int elementId_leftShoulder1 = 10;

		// Token: 0x04001CE7 RID: 7399
		public const int elementId_leftBumper = 10;

		// Token: 0x04001CE8 RID: 7400
		public const int elementId_leftShoulder2 = 11;

		// Token: 0x04001CE9 RID: 7401
		public const int elementId_leftTrigger = 11;

		// Token: 0x04001CEA RID: 7402
		public const int elementId_rightShoulder1 = 12;

		// Token: 0x04001CEB RID: 7403
		public const int elementId_rightBumper = 12;

		// Token: 0x04001CEC RID: 7404
		public const int elementId_rightShoulder2 = 13;

		// Token: 0x04001CED RID: 7405
		public const int elementId_rightTrigger = 13;

		// Token: 0x04001CEE RID: 7406
		public const int elementId_center1 = 14;

		// Token: 0x04001CEF RID: 7407
		public const int elementId_back = 14;

		// Token: 0x04001CF0 RID: 7408
		public const int elementId_center2 = 15;

		// Token: 0x04001CF1 RID: 7409
		public const int elementId_start = 15;

		// Token: 0x04001CF2 RID: 7410
		public const int elementId_center3 = 16;

		// Token: 0x04001CF3 RID: 7411
		public const int elementId_guide = 16;

		// Token: 0x04001CF4 RID: 7412
		public const int elementId_leftStickButton = 17;

		// Token: 0x04001CF5 RID: 7413
		public const int elementId_rightStickButton = 18;

		// Token: 0x04001CF6 RID: 7414
		public const int elementId_dPadUp = 19;

		// Token: 0x04001CF7 RID: 7415
		public const int elementId_dPadRight = 20;

		// Token: 0x04001CF8 RID: 7416
		public const int elementId_dPadDown = 21;

		// Token: 0x04001CF9 RID: 7417
		public const int elementId_dPadLeft = 22;

		// Token: 0x04001CFA RID: 7418
		public const int elementId_leftStick = 23;

		// Token: 0x04001CFB RID: 7419
		public const int elementId_rightStick = 24;

		// Token: 0x04001CFC RID: 7420
		public const int elementId_dPad = 25;
	}
}
