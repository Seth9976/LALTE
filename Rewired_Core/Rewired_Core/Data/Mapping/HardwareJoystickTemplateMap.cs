using System;
using System.Collections.Generic;
using Rewired.Interfaces;
using Rewired.Utils;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine;

namespace Rewired.Data.Mapping
{
	// Token: 0x02000393 RID: 915
	public sealed class HardwareJoystickTemplateMap : HardwareControllerTemplateMap, IHardwareControllerMap, IHardwareControllerTemplateMap, IHardwareControllerMap_Internal, IHardwareControllerTemplateMap_Internal
	{
		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x060024B8 RID: 9400 RVA: 0x00029449 File Offset: 0x00027649
		public override Guid Guid
		{
			get
			{
				return StringTools.ToGuid(this.templateGuid);
			}
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x060024B9 RID: 9401 RVA: 0x00029456 File Offset: 0x00027656
		public string ControllerName
		{
			get
			{
				return this.controllerName;
			}
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x060024BA RID: 9402 RVA: 0x0002945E File Offset: 0x0002765E
		public string ClassName
		{
			get
			{
				return this.className;
			}
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x060024BB RID: 9403 RVA: 0x00029466 File Offset: 0x00027666
		public IEnumerable<ControllerTemplateElementIdentifier> ElementIdentifiers
		{
			get
			{
				if (this.elementIdentifiers == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elementIdentifiers.Length; i = num + 1)
				{
					yield return this.elementIdentifiers[i];
					num = i;
				}
				yield break;
			}
		}

		// Token: 0x060024BC RID: 9404 RVA: 0x0009D8BC File Offset: 0x0009BABC
		[CustomObfuscation(rename = false)]
		public ControllerTemplateElementIdentifier GetElementIdentifier(int id)
		{
			int num = this.zGrLPIfUcrRlBSGBrlsgfXCwsniD(id);
			if (num < 0 || num >= this.elementIdentifiers.Length)
			{
				return null;
			}
			return this.elementIdentifiers[num];
		}

		// Token: 0x060024BD RID: 9405 RVA: 0x00029476 File Offset: 0x00027676
		[CustomObfuscation(rename = false)]
		public bool ContainsElementIdentifier(int id)
		{
			return this.zGrLPIfUcrRlBSGBrlsgfXCwsniD(id) >= 0;
		}

		// Token: 0x060024BE RID: 9406 RVA: 0x0009D8EC File Offset: 0x0009BAEC
		[CustomObfuscation(rename = false)]
		public string[] GetElementIdentifierNames()
		{
			int num = ((this.elementIdentifiers != null) ? this.elementIdentifiers.Length : 0);
			string[] array = new string[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = this.elementIdentifiers[i].name;
			}
			return array;
		}

		// Token: 0x060024BF RID: 9407 RVA: 0x0009D934 File Offset: 0x0009BB34
		[CustomObfuscation(rename = false)]
		public int[] GetElementIdentifierIds()
		{
			int num = ((this.elementIdentifiers != null) ? this.elementIdentifiers.Length : 0);
			int[] array = new int[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = this.elementIdentifiers[i].id;
			}
			return array;
		}

		// Token: 0x060024C0 RID: 9408 RVA: 0x0009D97C File Offset: 0x0009BB7C
		[CustomObfuscation(rename = false)]
		internal string[] GetElementIdentifierScriptingNames(bool useAlternate)
		{
			int num = ((this.elementIdentifiers != null) ? this.elementIdentifiers.Length : 0);
			string[] array = new string[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = (useAlternate ? this.elementIdentifiers[i].alternateScriptingName : this.elementIdentifiers[i].scriptingName);
			}
			return array;
		}

		// Token: 0x060024C1 RID: 9409 RVA: 0x0009D9D4 File Offset: 0x0009BBD4
		public int GetMappableElementIdentifierInfo(out string[] names, out int[] ids)
		{
			names = EmptyObjects<string>.array;
			ids = EmptyObjects<int>.array;
			int num = ((this.elementIdentifiers != null) ? this.elementIdentifiers.Length : 0);
			if (num == 0)
			{
				return 0;
			}
			List<ControllerTemplateElementIdentifier> list = new List<ControllerTemplateElementIdentifier>();
			for (int i = 0; i < num; i++)
			{
				if (this.elementIdentifiers[i] != null && InputTools.IsMappableType(this.elementIdentifiers[i].elementType))
				{
					list.Add(this.elementIdentifiers[i]);
				}
			}
			int count = list.Count;
			if (count == 0)
			{
				return 0;
			}
			names = new string[count];
			ids = new int[count];
			for (int j = 0; j < count; j++)
			{
				names[j] = list[j].name;
				ids[j] = list[j].id;
			}
			return count;
		}

		// Token: 0x060024C2 RID: 9410 RVA: 0x0009DA98 File Offset: 0x0009BC98
		public int GetNonMappableElementIdentifierInfo(out string[] names, out int[] ids)
		{
			names = EmptyObjects<string>.array;
			ids = EmptyObjects<int>.array;
			int num = ((this.elementIdentifiers != null) ? this.elementIdentifiers.Length : 0);
			if (num == 0)
			{
				return 0;
			}
			List<ControllerTemplateElementIdentifier> list = new List<ControllerTemplateElementIdentifier>();
			for (int i = 0; i < num; i++)
			{
				if (this.elementIdentifiers[i] != null && !InputTools.IsMappableType(this.elementIdentifiers[i].elementType))
				{
					list.Add(this.elementIdentifiers[i]);
				}
			}
			int count = list.Count;
			if (count == 0)
			{
				return 0;
			}
			names = new string[count];
			ids = new int[count];
			for (int j = 0; j < count; j++)
			{
				names[j] = list[j].name;
				ids[j] = list[j].id;
			}
			return count;
		}

		// Token: 0x060024C3 RID: 9411 RVA: 0x0009DB5C File Offset: 0x0009BD5C
		public string[] GetJoystickNames()
		{
			int num = ((this.joysticks != null) ? this.joysticks.Count : 0);
			string[] array = new string[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = this.joysticks[i].name;
			}
			return array;
		}

		// Token: 0x060024C4 RID: 9412 RVA: 0x0009DBA8 File Offset: 0x0009BDA8
		public int[] GetJoystickIds()
		{
			int num = ((this.joysticks != null) ? this.joysticks.Count : 0);
			int[] array = new int[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = this.joysticks[i].id;
			}
			return array;
		}

		// Token: 0x060024C5 RID: 9413 RVA: 0x0009DBF4 File Offset: 0x0009BDF4
		public Guid GetJoystickGuid(int joystickId)
		{
			if (this.joysticks == null)
			{
				return Guid.Empty;
			}
			for (int i = 0; i < this.joysticks.Count; i++)
			{
				if (this.joysticks[i].id == joystickId)
				{
					return StringTools.ToGuid(this.joysticks[i].joystickGuid);
				}
			}
			return Guid.Empty;
		}

		// Token: 0x060024C6 RID: 9414 RVA: 0x0009DC58 File Offset: 0x0009BE58
		public int GetJoystickId(Guid guid)
		{
			for (int i = 0; i < this.joysticks.Count; i++)
			{
				if (StringTools.ToGuid(this.joysticks[i].joystickGuid) == guid)
				{
					return this.joysticks[i].id;
				}
			}
			return -1;
		}

		// Token: 0x060024C7 RID: 9415 RVA: 0x0009DCAC File Offset: 0x0009BEAC
		public string GetJoystickFileGuidString(int joystickId)
		{
			if (this.joysticks == null)
			{
				return string.Empty;
			}
			for (int i = 0; i < this.joysticks.Count; i++)
			{
				if (this.joysticks[i].id == joystickId)
				{
					return this.joysticks[i].fileGuid;
				}
			}
			return string.Empty;
		}

		// Token: 0x060024C8 RID: 9416 RVA: 0x0009DD08 File Offset: 0x0009BF08
		internal bool EbYXbMGkLCuyKItzBJdMhrCGvcbr(ControllerMap_Editor A_1, HardwareJoystickMap A_2, Guid A_3, out string A_4)
		{
			if (A_1 == null)
			{
				A_4 = "Template Map was null.";
				return false;
			}
			A_1.hardwareGuidString = A_3.ToString();
			HardwareJoystickTemplateMap.Entry entry = this.GLZwhBvxtSPdPZNMQYPcpByWaHpC(A_3);
			if (entry == null)
			{
				string text = "Hardware guid not found in ControllerDataFiles: ";
				Guid guid = A_3;
				A_4 = text + guid.ToString() + "\nThis error should never happen. Please contact support.";
				return false;
			}
			List<ActionElementMap> actionElementMaps = A_1.actionElementMaps;
			using (TempListPool.TList<ActionElementMap> tlist = TempListPool.GetTList<ActionElementMap>())
			{
				List<ActionElementMap> list = tlist.list;
				using (TempListPool.TList<HardwareJoystickTemplateMap.ElementIdentifierMap> tlist2 = TempListPool.GetTList<HardwareJoystickTemplateMap.ElementIdentifierMap>())
				{
					List<HardwareJoystickTemplateMap.ElementIdentifierMap> list2 = tlist2.list;
					for (int i = 0; i < actionElementMaps.Count; i++)
					{
						list2.Clear();
						ActionElementMap actionElementMap = actionElementMaps[i];
						int elementIdentifierId = actionElementMap._elementIdentifierId;
						entry.GetElementIdentifierMaps(elementIdentifierId, list2);
						for (int j = 0; j < list2.Count; j++)
						{
							HardwareJoystickTemplateMap.ElementIdentifierMap elementIdentifierMap = list2[j];
							if (elementIdentifierMap != null && elementIdentifierMap.joystickId >= 0)
							{
								ActionElementMap actionElementMap2 = new ActionElementMap(actionElementMap);
								ActionElementMap actionElementMap3 = null;
								bool flag = false;
								int num = this.zGrLPIfUcrRlBSGBrlsgfXCwsniD(elementIdentifierId);
								if (num >= 0 && num < this.elementIdentifiers.Length)
								{
									ControllerElementIdentifier elementIdentifier = A_2.GetElementIdentifier(elementIdentifierMap.joystickId);
									ControllerTemplateElementIdentifier_Editor controllerTemplateElementIdentifier_Editor = this.elementIdentifiers[num];
									if (elementIdentifier != null && controllerTemplateElementIdentifier_Editor != null)
									{
										ControllerTemplateElementType effectiveElementType = controllerTemplateElementIdentifier_Editor.effectiveElementType;
										if (!HlJJhrOCNRZFbalBBztYxXocpltn.kDrsWkMmAXAdaUqGRIoDPUeKTcGO(effectiveElementType, elementIdentifier.elementType))
										{
											if (effectiveElementType == ControllerTemplateElementType.Axis && elementIdentifier.elementType == ControllerElementType.Button)
											{
												if (elementIdentifierMap.splitAxis)
												{
													if (actionElementMap2.axisType == AxisType.Normal && actionElementMap2._axisRange == AxisRange.Full)
													{
														actionElementMap3 = new ActionElementMap(actionElementMap2);
														actionElementMap3._elementType = ControllerElementType.Button;
														actionElementMap3._elementIdentifierId = elementIdentifierMap.joystickId2;
														if (actionElementMap2._invert)
														{
															actionElementMap2._axisContribution = Pole.Negative;
															actionElementMap3._axisContribution = Pole.Positive;
														}
														else
														{
															actionElementMap2._axisContribution = Pole.Positive;
															actionElementMap3._axisContribution = Pole.Negative;
														}
													}
													else if (actionElementMap2.axisType == AxisType.Split)
													{
														if (actionElementMap2._axisRange == AxisRange.Positive)
														{
															actionElementMap2._elementIdentifierId = elementIdentifierMap.joystickId;
														}
														else if (actionElementMap2._axisRange == AxisRange.Negative)
														{
															actionElementMap2._elementIdentifierId = elementIdentifierMap.joystickId2;
														}
														flag = true;
													}
												}
												actionElementMap2._elementType = ControllerElementType.Button;
											}
											else
											{
												if (effectiveElementType != ControllerTemplateElementType.Button || elementIdentifier.elementType != ControllerElementType.Axis)
												{
													throw new NotImplementedException();
												}
												actionElementMap2._axisRange = AxisRange.Positive;
												actionElementMap2._elementType = ControllerElementType.Axis;
											}
										}
									}
								}
								if (!flag)
								{
									actionElementMap2._elementIdentifierId = elementIdentifierMap.joystickId;
								}
								list.Add(actionElementMap2);
								if (actionElementMap3 != null)
								{
									list.Add(actionElementMap3);
								}
							}
						}
					}
				}
				actionElementMaps.Clear();
				ListTools.CopyTo<ActionElementMap>(list, actionElementMaps);
			}
			A_4 = null;
			return true;
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x0009DFF0 File Offset: 0x0009C1F0
		internal ControllerTemplateElementIdentifier CCakpVJedwVGIIwSvEEXhfPTTSgF(Guid A_1, int A_2)
		{
			if (A_1 == Guid.Empty || A_2 < 0)
			{
				return null;
			}
			if (this.joysticks == null)
			{
				return null;
			}
			int num = -1;
			for (int i = 0; i < this.joysticks.Count; i++)
			{
				if (this.joysticks[i] != null && this.joysticks[i].JoystickGuid == A_1)
				{
					num = i;
					break;
				}
			}
			if (num < 0)
			{
				return null;
			}
			HardwareJoystickTemplateMap.Entry entry = this.joysticks[num];
			if (entry == null)
			{
				return null;
			}
			int templateElementId = entry.GetTemplateElementId(A_2);
			if (templateElementId < 0)
			{
				return null;
			}
			return this.GetElementIdentifier(templateElementId);
		}

		// Token: 0x060024CA RID: 9418 RVA: 0x00029485 File Offset: 0x00027685
		[CustomObfuscation(rename = false)]
		internal HardwareJoystickTemplateMap.SpecialElementEntry[] GetSpecialElementsOrig()
		{
			return this.specialElements;
		}

		// Token: 0x060024CB RID: 9419 RVA: 0x0009E08C File Offset: 0x0009C28C
		private HardwareJoystickTemplateMap.Entry GLZwhBvxtSPdPZNMQYPcpByWaHpC(Guid A_1)
		{
			if (this.joysticks == null)
			{
				return null;
			}
			for (int i = 0; i < this.joysticks.Count; i++)
			{
				if (this.joysticks[i].JoystickGuid == A_1)
				{
					return this.joysticks[i];
				}
			}
			return null;
		}

		// Token: 0x060024CC RID: 9420 RVA: 0x0009E0E0 File Offset: 0x0009C2E0
		private int zGrLPIfUcrRlBSGBrlsgfXCwsniD(int A_1)
		{
			if (this.elementIdentifiers == null)
			{
				return -1;
			}
			for (int i = 0; i < this.elementIdentifiers.Length; i++)
			{
				if (this.elementIdentifiers[i].id == A_1)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x060024CD RID: 9421 RVA: 0x0002948D File Offset: 0x0002768D
		IEnumerable<IControllerElementIdentifierCommon_Internal> IHardwareControllerMap_Internal.ElementIdentifiers
		{
			get
			{
				if (this.elementIdentifiers == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elementIdentifiers.Length; i = num + 1)
				{
					yield return this.elementIdentifiers[i];
					num = i;
				}
				yield break;
			}
		}

		// Token: 0x060024CE RID: 9422 RVA: 0x0002949D File Offset: 0x0002769D
		IControllerElementIdentifierCommon_Internal IHardwareControllerMap_Internal.GetElementIdentifier(int id)
		{
			return this.GetElementIdentifier(id);
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x060024CF RID: 9423 RVA: 0x00029456 File Offset: 0x00027656
		string IHardwareControllerTemplateMap_Internal.name
		{
			get
			{
				return this.controllerName;
			}
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x060024D0 RID: 9424 RVA: 0x000294A6 File Offset: 0x000276A6
		Guid IHardwareControllerTemplateMap_Internal.typeGuid
		{
			get
			{
				return this.Guid;
			}
		}

		// Token: 0x060024D1 RID: 9425 RVA: 0x000294AE File Offset: 0x000276AE
		int IHardwareControllerTemplateMap_Internal.GetElementIdentifierCount()
		{
			if (this.elementIdentifiers == null)
			{
				return 0;
			}
			return this.elementIdentifiers.Length;
		}

		// Token: 0x060024D2 RID: 9426 RVA: 0x000294C2 File Offset: 0x000276C2
		IControllerTemplateElementIdentifier IHardwareControllerTemplateMap_Internal.GetTemplateElementIdentifier(int index)
		{
			if (this.elementIdentifiers == null)
			{
				return null;
			}
			return this.elementIdentifiers[index];
		}

		// Token: 0x060024D3 RID: 9427 RVA: 0x0002949D File Offset: 0x0002769D
		IControllerTemplateElementIdentifier IHardwareControllerTemplateMap_Internal.GetTemplateElementIdentifierById(int elementIdentifierId)
		{
			return this.GetElementIdentifier(elementIdentifierId);
		}

		// Token: 0x060024D4 RID: 9428 RVA: 0x0009E120 File Offset: 0x0009C320
		IControllerTemplateMapSpecialElement_Internal IHardwareControllerTemplateMap_Internal.GetSpecialTemplateElementByElementIdentifierId(int id)
		{
			if (this.specialElements == null)
			{
				return null;
			}
			for (int i = 0; i < this.specialElements.Length; i++)
			{
				if (this.specialElements[i] != null && this.specialElements[i].elementIdentifierId == id)
				{
					return this.specialElements[i];
				}
			}
			return null;
		}

		// Token: 0x060024D5 RID: 9429 RVA: 0x0009E170 File Offset: 0x0009C370
		AcszYJLHudCLBOTuawADctnNnqw IHardwareControllerTemplateMap_Internal.GetAxisTarget(Controller controller, int elementIdentifierId)
		{
			ControllerTemplateElementIdentifier elementIdentifier = this.GetElementIdentifier(elementIdentifierId);
			if (elementIdentifier == null)
			{
				return null;
			}
			if (elementIdentifier.elementType != ControllerTemplateElementType.Axis)
			{
				return null;
			}
			if (controller == null)
			{
				return null;
			}
			HardwareJoystickTemplateMap.Entry entry = this.GLZwhBvxtSPdPZNMQYPcpByWaHpC(controller.uWTHzqvHitNGSXrSNRJmKzfnpnfX);
			if (entry == null)
			{
				return null;
			}
			List<HardwareJoystickTemplateMap.ElementIdentifierMap> elementIdentifierMappings = entry.elementIdentifierMappings;
			if (elementIdentifierMappings == null)
			{
				return null;
			}
			int count = elementIdentifierMappings.Count;
			int i = 0;
			while (i < count)
			{
				HardwareJoystickTemplateMap.ElementIdentifierMap elementIdentifierMap = elementIdentifierMappings[i];
				if (elementIdentifierMap != null && elementIdentifierMap.templateId == elementIdentifierId)
				{
					if (elementIdentifierMap.splitAxis)
					{
						return new AcszYJLHudCLBOTuawADctnNnqw(ControllerTemplateElementType.Axis, true, new lmkdoADpBIptybpFoZYnzosbkFuL(controller, -1, AxisRange.Full), new lmkdoADpBIptybpFoZYnzosbkFuL(controller, elementIdentifierMap.joystickId, AxisRange.Positive), new lmkdoADpBIptybpFoZYnzosbkFuL(controller, elementIdentifierMap.joystickId2, AxisRange.Positive));
					}
					return new AcszYJLHudCLBOTuawADctnNnqw(ControllerTemplateElementType.Axis, false, new lmkdoADpBIptybpFoZYnzosbkFuL(controller, elementIdentifierMap.joystickId, AxisRange.Full), new lmkdoADpBIptybpFoZYnzosbkFuL(controller, -1, AxisRange.Positive), new lmkdoADpBIptybpFoZYnzosbkFuL(controller, -1, AxisRange.Positive));
				}
				else
				{
					i++;
				}
			}
			return null;
		}

		// Token: 0x060024D6 RID: 9430 RVA: 0x0009E244 File Offset: 0x0009C444
		AcszYJLHudCLBOTuawADctnNnqw IHardwareControllerTemplateMap_Internal.GetButtonTarget(Controller controller, int elementIdentifierId)
		{
			ControllerTemplateElementIdentifier elementIdentifier = this.GetElementIdentifier(elementIdentifierId);
			if (elementIdentifier == null)
			{
				return null;
			}
			if (elementIdentifier.elementType != ControllerTemplateElementType.Button)
			{
				return null;
			}
			if (controller == null)
			{
				return null;
			}
			HardwareJoystickTemplateMap.Entry entry = this.GLZwhBvxtSPdPZNMQYPcpByWaHpC(controller.uWTHzqvHitNGSXrSNRJmKzfnpnfX);
			if (entry == null)
			{
				return null;
			}
			List<HardwareJoystickTemplateMap.ElementIdentifierMap> elementIdentifierMappings = entry.elementIdentifierMappings;
			if (elementIdentifierMappings == null)
			{
				return null;
			}
			int count = elementIdentifierMappings.Count;
			for (int i = 0; i < count; i++)
			{
				HardwareJoystickTemplateMap.ElementIdentifierMap elementIdentifierMap = elementIdentifierMappings[i];
				if (elementIdentifierMap != null && elementIdentifierMap.templateId == elementIdentifierId)
				{
					return new AcszYJLHudCLBOTuawADctnNnqw(ControllerTemplateElementType.Button, false, new lmkdoADpBIptybpFoZYnzosbkFuL(controller, elementIdentifierMap.joystickId, AxisRange.Full), new lmkdoADpBIptybpFoZYnzosbkFuL(controller, -1, AxisRange.Positive), new lmkdoADpBIptybpFoZYnzosbkFuL(controller, -1, AxisRange.Positive));
				}
			}
			return null;
		}

		// Token: 0x040016D2 RID: 5842
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private string controllerName;

		// Token: 0x040016D3 RID: 5843
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private string description;

		// Token: 0x040016D4 RID: 5844
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private string templateGuid;

		// Token: 0x040016D5 RID: 5845
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private string className;

		// Token: 0x040016D6 RID: 5846
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private ControllerTemplateElementIdentifier_Editor[] elementIdentifiers;

		// Token: 0x040016D7 RID: 5847
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private List<HardwareJoystickTemplateMap.Entry> joysticks;

		// Token: 0x040016D8 RID: 5848
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickTemplateMap.SpecialElementEntry[] specialElements = new HardwareJoystickTemplateMap.SpecialElementEntry[0];

		// Token: 0x040016D9 RID: 5849
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private int elementIdentifierIdCounter;

		// Token: 0x040016DA RID: 5850
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private int joystickIdCounter;

		// Token: 0x02000394 RID: 916
		[Serializable]
		public sealed class Entry
		{
			// Token: 0x17000824 RID: 2084
			// (get) Token: 0x060024D8 RID: 9432 RVA: 0x0009E2E4 File Offset: 0x0009C4E4
			public Guid JoystickGuid
			{
				get
				{
					Guid guid;
					try
					{
						guid = new Guid(this.joystickGuid);
					}
					catch
					{
						Logger.LogWarning("Error converting string to Guid due to invalid characters or bad Guid string format. Guid string = \"" + this.joystickGuid + "\"");
						guid = Guid.Empty;
					}
					return guid;
				}
			}

			// Token: 0x060024D9 RID: 9433 RVA: 0x0009E334 File Offset: 0x0009C534
			public int GetJoystickElementId(int templateElementId)
			{
				if (this.elementIdentifierMappings == null)
				{
					return -1;
				}
				for (int i = 0; i < this.elementIdentifierMappings.Count; i++)
				{
					if (this.elementIdentifierMappings[i].templateId == templateElementId)
					{
						return this.elementIdentifierMappings[i].joystickId;
					}
				}
				return -1;
			}

			// Token: 0x060024DA RID: 9434 RVA: 0x0009E388 File Offset: 0x0009C588
			public int GetTemplateElementId(int joystickElementId)
			{
				if (this.elementIdentifierMappings == null)
				{
					return -1;
				}
				for (int i = 0; i < this.elementIdentifierMappings.Count; i++)
				{
					if (this.elementIdentifierMappings[i].joystickId == joystickElementId)
					{
						return this.elementIdentifierMappings[i].templateId;
					}
				}
				return -1;
			}

			// Token: 0x060024DB RID: 9435 RVA: 0x0009E3DC File Offset: 0x0009C5DC
			public HardwareJoystickTemplateMap.ElementIdentifierMap GetElementIdentifierMap(int templateId)
			{
				if (this.elementIdentifierMappings == null)
				{
					return null;
				}
				for (int i = 0; i < this.elementIdentifierMappings.Count; i++)
				{
					if (this.elementIdentifierMappings[i].templateId == templateId)
					{
						return this.elementIdentifierMappings[i];
					}
				}
				return null;
			}

			// Token: 0x060024DC RID: 9436 RVA: 0x0009E42C File Offset: 0x0009C62C
			public void GetElementIdentifierMaps(int templateId, List<HardwareJoystickTemplateMap.ElementIdentifierMap> results)
			{
				if (results == null)
				{
					return;
				}
				if (this.elementIdentifierMappings == null)
				{
					return;
				}
				for (int i = 0; i < this.elementIdentifierMappings.Count; i++)
				{
					if (this.elementIdentifierMappings[i].templateId == templateId)
					{
						results.Add(this.elementIdentifierMappings[i]);
					}
				}
			}

			// Token: 0x040016DB RID: 5851
			public int id;

			// Token: 0x040016DC RID: 5852
			public string name;

			// Token: 0x040016DD RID: 5853
			public string joystickGuid;

			// Token: 0x040016DE RID: 5854
			public string fileGuid;

			// Token: 0x040016DF RID: 5855
			public List<HardwareJoystickTemplateMap.ElementIdentifierMap> elementIdentifierMappings;
		}

		// Token: 0x02000395 RID: 917
		[Serializable]
		public sealed class ElementIdentifierMap
		{
			// Token: 0x040016E0 RID: 5856
			public int templateId;

			// Token: 0x040016E1 RID: 5857
			public int joystickId;

			// Token: 0x040016E2 RID: 5858
			public int joystickId2;

			// Token: 0x040016E3 RID: 5859
			public bool splitAxis;
		}

		// Token: 0x02000396 RID: 918
		[Serializable]
		public sealed class SpecialElementEntry : IControllerTemplateMapSpecialElement_Internal
		{
			// Token: 0x060024DF RID: 9439 RVA: 0x0009E484 File Offset: 0x0009C684
			T IControllerTemplateMapSpecialElement_Internal.GetMapping<T>()
			{
				T t;
				JsonParser.TryFromJson<T>(this.data, out t);
				return t;
			}

			// Token: 0x040016E4 RID: 5860
			public int elementIdentifierId = -1;

			// Token: 0x040016E5 RID: 5861
			public string data;
		}
	}
}
