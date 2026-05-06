using System;
using UnityEngine;

// Token: 0x0200001C RID: 28
public class SGDampedFollowTransform : MonoBehaviour
{
	// Token: 0x06000131 RID: 305 RVA: 0x0000B848 File Offset: 0x00009A48
	private void LateUpdate()
	{
		Vector3 position = base.transform.position;
		SGDampedSpringMotion.Update(ref position, ref this.m_vVelocity, this.followTransform.position, this.angularFrequency, this.dampeningRatio, Time.deltaTime);
		base.transform.position = position;
	}

	// Token: 0x0400018F RID: 399
	public Transform followTransform;

	// Token: 0x04000190 RID: 400
	public Vector3 m_vVelocity;

	// Token: 0x04000191 RID: 401
	public float angularFrequency = 5f;

	// Token: 0x04000192 RID: 402
	public float dampeningRatio = 0.5f;
}
