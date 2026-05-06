using System;
using UnityEngine;

// Token: 0x02000071 RID: 113
[Serializable]
public struct SGBitSet32
{
	// Token: 0x060004EF RID: 1263 RVA: 0x0001FB5A File Offset: 0x0001DD5A
	public SGBitSet32(int nBits)
	{
		this.m_nBits = nBits;
	}

	// Token: 0x060004F0 RID: 1264 RVA: 0x0001FB63 File Offset: 0x0001DD63
	public int Get()
	{
		return this.m_nBits;
	}

	// Token: 0x060004F1 RID: 1265 RVA: 0x0001FB6B File Offset: 0x0001DD6B
	public void SetBits(int nBits)
	{
		this.m_nBits = nBits;
	}

	// Token: 0x060004F2 RID: 1266 RVA: 0x0001FB74 File Offset: 0x0001DD74
	public void AddBits(int nBits)
	{
		this.m_nBits |= nBits;
	}

	// Token: 0x060004F3 RID: 1267 RVA: 0x0001FB84 File Offset: 0x0001DD84
	public void RemoveBits(int nBits)
	{
		this.m_nBits &= ~nBits;
	}

	// Token: 0x1700002E RID: 46
	public bool this[int index]
	{
		get
		{
			return (this.m_nBits & (1 << index)) != 0;
		}
		set
		{
			if (value)
			{
				this.m_nBits |= 1 << index;
				return;
			}
			this.m_nBits &= ~(1 << index);
		}
	}

	// Token: 0x0400068E RID: 1678
	[SerializeField]
	private int m_nBits;
}
