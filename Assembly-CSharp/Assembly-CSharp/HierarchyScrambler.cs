using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000D7 RID: 215
public class HierarchyScrambler : MonoBehaviour
{
	// Token: 0x06000A5E RID: 2654 RVA: 0x00047714 File Offset: 0x00045914
	public void Init()
	{
		for (int i = 0; i < this.scrambleObjects.Count; i++)
		{
			SGTransitionData sgtransitionData = new SGTransitionData();
			if (this.scrambleObjects[i] != null)
			{
				sgtransitionData.CopyFromTransform(this.scrambleObjects[i].transform);
			}
			this.m_hInitialTransforms.Add(sgtransitionData);
		}
	}

	// Token: 0x06000A5F RID: 2655 RVA: 0x00047774 File Offset: 0x00045974
	public void RandomizeSolution(int nRandomSeed)
	{
		global::UnityEngine.Random.InitState(nRandomSeed);
		List<int> list = new List<int>();
		for (int i = 0; i < this.scrambleObjects.Count; i++)
		{
			list.Add(i);
		}
		if (list.Count < 5)
		{
			list.Shuffle<int>();
			this.m_hRandomOrder.Clear();
			this.m_hRandomOrder.AddRange(list);
		}
		else
		{
			PuzzleViewLogicShared.GetValidatedScramble(list.Count, list, ref this.m_hRandomOrder, 2);
		}
		for (int j = 0; j < this.m_hRandomOrder.Count; j++)
		{
			this.m_hInitialTransforms[this.m_hRandomOrder[j]].CopyToTransform(this.scrambleObjects[j].transform);
		}
	}

	// Token: 0x04000B0D RID: 2829
	public List<GameObject> scrambleObjects = new List<GameObject>();

	// Token: 0x04000B0E RID: 2830
	private List<int> m_hRandomOrder = new List<int>();

	// Token: 0x04000B0F RID: 2831
	private List<SGTransitionData> m_hInitialTransforms = new List<SGTransitionData>(10);
}
