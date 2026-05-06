using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Rewired.Interfaces;
using Rewired.Platforms;
using Rewired.Utils.Interfaces;
using UnityEngine;

namespace Rewired.Utils
{
	// Token: 0x02000464 RID: 1124
	public static class UnityTools
	{
		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x06002D65 RID: 11621 RVA: 0x00030B67 File Offset: 0x0002ED67
		[CustomObfuscation(rename = false)]
		internal static UnityTools.UnityVersionClass unityVersionObj
		{
			get
			{
				if (!UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return null;
				}
				return UnityTools.ZulDderOhSZtGQbwLTiJhJWHjtRr;
			}
		}

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x06002D66 RID: 11622 RVA: 0x00030B77 File Offset: 0x0002ED77
		public static UnityTools.UnityVersion unityVersion
		{
			get
			{
				if (!UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return UnityTools.UnityVersion.Unknown;
				}
				return UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys;
			}
		}

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x06002D67 RID: 11623 RVA: 0x00030B8B File Offset: 0x0002ED8B
		public static string unityVersionString
		{
			get
			{
				if (!UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return string.Empty;
				}
				return UnityTools.LZcQYYiWWjdMjWVgyhVTKSslfIdq;
			}
		}

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x06002D68 RID: 11624 RVA: 0x00030B9F File Offset: 0x0002ED9F
		public static Platform platform
		{
			get
			{
				if (!UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return Platform.Unknown;
				}
				return UnityTools.OiMbMYRRNifSmsshYaDSzvqWctCH;
			}
		}

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x06002D69 RID: 11625 RVA: 0x000AF604 File Offset: 0x000AD804
		[CustomObfuscation(rename = false)]
		internal static Platform effectivePlatform
		{
			get
			{
				if (!UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return Platform.Unknown;
				}
				if (!UnityTools.RrbvqgNatjWZrjDMKjAQQEEnYzET)
				{
					return UnityTools.OiMbMYRRNifSmsshYaDSzvqWctCH;
				}
				switch (UnityTools.bymKPWlDHZCaqFoxmYLUaTjUJzKmA)
				{
				case EditorPlatform.OSX:
					return Platform.OSX;
				case EditorPlatform.Windows:
					return Platform.Windows;
				case EditorPlatform.Linux:
					return Platform.Linux;
				default:
					return UnityTools.OiMbMYRRNifSmsshYaDSzvqWctCH;
				}
			}
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x06002D6A RID: 11626 RVA: 0x00030BAF File Offset: 0x0002EDAF
		public static EditorPlatform editorPlatform
		{
			get
			{
				if (!UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return EditorPlatform.None;
				}
				return UnityTools.bymKPWlDHZCaqFoxmYLUaTjUJzKmA;
			}
		}

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x06002D6B RID: 11627 RVA: 0x00030BBF File Offset: 0x0002EDBF
		public static bool isEditor
		{
			get
			{
				return UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut && UnityTools.RrbvqgNatjWZrjDMKjAQQEEnYzET;
			}
		}

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x06002D6C RID: 11628 RVA: 0x00030BCF File Offset: 0x0002EDCF
		public static bool isPlaying
		{
			get
			{
				return UnityTools.hqoBYGKcHPgrbArRsAAsnAFllbcW;
			}
		}

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x06002D6D RID: 11629 RVA: 0x00030BD6 File Offset: 0x0002EDD6
		public static bool isDebugBuild
		{
			get
			{
				return UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut && UnityTools.egzLCRJLffNpJRnHPXexbOurbtCI;
			}
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x06002D6E RID: 11630 RVA: 0x00030BE6 File Offset: 0x0002EDE6
		public static WebplayerPlatform webplayerPlatform
		{
			get
			{
				if (!UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return WebplayerPlatform.None;
				}
				return UnityTools.ZHnLDJLmwVegcDQBYgqZyHGirMQTA;
			}
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x06002D6F RID: 11631 RVA: 0x000AF650 File Offset: 0x000AD850
		public static bool logToDebugLog
		{
			get
			{
				if (!UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return true;
				}
				if (UnityTools.RrbvqgNatjWZrjDMKjAQQEEnYzET || Application.isEditor)
				{
					return true;
				}
				if (UnityTools.isAndroidPlatform)
				{
					return true;
				}
				Platform oiMbMYRRNifSmsshYaDSzvqWctCH = UnityTools.OiMbMYRRNifSmsshYaDSzvqWctCH;
				if (oiMbMYRRNifSmsshYaDSzvqWctCH <= Platform.OSX)
				{
					if (oiMbMYRRNifSmsshYaDSzvqWctCH != Platform.Windows && oiMbMYRRNifSmsshYaDSzvqWctCH != Platform.OSX)
					{
						goto IL_005C;
					}
				}
				else if (oiMbMYRRNifSmsshYaDSzvqWctCH != Platform.Linux)
				{
					if (oiMbMYRRNifSmsshYaDSzvqWctCH == Platform.XboxOne)
					{
						return true;
					}
					if (oiMbMYRRNifSmsshYaDSzvqWctCH != Platform.Switch)
					{
						goto IL_005C;
					}
					return true;
				}
				return UnityTools.egzLCRJLffNpJRnHPXexbOurbtCI || UnityTools.nIrqQzlYpBOezfZkJXDbMNsZFYrH == ScriptingBackend.IL2CPP;
				IL_005C:
				return UnityTools.egzLCRJLffNpJRnHPXexbOurbtCI;
			}
		}

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x06002D70 RID: 11632 RVA: 0x000AF6C4 File Offset: 0x000AD8C4
		[CustomObfuscation(rename = false)]
		internal static bool editorPlatformMatchesBuildPlatform
		{
			get
			{
				if (!UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return false;
				}
				if (!UnityTools.RrbvqgNatjWZrjDMKjAQQEEnYzET)
				{
					return true;
				}
				switch (UnityTools.bymKPWlDHZCaqFoxmYLUaTjUJzKmA)
				{
				case EditorPlatform.OSX:
					return UnityTools.OiMbMYRRNifSmsshYaDSzvqWctCH == Platform.OSX;
				case EditorPlatform.Windows:
					return UnityTools.OiMbMYRRNifSmsshYaDSzvqWctCH == Platform.Windows;
				case EditorPlatform.Linux:
					return UnityTools.OiMbMYRRNifSmsshYaDSzvqWctCH == Platform.Linux;
				default:
					return true;
				}
			}
		}

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x06002D71 RID: 11633 RVA: 0x00030BF6 File Offset: 0x0002EDF6
		public static bool isSupportedVersion3
		{
			get
			{
				return UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut && UnityTools.eWKtvUzsSqjyTfzyHkAbFLQxthiC;
			}
		}

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x06002D72 RID: 11634 RVA: 0x00030C06 File Offset: 0x0002EE06
		public static bool isSupportedVersion4
		{
			get
			{
				return UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut && UnityTools.dlgNYBdFVRygToAgdpqyahXOcMLs;
			}
		}

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x06002D73 RID: 11635 RVA: 0x00030C16 File Offset: 0x0002EE16
		public static bool supports2DColliders
		{
			get
			{
				return UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut && UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys >= UnityTools.UnityVersion.UNITY_4_3;
			}
		}

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x06002D74 RID: 11636 RVA: 0x00030C16 File Offset: 0x0002EE16
		public static bool supportsSortingLayers
		{
			get
			{
				return UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut && UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys >= UnityTools.UnityVersion.UNITY_4_3;
			}
		}

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x06002D75 RID: 11637 RVA: 0x00030C2D File Offset: 0x0002EE2D
		public static bool supportsUnityUI
		{
			get
			{
				return UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut && UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys >= UnityTools.UnityVersion.UNITY_4_6;
			}
		}

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x06002D76 RID: 11638 RVA: 0x00030C44 File Offset: 0x0002EE44
		public static bool supportsTouchControls
		{
			get
			{
				return UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut && UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys >= UnityTools.UnityVersion.UNITY_5_0;
			}
		}

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x06002D77 RID: 11639 RVA: 0x00030C5B File Offset: 0x0002EE5B
		public static bool isAndroidPlatform
		{
			get
			{
				return UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut && (UnityTools.OiMbMYRRNifSmsshYaDSzvqWctCH == Platform.Android || UnityTools.OiMbMYRRNifSmsshYaDSzvqWctCH == Platform.Ouya || UnityTools.OiMbMYRRNifSmsshYaDSzvqWctCH == Platform.AmazonFireTV || UnityTools.OiMbMYRRNifSmsshYaDSzvqWctCH == Platform.RazerForgeTV);
			}
		}

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06002D78 RID: 11640 RVA: 0x00030C8B File Offset: 0x0002EE8B
		public static bool isIOSPlatform
		{
			get
			{
				return UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut && (UnityTools.OiMbMYRRNifSmsshYaDSzvqWctCH == Platform.iOS || UnityTools.OiMbMYRRNifSmsshYaDSzvqWctCH == Platform.tvOS);
			}
		}

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x06002D79 RID: 11641 RVA: 0x00030CA9 File Offset: 0x0002EEA9
		public static bool isStandalonePlatform
		{
			get
			{
				return UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut && (UnityTools.OiMbMYRRNifSmsshYaDSzvqWctCH == Platform.Windows || UnityTools.OiMbMYRRNifSmsshYaDSzvqWctCH == Platform.Linux || UnityTools.OiMbMYRRNifSmsshYaDSzvqWctCH == Platform.OSX);
			}
		}

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06002D7A RID: 11642 RVA: 0x00030CCE File Offset: 0x0002EECE
		public static bool windowsJoystickNamesReturnsEmptyStringsIfJoystickNull
		{
			get
			{
				return UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut && UnityTools.lyAQlONpasilmzFUetOJjGOfvTrU;
			}
		}

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06002D7B RID: 11643 RVA: 0x00030CDE File Offset: 0x0002EEDE
		public static bool supportsUnityUIGraphicRaycastTarget
		{
			get
			{
				return UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut && UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys >= UnityTools.UnityVersion.UNITY_5_2;
			}
		}

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06002D7C RID: 11644 RVA: 0x00030CF5 File Offset: 0x0002EEF5
		public static bool supportsNestedPrefabs
		{
			get
			{
				return UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut && UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys >= UnityTools.UnityVersion.UNITY_2018_3;
			}
		}

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06002D7D RID: 11645 RVA: 0x00030D0C File Offset: 0x0002EF0C
		public static bool supportsWindowsAppStore
		{
			get
			{
				return UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut && (UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys < UnityTools.UnityVersion.UNITY_5_0 || UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys >= UnityTools.UnityVersion.UNITY_5_0_1);
			}
		}

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x06002D7E RID: 11646 RVA: 0x00030CDE File Offset: 0x0002EEDE
		public static bool supportsWindowsUWP
		{
			get
			{
				return UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut && UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys >= UnityTools.UnityVersion.UNITY_5_2;
			}
		}

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x06002D7F RID: 11647 RVA: 0x00030D2E File Offset: 0x0002EF2E
		public static bool supportsWindowsUWP_IL2CPP
		{
			get
			{
				return UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut && UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys >= UnityTools.UnityVersion.UNITY_5_3;
			}
		}

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x06002D80 RID: 11648 RVA: 0x00030D45 File Offset: 0x0002EF45
		public static bool supportsXboxOne
		{
			get
			{
				return UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut && UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys >= UnityTools.UnityVersion.UNITY_4_5;
			}
		}

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x06002D81 RID: 11649 RVA: 0x00030D5C File Offset: 0x0002EF5C
		public static bool supportsStadia
		{
			get
			{
				return UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut && UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys >= UnityTools.UnityVersion.UNITY_2019_3;
			}
		}

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x06002D82 RID: 11650 RVA: 0x00030D73 File Offset: 0x0002EF73
		public static bool windowsStandalone_supportsRawInputForwarding
		{
			get
			{
				return UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut && UnityTools.qJICRBwwjGxgZJSPScijEJMBIoAD;
			}
		}

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x06002D83 RID: 11651 RVA: 0x00030D83 File Offset: 0x0002EF83
		[CustomObfuscation(rename = false)]
		internal static ScriptingBackend scriptingBackend
		{
			get
			{
				return UnityTools.nIrqQzlYpBOezfZkJXDbMNsZFYrH;
			}
		}

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x06002D84 RID: 11652 RVA: 0x00030D8A File Offset: 0x0002EF8A
		[CustomObfuscation(rename = false)]
		internal static ScriptingAPILevel scriptingAPILevel
		{
			get
			{
				return UnityTools.AKqcLaVjVjsKZJfKEWlijWxbmoSO;
			}
		}

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06002D85 RID: 11653 RVA: 0x00030D91 File Offset: 0x0002EF91
		public static IExternalTools externalTools
		{
			get
			{
				if (!UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return null;
				}
				return UnityTools.NSZfqNAxhMytrrRDBlyMGlSSgyQs;
			}
		}

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06002D86 RID: 11654 RVA: 0x00030DA1 File Offset: 0x0002EFA1
		// (set) Token: 0x06002D87 RID: 11655 RVA: 0x00030DA8 File Offset: 0x0002EFA8
		internal static IAndroidFallbackPlatformHelper XOGOWpiGvHlxsjmDsbfEDIesctQS { get; set; }

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06002D88 RID: 11656 RVA: 0x00030DB0 File Offset: 0x0002EFB0
		[CustomObfuscation(rename = false)]
		internal static bool isInitialized
		{
			get
			{
				return UnityTools.kBKapwCQMFXDuJUvxJoOlaqBHcGaA;
			}
		}

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06002D89 RID: 11657 RVA: 0x00030DB7 File Offset: 0x0002EFB7
		private static bool gndUKWRWorcSDOnRbQywHuwZeDut
		{
			get
			{
				return UnityTools.eNVhrSxApzpcCAIIXjwzEpquQJriA();
			}
		}

		// Token: 0x06002D8A RID: 11658 RVA: 0x000AF71C File Offset: 0x000AD91C
		private static bool eNVhrSxApzpcCAIIXjwzEpquQJriA()
		{
			if (UnityTools.kBKapwCQMFXDuJUvxJoOlaqBHcGaA)
			{
				return true;
			}
			try
			{
				UnityTools.LZcQYYiWWjdMjWVgyhVTKSslfIdq = Application.unityVersion;
				UnityTools.ZulDderOhSZtGQbwLTiJhJWHjtRr = new UnityTools.UnityVersionClass(UnityTools.LZcQYYiWWjdMjWVgyhVTKSslfIdq);
				UnityTools.JazqSLXOJffWNNwRQXGeRPoERZSq();
				UnityTools.kBKapwCQMFXDuJUvxJoOlaqBHcGaA = true;
			}
			catch
			{
				Logger.LogError("Could not determine Unity version.");
			}
			return UnityTools.kBKapwCQMFXDuJUvxJoOlaqBHcGaA;
		}

		// Token: 0x06002D8B RID: 11659 RVA: 0x000AF77C File Offset: 0x000AD97C
		internal static void ghcFXaeluEzFoqotslqiBdlfTausB(UnityTools.htINlgmxNexIbIrQdnMVxwpDgsQg A_0)
		{
			if (!UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (A_0.gLCbelnNhuVMkXZJvErdSOyvWBau == Platform.Windows81Store)
			{
				A_0.gLCbelnNhuVMkXZJvErdSOyvWBau = Platform.WindowsUWP;
			}
			UnityTools.OiMbMYRRNifSmsshYaDSzvqWctCH = A_0.gLCbelnNhuVMkXZJvErdSOyvWBau;
			UnityTools.bymKPWlDHZCaqFoxmYLUaTjUJzKmA = A_0.MjeYNGBUNNNNRnkILMjpTlPhOFPV;
			UnityTools.RrbvqgNatjWZrjDMKjAQQEEnYzET = A_0.jWsyUfTfEOBmLvXGjNTqdlaNIlrn;
			UnityTools.ZHnLDJLmwVegcDQBYgqZyHGirMQTA = A_0.xksLLwzcAUSqSLQwLsMoNxFoPDRS;
			UnityTools.nIrqQzlYpBOezfZkJXDbMNsZFYrH = A_0.zjixhNwRLpCBbjGDJugjWDoBOhRo;
			UnityTools.AKqcLaVjVjsKZJfKEWlijWxbmoSO = A_0.pqVONUZHgyHxnWEMXfYiaBLQErKr;
			if (UnityTools.NSZfqNAxhMytrrRDBlyMGlSSgyQs != null)
			{
				UnityTools.NSZfqNAxhMytrrRDBlyMGlSSgyQs.Destroy();
			}
			UnityTools.NSZfqNAxhMytrrRDBlyMGlSSgyQs = A_0.gTrIhQbkiNQkWsbRFMNgZwgHXENi;
			UnityTools.egzLCRJLffNpJRnHPXexbOurbtCI = Debug.isDebugBuild;
			UnityTools.hqoBYGKcHPgrbArRsAAsnAFllbcW = true;
			UnityTools.UeWOojsnFdVLXWcJCcgjCOzlGGxUA();
		}

		// Token: 0x06002D8C RID: 11660 RVA: 0x00012B63 File Offset: 0x00010D63
		public static WebplayerPlatform DetermineWebplayerPlatformType(Platform platform, EditorPlatform editorPlatform)
		{
			return WebplayerPlatform.None;
		}

		// Token: 0x06002D8D RID: 11661 RVA: 0x000AF818 File Offset: 0x000ADA18
		public static bool IsUnityVersionInRange(string minVersionStr, string maxVersionStr)
		{
			if (!UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return false;
			}
			if (!string.IsNullOrEmpty(minVersionStr))
			{
				minVersionStr = Regex.Replace(minVersionStr, "[^0-9\\.a-zA-Z]", "", 1);
			}
			if (!string.IsNullOrEmpty(maxVersionStr))
			{
				maxVersionStr = Regex.Replace(maxVersionStr, "[^0-9\\.a-zA-Z]", "", 1);
			}
			int num;
			UnityTools.idGlArHQvnFweZAUZcAvkMGFMQgw(minVersionStr, out num);
			int num2;
			UnityTools.idGlArHQvnFweZAUZcAvkMGFMQgw(maxVersionStr, out num2);
			if (num > 0)
			{
				minVersionStr = num.ToString() + ".0.0b0";
			}
			if (num2 > 0)
			{
				maxVersionStr = (num2 + 1).ToString() + ".0.0b0";
			}
			bool flag = num > 0 || UnityTools.UnityVersionClass.IsValidVersionString(minVersionStr);
			bool flag2 = num2 > 0 || UnityTools.UnityVersionClass.IsValidVersionString(maxVersionStr);
			if (flag && UnityTools.ZulDderOhSZtGQbwLTiJhJWHjtRr < new UnityTools.UnityVersionClass(minVersionStr))
			{
				return false;
			}
			if (num2 > 0)
			{
				if (flag2 && UnityTools.ZulDderOhSZtGQbwLTiJhJWHjtRr >= new UnityTools.UnityVersionClass(maxVersionStr))
				{
					return false;
				}
			}
			else if (flag2 && UnityTools.ZulDderOhSZtGQbwLTiJhJWHjtRr > new UnityTools.UnityVersionClass(maxVersionStr))
			{
				return false;
			}
			return true;
		}

		// Token: 0x06002D8E RID: 11662 RVA: 0x000AF90C File Offset: 0x000ADB0C
		private static bool idGlArHQvnFweZAUZcAvkMGFMQgw(string A_0, out int A_1)
		{
			A_1 = 0;
			if (string.IsNullOrEmpty(A_0))
			{
				return false;
			}
			Match match = Regex.Match(A_0, "([0-9]+)[.]*[xX]");
			return match.Success && int.TryParse(match.Groups[1].Value, ref A_1);
		}

		// Token: 0x06002D8F RID: 11663 RVA: 0x00030DBE File Offset: 0x0002EFBE
		private static void JazqSLXOJffWNNwRQXGeRPoERZSq()
		{
			UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys = UnityTools.dGIZzNoYzRHpuWbPRFBZJXGMLSrI(Application.unityVersion);
			if (UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys >= UnityTools.UnityVersion.UNITY_3_5 && UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys < UnityTools.UnityVersion.UNITY_4_0)
			{
				UnityTools.eWKtvUzsSqjyTfzyHkAbFLQxthiC = true;
				return;
			}
			if (UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys >= UnityTools.UnityVersion.UNITY_4_0)
			{
				UnityTools.dlgNYBdFVRygToAgdpqyahXOcMLs = true;
			}
		}

		// Token: 0x06002D90 RID: 11664 RVA: 0x000AF958 File Offset: 0x000ADB58
		private static UnityTools.UnityVersion dGIZzNoYzRHpuWbPRFBZJXGMLSrI(string A_0)
		{
			if (string.IsNullOrEmpty(A_0))
			{
				return UnityTools.UnityVersion.Unknown;
			}
			string[] array = A_0.Split(new char[] { '.' });
			int num = array.Length;
			if (num >= 2)
			{
				int num2 = -1;
				string text = string.Empty;
				int num3;
				int.TryParse(array[0], ref num3);
				int num4;
				int.TryParse(array[1], ref num4);
				bool flag = false;
				int num5 = 0;
				if (num >= 3)
				{
					text = array[2];
					if (text.IndexOf('p', 0) >= 1)
					{
						flag = true;
					}
					if (!flag)
					{
						if (text != string.Empty)
						{
							int.TryParse(text.get_Chars(0).ToString() ?? "", ref num2);
						}
					}
					else
					{
						string[] array2 = text.Split(new char[] { 'p' });
						if (array2.Length != 0)
						{
							int.TryParse(array2[0].get_Chars(0).ToString() ?? "", ref num2);
						}
						if (array2.Length > 1)
						{
							int.TryParse(array2[1].get_Chars(0).ToString() ?? "", ref num5);
						}
					}
				}
				if (num3 == 2)
				{
					if (num4 == 6)
					{
						if (num2 == 1)
						{
							return UnityTools.UnityVersion.UNITY_2_6_1;
						}
						return UnityTools.UnityVersion.UNITY_2_6;
					}
				}
				else if (num3 == 3)
				{
					if (num4 == 0)
					{
						if (num2 == 0)
						{
							return UnityTools.UnityVersion.UNITY_3_0_0;
						}
						return UnityTools.UnityVersion.UNITY_3_0;
					}
					else
					{
						if (num4 == 1)
						{
							return UnityTools.UnityVersion.UNITY_3_1;
						}
						if (num4 == 2)
						{
							return UnityTools.UnityVersion.UNITY_3_2;
						}
						if (num4 == 3)
						{
							return UnityTools.UnityVersion.UNITY_3_3;
						}
						if (num4 == 4)
						{
							return UnityTools.UnityVersion.UNITY_3_4;
						}
						if (num4 != 5)
						{
							return UnityTools.UnityVersion.UNITY_3_5_7;
						}
						if (num2 == 2)
						{
							return UnityTools.UnityVersion.UNITY_3_5_2;
						}
						if (num2 == 7)
						{
							return UnityTools.UnityVersion.UNITY_3_5_7;
						}
						return UnityTools.UnityVersion.UNITY_3_5;
					}
				}
				else if (num3 == 4)
				{
					if (num4 == 0)
					{
						if (num2 == 1)
						{
							return UnityTools.UnityVersion.UNITY_4_0_1;
						}
						return UnityTools.UnityVersion.UNITY_4_0;
					}
					else
					{
						if (num4 == 1)
						{
							return UnityTools.UnityVersion.UNITY_4_1;
						}
						if (num4 == 2)
						{
							return UnityTools.UnityVersion.UNITY_4_2;
						}
						if (num4 == 3)
						{
							return UnityTools.UnityVersion.UNITY_4_3;
						}
						if (num4 == 4)
						{
							return UnityTools.UnityVersion.UNITY_4_4;
						}
						if (num4 == 5)
						{
							return UnityTools.UnityVersion.UNITY_4_5;
						}
						if (num4 == 6)
						{
							if (num2 == 3)
							{
								if (flag && num5 == 1)
								{
									return UnityTools.UnityVersion.UNITY_4_6_3p1;
								}
							}
							else if (num2 > 3)
							{
								return UnityTools.UnityVersion.UNITY_4_6_3p1Plus;
							}
							return UnityTools.UnityVersion.UNITY_4_6;
						}
						if (num4 == 7)
						{
							return UnityTools.UnityVersion.UNITY_4_7;
						}
						if (num4 == 8)
						{
							return UnityTools.UnityVersion.UNITY_4_8;
						}
						if (num4 == 9)
						{
							return UnityTools.UnityVersion.UNITY_4_9;
						}
						return UnityTools.UnityVersion.UNITY_4_0;
					}
				}
				else if (num3 == 5)
				{
					if (num4 == 0)
					{
						if (num2 == 0)
						{
							if (flag)
							{
								if (num5 == 1)
								{
									return UnityTools.UnityVersion.UNITY_5_0_0p1;
								}
								return UnityTools.UnityVersion.UNITY_5_0_0p1Plus;
							}
						}
						else
						{
							if (num2 == 1)
							{
								return UnityTools.UnityVersion.UNITY_5_0_1;
							}
							if (num2 == 2)
							{
								return UnityTools.UnityVersion.UNITY_5_0_2;
							}
						}
						return UnityTools.UnityVersion.UNITY_5_0;
					}
					if (num4 == 1)
					{
						return UnityTools.UnityVersion.UNITY_5_1;
					}
					if (num4 == 2)
					{
						return UnityTools.UnityVersion.UNITY_5_2;
					}
					if (num4 == 3)
					{
						return UnityTools.UnityVersion.UNITY_5_3;
					}
					if (num4 == 4)
					{
						return UnityTools.UnityVersion.UNITY_5_4;
					}
					if (num4 == 5)
					{
						return UnityTools.UnityVersion.UNITY_5_5;
					}
					if (num4 == 6)
					{
						return UnityTools.UnityVersion.UNITY_5_6;
					}
					if (num4 == 7)
					{
						return UnityTools.UnityVersion.UNITY_5_7;
					}
					if (num4 == 8)
					{
						return UnityTools.UnityVersion.UNITY_5_8;
					}
					if (num4 == 9)
					{
						return UnityTools.UnityVersion.UNITY_5_9;
					}
					return UnityTools.UnityVersion.UNITY_5_0;
				}
				else if (num3 == 2017)
				{
					if (num4 == 0)
					{
						return UnityTools.UnityVersion.UNITY_2017_0;
					}
					if (num4 == 1)
					{
						return UnityTools.UnityVersion.UNITY_2017_1;
					}
					if (num4 == 2)
					{
						return UnityTools.UnityVersion.UNITY_2017_2;
					}
					if (num4 == 3)
					{
						return UnityTools.UnityVersion.UNITY_2017_3;
					}
					if (num4 == 4)
					{
						return UnityTools.UnityVersion.UNITY_2017_4;
					}
					if (num4 == 5)
					{
						return UnityTools.UnityVersion.UNITY_2017_5;
					}
					if (num4 == 6)
					{
						return UnityTools.UnityVersion.UNITY_2017_6;
					}
					if (num4 == 7)
					{
						return UnityTools.UnityVersion.UNITY_2017_7;
					}
					if (num4 == 8)
					{
						return UnityTools.UnityVersion.UNITY_2017_8;
					}
					if (num4 == 9)
					{
						return UnityTools.UnityVersion.UNITY_2017_9;
					}
					return UnityTools.UnityVersion.UNITY_2017_0;
				}
				else if (num3 == 2018)
				{
					if (num4 == 0)
					{
						return UnityTools.UnityVersion.UNITY_2018_0;
					}
					if (num4 == 1)
					{
						return UnityTools.UnityVersion.UNITY_2018_1;
					}
					if (num4 == 2)
					{
						return UnityTools.UnityVersion.UNITY_2018_2;
					}
					if (num4 == 3)
					{
						return UnityTools.UnityVersion.UNITY_2018_3;
					}
					if (num4 == 4)
					{
						return UnityTools.UnityVersion.UNITY_2018_4;
					}
					if (num4 == 5)
					{
						return UnityTools.UnityVersion.UNITY_2018_5;
					}
					if (num4 == 6)
					{
						return UnityTools.UnityVersion.UNITY_2018_6;
					}
					if (num4 == 7)
					{
						return UnityTools.UnityVersion.UNITY_2018_7;
					}
					if (num4 == 8)
					{
						return UnityTools.UnityVersion.UNITY_2018_8;
					}
					if (num4 == 9)
					{
						return UnityTools.UnityVersion.UNITY_2018_9;
					}
					return UnityTools.UnityVersion.UNITY_2018_0;
				}
				else if (num3 == 2019)
				{
					if (num4 == 0)
					{
						return UnityTools.UnityVersion.UNITY_2019_0;
					}
					if (num4 == 1)
					{
						return UnityTools.UnityVersion.UNITY_2019_1;
					}
					if (num4 == 2)
					{
						return UnityTools.UnityVersion.UNITY_2019_2;
					}
					if (num4 == 3)
					{
						return UnityTools.UnityVersion.UNITY_2019_3;
					}
					if (num4 == 4)
					{
						return UnityTools.UnityVersion.UNITY_2019_4;
					}
					if (num4 == 5)
					{
						return UnityTools.UnityVersion.UNITY_2019_5;
					}
					if (num4 == 6)
					{
						return UnityTools.UnityVersion.UNITY_2019_6;
					}
					if (num4 == 7)
					{
						return UnityTools.UnityVersion.UNITY_2019_7;
					}
					if (num4 == 8)
					{
						return UnityTools.UnityVersion.UNITY_2019_8;
					}
					if (num4 == 9)
					{
						return UnityTools.UnityVersion.UNITY_2019_9;
					}
					return UnityTools.UnityVersion.UNITY_2019_0;
				}
				else if (num3 == 2020)
				{
					if (num4 == 0)
					{
						return UnityTools.UnityVersion.UNITY_2020_0;
					}
					if (num4 == 1)
					{
						return UnityTools.UnityVersion.UNITY_2020_1;
					}
					if (num4 == 2)
					{
						return UnityTools.UnityVersion.UNITY_2020_2;
					}
					if (num4 == 3)
					{
						return UnityTools.UnityVersion.UNITY_2020_3;
					}
					if (num4 == 4)
					{
						return UnityTools.UnityVersion.UNITY_2020_4;
					}
					if (num4 == 5)
					{
						return UnityTools.UnityVersion.UNITY_2020_5;
					}
					if (num4 == 6)
					{
						return UnityTools.UnityVersion.UNITY_2020_6;
					}
					if (num4 == 7)
					{
						return UnityTools.UnityVersion.UNITY_2020_7;
					}
					if (num4 == 8)
					{
						return UnityTools.UnityVersion.UNITY_2020_8;
					}
					if (num4 == 9)
					{
						return UnityTools.UnityVersion.UNITY_2020_9;
					}
					return UnityTools.UnityVersion.UNITY_2020_0;
				}
				else if (num3 == 2021)
				{
					if (num4 == 0)
					{
						return UnityTools.UnityVersion.UNITY_2021_0;
					}
					if (num4 == 1)
					{
						return UnityTools.UnityVersion.UNITY_2021_1;
					}
					if (num4 == 2)
					{
						return UnityTools.UnityVersion.UNITY_2021_2;
					}
					if (num4 == 3)
					{
						return UnityTools.UnityVersion.UNITY_2021_3;
					}
					if (num4 == 4)
					{
						return UnityTools.UnityVersion.UNITY_2021_4;
					}
					if (num4 == 5)
					{
						return UnityTools.UnityVersion.UNITY_2021_5;
					}
					if (num4 == 6)
					{
						return UnityTools.UnityVersion.UNITY_2021_6;
					}
					if (num4 == 7)
					{
						return UnityTools.UnityVersion.UNITY_2021_7;
					}
					if (num4 == 8)
					{
						return UnityTools.UnityVersion.UNITY_2021_8;
					}
					if (num4 == 9)
					{
						return UnityTools.UnityVersion.UNITY_2021_9;
					}
					return UnityTools.UnityVersion.UNITY_2021_0;
				}
				else if (num3 == 2022)
				{
					if (num4 == 0)
					{
						return UnityTools.UnityVersion.UNITY_2022_0;
					}
					if (num4 == 1)
					{
						return UnityTools.UnityVersion.UNITY_2022_1;
					}
					if (num4 == 2)
					{
						return UnityTools.UnityVersion.UNITY_2022_2;
					}
					if (num4 == 3)
					{
						return UnityTools.UnityVersion.UNITY_2022_3;
					}
					if (num4 == 4)
					{
						return UnityTools.UnityVersion.UNITY_2022_4;
					}
					if (num4 == 5)
					{
						return UnityTools.UnityVersion.UNITY_2022_5;
					}
					if (num4 == 6)
					{
						return UnityTools.UnityVersion.UNITY_2022_6;
					}
					if (num4 == 7)
					{
						return UnityTools.UnityVersion.UNITY_2022_7;
					}
					if (num4 == 8)
					{
						return UnityTools.UnityVersion.UNITY_2022_8;
					}
					if (num4 == 9)
					{
						return UnityTools.UnityVersion.UNITY_2022_9;
					}
					return UnityTools.UnityVersion.UNITY_2022_0;
				}
				else if (num3 == 2023)
				{
					if (num4 == 0)
					{
						return UnityTools.UnityVersion.UNITY_2023_0;
					}
					if (num4 == 1)
					{
						return UnityTools.UnityVersion.UNITY_2023_1;
					}
					if (num4 == 2)
					{
						return UnityTools.UnityVersion.UNITY_2023_2;
					}
					if (num4 == 3)
					{
						return UnityTools.UnityVersion.UNITY_2023_3;
					}
					if (num4 == 4)
					{
						return UnityTools.UnityVersion.UNITY_2023_4;
					}
					if (num4 == 5)
					{
						return UnityTools.UnityVersion.UNITY_2023_5;
					}
					if (num4 == 6)
					{
						return UnityTools.UnityVersion.UNITY_2023_6;
					}
					if (num4 == 7)
					{
						return UnityTools.UnityVersion.UNITY_2023_7;
					}
					if (num4 == 8)
					{
						return UnityTools.UnityVersion.UNITY_2023_8;
					}
					if (num4 == 9)
					{
						return UnityTools.UnityVersion.UNITY_2023_9;
					}
					return UnityTools.UnityVersion.UNITY_2023_0;
				}
				else if (num3 == 2024)
				{
					if (num4 == 0)
					{
						return UnityTools.UnityVersion.UNITY_2024_0;
					}
					if (num4 == 1)
					{
						return UnityTools.UnityVersion.UNITY_2024_1;
					}
					if (num4 == 2)
					{
						return UnityTools.UnityVersion.UNITY_2024_2;
					}
					if (num4 == 3)
					{
						return UnityTools.UnityVersion.UNITY_2024_3;
					}
					if (num4 == 4)
					{
						return UnityTools.UnityVersion.UNITY_2024_4;
					}
					if (num4 == 5)
					{
						return UnityTools.UnityVersion.UNITY_2024_5;
					}
					if (num4 == 6)
					{
						return UnityTools.UnityVersion.UNITY_2024_6;
					}
					if (num4 == 7)
					{
						return UnityTools.UnityVersion.UNITY_2024_7;
					}
					if (num4 == 8)
					{
						return UnityTools.UnityVersion.UNITY_2024_8;
					}
					if (num4 == 9)
					{
						return UnityTools.UnityVersion.UNITY_2024_9;
					}
					return UnityTools.UnityVersion.UNITY_2024_0;
				}
				else if (num3 == 2025)
				{
					if (num4 == 0)
					{
						return UnityTools.UnityVersion.UNITY_2025_0;
					}
					if (num4 == 1)
					{
						return UnityTools.UnityVersion.UNITY_2025_1;
					}
					if (num4 == 2)
					{
						return UnityTools.UnityVersion.UNITY_2025_2;
					}
					if (num4 == 3)
					{
						return UnityTools.UnityVersion.UNITY_2025_3;
					}
					if (num4 == 4)
					{
						return UnityTools.UnityVersion.UNITY_2025_4;
					}
					if (num4 == 5)
					{
						return UnityTools.UnityVersion.UNITY_2025_5;
					}
					if (num4 == 6)
					{
						return UnityTools.UnityVersion.UNITY_2025_6;
					}
					if (num4 == 7)
					{
						return UnityTools.UnityVersion.UNITY_2025_7;
					}
					if (num4 == 8)
					{
						return UnityTools.UnityVersion.UNITY_2025_8;
					}
					if (num4 == 9)
					{
						return UnityTools.UnityVersion.UNITY_2025_9;
					}
					return UnityTools.UnityVersion.UNITY_2025_0;
				}
			}
			return UnityTools.UnityVersion.Unknown;
		}

		// Token: 0x06002D91 RID: 11665 RVA: 0x000AFEA4 File Offset: 0x000AE0A4
		private static UnityTools.UnityVersion oHNWERdhCfAYeUNDbbLswRDrhsfg(int A_0)
		{
			switch (A_0)
			{
			case 3:
				return UnityTools.UnityVersion.UNITY_3_0;
			case 4:
				return UnityTools.UnityVersion.UNITY_4_0;
			case 5:
				return UnityTools.UnityVersion.UNITY_5_0;
			default:
				switch (A_0)
				{
				case 2017:
					return UnityTools.UnityVersion.UNITY_2017_0;
				case 2018:
					return UnityTools.UnityVersion.UNITY_2018_0;
				case 2019:
					return UnityTools.UnityVersion.UNITY_2019_0;
				case 2020:
					return UnityTools.UnityVersion.UNITY_2020_0;
				case 2021:
					return UnityTools.UnityVersion.UNITY_2021_0;
				case 2022:
					return UnityTools.UnityVersion.UNITY_2022_0;
				case 2023:
					return UnityTools.UnityVersion.UNITY_2023_0;
				case 2024:
					return UnityTools.UnityVersion.UNITY_2024_0;
				case 2025:
					return UnityTools.UnityVersion.UNITY_2025_0;
				default:
					return UnityTools.UnityVersion.Unknown;
				}
				break;
			}
		}

		// Token: 0x06002D92 RID: 11666 RVA: 0x000AFF24 File Offset: 0x000AE124
		private static UnityTools.UnityVersion xyIxMiohHyiRMOLKoEJjOajBmNfl(int A_0)
		{
			switch (A_0)
			{
			case 3:
				return UnityTools.UnityVersion.UNITY_3_MAX;
			case 4:
				return UnityTools.UnityVersion.UNITY_4_MAX;
			case 5:
				return UnityTools.UnityVersion.UNITY_5_MAX;
			default:
				switch (A_0)
				{
				case 2017:
					return UnityTools.UnityVersion.UNITY_2017_MAX;
				case 2018:
					return UnityTools.UnityVersion.UNITY_2018_MAX;
				case 2019:
					return UnityTools.UnityVersion.UNITY_2019_MAX;
				case 2020:
					return UnityTools.UnityVersion.UNITY_2020_MAX;
				case 2021:
					return UnityTools.UnityVersion.UNITY_2021_MAX;
				case 2022:
					return UnityTools.UnityVersion.UNITY_2022_MAX;
				case 2023:
					return UnityTools.UnityVersion.UNITY_2023_MAX;
				case 2024:
					return UnityTools.UnityVersion.UNITY_2024_MAX;
				case 2025:
					return UnityTools.UnityVersion.UNITY_2025_MAX;
				default:
					return UnityTools.UnityVersion.Unknown;
				}
				break;
			}
		}

		// Token: 0x06002D93 RID: 11667 RVA: 0x000AFFA8 File Offset: 0x000AE1A8
		private static void UeWOojsnFdVLXWcJCcgjCOzlGGxUA()
		{
			Platform oiMbMYRRNifSmsshYaDSzvqWctCH = UnityTools.OiMbMYRRNifSmsshYaDSzvqWctCH;
			if (oiMbMYRRNifSmsshYaDSzvqWctCH <= Platform.Linux)
			{
				if (oiMbMYRRNifSmsshYaDSzvqWctCH != Platform.Windows)
				{
					if (oiMbMYRRNifSmsshYaDSzvqWctCH == Platform.Linux)
					{
						UnityTools.ijUIxTsIJkpVErgDvXmZdyvIBffR = true;
					}
				}
				else if ((UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys >= UnityTools.UnityVersion.UNITY_4_6_3p1 && UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys < UnityTools.UnityVersion.UNITY_5_0) || UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys >= UnityTools.UnityVersion.UNITY_5_0_0p1)
				{
					UnityTools.lyAQlONpasilmzFUetOJjGOfvTrU = true;
					UnityTools.hroSPTGeJBBeTAMXoUPltuHsHIegA = true;
				}
			}
			else
			{
				if (oiMbMYRRNifSmsshYaDSzvqWctCH != Platform.Android)
				{
					if (oiMbMYRRNifSmsshYaDSzvqWctCH == Platform.PS4)
					{
						UnityTools.hroSPTGeJBBeTAMXoUPltuHsHIegA = true;
						UnityTools.hWFhdYjFhagjhbPHHTJdoyZQubhvA = "Empty";
						UnityTools.XcwctspvXUFVkwfDwKPwEYmMfyAP = true;
						goto IL_0079;
					}
					if (oiMbMYRRNifSmsshYaDSzvqWctCH - Platform.AmazonFireTV > 1)
					{
						goto IL_0079;
					}
				}
				UnityTools.hroSPTGeJBBeTAMXoUPltuHsHIegA = true;
				UnityTools.ijUIxTsIJkpVErgDvXmZdyvIBffR = true;
			}
			IL_0079:
			if (UnityTools.RrbvqgNatjWZrjDMKjAQQEEnYzET && UnityTools.bymKPWlDHZCaqFoxmYLUaTjUJzKmA == EditorPlatform.Windows && ((UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys >= UnityTools.UnityVersion.UNITY_4_6_3p1 && UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys < UnityTools.UnityVersion.UNITY_5_0) || UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys >= UnityTools.UnityVersion.UNITY_5_0_0p1))
			{
				UnityTools.lyAQlONpasilmzFUetOJjGOfvTrU = true;
				UnityTools.hroSPTGeJBBeTAMXoUPltuHsHIegA = true;
			}
			if ((!UnityTools.RrbvqgNatjWZrjDMKjAQQEEnYzET && UnityTools.OiMbMYRRNifSmsshYaDSzvqWctCH == Platform.Windows) || (UnityTools.RrbvqgNatjWZrjDMKjAQQEEnYzET && UnityTools.bymKPWlDHZCaqFoxmYLUaTjUJzKmA == EditorPlatform.Windows))
			{
				UnityTools.qJICRBwwjGxgZJSPScijEJMBIoAD = UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys >= UnityTools.UnityVersion.UNITY_2021_2;
			}
		}

		// Token: 0x06002D94 RID: 11668 RVA: 0x00030DF6 File Offset: 0x0002EFF6
		internal static Type VJkGcrJzjhQThTAiIkqOKMNpPqvfb(ipZtnVdGVMAExagGzEAdPjEdIakT A_0)
		{
			if (!UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return null;
			}
			if (UnityTools.zJYnMAaFmiDUwDPJmxyzDaZblcys >= UnityTools.UnityVersion.UNITY_4_3)
			{
				return UnityTools.CskiaUzgtBAfbOJsuivkCnsWEwFCA(A_0);
			}
			return null;
		}

		// Token: 0x06002D95 RID: 11669 RVA: 0x000B0094 File Offset: 0x000AE294
		private static Type CskiaUzgtBAfbOJsuivkCnsWEwFCA(ipZtnVdGVMAExagGzEAdPjEdIakT A_0)
		{
			if (A_0 == ipZtnVdGVMAExagGzEAdPjEdIakT.RigidbodyInterpolation2D)
			{
				return typeof(RigidbodyInterpolation2D);
			}
			if (A_0 == ipZtnVdGVMAExagGzEAdPjEdIakT.RigidbodySleepMode2D)
			{
				return typeof(RigidbodySleepMode2D);
			}
			if (A_0 == ipZtnVdGVMAExagGzEAdPjEdIakT.CollisionDetectionMode2D)
			{
				return typeof(CollisionDetectionMode2D);
			}
			if (A_0 == ipZtnVdGVMAExagGzEAdPjEdIakT.PhysicsMaterial2D)
			{
				return typeof(PhysicsMaterial2D);
			}
			if (A_0 == ipZtnVdGVMAExagGzEAdPjEdIakT.Collider2D)
			{
				return typeof(Collider2D);
			}
			return null;
		}

		// Token: 0x06002D96 RID: 11670 RVA: 0x000B00EC File Offset: 0x000AE2EC
		public static List<string> GetCurrentPlatformResourecesDLLPaths()
		{
			if (!UnityTools.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return null;
			}
			List<string> list = new List<string>();
			Platform platform = UnityTools.platform;
			if (platform != Platform.Windows)
			{
				if (platform != Platform.OSX)
				{
					if (platform == Platform.Linux)
					{
						list.Add("Libs/Rewired_Linux");
					}
				}
				else
				{
					list.Add("Libs/Rewired_OSX");
				}
			}
			else
			{
				list.Add("Libs/Rewired_Windows");
			}
			return list;
		}

		// Token: 0x06002D97 RID: 11671 RVA: 0x000B0144 File Offset: 0x000AE344
		public static Transform FindTransformInChildren(Transform transform, string name)
		{
			if (transform == null)
			{
				return null;
			}
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (child.name == name)
				{
					return child;
				}
				Transform transform2 = UnityTools.FindTransformInChildren(child, name);
				if (transform2 != null)
				{
					return transform2;
				}
			}
			return null;
		}

		// Token: 0x06002D98 RID: 11672 RVA: 0x00030E12 File Offset: 0x0002F012
		public static Transform FindTransformInChildren(GameObject gameObject, string name)
		{
			if (gameObject == null)
			{
				return null;
			}
			return UnityTools.FindTransformInChildren(gameObject.transform, name);
		}

		// Token: 0x06002D99 RID: 11673 RVA: 0x000B019C File Offset: 0x000AE39C
		public static GameObject FindGameObjectInChildren(GameObject gameObject, string name)
		{
			if (gameObject == null)
			{
				return null;
			}
			Transform transform = UnityTools.FindTransformInChildren(gameObject.transform, name);
			if (!(transform != null))
			{
				return null;
			}
			return transform.gameObject;
		}

		// Token: 0x06002D9A RID: 11674 RVA: 0x000B01D4 File Offset: 0x000AE3D4
		public static GameObject FindGameObjectInChildren(Transform transform, string name)
		{
			if (transform == null)
			{
				return null;
			}
			Transform transform2 = UnityTools.FindTransformInChildren(transform, name);
			if (transform2 == null)
			{
				return null;
			}
			return transform2.gameObject;
		}

		// Token: 0x06002D9B RID: 11675 RVA: 0x000B0208 File Offset: 0x000AE408
		public static T GetComponent<T>(Transform transform) where T : class
		{
			if (transform == null)
			{
				return default(T);
			}
			return UnityTools.GetComponent<T>(transform.gameObject);
		}

		// Token: 0x06002D9C RID: 11676 RVA: 0x000B0208 File Offset: 0x000AE408
		public static T GetComponent<T>(Component component) where T : class
		{
			if (component == null)
			{
				return default(T);
			}
			return UnityTools.GetComponent<T>(component.gameObject);
		}

		// Token: 0x06002D9D RID: 11677 RVA: 0x000B0234 File Offset: 0x000AE434
		public static T GetComponent<T>(GameObject gameObject) where T : class
		{
			if (gameObject == null)
			{
				return default(T);
			}
			return UnityTools.EJPXvWIcHqlluitwWFsCuBfiwSrN<T>(gameObject.GetComponent(typeof(T)) as T);
		}

		// Token: 0x06002D9E RID: 11678 RVA: 0x000B0274 File Offset: 0x000AE474
		public static T GetComponent<T>(Transform transform, bool includeInactive) where T : class
		{
			if (transform == null)
			{
				return default(T);
			}
			return UnityTools.GetComponent<T>(transform.gameObject, includeInactive);
		}

		// Token: 0x06002D9F RID: 11679 RVA: 0x000B0274 File Offset: 0x000AE474
		public static T GetComponent<T>(Component component, bool includeInactive) where T : class
		{
			if (component == null)
			{
				return default(T);
			}
			return UnityTools.GetComponent<T>(component.gameObject, includeInactive);
		}

		// Token: 0x06002DA0 RID: 11680 RVA: 0x000B02A0 File Offset: 0x000AE4A0
		public static T GetComponent<T>(GameObject gameObject, bool includeInactive) where T : class
		{
			if (gameObject == null)
			{
				return default(T);
			}
			using (TempListPool.TList<Component> tlist = TempListPool.GetTList<Component>())
			{
				List<Component> list = tlist.list;
				UnityTools.GetComponents(gameObject, list, false);
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					T t = list[i] as T;
					if (!UnityTools.IsNullOrDestroyed<T>(t) && (includeInactive || UnityTools.IsEnabled(list[i])))
					{
						return t;
					}
				}
			}
			return default(T);
		}

		// Token: 0x06002DA1 RID: 11681 RVA: 0x00030E2B File Offset: 0x0002F02B
		public static Component GetComponent(Transform transform, Type type, bool includeInactive)
		{
			if (transform == null)
			{
				return null;
			}
			return UnityTools.GetComponent(transform.gameObject, type, includeInactive);
		}

		// Token: 0x06002DA2 RID: 11682 RVA: 0x00030E2B File Offset: 0x0002F02B
		public static Component GetComponent(Component component, Type type, bool includeInactive)
		{
			if (component == null)
			{
				return null;
			}
			return UnityTools.GetComponent(component.gameObject, type, includeInactive);
		}

		// Token: 0x06002DA3 RID: 11683 RVA: 0x000B034C File Offset: 0x000AE54C
		public static Component GetComponent(GameObject gameObject, Type type, bool includeInactive)
		{
			if (gameObject == null)
			{
				return null;
			}
			using (TempListPool.TList<Component> tlist = TempListPool.GetTList<Component>())
			{
				List<Component> list = tlist.list;
				UnityTools.GetComponents(gameObject, list, false);
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					if (ReflectionTools.DoesTypeImplement(list[i].GetType(), type) && (includeInactive || UnityTools.IsEnabled(list[i])))
					{
						return list[i];
					}
				}
			}
			return null;
		}

		// Token: 0x06002DA4 RID: 11684 RVA: 0x00030E45 File Offset: 0x0002F045
		public static Component GetComponent(Transform transform, Type type)
		{
			if (transform == null)
			{
				return null;
			}
			return UnityTools.GetComponent(transform.gameObject, type);
		}

		// Token: 0x06002DA5 RID: 11685 RVA: 0x00030E45 File Offset: 0x0002F045
		public static Component GetComponent(Component component, Type type)
		{
			if (component == null)
			{
				return null;
			}
			return UnityTools.GetComponent(component.gameObject, type);
		}

		// Token: 0x06002DA6 RID: 11686 RVA: 0x000B03E0 File Offset: 0x000AE5E0
		public static Component GetComponent(GameObject gameObject, Type type)
		{
			if (gameObject == null)
			{
				return null;
			}
			using (TempListPool.TList<Component> tlist = TempListPool.GetTList<Component>())
			{
				List<Component> list = tlist.list;
				UnityTools.GetComponents(gameObject, list, false);
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					if (ReflectionTools.DoesTypeImplement(list[i].GetType(), type))
					{
						return list[i];
					}
				}
			}
			return null;
		}

		// Token: 0x06002DA7 RID: 11687 RVA: 0x000B0460 File Offset: 0x000AE660
		public static T GetComponentInChildren<T>(GameObject gameObject) where T : class
		{
			if (gameObject == null)
			{
				return default(T);
			}
			return UnityTools.GetComponentInChildren<T>(gameObject.transform);
		}

		// Token: 0x06002DA8 RID: 11688 RVA: 0x000B048C File Offset: 0x000AE68C
		public static T GetComponentInChildren<T>(Component component) where T : class
		{
			if (component == null)
			{
				return default(T);
			}
			return UnityTools.GetComponentInChildren<T>(component.transform);
		}

		// Token: 0x06002DA9 RID: 11689 RVA: 0x000B04B8 File Offset: 0x000AE6B8
		public static T GetComponentInChildren<T>(Transform transform) where T : class
		{
			if (transform == null)
			{
				return default(T);
			}
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = transform.GetChild(i);
				T component = UnityTools.GetComponent<T>(child);
				if (!UnityTools.IsNullOrDestroyed<T>(component))
				{
					return component;
				}
				T componentInChildren = UnityTools.GetComponentInChildren<T>(child);
				if (!UnityTools.IsNullOrDestroyed<T>(componentInChildren))
				{
					return componentInChildren;
				}
			}
			return default(T);
		}

		// Token: 0x06002DAA RID: 11690 RVA: 0x000B0524 File Offset: 0x000AE724
		public static T GetComponentInChildren<T>(GameObject gameObject, bool includeInactive) where T : class
		{
			if (gameObject == null)
			{
				return default(T);
			}
			return UnityTools.GetComponentInChildren<T>(gameObject.transform, includeInactive);
		}

		// Token: 0x06002DAB RID: 11691 RVA: 0x000B0550 File Offset: 0x000AE750
		public static T GetComponentInChildren<T>(Component component, bool includeInactive) where T : class
		{
			if (component == null)
			{
				return default(T);
			}
			return UnityTools.GetComponentInChildren<T>(component.transform, includeInactive);
		}

		// Token: 0x06002DAC RID: 11692 RVA: 0x000B057C File Offset: 0x000AE77C
		public static T GetComponentInChildren<T>(Transform transform, bool includeInactive) where T : class
		{
			if (transform == null)
			{
				return default(T);
			}
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = transform.GetChild(i);
				T component = UnityTools.GetComponent<T>(child, includeInactive);
				if (!UnityTools.IsNullOrDestroyed<T>(component))
				{
					return component;
				}
				T componentInChildren = UnityTools.GetComponentInChildren<T>(child, includeInactive);
				if (!UnityTools.IsNullOrDestroyed<T>(componentInChildren))
				{
					return componentInChildren;
				}
			}
			return default(T);
		}

		// Token: 0x06002DAD RID: 11693 RVA: 0x00030E5E File Offset: 0x0002F05E
		public static Component GetComponentInChildren(GameObject gameObject, Type type)
		{
			if (gameObject == null)
			{
				return null;
			}
			return UnityTools.GetComponentInChildren(gameObject.transform, type);
		}

		// Token: 0x06002DAE RID: 11694 RVA: 0x00030E77 File Offset: 0x0002F077
		public static Component GetComponentInChildren(Component component, Type type)
		{
			if (component == null)
			{
				return null;
			}
			return UnityTools.GetComponentInChildren(component.transform, type);
		}

		// Token: 0x06002DAF RID: 11695 RVA: 0x000B05EC File Offset: 0x000AE7EC
		public static Component GetComponentInChildren(Transform transform, Type type)
		{
			if (transform == null)
			{
				return null;
			}
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = transform.GetChild(i);
				Component component = UnityTools.GetComponent(child, type);
				if (!UnityTools.IsNullOrDestroyed<Component>(component))
				{
					return component;
				}
				Component componentInChildren = UnityTools.GetComponentInChildren(child, type);
				if (!UnityTools.IsNullOrDestroyed<Component>(componentInChildren))
				{
					return componentInChildren;
				}
			}
			return null;
		}

		// Token: 0x06002DB0 RID: 11696 RVA: 0x00030E90 File Offset: 0x0002F090
		public static Component GetComponentInChildren(GameObject gameObject, Type type, bool includeInactive)
		{
			if (gameObject == null)
			{
				return null;
			}
			return UnityTools.GetComponentInChildren(gameObject.transform, type, includeInactive);
		}

		// Token: 0x06002DB1 RID: 11697 RVA: 0x00030EAA File Offset: 0x0002F0AA
		public static Component GetComponentInChildren(Component component, Type type, bool includeInactive)
		{
			if (component == null)
			{
				return null;
			}
			return UnityTools.GetComponentInChildren(component.transform, type, includeInactive);
		}

		// Token: 0x06002DB2 RID: 11698 RVA: 0x000B0648 File Offset: 0x000AE848
		public static Component GetComponentInChildren(Transform transform, Type type, bool includeInactive)
		{
			if (transform == null)
			{
				return null;
			}
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = transform.GetChild(i);
				Component component = UnityTools.GetComponent(child, type, includeInactive);
				if (!UnityTools.IsNullOrDestroyed<Component>(component))
				{
					return component;
				}
				Component componentInChildren = UnityTools.GetComponentInChildren(child, type);
				if (!UnityTools.IsNullOrDestroyed<Component>(componentInChildren))
				{
					return componentInChildren;
				}
			}
			return null;
		}

		// Token: 0x06002DB3 RID: 11699 RVA: 0x000B06A4 File Offset: 0x000AE8A4
		public static T GetComponentInSelfOrChildren<T>(Transform transform) where T : class
		{
			if (transform == null)
			{
				return default(T);
			}
			return UnityTools.GetComponentInSelfOrChildren<T>(transform.gameObject);
		}

		// Token: 0x06002DB4 RID: 11700 RVA: 0x000B06A4 File Offset: 0x000AE8A4
		public static T GetComponentInSelfOrChildren<T>(Component component) where T : class
		{
			if (component == null)
			{
				return default(T);
			}
			return UnityTools.GetComponentInSelfOrChildren<T>(component.gameObject);
		}

		// Token: 0x06002DB5 RID: 11701 RVA: 0x000B06D0 File Offset: 0x000AE8D0
		public static T GetComponentInSelfOrChildren<T>(GameObject gameObject) where T : class
		{
			if (gameObject == null)
			{
				return default(T);
			}
			T component = UnityTools.GetComponent<T>(gameObject);
			if (UnityTools.IsNullOrDestroyed<T>(component))
			{
				return UnityTools.GetComponentInChildren<T>(gameObject);
			}
			return component;
		}

		// Token: 0x06002DB6 RID: 11702 RVA: 0x000B0708 File Offset: 0x000AE908
		public static T GetComponentInParents<T>(GameObject gameObject) where T : class
		{
			if (gameObject == null)
			{
				return default(T);
			}
			return UnityTools.GetComponentInParents<T>(gameObject.transform);
		}

		// Token: 0x06002DB7 RID: 11703 RVA: 0x000B0734 File Offset: 0x000AE934
		public static T GetComponentInParents<T>(Component component) where T : class
		{
			if (component == null)
			{
				return default(T);
			}
			return UnityTools.GetComponentInParents<T>(component.transform);
		}

		// Token: 0x06002DB8 RID: 11704 RVA: 0x000B0760 File Offset: 0x000AE960
		public static T GetComponentInParents<T>(Transform transform) where T : class
		{
			if (transform == null)
			{
				return default(T);
			}
			while ((transform = transform.parent) != null)
			{
				T t = transform.GetComponent(typeof(T)) as T;
				if (!UnityTools.IsNullOrDestroyed<T>(t))
				{
					return t;
				}
			}
			return default(T);
		}

		// Token: 0x06002DB9 RID: 11705 RVA: 0x000B07C0 File Offset: 0x000AE9C0
		public static T GetComponentInSelfOrParents<T>(GameObject gameObject) where T : class
		{
			if (gameObject == null)
			{
				return default(T);
			}
			return UnityTools.GetComponentInSelfOrParents<T>(gameObject.transform);
		}

		// Token: 0x06002DBA RID: 11706 RVA: 0x000B07EC File Offset: 0x000AE9EC
		public static T GetComponentInSelfOrParents<T>(Component component) where T : class
		{
			if (component == null)
			{
				return default(T);
			}
			return UnityTools.GetComponentInSelfOrParents<T>(component.transform);
		}

		// Token: 0x06002DBB RID: 11707 RVA: 0x000B0818 File Offset: 0x000AEA18
		public static T GetComponentInSelfOrParents<T>(Transform transform) where T : class
		{
			if (transform == null)
			{
				return default(T);
			}
			T t = transform.GetComponent(typeof(T)) as T;
			if (!UnityTools.IsNullOrDestroyed<T>(t))
			{
				return t;
			}
			while ((transform = transform.parent) != null)
			{
				t = transform.GetComponent(typeof(T)) as T;
				if (!UnityTools.IsNullOrDestroyed<T>(t))
				{
					return t;
				}
			}
			return default(T);
		}

		// Token: 0x06002DBC RID: 11708 RVA: 0x00030EC4 File Offset: 0x0002F0C4
		public static List<T> GetComponents<T>(Transform transform) where T : class
		{
			if (transform == null)
			{
				return new List<T>();
			}
			return UnityTools.GetComponents<T>(transform.gameObject);
		}

		// Token: 0x06002DBD RID: 11709 RVA: 0x00030EC4 File Offset: 0x0002F0C4
		public static List<T> GetComponents<T>(Component component) where T : class
		{
			if (component == null)
			{
				return new List<T>();
			}
			return UnityTools.GetComponents<T>(component.gameObject);
		}

		// Token: 0x06002DBE RID: 11710 RVA: 0x000B089C File Offset: 0x000AEA9C
		public static List<T> GetComponents<T>(GameObject gameObject) where T : class
		{
			List<T> list = new List<T>();
			if (gameObject == null)
			{
				return list;
			}
			Component[] components = gameObject.GetComponents(typeof(Component));
			if (components == null)
			{
				return list;
			}
			for (int i = 0; i < components.Length; i++)
			{
				if (!UnityTools.IsNullOrDestroyed<T>(components[i] as T))
				{
					list.Add(components[i] as T);
				}
			}
			return list;
		}

		// Token: 0x06002DBF RID: 11711 RVA: 0x00030EE0 File Offset: 0x0002F0E0
		public static List<T> GetComponents<T>(Transform transform, bool includeInactive) where T : class
		{
			if (transform == null)
			{
				return new List<T>();
			}
			return UnityTools.GetComponents<T>(transform.gameObject, includeInactive);
		}

		// Token: 0x06002DC0 RID: 11712 RVA: 0x00030EE0 File Offset: 0x0002F0E0
		public static List<T> GetComponents<T>(Component component, bool includeInactive) where T : class
		{
			if (component == null)
			{
				return new List<T>();
			}
			return UnityTools.GetComponents<T>(component.gameObject, includeInactive);
		}

		// Token: 0x06002DC1 RID: 11713 RVA: 0x000B0908 File Offset: 0x000AEB08
		public static List<T> GetComponents<T>(GameObject gameObject, bool includeInactive) where T : class
		{
			List<T> list = new List<T>();
			if (gameObject == null)
			{
				return list;
			}
			Component[] components = gameObject.GetComponents(typeof(Component));
			if (components == null)
			{
				return list;
			}
			for (int i = 0; i < components.Length; i++)
			{
				if (!UnityTools.IsNullOrDestroyed<T>(components[i] as T) && (includeInactive || UnityTools.IsEnabled(components[i])))
				{
					list.Add(components[i] as T);
				}
			}
			return list;
		}

		// Token: 0x06002DC2 RID: 11714 RVA: 0x00030EFD File Offset: 0x0002F0FD
		public static List<Component> GetComponents(Transform transform, Type type)
		{
			if (transform == null)
			{
				return new List<Component>();
			}
			return UnityTools.GetComponents(transform.gameObject, type);
		}

		// Token: 0x06002DC3 RID: 11715 RVA: 0x00030EFD File Offset: 0x0002F0FD
		public static List<Component> GetComponents(Component component, Type type)
		{
			if (component == null)
			{
				return new List<Component>();
			}
			return UnityTools.GetComponents(component.gameObject, type);
		}

		// Token: 0x06002DC4 RID: 11716 RVA: 0x000B0980 File Offset: 0x000AEB80
		public static List<Component> GetComponents(GameObject gameObject, Type type)
		{
			List<Component> list = new List<Component>();
			if (gameObject == null)
			{
				return list;
			}
			Component[] components = gameObject.GetComponents(type);
			if (components == null)
			{
				return list;
			}
			list.AddRange(components);
			return list;
		}

		// Token: 0x06002DC5 RID: 11717 RVA: 0x00030F1A File Offset: 0x0002F11A
		public static List<Component> GetComponents(Transform transform, Type type, bool includeInactive)
		{
			if (transform == null)
			{
				return new List<Component>();
			}
			return UnityTools.GetComponents(transform.gameObject, type, includeInactive);
		}

		// Token: 0x06002DC6 RID: 11718 RVA: 0x00030F1A File Offset: 0x0002F11A
		public static List<Component> GetComponents(Component component, Type type, bool includeInactive)
		{
			if (component == null)
			{
				return new List<Component>();
			}
			return UnityTools.GetComponents(component.gameObject, type, includeInactive);
		}

		// Token: 0x06002DC7 RID: 11719 RVA: 0x000B09B4 File Offset: 0x000AEBB4
		public static List<Component> GetComponents(GameObject gameObject, Type type, bool includeInactive)
		{
			List<Component> list = new List<Component>();
			if (gameObject == null)
			{
				return list;
			}
			Component[] components = gameObject.GetComponents(type);
			if (components == null)
			{
				return list;
			}
			for (int i = 0; i < components.Length; i++)
			{
				if (includeInactive || UnityTools.IsEnabled(components[i]))
				{
					list.Add(components[i]);
				}
			}
			return list;
		}

		// Token: 0x06002DC8 RID: 11720 RVA: 0x000B0A04 File Offset: 0x000AEC04
		public static List<T> GetComponentsInChildren<T>(Transform transform) where T : class
		{
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			List<T> list = new List<T>();
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				UnityTools.GetComponentsInSelfAndChildren<T>(transform.GetChild(i), list, true);
			}
			return list;
		}

		// Token: 0x06002DC9 RID: 11721 RVA: 0x00030F38 File Offset: 0x0002F138
		public static List<T> GetComponentsInChildren<T>(Component component) where T : class
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return UnityTools.GetComponentsInChildren<T>(component.transform);
		}

		// Token: 0x06002DCA RID: 11722 RVA: 0x00030F59 File Offset: 0x0002F159
		public static List<T> GetComponentsInChildren<T>(GameObject gameObject) where T : class
		{
			if (gameObject == null)
			{
				throw new ArgumentNullException("gameObject");
			}
			return UnityTools.GetComponentsInChildren<T>(gameObject.transform);
		}

		// Token: 0x06002DCB RID: 11723 RVA: 0x000B0A50 File Offset: 0x000AEC50
		public static List<T> GetComponentsInChildren<T>(Transform transform, bool includeInactive) where T : class
		{
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			List<T> list = new List<T>();
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				UnityTools.GetComponentsInSelfAndChildren<T>(transform.GetChild(i), includeInactive, list, true);
			}
			return list;
		}

		// Token: 0x06002DCC RID: 11724 RVA: 0x00030F7A File Offset: 0x0002F17A
		public static List<T> GetComponentsInChildren<T>(Component component, bool includeInactive) where T : class
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return UnityTools.GetComponentsInChildren<T>(component.transform, includeInactive);
		}

		// Token: 0x06002DCD RID: 11725 RVA: 0x00030F9C File Offset: 0x0002F19C
		public static List<T> GetComponentsInChildren<T>(GameObject gameObject, bool includeInactive) where T : class
		{
			if (gameObject == null)
			{
				throw new ArgumentNullException("gameObject");
			}
			return UnityTools.GetComponentsInChildren<T>(gameObject.transform, includeInactive);
		}

		// Token: 0x06002DCE RID: 11726 RVA: 0x000B0A9C File Offset: 0x000AEC9C
		public static List<Component> GetComponentsInChildren(Transform transform)
		{
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			List<Component> list = new List<Component>();
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				UnityTools.GetComponentsInSelfAndChildren(transform.GetChild(i), list, true);
			}
			return list;
		}

		// Token: 0x06002DCF RID: 11727 RVA: 0x00030FBE File Offset: 0x0002F1BE
		public static List<Component> GetComponentsInChildren(Component component)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return UnityTools.GetComponentsInChildren(component.transform);
		}

		// Token: 0x06002DD0 RID: 11728 RVA: 0x00030FDF File Offset: 0x0002F1DF
		public static List<Component> GetComponentsInChildren(GameObject gameObject)
		{
			if (gameObject == null)
			{
				throw new ArgumentNullException("gameObject");
			}
			return UnityTools.GetComponentsInChildren(gameObject.transform);
		}

		// Token: 0x06002DD1 RID: 11729 RVA: 0x00031000 File Offset: 0x0002F200
		public static List<T> GetComponentsInSelfAndChildren<T>(Transform transform) where T : class
		{
			if (transform == null)
			{
				return new List<T>();
			}
			return UnityTools.GetComponentsInSelfAndChildren<T>(transform.gameObject);
		}

		// Token: 0x06002DD2 RID: 11730 RVA: 0x00031000 File Offset: 0x0002F200
		public static List<T> GetComponentsInSelfAndChildren<T>(Component component) where T : class
		{
			if (component == null)
			{
				return new List<T>();
			}
			return UnityTools.GetComponentsInSelfAndChildren<T>(component.gameObject);
		}

		// Token: 0x06002DD3 RID: 11731 RVA: 0x000B0AE8 File Offset: 0x000AECE8
		public static List<T> GetComponentsInSelfAndChildren<T>(GameObject gameObject) where T : class
		{
			List<T> list = new List<T>();
			if (gameObject == null)
			{
				return list;
			}
			Component[] componentsInChildren = gameObject.GetComponentsInChildren(typeof(Component), true);
			if (componentsInChildren == null)
			{
				return list;
			}
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (!UnityTools.IsNullOrDestroyed<T>(componentsInChildren[i] as T))
				{
					list.Add(componentsInChildren[i] as T);
				}
			}
			return list;
		}

		// Token: 0x06002DD4 RID: 11732 RVA: 0x000B0B54 File Offset: 0x000AED54
		public static List<T> GetComponentsInParents<T>(Transform transform) where T : class
		{
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			List<T> list = new List<T>();
			Transform transform2 = transform;
			while ((transform2 = transform2.parent) != null)
			{
				UnityTools.GetComponents<T>(transform2, list, true);
			}
			return list;
		}

		// Token: 0x06002DD5 RID: 11733 RVA: 0x0003101C File Offset: 0x0002F21C
		public static List<T> GetComponentsInParents<T>(Component component) where T : class
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return UnityTools.GetComponentsInParents<T>(component.transform);
		}

		// Token: 0x06002DD6 RID: 11734 RVA: 0x0003103D File Offset: 0x0002F23D
		public static List<T> GetComponentsInParents<T>(GameObject gameObject) where T : class
		{
			if (gameObject == null)
			{
				throw new ArgumentNullException("gameObject");
			}
			return UnityTools.GetComponentsInParents<T>(gameObject.transform);
		}

		// Token: 0x06002DD7 RID: 11735 RVA: 0x000B0B9C File Offset: 0x000AED9C
		public static List<Component> GetComponentsInParents(Transform transform)
		{
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			List<Component> list = new List<Component>();
			Transform transform2 = transform;
			while ((transform2 = transform2.parent) != null)
			{
				UnityTools.GetComponents(transform2, list, true);
			}
			return list;
		}

		// Token: 0x06002DD8 RID: 11736 RVA: 0x0003105E File Offset: 0x0002F25E
		public static List<Component> GetComponentsInParents(Component component)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return UnityTools.GetComponentsInParents(component.transform);
		}

		// Token: 0x06002DD9 RID: 11737 RVA: 0x0003107F File Offset: 0x0002F27F
		public static List<Component> GetComponentsInParents(GameObject gameObject)
		{
			if (gameObject == null)
			{
				throw new ArgumentNullException("gameObject");
			}
			return UnityTools.GetComponentsInParents(gameObject.transform);
		}

		// Token: 0x06002DDA RID: 11738 RVA: 0x000310A0 File Offset: 0x0002F2A0
		public static int GetComponents<T>(Transform transform, List<T> results, bool append) where T : class
		{
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			return UnityTools.GetComponents<T>(transform.gameObject, results, append);
		}

		// Token: 0x06002DDB RID: 11739 RVA: 0x000310C3 File Offset: 0x0002F2C3
		public static int GetComponents<T>(Component component, List<T> results, bool append) where T : class
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return UnityTools.GetComponents<T>(component.gameObject, results, append);
		}

		// Token: 0x06002DDC RID: 11740 RVA: 0x000B0BE4 File Offset: 0x000AEDE4
		public static int GetComponents<T>(GameObject gameObject, List<T> results, bool append) where T : class
		{
			if (gameObject == null)
			{
				throw new ArgumentNullException("gameObject");
			}
			if (results == null)
			{
				throw new ArgumentNullException("results");
			}
			if (!append)
			{
				results.Clear();
			}
			using (TempListPool.TList<Component> tlist = TempListPool.GetTList<Component>())
			{
				List<Component> list = tlist.list;
				gameObject.GetComponents<Component>(list);
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					T t = list[i] as T;
					if (!UnityTools.IsNullOrDestroyed<T>(t))
					{
						results.Add(t);
					}
				}
			}
			return results.Count;
		}

		// Token: 0x06002DDD RID: 11741 RVA: 0x000310E6 File Offset: 0x0002F2E6
		public static int GetComponents<T>(Transform transform, bool includeInactive, List<T> results, bool append) where T : class
		{
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			return UnityTools.GetComponents<T>(transform.gameObject, includeInactive, results, append);
		}

		// Token: 0x06002DDE RID: 11742 RVA: 0x0003110A File Offset: 0x0002F30A
		public static int GetComponents<T>(Component component, bool includeInactive, List<T> results, bool append) where T : class
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return UnityTools.GetComponents<T>(component.gameObject, includeInactive, results, append);
		}

		// Token: 0x06002DDF RID: 11743 RVA: 0x000B0C8C File Offset: 0x000AEE8C
		public static int GetComponents<T>(GameObject gameObject, bool includeInactive, List<T> results, bool append) where T : class
		{
			if (gameObject == null)
			{
				throw new ArgumentNullException("gameObject");
			}
			if (results == null)
			{
				throw new ArgumentNullException("results");
			}
			if (!append)
			{
				results.Clear();
			}
			using (TempListPool.TList<Component> tlist = TempListPool.GetTList<Component>())
			{
				List<Component> list = tlist.list;
				gameObject.GetComponents<Component>(list);
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					T t = list[i] as T;
					if (!UnityTools.IsNullOrDestroyed<T>(t) && (includeInactive || UnityTools.IsEnabled(list[i])))
					{
						results.Add(t);
					}
				}
			}
			return results.Count;
		}

		// Token: 0x06002DE0 RID: 11744 RVA: 0x0003112E File Offset: 0x0002F32E
		public static int GetComponents(Transform transform, List<Component> results, bool append)
		{
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			return UnityTools.GetComponents(transform.gameObject, results, append);
		}

		// Token: 0x06002DE1 RID: 11745 RVA: 0x00031151 File Offset: 0x0002F351
		public static int GetComponents(Component component, List<Component> results, bool append)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return UnityTools.GetComponents(component.gameObject, results, append);
		}

		// Token: 0x06002DE2 RID: 11746 RVA: 0x000B0D44 File Offset: 0x000AEF44
		public static int GetComponents(GameObject gameObject, List<Component> results, bool append)
		{
			if (gameObject == null)
			{
				throw new ArgumentNullException("gameObject");
			}
			if (results == null)
			{
				throw new ArgumentNullException("results");
			}
			if (!append)
			{
				results.Clear();
			}
			using (TempListPool.TList<Component> tlist = TempListPool.GetTList<Component>())
			{
				List<Component> list = tlist.list;
				gameObject.GetComponents<Component>(list);
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					Component component = list[i];
					if (!(component == null))
					{
						results.Add(component);
					}
				}
			}
			return results.Count;
		}

		// Token: 0x06002DE3 RID: 11747 RVA: 0x00031174 File Offset: 0x0002F374
		public static int GetComponents(Transform transform, Type type, List<Component> results, bool append)
		{
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			return UnityTools.GetComponents(transform.gameObject, type, results, append);
		}

		// Token: 0x06002DE4 RID: 11748 RVA: 0x00031198 File Offset: 0x0002F398
		public static int GetComponents(Component component, Type type, List<Component> results, bool append)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return UnityTools.GetComponents(component.gameObject, type, results, append);
		}

		// Token: 0x06002DE5 RID: 11749 RVA: 0x000B0DE0 File Offset: 0x000AEFE0
		public static int GetComponents(GameObject gameObject, Type type, List<Component> results, bool append)
		{
			if (gameObject == null)
			{
				throw new ArgumentNullException("gameObject");
			}
			if (results == null)
			{
				throw new ArgumentNullException("results");
			}
			if (!append)
			{
				results.Clear();
			}
			using (TempListPool.TList<Component> tlist = TempListPool.GetTList<Component>())
			{
				List<Component> list = tlist.list;
				gameObject.GetComponents(type, list);
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					Component component = list[i];
					if (!(component == null))
					{
						results.Add(component);
					}
				}
			}
			return results.Count;
		}

		// Token: 0x06002DE6 RID: 11750 RVA: 0x000B0E80 File Offset: 0x000AF080
		public static int GetComponentsInSelfAndChildren(Transform transform, List<Component> results, bool append)
		{
			if (results == null)
			{
				throw new ArgumentNullException("results");
			}
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			if (!append)
			{
				results.Clear();
			}
			using (TempListPool.TList<Component> tlist = TempListPool.GetTList<Component>())
			{
				List<Component> list = tlist.list;
				transform.GetComponents<Component>(list);
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					Component component = list[i];
					if (!(component == null))
					{
						results.Add(component);
					}
				}
			}
			int childCount = transform.childCount;
			for (int j = 0; j < childCount; j++)
			{
				UnityTools.GetComponentsInSelfAndChildren(transform.GetChild(j), results, true);
			}
			return results.Count;
		}

		// Token: 0x06002DE7 RID: 11751 RVA: 0x000311BC File Offset: 0x0002F3BC
		public static int GetComponentsInSelfAndChildren(Component component, List<Component> results, bool append)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return UnityTools.GetComponentsInSelfAndChildren(component.transform, results, append);
		}

		// Token: 0x06002DE8 RID: 11752 RVA: 0x000311DF File Offset: 0x0002F3DF
		public static int GetComponentsInSelfAndChildren(GameObject gameObject, List<Component> results, bool append)
		{
			if (gameObject == null)
			{
				throw new ArgumentNullException("gameObject");
			}
			return UnityTools.GetComponentsInSelfAndChildren(gameObject.transform, results, append);
		}

		// Token: 0x06002DE9 RID: 11753 RVA: 0x000B0F48 File Offset: 0x000AF148
		public static int GetComponentsInSelfAndChildren<T>(Transform transform, List<T> results, bool append) where T : class
		{
			if (results == null)
			{
				throw new ArgumentNullException("results");
			}
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			if (!append)
			{
				results.Clear();
			}
			using (TempListPool.TList<Component> tlist = TempListPool.GetTList<Component>())
			{
				List<Component> list = tlist.list;
				transform.GetComponents<Component>(list);
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					T t = list[i] as T;
					if (!UnityTools.IsNullOrDestroyed<T>(t))
					{
						results.Add(t);
					}
				}
			}
			int childCount = transform.childCount;
			for (int j = 0; j < childCount; j++)
			{
				UnityTools.GetComponentsInSelfAndChildren<T>(transform.GetChild(j), results, true);
			}
			return results.Count;
		}

		// Token: 0x06002DEA RID: 11754 RVA: 0x00031202 File Offset: 0x0002F402
		public static int GetComponentsInSelfAndChildren<T>(Component component, List<T> results, bool append) where T : class
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return UnityTools.GetComponentsInSelfAndChildren<T>(component.transform, results, append);
		}

		// Token: 0x06002DEB RID: 11755 RVA: 0x00031225 File Offset: 0x0002F425
		public static int GetComponentsInSelfAndChildren<T>(GameObject gameObject, List<T> results, bool append) where T : class
		{
			if (gameObject == null)
			{
				throw new ArgumentNullException("gameObject");
			}
			return UnityTools.GetComponentsInSelfAndChildren<T>(gameObject.transform, results, append);
		}

		// Token: 0x06002DEC RID: 11756 RVA: 0x000B101C File Offset: 0x000AF21C
		public static int GetComponentsInSelfAndChildren<T>(Transform transform, bool includeInactive, List<T> results, bool append) where T : class
		{
			if (results == null)
			{
				throw new ArgumentNullException("results");
			}
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			if (!append)
			{
				results.Clear();
			}
			using (TempListPool.TList<Component> tlist = TempListPool.GetTList<Component>())
			{
				List<Component> list = tlist.list;
				transform.GetComponents<Component>(list);
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					T t = list[i] as T;
					if (!UnityTools.IsNullOrDestroyed<T>(t) && (includeInactive || UnityTools.IsEnabled(list[i])))
					{
						results.Add(t);
					}
				}
			}
			int childCount = transform.childCount;
			for (int j = 0; j < childCount; j++)
			{
				UnityTools.GetComponentsInSelfAndChildren<T>(transform.GetChild(j), includeInactive, results, true);
			}
			return results.Count;
		}

		// Token: 0x06002DED RID: 11757 RVA: 0x00031248 File Offset: 0x0002F448
		public static int GetComponentsInSelfAndChildren<T>(Component component, bool includeInactive, List<T> results, bool append) where T : class
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return UnityTools.GetComponentsInSelfAndChildren<T>(component.transform, includeInactive, results, append);
		}

		// Token: 0x06002DEE RID: 11758 RVA: 0x0003126C File Offset: 0x0002F46C
		public static int GetComponentsInSelfAndChildren<T>(GameObject gameObject, bool includeInactive, List<T> results, bool append) where T : class
		{
			if (gameObject == null)
			{
				throw new ArgumentNullException("gameObject");
			}
			return UnityTools.GetComponentsInSelfAndChildren<T>(gameObject.transform, includeInactive, results, append);
		}

		// Token: 0x06002DEF RID: 11759 RVA: 0x000B1100 File Offset: 0x000AF300
		public static int GetComponentsInChildren<T>(Transform transform, List<T> results, bool append) where T : class
		{
			if (results == null)
			{
				throw new ArgumentNullException("results");
			}
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			if (!append)
			{
				results.Clear();
			}
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				UnityTools.GetComponentsInSelfAndChildren<T>(transform.GetChild(i), results, true);
			}
			return results.Count;
		}

		// Token: 0x06002DF0 RID: 11760 RVA: 0x00031290 File Offset: 0x0002F490
		public static int GetComponentsInChildren<T>(Component component, List<T> results, bool append) where T : class
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return UnityTools.GetComponentsInChildren<T>(component.transform, results, append);
		}

		// Token: 0x06002DF1 RID: 11761 RVA: 0x000312B3 File Offset: 0x0002F4B3
		public static int GetComponentsInChildren<T>(GameObject gameObject, List<T> results, bool append) where T : class
		{
			if (gameObject == null)
			{
				throw new ArgumentNullException("gameObject");
			}
			return UnityTools.GetComponentsInChildren<T>(gameObject.transform, results, append);
		}

		// Token: 0x06002DF2 RID: 11762 RVA: 0x000B1160 File Offset: 0x000AF360
		public static int GetComponentsInChildren<T>(Transform transform, bool includeInactive, List<T> results, bool append) where T : class
		{
			if (results == null)
			{
				throw new ArgumentNullException("results");
			}
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			if (!append)
			{
				results.Clear();
			}
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				UnityTools.GetComponentsInSelfAndChildren<T>(transform.GetChild(i), includeInactive, results, true);
			}
			return results.Count;
		}

		// Token: 0x06002DF3 RID: 11763 RVA: 0x000312D6 File Offset: 0x0002F4D6
		public static int GetComponentsInChildren<T>(Component component, bool includeInactive, List<T> results, bool append) where T : class
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return UnityTools.GetComponentsInChildren<T>(component.transform, includeInactive, results, append);
		}

		// Token: 0x06002DF4 RID: 11764 RVA: 0x000312FA File Offset: 0x0002F4FA
		public static int GetComponentsInChildren<T>(GameObject gameObject, bool includeInactive, List<T> results, bool append) where T : class
		{
			if (gameObject == null)
			{
				throw new ArgumentNullException("gameObject");
			}
			return UnityTools.GetComponentsInChildren<T>(gameObject.transform, includeInactive, results, append);
		}

		// Token: 0x06002DF5 RID: 11765 RVA: 0x000B11C4 File Offset: 0x000AF3C4
		public static int GetComponentsInChildren(Transform transform, List<Component> results, bool append)
		{
			if (results == null)
			{
				throw new ArgumentNullException("results");
			}
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			if (!append)
			{
				results.Clear();
			}
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				UnityTools.GetComponentsInSelfAndChildren(transform.GetChild(i), results, true);
			}
			return results.Count;
		}

		// Token: 0x06002DF6 RID: 11766 RVA: 0x0003131E File Offset: 0x0002F51E
		public static int GetComponentsInChildren(Component component, List<Component> results, bool append)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return UnityTools.GetComponentsInChildren(component.transform, results, append);
		}

		// Token: 0x06002DF7 RID: 11767 RVA: 0x00031341 File Offset: 0x0002F541
		public static int GetComponentsInChildren(GameObject gameObject, List<Component> results, bool append)
		{
			if (gameObject == null)
			{
				throw new ArgumentNullException("gameObject");
			}
			return UnityTools.GetComponentsInChildren(gameObject.transform, results, append);
		}

		// Token: 0x06002DF8 RID: 11768 RVA: 0x00031364 File Offset: 0x0002F564
		public static int GetComponentsInParents<T>(Transform transform, List<T> results, bool append) where T : class
		{
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			return UnityTools.GetComponentsInParents<T>(transform.gameObject, results, append);
		}

		// Token: 0x06002DF9 RID: 11769 RVA: 0x00031387 File Offset: 0x0002F587
		public static int GetComponentsInParents<T>(Component component, List<T> results, bool append) where T : class
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return UnityTools.GetComponentsInParents<T>(component.gameObject, results, append);
		}

		// Token: 0x06002DFA RID: 11770 RVA: 0x000B1224 File Offset: 0x000AF424
		public static int GetComponentsInParents<T>(GameObject gameObject, List<T> results, bool append) where T : class
		{
			if (gameObject == null)
			{
				throw new ArgumentNullException("gameObject");
			}
			if (results == null)
			{
				throw new ArgumentNullException("results");
			}
			if (!append)
			{
				results.Clear();
			}
			Transform transform = gameObject.transform.parent;
			while ((transform = transform.parent) != null)
			{
				UnityTools.GetComponents<T>(transform, results, true);
			}
			return results.Count;
		}

		// Token: 0x06002DFB RID: 11771 RVA: 0x000313AA File Offset: 0x0002F5AA
		public static int GetComponentsInParents(Transform transform, List<Component> results, bool append)
		{
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			return UnityTools.GetComponentsInParents(transform.gameObject, results, append);
		}

		// Token: 0x06002DFC RID: 11772 RVA: 0x000313CD File Offset: 0x0002F5CD
		public static int GetComponentsInParents(Component component, List<Component> results, bool append)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return UnityTools.GetComponentsInParents(component.gameObject, results, append);
		}

		// Token: 0x06002DFD RID: 11773 RVA: 0x000B128C File Offset: 0x000AF48C
		public static int GetComponentsInParents(GameObject gameObject, List<Component> results, bool append)
		{
			if (gameObject == null)
			{
				throw new ArgumentNullException("gameObject");
			}
			if (results == null)
			{
				throw new ArgumentNullException("results");
			}
			if (!append)
			{
				results.Clear();
			}
			Transform transform = gameObject.transform.parent;
			while ((transform = transform.parent) != null)
			{
				UnityTools.GetComponents(transform, results, true);
			}
			return results.Count;
		}

		// Token: 0x06002DFE RID: 11774 RVA: 0x000B12F4 File Offset: 0x000AF4F4
		public static void ForEachComponent<T>(Transform transform, Action<T> @delegate, bool includeChildren) where T : class
		{
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			if (@delegate == null)
			{
				throw new ArgumentNullException("@delegate");
			}
			using (TempListPool.TList<Component> tlist = TempListPool.GetTList<Component>())
			{
				List<Component> list = tlist.list;
				transform.GetComponents<Component>(list);
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					T t = list[i] as T;
					if (!UnityTools.IsNullOrDestroyed<T>(t))
					{
						@delegate.Invoke(t);
					}
				}
			}
			if (includeChildren)
			{
				int childCount = transform.childCount;
				for (int j = 0; j < childCount; j++)
				{
					UnityTools.ForEachComponent<T>(transform.GetChild(j), @delegate, includeChildren);
				}
			}
		}

		// Token: 0x06002DFF RID: 11775 RVA: 0x000313F0 File Offset: 0x0002F5F0
		public static void ForEachComponent<T>(Transform transform, Action<T> @delegate) where T : class
		{
			UnityTools.ForEachComponent<T>(transform, @delegate, false);
		}

		// Token: 0x06002E00 RID: 11776 RVA: 0x000313FA File Offset: 0x0002F5FA
		public static void ForEachComponent<T>(Component component, Action<T> @delegate, bool includeChildren) where T : class
		{
			UnityTools.ForEachComponent<T>(component.transform, @delegate, includeChildren);
		}

		// Token: 0x06002E01 RID: 11777 RVA: 0x00031409 File Offset: 0x0002F609
		public static void ForEachComponent<T>(Component component, Action<T> @delegate) where T : class
		{
			UnityTools.ForEachComponent<T>(component.transform, @delegate, false);
		}

		// Token: 0x06002E02 RID: 11778 RVA: 0x00031418 File Offset: 0x0002F618
		public static void ForEachComponent<T>(GameObject gameObject, Action<T> @delegate, bool includeChildren) where T : class
		{
			UnityTools.ForEachComponent<T>(gameObject.transform, @delegate, includeChildren);
		}

		// Token: 0x06002E03 RID: 11779 RVA: 0x00031427 File Offset: 0x0002F627
		public static void ForEachComponent<T>(GameObject gameObject, Action<T> @delegate) where T : class
		{
			UnityTools.ForEachComponent<T>(gameObject.transform, @delegate, false);
		}

		// Token: 0x06002E04 RID: 11780 RVA: 0x000B13B8 File Offset: 0x000AF5B8
		public static void ForEachComponentInChildren<T>(Transform transform, Action<T> @delegate) where T : class
		{
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			if (@delegate == null)
			{
				throw new ArgumentNullException("@delegate");
			}
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				UnityTools.ForEachComponent<T>(transform.GetChild(i), @delegate, true);
			}
		}

		// Token: 0x06002E05 RID: 11781 RVA: 0x00031436 File Offset: 0x0002F636
		public static void ForEachComponentInChildren<T>(Component component, Action<T> @delegate) where T : class
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			UnityTools.ForEachComponentInChildren<T>(component.transform, @delegate);
		}

		// Token: 0x06002E06 RID: 11782 RVA: 0x00031458 File Offset: 0x0002F658
		public static void ForEachComponentInChildren<T>(GameObject gameObject, Action<T> @delegate) where T : class
		{
			if (gameObject == null)
			{
				throw new ArgumentNullException("gameObject");
			}
			UnityTools.ForEachComponentInChildren<T>(gameObject.transform, @delegate);
		}

		// Token: 0x06002E07 RID: 11783 RVA: 0x000B1408 File Offset: 0x000AF608
		public static bool IsEnabled(Component component)
		{
			if (component == null)
			{
				return false;
			}
			Behaviour behaviour = component as Behaviour;
			return !(behaviour != null) || behaviour.enabled;
		}

		// Token: 0x06002E08 RID: 11784 RVA: 0x000B143C File Offset: 0x000AF63C
		public static bool IsActiveAndEnabled(Component component)
		{
			if (component == null)
			{
				return false;
			}
			Behaviour behaviour = component as Behaviour;
			if (behaviour != null)
			{
				return behaviour.isActiveAndEnabled;
			}
			return component.gameObject.activeInHierarchy;
		}

		// Token: 0x06002E09 RID: 11785 RVA: 0x0003147A File Offset: 0x0002F67A
		public static Object Instantiate(Object original, Transform parent, bool instantiateInWorldSpace)
		{
			return UnityTools.Instantiate<Object>(original, Vector3.zero, Quaternion.identity, parent, instantiateInWorldSpace);
		}

		// Token: 0x06002E0A RID: 11786 RVA: 0x0003148E File Offset: 0x0002F68E
		public static Object Instantiate(Object original, Vector3 position, Quaternion rotation, Transform parent, bool instantiateInWorldSpace)
		{
			return UnityTools.Instantiate<Object>(original, position, rotation, parent, instantiateInWorldSpace);
		}

		// Token: 0x06002E0B RID: 11787 RVA: 0x0003149B File Offset: 0x0002F69B
		public static T Instantiate<T>(Object original, Transform parent, bool instantiateInWorldSpace) where T : Object
		{
			return UnityTools.Instantiate<T>(original, Vector3.zero, Quaternion.identity, parent, instantiateInWorldSpace);
		}

		// Token: 0x06002E0C RID: 11788 RVA: 0x000B147C File Offset: 0x000AF67C
		public static T Instantiate<T>(Object original, Vector3 position, Quaternion rotation, Transform parent, bool instantiateInWorldSpace) where T : Object
		{
			if (original == null)
			{
				return default(T);
			}
			Object @object = Object.Instantiate(original);
			if (parent != null)
			{
				Transform transform = null;
				if (@object as Component != null)
				{
					transform = (@object as Component).transform;
				}
				else if (@object as GameObject != null)
				{
					transform = (@object as GameObject).transform;
				}
				else if (@object as Transform != null)
				{
					transform = @object as Transform;
				}
				if (transform != null)
				{
					if (!instantiateInWorldSpace)
					{
						Vector3 localScale = transform.localScale;
						transform.parent = parent;
						transform.localPosition = position;
						transform.localRotation = rotation;
						transform.localScale = localScale;
					}
					else
					{
						transform.position = position;
						transform.rotation = rotation;
						transform.parent = parent;
					}
				}
			}
			if (UnityTools.IsNullOrDestroyed<T>(@object as T))
			{
				if (@object as GameObject != null)
				{
					return UnityTools.EJPXvWIcHqlluitwWFsCuBfiwSrN<T>((@object as GameObject).GetComponent(typeof(T)) as T);
				}
				if (@object as Transform != null)
				{
					return UnityTools.EJPXvWIcHqlluitwWFsCuBfiwSrN<T>((@object as Transform).GetComponent(typeof(T)) as T);
				}
			}
			return UnityTools.EJPXvWIcHqlluitwWFsCuBfiwSrN<T>(@object as T);
		}

		// Token: 0x06002E0D RID: 11789 RVA: 0x000B15D0 File Offset: 0x000AF7D0
		public static Vector3 TransformPoint(Transform from, Transform to, Vector3 point)
		{
			Vector3 vector = ((from != null) ? from.TransformPoint(point) : point);
			if (to == null)
			{
				return vector;
			}
			return to.InverseTransformPoint(vector);
		}

		// Token: 0x06002E0E RID: 11790 RVA: 0x000314AF File Offset: 0x0002F6AF
		public static Vector3 TransformPoint(Transform from, Transform to)
		{
			return UnityTools.TransformPoint(from, to, Vector3.zero);
		}

		// Token: 0x06002E0F RID: 11791 RVA: 0x000B1604 File Offset: 0x000AF804
		public static Vector3 TransformDirection(Transform from, Transform to, Vector3 direction)
		{
			Vector3 vector = ((from != null) ? from.TransformDirection(direction) : direction);
			if (to == null)
			{
				return vector;
			}
			return to.InverseTransformDirection(vector);
		}

		// Token: 0x06002E10 RID: 11792 RVA: 0x000314BD File Offset: 0x0002F6BD
		public static Vector3 TransformDirection(Transform from, Transform to)
		{
			return UnityTools.TransformDirection(from, to, Vector3.zero);
		}

		// Token: 0x06002E11 RID: 11793 RVA: 0x000B1638 File Offset: 0x000AF838
		public static Vector3 TransformVector(Transform from, Transform to, Vector3 vector)
		{
			Vector3 vector2 = ((from != null) ? (from.TransformPoint(vector) - from.position) : Vector3.zero);
			if (to == null)
			{
				return vector2;
			}
			return to.InverseTransformPoint(vector2 + to.position);
		}

		// Token: 0x06002E12 RID: 11794 RVA: 0x000314CB File Offset: 0x0002F6CB
		public static Vector3 TransformVector(Transform from, Transform to)
		{
			return UnityTools.TransformVector(from, to, Vector3.zero);
		}

		// Token: 0x06002E13 RID: 11795 RVA: 0x000B1688 File Offset: 0x000AF888
		public static Rect TransformRect(Transform from, Transform to, Rect rect)
		{
			Vector3 vector;
			Vector3 vector2;
			Vector3 vector3;
			if (from != null)
			{
				vector = from.TransformPoint(new Vector2(rect.xMin, rect.yMin));
				vector2 = from.TransformPoint(new Vector2(rect.xMin, rect.yMax));
				vector3 = from.TransformPoint(new Vector2(rect.xMax, rect.yMin));
			}
			else
			{
				vector = new Vector2(rect.xMin, rect.yMin);
				vector2 = new Vector2(rect.xMin, rect.yMax);
				vector3 = new Vector2(rect.xMax, rect.yMin);
			}
			if (to != null)
			{
				vector = to.InverseTransformPoint(vector);
				vector2 = to.InverseTransformPoint(vector2);
				vector3 = to.InverseTransformPoint(vector3);
			}
			return new Rect(vector.x, vector.y, vector3.x - vector.x, vector.y - vector2.y);
		}

		// Token: 0x06002E14 RID: 11796 RVA: 0x000B1794 File Offset: 0x000AF994
		public static void DebugDrawCross(Vector3 position, float length, Color color)
		{
			Debug.DrawLine(position - Vector3.up * length * 0.5f, position + Vector3.up * length * 0.5f, color);
			Debug.DrawLine(position - Vector3.right * length * 0.5f, position + Vector3.right * length * 0.5f, color);
			Debug.DrawLine(position - Vector3.forward * length * 0.5f, position + Vector3.forward * length * 0.5f, color);
		}

		// Token: 0x06002E15 RID: 11797 RVA: 0x000B1858 File Offset: 0x000AFA58
		public static void DebugDrawCross(Vector3 position, float length, Color color, float duration)
		{
			Debug.DrawLine(position - Vector3.up * length * 0.5f, position + Vector3.up * length * 0.5f, color, duration);
			Debug.DrawLine(position - Vector3.right * length * 0.5f, position + Vector3.right * length * 0.5f, color, duration);
			Debug.DrawLine(position - Vector3.forward * length * 0.5f, position + Vector3.forward * length * 0.5f, color, duration);
		}

		// Token: 0x06002E16 RID: 11798 RVA: 0x000B191C File Offset: 0x000AFB1C
		[CustomObfuscation(rename = false)]
		internal static bool IsObjectInScene<T>(T @object) where T : Object
		{
			T[] array = Object.FindObjectsOfType<T>();
			if (array == null)
			{
				return false;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == @object)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002E17 RID: 11799 RVA: 0x000314D9 File Offset: 0x0002F6D9
		public static string GetUnityInputAxisName(int unityJoystickIndex, int axisIndex)
		{
			return UnityTools.GetUnityInputAxisNameByJoystickId(unityJoystickIndex + 1, axisIndex);
		}

		// Token: 0x06002E18 RID: 11800 RVA: 0x000B1960 File Offset: 0x000AFB60
		public static string GetUnityInputAxisNameByJoystickId(int unityJoystickId, int axisIndex)
		{
			return "Joy" + unityJoystickId.ToString() + "Axis" + (axisIndex + 1).ToString();
		}

		// Token: 0x06002E19 RID: 11801 RVA: 0x000314E4 File Offset: 0x0002F6E4
		public static string GetUnityInputButtonName(int unityJoystickIndex, int buttonIndex)
		{
			return UnityTools.GetUnityInputButtonNameByJoystickId(unityJoystickIndex + 1, buttonIndex);
		}

		// Token: 0x06002E1A RID: 11802 RVA: 0x000314EF File Offset: 0x0002F6EF
		public static string GetUnityInputButtonNameByJoystickId(int unityJoystickId, int buttonIndex)
		{
			return "Joy" + unityJoystickId.ToString() + "Button" + buttonIndex.ToString();
		}

		// Token: 0x06002E1B RID: 11803 RVA: 0x000B1990 File Offset: 0x000AFB90
		public static bool IsValidUnityJoystickName(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				if (ReInput.isWindowsStandaloneWebplayerOrEditorPlatform && UnityTools.lyAQlONpasilmzFUetOJjGOfvTrU)
				{
					return false;
				}
				if (UnityTools.hroSPTGeJBBeTAMXoUPltuHsHIegA)
				{
					return false;
				}
			}
			else
			{
				if (UnityTools.XcwctspvXUFVkwfDwKPwEYmMfyAP && name.Equals(UnityTools.hWFhdYjFhagjhbPHHTJdoyZQubhvA, 5))
				{
					return false;
				}
				if (UnityTools.ijUIxTsIJkpVErgDvXmZdyvIBffR && name.IndexOf("keyboard", 0, 5) >= 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002E1C RID: 11804 RVA: 0x000B19F0 File Offset: 0x000AFBF0
		public static AnimationCurve Copy(AnimationCurve orig)
		{
			if (orig == null)
			{
				return null;
			}
			Keyframe[] keys = orig.keys;
			AnimationCurve animationCurve;
			if (keys != null)
			{
				animationCurve = new AnimationCurve(keys);
			}
			else
			{
				animationCurve = new AnimationCurve();
			}
			animationCurve.postWrapMode = orig.postWrapMode;
			animationCurve.preWrapMode = orig.preWrapMode;
			return animationCurve;
		}

		// Token: 0x06002E1D RID: 11805 RVA: 0x0003150E File Offset: 0x0002F70E
		public static bool IsNullOrDestroyed(object @object)
		{
			return @object == null || (@object is Object && @object as Object == null);
		}

		// Token: 0x06002E1E RID: 11806 RVA: 0x0003152B File Offset: 0x0002F72B
		public static bool IsNullOrDestroyed<T>(T @object) where T : class
		{
			return @object == null || (@object is Object && @object as Object == null);
		}

		// Token: 0x06002E1F RID: 11807 RVA: 0x000B1A34 File Offset: 0x000AFC34
		private static \u0001 EJPXvWIcHqlluitwWFsCuBfiwSrN<\u0001>(\u0001 A_0) where \u0001 : class
		{
			if (A_0 == null)
			{
				return default(\u0001);
			}
			if (A_0 is Object && A_0 as Object == null)
			{
				return default(\u0001);
			}
			return A_0;
		}

		// Token: 0x06002E20 RID: 11808 RVA: 0x000B1A80 File Offset: 0x000AFC80
		internal static ButtonStateFlags EeFvLuWgNoofNKcslzpicKYsYkcq(KeyCode A_0)
		{
			ButtonStateFlags buttonStateFlags = (Input.GetKey(A_0) ? ButtonStateFlags.On : ButtonStateFlags.Off);
			if (Input.GetKeyDown(A_0))
			{
				buttonStateFlags |= ButtonStateFlags.Down;
			}
			if (Input.GetKeyUp(A_0))
			{
				buttonStateFlags |= ButtonStateFlags.Up;
			}
			return buttonStateFlags;
		}

		// Token: 0x06002E21 RID: 11809 RVA: 0x000B1AB4 File Offset: 0x000AFCB4
		internal static ButtonStateFlags JYmwhgxlSjlKPbMsEQpymLWRbnxJ(string A_0)
		{
			ButtonStateFlags buttonStateFlags = (Input.GetButton(A_0) ? ButtonStateFlags.On : ButtonStateFlags.Off);
			if (Input.GetButtonDown(A_0))
			{
				buttonStateFlags |= ButtonStateFlags.Down;
			}
			if (Input.GetButtonUp(A_0))
			{
				buttonStateFlags |= ButtonStateFlags.Up;
			}
			return buttonStateFlags;
		}

		// Token: 0x04001AA7 RID: 6823
		private const UnityTools.UnityVersion mCnKGjdOlJDtlKmAhtbiIhSGLIrIb = UnityTools.UnityVersion.UNITY_5_0;

		// Token: 0x04001AA8 RID: 6824
		private static UnityTools.UnityVersionClass ZulDderOhSZtGQbwLTiJhJWHjtRr;

		// Token: 0x04001AA9 RID: 6825
		private static UnityTools.UnityVersion zJYnMAaFmiDUwDPJmxyzDaZblcys = UnityTools.UnityVersion.Unknown;

		// Token: 0x04001AAA RID: 6826
		private static string LZcQYYiWWjdMjWVgyhVTKSslfIdq;

		// Token: 0x04001AAB RID: 6827
		private static Platform OiMbMYRRNifSmsshYaDSzvqWctCH;

		// Token: 0x04001AAC RID: 6828
		private static EditorPlatform bymKPWlDHZCaqFoxmYLUaTjUJzKmA;

		// Token: 0x04001AAD RID: 6829
		private static bool RrbvqgNatjWZrjDMKjAQQEEnYzET;

		// Token: 0x04001AAE RID: 6830
		private static bool hqoBYGKcHPgrbArRsAAsnAFllbcW;

		// Token: 0x04001AAF RID: 6831
		private static bool egzLCRJLffNpJRnHPXexbOurbtCI;

		// Token: 0x04001AB0 RID: 6832
		private static WebplayerPlatform ZHnLDJLmwVegcDQBYgqZyHGirMQTA;

		// Token: 0x04001AB1 RID: 6833
		private static bool eWKtvUzsSqjyTfzyHkAbFLQxthiC;

		// Token: 0x04001AB2 RID: 6834
		private static bool dlgNYBdFVRygToAgdpqyahXOcMLs;

		// Token: 0x04001AB3 RID: 6835
		private static bool lyAQlONpasilmzFUetOJjGOfvTrU;

		// Token: 0x04001AB4 RID: 6836
		private static bool hroSPTGeJBBeTAMXoUPltuHsHIegA;

		// Token: 0x04001AB5 RID: 6837
		private static bool ijUIxTsIJkpVErgDvXmZdyvIBffR;

		// Token: 0x04001AB6 RID: 6838
		private static bool XcwctspvXUFVkwfDwKPwEYmMfyAP;

		// Token: 0x04001AB7 RID: 6839
		private static string hWFhdYjFhagjhbPHHTJdoyZQubhvA;

		// Token: 0x04001AB8 RID: 6840
		private static ScriptingBackend nIrqQzlYpBOezfZkJXDbMNsZFYrH;

		// Token: 0x04001AB9 RID: 6841
		private static ScriptingAPILevel AKqcLaVjVjsKZJfKEWlijWxbmoSO;

		// Token: 0x04001ABA RID: 6842
		private static bool qJICRBwwjGxgZJSPScijEJMBIoAD;

		// Token: 0x04001ABB RID: 6843
		private static IExternalTools NSZfqNAxhMytrrRDBlyMGlSSgyQs;

		// Token: 0x04001ABC RID: 6844
		[CompilerGenerated]
		private static IAndroidFallbackPlatformHelper JTrBPMauZwXwVDFzWetEEoqKbydXb;

		// Token: 0x04001ABD RID: 6845
		private static bool kBKapwCQMFXDuJUvxJoOlaqBHcGaA;

		// Token: 0x02000465 RID: 1125
		internal struct htINlgmxNexIbIrQdnMVxwpDgsQg
		{
			// Token: 0x06002E23 RID: 11811 RVA: 0x00031563 File Offset: 0x0002F763
			public htINlgmxNexIbIrQdnMVxwpDgsQg(Platform A_1, Platform A_2, EditorPlatform A_3, bool A_4, WebplayerPlatform A_5, ScriptingBackend A_6, ScriptingAPILevel A_7, IExternalTools A_8)
			{
				this.pgArUkfpiKvDNpWNgNzaYWaARuiU = A_1;
				this.gLCbelnNhuVMkXZJvErdSOyvWBau = A_2;
				this.MjeYNGBUNNNNRnkILMjpTlPhOFPV = A_3;
				this.jWsyUfTfEOBmLvXGjNTqdlaNIlrn = A_4;
				this.xksLLwzcAUSqSLQwLsMoNxFoPDRS = A_5;
				this.zjixhNwRLpCBbjGDJugjWDoBOhRo = A_6;
				this.pqVONUZHgyHxnWEMXfYiaBLQErKr = A_7;
				this.gTrIhQbkiNQkWsbRFMNgZwgHXENi = A_8;
			}

			// Token: 0x04001ABE RID: 6846
			public Platform pgArUkfpiKvDNpWNgNzaYWaARuiU;

			// Token: 0x04001ABF RID: 6847
			public Platform gLCbelnNhuVMkXZJvErdSOyvWBau;

			// Token: 0x04001AC0 RID: 6848
			public EditorPlatform MjeYNGBUNNNNRnkILMjpTlPhOFPV;

			// Token: 0x04001AC1 RID: 6849
			public bool jWsyUfTfEOBmLvXGjNTqdlaNIlrn;

			// Token: 0x04001AC2 RID: 6850
			public WebplayerPlatform xksLLwzcAUSqSLQwLsMoNxFoPDRS;

			// Token: 0x04001AC3 RID: 6851
			public ScriptingBackend zjixhNwRLpCBbjGDJugjWDoBOhRo;

			// Token: 0x04001AC4 RID: 6852
			public ScriptingAPILevel pqVONUZHgyHxnWEMXfYiaBLQErKr;

			// Token: 0x04001AC5 RID: 6853
			public IExternalTools gTrIhQbkiNQkWsbRFMNgZwgHXENi;
		}

		// Token: 0x02000466 RID: 1126
		public enum UnityVersion
		{
			// Token: 0x04001AC7 RID: 6855
			UNITY_2_6,
			// Token: 0x04001AC8 RID: 6856
			UNITY_2_6_1,
			// Token: 0x04001AC9 RID: 6857
			UNITY_3_0,
			// Token: 0x04001ACA RID: 6858
			UNITY_3_0_0,
			// Token: 0x04001ACB RID: 6859
			UNITY_3_1,
			// Token: 0x04001ACC RID: 6860
			UNITY_3_2,
			// Token: 0x04001ACD RID: 6861
			UNITY_3_3,
			// Token: 0x04001ACE RID: 6862
			UNITY_3_4,
			// Token: 0x04001ACF RID: 6863
			UNITY_3_5,
			// Token: 0x04001AD0 RID: 6864
			UNITY_3_5_2,
			// Token: 0x04001AD1 RID: 6865
			UNITY_3_5_7,
			// Token: 0x04001AD2 RID: 6866
			UNITY_3_MAX,
			// Token: 0x04001AD3 RID: 6867
			UNITY_4_0,
			// Token: 0x04001AD4 RID: 6868
			UNITY_4_0_1,
			// Token: 0x04001AD5 RID: 6869
			UNITY_4_1,
			// Token: 0x04001AD6 RID: 6870
			UNITY_4_2,
			// Token: 0x04001AD7 RID: 6871
			UNITY_4_3,
			// Token: 0x04001AD8 RID: 6872
			UNITY_4_4,
			// Token: 0x04001AD9 RID: 6873
			UNITY_4_5,
			// Token: 0x04001ADA RID: 6874
			UNITY_4_6,
			// Token: 0x04001ADB RID: 6875
			UNITY_4_6_3p1,
			// Token: 0x04001ADC RID: 6876
			UNITY_4_6_3p1Plus,
			// Token: 0x04001ADD RID: 6877
			UNITY_4_7,
			// Token: 0x04001ADE RID: 6878
			UNITY_4_8,
			// Token: 0x04001ADF RID: 6879
			UNITY_4_9,
			// Token: 0x04001AE0 RID: 6880
			UNITY_4_MAX,
			// Token: 0x04001AE1 RID: 6881
			UNITY_5_0,
			// Token: 0x04001AE2 RID: 6882
			UNITY_5_0_0p1,
			// Token: 0x04001AE3 RID: 6883
			UNITY_5_0_0p1Plus,
			// Token: 0x04001AE4 RID: 6884
			UNITY_5_0_1,
			// Token: 0x04001AE5 RID: 6885
			UNITY_5_0_2,
			// Token: 0x04001AE6 RID: 6886
			UNITY_5_1,
			// Token: 0x04001AE7 RID: 6887
			UNITY_5_2,
			// Token: 0x04001AE8 RID: 6888
			UNITY_5_3,
			// Token: 0x04001AE9 RID: 6889
			UNITY_5_4,
			// Token: 0x04001AEA RID: 6890
			UNITY_5_5,
			// Token: 0x04001AEB RID: 6891
			UNITY_5_6,
			// Token: 0x04001AEC RID: 6892
			UNITY_5_7,
			// Token: 0x04001AED RID: 6893
			UNITY_5_8,
			// Token: 0x04001AEE RID: 6894
			UNITY_5_9,
			// Token: 0x04001AEF RID: 6895
			UNITY_5_MAX,
			// Token: 0x04001AF0 RID: 6896
			UNITY_2017_0,
			// Token: 0x04001AF1 RID: 6897
			UNITY_2017_1,
			// Token: 0x04001AF2 RID: 6898
			UNITY_2017_2,
			// Token: 0x04001AF3 RID: 6899
			UNITY_2017_3,
			// Token: 0x04001AF4 RID: 6900
			UNITY_2017_4,
			// Token: 0x04001AF5 RID: 6901
			UNITY_2017_5,
			// Token: 0x04001AF6 RID: 6902
			UNITY_2017_6,
			// Token: 0x04001AF7 RID: 6903
			UNITY_2017_7,
			// Token: 0x04001AF8 RID: 6904
			UNITY_2017_8,
			// Token: 0x04001AF9 RID: 6905
			UNITY_2017_9,
			// Token: 0x04001AFA RID: 6906
			UNITY_2017_MAX,
			// Token: 0x04001AFB RID: 6907
			UNITY_2018_0,
			// Token: 0x04001AFC RID: 6908
			UNITY_2018_1,
			// Token: 0x04001AFD RID: 6909
			UNITY_2018_2,
			// Token: 0x04001AFE RID: 6910
			UNITY_2018_3,
			// Token: 0x04001AFF RID: 6911
			UNITY_2018_4,
			// Token: 0x04001B00 RID: 6912
			UNITY_2018_5,
			// Token: 0x04001B01 RID: 6913
			UNITY_2018_6,
			// Token: 0x04001B02 RID: 6914
			UNITY_2018_7,
			// Token: 0x04001B03 RID: 6915
			UNITY_2018_8,
			// Token: 0x04001B04 RID: 6916
			UNITY_2018_9,
			// Token: 0x04001B05 RID: 6917
			UNITY_2018_MAX,
			// Token: 0x04001B06 RID: 6918
			UNITY_2019_0,
			// Token: 0x04001B07 RID: 6919
			UNITY_2019_1,
			// Token: 0x04001B08 RID: 6920
			UNITY_2019_2,
			// Token: 0x04001B09 RID: 6921
			UNITY_2019_3,
			// Token: 0x04001B0A RID: 6922
			UNITY_2019_4,
			// Token: 0x04001B0B RID: 6923
			UNITY_2019_5,
			// Token: 0x04001B0C RID: 6924
			UNITY_2019_6,
			// Token: 0x04001B0D RID: 6925
			UNITY_2019_7,
			// Token: 0x04001B0E RID: 6926
			UNITY_2019_8,
			// Token: 0x04001B0F RID: 6927
			UNITY_2019_9,
			// Token: 0x04001B10 RID: 6928
			UNITY_2019_MAX,
			// Token: 0x04001B11 RID: 6929
			UNITY_2020_0,
			// Token: 0x04001B12 RID: 6930
			UNITY_2020_1,
			// Token: 0x04001B13 RID: 6931
			UNITY_2020_2,
			// Token: 0x04001B14 RID: 6932
			UNITY_2020_3,
			// Token: 0x04001B15 RID: 6933
			UNITY_2020_4,
			// Token: 0x04001B16 RID: 6934
			UNITY_2020_5,
			// Token: 0x04001B17 RID: 6935
			UNITY_2020_6,
			// Token: 0x04001B18 RID: 6936
			UNITY_2020_7,
			// Token: 0x04001B19 RID: 6937
			UNITY_2020_8,
			// Token: 0x04001B1A RID: 6938
			UNITY_2020_9,
			// Token: 0x04001B1B RID: 6939
			UNITY_2020_MAX,
			// Token: 0x04001B1C RID: 6940
			UNITY_2021_0,
			// Token: 0x04001B1D RID: 6941
			UNITY_2021_1,
			// Token: 0x04001B1E RID: 6942
			UNITY_2021_2,
			// Token: 0x04001B1F RID: 6943
			UNITY_2021_3,
			// Token: 0x04001B20 RID: 6944
			UNITY_2021_4,
			// Token: 0x04001B21 RID: 6945
			UNITY_2021_5,
			// Token: 0x04001B22 RID: 6946
			UNITY_2021_6,
			// Token: 0x04001B23 RID: 6947
			UNITY_2021_7,
			// Token: 0x04001B24 RID: 6948
			UNITY_2021_8,
			// Token: 0x04001B25 RID: 6949
			UNITY_2021_9,
			// Token: 0x04001B26 RID: 6950
			UNITY_2021_MAX,
			// Token: 0x04001B27 RID: 6951
			UNITY_2022_0,
			// Token: 0x04001B28 RID: 6952
			UNITY_2022_1,
			// Token: 0x04001B29 RID: 6953
			UNITY_2022_2,
			// Token: 0x04001B2A RID: 6954
			UNITY_2022_3,
			// Token: 0x04001B2B RID: 6955
			UNITY_2022_4,
			// Token: 0x04001B2C RID: 6956
			UNITY_2022_5,
			// Token: 0x04001B2D RID: 6957
			UNITY_2022_6,
			// Token: 0x04001B2E RID: 6958
			UNITY_2022_7,
			// Token: 0x04001B2F RID: 6959
			UNITY_2022_8,
			// Token: 0x04001B30 RID: 6960
			UNITY_2022_9,
			// Token: 0x04001B31 RID: 6961
			UNITY_2022_MAX,
			// Token: 0x04001B32 RID: 6962
			UNITY_2023_0,
			// Token: 0x04001B33 RID: 6963
			UNITY_2023_1,
			// Token: 0x04001B34 RID: 6964
			UNITY_2023_2,
			// Token: 0x04001B35 RID: 6965
			UNITY_2023_3,
			// Token: 0x04001B36 RID: 6966
			UNITY_2023_4,
			// Token: 0x04001B37 RID: 6967
			UNITY_2023_5,
			// Token: 0x04001B38 RID: 6968
			UNITY_2023_6,
			// Token: 0x04001B39 RID: 6969
			UNITY_2023_7,
			// Token: 0x04001B3A RID: 6970
			UNITY_2023_8,
			// Token: 0x04001B3B RID: 6971
			UNITY_2023_9,
			// Token: 0x04001B3C RID: 6972
			UNITY_2023_MAX,
			// Token: 0x04001B3D RID: 6973
			UNITY_2024_0,
			// Token: 0x04001B3E RID: 6974
			UNITY_2024_1,
			// Token: 0x04001B3F RID: 6975
			UNITY_2024_2,
			// Token: 0x04001B40 RID: 6976
			UNITY_2024_3,
			// Token: 0x04001B41 RID: 6977
			UNITY_2024_4,
			// Token: 0x04001B42 RID: 6978
			UNITY_2024_5,
			// Token: 0x04001B43 RID: 6979
			UNITY_2024_6,
			// Token: 0x04001B44 RID: 6980
			UNITY_2024_7,
			// Token: 0x04001B45 RID: 6981
			UNITY_2024_8,
			// Token: 0x04001B46 RID: 6982
			UNITY_2024_9,
			// Token: 0x04001B47 RID: 6983
			UNITY_2024_MAX,
			// Token: 0x04001B48 RID: 6984
			UNITY_2025_0,
			// Token: 0x04001B49 RID: 6985
			UNITY_2025_1,
			// Token: 0x04001B4A RID: 6986
			UNITY_2025_2,
			// Token: 0x04001B4B RID: 6987
			UNITY_2025_3,
			// Token: 0x04001B4C RID: 6988
			UNITY_2025_4,
			// Token: 0x04001B4D RID: 6989
			UNITY_2025_5,
			// Token: 0x04001B4E RID: 6990
			UNITY_2025_6,
			// Token: 0x04001B4F RID: 6991
			UNITY_2025_7,
			// Token: 0x04001B50 RID: 6992
			UNITY_2025_8,
			// Token: 0x04001B51 RID: 6993
			UNITY_2025_9,
			// Token: 0x04001B52 RID: 6994
			UNITY_2025_MAX,
			// Token: 0x04001B53 RID: 6995
			Unknown = 1000
		}

		// Token: 0x02000467 RID: 1127
		[CustomObfuscation(rename = false)]
		[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
		internal class UnityVersionClass
		{
			// Token: 0x06002E24 RID: 11812 RVA: 0x000B1AE8 File Offset: 0x000AFCE8
			public UnityVersionClass(string A_1)
			{
				this.type = UnityTools.UnityVersionClass.VswCfIedMeUKyccyugVQcQHzNTJcb.Normal;
				string[] array = A_1.Split(new char[] { '.' });
				string text = array[array.Length - 1];
				if (Regex.IsMatch(text, ".*[a-zA-Z]+.*"))
				{
					if (Regex.IsMatch(text, ".*[bB]+.*", 1))
					{
						this.type = UnityTools.UnityVersionClass.VswCfIedMeUKyccyugVQcQHzNTJcb.Beta;
					}
					else if (Regex.IsMatch(text, ".*[pP]+.*", 1))
					{
						this.type = UnityTools.UnityVersionClass.VswCfIedMeUKyccyugVQcQHzNTJcb.Patch;
					}
					text = Regex.Replace(text, "[a-zA-Z]", "|");
					if (text.Contains("|"))
					{
						string[] array2 = text.Split(new char[] { '|' });
						if (array2.Length != 0)
						{
							int.TryParse(array2[0], ref this.maintenance);
						}
						if (array2.Length > 1)
						{
							int.TryParse(array2[1], ref this.build);
						}
					}
					else
					{
						int.TryParse(text, ref this.maintenance);
					}
					Array.Resize<string>(ref array, array.Length - 1);
				}
				else
				{
					int.TryParse(text, ref this.maintenance);
				}
				if (array.Length != 0)
				{
					int.TryParse(array[0], ref this.major);
				}
				if (array.Length > 1)
				{
					int.TryParse(array[1], ref this.minor);
				}
			}

			// Token: 0x06002E25 RID: 11813 RVA: 0x000B1C04 File Offset: 0x000AFE04
			public override string ToString()
			{
				return string.Concat(new string[]
				{
					this.major.ToString(),
					".",
					this.minor.ToString(),
					".",
					this.maintenance.ToString(),
					this.ZpORGgLOgSImuOsWDbOQkGVxgdjy(this.type),
					this.build.ToString()
				});
			}

			// Token: 0x06002E26 RID: 11814 RVA: 0x000315A2 File Offset: 0x0002F7A2
			private string ZpORGgLOgSImuOsWDbOQkGVxgdjy(UnityTools.UnityVersionClass.VswCfIedMeUKyccyugVQcQHzNTJcb A_1)
			{
				switch (A_1)
				{
				case UnityTools.UnityVersionClass.VswCfIedMeUKyccyugVQcQHzNTJcb.Normal:
					return "f";
				case UnityTools.UnityVersionClass.VswCfIedMeUKyccyugVQcQHzNTJcb.Beta:
					return "b";
				case UnityTools.UnityVersionClass.VswCfIedMeUKyccyugVQcQHzNTJcb.Patch:
					return "p";
				default:
					throw new NotImplementedException();
				}
			}

			// Token: 0x06002E27 RID: 11815 RVA: 0x000315CF File Offset: 0x0002F7CF
			public override bool Equals(object obj)
			{
				return obj is UnityTools.UnityVersionClass && this == (UnityTools.UnityVersionClass)obj;
			}

			// Token: 0x06002E28 RID: 11816 RVA: 0x000315E7 File Offset: 0x0002F7E7
			public override int GetHashCode()
			{
				return base.GetHashCode();
			}

			// Token: 0x06002E29 RID: 11817 RVA: 0x000315EF File Offset: 0x0002F7EF
			public static bool operator <(UnityTools.UnityVersionClass a, UnityTools.UnityVersionClass b)
			{
				return UnityTools.UnityVersionClass.Comparison(a, b) < 0;
			}

			// Token: 0x06002E2A RID: 11818 RVA: 0x000315FB File Offset: 0x0002F7FB
			public static bool operator >(UnityTools.UnityVersionClass a, UnityTools.UnityVersionClass b)
			{
				return UnityTools.UnityVersionClass.Comparison(a, b) > 0;
			}

			// Token: 0x06002E2B RID: 11819 RVA: 0x00031607 File Offset: 0x0002F807
			public static bool operator >=(UnityTools.UnityVersionClass a, UnityTools.UnityVersionClass b)
			{
				return UnityTools.UnityVersionClass.Comparison(a, b) >= 0;
			}

			// Token: 0x06002E2C RID: 11820 RVA: 0x00031616 File Offset: 0x0002F816
			public static bool operator <=(UnityTools.UnityVersionClass a, UnityTools.UnityVersionClass b)
			{
				return UnityTools.UnityVersionClass.Comparison(a, b) <= 0;
			}

			// Token: 0x06002E2D RID: 11821 RVA: 0x00031625 File Offset: 0x0002F825
			public static bool operator ==(UnityTools.UnityVersionClass a, UnityTools.UnityVersionClass b)
			{
				return UnityTools.UnityVersionClass.Comparison(a, b) == 0;
			}

			// Token: 0x06002E2E RID: 11822 RVA: 0x00031631 File Offset: 0x0002F831
			public static bool operator !=(UnityTools.UnityVersionClass a, UnityTools.UnityVersionClass b)
			{
				return UnityTools.UnityVersionClass.Comparison(a, b) != 0;
			}

			// Token: 0x06002E2F RID: 11823 RVA: 0x000B1C80 File Offset: 0x000AFE80
			public static int Comparison(UnityTools.UnityVersionClass a, UnityTools.UnityVersionClass b)
			{
				if (object.Equals(a, null) && object.Equals(b, null))
				{
					return 0;
				}
				if (object.Equals(a, null))
				{
					return -1;
				}
				if (object.Equals(b, null))
				{
					return 1;
				}
				if (a.major > b.major)
				{
					return 1;
				}
				if (a.major < b.major)
				{
					return -1;
				}
				if (a.minor > b.minor)
				{
					return 1;
				}
				if (a.minor < b.minor)
				{
					return -1;
				}
				if (a.maintenance > b.maintenance)
				{
					return 1;
				}
				if (a.maintenance < b.maintenance)
				{
					return -1;
				}
				if (UnityTools.UnityVersionClass.azVjYCTgWqZMIshTyaTpBBcdmbIv(a.type) > UnityTools.UnityVersionClass.azVjYCTgWqZMIshTyaTpBBcdmbIv(b.type))
				{
					return 1;
				}
				if (UnityTools.UnityVersionClass.azVjYCTgWqZMIshTyaTpBBcdmbIv(a.type) < UnityTools.UnityVersionClass.azVjYCTgWqZMIshTyaTpBBcdmbIv(b.type))
				{
					return -1;
				}
				if (a.build > b.build)
				{
					return 1;
				}
				if (a.build < b.build)
				{
					return -1;
				}
				return 0;
			}

			// Token: 0x06002E30 RID: 11824 RVA: 0x000B1D6C File Offset: 0x000AFF6C
			public static bool IsValidVersionString(string versionString)
			{
				if (string.IsNullOrEmpty(versionString))
				{
					return false;
				}
				if (!versionString.Contains("."))
				{
					return false;
				}
				string[] array = versionString.Split(new char[] { '.' });
				int num;
				return array.Length >= 3 && Regex.IsMatch(array[0], "^[0-9]+$") && Regex.IsMatch(array[1], "^[0-9]+$") && int.TryParse(array[0], ref num) && int.TryParse(array[1], ref num) && Regex.IsMatch(array[2], "^[0-9]+");
			}

			// Token: 0x06002E31 RID: 11825 RVA: 0x0003163D File Offset: 0x0002F83D
			private static int azVjYCTgWqZMIshTyaTpBBcdmbIv(UnityTools.UnityVersionClass.VswCfIedMeUKyccyugVQcQHzNTJcb A_0)
			{
				switch (A_0)
				{
				case UnityTools.UnityVersionClass.VswCfIedMeUKyccyugVQcQHzNTJcb.Normal:
					return 10;
				case UnityTools.UnityVersionClass.VswCfIedMeUKyccyugVQcQHzNTJcb.Beta:
					return 0;
				case UnityTools.UnityVersionClass.VswCfIedMeUKyccyugVQcQHzNTJcb.Patch:
					return 100;
				default:
					throw new NotImplementedException();
				}
			}

			// Token: 0x04001B54 RID: 6996
			public readonly int major;

			// Token: 0x04001B55 RID: 6997
			public readonly int minor;

			// Token: 0x04001B56 RID: 6998
			public readonly int maintenance;

			// Token: 0x04001B57 RID: 6999
			public readonly UnityTools.UnityVersionClass.VswCfIedMeUKyccyugVQcQHzNTJcb type;

			// Token: 0x04001B58 RID: 7000
			public readonly int build;

			// Token: 0x02000468 RID: 1128
			public enum VswCfIedMeUKyccyugVQcQHzNTJcb
			{
				// Token: 0x04001B5A RID: 7002
				Normal,
				// Token: 0x04001B5B RID: 7003
				Beta,
				// Token: 0x04001B5C RID: 7004
				Patch
			}
		}
	}
}
