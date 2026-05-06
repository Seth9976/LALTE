using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Rewired;
using Rewired.Interfaces;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using Rewired.Utils.Classes.Utility;

// Token: 0x02000056 RID: 86
internal class RfmlGNfEpuhBzkeUdKctPFuMmuKL : IDisposable
{
	// Token: 0x14000008 RID: 8
	// (add) Token: 0x060002EA RID: 746 RVA: 0x0001A68C File Offset: 0x0001888C
	// (remove) Token: 0x060002EB RID: 747 RVA: 0x0001A6C4 File Offset: 0x000188C4
	public event Action TwjxajgpmRgKJVEgGbajFihLeaap;

	// Token: 0x060002EC RID: 748 RVA: 0x0001A6FC File Offset: 0x000188FC
	public RfmlGNfEpuhBzkeUdKctPFuMmuKL(Func<int> A_1)
	{
		this.vcPrNTuVmUTgGFWkrWtqezIGtZqP = A_1;
		this.wFhJAaUFpqRYxPHiTEPGsEvySLAM = new Action<dgXzEpWBmtAwcdmCeKrmlItfBabv, CVOkSQrlWinPnGGnfRoOpwdBZJbj>(this.xQGuGhxKAqoxUOSumSMoPxHizAHg);
		this.ZqlrrVLzeSHOOjaDDXuwffDrWSMj = new List<RTBPtxEkyRGpNUYodGHUVCtaBJYU>();
		this.jxtaYQhWiUOUjtPCnhhLaxhEekuub = new List<RTBPtxEkyRGpNUYodGHUVCtaBJYU>();
		this.LdOOPqJTNjdbNKihygerjRUQeyjR = new ReadOnlyCollection<RTBPtxEkyRGpNUYodGHUVCtaBJYU>(this.ZqlrrVLzeSHOOjaDDXuwffDrWSMj);
		this.JBDAyiNDhaEZtSAVDiQdXSDZgpfkA = new List<dgXzEpWBmtAwcdmCeKrmlItfBabv>();
		this.UGoaLrFAgwGtphQvWfRWCSwxpizLA = ReInput.IsInputAllowed(ControllerType.Joystick);
		int num = (int)(0.5f * (float)GrmYzpkdXgSvvtqhhHohmwkdjyLG.spnXcmuQnvBgDHQwWdBOXZaiGATs * 32f) + 1;
		this.QFQTLREApIHvotOCJOSzvQwzrZJg = new ThreadSafeObjectPool<RfmlGNfEpuhBzkeUdKctPFuMmuKL.UyaalslIbbJqQQEoHgLxbOHunegi>(num, new Func<RfmlGNfEpuhBzkeUdKctPFuMmuKL.UyaalslIbbJqQQEoHgLxbOHunegi>(RfmlGNfEpuhBzkeUdKctPFuMmuKL.jwzEZsiaWQkiyTDrvOpCcqZyntQrA.<>9.yVFBNmQfepujZOpaCGaUlbIVwAGn), null);
		this.DHnDncisyBQZnvtMvKoytVeZBGHcA = new ThreadSafeObjectPool<RfmlGNfEpuhBzkeUdKctPFuMmuKL.FJdhvqJEOLMzYvfEdObgVFlfgqcv>(128, new Func<RfmlGNfEpuhBzkeUdKctPFuMmuKL.FJdhvqJEOLMzYvfEdObgVFlfgqcv>(RfmlGNfEpuhBzkeUdKctPFuMmuKL.jwzEZsiaWQkiyTDrvOpCcqZyntQrA.<>9.sRyUVZjUpwfCjJxcRcNswqqJgVMc), null);
		this.NymgvikECTikXCDmqDdxhZngCLyz = new RingBuffer<RfmlGNfEpuhBzkeUdKctPFuMmuKL.UyaalslIbbJqQQEoHgLxbOHunegi>(num);
		this.UksIAxqLnsfflishbFROYbolTwvoA = new RingBuffer<RfmlGNfEpuhBzkeUdKctPFuMmuKL.FJdhvqJEOLMzYvfEdObgVFlfgqcv>(128);
		this.pTtDipEsqBazAsobORshSuOQIsoD = new RingBuffer<RfmlGNfEpuhBzkeUdKctPFuMmuKL.UyaalslIbbJqQQEoHgLxbOHunegi>(num);
		this.yBAXVuzFeakCYdaEspqDJoNlexrJ = new RingBuffer<RfmlGNfEpuhBzkeUdKctPFuMmuKL.FJdhvqJEOLMzYvfEdObgVFlfgqcv>(128);
		dgXzEpWBmtAwcdmCeKrmlItfBabv.hnhcAPzQAHxqyJHGbLKsUnyEGdKf += new Action<dgXzEpWBmtAwcdmCeKrmlItfBabv>(this.TopXXuCCXsjykwaWwSnlSckuwinm);
		dgXzEpWBmtAwcdmCeKrmlItfBabv.WceaHLqfHmXFpMNZOgQUrBRPKxEI += new Action<dgXzEpWBmtAwcdmCeKrmlItfBabv>(this.zXyPAMRosqWgQdRbhKXyJpFskPqO);
		GrmYzpkdXgSvvtqhhHohmwkdjyLG.sKVpaQynDcgQVZolwLkjnbLLTMJp.ThreadUpdateEvent += new Action(this.EwmlTaqWoGVfqTakyNVBvShRhRvJ);
		GrmYzpkdXgSvvtqhhHohmwkdjyLG.HFOBWwEMILqpFCGhCnhSAxJPLHpcA.ThreadUpdateEvent += new Action(this.bFxjTzKropwkiAzoKCoTFdMuvMRN);
		ReInput.ApplicationFocusChangedEvent += new Action<bool>(this.ZHxStfhfThLzwRstGUREUQeubwbDA);
		dgXzEpWBmtAwcdmCeKrmlItfBabv.FawREQQHeBgfMkLmZBzCTsBvUlss();
		this.kzuZLmZIwkUhcDmyVILJrvHxOfDg();
	}

	// Token: 0x060002ED RID: 749 RVA: 0x0001A890 File Offset: 0x00018A90
	public void LJSeGEHKcCCCHrhWyKeIaqGIuFSmA()
	{
		bool flag = false;
		using (this.vLaCSwHdyQvuZdCeRGmrMQWiNpjwA.Lock())
		{
			if (this.iiHaSqGyTspWZwbRiBJNkSSavFdsA)
			{
				this.iiHaSqGyTspWZwbRiBJNkSSavFdsA = false;
				flag = true;
			}
		}
		if (flag)
		{
			this.kzuZLmZIwkUhcDmyVILJrvHxOfDg();
		}
	}

	// Token: 0x060002EE RID: 750 RVA: 0x0001A8E4 File Offset: 0x00018AE4
	public void bypntJyensySDFJuwrHTIndsfAAe()
	{
		using (this.vLaCSwHdyQvuZdCeRGmrMQWiNpjwA.Lock())
		{
			MiscTools.Swap<RingBuffer<RfmlGNfEpuhBzkeUdKctPFuMmuKL.UyaalslIbbJqQQEoHgLxbOHunegi>>(ref this.NymgvikECTikXCDmqDdxhZngCLyz, ref this.pTtDipEsqBazAsobORshSuOQIsoD);
			goto IL_006E;
		}
		IL_0029:
		RfmlGNfEpuhBzkeUdKctPFuMmuKL.UyaalslIbbJqQQEoHgLxbOHunegi uyaalslIbbJqQQEoHgLxbOHunegi = this.NymgvikECTikXCDmqDdxhZngCLyz.Dequeue();
		int num = RfmlGNfEpuhBzkeUdKctPFuMmuKL.JjiPoMMoHdJlaTXIWDNnGddsKSiT(this.ZqlrrVLzeSHOOjaDDXuwffDrWSMj, uyaalslIbbJqQQEoHgLxbOHunegi.wwrUuWUkuFkFsKQSpOPgFqpwtlbr);
		if (num >= 0)
		{
			this.ZqlrrVLzeSHOOjaDDXuwffDrWSMj[num].SKafFYgRMykEHISOizVznHJwmOrfb(uyaalslIbbJqQQEoHgLxbOHunegi.OcVUJPuFYTwXmaBDcOigUaEbXhsi, uyaalslIbbJqQQEoHgLxbOHunegi.fxiNCQSNLTvMXAnhHpTPzBbybAUu);
		}
		uyaalslIbbJqQQEoHgLxbOHunegi.Return();
		IL_006E:
		if (this.NymgvikECTikXCDmqDdxhZngCLyz.Count <= 0)
		{
			return;
		}
		goto IL_0029;
	}

	// Token: 0x060002EF RID: 751 RVA: 0x0001A980 File Offset: 0x00018B80
	private void xQGuGhxKAqoxUOSumSMoPxHizAHg(dgXzEpWBmtAwcdmCeKrmlItfBabv A_1, CVOkSQrlWinPnGGnfRoOpwdBZJbj A_2)
	{
		if (!this.UGoaLrFAgwGtphQvWfRWCSwxpizLA)
		{
			return;
		}
		using (this.EMlKLhqPGOvFOnSfoBJdQpyrYLaP.Lock())
		{
			RfmlGNfEpuhBzkeUdKctPFuMmuKL.FJdhvqJEOLMzYvfEdObgVFlfgqcv fjdhvqJEOLMzYvfEdObgVFlfgqcv = this.DHnDncisyBQZnvtMvKoytVeZBGHcA.Get();
			fjdhvqJEOLMzYvfEdObgVFlfgqcv.wwrUuWUkuFkFsKQSpOPgFqpwtlbr = A_1;
			fjdhvqJEOLMzYvfEdObgVFlfgqcv.KbYdIAImdrNaZpgFRqVVjYbiibTn = A_2;
			this.UksIAxqLnsfflishbFROYbolTwvoA.Enqueue(fjdhvqJEOLMzYvfEdObgVFlfgqcv);
		}
	}

	// Token: 0x060002F0 RID: 752 RVA: 0x00003ED0 File Offset: 0x000020D0
	public IList<RTBPtxEkyRGpNUYodGHUVCtaBJYU> cCyHCEgxzSJStpYXFUOpalwHDACIA()
	{
		return this.LdOOPqJTNjdbNKihygerjRUQeyjR;
	}

	// Token: 0x060002F1 RID: 753 RVA: 0x0001A9E4 File Offset: 0x00018BE4
	private void kzuZLmZIwkUhcDmyVILJrvHxOfDg()
	{
		bool flag = false;
		List<dgXzEpWBmtAwcdmCeKrmlItfBabv> jbdayiNDhaEZtSAVDiQdXSDZgpfkA = this.JBDAyiNDhaEZtSAVDiQdXSDZgpfkA;
		using (this.vLaCSwHdyQvuZdCeRGmrMQWiNpjwA.Lock())
		{
			dgXzEpWBmtAwcdmCeKrmlItfBabv.uldkduFmuzlUaQHlqQcRnrnjENBU(jbdayiNDhaEZtSAVDiQdXSDZgpfkA);
			for (int i = this.jxtaYQhWiUOUjtPCnhhLaxhEekuub.Count - 1; i >= 0; i--)
			{
				if (!RfmlGNfEpuhBzkeUdKctPFuMmuKL.XKnrPQKtiXdQfPVUskkaQSSbLMZC(jbdayiNDhaEZtSAVDiQdXSDZgpfkA, this.jxtaYQhWiUOUjtPCnhhLaxhEekuub[i].wwrUuWUkuFkFsKQSpOPgFqpwtlbr))
				{
					this.jxtaYQhWiUOUjtPCnhhLaxhEekuub[i].wwrUuWUkuFkFsKQSpOPgFqpwtlbr.GoEtwSwqvLfbMLPnJNtuwbpkDMmbA();
					this.jxtaYQhWiUOUjtPCnhhLaxhEekuub[i].Dispose();
					this.jxtaYQhWiUOUjtPCnhhLaxhEekuub.RemoveAt(i);
					flag = true;
				}
			}
			for (int j = jbdayiNDhaEZtSAVDiQdXSDZgpfkA.Count - 1; j >= 0; j--)
			{
				dgXzEpWBmtAwcdmCeKrmlItfBabv dgXzEpWBmtAwcdmCeKrmlItfBabv = jbdayiNDhaEZtSAVDiQdXSDZgpfkA[j];
				if (dgXzEpWBmtAwcdmCeKrmlItfBabv.nHoBdOFLukwYbbbnKZvUEofQVGxRA(dgXzEpWBmtAwcdmCeKrmlItfBabv, null))
				{
					jbdayiNDhaEZtSAVDiQdXSDZgpfkA.RemoveAt(j);
				}
				else
				{
					int num = RfmlGNfEpuhBzkeUdKctPFuMmuKL.JjiPoMMoHdJlaTXIWDNnGddsKSiT(this.jxtaYQhWiUOUjtPCnhhLaxhEekuub, dgXzEpWBmtAwcdmCeKrmlItfBabv);
					if (num >= 0)
					{
						jbdayiNDhaEZtSAVDiQdXSDZgpfkA[j].GoEtwSwqvLfbMLPnJNtuwbpkDMmbA();
						jbdayiNDhaEZtSAVDiQdXSDZgpfkA[j] = this.jxtaYQhWiUOUjtPCnhhLaxhEekuub[num].wwrUuWUkuFkFsKQSpOPgFqpwtlbr;
					}
					else
					{
						this.jxtaYQhWiUOUjtPCnhhLaxhEekuub.Add(new RTBPtxEkyRGpNUYodGHUVCtaBJYU(dgXzEpWBmtAwcdmCeKrmlItfBabv, this.vcPrNTuVmUTgGFWkrWtqezIGtZqP.Invoke(), this.wFhJAaUFpqRYxPHiTEPGsEvySLAM));
						flag = true;
					}
				}
			}
			for (int k = jbdayiNDhaEZtSAVDiQdXSDZgpfkA.Count - 1; k >= 0; k--)
			{
				dgXzEpWBmtAwcdmCeKrmlItfBabv dgXzEpWBmtAwcdmCeKrmlItfBabv2 = jbdayiNDhaEZtSAVDiQdXSDZgpfkA[k];
				int num2 = RfmlGNfEpuhBzkeUdKctPFuMmuKL.JjiPoMMoHdJlaTXIWDNnGddsKSiT(this.jxtaYQhWiUOUjtPCnhhLaxhEekuub, dgXzEpWBmtAwcdmCeKrmlItfBabv2);
				if (num2 >= 0)
				{
					RTBPtxEkyRGpNUYodGHUVCtaBJYU rtbptxEkyRGpNUYodGHUVCtaBJYU = this.jxtaYQhWiUOUjtPCnhhLaxhEekuub[num2];
					this.jxtaYQhWiUOUjtPCnhhLaxhEekuub.RemoveAt(num2);
					this.jxtaYQhWiUOUjtPCnhhLaxhEekuub.Insert(0, rtbptxEkyRGpNUYodGHUVCtaBJYU);
				}
			}
			this.ZqlrrVLzeSHOOjaDDXuwffDrWSMj.Clear();
			for (int l = 0; l < this.jxtaYQhWiUOUjtPCnhhLaxhEekuub.Count; l++)
			{
				this.ZqlrrVLzeSHOOjaDDXuwffDrWSMj.Add(this.jxtaYQhWiUOUjtPCnhhLaxhEekuub[l]);
			}
		}
		jbdayiNDhaEZtSAVDiQdXSDZgpfkA.Clear();
		if (flag)
		{
			Action twjxajgpmRgKJVEgGbajFihLeaap = this.TwjxajgpmRgKJVEgGbajFihLeaap;
			if (twjxajgpmRgKJVEgGbajFihLeaap != null)
			{
				twjxajgpmRgKJVEgGbajFihLeaap.Invoke();
			}
		}
	}

	// Token: 0x060002F2 RID: 754 RVA: 0x0001ABF0 File Offset: 0x00018DF0
	private void ZHxStfhfThLzwRstGUREUQeubwbDA(bool A_1)
	{
		this.UGoaLrFAgwGtphQvWfRWCSwxpizLA = ReInput.IsInputAllowed(ControllerType.Joystick);
		if (!this.UGoaLrFAgwGtphQvWfRWCSwxpizLA)
		{
			using (this.vLaCSwHdyQvuZdCeRGmrMQWiNpjwA.Lock())
			{
				this.NymgvikECTikXCDmqDdxhZngCLyz.Clear();
			}
		}
	}

	// Token: 0x060002F3 RID: 755 RVA: 0x0001AC44 File Offset: 0x00018E44
	private void EwmlTaqWoGVfqTakyNVBvShRhRvJ()
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		if (!this.UGoaLrFAgwGtphQvWfRWCSwxpizLA)
		{
			return;
		}
		using (this.vLaCSwHdyQvuZdCeRGmrMQWiNpjwA.Lock())
		{
			int count = this.jxtaYQhWiUOUjtPCnhhLaxhEekuub.Count;
			for (int i = 0; i < count; i++)
			{
				RfmlGNfEpuhBzkeUdKctPFuMmuKL.UyaalslIbbJqQQEoHgLxbOHunegi uyaalslIbbJqQQEoHgLxbOHunegi = this.QFQTLREApIHvotOCJOSzvQwzrZJg.Get();
				uyaalslIbbJqQQEoHgLxbOHunegi.wwrUuWUkuFkFsKQSpOPgFqpwtlbr = this.jxtaYQhWiUOUjtPCnhhLaxhEekuub[i].wwrUuWUkuFkFsKQSpOPgFqpwtlbr;
				uyaalslIbbJqQQEoHgLxbOHunegi.OcVUJPuFYTwXmaBDcOigUaEbXhsi = uyaalslIbbJqQQEoHgLxbOHunegi.wwrUuWUkuFkFsKQSpOPgFqpwtlbr.HqHZSminYAjwncKFxTyIrgZASXnR();
				uyaalslIbbJqQQEoHgLxbOHunegi.fxiNCQSNLTvMXAnhHpTPzBbybAUu = ReInput.realTime;
				this.pTtDipEsqBazAsobORshSuOQIsoD.Enqueue(uyaalslIbbJqQQEoHgLxbOHunegi);
			}
		}
	}

	// Token: 0x060002F4 RID: 756 RVA: 0x0001ACF0 File Offset: 0x00018EF0
	private void bFxjTzKropwkiAzoKCoTFdMuvMRN()
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		using (this.EMlKLhqPGOvFOnSfoBJdQpyrYLaP.Lock())
		{
			MiscTools.Swap<RingBuffer<RfmlGNfEpuhBzkeUdKctPFuMmuKL.FJdhvqJEOLMzYvfEdObgVFlfgqcv>>(ref this.UksIAxqLnsfflishbFROYbolTwvoA, ref this.yBAXVuzFeakCYdaEspqDJoNlexrJ);
			goto IL_005A;
		}
		IL_0032:
		RfmlGNfEpuhBzkeUdKctPFuMmuKL.FJdhvqJEOLMzYvfEdObgVFlfgqcv fjdhvqJEOLMzYvfEdObgVFlfgqcv = this.yBAXVuzFeakCYdaEspqDJoNlexrJ.Dequeue();
		try
		{
			fjdhvqJEOLMzYvfEdObgVFlfgqcv.wwrUuWUkuFkFsKQSpOPgFqpwtlbr.QkzYxcURQkmLrMnsreqiRwafOlQd = fjdhvqJEOLMzYvfEdObgVFlfgqcv.KbYdIAImdrNaZpgFRqVVjYbiibTn;
		}
		catch
		{
		}
		fjdhvqJEOLMzYvfEdObgVFlfgqcv.Return();
		IL_005A:
		if (this.yBAXVuzFeakCYdaEspqDJoNlexrJ.Count <= 0)
		{
			return;
		}
		goto IL_0032;
	}

	// Token: 0x060002F5 RID: 757 RVA: 0x0001AD84 File Offset: 0x00018F84
	private void TopXXuCCXsjykwaWwSnlSckuwinm(dgXzEpWBmtAwcdmCeKrmlItfBabv A_1)
	{
		A_1.GoEtwSwqvLfbMLPnJNtuwbpkDMmbA();
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		using (this.vLaCSwHdyQvuZdCeRGmrMQWiNpjwA.Lock())
		{
			this.iiHaSqGyTspWZwbRiBJNkSSavFdsA = true;
		}
	}

	// Token: 0x060002F6 RID: 758 RVA: 0x0001AD84 File Offset: 0x00018F84
	private void zXyPAMRosqWgQdRbhKXyJpFskPqO(dgXzEpWBmtAwcdmCeKrmlItfBabv A_1)
	{
		A_1.GoEtwSwqvLfbMLPnJNtuwbpkDMmbA();
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		using (this.vLaCSwHdyQvuZdCeRGmrMQWiNpjwA.Lock())
		{
			this.iiHaSqGyTspWZwbRiBJNkSSavFdsA = true;
		}
	}

	// Token: 0x060002F7 RID: 759 RVA: 0x00003ED8 File Offset: 0x000020D8
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060002F8 RID: 760 RVA: 0x0001ADD0 File Offset: 0x00018FD0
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

	// Token: 0x060002F9 RID: 761 RVA: 0x0001AE00 File Offset: 0x00019000
	protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		if (A_1)
		{
			ReInput.ApplicationFocusChangedEvent -= new Action<bool>(this.ZHxStfhfThLzwRstGUREUQeubwbDA);
			dgXzEpWBmtAwcdmCeKrmlItfBabv.hnhcAPzQAHxqyJHGbLKsUnyEGdKf -= new Action<dgXzEpWBmtAwcdmCeKrmlItfBabv>(this.TopXXuCCXsjykwaWwSnlSckuwinm);
			dgXzEpWBmtAwcdmCeKrmlItfBabv.WceaHLqfHmXFpMNZOgQUrBRPKxEI -= new Action<dgXzEpWBmtAwcdmCeKrmlItfBabv>(this.zXyPAMRosqWgQdRbhKXyJpFskPqO);
			GrmYzpkdXgSvvtqhhHohmwkdjyLG.sKVpaQynDcgQVZolwLkjnbLLTMJp.ThreadUpdateEvent -= new Action(this.EwmlTaqWoGVfqTakyNVBvShRhRvJ);
			GrmYzpkdXgSvvtqhhHohmwkdjyLG.HFOBWwEMILqpFCGhCnhSAxJPLHpcA.ThreadUpdateEvent -= new Action(this.bFxjTzKropwkiAzoKCoTFdMuvMRN);
			using (this.vLaCSwHdyQvuZdCeRGmrMQWiNpjwA.Lock())
			{
				for (int i = 0; i < this.jxtaYQhWiUOUjtPCnhhLaxhEekuub.Count; i++)
				{
					try
					{
						this.jxtaYQhWiUOUjtPCnhhLaxhEekuub[i].Dispose();
						this.jxtaYQhWiUOUjtPCnhhLaxhEekuub[i].wwrUuWUkuFkFsKQSpOPgFqpwtlbr.GoEtwSwqvLfbMLPnJNtuwbpkDMmbA();
					}
					catch
					{
					}
				}
				this.jxtaYQhWiUOUjtPCnhhLaxhEekuub.Clear();
				this.ZqlrrVLzeSHOOjaDDXuwffDrWSMj.Clear();
			}
			try
			{
				dgXzEpWBmtAwcdmCeKrmlItfBabv.sFTVXPePwaOXqgJAQqrPRwRtYbeH();
			}
			catch
			{
			}
		}
		this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
	}

	// Token: 0x060002FA RID: 762 RVA: 0x00003EE7 File Offset: 0x000020E7
	private static bool XKnrPQKtiXdQfPVUskkaQSSbLMZC(IList<RTBPtxEkyRGpNUYodGHUVCtaBJYU> A_0, dgXzEpWBmtAwcdmCeKrmlItfBabv A_1)
	{
		return RfmlGNfEpuhBzkeUdKctPFuMmuKL.JjiPoMMoHdJlaTXIWDNnGddsKSiT(A_0, A_1) >= 0;
	}

	// Token: 0x060002FB RID: 763 RVA: 0x00003EF6 File Offset: 0x000020F6
	private static bool XKnrPQKtiXdQfPVUskkaQSSbLMZC(IList<dgXzEpWBmtAwcdmCeKrmlItfBabv> A_0, dgXzEpWBmtAwcdmCeKrmlItfBabv A_1)
	{
		return RfmlGNfEpuhBzkeUdKctPFuMmuKL.JjiPoMMoHdJlaTXIWDNnGddsKSiT(A_0, A_1) >= 0;
	}

	// Token: 0x060002FC RID: 764 RVA: 0x0001AF28 File Offset: 0x00019128
	private static int JjiPoMMoHdJlaTXIWDNnGddsKSiT(IList<RTBPtxEkyRGpNUYodGHUVCtaBJYU> A_0, dgXzEpWBmtAwcdmCeKrmlItfBabv A_1)
	{
		if (A_0 == null || dgXzEpWBmtAwcdmCeKrmlItfBabv.nHoBdOFLukwYbbbnKZvUEofQVGxRA(A_1, null))
		{
			return -1;
		}
		for (int i = 0; i < A_0.Count; i++)
		{
			if (A_0[i] != null && dgXzEpWBmtAwcdmCeKrmlItfBabv.nHoBdOFLukwYbbbnKZvUEofQVGxRA(A_0[i].wwrUuWUkuFkFsKQSpOPgFqpwtlbr, A_1))
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x060002FD RID: 765 RVA: 0x0001AF74 File Offset: 0x00019174
	private static int JjiPoMMoHdJlaTXIWDNnGddsKSiT(IList<dgXzEpWBmtAwcdmCeKrmlItfBabv> A_0, dgXzEpWBmtAwcdmCeKrmlItfBabv A_1)
	{
		if (A_0 == null || dgXzEpWBmtAwcdmCeKrmlItfBabv.nHoBdOFLukwYbbbnKZvUEofQVGxRA(A_1, null))
		{
			return -1;
		}
		for (int i = 0; i < A_0.Count; i++)
		{
			if (!dgXzEpWBmtAwcdmCeKrmlItfBabv.nHoBdOFLukwYbbbnKZvUEofQVGxRA(A_0[i], null) && dgXzEpWBmtAwcdmCeKrmlItfBabv.nHoBdOFLukwYbbbnKZvUEofQVGxRA(A_0[i], A_1))
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x060002FF RID: 767 RVA: 0x0001B014 File Offset: 0x00019214
	public static bool YXwGqjulNAHbJYqIiECBWwsGAPcc(string A_0, string A_1, ushort A_2, ushort A_3)
	{
		if (string.IsNullOrEmpty(A_0))
		{
			return false;
		}
		if (!string.IsNullOrEmpty(A_1))
		{
			for (int i = 0; i < RfmlGNfEpuhBzkeUdKctPFuMmuKL.FJVHeBGsICrOYrpDPWfecTjDionK.Length; i++)
			{
				if (A_1.Equals(RfmlGNfEpuhBzkeUdKctPFuMmuKL.FJVHeBGsICrOYrpDPWfecTjDionK[i], 5))
				{
					return true;
				}
			}
			for (int j = 0; j < RfmlGNfEpuhBzkeUdKctPFuMmuKL.HDRetoXWLNawJpeAnufCAYEtCVFT.Length; j++)
			{
				if (Regex.IsMatch(A_1, RfmlGNfEpuhBzkeUdKctPFuMmuKL.HDRetoXWLNawJpeAnufCAYEtCVFT[j], 1))
				{
					return true;
				}
			}
		}
		string[] array = A_0.Split(new char[] { '#' });
		if (array.Length < 2)
		{
			return false;
		}
		for (int k = 0; k < array.Length; k++)
		{
			string text = array[k].ToLower();
			if (text.Contains("pid_"))
			{
				int num = text.IndexOf("vid_");
				if (num >= 0 && text.IndexOf("ig_") >= num)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x040004AC RID: 1196
	private readonly List<RTBPtxEkyRGpNUYodGHUVCtaBJYU> ZqlrrVLzeSHOOjaDDXuwffDrWSMj;

	// Token: 0x040004AD RID: 1197
	private readonly ReadOnlyCollection<RTBPtxEkyRGpNUYodGHUVCtaBJYU> LdOOPqJTNjdbNKihygerjRUQeyjR;

	// Token: 0x040004AE RID: 1198
	private readonly List<dgXzEpWBmtAwcdmCeKrmlItfBabv> JBDAyiNDhaEZtSAVDiQdXSDZgpfkA;

	// Token: 0x040004AF RID: 1199
	private readonly Func<int> vcPrNTuVmUTgGFWkrWtqezIGtZqP;

	// Token: 0x040004B0 RID: 1200
	private readonly SpinLock vLaCSwHdyQvuZdCeRGmrMQWiNpjwA = new SpinLock();

	// Token: 0x040004B1 RID: 1201
	private readonly SpinLock EMlKLhqPGOvFOnSfoBJdQpyrYLaP = new SpinLock();

	// Token: 0x040004B2 RID: 1202
	private RingBuffer<RfmlGNfEpuhBzkeUdKctPFuMmuKL.UyaalslIbbJqQQEoHgLxbOHunegi> NymgvikECTikXCDmqDdxhZngCLyz;

	// Token: 0x040004B3 RID: 1203
	private RingBuffer<RfmlGNfEpuhBzkeUdKctPFuMmuKL.FJdhvqJEOLMzYvfEdObgVFlfgqcv> UksIAxqLnsfflishbFROYbolTwvoA;

	// Token: 0x040004B4 RID: 1204
	private bool UGoaLrFAgwGtphQvWfRWCSwxpizLA;

	// Token: 0x040004B5 RID: 1205
	private readonly ThreadSafeObjectPool<RfmlGNfEpuhBzkeUdKctPFuMmuKL.UyaalslIbbJqQQEoHgLxbOHunegi> QFQTLREApIHvotOCJOSzvQwzrZJg;

	// Token: 0x040004B6 RID: 1206
	private readonly ThreadSafeObjectPool<RfmlGNfEpuhBzkeUdKctPFuMmuKL.FJdhvqJEOLMzYvfEdObgVFlfgqcv> DHnDncisyBQZnvtMvKoytVeZBGHcA;

	// Token: 0x040004B7 RID: 1207
	private readonly List<RTBPtxEkyRGpNUYodGHUVCtaBJYU> jxtaYQhWiUOUjtPCnhhLaxhEekuub;

	// Token: 0x040004B8 RID: 1208
	private RingBuffer<RfmlGNfEpuhBzkeUdKctPFuMmuKL.UyaalslIbbJqQQEoHgLxbOHunegi> pTtDipEsqBazAsobORshSuOQIsoD;

	// Token: 0x040004B9 RID: 1209
	private RingBuffer<RfmlGNfEpuhBzkeUdKctPFuMmuKL.FJdhvqJEOLMzYvfEdObgVFlfgqcv> yBAXVuzFeakCYdaEspqDJoNlexrJ;

	// Token: 0x040004BA RID: 1210
	private bool iiHaSqGyTspWZwbRiBJNkSSavFdsA;

	// Token: 0x040004BB RID: 1211
	private Action<dgXzEpWBmtAwcdmCeKrmlItfBabv, CVOkSQrlWinPnGGnfRoOpwdBZJbj> wFhJAaUFpqRYxPHiTEPGsEvySLAM;

	// Token: 0x040004BD RID: 1213
	private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;

	// Token: 0x040004BE RID: 1214
	private static Guid[] rjTJzKaqpEthXGLWixfJYPFNmiVN = new Guid[]
	{
		new Guid("02e0045e-0000-0000-0000-504944564944")
	};

	// Token: 0x040004BF RID: 1215
	private static string[] FJVHeBGsICrOYrpDPWfecTjDionK = new string[] { "Xbox Bluetooth Gamepad" };

	// Token: 0x040004C0 RID: 1216
	private static string[] HDRetoXWLNawJpeAnufCAYEtCVFT = new string[] { "Xbox Wireless Controller.*" };

	// Token: 0x02000057 RID: 87
	private abstract class akgovnegzhnedRKQBdNQmYSwcGtV : IDisposable, IPoolableObject, IPoolableObject_Internal
	{
		// Token: 0x06000300 RID: 768
		protected abstract void Clear();

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000301 RID: 769 RVA: 0x00003F05 File Offset: 0x00002105
		// (set) Token: 0x06000302 RID: 770 RVA: 0x00003F0D File Offset: 0x0000210D
		IObjectPool IPoolableObject_Internal.pool { get; set; }

		// Token: 0x06000303 RID: 771 RVA: 0x00003F16 File Offset: 0x00002116
		void IPoolableObject_Internal.Clear()
		{
			this.Clear();
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00003F1E File Offset: 0x0000211E
		void IDisposable.Dispose()
		{
			this.Return();
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0001B0E4 File Offset: 0x000192E4
		public void Return()
		{
			IObjectPool pool = ((IPoolableObject_Internal)this).pool;
			if (pool != null)
			{
				pool.Return(this);
			}
		}

		// Token: 0x040004C1 RID: 1217
		[CompilerGenerated]
		private IObjectPool rMJfmzHXELmTObUlxKfRQYBYdWio;
	}

	// Token: 0x02000058 RID: 88
	private class UyaalslIbbJqQQEoHgLxbOHunegi : RfmlGNfEpuhBzkeUdKctPFuMmuKL.akgovnegzhnedRKQBdNQmYSwcGtV
	{
		// Token: 0x06000307 RID: 775 RVA: 0x00003F26 File Offset: 0x00002126
		protected override void yRmkMAxGIOJeXQKvneVcaqCRKUbv()
		{
			this.wwrUuWUkuFkFsKQSpOPgFqpwtlbr = null;
			this.OcVUJPuFYTwXmaBDcOigUaEbXhsi = default(dnlnIQjvgfrDMLHOyYCtQYJiWjaO);
			this.fxiNCQSNLTvMXAnhHpTPzBbybAUu = 0.0;
		}

		// Token: 0x040004C2 RID: 1218
		public dgXzEpWBmtAwcdmCeKrmlItfBabv wwrUuWUkuFkFsKQSpOPgFqpwtlbr;

		// Token: 0x040004C3 RID: 1219
		public dnlnIQjvgfrDMLHOyYCtQYJiWjaO OcVUJPuFYTwXmaBDcOigUaEbXhsi;

		// Token: 0x040004C4 RID: 1220
		public double fxiNCQSNLTvMXAnhHpTPzBbybAUu;
	}

	// Token: 0x02000059 RID: 89
	private sealed class FJdhvqJEOLMzYvfEdObgVFlfgqcv : RfmlGNfEpuhBzkeUdKctPFuMmuKL.akgovnegzhnedRKQBdNQmYSwcGtV
	{
		// Token: 0x06000309 RID: 777 RVA: 0x00003F52 File Offset: 0x00002152
		protected override void yRmkMAxGIOJeXQKvneVcaqCRKUbv()
		{
			this.wwrUuWUkuFkFsKQSpOPgFqpwtlbr = null;
			this.KbYdIAImdrNaZpgFRqVVjYbiibTn = default(CVOkSQrlWinPnGGnfRoOpwdBZJbj);
		}

		// Token: 0x040004C5 RID: 1221
		public dgXzEpWBmtAwcdmCeKrmlItfBabv wwrUuWUkuFkFsKQSpOPgFqpwtlbr;

		// Token: 0x040004C6 RID: 1222
		public CVOkSQrlWinPnGGnfRoOpwdBZJbj KbYdIAImdrNaZpgFRqVVjYbiibTn;
	}

	// Token: 0x0200005A RID: 90
	[CompilerGenerated]
	[Serializable]
	private sealed class jwzEZsiaWQkiyTDrvOpCcqZyntQrA
	{
		// Token: 0x0600030D RID: 781 RVA: 0x00003F73 File Offset: 0x00002173
		internal RfmlGNfEpuhBzkeUdKctPFuMmuKL.UyaalslIbbJqQQEoHgLxbOHunegi yVFBNmQfepujZOpaCGaUlbIVwAGn()
		{
			return new RfmlGNfEpuhBzkeUdKctPFuMmuKL.UyaalslIbbJqQQEoHgLxbOHunegi();
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00003F7A File Offset: 0x0000217A
		internal RfmlGNfEpuhBzkeUdKctPFuMmuKL.FJdhvqJEOLMzYvfEdObgVFlfgqcv sRyUVZjUpwfCjJxcRcNswqqJgVMc()
		{
			return new RfmlGNfEpuhBzkeUdKctPFuMmuKL.FJdhvqJEOLMzYvfEdObgVFlfgqcv();
		}

		// Token: 0x040004C7 RID: 1223
		public static readonly RfmlGNfEpuhBzkeUdKctPFuMmuKL.jwzEZsiaWQkiyTDrvOpCcqZyntQrA <>9 = new RfmlGNfEpuhBzkeUdKctPFuMmuKL.jwzEZsiaWQkiyTDrvOpCcqZyntQrA();

		// Token: 0x040004C8 RID: 1224
		public static Func<RfmlGNfEpuhBzkeUdKctPFuMmuKL.UyaalslIbbJqQQEoHgLxbOHunegi> <>9__19_0;

		// Token: 0x040004C9 RID: 1225
		public static Func<RfmlGNfEpuhBzkeUdKctPFuMmuKL.FJdhvqJEOLMzYvfEdObgVFlfgqcv> <>9__19_1;
	}
}
