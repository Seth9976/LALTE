using System;
using UnityEngine;

// Token: 0x0200000F RID: 15
[RequireComponent(typeof(SkinnedMeshRenderer))]
public class EyeLidHandler : MonoBehaviour
{
	// Token: 0x0600006B RID: 107 RVA: 0x00003768 File Offset: 0x00001968
	private void Awake()
	{
		this.m_hSkinnedMeshRenderer = base.GetComponent<SkinnedMeshRenderer>();
		if (this.blendShapeLayerName.Length > 0)
		{
			this.m_nBlendShapeLayerIndex = this.m_hSkinnedMeshRenderer.sharedMesh.GetBlendShapeIndex(this.blendShapeLayerName);
		}
		if (this.m_nBlendShapeLayerIndex != -1)
		{
			this.m_fEyeLidBlinkDelay = global::UnityEngine.Random.Range(2f, 5f);
			return;
		}
		base.enabled = false;
	}

	// Token: 0x0600006C RID: 108 RVA: 0x000037D4 File Offset: 0x000019D4
	private void LateUpdate()
	{
		this.m_fEyeLidBlinkDelay -= Time.deltaTime;
		if (this.m_fEyeLidBlinkDelay < 0f)
		{
			this.m_hSkinnedMeshRenderer.SetBlendShapeWeight(this.m_nBlendShapeLayerIndex, this.blendShapeWeightCurve.Evaluate(-this.m_fEyeLidBlinkDelay / this.blendShapeWeightCurveDuration) * 100f);
			if (this.m_fEyeLidBlinkDelay < -this.blendShapeWeightCurveDuration)
			{
				this.m_fEyeLidBlinkDelay = global::UnityEngine.Random.Range(2f, 7f);
				this.m_hSkinnedMeshRenderer.SetBlendShapeWeight(this.m_nBlendShapeLayerIndex, 0f);
			}
		}
	}

	// Token: 0x0400005C RID: 92
	public string blendShapeLayerName = string.Empty;

	// Token: 0x0400005D RID: 93
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve blendShapeWeightCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(0.5f, 1f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x0400005E RID: 94
	public float blendShapeWeightCurveDuration = 0.2f;

	// Token: 0x0400005F RID: 95
	private float m_fEyeLidBlinkDelay = float.MaxValue;

	// Token: 0x04000060 RID: 96
	private int m_nBlendShapeLayerIndex = -1;

	// Token: 0x04000061 RID: 97
	private SkinnedMeshRenderer m_hSkinnedMeshRenderer;
}
