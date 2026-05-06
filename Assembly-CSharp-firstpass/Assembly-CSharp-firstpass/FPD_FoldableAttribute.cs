using System;
using UnityEngine;

// Token: 0x02000005 RID: 5
public class FPD_FoldableAttribute : PropertyAttribute
{
	// Token: 0x06000012 RID: 18 RVA: 0x0000249D File Offset: 0x0000069D
	public FPD_FoldableAttribute(string boolFoldVariable)
	{
		this.FoldVariable = boolFoldVariable;
	}

	// Token: 0x04000001 RID: 1
	public string FoldVariable;
}
