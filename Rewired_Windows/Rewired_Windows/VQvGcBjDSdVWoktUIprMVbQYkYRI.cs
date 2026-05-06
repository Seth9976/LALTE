using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Rewired;
using Rewired.Config;
using Rewired.Data.Mapping;
using Rewired.Interfaces;
using Rewired.Libraries.SharpDX.RawInput;
using Rewired.Libraries.SharpDX.Windows.Forms;
using Rewired.Utils;
using UnityEngine;

// Token: 0x020000C2 RID: 194
internal class VQvGcBjDSdVWoktUIprMVbQYkYRI : IUnifiedKeyboardSource, IDisposable, IGetSetEnabled
{
	// Token: 0x0600067B RID: 1659 RVA: 0x00023F0C File Offset: 0x0002210C
	static VQvGcBjDSdVWoktUIprMVbQYkYRI()
	{
		Dictionary<int, Dictionary<int, KeyCode>> dictionary = new Dictionary<int, Dictionary<int, KeyCode>>();
		int num = 1033;
		Dictionary<int, KeyCode> dictionary2 = new Dictionary<int, KeyCode>();
		dictionary2.Add(222, KeyCode.Quote);
		dictionary2.Add(188, KeyCode.Comma);
		dictionary2.Add(189, KeyCode.Minus);
		dictionary2.Add(190, KeyCode.Period);
		dictionary2.Add(191, KeyCode.Slash);
		dictionary2.Add(186, KeyCode.Semicolon);
		dictionary2.Add(187, KeyCode.Equals);
		dictionary2.Add(219, KeyCode.LeftBracket);
		dictionary2.Add(220, KeyCode.Backslash);
		dictionary2.Add(221, KeyCode.RightBracket);
		dictionary2.Add(192, KeyCode.BackQuote);
		dictionary2.Add(223, KeyCode.BackQuote);
		dictionary.Add(num, dictionary2);
		int num2 = 2057;
		Dictionary<int, KeyCode> dictionary3 = new Dictionary<int, KeyCode>();
		dictionary3.Add(223, KeyCode.BackQuote);
		dictionary3.Add(192, KeyCode.Quote);
		dictionary.Add(num2, dictionary3);
		int num3 = 1106;
		Dictionary<int, KeyCode> dictionary4 = new Dictionary<int, KeyCode>();
		dictionary4.Add(223, KeyCode.BackQuote);
		dictionary4.Add(192, KeyCode.Quote);
		dictionary.Add(num3, dictionary4);
		int num4 = 1031;
		Dictionary<int, KeyCode> dictionary5 = new Dictionary<int, KeyCode>();
		dictionary5.Add(219, KeyCode.Backslash);
		dictionary5.Add(221, KeyCode.BackQuote);
		dictionary.Add(num4, dictionary5);
		VQvGcBjDSdVWoktUIprMVbQYkYRI.rrpBXFYQPWtRGknbxGAGdfbqcRDW = dictionary;
		VQvGcBjDSdVWoktUIprMVbQYkYRI.TwtDapDQIVOzjJAlPqDKHVSCgLdAc = new int[]
		{
			186, 191, 192, 219, 220, 221, 222, 223, 226, 226,
			254, 221, 188, 189, 219, 190, 220, 187, 191, 222,
			186, 192
		};
		int[] keyboardKeyValues = Consts._keyboardKeyValues;
		int num5 = keyboardKeyValues.Length;
		for (int i = 0; i < num5; i++)
		{
			if (keyboardKeyValues[i] > VQvGcBjDSdVWoktUIprMVbQYkYRI.QNrRjnZdCdmzzGlCzMAAyFNDgeMIA)
			{
				VQvGcBjDSdVWoktUIprMVbQYkYRI.QNrRjnZdCdmzzGlCzMAAyFNDgeMIA = keyboardKeyValues[i];
			}
		}
		VQvGcBjDSdVWoktUIprMVbQYkYRI.EcUOHyqKNsaRRRwBGMTgLzFMFooJ = new int[VQvGcBjDSdVWoktUIprMVbQYkYRI.QNrRjnZdCdmzzGlCzMAAyFNDgeMIA + 1];
		ArrayTools.Fill<int>(VQvGcBjDSdVWoktUIprMVbQYkYRI.EcUOHyqKNsaRRRwBGMTgLzFMFooJ, -1);
		for (int j = 0; j < num5; j++)
		{
			VQvGcBjDSdVWoktUIprMVbQYkYRI.EcUOHyqKNsaRRRwBGMTgLzFMFooJ[keyboardKeyValues[j]] = j;
		}
	}

	// Token: 0x0600067C RID: 1660 RVA: 0x000240E4 File Offset: 0x000222E4
	public VQvGcBjDSdVWoktUIprMVbQYkYRI(UpdateLoopSetting A_1)
	{
		this.BhIChbpLUYmZXbYJRkELqZSaMhIA();
		this.jhISVPTgdhCnEiZRCgBRAAkxqCujA = new UpdateLoopDataSet<VQvGcBjDSdVWoktUIprMVbQYkYRI.GZvKSCljBzgpZgHkkhdUpzzCsoGI>(A_1);
		using (TempListPool.TList<UpdateLoopType> tlist = TempListPool.GetTList<UpdateLoopType>(3))
		{
			List<UpdateLoopType> list = tlist.list;
			EnumConverter.ToUpdateLoopTypes(A_1, list);
			for (int i = 0; i < list.Count; i++)
			{
				this.jhISVPTgdhCnEiZRCgBRAAkxqCujA[i] = new VQvGcBjDSdVWoktUIprMVbQYkYRI.GZvKSCljBzgpZgHkkhdUpzzCsoGI(list[i]);
			}
		}
		this.UGoaLrFAgwGtphQvWfRWCSwxpizLA = ReInput.IsInputAllowed(ControllerType.Keyboard);
		this.enabled = true;
		ReInput.ApplicationFocusChangedEvent += new Action<bool>(this.ZHxStfhfThLzwRstGUREUQeubwbDA);
		ReInput.EditorPauseChangedEvent += new Action<bool>(this.KrVBaDPAKZkOfIWOUpxFdnWrJwcE);
		ReInput.UpdateEndedEvent += new Action<UpdateLoopType>(this.vsjvQKReFBvDlbJfZUdCwarobjPHA);
		ReInput.TimeScalePauseChangedEvent += new Action<bool>(this.aTTpQDXSxLgNQzBVcdADFKmGnyqL);
	}

	// Token: 0x0600067D RID: 1661 RVA: 0x000241E4 File Offset: 0x000223E4
	public unsafe void LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(UpdateLoopType A_1)
	{
		this.jhISVPTgdhCnEiZRCgBRAAkxqCujA.SetUpdateLoop(A_1);
		this.UGoaLrFAgwGtphQvWfRWCSwxpizLA = ReInput.IsInputAllowed(ControllerType.Keyboard);
		object xyszFQmrKbCisSnvXBWvqTBDYvbQ = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
		lock (xyszFQmrKbCisSnvXBWvqTBDYvbQ)
		{
			try
			{
				byte* ptr = stackalloc byte[(UIntPtr)256];
				if (aPTFhcKXsMugbpYfeQRRuaRnxIuN.vOQaQqkEWWtmWpBmlebIzaQLFcxpA((IntPtr)((void*)ptr)))
				{
					int i = 0;
					while (i < 256)
					{
						if (i <= 6)
						{
							if (i - 1 > 1 && i - 4 > 2)
							{
								goto IL_007D;
							}
						}
						else if (i - 16 > 2 && i != 65536 && i != 131072)
						{
							goto IL_007D;
						}
						IL_0199:
						i++;
						continue;
						IL_007D:
						if ((ptr[i] & 128) <= 0)
						{
							if (this.LimUhtUraahSQaZKERLIsBqmDQJF[i])
							{
								this.LfFKxGMYkSEJJcFrDjVyDVEZAIre.fkuIWKGgkyrjekkPugKpqpLgnGCB();
								this.LfFKxGMYkSEJJcFrDjVyDVEZAIre.fxiNCQSNLTvMXAnhHpTPzBbybAUu = ReInput.realTime;
								this.LfFKxGMYkSEJJcFrDjVyDVEZAIre.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA = IntPtr.Zero;
								this.LfFKxGMYkSEJJcFrDjVyDVEZAIre.YVMNDZsLflfiDFwhXMCbUUBLAOQfb = (Keys)i;
								this.LfFKxGMYkSEJJcFrDjVyDVEZAIre.etPkAQvhMNzokTeQnxGZfviKeNbA = 0;
								this.LfFKxGMYkSEJJcFrDjVyDVEZAIre.vcyfdmbfiNoWsyMKmAxrDeBdvwNRb = ScanCodeFlags.Break;
								this.LfFKxGMYkSEJJcFrDjVyDVEZAIre.cYkQJEdJYnmWQFxNYdvPmZrzilOH = KeyState.KeyUp;
								this.LfFKxGMYkSEJJcFrDjVyDVEZAIre.yWqCzNLDYRqfgOwtbnspdgdiJqUt = 0;
								this.tXsZHajUCQutjPkcjovksHiejjwU(this.LfFKxGMYkSEJJcFrDjVyDVEZAIre);
								goto IL_0199;
							}
							goto IL_0199;
						}
						else
						{
							if (!this.LimUhtUraahSQaZKERLIsBqmDQJF[i])
							{
								this.LfFKxGMYkSEJJcFrDjVyDVEZAIre.fkuIWKGgkyrjekkPugKpqpLgnGCB();
								this.LfFKxGMYkSEJJcFrDjVyDVEZAIre.fxiNCQSNLTvMXAnhHpTPzBbybAUu = ReInput.realTime;
								this.LfFKxGMYkSEJJcFrDjVyDVEZAIre.NqhaIfBTdqnXNjEQHEXHFdvtsmSlA = IntPtr.Zero;
								this.LfFKxGMYkSEJJcFrDjVyDVEZAIre.YVMNDZsLflfiDFwhXMCbUUBLAOQfb = (Keys)i;
								this.LfFKxGMYkSEJJcFrDjVyDVEZAIre.etPkAQvhMNzokTeQnxGZfviKeNbA = 0;
								this.LfFKxGMYkSEJJcFrDjVyDVEZAIre.vcyfdmbfiNoWsyMKmAxrDeBdvwNRb = ScanCodeFlags.Make;
								this.LfFKxGMYkSEJJcFrDjVyDVEZAIre.cYkQJEdJYnmWQFxNYdvPmZrzilOH = KeyState.KeyFirst;
								this.LfFKxGMYkSEJJcFrDjVyDVEZAIre.yWqCzNLDYRqfgOwtbnspdgdiJqUt = 0;
								this.tXsZHajUCQutjPkcjovksHiejjwU(this.LfFKxGMYkSEJJcFrDjVyDVEZAIre);
								goto IL_0199;
							}
							goto IL_0199;
						}
					}
				}
			}
			catch
			{
			}
		}
	}

	// Token: 0x0600067E RID: 1662 RVA: 0x000243DC File Offset: 0x000225DC
	public void tXsZHajUCQutjPkcjovksHiejjwU(CKZCiIFuQIXofbNLmpgaxQOfMZtCb A_1)
	{
		if (!this.UGoaLrFAgwGtphQvWfRWCSwxpizLA)
		{
			return;
		}
		switch (A_1.YVMNDZsLflfiDFwhXMCbUUBLAOQfb)
		{
		case Keys.ShiftKey:
			A_1.YVMNDZsLflfiDFwhXMCbUUBLAOQfb = (Keys)aPTFhcKXsMugbpYfeQRRuaRnxIuN.IUCFxeowulFZFuRFzhhikIHNDyVFb((uint)A_1.etPkAQvhMNzokTeQnxGZfviKeNbA, MlneTZGjmuEZLRifKMuVPzCOUbYU.prdcfpfyKNcHAiwvAJPUFrTLQRVoc);
			if (A_1.YVMNDZsLflfiDFwhXMCbUUBLAOQfb != Keys.LShiftKey && A_1.YVMNDZsLflfiDFwhXMCbUUBLAOQfb != Keys.RShiftKey)
			{
				KeyState keyState = A_1.cYkQJEdJYnmWQFxNYdvPmZrzilOH;
				bool flag = keyState == KeyState.KeyFirst || keyState == KeyState.SystemKeyDown || keyState == KeyState.KeyLast;
				bool flag2 = ((int)aPTFhcKXsMugbpYfeQRRuaRnxIuN.dmPQQQNhgtxeOkmkJGzQNGEpWrNo(160) & 32768) != 0;
				bool flag3 = ((int)aPTFhcKXsMugbpYfeQRRuaRnxIuN.dmPQQQNhgtxeOkmkJGzQNGEpWrNo(161) & 32768) != 0;
				if (flag)
				{
					bool flag4 = ((int)aPTFhcKXsMugbpYfeQRRuaRnxIuN.ADbgDCEpQvdPVHqnflsMjaxrjaIDb(160) & 32768) != 0;
					bool flag5 = ((int)aPTFhcKXsMugbpYfeQRRuaRnxIuN.ADbgDCEpQvdPVHqnflsMjaxrjaIDb(161) & 32768) != 0;
					if (flag4)
					{
						A_1.YVMNDZsLflfiDFwhXMCbUUBLAOQfb = Keys.LShiftKey;
						this.tXsZHajUCQutjPkcjovksHiejjwU(A_1);
					}
					if (flag5)
					{
						A_1.YVMNDZsLflfiDFwhXMCbUUBLAOQfb = Keys.RShiftKey;
						this.tXsZHajUCQutjPkcjovksHiejjwU(A_1);
					}
					return;
				}
				if (flag2 && flag3)
				{
					return;
				}
				if (flag2)
				{
					A_1.YVMNDZsLflfiDFwhXMCbUUBLAOQfb = Keys.LShiftKey;
				}
				else
				{
					if (!flag3)
					{
						A_1.YVMNDZsLflfiDFwhXMCbUUBLAOQfb = Keys.LShiftKey;
						this.tXsZHajUCQutjPkcjovksHiejjwU(A_1);
						A_1.YVMNDZsLflfiDFwhXMCbUUBLAOQfb = Keys.RShiftKey;
						this.tXsZHajUCQutjPkcjovksHiejjwU(A_1);
						return;
					}
					A_1.YVMNDZsLflfiDFwhXMCbUUBLAOQfb = Keys.RShiftKey;
				}
			}
			break;
		case Keys.ControlKey:
		{
			Keys keys = (Keys)aPTFhcKXsMugbpYfeQRRuaRnxIuN.IUCFxeowulFZFuRFzhhikIHNDyVFb((uint)A_1.etPkAQvhMNzokTeQnxGZfviKeNbA, MlneTZGjmuEZLRifKMuVPzCOUbYU.prdcfpfyKNcHAiwvAJPUFrTLQRVoc);
			if (keys != Keys.LControlKey && keys != Keys.RControlKey)
			{
				return;
			}
			A_1.YVMNDZsLflfiDFwhXMCbUUBLAOQfb = (((A_1.vcyfdmbfiNoWsyMKmAxrDeBdvwNRb & ScanCodeFlags.E0) != ScanCodeFlags.Make) ? Keys.RControlKey : Keys.LControlKey);
			break;
		}
		case Keys.Menu:
			A_1.YVMNDZsLflfiDFwhXMCbUUBLAOQfb = (((A_1.vcyfdmbfiNoWsyMKmAxrDeBdvwNRb & ScanCodeFlags.E0) != ScanCodeFlags.Make) ? Keys.RMenu : Keys.LMenu);
			break;
		}
		object xyszFQmrKbCisSnvXBWvqTBDYvbQ = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
		lock (xyszFQmrKbCisSnvXBWvqTBDYvbQ)
		{
			KeyState keyState = A_1.cYkQJEdJYnmWQFxNYdvPmZrzilOH;
			if (keyState == KeyState.KeyFirst || keyState == KeyState.SystemKeyDown)
			{
				this.LimUhtUraahSQaZKERLIsBqmDQJF[(int)A_1.YVMNDZsLflfiDFwhXMCbUUBLAOQfb] = true;
			}
			else
			{
				this.LimUhtUraahSQaZKERLIsBqmDQJF[(int)A_1.YVMNDZsLflfiDFwhXMCbUUBLAOQfb] = false;
			}
			int count = this.jhISVPTgdhCnEiZRCgBRAAkxqCujA.Count;
			for (int i = 0; i < count; i++)
			{
				this.jhISVPTgdhCnEiZRCgBRAAkxqCujA[i].CIcyxRsfRhEsSUbepogGEXhKlahQ(A_1);
			}
		}
	}

	// Token: 0x0600067F RID: 1663 RVA: 0x00005AEE File Offset: 0x00003CEE
	public void ivrkdtcXThMHIgCHbatqmqkEjqrE(bool A_1)
	{
		this.AULzgqSRZIDifkapHDesuxZZiAeR();
	}

	// Token: 0x06000680 RID: 1664 RVA: 0x00005AF6 File Offset: 0x00003CF6
	public void JGAWxWLxAxCkqUPIuZqhlMBeBzIX(bool A_1)
	{
		if (this.BhIChbpLUYmZXbYJRkELqZSaMhIA() < 0)
		{
			this.AULzgqSRZIDifkapHDesuxZZiAeR();
		}
	}

	// Token: 0x06000681 RID: 1665 RVA: 0x00024634 File Offset: 0x00022834
	private int BhIChbpLUYmZXbYJRkELqZSaMhIA()
	{
		int num = this.spBaVsAQGkHpvgkKEhbeJdCmumkcA;
		int num2;
		if (eJLbozSUjecfeEeeEwSjQuOTaORT.bsViXCQDtPrlniDmkgZadgyuwBffA(EgRWeCVasRpTcTvRwTtBvdQeSdyN.Keyboard, out num2))
		{
			this.spBaVsAQGkHpvgkKEhbeJdCmumkcA = num2;
		}
		else
		{
			this.spBaVsAQGkHpvgkKEhbeJdCmumkcA = 1;
		}
		return this.spBaVsAQGkHpvgkKEhbeJdCmumkcA - num;
	}

	// Token: 0x06000682 RID: 1666 RVA: 0x00005B07 File Offset: 0x00003D07
	private void ZHxStfhfThLzwRstGUREUQeubwbDA(bool A_1)
	{
		this.UGoaLrFAgwGtphQvWfRWCSwxpizLA = ReInput.IsInputAllowed(ControllerType.Keyboard);
		if (!A_1 && !this.UGoaLrFAgwGtphQvWfRWCSwxpizLA)
		{
			this.AULzgqSRZIDifkapHDesuxZZiAeR();
		}
	}

	// Token: 0x06000683 RID: 1667 RVA: 0x00002987 File Offset: 0x00000B87
	private void KrVBaDPAKZkOfIWOUpxFdnWrJwcE(bool A_1)
	{
	}

	// Token: 0x06000684 RID: 1668 RVA: 0x0002466C File Offset: 0x0002286C
	private void aTTpQDXSxLgNQzBVcdADFKmGnyqL(bool A_1)
	{
		if ((ReInput.configVars.updateLoop & UpdateLoopSetting.FixedUpdate) == UpdateLoopSetting.None)
		{
			return;
		}
		this.UGoaLrFAgwGtphQvWfRWCSwxpizLA = ReInput.IsInputAllowed(ControllerType.Keyboard);
		object xyszFQmrKbCisSnvXBWvqTBDYvbQ = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
		lock (xyszFQmrKbCisSnvXBWvqTBDYvbQ)
		{
			this.jhISVPTgdhCnEiZRCgBRAAkxqCujA[this.jhISVPTgdhCnEiZRCgBRAAkxqCujA.fixedUpdateSetIndex].CZkEYoeuIPrkQTYiQOfdZwpOJHsr();
		}
	}

	// Token: 0x06000685 RID: 1669 RVA: 0x000246D8 File Offset: 0x000228D8
	private void vsjvQKReFBvDlbJfZUdCwarobjPHA(UpdateLoopType A_1)
	{
		object xyszFQmrKbCisSnvXBWvqTBDYvbQ = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
		lock (xyszFQmrKbCisSnvXBWvqTBDYvbQ)
		{
			this.jhISVPTgdhCnEiZRCgBRAAkxqCujA.Get(A_1).hEryEwIVTamTfyRLtNPHKsRXUgIH();
		}
	}

	// Token: 0x06000686 RID: 1670 RVA: 0x0002471C File Offset: 0x0002291C
	private void AULzgqSRZIDifkapHDesuxZZiAeR()
	{
		object xyszFQmrKbCisSnvXBWvqTBDYvbQ = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
		lock (xyszFQmrKbCisSnvXBWvqTBDYvbQ)
		{
			int count = this.jhISVPTgdhCnEiZRCgBRAAkxqCujA.Count;
			for (int i = 0; i < count; i++)
			{
				this.jhISVPTgdhCnEiZRCgBRAAkxqCujA[i].ZtLTlZNAYObJlCwmqjskduFGqOadb();
			}
		}
	}

	// Token: 0x17000133 RID: 307
	// (get) Token: 0x06000687 RID: 1671 RVA: 0x00005B26 File Offset: 0x00003D26
	// (set) Token: 0x06000688 RID: 1672 RVA: 0x00005B2E File Offset: 0x00003D2E
	public bool enabled
	{
		get
		{
			return this.WjhbyFgoCyHHOBzPeJukqdrTiNfzA;
		}
		set
		{
			if (this.WjhbyFgoCyHHOBzPeJukqdrTiNfzA == value)
			{
				return;
			}
			this.WjhbyFgoCyHHOBzPeJukqdrTiNfzA = value;
		}
	}

	// Token: 0x17000134 RID: 308
	// (get) Token: 0x06000689 RID: 1673 RVA: 0x00002E59 File Offset: 0x00001059
	public InputSource inputSource
	{
		get
		{
			return InputSource.RawInput;
		}
	}

	// Token: 0x17000135 RID: 309
	// (get) Token: 0x0600068A RID: 1674 RVA: 0x00005B41 File Offset: 0x00003D41
	public HardwareControllerMap_Game hardwareMap
	{
		get
		{
			if (this.nBJmYCPfeZCyulmXtTHjAacPoYxQ == null)
			{
				this.nBJmYCPfeZCyulmXtTHjAacPoYxQ = VQvGcBjDSdVWoktUIprMVbQYkYRI.pRatqAZIkedvOKCHgJbocgLUgZHT();
			}
			return this.nBJmYCPfeZCyulmXtTHjAacPoYxQ;
		}
	}

	// Token: 0x17000136 RID: 310
	// (get) Token: 0x0600068B RID: 1675 RVA: 0x00005B5C File Offset: 0x00003D5C
	public int buttonCount
	{
		get
		{
			return 132;
		}
	}

	// Token: 0x17000137 RID: 311
	// (get) Token: 0x0600068C RID: 1676 RVA: 0x00002989 File Offset: 0x00000B89
	public Controller.Extension controllerExtension
	{
		get
		{
			return null;
		}
	}

	// Token: 0x0600068D RID: 1677 RVA: 0x00005B63 File Offset: 0x00003D63
	public void UpdateInputData(ControllerDataUpdater dataUpdater)
	{
		this.jhISVPTgdhCnEiZRCgBRAAkxqCujA.Current.NXXGKMepRGlKBpNvLJnvzBuubsmbb(dataUpdater);
	}

	// Token: 0x0600068E RID: 1678 RVA: 0x00005AEE File Offset: 0x00003CEE
	public void Clear()
	{
		this.AULzgqSRZIDifkapHDesuxZZiAeR();
	}

	// Token: 0x0600068F RID: 1679 RVA: 0x00024778 File Offset: 0x00022978
	private static HardwareControllerMap_Game pRatqAZIkedvOKCHgJbocgLUgZHT()
	{
		ControllerElementIdentifier[] array = new ControllerElementIdentifier[132];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new ControllerElementIdentifier(i, Consts.keyboardKeyNames[i], Consts.keyboardKeyNames[i], string.Empty, ControllerElementType.Button, true);
		}
		int[] array2 = new int[132];
		for (int j = 0; j < 132; j++)
		{
			array2[j] = array[j].id;
		}
		HardwareButtonInfo[] array3 = new HardwareButtonInfo[132];
		for (int k = 0; k < 132; k++)
		{
			array3[k] = new HardwareButtonInfo();
		}
		return new HardwareControllerMap_Game("Keyboard", default(HardwareControllerMapIdentifier), array, array2, new int[0], new AxisCalibrationData[0], new AxisRange[0], new HardwareAxisInfo[0], array3, null);
	}

	// Token: 0x06000690 RID: 1680 RVA: 0x00005B76 File Offset: 0x00003D76
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000691 RID: 1681 RVA: 0x00024848 File Offset: 0x00022A48
	protected override void WTQvnkMliBFNGuZSFAHeoKlfRulj()
	{
		try
		{
			this.GrwGosUQDXkAAFogxIRNahwqTVnCA(false);
		}
		finally
		{
			base.Finalize();
		}
	}

	// Token: 0x06000692 RID: 1682 RVA: 0x00024878 File Offset: 0x00022A78
	protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		ReInput.ApplicationFocusChangedEvent -= new Action<bool>(this.ZHxStfhfThLzwRstGUREUQeubwbDA);
		ReInput.EditorPauseChangedEvent -= new Action<bool>(this.KrVBaDPAKZkOfIWOUpxFdnWrJwcE);
		ReInput.UpdateEndedEvent -= new Action<UpdateLoopType>(this.vsjvQKReFBvDlbJfZUdCwarobjPHA);
		ReInput.TimeScalePauseChangedEvent -= new Action<bool>(this.aTTpQDXSxLgNQzBVcdADFKmGnyqL);
		this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
	}

	// Token: 0x06000693 RID: 1683 RVA: 0x000248DC File Offset: 0x00022ADC
	public static int JXdzAwHMnlkIiqqskFBbPQXqTqNy(CKZCiIFuQIXofbNLmpgaxQOfMZtCb A_0, KeyCode[] A_1)
	{
		Keys yvmndzsLflfiDFwhXMCbUUBLAOQfb = A_0.YVMNDZsLflfiDFwhXMCbUUBLAOQfb;
		int num = 0;
		MlneTZGjmuEZLRifKMuVPzCOUbYU.IaehIRgyfsEyuhmMstgnqSxLvHSb iaehIRgyfsEyuhmMstgnqSxLvHSb = VQvGcBjDSdVWoktUIprMVbQYkYRI.DYKIkagHhrKuRabAFDXCCVwaepHY();
		IntPtr gwSApDAdpolGMfGjntXpeurUvJurA = VQvGcBjDSdVWoktUIprMVbQYkYRI.GwSApDAdpolGMfGjntXpeurUvJurA;
		aPTFhcKXsMugbpYfeQRRuaRnxIuN.IUCFxeowulFZFuRFzhhikIHNDyVFb((uint)A_0.YVMNDZsLflfiDFwhXMCbUUBLAOQfb, MlneTZGjmuEZLRifKMuVPzCOUbYU.sGpsEigJFpKnTnusBrgMufNTFwFj);
		if (VQvGcBjDSdVWoktUIprMVbQYkYRI.yPkLNreoLEfgFdcHXlLtjrQUQsfHA(yvmndzsLflfiDFwhXMCbUUBLAOQfb))
		{
			KeyCode keyCode;
			if (VQvGcBjDSdVWoktUIprMVbQYkYRI.yYKYGMUNfhfpwFwulbKChTtXhRi(yvmndzsLflfiDFwhXMCbUUBLAOQfb, iaehIRgyfsEyuhmMstgnqSxLvHSb, out keyCode))
			{
				A_1[num++] = keyCode;
			}
		}
		else
		{
			switch (yvmndzsLflfiDFwhXMCbUUBLAOQfb)
			{
			case Keys.None:
				A_1[num++] = KeyCode.None;
				break;
			case Keys.Back:
				A_1[num++] = KeyCode.Backspace;
				break;
			case Keys.Tab:
				A_1[num++] = KeyCode.Tab;
				break;
			case Keys.Clear:
				A_1[num++] = KeyCode.Clear;
				break;
			case Keys.Return:
				if ((A_0.vcyfdmbfiNoWsyMKmAxrDeBdvwNRb & ScanCodeFlags.E0) != ScanCodeFlags.Make)
				{
					A_1[num++] = KeyCode.KeypadEnter;
				}
				else
				{
					A_1[num++] = KeyCode.Return;
				}
				break;
			case Keys.Pause:
				A_1[num++] = KeyCode.Pause;
				break;
			case Keys.Capital:
				A_1[num++] = KeyCode.CapsLock;
				break;
			case Keys.Escape:
				A_1[num++] = KeyCode.Escape;
				break;
			case Keys.Space:
				A_1[num++] = KeyCode.Space;
				break;
			case Keys.Prior:
				A_1[num++] = KeyCode.PageUp;
				break;
			case Keys.Next:
				A_1[num++] = KeyCode.PageDown;
				break;
			case Keys.End:
				A_1[num++] = KeyCode.End;
				break;
			case Keys.Home:
				A_1[num++] = KeyCode.Home;
				break;
			case Keys.Left:
				A_1[num++] = KeyCode.LeftArrow;
				break;
			case Keys.Up:
				A_1[num++] = KeyCode.UpArrow;
				break;
			case Keys.Right:
				A_1[num++] = KeyCode.RightArrow;
				break;
			case Keys.Down:
				A_1[num++] = KeyCode.DownArrow;
				break;
			case Keys.Print:
				A_1[num++] = KeyCode.Print;
				break;
			case Keys.Insert:
				A_1[num++] = KeyCode.Insert;
				break;
			case Keys.Delete:
				A_1[num++] = KeyCode.Delete;
				break;
			case Keys.Help:
				A_1[num++] = KeyCode.Help;
				break;
			case Keys.D0:
				A_1[num++] = KeyCode.Alpha0;
				break;
			case Keys.D1:
				A_1[num++] = KeyCode.Alpha1;
				break;
			case Keys.D2:
				A_1[num++] = KeyCode.Alpha2;
				break;
			case Keys.D3:
				A_1[num++] = KeyCode.Alpha3;
				break;
			case Keys.D4:
				A_1[num++] = KeyCode.Alpha4;
				break;
			case Keys.D5:
				A_1[num++] = KeyCode.Alpha5;
				break;
			case Keys.D6:
				A_1[num++] = KeyCode.Alpha6;
				break;
			case Keys.D7:
				A_1[num++] = KeyCode.Alpha7;
				break;
			case Keys.D8:
				A_1[num++] = KeyCode.Alpha8;
				break;
			case Keys.D9:
				A_1[num++] = KeyCode.Alpha9;
				break;
			case Keys.A:
				A_1[num++] = KeyCode.A;
				break;
			case Keys.B:
				A_1[num++] = KeyCode.B;
				break;
			case Keys.C:
				A_1[num++] = KeyCode.C;
				break;
			case Keys.D:
				A_1[num++] = KeyCode.D;
				break;
			case Keys.E:
				A_1[num++] = KeyCode.E;
				break;
			case Keys.F:
				A_1[num++] = KeyCode.F;
				break;
			case Keys.G:
				A_1[num++] = KeyCode.G;
				break;
			case Keys.H:
				A_1[num++] = KeyCode.H;
				break;
			case Keys.I:
				A_1[num++] = KeyCode.I;
				break;
			case Keys.J:
				A_1[num++] = KeyCode.J;
				break;
			case Keys.K:
				A_1[num++] = KeyCode.K;
				break;
			case Keys.L:
				A_1[num++] = KeyCode.L;
				break;
			case Keys.M:
				A_1[num++] = KeyCode.M;
				break;
			case Keys.N:
				A_1[num++] = KeyCode.N;
				break;
			case Keys.O:
				A_1[num++] = KeyCode.O;
				break;
			case Keys.P:
				A_1[num++] = KeyCode.P;
				break;
			case Keys.Q:
				A_1[num++] = KeyCode.Q;
				break;
			case Keys.R:
				A_1[num++] = KeyCode.R;
				break;
			case Keys.S:
				A_1[num++] = KeyCode.S;
				break;
			case Keys.T:
				A_1[num++] = KeyCode.T;
				break;
			case Keys.U:
				A_1[num++] = KeyCode.U;
				break;
			case Keys.V:
				A_1[num++] = KeyCode.V;
				break;
			case Keys.W:
				A_1[num++] = KeyCode.W;
				break;
			case Keys.X:
				A_1[num++] = KeyCode.X;
				break;
			case Keys.Y:
				A_1[num++] = KeyCode.Y;
				break;
			case Keys.Z:
				A_1[num++] = KeyCode.Z;
				break;
			case Keys.LWin:
				A_1[num++] = KeyCode.LeftMeta;
				break;
			case Keys.RWin:
				A_1[num++] = KeyCode.RightMeta;
				break;
			case Keys.Apps:
				A_1[num++] = KeyCode.Menu;
				break;
			case Keys.NumPad0:
				A_1[num++] = KeyCode.Keypad0;
				break;
			case Keys.NumPad1:
				A_1[num++] = KeyCode.Keypad1;
				break;
			case Keys.NumPad2:
				A_1[num++] = KeyCode.Keypad2;
				break;
			case Keys.NumPad3:
				A_1[num++] = KeyCode.Keypad3;
				break;
			case Keys.NumPad4:
				A_1[num++] = KeyCode.Keypad4;
				break;
			case Keys.NumPad5:
				A_1[num++] = KeyCode.Keypad5;
				break;
			case Keys.NumPad6:
				A_1[num++] = KeyCode.Keypad6;
				break;
			case Keys.NumPad7:
				A_1[num++] = KeyCode.Keypad7;
				break;
			case Keys.NumPad8:
				A_1[num++] = KeyCode.Keypad8;
				break;
			case Keys.NumPad9:
				A_1[num++] = KeyCode.Keypad9;
				break;
			case Keys.Multiply:
				A_1[num++] = KeyCode.KeypadMultiply;
				break;
			case Keys.Add:
				A_1[num++] = KeyCode.KeypadPlus;
				break;
			case Keys.Subtract:
				A_1[num++] = KeyCode.KeypadMinus;
				break;
			case Keys.Decimal:
				A_1[num++] = KeyCode.KeypadPeriod;
				break;
			case Keys.Divide:
				A_1[num++] = KeyCode.KeypadDivide;
				break;
			case Keys.F1:
				A_1[num++] = KeyCode.F1;
				break;
			case Keys.F2:
				A_1[num++] = KeyCode.F2;
				break;
			case Keys.F3:
				A_1[num++] = KeyCode.F3;
				break;
			case Keys.F4:
				A_1[num++] = KeyCode.F4;
				break;
			case Keys.F5:
				A_1[num++] = KeyCode.F5;
				break;
			case Keys.F6:
				A_1[num++] = KeyCode.F6;
				break;
			case Keys.F7:
				A_1[num++] = KeyCode.F7;
				break;
			case Keys.F8:
				A_1[num++] = KeyCode.F8;
				break;
			case Keys.F9:
				A_1[num++] = KeyCode.F9;
				break;
			case Keys.F10:
				A_1[num++] = KeyCode.F10;
				break;
			case Keys.F11:
				A_1[num++] = KeyCode.F11;
				break;
			case Keys.F12:
				A_1[num++] = KeyCode.F12;
				break;
			case Keys.F13:
				A_1[num++] = KeyCode.F13;
				break;
			case Keys.F14:
				A_1[num++] = KeyCode.F14;
				break;
			case Keys.F15:
				A_1[num++] = KeyCode.F15;
				break;
			case Keys.NumLock:
				A_1[num++] = KeyCode.Numlock;
				break;
			case Keys.Scroll:
				A_1[num++] = KeyCode.ScrollLock;
				break;
			case Keys.LShiftKey:
				A_1[num++] = KeyCode.LeftShift;
				break;
			case Keys.RShiftKey:
				A_1[num++] = KeyCode.RightShift;
				break;
			case Keys.LControlKey:
				A_1[num++] = KeyCode.LeftControl;
				break;
			case Keys.RControlKey:
				A_1[num++] = KeyCode.RightControl;
				break;
			case Keys.LMenu:
				A_1[num++] = KeyCode.LeftAlt;
				break;
			case Keys.RMenu:
				A_1[num++] = KeyCode.AltGr;
				A_1[num++] = KeyCode.RightAlt;
				break;
			}
		}
		return num;
	}

	// Token: 0x06000694 RID: 1684 RVA: 0x000251DC File Offset: 0x000233DC
	private unsafe static MlneTZGjmuEZLRifKMuVPzCOUbYU.IaehIRgyfsEyuhmMstgnqSxLvHSb DYKIkagHhrKuRabAFDXCCVwaepHY()
	{
		IntPtr intPtr = aPTFhcKXsMugbpYfeQRRuaRnxIuN.CdzqabPBLxpRipuLPVnfiQTdakThA(0);
		if (intPtr == VQvGcBjDSdVWoktUIprMVbQYkYRI.GwSApDAdpolGMfGjntXpeurUvJurA)
		{
			return VQvGcBjDSdVWoktUIprMVbQYkYRI.YjTcwatuvodtqKGRPmelaAWRSUjTA;
		}
		MlneTZGjmuEZLRifKMuVPzCOUbYU.IaehIRgyfsEyuhmMstgnqSxLvHSb iaehIRgyfsEyuhmMstgnqSxLvHSb = MlneTZGjmuEZLRifKMuVPzCOUbYU.IaehIRgyfsEyuhmMstgnqSxLvHSb.United_States_English;
		IntPtr intPtr2 = stackalloc byte[(UIntPtr)128];
		aPTFhcKXsMugbpYfeQRRuaRnxIuN.tCBRVqIbxTcnukXBgiXeDHhnDauZ((IntPtr)intPtr2);
		int num;
		if (int.TryParse(Marshal.PtrToStringUni((IntPtr)intPtr2), 515, CultureInfo.InvariantCulture, ref num))
		{
			int num2 = ArrayTools.IndexOf(VQvGcBjDSdVWoktUIprMVbQYkYRI.PazEasHuMzULqpiRcaKdmyNhARBD, num);
			if (num2 >= 0)
			{
				iaehIRgyfsEyuhmMstgnqSxLvHSb = (MlneTZGjmuEZLRifKMuVPzCOUbYU.IaehIRgyfsEyuhmMstgnqSxLvHSb)VQvGcBjDSdVWoktUIprMVbQYkYRI.PazEasHuMzULqpiRcaKdmyNhARBD[num2];
			}
		}
		VQvGcBjDSdVWoktUIprMVbQYkYRI.GwSApDAdpolGMfGjntXpeurUvJurA = intPtr;
		VQvGcBjDSdVWoktUIprMVbQYkYRI.YjTcwatuvodtqKGRPmelaAWRSUjTA = iaehIRgyfsEyuhmMstgnqSxLvHSb;
		return iaehIRgyfsEyuhmMstgnqSxLvHSb;
	}

	// Token: 0x06000695 RID: 1685 RVA: 0x00025260 File Offset: 0x00023460
	private static bool yYKYGMUNfhfpwFwulbKChTtXhRi(Keys A_0, MlneTZGjmuEZLRifKMuVPzCOUbYU.IaehIRgyfsEyuhmMstgnqSxLvHSb A_1, out KeyCode A_2)
	{
		A_2 = KeyCode.None;
		Dictionary<int, KeyCode> dictionary;
		if (!VQvGcBjDSdVWoktUIprMVbQYkYRI.rrpBXFYQPWtRGknbxGAGdfbqcRDW.TryGetValue((int)A_1, ref dictionary))
		{
			dictionary = VQvGcBjDSdVWoktUIprMVbQYkYRI.rrpBXFYQPWtRGknbxGAGdfbqcRDW[1033];
		}
		bool flag = dictionary.TryGetValue((int)A_0, ref A_2);
		if (!flag && A_1 != MlneTZGjmuEZLRifKMuVPzCOUbYU.IaehIRgyfsEyuhmMstgnqSxLvHSb.United_States_English)
		{
			dictionary = VQvGcBjDSdVWoktUIprMVbQYkYRI.rrpBXFYQPWtRGknbxGAGdfbqcRDW[1033];
			flag = dictionary.TryGetValue((int)A_0, ref A_2);
		}
		return flag;
	}

	// Token: 0x06000696 RID: 1686 RVA: 0x00005B85 File Offset: 0x00003D85
	private static bool yPkLNreoLEfgFdcHXlLtjrQUQsfHA(Keys A_0)
	{
		return ArrayTools.Contains<int>(VQvGcBjDSdVWoktUIprMVbQYkYRI.TwtDapDQIVOzjJAlPqDKHVSCgLdAc, (int)A_0);
	}

	// Token: 0x04000789 RID: 1929
	private const int wiTqtcWSbwwiFPjCebMguZGlkHWe = 132;

	// Token: 0x0400078A RID: 1930
	private const int yCBXyUHAXyrvNvKQCNRSLksdEwiq = 256;

	// Token: 0x0400078B RID: 1931
	private readonly object XyszFQmrKbCisSnvXBWvqTBDYvbQ = new object();

	// Token: 0x0400078C RID: 1932
	private UpdateLoopDataSet<VQvGcBjDSdVWoktUIprMVbQYkYRI.GZvKSCljBzgpZgHkkhdUpzzCsoGI> jhISVPTgdhCnEiZRCgBRAAkxqCujA;

	// Token: 0x0400078D RID: 1933
	private HardwareControllerMap_Game nBJmYCPfeZCyulmXtTHjAacPoYxQ;

	// Token: 0x0400078E RID: 1934
	private bool UGoaLrFAgwGtphQvWfRWCSwxpizLA;

	// Token: 0x0400078F RID: 1935
	private int spBaVsAQGkHpvgkKEhbeJdCmumkcA;

	// Token: 0x04000790 RID: 1936
	private bool[] LimUhtUraahSQaZKERLIsBqmDQJF = new bool[256];

	// Token: 0x04000791 RID: 1937
	private readonly CKZCiIFuQIXofbNLmpgaxQOfMZtCb LfFKxGMYkSEJJcFrDjVyDVEZAIre = new CKZCiIFuQIXofbNLmpgaxQOfMZtCb();

	// Token: 0x04000792 RID: 1938
	private bool WjhbyFgoCyHHOBzPeJukqdrTiNfzA;

	// Token: 0x04000793 RID: 1939
	private static readonly int[] EcUOHyqKNsaRRRwBGMTgLzFMFooJ;

	// Token: 0x04000794 RID: 1940
	private static readonly int QNrRjnZdCdmzzGlCzMAAyFNDgeMIA;

	// Token: 0x04000795 RID: 1941
	private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;

	// Token: 0x04000796 RID: 1942
	private static IntPtr GwSApDAdpolGMfGjntXpeurUvJurA;

	// Token: 0x04000797 RID: 1943
	private static MlneTZGjmuEZLRifKMuVPzCOUbYU.IaehIRgyfsEyuhmMstgnqSxLvHSb YjTcwatuvodtqKGRPmelaAWRSUjTA = MlneTZGjmuEZLRifKMuVPzCOUbYU.IaehIRgyfsEyuhmMstgnqSxLvHSb.United_States_English;

	// Token: 0x04000798 RID: 1944
	private static readonly int[] PazEasHuMzULqpiRcaKdmyNhARBD = (int[])Enum.GetValues(typeof(MlneTZGjmuEZLRifKMuVPzCOUbYU.IaehIRgyfsEyuhmMstgnqSxLvHSb));

	// Token: 0x04000799 RID: 1945
	private static Dictionary<int, Dictionary<int, KeyCode>> rrpBXFYQPWtRGknbxGAGdfbqcRDW;

	// Token: 0x0400079A RID: 1946
	private static readonly int[] TwtDapDQIVOzjJAlPqDKHVSCgLdAc;

	// Token: 0x020000C3 RID: 195
	private class GZvKSCljBzgpZgHkkhdUpzzCsoGI
	{
		// Token: 0x06000697 RID: 1687 RVA: 0x00005B92 File Offset: 0x00003D92
		public GZvKSCljBzgpZgHkkhdUpzzCsoGI(UpdateLoopType A_1)
		{
			this.nrmYRgijMmnQxtAPugSqyjKUdiWL = A_1;
			this.kPkGPWjjZoaTjnhHMyRaUqQQSUHy = new bool[132];
			this.XuuSKysdQPCGKkDDmiOgIfGNrRNdA = new bool[132];
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x000252C0 File Offset: 0x000234C0
		public void CIcyxRsfRhEsSUbepogGEXhKlahQ(CKZCiIFuQIXofbNLmpgaxQOfMZtCb A_1)
		{
			int num = VQvGcBjDSdVWoktUIprMVbQYkYRI.JXdzAwHMnlkIiqqskFBbPQXqTqNy(A_1, VQvGcBjDSdVWoktUIprMVbQYkYRI.GZvKSCljBzgpZgHkkhdUpzzCsoGI.nrAUtwddeViLsPzGxLOOatVTnKMJ);
			for (int i = 0; i < num; i++)
			{
				int num2 = (int)VQvGcBjDSdVWoktUIprMVbQYkYRI.GZvKSCljBzgpZgHkkhdUpzzCsoGI.nrAUtwddeViLsPzGxLOOatVTnKMJ[i];
				if (num2 >= 0 && num2 < VQvGcBjDSdVWoktUIprMVbQYkYRI.EcUOHyqKNsaRRRwBGMTgLzFMFooJ.Length)
				{
					KeyState cYkQJEdJYnmWQFxNYdvPmZrzilOH = A_1.cYkQJEdJYnmWQFxNYdvPmZrzilOH;
					bool flag = cYkQJEdJYnmWQFxNYdvPmZrzilOH == KeyState.KeyFirst || cYkQJEdJYnmWQFxNYdvPmZrzilOH == KeyState.SystemKeyDown;
					int num3 = VQvGcBjDSdVWoktUIprMVbQYkYRI.EcUOHyqKNsaRRRwBGMTgLzFMFooJ[num2];
					int num4 = (this.kPkGPWjjZoaTjnhHMyRaUqQQSUHy[num3] ? 1 : 0);
					this.kPkGPWjjZoaTjnhHMyRaUqQQSUHy[num3] = flag;
					if (num4 == 0 && flag)
					{
						this.XuuSKysdQPCGKkDDmiOgIfGNrRNdA[num3] = true;
					}
				}
			}
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x0002534C File Offset: 0x0002354C
		public void NXXGKMepRGlKBpNvLJnvzBuubsmbb(ControllerDataUpdater A_1)
		{
			bool[] buttonValues = A_1.buttonValues;
			for (int i = 0; i < 132; i++)
			{
				buttonValues[i] = this.kPkGPWjjZoaTjnhHMyRaUqQQSUHy[i] || this.XuuSKysdQPCGKkDDmiOgIfGNrRNdA[i];
			}
			this.cxCGrtkpcZgdvUuYoMrvaNjBvqQK();
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x00005BC1 File Offset: 0x00003DC1
		public void hEryEwIVTamTfyRLtNPHKsRXUgIH()
		{
			this.cxCGrtkpcZgdvUuYoMrvaNjBvqQK();
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00005BC9 File Offset: 0x00003DC9
		private void cxCGrtkpcZgdvUuYoMrvaNjBvqQK()
		{
			if (this.cnCiMTLHjQqEugAGtcLeOecnwmTE == ReInput.absFrame)
			{
				return;
			}
			this.CZkEYoeuIPrkQTYiQOfdZwpOJHsr();
			this.cnCiMTLHjQqEugAGtcLeOecnwmTE = ReInput.absFrame;
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00005BEA File Offset: 0x00003DEA
		public void CZkEYoeuIPrkQTYiQOfdZwpOJHsr()
		{
			Array.Clear(this.XuuSKysdQPCGKkDDmiOgIfGNrRNdA, 0, 132);
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x00005BFD File Offset: 0x00003DFD
		public void ZtLTlZNAYObJlCwmqjskduFGqOadb()
		{
			Array.Clear(this.kPkGPWjjZoaTjnhHMyRaUqQQSUHy, 0, 132);
			Array.Clear(this.XuuSKysdQPCGKkDDmiOgIfGNrRNdA, 0, 132);
		}

		// Token: 0x0400079B RID: 1947
		private const int YmLPvYjyprwKozyvSlyVXmqjvsdh = 2;

		// Token: 0x0400079C RID: 1948
		private static readonly KeyCode[] nrAUtwddeViLsPzGxLOOatVTnKMJ = new KeyCode[2];

		// Token: 0x0400079D RID: 1949
		private readonly UpdateLoopType nrmYRgijMmnQxtAPugSqyjKUdiWL;

		// Token: 0x0400079E RID: 1950
		private bool[] kPkGPWjjZoaTjnhHMyRaUqQQSUHy;

		// Token: 0x0400079F RID: 1951
		private bool[] XuuSKysdQPCGKkDDmiOgIfGNrRNdA;

		// Token: 0x040007A0 RID: 1952
		private uint cnCiMTLHjQqEugAGtcLeOecnwmTE;

		// Token: 0x020000C4 RID: 196
		private enum CIQVETcYrVvmppkIYeRLZiYzgRbp
		{
			// Token: 0x040007A2 RID: 1954
			None,
			// Token: 0x040007A3 RID: 1955
			Down,
			// Token: 0x040007A4 RID: 1956
			Up
		}
	}
}
