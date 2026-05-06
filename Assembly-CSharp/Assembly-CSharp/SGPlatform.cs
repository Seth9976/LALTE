using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000040 RID: 64
public class SGPlatform : MonoBehaviour
{
	// Token: 0x17000009 RID: 9
	// (get) Token: 0x06000273 RID: 627 RVA: 0x0001348A File Offset: 0x0001168A
	public static SGPlatform Instance
	{
		get
		{
			if (SGPlatform.l_hPlatformInstance == null)
			{
				GameObject gameObject = new GameObject("sgplatform_root");
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
				SGPlatform.l_hPlatformInstance = gameObject.AddComponent<SGPlatform>();
			}
			return SGPlatform.l_hPlatformInstance;
		}
	}

	// Token: 0x06000274 RID: 628 RVA: 0x000134B8 File Offset: 0x000116B8
	public static SGPlatformServices GetPlatformServices()
	{
		return SGPlatformServices.Instance;
	}

	// Token: 0x06000275 RID: 629 RVA: 0x000134BF File Offset: 0x000116BF
	public void HandleFocusStateChange(SGPlatform.FocusChange nFocusChange)
	{
		if (this.m_hOnHandleFocusStateChange != null)
		{
			this.m_hOnHandleFocusStateChange(nFocusChange);
		}
	}

	// Token: 0x06000276 RID: 630 RVA: 0x000134D5 File Offset: 0x000116D5
	public void Awake()
	{
		this.m_hPlatformServicesInstance = SGPlatformServices.Instance;
		if (Application.isPlaying)
		{
			this.ConnectPlatformServicesCallbacks();
		}
		this.m_hPlatformSpecifics = new SGPlatform.SGPlatformSpecific();
		this.m_hPlatformSpecifics.Init();
	}

	// Token: 0x06000277 RID: 631 RVA: 0x00013508 File Offset: 0x00011708
	public SGPlatform.PauseRequestState GetPauseRequestState()
	{
		SGPlatform.PauseRequestState pauseRequestState = this.m_hPlatformSpecifics.GetPauseRequestState();
		if (this.m_hPlatformServicesInstance.IsPlatformOverlayVisible())
		{
			pauseRequestState |= SGPlatform.PauseRequestState.FocusLost;
		}
		if (!SGFW.GameInput.HasConnectedController())
		{
			pauseRequestState |= SGPlatform.PauseRequestState.NoController;
		}
		if (!Application.isFocused)
		{
			pauseRequestState |= SGPlatform.PauseRequestState.FocusLost;
		}
		if (!Application.isFocused)
		{
			pauseRequestState |= SGPlatform.PauseRequestState.FocusLost;
		}
		return pauseRequestState;
	}

	// Token: 0x06000278 RID: 632 RVA: 0x0001355C File Offset: 0x0001175C
	private void ConnectPlatformServicesCallbacks()
	{
		if (!SGPlatformServices.IsInitialized())
		{
			SGPlatformServices instance = SGPlatformServices.Instance;
			instance.OnPlatformServicesInitialized = (SGPlatformServices.OnPlatformServicesInitializedDelegate)Delegate.Combine(instance.OnPlatformServicesInitialized, new SGPlatformServices.OnPlatformServicesInitializedDelegate(this.ConnectPlatformServicesCallbacks));
			return;
		}
		SGPlatformServices.UserHandler.OnUsersChanged += this.OnUsersChanged;
	}

	// Token: 0x06000279 RID: 633 RVA: 0x000135B0 File Offset: 0x000117B0
	private void OnUsersChanged(List<SGPlatformServices.SGUserHandler.UserChange> hUserChanges)
	{
		SGUser currentUser = SGPlatformServices.UserHandler.GetCurrentUser();
		int i = 0;
		int count = hUserChanges.Count;
		while (i < count)
		{
			SGPlatformServices.SGUserHandler.UserChange.Flags nFlags = hUserChanges[i].m_nFlags;
			if (hUserChanges[i].m_hUser == currentUser)
			{
				if ((nFlags & (SGPlatformServices.SGUserHandler.UserChange.Flags)6) != SGPlatformServices.SGUserHandler.UserChange.Flags.Blank)
				{
					this.OnUserChangeNeedsHandling();
				}
				if ((nFlags & SGPlatformServices.SGUserHandler.UserChange.Flags.PickedUser) != SGPlatformServices.SGUserHandler.UserChange.Flags.Blank)
				{
					this.OnUserPicked();
				}
			}
			i++;
		}
	}

	// Token: 0x0600027A RID: 634 RVA: 0x0001360E File Offset: 0x0001180E
	private void OnUserPicked()
	{
		if (this.m_hOnUserPicked != null)
		{
			this.m_hOnUserPicked();
		}
	}

	// Token: 0x0600027B RID: 635 RVA: 0x00013623 File Offset: 0x00011823
	public void RequestMissingControllerCheck()
	{
		this.m_hPlatformSpecifics.RequestMissingControllersCheck();
	}

	// Token: 0x0600027C RID: 636 RVA: 0x00013630 File Offset: 0x00011830
	private void OnUserChangeNeedsHandling()
	{
		SGFW.GameProfile.Load();
		if (this.m_hOnProfileProgressChange != null)
		{
			this.m_hOnProfileProgressChange();
		}
		this.m_bProfileHasChanged = this.m_nUserChangeHandleMode > SGPlatform.UserChangeHandleMode.Ignore;
		this.m_bHasPendingProfileChange = false;
	}

	// Token: 0x0600027D RID: 637 RVA: 0x00013666 File Offset: 0x00011866
	public bool HasPendingProfileChange()
	{
		return this.m_bHasPendingProfileChange;
	}

	// Token: 0x0600027E RID: 638 RVA: 0x0001366E File Offset: 0x0001186E
	public bool ApplyPendingProfileChange()
	{
		if (this.m_bHasPendingProfileChange && SGFW.GameProfile.IsProfileDataAvailable())
		{
			SGFW.GameProfile.Load();
			if (this.m_hOnProfileProgressChange != null)
			{
				this.m_hOnProfileProgressChange();
			}
			this.m_bHasPendingProfileChange = false;
			return true;
		}
		return false;
	}

	// Token: 0x0600027F RID: 639 RVA: 0x000136AC File Offset: 0x000118AC
	public void OnUpdate()
	{
		this.m_hPlatformSpecifics.Update();
		this.m_hPlatformServicesInstance.Update();
		SGFW.GameInput.SetInputEnabled(!this.m_hPlatformServicesInstance.IsPlatformOverlayVisible());
	}

	// Token: 0x06000280 RID: 640 RVA: 0x000136DC File Offset: 0x000118DC
	public void OnDestroy()
	{
		this.m_hPlatformSpecifics.Destroy();
		SGPlatformServices.Instance.Destroy();
		SGPlatform.l_hPlatformInstance = null;
	}

	// Token: 0x040004E2 RID: 1250
	private static SGPlatform l_hPlatformInstance;

	// Token: 0x040004E3 RID: 1251
	private SGPlatformServices m_hPlatformServicesInstance;

	// Token: 0x040004E4 RID: 1252
	private bool m_bProfileHasChanged;

	// Token: 0x040004E5 RID: 1253
	private bool m_bHasPendingProfileChange;

	// Token: 0x040004E6 RID: 1254
	private SGPlatform.UserChangeHandleMode m_nUserChangeHandleMode;

	// Token: 0x040004E7 RID: 1255
	public Action m_hOnUserPicked;

	// Token: 0x040004E8 RID: 1256
	public Action m_hOnProfileProgressChange;

	// Token: 0x040004E9 RID: 1257
	public Action<SGPlatform.FocusChange> m_hOnHandleFocusStateChange;

	// Token: 0x040004EA RID: 1258
	private SGPlatform.SGPlatformSpecific m_hPlatformSpecifics;

	// Token: 0x02000223 RID: 547
	public enum UserChangeHandleMode
	{
		// Token: 0x04002097 RID: 8343
		Ignore
	}

	// Token: 0x02000224 RID: 548
	public enum CheckMissingControllerType
	{
		// Token: 0x04002099 RID: 8345
		Ignore,
		// Token: 0x0400209A RID: 8346
		Active
	}

	// Token: 0x02000225 RID: 549
	public enum PauseRequestState
	{
		// Token: 0x0400209C RID: 8348
		None,
		// Token: 0x0400209D RID: 8349
		NoController,
		// Token: 0x0400209E RID: 8350
		FocusLost
	}

	// Token: 0x02000226 RID: 550
	public enum FocusChange
	{
		// Token: 0x040020A0 RID: 8352
		FocusLost,
		// Token: 0x040020A1 RID: 8353
		FocusGained
	}

	// Token: 0x02000227 RID: 551
	public class SGPlatformSpecific
	{
		// Token: 0x06001B15 RID: 6933 RVA: 0x000E0CD7 File Offset: 0x000DEED7
		public virtual void Init()
		{
		}

		// Token: 0x06001B16 RID: 6934 RVA: 0x000E0CD9 File Offset: 0x000DEED9
		public virtual void Destroy()
		{
		}

		// Token: 0x06001B17 RID: 6935 RVA: 0x000E0CDB File Offset: 0x000DEEDB
		public virtual void Update()
		{
		}

		// Token: 0x06001B18 RID: 6936 RVA: 0x000E0CDD File Offset: 0x000DEEDD
		public virtual void RequestMissingControllersCheck()
		{
		}

		// Token: 0x06001B19 RID: 6937 RVA: 0x000E0CDF File Offset: 0x000DEEDF
		public virtual SGPlatform.PauseRequestState GetPauseRequestState()
		{
			return SGPlatform.PauseRequestState.None;
		}
	}
}
