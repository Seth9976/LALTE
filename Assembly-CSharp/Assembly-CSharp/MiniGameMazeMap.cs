using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020001AF RID: 431
public struct MiniGameMazeMap
{
	// Token: 0x06001694 RID: 5780 RVA: 0x000CCD8C File Offset: 0x000CAF8C
	public void Init(int nTilesX, int nTilesY, int nTileWidth, int nTileHeight, MiniGameMazeConfig hConfig)
	{
		Texture2D maze = hConfig.maze;
		if (maze == null)
		{
			return;
		}
		this.m_pathFinder = default(MiniGameMazeMap.Pathfinder);
		this.m_pathFinderLorenzo = default(MiniGameMazeMap.Pathfinder);
		this.m_nOpenWallPathFindingCost = hConfig.lorenzo.openWallPathFindingCost;
		this.m_hOpenPathModifiers = new List<MiniGameMazeMap.OpenPathModifier>(64);
		this.m_hOpenPathModifiersCache = new List<MiniGameMazeMap.OpenPathModifier>(64);
		int i = 0;
		int capacity = this.m_hOpenPathModifiersCache.Capacity;
		while (i < capacity)
		{
			this.m_hOpenPathModifiersCache.Add(new MiniGameMazeMap.OpenPathModifier());
			i++;
		}
		this.m_hMapTexture = maze;
		int num = 2;
		int num2 = this.m_hMapTexture.height - 1;
		this.m_nNumTilesX = nTilesX;
		this.m_nNumTilesY = nTilesY;
		this.m_nNumTiles = this.m_nNumTilesX * this.m_nNumTilesY;
		this.m_nTileWidth = nTileWidth;
		this.m_nTileHeight = nTileHeight;
		this.m_hTileInfo = new short[this.m_nNumTiles];
		for (int j = 0; j < this.m_nNumTilesY; j++)
		{
			for (int k = 0; k < this.m_nNumTilesX; k++)
			{
				int num3 = num + k * this.m_nTileWidth - 1;
				int num4 = num + k * this.m_nTileWidth + this.m_nTileWidth - 1;
				int num5 = num + j * this.m_nTileHeight + this.m_nTileHeight / 2;
				int num6 = num + k * this.m_nTileWidth + this.m_nTileWidth / 2;
				int num7 = num + j * this.m_nTileHeight + this.m_nTileHeight - 1;
				int num8 = num + j * this.m_nTileHeight - 1;
				MiniGameMaze.Direction direction = MiniGameMaze.Direction.None;
				ref Color pixel = this.m_hMapTexture.GetPixel(num3, num2 - num5);
				Color pixel2 = this.m_hMapTexture.GetPixel(num4, num2 - num5);
				Color pixel3 = this.m_hMapTexture.GetPixel(num6, num2 - num8);
				Color pixel4 = this.m_hMapTexture.GetPixel(num6, num2 - num7);
				if (pixel.a == 0f)
				{
					direction |= MiniGameMaze.Direction.Left;
				}
				if (pixel2.a == 0f)
				{
					direction |= MiniGameMaze.Direction.Right;
				}
				if (pixel3.a == 0f)
				{
					direction |= MiniGameMaze.Direction.Up;
				}
				if (pixel4.a == 0f)
				{
					direction |= MiniGameMaze.Direction.Down;
				}
				int num9 = k + j * this.m_nNumTilesX;
				if (num9 < this.m_nNumTiles)
				{
					if (k == 0)
					{
						direction &= (MiniGameMaze.Direction)(-5);
					}
					if (k == this.m_nNumTilesX - 1)
					{
						direction &= (MiniGameMaze.Direction)(-9);
					}
					if (j == 0)
					{
						direction &= (MiniGameMaze.Direction)(-2);
					}
					if (j == this.m_nNumTilesY - 1)
					{
						direction &= (MiniGameMaze.Direction)(-3);
					}
					this.m_hTileInfo[num9] = (short)direction;
				}
			}
		}
		int l = 0;
		int num10 = hConfig.doors.Length;
		while (l < num10)
		{
			MiniGameMazeConfig.Door door = hConfig.doors[l];
			this.ChangeTileInfo(door.tileX, door.tileY, (MiniGameMaze.TileInfo)door.direction, false);
			if (door.direction == MiniGameMaze.Direction.Right)
			{
				this.ChangeTileInfo(door.tileX + 1, door.tileY, MiniGameMaze.TileInfo.Dir_Left, false);
			}
			else if (door.direction == MiniGameMaze.Direction.Down)
			{
				this.ChangeTileInfo(door.tileX, door.tileY + 1, MiniGameMaze.TileInfo.Dir_Up, false);
			}
			l++;
		}
		this.InitPathFinding(hConfig);
	}

	// Token: 0x06001695 RID: 5781 RVA: 0x000CD0B0 File Offset: 0x000CB2B0
	public void SetWindowTilesMovementEnabled(MiniGameMazeMap.WindowTiles nWindowTiles)
	{
		this.m_nActiveWindows = nWindowTiles;
		this.ChangeTileInfo(1, 0, MiniGameMaze.TileInfo.Dir_Left, (nWindowTiles & MiniGameMazeMap.WindowTiles.TopLeft) > MiniGameMazeMap.WindowTiles.None);
		this.ChangeTileInfo(0, 1, MiniGameMaze.TileInfo.Dir_Up, (nWindowTiles & MiniGameMazeMap.WindowTiles.TopLeft) > MiniGameMazeMap.WindowTiles.None);
		this.ChangeTileInfo(this.m_nNumTilesX - 2, 0, MiniGameMaze.TileInfo.Dir_Right, (nWindowTiles & MiniGameMazeMap.WindowTiles.TopRight) > MiniGameMazeMap.WindowTiles.None);
		this.ChangeTileInfo(this.m_nNumTilesX - 1, 1, MiniGameMaze.TileInfo.Dir_Up, (nWindowTiles & MiniGameMazeMap.WindowTiles.TopRight) > MiniGameMazeMap.WindowTiles.None);
		this.ChangeTileInfo(1, this.m_nNumTilesY - 1, MiniGameMaze.TileInfo.Dir_Left, (nWindowTiles & MiniGameMazeMap.WindowTiles.BottomLeft) > MiniGameMazeMap.WindowTiles.None);
		this.ChangeTileInfo(0, this.m_nNumTilesY - 2, MiniGameMaze.TileInfo.Dir_Down, (nWindowTiles & MiniGameMazeMap.WindowTiles.BottomLeft) > MiniGameMazeMap.WindowTiles.None);
		this.ChangeTileInfo(this.m_nNumTilesX - 2, this.m_nNumTilesY - 1, MiniGameMaze.TileInfo.Dir_Right, (nWindowTiles & MiniGameMazeMap.WindowTiles.BottomRight) > MiniGameMazeMap.WindowTiles.None);
		this.ChangeTileInfo(this.m_nNumTilesX - 1, this.m_nNumTilesY - 2, MiniGameMaze.TileInfo.Dir_Down, (nWindowTiles & MiniGameMazeMap.WindowTiles.BottomRight) > MiniGameMazeMap.WindowTiles.None);
	}

	// Token: 0x06001696 RID: 5782 RVA: 0x000CD174 File Offset: 0x000CB374
	private void InitPathFinding(MiniGameMazeConfig hConfig)
	{
		this.SetWindowTilesMovementEnabled(MiniGameMazeMap.WindowTiles.None);
		this.m_pathFinder.Init(this.m_nNumTilesX, this.m_nNumTilesY);
		for (int i = 0; i < this.m_nNumTilesX; i++)
		{
			for (int j = 0; j < this.m_nNumTilesY; j++)
			{
				MiniGameMazeMap.Pathfinder.Node node = this.m_pathFinder.GetNode(i, j);
				MiniGameMaze.Direction directions = this.GetDirections(i, j);
				if ((directions & MiniGameMaze.Direction.Left) != MiniGameMaze.Direction.None)
				{
					node.m_hLeft = this.m_pathFinder.GetNode(i - 1, j);
				}
				if ((directions & MiniGameMaze.Direction.Right) != MiniGameMaze.Direction.None)
				{
					node.m_hRight = this.m_pathFinder.GetNode(i + 1, j);
				}
				if ((directions & MiniGameMaze.Direction.Up) != MiniGameMaze.Direction.None)
				{
					node.m_hUp = this.m_pathFinder.GetNode(i, j - 1);
				}
				if ((directions & MiniGameMaze.Direction.Down) != MiniGameMaze.Direction.None)
				{
					node.m_hDown = this.m_pathFinder.GetNode(i, j + 1);
				}
				if (hConfig.HasDoor(MiniGameMaze.Direction.Left, i, j))
				{
					node.SetDoorFlag(MiniGameMaze.Direction.Left);
				}
				if (hConfig.HasDoor(MiniGameMaze.Direction.Right, i, j))
				{
					node.SetDoorFlag(MiniGameMaze.Direction.Right);
				}
				if (hConfig.HasDoor(MiniGameMaze.Direction.Up, i, j))
				{
					node.SetDoorFlag(MiniGameMaze.Direction.Up);
				}
				if (hConfig.HasDoor(MiniGameMaze.Direction.Down, i, j))
				{
					node.SetDoorFlag(MiniGameMaze.Direction.Down);
				}
			}
		}
		this.m_pathFinderLorenzo.Init(this.m_nNumTilesX, this.m_nNumTilesY);
		for (int k = 0; k < this.m_nNumTilesX; k++)
		{
			for (int l = 0; l < this.m_nNumTilesY; l++)
			{
				MiniGameMazeMap.Pathfinder.Node node2 = this.m_pathFinderLorenzo.GetNode(k, l);
				if (this.PathInit_LorenzoAllowPath(hConfig, MiniGameMaze.Direction.Left, k, l))
				{
					node2.m_hLeft = this.m_pathFinderLorenzo.GetNode(k - 1, l);
				}
				if (this.PathInit_LorenzoAllowPath(hConfig, MiniGameMaze.Direction.Right, k, l))
				{
					node2.m_hRight = this.m_pathFinderLorenzo.GetNode(k + 1, l);
				}
				if (this.PathInit_LorenzoAllowPath(hConfig, MiniGameMaze.Direction.Up, k, l))
				{
					node2.m_hUp = this.m_pathFinderLorenzo.GetNode(k, l - 1);
				}
				if (this.PathInit_LorenzoAllowPath(hConfig, MiniGameMaze.Direction.Down, k, l))
				{
					node2.m_hDown = this.m_pathFinderLorenzo.GetNode(k, l + 1);
				}
			}
		}
		this.SetWindowTilesMovementEnabled((MiniGameMazeMap.WindowTiles)(-1));
	}

	// Token: 0x06001697 RID: 5783 RVA: 0x000CD384 File Offset: 0x000CB584
	private bool PathInit_LorenzoAllowPath(MiniGameMazeConfig hConfig, MiniGameMaze.Direction nDirection, int x, int y)
	{
		if (hConfig.HasDoor(nDirection, x, y))
		{
			return false;
		}
		if (x == 7 && y == 7 && nDirection != MiniGameMaze.Direction.Down)
		{
			return false;
		}
		int num = x;
		int num2 = y;
		switch (nDirection)
		{
		case MiniGameMaze.Direction.Up:
			num2--;
			break;
		case MiniGameMaze.Direction.Down:
			num2++;
			break;
		case (MiniGameMaze.Direction)3:
			break;
		case MiniGameMaze.Direction.Left:
			num--;
			break;
		default:
			if (nDirection == MiniGameMaze.Direction.Right)
			{
				num++;
			}
			break;
		}
		return (num != 7 || num2 != 7 || nDirection == MiniGameMaze.Direction.Up) && (num != 0 || num2 != 0) && (num != this.m_nNumTilesX - 1 || num2 != 0) && (num != 0 || num2 != this.m_nNumTilesY - 1) && (num != this.m_nNumTilesX - 1 || num2 != this.m_nNumTilesY - 1);
	}

	// Token: 0x06001698 RID: 5784 RVA: 0x000CD438 File Offset: 0x000CB638
	public void ResetTileInfo()
	{
		this.SetWindowTilesMovementEnabled((MiniGameMazeMap.WindowTiles)(-1));
		for (int i = 0; i < this.m_nNumTiles; i++)
		{
			short[] hTileInfo = this.m_hTileInfo;
			int num = i;
			hTileInfo[num] &= 15;
		}
		while (this.m_hOpenPathModifiers.Count > 0)
		{
			MiniGameMazeMap.OpenPathModifier openPathModifier = this.m_hOpenPathModifiers.PopAtIndex(this.m_hOpenPathModifiers.Count - 1);
			this.ApplyOpenPathModifier(openPathModifier, false);
			this.m_hOpenPathModifiersCache.Add(openPathModifier);
		}
	}

	// Token: 0x06001699 RID: 5785 RVA: 0x000CD4AD File Offset: 0x000CB6AD
	public void ChangeTileInfo(Vector2Int vTileIndices, MiniGameMaze.TileInfo nTileInfoFlags, bool bAdd)
	{
		this.ChangeTileInfo(vTileIndices.x, vTileIndices.y, nTileInfoFlags, bAdd);
	}

	// Token: 0x0600169A RID: 5786 RVA: 0x000CD4C5 File Offset: 0x000CB6C5
	public void ChangeTileInfo(MiniGameMaze.TileCoord tileCoord, MiniGameMaze.TileInfo nTileInfoFlags, bool bAdd)
	{
		this.ChangeTileInfo(tileCoord.x, tileCoord.y, nTileInfoFlags, bAdd);
	}

	// Token: 0x0600169B RID: 5787 RVA: 0x000CD4DC File Offset: 0x000CB6DC
	public void ChangeTileInfo(int nTileX, int nTileY, MiniGameMaze.TileInfo nTileInfoFlags, bool bAdd)
	{
		int num = nTileX + nTileY * this.m_nNumTilesX;
		if (nTileX < 0 || nTileY < 0 || num >= this.m_nNumTiles)
		{
			return;
		}
		MiniGameMaze.TileInfo tileInfo = (MiniGameMaze.TileInfo)this.m_hTileInfo[num];
		if (bAdd)
		{
			this.m_hTileInfo[num] = (short)(tileInfo | nTileInfoFlags);
			return;
		}
		this.m_hTileInfo[num] = (short)(tileInfo & ~nTileInfoFlags);
	}

	// Token: 0x0600169C RID: 5788 RVA: 0x000CD530 File Offset: 0x000CB730
	public MiniGameMaze.Direction GetDirections(int nTileX, int nTileY)
	{
		int num = nTileX + nTileY * this.m_nNumTilesX;
		if (nTileX < 0 || nTileY < 0 || num >= this.m_nNumTiles)
		{
			return MiniGameMaze.Direction.None;
		}
		return (MiniGameMaze.Direction)this.m_hTileInfo[num];
	}

	// Token: 0x0600169D RID: 5789 RVA: 0x000CD564 File Offset: 0x000CB764
	public MiniGameMaze.TileInfo GetTileInfo(int nTileX, int nTileY)
	{
		int num = nTileX + nTileY * this.m_nNumTilesX;
		if (nTileX < 0 || nTileY < 0 || num >= this.m_nNumTiles)
		{
			return MiniGameMaze.TileInfo.Invalid;
		}
		return (MiniGameMaze.TileInfo)this.m_hTileInfo[num];
	}

	// Token: 0x0600169E RID: 5790 RVA: 0x000CD598 File Offset: 0x000CB798
	public MiniGameMaze.TileInfo GetTileInfo(int nIndex)
	{
		if (nIndex < 0 || nIndex >= this.m_nNumTiles)
		{
			return MiniGameMaze.TileInfo.Invalid;
		}
		return (MiniGameMaze.TileInfo)this.m_hTileInfo[nIndex];
	}

	// Token: 0x0600169F RID: 5791 RVA: 0x000CD5B4 File Offset: 0x000CB7B4
	public int GetFreeTiles(List<MiniGameMaze.TileCoord> hTiles)
	{
		hTiles.Clear();
		for (int i = 0; i < this.m_nNumTilesX; i++)
		{
			for (int j = 0; j < this.m_nNumTilesY; j++)
			{
				int num = i + j * this.m_nNumTilesX;
				if (((int)this.m_hTileInfo[num] & 65392) == 0)
				{
					hTiles.Add(new MiniGameMaze.TileCoord(i, j));
				}
			}
		}
		return hTiles.Count;
	}

	// Token: 0x060016A0 RID: 5792 RVA: 0x000CD618 File Offset: 0x000CB818
	public int GetFreeTilesInSection(List<MiniGameMaze.TileCoord> hTiles, int nSection)
	{
		hTiles.Clear();
		int num = nSection % 3 * 5;
		int num2 = nSection / 3 * 5;
		for (int i = 0; i < 25; i++)
		{
			int num3 = i % 5 + num;
			int num4 = i / 5 + num2;
			int num5 = num3 + num4 * this.m_nNumTilesX;
			if (((int)this.m_hTileInfo[num5] & 65392) == 0)
			{
				hTiles.Add(new MiniGameMaze.TileCoord(num3, num4));
			}
		}
		return hTiles.Count;
	}

	// Token: 0x060016A1 RID: 5793 RVA: 0x000CD684 File Offset: 0x000CB884
	public bool CanMoveInDir(MiniGameMaze.Direction nDirection, int nTileX, int nTileY)
	{
		if (nDirection == MiniGameMaze.Direction.None)
		{
			return false;
		}
		int num = nTileX + nTileY * this.m_nNumTilesX;
		return nTileX >= 0 && nTileY >= 0 && num < this.m_nNumTiles && (this.m_hTileInfo[num] & (short)nDirection) != 0;
	}

	// Token: 0x060016A2 RID: 5794 RVA: 0x000CD6C2 File Offset: 0x000CB8C2
	public void GetTileFromPosition(Vector2 vPosition, out int nTileX, out int nTileY)
	{
		nTileX = Mathf.FloorToInt(Mathf.Floor(vPosition.x) / (float)this.m_nTileWidth);
		nTileY = Mathf.FloorToInt(Mathf.Floor(vPosition.y) / (float)this.m_nTileHeight);
	}

	// Token: 0x060016A3 RID: 5795 RVA: 0x000CD6F8 File Offset: 0x000CB8F8
	public void GetTileFromPosition_Center(Vector2 vPosition, out int nTileX, out int nTileY)
	{
		nTileX = Mathf.FloorToInt(Mathf.Floor(vPosition.x + (float)this.m_nTileWidth * 0.5f) / (float)this.m_nTileWidth);
		nTileY = Mathf.FloorToInt(Mathf.Floor(vPosition.y + (float)this.m_nTileHeight * 0.5f) / (float)this.m_nTileHeight);
	}

	// Token: 0x060016A4 RID: 5796 RVA: 0x000CD758 File Offset: 0x000CB958
	public void GetMinMaxTilesMovement(int nTileX, int nTileY, out int nMinX, out int nMaxX, out int nMinY, out int nMaxY)
	{
		nMinX = nTileX;
		while (nMinX > 0 && (this.GetDirections(nMinX, nTileY) & MiniGameMaze.Direction.Left) != MiniGameMaze.Direction.None)
		{
			nMinX--;
		}
		nMaxX = nTileX;
		while (nMaxX < this.m_nNumTilesX - 1 && (this.GetDirections(nMaxX, nTileY) & MiniGameMaze.Direction.Right) != MiniGameMaze.Direction.None)
		{
			nMaxX++;
		}
		nMinY = nTileY;
		while (nMinY > 0 && (this.GetDirections(nTileX, nMinY) & MiniGameMaze.Direction.Up) != MiniGameMaze.Direction.None)
		{
			nMinY--;
		}
		nMaxY = nTileY;
		while (nMaxY < this.m_nNumTilesY - 1 && (this.GetDirections(nTileX, nMaxY) & MiniGameMaze.Direction.Down) != MiniGameMaze.Direction.None)
		{
			nMaxY++;
		}
	}

	// Token: 0x060016A5 RID: 5797 RVA: 0x000CD7F6 File Offset: 0x000CB9F6
	public void SetPositionFromTile(int nTileX, int nTileY, out Vector2 vPosition)
	{
		vPosition.x = (float)(nTileX * this.m_nTileWidth);
		vPosition.y = (float)(nTileY * this.m_nTileHeight);
	}

	// Token: 0x060016A6 RID: 5798 RVA: 0x000CD816 File Offset: 0x000CBA16
	public static void CorrectForPathModifier(ref MiniGameMaze.Direction nDirection, ref int nTileX, ref int nTileY)
	{
		if (nDirection == MiniGameMaze.Direction.Left)
		{
			nTileX--;
			nDirection = MiniGameMaze.Direction.Right;
		}
		if (nDirection == MiniGameMaze.Direction.Up)
		{
			nTileY--;
			nDirection = MiniGameMaze.Direction.Down;
		}
	}

	// Token: 0x060016A7 RID: 5799 RVA: 0x000CD834 File Offset: 0x000CBA34
	public bool HasOpenWallAt(MiniGameMaze.Direction nDirection, int nTileX, int nTileY)
	{
		if (nDirection == MiniGameMaze.Direction.None)
		{
			return false;
		}
		MiniGameMazeMap.CorrectForPathModifier(ref nDirection, ref nTileX, ref nTileY);
		for (int i = this.m_hOpenPathModifiers.Count - 1; i >= 0; i--)
		{
			MiniGameMazeMap.OpenPathModifier openPathModifier = this.m_hOpenPathModifiers[i];
			if (!openPathModifier.m_bIsOpenDoor && openPathModifier.m_nTileX == nTileX && openPathModifier.m_nTileY == nTileY && openPathModifier.m_nOpenedDirection == nDirection)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060016A8 RID: 5800 RVA: 0x000CD89C File Offset: 0x000CBA9C
	public bool HasOpenDoorAt(MiniGameMaze.Direction nDirection, int nTileX, int nTileY)
	{
		if (nDirection == MiniGameMaze.Direction.None)
		{
			return false;
		}
		MiniGameMazeMap.CorrectForPathModifier(ref nDirection, ref nTileX, ref nTileY);
		for (int i = this.m_hOpenPathModifiers.Count - 1; i >= 0; i--)
		{
			MiniGameMazeMap.OpenPathModifier openPathModifier = this.m_hOpenPathModifiers[i];
			if (openPathModifier.m_bIsOpenDoor && openPathModifier.m_nTileX == nTileX && openPathModifier.m_nTileY == nTileY && openPathModifier.m_nOpenedDirection == nDirection)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060016A9 RID: 5801 RVA: 0x000CD904 File Offset: 0x000CBB04
	public void CancelOpeningDoors()
	{
		for (int i = this.m_hOpenPathModifiers.Count - 1; i >= 0; i--)
		{
			MiniGameMazeMap.OpenPathModifier openPathModifier = this.m_hOpenPathModifiers[i];
			if (openPathModifier.m_bIsOpenDoor && openPathModifier.m_nState == MiniGameMazeMap.OpenPathModifier.State.Opening)
			{
				this.m_hOpenPathModifiers.RemoveCyclicAt(i);
				this.m_hOpenPathModifiersCache.Add(openPathModifier);
			}
		}
	}

	// Token: 0x060016AA RID: 5802 RVA: 0x000CD960 File Offset: 0x000CBB60
	public bool OpenPath(MiniGameMaze.Direction nDirection, int nTileX, int nTileY, bool bIsOpenDoor, MiniGameMazeConfig hConfig)
	{
		if (nDirection == MiniGameMaze.Direction.None)
		{
			return false;
		}
		MiniGameMazeMap.CorrectForPathModifier(ref nDirection, ref nTileX, ref nTileY);
		if (bIsOpenDoor)
		{
			for (int i = this.m_hOpenPathModifiers.Count - 1; i >= 0; i--)
			{
				MiniGameMazeMap.OpenPathModifier openPathModifier = this.m_hOpenPathModifiers[i];
				if (!openPathModifier.m_bIsOpenDoor && openPathModifier.m_nTileX == nTileX && openPathModifier.m_nTileY == nTileY && openPathModifier.m_nOpenedDirection == nDirection)
				{
					this.m_hOpenPathModifiers.RemoveCyclicAt(i);
					this.m_hOpenPathModifiersCache.Add(openPathModifier);
				}
			}
		}
		else
		{
			if ((this.GetDirections(nTileX, nTileY) & nDirection) != MiniGameMaze.Direction.None)
			{
				return false;
			}
			for (int j = this.m_hOpenPathModifiers.Count - 1; j >= 0; j--)
			{
				MiniGameMazeMap.OpenPathModifier openPathModifier2 = this.m_hOpenPathModifiers[j];
				if (openPathModifier2.m_bIsOpenDoor && openPathModifier2.m_nTileX == nTileX && openPathModifier2.m_nTileY == nTileY && openPathModifier2.m_nOpenedDirection == nDirection)
				{
					return false;
				}
			}
		}
		MiniGameMazeMap.OpenPathModifier openPathModifier3;
		if (this.m_hOpenPathModifiersCache.Count > 0)
		{
			openPathModifier3 = this.m_hOpenPathModifiersCache.PopCyclicAtIndex(0);
		}
		else
		{
			openPathModifier3 = new MiniGameMazeMap.OpenPathModifier();
		}
		openPathModifier3.m_nOpenedDirection = nDirection;
		openPathModifier3.m_nOtherOpenedDirection = MiniGameMaze.Direction.None;
		openPathModifier3.m_nTileX = (openPathModifier3.m_nOtherTileX = nTileX);
		openPathModifier3.m_nTileY = (openPathModifier3.m_nOtherTileY = nTileY);
		switch (nDirection)
		{
		case MiniGameMaze.Direction.Up:
			openPathModifier3.m_nOtherOpenedDirection = MiniGameMaze.Direction.Down;
			openPathModifier3.m_nOtherTileY--;
			break;
		case MiniGameMaze.Direction.Down:
			openPathModifier3.m_nOtherOpenedDirection = MiniGameMaze.Direction.Up;
			openPathModifier3.m_nOtherTileY++;
			break;
		case (MiniGameMaze.Direction)3:
			break;
		case MiniGameMaze.Direction.Left:
			openPathModifier3.m_nOtherOpenedDirection = MiniGameMaze.Direction.Right;
			openPathModifier3.m_nOtherTileX--;
			break;
		default:
			if (nDirection == MiniGameMaze.Direction.Right)
			{
				openPathModifier3.m_nOtherOpenedDirection = MiniGameMaze.Direction.Left;
				openPathModifier3.m_nOtherTileX++;
			}
			break;
		}
		openPathModifier3.m_fTimeSinceTrigger = 0f;
		openPathModifier3.m_bIsOpenDoor = bIsOpenDoor;
		openPathModifier3.m_nState = MiniGameMazeMap.OpenPathModifier.State.Open;
		this.m_hOpenPathModifiers.Add(openPathModifier3);
		if (bIsOpenDoor && hConfig.doorsTimeToOpen > 0f)
		{
			openPathModifier3.m_nState = MiniGameMazeMap.OpenPathModifier.State.Opening;
		}
		else
		{
			this.ApplyOpenPathModifier(openPathModifier3, true);
		}
		return true;
	}

	// Token: 0x060016AB RID: 5803 RVA: 0x000CDB58 File Offset: 0x000CBD58
	public void UpdateOpeningDoors(float fDeltaTime, MiniGameMaze hMazeLogic)
	{
		for (int i = this.m_hOpenPathModifiers.Count - 1; i >= 0; i--)
		{
			MiniGameMazeMap.OpenPathModifier openPathModifier = this.m_hOpenPathModifiers[i];
			if (openPathModifier.m_bIsOpenDoor && openPathModifier.m_nState == MiniGameMazeMap.OpenPathModifier.State.Opening)
			{
				openPathModifier.Tick(fDeltaTime, hMazeLogic.config);
				if (openPathModifier.m_fTimeSinceTrigger > hMazeLogic.config.doorsTimeToOpen)
				{
					openPathModifier.m_nState = MiniGameMazeMap.OpenPathModifier.State.Open;
					this.ApplyOpenPathModifier(openPathModifier, true);
					hMazeLogic.OnDoorOpened(openPathModifier.m_nTileX, openPathModifier.m_nTileY, openPathModifier.m_nOpenedDirection);
				}
			}
		}
	}

	// Token: 0x060016AC RID: 5804 RVA: 0x000CDBE4 File Offset: 0x000CBDE4
	public bool UpdateMapModifiers(float fDeltaTime, MiniGameMaze hMazeLogic)
	{
		bool flag = false;
		for (int i = this.m_hOpenPathModifiers.Count - 1; i >= 0; i--)
		{
			MiniGameMazeMap.OpenPathModifier openPathModifier = this.m_hOpenPathModifiers[i];
			bool flag2 = openPathModifier.Tick(fDeltaTime, hMazeLogic.config);
			if (openPathModifier.m_bIsOpenDoor && openPathModifier.m_nState == MiniGameMazeMap.OpenPathModifier.State.Opening && openPathModifier.m_fTimeSinceTrigger > hMazeLogic.config.doorsTimeToOpen)
			{
				openPathModifier.m_nState = MiniGameMazeMap.OpenPathModifier.State.Open;
				this.ApplyOpenPathModifier(openPathModifier, true);
				hMazeLogic.OnDoorOpened(openPathModifier.m_nTileX, openPathModifier.m_nTileY, openPathModifier.m_nOpenedDirection);
			}
			if (!flag2 && hMazeLogic.CheckCanRebuildWallBetweenTiles(openPathModifier.m_nTileX, openPathModifier.m_nTileY, openPathModifier.m_nOpenedDirection, openPathModifier.m_nOtherTileX, openPathModifier.m_nOtherTileY, openPathModifier.m_nOtherOpenedDirection))
			{
				this.m_hOpenPathModifiers.RemoveCyclicAt(i);
				this.ApplyOpenPathModifier(openPathModifier, false);
				this.m_hOpenPathModifiersCache.Add(openPathModifier);
				flag = true;
			}
		}
		return flag;
	}

	// Token: 0x060016AD RID: 5805 RVA: 0x000CDCC8 File Offset: 0x000CBEC8
	public void DrawOpenWall(int nTileX, int nTileY, MiniGameMaze.Direction nDirection, float fTime, ref Matrix4x4 mParentTransform, CommandBuffer hCommandBuffer, MiniGameMazeConfig hConfig, Vector2 vOffset, MaterialPropertyBlock hSharedBlock)
	{
		Mesh imageMeshTopLeft = SGHelpers.Rendering.Meshes.GetImageMeshTopLeft();
		MiniGameMazeMap.CorrectForPathModifier(ref nDirection, ref nTileX, ref nTileY);
		if (nDirection == MiniGameMaze.Direction.None)
		{
			return;
		}
		int num = Mathf.FloorToInt(fTime * (float)hConfig.openedWallAnimationFrameRate) % hConfig.openedWallAnimationFrames;
		Vector2 vector = new Vector2((float)(nTileX * hConfig.tileSize.x), (float)(nTileY * hConfig.tileSize.y));
		Vector3 one = Vector3.one;
		Quaternion quaternion = Quaternion.identity;
		one.x = 9f;
		one.y = 9f;
		Vector4 uvtransformFromAutoSheet = SGSpriteSheet.GetUVTransformFromAutoSheet(hConfig.openingWallSpriteAtlas, num, 9, 9);
		if (nDirection == MiniGameMaze.Direction.Right)
		{
			vector.x += 4f;
			vector.x += (float)hConfig.tileSize.x;
			quaternion = Quaternion.Euler(0f, 0f, -90f);
		}
		else
		{
			vector.y += 5f;
		}
		hSharedBlock.Clear();
		hSharedBlock.SetTexture(SGShaderParam.MainTex, hConfig.openedWallSpriteAtlas);
		hSharedBlock.SetVector(SGShaderParam.MainTex_ST, uvtransformFromAutoSheet);
		float num2;
		if (SGHelpers.Jitter.GetCyclicDataFromFrequency(fTime, hConfig.openedWallsBlinkFrequency, out num2) && (int)num2 % 2 == 1)
		{
			hSharedBlock.SetTexture(SGShaderParam.MainTex, SGHelpers.Rendering.Textures.GetBlackTextureFullAlpha());
		}
		hCommandBuffer.DrawMesh(imageMeshTopLeft, mParentTransform * Matrix4x4.TRS(MiniGameMaze.GameplayCoordToRenderCoord(vector + vOffset), quaternion, one), hConfig.material, 0, 0, hSharedBlock);
		hSharedBlock.Clear();
	}

	// Token: 0x060016AE RID: 5806 RVA: 0x000CDE54 File Offset: 0x000CC054
	public void DrawWallOpeningAnimation(MiniGameMaze.CharacterBase hCharacter, float fTime, ref Matrix4x4 mParentTransform, CommandBuffer hCommandBuffer, MiniGameMazeConfig hConfig, Vector2 vOffset, MaterialPropertyBlock hSharedBlock)
	{
		Mesh imageMeshTopLeft = SGHelpers.Rendering.Meshes.GetImageMeshTopLeft();
		MiniGameMaze.Direction nDirection = hCharacter.m_nDirection;
		int num;
		int num2;
		this.GetTileFromPosition(hCharacter.m_vPosition, out num, out num2);
		MiniGameMazeMap.CorrectForPathModifier(ref nDirection, ref num, ref num2);
		if (nDirection == MiniGameMaze.Direction.None)
		{
			return;
		}
		int num3 = hConfig.openingWallsAnimationFrames - 1;
		int num4 = Mathf.Min(Mathf.FloorToInt(fTime / hConfig.lorenzo.openWallWaitTime * (float)num3), num3);
		Vector2 vector = new Vector2((float)(num * hConfig.tileSize.x), (float)(num2 * hConfig.tileSize.y));
		Vector3 one = Vector3.one;
		Quaternion quaternion = Quaternion.identity;
		one.x = 9f;
		one.y = 9f;
		Vector4 uvtransformFromAutoSheet = SGSpriteSheet.GetUVTransformFromAutoSheet(hConfig.openingWallSpriteAtlas, num4, 9, 9);
		if (nDirection == MiniGameMaze.Direction.Right)
		{
			vector.x += 4f;
			vector.x += (float)hConfig.tileSize.x;
			quaternion = Quaternion.Euler(0f, 0f, -90f);
		}
		else
		{
			vector.y += 5f;
		}
		hSharedBlock.Clear();
		hSharedBlock.SetTexture(SGShaderParam.MainTex, hConfig.openingWallSpriteAtlas);
		hSharedBlock.SetVector(SGShaderParam.MainTex_ST, uvtransformFromAutoSheet);
		hCommandBuffer.DrawMesh(imageMeshTopLeft, mParentTransform * Matrix4x4.TRS(MiniGameMaze.GameplayCoordToRenderCoord(vector + vOffset), quaternion, one), hConfig.material, 0, 0, hSharedBlock);
		hSharedBlock.Clear();
	}

	// Token: 0x060016AF RID: 5807 RVA: 0x000CDFE0 File Offset: 0x000CC1E0
	public void DrawDoors(ref Matrix4x4 mParentTransform, CommandBuffer hCommandBuffer, MiniGameMazeConfig hConfig, Vector2 vOffset, MaterialPropertyBlock hSharedBlock)
	{
		Mesh imageMeshTopLeft = SGHelpers.Rendering.Meshes.GetImageMeshTopLeft();
		hSharedBlock.SetTexture(SGShaderParam.MainTex, Texture2D.blackTexture);
		hSharedBlock.SetColor(SGShaderParam.EmissiveColor, hConfig.doorsEmissive01);
		hSharedBlock.SetColor(SGShaderParam.EmissiveColor2, hConfig.doorsEmissive02);
		hSharedBlock.SetFloat(SGShaderParam.EmissiveInterpolationFrequency, hConfig.doorsEmissiveFrequency);
		int i = 0;
		int num = hConfig.doors.Length;
		while (i < num)
		{
			MiniGameMazeConfig.Door door = hConfig.doors[i];
			Vector2 vector = new Vector2((float)(door.tileX * hConfig.tileSize.x), (float)(door.tileY * hConfig.tileSize.y));
			Vector3 one = Vector3.one;
			int num2 = -1;
			MiniGameMazeMap.OpenPathModifier.State state = MiniGameMazeMap.OpenPathModifier.State.Invalid;
			foreach (MiniGameMazeMap.OpenPathModifier openPathModifier in this.m_hOpenPathModifiers)
			{
				if (openPathModifier.m_bIsOpenDoor && openPathModifier.m_nTileX == door.tileX && openPathModifier.m_nTileY == door.tileY && openPathModifier.m_nOpenedDirection == door.direction)
				{
					state = openPathModifier.m_nState;
					int num3 = hConfig.doorsOpenAnimationFrames - 1;
					num2 = Mathf.Min(Mathf.FloorToInt(openPathModifier.m_fTimeSinceTrigger / hConfig.doorsTimeToOpen * (float)num3), num3);
					break;
				}
			}
			if (state != MiniGameMazeMap.OpenPathModifier.State.Open)
			{
				if (state == MiniGameMazeMap.OpenPathModifier.State.Opening)
				{
					Quaternion quaternion = Quaternion.identity;
					one.x = 9f;
					one.y = 9f;
					Vector4 uvtransformFromAutoSheet = SGSpriteSheet.GetUVTransformFromAutoSheet(hConfig.doorsOpenSpriteAtlas, num2, 9, 9);
					if (door.direction == MiniGameMaze.Direction.Right)
					{
						vector.x += 4f;
						vector.x += (float)hConfig.tileSize.x;
						quaternion = Quaternion.Euler(0f, 0f, -90f);
					}
					else
					{
						vector.y += 5f;
					}
					hSharedBlock.Clear();
					hSharedBlock.SetTexture(SGShaderParam.MainTex, hConfig.doorsOpenSpriteAtlas);
					hSharedBlock.SetVector(SGShaderParam.MainTex_ST, uvtransformFromAutoSheet);
					hCommandBuffer.DrawMesh(imageMeshTopLeft, mParentTransform * Matrix4x4.TRS(MiniGameMaze.GameplayCoordToRenderCoord(vector + vOffset), quaternion, one), hConfig.material, 0, 0, hSharedBlock);
					hSharedBlock.SetTexture(SGShaderParam.MainTex, Texture2D.blackTexture);
					hSharedBlock.SetColor(SGShaderParam.EmissiveColor, hConfig.doorsEmissive01);
					hSharedBlock.SetColor(SGShaderParam.EmissiveColor2, hConfig.doorsEmissive02);
					hSharedBlock.SetFloat(SGShaderParam.EmissiveInterpolationFrequency, hConfig.doorsEmissiveFrequency);
				}
				else
				{
					if (door.direction == MiniGameMaze.Direction.Right)
					{
						one.y = (float)door.renderSize;
						vector.x += (float)hConfig.tileSize.x - 0.5f;
						vector.y += (float)door.renderOffset;
					}
					else if (door.direction == MiniGameMaze.Direction.Down)
					{
						one.x = (float)door.renderSize;
						vector.y += (float)hConfig.tileSize.y - 1.5f;
						vector.x += (float)door.renderOffset;
					}
					hCommandBuffer.DrawMesh(imageMeshTopLeft, mParentTransform * Matrix4x4.TRS(MiniGameMaze.GameplayCoordToRenderCoord(vector + vOffset), Quaternion.identity, one), hConfig.material, 0, 0, hSharedBlock);
				}
			}
			i++;
		}
	}

	// Token: 0x060016B0 RID: 5808 RVA: 0x000CE36C File Offset: 0x000CC56C
	public void DrawOpenPathModifiers(ref Matrix4x4 mParentTransform, CommandBuffer hCommandBuffer, MiniGameMazeConfig hConfig, Vector2 vOffset, MaterialPropertyBlock hSharedBlock)
	{
		float time = Time.time;
		int i = 0;
		int count = this.m_hOpenPathModifiers.Count;
		while (i < count)
		{
			MiniGameMazeMap.OpenPathModifier openPathModifier = this.m_hOpenPathModifiers[i];
			if (!openPathModifier.m_bIsOpenDoor)
			{
				this.DrawOpenWall(openPathModifier.m_nTileX, openPathModifier.m_nTileY, openPathModifier.m_nOpenedDirection, time, ref mParentTransform, hCommandBuffer, hConfig, vOffset, hSharedBlock);
			}
			i++;
		}
		hSharedBlock.Clear();
	}

	// Token: 0x060016B1 RID: 5809 RVA: 0x000CE3D4 File Offset: 0x000CC5D4
	private void ApplyOpenPathModifier(MiniGameMazeMap.OpenPathModifier pathModifier, bool bEnable)
	{
		if (pathModifier.m_nState != MiniGameMazeMap.OpenPathModifier.State.Open)
		{
			return;
		}
		this.ChangeTileInfo(pathModifier.m_nTileX, pathModifier.m_nTileY, (MiniGameMaze.TileInfo)pathModifier.m_nOpenedDirection, bEnable);
		this.ChangeTileInfo(pathModifier.m_nOtherTileX, pathModifier.m_nOtherTileY, (MiniGameMaze.TileInfo)pathModifier.m_nOtherOpenedDirection, bEnable);
		MiniGameMazeMap.Pathfinder.Node node = this.m_pathFinder.GetNode(pathModifier.m_nTileX, pathModifier.m_nTileY);
		MiniGameMazeMap.Pathfinder.Node node2 = this.m_pathFinder.GetNode(pathModifier.m_nOtherTileX, pathModifier.m_nOtherTileY);
		if (node != null)
		{
			node.SetAdjacent(pathModifier.m_nOpenedDirection, bEnable ? node2 : null);
		}
		if (node2 != null)
		{
			node2.SetAdjacent(pathModifier.m_nOtherOpenedDirection, bEnable ? node : null);
		}
		if (pathModifier.m_bIsOpenDoor)
		{
			node = this.m_pathFinderLorenzo.GetNode(pathModifier.m_nTileX, pathModifier.m_nTileY);
			node2 = this.m_pathFinderLorenzo.GetNode(pathModifier.m_nOtherTileX, pathModifier.m_nOtherTileY);
			if (node != null)
			{
				node.SetAdjacent(pathModifier.m_nOpenedDirection, bEnable ? node2 : null);
			}
			if (node2 != null)
			{
				node2.SetAdjacent(pathModifier.m_nOtherOpenedDirection, bEnable ? node : null);
			}
		}
	}

	// Token: 0x060016B2 RID: 5810 RVA: 0x000CE4DD File Offset: 0x000CC6DD
	public void SetOpenWallPathFindingCost(int nValue)
	{
		this.m_nOpenWallPathFindingCost = nValue;
	}

	// Token: 0x060016B3 RID: 5811 RVA: 0x000CE4E6 File Offset: 0x000CC6E6
	public bool AStarPathFind(MiniGameMaze.TileCoord startPos, MiniGameMaze.TileCoord targetPos, List<MiniGameMaze.TileCoord> hCoordinatesOut, bool bAllowPartial = false)
	{
		return this.AStarPathFind_Internal(ref this.m_pathFinder, startPos, targetPos, hCoordinatesOut, bAllowPartial, false);
	}

	// Token: 0x060016B4 RID: 5812 RVA: 0x000CE4FA File Offset: 0x000CC6FA
	public bool AStarPathFind_Lorenzo(MiniGameMaze.TileCoord startPos, MiniGameMaze.TileCoord targetPos, List<MiniGameMaze.TileCoord> hCoordinatesOut, bool bAllowPartial = false)
	{
		return this.AStarPathFind_Internal(ref this.m_pathFinderLorenzo, startPos, targetPos, hCoordinatesOut, bAllowPartial, true);
	}

	// Token: 0x060016B5 RID: 5813 RVA: 0x000CE510 File Offset: 0x000CC710
	public bool IsLoreleiStuck(MiniGameMaze.TileCoord tilePos)
	{
		this.m_pathFinder.Reset();
		MiniGameMazeMap.l_hClosedByDoor.Clear();
		MiniGameMazeMap.Pathfinder.Node node = this.m_pathFinder.GetNode(tilePos.x, tilePos.y);
		this.m_pathFinder.m_hOpenSet.Add(node);
		node.m_nFlags |= MiniGameMazeMap.Pathfinder.Node.Flags.IsOpen;
		int i = 1;
		while (i > 0)
		{
			MiniGameMazeMap.Pathfinder.Node node2 = this.m_pathFinder.m_hOpenSet[i - 1];
			node2.m_nFlags = MiniGameMazeMap.Pathfinder.Node.Flags.IsClosed | (node2.m_nFlags & (MiniGameMazeMap.Pathfinder.Node.Flags)(-16));
			this.m_pathFinder.m_hOpenSet.RemoveAt(i - 1);
			i--;
			if ((this.GetTileInfo(node2.m_nIndex) & MiniGameMaze.TileInfo.HasKey) != MiniGameMaze.TileInfo.None)
			{
				return false;
			}
			for (int j = 0; j < 4; j++)
			{
				MiniGameMazeMap.Pathfinder.Node adjacentByIndex = node2.GetAdjacentByIndex(j);
				if (adjacentByIndex != null)
				{
					if ((adjacentByIndex.m_nFlags & MiniGameMazeMap.Pathfinder.Node.Flags.IsClosed) == MiniGameMazeMap.Pathfinder.Node.Flags.None && (adjacentByIndex.m_nFlags & MiniGameMazeMap.Pathfinder.Node.Flags.IsOpen) == MiniGameMazeMap.Pathfinder.Node.Flags.None)
					{
						this.m_pathFinder.m_hOpenSet.Add(adjacentByIndex);
						i++;
						adjacentByIndex.m_nFlags |= MiniGameMazeMap.Pathfinder.Node.Flags.IsOpen;
					}
				}
				else
				{
					MiniGameMaze.Direction direction = MiniGameMazeMap.Pathfinder.Node.DirectionFromIndex(j);
					switch (direction)
					{
					case MiniGameMaze.Direction.Up:
						if (node2.m_coord.y == 1)
						{
							if (node2.m_coord.x == 0)
							{
								if ((this.m_nActiveWindows & MiniGameMazeMap.WindowTiles.TopLeft) != MiniGameMazeMap.WindowTiles.None)
								{
									return false;
								}
							}
							else if (node2.m_coord.x == 14 && (this.m_nActiveWindows & MiniGameMazeMap.WindowTiles.TopRight) != MiniGameMazeMap.WindowTiles.None)
							{
								return false;
							}
						}
						if ((node2.m_nFlags & MiniGameMazeMap.Pathfinder.Node.Flags.DoorUp) != MiniGameMazeMap.Pathfinder.Node.Flags.None)
						{
							MiniGameMazeMap.l_hClosedByDoor.Add(this.m_pathFinder.GetNode(node2.m_coord.x, node2.m_coord.y - 1));
						}
						break;
					case MiniGameMaze.Direction.Down:
						if (node2.m_coord.y == 13)
						{
							if (node2.m_coord.x == 0)
							{
								if ((this.m_nActiveWindows & MiniGameMazeMap.WindowTiles.BottomLeft) != MiniGameMazeMap.WindowTiles.None)
								{
									return false;
								}
							}
							else if (node2.m_coord.x == 14 && (this.m_nActiveWindows & MiniGameMazeMap.WindowTiles.BottomRight) != MiniGameMazeMap.WindowTiles.None)
							{
								return false;
							}
						}
						if ((node2.m_nFlags & MiniGameMazeMap.Pathfinder.Node.Flags.DoorDown) != MiniGameMazeMap.Pathfinder.Node.Flags.None)
						{
							MiniGameMazeMap.l_hClosedByDoor.Add(this.m_pathFinder.GetNode(node2.m_coord.x, node2.m_coord.y + 1));
						}
						break;
					case (MiniGameMaze.Direction)3:
						break;
					case MiniGameMaze.Direction.Left:
						if (node2.m_coord.x == 1)
						{
							if (node2.m_coord.y == 0)
							{
								if ((this.m_nActiveWindows & MiniGameMazeMap.WindowTiles.TopLeft) != MiniGameMazeMap.WindowTiles.None)
								{
									return false;
								}
							}
							else if (node2.m_coord.y == 14 && (this.m_nActiveWindows & MiniGameMazeMap.WindowTiles.BottomLeft) != MiniGameMazeMap.WindowTiles.None)
							{
								return false;
							}
						}
						if ((node2.m_nFlags & MiniGameMazeMap.Pathfinder.Node.Flags.DoorLeft) != MiniGameMazeMap.Pathfinder.Node.Flags.None)
						{
							MiniGameMazeMap.l_hClosedByDoor.Add(this.m_pathFinder.GetNode(node2.m_coord.x - 1, node2.m_coord.y));
						}
						break;
					default:
						if (direction == MiniGameMaze.Direction.Right)
						{
							if (node2.m_coord.x == 13)
							{
								if (node2.m_coord.y == 0)
								{
									if ((this.m_nActiveWindows & MiniGameMazeMap.WindowTiles.TopRight) != MiniGameMazeMap.WindowTiles.None)
									{
										return false;
									}
								}
								else if (node2.m_coord.y == 14 && (this.m_nActiveWindows & MiniGameMazeMap.WindowTiles.BottomRight) != MiniGameMazeMap.WindowTiles.None)
								{
									return false;
								}
							}
							if ((node2.m_nFlags & MiniGameMazeMap.Pathfinder.Node.Flags.DoorRight) != MiniGameMazeMap.Pathfinder.Node.Flags.None)
							{
								MiniGameMazeMap.l_hClosedByDoor.Add(this.m_pathFinder.GetNode(node2.m_coord.x + 1, node2.m_coord.y));
							}
						}
						break;
					}
				}
			}
		}
		int num = 0;
		int k = 0;
		int count = MiniGameMazeMap.l_hClosedByDoor.Count;
		while (k < count)
		{
			if ((MiniGameMazeMap.l_hClosedByDoor[k].m_nFlags & MiniGameMazeMap.Pathfinder.Node.Flags.IsClosed) == MiniGameMazeMap.Pathfinder.Node.Flags.None)
			{
				num++;
			}
			k++;
		}
		MiniGameMazeMap.l_hClosedByDoor.Clear();
		return num > 0;
	}

	// Token: 0x060016B6 RID: 5814 RVA: 0x000CE8AC File Offset: 0x000CCAAC
	public bool FindReachableTiles(MiniGameMaze.TileCoord tilePos, List<MiniGameMaze.TileCoord> hReachableOut)
	{
		hReachableOut.Clear();
		this.m_pathFinder.Reset();
		MiniGameMazeMap.Pathfinder.Node node = this.m_pathFinder.GetNode(tilePos.x, tilePos.y);
		this.m_pathFinder.m_hOpenSet.Add(node);
		node.m_nFlags |= MiniGameMazeMap.Pathfinder.Node.Flags.IsOpen;
		int i = 1;
		while (i > 0)
		{
			MiniGameMazeMap.Pathfinder.Node node2 = this.m_pathFinder.m_hOpenSet[i - 1];
			if ((node2.m_nFlags & MiniGameMazeMap.Pathfinder.Node.Flags.IsClosed) == MiniGameMazeMap.Pathfinder.Node.Flags.None)
			{
				hReachableOut.Add(node2.m_coord);
			}
			node2.m_nFlags = MiniGameMazeMap.Pathfinder.Node.Flags.IsClosed | (node2.m_nFlags & (MiniGameMazeMap.Pathfinder.Node.Flags)(-16));
			this.m_pathFinder.m_hOpenSet.RemoveAt(i - 1);
			i--;
			for (int j = 0; j < 4; j++)
			{
				MiniGameMazeMap.Pathfinder.Node adjacentByIndex = node2.GetAdjacentByIndex(j);
				if (adjacentByIndex != null && (adjacentByIndex.m_nFlags & MiniGameMazeMap.Pathfinder.Node.Flags.IsClosed) == MiniGameMazeMap.Pathfinder.Node.Flags.None && (adjacentByIndex.m_nFlags & MiniGameMazeMap.Pathfinder.Node.Flags.IsOpen) == MiniGameMazeMap.Pathfinder.Node.Flags.None)
				{
					this.m_pathFinder.m_hOpenSet.Add(adjacentByIndex);
					i++;
					adjacentByIndex.m_nFlags |= MiniGameMazeMap.Pathfinder.Node.Flags.IsOpen;
				}
			}
		}
		return hReachableOut.Count > 0;
	}

	// Token: 0x060016B7 RID: 5815 RVA: 0x000CE9C0 File Offset: 0x000CCBC0
	private bool AStarPathFind_Internal(ref MiniGameMazeMap.Pathfinder pathFinder, MiniGameMaze.TileCoord startPos, MiniGameMaze.TileCoord targetPos, List<MiniGameMaze.TileCoord> hCoordinatesOut, bool bAllowPartial, bool bUseWallPenalties)
	{
		hCoordinatesOut.Clear();
		if (startPos.x == targetPos.x && startPos.y == targetPos.y)
		{
			return false;
		}
		pathFinder.Reset();
		MiniGameMazeMap.Pathfinder.Node node = pathFinder.GetNode(startPos.x, startPos.y);
		MiniGameMazeMap.Pathfinder.Node node2 = pathFinder.GetNode(targetPos.x, targetPos.y);
		if (node == null || node2 == null)
		{
			return false;
		}
		node.m_nScoreG = 0;
		node.m_nScoreH = Mathf.Abs(node.m_coord.x - targetPos.x) + Mathf.Abs(node.m_coord.y - targetPos.y);
		node2.m_nScoreH = 0;
		pathFinder.m_hOpenSet.Add(node);
		node.m_nFlags |= MiniGameMazeMap.Pathfinder.Node.Flags.IsOpen;
		int num = 0;
		MiniGameMazeMap.Pathfinder.Node node3 = null;
		while (pathFinder.m_hOpenSet.Count > 0)
		{
			int lowestScoringOpenNode = pathFinder.GetLowestScoringOpenNode();
			MiniGameMazeMap.Pathfinder.Node node4 = pathFinder.m_hOpenSet[lowestScoringOpenNode];
			pathFinder.m_hOpenSet.RemoveCyclicAt(lowestScoringOpenNode);
			node4.m_nFlags = MiniGameMazeMap.Pathfinder.Node.Flags.IsClosed | (node4.m_nFlags & (MiniGameMazeMap.Pathfinder.Node.Flags)(-16));
			if (node4 == node2)
			{
				while (node4 != node)
				{
					hCoordinatesOut.Add(node4.m_coord);
					node4 = node4.m_hParent;
				}
				return true;
			}
			if (++num > 100000)
			{
				Debug.LogError("ERR");
				return false;
			}
			MiniGameMaze.Direction direction = (bUseWallPenalties ? this.GetDirections(node4.m_coord.x, node4.m_coord.y) : MiniGameMaze.Direction.None);
			for (int i = 0; i < 4; i++)
			{
				MiniGameMazeMap.Pathfinder.Node adjacentByIndex = node4.GetAdjacentByIndex(i);
				if (adjacentByIndex != null && (adjacentByIndex.m_nFlags & MiniGameMazeMap.Pathfinder.Node.Flags.IsClosed) == MiniGameMazeMap.Pathfinder.Node.Flags.None)
				{
					int num2 = node4.m_nScoreG + 1;
					if (bUseWallPenalties)
					{
						switch (i)
						{
						case 0:
							if ((direction & MiniGameMaze.Direction.Left) == MiniGameMaze.Direction.None)
							{
								num2 += this.m_nOpenWallPathFindingCost;
							}
							break;
						case 1:
							if ((direction & MiniGameMaze.Direction.Right) == MiniGameMaze.Direction.None)
							{
								num2 += this.m_nOpenWallPathFindingCost;
							}
							break;
						case 2:
							if ((direction & MiniGameMaze.Direction.Up) == MiniGameMaze.Direction.None)
							{
								num2 += this.m_nOpenWallPathFindingCost;
							}
							break;
						case 3:
							if ((direction & MiniGameMaze.Direction.Down) == MiniGameMaze.Direction.None)
							{
								num2 += this.m_nOpenWallPathFindingCost;
							}
							break;
						}
					}
					bool flag = (adjacentByIndex.m_nFlags & MiniGameMazeMap.Pathfinder.Node.Flags.IsOpen) > MiniGameMazeMap.Pathfinder.Node.Flags.None;
					if (!flag || num2 < adjacentByIndex.m_nScoreG)
					{
						adjacentByIndex.m_nScoreG = num2;
						adjacentByIndex.m_nScoreH = Mathf.Abs(adjacentByIndex.m_coord.x - targetPos.x) + Mathf.Abs(adjacentByIndex.m_coord.y - targetPos.y);
						adjacentByIndex.m_hParent = node4;
						if (!flag)
						{
							pathFinder.m_hOpenSet.Add(adjacentByIndex);
							adjacentByIndex.m_nFlags |= MiniGameMazeMap.Pathfinder.Node.Flags.IsOpen;
						}
						if (node3 == null || adjacentByIndex.m_nScoreH < node3.m_nScoreH)
						{
							node3 = adjacentByIndex;
						}
					}
				}
			}
		}
		if (bAllowPartial && node3 != null)
		{
			int num3 = pathFinder.m_nNumNodes;
			while (node3 != node)
			{
				hCoordinatesOut.Add(node3.m_coord);
				node3 = node3.m_hParent;
				if (node3 == null || --num3 == 0)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x04001BE1 RID: 7137
	private Texture2D m_hMapTexture;

	// Token: 0x04001BE2 RID: 7138
	private short[] m_hTileInfo;

	// Token: 0x04001BE3 RID: 7139
	private int m_nNumTilesX;

	// Token: 0x04001BE4 RID: 7140
	private int m_nNumTilesY;

	// Token: 0x04001BE5 RID: 7141
	private int m_nNumTiles;

	// Token: 0x04001BE6 RID: 7142
	private int m_nTileWidth;

	// Token: 0x04001BE7 RID: 7143
	private int m_nTileHeight;

	// Token: 0x04001BE8 RID: 7144
	private MiniGameMazeMap.Pathfinder m_pathFinder;

	// Token: 0x04001BE9 RID: 7145
	private MiniGameMazeMap.Pathfinder m_pathFinderLorenzo;

	// Token: 0x04001BEA RID: 7146
	private List<MiniGameMazeMap.OpenPathModifier> m_hOpenPathModifiers;

	// Token: 0x04001BEB RID: 7147
	private List<MiniGameMazeMap.OpenPathModifier> m_hOpenPathModifiersCache;

	// Token: 0x04001BEC RID: 7148
	private int m_nOpenWallPathFindingCost;

	// Token: 0x04001BED RID: 7149
	private MiniGameMazeMap.WindowTiles m_nActiveWindows;

	// Token: 0x04001BEE RID: 7150
	private static List<MiniGameMazeMap.Pathfinder.Node> l_hClosedByDoor = new List<MiniGameMazeMap.Pathfinder.Node>(128);

	// Token: 0x020004AD RID: 1197
	private struct Pathfinder
	{
		// Token: 0x06002098 RID: 8344 RVA: 0x000F9C20 File Offset: 0x000F7E20
		public void Init(int nNumNodesX, int nNumNodesY)
		{
			this.m_nNumNodesX = nNumNodesX;
			this.m_nNumNodesY = nNumNodesY;
			this.m_nNumNodes = nNumNodesX * nNumNodesY;
			this.m_hOpenSet = new List<MiniGameMazeMap.Pathfinder.Node>(this.m_nNumNodes);
			this.m_hAllNodes = new MiniGameMazeMap.Pathfinder.Node[this.m_nNumNodes];
			for (int i = 0; i < this.m_nNumNodes; i++)
			{
				int num = i % this.m_nNumNodesX;
				int num2 = i / this.m_nNumNodesX;
				int num3 = num + num2 * this.m_nNumNodesX;
				this.m_hAllNodes[i] = new MiniGameMazeMap.Pathfinder.Node(num, num2, num3);
			}
		}

		// Token: 0x06002099 RID: 8345 RVA: 0x000F9CA4 File Offset: 0x000F7EA4
		public void Reset()
		{
			this.m_hOpenSet.Clear();
			for (int i = 0; i < this.m_nNumNodes; i++)
			{
				this.m_hAllNodes[i].Reset();
			}
		}

		// Token: 0x0600209A RID: 8346 RVA: 0x000F9CDC File Offset: 0x000F7EDC
		public MiniGameMazeMap.Pathfinder.Node GetNode(int x, int y)
		{
			int num = x + y * this.m_nNumNodesX;
			if (x < 0 || y < 0 || x >= this.m_nNumNodesX || num >= this.m_nNumNodes)
			{
				return null;
			}
			return this.m_hAllNodes[num];
		}

		// Token: 0x0600209B RID: 8347 RVA: 0x000F9D18 File Offset: 0x000F7F18
		public MiniGameMazeMap.Pathfinder.Node GetNodeByIndex(int nIndex)
		{
			if (nIndex < 0 || nIndex >= this.m_nNumNodes)
			{
				return null;
			}
			return this.m_hAllNodes[nIndex];
		}

		// Token: 0x0600209C RID: 8348 RVA: 0x000F9D34 File Offset: 0x000F7F34
		public int GetLowestScoringOpenNode()
		{
			MiniGameMazeMap.Pathfinder.Node node = this.m_hOpenSet[0];
			int num = 0;
			int num2 = node.m_nScoreG + node.m_nScoreH;
			int i = 0;
			int count = this.m_hOpenSet.Count;
			while (i < count)
			{
				node = this.m_hOpenSet[i];
				int num3 = node.m_nScoreG + node.m_nScoreH;
				if (num3 < num2)
				{
					num2 = num3;
					num = i;
				}
				i++;
			}
			return num;
		}

		// Token: 0x04002DBA RID: 11706
		public List<MiniGameMazeMap.Pathfinder.Node> m_hOpenSet;

		// Token: 0x04002DBB RID: 11707
		public MiniGameMazeMap.Pathfinder.Node[] m_hAllNodes;

		// Token: 0x04002DBC RID: 11708
		public int m_nNumNodesX;

		// Token: 0x04002DBD RID: 11709
		public int m_nNumNodesY;

		// Token: 0x04002DBE RID: 11710
		public int m_nNumNodes;

		// Token: 0x02000537 RID: 1335
		public class Node
		{
			// Token: 0x06002203 RID: 8707 RVA: 0x000FF364 File Offset: 0x000FD564
			public Node(int x, int y, int nIndex)
			{
				this.m_coord.x = x;
				this.m_coord.y = y;
				this.m_nIndex = nIndex;
			}

			// Token: 0x06002204 RID: 8708 RVA: 0x000FF38B File Offset: 0x000FD58B
			public void Reset()
			{
				this.m_hParent = null;
				this.m_nScoreG = 15000;
				this.m_nScoreH = 15000;
				this.m_nFlags &= (MiniGameMazeMap.Pathfinder.Node.Flags)(-16);
			}

			// Token: 0x06002205 RID: 8709 RVA: 0x000FF3B9 File Offset: 0x000FD5B9
			public static MiniGameMaze.Direction DirectionFromIndex(int nDirIndex)
			{
				switch (nDirIndex)
				{
				case 0:
					return MiniGameMaze.Direction.Left;
				case 1:
					return MiniGameMaze.Direction.Right;
				case 2:
					return MiniGameMaze.Direction.Up;
				case 3:
					return MiniGameMaze.Direction.Down;
				default:
					return MiniGameMaze.Direction.None;
				}
			}

			// Token: 0x06002206 RID: 8710 RVA: 0x000FF3DC File Offset: 0x000FD5DC
			public MiniGameMazeMap.Pathfinder.Node GetAdjacentByIndex(int nDirIndex)
			{
				switch (nDirIndex)
				{
				case 0:
					return this.m_hLeft;
				case 1:
					return this.m_hRight;
				case 2:
					return this.m_hUp;
				case 3:
					return this.m_hDown;
				default:
					return null;
				}
			}

			// Token: 0x06002207 RID: 8711 RVA: 0x000FF413 File Offset: 0x000FD613
			public void SetAdjacent(MiniGameMaze.Direction nDirection, MiniGameMazeMap.Pathfinder.Node hNode)
			{
				switch (nDirection)
				{
				case MiniGameMaze.Direction.Up:
					this.m_hUp = hNode;
					return;
				case MiniGameMaze.Direction.Down:
					this.m_hDown = hNode;
					return;
				case (MiniGameMaze.Direction)3:
					break;
				case MiniGameMaze.Direction.Left:
					this.m_hLeft = hNode;
					return;
				default:
					if (nDirection != MiniGameMaze.Direction.Right)
					{
						return;
					}
					this.m_hRight = hNode;
					break;
				}
			}

			// Token: 0x06002208 RID: 8712 RVA: 0x000FF454 File Offset: 0x000FD654
			public void SetDoorFlag(MiniGameMaze.Direction nDirection)
			{
				switch (nDirection)
				{
				case MiniGameMaze.Direction.Up:
					this.m_nFlags |= MiniGameMazeMap.Pathfinder.Node.Flags.DoorUp;
					return;
				case MiniGameMaze.Direction.Down:
					this.m_nFlags |= MiniGameMazeMap.Pathfinder.Node.Flags.DoorDown;
					return;
				case (MiniGameMaze.Direction)3:
					break;
				case MiniGameMaze.Direction.Left:
					this.m_nFlags |= MiniGameMazeMap.Pathfinder.Node.Flags.DoorLeft;
					return;
				default:
					if (nDirection != MiniGameMaze.Direction.Right)
					{
						return;
					}
					this.m_nFlags |= MiniGameMazeMap.Pathfinder.Node.Flags.DoorRight;
					break;
				}
			}

			// Token: 0x0400301C RID: 12316
			public MiniGameMaze.TileCoord m_coord;

			// Token: 0x0400301D RID: 12317
			public int m_nIndex;

			// Token: 0x0400301E RID: 12318
			public int m_nScoreG;

			// Token: 0x0400301F RID: 12319
			public int m_nScoreH;

			// Token: 0x04003020 RID: 12320
			public MiniGameMazeMap.Pathfinder.Node.Flags m_nFlags;

			// Token: 0x04003021 RID: 12321
			public MiniGameMazeMap.Pathfinder.Node m_hParent;

			// Token: 0x04003022 RID: 12322
			public MiniGameMazeMap.Pathfinder.Node m_hUp;

			// Token: 0x04003023 RID: 12323
			public MiniGameMazeMap.Pathfinder.Node m_hDown;

			// Token: 0x04003024 RID: 12324
			public MiniGameMazeMap.Pathfinder.Node m_hLeft;

			// Token: 0x04003025 RID: 12325
			public MiniGameMazeMap.Pathfinder.Node m_hRight;

			// Token: 0x02000544 RID: 1348
			public enum Flags
			{
				// Token: 0x04003052 RID: 12370
				None,
				// Token: 0x04003053 RID: 12371
				IsOpen,
				// Token: 0x04003054 RID: 12372
				IsClosed,
				// Token: 0x04003055 RID: 12373
				SearchFlags = 15,
				// Token: 0x04003056 RID: 12374
				DoorLeft,
				// Token: 0x04003057 RID: 12375
				DoorRight = 32,
				// Token: 0x04003058 RID: 12376
				DoorUp = 64,
				// Token: 0x04003059 RID: 12377
				DoorDown = 128
			}
		}
	}

	// Token: 0x020004AE RID: 1198
	private class OpenPathModifier
	{
		// Token: 0x0600209D RID: 8349 RVA: 0x000F9D9F File Offset: 0x000F7F9F
		public bool Tick(float fDeltaTime, MiniGameMazeConfig hConfig)
		{
			this.m_fTimeSinceTrigger += fDeltaTime;
			return this.m_bIsOpenDoor || this.m_fTimeSinceTrigger < hConfig.openedWallsTime;
		}

		// Token: 0x04002DBF RID: 11711
		public int m_nTileX;

		// Token: 0x04002DC0 RID: 11712
		public int m_nTileY;

		// Token: 0x04002DC1 RID: 11713
		public MiniGameMaze.Direction m_nOpenedDirection;

		// Token: 0x04002DC2 RID: 11714
		public int m_nOtherTileX;

		// Token: 0x04002DC3 RID: 11715
		public int m_nOtherTileY;

		// Token: 0x04002DC4 RID: 11716
		public MiniGameMaze.Direction m_nOtherOpenedDirection;

		// Token: 0x04002DC5 RID: 11717
		public bool m_bIsOpenDoor;

		// Token: 0x04002DC6 RID: 11718
		public MiniGameMazeMap.OpenPathModifier.State m_nState;

		// Token: 0x04002DC7 RID: 11719
		public float m_fTimeSinceTrigger;

		// Token: 0x02000538 RID: 1336
		public enum State
		{
			// Token: 0x04003027 RID: 12327
			Invalid,
			// Token: 0x04003028 RID: 12328
			Opening,
			// Token: 0x04003029 RID: 12329
			Open
		}
	}

	// Token: 0x020004AF RID: 1199
	public enum WindowTiles
	{
		// Token: 0x04002DC9 RID: 11721
		None,
		// Token: 0x04002DCA RID: 11722
		TopLeft,
		// Token: 0x04002DCB RID: 11723
		TopRight,
		// Token: 0x04002DCC RID: 11724
		BottomLeft = 4,
		// Token: 0x04002DCD RID: 11725
		BottomRight = 8
	}
}
