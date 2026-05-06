using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Rewired;
using Rewired.Config;
using Rewired.Data;
using Rewired.Interfaces;
using Rewired.Platforms;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;

// Token: 0x02000022 RID: 34
internal class EEPiLkdYZxWiqAyXYxpXevPzXUif : PlatformInputManager, INativePlatformHelper
{
	// Token: 0x06000170 RID: 368 RVA: 0x00016850 File Offset: 0x00014A50
	public EEPiLkdYZxWiqAyXYxpXevPzXUif(ConfigVars A_1, Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> A_2, Func<int> A_3)
	{
		try
		{
			this.jNfPAFzFfGDhyfDHhHWTmfpBQWJbA = A_1.windowsStandalonePrimaryInputSource;
			this.CRNcVhgipTaMdJCJVtwWQsaresvBA = new Func<PidVid, bool>(EEPiLkdYZxWiqAyXYxpXevPzXUif.fKIhdRyuHrDpfQprIbffakxOYuPgA.<>9.jRDDlDDvadHOUFDTPCSwrGnFpoaYA);
			bool flag = UnityTools.platform == Platform.WindowsAppStore || UnityTools.platform == Platform.Windows81Store || UnityTools.platform == Platform.WindowsPhone8;
			bool flag2 = UnityTools.platform == Platform.Windows && (this.jNfPAFzFfGDhyfDHhHWTmfpBQWJbA == WindowsStandalonePrimaryInputSource.DirectInput || this.jNfPAFzFfGDhyfDHhHWTmfpBQWJbA == WindowsStandalonePrimaryInputSource.RawInput);
			FtihauKxvHeWtTboNlOCJnMibaEF ftihauKxvHeWtTboNlOCJnMibaEF = FtihauKxvHeWtTboNlOCJnMibaEF.None;
			if (flag2)
			{
				ftihauKxvHeWtTboNlOCJnMibaEF = (A_1.GetPlatformVar_useWindowsGamingInput() ? FtihauKxvHeWtTboNlOCJnMibaEF.WindowsGamingInput : (A_1.useXInput ? FtihauKxvHeWtTboNlOCJnMibaEF.XInput : FtihauKxvHeWtTboNlOCJnMibaEF.None));
			}
			bool flag3 = ftihauKxvHeWtTboNlOCJnMibaEF == FtihauKxvHeWtTboNlOCJnMibaEF.WindowsGamingInput || ftihauKxvHeWtTboNlOCJnMibaEF == FtihauKxvHeWtTboNlOCJnMibaEF.XInput || this.jNfPAFzFfGDhyfDHhHWTmfpBQWJbA == WindowsStandalonePrimaryInputSource.XInput || this.jNfPAFzFfGDhyfDHhHWTmfpBQWJbA == WindowsStandalonePrimaryInputSource.WindowsGamingInput;
			this.pBeCewEVUcTivUHdopqSJuQwqiQL = A_2;
			this.iitJmsqlXdRMkBDOcCJLKQwOlrMab = A_3;
			bool flag4 = false;
			this.jJmcrSYmyNBKvEAxTdZAzijvcvzh = new IndexedDictionary<int, PlatformInputManager>();
			PlatformInputManager platformInputManager = null;
			if (UnityTools.platform != Platform.WindowsAppStore)
			{
				try
				{
					GrmYzpkdXgSvvtqhhHohmwkdjyLG.FawREQQHeBgfMkLmZBzCTsBvUlss(flag3);
				}
				catch (Exception ex)
				{
					this.OnDestroy();
					Logger.LogWarning("Unable to initialize input source!\n" + ex.Message);
					throw;
				}
			}
			if (flag2)
			{
				if (ftihauKxvHeWtTboNlOCJnMibaEF == FtihauKxvHeWtTboNlOCJnMibaEF.XInput)
				{
					if (this.APmtqUSNkCKhkWUKQtDNLozQyHMm(A_1, false, out platformInputManager))
					{
						flag4 = true;
					}
					else
					{
						A_1.useXInput = false;
					}
				}
				else if (ftihauKxvHeWtTboNlOCJnMibaEF == FtihauKxvHeWtTboNlOCJnMibaEF.WindowsGamingInput && !this.DWUIZEFaBAzPkNvjZFogpkcYERTM(A_1, false, out platformInputManager))
				{
					A_1.SetPlatformVar_useWindowsGamingInput(false);
					if (A_1.useXInput && !flag4)
					{
						Logger.Log("Attempting to fallback to XInput...");
						if (this.APmtqUSNkCKhkWUKQtDNLozQyHMm(A_1, false, out platformInputManager))
						{
							flag4 = true;
							Logger.Log("XInput initialized.");
						}
						else
						{
							A_1.useXInput = false;
						}
					}
				}
			}
			if (flag)
			{
				if (!flag4 && !this.APmtqUSNkCKhkWUKQtDNLozQyHMm(A_1, true, out this.TnWAvlkrAgGUuQqXdFQMVnshCFLhA))
				{
					throw new Exception();
				}
			}
			else if (UnityTools.platform != Platform.WindowsAppStore)
			{
				this.LjSkaxDYaTtoDTdhokifxDlgNFTH = new KWEXrERiOogxltOxFGeHbiEcpZUXA();
				bool flag5 = false;
				if (this.jNfPAFzFfGDhyfDHhHWTmfpBQWJbA == WindowsStandalonePrimaryInputSource.DirectInput)
				{
					flag5 = this.oxUgNggRtUoXotMgxcXrZHAVcKRw(A_1, this.LjSkaxDYaTtoDTdhokifxDlgNFTH, platformInputManager as pdZbsYKWMsxxUIWtRSmSPbWHFntHA);
					if (!flag5)
					{
						Logger.Log("Attempting to fallback to Raw Input...");
						flag5 = this.GdliiJzHVHstFmrbFchjprIrIplc(A_1, this.LjSkaxDYaTtoDTdhokifxDlgNFTH, platformInputManager as pdZbsYKWMsxxUIWtRSmSPbWHFntHA);
						if (flag5)
						{
							A_1.windowsStandalonePrimaryInputSource = WindowsStandalonePrimaryInputSource.RawInput;
							this.jNfPAFzFfGDhyfDHhHWTmfpBQWJbA = A_1.windowsStandalonePrimaryInputSource;
							Logger.Log("Raw Input initialized.");
						}
					}
				}
				else if (this.jNfPAFzFfGDhyfDHhHWTmfpBQWJbA == WindowsStandalonePrimaryInputSource.RawInput)
				{
					flag5 = this.GdliiJzHVHstFmrbFchjprIrIplc(A_1, this.LjSkaxDYaTtoDTdhokifxDlgNFTH, platformInputManager as pdZbsYKWMsxxUIWtRSmSPbWHFntHA);
					if (!flag5)
					{
						Logger.Log("Attempting to fallback to Direct Input...");
						flag5 = this.oxUgNggRtUoXotMgxcXrZHAVcKRw(A_1, this.LjSkaxDYaTtoDTdhokifxDlgNFTH, platformInputManager as pdZbsYKWMsxxUIWtRSmSPbWHFntHA);
						if (flag5)
						{
							A_1.windowsStandalonePrimaryInputSource = WindowsStandalonePrimaryInputSource.DirectInput;
							this.jNfPAFzFfGDhyfDHhHWTmfpBQWJbA = A_1.windowsStandalonePrimaryInputSource;
							Logger.Log("Direct Input initialized.");
						}
					}
				}
				else if (this.jNfPAFzFfGDhyfDHhHWTmfpBQWJbA == WindowsStandalonePrimaryInputSource.XInput)
				{
					A_1.SetPlatformVar_useWindowsGamingInput(false);
					flag5 = this.APmtqUSNkCKhkWUKQtDNLozQyHMm(A_1, true, out this.TnWAvlkrAgGUuQqXdFQMVnshCFLhA);
					flag4 = flag5;
					if (flag5)
					{
						this.DpaJnESJvwYOyvjKxwVmchoIDcho(A_1, this.LjSkaxDYaTtoDTdhokifxDlgNFTH);
					}
					else
					{
						A_1.useXInput = false;
						Logger.Log("Attempting to fallback to Raw Input...");
						flag5 = this.GdliiJzHVHstFmrbFchjprIrIplc(A_1, this.LjSkaxDYaTtoDTdhokifxDlgNFTH, null);
						if (flag5)
						{
							A_1.windowsStandalonePrimaryInputSource = WindowsStandalonePrimaryInputSource.RawInput;
							this.jNfPAFzFfGDhyfDHhHWTmfpBQWJbA = A_1.windowsStandalonePrimaryInputSource;
							Logger.Log("Raw Input initialized.");
						}
					}
				}
				else if (this.jNfPAFzFfGDhyfDHhHWTmfpBQWJbA == WindowsStandalonePrimaryInputSource.WindowsGamingInput)
				{
					bool flag6 = true;
					flag5 = this.DWUIZEFaBAzPkNvjZFogpkcYERTM(A_1, true, out this.TnWAvlkrAgGUuQqXdFQMVnshCFLhA);
					if (!flag5)
					{
						A_1.SetPlatformVar_useWindowsGamingInput(false);
						if (A_1.useXInput && !flag4)
						{
							Logger.Log("Attempting to fallback to XInput...");
							flag5 = this.APmtqUSNkCKhkWUKQtDNLozQyHMm(A_1, true, out this.TnWAvlkrAgGUuQqXdFQMVnshCFLhA);
							flag4 = flag5;
							if (flag5)
							{
								A_1.windowsStandalonePrimaryInputSource = WindowsStandalonePrimaryInputSource.XInput;
								Logger.Log("XInput initialized.");
							}
							else
							{
								A_1.useXInput = false;
							}
						}
						if (!flag5)
						{
							Logger.Log("Attempting to fallback to Raw Input...");
							flag5 = this.GdliiJzHVHstFmrbFchjprIrIplc(A_1, this.LjSkaxDYaTtoDTdhokifxDlgNFTH, null);
							if (flag5)
							{
								flag6 = false;
								A_1.windowsStandalonePrimaryInputSource = WindowsStandalonePrimaryInputSource.RawInput;
								this.jNfPAFzFfGDhyfDHhHWTmfpBQWJbA = A_1.windowsStandalonePrimaryInputSource;
								Logger.Log("Raw Input initialized.");
							}
						}
					}
					if (flag5 && flag6)
					{
						this.DpaJnESJvwYOyvjKxwVmchoIDcho(A_1, this.LjSkaxDYaTtoDTdhokifxDlgNFTH);
					}
				}
				if (!flag5)
				{
					throw new Exception();
				}
				this.LjSkaxDYaTtoDTdhokifxDlgNFTH.lAYbYcekpOPjgjepPKpthFCkyNSD += new Action<EventArgs>(this.lLMwTrOqTadRjNziOGuwymSPrfxq);
				this.LjSkaxDYaTtoDTdhokifxDlgNFTH.qXSRwpUhhUGSogTGcbEHsYqdpOrL += new Action<EventArgs>(this.eTnwZFZdIAjYjdVtAVfWOZwsMRCeA);
			}
			if (this.TnWAvlkrAgGUuQqXdFQMVnshCFLhA == null)
			{
				throw new Exception("No primary input manager could be initialized.");
			}
			this.PtVReJqmBbAMbkqrNxYqnvFihZWv = new Action<int, ControllerDataUpdater>(this.UpdateControllerData);
		}
		catch (Exception ex2)
		{
			this.OnDestroy();
			Logger.LogWarning("Unable to initialize input source!\n" + ex2.Message);
			throw;
		}
	}

	// Token: 0x1700002D RID: 45
	// (get) Token: 0x06000171 RID: 369 RVA: 0x00016CF0 File Offset: 0x00014EF0
	bool INativePlatformHelper.isApplicationFocused
	{
		get
		{
			IntPtr intPtr = aPTFhcKXsMugbpYfeQRRuaRnxIuN.XkASuBJHHrHhvHeEFDkHsZwVLQgtA();
			IntPtr intPtr2 = aPTFhcKXsMugbpYfeQRRuaRnxIuN.CVRRqZjKLPohIzNJwImCGKQvUmKOA();
			return intPtr2 != IntPtr.Zero && intPtr == intPtr2;
		}
	}

	// Token: 0x06000172 RID: 370 RVA: 0x00016D20 File Offset: 0x00014F20
	private bool oxUgNggRtUoXotMgxcXrZHAVcKRw(ConfigVars A_1, KWEXrERiOogxltOxFGeHbiEcpZUXA A_2, pdZbsYKWMsxxUIWtRSmSPbWHFntHA A_3)
	{
		MNCrGftDaJbtLRQPWFHofBGXnUpSA mncrGftDaJbtLRQPWFHofBGXnUpSA = null;
		EKrFWWeboKDNhytmmvYsVkYAdgxJA ekrFWWeboKDNhytmmvYsVkYAdgxJA = null;
		try
		{
			mncrGftDaJbtLRQPWFHofBGXnUpSA = new MNCrGftDaJbtLRQPWFHofBGXnUpSA(A_1, null, null, null, false, A_1.GetPlatformVar_useNativeMouse(), A_1.GetPlatformVar_useNativeKeyboard(), A_1.GetPlatformVar_useEnhancedDeviceSupport());
			ekrFWWeboKDNhytmmvYsVkYAdgxJA = new EKrFWWeboKDNhytmmvYsVkYAdgxJA(A_1.updateLoop, A_3, A_2.tPoFIPBstEDkmEtQbWxKLjCzAetF, this.pBeCewEVUcTivUHdopqSJuQwqiQL, this.iitJmsqlXdRMkBDOcCJLKQwOlrMab);
			this.TnWAvlkrAgGUuQqXdFQMVnshCFLhA = ekrFWWeboKDNhytmmvYsVkYAdgxJA;
			this.jJmcrSYmyNBKvEAxTdZAzijvcvzh.Add(5, mncrGftDaJbtLRQPWFHofBGXnUpSA);
			this.jJmcrSYmyNBKvEAxTdZAzijvcvzh.Add(1, this.TnWAvlkrAgGUuQqXdFQMVnshCFLhA);
			A_2.LiumGYePPSpCwYyqnVAyvIgcxTUp += new Action<nrupltSYssJgFMapTkUwNsLRhXQV, TBRHMshpFVYbRNaDhpWizgDcUBPSA>(mncrGftDaJbtLRQPWFHofBGXnUpSA.YYbcBLbFSdxJcRnpBrNKPJvTXpcRA);
			mncrGftDaJbtLRQPWFHofBGXnUpSA.DeviceConnectedEvent += new Action<BridgedController>(this.fcqBltAakmtvPtLQCzjCtsxGnDGGb);
			mncrGftDaJbtLRQPWFHofBGXnUpSA.DeviceDisconnectedEvent += new Action<ControllerDisconnectedEventArgs>(this.gctfuaVNlwbUmPpdIqpZdZqhjAZV);
			mncrGftDaJbtLRQPWFHofBGXnUpSA.UpdateControllerInfoEvent += new Action<UpdateControllerInfoEventArgs>(this.zWSJinrKxuOCydftDldwzbmTyIHb);
			ekrFWWeboKDNhytmmvYsVkYAdgxJA.DeviceConnectedEvent += new Action<BridgedController>(this.fcqBltAakmtvPtLQCzjCtsxGnDGGb);
			ekrFWWeboKDNhytmmvYsVkYAdgxJA.DeviceDisconnectedEvent += new Action<ControllerDisconnectedEventArgs>(this.gctfuaVNlwbUmPpdIqpZdZqhjAZV);
			ekrFWWeboKDNhytmmvYsVkYAdgxJA.UpdateControllerInfoEvent += new Action<UpdateControllerInfoEventArgs>(this.zWSJinrKxuOCydftDldwzbmTyIHb);
			return true;
		}
		catch (Exception)
		{
			if (ekrFWWeboKDNhytmmvYsVkYAdgxJA != null)
			{
				ekrFWWeboKDNhytmmvYsVkYAdgxJA.OnDestroy();
			}
			if (mncrGftDaJbtLRQPWFHofBGXnUpSA != null)
			{
				mncrGftDaJbtLRQPWFHofBGXnUpSA.OnDestroy();
			}
			Logger.LogWarning("Unable to initialize Direct Input! ");
		}
		return false;
	}

	// Token: 0x06000173 RID: 371 RVA: 0x00016E48 File Offset: 0x00015048
	private bool GdliiJzHVHstFmrbFchjprIrIplc(ConfigVars A_1, KWEXrERiOogxltOxFGeHbiEcpZUXA A_2, pdZbsYKWMsxxUIWtRSmSPbWHFntHA A_3)
	{
		MNCrGftDaJbtLRQPWFHofBGXnUpSA mncrGftDaJbtLRQPWFHofBGXnUpSA = null;
		try
		{
			mncrGftDaJbtLRQPWFHofBGXnUpSA = new MNCrGftDaJbtLRQPWFHofBGXnUpSA(A_1, A_3, this.pBeCewEVUcTivUHdopqSJuQwqiQL, this.iitJmsqlXdRMkBDOcCJLKQwOlrMab, true, A_1.GetPlatformVar_useNativeMouse(), A_1.GetPlatformVar_useNativeKeyboard(), A_1.GetPlatformVar_useEnhancedDeviceSupport());
			this.jJmcrSYmyNBKvEAxTdZAzijvcvzh.Add(5, mncrGftDaJbtLRQPWFHofBGXnUpSA);
			A_2.LiumGYePPSpCwYyqnVAyvIgcxTUp += new Action<nrupltSYssJgFMapTkUwNsLRhXQV, TBRHMshpFVYbRNaDhpWizgDcUBPSA>(mncrGftDaJbtLRQPWFHofBGXnUpSA.YYbcBLbFSdxJcRnpBrNKPJvTXpcRA);
			this.TnWAvlkrAgGUuQqXdFQMVnshCFLhA = mncrGftDaJbtLRQPWFHofBGXnUpSA;
			mncrGftDaJbtLRQPWFHofBGXnUpSA.DeviceConnectedEvent += new Action<BridgedController>(this.fcqBltAakmtvPtLQCzjCtsxGnDGGb);
			mncrGftDaJbtLRQPWFHofBGXnUpSA.DeviceDisconnectedEvent += new Action<ControllerDisconnectedEventArgs>(this.gctfuaVNlwbUmPpdIqpZdZqhjAZV);
			mncrGftDaJbtLRQPWFHofBGXnUpSA.UpdateControllerInfoEvent += new Action<UpdateControllerInfoEventArgs>(this.zWSJinrKxuOCydftDldwzbmTyIHb);
			return true;
		}
		catch (Exception)
		{
			Logger.LogWarning("Unable to initialize Raw Input! This error can be caused by running Unity sandboxed.");
			if (mncrGftDaJbtLRQPWFHofBGXnUpSA != null)
			{
				mncrGftDaJbtLRQPWFHofBGXnUpSA.OnDestroy();
			}
		}
		return false;
	}

	// Token: 0x06000174 RID: 372 RVA: 0x00016F08 File Offset: 0x00015108
	private bool DpaJnESJvwYOyvjKxwVmchoIDcho(ConfigVars A_1, KWEXrERiOogxltOxFGeHbiEcpZUXA A_2)
	{
		bool platformVar_useNativeMouse = A_1.GetPlatformVar_useNativeMouse();
		bool platformVar_useNativeKeyboard = A_1.GetPlatformVar_useNativeKeyboard();
		if (!platformVar_useNativeMouse && !platformVar_useNativeKeyboard)
		{
			return false;
		}
		MNCrGftDaJbtLRQPWFHofBGXnUpSA mncrGftDaJbtLRQPWFHofBGXnUpSA = null;
		bool flag;
		try
		{
			mncrGftDaJbtLRQPWFHofBGXnUpSA = new MNCrGftDaJbtLRQPWFHofBGXnUpSA(A_1, null, null, null, false, platformVar_useNativeMouse, platformVar_useNativeKeyboard, A_1.GetPlatformVar_useEnhancedDeviceSupport());
			A_2.LiumGYePPSpCwYyqnVAyvIgcxTUp += new Action<nrupltSYssJgFMapTkUwNsLRhXQV, TBRHMshpFVYbRNaDhpWizgDcUBPSA>(mncrGftDaJbtLRQPWFHofBGXnUpSA.YYbcBLbFSdxJcRnpBrNKPJvTXpcRA);
			this.jJmcrSYmyNBKvEAxTdZAzijvcvzh.Add(5, mncrGftDaJbtLRQPWFHofBGXnUpSA);
			mncrGftDaJbtLRQPWFHofBGXnUpSA.DeviceConnectedEvent += new Action<BridgedController>(this.fcqBltAakmtvPtLQCzjCtsxGnDGGb);
			mncrGftDaJbtLRQPWFHofBGXnUpSA.DeviceDisconnectedEvent += new Action<ControllerDisconnectedEventArgs>(this.gctfuaVNlwbUmPpdIqpZdZqhjAZV);
			mncrGftDaJbtLRQPWFHofBGXnUpSA.UpdateControllerInfoEvent += new Action<UpdateControllerInfoEventArgs>(this.zWSJinrKxuOCydftDldwzbmTyIHb);
			flag = true;
		}
		catch
		{
			Logger.LogWarning("Unable to initialize Raw Input for native mouse handling! Unity mouse input will be used instead.");
			if (mncrGftDaJbtLRQPWFHofBGXnUpSA != null)
			{
				mncrGftDaJbtLRQPWFHofBGXnUpSA.OnDestroy();
			}
			mncrGftDaJbtLRQPWFHofBGXnUpSA = null;
			flag = false;
		}
		return flag;
	}

	// Token: 0x06000175 RID: 373 RVA: 0x00016FC4 File Offset: 0x000151C4
	private bool APmtqUSNkCKhkWUKQtDNLozQyHMm(ConfigVars A_1, bool A_2, out PlatformInputManager A_3)
	{
		UpdateLoopSetting updateLoop = A_1.updateLoop;
		bool flag = false;
		bool flag2;
		try
		{
			if (flag)
			{
				EEPiLkdYZxWiqAyXYxpXevPzXUif.ACIihdZgtoIiZnNyfrPmwhyQKmKf aciihdZgtoIiZnNyfrPmwhyQKmKf = new EEPiLkdYZxWiqAyXYxpXevPzXUif.ACIihdZgtoIiZnNyfrPmwhyQKmKf();
				aciihdZgtoIiZnNyfrPmwhyQKmKf.DxRTRZNvuZlJcUlBDEitMnpyOGjb = 0;
				A_3 = new rStRdHptVddpnzaWcosOFINXXsfo(flag, updateLoop, this.pBeCewEVUcTivUHdopqSJuQwqiQL, new Func<int>(aciihdZgtoIiZnNyfrPmwhyQKmKf.gBmgGKPgJWaaRDvxHnFzENaEbtwKA), this.CRNcVhgipTaMdJCJVtwWQsaresvBA);
				this.jJmcrSYmyNBKvEAxTdZAzijvcvzh.Add(2, A_3);
			}
			else
			{
				A_3 = new rStRdHptVddpnzaWcosOFINXXsfo(flag, updateLoop, this.pBeCewEVUcTivUHdopqSJuQwqiQL, this.iitJmsqlXdRMkBDOcCJLKQwOlrMab, this.CRNcVhgipTaMdJCJVtwWQsaresvBA);
				this.jJmcrSYmyNBKvEAxTdZAzijvcvzh.Add(2, A_3);
				A_3.DeviceConnectedEvent += new Action<BridgedController>(this.fcqBltAakmtvPtLQCzjCtsxGnDGGb);
				A_3.DeviceDisconnectedEvent += new Action<ControllerDisconnectedEventArgs>(this.gctfuaVNlwbUmPpdIqpZdZqhjAZV);
				A_3.UpdateControllerInfoEvent += new Action<UpdateControllerInfoEventArgs>(this.zWSJinrKxuOCydftDldwzbmTyIHb);
			}
			flag2 = true;
		}
		catch
		{
			A_3 = null;
			if (A_2)
			{
				Logger.LogWarning("Unable to initialize XInput!");
			}
			else if (!flag)
			{
				A_1.useXInput = false;
				for (int i = 0; i < this.jJmcrSYmyNBKvEAxTdZAzijvcvzh.Count; i++)
				{
					if (this.jJmcrSYmyNBKvEAxTdZAzijvcvzh[i] != null)
					{
						zrrUgJsvQeUpqndBlqRhgskitusP zrrUgJsvQeUpqndBlqRhgskitusP = this.jJmcrSYmyNBKvEAxTdZAzijvcvzh[i] as zrrUgJsvQeUpqndBlqRhgskitusP;
						if (zrrUgJsvQeUpqndBlqRhgskitusP != null && zrrUgJsvQeUpqndBlqRhgskitusP.HPEOeMbeoGjcISJugXDLrfCQIpfAA != null && zrrUgJsvQeUpqndBlqRhgskitusP.HPEOeMbeoGjcISJugXDLrfCQIpfAA.HYPRSHpfPMQsctOXgJzmkUeNvaRx == FtihauKxvHeWtTboNlOCJnMibaEF.XInput)
						{
							zrrUgJsvQeUpqndBlqRhgskitusP.HPEOeMbeoGjcISJugXDLrfCQIpfAA = null;
						}
					}
				}
				Logger.LogWarning("Unable to initialize XInput! XInput controllers will be handled by " + this.jNfPAFzFfGDhyfDHhHWTmfpBQWJbA.ToString() + " instead. Vibration is not supported and the L/R triggers are treated as a single axis and input cannot be detected when both are pressed simultaneously. ");
			}
			flag2 = false;
		}
		return flag2;
	}

	// Token: 0x06000176 RID: 374 RVA: 0x00017144 File Offset: 0x00015344
	private bool DWUIZEFaBAzPkNvjZFogpkcYERTM(ConfigVars A_1, bool A_2, out PlatformInputManager A_3)
	{
		UpdateLoopSetting updateLoop = A_1.updateLoop;
		if (!A_1.GetPlatformVar_useWindowsGamingInput() && !A_2)
		{
			A_3 = null;
			return false;
		}
		bool flag;
		try
		{
			A_3 = new PiAjliylFKbtfJGjqPfyOLLGVewZ(A_1, this.pBeCewEVUcTivUHdopqSJuQwqiQL, this.iitJmsqlXdRMkBDOcCJLKQwOlrMab, this.CRNcVhgipTaMdJCJVtwWQsaresvBA);
			if (A_2)
			{
				this.TnWAvlkrAgGUuQqXdFQMVnshCFLhA = A_3;
			}
			this.jJmcrSYmyNBKvEAxTdZAzijvcvzh.Add(30, A_3);
			A_3.DeviceConnectedEvent += new Action<BridgedController>(this.fcqBltAakmtvPtLQCzjCtsxGnDGGb);
			A_3.DeviceDisconnectedEvent += new Action<ControllerDisconnectedEventArgs>(this.gctfuaVNlwbUmPpdIqpZdZqhjAZV);
			A_3.UpdateControllerInfoEvent += new Action<UpdateControllerInfoEventArgs>(this.zWSJinrKxuOCydftDldwzbmTyIHb);
			flag = true;
		}
		catch (Exception)
		{
			A_3 = null;
			if (!A_2)
			{
				A_1.SetPlatformVar_useWindowsGamingInput(false);
				for (int i = 0; i < this.jJmcrSYmyNBKvEAxTdZAzijvcvzh.Count; i++)
				{
					if (this.jJmcrSYmyNBKvEAxTdZAzijvcvzh[i] != null)
					{
						zrrUgJsvQeUpqndBlqRhgskitusP zrrUgJsvQeUpqndBlqRhgskitusP = this.jJmcrSYmyNBKvEAxTdZAzijvcvzh[i] as zrrUgJsvQeUpqndBlqRhgskitusP;
						if (zrrUgJsvQeUpqndBlqRhgskitusP != null && zrrUgJsvQeUpqndBlqRhgskitusP.HPEOeMbeoGjcISJugXDLrfCQIpfAA != null && zrrUgJsvQeUpqndBlqRhgskitusP.HPEOeMbeoGjcISJugXDLrfCQIpfAA.HYPRSHpfPMQsctOXgJzmkUeNvaRx == FtihauKxvHeWtTboNlOCJnMibaEF.WindowsGamingInput)
						{
							zrrUgJsvQeUpqndBlqRhgskitusP.HPEOeMbeoGjcISJugXDLrfCQIpfAA = null;
						}
					}
				}
			}
			Logger.LogWarning("Unable to initialize Windows Gaming Input! ");
			flag = false;
		}
		return flag;
	}

	// Token: 0x1700002E RID: 46
	// (get) Token: 0x06000177 RID: 375 RVA: 0x000032FD File Offset: 0x000014FD
	[CustomObfuscation(rename = false)]
	public override int deviceCount
	{
		get
		{
			return this.WzlycopLnhFetSPazBAvnjUYOJRp.TmIUqclFlLwOLqcPatYAFkorckeC;
		}
	}

	// Token: 0x1700002F RID: 47
	// (get) Token: 0x06000178 RID: 376 RVA: 0x0000330A File Offset: 0x0000150A
	[CustomObfuscation(rename = false)]
	public override PlatformInputManager primaryInputManager
	{
		get
		{
			return this.TnWAvlkrAgGUuQqXdFQMVnshCFLhA;
		}
	}

	// Token: 0x17000030 RID: 48
	// (get) Token: 0x06000179 RID: 377 RVA: 0x00003312 File Offset: 0x00001512
	[CustomObfuscation(rename = false)]
	public override IInputSource inputSource
	{
		get
		{
			return this.TnWAvlkrAgGUuQqXdFQMVnshCFLhA.inputSource;
		}
	}

	// Token: 0x17000031 RID: 49
	// (get) Token: 0x0600017A RID: 378 RVA: 0x0000331F File Offset: 0x0000151F
	[CustomObfuscation(rename = false)]
	public override InputSource inputSourceType
	{
		get
		{
			if (this.TnWAvlkrAgGUuQqXdFQMVnshCFLhA == null)
			{
				return InputSource.None;
			}
			return this.TnWAvlkrAgGUuQqXdFQMVnshCFLhA.inputSourceType;
		}
	}

	// Token: 0x0600017B RID: 379 RVA: 0x00017260 File Offset: 0x00015460
	[CustomObfuscation(rename = false)]
	public override void Initialize()
	{
		this.EuXbrMpTNnExlhLQxfnJEBdGeKvnc = true;
		this.WzlycopLnhFetSPazBAvnjUYOJRp = new EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA();
		for (int i = 0; i < this.jJmcrSYmyNBKvEAxTdZAzijvcvzh.Count; i++)
		{
			this.jJmcrSYmyNBKvEAxTdZAzijvcvzh[i].Initialize();
		}
	}

	// Token: 0x0600017C RID: 380 RVA: 0x000172A8 File Offset: 0x000154A8
	public override void LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(UpdateLoopType A_1)
	{
		for (int i = 0; i < this.jJmcrSYmyNBKvEAxTdZAzijvcvzh.Count; i++)
		{
			this.jJmcrSYmyNBKvEAxTdZAzijvcvzh[i].Update(A_1);
		}
	}

	// Token: 0x0600017D RID: 381 RVA: 0x000172E0 File Offset: 0x000154E0
	[CustomObfuscation(rename = false)]
	public override void OnDestroy()
	{
		for (int i = this.jJmcrSYmyNBKvEAxTdZAzijvcvzh.Count - 1; i >= 0; i--)
		{
			this.jJmcrSYmyNBKvEAxTdZAzijvcvzh[i].OnDestroy();
		}
		this.jJmcrSYmyNBKvEAxTdZAzijvcvzh.Clear();
		if (this.LjSkaxDYaTtoDTdhokifxDlgNFTH != null)
		{
			this.LjSkaxDYaTtoDTdhokifxDlgNFTH.deuHWHvFhzwbsPVKhKVwPZaKrZpP();
			this.LjSkaxDYaTtoDTdhokifxDlgNFTH = null;
		}
		GrmYzpkdXgSvvtqhhHohmwkdjyLG.GrwGosUQDXkAAFogxIRNahwqTVnCA();
	}

	// Token: 0x0600017E RID: 382 RVA: 0x00003336 File Offset: 0x00001536
	[CustomObfuscation(rename = false)]
	public override Action<int, ControllerDataUpdater> GetInputDataUpdateDelegate()
	{
		return this.PtVReJqmBbAMbkqrNxYqnvFihZWv;
	}

	// Token: 0x0600017F RID: 383 RVA: 0x0000333E File Offset: 0x0000153E
	[CustomObfuscation(rename = false)]
	public override void UpdateControllerData(int controllerId, ControllerDataUpdater data)
	{
		this.jJmcrSYmyNBKvEAxTdZAzijvcvzh.GetValue((int)data.source).UpdateControllerData(this.WzlycopLnhFetSPazBAvnjUYOJRp.ierHhaknRfmFkYWNvWpgklaFIBntA(controllerId, data.source, EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr.Connected), data);
	}

	// Token: 0x06000180 RID: 384 RVA: 0x00002987 File Offset: 0x00000B87
	[CustomObfuscation(rename = false)]
	public override void SystemDeviceConnected()
	{
	}

	// Token: 0x06000181 RID: 385 RVA: 0x00002987 File Offset: 0x00000B87
	[CustomObfuscation(rename = false)]
	public override void SystemDeviceDisconnected()
	{
	}

	// Token: 0x06000182 RID: 386 RVA: 0x00002987 File Offset: 0x00000B87
	[CustomObfuscation(rename = false)]
	public override void SetUnityJoystickId(int joystickId, int unityJoystickId)
	{
	}

	// Token: 0x06000183 RID: 387 RVA: 0x00017340 File Offset: 0x00015540
	[CustomObfuscation(rename = false)]
	public override IUnifiedMouseSource GetUnifiedMouseSource()
	{
		for (int i = 0; i < this.jJmcrSYmyNBKvEAxTdZAzijvcvzh.Count; i++)
		{
			IUnifiedMouseSource unifiedMouseSource = this.jJmcrSYmyNBKvEAxTdZAzijvcvzh[i].GetUnifiedMouseSource();
			if (unifiedMouseSource != null)
			{
				return unifiedMouseSource;
			}
		}
		return null;
	}

	// Token: 0x06000184 RID: 388 RVA: 0x0001737C File Offset: 0x0001557C
	[CustomObfuscation(rename = false)]
	public override IUnifiedKeyboardSource GetUnifiedKeyboardSource()
	{
		for (int i = 0; i < this.jJmcrSYmyNBKvEAxTdZAzijvcvzh.Count; i++)
		{
			IUnifiedKeyboardSource unifiedKeyboardSource = this.jJmcrSYmyNBKvEAxTdZAzijvcvzh[i].GetUnifiedKeyboardSource();
			if (unifiedKeyboardSource != null)
			{
				return unifiedKeyboardSource;
			}
		}
		return null;
	}

	// Token: 0x06000185 RID: 389 RVA: 0x0000336A File Offset: 0x0000156A
	private void fcqBltAakmtvPtLQCzjCtsxGnDGGb(BridgedController A_1)
	{
		if (A_1 == null)
		{
			return;
		}
		this.WzlycopLnhFetSPazBAvnjUYOJRp.SPekqkBRzYLDikkStVOLQlMVfFEp(A_1);
		if (this._DeviceConnectedEvent != null)
		{
			this._DeviceConnectedEvent.Invoke(A_1);
		}
	}

	// Token: 0x06000186 RID: 390 RVA: 0x00003390 File Offset: 0x00001590
	private void gctfuaVNlwbUmPpdIqpZdZqhjAZV(ControllerDisconnectedEventArgs A_1)
	{
		if (A_1 == null)
		{
			return;
		}
		this.WzlycopLnhFetSPazBAvnjUYOJRp.hRfFXRpxPxcQpwoAbKMjRrDUWsPo(A_1);
		if (this._DeviceDisconnectedEvent != null)
		{
			this._DeviceDisconnectedEvent.Invoke(A_1);
		}
	}

	// Token: 0x06000187 RID: 391 RVA: 0x000173B8 File Offset: 0x000155B8
	private void lLMwTrOqTadRjNziOGuwymSPrfxq(EventArgs A_1)
	{
		if (!this.EuXbrMpTNnExlhLQxfnJEBdGeKvnc)
		{
			return;
		}
		for (int i = 0; i < this.jJmcrSYmyNBKvEAxTdZAzijvcvzh.Count; i++)
		{
			this.jJmcrSYmyNBKvEAxTdZAzijvcvzh[i].SystemDeviceConnected();
		}
	}

	// Token: 0x06000188 RID: 392 RVA: 0x000173F8 File Offset: 0x000155F8
	private void eTnwZFZdIAjYjdVtAVfWOZwsMRCeA(EventArgs A_1)
	{
		if (!this.EuXbrMpTNnExlhLQxfnJEBdGeKvnc)
		{
			return;
		}
		for (int i = 0; i < this.jJmcrSYmyNBKvEAxTdZAzijvcvzh.Count; i++)
		{
			this.jJmcrSYmyNBKvEAxTdZAzijvcvzh[i].SystemDeviceDisconnected();
		}
	}

	// Token: 0x06000189 RID: 393 RVA: 0x00017438 File Offset: 0x00015638
	private void zWSJinrKxuOCydftDldwzbmTyIHb(UpdateControllerInfoEventArgs A_1)
	{
		if (A_1 == null || A_1.sourceJoystick == null)
		{
			return;
		}
		this.WzlycopLnhFetSPazBAvnjUYOJRp.JLIHgoGsfZBJCPIRzbKpBZHvzvUqA(A_1.sourceJoystick.rewiredId, A_1.sourceJoystick.inputManagerId);
		EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr yfyrjsLYCcUGjqCvGhhYKmFEEdBr = EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr.Connected;
		int num = this.WzlycopLnhFetSPazBAvnjUYOJRp.JjiPoMMoHdJlaTXIWDNnGddsKSiT(A_1.sourceJoystick.rewiredId, yfyrjsLYCcUGjqCvGhhYKmFEEdBr);
		if (num < 0)
		{
			yfyrjsLYCcUGjqCvGhhYKmFEEdBr = EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr.Disconnected;
			num = this.WzlycopLnhFetSPazBAvnjUYOJRp.JjiPoMMoHdJlaTXIWDNnGddsKSiT(A_1.sourceJoystick.rewiredId, yfyrjsLYCcUGjqCvGhhYKmFEEdBr);
		}
		if (num < 0)
		{
			return;
		}
		EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.xmlXmqsdOUNwkKwmhPjqEeOroqpK xmlXmqsdOUNwkKwmhPjqEeOroqpK = this.WzlycopLnhFetSPazBAvnjUYOJRp.TuHyrvzQLjujwBmtSEKpiIYYZuyE(num, yfyrjsLYCcUGjqCvGhhYKmFEEdBr);
		if (this._UpdateControllerInfoEvent != null)
		{
			this._UpdateControllerInfoEvent.Invoke(new UpdateControllerInfoEventArgs(new EEPiLkdYZxWiqAyXYxpXevPzXUif.GfaIhxEwCuLvfuzVtadLTmTFjvdLA(A_1.sourceJoystick, xmlXmqsdOUNwkKwmhPjqEeOroqpK.TngTwyzAiPPOoUwRkkRZXOyHbQSi)));
		}
	}

	// Token: 0x04000136 RID: 310
	private const bool gNAqSTbKUUwqHMsBYdjudDKgjpuE = false;

	// Token: 0x04000137 RID: 311
	private const bool gFoJMMGwfEGVxiTaFKjdwhaqPKHn = false;

	// Token: 0x04000138 RID: 312
	private const bool fLkekDsOObtVLQeGPbEqCElcsoKW = false;

	// Token: 0x04000139 RID: 313
	private const bool pNtMNYwXLHsgXDzkRQdzbPbvWIFp = false;

	// Token: 0x0400013A RID: 314
	private const bool hpCwKYSHFkEefuEZZELHMhUXZvAu = false;

	// Token: 0x0400013B RID: 315
	private const bool rLxHiXJkhppZMYLoPGeTtNAPqjlR = false;

	// Token: 0x0400013C RID: 316
	private bool EuXbrMpTNnExlhLQxfnJEBdGeKvnc;

	// Token: 0x0400013D RID: 317
	private KWEXrERiOogxltOxFGeHbiEcpZUXA LjSkaxDYaTtoDTdhokifxDlgNFTH;

	// Token: 0x0400013E RID: 318
	private IndexedDictionary<int, PlatformInputManager> jJmcrSYmyNBKvEAxTdZAzijvcvzh;

	// Token: 0x0400013F RID: 319
	private EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA WzlycopLnhFetSPazBAvnjUYOJRp;

	// Token: 0x04000140 RID: 320
	private Action<int, ControllerDataUpdater> PtVReJqmBbAMbkqrNxYqnvFihZWv;

	// Token: 0x04000141 RID: 321
	private WindowsStandalonePrimaryInputSource jNfPAFzFfGDhyfDHhHWTmfpBQWJbA;

	// Token: 0x04000142 RID: 322
	private PlatformInputManager TnWAvlkrAgGUuQqXdFQMVnshCFLhA;

	// Token: 0x04000143 RID: 323
	private bool lgXfwWSzcmzDVLqBnPCNeKvEaVkg;

	// Token: 0x04000144 RID: 324
	private Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager> pBeCewEVUcTivUHdopqSJuQwqiQL;

	// Token: 0x04000145 RID: 325
	private Func<int> iitJmsqlXdRMkBDOcCJLKQwOlrMab;

	// Token: 0x04000146 RID: 326
	private Func<PidVid, bool> CRNcVhgipTaMdJCJVtwWQsaresvBA;

	// Token: 0x04000147 RID: 327
	[CustomObfuscation(rename = false)]
	private int counter;

	// Token: 0x02000023 RID: 35
	private class LUNBQxDzoyqJbfuCWgIzUltNCErDA
	{
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600018A RID: 394 RVA: 0x000033B6 File Offset: 0x000015B6
		public int TmIUqclFlLwOLqcPatYAFkorckeC
		{
			get
			{
				return this.dKpgyuEEazklWzHLgJqTJdTcjRZlA.Count;
			}
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000033C3 File Offset: 0x000015C3
		public LUNBQxDzoyqJbfuCWgIzUltNCErDA()
		{
			this.dKpgyuEEazklWzHLgJqTJdTcjRZlA = new List<EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.NPWbMWNtjENupLbEBUYkolarvelm>();
			this.HbPzMWQjNaSFbfCgyDzuJnwZANas = new List<EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.NPWbMWNtjENupLbEBUYkolarvelm>();
		}

		// Token: 0x0600018C RID: 396 RVA: 0x000174E8 File Offset: 0x000156E8
		public void SPekqkBRzYLDikkStVOLQlMVfFEp(BridgedController A_1)
		{
			if (A_1 == null || A_1.sourceJoystick == null)
			{
				return;
			}
			IInputManagerJoystickPublic sourceJoystick = A_1.sourceJoystick;
			int num = this.JjiPoMMoHdJlaTXIWDNnGddsKSiT(sourceJoystick.rewiredId, EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr.Connected);
			EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.NPWbMWNtjENupLbEBUYkolarvelm npwbMWNtjENupLbEBUYkolarvelm;
			if (num >= 0)
			{
				npwbMWNtjENupLbEBUYkolarvelm = this.dKpgyuEEazklWzHLgJqTJdTcjRZlA[num];
				npwbMWNtjENupLbEBUYkolarvelm.LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(sourceJoystick.inputManagerId);
				A_1.sourceJoystick = new EEPiLkdYZxWiqAyXYxpXevPzXUif.GfaIhxEwCuLvfuzVtadLTmTFjvdLA(sourceJoystick, npwbMWNtjENupLbEBUYkolarvelm.TngTwyzAiPPOoUwRkkRZXOyHbQSi);
				return;
			}
			num = this.JjiPoMMoHdJlaTXIWDNnGddsKSiT(sourceJoystick.rewiredId, EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr.Disconnected);
			if (num >= 0)
			{
				npwbMWNtjENupLbEBUYkolarvelm = this.HbPzMWQjNaSFbfCgyDzuJnwZANas[num];
				this.HbPzMWQjNaSFbfCgyDzuJnwZANas.RemoveAt(num);
				int num2 = this.IZxdSqHhuhrMFEGJlnHVUvDaxsNoA(npwbMWNtjENupLbEBUYkolarvelm.TngTwyzAiPPOoUwRkkRZXOyHbQSi);
				npwbMWNtjENupLbEBUYkolarvelm.TngTwyzAiPPOoUwRkkRZXOyHbQSi = num2;
			}
			else
			{
				npwbMWNtjENupLbEBUYkolarvelm = new EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.NPWbMWNtjENupLbEBUYkolarvelm(this.IZxdSqHhuhrMFEGJlnHVUvDaxsNoA(), sourceJoystick.inputManagerId, sourceJoystick.rewiredId, A_1.inputManagerSource);
			}
			A_1.sourceJoystick = new EEPiLkdYZxWiqAyXYxpXevPzXUif.GfaIhxEwCuLvfuzVtadLTmTFjvdLA(sourceJoystick, npwbMWNtjENupLbEBUYkolarvelm.TngTwyzAiPPOoUwRkkRZXOyHbQSi);
			this.dKpgyuEEazklWzHLgJqTJdTcjRZlA.Add(npwbMWNtjENupLbEBUYkolarvelm);
			this.dKpgyuEEazklWzHLgJqTJdTcjRZlA.Sort(new Comparison<EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.NPWbMWNtjENupLbEBUYkolarvelm>(EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.NPWbMWNtjENupLbEBUYkolarvelm.vJqYUsehaLNBHEJfiavfZTmmfJJC));
		}

		// Token: 0x0600018D RID: 397 RVA: 0x000175DC File Offset: 0x000157DC
		public void hRfFXRpxPxcQpwoAbKMjRrDUWsPo(ControllerDisconnectedEventArgs A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			int num = this.JjiPoMMoHdJlaTXIWDNnGddsKSiT(A_1.rewiredId, EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr.Connected);
			if (num < 0)
			{
				Logger.LogError("Device was not in connected list! Cannot remove!");
				return;
			}
			EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.NPWbMWNtjENupLbEBUYkolarvelm npwbMWNtjENupLbEBUYkolarvelm = this.dKpgyuEEazklWzHLgJqTJdTcjRZlA[num];
			this.dKpgyuEEazklWzHLgJqTJdTcjRZlA.RemoveAt(num);
			this.HbPzMWQjNaSFbfCgyDzuJnwZANas.Add(npwbMWNtjENupLbEBUYkolarvelm);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00017630 File Offset: 0x00015830
		public void JLIHgoGsfZBJCPIRzbKpBZHvzvUqA(int A_1, int A_2)
		{
			int num = this.JjiPoMMoHdJlaTXIWDNnGddsKSiT(A_1, EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr.Connected);
			if (num >= 0)
			{
				this.dKpgyuEEazklWzHLgJqTJdTcjRZlA[num].LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(A_2);
				return;
			}
			num = this.JjiPoMMoHdJlaTXIWDNnGddsKSiT(A_1, EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr.Disconnected);
			if (num >= 0)
			{
				this.HbPzMWQjNaSFbfCgyDzuJnwZANas[num].LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(A_2);
				return;
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x000033E1 File Offset: 0x000015E1
		public bool XKnrPQKtiXdQfPVUskkaQSSbLMZC(int A_1, EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr A_2)
		{
			return this.JjiPoMMoHdJlaTXIWDNnGddsKSiT(A_1, A_2) >= 0;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00017680 File Offset: 0x00015880
		public int JjiPoMMoHdJlaTXIWDNnGddsKSiT(int A_1, EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr A_2)
		{
			if (A_2 == EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr.Connected)
			{
				int count = this.dKpgyuEEazklWzHLgJqTJdTcjRZlA.Count;
				for (int i = 0; i < count; i++)
				{
					if (this.dKpgyuEEazklWzHLgJqTJdTcjRZlA[i].sQtGzJxeUNAXKcZoBWiEJRfNAPedA == A_1)
					{
						return i;
					}
				}
			}
			else if (A_2 == EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr.Disconnected)
			{
				int count2 = this.HbPzMWQjNaSFbfCgyDzuJnwZANas.Count;
				for (int j = 0; j < count2; j++)
				{
					if (this.HbPzMWQjNaSFbfCgyDzuJnwZANas[j].sQtGzJxeUNAXKcZoBWiEJRfNAPedA == A_1)
					{
						return j;
					}
				}
			}
			return -1;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x000176F4 File Offset: 0x000158F4
		public int JjiPoMMoHdJlaTXIWDNnGddsKSiT(int A_1, InputSource A_2, EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr A_3)
		{
			if (A_3 == EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr.Connected)
			{
				int count = this.dKpgyuEEazklWzHLgJqTJdTcjRZlA.Count;
				for (int i = 0; i < count; i++)
				{
					if (this.dKpgyuEEazklWzHLgJqTJdTcjRZlA[i].TngTwyzAiPPOoUwRkkRZXOyHbQSi == A_1 && this.dKpgyuEEazklWzHLgJqTJdTcjRZlA[i].BDyIeLcoPpmBpQmzWFOjCujhbkgVA == A_2)
					{
						return i;
					}
				}
			}
			else if (A_3 == EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr.Disconnected)
			{
				int count2 = this.HbPzMWQjNaSFbfCgyDzuJnwZANas.Count;
				for (int j = 0; j < count2; j++)
				{
					if (this.HbPzMWQjNaSFbfCgyDzuJnwZANas[j].TngTwyzAiPPOoUwRkkRZXOyHbQSi == A_1 && this.HbPzMWQjNaSFbfCgyDzuJnwZANas[j].BDyIeLcoPpmBpQmzWFOjCujhbkgVA == A_2)
					{
						return j;
					}
				}
			}
			return -1;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00017790 File Offset: 0x00015990
		public EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.xmlXmqsdOUNwkKwmhPjqEeOroqpK TuHyrvzQLjujwBmtSEKpiIYYZuyE(int A_1, EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr A_2)
		{
			if (A_2 == EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr.Connected)
			{
				if (A_1 < 0 || A_1 >= this.dKpgyuEEazklWzHLgJqTJdTcjRZlA.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				return this.dKpgyuEEazklWzHLgJqTJdTcjRZlA[A_1].TuHyrvzQLjujwBmtSEKpiIYYZuyE();
			}
			else
			{
				if (A_1 < 0 || A_1 >= this.HbPzMWQjNaSFbfCgyDzuJnwZANas.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				return this.HbPzMWQjNaSFbfCgyDzuJnwZANas[A_1].TuHyrvzQLjujwBmtSEKpiIYYZuyE();
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x000177F4 File Offset: 0x000159F4
		public int ierHhaknRfmFkYWNvWpgklaFIBntA(int A_1, InputSource A_2, EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr A_3)
		{
			int num = this.JjiPoMMoHdJlaTXIWDNnGddsKSiT(A_1, A_2, A_3);
			if (num < 0)
			{
				return -1;
			}
			if (A_3 == EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr.Connected)
			{
				return this.dKpgyuEEazklWzHLgJqTJdTcjRZlA[num].zWzdWlABuQbpgjTzgiWbVvkcmjUPb;
			}
			if (A_3 == EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.YFYrjsLYCcUGjqCvGhhYKmFEEdBr.Disconnected)
			{
				return this.HbPzMWQjNaSFbfCgyDzuJnwZANas[num].zWzdWlABuQbpgjTzgiWbVvkcmjUPb;
			}
			return -1;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00017840 File Offset: 0x00015A40
		private int IZxdSqHhuhrMFEGJlnHVUvDaxsNoA(int A_1)
		{
			int count = this.dKpgyuEEazklWzHLgJqTJdTcjRZlA.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.dKpgyuEEazklWzHLgJqTJdTcjRZlA[i].TngTwyzAiPPOoUwRkkRZXOyHbQSi == A_1)
				{
					return this.IZxdSqHhuhrMFEGJlnHVUvDaxsNoA();
				}
			}
			return A_1;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00017884 File Offset: 0x00015A84
		private int IZxdSqHhuhrMFEGJlnHVUvDaxsNoA()
		{
			int count = this.dKpgyuEEazklWzHLgJqTJdTcjRZlA.Count;
			int num = 0;
			for (;;)
			{
				bool flag = false;
				for (int i = 0; i < count; i++)
				{
					if (this.dKpgyuEEazklWzHLgJqTJdTcjRZlA[i].TngTwyzAiPPOoUwRkkRZXOyHbQSi == num)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					break;
				}
				num++;
			}
			return num;
		}

		// Token: 0x04000148 RID: 328
		private List<EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.NPWbMWNtjENupLbEBUYkolarvelm> HbPzMWQjNaSFbfCgyDzuJnwZANas;

		// Token: 0x04000149 RID: 329
		private List<EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.NPWbMWNtjENupLbEBUYkolarvelm> dKpgyuEEazklWzHLgJqTJdTcjRZlA;

		// Token: 0x02000024 RID: 36
		private class NPWbMWNtjENupLbEBUYkolarvelm
		{
			// Token: 0x06000196 RID: 406 RVA: 0x000033F1 File Offset: 0x000015F1
			public NPWbMWNtjENupLbEBUYkolarvelm(int A_1, int A_2, int A_3, InputSource A_4)
			{
				this.TngTwyzAiPPOoUwRkkRZXOyHbQSi = A_1;
				this.zWzdWlABuQbpgjTzgiWbVvkcmjUPb = A_2;
				this.sQtGzJxeUNAXKcZoBWiEJRfNAPedA = A_3;
				this.BDyIeLcoPpmBpQmzWFOjCujhbkgVA = A_4;
			}

			// Token: 0x06000197 RID: 407 RVA: 0x00003416 File Offset: 0x00001616
			public void LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(int A_1)
			{
				this.zWzdWlABuQbpgjTzgiWbVvkcmjUPb = A_1;
			}

			// Token: 0x06000198 RID: 408 RVA: 0x0000341F File Offset: 0x0000161F
			public EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.xmlXmqsdOUNwkKwmhPjqEeOroqpK TuHyrvzQLjujwBmtSEKpiIYYZuyE()
			{
				return new EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.xmlXmqsdOUNwkKwmhPjqEeOroqpK(this.TngTwyzAiPPOoUwRkkRZXOyHbQSi, this.zWzdWlABuQbpgjTzgiWbVvkcmjUPb, this.BDyIeLcoPpmBpQmzWFOjCujhbkgVA);
			}

			// Token: 0x06000199 RID: 409 RVA: 0x00003438 File Offset: 0x00001638
			public static int vJqYUsehaLNBHEJfiavfZTmmfJJC(EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.NPWbMWNtjENupLbEBUYkolarvelm A_0, EEPiLkdYZxWiqAyXYxpXevPzXUif.LUNBQxDzoyqJbfuCWgIzUltNCErDA.NPWbMWNtjENupLbEBUYkolarvelm A_1)
			{
				if (A_0.TngTwyzAiPPOoUwRkkRZXOyHbQSi < A_1.TngTwyzAiPPOoUwRkkRZXOyHbQSi)
				{
					return -1;
				}
				if (A_0.TngTwyzAiPPOoUwRkkRZXOyHbQSi > A_1.TngTwyzAiPPOoUwRkkRZXOyHbQSi)
				{
					return 1;
				}
				return 0;
			}

			// Token: 0x0400014A RID: 330
			public int TngTwyzAiPPOoUwRkkRZXOyHbQSi;

			// Token: 0x0400014B RID: 331
			public int zWzdWlABuQbpgjTzgiWbVvkcmjUPb;

			// Token: 0x0400014C RID: 332
			public int sQtGzJxeUNAXKcZoBWiEJRfNAPedA;

			// Token: 0x0400014D RID: 333
			public InputSource BDyIeLcoPpmBpQmzWFOjCujhbkgVA;
		}

		// Token: 0x02000025 RID: 37
		public struct xmlXmqsdOUNwkKwmhPjqEeOroqpK
		{
			// Token: 0x0600019A RID: 410 RVA: 0x0000345B File Offset: 0x0000165B
			public xmlXmqsdOUNwkKwmhPjqEeOroqpK(int A_1, int A_2, InputSource A_3)
			{
				this.TngTwyzAiPPOoUwRkkRZXOyHbQSi = A_1;
				this.zWzdWlABuQbpgjTzgiWbVvkcmjUPb = A_2;
				this.BDyIeLcoPpmBpQmzWFOjCujhbkgVA = A_3;
			}

			// Token: 0x0400014E RID: 334
			public int TngTwyzAiPPOoUwRkkRZXOyHbQSi;

			// Token: 0x0400014F RID: 335
			public int zWzdWlABuQbpgjTzgiWbVvkcmjUPb;

			// Token: 0x04000150 RID: 336
			public InputSource BDyIeLcoPpmBpQmzWFOjCujhbkgVA;
		}

		// Token: 0x02000026 RID: 38
		public enum YFYrjsLYCcUGjqCvGhhYKmFEEdBr
		{
			// Token: 0x04000152 RID: 338
			Connected,
			// Token: 0x04000153 RID: 339
			Disconnected
		}
	}

	// Token: 0x02000027 RID: 39
	private class GfaIhxEwCuLvfuzVtadLTmTFjvdLA : IInputManagerJoystickPublic
	{
		// Token: 0x0600019B RID: 411 RVA: 0x00003472 File Offset: 0x00001672
		public GfaIhxEwCuLvfuzVtadLTmTFjvdLA(IInputManagerJoystickPublic A_1, int A_2)
		{
			this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA = A_1;
			this.zsGlzvskHRqDcdstOkKrTXNUNTkU = A_2;
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00003488 File Offset: 0x00001688
		public int rewiredId
		{
			get
			{
				return this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.rewiredId;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00003495 File Offset: 0x00001695
		public int inputManagerId
		{
			get
			{
				return this.zsGlzvskHRqDcdstOkKrTXNUNTkU;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600019E RID: 414 RVA: 0x0000349D File Offset: 0x0000169D
		public string name
		{
			get
			{
				return this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.name;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600019F RID: 415 RVA: 0x000034AA File Offset: 0x000016AA
		public long? systemId
		{
			get
			{
				return this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.systemId;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x000034B7 File Offset: 0x000016B7
		public int unityId
		{
			get
			{
				return this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.unityId;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x000034C4 File Offset: 0x000016C4
		public Guid instanceGuid
		{
			get
			{
				return this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.instanceGuid;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x000034D1 File Offset: 0x000016D1
		public Guid persistentGuid
		{
			get
			{
				return this.instanceGuid;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x000034D9 File Offset: 0x000016D9
		public Controller.Extension extension
		{
			get
			{
				return this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.extension;
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x000034E6 File Offset: 0x000016E6
		public void SetVibration(float amount, int motorIndex)
		{
			this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.SetVibration(amount, motorIndex);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x000034F5 File Offset: 0x000016F5
		public void StopVibration()
		{
			this.jzOOmXPtIeNEQBbpIhhgBcAdWihCA.StopVibration();
		}

		// Token: 0x04000154 RID: 340
		private IInputManagerJoystickPublic jzOOmXPtIeNEQBbpIhhgBcAdWihCA;

		// Token: 0x04000155 RID: 341
		private int zsGlzvskHRqDcdstOkKrTXNUNTkU;
	}

	// Token: 0x02000028 RID: 40
	[CompilerGenerated]
	[Serializable]
	private sealed class fKIhdRyuHrDpfQprIbffakxOYuPgA
	{
		// Token: 0x060001A8 RID: 424 RVA: 0x00002AC4 File Offset: 0x00000CC4
		internal bool jRDDlDDvadHOUFDTPCSwrGnFpoaYA(PidVid A_1)
		{
			return false;
		}

		// Token: 0x04000156 RID: 342
		public static readonly EEPiLkdYZxWiqAyXYxpXevPzXUif.fKIhdRyuHrDpfQprIbffakxOYuPgA <>9 = new EEPiLkdYZxWiqAyXYxpXevPzXUif.fKIhdRyuHrDpfQprIbffakxOYuPgA();

		// Token: 0x04000157 RID: 343
		public static Func<PidVid, bool> <>9__17_0;
	}

	// Token: 0x02000029 RID: 41
	[CompilerGenerated]
	private sealed class ACIihdZgtoIiZnNyfrPmwhyQKmKf
	{
		// Token: 0x060001AA RID: 426 RVA: 0x000178D0 File Offset: 0x00015AD0
		internal int gBmgGKPgJWaaRDvxHnFzENaEbtwKA()
		{
			int dxRTRZNvuZlJcUlBDEitMnpyOGjb = this.DxRTRZNvuZlJcUlBDEitMnpyOGjb;
			this.DxRTRZNvuZlJcUlBDEitMnpyOGjb = dxRTRZNvuZlJcUlBDEitMnpyOGjb + 1;
			return dxRTRZNvuZlJcUlBDEitMnpyOGjb;
		}

		// Token: 0x04000158 RID: 344
		public int DxRTRZNvuZlJcUlBDEitMnpyOGjb;
	}
}
