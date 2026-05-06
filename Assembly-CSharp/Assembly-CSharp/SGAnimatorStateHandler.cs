using System;
using UnityEngine;

// Token: 0x02000044 RID: 68
public class SGAnimatorStateHandler
{
	// Token: 0x06000291 RID: 657 RVA: 0x00013940 File Offset: 0x00011B40
	public bool IsActive()
	{
		return this.m_bIsActive;
	}

	// Token: 0x06000292 RID: 658 RVA: 0x00013948 File Offset: 0x00011B48
	public static SGAnimatorStateHandler Create(Animator hAnimator, GameObject hObjectEnabledParent, Transform hInactiveParent = null)
	{
		return new SGAnimatorStateHandler(hAnimator, hObjectEnabledParent, hInactiveParent);
	}

	// Token: 0x06000293 RID: 659 RVA: 0x00013954 File Offset: 0x00011B54
	private SGAnimatorStateHandler(Animator hAnimator, GameObject hObjectEnabledParent, Transform hInactiveParent)
	{
		if (hInactiveParent == null)
		{
			this.m_hInactiveParent = SGFW.GameLogic.LevelLogic.GetManagedAnimatorsParent();
		}
		else
		{
			this.m_hInactiveParent = hInactiveParent;
		}
		this.m_bIsActive = hObjectEnabledParent.activeInHierarchy;
		this.m_hAnimator = hAnimator;
		Transform transform = hAnimator.transform;
		this.m_hActiveParent = transform.parent;
		if (!this.m_bIsActive)
		{
			this.Deactivate(true);
		}
	}

	// Token: 0x06000294 RID: 660 RVA: 0x000139C3 File Offset: 0x00011BC3
	public void Activate()
	{
		if (!this.m_bIsActive)
		{
			this.m_bIsActive = true;
			if (this.m_hAnimator != null)
			{
				this.m_hAnimator.transform.SetParent(this.m_hActiveParent, false);
				this.ActivateAnimatorAndChildren();
			}
		}
	}

	// Token: 0x06000295 RID: 661 RVA: 0x000139FF File Offset: 0x00011BFF
	public void Deactivate(bool bInitial = false)
	{
		if (this.m_bIsActive || bInitial)
		{
			this.m_bIsActive = false;
			if (this.m_hAnimator != null)
			{
				this.m_hAnimator.transform.SetParent(this.m_hInactiveParent, false);
				this.DeactivateAnimatorAndChildren();
			}
		}
	}

	// Token: 0x06000296 RID: 662 RVA: 0x00013A3D File Offset: 0x00011C3D
	public void ActivateAnimatorAndChildren()
	{
		if (this.m_hAnimator != null)
		{
			this.m_hAnimator.enabled = true;
		}
	}

	// Token: 0x06000297 RID: 663 RVA: 0x00013A59 File Offset: 0x00011C59
	public void DeactivateAnimatorAndChildren()
	{
		if (this.m_hAnimator != null)
		{
			this.m_hAnimator.enabled = false;
		}
	}

	// Token: 0x040004F0 RID: 1264
	private bool m_bIsActive;

	// Token: 0x040004F1 RID: 1265
	private Transform m_hInactiveParent;

	// Token: 0x040004F2 RID: 1266
	private Transform m_hActiveParent;

	// Token: 0x040004F3 RID: 1267
	private Animator m_hAnimator;
}
