using System;
using UnityEngine;

// Token: 0x02000049 RID: 73
public class SGLocalizedTextAreaAttribute : PropertyAttribute
{
	// Token: 0x0600029C RID: 668 RVA: 0x00013A95 File Offset: 0x00011C95
	public SGLocalizedTextAreaAttribute()
	{
		this.m_nMinLines = 3;
		this.m_nMaxLines = 3;
	}

	// Token: 0x0600029D RID: 669 RVA: 0x00013AAB File Offset: 0x00011CAB
	public SGLocalizedTextAreaAttribute(int nMinLines, int mMaxLines)
	{
		this.m_nMinLines = nMinLines;
		this.m_nMaxLines = mMaxLines;
	}

	// Token: 0x040004F4 RID: 1268
	public readonly int m_nMinLines;

	// Token: 0x040004F5 RID: 1269
	public readonly int m_nMaxLines;
}
