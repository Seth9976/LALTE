using System;
using System.Diagnostics;
using Rewired;
using Rewired.Utils.Attributes;
using Rewired.Utils.Classes.Data;
using Rewired.Utils.Classes.Utility;

// Token: 0x0200022C RID: 556
internal class MDaQrvCAXTngevcSyBfWhdtbqBAOA : IDisposable
{
	// Token: 0x17000270 RID: 624
	// (get) Token: 0x06000E0E RID: 3598 RVA: 0x0000A6F7 File Offset: 0x000088F7
	private bool kUbbKDBZgGGeBbqdLoARkBvNrJDi
	{
		get
		{
			return hgzekWQVyKgEgvpgmFoybUWIvOxqA.kUbbKDBZgGGeBbqdLoARkBvNrJDi(this.hGqWdViqwTwgZUqImcyNFXktCTecA);
		}
	}

	// Token: 0x06000E0F RID: 3599 RVA: 0x00032CC0 File Offset: 0x00030EC0
	public MDaQrvCAXTngevcSyBfWhdtbqBAOA(string A_1, int A_2, int A_3)
	{
		if (string.IsNullOrEmpty(A_1))
		{
			throw new ArgumentNullException("devicePath");
		}
		if (A_2 <= 0)
		{
			throw new ArgumentOutOfRangeException("reportLength must be > 0");
		}
		this.FRCpHbArLjGMOEobbQQhkjXejRgl = ObjectInstanceTracker.Default.Register(this);
		this.hGqWdViqwTwgZUqImcyNFXktCTecA = A_1;
		if (!this.ilsGxaCIcHUVJColYiNTfnOteRnt())
		{
			throw new Exception("Could not open HID device.");
		}
		this.aIqhHqjzxBZxdGyvASXkrVPrsZke = A_2;
		this.uxPgUUVZgbepchBqdEFaHaUkdNbK = A_2 + 8;
		this.YjadBOIlTiEaBVPOJePjmMblCvBY = new NativeBuffer(this.uxPgUUVZgbepchBqdEFaHaUkdNbK);
		this.tnwrHxfBBzWyoucjhDGrMxBlhcbp = new OvADMGKjQGZyukYbBgfLLjfEkMno<YNnfiVWzsnvOzkFGkIjBPLvNVXsT.bhQLmOzSHcAgdkIHooYtwWbYjgCM>();
		this.mjqYBnLDopbJywGsTPlfQmqJzQK = MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.Idle;
		this.FPhyDvXyRsQrLkirGcoeSXGJxNbV = ((A_3 < 0) ? 65535 : A_3);
		this.GsYxBXObpqWThFHDcvlzoPGYyMUR = new object();
		this.inDPrTkgSQdLjBlObIcFvFLCkMiPA = new YNnfiVWzsnvOzkFGkIjBPLvNVXsT.jjUNwQBOZdLaeWjxDTpzOIFjNVSF(MDaQrvCAXTngevcSyBfWhdtbqBAOA.JAbGfQObqEkwTduhpfCeeoHmHqkw);
		this.fkuIWKGgkyrjekkPugKpqpLgnGCB();
	}

	// Token: 0x06000E10 RID: 3600 RVA: 0x00032D94 File Offset: 0x00030F94
	public MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc GXiGCGCpRiqnkYPaBTGmAjPBzgur(byte[] A_1)
	{
		object gsYxBXObpqWThFHDcvlzoPGYyMUR = this.GsYxBXObpqWThFHDcvlzoPGYyMUR;
		MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc pwZrFCukVelmsXRpKIfTiLRLFbNc;
		lock (gsYxBXObpqWThFHDcvlzoPGYyMUR)
		{
			if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
			{
				pwZrFCukVelmsXRpKIfTiLRLFbNc = MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.CriticalError;
			}
			else if (!this.rSLmRtFuaYlyMaWewcbVowemXhdf())
			{
				pwZrFCukVelmsXRpKIfTiLRLFbNc = ((this.OaxNgaKDapFrFFyBFjewvwSLdvhC >= 10) ? MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.CriticalError : MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.Error);
			}
			else
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException("buffer");
				}
				if (A_1.Length < this.uxPgUUVZgbepchBqdEFaHaUkdNbK)
				{
					throw new Exception("buffer must be at least " + this.uxPgUUVZgbepchBqdEFaHaUkdNbK.ToString() + " bytes");
				}
				switch (this.mjqYBnLDopbJywGsTPlfQmqJzQK)
				{
				case MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.Idle:
					this.jdcVfJXmTMSAmDDHVlQqKCGJrZOM();
					break;
				case MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.Waiting:
					this.RGxcNAdtXTZdRTOLssbFRLOhEhdU();
					break;
				case MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.ErrorPending:
					this.xWwvdQdftyTPONxSisMOxpYvCNtE();
					break;
				case MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.SuccessPending:
					this.zrvZmxwNMdNsXGXSFOfCAHrCaFiv();
					break;
				}
				switch (this.mjqYBnLDopbJywGsTPlfQmqJzQK)
				{
				case MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.Idle:
					pwZrFCukVelmsXRpKIfTiLRLFbNc = MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.Idle;
					break;
				case MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.Waiting:
				case MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.ErrorPending:
				case MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.SuccessPending:
					pwZrFCukVelmsXRpKIfTiLRLFbNc = MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.Waiting;
					break;
				case MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.FinishedError:
					this.mjqYBnLDopbJywGsTPlfQmqJzQK = MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.Idle;
					pwZrFCukVelmsXRpKIfTiLRLFbNc = MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.Error;
					break;
				case MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.FinishedSuccess:
					this.YjadBOIlTiEaBVPOJePjmMblCvBY.TryReadBytes(A_1, this.uxPgUUVZgbepchBqdEFaHaUkdNbK, 0, 0);
					this.mjqYBnLDopbJywGsTPlfQmqJzQK = MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.Idle;
					pwZrFCukVelmsXRpKIfTiLRLFbNc = MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.Success;
					break;
				default:
					throw new NotImplementedException();
				}
			}
		}
		return pwZrFCukVelmsXRpKIfTiLRLFbNc;
	}

	// Token: 0x06000E11 RID: 3601 RVA: 0x00032EDC File Offset: 0x000310DC
	private bool jdcVfJXmTMSAmDDHVlQqKCGJrZOM()
	{
		if (this.mjqYBnLDopbJywGsTPlfQmqJzQK != MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.Idle)
		{
			string text = "Cannot StartRead from this state. State = ";
			int num = (int)this.mjqYBnLDopbJywGsTPlfQmqJzQK;
			throw new Exception(text + num.ToString());
		}
		bool flag2;
		try
		{
			this.ZtLTlZNAYObJlCwmqjskduFGqOadb();
			bool flag = YNnfiVWzsnvOzkFGkIjBPLvNVXsT.zjhCtIDELZPHKfyTDopqKnGZlFnN(this.RRuAwkcWZkefIAFBohHlRrdpsBtE, this.YjadBOIlTiEaBVPOJePjmMblCvBY, (uint)this.aIqhHqjzxBZxdGyvASXkrVPrsZke, dduBHlJXUiGMCRwcBCxrhdRsxrypA.WfGEyvRiPjxUePHmWkSVlGagAHSW(this.tnwrHxfBBzWyoucjhDGrMxBlhcbp.IpiMDGasLbPHcsMbAkTPSVizsBiw), this.inDPrTkgSQdLjBlObIcFvFLCkMiPA);
			if (flag)
			{
				this.mjqYBnLDopbJywGsTPlfQmqJzQK = MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.Waiting;
				this.fvSPuCDGIWFRYEHuoPEecDqdVWWnA = true;
			}
			else
			{
				this.OyKZlRUGDqgYdRmEhCwSlXLuqEdn();
			}
			flag2 = flag;
		}
		catch (Exception)
		{
			this.OyKZlRUGDqgYdRmEhCwSlXLuqEdn();
			flag2 = false;
		}
		return flag2;
	}

	// Token: 0x06000E12 RID: 3602 RVA: 0x00032F80 File Offset: 0x00031180
	private void RGxcNAdtXTZdRTOLssbFRLOhEhdU()
	{
		if (this.mjqYBnLDopbJywGsTPlfQmqJzQK != MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.Waiting)
		{
			string text = "Cannot CheckReadStatus from this state. State = ";
			int num = (int)this.mjqYBnLDopbJywGsTPlfQmqJzQK;
			throw new Exception(text + num.ToString());
		}
		switch (this.yIUPJfARBEcMkUxbKdIpikFxIYtX())
		{
		case MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.Success:
			this.ncAZFVDhAVJCyXaVlcmeKhWizFJgA();
			break;
		case MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.Error:
			this.OyKZlRUGDqgYdRmEhCwSlXLuqEdn();
			return;
		case MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.Waiting:
			break;
		default:
			return;
		}
	}

	// Token: 0x06000E13 RID: 3603 RVA: 0x00032FE0 File Offset: 0x000311E0
	private MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc yIUPJfARBEcMkUxbKdIpikFxIYtX()
	{
		if (this.mjqYBnLDopbJywGsTPlfQmqJzQK != MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.Waiting)
		{
			return MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.Error;
		}
		MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc pwZrFCukVelmsXRpKIfTiLRLFbNc;
		try
		{
			uint num = YNnfiVWzsnvOzkFGkIjBPLvNVXsT.ZxanubQFgyBfQFbOUtYflpTNnjPx(this.FPhyDvXyRsQrLkirGcoeSXGJxNbV, true);
			if (num <= 128U)
			{
				if (num == 0U)
				{
					return MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.Waiting;
				}
				if (num != 128U)
				{
					goto IL_007B;
				}
			}
			else if (num != 192U)
			{
				if (num != 258U && num != 4294967295U)
				{
					goto IL_007B;
				}
			}
			else
			{
				int num2;
				if (!YNnfiVWzsnvOzkFGkIjBPLvNVXsT.migyDZQppHHVJkbzeDtZcXeHkOTjA(this.RRuAwkcWZkefIAFBohHlRrdpsBtE, dduBHlJXUiGMCRwcBCxrhdRsxrypA.WfGEyvRiPjxUePHmWkSVlGagAHSW(this.tnwrHxfBBzWyoucjhDGrMxBlhcbp.IpiMDGasLbPHcsMbAkTPSVizsBiw), out num2, false))
				{
					return MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.Error;
				}
				return (num2 > 0) ? MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.Success : MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.Error;
			}
			return MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.Waiting;
			IL_007B:
			pwZrFCukVelmsXRpKIfTiLRLFbNc = MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.Error;
		}
		catch
		{
			pwZrFCukVelmsXRpKIfTiLRLFbNc = MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.Error;
		}
		return pwZrFCukVelmsXRpKIfTiLRLFbNc;
	}

	// Token: 0x06000E14 RID: 3604 RVA: 0x0000A704 File Offset: 0x00008904
	private void OyKZlRUGDqgYdRmEhCwSlXLuqEdn()
	{
		this.mjqYBnLDopbJywGsTPlfQmqJzQK = MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.ErrorPending;
		this.xWwvdQdftyTPONxSisMOxpYvCNtE();
	}

	// Token: 0x06000E15 RID: 3605 RVA: 0x00033084 File Offset: 0x00031284
	private void xWwvdQdftyTPONxSisMOxpYvCNtE()
	{
		if (this.mjqYBnLDopbJywGsTPlfQmqJzQK != MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.ErrorPending)
		{
			string text = "Cannot CheckErrorFinished from this state. State = ";
			int num = (int)this.mjqYBnLDopbJywGsTPlfQmqJzQK;
			throw new Exception(text + num.ToString());
		}
		this.mjqYBnLDopbJywGsTPlfQmqJzQK = MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.FinishedError;
	}

	// Token: 0x06000E16 RID: 3606 RVA: 0x0000A713 File Offset: 0x00008913
	private void ncAZFVDhAVJCyXaVlcmeKhWizFJgA()
	{
		this.mjqYBnLDopbJywGsTPlfQmqJzQK = MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.SuccessPending;
		this.zrvZmxwNMdNsXGXSFOfCAHrCaFiv();
	}

	// Token: 0x06000E17 RID: 3607 RVA: 0x000330C0 File Offset: 0x000312C0
	private void zrvZmxwNMdNsXGXSFOfCAHrCaFiv()
	{
		if (this.mjqYBnLDopbJywGsTPlfQmqJzQK != MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.SuccessPending)
		{
			string text = "Cannot CheckSuccessFinished from this state. State = ";
			int num = (int)this.mjqYBnLDopbJywGsTPlfQmqJzQK;
			throw new Exception(text + num.ToString());
		}
		this.mjqYBnLDopbJywGsTPlfQmqJzQK = MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp.FinishedSuccess;
		this.YjadBOIlTiEaBVPOJePjmMblCvBY.Write(ReInput.realTime, this.aIqhHqjzxBZxdGyvASXkrVPrsZke);
	}

	// Token: 0x06000E18 RID: 3608 RVA: 0x0000A722 File Offset: 0x00008922
	private void ZtLTlZNAYObJlCwmqjskduFGqOadb()
	{
		this.fkuIWKGgkyrjekkPugKpqpLgnGCB();
		this.YjadBOIlTiEaBVPOJePjmMblCvBY.Clear();
		this.spttVHMQmwVhpetUWtHAnxxcgcUi = 0;
		this.fvSPuCDGIWFRYEHuoPEecDqdVWWnA = false;
	}

	// Token: 0x06000E19 RID: 3609 RVA: 0x00033114 File Offset: 0x00031314
	private void fkuIWKGgkyrjekkPugKpqpLgnGCB()
	{
		YNnfiVWzsnvOzkFGkIjBPLvNVXsT.bhQLmOzSHcAgdkIHooYtwWbYjgCM bhQLmOzSHcAgdkIHooYtwWbYjgCM;
		bhQLmOzSHcAgdkIHooYtwWbYjgCM.vcmuzvvxFZDjmKEhGnamkjpdMMxF = new IntPtr((int)this.FRCpHbArLjGMOEobbQQhkjXejRgl);
		bhQLmOzSHcAgdkIHooYtwWbYjgCM.KvETFdmClUhohOPISeLZVXmTsedY = IntPtr.Zero;
		bhQLmOzSHcAgdkIHooYtwWbYjgCM.GCxuuFerRbcBAfMORZqKrFKmJpYpA = IntPtr.Zero;
		bhQLmOzSHcAgdkIHooYtwWbYjgCM.wjeGtYhxdBzvKBRcicgzIZHHlTRhb = 0;
		bhQLmOzSHcAgdkIHooYtwWbYjgCM.ykVwzftbGuJftprArhsNNVXClPFs = 0;
		this.tnwrHxfBBzWyoucjhDGrMxBlhcbp.YrgAYpAZDOaABbrREYaBPPjtMBtBA = bhQLmOzSHcAgdkIHooYtwWbYjgCM;
	}

	// Token: 0x06000E1A RID: 3610 RVA: 0x0000A743 File Offset: 0x00008943
	private bool rSLmRtFuaYlyMaWewcbVowemXhdf()
	{
		if (this.OaxNgaKDapFrFFyBFjewvwSLdvhC >= 10)
		{
			return false;
		}
		if (!this.ilsGxaCIcHUVJColYiNTfnOteRnt())
		{
			this.OaxNgaKDapFrFFyBFjewvwSLdvhC++;
			return false;
		}
		if (this.OaxNgaKDapFrFFyBFjewvwSLdvhC > 0)
		{
			this.OaxNgaKDapFrFFyBFjewvwSLdvhC = 0;
		}
		return true;
	}

	// Token: 0x06000E1B RID: 3611 RVA: 0x00033168 File Offset: 0x00031368
	private bool ilsGxaCIcHUVJColYiNTfnOteRnt()
	{
		if (this.RRuAwkcWZkefIAFBohHlRrdpsBtE != YNnfiVWzsnvOzkFGkIjBPLvNVXsT.UkBAXLoXNoaLXfsLyVhQlRrZoTghA)
		{
			return true;
		}
		if (!this.kUbbKDBZgGGeBbqdLoARkBvNrJDi)
		{
			return false;
		}
		IntPtr intPtr = aOHWZfdKkImSiOoDYWsieVbLXKZd.FfQoJSJntSjzgYwTIrfLbKqmyyd(this.hGqWdViqwTwgZUqImcyNFXktCTecA, yXonMRXmKyaJhwvafYRXFUEaJgGD.Overlapped, 3221225472U, reEgzrvftgFMZYOJQSOZQiXJTuAm.ShareRead | reEgzrvftgFMZYOJQSOZQiXJTuAm.ShareWrite);
		if (intPtr == YNnfiVWzsnvOzkFGkIjBPLvNVXsT.UkBAXLoXNoaLXfsLyVhQlRrZoTghA)
		{
			return false;
		}
		this.RRuAwkcWZkefIAFBohHlRrdpsBtE = intPtr;
		return true;
	}

	// Token: 0x06000E1C RID: 3612 RVA: 0x0000A77A File Offset: 0x0000897A
	private void YUBjLtgjnYkcWsCAIErnvTgEbhCY()
	{
		if (this.RRuAwkcWZkefIAFBohHlRrdpsBtE == YNnfiVWzsnvOzkFGkIjBPLvNVXsT.UkBAXLoXNoaLXfsLyVhQlRrZoTghA)
		{
			return;
		}
		aOHWZfdKkImSiOoDYWsieVbLXKZd.MvUhrgegibNMqGEWuSQYTKRdFHPI(this.RRuAwkcWZkefIAFBohHlRrdpsBtE);
		this.RRuAwkcWZkefIAFBohHlRrdpsBtE = YNnfiVWzsnvOzkFGkIjBPLvNVXsT.UkBAXLoXNoaLXfsLyVhQlRrZoTghA;
	}

	// Token: 0x06000E1D RID: 3613 RVA: 0x00002987 File Offset: 0x00000B87
	[MonoPInvokeCallback(typeof(YNnfiVWzsnvOzkFGkIjBPLvNVXsT.jjUNwQBOZdLaeWjxDTpzOIFjNVSF))]
	private static void JAbGfQObqEkwTduhpfCeeoHmHqkw(int A_0, int A_1, IntPtr A_2)
	{
	}

	// Token: 0x06000E1E RID: 3614 RVA: 0x0000A7A5 File Offset: 0x000089A5
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000E1F RID: 3615 RVA: 0x000331C0 File Offset: 0x000313C0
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

	// Token: 0x06000E20 RID: 3616 RVA: 0x000331F0 File Offset: 0x000313F0
	protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		using (new Locker(this.GsYxBXObpqWThFHDcvlzoPGYyMUR))
		{
			if (A_1)
			{
				this.tnwrHxfBBzWyoucjhDGrMxBlhcbp.Dispose();
				ObjectInstanceTracker.Default.Unregister(this.FRCpHbArLjGMOEobbQQhkjXejRgl);
			}
			this.YUBjLtgjnYkcWsCAIErnvTgEbhCY();
			this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
		}
	}

	// Token: 0x06000E21 RID: 3617 RVA: 0x00002987 File Offset: 0x00000B87
	[Conditional("DEBUGTHIS")]
	private void UGvCIDCjOQLwjfSwGInIxfGjGUkHb(string A_1)
	{
	}

	// Token: 0x04002999 RID: 10649
	public const int lfMtbbpOZcuThzjjjqCIzRgkGLuC = 8;

	// Token: 0x0400299A RID: 10650
	private const int pkkfjGgLiexhPCkxqZPzhUgXvfsk = 10;

	// Token: 0x0400299B RID: 10651
	private readonly string hGqWdViqwTwgZUqImcyNFXktCTecA;

	// Token: 0x0400299C RID: 10652
	private IntPtr RRuAwkcWZkefIAFBohHlRrdpsBtE = YNnfiVWzsnvOzkFGkIjBPLvNVXsT.UkBAXLoXNoaLXfsLyVhQlRrZoTghA;

	// Token: 0x0400299D RID: 10653
	private readonly NativeBuffer YjadBOIlTiEaBVPOJePjmMblCvBY;

	// Token: 0x0400299E RID: 10654
	private readonly int aIqhHqjzxBZxdGyvASXkrVPrsZke;

	// Token: 0x0400299F RID: 10655
	private readonly YNnfiVWzsnvOzkFGkIjBPLvNVXsT.jjUNwQBOZdLaeWjxDTpzOIFjNVSF inDPrTkgSQdLjBlObIcFvFLCkMiPA;

	// Token: 0x040029A0 RID: 10656
	private readonly object GsYxBXObpqWThFHDcvlzoPGYyMUR;

	// Token: 0x040029A1 RID: 10657
	private readonly uint FRCpHbArLjGMOEobbQQhkjXejRgl;

	// Token: 0x040029A2 RID: 10658
	private OvADMGKjQGZyukYbBgfLLjfEkMno<YNnfiVWzsnvOzkFGkIjBPLvNVXsT.bhQLmOzSHcAgdkIHooYtwWbYjgCM> tnwrHxfBBzWyoucjhDGrMxBlhcbp;

	// Token: 0x040029A3 RID: 10659
	private MDaQrvCAXTngevcSyBfWhdtbqBAOA.yLdGQeTcGEnZcEWIjqhoKErvrLNp mjqYBnLDopbJywGsTPlfQmqJzQK;

	// Token: 0x040029A4 RID: 10660
	private int FPhyDvXyRsQrLkirGcoeSXGJxNbV;

	// Token: 0x040029A5 RID: 10661
	private bool fvSPuCDGIWFRYEHuoPEecDqdVWWnA;

	// Token: 0x040029A6 RID: 10662
	private int spttVHMQmwVhpetUWtHAnxxcgcUi;

	// Token: 0x040029A7 RID: 10663
	private int OaxNgaKDapFrFFyBFjewvwSLdvhC;

	// Token: 0x040029A8 RID: 10664
	public readonly int uxPgUUVZgbepchBqdEFaHaUkdNbK;

	// Token: 0x040029A9 RID: 10665
	private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;

	// Token: 0x0200022D RID: 557
	private enum yLdGQeTcGEnZcEWIjqhoKErvrLNp
	{
		// Token: 0x040029AB RID: 10667
		Idle,
		// Token: 0x040029AC RID: 10668
		Waiting,
		// Token: 0x040029AD RID: 10669
		ErrorPending,
		// Token: 0x040029AE RID: 10670
		FinishedError,
		// Token: 0x040029AF RID: 10671
		SuccessPending,
		// Token: 0x040029B0 RID: 10672
		FinishedSuccess
	}

	// Token: 0x0200022E RID: 558
	public enum pwZrFCukVelmsXRpKIfTiLRLFbNc
	{
		// Token: 0x040029B2 RID: 10674
		Idle,
		// Token: 0x040029B3 RID: 10675
		Success,
		// Token: 0x040029B4 RID: 10676
		Error,
		// Token: 0x040029B5 RID: 10677
		Waiting,
		// Token: 0x040029B6 RID: 10678
		CriticalError
	}
}
