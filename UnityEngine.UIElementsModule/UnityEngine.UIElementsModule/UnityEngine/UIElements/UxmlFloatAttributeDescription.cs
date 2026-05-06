using System;
using System.Globalization;

namespace UnityEngine.UIElements
{
	// Token: 0x020002D5 RID: 725
	public class UxmlFloatAttributeDescription : TypedUxmlAttributeDescription<float>
	{
		// Token: 0x0600185D RID: 6237 RVA: 0x00064984 File Offset: 0x00062B84
		public UxmlFloatAttributeDescription()
		{
			base.type = "float";
			base.typeNamespace = "http://www.w3.org/2001/XMLSchema";
			base.defaultValue = 0f;
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x0600185E RID: 6238 RVA: 0x000649B4 File Offset: 0x00062BB4
		public override string defaultValueAsString
		{
			get
			{
				return base.defaultValue.ToString(CultureInfo.InvariantCulture.NumberFormat);
			}
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x000649E0 File Offset: 0x00062BE0
		public override float GetValueFromBag(IUxmlAttributes bag, CreationContext cc)
		{
			return base.GetValueFromBag<float>(bag, cc, (string s, float f) => UxmlFloatAttributeDescription.ConvertValueToFloat(s, f), base.defaultValue);
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x00064A20 File Offset: 0x00062C20
		public bool TryGetValueFromBag(IUxmlAttributes bag, CreationContext cc, ref float value)
		{
			return base.TryGetValueFromBag<float>(bag, cc, (string s, float f) => UxmlFloatAttributeDescription.ConvertValueToFloat(s, f), base.defaultValue, ref value);
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x00064A60 File Offset: 0x00062C60
		private static float ConvertValueToFloat(string v, float defaultValue)
		{
			float num;
			bool flag = v == null || !float.TryParse(v, 167, CultureInfo.InvariantCulture, ref num);
			float num2;
			if (flag)
			{
				num2 = defaultValue;
			}
			else
			{
				num2 = num;
			}
			return num2;
		}
	}
}
