using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000F0 RID: 240
public class CutsceneObjectScript : MonoBehaviour
{
	// Token: 0x06000BB8 RID: 3000 RVA: 0x00054A44 File Offset: 0x00052C44
	public void ResetRenderers()
	{
		List<Renderer> l_hRendererList = SGHelpers.SharedLists.l_hRendererList;
		int i = 0;
		int count = this.renderers.Count;
		while (i < count)
		{
			Renderer renderer = this.renderers[i].renderer;
			if (renderer != null)
			{
				l_hRendererList.Add(renderer);
			}
			i++;
		}
		this.GetVisualModeRenderers(CharacterVisualMode.Mode.Normal, l_hRendererList);
		this.GetVisualModeRenderers(CharacterVisualMode.Mode.Ghost, l_hRendererList);
		this.GetVisualModeRenderers(CharacterVisualMode.Mode.Pixel, l_hRendererList);
		CutsceneObjectScript.ClearRenderers(l_hRendererList);
		l_hRendererList.Clear();
	}

	// Token: 0x06000BB9 RID: 3001 RVA: 0x00054AB8 File Offset: 0x00052CB8
	private static void ClearRenderers(List<Renderer> hRenderers)
	{
		int i = 0;
		int count = hRenderers.Count;
		while (i < count)
		{
			Renderer renderer = hRenderers[i];
			if (renderer != null)
			{
				int j = 0;
				int num = renderer.Ext_GetNumSharedMaterials();
				while (j < num)
				{
					renderer.SetPropertyBlock(null, j);
					RendererMaterialProperties rendererMaterialProperties;
					if (j == 0 && renderer.TryGetComponent<RendererMaterialProperties>(out rendererMaterialProperties))
					{
						rendererMaterialProperties.ApplyProperties();
					}
					j++;
				}
			}
			i++;
		}
	}

	// Token: 0x06000BBA RID: 3002 RVA: 0x00054B1C File Offset: 0x00052D1C
	public int IndexOfTransform(string sName)
	{
		int i = 0;
		int count = this.transforms.Count;
		while (i < count)
		{
			if (this.transforms[i].name == sName)
			{
				return i;
			}
			i++;
		}
		return -1;
	}

	// Token: 0x06000BBB RID: 3003 RVA: 0x00054B60 File Offset: 0x00052D60
	public int IndexOfRenderer(string sName)
	{
		int i = 0;
		int count = this.renderers.Count;
		while (i < count)
		{
			if (this.renderers[i].name == sName)
			{
				return i;
			}
			i++;
		}
		return -1;
	}

	// Token: 0x06000BBC RID: 3004 RVA: 0x00054BA4 File Offset: 0x00052DA4
	public bool FindTransformByName(string sName, out Transform hTransform)
	{
		hTransform = null;
		int i = 0;
		int count = this.transforms.Count;
		while (i < count)
		{
			CutsceneObjectScript.TransformReference transformReference = this.transforms[i];
			if (transformReference.name == sName)
			{
				hTransform = transformReference.reference;
				break;
			}
			i++;
		}
		return hTransform != null;
	}

	// Token: 0x06000BBD RID: 3005 RVA: 0x00054BFC File Offset: 0x00052DFC
	public bool FindRendererByName(string sName, out Renderer hRenderer)
	{
		hRenderer = null;
		int i = 0;
		int count = this.renderers.Count;
		while (i < count)
		{
			CutsceneObjectScript.RendererReference rendererReference = this.renderers[i];
			if (rendererReference.name == sName)
			{
				hRenderer = rendererReference.renderer;
				break;
			}
			i++;
		}
		return hRenderer != null;
	}

	// Token: 0x06000BBE RID: 3006 RVA: 0x00054C51 File Offset: 0x00052E51
	public CharacterVisualMode GetCharacterVisualModeComponent()
	{
		if (this.m_hCachedVisualModeComponent == null)
		{
			this.m_hCachedVisualModeComponent = base.GetComponentInChildren<CharacterVisualMode>();
		}
		return this.m_hCachedVisualModeComponent;
	}

	// Token: 0x06000BBF RID: 3007 RVA: 0x00054C74 File Offset: 0x00052E74
	public void ApplyVisualMode(CharacterVisualMode.Mode nMode)
	{
		CharacterVisualMode characterVisualModeComponent = this.GetCharacterVisualModeComponent();
		if (characterVisualModeComponent != null)
		{
			if (nMode == CharacterVisualMode.Mode.DoNotOverride)
			{
				nMode = CharacterVisualMode.Mode.Normal;
			}
			if (this.m_nLastMode == nMode)
			{
				return;
			}
			characterVisualModeComponent.ApplyMode(nMode);
		}
	}

	// Token: 0x06000BC0 RID: 3008 RVA: 0x00054CAC File Offset: 0x00052EAC
	public void GetVisualModeRenderers(CharacterVisualMode.Mode nMode, List<Renderer> hRenderers)
	{
		CharacterVisualMode characterVisualModeComponent = this.GetCharacterVisualModeComponent();
		if (characterVisualModeComponent != null)
		{
			switch (nMode)
			{
			case CharacterVisualMode.Mode.Normal:
				hRenderers.AddRange(characterVisualModeComponent.normalRenderers);
				return;
			case CharacterVisualMode.Mode.Pixel:
				hRenderers.AddRange(characterVisualModeComponent.pixelRenderers);
				return;
			case CharacterVisualMode.Mode.Ghost:
				hRenderers.AddRange(characterVisualModeComponent.ghostRenderers);
				break;
			default:
				return;
			}
		}
	}

	// Token: 0x04000CD4 RID: 3284
	[Header("Transforms DO NOT RENAME")]
	public List<CutsceneObjectScript.TransformReference> transforms = new List<CutsceneObjectScript.TransformReference>();

	// Token: 0x04000CD5 RID: 3285
	[Header("Renderers DO NOT RENAME")]
	public List<CutsceneObjectScript.RendererReference> renderers = new List<CutsceneObjectScript.RendererReference>();

	// Token: 0x04000CD6 RID: 3286
	private CharacterVisualMode m_hCachedVisualModeComponent;

	// Token: 0x04000CD7 RID: 3287
	private CharacterVisualMode.Mode m_nLastMode = CharacterVisualMode.Mode.DoNotOverride;

	// Token: 0x02000316 RID: 790
	[Serializable]
	public class TransformReference
	{
		// Token: 0x04002578 RID: 9592
		public string name;

		// Token: 0x04002579 RID: 9593
		public Transform reference;
	}

	// Token: 0x02000317 RID: 791
	[Serializable]
	public class RendererReference
	{
		// Token: 0x0400257A RID: 9594
		public string name;

		// Token: 0x0400257B RID: 9595
		public Renderer renderer;
	}
}
