using System;

namespace Pathfinding.Util
{
	// Token: 0x020000C3 RID: 195
	public class Checksum
	{
		// Token: 0x0600085B RID: 2139 RVA: 0x00038B6C File Offset: 0x00036D6C
		public static uint GetChecksum(byte[] arr, uint hash)
		{
			hash ^= 2166136261U;
			for (int i = 0; i < arr.Length; i++)
			{
				hash = (hash ^ (uint)arr[i]) * 16777619U;
			}
			return hash;
		}
	}
}
