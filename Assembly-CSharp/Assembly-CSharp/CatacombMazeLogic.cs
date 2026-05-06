using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000115 RID: 277
public class CatacombMazeLogic : MonoBehaviour
{
	// Token: 0x17000049 RID: 73
	// (get) Token: 0x06000D14 RID: 3348 RVA: 0x0005D7E3 File Offset: 0x0005B9E3
	public static CatacombMazeLogic Instance
	{
		get
		{
			return CatacombMazeLogic.l_hInstance;
		}
	}

	// Token: 0x1700004A RID: 74
	// (get) Token: 0x06000D15 RID: 3349 RVA: 0x0005D7EA File Offset: 0x0005B9EA
	public static bool IsInitiated
	{
		get
		{
			return CatacombMazeLogic.l_hInstance != null;
		}
	}

	// Token: 0x06000D16 RID: 3350 RVA: 0x0005D7F8 File Offset: 0x0005B9F8
	public void Init()
	{
		if (CatacombMazeLogic.l_hInstance != null)
		{
			return;
		}
		CatacombMazeLogic.l_hInstance = this;
		for (int i = 0; i < this.mazeTilesInRoom.Length; i++)
		{
			CatacombMazeLogic.TileInRoom tileInRoom = new CatacombMazeLogic.TileInRoom();
			tileInRoom.hGameObject = this.mazeTilesInRoom[i];
			if (tileInRoom.hGameObject != null)
			{
				tileInRoom.hTransform = tileInRoom.hGameObject.transform;
				tileInRoom.hInitialTransform.CopyFromTransform(tileInRoom.hTransform);
			}
			this.m_hTilesInRoom.Add(tileInRoom);
		}
	}

	// Token: 0x06000D17 RID: 3351 RVA: 0x0005D87C File Offset: 0x0005BA7C
	public void RandomizeSolution()
	{
		List<int> list = new List<int>(9) { 0, 1, 2, 3, 4, 5, 6, 7, 8 };
		bool flag = false;
		while (!flag)
		{
			PuzzleViewLogicShared.GetValidatedScramble(list.Count, list, ref this.m_hMazeTileLookup, 1);
			List<int> list2 = new List<int>();
			list2.Add(this.m_hMazeTileLookup[0]);
			list2.Add(this.m_hMazeTileLookup[2]);
			list2.Add(this.m_hMazeTileLookup[6]);
			list2.Add(this.m_hMazeTileLookup[8]);
			int num = 0;
			for (int i = 0; i < list2.Count; i++)
			{
				if (list2[i] <= 2)
				{
					num++;
				}
			}
			flag = num == 3;
		}
		for (int j = 0; j < this.m_hMazeTileLookup.Count; j++)
		{
			CatacombMazeLogic.TileInRoom tileInRoom = this.m_hTilesInRoom[j];
			tileInRoom.bFlipped = false;
			tileInRoom.nRollRotation = 0;
			if (tileInRoom.hGameObject != null)
			{
				tileInRoom.hInitialTransform.CopyToTransform(this.m_hTilesInRoom[this.ResolveMazeTileIndex(j)].hTransform);
			}
		}
		List<int> list3 = new List<int> { 1, 2, 3 };
		List<bool> list4 = new List<bool> { false, false, true };
		list4.Shuffle<bool>();
		list3.Shuffle<int>();
		for (int k = 0; k < 3; k++)
		{
			CatacombMazeLogic.TileInRoom tileInRoom2 = this.m_hTilesInRoom[this.ResolveMazeTileIndex(k)];
			if (list4[k])
			{
				tileInRoom2.bFlipped = true;
				tileInRoom2.hTransform.localScale = new Vector3(-1f, 1f, 1f);
			}
			else
			{
				tileInRoom2.nRollRotation = list3[k];
				tileInRoom2.hTransform.localRotation = Quaternion.Euler(0f, (float)tileInRoom2.nRollRotation * 90f, 0f) * tileInRoom2.hTransform.localRotation;
			}
		}
	}

	// Token: 0x06000D18 RID: 3352 RVA: 0x0005DACA File Offset: 0x0005BCCA
	public int ResolveMazeTileIndex(int nIndex)
	{
		return this.m_hMazeTileLookup.IndexOf(nIndex);
	}

	// Token: 0x06000D19 RID: 3353 RVA: 0x0005DAD8 File Offset: 0x0005BCD8
	public int ResolveMazeTileIndex(int nIndex, out bool bFlipped, out int nRollRotation)
	{
		int num = this.m_hMazeTileLookup.IndexOf(nIndex);
		CatacombMazeLogic.TileInRoom tileInRoom = this.m_hTilesInRoom[num];
		bFlipped = tileInRoom.bFlipped;
		nRollRotation = tileInRoom.nRollRotation;
		return num;
	}

	// Token: 0x04000E35 RID: 3637
	private static CatacombMazeLogic l_hInstance;

	// Token: 0x04000E36 RID: 3638
	[HideInInspector]
	public GameObject[] mazeTilesInRoom = new GameObject[9];

	// Token: 0x04000E37 RID: 3639
	private List<CatacombMazeLogic.TileInRoom> m_hTilesInRoom = new List<CatacombMazeLogic.TileInRoom>();

	// Token: 0x04000E38 RID: 3640
	private List<int> m_hMazeTileLookup = new List<int>(9) { 0, 1, 2, 3, 4, 5, 6, 7, 8 };

	// Token: 0x02000359 RID: 857
	protected class TileInRoom
	{
		// Token: 0x040026B3 RID: 9907
		public bool bFlipped;

		// Token: 0x040026B4 RID: 9908
		public int nRollRotation;

		// Token: 0x040026B5 RID: 9909
		public GameObject hGameObject;

		// Token: 0x040026B6 RID: 9910
		public Transform hTransform;

		// Token: 0x040026B7 RID: 9911
		public SGTransitionData hInitialTransform = new SGTransitionData();
	}
}
