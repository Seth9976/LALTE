using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002F1 RID: 753
	public class UxmlValueMatches : UxmlTypeRestriction
	{
		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x060018F1 RID: 6385 RVA: 0x00065D36 File Offset: 0x00063F36
		// (set) Token: 0x060018F2 RID: 6386 RVA: 0x00065D3E File Offset: 0x00063F3E
		public string regex { get; set; }

		// Token: 0x060018F3 RID: 6387 RVA: 0x00065D48 File Offset: 0x00063F48
		public override bool Equals(UxmlTypeRestriction other)
		{
			UxmlValueMatches uxmlValueMatches = other as UxmlValueMatches;
			bool flag = uxmlValueMatches == null;
			return !flag && this.regex == uxmlValueMatches.regex;
		}
	}
}
