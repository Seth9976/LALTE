using System;
using UnityEngine;

// Token: 0x02000034 RID: 52
public class BootScreenPositionLocator : MonoBehaviour
{
	// Token: 0x060001CC RID: 460 RVA: 0x00010878 File Offset: 0x0000EA78
	public Vector3 GetPosition(Camera hCamera)
	{
		if (!hCamera.orthographic)
		{
			return base.transform.position;
		}
		float aspect = hCamera.aspect;
		float orthographicSize = hCamera.orthographicSize;
		float num = orthographicSize * aspect;
		Vector3 zero = Vector3.zero;
		switch (this.horizontalAlignment)
		{
		case SGAlignmentHorizontal.Left:
			zero.x = -num + this.offsetX;
			break;
		case SGAlignmentHorizontal.Center:
			zero.x = this.offsetX;
			break;
		case SGAlignmentHorizontal.Right:
			zero.x = num - this.offsetX;
			break;
		}
		SGAlignmentVertical sgalignmentVertical = this.verticalAlignment;
		if (sgalignmentVertical != SGAlignmentVertical.Top)
		{
			if (sgalignmentVertical != SGAlignmentVertical.Center)
			{
				if (sgalignmentVertical == SGAlignmentVertical.Bottom)
				{
					zero.y = -orthographicSize + this.offsetY;
				}
			}
			else
			{
				zero.y = this.offsetY;
			}
		}
		else
		{
			zero.y = orthographicSize - this.offsetY;
		}
		return zero;
	}

	// Token: 0x0400046E RID: 1134
	public SGAlignmentHorizontal horizontalAlignment = SGAlignmentHorizontal.Center;

	// Token: 0x0400046F RID: 1135
	public SGAlignmentVertical verticalAlignment = SGAlignmentVertical.Center;

	// Token: 0x04000470 RID: 1136
	public float offsetX;

	// Token: 0x04000471 RID: 1137
	public float offsetY;
}
