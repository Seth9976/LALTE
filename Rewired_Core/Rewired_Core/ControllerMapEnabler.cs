using System;
using System.Collections;
using System.Collections.Generic;
using Rewired.Utils;
using Rewired.Utils.Attributes;
using Rewired.Utils.Classes.Data;
using Rewired.Utils.Interfaces;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine;

namespace Rewired
{
	// Token: 0x0200010E RID: 270
	public sealed class ControllerMapEnabler
	{
		// Token: 0x06000A1D RID: 2589 RVA: 0x00019115 File Offset: 0x00017315
		internal ControllerMapEnabler(Player A_1, ControllerMapEnabler.lrBwLqLFedzNwAsPkFqzHmQVXoDp A_2)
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

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000A1E RID: 2590 RVA: 0x00019152 File Offset: 0x00017352
		// (set) Token: 0x06000A1F RID: 2591 RVA: 0x0001915A File Offset: 0x0001735A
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

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000A20 RID: 2592 RVA: 0x0001916C File Offset: 0x0001736C
		// (set) Token: 0x06000A21 RID: 2593 RVA: 0x00019174 File Offset: 0x00017374
		public List<ControllerMapEnabler.RuleSet> ruleSets
		{
			get
			{
				return this.ZicVTTVPmdWzzWclbaPmbLQFgqZgA;
			}
			set
			{
				if (value == null)
				{
					value = new List<ControllerMapEnabler.RuleSet>();
				}
				this.ZicVTTVPmdWzzWclbaPmbLQFgqZgA = value;
			}
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x000521A4 File Offset: 0x000503A4
		public void Apply()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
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
				this.QaljervSvuxmICbEOiUSoQoSsfGA.controllers.maps.GetAllMaps(list);
				int count2 = list.Count;
				for (int i = 0; i < count; i++)
				{
					ControllerMapEnabler.RuleSet ruleSet = this.ZicVTTVPmdWzzWclbaPmbLQFgqZgA[i];
					if (ruleSet != null && ruleSet.enabled)
					{
						int count3 = ruleSet.Count;
						for (int j = 0; j < count3; j++)
						{
							ControllerMapEnabler.Rule rule = ruleSet[j];
							if (rule != null)
							{
								for (int k = 0; k < count2; k++)
								{
									ControllerMap controllerMap = list[k];
									if (controllerMap.enabled != rule.enable && rule.Matches(controllerMap))
									{
										controllerMap.enabled = rule.enable;
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x000522D4 File Offset: 0x000504D4
		public void LoadDefaults()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			List<ControllerMapEnabler.RuleSet> list = new List<ControllerMapEnabler.RuleSet>();
			int num = ((this.AOpCjnEDxhlvXTgUcnbhwHUKSMiqA != null && this.AOpCjnEDxhlvXTgUcnbhwHUKSMiqA.pvnMJoGjOjnfwqtjlZfnhdTIiwxB != null) ? this.AOpCjnEDxhlvXTgUcnbhwHUKSMiqA.pvnMJoGjOjnfwqtjlZfnhdTIiwxB.Length : 0);
			for (int i = 0; i < num; i++)
			{
				ControllerMapEnabler.RuleSet controllerMapEnablerRuleSetInstance = ReInput.mapping.GetControllerMapEnablerRuleSetInstance(this.AOpCjnEDxhlvXTgUcnbhwHUKSMiqA.pvnMJoGjOjnfwqtjlZfnhdTIiwxB[i].NHvzsbMPCSvpkuzvqSnibRBvdYiN);
				if (controllerMapEnablerRuleSetInstance == null)
				{
					Logger.LogError("Invalid Map Enabler Manager Rule Set is assigned to Player. This should not be possible. If you are seeing this error, this is a sign of serialized data corruption, usually caused by a bad source control merge.");
				}
				else
				{
					controllerMapEnablerRuleSetInstance.enabled = this.AOpCjnEDxhlvXTgUcnbhwHUKSMiqA.pvnMJoGjOjnfwqtjlZfnhdTIiwxB[i].qDOCzSfOnMffBhcMqQcuUIeAKcOO;
					list.Add(controllerMapEnablerRuleSetInstance);
				}
			}
			if (this.AOpCjnEDxhlvXTgUcnbhwHUKSMiqA != null)
			{
				this.rxtlvrHnUnMbylxERfREDYZtKkxg = this.AOpCjnEDxhlvXTgUcnbhwHUKSMiqA.jNpsvFDyOGAuKJHyCibwUJkWEOPf;
			}
			this.ZicVTTVPmdWzzWclbaPmbLQFgqZgA = list;
			this.Apply();
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x000523A4 File Offset: 0x000505A4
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

		// Token: 0x06000A25 RID: 2597 RVA: 0x00052420 File Offset: 0x00050620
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

		// Token: 0x06000A26 RID: 2598 RVA: 0x0005249C File Offset: 0x0005069C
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

		// Token: 0x06000A27 RID: 2599 RVA: 0x00052520 File Offset: 0x00050720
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

		// Token: 0x06000A28 RID: 2600 RVA: 0x000525A4 File Offset: 0x000507A4
		private SerializedObject OJELLTcbTjFhSTQFZfrZDCWoifPjb()
		{
			SerializedObject serializedObject = new SerializedObject(base.GetType(), SerializedObject.ObjectType.Object);
			this.pFVQOtgFncFGEWHPrisDJFpuUFSSA(serializedObject);
			return serializedObject;
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x000525C8 File Offset: 0x000507C8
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
			A_1.Add<List<ControllerMapEnabler.RuleSet>>("ruleSets", this.ZicVTTVPmdWzzWclbaPmbLQFgqZgA, SerializedObject.FieldOptions.None);
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x00052708 File Offset: 0x00050908
		private bool xvjEpchaKEbiUHSDNCdUFCQfqFiEB(SerializedObject A_1)
		{
			this.rxtlvrHnUnMbylxERfREDYZtKkxg = false;
			this.ZicVTTVPmdWzzWclbaPmbLQFgqZgA = null;
			A_1.TryGetDeserializedValueByRef<bool>("enabled", ref this.rxtlvrHnUnMbylxERfREDYZtKkxg);
			List<ControllerMapEnabler.RuleSet> list = new List<ControllerMapEnabler.RuleSet>();
			A_1.TryGetDeserializedValueByRef<List<ControllerMapEnabler.RuleSet>>("ruleSets", ref list);
			this.ZicVTTVPmdWzzWclbaPmbLQFgqZgA = list;
			return true;
		}

		// Token: 0x04000743 RID: 1859
		private bool rxtlvrHnUnMbylxERfREDYZtKkxg;

		// Token: 0x04000744 RID: 1860
		private Player QaljervSvuxmICbEOiUSoQoSsfGA;

		// Token: 0x04000745 RID: 1861
		private ControllerMapEnabler.lrBwLqLFedzNwAsPkFqzHmQVXoDp AOpCjnEDxhlvXTgUcnbhwHUKSMiqA;

		// Token: 0x04000746 RID: 1862
		private readonly int TJBlqEMqdAobgIXGnGqmmgxkkdye;

		// Token: 0x04000747 RID: 1863
		private List<ControllerMapEnabler.RuleSet> ZicVTTVPmdWzzWclbaPmbLQFgqZgA;

		// Token: 0x0200010F RID: 271
		[Preserve]
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public sealed class Rule : IDeepCloneable
		{
			// Token: 0x06000A2B RID: 2603 RVA: 0x00019187 File Offset: 0x00017387
			public Rule()
			{
				this._enable = true;
				this._categoryIds = EmptyObjects<int>.array;
				this._layoutIds = EmptyObjects<int>.array;
				this._controllerSetSelector = new ControllerSetSelector(ControllerSetSelector.Type.ControllerType);
			}

			// Token: 0x06000A2C RID: 2604 RVA: 0x00052754 File Offset: 0x00050954
			public Rule(ControllerMapEnabler.Rule A_1)
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException("source");
				}
				this._tag = A_1._tag;
				this._enable = A_1._enable;
				this._categoryIds = ArrayTools.ShallowCopy<int>(A_1._categoryIds);
				this._layoutIds = ArrayTools.ShallowCopy<int>(A_1._layoutIds);
				this._controllerSetSelector = MiscTools.DeepClone<ControllerSetSelector>(A_1._controllerSetSelector);
				this._preInitCategoryNames = ArrayTools.ShallowCopy<string>(A_1._preInitCategoryNames);
				this._preInitLayoutNames = ArrayTools.ShallowCopy<string>(A_1._preInitLayoutNames);
			}

			// Token: 0x06000A2D RID: 2605 RVA: 0x000191B8 File Offset: 0x000173B8
			internal Rule(string A_1, bool A_2, int[] A_3, int[] A_4, ControllerSetSelector A_5)
			{
				this._tag = A_1;
				this._enable = A_2;
				this._categoryIds = A_3;
				this._layoutIds = A_4;
				this._controllerSetSelector = A_5;
			}

			// Token: 0x170002F4 RID: 756
			// (get) Token: 0x06000A2E RID: 2606 RVA: 0x000191E5 File Offset: 0x000173E5
			internal bool appliesToAllLayouts
			{
				get
				{
					return this._layoutIds == null || this._layoutIds.Length == 0;
				}
			}

			// Token: 0x170002F5 RID: 757
			// (get) Token: 0x06000A2F RID: 2607 RVA: 0x000191FB File Offset: 0x000173FB
			// (set) Token: 0x06000A30 RID: 2608 RVA: 0x00019203 File Offset: 0x00017403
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

			// Token: 0x170002F6 RID: 758
			// (get) Token: 0x06000A31 RID: 2609 RVA: 0x0001920C File Offset: 0x0001740C
			// (set) Token: 0x06000A32 RID: 2610 RVA: 0x00019214 File Offset: 0x00017414
			public bool enable
			{
				get
				{
					return this._enable;
				}
				set
				{
					this._enable = value;
				}
			}

			// Token: 0x170002F7 RID: 759
			// (get) Token: 0x06000A33 RID: 2611 RVA: 0x000527E4 File Offset: 0x000509E4
			// (set) Token: 0x06000A34 RID: 2612 RVA: 0x0001921D File Offset: 0x0001741D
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
					this._controllerSetSelector = value;
				}
			}

			// Token: 0x170002F8 RID: 760
			// (get) Token: 0x06000A35 RID: 2613 RVA: 0x0005280C File Offset: 0x00050A0C
			// (set) Token: 0x06000A36 RID: 2614 RVA: 0x00019231 File Offset: 0x00017431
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

			// Token: 0x170002F9 RID: 761
			// (get) Token: 0x06000A37 RID: 2615 RVA: 0x00052838 File Offset: 0x00050A38
			// (set) Token: 0x06000A38 RID: 2616 RVA: 0x0001924B File Offset: 0x0001744B
			public int[] layoutIds
			{
				get
				{
					this.Initialize();
					int[] array;
					if ((array = this._layoutIds) == null)
					{
						array = (this._layoutIds = EmptyObjects<int>.array);
					}
					return array;
				}
				set
				{
					if (value == null)
					{
						value = EmptyObjects<int>.array;
					}
					this._layoutIds = value;
					this._preInitLayoutNames = null;
					if (value != null || value.Length != 0)
					{
						this.CheckNoControllerTypeError();
					}
				}
			}

			// Token: 0x170002FA RID: 762
			// (get) Token: 0x06000A39 RID: 2617 RVA: 0x00019272 File Offset: 0x00017472
			// (set) Token: 0x06000A3A RID: 2618 RVA: 0x00019295 File Offset: 0x00017495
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

			// Token: 0x170002FB RID: 763
			// (get) Token: 0x06000A3B RID: 2619 RVA: 0x000192D5 File Offset: 0x000174D5
			// (set) Token: 0x06000A3C RID: 2620 RVA: 0x00052864 File Offset: 0x00050A64
			public int layoutId
			{
				get
				{
					this.Initialize();
					if (this._layoutIds == null || this._layoutIds.Length == 0)
					{
						return -1;
					}
					return this.layoutIds[0];
				}
				set
				{
					if (value < 0)
					{
						this._layoutIds = EmptyObjects<int>.array;
					}
					else
					{
						if (this._layoutIds == null || this._layoutIds.Length == 0)
						{
							this._layoutIds = new int[1];
						}
						this._layoutIds[0] = value;
					}
					if (value >= 0)
					{
						this.CheckNoControllerTypeError();
					}
					this._preInitLayoutNames = null;
				}
			}

			// Token: 0x170002FC RID: 764
			// (get) Token: 0x06000A3D RID: 2621 RVA: 0x000528BC File Offset: 0x00050ABC
			// (set) Token: 0x06000A3E RID: 2622 RVA: 0x00052944 File Offset: 0x00050B44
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

			// Token: 0x170002FD RID: 765
			// (get) Token: 0x06000A3F RID: 2623 RVA: 0x000529F0 File Offset: 0x00050BF0
			// (set) Token: 0x06000A40 RID: 2624 RVA: 0x00052A80 File Offset: 0x00050C80
			public string[] layoutNames
			{
				get
				{
					if (!ReInput.isReady)
					{
						if (this._preInitLayoutNames == null)
						{
							return EmptyObjects<string>.array;
						}
						return this._preInitLayoutNames;
					}
					else
					{
						this.Initialize();
						if (this._layoutIds == null)
						{
							return EmptyObjects<string>.array;
						}
						string[] array = new string[this._layoutIds.Length];
						for (int i = 0; i < this._layoutIds.Length; i++)
						{
							InputLayout layout = ReInput.mapping.GetLayout(this.controllerSetSelector.controllerType, this._layoutIds[i]);
							array[i] = ((layout != null) ? layout.name : "INVALID");
						}
						return array;
					}
				}
				set
				{
					if (!ReInput.isReady)
					{
						if (value != null && value.Length != 0)
						{
							this.CheckNoControllerTypeError();
						}
						this._preInitLayoutNames = ((value != null && value.Length != 0) ? value : null);
						this._layoutIds = EmptyObjects<int>.array;
						return;
					}
					if (value == null || value.Length == 0)
					{
						this._preInitLayoutNames = null;
						this._layoutIds = EmptyObjects<int>.array;
						return;
					}
					this.CheckNoControllerTypeError();
					List<int> list = new List<int>(value.Length);
					for (int i = 0; i < value.Length; i++)
					{
						if (!string.IsNullOrEmpty(value[i]))
						{
							int layoutId = ReInput.mapping.GetLayoutId(this.controllerSetSelector.controllerType, value[i]);
							if (layoutId >= 0)
							{
								list.Add(layoutId);
							}
							else
							{
								Logger.LogWarning("Layout \"" + value[i] + "\" does not exist.");
							}
						}
					}
					this._layoutIds = list.ToArray();
				}
			}

			// Token: 0x170002FE RID: 766
			// (get) Token: 0x06000A41 RID: 2625 RVA: 0x00052B48 File Offset: 0x00050D48
			// (set) Token: 0x06000A42 RID: 2626 RVA: 0x00052BB4 File Offset: 0x00050DB4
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

			// Token: 0x170002FF RID: 767
			// (get) Token: 0x06000A43 RID: 2627 RVA: 0x00052C38 File Offset: 0x00050E38
			// (set) Token: 0x06000A44 RID: 2628 RVA: 0x00052CB0 File Offset: 0x00050EB0
			public string layoutName
			{
				get
				{
					if (!ReInput.isReady)
					{
						if (this._preInitLayoutNames == null || this._preInitLayoutNames.Length == 0)
						{
							return null;
						}
						return this._preInitLayoutNames[0];
					}
					else
					{
						this.Initialize();
						if (this._layoutIds == null || this._layoutIds.Length == 0)
						{
							return null;
						}
						InputLayout layout = ReInput.mapping.GetLayout(this.controllerSetSelector.controllerType, this._layoutIds[0]);
						if (layout == null)
						{
							return "INVALID";
						}
						return layout.name;
					}
				}
				set
				{
					if (!ReInput.isReady)
					{
						if (!string.IsNullOrEmpty(value))
						{
							this.CheckNoControllerTypeError();
						}
						object obj;
						if (string.IsNullOrEmpty(value))
						{
							obj = null;
						}
						else
						{
							(obj = new string[1])[0] = value;
						}
						this._preInitLayoutNames = obj;
						this._layoutIds = EmptyObjects<int>.array;
						return;
					}
					if (string.IsNullOrEmpty(value))
					{
						this._preInitLayoutNames = null;
						this._layoutIds = EmptyObjects<int>.array;
						return;
					}
					this.CheckNoControllerTypeError();
					int layoutId = ReInput.mapping.GetLayoutId(this.controllerSetSelector.controllerType, value);
					if (layoutId >= 0)
					{
						this.layoutId = layoutId;
						return;
					}
					Logger.LogWarning("Map Layout \"" + value + "\" does not exist.");
				}
			}

			// Token: 0x17000300 RID: 768
			// (get) Token: 0x06000A45 RID: 2629 RVA: 0x00052D54 File Offset: 0x00050F54
			internal bool isValid
			{
				get
				{
					if (this._controllerSetSelector == null)
					{
						return false;
					}
					if (!ReInput.isReady)
					{
						return true;
					}
					this.Initialize();
					if (this._categoryIds != null && this._categoryIds.Length != 0)
					{
						bool flag = false;
						for (int i = 0; i < this._categoryIds.Length; i++)
						{
							if (ReInput.mapping.GetMapCategory(this._categoryIds[i]) != null)
							{
								flag = true;
							}
						}
						if (!flag)
						{
							return false;
						}
					}
					if (this._layoutIds != null && this._layoutIds.Length != 0)
					{
						bool flag2 = false;
						for (int j = 0; j < this._layoutIds.Length; j++)
						{
							if (ReInput.mapping.GetLayout(this._controllerSetSelector.controllerType, this._layoutIds[j]) != null)
							{
								flag2 = true;
							}
						}
						if (!flag2)
						{
							return false;
						}
					}
					return true;
				}
			}

			// Token: 0x06000A46 RID: 2630 RVA: 0x00052E08 File Offset: 0x00051008
			internal bool Matches(ControllerMap map)
			{
				return map != null && this.isValid && (this._categoryIds == null || this._categoryIds.Length == 0 || ArrayTools.Contains<int>(this._categoryIds, map.categoryId)) && (this._layoutIds == null || this._layoutIds.Length == 0 || ArrayTools.Contains<int>(this._layoutIds, map.layoutId)) && this._controllerSetSelector.Matches(map.controller);
			}

			// Token: 0x06000A47 RID: 2631 RVA: 0x00052E88 File Offset: 0x00051088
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
				if (this._preInitLayoutNames != null && this._preInitLayoutNames.Length != 0)
				{
					this.CheckNoControllerTypeError();
					List<int> list2 = new List<int>(this._preInitLayoutNames.Length);
					for (int j = 0; j < this._preInitLayoutNames.Length; j++)
					{
						if (!string.IsNullOrEmpty(this._preInitLayoutNames[j]))
						{
							int layoutId = ReInput.mapping.GetLayoutId(this._controllerSetSelector.controllerType, this._preInitLayoutNames[j]);
							if (layoutId >= 0)
							{
								list2.Add(layoutId);
							}
							else
							{
								Logger.LogWarning("Map Layout \"" + this._preInitLayoutNames[j] + "\" does not exist.");
							}
						}
					}
					this._layoutIds = list2.ToArray();
					this._preInitLayoutNames = null;
				}
			}

			// Token: 0x06000A48 RID: 2632 RVA: 0x00053000 File Offset: 0x00051200
			private void CheckNoControllerTypeError()
			{
				if (this._controllerSetSelector == null)
				{
					return;
				}
				if (!this._controllerSetSelector.HeVPfYMwHxoOWOhIBidqYIanFgGfA)
				{
					Logger.LogWarning(string.Concat(new string[]
					{
						"A Layout should not be set when using ",
						typeof(ControllerSetSelector.Type).FullName,
						".",
						this._controllerSetSelector.type.ToString(),
						" because each Controller type has its own unique Layouts."
					}), true);
				}
			}

			// Token: 0x06000A49 RID: 2633 RVA: 0x000192F8 File Offset: 0x000174F8
			object IDeepCloneable.DeepClone()
			{
				return new ControllerMapEnabler.Rule(this);
			}

			// Token: 0x04000748 RID: 1864
			[SerializeField]
			[Serialize(Name = "tag")]
			private string _tag;

			// Token: 0x04000749 RID: 1865
			[Serialize(Name = "enable")]
			[SerializeField]
			private bool _enable;

			// Token: 0x0400074A RID: 1866
			[SerializeField]
			[Serialize(Name = "categoryIds")]
			private int[] _categoryIds;

			// Token: 0x0400074B RID: 1867
			[SerializeField]
			[Serialize(Name = "layoutIds")]
			private int[] _layoutIds;

			// Token: 0x0400074C RID: 1868
			[SerializeField]
			[Serialize(Name = "controllerSetSelector")]
			private ControllerSetSelector _controllerSetSelector;

			// Token: 0x0400074D RID: 1869
			[NonSerialized]
			private string[] _preInitCategoryNames;

			// Token: 0x0400074E RID: 1870
			[NonSerialized]
			private string[] _preInitLayoutNames;
		}

		// Token: 0x02000110 RID: 272
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[SerializationType(SerializationTypeAttribute.SerializationType.Object)]
		[Preserve]
		[Serializable]
		public sealed class RuleSet : IList<ControllerMapEnabler.Rule>, ICollection<ControllerMapEnabler.Rule>, IEnumerable<ControllerMapEnabler.Rule>, IEnumerable, IDeepCloneable
		{
			// Token: 0x17000301 RID: 769
			// (get) Token: 0x06000A4A RID: 2634 RVA: 0x00019300 File Offset: 0x00017500
			// (set) Token: 0x06000A4B RID: 2635 RVA: 0x00019308 File Offset: 0x00017508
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

			// Token: 0x17000302 RID: 770
			// (get) Token: 0x06000A4C RID: 2636 RVA: 0x00019311 File Offset: 0x00017511
			// (set) Token: 0x06000A4D RID: 2637 RVA: 0x00019319 File Offset: 0x00017519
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

			// Token: 0x17000303 RID: 771
			// (get) Token: 0x06000A4E RID: 2638 RVA: 0x00019322 File Offset: 0x00017522
			// (set) Token: 0x06000A4F RID: 2639 RVA: 0x0001932A File Offset: 0x0001752A
			public List<ControllerMapEnabler.Rule> rules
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

			// Token: 0x06000A50 RID: 2640 RVA: 0x00019339 File Offset: 0x00017539
			internal RuleSet(bool A_1, string A_2, List<ControllerMapEnabler.Rule> A_3)
				: this()
			{
				this._enabled = A_1;
				this._tag = A_2;
				this._rules = A_3;
				this.CheckList();
			}

			// Token: 0x06000A51 RID: 2641 RVA: 0x0001935C File Offset: 0x0001755C
			public RuleSet()
			{
				this._enabled = true;
				this._rules = new List<ControllerMapEnabler.Rule>();
			}

			// Token: 0x06000A52 RID: 2642 RVA: 0x0005307C File Offset: 0x0005127C
			public RuleSet(ControllerMapEnabler.RuleSet A_1)
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException("source");
				}
				this._enabled = A_1._enabled;
				this._tag = A_1._tag;
				this._rules = MiscTools.DeepClone<ControllerMapEnabler.Rule>(A_1._rules);
				this.CheckList();
			}

			// Token: 0x06000A53 RID: 2643 RVA: 0x000530CC File Offset: 0x000512CC
			public ControllerMapEnabler.Rule Find(Predicate<ControllerMapEnabler.Rule> predicate)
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
						ReInput.HandleCallbackException("ControllerMapEnabler.RuleSet.Find", ex);
					}
				}
				return null;
			}

			// Token: 0x06000A54 RID: 2644 RVA: 0x00053154 File Offset: 0x00051354
			public ControllerMapEnabler.Rule FindLast(Predicate<ControllerMapEnabler.Rule> predicate)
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
						ReInput.HandleCallbackException("ControllerMapEnabler.RuleSet.FindLast", ex);
					}
				}
				return null;
			}

			// Token: 0x06000A55 RID: 2645 RVA: 0x000531DC File Offset: 0x000513DC
			public int FindIndex(Predicate<ControllerMapEnabler.Rule> predicate)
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
						ReInput.HandleCallbackException("ControllerMapEnabler.RuleSet.FindIndex", ex);
					}
				}
				return -1;
			}

			// Token: 0x06000A56 RID: 2646 RVA: 0x00053258 File Offset: 0x00051458
			public int FindLastIndex(Predicate<ControllerMapEnabler.Rule> predicate)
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
						ReInput.HandleCallbackException("ControllerMapEnabler.RuleSet.FindLastIndex", ex);
					}
				}
				return -1;
			}

			// Token: 0x06000A57 RID: 2647 RVA: 0x00019376 File Offset: 0x00017576
			public int IndexOf(ControllerMapEnabler.Rule item)
			{
				this.CheckList();
				return this._rules.Count;
			}

			// Token: 0x06000A58 RID: 2648 RVA: 0x00019389 File Offset: 0x00017589
			public void Insert(int index, ControllerMapEnabler.Rule item)
			{
				this.CheckList();
				this._rules.Insert(index, item);
			}

			// Token: 0x06000A59 RID: 2649 RVA: 0x0001939E File Offset: 0x0001759E
			public void RemoveAt(int index)
			{
				this.CheckList();
				this._rules.RemoveAt(index);
			}

			// Token: 0x17000304 RID: 772
			public ControllerMapEnabler.Rule this[int index]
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

			// Token: 0x06000A5C RID: 2652 RVA: 0x000193DB File Offset: 0x000175DB
			public void Add(ControllerMapEnabler.Rule item)
			{
				this.CheckList();
				this._rules.Add(item);
			}

			// Token: 0x06000A5D RID: 2653 RVA: 0x000193EF File Offset: 0x000175EF
			public void Clear()
			{
				this.CheckList();
				this._rules.Clear();
			}

			// Token: 0x06000A5E RID: 2654 RVA: 0x00019402 File Offset: 0x00017602
			public bool Contains(ControllerMapEnabler.Rule item)
			{
				this.CheckList();
				return this._rules.Contains(item);
			}

			// Token: 0x06000A5F RID: 2655 RVA: 0x00019416 File Offset: 0x00017616
			public void CopyTo(ControllerMapEnabler.Rule[] array, int arrayIndex)
			{
				this.CheckList();
				this._rules.CopyTo(array, arrayIndex);
			}

			// Token: 0x17000305 RID: 773
			// (get) Token: 0x06000A60 RID: 2656 RVA: 0x00019376 File Offset: 0x00017576
			public int Count
			{
				get
				{
					this.CheckList();
					return this._rules.Count;
				}
			}

			// Token: 0x17000306 RID: 774
			// (get) Token: 0x06000A61 RID: 2657 RVA: 0x0001942B File Offset: 0x0001762B
			bool ICollection<ControllerMapEnabler.Rule>.IsReadOnly
			{
				get
				{
					this.CheckList();
					return this._rules.IsReadOnly;
				}
			}

			// Token: 0x06000A62 RID: 2658 RVA: 0x0001943E File Offset: 0x0001763E
			public bool Remove(ControllerMapEnabler.Rule item)
			{
				this.CheckList();
				return this._rules.Remove(item);
			}

			// Token: 0x06000A63 RID: 2659 RVA: 0x00019452 File Offset: 0x00017652
			public IEnumerator<ControllerMapEnabler.Rule> GetEnumerator()
			{
				this.CheckList();
				return this._rules.GetEnumerator();
			}

			// Token: 0x06000A64 RID: 2660 RVA: 0x00019452 File Offset: 0x00017652
			IEnumerator IEnumerable.GetEnumerator()
			{
				this.CheckList();
				return this._rules.GetEnumerator();
			}

			// Token: 0x06000A65 RID: 2661 RVA: 0x0001946A File Offset: 0x0001766A
			object IDeepCloneable.DeepClone()
			{
				return new ControllerMapEnabler.RuleSet(this);
			}

			// Token: 0x06000A66 RID: 2662 RVA: 0x00019472 File Offset: 0x00017672
			private void CheckList()
			{
				if (this._rules == null)
				{
					this._rules = new List<ControllerMapEnabler.Rule>();
				}
			}

			// Token: 0x0400074F RID: 1871
			private const string className = "ControllerMapEnabler.RuleSet";

			// Token: 0x04000750 RID: 1872
			[Serialize(Name = "enabled")]
			[SerializeField]
			private bool _enabled;

			// Token: 0x04000751 RID: 1873
			[Serialize(Name = "tag")]
			[SerializeField]
			private string _tag;

			// Token: 0x04000752 RID: 1874
			[Serialize(Name = "rules")]
			[SerializeField]
			private List<ControllerMapEnabler.Rule> _rules;
		}

		// Token: 0x02000111 RID: 273
		internal class lrBwLqLFedzNwAsPkFqzHmQVXoDp
		{
			// Token: 0x06000A67 RID: 2663 RVA: 0x00019487 File Offset: 0x00017687
			public lrBwLqLFedzNwAsPkFqzHmQVXoDp(bool A_1, qYZGSNhzhfHBsaddbKpVGUusyOYD[] A_2)
			{
				this.jNpsvFDyOGAuKJHyCibwUJkWEOPf = A_1;
				this.pvnMJoGjOjnfwqtjlZfnhdTIiwxB = A_2;
			}

			// Token: 0x04000753 RID: 1875
			public bool jNpsvFDyOGAuKJHyCibwUJkWEOPf;

			// Token: 0x04000754 RID: 1876
			public qYZGSNhzhfHBsaddbKpVGUusyOYD[] pvnMJoGjOjnfwqtjlZfnhdTIiwxB;
		}
	}
}
