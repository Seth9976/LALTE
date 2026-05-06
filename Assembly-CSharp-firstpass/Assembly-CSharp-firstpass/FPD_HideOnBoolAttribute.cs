using System;
using UnityEngine;

// Token: 0x02000007 RID: 7
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Property | AttributeTargets.Field, Inherited = true)]
public class FPD_HideOnBoolAttribute : PropertyAttribute
{
	// Token: 0x06000014 RID: 20 RVA: 0x000024D2 File Offset: 0x000006D2
	public FPD_HideOnBoolAttribute(string boolVariableName)
	{
		this.BoolVarName = boolVariableName;
		this.HideInInspector = false;
	}

	// Token: 0x06000015 RID: 21 RVA: 0x000024F3 File Offset: 0x000006F3
	public FPD_HideOnBoolAttribute(string conditionalSourceField, bool hideInInspector)
	{
		this.BoolVarName = conditionalSourceField;
		this.HideInInspector = hideInInspector;
	}

	// Token: 0x04000006 RID: 6
	public string BoolVarName = "";

	// Token: 0x04000007 RID: 7
	public bool HideInInspector;
}
