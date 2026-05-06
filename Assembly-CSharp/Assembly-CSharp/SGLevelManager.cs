using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000058 RID: 88
public class SGLevelManager : MonoBehaviour
{
	// Token: 0x06000387 RID: 903 RVA: 0x00016A24 File Offset: 0x00014C24
	public void InitStateFromCurrent()
	{
		this.m_nState = SGLevelManager.State.InLevel;
		this.m_sCurrentLevel = SceneManager.GetActiveScene().name;
	}

	// Token: 0x06000388 RID: 904 RVA: 0x00016A4B File Offset: 0x00014C4B
	public SGLevelManager.State GetState()
	{
		return this.m_nState;
	}

	// Token: 0x06000389 RID: 905 RVA: 0x00016A53 File Offset: 0x00014C53
	public float GetStateTime()
	{
		return this.m_fStateTime;
	}

	// Token: 0x0600038A RID: 906 RVA: 0x00016A5B File Offset: 0x00014C5B
	public void SetAllowSceneActivation(bool bValue)
	{
		this.m_bAllowSceneActivation = bValue;
	}

	// Token: 0x0600038B RID: 907 RVA: 0x00016A64 File Offset: 0x00014C64
	public float GetLoadingProgress()
	{
		if (this.m_nState == SGLevelManager.State.Loading)
		{
			return this.m_hAsyncOperation.progress;
		}
		if (this.m_nState == SGLevelManager.State.InLevel)
		{
			return 1f;
		}
		return 0f;
	}

	// Token: 0x0600038C RID: 908 RVA: 0x00016A8F File Offset: 0x00014C8F
	public bool StartLoadLevel(string sLevelName)
	{
		if (this.m_nState == SGLevelManager.State.WaitingForLoad)
		{
			this.m_sCurrentLevel = sLevelName;
			return true;
		}
		return false;
	}

	// Token: 0x0600038D RID: 909 RVA: 0x00016AA3 File Offset: 0x00014CA3
	public bool StartLoadLevel(int nLevelIndex)
	{
		if (this.m_nState == SGLevelManager.State.WaitingForLoad)
		{
			this.m_nCurrentLevelIndex = nLevelIndex;
			return true;
		}
		return false;
	}

	// Token: 0x0600038E RID: 910 RVA: 0x00016AB7 File Offset: 0x00014CB7
	public bool QueueLoadNextLevel(string sLevelName)
	{
		if (this.StartUnloadCurrentLevel())
		{
			this.m_sNextLevel = sLevelName;
			return true;
		}
		return false;
	}

	// Token: 0x0600038F RID: 911 RVA: 0x00016ACB File Offset: 0x00014CCB
	public bool QueueLoadNextLevel(int nLevelIndex)
	{
		if (this.StartUnloadCurrentLevel())
		{
			this.m_nNextLevelIndex = nLevelIndex;
			return true;
		}
		return false;
	}

	// Token: 0x06000390 RID: 912 RVA: 0x00016ADF File Offset: 0x00014CDF
	public bool StartUnloadCurrentLevel()
	{
		if (this.m_nState == SGLevelManager.State.InLevel)
		{
			this.m_hAsyncOperation = SceneManager.UnloadSceneAsync(this.m_sCurrentLevel);
			if (this.m_hAsyncOperation != null)
			{
				base.StartCoroutine(this.QueueUnloadCallbacks());
				this.SetState(SGLevelManager.State.UnloadingLevel);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000391 RID: 913 RVA: 0x00016B1A File Offset: 0x00014D1A
	private IEnumerator QueueUnloadCallbacks()
	{
		yield return new WaitForEndOfFrame();
		if (SGLevelManager.OnLevelUnloadStart != null)
		{
			SGLevelManager.OnLevelUnloadStart(this.m_sCurrentLevel);
		}
		InteractHandler.Instance.OnUnload();
		CutsceneHandler.Instance.OnUnload();
		MusicHandler.Instance.OnUnload();
		SGGameEffectHandler.Instance.OnUnload();
		SaveHandler.Instance.OnUnload();
		SGFW.GameLogic.OnUnload();
		yield return null;
		yield break;
	}

	// Token: 0x06000392 RID: 914 RVA: 0x00016B2C File Offset: 0x00014D2C
	private void Update()
	{
		this.m_fStateTime += Time.unscaledDeltaTime;
		switch (this.m_nState)
		{
		case SGLevelManager.State.WaitingForLoad:
			if (string.IsNullOrEmpty(this.m_sCurrentLevel) && this.m_nCurrentLevelIndex == -1)
			{
				return;
			}
			try
			{
				if (this.m_nCurrentLevelIndex == -1)
				{
					this.m_hAsyncOperation = SceneManager.LoadSceneAsync(this.m_sCurrentLevel, LoadSceneMode.Additive);
				}
				else
				{
					this.m_hAsyncOperation = SceneManager.LoadSceneAsync(this.m_nCurrentLevelIndex, LoadSceneMode.Additive);
					this.m_sCurrentLevel = SceneUtility.GetScenePathByBuildIndex(this.m_nCurrentLevelIndex);
				}
				if (this.m_hAsyncOperation != null)
				{
					this.m_hAsyncOperation.allowSceneActivation = false;
					this.SetState(SGLevelManager.State.Loading);
				}
				else
				{
					this.m_sCurrentLevel = string.Empty;
					this.m_nCurrentLevelIndex = -1;
				}
				return;
			}
			catch (Exception ex)
			{
				Debug.LogError(ex);
				this.m_sCurrentLevel = string.Empty;
				this.m_nCurrentLevelIndex = -1;
				return;
			}
			break;
		case SGLevelManager.State.Loading:
			break;
		case SGLevelManager.State.InLevel:
			return;
		case SGLevelManager.State.UnloadingLevel:
			if (this.m_hAsyncOperation.isDone)
			{
				this.m_hAsyncOperation = Resources.UnloadUnusedAssets();
				this.SetState(SGLevelManager.State.UnloadUnusedAssets);
				return;
			}
			return;
		case SGLevelManager.State.UnloadUnusedAssets:
			if (this.m_hAsyncOperation.isDone)
			{
				this.SetState(SGLevelManager.State.Unloaded);
				this.m_hAsyncOperation = null;
				return;
			}
			return;
		case SGLevelManager.State.Unloaded:
			this.SetState(SGLevelManager.State.WaitingForLoad);
			this.m_hAsyncOperation = null;
			this.m_sCurrentLevel = this.m_sNextLevel;
			this.m_nCurrentLevelIndex = this.m_nNextLevelIndex;
			this.m_sNextLevel = string.Empty;
			this.m_nNextLevelIndex = -1;
			return;
		default:
			return;
		}
		if (this.m_hAsyncOperation.progress >= 0.9f && this.m_bAllowSceneActivation)
		{
			this.SetState(SGLevelManager.State.InLevel);
			this.m_hAsyncOperation.allowSceneActivation = true;
			this.m_hAsyncOperation = null;
			return;
		}
	}

	// Token: 0x06000393 RID: 915 RVA: 0x00016CDC File Offset: 0x00014EDC
	private void SetState(SGLevelManager.State nState)
	{
		this.m_nState = nState;
		this.m_fStateTime = 0f;
		switch (this.m_nState)
		{
		case SGLevelManager.State.WaitingForLoad:
		case SGLevelManager.State.UnloadingLevel:
		case SGLevelManager.State.UnloadUnusedAssets:
			break;
		case SGLevelManager.State.Loading:
			if (SGLevelManager.OnLevelLoadStart != null)
			{
				SGLevelManager.OnLevelLoadStart(this.m_sCurrentLevel);
				return;
			}
			break;
		case SGLevelManager.State.InLevel:
			if (SGLevelManager.OnLevelLoaded != null)
			{
				SGLevelManager.OnLevelLoaded(this.m_sCurrentLevel);
				return;
			}
			break;
		case SGLevelManager.State.Unloaded:
			if (SGLevelManager.OnLevelUnloaded != null)
			{
				SGLevelManager.OnLevelUnloaded(this.m_sCurrentLevel);
			}
			this.m_sCurrentLevel = string.Empty;
			break;
		default:
			return;
		}
	}

	// Token: 0x04000559 RID: 1369
	public static Action<string> OnLevelLoadStart;

	// Token: 0x0400055A RID: 1370
	public static Action<string> OnLevelLoaded;

	// Token: 0x0400055B RID: 1371
	public static Action<string> OnLevelUnloadStart;

	// Token: 0x0400055C RID: 1372
	public static Action<string> OnLevelUnloaded;

	// Token: 0x0400055D RID: 1373
	private AsyncOperation m_hAsyncOperation;

	// Token: 0x0400055E RID: 1374
	private string m_sCurrentLevel = string.Empty;

	// Token: 0x0400055F RID: 1375
	private int m_nCurrentLevelIndex = -1;

	// Token: 0x04000560 RID: 1376
	private string m_sNextLevel = string.Empty;

	// Token: 0x04000561 RID: 1377
	private int m_nNextLevelIndex = -1;

	// Token: 0x04000562 RID: 1378
	private SGLevelManager.State m_nState;

	// Token: 0x04000563 RID: 1379
	private float m_fStateTime;

	// Token: 0x04000564 RID: 1380
	private bool m_bAllowSceneActivation = true;

	// Token: 0x02000238 RID: 568
	public enum State
	{
		// Token: 0x040020E0 RID: 8416
		WaitingForLoad,
		// Token: 0x040020E1 RID: 8417
		Loading,
		// Token: 0x040020E2 RID: 8418
		InLevel,
		// Token: 0x040020E3 RID: 8419
		UnloadingLevel,
		// Token: 0x040020E4 RID: 8420
		UnloadUnusedAssets,
		// Token: 0x040020E5 RID: 8421
		Unloaded
	}
}
