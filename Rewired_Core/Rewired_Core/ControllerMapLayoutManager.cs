using System;
using System.Collections;
using System.Collections.Generic;
using Rewired.Interfaces;
using Rewired.Utils;
using Rewired.Utils.Attributes;
using Rewired.Utils.Classes.Data;
using Rewired.Utils.Interfaces;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000112 RID: 274
	public sealed class ControllerMapLayoutManager
	{
		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000A68 RID: 2664 RVA: 0x0001949D File Offset: 0x0001769D
		// (remove) Token: 0x06000A69 RID: 2665 RVA: 0x000194B6 File Offset: 0x000176B6
		internal event Action TcoLiMZlgfcAtdwCXLyXKLFteufs
		{
			add
			{
				this.ZTFfRbdUsdMFWyPmsBYFTlUXsVILA = (Action)Delegate.Combine(this.ZTFfRbdUsdMFWyPmsBYFTlUXsVILA, value);
			}
			remove
			{
				this.ZTFfRbdUsdMFWyPmsBYFTlUXsVILA = (Action)Delegate.Remove(this.ZTFfRbdUsdMFWyPmsBYFTlUXsVILA, value);
			}
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x000532D4 File Offset: 0x000514D4
		internal ControllerMapLayoutManager(Player A_1, ControllerMapLayoutManager.nOtansuTQNETpiIAFLyWZtWaFGBxA A_2)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("player");
			}
			if (A_2 == null)
			{
				throw new ArgumentNullException("startingSettings");
			}
			this.TJBlqEMqdAobgIXGnGqmmgxkkdye = ReInput.id;
			this.QaljervSvuxmICbEOiUSoQoSsfGA = A_1;
			this.AOpCjnEDxhlvXTgUcnbhwHUKSMiqA = A_2;
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x000194CF File Offset: 0x000176CF
		// (set) Token: 0x06000A6C RID: 2668 RVA: 0x000194D7 File Offset: 0x000176D7
		public bool enabled
		{
			get
			{
				return this.rxtlvrHnUnMbylxERfREDYZtKkxg;
			}
			set
			{
				this.rxtlvrHnUnMbylxERfREDYZtKkxg = value;
				if (value)
				{
					this.Apply();
				}
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x000194E9 File Offset: 0x000176E9
		// (set) Token: 0x06000A6E RID: 2670 RVA: 0x000194F1 File Offset: 0x000176F1
		public bool loadFromUserDataStore
		{
			get
			{
				return this.hOdZxYNdQOAxWKeaEYQupkEocaqkA;
			}
			set
			{
				this.hOdZxYNdQOAxWKeaEYQupkEocaqkA = value;
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000A6F RID: 2671 RVA: 0x000194FA File Offset: 0x000176FA
		// (set) Token: 0x06000A70 RID: 2672 RVA: 0x00019502 File Offset: 0x00017702
		public List<ControllerMapLayoutManager.RuleSet> ruleSets
		{
			get
			{
				return this.ZicVTTVPmdWzzWclbaPmbLQFgqZgA;
			}
			set
			{
				if (value == null)
				{
					value = new List<ControllerMapLayoutManager.RuleSet>();
				}
				this.ZicVTTVPmdWzzWclbaPmbLQFgqZgA = value;
			}
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x00053324 File Offset: 0x00051524
		public void Apply()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			Action ztffRbdUsdMFWyPmsBYFTlUXsVILA = this.ZTFfRbdUsdMFWyPmsBYFTlUXsVILA;
			if (ztffRbdUsdMFWyPmsBYFTlUXsVILA != null)
			{
				ztffRbdUsdMFWyPmsBYFTlUXsVILA.Invoke();
			}
			if (!this.rxtlvrHnUnMbylxERfREDYZtKkxg)
			{
				return;
			}
			if (this.ZicVTTVPmdWzzWclbaPmbLQFgqZgA == null)
			{
				return;
			}
			int count = this.ZicVTTVPmdWzzWclbaPmbLQFgqZgA.Count;
			if (count == 0)
			{
				return;
			}
			using (TempListPool.TList<ControllerMap> tlist = TempListPool.GetTList<ControllerMap>())
			{
				List<ControllerMap> list = tlist.list;
				using (TempListPool.TList<Controller> tlist2 = TempListPool.GetTList<Controller>())
				{
					List<Controller> list2 = tlist2.list;
					if (!list2.Contains(ReInput.controllers.Keyboard))
					{
						list2.Add(ReInput.controllers.Keyboard);
					}
					if (!list2.Contains(ReInput.controllers.Mouse))
					{
						list2.Add(ReInput.controllers.Mouse);
					}
					this.QaljervSvuxmICbEOiUSoQoSsfGA.controllers.maps.GetAllMaps(list);
					list2.AddRange(this.QaljervSvuxmICbEOiUSoQoSsfGA.controllers.Controllers);
					IControllerMapStore controllerMapStore = ReInput.userDataStore as IControllerMapStore;
					for (int i = 0; i < count; i++)
					{
						ControllerMapLayoutManager.RuleSet ruleSet = this.ZicVTTVPmdWzzWclbaPmbLQFgqZgA[i];
						if (ruleSet != null && ruleSet.enabled)
						{
							int count2 = ruleSet.Count;
							for (int j = 0; j < count2; j++)
							{
								ControllerMapLayoutManager.Rule rule = ruleSet[j];
								if (rule != null && rule.isValid)
								{
									for (int k = list.Count - 1; k >= 0; k--)
									{
										ControllerMap controllerMap = list[k];
										if (rule.controllerSetSelector.Matches(controllerMap.controller) && ArrayTools.Contains<int>(rule.categoryIds, controllerMap.categoryId) && controllerMap.layoutId != rule.layoutId)
										{
											list.RemoveAt(k);
											this.QaljervSvuxmICbEOiUSoQoSsfGA.controllers.maps.RemoveMap(controllerMap.controllerType, controllerMap.controllerId, controllerMap.id);
										}
									}
									foreach (Controller controller in this.QaljervSvuxmICbEOiUSoQoSsfGA.controllers.Controllers)
									{
										if (rule.controllerSetSelector.Matches(controller))
										{
											int[] categoryIds = rule.categoryIds;
											for (int l = 0; l < categoryIds.Length; l++)
											{
												ControllerMap controllerMap2 = this.QaljervSvuxmICbEOiUSoQoSsfGA.controllers.maps.GetMap(controller, categoryIds[l], rule.layoutId);
												if (controllerMap2 == null)
												{
													if (this.hOdZxYNdQOAxWKeaEYQupkEocaqkA && controllerMapStore != null)
													{
														try
														{
															controllerMap2 = controllerMapStore.LoadControllerMap(this.QaljervSvuxmICbEOiUSoQoSsfGA.id, controller.identifier, categoryIds[l], rule.layoutId);
														}
														catch (Exception ex)
														{
															ReInput.HandleExternalInterfaceException(typeof(ControllerMapLayoutManager).Name, ex);
														}
														if (controllerMap2 != null)
														{
															this.QaljervSvuxmICbEOiUSoQoSsfGA.controllers.maps.AddMap(controller, controllerMap2);
															goto IL_02E7;
														}
													}
													this.QaljervSvuxmICbEOiUSoQoSsfGA.controllers.maps.LoadMap(controller.type, controller.id, categoryIds[l], rule.layoutId, true);
												}
												IL_02E7:;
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

		// Token: 0x06000A72 RID: 2674 RVA: 0x000536DC File Offset: 0x000518DC
		public void LoadDefaults()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			List<ControllerMapLayoutManager.RuleSet> list = new List<ControllerMapLayoutManager.RuleSet>();
			int num = ((this.AOpCjnEDxhlvXTgUcnbhwHUKSMiqA != null && this.AOpCjnEDxhlvXTgUcnbhwHUKSMiqA.pvnMJoGjOjnfwqtjlZfnhdTIiwxB != null) ? this.AOpCjnEDxhlvXTgUcnbhwHUKSMiqA.pvnMJoGjOjnfwqtjlZfnhdTIiwxB.Length : 0);
			for (int i = 0; i < num; i++)
			{
				ControllerMapLayoutManager.RuleSet controllerMapLayoutManagerRuleSetInstance = ReInput.mapping.GetControllerMapLayoutManagerRuleSetInstance(this.AOpCjnEDxhlvXTgUcnbhwHUKSMiqA.pvnMJoGjOjnfwqtjlZfnhdTIiwxB[i].NHvzsbMPCSvpkuzvqSnibRBvdYiN);
				if (controllerMapLayoutManagerRuleSetInstance == null)
				{
					Logger.LogError("Invalid Layout Manager Rule Set is assigned to Player. This should not be possible. If you are seeing this error, this is a sign of serialized data corruption, usually caused by a bad source control merge.");
				}
				else
				{
					controllerMapLayoutManagerRuleSetInstance.enabled = this.AOpCjnEDxhlvXTgUcnbhwHUKSMiqA.pvnMJoGjOjnfwqtjlZfnhdTIiwxB[i].qDOCzSfOnMffBhcMqQcuUIeAKcOO;
					list.Add(controllerMapLayoutManagerRuleSetInstance);
				}
			}
			if (this.AOpCjnEDxhlvXTgUcnbhwHUKSMiqA != null)
			{
				this.rxtlvrHnUnMbylxERfREDYZtKkxg = this.AOpCjnEDxhlvXTgUcnbhwHUKSMiqA.jNpsvFDyOGAuKJHyCibwUJkWEOPf;
				this.hOdZxYNdQOAxWKeaEYQupkEocaqkA = this.AOpCjnEDxhlvXTgUcnbhwHUKSMiqA.KdHSLzaBtBlmJVAqmGfZGTOhdnYVA;
			}
			this.ZicVTTVPmdWzzWclbaPmbLQFgqZgA = list;
			this.Apply();
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x000537C0 File Offset: 0x000519C0
		public string ToXmlString()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return string.Empty;
			}
			string text;
			try
			{
				text = this.OJELLTcbTjFhSTQFZfrZDCWoifPjb().ToXmlString(true);
			}
			catch (Exception ex)
			{
				Logger.LogWarning("Error writing " + base.GetType().Name + " to XML. " + ex.Message);
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x0005383C File Offset: 0x00051A3C
		public string ToJsonString()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return string.Empty;
			}
			string text;
			try
			{
				text = this.OJELLTcbTjFhSTQFZfrZDCWoifPjb().ToJsonString();
			}
			catch (Exception ex)
			{
				Logger.LogWarning("Error writing " + base.GetType().Name + " to JSON. " + ex.Message);
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x000538B8 File Offset: 0x00051AB8
		public bool ImportXml(string xmlString)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			bool flag;
			try
			{
				this.xvjEpchaKEbiUHSDNCdUFCQfqFiEB(SerializedObject.FromXml(base.GetType(), xmlString));
				this.Apply();
				flag = true;
			}
			catch (Exception ex)
			{
				Logger.LogError("Error importing " + base.GetType().Name + " data from XML. " + ex.Message);
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x0005393C File Offset: 0x00051B3C
		public bool ImportJson(string jsonString)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			bool flag;
			try
			{
				this.xvjEpchaKEbiUHSDNCdUFCQfqFiEB(SerializedObject.FromJson(base.GetType(), jsonString));
				this.Apply();
				flag = true;
			}
			catch (Exception ex)
			{
				Logger.LogError("Error importing " + base.GetType().Name + " data from JSON. " + ex.Message);
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x000539C0 File Offset: 0x00051BC0
		private SerializedObject OJELLTcbTjFhSTQFZfrZDCWoifPjb()
		{
			SerializedObject serializedObject = new SerializedObject(base.GetType(), SerializedObject.ObjectType.Object);
			this.pFVQOtgFncFGEWHPrisDJFpuUFSSA(serializedObject);
			return serializedObject;
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x000539E4 File Offset: 0x00051BE4
		private void pFVQOtgFncFGEWHPrisDJFpuUFSSA(SerializedObject A_1)
		{
			if (A_1.xmlInfo == null)
			{
				A_1.xmlInfo = new SerializedObject.XmlInfo();
			}
			A_1.Add<int>("dataVersion", 1, SerializedObject.FieldOptions.ExculdeFromXml);
			A_1.xmlInfo.attributes.Add(new SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas
			{
				RIvUnhOoLgGRqvqnaPPwnhzDAlHn = "dataVersion",
				tkanFLmeRPeexFzEtxjzudHDkIbNA = 1.ToString()
			});
			A_1.xmlInfo.attributes.Add(new SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas
			{
				jSQaoMdUbcZHdjuyEZNmSRNtEtrCb = "xmlns",
				RIvUnhOoLgGRqvqnaPPwnhzDAlHn = "xsi",
				ShvZpgLDzWtPyvvsPCGDGlWtqlYc = null,
				tkanFLmeRPeexFzEtxjzudHDkIbNA = "http://www.w3.org/2001/XMLSchema-instance"
			});
			A_1.xmlInfo.attributes.Add(new SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas
			{
				jSQaoMdUbcZHdjuyEZNmSRNtEtrCb = "xsi",
				RIvUnhOoLgGRqvqnaPPwnhzDAlHn = "schemaLocation",
				ShvZpgLDzWtPyvvsPCGDGlWtqlYc = null,
				tkanFLmeRPeexFzEtxjzudHDkIbNA = string.Format("{0} {1}{2}{3}{4}{5}", new object[]
				{
					"http://guavaman.com/rewired",
					"http://guavaman.com/schemas/rewired/",
					"1.0",
					"/",
					base.GetType().Name,
					".xsd"
				})
			});
			A_1.Add<bool>("enabled", this.rxtlvrHnUnMbylxERfREDYZtKkxg, SerializedObject.FieldOptions.None);
			A_1.Add<bool>("loadFromUserDataStore", this.hOdZxYNdQOAxWKeaEYQupkEocaqkA, SerializedObject.FieldOptions.None);
			A_1.Add<List<ControllerMapLayoutManager.RuleSet>>("ruleSets", this.ZicVTTVPmdWzzWclbaPmbLQFgqZgA, SerializedObject.FieldOptions.None);
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x00053B34 File Offset: 0x00051D34
		private bool xvjEpchaKEbiUHSDNCdUFCQfqFiEB(SerializedObject A_1)
		{
			this.rxtlvrHnUnMbylxERfREDYZtKkxg = false;
			this.ZicVTTVPmdWzzWclbaPmbLQFgqZgA = null;
			A_1.TryGetDeserializedValueByRef<bool>("enabled", ref this.rxtlvrHnUnMbylxERfREDYZtKkxg);
			A_1.TryGetDeserializedValueByRef<bool>("loadFromUserDataStore", ref this.hOdZxYNdQOAxWKeaEYQupkEocaqkA);
			List<ControllerMapLayoutManager.RuleSet> list = new List<ControllerMapLayoutManager.RuleSet>();
			A_1.TryGetDeserializedValueByRef<List<ControllerMapLayoutManager.RuleSet>>("ruleSets", ref list);
			this.ZicVTTVPmdWzzWclbaPmbLQFgqZgA = list;
			return true;
		}

		// Token: 0x04000755 RID: 1877
		private bool rxtlvrHnUnMbylxERfREDYZtKkxg;

		// Token: 0x04000756 RID: 1878
		private bool hOdZxYNdQOAxWKeaEYQupkEocaqkA = true;

		// Token: 0x04000757 RID: 1879
		private Player QaljervSvuxmICbEOiUSoQoSsfGA;

		// Token: 0x04000758 RID: 1880
		private ControllerMapLayoutManager.nOtansuTQNETpiIAFLyWZtWaFGBxA AOpCjnEDxhlvXTgUcnbhwHUKSMiqA;

		// Token: 0x04000759 RID: 1881
		private readonly int TJBlqEMqdAobgIXGnGqmmgxkkdye;

		// Token: 0x0400075A RID: 1882
		private List<ControllerMapLayoutManager.RuleSet> ZicVTTVPmdWzzWclbaPmbLQFgqZgA;

		// Token: 0x0400075B RID: 1883
		private Action ZTFfRbdUsdMFWyPmsBYFTlUXsVILA;

		// Token: 0x02000113 RID: 275
		internal class nOtansuTQNETpiIAFLyWZtWaFGBxA
		{
			// Token: 0x06000A7A RID: 2682 RVA: 0x00019515 File Offset: 0x00017715
			public nOtansuTQNETpiIAFLyWZtWaFGBxA(bool A_1, bool A_2, qYZGSNhzhfHBsaddbKpVGUusyOYD[] A_3)
			{
				this.jNpsvFDyOGAuKJHyCibwUJkWEOPf = A_1;
				this.KdHSLzaBtBlmJVAqmGfZGTOhdnYVA = A_2;
				this.pvnMJoGjOjnfwqtjlZfnhdTIiwxB = A_3;
			}

			// Token: 0x0400075C RID: 1884
			public bool jNpsvFDyOGAuKJHyCibwUJkWEOPf;

			// Token: 0x0400075D RID: 1885
			public bool KdHSLzaBtBlmJVAqmGfZGTOhdnYVA;

			// Token: 0x0400075E RID: 1886
			public qYZGSNhzhfHBsaddbKpVGUusyOYD[] pvnMJoGjOjnfwqtjlZfnhdTIiwxB;
		}

		// Token: 0x02000114 RID: 276
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Preserve]
		[Serializable]
		public sealed class Rule : IDeepCloneable
		{
			// Token: 0x06000A7B RID: 2683 RVA: 0x00019532 File Offset: 0x00017732
			public Rule()
			{
				this._categoryIds = EmptyObjects<int>.array;
				this._layoutId = -1;
				this._controllerSetSelector = new ControllerSetSelector(ControllerSetSelector.Type.ControllerType);
			}

			// Token: 0x06000A7C RID: 2684 RVA: 0x00053B90 File Offset: 0x00051D90
			public Rule(ControllerMapLayoutManager.Rule A_1)
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException("source");
				}
				this._tag = A_1._tag;
				this._categoryIds = ArrayTools.ShallowCopy<int>(A_1._categoryIds);
				this._layoutId = A_1._layoutId;
				this._controllerSetSelector = MiscTools.DeepClone<ControllerSetSelector>(A_1._controllerSetSelector);
				this._preInitCategoryNames = ArrayTools.ShallowCopy<string>(A_1._preInitCategoryNames);
				this._preInitLayoutName = A_1._preInitLayoutName;
			}

			// Token: 0x06000A7D RID: 2685 RVA: 0x00019558 File Offset: 0x00017758
			internal Rule(string A_1, int[] A_2, int A_3, ControllerSetSelector A_4)
			{
				this._tag = A_1;
				this._categoryIds = A_2;
				this._layoutId = A_3;
				this._controllerSetSelector = A_4;
			}

			// Token: 0x1700030A RID: 778
			// (get) Token: 0x06000A7E RID: 2686 RVA: 0x0001957D File Offset: 0x0001777D
			// (set) Token: 0x06000A7F RID: 2687 RVA: 0x00019585 File Offset: 0x00017785
			public string tag
			{
				get
				{
					return this._tag;
				}
				set
				{
					this._tag = value;
				}
			}

			// Token: 0x1700030B RID: 779
			// (get) Token: 0x06000A80 RID: 2688 RVA: 0x00053C08 File Offset: 0x00051E08
			// (set) Token: 0x06000A81 RID: 2689 RVA: 0x00053C30 File Offset: 0x00051E30
			public ControllerSetSelector controllerSetSelector
			{
				get
				{
					ControllerSetSelector controllerSetSelector;
					if ((controllerSetSelector = this._controllerSetSelector) == null)
					{
						controllerSetSelector = (this._controllerSetSelector = new ControllerSetSelector(ControllerSetSelector.Type.ControllerType));
					}
					return controllerSetSelector;
				}
				set
				{
					if (value == null)
					{
						value = new ControllerSetSelector(ControllerSetSelector.Type.ControllerType);
					}
					if (!value.HeVPfYMwHxoOWOhIBidqYIanFgGfA)
					{
						Logger.LogError(value.type.ToString() + " is not allowed. Each Controller Type has its own unique Layouts and a single Layout cannot be set for all Controller Types. ControllerSelector.type has been changed to ControllerSelector.Type.ControllerType.", true);
						value.type = ControllerSetSelector.Type.ControllerType;
					}
					this._controllerSetSelector = value;
				}
			}

			// Token: 0x1700030C RID: 780
			// (get) Token: 0x06000A82 RID: 2690 RVA: 0x0001958E File Offset: 0x0001778E
			// (set) Token: 0x06000A83 RID: 2691 RVA: 0x000195B1 File Offset: 0x000177B1
			public int categoryId
			{
				get
				{
					this.Initialize();
					if (this._categoryIds == null || this._categoryIds.Length == 0)
					{
						return -1;
					}
					return this.categoryIds[0];
				}
				set
				{
					if (value < 0)
					{
						this._categoryIds = EmptyObjects<int>.array;
					}
					else
					{
						if (this._categoryIds == null || this._categoryIds.Length == 0)
						{
							this._categoryIds = new int[1];
						}
						this._categoryIds[0] = value;
					}
					this._preInitCategoryNames = null;
				}
			}

			// Token: 0x1700030D RID: 781
			// (get) Token: 0x06000A84 RID: 2692 RVA: 0x00053C84 File Offset: 0x00051E84
			// (set) Token: 0x06000A85 RID: 2693 RVA: 0x000195F1 File Offset: 0x000177F1
			public int[] categoryIds
			{
				get
				{
					this.Initialize();
					int[] array;
					if ((array = this._categoryIds) == null)
					{
						array = (this._categoryIds = EmptyObjects<int>.array);
					}
					return array;
				}
				set
				{
					if (value == null)
					{
						value = EmptyObjects<int>.array;
					}
					this._categoryIds = value;
					this._preInitCategoryNames = null;
				}
			}

			// Token: 0x1700030E RID: 782
			// (get) Token: 0x06000A86 RID: 2694 RVA: 0x0001960B File Offset: 0x0001780B
			// (set) Token: 0x06000A87 RID: 2695 RVA: 0x00019619 File Offset: 0x00017819
			public int layoutId
			{
				get
				{
					this.Initialize();
					return this._layoutId;
				}
				set
				{
					if (value < 0)
					{
						value = -1;
					}
					this._layoutId = value;
					this._preInitLayoutName = null;
				}
			}

			// Token: 0x1700030F RID: 783
			// (get) Token: 0x06000A88 RID: 2696 RVA: 0x00053CB0 File Offset: 0x00051EB0
			// (set) Token: 0x06000A89 RID: 2697 RVA: 0x00053D1C File Offset: 0x00051F1C
			public string categoryName
			{
				get
				{
					if (!ReInput.isReady)
					{
						if (this._preInitCategoryNames == null || this._preInitCategoryNames.Length == 0)
						{
							return null;
						}
						return this._preInitCategoryNames[0];
					}
					else
					{
						this.Initialize();
						if (this._categoryIds == null || this._categoryIds.Length == 0)
						{
							return null;
						}
						InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(this._categoryIds[0]);
						if (mapCategory == null)
						{
							return "INVALID";
						}
						return mapCategory.name;
					}
				}
				set
				{
					if (!ReInput.isReady)
					{
						object obj;
						if (string.IsNullOrEmpty(value))
						{
							obj = null;
						}
						else
						{
							(obj = new string[1])[0] = value;
						}
						this._preInitCategoryNames = obj;
						this._categoryIds = EmptyObjects<int>.array;
						return;
					}
					if (string.IsNullOrEmpty(value))
					{
						this._preInitCategoryNames = null;
						this._categoryIds = EmptyObjects<int>.array;
						return;
					}
					int mapCategoryId = ReInput.mapping.GetMapCategoryId(value);
					if (mapCategoryId >= 0)
					{
						this.categoryId = mapCategoryId;
						return;
					}
					Logger.LogWarning("Map Category \"" + value + "\" does not exist.");
				}
			}

			// Token: 0x17000310 RID: 784
			// (get) Token: 0x06000A8A RID: 2698 RVA: 0x00053DA0 File Offset: 0x00051FA0
			// (set) Token: 0x06000A8B RID: 2699 RVA: 0x00053E28 File Offset: 0x00052028
			public string[] categoryNames
			{
				get
				{
					if (!ReInput.isReady)
					{
						if (this._preInitCategoryNames == null)
						{
							return EmptyObjects<string>.array;
						}
						return this._preInitCategoryNames;
					}
					else
					{
						this.Initialize();
						if (this._categoryIds == null)
						{
							return EmptyObjects<string>.array;
						}
						string[] array = new string[this._categoryIds.Length];
						for (int i = 0; i < this._categoryIds.Length; i++)
						{
							InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(this._categoryIds[i]);
							array[i] = ((mapCategory != null) ? mapCategory.name : "INVALID");
						}
						return array;
					}
				}
				set
				{
					if (!ReInput.isReady)
					{
						this._preInitCategoryNames = ((value != null && value.Length != 0) ? value : null);
						this._categoryIds = EmptyObjects<int>.array;
						return;
					}
					if (value == null || value.Length == 0)
					{
						this._preInitCategoryNames = null;
						this._categoryIds = EmptyObjects<int>.array;
						return;
					}
					List<int> list = new List<int>(value.Length);
					for (int i = 0; i < value.Length; i++)
					{
						if (!string.IsNullOrEmpty(value[i]))
						{
							int mapCategoryId = ReInput.mapping.GetMapCategoryId(value[i]);
							if (mapCategoryId >= 0)
							{
								list.Add(mapCategoryId);
							}
							else
							{
								Logger.LogWarning("Map Category \"" + value[i] + "\" does not exist.");
							}
						}
					}
					this._categoryIds = list.ToArray();
				}
			}

			// Token: 0x17000311 RID: 785
			// (get) Token: 0x06000A8C RID: 2700 RVA: 0x00053ED4 File Offset: 0x000520D4
			// (set) Token: 0x06000A8D RID: 2701 RVA: 0x00053F20 File Offset: 0x00052120
			public string layoutName
			{
				get
				{
					if (!ReInput.isReady)
					{
						return this._preInitLayoutName;
					}
					this.Initialize();
					InputLayout layout = ReInput.mapping.GetLayout(this.controllerSetSelector.controllerType, this._layoutId);
					if (layout == null)
					{
						return "INVALID";
					}
					return layout.name;
				}
				set
				{
					if (!ReInput.isReady)
					{
						this._preInitLayoutName = value;
						this._layoutId = -1;
						return;
					}
					if (string.IsNullOrEmpty(value))
					{
						this._preInitLayoutName = null;
						this._layoutId = -1;
						return;
					}
					this.layoutId = ReInput.mapping.GetLayoutId(this.controllerSetSelector.controllerType, value);
					if (this._layoutId < 0)
					{
						Logger.LogWarning(this.controllerSetSelector.controllerType.ToString() + " Layout \"" + value + "\" does not exist.");
					}
				}
			}

			// Token: 0x17000312 RID: 786
			// (get) Token: 0x06000A8E RID: 2702 RVA: 0x00053FB0 File Offset: 0x000521B0
			internal bool isValid
			{
				get
				{
					if (this._controllerSetSelector == null)
					{
						return false;
					}
					this.Initialize();
					if (this._categoryIds == null || this._categoryIds.Length == 0)
					{
						return false;
					}
					if (!ReInput.isReady)
					{
						return this._categoryIds[0] >= 0 && this._layoutId >= 0;
					}
					bool flag = false;
					for (int i = 0; i < this._categoryIds.Length; i++)
					{
						if (ReInput.mapping.GetMapCategory(this._categoryIds[i]) != null)
						{
							flag = true;
						}
					}
					return flag && ReInput.mapping.GetLayout(this._controllerSetSelector.controllerType, this._layoutId) != null;
				}
			}

			// Token: 0x06000A8F RID: 2703 RVA: 0x00054050 File Offset: 0x00052250
			private void Initialize()
			{
				if (!ReInput.isReady)
				{
					return;
				}
				if (this._controllerSetSelector == null)
				{
					return;
				}
				if (this._categoryIds == null)
				{
					this._categoryIds = EmptyObjects<int>.array;
				}
				if (this._preInitCategoryNames != null && this._preInitCategoryNames.Length != 0)
				{
					List<int> list = new List<int>(this._preInitCategoryNames.Length);
					for (int i = 0; i < this._preInitCategoryNames.Length; i++)
					{
						if (!string.IsNullOrEmpty(this._preInitCategoryNames[i]))
						{
							int mapCategoryId = ReInput.mapping.GetMapCategoryId(this._preInitCategoryNames[i]);
							if (mapCategoryId >= 0)
							{
								list.Add(mapCategoryId);
							}
							else
							{
								Logger.LogWarning("Map Category \"" + this._preInitCategoryNames[i] + "\" does not exist.");
							}
						}
					}
					this._categoryIds = list.ToArray();
					this._preInitCategoryNames = null;
				}
				if (!string.IsNullOrEmpty(this._preInitLayoutName))
				{
					this.layoutName = this._preInitLayoutName;
					this._preInitLayoutName = null;
				}
			}

			// Token: 0x06000A90 RID: 2704 RVA: 0x00019630 File Offset: 0x00017830
			object IDeepCloneable.DeepClone()
			{
				return new ControllerMapLayoutManager.Rule(this);
			}

			// Token: 0x0400075F RID: 1887
			[Serialize(Name = "tag")]
			[SerializeField]
			private string _tag;

			// Token: 0x04000760 RID: 1888
			[Serialize(Name = "categoryIds")]
			[SerializeField]
			private int[] _categoryIds;

			// Token: 0x04000761 RID: 1889
			[Serialize(Name = "layoutId")]
			[SerializeField]
			private int _layoutId;

			// Token: 0x04000762 RID: 1890
			[Serialize(Name = "controllerSetSelector")]
			[SerializeField]
			private ControllerSetSelector _controllerSetSelector;

			// Token: 0x04000763 RID: 1891
			[NonSerialized]
			private string[] _preInitCategoryNames;

			// Token: 0x04000764 RID: 1892
			[NonSerialized]
			private string _preInitLayoutName;
		}

		// Token: 0x02000115 RID: 277
		[SerializationType(SerializationTypeAttribute.SerializationType.Object)]
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Preserve]
		[Serializable]
		public sealed class RuleSet : IList<ControllerMapLayoutManager.Rule>, ICollection<ControllerMapLayoutManager.Rule>, IEnumerable<ControllerMapLayoutManager.Rule>, IEnumerable, IDeepCloneable
		{
			// Token: 0x17000313 RID: 787
			// (get) Token: 0x06000A91 RID: 2705 RVA: 0x00019638 File Offset: 0x00017838
			// (set) Token: 0x06000A92 RID: 2706 RVA: 0x00019640 File Offset: 0x00017840
			public bool enabled
			{
				get
				{
					return this._enabled;
				}
				set
				{
					this._enabled = value;
				}
			}

			// Token: 0x17000314 RID: 788
			// (get) Token: 0x06000A93 RID: 2707 RVA: 0x00019649 File Offset: 0x00017849
			// (set) Token: 0x06000A94 RID: 2708 RVA: 0x00019651 File Offset: 0x00017851
			public string tag
			{
				get
				{
					return this._tag;
				}
				set
				{
					this._tag = value;
				}
			}

			// Token: 0x17000315 RID: 789
			// (get) Token: 0x06000A95 RID: 2709 RVA: 0x0001965A File Offset: 0x0001785A
			// (set) Token: 0x06000A96 RID: 2710 RVA: 0x00019662 File Offset: 0x00017862
			public List<ControllerMapLayoutManager.Rule> rules
			{
				get
				{
					return this._rules;
				}
				set
				{
					this._rules = value;
					this.CheckList();
				}
			}

			// Token: 0x06000A97 RID: 2711 RVA: 0x00019671 File Offset: 0x00017871
			internal RuleSet(bool A_1, string A_2, List<ControllerMapLayoutManager.Rule> A_3)
				: this()
			{
				this._enabled = A_1;
				this._tag = A_2;
				this._rules = A_3;
				this.CheckList();
			}

			// Token: 0x06000A98 RID: 2712 RVA: 0x00019694 File Offset: 0x00017894
			public RuleSet()
			{
				this._enabled = true;
				this._rules = new List<ControllerMapLayoutManager.Rule>();
			}

			// Token: 0x06000A99 RID: 2713 RVA: 0x00054134 File Offset: 0x00052334
			public RuleSet(ControllerMapLayoutManager.RuleSet A_1)
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException("source");
				}
				this._enabled = A_1._enabled;
				this._tag = A_1._tag;
				this._rules = MiscTools.DeepClone<ControllerMapLayoutManager.Rule>(A_1._rules);
				this.CheckList();
			}

			// Token: 0x06000A9A RID: 2714 RVA: 0x00054184 File Offset: 0x00052384
			public ControllerMapLayoutManager.Rule Find(Predicate<ControllerMapLayoutManager.Rule> predicate)
			{
				if (predicate == null)
				{
					throw new ArgumentNullException("predicate");
				}
				int num = ((this._rules != null) ? this._rules.Count : 0);
				for (int i = 0; i < num; i++)
				{
					try
					{
						if (predicate.Invoke(this._rules[i]))
						{
							return this._rules[i];
						}
					}
					catch (Exception ex)
					{
						ReInput.HandleCallbackException("ControllerMapLayoutManager.RuleSet.Find", ex);
					}
				}
				return null;
			}

			// Token: 0x06000A9B RID: 2715 RVA: 0x0005420C File Offset: 0x0005240C
			public ControllerMapLayoutManager.Rule FindLast(Predicate<ControllerMapLayoutManager.Rule> predicate)
			{
				if (predicate == null)
				{
					throw new ArgumentNullException("predicate");
				}
				for (int i = ((this._rules != null) ? this._rules.Count : 0) - 1; i >= 0; i--)
				{
					try
					{
						if (predicate.Invoke(this._rules[i]))
						{
							return this._rules[i];
						}
					}
					catch (Exception ex)
					{
						ReInput.HandleCallbackException("ControllerMapLayoutManager.RuleSet.FindLast", ex);
					}
				}
				return null;
			}

			// Token: 0x06000A9C RID: 2716 RVA: 0x00054294 File Offset: 0x00052494
			public int FindIndex(Predicate<ControllerMapLayoutManager.Rule> predicate)
			{
				if (predicate == null)
				{
					throw new ArgumentNullException("predicate");
				}
				int num = ((this._rules != null) ? this._rules.Count : 0);
				for (int i = 0; i < num; i++)
				{
					try
					{
						if (predicate.Invoke(this._rules[i]))
						{
							return i;
						}
					}
					catch (Exception ex)
					{
						ReInput.HandleCallbackException("ControllerMapLayoutManager.RuleSet.FindIndex", ex);
					}
				}
				return -1;
			}

			// Token: 0x06000A9D RID: 2717 RVA: 0x00054310 File Offset: 0x00052510
			public int FindLastIndex(Predicate<ControllerMapLayoutManager.Rule> predicate)
			{
				if (predicate == null)
				{
					throw new ArgumentNullException("predicate");
				}
				for (int i = ((this._rules != null) ? this._rules.Count : 0) - 1; i >= 0; i--)
				{
					try
					{
						if (predicate.Invoke(this._rules[i]))
						{
							return i;
						}
					}
					catch (Exception ex)
					{
						ReInput.HandleCallbackException("ControllerMapLayoutManager.RuleSet.FindLastIndex", ex);
					}
				}
				return -1;
			}

			// Token: 0x06000A9E RID: 2718 RVA: 0x000196AE File Offset: 0x000178AE
			public int IndexOf(ControllerMapLayoutManager.Rule item)
			{
				this.CheckList();
				return this._rules.Count;
			}

			// Token: 0x06000A9F RID: 2719 RVA: 0x000196C1 File Offset: 0x000178C1
			public void Insert(int index, ControllerMapLayoutManager.Rule item)
			{
				this.CheckList();
				this._rules.Insert(index, item);
			}

			// Token: 0x06000AA0 RID: 2720 RVA: 0x000196D6 File Offset: 0x000178D6
			public void RemoveAt(int index)
			{
				this.CheckList();
				this._rules.RemoveAt(index);
			}

			// Token: 0x17000316 RID: 790
			public ControllerMapLayoutManager.Rule this[int index]
			{
				get
				{
					this.CheckList();
					return this._rules[index];
				}
				set
				{
					this.CheckList();
					this._rules[index] = value;
				}
			}

			// Token: 0x06000AA3 RID: 2723 RVA: 0x00019713 File Offset: 0x00017913
			public void Add(ControllerMapLayoutManager.Rule item)
			{
				this.CheckList();
				this._rules.Add(item);
			}

			// Token: 0x06000AA4 RID: 2724 RVA: 0x00019727 File Offset: 0x00017927
			public void Clear()
			{
				this.CheckList();
				this._rules.Clear();
			}

			// Token: 0x06000AA5 RID: 2725 RVA: 0x0001973A File Offset: 0x0001793A
			public bool Contains(ControllerMapLayoutManager.Rule item)
			{
				this.CheckList();
				return this._rules.Contains(item);
			}

			// Token: 0x06000AA6 RID: 2726 RVA: 0x0001974E File Offset: 0x0001794E
			public void CopyTo(ControllerMapLayoutManager.Rule[] array, int arrayIndex)
			{
				this.CheckList();
				this._rules.CopyTo(array, arrayIndex);
			}

			// Token: 0x17000317 RID: 791
			// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x000196AE File Offset: 0x000178AE
			public int Count
			{
				get
				{
					this.CheckList();
					return this._rules.Count;
				}
			}

			// Token: 0x17000318 RID: 792
			// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x00019763 File Offset: 0x00017963
			bool ICollection<ControllerMapLayoutManager.Rule>.IsReadOnly
			{
				get
				{
					this.CheckList();
					return this._rules.IsReadOnly;
				}
			}

			// Token: 0x06000AA9 RID: 2729 RVA: 0x00019776 File Offset: 0x00017976
			public bool Remove(ControllerMapLayoutManager.Rule item)
			{
				this.CheckList();
				return this._rules.Remove(item);
			}

			// Token: 0x06000AAA RID: 2730 RVA: 0x0001978A File Offset: 0x0001798A
			public IEnumerator<ControllerMapLayoutManager.Rule> GetEnumerator()
			{
				this.CheckList();
				return this._rules.GetEnumerator();
			}

			// Token: 0x06000AAB RID: 2731 RVA: 0x0001978A File Offset: 0x0001798A
			IEnumerator IEnumerable.GetEnumerator()
			{
				this.CheckList();
				return this._rules.GetEnumerator();
			}

			// Token: 0x06000AAC RID: 2732 RVA: 0x000197A2 File Offset: 0x000179A2
			object IDeepCloneable.DeepClone()
			{
				return new ControllerMapLayoutManager.RuleSet(this);
			}

			// Token: 0x06000AAD RID: 2733 RVA: 0x000197AA File Offset: 0x000179AA
			private void CheckList()
			{
				if (this._rules == null)
				{
					this._rules = new List<ControllerMapLayoutManager.Rule>();
				}
			}

			// Token: 0x04000765 RID: 1893
			private const string className = "ControllerMapLayoutManager.RuleSet";

			// Token: 0x04000766 RID: 1894
			[Serialize(Name = "enabled")]
			[SerializeField]
			private bool _enabled;

			// Token: 0x04000767 RID: 1895
			[Serialize(Name = "tag")]
			[SerializeField]
			private string _tag;

			// Token: 0x04000768 RID: 1896
			[Serialize(Name = "rules")]
			[SerializeField]
			private List<ControllerMapLayoutManager.Rule> _rules;
		}
	}
}
