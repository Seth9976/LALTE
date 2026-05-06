using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000162 RID: 354
public class SceneProcessor
{
	// Token: 0x06001154 RID: 4436 RVA: 0x0008E8E3 File Offset: 0x0008CAE3
	public SceneProcessor(Scene hScene)
	{
		this.m_hScene = hScene;
	}

	// Token: 0x06001155 RID: 4437 RVA: 0x0008E8F2 File Offset: 0x0008CAF2
	private static int RoomParentSorter(RoomParent hLeft, RoomParent hRight)
	{
		return string.Compare(hLeft.name, hRight.name, true);
	}

	// Token: 0x06001156 RID: 4438 RVA: 0x0008E908 File Offset: 0x0008CB08
	public List<RoomParent> InitRoomParents(SaveGameObjectLookup hLevelObjectReferenceLookup)
	{
		List<RoomParent> sceneObjectsOfType = SGHelpers.GetSceneObjectsOfType<RoomParent>(this.m_hScene, true);
		AstarPath astarPath = null;
		using (List<AstarPath>.Enumerator enumerator = SGHelpers.GetSceneObjectsOfType<AstarPath>(this.m_hScene, true).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				astarPath = enumerator.Current;
			}
		}
		sceneObjectsOfType.Sort(new Comparison<RoomParent>(SceneProcessor.RoomParentSorter));
		for (int i = 0; i < sceneObjectsOfType.Count; i++)
		{
			sceneObjectsOfType[i].SetAstarPathInstance(astarPath);
		}
		for (int j = 0; j < sceneObjectsOfType.Count; j++)
		{
			int num = j + 1;
			RoomParent roomParent = sceneObjectsOfType[j];
			if (hLevelObjectReferenceLookup != null)
			{
				int roomParentID = hLevelObjectReferenceLookup.GetRoomParentID(roomParent);
				if (roomParentID != 0)
				{
					num = roomParentID;
				}
			}
			roomParent.Init(num);
		}
		Physics.SyncTransforms();
		return sceneObjectsOfType;
	}

	// Token: 0x06001157 RID: 4439 RVA: 0x0008E9EC File Offset: 0x0008CBEC
	public void GetObservers(out List<Observer> hObserverList)
	{
		hObserverList = new List<Observer>(SGHelpers.GetSceneObjectsOfType<Observer>(this.m_hScene, true));
	}

	// Token: 0x06001158 RID: 4440 RVA: 0x0008EA04 File Offset: 0x0008CC04
	public void InitObservers(List<Observer> hObserverList)
	{
		for (int i = 0; i < hObserverList.Count; i++)
		{
			hObserverList[i].Init();
		}
	}

	// Token: 0x06001159 RID: 4441 RVA: 0x0008EA2E File Offset: 0x0008CC2E
	public void GetObjectsOfType<ComponentType>(out List<ComponentType> hListOfComponents)
	{
		hListOfComponents = SGHelpers.GetSceneObjectsOfType<ComponentType>(this.m_hScene, true);
	}

	// Token: 0x0600115A RID: 4442 RVA: 0x0008EA3E File Offset: 0x0008CC3E
	public void GetMiniViewScreens(out List<MiniViewScreen> hMiniViewScreenList)
	{
		hMiniViewScreenList = SGHelpers.GetSceneObjectsOfType<MiniViewScreen>(this.m_hScene, true);
	}

	// Token: 0x0600115B RID: 4443 RVA: 0x0008EA4E File Offset: 0x0008CC4E
	public void MoveGameObjectToScene(GameObject hGameObject)
	{
		SceneManager.MoveGameObjectToScene(hGameObject, this.m_hScene);
	}

	// Token: 0x0400142C RID: 5164
	private Scene m_hScene;
}
