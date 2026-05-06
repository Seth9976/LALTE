using System;
using UnityEngine;

// Token: 0x02000153 RID: 339
[Serializable]
public class CameraGripParams
{
	// Token: 0x06001065 RID: 4197 RVA: 0x00086594 File Offset: 0x00084794
	public void Sample(float fTime, float fScale, out Vector3 vAdditivePosition, out Quaternion qAdditiveRotation)
	{
		this.additivePositionX.postWrapMode = WrapMode.Loop;
		this.additivePositionY.postWrapMode = WrapMode.Loop;
		this.additivePositionZ.postWrapMode = WrapMode.Loop;
		this.additiveRotationX.postWrapMode = WrapMode.Loop;
		this.additiveRotationY.postWrapMode = WrapMode.Loop;
		this.additiveRotationZ.postWrapMode = WrapMode.Loop;
		vAdditivePosition.x = this.additivePositionX.Evaluate(fTime / this.additivePositionTimeX);
		vAdditivePosition.y = this.additivePositionY.Evaluate(fTime / this.additivePositionTimeY);
		vAdditivePosition.z = this.additivePositionZ.Evaluate(fTime / this.additivePositionTimeZ);
		Vector3 vector;
		vector.x = this.additiveRotationX.Evaluate(fTime / this.additiveRotationTimeX);
		vector.y = this.additiveRotationY.Evaluate(fTime / this.additiveRotationTimeY);
		vector.z = this.additiveRotationZ.Evaluate(fTime / this.additiveRotationTimeZ);
		vAdditivePosition *= fScale;
		vector *= fScale;
		qAdditiveRotation = Quaternion.Euler(vector);
	}

	// Token: 0x040012EC RID: 4844
	[CopyableAnimCurve]
	public AnimationCurve additivePositionX = AnimationCurve.Constant(0f, 1f, 0f);

	// Token: 0x040012ED RID: 4845
	public float additivePositionTimeX = 1f;

	// Token: 0x040012EE RID: 4846
	[CopyableAnimCurve]
	public AnimationCurve additivePositionY = AnimationCurve.Constant(0f, 1f, 0f);

	// Token: 0x040012EF RID: 4847
	public float additivePositionTimeY = 1f;

	// Token: 0x040012F0 RID: 4848
	[CopyableAnimCurve]
	public AnimationCurve additivePositionZ = AnimationCurve.Constant(0f, 1f, 0f);

	// Token: 0x040012F1 RID: 4849
	public float additivePositionTimeZ = 1f;

	// Token: 0x040012F2 RID: 4850
	[CopyableAnimCurve]
	public AnimationCurve additiveRotationX = AnimationCurve.Constant(0f, 1f, 0f);

	// Token: 0x040012F3 RID: 4851
	public float additiveRotationTimeX = 1f;

	// Token: 0x040012F4 RID: 4852
	[CopyableAnimCurve]
	public AnimationCurve additiveRotationY = AnimationCurve.Constant(0f, 1f, 0f);

	// Token: 0x040012F5 RID: 4853
	public float additiveRotationTimeY = 1f;

	// Token: 0x040012F6 RID: 4854
	[CopyableAnimCurve]
	public AnimationCurve additiveRotationZ = AnimationCurve.Constant(0f, 1f, 0f);

	// Token: 0x040012F7 RID: 4855
	public float additiveRotationTimeZ = 1f;
}
