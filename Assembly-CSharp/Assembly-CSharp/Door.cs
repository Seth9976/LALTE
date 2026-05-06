using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000F6 RID: 246
[DisallowMultipleComponent]
public class Door : MonoBehaviour
{
	// Token: 0x04000CF5 RID: 3317
	public bool mazeManNoSpawn;

	// Token: 0x04000CF6 RID: 3318
	[NonSerialized]
	private GameObject m_Prefab;

	// Token: 0x04000CF7 RID: 3319
	public List<RoomParent> destinationRooms = new List<RoomParent>();
}
