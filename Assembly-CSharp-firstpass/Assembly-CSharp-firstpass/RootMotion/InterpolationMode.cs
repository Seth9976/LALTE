using System;

namespace RootMotion
{
	// Token: 0x02000199 RID: 409
	[Serializable]
	public enum InterpolationMode
	{
		// Token: 0x04000799 RID: 1945
		None,
		// Token: 0x0400079A RID: 1946
		InOutCubic,
		// Token: 0x0400079B RID: 1947
		InOutQuintic,
		// Token: 0x0400079C RID: 1948
		InOutSine,
		// Token: 0x0400079D RID: 1949
		InQuintic,
		// Token: 0x0400079E RID: 1950
		InQuartic,
		// Token: 0x0400079F RID: 1951
		InCubic,
		// Token: 0x040007A0 RID: 1952
		InQuadratic,
		// Token: 0x040007A1 RID: 1953
		InElastic,
		// Token: 0x040007A2 RID: 1954
		InElasticSmall,
		// Token: 0x040007A3 RID: 1955
		InElasticBig,
		// Token: 0x040007A4 RID: 1956
		InSine,
		// Token: 0x040007A5 RID: 1957
		InBack,
		// Token: 0x040007A6 RID: 1958
		OutQuintic,
		// Token: 0x040007A7 RID: 1959
		OutQuartic,
		// Token: 0x040007A8 RID: 1960
		OutCubic,
		// Token: 0x040007A9 RID: 1961
		OutInCubic,
		// Token: 0x040007AA RID: 1962
		OutInQuartic,
		// Token: 0x040007AB RID: 1963
		OutElastic,
		// Token: 0x040007AC RID: 1964
		OutElasticSmall,
		// Token: 0x040007AD RID: 1965
		OutElasticBig,
		// Token: 0x040007AE RID: 1966
		OutSine,
		// Token: 0x040007AF RID: 1967
		OutBack,
		// Token: 0x040007B0 RID: 1968
		OutBackCubic,
		// Token: 0x040007B1 RID: 1969
		OutBackQuartic,
		// Token: 0x040007B2 RID: 1970
		BackInCubic,
		// Token: 0x040007B3 RID: 1971
		BackInQuartic
	}
}
