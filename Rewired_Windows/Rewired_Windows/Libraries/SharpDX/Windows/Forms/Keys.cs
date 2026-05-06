using System;
using System.Runtime.InteropServices;

namespace Rewired.Libraries.SharpDX.Windows.Forms
{
	// Token: 0x0200022A RID: 554
	[ComVisible(true)]
	internal enum Keys
	{
		// Token: 0x040028D2 RID: 10450
		KeyCode = 65535,
		// Token: 0x040028D3 RID: 10451
		Modifiers = -65536,
		// Token: 0x040028D4 RID: 10452
		None = 0,
		// Token: 0x040028D5 RID: 10453
		LButton,
		// Token: 0x040028D6 RID: 10454
		RButton,
		// Token: 0x040028D7 RID: 10455
		Cancel,
		// Token: 0x040028D8 RID: 10456
		MButton,
		// Token: 0x040028D9 RID: 10457
		XButton1,
		// Token: 0x040028DA RID: 10458
		XButton2,
		// Token: 0x040028DB RID: 10459
		Back = 8,
		// Token: 0x040028DC RID: 10460
		Tab,
		// Token: 0x040028DD RID: 10461
		LineFeed,
		// Token: 0x040028DE RID: 10462
		Clear = 12,
		// Token: 0x040028DF RID: 10463
		Return,
		// Token: 0x040028E0 RID: 10464
		Enter = 13,
		// Token: 0x040028E1 RID: 10465
		ShiftKey = 16,
		// Token: 0x040028E2 RID: 10466
		ControlKey,
		// Token: 0x040028E3 RID: 10467
		Menu,
		// Token: 0x040028E4 RID: 10468
		Pause,
		// Token: 0x040028E5 RID: 10469
		Capital,
		// Token: 0x040028E6 RID: 10470
		CapsLock = 20,
		// Token: 0x040028E7 RID: 10471
		KanaMode,
		// Token: 0x040028E8 RID: 10472
		HanguelMode = 21,
		// Token: 0x040028E9 RID: 10473
		HangulMode = 21,
		// Token: 0x040028EA RID: 10474
		JunjaMode = 23,
		// Token: 0x040028EB RID: 10475
		FinalMode,
		// Token: 0x040028EC RID: 10476
		HanjaMode,
		// Token: 0x040028ED RID: 10477
		KanjiMode = 25,
		// Token: 0x040028EE RID: 10478
		Escape = 27,
		// Token: 0x040028EF RID: 10479
		IMEConvert,
		// Token: 0x040028F0 RID: 10480
		IMENonconvert,
		// Token: 0x040028F1 RID: 10481
		IMEAccept,
		// Token: 0x040028F2 RID: 10482
		IMEAceept = 30,
		// Token: 0x040028F3 RID: 10483
		IMEModeChange,
		// Token: 0x040028F4 RID: 10484
		Space,
		// Token: 0x040028F5 RID: 10485
		Prior,
		// Token: 0x040028F6 RID: 10486
		PageUp = 33,
		// Token: 0x040028F7 RID: 10487
		Next,
		// Token: 0x040028F8 RID: 10488
		PageDown = 34,
		// Token: 0x040028F9 RID: 10489
		End,
		// Token: 0x040028FA RID: 10490
		Home,
		// Token: 0x040028FB RID: 10491
		Left,
		// Token: 0x040028FC RID: 10492
		Up,
		// Token: 0x040028FD RID: 10493
		Right,
		// Token: 0x040028FE RID: 10494
		Down,
		// Token: 0x040028FF RID: 10495
		Select,
		// Token: 0x04002900 RID: 10496
		Print,
		// Token: 0x04002901 RID: 10497
		Execute,
		// Token: 0x04002902 RID: 10498
		Snapshot,
		// Token: 0x04002903 RID: 10499
		PrintScreen = 44,
		// Token: 0x04002904 RID: 10500
		Insert,
		// Token: 0x04002905 RID: 10501
		Delete,
		// Token: 0x04002906 RID: 10502
		Help,
		// Token: 0x04002907 RID: 10503
		D0,
		// Token: 0x04002908 RID: 10504
		D1,
		// Token: 0x04002909 RID: 10505
		D2,
		// Token: 0x0400290A RID: 10506
		D3,
		// Token: 0x0400290B RID: 10507
		D4,
		// Token: 0x0400290C RID: 10508
		D5,
		// Token: 0x0400290D RID: 10509
		D6,
		// Token: 0x0400290E RID: 10510
		D7,
		// Token: 0x0400290F RID: 10511
		D8,
		// Token: 0x04002910 RID: 10512
		D9,
		// Token: 0x04002911 RID: 10513
		A = 65,
		// Token: 0x04002912 RID: 10514
		B,
		// Token: 0x04002913 RID: 10515
		C,
		// Token: 0x04002914 RID: 10516
		D,
		// Token: 0x04002915 RID: 10517
		E,
		// Token: 0x04002916 RID: 10518
		F,
		// Token: 0x04002917 RID: 10519
		G,
		// Token: 0x04002918 RID: 10520
		H,
		// Token: 0x04002919 RID: 10521
		I,
		// Token: 0x0400291A RID: 10522
		J,
		// Token: 0x0400291B RID: 10523
		K,
		// Token: 0x0400291C RID: 10524
		L,
		// Token: 0x0400291D RID: 10525
		M,
		// Token: 0x0400291E RID: 10526
		N,
		// Token: 0x0400291F RID: 10527
		O,
		// Token: 0x04002920 RID: 10528
		P,
		// Token: 0x04002921 RID: 10529
		Q,
		// Token: 0x04002922 RID: 10530
		R,
		// Token: 0x04002923 RID: 10531
		S,
		// Token: 0x04002924 RID: 10532
		T,
		// Token: 0x04002925 RID: 10533
		U,
		// Token: 0x04002926 RID: 10534
		V,
		// Token: 0x04002927 RID: 10535
		W,
		// Token: 0x04002928 RID: 10536
		X,
		// Token: 0x04002929 RID: 10537
		Y,
		// Token: 0x0400292A RID: 10538
		Z,
		// Token: 0x0400292B RID: 10539
		LWin,
		// Token: 0x0400292C RID: 10540
		RWin,
		// Token: 0x0400292D RID: 10541
		Apps,
		// Token: 0x0400292E RID: 10542
		Sleep = 95,
		// Token: 0x0400292F RID: 10543
		NumPad0,
		// Token: 0x04002930 RID: 10544
		NumPad1,
		// Token: 0x04002931 RID: 10545
		NumPad2,
		// Token: 0x04002932 RID: 10546
		NumPad3,
		// Token: 0x04002933 RID: 10547
		NumPad4,
		// Token: 0x04002934 RID: 10548
		NumPad5,
		// Token: 0x04002935 RID: 10549
		NumPad6,
		// Token: 0x04002936 RID: 10550
		NumPad7,
		// Token: 0x04002937 RID: 10551
		NumPad8,
		// Token: 0x04002938 RID: 10552
		NumPad9,
		// Token: 0x04002939 RID: 10553
		Multiply,
		// Token: 0x0400293A RID: 10554
		Add,
		// Token: 0x0400293B RID: 10555
		Separator,
		// Token: 0x0400293C RID: 10556
		Subtract,
		// Token: 0x0400293D RID: 10557
		Decimal,
		// Token: 0x0400293E RID: 10558
		Divide,
		// Token: 0x0400293F RID: 10559
		F1,
		// Token: 0x04002940 RID: 10560
		F2,
		// Token: 0x04002941 RID: 10561
		F3,
		// Token: 0x04002942 RID: 10562
		F4,
		// Token: 0x04002943 RID: 10563
		F5,
		// Token: 0x04002944 RID: 10564
		F6,
		// Token: 0x04002945 RID: 10565
		F7,
		// Token: 0x04002946 RID: 10566
		F8,
		// Token: 0x04002947 RID: 10567
		F9,
		// Token: 0x04002948 RID: 10568
		F10,
		// Token: 0x04002949 RID: 10569
		F11,
		// Token: 0x0400294A RID: 10570
		F12,
		// Token: 0x0400294B RID: 10571
		F13,
		// Token: 0x0400294C RID: 10572
		F14,
		// Token: 0x0400294D RID: 10573
		F15,
		// Token: 0x0400294E RID: 10574
		F16,
		// Token: 0x0400294F RID: 10575
		F17,
		// Token: 0x04002950 RID: 10576
		F18,
		// Token: 0x04002951 RID: 10577
		F19,
		// Token: 0x04002952 RID: 10578
		F20,
		// Token: 0x04002953 RID: 10579
		F21,
		// Token: 0x04002954 RID: 10580
		F22,
		// Token: 0x04002955 RID: 10581
		F23,
		// Token: 0x04002956 RID: 10582
		F24,
		// Token: 0x04002957 RID: 10583
		NumLock = 144,
		// Token: 0x04002958 RID: 10584
		Scroll,
		// Token: 0x04002959 RID: 10585
		LShiftKey = 160,
		// Token: 0x0400295A RID: 10586
		RShiftKey,
		// Token: 0x0400295B RID: 10587
		LControlKey,
		// Token: 0x0400295C RID: 10588
		RControlKey,
		// Token: 0x0400295D RID: 10589
		LMenu,
		// Token: 0x0400295E RID: 10590
		RMenu,
		// Token: 0x0400295F RID: 10591
		BrowserBack,
		// Token: 0x04002960 RID: 10592
		BrowserForward,
		// Token: 0x04002961 RID: 10593
		BrowserRefresh,
		// Token: 0x04002962 RID: 10594
		BrowserStop,
		// Token: 0x04002963 RID: 10595
		BrowserSearch,
		// Token: 0x04002964 RID: 10596
		BrowserFavorites,
		// Token: 0x04002965 RID: 10597
		BrowserHome,
		// Token: 0x04002966 RID: 10598
		VolumeMute,
		// Token: 0x04002967 RID: 10599
		VolumeDown,
		// Token: 0x04002968 RID: 10600
		VolumeUp,
		// Token: 0x04002969 RID: 10601
		MediaNextTrack,
		// Token: 0x0400296A RID: 10602
		MediaPreviousTrack,
		// Token: 0x0400296B RID: 10603
		MediaStop,
		// Token: 0x0400296C RID: 10604
		MediaPlayPause,
		// Token: 0x0400296D RID: 10605
		LaunchMail,
		// Token: 0x0400296E RID: 10606
		SelectMedia,
		// Token: 0x0400296F RID: 10607
		LaunchApplication1,
		// Token: 0x04002970 RID: 10608
		LaunchApplication2,
		// Token: 0x04002971 RID: 10609
		OemSemicolon = 186,
		// Token: 0x04002972 RID: 10610
		Oem1 = 186,
		// Token: 0x04002973 RID: 10611
		Oemplus,
		// Token: 0x04002974 RID: 10612
		Oemcomma,
		// Token: 0x04002975 RID: 10613
		OemMinus,
		// Token: 0x04002976 RID: 10614
		OemPeriod,
		// Token: 0x04002977 RID: 10615
		OemQuestion,
		// Token: 0x04002978 RID: 10616
		Oem2 = 191,
		// Token: 0x04002979 RID: 10617
		Oemtilde,
		// Token: 0x0400297A RID: 10618
		Oem3 = 192,
		// Token: 0x0400297B RID: 10619
		OemOpenBrackets = 219,
		// Token: 0x0400297C RID: 10620
		Oem4 = 219,
		// Token: 0x0400297D RID: 10621
		OemPipe,
		// Token: 0x0400297E RID: 10622
		Oem5 = 220,
		// Token: 0x0400297F RID: 10623
		OemCloseBrackets,
		// Token: 0x04002980 RID: 10624
		Oem6 = 221,
		// Token: 0x04002981 RID: 10625
		OemQuotes,
		// Token: 0x04002982 RID: 10626
		Oem7 = 222,
		// Token: 0x04002983 RID: 10627
		Oem8,
		// Token: 0x04002984 RID: 10628
		OemBackslash = 226,
		// Token: 0x04002985 RID: 10629
		Oem102 = 226,
		// Token: 0x04002986 RID: 10630
		ProcessKey = 229,
		// Token: 0x04002987 RID: 10631
		Packet = 231,
		// Token: 0x04002988 RID: 10632
		Attn = 246,
		// Token: 0x04002989 RID: 10633
		Crsel,
		// Token: 0x0400298A RID: 10634
		Exsel,
		// Token: 0x0400298B RID: 10635
		EraseEof,
		// Token: 0x0400298C RID: 10636
		Play,
		// Token: 0x0400298D RID: 10637
		Zoom,
		// Token: 0x0400298E RID: 10638
		NoName,
		// Token: 0x0400298F RID: 10639
		Pa1,
		// Token: 0x04002990 RID: 10640
		OemClear,
		// Token: 0x04002991 RID: 10641
		Shift = 65536,
		// Token: 0x04002992 RID: 10642
		Control = 131072,
		// Token: 0x04002993 RID: 10643
		Alt = 262144
	}
}
