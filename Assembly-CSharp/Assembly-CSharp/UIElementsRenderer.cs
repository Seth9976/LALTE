using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000187 RID: 391
[RequireComponent(typeof(Camera))]
public class UIElementsRenderer : MonoBehaviour
{
	// Token: 0x060013A7 RID: 5031 RVA: 0x000A4791 File Offset: 0x000A2991
	public void BeginMultiEditElements()
	{
		this.m_bMultiModifyElements = true;
	}

	// Token: 0x060013A8 RID: 5032 RVA: 0x000A479A File Offset: 0x000A299A
	public Camera GetCamera()
	{
		return this.m_hCamera;
	}

	// Token: 0x060013A9 RID: 5033 RVA: 0x000A47A2 File Offset: 0x000A29A2
	public void EndMultiEditElements()
	{
		this.m_bMultiModifyElements = false;
		this.m_hUIElements.Sort(UIElementsRenderer.l_hComparer);
	}

	// Token: 0x060013AA RID: 5034 RVA: 0x000A47BB File Offset: 0x000A29BB
	public void AddElement(UIElement hElement)
	{
		this.m_hUIElements.Add(hElement);
		if (!this.m_bMultiModifyElements)
		{
			this.m_hUIElements.Sort(UIElementsRenderer.l_hComparer);
		}
	}

	// Token: 0x060013AB RID: 5035 RVA: 0x000A47E1 File Offset: 0x000A29E1
	public void AddElements(List<UIElement> hElements)
	{
		this.m_hUIElements.AddRange(hElements);
		if (!this.m_bMultiModifyElements)
		{
			this.m_hUIElements.Sort(UIElementsRenderer.l_hComparer);
		}
	}

	// Token: 0x060013AC RID: 5036 RVA: 0x000A4807 File Offset: 0x000A2A07
	public void RemoveElement(UIElement hElement)
	{
		this.m_hUIElements.Remove(hElement);
	}

	// Token: 0x060013AD RID: 5037 RVA: 0x000A4816 File Offset: 0x000A2A16
	public void SetElements(List<UIElement> hElements)
	{
		this.m_hUIElements.Clear();
		this.AddElements(hElements);
	}

	// Token: 0x060013AE RID: 5038 RVA: 0x000A482C File Offset: 0x000A2A2C
	public void RemoveElements(List<UIElement> hElements)
	{
		int i = 0;
		int count = hElements.Count;
		while (i < count)
		{
			this.m_hUIElements.Remove(hElements[i]);
			i++;
		}
	}

	// Token: 0x060013AF RID: 5039 RVA: 0x000A485F File Offset: 0x000A2A5F
	public void ClearElements()
	{
		this.m_hUIElements.Clear();
	}

	// Token: 0x060013B0 RID: 5040 RVA: 0x000A486C File Offset: 0x000A2A6C
	private void OnEnable()
	{
		if (this.m_hCamera == null)
		{
			this.m_hCamera = base.GetComponent<Camera>();
		}
		if (this.m_hCommandBufferBeforePostEffects == null)
		{
			this.m_hCommandBufferBeforePostEffects = new UIElementsRenderer.CommandBufferInfo(UIElement.RenderQueue.InViewBeforePostEffects, this);
		}
		if (this.m_hCommandBufferAfterPostEffects == null)
		{
			this.m_hCommandBufferAfterPostEffects = new UIElementsRenderer.CommandBufferInfo(UIElement.RenderQueue.InViewAfterPostEffects, this);
		}
		if (this.m_hCommandBufferOverViewBeforeTransitionPlane == null)
		{
			this.m_hCommandBufferOverViewBeforeTransitionPlane = new UIElementsRenderer.CommandBufferInfo(UIElement.RenderQueue.OverViewBeforeTransition, this);
		}
		if (this.m_hCommandBufferOverViewAfterTransitionPlane == null)
		{
			this.m_hCommandBufferOverViewAfterTransitionPlane = new UIElementsRenderer.CommandBufferInfo(UIElement.RenderQueue.OverViewAfterTransition, this);
		}
		this.AttachInViewBuffers();
		this.AttachOverViewBuffers();
	}

	// Token: 0x060013B1 RID: 5041 RVA: 0x000A48F3 File Offset: 0x000A2AF3
	public void SetCommandBufferQueues(CameraEvent nBeforeTransitionPlane, CameraEvent nAfterTransitionPlane)
	{
		this.m_nOverViewBeforeTransitionPlaneEvent = nBeforeTransitionPlane;
		this.m_nOverViewAfterTransitionPlaneEvent = nAfterTransitionPlane;
	}

	// Token: 0x060013B2 RID: 5042 RVA: 0x000A4904 File Offset: 0x000A2B04
	private void AttachInViewBuffers()
	{
		if (this.m_hCommandBufferBeforePostEffects != null)
		{
			this.m_hCamera.AddCommandBuffer(CameraEvent.AfterForwardAlpha, this.m_hCommandBufferBeforePostEffects.GetCommandBuffer());
		}
		if (this.m_hCommandBufferAfterPostEffects != null)
		{
			this.m_hCamera.AddCommandBuffer(CameraEvent.AfterImageEffects, this.m_hCommandBufferAfterPostEffects.GetCommandBuffer());
		}
	}

	// Token: 0x060013B3 RID: 5043 RVA: 0x000A4954 File Offset: 0x000A2B54
	private void DetachInViewBuffers()
	{
		if (this.m_hCommandBufferBeforePostEffects != null)
		{
			this.m_hCamera.RemoveCommandBuffer(CameraEvent.AfterForwardAlpha, this.m_hCommandBufferBeforePostEffects.GetCommandBuffer());
		}
		if (this.m_hCommandBufferAfterPostEffects != null)
		{
			this.m_hCamera.RemoveCommandBuffer(CameraEvent.AfterImageEffects, this.m_hCommandBufferAfterPostEffects.GetCommandBuffer());
		}
	}

	// Token: 0x060013B4 RID: 5044 RVA: 0x000A49A4 File Offset: 0x000A2BA4
	private void AttachOverViewBuffers()
	{
		if ((this.m_nAttachedOverViewBuffers & UIElementsRenderer.OverViewBuffer.BeforeTransition) == UIElementsRenderer.OverViewBuffer.None && this.m_hScreenCameraBeforeTransition != null)
		{
			this.m_nAttachedOverViewBuffers |= UIElementsRenderer.OverViewBuffer.BeforeTransition;
			this.m_hScreenCameraBeforeTransition.AddCommandBuffer(this.m_nOverViewBeforeTransitionPlaneEvent, this.m_hCommandBufferOverViewBeforeTransitionPlane.GetCommandBuffer());
		}
		if ((this.m_nAttachedOverViewBuffers & UIElementsRenderer.OverViewBuffer.AfterTransition) == UIElementsRenderer.OverViewBuffer.None && this.m_hScreenCameraAfterTransition != null)
		{
			this.m_nAttachedOverViewBuffers |= UIElementsRenderer.OverViewBuffer.AfterTransition;
			this.m_hScreenCameraAfterTransition.AddCommandBuffer(this.m_nOverViewAfterTransitionPlaneEvent, this.m_hCommandBufferOverViewAfterTransitionPlane.GetCommandBuffer());
		}
	}

	// Token: 0x060013B5 RID: 5045 RVA: 0x000A4A38 File Offset: 0x000A2C38
	private void DetachOverViewBuffers()
	{
		if (this.m_hScreenCameraBeforeTransition != null)
		{
			this.m_hScreenCameraBeforeTransition.RemoveCommandBuffer(this.m_nOverViewBeforeTransitionPlaneEvent, this.m_hCommandBufferOverViewBeforeTransitionPlane.GetCommandBuffer());
		}
		if (this.m_hScreenCameraAfterTransition != null)
		{
			this.m_hScreenCameraAfterTransition.RemoveCommandBuffer(this.m_nOverViewAfterTransitionPlaneEvent, this.m_hCommandBufferOverViewAfterTransitionPlane.GetCommandBuffer());
		}
		this.m_nAttachedOverViewBuffers = UIElementsRenderer.OverViewBuffer.None;
	}

	// Token: 0x060013B6 RID: 5046 RVA: 0x000A4AA0 File Offset: 0x000A2CA0
	public void AddOverViewCommandBuffers(Camera hScreenCameraBeforeTransition, Camera hScreenCameraAfterTransition)
	{
		this.DetachOverViewBuffers();
		this.m_hScreenCameraBeforeTransition = hScreenCameraBeforeTransition;
		this.m_hScreenCameraAfterTransition = hScreenCameraAfterTransition;
		this.AttachOverViewBuffers();
	}

	// Token: 0x060013B7 RID: 5047 RVA: 0x000A4ABC File Offset: 0x000A2CBC
	public UIElementsRenderer.CommandBufferInfo GetCommandBuffer(UIElement.View nParentView, UIElement.RenderQueue nRenderQueue)
	{
		if (nParentView == UIElement.View.Screen && nRenderQueue != UIElement.RenderQueue.OverViewAfterTransition)
		{
			nRenderQueue = UIElement.RenderQueue.OverViewBeforeTransition;
		}
		UIElementsRenderer.CommandBufferInfo commandBufferInfo = null;
		switch (nRenderQueue)
		{
		case UIElement.RenderQueue.InViewBeforePostEffects:
			commandBufferInfo = this.m_hCommandBufferBeforePostEffects;
			break;
		case UIElement.RenderQueue.InViewAfterPostEffects:
			commandBufferInfo = this.m_hCommandBufferAfterPostEffects;
			break;
		case UIElement.RenderQueue.OverViewBeforeTransition:
			commandBufferInfo = this.m_hCommandBufferOverViewBeforeTransitionPlane;
			break;
		case UIElement.RenderQueue.OverViewAfterTransition:
			commandBufferInfo = this.m_hCommandBufferOverViewAfterTransitionPlane;
			break;
		}
		if (commandBufferInfo == null)
		{
			commandBufferInfo = this.m_hCommandBufferAfterPostEffects;
		}
		return commandBufferInfo;
	}

	// Token: 0x060013B8 RID: 5048 RVA: 0x000A4B1A File Offset: 0x000A2D1A
	private void OnDisable()
	{
		this.DetachInViewBuffers();
		this.DetachOverViewBuffers();
	}

	// Token: 0x060013B9 RID: 5049 RVA: 0x000A4B28 File Offset: 0x000A2D28
	private void OnDestroy()
	{
		this.m_hCommandBufferBeforePostEffects.Release();
		this.m_hCommandBufferAfterPostEffects.Release();
		this.m_hCommandBufferOverViewBeforeTransitionPlane.Release();
		this.m_hCommandBufferOverViewAfterTransitionPlane.Release();
	}

	// Token: 0x060013BA RID: 5050 RVA: 0x000A4B58 File Offset: 0x000A2D58
	private void OnPreCull()
	{
		this.m_hCommandBufferAfterPostEffects.Clear();
		this.m_hCommandBufferBeforePostEffects.Clear();
		this.m_hCommandBufferOverViewAfterTransitionPlane.Clear();
		this.m_hCommandBufferOverViewBeforeTransitionPlane.Clear();
		this.m_hCommandBufferAfterPostEffects.SetupForCamera(this.m_hCamera);
		this.m_hCommandBufferBeforePostEffects.SetupForCamera(this.m_hCamera);
		if (this.m_hScreenCameraBeforeTransition != null)
		{
			this.m_hCommandBufferOverViewBeforeTransitionPlane.SetupForCamera(this.m_hScreenCameraBeforeTransition);
		}
		if (this.m_hScreenCameraAfterTransition != null)
		{
			this.m_hCommandBufferOverViewAfterTransitionPlane.SetupForCamera(this.m_hScreenCameraAfterTransition);
		}
		CommandBuffer commandBuffer = this.m_hCommandBufferBeforePostEffects.GetCommandBuffer();
		CommandBuffer commandBuffer2 = this.m_hCommandBufferAfterPostEffects.GetCommandBuffer();
		CommandBuffer commandBuffer3 = ((this.m_hScreenCameraAfterTransition != null) ? this.m_hCommandBufferOverViewAfterTransitionPlane.GetCommandBuffer() : null);
		commandBuffer.ClearRenderTarget(true, false, Color.black, 1f);
		commandBuffer2.ClearRenderTarget(true, false, Color.black, 1f);
		int num = 0;
		if (commandBuffer3 != null)
		{
			commandBuffer3.ClearRenderTarget(true, false, Color.black, 1f);
			num = commandBuffer3.sizeInBytes;
		}
		int sizeInBytes = commandBuffer.sizeInBytes;
		int sizeInBytes2 = commandBuffer2.sizeInBytes;
		UIElementsRenderer.m_hTempList.Clear();
		foreach (UIElement uielement in this.m_hUIElements)
		{
			if (uielement.IsVisible())
			{
				uielement.PreDrawUpdate();
				UIElementsRenderer.m_hTempList.Add(uielement);
			}
		}
		if (this.m_hOnPreCommandBufferFill != null)
		{
			this.m_hOnPreCommandBufferFill(UIElementsRenderer.m_hTempList);
		}
		int i = 0;
		int count = UIElementsRenderer.m_hTempList.Count;
		while (i < count)
		{
			UIElementsRenderer.m_hTempList[i].DrawInCommandBuffer(this);
			i++;
		}
		UIElementsRenderer.m_hTempList.Clear();
		if (sizeInBytes == commandBuffer.sizeInBytes)
		{
			commandBuffer.Clear();
		}
		if (sizeInBytes2 == commandBuffer2.sizeInBytes)
		{
			commandBuffer2.Clear();
		}
		if (commandBuffer3 != null && num == commandBuffer3.sizeInBytes)
		{
			commandBuffer3.Clear();
		}
	}

	// Token: 0x0400180D RID: 6157
	private Camera m_hCamera;

	// Token: 0x0400180E RID: 6158
	private List<UIElement> m_hUIElements = new List<UIElement>();

	// Token: 0x0400180F RID: 6159
	private UIElementsRenderer.CommandBufferInfo m_hCommandBufferBeforePostEffects;

	// Token: 0x04001810 RID: 6160
	private UIElementsRenderer.CommandBufferInfo m_hCommandBufferAfterPostEffects;

	// Token: 0x04001811 RID: 6161
	private Camera m_hScreenCameraBeforeTransition;

	// Token: 0x04001812 RID: 6162
	private Camera m_hScreenCameraAfterTransition;

	// Token: 0x04001813 RID: 6163
	private UIElementsRenderer.CommandBufferInfo m_hCommandBufferOverViewAfterTransitionPlane;

	// Token: 0x04001814 RID: 6164
	private UIElementsRenderer.CommandBufferInfo m_hCommandBufferOverViewBeforeTransitionPlane;

	// Token: 0x04001815 RID: 6165
	public Action<List<UIElement>> m_hOnPreCommandBufferFill;

	// Token: 0x04001816 RID: 6166
	private UIElementsRenderer.OverViewBuffer m_nAttachedOverViewBuffers;

	// Token: 0x04001817 RID: 6167
	private bool m_bMultiModifyElements;

	// Token: 0x04001818 RID: 6168
	private CameraEvent m_nOverViewBeforeTransitionPlaneEvent = CameraEvent.AfterImageEffects;

	// Token: 0x04001819 RID: 6169
	private CameraEvent m_nOverViewAfterTransitionPlaneEvent = CameraEvent.AfterEverything;

	// Token: 0x0400181A RID: 6170
	private static Comparison<UIElement> l_hComparer = new Comparison<UIElement>(UIElement.Sorter);

	// Token: 0x0400181B RID: 6171
	private static List<UIElement> m_hTempList = new List<UIElement>(32);

	// Token: 0x0200043D RID: 1085
	public class CommandBufferInfo
	{
		// Token: 0x06001FB1 RID: 8113 RVA: 0x000F5ADF File Offset: 0x000F3CDF
		public CommandBufferInfo(UIElement.RenderQueue nRenderQueue, UIElementsRenderer hUIElementsRenderer)
		{
			this.m_hCommandBuffer = new CommandBuffer();
			this.m_hCommandBuffer.name = "UI Elements: " + nRenderQueue.ToString();
			this.m_hUIElementsRenderer = hUIElementsRenderer;
		}

		// Token: 0x06001FB2 RID: 8114 RVA: 0x000F5B1B File Offset: 0x000F3D1B
		public void Release()
		{
			if (this.m_hCommandBuffer != null)
			{
				this.m_hCommandBuffer.Dispose();
				this.m_hCommandBuffer = null;
			}
		}

		// Token: 0x06001FB3 RID: 8115 RVA: 0x000F5B37 File Offset: 0x000F3D37
		public void Clear()
		{
			this.m_hCommandBuffer.Clear();
		}

		// Token: 0x06001FB4 RID: 8116 RVA: 0x000F5B44 File Offset: 0x000F3D44
		public CommandBuffer GetCommandBuffer()
		{
			return this.m_hCommandBuffer;
		}

		// Token: 0x06001FB5 RID: 8117 RVA: 0x000F5B4C File Offset: 0x000F3D4C
		public void SetViewProjectionMatrices()
		{
			this.m_hCommandBuffer.SetViewProjectionMatrices(this.m_mViewMatrix, this.m_mProjectionMatrix);
		}

		// Token: 0x06001FB6 RID: 8118 RVA: 0x000F5B65 File Offset: 0x000F3D65
		public Vector2 GetCameraPixelSize()
		{
			return this.m_vCameraPixelSize;
		}

		// Token: 0x06001FB7 RID: 8119 RVA: 0x000F5B6D File Offset: 0x000F3D6D
		public Camera GetCamera()
		{
			return this.m_hCamera;
		}

		// Token: 0x06001FB8 RID: 8120 RVA: 0x000F5B75 File Offset: 0x000F3D75
		public UIElementsRenderer GetUIElementsRenderer()
		{
			return this.m_hUIElementsRenderer;
		}

		// Token: 0x06001FB9 RID: 8121 RVA: 0x000F5B80 File Offset: 0x000F3D80
		public void SetupForCamera(Camera hCamera)
		{
			this.m_hCamera = hCamera;
			this.m_vCameraPixelSize.x = (float)this.m_hCamera.pixelWidth;
			this.m_vCameraPixelSize.y = (float)this.m_hCamera.pixelHeight;
			Vector3 zero = Vector3.zero;
			zero.x = (float)(this.m_hCamera.pixelWidth % 2) * 0.5f;
			zero.y = (float)(this.m_hCamera.pixelHeight % 2) * 0.5f;
			SGHelpers.CameraUtils.GetOrthoProjectionForUI(zero, this.m_vCameraPixelSize.y / 2f, hCamera.aspect, out this.m_mViewMatrix, out this.m_mProjectionMatrix);
			this.SetViewProjectionMatrices();
		}

		// Token: 0x04002AE3 RID: 10979
		private UIElementsRenderer m_hUIElementsRenderer;

		// Token: 0x04002AE4 RID: 10980
		private CommandBuffer m_hCommandBuffer;

		// Token: 0x04002AE5 RID: 10981
		private Matrix4x4 m_mViewMatrix;

		// Token: 0x04002AE6 RID: 10982
		private Matrix4x4 m_mProjectionMatrix;

		// Token: 0x04002AE7 RID: 10983
		private Vector2 m_vCameraPixelSize;

		// Token: 0x04002AE8 RID: 10984
		private Camera m_hCamera;
	}

	// Token: 0x0200043E RID: 1086
	private enum OverViewBuffer
	{
		// Token: 0x04002AEA RID: 10986
		None,
		// Token: 0x04002AEB RID: 10987
		BeforeTransition,
		// Token: 0x04002AEC RID: 10988
		AfterTransition
	}
}
