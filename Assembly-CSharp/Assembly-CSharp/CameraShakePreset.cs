using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000028 RID: 40
[CreateAssetMenu(fileName = "New Camera Shake Preset", menuName = "Perspective Asset/Camera Shake Prest", order = -500)]
public class CameraShakePreset : ScriptableObject
{
	// Token: 0x040003D9 RID: 985
	public float duration = 1f;

	// Token: 0x040003DA RID: 986
	public SGRandomMinMax strength = new SGRandomMinMax(0.5f, 0.8f);

	// Token: 0x040003DB RID: 987
	public CameraShakePreset.AxisFlags axes = CameraShakePreset.AxisFlags.X | CameraShakePreset.AxisFlags.Y | CameraShakePreset.AxisFlags.Z;

	// Token: 0x040003DC RID: 988
	[FormerlySerializedAs("shakeDelay")]
	public SGRandomMinMax timeUntilNextShake = new SGRandomMinMax(0f, 0.02f);

	// Token: 0x040003DD RID: 989
	public AnimationCurve scaling = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

	// Token: 0x040003DE RID: 990
	public SGRumblePreset rumble;

	// Token: 0x020001FA RID: 506
	[Serializable]
	public struct CameraShake
	{
		// Token: 0x04001FDE RID: 8158
		public CameraShakePreset preset;

		// Token: 0x04001FDF RID: 8159
		public CameraShakePreset.Target target;
	}

	// Token: 0x020001FB RID: 507
	[Flags]
	public enum Target
	{
		// Token: 0x04001FE1 RID: 8161
		None = 0,
		// Token: 0x04001FE2 RID: 8162
		MainCamera = 1,
		// Token: 0x04001FE3 RID: 8163
		MiniView = 2
	}

	// Token: 0x020001FC RID: 508
	public enum Layer
	{
		// Token: 0x04001FE5 RID: 8165
		Gameplay,
		// Token: 0x04001FE6 RID: 8166
		Cutscene
	}

	// Token: 0x020001FD RID: 509
	public enum LayerMask
	{
		// Token: 0x04001FE8 RID: 8168
		None,
		// Token: 0x04001FE9 RID: 8169
		Gameplay,
		// Token: 0x04001FEA RID: 8170
		Cutscene,
		// Token: 0x04001FEB RID: 8171
		All = -1
	}

	// Token: 0x020001FE RID: 510
	[Flags]
	public enum AxisFlags
	{
		// Token: 0x04001FED RID: 8173
		X = 1,
		// Token: 0x04001FEE RID: 8174
		Y = 2,
		// Token: 0x04001FEF RID: 8175
		Z = 4
	}

	// Token: 0x020001FF RID: 511
	public class Collection
	{
		// Token: 0x06001A58 RID: 6744 RVA: 0x000DECF2 File Offset: 0x000DCEF2
		private static void ResetRunner(CameraShakePreset.Collection.Runner hRunner)
		{
			hRunner.Clear();
		}

		// Token: 0x06001A59 RID: 6745 RVA: 0x000DECFC File Offset: 0x000DCEFC
		public void PushCameraShake(CameraShakePreset.Layer nLayer, CameraShakePreset hPreset, float fTime = 0f)
		{
			CameraShakePreset.Collection.Runner instance = CameraShakePreset.Collection.l_hRunnersPool.GetInstance();
			instance.Init(nLayer, hPreset, fTime);
			this.m_hCameraShakes.Add(instance);
		}

		// Token: 0x06001A5A RID: 6746 RVA: 0x000DED2C File Offset: 0x000DCF2C
		public void Update(CameraShakePreset.LayerMask nLayerMask, float fDeltaTime)
		{
			for (int i = this.m_hCameraShakes.Count - 1; i >= 0; i--)
			{
				if (this.m_hCameraShakes[i].Update(nLayerMask, fDeltaTime))
				{
					CameraShakePreset.Collection.l_hRunnersPool.ReturnInstance(this.m_hCameraShakes[i]);
					this.m_hCameraShakes.RemoveAt(i);
				}
			}
		}

		// Token: 0x06001A5B RID: 6747 RVA: 0x000DED88 File Offset: 0x000DCF88
		public bool Sample(CameraShakePreset.LayerMask nLayerMask, out Quaternion qAdditiveRotation)
		{
			qAdditiveRotation = Quaternion.identity;
			int num = 0;
			int i = 0;
			int count = this.m_hCameraShakes.Count;
			while (i < count)
			{
				if (this.m_hCameraShakes[i].Sample(nLayerMask, ref qAdditiveRotation))
				{
					num++;
				}
				i++;
			}
			return num > 0;
		}

		// Token: 0x06001A5C RID: 6748 RVA: 0x000DEDD8 File Offset: 0x000DCFD8
		public void ClearLayerMask(CameraShakePreset.LayerMask nLayerMask)
		{
			for (int i = this.m_hCameraShakes.Count - 1; i >= 0; i--)
			{
				if (this.m_hCameraShakes[i].CompareLayerMask(nLayerMask))
				{
					CameraShakePreset.Collection.l_hRunnersPool.ReturnInstance(this.m_hCameraShakes[i]);
					this.m_hCameraShakes.RemoveAt(i);
				}
			}
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x000DEE34 File Offset: 0x000DD034
		public void Clear()
		{
			int i = 0;
			int count = this.m_hCameraShakes.Count;
			while (i < count)
			{
				CameraShakePreset.Collection.l_hRunnersPool.ReturnInstance(this.m_hCameraShakes[i]);
				i++;
			}
			this.m_hCameraShakes.Clear();
		}

		// Token: 0x04001FF0 RID: 8176
		private static SGObjectPool<CameraShakePreset.Collection.Runner> l_hRunnersPool = new SGObjectPool<CameraShakePreset.Collection.Runner>(16, new SGObjectPool<CameraShakePreset.Collection.Runner>.ResetFunction(CameraShakePreset.Collection.ResetRunner));

		// Token: 0x04001FF1 RID: 8177
		private List<CameraShakePreset.Collection.Runner> m_hCameraShakes = new List<CameraShakePreset.Collection.Runner>();

		// Token: 0x020004DF RID: 1247
		private class Runner
		{
			// Token: 0x06002160 RID: 8544 RVA: 0x000FBD41 File Offset: 0x000F9F41
			public bool CompareLayerMask(CameraShakePreset.LayerMask nLayerMask)
			{
				return (nLayerMask & this.m_nLayerMask) > CameraShakePreset.LayerMask.None;
			}

			// Token: 0x06002161 RID: 8545 RVA: 0x000FBD50 File Offset: 0x000F9F50
			private float GetRandomShakeValue()
			{
				float num = ((global::UnityEngine.Random.value < 0.5f) ? (-1f) : 1f);
				return this.m_hPreset.strength.GetRandom() * num;
			}

			// Token: 0x06002162 RID: 8546 RVA: 0x000FBD88 File Offset: 0x000F9F88
			public void Clear()
			{
				this.m_hPreset = null;
			}

			// Token: 0x06002163 RID: 8547 RVA: 0x000FBD94 File Offset: 0x000F9F94
			public void Init(CameraShakePreset.Layer nLayer, CameraShakePreset hPreset, float fTimeOffset = 0f)
			{
				this.m_fTime = fTimeOffset;
				this.m_hPreset = hPreset;
				this.m_nLayerMask = (CameraShakePreset.LayerMask)(1 << (int)nLayer);
				this.m_vRotation = Vector3.zero;
				this.m_vRotationDelay = new Vector3(this.m_hPreset.timeUntilNextShake.GetRandom(), this.m_hPreset.timeUntilNextShake.GetRandom(), this.m_hPreset.timeUntilNextShake.GetRandom());
				this.m_vTargetRotation = new Vector3(this.GetRandomShakeValue(), this.GetRandomShakeValue(), this.GetRandomShakeValue());
				if ((this.m_hPreset.axes & CameraShakePreset.AxisFlags.X) == (CameraShakePreset.AxisFlags)0)
				{
					this.m_vTargetRotation.x = 0f;
				}
				if ((this.m_hPreset.axes & CameraShakePreset.AxisFlags.Y) == (CameraShakePreset.AxisFlags)0)
				{
					this.m_vTargetRotation.y = 0f;
				}
				if ((this.m_hPreset.axes & CameraShakePreset.AxisFlags.Z) == (CameraShakePreset.AxisFlags)0)
				{
					this.m_vTargetRotation.z = 0f;
				}
			}

			// Token: 0x06002164 RID: 8548 RVA: 0x000FBE7C File Offset: 0x000FA07C
			public bool Sample(CameraShakePreset.LayerMask nLayerMask, ref Quaternion qAdditiveRotation)
			{
				if ((nLayerMask & this.m_nLayerMask) != CameraShakePreset.LayerMask.None)
				{
					float num = this.m_hPreset.scaling.Evaluate(Mathf.InverseLerp(0f, this.m_hPreset.duration, this.m_fTime));
					qAdditiveRotation *= Quaternion.Slerp(Quaternion.identity, Quaternion.Euler(this.m_vRotation), num);
					return true;
				}
				return false;
			}

			// Token: 0x06002165 RID: 8549 RVA: 0x000FBEE9 File Offset: 0x000FA0E9
			private void UpdateRotationAxis(float fDeltaTime, ref float fNextRotationTime, ref float fTargetRotation)
			{
				fNextRotationTime -= fDeltaTime;
				if (fNextRotationTime < 0f)
				{
					fNextRotationTime = this.m_hPreset.timeUntilNextShake.GetRandom();
					fTargetRotation = this.GetRandomShakeValue();
				}
			}

			// Token: 0x06002166 RID: 8550 RVA: 0x000FBF14 File Offset: 0x000FA114
			public bool Update(CameraShakePreset.LayerMask nLayerMask, float fDeltaTime)
			{
				if ((nLayerMask & this.m_nLayerMask) == CameraShakePreset.LayerMask.None)
				{
					return false;
				}
				this.m_fTime += fDeltaTime;
				if ((this.m_hPreset.axes & CameraShakePreset.AxisFlags.X) != (CameraShakePreset.AxisFlags)0)
				{
					this.UpdateRotationAxis(fDeltaTime, ref this.m_vRotationDelay.x, ref this.m_vTargetRotation.x);
				}
				if ((this.m_hPreset.axes & CameraShakePreset.AxisFlags.Y) != (CameraShakePreset.AxisFlags)0)
				{
					this.UpdateRotationAxis(fDeltaTime, ref this.m_vRotationDelay.y, ref this.m_vTargetRotation.y);
				}
				if ((this.m_hPreset.axes & CameraShakePreset.AxisFlags.Z) != (CameraShakePreset.AxisFlags)0)
				{
					this.UpdateRotationAxis(fDeltaTime, ref this.m_vRotationDelay.z, ref this.m_vTargetRotation.z);
				}
				this.m_vRotation = SGVector3Helpers.LerpAngle(this.m_vRotation, this.m_vTargetRotation, fDeltaTime * 30f);
				return this.m_fTime >= this.m_hPreset.duration;
			}

			// Token: 0x04002E6E RID: 11886
			private float m_fTime;

			// Token: 0x04002E6F RID: 11887
			private Vector3 m_vRotation = Vector3.zero;

			// Token: 0x04002E70 RID: 11888
			private Vector3 m_vRotationDelay = Vector3.zero;

			// Token: 0x04002E71 RID: 11889
			private Vector3 m_vTargetRotation = Vector3.zero;

			// Token: 0x04002E72 RID: 11890
			private CameraShakePreset m_hPreset;

			// Token: 0x04002E73 RID: 11891
			private CameraShakePreset.LayerMask m_nLayerMask;
		}
	}
}
