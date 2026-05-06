using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000E4 RID: 228
public class RedCorridorPerformanceManager : RoomObjectBase
{
	// Token: 0x06000B1E RID: 2846 RVA: 0x0004FB5F File Offset: 0x0004DD5F
	public override bool WantRoomEnterExit()
	{
		return true;
	}

	// Token: 0x06000B1F RID: 2847 RVA: 0x0004FB62 File Offset: 0x0004DD62
	public override bool UsesVisibleFeature(RoomObjectBase.VisibleFeature nVisibleFeature)
	{
		return nVisibleFeature == RoomObjectBase.VisibleFeature.Update;
	}

	// Token: 0x06000B20 RID: 2848 RVA: 0x0004FB68 File Offset: 0x0004DD68
	public override void Init()
	{
		RoomParent componentInParent_IncludeSelf = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent_IncludeSelf<RoomParent>(base.transform);
		int i = 0;
		int count = this.poserHandlers.Count;
		while (i < count)
		{
			RedCorridorPerformanceManager.PoserHandler poserHandler = this.poserHandlers[i];
			if (componentInParent_IncludeSelf != null)
			{
				componentInParent_IncludeSelf.RemoveManagedAnimator(poserHandler.animator);
			}
			if (poserHandler.characterVisualMode != null)
			{
				poserHandler.characterVisualMode.Initialize();
			}
			for (int j = poserHandler.renderers.Count - 1; j >= 0; j--)
			{
				if (!poserHandler.renderers[j].enabled)
				{
					poserHandler.renderers.RemoveAt(j);
				}
			}
			poserHandler.SetActive(false);
			i++;
		}
		int k = 0;
		int count2 = this.roomAudioHandlers.Count;
		while (k < count2)
		{
			this.roomAudioHandlers[k].SetActive(false);
			k++;
		}
	}

	// Token: 0x06000B21 RID: 2849 RVA: 0x0004FC50 File Offset: 0x0004DE50
	public override void VisibleUpdate(float fDeltaTime, Vector3 vLoreleiPlayRoomPosition)
	{
		Vector2 vector = new Vector2(vLoreleiPlayRoomPosition.x, vLoreleiPlayRoomPosition.z);
		int i = 0;
		int count = this.roomAudioHandlers.Count;
		while (i < count)
		{
			RedCorridorPerformanceManager.RoomAudioHandler roomAudioHandler = this.roomAudioHandlers[i];
			RoomAudio roomAudio = roomAudioHandler.roomAudio;
			Vector3 position = roomAudio.transform.position;
			bool flag = Vector2.Distance(new Vector2(position.x, position.z), vector) < roomAudio.falloffMaxDistance;
			if (roomAudioHandler.m_bIsActive != flag)
			{
				roomAudioHandler.SetActive(flag);
			}
			i++;
		}
		int j = 0;
		int count2 = this.poserHandlers.Count;
		while (j < count2)
		{
			RedCorridorPerformanceManager.PoserHandler poserHandler = this.poserHandlers[j];
			bool flag2 = true;
			if ((poserHandler.components & RedCorridorPerformanceManager.PoserComponents.BoundsCollection) != RedCorridorPerformanceManager.PoserComponents.None)
			{
				flag2 = poserHandler.boundsScript.IsInside(vLoreleiPlayRoomPosition);
			}
			else if ((poserHandler.components & RedCorridorPerformanceManager.PoserComponents.ModifierVolume) != RedCorridorPerformanceManager.PoserComponents.None)
			{
				flag2 = poserHandler.modifierVolume.AreChildrenVisible();
			}
			if (flag2 != poserHandler.m_bIsActive)
			{
				poserHandler.SetActive(flag2);
			}
			j++;
		}
	}

	// Token: 0x06000B22 RID: 2850 RVA: 0x0004FD5A File Offset: 0x0004DF5A
	public override void OnEnterRoom()
	{
	}

	// Token: 0x06000B23 RID: 2851 RVA: 0x0004FD5C File Offset: 0x0004DF5C
	public override void OnLeaveRoom()
	{
		this.DisableAll();
	}

	// Token: 0x06000B24 RID: 2852 RVA: 0x0004FD64 File Offset: 0x0004DF64
	public override void OnReset()
	{
		this.DisableAll();
	}

	// Token: 0x06000B25 RID: 2853 RVA: 0x0004FD6C File Offset: 0x0004DF6C
	private void DisableAll()
	{
		int i = 0;
		int count = this.poserHandlers.Count;
		while (i < count)
		{
			RedCorridorPerformanceManager.PoserHandler poserHandler = this.poserHandlers[i];
			if (poserHandler.m_bIsActive)
			{
				poserHandler.SetActive(false);
			}
			i++;
		}
		int j = 0;
		int count2 = this.roomAudioHandlers.Count;
		while (j < count2)
		{
			RedCorridorPerformanceManager.RoomAudioHandler roomAudioHandler = this.roomAudioHandlers[j];
			if (roomAudioHandler.m_bIsActive)
			{
				roomAudioHandler.SetActive(false);
			}
			j++;
		}
	}

	// Token: 0x04000C22 RID: 3106
	public AudioPreset roomAudioPresetToManage;

	// Token: 0x04000C23 RID: 3107
	public List<RedCorridorPerformanceManager.PoserHandler> poserHandlers = new List<RedCorridorPerformanceManager.PoserHandler>();

	// Token: 0x04000C24 RID: 3108
	public List<RedCorridorPerformanceManager.RoomAudioHandler> roomAudioHandlers = new List<RedCorridorPerformanceManager.RoomAudioHandler>();

	// Token: 0x020002FD RID: 765
	public enum PoserComponents
	{
		// Token: 0x040024E3 RID: 9443
		None,
		// Token: 0x040024E4 RID: 9444
		BoundsCollection,
		// Token: 0x040024E5 RID: 9445
		ModifierVolume,
		// Token: 0x040024E6 RID: 9446
		CharacterVisualMode = 4,
		// Token: 0x040024E7 RID: 9447
		GradientCenterOverride = 8
	}

	// Token: 0x020002FE RID: 766
	[Serializable]
	public class PoserHandler
	{
		// Token: 0x06001D40 RID: 7488 RVA: 0x000EA318 File Offset: 0x000E8518
		public void SetActive(bool bValue)
		{
			this.m_bIsActive = bValue;
			this.animator.enabled = this.m_bIsActive;
			if ((this.components & RedCorridorPerformanceManager.PoserComponents.GradientCenterOverride) != RedCorridorPerformanceManager.PoserComponents.None)
			{
				this.gradientCenterOverride.SetActive(this.m_bIsActive);
			}
			int i = 0;
			int count = this.renderers.Count;
			while (i < count)
			{
				this.renderers[i].enabled = this.m_bIsActive;
				i++;
			}
			this.poserScript.SetAllowUpdateIK(this.m_bIsActive);
		}

		// Token: 0x040024E8 RID: 9448
		public RedCorridorPerformanceManager.PoserComponents components;

		// Token: 0x040024E9 RID: 9449
		public Poser poserScript;

		// Token: 0x040024EA RID: 9450
		public Animator animator;

		// Token: 0x040024EB RID: 9451
		public SGBoundsCollection boundsScript;

		// Token: 0x040024EC RID: 9452
		public ModifierVolume modifierVolume;

		// Token: 0x040024ED RID: 9453
		public CharacterVisualMode characterVisualMode;

		// Token: 0x040024EE RID: 9454
		public SGGradientOverlayCenterOverride gradientCenterOverride;

		// Token: 0x040024EF RID: 9455
		public List<Renderer> renderers = new List<Renderer>();

		// Token: 0x040024F0 RID: 9456
		[NonSerialized]
		public bool m_bIsActive;
	}

	// Token: 0x020002FF RID: 767
	[Serializable]
	public class RoomAudioHandler
	{
		// Token: 0x06001D42 RID: 7490 RVA: 0x000EA3AB File Offset: 0x000E85AB
		public void SetActive(bool bValue)
		{
			this.m_bIsActive = bValue;
			this.gameObject.SetActive(this.m_bIsActive);
		}

		// Token: 0x040024F1 RID: 9457
		public RoomAudio roomAudio;

		// Token: 0x040024F2 RID: 9458
		public GameObject gameObject;

		// Token: 0x040024F3 RID: 9459
		[NonSerialized]
		public bool m_bIsActive;
	}
}
