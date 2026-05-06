using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000172 RID: 370
public class PoserHandler
{
	// Token: 0x1700004C RID: 76
	// (get) Token: 0x06001282 RID: 4738 RVA: 0x0009DD08 File Offset: 0x0009BF08
	public static PoserHandler Instance
	{
		get
		{
			if (PoserHandler.l_hInstance == null)
			{
				PoserHandler.l_hInstance = new PoserHandler();
			}
			return PoserHandler.l_hInstance;
		}
	}

	// Token: 0x06001283 RID: 4739 RVA: 0x0009DD20 File Offset: 0x0009BF20
	public void Init()
	{
		this.m_hPoolParentObject = new GameObject("sharedposerpools");
		GameObject gameObject = SGFW.GameLogic.LevelObjectReferenceLookup.gameObject;
		this.m_hPoolParentObject.transform.parent = gameObject.transform;
		this.m_hPoolParentObject.transform.localPosition = new Vector3(0f, 1000f, 0f);
		List<Poser.ID> list = new List<Poser.ID>();
		List<Poser> sceneObjectsOfType = SGHelpers.GetSceneObjectsOfType<Poser>(gameObject.scene, true);
		for (int i = sceneObjectsOfType.Count - 1; i >= 0; i--)
		{
			Poser poser = sceneObjectsOfType[i];
			if (!(poser.settings.sharedPoolPrefab == null) && !list.Contains(poser.poserID))
			{
				list.Add(poser.poserID);
				this.m_hPoserSharedPools.Add(poser.poserID, new PoserSharedPool(poser.poserID, poser.settings, 1, this.m_hPoolParentObject.transform));
			}
		}
	}

	// Token: 0x06001284 RID: 4740 RVA: 0x0009DE17 File Offset: 0x0009C017
	public void OnReset()
	{
	}

	// Token: 0x06001285 RID: 4741 RVA: 0x0009DE19 File Offset: 0x0009C019
	public void OnInteractFlagsChanged(InteractHandler hInteractHandler)
	{
		if (this.OnInteractFlagsChangedCallback != null)
		{
			this.OnInteractFlagsChangedCallback(hInteractHandler, true);
		}
	}

	// Token: 0x06001286 RID: 4742 RVA: 0x0009DE30 File Offset: 0x0009C030
	public bool AllocateSharedHierarchy(Poser hPoser, ref PoserHierarchy hHierarchyScript, ref CharacterVisualMode hHierarchyVisualMode)
	{
		PoserSharedPool poserSharedPool;
		if (this.m_hPoserSharedPools.TryGetValue(hPoser.poserID, out poserSharedPool))
		{
			GameObject instance = poserSharedPool.GetInstance();
			instance.transform.SetPositionAndRotation(hPoser.GetTransform().position, hPoser.GetTransform().rotation);
			hHierarchyScript = instance.GetComponentInChildren<PoserHierarchy>(true);
			hHierarchyVisualMode = instance.GetComponentInChildren<CharacterVisualMode>(true);
			this.m_hActiveShareLookup.Add(hPoser, instance);
			return true;
		}
		return false;
	}

	// Token: 0x06001287 RID: 4743 RVA: 0x0009DE9C File Offset: 0x0009C09C
	public void ReturnSharedHierarchy(Poser hPoser)
	{
		GameObject gameObject;
		if (this.m_hActiveShareLookup.TryGetValue(hPoser, out gameObject))
		{
			PoserSharedPool poserSharedPool;
			if (this.m_hPoserSharedPools.TryGetValue(hPoser.poserID, out poserSharedPool))
			{
				poserSharedPool.ReturnInstance(gameObject);
			}
			this.m_hActiveShareLookup.Remove(hPoser);
		}
	}

	// Token: 0x06001288 RID: 4744 RVA: 0x0009DEE4 File Offset: 0x0009C0E4
	public void OnRoomVisibilityChange(RoomParent hRoom, bool bVisible)
	{
		List<Poser> posersInRoom = hRoom.GetPosersInRoom();
		for (int i = posersInRoom.Count - 1; i >= 0; i--)
		{
			Poser poser = posersInRoom[i];
			if (poser.gameObject.activeInHierarchy)
			{
				if (bVisible)
				{
					poser.OnActivateHierarchy();
				}
				else
				{
					poser.OnDeactivateHierarchy();
				}
			}
		}
	}

	// Token: 0x06001289 RID: 4745 RVA: 0x0009DF34 File Offset: 0x0009C134
	public void ApplyRenderParams()
	{
		foreach (Poser poser in this.m_hActiveShareLookup.Keys)
		{
			poser.ApplyRenderParams();
		}
	}

	// Token: 0x04001655 RID: 5717
	private static PoserHandler l_hInstance;

	// Token: 0x04001656 RID: 5718
	private GameObject m_hPoolParentObject;

	// Token: 0x04001657 RID: 5719
	private Dictionary<Poser, GameObject> m_hActiveShareLookup = new Dictionary<Poser, GameObject>();

	// Token: 0x04001658 RID: 5720
	private Dictionary<Poser.ID, PoserSharedPool> m_hPoserSharedPools = new Dictionary<Poser.ID, PoserSharedPool>();

	// Token: 0x04001659 RID: 5721
	public PoserHandler.InteractFlagsChangedCallback OnInteractFlagsChangedCallback;

	// Token: 0x02000416 RID: 1046
	// (Invoke) Token: 0x06001F2F RID: 7983
	public delegate void InteractFlagsChangedCallback(InteractHandler hInteractHandler, bool bForce);
}
