using System;
using System.Globalization;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x020001FF RID: 511
	public static class FColorMethods
	{
		// Token: 0x06000F20 RID: 3872 RVA: 0x000276FC File Offset: 0x000258FC
		public static Color ChangeColorAlpha(this Color color, float alpha)
		{
			return new Color(color.r, color.g, color.b, alpha);
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x00027716 File Offset: 0x00025916
		public static Color ChangeColorsValue(this Color color, float brightenOrDarken = 0f)
		{
			return new Color(color.r + brightenOrDarken, color.g + brightenOrDarken, color.b + brightenOrDarken, color.a);
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x0002773C File Offset: 0x0002593C
		public static Color32 HexToColor(this string hex)
		{
			if (string.IsNullOrEmpty(hex))
			{
				FDebug.LogRed("Trying convert from hex to color empty string!");
				return Color.white;
			}
			uint num = 255U;
			hex = hex.Replace("#", "");
			hex = hex.Replace("0x", "");
			if (!uint.TryParse(hex, NumberStyles.HexNumber, null, out num))
			{
				Debug.Log("Error during converting hex string.");
				return Color.white;
			}
			return new Color32((byte)(((ulong)num & 18446744073692774400UL) >> 24), (byte)((num & 16711680U) >> 16), (byte)((num & 65280U) >> 8), (byte)(num & 255U));
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x000277E4 File Offset: 0x000259E4
		public static string ColorToHex(this Color32 color, bool addHash = true)
		{
			string text = "";
			if (addHash)
			{
				text = "#";
			}
			return text + string.Format("{0}{1}{2}{3}", new object[]
			{
				(color.r.ToString("X").Length == 1) ? string.Format("0{0}", color.r.ToString("X")) : color.r.ToString("X"),
				(color.g.ToString("X").Length == 1) ? string.Format("0{0}", color.g.ToString("X")) : color.g.ToString("X"),
				(color.b.ToString("X").Length == 1) ? string.Format("0{0}", color.b.ToString("X")) : color.b.ToString("X"),
				(color.a.ToString("X").Length == 1) ? string.Format("0{0}", color.a.ToString("X")) : color.a.ToString("X")
			});
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x00027940 File Offset: 0x00025B40
		public static string ColorToHex(this Color color, bool addHash = true)
		{
			return new Color32((byte)(color.r * 255f), (byte)(color.g * 255f), (byte)(color.b * 255f), (byte)(color.a * 255f)).ColorToHex(addHash);
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x0002798C File Offset: 0x00025B8C
		public static void LerpMaterialColor(this Material mat, string property, Color targetColor, float deltaMultiplier = 8f)
		{
			if (mat == null)
			{
				return;
			}
			if (!mat.HasProperty(property))
			{
				Debug.LogError(string.Concat(new string[]
				{
					"Material ",
					mat.name,
					" don't have property '",
					property,
					"'  in shader ",
					mat.shader.name
				}));
				return;
			}
			Color color = mat.GetColor(property);
			mat.SetColor(property, Color.Lerp(color, targetColor, Time.deltaTime * deltaMultiplier));
		}
	}
}
