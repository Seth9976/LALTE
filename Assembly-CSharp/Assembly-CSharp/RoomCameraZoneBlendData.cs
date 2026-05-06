using System;

// Token: 0x02000155 RID: 341
public struct RoomCameraZoneBlendData
{
	// Token: 0x06001069 RID: 4201 RVA: 0x000869D7 File Offset: 0x00084BD7
	public void Blend(ref RoomCameraZoneData cameraData)
	{
		RoomCameraZoneData.Blend(ref cameraData, ref this.m_cameraData, this.m_bLinearBlend, this.m_fBlendValue);
	}

	// Token: 0x04001303 RID: 4867
	public RoomCameraZoneData m_cameraData;

	// Token: 0x04001304 RID: 4868
	public float m_fBlendValue;

	// Token: 0x04001305 RID: 4869
	public bool m_bLinearBlend;
}
