using System;
using System.Collections.Generic;
using Rewired.Utils;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020004DE RID: 1246
internal class bAkicnbjiGccdcHHlHDgpUAohcsZA
{
	// Token: 0x17000B13 RID: 2835
	// (get) Token: 0x06003392 RID: 13202 RVA: 0x000368AE File Offset: 0x00034AAE
	private bool CgOpczmVymmvPenpeUfOYLGSEdJn
	{
		get
		{
			return UnityTools.supportsUnityUIGraphicRaycastTarget;
		}
	}

	// Token: 0x06003393 RID: 13203 RVA: 0x000368B5 File Offset: 0x00034AB5
	public bAkicnbjiGccdcHHlHDgpUAohcsZA()
		: this(bAkicnbjiGccdcHHlHDgpUAohcsZA.rJWDmRFLmAFCEABauwWIAwXatggLc.Self | bAkicnbjiGccdcHHlHDgpUAohcsZA.rJWDmRFLmAFCEABauwWIAwXatggLc.Children)
	{
	}

	// Token: 0x06003394 RID: 13204 RVA: 0x000368BE File Offset: 0x00034ABE
	public bAkicnbjiGccdcHHlHDgpUAohcsZA(bAkicnbjiGccdcHHlHDgpUAohcsZA.rJWDmRFLmAFCEABauwWIAwXatggLc A_1)
	{
		this.prLfBTNmnRoYgnsNqmiTNBNoArEN = A_1;
		this.QzLdSfzQWubgzHSdGKZiDBdigUvvB = new Dictionary<int, bAkicnbjiGccdcHHlHDgpUAohcsZA.VSFTEwcKIrfKEaTNyxGCurVKgImBb>();
	}

	// Token: 0x06003395 RID: 13205 RVA: 0x000BE5F8 File Offset: 0x000BC7F8
	public void rZfBBNEQFIJnyJbjOpHjttOxYOHO(Transform A_1, bool A_2)
	{
		if (!this.CgOpczmVymmvPenpeUfOYLGSEdJn)
		{
			return;
		}
		if ((this.prLfBTNmnRoYgnsNqmiTNBNoArEN & bAkicnbjiGccdcHHlHDgpUAohcsZA.rJWDmRFLmAFCEABauwWIAwXatggLc.Self) == bAkicnbjiGccdcHHlHDgpUAohcsZA.rJWDmRFLmAFCEABauwWIAwXatggLc.None)
		{
			if ((this.prLfBTNmnRoYgnsNqmiTNBNoArEN & bAkicnbjiGccdcHHlHDgpUAohcsZA.rJWDmRFLmAFCEABauwWIAwXatggLc.Children) != bAkicnbjiGccdcHHlHDgpUAohcsZA.rJWDmRFLmAFCEABauwWIAwXatggLc.None)
			{
				bAkicnbjiGccdcHHlHDgpUAohcsZA.LTndLxOZGSAyZhqFeUUbJuiTAMSx(A_1, A_2, this.QzLdSfzQWubgzHSdGKZiDBdigUvvB);
			}
			return;
		}
		if ((this.prLfBTNmnRoYgnsNqmiTNBNoArEN & bAkicnbjiGccdcHHlHDgpUAohcsZA.rJWDmRFLmAFCEABauwWIAwXatggLc.Children) != bAkicnbjiGccdcHHlHDgpUAohcsZA.rJWDmRFLmAFCEABauwWIAwXatggLc.None)
		{
			bAkicnbjiGccdcHHlHDgpUAohcsZA.JHDlqPTFEnKLVUivAiitwusTRWol(A_1, A_2, this.QzLdSfzQWubgzHSdGKZiDBdigUvvB);
			return;
		}
		bAkicnbjiGccdcHHlHDgpUAohcsZA.rZfBBNEQFIJnyJbjOpHjttOxYOHO(A_1, A_2, this.QzLdSfzQWubgzHSdGKZiDBdigUvvB);
	}

	// Token: 0x06003396 RID: 13206 RVA: 0x000368D8 File Offset: 0x00034AD8
	public void XAirnyQMgVEOfKycQSuOAyFtPbzG()
	{
		if (!this.CgOpczmVymmvPenpeUfOYLGSEdJn)
		{
			return;
		}
		this.QzLdSfzQWubgzHSdGKZiDBdigUvvB.Clear();
	}

	// Token: 0x06003397 RID: 13207 RVA: 0x000368EE File Offset: 0x00034AEE
	private static void JHDlqPTFEnKLVUivAiitwusTRWol(Transform A_0, bool A_1, Dictionary<int, bAkicnbjiGccdcHHlHDgpUAohcsZA.VSFTEwcKIrfKEaTNyxGCurVKgImBb> A_2)
	{
		if (A_0 == null)
		{
			return;
		}
		bAkicnbjiGccdcHHlHDgpUAohcsZA.rZfBBNEQFIJnyJbjOpHjttOxYOHO(A_0, A_1, A_2);
		bAkicnbjiGccdcHHlHDgpUAohcsZA.LTndLxOZGSAyZhqFeUUbJuiTAMSx(A_0, A_1, A_2);
	}

	// Token: 0x06003398 RID: 13208 RVA: 0x000BE658 File Offset: 0x000BC858
	private static void LTndLxOZGSAyZhqFeUUbJuiTAMSx(Transform A_0, bool A_1, Dictionary<int, bAkicnbjiGccdcHHlHDgpUAohcsZA.VSFTEwcKIrfKEaTNyxGCurVKgImBb> A_2)
	{
		if (A_0 == null)
		{
			return;
		}
		int childCount = A_0.childCount;
		for (int i = 0; i < childCount; i++)
		{
			bAkicnbjiGccdcHHlHDgpUAohcsZA.JHDlqPTFEnKLVUivAiitwusTRWol(A_0.GetChild(i), A_1, A_2);
		}
	}

	// Token: 0x06003399 RID: 13209 RVA: 0x000BE690 File Offset: 0x000BC890
	private static void rZfBBNEQFIJnyJbjOpHjttOxYOHO(Transform A_0, bool A_1, Dictionary<int, bAkicnbjiGccdcHHlHDgpUAohcsZA.VSFTEwcKIrfKEaTNyxGCurVKgImBb> A_2)
	{
		if (A_0 == null)
		{
			return;
		}
		Graphic component = A_0.GetComponent<Graphic>();
		if (component == null)
		{
			return;
		}
		bool flag = UnityTools.externalTools.UnityUI_Graphic_GetRaycastTarget(component);
		int instanceID = component.GetInstanceID();
		bAkicnbjiGccdcHHlHDgpUAohcsZA.VSFTEwcKIrfKEaTNyxGCurVKgImBb vsftewcKIrfKEaTNyxGCurVKgImBb;
		if (!A_2.TryGetValue(instanceID, ref vsftewcKIrfKEaTNyxGCurVKgImBb))
		{
			if (!flag)
			{
				return;
			}
			vsftewcKIrfKEaTNyxGCurVKgImBb = new bAkicnbjiGccdcHHlHDgpUAohcsZA.VSFTEwcKIrfKEaTNyxGCurVKgImBb();
			vsftewcKIrfKEaTNyxGCurVKgImBb.YXMsflEUCPFHTmnKvQuSsOBbgJUAA = flag;
			A_2.Add(instanceID, vsftewcKIrfKEaTNyxGCurVKgImBb);
		}
		if ((vsftewcKIrfKEaTNyxGCurVKgImBb.BuBfMPigjoBkCpTaEmigdqnMWOUkA && flag == vsftewcKIrfKEaTNyxGCurVKgImBb.YXMsflEUCPFHTmnKvQuSsOBbgJUAA) || (!vsftewcKIrfKEaTNyxGCurVKgImBb.BuBfMPigjoBkCpTaEmigdqnMWOUkA && flag != vsftewcKIrfKEaTNyxGCurVKgImBb.YXMsflEUCPFHTmnKvQuSsOBbgJUAA))
		{
			vsftewcKIrfKEaTNyxGCurVKgImBb.BuBfMPigjoBkCpTaEmigdqnMWOUkA = false;
			vsftewcKIrfKEaTNyxGCurVKgImBb.PqBBsolwGtQmCHynzwoLbLBShyNEA = false;
			vsftewcKIrfKEaTNyxGCurVKgImBb.YXMsflEUCPFHTmnKvQuSsOBbgJUAA = flag;
			if (!flag)
			{
				A_2.Remove(instanceID);
				return;
			}
		}
		if (A_1 != flag && vsftewcKIrfKEaTNyxGCurVKgImBb.YXMsflEUCPFHTmnKvQuSsOBbgJUAA)
		{
			if (vsftewcKIrfKEaTNyxGCurVKgImBb.YXMsflEUCPFHTmnKvQuSsOBbgJUAA == A_1)
			{
				vsftewcKIrfKEaTNyxGCurVKgImBb.BuBfMPigjoBkCpTaEmigdqnMWOUkA = false;
				vsftewcKIrfKEaTNyxGCurVKgImBb.PqBBsolwGtQmCHynzwoLbLBShyNEA = false;
			}
			else
			{
				vsftewcKIrfKEaTNyxGCurVKgImBb.BuBfMPigjoBkCpTaEmigdqnMWOUkA = true;
				vsftewcKIrfKEaTNyxGCurVKgImBb.PqBBsolwGtQmCHynzwoLbLBShyNEA = A_1;
			}
			UnityTools.externalTools.UnityUI_Graphic_SetRaycastTarget(component, A_1);
		}
	}

	// Token: 0x04001D21 RID: 7457
	private Dictionary<int, bAkicnbjiGccdcHHlHDgpUAohcsZA.VSFTEwcKIrfKEaTNyxGCurVKgImBb> QzLdSfzQWubgzHSdGKZiDBdigUvvB;

	// Token: 0x04001D22 RID: 7458
	public bAkicnbjiGccdcHHlHDgpUAohcsZA.rJWDmRFLmAFCEABauwWIAwXatggLc prLfBTNmnRoYgnsNqmiTNBNoArEN;

	// Token: 0x020004DF RID: 1247
	[Flags]
	public enum rJWDmRFLmAFCEABauwWIAwXatggLc
	{
		// Token: 0x04001D24 RID: 7460
		None = 0,
		// Token: 0x04001D25 RID: 7461
		Self = 1,
		// Token: 0x04001D26 RID: 7462
		Children = 2
	}

	// Token: 0x020004E0 RID: 1248
	private class VSFTEwcKIrfKEaTNyxGCurVKgImBb
	{
		// Token: 0x04001D27 RID: 7463
		public bool YXMsflEUCPFHTmnKvQuSsOBbgJUAA;

		// Token: 0x04001D28 RID: 7464
		public bool BuBfMPigjoBkCpTaEmigdqnMWOUkA;

		// Token: 0x04001D29 RID: 7465
		public bool PqBBsolwGtQmCHynzwoLbLBShyNEA;
	}
}
