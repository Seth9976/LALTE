using System;
using UnityEngine;

// Token: 0x0200007A RID: 122
[Serializable]
public class SGTransformAnimation
{
	// Token: 0x0600052A RID: 1322 RVA: 0x0002081C File Offset: 0x0001EA1C
	public void GetTransformAdditive(float fInterpolationValue, ref Vector3 vTranslation, ref Vector3 vRotation, ref Vector3 vScale)
	{
		if ((this.curveMask & (SGTransformAnimation.TransformFlag)7) != SGTransformAnimation.TransformFlag.None)
		{
			Vector3 vector;
			this.GetTranslation(fInterpolationValue, out vector);
			vTranslation += vector;
		}
		if ((this.curveMask & (SGTransformAnimation.TransformFlag)56) != SGTransformAnimation.TransformFlag.None)
		{
			Vector3 vector2;
			this.GetRotation(fInterpolationValue, out vector2);
			vRotation += vector2;
		}
		if ((this.curveMask & (SGTransformAnimation.TransformFlag)448) != SGTransformAnimation.TransformFlag.None)
		{
			Vector3 vector3;
			this.GetScale(fInterpolationValue, out vector3);
			vScale += vector3;
		}
	}

	// Token: 0x0600052B RID: 1323 RVA: 0x000208A0 File Offset: 0x0001EAA0
	public void GetTransform(float fInterpolationValue, out Vector3 vTranslation, out Vector3 vRotation, out Vector3 vScale)
	{
		vTranslation.x = (vTranslation.y = (vTranslation.z = 0f));
		vRotation.x = (vRotation.y = (vRotation.z = 0f));
		vScale.x = (vScale.y = (vScale.z = 0f));
		if ((this.curveMask & (SGTransformAnimation.TransformFlag)7) != SGTransformAnimation.TransformFlag.None)
		{
			this.GetTranslation(fInterpolationValue, out vTranslation);
		}
		if ((this.curveMask & (SGTransformAnimation.TransformFlag)56) != SGTransformAnimation.TransformFlag.None)
		{
			this.GetRotation(fInterpolationValue, out vRotation);
		}
		if ((this.curveMask & (SGTransformAnimation.TransformFlag)448) != SGTransformAnimation.TransformFlag.None)
		{
			this.GetScale(fInterpolationValue, out vScale);
		}
	}

	// Token: 0x0600052C RID: 1324 RVA: 0x00020944 File Offset: 0x0001EB44
	public void GetTranslation(float fInterpolationValue, out Vector3 vTranslation)
	{
		vTranslation.x = (vTranslation.y = (vTranslation.z = 0f));
		if ((this.curveMask & SGTransformAnimation.TransformFlag.TranslateX) != SGTransformAnimation.TransformFlag.None)
		{
			vTranslation.x = this.translateX.Evaluate(fInterpolationValue) * this.translateXMultiplier;
		}
		if ((this.curveMask & SGTransformAnimation.TransformFlag.TranslateY) != SGTransformAnimation.TransformFlag.None)
		{
			vTranslation.y = this.translateY.Evaluate(fInterpolationValue) * this.translateYMultiplier;
		}
		if ((this.curveMask & SGTransformAnimation.TransformFlag.TranslateZ) != SGTransformAnimation.TransformFlag.None)
		{
			vTranslation.z = this.translateY.Evaluate(fInterpolationValue) * this.translateZMultiplier;
		}
	}

	// Token: 0x0600052D RID: 1325 RVA: 0x000209D8 File Offset: 0x0001EBD8
	public void GetRotation(float fInterpolationValue, out Vector3 vRotation)
	{
		vRotation.x = (vRotation.y = (vRotation.z = 0f));
		if ((this.curveMask & SGTransformAnimation.TransformFlag.RotationX) != SGTransformAnimation.TransformFlag.None)
		{
			vRotation.x = this.rotateX.Evaluate(fInterpolationValue) * this.rotateXMultiplier;
		}
		if ((this.curveMask & SGTransformAnimation.TransformFlag.RotationY) != SGTransformAnimation.TransformFlag.None)
		{
			vRotation.y = this.rotateY.Evaluate(fInterpolationValue) * this.rotateYMultiplier;
		}
		if ((this.curveMask & SGTransformAnimation.TransformFlag.RotationZ) != SGTransformAnimation.TransformFlag.None)
		{
			vRotation.z = this.rotateZ.Evaluate(fInterpolationValue) * this.rotateZMultiplier;
		}
	}

	// Token: 0x0600052E RID: 1326 RVA: 0x00020A70 File Offset: 0x0001EC70
	public void GetScale(float fInterpolationValue, out Vector3 vScale)
	{
		vScale.x = (vScale.y = (vScale.z = 0f));
		if ((this.curveMask & SGTransformAnimation.TransformFlag.ScaleX) != SGTransformAnimation.TransformFlag.None)
		{
			vScale.x = this.scaleX.Evaluate(fInterpolationValue) * this.scaleXMultiplier;
		}
		if ((this.curveMask & SGTransformAnimation.TransformFlag.ScaleY) != SGTransformAnimation.TransformFlag.None)
		{
			vScale.y = this.scaleY.Evaluate(fInterpolationValue) * this.scaleYMultiplier;
		}
		if ((this.curveMask & SGTransformAnimation.TransformFlag.ScaleZ) != SGTransformAnimation.TransformFlag.None)
		{
			vScale.z = this.scaleZ.Evaluate(fInterpolationValue) * this.scaleZMultiplier;
		}
	}

	// Token: 0x0400069B RID: 1691
	public SGTransformAnimation.TransformFlag curveMask;

	// Token: 0x0400069C RID: 1692
	[CopyableAnimCurve]
	public AnimationCurve translateX = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f)
	});

	// Token: 0x0400069D RID: 1693
	public float translateXMultiplier = 1f;

	// Token: 0x0400069E RID: 1694
	[CopyableAnimCurve]
	public AnimationCurve translateY = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f)
	});

	// Token: 0x0400069F RID: 1695
	public float translateYMultiplier = 1f;

	// Token: 0x040006A0 RID: 1696
	[CopyableAnimCurve]
	public AnimationCurve translateZ = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f)
	});

	// Token: 0x040006A1 RID: 1697
	public float translateZMultiplier = 1f;

	// Token: 0x040006A2 RID: 1698
	[CopyableAnimCurve]
	public AnimationCurve rotateX = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f)
	});

	// Token: 0x040006A3 RID: 1699
	public float rotateXMultiplier = 1f;

	// Token: 0x040006A4 RID: 1700
	[CopyableAnimCurve]
	public AnimationCurve rotateY = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f)
	});

	// Token: 0x040006A5 RID: 1701
	public float rotateYMultiplier = 1f;

	// Token: 0x040006A6 RID: 1702
	[CopyableAnimCurve]
	public AnimationCurve rotateZ = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f)
	});

	// Token: 0x040006A7 RID: 1703
	public float rotateZMultiplier = 1f;

	// Token: 0x040006A8 RID: 1704
	[CopyableAnimCurve]
	public AnimationCurve scaleX = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f)
	});

	// Token: 0x040006A9 RID: 1705
	public float scaleXMultiplier = 1f;

	// Token: 0x040006AA RID: 1706
	[CopyableAnimCurve]
	public AnimationCurve scaleY = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f)
	});

	// Token: 0x040006AB RID: 1707
	public float scaleYMultiplier = 1f;

	// Token: 0x040006AC RID: 1708
	[CopyableAnimCurve]
	public AnimationCurve scaleZ = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f)
	});

	// Token: 0x040006AD RID: 1709
	public float scaleZMultiplier = 1f;

	// Token: 0x02000269 RID: 617
	public enum TransformFlag
	{
		// Token: 0x040021D6 RID: 8662
		None,
		// Token: 0x040021D7 RID: 8663
		TranslateX,
		// Token: 0x040021D8 RID: 8664
		TranslateY,
		// Token: 0x040021D9 RID: 8665
		TranslateZ = 4,
		// Token: 0x040021DA RID: 8666
		RotationX = 8,
		// Token: 0x040021DB RID: 8667
		RotationY = 16,
		// Token: 0x040021DC RID: 8668
		RotationZ = 32,
		// Token: 0x040021DD RID: 8669
		ScaleX = 64,
		// Token: 0x040021DE RID: 8670
		ScaleY = 128,
		// Token: 0x040021DF RID: 8671
		ScaleZ = 256
	}

	// Token: 0x0200026A RID: 618
	public enum TransformFlagMasks
	{
		// Token: 0x040021E1 RID: 8673
		TranslateAll = 7,
		// Token: 0x040021E2 RID: 8674
		RotationAll = 56,
		// Token: 0x040021E3 RID: 8675
		ScaleAll = 448
	}
}
