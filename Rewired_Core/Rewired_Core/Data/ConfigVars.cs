using System;
using System.Collections.Generic;
using Rewired.Config;
using Rewired.Platforms;
using Rewired.Utils;
using Rewired.Utils.Attributes;
using Rewired.Utils.Classes.Data;

namespace Rewired.Data
{
	// Token: 0x02000248 RID: 584
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[Serializable]
	public sealed class ConfigVars : IConfigVars_Internal
	{
		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x060019D5 RID: 6613 RVA: 0x0007DD30 File Offset: 0x0007BF30
		private Dictionary<int, ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE> platformVarsDict
		{
			get
			{
				Dictionary<int, ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE> dictionary;
				if ((dictionary = this.__platformVarsDict) == null)
				{
					Dictionary<int, ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE> dictionary2 = new Dictionary<int, ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE>();
					dictionary2.Add(1, new ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE(() => this.GetOrCreatePlatformVars<ConfigVars.PlatformVars_WindowsStandalone>(ref this.platformVars_windowsStandalone), "platformVars_windowsStandalone"));
					dictionary2.Add(29, new ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE(() => this.GetOrCreatePlatformVars<ConfigVars.PlatformVars_WindowsUWP>(ref this.platformVars_windowsUWP), "platformVars_windowsUWP"));
					dictionary2.Add(6, new ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE(() => this.GetOrCreatePlatformVars<ConfigVars.PlatformVars_LinuxStandalone>(ref this.platformVars_linuxStandalone), "platformVars_linuxStandalone"));
					dictionary2.Add(4, new ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE(() => this.GetOrCreatePlatformVars<ConfigVars.PlatformVars_OSXStandalone>(ref this.platformVars_osxStandalone), "platformVars_osxStandalone"));
					dictionary2.Add(5, new ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE(() => this.GetOrCreatePlatformVars<ConfigVars.PlatformVars>(ref this.platformVars_iOS), "platformVars_iOS"));
					dictionary2.Add(28, new ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE(() => this.GetOrCreatePlatformVars<ConfigVars.PlatformVars>(ref this.platformVars_tvOS), "platformVars_tvOS"));
					dictionary2.Add(13, new ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE(() => this.GetOrCreatePlatformVars<ConfigVars.PlatformVars>(ref this.platformVars_ps4), "platformVars_ps4"));
					dictionary2.Add(106, new ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE(() => this.GetOrCreatePlatformVars<ConfigVars.PlatformVars_PS5>(ref this.platformVars_ps5), "platformVars_ps5"));
					dictionary2.Add(15, new ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE(() => this.GetOrCreatePlatformVars<ConfigVars.PlatformVars>(ref this.platformVars_psVita), "platformVars_psVita"));
					dictionary2.Add(14, new ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE(() => this.GetOrCreatePlatformVars<ConfigVars.PlatformVars>(ref this.platformVars_psVita), "platformVars_psVita"));
					dictionary2.Add(32, new ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE(() => this.GetOrCreatePlatformVars<ConfigVars.PlatformVars>(ref this.platformVars_switch), "platformVars_switch"));
					dictionary2.Add(11, new ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE(() => this.GetOrCreatePlatformVars<ConfigVars.PlatformVars>(ref this.platformVars_xboxOne), "platformVars_xboxOne"));
					dictionary2.Add(104, new ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE(() => this.GetOrCreatePlatformVars<ConfigVars.PlatformVars_GameCoreXboxOne>(ref this.platformVars_gameCoreXboxOne), "platformVars_gameCoreXboxOne"));
					dictionary2.Add(105, new ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE(() => this.GetOrCreatePlatformVars<ConfigVars.PlatformVars_GameCoreScarlett>(ref this.platformVars_gameCoreScarlett), "platformVars_gameCoreScarlett"));
					dictionary2.Add(19, new ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE(() => this.GetOrCreatePlatformVars<ConfigVars.PlatformVars>(ref this.platformVars_webGL), "platformVars_webGL"));
					dictionary2.Add(103, new ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE(() => this.GetOrCreatePlatformVars<ConfigVars.PlatformVars_Stadia>(ref this.platformVars_stadia), "platformVars_stadia"));
					dictionary2.Add(7, new ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE(() => this.GetOrCreatePlatformVars<ConfigVars.PlatformVars>(ref this.platformVars_android), "platformVars_android"));
					Dictionary<int, ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE> dictionary3 = dictionary2;
					this.__platformVarsDict = dictionary2;
					dictionary = dictionary3;
				}
				return dictionary;
			}
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x060019D6 RID: 6614 RVA: 0x0007DF54 File Offset: 0x0007C154
		private Dictionary<int, ConfigVars.QsDefzIUUZYbsjOINxGIaDBeyOac> getSetPlatformVariableDict
		{
			get
			{
				Dictionary<int, ConfigVars.QsDefzIUUZYbsjOINxGIaDBeyOac> dictionary;
				if ((dictionary = this.__getSetPlatformVariableDict) == null)
				{
					Dictionary<int, ConfigVars.QsDefzIUUZYbsjOINxGIaDBeyOac> dictionary2 = new Dictionary<int, ConfigVars.QsDefzIUUZYbsjOINxGIaDBeyOac>();
					dictionary2.Add(0, new ConfigVars.QsDefzIUUZYbsjOINxGIaDBeyOac((Platform p) => this.GetPlatformVars(p).disableKeyboard, delegate(Platform platform, object value)
					{
						this.GetPlatformVars(platform).disableKeyboard = (bool)value;
					}));
					dictionary2.Add(2, new ConfigVars.QsDefzIUUZYbsjOINxGIaDBeyOac((Platform p) => this.GetPlatformVars(p).disableMouse, delegate(Platform platform, object value)
					{
						this.GetPlatformVars(platform).disableMouse = (bool)value;
					}));
					dictionary2.Add(1, new ConfigVars.QsDefzIUUZYbsjOINxGIaDBeyOac((Platform platform) => this.GetPlatformVars(platform).ignoreInputWhenAppNotInFocus, delegate(Platform platform, object value)
					{
						this.GetPlatformVars(platform).ignoreInputWhenAppNotInFocus = (bool)value;
					}));
					Dictionary<int, ConfigVars.QsDefzIUUZYbsjOINxGIaDBeyOac> dictionary3 = dictionary2;
					this.__getSetPlatformVariableDict = dictionary2;
					dictionary = dictionary3;
				}
				return dictionary;
			}
		}

		// Token: 0x060019D7 RID: 6615 RVA: 0x0007DFE8 File Offset: 0x0007C1E8
		[Preserve]
		public ConfigVars()
		{
		}

		// Token: 0x060019D8 RID: 6616 RVA: 0x0007E060 File Offset: 0x0007C260
		internal bool DoesPlatformUseFallback(Platform platform, WebplayerPlatform webplayerPlatform, bool isEditor)
		{
			if (this.alwaysUseUnityInput)
			{
				return true;
			}
			if (!isEditor && webplayerPlatform != WebplayerPlatform.None)
			{
				return true;
			}
			if (platform <= Platform.Linux)
			{
				if (platform == Platform.Windows)
				{
					return this.windowsStandalonePrimaryInputSource == WindowsStandalonePrimaryInputSource.Unity;
				}
				if (platform == Platform.OSX)
				{
					return this.osx_primaryInputSource == OSXStandalonePrimaryInputSource.Unity;
				}
				if (platform == Platform.Linux)
				{
					return this.linux_primaryInputSource == LinuxStandalonePrimaryInputSource.Unity;
				}
			}
			else if (platform <= Platform.PS4)
			{
				if (platform == Platform.XboxOne)
				{
					return this.xboxOne_primaryInputSource == XboxOnePrimaryInputSource.Unity;
				}
				if (platform == Platform.PS4)
				{
					return this.ps4_primaryInputSource == PS4PrimaryInputSource.Unity;
				}
			}
			else
			{
				if (platform == Platform.WebGL)
				{
					return this.webGL_primaryInputSource == WebGLPrimaryInputSource.Unity;
				}
				if (platform == Platform.WindowsUWP)
				{
					return this.windowsUWP_primaryInputSource == WindowsUWPPrimaryInputSource.Unity;
				}
			}
			return false;
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x0007E0FC File Offset: 0x0007C2FC
		internal bool DoesPlatformUseSDL2(Platform platform, WebplayerPlatform webplayerPlatform, bool isEditor)
		{
			if (this.alwaysUseUnityInput)
			{
				return false;
			}
			if (!isEditor && webplayerPlatform != WebplayerPlatform.None)
			{
				return false;
			}
			if (platform == Platform.Windows)
			{
				return this.windowsStandalonePrimaryInputSource == WindowsStandalonePrimaryInputSource.SDL2;
			}
			if (platform != Platform.OSX)
			{
				return platform == Platform.Linux && this.linux_primaryInputSource == LinuxStandalonePrimaryInputSource.SDL2;
			}
			return this.osx_primaryInputSource == OSXStandalonePrimaryInputSource.SDL2;
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x0007E14C File Offset: 0x0007C34C
		internal string GetDebugConfigSettings()
		{
			string text = "";
			Platform platform = UnityTools.platform;
			if (platform <= Platform.XboxOne)
			{
				if (platform <= Platform.OSX)
				{
					if (platform != Platform.Windows)
					{
						if (platform == Platform.OSX)
						{
							text = text + "Primary input source: " + this.osx_primaryInputSource.ToString() + "\n";
						}
					}
					else
					{
						text = text + "Primary input source: " + this.windowsStandalonePrimaryInputSource.ToString() + "\n";
						text = text + "Use XInput: " + this.useXInput.ToString() + "\n";
					}
				}
				else if (platform != Platform.Linux)
				{
					if (platform == Platform.XboxOne)
					{
						text = text + "Primary input source: " + this.xboxOne_primaryInputSource.ToString() + "\n";
					}
				}
				else
				{
					text = text + "Primary input source: " + this.linux_primaryInputSource.ToString() + "\n";
				}
			}
			else if (platform <= Platform.WebGL)
			{
				if (platform != Platform.PS4)
				{
					if (platform == Platform.WebGL)
					{
						text = text + "Primary input source: " + this.webGL_primaryInputSource.ToString() + "\n";
					}
				}
				else
				{
					text = text + "Primary input source: " + this.ps4_primaryInputSource.ToString() + "\n";
				}
			}
			else if (platform != Platform.WindowsUWP)
			{
				switch (platform)
				{
				case Platform.Stadia:
					text = text + "Primary input source: " + this.stadia_primaryInputSource.ToString() + "\n";
					break;
				case Platform.GameCoreXboxOne:
					text = text + "Primary input source: " + this.gameCoreXboxOne_primaryInputSource.ToString() + "\n";
					break;
				case Platform.GameCoreScarlett:
					text = text + "Primary input source: " + this.gameCoreScarlett_primaryInputSource.ToString() + "\n";
					break;
				case Platform.PS5:
					text = text + "Primary input source: " + this.ps5_primaryInputSource.ToString() + "\n";
					break;
				}
			}
			else
			{
				text = text + "Primary input source: " + this.windowsUWP_primaryInputSource.ToString() + "\n";
			}
			text = text + "Native mouse handling: " + this.GetPlatformVar_useNativeMouse().ToString() + "\n";
			text = text + "Enhanced device support: " + this.GetPlatformVar_useEnhancedDeviceSupport().ToString() + "\n";
			if (UnityTools.isAndroidPlatform)
			{
				text = text + "Android: Support Unknown Gamepads: " + this.android_supportUnknownGamepads.ToString() + "\n";
			}
			return text;
		}

		// Token: 0x060019DB RID: 6619 RVA: 0x0002364E File Offset: 0x0002184E
		[CustomObfuscation(rename = false)]
		internal string GetPlatformVarsRelPath(Platform platform)
		{
			if (this.platformVarsDict.ContainsKey((int)platform))
			{
				return this.platformVarsDict[(int)platform].fViCubFnucMCmkrmmwIoFrdlkAXk;
			}
			throw new NotImplementedException();
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x0007E3F0 File Offset: 0x0007C5F0
		[CustomObfuscation(rename = false)]
		internal ConfigVars.PlatformVars GetPlatformVars(Platform platform)
		{
			ConfigVars.PlatformVars platformVars;
			if (this.platformVarsDict.ContainsKey((int)platform))
			{
				platformVars = this.platformVarsDict[(int)platform].ZGySrYPlpSDniCbVPPCJOPsWqMGD.Invoke();
			}
			else
			{
				platformVars = this.GetOrCreatePlatformVars<ConfigVars.PlatformVars>(ref this.platformVars_unknown);
			}
			if (platformVars == null)
			{
				platformVars = new ConfigVars.PlatformVars();
			}
			return platformVars;
		}

		// Token: 0x060019DD RID: 6621 RVA: 0x00023675 File Offset: 0x00021875
		[CustomObfuscation(rename = false)]
		internal T Editor_GetAllSerializedPlatformVar<T>(ConfigVars.AllPlatformVar var)
		{
			if (typeof(T) == typeof(MultiBoolValue))
			{
				return (T)((object)this.GetAllSerializedPlatformVar_multiBool(var));
			}
			throw new NotImplementedException();
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x0007E43C File Offset: 0x0007C63C
		[CustomObfuscation(rename = false)]
		internal void Editor_SetAllSerializedPlatformVar(ConfigVars.AllPlatformVar var, object value)
		{
			foreach (KeyValuePair<int, ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE> keyValuePair in this.platformVarsDict)
			{
				if (this.getSetPlatformVariableDict.ContainsKey((int)var))
				{
					this.getSetPlatformVariableDict[(int)var].JiHpsAtnxKpyBapUEZGGLdtGCeOH.Invoke((Platform)keyValuePair.Key, value);
				}
			}
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x000236A4 File Offset: 0x000218A4
		internal bool GetPlatformVar_disableKeyboard()
		{
			return this.GetPlatformVars().disableKeyboard;
		}

		// Token: 0x060019E0 RID: 6624 RVA: 0x0007E4B4 File Offset: 0x0007C6B4
		internal bool SetPlatformVar_disableKeyboard(bool value)
		{
			this.GetPlatformVars().disableKeyboard = value;
			return value;
		}

		// Token: 0x060019E1 RID: 6625 RVA: 0x000236B1 File Offset: 0x000218B1
		internal bool GetPlatformVar_disableMouse()
		{
			return this.GetPlatformVars().disableMouse;
		}

		// Token: 0x060019E2 RID: 6626 RVA: 0x0007E4D0 File Offset: 0x0007C6D0
		internal bool SetPlatformVar_disableMouse(bool value)
		{
			this.GetPlatformVars().disableMouse = value;
			return value;
		}

		// Token: 0x060019E3 RID: 6627 RVA: 0x000236BE File Offset: 0x000218BE
		internal bool GetPlatformVar_ignoreInputWhenAppNotInFocus()
		{
			return this.GetPlatformVars().ignoreInputWhenAppNotInFocus;
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x0007E4EC File Offset: 0x0007C6EC
		internal bool GetPlatformVar_useEnhancedDeviceSupport()
		{
			Platform effectivePlatform = UnityTools.effectivePlatform;
			ConfigVars.PlatformVars platformVars = this.GetPlatformVars(effectivePlatform);
			if (effectivePlatform == Platform.Windows)
			{
				return this.useEnhancedDeviceSupport;
			}
			if (effectivePlatform != Platform.OSX)
			{
				return effectivePlatform == Platform.Linux && platformVars is ConfigVars.PlatformVars_LinuxStandalone && (platformVars as ConfigVars.PlatformVars_LinuxStandalone).useEnhancedDeviceSupport;
			}
			return this.osxStandalone_useEnhancedDeviceSupport;
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x0007E53C File Offset: 0x0007C73C
		internal bool GetPlatformVar_useNativeMouse()
		{
			Platform effectivePlatform = UnityTools.effectivePlatform;
			ConfigVars.PlatformVars platformVars = this.GetPlatformVars(effectivePlatform);
			if (platformVars == null)
			{
				return false;
			}
			if (effectivePlatform != Platform.Windows)
			{
				return effectivePlatform == Platform.Stadia && (!(platformVars is ConfigVars.PlatformVars_Stadia) || (platformVars as ConfigVars.PlatformVars_Stadia).useNativeMouse);
			}
			return this.useNativeMouse;
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x0007E588 File Offset: 0x0007C788
		internal bool GetPlatformVar_useNativeKeyboard()
		{
			Platform effectivePlatform = UnityTools.effectivePlatform;
			ConfigVars.PlatformVars platformVars = this.GetPlatformVars(effectivePlatform);
			if (platformVars == null)
			{
				return false;
			}
			if (effectivePlatform != Platform.Windows)
			{
				return effectivePlatform == Platform.Stadia && (!(platformVars is ConfigVars.PlatformVars_Stadia) || (platformVars as ConfigVars.PlatformVars_Stadia).useNativeKeyboard);
			}
			return !(platformVars is ConfigVars.PlatformVars_WindowsStandalone) || (platformVars as ConfigVars.PlatformVars_WindowsStandalone).useNativeKeyboard;
		}

		// Token: 0x060019E7 RID: 6631 RVA: 0x0007E5E0 File Offset: 0x0007C7E0
		internal int GetPlatformVar_joystickRefreshRate()
		{
			Platform effectivePlatform = UnityTools.effectivePlatform;
			ConfigVars.PlatformVars platformVars = this.GetPlatformVars(effectivePlatform);
			if (platformVars == null)
			{
				return 240;
			}
			if (effectivePlatform != Platform.Windows)
			{
				return 240;
			}
			if (!(platformVars is ConfigVars.PlatformVars_WindowsStandalone))
			{
				return 240;
			}
			return (platformVars as ConfigVars.PlatformVars_WindowsStandalone).joystickRefreshRate;
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x0007E628 File Offset: 0x0007C828
		internal bool GetPlatformVar_assignJoysticksBySystemId()
		{
			Platform effectivePlatform = UnityTools.effectivePlatform;
			ConfigVars.PlatformVars platformVars = this.GetPlatformVars(effectivePlatform);
			if (platformVars == null)
			{
				return false;
			}
			if (effectivePlatform == Platform.OSX)
			{
				return platformVars is ConfigVars.PlatformVars_OSXStandalone && (platformVars as ConfigVars.PlatformVars_OSXStandalone).assignJoysticksByUserId;
			}
			if (effectivePlatform == Platform.PS4)
			{
				return this.ps4_assignJoysticksByPS4JoyId;
			}
			switch (effectivePlatform)
			{
			case Platform.GameCoreXboxOne:
				return platformVars is ConfigVars.PlatformVars_GameCoreXboxOne && (platformVars as ConfigVars.PlatformVars_GameCoreXboxOne).assignJoysticksByUserId;
			case Platform.GameCoreScarlett:
				return platformVars is ConfigVars.PlatformVars_GameCoreScarlett && (platformVars as ConfigVars.PlatformVars_GameCoreScarlett).assignJoysticksByUserId;
			case Platform.PS5:
				return platformVars is ConfigVars.PlatformVars_PS5 && (platformVars as ConfigVars.PlatformVars_PS5).assignJoysticksByPS5JoyId;
			default:
				return false;
			}
		}

		// Token: 0x060019E9 RID: 6633 RVA: 0x0007E6C8 File Offset: 0x0007C8C8
		internal bool GetPlatformVar_useAppleGameController()
		{
			Platform effectivePlatform = UnityTools.effectivePlatform;
			ConfigVars.PlatformVars platformVars = this.GetPlatformVars(effectivePlatform);
			return platformVars != null && effectivePlatform == Platform.OSX && platformVars is ConfigVars.PlatformVars_OSXStandalone && (platformVars as ConfigVars.PlatformVars_OSXStandalone).useAppleGameController;
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x0007E704 File Offset: 0x0007C904
		internal bool GetPlatformVar_useWindowsGamingInput()
		{
			Platform effectivePlatform = UnityTools.effectivePlatform;
			ConfigVars.PlatformVars platformVars = this.GetPlatformVars(effectivePlatform);
			return platformVars != null && effectivePlatform == Platform.Windows && platformVars is ConfigVars.PlatformVars_WindowsStandalone && (platformVars as ConfigVars.PlatformVars_WindowsStandalone).useWindowsGamingInput;
		}

		// Token: 0x060019EB RID: 6635 RVA: 0x000236CB File Offset: 0x000218CB
		internal bool SetPlatformVar_ignoreInputWhenAppNotInFocus(bool value)
		{
			if (this.GetPlatformVars().ignoreInputWhenAppNotInFocus == value)
			{
				return false;
			}
			this.GetPlatformVars().ignoreInputWhenAppNotInFocus = value;
			return true;
		}

		// Token: 0x060019EC RID: 6636 RVA: 0x0007E740 File Offset: 0x0007C940
		internal bool SetPlatformVar_useEnhancedDeviceSupport(bool value)
		{
			Platform effectivePlatform = UnityTools.effectivePlatform;
			ConfigVars.PlatformVars platformVars = this.GetPlatformVars(effectivePlatform);
			if (effectivePlatform != Platform.Windows)
			{
				if (effectivePlatform != Platform.OSX)
				{
					if (effectivePlatform != Platform.Linux)
					{
						return false;
					}
					if (platformVars is ConfigVars.PlatformVars_LinuxStandalone)
					{
						(platformVars as ConfigVars.PlatformVars_LinuxStandalone).useEnhancedDeviceSupport = value;
					}
					return true;
				}
				else
				{
					if (this.osxStandalone_useEnhancedDeviceSupport == value)
					{
						return false;
					}
					this.osxStandalone_useEnhancedDeviceSupport = value;
					return true;
				}
			}
			else
			{
				if (this.useEnhancedDeviceSupport == value)
				{
					return false;
				}
				this.useEnhancedDeviceSupport = value;
				return true;
			}
		}

		// Token: 0x060019ED RID: 6637 RVA: 0x000236EA File Offset: 0x000218EA
		internal bool SetPlatformVar_useNativeMouse(bool value)
		{
			if (UnityTools.effectivePlatform != Platform.Windows)
			{
				return false;
			}
			if (this.useNativeMouse == value)
			{
				return false;
			}
			this.useNativeMouse = value;
			return true;
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x0007E7A8 File Offset: 0x0007C9A8
		internal bool SetPlatformVar_useNativeKeyboard(bool value)
		{
			Platform effectivePlatform = UnityTools.effectivePlatform;
			ConfigVars.PlatformVars platformVars = this.GetPlatformVars(effectivePlatform);
			if (platformVars == null)
			{
				return false;
			}
			if (effectivePlatform == Platform.Windows)
			{
				if (platformVars is ConfigVars.PlatformVars_WindowsStandalone)
				{
					(platformVars as ConfigVars.PlatformVars_WindowsStandalone).useNativeKeyboard = value;
				}
				return true;
			}
			if (effectivePlatform != Platform.Stadia)
			{
				return false;
			}
			if (platformVars is ConfigVars.PlatformVars_Stadia)
			{
				(platformVars as ConfigVars.PlatformVars_Stadia).useNativeKeyboard = value;
			}
			return true;
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x0007E800 File Offset: 0x0007CA00
		internal bool SetPlatformVar_joystickRefreshRate(int value)
		{
			Platform effectivePlatform = UnityTools.effectivePlatform;
			ConfigVars.PlatformVars platformVars = this.GetPlatformVars(effectivePlatform);
			if (platformVars == null)
			{
				return false;
			}
			if (effectivePlatform == Platform.Windows)
			{
				if (platformVars is ConfigVars.PlatformVars_WindowsStandalone)
				{
					(platformVars as ConfigVars.PlatformVars_WindowsStandalone).joystickRefreshRate = value;
				}
				return true;
			}
			return false;
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x0007E83C File Offset: 0x0007CA3C
		internal bool SetPlatformVar_assignJoysticksBySystemId(bool value)
		{
			Platform effectivePlatform = UnityTools.effectivePlatform;
			ConfigVars.PlatformVars platformVars = this.GetPlatformVars(effectivePlatform);
			if (platformVars == null)
			{
				return false;
			}
			if (effectivePlatform == Platform.OSX)
			{
				if (platformVars is ConfigVars.PlatformVars_OSXStandalone)
				{
					(platformVars as ConfigVars.PlatformVars_OSXStandalone).assignJoysticksByUserId = value;
				}
				return true;
			}
			if (effectivePlatform == Platform.PS4)
			{
				this.ps4_assignJoysticksByPS4JoyId = value;
				return true;
			}
			switch (effectivePlatform)
			{
			case Platform.GameCoreXboxOne:
				if (platformVars is ConfigVars.PlatformVars_GameCoreXboxOne)
				{
					(platformVars as ConfigVars.PlatformVars_GameCoreXboxOne).assignJoysticksByUserId = value;
				}
				return false;
			case Platform.GameCoreScarlett:
				if (platformVars is ConfigVars.PlatformVars_GameCoreScarlett)
				{
					(platformVars as ConfigVars.PlatformVars_GameCoreScarlett).assignJoysticksByUserId = value;
				}
				return true;
			case Platform.PS5:
				if (platformVars is ConfigVars.PlatformVars_PS5)
				{
					(platformVars as ConfigVars.PlatformVars_PS5).assignJoysticksByPS5JoyId = value;
				}
				return true;
			default:
				return false;
			}
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x0007E8E0 File Offset: 0x0007CAE0
		internal bool SetPlatformVar_useAppleGameController(bool value)
		{
			Platform effectivePlatform = UnityTools.effectivePlatform;
			ConfigVars.PlatformVars platformVars = this.GetPlatformVars(effectivePlatform);
			if (platformVars == null)
			{
				return false;
			}
			if (effectivePlatform == Platform.OSX)
			{
				if (platformVars is ConfigVars.PlatformVars_OSXStandalone)
				{
					(platformVars as ConfigVars.PlatformVars_OSXStandalone).useAppleGameController = value;
				}
				return true;
			}
			return false;
		}

		// Token: 0x060019F2 RID: 6642 RVA: 0x0007E91C File Offset: 0x0007CB1C
		internal bool SetPlatformVar_useWindowsGamingInput(bool value)
		{
			Platform effectivePlatform = UnityTools.effectivePlatform;
			ConfigVars.PlatformVars platformVars = this.GetPlatformVars(effectivePlatform);
			if (platformVars == null)
			{
				return false;
			}
			if (effectivePlatform == Platform.Windows)
			{
				if (platformVars is ConfigVars.PlatformVars_WindowsStandalone)
				{
					(platformVars as ConfigVars.PlatformVars_WindowsStandalone).useWindowsGamingInput = value;
				}
				return true;
			}
			return false;
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x0007E958 File Offset: 0x0007CB58
		private ConfigVars.PlatformVars GetPlatformVars()
		{
			Platform platform = UnityTools.effectivePlatform;
			if (!UnityTools.isEditor && UnityTools.isAndroidPlatform)
			{
				platform = Platform.Android;
			}
			return this.GetPlatformVars(platform);
		}

		// Token: 0x060019F4 RID: 6644 RVA: 0x00023709 File Offset: 0x00021909
		private T GetOrCreatePlatformVars<T>(ref T var) where T : ConfigVars.PlatformVars, new()
		{
			if (var == null)
			{
				var = new T();
			}
			return var;
		}

		// Token: 0x060019F5 RID: 6645 RVA: 0x0007E984 File Offset: 0x0007CB84
		private MultiBoolValue GetAllSerializedPlatformVar_multiBool(ConfigVars.AllPlatformVar var)
		{
			bool flag = false;
			bool flag2 = true;
			foreach (KeyValuePair<int, ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE> keyValuePair in this.platformVarsDict)
			{
				if (this.getSetPlatformVariableDict.ContainsKey((int)var))
				{
					object obj = this.getSetPlatformVariableDict[(int)var].ZGySrYPlpSDniCbVPPCJOPsWqMGD.Invoke((Platform)keyValuePair.Key);
					if (obj != null)
					{
						if (obj.GetType() != typeof(bool))
						{
							Logger.LogWarning("Incorrect type. Expecting bool, got " + obj.GetType().Name);
						}
						else
						{
							bool flag3 = (bool)obj;
							if (flag2)
							{
								flag = flag3;
								flag2 = false;
							}
							else if (flag3 != flag)
							{
								return MultiBoolValue.Mixed;
							}
						}
					}
				}
			}
			if (!flag)
			{
				return MultiBoolValue.Off;
			}
			return MultiBoolValue.On;
		}

		// Token: 0x060019F6 RID: 6646 RVA: 0x0007EA64 File Offset: 0x0007CC64
		internal bool IsEditModeInputSupported(ControllerType controllerType, EditorPlatform editorPlatform)
		{
			if (this.alwaysUseUnityInput)
			{
				return false;
			}
			if (controllerType == ControllerType.Keyboard || controllerType == ControllerType.Mouse)
			{
				switch (editorPlatform)
				{
				case EditorPlatform.OSX:
				case EditorPlatform.Linux:
					return false;
				case EditorPlatform.Windows:
					if (this.windowsStandalonePrimaryInputSource != WindowsStandalonePrimaryInputSource.RawInput && this.windowsStandalonePrimaryInputSource != WindowsStandalonePrimaryInputSource.DirectInput && this.windowsStandalonePrimaryInputSource != WindowsStandalonePrimaryInputSource.XInput)
					{
						return false;
					}
					if (controllerType != ControllerType.Keyboard)
					{
						return this.useNativeMouse;
					}
					return this.platformVars_windowsStandalone.useNativeKeyboard;
				default:
					return false;
				}
			}
			else
			{
				if (controllerType != ControllerType.Joystick)
				{
					return false;
				}
				switch (editorPlatform)
				{
				case EditorPlatform.OSX:
					return this.osx_primaryInputSource == OSXStandalonePrimaryInputSource.Native || this.osx_primaryInputSource == OSXStandalonePrimaryInputSource.GameController || this.osx_primaryInputSource == OSXStandalonePrimaryInputSource.SDL2;
				case EditorPlatform.Windows:
					return this.windowsStandalonePrimaryInputSource == WindowsStandalonePrimaryInputSource.RawInput || this.windowsStandalonePrimaryInputSource == WindowsStandalonePrimaryInputSource.DirectInput || this.windowsStandalonePrimaryInputSource == WindowsStandalonePrimaryInputSource.XInput || this.windowsStandalonePrimaryInputSource == WindowsStandalonePrimaryInputSource.SDL2;
				case EditorPlatform.Linux:
					return this.linux_primaryInputSource == LinuxStandalonePrimaryInputSource.Native || this.linux_primaryInputSource == LinuxStandalonePrimaryInputSource.SDL2;
				default:
					return false;
				}
			}
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x060019F7 RID: 6647 RVA: 0x00023729 File Offset: 0x00021929
		KeyedGetSetValueStore<string> IConfigVars_Internal.values
		{
			get
			{
				if (this.__configVarsValues == null)
				{
					this.__configVarsValues = new KeyedGetSetValueStore<string>(this.valueDelegates, true);
				}
				return this.__configVarsValues;
			}
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x060019F8 RID: 6648 RVA: 0x0007EB48 File Offset: 0x0007CD48
		private Dictionary<string, object> valueDelegates
		{
			get
			{
				if (this.__valueDelegates == null)
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("updateLoop", new GetSetValue<UpdateLoopSetting>(() => this.updateLoop, delegate(UpdateLoopSetting x)
					{
						this.updateLoop = x;
					}));
					dictionary.Add("alwaysUseUnityInput", new GetSetValue<bool>(() => this.alwaysUseUnityInput, delegate(bool x)
					{
						this.alwaysUseUnityInput = x;
					}));
					dictionary.Add("windowsStandalonePrimaryInputSource", new GetSetValue<WindowsStandalonePrimaryInputSource>(() => this.windowsStandalonePrimaryInputSource, delegate(WindowsStandalonePrimaryInputSource x)
					{
						this.windowsStandalonePrimaryInputSource = x;
					}));
					dictionary.Add("osx_primaryInputSource", new GetSetValue<OSXStandalonePrimaryInputSource>(() => this.osx_primaryInputSource, delegate(OSXStandalonePrimaryInputSource x)
					{
						this.osx_primaryInputSource = x;
					}));
					dictionary.Add("linux_primaryInputSource", new GetSetValue<LinuxStandalonePrimaryInputSource>(() => this.linux_primaryInputSource, delegate(LinuxStandalonePrimaryInputSource x)
					{
						this.linux_primaryInputSource = x;
					}));
					dictionary.Add("windowsUWP_primaryInputSource", new GetSetValue<WindowsUWPPrimaryInputSource>(() => this.windowsUWP_primaryInputSource, delegate(WindowsUWPPrimaryInputSource x)
					{
						this.windowsUWP_primaryInputSource = x;
					}));
					dictionary.Add("xboxOne_primaryInputSource", new GetSetValue<XboxOnePrimaryInputSource>(() => this.xboxOne_primaryInputSource, delegate(XboxOnePrimaryInputSource x)
					{
						this.xboxOne_primaryInputSource = x;
					}));
					dictionary.Add("gameCoreXboxOne_primaryInputSource", new GetSetValue<GameCoreXboxOnePrimaryInputSource>(() => this.gameCoreXboxOne_primaryInputSource, delegate(GameCoreXboxOnePrimaryInputSource x)
					{
						this.gameCoreXboxOne_primaryInputSource = x;
					}));
					dictionary.Add("gameCoreScarlett_primaryInputSource", new GetSetValue<GameCoreScarlettPrimaryInputSource>(() => this.gameCoreScarlett_primaryInputSource, delegate(GameCoreScarlettPrimaryInputSource x)
					{
						this.gameCoreScarlett_primaryInputSource = x;
					}));
					dictionary.Add("ps4_primaryInputSource", new GetSetValue<PS4PrimaryInputSource>(() => this.ps4_primaryInputSource, delegate(PS4PrimaryInputSource x)
					{
						this.ps4_primaryInputSource = x;
					}));
					dictionary.Add("ps5_primaryInputSource", new GetSetValue<PS5PrimaryInputSource>(() => this.ps5_primaryInputSource, delegate(PS5PrimaryInputSource x)
					{
						this.ps5_primaryInputSource = x;
					}));
					dictionary.Add("webGL_primaryInputSource", new GetSetValue<WebGLPrimaryInputSource>(() => this.webGL_primaryInputSource, delegate(WebGLPrimaryInputSource x)
					{
						this.webGL_primaryInputSource = x;
					}));
					dictionary.Add("stadia_primaryInputSource", new GetSetValue<StadiaPrimaryInputSource>(() => this.stadia_primaryInputSource, delegate(StadiaPrimaryInputSource x)
					{
						this.stadia_primaryInputSource = x;
					}));
					dictionary.Add("useXInput", new GetSetValue<bool>(() => this.useXInput, delegate(bool x)
					{
						this.useXInput = x;
					}));
					dictionary.Add("osxStandalone_useEnhancedDeviceSupport", new GetSetValue<bool>(() => this.osxStandalone_useEnhancedDeviceSupport, delegate(bool x)
					{
						this.osxStandalone_useEnhancedDeviceSupport = x;
					}));
					dictionary.Add("android_supportUnknownGamepads", new GetSetValue<bool>(() => this.android_supportUnknownGamepads, delegate(bool x)
					{
						this.android_supportUnknownGamepads = x;
					}));
					dictionary.Add("ps4_assignJoysticksByPS4JoyId", new GetSetValue<bool>(() => this.ps4_assignJoysticksByPS4JoyId, delegate(bool x)
					{
						this.ps4_assignJoysticksByPS4JoyId = x;
					}));
					dictionary.Add("useSteamControllerSupport", new GetSetValue<bool>(() => this.useSteamControllerSupport, delegate(bool x)
					{
						this.useSteamControllerSupport = x;
					}));
					dictionary.Add("logToScreen", new GetSetValue<bool>(() => this.logToScreen, delegate(bool x)
					{
						this.logToScreen = x;
					}));
					dictionary.Add("runInEditMode", new GetSetValue<bool>(() => this.runInEditMode, delegate(bool x)
					{
						this.runInEditMode = x;
					}));
					dictionary.Add("allowInputInEditorSceneView", new GetSetValue<bool>(() => this.allowInputInEditorSceneView, delegate(bool x)
					{
						this.allowInputInEditorSceneView = x;
					}));
					dictionary.Add("maxJoysticksPerPlayer", new GetSetValue<int>(() => this.maxJoysticksPerPlayer, delegate(int x)
					{
						this.maxJoysticksPerPlayer = x;
					}));
					dictionary.Add("autoAssignJoysticks", new GetSetValue<bool>(() => this.autoAssignJoysticks, delegate(bool x)
					{
						this.autoAssignJoysticks = x;
					}));
					dictionary.Add("assignJoysticksToPlayingPlayersOnly", new GetSetValue<bool>(() => this.assignJoysticksToPlayingPlayersOnly, delegate(bool x)
					{
						this.assignJoysticksToPlayingPlayersOnly = x;
					}));
					dictionary.Add("distributeJoysticksEvenly", new GetSetValue<bool>(() => this.distributeJoysticksEvenly, delegate(bool x)
					{
						this.distributeJoysticksEvenly = x;
					}));
					dictionary.Add("reassignJoystickToPreviousOwnerOnReconnect", new GetSetValue<bool>(() => this.reassignJoystickToPreviousOwnerOnReconnect, delegate(bool x)
					{
						this.reassignJoystickToPreviousOwnerOnReconnect = x;
					}));
					dictionary.Add("defaultJoystickAxis2DDeadZoneType", new GetSetValue<DeadZone2DType>(() => this.defaultJoystickAxis2DDeadZoneType, delegate(DeadZone2DType x)
					{
						this.defaultJoystickAxis2DDeadZoneType = x;
					}));
					dictionary.Add("defaultJoystickAxis2DSensitivityType", new GetSetValue<AxisSensitivity2DType>(() => this.defaultJoystickAxis2DSensitivityType, delegate(AxisSensitivity2DType x)
					{
						this.defaultJoystickAxis2DSensitivityType = x;
					}));
					dictionary.Add("defaultAxisSensitivityType", new GetSetValue<AxisSensitivityType>(() => this.defaultAxisSensitivityType, delegate(AxisSensitivityType x)
					{
						this.defaultAxisSensitivityType = x;
					}));
					dictionary.Add("force4WayHats", new GetSetValue<bool>(() => this.force4WayHats, delegate(bool x)
					{
						this.force4WayHats = x;
					}));
					dictionary.Add("throttleCalibrationMode", new GetSetValue<ThrottleCalibrationMode>(() => this.throttleCalibrationMode, delegate(ThrottleCalibrationMode x)
					{
						this.throttleCalibrationMode = x;
					}));
					dictionary.Add("activateActionButtonsOnNegativeValue", new GetSetValue<bool>(() => this.activateActionButtonsOnNegativeValue, delegate(bool x)
					{
						this.activateActionButtonsOnNegativeValue = x;
					}));
					dictionary.Add("deferControllerConnectedEventsOnStart", new GetSetValue<bool>(() => this.deferControllerConnectedEventsOnStart, delegate(bool x)
					{
						this.deferControllerConnectedEventsOnStart = x;
					}));
					dictionary.Add("logLevel", new GetSetValue<LogLevelFlags>(() => this.logLevel, delegate(LogLevelFlags x)
					{
						this.logLevel = x;
					}));
					dictionary.Add("disableKeyboard", new GetSetValue<bool>(() => this.GetPlatformVar_disableKeyboard(), delegate(bool x)
					{
						this.SetPlatformVar_disableKeyboard(x);
					}));
					dictionary.Add("disableMouse", new GetSetValue<bool>(() => this.GetPlatformVar_disableMouse(), delegate(bool x)
					{
						this.SetPlatformVar_disableMouse(x);
					}));
					dictionary.Add("ignoreInputWhenAppNotInFocus", new GetSetValue<bool>(() => this.GetPlatformVar_ignoreInputWhenAppNotInFocus(), delegate(bool x)
					{
						this.SetPlatformVar_ignoreInputWhenAppNotInFocus(x);
					}));
					dictionary.Add("useEnhancedDeviceSupport", new GetSetValue<bool>(() => this.GetPlatformVar_useEnhancedDeviceSupport(), delegate(bool x)
					{
						this.SetPlatformVar_useEnhancedDeviceSupport(x);
					}));
					dictionary.Add("useNativeMouse", new GetSetValue<bool>(() => this.GetPlatformVar_useNativeMouse(), delegate(bool x)
					{
						this.SetPlatformVar_useNativeMouse(x);
					}));
					dictionary.Add("useNativeKeyboard", new GetSetValue<bool>(() => this.GetPlatformVar_useNativeKeyboard(), delegate(bool x)
					{
						this.SetPlatformVar_useNativeKeyboard(x);
					}));
					dictionary.Add("joystickRefreshRate", new GetSetValue<int>(() => this.GetPlatformVar_joystickRefreshRate(), delegate(int x)
					{
						this.SetPlatformVar_joystickRefreshRate(x);
					}));
					dictionary.Add("assignJoysticksBySystemId", new GetSetValue<bool>(() => this.GetPlatformVar_assignJoysticksBySystemId(), delegate(bool x)
					{
						this.SetPlatformVar_assignJoysticksBySystemId(x);
					}));
					this.__valueDelegates = dictionary;
				}
				return this.__valueDelegates;
			}
		}

		// Token: 0x04001095 RID: 4245
		public UpdateLoopSetting updateLoop = UpdateLoopSetting.Update;

		// Token: 0x04001096 RID: 4246
		public bool alwaysUseUnityInput;

		// Token: 0x04001097 RID: 4247
		public WindowsStandalonePrimaryInputSource windowsStandalonePrimaryInputSource;

		// Token: 0x04001098 RID: 4248
		public OSXStandalonePrimaryInputSource osx_primaryInputSource;

		// Token: 0x04001099 RID: 4249
		public LinuxStandalonePrimaryInputSource linux_primaryInputSource;

		// Token: 0x0400109A RID: 4250
		public WindowsUWPPrimaryInputSource windowsUWP_primaryInputSource;

		// Token: 0x0400109B RID: 4251
		public XboxOnePrimaryInputSource xboxOne_primaryInputSource;

		// Token: 0x0400109C RID: 4252
		public GameCoreXboxOnePrimaryInputSource gameCoreXboxOne_primaryInputSource;

		// Token: 0x0400109D RID: 4253
		public GameCoreScarlettPrimaryInputSource gameCoreScarlett_primaryInputSource;

		// Token: 0x0400109E RID: 4254
		public PS4PrimaryInputSource ps4_primaryInputSource;

		// Token: 0x0400109F RID: 4255
		public PS5PrimaryInputSource ps5_primaryInputSource;

		// Token: 0x040010A0 RID: 4256
		public WebGLPrimaryInputSource webGL_primaryInputSource;

		// Token: 0x040010A1 RID: 4257
		public StadiaPrimaryInputSource stadia_primaryInputSource;

		// Token: 0x040010A2 RID: 4258
		public bool useXInput = true;

		// Token: 0x040010A3 RID: 4259
		public bool useNativeMouse = true;

		// Token: 0x040010A4 RID: 4260
		public bool useEnhancedDeviceSupport = true;

		// Token: 0x040010A5 RID: 4261
		public bool osxStandalone_useEnhancedDeviceSupport = true;

		// Token: 0x040010A6 RID: 4262
		public bool android_supportUnknownGamepads = true;

		// Token: 0x040010A7 RID: 4263
		public bool ps4_assignJoysticksByPS4JoyId = true;

		// Token: 0x040010A8 RID: 4264
		public bool useSteamControllerSupport = true;

		// Token: 0x040010A9 RID: 4265
		public bool logToScreen;

		// Token: 0x040010AA RID: 4266
		public bool runInEditMode;

		// Token: 0x040010AB RID: 4267
		public bool allowInputInEditorSceneView;

		// Token: 0x040010AC RID: 4268
		public ConfigVars.PlatformVars_WindowsStandalone platformVars_windowsStandalone;

		// Token: 0x040010AD RID: 4269
		public ConfigVars.PlatformVars_LinuxStandalone platformVars_linuxStandalone;

		// Token: 0x040010AE RID: 4270
		public ConfigVars.PlatformVars_OSXStandalone platformVars_osxStandalone;

		// Token: 0x040010AF RID: 4271
		public ConfigVars.PlatformVars_WindowsUWP platformVars_windowsUWP;

		// Token: 0x040010B0 RID: 4272
		public ConfigVars.PlatformVars platformVars_iOS;

		// Token: 0x040010B1 RID: 4273
		public ConfigVars.PlatformVars platformVars_tvOS;

		// Token: 0x040010B2 RID: 4274
		public ConfigVars.PlatformVars platformVars_android;

		// Token: 0x040010B3 RID: 4275
		public ConfigVars.PlatformVars platformVars_ps4;

		// Token: 0x040010B4 RID: 4276
		public ConfigVars.PlatformVars_PS5 platformVars_ps5;

		// Token: 0x040010B5 RID: 4277
		public ConfigVars.PlatformVars platformVars_psVita;

		// Token: 0x040010B6 RID: 4278
		public ConfigVars.PlatformVars platformVars_xboxOne;

		// Token: 0x040010B7 RID: 4279
		public ConfigVars.PlatformVars_GameCoreXboxOne platformVars_gameCoreXboxOne;

		// Token: 0x040010B8 RID: 4280
		public ConfigVars.PlatformVars_GameCoreScarlett platformVars_gameCoreScarlett;

		// Token: 0x040010B9 RID: 4281
		public ConfigVars.PlatformVars platformVars_switch;

		// Token: 0x040010BA RID: 4282
		public ConfigVars.PlatformVars platformVars_webGL;

		// Token: 0x040010BB RID: 4283
		public ConfigVars.PlatformVars_Stadia platformVars_stadia;

		// Token: 0x040010BC RID: 4284
		[NonSerialized]
		private ConfigVars.PlatformVars platformVars_unknown;

		// Token: 0x040010BD RID: 4285
		public int maxJoysticksPerPlayer = 1;

		// Token: 0x040010BE RID: 4286
		public bool autoAssignJoysticks = true;

		// Token: 0x040010BF RID: 4287
		public bool assignJoysticksToPlayingPlayersOnly;

		// Token: 0x040010C0 RID: 4288
		public bool distributeJoysticksEvenly = true;

		// Token: 0x040010C1 RID: 4289
		public bool reassignJoystickToPreviousOwnerOnReconnect = true;

		// Token: 0x040010C2 RID: 4290
		public DeadZone2DType defaultJoystickAxis2DDeadZoneType = DeadZone2DType.Radial;

		// Token: 0x040010C3 RID: 4291
		public AxisSensitivity2DType defaultJoystickAxis2DSensitivityType;

		// Token: 0x040010C4 RID: 4292
		public AxisSensitivityType defaultAxisSensitivityType;

		// Token: 0x040010C5 RID: 4293
		public bool force4WayHats;

		// Token: 0x040010C6 RID: 4294
		public ThrottleCalibrationMode throttleCalibrationMode;

		// Token: 0x040010C7 RID: 4295
		public bool activateActionButtonsOnNegativeValue;

		// Token: 0x040010C8 RID: 4296
		public bool deferControllerConnectedEventsOnStart;

		// Token: 0x040010C9 RID: 4297
		public LogLevelFlags logLevel = LogLevelFlags.Info | LogLevelFlags.Warning | LogLevelFlags.Error;

		// Token: 0x040010CA RID: 4298
		public ConfigVars.EditorVars editorSettings;

		// Token: 0x040010CB RID: 4299
		private Dictionary<int, ConfigVars.VZOAgJPiPlqDhDuTLhGhscVdhnzE> __platformVarsDict;

		// Token: 0x040010CC RID: 4300
		private Dictionary<int, ConfigVars.QsDefzIUUZYbsjOINxGIaDBeyOac> __getSetPlatformVariableDict;

		// Token: 0x040010CD RID: 4301
		private KeyedGetSetValueStore<string> __configVarsValues;

		// Token: 0x040010CE RID: 4302
		private Dictionary<string, object> __valueDelegates;

		// Token: 0x02000249 RID: 585
		private static class PpBozopbpRhaMRBiDlBmFhSJgLPq
		{
			// Token: 0x040010CF RID: 4303
			public const string KxicVKTPQnFXDetMJfdEBYeaywGdc = "updateLoop";

			// Token: 0x040010D0 RID: 4304
			public const string DBNNsWNgtgGBidikcczoFaUNAKtgA = "alwaysUseUnityInput";

			// Token: 0x040010D1 RID: 4305
			public const string ooSQwPwFlBDLhhjINOdbLZGKPsRU = "windowsStandalonePrimaryInputSource";

			// Token: 0x040010D2 RID: 4306
			public const string dfMAOtjswVMFtQBbRLfCAFwJpcalB = "osx_primaryInputSource";

			// Token: 0x040010D3 RID: 4307
			public const string smFcrXBnuhpUmBGAWhidbiUiPFTQA = "linux_primaryInputSource";

			// Token: 0x040010D4 RID: 4308
			public const string XREJChWgjhKEXjqBlXtPthBaLtUm = "windowsUWP_primaryInputSource";

			// Token: 0x040010D5 RID: 4309
			public const string EMDeLTiSkMudsMqfAtsqcGEBMYpXB = "xboxOne_primaryInputSource";

			// Token: 0x040010D6 RID: 4310
			public const string hhvQuPxitVwMjFEVLxVmfFGCPxTm = "gameCoreXboxOne_primaryInputSource";

			// Token: 0x040010D7 RID: 4311
			public const string VzUrAIqtAerOputcyxHiSckdlymJ = "gameCoreScarlett_primaryInputSource";

			// Token: 0x040010D8 RID: 4312
			public const string qymrVZdEtWcyMZmWjromOImWwBNX = "ps4_primaryInputSource";

			// Token: 0x040010D9 RID: 4313
			public const string gUqeCDdWMPOAFLdSnFeOAVjiSogKA = "ps5_primaryInputSource";

			// Token: 0x040010DA RID: 4314
			public const string zfBDDpcQGUjOVGCAfdahnyuFwJHFE = "webGL_primaryInputSource";

			// Token: 0x040010DB RID: 4315
			public const string xBLxIlWfqpzZTDkwxmUqRBRKBEBdA = "stadia_primaryInputSource";

			// Token: 0x040010DC RID: 4316
			public const string PAbFZfmQgdbsChCpEytYkngqkIctA = "useXInput";

			// Token: 0x040010DD RID: 4317
			public const string cQVQmtPKdTPLElZiRnGbWZbeQBPn = "windowsStandalone_useSteamRawInputControllerWorkaround";

			// Token: 0x040010DE RID: 4318
			public const string XKRawuAmguiTDGGrCTiHPCWwgySn = "osxStandalone_useEnhancedDeviceSupport";

			// Token: 0x040010DF RID: 4319
			public const string fCMjEzVTXzzQqgYqWJSHToWShONl = "android_supportUnknownGamepads";

			// Token: 0x040010E0 RID: 4320
			public const string DJgECjAdqwhpoEBSapWWSMXLdnuyA = "ps4_assignJoysticksByPS4JoyId";

			// Token: 0x040010E1 RID: 4321
			public const string lAKdSDIvAUKIuMkRYoGfxARUGtHLA = "useSteamControllerSupport";

			// Token: 0x040010E2 RID: 4322
			public const string DrlAdDZOOURwTidGlUpChtLTNKQB = "logToScreen";

			// Token: 0x040010E3 RID: 4323
			public const string elUcRZASSLKtKCJagCFQiYguGpGV = "runInEditMode";

			// Token: 0x040010E4 RID: 4324
			public const string vjYiONeshjetSsQXTMdOxmIlgHaHA = "allowInputInEditorSceneView";

			// Token: 0x040010E5 RID: 4325
			public const string QeCJqZHXlrLKbIvrQLPoGeHldiVW = "maxJoysticksPerPlayer";

			// Token: 0x040010E6 RID: 4326
			public const string WWBrlHigqbsvWccjtGmnTaSJxCOy = "autoAssignJoysticks";

			// Token: 0x040010E7 RID: 4327
			public const string YuEVHQykhwIUFcREWBjXuizrdfLZ = "assignJoysticksToPlayingPlayersOnly";

			// Token: 0x040010E8 RID: 4328
			public const string dTmHrivsCSOcQpOTIygxGPPVWmHC = "distributeJoysticksEvenly";

			// Token: 0x040010E9 RID: 4329
			public const string usMMCwhkMcJpqpHAIHMCOsfigtSp = "reassignJoystickToPreviousOwnerOnReconnect";

			// Token: 0x040010EA RID: 4330
			public const string EPnFIJTeipyCLZYpHUJRyZuFnPiQ = "defaultJoystickAxis2DDeadZoneType";

			// Token: 0x040010EB RID: 4331
			public const string DJMzwehADiHUFZhsrzLDsiglLTki = "defaultJoystickAxis2DSensitivityType";

			// Token: 0x040010EC RID: 4332
			public const string hkcdCbKjhACjzDiTAXYqzMLbmIRDB = "defaultAxisSensitivityType";

			// Token: 0x040010ED RID: 4333
			public const string QqzEbxDjhGilzGCLCAUjFZAaRfzaA = "force4WayHats";

			// Token: 0x040010EE RID: 4334
			public const string UxKCQtdeXlgTIoEzvLMerrzCiEgVA = "throttleCalibrationMode";

			// Token: 0x040010EF RID: 4335
			public const string YLjNZDSczFOudaXQhsZftEXccpgHA = "activateActionButtonsOnNegativeValue";

			// Token: 0x040010F0 RID: 4336
			public const string ErmOKGLCYPPvFzQRMnNkThQRmZae = "deferControllerConnectedEventsOnStart";

			// Token: 0x040010F1 RID: 4337
			public const string eBVJXjHgsaUjFWHjTghEBnaNaVsiA = "logLevel";

			// Token: 0x040010F2 RID: 4338
			public const string pbcbJEDSxhJTNXHqzsukktXsRmZw = "disableKeyboard";

			// Token: 0x040010F3 RID: 4339
			public const string zlUacnFuQDBDbUSKPxXRNHZIbYuv = "disableMouse";

			// Token: 0x040010F4 RID: 4340
			public const string xZBfWyGZvOgyPnHjkIrXusdyHtTm = "ignoreInputWhenAppNotInFocus";

			// Token: 0x040010F5 RID: 4341
			public const string oyiwSWRsnOyAkDOfbQYbZvNEalRe = "useEnhancedDeviceSupport";

			// Token: 0x040010F6 RID: 4342
			public const string qGvsURIVKpROfYGrHOvgkWIBsYzq = "useNativeMouse";

			// Token: 0x040010F7 RID: 4343
			public const string RZJkaXsbgkuvkmxtILEmUAeKoAIW = "useNativeKeyboard";

			// Token: 0x040010F8 RID: 4344
			public const string TBpmxQHnjeRUbFdbbOQarzWUuZNk = "joystickRefreshRate";

			// Token: 0x040010F9 RID: 4345
			public const string fPPtrkPvqKCNoNHVSqxXACTwzyon = "assignJoysticksBySystemId";
		}

		// Token: 0x0200024A RID: 586
		[Serializable]
		public class PlatformVars
		{
			// Token: 0x040010FA RID: 4346
			public bool disableKeyboard;

			// Token: 0x040010FB RID: 4347
			public bool disableMouse;

			// Token: 0x040010FC RID: 4348
			public bool ignoreInputWhenAppNotInFocus = true;
		}

		// Token: 0x0200024B RID: 587
		[Serializable]
		public class PlatformVars_WindowsStandalone : ConfigVars.PlatformVars
		{
			// Token: 0x040010FD RID: 4349
			public bool useNativeKeyboard = true;

			// Token: 0x040010FE RID: 4350
			public int joystickRefreshRate = 240;

			// Token: 0x040010FF RID: 4351
			public bool useWindowsGamingInput;
		}

		// Token: 0x0200024C RID: 588
		[Serializable]
		public class PlatformVars_OSXStandalone : ConfigVars.PlatformVars
		{
			// Token: 0x04001100 RID: 4352
			public bool useAppleGameController;

			// Token: 0x04001101 RID: 4353
			public bool assignJoysticksByUserId;
		}

		// Token: 0x0200024D RID: 589
		[Serializable]
		public class PlatformVars_LinuxStandalone : ConfigVars.PlatformVars
		{
			// Token: 0x04001102 RID: 4354
			public bool useEnhancedDeviceSupport = true;
		}

		// Token: 0x0200024E RID: 590
		[Serializable]
		public class PlatformVars_WindowsUWP : ConfigVars.PlatformVars
		{
			// Token: 0x04001103 RID: 4355
			public bool useGamepadAPI = true;

			// Token: 0x04001104 RID: 4356
			public bool useHIDAPI = true;
		}

		// Token: 0x0200024F RID: 591
		[Serializable]
		public class PlatformVars_Stadia : ConfigVars.PlatformVars
		{
			// Token: 0x04001105 RID: 4357
			public bool useNativeKeyboard = true;

			// Token: 0x04001106 RID: 4358
			public bool useNativeMouse = true;
		}

		// Token: 0x02000250 RID: 592
		[Serializable]
		public class PlatformVars_GameCoreXboxOne : ConfigVars.PlatformVars
		{
			// Token: 0x04001107 RID: 4359
			public bool assignJoysticksByUserId;
		}

		// Token: 0x02000251 RID: 593
		[Serializable]
		public class PlatformVars_GameCoreScarlett : ConfigVars.PlatformVars
		{
			// Token: 0x04001108 RID: 4360
			public bool assignJoysticksByUserId;
		}

		// Token: 0x02000252 RID: 594
		[Serializable]
		public class PlatformVars_PS5 : ConfigVars.PlatformVars
		{
			// Token: 0x04001109 RID: 4361
			public bool assignJoysticksByPS5JoyId = true;
		}

		// Token: 0x02000253 RID: 595
		[Serializable]
		public sealed class EditorVars
		{
			// Token: 0x0400110A RID: 4362
			public bool exportConsts_useParentClass;

			// Token: 0x0400110B RID: 4363
			public string exportConsts_parentClassName = "RewiredConsts";

			// Token: 0x0400110C RID: 4364
			public bool exportConsts_useNamespace = true;

			// Token: 0x0400110D RID: 4365
			public string exportConsts_namespace = "RewiredConsts";

			// Token: 0x0400110E RID: 4366
			public bool exportConsts_actions = true;

			// Token: 0x0400110F RID: 4367
			public string exportConsts_actionsClassName = "Action";

			// Token: 0x04001110 RID: 4368
			public bool exportConsts_actionsIncludeActionCategory;

			// Token: 0x04001111 RID: 4369
			public bool exportConsts_actionsCreateClassesForActionCategories;

			// Token: 0x04001112 RID: 4370
			public bool exportConsts_mapCategories = true;

			// Token: 0x04001113 RID: 4371
			public string exportConsts_mapCategoriesClassName = "Category";

			// Token: 0x04001114 RID: 4372
			public bool exportConsts_layouts = true;

			// Token: 0x04001115 RID: 4373
			public string exportConsts_layoutsClassName = "Layout";

			// Token: 0x04001116 RID: 4374
			public bool exportConsts_players = true;

			// Token: 0x04001117 RID: 4375
			public string exportConsts_playersClassName = "Player";

			// Token: 0x04001118 RID: 4376
			public bool exportConsts_inputBehaviors;

			// Token: 0x04001119 RID: 4377
			public string exportConsts_inputBehaviorsClassName = "InputBehavior";

			// Token: 0x0400111A RID: 4378
			public bool exportConsts_customControllers = true;

			// Token: 0x0400111B RID: 4379
			public string exportConsts_customControllersClassName = "CustomController";

			// Token: 0x0400111C RID: 4380
			public string exportConsts_customControllersAxesClassName = "Axis";

			// Token: 0x0400111D RID: 4381
			public string exportConsts_customControllersButtonsClassName = "Button";

			// Token: 0x0400111E RID: 4382
			public bool exportConsts_layoutManagerRuleSets = true;

			// Token: 0x0400111F RID: 4383
			public string exportConsts_layoutManagerRuleSetsClassName = "LayoutManagerRuleSet";

			// Token: 0x04001120 RID: 4384
			public bool exportConsts_mapEnablerRuleSets = true;

			// Token: 0x04001121 RID: 4385
			public string exportConsts_mapEnablerRuleSetsClassName = "MapEnablerRuleSet";

			// Token: 0x04001122 RID: 4386
			public bool exportConsts_allCapsConstantNames;
		}

		// Token: 0x02000254 RID: 596
		private class VZOAgJPiPlqDhDuTLhGhscVdhnzE
		{
			// Token: 0x06001A6E RID: 6766 RVA: 0x00023BED File Offset: 0x00021DED
			public VZOAgJPiPlqDhDuTLhGhscVdhnzE(Func<ConfigVars.PlatformVars> A_1, string A_2)
			{
				this.ZGySrYPlpSDniCbVPPCJOPsWqMGD = A_1;
				this.fViCubFnucMCmkrmmwIoFrdlkAXk = A_2;
			}

			// Token: 0x04001123 RID: 4387
			public Func<ConfigVars.PlatformVars> ZGySrYPlpSDniCbVPPCJOPsWqMGD;

			// Token: 0x04001124 RID: 4388
			public string fViCubFnucMCmkrmmwIoFrdlkAXk;
		}

		// Token: 0x02000255 RID: 597
		private class QsDefzIUUZYbsjOINxGIaDBeyOac
		{
			// Token: 0x06001A6F RID: 6767 RVA: 0x00023C03 File Offset: 0x00021E03
			public QsDefzIUUZYbsjOINxGIaDBeyOac(Func<Platform, object> A_1, Action<Platform, object> A_2)
			{
				this.ZGySrYPlpSDniCbVPPCJOPsWqMGD = A_1;
				this.JiHpsAtnxKpyBapUEZGGLdtGCeOH = A_2;
			}

			// Token: 0x04001125 RID: 4389
			public Func<Platform, object> ZGySrYPlpSDniCbVPPCJOPsWqMGD;

			// Token: 0x04001126 RID: 4390
			public Action<Platform, object> JiHpsAtnxKpyBapUEZGGLdtGCeOH;
		}

		// Token: 0x02000256 RID: 598
		[CustomObfuscation(rename = false)]
		internal enum AllPlatformVar
		{
			// Token: 0x04001128 RID: 4392
			[CustomObfuscation(rename = false)]
			DisableKeyboard,
			// Token: 0x04001129 RID: 4393
			[CustomObfuscation(rename = false)]
			IgnoreInputWhenAppNotInFocus,
			// Token: 0x0400112A RID: 4394
			[CustomObfuscation(rename = false)]
			DisableMouse
		}
	}
}
