using System;
using UnityEngine;

namespace Pathfinding.Voxels
{
	// Token: 0x0200009B RID: 155
	public class VoxelArea
	{
		// Token: 0x0600072E RID: 1838 RVA: 0x0002C75C File Offset: 0x0002A95C
		public void Reset()
		{
			this.ResetLinkedVoxelSpans();
			for (int i = 0; i < this.compactCells.Length; i++)
			{
				this.compactCells[i].count = 0U;
				this.compactCells[i].index = 0U;
			}
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x0002C7A8 File Offset: 0x0002A9A8
		private void ResetLinkedVoxelSpans()
		{
			int num = this.linkedSpans.Length;
			this.linkedSpanCount = this.width * this.depth;
			LinkedVoxelSpan linkedVoxelSpan = new LinkedVoxelSpan(uint.MaxValue, uint.MaxValue, -1, -1);
			for (int i = 0; i < num; i++)
			{
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
			}
			this.removedStackCount = 0;
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x0002C904 File Offset: 0x0002AB04
		public VoxelArea(int width, int depth)
		{
			this.width = width;
			this.depth = depth;
			int num = width * depth;
			this.compactCells = new CompactVoxelCell[num];
			this.linkedSpans = new LinkedVoxelSpan[((int)((float)num * 8f) + 15) & -16];
			this.ResetLinkedVoxelSpans();
			int[] array = new int[4];
			array[0] = -1;
			array[2] = 1;
			this.DirectionX = array;
			this.DirectionZ = new int[]
			{
				0,
				width,
				0,
				-width
			};
			this.VectorDirection = new Vector3[]
			{
				Vector3.left,
				Vector3.forward,
				Vector3.right,
				Vector3.back
			};
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x0002C9CC File Offset: 0x0002ABCC
		public int GetSpanCountAll()
		{
			int num = 0;
			int num2 = this.width * this.depth;
			for (int i = 0; i < num2; i++)
			{
				int num3 = i;
				while (num3 != -1 && this.linkedSpans[num3].bottom != 4294967295U)
				{
					num++;
					num3 = this.linkedSpans[num3].next;
				}
			}
			return num;
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x0002CA28 File Offset: 0x0002AC28
		public int GetSpanCount()
		{
			int num = 0;
			int num2 = this.width * this.depth;
			for (int i = 0; i < num2; i++)
			{
				int num3 = i;
				while (num3 != -1 && this.linkedSpans[num3].bottom != 4294967295U)
				{
					if (this.linkedSpans[num3].area != 0)
					{
						num++;
					}
					num3 = this.linkedSpans[num3].next;
				}
			}
			return num;
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x0002CA98 File Offset: 0x0002AC98
		private void PushToSpanRemovedStack(int index)
		{
			if (this.removedStackCount == this.removedStack.Length)
			{
				int[] array = new int[this.removedStackCount * 4];
				Buffer.BlockCopy(this.removedStack, 0, array, 0, this.removedStackCount * 4);
				this.removedStack = array;
			}
			this.removedStack[this.removedStackCount] = index;
			this.removedStackCount++;
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x0002CAFC File Offset: 0x0002ACFC
		public void AddLinkedSpan(int index, uint bottom, uint top, int area, int voxelWalkableClimb)
		{
			LinkedVoxelSpan[] array = this.linkedSpans;
			if (array[index].bottom == 4294967295U)
			{
				array[index] = new LinkedVoxelSpan(bottom, top, area);
				return;
			}
			int num = -1;
			int num2 = index;
			while (index != -1)
			{
				LinkedVoxelSpan linkedVoxelSpan = array[index];
				if (linkedVoxelSpan.bottom > top)
				{
					break;
				}
				if (linkedVoxelSpan.top < bottom)
				{
					num = index;
					index = linkedVoxelSpan.next;
				}
				else
				{
					bottom = Math.Min(linkedVoxelSpan.bottom, bottom);
					top = Math.Max(linkedVoxelSpan.top, top);
					if (Math.Abs((int)(top - linkedVoxelSpan.top)) <= voxelWalkableClimb)
					{
						area = Math.Max(area, linkedVoxelSpan.area);
					}
					int next = linkedVoxelSpan.next;
					if (num != -1)
					{
						array[num].next = next;
						this.PushToSpanRemovedStack(index);
						index = next;
					}
					else
					{
						if (next == -1)
						{
							array[num2] = new LinkedVoxelSpan(bottom, top, area);
							return;
						}
						array[num2] = array[next];
						this.PushToSpanRemovedStack(next);
					}
				}
			}
			if (this.linkedSpanCount >= array.Length)
			{
				LinkedVoxelSpan[] array2 = array;
				int num3 = this.linkedSpanCount;
				int num4 = this.removedStackCount;
				array = (this.linkedSpans = new LinkedVoxelSpan[array.Length * 2]);
				this.ResetLinkedVoxelSpans();
				this.linkedSpanCount = num3;
				this.removedStackCount = num4;
				for (int i = 0; i < this.linkedSpanCount; i++)
				{
					array[i] = array2[i];
				}
			}
			int num5;
			if (this.removedStackCount > 0)
			{
				this.removedStackCount--;
				num5 = this.removedStack[this.removedStackCount];
			}
			else
			{
				num5 = this.linkedSpanCount;
				this.linkedSpanCount++;
			}
			if (num != -1)
			{
				array[num5] = new LinkedVoxelSpan(bottom, top, area, array[num].next);
				array[num].next = num5;
				return;
			}
			array[num5] = array[num2];
			array[num2] = new LinkedVoxelSpan(bottom, top, area, num5);
		}

		// Token: 0x04000426 RID: 1062
		public const uint MaxHeight = 65536U;

		// Token: 0x04000427 RID: 1063
		public const int MaxHeightInt = 65536;

		// Token: 0x04000428 RID: 1064
		public const uint InvalidSpanValue = 4294967295U;

		// Token: 0x04000429 RID: 1065
		public const float AvgSpanLayerCountEstimate = 8f;

		// Token: 0x0400042A RID: 1066
		public readonly int width;

		// Token: 0x0400042B RID: 1067
		public readonly int depth;

		// Token: 0x0400042C RID: 1068
		public CompactVoxelSpan[] compactSpans;

		// Token: 0x0400042D RID: 1069
		public CompactVoxelCell[] compactCells;

		// Token: 0x0400042E RID: 1070
		public int compactSpanCount;

		// Token: 0x0400042F RID: 1071
		public ushort[] tmpUShortArr;

		// Token: 0x04000430 RID: 1072
		public int[] areaTypes;

		// Token: 0x04000431 RID: 1073
		public ushort[] dist;

		// Token: 0x04000432 RID: 1074
		public ushort maxDistance;

		// Token: 0x04000433 RID: 1075
		public int maxRegions;

		// Token: 0x04000434 RID: 1076
		public int[] DirectionX;

		// Token: 0x04000435 RID: 1077
		public int[] DirectionZ;

		// Token: 0x04000436 RID: 1078
		public Vector3[] VectorDirection;

		// Token: 0x04000437 RID: 1079
		private int linkedSpanCount;

		// Token: 0x04000438 RID: 1080
		public LinkedVoxelSpan[] linkedSpans;

		// Token: 0x04000439 RID: 1081
		private int[] removedStack = new int[128];

		// Token: 0x0400043A RID: 1082
		private int removedStackCount;
	}
}
