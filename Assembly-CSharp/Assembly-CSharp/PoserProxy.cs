using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000173 RID: 371
public class PoserProxy : MonoBehaviour
{
	// Token: 0x0600128B RID: 4747 RVA: 0x0009DFAC File Offset: 0x0009C1AC
	public void Init()
	{
		if (this.characterVisualMode != null)
		{
			this.characterVisualMode.Initialize();
		}
		for (int i = this.renderers.Count - 1; i >= 0; i--)
		{
			if (!this.renderers[i].enabled)
			{
				this.renderers.RemoveAt(i);
			}
		}
		this.m_bInitialized = true;
		this.UpdateState();
	}

	// Token: 0x0600128C RID: 4748 RVA: 0x0009E016 File Offset: 0x0009C216
	public void OnEnable()
	{
		this.m_nDesiredState = PoserProxy.EnabledState.Enabled;
		this.UpdateState();
	}

	// Token: 0x0600128D RID: 4749 RVA: 0x0009E025 File Offset: 0x0009C225
	public void OnDisable()
	{
		this.m_nDesiredState = PoserProxy.EnabledState.Disabled;
		this.UpdateState();
	}

	// Token: 0x0600128E RID: 4750 RVA: 0x0009E034 File Offset: 0x0009C234
	private void UpdateState()
	{
		if (this.m_bInitialized && this.m_nEnabledState != this.m_nDesiredState && this.poser != null)
		{
			this.m_nEnabledState = this.m_nDesiredState;
			bool flag = this.m_nEnabledState == PoserProxy.EnabledState.Enabled;
			this.animator.enabled = flag;
			int i = 0;
			int count = this.renderers.Count;
			while (i < count)
			{
				this.renderers[i].enabled = flag;
				i++;
			}
			if (this.characterController != null)
			{
				this.characterController.enabled = false;
			}
		}
	}

	// Token: 0x0400165A RID: 5722
	public Poser poser;

	// Token: 0x0400165B RID: 5723
	[HideInInspector]
	public Animator animator;

	// Token: 0x0400165C RID: 5724
	[HideInInspector]
	public CharacterVisualMode characterVisualMode;

	// Token: 0x0400165D RID: 5725
	[HideInInspector]
	public List<Renderer> renderers = new List<Renderer>();

	// Token: 0x0400165E RID: 5726
	[HideInInspector]
	public CharacterController characterController;

	// Token: 0x0400165F RID: 5727
	private PoserProxy.EnabledState m_nEnabledState;

	// Token: 0x04001660 RID: 5728
	private PoserProxy.EnabledState m_nDesiredState = PoserProxy.EnabledState.Disabled;

	// Token: 0x04001661 RID: 5729
	private bool m_bInitialized;

	// Token: 0x02000417 RID: 1047
	private enum EnabledState
	{
		// Token: 0x040029FA RID: 10746
		Unknown,
		// Token: 0x040029FB RID: 10747
		Enabled,
		// Token: 0x040029FC RID: 10748
		Disabled
	}
}
