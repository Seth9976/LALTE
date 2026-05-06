using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

// Token: 0x02000092 RID: 146
[DefaultMember("Item")]
internal class URDNfCeHSQUHgddfuGPmNbHCHhtB<\u0001> : XnsbQDFFZbpeyGGggfiEipmPEakNA, IEnumerable<\u0001>, brdMZIkLgqroEAmFCjvANlpjTiNb<\u0001>, FCFFSYHQmfFFNzcppFiTvZKcbZYGA<\u0001>, ICollection<\u0001>, IEnumerable where \u0001 : ZniMWzZBWShxcKbERAWwRovlkITb
{
	// Token: 0x060004ED RID: 1261 RVA: 0x00004EE4 File Offset: 0x000030E4
	public URDNfCeHSQUHgddfuGPmNbHCHhtB(VWSvRBVETBFChcyYTqAmsBipQVtr A_1, Func<IntPtr, uint> A_2, Func<IntPtr, uint, \u0001> A_3)
		: base(A_1)
	{
		this.mfvjfDHWeuPzvRtCipkAcZnwsKjO = A_2;
		this.HmEPiSbfFLVuoSnTosOjTltwJFWX = A_3;
	}

	// Token: 0x060004EE RID: 1262 RVA: 0x0001EB0C File Offset: 0x0001CD0C
	public int JjiPoMMoHdJlaTXIWDNnGddsKSiT(\u0001 A_1)
	{
		int count = this.Count;
		for (int i = 0; i < count; i++)
		{
			\u0001 u = this.get_Item(i);
			bool flag = EqualityComparer<\u0001>.Default.Equals(u, A_1);
			u.GoEtwSwqvLfbMLPnJNtuwbpkDMmbA();
			if (flag)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x060004EF RID: 1263 RVA: 0x00004EFB File Offset: 0x000030FB
	public void Add(\u0001 item)
	{
		throw new NotImplementedException("Collection is read-only!");
	}

	// Token: 0x060004F0 RID: 1264 RVA: 0x00004EFB File Offset: 0x000030FB
	public void Clear()
	{
		throw new NotImplementedException("Collection is read-only!");
	}

	// Token: 0x060004F1 RID: 1265 RVA: 0x00004F07 File Offset: 0x00003107
	public bool Contains(\u0001 item)
	{
		return this.JjiPoMMoHdJlaTXIWDNnGddsKSiT(item) >= 0;
	}

	// Token: 0x060004F2 RID: 1266 RVA: 0x0001EB54 File Offset: 0x0001CD54
	public void CopyTo(\u0001[] array, int arrayIndex)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (arrayIndex < 0 || arrayIndex >= array.Length)
		{
			throw new ArgumentOutOfRangeException("arrayIndex");
		}
		int count = this.Count;
		for (int i = 0; i < count; i++)
		{
			array[i + arrayIndex] = this.get_Item(i);
		}
	}

	// Token: 0x170000B8 RID: 184
	// (get) Token: 0x060004F3 RID: 1267 RVA: 0x00004F16 File Offset: 0x00003116
	public int Count
	{
		get
		{
			if (!this.RCJjlhBJSrRhnBXJcIyOrOnEljGz.mfzThJBopfpfZsHnazMrDDYERenR)
			{
				return 0;
			}
			return (int)this.mfvjfDHWeuPzvRtCipkAcZnwsKjO.Invoke(this.RCJjlhBJSrRhnBXJcIyOrOnEljGz.BDyIeLcoPpmBpQmzWFOjCujhbkgVA);
		}
	}

	// Token: 0x170000B9 RID: 185
	// (get) Token: 0x060004F4 RID: 1268 RVA: 0x000028E8 File Offset: 0x00000AE8
	public bool IsReadOnly
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060004F5 RID: 1269 RVA: 0x00004EFB File Offset: 0x000030FB
	public bool Remove(\u0001 item)
	{
		throw new NotImplementedException("Collection is read-only!");
	}

	// Token: 0x060004F6 RID: 1270 RVA: 0x00004F3D File Offset: 0x0000313D
	public IEnumerator<\u0001> GetEnumerator()
	{
		return new URDNfCeHSQUHgddfuGPmNbHCHhtB<\u0001>.itDxcHSKmRfpjAVsTStsTvaoiUomA(this);
	}

	// Token: 0x060004F7 RID: 1271 RVA: 0x00004F4A File Offset: 0x0000314A
	IEnumerator IEnumerable.GetEnumerator()
	{
		return this.GetEnumerator();
	}

	// Token: 0x060004F8 RID: 1272 RVA: 0x00004EFB File Offset: 0x000030FB
	public void hIxDoZhCsxKgImndPPePBohcjAlfA(int A_1, \u0001 A_2)
	{
		throw new NotImplementedException("Collection is read-only!");
	}

	// Token: 0x060004F9 RID: 1273 RVA: 0x00004EFB File Offset: 0x000030FB
	public void lfhVAAUbWWlWQLjZgzdVkdybAeFb(int A_1)
	{
		throw new NotImplementedException("Collection is read-only!");
	}

	// Token: 0x170000BA RID: 186
	// (get) Token: 0x060004FA RID: 1274 RVA: 0x0001EBA8 File Offset: 0x0001CDA8
	// (set) Token: 0x060004FB RID: 1275 RVA: 0x00004EFB File Offset: 0x000030FB
	public \u0001 HujgurddDZHvQmQJKkPMdiUfbjXIb
	{
		get
		{
			if (A_1 < 0 || A_1 >= this.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (!this.RCJjlhBJSrRhnBXJcIyOrOnEljGz.mfzThJBopfpfZsHnazMrDDYERenR)
			{
				return default(\u0001);
			}
			return this.HmEPiSbfFLVuoSnTosOjTltwJFWX.Invoke(this.RCJjlhBJSrRhnBXJcIyOrOnEljGz.BDyIeLcoPpmBpQmzWFOjCujhbkgVA, (uint)A_1);
		}
		set
		{
			throw new NotImplementedException("Collection is read-only!");
		}
	}

	// Token: 0x0400068E RID: 1678
	private Func<IntPtr, uint> mfvjfDHWeuPzvRtCipkAcZnwsKjO;

	// Token: 0x0400068F RID: 1679
	private Func<IntPtr, uint, \u0001> HmEPiSbfFLVuoSnTosOjTltwJFWX;

	// Token: 0x02000093 RID: 147
	public struct itDxcHSKmRfpjAVsTStsTvaoiUomA : IEnumerator<\u0001>, IDisposable, IEnumerator
	{
		// Token: 0x060004FC RID: 1276 RVA: 0x00004F52 File Offset: 0x00003152
		internal itDxcHSKmRfpjAVsTStsTvaoiUomA(URDNfCeHSQUHgddfuGPmNbHCHhtB<\u0001> A_1)
		{
			this.qMozxOzcbkVHWfbDDrGJbMVWFagK = A_1;
			this.xYfeTfRvjXYEdqBISiaOhaYPqESRA = 0;
			this.gHvqZIetRMnMXlDDLgSYcLOtlYqp = default(\u0001);
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00002987 File Offset: 0x00000B87
		public void Dispose()
		{
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0001EBFC File Offset: 0x0001CDFC
		public bool MoveNext()
		{
			URDNfCeHSQUHgddfuGPmNbHCHhtB<\u0001> urdnfCeHSQUHgddfuGPmNbHCHhtB = this.qMozxOzcbkVHWfbDDrGJbMVWFagK;
			if (this.xYfeTfRvjXYEdqBISiaOhaYPqESRA < urdnfCeHSQUHgddfuGPmNbHCHhtB.Count)
			{
				this.gHvqZIetRMnMXlDDLgSYcLOtlYqp = urdnfCeHSQUHgddfuGPmNbHCHhtB.get_Item(this.xYfeTfRvjXYEdqBISiaOhaYPqESRA);
				this.xYfeTfRvjXYEdqBISiaOhaYPqESRA++;
				return true;
			}
			return this.rZSGxKZmiMohbSyUBbvKhJrdWbNI();
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00004F6E File Offset: 0x0000316E
		private bool rZSGxKZmiMohbSyUBbvKhJrdWbNI()
		{
			this.xYfeTfRvjXYEdqBISiaOhaYPqESRA = this.qMozxOzcbkVHWfbDDrGJbMVWFagK.Count + 1;
			this.gHvqZIetRMnMXlDDLgSYcLOtlYqp = default(\u0001);
			return false;
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x00004F90 File Offset: 0x00003190
		public \u0001 Current
		{
			get
			{
				return this.gHvqZIetRMnMXlDDLgSYcLOtlYqp;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x00004F98 File Offset: 0x00003198
		object IEnumerator.Current
		{
			get
			{
				if (this.xYfeTfRvjXYEdqBISiaOhaYPqESRA == 0 || this.xYfeTfRvjXYEdqBISiaOhaYPqESRA == this.qMozxOzcbkVHWfbDDrGJbMVWFagK.Count + 1)
				{
					throw new InvalidOperationException();
				}
				return this.Current;
			}
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00004FC8 File Offset: 0x000031C8
		void IEnumerator.Reset()
		{
			this.xYfeTfRvjXYEdqBISiaOhaYPqESRA = 0;
			this.gHvqZIetRMnMXlDDLgSYcLOtlYqp = default(\u0001);
		}

		// Token: 0x04000690 RID: 1680
		private URDNfCeHSQUHgddfuGPmNbHCHhtB<\u0001> qMozxOzcbkVHWfbDDrGJbMVWFagK;

		// Token: 0x04000691 RID: 1681
		private int xYfeTfRvjXYEdqBISiaOhaYPqESRA;

		// Token: 0x04000692 RID: 1682
		private \u0001 gHvqZIetRMnMXlDDLgSYcLOtlYqp;
	}
}
