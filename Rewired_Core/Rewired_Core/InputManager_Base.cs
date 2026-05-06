using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using Rewired.Config;
using Rewired.Data;
using Rewired.Internal;
using Rewired.Platforms;
using Rewired.Utils;
using Rewired.Utils.Interfaces;
using UnityEngine;

namespace Rewired
{
	// Token: 0x020000E0 RID: 224
	[ExecuteInEditMode]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	[EditorBrowsable(1)]
	[AddComponentMenu("")]
	[Browsable(false)]
	public abstract class InputManager_Base : MonoBehaviour
	{
		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x00016F54 File Offset: 0x00015154
		// (set) Token: 0x06000721 RID: 1825 RVA: 0x00016F5C File Offset: 0x0001515C
		public UserData userData
		{
			get
			{
				return this._userData;
			}
			internal set
			{
				this._userData = value;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x00016F65 File Offset: 0x00015165
		// (set) Token: 0x06000723 RID: 1827 RVA: 0x00016F6D File Offset: 0x0001516D
		public ControllerDataFiles dataFiles
		{
			get
			{
				return this._controllerDataFiles;
			}
			set
			{
				if (ReInput.isReady)
				{
					Logger.LogError("Controller Data Files cannot be set while Rewired is initialized. Disable the GameObject or the Input Manager component before setting this value.");
					return;
				}
				this._controllerDataFiles = value;
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x00016F88 File Offset: 0x00015188
		// (set) Token: 0x06000725 RID: 1829 RVA: 0x00016F9A File Offset: 0x0001519A
		public bool runInEditMode
		{
			get
			{
				return this._userData.ConfigVars.runInEditMode;
			}
			set
			{
				this._userData.ConfigVars.runInEditMode = value;
				if (Application.isPlaying)
				{
					return;
				}
				if (!UnityTools.IsActiveAndEnabled(this))
				{
					return;
				}
				if (!UnityTools.IsObjectInScene<InputManager_Base>(this))
				{
					return;
				}
				if (value)
				{
					this.TryStartRunInEditMode();
					return;
				}
				this.TryStopRunInEditMode();
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000726 RID: 1830 RVA: 0x00016FD7 File Offset: 0x000151D7
		internal bool isRunningInEditMode
		{
			get
			{
				return ReInput.isRunningInEditMode && ReInput.rewiredInputManager == this;
			}
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00016FED File Offset: 0x000151ED
		internal void DontDestroyOnLoad()
		{
			this._dontDestroyOnLoad = true;
			if (this._dontDestroyOnLoad && Application.isPlaying)
			{
				Object.DontDestroyOnLoad(base.transform.root.gameObject);
			}
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x0001701A File Offset: 0x0001521A
		[CustomObfuscation(rename = false)]
		private void Awake()
		{
			this.EYZEFdKAVaOERyegHkNiEjWfShzvA = true;
			if (!Application.isPlaying && !this._userData.ConfigVars.runInEditMode)
			{
				return;
			}
			if (!base.enabled)
			{
				return;
			}
			this.ghcFXaeluEzFoqotslqiBdlfTausB();
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x000473C8 File Offset: 0x000455C8
		[CustomObfuscation(rename = false)]
		private void OnEnable()
		{
			if (!Application.isPlaying && !this._userData.ConfigVars.runInEditMode)
			{
				return;
			}
			if (Application.isPlaying && !this.EYZEFdKAVaOERyegHkNiEjWfShzvA)
			{
				return;
			}
			if (this.gndUKWRWorcSDOnRbQywHuwZeDut || this.wozeTqoQOvgyIaSnGHvcXUxOnJKsA)
			{
				return;
			}
			this.MQqsktHEiJtDCORqOkWniiyoxxh();
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x0001704C File Offset: 0x0001524C
		[CustomObfuscation(rename = false)]
		private void OnDisable()
		{
			if (!Application.isPlaying && !this._userData.ConfigVars.runInEditMode)
			{
				return;
			}
			this.OnDestroy();
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00047418 File Offset: 0x00045618
		[CustomObfuscation(rename = false)]
		private void OnDestroy()
		{
			this.gndUKWRWorcSDOnRbQywHuwZeDut = false;
			this.vRBBjKtqDZAVWOroegLQdsaTEyblA = false;
			this.wozeTqoQOvgyIaSnGHvcXUxOnJKsA = false;
			try
			{
				if (ReInput.rewiredInputManager == this)
				{
					ReInput.WJyVRdWqvayJSHVRWGWGhPYqSetk();
				}
			}
			catch (Exception ex)
			{
				this.tHJmeEvchpZZRyKLLCvltrJsViAc(InputManager_Base.pZyYngcgrrcGDnNrqThbJGGNYRnn.Destroy, "destruction", ex);
			}
			this.OnDeinitialized();
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x0001706E File Offset: 0x0001526E
		[CustomObfuscation(rename = false)]
		private void OnApplicationFocus(bool isFocused)
		{
			if (this.vRBBjKtqDZAVWOroegLQdsaTEyblA)
			{
				return;
			}
			ReInput.cVVRbkQuaGngmipMTHFeSGwbhCbI(isFocused);
			bool flag = this.gndUKWRWorcSDOnRbQywHuwZeDut;
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00017086 File Offset: 0x00015286
		[CustomObfuscation(rename = false)]
		private void OnApplicationPause(bool isPaused)
		{
			if (this.vRBBjKtqDZAVWOroegLQdsaTEyblA)
			{
				return;
			}
			ReInput.qgmsjqKxegmMgiLeQNLepcvliNdA(isPaused);
			bool flag = this.gndUKWRWorcSDOnRbQywHuwZeDut;
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x0001709E File Offset: 0x0001529E
		[CustomObfuscation(rename = false)]
		private void Start()
		{
			if (UnityTools.isEditor && !Application.isPlaying)
			{
				return;
			}
			if (!this.gndUKWRWorcSDOnRbQywHuwZeDut || this.wozeTqoQOvgyIaSnGHvcXUxOnJKsA)
			{
				return;
			}
			ReInput.bqgTaFXWfrcSGYSyKAPGsWhkLTeS();
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x000170C5 File Offset: 0x000152C5
		[CustomObfuscation(rename = false)]
		private void Update()
		{
			if (!this.gndUKWRWorcSDOnRbQywHuwZeDut || this.wozeTqoQOvgyIaSnGHvcXUxOnJKsA)
			{
				return;
			}
			if (UnityTools.isEditor && !Application.isPlaying)
			{
				return;
			}
			this.DoUpdate(UpdateLoopType.Update, UpdateLoopSetting.Update);
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x000170EF File Offset: 0x000152EF
		[CustomObfuscation(rename = false)]
		private void FixedUpdate()
		{
			if (!this.gndUKWRWorcSDOnRbQywHuwZeDut || this.wozeTqoQOvgyIaSnGHvcXUxOnJKsA)
			{
				return;
			}
			if (UnityTools.isEditor && !Application.isPlaying)
			{
				return;
			}
			this.DoUpdate(UpdateLoopType.FixedUpdate, UpdateLoopSetting.FixedUpdate);
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x00047474 File Offset: 0x00045674
		[CustomObfuscation(rename = false)]
		private void LateUpdate()
		{
			if (!this.gndUKWRWorcSDOnRbQywHuwZeDut || this.wozeTqoQOvgyIaSnGHvcXUxOnJKsA)
			{
				return;
			}
			if (UnityTools.isEditor && !Application.isPlaying)
			{
				return;
			}
			try
			{
				ReInput.ayMxTReQjhKZwXQLvBdqZlyVyqsX();
			}
			catch (Exception ex)
			{
				this.tHJmeEvchpZZRyKLLCvltrJsViAc(InputManager_Base.pZyYngcgrrcGDnNrqThbJGGNYRnn.Update, "update (Late Update)", ex);
			}
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x00017119 File Offset: 0x00015319
		internal void OnGUIUpdate()
		{
			if (!this.gndUKWRWorcSDOnRbQywHuwZeDut || this.wozeTqoQOvgyIaSnGHvcXUxOnJKsA)
			{
				return;
			}
			if (UnityTools.isEditor && !Application.isPlaying)
			{
				return;
			}
			this.DoUpdate(UpdateLoopType.OnGUI, UpdateLoopSetting.OnGUI);
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x000474CC File Offset: 0x000456CC
		internal void DoUpdate(UpdateLoopType updateLoopType, UpdateLoopSetting updateLoopSettingBit)
		{
			if (!this.gndUKWRWorcSDOnRbQywHuwZeDut || this.wozeTqoQOvgyIaSnGHvcXUxOnJKsA)
			{
				return;
			}
			try
			{
				this.CheckRecompile();
				ReInput.KNPPrPMJbEteZYjpeHmrkMUDpFKC(updateLoopType);
				if ((this._userData.ConfigVars.updateLoop & updateLoopSettingBit) != UpdateLoopSetting.None)
				{
					ReInput.mCOoPmlqmXBcfzoXPbliQNisdEYfA(updateLoopType);
				}
			}
			catch (Exception ex)
			{
				this.tHJmeEvchpZZRyKLLCvltrJsViAc(InputManager_Base.pZyYngcgrrcGDnNrqThbJGGNYRnn.Update, "update (" + updateLoopType.ToString() + ")", ex);
			}
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x0004754C File Offset: 0x0004574C
		internal void TryStartRunInEditMode()
		{
			if (this.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!Application.isEditor || Application.isPlaying)
			{
				return;
			}
			if (ReInput.isReady)
			{
				Logger.LogWarning("Rewired is already running in Edit mode. Do you have multiple Rewired Input Managers in the scene? If you want to run this Rewired Input Manager, you must stop the one currently running first.");
				return;
			}
			if (this._userData.ConfigVars.alwaysUseUnityInput)
			{
				Logger.LogWarning("Rewired cannot run in Edit mode when native input is disabled.");
				return;
			}
			if (!this.IsEditModeSupported())
			{
				Logger.LogWarning("Rewired cannot run in Edit mode on this editor platform with the current settings.");
				return;
			}
			string text = null;
			bool flag;
			bool flag2;
			bool flag3;
			this.GetSupportedEditModeControllerTypes(out flag, out flag2, out flag3);
			if (!flag)
			{
				if (!string.IsNullOrEmpty(text))
				{
					text += ", ";
				}
				text += "Keyboard";
			}
			if (!flag2)
			{
				if (!string.IsNullOrEmpty(text))
				{
					text += ", ";
				}
				text += "Mouse";
			}
			if (!flag3)
			{
				if (!string.IsNullOrEmpty(text))
				{
					text += ", ";
				}
				text += "Joystick";
			}
			if (!string.IsNullOrEmpty(text))
			{
				Logger.LogWarning("The current editor platform and/or input source settings do not support the following input devices in Edit mode:\n" + text);
			}
			this.vRBBjKtqDZAVWOroegLQdsaTEyblA = false;
			this.MQqsktHEiJtDCORqOkWniiyoxxh();
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00017143 File Offset: 0x00015343
		internal void TryStopRunInEditMode()
		{
			if (!Application.isEditor || Application.isPlaying)
			{
				return;
			}
			if (!ReInput.isReady)
			{
				return;
			}
			this.OnDestroy();
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x00017162 File Offset: 0x00015362
		private bool MQqsktHEiJtDCORqOkWniiyoxxh()
		{
			if (this.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return true;
			}
			this.ghcFXaeluEzFoqotslqiBdlfTausB();
			if (this.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				ReInput.bqgTaFXWfrcSGYSyKAPGsWhkLTeS();
			}
			return this.gndUKWRWorcSDOnRbQywHuwZeDut;
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00047650 File Offset: 0x00045850
		private void ghcFXaeluEzFoqotslqiBdlfTausB()
		{
			if (this.vRBBjKtqDZAVWOroegLQdsaTEyblA)
			{
				return;
			}
			try
			{
				if (this.dQAAFmHxrImwiiMPiTyKUcCmmOsc())
				{
					if (this._dontDestroyOnLoad && Application.isPlaying)
					{
						Object.DontDestroyOnLoad(base.transform.root.gameObject);
					}
					this.DetectPlatform();
					if (this._userData == null || this._userData.ConfigVars == null || this._controllerDataFiles == null)
					{
						Logger.LogError("Error! DataFiles is missing or corrupt! Make sure you have the DataFiles file linked in the inspector.");
					}
					else
					{
						if ((this._userData.ConfigVars.updateLoop & UpdateLoopSetting.Update) == UpdateLoopSetting.None)
						{
							this.userData.ConfigVars.updateLoop |= UpdateLoopSetting.Update;
						}
						if ((this._userData.ConfigVars.updateLoop & UpdateLoopSetting.OnGUI) == UpdateLoopSetting.OnGUI && base.gameObject.GetComponent<OnGUIHelper>() == null)
						{
							base.gameObject.AddComponent<OnGUIHelper>();
						}
						Platform platform = this.platform;
						string text = this.RFJjbnJkbvhKjzTkEehCFEZmptlcb();
						UnityTools.htINlgmxNexIbIrQdnMVxwpDgsQg htINlgmxNexIbIrQdnMVxwpDgsQg = new UnityTools.htINlgmxNexIbIrQdnMVxwpDgsQg(platform, this.platform, this.editorPlatform, this.isEditor, this.webplayerPlatform, this.scriptingBackend, this.scriptingAPILevel, this.GetExternalTools());
						ReInput.ghcFXaeluEzFoqotslqiBdlfTausB(this, new Func<ConfigVars, object>(this.MaUFOigLJiBHphivoXRUuvCYICZS), this._userData.ConfigVars, this._controllerDataFiles, this._userData, htINlgmxNexIbIrQdnMVxwpDgsQg, new Action<Platform>(this.ooqRbJWoklisIrJAQIcphGgpCHSeA));
						this.gndUKWRWorcSDOnRbQywHuwZeDut = true;
						this.wozeTqoQOvgyIaSnGHvcXUxOnJKsA = false;
						if (!string.IsNullOrEmpty(text))
						{
							Logger.LogWarning(text);
						}
						this.OnInitialized();
					}
				}
			}
			catch (Exception ex)
			{
				this.tHJmeEvchpZZRyKLLCvltrJsViAc(InputManager_Base.pZyYngcgrrcGDnNrqThbJGGNYRnn.Initialization, "initialization", ex);
			}
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00017187 File Offset: 0x00015387
		private void ooqRbJWoklisIrJAQIcphGgpCHSeA(Platform A_1)
		{
			this.platform = A_1;
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x000477F8 File Offset: 0x000459F8
		private object MaUFOigLJiBHphivoXRUuvCYICZS(ConfigVars A_1)
		{
			List<Assembly> list;
			if (UnityTools.unityVersion < UnityTools.UnityVersion.UNITY_5_0)
			{
				list = this.SEDkRcKjjdvRHNfwUprHyFJYrnRI();
			}
			else
			{
				list = null;
			}
			return RDHKzyNSrWkHHkaXhIYNmropmNTx.ghcFXaeluEzFoqotslqiBdlfTausB(this.SQwGNuqoFGcGqFHCSyHoVAOBXyJR(), list, A_1);
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00047828 File Offset: 0x00045A28
		private List<Assembly> SEDkRcKjjdvRHNfwUprHyFJYrnRI()
		{
			List<TextAsset> list = new List<TextAsset>();
			this.nLwdzLZsNUgKpwbsxpjUlLBzQSby(list, UnityTools.GetCurrentPlatformResourecesDLLPaths());
			List<Assembly> list2 = new List<Assembly>();
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				if (!(list[i] == null))
				{
					Assembly assembly = Assembly.Load(list[i].bytes);
					list2.Add(assembly);
				}
			}
			if (list2 == null || list2.Count == 0)
			{
				return null;
			}
			return list2;
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x00047898 File Offset: 0x00045A98
		private List<Assembly> lAfpLPSjvFUicajvyRAdrCzkgHxaA()
		{
			bool flag = false;
			List<Assembly> list;
			try
			{
				if (string.IsNullOrEmpty(this.SQwGNuqoFGcGqFHCSyHoVAOBXyJR()))
				{
					list = null;
				}
				else
				{
					Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
					if (assemblies == null)
					{
						flag = true;
						throw new Exception();
					}
					Assembly assembly = Array.Find<Assembly>(assemblies, new Predicate<Assembly>(this.jZOdPMoBjMBMdFxWjBOyKsEfJTZB));
					if (assembly == null)
					{
						flag = true;
						throw new Exception();
					}
					List<Assembly> list2 = new List<Assembly>();
					list2.Add(assembly);
					list = list2;
				}
			}
			catch
			{
				if (flag)
				{
					Logger.LogError("Failed to initialize native input libraries. Falling back to Unity input. Controllers support will be limited and many special features will not be available. " + (UnityTools.isStandalonePlatform ? "If this is an IL2CPP build, Rewired does not support native input in an IL2CPP Standalone build at this time due to technical issues. This issue is being worked on." : ""));
				}
				list = null;
			}
			return list;
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x00047934 File Offset: 0x00045B34
		private byte[] OlMJjCKCNrNJrhYXlSbiVWuZfcCf()
		{
			byte[] array;
			try
			{
				string text = this.SQwGNuqoFGcGqFHCSyHoVAOBXyJR();
				if (string.IsNullOrEmpty(text))
				{
					array = null;
				}
				else
				{
					string text2 = text + "_Lib";
					string text3 = "Rewired.Internal.PlatformDLL";
					if (!ReflectionTools.IsAssemblyLoaded(text2, true, true))
					{
						array = null;
					}
					else
					{
						Type typeInAssembly = ReflectionTools.GetTypeInAssembly(text3, text2, false);
						if (typeInAssembly == null)
						{
							array = null;
						}
						else
						{
							array = typeInAssembly.InvokeMember("GetBytes", 280, null, null, null) as byte[];
						}
					}
				}
			}
			catch (Exception)
			{
				throw;
			}
			return array;
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x000479B8 File Offset: 0x00045BB8
		private void nLwdzLZsNUgKpwbsxpjUlLBzQSby(List<TextAsset> A_1, List<string> A_2)
		{
			if (A_1 == null || A_2 == null)
			{
				return;
			}
			for (int i = 0; i < A_2.Count; i++)
			{
				string text = A_2[i];
				if (!string.IsNullOrEmpty(text))
				{
					TextAsset textAsset = (TextAsset)Resources.Load(text);
					if (textAsset == null)
					{
						Logger.LogError(A_2[i] + " not found in Resources!");
						return;
					}
					A_1.Add(textAsset);
				}
			}
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00047A20 File Offset: 0x00045C20
		private string RFJjbnJkbvhKjzTkEehCFEZmptlcb()
		{
			if (this.editorPlatform == EditorPlatform.None)
			{
				return null;
			}
			if (this.yzxrcMIUoLlJkjwtEmeEhxKegSMH())
			{
				return null;
			}
			string text = string.Format("The current build target is set to {0}. Controller capabilities in the Unity editor may not accurately reflect those in a {0} build.", this.platform.ToString());
			switch (this.editorPlatform)
			{
			case EditorPlatform.OSX:
				this.platform = Platform.OSX;
				break;
			case EditorPlatform.Windows:
				this.platform = Platform.Windows;
				break;
			case EditorPlatform.Linux:
				this.platform = Platform.Linux;
				break;
			default:
				text = "Unsupported Unity editor platform detected. Input is not guarateed to function in the editor.";
				break;
			}
			return text;
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00047A9C File Offset: 0x00045C9C
		private bool yzxrcMIUoLlJkjwtEmeEhxKegSMH()
		{
			switch (this.editorPlatform)
			{
			case EditorPlatform.OSX:
				if (this.platform == Platform.OSX)
				{
					return true;
				}
				break;
			case EditorPlatform.Windows:
				if (this.platform == Platform.Windows)
				{
					return true;
				}
				break;
			case EditorPlatform.Linux:
				if (this.platform == Platform.Linux)
				{
					return true;
				}
				break;
			}
			return false;
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x00047AE8 File Offset: 0x00045CE8
		private string SQwGNuqoFGcGqFHCSyHoVAOBXyJR()
		{
			if (!ReInput.isEditor && ReInput.webplayerPlatform != WebplayerPlatform.None)
			{
				return string.Empty;
			}
			Platform currentPlatform = ReInput.currentPlatform;
			if (currentPlatform == Platform.Windows)
			{
				return "Rewired_Windows";
			}
			if (currentPlatform == Platform.OSX)
			{
				return "Rewired_OSX";
			}
			if (currentPlatform != Platform.Linux)
			{
				return string.Empty;
			}
			return "Rewired_Linux";
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x00047B34 File Offset: 0x00045D34
		private bool dQAAFmHxrImwiiMPiTyKUcCmmOsc()
		{
			this.vRBBjKtqDZAVWOroegLQdsaTEyblA = false;
			if (!ReInput.isReady)
			{
				return true;
			}
			if (Application.isPlaying)
			{
				if (Application.isEditor)
				{
					Logger.LogWarning("Only one Rewired Input Manager may exist in a scene. This additional Rewired Input Manager game object will be deleted. You may see this warning if you are loading a new level that contains a Rewired Input Manager. If that's the case, you can safely ignore this warning. This warning will never be logged in a build.");
				}
				Object.Destroy(base.gameObject);
				return false;
			}
			this.vRBBjKtqDZAVWOroegLQdsaTEyblA = true;
			Logger.LogWarning("Only one Rewired Input Manager may exist in a scene.");
			return false;
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x00017190 File Offset: 0x00015390
		protected void RecompileStart()
		{
			ReInput.ekcGLRfcLYLIpPDVLuRvEZpAgUIl();
			ReInput.WJyVRdWqvayJSHVRWGWGhPYqSetk();
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x0001719C File Offset: 0x0001539C
		protected void RecompileEnd()
		{
			if (!Application.isPlaying)
			{
				bool runInEditMode = this.userData.ConfigVars.runInEditMode;
				return;
			}
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x000171B7 File Offset: 0x000153B7
		protected void OnSceneLoaded()
		{
			if (ReInput.isReady)
			{
				ReInput.mdEaVEkedVRyuUMZHJPYEFmkEhyl();
			}
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00047B88 File Offset: 0x00045D88
		private void tHJmeEvchpZZRyKLLCvltrJsViAc(InputManager_Base.pZyYngcgrrcGDnNrqThbJGGNYRnn A_1, string A_2, Exception A_3)
		{
			A_2 = "An exception occurred during " + A_2 + ".";
			bool flag = false;
			if (A_1 == InputManager_Base.pZyYngcgrrcGDnNrqThbJGGNYRnn.Initialization || A_1 == InputManager_Base.pZyYngcgrrcGDnNrqThbJGGNYRnn.Destroy)
			{
				A_2 += " Input will not function.";
				flag = true;
			}
			else
			{
				A_2 += " Rewired will attempt to continue running.";
			}
			Exception ex = ((A_3.InnerException != null) ? A_3.InnerException : A_3);
			string text = A_2;
			string text2 = "\n\nException:\n";
			Exception ex2 = ((A_3.InnerException != null) ? A_3.InnerException : A_3);
			Logger.LogException(ex, text + text2 + ((ex2 != null) ? ex2.ToString() : null));
			if (flag)
			{
				this.wozeTqoQOvgyIaSnGHvcXUxOnJKsA = true;
			}
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x000171C5 File Offset: 0x000153C5
		[CustomObfuscation(rename = false)]
		internal void ResetAll()
		{
			this.OnDestroy();
			this.MQqsktHEiJtDCORqOkWniiyoxxh();
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x000171D4 File Offset: 0x000153D4
		[CustomObfuscation(rename = false)]
		internal EditorPlatform GetEditorPlatform()
		{
			if (!this.gndUKWRWorcSDOnRbQywHuwZeDut && !this._detectedPlatformInEditor)
			{
				this.DetectPlatform();
			}
			this._detectedPlatformInEditor = true;
			return this.editorPlatform;
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x00047C18 File Offset: 0x00045E18
		[CustomObfuscation(rename = false)]
		internal void GetSupportedEditModeControllerTypes(out bool keyboardSupported, out bool mouseSupported, out bool joystickSupported)
		{
			keyboardSupported = this._userData.ConfigVars.IsEditModeInputSupported(ControllerType.Keyboard, this.editorPlatform);
			mouseSupported = this._userData.ConfigVars.IsEditModeInputSupported(ControllerType.Mouse, this.editorPlatform);
			joystickSupported = this._userData.ConfigVars.IsEditModeInputSupported(ControllerType.Joystick, this.editorPlatform);
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x00047C70 File Offset: 0x00045E70
		[CustomObfuscation(rename = false)]
		internal bool IsEditModeSupported()
		{
			if (this.editorPlatform == EditorPlatform.None)
			{
				this.GetEditorPlatform();
			}
			bool flag = this._userData.ConfigVars.IsEditModeInputSupported(ControllerType.Keyboard, this.editorPlatform);
			bool flag2 = this._userData.ConfigVars.IsEditModeInputSupported(ControllerType.Mouse, this.editorPlatform);
			bool flag3 = this._userData.ConfigVars.IsEditModeInputSupported(ControllerType.Joystick, this.editorPlatform);
			return flag || flag2 || flag3;
		}

		// Token: 0x0600074A RID: 1866
		protected abstract void OnInitialized();

		// Token: 0x0600074B RID: 1867
		protected abstract void OnDeinitialized();

		// Token: 0x0600074C RID: 1868
		protected abstract void DetectPlatform();

		// Token: 0x0600074D RID: 1869
		protected abstract void CheckRecompile();

		// Token: 0x0600074E RID: 1870
		protected abstract IExternalTools GetExternalTools();

		// Token: 0x06000750 RID: 1872 RVA: 0x0001721A File Offset: 0x0001541A
		[CompilerGenerated]
		private bool jZOdPMoBjMBMdFxWjBOyKsEfJTZB(Assembly A_1)
		{
			return string.Equals(A_1.GetName().Name, this.SQwGNuqoFGcGqFHCSyHoVAOBXyJR(), 5);
		}

		// Token: 0x040005EF RID: 1519
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private bool _dontDestroyOnLoad = true;

		// Token: 0x040005F0 RID: 1520
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private UserData _userData = new UserData();

		// Token: 0x040005F1 RID: 1521
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private ControllerDataFiles _controllerDataFiles;

		// Token: 0x040005F2 RID: 1522
		protected bool isCompiling;

		// Token: 0x040005F3 RID: 1523
		[NonSerialized]
		private bool gndUKWRWorcSDOnRbQywHuwZeDut;

		// Token: 0x040005F4 RID: 1524
		[NonSerialized]
		private bool wozeTqoQOvgyIaSnGHvcXUxOnJKsA;

		// Token: 0x040005F5 RID: 1525
		[NonSerialized]
		protected EditorPlatform editorPlatform;

		// Token: 0x040005F6 RID: 1526
		[NonSerialized]
		protected Platform platform;

		// Token: 0x040005F7 RID: 1527
		[NonSerialized]
		protected WebplayerPlatform webplayerPlatform;

		// Token: 0x040005F8 RID: 1528
		[NonSerialized]
		protected bool isEditor;

		// Token: 0x040005F9 RID: 1529
		[NonSerialized]
		protected bool _detectedPlatformInEditor;

		// Token: 0x040005FA RID: 1530
		[CustomObfuscation(rename = false)]
		[NonSerialized]
		protected ScriptingBackend scriptingBackend = ScriptingBackend.DotNet;

		// Token: 0x040005FB RID: 1531
		[CustomObfuscation(rename = false)]
		[NonSerialized]
		protected ScriptingAPILevel scriptingAPILevel;

		// Token: 0x040005FC RID: 1532
		[NonSerialized]
		private bool vRBBjKtqDZAVWOroegLQdsaTEyblA;

		// Token: 0x040005FD RID: 1533
		private bool EYZEFdKAVaOERyegHkNiEjWfShzvA;

		// Token: 0x020000E1 RID: 225
		private enum pZyYngcgrrcGDnNrqThbJGGNYRnn
		{
			// Token: 0x040005FF RID: 1535
			Initialization,
			// Token: 0x04000600 RID: 1536
			Update,
			// Token: 0x04000601 RID: 1537
			Destroy
		}
	}
}
