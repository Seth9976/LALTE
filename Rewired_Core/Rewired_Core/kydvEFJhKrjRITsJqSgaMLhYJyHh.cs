using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using Rewired;

// Token: 0x0200012E RID: 302
[DefaultMember("Item")]
internal sealed class kydvEFJhKrjRITsJqSgaMLhYJyHh<\u0001> : IEnumerable, IEnumerable<\u0001>, KbwfhSEpYUYUWYJwQsSuhowhVJae where \u0001 : ControllerMap
{
	// Token: 0x1700035A RID: 858
	// (get) Token: 0x06000C76 RID: 3190 RVA: 0x0001ABDE File Offset: 0x00018DDE
	ControllerMap KbwfhSEpYUYUWYJwQsSuhowhVJae.WOBlHPPqPUOdaTgNRBBjxdYDMPyw
	{
		get
		{
			return this.OqOMnEHJZYdKSJPbzMbKKHLbsiOrA[A_1];
		}
	}

	// Token: 0x1700035B RID: 859
	// (get) Token: 0x06000C77 RID: 3191 RVA: 0x0001ABEC File Offset: 0x00018DEC
	IList<ControllerMap> KbwfhSEpYUYUWYJwQsSuhowhVJae.VaZrcTkSjwKRfrMesERGIoYKbRtU
	{
		get
		{
			return this.yZBgXNtVIyTCXWJGXPMbPCkipwRu;
		}
	}

	// Token: 0x06000C78 RID: 3192 RVA: 0x0001ABF4 File Offset: 0x00018DF4
	IEnumerable<ControllerMap> KbwfhSEpYUYUWYJwQsSuhowhVJae.zoQdRRmbZSyuegCACZsiRBGjJJGH(int A_1)
	{
		if (A_1 < 0)
		{
			yield break;
		}
		int num;
		for (int i = 0; i < this.OqOMnEHJZYdKSJPbzMbKKHLbsiOrA.Count; i = num + 1)
		{
			if (this.OqOMnEHJZYdKSJPbzMbKKHLbsiOrA[i].categoryId == A_1)
			{
				yield return this.OqOMnEHJZYdKSJPbzMbKKHLbsiOrA[i];
			}
			num = i;
		}
		yield break;
	}

	// Token: 0x06000C79 RID: 3193 RVA: 0x0001AC0B File Offset: 0x00018E0B
	void KbwfhSEpYUYUWYJwQsSuhowhVJae.mWnKdfTSAJiCmBAeiiubzbEYFQxRA(ControllerMap A_1, BoolOption A_2)
	{
		this.OOfzIWcAQLfUxDTsomjCKRPYGigF((\u0001)((object)A_1), A_2);
	}

	// Token: 0x06000C7A RID: 3194 RVA: 0x0001AC1A File Offset: 0x00018E1A
	void KbwfhSEpYUYUWYJwQsSuhowhVJae.PkhLrpSesgtEoTSkfvlBAMuceUNeA(ControllerMap A_1)
	{
		this.lnPqGQTqcqaULhQZyHHBRVbypAoW((\u0001)((object)A_1));
	}

	// Token: 0x06000C7B RID: 3195 RVA: 0x0001AC28 File Offset: 0x00018E28
	ControllerMap KbwfhSEpYUYUWYJwQsSuhowhVJae.VxmGfQvdLZknsIqsfMirvHeHxjTF(int A_1)
	{
		return this.uyJfPmMHQwASEPkZnHRbAwZoAajB(A_1);
	}

	// Token: 0x06000C7C RID: 3196 RVA: 0x0001AC36 File Offset: 0x00018E36
	ControllerMap KbwfhSEpYUYUWYJwQsSuhowhVJae.VxmGfQvdLZknsIqsfMirvHeHxjTF(int A_1, int A_2)
	{
		return this.uyJfPmMHQwASEPkZnHRbAwZoAajB(A_1, A_2);
	}

	// Token: 0x06000C7D RID: 3197 RVA: 0x0001AC45 File Offset: 0x00018E45
	ControllerMap KbwfhSEpYUYUWYJwQsSuhowhVJae.pphcjOCOwdkEZlsrumlenGgREpbq(int A_1)
	{
		return this.CYZoccJkpJZvHeHPKrxPRRQpKSuT(A_1);
	}

	// Token: 0x06000C7E RID: 3198 RVA: 0x0001AC53 File Offset: 0x00018E53
	ControllerMap[] KbwfhSEpYUYUWYJwQsSuhowhVJae.NaSGlsKtaictLxBGdaIGXWXRQWIs()
	{
		return this.OqOMnEHJZYdKSJPbzMbKKHLbsiOrA.ToArray();
	}

	// Token: 0x06000C7F RID: 3199 RVA: 0x0005A4B4 File Offset: 0x000586B4
	int KbwfhSEpYUYUWYJwQsSuhowhVJae.NaSGlsKtaictLxBGdaIGXWXRQWIs(List<ControllerMap> A_1, bool A_2)
	{
		if (A_1 == null)
		{
			return 0;
		}
		int num = 0;
		if (!A_2)
		{
			A_1.Clear();
		}
		else
		{
			num = A_1.Count;
		}
		for (int i = 0; i < this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count; i++)
		{
			A_1.Add(this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i]);
		}
		return A_1.Count - num;
	}

	// Token: 0x06000C80 RID: 3200 RVA: 0x0005A510 File Offset: 0x00058710
	ControllerMap[] KbwfhSEpYUYUWYJwQsSuhowhVJae.MlrezYKfFxGqgICEObOvxzStAPWAb(int A_1)
	{
		List<ControllerMap> list = new List<ControllerMap>();
		for (int i = 0; i < this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count; i++)
		{
			if (this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i].categoryId == A_1)
			{
				list.Add(this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i]);
			}
		}
		return list.ToArray();
	}

	// Token: 0x06000C81 RID: 3201 RVA: 0x0005A570 File Offset: 0x00058770
	int KbwfhSEpYUYUWYJwQsSuhowhVJae.MlrezYKfFxGqgICEObOvxzStAPWAb(int A_1, List<ControllerMap> A_2, bool A_3)
	{
		if (A_2 == null)
		{
			return 0;
		}
		int num = 0;
		if (!A_3)
		{
			A_2.Clear();
		}
		else
		{
			num = A_2.Count;
		}
		for (int i = 0; i < this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count; i++)
		{
			if (this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i].categoryId == A_1)
			{
				A_2.Add(this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i]);
			}
		}
		return A_2.Count - num;
	}

	// Token: 0x06000C82 RID: 3202 RVA: 0x0001AC60 File Offset: 0x00018E60
	IList<\u0001> KbwfhSEpYUYUWYJwQsSuhowhVJae.NaSGlsKtaictLxBGdaIGXWXRQWIs<\u0001>()
	{
		return (IList<\u0001>)this.WCJkIjoJRWEossFPwsqyHOgnCMjF;
	}

	// Token: 0x06000C83 RID: 3203 RVA: 0x0005A5E4 File Offset: 0x000587E4
	int KbwfhSEpYUYUWYJwQsSuhowhVJae.MlrezYKfFxGqgICEObOvxzStAPWAb<\u0001>(int A_1, List<\u0001> A_2, bool A_3)
	{
		if (A_2 == null)
		{
			return 0;
		}
		int num = 0;
		if (!A_3)
		{
			A_2.Clear();
		}
		else
		{
			num = A_2.Count;
		}
		for (int i = 0; i < this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count; i++)
		{
			\u0001 u = this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i] as \u0001;
			if (u != null && u.categoryId == A_1)
			{
				A_2.Add(u);
			}
		}
		return A_2.Count - num;
	}

	// Token: 0x06000C84 RID: 3204 RVA: 0x0005A664 File Offset: 0x00058864
	int KbwfhSEpYUYUWYJwQsSuhowhVJae.NaSGlsKtaictLxBGdaIGXWXRQWIs<\u0001>(List<\u0001> A_1, bool A_2)
	{
		if (A_1 == null)
		{
			return 0;
		}
		int num = 0;
		if (!A_2)
		{
			A_1.Clear();
		}
		else
		{
			num = A_1.Count;
		}
		for (int i = 0; i < this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count; i++)
		{
			\u0001 u = this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i] as \u0001;
			if (u != null)
			{
				A_1.Add(u);
			}
		}
		return A_1.Count - num;
	}

	// Token: 0x1700035C RID: 860
	// (get) Token: 0x06000C85 RID: 3205 RVA: 0x0001AC6D File Offset: 0x00018E6D
	public IList<\u0001> pVRwNgwyeslcyZrsCtJYOXkdgqBw
	{
		get
		{
			return this.WCJkIjoJRWEossFPwsqyHOgnCMjF;
		}
	}

	// Token: 0x1700035D RID: 861
	// (get) Token: 0x06000C86 RID: 3206 RVA: 0x0001AC75 File Offset: 0x00018E75
	public int wgnAONpkIEXkoTKPvuHuqNIPoOEL
	{
		get
		{
			if (this.OwPunkuKyfObFxGgWcQWCUwVaSqD == null)
			{
				return 0;
			}
			return this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count;
		}
	}

	// Token: 0x1700035E RID: 862
	// (get) Token: 0x06000C87 RID: 3207 RVA: 0x0001AC8C File Offset: 0x00018E8C
	// (set) Token: 0x06000C88 RID: 3208 RVA: 0x0001AC9A File Offset: 0x00018E9A
	public \u0001 ayfqrNCqXSxHiObArMAqAekDfwDfA
	{
		get
		{
			return this.OwPunkuKyfObFxGgWcQWCUwVaSqD[A_1];
		}
		set
		{
			this.OwPunkuKyfObFxGgWcQWCUwVaSqD[A_1] = value;
			this.OqOMnEHJZYdKSJPbzMbKKHLbsiOrA[A_1] = value;
		}
	}

	// Token: 0x06000C89 RID: 3209 RVA: 0x0005A6D4 File Offset: 0x000588D4
	public kydvEFJhKrjRITsJqSgaMLhYJyHh(int A_1)
	{
		this.OwPunkuKyfObFxGgWcQWCUwVaSqD = new List<\u0001>();
		this.WCJkIjoJRWEossFPwsqyHOgnCMjF = new ReadOnlyCollection<\u0001>(this.OwPunkuKyfObFxGgWcQWCUwVaSqD);
		this.qObjmOgjslXFJfPpZEpfkQcUwLBr = HlJJhrOCNRZFbalBBztYxXocpltn.yWqeBoyQoefabekPiFDIetqzCukPA(typeof(\u0001));
		this.yJhlSzuVJYAKzKMDoXBaxDUDNrJN = A_1;
		this.OqOMnEHJZYdKSJPbzMbKKHLbsiOrA = new List<ControllerMap>();
		this.yZBgXNtVIyTCXWJGXPMbPCkipwRu = new ReadOnlyCollection<ControllerMap>(this.OqOMnEHJZYdKSJPbzMbKKHLbsiOrA);
	}

	// Token: 0x06000C8A RID: 3210 RVA: 0x0005A73C File Offset: 0x0005893C
	public void OOfzIWcAQLfUxDTsomjCKRPYGigF(\u0001 A_1, BoolOption A_2)
	{
		int num = this.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_1.categoryId, A_1.layoutId);
		if (A_2 == BoolOption.True)
		{
			A_1.enabled = true;
		}
		else if (A_2 == BoolOption.False)
		{
			A_1.enabled = false;
		}
		if (num >= 0)
		{
			if (A_2 == BoolOption.Default)
			{
				A_1.enabled = this.OwPunkuKyfObFxGgWcQWCUwVaSqD[num].enabled;
			}
			this.OwPunkuKyfObFxGgWcQWCUwVaSqD[num] = A_1;
			this.OqOMnEHJZYdKSJPbzMbKKHLbsiOrA[num] = A_1;
			return;
		}
		this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Add(A_1);
		this.OqOMnEHJZYdKSJPbzMbKKHLbsiOrA.Add(A_1);
	}

	// Token: 0x06000C8B RID: 3211 RVA: 0x0001ACBB File Offset: 0x00018EBB
	public void lnPqGQTqcqaULhQZyHHBRVbypAoW(int A_1)
	{
		if (A_1 < 0 || A_1 >= this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count)
		{
			return;
		}
		this.OwPunkuKyfObFxGgWcQWCUwVaSqD.RemoveAt(A_1);
		this.OqOMnEHJZYdKSJPbzMbKKHLbsiOrA.RemoveAt(A_1);
	}

	// Token: 0x06000C8C RID: 3212 RVA: 0x0001ACE8 File Offset: 0x00018EE8
	public void lnPqGQTqcqaULhQZyHHBRVbypAoW(\u0001 A_1)
	{
		this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Remove(A_1);
		this.OqOMnEHJZYdKSJPbzMbKKHLbsiOrA.Remove(A_1);
	}

	// Token: 0x06000C8D RID: 3213 RVA: 0x0005A7F0 File Offset: 0x000589F0
	public void lnPqGQTqcqaULhQZyHHBRVbypAoW(int A_1, int A_2)
	{
		if (A_1 < 0 || A_2 < 0)
		{
			return;
		}
		for (int i = this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count - 1; i >= 0; i--)
		{
			if (this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i].categoryId == A_1 && this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i].layoutId == A_2)
			{
				this.OwPunkuKyfObFxGgWcQWCUwVaSqD.RemoveAt(i);
				this.OqOMnEHJZYdKSJPbzMbKKHLbsiOrA.RemoveAt(i);
			}
		}
	}

	// Token: 0x06000C8E RID: 3214 RVA: 0x0005A868 File Offset: 0x00058A68
	public void CeZtxoOiKBBmGHXFjjAUyjVmjUEE(int A_1)
	{
		for (int i = this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count - 1; i >= 0; i--)
		{
			if (this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i].id == A_1)
			{
				this.OwPunkuKyfObFxGgWcQWCUwVaSqD.RemoveAt(i);
				this.OqOMnEHJZYdKSJPbzMbKKHLbsiOrA.RemoveAt(i);
			}
		}
	}

	// Token: 0x06000C8F RID: 3215 RVA: 0x0005A8C0 File Offset: 0x00058AC0
	public int oduEuuzBeozCZJTpbQBXwPaWLmhB(int A_1)
	{
		for (int i = 0; i < this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count; i++)
		{
			if (this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i].id == A_1)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000C90 RID: 3216 RVA: 0x0005A900 File Offset: 0x00058B00
	public int oduEuuzBeozCZJTpbQBXwPaWLmhB(int A_1, int A_2)
	{
		if (A_1 < 0 || A_2 < 0)
		{
			return -1;
		}
		for (int i = 0; i < this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count; i++)
		{
			if (this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i].categoryId == A_1 && this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i].layoutId == A_2)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000C91 RID: 3217 RVA: 0x0001AD09 File Offset: 0x00018F09
	public bool oirkpidGrGGBVBwILhlOiBoRmAJx(int A_1)
	{
		return this.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_1) >= 0;
	}

	// Token: 0x06000C92 RID: 3218 RVA: 0x0001AD18 File Offset: 0x00018F18
	public bool oirkpidGrGGBVBwILhlOiBoRmAJx(int A_1, int A_2)
	{
		return this.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_1, A_2) >= 0;
	}

	// Token: 0x06000C93 RID: 3219 RVA: 0x0005A964 File Offset: 0x00058B64
	public void XAirnyQMgVEOfKycQSuOAyFtPbzG(bool A_1)
	{
		if (!A_1)
		{
			this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Clear();
			this.OqOMnEHJZYdKSJPbzMbKKHLbsiOrA.Clear();
			return;
		}
		for (int i = this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count - 1; i >= 0; i--)
		{
			int categoryId = this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i].categoryId;
			InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(categoryId);
			if (mapCategory == null || mapCategory.userAssignable)
			{
				this.OwPunkuKyfObFxGgWcQWCUwVaSqD.RemoveAt(i);
				this.OqOMnEHJZYdKSJPbzMbKKHLbsiOrA.RemoveAt(i);
			}
		}
	}

	// Token: 0x06000C94 RID: 3220 RVA: 0x0005A9EC File Offset: 0x00058BEC
	public void XAirnyQMgVEOfKycQSuOAyFtPbzG(int A_1, bool A_2)
	{
		InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(A_1);
		if (mapCategory == null)
		{
			return;
		}
		if (A_2 && !mapCategory.userAssignable)
		{
			return;
		}
		for (int i = this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count - 1; i >= 0; i--)
		{
			int categoryId = this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i].categoryId;
			if (A_1 == categoryId)
			{
				this.OwPunkuKyfObFxGgWcQWCUwVaSqD.RemoveAt(i);
				this.OqOMnEHJZYdKSJPbzMbKKHLbsiOrA.RemoveAt(i);
			}
		}
	}

	// Token: 0x06000C95 RID: 3221 RVA: 0x0005AA60 File Offset: 0x00058C60
	public void AOIFfnqSlaQkYTHNfbDwDGMashdV(int A_1, bool A_2)
	{
		for (int i = this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count - 1; i >= 0; i--)
		{
			int categoryId = this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i].categoryId;
			if (A_1 == this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i].layoutId)
			{
				if (A_2)
				{
					InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(categoryId);
					if (mapCategory != null && !mapCategory.userAssignable)
					{
						goto IL_0072;
					}
				}
				this.OwPunkuKyfObFxGgWcQWCUwVaSqD.RemoveAt(i);
				this.OqOMnEHJZYdKSJPbzMbKKHLbsiOrA.RemoveAt(i);
			}
			IL_0072:;
		}
	}

	// Token: 0x06000C96 RID: 3222 RVA: 0x0001AD28 File Offset: 0x00018F28
	public IEnumerator<\u0001> GetEnumerator()
	{
		if (this.OwPunkuKyfObFxGgWcQWCUwVaSqD == null)
		{
			yield break;
		}
		int num;
		for (int i = 0; i < this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count; i = num + 1)
		{
			yield return this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i];
			num = i;
		}
		yield break;
	}

	// Token: 0x06000C97 RID: 3223 RVA: 0x0001AD37 File Offset: 0x00018F37
	IEnumerator IEnumerable.GetEnumerator()
	{
		return this.GetEnumerator();
	}

	// Token: 0x06000C98 RID: 3224 RVA: 0x0005AAE8 File Offset: 0x00058CE8
	public \u0001 uyJfPmMHQwASEPkZnHRbAwZoAajB(int A_1)
	{
		if (A_1 < 0)
		{
			return default(\u0001);
		}
		for (int i = 0; i < this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count; i++)
		{
			if (this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i].id == A_1)
			{
				return this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i];
			}
		}
		return default(\u0001);
	}

	// Token: 0x06000C99 RID: 3225 RVA: 0x0005AB48 File Offset: 0x00058D48
	public \u0001 uyJfPmMHQwASEPkZnHRbAwZoAajB(int A_1, int A_2)
	{
		if (A_1 < 0 || A_2 < 0)
		{
			return default(\u0001);
		}
		for (int i = 0; i < this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count; i++)
		{
			if (this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i].categoryId == A_1 && this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i].layoutId == A_2)
			{
				return this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i];
			}
		}
		return default(\u0001);
	}

	// Token: 0x06000C9A RID: 3226 RVA: 0x0005ABC8 File Offset: 0x00058DC8
	public \u0001 CYZoccJkpJZvHeHPKrxPRRQpKSuT(int A_1)
	{
		for (int i = 0; i < this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count; i++)
		{
			if (this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i].categoryId == A_1)
			{
				return this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i];
			}
		}
		return default(\u0001);
	}

	// Token: 0x06000C9B RID: 3227 RVA: 0x0005AC1C File Offset: 0x00058E1C
	public bool padFVsiFqCdlBBNWjpKWvGpVkDbQb(int A_1)
	{
		if (A_1 < 0)
		{
			return false;
		}
		int count = this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count;
		for (int i = 0; i < count; i++)
		{
			if (this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i].categoryId == A_1)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000C9C RID: 3228 RVA: 0x0005AC64 File Offset: 0x00058E64
	public int DTkgRUZPKTnhxgTgPJtlbluEVQxQ(bool A_1)
	{
		int count = this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			\u0001 u = this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i];
			if (u != null && u.enabled != A_1)
			{
				u.enabled = A_1;
				num++;
			}
		}
		return num;
	}

	// Token: 0x06000C9D RID: 3229 RVA: 0x0005ACC0 File Offset: 0x00058EC0
	public int OnkQwJkUwhMToIjDRQvckiPNXLrS(bool A_1, int A_2)
	{
		int count = this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			\u0001 u = this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i];
			if (u != null && u.categoryId == A_2 && u.enabled != A_1)
			{
				u.enabled = A_1;
				num++;
			}
		}
		return num;
	}

	// Token: 0x06000C9E RID: 3230 RVA: 0x0005AD2C File Offset: 0x00058F2C
	public int OnkQwJkUwhMToIjDRQvckiPNXLrS(bool A_1, int A_2, int A_3)
	{
		int count = this.OwPunkuKyfObFxGgWcQWCUwVaSqD.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			\u0001 u = this.OwPunkuKyfObFxGgWcQWCUwVaSqD[i];
			if (u != null && u.categoryId == A_2 && u.layoutId == A_3 && u.enabled != A_1)
			{
				u.enabled = A_1;
				num++;
			}
		}
		return num;
	}

	// Token: 0x040007F6 RID: 2038
	private readonly List<ControllerMap> OqOMnEHJZYdKSJPbzMbKKHLbsiOrA;

	// Token: 0x040007F7 RID: 2039
	private readonly IList<ControllerMap> yZBgXNtVIyTCXWJGXPMbPCkipwRu;

	// Token: 0x040007F8 RID: 2040
	public readonly ControllerType qObjmOgjslXFJfPpZEpfkQcUwLBr;

	// Token: 0x040007F9 RID: 2041
	public readonly int yJhlSzuVJYAKzKMDoXBaxDUDNrJN;

	// Token: 0x040007FA RID: 2042
	private readonly List<\u0001> OwPunkuKyfObFxGgWcQWCUwVaSqD;

	// Token: 0x040007FB RID: 2043
	private readonly IList<\u0001> WCJkIjoJRWEossFPwsqyHOgnCMjF;
}
