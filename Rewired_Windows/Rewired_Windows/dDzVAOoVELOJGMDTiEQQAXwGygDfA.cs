using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Rewired.ControllerExtensions;
using Rewired.Interfaces;
using Rewired.Utils;
using UnityEngine;

// Token: 0x02000002 RID: 2
internal class dDzVAOoVELOJGMDTiEQQAXwGygDfA : ISteamControllerInternal
{
	// Token: 0x06000001 RID: 1 RVA: 0x000024B0 File Offset: 0x000006B0
	public static void BozqYqKxwiQuLxEKAhfDTzTJEiAU(Dictionary<string, ulong> A_0)
	{
		if (A_0 == null || A_0.Count == 0)
		{
			return;
		}
		dDzVAOoVELOJGMDTiEQQAXwGygDfA.EWrzcePLjuzXHMfbZJyLsLuAgERK = A_0;
		dDzVAOoVELOJGMDTiEQQAXwGygDfA.UkpBZyDjIZwbtusUWbLNIOferVTs = CollectionTools.CreateInverseDictionary<string, ulong>(A_0);
	}

	// Token: 0x06000002 RID: 2 RVA: 0x000024CF File Offset: 0x000006CF
	public static void qnMsEuogwohQfezUNHslfOeISkKw(Dictionary<string, ulong> A_0)
	{
		if (A_0 == null || A_0.Count == 0)
		{
			return;
		}
		dDzVAOoVELOJGMDTiEQQAXwGygDfA.PVHudmkLVlTBvHxpnWXiicobVymf = A_0;
		dDzVAOoVELOJGMDTiEQQAXwGygDfA.PJXgRjEsngjCAzsrZPemwHSqGSySA = CollectionTools.CreateInverseDictionary<string, ulong>(A_0);
	}

	// Token: 0x06000003 RID: 3 RVA: 0x000024EE File Offset: 0x000006EE
	public static void WmyTpLXnHMLsVCBzhrCdQweGxZub(Dictionary<string, ulong> A_0)
	{
		if (A_0 == null || A_0.Count == 0)
		{
			return;
		}
		dDzVAOoVELOJGMDTiEQQAXwGygDfA.wqqyOXdjJWjpZKcDLdmKKAAMknrQ = A_0;
		dDzVAOoVELOJGMDTiEQQAXwGygDfA.uQTHpabOVtCAcJFLzAKJZlZWLVhfA = CollectionTools.CreateInverseDictionary<string, ulong>(A_0);
	}

	// Token: 0x06000004 RID: 4 RVA: 0x0000250D File Offset: 0x0000070D
	public dDzVAOoVELOJGMDTiEQQAXwGygDfA(ulong A_1)
	{
		this.RDArannaoKuLSyXmrsVWthmCLGIr = A_1;
		this.mHvEHIEeWUMeywxgftlupKdtCgIhA = new fyPMXsjQhTQJkgzuEwQHmbrkNwQC[8L];
		this.rfYaipgQPSUnBacHiCeiAnqoTSDwA = new List<SteamControllerActionOrigin>(8);
		this.OnOYTyXPFCaRXHHuwRGdOGOJFLuLA = new ReadOnlyCollection<SteamControllerActionOrigin>(this.rfYaipgQPSUnBacHiCeiAnqoTSDwA);
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000005 RID: 5 RVA: 0x00002547 File Offset: 0x00000747
	public int MaxActionSourceCount
	{
		get
		{
			return 8;
		}
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x06000006 RID: 6 RVA: 0x0000254A File Offset: 0x0000074A
	public bool IsConnected
	{
		get
		{
			return aKJZbBDcViMOHnaEFMqVhUKONuwX.gyLWIDqpGCZMYwXfTpmUKLBadsGX(this.RDArannaoKuLSyXmrsVWthmCLGIr);
		}
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00002557 File Offset: 0x00000757
	public string GetActionSetName(ulong handle)
	{
		return this.QIkCRWkMUnJtZRWHihohGvhVKxWDA(dDzVAOoVELOJGMDTiEQQAXwGygDfA.UkpBZyDjIZwbtusUWbLNIOferVTs, handle);
	}

	// Token: 0x06000008 RID: 8 RVA: 0x00002565 File Offset: 0x00000765
	public string GetDigitalActionName(ulong handle)
	{
		return this.QIkCRWkMUnJtZRWHihohGvhVKxWDA(dDzVAOoVELOJGMDTiEQQAXwGygDfA.uQTHpabOVtCAcJFLzAKJZlZWLVhfA, handle);
	}

	// Token: 0x06000009 RID: 9 RVA: 0x00002573 File Offset: 0x00000773
	public string GetAnalogActionName(ulong handle)
	{
		return this.QIkCRWkMUnJtZRWHihohGvhVKxWDA(dDzVAOoVELOJGMDTiEQQAXwGygDfA.PJXgRjEsngjCAzsrZPemwHSqGSySA, handle);
	}

	// Token: 0x0600000A RID: 10 RVA: 0x00002581 File Offset: 0x00000781
	public ulong GetActionSetHandle(ref string actionSetName)
	{
		return this.iQVJRRJtpDEXrhjQtyeAUeLHycsC(dDzVAOoVELOJGMDTiEQQAXwGygDfA.EWrzcePLjuzXHMfbZJyLsLuAgERK, ref actionSetName);
	}

	// Token: 0x0600000B RID: 11 RVA: 0x0000258F File Offset: 0x0000078F
	public ulong GetDigitalActionHandle(ref string actionName)
	{
		return this.iQVJRRJtpDEXrhjQtyeAUeLHycsC(dDzVAOoVELOJGMDTiEQQAXwGygDfA.wqqyOXdjJWjpZKcDLdmKKAAMknrQ, ref actionName);
	}

	// Token: 0x0600000C RID: 12 RVA: 0x0000259D File Offset: 0x0000079D
	public ulong GetAnalogActionHandle(ref string actionName)
	{
		return this.iQVJRRJtpDEXrhjQtyeAUeLHycsC(dDzVAOoVELOJGMDTiEQQAXwGygDfA.PVHudmkLVlTBvHxpnWXiicobVymf, ref actionName);
	}

	// Token: 0x0600000D RID: 13 RVA: 0x0000DD88 File Offset: 0x0000BF88
	public Vector2 GetAnalogActionValue(ulong actionHandle)
	{
		Vector2 vector;
		if (actionHandle == 0UL)
		{
			vector = default(Vector2);
			return vector;
		}
		try
		{
			wIFHtfnqnmUTZyJRXHCZPpFEVNIB wIFHtfnqnmUTZyJRXHCZPpFEVNIB = aKJZbBDcViMOHnaEFMqVhUKONuwX.GgbCtyIxIbQtKrSwpepjCAaqgGSVA.oRfkcBnhnuwtViFvOBOaLQZBGKzV(this.RDArannaoKuLSyXmrsVWthmCLGIr, actionHandle);
			if (!wIFHtfnqnmUTZyJRXHCZPpFEVNIB.jnaZRfiVLFwwvjtBFQGTCXwYHsXb)
			{
				vector = default(Vector2);
				vector = vector;
			}
			else
			{
				vector = new Vector2(wIFHtfnqnmUTZyJRXHCZPpFEVNIB.ozxaWfjedwepkuKlROLUuvqKtSeb, wIFHtfnqnmUTZyJRXHCZPpFEVNIB.EiiDZMXxxBnfQFESGeobcMwSHSWo);
			}
		}
		catch
		{
			vector = default(Vector2);
		}
		return vector;
	}

	// Token: 0x0600000E RID: 14 RVA: 0x0000DDFC File Offset: 0x0000BFFC
	public Vector2 GetAnalogActionValue(ref string actionName)
	{
		ulong analogActionHandle = this.GetAnalogActionHandle(ref actionName);
		return this.GetAnalogActionValue(analogActionHandle);
	}

	// Token: 0x0600000F RID: 15 RVA: 0x0000DE18 File Offset: 0x0000C018
	public bool GetDigitalActionValue(ulong actionHandle)
	{
		if (actionHandle == 0UL)
		{
			return false;
		}
		bool flag;
		try
		{
			PPgMDetHwTRWvDBIryVGLOZscnYx ppgMDetHwTRWvDBIryVGLOZscnYx = aKJZbBDcViMOHnaEFMqVhUKONuwX.GgbCtyIxIbQtKrSwpepjCAaqgGSVA.WSwfKDeNjRYUqNPfZCHUPFcJaMvd(this.RDArannaoKuLSyXmrsVWthmCLGIr, actionHandle);
			Debug.Log(string.Concat(new string[]
			{
				actionHandle.ToString(),
				" state = ",
				ppgMDetHwTRWvDBIryVGLOZscnYx.LGZZAZmBEtjhrFhGakQkesLvlRdP.ToString(),
				" active = ",
				ppgMDetHwTRWvDBIryVGLOZscnYx.jnaZRfiVLFwwvjtBFQGTCXwYHsXb.ToString()
			}));
			flag = ppgMDetHwTRWvDBIryVGLOZscnYx.jnaZRfiVLFwwvjtBFQGTCXwYHsXb && ppgMDetHwTRWvDBIryVGLOZscnYx.LGZZAZmBEtjhrFhGakQkesLvlRdP;
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x06000010 RID: 16 RVA: 0x0000DEB0 File Offset: 0x0000C0B0
	public bool GetDigitalActionValue(ref string actionName)
	{
		ulong digitalActionHandle = this.GetDigitalActionHandle(ref actionName);
		return this.GetDigitalActionValue(digitalActionHandle);
	}

	// Token: 0x06000011 RID: 17 RVA: 0x0000DECC File Offset: 0x0000C0CC
	public bool SetActiveActionSet(ulong actionSetHandle)
	{
		if (actionSetHandle == 0UL)
		{
			return false;
		}
		bool flag;
		try
		{
			aKJZbBDcViMOHnaEFMqVhUKONuwX.GgbCtyIxIbQtKrSwpepjCAaqgGSVA.TsMSpaNkVYmqkJluxMxBGNOyiDEC(this.RDArannaoKuLSyXmrsVWthmCLGIr, actionSetHandle);
			flag = true;
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x06000012 RID: 18 RVA: 0x0000DF0C File Offset: 0x0000C10C
	public bool SetActiveActionSet(ref string actionSetName)
	{
		ulong actionSetHandle = this.GetActionSetHandle(ref actionSetName);
		return this.SetActiveActionSet(actionSetHandle);
	}

	// Token: 0x06000013 RID: 19 RVA: 0x000025AB File Offset: 0x000007AB
	public ulong GetActiveActionSetHandle()
	{
		return aKJZbBDcViMOHnaEFMqVhUKONuwX.GgbCtyIxIbQtKrSwpepjCAaqgGSVA.yFUbMhECRDhueAZuafIcjigVbBspA(this.RDArannaoKuLSyXmrsVWthmCLGIr);
	}

	// Token: 0x06000014 RID: 20 RVA: 0x000025BD File Offset: 0x000007BD
	public string GetActiveActionSetName()
	{
		return this.QIkCRWkMUnJtZRWHihohGvhVKxWDA(dDzVAOoVELOJGMDTiEQQAXwGygDfA.UkpBZyDjIZwbtusUWbLNIOferVTs, aKJZbBDcViMOHnaEFMqVhUKONuwX.GgbCtyIxIbQtKrSwpepjCAaqgGSVA.yFUbMhECRDhueAZuafIcjigVbBspA(this.RDArannaoKuLSyXmrsVWthmCLGIr));
	}

	// Token: 0x06000015 RID: 21 RVA: 0x000025DA File Offset: 0x000007DA
	public void ShowBindingPanel()
	{
		aKJZbBDcViMOHnaEFMqVhUKONuwX.GgbCtyIxIbQtKrSwpepjCAaqgGSVA.wiFptzZKonAlJjmxrmIkTwPTePM(this.RDArannaoKuLSyXmrsVWthmCLGIr);
	}

	// Token: 0x06000016 RID: 22 RVA: 0x000025ED File Offset: 0x000007ED
	public void SetHapticPulse(SteamControllerPadType triggerPad, float durationSeconds)
	{
		if (durationSeconds < 0f)
		{
			durationSeconds = 0f;
		}
		aKJZbBDcViMOHnaEFMqVhUKONuwX.GgbCtyIxIbQtKrSwpepjCAaqgGSVA.twifHDimCpAcyOyAPGGUydWvfIdBA(this.RDArannaoKuLSyXmrsVWthmCLGIr, (uint)triggerPad, (ushort)(durationSeconds * 1000000f));
	}

	// Token: 0x06000017 RID: 23 RVA: 0x00002617 File Offset: 0x00000817
	public void SetHapticPulse(SteamControllerPadType triggerPad, ushort durationMicroSeconds)
	{
		aKJZbBDcViMOHnaEFMqVhUKONuwX.GgbCtyIxIbQtKrSwpepjCAaqgGSVA.twifHDimCpAcyOyAPGGUydWvfIdBA(this.RDArannaoKuLSyXmrsVWthmCLGIr, (uint)triggerPad, durationMicroSeconds);
	}

	// Token: 0x06000018 RID: 24 RVA: 0x0000262B File Offset: 0x0000082B
	public IList<SteamControllerActionOrigin> GetDigitalActionOrigins(ref string actionSetName, ref string actionName)
	{
		return this.GetDigitalActionOrigins(this.iQVJRRJtpDEXrhjQtyeAUeLHycsC(dDzVAOoVELOJGMDTiEQQAXwGygDfA.EWrzcePLjuzXHMfbZJyLsLuAgERK, ref actionSetName), this.iQVJRRJtpDEXrhjQtyeAUeLHycsC(dDzVAOoVELOJGMDTiEQQAXwGygDfA.wqqyOXdjJWjpZKcDLdmKKAAMknrQ, ref actionName));
	}

	// Token: 0x06000019 RID: 25 RVA: 0x0000DF28 File Offset: 0x0000C128
	public IList<SteamControllerActionOrigin> GetDigitalActionOrigins(ulong actionSetHandle, ulong actionHandle)
	{
		this.rfYaipgQPSUnBacHiCeiAnqoTSDwA.Clear();
		if (actionSetHandle == 0UL || actionHandle == 0UL)
		{
			return this.OnOYTyXPFCaRXHHuwRGdOGOJFLuLA;
		}
		int num = aKJZbBDcViMOHnaEFMqVhUKONuwX.GgbCtyIxIbQtKrSwpepjCAaqgGSVA.VOhnQstDiOuDCVSjDFZuFFgCdgBeb(this.RDArannaoKuLSyXmrsVWthmCLGIr, actionSetHandle, actionHandle, this.mHvEHIEeWUMeywxgftlupKdtCgIhA);
		for (int i = 0; i < num; i++)
		{
			this.rfYaipgQPSUnBacHiCeiAnqoTSDwA.Add((SteamControllerActionOrigin)this.mHvEHIEeWUMeywxgftlupKdtCgIhA[i]);
		}
		return this.OnOYTyXPFCaRXHHuwRGdOGOJFLuLA;
	}

	// Token: 0x0600001A RID: 26 RVA: 0x0000264B File Offset: 0x0000084B
	public IList<SteamControllerActionOrigin> GetAnalogActionOrigins(ref string actionSetName, ref string actionName)
	{
		return this.GetAnalogActionOrigins(this.iQVJRRJtpDEXrhjQtyeAUeLHycsC(dDzVAOoVELOJGMDTiEQQAXwGygDfA.EWrzcePLjuzXHMfbZJyLsLuAgERK, ref actionSetName), this.iQVJRRJtpDEXrhjQtyeAUeLHycsC(dDzVAOoVELOJGMDTiEQQAXwGygDfA.PVHudmkLVlTBvHxpnWXiicobVymf, ref actionName));
	}

	// Token: 0x0600001B RID: 27 RVA: 0x0000DF8C File Offset: 0x0000C18C
	public IList<SteamControllerActionOrigin> GetAnalogActionOrigins(ulong actionSetHandle, ulong actionHandle)
	{
		this.rfYaipgQPSUnBacHiCeiAnqoTSDwA.Clear();
		if (actionSetHandle == 0UL || actionHandle == 0UL)
		{
			return this.OnOYTyXPFCaRXHHuwRGdOGOJFLuLA;
		}
		int num = aKJZbBDcViMOHnaEFMqVhUKONuwX.GgbCtyIxIbQtKrSwpepjCAaqgGSVA.TJMuIOpQWlUedqvNKcKJeBYxaMkA(this.RDArannaoKuLSyXmrsVWthmCLGIr, actionSetHandle, actionHandle, this.mHvEHIEeWUMeywxgftlupKdtCgIhA);
		for (int i = 0; i < num; i++)
		{
			this.rfYaipgQPSUnBacHiCeiAnqoTSDwA.Add((SteamControllerActionOrigin)this.mHvEHIEeWUMeywxgftlupKdtCgIhA[i]);
		}
		return this.OnOYTyXPFCaRXHHuwRGdOGOJFLuLA;
	}

	// Token: 0x0600001C RID: 28 RVA: 0x0000DFF0 File Offset: 0x0000C1F0
	private ulong iQVJRRJtpDEXrhjQtyeAUeLHycsC(Dictionary<string, ulong> A_1, ref string A_2)
	{
		if (A_1 == null || string.IsNullOrEmpty(A_2))
		{
			return 0UL;
		}
		ulong num;
		if (!A_1.TryGetValue(A_2, ref num))
		{
			return 0UL;
		}
		return num;
	}

	// Token: 0x0600001D RID: 29 RVA: 0x0000E01C File Offset: 0x0000C21C
	private string QIkCRWkMUnJtZRWHihohGvhVKxWDA(Dictionary<ulong, string> A_1, ulong A_2)
	{
		if (A_1 == null || A_2 == 0UL)
		{
			return string.Empty;
		}
		string text;
		if (!A_1.TryGetValue(A_2, ref text))
		{
			return string.Empty;
		}
		return text;
	}

	// Token: 0x04000001 RID: 1
	private static Dictionary<string, ulong> EWrzcePLjuzXHMfbZJyLsLuAgERK;

	// Token: 0x04000002 RID: 2
	private static Dictionary<string, ulong> PVHudmkLVlTBvHxpnWXiicobVymf;

	// Token: 0x04000003 RID: 3
	private static Dictionary<string, ulong> wqqyOXdjJWjpZKcDLdmKKAAMknrQ;

	// Token: 0x04000004 RID: 4
	private static Dictionary<ulong, string> UkpBZyDjIZwbtusUWbLNIOferVTs;

	// Token: 0x04000005 RID: 5
	private static Dictionary<ulong, string> PJXgRjEsngjCAzsrZPemwHSqGSySA;

	// Token: 0x04000006 RID: 6
	private static Dictionary<ulong, string> uQTHpabOVtCAcJFLzAKJZlZWLVhfA;

	// Token: 0x04000007 RID: 7
	public readonly ulong RDArannaoKuLSyXmrsVWthmCLGIr;

	// Token: 0x04000008 RID: 8
	private fyPMXsjQhTQJkgzuEwQHmbrkNwQC[] mHvEHIEeWUMeywxgftlupKdtCgIhA;

	// Token: 0x04000009 RID: 9
	private List<SteamControllerActionOrigin> rfYaipgQPSUnBacHiCeiAnqoTSDwA;

	// Token: 0x0400000A RID: 10
	private ReadOnlyCollection<SteamControllerActionOrigin> OnOYTyXPFCaRXHHuwRGdOGOJFLuLA;
}
