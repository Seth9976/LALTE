using System;
using UnityEngine;

// Token: 0x02000078 RID: 120
[Serializable]
public class SGScaledAnimationCurve
{
	// Token: 0x06000520 RID: 1312 RVA: 0x0002062D File Offset: 0x0001E82D
	public SGScaledAnimationCurve()
	{
		this.animationCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);
	}

	// Token: 0x06000521 RID: 1313 RVA: 0x00020654 File Offset: 0x0001E854
	public SGScaledAnimationCurve(float fScale)
	{
		this.scale = fScale;
		this.animationCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);
	}

	// Token: 0x06000522 RID: 1314 RVA: 0x00020684 File Offset: 0x0001E884
	public SGScaledAnimationCurve(AnimationCurve hAnimationCurve, float fScale = 1f)
	{
		this.scale = fScale;
		this.animationCurve = new AnimationCurve(hAnimationCurve.keys);
		this.animationCurve.preWrapMode = hAnimationCurve.preWrapMode;
		this.animationCurve.postWrapMode = hAnimationCurve.postWrapMode;
	}

	// Token: 0x06000523 RID: 1315 RVA: 0x000206D1 File Offset: 0x0001E8D1
	public void SetCurve(AnimationCurve hCurve)
	{
		this.animationCurve = hCurve;
	}

	// Token: 0x06000524 RID: 1316 RVA: 0x000206DA File Offset: 0x0001E8DA
	public float Evaluate(float time)
	{
		if (this.animationCurve != null)
		{
			return this.animationCurve.Evaluate(time) * this.scale;
		}
		return 0f;
	}

	// Token: 0x06000525 RID: 1317 RVA: 0x00020700 File Offset: 0x0001E900
	public float EvaluateNormalized(float fAnimationLength, float fTime)
	{
		if (this.animationCurve == null)
		{
			return 0f;
		}
		if (fAnimationLength <= 0f)
		{
			return this.animationCurve.Evaluate(1f) * this.scale;
		}
		return this.animationCurve.Evaluate(fTime / fAnimationLength) * this.scale;
	}

	// Token: 0x04000697 RID: 1687
	[SerializeField]
	[CopyableAnimCurve]
	private AnimationCurve animationCurve;

	// Token: 0x04000698 RID: 1688
	[SerializeField]
	private float scale;
}
