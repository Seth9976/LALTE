using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000E6 RID: 230
[DisallowMultipleComponent]
public class WordInputLogic : MonoBehaviour
{
	// Token: 0x17000046 RID: 70
	// (get) Token: 0x06000B2F RID: 2863 RVA: 0x000503F1 File Offset: 0x0004E5F1
	public static WordInputLogic Instance
	{
		get
		{
			return WordInputLogic.l_hInstance;
		}
	}

	// Token: 0x17000047 RID: 71
	// (get) Token: 0x06000B30 RID: 2864 RVA: 0x000503F8 File Offset: 0x0004E5F8
	public static bool IsInitiated
	{
		get
		{
			return WordInputLogic.l_hInstance != null;
		}
	}

	// Token: 0x06000B31 RID: 2865 RVA: 0x00050405 File Offset: 0x0004E605
	public void Init()
	{
		if (WordInputLogic.l_hInstance != null)
		{
			return;
		}
		WordInputLogic.l_hInstance = this;
	}

	// Token: 0x06000B32 RID: 2866 RVA: 0x0005041C File Offset: 0x0004E61C
	public void OnInitComplete()
	{
		for (int i = 0; i < this.solutionWords.Count; i++)
		{
			WordInputLogic.RandomWord randomWord = this.solutionWords[i];
			if (randomWord.solvedInteract != null)
			{
				Interact solvedInteract = randomWord.solvedInteract;
				solvedInteract.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(solvedInteract.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBeginCallback));
				this.m_hSolutionWordLookup.Add(randomWord.solvedInteract, randomWord);
			}
			Interact interact;
			if (randomWord.contemplatePrefab != null && InteractHandler.Instance.GetDynamicInteractFromPrefab(randomWord.contemplatePrefab, out interact))
			{
				randomWord.contemplateInteract = interact;
				Interact contemplateInteract = randomWord.contemplateInteract;
				contemplateInteract.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(contemplateInteract.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBeginCallback));
				this.m_hSolutionWordLookup.Add(randomWord.contemplateInteract, randomWord);
			}
		}
	}

	// Token: 0x06000B33 RID: 2867 RVA: 0x000504FB File Offset: 0x0004E6FB
	public void OnReset()
	{
		this.m_nReplaceCutsceneMemoryIndex = -1;
		this.m_bReplaceCutsceneMemoryPending = false;
	}

	// Token: 0x06000B34 RID: 2868 RVA: 0x0005050B File Offset: 0x0004E70B
	public void OnDestroy()
	{
		if (WordInputLogic.l_hInstance == this)
		{
			WordInputLogic.l_hInstance = null;
		}
	}

	// Token: 0x06000B35 RID: 2869 RVA: 0x00050520 File Offset: 0x0004E720
	public void RandomizeSolution()
	{
		this.m_hRandomWordTags.Clear();
		this.m_hRandomWordTexts.Clear();
		List<int> list = new List<int>(9) { 0, 1, 2, 3, 4, 5, 6, 7, 8 };
		list.Shuffle<int>();
		for (int i = 0; i < this.solutionWords.Count; i++)
		{
			WordInputLogic.RandomWord randomWord = this.solutionWords[i];
			randomWord.randomIndex = global::UnityEngine.Random.Range(0, randomWord.possibleWords.Count);
			randomWord.randomMemoryIndex = list[i];
			if (!string.IsNullOrEmpty(randomWord.resolveTag))
			{
				this.m_hRandomWordTags.Add(randomWord.resolveTag);
				this.m_hRandomWordTexts.Add(randomWord.GetText());
			}
		}
	}

	// Token: 0x06000B36 RID: 2870 RVA: 0x00050608 File Offset: 0x0004E808
	public bool CheckTextTag(char cFirstTagCharacter, string sText, int nStringIndex, ref string sTagOut)
	{
		for (int i = 0; i < this.m_hRandomWordTags.Count; i++)
		{
			if (InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, this.m_hRandomWordTags[i], ref sTagOut))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000B37 RID: 2871 RVA: 0x00050648 File Offset: 0x0004E848
	public bool ResolveTag(string sTag, ref string sText)
	{
		int num = this.m_hRandomWordTags.IndexOf(sTag);
		if (num != -1)
		{
			sText = this.m_hRandomWordTexts[num];
			return true;
		}
		return false;
	}

	// Token: 0x06000B38 RID: 2872 RVA: 0x00050678 File Offset: 0x0004E878
	public bool TrySolution(string sInput, out Interact hInteract)
	{
		hInteract = this.failedInteract;
		int i = 0;
		while (i < this.solutionWords.Count)
		{
			WordInputLogic.RandomWord randomWord = this.solutionWords[i];
			if (randomWord.Equals(sInput))
			{
				if (randomWord.solvedInteract != null && !randomWord.solvedInteract.HasBeenShown())
				{
					hInteract = randomWord.solvedInteract;
					break;
				}
				break;
			}
			else
			{
				i++;
			}
		}
		return hInteract != null;
	}

	// Token: 0x06000B39 RID: 2873 RVA: 0x000506E8 File Offset: 0x0004E8E8
	public void OnInteractBeginCallback(Interact hInteract)
	{
		WordInputLogic.RandomWord randomWord;
		if (this.m_hSolutionWordLookup.TryGetValue(hInteract, out randomWord))
		{
			this.m_bReplaceCutsceneMemoryPending = true;
			this.m_nReplaceCutsceneMemoryIndex = randomWord.randomMemoryIndex;
		}
	}

	// Token: 0x06000B3A RID: 2874 RVA: 0x00050718 File Offset: 0x0004E918
	public void OnPassiveUpdate(float fDeltaTime, float fSmoothDeltaTime)
	{
		List<CutsceneObject> list;
		if (this.m_bReplaceCutsceneMemoryPending && CutsceneHandler.Instance.IsForegroundCutsceneInProgress() && CutsceneHandler.Instance.GetRunningCutsceneObjects(out list))
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].m_runtimeData != null)
				{
					for (int j = 0; j < WordInputLogic.l_hCutsceneObjectNames.Length; j++)
					{
						Transform transform;
						if (list[i].m_runtimeData.GetTransformReference(WordInputLogic.l_hCutsceneObjectNames[j], out transform))
						{
							this.m_bReplaceCutsceneMemoryPending = false;
							int num = this.m_nReplaceCutsceneMemoryIndex * 4 + j;
							MeshFilter component = transform.GetComponent<MeshFilter>();
							if (component != null)
							{
								component.sharedMesh = this.solutionMemoryMeshes[num];
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x04000C31 RID: 3121
	private static WordInputLogic l_hInstance;

	// Token: 0x04000C32 RID: 3122
	[HideInInspector]
	public string puzzleDescription = string.Empty;

	// Token: 0x04000C33 RID: 3123
	[HideInInspector]
	public string solutionDescription = string.Empty;

	// Token: 0x04000C34 RID: 3124
	[HideInInspector]
	public FuzzyLogic.RandomSolution randomSolution;

	// Token: 0x04000C35 RID: 3125
	public Interact failedInteract;

	// Token: 0x04000C36 RID: 3126
	[Header("Solved")]
	public List<WordInputLogic.RandomWord> solutionWords = new List<WordInputLogic.RandomWord>();

	// Token: 0x04000C37 RID: 3127
	public List<Mesh> solutionMemoryMeshes = new List<Mesh>();

	// Token: 0x04000C38 RID: 3128
	private List<string> m_hRandomWordTags = new List<string>(16);

	// Token: 0x04000C39 RID: 3129
	private List<string> m_hRandomWordTexts = new List<string>(16);

	// Token: 0x04000C3A RID: 3130
	private int m_nReplaceCutsceneMemoryIndex = -1;

	// Token: 0x04000C3B RID: 3131
	private bool m_bReplaceCutsceneMemoryPending;

	// Token: 0x04000C3C RID: 3132
	private Dictionary<Interact, WordInputLogic.RandomWord> m_hSolutionWordLookup = new Dictionary<Interact, WordInputLogic.RandomWord>();

	// Token: 0x04000C3D RID: 3133
	private static readonly string[] l_hCutsceneObjectNames = new string[] { "OldMemory_A", "OldMemory_B", "OldMemory_C", "OldMemory_D" };

	// Token: 0x02000303 RID: 771
	[Serializable]
	public class RandomWord
	{
		// Token: 0x06001D49 RID: 7497 RVA: 0x000EA485 File Offset: 0x000E8685
		public string GetText()
		{
			if (this.randomIndex < this.possibleWords.Count)
			{
				return this.possibleWords[this.randomIndex];
			}
			return this.resolveTag;
		}

		// Token: 0x06001D4A RID: 7498 RVA: 0x000EA4B2 File Offset: 0x000E86B2
		public int GetMemoryIndex()
		{
			return this.randomMemoryIndex;
		}

		// Token: 0x06001D4B RID: 7499 RVA: 0x000EA4BA File Offset: 0x000E86BA
		public bool Equals(string sWord)
		{
			return this.randomIndex < this.possibleWords.Count && this.possibleWords[this.randomIndex].Equals(sWord, StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x040024F9 RID: 9465
		[NonSerialized]
		public int randomIndex;

		// Token: 0x040024FA RID: 9466
		[NonSerialized]
		public int randomMemoryIndex;

		// Token: 0x040024FB RID: 9467
		[NonSerialized]
		public Interact contemplateInteract;

		// Token: 0x040024FC RID: 9468
		public Interact solvedInteract;

		// Token: 0x040024FD RID: 9469
		public GameObject contemplatePrefab;

		// Token: 0x040024FE RID: 9470
		public string resolveTag = string.Empty;

		// Token: 0x040024FF RID: 9471
		public List<string> possibleWords = new List<string>();
	}
}
