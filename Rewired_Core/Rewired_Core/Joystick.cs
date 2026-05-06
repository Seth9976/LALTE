using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Rewired.Data.Mapping;
using Rewired.Interfaces;
using Rewired.Utils;
using Rewired.Utils.Classes.Utility;

namespace Rewired
{
	// Token: 0x0200005D RID: 93
	public class Joystick : ControllerWithAxes
	{
		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x00014A0E File Offset: 0x00012C0E
		internal IList<JoystickType> mnmHxTEVaiQHpjNMZqXyklGUJZdE
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return EmptyObjects<JoystickType>.EmptyReadOnlyIListT;
				}
				return this.bKsaRslLdxlEUHqSereuxABehZfH;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x00014A35 File Offset: 0x00012C35
		public long? systemId
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return new long?(-1L);
				}
				return this.XNVCBCAHtrkUQAGybbtOqyuNfyfsB.systemId;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x00014A63 File Offset: 0x00012C63
		public int unityId
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return -1;
				}
				return this.XNVCBCAHtrkUQAGybbtOqyuNfyfsB.unityId;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x00014A8B File Offset: 0x00012C8B
		public override Guid deviceInstanceGuid
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return Guid.Empty;
				}
				return this.XNVCBCAHtrkUQAGybbtOqyuNfyfsB.persistentGuid;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00014AB7 File Offset: 0x00012CB7
		public bool supportsVibration
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return false;
				}
				return this.NXPrvLIxLbngDnYCgPfuzOYYMzPs;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x00040548 File Offset: 0x0003E748
		// (set) Token: 0x06000415 RID: 1045 RVA: 0x000405C8 File Offset: 0x0003E7C8
		public float vibrationLeftMotor
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return 0f;
				}
				if (!this.NXPrvLIxLbngDnYCgPfuzOYYMzPs)
				{
					return 0f;
				}
				IControllerVibrator controllerVibrator = base.extension as IControllerVibrator;
				if (controllerVibrator != null && controllerVibrator.vibrationMotorCount > 0)
				{
					return controllerVibrator.GetVibration(0);
				}
				if (!this.tIKGWEkCKAfkYtrIoLJBivVYPGSC)
				{
					return 0f;
				}
				if (this.AEATBMinlTPOaXqrVQeJFdDgskdx > 0)
				{
					return this.jumHQbNCfQClhRVuhZeHqIMkOBYc[0];
				}
				return 0f;
			}
			set
			{
				if (!this.NXPrvLIxLbngDnYCgPfuzOYYMzPs)
				{
					return;
				}
				value = MathTools.Clamp(value, 0f, 1f);
				IControllerVibrator controllerVibrator = base.extension as IControllerVibrator;
				if (controllerVibrator != null && controllerVibrator.vibrationMotorCount > 0)
				{
					controllerVibrator.SetVibration(0, value);
					return;
				}
				if (!this.tIKGWEkCKAfkYtrIoLJBivVYPGSC)
				{
					return;
				}
				if (0 >= this.AEATBMinlTPOaXqrVQeJFdDgskdx)
				{
					return;
				}
				this.eUzWWOIdHwVYeVQdsRbAJoTHXxmQ(0, value, 0f, false, true);
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x00040634 File Offset: 0x0003E834
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x000406B4 File Offset: 0x0003E8B4
		public float vibrationRightMotor
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return 0f;
				}
				if (!this.NXPrvLIxLbngDnYCgPfuzOYYMzPs)
				{
					return 0f;
				}
				IControllerVibrator controllerVibrator = base.extension as IControllerVibrator;
				if (controllerVibrator != null && controllerVibrator.vibrationMotorCount > 1)
				{
					return controllerVibrator.GetVibration(1);
				}
				if (!this.tIKGWEkCKAfkYtrIoLJBivVYPGSC)
				{
					return 0f;
				}
				if (this.AEATBMinlTPOaXqrVQeJFdDgskdx > 1)
				{
					return this.jumHQbNCfQClhRVuhZeHqIMkOBYc[1];
				}
				return 0f;
			}
			set
			{
				if (!this.NXPrvLIxLbngDnYCgPfuzOYYMzPs)
				{
					return;
				}
				value = MathTools.Clamp(value, 0f, 1f);
				IControllerVibrator controllerVibrator = base.extension as IControllerVibrator;
				if (controllerVibrator != null && controllerVibrator.vibrationMotorCount > 1)
				{
					controllerVibrator.SetVibration(1, value);
					return;
				}
				if (!this.tIKGWEkCKAfkYtrIoLJBivVYPGSC)
				{
					return;
				}
				if (1 >= this.AEATBMinlTPOaXqrVQeJFdDgskdx)
				{
					return;
				}
				this.eUzWWOIdHwVYeVQdsRbAJoTHXxmQ(1, value, 0f, false, true);
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x00040720 File Offset: 0x0003E920
		public int vibrationMotorCount
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return 0;
				}
				if (base.extension is IControllerVibrator)
				{
					return (base.extension as IControllerVibrator).vibrationMotorCount;
				}
				return this.AEATBMinlTPOaXqrVQeJFdDgskdx;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x00014ADA File Offset: 0x00012CDA
		public int hatCount
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return 0;
				}
				return this.uSXGNsWIxLtPhHmzcLBlXfvgXgdn;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x00014AFD File Offset: 0x00012CFD
		public IList<Controller.Hat> Hats
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return EmptyObjects<Controller.Hat>.EmptyReadOnlyIListT;
				}
				return this.OMnRaCkQArIqAjsdaVcvLLeOtqkf;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x00014B24 File Offset: 0x00012D24
		internal int qSXCWVoXWQZQsnAFoOQWvjzfVfIH
		{
			get
			{
				return this.XNVCBCAHtrkUQAGybbtOqyuNfyfsB.inputManagerId;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0004076C File Offset: 0x0003E96C
		internal HardwareControllerMapIdentifier EMeHlvgzaiFzKPqdnRBEKJUyCKdIA
		{
			get
			{
				if (this.jFRrwseBEkEHprWciuqausBhNhMQ == null)
				{
					return default(HardwareControllerMapIdentifier);
				}
				return this.jFRrwseBEkEHprWciuqausBhNhMQ.hardwareMapIdentifier;
			}
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00040798 File Offset: 0x0003E998
		internal Joystick(BridgedController A_1)
			: this(A_1.sourceJoystick.rewiredId, A_1.inputSource, A_1.sourceJoystick.name, (A_1.hw_isBluetoothDevice && !string.IsNullOrEmpty(A_1.hw_bluetoothDeviceName)) ? A_1.hw_bluetoothDeviceName : A_1.productName, A_1.hardwareIdentifier, A_1.controllerTypeGuid, A_1.axisCount, A_1.buttonCount, A_1.isButtonPressureSensitive, A_1.gameHardwareMap, A_1.controllerExtension, new ControllerDataUpdater(A_1.inputManagerSource, A_1.axisCount, A_1.buttonCount, A_1.unknownControllerHats))
		{
			this.XNVCBCAHtrkUQAGybbtOqyuNfyfsB = A_1.sourceJoystick;
			this.NXPrvLIxLbngDnYCgPfuzOYYMzPs = A_1.hw_supportsVibration;
			this.yuewkTbUNLcLVFokonjerDsyjmgE = A_1.hw_supportsVoice;
			this.AEATBMinlTPOaXqrVQeJFdDgskdx = ((A_1.controllerExtension is IControllerVibrator) ? 0 : A_1.hw_localVibrationMotorCount);
			if (this.NXPrvLIxLbngDnYCgPfuzOYYMzPs && this.AEATBMinlTPOaXqrVQeJFdDgskdx > 0)
			{
				this.jumHQbNCfQClhRVuhZeHqIMkOBYc = new float[this.AEATBMinlTPOaXqrVQeJFdDgskdx];
				this.nqrHVUucuJjYEfutBaRmAXySfijN = new TimerAbs[this.AEATBMinlTPOaXqrVQeJFdDgskdx];
				ArrayTools.Populate<TimerAbs>(this.nqrHVUucuJjYEfutBaRmAXySfijN, 0, this.AEATBMinlTPOaXqrVQeJFdDgskdx);
				this.tIKGWEkCKAfkYtrIoLJBivVYPGSC = true;
			}
			if (this.uWTHzqvHitNGSXrSNRJmKzfnpnfX != Guid.Empty)
			{
				IList<HardwareJoystickTemplateMap> list = ReInput.GNcAdQDmGbtJiAssjpkXjfUBDzkmA(this.uWTHzqvHitNGSXrSNRJmKzfnpnfX);
				if (list != null)
				{
					List<IControllerTemplate> list2 = null;
					for (int i = 0; i < list.Count; i++)
					{
						HardwareJoystickTemplateMap hardwareJoystickTemplateMap = list[i];
						if (!(hardwareJoystickTemplateMap == null))
						{
							IControllerTemplate controllerTemplate;
							try
							{
								controllerTemplate = UnityTools.externalTools.CreateControllerTemplate(hardwareJoystickTemplateMap.Guid, new ControllerTemplate.fChechaAhpLnDyPvmmtssssNvtkc(this, hardwareJoystickTemplateMap));
								if (controllerTemplate == null)
								{
									throw new Exception("Controller Template for guid " + hardwareJoystickTemplateMap.Guid.ToString() + " was not found. If you are using custom Controller Templates, did you export the Controller Templates from the Controller Data Files inspector?");
								}
							}
							catch (Exception ex)
							{
								Logger.LogErrorEditor(ex.Message);
								goto IL_01BD;
							}
							if (list2 == null)
							{
								list2 = new List<IControllerTemplate>();
							}
							list2.Add(controllerTemplate);
						}
						IL_01BD:;
					}
					if (list2 != null)
					{
						base.XoRDUvaDPERMkTAWMxCTGyYyBfhS(list2.ToArray());
					}
				}
			}
			this.QQrJzAxiOhqbwnvVpdTFoYZtFTOQ();
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00040998 File Offset: 0x0003EB98
		private Joystick(int A_1, InputSource A_2, string A_3, string A_4, string A_5, Guid A_6, int A_7, int A_8, bool[] A_9, HardwareControllerMap_Game A_10, Controller.Extension A_11, ControllerDataUpdater A_12)
			: base(A_1, A_2, A_3, A_4, A_5, ControllerType.Joystick, A_6, A_7, A_8, A_9, A_10, A_11, A_12)
		{
			if (A_10 == null || A_10.joystickTypes == null || A_10.joystickTypes.Length == 0)
			{
				this.QalpCeQdUbcFqaQDNpVaSFRKbNceA = new JoystickType[1];
			}
			else
			{
				this.QalpCeQdUbcFqaQDNpVaSFRKbNceA = A_10.joystickTypes;
			}
			this.bKsaRslLdxlEUHqSereuxABehZfH = new ReadOnlyCollection<JoystickType>(this.QalpCeQdUbcFqaQDNpVaSFRKbNceA);
			this.uSXGNsWIxLtPhHmzcLBlXfvgXgdn = A_10.hatCount;
			this.egsdWFcIuDTozUZUoJimdLoSGJwsA = new Controller.Hat[this.uSXGNsWIxLtPhHmzcLBlXfvgXgdn];
			for (int i = 0; i < this.uSXGNsWIxLtPhHmzcLBlXfvgXgdn; i++)
			{
				HardwareJoystickMap.CompoundElement hatData = A_10.GetHatData(i);
				try
				{
					if (hatData == null)
					{
						Logger.LogError("Error creating Hat from hardware map! CompoundElement is null!");
						this.egsdWFcIuDTozUZUoJimdLoSGJwsA[i] = new Controller.Hat(this, hatData.elementIdentifier, "Hat " + i.ToString(), new Controller.Button[0], new int[0]);
					}
					else
					{
						List<Controller.Button> list = new List<Controller.Button>();
						List<int> list2 = new List<int>();
						for (int j = 0; j < hatData.elementCount; j++)
						{
							int componentElementIdentifierId = hatData.GetComponentElementIdentifierId(j);
							if (!ArrayTools.Contains<int>(A_10.buttonElementIdentifierIds, componentElementIdentifierId))
							{
								list.Add(null);
								list2.Add(-1);
							}
							else
							{
								int buttonIndex = A_10.GetButtonIndex(componentElementIdentifierId);
								if (buttonIndex < 0)
								{
									list.Add(null);
									list2.Add(-1);
								}
								else
								{
									list.Add(this.buttons[buttonIndex]);
									list2.Add(buttonIndex);
								}
							}
						}
						try
						{
							this.egsdWFcIuDTozUZUoJimdLoSGJwsA[i] = new Controller.Hat(this, hatData.elementIdentifier, "Hat " + i.ToString(), list.ToArray(), list2.ToArray());
						}
						catch
						{
							Logger.LogError("Error creating Hat from hardware map! Exception thrown when creating Hat.");
							this.egsdWFcIuDTozUZUoJimdLoSGJwsA[i] = new Controller.Hat(this, hatData.elementIdentifier, "Hat " + i.ToString(), new Controller.Button[0], new int[0]);
						}
					}
				}
				finally
				{
					base.lAnEKMKWhzCTolofBLMXEuxNuhwFb(this.egsdWFcIuDTozUZUoJimdLoSGJwsA[i]);
				}
			}
			this.OMnRaCkQArIqAjsdaVcvLLeOtqkf = new ReadOnlyCollection<Controller.Hat>(this.egsdWFcIuDTozUZUoJimdLoSGJwsA);
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00040BD0 File Offset: 0x0003EDD0
		internal bool uHvMVxXfsdZgbFygpACkIFZFCOQH(JoystickType A_1)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			int num = this.QalpCeQdUbcFqaQDNpVaSFRKbNceA.Length;
			for (int i = 0; i < num; i++)
			{
				if (this.QalpCeQdUbcFqaQDNpVaSFRKbNceA[i] == A_1)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00014B31 File Offset: 0x00012D31
		public JoystickCalibrationMapSaveData GetCalibrationMapSaveData()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			return new JoystickCalibrationMapSaveData(base.calibrationMap, this._type, this._hardwareIdentifier, base.hardwareTypeGuid);
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00014B6B File Offset: 0x00012D6B
		public void SetVibration(float leftMotorLevel, float rightMotorLevel)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			this.SetVibration(leftMotorLevel, rightMotorLevel, 0f, 0f);
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00040C1C File Offset: 0x0003EE1C
		public void SetVibration(float leftMotorLevel, float rightMotorLevel, float leftMotorDuration, float rightMotorDuration)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			if (!this.NXPrvLIxLbngDnYCgPfuzOYYMzPs)
			{
				return;
			}
			IControllerVibrator controllerVibrator = base.extension as IControllerVibrator;
			if (controllerVibrator != null)
			{
				int vibrationMotorCount = controllerVibrator.vibrationMotorCount;
				if (vibrationMotorCount > 0)
				{
					controllerVibrator.SetVibration(0, leftMotorLevel, leftMotorDuration);
				}
				if (vibrationMotorCount > 1)
				{
					controllerVibrator.SetVibration(1, rightMotorLevel, rightMotorDuration);
				}
			}
			if (!this.tIKGWEkCKAfkYtrIoLJBivVYPGSC)
			{
				return;
			}
			if (this.AEATBMinlTPOaXqrVQeJFdDgskdx > 0)
			{
				this.eUzWWOIdHwVYeVQdsRbAJoTHXxmQ(0, leftMotorLevel, leftMotorDuration, false, false);
			}
			if (this.AEATBMinlTPOaXqrVQeJFdDgskdx > 1)
			{
				this.eUzWWOIdHwVYeVQdsRbAJoTHXxmQ(1, rightMotorLevel, rightMotorDuration, false, false);
			}
			this.IsDOBzECVwTtIWSVZjLtgVSfkvgh();
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00014B99 File Offset: 0x00012D99
		public void SetVibration(int motorIndex, float motorLevel)
		{
			this.SetVibration(motorIndex, motorLevel, 0f, false);
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00014BA9 File Offset: 0x00012DA9
		public void SetVibration(int motorIndex, float motorLevel, float duration)
		{
			this.SetVibration(motorIndex, motorLevel, duration, false);
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00014BB5 File Offset: 0x00012DB5
		public void SetVibration(int motorIndex, float motorLevel, bool stopOtherMotors)
		{
			this.SetVibration(motorIndex, motorLevel, 0f, stopOtherMotors);
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00040CB4 File Offset: 0x0003EEB4
		public void SetVibration(int motorIndex, float motorLevel, float duration, bool stopOtherMotors)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			if (!this.NXPrvLIxLbngDnYCgPfuzOYYMzPs || motorIndex < 0)
			{
				return;
			}
			IControllerVibrator controllerVibrator = base.extension as IControllerVibrator;
			if (controllerVibrator != null)
			{
				controllerVibrator.SetVibration(motorIndex, motorLevel, duration, stopOtherMotors);
			}
			if (!this.tIKGWEkCKAfkYtrIoLJBivVYPGSC)
			{
				return;
			}
			if (motorIndex >= this.AEATBMinlTPOaXqrVQeJFdDgskdx)
			{
				return;
			}
			this.eUzWWOIdHwVYeVQdsRbAJoTHXxmQ(motorIndex, motorLevel, duration, stopOtherMotors, true);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00040D24 File Offset: 0x0003EF24
		public float GetVibration(int motorIndex)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			if (!this.NXPrvLIxLbngDnYCgPfuzOYYMzPs || motorIndex < 0)
			{
				return 0f;
			}
			IControllerVibrator controllerVibrator = base.extension as IControllerVibrator;
			if (controllerVibrator != null && motorIndex < controllerVibrator.vibrationMotorCount)
			{
				return controllerVibrator.GetVibration(motorIndex);
			}
			if (!this.tIKGWEkCKAfkYtrIoLJBivVYPGSC)
			{
				return 0f;
			}
			if (motorIndex >= this.AEATBMinlTPOaXqrVQeJFdDgskdx)
			{
				return 0f;
			}
			return this.jumHQbNCfQClhRVuhZeHqIMkOBYc[motorIndex];
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00040DA8 File Offset: 0x0003EFA8
		public void StopVibration()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			if (!this.NXPrvLIxLbngDnYCgPfuzOYYMzPs)
			{
				return;
			}
			IControllerVibrator controllerVibrator = base.extension as IControllerVibrator;
			if (controllerVibrator != null)
			{
				controllerVibrator.StopVibration();
			}
			if (this.tIKGWEkCKAfkYtrIoLJBivVYPGSC)
			{
				Array.Clear(this.jumHQbNCfQClhRVuhZeHqIMkOBYc, 0, this.jumHQbNCfQClhRVuhZeHqIMkOBYc.Length);
				for (int i = 0; i < this.AEATBMinlTPOaXqrVQeJFdDgskdx; i++)
				{
					this.nqrHVUucuJjYEfutBaRmAXySfijN[i].Clear();
				}
			}
			if (this.XNVCBCAHtrkUQAGybbtOqyuNfyfsB != null)
			{
				this.XNVCBCAHtrkUQAGybbtOqyuNfyfsB.StopVibration();
			}
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00040E3C File Offset: 0x0003F03C
		internal override void OicMCWIVGBeRHNWpUanMWQUIFeoy(UpdateLoopType A_1)
		{
			base.OicMCWIVGBeRHNWpUanMWQUIFeoy(A_1);
			for (int i = 0; i < this.uSXGNsWIxLtPhHmzcLBlXfvgXgdn; i++)
			{
				if (this.egsdWFcIuDTozUZUoJimdLoSGJwsA[i] != null)
				{
					this.egsdWFcIuDTozUZUoJimdLoSGJwsA[i].BYndhcCjoGLFQtoyXbjVnEIBOAscb(A_1, this.SXmuuKnphwDgBhAKwmqzFkxqMfpib);
				}
			}
			this.AaNDqQfehEhcyVbkpbAQgCokgDTAc();
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00014BC5 File Offset: 0x00012DC5
		internal void ZOMzHADTucMddUPYqsoOVjLyKPyh(UpdateControllerInfoEventArgs A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			this.ZOMzHADTucMddUPYqsoOVjLyKPyh(A_1.sourceJoystick);
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00014BD7 File Offset: 0x00012DD7
		internal void ZOMzHADTucMddUPYqsoOVjLyKPyh(BridgedController A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			this.ZOMzHADTucMddUPYqsoOVjLyKPyh(A_1.sourceJoystick);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00040E88 File Offset: 0x0003F088
		private void ZOMzHADTucMddUPYqsoOVjLyKPyh(IInputManagerJoystickPublic A_1)
		{
			this.XNVCBCAHtrkUQAGybbtOqyuNfyfsB = A_1;
			if (A_1 == null)
			{
				return;
			}
			if (base.extension != null)
			{
				base.GNRnLMutpiahZEJyvnIpcuixlMP(A_1.extension);
			}
			else
			{
				base.KsAtRomuqQtRvOktEQhdRsVwpxMo(A_1.extension);
			}
			if (A_1.name != string.Empty)
			{
				this._name = A_1.name;
			}
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00014BE9 File Offset: 0x00012DE9
		internal override void XAirnyQMgVEOfKycQSuOAyFtPbzG()
		{
			base.XAirnyQMgVEOfKycQSuOAyFtPbzG();
			this.StopVibration();
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00014BF7 File Offset: 0x00012DF7
		internal override void yuxFwDYZDuwBWZsetVEiiRAABbtN(bool A_1)
		{
			base.yuxFwDYZDuwBWZsetVEiiRAABbtN(A_1);
			if (!A_1 && !ReInput.applicationRunInBackground)
			{
				this.StopVibration();
			}
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00040EE0 File Offset: 0x0003F0E0
		protected override void Disconnected()
		{
			base.Disconnected();
			if (this.tIKGWEkCKAfkYtrIoLJBivVYPGSC)
			{
				Array.Clear(this.jumHQbNCfQClhRVuhZeHqIMkOBYc, 0, this.jumHQbNCfQClhRVuhZeHqIMkOBYc.Length);
				for (int i = 0; i < this.AEATBMinlTPOaXqrVQeJFdDgskdx; i++)
				{
					this.nqrHVUucuJjYEfutBaRmAXySfijN[i].Clear();
				}
			}
			IControllerVibrator controllerVibrator = base.extension as IControllerVibrator;
			if (controllerVibrator != null)
			{
				controllerVibrator.StopVibration();
			}
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00040F44 File Offset: 0x0003F144
		private void AaNDqQfehEhcyVbkpbAQgCokgDTAc()
		{
			if (!this.NXPrvLIxLbngDnYCgPfuzOYYMzPs)
			{
				return;
			}
			if (!this.tIKGWEkCKAfkYtrIoLJBivVYPGSC)
			{
				return;
			}
			for (int i = 0; i < this.AEATBMinlTPOaXqrVQeJFdDgskdx; i++)
			{
				if (this.nqrHVUucuJjYEfutBaRmAXySfijN[i].Update())
				{
					this.SetVibration(i, 0f, false);
				}
			}
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00040F90 File Offset: 0x0003F190
		private void eUzWWOIdHwVYeVQdsRbAJoTHXxmQ(int A_1, float A_2, float A_3, bool A_4, bool A_5)
		{
			if (!this.tIKGWEkCKAfkYtrIoLJBivVYPGSC)
			{
				return;
			}
			if (A_1 < 0 || A_1 >= this.AEATBMinlTPOaXqrVQeJFdDgskdx)
			{
				return;
			}
			if (A_4)
			{
				Array.Clear(this.jumHQbNCfQClhRVuhZeHqIMkOBYc, 0, this.jumHQbNCfQClhRVuhZeHqIMkOBYc.Length);
				for (int i = 0; i < this.AEATBMinlTPOaXqrVQeJFdDgskdx; i++)
				{
					this.nqrHVUucuJjYEfutBaRmAXySfijN[i].Clear();
				}
			}
			this.jumHQbNCfQClhRVuhZeHqIMkOBYc[A_1] = MathTools.Clamp01(A_2);
			if (A_2 <= 0f || A_3 <= 0f)
			{
				this.nqrHVUucuJjYEfutBaRmAXySfijN[A_1].Clear();
			}
			else
			{
				this.nqrHVUucuJjYEfutBaRmAXySfijN[A_1].Start((double)A_3);
			}
			if (A_5)
			{
				this.IsDOBzECVwTtIWSVZjLtgVSfkvgh();
			}
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00041030 File Offset: 0x0003F230
		private void IsDOBzECVwTtIWSVZjLtgVSfkvgh()
		{
			if (!this.NXPrvLIxLbngDnYCgPfuzOYYMzPs || !this.tIKGWEkCKAfkYtrIoLJBivVYPGSC)
			{
				return;
			}
			if (this.XNVCBCAHtrkUQAGybbtOqyuNfyfsB == null)
			{
				return;
			}
			for (int i = 0; i < this.jumHQbNCfQClhRVuhZeHqIMkOBYc.Length; i++)
			{
				this.XNVCBCAHtrkUQAGybbtOqyuNfyfsB.SetVibration(this.jumHQbNCfQClhRVuhZeHqIMkOBYc[i], i);
			}
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00011D31 File Offset: 0x0000FF31
		private void spkxcCbJQGRhwaBqubprjCycFsPm()
		{
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00014C10 File Offset: 0x00012E10
		internal static int IXlIlbCnfhEOAKuNXHNXfXFHtApo(Joystick A_0, Joystick A_1)
		{
			if (A_0.qSXCWVoXWQZQsnAFoOQWvjzfVfIH < A_1.qSXCWVoXWQZQsnAFoOQWvjzfVfIH)
			{
				return -1;
			}
			if (A_0.qSXCWVoXWQZQsnAFoOQWvjzfVfIH > A_1.qSXCWVoXWQZQsnAFoOQWvjzfVfIH)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x04000302 RID: 770
		private const int XtZlxplhBjkODiTiWjZNHgAIvfWF = 0;

		// Token: 0x04000303 RID: 771
		private const int ikohqGsPHiykZDeqxKxIXHiiiAXi = 1;

		// Token: 0x04000304 RID: 772
		private IInputManagerJoystickPublic XNVCBCAHtrkUQAGybbtOqyuNfyfsB;

		// Token: 0x04000305 RID: 773
		private readonly JoystickType[] QalpCeQdUbcFqaQDNpVaSFRKbNceA;

		// Token: 0x04000306 RID: 774
		private readonly ReadOnlyCollection<JoystickType> bKsaRslLdxlEUHqSereuxABehZfH;

		// Token: 0x04000307 RID: 775
		private readonly bool NXPrvLIxLbngDnYCgPfuzOYYMzPs;

		// Token: 0x04000308 RID: 776
		private readonly bool tIKGWEkCKAfkYtrIoLJBivVYPGSC;

		// Token: 0x04000309 RID: 777
		private readonly bool yuewkTbUNLcLVFokonjerDsyjmgE;

		// Token: 0x0400030A RID: 778
		private readonly int AEATBMinlTPOaXqrVQeJFdDgskdx;

		// Token: 0x0400030B RID: 779
		private readonly float[] jumHQbNCfQClhRVuhZeHqIMkOBYc;

		// Token: 0x0400030C RID: 780
		private readonly TimerAbs[] nqrHVUucuJjYEfutBaRmAXySfijN;

		// Token: 0x0400030D RID: 781
		private readonly int uSXGNsWIxLtPhHmzcLBlXfvgXgdn;

		// Token: 0x0400030E RID: 782
		private readonly Controller.Hat[] egsdWFcIuDTozUZUoJimdLoSGJwsA;

		// Token: 0x0400030F RID: 783
		private readonly ReadOnlyCollection<Controller.Hat> OMnRaCkQArIqAjsdaVcvLLeOtqkf;
	}
}
