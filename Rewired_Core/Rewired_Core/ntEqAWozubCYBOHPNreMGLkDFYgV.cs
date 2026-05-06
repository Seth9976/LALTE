using System;
using Rewired.Utils;
using Rewired.Utils.UI;
using UnityEngine;

// Token: 0x020004E1 RID: 1249
internal static class ntEqAWozubCYBOHPNreMGLkDFYgV
{
	// Token: 0x0600339B RID: 13211 RVA: 0x0003690A File Offset: 0x00034B0A
	public static Vector2 HSpMaOTUrGAFqwamhNSFWwRchkLb(RectTransform A_0, RectTransform A_1, Vector2 A_2)
	{
		return ntEqAWozubCYBOHPNreMGLkDFYgV.WMTUhhRdiZqlNvdBmwFvYYvBhLlw(A_1, UnityTools.TransformPoint(A_0, A_1, A_2));
	}

	// Token: 0x0600339C RID: 13212 RVA: 0x000BE774 File Offset: 0x000BC974
	public static Vector2 WtOTcspKwriZGTrAEIDwYbCXLkCT(RectTransform A_0)
	{
		return ntEqAWozubCYBOHPNreMGLkDFYgV.FCwDPvcMlZQxWuVywuephlxNtoCm(A_0).center;
	}

	// Token: 0x0600339D RID: 13213 RVA: 0x000BE790 File Offset: 0x000BC990
	public static Rect FCwDPvcMlZQxWuVywuephlxNtoCm(RectTransform A_0)
	{
		Vector2 vector = Vector2.Scale(A_0.rect.size, A_0.lossyScale);
		Rect rect = new Rect(A_0.position.x, (float)Screen.height - A_0.position.y, vector.x, vector.y);
		rect.x -= A_0.pivot.x * vector.x;
		rect.y -= (1f - A_0.pivot.y) * vector.y;
		return rect;
	}

	// Token: 0x0600339E RID: 13214 RVA: 0x0003691F File Offset: 0x00034B1F
	public static Vector2 morqGqRdBomUoBulvbEIRiSwPRxv(Canvas A_0, RectTransform A_1, Vector2 A_2)
	{
		return ntEqAWozubCYBOHPNreMGLkDFYgV.WMTUhhRdiZqlNvdBmwFvYYvBhLlw(A_1, ntEqAWozubCYBOHPNreMGLkDFYgV.SNonaEPAWvlIEgNRBfcQEwLfgIew(A_0, A_1, A_2));
	}

	// Token: 0x0600339F RID: 13215 RVA: 0x000BE834 File Offset: 0x000BCA34
	public static Vector2 SNonaEPAWvlIEgNRBfcQEwLfgIew(Canvas A_0, RectTransform A_1, Vector2 A_2)
	{
		Camera camera;
		if (A_0 == null || A_0.renderMode == RenderMode.ScreenSpaceOverlay)
		{
			camera = null;
		}
		else
		{
			camera = A_0.worldCamera;
		}
		Vector2 vector;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(A_1, A_2, camera, out vector);
		return vector;
	}

	// Token: 0x060033A0 RID: 13216 RVA: 0x00036934 File Offset: 0x00034B34
	public static Vector2 WMTUhhRdiZqlNvdBmwFvYYvBhLlw(RectTransform A_0, Vector3 A_1)
	{
		if (A_0 == null)
		{
			throw new ArgumentNullException("rectTransform");
		}
		return new Vector2(A_1.x, A_1.y) + ntEqAWozubCYBOHPNreMGLkDFYgV.zHIJkpXdhCOFGTptZFrPBjBPLCbkA(A_0.rect, A_0.pivot);
	}

	// Token: 0x060033A1 RID: 13217 RVA: 0x00036971 File Offset: 0x00034B71
	private static Vector2 zHIJkpXdhCOFGTptZFrPBjBPLCbkA(Rect A_0, Vector2 A_1)
	{
		return new Vector2(A_0.width * A_1.x + A_0.xMin, A_0.height * A_1.y + A_0.yMin);
	}

	// Token: 0x060033A2 RID: 13218 RVA: 0x000BE86C File Offset: 0x000BCA6C
	public static Vector3 jCUfplpuREMIolmRnJbMyiCzddLdA(Transform A_0, PositionType A_1)
	{
		switch (A_1)
		{
		case PositionType.World:
			return (A_0 as RectTransform).position;
		case PositionType.Local:
			return (A_0 as RectTransform).localPosition;
		case PositionType.Anchored:
			return (A_0 as RectTransform).anchoredPosition;
		default:
			throw new NotImplementedException();
		}
	}

	// Token: 0x060033A3 RID: 13219 RVA: 0x000BE8BC File Offset: 0x000BCABC
	public static void cSzbDoAqHvYnBVSFtIeeChrDJDugB(Transform A_0, Vector3 A_1, PositionType A_2)
	{
		switch (A_2)
		{
		case PositionType.World:
			(A_0 as RectTransform).position = A_1;
			return;
		case PositionType.Local:
			(A_0 as RectTransform).localPosition = A_1;
			return;
		case PositionType.Anchored:
			(A_0 as RectTransform).anchoredPosition = A_1;
			return;
		default:
			throw new NotImplementedException();
		}
	}
}
