using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000169 RID: 361
[ExecuteInEditMode]
public class DocumentAssetRenderer : MonoBehaviour
{
	// Token: 0x0600119D RID: 4509 RVA: 0x00090D95 File Offset: 0x0008EF95
	public void Awake()
	{
		this.m_hRendererInternal.documentAsset = this.documentAsset;
	}

	// Token: 0x0600119E RID: 4510 RVA: 0x00090DA8 File Offset: 0x0008EFA8
	public static void GlobalOnPreLanguageChange()
	{
		int i = 0;
		int count = DocumentAssetRenderer.l_hActiveRenderers.Count;
		while (i < count)
		{
			DocumentAssetRenderer.l_hActiveRenderers[i].OnPreLanguageChange();
			i++;
		}
	}

	// Token: 0x0600119F RID: 4511 RVA: 0x00090DDC File Offset: 0x0008EFDC
	private void OnPreLanguageChange()
	{
		if (this.documentAsset != null)
		{
			this.m_hRendererInternal.Refresh(base.transform);
		}
	}

	// Token: 0x060011A0 RID: 4512 RVA: 0x00090E00 File Offset: 0x0008F000
	private void OnEnable()
	{
		DocumentAssetRenderer.l_hActiveRenderers.Add(this);
		if (DocumentAssetRenderer.l_hActiveRenderers.Count == 1)
		{
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(DocumentAssetRenderer.Global_OnPreCull));
		}
		this.m_hRendererInternal.documentAsset = this.documentAsset;
	}

	// Token: 0x060011A1 RID: 4513 RVA: 0x00090E58 File Offset: 0x0008F058
	private void OnDisable()
	{
		this.m_hRendererInternal.documentAsset = null;
		this.m_hRendererInternal.Refresh(base.transform);
		DocumentAssetRenderer.l_hActiveRenderers.Remove(this);
		if (DocumentAssetRenderer.l_hActiveRenderers.Count == 0)
		{
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(DocumentAssetRenderer.Global_OnPreCull));
		}
	}

	// Token: 0x060011A2 RID: 4514 RVA: 0x00090EBC File Offset: 0x0008F0BC
	public static void Global_OnPreCull(Camera hCamera)
	{
		if (hCamera.CompareTag("GameViewCamera"))
		{
			return;
		}
		GeometryUtility.CalculateFrustumPlanes(hCamera, DocumentAssetRenderer.l_hCameraPlanes);
		Bounds bounds = default(Bounds);
		int i = 0;
		int count = DocumentAssetRenderer.l_hActiveRenderers.Count;
		while (i < count)
		{
			DocumentAssetRenderer documentAssetRenderer = DocumentAssetRenderer.l_hActiveRenderers[i];
			DocumentAssetRenderer_Internal hRendererInternal = documentAssetRenderer.m_hRendererInternal;
			if (((1 << documentAssetRenderer.gameObject.layer) & hCamera.cullingMask) != 0)
			{
				Transform transform = documentAssetRenderer.transform;
				hRendererInternal.RecalculateBounds();
				bounds.size = transform.TransformVector(hRendererInternal.m_bounds.size);
				bounds.center = transform.transform.TransformPoint(hRendererInternal.m_bounds.center);
				if (GeometryUtility.TestPlanesAABB(DocumentAssetRenderer.l_hCameraPlanes, bounds))
				{
					hRendererInternal.documentAsset = documentAssetRenderer.documentAsset;
					hRendererInternal.Refresh(documentAssetRenderer.transform);
					hRendererInternal.Draw(hCamera, transform, documentAssetRenderer.gameObject.layer);
				}
			}
			i++;
		}
	}

	// Token: 0x060011A3 RID: 4515 RVA: 0x00090FBB File Offset: 0x0008F1BB
	public void SetAlphaScaler(float fAlphaScaler)
	{
		this.m_hRendererInternal.SetAlphaScaler(fAlphaScaler);
	}

	// Token: 0x060011A4 RID: 4516 RVA: 0x00090FC9 File Offset: 0x0008F1C9
	public void SetEmissiveColors(Color cEmissiveColor, Color cEmissiveColor2)
	{
		this.m_hRendererInternal.SetEmissiveColors(cEmissiveColor, cEmissiveColor2);
	}

	// Token: 0x060011A5 RID: 4517 RVA: 0x00090FD8 File Offset: 0x0008F1D8
	public void OnDestroy()
	{
		this.m_hRendererInternal.Destroy();
	}

	// Token: 0x0400147C RID: 5244
	[InlineEditableScriptableObject]
	public DocumentAsset documentAsset;

	// Token: 0x0400147D RID: 5245
	private static List<DocumentAssetRenderer> l_hActiveRenderers = new List<DocumentAssetRenderer>();

	// Token: 0x0400147E RID: 5246
	private DocumentAssetRenderer_Internal m_hRendererInternal = new DocumentAssetRenderer_Internal();

	// Token: 0x0400147F RID: 5247
	private static Plane[] l_hCameraPlanes = new Plane[6];
}
