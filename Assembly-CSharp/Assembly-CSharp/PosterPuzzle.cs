using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x02000112 RID: 274
public class PosterPuzzle : MonoBehaviour
{
	// Token: 0x06000CF1 RID: 3313 RVA: 0x0005C548 File Offset: 0x0005A748
	public void RandomizeSolution(bool bClearExclude = false)
	{
		if (bClearExclude)
		{
			PosterPuzzle.l_hExcludeList.Clear();
			PosterPuzzle.l_hUsedPosterIDs.Clear();
		}
		for (int i = 0; i < this.m_hPostersInScene.Count; i++)
		{
			GameObject gameObject = this.m_hPostersInScene[i];
			if (gameObject != null)
			{
				Interact interact;
				if (gameObject.TryGetComponent<Interact>(out interact))
				{
					interact.CancelHighlight(true);
					InteractHandler.Instance.OnDestroyInteract(interact);
				}
				global::UnityEngine.Object.Destroy(gameObject);
			}
		}
		this.m_hPostersInScene.Clear();
		this.m_hActivePosters[0] = null;
		this.m_hActivePosters[1] = null;
		switch (this.puzzleMode)
		{
		case PosterPuzzle.Mode.ReversedOrUpSideDown:
			if (!PosterPuzzle.l_hUsedPosterIDs.Contains(PosterConfig.Poster.ID.Reversed) && !PosterPuzzle.l_hUsedPosterIDs.Contains(PosterConfig.Poster.ID.UpSideDown))
			{
				if (global::UnityEngine.Random.value > 0.5f)
				{
					this.RandomizePoster(PosterConfig.Poster.ID.Reversed, ref this.m_hActivePosters[0]);
				}
				else
				{
					this.RandomizePoster(PosterConfig.Poster.ID.UpSideDown, ref this.m_hActivePosters[0]);
				}
			}
			else if (!PosterPuzzle.l_hUsedPosterIDs.Contains(PosterConfig.Poster.ID.Reversed))
			{
				this.RandomizePoster(PosterConfig.Poster.ID.Reversed, ref this.m_hActivePosters[0]);
			}
			else
			{
				this.RandomizePoster(PosterConfig.Poster.ID.UpSideDown, ref this.m_hActivePosters[0]);
			}
			break;
		case PosterPuzzle.Mode.Plus:
			this.RandomizePoster(PosterConfig.Poster.ID.Normal, ref this.m_hActivePosters[0]);
			this.RandomizePoster(PosterConfig.Poster.ID.Normal, ref this.m_hActivePosters[1]);
			break;
		case PosterPuzzle.Mode.Shuffled:
			this.RandomizePoster(PosterConfig.Poster.ID.Shuffled, ref this.m_hActivePosters[0]);
			break;
		case PosterPuzzle.Mode.HalfAndHalf:
			this.RandomizePoster(PosterConfig.Poster.ID.Half, ref this.m_hActivePosters[0]);
			this.RandomizePoster(PosterConfig.Poster.ID.Half, ref this.m_hActivePosters[1]);
			break;
		}
		this.InstantiatePosterInScene(this.m_hActivePosters[0], this.posterOne);
		this.InstantiatePosterInScene(this.m_hActivePosters[1], this.posterTwo);
	}

	// Token: 0x06000CF2 RID: 3314 RVA: 0x0005C714 File Offset: 0x0005A914
	public static bool CheckTextTag(char cFirstTagCharacter, string sText, int nStringIndex, ref string sTagOut)
	{
		if (cFirstTagCharacter == 'P')
		{
			if (InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, PosterPuzzle.POSTER_START_QUOTE, ref sTagOut))
			{
				return true;
			}
			if (InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, PosterPuzzle.POSTER_END_QUOTE, ref sTagOut))
			{
				return true;
			}
			if (InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, PosterPuzzle.PRINT_POSTER_START_QUOTE, ref sTagOut))
			{
				return true;
			}
			if (InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, PosterPuzzle.PRINT_POSTER_END_QUOTE, ref sTagOut))
			{
				return true;
			}
			if (InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, PosterPuzzle.POSTER_AP, ref sTagOut))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000CF3 RID: 3315 RVA: 0x0005C784 File Offset: 0x0005A984
	public static bool ResolveTag(string sTag, ref string sContent)
	{
		if (sTag == PosterPuzzle.POSTER_START_QUOTE)
		{
			string text;
			PosterPuzzle.GetPosterPuzzleQuotes(out sContent, out text, true);
			return true;
		}
		if (sTag == PosterPuzzle.POSTER_END_QUOTE)
		{
			string text;
			PosterPuzzle.GetPosterPuzzleQuotes(out text, out sContent, true);
			return true;
		}
		if (sTag == PosterPuzzle.POSTER_AP)
		{
			SGTextHandler.Language l_nCurrentLanguage = SGTextHandler.l_nCurrentLanguage;
			if (l_nCurrentLanguage - SGTextHandler.Language.Traditional_Chinese <= 1)
			{
				sContent = "'";
			}
			else
			{
				sContent = "’";
			}
			return true;
		}
		if (sTag == PosterPuzzle.PRINT_POSTER_START_QUOTE)
		{
			string text;
			PosterPuzzle.GetPosterPuzzleQuotes(out sContent, out text, false);
			return true;
		}
		if (sTag == PosterPuzzle.PRINT_POSTER_END_QUOTE)
		{
			string text;
			PosterPuzzle.GetPosterPuzzleQuotes(out text, out sContent, false);
			return true;
		}
		sContent = string.Empty;
		return false;
	}

	// Token: 0x06000CF4 RID: 3316 RVA: 0x0005C824 File Offset: 0x0005AA24
	private static void GetPosterPuzzleQuotes(out string sStartQuote, out string sEndQuote, bool bMovie)
	{
		switch (SGTextHandler.GetCurrentLanguage())
		{
		case SGTextHandler.Language.French:
			if (bMovie)
			{
				sStartQuote = "<i>";
				sEndQuote = "</i>";
				return;
			}
			sStartQuote = "«\u00a0";
			sEndQuote = "\u00a0»";
			return;
		case SGTextHandler.Language.German:
			sStartQuote = "„";
			sEndQuote = "“";
			return;
		case SGTextHandler.Language.Japanese:
			sStartQuote = PosterPuzzle.l_sJapaneseStartQuote;
			sEndQuote = PosterPuzzle.l_sJapaneseEndQuote;
			return;
		case SGTextHandler.Language.Korean:
			sStartQuote = "\"";
			sEndQuote = "\"";
			return;
		case SGTextHandler.Language.Traditional_Chinese:
			sStartQuote = PosterPuzzle.l_sTraditionalChineseStartQuote;
			sEndQuote = PosterPuzzle.l_sTraditionalChineseEndQuote;
			return;
		case SGTextHandler.Language.Simplified_Chinese:
			sStartQuote = PosterPuzzle.l_sSimplifiedChineseStartQuote;
			sEndQuote = PosterPuzzle.l_sSimplifiedChineseEndQuote;
			return;
		}
		sStartQuote = "“";
		sEndQuote = "”";
	}

	// Token: 0x06000CF5 RID: 3317 RVA: 0x0005C8E0 File Offset: 0x0005AAE0
	private void RandomizePoster(PosterConfig.Poster.ID nID, ref PosterConfig.Poster hPoster)
	{
		PosterConfig posterConfig = LevelConfig.Active.interactShared.posterConfig;
		if (posterConfig == null)
		{
			return;
		}
		PosterConfig.PosterCollection posterCollection;
		hPoster = posterConfig.GetRandom(nID, PosterPuzzle.l_hExcludeList, out posterCollection);
		if (posterCollection != null)
		{
			PosterPuzzle.l_hExcludeList.Add(posterCollection);
		}
		PosterPuzzle.l_hUsedPosterIDs.Add(nID);
	}

	// Token: 0x06000CF6 RID: 3318 RVA: 0x0005C92C File Offset: 0x0005AB2C
	private void InstantiatePosterInScene(PosterConfig.Poster hPoster, Transform hParent)
	{
		if (hPoster == null || hParent == null)
		{
			return;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(hPoster.prefab, Vector3.zero, Quaternion.identity);
		gameObject.transform.SetParent(hParent, false);
		Interact interact;
		if (gameObject.TryGetComponent<Interact>(out interact))
		{
			interact.SetIncludeInSaveGame(false);
			interact.Init();
			string text;
			if (!string.IsNullOrEmpty(interact.infoString) && SGCommonLocalizedStrings.GetCommonTag(interact.infoString, out text))
			{
				interact.infoString = text;
			}
			if (interact.hDialogs.Count > 0)
			{
				Interact.DIALOG dialog = interact.hDialogs[0];
				if (dialog.hTexts.Count > 0)
				{
					string text2 = dialog.hTexts[0].sText;
					text2 = text2.Replace("“", PosterPuzzle.POSTER_START_QUOTE);
					text2 = text2.Replace("”", PosterPuzzle.POSTER_END_QUOTE);
					text2 = text2.Replace("’", PosterPuzzle.POSTER_AP);
					dialog.hTexts[0].sText = text2;
				}
			}
			InteractHandler.Instance.RegisterInteract(interact);
		}
		this.m_hPostersInScene.Add(gameObject);
	}

	// Token: 0x06000CF7 RID: 3319 RVA: 0x0005CA48 File Offset: 0x0005AC48
	public string GetCorrectCode()
	{
		StringBuilder stringBuilder = new StringBuilder();
		switch (this.puzzleMode)
		{
		case PosterPuzzle.Mode.ReversedOrUpSideDown:
		case PosterPuzzle.Mode.Shuffled:
			if (this.m_hActivePosters[0] != null)
			{
				stringBuilder.Append(this.m_hActivePosters[0].value);
				goto IL_010B;
			}
			goto IL_010B;
		case PosterPuzzle.Mode.Plus:
			if (this.m_hActivePosters[0] == null || this.m_hActivePosters[0].value.Length <= 0 || this.m_hActivePosters[1] == null || this.m_hActivePosters[1].value.Length <= 0)
			{
				goto IL_010B;
			}
			try
			{
				int num = Convert.ToInt32(this.m_hActivePosters[0].value) + Convert.ToInt32(this.m_hActivePosters[1].value);
				stringBuilder.Append(num);
				goto IL_010B;
			}
			catch
			{
				stringBuilder.Clear();
				goto IL_010B;
			}
			break;
		case PosterPuzzle.Mode.HalfAndHalf:
			break;
		default:
			goto IL_010B;
		}
		if (this.m_hActivePosters[0] != null)
		{
			stringBuilder.Append(this.m_hActivePosters[0].value);
		}
		if (this.m_hActivePosters[1] != null)
		{
			stringBuilder.Append(this.m_hActivePosters[1].value);
		}
		IL_010B:
		return stringBuilder.ToString();
	}

	// Token: 0x04000E0A RID: 3594
	public PosterPuzzle.Mode puzzleMode;

	// Token: 0x04000E0B RID: 3595
	public Transform posterOne;

	// Token: 0x04000E0C RID: 3596
	public Transform posterTwo;

	// Token: 0x04000E0D RID: 3597
	private List<GameObject> m_hPostersInScene = new List<GameObject>();

	// Token: 0x04000E0E RID: 3598
	private PosterConfig.Poster[] m_hActivePosters = new PosterConfig.Poster[2];

	// Token: 0x04000E0F RID: 3599
	private static List<PosterConfig.Poster.ID> l_hUsedPosterIDs = new List<PosterConfig.Poster.ID>();

	// Token: 0x04000E10 RID: 3600
	private static List<PosterConfig.PosterCollection> l_hExcludeList = new List<PosterConfig.PosterCollection>();

	// Token: 0x04000E11 RID: 3601
	public static readonly string POSTER_START_QUOTE = "[POSTER_S_Q]";

	// Token: 0x04000E12 RID: 3602
	public static readonly string POSTER_END_QUOTE = "[POSTER_E_Q]";

	// Token: 0x04000E13 RID: 3603
	public static readonly string POSTER_AP = "[POSTER_AP]";

	// Token: 0x04000E14 RID: 3604
	public static readonly string PRINT_POSTER_START_QUOTE = "[PRINT_POSTER_S_Q]";

	// Token: 0x04000E15 RID: 3605
	public static readonly string PRINT_POSTER_END_QUOTE = "[PRINT_POSTER_E_Q]";

	// Token: 0x04000E16 RID: 3606
	private static readonly string l_sJapaneseStartQuote = '「'.ToString();

	// Token: 0x04000E17 RID: 3607
	private static readonly string l_sJapaneseEndQuote = '」'.ToString();

	// Token: 0x04000E18 RID: 3608
	private static readonly string l_sSimplifiedChineseStartQuote = '《'.ToString();

	// Token: 0x04000E19 RID: 3609
	private static readonly string l_sSimplifiedChineseEndQuote = '》'.ToString();

	// Token: 0x04000E1A RID: 3610
	private static readonly string l_sTraditionalChineseStartQuote = '《'.ToString();

	// Token: 0x04000E1B RID: 3611
	private static readonly string l_sTraditionalChineseEndQuote = '》'.ToString();

	// Token: 0x02000355 RID: 853
	public enum Mode
	{
		// Token: 0x040026A5 RID: 9893
		ReversedOrUpSideDown,
		// Token: 0x040026A6 RID: 9894
		Plus,
		// Token: 0x040026A7 RID: 9895
		Shuffled,
		// Token: 0x040026A8 RID: 9896
		HalfAndHalf
	}
}
