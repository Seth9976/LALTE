using System;
using UnityEngine;

// Token: 0x02000037 RID: 55
public class SGGameObject
{
	// Token: 0x06000204 RID: 516 RVA: 0x00011B53 File Offset: 0x0000FD53
	public SGGameObject()
	{
		this.hTransitionData = new SGTransitionData();
	}

	// Token: 0x06000205 RID: 517 RVA: 0x00011B84 File Offset: 0x0000FD84
	public void Clear()
	{
		this.hMesh = null;
		this.hRenderer = null;
		this.hTransform = null;
		this.hGameObject = null;
		this.hTransitionData.Reset();
		this.vTransitionInitialPos = Vector3.zero;
		this.vTransitionInitialScale = Vector3.one;
		this.nGameObjectPoolID = -1;
	}

	// Token: 0x06000206 RID: 518 RVA: 0x00011BD5 File Offset: 0x0000FDD5
	public void Release()
	{
		if (this.hGameObject != null)
		{
			global::UnityEngine.Object.Destroy(this.hGameObject);
			this.hGameObject = null;
			this.hTransform = null;
		}
	}

	// Token: 0x040004A0 RID: 1184
	public Mesh hMesh;

	// Token: 0x040004A1 RID: 1185
	public Renderer hRenderer;

	// Token: 0x040004A2 RID: 1186
	public Transform hTransform;

	// Token: 0x040004A3 RID: 1187
	public GameObject hGameObject;

	// Token: 0x040004A4 RID: 1188
	public SGTransitionData hTransitionData;

	// Token: 0x040004A5 RID: 1189
	public Vector3 vTransitionInitialPos = Vector3.zero;

	// Token: 0x040004A6 RID: 1190
	public Vector3 vTransitionInitialScale = Vector3.one;

	// Token: 0x040004A7 RID: 1191
	public bool bIsPooled;

	// Token: 0x040004A8 RID: 1192
	public int nGameObjectPoolID = -1;
}
