using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000018 RID: 24
public class PoserSharedPool
{
	// Token: 0x060000E9 RID: 233 RVA: 0x00006128 File Offset: 0x00004328
	public PoserSharedPool(Poser.ID nID, PoserSettings hSettings, int nInstances, Transform hParent)
	{
		this.m_nPoserID = nID;
		this.m_hPoserSettings = hSettings;
		this.m_hPoolInstanceParent = hParent;
		this.m_hPoolInstanceTemplate = hSettings.sharedPoolPrefab.GetComponentInChildren<PoserHierarchy>(true).gameObject;
		this.AddInstances(nInstances);
	}

	// Token: 0x060000EA RID: 234 RVA: 0x00006188 File Offset: 0x00004388
	private void AddInstances(int nCount)
	{
		for (int i = 0; i < nCount; i++)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.m_hPoolInstanceTemplate, Vector3.zero, Quaternion.identity);
			gameObject.transform.SetParent(this.m_hPoolInstanceParent, false);
			if (gameObject.name.Contains("(Clone)"))
			{
				gameObject.name = gameObject.name.Replace("(Clone)", "(Shared)");
			}
			PoserHierarchy componentInChildren = gameObject.GetComponentInChildren<PoserHierarchy>(true);
			CharacterVisualMode componentInChildren2 = gameObject.GetComponentInChildren<CharacterVisualMode>(true);
			componentInChildren.Init(this.m_nPoserID, this.m_hPoserSettings, true);
			componentInChildren2.ApplyMode(CharacterVisualMode.Mode.Hide);
			this.m_hPoolInstances.Add(gameObject);
			this.m_hPoolHierarchyScriptLookup.Add(gameObject, componentInChildren);
		}
	}

	// Token: 0x060000EB RID: 235 RVA: 0x00006240 File Offset: 0x00004440
	public GameObject GetInstance()
	{
		if (this.m_hPoolInstances.Count == 0)
		{
			this.AddInstances(1);
		}
		GameObject gameObject = this.m_hPoolInstances.PopAtIndex(this.m_hPoolInstances.Count - 1);
		PoserHierarchy poserHierarchy;
		if (this.m_hPoolHierarchyScriptLookup.TryGetValue(gameObject, out poserHierarchy))
		{
			poserHierarchy.GetAnimator().enabled = true;
		}
		return gameObject;
	}

	// Token: 0x060000EC RID: 236 RVA: 0x0000629C File Offset: 0x0000449C
	public void ReturnInstance(GameObject hInstance)
	{
		if (hInstance == null)
		{
			return;
		}
		hInstance.transform.localPosition = Vector3.zero;
		hInstance.transform.localRotation = Quaternion.identity;
		PoserHierarchy poserHierarchy;
		if (this.m_hPoolHierarchyScriptLookup.TryGetValue(hInstance, out poserHierarchy))
		{
			poserHierarchy.GetAnimator().enabled = false;
		}
		this.m_hPoolInstances.Add(hInstance);
	}

	// Token: 0x040000D8 RID: 216
	private Poser.ID m_nPoserID;

	// Token: 0x040000D9 RID: 217
	private PoserSettings m_hPoserSettings;

	// Token: 0x040000DA RID: 218
	private Transform m_hPoolInstanceParent;

	// Token: 0x040000DB RID: 219
	private GameObject m_hPoolInstanceTemplate;

	// Token: 0x040000DC RID: 220
	private List<GameObject> m_hPoolInstances = new List<GameObject>();

	// Token: 0x040000DD RID: 221
	private Dictionary<GameObject, PoserHierarchy> m_hPoolHierarchyScriptLookup = new Dictionary<GameObject, PoserHierarchy>();
}
