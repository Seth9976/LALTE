using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

// Token: 0x02000105 RID: 261
public static class LevelLocalizationTools
{
	// Token: 0x06000C8D RID: 3213 RVA: 0x0005A826 File Offset: 0x00058A26
	public static string SelectString(string sGameText, string sTag)
	{
		if (string.IsNullOrEmpty(sGameText) || SGTextHandler.IsTag(sGameText))
		{
			return sGameText;
		}
		if (!LevelLocalizationTools.l_bUseLocalization)
		{
			return sGameText;
		}
		return sTag;
	}

	// Token: 0x06000C8E RID: 3214 RVA: 0x0005A844 File Offset: 0x00058A44
	public static bool NeedsLocalization(string sText)
	{
		return !string.IsNullOrEmpty(sText) && !SGTextHandler.IsTag(sText);
	}

	// Token: 0x06000C8F RID: 3215 RVA: 0x0005A859 File Offset: 0x00058A59
	public static string CreateGeneratedTagBase(string sTypeTag)
	{
		return LevelLocalizationTools.GENERATED_TAG_BASE + sTypeTag;
	}

	// Token: 0x06000C90 RID: 3216 RVA: 0x0005A868 File Offset: 0x00058A68
	public static string SanitizeStringForTagUsage(string sInput)
	{
		LevelLocalizationTools.l_hTagSanitizer.Clear();
		int i = 0;
		int length = sInput.Length;
		while (i < length)
		{
			char c = sInput[i];
			if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9'))
			{
				LevelLocalizationTools.l_hTagSanitizer.Append(c);
			}
			i++;
		}
		return LevelLocalizationTools.l_hTagSanitizer.ToString().ToUpper();
	}

	// Token: 0x06000C91 RID: 3217 RVA: 0x0005A8D4 File Offset: 0x00058AD4
	public static bool GetCommonTag(string sText, out string sTag)
	{
		return SGCommonLocalizedStrings.GetCommonTag(sText, out sTag);
	}

	// Token: 0x06000C92 RID: 3218 RVA: 0x0005A8E0 File Offset: 0x00058AE0
	public static bool IsTargetForLocalization(string sText, out string sOutput)
	{
		sOutput = sText;
		LevelLocalizationTools.CleanupDoNotTranslate(ref sOutput);
		sOutput = Regex.Replace(sOutput, "<[^>]+>", string.Empty);
		sOutput = Regex.Replace(sOutput, "{[^}]+}", string.Empty);
		sOutput = Regex.Replace(sOutput, "\\[[^\\]]+\\]", string.Empty);
		sOutput = Regex.Replace(sOutput, "[\\d-]", string.Empty);
		sOutput = sOutput.Replace(".", string.Empty);
		sOutput = sOutput.Replace(",", string.Empty);
		sOutput = sOutput.Replace(":", string.Empty);
		sOutput = sOutput.Replace("!", string.Empty);
		sOutput = sOutput.Replace("?", string.Empty);
		sOutput = sOutput.Replace("“", string.Empty);
		sOutput = sOutput.Replace("”", string.Empty);
		sOutput = sOutput.Replace("/", string.Empty);
		sOutput = sOutput.Trim();
		return sOutput.Length > 0;
	}

	// Token: 0x06000C93 RID: 3219 RVA: 0x0005A9F0 File Offset: 0x00058BF0
	private static void CleanupDoNotTranslate(ref string sText)
	{
		if (!sText.Contains("<dnt>"))
		{
			return;
		}
		bool flag = true;
		while (flag)
		{
			int num = sText.IndexOf("<dnt>");
			int num2 = sText.IndexOf("</dnt>");
			if (num == -1 || num2 == -1)
			{
				flag = false;
			}
			else
			{
				sText = sText.Replace(sText.Substring(num, num2 + 6 - num), string.Empty);
			}
		}
	}

	// Token: 0x06000C94 RID: 3220 RVA: 0x0005AA54 File Offset: 0x00058C54
	public static bool ExtractDoNotTranslate(string sText, List<string> hAdditiveOutput)
	{
		if (!sText.Contains("<dnt>"))
		{
			return false;
		}
		bool flag = true;
		while (flag)
		{
			int num = sText.IndexOf("<dnt>");
			int num2 = sText.IndexOf("</dnt>");
			if (num == -1 || num2 == -1)
			{
				flag = false;
			}
			else
			{
				string text = sText.Substring(num, num2 + 6 - num);
				sText = sText.Replace(text, string.Empty);
				text = Regex.Replace(text, "<[^>]+>", string.Empty);
				hAdditiveOutput.AddUnique(text);
			}
		}
		return true;
	}

	// Token: 0x04000D9B RID: 3483
	public static bool l_bUseLocalization = false;

	// Token: 0x04000D9C RID: 3484
	public static readonly string GENERATED_TAG_BASE = "SGT_G_";

	// Token: 0x04000D9D RID: 3485
	private static StringBuilder l_hTagSanitizer = new StringBuilder(128);
}
