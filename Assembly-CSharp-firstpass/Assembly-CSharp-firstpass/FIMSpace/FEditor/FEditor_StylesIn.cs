using System;
using UnityEngine;

namespace FIMSpace.FEditor
{
	// Token: 0x0200020C RID: 524
	public class FEditor_StylesIn
	{
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000FE6 RID: 4070 RVA: 0x0002CB1A File Offset: 0x0002AD1A
		public static GUIStyle GrayBackground
		{
			get
			{
				return FEditor_StylesIn.Style(new Color32(128, 128, 127, 76));
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000FE7 RID: 4071 RVA: 0x0002CB39 File Offset: 0x0002AD39
		public static GUIStyle LGrayBackground
		{
			get
			{
				return FEditor_StylesIn.Style(new Color32(128, 128, 127, 36));
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000FE8 RID: 4072 RVA: 0x0002CB58 File Offset: 0x0002AD58
		public static GUIStyle LBlueBackground
		{
			get
			{
				return FEditor_StylesIn.Style(new Color32(0, 128, byte.MaxValue, 12));
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000FE9 RID: 4073 RVA: 0x0002CB76 File Offset: 0x0002AD76
		public static GUIStyle LNavy
		{
			get
			{
				return FEditor_StylesIn.Style(new Color32(167, 228, 243, 44));
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000FEA RID: 4074 RVA: 0x0002CB98 File Offset: 0x0002AD98
		public static GUIStyle Emerald
		{
			get
			{
				return FEditor_StylesIn.Style(new Color32(0, 200, 100, 44));
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000FEB RID: 4075 RVA: 0x0002CBB3 File Offset: 0x0002ADB3
		public static GUIStyle GreenBackground
		{
			get
			{
				return FEditor_StylesIn.Style(new Color32(0, 225, 86, 45));
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000FEC RID: 4076 RVA: 0x0002CBCE File Offset: 0x0002ADCE
		public static GUIStyle BlueBackground
		{
			get
			{
				return FEditor_StylesIn.Style(new Color32(0, 128, byte.MaxValue, 76));
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000FED RID: 4077 RVA: 0x0002CBEC File Offset: 0x0002ADEC
		public static GUIStyle RedBackground
		{
			get
			{
				return FEditor_StylesIn.Style(new Color32(225, 72, 72, 45));
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000FEE RID: 4078 RVA: 0x0002CC08 File Offset: 0x0002AE08
		public static GUIStyle YellowBackground
		{
			get
			{
				return FEditor_StylesIn.Style(new Color32(225, 244, 11, 45));
			}
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x0002CC28 File Offset: 0x0002AE28
		public static GUIStyle Style(Color bgColor)
		{
			GUIStyle guistyle = new GUIStyle(GUI.skin.box);
			Color[] array = new Color[] { bgColor };
			Texture2D texture2D = new Texture2D(1, 1);
			texture2D.SetPixels(array);
			texture2D.Apply();
			guistyle.normal.background = texture2D;
			return guistyle;
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x0002CC76 File Offset: 0x0002AE76
		public static void DrawUILine(Color color, int thickness = 2, int padding = 10)
		{
		}
	}
}
