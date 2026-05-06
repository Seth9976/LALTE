using System;
using UnityEngine;

// Token: 0x02000087 RID: 135
[RequireComponent(typeof(Camera))]
public class InteractImageRenderer : MonoBehaviour
{
	// Token: 0x06000660 RID: 1632 RVA: 0x0002A657 File Offset: 0x00028857
	private void Awake()
	{
		this.m_nInteractLayer = LayerMask.NameToLayer("InteractUI");
		this.m_hCamera = base.GetComponent<Camera>();
		this.m_hPropertyBlock = new MaterialPropertyBlock();
		this.m_hMaterial = LevelConfig.Active.interactShared.interactImageMaterial;
	}

	// Token: 0x06000661 RID: 1633 RVA: 0x0002A690 File Offset: 0x00028890
	private void OnPreCull()
	{
		if (this.m_hMaterial == null)
		{
			return;
		}
		MaterialProperties materialProperties = InteractHandler.Instance.GetActiveDialogImage();
		if (Application.isPlaying)
		{
			MaterialProperties activeMaterialProperties = UIElement_MenuSystem.GetActiveMaterialProperties();
			if (activeMaterialProperties != null)
			{
				materialProperties = activeMaterialProperties;
			}
		}
		if (materialProperties != null)
		{
			materialProperties.ApplyToBlock(this.m_hPropertyBlock, this.m_hMaterial);
			Matrix4x4 matrix4x;
			SGHelpers.CameraUtils.GetFullscreenQuadTransform(this.m_hCamera, out matrix4x, 0.01f);
			Graphics.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMesh(), matrix4x, this.m_hMaterial, this.m_nInteractLayer, this.m_hCamera, 0, this.m_hPropertyBlock);
		}
	}

	// Token: 0x06000662 RID: 1634 RVA: 0x0002A720 File Offset: 0x00028920
	private void OnPostRender()
	{
		if (this.m_hPropertyBlock != null)
		{
			this.m_hPropertyBlock.Clear();
		}
	}

	// Token: 0x0400077D RID: 1917
	private Camera m_hCamera;

	// Token: 0x0400077E RID: 1918
	private Material m_hMaterial;

	// Token: 0x0400077F RID: 1919
	private MaterialPropertyBlock m_hPropertyBlock;

	// Token: 0x04000780 RID: 1920
	private MaterialProperties m_hCurrentMaterialProperties;

	// Token: 0x04000781 RID: 1921
	private int m_nInteractLayer;
}
