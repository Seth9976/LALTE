using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200016C RID: 364
[CreateAssetMenu(fileName = "New Game Effect 3D", menuName = "Perspective Asset/Game Effect 3D", order = -500)]
public class SGGameEffect3D : ScriptableObject
{
	// Token: 0x060011C2 RID: 4546 RVA: 0x00092482 File Offset: 0x00090682
	public static float FrameToTime(int nFrame)
	{
		return (float)nFrame * 0.016666668f;
	}

	// Token: 0x060011C3 RID: 4547 RVA: 0x0009248C File Offset: 0x0009068C
	public static int TimeToFrame(float fTime)
	{
		return Mathf.RoundToInt(fTime * 60f);
	}

	// Token: 0x060011C4 RID: 4548 RVA: 0x0009249A File Offset: 0x0009069A
	public float GetLengthInTime()
	{
		return SGGameEffect3D.FrameToTime(this.length);
	}

	// Token: 0x060011C5 RID: 4549 RVA: 0x000924A8 File Offset: 0x000906A8
	public int GetCullingMask()
	{
		int num = 0;
		int i = 0;
		int count = this.keys.Count;
		while (i < count)
		{
			SGGameEffect3D.GameEffectKey gameEffectKey = this.keys[i];
			if (gameEffectKey.keyType == SGGameEffect3D.KeyType.Mesh)
			{
				num |= 1 << gameEffectKey.renderLayer;
			}
			i++;
		}
		return num;
	}

	// Token: 0x040014ED RID: 5357
	public const int EffectFPS = 60;

	// Token: 0x040014EE RID: 5358
	public const float EffectPerFrameMS = 0.016666668f;

	// Token: 0x040014EF RID: 5359
	public int length = 60;

	// Token: 0x040014F0 RID: 5360
	[HideInInspector]
	public List<SGGameEffect3D.GameEffectKey> keys = new List<SGGameEffect3D.GameEffectKey>();

	// Token: 0x02000404 RID: 1028
	public enum TransformFlag
	{
		// Token: 0x04002959 RID: 10585
		None,
		// Token: 0x0400295A RID: 10586
		TranslateX,
		// Token: 0x0400295B RID: 10587
		TranslateY,
		// Token: 0x0400295C RID: 10588
		TranslateZ = 4,
		// Token: 0x0400295D RID: 10589
		RotationX = 8,
		// Token: 0x0400295E RID: 10590
		RotationY = 16,
		// Token: 0x0400295F RID: 10591
		RotationZ = 32,
		// Token: 0x04002960 RID: 10592
		ScaleX = 64,
		// Token: 0x04002961 RID: 10593
		ScaleY = 128,
		// Token: 0x04002962 RID: 10594
		ScaleZ = 256,
		// Token: 0x04002963 RID: 10595
		ScaleUniform = 512
	}

	// Token: 0x02000405 RID: 1029
	public enum TransformFlagMasks
	{
		// Token: 0x04002965 RID: 10597
		TranslateAll = 7,
		// Token: 0x04002966 RID: 10598
		RotationAll = 56,
		// Token: 0x04002967 RID: 10599
		ScaleAll = 960
	}

	// Token: 0x02000406 RID: 1030
	public enum KeyType
	{
		// Token: 0x04002969 RID: 10601
		Mesh,
		// Token: 0x0400296A RID: 10602
		Audio
	}

	// Token: 0x02000407 RID: 1031
	[Serializable]
	public class GameEffectKey
	{
		// Token: 0x06001EF4 RID: 7924 RVA: 0x000F1008 File Offset: 0x000EF208
		public GameEffectKey()
		{
		}

		// Token: 0x06001EF5 RID: 7925 RVA: 0x000F12BC File Offset: 0x000EF4BC
		public GameEffectKey(SGGameEffect3D.KeyType nKeyType)
		{
			this.keyType = nKeyType;
		}

		// Token: 0x06001EF6 RID: 7926 RVA: 0x000F1578 File Offset: 0x000EF778
		private Mesh GetMeshFromNormTime(float fNormTime, int nRandomOffset)
		{
			int num = this.additionalMeshes.Count + 1;
			if (num <= 1)
			{
				return this.reference as Mesh;
			}
			int num2 = (Mathf.RoundToInt((float)(num - 1) * fNormTime) + nRandomOffset) % num;
			if (num2 == 0)
			{
				return this.reference as Mesh;
			}
			return this.additionalMeshes[num2 - 1];
		}

		// Token: 0x06001EF7 RID: 7927 RVA: 0x000F15D0 File Offset: 0x000EF7D0
		public void OnTrigger(float fTime, SGGameEffectHandler.Runner_Effect3D.ActiveKeyData hActiveKeyData)
		{
			if (this.keyType == SGGameEffect3D.KeyType.Audio)
			{
				SGScriptAudio sgscriptAudio = null;
				if (this.reference != null)
				{
					AudioPreset audioPreset = this.reference as AudioPreset;
					if (audioPreset != null)
					{
						sgscriptAudio = hActiveKeyData.m_hScriptAudio;
						sgscriptAudio.audioPreset = audioPreset;
					}
					else
					{
						AudioClip audioClip = this.reference as AudioClip;
						if (audioClip != null)
						{
							sgscriptAudio = hActiveKeyData.m_hScriptAudio;
							sgscriptAudio.simpleClip = audioClip;
						}
					}
					if (sgscriptAudio != null)
					{
						hActiveKeyData.AudioStarted = true;
						if (this.HasFlag(1))
						{
							sgscriptAudio.PlayOnce(SGGameAudio.CHANNEL.ID.SFX, new Vector3?(hActiveKeyData.m_hRunner.m_mTransform.MultiplyPoint3x4(Vector3.zero)), 0f, 1f, null, 0f, 0f);
							return;
						}
						sgscriptAudio.PlayOnce(SGGameAudio.CHANNEL.ID.SFX, null, 0f, 1f, null, 0f, 0f);
					}
				}
			}
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x000F16B3 File Offset: 0x000EF8B3
		public bool HasFlag(int nFlagAsInt)
		{
			return (this.flags & nFlagAsInt) != 0;
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x000F16C0 File Offset: 0x000EF8C0
		public int GetNextMeshRandomOffset()
		{
			if (this.additionalMeshes.Count == 0)
			{
				this.m_nLastMeshRandomOffset = 0;
			}
			else
			{
				this.m_nLastMeshRandomOffset = SGHelpers.GetNextRandomIndexNoRepeat(this.m_nLastMeshRandomOffset, this.additionalMeshes.Count + 1);
			}
			return this.m_nLastMeshRandomOffset;
		}

		// Token: 0x06001EFA RID: 7930 RVA: 0x000F16FC File Offset: 0x000EF8FC
		public void SetFlag(int nFlag, bool bValue)
		{
			if (bValue)
			{
				this.flags |= nFlag;
				return;
			}
			this.flags &= ~nFlag;
		}

		// Token: 0x06001EFB RID: 7931 RVA: 0x000F1720 File Offset: 0x000EF920
		private float GetInterpolationValueFromTime(float fTime)
		{
			if (this.frameRate > 0)
			{
				fTime = (float)((int)(fTime / (1f / (float)this.frameRate))) * (1f / (float)this.frameRate);
			}
			return Mathf.InverseLerp(SGGameEffect3D.FrameToTime(this.start), SGGameEffect3D.FrameToTime(this.start + this.length), fTime);
		}

		// Token: 0x06001EFC RID: 7932 RVA: 0x000F177C File Offset: 0x000EF97C
		private void GetRotationValues_FromInterpolation(float fInterpolation, SGGameEffect3D.TransformFlag nCurveMask, out Vector3 vRotation, SGGameEffect3D.GameEffectKey.RuntimeValues hRuntimeValues)
		{
			vRotation.x = (vRotation.y = (vRotation.z = 0f));
			if ((this.curveMask & (SGGameEffect3D.TransformFlag)56) != SGGameEffect3D.TransformFlag.None)
			{
				if ((nCurveMask & SGGameEffect3D.TransformFlag.RotationX) != SGGameEffect3D.TransformFlag.None)
				{
					vRotation.x = this.rotateX.Evaluate(fInterpolation) * hRuntimeValues.rotateXMultiplier;
				}
				if ((nCurveMask & SGGameEffect3D.TransformFlag.RotationY) != SGGameEffect3D.TransformFlag.None)
				{
					vRotation.y = this.rotateY.Evaluate(fInterpolation) * hRuntimeValues.rotateYMultiplier;
				}
				if ((nCurveMask & SGGameEffect3D.TransformFlag.RotationZ) != SGGameEffect3D.TransformFlag.None)
				{
					vRotation.z = this.rotateZ.Evaluate(fInterpolation) * hRuntimeValues.rotateZMultiplier;
				}
			}
		}

		// Token: 0x06001EFD RID: 7933 RVA: 0x000F1810 File Offset: 0x000EFA10
		private void GetRotationValues_FromTime(float fTime, SGGameEffect3D.TransformFlag nCurveMask, out Vector3 vRotation, SGGameEffect3D.GameEffectKey.RuntimeValues hRuntimeValues)
		{
			this.GetRotationValues_FromInterpolation(this.GetInterpolationValueFromTime(fTime), nCurveMask, out vRotation, hRuntimeValues);
		}

		// Token: 0x06001EFE RID: 7934 RVA: 0x000F1824 File Offset: 0x000EFA24
		public void GetRenderValues_FromInterpolation(float fInterpolation, SGGameEffect3D.TransformFlag nCurveMask, ref Matrix4x4 mTransform, out float fAlphaScaler, SGGameEffect3D.GameEffectKey.RuntimeValues hRuntimeValues, bool bRoundPosition = false)
		{
			Vector3 zero = Vector3.zero;
			if ((this.curveMask & (SGGameEffect3D.TransformFlag)7) != SGGameEffect3D.TransformFlag.None)
			{
				if ((nCurveMask & SGGameEffect3D.TransformFlag.TranslateX) != SGGameEffect3D.TransformFlag.None)
				{
					zero.x = this.translateX.Evaluate(fInterpolation) * hRuntimeValues.translateXMultiplier;
				}
				if ((nCurveMask & SGGameEffect3D.TransformFlag.TranslateY) != SGGameEffect3D.TransformFlag.None)
				{
					zero.y = this.translateY.Evaluate(fInterpolation) * hRuntimeValues.translateYMultiplier;
				}
				if ((nCurveMask & SGGameEffect3D.TransformFlag.TranslateZ) != SGGameEffect3D.TransformFlag.None)
				{
					zero.z = this.translateZ.Evaluate(fInterpolation) * hRuntimeValues.translateZMultiplier;
				}
				if (bRoundPosition)
				{
					zero.x = Mathf.Round(zero.x);
					zero.y = Mathf.Round(zero.y);
					zero.z = Mathf.Round(zero.z);
				}
			}
			Vector3 vector;
			this.GetRotationValues_FromInterpolation(fInterpolation, nCurveMask, out vector, hRuntimeValues);
			Vector3 vector2 = Vector3.one;
			if ((this.curveMask & (SGGameEffect3D.TransformFlag)960) != SGGameEffect3D.TransformFlag.None)
			{
				if ((nCurveMask & SGGameEffect3D.TransformFlag.ScaleX) != SGGameEffect3D.TransformFlag.None)
				{
					vector2.x += this.scaleX.Evaluate(fInterpolation) * hRuntimeValues.scaleXMultiplier;
				}
				if ((nCurveMask & SGGameEffect3D.TransformFlag.ScaleY) != SGGameEffect3D.TransformFlag.None)
				{
					vector2.y += this.scaleY.Evaluate(fInterpolation) * hRuntimeValues.scaleYMultiplier;
				}
				if ((nCurveMask & SGGameEffect3D.TransformFlag.ScaleZ) != SGGameEffect3D.TransformFlag.None)
				{
					vector2.z += this.scaleZ.Evaluate(fInterpolation) * hRuntimeValues.scaleZMultiplier;
				}
				if ((nCurveMask & SGGameEffect3D.TransformFlag.ScaleUniform) != SGGameEffect3D.TransformFlag.None)
				{
					vector2 += Vector3.one * (this.scaleUniform.Evaluate(fInterpolation) * hRuntimeValues.scaleUniformMultiplier);
				}
			}
			fAlphaScaler = this.alphaScaler.Evaluate(fInterpolation);
			mTransform.SetTRS(zero, Quaternion.Euler(vector), vector2);
		}

		// Token: 0x06001EFF RID: 7935 RVA: 0x000F19C4 File Offset: 0x000EFBC4
		public void GetRenderValues(float fTime, SGGameEffect3D.TransformFlag nCurveMask, ref Matrix4x4 mTransform, out float fAlphaScaler, SGGameEffect3D.GameEffectKey.RuntimeValues hRuntimeValues)
		{
			float interpolationValueFromTime = this.GetInterpolationValueFromTime(fTime);
			this.GetRenderValues_FromInterpolation(interpolationValueFromTime, nCurveMask, ref mTransform, out fAlphaScaler, hRuntimeValues, false);
		}

		// Token: 0x06001F00 RID: 7936 RVA: 0x000F19E8 File Offset: 0x000EFBE8
		private static SGGameEffect3D.GameEffectKey.RuntimeValues GetValues(SGGameEffect3D.GameEffectKey hGameEffectKey)
		{
			SGGameEffect3D.GameEffectKey.RuntimeValues runtimeValues = SGGameEffect3D.GameEffectKey.l_hReusedRuntimeValues;
			runtimeValues.translateXMultiplier = hGameEffectKey.translateXMultiplier;
			runtimeValues.translateYMultiplier = hGameEffectKey.translateYMultiplier;
			runtimeValues.translateZMultiplier = hGameEffectKey.translateZMultiplier;
			runtimeValues.scaleXMultiplier = hGameEffectKey.scaleXMultiplier;
			runtimeValues.scaleYMultiplier = hGameEffectKey.scaleYMultiplier;
			runtimeValues.scaleZMultiplier = hGameEffectKey.scaleZMultiplier;
			runtimeValues.scaleUniformMultiplier = hGameEffectKey.scaleUniformMultiplier;
			runtimeValues.rotateXMultiplier = hGameEffectKey.rotateXMultiplier;
			runtimeValues.rotateYMultiplier = hGameEffectKey.rotateYMultiplier;
			runtimeValues.rotateZMultiplier = hGameEffectKey.rotateZMultiplier;
			runtimeValues.meshRandomStart = 0;
			return runtimeValues;
		}

		// Token: 0x06001F01 RID: 7937 RVA: 0x000F1A7C File Offset: 0x000EFC7C
		public static void InitRuntimeValues_Random(SGGameEffect3D.GameEffectKey hGameEffectKey, SGGameEffect3D.GameEffectKey.RuntimeValues hRuntimeValues)
		{
			if (hGameEffectKey.keyType == SGGameEffect3D.KeyType.Mesh)
			{
				hRuntimeValues.translateXMultiplier = global::UnityEngine.Random.Range(hGameEffectKey.translateXMultiplier, hGameEffectKey.translateXMultiplierMax);
				hRuntimeValues.translateYMultiplier = global::UnityEngine.Random.Range(hGameEffectKey.translateYMultiplier, hGameEffectKey.translateYMultiplierMax);
				hRuntimeValues.translateZMultiplier = global::UnityEngine.Random.Range(hGameEffectKey.translateZMultiplier, hGameEffectKey.translateZMultiplierMax);
				hRuntimeValues.scaleXMultiplier = global::UnityEngine.Random.Range(hGameEffectKey.scaleXMultiplier, hGameEffectKey.scaleXMultiplierMax);
				hRuntimeValues.scaleYMultiplier = global::UnityEngine.Random.Range(hGameEffectKey.scaleYMultiplier, hGameEffectKey.scaleYMultiplierMax);
				hRuntimeValues.scaleZMultiplier = global::UnityEngine.Random.Range(hGameEffectKey.scaleZMultiplier, hGameEffectKey.scaleZMultiplierMax);
				hRuntimeValues.scaleUniformMultiplier = global::UnityEngine.Random.Range(hGameEffectKey.scaleUniformMultiplier, hGameEffectKey.scaleUniformMultiplierMax);
				hRuntimeValues.rotateXMultiplier = global::UnityEngine.Random.Range(hGameEffectKey.rotateXMultiplier, hGameEffectKey.rotateXMultiplierMax);
				hRuntimeValues.rotateYMultiplier = global::UnityEngine.Random.Range(hGameEffectKey.rotateYMultiplier, hGameEffectKey.rotateYMultiplierMax);
				hRuntimeValues.rotateZMultiplier = global::UnityEngine.Random.Range(hGameEffectKey.rotateZMultiplier, hGameEffectKey.rotateZMultiplierMax);
				hRuntimeValues.meshRandomStart = 0;
				if (hGameEffectKey.HasFlag(128))
				{
					hRuntimeValues.meshRandomStart = hGameEffectKey.GetNextMeshRandomOffset();
				}
			}
		}

		// Token: 0x06001F02 RID: 7938 RVA: 0x000F1B9C File Offset: 0x000EFD9C
		public void Render(SGGameEffectCameraInfo hCamera, float fTime, float fRunnerAlphaScaler, ref Matrix4x4 mParentTransform, SGGameEffect3D.GameEffectKey.RuntimeValues hRuntimeValues)
		{
			if ((hCamera.m_nCullingMask & (1 << this.renderLayer)) == 0)
			{
				return;
			}
			if (this.keyType != SGGameEffect3D.KeyType.Mesh || fTime < SGGameEffect3D.FrameToTime(this.start) || fTime > SGGameEffect3D.FrameToTime(this.start + this.length))
			{
				return;
			}
			float interpolationValueFromTime = this.GetInterpolationValueFromTime(fTime);
			if (hRuntimeValues == null)
			{
				hRuntimeValues = SGGameEffect3D.GameEffectKey.GetValues(this);
			}
			Mesh meshFromNormTime = this.GetMeshFromNormTime(interpolationValueFromTime, hRuntimeValues.meshRandomStart);
			Material material = this.reference2 as Material;
			if (meshFromNormTime == null || material == null)
			{
				return;
			}
			SGGameEffect3D.TransformFlag transformFlag = this.curveMask;
			bool flag = this.HasFlag(11);
			if (flag)
			{
				transformFlag &= (SGGameEffect3D.TransformFlag)(-57);
			}
			float num;
			this.GetRenderValues_FromInterpolation(interpolationValueFromTime, transformFlag, ref SGGameEffect3D.GameEffectKey.l_mTempMatrix, out num, hRuntimeValues, false);
			MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			if (this.materialProperties != null)
			{
				this.materialProperties.ApplyToBlock(shared, material);
			}
			shared.SetFloat(SGShaderParam.AlphaScaler, num * fRunnerAlphaScaler);
			Matrix4x4 matrix4x = mParentTransform;
			if (!flag || !this.HasFlag(16))
			{
				matrix4x *= SGGameEffect3D.GameEffectKey.l_mTempMatrix;
			}
			if (flag)
			{
				Vector3 vector2;
				Vector3 vector = (vector2 = matrix4x.MultiplyVector(Vector3.forward));
				if (this.HasFlag(1))
				{
					vector2 = hCamera.m_vCameraPosition - matrix4x.MultiplyPoint3x4(Vector3.zero);
				}
				else if (this.HasFlag(10))
				{
					vector2 = hCamera.m_vCameraBackward;
				}
				if (!this.HasFlag(8) && this.HasFlag(4))
				{
					vector2.y = 0f;
					vector2.Normalize();
				}
				Vector3 vector3 = Vector3.up;
				if (this.HasFlag(8))
				{
					vector3 = hCamera.m_vCameraUp;
				}
				Quaternion quaternion = Quaternion.Inverse(Quaternion.LookRotation(vector, Vector3.up));
				Quaternion quaternion2 = Quaternion.LookRotation(vector2, vector3);
				matrix4x *= Matrix4x4.Rotate(quaternion);
				matrix4x *= Matrix4x4.Rotate(quaternion2);
				if (this.HasFlag(16))
				{
					matrix4x *= SGGameEffect3D.GameEffectKey.l_mTempMatrix;
				}
				Vector3 vector4;
				this.GetRotationValues_FromTime(fTime, this.curveMask, out vector4, hRuntimeValues);
				matrix4x *= Matrix4x4.Rotate(Quaternion.Euler(this.vector3Param + vector4));
			}
			Graphics.DrawMesh(meshFromNormTime, matrix4x, material, this.renderLayer, hCamera.m_hCamera, 0, shared);
		}

		// Token: 0x06001F03 RID: 7939 RVA: 0x000F1DD0 File Offset: 0x000EFFD0
		public void DrawInCommandBuffer(CommandBuffer hCommandBuffer, float fTime, float fRunnerAlphaScaler, ref Matrix4x4 mParentTransform, SGGameEffect3D.GameEffectKey.RuntimeValues hRuntimeValues, bool bRoundPosition = false)
		{
			if (this.keyType != SGGameEffect3D.KeyType.Mesh || fTime < SGGameEffect3D.FrameToTime(this.start) || fTime > SGGameEffect3D.FrameToTime(this.start + this.length))
			{
				return;
			}
			float interpolationValueFromTime = this.GetInterpolationValueFromTime(fTime);
			if (hRuntimeValues == null)
			{
				hRuntimeValues = SGGameEffect3D.GameEffectKey.GetValues(this);
			}
			Mesh meshFromNormTime = this.GetMeshFromNormTime(interpolationValueFromTime, hRuntimeValues.meshRandomStart);
			Material material = this.reference2 as Material;
			if (meshFromNormTime == null || material == null)
			{
				return;
			}
			SGGameEffect3D.TransformFlag transformFlag = this.curveMask;
			if (this.HasFlag(11))
			{
				transformFlag &= (SGGameEffect3D.TransformFlag)(-57);
			}
			float num;
			this.GetRenderValues_FromInterpolation(interpolationValueFromTime, transformFlag, ref SGGameEffect3D.GameEffectKey.l_mTempMatrix, out num, hRuntimeValues, true);
			MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			if (this.materialProperties != null)
			{
				this.materialProperties.ApplyToBlock(shared, material);
			}
			shared.SetFloat(SGShaderParam.AlphaScaler, num * fRunnerAlphaScaler);
			Matrix4x4 matrix4x = mParentTransform * SGGameEffect3D.GameEffectKey.l_mTempMatrix;
			hCommandBuffer.DrawMesh(meshFromNormTime, matrix4x, material, 0, 0, shared);
		}

		// Token: 0x0400296B RID: 10603
		public SGGameEffect3D.KeyType keyType;

		// Token: 0x0400296C RID: 10604
		public int renderLayer;

		// Token: 0x0400296D RID: 10605
		public int start;

		// Token: 0x0400296E RID: 10606
		public int length;

		// Token: 0x0400296F RID: 10607
		[SGClampInt(0, 60, false)]
		public int frameRate;

		// Token: 0x04002970 RID: 10608
		public int flags;

		// Token: 0x04002971 RID: 10609
		public SGGameEffect3D.TransformFlag curveMask;

		// Token: 0x04002972 RID: 10610
		private int m_nLastMeshRandomOffset;

		// Token: 0x04002973 RID: 10611
		public global::UnityEngine.Object reference;

		// Token: 0x04002974 RID: 10612
		public global::UnityEngine.Object reference2;

		// Token: 0x04002975 RID: 10613
		public List<Mesh> additionalMeshes = new List<Mesh>();

		// Token: 0x04002976 RID: 10614
		public MaterialProperties materialProperties;

		// Token: 0x04002977 RID: 10615
		public Vector3 vector3Param = Vector3.zero;

		// Token: 0x04002978 RID: 10616
		[CopyableAnimCurve]
		public AnimationCurve translateX = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f)
		});

		// Token: 0x04002979 RID: 10617
		public float translateXMultiplier = 1f;

		// Token: 0x0400297A RID: 10618
		public float translateXMultiplierMax = 1f;

		// Token: 0x0400297B RID: 10619
		[CopyableAnimCurve]
		public AnimationCurve translateY = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f)
		});

		// Token: 0x0400297C RID: 10620
		public float translateYMultiplier = 1f;

		// Token: 0x0400297D RID: 10621
		public float translateYMultiplierMax = 1f;

		// Token: 0x0400297E RID: 10622
		[CopyableAnimCurve]
		public AnimationCurve translateZ = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f)
		});

		// Token: 0x0400297F RID: 10623
		public float translateZMultiplier = 1f;

		// Token: 0x04002980 RID: 10624
		public float translateZMultiplierMax = 1f;

		// Token: 0x04002981 RID: 10625
		[CopyableAnimCurve]
		public AnimationCurve rotateX = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f)
		});

		// Token: 0x04002982 RID: 10626
		public float rotateXMultiplier = 1f;

		// Token: 0x04002983 RID: 10627
		public float rotateXMultiplierMax = 1f;

		// Token: 0x04002984 RID: 10628
		[CopyableAnimCurve]
		public AnimationCurve rotateY = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f)
		});

		// Token: 0x04002985 RID: 10629
		public float rotateYMultiplier = 1f;

		// Token: 0x04002986 RID: 10630
		public float rotateYMultiplierMax = 1f;

		// Token: 0x04002987 RID: 10631
		[CopyableAnimCurve]
		public AnimationCurve rotateZ = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f)
		});

		// Token: 0x04002988 RID: 10632
		public float rotateZMultiplier = 1f;

		// Token: 0x04002989 RID: 10633
		public float rotateZMultiplierMax = 1f;

		// Token: 0x0400298A RID: 10634
		[CopyableAnimCurve]
		public AnimationCurve scaleX = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 1f)
		});

		// Token: 0x0400298B RID: 10635
		public float scaleXMultiplier = 1f;

		// Token: 0x0400298C RID: 10636
		public float scaleXMultiplierMax = 1f;

		// Token: 0x0400298D RID: 10637
		[CopyableAnimCurve]
		public AnimationCurve scaleY = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 1f)
		});

		// Token: 0x0400298E RID: 10638
		public float scaleYMultiplier = 1f;

		// Token: 0x0400298F RID: 10639
		public float scaleYMultiplierMax = 1f;

		// Token: 0x04002990 RID: 10640
		[CopyableAnimCurve]
		public AnimationCurve scaleZ = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 1f)
		});

		// Token: 0x04002991 RID: 10641
		public float scaleZMultiplier = 1f;

		// Token: 0x04002992 RID: 10642
		public float scaleZMultiplierMax = 1f;

		// Token: 0x04002993 RID: 10643
		[CopyableAnimCurve]
		public AnimationCurve scaleUniform = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 1f)
		});

		// Token: 0x04002994 RID: 10644
		public float scaleUniformMultiplier = 1f;

		// Token: 0x04002995 RID: 10645
		public float scaleUniformMultiplierMax = 1f;

		// Token: 0x04002996 RID: 10646
		[CopyableAnimCurve]
		public AnimationCurve alphaScaler = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 1f)
		});

		// Token: 0x04002997 RID: 10647
		private static Matrix4x4 l_mTempMatrix;

		// Token: 0x04002998 RID: 10648
		private static Matrix4x4 l_mIdentity = Matrix4x4.identity;

		// Token: 0x04002999 RID: 10649
		private static SGGameEffect3D.GameEffectKey.RuntimeValues l_hReusedRuntimeValues = new SGGameEffect3D.GameEffectKey.RuntimeValues();

		// Token: 0x02000522 RID: 1314
		public enum AudioFlags
		{
			// Token: 0x04002FA8 RID: 12200
			None,
			// Token: 0x04002FA9 RID: 12201
			Is3D
		}

		// Token: 0x02000523 RID: 1315
		public enum MeshFlags
		{
			// Token: 0x04002FAB RID: 12203
			None,
			// Token: 0x04002FAC RID: 12204
			FaceCamera,
			// Token: 0x04002FAD RID: 12205
			FaceCameraPlane,
			// Token: 0x04002FAE RID: 12206
			FaceCameraOnlyY = 4,
			// Token: 0x04002FAF RID: 12207
			FaceCameraView = 8,
			// Token: 0x04002FB0 RID: 12208
			TransformInCameraFacingSpace = 16,
			// Token: 0x04002FB1 RID: 12209
			UseRandomMeshStart = 128
		}

		// Token: 0x02000524 RID: 1316
		public class RuntimeValues
		{
			// Token: 0x04002FB2 RID: 12210
			public float translateXMultiplier = 1f;

			// Token: 0x04002FB3 RID: 12211
			public float translateYMultiplier = 1f;

			// Token: 0x04002FB4 RID: 12212
			public float translateZMultiplier = 1f;

			// Token: 0x04002FB5 RID: 12213
			public float rotateXMultiplier = 1f;

			// Token: 0x04002FB6 RID: 12214
			public float rotateYMultiplier = 1f;

			// Token: 0x04002FB7 RID: 12215
			public float rotateZMultiplier = 1f;

			// Token: 0x04002FB8 RID: 12216
			public float scaleXMultiplier = 1f;

			// Token: 0x04002FB9 RID: 12217
			public float scaleYMultiplier = 1f;

			// Token: 0x04002FBA RID: 12218
			public float scaleZMultiplier = 1f;

			// Token: 0x04002FBB RID: 12219
			public float scaleUniformMultiplier = 1f;

			// Token: 0x04002FBC RID: 12220
			public int meshRandomStart;
		}
	}
}
