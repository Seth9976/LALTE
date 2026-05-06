using System;
using System.Collections.Generic;
using Rewired;
using Rewired.Utils;
using UnityEngine;

// Token: 0x02000442 RID: 1090
internal static class inaObZCgfBvMcyvKsthgRNfAcFCR
{
	// Token: 0x06002B4A RID: 11082 RVA: 0x000A8F30 File Offset: 0x000A7130
	public static void bZRksGFIeONlFQgUBDKCpUJxpaHN<\u0001, \u0002>(\u0001 A_0, \u0002 A_1, inaObZCgfBvMcyvKsthgRNfAcFCR.EventFunction<\u0001, \u0002> A_2) where \u0001 : class
	{
		if (A_2 == null)
		{
			throw new ArgumentNullException("executeDelegate");
		}
		if (A_0 == null)
		{
			throw new ArgumentNullException("handler");
		}
		try
		{
			A_2(A_0, A_1);
		}
		catch (Exception ex)
		{
			string text = "Caught exception in event handler:\n";
			Exception ex2 = ex;
			Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
		}
	}

	// Token: 0x06002B4B RID: 11083 RVA: 0x000A8F98 File Offset: 0x000A7198
	public static void bZRksGFIeONlFQgUBDKCpUJxpaHN<\u0001, \u0002>(IList<\u0001> A_0, \u0002 A_1, inaObZCgfBvMcyvKsthgRNfAcFCR.EventFunction<\u0001, \u0002> A_2) where \u0001 : class
	{
		if (A_2 == null)
		{
			throw new ArgumentNullException("executeDelegate");
		}
		if (A_0 == null)
		{
			throw new ArgumentNullException("handlers");
		}
		int count = A_0.Count;
		for (int i = 0; i < count; i++)
		{
			\u0001 u = A_0[i];
			if (u != null)
			{
				try
				{
					A_2(u, A_1);
				}
				catch (Exception ex)
				{
					string text = "Caught exception in event handler:\n";
					Exception ex2 = ex;
					Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
				}
			}
		}
	}

	// Token: 0x06002B4C RID: 11084 RVA: 0x000A9020 File Offset: 0x000A7220
	public static void OnsqWBxLAeagEPQDuyAjNkeBcbRIA<\u0001, \u0002>(IList<\u0001> A_0, \u0002 A_1, inaObZCgfBvMcyvKsthgRNfAcFCR.EventFunction<\u0001, \u0002> A_2, bool A_3) where \u0001 : class
	{
		if (A_2 == null)
		{
			throw new ArgumentNullException("executeDelegate");
		}
		if (A_0 == null)
		{
			throw new ArgumentNullException("handlers");
		}
		int num = A_0.Count;
		for (int i = 0; i < num; i++)
		{
			\u0001 u = A_0[i];
			if (u as Component == null)
			{
				if (A_3)
				{
					A_0.RemoveAt(i);
					i--;
					num--;
				}
			}
			else
			{
				try
				{
					A_2(u, A_1);
				}
				catch (Exception ex)
				{
					string text = "Caught exception in event handler:\n";
					Exception ex2 = ex;
					Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
				}
			}
		}
	}

	// Token: 0x02000443 RID: 1091
	// (Invoke) Token: 0x06002B4E RID: 11086
	[CustomObfuscation(rename = false)]
	public delegate void EventFunction<T, TArgs>(T handler, TArgs value) where T : class;

	// Token: 0x02000444 RID: 1092
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	public class HierarchyEventHelper<THandler, TValue> where THandler : class
	{
		// Token: 0x06002B51 RID: 11089 RVA: 0x0002F8D3 File Offset: 0x0002DAD3
		public HierarchyEventHelper(inaObZCgfBvMcyvKsthgRNfAcFCR.EventFunction<THandler, TValue> A_1)
			: this(A_1, inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<THandler, TValue>.sIKdtteVQXPbcbpRBTroHQpaiiBRB.Self | inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<THandler, TValue>.sIKdtteVQXPbcbpRBTroHQpaiiBRB.Children)
		{
		}

		// Token: 0x06002B52 RID: 11090 RVA: 0x0002F8DD File Offset: 0x0002DADD
		public HierarchyEventHelper(inaObZCgfBvMcyvKsthgRNfAcFCR.EventFunction<THandler, TValue> A_1, inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<THandler, TValue>.sIKdtteVQXPbcbpRBTroHQpaiiBRB A_2)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("delegate");
			}
			this.xbjjNolONGeYmocFBYIakeilOFtk = A_1;
			this.XckYFzDpGMahRJvhsVxFBQSuDMCrA = new List<THandler>();
			this.RvQJBSYqLnoewQxuftOKlDpYBvAS = A_2;
		}

		// Token: 0x06002B53 RID: 11091 RVA: 0x0002F90C File Offset: 0x0002DB0C
		public void ExecuteOnAll(TValue value)
		{
			inaObZCgfBvMcyvKsthgRNfAcFCR.OnsqWBxLAeagEPQDuyAjNkeBcbRIA<THandler, TValue>(this.XckYFzDpGMahRJvhsVxFBQSuDMCrA, value, this.xbjjNolONGeYmocFBYIakeilOFtk, true);
		}

		// Token: 0x06002B54 RID: 11092 RVA: 0x000A90C8 File Offset: 0x000A72C8
		public void GetHandlers(Transform transform)
		{
			if ((this.RvQJBSYqLnoewQxuftOKlDpYBvAS & inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<THandler, TValue>.sIKdtteVQXPbcbpRBTroHQpaiiBRB.Self) != inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<THandler, TValue>.sIKdtteVQXPbcbpRBTroHQpaiiBRB.None && (this.RvQJBSYqLnoewQxuftOKlDpYBvAS & inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<THandler, TValue>.sIKdtteVQXPbcbpRBTroHQpaiiBRB.Children) != inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<THandler, TValue>.sIKdtteVQXPbcbpRBTroHQpaiiBRB.None && (this.RvQJBSYqLnoewQxuftOKlDpYBvAS & inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<THandler, TValue>.sIKdtteVQXPbcbpRBTroHQpaiiBRB.Parents) != inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<THandler, TValue>.sIKdtteVQXPbcbpRBTroHQpaiiBRB.None)
			{
				UnityTools.GetComponentsInSelfAndChildren<THandler>(transform.root, this.XckYFzDpGMahRJvhsVxFBQSuDMCrA, false);
				return;
			}
			if ((this.RvQJBSYqLnoewQxuftOKlDpYBvAS & inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<THandler, TValue>.sIKdtteVQXPbcbpRBTroHQpaiiBRB.Children) != inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<THandler, TValue>.sIKdtteVQXPbcbpRBTroHQpaiiBRB.None)
			{
				if ((this.RvQJBSYqLnoewQxuftOKlDpYBvAS & inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<THandler, TValue>.sIKdtteVQXPbcbpRBTroHQpaiiBRB.Self) != inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<THandler, TValue>.sIKdtteVQXPbcbpRBTroHQpaiiBRB.None)
				{
					UnityTools.GetComponentsInSelfAndChildren<THandler>(transform, this.XckYFzDpGMahRJvhsVxFBQSuDMCrA, true);
				}
				else
				{
					UnityTools.GetComponents<THandler>(transform, this.XckYFzDpGMahRJvhsVxFBQSuDMCrA, true);
				}
			}
			if ((this.RvQJBSYqLnoewQxuftOKlDpYBvAS & inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<THandler, TValue>.sIKdtteVQXPbcbpRBTroHQpaiiBRB.Parents) != inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<THandler, TValue>.sIKdtteVQXPbcbpRBTroHQpaiiBRB.None)
			{
				UnityTools.GetComponentsInParents<THandler>(transform, this.XckYFzDpGMahRJvhsVxFBQSuDMCrA, true);
			}
		}

		// Token: 0x04001A66 RID: 6758
		private readonly inaObZCgfBvMcyvKsthgRNfAcFCR.EventFunction<THandler, TValue> xbjjNolONGeYmocFBYIakeilOFtk;

		// Token: 0x04001A67 RID: 6759
		private readonly List<THandler> XckYFzDpGMahRJvhsVxFBQSuDMCrA;

		// Token: 0x04001A68 RID: 6760
		private readonly inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<THandler, TValue>.sIKdtteVQXPbcbpRBTroHQpaiiBRB RvQJBSYqLnoewQxuftOKlDpYBvAS;

		// Token: 0x02000445 RID: 1093
		[Flags]
		public enum sIKdtteVQXPbcbpRBTroHQpaiiBRB
		{
			// Token: 0x04001A6A RID: 6762
			None = 0,
			// Token: 0x04001A6B RID: 6763
			Self = 1,
			// Token: 0x04001A6C RID: 6764
			Children = 4,
			// Token: 0x04001A6D RID: 6765
			Parents = 8,
			// Token: 0x04001A6E RID: 6766
			All = -1
		}
	}
}
