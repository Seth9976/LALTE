using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000093 RID: 147
public class SGGameEffectHandler : MonoBehaviour
{
	// Token: 0x17000032 RID: 50
	// (get) Token: 0x060006B8 RID: 1720 RVA: 0x0002BD38 File Offset: 0x00029F38
	public static SGGameEffectHandler Instance
	{
		get
		{
			if (SGGameEffectHandler.l_Instance == null)
			{
				SGGameEffectHandler.l_Instance = SGGameEffectHandler.CreateGameEffectHandler("effecthandler_global");
			}
			return SGGameEffectHandler.l_Instance;
		}
	}

	// Token: 0x060006B9 RID: 1721 RVA: 0x0002BD5B File Offset: 0x00029F5B
	public static SGGameEffectHandler CreateGameEffectHandler(string sName)
	{
		GameObject gameObject = new GameObject(sName);
		gameObject.transform.SetParent(SGFW.GameCore.transform, false);
		return gameObject.AddComponent<SGGameEffectHandler>();
	}

	// Token: 0x060006BA RID: 1722 RVA: 0x0002BD7E File Offset: 0x00029F7E
	public void Init()
	{
		if (!this.m_bHasConnectedPreCullCallback)
		{
			this.m_bHasConnectedPreCullCallback = true;
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.OnCameraPreCull));
		}
	}

	// Token: 0x060006BB RID: 1723 RVA: 0x0002BDB0 File Offset: 0x00029FB0
	public void SetActiveEffectLayers(SGGameEffectHandler.EffectLayerMask nLayerMask)
	{
		if (this.m_nRunningLayers != nLayerMask)
		{
			SGGameEffectHandler.EffectLayerMask nRunningLayers = this.m_nRunningLayers;
			this.m_nRunningLayers = nLayerMask;
			this.OnRunningLayersChanged(nRunningLayers, nLayerMask);
		}
	}

	// Token: 0x060006BC RID: 1724 RVA: 0x0002BDDC File Offset: 0x00029FDC
	private void OnRunningLayersChanged(SGGameEffectHandler.EffectLayerMask nOldMask, SGGameEffectHandler.EffectLayerMask nNewMask)
	{
		int i = 0;
		int count = this.m_hActiveRunners.Count;
		while (i < count)
		{
			SGGameEffectHandler.Runner_Effect3D runner_Effect3D = this.m_hActiveRunners[i];
			bool flag = (runner_Effect3D.m_nLayerMask & nOldMask) > (SGGameEffectHandler.EffectLayerMask)0;
			bool flag2 = (runner_Effect3D.m_nLayerMask & nNewMask) > (SGGameEffectHandler.EffectLayerMask)0;
			if (flag == flag2)
			{
				return;
			}
			i++;
		}
	}

	// Token: 0x060006BD RID: 1725 RVA: 0x0002BE2C File Offset: 0x0002A02C
	public void StopEffectLayers(SGGameEffectHandler.EffectLayerMask nLayers)
	{
		for (int i = this.m_hActiveRunners.Count - 1; i >= 0; i--)
		{
			SGGameEffectHandler.Runner_Effect3D runner_Effect3D = this.m_hActiveRunners[i];
			if ((runner_Effect3D.m_nLayerMask & nLayers) != (SGGameEffectHandler.EffectLayerMask)0)
			{
				runner_Effect3D.Clear();
				this.m_hActiveRunners.RemoveAt(i);
				this.m_hRunnersPool.Add(runner_Effect3D);
			}
		}
	}

	// Token: 0x060006BE RID: 1726 RVA: 0x0002BE88 File Offset: 0x0002A088
	private SGGameEffectHandler.Runner_Effect3D ActivateRunner()
	{
		int num = this.m_hRunnersPool.Count - 1;
		SGGameEffectHandler.Runner_Effect3D runner_Effect3D;
		if (num >= 0)
		{
			runner_Effect3D = this.m_hRunnersPool[num];
			this.m_hRunnersPool.RemoveAt(num);
		}
		else
		{
			runner_Effect3D = new SGGameEffectHandler.Runner_Effect3D();
		}
		SGGameEffectHandler.Runner_Effect3D runner_Effect3D2 = runner_Effect3D;
		uint num2 = this.m_nHandleCounter + 1U;
		this.m_nHandleCounter = num2;
		runner_Effect3D2.m_nHandle = num2;
		this.m_hActiveRunners.Add(runner_Effect3D);
		return runner_Effect3D;
	}

	// Token: 0x060006BF RID: 1727 RVA: 0x0002BEEC File Offset: 0x0002A0EC
	public uint StartEffect(SGGameEffect3D hGameEffect, SGGameEffectHandler.EffectLayerMask nLayerMask, Transform hParentTransform, bool bFollowTransform)
	{
		return this.StartEffect(hGameEffect, nLayerMask, hParentTransform, Matrix4x4.identity, bFollowTransform);
	}

	// Token: 0x060006C0 RID: 1728 RVA: 0x0002BF00 File Offset: 0x0002A100
	public uint StartEffect(SGGameEffect3D hGameEffect, SGGameEffectHandler.EffectLayerMask nLayerMask, Transform hParentTransform, Matrix4x4 mLocalTransform, bool bFollowTransform)
	{
		SGGameEffectHandler.Runner_Effect3D runner_Effect3D = this.ActivateRunner();
		runner_Effect3D.InitRunner(hGameEffect, nLayerMask);
		runner_Effect3D.m_mLocalTransform = mLocalTransform;
		if (bFollowTransform)
		{
			runner_Effect3D.SetParentTransform(hParentTransform);
		}
		else
		{
			runner_Effect3D.SetParentTransform(hParentTransform.localToWorldMatrix);
		}
		return runner_Effect3D.m_nHandle;
	}

	// Token: 0x060006C1 RID: 1729 RVA: 0x0002BF43 File Offset: 0x0002A143
	public uint StartEffect(SGGameEffect3D hGameEffect, SGGameEffectHandler.EffectLayerMask nLayerMask, Matrix4x4 mParentTransform)
	{
		SGGameEffectHandler.Runner_Effect3D runner_Effect3D = this.ActivateRunner();
		runner_Effect3D.InitRunner(hGameEffect, nLayerMask);
		runner_Effect3D.SetParentTransform(mParentTransform);
		runner_Effect3D.m_mLocalTransform = Matrix4x4.identity;
		return runner_Effect3D.m_nHandle;
	}

	// Token: 0x060006C2 RID: 1730 RVA: 0x0002BF6C File Offset: 0x0002A16C
	private bool TryGetRunnerFromUID(uint nHandle, out SGGameEffectHandler.Runner_Effect3D hRunner)
	{
		int i = 0;
		int count = this.m_hActiveRunners.Count;
		while (i < count)
		{
			if (this.m_hActiveRunners[i].m_nHandle == nHandle)
			{
				hRunner = this.m_hActiveRunners[i];
				return true;
			}
			i++;
		}
		hRunner = null;
		return false;
	}

	// Token: 0x060006C3 RID: 1731 RVA: 0x0002BFBC File Offset: 0x0002A1BC
	public void SetEffectTime(uint nHandle, float fTime)
	{
		SGGameEffectHandler.Runner_Effect3D runner_Effect3D;
		if (this.TryGetRunnerFromUID(nHandle, out runner_Effect3D))
		{
			float fTime2 = runner_Effect3D.m_fTime;
			runner_Effect3D.m_fTime = fTime;
		}
	}

	// Token: 0x060006C4 RID: 1732 RVA: 0x0002BFE2 File Offset: 0x0002A1E2
	private void OnCameraPreCull(Camera hCamera)
	{
		if (hCamera.CompareTag("GameViewCamera"))
		{
			return;
		}
		this.m_hActiveCameraInfo.Set(hCamera);
		this.RenderRunners(this.m_hActiveCameraInfo);
		this.m_hActiveCameraInfo.Set(null);
	}

	// Token: 0x060006C5 RID: 1733 RVA: 0x0002C018 File Offset: 0x0002A218
	public void OnReset()
	{
		int i = 0;
		int count = this.m_hActiveRunners.Count;
		while (i < count)
		{
			this.m_hActiveRunners[i].Clear();
			i++;
		}
		this.m_hRunnersPool.AddRange(this.m_hActiveRunners);
		this.m_hActiveRunners.Clear();
	}

	// Token: 0x060006C6 RID: 1734 RVA: 0x0002C06A File Offset: 0x0002A26A
	public void OnUnload()
	{
		this.OnReset();
	}

	// Token: 0x060006C7 RID: 1735 RVA: 0x0002C074 File Offset: 0x0002A274
	public void OnDestroy()
	{
		this.OnReset();
		if (this.m_bHasConnectedPreCullCallback)
		{
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.OnCameraPreCull));
		}
		if (SGGameEffectHandler.l_Instance == this)
		{
			SGGameEffectHandler.l_Instance = null;
		}
	}

	// Token: 0x060006C8 RID: 1736 RVA: 0x0002C0C4 File Offset: 0x0002A2C4
	public void OnUpdate(float fDeltaTime)
	{
		for (int i = this.m_hActiveRunners.Count - 1; i >= 0; i--)
		{
			SGGameEffectHandler.Runner_Effect3D runner_Effect3D = this.m_hActiveRunners[i];
			if ((runner_Effect3D.m_nLayerMask & this.m_nRunningLayers) != (SGGameEffectHandler.EffectLayerMask)0 && runner_Effect3D.Update(fDeltaTime))
			{
				this.m_hRunnersPool.Add(runner_Effect3D);
				this.m_hActiveRunners.RemoveAt(i);
			}
		}
	}

	// Token: 0x060006C9 RID: 1737 RVA: 0x0002C128 File Offset: 0x0002A328
	public bool IsEffectRunning(uint nHandle)
	{
		int i = 0;
		int count = this.m_hActiveRunners.Count;
		while (i < count)
		{
			if (this.m_hActiveRunners[i].m_nHandle == nHandle)
			{
				return true;
			}
			i++;
		}
		return false;
	}

	// Token: 0x060006CA RID: 1738 RVA: 0x0002C164 File Offset: 0x0002A364
	public void StopEffect(uint nHandle)
	{
		for (int i = this.m_hActiveRunners.Count - 1; i >= 0; i--)
		{
			SGGameEffectHandler.Runner_Effect3D runner_Effect3D = this.m_hActiveRunners[i];
			if (runner_Effect3D.m_nHandle == nHandle)
			{
				runner_Effect3D.Clear();
				this.m_hActiveRunners.RemoveAt(i);
				this.m_hRunnersPool.Add(runner_Effect3D);
			}
		}
	}

	// Token: 0x060006CB RID: 1739 RVA: 0x0002C1C0 File Offset: 0x0002A3C0
	public void SetAlphaScaler(uint nHandle, float fAlphaScaler)
	{
		int i = 0;
		int count = this.m_hActiveRunners.Count;
		while (i < count)
		{
			SGGameEffectHandler.Runner_Effect3D runner_Effect3D = this.m_hActiveRunners[i];
			if (runner_Effect3D.m_nHandle == nHandle)
			{
				runner_Effect3D.SetAlphaScaler(fAlphaScaler);
			}
			i++;
		}
	}

	// Token: 0x060006CC RID: 1740 RVA: 0x0002C204 File Offset: 0x0002A404
	private void RenderRunners(SGGameEffectCameraInfo hCamera)
	{
		int i = 0;
		int count = this.m_hActiveRunners.Count;
		while (i < count)
		{
			SGGameEffectHandler.Runner_Effect3D runner_Effect3D = this.m_hActiveRunners[i];
			if ((runner_Effect3D.m_nLayerMask & this.m_nRunningLayers) != (SGGameEffectHandler.EffectLayerMask)0)
			{
				runner_Effect3D.Render(hCamera);
			}
			i++;
		}
	}

	// Token: 0x060006CD RID: 1741 RVA: 0x0002C24C File Offset: 0x0002A44C
	public void DrawRunnersInCommandBuffer(ref Matrix4x4 mParentTransform, CommandBuffer hCommandBuffer, bool bRoundPosition = true)
	{
		int i = 0;
		int count = this.m_hActiveRunners.Count;
		while (i < count)
		{
			SGGameEffectHandler.Runner_Effect3D runner_Effect3D = this.m_hActiveRunners[i];
			if ((runner_Effect3D.m_nLayerMask & this.m_nRunningLayers) != (SGGameEffectHandler.EffectLayerMask)0)
			{
				runner_Effect3D.DrawInCommandBuffer(ref mParentTransform, hCommandBuffer, bRoundPosition);
			}
			i++;
		}
	}

	// Token: 0x040007BA RID: 1978
	private static SGGameEffectHandler l_Instance;

	// Token: 0x040007BB RID: 1979
	private List<SGGameEffectHandler.Runner_Effect3D> m_hRunnersPool = new List<SGGameEffectHandler.Runner_Effect3D>(SGHelpers.AllocateArrayWithInstances<SGGameEffectHandler.Runner_Effect3D>(16));

	// Token: 0x040007BC RID: 1980
	private List<SGGameEffectHandler.Runner_Effect3D> m_hActiveRunners = new List<SGGameEffectHandler.Runner_Effect3D>(16);

	// Token: 0x040007BD RID: 1981
	private bool m_bHasConnectedPreCullCallback;

	// Token: 0x040007BE RID: 1982
	private uint m_nHandleCounter;

	// Token: 0x040007BF RID: 1983
	private SGGameEffectCameraInfo m_hActiveCameraInfo = new SGGameEffectCameraInfo();

	// Token: 0x040007C0 RID: 1984
	private SGGameEffectHandler.EffectLayerMask m_nRunningLayers = SGGameEffectHandler.EffectLayerMask.Default;

	// Token: 0x02000293 RID: 659
	public enum EffectLayerMask
	{
		// Token: 0x040022F7 RID: 8951
		Default = 1,
		// Token: 0x040022F8 RID: 8952
		Contemplate
	}

	// Token: 0x02000294 RID: 660
	public class Runner_Effect3D
	{
		// Token: 0x06001C33 RID: 7219 RVA: 0x000E607F File Offset: 0x000E427F
		private static int KeySorter(SGGameEffectHandler.Runner_Effect3D.ActiveKeyData a, SGGameEffectHandler.Runner_Effect3D.ActiveKeyData b)
		{
			if (a.m_hKey.start < b.m_hKey.start)
			{
				return -1;
			}
			if (a.m_hKey.start > b.m_hKey.start)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001C34 RID: 7220 RVA: 0x000E60B6 File Offset: 0x000E42B6
		public void SetParentTransform(Transform hTransform)
		{
			this.m_hFollowTransform = hTransform;
			this.m_mParentTransform = this.m_hFollowTransform.localToWorldMatrix;
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x000E60D0 File Offset: 0x000E42D0
		public void SetParentTransform(Matrix4x4 mParentTransform)
		{
			this.m_mParentTransform = mParentTransform;
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x000E60D9 File Offset: 0x000E42D9
		public void SetAlphaScaler(float fAlphaScaler)
		{
			this.m_fAlphaScaler = fAlphaScaler;
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x000E60E4 File Offset: 0x000E42E4
		public void InitRunner(SGGameEffect3D hEffect, SGGameEffectHandler.EffectLayerMask nLayerMask)
		{
			this.m_hEffect = hEffect;
			this.m_fAlphaScaler = 1f;
			this.m_hFollowTransform = null;
			this.m_nLayerMask = nLayerMask;
			if (this.m_hEffect != null)
			{
				this.m_fTime = 0f;
				this.m_hKeys.Clear();
				int i = 0;
				int count = hEffect.keys.Count;
				while (i < count)
				{
					this.m_hKeys.AddInstance().Init(this, hEffect.keys[i]);
					i++;
				}
				this.m_hKeys.Sort(SGGameEffectHandler.Runner_Effect3D.l_hKeySorter);
			}
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x000E617C File Offset: 0x000E437C
		public void Clear()
		{
			int i = 0;
			int count = this.m_hKeys.Count;
			while (i < count)
			{
				if (this.m_hKeys[i].AudioStarted)
				{
					this.m_hKeys[i].m_hScriptAudio.Stop(true, 0f, false);
				}
				i++;
			}
			this.m_hKeys.Clear();
			this.m_fAlphaScaler = 1f;
			this.m_hFollowTransform = null;
			this.m_mParentTransform = Matrix4x4.identity;
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x000E61FC File Offset: 0x000E43FC
		public bool Update(float fDeltaTime)
		{
			if (this.m_hEffect == null || this.m_fTime > SGGameEffect3D.FrameToTime(this.m_hEffect.length))
			{
				this.Clear();
				return true;
			}
			if (this.m_hFollowTransform != null)
			{
				this.m_mParentTransform = this.m_hFollowTransform.localToWorldMatrix;
			}
			SGFW.GameUtils.MatrixMultiply_4x3(ref this.m_mParentTransform, ref this.m_mLocalTransform, out this.m_mTransform);
			this.m_fTime += fDeltaTime;
			int i = 0;
			int num = this.m_hKeys.Count;
			while (i < num)
			{
				SGGameEffectHandler.Runner_Effect3D.ActiveKeyData activeKeyData = this.m_hKeys[i];
				SGGameEffect3D.GameEffectKey hKey = activeKeyData.m_hKey;
				if (this.m_fTime > SGGameEffect3D.FrameToTime(hKey.start + hKey.length))
				{
					bool flag = false;
					if (!activeKeyData.KeyInitialized)
					{
						flag = hKey.keyType == SGGameEffect3D.KeyType.Audio;
					}
					if (!flag)
					{
						this.m_hKeys.RemoveAt(i);
						num--;
						continue;
					}
				}
				if (this.m_fTime >= SGGameEffect3D.FrameToTime(hKey.start) && !activeKeyData.KeyInitialized)
				{
					activeKeyData.KeyInitialized = true;
					hKey.OnTrigger(this.m_fTime, activeKeyData);
				}
				i++;
			}
			return false;
		}

		// Token: 0x06001C3A RID: 7226 RVA: 0x000E6324 File Offset: 0x000E4524
		public void Render(SGGameEffectCameraInfo hCamera)
		{
			if (this.m_hEffect != null)
			{
				if ((hCamera.m_nCullingMask & this.m_hEffect.GetCullingMask()) == 0)
				{
					return;
				}
				int i = 0;
				int count = this.m_hKeys.Count;
				while (i < count)
				{
					SGGameEffectHandler.Runner_Effect3D.ActiveKeyData activeKeyData = this.m_hKeys[i];
					SGGameEffect3D.GameEffectKey hKey = activeKeyData.m_hKey;
					if (this.m_fTime > SGGameEffect3D.FrameToTime(hKey.start) && hKey.keyType == SGGameEffect3D.KeyType.Mesh)
					{
						hKey.Render(hCamera, this.m_fTime, this.m_fAlphaScaler, ref this.m_mTransform, activeKeyData.m_hRuntimeValues);
					}
					i++;
				}
			}
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x000E63BC File Offset: 0x000E45BC
		public void DrawInCommandBuffer(ref Matrix4x4 mParentMatrix, CommandBuffer hCommandBuffer, bool bRoundPosition = false)
		{
			int i = 0;
			int count = this.m_hKeys.Count;
			while (i < count)
			{
				SGGameEffectHandler.Runner_Effect3D.ActiveKeyData activeKeyData = this.m_hKeys[i];
				SGGameEffect3D.GameEffectKey hKey = activeKeyData.m_hKey;
				if (this.m_fTime > SGGameEffect3D.FrameToTime(hKey.start) && hKey.keyType == SGGameEffect3D.KeyType.Mesh)
				{
					Matrix4x4 matrix4x = mParentMatrix * this.m_mTransform;
					hKey.DrawInCommandBuffer(hCommandBuffer, this.m_fTime, this.m_fAlphaScaler, ref matrix4x, activeKeyData.m_hRuntimeValues, bRoundPosition);
				}
				i++;
			}
		}

		// Token: 0x040022F9 RID: 8953
		private static Comparison<SGGameEffectHandler.Runner_Effect3D.ActiveKeyData> l_hKeySorter = new Comparison<SGGameEffectHandler.Runner_Effect3D.ActiveKeyData>(SGGameEffectHandler.Runner_Effect3D.KeySorter);

		// Token: 0x040022FA RID: 8954
		private static SGObjectPool<SGGameEffectHandler.Runner_Effect3D.ActiveKeyData> l_hActiveKeyPool = new SGObjectPool<SGGameEffectHandler.Runner_Effect3D.ActiveKeyData>(32, new SGObjectPool<SGGameEffectHandler.Runner_Effect3D.ActiveKeyData>.ResetFunction(SGGameEffectHandler.Runner_Effect3D.ActiveKeyData.Reset));

		// Token: 0x040022FB RID: 8955
		public SGGameEffectHandler.EffectLayerMask m_nLayerMask;

		// Token: 0x040022FC RID: 8956
		public SGGameEffect3D m_hEffect;

		// Token: 0x040022FD RID: 8957
		public SGPooledList<SGGameEffectHandler.Runner_Effect3D.ActiveKeyData> m_hKeys = new SGPooledList<SGGameEffectHandler.Runner_Effect3D.ActiveKeyData>(SGGameEffectHandler.Runner_Effect3D.l_hActiveKeyPool);

		// Token: 0x040022FE RID: 8958
		public Matrix4x4 m_mParentTransform = Matrix4x4.identity;

		// Token: 0x040022FF RID: 8959
		public Matrix4x4 m_mLocalTransform = Matrix4x4.identity;

		// Token: 0x04002300 RID: 8960
		public Matrix4x4 m_mTransform = Matrix4x4.identity;

		// Token: 0x04002301 RID: 8961
		public Transform m_hFollowTransform;

		// Token: 0x04002302 RID: 8962
		public float m_fTime;

		// Token: 0x04002303 RID: 8963
		public float m_fAlphaScaler = 1f;

		// Token: 0x04002304 RID: 8964
		public uint m_nHandle;

		// Token: 0x020004FB RID: 1275
		public class ActiveKeyData
		{
			// Token: 0x060021CF RID: 8655 RVA: 0x000FE2FE File Offset: 0x000FC4FE
			public static void Reset(SGGameEffectHandler.Runner_Effect3D.ActiveKeyData hActiveKeyData)
			{
				hActiveKeyData.m_hKey = null;
				hActiveKeyData.m_hRunner = null;
				hActiveKeyData.m_nFlags = SGGameEffectHandler.Runner_Effect3D.ActiveKeyData.Flags.None;
			}

			// Token: 0x060021D0 RID: 8656 RVA: 0x000FE315 File Offset: 0x000FC515
			public void Init(SGGameEffectHandler.Runner_Effect3D hRunner, SGGameEffect3D.GameEffectKey hKey)
			{
				this.m_hRunner = hRunner;
				this.m_hKey = hKey;
				SGGameEffect3D.GameEffectKey.InitRuntimeValues_Random(hKey, this.m_hRuntimeValues);
			}

			// Token: 0x170002C9 RID: 713
			// (get) Token: 0x060021D1 RID: 8657 RVA: 0x000FE331 File Offset: 0x000FC531
			// (set) Token: 0x060021D2 RID: 8658 RVA: 0x000FE33E File Offset: 0x000FC53E
			public bool KeyInitialized
			{
				get
				{
					return (this.m_nFlags & SGGameEffectHandler.Runner_Effect3D.ActiveKeyData.Flags.KeyInitialized) > SGGameEffectHandler.Runner_Effect3D.ActiveKeyData.Flags.None;
				}
				set
				{
					this.SetFlagValue(SGGameEffectHandler.Runner_Effect3D.ActiveKeyData.Flags.KeyInitialized, value);
				}
			}

			// Token: 0x170002CA RID: 714
			// (get) Token: 0x060021D3 RID: 8659 RVA: 0x000FE348 File Offset: 0x000FC548
			// (set) Token: 0x060021D4 RID: 8660 RVA: 0x000FE355 File Offset: 0x000FC555
			public bool AudioStarted
			{
				get
				{
					return (this.m_nFlags & SGGameEffectHandler.Runner_Effect3D.ActiveKeyData.Flags.AudioStarted) > SGGameEffectHandler.Runner_Effect3D.ActiveKeyData.Flags.None;
				}
				set
				{
					this.SetFlagValue(SGGameEffectHandler.Runner_Effect3D.ActiveKeyData.Flags.AudioStarted, value);
				}
			}

			// Token: 0x060021D5 RID: 8661 RVA: 0x000FE35F File Offset: 0x000FC55F
			private void SetFlagValue(SGGameEffectHandler.Runner_Effect3D.ActiveKeyData.Flags nFlag, bool bValue)
			{
				if (bValue)
				{
					this.m_nFlags |= nFlag;
					return;
				}
				this.m_nFlags &= ~nFlag;
			}

			// Token: 0x04002EC7 RID: 11975
			public SGGameEffectHandler.Runner_Effect3D m_hRunner;

			// Token: 0x04002EC8 RID: 11976
			public SGGameEffect3D.GameEffectKey m_hKey;

			// Token: 0x04002EC9 RID: 11977
			public SGGameEffect3D.GameEffectKey.RuntimeValues m_hRuntimeValues = new SGGameEffect3D.GameEffectKey.RuntimeValues();

			// Token: 0x04002ECA RID: 11978
			public SGScriptAudio m_hScriptAudio = new SGScriptAudio();

			// Token: 0x04002ECB RID: 11979
			private SGGameEffectHandler.Runner_Effect3D.ActiveKeyData.Flags m_nFlags;

			// Token: 0x0200053F RID: 1343
			private enum Flags
			{
				// Token: 0x04003046 RID: 12358
				None,
				// Token: 0x04003047 RID: 12359
				KeyInitialized,
				// Token: 0x04003048 RID: 12360
				AudioStarted
			}
		}
	}
}
