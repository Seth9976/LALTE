using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200000E RID: 14
public class CharacterVisualMode : MonoBehaviour
{
	// Token: 0x06000064 RID: 100 RVA: 0x000035B4 File Offset: 0x000017B4
	private void SetRenderersEnabledState(bool bEnabled, List<Renderer> hRenderers)
	{
		int i = 0;
		int count = hRenderers.Count;
		while (i < count)
		{
			hRenderers[i].enabled = bEnabled;
			i++;
		}
	}

	// Token: 0x06000065 RID: 101 RVA: 0x000035E1 File Offset: 0x000017E1
	public void Initialize()
	{
		if (!this.m_bInitialized)
		{
			this.m_bInitialized = true;
			this.SetRenderersEnabledState(true, this.normalRenderers);
			this.SetRenderersEnabledState(true, this.pixelRenderers);
			this.SetRenderersEnabledState(true, this.ghostRenderers);
		}
	}

	// Token: 0x06000066 RID: 102 RVA: 0x00003619 File Offset: 0x00001819
	public void Awake()
	{
		if (!this.m_bInitialized)
		{
			this.Initialize();
		}
	}

	// Token: 0x06000067 RID: 103 RVA: 0x0000362C File Offset: 0x0000182C
	public void ApplyMode(CharacterVisualMode.Mode nMode)
	{
		switch (nMode)
		{
		case CharacterVisualMode.Mode.Hide:
			this.HideAll();
			return;
		case CharacterVisualMode.Mode.DoNotOverride:
			break;
		case CharacterVisualMode.Mode.Normal:
			this.SetRenderers(false, this.pixelRenderers);
			this.SetRenderers(false, this.ghostRenderers);
			this.SetRenderers(true, this.normalRenderers);
			return;
		case CharacterVisualMode.Mode.Pixel:
			this.SetRenderers(false, this.normalRenderers);
			this.SetRenderers(false, this.ghostRenderers);
			this.SetRenderers(true, this.pixelRenderers);
			return;
		case CharacterVisualMode.Mode.Ghost:
			this.SetRenderers(false, this.normalRenderers);
			this.SetRenderers(false, this.pixelRenderers);
			this.SetRenderers(true, this.ghostRenderers);
			break;
		default:
			return;
		}
	}

	// Token: 0x06000068 RID: 104 RVA: 0x000036D5 File Offset: 0x000018D5
	public void HideAll()
	{
		this.SetRenderers(false, this.normalRenderers);
		this.SetRenderers(false, this.pixelRenderers);
		this.SetRenderers(false, this.ghostRenderers);
	}

	// Token: 0x06000069 RID: 105 RVA: 0x00003700 File Offset: 0x00001900
	private void SetRenderers(bool bEnabled, List<Renderer> hRenderers)
	{
		int i = 0;
		int count = hRenderers.Count;
		while (i < count)
		{
			if (hRenderers[i] != null)
			{
				hRenderers[i].forceRenderingOff = !bEnabled;
			}
			i++;
		}
	}

	// Token: 0x04000058 RID: 88
	public List<Renderer> normalRenderers = new List<Renderer>();

	// Token: 0x04000059 RID: 89
	public List<Renderer> pixelRenderers = new List<Renderer>();

	// Token: 0x0400005A RID: 90
	public List<Renderer> ghostRenderers = new List<Renderer>();

	// Token: 0x0400005B RID: 91
	private bool m_bInitialized;

	// Token: 0x020001CF RID: 463
	public enum Mode
	{
		// Token: 0x04001EEE RID: 7918
		Hide = -2,
		// Token: 0x04001EEF RID: 7919
		DoNotOverride,
		// Token: 0x04001EF0 RID: 7920
		Normal,
		// Token: 0x04001EF1 RID: 7921
		Pixel,
		// Token: 0x04001EF2 RID: 7922
		Ghost
	}
}
