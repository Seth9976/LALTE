using System;
using UnityEngine;

// Token: 0x0200000A RID: 10
public class FPD_OverridableFloatAttribute : PropertyAttribute
{
	// Token: 0x06000018 RID: 24 RVA: 0x0000254A File Offset: 0x0000074A
	public FPD_OverridableFloatAttribute(string boolVariableName, string targetVariableName, int labelWidth = 90)
	{
		this.BoolVarName = boolVariableName;
		this.TargetVarName = targetVariableName;
		this.LabelWidth = labelWidth;
	}

	// Token: 0x0400000A RID: 10
	public string BoolVarName;

	// Token: 0x0400000B RID: 11
	public string TargetVarName;

	// Token: 0x0400000C RID: 12
	public int LabelWidth;
}
