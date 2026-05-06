using System;
using UnityEngine;

// Token: 0x0200016F RID: 367
[CreateAssetMenu(fileName = "New Transition Settings", menuName = "Perspective Asset/Transition Settings", order = -500)]
public class TransitionSettings : ScriptableObject
{
	// Token: 0x060011D2 RID: 4562 RVA: 0x00092DAF File Offset: 0x00090FAF
	public bool HasPassedTransitionDelay(float fTimeInTransition)
	{
		return fTimeInTransition >= this.transitionDelayNormalized * this.transitionLength;
	}

	// Token: 0x060011D3 RID: 4563 RVA: 0x00092DC4 File Offset: 0x00090FC4
	public bool IsTransitionComplete(float fTimeInTransition)
	{
		return fTimeInTransition >= this.transitionLength;
	}

	// Token: 0x060011D4 RID: 4564 RVA: 0x00092DD4 File Offset: 0x00090FD4
	public void GetSnapshot(float fTimeInTransition, TransitionSettings.SnapshotFilter nFilter, ref TransitionSettings.Snapshot hTransitionSnapshot)
	{
		hTransitionSnapshot.Clear();
		float num = Mathf.Clamp01(fTimeInTransition / this.transitionLength);
		if ((nFilter & TransitionSettings.SnapshotFilter.BloomOverride) != TransitionSettings.SnapshotFilter.None)
		{
			hTransitionSnapshot.m_bloomOverride.m_cBloomColorOverride = this.bloomColorOverride;
			hTransitionSnapshot.m_bloomOverride.m_fBloomColorOverrideAmount = this.bloomColorOverrideAmount.Evaluate(num);
			hTransitionSnapshot.m_bloomOverride.m_bHasValues = true;
		}
		if ((nFilter & TransitionSettings.SnapshotFilter.TransitionPlane) != TransitionSettings.SnapshotFilter.None)
		{
			TransitionSettings.Snapshot snapshot = hTransitionSnapshot;
			snapshot.m_transitionPlane.m_bUseFreezeFrame = snapshot.m_transitionPlane.m_bUseFreezeFrame | this.useFreezeFrame;
			hTransitionSnapshot.m_transitionPlane.m_cColor = this.color.paramValue;
			hTransitionSnapshot.m_transitionPlane.m_fAlpha = this.alphaCurve.Evaluate(num);
			hTransitionSnapshot.m_transitionPlane.m_bHasValues = true;
		}
		if ((nFilter & TransitionSettings.SnapshotFilter.AdditivePost) != TransitionSettings.SnapshotFilter.None)
		{
			hTransitionSnapshot.m_additiveValues.m_fAdditiveDistortStrength = this.additiveDistortStrength.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_fAdditiveBloomIntensity = this.additiveBloomIntensity.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_fAdditiveVignetteIntensity = this.additiveVignetteIntensity.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_fAdditiveBlur = this.additiveBlur * this.additiveBlurScaler.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_fAdditiveGameViewPixelScaling = Mathf.Max(this.pixelScaler.Evaluate(num) * this.pixelScalerValue, 0f);
		}
		if ((nFilter & TransitionSettings.SnapshotFilter.AdditiveGameView) != TransitionSettings.SnapshotFilter.None)
		{
			hTransitionSnapshot.m_additiveValues.m_vAdditiveGameViewTranslation.x = this.translateX.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_vAdditiveGameViewTranslation.y = this.translateY.Evaluate(num);
			Vector3 vector;
			vector.x = this.rotationX.Evaluate(num);
			vector.y = this.rotationY.Evaluate(num);
			vector.z = this.rotationZ.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_qAdditiveGameViewRotation = Quaternion.Euler(vector);
			hTransitionSnapshot.m_additiveValues.m_vAdditiveGameViewScale.x = this.scaleX.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_vAdditiveGameViewScale.y = this.scaleY.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_vAdditiveGameViewScale.z = this.scaleZ.Evaluate(num);
		}
		if ((nFilter & TransitionSettings.SnapshotFilter.AdditiveCamera) != TransitionSettings.SnapshotFilter.None)
		{
			hTransitionSnapshot.m_additiveValues.m_vAdditiveFollowLorelei.x = this.additiveFollowLoreleiX.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_vAdditiveFollowLorelei.y = this.additiveFollowLoreleiY.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_vAdditiveFollowLorelei.z = this.additiveFollowLoreleiZ.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_vAdditiveLookAtLorelei.x = this.additiveLookAtLoreleiX.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_vAdditiveLookAtLorelei.y = this.additiveLookAtLoreleiY.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_vAdditiveLookAtLorelei.z = this.additiveLookAtLoreleiZ.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_vAdditiveCameraPosition.x = this.additiveCameraPositionX.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_vAdditiveCameraPosition.y = this.additiveCameraPositionY.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_vAdditiveCameraPosition.z = this.additiveCameraPositionZ.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_vAdditiveCameraRotation.x = this.additiveCameraRotationX.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_vAdditiveCameraRotation.y = this.additiveCameraRotationY.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_vAdditiveCameraRotation.z = this.additiveCameraRotationZ.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_fAdditiveFov = this.additiveFov.Evaluate(num);
			hTransitionSnapshot.m_additiveValues.m_fAdditiveOrthoSize = this.additiveOrthoSize.Evaluate(num);
		}
		if ((nFilter & TransitionSettings.SnapshotFilter.RenderSettingsOverride) != TransitionSettings.SnapshotFilter.None)
		{
			hTransitionSnapshot.m_renderSettingsOverride.m_nFrameRate = this.frameRate;
		}
	}

	// Token: 0x060011D5 RID: 4565 RVA: 0x000931B2 File Offset: 0x000913B2
	public bool ModifiesBloom()
	{
		return TransitionSettings.AnimationCurveHasNonZeroEvaluation(this.bloomColorOverrideAmount);
	}

	// Token: 0x060011D6 RID: 4566 RVA: 0x000931BF File Offset: 0x000913BF
	public bool ModifiesTransitionPlane()
	{
		return TransitionSettings.AnimationCurveHasNonZeroEvaluation(this.alphaCurve);
	}

	// Token: 0x060011D7 RID: 4567 RVA: 0x000931CC File Offset: 0x000913CC
	private static bool AnimationCurveHasNonZeroEvaluation(AnimationCurve hCurve)
	{
		int length = hCurve.length;
		if (length > 0)
		{
			if (length == 1)
			{
				return Mathf.Abs(hCurve[0].value) > 0f;
			}
			int i = 0;
			int num = length;
			while (i < num)
			{
				if (Mathf.Abs(hCurve[i].value) > 0f)
				{
					return true;
				}
				if (i < length - 1 && Mathf.Abs(hCurve.Evaluate(Mathf.Lerp(hCurve[i].time, hCurve[i + 1].time, 0.5f))) > 0f)
				{
					return true;
				}
				i++;
			}
		}
		return false;
	}

	// Token: 0x0400154D RID: 5453
	public static TransitionSettings.Snapshot l_hSharedTempSnapshot = new TransitionSettings.Snapshot();

	// Token: 0x0400154E RID: 5454
	public bool useFreezeFrame;

	// Token: 0x0400154F RID: 5455
	public bool isAdditiveTransition;

	// Token: 0x04001550 RID: 5456
	public float transitionLength = 0.2f;

	// Token: 0x04001551 RID: 5457
	[SGClampFloat(0f, 1f)]
	public float transitionDelayNormalized;

	// Token: 0x04001552 RID: 5458
	public SGShaderParamColor color = new SGShaderParamColor("_Color", Color.black);

	// Token: 0x04001553 RID: 5459
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve alphaCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x04001554 RID: 5460
	[CopyableAnimCurve]
	public AnimationCurve additiveDistortStrength = new AnimationCurve();

	// Token: 0x04001555 RID: 5461
	[CopyableAnimCurve]
	public AnimationCurve additiveBloomIntensity = new AnimationCurve();

	// Token: 0x04001556 RID: 5462
	[ColorUsage(false, true)]
	public Color bloomColorOverride = Color.black;

	// Token: 0x04001557 RID: 5463
	[CopyableAnimCurve]
	public AnimationCurve bloomColorOverrideAmount = new AnimationCurve();

	// Token: 0x04001558 RID: 5464
	[CopyableAnimCurve]
	public AnimationCurve additiveVignetteIntensity = new AnimationCurve();

	// Token: 0x04001559 RID: 5465
	public float additiveBlur;

	// Token: 0x0400155A RID: 5466
	[CopyableAnimCurve]
	public AnimationCurve additiveBlurScaler = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x0400155B RID: 5467
	[CopyableAnimCurve]
	public AnimationCurve pixelScaler = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(0f, 0f)
	});

	// Token: 0x0400155C RID: 5468
	public float pixelScalerValue;

	// Token: 0x0400155D RID: 5469
	public int frameRate;

	// Token: 0x0400155E RID: 5470
	[Header("Audio")]
	public SGScriptAudio startSound = new SGScriptAudio();

	// Token: 0x0400155F RID: 5471
	public SGScriptAudio delayedTriggerSound = new SGScriptAudio();

	// Token: 0x04001560 RID: 5472
	public SGScriptAudio endSound = new SGScriptAudio();

	// Token: 0x04001561 RID: 5473
	[Header("Game View Movement")]
	[CopyableAnimCurve]
	public AnimationCurve translateX = new AnimationCurve();

	// Token: 0x04001562 RID: 5474
	[CopyableAnimCurve]
	public AnimationCurve translateY = new AnimationCurve();

	// Token: 0x04001563 RID: 5475
	[Space(10f)]
	[CopyableAnimCurve]
	public AnimationCurve rotationX = new AnimationCurve();

	// Token: 0x04001564 RID: 5476
	[CopyableAnimCurve]
	public AnimationCurve rotationY = new AnimationCurve();

	// Token: 0x04001565 RID: 5477
	[CopyableAnimCurve]
	public AnimationCurve rotationZ = new AnimationCurve();

	// Token: 0x04001566 RID: 5478
	[Space(10f)]
	[CopyableAnimCurve]
	public AnimationCurve scaleX = new AnimationCurve();

	// Token: 0x04001567 RID: 5479
	[CopyableAnimCurve]
	public AnimationCurve scaleY = new AnimationCurve();

	// Token: 0x04001568 RID: 5480
	[CopyableAnimCurve]
	public AnimationCurve scaleZ = new AnimationCurve();

	// Token: 0x04001569 RID: 5481
	[Header("Camera Modification")]
	[CopyableAnimCurve]
	public AnimationCurve additiveLookAtLoreleiX = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	// Token: 0x0400156A RID: 5482
	[CopyableAnimCurve]
	public AnimationCurve additiveLookAtLoreleiY = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	// Token: 0x0400156B RID: 5483
	[CopyableAnimCurve]
	public AnimationCurve additiveLookAtLoreleiZ = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	// Token: 0x0400156C RID: 5484
	[CopyableAnimCurve]
	public AnimationCurve additiveFollowLoreleiX = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	// Token: 0x0400156D RID: 5485
	[CopyableAnimCurve]
	public AnimationCurve additiveFollowLoreleiY = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	// Token: 0x0400156E RID: 5486
	[CopyableAnimCurve]
	public AnimationCurve additiveFollowLoreleiZ = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	// Token: 0x0400156F RID: 5487
	[CopyableAnimCurve]
	public AnimationCurve additiveFov = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	// Token: 0x04001570 RID: 5488
	[CopyableAnimCurve]
	public AnimationCurve additiveOrthoSize = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	// Token: 0x04001571 RID: 5489
	public SGScaledAnimationCurve additiveCameraPositionX = new SGScaledAnimationCurve(0f);

	// Token: 0x04001572 RID: 5490
	public SGScaledAnimationCurve additiveCameraPositionY = new SGScaledAnimationCurve(0f);

	// Token: 0x04001573 RID: 5491
	public SGScaledAnimationCurve additiveCameraPositionZ = new SGScaledAnimationCurve(0f);

	// Token: 0x04001574 RID: 5492
	public SGScaledAnimationCurve additiveCameraRotationX = new SGScaledAnimationCurve(0f);

	// Token: 0x04001575 RID: 5493
	public SGScaledAnimationCurve additiveCameraRotationY = new SGScaledAnimationCurve(0f);

	// Token: 0x04001576 RID: 5494
	public SGScaledAnimationCurve additiveCameraRotationZ = new SGScaledAnimationCurve(0f);

	// Token: 0x0200040A RID: 1034
	public enum SnapshotFilter
	{
		// Token: 0x040029A0 RID: 10656
		None,
		// Token: 0x040029A1 RID: 10657
		TransitionPlane,
		// Token: 0x040029A2 RID: 10658
		BloomOverride,
		// Token: 0x040029A3 RID: 10659
		AdditivePost = 4,
		// Token: 0x040029A4 RID: 10660
		AdditiveGameView = 8,
		// Token: 0x040029A5 RID: 10661
		AdditiveCamera = 16,
		// Token: 0x040029A6 RID: 10662
		RenderSettingsOverride = 32,
		// Token: 0x040029A7 RID: 10663
		AdditiveAll = 28,
		// Token: 0x040029A8 RID: 10664
		All = -1
	}

	// Token: 0x0200040B RID: 1035
	public class Snapshot
	{
		// Token: 0x06001F05 RID: 7941 RVA: 0x000F1EE0 File Offset: 0x000F00E0
		public void AddAdditiveValues(TransitionSettings.Snapshot hOther)
		{
			this.m_additiveValues.m_fAdditiveDistortStrength = this.m_additiveValues.m_fAdditiveDistortStrength + hOther.m_additiveValues.m_fAdditiveDistortStrength;
			this.m_additiveValues.m_fAdditiveBloomIntensity = this.m_additiveValues.m_fAdditiveBloomIntensity + hOther.m_additiveValues.m_fAdditiveBloomIntensity;
			this.m_additiveValues.m_fAdditiveVignetteIntensity = this.m_additiveValues.m_fAdditiveVignetteIntensity + hOther.m_additiveValues.m_fAdditiveVignetteIntensity;
			this.m_additiveValues.m_fAdditiveBlur = this.m_additiveValues.m_fAdditiveBlur + hOther.m_additiveValues.m_fAdditiveBlur;
			this.m_additiveValues.m_vAdditiveGameViewTranslation = this.m_additiveValues.m_vAdditiveGameViewTranslation + hOther.m_additiveValues.m_vAdditiveGameViewTranslation;
			this.m_additiveValues.m_qAdditiveGameViewRotation = this.m_additiveValues.m_qAdditiveGameViewRotation * hOther.m_additiveValues.m_qAdditiveGameViewRotation;
			this.m_additiveValues.m_vAdditiveGameViewScale = this.m_additiveValues.m_vAdditiveGameViewScale + hOther.m_additiveValues.m_vAdditiveGameViewScale;
			this.m_additiveValues.m_fAdditiveGameViewPixelScaling = this.m_additiveValues.m_fAdditiveGameViewPixelScaling + hOther.m_additiveValues.m_fAdditiveGameViewPixelScaling;
			this.m_additiveValues.m_vAdditiveLookAtLorelei = this.m_additiveValues.m_vAdditiveLookAtLorelei + hOther.m_additiveValues.m_vAdditiveLookAtLorelei;
			this.m_additiveValues.m_vAdditiveFollowLorelei = this.m_additiveValues.m_vAdditiveFollowLorelei + hOther.m_additiveValues.m_vAdditiveFollowLorelei;
			this.m_additiveValues.m_vAdditiveCameraPosition = this.m_additiveValues.m_vAdditiveCameraPosition + hOther.m_additiveValues.m_vAdditiveCameraPosition;
			this.m_additiveValues.m_vAdditiveCameraRotation = this.m_additiveValues.m_vAdditiveCameraRotation + hOther.m_additiveValues.m_vAdditiveCameraRotation;
			this.m_additiveValues.m_fAdditiveFov = this.m_additiveValues.m_fAdditiveFov + hOther.m_additiveValues.m_fAdditiveFov;
			this.m_additiveValues.m_fAdditiveOrthoSize = this.m_additiveValues.m_fAdditiveOrthoSize + hOther.m_additiveValues.m_fAdditiveOrthoSize;
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x000F20AD File Offset: 0x000F02AD
		public Snapshot()
		{
			this.Clear();
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x000F20BB File Offset: 0x000F02BB
		public void Clear()
		{
			this.m_bloomOverride.Clear();
			this.m_transitionPlane.Clear();
			this.m_additiveValues.Clear();
			this.m_renderSettingsOverride.Clear();
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x000F20EC File Offset: 0x000F02EC
		public void ApplyGlobalShaderParams(GlobalShaderParams hGlobalShaderParams)
		{
			if (hGlobalShaderParams != null)
			{
				hGlobalShaderParams.SetAdditiveDistortStrength(this.m_additiveValues.m_fAdditiveDistortStrength);
				hGlobalShaderParams.SetAdditiveBloomIntensity(this.m_additiveValues.m_fAdditiveBloomIntensity);
				hGlobalShaderParams.SetAdditiveVignetteIntensity(this.m_additiveValues.m_fAdditiveVignetteIntensity);
				hGlobalShaderParams.SetBloomOverrideParams(this.m_bloomOverride.m_cBloomColorOverride, this.m_bloomOverride.m_fBloomColorOverrideAmount);
				hGlobalShaderParams.SetAdditivePixelScaling(this.m_additiveValues.m_fAdditiveGameViewPixelScaling);
				hGlobalShaderParams.SetFrameRateOverride(this.m_renderSettingsOverride.m_nFrameRate);
			}
		}

		// Token: 0x06001F09 RID: 7945 RVA: 0x000F2173 File Offset: 0x000F0373
		public void ApplyBlur(BlurPostEffect hBlurPostEffect)
		{
			if (hBlurPostEffect != null)
			{
				hBlurPostEffect.SetAdditiveGameViewBlur(this.m_additiveValues.m_fAdditiveBlur);
			}
		}

		// Token: 0x06001F0A RID: 7946 RVA: 0x000F2190 File Offset: 0x000F0390
		public void ApplyGameView(SGGameView hGameView)
		{
			Material transitionMaterial = hGameView.GetTransitionMaterial();
			this.ApplyTransitionPlaneParams(transitionMaterial, hGameView.GetOriginalTransitionMaterial());
			hGameView.SetAdditiveTransform(this.m_additiveValues.m_vAdditiveGameViewTranslation, this.m_additiveValues.m_qAdditiveGameViewRotation, this.m_additiveValues.m_vAdditiveGameViewScale, SGGameView.AdditiveTransformLayer.Transition);
			hGameView.SetTransitionUsesFreezeFrame(this.m_transitionPlane.m_bHasValues && this.m_transitionPlane.m_bUseFreezeFrame);
			hGameView.UpdateTransitionPlaneCommandBuffer();
		}

		// Token: 0x06001F0B RID: 7947 RVA: 0x000F2200 File Offset: 0x000F0400
		public void ApplyGameViewPostEffect(GameViewPostEffect hGameView)
		{
			this.ApplyTransitionPlaneParams(hGameView.GetTransitionMaterial(), hGameView.GetOriginalTransitionMaterial());
		}

		// Token: 0x06001F0C RID: 7948 RVA: 0x000F2214 File Offset: 0x000F0414
		private void ApplyTransitionPlaneParams(Material hMaterial, Material hOriginalMaterial)
		{
			Color cColor = this.m_transitionPlane.m_cColor;
			cColor.a = this.m_transitionPlane.m_fAlpha;
			hMaterial.SetColor(SGShaderParam.Color, cColor);
		}

		// Token: 0x06001F0D RID: 7949 RVA: 0x000F224C File Offset: 0x000F044C
		public void GetCameraModifiers(out Vector3 vAdditiveLookAtLorelei, out Vector3 vAdditiveFollowLorelei, out Vector3 vAdditiveCameraPosition, out Vector3 vAdditiveCameraRotation, out float fFOV, out float fAdditiveOrthoSize)
		{
			vAdditiveLookAtLorelei = this.m_additiveValues.m_vAdditiveLookAtLorelei;
			vAdditiveFollowLorelei = this.m_additiveValues.m_vAdditiveFollowLorelei;
			vAdditiveCameraPosition = this.m_additiveValues.m_vAdditiveCameraPosition;
			vAdditiveCameraRotation = this.m_additiveValues.m_vAdditiveCameraRotation;
			fFOV = this.m_additiveValues.m_fAdditiveFov;
			fAdditiveOrthoSize = this.m_additiveValues.m_fAdditiveOrthoSize;
		}

		// Token: 0x040029A9 RID: 10665
		public TransitionSettings.Snapshot.BloomOverride m_bloomOverride;

		// Token: 0x040029AA RID: 10666
		public TransitionSettings.Snapshot.TransitionPlane m_transitionPlane;

		// Token: 0x040029AB RID: 10667
		public TransitionSettings.Snapshot.AdditiveValues m_additiveValues;

		// Token: 0x040029AC RID: 10668
		public TransitionSettings.Snapshot.RenderSettingsOverride m_renderSettingsOverride;

		// Token: 0x02000525 RID: 1317
		public struct BloomOverride
		{
			// Token: 0x060021FF RID: 8703 RVA: 0x000FF26D File Offset: 0x000FD46D
			public void Clear()
			{
				this.m_cBloomColorOverride = Color.black;
				this.m_fBloomColorOverrideAmount = 0f;
				this.m_bHasValues = false;
			}

			// Token: 0x04002FBD RID: 12221
			public Color m_cBloomColorOverride;

			// Token: 0x04002FBE RID: 12222
			public float m_fBloomColorOverrideAmount;

			// Token: 0x04002FBF RID: 12223
			public bool m_bHasValues;
		}

		// Token: 0x02000526 RID: 1318
		public struct TransitionPlane
		{
			// Token: 0x06002200 RID: 8704 RVA: 0x000FF28C File Offset: 0x000FD48C
			public void Clear()
			{
				this.m_cColor = Color.black;
				this.m_fAlpha = 0f;
				this.m_bUseFreezeFrame = false;
				this.m_bHasValues = false;
			}

			// Token: 0x04002FC0 RID: 12224
			public Color m_cColor;

			// Token: 0x04002FC1 RID: 12225
			public float m_fAlpha;

			// Token: 0x04002FC2 RID: 12226
			public bool m_bHasValues;

			// Token: 0x04002FC3 RID: 12227
			public bool m_bUseFreezeFrame;
		}

		// Token: 0x02000527 RID: 1319
		public struct AdditiveValues
		{
			// Token: 0x06002201 RID: 8705 RVA: 0x000FF2B4 File Offset: 0x000FD4B4
			public void Clear()
			{
				this.m_fAdditiveDistortStrength = 0f;
				this.m_fAdditiveBloomIntensity = 0f;
				this.m_fAdditiveVignetteIntensity = 0f;
				this.m_fAdditiveBlur = 0f;
				this.m_vAdditiveGameViewTranslation = Vector3.zero;
				this.m_qAdditiveGameViewRotation = Quaternion.identity;
				this.m_vAdditiveGameViewScale = Vector3.zero;
				this.m_fAdditiveGameViewPixelScaling = 0f;
				this.m_vAdditiveLookAtLorelei = Vector3.zero;
				this.m_vAdditiveFollowLorelei = Vector3.zero;
				this.m_vAdditiveCameraPosition = Vector3.zero;
				this.m_vAdditiveCameraRotation = Vector3.zero;
				this.m_fAdditiveFov = 0f;
				this.m_fAdditiveOrthoSize = 0f;
			}

			// Token: 0x04002FC4 RID: 12228
			public float m_fAdditiveDistortStrength;

			// Token: 0x04002FC5 RID: 12229
			public float m_fAdditiveBloomIntensity;

			// Token: 0x04002FC6 RID: 12230
			public float m_fAdditiveVignetteIntensity;

			// Token: 0x04002FC7 RID: 12231
			public float m_fAdditiveBlur;

			// Token: 0x04002FC8 RID: 12232
			public Vector3 m_vAdditiveGameViewTranslation;

			// Token: 0x04002FC9 RID: 12233
			public Quaternion m_qAdditiveGameViewRotation;

			// Token: 0x04002FCA RID: 12234
			public Vector3 m_vAdditiveGameViewScale;

			// Token: 0x04002FCB RID: 12235
			public float m_fAdditiveGameViewPixelScaling;

			// Token: 0x04002FCC RID: 12236
			public Vector3 m_vAdditiveLookAtLorelei;

			// Token: 0x04002FCD RID: 12237
			public Vector3 m_vAdditiveFollowLorelei;

			// Token: 0x04002FCE RID: 12238
			public Vector3 m_vAdditiveCameraPosition;

			// Token: 0x04002FCF RID: 12239
			public Vector3 m_vAdditiveCameraRotation;

			// Token: 0x04002FD0 RID: 12240
			public float m_fAdditiveFov;

			// Token: 0x04002FD1 RID: 12241
			public float m_fAdditiveOrthoSize;
		}

		// Token: 0x02000528 RID: 1320
		public struct RenderSettingsOverride
		{
			// Token: 0x06002202 RID: 8706 RVA: 0x000FF35B File Offset: 0x000FD55B
			public void Clear()
			{
				this.m_nFrameRate = 0;
			}

			// Token: 0x04002FD2 RID: 12242
			public int m_nFrameRate;
		}
	}

	// Token: 0x0200040C RID: 1036
	public class RunningInstance
	{
		// Token: 0x06001F0E RID: 7950 RVA: 0x000F22BA File Offset: 0x000F04BA
		public TransitionSettings.SnapshotFilter GetSnapshotBlockingFilter()
		{
			return this.m_nBlockingFilter;
		}

		// Token: 0x06001F0F RID: 7951 RVA: 0x000F22C2 File Offset: 0x000F04C2
		public void SetSnapshotBlockingFilter(TransitionSettings.SnapshotFilter nBlockingFilter)
		{
			this.m_nBlockingFilter = nBlockingFilter;
		}

		// Token: 0x06001F10 RID: 7952 RVA: 0x000F22CB File Offset: 0x000F04CB
		public TransitionSettings GetTransitionSettings()
		{
			return this.m_hTransitionSettings;
		}

		// Token: 0x06001F11 RID: 7953 RVA: 0x000F22D4 File Offset: 0x000F04D4
		public void Clear(bool bStopSounds = false)
		{
			this.m_nState = TransitionSettings.RunningInstance.State.NotRunning;
			this.m_nRunFlags = TransitionSettings.RunningInstance.RunFlags.None;
			this.m_hTransitionSettings = null;
			this.m_fTransitionTime = -1f;
			this.m_bHasTriggeredDelayedTransition = false;
			this.m_bIsEmptyTransition = false;
			this.m_nBlockingFilter = TransitionSettings.SnapshotFilter.All;
			this.m_bFirstFrame = true;
			if (bStopSounds)
			{
				this.startSound.Stop(true, 0.5f, false);
				this.delayedTriggerSound.Stop(true, 0.5f, false);
			}
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x000F2344 File Offset: 0x000F0544
		public void BeginPending(TransitionSettings hTransitionSetting, TransitionSettings.RunningInstance.RunFlags nRunFlags = TransitionSettings.RunningInstance.RunFlags.None)
		{
			this.m_hPendingTransitionSettings = hTransitionSetting;
			this.m_nPendingRunFlags = nRunFlags;
			this.m_bFirstFrame = true;
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x000F235C File Offset: 0x000F055C
		public void Begin(TransitionSettings hTransitionSetting, TransitionSettings.RunningInstance.RunFlags nRunFlags = TransitionSettings.RunningInstance.RunFlags.None, float fTime = 0f)
		{
			this.startSound.Clear();
			this.delayedTriggerSound.Clear();
			this.m_hPendingTransitionSettings = null;
			this.m_nPendingRunFlags = TransitionSettings.RunningInstance.RunFlags.None;
			this.m_hTransitionSettings = hTransitionSetting;
			this.m_fTransitionTime = fTime;
			this.m_bHasTriggeredDelayedTransition = false;
			this.m_nState = TransitionSettings.RunningInstance.State.Running;
			this.m_bIsEmptyTransition = this.m_hTransitionSettings == null;
			this.m_nRunFlags = nRunFlags;
			this.m_nBlockingFilter = TransitionSettings.SnapshotFilter.None;
			this.m_bFirstFrame = true;
			if (this.m_hTransitionSettings == null)
			{
				this.m_nRunFlags |= TransitionSettings.RunningInstance.RunFlags.IgnoreAllAudio;
				this.m_nBlockingFilter = TransitionSettings.SnapshotFilter.All;
			}
			else
			{
				if (!this.m_hTransitionSettings.ModifiesTransitionPlane())
				{
					this.m_nBlockingFilter |= TransitionSettings.SnapshotFilter.TransitionPlane;
				}
				else if (!this.HasFlag(TransitionSettings.RunningInstance.RunFlags.TargetsMiniView) && this.m_hTransitionSettings.alphaCurve.Evaluate(0f) == 1f)
				{
					CameraAutoShaderParams.RequestResetShaderTime();
				}
				if (!this.m_hTransitionSettings.ModifiesBloom())
				{
					this.m_nBlockingFilter |= TransitionSettings.SnapshotFilter.BloomOverride;
				}
				this.startSound.CopyFrom(hTransitionSetting.startSound);
				this.delayedTriggerSound.CopyFrom(hTransitionSetting.delayedTriggerSound);
				if (this.startSound.CanPlay())
				{
					this.startSound.PrepareDedicated(false, SGGameAudio.CHANNEL.ID.Unaffected, false);
				}
				if (this.delayedTriggerSound.CanPlay())
				{
					this.delayedTriggerSound.PrepareDedicated(false, SGGameAudio.CHANNEL.ID.Unaffected, false);
				}
			}
			if (!this.HasFlag(TransitionSettings.RunningInstance.RunFlags.IgnoreOnBeginSound) && this.m_fTransitionTime < this.startSound.GetPlaybackLength())
			{
				this.startSound.PlayDedicated(0f, this.m_fTransitionTime);
			}
			if (this.OnBegin != null)
			{
				this.OnBegin(this);
			}
			if (!this.HasFlag(TransitionSettings.RunningInstance.RunFlags.DelayInstantTrigger))
			{
				float num = (this.m_bIsEmptyTransition ? 0f : (this.m_hTransitionSettings.transitionDelayNormalized * this.m_hTransitionSettings.transitionDelayNormalized));
				if (this.m_bIsEmptyTransition || this.m_fTransitionTime >= num)
				{
					this.m_bHasTriggeredDelayedTransition = true;
					if (!this.HasFlag(TransitionSettings.RunningInstance.RunFlags.IgnoreOnTriggerSound))
					{
						float num2 = this.m_fTransitionTime - num;
						if (num2 < this.delayedTriggerSound.GetPlaybackLength())
						{
							this.delayedTriggerSound.PlayDedicated(0f, num2);
						}
					}
					if (this.OnDelayedTrigger != null)
					{
						this.OnDelayedTrigger(this);
					}
				}
			}
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x000F258A File Offset: 0x000F078A
		private bool HasFlag(TransitionSettings.RunningInstance.RunFlags nRunFlag)
		{
			return (this.m_nRunFlags & nRunFlag) > TransitionSettings.RunningInstance.RunFlags.None;
		}

		// Token: 0x06001F15 RID: 7957 RVA: 0x000F2597 File Offset: 0x000F0797
		public bool IsAdditive()
		{
			return this.m_hTransitionSettings != null && this.m_hTransitionSettings.isAdditiveTransition;
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x000F25B4 File Offset: 0x000F07B4
		public bool IsTransitionRunning()
		{
			return this.m_nState > TransitionSettings.RunningInstance.State.NotRunning;
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x000F25BF File Offset: 0x000F07BF
		public bool HasAudioPlaying()
		{
			return this.startSound.IsPlaying() || this.delayedTriggerSound.IsPlaying();
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x000F25DB File Offset: 0x000F07DB
		public float GetTransitionTime()
		{
			return this.m_fTransitionTime;
		}

		// Token: 0x06001F19 RID: 7961 RVA: 0x000F25E3 File Offset: 0x000F07E3
		public TransitionSettings.RunningInstance.State GetState()
		{
			return this.m_nState;
		}

		// Token: 0x06001F1A RID: 7962 RVA: 0x000F25EC File Offset: 0x000F07EC
		public TransitionSettings.RunningInstance.State UpdateState(float fDeltaTime)
		{
			if (this.m_hPendingTransitionSettings != null)
			{
				this.Begin(this.m_hPendingTransitionSettings, this.m_nPendingRunFlags, 0f);
				return this.m_nState;
			}
			if (this.m_nState == TransitionSettings.RunningInstance.State.Finished)
			{
				this.Clear(false);
			}
			if (this.m_bIsEmptyTransition && this.m_nState == TransitionSettings.RunningInstance.State.Running)
			{
				if (!this.m_bHasTriggeredDelayedTransition)
				{
					this.m_bHasTriggeredDelayedTransition = true;
					if (this.OnDelayedTrigger != null)
					{
						this.OnDelayedTrigger(this);
					}
				}
				this.m_nState = TransitionSettings.RunningInstance.State.Finished;
				if (this.OnFinished != null)
				{
					this.OnFinished(this);
				}
				return this.m_nState;
			}
			if (this.m_fTransitionTime >= 0f)
			{
				if (!this.m_bFirstFrame)
				{
					this.m_fTransitionTime += fDeltaTime;
				}
				this.m_bFirstFrame = false;
				if (!this.m_bHasTriggeredDelayedTransition && this.m_hTransitionSettings.HasPassedTransitionDelay(this.m_fTransitionTime))
				{
					this.m_bHasTriggeredDelayedTransition = true;
					if (!this.HasFlag(TransitionSettings.RunningInstance.RunFlags.IgnoreOnTriggerSound))
					{
						this.delayedTriggerSound.PlayDedicated(0f, 0f);
					}
					if (this.OnDelayedTrigger != null)
					{
						this.OnDelayedTrigger(this);
					}
				}
				if (this.m_hTransitionSettings.IsTransitionComplete(this.m_fTransitionTime))
				{
					this.m_nState = TransitionSettings.RunningInstance.State.Finished;
					if (!this.HasFlag(TransitionSettings.RunningInstance.RunFlags.IgnoreOnFinishSound))
					{
						this.m_hTransitionSettings.endSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					}
					if (this.OnFinished != null)
					{
						this.OnFinished(this);
					}
				}
			}
			return this.m_nState;
		}

		// Token: 0x06001F1B RID: 7963 RVA: 0x000F2778 File Offset: 0x000F0978
		public void GetSnapshot(TransitionSettings.SnapshotFilter nFilter, ref TransitionSettings.Snapshot hSnapshot)
		{
			hSnapshot.Clear();
			if (this.m_hTransitionSettings != null)
			{
				this.m_hTransitionSettings.GetSnapshot(this.m_fTransitionTime, nFilter & ~this.m_nBlockingFilter, ref hSnapshot);
			}
		}

		// Token: 0x040029AD RID: 10669
		protected TransitionSettings m_hPendingTransitionSettings;

		// Token: 0x040029AE RID: 10670
		protected TransitionSettings.RunningInstance.RunFlags m_nPendingRunFlags;

		// Token: 0x040029AF RID: 10671
		protected TransitionSettings m_hTransitionSettings;

		// Token: 0x040029B0 RID: 10672
		private TransitionSettings.RunningInstance.State m_nState;

		// Token: 0x040029B1 RID: 10673
		private TransitionSettings.RunningInstance.RunFlags m_nRunFlags;

		// Token: 0x040029B2 RID: 10674
		private TransitionSettings.SnapshotFilter m_nBlockingFilter;

		// Token: 0x040029B3 RID: 10675
		public SGScriptAudio startSound = new SGScriptAudio();

		// Token: 0x040029B4 RID: 10676
		public SGScriptAudio delayedTriggerSound = new SGScriptAudio();

		// Token: 0x040029B5 RID: 10677
		protected float m_fTransitionTime = -1f;

		// Token: 0x040029B6 RID: 10678
		protected bool m_bHasTriggeredDelayedTransition;

		// Token: 0x040029B7 RID: 10679
		protected bool m_bIsEmptyTransition;

		// Token: 0x040029B8 RID: 10680
		protected bool m_bFirstFrame = true;

		// Token: 0x040029B9 RID: 10681
		public Action<TransitionSettings.RunningInstance> OnBegin;

		// Token: 0x040029BA RID: 10682
		public Action<TransitionSettings.RunningInstance> OnDelayedTrigger;

		// Token: 0x040029BB RID: 10683
		public Action<TransitionSettings.RunningInstance> OnFinished;

		// Token: 0x02000529 RID: 1321
		public enum State
		{
			// Token: 0x04002FD4 RID: 12244
			NotRunning,
			// Token: 0x04002FD5 RID: 12245
			Running,
			// Token: 0x04002FD6 RID: 12246
			Finished
		}

		// Token: 0x0200052A RID: 1322
		public enum RunFlags
		{
			// Token: 0x04002FD8 RID: 12248
			None,
			// Token: 0x04002FD9 RID: 12249
			DelayInstantTrigger,
			// Token: 0x04002FDA RID: 12250
			IgnoreOnBeginSound,
			// Token: 0x04002FDB RID: 12251
			IgnoreOnTriggerSound = 4,
			// Token: 0x04002FDC RID: 12252
			IgnoreOnFinishSound = 8,
			// Token: 0x04002FDD RID: 12253
			TargetsMiniView = 16,
			// Token: 0x04002FDE RID: 12254
			IgnoreAllAudio = 14
		}
	}
}
