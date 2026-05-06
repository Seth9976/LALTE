using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200005C RID: 92
public class SGCommonLocalizedStrings : ScriptableObject, ISerializationCallbackReceiver
{
	// Token: 0x060003B0 RID: 944 RVA: 0x0001711B File Offset: 0x0001531B
	private static SGCommonLocalizedStrings GetInstance()
	{
		if (SGCommonLocalizedStrings.l_hInstance == null)
		{
			SGCommonLocalizedStrings.l_hInstance = Resources.Load<SGCommonLocalizedStrings>("commonLocalizedStrings");
			if (SGCommonLocalizedStrings.l_hInstance == null)
			{
				Debug.LogError("No Common String Lookup!");
			}
		}
		return SGCommonLocalizedStrings.l_hInstance;
	}

	// Token: 0x060003B1 RID: 945 RVA: 0x00017158 File Offset: 0x00015358
	public static bool GetCommonTag(string sText, out string sTag)
	{
		sTag = string.Empty;
		SGCommonLocalizedStrings instance = SGCommonLocalizedStrings.GetInstance();
		return !(instance == null) && instance.GetCommonTag_Internal(sText, out sTag);
	}

	// Token: 0x060003B2 RID: 946 RVA: 0x00017185 File Offset: 0x00015385
	private bool GetCommonTag_Internal(string sText, out string sTag)
	{
		return this.m_hTextToTagDictionary.TryGetValue(sText, out sTag);
	}

	// Token: 0x060003B3 RID: 947 RVA: 0x00017194 File Offset: 0x00015394
	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
	}

	// Token: 0x060003B4 RID: 948 RVA: 0x00017196 File Offset: 0x00015396
	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
		this.InitLookup();
	}

	// Token: 0x060003B5 RID: 949 RVA: 0x000171A0 File Offset: 0x000153A0
	public void InitLookup()
	{
		this.m_hTextToTagDictionary.Clear();
		int i = 0;
		int count = this.textToTagLookup.Count;
		while (i < count)
		{
			this.m_hTextToTagDictionary.Add(this.textToTagLookup[i].text, this.textToTagLookup[i].GetTag());
			i++;
		}
	}

	// Token: 0x04000569 RID: 1385
	private static readonly string TAGPREFIX = "SGT_COMMON_S";

	// Token: 0x0400056A RID: 1386
	private static readonly string TAGPREFIX_ = "SGT_COMMON_S_";

	// Token: 0x0400056B RID: 1387
	private static SGCommonLocalizedStrings l_hInstance = null;

	// Token: 0x0400056C RID: 1388
	public List<SGCommonLocalizedStrings.TextToTag> textToTagLookup = new List<SGCommonLocalizedStrings.TextToTag>();

	// Token: 0x0400056D RID: 1389
	private Dictionary<string, string> m_hTextToTagDictionary = new Dictionary<string, string>();

	// Token: 0x0200023A RID: 570
	public class SGCommonTagAttribute : PropertyAttribute
	{
	}

	// Token: 0x0200023B RID: 571
	[Serializable]
	public class TextToTag
	{
		// Token: 0x06001B63 RID: 7011 RVA: 0x000E294F File Offset: 0x000E0B4F
		public TextToTag(string sText, string sTag)
		{
			this.text = sText;
			this.tag = sTag;
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x000E2965 File Offset: 0x000E0B65
		public string GetTag()
		{
			if (this.tag.StartsWith("SGT_"))
			{
				return this.tag;
			}
			return string.Format("{0}_{1}", SGCommonLocalizedStrings.TAGPREFIX, this.tag.ToUpper());
		}

		// Token: 0x040020E9 RID: 8425
		public string text;

		// Token: 0x040020EA RID: 8426
		[SGCommonLocalizedStrings.SGCommonTagAttribute]
		public string tag;
	}
}
