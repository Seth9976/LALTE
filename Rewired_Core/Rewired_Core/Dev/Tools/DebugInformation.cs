using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Rewired.Platforms;
using Rewired.Utils;
using UnityEngine;

namespace Rewired.Dev.Tools
{
	// Token: 0x020004FA RID: 1274
	public class DebugInformation : MonoBehaviour
	{
		// Token: 0x060033E4 RID: 13284 RVA: 0x00036A62 File Offset: 0x00034C62
		[CustomObfuscation(rename = false)]
		private void OnEnable()
		{
			DebugInformation.GQXoVoJbibYkPJBGOGJRdCpKtITH = this;
			if (this.nWsGwkksGCvUjERyTUOSNtTKRaBb.Count == 0)
			{
				this.nWsGwkksGCvUjERyTUOSNtTKRaBb.Add("Rewired_DebugInformation", true);
			}
		}

		// Token: 0x060033E5 RID: 13285 RVA: 0x00036A88 File Offset: 0x00034C88
		[CustomObfuscation(rename = false)]
		private void OnDisable()
		{
			if (DebugInformation.GQXoVoJbibYkPJBGOGJRdCpKtITH == this)
			{
				DebugInformation.GQXoVoJbibYkPJBGOGJRdCpKtITH = null;
			}
		}

		// Token: 0x060033E6 RID: 13286 RVA: 0x000BE910 File Offset: 0x000BCB10
		[CustomObfuscation(rename = false)]
		private void OnGUI()
		{
			DebugInformation.YaTKyETELDEGMmNkLEJlEXigOax.akCdxODQZQHVogjyEVKQpmqpuRObc = 0;
			GUILayout.BeginArea(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height));
			DebugInformation.DftvYDdghcqoAAAyxhHZCahyhAZf = GUILayout.BeginScrollView(DebugInformation.DftvYDdghcqoAAAyxhHZCahyhAZf, new GUILayoutOption[]
			{
				GUILayout.ExpandWidth(true),
				GUILayout.ExpandHeight(true)
			});
			DebugInformation.DrawDebugInformation(true, this.nWsGwkksGCvUjERyTUOSNtTKRaBb);
			GUILayout.EndScrollView();
			GUILayout.EndArea();
		}

		// Token: 0x060033E7 RID: 13287 RVA: 0x000BE980 File Offset: 0x000BCB80
		public static void DrawDebugInformation(bool enabled, IDictionary<string, bool> foldouts)
		{
			bool enabled2 = GUI.enabled;
			if (!ReInput.isReady || !enabled)
			{
				GUI.enabled = false;
			}
			DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.VrnbEYJgXqFrAKzEVmmgepIIpLDf();
			GUILayout.FlexibleSpace();
			DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.AfIlEXinqmTGjQkUnDkjkAfhNxAZ();
			Rect lastRect = GUILayoutUtility.GetLastRect();
			float num = lastRect.width / 3f;
			DebugInformation.bjUCroyuBSsIQmceLCityNPgovNU.xVGvHwQonUjxgdHAHkdXTYSsFuke = lastRect.width - num;
			DebugInformation.bjUCroyuBSsIQmceLCityNPgovNU.aoRiYLVidPLMETkRJQBSIUypaRYv = num;
			DebugInformation.GRdBRoECwpUvhBCwbJozFylpxHLdA(enabled, foldouts);
			GUI.enabled = enabled2;
			DebugInformation.bjUCroyuBSsIQmceLCityNPgovNU.xVGvHwQonUjxgdHAHkdXTYSsFuke = 0f;
			DebugInformation.bjUCroyuBSsIQmceLCityNPgovNU.aoRiYLVidPLMETkRJQBSIUypaRYv = 0f;
		}

		// Token: 0x060033E8 RID: 13288 RVA: 0x000BE9FC File Offset: 0x000BCBFC
		private static void GRdBRoECwpUvhBCwbJozFylpxHLdA(bool A_0, IDictionary<string, bool> A_1)
		{
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Rewired Debug Information", "Rewired_DebugInformation", A_1))
			{
				if (!ReInput.isReady || !A_0)
				{
					GUILayout.Label("There is no active Rewired Input Manager in the scene.", new GUILayoutOption[0]);
				}
				else if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					DebugInformation.dSuwwbqDRuDziMtRTgRxWUekuzhR(A_1, "Rewired_DebugInformation");
					bool flag = ReInput.configuration.disableNativeInput;
					if (!flag && (ReInput.currentPlatform == Platform.Windows || ReInput.currentPlatform == Platform.OSX) && ReInput.primaryInputManager.inputSourceType == InputSource.Fallback)
					{
						flag = true;
					}
					if (flag)
					{
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.prcwrjvOmwBeWXkTNxkZjJIiDJxGA("Native input is disabled. Many special features are unavailable without native input.", DebugInformation.NFSoaMnaOSasUAvPjFEFJdwNZrsH.Warning);
					}
					DebugInformation.ybjEqJKDhQIWrvvxeXapQDHgpPUY(A_1, "Rewired_DebugInformation");
					string text = "Rewired_DebugInformation_controllers";
					using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq2 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Controllers", text, A_1))
					{
						if (agrhlqtlvJpOyaZMfLGzJQtxTpmq2.TSVIsEGhLzoqDURdjbVoGKbETMVS)
						{
							DebugInformation.ADptDNzyXJgxjkwMbVDGKnRjFlFr(ReInput.controllers.Joysticks, A_1, text);
							DebugInformation.CBmEFMHbDwmXtVHjddsPriXLLJog(ReInput.controllers.CustomControllers, A_1, text);
							DebugInformation.LZhndKVGMhHrhjhcAgEhcQhbLxVnB(A_1, "Rewired_DebugInformation");
							DebugInformation.bfvAxmGAJAsyWoPRebezHorIxfXfB(A_1, "Rewired_DebugInformation");
						}
					}
				}
			}
		}

		// Token: 0x060033E9 RID: 13289 RVA: 0x000BEB1C File Offset: 0x000BCD1C
		private static void dSuwwbqDRuDziMtRTgRxWUekuzhR(IDictionary<string, bool> A_0, string A_1)
		{
			string text = A_1 + "_info";
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Info", text, A_0))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Rewired Version", ReInput.programVersion);
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Platform", ReInput.currentPlatform.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Primary Input Source", ReInput.primaryInputManager.inputSourceType.ToString());
					if (ReInput.currentPlatform == Platform.Windows)
					{
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Use Windows Gaming Input", ReInput.configuration.useWindowsGamingInput.ToString());
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Use XInput", ReInput.configuration.useXInput.ToString());
					}
					else if (ReInput.currentPlatform == Platform.WindowsUWP)
					{
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Support HID Devices", ReInput.configuration.windowsUWPSupportHIDDevices.ToString());
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Support Gamepads", ReInput.configuration.windowsUWPSupportGamepads.ToString());
					}
					else if (ReInput.currentPlatform == Platform.OSX)
					{
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Use Game Controller Framework", ReInput.configuration.useAppleGameControllerFramework.ToString());
					}
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Enhanced Device Support", ReInput.configuration.enhancedDeviceSupport.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Native Keyboard Support", ReInput.configuration.nativeKeyboardSupport.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Native Mouse Support", ReInput.configuration.nativeMouseSupport.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Ignore Input When App Not in Focus", ReInput.configuration.ignoreInputWhenAppNotInFocus.ToString());
				}
			}
		}

		// Token: 0x060033EA RID: 13290 RVA: 0x000BECE8 File Offset: 0x000BCEE8
		private static void ybjEqJKDhQIWrvvxeXapQDHgpPUY(IDictionary<string, bool> A_0, string A_1)
		{
			string text = A_1 + "_players";
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Players (" + ReInput.players.allPlayerCount.ToString() + ")", text, A_0))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					int playerCount = ReInput.players.playerCount;
					for (int i = 0; i < playerCount; i++)
					{
						DebugInformation.seuxpkooLrLgKiFGLEdhHysAOOBhA(ReInput.players.GetPlayer(i), i, A_0, text);
					}
					DebugInformation.seuxpkooLrLgKiFGLEdhHysAOOBhA(ReInput.players.SystemPlayer, -1, A_0, text);
				}
			}
		}

		// Token: 0x060033EB RID: 13291 RVA: 0x000BED90 File Offset: 0x000BCF90
		private static void ADptDNzyXJgxjkwMbVDGKnRjFlFr(IList<Joystick> A_0, IDictionary<string, bool> A_1, string A_2)
		{
			int num = ((A_0 != null) ? A_0.Count : 0);
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Joysticks (" + num.ToString() + ")", A_2 + "_joysticks", A_1))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					for (int i = 0; i < num; i++)
					{
						Joystick joystick = A_0[i];
						string text = A_2 + "_joystick" + joystick.id.ToString();
						using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq2 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(i.ToString() + ": " + ((joystick.name == "Unknown Controller") ? joystick.hardwareName : joystick.name), text, A_1))
						{
							if (agrhlqtlvJpOyaZMfLGzJQtxTpmq2.TSVIsEGhLzoqDURdjbVoGKbETMVS)
							{
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Id (unique id)", joystick.id.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Name", joystick.name);
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Hardware Name", joystick.hardwareName);
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Is Recognized", (joystick.hardwareTypeGuid != Guid.Empty).ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Enabled", joystick.enabled.ToString());
								string text2 = string.Empty;
								for (int j = 0; j < ReInput.players.allPlayerCount; j++)
								{
									Player player = ReInput.players.AllPlayers[j];
									if (ReInput.controllers.IsJoystickAssignedToPlayer(joystick.id, player.id))
									{
										if (text2 != string.Empty)
										{
											text2 += ", ";
										}
										text2 += ((player.id == 9999999) ? "System" : player.id.ToString());
									}
								}
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Assigned to Players", (!string.IsNullOrEmpty(text2)) ? text2 : "None");
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("System Id", joystick.systemId.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Unity Id", ReInput.usingUnityInput ? joystick.unityId.ToString() : "--");
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Hardware Type Guid", joystick.hardwareTypeGuid.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Hardware Identifier", joystick.hardwareIdentifier);
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Device Instance Guid", joystick.deviceInstanceGuid.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Tag", joystick.tag);
								DebugInformation.KadaXRSwlMukFxiLOZeIEIkNaQgs(joystick.Axes, A_1, text);
								DebugInformation.ItRuiVCcRKPygMLtszBQdwdnciod(joystick.Buttons, ControllerType.Joystick, A_1, text);
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Axis2D Count", joystick.axis2DCount.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Hat Count", joystick.hatCount.ToString());
								DebugInformation.kqHiVSiLsviweiPRSdMJHnXmtpMN(joystick, A_1, text);
								CalibrationMap calibrationMap = joystick.calibrationMap;
								using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq3 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Calibration Map", text + "_calibrationMap", A_1))
								{
									if (agrhlqtlvJpOyaZMfLGzJQtxTpmq3.TSVIsEGhLzoqDURdjbVoGKbETMVS)
									{
										int axisCount = calibrationMap.axisCount;
										for (int k = 0; k < axisCount; k++)
										{
											AxisCalibration axisCalibration = calibrationMap.Axes[k];
											using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq4 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(k.ToString() + ": Axis Calibration (" + (axisCalibration.enabled ? "Enabled" : "Disabled") + ")", text + "_AxisCalibration" + k.ToString(), A_1))
											{
												if (agrhlqtlvJpOyaZMfLGzJQtxTpmq4.TSVIsEGhLzoqDURdjbVoGKbETMVS)
												{
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Enabled", axisCalibration.enabled.ToString());
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Apply Range Calibration", axisCalibration.applyRangeCalibration.ToString());
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Calibrated Max", axisCalibration.calibratedMax.ToString());
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Calibrated Min", axisCalibration.calibratedMin.ToString());
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Calibrated Zero", axisCalibration.calibratedZero.ToString());
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Dead Zone", axisCalibration.deadZone.ToString());
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Invert", axisCalibration.invert.ToString());
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Sensitivity Type", axisCalibration.sensitivityType.ToString());
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Sensitivity", axisCalibration.sensitivity.ToString());
													if (axisCalibration.sensitivityCurve != null)
													{
														bool enabled = GUI.enabled;
														GUI.enabled = false;
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.BeBesoCIllusqqFdlAkXDbRpbYwXA("Sensitivity Curve", axisCalibration.sensitivityCurve);
														GUI.enabled = enabled;
													}
													else
													{
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Sensitivity Curve", "--");
													}
												}
											}
										}
									}
								}
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Supports Vibration", joystick.supportsVibration.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Vibration Motor Count", joystick.vibrationMotorCount.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Has Extension", (joystick.extension != null).ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Extension Type", (joystick.extension != null) ? joystick.extension.GetType().Name : "--");
								DebugInformation.DVmDycRrEDIIOeuNJxUiuYOZBTXbb(joystick, A_1, text);
							}
						}
					}
				}
			}
		}

		// Token: 0x060033EC RID: 13292 RVA: 0x000BF37C File Offset: 0x000BD57C
		private static void LZhndKVGMhHrhjhcAgEhcQhbLxVnB(IDictionary<string, bool> A_0, string A_1)
		{
			string text = A_1 + "_mouse";
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Mouse", text, A_0))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					Mouse mouse = ReInput.controllers.Mouse;
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Enabled", mouse.enabled.ToString());
					string text2 = string.Empty;
					for (int i = 0; i < ReInput.players.allPlayerCount; i++)
					{
						Player player = ReInput.players.AllPlayers[i];
						if (player.controllers.hasMouse)
						{
							if (text2 != string.Empty)
							{
								text2 += ", ";
							}
							text2 += ((player.id == 9999999) ? "System" : player.id.ToString());
						}
					}
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Assigned to Players", (!string.IsNullOrEmpty(text2)) ? text2 : "None");
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Screen Position", mouse.screenPosition.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Screen Position Prev", mouse.screenPositionPrev.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Screen Position Delta", mouse.screenPositionDelta.ToString());
					DebugInformation.KadaXRSwlMukFxiLOZeIEIkNaQgs(mouse.Axes, A_0, text);
					DebugInformation.ItRuiVCcRKPygMLtszBQdwdnciod(mouse.Buttons, ControllerType.Mouse, A_0, text);
					DebugInformation.kqHiVSiLsviweiPRSdMJHnXmtpMN(mouse, A_0, text);
					DebugInformation.DVmDycRrEDIIOeuNJxUiuYOZBTXbb(mouse, A_0, text);
				}
			}
		}

		// Token: 0x060033ED RID: 13293 RVA: 0x000BF524 File Offset: 0x000BD724
		private static void bfvAxmGAJAsyWoPRebezHorIxfXfB(IDictionary<string, bool> A_0, string A_1)
		{
			string text = A_1 + "_keyboard";
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Keyboard", text, A_0))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					Keyboard keyboard = ReInput.controllers.Keyboard;
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Enabled", keyboard.enabled.ToString());
					string text2 = string.Empty;
					for (int i = 0; i < ReInput.players.allPlayerCount; i++)
					{
						Player player = ReInput.players.AllPlayers[i];
						if (player.controllers.hasKeyboard)
						{
							if (text2 != string.Empty)
							{
								text2 += ", ";
							}
							text2 += ((player.id == 9999999) ? "System" : player.id.ToString());
						}
					}
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Assigned to Players", (!string.IsNullOrEmpty(text2)) ? text2 : "None");
					DebugInformation.ItRuiVCcRKPygMLtszBQdwdnciod(keyboard.Buttons, ControllerType.Keyboard, A_0, text);
					DebugInformation.kqHiVSiLsviweiPRSdMJHnXmtpMN(keyboard, A_0, text);
					DebugInformation.DVmDycRrEDIIOeuNJxUiuYOZBTXbb(keyboard, A_0, text);
				}
			}
		}

		// Token: 0x060033EE RID: 13294 RVA: 0x000BF654 File Offset: 0x000BD854
		private static void CBmEFMHbDwmXtVHjddsPriXLLJog(IList<CustomController> A_0, IDictionary<string, bool> A_1, string A_2)
		{
			int num = ((A_0 != null) ? A_0.Count : 0);
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Custom Controllers (" + num.ToString() + ")", A_2 + "_customControllers", A_1))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					for (int i = 0; i < num; i++)
					{
						CustomController customController = A_0[i];
						string text = A_2 + "_customController" + customController.id.ToString();
						using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq2 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(i.ToString() + ": " + customController.name, text, A_1))
						{
							if (agrhlqtlvJpOyaZMfLGzJQtxTpmq2.TSVIsEGhLzoqDURdjbVoGKbETMVS)
							{
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Id", customController.id.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Name", customController.name);
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Hardware Name", customController.hardwareName);
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Tag", customController.tag);
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Hardware Identifier", customController.hardwareIdentifier);
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Enabled", customController.enabled.ToString());
								string text2 = string.Empty;
								for (int j = 0; j < ReInput.players.allPlayerCount; j++)
								{
									Player player = ReInput.players.AllPlayers[j];
									if (ReInput.controllers.IsCustomControllerAssignedToPlayer(customController.id, player.id))
									{
										if (text2 != string.Empty)
										{
											text2 += ", ";
										}
										text2 += ((player.id == 9999999) ? "System" : player.id.ToString());
									}
								}
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Assigned to Players", (!string.IsNullOrEmpty(text2)) ? text2 : "None");
								DebugInformation.KadaXRSwlMukFxiLOZeIEIkNaQgs(customController.Axes, A_1, text);
								DebugInformation.ItRuiVCcRKPygMLtszBQdwdnciod(customController.Buttons, ControllerType.Custom, A_1, text);
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Axis2D Count", customController.axis2DCount.ToString());
								using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq3 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Element Identifiers", text + "_elementIdentifiers", A_1))
								{
									if (agrhlqtlvJpOyaZMfLGzJQtxTpmq3.TSVIsEGhLzoqDURdjbVoGKbETMVS)
									{
										int num2 = ((customController.AxisElementIdentifiers != null) ? customController.AxisElementIdentifiers.Count : 0);
										using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq4 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Axis Element Identifiers (" + num2.ToString() + ")", text + "_axisEIs", A_1))
										{
											if (agrhlqtlvJpOyaZMfLGzJQtxTpmq4.TSVIsEGhLzoqDURdjbVoGKbETMVS)
											{
												for (int k = 0; k < num2; k++)
												{
													ControllerElementIdentifier controllerElementIdentifier = customController.AxisElementIdentifiers[k];
													using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq5 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(string.Concat(new string[]
													{
														k.ToString(),
														": ",
														controllerElementIdentifier.name,
														" (id: ",
														controllerElementIdentifier.id.ToString(),
														")"
													}), string.Concat(new string[]
													{
														text,
														"_AxisEI",
														k.ToString(),
														"_",
														controllerElementIdentifier.name
													}), A_1))
													{
														if (agrhlqtlvJpOyaZMfLGzJQtxTpmq5.TSVIsEGhLzoqDURdjbVoGKbETMVS)
														{
															DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Id", controllerElementIdentifier.id.ToString());
															DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Name", controllerElementIdentifier.name);
														}
													}
												}
											}
										}
										num2 = ((customController.ButtonElementIdentifiers != null) ? customController.ButtonElementIdentifiers.Count : 0);
										using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq6 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Button Element Identifiers (" + num2.ToString() + ")", text + "_buttonEIs", A_1))
										{
											if (agrhlqtlvJpOyaZMfLGzJQtxTpmq6.TSVIsEGhLzoqDURdjbVoGKbETMVS)
											{
												for (int l = 0; l < num2; l++)
												{
													ControllerElementIdentifier controllerElementIdentifier2 = customController.ButtonElementIdentifiers[l];
													using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq7 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(string.Concat(new string[]
													{
														l.ToString(),
														": ",
														controllerElementIdentifier2.name,
														" (id: ",
														controllerElementIdentifier2.id.ToString(),
														")"
													}), string.Concat(new string[]
													{
														text,
														"_ButtonEI",
														l.ToString(),
														"_",
														controllerElementIdentifier2.name
													}), A_1))
													{
														if (agrhlqtlvJpOyaZMfLGzJQtxTpmq7.TSVIsEGhLzoqDURdjbVoGKbETMVS)
														{
															DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Id", controllerElementIdentifier2.id.ToString());
															DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Name", controllerElementIdentifier2.name);
														}
													}
												}
											}
										}
									}
								}
								CalibrationMap calibrationMap = customController.calibrationMap;
								using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq8 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Calibration Map", text + "_calibrationMap", A_1))
								{
									if (agrhlqtlvJpOyaZMfLGzJQtxTpmq8.TSVIsEGhLzoqDURdjbVoGKbETMVS)
									{
										int num2 = calibrationMap.axisCount;
										for (int m = 0; m < num2; m++)
										{
											AxisCalibration axisCalibration = calibrationMap.Axes[m];
											using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq9 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(m.ToString() + ": Axis Calibration (" + (axisCalibration.enabled ? "Enabled" : "Disabled") + ")", text + "_AxisCalibration" + m.ToString(), A_1))
											{
												if (agrhlqtlvJpOyaZMfLGzJQtxTpmq9.TSVIsEGhLzoqDURdjbVoGKbETMVS)
												{
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Enabled", axisCalibration.enabled.ToString());
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Apply Range Calibration", axisCalibration.applyRangeCalibration.ToString());
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Calibrated Max", axisCalibration.calibratedMax.ToString());
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Calibrated Min", axisCalibration.calibratedMin.ToString());
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Calibrated Zero", axisCalibration.calibratedZero.ToString());
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Dead Zone", axisCalibration.deadZone.ToString());
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Invert", axisCalibration.invert.ToString());
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Sensitivity Type", axisCalibration.sensitivityType.ToString());
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Sensitivity", axisCalibration.sensitivity.ToString());
													if (axisCalibration.sensitivityCurve != null)
													{
														bool enabled = GUI.enabled;
														GUI.enabled = false;
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.BeBesoCIllusqqFdlAkXDbRpbYwXA("Sensitivity Curve", axisCalibration.sensitivityCurve);
														GUI.enabled = enabled;
													}
													else
													{
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Sensitivity Curve", "--");
													}
												}
											}
										}
									}
								}
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Has Extension", (customController.extension != null).ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Extension Type", (customController.extension != null) ? customController.extension.GetType().Name : "--");
								DebugInformation.DVmDycRrEDIIOeuNJxUiuYOZBTXbb(customController, A_1, text);
							}
						}
					}
				}
			}
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x000BFE70 File Offset: 0x000BE070
		private static void seuxpkooLrLgKiFGLEdhHysAOOBhA(Player A_0, int A_1, IDictionary<string, bool> A_2, string A_3)
		{
			string text = A_3 + "_player" + A_0.id.ToString();
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq((A_0.id == 9999999) ? "System Player" : (A_1.ToString() + ": " + A_0.name), text, A_2))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Player Id", A_0.id.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Name", A_0.name);
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Descriptive Name", A_0.descriptiveName);
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Is Playing", A_0.isPlaying.ToString());
					using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq2 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Controllers", text + "_controllers", A_2))
					{
						if (agrhlqtlvJpOyaZMfLGzJQtxTpmq2.TSVIsEGhLzoqDURdjbVoGKbETMVS)
						{
							Player.ControllerHelper controllers = A_0.controllers;
							DebugInformation.ADptDNzyXJgxjkwMbVDGKnRjFlFr(controllers.Joysticks, A_2, text);
							DebugInformation.CBmEFMHbDwmXtVHjddsPriXLLJog(controllers.CustomControllers, A_2, text);
							DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Has Mouse", controllers.hasMouse.ToString());
							DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Has Keyboard", controllers.hasKeyboard.ToString());
							DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Exclude From Controller Auto Assignment", controllers.excludeFromControllerAutoAssignment.ToString());
							DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Last Active Controller", (controllers.GetLastActiveController() != null) ? controllers.GetLastActiveController().name.ToString() : "NULL");
						}
					}
					string text2 = text + "_controllerMaps";
					using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq3 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Controller Maps", text2, A_2))
					{
						if (agrhlqtlvJpOyaZMfLGzJQtxTpmq3.TSVIsEGhLzoqDURdjbVoGKbETMVS)
						{
							DebugInformation.uthCmfSNiUhiyouCIEfJKFuElaZPA<KeyboardMap>(ControllerType.Keyboard, A_0.controllers.maps.GetMaps<KeyboardMap>(0), "Keyboard Maps", A_2, text2 + "_keyboard");
							DebugInformation.uthCmfSNiUhiyouCIEfJKFuElaZPA<MouseMap>(ControllerType.Mouse, A_0.controllers.maps.GetMaps<MouseMap>(0), "Mouse Maps", A_2, text2 + "_mouse");
							string text3 = text2 + "_joystickMaps";
							using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq4 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Joystick Maps (" + A_0.controllers.joystickCount.ToString() + ")", text3, A_2))
							{
								if (agrhlqtlvJpOyaZMfLGzJQtxTpmq4.TSVIsEGhLzoqDURdjbVoGKbETMVS)
								{
									for (int i = 0; i < A_0.controllers.joystickCount; i++)
									{
										Joystick joystick = A_0.controllers.Joysticks[i];
										IList<JoystickMap> maps = A_0.controllers.maps.GetMaps<JoystickMap>(joystick.id);
										text3 = text3 + "_joystickId" + joystick.id.ToString();
										DebugInformation.uthCmfSNiUhiyouCIEfJKFuElaZPA<JoystickMap>(ControllerType.Joystick, maps, (joystick.name != "Unknown Controller") ? joystick.name : joystick.hardwareName, A_2, text3);
									}
								}
							}
							text3 = text2 + "_customControllerMaps";
							using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq5 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Custom Controller Maps (" + A_0.controllers.customControllerCount.ToString() + ")", text3, A_2))
							{
								if (agrhlqtlvJpOyaZMfLGzJQtxTpmq5.TSVIsEGhLzoqDURdjbVoGKbETMVS)
								{
									for (int j = 0; j < A_0.controllers.customControllerCount; j++)
									{
										CustomController customController = A_0.controllers.CustomControllers[j];
										IList<CustomControllerMap> maps2 = A_0.controllers.maps.GetMaps<CustomControllerMap>(customController.id);
										text3 = text3 + "_customControllerId" + customController.id.ToString();
										DebugInformation.uthCmfSNiUhiyouCIEfJKFuElaZPA<CustomControllerMap>(ControllerType.Custom, maps2, customController.name, A_2, text3);
									}
								}
							}
						}
					}
					text2 = text + "_controllerMapLayoutManager";
					using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq6 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Layout Manager", text2, A_2))
					{
						if (agrhlqtlvJpOyaZMfLGzJQtxTpmq6.TSVIsEGhLzoqDURdjbVoGKbETMVS)
						{
							DebugInformation.BGYklAxuyAmqCJuhWdKtkWHFNcyW(A_0.controllers.maps.layoutManager, A_2, text2);
						}
					}
					text2 = text + "_controllerMapEnabler";
					using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq7 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Map Enabler", text2, A_2))
					{
						if (agrhlqtlvJpOyaZMfLGzJQtxTpmq7.TSVIsEGhLzoqDURdjbVoGKbETMVS)
						{
							DebugInformation.KpBsbzPvACMCEsyKRMXwGFjovQrs(A_0.controllers.maps.mapEnabler, A_2, text2);
						}
					}
					text2 = text + "_inputBehaviors";
					DebugInformation.twqFyASligePUiFqLoKOGpSrKcaQA(A_0.controllers.maps.InputBehaviors, A_2, text2);
					text2 = text + "_actions";
					List<InputAction> list = new List<InputAction>(ReInput.mapping.Actions);
					list.Sort(new Comparison<InputAction>(DebugInformation.LfdiNMaoENpNpMPOWFZUKbrJQbYiA.<>9.mewXpESRgSUBEKlgsdxlAlTyARggA));
					IList<InputCategory> actionCategories = ReInput.mapping.ActionCategories;
					using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq8 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Actions (" + list.Count.ToString() + ")", text2, A_2))
					{
						if (agrhlqtlvJpOyaZMfLGzJQtxTpmq8.TSVIsEGhLzoqDURdjbVoGKbETMVS)
						{
							for (int k = 0; k < actionCategories.Count; k++)
							{
								DebugInformation.MrYoAKuXWTFFfAEWHzSlyNxhjfoB mrYoAKuXWTFFfAEWHzSlyNxhjfoB = new DebugInformation.MrYoAKuXWTFFfAEWHzSlyNxhjfoB();
								mrYoAKuXWTFFfAEWHzSlyNxhjfoB.SiEvGtZEBvAQUIjXVGTQeYZBzuLEB = actionCategories[k];
								string text4 = text2 + "_actionCat" + mrYoAKuXWTFFfAEWHzSlyNxhjfoB.SiEvGtZEBvAQUIjXVGTQeYZBzuLEB.id.ToString();
								int num = ListTools.Count<InputAction>(list, new Predicate<InputAction>(mrYoAKuXWTFFfAEWHzSlyNxhjfoB.iBRQQYnlhCwdXhkOoFwpPtwmXVmR));
								using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq9 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(string.Concat(new string[]
								{
									"id ",
									mrYoAKuXWTFFfAEWHzSlyNxhjfoB.SiEvGtZEBvAQUIjXVGTQeYZBzuLEB.id.ToString(),
									": ",
									mrYoAKuXWTFFfAEWHzSlyNxhjfoB.SiEvGtZEBvAQUIjXVGTQeYZBzuLEB.name,
									" (",
									num.ToString(),
									")"
								}), text4, A_2))
								{
									if (agrhlqtlvJpOyaZMfLGzJQtxTpmq9.TSVIsEGhLzoqDURdjbVoGKbETMVS)
									{
										for (int l = 0; l < list.Count; l++)
										{
											InputAction inputAction = list[l];
											if (inputAction.categoryId == mrYoAKuXWTFFfAEWHzSlyNxhjfoB.SiEvGtZEBvAQUIjXVGTQeYZBzuLEB.id)
											{
												string text5 = text4 + "_actionId" + inputAction.id.ToString();
												using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq10 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(string.Concat(new string[]
												{
													"id ",
													inputAction.id.ToString(),
													": ",
													inputAction.name,
													": ",
													A_0.GetAxis(inputAction.id).ToString("f3")
												}), text5, A_2))
												{
													if (agrhlqtlvJpOyaZMfLGzJQtxTpmq10.TSVIsEGhLzoqDURdjbVoGKbETMVS)
													{
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Axis Value", A_0.GetAxis(inputAction.id).ToString());
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Axis Raw Value", A_0.GetAxisRaw(inputAction.id).ToString());
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Button Value", A_0.GetButton(inputAction.id).ToString());
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Button Double Press Value", A_0.GetButtonDoublePressHold(inputAction.id).ToString());
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Button Short Press Value", A_0.GetButtonShortPress(inputAction.id).ToString());
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Button Long Press Value", A_0.GetButtonLongPress(inputAction.id).ToString());
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Button Repeating Value", A_0.GetButtonRepeating(inputAction.id).ToString());
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Negative Button Value", A_0.GetNegativeButton(inputAction.id).ToString());
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Negative Button Double Press Value", A_0.GetNegativeButtonDoublePressHold(inputAction.id).ToString());
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Negative Button Short Press Value", A_0.GetNegativeButtonShortPress(inputAction.id).ToString());
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Negative Button Long Press Value", A_0.GetNegativeButtonLongPress(inputAction.id).ToString());
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Negative Button Repeating Value", A_0.GetNegativeButtonRepeating(inputAction.id).ToString());
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Axis Time Active", A_0.GetAxisTimeActive(inputAction.id).ToString());
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Axis Time Inactive", A_0.GetAxisTimeInactive(inputAction.id).ToString());
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Axis Raw Time Active", A_0.GetAxisRawTimeActive(inputAction.id).ToString());
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Axis Raw Time Inactive", A_0.GetAxisRawTimeInactive(inputAction.id).ToString());
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Button Time Pressed", A_0.GetButtonTimePressed(inputAction.id).ToString());
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Button Time Unpressed", A_0.GetButtonTimeUnpressed(inputAction.id).ToString());
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Negative Button Time Pressed", A_0.GetNegativeButtonTimePressed(inputAction.id).ToString());
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Negative Button Time Unpressed", A_0.GetNegativeButtonTimeUnpressed(inputAction.id).ToString());
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060033F0 RID: 13296 RVA: 0x000C08B4 File Offset: 0x000BEAB4
		private static void twqFyASligePUiFqLoKOGpSrKcaQA(IList<InputBehavior> A_0, IDictionary<string, bool> A_1, string A_2)
		{
			int num = ((A_0 != null) ? A_0.Count : 0);
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Input Behaviors (" + num.ToString() + ")", A_2 + "_inputBehaviors", A_1))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					for (int i = 0; i < num; i++)
					{
						DebugInformation.vEnABMMGWZBjVtvZKLbXrwrGYqhd(A_0[i], i, A_1, A_2);
					}
				}
			}
		}

		// Token: 0x060033F1 RID: 13297 RVA: 0x000C0938 File Offset: 0x000BEB38
		private static void vEnABMMGWZBjVtvZKLbXrwrGYqhd(InputBehavior A_0, int A_1, IDictionary<string, bool> A_2, string A_3)
		{
			string text = A_3 + "_inputBehavior" + A_0.id.ToString();
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(A_1.ToString() + ": " + A_0.name, text, A_2))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Id", A_0.id.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Name", A_0.name);
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Digital Axis Gravity", A_0.digitalAxisGravity.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Digital Axis Instant Reverse", A_0.digitalAxisInstantReverse.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Digital Axis Sensitivity", A_0.digitalAxisSensitivity.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Digital Axis Snap", A_0.digitalAxisSnap.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Joystick Axis Sensitivity", A_0.joystickAxisSensitivity.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Custom Controller Axis Sensitivity", A_0.customControllerAxisSensitivity.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Mouse XY Axis Mode", A_0.mouseXYAxisMode.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Mouse XY Axis Sensitivity", A_0.mouseXYAxisSensitivity.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Mouse XY Axis Delta Calc", A_0.mouseXYAxisDeltaCalc.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Mouse Other Axis Mode", A_0.mouseOtherAxisMode.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Mouse Other Axis Sensitivity", A_0.mouseOtherAxisSensitivity.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Button Dead Zone", A_0.buttonDeadZone.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Button Double Press Speed", A_0.buttonDoublePressSpeed.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Button Short Press Time", A_0.buttonShortPressTime.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Button Short Press Expires In", A_0.buttonShortPressExpiresIn.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Button Long Press Time", A_0.buttonLongPressTime.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Button Long Press Expires In", A_0.buttonLongPressExpiresIn.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Button Down Buffer", A_0.buttonDownBuffer.ToString());
				}
			}
		}

		// Token: 0x060033F2 RID: 13298 RVA: 0x000C0BA4 File Offset: 0x000BEDA4
		private static void kqHiVSiLsviweiPRSdMJHnXmtpMN(Controller A_0, IDictionary<string, bool> A_1, string A_2)
		{
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Element Identifiers", A_2 + "_elementIdentifiers", A_1))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					if (A_0 is ControllerWithAxes)
					{
						ControllerWithAxes controllerWithAxes = A_0 as ControllerWithAxes;
						int num = ((controllerWithAxes.AxisElementIdentifiers != null) ? controllerWithAxes.AxisElementIdentifiers.Count : 0);
						using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq2 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Axis Element Identifiers (" + num.ToString() + ")", A_2 + "_axisEIs", A_1))
						{
							if (agrhlqtlvJpOyaZMfLGzJQtxTpmq2.TSVIsEGhLzoqDURdjbVoGKbETMVS)
							{
								for (int i = 0; i < num; i++)
								{
									ControllerElementIdentifier controllerElementIdentifier = controllerWithAxes.AxisElementIdentifiers[i];
									using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq3 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(string.Concat(new string[]
									{
										i.ToString(),
										": ",
										controllerElementIdentifier.name,
										" (id: ",
										controllerElementIdentifier.id.ToString(),
										")"
									}), string.Concat(new string[]
									{
										A_2,
										"_AxisEI",
										i.ToString(),
										"_",
										controllerElementIdentifier.name
									}), A_1))
									{
										if (agrhlqtlvJpOyaZMfLGzJQtxTpmq3.TSVIsEGhLzoqDURdjbVoGKbETMVS)
										{
											DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Id", controllerElementIdentifier.id.ToString());
											DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Name", controllerElementIdentifier.name);
										}
									}
								}
							}
						}
					}
					if (A_0 != null)
					{
						int num = ((A_0.ButtonElementIdentifiers != null) ? A_0.ButtonElementIdentifiers.Count : 0);
						using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq4 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Button Element Identifiers (" + num.ToString() + ")", A_2 + "_buttonEIs", A_1))
						{
							if (agrhlqtlvJpOyaZMfLGzJQtxTpmq4.TSVIsEGhLzoqDURdjbVoGKbETMVS)
							{
								for (int j = 0; j < num; j++)
								{
									ControllerElementIdentifier controllerElementIdentifier2 = A_0.ButtonElementIdentifiers[j];
									using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq5 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(string.Concat(new string[]
									{
										j.ToString(),
										": ",
										controllerElementIdentifier2.name,
										" (id: ",
										controllerElementIdentifier2.id.ToString(),
										")"
									}), string.Concat(new string[]
									{
										A_2,
										"_ButtonEI",
										j.ToString(),
										"_",
										controllerElementIdentifier2.name
									}), A_1))
									{
										if (agrhlqtlvJpOyaZMfLGzJQtxTpmq5.TSVIsEGhLzoqDURdjbVoGKbETMVS)
										{
											DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Id", controllerElementIdentifier2.id.ToString());
											DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Name", controllerElementIdentifier2.name);
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060033F3 RID: 13299 RVA: 0x000C0F08 File Offset: 0x000BF108
		private static void ItRuiVCcRKPygMLtszBQdwdnciod(IList<Controller.Button> A_0, ControllerType A_1, IDictionary<string, bool> A_2, string A_3)
		{
			string text = ((A_1 == ControllerType.Keyboard) ? "Key" : "Button");
			int num = ((A_0 != null) ? A_0.Count : 0);
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(text + "s (" + num.ToString() + ")", A_3 + "_Buttons", A_2))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					for (int i = 0; i < num; i++)
					{
						Controller.Button button = A_0[i];
						using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq2 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(string.Concat(new string[]
						{
							i.ToString(),
							": ",
							(A_1 == ControllerType.Keyboard) ? (Keyboard.GetKeyboardKeyCodeByButtonIndex(i).ToString() + " (" + Keyboard.GetKeyName((KeyCode)Keyboard.GetKeyboardKeyCodeByButtonIndex(i)) + ")") : button.elementIdentifier.name,
							": ",
							button.value ? "Pressed" : "",
							" (",
							button.pressure.ToString("f3"),
							")"
						}), A_3 + "_" + button.name, A_2))
						{
							if (agrhlqtlvJpOyaZMfLGzJQtxTpmq2.TSVIsEGhLzoqDURdjbVoGKbETMVS)
							{
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Is Member Element", button.isMemberElement.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Is Pressure Sensitive", button.isPressureSensitive.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value", button.value.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value Prev", button.valuePrev.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Pressure", button.pressure.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Pressure Prev", button.pressurePrev.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Just Pressed", button.justPressed.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Just Released", button.justReleased.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Just Double Pressed", button.justDoublePressed.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Double Pressed And Held", button.doublePressedAndHeld.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Time Pressed", button.timePressed.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Time Unpressed", button.timeUnpressed.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Last Time Pressed", button.lastTimePressed.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Last Time Unpressed", button.lastTimeUnpressed.ToString());
							}
						}
					}
				}
			}
		}

		// Token: 0x060033F4 RID: 13300 RVA: 0x000C11F8 File Offset: 0x000BF3F8
		private static void KadaXRSwlMukFxiLOZeIEIkNaQgs(IList<Controller.Axis> A_0, IDictionary<string, bool> A_1, string A_2)
		{
			int num = ((A_0 != null) ? A_0.Count : 0);
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Axes (" + num.ToString() + ")", A_2 + "_Axes", A_1))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					for (int i = 0; i < num; i++)
					{
						Controller.Axis axis = A_0[i];
						using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq2 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(string.Concat(new string[]
						{
							i.ToString(),
							": ",
							axis.elementIdentifier.name,
							": ",
							axis.value.ToString("f3"),
							" (",
							axis.valueRaw.ToString("f3"),
							")"
						}), A_2 + "_" + axis.name, A_1))
						{
							if (agrhlqtlvJpOyaZMfLGzJQtxTpmq2.TSVIsEGhLzoqDURdjbVoGKbETMVS)
							{
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Is Member Element", axis.isMemberElement.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value", axis.value.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value Raw", axis.valueRaw.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value Prev", axis.valuePrev.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value Raw Prev", axis.valueRawPrev.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value Delta", axis.valueDelta.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value Delta Raw", axis.valueDeltaRaw.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Time Active", axis.timeActive.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Time Active Raw", axis.timeActiveRaw.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Time Inactive", axis.timeInactive.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Time Inactive Raw", axis.timeInactiveRaw.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Last Time Active", axis.lastTimeActive.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Last Time Active Raw", axis.lastTimeActiveRaw.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Last Time Inactive", axis.lastTimeInactive.ToString());
								DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Last Time Inactive Raw", axis.lastTimeInactiveRaw.ToString());
							}
						}
					}
				}
			}
		}

		// Token: 0x060033F5 RID: 13301 RVA: 0x000C14C0 File Offset: 0x000BF6C0
		private static void uthCmfSNiUhiyouCIEfJKFuElaZPA<\u0001>(ControllerType A_0, IList<\u0001> A_1, string A_2, IDictionary<string, bool> A_3, string A_4) where \u0001 : ControllerMap
		{
			string text = A_4 + "_controllerMaps";
			int num = ((A_1 != null) ? A_1.Count : 0);
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(A_2 + " (" + num.ToString() + ")", text, A_3))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					for (int i = 0; i < num; i++)
					{
						string text2 = (A_1[i].enabled ? "Enabled" : "Disabled");
						InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(A_1[i].categoryId);
						InputLayout layout = ReInput.mapping.GetLayout(A_0, A_1[i].layoutId);
						string text3 = ((mapCategory != null) ? mapCategory.name : "n/a");
						string text4 = ((layout != null) ? layout.name : "n/a");
						using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq2 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(string.Concat(new string[]
						{
							i.ToString(),
							": ",
							text3,
							", ",
							text4,
							": ",
							text2
						}), A_4 + "_index" + i.ToString(), A_3))
						{
							if (agrhlqtlvJpOyaZMfLGzJQtxTpmq2.TSVIsEGhLzoqDURdjbVoGKbETMVS)
							{
								if (A_1[i] is ControllerMapWithAxes)
								{
									DebugInformation.hFRgEhAeJPFnljrWNADiKXkNGDuQA(A_1[i] as ControllerMapWithAxes, A_3, text + i.ToString());
								}
								else
								{
									DebugInformation.hFRgEhAeJPFnljrWNADiKXkNGDuQA(A_1[i], A_3, text + i.ToString());
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060033F6 RID: 13302 RVA: 0x000C16B4 File Offset: 0x000BF8B4
		private static void hFRgEhAeJPFnljrWNADiKXkNGDuQA(ControllerMap A_0, IDictionary<string, bool> A_1, string A_2)
		{
			DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Id (unique id)", A_0.id.ToString());
			DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Source Map Id", A_0.sourceMapId.ToString());
			DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Enabled", A_0.enabled.ToString());
			DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Controller Type", A_0.controllerType.ToString());
			if (A_0.controllerType == ControllerType.Joystick || A_0.controllerType == ControllerType.Custom)
			{
				DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Controller Id", A_0.controllerId.ToString());
			}
			string text = A_0.categoryId.ToString();
			if (A_0.categoryId >= 0)
			{
				try
				{
					InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(A_0.categoryId);
					if (mapCategory != null)
					{
						text = text + " (" + mapCategory.name + ")";
					}
				}
				catch
				{
				}
			}
			DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Category Id", text);
			string text2 = A_0.layoutId.ToString();
			if (A_0.layoutId >= 0)
			{
				try
				{
					InputLayout layout = ReInput.mapping.GetLayout(A_0.controllerType, A_0.layoutId);
					if (layout != null)
					{
						text2 = text2 + " (" + layout.name + ")";
					}
				}
				catch
				{
				}
			}
			DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Layout Id", text2);
			int buttonMapCount = A_0.buttonMapCount;
			string text3 = A_2 + "_buttonMaps";
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Button Maps (" + buttonMapCount.ToString() + ")", text3, A_1))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					for (int i = 0; i < buttonMapCount; i++)
					{
						DebugInformation.kErPsDCmiKPqKvOPUCisdOXYRGKP(A_0.controllerType, A_0.ButtonMaps[i], i, A_1, text3 + i.ToString());
					}
				}
			}
		}

		// Token: 0x060033F7 RID: 13303 RVA: 0x000C18B4 File Offset: 0x000BFAB4
		private static void hFRgEhAeJPFnljrWNADiKXkNGDuQA(ControllerMapWithAxes A_0, IDictionary<string, bool> A_1, string A_2)
		{
			DebugInformation.hFRgEhAeJPFnljrWNADiKXkNGDuQA(A_0, A_1, A_2);
			string text = A_2 + "_axisMaps";
			int axisMapCount = A_0.axisMapCount;
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Axis Maps (" + axisMapCount.ToString() + ")", text, A_1))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					for (int i = 0; i < axisMapCount; i++)
					{
						DebugInformation.kErPsDCmiKPqKvOPUCisdOXYRGKP(A_0.controllerType, A_0.AxisMaps[i], i, A_1, text + i.ToString());
					}
				}
			}
		}

		// Token: 0x060033F8 RID: 13304 RVA: 0x000C1954 File Offset: 0x000BFB54
		private static void kErPsDCmiKPqKvOPUCisdOXYRGKP(ControllerType A_0, ActionElementMap A_1, int A_2, IDictionary<string, bool> A_3, string A_4)
		{
			string text = "Action Element Map";
			InputAction action = ReInput.mapping.GetAction(A_1.actionId);
			string text2 = ((action != null) ? action.name : string.Empty);
			string text3 = DebugInformation.kOFdXaiXPADsRYlcLlDnAHDOukJEA(A_1);
			if (!string.IsNullOrEmpty(text3))
			{
				text = A_1.elementIdentifierName + " (" + text3 + ")";
			}
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(A_2.ToString() + ": " + text, A_4 + "_" + A_2.ToString(), A_3))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Id (unique id)", A_1.id.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Enabled", A_1.enabled.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Element Type", A_1.elementType.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Action Id", A_1.actionId.ToString() + " " + ((action != null) ? ("(" + text2 + ")") : ""));
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Element Identifier Id", A_1.elementIdentifierId.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Element Identifier Name", A_1.elementIdentifierName);
					if (A_1.elementType == ControllerElementType.Axis)
					{
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Element Index", A_1.elementIndex.ToString());
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Axis Range", A_1.axisRange.ToString());
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Axis Type", A_1.axisType.ToString());
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Invert", A_1.invert.ToString());
					}
					else if (A_1.elementType == ControllerElementType.Button)
					{
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Element Index", A_1.elementIndex.ToString());
						if (A_0 == ControllerType.Keyboard)
						{
							DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Key Code", A_1.keyCode.ToString());
							DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Keyboard Key Code", A_1.keyboardKeyCode.ToString());
							DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Has Modifiers", A_1.hasModifiers.ToString());
							DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Modifier Key 1", A_1.modifierKey1.ToString());
							DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Modifier Key 2", A_1.modifierKey2.ToString());
							DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Modifier Key 3", A_1.modifierKey3.ToString());
						}
					}
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Axis Contribution", A_1.axisContribution.ToString());
				}
			}
		}

		// Token: 0x060033F9 RID: 13305 RVA: 0x000C1C4C File Offset: 0x000BFE4C
		private static string kOFdXaiXPADsRYlcLlDnAHDOukJEA(ActionElementMap A_0)
		{
			InputAction action = ReInput.mapping.GetAction(A_0.actionId);
			if (action == null)
			{
				return string.Empty;
			}
			string text = string.Empty;
			if (A_0.elementType == ControllerElementType.Button || (A_0.elementType == ControllerElementType.Axis && A_0.axisType == AxisType.Split))
			{
				if (A_0.axisContribution == Pole.Positive)
				{
					text = action.positiveDescriptiveName;
					if (string.IsNullOrEmpty(text))
					{
						text = ((!string.IsNullOrEmpty(action.descriptiveName)) ? (action.descriptiveName + " +") : (action.name + " +"));
					}
				}
				else
				{
					text = action.negativeDescriptiveName;
					if (string.IsNullOrEmpty(text))
					{
						text = ((!string.IsNullOrEmpty(action.descriptiveName)) ? (action.descriptiveName + " -") : (action.name + " -"));
					}
				}
			}
			else if (A_0.elementType == ControllerElementType.Axis && A_0.axisType == AxisType.Normal)
			{
				text = ((!string.IsNullOrEmpty(action.descriptiveName)) ? action.descriptiveName : action.name);
			}
			return text;
		}

		// Token: 0x060033FA RID: 13306 RVA: 0x000C1D54 File Offset: 0x000BFF54
		private static void BGYklAxuyAmqCJuhWdKtkWHFNcyW(ControllerMapLayoutManager A_0, IDictionary<string, bool> A_1, string A_2)
		{
			if (DebugInformation.yNuFzqNUfrlQixhQMfwsEYNpKDOO("Enabled", A_0.enabled))
			{
				A_0.enabled = !A_0.enabled;
			}
			DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Load from User Data Store", A_0.loadFromUserDataStore.ToString());
			string text = A_2 + "_ruleSets";
			int count = A_0.ruleSets.Count;
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Rule Sets (" + count.ToString() + ")", text, A_1))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					for (int i = 0; i < count; i++)
					{
						DebugInformation.ZTAxCnyXRXOfXrTTVrLKZiuQlMyC(A_0.ruleSets[i], i, A_1, text + i.ToString());
					}
				}
			}
		}

		// Token: 0x060033FB RID: 13307 RVA: 0x000C1E28 File Offset: 0x000C0028
		private static void ZTAxCnyXRXOfXrTTVrLKZiuQlMyC(ControllerMapLayoutManager.RuleSet A_0, int A_1, IDictionary<string, bool> A_2, string A_3)
		{
			int num = ((A_0 != null) ? A_0.Count : 0);
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(A_1.ToString() + ": " + ((!string.IsNullOrEmpty(A_0.tag)) ? (A_0.tag + ", ") : "") + (A_0.enabled ? "Enabled" : "Disabled"), A_3, A_2))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					if (DebugInformation.yNuFzqNUfrlQixhQMfwsEYNpKDOO("Enabled", A_0.enabled))
					{
						A_0.enabled = !A_0.enabled;
					}
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Tag", A_0.tag);
					string text = A_3 + "_rules";
					using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq2 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Rules (" + A_0.Count.ToString() + ")", text, A_2))
					{
						if (agrhlqtlvJpOyaZMfLGzJQtxTpmq2.TSVIsEGhLzoqDURdjbVoGKbETMVS)
						{
							for (int i = 0; i < num; i++)
							{
								ControllerMapLayoutManager.Rule rule = A_0[i];
								string text2 = text + i.ToString();
								using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq3 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(i.ToString() + ": " + ((!string.IsNullOrEmpty(rule.tag)) ? rule.tag : ""), text2, A_2))
								{
									if (agrhlqtlvJpOyaZMfLGzJQtxTpmq3.TSVIsEGhLzoqDURdjbVoGKbETMVS)
									{
										DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Tag", rule.tag);
										DebugInformation.TXpzAeSBtOKkocfPSGcyRSSxiCgb(rule.controllerSetSelector, A_2, text2);
										int[] categoryIds = rule.categoryIds;
										int num2 = ((categoryIds != null) ? categoryIds.Length : 0);
										using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq4 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Map Categories (" + num2.ToString() + ")", text2 + "_categoryIds", A_2))
										{
											if (agrhlqtlvJpOyaZMfLGzJQtxTpmq4.TSVIsEGhLzoqDURdjbVoGKbETMVS)
											{
												if (num2 == 0)
												{
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Category", "All Map Categories");
												}
												else
												{
													for (int j = 0; j < categoryIds.Length; j++)
													{
														InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(categoryIds[j]);
														string text3 = ((mapCategory != null) ? (mapCategory.name + " (" + mapCategory.id.ToString() + ")") : "[INVALID]");
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Category " + j.ToString(), text3);
													}
												}
											}
										}
										InputLayout layout = ReInput.mapping.GetLayout(rule.controllerSetSelector.controllerType, rule.layoutId);
										DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA(rule.controllerSetSelector.controllerType.ToString() + " Layout", (layout != null) ? (layout.name + " (" + layout.id.ToString() + ")") : "[INVALID]");
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060033FC RID: 13308 RVA: 0x000C2180 File Offset: 0x000C0380
		private static void KpBsbzPvACMCEsyKRMXwGFjovQrs(ControllerMapEnabler A_0, IDictionary<string, bool> A_1, string A_2)
		{
			if (DebugInformation.yNuFzqNUfrlQixhQMfwsEYNpKDOO("Enabled", A_0.enabled))
			{
				A_0.enabled = !A_0.enabled;
			}
			string text = A_2 + "_ruleSets";
			int count = A_0.ruleSets.Count;
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Rule Sets (" + count.ToString() + ")", text, A_1))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					for (int i = 0; i < count; i++)
					{
						DebugInformation.obnKSABcAjAXTwNMqgDCKSbhGDhg(A_0.ruleSets[i], i, A_1, text + i.ToString());
					}
				}
			}
		}

		// Token: 0x060033FD RID: 13309 RVA: 0x000C2234 File Offset: 0x000C0434
		private static void obnKSABcAjAXTwNMqgDCKSbhGDhg(ControllerMapEnabler.RuleSet A_0, int A_1, IDictionary<string, bool> A_2, string A_3)
		{
			int num = ((A_0 != null) ? A_0.Count : 0);
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(A_1.ToString() + ": " + ((!string.IsNullOrEmpty(A_0.tag)) ? (A_0.tag + ", ") : "") + (A_0.enabled ? "Enabled" : "Disabled"), A_3, A_2))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					if (DebugInformation.yNuFzqNUfrlQixhQMfwsEYNpKDOO("Enabled", A_0.enabled))
					{
						A_0.enabled = !A_0.enabled;
					}
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Tag", A_0.tag);
					string text = A_3 + "_rules";
					using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq2 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Rules (" + A_0.Count.ToString() + ")", text, A_2))
					{
						if (agrhlqtlvJpOyaZMfLGzJQtxTpmq2.TSVIsEGhLzoqDURdjbVoGKbETMVS)
						{
							for (int i = 0; i < num; i++)
							{
								ControllerMapEnabler.Rule rule = A_0[i];
								string text2 = text + i.ToString();
								using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq3 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(i.ToString() + ": " + ((!string.IsNullOrEmpty(rule.tag)) ? rule.tag : ""), text2, A_2))
								{
									if (agrhlqtlvJpOyaZMfLGzJQtxTpmq3.TSVIsEGhLzoqDURdjbVoGKbETMVS)
									{
										if (DebugInformation.yNuFzqNUfrlQixhQMfwsEYNpKDOO("Enable", rule.enable))
										{
											rule.enable = !rule.enable;
										}
										DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Tag", rule.tag);
										DebugInformation.TXpzAeSBtOKkocfPSGcyRSSxiCgb(rule.controllerSetSelector, A_2, text2);
										int[] categoryIds = rule.categoryIds;
										int num2 = ((categoryIds != null) ? categoryIds.Length : 0);
										using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq4 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Map Categories (" + num2.ToString() + ")", text2 + "_categoryIds", A_2))
										{
											if (agrhlqtlvJpOyaZMfLGzJQtxTpmq4.TSVIsEGhLzoqDURdjbVoGKbETMVS)
											{
												if (num2 == 0)
												{
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Category", "All Map Categories");
												}
												else
												{
													for (int j = 0; j < categoryIds.Length; j++)
													{
														InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(categoryIds[j]);
														string text3 = ((mapCategory != null) ? (mapCategory.name + " (" + mapCategory.id.ToString() + ")") : "[INVALID]");
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Category " + j.ToString(), text3);
													}
												}
											}
										}
										int[] layoutIds = rule.layoutIds;
										int num3 = ((layoutIds != null) ? layoutIds.Length : 0);
										using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq5 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Layouts (" + num3.ToString() + ")", text2 + "_layoutIds", A_2))
										{
											if (agrhlqtlvJpOyaZMfLGzJQtxTpmq5.TSVIsEGhLzoqDURdjbVoGKbETMVS)
											{
												if (num3 == 0)
												{
													DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Layout", (rule.controllerSetSelector.type == ControllerSetSelector.Type.All) ? "All Layouts" : ("All " + rule.controllerSetSelector.controllerType.ToString() + " Layouts"));
												}
												else
												{
													for (int k = 0; k < layoutIds.Length; k++)
													{
														InputLayout layout = ReInput.mapping.GetLayout(rule.controllerSetSelector.controllerType, layoutIds[k]);
														string text4 = ((layout != null) ? (layout.name + " (" + layout.id.ToString() + ")") : "[INVALID]");
														DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA(rule.controllerSetSelector.controllerType.ToString() + " Layout " + k.ToString(), text4);
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060033FE RID: 13310 RVA: 0x000C2698 File Offset: 0x000C0898
		private static void TXpzAeSBtOKkocfPSGcyRSSxiCgb(ControllerSetSelector A_0, IDictionary<string, bool> A_1, string A_2)
		{
			string text = A_2 + "_controllerSetSelector";
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Controller Set Selector", text, A_1))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Type", StringTools.AddSpacesToSentence(A_0.type.ToString(), false));
					if (A_0.type != ControllerSetSelector.Type.All)
					{
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Controller Type", A_0.controllerType.ToString());
					}
					if (A_0.type == ControllerSetSelector.Type.HardwareType)
					{
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Hardware Type Guid", A_0.hardwareTypeGuid.ToString());
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Hardware Identifier", A_0.hardwareIdentifier);
					}
					if (A_0.type == ControllerSetSelector.Type.ControllerTemplateType)
					{
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Controller Template Type Guid", A_0.controllerTemplateTypeGuid.ToString());
					}
					if (A_0.type == ControllerSetSelector.Type.PersistentControllerInstance)
					{
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Device Instance Guid", A_0.deviceInstanceGuid.ToString());
					}
					if (A_0.type == ControllerSetSelector.Type.SessionControllerInstance)
					{
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Controller Id", A_0.controllerId.ToString());
					}
				}
			}
		}

		// Token: 0x060033FF RID: 13311 RVA: 0x000C27E8 File Offset: 0x000C09E8
		private static void DVmDycRrEDIIOeuNJxUiuYOZBTXbb(Controller A_0, IDictionary<string, bool> A_1, string A_2)
		{
			A_2 += "_templates";
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Templates (" + A_0.templateCount.ToString() + ")", A_2, A_1))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					for (int i = 0; i < A_0.templateCount; i++)
					{
						DebugInformation.PIgDVFghEzUqmKnqmiCijojKjEADA(A_0.Templates[i], i, A_2, A_1);
					}
				}
			}
		}

		// Token: 0x06003400 RID: 13312 RVA: 0x000C2870 File Offset: 0x000C0A70
		private static void PIgDVFghEzUqmKnqmiCijojKjEADA(IControllerTemplate A_0, int A_1, string A_2, IDictionary<string, bool> A_3)
		{
			A_2 += ((A_1 >= 0) ? ("_" + A_1.ToString()) : "");
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(((A_1 >= 0) ? (A_1.ToString() + ": ") : "") + A_0.name, A_2, A_3))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Type GUID", A_0.typeGuid.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Class Type", A_0.GetType().ToString());
					A_2 += "_elements";
					using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq2 = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Elements (" + A_0.elementCount.ToString() + ")", A_2, A_3))
					{
						if (agrhlqtlvJpOyaZMfLGzJQtxTpmq2.TSVIsEGhLzoqDURdjbVoGKbETMVS)
						{
							for (int i = 0; i < A_0.elementCount; i++)
							{
								DebugInformation.WvgvgPoFhxMERJShSqrGwCcdjstz(A_0.elements[i], i, A_2, A_3);
							}
						}
					}
				}
			}
		}

		// Token: 0x06003401 RID: 13313 RVA: 0x000C29A8 File Offset: 0x000C0BA8
		private static void WvgvgPoFhxMERJShSqrGwCcdjstz(IControllerTemplateElement A_0, int A_1, string A_2, IDictionary<string, bool> A_3)
		{
			A_2 += ((A_1 >= 0) ? ("_" + A_1.ToString()) : "");
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(string.Concat(new string[]
			{
				(A_1 >= 0) ? ": " : "",
				A_0.descriptiveName,
				" (id: ",
				A_0.id.ToString(),
				")"
			}), A_2, A_3))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Id", A_0.id.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Name", A_0.descriptiveName.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Type", A_0.type.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Exists", A_0.exists.ToString());
					if (A_0.type == ControllerTemplateElementType.Button)
					{
						DebugInformation.FTNDnkPiVHbNBZNdlZrOkLuLKZlb(A_0 as IControllerTemplateButton, A_2, A_3);
					}
					else if (A_0.type == ControllerTemplateElementType.Axis)
					{
						DebugInformation.QgyHtigTifVWQRiebFsmhFebBzEJ(A_0 as IControllerTemplateAxis, A_2, A_3);
					}
					else if (A_0.type == ControllerTemplateElementType.DPad)
					{
						IControllerTemplateDPad controllerTemplateDPad = A_0 as IControllerTemplateDPad;
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value", controllerTemplateDPad.value.ToString());
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value Prev", controllerTemplateDPad.valuePrev.ToString());
						DebugInformation.fGjRploLBViDKFUpXdZBCmvKSinX(controllerTemplateDPad.up, "Up", A_2, A_3);
						DebugInformation.fGjRploLBViDKFUpXdZBCmvKSinX(controllerTemplateDPad.right, "Right", A_2, A_3);
						DebugInformation.fGjRploLBViDKFUpXdZBCmvKSinX(controllerTemplateDPad.down, "Down", A_2, A_3);
						DebugInformation.fGjRploLBViDKFUpXdZBCmvKSinX(controllerTemplateDPad.left, "Left", A_2, A_3);
					}
					else if (A_0.type == ControllerTemplateElementType.Hat)
					{
						IControllerTemplateHat controllerTemplateHat = A_0 as IControllerTemplateHat;
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value", controllerTemplateHat.value.ToString());
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value Prev", controllerTemplateHat.valuePrev.ToString());
						DebugInformation.fGjRploLBViDKFUpXdZBCmvKSinX(controllerTemplateHat.up, "up", A_2, A_3);
						DebugInformation.fGjRploLBViDKFUpXdZBCmvKSinX(controllerTemplateHat.upRight, "upRight", A_2, A_3);
						DebugInformation.fGjRploLBViDKFUpXdZBCmvKSinX(controllerTemplateHat.right, "right", A_2, A_3);
						DebugInformation.fGjRploLBViDKFUpXdZBCmvKSinX(controllerTemplateHat.downRight, "downRight", A_2, A_3);
						DebugInformation.fGjRploLBViDKFUpXdZBCmvKSinX(controllerTemplateHat.down, "down", A_2, A_3);
						DebugInformation.fGjRploLBViDKFUpXdZBCmvKSinX(controllerTemplateHat.downLeft, "downLeft", A_2, A_3);
						DebugInformation.fGjRploLBViDKFUpXdZBCmvKSinX(controllerTemplateHat.left, "left", A_2, A_3);
						DebugInformation.fGjRploLBViDKFUpXdZBCmvKSinX(controllerTemplateHat.upLeft, "upLeft", A_2, A_3);
					}
					else if (A_0.type == ControllerTemplateElementType.Stick)
					{
						IControllerTemplateStick controllerTemplateStick = A_0 as IControllerTemplateStick;
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value", controllerTemplateStick.value.ToString());
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value Prev", controllerTemplateStick.valuePrev.ToString());
						DebugInformation.ZxRmqFqtOzRksNzzVkBMnoJsnxPg(controllerTemplateStick.horizontal, "horizontal", A_2, A_3);
						DebugInformation.ZxRmqFqtOzRksNzzVkBMnoJsnxPg(controllerTemplateStick.vertical, "vertical", A_2, A_3);
						DebugInformation.ZxRmqFqtOzRksNzzVkBMnoJsnxPg(controllerTemplateStick.rotation, "rotation", A_2, A_3);
					}
					else if (A_0.type == ControllerTemplateElementType.Throttle)
					{
						IControllerTemplateThrottle controllerTemplateThrottle = A_0 as IControllerTemplateThrottle;
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value", controllerTemplateThrottle.value.ToString());
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value Prev", controllerTemplateThrottle.valuePrev.ToString());
						DebugInformation.ZxRmqFqtOzRksNzzVkBMnoJsnxPg(controllerTemplateThrottle.throttle, "throttle", A_2, A_3);
						DebugInformation.fGjRploLBViDKFUpXdZBCmvKSinX(controllerTemplateThrottle.minDetent, "zeroDetent", A_2, A_3);
					}
					else if (A_0.type == ControllerTemplateElementType.ThumbStick)
					{
						IControllerTemplateThumbStick controllerTemplateThumbStick = A_0 as IControllerTemplateThumbStick;
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value", controllerTemplateThumbStick.value.ToString());
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value Prev", controllerTemplateThumbStick.valuePrev.ToString());
						DebugInformation.ZxRmqFqtOzRksNzzVkBMnoJsnxPg(controllerTemplateThumbStick.horizontal, "horizontal", A_2, A_3);
						DebugInformation.ZxRmqFqtOzRksNzzVkBMnoJsnxPg(controllerTemplateThumbStick.vertical, "vertical", A_2, A_3);
						DebugInformation.fGjRploLBViDKFUpXdZBCmvKSinX(controllerTemplateThumbStick.press, "press", A_2, A_3);
					}
					else if (A_0.type == ControllerTemplateElementType.Yoke)
					{
						IControllerTemplateYoke controllerTemplateYoke = A_0 as IControllerTemplateYoke;
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value", controllerTemplateYoke.value.ToString());
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value Prev", controllerTemplateYoke.valuePrev.ToString());
						DebugInformation.ZxRmqFqtOzRksNzzVkBMnoJsnxPg(controllerTemplateYoke.rotation, "rotation", A_2, A_3);
						DebugInformation.ZxRmqFqtOzRksNzzVkBMnoJsnxPg(controllerTemplateYoke.pushPull, "pushPull", A_2, A_3);
					}
					else if (A_0.type == ControllerTemplateElementType.Stick6D)
					{
						IControllerTemplateStick6D controllerTemplateStick6D = A_0 as IControllerTemplateStick6D;
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Position", controllerTemplateStick6D.position.ToString());
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Position Prev", controllerTemplateStick6D.positionPrev.ToString());
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Rotation", controllerTemplateStick6D.rotation.ToString());
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Rotation Prev", controllerTemplateStick6D.rotationPrev.ToString());
						DebugInformation.ZxRmqFqtOzRksNzzVkBMnoJsnxPg(controllerTemplateStick6D.positionX, "PositionX", A_2, A_3);
						DebugInformation.ZxRmqFqtOzRksNzzVkBMnoJsnxPg(controllerTemplateStick6D.positionY, "PositionY", A_2, A_3);
						DebugInformation.ZxRmqFqtOzRksNzzVkBMnoJsnxPg(controllerTemplateStick6D.positionZ, "PositionZ", A_2, A_3);
						DebugInformation.ZxRmqFqtOzRksNzzVkBMnoJsnxPg(controllerTemplateStick6D.rotationX, "RotationX", A_2, A_3);
						DebugInformation.ZxRmqFqtOzRksNzzVkBMnoJsnxPg(controllerTemplateStick6D.rotationY, "RotationY", A_2, A_3);
						DebugInformation.ZxRmqFqtOzRksNzzVkBMnoJsnxPg(controllerTemplateStick6D.rotationZ, "RotationZ", A_2, A_3);
					}
					else
					{
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Unknown element type", A_0.type.ToString());
					}
				}
			}
		}

		// Token: 0x06003402 RID: 13314 RVA: 0x000C2FC4 File Offset: 0x000C11C4
		private static void ZxRmqFqtOzRksNzzVkBMnoJsnxPg(IControllerTemplateAxis A_0, string A_1, string A_2, IDictionary<string, bool> A_3)
		{
			A_2 = A_2 + "_" + A_1;
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(StringTools.VariableNameToDisplayName(A_1), A_2, A_3))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					DebugInformation.QgyHtigTifVWQRiebFsmhFebBzEJ(A_0, A_2, A_3);
				}
			}
		}

		// Token: 0x06003403 RID: 13315 RVA: 0x000C301C File Offset: 0x000C121C
		private static void fGjRploLBViDKFUpXdZBCmvKSinX(IControllerTemplateButton A_0, string A_1, string A_2, IDictionary<string, bool> A_3)
		{
			A_2 = A_2 + "_" + A_1;
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(StringTools.VariableNameToDisplayName(A_1), A_2, A_3))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					DebugInformation.FTNDnkPiVHbNBZNdlZrOkLuLKZlb(A_0, A_2, A_3);
				}
			}
		}

		// Token: 0x06003404 RID: 13316 RVA: 0x000C3074 File Offset: 0x000C1274
		private static void QgyHtigTifVWQRiebFsmhFebBzEJ(IControllerTemplateAxis A_0, string A_1, IDictionary<string, bool> A_2)
		{
			DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value", A_0.value.ToString());
			DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value Prev", A_0.valuePrev.ToString());
			DebugInformation.MuQEKvDzlgiKyFsSFJJoaPXXtZtCA(A_0.source, "target", A_1, A_2);
		}

		// Token: 0x06003405 RID: 13317 RVA: 0x000C30C4 File Offset: 0x000C12C4
		private static void FTNDnkPiVHbNBZNdlZrOkLuLKZlb(IControllerTemplateButton A_0, string A_1, IDictionary<string, bool> A_2)
		{
			DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value", A_0.value.ToString());
			DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Value Prev", A_0.valuePrev.ToString());
			DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Pressure", A_0.pressure.ToString());
			DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Pressure Prev", A_0.pressurePrev.ToString());
			DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Just Pressed", A_0.justPressed.ToString());
			DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Just Released", A_0.justReleased.ToString());
			DebugInformation.eTwXaSLSNbJSZZqjouIFAjxmArnDA(A_0.source, "target", A_1, A_2);
		}

		// Token: 0x06003406 RID: 13318 RVA: 0x000C3174 File Offset: 0x000C1374
		private static void MuQEKvDzlgiKyFsSFJJoaPXXtZtCA(IControllerTemplateAxisSource A_0, string A_1, string A_2, IDictionary<string, bool> A_3)
		{
			A_2 = A_2 + "_" + A_1;
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq("Axis Target", A_2, A_3))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Split Axis", A_0.splitAxis.ToString());
					DebugInformation.iUzSjNjBfBSChtcAPatdgnIehFeb(A_0.fullTarget, "target", A_2, A_3);
					DebugInformation.iUzSjNjBfBSChtcAPatdgnIehFeb(A_0.positiveTarget, "positiveTarget", A_2, A_3);
					DebugInformation.iUzSjNjBfBSChtcAPatdgnIehFeb(A_0.negativeTarget, "negativeTarget", A_2, A_3);
				}
			}
		}

		// Token: 0x06003407 RID: 13319 RVA: 0x00036A9D File Offset: 0x00034C9D
		private static void eTwXaSLSNbJSZZqjouIFAjxmArnDA(IControllerTemplateButtonSource A_0, string A_1, string A_2, IDictionary<string, bool> A_3)
		{
			A_2 = A_2 + "_" + A_1;
			DebugInformation.iUzSjNjBfBSChtcAPatdgnIehFeb(A_0.target, "target", A_2, A_3);
		}

		// Token: 0x06003408 RID: 13320 RVA: 0x000C3210 File Offset: 0x000C1410
		private static void iUzSjNjBfBSChtcAPatdgnIehFeb(IControllerElementTarget A_0, string A_1, string A_2, IDictionary<string, bool> A_3)
		{
			A_2 = A_2 + "_" + A_1;
			using (DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq agrhlqtlvJpOyaZMfLGzJQtxTpmq = new DebugInformation.AgrhlqtlvJpOyaZMfLGzJQtxTpmq(StringTools.VariableNameToDisplayName(A_1), A_2, A_3))
			{
				if (agrhlqtlvJpOyaZMfLGzJQtxTpmq.TSVIsEGhLzoqDURdjbVoGKbETMVS)
				{
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Element Identifier Id", A_0.elementIdentifierId.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Axis Range", A_0.axisRange.ToString());
					DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Has Target", A_0.hasTarget.ToString());
					if (A_0.hasTarget)
					{
						DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA("Target Element", A_0.descriptiveName);
					}
				}
			}
		}

		// Token: 0x06003409 RID: 13321 RVA: 0x00036ABF File Offset: 0x00034CBF
		private static bool yNuFzqNUfrlQixhQMfwsEYNpKDOO(string A_0, bool A_1)
		{
			DebugInformation.JLkTmlapivWJCJZznoDODpsOHYYj.hbpKcyCQDhAsjjcWCindipuEGGKJA(A_0, A_1.ToString());
			return false;
		}

		// Token: 0x0600340A RID: 13322 RVA: 0x00036ACF File Offset: 0x00034CCF
		private static GUIStyle yoSWSrYIJHiCjpRUVcDDDkRHqgTl()
		{
			return DebugInformation.xiplmxeqxvJFEanGnbCNfKNJTBKA(new GUIStyle(GUI.skin.label)
			{
				margin = 
				{
					top = 1,
					bottom = 1
				},
				fontSize = DebugInformation.GQXoVoJbibYkPJBGOGJRdCpKtITH._fontSize
			});
		}

		// Token: 0x0600340B RID: 13323 RVA: 0x00036B0D File Offset: 0x00034D0D
		public static GUIStyle GetToggleStyle()
		{
			GUIStyle guistyle = DebugInformation.xiplmxeqxvJFEanGnbCNfKNJTBKA(new GUIStyle(GUI.skin.toggle)
			{
				margin = 
				{
					top = 0,
					bottom = 0
				}
			});
			guistyle.fontSize = DebugInformation.GQXoVoJbibYkPJBGOGJRdCpKtITH._fontSize;
			return guistyle;
		}

		// Token: 0x0600340C RID: 13324 RVA: 0x00036B4B File Offset: 0x00034D4B
		private static GUIStyle xiplmxeqxvJFEanGnbCNfKNJTBKA(GUIStyle A_0)
		{
			A_0 = new GUIStyle(A_0);
			A_0.margin.left = DebugInformation.YaTKyETELDEGMmNkLEJlEXigOax.akCdxODQZQHVogjyEVKQpmqpuRObc * 20;
			return A_0;
		}

		// Token: 0x04001D3E RID: 7486
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private int _fontSize = 13;

		// Token: 0x04001D3F RID: 7487
		private static DebugInformation GQXoVoJbibYkPJBGOGJRdCpKtITH;

		// Token: 0x04001D40 RID: 7488
		private IDictionary<string, bool> nWsGwkksGCvUjERyTUOSNtTKRaBb = new Dictionary<string, bool>();

		// Token: 0x04001D41 RID: 7489
		private static Vector2 DftvYDdghcqoAAAyxhHZCahyhAZf;

		// Token: 0x04001D42 RID: 7490
		private const string oQFVbZTYdtKLqRrNkemlhPBCEIlX = "Rewired_DebugInformation";

		// Token: 0x04001D43 RID: 7491
		private const string UTKRKYewIpMhNgKrpmOnzfMfcKtw = "Rewired Debug Information";

		// Token: 0x04001D44 RID: 7492
		private const int oHowPeaCMKZmtfhKXINIrrDCabtp = 20;

		// Token: 0x020004FB RID: 1275
		private class AgrhlqtlvJpOyaZMfLGzJQtxTpmq : IDisposable
		{
			// Token: 0x0600340E RID: 13326 RVA: 0x00036B84 File Offset: 0x00034D84
			public AgrhlqtlvJpOyaZMfLGzJQtxTpmq(string A_1, string A_2, IDictionary<string, bool> A_3)
			{
				this.TSVIsEGhLzoqDURdjbVoGKbETMVS = this.KfxNRdwrbHgpKThZCfgEhzRMLdaB(A_1, A_2, A_3);
				DebugInformation.YaTKyETELDEGMmNkLEJlEXigOax.akCdxODQZQHVogjyEVKQpmqpuRObc++;
			}

			// Token: 0x0600340F RID: 13327 RVA: 0x00036BA7 File Offset: 0x00034DA7
			private bool KfxNRdwrbHgpKThZCfgEhzRMLdaB(string A_1, string A_2, IDictionary<string, bool> A_3)
			{
				return this.EHuRctNElShHgdHbyHEaoDwitfim(A_2, GUILayout.Toggle(this.gXCfTtKhabeqaBPbQeRUwDKElAoFA(A_2, A_3), new GUIContent(A_1, A_1), DebugInformation.GetToggleStyle(), new GUILayoutOption[0]), A_3);
			}

			// Token: 0x06003410 RID: 13328 RVA: 0x00036BD0 File Offset: 0x00034DD0
			private bool gXCfTtKhabeqaBPbQeRUwDKElAoFA(string A_1, IDictionary<string, bool> A_2)
			{
				if (!A_2.ContainsKey(A_1))
				{
					A_2.Add(A_1, false);
				}
				return A_2[A_1];
			}

			// Token: 0x06003411 RID: 13329 RVA: 0x00036BEA File Offset: 0x00034DEA
			private bool EHuRctNElShHgdHbyHEaoDwitfim(string A_1, bool A_2, IDictionary<string, bool> A_3)
			{
				if (!A_3.ContainsKey(A_1))
				{
					A_3.Add(A_1, A_2);
				}
				else
				{
					A_3[A_1] = A_2;
				}
				return A_2;
			}

			// Token: 0x06003412 RID: 13330 RVA: 0x00036C08 File Offset: 0x00034E08
			public void Dispose()
			{
				DebugInformation.YaTKyETELDEGMmNkLEJlEXigOax.akCdxODQZQHVogjyEVKQpmqpuRObc--;
			}

			// Token: 0x04001D45 RID: 7493
			public readonly bool TSVIsEGhLzoqDURdjbVoGKbETMVS;
		}

		// Token: 0x020004FC RID: 1276
		private static class YaTKyETELDEGMmNkLEJlEXigOax
		{
			// Token: 0x17000B1F RID: 2847
			// (get) Token: 0x06003413 RID: 13331 RVA: 0x00036C16 File Offset: 0x00034E16
			// (set) Token: 0x06003414 RID: 13332 RVA: 0x00036C1D File Offset: 0x00034E1D
			public static int akCdxODQZQHVogjyEVKQpmqpuRObc
			{
				get
				{
					return DebugInformation.YaTKyETELDEGMmNkLEJlEXigOax.pKeoqkGiqQLgBjOKkNNUlyxDKOFA;
				}
				set
				{
					DebugInformation.YaTKyETELDEGMmNkLEJlEXigOax.pKeoqkGiqQLgBjOKkNNUlyxDKOFA = Mathf.Max(0, value);
				}
			}

			// Token: 0x04001D46 RID: 7494
			private static int pKeoqkGiqQLgBjOKkNNUlyxDKOFA;
		}

		// Token: 0x020004FD RID: 1277
		private static class JLkTmlapivWJCJZznoDODpsOHYYj
		{
			// Token: 0x06003415 RID: 13333 RVA: 0x00036C2B File Offset: 0x00034E2B
			public static void VrnbEYJgXqFrAKzEVmmgepIIpLDf()
			{
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			}

			// Token: 0x06003416 RID: 13334 RVA: 0x00036C38 File Offset: 0x00034E38
			public static void AfIlEXinqmTGjQkUnDkjkAfhNxAZ()
			{
				GUILayout.EndHorizontal();
			}

			// Token: 0x06003417 RID: 13335 RVA: 0x00036C3F File Offset: 0x00034E3F
			public static void IwpGBDJEUsIRiiyinNrTGNNENqSL()
			{
				GUILayout.BeginVertical(new GUILayoutOption[0]);
			}

			// Token: 0x06003418 RID: 13336 RVA: 0x00036C4C File Offset: 0x00034E4C
			public static void wXgZLwURGitAjZglGOpRLOInsdDi()
			{
				GUILayout.EndVertical();
			}

			// Token: 0x06003419 RID: 13337 RVA: 0x00036C53 File Offset: 0x00034E53
			public static void prcwrjvOmwBeWXkTNxkZjJIiDJxGA(string A_0, DebugInformation.NFSoaMnaOSasUAvPjFEFJdwNZrsH A_1)
			{
				GUILayout.Label(A_0, DebugInformation.yoSWSrYIJHiCjpRUVcDDDkRHqgTl(), new GUILayoutOption[0]);
			}

			// Token: 0x0600341A RID: 13338 RVA: 0x00036C66 File Offset: 0x00034E66
			public static void hbpKcyCQDhAsjjcWCindipuEGGKJA(string A_0, string A_1)
			{
				GUILayout.Label(A_0 + ": " + A_1, DebugInformation.yoSWSrYIJHiCjpRUVcDDDkRHqgTl(), new GUILayoutOption[0]);
			}

			// Token: 0x0600341B RID: 13339 RVA: 0x00036C84 File Offset: 0x00034E84
			public static void BeBesoCIllusqqFdlAkXDbRpbYwXA(string A_0, AnimationCurve A_1)
			{
				GUILayout.Label(A_0 + ": Curves are not visualized by this tool.", new GUILayoutOption[0]);
			}

			// Token: 0x0600341C RID: 13340 RVA: 0x00036C9C File Offset: 0x00034E9C
			public static bool yNuFzqNUfrlQixhQMfwsEYNpKDOO(string A_0, bool A_1)
			{
				return GUILayout.Toggle(A_1, A_0, DebugInformation.yoSWSrYIJHiCjpRUVcDDDkRHqgTl(), new GUILayoutOption[0]);
			}
		}

		// Token: 0x020004FE RID: 1278
		private static class bjUCroyuBSsIQmceLCityNPgovNU
		{
			// Token: 0x17000B20 RID: 2848
			// (get) Token: 0x0600341D RID: 13341 RVA: 0x00036CB0 File Offset: 0x00034EB0
			// (set) Token: 0x0600341E RID: 13342 RVA: 0x00036CB7 File Offset: 0x00034EB7
			public static float xVGvHwQonUjxgdHAHkdXTYSsFuke { get; set; }

			// Token: 0x17000B21 RID: 2849
			// (get) Token: 0x0600341F RID: 13343 RVA: 0x00036CBF File Offset: 0x00034EBF
			// (set) Token: 0x06003420 RID: 13344 RVA: 0x00036CC6 File Offset: 0x00034EC6
			public static float aoRiYLVidPLMETkRJQBSIUypaRYv { get; set; }

			// Token: 0x04001D47 RID: 7495
			[CompilerGenerated]
			private static float oGYrVAqhARhEQJOItHPlxCYPKpNo;

			// Token: 0x04001D48 RID: 7496
			[CompilerGenerated]
			private static float avweZqEwnbcwTzCyEZusiqHoouZlA;
		}

		// Token: 0x020004FF RID: 1279
		internal enum NFSoaMnaOSasUAvPjFEFJdwNZrsH
		{
			// Token: 0x04001D4A RID: 7498
			None,
			// Token: 0x04001D4B RID: 7499
			Info,
			// Token: 0x04001D4C RID: 7500
			Warning,
			// Token: 0x04001D4D RID: 7501
			Error
		}

		// Token: 0x02000500 RID: 1280
		[CompilerGenerated]
		[Serializable]
		private sealed class LfdiNMaoENpNpMPOWFZUKbrJQbYiA
		{
			// Token: 0x06003423 RID: 13347 RVA: 0x00036CDA File Offset: 0x00034EDA
			internal int mewXpESRgSUBEKlgsdxlAlTyARggA(InputAction A_1, InputAction A_2)
			{
				return A_1.name.CompareTo(A_2.name);
			}

			// Token: 0x04001D4E RID: 7502
			public static readonly DebugInformation.LfdiNMaoENpNpMPOWFZUKbrJQbYiA <>9 = new DebugInformation.LfdiNMaoENpNpMPOWFZUKbrJQbYiA();

			// Token: 0x04001D4F RID: 7503
			public static Comparison<InputAction> <>9__17_0;
		}

		// Token: 0x02000501 RID: 1281
		[CompilerGenerated]
		private sealed class MrYoAKuXWTFFfAEWHzSlyNxhjfoB
		{
			// Token: 0x06003425 RID: 13349 RVA: 0x00036CED File Offset: 0x00034EED
			internal bool iBRQQYnlhCwdXhkOoFwpPtwmXVmR(InputAction A_1)
			{
				return A_1.categoryId == this.SiEvGtZEBvAQUIjXVGTQeYZBzuLEB.id;
			}

			// Token: 0x04001D50 RID: 7504
			public InputCategory SiEvGtZEBvAQUIjXVGTQeYZBzuLEB;
		}
	}
}
