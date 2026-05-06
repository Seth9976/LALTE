using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

// Token: 0x0200010A RID: 266
[DisallowMultipleComponent]
public class MoveOnBeat : MonoBehaviour
{
	// Token: 0x06000CD2 RID: 3282 RVA: 0x0005BADC File Offset: 0x00059CDC
	public void Init()
	{
		this.m_hTransform = base.transform;
		if (this.meshSprites.Count > 0 && base.TryGetComponent<MeshFilter>(out this.m_hMeshFilter))
		{
			this.m_bHasMeshSprites = true;
			if (this.randomSpriteOrder && this.meshSprites.Count > 2)
			{
				this.m_bHasRandomMeshSprites = true;
			}
		}
		this.m_vBaseScale = this.m_hTransform.localScale;
		this.m_vBasePosition = this.m_hTransform.localPosition;
		this.m_qBaseRotation = this.m_hTransform.localRotation;
		this.m_fCurrentBpmOffset = this.bpmOffset.GetRandom();
		this.m_fCurrentBpmMultiplier = this.bpmMultiplier.GetRandom();
		CameraFacing cameraFacing;
		this.m_bApplyRotationToTransform = !base.TryGetComponent<CameraFacing>(out cameraFacing);
		this.m_bHasTranslationX = this.translateX.length > 0;
		this.m_bHasTranslationY = this.translateY.length > 0;
		this.m_bHasTranslationZ = this.translateZ.length > 0;
		this.m_bHasRotationX = this.rotationX.length > 0;
		this.m_bHasRotationY = this.rotationY.length > 0;
		this.m_bHasRotationZ = this.rotationZ.length > 0;
		this.m_bHasScaleX = this.scaleX.length > 0;
		this.m_bHasScaleY = this.scaleY.length > 0;
		this.m_bHasScaleZ = this.scaleZ.length > 0;
	}

	// Token: 0x06000CD3 RID: 3283 RVA: 0x0005BC4F File Offset: 0x00059E4F
	public void OnEnable()
	{
		this.m_bEnabled = true;
	}

	// Token: 0x06000CD4 RID: 3284 RVA: 0x0005BC58 File Offset: 0x00059E58
	public void OnDisable()
	{
		this.m_bEnabled = false;
	}

	// Token: 0x06000CD5 RID: 3285 RVA: 0x0005BC61 File Offset: 0x00059E61
	public void SetActive(bool bValue)
	{
		base.enabled = bValue;
	}

	// Token: 0x06000CD6 RID: 3286 RVA: 0x0005BC6A File Offset: 0x00059E6A
	public void ApplyAdditive(Transform hTransform)
	{
		hTransform.Translate(this.m_vAdditivePosition);
		hTransform.Rotate(this.m_vAdditiveRotation);
		hTransform.localScale += this.m_vAdditiveScale;
	}

	// Token: 0x06000CD7 RID: 3287 RVA: 0x0005BC9B File Offset: 0x00059E9B
	public void ApplyAdditiveRotation(Transform hTransform)
	{
		hTransform.Rotate(this.m_vAdditiveRotation);
	}

	// Token: 0x06000CD8 RID: 3288 RVA: 0x0005BCA9 File Offset: 0x00059EA9
	public void StoreAdditiveRotation(ref NativeArray<Vector3> hArray, int nIndex)
	{
		hArray[nIndex] = this.m_vAdditiveRotation;
	}

	// Token: 0x06000CD9 RID: 3289 RVA: 0x0005BCB8 File Offset: 0x00059EB8
	public void ApplyTransform(float fTrackTime)
	{
		if (!this.m_bEnabled)
		{
			return;
		}
		if (this.frameRate > 0)
		{
			fTrackTime = Mathf.Floor(fTrackTime * (float)this.frameRate) / (float)this.frameRate;
		}
		float num = 60f / Mathf.Max((float)this.bpm * this.m_fCurrentBpmMultiplier, 1f);
		float num2 = Mathf.Abs(fTrackTime + num * this.m_fCurrentBpmOffset);
		float num3 = Mathf.Clamp01((num2 - Mathf.Floor(num2 / num) * num) / num);
		if (this.m_bHasTranslationX | this.m_bHasTranslationY | this.m_bHasTranslationZ)
		{
			if (this.m_bHasTranslationX)
			{
				this.m_vAdditivePosition.x = this.translateX.Evaluate(num3);
			}
			if (this.m_bHasTranslationY)
			{
				this.m_vAdditivePosition.y = this.translateY.Evaluate(num3);
			}
			if (this.m_bHasTranslationZ)
			{
				this.m_vAdditivePosition.z = this.translateZ.Evaluate(num3);
			}
			this.m_hTransform.localPosition = this.m_vBasePosition + this.m_vAdditivePosition;
		}
		if (this.m_bHasRotationX | this.m_bHasRotationY | this.m_bHasRotationZ)
		{
			if (this.m_bHasRotationX)
			{
				this.m_vAdditiveRotation.x = this.rotationX.Evaluate(num3);
			}
			if (this.m_bHasRotationY)
			{
				this.m_vAdditiveRotation.y = this.rotationY.Evaluate(num3);
			}
			if (this.m_bHasRotationZ)
			{
				this.m_vAdditiveRotation.z = this.rotationZ.Evaluate(num3);
			}
			if (this.m_bApplyRotationToTransform)
			{
				this.m_hTransform.localRotation = this.m_qBaseRotation * Quaternion.Euler(this.m_vAdditiveRotation);
			}
		}
		if (this.m_bHasScaleX | this.m_bHasScaleY | this.m_bHasScaleZ)
		{
			if (this.m_bHasScaleX)
			{
				this.m_vAdditiveScale.x = this.scaleX.Evaluate(num3);
			}
			if (this.m_bHasScaleY)
			{
				this.m_vAdditiveScale.y = this.scaleY.Evaluate(num3);
			}
			if (this.m_bHasScaleZ)
			{
				this.m_vAdditiveScale.z = this.scaleZ.Evaluate(num3);
			}
			this.m_hTransform.localScale = this.m_vBaseScale + this.m_vAdditiveScale;
		}
		if (this.m_bHasMeshSprites)
		{
			int count = this.meshSprites.Count;
			int num4 = (int)Mathf.Min(num3 * (float)count, (float)(count - 1));
			if (num4 != this.m_nCurrentSpriteIndex)
			{
				this.m_nCurrentSpriteIndex = num4;
				if (this.m_bHasRandomMeshSprites)
				{
					num4 = (this.m_nRandomSpriteIndex = SGHelpers.GetNextRandomIndexNoRepeat(this.m_nRandomSpriteIndex, count));
				}
				this.m_hMeshFilter.sharedMesh = this.meshSprites[num4];
			}
		}
	}

	// Token: 0x04000DC5 RID: 3525
	public int bpm = 120;

	// Token: 0x04000DC6 RID: 3526
	public SGRandomMinMax bpmMultiplier = new SGRandomMinMax(1f, 1f);

	// Token: 0x04000DC7 RID: 3527
	public SGRandomMinMax bpmOffset = new SGRandomMinMax(0f, 0f);

	// Token: 0x04000DC8 RID: 3528
	[Space(10f)]
	[SGClampInt(0, 60, false)]
	public int frameRate;

	// Token: 0x04000DC9 RID: 3529
	[Space(10f)]
	[CopyableAnimCurve]
	public AnimationCurve translateX = new AnimationCurve();

	// Token: 0x04000DCA RID: 3530
	[CopyableAnimCurve]
	public AnimationCurve translateY = new AnimationCurve();

	// Token: 0x04000DCB RID: 3531
	[CopyableAnimCurve]
	public AnimationCurve translateZ = new AnimationCurve();

	// Token: 0x04000DCC RID: 3532
	[Space(10f)]
	[CopyableAnimCurve]
	public AnimationCurve rotationX = new AnimationCurve();

	// Token: 0x04000DCD RID: 3533
	[CopyableAnimCurve]
	public AnimationCurve rotationY = new AnimationCurve();

	// Token: 0x04000DCE RID: 3534
	[CopyableAnimCurve]
	public AnimationCurve rotationZ = new AnimationCurve();

	// Token: 0x04000DCF RID: 3535
	[Space(10f)]
	[CopyableAnimCurve]
	public AnimationCurve scaleX = new AnimationCurve();

	// Token: 0x04000DD0 RID: 3536
	[CopyableAnimCurve]
	public AnimationCurve scaleY = new AnimationCurve();

	// Token: 0x04000DD1 RID: 3537
	[CopyableAnimCurve]
	public AnimationCurve scaleZ = new AnimationCurve();

	// Token: 0x04000DD2 RID: 3538
	[Space(10f)]
	public List<Mesh> meshSprites = new List<Mesh>();

	// Token: 0x04000DD3 RID: 3539
	public bool randomSpriteOrder;

	// Token: 0x04000DD4 RID: 3540
	private float m_fCurrentBpmOffset = 1f;

	// Token: 0x04000DD5 RID: 3541
	private float m_fCurrentBpmMultiplier = 1f;

	// Token: 0x04000DD6 RID: 3542
	private Vector3 m_vBaseScale = Vector3.one;

	// Token: 0x04000DD7 RID: 3543
	private Vector3 m_vBasePosition = Vector3.zero;

	// Token: 0x04000DD8 RID: 3544
	private Quaternion m_qBaseRotation = Quaternion.identity;

	// Token: 0x04000DD9 RID: 3545
	private Vector3 m_vAdditiveScale = Vector3.zero;

	// Token: 0x04000DDA RID: 3546
	private Vector3 m_vAdditivePosition = Vector3.zero;

	// Token: 0x04000DDB RID: 3547
	private Vector3 m_vAdditiveRotation = Vector3.zero;

	// Token: 0x04000DDC RID: 3548
	private Transform m_hTransform;

	// Token: 0x04000DDD RID: 3549
	private int m_nRandomSpriteIndex;

	// Token: 0x04000DDE RID: 3550
	private int m_nCurrentSpriteIndex = -1;

	// Token: 0x04000DDF RID: 3551
	private bool m_bApplyRotationToTransform = true;

	// Token: 0x04000DE0 RID: 3552
	private bool m_bHasTranslationX = true;

	// Token: 0x04000DE1 RID: 3553
	private bool m_bHasTranslationY = true;

	// Token: 0x04000DE2 RID: 3554
	private bool m_bHasTranslationZ = true;

	// Token: 0x04000DE3 RID: 3555
	private bool m_bHasRotationX = true;

	// Token: 0x04000DE4 RID: 3556
	private bool m_bHasRotationY = true;

	// Token: 0x04000DE5 RID: 3557
	private bool m_bHasRotationZ = true;

	// Token: 0x04000DE6 RID: 3558
	private bool m_bHasScaleX = true;

	// Token: 0x04000DE7 RID: 3559
	private bool m_bHasScaleY = true;

	// Token: 0x04000DE8 RID: 3560
	private bool m_bHasScaleZ = true;

	// Token: 0x04000DE9 RID: 3561
	private bool m_bHasMeshSprites;

	// Token: 0x04000DEA RID: 3562
	private bool m_bHasRandomMeshSprites;

	// Token: 0x04000DEB RID: 3563
	private bool m_bEnabled;

	// Token: 0x04000DEC RID: 3564
	[NonSerialized]
	public int m_nExternalDataIndex = -1;

	// Token: 0x04000DED RID: 3565
	private MeshFilter m_hMeshFilter;

	// Token: 0x0200034C RID: 844
	public class HierarchyHandler
	{
		// Token: 0x06001DE2 RID: 7650 RVA: 0x000EDB5C File Offset: 0x000EBD5C
		public void Init(List<MoveOnBeat> hMoveOnBeat)
		{
			int i = 0;
			int count = hMoveOnBeat.Count;
			while (i < count)
			{
				MoveOnBeat.HierarchyHandler.Node.CheckApply(hMoveOnBeat[i], this.m_hMoveOnBeatList, this.m_hNodes);
				i++;
			}
		}

		// Token: 0x06001DE3 RID: 7651 RVA: 0x000EDB94 File Offset: 0x000EBD94
		public void ApplyTransformLoreleiDistanceCull(float fLoreleiDistance, float fTrackTime, CameraFacing.TransformJob hCameraFacingJob)
		{
			int i = 0;
			int count = this.m_hMoveOnBeatList.Count;
			while (i < count)
			{
				MoveOnBeat moveOnBeat = this.m_hMoveOnBeatList[i];
				moveOnBeat.ApplyTransform(fTrackTime);
				if (moveOnBeat.m_nExternalDataIndex >= 0)
				{
					moveOnBeat.StoreAdditiveRotation(ref hCameraFacingJob.m_hAdditiveRotationsArray, moveOnBeat.m_nExternalDataIndex);
				}
				i++;
			}
			int j = 0;
			int count2 = this.m_hNodes.Count;
			while (j < count2)
			{
				MoveOnBeat.HierarchyHandler.Node node = this.m_hNodes[j];
				if (node.CullLoreleiPosition(fLoreleiDistance))
				{
					int k = 0;
					int count3 = node.m_hObjects.Count;
					while (k < count3)
					{
						MoveOnBeat moveOnBeat2 = node.m_hObjects[k];
						moveOnBeat2.ApplyTransform(fTrackTime);
						if (moveOnBeat2.m_nExternalDataIndex >= 0)
						{
							moveOnBeat2.StoreAdditiveRotation(ref hCameraFacingJob.m_hAdditiveRotationsArray, moveOnBeat2.m_nExternalDataIndex);
						}
						k++;
					}
				}
				j++;
			}
		}

		// Token: 0x06001DE4 RID: 7652 RVA: 0x000EDC70 File Offset: 0x000EBE70
		public void ApplyTransformLoreleiFrustumCull(float fTrackTime, CameraFacing.TransformJob hCameraFacingJob)
		{
			int i = 0;
			int count = this.m_hMoveOnBeatList.Count;
			while (i < count)
			{
				MoveOnBeat moveOnBeat = this.m_hMoveOnBeatList[i];
				moveOnBeat.ApplyTransform(fTrackTime);
				if (moveOnBeat.m_nExternalDataIndex >= 0)
				{
					moveOnBeat.StoreAdditiveRotation(ref hCameraFacingJob.m_hAdditiveRotationsArray, moveOnBeat.m_nExternalDataIndex);
				}
				i++;
			}
			int j = 0;
			int count2 = this.m_hNodes.Count;
			while (j < count2)
			{
				MoveOnBeat.HierarchyHandler.Node node = this.m_hNodes[j];
				if (node.FrustumCull())
				{
					int k = 0;
					int count3 = node.m_hObjects.Count;
					while (k < count3)
					{
						MoveOnBeat moveOnBeat2 = node.m_hObjects[k];
						moveOnBeat2.ApplyTransform(fTrackTime);
						if (moveOnBeat2.m_nExternalDataIndex >= 0)
						{
							moveOnBeat2.StoreAdditiveRotation(ref hCameraFacingJob.m_hAdditiveRotationsArray, moveOnBeat2.m_nExternalDataIndex);
						}
						k++;
					}
				}
				j++;
			}
		}

		// Token: 0x0400268F RID: 9871
		private List<MoveOnBeat> m_hMoveOnBeatList = new List<MoveOnBeat>();

		// Token: 0x04002690 RID: 9872
		private List<MoveOnBeat.HierarchyHandler.Node> m_hNodes = new List<MoveOnBeat.HierarchyHandler.Node>();

		// Token: 0x02000516 RID: 1302
		private class Node
		{
			// Token: 0x060021F3 RID: 8691 RVA: 0x000FEDD0 File Offset: 0x000FCFD0
			public static void CheckApply(MoveOnBeat hMoveOnBeat, List<MoveOnBeat> hLooseMoveOnBeats, List<MoveOnBeat.HierarchyHandler.Node> hHierarchies)
			{
				if (SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<MoveOnBeat>(hMoveOnBeat.transform))
				{
					return;
				}
				hMoveOnBeat.GetComponentsInChildren<MoveOnBeat>(true, MoveOnBeat.HierarchyHandler.Node.l_hTempMoveOnBeat);
				MoveOnBeat.HierarchyHandler.Node.l_hTempMoveOnBeat.Remove(hMoveOnBeat);
				if (MoveOnBeat.HierarchyHandler.Node.l_hTempMoveOnBeat.Count == 0)
				{
					hLooseMoveOnBeats.Add(hMoveOnBeat);
				}
				else
				{
					MoveOnBeat.HierarchyHandler.Node node = new MoveOnBeat.HierarchyHandler.Node();
					node.m_hRootTransform = hMoveOnBeat.transform;
					node.m_hObjects = new List<MoveOnBeat>(MoveOnBeat.HierarchyHandler.Node.l_hTempMoveOnBeat.Count + 1);
					node.m_hObjects.Add(hMoveOnBeat);
					node.m_hObjects.AddRange(MoveOnBeat.HierarchyHandler.Node.l_hTempMoveOnBeat);
					node.m_nNumObjects = node.m_hObjects.Count;
					hHierarchies.Add(node);
					List<Renderer> l_hRendererList = SGHelpers.SharedLists.l_hRendererList;
					hMoveOnBeat.GetComponentsInChildren<Renderer>(true, l_hRendererList);
					if (l_hRendererList.Count > 0)
					{
						Bounds bounds = l_hRendererList[0].bounds;
						node.m_nCullingMask = 1 << l_hRendererList[0].gameObject.layer;
						int i = 1;
						int count = l_hRendererList.Count;
						while (i < count)
						{
							bounds.Encapsulate(l_hRendererList[i].bounds);
							node.m_nCullingMask = 1 << l_hRendererList[i].gameObject.layer;
							i++;
						}
						l_hRendererList.Clear();
						node.m_vBoundingSpereCenter = bounds.center - node.m_hRootTransform.position;
						Vector3 extents = bounds.extents;
						node.m_fBoundingSphereRadius = extents.magnitude + 0.25f;
						extents.y = 0f;
						node.m_fXZSize = extents.magnitude + 0.25f;
					}
				}
				MoveOnBeat.HierarchyHandler.Node.l_hTempMoveOnBeat.Clear();
			}

			// Token: 0x060021F4 RID: 8692 RVA: 0x000FEF74 File Offset: 0x000FD174
			private bool CheckCulling(FuzzyGameState.Camera.CameraInfo hCameraInfo, ref Vector3 vWorldBoundingSpherePos)
			{
				if (!hCameraInfo.m_bEnabled || (hCameraInfo.m_nCullingMask & this.m_nCullingMask) == 0)
				{
					return false;
				}
				bool flag = true;
				int i = 0;
				int num = hCameraInfo.m_hFrustum.Length;
				while (i < num)
				{
					if (hCameraInfo.m_hFrustum[i].GetDistanceToPoint(vWorldBoundingSpherePos) < -this.m_fBoundingSphereRadius)
					{
						flag = false;
						break;
					}
					i++;
				}
				return flag;
			}

			// Token: 0x060021F5 RID: 8693 RVA: 0x000FEFD8 File Offset: 0x000FD1D8
			public bool FrustumCull()
			{
				if (this.m_fBoundingSphereRadius < 0f)
				{
					return true;
				}
				Vector3 vector = this.m_hRootTransform.position + this.m_vBoundingSpereCenter;
				bool flag = this.CheckCulling(FuzzyGameState.Camera.l_hMain, ref vector);
				bool flag2 = false;
				if (!flag)
				{
					flag2 = this.CheckCulling(FuzzyGameState.Camera.l_hMiniView, ref vector);
				}
				return flag || flag2;
			}

			// Token: 0x060021F6 RID: 8694 RVA: 0x000FF030 File Offset: 0x000FD230
			public bool CullLoreleiPosition(float fDistance)
			{
				if (this.m_fXZSize < 0f)
				{
					return true;
				}
				Vector3 vector = this.m_hRootTransform.position - FuzzyGameState.LoreleiState.l_vPosition;
				fDistance += this.m_fXZSize;
				return vector.x * vector.x + vector.z * vector.z < fDistance * fDistance;
			}

			// Token: 0x060021F7 RID: 8695 RVA: 0x000FF08C File Offset: 0x000FD28C
			public void ApplyTransform(float fTrackTime, CameraFacing.TransformJob hCameraFacingJob)
			{
				for (int i = 0; i < this.m_nNumObjects; i++)
				{
					MoveOnBeat moveOnBeat = this.m_hObjects[i];
					moveOnBeat.ApplyTransform(fTrackTime);
					if (moveOnBeat.m_nExternalDataIndex >= 0)
					{
						hCameraFacingJob.m_hAdditiveRotationsArray[moveOnBeat.m_nExternalDataIndex] = moveOnBeat.m_vAdditiveRotation;
					}
				}
			}

			// Token: 0x04002F7B RID: 12155
			public int m_nCullingMask = -1;

			// Token: 0x04002F7C RID: 12156
			public int m_nNumObjects;

			// Token: 0x04002F7D RID: 12157
			public List<MoveOnBeat> m_hObjects;

			// Token: 0x04002F7E RID: 12158
			public Transform m_hRootTransform;

			// Token: 0x04002F7F RID: 12159
			public Vector3 m_vBoundingSpereCenter;

			// Token: 0x04002F80 RID: 12160
			public float m_fBoundingSphereRadius = -1f;

			// Token: 0x04002F81 RID: 12161
			public float m_fXZSize = -1f;

			// Token: 0x04002F82 RID: 12162
			private static List<MoveOnBeat> l_hTempMoveOnBeat = new List<MoveOnBeat>(16);
		}
	}

	// Token: 0x0200034D RID: 845
	public class SectionManager
	{
		// Token: 0x06001DE6 RID: 7654 RVA: 0x000EDD68 File Offset: 0x000EBF68
		public void ApplyMoveOnBeats(float fTrackTime, Vector3 vLoreleiPlayRoomPosition, float fMoveOnBeatDist, CameraFacing.TransformJob hCameraFacingJob)
		{
			int i = 0;
			int count = this.m_hMoveOnBeatGroup.Count;
			while (i < count)
			{
				MoveOnBeat.SectionManager.Section section = this.m_hMoveOnBeatGroup[i];
				Debug.DrawLine(section.m_bounds.min, section.m_bounds.max, Color.red);
				if (section.m_bounds.SqrDistance(vLoreleiPlayRoomPosition) < fMoveOnBeatDist)
				{
					int j = 0;
					int count2 = section.m_hMoveOnBeats.Count;
					while (j < count2)
					{
						MoveOnBeat moveOnBeat = section.m_hMoveOnBeats[j];
						moveOnBeat.ApplyTransform(fTrackTime);
						if (moveOnBeat.m_nExternalDataIndex >= 0)
						{
							moveOnBeat.StoreAdditiveRotation(ref hCameraFacingJob.m_hAdditiveRotationsArray, moveOnBeat.m_nExternalDataIndex);
						}
						j++;
					}
				}
				i++;
			}
		}

		// Token: 0x06001DE7 RID: 7655 RVA: 0x000EDE20 File Offset: 0x000EC020
		public void Init(List<MoveOnBeat> m_hMoveOnBeatsInRoom)
		{
			int i = 0;
			int count = m_hMoveOnBeatsInRoom.Count;
			while (i < count)
			{
				MoveOnBeat moveOnBeat = m_hMoveOnBeatsInRoom[i];
				Bounds bounds = default(Bounds);
				bool flag = false;
				foreach (Renderer renderer in moveOnBeat.GetComponentsInChildren<Renderer>(true))
				{
					if (!flag)
					{
						bounds = renderer.bounds;
					}
					else
					{
						bounds.Encapsulate(renderer.bounds);
					}
					flag = true;
				}
				bool flag2 = false;
				int num = -1;
				float num2 = 10f;
				int k = 0;
				int count2 = this.m_hMoveOnBeatGroup.Count;
				while (k < count2)
				{
					MoveOnBeat.SectionManager.Section section = this.m_hMoveOnBeatGroup[k];
					if (section.m_bounds.Intersects(bounds))
					{
						flag2 = true;
						section.m_hMoveOnBeats.Add(moveOnBeat);
						section.m_bounds.Encapsulate(bounds);
						break;
					}
					Vector3 vector = section.m_bounds.center - bounds.center;
					vector.y = 0f;
					float magnitude = vector.magnitude;
					if (magnitude < num2)
					{
						num2 = magnitude;
						num = k;
					}
					k++;
				}
				if (!flag2)
				{
					if (num == -1)
					{
						MoveOnBeat.SectionManager.Section section2 = new MoveOnBeat.SectionManager.Section();
						section2.m_bounds = bounds;
						section2.m_hMoveOnBeats.Add(moveOnBeat);
						this.m_hMoveOnBeatGroup.Add(section2);
					}
					else
					{
						MoveOnBeat.SectionManager.Section section3 = this.m_hMoveOnBeatGroup[num];
						section3.m_bounds.Encapsulate(bounds);
						section3.m_hMoveOnBeats.Add(moveOnBeat);
					}
				}
				i++;
			}
		}

		// Token: 0x04002691 RID: 9873
		private List<MoveOnBeat.SectionManager.Section> m_hMoveOnBeatGroup = new List<MoveOnBeat.SectionManager.Section>();

		// Token: 0x02000517 RID: 1303
		private class Section
		{
			// Token: 0x060021FA RID: 8698 RVA: 0x000FF114 File Offset: 0x000FD314
			public void ApplyMoveOnBeats(float fTrackTime)
			{
				int i = 0;
				int count = this.m_hMoveOnBeats.Count;
				while (i < count)
				{
					this.m_hMoveOnBeats[i].ApplyTransform(fTrackTime);
					i++;
				}
			}

			// Token: 0x04002F83 RID: 12163
			public Bounds m_bounds;

			// Token: 0x04002F84 RID: 12164
			public List<MoveOnBeat> m_hMoveOnBeats = new List<MoveOnBeat>();
		}
	}
}
