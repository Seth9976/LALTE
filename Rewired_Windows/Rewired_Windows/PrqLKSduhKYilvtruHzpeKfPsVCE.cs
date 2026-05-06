using System;
using System.Runtime.CompilerServices;
using Rewired;
using Rewired.Config;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using Rewired.Utils.Classes.Utility;
using UnityEngine;

// Token: 0x02000299 RID: 665
internal class PrqLKSduhKYilvtruHzpeKfPsVCE : LBOqVPtdvKGzOQZmURMlScsmoYkm
{
	// Token: 0x17000316 RID: 790
	// (get) Token: 0x060013B2 RID: 5042 RVA: 0x0000C951 File Offset: 0x0000AB51
	public float[] fMhqucJRJNsUdAJvmXXypyMclolM
	{
		get
		{
			return (this.CGSfcThUjAkZtfQNglqZXYZeqENQ as PrqLKSduhKYilvtruHzpeKfPsVCE.YypfyEotlktJvhPkzAMOgxXnVLGz).fMhqucJRJNsUdAJvmXXypyMclolM;
		}
	}

	// Token: 0x17000317 RID: 791
	// (get) Token: 0x060013B3 RID: 5043 RVA: 0x0000C963 File Offset: 0x0000AB63
	public RingBuffer<PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA> ZCdIbtzJnETHcTQNFkISScjOvOYs
	{
		get
		{
			return (this.CGSfcThUjAkZtfQNglqZXYZeqENQ as PrqLKSduhKYilvtruHzpeKfPsVCE.YypfyEotlktJvhPkzAMOgxXnVLGz).ZCdIbtzJnETHcTQNFkISScjOvOYs;
		}
	}

	// Token: 0x060013B4 RID: 5044 RVA: 0x000382DC File Offset: 0x000364DC
	public PrqLKSduhKYilvtruHzpeKfPsVCE(UpdateLoopSetting A_1, byte A_2, naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo A_3, int A_4, int A_5, Action<byte[], float[]> A_6, Func<float> A_7)
		: base(new PrqLKSduhKYilvtruHzpeKfPsVCE.YypfyEotlktJvhPkzAMOgxXnVLGz(A_1, A_4, A_5), A_2, A_3)
	{
		this.bRrzkwUKhXhamKOpqvXgwFHbhymT = A_4;
		this.OUBnwJWIPAHjUKGidDzUhofFmHkA = A_6;
		this.DfpjFtcSKwjZNvBjOdCXGcVBbjwl = A_7;
		this.osedrMUgTanBXqpvWvEpihoGGjRbA = ((A_3.bitSize > 0) ? ((A_3.bitSize + 8 - 1) / 8) : 0);
		this.gAKLmsWgkGjvdaPIOHxyQFBtqjUfA = A_3.dataIndex;
		this.haAfRbDTVOroiiLICqIwfeqrzgbuA = new byte[this.osedrMUgTanBXqpvWvEpihoGGjRbA];
		this.PZbQeZoqUeFRkTWzaXRvDzDMFIJg = new float[A_4];
		this.KOUsxqLxeYqdMWjLXdnXdSFoIupsA = new float[A_4];
	}

	// Token: 0x060013B5 RID: 5045 RVA: 0x00038368 File Offset: 0x00036568
	public override void CwNzGKiwukgOrPrCcBDTwrHkfBDu(NativeBuffer A_1, double A_2)
	{
		if (A_1 == null)
		{
			return;
		}
		if (A_1[0] != this.nXynQIDCaHMmMEWiqJMjoCjZMPug)
		{
			return;
		}
		this.fxiNCQSNLTvMXAnhHpTPzBbybAUu = A_2;
		for (int i = 0; i < this.osedrMUgTanBXqpvWvEpihoGGjRbA; i++)
		{
			this.haAfRbDTVOroiiLICqIwfeqrzgbuA[i] = A_1[this.gAKLmsWgkGjvdaPIOHxyQFBtqjUfA + i];
		}
		if (this.OUBnwJWIPAHjUKGidDzUhofFmHkA != null)
		{
			this.OUBnwJWIPAHjUKGidDzUhofFmHkA.Invoke(this.haAfRbDTVOroiiLICqIwfeqrzgbuA, this.PZbQeZoqUeFRkTWzaXRvDzDMFIJg);
		}
		float num = ((this.DfpjFtcSKwjZNvBjOdCXGcVBbjwl != null) ? this.DfpjFtcSKwjZNvBjOdCXGcVBbjwl.Invoke() : 0f);
		(this.CGSfcThUjAkZtfQNglqZXYZeqENQ as PrqLKSduhKYilvtruHzpeKfPsVCE.YypfyEotlktJvhPkzAMOgxXnVLGz).VOpAWEpYchWYIjgTOEQNHCUYmEyu(this.PZbQeZoqUeFRkTWzaXRvDzDMFIJg, num);
		for (int j = 0; j < this.bRrzkwUKhXhamKOpqvXgwFHbhymT; j++)
		{
			this.KOUsxqLxeYqdMWjLXdnXdSFoIupsA[j] = this.PZbQeZoqUeFRkTWzaXRvDzDMFIJg[j];
		}
	}

	// Token: 0x060013B6 RID: 5046 RVA: 0x0003842C File Offset: 0x0003662C
	public void nIPQuabhBrDrEpulmatYBxYMSVHjA(float[] A_1, double A_2)
	{
		this.fxiNCQSNLTvMXAnhHpTPzBbybAUu = A_2;
		float num = ((this.DfpjFtcSKwjZNvBjOdCXGcVBbjwl != null) ? this.DfpjFtcSKwjZNvBjOdCXGcVBbjwl.Invoke() : 0f);
		for (int i = 0; i < this.bRrzkwUKhXhamKOpqvXgwFHbhymT; i++)
		{
			this.PZbQeZoqUeFRkTWzaXRvDzDMFIJg[i] = A_1[i];
		}
		(this.CGSfcThUjAkZtfQNglqZXYZeqENQ as PrqLKSduhKYilvtruHzpeKfPsVCE.YypfyEotlktJvhPkzAMOgxXnVLGz).VOpAWEpYchWYIjgTOEQNHCUYmEyu(this.PZbQeZoqUeFRkTWzaXRvDzDMFIJg, num);
		for (int j = 0; j < this.bRrzkwUKhXhamKOpqvXgwFHbhymT; j++)
		{
			this.KOUsxqLxeYqdMWjLXdnXdSFoIupsA[j] = this.PZbQeZoqUeFRkTWzaXRvDzDMFIJg[j];
		}
	}

	// Token: 0x04002C8C RID: 11404
	public double fxiNCQSNLTvMXAnhHpTPzBbybAUu;

	// Token: 0x04002C8D RID: 11405
	public readonly float[] KOUsxqLxeYqdMWjLXdnXdSFoIupsA;

	// Token: 0x04002C8E RID: 11406
	public readonly int bRrzkwUKhXhamKOpqvXgwFHbhymT;

	// Token: 0x04002C8F RID: 11407
	private readonly byte[] haAfRbDTVOroiiLICqIwfeqrzgbuA;

	// Token: 0x04002C90 RID: 11408
	private readonly float[] PZbQeZoqUeFRkTWzaXRvDzDMFIJg;

	// Token: 0x04002C91 RID: 11409
	private readonly int osedrMUgTanBXqpvWvEpihoGGjRbA;

	// Token: 0x04002C92 RID: 11410
	private readonly int gAKLmsWgkGjvdaPIOHxyQFBtqjUfA;

	// Token: 0x04002C93 RID: 11411
	private readonly Action<byte[], float[]> OUBnwJWIPAHjUKGidDzUhofFmHkA;

	// Token: 0x04002C94 RID: 11412
	private readonly Func<float> DfpjFtcSKwjZNvBjOdCXGcVBbjwl;

	// Token: 0x0200029A RID: 666
	internal class YypfyEotlktJvhPkzAMOgxXnVLGz : LBOqVPtdvKGzOQZmURMlScsmoYkm.HSDqRKCHcSHLIJkmKsjDLebUkJPsA
	{
		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060013B7 RID: 5047 RVA: 0x0000C975 File Offset: 0x0000AB75
		public float[] fMhqucJRJNsUdAJvmXXypyMclolM
		{
			get
			{
				return (this.gHvqZIetRMnMXlDDLgSYcLOtlYqp as PrqLKSduhKYilvtruHzpeKfPsVCE.vxEeyqzjKepjREQZlAsLUkfDttNX).fMhqucJRJNsUdAJvmXXypyMclolM;
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060013B8 RID: 5048 RVA: 0x0000C987 File Offset: 0x0000AB87
		public RingBuffer<PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA> ZCdIbtzJnETHcTQNFkISScjOvOYs
		{
			get
			{
				return (this.gHvqZIetRMnMXlDDLgSYcLOtlYqp as PrqLKSduhKYilvtruHzpeKfPsVCE.vxEeyqzjKepjREQZlAsLUkfDttNX).ZCdIbtzJnETHcTQNFkISScjOvOYs;
			}
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x0000C999 File Offset: 0x0000AB99
		public YypfyEotlktJvhPkzAMOgxXnVLGz(UpdateLoopSetting A_1, int A_2, int A_3)
		{
			this.bRrzkwUKhXhamKOpqvXgwFHbhymT = A_2;
			this.JdWpHZYZlcZyhBSiESrnVHADtUiG = A_3;
			base.BBxBZofPZQyRnoisgTCyXNNVIzjBA(A_1, new Func<UpdateLoopType, LBOqVPtdvKGzOQZmURMlScsmoYkm.ilCdSqziAYXHwzShJPXEDeSTwGwU>(this.cRltWwEPufrvQXRaBCGlSlCFjUMN));
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x0000C9C2 File Offset: 0x0000ABC2
		public override void LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(UpdateLoopType A_1)
		{
			base.LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(A_1);
			(this.gHvqZIetRMnMXlDDLgSYcLOtlYqp as PrqLKSduhKYilvtruHzpeKfPsVCE.vxEeyqzjKepjREQZlAsLUkfDttNX).LJSeGEHKcCCCHrhWyKeIaqGIuFSmA();
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x000384B0 File Offset: 0x000366B0
		public void VOpAWEpYchWYIjgTOEQNHCUYmEyu(float[] A_1, float A_2)
		{
			for (int i = 0; i < this.rHSroKgZXYclWmVyRsRFKeNwCapH.Length; i++)
			{
				(this.rHSroKgZXYclWmVyRsRFKeNwCapH[i] as PrqLKSduhKYilvtruHzpeKfPsVCE.vxEeyqzjKepjREQZlAsLUkfDttNX).CwNzGKiwukgOrPrCcBDTwrHkfBDu(A_1, A_2);
			}
		}

		// Token: 0x060013BC RID: 5052 RVA: 0x0000C9DB File Offset: 0x0000ABDB
		private LBOqVPtdvKGzOQZmURMlScsmoYkm.ilCdSqziAYXHwzShJPXEDeSTwGwU cRltWwEPufrvQXRaBCGlSlCFjUMN(UpdateLoopType A_1)
		{
			return new PrqLKSduhKYilvtruHzpeKfPsVCE.vxEeyqzjKepjREQZlAsLUkfDttNX(A_1, this.bRrzkwUKhXhamKOpqvXgwFHbhymT, this.JdWpHZYZlcZyhBSiESrnVHADtUiG);
		}

		// Token: 0x04002C95 RID: 11413
		private int bRrzkwUKhXhamKOpqvXgwFHbhymT;

		// Token: 0x04002C96 RID: 11414
		private int JdWpHZYZlcZyhBSiESrnVHADtUiG;
	}

	// Token: 0x0200029B RID: 667
	internal class vxEeyqzjKepjREQZlAsLUkfDttNX : LBOqVPtdvKGzOQZmURMlScsmoYkm.ilCdSqziAYXHwzShJPXEDeSTwGwU
	{
		// Token: 0x060013BD RID: 5053 RVA: 0x000384E4 File Offset: 0x000366E4
		public vxEeyqzjKepjREQZlAsLUkfDttNX(UpdateLoopType A_1, int A_2, int A_3)
			: base(A_1)
		{
			this.fMhqucJRJNsUdAJvmXXypyMclolM = new float[A_2];
			this.WENATPRnhqAuBxCtFsXdkIhBvjZl = new float[A_2];
			this.ZCdIbtzJnETHcTQNFkISScjOvOYs = new RingBuffer<PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA>(A_3);
			this.ncnWiEhFTRBGBwcuDoTZGvtBElfE = new RingBuffer<PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA>(A_3);
			this.liZqVSGrZQuSElmpnimYQzgWMDZx = new ObjectPool<PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA>(A_3, new Func<PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA>(PrqLKSduhKYilvtruHzpeKfPsVCE.vxEeyqzjKepjREQZlAsLUkfDttNX.uRYjUtIrdZpEJdevUZxJnjazUeTv.<>9.stRDiZMVfICbBeudUUbEVQtGNscvA), null);
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x00038554 File Offset: 0x00036754
		public void LJSeGEHKcCCCHrhWyKeIaqGIuFSmA()
		{
			for (int i = 0; i < this.WENATPRnhqAuBxCtFsXdkIhBvjZl.Length; i++)
			{
				this.fMhqucJRJNsUdAJvmXXypyMclolM[i] = this.WENATPRnhqAuBxCtFsXdkIhBvjZl[i];
				this.WENATPRnhqAuBxCtFsXdkIhBvjZl[i] = 0f;
			}
			CollectionTools.Clear<PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA>(this.liZqVSGrZQuSElmpnimYQzgWMDZx, this.ZCdIbtzJnETHcTQNFkISScjOvOYs);
			int count = this.ncnWiEhFTRBGBwcuDoTZGvtBElfE.Count;
			for (int j = 0; j < count; j++)
			{
				PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA veIDguvhVZawOKGvsEQTjylTXHjfA = this.liZqVSGrZQuSElmpnimYQzgWMDZx.Get();
				veIDguvhVZawOKGvsEQTjylTXHjfA.GHpuuGISMHESeUDEkjgsCqmQSWwHA(this.ncnWiEhFTRBGBwcuDoTZGvtBElfE[j]);
				bool flag;
				CollectionTools.Enqueue<PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA>(this.liZqVSGrZQuSElmpnimYQzgWMDZx, this.ZCdIbtzJnETHcTQNFkISScjOvOYs, veIDguvhVZawOKGvsEQTjylTXHjfA, out flag);
			}
			CollectionTools.Clear<PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA>(this.liZqVSGrZQuSElmpnimYQzgWMDZx, this.ncnWiEhFTRBGBwcuDoTZGvtBElfE);
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x00038600 File Offset: 0x00036800
		public void CwNzGKiwukgOrPrCcBDTwrHkfBDu(float[] A_1, float A_2)
		{
			for (int i = 0; i < this.WENATPRnhqAuBxCtFsXdkIhBvjZl.Length; i++)
			{
				this.WENATPRnhqAuBxCtFsXdkIhBvjZl[i] += A_1[i];
			}
			PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA veIDguvhVZawOKGvsEQTjylTXHjfA = this.liZqVSGrZQuSElmpnimYQzgWMDZx.Get();
			veIDguvhVZawOKGvsEQTjylTXHjfA.axwYOWvrJIKuWrAclhSbZIxoLtoJ(A_1, A_2);
			bool flag;
			CollectionTools.Enqueue<PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA>(this.liZqVSGrZQuSElmpnimYQzgWMDZx, this.ncnWiEhFTRBGBwcuDoTZGvtBElfE, veIDguvhVZawOKGvsEQTjylTXHjfA, out flag);
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x0000C9EF File Offset: 0x0000ABEF
		public override void TwWNlkfsBCbIPENOkwUuUfiAogeL()
		{
			Array.Clear(this.fMhqucJRJNsUdAJvmXXypyMclolM, 0, this.fMhqucJRJNsUdAJvmXXypyMclolM.Length);
			CollectionTools.Clear<PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA>(this.liZqVSGrZQuSElmpnimYQzgWMDZx, this.ncnWiEhFTRBGBwcuDoTZGvtBElfE);
			CollectionTools.Clear<PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA>(this.liZqVSGrZQuSElmpnimYQzgWMDZx, this.ZCdIbtzJnETHcTQNFkISScjOvOYs);
		}

		// Token: 0x04002C97 RID: 11415
		private float[] WENATPRnhqAuBxCtFsXdkIhBvjZl;

		// Token: 0x04002C98 RID: 11416
		public float[] fMhqucJRJNsUdAJvmXXypyMclolM;

		// Token: 0x04002C99 RID: 11417
		public RingBuffer<PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA> ZCdIbtzJnETHcTQNFkISScjOvOYs;

		// Token: 0x04002C9A RID: 11418
		private RingBuffer<PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA> ncnWiEhFTRBGBwcuDoTZGvtBElfE;

		// Token: 0x04002C9B RID: 11419
		private ObjectPool<PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA> liZqVSGrZQuSElmpnimYQzgWMDZx;

		// Token: 0x0200029C RID: 668
		[CompilerGenerated]
		[Serializable]
		private sealed class uRYjUtIrdZpEJdevUZxJnjazUeTv
		{
			// Token: 0x060013C3 RID: 5059 RVA: 0x0000CA33 File Offset: 0x0000AC33
			internal PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA stRDiZMVfICbBeudUUbEVQtGNscvA()
			{
				return new PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA();
			}

			// Token: 0x04002C9C RID: 11420
			public static readonly PrqLKSduhKYilvtruHzpeKfPsVCE.vxEeyqzjKepjREQZlAsLUkfDttNX.uRYjUtIrdZpEJdevUZxJnjazUeTv <>9 = new PrqLKSduhKYilvtruHzpeKfPsVCE.vxEeyqzjKepjREQZlAsLUkfDttNX.uRYjUtIrdZpEJdevUZxJnjazUeTv();

			// Token: 0x04002C9D RID: 11421
			public static Func<PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA> <>9__5_0;
		}
	}

	// Token: 0x0200029D RID: 669
	public class VeIDguvhVZawOKGvsEQTjylTXHjfA
	{
		// Token: 0x060013C4 RID: 5060 RVA: 0x00002746 File Offset: 0x00000946
		public VeIDguvhVZawOKGvsEQTjylTXHjfA()
		{
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x0000CA3A File Offset: 0x0000AC3A
		public VeIDguvhVZawOKGvsEQTjylTXHjfA(float[] A_1, float A_2)
		{
			this.axwYOWvrJIKuWrAclhSbZIxoLtoJ(A_1, A_2);
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x0003865C File Offset: 0x0003685C
		public void axwYOWvrJIKuWrAclhSbZIxoLtoJ(float[] A_1, float A_2)
		{
			int num = MathTools.Min(A_1.Length, 3);
			for (int i = 0; i < num; i++)
			{
				this.fMhqucJRJNsUdAJvmXXypyMclolM[i] = A_1[i];
			}
			this.QXetGkJcnkyIMhFJMPOguDoEhIEKA = A_2;
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x0000CA4A File Offset: 0x0000AC4A
		public void GHpuuGISMHESeUDEkjgsCqmQSWwHA(PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA A_1)
		{
			this.fMhqucJRJNsUdAJvmXXypyMclolM = A_1.fMhqucJRJNsUdAJvmXXypyMclolM;
			this.QXetGkJcnkyIMhFJMPOguDoEhIEKA = A_1.QXetGkJcnkyIMhFJMPOguDoEhIEKA;
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x0000CA4A File Offset: 0x0000AC4A
		public void axwYOWvrJIKuWrAclhSbZIxoLtoJ(PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA A_1)
		{
			this.fMhqucJRJNsUdAJvmXXypyMclolM = A_1.fMhqucJRJNsUdAJvmXXypyMclolM;
			this.QXetGkJcnkyIMhFJMPOguDoEhIEKA = A_1.QXetGkJcnkyIMhFJMPOguDoEhIEKA;
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x0000CA64 File Offset: 0x0000AC64
		public bool yWYtDZhABSkYOjJVZboiuvlmCIkG(PrqLKSduhKYilvtruHzpeKfPsVCE.VeIDguvhVZawOKGvsEQTjylTXHjfA A_1)
		{
			return this.QXetGkJcnkyIMhFJMPOguDoEhIEKA == A_1.QXetGkJcnkyIMhFJMPOguDoEhIEKA && this.fMhqucJRJNsUdAJvmXXypyMclolM == A_1.fMhqucJRJNsUdAJvmXXypyMclolM;
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x0000CA87 File Offset: 0x0000AC87
		public void yRmkMAxGIOJeXQKvneVcaqCRKUbv()
		{
			this.fMhqucJRJNsUdAJvmXXypyMclolM.x = 0f;
			this.fMhqucJRJNsUdAJvmXXypyMclolM.y = 0f;
			this.fMhqucJRJNsUdAJvmXXypyMclolM.z = 0f;
			this.QXetGkJcnkyIMhFJMPOguDoEhIEKA = 0f;
		}

		// Token: 0x04002C9E RID: 11422
		public Vector3 fMhqucJRJNsUdAJvmXXypyMclolM;

		// Token: 0x04002C9F RID: 11423
		public float QXetGkJcnkyIMhFJMPOguDoEhIEKA;
	}
}
