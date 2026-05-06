using System;
using UnityEngine;

// Token: 0x0200009A RID: 154
[Serializable]
public class SGGradientCurveTexture : SGGradientCurveTextureInterface
{
	// Token: 0x0600070F RID: 1807 RVA: 0x0002D8B0 File Offset: 0x0002BAB0
	public SGGradientCurveTexture(int nResolution = 256, AnimationCurve hDefaultCurve = null)
		: base(nResolution)
	{
		if (hDefaultCurve != null)
		{
			this.gradient.keys = hDefaultCurve.keys;
		}
	}

	// Token: 0x06000710 RID: 1808 RVA: 0x0002D915 File Offset: 0x0002BB15
	protected override SGGradientCurveTextureInterface.CurveUsage GetCurveUsage()
	{
		return SGGradientCurveTextureInterface.CurveUsage.Normal;
	}

	// Token: 0x06000711 RID: 1809 RVA: 0x0002D918 File Offset: 0x0002BB18
	public override AnimationCurve GetAnimationCurve()
	{
		return this.gradient;
	}

	// Token: 0x04000805 RID: 2053
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve gradient = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});
}
