using System;
using System.Runtime.CompilerServices;
using Rewired;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using Rewired.Utils.Classes.Utility;

// Token: 0x020002A7 RID: 679
internal class liTsYutoFOvrpNKmHVndAdhSDnQZ : naSilbgWWWNxaYcuzKEMBztgnQAf
{
	// Token: 0x06001403 RID: 5123 RVA: 0x00038F50 File Offset: 0x00037150
	public liTsYutoFOvrpNKmHVndAdhSDnQZ(byte A_1, liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchpadInfo A_2, naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo A_3, int A_4, Action<NativeBuffer, liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchData[]> A_5)
		: base(A_1, A_3)
	{
		this.LlSCHmHVBzuvOZAAwNlvHvTIjWlf = A_2;
		this.OUBnwJWIPAHjUKGidDzUhofFmHkA = A_5;
		this.pemUimeZGfwkWERxCXreEkhXnrMD = new RingBuffer<liTsYutoFOvrpNKmHVndAdhSDnQZ.OkjYEGTbMvZmVGapYKEXYevFlgeb>(A_4);
		this.eoJPqQPTcHUvkOGOpfZiMaHxKmbP = new liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchData[A_2.maxTouches];
		this.YvDDONNkSwUpVINRGYwGOQghIGOb = new liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchData[A_2.maxTouches];
		for (int i = 0; i < this.YvDDONNkSwUpVINRGYwGOQghIGOb.Length; i++)
		{
			this.YvDDONNkSwUpVINRGYwGOQghIGOb[i].Clear();
		}
		this.TMkLFGIxykGRjQAeFtoywyeYHTBV = new ObjectPool<liTsYutoFOvrpNKmHVndAdhSDnQZ.OkjYEGTbMvZmVGapYKEXYevFlgeb>(A_4, new Func<liTsYutoFOvrpNKmHVndAdhSDnQZ.OkjYEGTbMvZmVGapYKEXYevFlgeb>(this.CKcRvHWgVThgIhecYeQABplvILes), null);
	}

	// Token: 0x06001404 RID: 5124 RVA: 0x00038FE4 File Offset: 0x000371E4
	public override void CwNzGKiwukgOrPrCcBDTwrHkfBDu(NativeBuffer A_1, double A_2)
	{
		if (this.OUBnwJWIPAHjUKGidDzUhofFmHkA == null)
		{
			return;
		}
		this.OUBnwJWIPAHjUKGidDzUhofFmHkA.Invoke(A_1, this.eoJPqQPTcHUvkOGOpfZiMaHxKmbP);
		RingBuffer<liTsYutoFOvrpNKmHVndAdhSDnQZ.OkjYEGTbMvZmVGapYKEXYevFlgeb> ringBuffer = this.pemUimeZGfwkWERxCXreEkhXnrMD;
		lock (ringBuffer)
		{
			liTsYutoFOvrpNKmHVndAdhSDnQZ.OkjYEGTbMvZmVGapYKEXYevFlgeb okjYEGTbMvZmVGapYKEXYevFlgeb = this.TMkLFGIxykGRjQAeFtoywyeYHTBV.Get();
			for (int i = 0; i < this.LlSCHmHVBzuvOZAAwNlvHvTIjWlf.maxTouches; i++)
			{
				okjYEGTbMvZmVGapYKEXYevFlgeb.ZCdIbtzJnETHcTQNFkISScjOvOYs[i] = this.eoJPqQPTcHUvkOGOpfZiMaHxKmbP[i];
			}
			bool flag;
			CollectionTools.Enqueue<liTsYutoFOvrpNKmHVndAdhSDnQZ.OkjYEGTbMvZmVGapYKEXYevFlgeb>(this.TMkLFGIxykGRjQAeFtoywyeYHTBV, this.pemUimeZGfwkWERxCXreEkhXnrMD, okjYEGTbMvZmVGapYKEXYevFlgeb, out flag);
		}
		this.lRuErOtDqHdOWWgcGADdFVvTBCyNA();
	}

	// Token: 0x06001405 RID: 5125 RVA: 0x00039088 File Offset: 0x00037288
	public void lRuErOtDqHdOWWgcGADdFVvTBCyNA()
	{
		for (int i = 0; i < this.YvDDONNkSwUpVINRGYwGOQghIGOb.Length; i++)
		{
			this.YvDDONNkSwUpVINRGYwGOQghIGOb[i].Clear();
		}
		RingBuffer<liTsYutoFOvrpNKmHVndAdhSDnQZ.OkjYEGTbMvZmVGapYKEXYevFlgeb> ringBuffer = this.pemUimeZGfwkWERxCXreEkhXnrMD;
		lock (ringBuffer)
		{
			int j = this.pemUimeZGfwkWERxCXreEkhXnrMD.Count;
			while (j > 0)
			{
				liTsYutoFOvrpNKmHVndAdhSDnQZ.OkjYEGTbMvZmVGapYKEXYevFlgeb okjYEGTbMvZmVGapYKEXYevFlgeb = this.pemUimeZGfwkWERxCXreEkhXnrMD.Dequeue();
				j--;
				for (int k = 0; k < okjYEGTbMvZmVGapYKEXYevFlgeb.ZCdIbtzJnETHcTQNFkISScjOvOYs.Length; k++)
				{
					this.LlSCHmHVBzuvOZAAwNlvHvTIjWlf.CalculateTouch(ref okjYEGTbMvZmVGapYKEXYevFlgeb.ZCdIbtzJnETHcTQNFkISScjOvOYs[k]);
					this.YvDDONNkSwUpVINRGYwGOQghIGOb[k] = okjYEGTbMvZmVGapYKEXYevFlgeb.ZCdIbtzJnETHcTQNFkISScjOvOYs[k];
				}
				this.TMkLFGIxykGRjQAeFtoywyeYHTBV.Return(okjYEGTbMvZmVGapYKEXYevFlgeb);
			}
		}
	}

	// Token: 0x06001406 RID: 5126 RVA: 0x00039158 File Offset: 0x00037358
	public bool IUIHgTMjTCuvXqNhHFPvKAcxCcEaA(int A_1)
	{
		for (int i = 0; i < this.YvDDONNkSwUpVINRGYwGOQghIGOb.Length; i++)
		{
			if (this.YvDDONNkSwUpVINRGYwGOQghIGOb[i].isTouching && this.YvDDONNkSwUpVINRGYwGOQghIGOb[i].touchId == A_1)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001407 RID: 5127 RVA: 0x0000CD6A File Offset: 0x0000AF6A
	[CompilerGenerated]
	private liTsYutoFOvrpNKmHVndAdhSDnQZ.OkjYEGTbMvZmVGapYKEXYevFlgeb CKcRvHWgVThgIhecYeQABplvILes()
	{
		return new liTsYutoFOvrpNKmHVndAdhSDnQZ.OkjYEGTbMvZmVGapYKEXYevFlgeb(this.LlSCHmHVBzuvOZAAwNlvHvTIjWlf.maxTouches);
	}

	// Token: 0x04002CC9 RID: 11465
	private liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchpadInfo LlSCHmHVBzuvOZAAwNlvHvTIjWlf;

	// Token: 0x04002CCA RID: 11466
	private RingBuffer<liTsYutoFOvrpNKmHVndAdhSDnQZ.OkjYEGTbMvZmVGapYKEXYevFlgeb> pemUimeZGfwkWERxCXreEkhXnrMD;

	// Token: 0x04002CCB RID: 11467
	private liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchData[] eoJPqQPTcHUvkOGOpfZiMaHxKmbP;

	// Token: 0x04002CCC RID: 11468
	private Action<NativeBuffer, liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchData[]> OUBnwJWIPAHjUKGidDzUhofFmHkA;

	// Token: 0x04002CCD RID: 11469
	public liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchData[] YvDDONNkSwUpVINRGYwGOQghIGOb;

	// Token: 0x04002CCE RID: 11470
	private ObjectPool<liTsYutoFOvrpNKmHVndAdhSDnQZ.OkjYEGTbMvZmVGapYKEXYevFlgeb> TMkLFGIxykGRjQAeFtoywyeYHTBV;

	// Token: 0x020002A8 RID: 680
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal class TouchpadInfo
	{
		// Token: 0x06001408 RID: 5128 RVA: 0x0000CD7C File Offset: 0x0000AF7C
		public TouchpadInfo(int A_1, int A_2, int A_3, int A_4, int A_5, bool A_6, bool A_7)
		{
			this.maxTouches = A_1;
			this.minX = A_2;
			this.maxX = A_3;
			this.minY = A_4;
			this.maxY = A_5;
			this.invertY = A_6;
			this.reverseY = A_7;
		}

		// Token: 0x06001409 RID: 5129 RVA: 0x000391A4 File Offset: 0x000373A4
		public void CalculateTouch(ref liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchData data)
		{
			int num = (this.reverseY ? (this.maxY - data.positionRawY) : data.positionRawY);
			data.positionX = MathTools.ValueInNewRange((float)data.positionRawX, (float)this.minX, (float)this.maxX, 0f, 1f);
			data.positionY = MathTools.ValueInNewRange((float)num, (float)this.minY, (float)this.maxY, 0f, 1f);
			data.positionAbsX = data.positionRawX;
			data.positionAbsY = num;
			if (data.positionAbsX > this.maxX)
			{
				data.positionAbsX = this.maxX;
			}
			if (data.positionAbsY > this.maxY)
			{
				data.positionAbsY = this.maxY;
			}
			if (data.positionAbsX < this.minX)
			{
				data.positionAbsX = this.minX;
			}
			if (data.positionAbsY < this.minY)
			{
				data.positionAbsY = this.minY;
			}
			if (this.invertY)
			{
				data.positionY *= -1f;
				data.positionAbsY *= -1;
			}
		}

		// Token: 0x04002CCF RID: 11471
		public int maxTouches;

		// Token: 0x04002CD0 RID: 11472
		public int minX;

		// Token: 0x04002CD1 RID: 11473
		public int maxX;

		// Token: 0x04002CD2 RID: 11474
		public int minY;

		// Token: 0x04002CD3 RID: 11475
		public int maxY;

		// Token: 0x04002CD4 RID: 11476
		public bool invertY;

		// Token: 0x04002CD5 RID: 11477
		public bool reverseY;
	}

	// Token: 0x020002A9 RID: 681
	private class OkjYEGTbMvZmVGapYKEXYevFlgeb
	{
		// Token: 0x0600140A RID: 5130 RVA: 0x0000CDB9 File Offset: 0x0000AFB9
		public OkjYEGTbMvZmVGapYKEXYevFlgeb(int A_1)
		{
			this.ZCdIbtzJnETHcTQNFkISScjOvOYs = new liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchData[A_1];
		}

		// Token: 0x04002CD6 RID: 11478
		public readonly liTsYutoFOvrpNKmHVndAdhSDnQZ.TouchData[] ZCdIbtzJnETHcTQNFkISScjOvOYs;
	}

	// Token: 0x020002AA RID: 682
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal struct TouchData
	{
		// Token: 0x0600140B RID: 5131 RVA: 0x000392BC File Offset: 0x000374BC
		public void Clear()
		{
			this.touchId = -1;
			this.timeStamp = 0f;
			this.isTouching = false;
			this.positionRawX = 0;
			this.positionRawY = 0;
			this.positionX = 0f;
			this.positionY = 0f;
			this.positionAbsX = 0;
			this.positionAbsY = 0;
		}

		// Token: 0x04002CD7 RID: 11479
		public int touchId;

		// Token: 0x04002CD8 RID: 11480
		public float timeStamp;

		// Token: 0x04002CD9 RID: 11481
		public bool isTouching;

		// Token: 0x04002CDA RID: 11482
		public int positionRawX;

		// Token: 0x04002CDB RID: 11483
		public int positionRawY;

		// Token: 0x04002CDC RID: 11484
		public float positionX;

		// Token: 0x04002CDD RID: 11485
		public float positionY;

		// Token: 0x04002CDE RID: 11486
		public int positionAbsX;

		// Token: 0x04002CDF RID: 11487
		public int positionAbsY;
	}
}
