using System;
using UnityEngine;

// Token: 0x02000032 RID: 50
public struct SGDedicatedAudioHandle
{
	// Token: 0x06000199 RID: 409 RVA: 0x0000EEAE File Offset: 0x0000D0AE
	public SGDedicatedAudioHandle(SGAudioInPlay hInstance)
	{
		this.m_hAudioInPlayInst = hInstance;
		this.m_nPlaybackUID = ((this.m_hAudioInPlayInst != null) ? this.m_hAudioInPlayInst.GetPlaybackUID() : 0U);
	}

	// Token: 0x0600019A RID: 410 RVA: 0x0000EED3 File Offset: 0x0000D0D3
	public bool HasInstance()
	{
		return this.m_hAudioInPlayInst != null && this.m_hAudioInPlayInst.GetPlaybackUID() == this.m_nPlaybackUID;
	}

	// Token: 0x0600019B RID: 411 RVA: 0x0000EEF2 File Offset: 0x0000D0F2
	public void SetAudioClip(AudioClip hClip, bool bLoop = false)
	{
		if (this.HasInstance())
		{
			this.m_hAudioInPlayInst.SetAudioClip(hClip, bLoop);
		}
	}

	// Token: 0x0600019C RID: 412 RVA: 0x0000EF0C File Offset: 0x0000D10C
	public bool GetAudioClip(out AudioClip hHandleClip, out bool bHandleLoop)
	{
		AudioClip audioClip;
		bool flag;
		if (this.HasInstance() && this.m_hAudioInPlayInst.GetAudioClip(out audioClip, out flag))
		{
			hHandleClip = audioClip;
			bHandleLoop = flag;
			return true;
		}
		hHandleClip = null;
		bHandleLoop = false;
		return false;
	}

	// Token: 0x0600019D RID: 413 RVA: 0x0000EF44 File Offset: 0x0000D144
	public void CopyAudioClipFromHandle(SGDedicatedAudioHandle hHandle)
	{
		AudioClip audioClip;
		bool flag;
		if (hHandle.GetAudioClip(out audioClip, out flag))
		{
			this.SetAudioClip(audioClip, flag);
		}
	}

	// Token: 0x0600019E RID: 414 RVA: 0x0000EF66 File Offset: 0x0000D166
	public void Play(float fFadeIn = 0f, float fPlaybackOffset = 0f, float fDelay = 0f)
	{
		if (this.HasInstance())
		{
			this.m_hAudioInPlayInst.Play(fFadeIn, fPlaybackOffset, fDelay);
		}
	}

	// Token: 0x0600019F RID: 415 RVA: 0x0000EF7E File Offset: 0x0000D17E
	public void SetDelayedFadeOut(float fFadeOut, float fDelay)
	{
		if (this.HasInstance())
		{
			this.m_hAudioInPlayInst.SetDelayedFadeOut(fFadeOut, fDelay);
		}
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x0000EF95 File Offset: 0x0000D195
	public void Stop(bool bReturnToPool = false, float fFadeOut = 0f)
	{
		if (this.HasInstance())
		{
			this.m_hAudioInPlayInst.Stop(fFadeOut, bReturnToPool);
			if (bReturnToPool)
			{
				this.m_hAudioInPlayInst = null;
				this.m_nPlaybackUID = 0U;
			}
		}
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x0000EFBD File Offset: 0x0000D1BD
	public bool IsPlaying()
	{
		return this.HasInstance() && this.m_hAudioInPlayInst.IsPlaying();
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x0000EFD4 File Offset: 0x0000D1D4
	public float GetCurrentTime()
	{
		if (!this.HasInstance())
		{
			return 0f;
		}
		return this.m_hAudioInPlayInst.GetCurrentTime();
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x0000EFEF File Offset: 0x0000D1EF
	public void SetVolume(float fVolume)
	{
		if (this.HasInstance())
		{
			this.m_hAudioInPlayInst.SetVolume(fVolume);
		}
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x0000F005 File Offset: 0x0000D205
	public void SetPitch(float fPitch)
	{
		if (this.HasInstance())
		{
			this.m_hAudioInPlayInst.SetPitch(fPitch);
		}
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x0000F01B File Offset: 0x0000D21B
	public void SetPosition(Vector3? vPosition, float fSpatialBlend = 1f)
	{
		if (this.HasInstance())
		{
			this.m_hAudioInPlayInst.SetPosition(vPosition, fSpatialBlend);
		}
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x0000F032 File Offset: 0x0000D232
	public void SetPanning(float fValue)
	{
		if (this.HasInstance())
		{
			this.m_hAudioInPlayInst.SetPanning(fValue);
		}
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x0000F048 File Offset: 0x0000D248
	public void SetReverbMix(float fValue)
	{
		if (this.HasInstance())
		{
			this.m_hAudioInPlayInst.SetReverbMix(fValue);
		}
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x0000F05E File Offset: 0x0000D25E
	public void SetCustomFalloff(AnimationCurve hFalloff, float fMinDist = 0f, float fMaxDist = 0f)
	{
		if (this.HasInstance())
		{
			this.m_hAudioInPlayInst.SetCustomFalloff(hFalloff, fMinDist, fMaxDist);
		}
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x0000F076 File Offset: 0x0000D276
	public void SetLowPass(float fValue)
	{
		if (this.HasInstance())
		{
			this.m_hAudioInPlayInst.SetLowPass(fValue);
		}
	}

	// Token: 0x0400044A RID: 1098
	private SGAudioInPlay m_hAudioInPlayInst;

	// Token: 0x0400044B RID: 1099
	private uint m_nPlaybackUID;
}
