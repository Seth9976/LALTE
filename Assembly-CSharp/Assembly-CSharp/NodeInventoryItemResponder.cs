using System;
using UnityEngine;

// Token: 0x0200010D RID: 269
public class NodeInventoryItemResponder : MonoBehaviour
{
	// Token: 0x04000DF4 RID: 3572
	public InventoryItem inventoryItem;

	// Token: 0x04000DF5 RID: 3573
	public NodeInventoryItemResponder.ReponderMode mode;

	// Token: 0x0200034F RID: 847
	public enum ReponderMode
	{
		// Token: 0x04002696 RID: 9878
		Activated,
		// Token: 0x04002697 RID: 9879
		Deactivated
	}
}
