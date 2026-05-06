using System;
using UnityEngine;

// Token: 0x0200014B RID: 331
[Serializable]
public class React
{
	// Token: 0x0600102B RID: 4139 RVA: 0x00083D78 File Offset: 0x00081F78
	public void Init(Transform hTransform, React hTemplate = null)
	{
		this.m_hTransform = hTransform;
		if (hTemplate != null)
		{
			this.duration = hTemplate.duration;
			this.delay = hTemplate.delay;
			this.frameRate = hTemplate.frameRate;
			this.curveMask = hTemplate.curveMask;
			this.translateX = hTemplate.translateX;
			this.translateY = hTemplate.translateY;
			this.translateZ = hTemplate.translateZ;
			this.translateXMultiplier = hTemplate.translateXMultiplier;
			this.translateYMultiplier = hTemplate.translateYMultiplier;
			this.translateZMultiplier = hTemplate.translateZMultiplier;
			this.rotationX = hTemplate.rotationX;
			this.rotationY = hTemplate.rotationY;
			this.rotationZ = hTemplate.rotationZ;
			this.rotationXMultiplier = hTemplate.rotationXMultiplier;
			this.rotationYMultiplier = hTemplate.rotationYMultiplier;
			this.rotationZMultiplier = hTemplate.rotationZMultiplier;
			this.scaleX = hTemplate.scaleX;
			this.scaleY = hTemplate.scaleY;
			this.scaleZ = hTemplate.scaleZ;
			this.scaleXMultiplier = hTemplate.scaleXMultiplier;
			this.scaleYMultiplier = hTemplate.scaleYMultiplier;
			this.scaleZMultiplier = hTemplate.scaleZMultiplier;
			this.ambience = hTemplate.ambience;
			this.alphaScaler = hTemplate.alphaScaler;
			this.colorTarget = hTemplate.colorTarget;
			this.ambienceMultiplier = hTemplate.ambienceMultiplier;
			this.alphaScalerMultiplier = hTemplate.alphaScalerMultiplier;
			this.colorTargetMultiplier = hTemplate.colorTargetMultiplier;
		}
		this.m_vBaseScale = this.m_hTransform.localScale;
		this.m_vBasePosition = this.m_hTransform.localPosition;
		this.m_qBaseRotation = this.m_hTransform.localRotation;
		this.m_bHasAdditiveMaterialValues = (this.curveMask & React.TransformFlag.Ambience) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.AlphaScaler) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.ColorTarget) > React.TransformFlag.None;
		this.OnReset();
	}

	// Token: 0x0600102C RID: 4140 RVA: 0x00083F50 File Offset: 0x00082150
	public void OnReset()
	{
		this.m_fIncrementalTime = -this.delay;
		if (this.m_bTransformDirtyFlag)
		{
			this.m_hTransform.localScale = this.m_vBaseScale;
			this.m_hTransform.localPosition = this.m_vBasePosition;
			this.m_hTransform.localRotation = this.m_qBaseRotation;
			this.m_bTransformDirtyFlag = false;
		}
	}

	// Token: 0x0600102D RID: 4141 RVA: 0x00083FAC File Offset: 0x000821AC
	public void OnReturnToPool()
	{
		this.m_hTransform = null;
	}

	// Token: 0x0600102E RID: 4142 RVA: 0x00083FB5 File Offset: 0x000821B5
	public bool IsFinished()
	{
		return this.m_fIncrementalTime >= this.duration;
	}

	// Token: 0x0600102F RID: 4143 RVA: 0x00083FC8 File Offset: 0x000821C8
	public void SnapToExternalTransform(Transform hTransform)
	{
		float num;
		if (this.GetCurveTime(this.duration, out num))
		{
			if ((this.curveMask & React.TransformFlag.TranslateX) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.TranslateY) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.TranslateZ) != React.TransformFlag.None)
			{
				Vector3 zero = Vector3.zero;
				zero.x = (((this.curveMask & React.TransformFlag.TranslateX) != React.TransformFlag.None) ? (this.translateX.Evaluate(num) * this.translateXMultiplier) : 0f);
				zero.y = (((this.curveMask & React.TransformFlag.TranslateY) != React.TransformFlag.None) ? (this.translateY.Evaluate(num) * this.translateYMultiplier) : 0f);
				zero.z = (((this.curveMask & React.TransformFlag.TranslateZ) != React.TransformFlag.None) ? (this.translateZ.Evaluate(num) * this.translateZMultiplier) : 0f);
				hTransform.localPosition += zero;
			}
			if ((this.curveMask & React.TransformFlag.RotationX) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.RotationY) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.RotationZ) != React.TransformFlag.None)
			{
				Vector3 zero2 = Vector3.zero;
				zero2.x = (((this.curveMask & React.TransformFlag.RotationX) != React.TransformFlag.None) ? (this.rotationX.Evaluate(num) * this.rotationXMultiplier) : 0f);
				zero2.y = (((this.curveMask & React.TransformFlag.RotationY) != React.TransformFlag.None) ? (this.rotationY.Evaluate(num) * this.rotationYMultiplier) : 0f);
				zero2.z = (((this.curveMask & React.TransformFlag.RotationZ) != React.TransformFlag.None) ? (this.rotationZ.Evaluate(num) * this.rotationZMultiplier) : 0f);
				hTransform.localRotation *= Quaternion.Euler(zero2);
			}
			if ((this.curveMask & React.TransformFlag.ScaleX) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.ScaleY) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.ScaleZ) != React.TransformFlag.None)
			{
				Vector3 zero3 = Vector3.zero;
				zero3.x = (((this.curveMask & React.TransformFlag.ScaleX) != React.TransformFlag.None) ? (this.scaleX.Evaluate(num) * this.scaleXMultiplier) : 0f);
				zero3.y = (((this.curveMask & React.TransformFlag.ScaleY) != React.TransformFlag.None) ? (this.scaleY.Evaluate(num) * this.scaleYMultiplier) : 0f);
				zero3.z = (((this.curveMask & React.TransformFlag.ScaleZ) != React.TransformFlag.None) ? (this.scaleZ.Evaluate(num) * this.scaleZMultiplier) : 0f);
				hTransform.localScale += zero3;
			}
		}
	}

	// Token: 0x06001030 RID: 4144 RVA: 0x00084234 File Offset: 0x00082434
	private bool GetCurveTime(float fTime, out float fCurveTime)
	{
		if (this.duration <= 0f)
		{
			fCurveTime = 0f;
			return false;
		}
		if (this.frameRate > 0)
		{
			fTime = (float)((int)(fTime / (1f / (float)this.frameRate))) * (1f / (float)this.frameRate);
		}
		fCurveTime = Mathf.Clamp(fTime, 0f, this.duration) / this.duration;
		return true;
	}

	// Token: 0x06001031 RID: 4145 RVA: 0x0008429C File Offset: 0x0008249C
	public void ApplyIncrement(float fDeltaTime, bool bLoop = false)
	{
		this.m_fIncrementalTime += fDeltaTime;
		if (bLoop && this.m_fIncrementalTime >= this.duration)
		{
			this.m_fIncrementalTime -= this.duration;
		}
	}

	// Token: 0x06001032 RID: 4146 RVA: 0x000842D0 File Offset: 0x000824D0
	public void ApplyToTransform()
	{
		if (!this.m_hTransform.gameObject.activeInHierarchy)
		{
			return;
		}
		float num;
		if (this.GetCurveTime(this.m_fIncrementalTime, out num))
		{
			if ((this.curveMask & React.TransformFlag.TranslateX) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.TranslateY) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.TranslateZ) != React.TransformFlag.None)
			{
				this.m_bTransformDirtyFlag = true;
				this.m_vAdditivePosition.x = (((this.curveMask & React.TransformFlag.TranslateX) != React.TransformFlag.None) ? (this.translateX.Evaluate(num) * this.translateXMultiplier) : 0f);
				this.m_vAdditivePosition.y = (((this.curveMask & React.TransformFlag.TranslateY) != React.TransformFlag.None) ? (this.translateY.Evaluate(num) * this.translateYMultiplier) : 0f);
				this.m_vAdditivePosition.z = (((this.curveMask & React.TransformFlag.TranslateZ) != React.TransformFlag.None) ? (this.translateZ.Evaluate(num) * this.translateZMultiplier) : 0f);
				this.m_hTransform.localPosition = this.m_hTransform.localPosition + this.m_vAdditivePosition;
			}
			if ((this.curveMask & React.TransformFlag.RotationX) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.RotationY) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.RotationZ) != React.TransformFlag.None)
			{
				this.m_bTransformDirtyFlag = true;
				this.m_vAdditiveRotation.x = (((this.curveMask & React.TransformFlag.RotationX) != React.TransformFlag.None) ? (this.rotationX.Evaluate(num) * this.rotationXMultiplier) : 0f);
				this.m_vAdditiveRotation.y = (((this.curveMask & React.TransformFlag.RotationY) != React.TransformFlag.None) ? (this.rotationY.Evaluate(num) * this.rotationYMultiplier) : 0f);
				this.m_vAdditiveRotation.z = (((this.curveMask & React.TransformFlag.RotationZ) != React.TransformFlag.None) ? (this.rotationZ.Evaluate(num) * this.rotationZMultiplier) : 0f);
				this.m_hTransform.localRotation = this.m_hTransform.localRotation * Quaternion.Euler(this.m_vAdditiveRotation);
			}
			if ((this.curveMask & React.TransformFlag.ScaleX) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.ScaleY) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.ScaleZ) != React.TransformFlag.None)
			{
				this.m_bTransformDirtyFlag = true;
				this.m_vAdditiveScale.x = (((this.curveMask & React.TransformFlag.ScaleX) != React.TransformFlag.None) ? (this.scaleX.Evaluate(num) * this.scaleXMultiplier) : 0f);
				this.m_vAdditiveScale.y = (((this.curveMask & React.TransformFlag.ScaleY) != React.TransformFlag.None) ? (this.scaleY.Evaluate(num) * this.scaleYMultiplier) : 0f);
				this.m_vAdditiveScale.z = (((this.curveMask & React.TransformFlag.ScaleZ) != React.TransformFlag.None) ? (this.scaleZ.Evaluate(num) * this.scaleZMultiplier) : 0f);
				this.m_hTransform.localScale = this.m_hTransform.localScale + this.m_vAdditiveScale;
			}
		}
	}

	// Token: 0x06001033 RID: 4147 RVA: 0x000845A0 File Offset: 0x000827A0
	public void ApplyAdditive(ref Vector3 vAdditivePosition, ref Vector3 vAdditiveRotation, ref Vector3 vAdditiveScale)
	{
		float num;
		if (this.GetCurveTime(this.m_fIncrementalTime, out num))
		{
			if ((this.curveMask & React.TransformFlag.TranslateX) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.TranslateY) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.TranslateZ) != React.TransformFlag.None)
			{
				vAdditivePosition.x += (((this.curveMask & React.TransformFlag.TranslateX) != React.TransformFlag.None) ? (this.translateX.Evaluate(num) * this.translateXMultiplier) : 0f);
				vAdditivePosition.y += (((this.curveMask & React.TransformFlag.TranslateY) != React.TransformFlag.None) ? (this.translateY.Evaluate(num) * this.translateYMultiplier) : 0f);
				vAdditivePosition.z += (((this.curveMask & React.TransformFlag.TranslateZ) != React.TransformFlag.None) ? (this.translateZ.Evaluate(num) * this.translateZMultiplier) : 0f);
			}
			if ((this.curveMask & React.TransformFlag.RotationX) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.RotationY) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.RotationZ) != React.TransformFlag.None)
			{
				vAdditiveRotation.x += (((this.curveMask & React.TransformFlag.RotationX) != React.TransformFlag.None) ? (this.rotationX.Evaluate(num) * this.rotationXMultiplier) : 0f);
				vAdditiveRotation.y += (((this.curveMask & React.TransformFlag.RotationY) != React.TransformFlag.None) ? (this.rotationY.Evaluate(num) * this.rotationYMultiplier) : 0f);
				vAdditiveRotation.z += (((this.curveMask & React.TransformFlag.RotationZ) != React.TransformFlag.None) ? (this.rotationZ.Evaluate(num) * this.rotationZMultiplier) : 0f);
			}
			if ((this.curveMask & React.TransformFlag.ScaleX) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.ScaleY) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.ScaleZ) != React.TransformFlag.None)
			{
				vAdditiveScale.x += (((this.curveMask & React.TransformFlag.ScaleX) != React.TransformFlag.None) ? (this.scaleX.Evaluate(num) * this.scaleXMultiplier) : 0f);
				vAdditiveScale.y += (((this.curveMask & React.TransformFlag.ScaleY) != React.TransformFlag.None) ? (this.scaleY.Evaluate(num) * this.scaleYMultiplier) : 0f);
				vAdditiveScale.z += (((this.curveMask & React.TransformFlag.ScaleZ) != React.TransformFlag.None) ? (this.scaleZ.Evaluate(num) * this.scaleZMultiplier) : 0f);
			}
		}
	}

	// Token: 0x06001034 RID: 4148 RVA: 0x000847D8 File Offset: 0x000829D8
	public void ApplyAdditive(ref Vector3 vAdditivePosition, ref Quaternion qAdditiveRotation, ref Vector3 vAdditiveScale)
	{
		float num;
		if (this.GetCurveTime(this.m_fIncrementalTime, out num))
		{
			if ((this.curveMask & React.TransformFlag.TranslateX) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.TranslateY) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.TranslateZ) != React.TransformFlag.None)
			{
				vAdditivePosition.x += (((this.curveMask & React.TransformFlag.TranslateX) != React.TransformFlag.None) ? (this.translateX.Evaluate(num) * this.translateXMultiplier) : 0f);
				vAdditivePosition.y += (((this.curveMask & React.TransformFlag.TranslateY) != React.TransformFlag.None) ? (this.translateY.Evaluate(num) * this.translateYMultiplier) : 0f);
				vAdditivePosition.z += (((this.curveMask & React.TransformFlag.TranslateZ) != React.TransformFlag.None) ? (this.translateZ.Evaluate(num) * this.translateZMultiplier) : 0f);
			}
			if ((this.curveMask & React.TransformFlag.RotationX) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.RotationY) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.RotationZ) != React.TransformFlag.None)
			{
				float num2 = (((this.curveMask & React.TransformFlag.RotationX) != React.TransformFlag.None) ? (this.rotationX.Evaluate(num) * this.rotationXMultiplier) : 0f);
				float num3 = (((this.curveMask & React.TransformFlag.RotationY) != React.TransformFlag.None) ? (this.rotationY.Evaluate(num) * this.rotationYMultiplier) : 0f);
				float num4 = (((this.curveMask & React.TransformFlag.RotationZ) != React.TransformFlag.None) ? (this.rotationZ.Evaluate(num) * this.rotationZMultiplier) : 0f);
				qAdditiveRotation *= Quaternion.Euler(num2, num3, num4);
			}
			if ((this.curveMask & React.TransformFlag.ScaleX) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.ScaleY) != React.TransformFlag.None || (this.curveMask & React.TransformFlag.ScaleZ) != React.TransformFlag.None)
			{
				vAdditiveScale.x += (((this.curveMask & React.TransformFlag.ScaleX) != React.TransformFlag.None) ? (this.scaleX.Evaluate(num) * this.scaleXMultiplier) : 0f);
				vAdditiveScale.y += (((this.curveMask & React.TransformFlag.ScaleY) != React.TransformFlag.None) ? (this.scaleY.Evaluate(num) * this.scaleYMultiplier) : 0f);
				vAdditiveScale.z += (((this.curveMask & React.TransformFlag.ScaleZ) != React.TransformFlag.None) ? (this.scaleZ.Evaluate(num) * this.scaleZMultiplier) : 0f);
			}
		}
	}

	// Token: 0x06001035 RID: 4149 RVA: 0x00084A10 File Offset: 0x00082C10
	public bool GetAdditiveMaterialValues(ref ReactMaterialModifier.ReactModifierData reactModifierData)
	{
		if (!this.m_bHasAdditiveMaterialValues || this.duration <= 0f || !this.m_hTransform.gameObject.activeInHierarchy)
		{
			return false;
		}
		if (this.frameRate > 0)
		{
			this.m_fIncrementalTime = (float)((int)(this.m_fIncrementalTime / (1f / (float)this.frameRate))) * (1f / (float)this.frameRate);
		}
		float num = Mathf.Clamp(this.m_fIncrementalTime, 0f, this.duration) / this.duration;
		if ((this.curveMask & React.TransformFlag.Ambience) != React.TransformFlag.None)
		{
			reactModifierData.nApplyMask |= ReactMaterialModifier.Feature.Ambience;
			reactModifierData.fAdditiveAmbience += this.ambience.Evaluate(num) * this.ambienceMultiplier;
		}
		if ((this.curveMask & React.TransformFlag.AlphaScaler) != React.TransformFlag.None)
		{
			reactModifierData.nApplyMask |= ReactMaterialModifier.Feature.AlphaScaler;
			reactModifierData.fAdditiveAlphaScaler += this.alphaScaler.Evaluate(num) * this.alphaScalerMultiplier;
		}
		if ((this.curveMask & React.TransformFlag.ColorTarget) != React.TransformFlag.None)
		{
			reactModifierData.nApplyMask |= ReactMaterialModifier.Feature.ColorTarget;
			reactModifierData.fAdditiveColorTarget += this.colorTarget.Evaluate(num) * this.colorTargetMultiplier;
		}
		return true;
	}

	// Token: 0x06001036 RID: 4150 RVA: 0x00084B3C File Offset: 0x00082D3C
	public bool GetAdditiveMaterialValues(ref float fAdditiveAmbience, ref float fAdditiveAlphaScaler, ref float fAdditiveColorTarget)
	{
		if (!this.m_bHasAdditiveMaterialValues || this.duration <= 0f || !this.m_hTransform.gameObject.activeInHierarchy)
		{
			return false;
		}
		if (this.frameRate > 0)
		{
			this.m_fIncrementalTime = (float)((int)(this.m_fIncrementalTime / (1f / (float)this.frameRate))) * (1f / (float)this.frameRate);
		}
		float num = Mathf.Clamp(this.m_fIncrementalTime, 0f, this.duration) / this.duration;
		if ((this.curveMask & React.TransformFlag.Ambience) != React.TransformFlag.None)
		{
			fAdditiveAmbience += this.ambience.Evaluate(num) * this.ambienceMultiplier;
		}
		if ((this.curveMask & React.TransformFlag.AlphaScaler) != React.TransformFlag.None)
		{
			fAdditiveAlphaScaler += this.alphaScaler.Evaluate(num) * this.alphaScalerMultiplier;
		}
		if ((this.curveMask & React.TransformFlag.ColorTarget) != React.TransformFlag.None)
		{
			fAdditiveColorTarget += this.colorTarget.Evaluate(num) * this.colorTargetMultiplier;
		}
		return true;
	}

	// Token: 0x04001266 RID: 4710
	[CustomLabel("Length")]
	public float duration = 1f;

	// Token: 0x04001267 RID: 4711
	public float delay;

	// Token: 0x04001268 RID: 4712
	[SGClampInt(0, 60, false)]
	public int frameRate;

	// Token: 0x04001269 RID: 4713
	public React.TransformFlag curveMask;

	// Token: 0x0400126A RID: 4714
	[CopyableAnimCurve]
	public AnimationCurve translateX = new AnimationCurve();

	// Token: 0x0400126B RID: 4715
	public float translateXMultiplier = 1f;

	// Token: 0x0400126C RID: 4716
	[CopyableAnimCurve]
	public AnimationCurve translateY = new AnimationCurve();

	// Token: 0x0400126D RID: 4717
	public float translateYMultiplier = 1f;

	// Token: 0x0400126E RID: 4718
	[CopyableAnimCurve]
	public AnimationCurve translateZ = new AnimationCurve();

	// Token: 0x0400126F RID: 4719
	public float translateZMultiplier = 1f;

	// Token: 0x04001270 RID: 4720
	[CopyableAnimCurve]
	public AnimationCurve rotationX = new AnimationCurve();

	// Token: 0x04001271 RID: 4721
	public float rotationXMultiplier = 1f;

	// Token: 0x04001272 RID: 4722
	[CopyableAnimCurve]
	public AnimationCurve rotationY = new AnimationCurve();

	// Token: 0x04001273 RID: 4723
	public float rotationYMultiplier = 1f;

	// Token: 0x04001274 RID: 4724
	[CopyableAnimCurve]
	public AnimationCurve rotationZ = new AnimationCurve();

	// Token: 0x04001275 RID: 4725
	public float rotationZMultiplier = 1f;

	// Token: 0x04001276 RID: 4726
	[CopyableAnimCurve]
	public AnimationCurve scaleX = new AnimationCurve();

	// Token: 0x04001277 RID: 4727
	public float scaleXMultiplier = 1f;

	// Token: 0x04001278 RID: 4728
	[CopyableAnimCurve]
	public AnimationCurve scaleY = new AnimationCurve();

	// Token: 0x04001279 RID: 4729
	public float scaleYMultiplier = 1f;

	// Token: 0x0400127A RID: 4730
	[CopyableAnimCurve]
	public AnimationCurve scaleZ = new AnimationCurve();

	// Token: 0x0400127B RID: 4731
	public float scaleZMultiplier = 1f;

	// Token: 0x0400127C RID: 4732
	[CopyableAnimCurve]
	public AnimationCurve ambience = new AnimationCurve();

	// Token: 0x0400127D RID: 4733
	public float ambienceMultiplier = 1f;

	// Token: 0x0400127E RID: 4734
	[CopyableAnimCurve]
	public AnimationCurve alphaScaler = new AnimationCurve();

	// Token: 0x0400127F RID: 4735
	public float alphaScalerMultiplier = 1f;

	// Token: 0x04001280 RID: 4736
	[CopyableAnimCurve]
	public AnimationCurve colorTarget = new AnimationCurve();

	// Token: 0x04001281 RID: 4737
	public float colorTargetMultiplier = 1f;

	// Token: 0x04001282 RID: 4738
	private Transform m_hTransform;

	// Token: 0x04001283 RID: 4739
	private bool m_bTransformDirtyFlag;

	// Token: 0x04001284 RID: 4740
	private float m_fIncrementalTime;

	// Token: 0x04001285 RID: 4741
	private Vector3 m_vBaseScale = Vector3.one;

	// Token: 0x04001286 RID: 4742
	private Vector3 m_vAdditiveScale = Vector3.zero;

	// Token: 0x04001287 RID: 4743
	private Vector3 m_vBasePosition = Vector3.zero;

	// Token: 0x04001288 RID: 4744
	private Vector3 m_vAdditivePosition = Vector3.zero;

	// Token: 0x04001289 RID: 4745
	private Quaternion m_qBaseRotation = Quaternion.identity;

	// Token: 0x0400128A RID: 4746
	private Vector3 m_vAdditiveRotation = Vector3.zero;

	// Token: 0x0400128B RID: 4747
	private bool m_bHasAdditiveMaterialValues;

	// Token: 0x020003CE RID: 974
	public enum TransformFlag
	{
		// Token: 0x0400285B RID: 10331
		None,
		// Token: 0x0400285C RID: 10332
		TranslateX,
		// Token: 0x0400285D RID: 10333
		TranslateY,
		// Token: 0x0400285E RID: 10334
		TranslateZ = 4,
		// Token: 0x0400285F RID: 10335
		RotationX = 8,
		// Token: 0x04002860 RID: 10336
		RotationY = 16,
		// Token: 0x04002861 RID: 10337
		RotationZ = 32,
		// Token: 0x04002862 RID: 10338
		ScaleX = 64,
		// Token: 0x04002863 RID: 10339
		ScaleY = 128,
		// Token: 0x04002864 RID: 10340
		ScaleZ = 256,
		// Token: 0x04002865 RID: 10341
		Ambience = 512,
		// Token: 0x04002866 RID: 10342
		AlphaScaler = 1024,
		// Token: 0x04002867 RID: 10343
		ColorTarget = 2048
	}
}
