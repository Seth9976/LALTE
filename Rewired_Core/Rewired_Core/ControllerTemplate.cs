using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Rewired.Data.Mapping;
using Rewired.Interfaces;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000062 RID: 98
	public abstract class ControllerTemplate : IControllerTemplate
	{
		// Token: 0x06000491 RID: 1169 RVA: 0x00014FF6 File Offset: 0x000131F6
		protected ControllerTemplate(object A_1)
			: this((ControllerTemplate.fChechaAhpLnDyPvmmtssssNvtkc)A_1)
		{
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x000425F8 File Offset: 0x000407F8
		private ControllerTemplate(ControllerTemplate.fChechaAhpLnDyPvmmtssssNvtkc A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("initializer");
			}
			if (A_1.RSWmlfbhZHOlNoAFouVXPmljbOsJA == null)
			{
				throw new ArgumentNullException("initializer.controller");
			}
			if (A_1.OzwFkJJHmuZMkmkSgBoAjtNflwCSA == null)
			{
				throw new ArgumentNullException("initializer.templateMap");
			}
			this.TJBlqEMqdAobgIXGnGqmmgxkkdye = ReInput.id;
			this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb = A_1.RSWmlfbhZHOlNoAFouVXPmljbOsJA;
			IHardwareControllerTemplateMap_Internal ozwFkJJHmuZMkmkSgBoAjtNflwCSA = A_1.OzwFkJJHmuZMkmkSgBoAjtNflwCSA;
			this.cThpMIMwABeOIHYQbsAbNnnwbFLm = ozwFkJJHmuZMkmkSgBoAjtNflwCSA.name;
			this.TWqXvOlluDTvpfkeyYIjnJueVjrN = ozwFkJJHmuZMkmkSgBoAjtNflwCSA.typeGuid;
			int elementIdentifierCount = ozwFkJJHmuZMkmkSgBoAjtNflwCSA.GetElementIdentifierCount();
			ADictionary<int, IControllerTemplateElement> adictionary = new ADictionary<int, IControllerTemplateElement>();
			List<IControllerTemplateElement> list = new List<IControllerTemplateElement>();
			List<IControllerTemplateAxis> list2 = new List<IControllerTemplateAxis>();
			List<IControllerTemplateButton> list3 = new List<IControllerTemplateButton>();
			List<IControllerTemplateElement> list4 = new List<IControllerTemplateElement>();
			for (int i = 0; i < elementIdentifierCount; i++)
			{
				IControllerTemplateElementIdentifier templateElementIdentifier = ozwFkJJHmuZMkmkSgBoAjtNflwCSA.GetTemplateElementIdentifier(i);
				if (templateElementIdentifier != null && InputTools.IsMappableType(templateElementIdentifier.elementType))
				{
					ControllerTemplateElementType elementType = templateElementIdentifier.elementType;
					if (elementType != ControllerTemplateElementType.Axis)
					{
						if (elementType != ControllerTemplateElementType.Button)
						{
							throw new NotImplementedException();
						}
						AcszYJLHudCLBOTuawADctnNnqw acszYJLHudCLBOTuawADctnNnqw = ozwFkJJHmuZMkmkSgBoAjtNflwCSA.GetButtonTarget(this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb, templateElementIdentifier.id) ?? AcszYJLHudCLBOTuawADctnNnqw.oCqyOkBMTjujaNPunypvaiOHpJWL(ControllerTemplateElementType.Button);
						ControllerTemplate.yLzChzfDkvWQGQZSIggffyEZatHuA yLzChzfDkvWQGQZSIggffyEZatHuA = new ControllerTemplate.yLzChzfDkvWQGQZSIggffyEZatHuA(this, templateElementIdentifier.id, templateElementIdentifier.name, templateElementIdentifier.name, templateElementIdentifier.name + " -", acszYJLHudCLBOTuawADctnNnqw, ControllerTemplate.VuJSMASaubWYBDwloQmzPhcxardK(this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb, acszYJLHudCLBOTuawADctnNnqw));
						list3.Add(yLzChzfDkvWQGQZSIggffyEZatHuA);
					}
					else
					{
						AcszYJLHudCLBOTuawADctnNnqw acszYJLHudCLBOTuawADctnNnqw2 = ozwFkJJHmuZMkmkSgBoAjtNflwCSA.GetAxisTarget(this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb, templateElementIdentifier.id) ?? AcszYJLHudCLBOTuawADctnNnqw.oCqyOkBMTjujaNPunypvaiOHpJWL(ControllerTemplateElementType.Axis);
						ControllerTemplate.LEXGwaUXPrbbVAjKBpkRNtUKuSQU lexgwaUXPrbbVAjKBpkRNtUKuSQU = new ControllerTemplate.LEXGwaUXPrbbVAjKBpkRNtUKuSQU(this, templateElementIdentifier.id, templateElementIdentifier.name, (!string.IsNullOrEmpty(templateElementIdentifier.positiveName)) ? templateElementIdentifier.positiveName : (templateElementIdentifier.name + " +"), (!string.IsNullOrEmpty(templateElementIdentifier.negativeName)) ? templateElementIdentifier.negativeName : (templateElementIdentifier.name + " -"), acszYJLHudCLBOTuawADctnNnqw2, ControllerTemplate.VuJSMASaubWYBDwloQmzPhcxardK(this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb, acszYJLHudCLBOTuawADctnNnqw2));
						list2.Add(lexgwaUXPrbbVAjKBpkRNtUKuSQU);
					}
				}
			}
			for (int j = 0; j < list2.Count; j++)
			{
				list.Add(list2[j]);
			}
			for (int k = 0; k < list3.Count; k++)
			{
				list.Add(list3[k]);
			}
			for (int l = 0; l < list.Count; l++)
			{
				adictionary.Add(list[l].id, list[l]);
			}
			for (int m = 0; m < elementIdentifierCount; m++)
			{
				IControllerTemplateElementIdentifier templateElementIdentifier2 = ozwFkJJHmuZMkmkSgBoAjtNflwCSA.GetTemplateElementIdentifier(m);
				if (templateElementIdentifier2 != null && !InputTools.IsMappableType(templateElementIdentifier2.elementType))
				{
					IControllerTemplateMapSpecialElement_Internal specialTemplateElementByElementIdentifierId = ozwFkJJHmuZMkmkSgBoAjtNflwCSA.GetSpecialTemplateElementByElementIdentifierId(templateElementIdentifier2.id);
					ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf wJQniIydxwsaPGNLOfYXKQPjrBuf;
					switch (templateElementIdentifier2.elementType)
					{
					case ControllerTemplateElementType.ThumbStick:
					{
						if (specialTemplateElementByElementIdentifierId == null)
						{
							Logger.LogError(templateElementIdentifier2.elementType.ToString() + " element missing for Element Identifier Id " + templateElementIdentifier2.id.ToString());
						}
						ControllerTemplateThumbStickMapping mapping = specialTemplateElementByElementIdentifierId.GetMapping<ControllerTemplateThumbStickMapping>();
						wJQniIydxwsaPGNLOfYXKQPjrBuf = new ControllerTemplate.XVRzmLVfgcCopJfTUjhbCnnNgIed(this, templateElementIdentifier2.id, templateElementIdentifier2.name, (mapping != null) ? ControllerTemplate.MQhyisvYuMLnwKbfXQDkveFvbvYz(this, adictionary, mapping.eid_axisX) : ControllerTemplate.LEXGwaUXPrbbVAjKBpkRNtUKuSQU.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping != null) ? ControllerTemplate.MQhyisvYuMLnwKbfXQDkveFvbvYz(this, adictionary, mapping.eid_axisY) : ControllerTemplate.LEXGwaUXPrbbVAjKBpkRNtUKuSQU.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping != null) ? ControllerTemplate.zGwDmtaXxZbcLfHBruumaeCulPbnA(this, adictionary, mapping.eid_button) : ControllerTemplate.yLzChzfDkvWQGQZSIggffyEZatHuA.oCqyOkBMTjujaNPunypvaiOHpJWL(this));
						break;
					}
					case (ControllerTemplateElementType)3:
						goto IL_085A;
					case ControllerTemplateElementType.DPad:
					{
						if (specialTemplateElementByElementIdentifierId == null)
						{
							Logger.LogError(templateElementIdentifier2.elementType.ToString() + " element missing for Element Identifier Id " + templateElementIdentifier2.id.ToString());
						}
						ControllerTemplateDPadMapping mapping2 = specialTemplateElementByElementIdentifierId.GetMapping<ControllerTemplateDPadMapping>();
						wJQniIydxwsaPGNLOfYXKQPjrBuf = new ControllerTemplate.rgabUdaQzhHKUPWoVOqGRdgyEeRA(this, templateElementIdentifier2.id, templateElementIdentifier2.name, (mapping2 != null) ? ControllerTemplate.zGwDmtaXxZbcLfHBruumaeCulPbnA(this, adictionary, mapping2.eid_up) : ControllerTemplate.yLzChzfDkvWQGQZSIggffyEZatHuA.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping2 != null) ? ControllerTemplate.zGwDmtaXxZbcLfHBruumaeCulPbnA(this, adictionary, mapping2.eid_right) : ControllerTemplate.yLzChzfDkvWQGQZSIggffyEZatHuA.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping2 != null) ? ControllerTemplate.zGwDmtaXxZbcLfHBruumaeCulPbnA(this, adictionary, mapping2.eid_down) : ControllerTemplate.yLzChzfDkvWQGQZSIggffyEZatHuA.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping2 != null) ? ControllerTemplate.zGwDmtaXxZbcLfHBruumaeCulPbnA(this, adictionary, mapping2.eid_left) : ControllerTemplate.yLzChzfDkvWQGQZSIggffyEZatHuA.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping2 != null) ? ControllerTemplate.zGwDmtaXxZbcLfHBruumaeCulPbnA(this, adictionary, mapping2.eid_press) : ControllerTemplate.yLzChzfDkvWQGQZSIggffyEZatHuA.oCqyOkBMTjujaNPunypvaiOHpJWL(this));
						break;
					}
					case ControllerTemplateElementType.Stick:
					{
						if (specialTemplateElementByElementIdentifierId == null)
						{
							Logger.LogError(templateElementIdentifier2.elementType.ToString() + " element missing for Element Identifier Id " + templateElementIdentifier2.id.ToString());
						}
						ControllerTemplateStickMapping mapping3 = specialTemplateElementByElementIdentifierId.GetMapping<ControllerTemplateStickMapping>();
						wJQniIydxwsaPGNLOfYXKQPjrBuf = new ControllerTemplate.WncLMttdKBZeVotUboYwXdYUghXM(this, templateElementIdentifier2.id, templateElementIdentifier2.name, (mapping3 != null) ? ControllerTemplate.MQhyisvYuMLnwKbfXQDkveFvbvYz(this, adictionary, mapping3.eid_axisX) : ControllerTemplate.LEXGwaUXPrbbVAjKBpkRNtUKuSQU.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping3 != null) ? ControllerTemplate.MQhyisvYuMLnwKbfXQDkveFvbvYz(this, adictionary, mapping3.eid_axisY) : ControllerTemplate.LEXGwaUXPrbbVAjKBpkRNtUKuSQU.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping3 != null) ? ControllerTemplate.MQhyisvYuMLnwKbfXQDkveFvbvYz(this, adictionary, mapping3.eid_axisZ) : ControllerTemplate.LEXGwaUXPrbbVAjKBpkRNtUKuSQU.oCqyOkBMTjujaNPunypvaiOHpJWL(this));
						break;
					}
					case ControllerTemplateElementType.Throttle:
					{
						if (specialTemplateElementByElementIdentifierId == null)
						{
							Logger.LogError(templateElementIdentifier2.elementType.ToString() + " element missing for Element Identifier Id " + templateElementIdentifier2.id.ToString());
						}
						ControllerTemplateThrottleMapping mapping4 = specialTemplateElementByElementIdentifierId.GetMapping<ControllerTemplateThrottleMapping>();
						wJQniIydxwsaPGNLOfYXKQPjrBuf = new ControllerTemplate.iuGHsynPgnXcnztoGBqtCYusOnKN(this, templateElementIdentifier2.id, templateElementIdentifier2.name, (mapping4 != null) ? ControllerTemplate.MQhyisvYuMLnwKbfXQDkveFvbvYz(this, adictionary, mapping4.eid_axis) : ControllerTemplate.LEXGwaUXPrbbVAjKBpkRNtUKuSQU.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping4 != null) ? ControllerTemplate.zGwDmtaXxZbcLfHBruumaeCulPbnA(this, adictionary, mapping4.eid_minDetent) : ControllerTemplate.yLzChzfDkvWQGQZSIggffyEZatHuA.oCqyOkBMTjujaNPunypvaiOHpJWL(this));
						break;
					}
					case ControllerTemplateElementType.Hat:
					{
						if (specialTemplateElementByElementIdentifierId == null)
						{
							Logger.LogError(templateElementIdentifier2.elementType.ToString() + " element missing for Element Identifier Id " + templateElementIdentifier2.id.ToString());
						}
						ControllerTemplateHatMapping mapping5 = specialTemplateElementByElementIdentifierId.GetMapping<ControllerTemplateHatMapping>();
						wJQniIydxwsaPGNLOfYXKQPjrBuf = new ControllerTemplate.BQoaggdKaNPvudGWCJNWacctbZmcB(this, templateElementIdentifier2.id, templateElementIdentifier2.name, (mapping5 != null) ? ControllerTemplate.zGwDmtaXxZbcLfHBruumaeCulPbnA(this, adictionary, mapping5.eid_up) : ControllerTemplate.yLzChzfDkvWQGQZSIggffyEZatHuA.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping5 != null) ? ControllerTemplate.zGwDmtaXxZbcLfHBruumaeCulPbnA(this, adictionary, mapping5.eid_upRight) : ControllerTemplate.yLzChzfDkvWQGQZSIggffyEZatHuA.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping5 != null) ? ControllerTemplate.zGwDmtaXxZbcLfHBruumaeCulPbnA(this, adictionary, mapping5.eid_right) : ControllerTemplate.yLzChzfDkvWQGQZSIggffyEZatHuA.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping5 != null) ? ControllerTemplate.zGwDmtaXxZbcLfHBruumaeCulPbnA(this, adictionary, mapping5.eid_downRight) : ControllerTemplate.yLzChzfDkvWQGQZSIggffyEZatHuA.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping5 != null) ? ControllerTemplate.zGwDmtaXxZbcLfHBruumaeCulPbnA(this, adictionary, mapping5.eid_down) : ControllerTemplate.yLzChzfDkvWQGQZSIggffyEZatHuA.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping5 != null) ? ControllerTemplate.zGwDmtaXxZbcLfHBruumaeCulPbnA(this, adictionary, mapping5.eid_downLeft) : ControllerTemplate.yLzChzfDkvWQGQZSIggffyEZatHuA.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping5 != null) ? ControllerTemplate.zGwDmtaXxZbcLfHBruumaeCulPbnA(this, adictionary, mapping5.eid_left) : ControllerTemplate.yLzChzfDkvWQGQZSIggffyEZatHuA.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping5 != null) ? ControllerTemplate.zGwDmtaXxZbcLfHBruumaeCulPbnA(this, adictionary, mapping5.eid_upLeft) : ControllerTemplate.yLzChzfDkvWQGQZSIggffyEZatHuA.oCqyOkBMTjujaNPunypvaiOHpJWL(this));
						break;
					}
					case ControllerTemplateElementType.Yoke:
					{
						if (specialTemplateElementByElementIdentifierId == null)
						{
							Logger.LogError(templateElementIdentifier2.elementType.ToString() + " element missing for Element Identifier Id " + templateElementIdentifier2.id.ToString());
						}
						ControllerTemplateYokeMapping mapping6 = specialTemplateElementByElementIdentifierId.GetMapping<ControllerTemplateYokeMapping>();
						wJQniIydxwsaPGNLOfYXKQPjrBuf = new ControllerTemplate.FbdFzTMRNKGufsvMiKeQSzzhAJNN(this, templateElementIdentifier2.id, templateElementIdentifier2.name, (mapping6 != null) ? ControllerTemplate.MQhyisvYuMLnwKbfXQDkveFvbvYz(this, adictionary, mapping6.eid_axisX) : ControllerTemplate.LEXGwaUXPrbbVAjKBpkRNtUKuSQU.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping6 != null) ? ControllerTemplate.MQhyisvYuMLnwKbfXQDkveFvbvYz(this, adictionary, mapping6.eid_axisZ) : ControllerTemplate.LEXGwaUXPrbbVAjKBpkRNtUKuSQU.oCqyOkBMTjujaNPunypvaiOHpJWL(this));
						break;
					}
					case ControllerTemplateElementType.Stick6D:
					{
						if (specialTemplateElementByElementIdentifierId == null)
						{
							Logger.LogError(templateElementIdentifier2.elementType.ToString() + " element missing for Element Identifier Id " + templateElementIdentifier2.id.ToString());
						}
						ControllerTemplateStick6DMapping mapping7 = specialTemplateElementByElementIdentifierId.GetMapping<ControllerTemplateStick6DMapping>();
						wJQniIydxwsaPGNLOfYXKQPjrBuf = new ControllerTemplate.pUmUPSaGCpiJfKtpeZdFkODTMiMyA(this, templateElementIdentifier2.id, templateElementIdentifier2.name, (mapping7 != null) ? ControllerTemplate.MQhyisvYuMLnwKbfXQDkveFvbvYz(this, adictionary, mapping7.eid_positionX) : ControllerTemplate.LEXGwaUXPrbbVAjKBpkRNtUKuSQU.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping7 != null) ? ControllerTemplate.MQhyisvYuMLnwKbfXQDkveFvbvYz(this, adictionary, mapping7.eid_positionY) : ControllerTemplate.LEXGwaUXPrbbVAjKBpkRNtUKuSQU.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping7 != null) ? ControllerTemplate.MQhyisvYuMLnwKbfXQDkveFvbvYz(this, adictionary, mapping7.eid_positionZ) : ControllerTemplate.LEXGwaUXPrbbVAjKBpkRNtUKuSQU.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping7 != null) ? ControllerTemplate.MQhyisvYuMLnwKbfXQDkveFvbvYz(this, adictionary, mapping7.eid_rotationX) : ControllerTemplate.LEXGwaUXPrbbVAjKBpkRNtUKuSQU.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping7 != null) ? ControllerTemplate.MQhyisvYuMLnwKbfXQDkveFvbvYz(this, adictionary, mapping7.eid_rotationY) : ControllerTemplate.LEXGwaUXPrbbVAjKBpkRNtUKuSQU.oCqyOkBMTjujaNPunypvaiOHpJWL(this), (mapping7 != null) ? ControllerTemplate.MQhyisvYuMLnwKbfXQDkveFvbvYz(this, adictionary, mapping7.eid_rotationZ) : ControllerTemplate.LEXGwaUXPrbbVAjKBpkRNtUKuSQU.oCqyOkBMTjujaNPunypvaiOHpJWL(this));
						break;
					}
					default:
						goto IL_085A;
					}
					if (wJQniIydxwsaPGNLOfYXKQPjrBuf != null)
					{
						list4.Add(wJQniIydxwsaPGNLOfYXKQPjrBuf);
						goto IL_086D;
					}
					goto IL_086D;
					IL_085A:
					throw new NotImplementedException();
				}
				IL_086D:;
			}
			for (int n = 0; n < list4.Count; n++)
			{
				list.Add(list4[n]);
				adictionary.Add(list4[n].id, list4[n]);
			}
			this.acTYCHyynJioaZYURtFjlFvWaewDA = list.ToArray();
			this.UefzcRSXSaAVEXZLwtGwNAeFKxvh = adictionary;
			this.qcQGuepQyRdagRilPRUkYcrKEOKQ = new ADictionary<string, IControllerTemplateElement>();
			for (int num = 0; num < this.acTYCHyynJioaZYURtFjlFvWaewDA.Length; num++)
			{
				IControllerTemplateElementIdentifier_Editor controllerTemplateElementIdentifier_Editor = ozwFkJJHmuZMkmkSgBoAjtNflwCSA.GetTemplateElementIdentifierById(this.acTYCHyynJioaZYURtFjlFvWaewDA[num].id) as IControllerTemplateElementIdentifier_Editor;
				if (controllerTemplateElementIdentifier_Editor != null)
				{
					for (int num2 = 0; num2 < 2; num2++)
					{
						string text;
						if (num2 == 0)
						{
							text = controllerTemplateElementIdentifier_Editor.scriptingName;
						}
						else
						{
							text = controllerTemplateElementIdentifier_Editor.alternateScriptingName;
						}
						if (!string.IsNullOrEmpty(text))
						{
							try
							{
								this.qcQGuepQyRdagRilPRUkYcrKEOKQ.Add(text, this.acTYCHyynJioaZYURtFjlFvWaewDA[num]);
							}
							catch
							{
								Logger.LogError(string.Concat(new string[] { "A duplicate Controller Template element scripting name (", text, ") was found in template ", this.cThpMIMwABeOIHYQbsAbNnnwbFLm, ". This element should be renamed to a unique name." }));
							}
						}
					}
				}
			}
			this.ApUVMyRbJsWEuhCESfCibxUIZNdc = new ReadOnlyCollection<IControllerTemplateElement>(this.acTYCHyynJioaZYURtFjlFvWaewDA);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00042FC4 File Offset: 0x000411C4
		protected IControllerTemplateElement GetElement(int id)
		{
			IControllerTemplateElement controllerTemplateElement;
			if (!this.UefzcRSXSaAVEXZLwtGwNAeFKxvh.TryGetValue(id, out controllerTemplateElement))
			{
				Logger.LogWarning(string.Concat(new string[]
				{
					"There is no element with the id \"",
					id.ToString(),
					"\" in the ",
					base.GetType().ToString(),
					"."
				}));
			}
			return controllerTemplateElement;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00015004 File Offset: 0x00013204
		protected T GetElement<T>(int id) where T : class, IControllerTemplateElement
		{
			return this.GetElement(id) as T;
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x00015017 File Offset: 0x00013217
		Controller IControllerTemplate.controller
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x0001503A File Offset: 0x0001323A
		string IControllerTemplate.name
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return this.cThpMIMwABeOIHYQbsAbNnnwbFLm;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x0001505D File Offset: 0x0001325D
		Guid IControllerTemplate.typeGuid
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return Guid.Empty;
				}
				return this.TWqXvOlluDTvpfkeyYIjnJueVjrN;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x00015084 File Offset: 0x00013284
		IList<IControllerTemplateElement> IControllerTemplate.elements
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return this.ApUVMyRbJsWEuhCESfCibxUIZNdc;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x000150A7 File Offset: 0x000132A7
		int IControllerTemplate.elementCount
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return 0;
				}
				return this.acTYCHyynJioaZYURtFjlFvWaewDA.Length;
			}
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x000150CC File Offset: 0x000132CC
		IControllerTemplateElement IControllerTemplate.GetElement(int id)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			return this.GetElement(id);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00043024 File Offset: 0x00041224
		T IControllerTemplate.GetElement<T>(int id)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return default(T);
			}
			return this.GetElement<T>(id);
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x000150F0 File Offset: 0x000132F0
		int IControllerTemplate.GetElementTargets(ControllerElementTarget find, IList<ControllerTemplateElementTarget> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			if (results == null)
			{
				throw new ArgumentNullException("results");
			}
			return this.GetElementTargets(find, ref results);
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0004305C File Offset: 0x0004125C
		private int GetElementTargets(ControllerElementTarget find, ref IList<ControllerTemplateElementTarget> results)
		{
			if (results != null)
			{
				results.Clear();
			}
			int num = 0;
			for (int i = 0; i < this.acTYCHyynJioaZYURtFjlFvWaewDA.Length; i++)
			{
				if (InputTools.IsMappableType(this.acTYCHyynJioaZYURtFjlFvWaewDA[i].type))
				{
					num += (this.acTYCHyynJioaZYURtFjlFvWaewDA[i] as IControllerTemplateElement_Internal).GetElementTargets(find, ref results);
				}
			}
			return num;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x000430B8 File Offset: 0x000412B8
		[CustomObfuscation(rename = false)]
		internal static Type GetInterfaceType(ControllerTemplateElementType elementType)
		{
			switch (elementType)
			{
			case ControllerTemplateElementType.Axis:
				return typeof(IControllerTemplateAxis);
			case ControllerTemplateElementType.Button:
				return typeof(IControllerTemplateButton);
			case ControllerTemplateElementType.ThumbStick:
				return typeof(IControllerTemplateThumbStick);
			case ControllerTemplateElementType.DPad:
				return typeof(IControllerTemplateDPad);
			case ControllerTemplateElementType.Stick:
				return typeof(IControllerTemplateStick);
			case ControllerTemplateElementType.Throttle:
				return typeof(IControllerTemplateThrottle);
			case ControllerTemplateElementType.Hat:
				return typeof(IControllerTemplateHat);
			case ControllerTemplateElementType.Yoke:
				return typeof(IControllerTemplateYoke);
			case ControllerTemplateElementType.Stick6D:
				return typeof(IControllerTemplateStick6D);
			}
			throw new NotImplementedException();
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00043160 File Offset: 0x00041360
		private static IList<ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx> VuJSMASaubWYBDwloQmzPhcxardK(Controller A_0, IControllerTemplateAxisSource A_1)
		{
			if (A_1 == null)
			{
				return null;
			}
			if (A_1.splitAxis)
			{
				IList<ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx> list = null;
				bool flag = false;
				if (A_1.positiveTarget != null)
				{
					Controller.Element elementById = A_0.GetElementById(A_1.positiveTarget.elementIdentifierId);
					if (elementById != null)
					{
						ListTools.AddAndCreateList<ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx>(ref list, new ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx(A_1.positiveTarget, elementById));
						flag = true;
					}
				}
				if (!flag)
				{
					ListTools.AddAndCreateList<ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx>(ref list, ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx.oCqyOkBMTjujaNPunypvaiOHpJWL());
				}
				flag = false;
				if (A_1.negativeTarget != null)
				{
					Controller.Element elementById2 = A_0.GetElementById(A_1.negativeTarget.elementIdentifierId);
					if (elementById2 != null)
					{
						ListTools.AddAndCreateList<ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx>(ref list, new ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx(A_1.negativeTarget, elementById2));
						flag = true;
					}
				}
				if (!flag)
				{
					ListTools.AddAndCreateList<ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx>(ref list, ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx.oCqyOkBMTjujaNPunypvaiOHpJWL());
				}
				return list;
			}
			return ControllerTemplate.VuJSMASaubWYBDwloQmzPhcxardK(A_0, A_1.fullTarget);
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00015124 File Offset: 0x00013324
		private static IList<ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx> VuJSMASaubWYBDwloQmzPhcxardK(Controller A_0, IControllerTemplateButtonSource A_1)
		{
			if (A_1 == null)
			{
				return null;
			}
			return ControllerTemplate.VuJSMASaubWYBDwloQmzPhcxardK(A_0, A_1.target);
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00043218 File Offset: 0x00041418
		private static IList<ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx> VuJSMASaubWYBDwloQmzPhcxardK(Controller A_0, IControllerElementTarget A_1)
		{
			if (A_1 == null)
			{
				return null;
			}
			Controller.Element elementById = A_0.GetElementById(A_1.elementIdentifierId);
			if (elementById == null)
			{
				return null;
			}
			List<ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx> list = new List<ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx>();
			list.Add(new ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx(A_1, elementById));
			return list;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00043250 File Offset: 0x00041450
		private static IControllerTemplateElement jmOaCBBDAMtoaxNvXQRyxRZCPKnG(List<IControllerTemplateElement> A_0, int A_1)
		{
			int count = A_0.Count;
			for (int i = 0; i < count; i++)
			{
				if (A_0[i].id == A_1)
				{
					return A_0[i];
				}
			}
			return null;
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00043288 File Offset: 0x00041488
		private static ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe MQhyisvYuMLnwKbfXQDkveFvbvYz(IControllerTemplate A_0, ADictionary<int, IControllerTemplateElement> A_1, int A_2)
		{
			ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe caDaJTnyUBjVReKMenQAgchJqlFe = A_1.GetValueSafe(A_2) as ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe;
			if (caDaJTnyUBjVReKMenQAgchJqlFe == null)
			{
				return ControllerTemplate.LEXGwaUXPrbbVAjKBpkRNtUKuSQU.oCqyOkBMTjujaNPunypvaiOHpJWL(A_0);
			}
			return caDaJTnyUBjVReKMenQAgchJqlFe;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x000432B0 File Offset: 0x000414B0
		private static ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe zGwDmtaXxZbcLfHBruumaeCulPbnA(IControllerTemplate A_0, ADictionary<int, IControllerTemplateElement> A_1, int A_2)
		{
			ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe caDaJTnyUBjVReKMenQAgchJqlFe = A_1.GetValueSafe(A_2) as ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe;
			if (caDaJTnyUBjVReKMenQAgchJqlFe == null)
			{
				return ControllerTemplate.yLzChzfDkvWQGQZSIggffyEZatHuA.oCqyOkBMTjujaNPunypvaiOHpJWL(A_0);
			}
			return caDaJTnyUBjVReKMenQAgchJqlFe;
		}

		// Token: 0x0400032C RID: 812
		private readonly string cThpMIMwABeOIHYQbsAbNnnwbFLm;

		// Token: 0x0400032D RID: 813
		private readonly Guid TWqXvOlluDTvpfkeyYIjnJueVjrN;

		// Token: 0x0400032E RID: 814
		private readonly Controller jrvcFGeRdgfvwnPUNnLhWOITJfOgb;

		// Token: 0x0400032F RID: 815
		private readonly ADictionary<int, IControllerTemplateElement> UefzcRSXSaAVEXZLwtGwNAeFKxvh;

		// Token: 0x04000330 RID: 816
		private readonly ADictionary<string, IControllerTemplateElement> qcQGuepQyRdagRilPRUkYcrKEOKQ;

		// Token: 0x04000331 RID: 817
		private IControllerTemplateElement[] acTYCHyynJioaZYURtFjlFvWaewDA;

		// Token: 0x04000332 RID: 818
		private ReadOnlyCollection<IControllerTemplateElement> ApUVMyRbJsWEuhCESfCibxUIZNdc;

		// Token: 0x04000333 RID: 819
		private readonly int TJBlqEMqdAobgIXGnGqmmgxkkdye;

		// Token: 0x02000063 RID: 99
		internal abstract class wJQniIydxwsaPGNLOfYXKQPjrBuf : IControllerTemplateElement, IControllerTemplateElement_Internal
		{
			// Token: 0x060004A5 RID: 1189 RVA: 0x00015137 File Offset: 0x00013337
			protected wJQniIydxwsaPGNLOfYXKQPjrBuf(IControllerTemplate A_1, int A_2, string A_3, ControllerTemplateElementType A_4)
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException("parent");
				}
				this.nusfbvcihdtKbShXoKRaktyqVvjz = A_1;
				this.HmgGGbdglhzdnCdelKEWIQOfpoRbc = A_2;
				this.cThpMIMwABeOIHYQbsAbNnnwbFLm = A_3;
				this.KWJUmYdExsQTcpzvZnuPzJrmqOsO = A_4;
				this.TJBlqEMqdAobgIXGnGqmmgxkkdye = ReInput.id;
			}

			// Token: 0x1700012E RID: 302
			// (get) Token: 0x060004A6 RID: 1190 RVA: 0x00015175 File Offset: 0x00013375
			public int id
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return -1;
					}
					return this.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
				}
			}

			// Token: 0x1700012F RID: 303
			// (get) Token: 0x060004A7 RID: 1191 RVA: 0x00015198 File Offset: 0x00013398
			public string descriptiveName
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return this.cThpMIMwABeOIHYQbsAbNnnwbFLm;
				}
			}

			// Token: 0x17000130 RID: 304
			// (get) Token: 0x060004A8 RID: 1192 RVA: 0x000151BB File Offset: 0x000133BB
			public ControllerTemplateElementType type
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return ControllerTemplateElementType.Axis;
					}
					return this.KWJUmYdExsQTcpzvZnuPzJrmqOsO;
				}
			}

			// Token: 0x17000131 RID: 305
			// (get) Token: 0x060004A9 RID: 1193 RVA: 0x000151DE File Offset: 0x000133DE
			public IControllerTemplate parent
			{
				get
				{
					return this.nusfbvcihdtKbShXoKRaktyqVvjz;
				}
			}

			// Token: 0x17000132 RID: 306
			// (get) Token: 0x060004AA RID: 1194
			public abstract int elementCount { get; }

			// Token: 0x060004AB RID: 1195
			public abstract IControllerTemplateElement GetElement(int index);

			// Token: 0x060004AC RID: 1196
			public abstract int GetElementTargets(ControllerElementTarget find, ref IList<ControllerTemplateElementTarget> list);

			// Token: 0x17000133 RID: 307
			// (get) Token: 0x060004AD RID: 1197
			public abstract IControllerTemplateElementSource source { get; }

			// Token: 0x17000134 RID: 308
			// (get) Token: 0x060004AE RID: 1198
			public abstract bool exists { get; }

			// Token: 0x04000334 RID: 820
			private readonly IControllerTemplate nusfbvcihdtKbShXoKRaktyqVvjz;

			// Token: 0x04000335 RID: 821
			private readonly int HmgGGbdglhzdnCdelKEWIQOfpoRbc;

			// Token: 0x04000336 RID: 822
			private readonly string cThpMIMwABeOIHYQbsAbNnnwbFLm;

			// Token: 0x04000337 RID: 823
			private readonly ControllerTemplateElementType KWJUmYdExsQTcpzvZnuPzJrmqOsO;

			// Token: 0x04000338 RID: 824
			protected readonly int TJBlqEMqdAobgIXGnGqmmgxkkdye;
		}

		// Token: 0x02000064 RID: 100
		internal abstract class gsDcKFsjOTYKZzIJTRRNmmfCFUxl : ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf
		{
			// Token: 0x060004AF RID: 1199 RVA: 0x000151E6 File Offset: 0x000133E6
			protected gsDcKFsjOTYKZzIJTRRNmmfCFUxl(IControllerTemplate A_1, int A_2, string A_3, ControllerTemplateElementType A_4, IList<ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx> A_5)
				: base(A_1, A_2, A_3, A_4)
			{
				this.pxMIgsCjWVceZnSdeZYVrHAkgyqn = ((A_5 != null) ? ListTools.ToArray<ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx>(A_5) : null);
				this.pSBxxhhpltbOvCqIwjONKmacxZzD = ((this.pxMIgsCjWVceZnSdeZYVrHAkgyqn != null) ? this.pxMIgsCjWVceZnSdeZYVrHAkgyqn.Length : 0);
			}

			// Token: 0x17000135 RID: 309
			// (get) Token: 0x060004B0 RID: 1200 RVA: 0x000432D8 File Offset: 0x000414D8
			public override bool GtDCfAjIrWvEgAGpbIPwgqeEhivc
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					if (this.pxMIgsCjWVceZnSdeZYVrHAkgyqn == null)
					{
						return false;
					}
					for (int i = 0; i < this.pxMIgsCjWVceZnSdeZYVrHAkgyqn.Length; i++)
					{
						if (this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[i].HOpHqYdNzEQJgGBVzNTZGgFbcnaP != null)
						{
							return true;
						}
					}
					return false;
				}
			}

			// Token: 0x04000339 RID: 825
			protected readonly int pSBxxhhpltbOvCqIwjONKmacxZzD;

			// Token: 0x0400033A RID: 826
			protected readonly ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx[] pxMIgsCjWVceZnSdeZYVrHAkgyqn;
		}

		// Token: 0x02000065 RID: 101
		internal abstract class caDaJTnyUBjVReKMenQAgchJqlFe : ControllerTemplate.gsDcKFsjOTYKZzIJTRRNmmfCFUxl, IControllerTemplateElement, IControllerTemplateButton, IControllerTemplateAxis
		{
			// Token: 0x060004B1 RID: 1201 RVA: 0x00043330 File Offset: 0x00041530
			protected caDaJTnyUBjVReKMenQAgchJqlFe(IControllerTemplate A_1, int A_2, string A_3, string A_4, string A_5, ControllerTemplateElementType A_6, AcszYJLHudCLBOTuawADctnNnqw A_7, IList<ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx> A_8)
				: base(A_1, A_2, A_3, A_6, A_8)
			{
				if (A_8 != null && A_8.Count > 2)
				{
					throw new ArgumentOutOfRangeException("sourceElements.Count must be <= 2.");
				}
				if (A_7 == null)
				{
					throw new ArgumentNullException("target");
				}
				this.FGZCvxzkiYimYhhXQxnhPyQhawOaA = A_7;
				this.rmtPGpXKHDoWcychSCctzDIHcKDX = A_4;
				this.jUpDiVmXzAcKfFOGNelGgyDXHxOYA = A_5;
			}

			// Token: 0x17000136 RID: 310
			// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0004338C File Offset: 0x0004158C
			public float udLfbztssRwNWkrSJJJBWUYwbFD
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0f;
					}
					if (this.pSBxxhhpltbOvCqIwjONKmacxZzD == 1)
					{
						return this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[0].udLfbztssRwNWkrSJJJBWUYwbFD;
					}
					if (this.pSBxxhhpltbOvCqIwjONKmacxZzD == 2)
					{
						float num = this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[0].udLfbztssRwNWkrSJJJBWUYwbFD;
						float num2 = this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[1].udLfbztssRwNWkrSJJJBWUYwbFD;
						return MathTools.Clamp(num + num2, -1f, 1f);
					}
					return 0f;
				}
			}

			// Token: 0x17000137 RID: 311
			// (get) Token: 0x060004B3 RID: 1203 RVA: 0x0004340C File Offset: 0x0004160C
			public float gtFzyapwCtuHXuyDKWmwxyaiIFWL
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0f;
					}
					if (this.pSBxxhhpltbOvCqIwjONKmacxZzD == 1)
					{
						return this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[0].gtFzyapwCtuHXuyDKWmwxyaiIFWL;
					}
					if (this.pSBxxhhpltbOvCqIwjONKmacxZzD == 2)
					{
						float num = this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[0].gtFzyapwCtuHXuyDKWmwxyaiIFWL;
						float num2 = this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[1].gtFzyapwCtuHXuyDKWmwxyaiIFWL;
						return MathTools.Clamp(num + num2, -1f, 1f);
					}
					return 0f;
				}
			}

			// Token: 0x17000138 RID: 312
			// (get) Token: 0x060004B4 RID: 1204 RVA: 0x0004348C File Offset: 0x0004168C
			public bool yIVVQBUACbHIlPVHbiMYrxrNLjay
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					if (this.pSBxxhhpltbOvCqIwjONKmacxZzD == 1)
					{
						return this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[0].yIVVQBUACbHIlPVHbiMYrxrNLjay;
					}
					return this.pSBxxhhpltbOvCqIwjONKmacxZzD == 2 && (this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[0].yIVVQBUACbHIlPVHbiMYrxrNLjay || this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[1].yIVVQBUACbHIlPVHbiMYrxrNLjay);
				}
			}

			// Token: 0x17000139 RID: 313
			// (get) Token: 0x060004B5 RID: 1205 RVA: 0x000434F4 File Offset: 0x000416F4
			public bool qQpPBZNlmeEhyNliChKTInnwolgK
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					if (this.pSBxxhhpltbOvCqIwjONKmacxZzD == 1)
					{
						return this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[0].qQpPBZNlmeEhyNliChKTInnwolgK;
					}
					return this.pSBxxhhpltbOvCqIwjONKmacxZzD == 2 && (this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[0].qQpPBZNlmeEhyNliChKTInnwolgK || this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[1].qQpPBZNlmeEhyNliChKTInnwolgK);
				}
			}

			// Token: 0x1700013A RID: 314
			// (get) Token: 0x060004B6 RID: 1206 RVA: 0x00015220 File Offset: 0x00013420
			string IControllerTemplateAxis.positiveDescriptiveName
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return this.rmtPGpXKHDoWcychSCctzDIHcKDX;
				}
			}

			// Token: 0x1700013B RID: 315
			// (get) Token: 0x060004B7 RID: 1207 RVA: 0x00015243 File Offset: 0x00013443
			string IControllerTemplateAxis.negativeDescriptiveName
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return this.jUpDiVmXzAcKfFOGNelGgyDXHxOYA;
				}
			}

			// Token: 0x1700013C RID: 316
			// (get) Token: 0x060004B8 RID: 1208 RVA: 0x00015266 File Offset: 0x00013466
			float IControllerTemplateAxis.value
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0f;
					}
					return this.udLfbztssRwNWkrSJJJBWUYwbFD;
				}
			}

			// Token: 0x1700013D RID: 317
			// (get) Token: 0x060004B9 RID: 1209 RVA: 0x0001528D File Offset: 0x0001348D
			float IControllerTemplateAxis.valuePrev
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0f;
					}
					return this.gtFzyapwCtuHXuyDKWmwxyaiIFWL;
				}
			}

			// Token: 0x1700013E RID: 318
			// (get) Token: 0x060004BA RID: 1210 RVA: 0x000152B4 File Offset: 0x000134B4
			IControllerTemplateAxisSource IControllerTemplateAxis.source
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return this.FGZCvxzkiYimYhhXQxnhPyQhawOaA;
				}
			}

			// Token: 0x060004BB RID: 1211 RVA: 0x0004355C File Offset: 0x0004175C
			string IControllerTemplateAxis.GetDescriptiveName(AxisRange axisRange)
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				switch (axisRange)
				{
				case AxisRange.Full:
					return base.descriptiveName;
				case AxisRange.Positive:
					return this.rmtPGpXKHDoWcychSCctzDIHcKDX;
				case AxisRange.Negative:
					return this.jUpDiVmXzAcKfFOGNelGgyDXHxOYA;
				default:
					throw new NotImplementedException();
				}
			}

			// Token: 0x1700013F RID: 319
			// (get) Token: 0x060004BC RID: 1212 RVA: 0x000152D7 File Offset: 0x000134D7
			bool IControllerTemplateButton.value
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return this.yIVVQBUACbHIlPVHbiMYrxrNLjay;
				}
			}

			// Token: 0x17000140 RID: 320
			// (get) Token: 0x060004BD RID: 1213 RVA: 0x000152FA File Offset: 0x000134FA
			bool IControllerTemplateButton.valuePrev
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return this.qQpPBZNlmeEhyNliChKTInnwolgK;
				}
			}

			// Token: 0x17000141 RID: 321
			// (get) Token: 0x060004BE RID: 1214 RVA: 0x000435B4 File Offset: 0x000417B4
			bool IControllerTemplateButton.justPressed
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					if (this.pSBxxhhpltbOvCqIwjONKmacxZzD == 1)
					{
						return this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[0].cxKVlpPJnALPnFwgzCnbDwWMMgMo;
					}
					return this.pSBxxhhpltbOvCqIwjONKmacxZzD == 2 && ((this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[0].cxKVlpPJnALPnFwgzCnbDwWMMgMo && !this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[1].qQpPBZNlmeEhyNliChKTInnwolgK) || (this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[1].cxKVlpPJnALPnFwgzCnbDwWMMgMo && !this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[0].qQpPBZNlmeEhyNliChKTInnwolgK));
				}
			}

			// Token: 0x17000142 RID: 322
			// (get) Token: 0x060004BF RID: 1215 RVA: 0x00043640 File Offset: 0x00041840
			bool IControllerTemplateButton.justReleased
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					if (this.pSBxxhhpltbOvCqIwjONKmacxZzD == 1)
					{
						return this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[0].pZadWQrVOheCzjkmoWREECEIMrQC;
					}
					return this.pSBxxhhpltbOvCqIwjONKmacxZzD == 2 && ((this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[0].pZadWQrVOheCzjkmoWREECEIMrQC && !this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[1].yIVVQBUACbHIlPVHbiMYrxrNLjay) || (this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[1].pZadWQrVOheCzjkmoWREECEIMrQC && !this.pxMIgsCjWVceZnSdeZYVrHAkgyqn[0].yIVVQBUACbHIlPVHbiMYrxrNLjay));
				}
			}

			// Token: 0x17000143 RID: 323
			// (get) Token: 0x060004C0 RID: 1216 RVA: 0x0001531D File Offset: 0x0001351D
			bool IControllerTemplateButton.justChangedState
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					return this.yIVVQBUACbHIlPVHbiMYrxrNLjay != this.qQpPBZNlmeEhyNliChKTInnwolgK;
				}
			}

			// Token: 0x17000144 RID: 324
			// (get) Token: 0x060004C1 RID: 1217 RVA: 0x00015266 File Offset: 0x00013466
			float IControllerTemplateButton.pressure
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0f;
					}
					return this.udLfbztssRwNWkrSJJJBWUYwbFD;
				}
			}

			// Token: 0x17000145 RID: 325
			// (get) Token: 0x060004C2 RID: 1218 RVA: 0x0001528D File Offset: 0x0001348D
			float IControllerTemplateButton.pressurePrev
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0f;
					}
					return this.gtFzyapwCtuHXuyDKWmwxyaiIFWL;
				}
			}

			// Token: 0x17000146 RID: 326
			// (get) Token: 0x060004C3 RID: 1219 RVA: 0x000152B4 File Offset: 0x000134B4
			IControllerTemplateButtonSource IControllerTemplateButton.source
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return this.FGZCvxzkiYimYhhXQxnhPyQhawOaA;
				}
			}

			// Token: 0x17000147 RID: 327
			// (get) Token: 0x060004C4 RID: 1220 RVA: 0x000152B4 File Offset: 0x000134B4
			public override IControllerTemplateElementSource source
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return this.FGZCvxzkiYimYhhXQxnhPyQhawOaA;
				}
			}

			// Token: 0x17000148 RID: 328
			// (get) Token: 0x060004C5 RID: 1221 RVA: 0x00012B63 File Offset: 0x00010D63
			public override int elementCount
			{
				get
				{
					return 0;
				}
			}

			// Token: 0x060004C6 RID: 1222 RVA: 0x0001534B File Offset: 0x0001354B
			public override IControllerTemplateElement GetElement(int index)
			{
				return null;
			}

			// Token: 0x060004C7 RID: 1223 RVA: 0x000436CC File Offset: 0x000418CC
			public override int GetElementTargets(ControllerElementTarget find, ref IList<ControllerTemplateElementTarget> list)
			{
				if (find.elementIdentifierId < 0)
				{
					return 0;
				}
				int num = 0;
				ControllerTemplateElementType type = base.type;
				if (type != ControllerTemplateElementType.Axis)
				{
					if (type != ControllerTemplateElementType.Button)
					{
						throw new NotImplementedException();
					}
					if (ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe.UOogguQzIHLTvxKzXYRmLHVDxXWV(find, ((IControllerTemplateButtonSource)this.FGZCvxzkiYimYhhXQxnhPyQhawOaA).target))
					{
						ListTools.AddAndCreateList<ControllerTemplateElementTarget>(ref list, new ControllerTemplateElementTarget(this, AxisRange.Full));
						num++;
					}
				}
				else
				{
					IControllerTemplateAxisSource fgzcvxzkiYimYhhXQxnhPyQhawOaA = this.FGZCvxzkiYimYhhXQxnhPyQhawOaA;
					if (fgzcvxzkiYimYhhXQxnhPyQhawOaA.splitAxis)
					{
						if (ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe.UOogguQzIHLTvxKzXYRmLHVDxXWV(find, fgzcvxzkiYimYhhXQxnhPyQhawOaA.positiveTarget))
						{
							ListTools.AddAndCreateList<ControllerTemplateElementTarget>(ref list, new ControllerTemplateElementTarget(this, AxisRange.Positive));
							num++;
						}
						if (ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe.UOogguQzIHLTvxKzXYRmLHVDxXWV(find, fgzcvxzkiYimYhhXQxnhPyQhawOaA.negativeTarget))
						{
							ListTools.AddAndCreateList<ControllerTemplateElementTarget>(ref list, new ControllerTemplateElementTarget(this, AxisRange.Negative));
							num++;
						}
					}
					else if (ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe.UOogguQzIHLTvxKzXYRmLHVDxXWV(find, fgzcvxzkiYimYhhXQxnhPyQhawOaA.fullTarget))
					{
						ListTools.AddAndCreateList<ControllerTemplateElementTarget>(ref list, new ControllerTemplateElementTarget(this, find.axisRange));
						num++;
					}
				}
				return num;
			}

			// Token: 0x17000149 RID: 329
			// (get) Token: 0x060004C8 RID: 1224 RVA: 0x0001534E File Offset: 0x0001354E
			public IControllerTemplateAxis AsAxis
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return this;
				}
			}

			// Token: 0x1700014A RID: 330
			// (get) Token: 0x060004C9 RID: 1225 RVA: 0x0001534E File Offset: 0x0001354E
			public IControllerTemplateButton AsButton
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return this;
				}
			}

			// Token: 0x060004CA RID: 1226 RVA: 0x000437A4 File Offset: 0x000419A4
			private static bool UOogguQzIHLTvxKzXYRmLHVDxXWV(ControllerElementTarget A_0, IControllerElementTarget A_1)
			{
				if (A_1.elementIdentifierId != A_0.elementIdentifierId)
				{
					return false;
				}
				ControllerElementType elementType = A_1.elementType;
				if (elementType == ControllerElementType.Axis)
				{
					AxisRange axisRange = A_1.axisRange;
					return axisRange == AxisRange.Full || axisRange == A_0.axisRange;
				}
				if (elementType != ControllerElementType.Button)
				{
					throw new NotImplementedException();
				}
				return true;
			}

			// Token: 0x0400033B RID: 827
			private AcszYJLHudCLBOTuawADctnNnqw FGZCvxzkiYimYhhXQxnhPyQhawOaA;

			// Token: 0x0400033C RID: 828
			private string rmtPGpXKHDoWcychSCctzDIHcKDX;

			// Token: 0x0400033D RID: 829
			private string jUpDiVmXzAcKfFOGNelGgyDXHxOYA;
		}

		// Token: 0x02000066 RID: 102
		internal sealed class LEXGwaUXPrbbVAjKBpkRNtUKuSQU : ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe
		{
			// Token: 0x060004CB RID: 1227 RVA: 0x000437F4 File Offset: 0x000419F4
			public LEXGwaUXPrbbVAjKBpkRNtUKuSQU(IControllerTemplate A_1, int A_2, string A_3, string A_4, string A_5, AcszYJLHudCLBOTuawADctnNnqw A_6, IList<ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx> A_7)
				: base(A_1, A_2, A_3, A_4, A_5, ControllerTemplateElementType.Axis, A_6, A_7)
			{
				if (A_7 != null && A_7.Count > 2)
				{
					throw new ArgumentOutOfRangeException("sourceElements.Count must be <= 2.");
				}
			}

			// Token: 0x060004CC RID: 1228 RVA: 0x0001536C File Offset: 0x0001356C
			internal static ControllerTemplate.LEXGwaUXPrbbVAjKBpkRNtUKuSQU oCqyOkBMTjujaNPunypvaiOHpJWL(IControllerTemplate A_0)
			{
				return new ControllerTemplate.LEXGwaUXPrbbVAjKBpkRNtUKuSQU(A_0, -1, string.Empty, string.Empty, string.Empty, AcszYJLHudCLBOTuawADctnNnqw.oCqyOkBMTjujaNPunypvaiOHpJWL(ControllerTemplateElementType.Axis), null);
			}
		}

		// Token: 0x02000067 RID: 103
		internal sealed class yLzChzfDkvWQGQZSIggffyEZatHuA : ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe
		{
			// Token: 0x060004CD RID: 1229 RVA: 0x0004382C File Offset: 0x00041A2C
			public yLzChzfDkvWQGQZSIggffyEZatHuA(IControllerTemplate A_1, int A_2, string A_3, string A_4, string A_5, AcszYJLHudCLBOTuawADctnNnqw A_6, IList<ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx> A_7)
				: base(A_1, A_2, A_3, A_4, A_5, ControllerTemplateElementType.Button, A_6, A_7)
			{
				if (A_7 != null && A_7.Count > 1)
				{
					throw new ArgumentOutOfRangeException("sourceElements.Count must be <= 1.");
				}
			}

			// Token: 0x060004CE RID: 1230 RVA: 0x0001538B File Offset: 0x0001358B
			internal static ControllerTemplate.yLzChzfDkvWQGQZSIggffyEZatHuA oCqyOkBMTjujaNPunypvaiOHpJWL(IControllerTemplate A_0)
			{
				return new ControllerTemplate.yLzChzfDkvWQGQZSIggffyEZatHuA(A_0, -1, string.Empty, string.Empty, string.Empty, AcszYJLHudCLBOTuawADctnNnqw.oCqyOkBMTjujaNPunypvaiOHpJWL(ControllerTemplateElementType.Button), null);
			}
		}

		// Token: 0x02000068 RID: 104
		internal abstract class SzHRulsnUyjPHAYYXFcSZYLInFr : ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf
		{
			// Token: 0x060004CF RID: 1231 RVA: 0x00043864 File Offset: 0x00041A64
			protected SzHRulsnUyjPHAYYXFcSZYLInFr(IControllerTemplate A_1, int A_2, string A_3, ControllerTemplateElementType A_4, ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf[] A_5)
				: base(A_1, A_2, A_3, A_4)
			{
				if (A_5 == null)
				{
					throw new ArgumentNullException("elements");
				}
				if (A_5.Length == 0)
				{
					throw new ArgumentException("elements.Length is zero.");
				}
				for (int i = 0; i < A_5.Length; i++)
				{
					if (A_5[i] == null)
					{
						throw new ArgumentNullException("elements contains a null entry.");
					}
				}
				this.acTYCHyynJioaZYURtFjlFvWaewDA = A_5;
				this.wALHDTQQfTOQtmFJFBhRHAYcRSDR = A_5.Length;
			}

			// Token: 0x1700014B RID: 331
			// (get) Token: 0x060004D0 RID: 1232 RVA: 0x000438D0 File Offset: 0x00041AD0
			public override bool GtDCfAjIrWvEgAGpbIPwgqeEhivc
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return false;
					}
					for (int i = 0; i < this.wALHDTQQfTOQtmFJFBhRHAYcRSDR; i++)
					{
						if (this.acTYCHyynJioaZYURtFjlFvWaewDA[i].exists)
						{
							return true;
						}
					}
					return false;
				}
			}

			// Token: 0x1700014C RID: 332
			// (get) Token: 0x060004D1 RID: 1233 RVA: 0x000153AA File Offset: 0x000135AA
			public override IControllerTemplateElementSource uzgwjpLnNgibHHMgpFXRrWZLSxeDA
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return null;
				}
			}

			// Token: 0x1700014D RID: 333
			// (get) Token: 0x060004D2 RID: 1234 RVA: 0x000153C8 File Offset: 0x000135C8
			public override int MHkVkkcJJtZuGLcDraEyVkFhgPMIA
			{
				get
				{
					return this.wALHDTQQfTOQtmFJFBhRHAYcRSDR;
				}
			}

			// Token: 0x060004D3 RID: 1235 RVA: 0x000153D0 File Offset: 0x000135D0
			public override IControllerTemplateElement enmNWzyNioDpVFmLDPlwnqEkqVIq(int A_1)
			{
				return this.acTYCHyynJioaZYURtFjlFvWaewDA[A_1];
			}

			// Token: 0x060004D4 RID: 1236 RVA: 0x0004391C File Offset: 0x00041B1C
			public override int sooogawETmsyoFdmpYXGMJHilrFo(ControllerElementTarget A_1, ref IList<ControllerTemplateElementTarget> A_2)
			{
				int num = 0;
				for (int i = 0; i < this.acTYCHyynJioaZYURtFjlFvWaewDA.Length; i++)
				{
					num += this.acTYCHyynJioaZYURtFjlFvWaewDA[i].GetElementTargets(A_1, ref A_2);
				}
				return num;
			}

			// Token: 0x0400033E RID: 830
			protected readonly int wALHDTQQfTOQtmFJFBhRHAYcRSDR;

			// Token: 0x0400033F RID: 831
			protected readonly ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf[] acTYCHyynJioaZYURtFjlFvWaewDA;
		}

		// Token: 0x02000069 RID: 105
		internal abstract class eKIdgKmHPjqEitdqmXLmuQGqkbtH : ControllerTemplate.SzHRulsnUyjPHAYYXFcSZYLInFr, IControllerTemplateElement, IControllerTemplateAxis2D
		{
			// Token: 0x060004D5 RID: 1237 RVA: 0x000153DA File Offset: 0x000135DA
			protected eKIdgKmHPjqEitdqmXLmuQGqkbtH(IControllerTemplate A_1, int A_2, string A_3, ControllerTemplateElementType A_4, ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf[] A_5)
				: base(A_1, A_2, A_3, A_4, A_5)
			{
			}

			// Token: 0x1700014E RID: 334
			// (get) Token: 0x060004D6 RID: 1238 RVA: 0x00043954 File Offset: 0x00041B54
			public Vector2 value
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return Vector2.zero;
					}
					return new Vector2((this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 0) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[0]).udLfbztssRwNWkrSJJJBWUYwbFD : 0f, (this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 1) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[1]).udLfbztssRwNWkrSJJJBWUYwbFD : 0f);
				}
			}

			// Token: 0x1700014F RID: 335
			// (get) Token: 0x060004D7 RID: 1239 RVA: 0x000439CC File Offset: 0x00041BCC
			public Vector2 valuePrev
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return Vector2.zero;
					}
					return new Vector2((this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 0) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[0]).gtFzyapwCtuHXuyDKWmwxyaiIFWL : 0f, (this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 1) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[1]).gtFzyapwCtuHXuyDKWmwxyaiIFWL : 0f);
				}
			}

			// Token: 0x17000150 RID: 336
			// (get) Token: 0x060004D8 RID: 1240 RVA: 0x000153E9 File Offset: 0x000135E9
			public IControllerTemplateAxis horizontal
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateAxis)this.acTYCHyynJioaZYURtFjlFvWaewDA[0];
				}
			}

			// Token: 0x17000151 RID: 337
			// (get) Token: 0x060004D9 RID: 1241 RVA: 0x00015413 File Offset: 0x00013613
			public IControllerTemplateAxis vertical
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateAxis)this.acTYCHyynJioaZYURtFjlFvWaewDA[1];
				}
			}

			// Token: 0x04000340 RID: 832
			protected const int KIoEzOfpPnlXZHIiIwPFuHbPHgiEA = 0;

			// Token: 0x04000341 RID: 833
			protected const int fLfdItaCXIUzSfcvXUmjCbxvcRYW = 1;

			// Token: 0x04000342 RID: 834
			protected const int YkASydSUzqSVYKTWHNlWPWKahhhr = 2;
		}

		// Token: 0x0200006A RID: 106
		internal abstract class atOHmvGjcRjbPYtregSZwUkhLNKS : ControllerTemplate.SzHRulsnUyjPHAYYXFcSZYLInFr, IControllerTemplateElement, IControllerTemplateAxis3D
		{
			// Token: 0x060004DA RID: 1242 RVA: 0x000153DA File Offset: 0x000135DA
			protected atOHmvGjcRjbPYtregSZwUkhLNKS(IControllerTemplate A_1, int A_2, string A_3, ControllerTemplateElementType A_4, ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf[] A_5)
				: base(A_1, A_2, A_3, A_4, A_5)
			{
			}

			// Token: 0x17000152 RID: 338
			// (get) Token: 0x060004DB RID: 1243 RVA: 0x00043A44 File Offset: 0x00041C44
			public Vector3 value
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return Vector3.zero;
					}
					return new Vector3((this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 0) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[0]).udLfbztssRwNWkrSJJJBWUYwbFD : 0f, (this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 1) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[1]).udLfbztssRwNWkrSJJJBWUYwbFD : 0f, (this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 2) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[2]).udLfbztssRwNWkrSJJJBWUYwbFD : 0f);
				}
			}

			// Token: 0x17000153 RID: 339
			// (get) Token: 0x060004DC RID: 1244 RVA: 0x00043ADC File Offset: 0x00041CDC
			public Vector3 valuePrev
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return Vector3.zero;
					}
					return new Vector3((this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 0) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[0]).gtFzyapwCtuHXuyDKWmwxyaiIFWL : 0f, (this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 1) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[1]).gtFzyapwCtuHXuyDKWmwxyaiIFWL : 0f, (this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 2) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[2]).gtFzyapwCtuHXuyDKWmwxyaiIFWL : 0f);
				}
			}

			// Token: 0x17000154 RID: 340
			// (get) Token: 0x060004DD RID: 1245 RVA: 0x000153E9 File Offset: 0x000135E9
			public IControllerTemplateAxis horizontal
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateAxis)this.acTYCHyynJioaZYURtFjlFvWaewDA[0];
				}
			}

			// Token: 0x17000155 RID: 341
			// (get) Token: 0x060004DE RID: 1246 RVA: 0x00015413 File Offset: 0x00013613
			public IControllerTemplateAxis vertical
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateAxis)this.acTYCHyynJioaZYURtFjlFvWaewDA[1];
				}
			}

			// Token: 0x17000156 RID: 342
			// (get) Token: 0x060004DF RID: 1247 RVA: 0x0001543D File Offset: 0x0001363D
			public IControllerTemplateAxis depth
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateAxis)this.acTYCHyynJioaZYURtFjlFvWaewDA[2];
				}
			}

			// Token: 0x04000343 RID: 835
			protected const int KIoEzOfpPnlXZHIiIwPFuHbPHgiEA = 0;

			// Token: 0x04000344 RID: 836
			protected const int fLfdItaCXIUzSfcvXUmjCbxvcRYW = 1;

			// Token: 0x04000345 RID: 837
			protected const int jxYvYBSAxvdWhmkaIyDwIfIeqNYP = 2;

			// Token: 0x04000346 RID: 838
			protected const int YkASydSUzqSVYKTWHNlWPWKahhhr = 3;
		}

		// Token: 0x0200006B RID: 107
		internal abstract class KUydKftbjdtZNBanDjJyejNPWdCh : ControllerTemplate.SzHRulsnUyjPHAYYXFcSZYLInFr, IControllerTemplateElement, IControllerTemplateAxis6D
		{
			// Token: 0x060004E0 RID: 1248 RVA: 0x000153DA File Offset: 0x000135DA
			protected KUydKftbjdtZNBanDjJyejNPWdCh(IControllerTemplate A_1, int A_2, string A_3, ControllerTemplateElementType A_4, ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf[] A_5)
				: base(A_1, A_2, A_3, A_4, A_5)
			{
			}

			// Token: 0x17000157 RID: 343
			// (get) Token: 0x060004E1 RID: 1249 RVA: 0x00043A44 File Offset: 0x00041C44
			public Vector3 position
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return Vector3.zero;
					}
					return new Vector3((this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 0) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[0]).udLfbztssRwNWkrSJJJBWUYwbFD : 0f, (this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 1) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[1]).udLfbztssRwNWkrSJJJBWUYwbFD : 0f, (this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 2) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[2]).udLfbztssRwNWkrSJJJBWUYwbFD : 0f);
				}
			}

			// Token: 0x17000158 RID: 344
			// (get) Token: 0x060004E2 RID: 1250 RVA: 0x00043ADC File Offset: 0x00041CDC
			public Vector3 positionPrev
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return Vector3.zero;
					}
					return new Vector3((this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 0) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[0]).gtFzyapwCtuHXuyDKWmwxyaiIFWL : 0f, (this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 1) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[1]).gtFzyapwCtuHXuyDKWmwxyaiIFWL : 0f, (this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 2) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[2]).gtFzyapwCtuHXuyDKWmwxyaiIFWL : 0f);
				}
			}

			// Token: 0x17000159 RID: 345
			// (get) Token: 0x060004E3 RID: 1251 RVA: 0x00043B74 File Offset: 0x00041D74
			public Vector3 rotation
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return Vector3.zero;
					}
					return new Vector3((this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 3) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[3]).udLfbztssRwNWkrSJJJBWUYwbFD : 0f, (this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 4) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[4]).udLfbztssRwNWkrSJJJBWUYwbFD : 0f, (this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 5) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[5]).udLfbztssRwNWkrSJJJBWUYwbFD : 0f);
				}
			}

			// Token: 0x1700015A RID: 346
			// (get) Token: 0x060004E4 RID: 1252 RVA: 0x00043C0C File Offset: 0x00041E0C
			public Vector3 rotationPrev
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return Vector3.zero;
					}
					return new Vector3((this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 3) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[3]).gtFzyapwCtuHXuyDKWmwxyaiIFWL : 0f, (this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 4) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[4]).gtFzyapwCtuHXuyDKWmwxyaiIFWL : 0f, (this.wALHDTQQfTOQtmFJFBhRHAYcRSDR > 5) ? ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[5]).gtFzyapwCtuHXuyDKWmwxyaiIFWL : 0f);
				}
			}

			// Token: 0x1700015B RID: 347
			// (get) Token: 0x060004E5 RID: 1253 RVA: 0x000153E9 File Offset: 0x000135E9
			public IControllerTemplateAxis positionX
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateAxis)this.acTYCHyynJioaZYURtFjlFvWaewDA[0];
				}
			}

			// Token: 0x1700015C RID: 348
			// (get) Token: 0x060004E6 RID: 1254 RVA: 0x00015413 File Offset: 0x00013613
			public IControllerTemplateAxis positionY
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateAxis)this.acTYCHyynJioaZYURtFjlFvWaewDA[1];
				}
			}

			// Token: 0x1700015D RID: 349
			// (get) Token: 0x060004E7 RID: 1255 RVA: 0x0001543D File Offset: 0x0001363D
			public IControllerTemplateAxis positionZ
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateAxis)this.acTYCHyynJioaZYURtFjlFvWaewDA[2];
				}
			}

			// Token: 0x1700015E RID: 350
			// (get) Token: 0x060004E8 RID: 1256 RVA: 0x00015467 File Offset: 0x00013667
			public IControllerTemplateAxis rotationX
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateAxis)this.acTYCHyynJioaZYURtFjlFvWaewDA[3];
				}
			}

			// Token: 0x1700015F RID: 351
			// (get) Token: 0x060004E9 RID: 1257 RVA: 0x00015491 File Offset: 0x00013691
			public IControllerTemplateAxis rotationY
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateAxis)this.acTYCHyynJioaZYURtFjlFvWaewDA[4];
				}
			}

			// Token: 0x17000160 RID: 352
			// (get) Token: 0x060004EA RID: 1258 RVA: 0x000154BB File Offset: 0x000136BB
			public IControllerTemplateAxis rotationZ
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateAxis)this.acTYCHyynJioaZYURtFjlFvWaewDA[5];
				}
			}

			// Token: 0x04000347 RID: 839
			protected const int ooWBGptqXOCjNhsXzOqHplrcEsCp = 0;

			// Token: 0x04000348 RID: 840
			protected const int dsJEFjIgemONmEkZRYCgmWQRkFGg = 1;

			// Token: 0x04000349 RID: 841
			protected const int OPzIJbWFvzAWgfzMVIUIuMdEgVyN = 2;

			// Token: 0x0400034A RID: 842
			protected const int dKbAVIdqtSUyKPjdAApTdsAcOrEZb = 3;

			// Token: 0x0400034B RID: 843
			protected const int CAJqCfqvpFrlNjhOnsbAEjRsrHo = 4;

			// Token: 0x0400034C RID: 844
			protected const int UFzFpvCXqJRfjwVCSpwAMTXWOdAM = 5;

			// Token: 0x0400034D RID: 845
			protected const int YkASydSUzqSVYKTWHNlWPWKahhhr = 6;
		}

		// Token: 0x0200006C RID: 108
		internal sealed class WncLMttdKBZeVotUboYwXdYUghXM : ControllerTemplate.atOHmvGjcRjbPYtregSZwUkhLNKS, IControllerTemplateElement, IControllerTemplateStick
		{
			// Token: 0x060004EB RID: 1259 RVA: 0x00043CA4 File Offset: 0x00041EA4
			private WncLMttdKBZeVotUboYwXdYUghXM(IControllerTemplate A_1, int A_2, string A_3, ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf[] A_4)
				: base(A_1, A_2, A_3, ControllerTemplateElementType.Stick, A_4)
			{
				if (A_4.Length != 3)
				{
					throw new ArgumentException("elements.Length must be " + 3.ToString());
				}
			}

			// Token: 0x060004EC RID: 1260 RVA: 0x000154E5 File Offset: 0x000136E5
			public WncLMttdKBZeVotUboYwXdYUghXM(IControllerTemplate A_1, int A_2, string A_3, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_4, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_5, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_6)
				: this(A_1, A_2, A_3, new ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf[] { A_4, A_5, A_6 })
			{
			}

			// Token: 0x17000161 RID: 353
			// (get) Token: 0x060004ED RID: 1261 RVA: 0x0001543D File Offset: 0x0001363D
			public IControllerTemplateAxis rotation
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateAxis)this.acTYCHyynJioaZYURtFjlFvWaewDA[2];
				}
			}

			// Token: 0x0400034E RID: 846
			private new const int YkASydSUzqSVYKTWHNlWPWKahhhr = 3;
		}

		// Token: 0x0200006D RID: 109
		internal sealed class XVRzmLVfgcCopJfTUjhbCnnNgIed : ControllerTemplate.eKIdgKmHPjqEitdqmXLmuQGqkbtH, IControllerTemplateElement, IControllerTemplateThumbStick
		{
			// Token: 0x060004EE RID: 1262 RVA: 0x00043CE0 File Offset: 0x00041EE0
			private XVRzmLVfgcCopJfTUjhbCnnNgIed(IControllerTemplate A_1, int A_2, string A_3, ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf[] A_4)
				: base(A_1, A_2, A_3, ControllerTemplateElementType.ThumbStick, A_4)
			{
				if (A_4.Length != 3)
				{
					throw new ArgumentException("elements.Length must be " + 3.ToString());
				}
			}

			// Token: 0x060004EF RID: 1263 RVA: 0x00015505 File Offset: 0x00013705
			internal XVRzmLVfgcCopJfTUjhbCnnNgIed(IControllerTemplate A_1, int A_2, string A_3, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_4, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_5, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_6)
				: this(A_1, A_2, A_3, new ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf[] { A_4, A_5, A_6 })
			{
			}

			// Token: 0x17000162 RID: 354
			// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00015525 File Offset: 0x00013725
			public IControllerTemplateButton press
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateButton)this.acTYCHyynJioaZYURtFjlFvWaewDA[2];
				}
			}

			// Token: 0x0400034F RID: 847
			private const int CHFZIiCZPEppdVKyBGbCFDTYgyv = 2;

			// Token: 0x04000350 RID: 848
			private new const int YkASydSUzqSVYKTWHNlWPWKahhhr = 3;
		}

		// Token: 0x0200006E RID: 110
		internal sealed class rgabUdaQzhHKUPWoVOqGRdgyEeRA : ControllerTemplate.SzHRulsnUyjPHAYYXFcSZYLInFr, IControllerTemplateElement, IControllerTemplateDPad
		{
			// Token: 0x060004F1 RID: 1265 RVA: 0x00043D1C File Offset: 0x00041F1C
			private rgabUdaQzhHKUPWoVOqGRdgyEeRA(IControllerTemplate A_1, int A_2, string A_3, ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf[] A_4)
				: base(A_1, A_2, A_3, ControllerTemplateElementType.DPad, A_4)
			{
				if (A_4.Length != 5)
				{
					throw new ArgumentException("elements.Length must be " + 5.ToString());
				}
			}

			// Token: 0x060004F2 RID: 1266 RVA: 0x0001554F File Offset: 0x0001374F
			internal rgabUdaQzhHKUPWoVOqGRdgyEeRA(IControllerTemplate A_1, int A_2, string A_3, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_4, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_5, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_6, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_7, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_8)
				: this(A_1, A_2, A_3, new ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf[] { A_4, A_5, A_6, A_7, A_8 })
			{
			}

			// Token: 0x17000163 RID: 355
			// (get) Token: 0x060004F3 RID: 1267 RVA: 0x00043D58 File Offset: 0x00041F58
			public Vector2 value
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return Vector2.zero;
					}
					return new Vector2(MathTools.Clamp(((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[0]).udLfbztssRwNWkrSJJJBWUYwbFD + ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[2]).udLfbztssRwNWkrSJJJBWUYwbFD * -1f, -1f, 1f), MathTools.Clamp(((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[3]).udLfbztssRwNWkrSJJJBWUYwbFD * -1f + ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[1]).udLfbztssRwNWkrSJJJBWUYwbFD, -1f, 1f));
				}
			}

			// Token: 0x17000164 RID: 356
			// (get) Token: 0x060004F4 RID: 1268 RVA: 0x00043E00 File Offset: 0x00042000
			public Vector2 valuePrev
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return Vector2.zero;
					}
					return new Vector2(MathTools.Clamp(((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[0]).gtFzyapwCtuHXuyDKWmwxyaiIFWL + ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[2]).gtFzyapwCtuHXuyDKWmwxyaiIFWL * -1f, -1f, 1f), MathTools.Clamp(((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[3]).gtFzyapwCtuHXuyDKWmwxyaiIFWL * -1f + ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[1]).gtFzyapwCtuHXuyDKWmwxyaiIFWL, -1f, 1f));
				}
			}

			// Token: 0x17000165 RID: 357
			// (get) Token: 0x060004F5 RID: 1269 RVA: 0x00015579 File Offset: 0x00013779
			public IControllerTemplateButton up
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateButton)this.acTYCHyynJioaZYURtFjlFvWaewDA[0];
				}
			}

			// Token: 0x17000166 RID: 358
			// (get) Token: 0x060004F6 RID: 1270 RVA: 0x000155A3 File Offset: 0x000137A3
			public IControllerTemplateButton right
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateButton)this.acTYCHyynJioaZYURtFjlFvWaewDA[1];
				}
			}

			// Token: 0x17000167 RID: 359
			// (get) Token: 0x060004F7 RID: 1271 RVA: 0x00015525 File Offset: 0x00013725
			public IControllerTemplateButton down
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateButton)this.acTYCHyynJioaZYURtFjlFvWaewDA[2];
				}
			}

			// Token: 0x17000168 RID: 360
			// (get) Token: 0x060004F8 RID: 1272 RVA: 0x000155CD File Offset: 0x000137CD
			public IControllerTemplateButton left
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateButton)this.acTYCHyynJioaZYURtFjlFvWaewDA[3];
				}
			}

			// Token: 0x17000169 RID: 361
			// (get) Token: 0x060004F9 RID: 1273 RVA: 0x000155F7 File Offset: 0x000137F7
			public IControllerTemplateButton press
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateButton)this.acTYCHyynJioaZYURtFjlFvWaewDA[4];
				}
			}

			// Token: 0x04000351 RID: 849
			private const int SzJFRFDSnVfelopYeNYRnTmDKNMF = 0;

			// Token: 0x04000352 RID: 850
			private const int ZSLakJflHsFGxAmnDMNNcogCpVJhE = 1;

			// Token: 0x04000353 RID: 851
			private const int nnXWfrNFWzQJowDQCNnNtFDQgPUS = 2;

			// Token: 0x04000354 RID: 852
			private const int VglAMQSoTbXFumkMCixlgDKKuceoA = 3;

			// Token: 0x04000355 RID: 853
			private const int vXMCaZAphfLamihhLXCIwJMKXocX = 4;

			// Token: 0x04000356 RID: 854
			private const int YkASydSUzqSVYKTWHNlWPWKahhhr = 5;
		}

		// Token: 0x0200006F RID: 111
		internal sealed class iuGHsynPgnXcnztoGBqtCYusOnKN : ControllerTemplate.SzHRulsnUyjPHAYYXFcSZYLInFr, IControllerTemplateElement, IControllerTemplateThrottle
		{
			// Token: 0x060004FA RID: 1274 RVA: 0x00043EA8 File Offset: 0x000420A8
			private iuGHsynPgnXcnztoGBqtCYusOnKN(IControllerTemplate A_1, int A_2, string A_3, ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf[] A_4)
				: base(A_1, A_2, A_3, ControllerTemplateElementType.Throttle, A_4)
			{
				if (A_4.Length != 2)
				{
					throw new ArgumentException("elements.Length must be " + 2.ToString());
				}
			}

			// Token: 0x060004FB RID: 1275 RVA: 0x00015621 File Offset: 0x00013821
			internal iuGHsynPgnXcnztoGBqtCYusOnKN(IControllerTemplate A_1, int A_2, string A_3, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_4, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_5)
				: this(A_1, A_2, A_3, new ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf[] { A_4, A_5 })
			{
			}

			// Token: 0x1700016A RID: 362
			// (get) Token: 0x060004FC RID: 1276 RVA: 0x0001563C File Offset: 0x0001383C
			public float value
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0f;
					}
					return ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[0]).udLfbztssRwNWkrSJJJBWUYwbFD;
				}
			}

			// Token: 0x1700016B RID: 363
			// (get) Token: 0x060004FD RID: 1277 RVA: 0x0001566F File Offset: 0x0001386F
			public float valuePrev
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return 0f;
					}
					return ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[0]).gtFzyapwCtuHXuyDKWmwxyaiIFWL;
				}
			}

			// Token: 0x1700016C RID: 364
			// (get) Token: 0x060004FE RID: 1278 RVA: 0x000153E9 File Offset: 0x000135E9
			public IControllerTemplateAxis throttle
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateAxis)this.acTYCHyynJioaZYURtFjlFvWaewDA[0];
				}
			}

			// Token: 0x1700016D RID: 365
			// (get) Token: 0x060004FF RID: 1279 RVA: 0x000155A3 File Offset: 0x000137A3
			public IControllerTemplateButton minDetent
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateButton)this.acTYCHyynJioaZYURtFjlFvWaewDA[1];
				}
			}

			// Token: 0x04000357 RID: 855
			private const int tiddcCavRztciGBNmGOvylDdeDoIb = 0;

			// Token: 0x04000358 RID: 856
			private const int qEPtFzioxZASlcFGIHytKUegimdA = 1;

			// Token: 0x04000359 RID: 857
			private const int YkASydSUzqSVYKTWHNlWPWKahhhr = 2;
		}

		// Token: 0x02000070 RID: 112
		internal sealed class BQoaggdKaNPvudGWCJNWacctbZmcB : ControllerTemplate.SzHRulsnUyjPHAYYXFcSZYLInFr, IControllerTemplateElement, IControllerTemplateHat
		{
			// Token: 0x06000500 RID: 1280 RVA: 0x00043EE4 File Offset: 0x000420E4
			private BQoaggdKaNPvudGWCJNWacctbZmcB(IControllerTemplate A_1, int A_2, string A_3, ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf[] A_4)
				: base(A_1, A_2, A_3, ControllerTemplateElementType.Hat, A_4)
			{
				if (A_4.Length != 8)
				{
					throw new ArgumentException("elements.Length must be " + 8.ToString());
				}
			}

			// Token: 0x06000501 RID: 1281 RVA: 0x000156A2 File Offset: 0x000138A2
			internal BQoaggdKaNPvudGWCJNWacctbZmcB(IControllerTemplate A_1, int A_2, string A_3, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_4, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_5, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_6, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_7, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_8, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_9, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_10, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_11)
				: this(A_1, A_2, A_3, new ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf[] { A_4, A_5, A_6, A_7, A_8, A_9, A_10, A_11 })
			{
			}

			// Token: 0x1700016E RID: 366
			// (get) Token: 0x06000502 RID: 1282 RVA: 0x00043F20 File Offset: 0x00042120
			public Vector2 value
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return Vector2.zero;
					}
					Vector2 vector = default(Vector2);
					vector.y += ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[0]).udLfbztssRwNWkrSJJJBWUYwbFD;
					vector.x += ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[2]).udLfbztssRwNWkrSJJJBWUYwbFD;
					vector.y -= ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[4]).udLfbztssRwNWkrSJJJBWUYwbFD;
					vector.x -= ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[6]).udLfbztssRwNWkrSJJJBWUYwbFD;
					float num = ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[1]).udLfbztssRwNWkrSJJJBWUYwbFD;
					float num2 = ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[3]).udLfbztssRwNWkrSJJJBWUYwbFD;
					float num3 = ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[5]).udLfbztssRwNWkrSJJJBWUYwbFD;
					float num4 = ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[7]).udLfbztssRwNWkrSJJJBWUYwbFD;
					vector.x += num + num2 - num3 - num4;
					vector.y += num + num4 - num2 - num3;
					vector.x = MathTools.Clamp(vector.x, -1f, 1f);
					vector.y = MathTools.Clamp(vector.y, -1f, 1f);
					return vector;
				}
			}

			// Token: 0x1700016F RID: 367
			// (get) Token: 0x06000503 RID: 1283 RVA: 0x00044074 File Offset: 0x00042274
			public Vector2 valuePrev
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return Vector2.zero;
					}
					Vector2 vector = default(Vector2);
					vector.y += ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[0]).gtFzyapwCtuHXuyDKWmwxyaiIFWL;
					vector.x += ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[2]).gtFzyapwCtuHXuyDKWmwxyaiIFWL;
					vector.y -= ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[4]).gtFzyapwCtuHXuyDKWmwxyaiIFWL;
					vector.x -= ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[6]).gtFzyapwCtuHXuyDKWmwxyaiIFWL;
					float num = ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[1]).gtFzyapwCtuHXuyDKWmwxyaiIFWL;
					float num2 = ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[3]).gtFzyapwCtuHXuyDKWmwxyaiIFWL;
					float num3 = ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[5]).gtFzyapwCtuHXuyDKWmwxyaiIFWL;
					float num4 = ((ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe)this.acTYCHyynJioaZYURtFjlFvWaewDA[7]).gtFzyapwCtuHXuyDKWmwxyaiIFWL;
					vector.x += num + num2 - num3 - num4;
					vector.y += num + num4 - num2 - num3;
					vector.x = MathTools.Clamp(vector.x, -1f, 1f);
					vector.y = MathTools.Clamp(vector.y, -1f, 1f);
					return vector;
				}
			}

			// Token: 0x17000170 RID: 368
			// (get) Token: 0x06000504 RID: 1284 RVA: 0x00015579 File Offset: 0x00013779
			public IControllerTemplateButton up
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateButton)this.acTYCHyynJioaZYURtFjlFvWaewDA[0];
				}
			}

			// Token: 0x17000171 RID: 369
			// (get) Token: 0x06000505 RID: 1285 RVA: 0x000155A3 File Offset: 0x000137A3
			public IControllerTemplateButton upRight
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateButton)this.acTYCHyynJioaZYURtFjlFvWaewDA[1];
				}
			}

			// Token: 0x17000172 RID: 370
			// (get) Token: 0x06000506 RID: 1286 RVA: 0x00015525 File Offset: 0x00013725
			public IControllerTemplateButton right
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateButton)this.acTYCHyynJioaZYURtFjlFvWaewDA[2];
				}
			}

			// Token: 0x17000173 RID: 371
			// (get) Token: 0x06000507 RID: 1287 RVA: 0x000155CD File Offset: 0x000137CD
			public IControllerTemplateButton downRight
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateButton)this.acTYCHyynJioaZYURtFjlFvWaewDA[3];
				}
			}

			// Token: 0x17000174 RID: 372
			// (get) Token: 0x06000508 RID: 1288 RVA: 0x000155F7 File Offset: 0x000137F7
			public IControllerTemplateButton down
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateButton)this.acTYCHyynJioaZYURtFjlFvWaewDA[4];
				}
			}

			// Token: 0x17000175 RID: 373
			// (get) Token: 0x06000509 RID: 1289 RVA: 0x000156DB File Offset: 0x000138DB
			public IControllerTemplateButton downLeft
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateButton)this.acTYCHyynJioaZYURtFjlFvWaewDA[5];
				}
			}

			// Token: 0x17000176 RID: 374
			// (get) Token: 0x0600050A RID: 1290 RVA: 0x00015705 File Offset: 0x00013905
			public IControllerTemplateButton left
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateButton)this.acTYCHyynJioaZYURtFjlFvWaewDA[6];
				}
			}

			// Token: 0x17000177 RID: 375
			// (get) Token: 0x0600050B RID: 1291 RVA: 0x0001572F File Offset: 0x0001392F
			public IControllerTemplateButton upLeft
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateButton)this.acTYCHyynJioaZYURtFjlFvWaewDA[7];
				}
			}

			// Token: 0x0400035A RID: 858
			private const int SzJFRFDSnVfelopYeNYRnTmDKNMF = 0;

			// Token: 0x0400035B RID: 859
			private const int aqzpfiVYozeBYgiMyBqNfBEPuATNA = 1;

			// Token: 0x0400035C RID: 860
			private const int ZSLakJflHsFGxAmnDMNNcogCpVJhE = 2;

			// Token: 0x0400035D RID: 861
			private const int ThtHNFAYJxVbBFHMVABkjRlvdsMn = 3;

			// Token: 0x0400035E RID: 862
			private const int nnXWfrNFWzQJowDQCNnNtFDQgPUS = 4;

			// Token: 0x0400035F RID: 863
			private const int VIzRCNUvsFaEFlvZSIWotkKetIOX = 5;

			// Token: 0x04000360 RID: 864
			private const int VglAMQSoTbXFumkMCixlgDKKuceoA = 6;

			// Token: 0x04000361 RID: 865
			private const int gMCkinQWCWsxGWUuKJoQgaRMkbKy = 7;

			// Token: 0x04000362 RID: 866
			private const int YkASydSUzqSVYKTWHNlWPWKahhhr = 8;
		}

		// Token: 0x02000071 RID: 113
		internal sealed class FbdFzTMRNKGufsvMiKeQSzzhAJNN : ControllerTemplate.eKIdgKmHPjqEitdqmXLmuQGqkbtH, IControllerTemplateElement, IControllerTemplateYoke
		{
			// Token: 0x0600050C RID: 1292 RVA: 0x00015759 File Offset: 0x00013959
			private FbdFzTMRNKGufsvMiKeQSzzhAJNN(IControllerTemplate A_1, int A_2, string A_3, ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf[] A_4)
				: base(A_1, A_2, A_3, ControllerTemplateElementType.Yoke, A_4)
			{
			}

			// Token: 0x0600050D RID: 1293 RVA: 0x000441C8 File Offset: 0x000423C8
			internal FbdFzTMRNKGufsvMiKeQSzzhAJNN(IControllerTemplate A_1, int A_2, string A_3, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_4, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_5)
				: base(A_1, A_2, A_3, ControllerTemplateElementType.Yoke, new ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf[] { A_4, A_5 })
			{
			}

			// Token: 0x17000178 RID: 376
			// (get) Token: 0x0600050E RID: 1294 RVA: 0x000153E9 File Offset: 0x000135E9
			public IControllerTemplateAxis rotation
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateAxis)this.acTYCHyynJioaZYURtFjlFvWaewDA[0];
				}
			}

			// Token: 0x17000179 RID: 377
			// (get) Token: 0x0600050F RID: 1295 RVA: 0x00015413 File Offset: 0x00013613
			public IControllerTemplateAxis pushPull
			{
				get
				{
					if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
					{
						ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
						return null;
					}
					return (IControllerTemplateAxis)this.acTYCHyynJioaZYURtFjlFvWaewDA[1];
				}
			}

			// Token: 0x04000363 RID: 867
			private new const int YkASydSUzqSVYKTWHNlWPWKahhhr = 2;
		}

		// Token: 0x02000072 RID: 114
		internal sealed class pUmUPSaGCpiJfKtpeZdFkODTMiMyA : ControllerTemplate.KUydKftbjdtZNBanDjJyejNPWdCh, IControllerTemplateElement, IControllerTemplateStick6D
		{
			// Token: 0x06000510 RID: 1296 RVA: 0x00015767 File Offset: 0x00013967
			private pUmUPSaGCpiJfKtpeZdFkODTMiMyA(IControllerTemplate A_1, int A_2, string A_3, ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf[] A_4)
				: base(A_1, A_2, A_3, ControllerTemplateElementType.Stick6D, A_4)
			{
			}

			// Token: 0x06000511 RID: 1297 RVA: 0x000441F0 File Offset: 0x000423F0
			internal pUmUPSaGCpiJfKtpeZdFkODTMiMyA(IControllerTemplate A_1, int A_2, string A_3, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_4, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_5, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_6, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_7, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_8, ControllerTemplate.caDaJTnyUBjVReKMenQAgchJqlFe A_9)
				: base(A_1, A_2, A_3, ControllerTemplateElementType.Stick6D, new ControllerTemplate.wJQniIydxwsaPGNLOfYXKQPjrBuf[] { A_4, A_5, A_6, A_7, A_8, A_9 })
			{
			}

			// Token: 0x04000364 RID: 868
			private new const int YkASydSUzqSVYKTWHNlWPWKahhhr = 6;
		}

		// Token: 0x02000073 RID: 115
		internal class POGPgsRdIyiHDqGmcGWbePWvTdtx
		{
			// Token: 0x06000512 RID: 1298 RVA: 0x00015776 File Offset: 0x00013976
			public POGPgsRdIyiHDqGmcGWbePWvTdtx(IControllerElementTarget A_1, Controller.Element A_2)
			{
				this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP = A_2;
				this.VZYIYEXtxwuCcbyIvjnMiefmaupr = A_1;
			}

			// Token: 0x1700017A RID: 378
			// (get) Token: 0x06000513 RID: 1299 RVA: 0x0004422C File Offset: 0x0004242C
			public bool yIVVQBUACbHIlPVHbiMYrxrNLjay
			{
				get
				{
					if (this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP == null)
					{
						return false;
					}
					ControllerElementType type = this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP.type;
					if (type != ControllerElementType.Axis)
					{
						if (type == ControllerElementType.Button)
						{
							return (this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP as Controller.Button).value;
						}
					}
					else
					{
						float value = (this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP as Controller.Axis).value;
						switch (this.VZYIYEXtxwuCcbyIvjnMiefmaupr.axisRange)
						{
						case AxisRange.Full:
							if (value > 0.01f)
							{
								return true;
							}
							if (value < -0.01f)
							{
								return true;
							}
							break;
						case AxisRange.Positive:
							if (value > 0.01f)
							{
								return true;
							}
							break;
						case AxisRange.Negative:
							if (value < -0.01f)
							{
								return true;
							}
							break;
						}
					}
					return false;
				}
			}

			// Token: 0x1700017B RID: 379
			// (get) Token: 0x06000514 RID: 1300 RVA: 0x000442C4 File Offset: 0x000424C4
			public bool qQpPBZNlmeEhyNliChKTInnwolgK
			{
				get
				{
					if (this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP == null)
					{
						return false;
					}
					ControllerElementType type = this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP.type;
					if (type != ControllerElementType.Axis)
					{
						if (type == ControllerElementType.Button)
						{
							return (this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP as Controller.Button).valuePrev;
						}
					}
					else
					{
						float valuePrev = (this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP as Controller.Axis).valuePrev;
						switch (this.VZYIYEXtxwuCcbyIvjnMiefmaupr.axisRange)
						{
						case AxisRange.Full:
							if (valuePrev > 0.01f)
							{
								return true;
							}
							if (valuePrev < -0.01f)
							{
								return true;
							}
							break;
						case AxisRange.Positive:
							if (valuePrev > 0.01f)
							{
								return true;
							}
							break;
						case AxisRange.Negative:
							if (valuePrev < -0.01f)
							{
								return true;
							}
							break;
						}
					}
					return false;
				}
			}

			// Token: 0x1700017C RID: 380
			// (get) Token: 0x06000515 RID: 1301 RVA: 0x0004435C File Offset: 0x0004255C
			public bool cxKVlpPJnALPnFwgzCnbDwWMMgMo
			{
				get
				{
					if (this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP == null)
					{
						return false;
					}
					ControllerElementType type = this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP.type;
					if (type == ControllerElementType.Button)
					{
						return (this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP as Controller.Button).justPressed;
					}
					return type == ControllerElementType.Axis && MathTools.Abs(this.udLfbztssRwNWkrSJJJBWUYwbFD) > 0.01f && MathTools.Abs(this.gtFzyapwCtuHXuyDKWmwxyaiIFWL) <= 0.01f;
				}
			}

			// Token: 0x1700017D RID: 381
			// (get) Token: 0x06000516 RID: 1302 RVA: 0x000443C0 File Offset: 0x000425C0
			public bool pZadWQrVOheCzjkmoWREECEIMrQC
			{
				get
				{
					if (this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP == null)
					{
						return false;
					}
					ControllerElementType type = this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP.type;
					if (type == ControllerElementType.Button)
					{
						return (this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP as Controller.Button).justReleased;
					}
					return type == ControllerElementType.Axis && MathTools.Abs(this.udLfbztssRwNWkrSJJJBWUYwbFD) <= 0.01f && MathTools.Abs(this.gtFzyapwCtuHXuyDKWmwxyaiIFWL) > 0.01f;
				}
			}

			// Token: 0x1700017E RID: 382
			// (get) Token: 0x06000517 RID: 1303 RVA: 0x00044424 File Offset: 0x00042624
			public float udLfbztssRwNWkrSJJJBWUYwbFD
			{
				get
				{
					if (this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP == null)
					{
						return 0f;
					}
					ControllerElementType type = this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP.type;
					if (type != ControllerElementType.Axis)
					{
						if (type == ControllerElementType.Button)
						{
							if (!(this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP as Controller.Button).value)
							{
								return 0f;
							}
							return 1f;
						}
					}
					else
					{
						float value = (this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP as Controller.Axis).value;
						switch (this.VZYIYEXtxwuCcbyIvjnMiefmaupr.axisRange)
						{
						case AxisRange.Full:
							return value;
						case AxisRange.Positive:
							if (value > 0f)
							{
								return value;
							}
							break;
						case AxisRange.Negative:
							if (value < 0f)
							{
								return value;
							}
							break;
						}
					}
					return 0f;
				}
			}

			// Token: 0x1700017F RID: 383
			// (get) Token: 0x06000518 RID: 1304 RVA: 0x000444BC File Offset: 0x000426BC
			public float gtFzyapwCtuHXuyDKWmwxyaiIFWL
			{
				get
				{
					if (this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP == null)
					{
						return 0f;
					}
					ControllerElementType type = this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP.type;
					if (type != ControllerElementType.Axis)
					{
						if (type == ControllerElementType.Button)
						{
							if (!(this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP as Controller.Button).valuePrev)
							{
								return 0f;
							}
							return 1f;
						}
					}
					else
					{
						float valuePrev = (this.HOpHqYdNzEQJgGBVzNTZGgFbcnaP as Controller.Axis).valuePrev;
						switch (this.VZYIYEXtxwuCcbyIvjnMiefmaupr.axisRange)
						{
						case AxisRange.Full:
							return valuePrev;
						case AxisRange.Positive:
							if (valuePrev > 0f)
							{
								return valuePrev;
							}
							break;
						case AxisRange.Negative:
							if (valuePrev < 0f)
							{
								return valuePrev;
							}
							break;
						}
					}
					return 0f;
				}
			}

			// Token: 0x06000519 RID: 1305 RVA: 0x0001578C File Offset: 0x0001398C
			public static ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx oCqyOkBMTjujaNPunypvaiOHpJWL()
			{
				return new ControllerTemplate.POGPgsRdIyiHDqGmcGWbePWvTdtx(lmkdoADpBIptybpFoZYnzosbkFuL.oCqyOkBMTjujaNPunypvaiOHpJWL(), null);
			}

			// Token: 0x04000365 RID: 869
			public readonly Controller.Element HOpHqYdNzEQJgGBVzNTZGgFbcnaP;

			// Token: 0x04000366 RID: 870
			public readonly IControllerElementTarget VZYIYEXtxwuCcbyIvjnMiefmaupr;
		}

		// Token: 0x02000074 RID: 116
		internal class fChechaAhpLnDyPvmmtssssNvtkc
		{
			// Token: 0x0600051A RID: 1306 RVA: 0x00015799 File Offset: 0x00013999
			public fChechaAhpLnDyPvmmtssssNvtkc(Controller A_1, IHardwareControllerTemplateMap_Internal A_2)
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException("controller");
				}
				if (A_2 == null)
				{
					throw new ArgumentNullException("templateMap");
				}
				this.RSWmlfbhZHOlNoAFouVXPmljbOsJA = A_1;
				this.OzwFkJJHmuZMkmkSgBoAjtNflwCSA = A_2;
			}

			// Token: 0x04000367 RID: 871
			public readonly Controller RSWmlfbhZHOlNoAFouVXPmljbOsJA;

			// Token: 0x04000368 RID: 872
			public readonly IHardwareControllerTemplateMap_Internal OzwFkJJHmuZMkmkSgBoAjtNflwCSA;
		}
	}
}
