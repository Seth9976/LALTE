using System;
using UnityEngine;

// Token: 0x020000FB RID: 251
public interface IActiveObject
{
	// Token: 0x06000C25 RID: 3109
	Transform GetTransform();

	// Token: 0x06000C26 RID: 3110
	bool ActiveUpdate(float fDeltaTime);

	// Token: 0x06000C27 RID: 3111
	void OnActiveUpdateStart();

	// Token: 0x06000C28 RID: 3112
	void OnActiveUpdateEnd();
}
