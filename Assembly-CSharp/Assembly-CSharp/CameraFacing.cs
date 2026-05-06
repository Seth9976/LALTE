using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

// Token: 0x02000080 RID: 128
public class CameraFacing : MonoBehaviour
{
	// Token: 0x06000604 RID: 1540 RVA: 0x000280A4 File Offset: 0x000262A4
	public void Init()
	{
		this.m_hTransform = base.transform;
		this.m_nGameObjectLayerMask = 1 << base.gameObject.layer;
		this.m_qInitialRotation = this.m_hTransform.localRotation;
		this.m_hMoveOnBeatScript = base.GetComponent<MoveOnBeat>();
	}

	// Token: 0x06000605 RID: 1541 RVA: 0x000280F0 File Offset: 0x000262F0
	public void GetJobInfo(out int nLayerMask, out Quaternion qInitialRotation, out int nFlags)
	{
		nLayerMask = this.m_nGameObjectLayerMask;
		qInitialRotation = this.m_qInitialRotation;
		nFlags = 0;
		if (this.onlyFaceYRotation)
		{
			nFlags |= 2;
		}
		if (this.faceCameraPlane)
		{
			nFlags |= 1;
		}
	}

	// Token: 0x06000606 RID: 1542 RVA: 0x00028128 File Offset: 0x00026328
	public void Apply(Vector3 vCameraPosition, Vector3 vCameraBackward)
	{
		Vector3 position = this.m_hTransform.position;
		Vector3 vector = (this.faceCameraPlane ? vCameraBackward : (vCameraPosition - position));
		if (this.onlyFaceYRotation)
		{
			vector.y = 0f;
		}
		this.m_hTransform.rotation = Quaternion.LookRotation(vector.normalized, Vector3.up) * this.m_qInitialRotation;
		if (this.m_hMoveOnBeatScript != null)
		{
			this.m_hMoveOnBeatScript.ApplyAdditiveRotation(this.m_hTransform);
		}
	}

	// Token: 0x06000607 RID: 1543 RVA: 0x000281AE File Offset: 0x000263AE
	public bool HasRoomParent()
	{
		return SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<RoomParent>(base.transform) != null;
	}

	// Token: 0x0400073C RID: 1852
	public bool onlyFaceYRotation;

	// Token: 0x0400073D RID: 1853
	public bool faceCameraPlane;

	// Token: 0x0400073E RID: 1854
	private Transform m_hTransform;

	// Token: 0x0400073F RID: 1855
	private Quaternion m_qInitialRotation;

	// Token: 0x04000740 RID: 1856
	private MoveOnBeat m_hMoveOnBeatScript;

	// Token: 0x04000741 RID: 1857
	[NonSerialized]
	public int m_nGameObjectLayerMask;

	// Token: 0x0200027C RID: 636
	public struct CameraFacingJob_Internal : IJobParallelForTransform
	{
		// Token: 0x06001C14 RID: 7188 RVA: 0x000E52E4 File Offset: 0x000E34E4
		public void Execute(int index, TransformAccess hTransformAccess)
		{
			if ((this.m_nCameraLayerMask & this.m_hLayerMasksArray[index]) != 0)
			{
				int num = this.m_hFlagsArray[index];
				Vector3 vector;
				if ((num & 1) != 0)
				{
					vector = this.m_vCameraBackward;
				}
				else
				{
					vector = this.m_vCameraPosition - hTransformAccess.position;
				}
				if ((num & 2) != 0)
				{
					vector.y = 0f;
				}
				if ((num & 8) != 0)
				{
					hTransformAccess.rotation = Quaternion.LookRotation(vector.normalized, CameraFacing.CameraFacingJob_Internal.l_vUp) * this.m_hInitialRotationsArray[index];
				}
				else
				{
					hTransformAccess.rotation = Quaternion.LookRotation(vector.normalized, CameraFacing.CameraFacingJob_Internal.l_vUp);
				}
				if ((num & 4) != 0)
				{
					hTransformAccess.localRotation *= Quaternion.Euler(this.m_hAdditiveRotationsArray[index]);
				}
			}
		}

		// Token: 0x04002255 RID: 8789
		public const int FACE_CAMERA_PLANE = 1;

		// Token: 0x04002256 RID: 8790
		public const int ONLY_FACE_Y_ROTATION = 2;

		// Token: 0x04002257 RID: 8791
		public const int USE_ADDITIVE_ROTATION = 4;

		// Token: 0x04002258 RID: 8792
		public const int USE_INITIAL_ROTATION = 8;

		// Token: 0x04002259 RID: 8793
		[ReadOnly]
		public NativeArray<int> m_hFlagsArray;

		// Token: 0x0400225A RID: 8794
		[ReadOnly]
		public NativeArray<Quaternion> m_hInitialRotationsArray;

		// Token: 0x0400225B RID: 8795
		[ReadOnly]
		public NativeArray<Vector3> m_hAdditiveRotationsArray;

		// Token: 0x0400225C RID: 8796
		[ReadOnly]
		public NativeArray<int> m_hLayerMasksArray;

		// Token: 0x0400225D RID: 8797
		public int m_nCameraLayerMask;

		// Token: 0x0400225E RID: 8798
		public Vector3 m_vCameraPosition;

		// Token: 0x0400225F RID: 8799
		public Vector3 m_vCameraBackward;

		// Token: 0x04002260 RID: 8800
		private static readonly Vector3 l_vUp = Vector3.up;
	}

	// Token: 0x0200027D RID: 637
	public class TransformJob
	{
		// Token: 0x06001C16 RID: 7190 RVA: 0x000E53C2 File Offset: 0x000E35C2
		private TransformJob()
		{
		}

		// Token: 0x06001C17 RID: 7191 RVA: 0x000E53CA File Offset: 0x000E35CA
		public void Destroy()
		{
			this.m_hFlagsArray.Dispose();
			this.m_hLayerMasksArray.Dispose();
			this.m_hInitialRotationArray.Dispose();
			this.m_hTransformAccessArray.Dispose();
			this.m_hAdditiveRotationsArray.Dispose();
		}

		// Token: 0x06001C18 RID: 7192 RVA: 0x000E5403 File Offset: 0x000E3603
		public bool IsJobRunning()
		{
			return this.m_bJobRunning;
		}

		// Token: 0x06001C19 RID: 7193 RVA: 0x000E540C File Offset: 0x000E360C
		public void Start(Camera hCamera)
		{
			if (this.m_bJobRunning)
			{
				Debug.LogError("Job Already Running");
				return;
			}
			this.m_bJobRunning = true;
			this.m_internalJob.m_vCameraPosition = hCamera.transform.position;
			this.m_internalJob.m_nCameraLayerMask = hCamera.cullingMask;
			this.m_internalJob.m_vCameraBackward = -hCamera.transform.forward;
			this.m_runningHandle = this.m_internalJob.Schedule(this.m_hTransformAccessArray, default(JobHandle));
		}

		// Token: 0x06001C1A RID: 7194 RVA: 0x000E5495 File Offset: 0x000E3695
		public void WaitForJob()
		{
			if (this.m_bJobRunning)
			{
				this.m_bJobRunning = false;
				this.m_runningHandle.Complete();
			}
		}

		// Token: 0x06001C1B RID: 7195 RVA: 0x000E54B4 File Offset: 0x000E36B4
		public TransformJob(List<CameraFacing> hCameraFacingList)
		{
			int count = hCameraFacingList.Count;
			this.m_hFlagsArray = new NativeArray<int>(count, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			this.m_hLayerMasksArray = new NativeArray<int>(count, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			this.m_hInitialRotationArray = new NativeArray<Quaternion>(count, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			this.m_hAdditiveRotationsArray = new NativeArray<Vector3>(count, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			this.m_hTransformAccessArray = new TransformAccessArray(count, -1);
			for (int i = 0; i < count; i++)
			{
				CameraFacing cameraFacing = hCameraFacingList[i];
				int num;
				Quaternion quaternion;
				int num2;
				cameraFacing.GetJobInfo(out num, out quaternion, out num2);
				MoveOnBeat moveOnBeat;
				if (cameraFacing.TryGetComponent<MoveOnBeat>(out moveOnBeat))
				{
					num2 |= 4;
					moveOnBeat.m_nExternalDataIndex = i;
				}
				if (Quaternion.identity != quaternion)
				{
					num2 |= 8;
				}
				this.m_hFlagsArray[i] = num2;
				this.m_hLayerMasksArray[i] = num;
				this.m_hInitialRotationArray[i] = quaternion;
				this.m_hTransformAccessArray.Add(cameraFacing.transform);
			}
			this.m_internalJob = new CameraFacing.CameraFacingJob_Internal
			{
				m_hLayerMasksArray = this.m_hLayerMasksArray,
				m_hFlagsArray = this.m_hFlagsArray,
				m_hAdditiveRotationsArray = this.m_hAdditiveRotationsArray,
				m_hInitialRotationsArray = this.m_hInitialRotationArray
			};
		}

		// Token: 0x04002261 RID: 8801
		private NativeArray<int> m_hFlagsArray;

		// Token: 0x04002262 RID: 8802
		private NativeArray<int> m_hLayerMasksArray;

		// Token: 0x04002263 RID: 8803
		public NativeArray<Vector3> m_hAdditiveRotationsArray;

		// Token: 0x04002264 RID: 8804
		private NativeArray<Quaternion> m_hInitialRotationArray;

		// Token: 0x04002265 RID: 8805
		private TransformAccessArray m_hTransformAccessArray;

		// Token: 0x04002266 RID: 8806
		private JobHandle m_runningHandle;

		// Token: 0x04002267 RID: 8807
		private CameraFacing.CameraFacingJob_Internal m_internalJob;

		// Token: 0x04002268 RID: 8808
		private bool m_bJobRunning;
	}
}
