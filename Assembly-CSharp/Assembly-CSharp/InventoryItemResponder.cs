using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000103 RID: 259
public class InventoryItemResponder : MonoBehaviour
{
	// Token: 0x06000C86 RID: 3206 RVA: 0x0005A411 File Offset: 0x00058611
	public bool IsGroupedNodeResponder()
	{
		return this.m_bIsGroupedNodeResponder;
	}

	// Token: 0x06000C87 RID: 3207 RVA: 0x0005A41C File Offset: 0x0005861C
	public void OnInventoryChanged(InteractHandler hInteractHandler, bool bForce)
	{
		int i = 0;
		int count = this.inventoryItemActions.Count;
		while (i < count)
		{
			this.inventoryItemActions[i].ApplyState(hInteractHandler, bForce);
			i++;
		}
	}

	// Token: 0x06000C88 RID: 3208 RVA: 0x0005A454 File Offset: 0x00058654
	public static void CreateGroupedResponderFromScene(Scene hScene, Transform hParent, string sName, bool bDeleteComponents)
	{
		List<NodeInventoryItemResponder> list = new List<NodeInventoryItemResponder>();
		SGHelpers.GetSceneObjectsOfType<NodeInventoryItemResponder>(hScene, list, true);
		if (list.Count != 0)
		{
			GameObject gameObject = new GameObject(sName);
			InventoryItemResponder inventoryItemResponder = gameObject.AddComponent<InventoryItemResponder>();
			inventoryItemResponder.m_bIsGroupedNodeResponder = true;
			Dictionary<InventoryItem, int> dictionary = new Dictionary<InventoryItem, int>();
			foreach (NodeInventoryItemResponder nodeInventoryItemResponder in list)
			{
				if (nodeInventoryItemResponder.inventoryItem == null)
				{
					if (bDeleteComponents)
					{
						if (Application.isPlaying)
						{
							global::UnityEngine.Object.Destroy(nodeInventoryItemResponder);
						}
						else
						{
							global::UnityEngine.Object.DestroyImmediate(nodeInventoryItemResponder);
						}
					}
				}
				else
				{
					int count;
					if (!dictionary.TryGetValue(nodeInventoryItemResponder.inventoryItem, out count))
					{
						count = inventoryItemResponder.inventoryItemActions.Count;
						InventoryItemResponder.InventoryItemAction inventoryItemAction = new InventoryItemResponder.InventoryItemAction();
						inventoryItemAction.inventoryItem = nodeInventoryItemResponder.inventoryItem;
						inventoryItemResponder.inventoryItemActions.Add(inventoryItemAction);
						dictionary.Add(nodeInventoryItemResponder.inventoryItem, count);
					}
					if (nodeInventoryItemResponder.mode == NodeInventoryItemResponder.ReponderMode.Activated)
					{
						inventoryItemResponder.inventoryItemActions[count].activateGameObjects.Add(nodeInventoryItemResponder.gameObject);
					}
					else
					{
						inventoryItemResponder.inventoryItemActions[count].deactivateGameObjects.Add(nodeInventoryItemResponder.gameObject);
					}
					if (bDeleteComponents)
					{
						if (Application.isPlaying)
						{
							global::UnityEngine.Object.Destroy(nodeInventoryItemResponder);
						}
						else
						{
							global::UnityEngine.Object.DestroyImmediate(nodeInventoryItemResponder);
						}
					}
				}
			}
			if (hParent != null)
			{
				inventoryItemResponder.transform.SetParent(hParent, false);
				return;
			}
			SceneManager.MoveGameObjectToScene(gameObject, hScene);
		}
	}

	// Token: 0x04000D98 RID: 3480
	public List<InventoryItemResponder.InventoryItemAction> inventoryItemActions = new List<InventoryItemResponder.InventoryItemAction>();

	// Token: 0x04000D99 RID: 3481
	private bool m_bIsGroupedNodeResponder;

	// Token: 0x02000344 RID: 836
	[Serializable]
	public class InventoryItemAction
	{
		// Token: 0x06001DD5 RID: 7637 RVA: 0x000ED7F0 File Offset: 0x000EB9F0
		public void ApplyState(InteractHandler hInteractHandler, bool bForce)
		{
			bool flag = hInteractHandler.HasItem(this.inventoryItem);
			if (flag != this.m_bCurrentState || bForce)
			{
				this.m_bCurrentState = flag;
				int i = 0;
				int count = this.activateGameObjects.Count;
				while (i < count)
				{
					if (this.activateGameObjects[i] != null)
					{
						this.activateGameObjects[i].SetActive(this.m_bCurrentState);
					}
					i++;
				}
				int j = 0;
				int count2 = this.deactivateGameObjects.Count;
				while (j < count2)
				{
					if (this.deactivateGameObjects[j] != null)
					{
						this.deactivateGameObjects[j].SetActive(!this.m_bCurrentState);
					}
					j++;
				}
			}
		}

		// Token: 0x0400266F RID: 9839
		public InventoryItem inventoryItem;

		// Token: 0x04002670 RID: 9840
		public List<GameObject> activateGameObjects = new List<GameObject>();

		// Token: 0x04002671 RID: 9841
		public List<GameObject> deactivateGameObjects = new List<GameObject>();

		// Token: 0x04002672 RID: 9842
		private bool m_bCurrentState;
	}
}
