using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020000A8 RID: 168
public class SGSilhouetteRendererWithRoomSupport : MonoBehaviour
{
	// Token: 0x0600077D RID: 1917 RVA: 0x0002E734 File Offset: 0x0002C934
	private void AddAffectedRenderer(Renderer hRenderer, int nSubMeshIndex)
	{
		if (hRenderer == null)
		{
			return;
		}
		Material[] sharedMaterials = hRenderer.sharedMaterials;
		int num = 0;
		int num2 = sharedMaterials.Length;
		if (nSubMeshIndex != -1)
		{
			num = nSubMeshIndex;
			num2 = nSubMeshIndex + 1;
		}
		for (int i = num; i < num2; i++)
		{
			Material material = sharedMaterials[i];
			if (material.HasProperty("_Stencil") && material.GetFloat("_Stencil") != 1f)
			{
				Material material2;
				if (!this.m_hInstanciatedMaterials.TryGetValue(material, out material2))
				{
					material2 = global::UnityEngine.Object.Instantiate<Material>(material);
					material2.SetFloat("_Stencil", 1f);
					this.m_hInstanciatedMaterials.Add(material, material2);
				}
				sharedMaterials[i] = material2;
			}
		}
		hRenderer.sharedMaterials = sharedMaterials;
		SGSilhouetteRendererWithRoomSupport.AdditionalRenderer additionalRenderer = new SGSilhouetteRendererWithRoomSupport.AdditionalRenderer();
		additionalRenderer.renderer = hRenderer;
		additionalRenderer.subMeshIndex = nSubMeshIndex;
		additionalRenderer.m_nSubMeshCount = sharedMaterials.Length;
		this.m_hAffectedRenderers.Add(additionalRenderer);
		this.SetAlwaysAnimate(hRenderer as SkinnedMeshRenderer);
	}

	// Token: 0x0600077E RID: 1918 RVA: 0x0002E818 File Offset: 0x0002CA18
	private void SetAlwaysAnimate(SkinnedMeshRenderer hSkinnedMeshRenderer)
	{
		if (hSkinnedMeshRenderer == null)
		{
			return;
		}
		hSkinnedMeshRenderer.updateWhenOffscreen = true;
		Animator componentInParent;
		if (!hSkinnedMeshRenderer.TryGetComponent<Animator>(out componentInParent))
		{
			componentInParent = hSkinnedMeshRenderer.GetComponentInParent<Animator>();
		}
		if (componentInParent != null)
		{
			componentInParent.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		}
	}

	// Token: 0x0600077F RID: 1919 RVA: 0x0002E858 File Offset: 0x0002CA58
	private void OnEnable()
	{
		Camera.onPreRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPreRender, new Camera.CameraCallback(this.PreRenderAddCommandBuffer));
		Camera.onPostRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPostRender, new Camera.CameraCallback(this.PostRenderRemoveCommandBuffer));
	}

	// Token: 0x06000780 RID: 1920 RVA: 0x0002E8A8 File Offset: 0x0002CAA8
	private void OnDisable()
	{
		Camera.onPostRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPostRender, new Camera.CameraCallback(this.PostRenderRemoveCommandBuffer));
		Camera.onPreRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPreRender, new Camera.CameraCallback(this.PreRenderAddCommandBuffer));
	}

	// Token: 0x06000781 RID: 1921 RVA: 0x0002E8F8 File Offset: 0x0002CAF8
	private void PreRenderAddCommandBuffer(Camera hCamera)
	{
		if (hCamera.CompareTag("GameViewCamera"))
		{
			return;
		}
		if (SGSilhouetteRendererWithRoomSupport.l_bIgnoreCamera)
		{
			return;
		}
		if ((hCamera.cullingMask & (1 << base.gameObject.layer)) != 0)
		{
			this.SetupCommandBufferFromCamera(hCamera);
			hCamera.AddCommandBuffer(this.m_nCameraEvent, this.m_hCommandBuffer);
			this.m_bHasAddedCommandBuffer = true;
		}
	}

	// Token: 0x06000782 RID: 1922 RVA: 0x0002E954 File Offset: 0x0002CB54
	private void PostRenderRemoveCommandBuffer(Camera hCamera)
	{
		if (hCamera.CompareTag("GameViewCamera"))
		{
			return;
		}
		if (this.m_bHasAddedCommandBuffer)
		{
			hCamera.RemoveCommandBuffer(this.m_nCameraEvent, this.m_hCommandBuffer);
			this.m_bHasAddedCommandBuffer = false;
		}
	}

	// Token: 0x06000783 RID: 1923 RVA: 0x0002E988 File Offset: 0x0002CB88
	private void Awake()
	{
		this.m_hCommandBuffer = new CommandBuffer();
		this.m_hCommandBuffer.name = "Silhouette Renderer";
		this.m_hParentLorelei = base.GetComponentInParent<Lorelei>();
		Renderer renderer;
		if (base.TryGetComponent<Renderer>(out renderer))
		{
			this.AddAffectedRenderer(renderer, -1);
		}
		foreach (SGSilhouetteRendererWithRoomSupport.AdditionalRenderer additionalRenderer in this.additionalRenderers)
		{
			this.AddAffectedRenderer(additionalRenderer.renderer, additionalRenderer.m_nSubMeshCount);
		}
		if (this.material == null)
		{
			this.material = new Material(Shader.Find("SGShaders/SilhouetteRenderer"));
		}
	}

	// Token: 0x06000784 RID: 1924 RVA: 0x0002EA44 File Offset: 0x0002CC44
	private void OnDestroy()
	{
		this.m_hCommandBuffer.Dispose();
		foreach (KeyValuePair<Material, Material> keyValuePair in this.m_hInstanciatedMaterials)
		{
			global::UnityEngine.Object.Destroy(keyValuePair.Value);
		}
		this.m_hInstanciatedMaterials.Clear();
	}

	// Token: 0x06000785 RID: 1925 RVA: 0x0002EAB4 File Offset: 0x0002CCB4
	private void LateUpdate()
	{
		RoomParent roomParent = LevelConfig.Active.GetRoomParentFromPlayPosition(base.transform.position);
		if (roomParent == null && this.m_hParentLorelei != null)
		{
			roomParent = this.m_hParentLorelei.GetCurrentRoom();
		}
		if (roomParent != null)
		{
			this.m_hRoomParent = roomParent;
		}
	}

	// Token: 0x06000786 RID: 1926 RVA: 0x0002EB08 File Offset: 0x0002CD08
	private void SetupCommandBufferFromCamera(Camera hCamera)
	{
		this.m_hCommandBuffer.Clear();
		Transform transform = hCamera.transform;
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		if (levelLogic != null)
		{
			Vector3 position = base.transform.position;
			RoomParent roomParent = levelLogic.FindRoomParentForCamera(hCamera);
			if (roomParent != null)
			{
				this.m_hLastValidCameraRoomParent[hCamera] = roomParent;
			}
			else
			{
				this.m_hLastValidCameraRoomParent.TryGetValue(hCamera, out roomParent);
			}
			Vector3 vector = Vector3.zero;
			if (this.m_hRoomParent != null && roomParent != null)
			{
				Vector3 vector2 = RoomParent.RemapPositionBetweenSpaces(position, this.m_hRoomParent, roomParent);
				vector = position - vector2;
			}
			this.SetupCommandBuffer(hCamera, transform, this.m_hCommandBuffer, vector);
		}
	}

	// Token: 0x06000787 RID: 1927 RVA: 0x0002EBBC File Offset: 0x0002CDBC
	private static void AddRendererToCommandBuffer(CommandBuffer hCommandBuffer, Renderer hRenderer, int nSubmeshCount, Material hMaterial)
	{
		for (int i = 0; i < nSubmeshCount; i++)
		{
			hCommandBuffer.DrawRenderer(hRenderer, hMaterial, i);
		}
	}

	// Token: 0x06000788 RID: 1928 RVA: 0x0002EBE0 File Offset: 0x0002CDE0
	private static void AddAdditionalRendererToCommandBuffer(CommandBuffer hCommandBuffer, SGSilhouetteRendererWithRoomSupport.AdditionalRenderer hAdditionalRenderer, Material hMaterial)
	{
		if (hAdditionalRenderer.renderer == null)
		{
			return;
		}
		if (hAdditionalRenderer.subMeshIndex == -1)
		{
			SGSilhouetteRendererWithRoomSupport.AddRendererToCommandBuffer(hCommandBuffer, hAdditionalRenderer.renderer, hAdditionalRenderer.m_nSubMeshCount, hMaterial);
			return;
		}
		hCommandBuffer.DrawRenderer(hAdditionalRenderer.renderer, hMaterial, hAdditionalRenderer.subMeshIndex);
	}

	// Token: 0x06000789 RID: 1929 RVA: 0x0002EC2C File Offset: 0x0002CE2C
	private void SetupCommandBuffer(Camera hCamera, Transform hCameraTransform, CommandBuffer hCommandBuffer, Vector3 vCameraOffset)
	{
		if (hCameraTransform == null)
		{
			return;
		}
		bool flag = vCameraOffset.magnitude > 0.01f;
		Vector3 vector = hCameraTransform.position + vCameraOffset;
		Matrix4x4 matrix4x = Matrix4x4.LookAt(vector, vector + hCameraTransform.forward, hCameraTransform.up);
		Matrix4x4 matrix4x2 = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(1f, 1f, -1f)) * matrix4x.inverse;
		hCommandBuffer.SetViewMatrix(matrix4x2);
		if (this.inOtherRoom && flag && this.otherRoomMaterial != null)
		{
			int i = 0;
			int count = this.m_hAffectedRenderers.Count;
			while (i < count)
			{
				SGSilhouetteRendererWithRoomSupport.AddAdditionalRendererToCommandBuffer(hCommandBuffer, this.m_hAffectedRenderers[i], this.otherRoomMaterial);
				i++;
			}
		}
		if (flag ? this.behindObjectsInOtherRoom : this.behindObjectsInCameraRoom)
		{
			int j = 0;
			int count2 = this.m_hAffectedRenderers.Count;
			while (j < count2)
			{
				SGSilhouetteRendererWithRoomSupport.AddAdditionalRendererToCommandBuffer(hCommandBuffer, this.m_hAffectedRenderers[j], this.material);
				j++;
			}
		}
		hCommandBuffer.SetViewMatrix(hCamera.worldToCameraMatrix);
	}

	// Token: 0x04000852 RID: 2130
	private CommandBuffer m_hCommandBuffer;

	// Token: 0x04000853 RID: 2131
	private Lorelei m_hParentLorelei;

	// Token: 0x04000854 RID: 2132
	public Material material;

	// Token: 0x04000855 RID: 2133
	public Material otherRoomMaterial;

	// Token: 0x04000856 RID: 2134
	public List<SGSilhouetteRendererWithRoomSupport.AdditionalRenderer> additionalRenderers = new List<SGSilhouetteRendererWithRoomSupport.AdditionalRenderer>();

	// Token: 0x04000857 RID: 2135
	[Header("Mode")]
	public bool behindObjectsInCameraRoom = true;

	// Token: 0x04000858 RID: 2136
	public bool behindObjectsInOtherRoom = true;

	// Token: 0x04000859 RID: 2137
	public bool inOtherRoom = true;

	// Token: 0x0400085A RID: 2138
	private List<SGSilhouetteRendererWithRoomSupport.AdditionalRenderer> m_hAffectedRenderers = new List<SGSilhouetteRendererWithRoomSupport.AdditionalRenderer>();

	// Token: 0x0400085B RID: 2139
	private Dictionary<Material, Material> m_hInstanciatedMaterials = new Dictionary<Material, Material>();

	// Token: 0x0400085C RID: 2140
	private CameraEvent m_nCameraEvent = CameraEvent.AfterForwardOpaque;

	// Token: 0x0400085D RID: 2141
	private RoomParent m_hRoomParent;

	// Token: 0x0400085E RID: 2142
	private Dictionary<Camera, RoomParent> m_hLastValidCameraRoomParent = new Dictionary<Camera, RoomParent>(8);

	// Token: 0x0400085F RID: 2143
	private bool m_bHasAddedCommandBuffer;

	// Token: 0x04000860 RID: 2144
	public static bool l_bIgnoreCamera;

	// Token: 0x0200029C RID: 668
	[Serializable]
	public class AdditionalRenderer
	{
		// Token: 0x0400232A RID: 9002
		public Renderer renderer;

		// Token: 0x0400232B RID: 9003
		public int subMeshIndex = -1;

		// Token: 0x0400232C RID: 9004
		[NonSerialized]
		public int m_nSubMeshCount;
	}
}
