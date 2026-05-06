using System;
using UnityEngine;

// Token: 0x0200010C RID: 268
public class NodeInteractFlagResponder : MonoBehaviour
{
	// Token: 0x04000DF1 RID: 3569
	public string flag;

	// Token: 0x04000DF2 RID: 3570
	public NodeInteractFlagResponder.ReponderMode mode;

	// Token: 0x04000DF3 RID: 3571
	public bool forceNoGroupingInBuild;

	// Token: 0x0200034E RID: 846
	public enum ReponderMode
	{
		// Token: 0x04002693 RID: 9875
		Activated,
		// Token: 0x04002694 RID: 9876
		Deactivated
	}
}
