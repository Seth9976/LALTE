using System;
using System.Threading;
using Rewired;
using Rewired.Utils;
using Rewired.Utils.Classes.Utility;

// Token: 0x02000259 RID: 601
internal class EDxovRTuHBGGPRcUKblBGqRfAArxA : IDisposable
{
	// Token: 0x06000FEB RID: 4075 RVA: 0x000370F4 File Offset: 0x000352F4
	public EDxovRTuHBGGPRcUKblBGqRfAArxA(string A_1, int A_2, string A_3, EDxovRTuHBGGPRcUKblBGqRfAArxA.SiJFJdPSfysaBOCHqiOMfzAVDdHxA A_4)
	{
		if (string.IsNullOrEmpty(A_1))
		{
			throw new ArgumentNullException("hidDevicePath");
		}
		if (A_4 == null)
		{
			throw new ArgumentNullException("processReportDelegate");
		}
		this.jPvKiPiJXeghigSbrpdPwteVAUMd = A_2;
		if (this.jPvKiPiJXeghigSbrpdPwteVAUMd <= 0)
		{
			this.jPvKiPiJXeghigSbrpdPwteVAUMd = 512;
		}
		this.VzoZpijqqDRxtyrODtOKDsiiHxzf = A_2 + 8;
		this.XeWhKMscYjypzFEdHGxkSBxSPBru = A_3;
		this.AOHspEgJytYjpRQgmpCtmhWUdZGg = A_4;
		int num = this.VzoZpijqqDRxtyrODtOKDsiiHxzf * 60;
		if (num <= 0)
		{
			Logger.LogError("Invalid report buffer size. This device \"" + A_3 + "\" will not function.");
			throw new Exception();
		}
		try
		{
			this.XNezXjCwEqkxVAuNHmsrWNaPPLri = new MDaQrvCAXTngevcSyBfWhdtbqBAOA(A_1, A_2, 250);
		}
		catch (Exception)
		{
			Logger.LogError("Out of memory. This device \"" + A_3 + "\" will not function.");
			throw;
		}
		try
		{
			this.shRwaZNFiutiaxcewMhdMlsddEhs = new xiAfrTFhbeLYigKHmGfYYULIbieF(num);
			this.TmeQJDLsjhyaMZMhPGWcbftZdOYvA = new xiAfrTFhbeLYigKHmGfYYULIbieF(num);
			this.OmMQHDcyQjysokwerYbliiePRErG = new byte[this.VzoZpijqqDRxtyrODtOKDsiiHxzf];
			this.qfllRmtljqnhhZjfbzUOrydQUVYA = new byte[this.VzoZpijqqDRxtyrODtOKDsiiHxzf];
		}
		catch (Exception)
		{
			Logger.LogError("Out of memory. This device \"" + A_3 + "\" will not function.");
			throw;
		}
		try
		{
			this.kfckAPlXzKjVkMUhYKyEDLgmKYFF = ThreadHelper.Create(false, 100, false, 0);
			this.kfckAPlXzKjVkMUhYKyEDLgmKYFF.ThreadUpdateEvent += new Action(this.IOOrdRvYiONipHUEmAvfPUYwIzPA);
			this.kfckAPlXzKjVkMUhYKyEDLgmKYFF.Start(false);
		}
		catch (Exception)
		{
			Logger.LogError("Error creating thread. This device \"" + A_3 + "\" will not function.");
			throw;
		}
	}

	// Token: 0x06000FEC RID: 4076 RVA: 0x00037280 File Offset: 0x00035480
	public unsafe void LJSeGEHKcCCCHrhWyKeIaqGIuFSmA()
	{
		try
		{
			if (!this.ClqitMDnDhWUkbbjXJOpatoiKSiS())
			{
				this.XPSbQbbotgETaltAGxTkLMExLeEvA();
				int num = 0;
				byte[] omMQHDcyQjysokwerYbliiePRErG = this.OmMQHDcyQjysokwerYbliiePRErG;
				try
				{
					byte[] array;
					byte* ptr;
					if ((array = omMQHDcyQjysokwerYbliiePRErG) == null || array.Length == 0)
					{
						ptr = null;
					}
					else
					{
						ptr = &array[0];
					}
					while (this.shRwaZNFiutiaxcewMhdMlsddEhs.GXiGCGCpRiqnkYPaBTGmAjPBzgur(omMQHDcyQjysokwerYbliiePRErG, this.VzoZpijqqDRxtyrODtOKDsiiHxzf) > 0)
					{
						this.AOHspEgJytYjpRQgmpCtmhWUdZGg((IntPtr)((void*)ptr), this.jPvKiPiJXeghigSbrpdPwteVAUMd, 1, *(double*)(ptr + this.jPvKiPiJXeghigSbrpdPwteVAUMd));
						num++;
					}
				}
				finally
				{
					byte[] array = null;
				}
			}
		}
		catch
		{
		}
	}

	// Token: 0x06000FED RID: 4077 RVA: 0x00037320 File Offset: 0x00035520
	private void XPSbQbbotgETaltAGxTkLMExLeEvA()
	{
		xiAfrTFhbeLYigKHmGfYYULIbieF xiAfrTFhbeLYigKHmGfYYULIbieF = this.shRwaZNFiutiaxcewMhdMlsddEhs;
		lock (xiAfrTFhbeLYigKHmGfYYULIbieF)
		{
			xiAfrTFhbeLYigKHmGfYYULIbieF tmeQJDLsjhyaMZMhPGWcbftZdOYvA = this.TmeQJDLsjhyaMZMhPGWcbftZdOYvA;
			lock (tmeQJDLsjhyaMZMhPGWcbftZdOYvA)
			{
				MiscTools.Swap<xiAfrTFhbeLYigKHmGfYYULIbieF>(ref this.shRwaZNFiutiaxcewMhdMlsddEhs, ref this.TmeQJDLsjhyaMZMhPGWcbftZdOYvA);
			}
		}
	}

	// Token: 0x06000FEE RID: 4078 RVA: 0x00037384 File Offset: 0x00035584
	private void IOOrdRvYiONipHUEmAvfPUYwIzPA()
	{
		if (this.VcMFdhgGLnEvSzpKkwnAhtRklpvEb != 0)
		{
			Thread.Sleep(500);
			return;
		}
		try
		{
			byte[] array = this.qfllRmtljqnhhZjfbzUOrydQUVYA;
			if (this.krONEBDRgzclRDIsNWVorMHeQLkoA(array))
			{
				xiAfrTFhbeLYigKHmGfYYULIbieF tmeQJDLsjhyaMZMhPGWcbftZdOYvA = this.TmeQJDLsjhyaMZMhPGWcbftZdOYvA;
				lock (tmeQJDLsjhyaMZMhPGWcbftZdOYvA)
				{
					this.TmeQJDLsjhyaMZMhPGWcbftZdOYvA.nwgYbISDqWDditzpTSFUMDUHtvJr(array, array.Length);
				}
			}
		}
		catch
		{
		}
	}

	// Token: 0x06000FEF RID: 4079 RVA: 0x00037400 File Offset: 0x00035600
	private bool krONEBDRgzclRDIsNWVorMHeQLkoA(byte[] A_1)
	{
		switch (this.XNezXjCwEqkxVAuNHmsrWNaPPLri.GXiGCGCpRiqnkYPaBTGmAjPBzgur(A_1))
		{
		case MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.Success:
			return true;
		case MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.Error:
			Thread.Sleep(500);
			break;
		case MDaQrvCAXTngevcSyBfWhdtbqBAOA.pwZrFCukVelmsXRpKIfTiLRLFbNc.CriticalError:
			this.VcMFdhgGLnEvSzpKkwnAhtRklpvEb = 1;
			break;
		}
		return false;
	}

	// Token: 0x06000FF0 RID: 4080 RVA: 0x0003744C File Offset: 0x0003564C
	private bool ClqitMDnDhWUkbbjXJOpatoiKSiS()
	{
		if (this.VcMFdhgGLnEvSzpKkwnAhtRklpvEb != 0)
		{
			if (this.VcMFdhgGLnEvSzpKkwnAhtRklpvEb == 1)
			{
				Logger.LogError("Error communicating with HID device. This device \"" + this.XeWhKMscYjypzFEdHGxkSBxSPBru + "\" will not function.");
				this.VcMFdhgGLnEvSzpKkwnAhtRklpvEb = 2;
				try
				{
					this.kfckAPlXzKjVkMUhYKyEDLgmKYFF.Stop(false);
				}
				catch
				{
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000FF1 RID: 4081 RVA: 0x0000B338 File Offset: 0x00009538
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000FF2 RID: 4082 RVA: 0x000374B0 File Offset: 0x000356B0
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

	// Token: 0x06000FF3 RID: 4083 RVA: 0x0000B347 File Offset: 0x00009547
	protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		if (A_1)
		{
			if (this.kfckAPlXzKjVkMUhYKyEDLgmKYFF != null)
			{
				this.kfckAPlXzKjVkMUhYKyEDLgmKYFF.Dispose();
			}
			if (this.XNezXjCwEqkxVAuNHmsrWNaPPLri != null)
			{
				this.XNezXjCwEqkxVAuNHmsrWNaPPLri.Dispose();
			}
		}
		this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
	}

	// Token: 0x04002A80 RID: 10880
	private const int TsnUcuKDjjLpqyucAAiNkKzGJQvC = 512;

	// Token: 0x04002A81 RID: 10881
	private const int AUOzQnmnTECTyhbGOhCuuWhiokYBA = 250;

	// Token: 0x04002A82 RID: 10882
	private readonly EDxovRTuHBGGPRcUKblBGqRfAArxA.SiJFJdPSfysaBOCHqiOMfzAVDdHxA AOHspEgJytYjpRQgmpCtmhWUdZGg;

	// Token: 0x04002A83 RID: 10883
	private readonly MDaQrvCAXTngevcSyBfWhdtbqBAOA XNezXjCwEqkxVAuNHmsrWNaPPLri;

	// Token: 0x04002A84 RID: 10884
	private readonly ThreadHelper kfckAPlXzKjVkMUhYKyEDLgmKYFF;

	// Token: 0x04002A85 RID: 10885
	private readonly int VzoZpijqqDRxtyrODtOKDsiiHxzf;

	// Token: 0x04002A86 RID: 10886
	private readonly int jPvKiPiJXeghigSbrpdPwteVAUMd;

	// Token: 0x04002A87 RID: 10887
	private readonly string XeWhKMscYjypzFEdHGxkSBxSPBru;

	// Token: 0x04002A88 RID: 10888
	private readonly byte[] OmMQHDcyQjysokwerYbliiePRErG;

	// Token: 0x04002A89 RID: 10889
	private readonly byte[] qfllRmtljqnhhZjfbzUOrydQUVYA;

	// Token: 0x04002A8A RID: 10890
	private int VcMFdhgGLnEvSzpKkwnAhtRklpvEb;

	// Token: 0x04002A8B RID: 10891
	private xiAfrTFhbeLYigKHmGfYYULIbieF shRwaZNFiutiaxcewMhdMlsddEhs;

	// Token: 0x04002A8C RID: 10892
	private xiAfrTFhbeLYigKHmGfYYULIbieF TmeQJDLsjhyaMZMhPGWcbftZdOYvA;

	// Token: 0x04002A8D RID: 10893
	private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;

	// Token: 0x0200025A RID: 602
	// (Invoke) Token: 0x06000FF5 RID: 4085
	public delegate void SiJFJdPSfysaBOCHqiOMfzAVDdHxA(IntPtr reportPointer, int reportByteLength, int reportCount, double timestamp);
}
