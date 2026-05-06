using System;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine.UIElements
{
	// Token: 0x020002D0 RID: 720
	public abstract class UxmlAttributeDescription
	{
		// Token: 0x0600183F RID: 6207 RVA: 0x000644E1 File Offset: 0x000626E1
		protected UxmlAttributeDescription()
		{
			this.use = UxmlAttributeDescription.Use.Optional;
			this.restriction = null;
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06001840 RID: 6208 RVA: 0x000644FB File Offset: 0x000626FB
		// (set) Token: 0x06001841 RID: 6209 RVA: 0x00064503 File Offset: 0x00062703
		public string name { get; set; }

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06001842 RID: 6210 RVA: 0x0006450C File Offset: 0x0006270C
		// (set) Token: 0x06001843 RID: 6211 RVA: 0x00064524 File Offset: 0x00062724
		public IEnumerable<string> obsoleteNames
		{
			get
			{
				return this.m_ObsoleteNames;
			}
			set
			{
				this.m_ObsoleteNames = Enumerable.ToArray<string>(value);
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06001844 RID: 6212 RVA: 0x00064533 File Offset: 0x00062733
		// (set) Token: 0x06001845 RID: 6213 RVA: 0x0006453B File Offset: 0x0006273B
		public string type { get; protected set; }

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001846 RID: 6214 RVA: 0x00064544 File Offset: 0x00062744
		// (set) Token: 0x06001847 RID: 6215 RVA: 0x0006454C File Offset: 0x0006274C
		public string typeNamespace { get; protected set; }

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001848 RID: 6216
		public abstract string defaultValueAsString { get; }

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001849 RID: 6217 RVA: 0x00064555 File Offset: 0x00062755
		// (set) Token: 0x0600184A RID: 6218 RVA: 0x0006455D File Offset: 0x0006275D
		public UxmlAttributeDescription.Use use { get; set; }

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x0600184B RID: 6219 RVA: 0x00064566 File Offset: 0x00062766
		// (set) Token: 0x0600184C RID: 6220 RVA: 0x0006456E File Offset: 0x0006276E
		public UxmlTypeRestriction restriction { get; set; }

		// Token: 0x0600184D RID: 6221 RVA: 0x00064578 File Offset: 0x00062778
		internal bool TryGetValueFromBagAsString(IUxmlAttributes bag, CreationContext cc, out string value)
		{
			bool flag = this.name == null && (this.m_ObsoleteNames == null || this.m_ObsoleteNames.Length == 0);
			bool flag2;
			if (flag)
			{
				Debug.LogError("Attribute description has no name.");
				value = null;
				flag2 = false;
			}
			else
			{
				string text;
				bag.TryGetAttributeValue("name", out text);
				bool flag3 = !string.IsNullOrEmpty(text) && cc.attributeOverrides != null;
				if (flag3)
				{
					for (int i = 0; i < cc.attributeOverrides.Count; i++)
					{
						bool flag4 = cc.attributeOverrides[i].m_ElementName != text;
						if (!flag4)
						{
							bool flag5 = cc.attributeOverrides[i].m_AttributeName != this.name;
							if (flag5)
							{
								bool flag6 = this.m_ObsoleteNames != null;
								if (!flag6)
								{
									goto IL_0147;
								}
								bool flag7 = false;
								for (int j = 0; j < this.m_ObsoleteNames.Length; j++)
								{
									bool flag8 = cc.attributeOverrides[i].m_AttributeName == this.m_ObsoleteNames[j];
									if (flag8)
									{
										flag7 = true;
										break;
									}
								}
								bool flag9 = !flag7;
								if (flag9)
								{
									goto IL_0147;
								}
							}
							value = cc.attributeOverrides[i].m_Value;
							return true;
						}
						IL_0147:;
					}
				}
				bool flag10 = this.name == null;
				if (flag10)
				{
					for (int k = 0; k < this.m_ObsoleteNames.Length; k++)
					{
						bool flag11 = bag.TryGetAttributeValue(this.m_ObsoleteNames[k], out value);
						if (flag11)
						{
							bool flag12 = cc.visualTreeAsset != null;
							if (flag12)
							{
							}
							return true;
						}
					}
					value = null;
					flag2 = false;
				}
				else
				{
					bool flag13 = !bag.TryGetAttributeValue(this.name, out value);
					if (flag13)
					{
						bool flag14 = this.m_ObsoleteNames != null;
						if (flag14)
						{
							for (int l = 0; l < this.m_ObsoleteNames.Length; l++)
							{
								bool flag15 = bag.TryGetAttributeValue(this.m_ObsoleteNames[l], out value);
								if (flag15)
								{
									bool flag16 = cc.visualTreeAsset != null;
									if (flag16)
									{
									}
									return true;
								}
							}
						}
						value = null;
						flag2 = false;
					}
					else
					{
						flag2 = true;
					}
				}
			}
			return flag2;
		}

		// Token: 0x0600184E RID: 6222 RVA: 0x000647DC File Offset: 0x000629DC
		protected bool TryGetValueFromBag<T>(IUxmlAttributes bag, CreationContext cc, Func<string, T, T> converterFunc, T defaultValue, ref T value)
		{
			string text;
			bool flag = this.TryGetValueFromBagAsString(bag, cc, out text);
			bool flag3;
			if (flag)
			{
				bool flag2 = converterFunc != null;
				if (flag2)
				{
					value = converterFunc.Invoke(text, defaultValue);
				}
				else
				{
					value = defaultValue;
				}
				flag3 = true;
			}
			else
			{
				flag3 = false;
			}
			return flag3;
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x0006482C File Offset: 0x00062A2C
		protected T GetValueFromBag<T>(IUxmlAttributes bag, CreationContext cc, Func<string, T, T> converterFunc, T defaultValue)
		{
			bool flag = converterFunc == null;
			if (flag)
			{
				throw new ArgumentNullException("converterFunc");
			}
			string text;
			bool flag2 = this.TryGetValueFromBagAsString(bag, cc, out text);
			T t;
			if (flag2)
			{
				t = converterFunc.Invoke(text, defaultValue);
			}
			else
			{
				t = defaultValue;
			}
			return t;
		}

		// Token: 0x04000A70 RID: 2672
		protected const string xmlSchemaNamespace = "http://www.w3.org/2001/XMLSchema";

		// Token: 0x04000A72 RID: 2674
		private string[] m_ObsoleteNames;

		// Token: 0x020002D1 RID: 721
		public enum Use
		{
			// Token: 0x04000A78 RID: 2680
			None,
			// Token: 0x04000A79 RID: 2681
			Optional,
			// Token: 0x04000A7A RID: 2682
			Prohibited,
			// Token: 0x04000A7B RID: 2683
			Required
		}
	}
}
