using System;
using Rewired.Data.Mapping;
using Rewired.Utils;

namespace Rewired
{
	// Token: 0x02000132 RID: 306
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	[CustomObfuscation(rename = false)]
	internal class HardwareJoystickMap_InputManager
	{
		// Token: 0x06000CC0 RID: 3264 RVA: 0x0001AE39 File Offset: 0x00019039
		public string[] GetAxisNames()
		{
			return this.map.GetAxisNames(this.elementIdentifiers);
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x0001AE4C File Offset: 0x0001904C
		public string[] GetEffectiveButtonNames()
		{
			return this.map.GetEffectiveButtonNames(this.elementIdentifiers);
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x0005B5C4 File Offset: 0x000597C4
		public HardwareJoystickMap_InputManager(HardwareControllerMapIdentifier A_1, JoystickType[] A_2, HardwareJoystickMap.Platform A_3, string A_4, int A_5, int A_6, int A_7, HardwareJoystickMap.CompoundElement[] A_8)
		{
			this.hardwareMapIdentifier = A_1;
			this.joystickTypes = A_2;
			this.map = A_3;
			this.controllerName = A_4;
			this.buttonCount = A_5;
			this.axisCount = A_6;
			this.elementIdentifiers = new ControllerElementIdentifier[A_7];
			this.compoundElements = A_8;
			this.isUnknownController = A_1.guid == Guid.Empty;
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x0005B630 File Offset: 0x00059830
		public HardwareControllerMap_Game ToGameHardwareControllerMap()
		{
			JoystickType[] array = ArrayTools.ShallowCopy<JoystickType>(this.joystickTypes);
			int[] array2;
			int[] array3;
			this.map.GetGameElementIdentifierIdMappings(out array2, out array3);
			AxisCalibrationData[] axisCalibrationData = this.map.GetAxisCalibrationData();
			if (this.axisCount > 0 && (axisCalibrationData == null || axisCalibrationData.Length != this.axisCount))
			{
				Logger.LogError("Axis mismatch!");
				return null;
			}
			AxisRange[] array4;
			HardwareAxisInfo[] array5;
			this.map.GetAxisData(out array4, out array5);
			if (array4 == null || array4.Length != this.axisCount)
			{
				Logger.LogWarning("Invalid AxisRange array returned by HardwareJoystickMap!");
				if (array4 != null)
				{
					AxisRange[] array6 = new AxisRange[this.axisCount];
					for (int i = 0; i < MathTools.Min(array4.Length, this.axisCount); i++)
					{
						array6[i] = array4[i];
					}
					array4 = array6;
				}
				else
				{
					array4 = new AxisRange[this.axisCount];
				}
			}
			if (array5 == null || array5.Length != this.axisCount)
			{
				Logger.LogWarning("Invalid HardwareAxisInfo array returned by HardwareJoystickMap!");
				if (array5 != null)
				{
					HardwareAxisInfo[] array7 = new HardwareAxisInfo[this.axisCount];
					for (int j = 0; j < this.axisCount; j++)
					{
						if (j < array5.Length)
						{
							array7[j] = array5[j];
						}
						if (array7[j] == null)
						{
							array7[j] = new HardwareAxisInfo();
						}
					}
					array5 = array7;
				}
				else
				{
					array5 = new HardwareAxisInfo[this.axisCount];
					for (int k = 0; k < this.axisCount; k++)
					{
						array5[k] = new HardwareAxisInfo();
					}
				}
			}
			HardwareButtonInfo[] array8;
			this.map.GetButtonData(out array8);
			if (array8 == null || array8.Length != this.buttonCount)
			{
				Logger.LogWarning("Invalid HardwareButtonInfo array returned by HardwareJoystickMap!");
				if (array8 != null)
				{
					HardwareButtonInfo[] array9 = new HardwareButtonInfo[this.buttonCount];
					for (int l = 0; l < this.buttonCount; l++)
					{
						if (l < array8.Length)
						{
							array9[l] = array8[l];
						}
						if (array9[l] == null)
						{
							array9[l] = new HardwareButtonInfo();
						}
					}
					array8 = array9;
				}
				else
				{
					array8 = new HardwareButtonInfo[this.buttonCount];
					for (int m = 0; m < this.buttonCount; m++)
					{
						array8[m] = new HardwareButtonInfo();
					}
				}
			}
			return new HardwareControllerMap_Game(this.controllerName, this.hardwareMapIdentifier, array, this.elementIdentifiers, array2, array3, axisCalibrationData, array4, array5, array8, this.compoundElements);
		}

		// Token: 0x04000825 RID: 2085
		public string controllerName;

		// Token: 0x04000826 RID: 2086
		public readonly HardwareControllerMapIdentifier hardwareMapIdentifier;

		// Token: 0x04000827 RID: 2087
		public readonly HardwareJoystickMap.Platform map;

		// Token: 0x04000828 RID: 2088
		public readonly int buttonCount;

		// Token: 0x04000829 RID: 2089
		public readonly int axisCount;

		// Token: 0x0400082A RID: 2090
		public readonly ControllerElementIdentifier[] elementIdentifiers;

		// Token: 0x0400082B RID: 2091
		public readonly HardwareJoystickMap.CompoundElement[] compoundElements;

		// Token: 0x0400082C RID: 2092
		public bool useSystemName;

		// Token: 0x0400082D RID: 2093
		public readonly bool isUnknownController;

		// Token: 0x0400082E RID: 2094
		public readonly JoystickType[] joystickTypes;
	}
}
