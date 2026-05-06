using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Rewired.Config;
using Rewired.Data;
using Rewired.Data.Mapping;
using Rewired.InputManagers;
using Rewired.Interfaces;
using Rewired.Platforms;
using Rewired.Platforms.XboxOne;
using Rewired.Utils;
using Rewired.Utils.Classes;
using Rewired.Utils.Classes.Data;
using Rewired.Utils.Classes.Utility;
using Rewired.Utils.Interfaces;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000192 RID: 402
	public static class ReInput
	{
		// Token: 0x0600130D RID: 4877 RVA: 0x000704EC File Offset: 0x0006E6EC
		static ReInput()
		{
			SafeDelegate.S_ExceptionHandler = new Action<Exception>(ReInput.tuieVOeOBRiPgFEsWrAKVLvLePRl.<>9.OSnESRxvqqdTGceibwISkFjPMoLAA);
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x0600130E RID: 4878 RVA: 0x0001F4D7 File Offset: 0x0001D6D7
		private static PsgFklDKmxJjCtkzktjbOxRWnecr JuRBKKHriddzkEYgHquAqSHAHnCfC
		{
			get
			{
				PsgFklDKmxJjCtkzktjbOxRWnecr psgFklDKmxJjCtkzktjbOxRWnecr;
				if ((psgFklDKmxJjCtkzktjbOxRWnecr = ReInput.hBotNsgSKiEZCWVNSufMumJAkwpg) == null)
				{
					psgFklDKmxJjCtkzktjbOxRWnecr = (ReInput.hBotNsgSKiEZCWVNSufMumJAkwpg = new PsgFklDKmxJjCtkzktjbOxRWnecr(ReInput.HOFDMvkspYOSlLZuZxycEuVxZqKS.updateLoop));
				}
				return psgFklDKmxJjCtkzktjbOxRWnecr;
			}
		}

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x0600130F RID: 4879 RVA: 0x0001F4F7 File Offset: 0x0001D6F7
		// (remove) Token: 0x06001310 RID: 4880 RVA: 0x0001F509 File Offset: 0x0001D709
		public static event Action<ControllerStatusChangedEventArgs> ControllerConnectedEvent
		{
			add
			{
				ReInput.fTmPrNUJiXQRBsVEfKRnauweReiq += value;
			}
			remove
			{
				ReInput.fTmPrNUJiXQRBsVEfKRnauweReiq -= value;
			}
		}

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06001311 RID: 4881 RVA: 0x0001F51B File Offset: 0x0001D71B
		// (remove) Token: 0x06001312 RID: 4882 RVA: 0x0001F52D File Offset: 0x0001D72D
		public static event Action<ControllerStatusChangedEventArgs> ControllerPreDisconnectEvent
		{
			add
			{
				ReInput.QIceizHWacJprjSlkMbggJIDFBSpB += value;
			}
			remove
			{
				ReInput.QIceizHWacJprjSlkMbggJIDFBSpB -= value;
			}
		}

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06001313 RID: 4883 RVA: 0x0001F53F File Offset: 0x0001D73F
		// (remove) Token: 0x06001314 RID: 4884 RVA: 0x0001F551 File Offset: 0x0001D751
		public static event Action<ControllerStatusChangedEventArgs> ControllerDisconnectedEvent
		{
			add
			{
				ReInput.MLbZcThPWoaBEQEzfqIVEVRoPdMp += value;
			}
			remove
			{
				ReInput.MLbZcThPWoaBEQEzfqIVEVRoPdMp -= value;
			}
		}

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06001315 RID: 4885 RVA: 0x0001F563 File Offset: 0x0001D763
		// (remove) Token: 0x06001316 RID: 4886 RVA: 0x0001F575 File Offset: 0x0001D775
		public static event Action InputSourceUpdateEvent
		{
			add
			{
				ReInput.ArewLzUYZsQlUcQtBsdUODdSghQl += value;
			}
			remove
			{
				ReInput.ArewLzUYZsQlUcQtBsdUODdSghQl -= value;
			}
		}

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06001317 RID: 4887 RVA: 0x0001F587 File Offset: 0x0001D787
		// (remove) Token: 0x06001318 RID: 4888 RVA: 0x0001F599 File Offset: 0x0001D799
		public static event Action EditorRecompileEvent
		{
			add
			{
				ReInput.EmnccGnQbBzPDePvRRNEbvCYAEEd += value;
			}
			remove
			{
				ReInput.EmnccGnQbBzPDePvRRNEbvCYAEEd -= value;
			}
		}

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06001319 RID: 4889 RVA: 0x0001F5AB File Offset: 0x0001D7AB
		// (remove) Token: 0x0600131A RID: 4890 RVA: 0x0001F5BD File Offset: 0x0001D7BD
		public static event Action PreShutDownEvent
		{
			add
			{
				ReInput.AHnehZqAmONCxSHuGJttZECuTEhN += value;
			}
			remove
			{
				ReInput.AHnehZqAmONCxSHuGJttZECuTEhN -= value;
			}
		}

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x0600131B RID: 4891 RVA: 0x0001F5CF File Offset: 0x0001D7CF
		// (remove) Token: 0x0600131C RID: 4892 RVA: 0x0001F5E1 File Offset: 0x0001D7E1
		public static event Action ShutDownEvent
		{
			add
			{
				ReInput.CnCHYTOdLbPFWvCsiSkjHScHDBEQ += value;
			}
			remove
			{
				ReInput.CnCHYTOdLbPFWvCsiSkjHScHDBEQ -= value;
			}
		}

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x0600131D RID: 4893 RVA: 0x0001F5F3 File Offset: 0x0001D7F3
		// (remove) Token: 0x0600131E RID: 4894 RVA: 0x0001F605 File Offset: 0x0001D805
		public static event Action InitializedEvent
		{
			add
			{
				ReInput.uYmMoArVEPpdTdPtuweMRISmXhjF += value;
			}
			remove
			{
				ReInput.uYmMoArVEPpdTdPtuweMRISmXhjF -= value;
			}
		}

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x0600131F RID: 4895 RVA: 0x0001F617 File Offset: 0x0001D817
		// (remove) Token: 0x06001320 RID: 4896 RVA: 0x0001F62E File Offset: 0x0001D82E
		[CustomObfuscation(rename = false)]
		internal static event Action<bool> ApplicationFocusChangedEvent
		{
			add
			{
				ReInput._ApplicationFocusChangedEvent = (Action<bool>)Delegate.Combine(ReInput._ApplicationFocusChangedEvent, value);
			}
			remove
			{
				ReInput._ApplicationFocusChangedEvent = (Action<bool>)Delegate.Remove(ReInput._ApplicationFocusChangedEvent, value);
			}
		}

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x06001321 RID: 4897 RVA: 0x0001F645 File Offset: 0x0001D845
		// (remove) Token: 0x06001322 RID: 4898 RVA: 0x0001F65C File Offset: 0x0001D85C
		[CustomObfuscation(rename = false)]
		internal static event Action<bool> ApplicationPauseChangedEvent
		{
			add
			{
				ReInput._ApplicationPauseChangedEvent = (Action<bool>)Delegate.Combine(ReInput._ApplicationPauseChangedEvent, value);
			}
			remove
			{
				ReInput._ApplicationPauseChangedEvent = (Action<bool>)Delegate.Remove(ReInput._ApplicationPauseChangedEvent, value);
			}
		}

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x06001323 RID: 4899 RVA: 0x0001F673 File Offset: 0x0001D873
		// (remove) Token: 0x06001324 RID: 4900 RVA: 0x0001F68A File Offset: 0x0001D88A
		[CustomObfuscation(rename = false)]
		internal static event Action EarlyUpdateEvent
		{
			add
			{
				ReInput.XJpodjgvPedYMnFuRdhrWSRChtQM = (Action)Delegate.Combine(ReInput.XJpodjgvPedYMnFuRdhrWSRChtQM, value);
			}
			remove
			{
				ReInput.XJpodjgvPedYMnFuRdhrWSRChtQM = (Action)Delegate.Remove(ReInput.XJpodjgvPedYMnFuRdhrWSRChtQM, value);
			}
		}

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x06001325 RID: 4901 RVA: 0x0001F6A1 File Offset: 0x0001D8A1
		// (remove) Token: 0x06001326 RID: 4902 RVA: 0x0001F6B8 File Offset: 0x0001D8B8
		[CustomObfuscation(rename = false)]
		internal static event Action<UpdateLoopType> BeforeTimeManagerUpdateEvent
		{
			add
			{
				ReInput.GcuEUkbGpYcnbRBPnMbxlaaFaQXH = (Action<UpdateLoopType>)Delegate.Combine(ReInput.GcuEUkbGpYcnbRBPnMbxlaaFaQXH, value);
			}
			remove
			{
				ReInput.GcuEUkbGpYcnbRBPnMbxlaaFaQXH = (Action<UpdateLoopType>)Delegate.Remove(ReInput.GcuEUkbGpYcnbRBPnMbxlaaFaQXH, value);
			}
		}

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x06001327 RID: 4903 RVA: 0x0001F6CF File Offset: 0x0001D8CF
		// (remove) Token: 0x06001328 RID: 4904 RVA: 0x0001F6E6 File Offset: 0x0001D8E6
		[CustomObfuscation(rename = false)]
		internal static event Action<UpdateLoopType> UpdateStartedEvent
		{
			add
			{
				ReInput.WViofWOTjNeReIneVCcsHGZsjggBA = (Action<UpdateLoopType>)Delegate.Combine(ReInput.WViofWOTjNeReIneVCcsHGZsjggBA, value);
			}
			remove
			{
				ReInput.WViofWOTjNeReIneVCcsHGZsjggBA = (Action<UpdateLoopType>)Delegate.Remove(ReInput.WViofWOTjNeReIneVCcsHGZsjggBA, value);
			}
		}

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x06001329 RID: 4905 RVA: 0x0001F6FD File Offset: 0x0001D8FD
		// (remove) Token: 0x0600132A RID: 4906 RVA: 0x0001F714 File Offset: 0x0001D914
		[CustomObfuscation(rename = false)]
		internal static event Action<UpdateLoopType> UpdateEndedEvent
		{
			add
			{
				ReInput.EjksUHTvUvifnqlHnLpMESXkrSOP = (Action<UpdateLoopType>)Delegate.Combine(ReInput.EjksUHTvUvifnqlHnLpMESXkrSOP, value);
			}
			remove
			{
				ReInput.EjksUHTvUvifnqlHnLpMESXkrSOP = (Action<UpdateLoopType>)Delegate.Remove(ReInput.EjksUHTvUvifnqlHnLpMESXkrSOP, value);
			}
		}

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x0600132B RID: 4907 RVA: 0x0001F72B File Offset: 0x0001D92B
		// (remove) Token: 0x0600132C RID: 4908 RVA: 0x0001F742 File Offset: 0x0001D942
		[CustomObfuscation(rename = false)]
		internal static event Action LateUpdateEvent
		{
			add
			{
				ReInput.aTYaFcGaQaIwpsBocHLKetXGduuqB = (Action)Delegate.Combine(ReInput.aTYaFcGaQaIwpsBocHLKetXGduuqB, value);
			}
			remove
			{
				ReInput.aTYaFcGaQaIwpsBocHLKetXGduuqB = (Action)Delegate.Remove(ReInput.aTYaFcGaQaIwpsBocHLKetXGduuqB, value);
			}
		}

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x0600132D RID: 4909 RVA: 0x0001F759 File Offset: 0x0001D959
		// (remove) Token: 0x0600132E RID: 4910 RVA: 0x0001F770 File Offset: 0x0001D970
		[CustomObfuscation(rename = false)]
		internal static event Action<bool> ApplicationIsFullScreenChangedEvent
		{
			add
			{
				ReInput.ddVHMpRGbJluefHvAiQjjBNPwEqt = (Action<bool>)Delegate.Combine(ReInput.ddVHMpRGbJluefHvAiQjjBNPwEqt, value);
			}
			remove
			{
				ReInput.ddVHMpRGbJluefHvAiQjjBNPwEqt = (Action<bool>)Delegate.Remove(ReInput.ddVHMpRGbJluefHvAiQjjBNPwEqt, value);
			}
		}

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x0600132F RID: 4911 RVA: 0x0001F787 File Offset: 0x0001D987
		// (remove) Token: 0x06001330 RID: 4912 RVA: 0x0001F79E File Offset: 0x0001D99E
		[CustomObfuscation(rename = false)]
		internal static event Action<bool> ApplicationRunInBackgroundChangedEvent
		{
			add
			{
				ReInput.QMvnWpzoxGmEeJEFxkiNNqIjLFnF = (Action<bool>)Delegate.Combine(ReInput.QMvnWpzoxGmEeJEFxkiNNqIjLFnF, value);
			}
			remove
			{
				ReInput.QMvnWpzoxGmEeJEFxkiNNqIjLFnF = (Action<bool>)Delegate.Remove(ReInput.QMvnWpzoxGmEeJEFxkiNNqIjLFnF, value);
			}
		}

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06001331 RID: 4913 RVA: 0x0001F7B5 File Offset: 0x0001D9B5
		// (remove) Token: 0x06001332 RID: 4914 RVA: 0x0001F7CC File Offset: 0x0001D9CC
		[CustomObfuscation(rename = false)]
		internal static event Action<bool> TimeScalePauseChangedEvent
		{
			add
			{
				ReInput.HvhoWpBXfweQZllaVAmudTKzEyrg = (Action<bool>)Delegate.Combine(ReInput.HvhoWpBXfweQZllaVAmudTKzEyrg, value);
			}
			remove
			{
				ReInput.HvhoWpBXfweQZllaVAmudTKzEyrg = (Action<bool>)Delegate.Remove(ReInput.HvhoWpBXfweQZllaVAmudTKzEyrg, value);
			}
		}

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x06001333 RID: 4915 RVA: 0x0001F7E3 File Offset: 0x0001D9E3
		// (remove) Token: 0x06001334 RID: 4916 RVA: 0x0001F7FA File Offset: 0x0001D9FA
		[CustomObfuscation(rename = false)]
		internal static event Action<FullScreenMode> ApplicationFullScreenModeChangedEvent
		{
			add
			{
				ReInput.RElMjrosREMNWOECdKECiYSKKyXv = (Action<FullScreenMode>)Delegate.Combine(ReInput.RElMjrosREMNWOECdKECiYSKKyXv, value);
			}
			remove
			{
				ReInput.RElMjrosREMNWOECdKECiYSKKyXv = (Action<FullScreenMode>)Delegate.Remove(ReInput.RElMjrosREMNWOECdKECiYSKKyXv, value);
			}
		}

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06001335 RID: 4917 RVA: 0x0001F811 File Offset: 0x0001DA11
		// (remove) Token: 0x06001336 RID: 4918 RVA: 0x0001F828 File Offset: 0x0001DA28
		[CustomObfuscation(rename = false)]
		internal static event Action SceneLoadedEvent
		{
			add
			{
				ReInput.rfhfBbaTktYTKIglUrLIrHStDyqf = (Action)Delegate.Combine(ReInput.rfhfBbaTktYTKIglUrLIrHStDyqf, value);
			}
			remove
			{
				ReInput.rfhfBbaTktYTKIglUrLIrHStDyqf = (Action)Delegate.Remove(ReInput.rfhfBbaTktYTKIglUrLIrHStDyqf, value);
			}
		}

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x06001337 RID: 4919 RVA: 0x0001F83F File Offset: 0x0001DA3F
		// (remove) Token: 0x06001338 RID: 4920 RVA: 0x0001F856 File Offset: 0x0001DA56
		[CustomObfuscation(rename = false)]
		internal static event Action<bool> EditorPauseChangedEvent
		{
			add
			{
				ReInput.MWRYLekXhuHXykPoKpsOGxQtnfJu = (Action<bool>)Delegate.Combine(ReInput.MWRYLekXhuHXykPoKpsOGxQtnfJu, value);
			}
			remove
			{
				ReInput.MWRYLekXhuHXykPoKpsOGxQtnfJu = (Action<bool>)Delegate.Remove(ReInput.MWRYLekXhuHXykPoKpsOGxQtnfJu, value);
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06001339 RID: 4921 RVA: 0x0001F86D File Offset: 0x0001DA6D
		public static ReInput.PlayerHelper players
		{
			get
			{
				if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
				{
					ReInput.YubCxhQSQnMsatHVLOmjmCDNUtzD();
					return null;
				}
				return ReInput.LqSeQmopIIRqfDJScsbIuMCpukZI;
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x0600133A RID: 4922 RVA: 0x0001F882 File Offset: 0x0001DA82
		public static ReInput.ControllerHelper controllers
		{
			get
			{
				if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
				{
					ReInput.YubCxhQSQnMsatHVLOmjmCDNUtzD();
					return null;
				}
				return ReInput.TZSlVDkdfvZPbHVmBJbRsjqvRdxb;
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x0600133B RID: 4923 RVA: 0x0001F897 File Offset: 0x0001DA97
		public static ReInput.MappingHelper mapping
		{
			get
			{
				if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
				{
					ReInput.YubCxhQSQnMsatHVLOmjmCDNUtzD();
					return null;
				}
				return ReInput.tuRuEbKFKZAlspoSmEBlUUZtustg;
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x0600133C RID: 4924 RVA: 0x0001F8AC File Offset: 0x0001DAAC
		public static ReInput.UnityTouch touch
		{
			get
			{
				if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
				{
					ReInput.YubCxhQSQnMsatHVLOmjmCDNUtzD();
					return null;
				}
				return ReInput.fzrtoSQcBrEwqZXrHlllxHXtWvyj;
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x0600133D RID: 4925 RVA: 0x0001F8C1 File Offset: 0x0001DAC1
		public static ReInput.TimeHelper time
		{
			get
			{
				if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
				{
					ReInput.YubCxhQSQnMsatHVLOmjmCDNUtzD();
					return null;
				}
				return ReInput.rrTxldbuaPKlqkAveUtERQLFYmxI;
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x0600133E RID: 4926 RVA: 0x0001F8D6 File Offset: 0x0001DAD6
		public static IUserDataStore userDataStore
		{
			get
			{
				if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
				{
					ReInput.YubCxhQSQnMsatHVLOmjmCDNUtzD();
					return null;
				}
				return ReInput.GETdCtlBlWbRWVkQHCCuZUFxzTYm;
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x0600133F RID: 4927 RVA: 0x0001F8EB File Offset: 0x0001DAEB
		public static ReInput.ConfigHelper configuration
		{
			get
			{
				if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
				{
					ReInput.YubCxhQSQnMsatHVLOmjmCDNUtzD();
					return null;
				}
				return ReInput.crVASijEXMQHnCRyGHIypMZSABTc;
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001340 RID: 4928 RVA: 0x00070634 File Offset: 0x0006E834
		public static string programVersion
		{
			get
			{
				return string.Concat(new string[]
				{
					1.ToString(),
					".",
					1.ToString(),
					".",
					48.ToString(),
					".",
					0.ToString(),
					".U2021"
				});
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06001341 RID: 4929 RVA: 0x0001F900 File Offset: 0x0001DB00
		public static bool usingUnityInput
		{
			get
			{
				return ReInput.hnKGMRsSDYMejJVhjRFijKjlTYdc;
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06001342 RID: 4930 RVA: 0x0001F907 File Offset: 0x0001DB07
		public static bool unityJoystickIdentificationRequired
		{
			get
			{
				return ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV && (ReInput.isWindowsStandaloneWebplayerOrEditorPlatform && !UnityTools.windowsJoystickNamesReturnsEmptyStringsIfJoystickNull);
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06001343 RID: 4931 RVA: 0x0001F923 File Offset: 0x0001DB23
		public static bool isReady
		{
			get
			{
				return ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV;
			}
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x0001F92A File Offset: 0x0001DB2A
		public static void Reset()
		{
			if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return;
			}
			if (ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj == null)
			{
				return;
			}
			ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj.ResetAll();
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06001345 RID: 4933 RVA: 0x0001F94C File Offset: 0x0001DB4C
		[CustomObfuscation(rename = false)]
		internal static int id
		{
			get
			{
				return ReInput._id;
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06001346 RID: 4934 RVA: 0x0001F923 File Offset: 0x0001DB23
		[CustomObfuscation(rename = false)]
		internal static bool initialized
		{
			get
			{
				return ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV;
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06001347 RID: 4935 RVA: 0x0001F953 File Offset: 0x0001DB53
		[CustomObfuscation(rename = false)]
		internal static UpdateLoopType currentUpdateLoop
		{
			get
			{
				return ReInput.WoadasEKYPewGfiwoXsQerYCpmOWb;
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06001348 RID: 4936 RVA: 0x0001F95A File Offset: 0x0001DB5A
		[CustomObfuscation(rename = false)]
		internal static ConfigVars configVars
		{
			get
			{
				return ReInput.HOFDMvkspYOSlLZuZxycEuVxZqKS;
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06001349 RID: 4937 RVA: 0x0001F95A File Offset: 0x0001DB5A
		[CustomObfuscation(rename = false)]
		internal static IConfigVars_Internal pluginConfigVars
		{
			get
			{
				return ReInput.HOFDMvkspYOSlLZuZxycEuVxZqKS;
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x0600134A RID: 4938 RVA: 0x0001F961 File Offset: 0x0001DB61
		[CustomObfuscation(rename = false)]
		internal static UserData UserData
		{
			get
			{
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA;
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x0600134B RID: 4939 RVA: 0x0001F968 File Offset: 0x0001DB68
		[CustomObfuscation(rename = false)]
		internal static Platform currentPlatform
		{
			get
			{
				return ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ;
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x0600134C RID: 4940 RVA: 0x0001F96F File Offset: 0x0001DB6F
		[CustomObfuscation(rename = false)]
		internal static WebplayerPlatform webplayerPlatform
		{
			get
			{
				return ReInput.ZHnLDJLmwVegcDQBYgqZyHGirMQTA;
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x0600134D RID: 4941 RVA: 0x0001F976 File Offset: 0x0001DB76
		[CustomObfuscation(rename = false)]
		internal static EditorPlatform editorPlatform
		{
			get
			{
				return ReInput.bymKPWlDHZCaqFoxmYLUaTjUJzKmA;
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x0600134E RID: 4942 RVA: 0x000706A0 File Offset: 0x0006E8A0
		[CustomObfuscation(rename = false)]
		internal static bool checkNeverPressed
		{
			get
			{
				return (ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ == Platform.Linux && ReInput.hnKGMRsSDYMejJVhjRFijKjlTYdc) || (ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ == Platform.OSX && (ReInput.hnKGMRsSDYMejJVhjRFijKjlTYdc || ReInput.primaryInputManager.inputSourceType == InputSource.OSX)) || (UnityTools.isAndroidPlatform && ReInput.hnKGMRsSDYMejJVhjRFijKjlTYdc) || (ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ == Platform.Webplayer && ReInput.ZHnLDJLmwVegcDQBYgqZyHGirMQTA == WebplayerPlatform.OSX) || ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ == Platform.WebGL;
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x0600134F RID: 4943 RVA: 0x0001F97D File Offset: 0x0001DB7D
		[CustomObfuscation(rename = false)]
		internal static bool isEditor
		{
			get
			{
				return ReInput.bymKPWlDHZCaqFoxmYLUaTjUJzKmA > EditorPlatform.None;
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06001350 RID: 4944 RVA: 0x0001F987 File Offset: 0x0001DB87
		[CustomObfuscation(rename = false)]
		internal static Guid defaultHardwareJoystickMapGuid
		{
			get
			{
				if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
				{
					return Guid.Empty;
				}
				return ReInput.ciZscvxlIBcdkJAsQjtjAAvfTcvP.defaultHardwareJoystickMapGuid;
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06001351 RID: 4945 RVA: 0x0001F9A0 File Offset: 0x0001DBA0
		[CustomObfuscation(rename = false)]
		internal static bool isRunningInEditMode
		{
			get
			{
				return ReInput.TvECiCuiMOdsxEuMwfMxwORrWoCD;
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06001352 RID: 4946 RVA: 0x0001F9A7 File Offset: 0x0001DBA7
		[CustomObfuscation(rename = false)]
		internal static bool isEditorPaused
		{
			get
			{
				return UnityTools.externalTools.isEditorPaused;
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06001353 RID: 4947 RVA: 0x0001F9B3 File Offset: 0x0001DBB3
		[CustomObfuscation(rename = false)]
		internal static float unityUnscaledDeltaTime
		{
			get
			{
				return ReInput.DUjuzJJSAJqJhYLEqMkjQYaCjMdp.PQifocelgrVwvavRwEYhSYTTZbMqA;
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06001354 RID: 4948 RVA: 0x0001F9BF File Offset: 0x0001DBBF
		[CustomObfuscation(rename = false)]
		internal static float unityUnscaledDeltaTimePrev
		{
			get
			{
				return ReInput.DUjuzJJSAJqJhYLEqMkjQYaCjMdp.nVCLRHdsvWjLqOQbMEISyudzqry;
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06001355 RID: 4949 RVA: 0x0001F9CB File Offset: 0x0001DBCB
		[CustomObfuscation(rename = false)]
		internal static double realTime
		{
			get
			{
				if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
				{
					return 0.0;
				}
				return ReInput.DUjuzJJSAJqJhYLEqMkjQYaCjMdp.ftMZJVjMKkFPldUSfVMuHAOFotpZA;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06001356 RID: 4950 RVA: 0x0001F9E8 File Offset: 0x0001DBE8
		[CustomObfuscation(rename = false)]
		internal static int currentUnityFrame
		{
			get
			{
				if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
				{
					return 0;
				}
				return ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.zaOnCmmSXherYfgYdwYAbKwOmoWC;
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06001357 RID: 4951 RVA: 0x0001F9FD File Offset: 0x0001DBFD
		private static bool eCUIYgEpMBPxWFdPrTlqweDeaRMcb
		{
			get
			{
				if (UnityTools.unityVersion >= UnityTools.UnityVersion.UNITY_5_1)
				{
					return ReInput.xHmKXDQbOjtIPRALXdRdOccakSsr == "Game";
				}
				return ReInput.xHmKXDQbOjtIPRALXdRdOccakSsr == "UnityEditor.GameView";
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06001358 RID: 4952 RVA: 0x0001FA27 File Offset: 0x0001DC27
		[CustomObfuscation(rename = false)]
		internal static bool isAllowedEditorWindowFocused
		{
			get
			{
				return (ReInput.HOFDMvkspYOSlLZuZxycEuVxZqKS.allowInputInEditorSceneView && UnityTools.externalTools.IsEditorSceneViewFocused()) || ReInput.xxQZdWSbnYdxmFoqDJZtecUkKCCLA || ReInput.eCUIYgEpMBPxWFdPrTlqweDeaRMcb;
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06001359 RID: 4953 RVA: 0x0007070C File Offset: 0x0006E90C
		[CustomObfuscation(rename = false)]
		internal static bool isUnityEditorFocused
		{
			get
			{
				INativePlatformHelper nativePlatformHelper = ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU as INativePlatformHelper;
				if (nativePlatformHelper != null)
				{
					return nativePlatformHelper.isApplicationFocused;
				}
				return ReInput.xxQZdWSbnYdxmFoqDJZtecUkKCCLA;
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x0600135A RID: 4954 RVA: 0x0001FA51 File Offset: 0x0001DC51
		[CustomObfuscation(rename = false)]
		internal static bool isWindowsStandaloneWebplayerOrEditorPlatform
		{
			get
			{
				return ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV && ReInput.hnKGMRsSDYMejJVhjRFijKjlTYdc && (ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ == Platform.Windows || (ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ == Platform.Webplayer && ReInput.ZHnLDJLmwVegcDQBYgqZyHGirMQTA == WebplayerPlatform.Windows) || ReInput.bymKPWlDHZCaqFoxmYLUaTjUJzKmA == EditorPlatform.Windows);
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x0600135B RID: 4955 RVA: 0x0001FA88 File Offset: 0x0001DC88
		private static bool vbeVMFFmTnsIEgBHCedWwhcjrfss
		{
			get
			{
				if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
				{
					return false;
				}
				if (!ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.ZMsrlLxMmLGpbiaOyWJARAAinyvR.value)
				{
					if (ReInput.KlTqnWNeZPNXhkcDNcXDhrHUoeBo)
					{
						return false;
					}
					if (!ReInput.isEditor && !ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.ymyHGBwxiqbynhlrpTaQJMIuiveX.value)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x00070734 File Offset: 0x0006E934
		[CustomObfuscation(rename = false)]
		internal static bool IsInputAllowed(ControllerType controllerType)
		{
			if (!ReInput.vbeVMFFmTnsIEgBHCedWwhcjrfss)
			{
				return false;
			}
			if (ReInput.bymKPWlDHZCaqFoxmYLUaTjUJzKmA != EditorPlatform.None && (controllerType == ControllerType.Keyboard || controllerType == ControllerType.Mouse))
			{
				if (ReInput.KlTqnWNeZPNXhkcDNcXDhrHUoeBo)
				{
					if (!ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.ZMsrlLxMmLGpbiaOyWJARAAinyvR.value)
					{
						return false;
					}
				}
				else
				{
					if (!ReInput.isAllowedEditorWindowFocused)
					{
						return false;
					}
					if (controllerType == ControllerType.Mouse && !ReInput.isUnityEditorFocused)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x0600135D RID: 4957 RVA: 0x0001FAC8 File Offset: 0x0001DCC8
		[CustomObfuscation(rename = false)]
		internal static bool applicationIsFocused
		{
			get
			{
				return ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV && ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.ZMsrlLxMmLGpbiaOyWJARAAinyvR.value;
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x0600135E RID: 4958 RVA: 0x0001FAE2 File Offset: 0x0001DCE2
		[CustomObfuscation(rename = false)]
		internal static bool applicationIsPaused
		{
			get
			{
				return ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV && ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.yUjRwPfQkHIhytOjGnWUiTKxERJb.value;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x0600135F RID: 4959 RVA: 0x0001FAFC File Offset: 0x0001DCFC
		[CustomObfuscation(rename = false)]
		internal static bool applicationIsFullScreen
		{
			get
			{
				return ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV && ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.JnKtyMUhaBQbZwVasfsLesieBGZq.value;
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06001360 RID: 4960 RVA: 0x0001FB16 File Offset: 0x0001DD16
		[CustomObfuscation(rename = false)]
		internal static bool applicationRunInBackground
		{
			get
			{
				return ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV && ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.ymyHGBwxiqbynhlrpTaQJMIuiveX.value;
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06001361 RID: 4961 RVA: 0x0001FB30 File Offset: 0x0001DD30
		[CustomObfuscation(rename = false)]
		internal static bool timeScaleIsPaused
		{
			get
			{
				return ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV && ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.vvwSuWpgXDgAKJuapUBLaBbGreIN.value;
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06001362 RID: 4962 RVA: 0x0001FB4A File Offset: 0x0001DD4A
		[CustomObfuscation(rename = false)]
		internal static InputManager_Base rewiredInputManager
		{
			get
			{
				return ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj;
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06001363 RID: 4963 RVA: 0x0001FB51 File Offset: 0x0001DD51
		[CustomObfuscation(rename = false)]
		internal static PlatformInputManager primaryInputManager
		{
			get
			{
				if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
				{
					ReInput.YubCxhQSQnMsatHVLOmjmCDNUtzD();
					return null;
				}
				return ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU.primaryInputManager;
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06001364 RID: 4964 RVA: 0x0001FB6B File Offset: 0x0001DD6B
		// (set) Token: 0x06001365 RID: 4965 RVA: 0x0001FB72 File Offset: 0x0001DD72
		[CustomObfuscation(rename = false)]
		internal static IControllerAssigner controllerAssigner
		{
			get
			{
				return ReInput.LPCSBwWptmyiFkqgfnnJFJSoXLzb;
			}
			set
			{
				ReInput.LPCSBwWptmyiFkqgfnnJFJSoXLzb = value;
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06001366 RID: 4966 RVA: 0x0001FB7A File Offset: 0x0001DD7A
		[CustomObfuscation(rename = false)]
		internal static RewiredVersion rewiredVersion
		{
			get
			{
				return new RewiredVersion(ReInput.programVersion);
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06001367 RID: 4967 RVA: 0x0001FB86 File Offset: 0x0001DD86
		[CustomObfuscation(rename = false)]
		internal static int timeScalePauseChangedCount
		{
			get
			{
				return ReInput.VpjxIzWKvVqfQLIblvncREWkxJAe;
			}
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x0001FB8D File Offset: 0x0001DD8D
		private static void snnuRbyANUgLxhlqfhUWswJJSDmaA()
		{
			ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ = UnityTools.platform;
			ReInput.ZHnLDJLmwVegcDQBYgqZyHGirMQTA = UnityTools.webplayerPlatform;
			ReInput.bymKPWlDHZCaqFoxmYLUaTjUJzKmA = UnityTools.editorPlatform;
		}

		// Token: 0x06001369 RID: 4969 RVA: 0x0007078C File Offset: 0x0006E98C
		internal static void ghcFXaeluEzFoqotslqiBdlfTausB(InputManager_Base A_0, Func<ConfigVars, object> A_1, ConfigVars A_2, ControllerDataFiles A_3, UserData A_4, UnityTools.htINlgmxNexIbIrQdnMVxwpDgsQg A_5, Action<Platform> A_6)
		{
			try
			{
				UnityTools.ghcFXaeluEzFoqotslqiBdlfTausB(A_5);
				ReInput._id = ReInput.hTzjReyMUOHLWdOljDhTCYoGkyyK;
				ReInput.hTzjReyMUOHLWdOljDhTCYoGkyyK++;
				ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV = true;
				ReInput.ioIqGDbFlYINdCFRveCAyUerItsP = true;
				ReInput.TvECiCuiMOdsxEuMwfMxwORrWoCD = UnityTools.isEditor && !Application.isPlaying;
				if (UnityTools.isEditor)
				{
					ReInput.CheckRewiredVersionCompatibility();
				}
				ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj = A_0;
				ReInput.HOFDMvkspYOSlLZuZxycEuVxZqKS = A_2;
				ReInput.snnuRbyANUgLxhlqfhUWswJJSDmaA();
				if (A_2.logToScreen)
				{
					Logger.logToScreen = true;
				}
				UnityTools.externalTools.EditorPausedStateChangedEvent += new Action<bool>(ReInput.raUhZeipgMCKZbNuCaWOEsZrODNMc);
				ReInput.ciZscvxlIBcdkJAsQjtjAAvfTcvP = A_3;
				ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA = A_4;
				A_4.ghcFXaeluEzFoqotslqiBdlfTausB();
				ThreadSafeUnityInput.Initialize();
				ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA = new ReInput.HBuHxUHhwbvJsXeEDDmahgZCtoJq();
				ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.ZMsrlLxMmLGpbiaOyWJARAAinyvR.Set(ReInput.xxQZdWSbnYdxmFoqDJZtecUkKCCLA);
				ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.ZMsrlLxMmLGpbiaOyWJARAAinyvR.Use();
				if (ReInput.bymKPWlDHZCaqFoxmYLUaTjUJzKmA != EditorPlatform.None)
				{
					ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.ZMsrlLxMmLGpbiaOyWJARAAinyvR.getValueDelegate = new Func<bool>(ReInput.tuieVOeOBRiPgFEsWrAKVLvLePRl.<>9.VKEvctGZQdEpqywYljLjWLHdBiHt);
					if (ReInput.TvECiCuiMOdsxEuMwfMxwORrWoCD)
					{
						ReInput.xxQZdWSbnYdxmFoqDJZtecUkKCCLA = ReInput.eCUIYgEpMBPxWFdPrTlqweDeaRMcb;
					}
					ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.ZMsrlLxMmLGpbiaOyWJARAAinyvR.Set(ReInput.isUnityEditorFocused && ReInput.isAllowedEditorWindowFocused);
				}
				ReInput.QZycanNaiEHztMpXQIlCINfSHov();
				ReInput.WyrSiZdARdwxgexAwpQJjryKuHZk = new TimerAbs(1.0);
				ReInput.DUjuzJJSAJqJhYLEqMkjQYaCjMdp = new ReInput.uejdyfYIApSFmOmfgUVMGiHPCwhCA();
				ReInput.DCElQTjElZEKxFpsyXucyfhzsMyq(A_1, A_5, A_6);
				ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal = new uIiJLReLZJIlHDRwwLzsafbVqpPw(A_4.GetActions_Copy());
				ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs = new wyLTgoXsbiQeqErVVzuSYAwFkhfE(A_2, ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU);
				ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb = new CpKwoXBKnpRrpulFVawerszWEyfEA(A_2);
				ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU.DeviceConnectedEvent += new Action<BridgedController>(ReInput.diWdCVNNuyJmjLHzTUSeGeznCpyI);
				ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU.DeviceDisconnectedEvent += new Action<ControllerDisconnectedEventArgs>(ReInput.GpNoegSzZmbhDpQuLSKfkXEMoPvL);
				ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU.UpdateControllerInfoEvent += new Action<UpdateControllerInfoEventArgs>(ReInput.SCEAUWYKUlcJctfgegkTVQZfrFSF);
				ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.nDUgCiygniesORxUbOGfGyEHkOno += new Action<ControllerStatusChangedEventArgs>(ReInput.pbSZBdsmAbhaAlnVMsZHxnVtJxnM);
				ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.nTMlLKeNbSuExznepXzAIYDBTiKP += new Action<ControllerType, int>(ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.hWlnJXgYXgABtfjYhmRTIimhuQwE);
				ThreadSafeUnityInput.PostInitialize();
				ReInput.uoyfsNaJCUvVrDChghLBhfMdnMbo();
				ThreadSafeUnityInput.PostInitialize2();
				ReInput.GETdCtlBlWbRWVkQHCCuZUFxzTYm = UnityTools.GetComponent<UserDataStore>(ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj);
				if (ReInput.GETdCtlBlWbRWVkQHCCuZUFxzTYm != null)
				{
					ReInput.GETdCtlBlWbRWVkQHCCuZUFxzTYm.Initialize();
				}
				ReInput.lAcqbgAtHGicxNXVDscQcYRnvYbP();
				ReInput.ioIqGDbFlYINdCFRveCAyUerItsP = false;
				if (ReInput.TvECiCuiMOdsxEuMwfMxwORrWoCD)
				{
					Logger.Log("Rewired is running in Edit mode.");
				}
				if (ReInput.uYmMoArVEPpdTdPtuweMRISmXhjF != null)
				{
					ReInput.uYmMoArVEPpdTdPtuweMRISmXhjF.Invoke();
				}
			}
			catch (Exception)
			{
				ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV = false;
				ReInput.ioIqGDbFlYINdCFRveCAyUerItsP = false;
				throw;
			}
		}

		// Token: 0x0600136A RID: 4970 RVA: 0x00070A20 File Offset: 0x0006EC20
		internal static void bqgTaFXWfrcSGYSyKAPGsWhkLTeS()
		{
			if (ReInput.DUjuzJJSAJqJhYLEqMkjQYaCjMdp != null)
			{
				ReInput.DUjuzJJSAJqJhYLEqMkjQYaCjMdp.woSyVCgoAClgkyxVxrzKivKLABPj();
			}
			if (ReInput.configVars.deferControllerConnectedEventsOnStart)
			{
				for (int i = 0; i < ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.DvQFvJCEeJLWmaxBypKjhwiIrqhfb; i++)
				{
					Joystick joystick = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.KzsxSebUcCAUbHhhqdXZLkaPIRsE[i];
					ReInput.IiSzgCegkZnjgAclawaAujDesYlu(new ControllerStatusChangedEventArgs(joystick.name, joystick.id, joystick.type));
				}
			}
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x0001FBAD File Offset: 0x0001DDAD
		internal static void KNPPrPMJbEteZYjpeHmrkMUDpFKC(UpdateLoopType A_0)
		{
			if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return;
			}
			ReInput.cCgyBALNDXaXEMnACEwgwklSHyuCA(A_0);
			if (A_0 <= UpdateLoopType.FixedUpdate)
			{
				ReInput.GGuhLtdIGJZyhQNEmLzkoaCBJKseA();
			}
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x00070A8C File Offset: 0x0006EC8C
		private static void cCgyBALNDXaXEMnACEwgwklSHyuCA(UpdateLoopType A_0)
		{
			if (ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA != null)
			{
				ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.mCOoPmlqmXBcfzoXPbliQNisdEYfA();
			}
			Action<UpdateLoopType> gcuEUkbGpYcnbRBPnMbxlaaFaQXH = ReInput.GcuEUkbGpYcnbRBPnMbxlaaFaQXH;
			if (gcuEUkbGpYcnbRBPnMbxlaaFaQXH != null)
			{
				try
				{
					gcuEUkbGpYcnbRBPnMbxlaaFaQXH.Invoke(A_0);
				}
				catch (Exception ex)
				{
					ReInput.HandleCallbackException("ReInput.BeforeTimeManagerUpdateEvent", ex);
				}
			}
			ReInput.DUjuzJJSAJqJhYLEqMkjQYaCjMdp.mCOoPmlqmXBcfzoXPbliQNisdEYfA(A_0);
		}

		// Token: 0x0600136D RID: 4973 RVA: 0x00070AE8 File Offset: 0x0006ECE8
		private static void GGuhLtdIGJZyhQNEmLzkoaCBJKseA()
		{
			int frameCount = Time.frameCount;
			if (ReInput.LtxstGDPKADHYHdMoJkyuquYclsJA == frameCount)
			{
				return;
			}
			ReInput.LtxstGDPKADHYHdMoJkyuquYclsJA = frameCount;
			ThreadSafeUnityInput.Update();
			Action xjpodjgvPedYMnFuRdhrWSRChtQM = ReInput.XJpodjgvPedYMnFuRdhrWSRChtQM;
			if (xjpodjgvPedYMnFuRdhrWSRChtQM != null)
			{
				try
				{
					xjpodjgvPedYMnFuRdhrWSRChtQM.Invoke();
				}
				catch (Exception ex)
				{
					ReInput.HandleCallbackException("ReInput.EarlyUpdateEvent", ex);
				}
			}
		}

		// Token: 0x0600136E RID: 4974 RVA: 0x00070B40 File Offset: 0x0006ED40
		internal static void mCOoPmlqmXBcfzoXPbliQNisdEYfA(UpdateLoopType A_0)
		{
			if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return;
			}
			if (ReInput.WoadasEKYPewGfiwoXsQerYCpmOWb != A_0)
			{
				ReInput.WoadasEKYPewGfiwoXsQerYCpmOWb = A_0;
			}
			if (ReInput.editorPlatform != EditorPlatform.None)
			{
				ReInput.xHmKXDQbOjtIPRALXdRdOccakSsr = ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.FfUUWNBuOVeZfCEazjBrqsWvvTju.value;
			}
			if (ReInput.bcMgVoapvlPGlSqDENOBYhYSLtZh)
			{
				if (ReInput.WyrSiZdARdwxgexAwpQJjryKuHZk.Update())
				{
					ReInput.bcMgVoapvlPGlSqDENOBYhYSLtZh = false;
					ReInput.WyrSiZdARdwxgexAwpQJjryKuHZk.Clear();
				}
				else
				{
					ReInput.JuRBKKHriddzkEYgHquAqSHAHnCfC.mCOoPmlqmXBcfzoXPbliQNisdEYfA(A_0);
				}
			}
			ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.rYYNFKfUleaMZIeVMWKIKjFzpzEd();
			Action<UpdateLoopType> wviofWOTjNeReIneVCcsHGZsjggBA = ReInput.WViofWOTjNeReIneVCcsHGZsjggBA;
			if (wviofWOTjNeReIneVCcsHGZsjggBA != null)
			{
				try
				{
					wviofWOTjNeReIneVCcsHGZsjggBA.Invoke(A_0);
				}
				catch (Exception ex)
				{
					ReInput.HandleCallbackException("ReInput.UpdateStartedEvent", ex);
				}
			}
			ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU.Update(A_0);
			if (ReInput.ArewLzUYZsQlUcQtBsdUODdSghQl != null)
			{
				ReInput.ArewLzUYZsQlUcQtBsdUODdSghQl.Invoke();
			}
			ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.mCOoPmlqmXBcfzoXPbliQNisdEYfA(A_0);
			Action<UpdateLoopType> ejksUHTvUvifnqlHnLpMESXkrSOP = ReInput.EjksUHTvUvifnqlHnLpMESXkrSOP;
			if (ejksUHTvUvifnqlHnLpMESXkrSOP != null)
			{
				try
				{
					ejksUHTvUvifnqlHnLpMESXkrSOP.Invoke(A_0);
				}
				catch (Exception ex2)
				{
					ReInput.HandleCallbackException("ReInput.UpdateEndedEvent", ex2);
				}
			}
		}

		// Token: 0x0600136F RID: 4975 RVA: 0x00070C3C File Offset: 0x0006EE3C
		internal static void ayMxTReQjhKZwXQLvBdqZlyVyqsX()
		{
			Action action = ReInput.aTYaFcGaQaIwpsBocHLKetXGduuqB;
			if (action != null)
			{
				try
				{
					action.Invoke();
				}
				catch (Exception ex)
				{
					ReInput.HandleCallbackException("ReInput.LateUpdateEvent", ex);
				}
			}
		}

		// Token: 0x06001370 RID: 4976 RVA: 0x0001FBC6 File Offset: 0x0001DDC6
		[CustomObfuscation(rename = false)]
		internal static void EditorUpdate()
		{
			if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV || !ReInput.TvECiCuiMOdsxEuMwfMxwORrWoCD)
			{
				return;
			}
			ReInput.KNPPrPMJbEteZYjpeHmrkMUDpFKC(UpdateLoopType.Update);
			ReInput.mCOoPmlqmXBcfzoXPbliQNisdEYfA(UpdateLoopType.Update);
			ReInput.ayMxTReQjhKZwXQLvBdqZlyVyqsX();
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x0001FBE8 File Offset: 0x0001DDE8
		internal static void WJyVRdWqvayJSHVRWGWGhPYqSetk()
		{
			if (ReInput.AHnehZqAmONCxSHuGJttZECuTEhN != null)
			{
				ReInput.AHnehZqAmONCxSHuGJttZECuTEhN.Invoke();
			}
			if (ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU != null)
			{
				ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU.OnDestroy();
			}
			ReInput.PRKJJeeuAtmihNKykvnEELWFTAqq();
			if (ReInput.CnCHYTOdLbPFWvCsiSkjHScHDBEQ != null)
			{
				ReInput.CnCHYTOdLbPFWvCsiSkjHScHDBEQ.Invoke();
				ReInput.CnCHYTOdLbPFWvCsiSkjHScHDBEQ = null;
			}
		}

		// Token: 0x06001372 RID: 4978 RVA: 0x0001FC28 File Offset: 0x0001DE28
		internal static void ekcGLRfcLYLIpPDVLuRvEZpAgUIl()
		{
			if (ReInput.EmnccGnQbBzPDePvRRNEbvCYAEEd == null)
			{
				return;
			}
			ReInput.EmnccGnQbBzPDePvRRNEbvCYAEEd.Invoke();
		}

		// Token: 0x06001373 RID: 4979 RVA: 0x0001FC3C File Offset: 0x0001DE3C
		internal static void cVVRbkQuaGngmipMTHFeSGwbhCbI(bool A_0)
		{
			ReInput.xxQZdWSbnYdxmFoqDJZtecUkKCCLA = A_0;
			if (ReInput.bymKPWlDHZCaqFoxmYLUaTjUJzKmA != EditorPlatform.None)
			{
				return;
			}
			if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return;
			}
			ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.ZMsrlLxMmLGpbiaOyWJARAAinyvR.Set(A_0);
			ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.ZMsrlLxMmLGpbiaOyWJARAAinyvR.TriggerEvent();
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x0001FC75 File Offset: 0x0001DE75
		internal static void qgmsjqKxegmMgiLeQNLepcvliNdA(bool A_0)
		{
			if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return;
			}
			ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.yUjRwPfQkHIhytOjGnWUiTKxERJb.Set(A_0);
			ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.yUjRwPfQkHIhytOjGnWUiTKxERJb.TriggerEvent();
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x00070C78 File Offset: 0x0006EE78
		internal static void mdEaVEkedVRyuUMZHJPYEFmkEhyl()
		{
			if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return;
			}
			Action action = ReInput.rfhfBbaTktYTKIglUrLIrHStDyqf;
			if (action != null)
			{
				try
				{
					action.Invoke();
				}
				catch (Exception ex)
				{
					ReInput.HandleCallbackException("ReInput.SceneLoadedEvent", ex);
				}
			}
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x0001FCA0 File Offset: 0x0001DEA0
		[CustomObfuscation(rename = false)]
		internal static HardwareJoystickMap_InputManager GetHardwareJoystickMap_InputManager(BridgedControllerHWInfo bridgedController)
		{
			return ReInput.ciZscvxlIBcdkJAsQjtjAAvfTcvP.ZiZDqXVfjSRcLbZKiJuVElXUfFOfA(bridgedController);
		}

		// Token: 0x06001377 RID: 4983 RVA: 0x0001FCAD File Offset: 0x0001DEAD
		internal static HardwareJoystickMap iqAjrZUTucGnWXWaWNFiNtDZYjig(Guid A_0)
		{
			return ReInput.ciZscvxlIBcdkJAsQjtjAAvfTcvP.GetHardwareJoystickMap(A_0);
		}

		// Token: 0x06001378 RID: 4984 RVA: 0x0001FCBA File Offset: 0x0001DEBA
		internal static HardwareJoystickTemplateMap muWCAADyPffHUIngHEVmmivkDQNbb(Guid A_0)
		{
			return ReInput.ciZscvxlIBcdkJAsQjtjAAvfTcvP.GetJoystickTemplate(A_0);
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x0001FCC7 File Offset: 0x0001DEC7
		internal static IHardwareControllerTemplateMap ZlFklowOMoxKqDAJhVsYIKdoYOAV(Guid A_0)
		{
			return ReInput.ciZscvxlIBcdkJAsQjtjAAvfTcvP.GetControllerTemplate(A_0);
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x00070CBC File Offset: 0x0006EEBC
		internal static IList<HardwareJoystickTemplateMap> GNcAdQDmGbtJiAssjpkXjfUBDzkmA(Guid A_0)
		{
			HardwareJoystickMap hardwareJoystickMap = ReInput.ciZscvxlIBcdkJAsQjtjAAvfTcvP.GetHardwareJoystickMap(A_0);
			if (hardwareJoystickMap == null)
			{
				return EmptyObjects<HardwareJoystickTemplateMap>.EmptyReadOnlyIListT;
			}
			string[] templateGuidsOrig = hardwareJoystickMap.GetTemplateGuidsOrig();
			if (templateGuidsOrig == null || templateGuidsOrig.Length == 0)
			{
				return EmptyObjects<HardwareJoystickTemplateMap>.EmptyReadOnlyIListT;
			}
			List<HardwareJoystickTemplateMap> list = null;
			int i = 0;
			while (i < templateGuidsOrig.Length)
			{
				Guid guid;
				try
				{
					guid = new Guid(templateGuidsOrig[i]);
				}
				catch
				{
					Logger.LogWarning("Controller Template GUID is invalid: " + templateGuidsOrig[i]);
					goto IL_009A;
				}
				goto IL_0057;
				IL_009A:
				i++;
				continue;
				IL_0057:
				HardwareJoystickTemplateMap hardwareJoystickTemplateMap = ReInput.muWCAADyPffHUIngHEVmmivkDQNbb(guid);
				if (hardwareJoystickTemplateMap == null)
				{
					Logger.LogWarning("Controller Template was not found for GUID " + guid.ToString());
					goto IL_009A;
				}
				if (list == null)
				{
					list = new List<HardwareJoystickTemplateMap>();
				}
				ListTools.AddIfUnique<HardwareJoystickTemplateMap>(list, hardwareJoystickTemplateMap);
				goto IL_009A;
			}
			if (list == null)
			{
				return EmptyObjects<HardwareJoystickTemplateMap>.EmptyReadOnlyIListT;
			}
			return list;
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x0001FCD4 File Offset: 0x0001DED4
		[CustomObfuscation(rename = false)]
		internal static int GetNewJoystickId()
		{
			return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.suxaWTnCaBUmWXlXayNTIALJzReR();
		}

		// Token: 0x0600137C RID: 4988 RVA: 0x00070D88 File Offset: 0x0006EF88
		[CustomObfuscation(rename = false)]
		internal static void HandleCallbackException(string source, Exception exception)
		{
			string text = "An exception occurred inside an event handler or callback.\nSource: ";
			string text2 = "\n\nThis happens if your event handler/callback code throws an exception. This means the error is in your code, not Rewired. Read the exception message and the stack trace carefully to find the source of the exception being thrown by your code.\n\nThis can also happen if you forget to unsubscribe to an event in a MonoBehaviour class and that object gets destroyed. Make sure you unsubscribe to events in OnDisable or OnDestroy. Rewired will attempt to continue running.\n\nException:\n";
			Exception ex = ((exception.InnerException != null) ? exception.InnerException : exception);
			string text3 = text + source + text2 + ((ex != null) ? ex.ToString() : null);
			Logger.LogException((exception.InnerException != null) ? exception.InnerException : exception, text3, true);
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x0001FCE0 File Offset: 0x0001DEE0
		[CustomObfuscation(rename = false)]
		internal static void HandleExternException(string source, Exception exception)
		{
			Logger.LogException((exception.InnerException != null) ? exception.InnerException : exception, string.Empty, true);
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x00070DDC File Offset: 0x0006EFDC
		[CustomObfuscation(rename = false)]
		internal static void HandleExternalInterfaceException(string source, Exception exception)
		{
			string text = "An exception occurred inside an external function call.\nSource: ";
			string text2 = "\n\nThis happens if the external function throws an exception. This could indicate the error is in your code if Rewired is calling a function in an interface implementation you created. Read the exception message and the stack trace carefully to find the source of the exception being thrown.\n\nThis can also happen if you forget to unsubscribe to an event in a MonoBehaviour class and that object gets destroyed.\n\nException:\n";
			Exception ex = ((exception.InnerException != null) ? exception.InnerException : exception);
			string text3 = text + source + text2 + ((ex != null) ? ex.ToString() : null);
			Logger.LogException((exception.InnerException != null) ? exception.InnerException : exception, text3, true);
		}

		// Token: 0x0600137F RID: 4991 RVA: 0x0001FCFE File Offset: 0x0001DEFE
		internal static void bojuACFfHLPojcgigTDWDyxqkWem()
		{
			if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return;
			}
			ReInput.lAcqbgAtHGicxNXVDscQcYRnvYbP();
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x0001FD0D File Offset: 0x0001DF0D
		[CustomObfuscation(rename = false)]
		internal static void CheckRewiredVersionCompatibility()
		{
			if (UnityTools.unityVersionObj != null && 2021 != UnityTools.unityVersionObj.major)
			{
				ReInput.obQfrIaVAqGDxMOcORpaAwxunbee();
			}
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x0001FD32 File Offset: 0x0001DF32
		internal static float SbrrdZoHbqIKobHIUkTRRRiYdkAj()
		{
			return ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.dnBfpGttlbNhfYdhmhwiATXbAioJA.value;
		}

		// Token: 0x06001382 RID: 4994 RVA: 0x0001FD43 File Offset: 0x0001DF43
		[CustomObfuscation(rename = false)]
		internal static bool CheckInitialized()
		{
			if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				Logger.LogError("Rewired is not initialized. You must have an active and enabled Rewired Input Manager in the scene before calling any part of the Rewired API.");
				return false;
			}
			return true;
		}

		// Token: 0x06001383 RID: 4995 RVA: 0x0001FD59 File Offset: 0x0001DF59
		[CustomObfuscation(rename = false)]
		internal static bool CheckInitialized(int reInputId)
		{
			if (!ReInput.CheckInitialized())
			{
				return false;
			}
			if (ReInput._id != reInputId)
			{
				Logger.LogError("You are attemping to access an object that was created by a previous session or different instance of Rewired and is no longer valid. When Rewired is reset or the Rewired Input Manager is disabled or destroyed, all old object references become invalid and can no longer be used. If you deinitialize Rewired, you cannot use locally stored Rewired objects obtained prior to deinitialization and you must get new objects from the Rewired API.");
				return false;
			}
			return true;
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x0001FD79 File Offset: 0x0001DF79
		private static void uoyfsNaJCUvVrDChghLBhfMdnMbo()
		{
			ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.ghcFXaeluEzFoqotslqiBdlfTausB();
			ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.ghcFXaeluEzFoqotslqiBdlfTausB(ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU.GetInputDataUpdateDelegate(), ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetInputBehaviors_Copy());
			ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU.Initialize();
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x00070E30 File Offset: 0x0006F030
		private static void PRKJJeeuAtmihNKykvnEELWFTAqq()
		{
			if (ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj != null)
			{
				List<IExternalInputManager> componentsInSelfAndChildren = UnityTools.GetComponentsInSelfAndChildren<IExternalInputManager>(ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj);
				for (int i = 0; i < componentsInSelfAndChildren.Count; i++)
				{
					componentsInSelfAndChildren[i].Deinitialize();
				}
			}
			ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj = null;
			ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU = null;
			ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal = null;
			if (ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs != null)
			{
				ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.Dispose();
			}
			ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs = null;
			ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb = null;
			ReInput.ciZscvxlIBcdkJAsQjtjAAvfTcvP = null;
			ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA = null;
			ReInput.LPCSBwWptmyiFkqgfnnJFJSoXLzb = null;
			ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV = false;
			ReInput.HOFDMvkspYOSlLZuZxycEuVxZqKS = null;
			ReInput.WoadasEKYPewGfiwoXsQerYCpmOWb = UpdateLoopType.Update;
			ReInput.hnKGMRsSDYMejJVhjRFijKjlTYdc = false;
			ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ = Platform.Windows;
			ReInput.ZHnLDJLmwVegcDQBYgqZyHGirMQTA = WebplayerPlatform.None;
			ReInput.bymKPWlDHZCaqFoxmYLUaTjUJzKmA = EditorPlatform.None;
			ReInput.bcMgVoapvlPGlSqDENOBYhYSLtZh = false;
			ReInput.WyrSiZdARdwxgexAwpQJjryKuHZk = null;
			ReInput.DUjuzJJSAJqJhYLEqMkjQYaCjMdp = null;
			ReInput.xHmKXDQbOjtIPRALXdRdOccakSsr = null;
			ReInput.KlTqnWNeZPNXhkcDNcXDhrHUoeBo = false;
			ReInput.TvECiCuiMOdsxEuMwfMxwORrWoCD = false;
			ReInput.xxQZdWSbnYdxmFoqDJZtecUkKCCLA = true;
			ReInput.LtxstGDPKADHYHdMoJkyuquYclsJA = -1;
			ReInput._id = -1;
			ReInput.VpjxIzWKvVqfQLIblvncREWkxJAe = 0;
			ReInput.fTmPrNUJiXQRBsVEfKRnauweReiq.Clear();
			ReInput.QIceizHWacJprjSlkMbggJIDFBSpB.Clear();
			ReInput.MLbZcThPWoaBEQEzfqIVEVRoPdMp.Clear();
			ReInput.ArewLzUYZsQlUcQtBsdUODdSghQl.Clear();
			ReInput.EmnccGnQbBzPDePvRRNEbvCYAEEd.Clear();
			ReInput._ApplicationFocusChangedEvent = null;
			ReInput._ApplicationPauseChangedEvent = null;
			ReInput.ddVHMpRGbJluefHvAiQjjBNPwEqt = null;
			ReInput.QMvnWpzoxGmEeJEFxkiNNqIjLFnF = null;
			ReInput.RElMjrosREMNWOECdKECiYSKKyXv = null;
			ReInput.HvhoWpBXfweQZllaVAmudTKzEyrg = null;
			ReInput.XJpodjgvPedYMnFuRdhrWSRChtQM = null;
			ReInput.WViofWOTjNeReIneVCcsHGZsjggBA = null;
			ReInput.EjksUHTvUvifnqlHnLpMESXkrSOP = null;
			ReInput.aTYaFcGaQaIwpsBocHLKetXGduuqB = null;
			ReInput.AHnehZqAmONCxSHuGJttZECuTEhN = null;
			ReInput.rfhfBbaTktYTKIglUrLIrHStDyqf = null;
			ReInput.MWRYLekXhuHXykPoKpsOGxQtnfJu = null;
			ReInput.XORcuSBrZgIWZfvUDrPjajtkgwwBA();
			ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA = null;
			ThreadSafeUnityInput.Deinitialize();
			if (UnityTools.externalTools != null)
			{
				UnityTools.externalTools.EditorPausedStateChangedEvent -= new Action<bool>(ReInput.raUhZeipgMCKZbNuCaWOEsZrODNMc);
			}
		}

		// Token: 0x06001386 RID: 4998 RVA: 0x00070FC8 File Offset: 0x0006F1C8
		private static void LvHHyXRDtKtHHbzSBmXMxPMzFequ(string A_0 = null)
		{
			string text;
			if (A_0 != null)
			{
				text = A_0;
			}
			else
			{
				text = "This function";
			}
			Logger.LogError(text + " can only be called in Play mode!");
		}

		// Token: 0x06001387 RID: 4999 RVA: 0x0001FDAD File Offset: 0x0001DFAD
		private static void uhBqcwJHKEAQAjgdwHKCwdpSArPo()
		{
			if (!ReInput.bcMgVoapvlPGlSqDENOBYhYSLtZh)
			{
				ReInput.bcMgVoapvlPGlSqDENOBYhYSLtZh = true;
				ReInput.JuRBKKHriddzkEYgHquAqSHAHnCfC.XAirnyQMgVEOfKycQSuOAyFtPbzG();
				ReInput.JuRBKKHriddzkEYgHquAqSHAHnCfC.jGPPuKwWsmvXTfOyXJHYTNxcvylj();
			}
			ReInput.WyrSiZdARdwxgexAwpQJjryKuHZk.Start();
		}

		// Token: 0x06001388 RID: 5000 RVA: 0x0001FDDA File Offset: 0x0001DFDA
		private static void YubCxhQSQnMsatHVLOmjmCDNUtzD()
		{
			Logger.LogError("Rewired is not initialized. Do you have a Rewired Input Manager in the scene and enabled?");
		}

		// Token: 0x06001389 RID: 5001 RVA: 0x00070FF4 File Offset: 0x0006F1F4
		private static void diWdCVNNuyJmjLHzTUSeGeznCpyI(BridgedController A_0)
		{
			if (A_0.sourceJoystick == null)
			{
				return;
			}
			ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.stSsemqmUqyoPwovgrqdxaBZFCFD(A_0);
			Joystick joystick = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.xaNbLHhPrIgbDbzHqhmcmSEDTQnN(A_0.sourceJoystick.rewiredId, false);
			if (joystick == null)
			{
				return;
			}
			ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.kVqTqrVboWFNoBZqpCAGRzZLtATLA(joystick);
			if (ReInput.configVars.deferControllerConnectedEventsOnStart && ReInput.ioIqGDbFlYINdCFRveCAyUerItsP)
			{
				return;
			}
			ReInput.IiSzgCegkZnjgAclawaAujDesYlu(new ControllerStatusChangedEventArgs(joystick.name, joystick.id, joystick.type));
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x0007106C File Offset: 0x0006F26C
		private static void GpNoegSzZmbhDpQuLSKfkXEMoPvL(ControllerDisconnectedEventArgs A_0)
		{
			if (A_0 == null)
			{
				return;
			}
			Joystick joystick = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.xaNbLHhPrIgbDbzHqhmcmSEDTQnN(A_0.rewiredId, false);
			if (joystick == null)
			{
				return;
			}
			ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.AFpgcrEYBIEAzxJKOKGSvJqgLNniA(A_0.rewiredId);
			ReInput.qpwuARKFiCkOmozPGOLfmMiEdHnb(new ControllerStatusChangedEventArgs(joystick.name, joystick.id, joystick.type));
		}

		// Token: 0x0600138B RID: 5003 RVA: 0x0001FDE6 File Offset: 0x0001DFE6
		private static void IiSzgCegkZnjgAclawaAujDesYlu(ControllerStatusChangedEventArgs A_0)
		{
			if (ReInput.fTmPrNUJiXQRBsVEfKRnauweReiq != null)
			{
				ReInput.fTmPrNUJiXQRBsVEfKRnauweReiq.Invoke(A_0);
			}
		}

		// Token: 0x0600138C RID: 5004 RVA: 0x0001FDFA File Offset: 0x0001DFFA
		private static void pbSZBdsmAbhaAlnVMsZHxnVtJxnM(ControllerStatusChangedEventArgs A_0)
		{
			if (ReInput.QIceizHWacJprjSlkMbggJIDFBSpB != null)
			{
				ReInput.QIceizHWacJprjSlkMbggJIDFBSpB.Invoke(A_0);
			}
		}

		// Token: 0x0600138D RID: 5005 RVA: 0x0001FE0E File Offset: 0x0001E00E
		private static void qpwuARKFiCkOmozPGOLfmMiEdHnb(ControllerStatusChangedEventArgs A_0)
		{
			if (ReInput.MLbZcThPWoaBEQEzfqIVEVRoPdMp != null)
			{
				ReInput.MLbZcThPWoaBEQEzfqIVEVRoPdMp.Invoke(A_0);
			}
		}

		// Token: 0x0600138E RID: 5006 RVA: 0x0001FE22 File Offset: 0x0001E022
		private static void SCEAUWYKUlcJctfgegkTVQZfrFSF(UpdateControllerInfoEventArgs A_0)
		{
			ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.eRJLtFznPCcZihIAvNytutRMYYQSA(A_0);
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x000710C0 File Offset: 0x0006F2C0
		private static void yuxFwDYZDuwBWZsetVEiiRAABbtN(bool A_0)
		{
			if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return;
			}
			Action<bool> applicationFocusChangedEvent = ReInput._ApplicationFocusChangedEvent;
			if (applicationFocusChangedEvent != null)
			{
				try
				{
					applicationFocusChangedEvent.Invoke(A_0);
				}
				catch (Exception ex)
				{
					ReInput.HandleCallbackException("ReInput.ApplicationFocusChangedEvent", ex);
				}
			}
		}

		// Token: 0x06001390 RID: 5008 RVA: 0x00071108 File Offset: 0x0006F308
		private static void DwRfTfrgisjPrCEWLJkSJECVfKbfA(bool A_0)
		{
			if (!ReInput.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return;
			}
			Action<bool> applicationPauseChangedEvent = ReInput._ApplicationPauseChangedEvent;
			if (applicationPauseChangedEvent != null)
			{
				try
				{
					applicationPauseChangedEvent.Invoke(A_0);
				}
				catch (Exception ex)
				{
					ReInput.HandleCallbackException("ReInput.ApplicationPauseChangedEvent", ex);
				}
			}
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x00071150 File Offset: 0x0006F350
		private static void bXZcAfWzbeQjosvFhpcGNUNfjqzb(bool A_0)
		{
			Action<bool> action = ReInput.ddVHMpRGbJluefHvAiQjjBNPwEqt;
			if (action != null)
			{
				try
				{
					action.Invoke(A_0);
				}
				catch (Exception ex)
				{
					ReInput.HandleCallbackException("ReInput.ApplicationIsFullScreenChangedEvent", ex);
				}
			}
		}

		// Token: 0x06001392 RID: 5010 RVA: 0x00071190 File Offset: 0x0006F390
		private static void fNpGgDrRUQHbFMBXHNUBQjCkRsvn(int A_0)
		{
			if (ReInput.RElMjrosREMNWOECdKECiYSKKyXv != null)
			{
				try
				{
					ReInput.RElMjrosREMNWOECdKECiYSKKyXv.Invoke((FullScreenMode)A_0);
				}
				catch (Exception ex)
				{
					ReInput.HandleCallbackException("ReInput.ApplicationFullScreenModeChangedEvent", ex);
				}
			}
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x000711D0 File Offset: 0x0006F3D0
		private static void jMYshmrDGWtSAWfnUJBdbrvoyUDj(bool A_0)
		{
			Action<bool> qmvnWpzoxGmEeJEFxkiNNqIjLFnF = ReInput.QMvnWpzoxGmEeJEFxkiNNqIjLFnF;
			if (qmvnWpzoxGmEeJEFxkiNNqIjLFnF != null)
			{
				try
				{
					qmvnWpzoxGmEeJEFxkiNNqIjLFnF.Invoke(A_0);
				}
				catch (Exception ex)
				{
					ReInput.HandleCallbackException("ReInput.ApplicationRunInBackgroundChangedEvent", ex);
				}
			}
		}

		// Token: 0x06001394 RID: 5012 RVA: 0x00071210 File Offset: 0x0006F410
		private static void FjNFJphsrCRKyGvUBHPxcfQGgpamB(bool A_0)
		{
			ReInput.VpjxIzWKvVqfQLIblvncREWkxJAe++;
			Action<bool> hvhoWpBXfweQZllaVAmudTKzEyrg = ReInput.HvhoWpBXfweQZllaVAmudTKzEyrg;
			if (hvhoWpBXfweQZllaVAmudTKzEyrg != null)
			{
				try
				{
					hvhoWpBXfweQZllaVAmudTKzEyrg.Invoke(A_0);
				}
				catch (Exception ex)
				{
					ReInput.HandleCallbackException("ReInput.TimeScalePauseChangedEvent", ex);
				}
			}
		}

		// Token: 0x06001395 RID: 5013 RVA: 0x0007125C File Offset: 0x0006F45C
		private static void QZycanNaiEHztMpXQIlCINfSHov()
		{
			if (ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA == null)
			{
				return;
			}
			ReInput.XORcuSBrZgIWZfvUDrPjajtkgwwBA();
			ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.ZMsrlLxMmLGpbiaOyWJARAAinyvR.ChangedEvent += new Action<bool>(ReInput.yuxFwDYZDuwBWZsetVEiiRAABbtN);
			ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.yUjRwPfQkHIhytOjGnWUiTKxERJb.ChangedEvent += new Action<bool>(ReInput.DwRfTfrgisjPrCEWLJkSJECVfKbfA);
			ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.JnKtyMUhaBQbZwVasfsLesieBGZq.ChangedEvent += new Action<bool>(ReInput.bXZcAfWzbeQjosvFhpcGNUNfjqzb);
			ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.ymyHGBwxiqbynhlrpTaQJMIuiveX.ChangedEvent += new Action<bool>(ReInput.jMYshmrDGWtSAWfnUJBdbrvoyUDj);
			ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.yMSwrFLNXShelLYKzMiHzhkkpVgS.ChangedEvent += new Action<int>(ReInput.fNpGgDrRUQHbFMBXHNUBQjCkRsvn);
			ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.vvwSuWpgXDgAKJuapUBLaBbGreIN.ChangedEvent += new Action<bool>(ReInput.FjNFJphsrCRKyGvUBHPxcfQGgpamB);
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x00071318 File Offset: 0x0006F518
		private static void XORcuSBrZgIWZfvUDrPjajtkgwwBA()
		{
			if (ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA == null)
			{
				return;
			}
			ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.ZMsrlLxMmLGpbiaOyWJARAAinyvR.ChangedEvent -= new Action<bool>(ReInput.yuxFwDYZDuwBWZsetVEiiRAABbtN);
			ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.yUjRwPfQkHIhytOjGnWUiTKxERJb.ChangedEvent -= new Action<bool>(ReInput.DwRfTfrgisjPrCEWLJkSJECVfKbfA);
			ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.JnKtyMUhaBQbZwVasfsLesieBGZq.ChangedEvent -= new Action<bool>(ReInput.bXZcAfWzbeQjosvFhpcGNUNfjqzb);
			ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.ymyHGBwxiqbynhlrpTaQJMIuiveX.ChangedEvent -= new Action<bool>(ReInput.jMYshmrDGWtSAWfnUJBdbrvoyUDj);
			ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.yMSwrFLNXShelLYKzMiHzhkkpVgS.ChangedEvent -= new Action<int>(ReInput.fNpGgDrRUQHbFMBXHNUBQjCkRsvn);
			ReInput.HRJXWkQbDVcrPJvbZmaDINKQXhsgA.vvwSuWpgXDgAKJuapUBLaBbGreIN.ChangedEvent -= new Action<bool>(ReInput.FjNFJphsrCRKyGvUBHPxcfQGgpamB);
		}

		// Token: 0x06001397 RID: 5015 RVA: 0x000713D0 File Offset: 0x0006F5D0
		private static void raUhZeipgMCKZbNuCaWOEsZrODNMc(bool A_0)
		{
			Action<bool> mwrylekXhuHXykPoKpsOGxQtnfJu = ReInput.MWRYLekXhuHXykPoKpsOGxQtnfJu;
			if (mwrylekXhuHXykPoKpsOGxQtnfJu != null)
			{
				try
				{
					mwrylekXhuHXykPoKpsOGxQtnfJu.Invoke(A_0);
				}
				catch (Exception ex)
				{
					ReInput.HandleCallbackException("ReInput.EditorPauseChangedEvent", ex);
				}
			}
		}

		// Token: 0x06001398 RID: 5016 RVA: 0x00071410 File Offset: 0x0006F610
		private static void DCElQTjElZEKxFpsyXucyfhzsMyq(Func<ConfigVars, object> A_0, UnityTools.htINlgmxNexIbIrQdnMVxwpDgsQg A_1, Action<Platform> A_2)
		{
			bool flag = false;
			if (A_1.gLCbelnNhuVMkXZJvErdSOyvWBau != A_1.pgArUkfpiKvDNpWNgNzaYWaARuiU)
			{
				UnityTools.htINlgmxNexIbIrQdnMVxwpDgsQg htINlgmxNexIbIrQdnMVxwpDgsQg = A_1;
				htINlgmxNexIbIrQdnMVxwpDgsQg.gLCbelnNhuVMkXZJvErdSOyvWBau = A_1.pgArUkfpiKvDNpWNgNzaYWaARuiU;
				UnityTools.ghcFXaeluEzFoqotslqiBdlfTausB(htINlgmxNexIbIrQdnMVxwpDgsQg);
				A_2.Invoke(htINlgmxNexIbIrQdnMVxwpDgsQg.pgArUkfpiKvDNpWNgNzaYWaARuiU);
				ReInput.snnuRbyANUgLxhlqfhUWswJJSDmaA();
				flag = true;
			}
			if (!ReInput.configVars.DoesPlatformUseFallback(A_1.pgArUkfpiKvDNpWNgNzaYWaARuiU, A_1.xksLLwzcAUSqSLQwLsMoNxFoPDRS, ReInput.isEditor) && !ReInput.configVars.DoesPlatformUseFallback(A_1.gLCbelnNhuVMkXZJvErdSOyvWBau, A_1.xksLLwzcAUSqSLQwLsMoNxFoPDRS, ReInput.isEditor))
			{
				List<IExternalInputManager> componentsInSelfAndChildren = UnityTools.GetComponentsInSelfAndChildren<IExternalInputManager>(ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj);
				for (int i = 0; i < componentsInSelfAndChildren.Count; i++)
				{
					PlatformInputManager platformInputManager = componentsInSelfAndChildren[i].Initialize(A_1.pgArUkfpiKvDNpWNgNzaYWaARuiU, ReInput.HOFDMvkspYOSlLZuZxycEuVxZqKS) as PlatformInputManager;
					if (platformInputManager != null)
					{
						ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU = platformInputManager;
						return;
					}
				}
			}
			if (flag)
			{
				UnityTools.ghcFXaeluEzFoqotslqiBdlfTausB(A_1);
				A_2.Invoke(A_1.pgArUkfpiKvDNpWNgNzaYWaARuiU);
				ReInput.snnuRbyANUgLxhlqfhUWswJJSDmaA();
			}
			if (ReInput.configVars.DoesPlatformUseFallback(ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ, ReInput.ZHnLDJLmwVegcDQBYgqZyHGirMQTA, ReInput.isEditor))
			{
				ReInput.hnKGMRsSDYMejJVhjRFijKjlTYdc = true;
				ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU = new YxBulKbqXQJRJgbBZSGWbWnnYrTC(ReInput.HOFDMvkspYOSlLZuZxycEuVxZqKS.updateLoop);
			}
			else
			{
				if (ReInput.configVars.DoesPlatformUseSDL2(ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ, ReInput.ZHnLDJLmwVegcDQBYgqZyHGirMQTA, ReInput.isEditor))
				{
					try
					{
						ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU = new lDwGIfkASjrbBwtjZMMAtUPuNQdgA(ReInput.HOFDMvkspYOSlLZuZxycEuVxZqKS, new Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager>(ReInput.GetHardwareJoystickMap_InputManager), new Func<int>(ReInput.GetNewJoystickId), true, false, false);
						if (ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU == null)
						{
							throw new Exception();
						}
						goto IL_0445;
					}
					catch
					{
						Logger.LogError("SDL2 could not be initialized! Make sure you have the SDL2 library installed. Please see the documentation for more information. Rewired will fall back to Unity input. Certain features may not be available.");
						ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU = null;
						goto IL_0445;
					}
				}
				if (ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ == Platform.Windows || ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ == Platform.WindowsAppStore || ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ == Platform.WindowsUWP || ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ == Platform.OSX || ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ == Platform.Linux)
				{
					ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU = A_0.Invoke(ReInput.HOFDMvkspYOSlLZuZxycEuVxZqKS) as PlatformInputManager;
				}
				else
				{
					if (ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ == Platform.WebGL && !ReInput.isEditor)
					{
						try
						{
							ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU = A_0.Invoke(ReInput.HOFDMvkspYOSlLZuZxycEuVxZqKS) as PlatformInputManager;
							if (ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU == null)
							{
								throw new Exception();
							}
							goto IL_0445;
						}
						catch
						{
							Logger.LogError("WebGL platform could not be initialized! Is the Rewired WebGL library installed? See the documentation for more information.");
							ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU = null;
							goto IL_0445;
						}
					}
					if (ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ == Platform.XboxOne && !ReInput.isEditor)
					{
						try
						{
							ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU = new CustomInputManager(new XboxOneInputSource(), ReInput.HOFDMvkspYOSlLZuZxycEuVxZqKS.updateLoop, new Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager>(ReInput.GetHardwareJoystickMap_InputManager), new Func<int>(ReInput.GetNewJoystickId));
							if (ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU == null)
							{
								throw new Exception();
							}
							goto IL_0445;
						}
						catch
						{
							Logger.LogError("Xbox One platform could not be initialized! Is the Rewired Xbox One library installed? See the documentation for more information.");
							ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU = null;
							goto IL_0445;
						}
					}
					if (ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ == Platform.PS4 && !ReInput.isEditor)
					{
						try
						{
							ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU = A_0.Invoke(ReInput.HOFDMvkspYOSlLZuZxycEuVxZqKS) as PlatformInputManager;
							if (ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU == null)
							{
								throw new Exception("Input Manager was null.");
							}
							goto IL_0445;
						}
						catch (Exception ex)
						{
							Logger.LogError("PS4 platform could not be initialized! Is the Rewired PS4 plugin installed? See the documentation for more information.");
							Logger.LogError(ex);
							ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU = null;
							goto IL_0445;
						}
					}
					if (ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ == Platform.PS5 && !ReInput.isEditor)
					{
						try
						{
							ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU = A_0.Invoke(ReInput.HOFDMvkspYOSlLZuZxycEuVxZqKS) as PlatformInputManager;
							if (ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU == null)
							{
								throw new Exception("Input Manager was null.");
							}
							goto IL_0445;
						}
						catch (Exception ex2)
						{
							Logger.LogError("PS5 platform could not be initialized! Is the Rewired PS5 plugin installed? See the documentation for more information.");
							Logger.LogError(ex2);
							ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU = null;
							goto IL_0445;
						}
					}
					if (ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ == Platform.Stadia && !ReInput.isEditor)
					{
						try
						{
							ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU = A_0.Invoke(ReInput.HOFDMvkspYOSlLZuZxycEuVxZqKS) as PlatformInputManager;
							if (ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU == null)
							{
								throw new Exception("Input Manager was null.");
							}
							goto IL_0445;
						}
						catch (Exception ex3)
						{
							Logger.LogError("Stadia platform could not be initialized! Is the Rewired Stadia library installed? See the documentation for more information.");
							Logger.LogError(ex3);
							ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU = null;
							goto IL_0445;
						}
					}
					if ((ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ == Platform.GameCoreXboxOne || ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ == Platform.GameCoreScarlett) && !ReInput.isEditor)
					{
						try
						{
							ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU = A_0.Invoke(ReInput.HOFDMvkspYOSlLZuZxycEuVxZqKS) as PlatformInputManager;
							if (ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU == null)
							{
								throw new Exception("Input Manager was null.");
							}
							goto IL_0445;
						}
						catch (Exception ex4)
						{
							string text = ((ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ == Platform.GameCoreXboxOne) ? "Xbox One" : "Xbox Series X");
							Logger.LogError(text + " platform could not be initialized! Is the Rewired " + text + " library installed? See the documentation for more information.");
							Logger.LogError(ex4);
							ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU = null;
							goto IL_0445;
						}
					}
					if (ReInput.vRZkLtNlRAfPITIoxfCMeLCJNDeJ == Platform.Ouya && !ReInput.isEditor)
					{
						Logger.LogError("Ouya is no longer supported.");
						ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU = null;
					}
					else if (UnityTools.isAndroidPlatform && !ReInput.isEditor)
					{
						try
						{
							UnityTools.XOGOWpiGvHlxsjmDsbfEDIesctQS = A_0.Invoke(ReInput.HOFDMvkspYOSlLZuZxycEuVxZqKS) as IAndroidFallbackPlatformHelper;
						}
						catch (Exception ex5)
						{
							Logger.LogError(ex5);
						}
					}
				}
			}
			IL_0445:
			if (ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU == null)
			{
				ReInput.hnKGMRsSDYMejJVhjRFijKjlTYdc = true;
				ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU = new YxBulKbqXQJRJgbBZSGWbWnnYrTC(ReInput.HOFDMvkspYOSlLZuZxycEuVxZqKS.updateLoop);
			}
		}

		// Token: 0x06001399 RID: 5017 RVA: 0x0001FE2F File Offset: 0x0001E02F
		private static void lAcqbgAtHGicxNXVDscQcYRnvYbP()
		{
			if (ReInput.KlTqnWNeZPNXhkcDNcXDhrHUoeBo != ReInput.HOFDMvkspYOSlLZuZxycEuVxZqKS.GetPlatformVar_ignoreInputWhenAppNotInFocus())
			{
				ReInput.KlTqnWNeZPNXhkcDNcXDhrHUoeBo = !ReInput.KlTqnWNeZPNXhkcDNcXDhrHUoeBo;
			}
		}

		// Token: 0x0600139A RID: 5018 RVA: 0x000718E8 File Offset: 0x0006FAE8
		private static void obQfrIaVAqGDxMOcORpaAwxunbee()
		{
			if (UnityTools.unityVersionObj == null)
			{
				return;
			}
			Logger.LogWarning(string.Concat(new string[]
			{
				"The version of Rewired installed (",
				ReInput.programVersion,
				") was not designed for Unity ",
				UnityTools.unityVersionObj.major.ToString(),
				". Please install Rewired for Unity ",
				UnityTools.unityVersionObj.major.ToString(),
				".\n\nThis warning does not mean that Rewired will not function, but it may not function optimally.\n\nSome different major versions of Unity download Asset Store assets to the same folder location on disk, so if you download an asset in one version of the Unity editor, then open another version of the Unity editor and install the asset without re-downloading it, the wrong asset version will be installed. To fix this, manually re-download Rewired in the Unity Asset Store panel in this version of the Unity Editor, then install it.\n\nIf you are using a beta version of a new major version of Unity, you will have to wait until the release of the final version before a compatible version of Rewired can be uploaded to the Asset Store. When the new version is ready, it will be available through the Unity Asset Store for download as usual."
			}));
		}

		// Token: 0x04000B39 RID: 2873
		[CustomObfuscation(rename = false)]
		internal const int programVersion1 = 1;

		// Token: 0x04000B3A RID: 2874
		[CustomObfuscation(rename = false)]
		internal const int programVersion2 = 1;

		// Token: 0x04000B3B RID: 2875
		[CustomObfuscation(rename = false)]
		internal const int programVersion3 = 48;

		// Token: 0x04000B3C RID: 2876
		[CustomObfuscation(rename = false)]
		internal const int programVersion4 = 0;

		// Token: 0x04000B3D RID: 2877
		[CustomObfuscation(rename = false)]
		internal const int dataVersion = 1;

		// Token: 0x04000B3E RID: 2878
		[CustomObfuscation(rename = false)]
		internal const bool isTrial = false;

		// Token: 0x04000B3F RID: 2879
		[CustomObfuscation(rename = false)]
		internal const string majorBranch = "U2021";

		// Token: 0x04000B40 RID: 2880
		private static InputManager_Base MHHQIPXQWcQCLZesVGAujiLshRnj;

		// Token: 0x04000B41 RID: 2881
		private static PlatformInputManager TFHMhtNawAIvAjtNWCBDnlGTNArU;

		// Token: 0x04000B42 RID: 2882
		internal static uIiJLReLZJIlHDRwwLzsafbVqpPw ZoOYVYXyKWEXDsGoVwPqOHfygLal;

		// Token: 0x04000B43 RID: 2883
		internal static wyLTgoXsbiQeqErVVzuSYAwFkhfE KWUkZSLdLxJssmxBRStRwSxbtzOs;

		// Token: 0x04000B44 RID: 2884
		internal static CpKwoXBKnpRrpulFVawerszWEyfEA qBkPIrBdKABUjFQZiZiirjqogVQgb;

		// Token: 0x04000B45 RID: 2885
		private static ControllerDataFiles ciZscvxlIBcdkJAsQjtjAAvfTcvP;

		// Token: 0x04000B46 RID: 2886
		private static UserData jtSTjxxkbYiUkfvGLGsTqqDACNKDA;

		// Token: 0x04000B47 RID: 2887
		private static bool zMDlmoGYFknBVRzXOncrlyHKBXzV;

		// Token: 0x04000B48 RID: 2888
		private static ConfigVars HOFDMvkspYOSlLZuZxycEuVxZqKS;

		// Token: 0x04000B49 RID: 2889
		private static UpdateLoopType WoadasEKYPewGfiwoXsQerYCpmOWb;

		// Token: 0x04000B4A RID: 2890
		private static bool hnKGMRsSDYMejJVhjRFijKjlTYdc;

		// Token: 0x04000B4B RID: 2891
		private static Platform vRZkLtNlRAfPITIoxfCMeLCJNDeJ;

		// Token: 0x04000B4C RID: 2892
		private static WebplayerPlatform ZHnLDJLmwVegcDQBYgqZyHGirMQTA;

		// Token: 0x04000B4D RID: 2893
		private static EditorPlatform bymKPWlDHZCaqFoxmYLUaTjUJzKmA;

		// Token: 0x04000B4E RID: 2894
		private static bool bcMgVoapvlPGlSqDENOBYhYSLtZh;

		// Token: 0x04000B4F RID: 2895
		private static TimerAbs WyrSiZdARdwxgexAwpQJjryKuHZk;

		// Token: 0x04000B50 RID: 2896
		private static ReInput.uejdyfYIApSFmOmfgUVMGiHPCwhCA DUjuzJJSAJqJhYLEqMkjQYaCjMdp;

		// Token: 0x04000B51 RID: 2897
		private static string xHmKXDQbOjtIPRALXdRdOccakSsr;

		// Token: 0x04000B52 RID: 2898
		private static bool ioIqGDbFlYINdCFRveCAyUerItsP;

		// Token: 0x04000B53 RID: 2899
		private static bool TvECiCuiMOdsxEuMwfMxwORrWoCD;

		// Token: 0x04000B54 RID: 2900
		private static bool xxQZdWSbnYdxmFoqDJZtecUkKCCLA = true;

		// Token: 0x04000B55 RID: 2901
		private static int LtxstGDPKADHYHdMoJkyuquYclsJA = -1;

		// Token: 0x04000B56 RID: 2902
		[CustomObfuscation(rename = false)]
		internal static int _id = -1;

		// Token: 0x04000B57 RID: 2903
		private static int hTzjReyMUOHLWdOljDhTCYoGkyyK = 0;

		// Token: 0x04000B58 RID: 2904
		private static int VpjxIzWKvVqfQLIblvncREWkxJAe;

		// Token: 0x04000B59 RID: 2905
		private static bool KlTqnWNeZPNXhkcDNcXDhrHUoeBo;

		// Token: 0x04000B5A RID: 2906
		private static readonly ReInput.UnityTouch fzrtoSQcBrEwqZXrHlllxHXtWvyj = ReInput.UnityTouch.lIHBRWHYgHlZKFpIjrpbJIcctKUD;

		// Token: 0x04000B5B RID: 2907
		private static readonly ReInput.PlayerHelper LqSeQmopIIRqfDJScsbIuMCpukZI = ReInput.PlayerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD;

		// Token: 0x04000B5C RID: 2908
		private static readonly ReInput.ControllerHelper TZSlVDkdfvZPbHVmBJbRsjqvRdxb = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD;

		// Token: 0x04000B5D RID: 2909
		private static readonly ReInput.MappingHelper tuRuEbKFKZAlspoSmEBlUUZtustg = ReInput.MappingHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD;

		// Token: 0x04000B5E RID: 2910
		private static readonly ReInput.TimeHelper rrTxldbuaPKlqkAveUtERQLFYmxI = ReInput.TimeHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD;

		// Token: 0x04000B5F RID: 2911
		private static readonly ReInput.ConfigHelper crVASijEXMQHnCRyGHIypMZSABTc = ReInput.ConfigHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD;

		// Token: 0x04000B60 RID: 2912
		private static PsgFklDKmxJjCtkzktjbOxRWnecr hBotNsgSKiEZCWVNSufMumJAkwpg;

		// Token: 0x04000B61 RID: 2913
		private static UserDataStore GETdCtlBlWbRWVkQHCCuZUFxzTYm;

		// Token: 0x04000B62 RID: 2914
		private static IControllerAssigner LPCSBwWptmyiFkqgfnnJFJSoXLzb;

		// Token: 0x04000B63 RID: 2915
		private static ReInput.HBuHxUHhwbvJsXeEDDmahgZCtoJq HRJXWkQbDVcrPJvbZmaDINKQXhsgA;

		// Token: 0x04000B64 RID: 2916
		private static SafeAction<ControllerStatusChangedEventArgs> fTmPrNUJiXQRBsVEfKRnauweReiq = new SafeAction<ControllerStatusChangedEventArgs>(new Action<Exception>(ReInput.tuieVOeOBRiPgFEsWrAKVLvLePRl.<>9.CSEwTsnbtuzUTYGCXSzlvmCxnawi));

		// Token: 0x04000B65 RID: 2917
		private static SafeAction<ControllerStatusChangedEventArgs> QIceizHWacJprjSlkMbggJIDFBSpB = new SafeAction<ControllerStatusChangedEventArgs>(new Action<Exception>(ReInput.tuieVOeOBRiPgFEsWrAKVLvLePRl.<>9.YNeiWeMAUSFNchaOTBUcRFcTbjozA));

		// Token: 0x04000B66 RID: 2918
		private static SafeAction<ControllerStatusChangedEventArgs> MLbZcThPWoaBEQEzfqIVEVRoPdMp = new SafeAction<ControllerStatusChangedEventArgs>(new Action<Exception>(ReInput.tuieVOeOBRiPgFEsWrAKVLvLePRl.<>9.DREXoZbkcBVEKVgsagbfRdHzVISk));

		// Token: 0x04000B67 RID: 2919
		private static SafeAction ArewLzUYZsQlUcQtBsdUODdSghQl = new SafeAction(new Action<Exception>(ReInput.tuieVOeOBRiPgFEsWrAKVLvLePRl.<>9.tTOgKFJkHeHSbJqdGkwPOoKVdxtf));

		// Token: 0x04000B68 RID: 2920
		private static SafeAction EmnccGnQbBzPDePvRRNEbvCYAEEd = new SafeAction(new Action<Exception>(ReInput.tuieVOeOBRiPgFEsWrAKVLvLePRl.<>9.bbuFZEqXNkBdIjPMSKEaEkrxJvcHA));

		// Token: 0x04000B69 RID: 2921
		private static SafeAction AHnehZqAmONCxSHuGJttZECuTEhN = new SafeAction(new Action<Exception>(ReInput.tuieVOeOBRiPgFEsWrAKVLvLePRl.<>9.LSCnxdEjuSBCmLUugHctqhLGZBFd));

		// Token: 0x04000B6A RID: 2922
		private static SafeAction CnCHYTOdLbPFWvCsiSkjHScHDBEQ = new SafeAction(new Action<Exception>(ReInput.tuieVOeOBRiPgFEsWrAKVLvLePRl.<>9.mduddUClmAKMHsaSVLVoQjxeInCH));

		// Token: 0x04000B6B RID: 2923
		private static SafeAction uYmMoArVEPpdTdPtuweMRISmXhjF = new SafeAction(new Action<Exception>(ReInput.tuieVOeOBRiPgFEsWrAKVLvLePRl.<>9.NNHuzmKXpXfwwJxbMCuBeLPGImbH));

		// Token: 0x04000B6C RID: 2924
		[CustomObfuscation(rename = false)]
		private static Action<bool> _ApplicationFocusChangedEvent;

		// Token: 0x04000B6D RID: 2925
		[CustomObfuscation(rename = false)]
		private static Action<bool> _ApplicationPauseChangedEvent;

		// Token: 0x04000B6E RID: 2926
		private static Action XJpodjgvPedYMnFuRdhrWSRChtQM;

		// Token: 0x04000B6F RID: 2927
		private static Action<UpdateLoopType> GcuEUkbGpYcnbRBPnMbxlaaFaQXH;

		// Token: 0x04000B70 RID: 2928
		private static Action<UpdateLoopType> WViofWOTjNeReIneVCcsHGZsjggBA;

		// Token: 0x04000B71 RID: 2929
		private static Action<UpdateLoopType> EjksUHTvUvifnqlHnLpMESXkrSOP;

		// Token: 0x04000B72 RID: 2930
		private static Action aTYaFcGaQaIwpsBocHLKetXGduuqB;

		// Token: 0x04000B73 RID: 2931
		private static Action<bool> ddVHMpRGbJluefHvAiQjjBNPwEqt;

		// Token: 0x04000B74 RID: 2932
		private static Action<bool> QMvnWpzoxGmEeJEFxkiNNqIjLFnF;

		// Token: 0x04000B75 RID: 2933
		private static Action<bool> HvhoWpBXfweQZllaVAmudTKzEyrg;

		// Token: 0x04000B76 RID: 2934
		private static Action<FullScreenMode> RElMjrosREMNWOECdKECiYSKKyXv;

		// Token: 0x04000B77 RID: 2935
		private static Action rfhfBbaTktYTKIglUrLIrHStDyqf;

		// Token: 0x04000B78 RID: 2936
		private static Action<bool> MWRYLekXhuHXykPoKpsOGxQtnfJu;

		// Token: 0x04000B79 RID: 2937
		[CustomObfuscation(rename = false)]
		internal static double unscaledDeltaTime;

		// Token: 0x04000B7A RID: 2938
		[CustomObfuscation(rename = false)]
		internal static double unscaledTime;

		// Token: 0x04000B7B RID: 2939
		[CustomObfuscation(rename = false)]
		internal static double unscaledTimePrev;

		// Token: 0x04000B7C RID: 2940
		[CustomObfuscation(rename = false)]
		internal static uint currentFrame;

		// Token: 0x04000B7D RID: 2941
		[CustomObfuscation(rename = false)]
		internal static uint previousFrame;

		// Token: 0x04000B7E RID: 2942
		[CustomObfuscation(rename = false)]
		internal static uint absFrame;

		// Token: 0x02000193 RID: 403
		[Browsable(false)]
		[EditorBrowsable(1)]
		public sealed class ConfigHelper : CodeHelper
		{
			// Token: 0x17000478 RID: 1144
			// (get) Token: 0x0600139B RID: 5019 RVA: 0x0001FE4F File Offset: 0x0001E04F
			internal static ReInput.ConfigHelper lIHBRWHYgHlZKFpIjrpbJIcctKUD
			{
				get
				{
					ReInput.ConfigHelper configHelper;
					if ((configHelper = ReInput.ConfigHelper.GQXoVoJbibYkPJBGOGJRdCpKtITH) == null)
					{
						configHelper = (ReInput.ConfigHelper.GQXoVoJbibYkPJBGOGJRdCpKtITH = new ReInput.ConfigHelper());
					}
					return configHelper;
				}
			}

			// Token: 0x0600139C RID: 5020 RVA: 0x0001FE65 File Offset: 0x0001E065
			private ConfigHelper()
			{
			}

			// Token: 0x17000479 RID: 1145
			// (get) Token: 0x0600139D RID: 5021 RVA: 0x00071968 File Offset: 0x0006FB68
			// (set) Token: 0x0600139E RID: 5022 RVA: 0x000719BC File Offset: 0x0006FBBC
			public bool useXInput
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return false;
					}
					if (UnityTools.effectivePlatform == Platform.Windows && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsStandalonePrimaryInputSource == WindowsStandalonePrimaryInputSource.XInput)
					{
						return true;
					}
					if (UnityTools.effectivePlatform == Platform.WindowsUWP)
					{
						return this.windowsUWPSupportGamepads;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.useXInput;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (UnityTools.effectivePlatform == Platform.WindowsUWP)
					{
						this.windowsUWPSupportGamepads = value;
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.useXInput == value)
					{
						return;
					}
					if (value)
					{
						if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsStandalonePrimaryInputSource == WindowsStandalonePrimaryInputSource.XInput)
						{
							return;
						}
						if (UnityTools.effectivePlatform == Platform.Windows && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsStandalonePrimaryInputSource != WindowsStandalonePrimaryInputSource.RawInput && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsStandalonePrimaryInputSource != WindowsStandalonePrimaryInputSource.DirectInput && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsStandalonePrimaryInputSource != WindowsStandalonePrimaryInputSource.WindowsGamingInput)
						{
							Logger.LogWarning("XInput cannot be enabled with the current primary input source: " + ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsStandalonePrimaryInputSource.ToString());
							return;
						}
					}
					else if (UnityTools.effectivePlatform == Platform.Windows && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsStandalonePrimaryInputSource == WindowsStandalonePrimaryInputSource.XInput)
					{
						ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsStandalonePrimaryInputSource = WindowsStandalonePrimaryInputSource.RawInput;
						Logger.LogWarning("XInput cannot be used with the current primary input source. The primary input source has been changed to Raw Input.");
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.useXInput = value;
					if (ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj != null)
					{
						ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj.ResetAll();
					}
				}
			}

			// Token: 0x1700047A RID: 1146
			// (get) Token: 0x0600139F RID: 5023 RVA: 0x00071AD8 File Offset: 0x0006FCD8
			// (set) Token: 0x060013A0 RID: 5024 RVA: 0x00071B2C File Offset: 0x0006FD2C
			public bool useWindowsGamingInput
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return false;
					}
					if (UnityTools.effectivePlatform == Platform.Windows && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsStandalonePrimaryInputSource == WindowsStandalonePrimaryInputSource.WindowsGamingInput)
					{
						return true;
					}
					if (UnityTools.effectivePlatform == Platform.WindowsUWP)
					{
						return this.windowsUWPSupportGamepads;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.GetPlatformVar_useWindowsGamingInput();
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (UnityTools.effectivePlatform == Platform.WindowsUWP)
					{
						this.windowsUWPSupportGamepads = value;
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.GetPlatformVar_useWindowsGamingInput() == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.SetPlatformVar_useWindowsGamingInput(value);
					if (value)
					{
						if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsStandalonePrimaryInputSource == WindowsStandalonePrimaryInputSource.WindowsGamingInput)
						{
							return;
						}
						if (UnityTools.effectivePlatform == Platform.Windows && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsStandalonePrimaryInputSource != WindowsStandalonePrimaryInputSource.RawInput && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsStandalonePrimaryInputSource != WindowsStandalonePrimaryInputSource.DirectInput)
						{
							Logger.LogWarning("Windows Gaming Input cannot be enabled with the current primary input source: " + ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsStandalonePrimaryInputSource.ToString());
							return;
						}
					}
					else if (UnityTools.effectivePlatform == Platform.Windows && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsStandalonePrimaryInputSource == WindowsStandalonePrimaryInputSource.WindowsGamingInput)
					{
						ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsStandalonePrimaryInputSource = WindowsStandalonePrimaryInputSource.RawInput;
						Logger.LogWarning("Windows Gaming Input cannot be used with the current primary input source. The primary input source has been changed to Raw Input.");
					}
					if (ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj != null)
					{
						ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj.ResetAll();
					}
				}
			}

			// Token: 0x1700047B RID: 1147
			// (get) Token: 0x060013A1 RID: 5025 RVA: 0x0001FE83 File Offset: 0x0001E083
			// (set) Token: 0x060013A2 RID: 5026 RVA: 0x00071C30 File Offset: 0x0006FE30
			public UpdateLoopSetting updateLoop
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return UpdateLoopSetting.Update;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.updateLoop;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (value == ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.updateLoop)
					{
						return;
					}
					if ((value & UpdateLoopSetting.Update) == UpdateLoopSetting.None)
					{
						value |= UpdateLoopSetting.Update;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.updateLoop = value;
					if (ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj != null)
					{
						ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj.ResetAll();
					}
				}
			}

			// Token: 0x1700047C RID: 1148
			// (get) Token: 0x060013A3 RID: 5027 RVA: 0x0001FE9D File Offset: 0x0001E09D
			// (set) Token: 0x060013A4 RID: 5028 RVA: 0x00071C8C File Offset: 0x0006FE8C
			public WindowsStandalonePrimaryInputSource windowsStandalonePrimaryInputSource
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return WindowsStandalonePrimaryInputSource.RawInput;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsStandalonePrimaryInputSource;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsStandalonePrimaryInputSource == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsStandalonePrimaryInputSource = value;
					if (UnityTools.effectivePlatform == Platform.Windows && value == WindowsStandalonePrimaryInputSource.XInput)
					{
						ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.useXInput = true;
					}
					if (ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj != null)
					{
						ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj.ResetAll();
					}
				}
			}

			// Token: 0x1700047D RID: 1149
			// (get) Token: 0x060013A5 RID: 5029 RVA: 0x0001FEB7 File Offset: 0x0001E0B7
			// (set) Token: 0x060013A6 RID: 5030 RVA: 0x00071CF8 File Offset: 0x0006FEF8
			public OSXStandalonePrimaryInputSource osxStandalonePrimaryInputSource
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return OSXStandalonePrimaryInputSource.Native;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.osx_primaryInputSource;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.osx_primaryInputSource == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.osx_primaryInputSource = value;
					if (ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj != null)
					{
						ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj.ResetAll();
					}
				}
			}

			// Token: 0x1700047E RID: 1150
			// (get) Token: 0x060013A7 RID: 5031 RVA: 0x0001FED1 File Offset: 0x0001E0D1
			// (set) Token: 0x060013A8 RID: 5032 RVA: 0x00071D48 File Offset: 0x0006FF48
			public LinuxStandalonePrimaryInputSource linuxStandalonePrimaryInputSource
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return LinuxStandalonePrimaryInputSource.Native;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.linux_primaryInputSource;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.linux_primaryInputSource == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.linux_primaryInputSource = value;
					if (ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj != null)
					{
						ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj.ResetAll();
					}
				}
			}

			// Token: 0x1700047F RID: 1151
			// (get) Token: 0x060013A9 RID: 5033 RVA: 0x0001FEEB File Offset: 0x0001E0EB
			// (set) Token: 0x060013AA RID: 5034 RVA: 0x00071D98 File Offset: 0x0006FF98
			public WindowsUWPPrimaryInputSource windowsUWPPrimaryInputSource
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return WindowsUWPPrimaryInputSource.Native;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsUWP_primaryInputSource;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsUWP_primaryInputSource == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.windowsUWP_primaryInputSource = value;
					if (ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj != null)
					{
						ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj.ResetAll();
					}
				}
			}

			// Token: 0x17000480 RID: 1152
			// (get) Token: 0x060013AB RID: 5035 RVA: 0x0001FF05 File Offset: 0x0001E105
			// (set) Token: 0x060013AC RID: 5036 RVA: 0x00071DE8 File Offset: 0x0006FFE8
			public bool windowsUWPSupportHIDDevices
			{
				get
				{
					return ReInput.CheckInitialized() && (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.GetPlatformVars(Platform.WindowsUWP) as ConfigVars.PlatformVars_WindowsUWP).useHIDAPI;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					ConfigVars.PlatformVars_WindowsUWP platformVars_WindowsUWP = ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.GetPlatformVars(Platform.WindowsUWP) as ConfigVars.PlatformVars_WindowsUWP;
					if (platformVars_WindowsUWP.useHIDAPI == value)
					{
						return;
					}
					platformVars_WindowsUWP.useHIDAPI = value;
					if (ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj != null)
					{
						ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj.ResetAll();
					}
				}
			}

			// Token: 0x17000481 RID: 1153
			// (get) Token: 0x060013AD RID: 5037 RVA: 0x0001FF2B File Offset: 0x0001E12B
			// (set) Token: 0x060013AE RID: 5038 RVA: 0x00071E3C File Offset: 0x0007003C
			public bool windowsUWPSupportGamepads
			{
				get
				{
					return ReInput.CheckInitialized() && (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.GetPlatformVars(Platform.WindowsUWP) as ConfigVars.PlatformVars_WindowsUWP).useGamepadAPI;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					ConfigVars.PlatformVars_WindowsUWP platformVars_WindowsUWP = ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.GetPlatformVars(Platform.WindowsUWP) as ConfigVars.PlatformVars_WindowsUWP;
					if (platformVars_WindowsUWP.useGamepadAPI == value)
					{
						return;
					}
					platformVars_WindowsUWP.useGamepadAPI = value;
					if (ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj != null)
					{
						ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj.ResetAll();
					}
				}
			}

			// Token: 0x17000482 RID: 1154
			// (get) Token: 0x060013AF RID: 5039 RVA: 0x0001FF51 File Offset: 0x0001E151
			// (set) Token: 0x060013B0 RID: 5040 RVA: 0x00071E90 File Offset: 0x00070090
			public bool useAppleGameControllerFramework
			{
				get
				{
					return ReInput.CheckInitialized() && ((UnityTools.effectivePlatform == Platform.OSX && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.osx_primaryInputSource == OSXStandalonePrimaryInputSource.GameController) || ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.GetPlatformVar_useAppleGameController());
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.GetPlatformVar_useAppleGameController() == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.SetPlatformVar_useAppleGameController(value);
					if (ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj != null)
					{
						ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj.ResetAll();
					}
				}
			}

			// Token: 0x17000483 RID: 1155
			// (get) Token: 0x060013B1 RID: 5041 RVA: 0x0001FF87 File Offset: 0x0001E187
			// (set) Token: 0x060013B2 RID: 5042 RVA: 0x00071EE0 File Offset: 0x000700E0
			public XboxOnePrimaryInputSource xboxOnePrimaryInputSource
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return XboxOnePrimaryInputSource.Native;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.xboxOne_primaryInputSource;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.xboxOne_primaryInputSource == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.xboxOne_primaryInputSource = value;
					if (ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj != null)
					{
						ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj.ResetAll();
					}
				}
			}

			// Token: 0x17000484 RID: 1156
			// (get) Token: 0x060013B3 RID: 5043 RVA: 0x0001FFA1 File Offset: 0x0001E1A1
			// (set) Token: 0x060013B4 RID: 5044 RVA: 0x00071F30 File Offset: 0x00070130
			public PS4PrimaryInputSource ps4PrimaryInputSource
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return PS4PrimaryInputSource.PS4Input;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.ps4_primaryInputSource;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.ps4_primaryInputSource == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.ps4_primaryInputSource = value;
					if (ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj != null)
					{
						ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj.ResetAll();
					}
				}
			}

			// Token: 0x17000485 RID: 1157
			// (get) Token: 0x060013B5 RID: 5045 RVA: 0x0001FFBB File Offset: 0x0001E1BB
			// (set) Token: 0x060013B6 RID: 5046 RVA: 0x00071F80 File Offset: 0x00070180
			public WebGLPrimaryInputSource webGLPrimaryInputSource
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return WebGLPrimaryInputSource.Native;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.webGL_primaryInputSource;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.webGL_primaryInputSource == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.webGL_primaryInputSource = value;
					if (ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj != null)
					{
						ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj.ResetAll();
					}
				}
			}

			// Token: 0x17000486 RID: 1158
			// (get) Token: 0x060013B7 RID: 5047 RVA: 0x0001FFD5 File Offset: 0x0001E1D5
			// (set) Token: 0x060013B8 RID: 5048 RVA: 0x00071FD0 File Offset: 0x000701D0
			public bool alwaysUseUnityInput
			{
				get
				{
					return ReInput.CheckInitialized() && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.alwaysUseUnityInput;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.alwaysUseUnityInput == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.alwaysUseUnityInput = value;
					if (ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj != null)
					{
						ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj.ResetAll();
					}
				}
			}

			// Token: 0x17000487 RID: 1159
			// (get) Token: 0x060013B9 RID: 5049 RVA: 0x0001FFEF File Offset: 0x0001E1EF
			// (set) Token: 0x060013BA RID: 5050 RVA: 0x0001FFF7 File Offset: 0x0001E1F7
			public bool disableNativeInput
			{
				get
				{
					return this.alwaysUseUnityInput;
				}
				set
				{
					this.alwaysUseUnityInput = value;
				}
			}

			// Token: 0x17000488 RID: 1160
			// (get) Token: 0x060013BB RID: 5051 RVA: 0x00020000 File Offset: 0x0001E200
			// (set) Token: 0x060013BC RID: 5052 RVA: 0x0002001A File Offset: 0x0001E21A
			public bool nativeMouseSupport
			{
				get
				{
					return ReInput.CheckInitialized() && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.GetPlatformVar_useNativeMouse();
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (!ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.SetPlatformVar_useNativeMouse(value))
					{
						return;
					}
					if (ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj != null)
					{
						ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj.ResetAll();
					}
				}
			}

			// Token: 0x17000489 RID: 1161
			// (get) Token: 0x060013BD RID: 5053 RVA: 0x0002004E File Offset: 0x0001E24E
			// (set) Token: 0x060013BE RID: 5054 RVA: 0x00020068 File Offset: 0x0001E268
			public bool nativeKeyboardSupport
			{
				get
				{
					return ReInput.CheckInitialized() && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.GetPlatformVar_useNativeKeyboard();
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (!ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.SetPlatformVar_useNativeKeyboard(value))
					{
						return;
					}
					if (ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj != null)
					{
						ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj.ResetAll();
					}
				}
			}

			// Token: 0x1700048A RID: 1162
			// (get) Token: 0x060013BF RID: 5055 RVA: 0x0002009C File Offset: 0x0001E29C
			// (set) Token: 0x060013C0 RID: 5056 RVA: 0x000200B6 File Offset: 0x0001E2B6
			public bool enhancedDeviceSupport
			{
				get
				{
					return ReInput.CheckInitialized() && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.GetPlatformVar_useEnhancedDeviceSupport();
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (!ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.SetPlatformVar_useEnhancedDeviceSupport(value))
					{
						return;
					}
					if (ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj != null)
					{
						ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj.ResetAll();
					}
				}
			}

			// Token: 0x1700048B RID: 1163
			// (get) Token: 0x060013C1 RID: 5057 RVA: 0x000200EA File Offset: 0x0001E2EA
			// (set) Token: 0x060013C2 RID: 5058 RVA: 0x00020104 File Offset: 0x0001E304
			public int joystickRefreshRate
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return 0;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.GetPlatformVar_joystickRefreshRate();
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					value = MathTools.Clamp(value, 0, 2000);
					if (value == 0)
					{
						value = 240;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.SetPlatformVar_joystickRefreshRate(value);
				}
			}

			// Token: 0x1700048C RID: 1164
			// (get) Token: 0x060013C3 RID: 5059 RVA: 0x00020137 File Offset: 0x0001E337
			// (set) Token: 0x060013C4 RID: 5060 RVA: 0x00020151 File Offset: 0x0001E351
			public bool ignoreInputWhenAppNotInFocus
			{
				get
				{
					return ReInput.CheckInitialized() && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.GetPlatformVar_ignoreInputWhenAppNotInFocus();
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (!ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.SetPlatformVar_ignoreInputWhenAppNotInFocus(value))
					{
						return;
					}
					ReInput.bojuACFfHLPojcgigTDWDyxqkWem();
				}
			}

			// Token: 0x1700048D RID: 1165
			// (get) Token: 0x060013C5 RID: 5061 RVA: 0x00020173 File Offset: 0x0001E373
			// (set) Token: 0x060013C6 RID: 5062 RVA: 0x00072020 File Offset: 0x00070220
			public bool android_supportUnknownGamepads
			{
				get
				{
					return ReInput.CheckInitialized() && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.android_supportUnknownGamepads;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.android_supportUnknownGamepads == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.android_supportUnknownGamepads = value;
					if (ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj != null)
					{
						ReInput.MHHQIPXQWcQCLZesVGAujiLshRnj.ResetAll();
					}
				}
			}

			// Token: 0x1700048E RID: 1166
			// (get) Token: 0x060013C7 RID: 5063 RVA: 0x0002018D File Offset: 0x0001E38D
			// (set) Token: 0x060013C8 RID: 5064 RVA: 0x000201A7 File Offset: 0x0001E3A7
			public DeadZone2DType defaultJoystickAxis2DDeadZoneType
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return DeadZone2DType.Radial;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.defaultJoystickAxis2DDeadZoneType;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.defaultJoystickAxis2DDeadZoneType == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.defaultJoystickAxis2DDeadZoneType = value;
				}
			}

			// Token: 0x1700048F RID: 1167
			// (get) Token: 0x060013C9 RID: 5065 RVA: 0x000201D4 File Offset: 0x0001E3D4
			// (set) Token: 0x060013CA RID: 5066 RVA: 0x000201EE File Offset: 0x0001E3EE
			public AxisSensitivity2DType defaultJoystickAxis2DSensitivityType
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return AxisSensitivity2DType.Radial;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.defaultJoystickAxis2DSensitivityType;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.defaultJoystickAxis2DSensitivityType == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.defaultJoystickAxis2DSensitivityType = value;
				}
			}

			// Token: 0x17000490 RID: 1168
			// (get) Token: 0x060013CB RID: 5067 RVA: 0x0002021B File Offset: 0x0001E41B
			// (set) Token: 0x060013CC RID: 5068 RVA: 0x00020235 File Offset: 0x0001E435
			public AxisSensitivityType defaultAxisSensitivityType
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return AxisSensitivityType.Multiplier;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.defaultAxisSensitivityType;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.defaultAxisSensitivityType == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.defaultAxisSensitivityType = value;
				}
			}

			// Token: 0x17000491 RID: 1169
			// (get) Token: 0x060013CD RID: 5069 RVA: 0x00020262 File Offset: 0x0001E462
			// (set) Token: 0x060013CE RID: 5070 RVA: 0x0002027C File Offset: 0x0001E47C
			public bool force4WayHats
			{
				get
				{
					return ReInput.CheckInitialized() && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.force4WayHats;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.force4WayHats == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.force4WayHats = value;
				}
			}

			// Token: 0x17000492 RID: 1170
			// (get) Token: 0x060013CF RID: 5071 RVA: 0x000202A9 File Offset: 0x0001E4A9
			// (set) Token: 0x060013D0 RID: 5072 RVA: 0x000202BE File Offset: 0x0001E4BE
			public float defaultAbsoluteAxisPollingDeadZone
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return 0.7f;
					}
					return this.wQlLqRGnvCnxorWrclUmStffifbk;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (value < 0f)
					{
						value = 0f;
					}
					if (this.wQlLqRGnvCnxorWrclUmStffifbk == value)
					{
						return;
					}
					this.wQlLqRGnvCnxorWrclUmStffifbk = value;
				}
			}

			// Token: 0x17000493 RID: 1171
			// (get) Token: 0x060013D1 RID: 5073 RVA: 0x000202E8 File Offset: 0x0001E4E8
			// (set) Token: 0x060013D2 RID: 5074 RVA: 0x000202FD File Offset: 0x0001E4FD
			public float defaultRelativeAxisPollingDeadZone
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return 100f;
					}
					return this.RWWVjZKSyInVWGAaBamUbwGcKkOE;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (value < 0f)
					{
						value = 0f;
					}
					if (this.RWWVjZKSyInVWGAaBamUbwGcKkOE == value)
					{
						return;
					}
					this.RWWVjZKSyInVWGAaBamUbwGcKkOE = value;
				}
			}

			// Token: 0x17000494 RID: 1172
			// (get) Token: 0x060013D3 RID: 5075 RVA: 0x00020327 File Offset: 0x0001E527
			// (set) Token: 0x060013D4 RID: 5076 RVA: 0x00020341 File Offset: 0x0001E541
			public bool activateActionButtonsOnNegativeValue
			{
				get
				{
					return ReInput.CheckInitialized() && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.activateActionButtonsOnNegativeValue;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.activateActionButtonsOnNegativeValue == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.activateActionButtonsOnNegativeValue = value;
				}
			}

			// Token: 0x17000495 RID: 1173
			// (get) Token: 0x060013D5 RID: 5077 RVA: 0x0002036E File Offset: 0x0001E56E
			// (set) Token: 0x060013D6 RID: 5078 RVA: 0x00020388 File Offset: 0x0001E588
			public ThrottleCalibrationMode throttleCalibrationMode
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return ThrottleCalibrationMode.ZeroToOne;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.throttleCalibrationMode;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.throttleCalibrationMode == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.throttleCalibrationMode = value;
					ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.gdKIGMQDFZvAmOtvxiMDfwyBiJmR(value);
				}
			}

			// Token: 0x17000496 RID: 1174
			// (get) Token: 0x060013D7 RID: 5079 RVA: 0x000203C0 File Offset: 0x0001E5C0
			// (set) Token: 0x060013D8 RID: 5080 RVA: 0x000203DA File Offset: 0x0001E5DA
			public bool deferControllerConnectedEventsOnStart
			{
				get
				{
					return ReInput.CheckInitialized() && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.deferControllerConnectedEventsOnStart;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.deferControllerConnectedEventsOnStart == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.deferControllerConnectedEventsOnStart = value;
				}
			}

			// Token: 0x17000497 RID: 1175
			// (get) Token: 0x060013D9 RID: 5081 RVA: 0x00020407 File Offset: 0x0001E607
			// (set) Token: 0x060013DA RID: 5082 RVA: 0x00020421 File Offset: 0x0001E621
			public bool autoAssignJoysticks
			{
				get
				{
					return ReInput.CheckInitialized() && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.autoAssignJoysticks;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.autoAssignJoysticks == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.autoAssignJoysticks = value;
				}
			}

			// Token: 0x17000498 RID: 1176
			// (get) Token: 0x060013DB RID: 5083 RVA: 0x0002044E File Offset: 0x0001E64E
			// (set) Token: 0x060013DC RID: 5084 RVA: 0x00020468 File Offset: 0x0001E668
			public int maxJoysticksPerPlayer
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return 0;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.maxJoysticksPerPlayer;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (value < 1)
					{
						value = 1;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.maxJoysticksPerPlayer == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.maxJoysticksPerPlayer = value;
				}
			}

			// Token: 0x17000499 RID: 1177
			// (get) Token: 0x060013DD RID: 5085 RVA: 0x0002049C File Offset: 0x0001E69C
			// (set) Token: 0x060013DE RID: 5086 RVA: 0x000204B6 File Offset: 0x0001E6B6
			public bool distributeJoysticksEvenly
			{
				get
				{
					return ReInput.CheckInitialized() && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.distributeJoysticksEvenly;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.distributeJoysticksEvenly == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.distributeJoysticksEvenly = value;
				}
			}

			// Token: 0x1700049A RID: 1178
			// (get) Token: 0x060013DF RID: 5087 RVA: 0x000204E3 File Offset: 0x0001E6E3
			// (set) Token: 0x060013E0 RID: 5088 RVA: 0x000204FD File Offset: 0x0001E6FD
			public bool assignJoysticksToPlayingPlayersOnly
			{
				get
				{
					return ReInput.CheckInitialized() && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.assignJoysticksToPlayingPlayersOnly;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.assignJoysticksToPlayingPlayersOnly == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.assignJoysticksToPlayingPlayersOnly = value;
				}
			}

			// Token: 0x1700049B RID: 1179
			// (get) Token: 0x060013E1 RID: 5089 RVA: 0x0002052A File Offset: 0x0001E72A
			// (set) Token: 0x060013E2 RID: 5090 RVA: 0x00020544 File Offset: 0x0001E744
			public bool reassignJoystickToPreviousOwnerOnReconnect
			{
				get
				{
					return ReInput.CheckInitialized() && ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.reassignJoystickToPreviousOwnerOnReconnect;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.reassignJoystickToPreviousOwnerOnReconnect == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.reassignJoystickToPreviousOwnerOnReconnect = value;
				}
			}

			// Token: 0x1700049C RID: 1180
			// (get) Token: 0x060013E3 RID: 5091 RVA: 0x00020571 File Offset: 0x0001E771
			// (set) Token: 0x060013E4 RID: 5092 RVA: 0x0002058B File Offset: 0x0001E78B
			public LogLevelFlags logLevel
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return LogLevelFlags.Off;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.logLevel;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					if (ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.logLevel == value)
					{
						return;
					}
					ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ConfigVars.logLevel = value;
				}
			}

			// Token: 0x04000B7F RID: 2943
			private static ReInput.ConfigHelper GQXoVoJbibYkPJBGOGJRdCpKtITH;

			// Token: 0x04000B80 RID: 2944
			private float wQlLqRGnvCnxorWrclUmStffifbk = 0.7f;

			// Token: 0x04000B81 RID: 2945
			private float RWWVjZKSyInVWGAaBamUbwGcKkOE = 100f;
		}

		// Token: 0x02000194 RID: 404
		[EditorBrowsable(1)]
		[Browsable(false)]
		public sealed class ControllerHelper : CodeHelper
		{
			// Token: 0x1700049D RID: 1181
			// (get) Token: 0x060013E5 RID: 5093 RVA: 0x000205B8 File Offset: 0x0001E7B8
			internal static ReInput.ControllerHelper lIHBRWHYgHlZKFpIjrpbJIcctKUD
			{
				get
				{
					ReInput.ControllerHelper controllerHelper;
					if ((controllerHelper = ReInput.ControllerHelper.GQXoVoJbibYkPJBGOGJRdCpKtITH) == null)
					{
						controllerHelper = (ReInput.ControllerHelper.GQXoVoJbibYkPJBGOGJRdCpKtITH = new ReInput.ControllerHelper());
					}
					return controllerHelper;
				}
			}

			// Token: 0x060013E6 RID: 5094 RVA: 0x000205CE File Offset: 0x0001E7CE
			private ControllerHelper()
			{
			}

			// Token: 0x060013E7 RID: 5095 RVA: 0x00072070 File Offset: 0x00070270
			public T GetController<T>(int controllerId) where T : Controller
			{
				if (!ReInput.CheckInitialized())
				{
					return default(T);
				}
				if (controllerId < 0)
				{
					return default(T);
				}
				Type typeFromHandle = typeof(T);
				if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(Joystick)))
				{
					return this.GetJoystick(controllerId) as T;
				}
				if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(Keyboard)))
				{
					return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.JHZZMWLFCfcovoLyOlyeqMGjZxfE as T;
				}
				if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(CustomController)))
				{
					return this.GetCustomController(controllerId) as T;
				}
				if (ReflectionTools.DoesTypeImplement(typeFromHandle, typeof(Mouse)))
				{
					return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.yQBdwufzHtAbKxVlCqkxHvqBTfpA as T;
				}
				throw new NotImplementedException();
			}

			// Token: 0x060013E8 RID: 5096 RVA: 0x000205EC File Offset: 0x0001E7EC
			public int GetControllerCount(ControllerType controllerType)
			{
				if (!ReInput.CheckInitialized())
				{
					return 0;
				}
				switch (controllerType)
				{
				case ControllerType.Keyboard:
					return 1;
				case ControllerType.Mouse:
					return 1;
				case ControllerType.Joystick:
					return this.joystickCount;
				default:
					if (controllerType != ControllerType.Custom)
					{
						throw new NotImplementedException();
					}
					return this.customControllerCount;
				}
			}

			// Token: 0x1700049E RID: 1182
			// (get) Token: 0x060013E9 RID: 5097 RVA: 0x00020627 File Offset: 0x0001E827
			public int controllerCount
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return 0;
					}
					return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.OKBEwFDtwUKLUvkKaHyofOaTjgSqA;
				}
			}

			// Token: 0x1700049F RID: 1183
			// (get) Token: 0x060013EA RID: 5098 RVA: 0x0002063C File Offset: 0x0001E83C
			public IList<Controller> Controllers
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<Controller>.EmptyReadOnlyIListT;
					}
					return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.YIApGEBLSQmNrlBBwFKXfLBvzQuMA;
				}
			}

			// Token: 0x060013EB RID: 5099 RVA: 0x00020655 File Offset: 0x0001E855
			public Controller GetController(ControllerType controllerType, int controllerId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.RlEkxOznXejsVEaEPDBrHSAOjDAV(controllerType, controllerId, false);
			}

			// Token: 0x060013EC RID: 5100 RVA: 0x0002066D File Offset: 0x0001E86D
			public Controller GetController(ControllerIdentifier controllerIdentifier)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.RlEkxOznXejsVEaEPDBrHSAOjDAV(controllerIdentifier, false);
			}

			// Token: 0x060013ED RID: 5101 RVA: 0x00020684 File Offset: 0x0001E884
			public Controller[] GetControllers(ControllerType controllerType)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<Controller>.array;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.imeWKABokrqXBlGPRqISZKtPTWxk(controllerType);
			}

			// Token: 0x060013EE RID: 5102 RVA: 0x0002069E File Offset: 0x0001E89E
			public string[] GetControllerNames(ControllerType controllerType)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<string>.array;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.VtjVgtuUWPteRSgJrmeCnZvgJIP(controllerType);
			}

			// Token: 0x060013EF RID: 5103 RVA: 0x000206B8 File Offset: 0x0001E8B8
			public bool IsControllerAssigned(ControllerType controllerType, Controller controller)
			{
				return ReInput.CheckInitialized() && ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.OOOhRGPcnIiOLztltBKfjBOaiQIdA(controller);
			}

			// Token: 0x060013F0 RID: 5104 RVA: 0x000206CE File Offset: 0x0001E8CE
			public bool IsControllerAssigned(ControllerType controllerType, int controllerId)
			{
				return ReInput.CheckInitialized() && ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.OOOhRGPcnIiOLztltBKfjBOaiQIdA(controllerType, controllerId);
			}

			// Token: 0x060013F1 RID: 5105 RVA: 0x000206E5 File Offset: 0x0001E8E5
			public bool IsControllerAssignedToPlayer(ControllerType controllerType, int controllerId, int playerId)
			{
				return ReInput.CheckInitialized() && ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.dOJdutgWwamzGOFARmwXpVuVZruH(controllerType, controllerId, playerId);
			}

			// Token: 0x060013F2 RID: 5106 RVA: 0x000206FD File Offset: 0x0001E8FD
			public void RemoveControllerFromAllPlayers(Controller controller, bool includeSystemPlayer = true)
			{
				if (!ReInput.CheckInitialized())
				{
					return;
				}
				ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.EkTLtRgLxrCJJOoVTpEzhcKJJWaS(controller, includeSystemPlayer);
			}

			// Token: 0x060013F3 RID: 5107 RVA: 0x00020713 File Offset: 0x0001E913
			public void RemoveControllerFromAllPlayers(ControllerType controllerType, int controllerId, bool includeSystemPlayer = true)
			{
				if (!ReInput.CheckInitialized())
				{
					return;
				}
				ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.EkTLtRgLxrCJJOoVTpEzhcKJJWaS(controllerType, controllerId, includeSystemPlayer);
			}

			// Token: 0x170004A0 RID: 1184
			// (get) Token: 0x060013F4 RID: 5108 RVA: 0x0002072A File Offset: 0x0001E92A
			public Mouse Mouse
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return null;
					}
					return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.yQBdwufzHtAbKxVlCqkxHvqBTfpA;
				}
			}

			// Token: 0x170004A1 RID: 1185
			// (get) Token: 0x060013F5 RID: 5109 RVA: 0x0002073F File Offset: 0x0001E93F
			public Keyboard Keyboard
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return null;
					}
					return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.JHZZMWLFCfcovoLyOlyeqMGjZxfE;
				}
			}

			// Token: 0x170004A2 RID: 1186
			// (get) Token: 0x060013F6 RID: 5110 RVA: 0x00020754 File Offset: 0x0001E954
			// (set) Token: 0x060013F7 RID: 5111 RVA: 0x0002076A File Offset: 0x0001E96A
			[Obsolete("Deprecated: Use Controller.enabled instead. For example, to disable keyboard input: ReInput.controllers.Keyboard.enabled = false.")]
			public bool keyboardEnabled
			{
				get
				{
					return ReInput.CheckInitialized() && this.Keyboard.enabled;
				}
				set
				{
					if (!ReInput.CheckInitialized())
					{
						return;
					}
					this.Keyboard.enabled = value;
				}
			}

			// Token: 0x170004A3 RID: 1187
			// (get) Token: 0x060013F8 RID: 5112 RVA: 0x00020780 File Offset: 0x0001E980
			public int joystickCount
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return 0;
					}
					return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.DvQFvJCEeJLWmaxBypKjhwiIrqhfb;
				}
			}

			// Token: 0x170004A4 RID: 1188
			// (get) Token: 0x060013F9 RID: 5113 RVA: 0x00020795 File Offset: 0x0001E995
			public IList<Joystick> Joysticks
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<Joystick>.EmptyReadOnlyIListT;
					}
					return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.KzsxSebUcCAUbHhhqdXZLkaPIRsE;
				}
			}

			// Token: 0x060013FA RID: 5114 RVA: 0x000207AE File Offset: 0x0001E9AE
			public Joystick GetJoystick(int joystickId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.xaNbLHhPrIgbDbzHqhmcmSEDTQnN(joystickId, false);
			}

			// Token: 0x060013FB RID: 5115 RVA: 0x000207C5 File Offset: 0x0001E9C5
			public Joystick[] GetJoysticks()
			{
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.WWSOZFmOGhlftozPgkbvGadcfWcC();
			}

			// Token: 0x060013FC RID: 5116 RVA: 0x000207D1 File Offset: 0x0001E9D1
			public string[] GetJoystickNames()
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<string>.array;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.rIdaBoCHecDukatiDWezrEYHceNLB();
			}

			// Token: 0x060013FD RID: 5117 RVA: 0x000207EA File Offset: 0x0001E9EA
			public bool IsJoystickAssigned(Joystick joystick)
			{
				return ReInput.CheckInitialized() && ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.uymMAXwvxcBDBcMmDgoVMJMIeZvC(joystick);
			}

			// Token: 0x060013FE RID: 5118 RVA: 0x00020800 File Offset: 0x0001EA00
			public bool IsJoystickAssigned(int joystickId)
			{
				return ReInput.CheckInitialized() && ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.uymMAXwvxcBDBcMmDgoVMJMIeZvC(joystickId);
			}

			// Token: 0x060013FF RID: 5119 RVA: 0x00020816 File Offset: 0x0001EA16
			public bool IsJoystickAssignedToPlayer(int joystickId, int playerId)
			{
				return ReInput.CheckInitialized() && ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.GxLgamLdopAMIeLokDokyyvXkUrZ(joystickId, playerId);
			}

			// Token: 0x06001400 RID: 5120 RVA: 0x0002082D File Offset: 0x0001EA2D
			public void RemoveJoystickFromAllPlayers(Joystick joystick, bool includeSystemPlayer = true)
			{
				if (!ReInput.CheckInitialized())
				{
					return;
				}
				ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.IqXnJhWGrChRjmIBlIZZMtgfzmYQ(joystick, includeSystemPlayer);
			}

			// Token: 0x06001401 RID: 5121 RVA: 0x00020843 File Offset: 0x0001EA43
			public void RemoveJoystickFromAllPlayers(int joystickId, bool includeSystemPlayer = true)
			{
				if (!ReInput.CheckInitialized())
				{
					return;
				}
				ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.IqXnJhWGrChRjmIBlIZZMtgfzmYQ(joystickId, includeSystemPlayer);
			}

			// Token: 0x06001402 RID: 5122 RVA: 0x00072144 File Offset: 0x00070344
			public int GetUnityJoystickIdFromAnyButtonPress()
			{
				if (!ReInput.CheckInitialized())
				{
					return -1;
				}
				if (!ReInput.hnKGMRsSDYMejJVhjRFijKjlTYdc)
				{
					Logger.LogWarning("This can only used when Unity Input is handling input. This has no effect on this platform.");
					return -1;
				}
				ReInput.uhBqcwJHKEAQAjgdwHKCwdpSArPo();
				for (int i = 0; i < 16; i++)
				{
					for (int j = 0; j < 20; j++)
					{
						if (ReInput.JuRBKKHriddzkEYgHquAqSHAHnCfC.sBMjqQJUBiXdJRncwRHSRioQkxYxA(i, j))
						{
							return i + 1;
						}
					}
				}
				return -1;
			}

			// Token: 0x06001403 RID: 5123 RVA: 0x000721A0 File Offset: 0x000703A0
			public int GetUnityJoystickIdFromAnyButtonOrAxisPress(float axisThreshold, bool positiveAxesOnly)
			{
				if (!ReInput.CheckInitialized())
				{
					return -1;
				}
				if (!ReInput.hnKGMRsSDYMejJVhjRFijKjlTYdc)
				{
					Logger.LogWarning("This can only used when Unity Input is handling input. This has no effect on this platform.");
					return -1;
				}
				ReInput.uhBqcwJHKEAQAjgdwHKCwdpSArPo();
				for (int i = 0; i < 16; i++)
				{
					for (int j = 0; j < 20; j++)
					{
						if (ReInput.JuRBKKHriddzkEYgHquAqSHAHnCfC.sBMjqQJUBiXdJRncwRHSRioQkxYxA(i, j))
						{
							return i + 1;
						}
					}
					for (int k = 0; k < 29; k++)
					{
						if (ReInput.JuRBKKHriddzkEYgHquAqSHAHnCfC.IsZAcrrOuqKhexyMTIEjayIAMdMb(i, k, positiveAxesOnly))
						{
							return i + 1;
						}
					}
				}
				return -1;
			}

			// Token: 0x06001404 RID: 5124 RVA: 0x00020859 File Offset: 0x0001EA59
			public void SetUnityJoystickId(int joystickId, int unityJoystickId)
			{
				if (!ReInput.CheckInitialized())
				{
					return;
				}
				if (!ReInput.hnKGMRsSDYMejJVhjRFijKjlTYdc)
				{
					Logger.LogWarning("This can only used when Unity Input is handling input. This has no effect on this platform.");
					return;
				}
				ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU.SetUnityJoystickId(joystickId, unityJoystickId);
			}

			// Token: 0x06001405 RID: 5125 RVA: 0x0007221C File Offset: 0x0007041C
			public bool SetUnityJoystickIdFromAnyButtonPress(int joystickId)
			{
				if (!ReInput.CheckInitialized())
				{
					return false;
				}
				int unityJoystickIdFromAnyButtonPress = this.GetUnityJoystickIdFromAnyButtonPress();
				if (unityJoystickIdFromAnyButtonPress < 1)
				{
					return false;
				}
				this.SetUnityJoystickId(joystickId, unityJoystickIdFromAnyButtonPress);
				return true;
			}

			// Token: 0x06001406 RID: 5126 RVA: 0x00072248 File Offset: 0x00070448
			public bool SetUnityJoystickIdFromAnyButtonOrAxisPress(int joystickId, float axisThreshold, bool positiveAxesOnly)
			{
				if (!ReInput.CheckInitialized())
				{
					return false;
				}
				int unityJoystickIdFromAnyButtonOrAxisPress = this.GetUnityJoystickIdFromAnyButtonOrAxisPress(axisThreshold, positiveAxesOnly);
				if (unityJoystickIdFromAnyButtonOrAxisPress < 1)
				{
					return false;
				}
				this.SetUnityJoystickId(joystickId, unityJoystickIdFromAnyButtonOrAxisPress);
				return true;
			}

			// Token: 0x170004A5 RID: 1189
			// (get) Token: 0x06001407 RID: 5127 RVA: 0x00020881 File Offset: 0x0001EA81
			public int customControllerCount
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return 0;
					}
					return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.JmyqSaCPdcepzOqChfOsHRHIaspm;
				}
			}

			// Token: 0x170004A6 RID: 1190
			// (get) Token: 0x06001408 RID: 5128 RVA: 0x00020896 File Offset: 0x0001EA96
			public IList<CustomController> CustomControllers
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<CustomController>.EmptyReadOnlyIListT;
					}
					return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.YZvhRZVatZAytBtqiUnJhFFvMRKtA;
				}
			}

			// Token: 0x06001409 RID: 5129 RVA: 0x000208AF File Offset: 0x0001EAAF
			public CustomController GetCustomController(int customControllerId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.BspgkFqmjvIzpbvUMHulmvwjGcucA(customControllerId);
			}

			// Token: 0x0600140A RID: 5130 RVA: 0x000208C5 File Offset: 0x0001EAC5
			public CustomController[] GetCustomControllers()
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<CustomController>.array;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.wDSJqFuFGRrVPgZlXZTjQjuCBKtC();
			}

			// Token: 0x0600140B RID: 5131 RVA: 0x000208DE File Offset: 0x0001EADE
			public string[] GetCustomControllerNames()
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<string>.array;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.guWBOQAGwvzQGfNMPihSGmUkqVadA();
			}

			// Token: 0x0600140C RID: 5132 RVA: 0x000208F7 File Offset: 0x0001EAF7
			public bool IsCustomControllerAssigned(CustomController customController)
			{
				return ReInput.CheckInitialized() && ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.jNIdsozpuEGmBpastIgiBRcomJbm(customController);
			}

			// Token: 0x0600140D RID: 5133 RVA: 0x0002090D File Offset: 0x0001EB0D
			public bool IsCustomControllerAssigned(int customControllerId)
			{
				return ReInput.CheckInitialized() && ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.jNIdsozpuEGmBpastIgiBRcomJbm(customControllerId);
			}

			// Token: 0x0600140E RID: 5134 RVA: 0x00020923 File Offset: 0x0001EB23
			public bool IsCustomControllerAssignedToPlayer(int customControllerId, int playerId)
			{
				return ReInput.CheckInitialized() && ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.ajyuqIAWOOvqPwAUhmGdPuvfErWW(customControllerId, playerId);
			}

			// Token: 0x0600140F RID: 5135 RVA: 0x0002093A File Offset: 0x0001EB3A
			public void RemoveCustomControllerFromAllPlayers(CustomController customController, bool includeSystemPlayer = true)
			{
				if (!ReInput.CheckInitialized())
				{
					return;
				}
				ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.PKGMROJCFIMnvFrUMhZqSbNfezWs(customController, includeSystemPlayer);
			}

			// Token: 0x06001410 RID: 5136 RVA: 0x00020950 File Offset: 0x0001EB50
			public void RemoveCustomControllerFromAllPlayers(int customControllerId, bool includeSystemPlayer = true)
			{
				if (!ReInput.CheckInitialized())
				{
					return;
				}
				ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.PKGMROJCFIMnvFrUMhZqSbNfezWs(customControllerId, includeSystemPlayer);
			}

			// Token: 0x06001411 RID: 5137 RVA: 0x00020966 File Offset: 0x0001EB66
			public CustomController CreateCustomController(int sourceControllerId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.iVWctTldefefEyMgfQbAFrzOguLn(sourceControllerId);
			}

			// Token: 0x06001412 RID: 5138 RVA: 0x00072278 File Offset: 0x00070478
			public CustomController CreateCustomController(int sourceControllerId, string tag)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				CustomController customController = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.iVWctTldefefEyMgfQbAFrzOguLn(sourceControllerId);
				if (customController == null)
				{
					return null;
				}
				customController.tag = tag;
				return customController;
			}

			// Token: 0x06001413 RID: 5139 RVA: 0x0002097C File Offset: 0x0001EB7C
			public bool DestroyCustomController(CustomController customController)
			{
				if (!ReInput.CheckInitialized())
				{
					return false;
				}
				if (customController == null)
				{
					return false;
				}
				this.RemoveCustomControllerFromAllPlayers(customController, true);
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.gspnnPNSXbkTAmqDlfFLTzVGohzM(customController);
			}

			// Token: 0x06001414 RID: 5140 RVA: 0x0002099F File Offset: 0x0001EB9F
			public CustomController GetFirstCustomControllerWithSourceId(int sourceId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.nObJFBBaUnnFGhmQvZNHASofVJtD(sourceId);
			}

			// Token: 0x06001415 RID: 5141 RVA: 0x000209B5 File Offset: 0x0001EBB5
			public CustomController GetFirstCustomControllerWithTag(string tag)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.iqfUvrkPPnGDgUrREyFUovaqWElJ(tag);
			}

			// Token: 0x06001416 RID: 5142 RVA: 0x000209CB File Offset: 0x0001EBCB
			public IEnumerable<CustomController> CustomControllersWithSourceId(int sourceId)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<CustomController>.EmptyReadOnlyIListT;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.jWvyXzJsYOJvelUDnnnVzkWWAJKGA(sourceId);
			}

			// Token: 0x06001417 RID: 5143 RVA: 0x000209E5 File Offset: 0x0001EBE5
			public IEnumerable<CustomController> CustomControllersWithTag(string tag)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<CustomController>.EmptyReadOnlyIListT;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.RMMiKjqwPkvvBBOfKcDhrMGzkuuH(tag);
			}

			// Token: 0x06001418 RID: 5144 RVA: 0x000209FF File Offset: 0x0001EBFF
			public IList<TInterface> GetControllerTemplates<TInterface>() where TInterface : IControllerTemplate
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<TInterface>.EmptyReadOnlyIListT;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.lVAuxYaHyfSzvhUkdUWzvIQBNAMd<TInterface>();
			}

			// Token: 0x06001419 RID: 5145 RVA: 0x00020A18 File Offset: 0x0001EC18
			public Controller GetLastActiveController()
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.oJArOzstQdPTiUOhYFZGPKnrooZh();
			}

			// Token: 0x0600141A RID: 5146 RVA: 0x00020A2D File Offset: 0x0001EC2D
			public Controller GetLastActiveController(ControllerType controllerType)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.oJArOzstQdPTiUOhYFZGPKnrooZh(controllerType);
			}

			// Token: 0x0600141B RID: 5147 RVA: 0x000722A8 File Offset: 0x000704A8
			public T GetLastActiveController<T>() where T : Controller
			{
				if (!ReInput.CheckInitialized())
				{
					return default(T);
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.oJArOzstQdPTiUOhYFZGPKnrooZh<T>();
			}

			// Token: 0x0600141C RID: 5148 RVA: 0x00020A43 File Offset: 0x0001EC43
			public ControllerType GetLastActiveControllerType()
			{
				if (!ReInput.CheckInitialized())
				{
					return ControllerType.Keyboard;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.sflFlIKIGzMVMAMsQYKjCngZroriA();
			}

			// Token: 0x0600141D RID: 5149 RVA: 0x00020A58 File Offset: 0x0001EC58
			public void AddLastActiveControllerChangedDelegate(ActiveControllerChangedDelegate callback)
			{
				if (!ReInput.CheckInitialized())
				{
					return;
				}
				ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.yqPlEUJmqHJxdCajCGPHBjPfqiVN(callback);
			}

			// Token: 0x0600141E RID: 5150 RVA: 0x00020A6D File Offset: 0x0001EC6D
			public void AddLastActiveControllerChangedDelegate(ActiveControllerChangedDelegate callback, ControllerType controllerType)
			{
				if (!ReInput.CheckInitialized())
				{
					return;
				}
				ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.yqPlEUJmqHJxdCajCGPHBjPfqiVN(callback, controllerType);
			}

			// Token: 0x0600141F RID: 5151 RVA: 0x00020A83 File Offset: 0x0001EC83
			public void RemoveLastActiveControllerChangedDelegate(ActiveControllerChangedDelegate callback)
			{
				if (!ReInput.CheckInitialized())
				{
					return;
				}
				ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.wsoQuPtgcJyYWbLiKiRMPNnQiaio(callback);
			}

			// Token: 0x06001420 RID: 5152 RVA: 0x00020A98 File Offset: 0x0001EC98
			public void RemoveLastActiveControllerChangedDelegate(ActiveControllerChangedDelegate callback, ControllerType controllerType)
			{
				if (!ReInput.CheckInitialized())
				{
					return;
				}
				ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.BYMYdKZuEPbvLFMBJbJfkTcfqZyXA(callback, controllerType);
			}

			// Token: 0x06001421 RID: 5153 RVA: 0x00020AAE File Offset: 0x0001ECAE
			public void ClearLastActiveControllerChangedDelegates()
			{
				if (!ReInput.CheckInitialized())
				{
					return;
				}
				ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.HysGtQfXXsaUdojGCZdmfUgtcFJT();
			}

			// Token: 0x06001422 RID: 5154 RVA: 0x00020AC2 File Offset: 0x0001ECC2
			public bool GetAnyButton()
			{
				return ReInput.CheckInitialized() && ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.YTcfqJBBigBoJKMokNVopWzWOPvx();
			}

			// Token: 0x06001423 RID: 5155 RVA: 0x00020AD7 File Offset: 0x0001ECD7
			public bool GetAnyButton(ControllerType controllerType)
			{
				return ReInput.CheckInitialized() && ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.YTcfqJBBigBoJKMokNVopWzWOPvx(controllerType);
			}

			// Token: 0x06001424 RID: 5156 RVA: 0x00020AED File Offset: 0x0001ECED
			public bool GetAnyButtonDown()
			{
				return ReInput.CheckInitialized() && ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.IHvaHaltLNMngJhSMzFsDlvngRACA();
			}

			// Token: 0x06001425 RID: 5157 RVA: 0x00020B02 File Offset: 0x0001ED02
			public bool GetAnyButtonDown(ControllerType controllerType)
			{
				return ReInput.CheckInitialized() && ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.IHvaHaltLNMngJhSMzFsDlvngRACA(controllerType);
			}

			// Token: 0x06001426 RID: 5158 RVA: 0x00020B18 File Offset: 0x0001ED18
			public bool GetAnyButtonUp()
			{
				return ReInput.CheckInitialized() && ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.oewDqZGoqaCrBhDIPZVmuGEHTGR();
			}

			// Token: 0x06001427 RID: 5159 RVA: 0x00020B2D File Offset: 0x0001ED2D
			public bool GetAnyButtonUp(ControllerType controllerType)
			{
				return ReInput.CheckInitialized() && ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.oewDqZGoqaCrBhDIPZVmuGEHTGR(controllerType);
			}

			// Token: 0x06001428 RID: 5160 RVA: 0x00020B43 File Offset: 0x0001ED43
			public bool GetAnyButtonChanged()
			{
				return ReInput.CheckInitialized() && ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.rKmZWnMmgBnIbwThAVPcqXQKfqAY();
			}

			// Token: 0x06001429 RID: 5161 RVA: 0x00020B58 File Offset: 0x0001ED58
			public bool GetAnyButtonChanged(ControllerType controllerType)
			{
				return ReInput.CheckInitialized() && ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.rKmZWnMmgBnIbwThAVPcqXQKfqAY(controllerType);
			}

			// Token: 0x0600142A RID: 5162 RVA: 0x00020B6E File Offset: 0x0001ED6E
			public bool GetAnyButtonPrev()
			{
				return ReInput.CheckInitialized() && ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.quupTjAeuueFNJBgBlTHSFcVolNU();
			}

			// Token: 0x0600142B RID: 5163 RVA: 0x00020B83 File Offset: 0x0001ED83
			public bool GetAnyButtonPrev(ControllerType controllerType)
			{
				return ReInput.CheckInitialized() && ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.quupTjAeuueFNJBgBlTHSFcVolNU(controllerType);
			}

			// Token: 0x0600142C RID: 5164 RVA: 0x00020B99 File Offset: 0x0001ED99
			public bool AutoAssignJoystick(Joystick joystick)
			{
				if (!ReInput.CheckInitialized())
				{
					return false;
				}
				if (joystick == null)
				{
					return false;
				}
				if (this.IsJoystickAssigned(joystick))
				{
					return true;
				}
				ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.NTofOPfSgUFdOmnfjxYpZkQjtlVp(joystick);
				return this.IsJoystickAssigned(joystick);
			}

			// Token: 0x0600142D RID: 5165 RVA: 0x000722D0 File Offset: 0x000704D0
			public void AutoAssignJoysticks()
			{
				if (!ReInput.CheckInitialized())
				{
					return;
				}
				int joystickCount = this.joystickCount;
				IList<Joystick> joysticks = this.Joysticks;
				for (int i = 0; i < joystickCount; i++)
				{
					this.AutoAssignJoystick(joysticks[i]);
				}
			}

			// Token: 0x04000B82 RID: 2946
			private static ReInput.ControllerHelper GQXoVoJbibYkPJBGOGJRdCpKtITH;

			// Token: 0x04000B83 RID: 2947
			public readonly ReInput.ControllerHelper.PollingHelper polling = ReInput.ControllerHelper.PollingHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD;

			// Token: 0x04000B84 RID: 2948
			public readonly ReInput.ControllerHelper.ConflictCheckingHelper conflictChecking = ReInput.ControllerHelper.ConflictCheckingHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD;

			// Token: 0x02000195 RID: 405
			[Browsable(false)]
			[EditorBrowsable(1)]
			public sealed class PollingHelper : CodeHelper
			{
				// Token: 0x170004A7 RID: 1191
				// (get) Token: 0x0600142E RID: 5166 RVA: 0x00020BC6 File Offset: 0x0001EDC6
				internal static ReInput.ControllerHelper.PollingHelper lIHBRWHYgHlZKFpIjrpbJIcctKUD
				{
					get
					{
						ReInput.ControllerHelper.PollingHelper pollingHelper;
						if ((pollingHelper = ReInput.ControllerHelper.PollingHelper.GQXoVoJbibYkPJBGOGJRdCpKtITH) == null)
						{
							pollingHelper = (ReInput.ControllerHelper.PollingHelper.GQXoVoJbibYkPJBGOGJRdCpKtITH = new ReInput.ControllerHelper.PollingHelper());
						}
						return pollingHelper;
					}
				}

				// Token: 0x0600142F RID: 5167 RVA: 0x00020BDC File Offset: 0x0001EDDC
				private PollingHelper()
				{
				}

				// Token: 0x06001430 RID: 5168 RVA: 0x00072310 File Offset: 0x00070510
				public ControllerPollingInfo PollAllControllersForFirstElement()
				{
					if (!ReInput.CheckInitialized())
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					ControllerPollingInfo controllerPollingInfo = this.LZBAJogZmyDgBWjTgmIbUjAYwqmMA();
					if (controllerPollingInfo.success)
					{
						return controllerPollingInfo;
					}
					controllerPollingInfo = this.nHxlmoQxnNjxsMoNgkoEfsXmAsyd();
					if (controllerPollingInfo.success)
					{
						return controllerPollingInfo;
					}
					controllerPollingInfo = this.PBCINsIPqQtssXCmcuybZrvAPNyg();
					if (controllerPollingInfo.success)
					{
						return controllerPollingInfo;
					}
					controllerPollingInfo = this.UEMWPwjYmDNCZdfzoQArLjuhpQrO();
					if (controllerPollingInfo.success)
					{
						return controllerPollingInfo;
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x06001431 RID: 5169 RVA: 0x00072378 File Offset: 0x00070578
				public ControllerPollingInfo PollAllControllersForFirstElementDown()
				{
					if (!ReInput.CheckInitialized())
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					ControllerPollingInfo controllerPollingInfo = this.TXVQUTTjhSbgYeFJiVXsTyWoAnxl();
					if (controllerPollingInfo.success)
					{
						return controllerPollingInfo;
					}
					controllerPollingInfo = this.OPJgbUFkkIouOzbdxPPfcCpbVJCmc();
					if (controllerPollingInfo.success)
					{
						return controllerPollingInfo;
					}
					controllerPollingInfo = this.ErZGKgFCOMmBdEexukLDBtaVTMxx();
					if (controllerPollingInfo.success)
					{
						return controllerPollingInfo;
					}
					controllerPollingInfo = this.hcxGyGvDOLdxoaOayARvYgLprslpA();
					if (controllerPollingInfo.success)
					{
						return controllerPollingInfo;
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x06001432 RID: 5170 RVA: 0x000723E0 File Offset: 0x000705E0
				public ControllerPollingInfo PollAllControllersForFirstButton()
				{
					if (!ReInput.CheckInitialized())
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					ControllerPollingInfo controllerPollingInfo = this.ldeCLCAumvTJZIbCkjlhDelwnidCb();
					if (controllerPollingInfo.success)
					{
						return controllerPollingInfo;
					}
					controllerPollingInfo = this.nHxlmoQxnNjxsMoNgkoEfsXmAsyd();
					if (controllerPollingInfo.success)
					{
						return controllerPollingInfo;
					}
					controllerPollingInfo = this.UwfUVBjlDoCFdeeonfWEBmWoncSTA();
					if (controllerPollingInfo.success)
					{
						return controllerPollingInfo;
					}
					controllerPollingInfo = this.PVohIUefETcHByNLWpMEQkfgNNCO();
					if (controllerPollingInfo.success)
					{
						return controllerPollingInfo;
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x06001433 RID: 5171 RVA: 0x00072448 File Offset: 0x00070648
				public ControllerPollingInfo PollAllControllersForFirstButtonDown()
				{
					if (!ReInput.CheckInitialized())
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					ControllerPollingInfo controllerPollingInfo = this.xydHkvCQLOQKNyUIZrbQPvzDgtrS();
					if (controllerPollingInfo.success)
					{
						return controllerPollingInfo;
					}
					controllerPollingInfo = this.OPJgbUFkkIouOzbdxPPfcCpbVJCmc();
					if (controllerPollingInfo.success)
					{
						return controllerPollingInfo;
					}
					controllerPollingInfo = this.qKhbeyWKFfhvdXuzvYgMFiZQjXTT();
					if (controllerPollingInfo.success)
					{
						return controllerPollingInfo;
					}
					controllerPollingInfo = this.hgmeGgHqFUPEvkLowXVZJRSewbuLA();
					if (controllerPollingInfo.success)
					{
						return controllerPollingInfo;
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x06001434 RID: 5172 RVA: 0x000724B0 File Offset: 0x000706B0
				public ControllerPollingInfo PollAllControllersForFirstAxis()
				{
					if (!ReInput.CheckInitialized())
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					ControllerPollingInfo controllerPollingInfo = this.gKGUgEtTbHnrbAkHLJkRdwECmxcw();
					if (controllerPollingInfo.success)
					{
						return controllerPollingInfo;
					}
					controllerPollingInfo = ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					if (controllerPollingInfo.success)
					{
						return controllerPollingInfo;
					}
					controllerPollingInfo = this.OeFGxIzaWtsGZbDpTrlEnOiludjr();
					if (controllerPollingInfo.success)
					{
						return controllerPollingInfo;
					}
					controllerPollingInfo = this.ExepLqhmLJOuwohPGmkcNtIZruxk();
					if (controllerPollingInfo.success)
					{
						return controllerPollingInfo;
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x06001435 RID: 5173 RVA: 0x00072518 File Offset: 0x00070718
				public ControllerPollingInfo PollAllControllersOfTypeForFirstElement(ControllerType controllerType)
				{
					if (!ReInput.CheckInitialized())
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.nHxlmoQxnNjxsMoNgkoEfsXmAsyd();
					case ControllerType.Mouse:
						return this.PBCINsIPqQtssXCmcuybZrvAPNyg();
					case ControllerType.Joystick:
						return this.LZBAJogZmyDgBWjTgmIbUjAYwqmMA();
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.UEMWPwjYmDNCZdfzoQArLjuhpQrO();
					}
				}

				// Token: 0x06001436 RID: 5174 RVA: 0x0007256C File Offset: 0x0007076C
				public ControllerPollingInfo PollAllControllersOfTypeForFirstElementDown(ControllerType controllerType)
				{
					if (!ReInput.CheckInitialized())
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.OPJgbUFkkIouOzbdxPPfcCpbVJCmc();
					case ControllerType.Mouse:
						return this.ErZGKgFCOMmBdEexukLDBtaVTMxx();
					case ControllerType.Joystick:
						return this.TXVQUTTjhSbgYeFJiVXsTyWoAnxl();
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.hcxGyGvDOLdxoaOayARvYgLprslpA();
					}
				}

				// Token: 0x06001437 RID: 5175 RVA: 0x000725C0 File Offset: 0x000707C0
				public ControllerPollingInfo PollAllControllersOfTypeForFirstButton(ControllerType controllerType)
				{
					if (!ReInput.CheckInitialized())
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.nHxlmoQxnNjxsMoNgkoEfsXmAsyd();
					case ControllerType.Mouse:
						return this.UwfUVBjlDoCFdeeonfWEBmWoncSTA();
					case ControllerType.Joystick:
						return this.ldeCLCAumvTJZIbCkjlhDelwnidCb();
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.PVohIUefETcHByNLWpMEQkfgNNCO();
					}
				}

				// Token: 0x06001438 RID: 5176 RVA: 0x00072614 File Offset: 0x00070814
				public ControllerPollingInfo PollAllControllersOfTypeForFirstButtonDown(ControllerType controllerType)
				{
					if (!ReInput.CheckInitialized())
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.OPJgbUFkkIouOzbdxPPfcCpbVJCmc();
					case ControllerType.Mouse:
						return this.qKhbeyWKFfhvdXuzvYgMFiZQjXTT();
					case ControllerType.Joystick:
						return this.xydHkvCQLOQKNyUIZrbQPvzDgtrS();
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.hgmeGgHqFUPEvkLowXVZJRSewbuLA();
					}
				}

				// Token: 0x06001439 RID: 5177 RVA: 0x00072668 File Offset: 0x00070868
				public ControllerPollingInfo PollAllControllersOfTypeForFirstAxis(ControllerType controllerType)
				{
					if (!ReInput.CheckInitialized())
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					case ControllerType.Mouse:
						return this.OeFGxIzaWtsGZbDpTrlEnOiludjr();
					case ControllerType.Joystick:
						return this.gKGUgEtTbHnrbAkHLJkRdwECmxcw();
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.ExepLqhmLJOuwohPGmkcNtIZruxk();
					}
				}

				// Token: 0x0600143A RID: 5178 RVA: 0x000726BC File Offset: 0x000708BC
				public ControllerPollingInfo PollControllerForFirstElement(ControllerType controllerType, int controllerId)
				{
					if (!ReInput.CheckInitialized())
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.nHxlmoQxnNjxsMoNgkoEfsXmAsyd();
					case ControllerType.Mouse:
						return this.PBCINsIPqQtssXCmcuybZrvAPNyg();
					case ControllerType.Joystick:
						return this.ZnHOqoyPDRubkohyTyrCcySmqBTM(controllerId);
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.AMRqtfxrHuclzjacJAsriVfmjpJHA(controllerId);
					}
				}

				// Token: 0x0600143B RID: 5179 RVA: 0x00072714 File Offset: 0x00070914
				public ControllerPollingInfo PollControllerForFirstElementDown(ControllerType controllerType, int controllerId)
				{
					if (!ReInput.CheckInitialized())
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.OPJgbUFkkIouOzbdxPPfcCpbVJCmc();
					case ControllerType.Mouse:
						return this.ErZGKgFCOMmBdEexukLDBtaVTMxx();
					case ControllerType.Joystick:
						return this.XgnAHagsKPcxNcMWgeILRMqKSlgWb(controllerId);
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.ecnrXobQcZhjURltUtxTOHkBSAEp(controllerId);
					}
				}

				// Token: 0x0600143C RID: 5180 RVA: 0x0007276C File Offset: 0x0007096C
				public ControllerPollingInfo PollControllerForFirstButton(ControllerType controllerType, int controllerId)
				{
					if (!ReInput.CheckInitialized())
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.nHxlmoQxnNjxsMoNgkoEfsXmAsyd();
					case ControllerType.Mouse:
						return this.UwfUVBjlDoCFdeeonfWEBmWoncSTA();
					case ControllerType.Joystick:
						return this.pIsdyniklyXirDwOlrDvPVMaZMUAA(controllerId);
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.fDGSzeCBVfUwzpfIbSFLoIDBZIrp(controllerId);
					}
				}

				// Token: 0x0600143D RID: 5181 RVA: 0x000727C4 File Offset: 0x000709C4
				public ControllerPollingInfo PollControllerForFirstButtonDown(ControllerType controllerType, int controllerId)
				{
					if (!ReInput.CheckInitialized())
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.OPJgbUFkkIouOzbdxPPfcCpbVJCmc();
					case ControllerType.Mouse:
						return this.qKhbeyWKFfhvdXuzvYgMFiZQjXTT();
					case ControllerType.Joystick:
						return this.lyrUddiGGMlPFKMhvLsmvatYbtUB(controllerId);
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.kSfWlNZhJVFNbYwIUPjJsCXBhdom(controllerId);
					}
				}

				// Token: 0x0600143E RID: 5182 RVA: 0x0007281C File Offset: 0x00070A1C
				public ControllerPollingInfo PollControllerForFirstAxis(ControllerType controllerType, int controllerId)
				{
					if (!ReInput.CheckInitialized())
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					case ControllerType.Mouse:
						return this.OeFGxIzaWtsGZbDpTrlEnOiludjr();
					case ControllerType.Joystick:
						return this.YEPYtXQSjctpTZFOXtckcsHYGznb(controllerId);
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.WrDkwcqYmriCyxXsfRnCbFoaDjlCA(controllerId);
					}
				}

				// Token: 0x0600143F RID: 5183 RVA: 0x00020BE4 File Offset: 0x0001EDE4
				public IEnumerable<ControllerPollingInfo> PollAllControllersForAllElements()
				{
					if (!ReInput.CheckInitialized())
					{
						yield break;
					}
					foreach (ControllerPollingInfo controllerPollingInfo in this.wLsPBjcLydDahGTazOLEERAdJLqNb())
					{
						yield return controllerPollingInfo;
					}
					IEnumerator<ControllerPollingInfo> enumerator = null;
					foreach (ControllerPollingInfo controllerPollingInfo2 in this.QecAfrhOYgGApkTJjaxmqoywfyJfA())
					{
						yield return controllerPollingInfo2;
					}
					enumerator = null;
					foreach (ControllerPollingInfo controllerPollingInfo3 in this.nlxDkExvBWtxFDinLtWyEaiFWBGT())
					{
						yield return controllerPollingInfo3;
					}
					enumerator = null;
					foreach (ControllerPollingInfo controllerPollingInfo4 in this.LGSgdmJOjlkjuUIhqJlJlvefOAwHA())
					{
						yield return controllerPollingInfo4;
					}
					enumerator = null;
					yield break;
					yield break;
				}

				// Token: 0x06001440 RID: 5184 RVA: 0x00020BF4 File Offset: 0x0001EDF4
				public IEnumerable<ControllerPollingInfo> PollAllControllersForAllElementsDown()
				{
					if (!ReInput.CheckInitialized())
					{
						yield break;
					}
					foreach (ControllerPollingInfo controllerPollingInfo in this.XxVgnOtCcukjDiCjRvTmaappHJgW())
					{
						yield return controllerPollingInfo;
					}
					IEnumerator<ControllerPollingInfo> enumerator = null;
					foreach (ControllerPollingInfo controllerPollingInfo2 in this.aogLQeznpUryFSNZAUYxHlyOXGE())
					{
						yield return controllerPollingInfo2;
					}
					enumerator = null;
					foreach (ControllerPollingInfo controllerPollingInfo3 in this.dXvfjoDuVZriDgMBQPudZVHCzEdh())
					{
						yield return controllerPollingInfo3;
					}
					enumerator = null;
					foreach (ControllerPollingInfo controllerPollingInfo4 in this.bJnqPtrOqJjWDMswNJeWOyZUhqFX())
					{
						yield return controllerPollingInfo4;
					}
					enumerator = null;
					yield break;
					yield break;
				}

				// Token: 0x06001441 RID: 5185 RVA: 0x00020C04 File Offset: 0x0001EE04
				public IEnumerable<ControllerPollingInfo> PollAllControllersForAllButtons()
				{
					if (!ReInput.CheckInitialized())
					{
						yield break;
					}
					foreach (ControllerPollingInfo controllerPollingInfo in this.nFTxWIpWBEiyBYgNxQbXPjPMGqxiA())
					{
						yield return controllerPollingInfo;
					}
					IEnumerator<ControllerPollingInfo> enumerator = null;
					foreach (ControllerPollingInfo controllerPollingInfo2 in this.QecAfrhOYgGApkTJjaxmqoywfyJfA())
					{
						yield return controllerPollingInfo2;
					}
					enumerator = null;
					foreach (ControllerPollingInfo controllerPollingInfo3 in this.YyLHhEpcwQEYZuAAxCgSLGbDlBjS())
					{
						yield return controllerPollingInfo3;
					}
					enumerator = null;
					foreach (ControllerPollingInfo controllerPollingInfo4 in this.gJNPHeLHRqaZDPKIyKoaxlCYqalN())
					{
						yield return controllerPollingInfo4;
					}
					enumerator = null;
					yield break;
					yield break;
				}

				// Token: 0x06001442 RID: 5186 RVA: 0x00020C14 File Offset: 0x0001EE14
				public IEnumerable<ControllerPollingInfo> PollAllControllersForAllButtonsDown()
				{
					if (!ReInput.CheckInitialized())
					{
						yield break;
					}
					foreach (ControllerPollingInfo controllerPollingInfo in this.WELznciLQSMblVrxDhqJLFgGyEcJ())
					{
						yield return controllerPollingInfo;
					}
					IEnumerator<ControllerPollingInfo> enumerator = null;
					foreach (ControllerPollingInfo controllerPollingInfo2 in this.aogLQeznpUryFSNZAUYxHlyOXGE())
					{
						yield return controllerPollingInfo2;
					}
					enumerator = null;
					foreach (ControllerPollingInfo controllerPollingInfo3 in this.gUAKZyQYRCAegZlKyVTqyNLpvxMu())
					{
						yield return controllerPollingInfo3;
					}
					enumerator = null;
					foreach (ControllerPollingInfo controllerPollingInfo4 in this.AJDtwVckJiKnjjaPaLvaWoCssEuR())
					{
						yield return controllerPollingInfo4;
					}
					enumerator = null;
					yield break;
					yield break;
				}

				// Token: 0x06001443 RID: 5187 RVA: 0x00020C24 File Offset: 0x0001EE24
				public IEnumerable<ControllerPollingInfo> PollAllControllersForAllAxes()
				{
					if (!ReInput.CheckInitialized())
					{
						yield break;
					}
					foreach (ControllerPollingInfo controllerPollingInfo in this.kHhNjvQeqEWRaNcrKuhDolnRdauF())
					{
						yield return controllerPollingInfo;
					}
					IEnumerator<ControllerPollingInfo> enumerator = null;
					foreach (ControllerPollingInfo controllerPollingInfo2 in this.abXCpEeyajkUatEIMRrWuyzifpdmA())
					{
						yield return controllerPollingInfo2;
					}
					enumerator = null;
					foreach (ControllerPollingInfo controllerPollingInfo3 in this.IWGQAxGINjHAncfwJYlKspNOrtzhA())
					{
						yield return controllerPollingInfo3;
					}
					enumerator = null;
					yield break;
					yield break;
				}

				// Token: 0x06001444 RID: 5188 RVA: 0x00072874 File Offset: 0x00070A74
				public IEnumerable<ControllerPollingInfo> PollControllerForAllElements(ControllerType controllerType, int controllerId)
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.QecAfrhOYgGApkTJjaxmqoywfyJfA();
					case ControllerType.Mouse:
						return this.nlxDkExvBWtxFDinLtWyEaiFWBGT();
					case ControllerType.Joystick:
						return this.jzllOuuYLmhFFOsCoHwTYxakWaZr(controllerId);
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.OyhNIGLNsVAAKMUuOayhjXxrIEvV(controllerId);
					}
				}

				// Token: 0x06001445 RID: 5189 RVA: 0x000728CC File Offset: 0x00070ACC
				public IEnumerable<ControllerPollingInfo> PollControllerForAllElementsDown(ControllerType controllerType, int controllerId)
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.aogLQeznpUryFSNZAUYxHlyOXGE();
					case ControllerType.Mouse:
						return this.dXvfjoDuVZriDgMBQPudZVHCzEdh();
					case ControllerType.Joystick:
						return this.rPudVilkDLGuvQiccXSibOggWizx(controllerId);
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.rHVfHvHgjShyXwsSZPcHDwWXOPBqA(controllerId);
					}
				}

				// Token: 0x06001446 RID: 5190 RVA: 0x00072924 File Offset: 0x00070B24
				public IEnumerable<ControllerPollingInfo> PollControllerForAllButtons(ControllerType controllerType, int controllerId)
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.QecAfrhOYgGApkTJjaxmqoywfyJfA();
					case ControllerType.Mouse:
						return this.YyLHhEpcwQEYZuAAxCgSLGbDlBjS();
					case ControllerType.Joystick:
						return this.RdQIrVhAUUkjBooNxTpKalkEMzZW(controllerId);
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.mOobaUaSRlaRaAlVdjobxlRgMzGTb(controllerId);
					}
				}

				// Token: 0x06001447 RID: 5191 RVA: 0x0007297C File Offset: 0x00070B7C
				public IEnumerable<ControllerPollingInfo> PollControllerForAllButtonsDown(ControllerType controllerType, int controllerId)
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return this.aogLQeznpUryFSNZAUYxHlyOXGE();
					case ControllerType.Mouse:
						return this.gUAKZyQYRCAegZlKyVTqyNLpvxMu();
					case ControllerType.Joystick:
						return this.cBiElPoeqnAEspyjASqGajMZaHyB(controllerId);
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.upcpOCqCDmTZPKbFgAGOcoRHxHpY(controllerId);
					}
				}

				// Token: 0x06001448 RID: 5192 RVA: 0x000729D4 File Offset: 0x00070BD4
				public IEnumerable<ControllerPollingInfo> PollControllerForAllAxes(ControllerType controllerType, int controllerId)
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<ControllerPollingInfo>.EmptyReadOnlyIListT;
					}
					switch (controllerType)
					{
					case ControllerType.Keyboard:
						return new List<ControllerPollingInfo>();
					case ControllerType.Mouse:
						return this.abXCpEeyajkUatEIMRrWuyzifpdmA();
					case ControllerType.Joystick:
						return this.mEfIpajPDUzuZmVPBiKAGYAUsqYpA(controllerId);
					default:
						if (controllerType != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.ndFhPwQpWzgYvDsgAxbKwzTLVpSNA(controllerId);
					}
				}

				// Token: 0x06001449 RID: 5193 RVA: 0x00072A2C File Offset: 0x00070C2C
				private ControllerPollingInfo LZBAJogZmyDgBWjTgmIbUjAYwqmMA()
				{
					IList<Joystick> list = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.KzsxSebUcCAUbHhhqdXZLkaPIRsE;
					for (int i = 0; i < list.Count; i++)
					{
						ControllerPollingInfo controllerPollingInfo = list[i].PollForFirstElement();
						if (controllerPollingInfo.success)
						{
							return controllerPollingInfo;
						}
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x0600144A RID: 5194 RVA: 0x00072A74 File Offset: 0x00070C74
				private ControllerPollingInfo TXVQUTTjhSbgYeFJiVXsTyWoAnxl()
				{
					IList<Joystick> list = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.KzsxSebUcCAUbHhhqdXZLkaPIRsE;
					for (int i = 0; i < list.Count; i++)
					{
						ControllerPollingInfo controllerPollingInfo = list[i].PollForFirstElementDown();
						if (controllerPollingInfo.success)
						{
							return controllerPollingInfo;
						}
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x0600144B RID: 5195 RVA: 0x00072ABC File Offset: 0x00070CBC
				private ControllerPollingInfo ldeCLCAumvTJZIbCkjlhDelwnidCb()
				{
					IList<Joystick> list = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.KzsxSebUcCAUbHhhqdXZLkaPIRsE;
					for (int i = 0; i < list.Count; i++)
					{
						ControllerPollingInfo controllerPollingInfo = list[i].PollForFirstButton();
						if (controllerPollingInfo.success)
						{
							return controllerPollingInfo;
						}
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x0600144C RID: 5196 RVA: 0x00072B04 File Offset: 0x00070D04
				private ControllerPollingInfo xydHkvCQLOQKNyUIZrbQPvzDgtrS()
				{
					IList<Joystick> list = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.KzsxSebUcCAUbHhhqdXZLkaPIRsE;
					for (int i = 0; i < list.Count; i++)
					{
						ControllerPollingInfo controllerPollingInfo = list[i].PollForFirstButtonDown();
						if (controllerPollingInfo.success)
						{
							return controllerPollingInfo;
						}
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x0600144D RID: 5197 RVA: 0x00072B4C File Offset: 0x00070D4C
				private ControllerPollingInfo gKGUgEtTbHnrbAkHLJkRdwECmxcw()
				{
					IList<Joystick> list = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.KzsxSebUcCAUbHhhqdXZLkaPIRsE;
					for (int i = 0; i < list.Count; i++)
					{
						ControllerPollingInfo controllerPollingInfo = list[i].PollForFirstAxis();
						if (controllerPollingInfo.success)
						{
							return controllerPollingInfo;
						}
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x0600144E RID: 5198 RVA: 0x00072B94 File Offset: 0x00070D94
				private ControllerPollingInfo ZnHOqoyPDRubkohyTyrCcySmqBTM(int A_1)
				{
					Joystick joystick = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.GetJoystick(A_1);
					if (joystick == null)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					return joystick.PollForFirstElement();
				}

				// Token: 0x0600144F RID: 5199 RVA: 0x00072BBC File Offset: 0x00070DBC
				private ControllerPollingInfo XgnAHagsKPcxNcMWgeILRMqKSlgWb(int A_1)
				{
					Joystick joystick = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.GetJoystick(A_1);
					if (joystick == null)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					return joystick.PollForFirstElementDown();
				}

				// Token: 0x06001450 RID: 5200 RVA: 0x00072BE4 File Offset: 0x00070DE4
				private ControllerPollingInfo pIsdyniklyXirDwOlrDvPVMaZMUAA(int A_1)
				{
					Joystick joystick = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.GetJoystick(A_1);
					if (joystick == null)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					return joystick.PollForFirstButton();
				}

				// Token: 0x06001451 RID: 5201 RVA: 0x00072C0C File Offset: 0x00070E0C
				private ControllerPollingInfo lyrUddiGGMlPFKMhvLsmvatYbtUB(int A_1)
				{
					Joystick joystick = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.GetJoystick(A_1);
					if (joystick == null)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					return joystick.PollForFirstButtonDown();
				}

				// Token: 0x06001452 RID: 5202 RVA: 0x00072C34 File Offset: 0x00070E34
				private ControllerPollingInfo YEPYtXQSjctpTZFOXtckcsHYGznb(int A_1)
				{
					Joystick joystick = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.GetJoystick(A_1);
					if (joystick == null)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					return joystick.PollForFirstAxis();
				}

				// Token: 0x06001453 RID: 5203 RVA: 0x00020C34 File Offset: 0x0001EE34
				private ControllerPollingInfo nHxlmoQxnNjxsMoNgkoEfsXmAsyd()
				{
					return ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.Keyboard.PollForFirstKey();
				}

				// Token: 0x06001454 RID: 5204 RVA: 0x00020C45 File Offset: 0x0001EE45
				private ControllerPollingInfo OPJgbUFkkIouOzbdxPPfcCpbVJCmc()
				{
					return ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.Keyboard.PollForFirstKeyDown();
				}

				// Token: 0x06001455 RID: 5205 RVA: 0x00020C56 File Offset: 0x0001EE56
				private ControllerPollingInfo PBCINsIPqQtssXCmcuybZrvAPNyg()
				{
					return ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.Mouse.PollForFirstElement();
				}

				// Token: 0x06001456 RID: 5206 RVA: 0x00020C67 File Offset: 0x0001EE67
				private ControllerPollingInfo ErZGKgFCOMmBdEexukLDBtaVTMxx()
				{
					return ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.Mouse.PollForFirstElementDown();
				}

				// Token: 0x06001457 RID: 5207 RVA: 0x00020C78 File Offset: 0x0001EE78
				private ControllerPollingInfo UwfUVBjlDoCFdeeonfWEBmWoncSTA()
				{
					return ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.Mouse.PollForFirstButton();
				}

				// Token: 0x06001458 RID: 5208 RVA: 0x00020C89 File Offset: 0x0001EE89
				private ControllerPollingInfo qKhbeyWKFfhvdXuzvYgMFiZQjXTT()
				{
					return ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.Mouse.PollForFirstButtonDown();
				}

				// Token: 0x06001459 RID: 5209 RVA: 0x00020C9A File Offset: 0x0001EE9A
				private ControllerPollingInfo OeFGxIzaWtsGZbDpTrlEnOiludjr()
				{
					return ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.Mouse.PollForFirstAxis();
				}

				// Token: 0x0600145A RID: 5210 RVA: 0x00072C5C File Offset: 0x00070E5C
				private ControllerPollingInfo UEMWPwjYmDNCZdfzoQArLjuhpQrO()
				{
					IList<CustomController> list = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.YZvhRZVatZAytBtqiUnJhFFvMRKtA;
					for (int i = 0; i < list.Count; i++)
					{
						ControllerPollingInfo controllerPollingInfo = list[i].PollForFirstElement();
						if (controllerPollingInfo.success)
						{
							return controllerPollingInfo;
						}
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x0600145B RID: 5211 RVA: 0x00072CA4 File Offset: 0x00070EA4
				private ControllerPollingInfo hcxGyGvDOLdxoaOayARvYgLprslpA()
				{
					IList<CustomController> list = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.YZvhRZVatZAytBtqiUnJhFFvMRKtA;
					for (int i = 0; i < list.Count; i++)
					{
						ControllerPollingInfo controllerPollingInfo = list[i].PollForFirstElementDown();
						if (controllerPollingInfo.success)
						{
							return controllerPollingInfo;
						}
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x0600145C RID: 5212 RVA: 0x00072CEC File Offset: 0x00070EEC
				private ControllerPollingInfo PVohIUefETcHByNLWpMEQkfgNNCO()
				{
					IList<CustomController> list = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.YZvhRZVatZAytBtqiUnJhFFvMRKtA;
					for (int i = 0; i < list.Count; i++)
					{
						ControllerPollingInfo controllerPollingInfo = list[i].PollForFirstButton();
						if (controllerPollingInfo.success)
						{
							return controllerPollingInfo;
						}
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x0600145D RID: 5213 RVA: 0x00072D34 File Offset: 0x00070F34
				private ControllerPollingInfo hgmeGgHqFUPEvkLowXVZJRSewbuLA()
				{
					IList<CustomController> list = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.YZvhRZVatZAytBtqiUnJhFFvMRKtA;
					for (int i = 0; i < list.Count; i++)
					{
						ControllerPollingInfo controllerPollingInfo = list[i].PollForFirstButtonDown();
						if (controllerPollingInfo.success)
						{
							return controllerPollingInfo;
						}
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x0600145E RID: 5214 RVA: 0x00072D7C File Offset: 0x00070F7C
				private ControllerPollingInfo ExepLqhmLJOuwohPGmkcNtIZruxk()
				{
					IList<CustomController> list = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.YZvhRZVatZAytBtqiUnJhFFvMRKtA;
					for (int i = 0; i < list.Count; i++)
					{
						ControllerPollingInfo controllerPollingInfo = list[i].PollForFirstAxis();
						if (controllerPollingInfo.success)
						{
							return controllerPollingInfo;
						}
					}
					return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
				}

				// Token: 0x0600145F RID: 5215 RVA: 0x00072DC4 File Offset: 0x00070FC4
				private ControllerPollingInfo AMRqtfxrHuclzjacJAsriVfmjpJHA(int A_1)
				{
					CustomController customController = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.GetCustomController(A_1);
					if (customController == null)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					return customController.PollForFirstElement();
				}

				// Token: 0x06001460 RID: 5216 RVA: 0x00072DEC File Offset: 0x00070FEC
				private ControllerPollingInfo ecnrXobQcZhjURltUtxTOHkBSAEp(int A_1)
				{
					CustomController customController = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.GetCustomController(A_1);
					if (customController == null)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					return customController.PollForFirstElementDown();
				}

				// Token: 0x06001461 RID: 5217 RVA: 0x00072E14 File Offset: 0x00071014
				private ControllerPollingInfo fDGSzeCBVfUwzpfIbSFLoIDBZIrp(int A_1)
				{
					CustomController customController = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.GetCustomController(A_1);
					if (customController == null)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					return customController.PollForFirstButton();
				}

				// Token: 0x06001462 RID: 5218 RVA: 0x00072E3C File Offset: 0x0007103C
				private ControllerPollingInfo kSfWlNZhJVFNbYwIUPjJsCXBhdom(int A_1)
				{
					CustomController customController = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.GetCustomController(A_1);
					if (customController == null)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					return customController.PollForFirstButtonDown();
				}

				// Token: 0x06001463 RID: 5219 RVA: 0x00072E64 File Offset: 0x00071064
				private ControllerPollingInfo WrDkwcqYmriCyxXsfRnCbFoaDjlCA(int A_1)
				{
					CustomController customController = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.GetCustomController(A_1);
					if (customController == null)
					{
						return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
					}
					return customController.PollForFirstAxis();
				}

				// Token: 0x06001464 RID: 5220 RVA: 0x00020CAB File Offset: 0x0001EEAB
				private IEnumerable<ControllerPollingInfo> wLsPBjcLydDahGTazOLEERAdJLqNb()
				{
					IList<Joystick> list = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.KzsxSebUcCAUbHhhqdXZLkaPIRsE;
					int num;
					for (int i = 0; i < list.Count; i = num + 1)
					{
						foreach (ControllerPollingInfo controllerPollingInfo in list[i].PollForAllElements())
						{
							yield return controllerPollingInfo;
						}
						IEnumerator<ControllerPollingInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001465 RID: 5221 RVA: 0x00020CB4 File Offset: 0x0001EEB4
				private IEnumerable<ControllerPollingInfo> XxVgnOtCcukjDiCjRvTmaappHJgW()
				{
					IList<Joystick> list = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.KzsxSebUcCAUbHhhqdXZLkaPIRsE;
					int num;
					for (int i = 0; i < list.Count; i = num + 1)
					{
						foreach (ControllerPollingInfo controllerPollingInfo in list[i].PollForAllElementsDown())
						{
							yield return controllerPollingInfo;
						}
						IEnumerator<ControllerPollingInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001466 RID: 5222 RVA: 0x00020CBD File Offset: 0x0001EEBD
				private IEnumerable<ControllerPollingInfo> nFTxWIpWBEiyBYgNxQbXPjPMGqxiA()
				{
					IList<Joystick> list = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.KzsxSebUcCAUbHhhqdXZLkaPIRsE;
					int num;
					for (int i = 0; i < list.Count; i = num + 1)
					{
						foreach (ControllerPollingInfo controllerPollingInfo in list[i].PollForAllButtons())
						{
							yield return controllerPollingInfo;
						}
						IEnumerator<ControllerPollingInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001467 RID: 5223 RVA: 0x00020CC6 File Offset: 0x0001EEC6
				private IEnumerable<ControllerPollingInfo> WELznciLQSMblVrxDhqJLFgGyEcJ()
				{
					IList<Joystick> list = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.KzsxSebUcCAUbHhhqdXZLkaPIRsE;
					int num;
					for (int i = 0; i < list.Count; i = num + 1)
					{
						foreach (ControllerPollingInfo controllerPollingInfo in list[i].PollForAllButtonsDown())
						{
							yield return controllerPollingInfo;
						}
						IEnumerator<ControllerPollingInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001468 RID: 5224 RVA: 0x00020CCF File Offset: 0x0001EECF
				private IEnumerable<ControllerPollingInfo> kHhNjvQeqEWRaNcrKuhDolnRdauF()
				{
					IList<Joystick> list = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.KzsxSebUcCAUbHhhqdXZLkaPIRsE;
					int num;
					for (int i = 0; i < list.Count; i = num + 1)
					{
						foreach (ControllerPollingInfo controllerPollingInfo in list[i].PollForAllAxes())
						{
							yield return controllerPollingInfo;
						}
						IEnumerator<ControllerPollingInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001469 RID: 5225 RVA: 0x00072E8C File Offset: 0x0007108C
				private IEnumerable<ControllerPollingInfo> jzllOuuYLmhFFOsCoHwTYxakWaZr(int A_1)
				{
					Joystick joystick = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.GetJoystick(A_1);
					if (joystick == null)
					{
						return new List<ControllerPollingInfo>();
					}
					return joystick.PollForAllElements();
				}

				// Token: 0x0600146A RID: 5226 RVA: 0x00072EB4 File Offset: 0x000710B4
				private IEnumerable<ControllerPollingInfo> rPudVilkDLGuvQiccXSibOggWizx(int A_1)
				{
					Joystick joystick = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.GetJoystick(A_1);
					if (joystick == null)
					{
						return new List<ControllerPollingInfo>();
					}
					return joystick.PollForAllElementsDown();
				}

				// Token: 0x0600146B RID: 5227 RVA: 0x00072EDC File Offset: 0x000710DC
				private IEnumerable<ControllerPollingInfo> RdQIrVhAUUkjBooNxTpKalkEMzZW(int A_1)
				{
					Joystick joystick = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.GetJoystick(A_1);
					if (joystick == null)
					{
						return new List<ControllerPollingInfo>();
					}
					return joystick.PollForAllButtons();
				}

				// Token: 0x0600146C RID: 5228 RVA: 0x00072F04 File Offset: 0x00071104
				private IEnumerable<ControllerPollingInfo> cBiElPoeqnAEspyjASqGajMZaHyB(int A_1)
				{
					Joystick joystick = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.GetJoystick(A_1);
					if (joystick == null)
					{
						return new List<ControllerPollingInfo>();
					}
					return joystick.PollForAllButtonsDown();
				}

				// Token: 0x0600146D RID: 5229 RVA: 0x00072F2C File Offset: 0x0007112C
				private IEnumerable<ControllerPollingInfo> mEfIpajPDUzuZmVPBiKAGYAUsqYpA(int A_1)
				{
					Joystick joystick = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.GetJoystick(A_1);
					if (joystick == null)
					{
						return new List<ControllerPollingInfo>();
					}
					return joystick.PollForAllAxes();
				}

				// Token: 0x0600146E RID: 5230 RVA: 0x00020CD8 File Offset: 0x0001EED8
				private IEnumerable<ControllerPollingInfo> QecAfrhOYgGApkTJjaxmqoywfyJfA()
				{
					return ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.Keyboard.PollForAllKeys();
				}

				// Token: 0x0600146F RID: 5231 RVA: 0x00020CE9 File Offset: 0x0001EEE9
				private IEnumerable<ControllerPollingInfo> aogLQeznpUryFSNZAUYxHlyOXGE()
				{
					return ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.Keyboard.PollForAllKeysDown();
				}

				// Token: 0x06001470 RID: 5232 RVA: 0x00020CFA File Offset: 0x0001EEFA
				private IEnumerable<ControllerPollingInfo> nlxDkExvBWtxFDinLtWyEaiFWBGT()
				{
					return ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.Mouse.PollForAllElements();
				}

				// Token: 0x06001471 RID: 5233 RVA: 0x00020D0B File Offset: 0x0001EF0B
				private IEnumerable<ControllerPollingInfo> dXvfjoDuVZriDgMBQPudZVHCzEdh()
				{
					return ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.Mouse.PollForAllElementsDown();
				}

				// Token: 0x06001472 RID: 5234 RVA: 0x00020D1C File Offset: 0x0001EF1C
				private IEnumerable<ControllerPollingInfo> YyLHhEpcwQEYZuAAxCgSLGbDlBjS()
				{
					return ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.Mouse.PollForAllButtons();
				}

				// Token: 0x06001473 RID: 5235 RVA: 0x00020D2D File Offset: 0x0001EF2D
				private IEnumerable<ControllerPollingInfo> gUAKZyQYRCAegZlKyVTqyNLpvxMu()
				{
					return ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.Mouse.PollForAllButtonsDown();
				}

				// Token: 0x06001474 RID: 5236 RVA: 0x00020D3E File Offset: 0x0001EF3E
				private IEnumerable<ControllerPollingInfo> abXCpEeyajkUatEIMRrWuyzifpdmA()
				{
					return ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.Mouse.PollForAllAxes();
				}

				// Token: 0x06001475 RID: 5237 RVA: 0x00020D4F File Offset: 0x0001EF4F
				private IEnumerable<ControllerPollingInfo> LGSgdmJOjlkjuUIhqJlJlvefOAwHA()
				{
					IList<CustomController> list = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.YZvhRZVatZAytBtqiUnJhFFvMRKtA;
					int num;
					for (int i = 0; i < list.Count; i = num + 1)
					{
						foreach (ControllerPollingInfo controllerPollingInfo in list[i].PollForAllElements())
						{
							yield return controllerPollingInfo;
						}
						IEnumerator<ControllerPollingInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001476 RID: 5238 RVA: 0x00020D58 File Offset: 0x0001EF58
				private IEnumerable<ControllerPollingInfo> bJnqPtrOqJjWDMswNJeWOyZUhqFX()
				{
					IList<CustomController> list = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.YZvhRZVatZAytBtqiUnJhFFvMRKtA;
					int num;
					for (int i = 0; i < list.Count; i = num + 1)
					{
						foreach (ControllerPollingInfo controllerPollingInfo in list[i].PollForAllElementsDown())
						{
							yield return controllerPollingInfo;
						}
						IEnumerator<ControllerPollingInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001477 RID: 5239 RVA: 0x00020D61 File Offset: 0x0001EF61
				private IEnumerable<ControllerPollingInfo> gJNPHeLHRqaZDPKIyKoaxlCYqalN()
				{
					IList<CustomController> list = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.YZvhRZVatZAytBtqiUnJhFFvMRKtA;
					int num;
					for (int i = 0; i < list.Count; i = num + 1)
					{
						foreach (ControllerPollingInfo controllerPollingInfo in list[i].PollForAllButtons())
						{
							yield return controllerPollingInfo;
						}
						IEnumerator<ControllerPollingInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001478 RID: 5240 RVA: 0x00020D6A File Offset: 0x0001EF6A
				private IEnumerable<ControllerPollingInfo> AJDtwVckJiKnjjaPaLvaWoCssEuR()
				{
					IList<CustomController> list = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.YZvhRZVatZAytBtqiUnJhFFvMRKtA;
					int num;
					for (int i = 0; i < list.Count; i = num + 1)
					{
						foreach (ControllerPollingInfo controllerPollingInfo in list[i].PollForAllButtonsDown())
						{
							yield return controllerPollingInfo;
						}
						IEnumerator<ControllerPollingInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001479 RID: 5241 RVA: 0x00020D73 File Offset: 0x0001EF73
				private IEnumerable<ControllerPollingInfo> IWGQAxGINjHAncfwJYlKspNOrtzhA()
				{
					IList<CustomController> list = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.YZvhRZVatZAytBtqiUnJhFFvMRKtA;
					int num;
					for (int i = 0; i < list.Count; i = num + 1)
					{
						foreach (ControllerPollingInfo controllerPollingInfo in list[i].PollForAllAxes())
						{
							yield return controllerPollingInfo;
						}
						IEnumerator<ControllerPollingInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x0600147A RID: 5242 RVA: 0x00072F54 File Offset: 0x00071154
				private IEnumerable<ControllerPollingInfo> OyhNIGLNsVAAKMUuOayhjXxrIEvV(int A_1)
				{
					CustomController customController = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.GetCustomController(A_1);
					if (customController == null)
					{
						return new List<ControllerPollingInfo>();
					}
					return customController.PollForAllElements();
				}

				// Token: 0x0600147B RID: 5243 RVA: 0x00072F7C File Offset: 0x0007117C
				private IEnumerable<ControllerPollingInfo> rHVfHvHgjShyXwsSZPcHDwWXOPBqA(int A_1)
				{
					CustomController customController = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.GetCustomController(A_1);
					if (customController == null)
					{
						return new List<ControllerPollingInfo>();
					}
					return customController.PollForAllElementsDown();
				}

				// Token: 0x0600147C RID: 5244 RVA: 0x00072FA4 File Offset: 0x000711A4
				private IEnumerable<ControllerPollingInfo> mOobaUaSRlaRaAlVdjobxlRgMzGTb(int A_1)
				{
					CustomController customController = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.GetCustomController(A_1);
					if (customController == null)
					{
						return new List<ControllerPollingInfo>();
					}
					return customController.PollForAllButtons();
				}

				// Token: 0x0600147D RID: 5245 RVA: 0x00072FCC File Offset: 0x000711CC
				private IEnumerable<ControllerPollingInfo> upcpOCqCDmTZPKbFgAGOcoRHxHpY(int A_1)
				{
					CustomController customController = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.GetCustomController(A_1);
					if (customController == null)
					{
						return new List<ControllerPollingInfo>();
					}
					return customController.PollForAllButtonsDown();
				}

				// Token: 0x0600147E RID: 5246 RVA: 0x00072FF4 File Offset: 0x000711F4
				private IEnumerable<ControllerPollingInfo> ndFhPwQpWzgYvDsgAxbKwzTLVpSNA(int A_1)
				{
					CustomController customController = ReInput.ControllerHelper.lIHBRWHYgHlZKFpIjrpbJIcctKUD.GetCustomController(A_1);
					if (customController == null)
					{
						return new List<ControllerPollingInfo>();
					}
					return customController.PollForAllAxes();
				}

				// Token: 0x04000B85 RID: 2949
				private static ReInput.ControllerHelper.PollingHelper GQXoVoJbibYkPJBGOGJRdCpKtITH;
			}

			// Token: 0x020001A5 RID: 421
			[EditorBrowsable(1)]
			[Browsable(false)]
			public sealed class ConflictCheckingHelper : CodeHelper
			{
				// Token: 0x170004C6 RID: 1222
				// (get) Token: 0x06001514 RID: 5396 RVA: 0x000212A4 File Offset: 0x0001F4A4
				internal static ReInput.ControllerHelper.ConflictCheckingHelper lIHBRWHYgHlZKFpIjrpbJIcctKUD
				{
					get
					{
						ReInput.ControllerHelper.ConflictCheckingHelper conflictCheckingHelper;
						if ((conflictCheckingHelper = ReInput.ControllerHelper.ConflictCheckingHelper.GQXoVoJbibYkPJBGOGJRdCpKtITH) == null)
						{
							conflictCheckingHelper = (ReInput.ControllerHelper.ConflictCheckingHelper.GQXoVoJbibYkPJBGOGJRdCpKtITH = new ReInput.ControllerHelper.ConflictCheckingHelper());
						}
						return conflictCheckingHelper;
					}
				}

				// Token: 0x06001515 RID: 5397 RVA: 0x00020BDC File Offset: 0x0001EDDC
				private ConflictCheckingHelper()
				{
				}

				// Token: 0x06001516 RID: 5398 RVA: 0x000212BA File Offset: 0x0001F4BA
				public bool DoesAnyElementAssignmentConflict()
				{
					return this.DoesAnyElementAssignmentConflict(false, false, true);
				}

				// Token: 0x06001517 RID: 5399 RVA: 0x000212C5 File Offset: 0x0001F4C5
				public bool DoesAnyElementAssignmentConflict(bool skipDisabledMaps)
				{
					return this.DoesAnyElementAssignmentConflict(skipDisabledMaps, false, true);
				}

				// Token: 0x06001518 RID: 5400 RVA: 0x000212D0 File Offset: 0x0001F4D0
				public bool DoesAnyElementAssignmentConflict(bool skipDisabledMaps, bool forceCheckAllCategories)
				{
					return this.DoesAnyElementAssignmentConflict(skipDisabledMaps, forceCheckAllCategories, true);
				}

				// Token: 0x06001519 RID: 5401 RVA: 0x00074BF4 File Offset: 0x00072DF4
				public bool DoesAnyElementAssignmentConflict(bool skipDisabledMaps, bool forceCheckAllCategories, bool includeSystemPlayer)
				{
					if (!ReInput.CheckInitialized())
					{
						return false;
					}
					IList<Player> list = (includeSystemPlayer ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int count = list.Count;
					for (int i = 0; i < count; i++)
					{
						Player player = list[i];
						int num = (forceCheckAllCategories ? i : 0);
						IList<Joystick> joysticks = player.controllers.Joysticks;
						for (int j = 0; j < joysticks.Count; j++)
						{
							Joystick joystick = joysticks[j];
							IList<JoystickMap> maps = player.controllers.maps.GetMaps<JoystickMap>(joystick.id);
							if (maps != null)
							{
								int count2 = maps.Count;
								for (int k = num; k < count; k++)
								{
									Player player2 = list[k];
									for (int l = 0; l < count2; l++)
									{
										if (player2.controllers.conflictChecking.DoesElementAssignmentConflict(ControllerType.Joystick, joystick.id, maps[l], skipDisabledMaps, forceCheckAllCategories))
										{
											return true;
										}
									}
								}
							}
						}
						IList<KeyboardMap> maps2 = player.controllers.maps.GetMaps<KeyboardMap>(0);
						for (int m = 0; m < maps2.Count; m++)
						{
							for (int n = num; n < count; n++)
							{
								if (list[n].controllers.conflictChecking.DoesElementAssignmentConflict(ControllerType.Keyboard, 0, maps2[m], skipDisabledMaps, forceCheckAllCategories))
								{
									return true;
								}
							}
						}
						IList<MouseMap> maps3 = player.controllers.maps.GetMaps<MouseMap>(0);
						for (int num2 = 0; num2 < maps3.Count; num2++)
						{
							for (int num3 = num; num3 < count; num3++)
							{
								if (list[num3].controllers.conflictChecking.DoesElementAssignmentConflict(ControllerType.Mouse, 0, maps3[num2], skipDisabledMaps, forceCheckAllCategories))
								{
									return true;
								}
							}
						}
						IList<CustomController> customControllers = player.controllers.CustomControllers;
						for (int num4 = 0; num4 < customControllers.Count; num4++)
						{
							CustomController customController = customControllers[num4];
							IList<CustomControllerMap> maps4 = player.controllers.maps.GetMaps<CustomControllerMap>(customController.id);
							if (maps4 != null)
							{
								int count3 = maps4.Count;
								for (int num5 = num; num5 < count; num5++)
								{
									Player player3 = list[num5];
									for (int num6 = 0; num6 < count3; num6++)
									{
										if (player3.controllers.conflictChecking.DoesElementAssignmentConflict(ControllerType.Custom, customController.id, maps4[num6], skipDisabledMaps, forceCheckAllCategories))
										{
											return true;
										}
									}
								}
							}
						}
					}
					return false;
				}

				// Token: 0x0600151A RID: 5402 RVA: 0x00074E70 File Offset: 0x00073070
				public bool DoesElementAssignmentConflict(int playerId, ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap)
				{
					return this.DoesElementAssignmentConflict(playerId, controllerType, controllerId, controllerMap, elementMap, false, false, true);
				}

				// Token: 0x0600151B RID: 5403 RVA: 0x00074E90 File Offset: 0x00073090
				public bool DoesElementAssignmentConflict(int playerId, ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap, bool skipDisabledMaps)
				{
					return this.DoesElementAssignmentConflict(playerId, controllerType, controllerId, controllerMap, elementMap, skipDisabledMaps, false, true);
				}

				// Token: 0x0600151C RID: 5404 RVA: 0x00074EB0 File Offset: 0x000730B0
				public bool DoesElementAssignmentConflict(int playerId, ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap, bool skipDisabledMaps, bool forceCheckAllCategories)
				{
					return this.DoesElementAssignmentConflict(playerId, controllerType, controllerId, controllerMap, elementMap, skipDisabledMaps, forceCheckAllCategories, true);
				}

				// Token: 0x0600151D RID: 5405 RVA: 0x00074ED0 File Offset: 0x000730D0
				public bool DoesElementAssignmentConflict(int playerId, ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap, bool skipDisabledMaps, bool forceCheckAllCategories, bool includeSystemPlayer)
				{
					if (!ReInput.CheckInitialized())
					{
						return false;
					}
					if (playerId < 0 || elementMap == null)
					{
						return false;
					}
					if (controllerType == ControllerType.Joystick)
					{
						return this.lBFYjjLAKoqaefMlWtTuRQMIUwUQ(playerId, controllerId, controllerMap as JoystickMap, elementMap, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (controllerType == ControllerType.Keyboard)
					{
						return this.CajvHlRlVBuaThkWxHItkxiqgzKh(playerId, controllerMap as KeyboardMap, elementMap, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (controllerType == ControllerType.Mouse)
					{
						return this.YvQGqlFSSxgQdxlOnqZKdnHAWshZB(playerId, controllerMap as MouseMap, elementMap, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (controllerType == ControllerType.Custom)
					{
						return this.dByiSvFZjDNKFFuvEFJYhKVIDmhP(playerId, controllerId, controllerMap as CustomControllerMap, elementMap, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					throw new NotImplementedException();
				}

				// Token: 0x0600151E RID: 5406 RVA: 0x000212DB File Offset: 0x0001F4DB
				public bool DoesElementAssignmentConflict(ElementAssignmentConflictCheck conflictCheck)
				{
					return this.DoesElementAssignmentConflict(conflictCheck, false, false, true);
				}

				// Token: 0x0600151F RID: 5407 RVA: 0x000212E7 File Offset: 0x0001F4E7
				public bool DoesElementAssignmentConflict(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps)
				{
					return this.DoesElementAssignmentConflict(conflictCheck, skipDisabledMaps, false, true);
				}

				// Token: 0x06001520 RID: 5408 RVA: 0x000212F3 File Offset: 0x0001F4F3
				public bool DoesElementAssignmentConflict(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps, bool forceCheckAllCategories)
				{
					return this.DoesElementAssignmentConflict(conflictCheck, skipDisabledMaps, forceCheckAllCategories, true);
				}

				// Token: 0x06001521 RID: 5409 RVA: 0x00074F64 File Offset: 0x00073164
				public bool DoesElementAssignmentConflict(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps, bool forceCheckAllCategories, bool includeSystemPlayer)
				{
					if (!ReInput.CheckInitialized())
					{
						return false;
					}
					if (conflictCheck.playerId < 0)
					{
						return false;
					}
					if (conflictCheck.controllerType == ControllerType.Joystick)
					{
						return this.lBFYjjLAKoqaefMlWtTuRQMIUwUQ(conflictCheck, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (conflictCheck.controllerType == ControllerType.Keyboard)
					{
						return this.CajvHlRlVBuaThkWxHItkxiqgzKh(conflictCheck, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (conflictCheck.controllerType == ControllerType.Mouse)
					{
						return this.YvQGqlFSSxgQdxlOnqZKdnHAWshZB(conflictCheck, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (conflictCheck.controllerType == ControllerType.Custom)
					{
						return this.dByiSvFZjDNKFFuvEFJYhKVIDmhP(conflictCheck, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					throw new NotImplementedException();
				}

				// Token: 0x06001522 RID: 5410 RVA: 0x00074FE4 File Offset: 0x000731E4
				private bool lBFYjjLAKoqaefMlWtTuRQMIUwUQ(int A_1, int A_2, JoystickMap A_3, ActionElementMap A_4, bool A_5 = false, bool A_6 = false, bool A_7 = true)
				{
					if (A_1 < 0 || A_4 == null)
					{
						return false;
					}
					IList<Player> list = (A_7 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					for (int i = 0; i < list.Count; i++)
					{
						if (list[i].controllers.conflictChecking.DoesElementAssignmentConflict(ControllerType.Joystick, A_2, A_3, A_4, A_5, A_6))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06001523 RID: 5411 RVA: 0x0007504C File Offset: 0x0007324C
				private bool lBFYjjLAKoqaefMlWtTuRQMIUwUQ(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false, bool A_4 = true)
				{
					if (A_1.playerId < 0 || A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						return false;
					}
					IList<Player> list = (A_4 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					for (int i = 0; i < list.Count; i++)
					{
						if (list[i].controllers.conflictChecking.DoesElementAssignmentConflict(A_1, A_2, A_3))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06001524 RID: 5412 RVA: 0x000750BC File Offset: 0x000732BC
				private bool CajvHlRlVBuaThkWxHItkxiqgzKh(int A_1, KeyboardMap A_2, ActionElementMap A_3, bool A_4 = false, bool A_5 = false, bool A_6 = true)
				{
					if (A_1 < 0 || A_3 == null)
					{
						return false;
					}
					IList<Player> list = (A_6 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					for (int i = 0; i < list.Count; i++)
					{
						if (list[i].controllers.conflictChecking.DoesElementAssignmentConflict(ControllerType.Keyboard, 0, A_2, A_3, A_4, A_5))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06001525 RID: 5413 RVA: 0x00075124 File Offset: 0x00073324
				private bool CajvHlRlVBuaThkWxHItkxiqgzKh(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false, bool A_4 = true)
				{
					if (A_1.playerId < 0 || A_1.elementAssignmentType != ElementAssignmentType.KeyboardKey)
					{
						return false;
					}
					IList<Player> list = (A_4 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					for (int i = 0; i < list.Count; i++)
					{
						if (list[i].controllers.conflictChecking.DoesElementAssignmentConflict(A_1, A_2, A_3))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06001526 RID: 5414 RVA: 0x00075194 File Offset: 0x00073394
				private bool YvQGqlFSSxgQdxlOnqZKdnHAWshZB(int A_1, MouseMap A_2, ActionElementMap A_3, bool A_4 = false, bool A_5 = false, bool A_6 = true)
				{
					if (A_1 < 0 || A_3 == null)
					{
						return false;
					}
					IList<Player> list = (A_6 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					for (int i = 0; i < list.Count; i++)
					{
						if (list[i].controllers.conflictChecking.DoesElementAssignmentConflict(ControllerType.Mouse, 0, A_2, A_3, A_4, A_5))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06001527 RID: 5415 RVA: 0x0007504C File Offset: 0x0007324C
				private bool YvQGqlFSSxgQdxlOnqZKdnHAWshZB(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false, bool A_4 = true)
				{
					if (A_1.playerId < 0 || A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						return false;
					}
					IList<Player> list = (A_4 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					for (int i = 0; i < list.Count; i++)
					{
						if (list[i].controllers.conflictChecking.DoesElementAssignmentConflict(A_1, A_2, A_3))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06001528 RID: 5416 RVA: 0x000751FC File Offset: 0x000733FC
				private bool dByiSvFZjDNKFFuvEFJYhKVIDmhP(int A_1, int A_2, CustomControllerMap A_3, ActionElementMap A_4, bool A_5 = false, bool A_6 = false, bool A_7 = true)
				{
					if (A_1 < 0 || A_4 == null)
					{
						return false;
					}
					IList<Player> list = (A_7 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					for (int i = 0; i < list.Count; i++)
					{
						if (list[i].controllers.conflictChecking.DoesElementAssignmentConflict(ControllerType.Custom, A_2, A_3, A_4, A_5, A_6))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06001529 RID: 5417 RVA: 0x0007504C File Offset: 0x0007324C
				private bool dByiSvFZjDNKFFuvEFJYhKVIDmhP(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false, bool A_4 = true)
				{
					if (A_1.playerId < 0 || A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						return false;
					}
					IList<Player> list = (A_4 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					for (int i = 0; i < list.Count; i++)
					{
						if (list[i].controllers.conflictChecking.DoesElementAssignmentConflict(A_1, A_2, A_3))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x0600152A RID: 5418 RVA: 0x00075264 File Offset: 0x00073464
				public IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(int playerId, ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap)
				{
					return this.ElementAssignmentConflicts(playerId, controllerType, controllerId, controllerMap, elementMap, false, false, true);
				}

				// Token: 0x0600152B RID: 5419 RVA: 0x00075284 File Offset: 0x00073484
				public IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(int playerId, ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap, bool skipDisabledMaps)
				{
					return this.ElementAssignmentConflicts(playerId, controllerType, controllerId, controllerMap, elementMap, skipDisabledMaps, false, true);
				}

				// Token: 0x0600152C RID: 5420 RVA: 0x000752A4 File Offset: 0x000734A4
				public IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(int playerId, ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap, bool skipDisabledMaps, bool forceCheckAllCategories)
				{
					return this.ElementAssignmentConflicts(playerId, controllerType, controllerId, controllerMap, elementMap, skipDisabledMaps, forceCheckAllCategories, true);
				}

				// Token: 0x0600152D RID: 5421 RVA: 0x000752C4 File Offset: 0x000734C4
				public IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(int playerId, ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap, bool skipDisabledMaps, bool forceCheckAllCategories, bool includeSystemPlayer)
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<ElementAssignmentConflictInfo>.EmptyReadOnlyIListT;
					}
					if (playerId < 0 || elementMap == null)
					{
						return new List<ElementAssignmentConflictInfo>();
					}
					if (controllerType == ControllerType.Joystick)
					{
						return this.mypEMICooSoRiNzbgbabyHAguLhf(playerId, controllerId, controllerMap as JoystickMap, elementMap, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (controllerType == ControllerType.Keyboard)
					{
						return this.LyAfquVGZmBaFQwatIWjIWBcGeuS(playerId, controllerMap as KeyboardMap, elementMap, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (controllerType == ControllerType.Mouse)
					{
						return this.iUqwrnwnEtccbRewzqhQLPLfENiJA(playerId, controllerMap as MouseMap, elementMap, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (controllerType == ControllerType.Custom)
					{
						return this.ZwiSMjIwvpIXKjnRffUPwPpFIGWN(playerId, controllerId, controllerMap as CustomControllerMap, elementMap, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					throw new NotImplementedException();
				}

				// Token: 0x0600152E RID: 5422 RVA: 0x000212FF File Offset: 0x0001F4FF
				public IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck)
				{
					return this.ElementAssignmentConflicts(conflictCheck, false, false, true);
				}

				// Token: 0x0600152F RID: 5423 RVA: 0x0002130B File Offset: 0x0001F50B
				public IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps)
				{
					return this.ElementAssignmentConflicts(conflictCheck, skipDisabledMaps, false, true);
				}

				// Token: 0x06001530 RID: 5424 RVA: 0x00021317 File Offset: 0x0001F517
				public IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps, bool forceCheckAllCategories)
				{
					return this.ElementAssignmentConflicts(conflictCheck, skipDisabledMaps, forceCheckAllCategories, true);
				}

				// Token: 0x06001531 RID: 5425 RVA: 0x00075360 File Offset: 0x00073560
				public IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps, bool forceCheckAllCategories, bool includeSystemPlayer)
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<ElementAssignmentConflictInfo>.EmptyReadOnlyIListT;
					}
					if (conflictCheck.playerId < 0)
					{
						return new List<ElementAssignmentConflictInfo>();
					}
					if (conflictCheck.controllerType == ControllerType.Joystick)
					{
						return this.mypEMICooSoRiNzbgbabyHAguLhf(conflictCheck, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (conflictCheck.controllerType == ControllerType.Keyboard)
					{
						return this.LyAfquVGZmBaFQwatIWjIWBcGeuS(conflictCheck, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (conflictCheck.controllerType == ControllerType.Mouse)
					{
						return this.iUqwrnwnEtccbRewzqhQLPLfENiJA(conflictCheck, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (conflictCheck.controllerType == ControllerType.Custom)
					{
						return this.ZwiSMjIwvpIXKjnRffUPwPpFIGWN(conflictCheck, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					throw new NotImplementedException();
				}

				// Token: 0x06001532 RID: 5426 RVA: 0x00021323 File Offset: 0x0001F523
				private IEnumerable<ElementAssignmentConflictInfo> mypEMICooSoRiNzbgbabyHAguLhf(int A_1, int A_2, JoystickMap A_3, ActionElementMap A_4, bool A_5 = false, bool A_6 = false, bool A_7 = true)
				{
					if (A_1 < 0 || A_4 == null)
					{
						yield break;
					}
					IList<Player> list = (A_7 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num;
					for (int i = 0; i < list.Count; i = num + 1)
					{
						foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in list[i].controllers.conflictChecking.ElementAssignmentConflicts(ControllerType.Joystick, A_2, A_3, A_4, A_5, A_6))
						{
							yield return elementAssignmentConflictInfo;
						}
						IEnumerator<ElementAssignmentConflictInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001533 RID: 5427 RVA: 0x00021361 File Offset: 0x0001F561
				private IEnumerable<ElementAssignmentConflictInfo> mypEMICooSoRiNzbgbabyHAguLhf(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false, bool A_4 = true)
				{
					if (A_1.playerId < 0 || A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						yield break;
					}
					IList<Player> list = (A_4 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num;
					for (int i = 0; i < list.Count; i = num + 1)
					{
						foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in list[i].controllers.conflictChecking.ElementAssignmentConflicts(A_1, A_2, A_3))
						{
							yield return elementAssignmentConflictInfo;
						}
						IEnumerator<ElementAssignmentConflictInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001534 RID: 5428 RVA: 0x00021387 File Offset: 0x0001F587
				private IEnumerable<ElementAssignmentConflictInfo> LyAfquVGZmBaFQwatIWjIWBcGeuS(int A_1, KeyboardMap A_2, ActionElementMap A_3, bool A_4 = false, bool A_5 = false, bool A_6 = true)
				{
					if (A_1 < 0 || A_3 == null)
					{
						yield break;
					}
					IList<Player> list = (A_6 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num;
					for (int i = 0; i < list.Count; i = num + 1)
					{
						foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in list[i].controllers.conflictChecking.ElementAssignmentConflicts(ControllerType.Keyboard, 0, A_2, A_3, A_4, A_5))
						{
							yield return elementAssignmentConflictInfo;
						}
						IEnumerator<ElementAssignmentConflictInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001535 RID: 5429 RVA: 0x000213BD File Offset: 0x0001F5BD
				private IEnumerable<ElementAssignmentConflictInfo> LyAfquVGZmBaFQwatIWjIWBcGeuS(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false, bool A_4 = true)
				{
					if (A_1.playerId < 0 || A_1.elementAssignmentType != ElementAssignmentType.KeyboardKey)
					{
						yield break;
					}
					IList<Player> list = (A_4 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num;
					for (int i = 0; i < list.Count; i = num + 1)
					{
						foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in list[i].controllers.conflictChecking.ElementAssignmentConflicts(A_1, A_2, A_3))
						{
							yield return elementAssignmentConflictInfo;
						}
						IEnumerator<ElementAssignmentConflictInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001536 RID: 5430 RVA: 0x000213E3 File Offset: 0x0001F5E3
				private IEnumerable<ElementAssignmentConflictInfo> iUqwrnwnEtccbRewzqhQLPLfENiJA(int A_1, MouseMap A_2, ActionElementMap A_3, bool A_4 = false, bool A_5 = false, bool A_6 = true)
				{
					if (A_1 < 0 || A_3 == null)
					{
						yield break;
					}
					IList<Player> list = (A_6 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num;
					for (int i = 0; i < list.Count; i = num + 1)
					{
						foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in list[i].controllers.conflictChecking.ElementAssignmentConflicts(ControllerType.Mouse, 0, A_2, A_3, A_4, A_5))
						{
							yield return elementAssignmentConflictInfo;
						}
						IEnumerator<ElementAssignmentConflictInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001537 RID: 5431 RVA: 0x00021419 File Offset: 0x0001F619
				private IEnumerable<ElementAssignmentConflictInfo> iUqwrnwnEtccbRewzqhQLPLfENiJA(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false, bool A_4 = true)
				{
					if (A_1.playerId < 0 || A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						yield break;
					}
					IList<Player> list = (A_4 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num;
					for (int i = 0; i < list.Count; i = num + 1)
					{
						foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in list[i].controllers.conflictChecking.ElementAssignmentConflicts(A_1, A_2, A_3))
						{
							yield return elementAssignmentConflictInfo;
						}
						IEnumerator<ElementAssignmentConflictInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001538 RID: 5432 RVA: 0x0002143F File Offset: 0x0001F63F
				private IEnumerable<ElementAssignmentConflictInfo> ZwiSMjIwvpIXKjnRffUPwPpFIGWN(int A_1, int A_2, CustomControllerMap A_3, ActionElementMap A_4, bool A_5 = false, bool A_6 = false, bool A_7 = true)
				{
					if (A_1 < 0 || A_4 == null)
					{
						yield break;
					}
					IList<Player> list = (A_7 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num;
					for (int i = 0; i < list.Count; i = num + 1)
					{
						foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in list[i].controllers.conflictChecking.ElementAssignmentConflicts(ControllerType.Custom, A_2, A_3, A_4, A_5, A_6))
						{
							yield return elementAssignmentConflictInfo;
						}
						IEnumerator<ElementAssignmentConflictInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x06001539 RID: 5433 RVA: 0x0002147D File Offset: 0x0001F67D
				private IEnumerable<ElementAssignmentConflictInfo> ZwiSMjIwvpIXKjnRffUPwPpFIGWN(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false, bool A_4 = true)
				{
					if (A_1.playerId < 0 || A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						yield break;
					}
					IList<Player> list = (A_4 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num;
					for (int i = 0; i < list.Count; i = num + 1)
					{
						foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in list[i].controllers.conflictChecking.ElementAssignmentConflicts(A_1, A_2, A_3))
						{
							yield return elementAssignmentConflictInfo;
						}
						IEnumerator<ElementAssignmentConflictInfo> enumerator = null;
						num = i;
					}
					yield break;
					yield break;
				}

				// Token: 0x0600153A RID: 5434 RVA: 0x000753E8 File Offset: 0x000735E8
				public int RemoveElementAssignmentConflicts(int playerId, ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap)
				{
					return this.RemoveElementAssignmentConflicts(playerId, controllerType, controllerId, controllerMap, elementMap, false, false, true);
				}

				// Token: 0x0600153B RID: 5435 RVA: 0x00075408 File Offset: 0x00073608
				public int RemoveElementAssignmentConflicts(int playerId, ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap, bool skipDisabledMaps)
				{
					return this.RemoveElementAssignmentConflicts(playerId, controllerType, controllerId, controllerMap, elementMap, skipDisabledMaps, false, true);
				}

				// Token: 0x0600153C RID: 5436 RVA: 0x00075428 File Offset: 0x00073628
				public int RemoveElementAssignmentConflicts(int playerId, ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap, bool skipDisabledMaps, bool forceCheckAllCategories)
				{
					return this.RemoveElementAssignmentConflicts(playerId, controllerType, controllerId, controllerMap, elementMap, skipDisabledMaps, forceCheckAllCategories, true);
				}

				// Token: 0x0600153D RID: 5437 RVA: 0x00075448 File Offset: 0x00073648
				public int RemoveElementAssignmentConflicts(int playerId, ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap, bool skipDisabledMaps, bool forceCheckAllCategories, bool includeSystemPlayer)
				{
					if (!ReInput.CheckInitialized())
					{
						return 0;
					}
					if (playerId < 0 || elementMap == null)
					{
						return 0;
					}
					if (controllerType == ControllerType.Joystick)
					{
						return this.VwnCLhDqvFNyCDBNIGesUsWEbXQs(playerId, controllerId, controllerMap as JoystickMap, elementMap, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (controllerType == ControllerType.Keyboard)
					{
						return this.sQqCUSWNbvTVmuacGTXoMwnZOAcr(playerId, controllerMap as KeyboardMap, elementMap, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (controllerType == ControllerType.Mouse)
					{
						return this.KfAaqvlbqHczioXwWAAHcBIqjAWiA(playerId, controllerMap as MouseMap, elementMap, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (controllerType == ControllerType.Custom)
					{
						return this.QivPLeCcMWvgUEjRLQwRNHIeqdci(playerId, controllerId, controllerMap as CustomControllerMap, elementMap, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					throw new NotImplementedException();
				}

				// Token: 0x0600153E RID: 5438 RVA: 0x000214A3 File Offset: 0x0001F6A3
				public int RemoveElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck)
				{
					return this.RemoveElementAssignmentConflicts(conflictCheck, false, false, true);
				}

				// Token: 0x0600153F RID: 5439 RVA: 0x000214AF File Offset: 0x0001F6AF
				public int RemoveElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps)
				{
					return this.RemoveElementAssignmentConflicts(conflictCheck, skipDisabledMaps, false, true);
				}

				// Token: 0x06001540 RID: 5440 RVA: 0x000214BB File Offset: 0x0001F6BB
				public int RemoveElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps, bool forceCheckAllCategories)
				{
					return this.RemoveElementAssignmentConflicts(conflictCheck, skipDisabledMaps, forceCheckAllCategories, true);
				}

				// Token: 0x06001541 RID: 5441 RVA: 0x000754DC File Offset: 0x000736DC
				public int RemoveElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps, bool forceCheckAllCategories, bool includeSystemPlayer)
				{
					if (!ReInput.CheckInitialized())
					{
						return 0;
					}
					if (conflictCheck.playerId < 0)
					{
						return 0;
					}
					if (conflictCheck.controllerType == ControllerType.Joystick)
					{
						return this.VwnCLhDqvFNyCDBNIGesUsWEbXQs(conflictCheck, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (conflictCheck.controllerType == ControllerType.Keyboard)
					{
						return this.sQqCUSWNbvTVmuacGTXoMwnZOAcr(conflictCheck, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (conflictCheck.controllerType == ControllerType.Mouse)
					{
						return this.KfAaqvlbqHczioXwWAAHcBIqjAWiA(conflictCheck, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (conflictCheck.controllerType == ControllerType.Custom)
					{
						return this.QivPLeCcMWvgUEjRLQwRNHIeqdci(conflictCheck, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					throw new NotImplementedException();
				}

				// Token: 0x06001542 RID: 5442 RVA: 0x0007555C File Offset: 0x0007375C
				private int VwnCLhDqvFNyCDBNIGesUsWEbXQs(int A_1, int A_2, JoystickMap A_3, ActionElementMap A_4, bool A_5 = false, bool A_6 = false, bool A_7 = true)
				{
					if (A_1 < 0 || A_4 == null)
					{
						return 0;
					}
					IList<Player> list = (A_7 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num = 0;
					for (int i = 0; i < list.Count; i++)
					{
						num += list[i].controllers.conflictChecking.RemoveElementAssignmentConflicts(ControllerType.Joystick, A_2, A_3, A_4, A_5, A_6);
					}
					return num;
				}

				// Token: 0x06001543 RID: 5443 RVA: 0x000755C4 File Offset: 0x000737C4
				private int VwnCLhDqvFNyCDBNIGesUsWEbXQs(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false, bool A_4 = true)
				{
					if (A_1.playerId < 0 || A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						return 0;
					}
					IList<Player> list = (A_4 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num = 0;
					for (int i = 0; i < list.Count; i++)
					{
						num += list[i].controllers.conflictChecking.RemoveElementAssignmentConflicts(A_1, A_2, A_3);
					}
					return num;
				}

				// Token: 0x06001544 RID: 5444 RVA: 0x00075634 File Offset: 0x00073834
				private int sQqCUSWNbvTVmuacGTXoMwnZOAcr(int A_1, KeyboardMap A_2, ActionElementMap A_3, bool A_4 = false, bool A_5 = false, bool A_6 = true)
				{
					if (A_1 < 0 || A_3 == null)
					{
						return 0;
					}
					IList<Player> list = (A_6 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num = 0;
					for (int i = 0; i < list.Count; i++)
					{
						num += list[i].controllers.conflictChecking.RemoveElementAssignmentConflicts(ControllerType.Keyboard, 0, A_2, A_3, A_4, A_5);
					}
					return num;
				}

				// Token: 0x06001545 RID: 5445 RVA: 0x0007569C File Offset: 0x0007389C
				private int sQqCUSWNbvTVmuacGTXoMwnZOAcr(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false, bool A_4 = true)
				{
					if (A_1.playerId < 0 || A_1.elementAssignmentType != ElementAssignmentType.KeyboardKey)
					{
						return 0;
					}
					IList<Player> list = (A_4 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num = 0;
					for (int i = 0; i < list.Count; i++)
					{
						num += list[i].controllers.conflictChecking.RemoveElementAssignmentConflicts(A_1, A_2, A_3);
					}
					return num;
				}

				// Token: 0x06001546 RID: 5446 RVA: 0x0007570C File Offset: 0x0007390C
				private int KfAaqvlbqHczioXwWAAHcBIqjAWiA(int A_1, MouseMap A_2, ActionElementMap A_3, bool A_4 = false, bool A_5 = false, bool A_6 = true)
				{
					if (A_1 < 0 || A_3 == null)
					{
						return 0;
					}
					IList<Player> list = (A_6 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num = 0;
					for (int i = 0; i < list.Count; i++)
					{
						num += list[i].controllers.conflictChecking.RemoveElementAssignmentConflicts(ControllerType.Mouse, 0, A_2, A_3, A_4, A_5);
					}
					return num;
				}

				// Token: 0x06001547 RID: 5447 RVA: 0x000755C4 File Offset: 0x000737C4
				private int KfAaqvlbqHczioXwWAAHcBIqjAWiA(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false, bool A_4 = true)
				{
					if (A_1.playerId < 0 || A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						return 0;
					}
					IList<Player> list = (A_4 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num = 0;
					for (int i = 0; i < list.Count; i++)
					{
						num += list[i].controllers.conflictChecking.RemoveElementAssignmentConflicts(A_1, A_2, A_3);
					}
					return num;
				}

				// Token: 0x06001548 RID: 5448 RVA: 0x00075774 File Offset: 0x00073974
				private int QivPLeCcMWvgUEjRLQwRNHIeqdci(int A_1, int A_2, CustomControllerMap A_3, ActionElementMap A_4, bool A_5 = false, bool A_6 = false, bool A_7 = true)
				{
					if (A_1 < 0 || A_4 == null)
					{
						return 0;
					}
					IList<Player> list = (A_7 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num = 0;
					for (int i = 0; i < list.Count; i++)
					{
						num += list[i].controllers.conflictChecking.RemoveElementAssignmentConflicts(ControllerType.Custom, A_2, A_3, A_4, A_5, A_6);
					}
					return num;
				}

				// Token: 0x06001549 RID: 5449 RVA: 0x000755C4 File Offset: 0x000737C4
				private int QivPLeCcMWvgUEjRLQwRNHIeqdci(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false, bool A_4 = true)
				{
					if (A_1.playerId < 0 || A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						return 0;
					}
					IList<Player> list = (A_4 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num = 0;
					for (int i = 0; i < list.Count; i++)
					{
						num += list[i].controllers.conflictChecking.RemoveElementAssignmentConflicts(A_1, A_2, A_3);
					}
					return num;
				}

				// Token: 0x0600154A RID: 5450 RVA: 0x000757E0 File Offset: 0x000739E0
				public int DisableElementAssignmentConflicts(int playerId, ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap)
				{
					return this.DisableElementAssignmentConflicts(playerId, controllerType, controllerId, controllerMap, elementMap, false, false, true);
				}

				// Token: 0x0600154B RID: 5451 RVA: 0x00075800 File Offset: 0x00073A00
				public int DisableElementAssignmentConflicts(int playerId, ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap, bool skipDisabledMaps)
				{
					return this.DisableElementAssignmentConflicts(playerId, controllerType, controllerId, controllerMap, elementMap, skipDisabledMaps, false, true);
				}

				// Token: 0x0600154C RID: 5452 RVA: 0x00075820 File Offset: 0x00073A20
				public int DisableElementAssignmentConflicts(int playerId, ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap, bool skipDisabledMaps, bool forceCheckAllCategories)
				{
					return this.DisableElementAssignmentConflicts(playerId, controllerType, controllerId, controllerMap, elementMap, skipDisabledMaps, forceCheckAllCategories, true);
				}

				// Token: 0x0600154D RID: 5453 RVA: 0x00075840 File Offset: 0x00073A40
				public int DisableElementAssignmentConflicts(int playerId, ControllerType controllerType, int controllerId, ControllerMap controllerMap, ActionElementMap elementMap, bool skipDisabledMaps, bool forceCheckAllCategories, bool includeSystemPlayer)
				{
					if (!ReInput.CheckInitialized())
					{
						return 0;
					}
					if (playerId < 0 || elementMap == null)
					{
						return 0;
					}
					if (controllerType == ControllerType.Joystick)
					{
						return this.vNsEJaCjXQpAyNXhgTrBxwpiGpEY(playerId, controllerId, controllerMap as JoystickMap, elementMap, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (controllerType == ControllerType.Keyboard)
					{
						return this.wDuWmDxAezyjTrbpAzLxeaHcmUzK(playerId, controllerMap as KeyboardMap, elementMap, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (controllerType == ControllerType.Mouse)
					{
						return this.JbmsubSjYmUUOBWmFvNFmgvJxQKV(playerId, controllerMap as MouseMap, elementMap, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (controllerType == ControllerType.Custom)
					{
						return this.YSGHIkvqsxBPFHowxuwuGqDIqadj(playerId, controllerId, controllerMap as CustomControllerMap, elementMap, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					throw new NotImplementedException();
				}

				// Token: 0x0600154E RID: 5454 RVA: 0x000214C7 File Offset: 0x0001F6C7
				public int DisableElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck)
				{
					return this.DisableElementAssignmentConflicts(conflictCheck, false, false, true);
				}

				// Token: 0x0600154F RID: 5455 RVA: 0x000214D3 File Offset: 0x0001F6D3
				public int DisableElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps)
				{
					return this.DisableElementAssignmentConflicts(conflictCheck, skipDisabledMaps, false, true);
				}

				// Token: 0x06001550 RID: 5456 RVA: 0x000214DF File Offset: 0x0001F6DF
				public int DisableElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps, bool forceCheckAllCategories)
				{
					return this.DisableElementAssignmentConflicts(conflictCheck, skipDisabledMaps, forceCheckAllCategories, true);
				}

				// Token: 0x06001551 RID: 5457 RVA: 0x000758D4 File Offset: 0x00073AD4
				public int DisableElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps, bool forceCheckAllCategories, bool includeSystemPlayer)
				{
					if (!ReInput.CheckInitialized())
					{
						return 0;
					}
					if (conflictCheck.playerId < 0)
					{
						return 0;
					}
					if (conflictCheck.controllerType == ControllerType.Joystick)
					{
						return this.vNsEJaCjXQpAyNXhgTrBxwpiGpEY(conflictCheck, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (conflictCheck.controllerType == ControllerType.Keyboard)
					{
						return this.wDuWmDxAezyjTrbpAzLxeaHcmUzK(conflictCheck, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (conflictCheck.controllerType == ControllerType.Mouse)
					{
						return this.JbmsubSjYmUUOBWmFvNFmgvJxQKV(conflictCheck, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					if (conflictCheck.controllerType == ControllerType.Custom)
					{
						return this.YSGHIkvqsxBPFHowxuwuGqDIqadj(conflictCheck, skipDisabledMaps, forceCheckAllCategories, includeSystemPlayer);
					}
					throw new NotImplementedException();
				}

				// Token: 0x06001552 RID: 5458 RVA: 0x00075954 File Offset: 0x00073B54
				private int vNsEJaCjXQpAyNXhgTrBxwpiGpEY(int A_1, int A_2, JoystickMap A_3, ActionElementMap A_4, bool A_5 = false, bool A_6 = false, bool A_7 = true)
				{
					if (A_1 < 0 || A_4 == null)
					{
						return 0;
					}
					IList<Player> list = (A_7 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num = 0;
					for (int i = 0; i < list.Count; i++)
					{
						num += list[i].controllers.conflictChecking.DisableElementAssignmentConflicts(ControllerType.Joystick, A_2, A_3, A_4, A_5, A_6);
					}
					return num;
				}

				// Token: 0x06001553 RID: 5459 RVA: 0x000759BC File Offset: 0x00073BBC
				private int vNsEJaCjXQpAyNXhgTrBxwpiGpEY(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false, bool A_4 = true)
				{
					if (A_1.playerId < 0 || A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						return 0;
					}
					IList<Player> list = (A_4 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num = 0;
					for (int i = 0; i < list.Count; i++)
					{
						num += list[i].controllers.conflictChecking.DisableElementAssignmentConflicts(A_1, A_2, A_3);
					}
					return num;
				}

				// Token: 0x06001554 RID: 5460 RVA: 0x00075A2C File Offset: 0x00073C2C
				private int wDuWmDxAezyjTrbpAzLxeaHcmUzK(int A_1, KeyboardMap A_2, ActionElementMap A_3, bool A_4 = false, bool A_5 = false, bool A_6 = true)
				{
					if (A_1 < 0 || A_3 == null)
					{
						return 0;
					}
					IList<Player> list = (A_6 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num = 0;
					for (int i = 0; i < list.Count; i++)
					{
						num += list[i].controllers.conflictChecking.DisableElementAssignmentConflicts(ControllerType.Keyboard, 0, A_2, A_3, A_4, A_5);
					}
					return num;
				}

				// Token: 0x06001555 RID: 5461 RVA: 0x00075A94 File Offset: 0x00073C94
				private int wDuWmDxAezyjTrbpAzLxeaHcmUzK(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false, bool A_4 = true)
				{
					if (A_1.playerId < 0 || A_1.elementAssignmentType != ElementAssignmentType.KeyboardKey)
					{
						return 0;
					}
					IList<Player> list = (A_4 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num = 0;
					for (int i = 0; i < list.Count; i++)
					{
						num += list[i].controllers.conflictChecking.DisableElementAssignmentConflicts(A_1, A_2, A_3);
					}
					return num;
				}

				// Token: 0x06001556 RID: 5462 RVA: 0x00075B04 File Offset: 0x00073D04
				private int JbmsubSjYmUUOBWmFvNFmgvJxQKV(int A_1, MouseMap A_2, ActionElementMap A_3, bool A_4 = false, bool A_5 = false, bool A_6 = true)
				{
					if (A_1 < 0 || A_3 == null)
					{
						return 0;
					}
					IList<Player> list = (A_6 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num = 0;
					for (int i = 0; i < list.Count; i++)
					{
						num += list[i].controllers.conflictChecking.DisableElementAssignmentConflicts(ControllerType.Mouse, 0, A_2, A_3, A_4, A_5);
					}
					return num;
				}

				// Token: 0x06001557 RID: 5463 RVA: 0x000759BC File Offset: 0x00073BBC
				private int JbmsubSjYmUUOBWmFvNFmgvJxQKV(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false, bool A_4 = true)
				{
					if (A_1.playerId < 0 || A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						return 0;
					}
					IList<Player> list = (A_4 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num = 0;
					for (int i = 0; i < list.Count; i++)
					{
						num += list[i].controllers.conflictChecking.DisableElementAssignmentConflicts(A_1, A_2, A_3);
					}
					return num;
				}

				// Token: 0x06001558 RID: 5464 RVA: 0x00075B6C File Offset: 0x00073D6C
				private int YSGHIkvqsxBPFHowxuwuGqDIqadj(int A_1, int A_2, CustomControllerMap A_3, ActionElementMap A_4, bool A_5 = false, bool A_6 = false, bool A_7 = true)
				{
					if (A_1 < 0 || A_4 == null)
					{
						return 0;
					}
					IList<Player> list = (A_7 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num = 0;
					for (int i = 0; i < list.Count; i++)
					{
						num += list[i].controllers.conflictChecking.DisableElementAssignmentConflicts(ControllerType.Custom, A_2, A_3, A_4, A_5, A_6);
					}
					return num;
				}

				// Token: 0x06001559 RID: 5465 RVA: 0x000759BC File Offset: 0x00073BBC
				private int YSGHIkvqsxBPFHowxuwuGqDIqadj(ElementAssignmentConflictCheck A_1, bool A_2 = false, bool A_3 = false, bool A_4 = true)
				{
					if (A_1.playerId < 0 || A_1.elementAssignmentType == ElementAssignmentType.KeyboardKey)
					{
						return 0;
					}
					IList<Player> list = (A_4 ? ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL : ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS);
					int num = 0;
					for (int i = 0; i < list.Count; i++)
					{
						num += list[i].controllers.conflictChecking.DisableElementAssignmentConflicts(A_1, A_2, A_3);
					}
					return num;
				}

				// Token: 0x04000BDB RID: 3035
				private static ReInput.ControllerHelper.ConflictCheckingHelper GQXoVoJbibYkPJBGOGJRdCpKtITH;
			}
		}

		// Token: 0x020001AE RID: 430
		[Browsable(false)]
		[EditorBrowsable(1)]
		public sealed class MappingHelper : CodeHelper
		{
			// Token: 0x170004D7 RID: 1239
			// (get) Token: 0x060015A2 RID: 5538 RVA: 0x000217AB File Offset: 0x0001F9AB
			internal static ReInput.MappingHelper lIHBRWHYgHlZKFpIjrpbJIcctKUD
			{
				get
				{
					ReInput.MappingHelper mappingHelper;
					if ((mappingHelper = ReInput.MappingHelper.GQXoVoJbibYkPJBGOGJRdCpKtITH) == null)
					{
						mappingHelper = (ReInput.MappingHelper.GQXoVoJbibYkPJBGOGJRdCpKtITH = new ReInput.MappingHelper());
					}
					return mappingHelper;
				}
			}

			// Token: 0x060015A3 RID: 5539 RVA: 0x00020BDC File Offset: 0x0001EDDC
			private MappingHelper()
			{
			}

			// Token: 0x170004D8 RID: 1240
			// (get) Token: 0x060015A4 RID: 5540 RVA: 0x000217C1 File Offset: 0x0001F9C1
			public IList<InputMapCategory> MapCategories
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<InputMapCategory>.EmptyReadOnlyIListT;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.AGxBalrFbKrrMxxYKfraFfkBXywE;
				}
			}

			// Token: 0x060015A5 RID: 5541 RVA: 0x000217DA File Offset: 0x0001F9DA
			public InputMapCategory GetMapCategory(int mapCategoryId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetMapCategoryById(mapCategoryId);
			}

			// Token: 0x060015A6 RID: 5542 RVA: 0x000217F0 File Offset: 0x0001F9F0
			public InputMapCategory GetMapCategory(string name)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetMapCategory(name);
			}

			// Token: 0x060015A7 RID: 5543 RVA: 0x00021806 File Offset: 0x0001FA06
			public int GetMapCategoryId(string name)
			{
				if (!ReInput.CheckInitialized())
				{
					return -1;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetMapCategoryId(name);
			}

			// Token: 0x060015A8 RID: 5544 RVA: 0x0002181C File Offset: 0x0001FA1C
			public IEnumerable<InputMapCategory> MapCategoriesWithTag(string tag)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<InputMapCategory>.EmptyReadOnlyIListT;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.cBgEzDTqRJZnGlXkFPMCoHChZKCI(tag);
			}

			// Token: 0x170004D9 RID: 1241
			// (get) Token: 0x060015A9 RID: 5545 RVA: 0x00021836 File Offset: 0x0001FA36
			public IEnumerable<InputMapCategory> UserAssignableMapCategories
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<InputMapCategory>.EmptyReadOnlyIListT;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.sYgVgOLCqcewNpIzASJMMIltvxoI;
				}
			}

			// Token: 0x060015AA RID: 5546 RVA: 0x0002184F File Offset: 0x0001FA4F
			public IEnumerable<InputMapCategory> UserAssignableMapCategoriesWithTag(string tag)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<InputMapCategory>.EmptyReadOnlyIListT;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.IckIFOfSaCgcTytFiFeCIGVSjIYpA(tag);
			}

			// Token: 0x060015AB RID: 5547 RVA: 0x00076C18 File Offset: 0x00074E18
			public bool IsMapCategoryUserAssignable(int mapCategoryId)
			{
				if (!ReInput.CheckInitialized())
				{
					return false;
				}
				InputCategory mapCategory = this.GetMapCategory(mapCategoryId);
				return mapCategory != null && mapCategory.userAssignable;
			}

			// Token: 0x060015AC RID: 5548 RVA: 0x00021869 File Offset: 0x0001FA69
			public InputCategory GetActionCategory(int mapCategoryId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetActionCategoryById(mapCategoryId);
			}

			// Token: 0x060015AD RID: 5549 RVA: 0x0002187F File Offset: 0x0001FA7F
			public InputCategory GetActionCategory(string name)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetActionCategory(name);
			}

			// Token: 0x060015AE RID: 5550 RVA: 0x00021895 File Offset: 0x0001FA95
			public int GetActionCategoryId(string name)
			{
				if (!ReInput.CheckInitialized())
				{
					return -1;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetActionCategoryId(name);
			}

			// Token: 0x170004DA RID: 1242
			// (get) Token: 0x060015AF RID: 5551 RVA: 0x000218AB File Offset: 0x0001FAAB
			public IList<InputCategory> ActionCategories
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<InputCategory>.EmptyReadOnlyIListT;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.BoxrfoMvTEWcHvULSeGMFTqTYAZb;
				}
			}

			// Token: 0x060015B0 RID: 5552 RVA: 0x000218C4 File Offset: 0x0001FAC4
			public IEnumerable<InputCategory> ActionCategoriesWithTag(string tag)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<InputCategory>.EmptyReadOnlyIListT;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.AgLOosIvbFoJZZzPDQVsPLzybOxhA(tag);
			}

			// Token: 0x170004DB RID: 1243
			// (get) Token: 0x060015B1 RID: 5553 RVA: 0x000218DE File Offset: 0x0001FADE
			public IEnumerable<InputCategory> UserAssignableActionCategories
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<InputCategory>.EmptyReadOnlyIListT;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.nqCIiAnrzfKbOVWNfVclUeylEWVhA;
				}
			}

			// Token: 0x060015B2 RID: 5554 RVA: 0x000218F7 File Offset: 0x0001FAF7
			public IEnumerable<InputCategory> UserAssignableActionCategoriesWithTag(string tag)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<InputCategory>.EmptyReadOnlyIListT;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.qkoHMJJyMblSdSWFzIobcniunYQI(tag);
			}

			// Token: 0x060015B3 RID: 5555 RVA: 0x00076C44 File Offset: 0x00074E44
			public bool IsActionCategoryUserAssignable(int mapCategoryId)
			{
				if (!ReInput.CheckInitialized())
				{
					return false;
				}
				InputCategory actionCategory = this.GetActionCategory(mapCategoryId);
				return actionCategory != null && actionCategory.userAssignable;
			}

			// Token: 0x060015B4 RID: 5556 RVA: 0x00076C70 File Offset: 0x00074E70
			public InputLayout GetLayout(ControllerType controllerType, int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				switch (controllerType)
				{
				case ControllerType.Keyboard:
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetKeyboardLayoutById(layoutId);
				case ControllerType.Mouse:
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetMouseLayoutById(layoutId);
				case ControllerType.Joystick:
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetJoystickLayoutById(layoutId);
				default:
					if (controllerType != ControllerType.Custom)
					{
						throw new NotImplementedException();
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetCustomControllerLayoutById(layoutId);
				}
			}

			// Token: 0x060015B5 RID: 5557 RVA: 0x00076CD4 File Offset: 0x00074ED4
			public InputLayout GetLayout(ControllerType controllerType, string name)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				switch (controllerType)
				{
				case ControllerType.Keyboard:
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetKeyboardLayout(name);
				case ControllerType.Mouse:
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetMouseLayout(name);
				case ControllerType.Joystick:
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetJoystickLayout(name);
				default:
					if (controllerType != ControllerType.Custom)
					{
						throw new NotImplementedException();
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetCustomControllerLayout(name);
				}
			}

			// Token: 0x060015B6 RID: 5558 RVA: 0x00076D38 File Offset: 0x00074F38
			public int GetLayoutId(ControllerType controllerType, string name)
			{
				if (!ReInput.CheckInitialized())
				{
					return -1;
				}
				switch (controllerType)
				{
				case ControllerType.Keyboard:
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetKeyboardLayoutId(name);
				case ControllerType.Mouse:
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetMouseLayoutId(name);
				case ControllerType.Joystick:
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetJoystickLayoutId(name);
				default:
					if (controllerType != ControllerType.Custom)
					{
						throw new NotImplementedException();
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetCustomControllerLayoutId(name);
				}
			}

			// Token: 0x060015B7 RID: 5559 RVA: 0x00021911 File Offset: 0x0001FB11
			public InputLayout GetJoystickLayout(int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetJoystickLayoutById(layoutId);
			}

			// Token: 0x060015B8 RID: 5560 RVA: 0x00021927 File Offset: 0x0001FB27
			public InputLayout GetJoystickLayout(string name)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetJoystickLayout(name);
			}

			// Token: 0x060015B9 RID: 5561 RVA: 0x0002193D File Offset: 0x0001FB3D
			public int GetJoystickLayoutId(string name)
			{
				if (!ReInput.CheckInitialized())
				{
					return -1;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetJoystickLayoutId(name);
			}

			// Token: 0x060015BA RID: 5562 RVA: 0x00021953 File Offset: 0x0001FB53
			public InputLayout GetKeyboardLayout(int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetKeyboardLayoutById(layoutId);
			}

			// Token: 0x060015BB RID: 5563 RVA: 0x00021969 File Offset: 0x0001FB69
			public InputLayout GetKeyboardLayout(string name)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetKeyboardLayout(name);
			}

			// Token: 0x060015BC RID: 5564 RVA: 0x0002197F File Offset: 0x0001FB7F
			public int GetKeyboardLayoutId(string name)
			{
				if (!ReInput.CheckInitialized())
				{
					return -1;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetKeyboardLayoutId(name);
			}

			// Token: 0x060015BD RID: 5565 RVA: 0x00021995 File Offset: 0x0001FB95
			public InputLayout GetMouseLayout(int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetMouseLayoutById(layoutId);
			}

			// Token: 0x060015BE RID: 5566 RVA: 0x000219AB File Offset: 0x0001FBAB
			public InputLayout GetMouseLayout(string name)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetMouseLayout(name);
			}

			// Token: 0x060015BF RID: 5567 RVA: 0x000219C1 File Offset: 0x0001FBC1
			public int GetMouseLayoutId(string name)
			{
				if (!ReInput.CheckInitialized())
				{
					return -1;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetMouseLayoutId(name);
			}

			// Token: 0x060015C0 RID: 5568 RVA: 0x000219D7 File Offset: 0x0001FBD7
			public InputLayout GetCustomControllerLayout(int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetCustomControllerLayoutById(layoutId);
			}

			// Token: 0x060015C1 RID: 5569 RVA: 0x000219ED File Offset: 0x0001FBED
			public InputLayout GetCustomControllerLayout(string name)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetCustomControllerLayout(name);
			}

			// Token: 0x060015C2 RID: 5570 RVA: 0x00021A03 File Offset: 0x0001FC03
			public int GetCustomControllerLayoutId(string name)
			{
				if (!ReInput.CheckInitialized())
				{
					return -1;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetCustomControllerLayoutId(name);
			}

			// Token: 0x060015C3 RID: 5571 RVA: 0x00076D9C File Offset: 0x00074F9C
			public IList<InputLayout> MapLayouts(ControllerType controllerType)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<InputLayout>.EmptyReadOnlyIListT;
				}
				switch (controllerType)
				{
				case ControllerType.Keyboard:
					return this.KeyboardLayouts;
				case ControllerType.Mouse:
					return this.MouseLayouts;
				case ControllerType.Joystick:
					return this.JoystickLayouts;
				default:
					if (controllerType != ControllerType.Custom)
					{
						throw new NotImplementedException();
					}
					return this.CustomControllerLayouts;
				}
			}

			// Token: 0x170004DC RID: 1244
			// (get) Token: 0x060015C4 RID: 5572 RVA: 0x00021A19 File Offset: 0x0001FC19
			public IList<InputLayout> JoystickLayouts
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<InputLayout>.EmptyReadOnlyIListT;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.uoCAxxqfvjTdDgMYQdNhEoMSFQMMA;
				}
			}

			// Token: 0x170004DD RID: 1245
			// (get) Token: 0x060015C5 RID: 5573 RVA: 0x00021A32 File Offset: 0x0001FC32
			public IList<InputLayout> KeyboardLayouts
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<InputLayout>.EmptyReadOnlyIListT;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.PmmANuAYmYicvNkYSAPQyjanYLtEA;
				}
			}

			// Token: 0x170004DE RID: 1246
			// (get) Token: 0x060015C6 RID: 5574 RVA: 0x00021A4B File Offset: 0x0001FC4B
			public IList<InputLayout> MouseLayouts
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<InputLayout>.EmptyReadOnlyIListT;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.YkNoAUYHEIIbwvmaKEfgsVFDeUAgA;
				}
			}

			// Token: 0x170004DF RID: 1247
			// (get) Token: 0x060015C7 RID: 5575 RVA: 0x00021A64 File Offset: 0x0001FC64
			public IList<InputLayout> CustomControllerLayouts
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<InputLayout>.EmptyReadOnlyIListT;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.gzkxfbpuZQSFtVupQqRViqFzipxgA;
				}
			}

			// Token: 0x170004E0 RID: 1248
			// (get) Token: 0x060015C8 RID: 5576 RVA: 0x00021A7D File Offset: 0x0001FC7D
			public IList<InputAction> Actions
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<InputAction>.EmptyReadOnlyIListT;
					}
					return ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.awgibQsNQkkwTbSqCHvQUOcPBDnq;
				}
			}

			// Token: 0x060015C9 RID: 5577 RVA: 0x00021A96 File Offset: 0x0001FC96
			public InputAction GetAction(int actionId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetActionById(actionId);
			}

			// Token: 0x060015CA RID: 5578 RVA: 0x00021AAC File Offset: 0x0001FCAC
			public InputAction GetAction(string name)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetAction(name);
			}

			// Token: 0x060015CB RID: 5579 RVA: 0x00021AC2 File Offset: 0x0001FCC2
			public int GetActionId(string name)
			{
				if (!ReInput.CheckInitialized())
				{
					return -1;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetActionId(name);
			}

			// Token: 0x170004E1 RID: 1249
			// (get) Token: 0x060015CC RID: 5580 RVA: 0x00021AD8 File Offset: 0x0001FCD8
			public IEnumerable<InputAction> UserAssignableActions
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<InputAction>.EmptyReadOnlyIListT;
					}
					return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.dCAElBabLPjItGxMvpzDTTIdbFvw;
				}
			}

			// Token: 0x060015CD RID: 5581 RVA: 0x00021AF1 File Offset: 0x0001FCF1
			public IEnumerable<InputAction> ActionsInCategory(string mapCategoryName)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<InputAction>.EmptyReadOnlyIListT;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.DggCgScEwREIibCBXYotfwEmiCOc(mapCategoryName, false);
			}

			// Token: 0x060015CE RID: 5582 RVA: 0x00021B0C File Offset: 0x0001FD0C
			public IEnumerable<InputAction> ActionsInCategory(string mapCategoryName, bool sort)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<InputAction>.EmptyReadOnlyIListT;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.DggCgScEwREIibCBXYotfwEmiCOc(mapCategoryName, sort);
			}

			// Token: 0x060015CF RID: 5583 RVA: 0x00021B27 File Offset: 0x0001FD27
			public IEnumerable<InputAction> ActionsInCategory(int mapCategoryId)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<InputAction>.EmptyReadOnlyIListT;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.DggCgScEwREIibCBXYotfwEmiCOc(mapCategoryId, false);
			}

			// Token: 0x060015D0 RID: 5584 RVA: 0x00021B42 File Offset: 0x0001FD42
			public IEnumerable<InputAction> ActionsInCategory(int mapCategoryId, bool sort)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<InputAction>.EmptyReadOnlyIListT;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.DggCgScEwREIibCBXYotfwEmiCOc(mapCategoryId, sort);
			}

			// Token: 0x060015D1 RID: 5585 RVA: 0x00021B5D File Offset: 0x0001FD5D
			public IEnumerable<InputAction> ActionsInCategoriesWithTag(string tag)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<InputAction>.EmptyReadOnlyIListT;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.SQFogwbLdASZzHjZCJsMgFNrkkzk(tag);
			}

			// Token: 0x060015D2 RID: 5586 RVA: 0x00021B77 File Offset: 0x0001FD77
			public IEnumerable<InputAction> UserAssignableActionsInCategory(int mapCategoryId)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<InputAction>.EmptyReadOnlyIListT;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ikSiqqucnVvJasWHHKHkYCalpkCQ(mapCategoryId, false);
			}

			// Token: 0x060015D3 RID: 5587 RVA: 0x00021B92 File Offset: 0x0001FD92
			public IEnumerable<InputAction> UserAssignableActionsInCategory(int mapCategoryId, bool sort)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<InputAction>.EmptyReadOnlyIListT;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ikSiqqucnVvJasWHHKHkYCalpkCQ(mapCategoryId, sort);
			}

			// Token: 0x060015D4 RID: 5588 RVA: 0x00021BAD File Offset: 0x0001FDAD
			public IEnumerable<InputAction> UserAssignableActionsInCategory(string mapCategoryName)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<InputAction>.EmptyReadOnlyIListT;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ikSiqqucnVvJasWHHKHkYCalpkCQ(mapCategoryName, false);
			}

			// Token: 0x060015D5 RID: 5589 RVA: 0x00021BC8 File Offset: 0x0001FDC8
			public IEnumerable<InputAction> UserAssignableActionsInCategory(string mapCategoryName, bool sort)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<InputAction>.EmptyReadOnlyIListT;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ikSiqqucnVvJasWHHKHkYCalpkCQ(mapCategoryName, sort);
			}

			// Token: 0x060015D6 RID: 5590 RVA: 0x00021BE3 File Offset: 0x0001FDE3
			public IList<InputBehavior> GetInputBehaviors(int playerId)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<InputBehavior>.EmptyReadOnlyIListT;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.kfGhdrCuyLPWiTXLPJsjAPkrsbh(playerId);
			}

			// Token: 0x060015D7 RID: 5591 RVA: 0x00021BFD File Offset: 0x0001FDFD
			public IList<InputBehavior> GetSystemPlayerInputBehaviors()
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<InputBehavior>.EmptyReadOnlyIListT;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.kfGhdrCuyLPWiTXLPJsjAPkrsbh(9999999);
			}

			// Token: 0x060015D8 RID: 5592 RVA: 0x00021C1B File Offset: 0x0001FE1B
			public InputBehavior GetInputBehavior(int playerId, int behaviorId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.vkQUTSuPxCEYuvmQKoFyRGWlCxMF(playerId, behaviorId);
			}

			// Token: 0x060015D9 RID: 5593 RVA: 0x00021C32 File Offset: 0x0001FE32
			public InputBehavior GetInputBehavior(int playerId, string behaviorName)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.vkQUTSuPxCEYuvmQKoFyRGWlCxMF(playerId, behaviorName);
			}

			// Token: 0x060015DA RID: 5594 RVA: 0x00021C49 File Offset: 0x0001FE49
			public InputBehavior GetSystemPlayerInputBehavior(int behaviorId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return this.GetInputBehavior(9999999, behaviorId);
			}

			// Token: 0x060015DB RID: 5595 RVA: 0x00021C60 File Offset: 0x0001FE60
			public InputBehavior GetSystemPlayerInputBehavior(string behaviorName)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return this.GetInputBehavior(9999999, behaviorName);
			}

			// Token: 0x060015DC RID: 5596 RVA: 0x00021C77 File Offset: 0x0001FE77
			public int GetInputBehaviorId(string behaviorName)
			{
				if (!ReInput.CheckInitialized())
				{
					return -1;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetInputBehaviorId(behaviorName);
			}

			// Token: 0x060015DD RID: 5597 RVA: 0x00021C8D File Offset: 0x0001FE8D
			internal InputBehavior zgPtjuVBfMuvTzfcUpXfcFsQKyOk(int A_1)
			{
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetInputBehaviorById(A_1);
			}

			// Token: 0x060015DE RID: 5598 RVA: 0x00021C9A File Offset: 0x0001FE9A
			internal InputBehavior zgPtjuVBfMuvTzfcUpXfcFsQKyOk(string A_1)
			{
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetInputBehavior(A_1);
			}

			// Token: 0x060015DF RID: 5599 RVA: 0x00076DF0 File Offset: 0x00074FF0
			public ControllerMap GetControllerMap(int id)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				IList<Player> allPlayers = ReInput.players.AllPlayers;
				for (int i = 0; i < allPlayers.Count; i++)
				{
					ControllerMap map = allPlayers[i].controllers.maps.GetMap(id);
					if (map != null)
					{
						return map;
					}
				}
				return null;
			}

			// Token: 0x060015E0 RID: 5600 RVA: 0x00076E40 File Offset: 0x00075040
			public ActionElementMap GetActionElementMap(int id)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				IList<Player> allPlayers = ReInput.players.AllPlayers;
				for (int i = 0; i < allPlayers.Count; i++)
				{
					foreach (ControllerMap controllerMap in allPlayers[i].controllers.maps.GetAllMaps())
					{
						if (controllerMap != null)
						{
							ActionElementMap elementMap = controllerMap.GetElementMap(id);
							if (elementMap != null)
							{
								return elementMap;
							}
						}
					}
				}
				return null;
			}

			// Token: 0x060015E1 RID: 5601 RVA: 0x00076ED8 File Offset: 0x000750D8
			public ControllerMap GetControllerMapInstance(Controller controller, int mapCategoryId, int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				if (controller == null)
				{
					return null;
				}
				ControllerType type = controller.type;
				switch (type)
				{
				case ControllerType.Keyboard:
					return this.GetKeyboardMapInstance(mapCategoryId, layoutId);
				case ControllerType.Mouse:
					return this.GetMouseMapInstance(mapCategoryId, layoutId);
				case ControllerType.Joystick:
					return this.GetJoystickMapInstance((Joystick)controller, mapCategoryId, layoutId);
				default:
					if (type != ControllerType.Custom)
					{
						throw new NotImplementedException();
					}
					return this.GetCustomControllerMapInstance((CustomController)controller, mapCategoryId, layoutId);
				}
			}

			// Token: 0x060015E2 RID: 5602 RVA: 0x00076F48 File Offset: 0x00075148
			public ControllerMap GetControllerMapInstance(Controller controller, string mapCategoryName, string layoutName)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				if (controller == null)
				{
					return null;
				}
				int mapCategoryId = this.GetMapCategoryId(mapCategoryName);
				if (mapCategoryId < 0)
				{
					return null;
				}
				int layoutId = this.GetLayoutId(controller.type, layoutName);
				if (layoutId < 0)
				{
					return null;
				}
				return this.GetControllerMapInstance(controller, mapCategoryId, layoutId);
			}

			// Token: 0x060015E3 RID: 5603 RVA: 0x00076F90 File Offset: 0x00075190
			public ControllerMap GetControllerMapInstance(ControllerIdentifier controllerIdentifier, string mapCategoryName, string layoutName)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				int mapCategoryId = this.GetMapCategoryId(mapCategoryName);
				if (mapCategoryId < 0)
				{
					return null;
				}
				int layoutId = this.GetLayoutId(controllerIdentifier.controllerType, layoutName);
				if (layoutId < 0)
				{
					return null;
				}
				return this.GetControllerMapInstance(controllerIdentifier, mapCategoryId, layoutId);
			}

			// Token: 0x060015E4 RID: 5604 RVA: 0x00076FD4 File Offset: 0x000751D4
			public ControllerMap GetControllerMapInstance(ControllerIdentifier controllerIdentifier, int mapCategoryId, int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				Controller controller = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.RlEkxOznXejsVEaEPDBrHSAOjDAV(controllerIdentifier, false);
				if (controller != null)
				{
					return this.GetControllerMapInstance(controller, mapCategoryId, layoutId);
				}
				ControllerType controllerType = controllerIdentifier.controllerType;
				switch (controllerType)
				{
				case ControllerType.Keyboard:
					return this.GetKeyboardMapInstance(mapCategoryId, layoutId);
				case ControllerType.Mouse:
					return this.GetMouseMapInstance(mapCategoryId, layoutId);
				case ControllerType.Joystick:
					return this.GetJoystickMapInstance(controllerIdentifier, mapCategoryId, layoutId);
				default:
					if (controllerType != ControllerType.Custom)
					{
						throw new NotImplementedException();
					}
					return this.GetCustomControllerMapInstance(controllerIdentifier, mapCategoryId, layoutId);
				}
			}

			// Token: 0x060015E5 RID: 5605 RVA: 0x00077050 File Offset: 0x00075250
			public JoystickMap GetJoystickMapInstance(Joystick joystick, int mapCategoryId, int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				if (joystick == null)
				{
					return null;
				}
				JoystickMap joystickMap = ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.DWgCOzBQBzeLHMmVfwBsMttEbaMxA(joystick, mapCategoryId, layoutId);
				if (joystickMap != null)
				{
					joystick.oFwEfFgnmlESdpkpOewmfVhuuCKJ(joystickMap);
				}
				return joystickMap;
			}

			// Token: 0x060015E6 RID: 5606 RVA: 0x00077084 File Offset: 0x00075284
			public JoystickMap GetJoystickMapInstance(Joystick joystick, string mapCategoryName, string layoutName)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				int mapCategoryId = this.GetMapCategoryId(mapCategoryName);
				if (mapCategoryId < 0)
				{
					return null;
				}
				int layoutId = this.GetLayoutId(ControllerType.Joystick, layoutName);
				if (layoutId < 0)
				{
					return null;
				}
				return this.GetJoystickMapInstance(joystick, mapCategoryId, layoutId);
			}

			// Token: 0x060015E7 RID: 5607 RVA: 0x000770C0 File Offset: 0x000752C0
			public JoystickMap GetJoystickMapInstance(Guid joystickTypeGuid, int mapCategoryId, int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				if (joystickTypeGuid == Guid.Empty)
				{
					return null;
				}
				InputSource inputSourceType = ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU.inputSourceType;
				HardwareJoystickMap_InputManager hardwareJoystickMap_InputManager = ReInput.ciZscvxlIBcdkJAsQjtjAAvfTcvP.ntAOVqGGKGOfbRBDwsROtAjOxWbw(joystickTypeGuid, inputSourceType);
				if (hardwareJoystickMap_InputManager == null)
				{
					Logger.LogError("No hardware map found.");
					return null;
				}
				JoystickMap joystickMap = ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.keAmmcDenhmBUFsTYhLkOFtflMvy(hardwareJoystickMap_InputManager.hardwareMapIdentifier, mapCategoryId, layoutId);
				if (joystickMap != null)
				{
					HardwareControllerMap_Game hardwareControllerMap_Game = hardwareJoystickMap_InputManager.ToGameHardwareControllerMap();
					foreach (ActionElementMap actionElementMap in joystickMap.AllMaps)
					{
						actionElementMap.MEccwxdTtKCaixVnkRNViEysMKVF(joystickMap, hardwareControllerMap_Game);
					}
				}
				return joystickMap;
			}

			// Token: 0x060015E8 RID: 5608 RVA: 0x00077170 File Offset: 0x00075370
			public JoystickMap GetJoystickMapInstance(Guid joystickTypeGuid, string mapCategoryName, string layoutName)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				if (joystickTypeGuid == Guid.Empty)
				{
					return null;
				}
				int mapCategoryId = this.GetMapCategoryId(mapCategoryName);
				if (mapCategoryId < 0)
				{
					return null;
				}
				int layoutId = this.GetLayoutId(ControllerType.Joystick, layoutName);
				if (layoutId < 0)
				{
					return null;
				}
				return this.GetJoystickMapInstance(joystickTypeGuid, mapCategoryId, layoutId);
			}

			// Token: 0x060015E9 RID: 5609 RVA: 0x000771BC File Offset: 0x000753BC
			public JoystickMap GetJoystickMapInstance(ControllerIdentifier controllerIdentifier, int mapCategoryId, int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				if (controllerIdentifier.controllerType != ControllerType.Joystick)
				{
					return null;
				}
				Joystick joystick = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.RlEkxOznXejsVEaEPDBrHSAOjDAV(controllerIdentifier, false) as Joystick;
				if (joystick != null)
				{
					return this.GetJoystickMapInstance(joystick, mapCategoryId, layoutId);
				}
				return this.GetJoystickMapInstance(controllerIdentifier.hardwareTypeGuid, mapCategoryId, layoutId);
			}

			// Token: 0x060015EA RID: 5610 RVA: 0x0007720C File Offset: 0x0007540C
			public JoystickMap GetJoystickMapInstance(ControllerIdentifier controllerIdentifier, string mapCategoryName, string layoutName)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				int mapCategoryId = this.GetMapCategoryId(mapCategoryName);
				if (mapCategoryId < 0)
				{
					return null;
				}
				int layoutId = this.GetLayoutId(ControllerType.Joystick, layoutName);
				if (layoutId < 0)
				{
					return null;
				}
				return this.GetJoystickMapInstance(controllerIdentifier, mapCategoryId, layoutId);
			}

			// Token: 0x060015EB RID: 5611 RVA: 0x00077248 File Offset: 0x00075448
			public KeyboardMap GetKeyboardMapInstance(int mapCategoryId, int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				KeyboardMap keyboardMap = ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.FindKeyboardMap_Game(ReInput.controllers.Keyboard, mapCategoryId, layoutId);
				if (keyboardMap != null)
				{
					ReInput.controllers.Keyboard.oFwEfFgnmlESdpkpOewmfVhuuCKJ(keyboardMap);
				}
				return keyboardMap;
			}

			// Token: 0x060015EC RID: 5612 RVA: 0x0007728C File Offset: 0x0007548C
			public KeyboardMap GetKeyboardMapInstance(string mapCategoryName, string layoutName)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				int mapCategoryId = this.GetMapCategoryId(mapCategoryName);
				if (mapCategoryId < 0)
				{
					return null;
				}
				int layoutId = this.GetLayoutId(ControllerType.Keyboard, layoutName);
				if (layoutId < 0)
				{
					return null;
				}
				return this.GetKeyboardMapInstance(mapCategoryId, layoutId);
			}

			// Token: 0x060015ED RID: 5613 RVA: 0x000772C8 File Offset: 0x000754C8
			public MouseMap GetMouseMapInstance(int mapCategoryId, int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				MouseMap mouseMap = ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.FindMouseMap_Game(ReInput.controllers.Mouse, mapCategoryId, layoutId);
				if (mouseMap != null)
				{
					ReInput.controllers.Mouse.oFwEfFgnmlESdpkpOewmfVhuuCKJ(mouseMap);
				}
				return mouseMap;
			}

			// Token: 0x060015EE RID: 5614 RVA: 0x0007730C File Offset: 0x0007550C
			public MouseMap GetMouseMapInstance(string mapCategoryName, string layoutName)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				int mapCategoryId = this.GetMapCategoryId(mapCategoryName);
				if (mapCategoryId < 0)
				{
					return null;
				}
				int layoutId = this.GetLayoutId(ControllerType.Mouse, layoutName);
				if (layoutId < 0)
				{
					return null;
				}
				return this.GetMouseMapInstance(mapCategoryId, layoutId);
			}

			// Token: 0x060015EF RID: 5615 RVA: 0x00077348 File Offset: 0x00075548
			public CustomControllerMap GetCustomControllerMapInstance(CustomController customController, int mapCategoryId, int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				CustomControllerMap customControllerMap = ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ubxmKdiOUkXnlyUGWFbQLBLiDeVEA(customController.sourceControllerId, mapCategoryId, layoutId);
				if (customControllerMap != null)
				{
					customController.oFwEfFgnmlESdpkpOewmfVhuuCKJ(customControllerMap);
				}
				return customControllerMap;
			}

			// Token: 0x060015F0 RID: 5616 RVA: 0x0007737C File Offset: 0x0007557C
			public CustomControllerMap GetCustomControllerMapInstance(CustomController customController, string mapCategoryName, string layoutName)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				int mapCategoryId = this.GetMapCategoryId(mapCategoryName);
				if (mapCategoryId < 0)
				{
					return null;
				}
				int layoutId = this.GetLayoutId(ControllerType.Custom, layoutName);
				if (layoutId < 0)
				{
					return null;
				}
				return this.GetCustomControllerMapInstance(customController, mapCategoryId, layoutId);
			}

			// Token: 0x060015F1 RID: 5617 RVA: 0x000773BC File Offset: 0x000755BC
			public CustomControllerMap GetCustomControllerMapInstance(ControllerIdentifier controllerIdentifier, int mapCategoryId, int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				if (controllerIdentifier.controllerType != ControllerType.Custom)
				{
					return null;
				}
				CustomController customController = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.RlEkxOznXejsVEaEPDBrHSAOjDAV(controllerIdentifier, false) as CustomController;
				if (customController != null)
				{
					return this.GetCustomControllerMapInstance(customController, mapCategoryId, layoutId);
				}
				if (controllerIdentifier.hardwareTypeGuid == Guid.Empty)
				{
					return null;
				}
				CustomController_Editor customControllerByHardwareTypeGuid = ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetCustomControllerByHardwareTypeGuid(controllerIdentifier.hardwareTypeGuid);
				if (customControllerByHardwareTypeGuid == null)
				{
					return null;
				}
				CustomControllerMap customControllerMap = ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ubxmKdiOUkXnlyUGWFbQLBLiDeVEA(controllerIdentifier.hardwareTypeGuid, mapCategoryId, layoutId);
				if (customControllerMap != null)
				{
					HardwareControllerMap_Game hardwareControllerMap_Game = customControllerByHardwareTypeGuid.CreateGameHardwareMap();
					if (hardwareControllerMap_Game == null)
					{
						Logger.LogError("No hardware map found.");
						return null;
					}
					foreach (ActionElementMap actionElementMap in customControllerMap.AllMaps)
					{
						actionElementMap.MEccwxdTtKCaixVnkRNViEysMKVF(customControllerMap, hardwareControllerMap_Game);
					}
				}
				return customControllerMap;
			}

			// Token: 0x060015F2 RID: 5618 RVA: 0x0007749C File Offset: 0x0007569C
			public CustomControllerMap GetCustomControllerMapInstance(ControllerIdentifier controllerIdentifier, string mapCategoryName, string layoutName)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				int mapCategoryId = this.GetMapCategoryId(mapCategoryName);
				if (mapCategoryId < 0)
				{
					return null;
				}
				int layoutId = this.GetLayoutId(ControllerType.Custom, layoutName);
				if (layoutId < 0)
				{
					return null;
				}
				return this.GetCustomControllerMapInstance(controllerIdentifier, mapCategoryId, layoutId);
			}

			// Token: 0x060015F3 RID: 5619 RVA: 0x000774DC File Offset: 0x000756DC
			public ControllerMap GetControllerMapInstanceSavedOrDefault(int playerId, Controller controller, int mapCategoryId, int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				if (controller == null)
				{
					return null;
				}
				ControllerMap controllerMap = null;
				IControllerMapStore controllerMapStore = ReInput.userDataStore as IControllerMapStore;
				if (controllerMapStore != null)
				{
					controllerMap = controllerMapStore.LoadControllerMap(playerId, controller.identifier, mapCategoryId, layoutId);
				}
				if (controllerMap == null)
				{
					controllerMap = ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.mbzNTwPlQcKieAgeJIFSkUsibWYN(controller, mapCategoryId, layoutId);
				}
				if (controllerMap != null)
				{
					Player player = ReInput.players.GetPlayer(playerId);
					if (player != null)
					{
						player.controllers.maps.oFwEfFgnmlESdpkpOewmfVhuuCKJ(controller, controllerMap);
					}
					else
					{
						controller.oFwEfFgnmlESdpkpOewmfVhuuCKJ(controllerMap);
					}
				}
				return controllerMap;
			}

			// Token: 0x060015F4 RID: 5620 RVA: 0x00077558 File Offset: 0x00075758
			public ControllerMap GetControllerMapInstanceSavedOrDefault(int playerId, Controller controller, string mapCategoryName, string layoutName)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				if (controller == null)
				{
					return null;
				}
				int mapCategoryId = this.GetMapCategoryId(mapCategoryName);
				if (mapCategoryId < 0)
				{
					return null;
				}
				int layoutId = this.GetLayoutId(controller.type, layoutName);
				if (layoutId < 0)
				{
					return null;
				}
				return this.GetControllerMapInstanceSavedOrDefault(playerId, controller, mapCategoryId, layoutId);
			}

			// Token: 0x060015F5 RID: 5621 RVA: 0x000775A0 File Offset: 0x000757A0
			public ControllerMap GetControllerMapInstanceSavedOrDefault(int playerId, ControllerIdentifier controllerIdentifier, int mapCategoryId, int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				ControllerType controllerType = controllerIdentifier.controllerType;
				switch (controllerType)
				{
				case ControllerType.Keyboard:
					return this.GetKeyboardMapInstanceSavedOrDefault(playerId, mapCategoryId, layoutId);
				case ControllerType.Mouse:
					return this.GetMouseMapInstanceSavedOrDefault(playerId, mapCategoryId, layoutId);
				case ControllerType.Joystick:
					return this.GetJoystickMapInstanceSavedOrDefault(playerId, controllerIdentifier, mapCategoryId, layoutId);
				default:
					if (controllerType != ControllerType.Custom)
					{
						throw new NotImplementedException();
					}
					return this.GetCustomControllerMapInstanceSavedOrDefault(playerId, controllerIdentifier, mapCategoryId, layoutId);
				}
			}

			// Token: 0x060015F6 RID: 5622 RVA: 0x0007760C File Offset: 0x0007580C
			public ControllerMap GetControllerMapInstanceSavedOrDefault(int playerId, ControllerIdentifier controllerIdentifier, string mapCategoryName, string layoutName)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				int mapCategoryId = this.GetMapCategoryId(mapCategoryName);
				if (mapCategoryId < 0)
				{
					return null;
				}
				int layoutId = this.GetLayoutId(controllerIdentifier.controllerType, layoutName);
				if (layoutId < 0)
				{
					return null;
				}
				return this.GetControllerMapInstanceSavedOrDefault(playerId, controllerIdentifier, mapCategoryId, layoutId);
			}

			// Token: 0x060015F7 RID: 5623 RVA: 0x00021CA7 File Offset: 0x0001FEA7
			public JoystickMap GetJoystickMapInstanceSavedOrDefault(int playerId, Joystick joystick, int mapCategoryId, int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return this.GetControllerMapInstanceSavedOrDefault(playerId, joystick, mapCategoryId, layoutId) as JoystickMap;
			}

			// Token: 0x060015F8 RID: 5624 RVA: 0x00077650 File Offset: 0x00075850
			public JoystickMap GetJoystickMapInstanceSavedOrDefault(int playerId, Joystick joystick, string mapCategoryName, string layoutName)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				int mapCategoryId = this.GetMapCategoryId(mapCategoryName);
				if (mapCategoryId < 0)
				{
					return null;
				}
				int layoutId = this.GetLayoutId(ControllerType.Joystick, layoutName);
				if (layoutId < 0)
				{
					return null;
				}
				return this.GetJoystickMapInstanceSavedOrDefault(playerId, joystick, mapCategoryId, layoutId);
			}

			// Token: 0x060015F9 RID: 5625 RVA: 0x00077690 File Offset: 0x00075890
			public JoystickMap GetJoystickMapInstanceSavedOrDefault(int playerId, ControllerIdentifier controllerIdentifier, int mapCategoryId, int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				Joystick joystick = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.RlEkxOznXejsVEaEPDBrHSAOjDAV(controllerIdentifier, false) as Joystick;
				if (joystick != null)
				{
					return this.GetJoystickMapInstanceSavedOrDefault(playerId, joystick, mapCategoryId, layoutId);
				}
				InputSource inputSourceType = ReInput.TFHMhtNawAIvAjtNWCBDnlGTNArU.inputSourceType;
				HardwareJoystickMap_InputManager hardwareJoystickMap_InputManager = ReInput.ciZscvxlIBcdkJAsQjtjAAvfTcvP.ntAOVqGGKGOfbRBDwsROtAjOxWbw(controllerIdentifier.hardwareTypeGuid, inputSourceType);
				if (hardwareJoystickMap_InputManager == null)
				{
					Logger.LogError("No hardware map found.");
					return null;
				}
				JoystickMap joystickMap = null;
				IControllerMapStore controllerMapStore = ReInput.userDataStore as IControllerMapStore;
				if (controllerMapStore != null)
				{
					joystickMap = controllerMapStore.LoadControllerMap(playerId, controllerIdentifier, mapCategoryId, layoutId) as JoystickMap;
				}
				if (joystickMap == null)
				{
					joystickMap = ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.keAmmcDenhmBUFsTYhLkOFtflMvy(hardwareJoystickMap_InputManager.hardwareMapIdentifier, mapCategoryId, layoutId);
				}
				if (joystickMap != null)
				{
					if (ReInput.players.GetPlayer(playerId) != null)
					{
						joystickMap.playerId = playerId;
					}
					HardwareControllerMap_Game hardwareControllerMap_Game = hardwareJoystickMap_InputManager.ToGameHardwareControllerMap();
					foreach (ActionElementMap actionElementMap in joystickMap.AllMaps)
					{
						actionElementMap.MEccwxdTtKCaixVnkRNViEysMKVF(joystickMap, hardwareControllerMap_Game);
					}
				}
				return joystickMap;
			}

			// Token: 0x060015FA RID: 5626 RVA: 0x00077794 File Offset: 0x00075994
			public JoystickMap GetJoystickMapInstanceSavedOrDefault(int playerId, ControllerIdentifier controllerIdentifier, string mapCategoryName, string layoutName)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				int mapCategoryId = this.GetMapCategoryId(mapCategoryName);
				if (mapCategoryId < 0)
				{
					return null;
				}
				int layoutId = this.GetLayoutId(ControllerType.Joystick, layoutName);
				if (layoutId < 0)
				{
					return null;
				}
				return this.GetJoystickMapInstanceSavedOrDefault(playerId, controllerIdentifier, mapCategoryId, layoutId);
			}

			// Token: 0x060015FB RID: 5627 RVA: 0x00021CC2 File Offset: 0x0001FEC2
			public CustomControllerMap GetCustomControllerMapInstanceSavedOrDefault(int playerId, CustomController customController, int mapCategoryId, int layoutId)
			{
				return this.GetControllerMapInstanceSavedOrDefault(playerId, customController, mapCategoryId, layoutId) as CustomControllerMap;
			}

			// Token: 0x060015FC RID: 5628 RVA: 0x000777D4 File Offset: 0x000759D4
			public CustomControllerMap GetCustomControllerMapInstanceSavedOrDefault(int playerId, CustomController customController, string mapCategoryName, string layoutName)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				int mapCategoryId = this.GetMapCategoryId(mapCategoryName);
				if (mapCategoryId < 0)
				{
					return null;
				}
				int layoutId = this.GetLayoutId(ControllerType.Custom, layoutName);
				if (layoutId < 0)
				{
					return null;
				}
				return this.GetCustomControllerMapInstanceSavedOrDefault(playerId, customController, mapCategoryId, layoutId);
			}

			// Token: 0x060015FD RID: 5629 RVA: 0x00077814 File Offset: 0x00075A14
			public CustomControllerMap GetCustomControllerMapInstanceSavedOrDefault(int playerId, ControllerIdentifier controllerIdentifier, int mapCategoryId, int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				CustomController customController = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.RlEkxOznXejsVEaEPDBrHSAOjDAV(controllerIdentifier, false) as CustomController;
				if (customController != null)
				{
					return this.GetCustomControllerMapInstanceSavedOrDefault(playerId, customController, mapCategoryId, layoutId);
				}
				CustomController_Editor customControllerByHardwareTypeGuid = ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetCustomControllerByHardwareTypeGuid(controllerIdentifier.hardwareTypeGuid);
				if (customControllerByHardwareTypeGuid == null)
				{
					return null;
				}
				CustomControllerMap customControllerMap = null;
				IControllerMapStore controllerMapStore = ReInput.userDataStore as IControllerMapStore;
				if (controllerMapStore != null)
				{
					customControllerMap = controllerMapStore.LoadControllerMap(playerId, controllerIdentifier, mapCategoryId, layoutId) as CustomControllerMap;
				}
				if (customControllerMap == null)
				{
					customControllerMap = ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.ubxmKdiOUkXnlyUGWFbQLBLiDeVEA(controllerIdentifier.hardwareTypeGuid, mapCategoryId, layoutId);
				}
				if (customControllerMap != null)
				{
					HardwareControllerMap_Game hardwareControllerMap_Game = customControllerByHardwareTypeGuid.CreateGameHardwareMap();
					if (hardwareControllerMap_Game == null)
					{
						Logger.LogError("No hardware map found.");
						return null;
					}
					if (ReInput.players.GetPlayer(playerId) != null)
					{
						customControllerMap.playerId = playerId;
					}
					foreach (ActionElementMap actionElementMap in customControllerMap.AllMaps)
					{
						actionElementMap.MEccwxdTtKCaixVnkRNViEysMKVF(customControllerMap, hardwareControllerMap_Game);
					}
				}
				return customControllerMap;
			}

			// Token: 0x060015FE RID: 5630 RVA: 0x00077910 File Offset: 0x00075B10
			public CustomControllerMap GetCustomControllerMapInstanceSavedOrDefault(int playerId, ControllerIdentifier controllerIdentifier, string mapCategoryName, string layoutName)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				int mapCategoryId = this.GetMapCategoryId(mapCategoryName);
				if (mapCategoryId < 0)
				{
					return null;
				}
				int layoutId = this.GetLayoutId(ControllerType.Custom, layoutName);
				if (layoutId < 0)
				{
					return null;
				}
				return this.GetCustomControllerMapInstanceSavedOrDefault(playerId, controllerIdentifier, mapCategoryId, layoutId);
			}

			// Token: 0x060015FF RID: 5631 RVA: 0x00077950 File Offset: 0x00075B50
			public KeyboardMap GetKeyboardMapInstanceSavedOrDefault(int playerId, int mapCategoryId, int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				Controller keyboard = ReInput.controllers.Keyboard;
				KeyboardMap keyboardMap = null;
				IControllerMapStore controllerMapStore = ReInput.userDataStore as IControllerMapStore;
				if (controllerMapStore != null)
				{
					keyboardMap = controllerMapStore.LoadControllerMap(playerId, keyboard.identifier, mapCategoryId, layoutId) as KeyboardMap;
				}
				if (keyboardMap == null)
				{
					keyboardMap = ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.FindKeyboardMap_Game(ReInput.controllers.Keyboard, mapCategoryId, layoutId);
				}
				if (keyboardMap != null)
				{
					Player player = ReInput.players.GetPlayer(playerId);
					if (player != null)
					{
						player.controllers.maps.oFwEfFgnmlESdpkpOewmfVhuuCKJ(keyboard, keyboardMap);
					}
					else
					{
						keyboard.oFwEfFgnmlESdpkpOewmfVhuuCKJ(keyboardMap);
					}
				}
				return keyboardMap;
			}

			// Token: 0x06001600 RID: 5632 RVA: 0x000779E0 File Offset: 0x00075BE0
			public KeyboardMap GetKeyboardMapInstanceSavedOrDefault(int playerId, string mapCategoryName, string layoutName)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				int mapCategoryId = this.GetMapCategoryId(mapCategoryName);
				if (mapCategoryId < 0)
				{
					return null;
				}
				int layoutId = this.GetLayoutId(ControllerType.Keyboard, layoutName);
				if (layoutId < 0)
				{
					return null;
				}
				return this.GetKeyboardMapInstanceSavedOrDefault(playerId, mapCategoryId, layoutId);
			}

			// Token: 0x06001601 RID: 5633 RVA: 0x00077A1C File Offset: 0x00075C1C
			public MouseMap GetMouseMapInstanceSavedOrDefault(int playerId, int mapCategoryId, int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				Controller mouse = ReInput.controllers.Mouse;
				MouseMap mouseMap = null;
				IControllerMapStore controllerMapStore = ReInput.userDataStore as IControllerMapStore;
				if (controllerMapStore != null)
				{
					mouseMap = controllerMapStore.LoadControllerMap(playerId, mouse.identifier, mapCategoryId, layoutId) as MouseMap;
				}
				if (mouseMap == null)
				{
					mouseMap = ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.FindMouseMap_Game(ReInput.controllers.Mouse, mapCategoryId, layoutId);
				}
				if (mouseMap != null)
				{
					Player player = ReInput.players.GetPlayer(playerId);
					if (player != null)
					{
						player.controllers.maps.oFwEfFgnmlESdpkpOewmfVhuuCKJ(mouse, mouseMap);
					}
					else
					{
						mouse.oFwEfFgnmlESdpkpOewmfVhuuCKJ(mouseMap);
					}
				}
				return mouseMap;
			}

			// Token: 0x06001602 RID: 5634 RVA: 0x00077AAC File Offset: 0x00075CAC
			public MouseMap GetMouseMapInstanceSavedOrDefault(int playerId, string mapCategoryName, string layoutName)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				int mapCategoryId = this.GetMapCategoryId(mapCategoryName);
				if (mapCategoryId < 0)
				{
					return null;
				}
				int layoutId = this.GetLayoutId(ControllerType.Mouse, layoutName);
				if (layoutId < 0)
				{
					return null;
				}
				return this.GetMouseMapInstanceSavedOrDefault(playerId, mapCategoryId, layoutId);
			}

			// Token: 0x06001603 RID: 5635 RVA: 0x00021CD4 File Offset: 0x0001FED4
			[Obsolete("This method has been deprecated. Use the Controller Template system instead.", false)]
			public ControllerElementIdentifier GetFirstJoystickTemplateElementIdentifier(Joystick joystick, int joystickElementIdentifierId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				if (joystick == null)
				{
					return null;
				}
				return this.ThlbpJaEofMlTqxEXsitjpDphIkm(joystick.hardwareTypeGuid, joystickElementIdentifierId);
			}

			// Token: 0x06001604 RID: 5636 RVA: 0x00077AE8 File Offset: 0x00075CE8
			private ControllerElementIdentifier ThlbpJaEofMlTqxEXsitjpDphIkm(Guid A_1, int A_2)
			{
				ControllerTemplateElementIdentifier controllerTemplateElementIdentifier = ReInput.ciZscvxlIBcdkJAsQjtjAAvfTcvP.ThlbpJaEofMlTqxEXsitjpDphIkm(A_1, A_2);
				if (controllerTemplateElementIdentifier != null)
				{
					return controllerTemplateElementIdentifier.ToControllerElementIdentifier();
				}
				return null;
			}

			// Token: 0x06001605 RID: 5637 RVA: 0x00021CF1 File Offset: 0x0001FEF1
			public ControllerTemplateMap GetControllerTemplateMapInstance(Guid templateTypeGuid, int mapCategoryId, int layoutId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.WXPkQEOOBRjtLpLomLhSsQKEWXkg(templateTypeGuid, mapCategoryId, layoutId);
			}

			// Token: 0x06001606 RID: 5638 RVA: 0x00077B10 File Offset: 0x00075D10
			public ControllerTemplateMap GetControllerTemplateMapInstance(Guid templateTypeGuid, string mapCategoryName, string layoutName)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				int mapCategoryId = this.GetMapCategoryId(mapCategoryName);
				if (mapCategoryId < 0)
				{
					return null;
				}
				int layoutId = this.GetLayoutId(ControllerType.Custom, layoutName);
				if (layoutId < 0)
				{
					return null;
				}
				return this.GetControllerTemplateMapInstance(templateTypeGuid, mapCategoryId, layoutId);
			}

			// Token: 0x06001607 RID: 5639 RVA: 0x00077B50 File Offset: 0x00075D50
			public ControllerMapLayoutManager.RuleSet GetControllerMapLayoutManagerRuleSetInstance(int id)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				ControllerMapLayoutManager_RuleSet_Editor controllerMapLayoutManagerRuleSetById = ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetControllerMapLayoutManagerRuleSetById(id);
				if (controllerMapLayoutManagerRuleSetById == null)
				{
					return null;
				}
				return controllerMapLayoutManagerRuleSetById.ToRuntime();
			}

			// Token: 0x06001608 RID: 5640 RVA: 0x00077B80 File Offset: 0x00075D80
			public ControllerMapLayoutManager.RuleSet GetControllerMapLayoutManagerRuleSetInstance(string name)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				int controllerMapLayoutManagerRuleSetId = ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetControllerMapLayoutManagerRuleSetId(name);
				if (controllerMapLayoutManagerRuleSetId < 0)
				{
					return null;
				}
				return this.GetControllerMapLayoutManagerRuleSetInstance(controllerMapLayoutManagerRuleSetId);
			}

			// Token: 0x06001609 RID: 5641 RVA: 0x00077BB0 File Offset: 0x00075DB0
			public ControllerMapEnabler.RuleSet GetControllerMapEnablerRuleSetInstance(int id)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				ControllerMapEnabler_RuleSet_Editor controllerMapEnablerRuleSetById = ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetControllerMapEnablerRuleSetById(id);
				if (controllerMapEnablerRuleSetById == null)
				{
					return null;
				}
				return controllerMapEnablerRuleSetById.ToRuntime();
			}

			// Token: 0x0600160A RID: 5642 RVA: 0x00077BE0 File Offset: 0x00075DE0
			public ControllerMapEnabler.RuleSet GetControllerMapEnablerRuleSetInstance(string name)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				int controllerMapEnablerRuleSetId = ReInput.jtSTjxxkbYiUkfvGLGsTqqDACNKDA.GetControllerMapEnablerRuleSetId(name);
				if (controllerMapEnablerRuleSetId < 0)
				{
					return null;
				}
				return this.GetControllerMapEnablerRuleSetInstance(controllerMapEnablerRuleSetId);
			}

			// Token: 0x04000C60 RID: 3168
			private static ReInput.MappingHelper GQXoVoJbibYkPJBGOGJRdCpKtITH;
		}

		// Token: 0x020001AF RID: 431
		[EditorBrowsable(1)]
		[Browsable(false)]
		public sealed class PlayerHelper : CodeHelper
		{
			// Token: 0x170004E2 RID: 1250
			// (get) Token: 0x0600160B RID: 5643 RVA: 0x00021D09 File Offset: 0x0001FF09
			internal static ReInput.PlayerHelper lIHBRWHYgHlZKFpIjrpbJIcctKUD
			{
				get
				{
					ReInput.PlayerHelper playerHelper;
					if ((playerHelper = ReInput.PlayerHelper.GQXoVoJbibYkPJBGOGJRdCpKtITH) == null)
					{
						playerHelper = (ReInput.PlayerHelper.GQXoVoJbibYkPJBGOGJRdCpKtITH = new ReInput.PlayerHelper());
					}
					return playerHelper;
				}
			}

			// Token: 0x0600160C RID: 5644 RVA: 0x00020BDC File Offset: 0x0001EDDC
			private PlayerHelper()
			{
			}

			// Token: 0x170004E3 RID: 1251
			// (get) Token: 0x0600160D RID: 5645 RVA: 0x00021D1F File Offset: 0x0001FF1F
			public int playerCount
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return 0;
					}
					return ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.ZbacbiJJOBjPXALlLmOiZCMZjPxC;
				}
			}

			// Token: 0x170004E4 RID: 1252
			// (get) Token: 0x0600160E RID: 5646 RVA: 0x00021D34 File Offset: 0x0001FF34
			public int allPlayerCount
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return 0;
					}
					return ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.gMpGKmqwDuTDsKbEQWKSOtEFVBk;
				}
			}

			// Token: 0x170004E5 RID: 1253
			// (get) Token: 0x0600160F RID: 5647 RVA: 0x00021D49 File Offset: 0x0001FF49
			public IList<Player> Players
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<Player>.EmptyReadOnlyIListT;
					}
					return ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS;
				}
			}

			// Token: 0x170004E6 RID: 1254
			// (get) Token: 0x06001610 RID: 5648 RVA: 0x00021D62 File Offset: 0x0001FF62
			public IList<Player> AllPlayers
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return EmptyObjects<Player>.EmptyReadOnlyIListT;
					}
					return ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL;
				}
			}

			// Token: 0x170004E7 RID: 1255
			// (get) Token: 0x06001611 RID: 5649 RVA: 0x00021D7B File Offset: 0x0001FF7B
			public Player SystemPlayer
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return null;
					}
					return ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.eyprSwbnyMpwhnDTrJvaSChKfteiA();
				}
			}

			// Token: 0x06001612 RID: 5650 RVA: 0x00021D90 File Offset: 0x0001FF90
			public IList<Player> GetPlayers(bool includeSystemPlayer = false)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<Player>.EmptyReadOnlyIListT;
				}
				if (!includeSystemPlayer)
				{
					return ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.TRvUaLrMncncNICwNGjxXhhpJuuS;
				}
				return ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.RxhRYJGYqAxMcgdwGoNdKfPCrZLL;
			}

			// Token: 0x06001613 RID: 5651 RVA: 0x00021DB7 File Offset: 0x0001FFB7
			public Player GetPlayer(int playerId)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.rdwEyZeVoKvhVdTZCGBTblnkIBfJc(playerId);
			}

			// Token: 0x06001614 RID: 5652 RVA: 0x00021DCD File Offset: 0x0001FFCD
			public Player GetPlayer(string name)
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.rdwEyZeVoKvhVdTZCGBTblnkIBfJc(name);
			}

			// Token: 0x06001615 RID: 5653 RVA: 0x00021D7B File Offset: 0x0001FF7B
			public Player GetSystemPlayer()
			{
				if (!ReInput.CheckInitialized())
				{
					return null;
				}
				return ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.eyprSwbnyMpwhnDTrJvaSChKfteiA();
			}

			// Token: 0x06001616 RID: 5654 RVA: 0x00021DE3 File Offset: 0x0001FFE3
			public int GetPlayerId(string playerName)
			{
				if (!ReInput.CheckInitialized())
				{
					return -1;
				}
				return ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.MTEFchGIEESgCkHCOaclEiyhXHOZB(playerName);
			}

			// Token: 0x06001617 RID: 5655 RVA: 0x00021DF9 File Offset: 0x0001FFF9
			public string[] GetPlayerNames(bool includeSystemPlayer = false)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<string>.array;
				}
				return ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.JPzCyprbTBdEVflWGYMdrJhLWNvAA(includeSystemPlayer);
			}

			// Token: 0x06001618 RID: 5656 RVA: 0x00021E13 File Offset: 0x00020013
			public string[] GetPlayerDescriptiveNames(bool includeSystemPlayer = false)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<string>.array;
				}
				return ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.BxyBvMFRFgUpKmEminXEBnfcEZCUA(includeSystemPlayer);
			}

			// Token: 0x06001619 RID: 5657 RVA: 0x00021E2D File Offset: 0x0002002D
			public int[] GetPlayerIds(bool includeSystemPlayer = false)
			{
				if (!ReInput.CheckInitialized())
				{
					return EmptyObjects<int>.array;
				}
				return ReInput.qBkPIrBdKABUjFQZiZiirjqogVQgb.XLxqrVhGwvDKwwgjfhiBnAYZeZoFA(includeSystemPlayer);
			}

			// Token: 0x04000C61 RID: 3169
			private static ReInput.PlayerHelper GQXoVoJbibYkPJBGOGJRdCpKtITH;
		}

		// Token: 0x020001B0 RID: 432
		[EditorBrowsable(1)]
		[Browsable(false)]
		public sealed class TimeHelper : CodeHelper
		{
			// Token: 0x170004E8 RID: 1256
			// (get) Token: 0x0600161A RID: 5658 RVA: 0x00021E47 File Offset: 0x00020047
			internal static ReInput.TimeHelper lIHBRWHYgHlZKFpIjrpbJIcctKUD
			{
				get
				{
					ReInput.TimeHelper timeHelper;
					if ((timeHelper = ReInput.TimeHelper.GQXoVoJbibYkPJBGOGJRdCpKtITH) == null)
					{
						timeHelper = (ReInput.TimeHelper.GQXoVoJbibYkPJBGOGJRdCpKtITH = new ReInput.TimeHelper());
					}
					return timeHelper;
				}
			}

			// Token: 0x0600161B RID: 5659 RVA: 0x00020BDC File Offset: 0x0001EDDC
			private TimeHelper()
			{
			}

			// Token: 0x170004E9 RID: 1257
			// (get) Token: 0x0600161C RID: 5660 RVA: 0x00021E5D File Offset: 0x0002005D
			public float unscaledDeltaTime
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return 0f;
					}
					return (float)ReInput.DUjuzJJSAJqJhYLEqMkjQYaCjMdp.dnBfpGttlbNhfYdhmhwiATXbAioJA;
				}
			}

			// Token: 0x170004EA RID: 1258
			// (get) Token: 0x0600161D RID: 5661 RVA: 0x00021E77 File Offset: 0x00020077
			public double unscaledTime
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return 0.0;
					}
					return ReInput.DUjuzJJSAJqJhYLEqMkjQYaCjMdp.StOBDmeuXmhgexCMvFOKQjZigjPw;
				}
			}

			// Token: 0x170004EB RID: 1259
			// (get) Token: 0x0600161E RID: 5662 RVA: 0x00021E94 File Offset: 0x00020094
			public uint currentFrame
			{
				get
				{
					if (!ReInput.CheckInitialized())
					{
						return 0U;
					}
					return ReInput.DUjuzJJSAJqJhYLEqMkjQYaCjMdp.QWiRhYxwDJvOPSdSPRgflCMHgDmV;
				}
			}

			// Token: 0x04000C62 RID: 3170
			private static ReInput.TimeHelper GQXoVoJbibYkPJBGOGJRdCpKtITH;
		}

		// Token: 0x020001B1 RID: 433
		private class uejdyfYIApSFmOmfgUVMGiHPCwhCA
		{
			// Token: 0x170004EC RID: 1260
			// (get) Token: 0x0600161F RID: 5663 RVA: 0x00021EA9 File Offset: 0x000200A9
			public double StOBDmeuXmhgexCMvFOKQjZigjPw
			{
				get
				{
					return this.RumlBnNzCianczjvcSHqKkpzHJAZ.StOBDmeuXmhgexCMvFOKQjZigjPw;
				}
			}

			// Token: 0x170004ED RID: 1261
			// (get) Token: 0x06001620 RID: 5664 RVA: 0x00021EB6 File Offset: 0x000200B6
			public double wBYhIskXfbdmVmfwLLAECdFAljPuA
			{
				get
				{
					return this.RumlBnNzCianczjvcSHqKkpzHJAZ.wBYhIskXfbdmVmfwLLAECdFAljPuA;
				}
			}

			// Token: 0x170004EE RID: 1262
			// (get) Token: 0x06001621 RID: 5665 RVA: 0x00021EC3 File Offset: 0x000200C3
			public double dnBfpGttlbNhfYdhmhwiATXbAioJA
			{
				get
				{
					return this.RumlBnNzCianczjvcSHqKkpzHJAZ.dnBfpGttlbNhfYdhmhwiATXbAioJA;
				}
			}

			// Token: 0x170004EF RID: 1263
			// (get) Token: 0x06001622 RID: 5666 RVA: 0x00021ED0 File Offset: 0x000200D0
			public float PQifocelgrVwvavRwEYhSYTTZbMqA
			{
				get
				{
					return this.RumlBnNzCianczjvcSHqKkpzHJAZ.PQifocelgrVwvavRwEYhSYTTZbMqA;
				}
			}

			// Token: 0x170004F0 RID: 1264
			// (get) Token: 0x06001623 RID: 5667 RVA: 0x00021EDD File Offset: 0x000200DD
			public float nVCLRHdsvWjLqOQbMEISyudzqry
			{
				get
				{
					return this.RumlBnNzCianczjvcSHqKkpzHJAZ.nVCLRHdsvWjLqOQbMEISyudzqry;
				}
			}

			// Token: 0x170004F1 RID: 1265
			// (get) Token: 0x06001624 RID: 5668 RVA: 0x00021EEA File Offset: 0x000200EA
			internal double ftMZJVjMKkFPldUSfVMuHAOFotpZA
			{
				get
				{
					return this.sNvzJZccNkiSNFjQnAEAtpIHhhP.elapsedSeconds + this.bOqEfunPXpHqxQAMwpozVkIwAQNC;
				}
			}

			// Token: 0x170004F2 RID: 1266
			// (get) Token: 0x06001625 RID: 5669 RVA: 0x00021EFE File Offset: 0x000200FE
			public uint QWiRhYxwDJvOPSdSPRgflCMHgDmV
			{
				get
				{
					return this.RumlBnNzCianczjvcSHqKkpzHJAZ.QWiRhYxwDJvOPSdSPRgflCMHgDmV;
				}
			}

			// Token: 0x170004F3 RID: 1267
			// (get) Token: 0x06001626 RID: 5670 RVA: 0x00021F0B File Offset: 0x0002010B
			public uint aPRBgFiztGxbgkWQOjvfWXhgKJCl
			{
				get
				{
					return this.RumlBnNzCianczjvcSHqKkpzHJAZ.aPRBgFiztGxbgkWQOjvfWXhgKJCl;
				}
			}

			// Token: 0x170004F4 RID: 1268
			// (get) Token: 0x06001627 RID: 5671 RVA: 0x00021F18 File Offset: 0x00020118
			public uint UgCtkJNdhTGBpKFsgKJGodeewwBL
			{
				get
				{
					return this.LkQxNxGEgDLzFnnSSBQSDSXKMMag;
				}
			}

			// Token: 0x06001628 RID: 5672 RVA: 0x00021F20 File Offset: 0x00020120
			public uejdyfYIApSFmOmfgUVMGiHPCwhCA()
			{
				this.sNvzJZccNkiSNFjQnAEAtpIHhhP = ReInput.uejdyfYIApSFmOmfgUVMGiHPCwhCA.ZUQgBEHIZsZUTUlRhjGZEHeeAJYH.yJBNddAklhxZMuJEUJIUTmXMoYNc;
				this.uaQAiMSRTNHttQZtFveCeMbunbih();
			}

			// Token: 0x06001629 RID: 5673 RVA: 0x00021F39 File Offset: 0x00020139
			public void woSyVCgoAClgkyxVxrzKivKLABPj()
			{
				this.bOqEfunPXpHqxQAMwpozVkIwAQNC = (double)Time.realtimeSinceStartup;
			}

			// Token: 0x0600162A RID: 5674 RVA: 0x00077C10 File Offset: 0x00075E10
			public void uaQAiMSRTNHttQZtFveCeMbunbih()
			{
				this.RumlBnNzCianczjvcSHqKkpzHJAZ = null;
				this.ihneKxdBqEbRTUTXkrVLcgIdjoGgb = new ADictionary<int, ReInput.uejdyfYIApSFmOmfgUVMGiHPCwhCA.xXgeAmTNrmreTPipwDvssUNEimddA>();
				using (TempListPool.TList<UpdateLoopType> tlist = TempListPool.GetTList<UpdateLoopType>(3))
				{
					List<UpdateLoopType> list = tlist.list;
					EnumConverter.ToUpdateLoopTypes((UpdateLoopSetting)2147483647, list);
					for (int i = 0; i < list.Count; i++)
					{
						ReInput.uejdyfYIApSFmOmfgUVMGiHPCwhCA.xXgeAmTNrmreTPipwDvssUNEimddA xXgeAmTNrmreTPipwDvssUNEimddA = new ReInput.uejdyfYIApSFmOmfgUVMGiHPCwhCA.xXgeAmTNrmreTPipwDvssUNEimddA(list[i]);
						this.ihneKxdBqEbRTUTXkrVLcgIdjoGgb.Add((int)list[i], xXgeAmTNrmreTPipwDvssUNEimddA);
						if (this.RumlBnNzCianczjvcSHqKkpzHJAZ == null)
						{
							this.RumlBnNzCianczjvcSHqKkpzHJAZ = xXgeAmTNrmreTPipwDvssUNEimddA;
						}
					}
				}
			}

			// Token: 0x0600162B RID: 5675 RVA: 0x00077CA8 File Offset: 0x00075EA8
			public void mCOoPmlqmXBcfzoXPbliQNisdEYfA(UpdateLoopType A_1)
			{
				if (this.RumlBnNzCianczjvcSHqKkpzHJAZ.KxicVKTPQnFXDetMJfdEBYeaywGdc != A_1)
				{
					this.RumlBnNzCianczjvcSHqKkpzHJAZ = this.ihneKxdBqEbRTUTXkrVLcgIdjoGgb[(int)A_1];
				}
				if (A_1 == UpdateLoopType.OnGUI && Event.current.rawType != EventType.Layout)
				{
					return;
				}
				this.RumlBnNzCianczjvcSHqKkpzHJAZ.mCOoPmlqmXBcfzoXPbliQNisdEYfA();
				this.LkQxNxGEgDLzFnnSSBQSDSXKMMag = MiscTools.Tick(this.LkQxNxGEgDLzFnnSSBQSDSXKMMag);
				ReInput.absFrame = this.LkQxNxGEgDLzFnnSSBQSDSXKMMag;
			}

			// Token: 0x04000C63 RID: 3171
			private StopwatchBase sNvzJZccNkiSNFjQnAEAtpIHhhP;

			// Token: 0x04000C64 RID: 3172
			private double bOqEfunPXpHqxQAMwpozVkIwAQNC;

			// Token: 0x04000C65 RID: 3173
			private ReInput.uejdyfYIApSFmOmfgUVMGiHPCwhCA.xXgeAmTNrmreTPipwDvssUNEimddA RumlBnNzCianczjvcSHqKkpzHJAZ;

			// Token: 0x04000C66 RID: 3174
			private ADictionary<int, ReInput.uejdyfYIApSFmOmfgUVMGiHPCwhCA.xXgeAmTNrmreTPipwDvssUNEimddA> ihneKxdBqEbRTUTXkrVLcgIdjoGgb;

			// Token: 0x04000C67 RID: 3175
			private uint LkQxNxGEgDLzFnnSSBQSDSXKMMag;

			// Token: 0x020001B2 RID: 434
			private class xXgeAmTNrmreTPipwDvssUNEimddA
			{
				// Token: 0x170004F5 RID: 1269
				// (get) Token: 0x0600162C RID: 5676 RVA: 0x00021F47 File Offset: 0x00020147
				public double StOBDmeuXmhgexCMvFOKQjZigjPw
				{
					get
					{
						return this.ArobuAcpSviRbKzEUMpchASmGRJJA;
					}
				}

				// Token: 0x170004F6 RID: 1270
				// (get) Token: 0x0600162D RID: 5677 RVA: 0x00021F4F File Offset: 0x0002014F
				public double wBYhIskXfbdmVmfwLLAECdFAljPuA
				{
					get
					{
						return this.CKyihQXfIHOdFjlPIGoONLeZHDCdA;
					}
				}

				// Token: 0x170004F7 RID: 1271
				// (get) Token: 0x0600162E RID: 5678 RVA: 0x00021F57 File Offset: 0x00020157
				public double dnBfpGttlbNhfYdhmhwiATXbAioJA
				{
					get
					{
						return this.hPvtopWHZUAjaGAYDndfkObvfAFhA;
					}
				}

				// Token: 0x170004F8 RID: 1272
				// (get) Token: 0x0600162F RID: 5679 RVA: 0x00021F5F File Offset: 0x0002015F
				public uint QWiRhYxwDJvOPSdSPRgflCMHgDmV
				{
					get
					{
						return this.ObqBRVXVCHutLQCRfHCLeKgpNnvW;
					}
				}

				// Token: 0x170004F9 RID: 1273
				// (get) Token: 0x06001630 RID: 5680 RVA: 0x00021F67 File Offset: 0x00020167
				public uint aPRBgFiztGxbgkWQOjvfWXhgKJCl
				{
					get
					{
						return this.RxXenaqsvqXrFNTYMwOewFlZaWOg;
					}
				}

				// Token: 0x170004FA RID: 1274
				// (get) Token: 0x06001631 RID: 5681 RVA: 0x00021F6F File Offset: 0x0002016F
				public float PQifocelgrVwvavRwEYhSYTTZbMqA
				{
					get
					{
						return this.iyUBLpdadvbYwCZQDxKpEgecCwdWA;
					}
				}

				// Token: 0x170004FB RID: 1275
				// (get) Token: 0x06001632 RID: 5682 RVA: 0x00021F77 File Offset: 0x00020177
				public float nVCLRHdsvWjLqOQbMEISyudzqry
				{
					get
					{
						return this.HAeVhNiQfRiogQGsRkyvHwORcdZV;
					}
				}

				// Token: 0x06001633 RID: 5683 RVA: 0x00021F7F File Offset: 0x0002017F
				public xXgeAmTNrmreTPipwDvssUNEimddA(UpdateLoopType A_1)
				{
					this.KxicVKTPQnFXDetMJfdEBYeaywGdc = A_1;
					this.AvXfEiooDWwJSGlOpITjvLgScKUD = (double)Time.realtimeSinceStartup;
					this.ObqBRVXVCHutLQCRfHCLeKgpNnvW = 0U;
				}

				// Token: 0x06001634 RID: 5684 RVA: 0x00077D10 File Offset: 0x00075F10
				public void mCOoPmlqmXBcfzoXPbliQNisdEYfA()
				{
					this.CKyihQXfIHOdFjlPIGoONLeZHDCdA = this.ArobuAcpSviRbKzEUMpchASmGRJJA;
					this.ArobuAcpSviRbKzEUMpchASmGRJJA = ReInput.realTime;
					if (this.AvXfEiooDWwJSGlOpITjvLgScKUD > this.ArobuAcpSviRbKzEUMpchASmGRJJA)
					{
						this.AvXfEiooDWwJSGlOpITjvLgScKUD = 0.0;
					}
					this.hPvtopWHZUAjaGAYDndfkObvfAFhA = this.ArobuAcpSviRbKzEUMpchASmGRJJA - this.AvXfEiooDWwJSGlOpITjvLgScKUD;
					this.AvXfEiooDWwJSGlOpITjvLgScKUD = this.ArobuAcpSviRbKzEUMpchASmGRJJA;
					this.RxXenaqsvqXrFNTYMwOewFlZaWOg = this.ObqBRVXVCHutLQCRfHCLeKgpNnvW;
					this.ObqBRVXVCHutLQCRfHCLeKgpNnvW = MiscTools.Tick(this.ObqBRVXVCHutLQCRfHCLeKgpNnvW);
					this.HAeVhNiQfRiogQGsRkyvHwORcdZV = this.iyUBLpdadvbYwCZQDxKpEgecCwdWA;
					this.iyUBLpdadvbYwCZQDxKpEgecCwdWA = ReInput.SbrrdZoHbqIKobHIUkTRRRiYdkAj();
					ReInput.previousFrame = this.RxXenaqsvqXrFNTYMwOewFlZaWOg;
					ReInput.currentFrame = this.ObqBRVXVCHutLQCRfHCLeKgpNnvW;
					ReInput.unscaledTime = this.ArobuAcpSviRbKzEUMpchASmGRJJA;
					ReInput.unscaledTimePrev = this.CKyihQXfIHOdFjlPIGoONLeZHDCdA;
					ReInput.unscaledDeltaTime = this.hPvtopWHZUAjaGAYDndfkObvfAFhA;
				}

				// Token: 0x04000C68 RID: 3176
				public readonly UpdateLoopType KxicVKTPQnFXDetMJfdEBYeaywGdc;

				// Token: 0x04000C69 RID: 3177
				private double ArobuAcpSviRbKzEUMpchASmGRJJA;

				// Token: 0x04000C6A RID: 3178
				private double CKyihQXfIHOdFjlPIGoONLeZHDCdA;

				// Token: 0x04000C6B RID: 3179
				private double hPvtopWHZUAjaGAYDndfkObvfAFhA;

				// Token: 0x04000C6C RID: 3180
				private double AvXfEiooDWwJSGlOpITjvLgScKUD;

				// Token: 0x04000C6D RID: 3181
				private uint ObqBRVXVCHutLQCRfHCLeKgpNnvW;

				// Token: 0x04000C6E RID: 3182
				private uint RxXenaqsvqXrFNTYMwOewFlZaWOg;

				// Token: 0x04000C6F RID: 3183
				private float iyUBLpdadvbYwCZQDxKpEgecCwdWA;

				// Token: 0x04000C70 RID: 3184
				private float HAeVhNiQfRiogQGsRkyvHwORcdZV;
			}

			// Token: 0x020001B3 RID: 435
			private static class ZUQgBEHIZsZUTUlRhjGZEHeeAJYH
			{
				// Token: 0x170004FC RID: 1276
				// (get) Token: 0x06001635 RID: 5685 RVA: 0x00021FA1 File Offset: 0x000201A1
				public static StopwatchBase yJBNddAklhxZMuJEUJIUTmXMoYNc
				{
					get
					{
						if (!UnityTools.isEditor && UnityTools.platform == Platform.XboxOne)
						{
							return UnityStopwatch.Global;
						}
						return Stopwatch.Global;
					}
				}

				// Token: 0x06001636 RID: 5686 RVA: 0x00021FBE File Offset: 0x000201BE
				public static StopwatchBase cAHKDQxRzrFTQhvTGuCoLfSLJeXq()
				{
					if (!UnityTools.isEditor && UnityTools.platform == Platform.XboxOne)
					{
						return new UnityStopwatch();
					}
					return new Stopwatch();
				}

				// Token: 0x06001637 RID: 5687 RVA: 0x00021FDB File Offset: 0x000201DB
				public static StopwatchBase IuVCsnNntHhYwCiOIGkINjgddJYr()
				{
					if (!UnityTools.isEditor && UnityTools.platform == Platform.XboxOne)
					{
						return UnityStopwatch.StartNew();
					}
					return Stopwatch.StartNew();
				}
			}
		}

		// Token: 0x020001B4 RID: 436
		[Browsable(false)]
		[EditorBrowsable(1)]
		public sealed class UnityTouch : CodeHelper
		{
			// Token: 0x170004FD RID: 1277
			// (get) Token: 0x06001638 RID: 5688 RVA: 0x00021FF8 File Offset: 0x000201F8
			internal static ReInput.UnityTouch lIHBRWHYgHlZKFpIjrpbJIcctKUD
			{
				get
				{
					ReInput.UnityTouch unityTouch;
					if ((unityTouch = ReInput.UnityTouch.GQXoVoJbibYkPJBGOGJRdCpKtITH) == null)
					{
						unityTouch = (ReInput.UnityTouch.GQXoVoJbibYkPJBGOGJRdCpKtITH = new ReInput.UnityTouch());
					}
					return unityTouch;
				}
			}

			// Token: 0x06001639 RID: 5689 RVA: 0x00020BDC File Offset: 0x0001EDDC
			private UnityTouch()
			{
			}

			// Token: 0x170004FE RID: 1278
			// (get) Token: 0x0600163A RID: 5690 RVA: 0x0002200E File Offset: 0x0002020E
			public int touchCount
			{
				get
				{
					return Input.touchCount;
				}
			}

			// Token: 0x170004FF RID: 1279
			// (get) Token: 0x0600163B RID: 5691 RVA: 0x00022015 File Offset: 0x00020215
			public Touch[] touches
			{
				get
				{
					return Input.touches;
				}
			}

			// Token: 0x17000500 RID: 1280
			// (get) Token: 0x0600163C RID: 5692 RVA: 0x0002201C File Offset: 0x0002021C
			// (set) Token: 0x0600163D RID: 5693 RVA: 0x00022023 File Offset: 0x00020223
			public bool simulateMouseWithTouches
			{
				get
				{
					return Input.simulateMouseWithTouches;
				}
				set
				{
					Input.simulateMouseWithTouches = value;
				}
			}

			// Token: 0x17000501 RID: 1281
			// (get) Token: 0x0600163E RID: 5694 RVA: 0x0002202B File Offset: 0x0002022B
			// (set) Token: 0x0600163F RID: 5695 RVA: 0x00022032 File Offset: 0x00020232
			public bool multiTouchEnabled
			{
				get
				{
					return Input.multiTouchEnabled;
				}
				set
				{
					Input.multiTouchEnabled = value;
				}
			}

			// Token: 0x06001640 RID: 5696 RVA: 0x0002203A File Offset: 0x0002023A
			public Touch GetTouch(int index)
			{
				return Input.GetTouch(index);
			}

			// Token: 0x04000C71 RID: 3185
			private static ReInput.UnityTouch GQXoVoJbibYkPJBGOGJRdCpKtITH;
		}

		// Token: 0x020001B5 RID: 437
		internal class HBuHxUHhwbvJsXeEDDmahgZCtoJq
		{
			// Token: 0x17000502 RID: 1282
			// (get) Token: 0x06001641 RID: 5697 RVA: 0x00022042 File Offset: 0x00020242
			public int zaOnCmmSXherYfgYdwYAbKwOmoWC
			{
				get
				{
					return this.MBKPGnsmWITeQzpVYXKIVMRnuyuc;
				}
			}

			// Token: 0x06001642 RID: 5698 RVA: 0x00077DDC File Offset: 0x00075FDC
			public HBuHxUHhwbvJsXeEDDmahgZCtoJq()
			{
				List<ValueWatcher> list = new List<ValueWatcher>();
				list.Add(this.ZMsrlLxMmLGpbiaOyWJARAAinyvR = new ValueWatcher<bool>(true, false));
				list.Add(this.yUjRwPfQkHIhytOjGnWUiTKxERJb = new ValueWatcher<bool>(false, false));
				list.Add(this.JnKtyMUhaBQbZwVasfsLesieBGZq = new ValueWatcher<bool>(Screen.fullScreen, new Func<bool>(ReInput.HBuHxUHhwbvJsXeEDDmahgZCtoJq.PDjtsHYLksKZwCAhiqlqiFHnutvV.<>9.WvyTiNAuEmzCHMOQpdjnNIJrIzxg), false));
				list.Add(this.ymyHGBwxiqbynhlrpTaQJMIuiveX = new ValueWatcher<bool>(Application.runInBackground, new Func<bool>(ReInput.HBuHxUHhwbvJsXeEDDmahgZCtoJq.PDjtsHYLksKZwCAhiqlqiFHnutvV.<>9.IksaVXSlwNOiYxEdpkZCiTbckbOP), false));
				list.Add(this.yMSwrFLNXShelLYKzMiHzhkkpVgS = new ValueWatcher<int>((int)Screen.fullScreenMode, new Func<int>(ReInput.HBuHxUHhwbvJsXeEDDmahgZCtoJq.PDjtsHYLksKZwCAhiqlqiFHnutvV.<>9.XskHawSfQYaVDYDQKcjIALaTipFbA), false));
				list.Add(this.dnBfpGttlbNhfYdhmhwiATXbAioJA = new ValueWatcher<float>(Time.unscaledDeltaTime, new Func<float>(ReInput.HBuHxUHhwbvJsXeEDDmahgZCtoJq.PDjtsHYLksKZwCAhiqlqiFHnutvV.<>9.plhaitBiNKeEtFjPmuyVvoTpsoBaA), false));
				list.Add(this.vvwSuWpgXDgAKJuapUBLaBbGreIN = new ValueWatcher<bool>(MathTools.ApproximatelyZero(Time.timeScale), new Func<bool>(ReInput.HBuHxUHhwbvJsXeEDDmahgZCtoJq.PDjtsHYLksKZwCAhiqlqiFHnutvV.<>9.UazCFHjpEDYJWAffVedOcfSiAEPhB), MathTools.ApproximatelyZero(Time.timeScale)));
				List<ValueWatcher> list2 = list;
				if (ReInput.editorPlatform != EditorPlatform.None)
				{
					list2.Add(this.FfUUWNBuOVeZfCEazjBrqsWvvTju = new ValueWatcher<string>(UnityTools.externalTools.GetFocusedEditorWindowTitle(), new Func<string>(ReInput.HBuHxUHhwbvJsXeEDDmahgZCtoJq.PDjtsHYLksKZwCAhiqlqiFHnutvV.<>9.tVWkktJujmHYhahbXlapicPuTczR), false));
				}
				this.VPuWLcbHVLBKZYrCLCYRcqveyhEx = list2.ToArray();
				this.mCOoPmlqmXBcfzoXPbliQNisdEYfA();
			}

			// Token: 0x06001643 RID: 5699 RVA: 0x00077FA8 File Offset: 0x000761A8
			public void mCOoPmlqmXBcfzoXPbliQNisdEYfA()
			{
				for (int i = 0; i < this.VPuWLcbHVLBKZYrCLCYRcqveyhEx.Length; i++)
				{
					this.VPuWLcbHVLBKZYrCLCYRcqveyhEx[i].Update();
				}
				this.MBKPGnsmWITeQzpVYXKIVMRnuyuc = Time.frameCount;
			}

			// Token: 0x06001644 RID: 5700 RVA: 0x00077FE4 File Offset: 0x000761E4
			public void rYYNFKfUleaMZIeVMWKIKjFzpzEd()
			{
				for (int i = 0; i < this.VPuWLcbHVLBKZYrCLCYRcqveyhEx.Length; i++)
				{
					this.VPuWLcbHVLBKZYrCLCYRcqveyhEx[i].TriggerEvent();
				}
			}

			// Token: 0x04000C72 RID: 3186
			public readonly ValueWatcher<bool> ZMsrlLxMmLGpbiaOyWJARAAinyvR;

			// Token: 0x04000C73 RID: 3187
			public readonly ValueWatcher<bool> yUjRwPfQkHIhytOjGnWUiTKxERJb;

			// Token: 0x04000C74 RID: 3188
			public readonly ValueWatcher<bool> JnKtyMUhaBQbZwVasfsLesieBGZq;

			// Token: 0x04000C75 RID: 3189
			public readonly ValueWatcher<bool> ymyHGBwxiqbynhlrpTaQJMIuiveX;

			// Token: 0x04000C76 RID: 3190
			public readonly ValueWatcher<int> yMSwrFLNXShelLYKzMiHzhkkpVgS;

			// Token: 0x04000C77 RID: 3191
			public readonly ValueWatcher<float> dnBfpGttlbNhfYdhmhwiATXbAioJA;

			// Token: 0x04000C78 RID: 3192
			public readonly ValueWatcher<string> FfUUWNBuOVeZfCEazjBrqsWvvTju;

			// Token: 0x04000C79 RID: 3193
			public readonly ValueWatcher<bool> vvwSuWpgXDgAKJuapUBLaBbGreIN;

			// Token: 0x04000C7A RID: 3194
			private int MBKPGnsmWITeQzpVYXKIVMRnuyuc;

			// Token: 0x04000C7B RID: 3195
			private readonly ValueWatcher[] VPuWLcbHVLBKZYrCLCYRcqveyhEx;

			// Token: 0x020001B6 RID: 438
			[CompilerGenerated]
			[Serializable]
			private sealed class PDjtsHYLksKZwCAhiqlqiFHnutvV
			{
				// Token: 0x06001647 RID: 5703 RVA: 0x00022056 File Offset: 0x00020256
				internal bool WvyTiNAuEmzCHMOQpdjnNIJrIzxg()
				{
					return Screen.fullScreen;
				}

				// Token: 0x06001648 RID: 5704 RVA: 0x0002205D File Offset: 0x0002025D
				internal bool IksaVXSlwNOiYxEdpkZCiTbckbOP()
				{
					return Application.runInBackground;
				}

				// Token: 0x06001649 RID: 5705 RVA: 0x00022064 File Offset: 0x00020264
				internal int XskHawSfQYaVDYDQKcjIALaTipFbA()
				{
					return (int)Screen.fullScreenMode;
				}

				// Token: 0x0600164A RID: 5706 RVA: 0x0002206B File Offset: 0x0002026B
				internal float plhaitBiNKeEtFjPmuyVvoTpsoBaA()
				{
					return Time.unscaledDeltaTime;
				}

				// Token: 0x0600164B RID: 5707 RVA: 0x00022072 File Offset: 0x00020272
				internal bool UazCFHjpEDYJWAffVedOcfSiAEPhB()
				{
					return MathTools.ApproximatelyZero(Time.timeScale);
				}

				// Token: 0x0600164C RID: 5708 RVA: 0x0002207E File Offset: 0x0002027E
				internal string tVWkktJujmHYhahbXlapicPuTczR()
				{
					return UnityTools.externalTools.GetFocusedEditorWindowTitle();
				}

				// Token: 0x04000C7C RID: 3196
				public static readonly ReInput.HBuHxUHhwbvJsXeEDDmahgZCtoJq.PDjtsHYLksKZwCAhiqlqiFHnutvV <>9 = new ReInput.HBuHxUHhwbvJsXeEDDmahgZCtoJq.PDjtsHYLksKZwCAhiqlqiFHnutvV();

				// Token: 0x04000C7D RID: 3197
				public static Func<bool> <>9__12_1;

				// Token: 0x04000C7E RID: 3198
				public static Func<bool> <>9__12_2;

				// Token: 0x04000C7F RID: 3199
				public static Func<int> <>9__12_3;

				// Token: 0x04000C80 RID: 3200
				public static Func<float> <>9__12_4;

				// Token: 0x04000C81 RID: 3201
				public static Func<bool> <>9__12_5;

				// Token: 0x04000C82 RID: 3202
				public static Func<string> <>9__12_0;
			}
		}

		// Token: 0x020001B7 RID: 439
		[CompilerGenerated]
		[Serializable]
		private sealed class tuieVOeOBRiPgFEsWrAKVLvLePRl
		{
			// Token: 0x0600164F RID: 5711 RVA: 0x00022096 File Offset: 0x00020296
			internal void OSnESRxvqqdTGceibwISkFjPMoLAA(Exception A_1)
			{
				ReInput.HandleCallbackException("", A_1);
			}

			// Token: 0x06001650 RID: 5712 RVA: 0x000220A3 File Offset: 0x000202A3
			internal void CSEwTsnbtuzUTYGCXSzlvmCxnawi(Exception A_1)
			{
				ReInput.HandleCallbackException("Rewired.ReInput.ControllerConnectedEvent", A_1);
			}

			// Token: 0x06001651 RID: 5713 RVA: 0x000220B0 File Offset: 0x000202B0
			internal void YNeiWeMAUSFNchaOTBUcRFcTbjozA(Exception A_1)
			{
				ReInput.HandleCallbackException("Rewired.ReInput.ControllerPreDisconnectEvent", A_1);
			}

			// Token: 0x06001652 RID: 5714 RVA: 0x000220BD File Offset: 0x000202BD
			internal void DREXoZbkcBVEKVgsagbfRdHzVISk(Exception A_1)
			{
				ReInput.HandleCallbackException("Rewired.ReInput.ControllerDisconnectedEvent", A_1);
			}

			// Token: 0x06001653 RID: 5715 RVA: 0x000220CA File Offset: 0x000202CA
			internal void tTOgKFJkHeHSbJqdGkwPOoKVdxtf(Exception A_1)
			{
				ReInput.HandleCallbackException("Rewired.ReInput.InputSourceUpdateEvent", A_1);
			}

			// Token: 0x06001654 RID: 5716 RVA: 0x000220D7 File Offset: 0x000202D7
			internal void bbuFZEqXNkBdIjPMSKEaEkrxJvcHA(Exception A_1)
			{
				ReInput.HandleCallbackException("Rewired.ReInput.EditorRecompileEvent", A_1);
			}

			// Token: 0x06001655 RID: 5717 RVA: 0x000220E4 File Offset: 0x000202E4
			internal void LSCnxdEjuSBCmLUugHctqhLGZBFd(Exception A_1)
			{
				ReInput.HandleCallbackException("Rewired.ReInput.PreShutDownEvent", A_1);
			}

			// Token: 0x06001656 RID: 5718 RVA: 0x000220F1 File Offset: 0x000202F1
			internal void mduddUClmAKMHsaSVLVoQjxeInCH(Exception A_1)
			{
				ReInput.HandleCallbackException("Rewired.ReInput.ShutDownEvent", A_1);
			}

			// Token: 0x06001657 RID: 5719 RVA: 0x000220FE File Offset: 0x000202FE
			internal void NNHuzmKXpXfwwJxbMCuBeLPGImbH(Exception A_1)
			{
				ReInput.HandleCallbackException("Rewired.ReInput.InitializedEvent", A_1);
			}

			// Token: 0x06001658 RID: 5720 RVA: 0x0002210B File Offset: 0x0002030B
			internal bool VKEvctGZQdEpqywYljLjWLHdBiHt()
			{
				return ReInput.isUnityEditorFocused && ReInput.isAllowedEditorWindowFocused;
			}

			// Token: 0x04000C83 RID: 3203
			public static readonly ReInput.tuieVOeOBRiPgFEsWrAKVLvLePRl <>9 = new ReInput.tuieVOeOBRiPgFEsWrAKVLvLePRl();

			// Token: 0x04000C84 RID: 3204
			public static Func<bool> <>9__228_0;
		}
	}
}
