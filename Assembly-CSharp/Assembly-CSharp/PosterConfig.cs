using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000111 RID: 273
[CreateAssetMenu(fileName = "New Poster Config", menuName = "Perspective Asset/Poster Config", order = -500)]
public class PosterConfig : ScriptableObject
{
	// Token: 0x06000CEF RID: 3311 RVA: 0x0005C480 File Offset: 0x0005A680
	public PosterConfig.Poster GetRandom(PosterConfig.Poster.ID nID, List<PosterConfig.PosterCollection> hExclude, out PosterConfig.PosterCollection hCollection)
	{
		PosterConfig.Poster poster = null;
		hCollection = null;
		if (hExclude.Count < this.posterCollections.Count)
		{
			while (poster == null || poster.prefab == null)
			{
				hCollection = this.posterCollections[global::UnityEngine.Random.Range(0, this.posterCollections.Count)];
				if (!hExclude.Contains(hCollection))
				{
					switch (nID)
					{
					case PosterConfig.Poster.ID.Normal:
						poster = hCollection.normal;
						break;
					case PosterConfig.Poster.ID.Reversed:
						poster = hCollection.reversed;
						break;
					case PosterConfig.Poster.ID.UpSideDown:
						poster = hCollection.upSideDown;
						break;
					case PosterConfig.Poster.ID.Half:
						poster = hCollection.half;
						break;
					case PosterConfig.Poster.ID.Shuffled:
						poster = hCollection.shuffled;
						break;
					}
				}
			}
		}
		return poster;
	}

	// Token: 0x04000E09 RID: 3593
	public List<PosterConfig.PosterCollection> posterCollections = new List<PosterConfig.PosterCollection>();

	// Token: 0x02000353 RID: 851
	[Serializable]
	public class Poster
	{
		// Token: 0x0400269D RID: 9885
		public GameObject prefab;

		// Token: 0x0400269E RID: 9886
		public string value;

		// Token: 0x02000518 RID: 1304
		public enum ID
		{
			// Token: 0x04002F86 RID: 12166
			Normal,
			// Token: 0x04002F87 RID: 12167
			Reversed,
			// Token: 0x04002F88 RID: 12168
			UpSideDown,
			// Token: 0x04002F89 RID: 12169
			Half,
			// Token: 0x04002F8A RID: 12170
			Shuffled
		}
	}

	// Token: 0x02000354 RID: 852
	[Serializable]
	public class PosterCollection
	{
		// Token: 0x0400269F RID: 9887
		public PosterConfig.Poster normal;

		// Token: 0x040026A0 RID: 9888
		public PosterConfig.Poster half;

		// Token: 0x040026A1 RID: 9889
		public PosterConfig.Poster reversed;

		// Token: 0x040026A2 RID: 9890
		public PosterConfig.Poster shuffled;

		// Token: 0x040026A3 RID: 9891
		public PosterConfig.Poster upSideDown;
	}
}
