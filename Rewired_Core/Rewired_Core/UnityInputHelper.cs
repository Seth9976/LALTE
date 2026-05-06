using System;
using Rewired.Utils;
using UnityEngine;

namespace Rewired
{
	// Token: 0x020000E7 RID: 231
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	[CustomObfuscation(rename = false)]
	internal static class UnityInputHelper
	{
		// Token: 0x06000776 RID: 1910 RVA: 0x000483D0 File Offset: 0x000465D0
		static UnityInputHelper()
		{
			for (int i = 0; i < UnityInputHelper.iSTjeGCfVygFUgOZOXyTsxQPTSiV.Length; i++)
			{
				UnityInputHelper.iSTjeGCfVygFUgOZOXyTsxQPTSiV[i] = new UnityInputHelper.wuGyqQPMINtEzBzUheycPcPONmjH(i);
			}
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x000173DD File Offset: 0x000155DD
		public static float GetJoystickAxisValueByJoystickId(int joystickId, int axisIndex)
		{
			if (joystickId <= 0 || joystickId > 16)
			{
				return 0f;
			}
			if (axisIndex >= 29)
			{
				return 0f;
			}
			return Input.GetAxis(UnityInputHelper.iSTjeGCfVygFUgOZOXyTsxQPTSiV[joystickId - 1].fjUpGhnBwtepXKBXAWIeFJXPZEJC[axisIndex]);
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x0001740E File Offset: 0x0001560E
		public static float GetJoystickAxisRawValueByJoystickId(int joystickId, int axisIndex)
		{
			if (joystickId <= 0 || joystickId > 16)
			{
				return 0f;
			}
			if (axisIndex >= 29)
			{
				return 0f;
			}
			return Input.GetAxisRaw(UnityInputHelper.iSTjeGCfVygFUgOZOXyTsxQPTSiV[joystickId - 1].fjUpGhnBwtepXKBXAWIeFJXPZEJC[axisIndex]);
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x0001743F File Offset: 0x0001563F
		public static float GetJoystickAxisValueByJoystickIndex(int joystickIndex, int axisIndex)
		{
			return UnityInputHelper.GetJoystickAxisValueByJoystickId(joystickIndex + 1, axisIndex);
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x0001744A File Offset: 0x0001564A
		public static float GetJoystickAxisRawValueByJoystickIndex(int joystickIndex, int axisIndex)
		{
			return UnityInputHelper.GetJoystickAxisRawValueByJoystickId(joystickIndex + 1, axisIndex);
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00048408 File Offset: 0x00046608
		public static bool GetJoystickButtonValueByJoystickId(int joystickId, int buttonIndex)
		{
			if (joystickId <= 0 || joystickId > 16)
			{
				return false;
			}
			if (buttonIndex >= 20)
			{
				return false;
			}
			int num = joystickId - 1;
			if (joystickId <= 16)
			{
				return Input.GetKey(KeyCode.Joystick1Button0 + 20 * num + buttonIndex);
			}
			return Input.GetButton(UnityInputHelper.iSTjeGCfVygFUgOZOXyTsxQPTSiV[num].swIADBlyHtnCRdnytPiIcGxBOWeu[buttonIndex]);
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00017455 File Offset: 0x00015655
		public static bool GetJoystickButtonValueByJoystickIndex(int joystickIndex, int buttonIndex)
		{
			return UnityInputHelper.GetJoystickButtonValueByJoystickId(joystickIndex + 1, buttonIndex);
		}

		// Token: 0x0400060F RID: 1551
		private static UnityInputHelper.wuGyqQPMINtEzBzUheycPcPONmjH[] iSTjeGCfVygFUgOZOXyTsxQPTSiV = new UnityInputHelper.wuGyqQPMINtEzBzUheycPcPONmjH[16];

		// Token: 0x020000E8 RID: 232
		private class wuGyqQPMINtEzBzUheycPcPONmjH
		{
			// Token: 0x0600077D RID: 1917 RVA: 0x00048458 File Offset: 0x00046658
			public wuGyqQPMINtEzBzUheycPcPONmjH(int A_1)
			{
				this.fjUpGhnBwtepXKBXAWIeFJXPZEJC = new string[29];
				for (int i = 0; i < this.fjUpGhnBwtepXKBXAWIeFJXPZEJC.Length; i++)
				{
					this.fjUpGhnBwtepXKBXAWIeFJXPZEJC[i] = UnityTools.GetUnityInputAxisName(A_1, i);
				}
				if (A_1 + 1 > 16)
				{
					this.swIADBlyHtnCRdnytPiIcGxBOWeu = new string[20];
					for (int j = 0; j < this.swIADBlyHtnCRdnytPiIcGxBOWeu.Length; j++)
					{
						this.swIADBlyHtnCRdnytPiIcGxBOWeu[j] = UnityTools.GetUnityInputButtonName(A_1, j);
					}
				}
			}

			// Token: 0x04000610 RID: 1552
			public string[] fjUpGhnBwtepXKBXAWIeFJXPZEJC;

			// Token: 0x04000611 RID: 1553
			public string[] swIADBlyHtnCRdnytPiIcGxBOWeu;
		}
	}
}
