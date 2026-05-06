using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000089 RID: 137
public class MeshSprite : MonoBehaviour
{
	// Token: 0x06000666 RID: 1638 RVA: 0x0002A754 File Offset: 0x00028954
	private void Awake()
	{
		if (base.TryGetComponent<MeshFilter>(out this.m_hMeshFilter))
		{
			this.m_hDefaultMesh = this.m_hMeshFilter.sharedMesh;
		}
		this.m_hTransform = base.transform;
		this.m_vDefaultPosition = this.m_hTransform.localPosition;
		this.m_qDefaultRotation = this.m_hTransform.localRotation;
		this.m_vDefaultScale = this.m_hTransform.localScale;
		int i = 0;
		int count = this.states.Count;
		while (i < count)
		{
			WrapMode wrapMode = WrapMode.ClampForever;
			MeshSprite.MeshState meshState = this.states[i];
			MeshSprite.MeshState.TYPE playBack = meshState.playBack;
			if (playBack != MeshSprite.MeshState.TYPE.Loop)
			{
				if (playBack == MeshSprite.MeshState.TYPE.PingPong)
				{
					wrapMode = WrapMode.PingPong;
				}
			}
			else
			{
				wrapMode = WrapMode.Loop;
			}
			meshState.translateX.postWrapMode = wrapMode;
			meshState.translateY.postWrapMode = wrapMode;
			meshState.translateZ.postWrapMode = wrapMode;
			meshState.rotateX.postWrapMode = wrapMode;
			meshState.rotateY.postWrapMode = wrapMode;
			meshState.rotateZ.postWrapMode = wrapMode;
			meshState.scaleX.postWrapMode = wrapMode;
			meshState.scaleY.postWrapMode = wrapMode;
			meshState.scaleZ.postWrapMode = wrapMode;
			i++;
		}
	}

	// Token: 0x06000667 RID: 1639 RVA: 0x0002A872 File Offset: 0x00028A72
	public bool HasVisibleMesh()
	{
		return this.m_hMeshFilter != null && this.m_hMeshFilter.sharedMesh != null;
	}

	// Token: 0x06000668 RID: 1640 RVA: 0x0002A898 File Offset: 0x00028A98
	public void OnReset()
	{
		this.m_fLifeTime = 0f;
		this.m_fStateTime = 0f;
		this.m_nCurrentSpriteIndex = -1;
		this.m_nCurrentStateIndex = 0;
		if (this.m_hMeshFilter != null)
		{
			this.m_hMeshFilter.sharedMesh = this.m_hDefaultMesh;
		}
	}

	// Token: 0x06000669 RID: 1641 RVA: 0x0002A8E8 File Offset: 0x00028AE8
	private void SetMeshSprite(int nStateIndex, int nSpriteIndex)
	{
		if (nStateIndex != this.m_nCurrentStateIndex)
		{
			this.m_nCurrentSpriteIndex = -1;
			this.m_nCurrentStateIndex = nStateIndex;
			this.m_fStateTime = 0f;
			this.UpdateTransformFromAnimation();
		}
		List<Mesh> meshSprites = this.states[this.m_nCurrentStateIndex].meshSprites;
		if (nSpriteIndex != this.m_nCurrentSpriteIndex && nSpriteIndex >= 0 && nSpriteIndex < meshSprites.Count)
		{
			this.m_nCurrentSpriteIndex = nSpriteIndex;
			if (this.m_hMeshFilter != null)
			{
				this.m_hMeshFilter.sharedMesh = meshSprites[nSpriteIndex];
			}
		}
	}

	// Token: 0x0600066A RID: 1642 RVA: 0x0002A974 File Offset: 0x00028B74
	private int FindState(string sName)
	{
		int i = 0;
		int count = this.states.Count;
		while (i < count)
		{
			if (this.states[i].stateName == sName)
			{
				return i;
			}
			i++;
		}
		return -1;
	}

	// Token: 0x0600066B RID: 1643 RVA: 0x0002A9B8 File Offset: 0x00028BB8
	public bool GotoState(string sName)
	{
		if (string.IsNullOrEmpty(sName))
		{
			this.m_nCurrentStateIndex = -1;
			if (this.m_hMeshFilter != null)
			{
				this.m_hMeshFilter.sharedMesh = null;
			}
			return true;
		}
		int num = this.FindState(sName);
		if (num >= 0)
		{
			this.SetMeshSprite(num, 0);
			return true;
		}
		return false;
	}

	// Token: 0x0600066C RID: 1644 RVA: 0x0002AA08 File Offset: 0x00028C08
	public void OnUpdate(float fDeltaTime)
	{
		if (this.m_nCurrentStateIndex >= this.states.Count || this.m_nCurrentStateIndex < 0)
		{
			return;
		}
		this.m_fLifeTime += fDeltaTime;
		this.m_fStateTime += fDeltaTime;
		MeshSprite.MeshState meshState = this.states[this.m_nCurrentStateIndex];
		int num = this.m_nCurrentStateIndex;
		int num2 = this.m_nCurrentSpriteIndex;
		int count = meshState.meshSprites.Count;
		switch (meshState.playBack)
		{
		case MeshSprite.MeshState.TYPE.Once:
			if (meshState.timeBetweenSprites > 0f)
			{
				int num3 = (int)(this.m_fStateTime / meshState.timeBetweenSprites);
				if (num3 >= count)
				{
					num2 = 0;
					num = this.FindState(meshState.nextState);
				}
				else
				{
					num2 = Mathf.Clamp(num3, 0, count - 1);
				}
			}
			break;
		case MeshSprite.MeshState.TYPE.Loop:
			if (meshState.timeBetweenSprites > 0f)
			{
				num2 = (int)(this.m_fStateTime / meshState.timeBetweenSprites) % meshState.meshSprites.Count;
			}
			break;
		case MeshSprite.MeshState.TYPE.PingPong:
			if (meshState.timeBetweenSprites > 0f)
			{
				int num4 = Mathf.Max(meshState.meshSprites.Count - 2, 0);
				int num5 = (int)(this.m_fStateTime / meshState.timeBetweenSprites) % (meshState.meshSprites.Count + num4);
				if (num5 > num4 + 1)
				{
					num5 = num4 + 1 - (num5 - num4 - 1);
				}
			}
			break;
		}
		if (num == -1 && this.m_hMeshFilter != null)
		{
			this.m_hMeshFilter.sharedMesh = null;
		}
		else
		{
			this.SetMeshSprite(num, num2);
		}
		this.UpdateTransformFromAnimation();
	}

	// Token: 0x0600066D RID: 1645 RVA: 0x0002AB94 File Offset: 0x00028D94
	private void UpdateTransformFromAnimation()
	{
		MeshSprite.MeshState meshState = this.states[this.m_nCurrentStateIndex];
		int count = meshState.meshSprites.Count;
		float num = 0f;
		if (meshState.timeBetweenSprites > 0f)
		{
			num = this.m_fStateTime / meshState.timeBetweenSprites / (float)count;
		}
		if (meshState.animationCurveLenght > 0f)
		{
			num = this.m_fStateTime / meshState.animationCurveLenght;
		}
		Vector3 vector;
		Vector3 vector2;
		Vector3 vector3;
		meshState.GetAdditiveValues(num, out vector, out vector2, out vector3);
		this.m_hTransform.localPosition = this.m_vDefaultPosition + vector;
		this.m_hTransform.localRotation = this.m_qDefaultRotation * Quaternion.Euler(vector2);
		this.m_hTransform.localScale = this.m_vDefaultScale + vector3;
	}

	// Token: 0x04000783 RID: 1923
	public List<MeshSprite.MeshState> states = new List<MeshSprite.MeshState>();

	// Token: 0x04000784 RID: 1924
	private float m_fLifeTime;

	// Token: 0x04000785 RID: 1925
	private float m_fStateTime;

	// Token: 0x04000786 RID: 1926
	private int m_nCurrentStateIndex;

	// Token: 0x04000787 RID: 1927
	private int m_nCurrentSpriteIndex = -1;

	// Token: 0x04000788 RID: 1928
	private Mesh m_hDefaultMesh;

	// Token: 0x04000789 RID: 1929
	private MeshFilter m_hMeshFilter;

	// Token: 0x0400078A RID: 1930
	private Transform m_hTransform;

	// Token: 0x0400078B RID: 1931
	private Vector3 m_vDefaultPosition = Vector3.zero;

	// Token: 0x0400078C RID: 1932
	private Quaternion m_qDefaultRotation = Quaternion.identity;

	// Token: 0x0400078D RID: 1933
	private Vector3 m_vDefaultScale = Vector3.one;

	// Token: 0x02000285 RID: 645
	[Serializable]
	public class MeshState
	{
		// Token: 0x06001C22 RID: 7202 RVA: 0x000E5A18 File Offset: 0x000E3C18
		public void GetAdditiveValues(float fTime, out Vector3 vTranslation, out Vector3 vRotationEuler, out Vector3 vScale)
		{
			vTranslation.x = this.translateX.Evaluate(fTime);
			vTranslation.y = this.translateY.Evaluate(fTime);
			vTranslation.z = this.translateZ.Evaluate(fTime);
			vRotationEuler.x = this.rotateX.Evaluate(fTime);
			vRotationEuler.y = this.rotateY.Evaluate(fTime);
			vRotationEuler.z = this.rotateZ.Evaluate(fTime);
			vScale.x = this.scaleX.Evaluate(fTime);
			vScale.y = this.scaleY.Evaluate(fTime);
			vScale.z = this.scaleZ.Evaluate(fTime);
		}

		// Token: 0x040022AE RID: 8878
		public MeshSprite.MeshState.TYPE playBack = MeshSprite.MeshState.TYPE.Loop;

		// Token: 0x040022AF RID: 8879
		public string stateName;

		// Token: 0x040022B0 RID: 8880
		public string nextState;

		// Token: 0x040022B1 RID: 8881
		public float timeBetweenSprites = 0.1f;

		// Token: 0x040022B2 RID: 8882
		public List<Mesh> meshSprites = new List<Mesh>();

		// Token: 0x040022B3 RID: 8883
		public float animationCurveLenght = -1f;

		// Token: 0x040022B4 RID: 8884
		[CopyableAnimCurve]
		public AnimationCurve translateX = AnimationCurve.Constant(0f, 0f, 0f);

		// Token: 0x040022B5 RID: 8885
		[CopyableAnimCurve]
		public AnimationCurve translateY = AnimationCurve.Constant(0f, 0f, 0f);

		// Token: 0x040022B6 RID: 8886
		[CopyableAnimCurve]
		public AnimationCurve translateZ = AnimationCurve.Constant(0f, 0f, 0f);

		// Token: 0x040022B7 RID: 8887
		[CopyableAnimCurve]
		public AnimationCurve rotateX = AnimationCurve.Constant(0f, 0f, 0f);

		// Token: 0x040022B8 RID: 8888
		[CopyableAnimCurve]
		public AnimationCurve rotateY = AnimationCurve.Constant(0f, 0f, 0f);

		// Token: 0x040022B9 RID: 8889
		[CopyableAnimCurve]
		public AnimationCurve rotateZ = AnimationCurve.Constant(0f, 0f, 0f);

		// Token: 0x040022BA RID: 8890
		[CopyableAnimCurve]
		public AnimationCurve scaleX = AnimationCurve.Constant(0f, 0f, 0f);

		// Token: 0x040022BB RID: 8891
		[CopyableAnimCurve]
		public AnimationCurve scaleY = AnimationCurve.Constant(0f, 0f, 0f);

		// Token: 0x040022BC RID: 8892
		[CopyableAnimCurve]
		public AnimationCurve scaleZ = AnimationCurve.Constant(0f, 0f, 0f);

		// Token: 0x020004F9 RID: 1273
		[Serializable]
		public enum TYPE
		{
			// Token: 0x04002EBF RID: 11967
			Once,
			// Token: 0x04002EC0 RID: 11968
			Loop,
			// Token: 0x04002EC1 RID: 11969
			PingPong
		}
	}
}
