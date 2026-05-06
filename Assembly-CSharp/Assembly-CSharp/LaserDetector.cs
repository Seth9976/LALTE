using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000DB RID: 219
[DisallowMultipleComponent]
public class LaserDetector : MonoBehaviour
{
	// Token: 0x06000A7A RID: 2682 RVA: 0x00047DFC File Offset: 0x00045FFC
	public void Init()
	{
		this.m_hParentObject = base.gameObject;
		for (int i = 0; i < this.m_hParentObject.transform.childCount; i++)
		{
			this.m_hChildObjects.Add(this.m_hParentObject.transform.GetChild(i).gameObject);
		}
	}

	// Token: 0x06000A7B RID: 2683 RVA: 0x00047E51 File Offset: 0x00046051
	public bool IsActive()
	{
		if (this.isMazeManDetector)
		{
			return this.m_hParentObject.activeInHierarchy && MazeManLogic.IsInitiated && MazeManLogic.Instance.IsMazeManSpawnPending();
		}
		return this.m_hParentObject.activeInHierarchy;
	}

	// Token: 0x06000A7C RID: 2684 RVA: 0x00047E88 File Offset: 0x00046088
	public void OnTriggerReact(ReactPreset hReactPreset)
	{
		if (hReactPreset != null)
		{
			ReactHandler reactHandler = SGFW.GameLogic.LevelLogic.GetReactHandler();
			for (int i = 0; i < this.m_hChildObjects.Count; i++)
			{
				reactHandler.RequestEvents(this.m_hChildObjects[i], hReactPreset, 0f, false, true, false, true);
			}
		}
	}

	// Token: 0x04000B1A RID: 2842
	public float falloffMinDistance = 0.75f;

	// Token: 0x04000B1B RID: 2843
	public float falloffMaxDistance = 5f;

	// Token: 0x04000B1C RID: 2844
	[Space(10f)]
	public bool isMazeManDetector;

	// Token: 0x04000B1D RID: 2845
	private GameObject m_hParentObject;

	// Token: 0x04000B1E RID: 2846
	private List<GameObject> m_hChildObjects = new List<GameObject>();
}
