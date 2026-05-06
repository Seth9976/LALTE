using System;
using UnityEngine;

// Token: 0x02000098 RID: 152
[Serializable]
public class SGGradientCurveMinusOneToOne : SGGradientCurveTextureInterface
{
	// Token: 0x06000702 RID: 1794 RVA: 0x0002D6BC File Offset: 0x0002B8BC
	public SGGradientCurveMinusOneToOne(int nResolution = 256)
		: base(nResolution)
	{
	}

	// Token: 0x06000703 RID: 1795 RVA: 0x0002D70D File Offset: 0x0002B90D
	public override AnimationCurve GetAnimationCurve()
	{
		return this.gradient;
	}

	// Token: 0x06000704 RID: 1796 RVA: 0x0002D715 File Offset: 0x0002B915
	protected override SGGradientCurveTextureInterface.CurveUsage GetCurveUsage()
	{
		return SGGradientCurveTextureInterface.CurveUsage.MinusOneToOne;
	}

	// Token: 0x04000801 RID: 2049
	[CopyableAnimCurve(SGAnimCurveUIType.NormalizedMinusOneToOne, 0f, 0f)]
	public AnimationCurve gradient = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});
}
