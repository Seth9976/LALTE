using System;
using UnityEngine;

// Token: 0x02000065 RID: 101
public static class SGAlignmentHelper
{
	// Token: 0x0600040D RID: 1037 RVA: 0x000198DA File Offset: 0x00017ADA
	public static SGAlignment GetAlignment(SGAlignmentHorizontal nHorizontal, SGAlignmentVertical nVertical)
	{
		return (SGAlignment)(nHorizontal | (SGAlignmentHorizontal)nVertical);
	}

	// Token: 0x0600040E RID: 1038 RVA: 0x000198DF File Offset: 0x00017ADF
	public static float CalculateMaxWidthWithMargins(float fContainerWidth, Vector2 vMargins)
	{
		if (fContainerWidth > 0f)
		{
			return fContainerWidth - (vMargins.x + vMargins.y);
		}
		return fContainerWidth;
	}

	// Token: 0x0600040F RID: 1039 RVA: 0x000198FC File Offset: 0x00017AFC
	public static float GetAlignmentOffsetHorizontal(float fContentWidth, float fContainerWidth, SGAlignment nAlignment)
	{
		float num = 0f;
		if ((nAlignment & SGAlignment.HLeft) != SGAlignment.Invalid)
		{
			num = -fContentWidth * 0.5f;
			if (fContainerWidth > 0f)
			{
				num += fContainerWidth * 0.5f;
			}
		}
		else if ((nAlignment & SGAlignment.HRight) != SGAlignment.Invalid)
		{
			num = fContentWidth * 0.5f;
			if (fContainerWidth > 0f)
			{
				num -= fContainerWidth * 0.5f;
			}
		}
		return -(fContentWidth * 0.5f + num);
	}

	// Token: 0x06000410 RID: 1040 RVA: 0x0001995C File Offset: 0x00017B5C
	public static float CalculateMarginOffset(SGAlignment nStringAlignment, float fContainerWidth, Vector2 vMargins)
	{
		float num = 0f;
		if (fContainerWidth > 0f)
		{
			if ((nStringAlignment & SGAlignment.HLeft) != SGAlignment.Invalid)
			{
				num = vMargins.x;
			}
			else if ((nStringAlignment & SGAlignment.HRight) != SGAlignment.Invalid)
			{
				num = -vMargins.y;
			}
			else
			{
				float num2 = -fContainerWidth * 0.5f + vMargins.x;
				float num3 = fContainerWidth * 0.5f - vMargins.y;
				num = Mathf.Lerp(num2, num3, 0.5f);
			}
		}
		return num;
	}
}
