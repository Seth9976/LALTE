using System;
using System.Globalization;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x0200036F RID: 879
	internal static class StyleSheetExtensions
	{
		// Token: 0x06001C57 RID: 7255 RVA: 0x00086724 File Offset: 0x00084924
		public static string ReadAsString(this StyleSheet sheet, StyleValueHandle handle)
		{
			string text = string.Empty;
			switch (handle.valueType)
			{
			case StyleValueType.Keyword:
				text = sheet.ReadKeyword(handle).ToUssString();
				break;
			case StyleValueType.Float:
				text = sheet.ReadFloat(handle).ToString(CultureInfo.InvariantCulture.NumberFormat);
				break;
			case StyleValueType.Dimension:
				text = sheet.ReadDimension(handle).ToString();
				break;
			case StyleValueType.Color:
				text = sheet.ReadColor(handle).ToString();
				break;
			case StyleValueType.ResourcePath:
				text = sheet.ReadResourcePath(handle);
				break;
			case StyleValueType.AssetReference:
				text = sheet.ReadAssetReference(handle).ToString();
				break;
			case StyleValueType.Enum:
				text = sheet.ReadEnum(handle);
				break;
			case StyleValueType.Variable:
				text = sheet.ReadVariable(handle);
				break;
			case StyleValueType.String:
				text = sheet.ReadString(handle);
				break;
			case StyleValueType.Function:
				text = sheet.ReadFunctionName(handle);
				break;
			case StyleValueType.CommaSeparator:
				text = ",";
				break;
			case StyleValueType.ScalableImage:
				text = sheet.ReadScalableImage(handle).ToString();
				break;
			default:
				text = "Error reading value type (" + handle.valueType.ToString() + ") at index " + handle.valueIndex.ToString();
				break;
			}
			return text;
		}

		// Token: 0x06001C58 RID: 7256 RVA: 0x0008688C File Offset: 0x00084A8C
		public static bool IsVarFunction(this StyleValueHandle handle)
		{
			return handle.valueType == StyleValueType.Function && handle.valueIndex == 1;
		}
	}
}
