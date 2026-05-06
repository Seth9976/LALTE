using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020000FE RID: 254
public class InteractFlagResponder : MonoBehaviour
{
	// Token: 0x06000C5D RID: 3165 RVA: 0x0005938C File Offset: 0x0005758C
	public InteractFlagResponder.FlagAction Runtime_GetOrAddFlagAction(string sFlag)
	{
		int i = 0;
		int count = this.flagActions.Count;
		while (i < count)
		{
			if (this.flagActions[i].flag == sFlag)
			{
				return this.flagActions[i];
			}
			i++;
		}
		InteractFlagResponder.FlagAction flagAction = new InteractFlagResponder.FlagAction();
		flagAction.flag = sFlag;
		this.flagActions.Add(flagAction);
		return flagAction;
	}

	// Token: 0x06000C5E RID: 3166 RVA: 0x000593F1 File Offset: 0x000575F1
	public static void OnUnload()
	{
		InteractFlagResponder.l_hPendingFlagActionAnimators.Clear();
	}

	// Token: 0x06000C5F RID: 3167 RVA: 0x00059400 File Offset: 0x00057600
	public static void FlushPendingAnimatorChanges()
	{
		for (int i = InteractFlagResponder.l_hPendingFlagActionAnimators.Count - 1; i >= 0; i--)
		{
			if (InteractFlagResponder.l_hPendingFlagActionAnimators[i].ApplyAnimator())
			{
				InteractFlagResponder.l_hPendingFlagActionAnimators.RemoveAt(i);
			}
		}
	}

	// Token: 0x06000C60 RID: 3168 RVA: 0x00059441 File Offset: 0x00057641
	public bool IsGroupedNodeResponder()
	{
		return this.m_bIsGroupedNodeResponder;
	}

	// Token: 0x06000C61 RID: 3169 RVA: 0x0005944C File Offset: 0x0005764C
	public void OnInteractFlagsChanged(InteractHandler hInteractHandler, bool bForce)
	{
		int i = 0;
		int count = this.flagActions.Count;
		while (i < count)
		{
			this.flagActions[i].ApplyState(hInteractHandler, bForce);
			i++;
		}
	}

	// Token: 0x06000C62 RID: 3170 RVA: 0x00059484 File Offset: 0x00057684
	public static void CreateGroupedResponderFromScene(Scene hScene, Transform hParent, string sName, bool bDeleteComponents)
	{
		List<NodeInteractFlagResponder> list = new List<NodeInteractFlagResponder>();
		SGHelpers.GetSceneObjectsOfType<NodeInteractFlagResponder>(hScene, list, true);
		if (list.Count != 0)
		{
			GameObject gameObject = new GameObject(sName);
			InteractFlagResponder interactFlagResponder = gameObject.AddComponent<InteractFlagResponder>();
			interactFlagResponder.m_bIsGroupedNodeResponder = true;
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (NodeInteractFlagResponder nodeInteractFlagResponder in list)
			{
				if (string.IsNullOrEmpty(nodeInteractFlagResponder.flag))
				{
					if (bDeleteComponents)
					{
						if (Application.isPlaying)
						{
							global::UnityEngine.Object.Destroy(nodeInteractFlagResponder);
						}
						else
						{
							global::UnityEngine.Object.DestroyImmediate(nodeInteractFlagResponder);
						}
					}
				}
				else
				{
					int count;
					if (!dictionary.TryGetValue(nodeInteractFlagResponder.flag, out count))
					{
						count = interactFlagResponder.flagActions.Count;
						InteractFlagResponder.FlagAction flagAction = new InteractFlagResponder.FlagAction();
						flagAction.flag = nodeInteractFlagResponder.flag;
						interactFlagResponder.flagActions.Add(flagAction);
						dictionary.Add(nodeInteractFlagResponder.flag, count);
					}
					if (nodeInteractFlagResponder.mode == NodeInteractFlagResponder.ReponderMode.Activated)
					{
						interactFlagResponder.flagActions[count].activateGameObjects.Add(nodeInteractFlagResponder.gameObject);
					}
					else
					{
						interactFlagResponder.flagActions[count].deactivateGameObjects.Add(nodeInteractFlagResponder.gameObject);
					}
					if (bDeleteComponents)
					{
						if (Application.isPlaying)
						{
							global::UnityEngine.Object.Destroy(nodeInteractFlagResponder);
						}
						else
						{
							global::UnityEngine.Object.DestroyImmediate(nodeInteractFlagResponder);
						}
					}
				}
			}
			if (hParent != null)
			{
				interactFlagResponder.transform.SetParent(hParent, false);
				return;
			}
			SceneManager.MoveGameObjectToScene(gameObject, hScene);
		}
	}

	// Token: 0x06000C63 RID: 3171 RVA: 0x00059608 File Offset: 0x00057808
	public void GroupRespondersFromHierarchy()
	{
		if (Application.isPlaying)
		{
			NodeInteractFlagResponder[] componentsInChildren = base.GetComponentsInChildren<NodeInteractFlagResponder>(true);
			if (componentsInChildren.Length != 0)
			{
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				foreach (NodeInteractFlagResponder nodeInteractFlagResponder in componentsInChildren)
				{
					if (string.IsNullOrEmpty(nodeInteractFlagResponder.flag))
					{
						global::UnityEngine.Object.Destroy(nodeInteractFlagResponder);
					}
					else
					{
						int count;
						if (!dictionary.TryGetValue(nodeInteractFlagResponder.flag, out count))
						{
							count = this.flagActions.Count;
							InteractFlagResponder.FlagAction flagAction = new InteractFlagResponder.FlagAction();
							flagAction.flag = nodeInteractFlagResponder.flag;
							this.flagActions.Add(flagAction);
							dictionary.Add(nodeInteractFlagResponder.flag, count);
						}
						if (nodeInteractFlagResponder.mode == NodeInteractFlagResponder.ReponderMode.Activated)
						{
							this.flagActions[count].activateGameObjects.Add(nodeInteractFlagResponder.gameObject);
						}
						else
						{
							this.flagActions[count].deactivateGameObjects.Add(nodeInteractFlagResponder.gameObject);
						}
						global::UnityEngine.Object.Destroy(nodeInteractFlagResponder);
					}
				}
			}
		}
	}

	// Token: 0x04000D70 RID: 3440
	private static List<InteractFlagResponder.FlagAction> l_hPendingFlagActionAnimators = new List<InteractFlagResponder.FlagAction>(16);

	// Token: 0x04000D71 RID: 3441
	public List<InteractFlagResponder.FlagAction> flagActions = new List<InteractFlagResponder.FlagAction>();

	// Token: 0x04000D72 RID: 3442
	private bool m_bIsGroupedNodeResponder;

	// Token: 0x02000341 RID: 833
	[Serializable]
	public class FlagAction
	{
		// Token: 0x06001DD0 RID: 7632 RVA: 0x000ED53C File Offset: 0x000EB73C
		public void ApplyState(InteractHandler hInteractHandler, bool bForce)
		{
			bool flag = hInteractHandler.HasFlag(this.flag);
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
				this.ApplyAnimator();
			}
		}

		// Token: 0x06001DD1 RID: 7633 RVA: 0x000ED604 File Offset: 0x000EB804
		public bool ApplyAnimator()
		{
			if (string.IsNullOrEmpty(this.enableAnimationLayer) || !(this.animator != null))
			{
				return true;
			}
			if (this.animator.isInitialized)
			{
				int layerIndex = this.animator.GetLayerIndex(this.enableAnimationLayer);
				float num = (this.m_bCurrentState ? 1f : 0f);
				if (layerIndex != -1)
				{
					this.animator.SetLayerWeight(layerIndex, num);
				}
				this.m_bHasPendingAnimatorApply = false;
				return true;
			}
			if (!this.m_bHasPendingAnimatorApply)
			{
				InteractFlagResponder.l_hPendingFlagActionAnimators.Add(this);
				this.m_bHasPendingAnimatorApply = true;
			}
			return false;
		}

		// Token: 0x0400265B RID: 9819
		public string flag;

		// Token: 0x0400265C RID: 9820
		public List<GameObject> activateGameObjects = new List<GameObject>();

		// Token: 0x0400265D RID: 9821
		public List<GameObject> deactivateGameObjects = new List<GameObject>();

		// Token: 0x0400265E RID: 9822
		public string enableAnimationLayer;

		// Token: 0x0400265F RID: 9823
		public Animator animator;

		// Token: 0x04002660 RID: 9824
		private bool m_bCurrentState;

		// Token: 0x04002661 RID: 9825
		private bool m_bHasPendingAnimatorApply;
	}
}
