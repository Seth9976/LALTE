using System;
using UnityEngine;

// Token: 0x02000097 RID: 151
[Serializable]
public class SGGradientCurveLightAttenuation : SGGradientCurveTextureInterface
{
	// Token: 0x060006FF RID: 1791 RVA: 0x0002D64C File Offset: 0x0002B84C
	public SGGradientCurveLightAttenuation(int nResolution = 256, AnimationCurve hDefaultCurve = null)
		: base(nResolution)
	{
		if (hDefaultCurve != null)
		{
			this.gradient.keys = hDefaultCurve.keys;
		}
	}

	// Token: 0x06000700 RID: 1792 RVA: 0x0002D6B1 File Offset: 0x0002B8B1
	public override AnimationCurve GetAnimationCurve()
	{
		return this.gradient;
	}

	// Token: 0x06000701 RID: 1793 RVA: 0x0002D6B9 File Offset: 0x0002B8B9
	protected override SGGradientCurveTextureInterface.CurveUsage GetCurveUsage()
	{
		return SGGradientCurveTextureInterface.CurveUsage.LightAttenuation;
	}

	// Token: 0x04000800 RID: 2048
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve gradient = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});
}
