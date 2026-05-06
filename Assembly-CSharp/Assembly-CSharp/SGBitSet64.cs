using System;
using UnityEngine;

// Token: 0x02000072 RID: 114
[Serializable]
public struct SGBitSet64
{
	// Token: 0x060004F6 RID: 1270 RVA: 0x0001FBD4 File Offset: 0x0001DDD4
	public SGBitSet64(long nBits)
	{
		this.m_nBits = nBits;
	}

	// Token: 0x060004F7 RID: 1271 RVA: 0x0001FBDD File Offset: 0x0001DDDD
	public long Get()
	{
		return this.m_nBits;
	}

	// Token: 0x060004F8 RID: 1272 RVA: 0x0001FBE5 File Offset: 0x0001DDE5
	public void SetBits(long nBits)
	{
		this.m_nBits = nBits;
	}

	// Token: 0x060004F9 RID: 1273 RVA: 0x0001FBEE File Offset: 0x0001DDEE
	public void AddBits(long nBits)
	{
		this.m_nBits |= nBits;
	}

	// Token: 0x060004FA RID: 1274 RVA: 0x0001FBFE File Offset: 0x0001DDFE
	public void RemoveBits(long nBits)
	{
		this.m_nBits &= ~nBits;
	}

	// Token: 0x1700002F RID: 47
	public bool this[int index]
	{
		get
		{
			return (this.m_nBits & (1L << index)) != 0L;
		}
		set
		{
			if (value)
			{
				this.m_nBits |= 1L << index;
				return;
			}
			this.m_nBits &= ~(1L << index);
		}
	}

	// Token: 0x0400068F RID: 1679
	[SerializeField]
	private long m_nBits;
}
