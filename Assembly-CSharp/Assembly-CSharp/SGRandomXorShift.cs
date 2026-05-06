using System;
using UnityEngine;

// Token: 0x020000AD RID: 173
public struct SGRandomXorShift
{
	// Token: 0x060007AE RID: 1966 RVA: 0x0002F745 File Offset: 0x0002D945
	public SGRandomXorShift(uint nSeed)
	{
		this.m_nSeed = nSeed;
	}

	// Token: 0x060007AF RID: 1967 RVA: 0x0002F74E File Offset: 0x0002D94E
	public float Value()
	{
		return SGRandomXorShift.XorShift_Step(ref this.m_nSeed) % 2147483647U / 2.1474836E+09f;
	}

	// Token: 0x060007B0 RID: 1968 RVA: 0x0002F769 File Offset: 0x0002D969
	public Vector4 Vector4()
	{
		return new Vector4(this.Value(), this.Value(), this.Value(), this.Value());
	}

	// Token: 0x060007B1 RID: 1969 RVA: 0x0002F788 File Offset: 0x0002D988
	public float Range(float fMin, float fMax)
	{
		return Mathf.Lerp(fMin, fMax, this.Value());
	}

	// Token: 0x060007B2 RID: 1970 RVA: 0x0002F798 File Offset: 0x0002D998
	public static uint XorShift_Step(ref uint nSeed)
	{
		uint num = nSeed;
		num ^= num << 13;
		num ^= num >> 17;
		num ^= num << 5;
		return nSeed = num;
	}

	// Token: 0x060007B3 RID: 1971 RVA: 0x0002F7C4 File Offset: 0x0002D9C4
	public static Vector4 GetVector4(uint nSeed)
	{
		SGRandomXorShift sgrandomXorShift = new SGRandomXorShift(nSeed);
		return sgrandomXorShift.Vector4();
	}

	// Token: 0x04000867 RID: 2151
	private const uint MAX_XOR_OUTPUT = 2147483647U;

	// Token: 0x04000868 RID: 2152
	private uint m_nSeed;
}
