using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Rewired.Data.Mapping;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;

namespace Rewired
{
	// Token: 0x02000131 RID: 305
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	internal class HardwareControllerMap_Game
	{
		// Token: 0x06000CAD RID: 3245 RVA: 0x0001AD92 File Offset: 0x00018F92
		private HardwareControllerMap_Game(string A_1)
		{
			this.controllerName = A_1;
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x0005AF2C File Offset: 0x0005912C
		public HardwareControllerMap_Game(string A_1, int A_2, ControllerElementIdentifier[] A_3, int[] A_4, int[] A_5, AxisCalibrationData[] A_6, AxisRange[] A_7, HardwareAxisInfo[] A_8, HardwareButtonInfo[] A_9, HardwareJoystickMap.CompoundElement[] A_10)
			: this(A_1, A_3, A_4, A_5, A_6, A_7, A_8, A_9, A_10)
		{
			this.customControllerSourceId = A_2;
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x0005AF58 File Offset: 0x00059158
		public HardwareControllerMap_Game(string A_1, HardwareControllerMapIdentifier A_2, JoystickType[] A_3, ControllerElementIdentifier[] A_4, int[] A_5, int[] A_6, AxisCalibrationData[] A_7, AxisRange[] A_8, HardwareAxisInfo[] A_9, HardwareButtonInfo[] A_10, HardwareJoystickMap.CompoundElement[] A_11)
			: this(A_1, A_4, A_5, A_6, A_7, A_8, A_9, A_10, A_11)
		{
			this.hardwareMapIdentifier = A_2;
			if (A_3 == null)
			{
				this.joystickTypes = new JoystickType[1];
				return;
			}
			this.joystickTypes = ArrayTools.ShallowCopy<JoystickType>(A_3);
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x0005AFA0 File Offset: 0x000591A0
		public HardwareControllerMap_Game(string A_1, HardwareControllerMapIdentifier A_2, ControllerElementIdentifier[] A_3, int[] A_4, int[] A_5, AxisCalibrationData[] A_6, AxisRange[] A_7, HardwareAxisInfo[] A_8, HardwareButtonInfo[] A_9, HardwareJoystickMap.CompoundElement[] A_10)
			: this(A_1, A_2, null, A_3, A_4, A_5, A_6, A_7, A_8, A_9, A_10)
		{
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x0005AFC8 File Offset: 0x000591C8
		private HardwareControllerMap_Game(string A_1, ControllerElementIdentifier[] A_2, int[] A_3, int[] A_4, AxisCalibrationData[] A_5, AxisRange[] A_6, HardwareAxisInfo[] A_7, HardwareButtonInfo[] A_8, HardwareJoystickMap.CompoundElement[] A_9)
			: this(A_1)
		{
			this.elementIdentifierCount = ((A_2 != null) ? A_2.Length : 0);
			int num = ((A_3 != null) ? A_3.Length : 0);
			int num2 = ((A_4 != null) ? A_4.Length : 0);
			A_9 = ArrayTools.DeepClone<HardwareJoystickMap.CompoundElement>(A_9);
			this.compoundElements = A_9;
			this.compoundElementCount = ((A_9 != null) ? A_9.Length : 0);
			int num3 = 0;
			int num4 = 0;
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			for (int i = 0; i < this.compoundElementCount; i++)
			{
				if (A_9[i] != null)
				{
					if (A_9[i].type == CompoundControllerElementType.Axis2D)
					{
						num3++;
						list.Add(A_9[i].elementIdentifier);
					}
					else if (A_9[i].type == CompoundControllerElementType.Hat)
					{
						num4++;
						list2.Add(A_9[i].elementIdentifier);
						HardwareJoystickMap.CompoundElement.SortHatElementsClockwise(A_9[i]);
					}
				}
			}
			int[] array = list.ToArray();
			int[] array2 = list2.ToArray();
			this.elementIdentifiers = new ADictionary<int, ControllerElementIdentifier>(this.elementIdentifierCount);
			this.elementIdentifiers_cache = new ControllerElementIdentifier[this.elementIdentifierCount];
			this.buttonElementIdentifiers_cache = new ControllerElementIdentifier[num];
			this.axisElementIdentifiers_cache = new ControllerElementIdentifier[num2];
			this.axis2DElementIdentifiers_cache = new ControllerElementIdentifier[num3];
			this.hatElementIdentifiers_cache = new ControllerElementIdentifier[num4];
			this.elementIdentifiers_readOnly = new ReadOnlyCollection<ControllerElementIdentifier>(this.elementIdentifiers_cache);
			this.buttonElementIdentifiers_readOnly = new ReadOnlyCollection<ControllerElementIdentifier>(this.buttonElementIdentifiers_cache);
			this.axisElementIdentifiers_readOnly = new ReadOnlyCollection<ControllerElementIdentifier>(this.axisElementIdentifiers_cache);
			this.axis2DElementIdentifiers_readOnly = new ReadOnlyCollection<ControllerElementIdentifier>(this.axis2DElementIdentifiers_cache);
			this.hatElementIdentifiers_readOnly = new ReadOnlyCollection<ControllerElementIdentifier>(this.hatElementIdentifiers_cache);
			for (int j = 0; j < this.elementIdentifierCount; j++)
			{
				this.elementIdentifiers_cache[j] = A_2[j];
				this.elementIdentifiers.Add(A_2[j].id, A_2[j]);
			}
			for (int k = 0; k < num; k++)
			{
				int num5 = this.rGwrnRknPJcMeakvYAGXVNkdQQhN(A_2, A_3[k]);
				if (num5 < 0)
				{
					Logger.LogError("Invalid hardware element identifier id!");
				}
				else
				{
					this.buttonElementIdentifiers_cache[k] = A_2[num5];
				}
			}
			for (int l = 0; l < num2; l++)
			{
				int num6 = this.rGwrnRknPJcMeakvYAGXVNkdQQhN(A_2, A_4[l]);
				if (num6 < 0)
				{
					Logger.LogError("Invalid hardware element identifier id!");
				}
				else
				{
					this.axisElementIdentifiers_cache[l] = A_2[num6];
				}
			}
			for (int m = 0; m < num3; m++)
			{
				int num7 = this.rGwrnRknPJcMeakvYAGXVNkdQQhN(A_2, array[m]);
				if (num7 < 0)
				{
					Logger.LogError("Invalid hardware element identifier id!");
				}
				else
				{
					this.axis2DElementIdentifiers_cache[m] = A_2[num7];
				}
			}
			for (int n = 0; n < num4; n++)
			{
				int num8 = this.rGwrnRknPJcMeakvYAGXVNkdQQhN(A_2, array2[n]);
				if (num8 < 0)
				{
					Logger.LogError("Invalid hardware element identifier id!");
				}
				else
				{
					this.hatElementIdentifiers_cache[n] = A_2[num8];
				}
			}
			this.buttonElementIdentifierIds = A_3;
			this.axisElementIdentifierIds = A_4;
			this.axis2DElementIdentifierIds = array;
			this.hatElementIdentifierIds = array2;
			this.elementIdentifierCount = ((this.elementIdentifiers != null) ? this.elementIdentifiers.Count : 0);
			this.buttonCount = ((A_3 != null) ? A_3.Length : 0);
			this.axisCount = ((A_4 != null) ? A_4.Length : 0);
			this.axis2DCount = num3;
			this.hatCount = num4;
			this.hwAxisCalibrationData = A_5;
			this.hwAxisRanges = A_6;
			this.hwAxisInfo = A_7;
			this.hwButtonInfo = A_8;
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x0001ADA1 File Offset: 0x00018FA1
		public string GetElementIdentifierName(int elementIdentifierId)
		{
			if (!this.elementIdentifiers.ContainsKey(elementIdentifierId))
			{
				return string.Empty;
			}
			return this.elementIdentifiers[elementIdentifierId].name;
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x0001ADC8 File Offset: 0x00018FC8
		public string GetElementIdentifierPositiveName(int elementIdentifierId)
		{
			if (!this.elementIdentifiers.ContainsKey(elementIdentifierId))
			{
				return string.Empty;
			}
			return this.elementIdentifiers[elementIdentifierId].positiveName;
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x0001ADEF File Offset: 0x00018FEF
		public string GetElementIdentifierNegativeName(int elementIdentifierId)
		{
			if (!this.elementIdentifiers.ContainsKey(elementIdentifierId))
			{
				return string.Empty;
			}
			return this.elementIdentifiers[elementIdentifierId].negativeName;
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x0005B30C File Offset: 0x0005950C
		public int GetAxisIndex(int elementIdentifierId)
		{
			for (int i = 0; i < this.axisCount; i++)
			{
				if (this.axisElementIdentifierIds[i] == elementIdentifierId)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x0005B338 File Offset: 0x00059538
		public int GetAxisIndex(string elementIdentifierName)
		{
			if (elementIdentifierName == null || elementIdentifierName == string.Empty)
			{
				return -1;
			}
			int count = this.elementIdentifiers.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.elementIdentifiers_cache[i].name.Equals(elementIdentifierName, 5))
				{
					return this.GetAxisIndex(this.elementIdentifiers_cache[i].id);
				}
			}
			return -1;
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x0005B39C File Offset: 0x0005959C
		public int GetButtonIndex(int elementIdentifierId)
		{
			for (int i = 0; i < this.buttonCount; i++)
			{
				if (this.buttonElementIdentifierIds[i] == elementIdentifierId)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x0005B3C8 File Offset: 0x000595C8
		public int GetButtonIndex(string elementIdentifierName)
		{
			if (elementIdentifierName == null || elementIdentifierName == string.Empty)
			{
				return -1;
			}
			int count = this.elementIdentifiers.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.elementIdentifiers_cache[i].name.Equals(elementIdentifierName, 5))
				{
					return this.GetButtonIndex(this.elementIdentifiers_cache[i].id);
				}
			}
			return -1;
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x0005B42C File Offset: 0x0005962C
		public ControllerElementIdentifier GetElementIdentifierById(int id)
		{
			int count = this.elementIdentifiers.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.elementIdentifiers_cache[i].id == id)
				{
					return this.elementIdentifiers_cache[i];
				}
			}
			return null;
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x0005B46C File Offset: 0x0005966C
		public ControllerElementIdentifier GetButtonElementIdentifierById(int id)
		{
			int num = this.buttonCount;
			for (int i = 0; i < num; i++)
			{
				if (this.buttonElementIdentifierIds[i] == id)
				{
					return this.buttonElementIdentifiers_cache[i];
				}
			}
			return null;
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x0005B4A4 File Offset: 0x000596A4
		public ControllerElementIdentifier GetAxisElementIdentifierById(int id)
		{
			int num = this.axisCount;
			for (int i = 0; i < num; i++)
			{
				if (this.axisElementIdentifierIds[i] == id)
				{
					return this.axisElementIdentifiers_cache[i];
				}
			}
			return null;
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x0005B4DC File Offset: 0x000596DC
		public HardwareJoystickMap.CompoundElement GetAxis2DData(int index)
		{
			if (this.compoundElements == null)
			{
				return null;
			}
			int num = 0;
			for (int i = 0; i < this.compoundElements.Length; i++)
			{
				if (this.compoundElements[i] != null && this.compoundElements[i].type == CompoundControllerElementType.Axis2D)
				{
					if (num == index)
					{
						return this.compoundElements[i];
					}
					num++;
				}
			}
			return null;
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x0005B534 File Offset: 0x00059734
		public HardwareJoystickMap.CompoundElement GetHatData(int index)
		{
			if (this.compoundElements == null)
			{
				return null;
			}
			int num = 0;
			for (int i = 0; i < this.compoundElements.Length; i++)
			{
				if (this.compoundElements[i] != null && this.compoundElements[i].type == CompoundControllerElementType.Hat)
				{
					if (num == index)
					{
						return this.compoundElements[i];
					}
					num++;
				}
			}
			return null;
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x0001AE16 File Offset: 0x00019016
		public ControllerElementType GetElementType(int elementIdentifierId)
		{
			if (!this.elementIdentifiers.ContainsKey(elementIdentifierId))
			{
				return ControllerElementType.Button;
			}
			return this.elementIdentifiers[elementIdentifierId].elementType;
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x0005B590 File Offset: 0x00059790
		private int rGwrnRknPJcMeakvYAGXVNkdQQhN(ControllerElementIdentifier[] A_1, int A_2)
		{
			if (A_1 == null)
			{
				return -1;
			}
			int num = -1;
			for (int i = 0; i < A_1.Length; i++)
			{
				if (A_1[i].id == A_2)
				{
					num = i;
					break;
				}
			}
			return num;
		}

		// Token: 0x04000807 RID: 2055
		public readonly string controllerName;

		// Token: 0x04000808 RID: 2056
		public readonly HardwareControllerMapIdentifier hardwareMapIdentifier;

		// Token: 0x04000809 RID: 2057
		public readonly int customControllerSourceId;

		// Token: 0x0400080A RID: 2058
		public readonly ADictionary<int, ControllerElementIdentifier> elementIdentifiers;

		// Token: 0x0400080B RID: 2059
		public readonly ControllerElementIdentifier[] elementIdentifiers_cache;

		// Token: 0x0400080C RID: 2060
		public readonly ControllerElementIdentifier[] buttonElementIdentifiers_cache;

		// Token: 0x0400080D RID: 2061
		public readonly ControllerElementIdentifier[] axisElementIdentifiers_cache;

		// Token: 0x0400080E RID: 2062
		public readonly ControllerElementIdentifier[] axis2DElementIdentifiers_cache;

		// Token: 0x0400080F RID: 2063
		public readonly ControllerElementIdentifier[] hatElementIdentifiers_cache;

		// Token: 0x04000810 RID: 2064
		public readonly IList<ControllerElementIdentifier> elementIdentifiers_readOnly;

		// Token: 0x04000811 RID: 2065
		public readonly IList<ControllerElementIdentifier> buttonElementIdentifiers_readOnly;

		// Token: 0x04000812 RID: 2066
		public readonly IList<ControllerElementIdentifier> axisElementIdentifiers_readOnly;

		// Token: 0x04000813 RID: 2067
		public readonly IList<ControllerElementIdentifier> axis2DElementIdentifiers_readOnly;

		// Token: 0x04000814 RID: 2068
		public readonly IList<ControllerElementIdentifier> hatElementIdentifiers_readOnly;

		// Token: 0x04000815 RID: 2069
		public readonly int[] buttonElementIdentifierIds;

		// Token: 0x04000816 RID: 2070
		public readonly int[] axisElementIdentifierIds;

		// Token: 0x04000817 RID: 2071
		public readonly int[] axis2DElementIdentifierIds;

		// Token: 0x04000818 RID: 2072
		public readonly int[] hatElementIdentifierIds;

		// Token: 0x04000819 RID: 2073
		public readonly int elementIdentifierCount;

		// Token: 0x0400081A RID: 2074
		public readonly int axisCount;

		// Token: 0x0400081B RID: 2075
		public readonly int buttonCount;

		// Token: 0x0400081C RID: 2076
		public readonly int compoundElementCount;

		// Token: 0x0400081D RID: 2077
		public readonly int axis2DCount;

		// Token: 0x0400081E RID: 2078
		public readonly int hatCount;

		// Token: 0x0400081F RID: 2079
		public readonly JoystickType[] joystickTypes;

		// Token: 0x04000820 RID: 2080
		public readonly AxisCalibrationData[] hwAxisCalibrationData;

		// Token: 0x04000821 RID: 2081
		public readonly AxisRange[] hwAxisRanges;

		// Token: 0x04000822 RID: 2082
		public readonly HardwareAxisInfo[] hwAxisInfo;

		// Token: 0x04000823 RID: 2083
		public readonly HardwareButtonInfo[] hwButtonInfo;

		// Token: 0x04000824 RID: 2084
		public readonly HardwareJoystickMap.CompoundElement[] compoundElements;
	}
}
