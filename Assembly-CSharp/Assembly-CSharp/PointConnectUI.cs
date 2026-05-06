using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000181 RID: 385
public class PointConnectUI : UIElement
{
	// Token: 0x0600132A RID: 4906 RVA: 0x000A21C4 File Offset: 0x000A03C4
	public override void Init(SGGameUI.Category hParentCategory)
	{
		this.m_hLineMesh = new Mesh();
		this.m_hLineMesh.subMeshCount = 1;
		this.m_hLineMesh.vertices = new Vector3[]
		{
			new Vector3(0f, 0f, 0f),
			new Vector3(1f, 0f, 0f)
		};
		this.m_hLineMesh.SetIndices(new int[] { 0, 1 }, MeshTopology.Lines, 0);
		this.m_hLineMesh.UploadMeshData(true);
		base.Init(hParentCategory);
	}

	// Token: 0x0600132B RID: 4907 RVA: 0x000A2259 File Offset: 0x000A0459
	public bool HasActivePoints()
	{
		return this.m_hActivePoints != null;
	}

	// Token: 0x0600132C RID: 4908 RVA: 0x000A2264 File Offset: 0x000A0464
	public void SetActivePoints(PointConnectUI.ActivePointsData_Base hPoints)
	{
		this.m_hActivePoints = hPoints;
	}

	// Token: 0x0600132D RID: 4909 RVA: 0x000A2270 File Offset: 0x000A0470
	private void PushLine3D(CommandBuffer hCommandBuffer, Material hMaterial, Vector3 v0, Vector3 v1)
	{
		float num = Vector3.Distance(v0, v1);
		Quaternion quaternion = Quaternion.LookRotation((v1 - v0).normalized, Vector3.up) * Quaternion.Euler(0f, -90f, 0f);
		hCommandBuffer.DrawMesh(this.m_hLineMesh, Matrix4x4.TRS(v0, quaternion, Vector3.one * num), hMaterial, 0, 0);
	}

	// Token: 0x0600132E RID: 4910 RVA: 0x000A22DC File Offset: 0x000A04DC
	private bool DrawPointConnectUI(UIElementsRenderer.CommandBufferInfo hCommandBufferInfo, PointConnectUI.ActivePointsData_Base hActivePoints)
	{
		if (hActivePoints == null || this.m_hWorldPosCamera == null)
		{
			return false;
		}
		int numPoints = hActivePoints.GetNumPoints();
		if (numPoints <= 0)
		{
			return false;
		}
		CommandBuffer commandBuffer = hCommandBufferInfo.GetCommandBuffer();
		Material hLineMaterial = hActivePoints.m_hLineMaterial;
		float nearClipPlane = this.m_hWorldPosCamera.nearClipPlane;
		this.m_hWorldPosCamera.nearClipPlane = 0f;
		commandBuffer.SetViewProjectionMatrices(this.m_hWorldPosCamera.worldToCameraMatrix, this.m_hWorldPosCamera.projectionMatrix);
		this.m_hWorldPosCamera.nearClipPlane = nearClipPlane;
		List<int> connectedPoints = hActivePoints.GetConnectedPoints();
		int count = connectedPoints.Count;
		int i = 0;
		int num = count - 1;
		while (i < num)
		{
			int num2 = connectedPoints[i];
			int num3 = connectedPoints[i + 1];
			PointConnectUI.PointData pointData = hActivePoints.GetPointData(num2);
			PointConnectUI.PointData pointData2 = hActivePoints.GetPointData(num3);
			this.PushLine3D(commandBuffer, hLineMaterial, pointData.m_vPosition, pointData2.m_vPosition);
			i++;
		}
		if (hActivePoints.m_bShowLastPointToCursorLine && count > 0)
		{
			PointConnectUI.PointData pointData3 = hActivePoints.GetPointData(connectedPoints[count - 1]);
			this.PushLine3D(commandBuffer, hLineMaterial, pointData3.m_vPosition, hActivePoints.m_vCursorWorldPos);
		}
		hCommandBufferInfo.SetViewProjectionMatrices();
		Vector2 cameraPixelSize = hCommandBufferInfo.GetCameraPixelSize();
		UIElement.ViewResolutionInfo viewResolutionInfo = UIElement.l_hViewResolutionInfoRaw[(int)base.GetParentView()];
		Mesh hConnectedPointMesh = hActivePoints.m_hConnectedPointMesh;
		Mesh hUnconnectedPointMesh = hActivePoints.m_hUnconnectedPointMesh;
		if (hActivePoints.m_bShowCursor && hActivePoints.m_hCursorMesh != null)
		{
			MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			Vector3 vector;
			if (PointConnectUI.GetRenderPosition(hActivePoints.m_vCursorWorldPos, this.m_hWorldPosCamera, cameraPixelSize, out vector))
			{
				Vector3 vector2 = Vector3.one * (hActivePoints.m_fCursorSize * viewResolutionInfo.m_fResolutionScaler);
				shared.SetFloat(SGShaderParam.AlphaScaler, hActivePoints.m_fCursorAlpha);
				commandBuffer.DrawMesh(hActivePoints.m_hCursorMesh, Matrix4x4.TRS(vector, hActivePoints.m_qCursorUIRotation, vector2), hLineMaterial, 0, 0, shared);
			}
		}
		if (hActivePoints.m_bShowPoints && (hConnectedPointMesh != null || hUnconnectedPointMesh != null))
		{
			MaterialPropertyBlock shared2 = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			for (int j = 0; j < numPoints; j++)
			{
				PointConnectUI.PointData pointData4 = hActivePoints.GetPointData(j);
				Mesh mesh = (hActivePoints.IsPointConnected(j) ? hConnectedPointMesh : hUnconnectedPointMesh);
				Vector3 vector3;
				if (!(mesh == null) && PointConnectUI.GetRenderPosition(pointData4.m_vPosition, this.m_hWorldPosCamera, cameraPixelSize, out vector3))
				{
					Quaternion quaternion = (pointData4.m_bHasRotation ? pointData4.m_qRotation : Quaternion.identity);
					Vector3 vector4 = Vector3.one * (pointData4.m_fScale * viewResolutionInfo.m_fResolutionScaler);
					shared2.SetFloat(SGShaderParam.AlphaScaler, pointData4.m_fAlpha);
					commandBuffer.DrawMesh(mesh, Matrix4x4.TRS(vector3, quaternion, vector4), hLineMaterial, 0, 0, shared2);
				}
			}
		}
		return true;
	}

	// Token: 0x0600132F RID: 4911 RVA: 0x000A2584 File Offset: 0x000A0784
	private static bool GetRenderPosition(Vector3 vWorldPos, Camera hCamera, Vector2 vCameraPixelSize, out Vector3 vRenderPosition)
	{
		vRenderPosition = hCamera.WorldToScreenPoint(vWorldPos);
		if (vRenderPosition.z < 0f)
		{
			return false;
		}
		vRenderPosition.x -= vCameraPixelSize.x * 0.5f;
		vRenderPosition.y -= vCameraPixelSize.y * 0.5f;
		vRenderPosition.z = 1f;
		return true;
	}

	// Token: 0x06001330 RID: 4912 RVA: 0x000A25E5 File Offset: 0x000A07E5
	protected override void DrawInCommandBuffer_Internal(UIElementsRenderer.CommandBufferInfo hCommandBufferInfo)
	{
		if (this.DrawPointConnectUI(hCommandBufferInfo, this.m_hActivePoints))
		{
			hCommandBufferInfo.SetViewProjectionMatrices();
		}
	}

	// Token: 0x04001797 RID: 6039
	private Mesh m_hLineMesh;

	// Token: 0x04001798 RID: 6040
	private PointConnectUI.ActivePointsData_Base m_hActivePoints;

	// Token: 0x0200042F RID: 1071
	public struct PointData
	{
		// Token: 0x04002A7B RID: 10875
		public Vector3 m_vPosition;

		// Token: 0x04002A7C RID: 10876
		public Quaternion m_qRotation;

		// Token: 0x04002A7D RID: 10877
		public float m_fAlpha;

		// Token: 0x04002A7E RID: 10878
		public float m_fScale;

		// Token: 0x04002A7F RID: 10879
		public bool m_bHasRotation;
	}

	// Token: 0x02000430 RID: 1072
	public abstract class ActivePointsData_Base
	{
		// Token: 0x06001F97 RID: 8087
		public abstract int GetNumPoints();

		// Token: 0x06001F98 RID: 8088
		public abstract PointConnectUI.PointData GetPointData(int nIndex);

		// Token: 0x06001F99 RID: 8089 RVA: 0x000F53A0 File Offset: 0x000F35A0
		public List<int> GetConnectedPoints()
		{
			return this.m_hConnectedIndices;
		}

		// Token: 0x06001F9A RID: 8090 RVA: 0x000F53A8 File Offset: 0x000F35A8
		public void ConnectPoints(int nIndexA, int nIndexB)
		{
			if (this.ArePointsConnected(nIndexA, nIndexB))
			{
				return;
			}
			this.m_hConnectedIndices.Add(nIndexA);
			this.m_hConnectedIndices.Add(nIndexB);
		}

		// Token: 0x06001F9B RID: 8091 RVA: 0x000F53CD File Offset: 0x000F35CD
		public bool IsPointConnected(int nIndex)
		{
			return this.GetConnectedPoints().IndexOf(nIndex) != -1;
		}

		// Token: 0x06001F9C RID: 8092 RVA: 0x000F53E4 File Offset: 0x000F35E4
		public bool ArePointsConnected(int nIndexA, int nIndexB)
		{
			int i = 0;
			int num = this.m_hConnectedIndices.Count - 1;
			while (i < num)
			{
				int num2 = this.m_hConnectedIndices[i];
				int num3 = this.m_hConnectedIndices[i + 1];
				if (num2 == nIndexA && num3 == nIndexB)
				{
					return true;
				}
				if (num2 == nIndexB && num3 == nIndexA)
				{
					return true;
				}
				i++;
			}
			return false;
		}

		// Token: 0x04002A80 RID: 10880
		public Mesh m_hConnectedPointMesh;

		// Token: 0x04002A81 RID: 10881
		public Mesh m_hUnconnectedPointMesh;

		// Token: 0x04002A82 RID: 10882
		public Mesh m_hCursorMesh;

		// Token: 0x04002A83 RID: 10883
		public float m_fCursorSize = 16f;

		// Token: 0x04002A84 RID: 10884
		public float m_fCursorAlpha = 1f;

		// Token: 0x04002A85 RID: 10885
		public Vector3 m_vCursorWorldPos;

		// Token: 0x04002A86 RID: 10886
		public Quaternion m_qCursorUIRotation = Quaternion.identity;

		// Token: 0x04002A87 RID: 10887
		public Material m_hLineMaterial;

		// Token: 0x04002A88 RID: 10888
		public bool m_bShowLastPointToCursorLine = true;

		// Token: 0x04002A89 RID: 10889
		public bool m_bShowCursor = true;

		// Token: 0x04002A8A RID: 10890
		public bool m_bShowPoints = true;

		// Token: 0x04002A8B RID: 10891
		protected List<int> m_hConnectedIndices = new List<int>(8);
	}
}
