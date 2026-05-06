using System;
using System.Collections.Generic;
using Rewired.Interfaces;
using Rewired.Utils;

namespace Rewired.Data.Mapping
{
	// Token: 0x020003AB RID: 939
	[Serializable]
	public sealed class ControllerMap_Editor
	{
		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06002525 RID: 9509 RVA: 0x000296F8 File Offset: 0x000278F8
		public IEnumerable<ActionElementMap> ActionElementMaps
		{
			get
			{
				if (this.actionElementMaps == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.actionElementMaps.Count; i = num + 1)
				{
					yield return this.actionElementMaps[i];
					num = i;
				}
				yield break;
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06002526 RID: 9510 RVA: 0x00029708 File Offset: 0x00027908
		public Guid hardwareGuid
		{
			get
			{
				return StringTools.ToGuid(this.hardwareGuidString);
			}
		}

		// Token: 0x06002527 RID: 9511 RVA: 0x00029715 File Offset: 0x00027915
		public ControllerMap_Editor()
		{
			this.actionElementMaps = new List<ActionElementMap>();
		}

		// Token: 0x06002528 RID: 9512 RVA: 0x0009E78C File Offset: 0x0009C98C
		public ControllerMap_Editor Clone()
		{
			ControllerMap_Editor controllerMap_Editor = new ControllerMap_Editor();
			controllerMap_Editor.id = this.id;
			controllerMap_Editor.categoryId = this.categoryId;
			controllerMap_Editor.layoutId = this.layoutId;
			controllerMap_Editor.name = this.name;
			controllerMap_Editor.hardwareGuidString = this.hardwareGuidString;
			controllerMap_Editor.customControllerUid = this.customControllerUid;
			if (this.actionElementMaps != null)
			{
				controllerMap_Editor.actionElementMaps = new List<ActionElementMap>();
				for (int i = 0; i < this.actionElementMaps.Count; i++)
				{
					controllerMap_Editor.actionElementMaps.Add(new ActionElementMap(this.actionElementMaps[i]));
				}
			}
			return controllerMap_Editor;
		}

		// Token: 0x06002529 RID: 9513 RVA: 0x00029728 File Offset: 0x00027928
		public ActionElementMap GetActionElementMap(int index)
		{
			if (index < 0 || index >= this.actionElementMaps.Count)
			{
				return null;
			}
			return this.actionElementMaps[index];
		}

		// Token: 0x0600252A RID: 9514 RVA: 0x0009E830 File Offset: 0x0009CA30
		internal JoystickMap lbWJihIUTUnACWmgrOmTlfRlIDIt(Func<int, bool> A_1, HardwareControllerMapIdentifier A_2, HardwareJoystickMap A_3, bool A_4)
		{
			JoystickMap joystickMap = new JoystickMap();
			this.xeIOoTvbnhNjqsHPsANDFAVheiZy(A_1, joystickMap, A_2, A_3, A_4);
			return joystickMap;
		}

		// Token: 0x0600252B RID: 9515 RVA: 0x0009E850 File Offset: 0x0009CA50
		internal KeyboardMap cgcgjyWqYCjljBOpGyVlDKJxxZTk(Func<int, bool> A_1)
		{
			KeyboardMap keyboardMap = new KeyboardMap();
			this.xeIOoTvbnhNjqsHPsANDFAVheiZy(A_1, keyboardMap, default(HardwareControllerMapIdentifier), null, false);
			return keyboardMap;
		}

		// Token: 0x0600252C RID: 9516 RVA: 0x0009E878 File Offset: 0x0009CA78
		internal MouseMap brwFZaHhKOvPkzrqGSDcERRsejLcA(Func<int, bool> A_1)
		{
			MouseMap mouseMap = new MouseMap();
			this.xeIOoTvbnhNjqsHPsANDFAVheiZy(A_1, mouseMap, default(HardwareControllerMapIdentifier), null, false);
			return mouseMap;
		}

		// Token: 0x0600252D RID: 9517 RVA: 0x0009E8A0 File Offset: 0x0009CAA0
		internal CustomControllerMap BujNBceDiQesjAqJFbgEKHRjiOKcb(Func<int, bool> A_1, CustomController_Editor A_2)
		{
			CustomControllerMap customControllerMap = new CustomControllerMap();
			this.cohMPmCkbTvwvJUzbjQLRyPLRcsl(A_1, InputSource.Custom, customControllerMap, A_2);
			return customControllerMap;
		}

		// Token: 0x0600252E RID: 9518 RVA: 0x0009E8C0 File Offset: 0x0009CAC0
		internal ControllerTemplateMap oxEktxtkEEEQGuvHEjCsPqLcBfuO()
		{
			if (!(ReInput.ZlFklowOMoxKqDAJhVsYIKdoYOAV(this.hardwareGuid) is IHardwareControllerTemplateMap_Internal))
			{
				return null;
			}
			ControllerTemplateMap controllerTemplateMap = new ControllerTemplateMap(this.hardwareGuid, this.categoryId, this.layoutId, this.id);
			int num = ((this.actionElementMaps != null) ? this.actionElementMaps.Count : 0);
			for (int i = 0; i < num; i++)
			{
				ActionElementMap actionElementMap = this.actionElementMaps[i];
				if (actionElementMap != null && InputTools.IsMappableType(actionElementMap._elementType))
				{
					ControllerTemplateActionElementMap controllerTemplateActionElementMap = ControllerTemplateActionElementMap.cAHKDQxRzrFTQhvTGuCoLfSLJeXq(actionElementMap);
					if (controllerTemplateActionElementMap != null)
					{
						controllerTemplateMap.CKARhTOaFelHmSmkgDunaMctpNZVA(controllerTemplateActionElementMap);
					}
				}
			}
			return controllerTemplateMap;
		}

		// Token: 0x0600252F RID: 9519 RVA: 0x0009E954 File Offset: 0x0009CB54
		private void xeIOoTvbnhNjqsHPsANDFAVheiZy(Func<int, bool> A_1, ControllerMap A_2, HardwareControllerMapIdentifier A_3, HardwareJoystickMap A_4, bool A_5)
		{
			A_2.sourceMapId = this.id;
			A_2.categoryId = this.categoryId;
			A_2.name = this.name;
			A_2.hardwareGuid = StringTools.ToGuid(this.hardwareGuidString);
			if (this.actionElementMaps == null)
			{
				return;
			}
			for (int i = 0; i < this.actionElementMaps.Count; i++)
			{
				if (A_1.Invoke(this.actionElementMaps[i].actionId))
				{
					ActionElementMap actionElementMap = new ActionElementMap(this.actionElementMaps[i]);
					if (A_4 != null)
					{
						ControllerElementIdentifier elementIdentifier = A_4.GetElementIdentifier(this.actionElementMaps[i].elementIdentifierId);
						if (elementIdentifier != null)
						{
							ControllerElementType effectiveElementIdentifierType = A_4.GetEffectiveElementIdentifierType(A_3, this.actionElementMaps[i].elementIdentifierId, A_5);
							ControllerElementType elementType = elementIdentifier.elementType;
							if (effectiveElementIdentifierType != this.actionElementMaps[i].elementType)
							{
								actionElementMap._elementType = effectiveElementIdentifierType;
								if (effectiveElementIdentifierType == ControllerElementType.Axis)
								{
									AxisRange axisRange;
									if (elementIdentifier.elementType == ControllerElementType.Button)
									{
										actionElementMap._axisRange = AxisRange.Positive;
									}
									else if (A_4.GetEffectiveAxisRange(A_3, this.actionElementMaps[i].elementIdentifierId, A_5, out axisRange))
									{
										actionElementMap._axisRange = axisRange;
									}
									else if (actionElementMap.axisContribution == Pole.Negative)
									{
										actionElementMap._axisRange = AxisRange.Negative;
									}
									else
									{
										actionElementMap._axisRange = AxisRange.Positive;
									}
									actionElementMap._invert = false;
								}
								else
								{
									if (effectiveElementIdentifierType != ControllerElementType.Button)
									{
										throw new NotImplementedException();
									}
									if (actionElementMap._axisRange == AxisRange.Full)
									{
										actionElementMap._axisContribution = (actionElementMap._invert ? Pole.Negative : Pole.Positive);
									}
									actionElementMap._invert = false;
									actionElementMap._axisRange = AxisRange.Full;
								}
							}
						}
					}
					A_2.keyVcwaaUbFEQGpgSepEkWTAQRXjA(actionElementMap);
				}
			}
		}

		// Token: 0x06002530 RID: 9520 RVA: 0x0009EAF4 File Offset: 0x0009CCF4
		private void cohMPmCkbTvwvJUzbjQLRyPLRcsl(Func<int, bool> A_1, InputSource A_2, CustomControllerMap A_3, CustomController_Editor A_4)
		{
			A_3.sourceMapId = this.id;
			A_3.categoryId = this.categoryId;
			A_3.name = this.name;
			A_3.sourceControllerId = this.customControllerUid;
			if (this.actionElementMaps == null)
			{
				return;
			}
			for (int i = 0; i < this.actionElementMaps.Count; i++)
			{
				if (A_1.Invoke(this.actionElementMaps[i].actionId))
				{
					ActionElementMap actionElementMap = new ActionElementMap(this.actionElementMaps[i]);
					if (A_4 != null)
					{
						ControllerElementIdentifier elementIdentifier = A_4.GetElementIdentifier(this.actionElementMaps[i].elementIdentifierId);
						if (elementIdentifier != null)
						{
							ControllerElementType effectiveElementIdentifierType = A_4.GetEffectiveElementIdentifierType(this.actionElementMaps[i].elementIdentifierId);
							ControllerElementType elementType = elementIdentifier.elementType;
							if (effectiveElementIdentifierType != this.actionElementMaps[i].elementType)
							{
								actionElementMap.elementType = effectiveElementIdentifierType;
								if (effectiveElementIdentifierType == ControllerElementType.Axis)
								{
									AxisRange axisRange;
									if (elementIdentifier.elementType == ControllerElementType.Button)
									{
										actionElementMap.axisRange = AxisRange.Positive;
									}
									else if (A_4.GetEffectiveAxisRange(this.actionElementMaps[i].elementIdentifierId, out axisRange))
									{
										actionElementMap.axisRange = axisRange;
									}
									else if (actionElementMap.axisContribution == Pole.Negative)
									{
										actionElementMap.axisRange = AxisRange.Negative;
									}
									else
									{
										actionElementMap.axisRange = AxisRange.Positive;
									}
									actionElementMap.invert = false;
								}
								else
								{
									if (effectiveElementIdentifierType != ControllerElementType.Button)
									{
										throw new NotImplementedException();
									}
									if (actionElementMap.axisRange == AxisRange.Full)
									{
										actionElementMap.axisContribution = (actionElementMap.invert ? Pole.Negative : Pole.Positive);
									}
									actionElementMap.invert = false;
									actionElementMap.axisRange = AxisRange.Full;
								}
							}
						}
					}
					A_3.keyVcwaaUbFEQGpgSepEkWTAQRXjA(actionElementMap);
				}
			}
		}

		// Token: 0x06002531 RID: 9521 RVA: 0x0009EC84 File Offset: 0x0009CE84
		public void CreateElementsFromHardwareMap(IHardwareControllerMap hardwareJoystickMap)
		{
			if (hardwareJoystickMap == null)
			{
				return;
			}
			int num = 0;
			foreach (IControllerElementIdentifierCommon_Internal controllerElementIdentifierCommon_Internal in (hardwareJoystickMap as IHardwareControllerMap_Internal).ElementIdentifiers)
			{
				if (InputTools.IsMappableControllerElementType(controllerElementIdentifierCommon_Internal.elementType))
				{
					ActionElementMap actionElementMap = new ActionElementMap(-1, HlJJhrOCNRZFbalBBztYxXocpltn.LBYuDfwiXVGXlSytTmsLapuaSgHr(controllerElementIdentifierCommon_Internal.elementType), controllerElementIdentifierCommon_Internal.id);
					this.actionElementMaps.Add(actionElementMap);
					num++;
				}
			}
		}

		// Token: 0x06002532 RID: 9522 RVA: 0x0009ED0C File Offset: 0x0009CF0C
		public void CreateElementsFromHardwareMap(CustomController_Editor customController)
		{
			if (customController == null)
			{
				return;
			}
			List<ActionElementMap> list = new List<ActionElementMap>();
			List<ActionElementMap> list2 = new List<ActionElementMap>();
			foreach (ControllerElementIdentifier controllerElementIdentifier in customController.ElementIdentifiers)
			{
				ActionElementMap actionElementMap = new ActionElementMap(-1, controllerElementIdentifier.elementType, controllerElementIdentifier.id);
				if (controllerElementIdentifier.elementType == ControllerElementType.Axis)
				{
					list2.Add(actionElementMap);
				}
				else
				{
					if (controllerElementIdentifier.elementType != ControllerElementType.Button)
					{
						throw new NotImplementedException();
					}
					list.Add(actionElementMap);
				}
			}
			for (int i = 0; i < list2.Count; i++)
			{
				this.actionElementMaps.Add(list2[i]);
			}
			for (int j = 0; j < list.Count; j++)
			{
				this.actionElementMaps.Add(list[j]);
			}
		}

		// Token: 0x06002533 RID: 9523 RVA: 0x0002974A File Offset: 0x0002794A
		public void AddActionElementMap()
		{
			this.actionElementMaps.Add(this.InzojxbmcNuEIaHdmcOWVXLjwWyH());
		}

		// Token: 0x06002534 RID: 9524 RVA: 0x0002975D File Offset: 0x0002795D
		public void InsertActionElementMap(int index)
		{
			if (index < 0 || index >= this.actionElementMaps.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.actionElementMaps.Insert(index, this.InzojxbmcNuEIaHdmcOWVXLjwWyH());
		}

		// Token: 0x06002535 RID: 9525 RVA: 0x0002978E File Offset: 0x0002798E
		public void DeleteActionElementMap(int index)
		{
			if (this.actionElementMaps == null || index < 0 || index >= this.actionElementMaps.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.actionElementMaps.RemoveAt(index);
		}

		// Token: 0x06002536 RID: 9526 RVA: 0x000297C1 File Offset: 0x000279C1
		public bool ReorderActionElementMap(int index, bool offsetDown, bool offsetNow)
		{
			return ListTools.OffsetAtIndex<ActionElementMap>(this.actionElementMaps, index, offsetDown, offsetNow);
		}

		// Token: 0x06002537 RID: 9527 RVA: 0x0009EDF4 File Offset: 0x0009CFF4
		public void DuplicateActionElementMap(int index)
		{
			if (this.actionElementMaps == null || index < 0 || index >= this.actionElementMaps.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			ActionElementMap actionElementMap = new ActionElementMap(this.actionElementMaps[index]);
			if (index == this.actionElementMaps.Count - 1)
			{
				this.actionElementMaps.Add(actionElementMap);
				return;
			}
			this.actionElementMaps.Insert(index + 1, actionElementMap);
		}

		// Token: 0x06002538 RID: 9528 RVA: 0x000297D1 File Offset: 0x000279D1
		private ActionElementMap InzojxbmcNuEIaHdmcOWVXLjwWyH()
		{
			return new ActionElementMap
			{
				elementType = ControllerElementType.Button
			};
		}

		// Token: 0x04001726 RID: 5926
		public int id;

		// Token: 0x04001727 RID: 5927
		public int categoryId;

		// Token: 0x04001728 RID: 5928
		public int layoutId;

		// Token: 0x04001729 RID: 5929
		public string name;

		// Token: 0x0400172A RID: 5930
		public string hardwareGuidString;

		// Token: 0x0400172B RID: 5931
		public int customControllerUid;

		// Token: 0x0400172C RID: 5932
		public List<ActionElementMap> actionElementMaps;
	}
}
