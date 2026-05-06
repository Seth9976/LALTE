using System;
using UnityEngine;

// Token: 0x02000092 RID: 146
public class SGGameEffectCameraInfo
{
	// Token: 0x060006B6 RID: 1718 RVA: 0x0002BC84 File Offset: 0x00029E84
	public void Set(Camera hCamera)
	{
		this.m_nCullingMask = 0;
		this.m_hCamera = hCamera;
		this.m_hCameraTransform = null;
		if (this.m_hCamera != null)
		{
			this.m_hCameraTransform = this.m_hCamera.transform;
			this.m_vCameraForward = this.m_hCamera.transform.forward;
			this.m_vCameraBackward = -this.m_vCameraForward;
			this.m_vCameraPosition = this.m_hCameraTransform.position;
			this.m_vCameraUp = this.m_hCameraTransform.up;
			this.m_vCameraDown = -this.m_vCameraUp;
			this.m_nCullingMask = this.m_hCamera.cullingMask;
		}
	}

	// Token: 0x040007B2 RID: 1970
	public Camera m_hCamera;

	// Token: 0x040007B3 RID: 1971
	public Transform m_hCameraTransform;

	// Token: 0x040007B4 RID: 1972
	public Vector3 m_vCameraUp;

	// Token: 0x040007B5 RID: 1973
	public Vector3 m_vCameraDown;

	// Token: 0x040007B6 RID: 1974
	public Vector3 m_vCameraForward;

	// Token: 0x040007B7 RID: 1975
	public Vector3 m_vCameraBackward;

	// Token: 0x040007B8 RID: 1976
	public Vector3 m_vCameraPosition;

	// Token: 0x040007B9 RID: 1977
	public int m_nCullingMask;
}
