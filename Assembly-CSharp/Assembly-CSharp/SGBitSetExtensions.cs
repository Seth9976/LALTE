using System;
using System.IO;

// Token: 0x02000070 RID: 112
public static class SGBitSetExtensions
{
	// Token: 0x060004EB RID: 1259 RVA: 0x0001FB22 File Offset: 0x0001DD22
	public static void Write(this BinaryWriter hBinaryWriter, SGBitSet32 bitSet)
	{
		hBinaryWriter.Write(bitSet.Get());
	}

	// Token: 0x060004EC RID: 1260 RVA: 0x0001FB31 File Offset: 0x0001DD31
	public static SGBitSet32 ReadSGBitSet32(this BinaryReader hBinaryReader)
	{
		return new SGBitSet32(hBinaryReader.ReadInt32());
	}

	// Token: 0x060004ED RID: 1261 RVA: 0x0001FB3E File Offset: 0x0001DD3E
	public static void Write(this BinaryWriter hBinaryWriter, SGBitSet64 bitSet)
	{
		hBinaryWriter.Write(bitSet.Get());
	}

	// Token: 0x060004EE RID: 1262 RVA: 0x0001FB4D File Offset: 0x0001DD4D
	public static SGBitSet64 ReadSGBitSet64(this BinaryReader hBinaryReader)
	{
		return new SGBitSet64(hBinaryReader.ReadInt64());
	}
}
