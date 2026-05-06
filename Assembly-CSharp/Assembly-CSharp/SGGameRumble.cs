using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using UnityEngine;

// Token: 0x02000057 RID: 87
public class SGGameRumble : MonoBehaviour
{
	// Token: 0x06000374 RID: 884 RVA: 0x00016752 File Offset: 0x00014952
	public void Awake()
	{
		this.m_hRumbleThread = new SGGameRumble.SGRumbleThread();
	}

	// Token: 0x06000375 RID: 885 RVA: 0x00016760 File Offset: 0x00014960
	private void OnAudioRead(float[] data)
	{
		int i = 0;
		while (i < data.Length)
		{
			data[i++] = 0f;
		}
	}

	// Token: 0x06000376 RID: 886 RVA: 0x00016784 File Offset: 0x00014984
	private void LateUpdate()
	{
		CommonSettingsComponent saveComponent = SGFW.GameProfile.GetSaveComponent<CommonSettingsComponent>();
		SGGameInput gameInput = SGFW.GameInput;
		bool flag = saveComponent.Vibration > CommonSettingsComponent.VibrationSetting.Off;
		gameInput.UpdateVibrationEnabled(flag);
		CommonSettingsComponent.VibrationSetting vibrationSetting;
		if (UIElement_MenuSystem.GetMenuVibration(out vibrationSetting))
		{
			this.m_fRumbleStrength = this.GetRumbleStrength(gameInput.DetermineRumbleDevice(), vibrationSetting);
		}
		else
		{
			this.m_fRumbleStrength = this.GetRumbleStrength(gameInput.DetermineRumbleDevice(), saveComponent.Vibration);
		}
		Vector2 zero = Vector2.zero;
		if (this.m_hRumbleThread != null)
		{
			this.m_hRumbleThread.SetRumbleScaling(this.m_fRumbleStrength);
			this.m_hRumbleThread.GetNormalRumbleSample(out zero);
		}
		if (zero.x < 0.001f)
		{
			zero.x = 0f;
		}
		if (zero.y < 0.001f)
		{
			zero.y = 0f;
		}
		gameInput.SetVibration(zero);
	}

	// Token: 0x06000377 RID: 887 RVA: 0x00016854 File Offset: 0x00014A54
	public float GetRumbleStrength(SGGameRumble.RUMBLEDEVICE nRumbleDevice, CommonSettingsComponent.VibrationSetting nRumbleSetting)
	{
		if (nRumbleSetting == CommonSettingsComponent.VibrationSetting.Off)
		{
			return 0f;
		}
		SGGlobalRenderSettings instance = SGGlobalRenderSettings.GetInstance();
		SGGlobalRenderSettings.RumbleSettings rumbleSettings = instance.defaultRumbleSettings;
		switch (nRumbleDevice)
		{
		case SGGameRumble.RUMBLEDEVICE.SWITCH:
			rumbleSettings = instance.switchRumbleSettings;
			break;
		case SGGameRumble.RUMBLEDEVICE.DUALSHOCK:
			rumbleSettings = instance.dualshockRumbleSettings;
			break;
		case SGGameRumble.RUMBLEDEVICE.DUALSENSE:
			rumbleSettings = instance.dualsenseRumbleSettings;
			break;
		}
		if (nRumbleSetting != CommonSettingsComponent.VibrationSetting.Low)
		{
			return rumbleSettings.highRumbleScaling;
		}
		return rumbleSettings.lowRumbleScaling;
	}

	// Token: 0x06000378 RID: 888 RVA: 0x000168B7 File Offset: 0x00014AB7
	public bool IsRumbleInstanceRunning(int nHandle)
	{
		return this.m_hRumbleThread != null && this.m_hRumbleThread.IsRumbleInstanceRunning(nHandle);
	}

	// Token: 0x06000379 RID: 889 RVA: 0x000168CF File Offset: 0x00014ACF
	public void CleanupHandleList(List<int> hHandles)
	{
		if (this.m_hRumbleThread != null)
		{
			this.m_hRumbleThread.CleanupHandleList(hHandles);
		}
	}

	// Token: 0x0600037A RID: 890 RVA: 0x000168E5 File Offset: 0x00014AE5
	public void StopRumble(int nHandle, float fFadeOut = 0f)
	{
		if (this.m_hRumbleThread != null)
		{
			this.m_hRumbleThread.StopRumble(nHandle, fFadeOut);
		}
	}

	// Token: 0x0600037B RID: 891 RVA: 0x000168FC File Offset: 0x00014AFC
	public void StopRumble(List<int> hHandles, float fFadeOut = 0f)
	{
		if (this.m_hRumbleThread != null)
		{
			this.m_hRumbleThread.StopRumble(hHandles, fFadeOut);
		}
	}

	// Token: 0x0600037C RID: 892 RVA: 0x00016913 File Offset: 0x00014B13
	public void SetRumbleScaler(int nHandle, float fScaler)
	{
		if (this.m_hRumbleThread != null)
		{
			this.m_hRumbleThread.SetRumbleScaler(nHandle, Mathf.Clamp01(fScaler));
		}
	}

	// Token: 0x0600037D RID: 893 RVA: 0x0001692F File Offset: 0x00014B2F
	public void SetRumbleScaler(List<int> hHandles, float fScaler)
	{
		if (this.m_hRumbleThread != null)
		{
			this.m_hRumbleThread.SetRumbleScaler(hHandles, Mathf.Clamp01(fScaler));
		}
	}

	// Token: 0x0600037E RID: 894 RVA: 0x0001694B File Offset: 0x00014B4B
	public bool IsRumblePresetRunning(SGRumblePreset hPreset)
	{
		return this.m_hRumbleThread != null && this.m_hRumbleThread.IsRumblePresetRunning(hPreset);
	}

	// Token: 0x0600037F RID: 895 RVA: 0x00016963 File Offset: 0x00014B63
	public void StopAllActiveRumble()
	{
		if (this.m_hRumbleThread != null)
		{
			this.m_hRumbleThread.Reset();
		}
		SGFW.GameInput.StopAllVibration();
	}

	// Token: 0x06000380 RID: 896 RVA: 0x00016982 File Offset: 0x00014B82
	public void Init()
	{
	}

	// Token: 0x06000381 RID: 897 RVA: 0x00016984 File Offset: 0x00014B84
	public void OnDestroy()
	{
		if (this.m_hRumbleThread != null)
		{
			this.m_hRumbleThread.OnDestroy();
		}
		this.m_hRumbleThread = null;
	}

	// Token: 0x06000382 RID: 898 RVA: 0x000169A0 File Offset: 0x00014BA0
	public void SetRumbleLayerMask(SGGameRumble.RumbleLayerMask nLayerMask)
	{
		if (this.m_hRumbleThread != null)
		{
			this.m_hRumbleThread.SetActiveRumbleLayerMask(nLayerMask);
		}
	}

	// Token: 0x06000383 RID: 899 RVA: 0x000169B6 File Offset: 0x00014BB6
	public void StopRumbleMask(SGGameRumble.RumbleLayerMask nLayerMask)
	{
		if (this.m_hRumbleThread != null)
		{
			this.m_hRumbleThread.StopRumbleMask(nLayerMask);
		}
	}

	// Token: 0x06000384 RID: 900 RVA: 0x000169CC File Offset: 0x00014BCC
	public int PushRumblePreset(SGRumblePreset hPreset, SGGameRumble.RumbleLayerMask nLayerMask, float fDelay = 0f, float fOffset = 0f)
	{
		if (hPreset == null)
		{
			return 0;
		}
		if (this.m_hRumbleThread != null)
		{
			return this.m_hRumbleThread.PushRumblePreset(hPreset, nLayerMask, false, fDelay, fOffset);
		}
		return 0;
	}

	// Token: 0x06000385 RID: 901 RVA: 0x000169F4 File Offset: 0x00014BF4
	public int PushRumblePresetLooped(SGRumblePreset hPreset, SGGameRumble.RumbleLayerMask nLayerMask, float fDelay = 0f, float fOffset = 0f)
	{
		if (hPreset == null)
		{
			return 0;
		}
		if (this.m_hRumbleThread != null)
		{
			return this.m_hRumbleThread.PushRumblePreset(hPreset, nLayerMask, true, fDelay, fOffset);
		}
		return 0;
	}

	// Token: 0x04000557 RID: 1367
	private SGGameRumble.SGRumbleThread m_hRumbleThread;

	// Token: 0x04000558 RID: 1368
	private float m_fRumbleStrength;

	// Token: 0x02000235 RID: 565
	public enum RUMBLEDEVICE
	{
		// Token: 0x040020CA RID: 8394
		DEFAULT,
		// Token: 0x040020CB RID: 8395
		SWITCH,
		// Token: 0x040020CC RID: 8396
		DUALSHOCK,
		// Token: 0x040020CD RID: 8397
		DUALSENSE
	}

	// Token: 0x02000236 RID: 566
	public enum RumbleLayerMask
	{
		// Token: 0x040020CF RID: 8399
		None,
		// Token: 0x040020D0 RID: 8400
		Menu,
		// Token: 0x040020D1 RID: 8401
		Game,
		// Token: 0x040020D2 RID: 8402
		Contemplate = 4
	}

	// Token: 0x02000237 RID: 567
	public class SGRumbleThread
	{
		// Token: 0x06001B42 RID: 6978 RVA: 0x000E1B10 File Offset: 0x000DFD10
		public void SetRumbleScaling(float fRumbleScaling)
		{
			if (this.m_fRumbleScaling != fRumbleScaling)
			{
				Thread hRumbleThread = this.m_hRumbleThread;
				lock (hRumbleThread)
				{
					this.m_fRumbleScaling = fRumbleScaling;
				}
				this.UpdateSampledValues();
			}
		}

		// Token: 0x06001B43 RID: 6979 RVA: 0x000E1B60 File Offset: 0x000DFD60
		public void GetHDRumbleSignatureSample(out Vector4 vCurrentHDRumbleSignature)
		{
			object hLockCurrentValues = this.m_hLockCurrentValues;
			lock (hLockCurrentValues)
			{
				vCurrentHDRumbleSignature = this.m_vCurrentHDRumbleSignature;
			}
		}

		// Token: 0x06001B44 RID: 6980 RVA: 0x000E1BA8 File Offset: 0x000DFDA8
		public void GetNormalRumbleSample(out Vector2 vCurrentNormalRumbleValue)
		{
			object hLockCurrentValues = this.m_hLockCurrentValues;
			lock (hLockCurrentValues)
			{
				vCurrentNormalRumbleValue = this.m_vCurrentNormalRumbleValue;
			}
		}

		// Token: 0x06001B45 RID: 6981 RVA: 0x000E1BF0 File Offset: 0x000DFDF0
		public SGRumbleThread()
		{
			this.m_bRunThread = true;
			this.m_fRumbleThreadTime = 0f;
			this.m_hRumbleThread = new Thread(new ThreadStart(this.OnThreadUpdate));
			this.m_hRumbleThread.Name = "Rumble Thread";
			this.m_hRumbleThread.Start();
		}

		// Token: 0x06001B46 RID: 6982 RVA: 0x000E1C80 File Offset: 0x000DFE80
		public void Reset()
		{
			Thread hRumbleThread = this.m_hRumbleThread;
			lock (hRumbleThread)
			{
				this.m_hActiveRumble.Clear();
			}
			this.UpdateSampledValues();
		}

		// Token: 0x06001B47 RID: 6983 RVA: 0x000E1CCC File Offset: 0x000DFECC
		public void OnDestroy()
		{
			this.m_bRunThread = false;
		}

		// Token: 0x06001B48 RID: 6984 RVA: 0x000E1CD8 File Offset: 0x000DFED8
		public bool IsRumbleInstanceRunning(int nHandle)
		{
			Thread hRumbleThread = this.m_hRumbleThread;
			bool flag2;
			lock (hRumbleThread)
			{
				flag2 = this.NoLock_FindRumbleIndex(nHandle) != -1;
			}
			return flag2;
		}

		// Token: 0x06001B49 RID: 6985 RVA: 0x000E1D24 File Offset: 0x000DFF24
		private int NoLock_FindRumbleIndex(int nHandle)
		{
			for (int i = this.m_hActiveRumble.Count - 1; i >= 0; i--)
			{
				if (this.m_hActiveRumble[i].m_nHandle == nHandle)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001B4A RID: 6986 RVA: 0x000E1D60 File Offset: 0x000DFF60
		public void CleanupHandleList(List<int> hHandles)
		{
			Thread hRumbleThread = this.m_hRumbleThread;
			lock (hRumbleThread)
			{
				for (int i = hHandles.Count - 1; i >= 0; i--)
				{
					if (this.NoLock_FindRumbleIndex(hHandles[i]) == -1)
					{
						hHandles.RemoveAt(i);
					}
				}
			}
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x000E1DC4 File Offset: 0x000DFFC4
		public void StopRumble(List<int> hHandles, float fFadeOut)
		{
			bool flag = false;
			Thread hRumbleThread = this.m_hRumbleThread;
			lock (hRumbleThread)
			{
				int i = 0;
				int count = hHandles.Count;
				while (i < count)
				{
					int num = this.NoLock_FindRumbleIndex(hHandles[i]);
					if (num != -1)
					{
						if (fFadeOut <= 0f)
						{
							this.m_hActiveRumble.RemoveAt(num);
						}
						else
						{
							this.m_hActiveRumble[num].StartFadeOut(fFadeOut);
						}
						flag = true;
					}
					i++;
				}
			}
			if (flag)
			{
				this.UpdateSampledValues();
			}
		}

		// Token: 0x06001B4C RID: 6988 RVA: 0x000E1E60 File Offset: 0x000E0060
		public void StopRumble(int nHandle, float fFadeOut)
		{
			bool flag = false;
			Thread hRumbleThread = this.m_hRumbleThread;
			lock (hRumbleThread)
			{
				for (int i = this.m_hActiveRumble.Count - 1; i >= 0; i--)
				{
					SGGameRumble.SGRumbleThread.ActiveRumble activeRumble = this.m_hActiveRumble[i];
					if (activeRumble.m_nHandle == nHandle)
					{
						if (fFadeOut <= 0f)
						{
							this.m_hActiveRumble.RemoveAt(i);
						}
						else
						{
							activeRumble.StartFadeOut(fFadeOut);
						}
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				this.UpdateSampledValues();
			}
		}

		// Token: 0x06001B4D RID: 6989 RVA: 0x000E1EF8 File Offset: 0x000E00F8
		public void SetRumbleScaler(List<int> hHandles, float fScaler)
		{
			bool flag = false;
			Thread hRumbleThread = this.m_hRumbleThread;
			lock (hRumbleThread)
			{
				int i = 0;
				int count = hHandles.Count;
				while (i < count)
				{
					int num = this.NoLock_FindRumbleIndex(hHandles[i]);
					if (num != -1)
					{
						SGGameRumble.SGRumbleThread.ActiveRumble activeRumble = this.m_hActiveRumble[num];
						if (activeRumble.m_fExternalScaler != fScaler)
						{
							flag = true;
							activeRumble.m_fExternalScaler = fScaler;
						}
					}
					i++;
				}
			}
			if (flag)
			{
				this.UpdateSampledValues();
			}
		}

		// Token: 0x06001B4E RID: 6990 RVA: 0x000E1F8C File Offset: 0x000E018C
		public void SetRumbleScaler(int nHandle, float fScaler)
		{
			bool flag = false;
			Thread hRumbleThread = this.m_hRumbleThread;
			lock (hRumbleThread)
			{
				int i = this.m_hActiveRumble.Count - 1;
				while (i >= 0)
				{
					SGGameRumble.SGRumbleThread.ActiveRumble activeRumble = this.m_hActiveRumble[i];
					if (activeRumble.m_nHandle == nHandle)
					{
						if (activeRumble.m_fExternalScaler != fScaler)
						{
							flag = true;
							activeRumble.m_fExternalScaler = fScaler;
							break;
						}
						break;
					}
					else
					{
						i--;
					}
				}
			}
			if (flag)
			{
				this.UpdateSampledValues();
			}
		}

		// Token: 0x06001B4F RID: 6991 RVA: 0x000E2018 File Offset: 0x000E0218
		public bool IsRumblePresetRunning(SGRumblePreset hPreset)
		{
			Thread hRumbleThread = this.m_hRumbleThread;
			lock (hRumbleThread)
			{
				for (int i = this.m_hActiveRumble.Count - 1; i >= 0; i--)
				{
					if (this.m_hActiveRumble[i].m_hPreset == hPreset)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001B50 RID: 6992 RVA: 0x000E208C File Offset: 0x000E028C
		public void StopRumbleMask(SGGameRumble.RumbleLayerMask nStopLayerMask)
		{
			bool flag = false;
			Thread hRumbleThread = this.m_hRumbleThread;
			lock (hRumbleThread)
			{
				for (int i = this.m_hActiveRumble.Count - 1; i >= 0; i--)
				{
					SGGameRumble.SGRumbleThread.ActiveRumble activeRumble = this.m_hActiveRumble[i];
					activeRumble.m_nLayerMask &= ~nStopLayerMask;
					if (activeRumble.m_nLayerMask == SGGameRumble.RumbleLayerMask.None)
					{
						this.m_hActiveRumble.RemoveAt(i);
						flag = true;
					}
				}
			}
			if (flag)
			{
				this.UpdateSampledValues();
			}
		}

		// Token: 0x06001B51 RID: 6993 RVA: 0x000E211C File Offset: 0x000E031C
		public void SetActiveRumbleLayerMask(SGGameRumble.RumbleLayerMask nLayerMask)
		{
			if (this.m_nRumbleLayerMask == nLayerMask)
			{
				return;
			}
			Thread hRumbleThread = this.m_hRumbleThread;
			lock (hRumbleThread)
			{
				this.m_nRumbleLayerMask = nLayerMask;
			}
			this.UpdateSampledValues();
		}

		// Token: 0x06001B52 RID: 6994 RVA: 0x000E2170 File Offset: 0x000E0370
		public void StopActiveRumbleLayerMask(SGGameRumble.RumbleLayerMask nLayerMask)
		{
			bool flag = false;
			Thread hRumbleThread = this.m_hRumbleThread;
			lock (hRumbleThread)
			{
				for (int i = this.m_hActiveRumble.Count - 1; i >= 0; i--)
				{
					if ((this.m_hActiveRumble[i].m_nLayerMask & nLayerMask) != SGGameRumble.RumbleLayerMask.None)
					{
						flag = true;
						this.m_hActiveRumble.RemoveAt(i);
					}
				}
			}
			if (flag)
			{
				this.UpdateSampledValues();
			}
		}

		// Token: 0x06001B53 RID: 6995 RVA: 0x000E21F0 File Offset: 0x000E03F0
		public int PushRumblePreset(SGRumblePreset hRumblePreset, SGGameRumble.RumbleLayerMask nLayerMask, bool bLooped, float fDelay, float fOffset)
		{
			if (hRumblePreset == null)
			{
				return 0;
			}
			int num = 0;
			float random = hRumblePreset.amplitudeHighScaler.GetRandom();
			float random2 = hRumblePreset.amplitudeLowScaler.GetRandom();
			float random3 = hRumblePreset.leftMotorScaler.GetRandom();
			float random4 = hRumblePreset.rightMotorScaler.GetRandom();
			Thread hRumbleThread = this.m_hRumbleThread;
			lock (hRumbleThread)
			{
				SGGameRumble.SGRumbleThread.ActiveRumble activeRumble = this.m_hActiveRumble.AddInstance();
				activeRumble.m_hPreset = hRumblePreset;
				activeRumble.m_bLooped = bLooped;
				num = (activeRumble.m_nHandle = ++SGGameRumble.SGRumbleThread.l_nHandleCounter);
				activeRumble.m_nLayerMask = nLayerMask;
				activeRumble.m_fAmplitudeHighScaler = random;
				activeRumble.m_fAmplitudeLowScaler = random2;
				activeRumble.m_fLeftMotorScaler = random3;
				activeRumble.m_fRightMotorScaler = random4;
				if (fDelay > 0f)
				{
					activeRumble.m_fCurrentTime = -fDelay;
				}
				activeRumble.m_fCurrentTime += fOffset;
				activeRumble.SampleValue();
			}
			this.UpdateSampledValues();
			return num;
		}

		// Token: 0x06001B54 RID: 6996 RVA: 0x000E22FC File Offset: 0x000E04FC
		private float SafeDivAndClamp01(float fA, float fB)
		{
			return Mathf.Clamp01(fA / Mathf.Max(fB, 0.0001f));
		}

		// Token: 0x06001B55 RID: 6997 RVA: 0x000E2310 File Offset: 0x000E0510
		private Vector4 MergeHDRumbleSignature(Vector4 vA, Vector4 vB)
		{
			Vector4 zero = Vector4.zero;
			if (vA.x > vB.x)
			{
				zero.x = Mathf.Clamp01(vA.x + vB.x);
				zero.y = (vA.y + Mathf.Lerp(vA.y, vB.y, this.SafeDivAndClamp01(vB.x, vA.x))) / 2f;
				zero.z = Mathf.Clamp01(vA.z + vB.z);
				zero.w = (vA.w + Mathf.Lerp(vA.w, vB.w, this.SafeDivAndClamp01(vB.z, vA.z))) / 2f;
			}
			else
			{
				zero.x = Mathf.Clamp01(vB.x + vA.x);
				zero.y = (vB.y + Mathf.Lerp(vB.y, vA.y, this.SafeDivAndClamp01(vA.x, vB.x))) / 2f;
				zero.z = Mathf.Clamp01(vB.z + vA.z);
				zero.w = (vB.w + Mathf.Lerp(vB.w, vA.w, this.SafeDivAndClamp01(vA.z, vB.z))) / 2f;
			}
			return zero;
		}

		// Token: 0x06001B56 RID: 6998 RVA: 0x000E247C File Offset: 0x000E067C
		private void UpdateSampledValues()
		{
			Vector4 zero = Vector4.zero;
			Vector2 zero2 = Vector2.zero;
			Thread hRumbleThread = this.m_hRumbleThread;
			lock (hRumbleThread)
			{
				this.SampleCurrentRumbleInstances(ref zero, ref zero2);
			}
			object hLockCurrentValues = this.m_hLockCurrentValues;
			lock (hLockCurrentValues)
			{
				this.m_vCurrentHDRumbleSignature = zero;
				this.m_vCurrentNormalRumbleValue = zero2;
			}
		}

		// Token: 0x06001B57 RID: 6999 RVA: 0x000E2508 File Offset: 0x000E0708
		private void UpdateRumbleEventInstances(float fDeltaTime)
		{
			for (int i = this.m_hActiveRumble.Count - 1; i >= 0; i--)
			{
				SGGameRumble.SGRumbleThread.ActiveRumble activeRumble = this.m_hActiveRumble[i];
				if ((activeRumble.m_nLayerMask & this.m_nRumbleLayerMask) != SGGameRumble.RumbleLayerMask.None)
				{
					activeRumble.m_fCurrentTime += fDeltaTime;
					if (!activeRumble.KeepInstanceAlive())
					{
						this.m_hActiveRumble.RemoveAt(i);
					}
					else
					{
						activeRumble.SampleValue();
					}
				}
			}
		}

		// Token: 0x06001B58 RID: 7000 RVA: 0x000E2574 File Offset: 0x000E0774
		public void External_SampleCurrentHDRumbleInstances(List<float> hTimeOffsets, List<Vector4> hHDRumbleSignature)
		{
			Thread hRumbleThread = this.m_hRumbleThread;
			lock (hRumbleThread)
			{
				int i = 0;
				int count = hTimeOffsets.Count;
				while (i < count)
				{
					float num = hTimeOffsets[i];
					Vector4 vector = Vector4.zero;
					int j = 0;
					int count2 = this.m_hActiveRumble.Count;
					while (j < count2)
					{
						SGGameRumble.SGRumbleThread.ActiveRumble activeRumble = this.m_hActiveRumble[j];
						if ((activeRumble.m_nLayerMask & this.m_nRumbleLayerMask) != SGGameRumble.RumbleLayerMask.None && activeRumble.IsHDRumbleActive(num))
						{
							Vector4 vector2;
							Vector2 vector3;
							activeRumble.SampleValue(num, out vector2, out vector3);
							vector = this.MergeHDRumbleSignature(vector, vector2);
						}
						j++;
					}
					vector.x *= this.m_fRumbleScaling;
					vector.z *= this.m_fRumbleScaling;
					hHDRumbleSignature[i] = vector;
					i++;
				}
			}
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x000E2664 File Offset: 0x000E0864
		private void SampleCurrentRumbleInstances(ref Vector4 vHDRumbleSignature, ref Vector2 vNormalRumble)
		{
			int i = 0;
			int count = this.m_hActiveRumble.Count;
			while (i < count)
			{
				SGGameRumble.SGRumbleThread.ActiveRumble activeRumble = this.m_hActiveRumble[i];
				if ((activeRumble.m_nLayerMask & this.m_nRumbleLayerMask) != SGGameRumble.RumbleLayerMask.None)
				{
					if (activeRumble.IsHDRumbleActive(0f))
					{
						vHDRumbleSignature = this.MergeHDRumbleSignature(vHDRumbleSignature, activeRumble.m_vCurrentHDRumbleSignature);
					}
					if (activeRumble.IsNormalRumbleActive())
					{
						vNormalRumble += activeRumble.m_vCurrentNormalRumbleValue;
					}
				}
				i++;
			}
			vHDRumbleSignature.x *= this.m_fRumbleScaling;
			vHDRumbleSignature.z *= this.m_fRumbleScaling;
			vNormalRumble *= this.m_fRumbleScaling;
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x000E2720 File Offset: 0x000E0920
		private void OnThreadUpdate()
		{
			this.m_hRumbleThreadStopWatch = new Stopwatch();
			this.m_hRumbleThreadStopWatch.Start();
			while (this.m_bRunThread)
			{
				long elapsedMilliseconds = this.m_hRumbleThreadStopWatch.ElapsedMilliseconds;
				float num = (float)elapsedMilliseconds / 1000f - this.m_fRumbleThreadTime;
				this.m_fRumbleThreadTime = (float)elapsedMilliseconds / 1000f;
				Vector4 zero = Vector4.zero;
				Vector2 zero2 = Vector2.zero;
				Thread hRumbleThread = this.m_hRumbleThread;
				lock (hRumbleThread)
				{
					this.SampleCurrentRumbleInstances(ref zero, ref zero2);
					this.UpdateRumbleEventInstances(num);
				}
				object hLockCurrentValues = this.m_hLockCurrentValues;
				lock (hLockCurrentValues)
				{
					this.m_vCurrentHDRumbleSignature = zero;
					this.m_vCurrentNormalRumbleValue = zero2;
				}
				SGFW.GameInput.SetHDVibration(zero, zero, zero);
				long elapsedMilliseconds2 = this.m_hRumbleThreadStopWatch.ElapsedMilliseconds;
				Thread.Sleep(Mathf.Max(5 - (int)(elapsedMilliseconds2 - elapsedMilliseconds), 0));
			}
			this.m_hRumbleThreadStopWatch.Stop();
		}

		// Token: 0x040020D3 RID: 8403
		private bool m_bRunThread;

		// Token: 0x040020D4 RID: 8404
		private Thread m_hRumbleThread;

		// Token: 0x040020D5 RID: 8405
		private float m_fRumbleThreadTime;

		// Token: 0x040020D6 RID: 8406
		private object m_hLockCurrentValues = new object();

		// Token: 0x040020D7 RID: 8407
		private SGGameRumble.RumbleLayerMask m_nRumbleLayerMask = (SGGameRumble.RumbleLayerMask)(-1);

		// Token: 0x040020D8 RID: 8408
		private Stopwatch m_hRumbleThreadStopWatch;

		// Token: 0x040020D9 RID: 8409
		private static int l_nHandleCounter = 0;

		// Token: 0x040020DA RID: 8410
		private static SGObjectPool<SGGameRumble.SGRumbleThread.ActiveRumble> l_hSharedPool = new SGObjectPool<SGGameRumble.SGRumbleThread.ActiveRumble>(16, new SGObjectPool<SGGameRumble.SGRumbleThread.ActiveRumble>.ResetFunction(SGGameRumble.SGRumbleThread.ActiveRumble.Reset));

		// Token: 0x040020DB RID: 8411
		private SGPooledList<SGGameRumble.SGRumbleThread.ActiveRumble> m_hActiveRumble = new SGPooledList<SGGameRumble.SGRumbleThread.ActiveRumble>(SGGameRumble.SGRumbleThread.l_hSharedPool);

		// Token: 0x040020DC RID: 8412
		private Vector4 m_vCurrentHDRumbleSignature = Vector4.zero;

		// Token: 0x040020DD RID: 8413
		private Vector2 m_vCurrentNormalRumbleValue = Vector2.zero;

		// Token: 0x040020DE RID: 8414
		private float m_fRumbleScaling;

		// Token: 0x020004F4 RID: 1268
		private class ActiveRumble
		{
			// Token: 0x060021C2 RID: 8642 RVA: 0x000FDEAA File Offset: 0x000FC0AA
			public void StartFadeOut(float fFadeOutTime)
			{
				this.m_fFadeOutTime = fFadeOutTime;
				this.m_fFadeOutStart = this.m_fCurrentTime;
			}

			// Token: 0x060021C3 RID: 8643 RVA: 0x000FDEC0 File Offset: 0x000FC0C0
			public void SampleValue(float fTimeOffset, out Vector4 vHDRumbleSignature, out Vector2 vNormalRumbleValue)
			{
				float num = this.m_fCurrentTime + fTimeOffset;
				float num2 = this.m_fExternalScaler;
				if (this.m_fFadeOutTime > 0f)
				{
					num2 *= 1f - Mathf.InverseLerp(this.m_fFadeOutStart, this.m_fFadeOutStart + this.m_fFadeOutTime, num);
				}
				num2 = Mathf.Clamp01(num2);
				if (num2 <= 0f)
				{
					vHDRumbleSignature = Vector4.zero;
					vNormalRumbleValue = Vector2.zero;
					return;
				}
				float num3 = num;
				float num4 = num;
				if (this.m_bLooped)
				{
					if (num3 > this.m_hPreset.lengthHD && this.m_hPreset.lengthHD > 0f)
					{
						num3 = Mathf.Repeat(num3, this.m_hPreset.lengthHD);
					}
					if (num4 > this.m_hPreset.lengthNormal && this.m_hPreset.lengthNormal > 0f)
					{
						num4 = Mathf.Repeat(num4, this.m_hPreset.lengthNormal);
					}
				}
				this.m_hPreset.SampleHDRumble(num3, out vHDRumbleSignature, this.m_fAmplitudeHighScaler * num2, this.m_fAmplitudeLowScaler * num2);
				this.m_hPreset.SampleRumble(num4, out vNormalRumbleValue, this.m_fLeftMotorScaler * num2, this.m_fRightMotorScaler * num2);
			}

			// Token: 0x060021C4 RID: 8644 RVA: 0x000FDFDC File Offset: 0x000FC1DC
			public void SampleValue()
			{
				this.SampleValue(0f, out this.m_vCurrentHDRumbleSignature, out this.m_vCurrentNormalRumbleValue);
			}

			// Token: 0x060021C5 RID: 8645 RVA: 0x000FDFF8 File Offset: 0x000FC1F8
			public static void Reset(SGGameRumble.SGRumbleThread.ActiveRumble hRumble)
			{
				hRumble.m_nHandle = 0;
				hRumble.m_hPreset = null;
				hRumble.m_fCurrentTime = 0f;
				hRumble.m_fFadeOutTime = -1f;
				hRumble.m_fFadeOutStart = -1f;
				hRumble.m_bLooped = false;
				hRumble.m_fExternalScaler = 1f;
				hRumble.m_nLayerMask = SGGameRumble.RumbleLayerMask.None;
				hRumble.m_vCurrentHDRumbleSignature = Vector4.zero;
				hRumble.m_vCurrentNormalRumbleValue = Vector2.zero;
				hRumble.m_fAmplitudeHighScaler = 0f;
				hRumble.m_fAmplitudeLowScaler = 0f;
				hRumble.m_fLeftMotorScaler = 0f;
				hRumble.m_fRightMotorScaler = 0f;
			}

			// Token: 0x060021C6 RID: 8646 RVA: 0x000FE090 File Offset: 0x000FC290
			public bool IsHDRumbleActive(float fTimeOffset = 0f)
			{
				if (this.m_fExternalScaler == 0f || this.m_hPreset.lengthHD <= 0f)
				{
					return false;
				}
				if (this.m_fFadeOutTime > 0f && this.m_fFadeOutStart + this.m_fFadeOutTime > this.m_fFadeOutTime)
				{
					return false;
				}
				float num = this.m_fCurrentTime + fTimeOffset;
				if (this.m_bLooped && num > this.m_hPreset.lengthHD)
				{
					num = Mathf.Repeat(num, this.m_hPreset.lengthHD);
				}
				return num >= 0f && num <= this.m_hPreset.lengthHD;
			}

			// Token: 0x060021C7 RID: 8647 RVA: 0x000FE130 File Offset: 0x000FC330
			public bool IsNormalRumbleActive()
			{
				if (this.m_fExternalScaler == 0f || this.m_hPreset.lengthNormal <= 0f)
				{
					return false;
				}
				if (this.m_fFadeOutTime > 0f && this.m_fFadeOutStart + this.m_fFadeOutTime > this.m_fFadeOutTime)
				{
					return false;
				}
				float num = this.m_fCurrentTime;
				if (this.m_bLooped && num > this.m_hPreset.lengthNormal)
				{
					num = Mathf.Repeat(num, this.m_hPreset.lengthNormal);
				}
				return num >= 0f && num <= this.m_hPreset.lengthNormal;
			}

			// Token: 0x060021C8 RID: 8648 RVA: 0x000FE1CC File Offset: 0x000FC3CC
			public bool KeepInstanceAlive()
			{
				return (this.m_fFadeOutTime <= 0f || this.m_fFadeOutStart + this.m_fFadeOutTime <= this.m_fFadeOutTime) && (this.m_bLooped || this.m_fCurrentTime < this.m_hPreset.lengthHD || this.m_fCurrentTime < this.m_hPreset.lengthNormal);
			}

			// Token: 0x04002EA7 RID: 11943
			public SGRumblePreset m_hPreset;

			// Token: 0x04002EA8 RID: 11944
			public int m_nHandle;

			// Token: 0x04002EA9 RID: 11945
			public bool m_bLooped;

			// Token: 0x04002EAA RID: 11946
			public SGGameRumble.RumbleLayerMask m_nLayerMask;

			// Token: 0x04002EAB RID: 11947
			public float m_fCurrentTime;

			// Token: 0x04002EAC RID: 11948
			public float m_fFadeOutTime = -1f;

			// Token: 0x04002EAD RID: 11949
			public float m_fFadeOutStart = -1f;

			// Token: 0x04002EAE RID: 11950
			public Vector4 m_vCurrentHDRumbleSignature = Vector4.zero;

			// Token: 0x04002EAF RID: 11951
			public Vector2 m_vCurrentNormalRumbleValue = Vector2.zero;

			// Token: 0x04002EB0 RID: 11952
			public float m_fAmplitudeHighScaler;

			// Token: 0x04002EB1 RID: 11953
			public float m_fAmplitudeLowScaler;

			// Token: 0x04002EB2 RID: 11954
			public float m_fLeftMotorScaler;

			// Token: 0x04002EB3 RID: 11955
			public float m_fRightMotorScaler;

			// Token: 0x04002EB4 RID: 11956
			public float m_fExternalScaler = 1f;
		}
	}
}
