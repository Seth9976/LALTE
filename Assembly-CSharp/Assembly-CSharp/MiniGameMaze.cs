using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020001AD RID: 429
public class MiniGameMaze : MiniGame
{
	// Token: 0x06001608 RID: 5640 RVA: 0x000C13C2 File Offset: 0x000BF5C2
	public static Vector2 GameplayCoordToRenderCoord(Vector2 vTexture)
	{
		vTexture.x -= 90f;
		vTexture.y = 180f - vTexture.y;
		vTexture.y -= 90f;
		return vTexture;
	}

	// Token: 0x06001609 RID: 5641 RVA: 0x000C13F8 File Offset: 0x000BF5F8
	private void PlayAudioPreset(AudioPreset hPreset, bool bManagedIngameSFX)
	{
		if (bManagedIngameSFX)
		{
			this.m_hManagedIngameSFX.AddInstance().PlayPreset(hPreset, false, 0f);
			return;
		}
		SGScriptAudio.PlayOnce(hPreset, SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
	}

	// Token: 0x0600160A RID: 5642 RVA: 0x000C1448 File Offset: 0x000BF648
	private void UpdateIngameSFX()
	{
		for (int i = this.m_hManagedIngameSFX.Count - 1; i >= 0; i--)
		{
			if (!this.m_hManagedIngameSFX[i].IsPlaying())
			{
				this.m_hManagedIngameSFX.RemoveAt(i);
			}
		}
	}

	// Token: 0x0600160B RID: 5643 RVA: 0x000C148C File Offset: 0x000BF68C
	private void PauseIngameSFX()
	{
		for (int i = this.m_hManagedIngameSFX.Count - 1; i >= 0; i--)
		{
			MiniGameMaze.MazeAudio mazeAudio = this.m_hManagedIngameSFX[i];
			if (!mazeAudio.IsPlaying())
			{
				this.m_hManagedIngameSFX.RemoveAt(i);
			}
			else
			{
				mazeAudio.Pause(0f);
			}
		}
	}

	// Token: 0x0600160C RID: 5644 RVA: 0x000C14E0 File Offset: 0x000BF6E0
	private void ResumeIngameSFX()
	{
		for (int i = this.m_hManagedIngameSFX.Count - 1; i >= 0; i--)
		{
			this.m_hManagedIngameSFX[i].Resume(0f);
		}
	}

	// Token: 0x0600160D RID: 5645 RVA: 0x000C151C File Offset: 0x000BF71C
	private void StopIngameSFX(float fFadeOut)
	{
		for (int i = this.m_hManagedIngameSFX.Count - 1; i >= 0; i--)
		{
			this.m_hManagedIngameSFX[i].Stop(fFadeOut);
		}
		this.m_hManagedIngameSFX.Clear();
	}

	// Token: 0x0600160E RID: 5646 RVA: 0x000C1560 File Offset: 0x000BF760
	private bool AddHighScore(int nScore, int nLevel)
	{
		MiniGameMaze.HighScore highScore = default(MiniGameMaze.HighScore);
		highScore.m_nScore = nScore;
		highScore.m_nLevel = nLevel;
		if (this.m_hHighScores.Count == 0)
		{
			this.m_hHighScores.Add(highScore);
			return true;
		}
		this.m_hHighScores.Add(highScore);
		this.m_hHighScores.Sort(MiniGameMaze.HighScore.l_hSorter);
		if (this.m_hHighScores.Count > 10)
		{
			this.m_hHighScores.RemoveAt(this.m_hHighScores.Count - 1);
		}
		MiniGameMaze.HighScore highScore2 = this.m_hHighScores[0];
		return highScore2.m_nScore == nScore && highScore2.m_nLevel == nLevel;
	}

	// Token: 0x0600160F RID: 5647 RVA: 0x000C1604 File Offset: 0x000BF804
	public void OnDoorOpened(int nTileX, int nTileY, MiniGameMaze.Direction nDirection)
	{
		int doorsOpenScore = this.config.doorsOpenScore;
		this.AddScore(doorsOpenScore);
		if (this.config.doorsOpenShowScorePopup)
		{
			Vector2 positionFromTile = this.GetPositionFromTile(nTileX, nTileY);
			if (nDirection == MiniGameMaze.Direction.Down)
			{
				positionFromTile.y += (float)this.config.tileSize.y * 0.5f;
			}
			else if (nDirection == MiniGameMaze.Direction.Right)
			{
				positionFromTile.x += (float)this.config.tileSize.x * 0.5f;
			}
			this.AddScorePopup(doorsOpenScore, positionFromTile);
		}
	}

	// Token: 0x06001610 RID: 5648 RVA: 0x000C1698 File Offset: 0x000BF898
	private void OnPickup(ref MiniGameMaze.Pickup pickup)
	{
		int num = 0;
		int[] hNumPickupsOnField = this.m_hNumPickupsOnField;
		MiniGameMaze.PickupType nPickupType = pickup.m_nPickupType;
		int num2 = hNumPickupsOnField[(int)nPickupType] - 1;
		hNumPickupsOnField[(int)nPickupType] = num2;
		int num3 = num2;
		bool flag = false;
		switch (pickup.m_nPickupType)
		{
		case MiniGameMaze.PickupType.Key:
			num += this.config.keyPoints;
			this.m_fGameplayPause = this.config.keyPickupPauseTime;
			this.PlayAudioPreset(this.config.keyPickupSound, true);
			this.m_sessionState.m_nNumGameplayKeys = this.m_sessionState.m_nNumGameplayKeys + 1;
			this.m_sessionState.m_nNumScoreKeys = this.m_sessionState.m_nNumScoreKeys + 1;
			flag = this.config.keyShowScorePopup;
			break;
		case MiniGameMaze.PickupType.Dollar:
			num += this.config.dollarPoints;
			this.m_fGameplayPause = this.config.dollarPickupPauseTime;
			this.PlayAudioPreset(this.config.dollarPickupSound, true);
			this.m_sessionState.m_nNumScoreDollars = this.m_sessionState.m_nNumScoreDollars + 1;
			flag = this.config.dollarShowPointPopup;
			break;
		case MiniGameMaze.PickupType.Coffee:
			num += this.config.coffeePoints;
			this.m_fCoffeeTimer = Mathf.Max(this.m_fCoffeeTimer, 0f) + (float)this.GetCurrentLevelSettings().pickups.coffeeTime;
			this.m_fGameplayPause = this.config.coffeePickupPauseTime;
			this.PlayAudioPreset(this.config.coffeePickupSound, true);
			this.m_sessionState.m_nNumScoreCoffee = this.m_sessionState.m_nNumScoreCoffee + 1;
			flag = this.config.coffeeShowPointPopup;
			break;
		case MiniGameMaze.PickupType.Disc:
			num += this.config.discPoints;
			if (this.m_nLives >= this.config.discsMax)
			{
				num += this.config.discsMaxPoints;
			}
			else
			{
				this.m_nLives++;
			}
			this.m_fGameplayPause = this.config.discPickupPauseTime;
			this.PlayAudioPreset(this.config.discPickupSound, true);
			this.m_sessionState.m_nNumScoreDisc = this.m_sessionState.m_nNumScoreDisc + 1;
			flag = this.config.discShowPointPopup;
			break;
		case MiniGameMaze.PickupType.Glasses:
			num += this.config.glassesPoints;
			this.m_fGameplayPause = this.config.glassesPickupPauseTime;
			this.PlayAudioPreset(this.config.glassesPickupSound, true);
			this.m_sessionState.m_nNumScoreGlasses = this.m_sessionState.m_nNumScoreGlasses + 1;
			flag = this.config.glassesShowPointPopup;
			break;
		case MiniGameMaze.PickupType.Rose:
			num += this.config.rosePoints;
			this.m_sessionState.m_nNumScoreRoses = this.m_sessionState.m_nNumScoreRoses + 1;
			flag = this.config.rosesShowPointPopup;
			break;
		case MiniGameMaze.PickupType.Eye:
			num += this.config.eyePoints;
			if (!this.AreGlassesActivated() && this.CharacterActiveOnLevel(MiniGameMaze.CharacterID.Lorenzo))
			{
				this.SpawnLorenzo(null, pickup.m_nTileX, pickup.m_nTileY);
			}
			this.PlayAudioPreset(this.config.eyePickupSound, true);
			this.m_sessionState.m_nNumScoreEyes = this.m_sessionState.m_nNumScoreEyes + 1;
			flag = this.config.eyeShowPointPopup;
			break;
		}
		if (num3 == 0)
		{
			num += this.OnLastPickupPicked(pickup.m_nPickupType, pickup.m_nTileX, pickup.m_nTileY);
		}
		this.AddScore(num);
		if (flag)
		{
			this.AddScorePopup(num, this.GetPositionFromTile(pickup.m_nTileX, pickup.m_nTileY));
		}
	}

	// Token: 0x06001611 RID: 5649 RVA: 0x000C19C4 File Offset: 0x000BFBC4
	private MiniGameMaze.CharacterLorenzo SpawnLorenzo(MiniGameMaze.CharacterLorenzo hCharacterLorenzo, int nSpawnTileX = -1, int nSpawnTileY = -1)
	{
		if (hCharacterLorenzo != null && hCharacterLorenzo.m_nState != MiniGameMaze.CharacterLorenzo.State.Respawn)
		{
			hCharacterLorenzo.m_vSpawnTileBase.x = nSpawnTileX;
			hCharacterLorenzo.m_vSpawnTileBase.y = nSpawnTileY;
			hCharacterLorenzo.SetState(MiniGameMaze.CharacterLorenzo.State.Respawn);
			return hCharacterLorenzo;
		}
		int maxActiveLorenzos = this.GetCurrentLevelSettings().maxActiveLorenzos;
		if (hCharacterLorenzo == null)
		{
			if (this.m_hActiveLorenzos.Count == maxActiveLorenzos)
			{
				float num = -1f;
				int i = 0;
				int count = this.m_hActiveLorenzos.Count;
				while (i < count)
				{
					MiniGameMaze.CharacterLorenzo characterLorenzo = this.m_hActiveLorenzos[i];
					if (characterLorenzo.m_bDead)
					{
						hCharacterLorenzo = characterLorenzo;
						break;
					}
					float num2 = Vector2.Distance(characterLorenzo.m_vPosition, this.m_hLorelei.m_vPosition);
					if (num2 > num)
					{
						num = num2;
						hCharacterLorenzo = characterLorenzo;
					}
					i++;
				}
			}
			if (hCharacterLorenzo != null && hCharacterLorenzo.m_nState != MiniGameMaze.CharacterLorenzo.State.Respawn)
			{
				hCharacterLorenzo.SetState(MiniGameMaze.CharacterLorenzo.State.Respawn);
				hCharacterLorenzo.ResetLifeTime();
				hCharacterLorenzo.m_vSpawnTileBase.x = nSpawnTileX;
				hCharacterLorenzo.m_vSpawnTileBase.y = nSpawnTileY;
				return hCharacterLorenzo;
			}
			if (hCharacterLorenzo == null)
			{
				hCharacterLorenzo = this.m_hLorenzoPool.PopAtIndex(this.m_hLorenzoPool.Count - 1);
				this.m_hActiveLorenzos.Add(hCharacterLorenzo);
			}
			hCharacterLorenzo.ResetLifeTime();
		}
		hCharacterLorenzo.Reset();
		hCharacterLorenzo.SetState(MiniGameMaze.CharacterLorenzo.State.PreSpawn);
		hCharacterLorenzo.m_vSpawnTileBase.x = nSpawnTileX;
		hCharacterLorenzo.m_vSpawnTileBase.y = nSpawnTileY;
		this.Game_UpdateLorenzoInstance(hCharacterLorenzo, 0f);
		return hCharacterLorenzo;
	}

	// Token: 0x06001612 RID: 5650 RVA: 0x000C1B14 File Offset: 0x000BFD14
	private Vector2 FindSpawnPosForLorenzo(int nTileX, int nTileY)
	{
		Vector2 positionFromTile = this.GetPositionFromTile(14, 13);
		Vector2 vector = this.m_hLorelei.m_vPosition;
		if (nTileX >= 0 && nTileY >= 0)
		{
			vector = this.GetPositionFromTile(nTileX, nTileY);
		}
		vector += new Vector2((float)this.config.tileSize.x * 0.5f, (float)this.config.tileSize.y * 0.5f);
		for (int i = this.config.lorenzo.spawnRadiusFromLorelei; i >= 0; i--)
		{
			int num = global::UnityEngine.Random.Range(0, 360);
			for (int j = 0; j < 360; j += 20)
			{
				Vector2 vector2 = vector + SGVector2Helpers.Rotate(Vector2.up, (float)(num + j)) * this.config.tileSize * (float)i;
				int num2;
				int num3;
				this.GetTileFromPosition(vector2, out num2, out num3);
				if (num2 >= 0 && num2 < this.config.numTiles.x && num3 >= 0 && num3 < this.config.numTiles.y && (this.m_map.GetTileInfo(num2, num3) & MiniGameMaze.TileInfo.HasWindow) == MiniGameMaze.TileInfo.None)
				{
					return this.GetPositionFromTile(num2, num3);
				}
			}
		}
		return positionFromTile;
	}

	// Token: 0x06001613 RID: 5651 RVA: 0x000C1C6C File Offset: 0x000BFE6C
	private void Game_UpdateLorenzoInstance(MiniGameMaze.CharacterLorenzo hInstance, float fDeltaTime)
	{
		MiniGameMazeConfig.LorenzoLevelSettings lorenzoLevelSettings;
		if (!this.config.GetCharacterSetting<MiniGameMazeConfig.LorenzoLevelSettings>(MiniGameMaze.CharacterID.Lorenzo, this.m_nLevel, out lorenzoLevelSettings))
		{
			return;
		}
		int num;
		int num2;
		this.GetTileFromPosition(hInstance.m_vPosition, out num, out num2);
		hInstance.m_fStateTime += fDeltaTime;
		hInstance.m_fLifeTime += fDeltaTime;
		bool flag = false;
		if (!hInstance.m_bIsStuckLoreleiKiller && hInstance.m_fLifeTime + this.config.lorenzo.despawnBlinkTime > (float)lorenzoLevelSettings.maxLifeTime)
		{
			flag = true;
		}
		this.m_map.SetOpenWallPathFindingCost(this.config.lorenzo.openWallPathFindingCost);
		MiniGameMaze.PathfindMode pathfindMode = MiniGameMaze.PathfindMode.AllowPartial;
		if (!flag)
		{
			pathfindMode |= MiniGameMaze.PathfindMode.Lorenzo;
		}
		else
		{
			pathfindMode |= MiniGameMaze.PathfindMode.Normal;
		}
		switch (hInstance.m_nState)
		{
		case MiniGameMaze.CharacterLorenzo.State.PreSpawn:
			hInstance.m_vPosition = this.FindSpawnPosForLorenzo(hInstance.m_vSpawnTileBase.x, hInstance.m_vSpawnTileBase.y);
			hInstance.SetState(MiniGameMaze.CharacterLorenzo.State.Spawn);
			hInstance.m_vSpawnTileBase.x = -1;
			hInstance.m_vSpawnTileBase.y = -1;
			return;
		case MiniGameMaze.CharacterLorenzo.State.Spawn:
			if (hInstance.m_fStateTime > this.config.lorenzo.spawnWaitTime)
			{
				hInstance.ResetPathFinding();
				hInstance.SetState(MiniGameMaze.CharacterLorenzo.State.Pathfind);
				return;
			}
			break;
		case MiniGameMaze.CharacterLorenzo.State.Pathfind:
		{
			int num3;
			int num4;
			this.GetTileFromPosition_Center(this.m_hLorelei.m_vPosition, out num3, out num4);
			MiniGameMaze.Direction direction;
			if (this.TryPathFind(pathfindMode, num, num2, num3, num4, ref hInstance.m_pathFind, out direction))
			{
				hInstance.m_nNextDirection = direction;
				hInstance.SetState(MiniGameMaze.CharacterLorenzo.State.Move);
				return;
			}
			break;
		}
		case MiniGameMaze.CharacterLorenzo.State.Move:
		{
			float num5 = 0f;
			float num6 = 1f + num5 + this.m_fMovementSpeedModifier;
			float num7 = hInstance.m_fBaseMovementSpeed * num6 * fDeltaTime;
			if (Vector2.Distance(this.GetPositionFromTile(hInstance.m_pathFind.m_vMoveStartTile.x, hInstance.m_pathFind.m_vMoveStartTile.y), hInstance.m_vPosition) > 30f)
			{
				hInstance.SetState(MiniGameMaze.CharacterLorenzo.State.Pathfind);
			}
			switch (this.MoveByPath(hInstance, ref hInstance.m_pathFind, num7, fDeltaTime))
			{
			case MiniGameMaze.PathFindMoveResult.NextPathIndex:
				if (!flag)
				{
					this.GetTileFromPosition(hInstance.m_vPosition, out num, out num2);
					int num8;
					int num9;
					this.GetTileFromPosition_Center(this.m_hLorelei.m_vPosition, out num8, out num9);
					MiniGameMaze.Direction direction2;
					if (this.TryPathFind(pathfindMode, num, num2, num8, num9, ref hInstance.m_pathFind, out direction2))
					{
						hInstance.m_nDirection = (hInstance.m_nNextDirection = direction2);
						return;
					}
				}
				break;
			case MiniGameMaze.PathFindMoveResult.PathComplete:
				hInstance.m_fMovementTime = 0f;
				hInstance.SetState(MiniGameMaze.CharacterLorenzo.State.Pathfind);
				return;
			case MiniGameMaze.PathFindMoveResult.MoveBlocked:
				if (!flag)
				{
					hInstance.SetState(MiniGameMaze.CharacterLorenzo.State.RemoveWall);
					return;
				}
				hInstance.SetState(MiniGameMaze.CharacterLorenzo.State.Pathfind);
				return;
			default:
				return;
			}
			break;
		}
		case MiniGameMaze.CharacterLorenzo.State.RemoveWall:
			if (this.m_map.CanMoveInDir(hInstance.m_nDirection, num, num2))
			{
				if (flag)
				{
					hInstance.m_fLifeTime = Mathf.Min(hInstance.m_fLifeTime, (float)lorenzoLevelSettings.maxLifeTime - 0.2f);
				}
				hInstance.SetState(MiniGameMaze.CharacterLorenzo.State.Move);
				return;
			}
			if (hInstance.m_fStateTime > this.config.lorenzo.openWallWaitTime)
			{
				if (flag)
				{
					hInstance.m_fLifeTime = Mathf.Min(hInstance.m_fLifeTime, (float)lorenzoLevelSettings.maxLifeTime - 0.2f);
				}
				this.Game_OpenPath(hInstance.m_nDirection, num, num2);
				hInstance.SetState(MiniGameMaze.CharacterLorenzo.State.Move);
				return;
			}
			break;
		case MiniGameMaze.CharacterLorenzo.State.Respawn:
			if (hInstance.m_fStateTime > this.config.lorenzo.despawnWaitTime)
			{
				this.SpawnLorenzo(hInstance, hInstance.m_vSpawnTileBase.x, hInstance.m_vSpawnTileBase.y);
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x06001614 RID: 5652 RVA: 0x000C1FBC File Offset: 0x000C01BC
	private MiniGameMaze.PathFindMoveResult MoveByPath(MiniGameMaze.CharacterBase hCharacter, ref MiniGameMaze.PathFindingHelper hHelper, float fCurrentSpeed, float fDeltaTime)
	{
		Vector2 vector;
		this.SetPositionFromTile(hHelper.m_vMoveTargetTile.x, hHelper.m_vMoveTargetTile.y, out vector);
		if (Vector2.Distance(vector, hCharacter.m_vPosition) < 0.15f)
		{
			hCharacter.m_vPosition = vector;
			hHelper.m_hTileCoords[hHelper.m_nNextTileIndex].Get(ref hHelper.m_vMoveStartTile);
			hHelper.m_nNextTileIndex++;
			if (hHelper.m_nNextTileIndex == hHelper.m_hTileCoords.Count)
			{
				return MiniGameMaze.PathFindMoveResult.PathComplete;
			}
			hHelper.m_hTileCoords[hHelper.m_nNextTileIndex].Get(ref hHelper.m_vMoveTargetTile);
			return MiniGameMaze.PathFindMoveResult.NextPathIndex;
		}
		else
		{
			if (hHelper.m_nNextTileIndex == 1)
			{
				Vector2 vector2;
				this.SetPositionFromTile(hHelper.m_vMoveStartTile.x, hHelper.m_vMoveStartTile.y, out vector2);
				MiniGameMaze.Direction direction = MiniGameMaze.Direction.None;
				if (hHelper.m_vMoveStartTile.x != hHelper.m_vMoveTargetTile.x)
				{
					float num = hCharacter.m_vPosition.y - vector2.y;
					if (Mathf.Abs(num) < 0.15f)
					{
						hCharacter.m_vPosition.y = vector2.y;
					}
					else if (num < 0f)
					{
						direction = MiniGameMaze.Direction.Down;
						hCharacter.m_vPosition.y = hCharacter.m_vPosition.y + Mathf.Min(Mathf.Abs(num), fCurrentSpeed);
					}
					else
					{
						direction = MiniGameMaze.Direction.Up;
						hCharacter.m_vPosition.y = hCharacter.m_vPosition.y - Mathf.Min(Mathf.Abs(num), fCurrentSpeed);
					}
				}
				else if (hHelper.m_vMoveStartTile.y != hHelper.m_vMoveTargetTile.y)
				{
					float num2 = hCharacter.m_vPosition.x - vector2.x;
					if (Mathf.Abs(num2) < 0.15f)
					{
						hCharacter.m_vPosition.x = vector2.x;
					}
					else if (num2 < 0f)
					{
						direction = MiniGameMaze.Direction.Right;
						hCharacter.m_vPosition.x = hCharacter.m_vPosition.x + Mathf.Min(Mathf.Abs(num2), fCurrentSpeed);
					}
					else
					{
						direction = MiniGameMaze.Direction.Left;
						hCharacter.m_vPosition.x = hCharacter.m_vPosition.x - Mathf.Min(Mathf.Abs(num2), fCurrentSpeed);
					}
				}
				if (direction != MiniGameMaze.Direction.None)
				{
					hCharacter.m_fMovementTime += fDeltaTime;
					hCharacter.m_nDirection = (hCharacter.m_nNextDirection = direction);
					return MiniGameMaze.PathFindMoveResult.Moving;
				}
			}
			float num3 = vector.x - hCharacter.m_vPosition.x;
			float num4 = vector.y - hCharacter.m_vPosition.y;
			MiniGameMaze.Direction direction2 = MiniGameMaze.Direction.None;
			if (Mathf.Abs(num3) > Mathf.Abs(num4))
			{
				if (num3 != 0f)
				{
					direction2 = ((num3 < 0f) ? MiniGameMaze.Direction.Left : MiniGameMaze.Direction.Right);
				}
			}
			else if (num4 != 0f)
			{
				direction2 = ((num4 < 0f) ? MiniGameMaze.Direction.Up : MiniGameMaze.Direction.Down);
			}
			hCharacter.m_nDirection = (hCharacter.m_nNextDirection = direction2);
			Vector2 vector3;
			this.GetMovedPosition(hCharacter.m_vPosition, hCharacter.m_nDirection, fCurrentSpeed, out vector3);
			Vector2 vector4 = MiniGameMaze.ClampPosition(hCharacter.m_nDirection, vector3, vector);
			hCharacter.m_fMovementTime += fDeltaTime;
			if (vector4 == vector)
			{
				hCharacter.m_vPosition = vector4;
				hHelper.m_hTileCoords[hHelper.m_nNextTileIndex].Get(ref hHelper.m_vMoveStartTile);
				hHelper.m_nNextTileIndex++;
				if (hHelper.m_nNextTileIndex == hHelper.m_hTileCoords.Count)
				{
					return MiniGameMaze.PathFindMoveResult.PathComplete;
				}
				hHelper.m_hTileCoords[hHelper.m_nNextTileIndex].Get(ref hHelper.m_vMoveTargetTile);
				return MiniGameMaze.PathFindMoveResult.NextPathIndex;
			}
			else
			{
				if (vector3 == hCharacter.m_vPosition)
				{
					return MiniGameMaze.PathFindMoveResult.MoveBlocked;
				}
				hCharacter.m_vPosition = vector3;
				return MiniGameMaze.PathFindMoveResult.Moving;
			}
		}
	}

	// Token: 0x06001615 RID: 5653 RVA: 0x000C2330 File Offset: 0x000C0530
	private bool TryPathFind(MiniGameMaze.PathfindMode nMode, int nStartX, int nStartY, int nTargetX, int nTargetY, ref MiniGameMaze.PathFindingHelper hPathFinding, out MiniGameMaze.Direction nNextDirection)
	{
		bool flag = (nMode & MiniGameMaze.PathfindMode.AllowPartial) > MiniGameMaze.PathfindMode.Normal;
		nMode &= (MiniGameMaze.PathfindMode)(-17);
		bool flag2 = false;
		nNextDirection = MiniGameMaze.Direction.None;
		MiniGameMaze.TileCoord tileCoord = new MiniGameMaze.TileCoord(nStartX, nStartY);
		MiniGameMaze.TileCoord tileCoord2 = new MiniGameMaze.TileCoord(nTargetX, nTargetY);
		if (nMode != MiniGameMaze.PathfindMode.Normal)
		{
			if (nMode == MiniGameMaze.PathfindMode.Lorenzo)
			{
				flag2 = this.m_map.AStarPathFind_Lorenzo(tileCoord, tileCoord2, MiniGameMaze.l_hSharedPathFindTileCoordList, flag);
			}
		}
		else
		{
			flag2 = this.m_map.AStarPathFind(tileCoord, tileCoord2, MiniGameMaze.l_hSharedPathFindTileCoordList, flag);
		}
		if (flag2)
		{
			SGHelpers.Swap<List<MiniGameMaze.TileCoord>>(ref MiniGameMaze.l_hSharedPathFindTileCoordList, ref hPathFinding.m_hTileCoords);
			hPathFinding.m_hTileCoords.Add(tileCoord);
			hPathFinding.m_hTileCoords.Reverse();
			hPathFinding.m_nNextTileIndex = 1;
			hPathFinding.m_hTileCoords[0].Get(ref hPathFinding.m_vMoveStartTile);
			hPathFinding.m_hTileCoords[1].Get(ref hPathFinding.m_vMoveTargetTile);
			if (hPathFinding.m_vMoveStartTile != hPathFinding.m_vMoveTargetTile)
			{
				if (hPathFinding.m_vMoveTargetTile.x != hPathFinding.m_vMoveStartTile.x)
				{
					nNextDirection = ((hPathFinding.m_vMoveTargetTile.x < hPathFinding.m_vMoveStartTile.x) ? MiniGameMaze.Direction.Left : MiniGameMaze.Direction.Right);
				}
				else if (hPathFinding.m_vMoveTargetTile.y != hPathFinding.m_vMoveStartTile.y)
				{
					nNextDirection = ((hPathFinding.m_vMoveTargetTile.y < hPathFinding.m_vMoveStartTile.y) ? MiniGameMaze.Direction.Up : MiniGameMaze.Direction.Down);
				}
			}
		}
		return flag2;
	}

	// Token: 0x06001616 RID: 5654 RVA: 0x000C2498 File Offset: 0x000C0698
	private int OnLastPickupPicked(MiniGameMaze.PickupType nPickupType, int x, int y)
	{
		int num = 0;
		switch (nPickupType)
		{
		case MiniGameMaze.PickupType.Dollar:
			this.m_nNumPickedLastDollar++;
			break;
		case MiniGameMaze.PickupType.Coffee:
			this.m_fNextCoffeeSpawnTime = this.config.coffeesRandomSpawnTime.GetRandom() + this.m_fCoffeeTimer;
			break;
		case MiniGameMaze.PickupType.Glasses:
			if (!this.m_hGlassesMusic.IsPlaying())
			{
				this.m_hGlassesMusic.PlayPreset(this.config.glassesMusic, false, 0.1f);
				this.m_hIngameMusic.Pause(0.1f);
			}
			this.m_fLoreleiInvincibleTimer = -1f;
			this.m_fGlassesTimer = (float)this.GetCurrentLevelSettings().pickups.glassesTime;
			if (this.m_sessionState.m_nNumScoreGlasses < this.GetCurrentLevelSettings().pickups.glassesMaxSpawnCount)
			{
				this.m_fNextGlassesSpawnTime = this.config.glassesRandomSpawnTime.GetRandom() + this.m_fGlassesTimer;
			}
			this.invertColorsPost.enabled = true;
			break;
		case MiniGameMaze.PickupType.Rose:
			if (this.m_nPickedRosesSequence < this.config.rosePickupSounds.Length)
			{
				this.PlayAudioPreset(this.config.rosePickupSounds[this.m_nPickedRosesSequence], true);
			}
			this.m_nPickedRosesSequence++;
			if (this.m_nPickedRosesSequence == 1)
			{
				if (!this.m_hRoseMusic.IsPlaying())
				{
					this.m_hRoseMusic.PlayPreset(this.config.roseMusic, false, 0f);
				}
				this.m_fRosesTimer = this.config.roseTime;
				this.m_fGameplayPause = this.config.roseFirstPickupPauseTime;
				this.SpawnNextRose(x, y);
			}
			else
			{
				if (this.m_nPickedRosesSequence == this.config.rosesToPickup)
				{
					this.m_hRoseMusic.Stop(0.1f);
					if (this.m_nLevelSpawnedInitialRoses < this.GetCurrentLevelSettings().pickups.rosesMaxSpawnCount)
					{
						this.m_fNextRoseSpawnTime = this.config.roseRandomSpawnTime.GetRandom();
					}
					this.SpawnDisc();
				}
				else
				{
					this.SpawnNextRose(x, y);
				}
				this.m_fGameplayPause = this.config.rosePickupPauseTime;
			}
			break;
		case MiniGameMaze.PickupType.Eye:
			this.m_nGraveMissionState = MiniGameMaze.GraveMissionState.Active;
			this.PlayAudioPreset(this.config.graveMissionStart, true);
			if (this.config.breakAllWindowsOnLastEye && (this.m_nWindowsState == MiniGameMaze.WindowsState.Whole || this.m_nWindowsState == MiniGameMaze.WindowsState.Reparing))
			{
				this.PlayAudioPreset(this.config.windowBreakOnEyesSound, true);
				this.SetWindowsState(MiniGameMaze.WindowsState.Breaking);
			}
			if (this.CharacterActiveOnLevel(MiniGameMaze.CharacterID.Ghost))
			{
				if (this.m_hGhost.m_bDead)
				{
					this.m_hGhost.m_vPosition.x = -1f;
					int num2;
					int num3;
					this.GetTileFromPosition(this.m_hLorelei.m_vPosition, out num2, out num3);
					switch (this.config.ghost.graveOpenSpawnMode)
					{
					case MiniGameMazeConfig.GraveOpenSpawnMode.Grave:
						this.m_hGhost.m_vPosition = new Vector2((float)(7 * this.config.tileSize.x), (float)(7 * this.config.tileSize.y));
						break;
					case MiniGameMazeConfig.GraveOpenSpawnMode.RandomWindow:
					{
						int num4 = global::UnityEngine.Random.Range(0, this.m_hWindowTiles.Length);
						MiniGameMaze.TileCoord tileCoord = this.m_hWindowTiles[num4];
						this.m_hGhost.m_vPosition = new Vector2((float)(tileCoord.x * this.config.tileSize.x), (float)(tileCoord.y * this.config.tileSize.y));
						break;
					}
					case MiniGameMazeConfig.GraveOpenSpawnMode.ClosestWindow:
					{
						MiniGameMaze.TileCoord tileCoord2 = this.m_hWindowTiles[0];
						float num5 = Vector2.Distance(new Vector2((float)num2, (float)num3), new Vector2((float)tileCoord2.x, (float)tileCoord2.y));
						int i = 1;
						int num6 = this.m_hWindowTiles.Length;
						while (i < num6)
						{
							MiniGameMaze.TileCoord tileCoord3 = this.m_hWindowTiles[i];
							float num7 = Vector2.Distance(new Vector2((float)num2, (float)num3), new Vector2((float)tileCoord3.x, (float)tileCoord3.y));
							if (num7 < num5)
							{
								num5 = num7;
								tileCoord2 = tileCoord3;
							}
							i++;
						}
						this.m_hGhost.m_vPosition = new Vector2((float)(tileCoord2.x * this.config.tileSize.x), (float)(tileCoord2.y * this.config.tileSize.y));
						break;
					}
					}
					if (this.m_hGhost.m_vPosition.x >= 0f)
					{
						this.m_hGhost.m_bDead = false;
						this.m_hGhost.SetState(MiniGameMaze.CharacterGhost.State.Spawn);
					}
				}
				else
				{
					this.m_hGhost.SetState(MiniGameMaze.CharacterGhost.State.Chasing);
				}
			}
			break;
		}
		return num;
	}

	// Token: 0x06001617 RID: 5655 RVA: 0x000C2948 File Offset: 0x000C0B48
	private void SetWindowsState(MiniGameMaze.WindowsState nState)
	{
		this.m_nWindowsState = nState;
		this.m_fWindowsStateTime = 0f;
		switch (this.m_nWindowsState)
		{
		case MiniGameMaze.WindowsState.Whole:
			this.m_nActiveWindowTiles = (MiniGameMazeMap.WindowTiles)(-1);
			return;
		case MiniGameMaze.WindowsState.Breaking:
			this.m_nActiveWindowTiles = MiniGameMazeMap.WindowTiles.None;
			return;
		case MiniGameMaze.WindowsState.Broken:
			this.m_nActiveWindowTiles = MiniGameMazeMap.WindowTiles.None;
			return;
		case MiniGameMaze.WindowsState.Reparing:
			this.PlayAudioPreset(this.config.windowRepairSound, true);
			this.m_nActiveWindowTiles = MiniGameMazeMap.WindowTiles.None;
			return;
		default:
			return;
		}
	}

	// Token: 0x06001618 RID: 5656 RVA: 0x000C29B6 File Offset: 0x000C0BB6
	private void AddScore(int nPoints)
	{
		int nScore = this.m_nScore;
		this.m_nScore += nPoints;
		this.RecalculateMovementSpeedModifier();
	}

	// Token: 0x06001619 RID: 5657 RVA: 0x000C29D3 File Offset: 0x000C0BD3
	private void RecalculateMovementSpeedModifier()
	{
		this.m_fMovementSpeedModifier = 0f;
	}

	// Token: 0x0600161A RID: 5658 RVA: 0x000C29E0 File Offset: 0x000C0BE0
	private static MiniGameMaze.TileInfo TileInfoFromPickupType(MiniGameMaze.PickupType nType)
	{
		switch (nType)
		{
		case MiniGameMaze.PickupType.Key:
			return MiniGameMaze.TileInfo.HasKey;
		case MiniGameMaze.PickupType.Dollar:
			return MiniGameMaze.TileInfo.HasDollar;
		case MiniGameMaze.PickupType.Coffee:
			return MiniGameMaze.TileInfo.HasCoffee;
		case MiniGameMaze.PickupType.Disc:
			return MiniGameMaze.TileInfo.HasDisc;
		case MiniGameMaze.PickupType.Glasses:
			return MiniGameMaze.TileInfo.HasGlasses;
		case MiniGameMaze.PickupType.Rose:
			return MiniGameMaze.TileInfo.HasRose;
		case MiniGameMaze.PickupType.Eye:
			return MiniGameMaze.TileInfo.HasEye;
		default:
			return MiniGameMaze.TileInfo.None;
		}
	}

	// Token: 0x0600161B RID: 5659 RVA: 0x000C2A3C File Offset: 0x000C0C3C
	private void AddPickup(MiniGameMaze.PickupType nType, int nTileX, int nTileY)
	{
		MiniGameMaze.Pickup pickup = default(MiniGameMaze.Pickup);
		pickup.m_nPickupType = nType;
		pickup.m_nTileX = nTileX;
		pickup.m_nTileY = nTileY;
		this.m_hPickups.Add(pickup);
		this.m_map.ChangeTileInfo(pickup.m_nTileX, pickup.m_nTileY, MiniGameMaze.TileInfoFromPickupType(nType), true);
		this.m_hNumPickupsOnField[(int)nType]++;
	}

	// Token: 0x0600161C RID: 5660 RVA: 0x000C2AA4 File Offset: 0x000C0CA4
	private void UpdatePopUps(float fDeltaTime)
	{
		for (int i = this.m_hScorePopups.Count - 1; i >= 0; i--)
		{
			MiniGameMaze.ScorePopUp scorePopUp = this.m_hScorePopups[i];
			scorePopUp.m_fLifeTime += fDeltaTime;
			if (scorePopUp.m_fLifeTime > this.config.popupScoreTime)
			{
				this.m_hScorePopups.RemoveAt(i);
			}
			else
			{
				this.m_hScorePopups[i] = scorePopUp;
			}
		}
	}

	// Token: 0x0600161D RID: 5661 RVA: 0x000C2B10 File Offset: 0x000C0D10
	private void AddScorePopup(int nScore, Vector2 vGamePlayPosition)
	{
		if (nScore == 0)
		{
			return;
		}
		MiniGameMaze.ScorePopUp scorePopUp = default(MiniGameMaze.ScorePopUp);
		scorePopUp.m_nScore = nScore;
		scorePopUp.m_vPosition = new Vector2Int((int)vGamePlayPosition.x + this.config.playingFieldPosition.x + this.config.tileSize.x / 2 - 1, (int)vGamePlayPosition.y + this.config.playingFieldPosition.y + 1);
		this.m_hScorePopups.Add(scorePopUp);
	}

	// Token: 0x0600161E RID: 5662 RVA: 0x000C2B94 File Offset: 0x000C0D94
	private void ApplyDefaults(MiniGameMaze.CharacterBase hCharacter)
	{
		MiniGameMazeConfig.CharacterLevelSettingsCommon characterLevelSettingsCommon;
		if (this.config.GetCharacterSetting<MiniGameMazeConfig.CharacterLevelSettingsCommon>(hCharacter.m_nCharacter, this.m_nLevel, out characterLevelSettingsCommon))
		{
			hCharacter.m_fBaseMovementSpeed = characterLevelSettingsCommon.movementSpeed;
		}
	}

	// Token: 0x0600161F RID: 5663 RVA: 0x000C2BC8 File Offset: 0x000C0DC8
	public override void OnInit()
	{
		base.gameObject.SetActive(false);
		this.invertColorsPost.enabled = false;
		this.m_hCommandBuffer = new CommandBuffer();
		this.m_map.Init(this.config.numTiles.x, this.config.numTiles.y, this.config.tileSize.x, this.config.tileSize.y, this.config);
		this.m_hWindowTiles[0] = new MiniGameMaze.TileCoord(0, 0);
		this.m_hWindowTiles[1] = new MiniGameMaze.TileCoord(this.config.numTiles.x - 1, 0);
		this.m_hWindowTiles[2] = new MiniGameMaze.TileCoord(0, this.config.numTiles.y - 1);
		this.m_hWindowTiles[3] = new MiniGameMaze.TileCoord(this.config.numTiles.x - 1, this.config.numTiles.y - 1);
	}

	// Token: 0x06001620 RID: 5664 RVA: 0x000C2CF1 File Offset: 0x000C0EF1
	private void OnDestroy()
	{
		if (this.m_hCommandBuffer != null)
		{
			this.m_hCommandBuffer.Dispose();
			this.m_hCommandBuffer = null;
		}
	}

	// Token: 0x06001621 RID: 5665 RVA: 0x000C2D10 File Offset: 0x000C0F10
	public override void OnReset(bool bLoadState)
	{
		this.m_hIngameMusic.Stop(0f);
		this.m_hMenuMusic.Stop(0f);
		this.m_hGlassesMusic.Stop(0f);
		this.m_hRoseMusic.Stop(0f);
		this.StopIngameSFX(0f);
		this.invertColorsPost.enabled = false;
		if (!bLoadState)
		{
			this.m_hHighScores.Clear();
		}
	}

	// Token: 0x06001622 RID: 5666 RVA: 0x000C2D82 File Offset: 0x000C0F82
	public override void OnActivate()
	{
		this.m_nState = MiniGameMaze.MiniGameState.Off;
		base.gameObject.SetActive(true);
		this.gameCamera.AddCommandBuffer(CameraEvent.AfterForwardOpaque, this.m_hCommandBuffer);
	}

	// Token: 0x06001623 RID: 5667 RVA: 0x000C2DAC File Offset: 0x000C0FAC
	public override void OnDeactivate()
	{
		this.gameCamera.RemoveCommandBuffer(CameraEvent.AfterForwardOpaque, this.m_hCommandBuffer);
		base.gameObject.SetActive(false);
		this.m_hIngameMusic.Stop(0f);
		this.m_hMenuMusic.Stop(0f);
		this.m_hGlassesMusic.Stop(0f);
		this.m_hRoseMusic.Stop(0f);
		this.StopIngameSFX(0f);
	}

	// Token: 0x06001624 RID: 5668 RVA: 0x000C2E23 File Offset: 0x000C1023
	private void OnDisable()
	{
		if (this.m_hCommandBuffer != null)
		{
			this.gameCamera.RemoveCommandBuffer(CameraEvent.AfterForwardOpaque, this.m_hCommandBuffer);
		}
	}

	// Token: 0x06001625 RID: 5669 RVA: 0x000C2E40 File Offset: 0x000C1040
	public override bool IsFinished()
	{
		return this.m_nState == MiniGameMaze.MiniGameState.ShutOff;
	}

	// Token: 0x06001626 RID: 5670 RVA: 0x000C2E4B File Offset: 0x000C104B
	public override void OnUpdate(float fDeltaTime)
	{
		this.m_fStateTime += fDeltaTime;
		this.DoUpdate(fDeltaTime);
		this.PrepareFrame();
	}

	// Token: 0x06001627 RID: 5671 RVA: 0x000C2E68 File Offset: 0x000C1068
	private void DoUpdate(float fDeltaTime)
	{
		bool actionDown = FuzzyGameState.LoreleiState.l_hLoreleiInput.GetActionDown(LoreleiInput.Action.Interact);
		switch (this.m_nState)
		{
		case MiniGameMaze.MiniGameState.Off:
			this.GotoState(MiniGameMaze.MiniGameState.Menu);
			return;
		case MiniGameMaze.MiniGameState.Menu:
			this.Menu_Loop(fDeltaTime);
			return;
		case MiniGameMaze.MiniGameState.PauseMenu:
			this.PauseMenu_Loop(fDeltaTime, actionDown);
			return;
		case MiniGameMaze.MiniGameState.GameOver:
			if (actionDown)
			{
				this.PlayAudioPreset(this.config.menu.selectSound, false);
				this.GotoState(MiniGameMaze.MiniGameState.Menu);
				return;
			}
			break;
		case MiniGameMaze.MiniGameState.Gameplay:
		{
			this.m_fGameplayStateTime += fDeltaTime;
			this.UpdatePopUps(fDeltaTime);
			if (this.m_fGameplayPause >= 0f)
			{
				this.m_fGameplayPause -= fDeltaTime;
				fDeltaTime = 0f;
			}
			if (this.config.freezeOnScorePopup && this.m_hScorePopups.Count > 0)
			{
				fDeltaTime = 0f;
			}
			switch (this.m_nGameplayState)
			{
			case MiniGameMaze.GameplayState.Intro:
			{
				bool flag = false;
				if (this.m_fGameplayStateTime > this.config.ingameUI.loreleiWaitBeforeEnter)
				{
					Vector2 positionFromTile = this.GetPositionFromTile(7, -1);
					positionFromTile.y -= 1f;
					Vector2 positionFromTile2 = this.GetPositionFromTile(7, 0);
					float num = this.m_fGameplayStateTime - this.config.ingameUI.loreleiWaitBeforeEnter;
					float num2 = this.config.ingameUI.levelTime + this.config.ingameUI.getReadyTime - this.config.ingameUI.loreleiWaitBeforeEnter;
					this.m_hLorelei.m_nDirection = MiniGameMaze.Direction.Down;
					this.m_hLorelei.m_vPosition = Vector2.Lerp(positionFromTile, positionFromTile2, num / num2);
					if (num > num2)
					{
						flag = true;
						this.m_hLorelei.m_nDirection = (this.m_hLorelei.m_nNextDirection = MiniGameMaze.Direction.None);
						this.m_hLorelei.m_fMovementTime = 0f;
					}
					else
					{
						this.m_hLorelei.m_fMovementTime = num;
					}
				}
				else
				{
					this.m_hLorelei.m_nDirection = MiniGameMaze.Direction.Down;
				}
				if (flag && this.m_fGameplayStateTime > this.config.ingameUI.levelTime + this.config.ingameUI.getReadyTime + this.config.ingameUI.goTime)
				{
					this.GotoGameplayState(MiniGameMaze.GameplayState.Normal);
				}
				break;
			}
			case MiniGameMaze.GameplayState.Normal:
				if (actionDown)
				{
					this.GotoState(MiniGameMaze.MiniGameState.PauseMenu);
					return;
				}
				break;
			case MiniGameMaze.GameplayState.CompleteGraveMission:
				if (this.Game_UpdateAnimateGraveCompletion())
				{
					this.m_hGhost.m_bDead = true;
					this.m_hGhost.m_bIsLoreleiStuckKiller = false;
					this.m_nGraveMissionState = MiniGameMaze.GraveMissionState.Completed;
					this.GotoGameplayState(MiniGameMaze.GameplayState.LevelComplete);
				}
				break;
			case MiniGameMaze.GameplayState.LevelComplete:
				this.Game_UpdateScoreMenuState(fDeltaTime, actionDown);
				if (this.m_nScoreMenuState == MiniGameMaze.ScoreMenuState.Done && actionDown)
				{
					if (this.IsGameCompleted())
					{
						this.GotoState(MiniGameMaze.MiniGameState.GameOver);
					}
					else
					{
						this.GotoGameplayState(MiniGameMaze.GameplayState.Intro);
					}
				}
				break;
			case MiniGameMaze.GameplayState.LifeLost:
				if (this.m_fLifeLostTransitionTriggerTime < 0f && this.m_fGameplayStateTime >= this.config.loreleiDeathAnimationPreFreezeTime + this.config.loreleiDeathAnimationTime + this.config.loreleiDeathAnimationPostFreezeFrameTime)
				{
					this.m_fLifeLostTransitionTriggerTime = this.m_fGameplayStateTime;
				}
				if (this.m_fLifeLostTransitionTriggerTime >= 0f && this.m_fGameplayStateTime - this.m_fLifeLostTransitionTriggerTime > this.config.lifeLostBlackTransitionTime)
				{
					if (this.m_nLives < 0)
					{
						this.GotoState(MiniGameMaze.MiniGameState.GameOver);
					}
					else
					{
						this.GotoGameplayState(MiniGameMaze.GameplayState.Intro);
					}
				}
				break;
			}
			MiniGameMaze.GameplayState nGameplayState = this.m_nGameplayState;
			if (nGameplayState != MiniGameMaze.GameplayState.Normal)
			{
				return;
			}
			this.Game_Loop(fDeltaTime);
			return;
		}
		case MiniGameMaze.MiniGameState.HighScoreMenu:
			this.HighScoreMenu_Loop(fDeltaTime, actionDown);
			break;
		default:
			return;
		}
	}

	// Token: 0x06001628 RID: 5672 RVA: 0x000C31D8 File Offset: 0x000C13D8
	private void PrepareFrame()
	{
		if (this.config == null || this.config.material == null)
		{
			return;
		}
		this.m_mParentTransform = base.transform.localToWorldMatrix;
		this.m_hCommandBuffer.Clear();
		MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
		switch (this.m_nState)
		{
		case MiniGameMaze.MiniGameState.Off:
			break;
		case MiniGameMaze.MiniGameState.Menu:
			this.Menu_PrepareFrame(shared);
			return;
		case MiniGameMaze.MiniGameState.PauseMenu:
			this.PauseMenu_PrepareFrame(shared);
			return;
		case MiniGameMaze.MiniGameState.GameOver:
			this.Draw_GameOverScreen(shared);
			return;
		case MiniGameMaze.MiniGameState.Gameplay:
			this.Game_PrepareFrame(shared);
			if (this.m_nGameplayState == MiniGameMaze.GameplayState.LevelComplete && this.m_fGameplayStateTime < this.config.graveCompleteFlashTime)
			{
				SGHelpers.Rendering.TempMaterialBlock.GetShared().SetTexture(SGShaderParam.MainTex, SGHelpers.Rendering.Textures.GetWhiteTextureFullAlpha());
				this.m_hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMesh(), this.m_mParentTransform * Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(180f, 180f, 1f)), this.config.material, 0, 0, shared);
				return;
			}
			break;
		case MiniGameMaze.MiniGameState.HighScoreMenu:
			this.HighScoreMenu_PrepareFrame(shared);
			break;
		default:
			return;
		}
	}

	// Token: 0x06001629 RID: 5673 RVA: 0x000C32F4 File Offset: 0x000C14F4
	private void GotoState(MiniGameMaze.MiniGameState nState)
	{
		bool flag = this.m_nState == MiniGameMaze.MiniGameState.PauseMenu;
		bool flag2 = this.m_nState == MiniGameMaze.MiniGameState.HighScoreMenu;
		this.m_fStateTime = 0f;
		this.m_nState = nState;
		switch (this.m_nState)
		{
		case MiniGameMaze.MiniGameState.Menu:
			this.m_hIngameMusic.Stop(0.1f);
			this.m_hRoseMusic.Stop(0.1f);
			this.m_hGlassesMusic.Stop(0.1f);
			this.m_hGlassesMusicWarning.Stop(0.1f);
			this.StopIngameSFX(0.1f);
			this.m_hMenuNavigator.SetNumOptions(0, 3);
			if (!flag2)
			{
				this.m_hMenuNavigator.SetSelectedIndex(0);
			}
			if (!this.m_hMenuMusic.IsPlaying())
			{
				this.m_hMenuMusic.PlayPreset(this.config.menu.menuMusic, true, 0f);
				return;
			}
			break;
		case MiniGameMaze.MiniGameState.PauseMenu:
			if (this.m_hRoseMusic.IsPlaying())
			{
				this.m_hRoseMusic.Pause(0f);
			}
			if (this.m_hGlassesMusic.IsPlaying())
			{
				this.m_hGlassesMusic.Pause(0f);
			}
			if (this.m_hGlassesMusicWarning.IsPlaying())
			{
				this.m_hGlassesMusicWarning.Pause(0f);
			}
			if (this.m_hIngameMusic.IsPlaying())
			{
				this.m_hIngameMusic.Pause(0f);
			}
			this.PauseIngameSFX();
			this.invertColorsPost.enabled = false;
			this.m_hMenuNavigator.SetNumOptions(0, 2);
			this.m_hMenuNavigator.SetSelectedIndex(0);
			return;
		case MiniGameMaze.MiniGameState.GameOver:
			this.AddHighScore(this.m_nScore, this.m_nLevel + 1);
			this.m_hIngameMusic.Stop(0.1f);
			this.m_hGlassesMusic.Stop(0.1f);
			this.m_hGlassesMusicWarning.Stop(0.1f);
			this.m_hRoseMusic.Stop(0.1f);
			if (!this.IsGameCompleted())
			{
				this.PlayAudioPreset(this.config.gameOverSound, false);
				return;
			}
			this.PlayAudioPreset(this.config.finalScoreSound, false);
			break;
		case MiniGameMaze.MiniGameState.Gameplay:
			if (!flag)
			{
				this.m_hMenuMusic.Stop(0.1f);
				this.Game_InitGameSession();
				return;
			}
			this.invertColorsPost.enabled = this.AreGlassesActivated();
			return;
		default:
			return;
		}
	}

	// Token: 0x0600162A RID: 5674 RVA: 0x000C3530 File Offset: 0x000C1730
	private void Menu_Loop(float fDeltaTime)
	{
		if (this.m_hMenuNavigator.Update(fDeltaTime))
		{
			this.PlayAudioPreset(this.config.menu.navigateSound, false);
		}
		if (FuzzyGameState.LoreleiState.l_hLoreleiInput != null && FuzzyGameState.LoreleiState.l_hLoreleiInput.GetActionDown(LoreleiInput.Action.Interact))
		{
			switch (this.m_hMenuNavigator.GetSelectedIndex())
			{
			case 0:
				this.GotoState(MiniGameMaze.MiniGameState.Gameplay);
				this.PlayAudioPreset(this.config.menu.newGameSound, false);
				return;
			case 1:
				this.GotoState(MiniGameMaze.MiniGameState.HighScoreMenu);
				this.PlayAudioPreset(this.config.menu.selectSound, false);
				return;
			case 2:
				this.GotoState(MiniGameMaze.MiniGameState.ShutOff);
				this.PlayAudioPreset(this.config.menu.selectSound, false);
				break;
			default:
				return;
			}
		}
	}

	// Token: 0x0600162B RID: 5675 RVA: 0x000C35F4 File Offset: 0x000C17F4
	private void Menu_PrepareFrame(MaterialPropertyBlock hSharedBlock)
	{
		this.DrawMenuSpriteAt(this.config.menu.logoSprite, this.config.menu.logoPosY, hSharedBlock, false, false, false);
		this.DrawMenuSpriteAt(this.config.menu.newGame, this.config.menu.newGamePosY, hSharedBlock, this.m_hMenuNavigator.GetSelectedIndex() == 0, false, false);
		this.DrawMenuSpriteAt(this.config.menu.highscore, this.config.menu.highscorePosY, hSharedBlock, this.m_hMenuNavigator.GetSelectedIndex() == 1, false, false);
		this.DrawMenuSpriteAt(this.config.menu.quit, this.config.menu.quitPosY, hSharedBlock, this.m_hMenuNavigator.GetSelectedIndex() == 2, false, false);
		this.DrawMenuSpriteAt(this.config.menu.copyright, this.config.menu.copyrightPosY, hSharedBlock, false, false, false);
	}

	// Token: 0x0600162C RID: 5676 RVA: 0x000C36FC File Offset: 0x000C18FC
	private void PauseMenu_Loop(float fDeltaTime, bool bInteractButtonDown)
	{
		if (this.m_hMenuNavigator.Update(fDeltaTime))
		{
			this.PlayAudioPreset(this.config.menu.navigateSound, false);
		}
		if (bInteractButtonDown)
		{
			int selectedIndex = this.m_hMenuNavigator.GetSelectedIndex();
			if (selectedIndex == 0)
			{
				this.GotoState(MiniGameMaze.MiniGameState.Gameplay);
				this.PlayAudioPreset(this.config.menu.selectSound, false);
				if (!this.m_hGlassesMusic.IsPaused() && !this.m_hGlassesMusicWarning.IsPaused())
				{
					this.m_hIngameMusic.Resume(0f);
				}
				this.m_hRoseMusic.Resume(0f);
				this.m_hGlassesMusic.Resume(0f);
				this.m_hGlassesMusicWarning.Resume(0f);
				this.ResumeIngameSFX();
				return;
			}
			if (selectedIndex != 1)
			{
				return;
			}
			this.GotoState(MiniGameMaze.MiniGameState.Menu);
			this.PlayAudioPreset(this.config.menu.selectSound, false);
		}
	}

	// Token: 0x0600162D RID: 5677 RVA: 0x000C37E8 File Offset: 0x000C19E8
	private void PauseMenu_PrepareFrame(MaterialPropertyBlock hSharedBlock)
	{
		int selectedIndex = this.m_hMenuNavigator.GetSelectedIndex();
		this.DrawMenuSpriteAt(this.config.pauseMenu.resumeGame, this.config.pauseMenu.resumeGameY, hSharedBlock, selectedIndex == 0, false, false);
		this.DrawMenuSpriteAt(this.config.pauseMenu.quitGame, this.config.pauseMenu.quitGameY, hSharedBlock, selectedIndex == 1, false, false);
	}

	// Token: 0x0600162E RID: 5678 RVA: 0x000C385B File Offset: 0x000C1A5B
	private float GetCoffeeSpeedup()
	{
		if (this.IsCaffeinated())
		{
			return (float)this.config.coffeeSpeedupPercent / 100f;
		}
		return 0f;
	}

	// Token: 0x0600162F RID: 5679 RVA: 0x000C387D File Offset: 0x000C1A7D
	private bool IsCaffeinated()
	{
		return this.m_fCoffeeTimer >= 0f;
	}

	// Token: 0x06001630 RID: 5680 RVA: 0x000C388F File Offset: 0x000C1A8F
	private bool AreGlassesActivated()
	{
		return this.m_fGlassesTimer >= 0f;
	}

	// Token: 0x06001631 RID: 5681 RVA: 0x000C38A4 File Offset: 0x000C1AA4
	private void Game_Loop(float fDeltaTime)
	{
		this.UpdateIngameSFX();
		if (this.m_fGlassesTimer >= 0f)
		{
			float fGlassesTimer = this.m_fGlassesTimer;
			this.m_fGlassesTimer -= fDeltaTime;
			if (fGlassesTimer > this.config.glassesMusicWarningTime && this.m_fGlassesTimer <= this.config.glassesMusicWarningTime)
			{
				this.m_hGlassesMusic.Stop(0.1f);
				this.m_hGlassesMusicWarning.PlayPreset(this.config.glassesMusicWarning, false, 0.1f);
			}
			if (this.m_fGlassesTimer < 0f)
			{
				this.invertColorsPost.enabled = false;
				this.m_hGlassesMusicWarning.Stop(0.1f);
				this.m_hIngameMusic.Resume(0.1f);
			}
		}
		if (!this.m_hGlassesMusicWarning.IsPlaying())
		{
			this.m_hGlassesMusicWarning.Stop(0f);
		}
		if (this.m_fRosesTimer >= 0f)
		{
			this.m_fRosesTimer -= fDeltaTime;
			if (this.m_fRosesTimer < 0f)
			{
				this.DespawnPickups(MiniGameMaze.PickupType.Rose);
				this.m_nPickedRosesSequence = 0;
				this.m_hRoseMusic.Stop(0.1f);
			}
		}
		if (this.m_fCoffeeTimer >= 0f)
		{
			this.m_fCoffeeTimer -= fDeltaTime;
			float fCoffeeTimer = this.m_fCoffeeTimer;
		}
		if (this.m_fLoreleiInvincibleTimer >= 0f)
		{
			this.m_fLoreleiInvincibleTimer -= fDeltaTime;
		}
		this.Game_UpdateWindowsState(fDeltaTime);
		if (!this.AreGlassesActivated())
		{
			if (this.m_map.UpdateMapModifiers(fDeltaTime, this))
			{
				this.PlayAudioPreset(this.config.openedWallsCloseSound, true);
			}
		}
		else
		{
			this.m_map.UpdateOpeningDoors(fDeltaTime, this);
		}
		if (this.m_hNumPickupsOnField[4] == 0 && this.m_fNextGlassesSpawnTime >= 0f)
		{
			this.m_fNextGlassesSpawnTime -= fDeltaTime;
			if (this.m_fNextGlassesSpawnTime < 0f)
			{
				this.SpawnGlasses();
			}
		}
		if (this.m_fNextCoffeeSpawnTime >= 0f)
		{
			this.m_fNextCoffeeSpawnTime -= fDeltaTime;
			if (this.m_fNextCoffeeSpawnTime < 0f)
			{
				this.SpawnCoffee();
			}
		}
		if (this.m_hNumPickupsOnField[5] == 0 && this.m_fNextRoseSpawnTime >= 0f)
		{
			this.m_fNextRoseSpawnTime -= fDeltaTime;
			if (this.m_fNextRoseSpawnTime < 0f)
			{
				this.SpawnInitalRose();
			}
		}
		if (fDeltaTime != 0f)
		{
			this.Game_UpdateInput(fDeltaTime);
		}
		this.Game_UpdateMovement(fDeltaTime);
		if (this.m_hActiveLorenzos.Count > 0 || this.m_sessionState.m_nNumGameplayKeys > 0 || !this.m_hGhost.m_bDead)
		{
			this.m_fNextCheckLoreleiStuckTime = -1f;
			this.m_fLoreleiStuckTime = 0f;
		}
		else if (this.m_fNextCheckLoreleiStuckTime < 0f)
		{
			this.m_fNextCheckLoreleiStuckTime = 1f;
		}
		if (this.m_fNextCheckLoreleiStuckTime >= 0f)
		{
			this.m_fNextCheckLoreleiStuckTime -= fDeltaTime;
			if (this.m_fNextCheckLoreleiStuckTime < 0f)
			{
				this.m_fNextCheckLoreleiStuckTime = 1f;
				int num;
				int num2;
				this.GetTileFromPosition_Center(this.m_hLorelei.m_vPosition, out num, out num2);
				if (this.m_map.IsLoreleiStuck(new MiniGameMaze.TileCoord(num, num2)))
				{
					this.m_fLoreleiStuckTime += 1f;
				}
				else
				{
					this.m_fLoreleiStuckTime = 0f;
				}
				if (this.m_fLoreleiStuckTime >= this.config.loreleiStuckLorenzoSpawnTime)
				{
					if (this.config.loreleiStuckSpawnGhost)
					{
						if (this.m_hGhost.m_bDead)
						{
							this.m_hGhost.m_bDead = false;
							this.m_hGhost.SetState(MiniGameMaze.CharacterGhost.State.Spawn);
							this.m_hGhost.m_vPosition = new Vector2((float)(7 * this.config.tileSize.x), (float)(7 * this.config.tileSize.y));
						}
						else
						{
							this.m_hGhost.SetState(MiniGameMaze.CharacterGhost.State.Chasing);
						}
						this.m_hGhost.m_bIsLoreleiStuckKiller = true;
						return;
					}
					MiniGameMaze.CharacterLorenzo characterLorenzo = this.SpawnLorenzo(null, -1, -1);
					if (characterLorenzo != null)
					{
						characterLorenzo.m_bIsStuckLoreleiKiller = true;
					}
				}
			}
		}
	}

	// Token: 0x06001632 RID: 5682 RVA: 0x000C3C88 File Offset: 0x000C1E88
	private void DespawnPickups(MiniGameMaze.PickupType nType)
	{
		for (int i = this.m_hPickups.Count - 1; i >= 0; i--)
		{
			if (this.m_hPickups[i].m_nPickupType == nType)
			{
				this.m_hPickups.RemoveCyclicAt(i);
				this.m_hNumPickupsOnField[(int)nType]--;
			}
		}
	}

	// Token: 0x06001633 RID: 5683 RVA: 0x000C3CE0 File Offset: 0x000C1EE0
	private void Game_UpdateWindowsState(float fDeltaTime)
	{
		this.m_fWindowsStateTime += fDeltaTime;
		switch (this.m_nWindowsState)
		{
		case MiniGameMaze.WindowsState.Whole:
			break;
		case MiniGameMaze.WindowsState.Breaking:
			if (this.m_fWindowsStateTime > this.config.windowsAnimationTime)
			{
				this.SetWindowsState(MiniGameMaze.WindowsState.Broken);
				return;
			}
			break;
		case MiniGameMaze.WindowsState.Broken:
		{
			bool flag = this.m_nGraveMissionState == MiniGameMaze.GraveMissionState.NotActive;
			if (!flag && !this.config.breakAllWindowsOnLastEye)
			{
				flag = true;
			}
			if (flag && this.m_fWindowsStateTime > (float)this.GetCurrentLevelSettings().windowsRepairAfterTime)
			{
				this.SetWindowsState(MiniGameMaze.WindowsState.Reparing);
				return;
			}
			break;
		}
		case MiniGameMaze.WindowsState.Reparing:
			if (this.m_fWindowsStateTime > this.config.windowsAnimationTime)
			{
				this.SetWindowsState(MiniGameMaze.WindowsState.Whole);
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x06001634 RID: 5684 RVA: 0x000C3D8C File Offset: 0x000C1F8C
	private void UpdateInput_Analog()
	{
		this.m_nLastDigitalInput = MiniGameMaze.Direction.None;
		float num = SGFW.GameInput.GetAxis("HInput_MOVE", false);
		float num2 = SGFW.GameInput.GetAxis("VInput_MOVE", false);
		float num3 = Mathf.Abs(num);
		float num4 = Mathf.Abs(num2);
		if (num3 < this.config.deadZone)
		{
			num3 = (num = 0f);
		}
		if (num4 < this.config.deadZone)
		{
			num4 = (num2 = 0f);
		}
		if (num3 > 0f || num4 > 0f)
		{
			Vector2 vector = new Vector2(num, num2);
			vector.Normalize();
			float num5 = Vector2.SignedAngle(Vector2.up, vector);
			float num6 = Mathf.Abs(num5);
			if (num6 <= 45f)
			{
				this.m_hLorelei.m_nNextDirection = MiniGameMaze.Direction.Up;
				return;
			}
			if (num6 <= 135f)
			{
				this.m_hLorelei.m_nNextDirection = ((Mathf.Sign(num5) > 0f) ? MiniGameMaze.Direction.Left : MiniGameMaze.Direction.Right);
				return;
			}
			this.m_hLorelei.m_nNextDirection = MiniGameMaze.Direction.Down;
		}
	}

	// Token: 0x06001635 RID: 5685 RVA: 0x000C3E7C File Offset: 0x000C207C
	private void UpdateInput_Digital(float fDigitalX, float fDigitalY)
	{
		MiniGameMaze.Direction direction = MiniGameMaze.Direction.None;
		if (fDigitalX != 0f)
		{
			direction |= ((fDigitalX < 0f) ? MiniGameMaze.Direction.Left : MiniGameMaze.Direction.Right);
		}
		if (fDigitalY != 0f)
		{
			direction |= ((fDigitalY < 0f) ? MiniGameMaze.Direction.Down : MiniGameMaze.Direction.Up);
		}
		if (direction != MiniGameMaze.Direction.None && direction != this.m_nLastDigitalInput)
		{
			MiniGameMaze.Direction direction2 = direction & (MiniGameMaze.Direction)12;
			MiniGameMaze.Direction direction3 = direction & (MiniGameMaze.Direction)3;
			if (direction2 != MiniGameMaze.Direction.None && direction3 != MiniGameMaze.Direction.None)
			{
				MiniGameMaze.Direction direction4 = this.m_hLorelei.m_nNextDirection;
				MiniGameMaze.Direction direction5 = this.m_nLastDigitalInput & (MiniGameMaze.Direction)12;
				MiniGameMaze.Direction direction6 = this.m_nLastDigitalInput & (MiniGameMaze.Direction)3;
				if (direction2 == direction5)
				{
					direction4 = direction3;
				}
				else if (direction3 == direction6)
				{
					direction4 = direction2;
				}
				this.m_hLorelei.m_nNextDirection = direction4;
			}
			else
			{
				this.m_hLorelei.m_nNextDirection = direction;
			}
		}
		this.m_nLastDigitalInput = direction;
	}

	// Token: 0x06001636 RID: 5686 RVA: 0x000C3F28 File Offset: 0x000C2128
	private void Game_UpdateInput(float fDeltaTime)
	{
		float axis = SGFW.GameInput.GetAxis("HInput_D_MOVE", false);
		float axis2 = SGFW.GameInput.GetAxis("VInput_D_MOVE", false);
		if (Mathf.Abs(axis) > 0f || Mathf.Abs(axis2) > 0f)
		{
			this.UpdateInput_Digital(axis, axis2);
			return;
		}
		this.UpdateInput_Analog();
	}

	// Token: 0x06001637 RID: 5687 RVA: 0x000C3F80 File Offset: 0x000C2180
	private bool CanLoreleiDoTurn(float fDeltaTime, MiniGameMaze.Direction nNextDirection)
	{
		MiniGameMaze.Direction nDirection = this.m_hLorelei.m_nDirection;
		MiniGameMaze.Direction direction = nDirection;
		MiniGameMaze.CharacterID characterID = MiniGameMaze.CharacterID.Lorelei;
		if ((direction | nNextDirection) == MiniGameMaze.Direction.None)
		{
			return false;
		}
		if (nNextDirection == direction)
		{
			return false;
		}
		float num = 0f;
		if (characterID != MiniGameMaze.CharacterID.Lorelei)
		{
			if (characterID == MiniGameMaze.CharacterID.Rudi)
			{
				num += this.GetRudiSpeedup();
			}
		}
		else
		{
			num += this.GetCoffeeSpeedup();
		}
		float num2 = 1f + num + this.m_fMovementSpeedModifier;
		float num3 = this.m_hLorelei.m_fBaseMovementSpeed * num2 * fDeltaTime;
		bool flag = MiniGameMaze.IsHorizontal(nNextDirection);
		bool flag2 = MiniGameMaze.IsHorizontal(direction);
		Vector2 vPosition = this.m_hLorelei.m_vPosition;
		bool flag3 = nNextDirection == MiniGameMaze.Direction.None && direction == MiniGameMaze.Direction.None;
		MiniGameMaze.Direction direction2 = MiniGameMaze.Direction.None;
		if (!flag3 && flag != flag2)
		{
			int num4;
			int num5;
			this.GetTileFromPosition(vPosition, out num4, out num5);
			if (characterID == MiniGameMaze.CharacterID.Lorelei)
			{
				Vector2 vector;
				this.GetMovedPosition(vPosition, direction, num3, out vector);
				int num6 = Mathf.FloorToInt(vPosition.x);
				int num7 = Mathf.FloorToInt(vPosition.y);
				int num8 = Mathf.FloorToInt(vector.x);
				int num9 = Mathf.FloorToInt(vector.y);
				int num10 = Mathf.Min(num6, num8);
				int num11 = Mathf.Max(num6, num8);
				int num12 = Mathf.Min(num7, num9);
				int num13 = Mathf.Max(num7, num9);
				int num14 = num10;
				while (num14 <= num11 && direction2 == MiniGameMaze.Direction.None)
				{
					int num15 = num12;
					while (num15 <= num13 && direction2 == MiniGameMaze.Direction.None)
					{
						if (num14 % this.config.tileSize.x == 0 && num15 % this.config.tileSize.y == 0)
						{
							int num16 = num14 / this.config.tileSize.x;
							int num17 = num15 / this.config.tileSize.y;
							if (this.HasUnlockableDoor(nNextDirection & MiniGameMaze.Direction.Left, num16, num17))
							{
								direction2 = MiniGameMaze.Direction.Left;
							}
							if (this.HasUnlockableDoor(nNextDirection & MiniGameMaze.Direction.Right, num16, num17))
							{
								direction2 = MiniGameMaze.Direction.Right;
							}
							if (this.HasUnlockableDoor(nNextDirection & MiniGameMaze.Direction.Up, num16, num17))
							{
								direction2 = MiniGameMaze.Direction.Up;
							}
							if (this.HasUnlockableDoor(nNextDirection & MiniGameMaze.Direction.Down, num16, num17))
							{
								direction2 = MiniGameMaze.Direction.Down;
							}
							if (direction2 != MiniGameMaze.Direction.None)
							{
								vPosition.x = (float)(num16 * this.config.tileSize.x);
								vPosition.y = (float)(num17 * this.config.tileSize.y);
								direction = nNextDirection;
							}
						}
						num15++;
					}
					num14++;
				}
			}
			if (direction2 == MiniGameMaze.Direction.None)
			{
				Vector2 vector2;
				this.GetMovedPosition(vPosition, direction, num3, out vector2);
				if (flag2)
				{
					MiniGameMaze.Direction direction3 = nNextDirection & (MiniGameMaze.Direction)3;
					this.DoMoveTurn(ref direction, direction3, false, ref vPosition.x, ref num3, vector2.x, num4, num5, this.config.tileSize.x);
				}
				else
				{
					MiniGameMaze.Direction direction4 = nNextDirection & (MiniGameMaze.Direction)12;
					this.DoMoveTurn(ref direction, direction4, false, ref vPosition.y, ref num3, vector2.y, num4, num5, this.config.tileSize.y);
				}
			}
		}
		else
		{
			int num18;
			int num19;
			this.GetTileFromPosition_Center(vPosition, out num18, out num19);
			Vector2 vector3;
			this.GetMovedPosition(vPosition, direction, num3, out vector3);
			if (characterID == MiniGameMaze.CharacterID.Lorelei && vPosition == vector3)
			{
				int num20;
				int num21;
				this.GetTileFromPosition_Center(vPosition, out num20, out num21);
				this.HasUnlockableDoor(nNextDirection & MiniGameMaze.Direction.Left, num20, num21);
				this.HasUnlockableDoor(nNextDirection & MiniGameMaze.Direction.Right, num20, num21);
				this.HasUnlockableDoor(nNextDirection & MiniGameMaze.Direction.Up, num20, num21);
				this.HasUnlockableDoor(nNextDirection & MiniGameMaze.Direction.Down, num20, num21);
			}
			if (this.config.useNewTurnCode)
			{
				int num22;
				int num23;
				this.GetTileFromPosition(vPosition, out num22, out num23);
				int num24;
				this.GetTileFromPosition(vPosition + new Vector2((float)(this.config.tileSize.x - 1), 0f), out num24, out num23);
				int num25;
				this.GetTileFromPosition(vPosition, out num23, out num25);
				int num26;
				this.GetTileFromPosition(vPosition + new Vector2(0f, (float)(this.config.tileSize.y - 1)), out num23, out num26);
				switch (direction)
				{
				case MiniGameMaze.Direction.Up:
					if ((nNextDirection & MiniGameMaze.Direction.Down) != MiniGameMaze.Direction.None && this.m_map.CanMoveInDir(MiniGameMaze.Direction.Down, num18, num25))
					{
						bool flag4 = true;
						if (this.IsWindowTile(num18, num26) && !this.IsWindowActive(num18, num26))
						{
							flag4 = false;
						}
						if (flag4)
						{
							direction = MiniGameMaze.Direction.Down;
						}
					}
					break;
				case MiniGameMaze.Direction.Down:
					if ((nNextDirection & MiniGameMaze.Direction.Up) != MiniGameMaze.Direction.None && this.m_map.CanMoveInDir(MiniGameMaze.Direction.Up, num18, num26))
					{
						bool flag5 = true;
						if (this.IsWindowTile(num18, num25) && !this.IsWindowActive(num18, num25))
						{
							flag5 = false;
						}
						if (flag5)
						{
							direction = MiniGameMaze.Direction.Up;
						}
					}
					break;
				case (MiniGameMaze.Direction)3:
					break;
				case MiniGameMaze.Direction.Left:
					if ((nNextDirection & MiniGameMaze.Direction.Right) != MiniGameMaze.Direction.None && this.m_map.CanMoveInDir(MiniGameMaze.Direction.Right, num22, num19))
					{
						bool flag6 = true;
						if (this.IsWindowTile(num24, num19) && !this.IsWindowActive(num24, num19))
						{
							flag6 = false;
						}
						if (flag6)
						{
							direction = MiniGameMaze.Direction.Right;
						}
					}
					break;
				default:
					if (direction == MiniGameMaze.Direction.Right)
					{
						if ((nNextDirection & MiniGameMaze.Direction.Left) != MiniGameMaze.Direction.None && this.m_map.CanMoveInDir(MiniGameMaze.Direction.Left, num24, num19))
						{
							bool flag7 = true;
							if (this.IsWindowTile(num22, num19) && !this.IsWindowActive(num22, num19))
							{
								flag7 = false;
							}
							if (flag7)
							{
								direction = MiniGameMaze.Direction.Left;
							}
						}
					}
					break;
				}
			}
			else if (this.m_map.CanMoveInDir(nNextDirection & MiniGameMaze.Direction.Left, num18, num19))
			{
				direction = MiniGameMaze.Direction.Left;
			}
			else if (this.m_map.CanMoveInDir(nNextDirection & MiniGameMaze.Direction.Right, num18, num19))
			{
				direction = MiniGameMaze.Direction.Right;
			}
			else if (this.m_map.CanMoveInDir(nNextDirection & MiniGameMaze.Direction.Up, num18, num19))
			{
				direction = MiniGameMaze.Direction.Up;
			}
			else if (this.m_map.CanMoveInDir(nNextDirection & MiniGameMaze.Direction.Down, num18, num19))
			{
				direction = MiniGameMaze.Direction.Down;
			}
		}
		Vector2 positionFromTile;
		this.GetMovedPosition(vPosition, direction, num3, out positionFromTile);
		if (characterID == MiniGameMaze.CharacterID.Lorelei)
		{
			MiniGameMaze.TileCoord tileCoord = default(MiniGameMaze.TileCoord);
			this.GetTileFromPosition_Center(positionFromTile, out tileCoord.x, out tileCoord.y);
			MiniGameMaze.TileCoord tileCoord2;
			if (this.GetWindowTeleport(direction, tileCoord, out tileCoord2))
			{
				positionFromTile = this.GetPositionFromTile(tileCoord2.x, tileCoord2.y);
			}
		}
		return vPosition != positionFromTile && nDirection != direction;
	}

	// Token: 0x06001638 RID: 5688 RVA: 0x000C4564 File Offset: 0x000C2764
	private bool GetWindowTeleport(MiniGameMaze.Direction nDirection, MiniGameMaze.TileCoord teleportStart, out MiniGameMaze.TileCoord teleportTarget)
	{
		teleportTarget = teleportStart;
		MiniGameMaze.TileCoord tileCoord = new MiniGameMaze.TileCoord(0, 0);
		MiniGameMaze.TileCoord tileCoord2 = new MiniGameMaze.TileCoord(this.config.numTiles.x - 1, 0);
		MiniGameMaze.TileCoord tileCoord3 = new MiniGameMaze.TileCoord(0, this.config.numTiles.y - 1);
		MiniGameMaze.TileCoord tileCoord4 = new MiniGameMaze.TileCoord(this.config.numTiles.x - 1, this.config.numTiles.y - 1);
		if (teleportStart.Compare(ref tileCoord))
		{
			if (nDirection == MiniGameMaze.Direction.Left)
			{
				if (this.IsWindowActive(tileCoord2))
				{
					teleportTarget = tileCoord2;
				}
			}
			else if (nDirection == MiniGameMaze.Direction.Up && this.IsWindowActive(tileCoord3))
			{
				teleportTarget = tileCoord3;
			}
		}
		else if (teleportStart.Compare(ref tileCoord2))
		{
			if (nDirection == MiniGameMaze.Direction.Right)
			{
				if (this.IsWindowActive(tileCoord))
				{
					teleportTarget = tileCoord;
				}
			}
			else if (nDirection == MiniGameMaze.Direction.Up && this.IsWindowActive(tileCoord4))
			{
				teleportTarget = tileCoord4;
			}
		}
		else if (teleportStart.Compare(ref tileCoord3))
		{
			if (nDirection == MiniGameMaze.Direction.Left)
			{
				if (this.IsWindowActive(tileCoord4))
				{
					teleportTarget = tileCoord4;
				}
			}
			else if (nDirection == MiniGameMaze.Direction.Down && this.IsWindowActive(tileCoord))
			{
				teleportTarget = tileCoord;
			}
		}
		else if (teleportStart.Compare(ref tileCoord4))
		{
			if (nDirection == MiniGameMaze.Direction.Right)
			{
				if (this.IsWindowActive(tileCoord3))
				{
					teleportTarget = tileCoord3;
				}
			}
			else if (nDirection == MiniGameMaze.Direction.Down && this.IsWindowActive(tileCoord2))
			{
				teleportTarget = tileCoord2;
			}
		}
		return !teleportStart.Compare(ref teleportTarget);
	}

	// Token: 0x06001639 RID: 5689 RVA: 0x000C46EA File Offset: 0x000C28EA
	private bool IsLoreleiInvincible()
	{
		return this.m_fLoreleiInvincibleTimer >= 0f;
	}

	// Token: 0x0600163A RID: 5690 RVA: 0x000C46FC File Offset: 0x000C28FC
	public static MiniGameMaze.Direction GetOpposite(MiniGameMaze.Direction nDir)
	{
		switch (nDir)
		{
		case MiniGameMaze.Direction.Up:
			return MiniGameMaze.Direction.Down;
		case MiniGameMaze.Direction.Down:
			return MiniGameMaze.Direction.Up;
		case (MiniGameMaze.Direction)3:
			break;
		case MiniGameMaze.Direction.Left:
			return MiniGameMaze.Direction.Right;
		default:
			if (nDir == MiniGameMaze.Direction.Right)
			{
				return MiniGameMaze.Direction.Left;
			}
			break;
		}
		return MiniGameMaze.Direction.None;
	}

	// Token: 0x0600163B RID: 5691 RVA: 0x000C4728 File Offset: 0x000C2928
	private bool Game_RenzoTryRandomShot(MiniGameMazeConfig.RenzoLevelSettings hRenzoSettings)
	{
		if (this.m_hRenzo.m_nWalkedTiles >= this.m_hRenzo.m_nNextRandomShotTileCount)
		{
			this.m_hRenzo.m_nNextRandomShotTileCount = this.m_hRenzo.m_nWalkedTiles + Mathf.RoundToInt(hRenzoSettings.randomShotMoveDelay.GetRandom());
			int num = global::UnityEngine.Random.Range(1, 101);
			if (hRenzoSettings.randomShotChance > 0 && num <= hRenzoSettings.randomShotChance)
			{
				int num2;
				int num3;
				this.GetTileFromPosition_Center(this.m_hRenzo.m_vPosition, out num2, out num3);
				if (!this.m_map.CanMoveInDir(this.m_hRenzo.m_nDirection, num2, num3))
				{
					this.m_hRenzo.m_nDirection = MiniGameMaze.GetOpposite(this.m_hRenzo.m_nDirection);
					if (!this.m_map.CanMoveInDir(this.m_hRenzo.m_nDirection, num2, num3))
					{
						if (MiniGameMaze.IsHorizontal(this.m_hRenzo.m_nDirection))
						{
							this.m_hRenzo.m_nDirection = MiniGameMaze.Direction.Up;
						}
						else
						{
							this.m_hRenzo.m_nDirection = MiniGameMaze.Direction.Left;
						}
						if (!this.m_map.CanMoveInDir(this.m_hRenzo.m_nDirection, num2, num3))
						{
							this.m_hRenzo.m_nDirection = MiniGameMaze.GetOpposite(this.m_hRenzo.m_nDirection);
						}
					}
				}
				this.m_hRenzo.m_nRandomShotsTaken = 0;
				this.m_hRenzo.m_nNumRandomShots = Mathf.RoundToInt(hRenzoSettings.randomShotCount.GetRandom());
				this.m_hRenzo.SetState(MiniGameMaze.CharacterRenzo.State.RandomPreShoot);
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600163C RID: 5692 RVA: 0x000C4898 File Offset: 0x000C2A98
	private void Game_UpdateRenzo(float fDeltaTime)
	{
		MiniGameMazeConfig.RenzoLevelSettings renzoLevelSettings;
		if (!this.config.GetCharacterSetting<MiniGameMazeConfig.RenzoLevelSettings>(MiniGameMaze.CharacterID.Renzo, this.m_nLevel, out renzoLevelSettings))
		{
			return;
		}
		int num;
		int num2;
		this.GetTileFromPosition_Center(this.m_hRenzo.m_vPosition, out num, out num2);
		if (this.m_hRenzo.m_nState == MiniGameMaze.CharacterRenzo.State.Spawn)
		{
			if (this.m_hRenzo.m_fStateTime <= this.config.renzo.spawnWaitTime)
			{
				this.m_hRenzo.m_fStateTime += fDeltaTime;
				return;
			}
			this.m_hRenzo.SetState(MiniGameMaze.CharacterRenzo.State.Idle);
			this.m_hRenzo.m_nNextRandomShotTileCount = this.m_hRenzo.m_nWalkedTiles + Mathf.RoundToInt(renzoLevelSettings.randomShotMoveDelay.GetRandom());
		}
		if (this.m_hRenzo.m_nState == MiniGameMaze.CharacterRenzo.State.Idle)
		{
			this.m_hRenzo.m_fStateTime = 0f;
			int num3 = (num + global::UnityEngine.Random.Range(2, 15)) % 15;
			int num4 = (num2 + global::UnityEngine.Random.Range(2, 15)) % 15;
			MiniGameMaze.Direction direction;
			if (this.TryPathFind(MiniGameMaze.PathfindMode.AllowPartial, num, num2, num3, num4, ref this.m_hRenzo.m_pathFind, out direction))
			{
				this.m_hRenzo.m_nDirection = (this.m_hRenzo.m_nNextDirection = direction);
				this.m_hRenzo.SetState(MiniGameMaze.CharacterRenzo.State.Move);
			}
		}
		int num5;
		int num6;
		this.GetTileFromPosition_Center(this.m_hLorelei.m_vPosition, out num5, out num6);
		if (!this.m_hRenzo.IsInSpecialState())
		{
			MiniGameMaze.Direction direction2;
			if (this.m_hRenzo.m_pathFind.GetCurrentDirection(out direction2))
			{
				this.m_hRenzo.m_nNextDirection = direction2;
			}
			if (num5 == num || num6 == num2)
			{
				MiniGameMaze.Direction direction3 = this.CheckVisibility(this.m_hRenzo.m_nDirection | MiniGameMaze.GetOpposite(this.m_hRenzo.m_nDirection), num, num2, num5, num6);
				if (direction3 != MiniGameMaze.Direction.None)
				{
					this.m_hRenzo.m_nDirection = (this.m_hRenzo.m_nNextDirection = direction3);
					this.m_hRenzo.SetState(MiniGameMaze.CharacterRenzo.State.PreShoot);
				}
			}
		}
		this.m_hRenzo.m_fStateTime += fDeltaTime;
		switch (this.m_hRenzo.m_nState)
		{
		case MiniGameMaze.CharacterRenzo.State.Move:
		{
			this.m_hRenzo.m_nDirection = this.m_hRenzo.m_nNextDirection;
			float num7 = 0f;
			float num8 = 1f + num7 + this.m_fMovementSpeedModifier;
			float num9 = this.m_hRenzo.m_fBaseMovementSpeed * num8 * fDeltaTime;
			switch (this.MoveByPath(this.m_hRenzo, ref this.m_hRenzo.m_pathFind, num9, fDeltaTime))
			{
			case MiniGameMaze.PathFindMoveResult.NextPathIndex:
				this.m_hRenzo.m_nWalkedTiles++;
				this.Game_RenzoTryRandomShot(renzoLevelSettings);
				return;
			case MiniGameMaze.PathFindMoveResult.PathComplete:
				this.m_hRenzo.m_fMovementTime = 0f;
				this.m_hRenzo.m_nWalkedTiles++;
				if (!this.Game_RenzoTryRandomShot(renzoLevelSettings))
				{
					this.m_hRenzo.SetState(MiniGameMaze.CharacterRenzo.State.Idle);
					return;
				}
				break;
			case MiniGameMaze.PathFindMoveResult.MoveBlocked:
				this.m_hRenzo.m_fMovementTime = 0f;
				this.m_hRenzo.SetState(MiniGameMaze.CharacterRenzo.State.Idle);
				return;
			default:
				return;
			}
			break;
		}
		case MiniGameMaze.CharacterRenzo.State.PreShoot:
			if (this.m_hRenzo.m_fStateTime > this.config.renzo.shootChargeTime)
			{
				this.m_hRenzo.SetState(MiniGameMaze.CharacterRenzo.State.Shoot);
				this.m_hBullets.Add(new MiniGameMaze.Bullet(this.m_hRenzo.m_nDirection, this.m_hRenzo.m_vPosition));
				this.PlayAudioPreset(this.config.renzo.shootSound, true);
				return;
			}
			break;
		case MiniGameMaze.CharacterRenzo.State.Shoot:
			if (this.m_hRenzo.m_fStateTime > this.config.renzo.shootWaitTime)
			{
				this.m_hRenzo.SetState(MiniGameMaze.CharacterRenzo.State.Idle);
				return;
			}
			break;
		case MiniGameMaze.CharacterRenzo.State.RandomPreShoot:
			if (this.m_hRenzo.m_fStateTime > this.config.renzo.shootChargeTime)
			{
				this.m_hRenzo.SetState(MiniGameMaze.CharacterRenzo.State.RandomShoot);
				this.m_hBullets.Add(new MiniGameMaze.Bullet(this.m_hRenzo.m_nDirection, this.m_hRenzo.m_vPosition));
				this.PlayAudioPreset(this.config.renzo.shootSound, true);
				return;
			}
			break;
		case MiniGameMaze.CharacterRenzo.State.RandomShoot:
			if (this.m_hRenzo.m_fStateTime > this.config.renzo.shootWaitTime)
			{
				this.m_hRenzo.m_nRandomShotsTaken++;
				if (this.m_hRenzo.m_nRandomShotsTaken >= this.m_hRenzo.m_nNumRandomShots)
				{
					this.m_hRenzo.SetState(MiniGameMaze.CharacterRenzo.State.Idle);
					return;
				}
				this.m_hRenzo.SetState(MiniGameMaze.CharacterRenzo.State.RandomPreShoot);
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x0600163D RID: 5693 RVA: 0x000C4CF4 File Offset: 0x000C2EF4
	private Vector2Int GetRenzoSpawnTile(int nSection)
	{
		List<MiniGameMaze.TileCoord> list = MiniGameMaze.l_hTempTileCoords;
		List<MiniGameMaze.TileCoord> list2 = MiniGameMaze.l_hTempTileCoords2;
		MiniGameMaze.l_hTempTileCoords.Clear();
		list2.Clear();
		list2.Add(new MiniGameMaze.TileCoord(10, 3));
		list2.Add(new MiniGameMaze.TileCoord(10, 4));
		list2.Add(new MiniGameMaze.TileCoord(2, 5));
		list2.Add(new MiniGameMaze.TileCoord(3, 5));
		list2.Add(new MiniGameMaze.TileCoord(4, 5));
		list2.Add(new MiniGameMaze.TileCoord(2, 6));
		list2.Add(new MiniGameMaze.TileCoord(3, 6));
		list2.Add(new MiniGameMaze.TileCoord(4, 6));
		list2.Add(new MiniGameMaze.TileCoord(7, 5));
		list2.Add(new MiniGameMaze.TileCoord(8, 5));
		list2.Add(new MiniGameMaze.TileCoord(9, 5));
		list2.Add(new MiniGameMaze.TileCoord(7, 6));
		list2.Add(new MiniGameMaze.TileCoord(8, 6));
		list2.Add(new MiniGameMaze.TileCoord(9, 6));
		list2.Add(new MiniGameMaze.TileCoord(7, 7));
		list2.Add(new MiniGameMaze.TileCoord(8, 7));
		list2.Add(new MiniGameMaze.TileCoord(9, 7));
		list2.Add(new MiniGameMaze.TileCoord(7, 8));
		list2.Add(new MiniGameMaze.TileCoord(8, 8));
		list2.Add(new MiniGameMaze.TileCoord(9, 8));
		list2.Add(new MiniGameMaze.TileCoord(7, 9));
		list2.Add(new MiniGameMaze.TileCoord(8, 9));
		list2.Add(new MiniGameMaze.TileCoord(9, 9));
		list2.Add(new MiniGameMaze.TileCoord(10, 5));
		list2.Add(new MiniGameMaze.TileCoord(11, 5));
		list2.Add(new MiniGameMaze.TileCoord(12, 5));
		list2.Add(new MiniGameMaze.TileCoord(10, 6));
		list2.Add(new MiniGameMaze.TileCoord(11, 6));
		list2.Add(new MiniGameMaze.TileCoord(2, 10));
		list2.Add(new MiniGameMaze.TileCoord(3, 10));
		list2.Add(new MiniGameMaze.TileCoord(4, 10));
		list2.Add(new MiniGameMaze.TileCoord(2, 11));
		list2.Add(new MiniGameMaze.TileCoord(3, 11));
		list2.Add(new MiniGameMaze.TileCoord(4, 11));
		list2.Add(new MiniGameMaze.TileCoord(4, 12));
		list2.Add(new MiniGameMaze.TileCoord(5, 10));
		list2.Add(new MiniGameMaze.TileCoord(6, 10));
		list2.Add(new MiniGameMaze.TileCoord(7, 10));
		list2.Add(new MiniGameMaze.TileCoord(8, 10));
		list2.Add(new MiniGameMaze.TileCoord(9, 10));
		list2.Add(new MiniGameMaze.TileCoord(5, 11));
		list2.Add(new MiniGameMaze.TileCoord(6, 11));
		list2.Add(new MiniGameMaze.TileCoord(7, 11));
		list2.Add(new MiniGameMaze.TileCoord(8, 11));
		list2.Add(new MiniGameMaze.TileCoord(9, 11));
		list2.Add(new MiniGameMaze.TileCoord(7, 12));
		list2.Add(new MiniGameMaze.TileCoord(8, 12));
		list2.Add(new MiniGameMaze.TileCoord(9, 12));
		list2.Add(new MiniGameMaze.TileCoord(10, 10));
		list2.Add(new MiniGameMaze.TileCoord(11, 10));
		list2.Add(new MiniGameMaze.TileCoord(12, 10));
		list2.Add(new MiniGameMaze.TileCoord(13, 10));
		list2.Add(new MiniGameMaze.TileCoord(10, 11));
		list2.Add(new MiniGameMaze.TileCoord(11, 11));
		list2.Add(new MiniGameMaze.TileCoord(12, 11));
		list2.Add(new MiniGameMaze.TileCoord(13, 11));
		list2.Add(new MiniGameMaze.TileCoord(10, 12));
		list2.Add(new MiniGameMaze.TileCoord(11, 12));
		int i = 0;
		int count = list2.Count;
		while (i < count)
		{
			this.m_map.ChangeTileInfo(list2[i], MiniGameMaze.TileInfo.Invalid, true);
			i++;
		}
		this.m_map.GetFreeTilesInSection(MiniGameMaze.l_hTempTileCoords, nSection);
		int j = 0;
		int count2 = list2.Count;
		while (j < count2)
		{
			this.m_map.ChangeTileInfo(list2[j], MiniGameMaze.TileInfo.Invalid, false);
			j++;
		}
		list2.Clear();
		Vector2Int vector2Int = new Vector2Int(this.config.numTiles.x - 1, 5);
		if (list.Count > 0)
		{
			MiniGameMaze.TileCoord tileCoord = list[global::UnityEngine.Random.Range(0, list.Count)];
			vector2Int.x = tileCoord.x;
			vector2Int.y = tileCoord.y;
		}
		return vector2Int;
	}

	// Token: 0x0600163E RID: 5694 RVA: 0x000C5112 File Offset: 0x000C3312
	private void Game_OpenPath(MiniGameMaze.Direction nDirection, int nTileX, int nTileY)
	{
		if (this.m_map.OpenPath(nDirection, nTileX, nTileY, false, this.config))
		{
			this.PlayAudioPreset(this.config.openedWallsOpenSound, true);
		}
	}

	// Token: 0x0600163F RID: 5695 RVA: 0x000C5140 File Offset: 0x000C3340
	private MiniGameMaze.Direction CheckVisibility(MiniGameMaze.Direction nDirection, int nTileX, int nTileY, int nCheckTileX, int nCheckTileY)
	{
		MiniGameMaze.Direction direction = MiniGameMaze.Direction.None;
		int num;
		int num2;
		int num3;
		int num4;
		this.m_map.GetMinMaxTilesMovement(nTileX, nTileY, out num, out num2, out num3, out num4);
		if ((nDirection & (MiniGameMaze.Direction)12) != MiniGameMaze.Direction.None && nTileY == nCheckTileY && nCheckTileX >= num && nCheckTileX <= num2)
		{
			if ((nDirection & MiniGameMaze.Direction.Left) != MiniGameMaze.Direction.None && nCheckTileX < nTileX && nCheckTileX >= num)
			{
				direction |= MiniGameMaze.Direction.Left;
			}
			if ((nDirection & MiniGameMaze.Direction.Right) != MiniGameMaze.Direction.None && nCheckTileX > nTileX && nCheckTileX <= num2)
			{
				direction |= MiniGameMaze.Direction.Right;
			}
		}
		if ((nDirection & (MiniGameMaze.Direction)3) != MiniGameMaze.Direction.None && nTileX == nCheckTileX && nCheckTileY >= num3 && nCheckTileX <= num4)
		{
			if ((nDirection & MiniGameMaze.Direction.Up) != MiniGameMaze.Direction.None && nCheckTileY < nTileY && nCheckTileY >= num3)
			{
				direction |= MiniGameMaze.Direction.Up;
			}
			if ((nDirection & MiniGameMaze.Direction.Down) != MiniGameMaze.Direction.None && nCheckTileY > nTileY && nCheckTileY <= num4)
			{
				direction |= MiniGameMaze.Direction.Down;
			}
		}
		return direction;
	}

	// Token: 0x06001640 RID: 5696 RVA: 0x000C51DC File Offset: 0x000C33DC
	private void Game_UpdateRudi(float fDeltaTime)
	{
		MiniGameMazeConfig.RudiLevelSettings rudiLevelSettings;
		if (!this.config.GetCharacterSetting<MiniGameMazeConfig.RudiLevelSettings>(MiniGameMaze.CharacterID.Rudi, this.m_nLevel, out rudiLevelSettings))
		{
			return;
		}
		if (this.config.rudi.searchEnabled)
		{
			this.m_hRudi.m_fTimeSinceSearch += fDeltaTime;
		}
		else
		{
			this.m_hRudi.m_fTimeSinceSearch = -1f;
		}
		int num;
		int num2;
		this.GetTileFromPosition_Center(this.m_hRudi.m_vPosition, out num, out num2);
		int num3;
		int num4;
		this.GetTileFromPosition_Center(this.m_hLorelei.m_vPosition, out num3, out num4);
		if (this.m_hRudi.m_nState == MiniGameMaze.CharacterRudi.State.Idle)
		{
			this.m_hRudi.m_fStateTime = 0f;
			MiniGameMaze.Direction direction;
			if (this.m_hRudi.m_fTimeSinceSearch > this.config.rudi.searchCoolDown && Vector2.Distance(new Vector2((float)num, (float)num2), new Vector2((float)num3, (float)num4)) < (float)rudiLevelSettings.searchWithinTiles && this.TryPathFind(MiniGameMaze.PathfindMode.AllowPartial, num, num2, num3, num4, ref this.m_hRudi.m_pathFind, out direction))
			{
				this.PlayAudioPreset(this.config.rudi.sniffSound, true);
				this.m_hRudi.SetState(MiniGameMaze.CharacterRudi.State.LoreleiDetectSniff);
			}
			if (this.m_hRudi.m_nState == MiniGameMaze.CharacterRudi.State.Idle)
			{
				int num5 = (num + global::UnityEngine.Random.Range(2, 15)) % 15;
				int num6 = (num2 + global::UnityEngine.Random.Range(2, 15)) % 15;
				MiniGameMaze.Direction direction2;
				if (this.TryPathFind(MiniGameMaze.PathfindMode.AllowPartial, num, num2, num5, num6, ref this.m_hRudi.m_pathFind, out direction2))
				{
					this.m_hRudi.SetState(MiniGameMaze.CharacterRudi.State.Move);
				}
			}
		}
		if (this.m_hRudi.CanStartRush() && (num3 == num || num4 == num2))
		{
			MiniGameMaze.Direction direction3 = this.CheckVisibility(this.m_hRudi.m_nDirection, num, num2, num3, num4);
			switch (direction3)
			{
			case MiniGameMaze.Direction.Up:
				this.m_hRudi.BeginRush(num, num2, num, -1);
				break;
			case MiniGameMaze.Direction.Down:
				this.m_hRudi.BeginRush(num, num2, num, this.config.numTiles.y);
				break;
			case (MiniGameMaze.Direction)3:
				break;
			case MiniGameMaze.Direction.Left:
				this.m_hRudi.BeginRush(num, num2, -1, num2);
				break;
			default:
				if (direction3 == MiniGameMaze.Direction.Right)
				{
					this.m_hRudi.BeginRush(num, num2, this.config.numTiles.x, num2);
				}
				break;
			}
			if (this.m_hRudi.m_nState == MiniGameMaze.CharacterRudi.State.PreRushBark)
			{
				this.PlayAudioPreset(this.config.rudi.barkSound, true);
			}
		}
		MiniGameMaze.Direction direction4;
		if (this.m_hRudi.m_pathFind.GetCurrentDirection(out direction4))
		{
			this.m_hRudi.m_nNextDirection = direction4;
		}
		this.m_hRudi.m_fStateTime += fDeltaTime;
		float rudiSpeedup = this.GetRudiSpeedup();
		float num7 = 1f + rudiSpeedup + this.m_fMovementSpeedModifier;
		float num8 = this.m_hRudi.m_fBaseMovementSpeed * num7 * fDeltaTime;
		if (this.m_hRudi.m_nState == MiniGameMaze.CharacterRudi.State.Search)
		{
			num8 = this.config.rudi.searchMovementSpeed * num7 * fDeltaTime;
		}
		switch (this.m_hRudi.m_nState)
		{
		case MiniGameMaze.CharacterRudi.State.Spawn:
			if (this.m_hRudi.m_fSpawnRoamWaitTime >= 0f)
			{
				this.m_hRudi.m_fSpawnRoamWaitTime -= fDeltaTime;
				if (this.m_hRudi.m_fSpawnRoamWaitTime < 0f)
				{
					this.m_hRudi.m_pathFind.m_vMoveTargetTile.y = -1;
					this.m_hRudi.m_pathFind.m_vMoveTargetTile.x = SGHelpers.GetNextRandomIndexNoRepeat(this.m_hRudi.m_pathFind.m_vMoveTargetTile.x, this.config.numTiles.x);
					if (this.m_hRudi.m_fSpawnCountDown < 0f)
					{
						this.m_hRudi.SetState(MiniGameMaze.CharacterRudi.State.GotoPlayfieldEntrance);
					}
				}
			}
			else
			{
				Vector2 positionFromTile = this.GetPositionFromTile(this.m_hRudi.m_pathFind.m_vMoveTargetTile.x, this.m_hRudi.m_pathFind.m_vMoveTargetTile.y);
				positionFromTile.y -= 1f;
				if (MiniGameMaze.MoveToward(ref this.m_hRudi.m_vPosition, positionFromTile, num8, out this.m_hRudi.m_nNextDirection, 0))
				{
					this.m_hRudi.m_fSpawnRoamWaitTime = this.config.rudi.spawnRoamWaitTime.GetRandom();
					this.m_hRudi.m_fMovementTime = 0f;
				}
				else
				{
					this.m_hRudi.m_fMovementTime += fDeltaTime;
				}
				this.m_hRudi.m_nDirection = this.m_hRudi.m_nNextDirection;
			}
			if (this.m_hRudi.m_fSpawnCountDown >= 0f)
			{
				this.m_hRudi.m_fSpawnCountDown -= fDeltaTime;
				return;
			}
			break;
		case MiniGameMaze.CharacterRudi.State.GotoPlayfieldEntrance:
		{
			Vector2 positionFromTile2 = this.GetPositionFromTile(7, -1);
			positionFromTile2.y -= 1f;
			if (MiniGameMaze.MoveToward(ref this.m_hRudi.m_vPosition, positionFromTile2, num8, out this.m_hRudi.m_nNextDirection, 0))
			{
				this.m_hRudi.SetState(MiniGameMaze.CharacterRudi.State.EnterPlayfield);
			}
			this.m_hRudi.m_fMovementTime += fDeltaTime;
			this.m_hRudi.m_nDirection = this.m_hRudi.m_nNextDirection;
			return;
		}
		case MiniGameMaze.CharacterRudi.State.EnterPlayfield:
		{
			Vector2 positionFromTile3 = this.GetPositionFromTile(7, 0);
			if (MiniGameMaze.MoveToward(ref this.m_hRudi.m_vPosition, positionFromTile3, num8, out this.m_hRudi.m_nNextDirection, 1))
			{
				this.m_hRudi.SetState(MiniGameMaze.CharacterRudi.State.Idle);
			}
			this.m_hRudi.m_fMovementTime += fDeltaTime;
			this.m_hRudi.m_nDirection = this.m_hRudi.m_nNextDirection;
			return;
		}
		case MiniGameMaze.CharacterRudi.State.Idle:
			break;
		case MiniGameMaze.CharacterRudi.State.Move:
		case MiniGameMaze.CharacterRudi.State.Search:
			this.m_hRudi.m_nDirection = this.m_hRudi.m_nNextDirection;
			switch (this.MoveByPath(this.m_hRudi, ref this.m_hRudi.m_pathFind, num8, fDeltaTime))
			{
			case MiniGameMaze.PathFindMoveResult.NextPathIndex:
				if (this.m_hRudi.m_nState == MiniGameMaze.CharacterRudi.State.Move && this.m_hRudi.m_fTimeSinceSearch > this.config.rudi.searchCoolDown)
				{
					int num9;
					int num10;
					this.GetTileFromPosition(this.m_hRudi.m_vPosition, out num9, out num10);
					MiniGameMaze.Direction direction5;
					if (Vector2.Distance(new Vector2((float)num9, (float)num10), new Vector2((float)num3, (float)num4)) < (float)rudiLevelSettings.searchWithinTiles && this.TryPathFind(MiniGameMaze.PathfindMode.AllowPartial, num9, num10, num3, num4, ref this.m_hRudi.m_pathFind, out direction5))
					{
						this.PlayAudioPreset(this.config.rudi.sniffSound, true);
						this.m_hRudi.SetState(MiniGameMaze.CharacterRudi.State.LoreleiDetectSniff);
						return;
					}
				}
				break;
			case MiniGameMaze.PathFindMoveResult.PathComplete:
			{
				this.m_hRudi.m_fMovementTime = 0f;
				int num11 = global::UnityEngine.Random.Range(1, 101);
				if (rudiLevelSettings.chanceOfSniff > 0 && num11 <= rudiLevelSettings.chanceOfSniff)
				{
					this.PlayAudioPreset(this.config.rudi.sniffSound, true);
					this.m_hRudi.SetState(MiniGameMaze.CharacterRudi.State.Sniff);
					return;
				}
				this.m_hRudi.SetState(MiniGameMaze.CharacterRudi.State.Idle);
				return;
			}
			case MiniGameMaze.PathFindMoveResult.MoveBlocked:
				this.m_hRudi.SetState(MiniGameMaze.CharacterRudi.State.Idle);
				return;
			default:
				return;
			}
			break;
		case MiniGameMaze.CharacterRudi.State.LoreleiDetectSniff:
			this.m_hRudi.m_fMovementTime += fDeltaTime;
			if (this.m_hRudi.m_fStateTime > this.config.rudi.sniffTime)
			{
				this.PlayAudioPreset(this.config.rudi.loreleiDetectSound, true);
				this.m_hRudi.SetState(MiniGameMaze.CharacterRudi.State.LoreleiDetect);
				return;
			}
			break;
		case MiniGameMaze.CharacterRudi.State.LoreleiDetect:
			this.m_hRudi.m_fMovementTime = 0f;
			if (this.m_hRudi.m_fStateTime > this.config.rudi.sniffTime)
			{
				this.m_hRudi.SetState(MiniGameMaze.CharacterRudi.State.Search);
			}
			break;
		case MiniGameMaze.CharacterRudi.State.Sniff:
			this.m_hRudi.m_fMovementTime += fDeltaTime;
			if (this.m_hRudi.m_fStateTime > this.config.rudi.sniffTime)
			{
				this.m_hRudi.SetState(MiniGameMaze.CharacterRudi.State.Idle);
				return;
			}
			break;
		case MiniGameMaze.CharacterRudi.State.PreRushBark:
			this.m_hRudi.m_fMovementTime = 0f;
			if (this.m_hRudi.m_fStateTime > this.config.rudi.preRushBarkTime)
			{
				this.m_hRudi.SetState(MiniGameMaze.CharacterRudi.State.Rush);
				return;
			}
			break;
		case MiniGameMaze.CharacterRudi.State.Rush:
			if (this.Game_UpdateCharacterMovement(this.m_hRudi, fDeltaTime))
			{
				this.m_hRudi.SetState(MiniGameMaze.CharacterRudi.State.CrashIntoWall);
				return;
			}
			break;
		case MiniGameMaze.CharacterRudi.State.CrashIntoWall:
			this.m_hRudi.m_fMovementTime = 0f;
			if (this.m_hRudi.m_fStateTime > this.config.rudi.crashIntoWallWaitTime)
			{
				this.m_hRudi.SetState(MiniGameMaze.CharacterRudi.State.Idle);
				return;
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x06001641 RID: 5697 RVA: 0x000C5A44 File Offset: 0x000C3C44
	private static bool MoveToward(ref Vector2 vPosition, Vector2 vTarget, float fSpeed, out MiniGameMaze.Direction nDirection, int nAxis)
	{
		float num = vPosition[nAxis];
		float num2 = vTarget[nAxis];
		bool flag = false;
		if (num > num2)
		{
			nDirection = ((nAxis == 0) ? MiniGameMaze.Direction.Left : MiniGameMaze.Direction.Up);
			num -= fSpeed;
			if (num <= num2)
			{
				num = num2;
				flag = true;
			}
		}
		else
		{
			nDirection = ((nAxis == 0) ? MiniGameMaze.Direction.Right : MiniGameMaze.Direction.Down);
			num += fSpeed;
			if (num >= num2)
			{
				num = num2;
				flag = true;
			}
		}
		vPosition[nAxis] = num;
		return flag;
	}

	// Token: 0x06001642 RID: 5698 RVA: 0x000C5AA4 File Offset: 0x000C3CA4
	private static Vector2 ClampPosition(MiniGameMaze.Direction nDirection, Vector2 vPosition, Vector2 vClampReference)
	{
		Vector2 vector = vPosition;
		switch (nDirection)
		{
		case MiniGameMaze.Direction.Up:
			vector.y = Mathf.Max(vPosition.y, vClampReference.y);
			break;
		case MiniGameMaze.Direction.Down:
			vector.y = Mathf.Min(vPosition.y, vClampReference.y);
			break;
		case (MiniGameMaze.Direction)3:
			break;
		case MiniGameMaze.Direction.Left:
			vector.x = Mathf.Max(vPosition.x, vClampReference.x);
			break;
		default:
			if (nDirection == MiniGameMaze.Direction.Right)
			{
				vector.x = Mathf.Min(vPosition.x, vClampReference.x);
			}
			break;
		}
		return vector;
	}

	// Token: 0x06001643 RID: 5699 RVA: 0x000C5B38 File Offset: 0x000C3D38
	private void Game_UpdateGhost(float fDeltaTime)
	{
		MiniGameMazeConfig.GhostLevelSettings ghostLevelSettings;
		if (!this.config.GetCharacterSetting<MiniGameMazeConfig.GhostLevelSettings>(MiniGameMaze.CharacterID.Ghost, this.m_nLevel, out ghostLevelSettings))
		{
			return;
		}
		this.m_hGhost.m_fStateTime += fDeltaTime;
		Vector2 vPosition = this.m_hGhost.m_vPosition;
		vPosition.x += 4.5f;
		vPosition.y += 5f;
		Vector2 vPosition2 = this.m_hLorelei.m_vPosition;
		vPosition2.x += 4.5f;
		vPosition2.y += 5f;
		Vector2 vector = vPosition2 - vPosition;
		switch (this.m_hGhost.m_nState)
		{
		case MiniGameMaze.CharacterGhost.State.Spawn:
			if (this.m_hGhost.m_fStateTime > this.config.ghost.ghostSpawnTime)
			{
				this.m_hGhost.SetState(MiniGameMaze.CharacterGhost.State.Chasing);
			}
			break;
		case MiniGameMaze.CharacterGhost.State.Chasing:
			this.m_hGhost.m_vPosition += vector.normalized * ghostLevelSettings.movementSpeed * fDeltaTime;
			if (!this.m_hGhost.m_bIsLoreleiStuckKiller && this.m_hGhost.m_fStateTime > this.config.ghost.ghostFollowTime)
			{
				this.m_hGhost.SetState(MiniGameMaze.CharacterGhost.State.GiveUp);
				this.m_hGhost.m_vGiveUpStart = this.m_hGhost.m_vPosition;
				if (this.config.ghost.alwaysSpawnFromGrave)
				{
					this.m_hGhost.m_vGiveUpTarget = this.GetPositionFromTile(7, 7);
				}
				else
				{
					int num;
					int num2;
					this.GetTileFromPosition_Center(this.m_hGhost.m_vPosition, out num, out num2);
					int num3 = 0;
					int num4 = 0;
					if (num > 7)
					{
						num3 = this.config.numTiles.x - 1;
					}
					if (num2 > 7)
					{
						num4 = this.config.numTiles.y - 1;
					}
					this.m_hGhost.m_vGiveUpTarget = this.GetPositionFromTile(num3, num4);
				}
			}
			break;
		case MiniGameMaze.CharacterGhost.State.GiveUp:
		{
			Vector2 vector2 = this.m_hGhost.m_vGiveUpTarget - this.m_hGhost.m_vPosition;
			vector = vector2.normalized;
			Vector2 vector3 = vector * ghostLevelSettings.movementSpeed * fDeltaTime;
			vector3.Ext_ClampLength(vector2.magnitude);
			this.m_hGhost.m_vPosition += vector3;
			if (Vector2.Distance(this.m_hGhost.m_vPosition, this.m_hGhost.m_vGiveUpTarget) < 4f)
			{
				this.m_hGhost.m_bDead = true;
				this.m_hGhost.m_bIsLoreleiStuckKiller = false;
				if ((float)this.GetCurrentLevelSettings().windowsRepairAfterTime <= 0f)
				{
					this.SetWindowsState(MiniGameMaze.WindowsState.Reparing);
				}
			}
			break;
		}
		}
		this.m_hGhost.m_nDirection = ((vector.x > 0f) ? MiniGameMaze.Direction.Right : MiniGameMaze.Direction.Left);
	}

	// Token: 0x06001644 RID: 5700 RVA: 0x000C5E10 File Offset: 0x000C4010
	private bool CheckCanRebuildWallBetweenTiles_Character(MiniGameMaze.CharacterBase hCharacter, int nTileAX, int nTileAY, MiniGameMaze.Direction nDirectionADir, int nTileBX, int nTileBY, MiniGameMaze.Direction nDirectionBDir)
	{
		if (!hCharacter.m_bDead)
		{
			int num;
			int num2;
			this.m_map.GetTileFromPosition_Center(hCharacter.m_vPosition, out num, out num2);
			MiniGameMaze.Direction nDirection = hCharacter.m_nDirection;
			if (((nTileAX == num && nTileAY == num2) || (nTileBX == num && nTileBY == num2)) && (nDirection == nDirectionADir || nDirection == nDirectionBDir))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001645 RID: 5701 RVA: 0x000C5E60 File Offset: 0x000C4060
	public bool CheckCanRebuildWallBetweenTiles(int nTileAX, int nTileAY, MiniGameMaze.Direction nDirectionADir, int nTileBX, int nTileBY, MiniGameMaze.Direction nDirectionBDir)
	{
		if (!this.CheckCanRebuildWallBetweenTiles_Character(this.m_hLorelei, nTileAX, nTileAY, nDirectionADir, nTileBX, nTileBY, nDirectionBDir))
		{
			return false;
		}
		if (!this.CheckCanRebuildWallBetweenTiles_Character(this.m_hRudi, nTileAX, nTileAY, nDirectionADir, nTileBX, nTileBY, nDirectionBDir))
		{
			return false;
		}
		if (!this.CheckCanRebuildWallBetweenTiles_Character(this.m_hRenzo, nTileAX, nTileAY, nDirectionADir, nTileBX, nTileBY, nDirectionBDir))
		{
			return false;
		}
		int i = 0;
		int count = this.m_hActiveLorenzos.Count;
		while (i < count)
		{
			MiniGameMaze.CharacterLorenzo characterLorenzo = this.m_hActiveLorenzos[i];
			if (!this.CheckCanRebuildWallBetweenTiles_Character(characterLorenzo, nTileAX, nTileAY, nDirectionADir, nTileBX, nTileBY, nDirectionBDir))
			{
				return false;
			}
			i++;
		}
		return true;
	}

	// Token: 0x06001646 RID: 5702 RVA: 0x000C5EF4 File Offset: 0x000C40F4
	private bool CheckCharacterOverlapKillLorelei(ref Rect loreleiRect, MiniGameMaze.CharacterBase hCharacter)
	{
		if (this.IsLoreleiInvincible())
		{
			return false;
		}
		if (this.GetCharacterRect(hCharacter).Overlaps(loreleiRect))
		{
			this.OnKilled();
		}
		return this.m_nGameplayState == MiniGameMaze.GameplayState.LifeLost;
	}

	// Token: 0x06001647 RID: 5703 RVA: 0x000C5F34 File Offset: 0x000C4134
	private bool CheckCharacterOverlapKillCharacter(ref Rect loreleiRect, MiniGameMaze.CharacterBase hCharacter)
	{
		if (hCharacter.m_bDead)
		{
			return false;
		}
		if (hCharacter.m_nCharacter == MiniGameMaze.CharacterID.Ghost && this.m_hGhost.m_nState == MiniGameMaze.CharacterGhost.State.Spawn)
		{
			return false;
		}
		if (this.GetCharacterRect(hCharacter).Overlaps(loreleiRect))
		{
			hCharacter.OnKill();
		}
		return hCharacter.m_bDead;
	}

	// Token: 0x06001648 RID: 5704 RVA: 0x000C5F86 File Offset: 0x000C4186
	private bool UpdateDeath(float fDeltaTime, MiniGameMaze.CharacterBase hCharacter)
	{
		if (hCharacter.m_bDead && !this.AreGlassesActivated() && !hCharacter.TickDeath(fDeltaTime, this.m_nLevel, this.config))
		{
			hCharacter.Reset();
			return true;
		}
		return false;
	}

	// Token: 0x06001649 RID: 5705 RVA: 0x000C5FB8 File Offset: 0x000C41B8
	private void Game_UpdateNPCs(float fDeltaTime)
	{
		this.Game_UpdateBullets(fDeltaTime);
		if (this.m_nGameplayState == MiniGameMaze.GameplayState.LifeLost)
		{
			return;
		}
		Rect characterRect = this.GetCharacterRect(this.m_hLorelei);
		if (this.AreGlassesActivated())
		{
			bool flag = false;
			int num = 0;
			Vector2 vector = Vector2.zero;
			if (this.CheckCharacterOverlapKillCharacter(ref characterRect, this.m_hRudi))
			{
				vector = this.m_hRudi.m_vPosition;
				num = this.config.rudi.killScore;
				this.m_sessionState.m_nNumScoreKilledRudi = this.m_sessionState.m_nNumScoreKilledRudi + 1;
				flag = true;
			}
			if (this.CheckCharacterOverlapKillCharacter(ref characterRect, this.m_hGhost) && this.m_hGhost.m_nState != MiniGameMaze.CharacterGhost.State.Spawn)
			{
				vector = this.m_hGhost.m_vPosition;
				num = this.config.ghost.killScore;
				this.m_sessionState.m_nNumScoreKilledGhost = this.m_sessionState.m_nNumScoreKilledGhost + 1;
				if ((float)this.GetCurrentLevelSettings().windowsRepairAfterTime <= 0f)
				{
					this.SetWindowsState(MiniGameMaze.WindowsState.Reparing);
				}
				flag = true;
			}
			if (this.CheckCharacterOverlapKillCharacter(ref characterRect, this.m_hRenzo))
			{
				vector = this.m_hRenzo.m_vPosition;
				num = this.config.renzo.killScore;
				this.m_sessionState.m_nNumScoreKilledRenzo = this.m_sessionState.m_nNumScoreKilledRenzo + 1;
				flag = true;
			}
			for (int i = this.m_hActiveLorenzos.Count - 1; i >= 0; i--)
			{
				MiniGameMaze.CharacterLorenzo characterLorenzo = this.m_hActiveLorenzos[i];
				if (this.CheckCharacterOverlapKillCharacter(ref characterRect, characterLorenzo))
				{
					vector = characterLorenzo.m_vPosition;
					num = this.config.lorenzo.killScore;
					this.m_sessionState.m_nNumScoreKilledLorenzo = this.m_sessionState.m_nNumScoreKilledLorenzo + 1;
					flag = true;
					if (!this.config.lorenzo.allowRespawn)
					{
						this.m_hActiveLorenzos.RemoveAt(i);
						this.m_hLorenzoPool.Add(characterLorenzo);
					}
				}
			}
			if (flag)
			{
				this.m_fGameplayPause = this.config.killEnemyPauseTime;
				this.PlayAudioPreset(this.config.enemyDie, true);
				if (num > 0)
				{
					this.AddScore(num);
					this.AddScorePopup(num, vector);
					return;
				}
			}
		}
		else
		{
			if (!this.CharacterActiveOnLevel(MiniGameMaze.CharacterID.Rudi))
			{
				this.m_hRudi.m_bDead = true;
			}
			else
			{
				if (this.UpdateDeath(fDeltaTime, this.m_hRudi))
				{
					this.InitRudiSpawnBehavior();
				}
				if (!this.m_hRudi.m_bDead)
				{
					if (this.CheckCharacterOverlapKillLorelei(ref characterRect, this.m_hRudi))
					{
						return;
					}
					this.Game_UpdateRudi(fDeltaTime);
					if (this.CheckCharacterOverlapKillLorelei(ref characterRect, this.m_hRudi))
					{
						return;
					}
				}
			}
			if (!this.CharacterActiveOnLevel(MiniGameMaze.CharacterID.Renzo))
			{
				this.m_hRenzo.m_bDead = true;
			}
			else
			{
				if (this.UpdateDeath(fDeltaTime, this.m_hRenzo))
				{
					MiniGameMazeConfig.RenzoLevelSettings renzoLevelSettings;
					if (this.config.GetCharacterSetting<MiniGameMazeConfig.RenzoLevelSettings>(MiniGameMaze.CharacterID.Renzo, this.m_nLevel, out renzoLevelSettings))
					{
						Vector2Int renzoSpawnTile = this.GetRenzoSpawnTile((int)renzoLevelSettings.spawnSection);
						this.SetPositionFromTile(renzoSpawnTile.x, renzoSpawnTile.y, out this.m_hRenzo.m_vInitialPos);
						this.m_hRenzo.m_vPosition = this.m_hRenzo.m_vInitialPos;
					}
					this.m_hRenzo.SetState(MiniGameMaze.CharacterRenzo.State.Spawn);
				}
				if (!this.m_hRenzo.m_bDead)
				{
					if (this.m_hRenzo.m_nState > MiniGameMaze.CharacterRenzo.State.Spawn && this.CheckCharacterOverlapKillLorelei(ref characterRect, this.m_hRenzo))
					{
						return;
					}
					this.Game_UpdateRenzo(fDeltaTime);
					if (this.m_hRenzo.m_nState > MiniGameMaze.CharacterRenzo.State.Spawn && this.CheckCharacterOverlapKillLorelei(ref characterRect, this.m_hRenzo))
					{
						return;
					}
				}
			}
			if (!this.CharacterActiveOnLevel(MiniGameMaze.CharacterID.Ghost) && !this.m_hGhost.m_bIsLoreleiStuckKiller)
			{
				this.m_hGhost.m_bDead = false;
			}
			else if (!this.m_hGhost.m_bDead)
			{
				if (this.m_hGhost.m_nState != MiniGameMaze.CharacterGhost.State.Spawn && this.CheckCharacterOverlapKillLorelei(ref characterRect, this.m_hGhost))
				{
					return;
				}
				this.Game_UpdateGhost(fDeltaTime);
				if (this.m_hGhost.m_nState != MiniGameMaze.CharacterGhost.State.Spawn && this.CheckCharacterOverlapKillLorelei(ref characterRect, this.m_hGhost))
				{
					return;
				}
			}
			MiniGameMazeConfig.LorenzoLevelSettings lorenzoLevelSettings;
			if (this.config.GetCharacterSetting<MiniGameMazeConfig.LorenzoLevelSettings>(MiniGameMaze.CharacterID.Lorenzo, this.m_nLevel, out lorenzoLevelSettings))
			{
				if (!lorenzoLevelSettings.enabled)
				{
					for (int j = this.m_hActiveLorenzos.Count - 1; j >= 0; j--)
					{
						MiniGameMaze.CharacterLorenzo characterLorenzo2 = this.m_hActiveLorenzos[j];
						if (!characterLorenzo2.m_bIsStuckLoreleiKiller)
						{
							this.m_hActiveLorenzos.RemoveAt(j);
							this.m_hLorenzoPool.Add(characterLorenzo2);
						}
					}
				}
				for (int k = this.m_hActiveLorenzos.Count - 1; k >= 0; k--)
				{
					MiniGameMaze.CharacterLorenzo characterLorenzo3 = this.m_hActiveLorenzos[k];
					bool bIsStuckLoreleiKiller = characterLorenzo3.m_bIsStuckLoreleiKiller;
					if (this.UpdateDeath(fDeltaTime, characterLorenzo3))
					{
						this.SpawnLorenzo(characterLorenzo3, -1, -1);
						characterLorenzo3.m_bIsStuckLoreleiKiller = bIsStuckLoreleiKiller;
					}
				}
				for (int l = this.m_hActiveLorenzos.Count - 1; l >= 0; l--)
				{
					MiniGameMaze.CharacterLorenzo characterLorenzo4 = this.m_hActiveLorenzos[l];
					if (!characterLorenzo4.m_bDead)
					{
						if (this.CanLorenzoKill(characterLorenzo4) && this.CheckCharacterOverlapKillLorelei(ref characterRect, characterLorenzo4))
						{
							return;
						}
						this.Game_UpdateLorenzoInstance(characterLorenzo4, fDeltaTime);
						if (this.CanLorenzoKill(characterLorenzo4) && this.CheckCharacterOverlapKillLorelei(ref characterRect, characterLorenzo4))
						{
							return;
						}
					}
					if ((float)lorenzoLevelSettings.maxLifeTime > 0f && !characterLorenzo4.m_bIsStuckLoreleiKiller && characterLorenzo4.m_fLifeTime > (float)lorenzoLevelSettings.maxLifeTime && (characterLorenzo4.m_nState == MiniGameMaze.CharacterLorenzo.State.Move || characterLorenzo4.m_nState == MiniGameMaze.CharacterLorenzo.State.Pathfind))
					{
						this.m_hActiveLorenzos.RemoveAt(l);
						this.m_hLorenzoPool.Add(characterLorenzo4);
					}
				}
			}
		}
	}

	// Token: 0x0600164A RID: 5706 RVA: 0x000C64EC File Offset: 0x000C46EC
	private MiniGameMazeConfig.LevelSettings GetCurrentLevelSettings()
	{
		return this.config.GetLevelSettings(this.m_nLevel);
	}

	// Token: 0x0600164B RID: 5707 RVA: 0x000C6500 File Offset: 0x000C4700
	private bool CharacterActiveOnLevel(MiniGameMaze.CharacterID nCharacter)
	{
		MiniGameMazeConfig.EnemyLevelSettingsCommon enemyLevelSettingsCommon;
		return this.config.GetCharacterSetting<MiniGameMazeConfig.EnemyLevelSettingsCommon>(nCharacter, this.m_nLevel, out enemyLevelSettingsCommon) && enemyLevelSettingsCommon.enabled;
	}

	// Token: 0x0600164C RID: 5708 RVA: 0x000C652C File Offset: 0x000C472C
	private Rect GetCharacterRect(MiniGameMaze.CharacterBase hCharacter)
	{
		Rect rect = new Rect(hCharacter.m_vPosition, new Vector2(9f, 10f));
		float num = (float)this.config.subtractCollisionWidth;
		float num2 = (float)this.config.subtractCollisionHeight;
		if (this.AreGlassesActivated())
		{
			num = (float)this.config.subtractCollisionWidthGlasses;
			num2 = (float)this.config.subtractCollisionHeightGlasses;
		}
		rect.xMin += 1f + num * 0.5f;
		rect.xMax -= 1f + num * 0.5f;
		rect.yMin += 1f + num2 * 0.5f;
		rect.yMax -= num2 * 0.5f;
		return rect;
	}

	// Token: 0x0600164D RID: 5709 RVA: 0x000C65F8 File Offset: 0x000C47F8
	private void Game_UpdateBullets(float fDeltaTime)
	{
		if (this.AreGlassesActivated())
		{
			this.m_hBullets.Clear();
			return;
		}
		Rect characterRect = this.GetCharacterRect(this.m_hLorelei);
		float num = this.config.renzo.bulletSpeed * fDeltaTime;
		Rect rect = new Rect(0f, 0f, 3f, 2f);
		Vector2 vector = new Vector2(3f, 4f);
		for (int i = this.m_hBullets.Count - 1; i >= 0; i--)
		{
			MiniGameMaze.Bullet bullet = this.m_hBullets[i];
			rect.position = bullet.m_vPosition + vector;
			if (rect.Overlaps(characterRect))
			{
				if (!this.IsLoreleiInvincible())
				{
					this.OnKilled();
				}
				this.m_hBullets.RemoveCyclicAt(i);
				return;
			}
			int num2;
			int num3;
			this.GetTileFromPosition_Center(bullet.m_vPosition, out num2, out num3);
			bullet.m_vPosition += MiniGameMaze.GetDirFromDirection(bullet.m_nDirection) * num;
			rect.position = bullet.m_vPosition + vector;
			int num4;
			int num5;
			this.GetTileFromPosition_Center(bullet.m_vPosition, out num4, out num5);
			if ((num2 != num4 || num3 != num5) && !this.m_map.CanMoveInDir(bullet.m_nDirection, num2, num3))
			{
				this.m_hBullets.RemoveCyclicAt(i);
			}
			else
			{
				if (rect.Overlaps(characterRect))
				{
					if (!this.IsLoreleiInvincible())
					{
						this.OnKilled();
					}
					this.m_hBullets.RemoveCyclicAt(i);
					return;
				}
				this.m_hBullets[i] = bullet;
			}
		}
	}

	// Token: 0x0600164E RID: 5710 RVA: 0x000C679C File Offset: 0x000C499C
	private void OnKilled()
	{
		this.m_hRoseMusic.Stop(0.1f);
		this.m_hGlassesMusic.Stop(0.1f);
		this.m_hGlassesMusicWarning.Stop(0.1f);
		this.m_hIngameMusic.Stop(0.1f);
		this.StopIngameSFX(0.1f);
		this.PlayAudioPreset(this.config.loreleiDie, true);
		this.GotoGameplayState(MiniGameMaze.GameplayState.LifeLost);
	}

	// Token: 0x0600164F RID: 5711 RVA: 0x000C6810 File Offset: 0x000C4A10
	private void Game_UpdateMovement(float fDeltaTime)
	{
		this.m_map.SetWindowTilesMovementEnabled(MiniGameMazeMap.WindowTiles.None);
		this.Game_UpdateNPCs(fDeltaTime);
		this.m_map.SetWindowTilesMovementEnabled(this.m_nActiveWindowTiles);
		if (this.m_nGameplayState == MiniGameMaze.GameplayState.LifeLost)
		{
			return;
		}
		this.Game_UpdateCharacterMovement(this.m_hLorelei, fDeltaTime);
		int num;
		int num2;
		this.GetTileFromPosition_Center(this.m_hLorelei.m_vPosition, out num, out num2);
		int num3;
		int num4;
		this.GetTileFromPosition_Center(this.m_hRudi.m_vPosition, out num3, out num4);
		for (int i = this.m_hPickups.Count - 1; i >= 0; i--)
		{
			MiniGameMaze.Pickup pickup = this.m_hPickups[i];
			if (pickup.m_nTileX == num && pickup.m_nTileY == num2)
			{
				this.OnPickup(ref pickup);
				this.m_map.ChangeTileInfo(pickup.m_nTileX, pickup.m_nTileY, MiniGameMaze.TileInfoFromPickupType(pickup.m_nPickupType), false);
				this.m_hPickups.RemoveCyclicAt(i);
			}
		}
		if (this.m_nGameplayState == MiniGameMaze.GameplayState.Normal && this.m_nGraveMissionState == MiniGameMaze.GraveMissionState.Active && num == 7 && num2 == 7)
		{
			this.GotoGameplayState(MiniGameMaze.GameplayState.CompleteGraveMission);
		}
	}

	// Token: 0x06001650 RID: 5712 RVA: 0x000C6920 File Offset: 0x000C4B20
	private bool Game_UpdateAnimateGraveCompletion()
	{
		if (this.config.graveAnimationTime <= 0f)
		{
			return true;
		}
		Vector2 positionFromTile = this.GetPositionFromTile(7, 7);
		positionFromTile.x += (float)this.config.tileSize.x * 0.5f;
		positionFromTile.y += (float)this.config.tileSize.y * 0.5f;
		Vector2 vector = new Vector2(0f, -1f);
		float num = this.config.graveAnimationAngleOffset.EvaluateNormalized(this.config.graveAnimationTime, this.m_fGameplayStateTime);
		float num2 = this.config.graveAnimationCenterOffset.EvaluateNormalized(this.config.graveAnimationTime, this.m_fGameplayStateTime);
		int i = 0;
		int num3 = this.m_vGraveAnimationPositions.Length;
		while (i < num3)
		{
			Vector2 vector2 = vector.ExtRotate((float)i / (float)num3 * 360f + num);
			Vector2 vector3 = positionFromTile + vector2 * num2;
			vector3.x = Mathf.Round(vector3.x) + 0.5f;
			vector3.y = Mathf.Round(vector3.y);
			this.m_vGraveAnimationPositions[i] = vector3;
			i++;
		}
		return this.m_fGameplayStateTime >= this.config.graveAnimationTime;
	}

	// Token: 0x06001651 RID: 5713 RVA: 0x000C6A80 File Offset: 0x000C4C80
	private void GetTileFromPosition(Vector2 vPosition, out int nTileX, out int nTileY)
	{
		nTileX = Mathf.FloorToInt(Mathf.Floor(vPosition.x) / (float)this.config.tileSize.x);
		nTileY = Mathf.FloorToInt(Mathf.Floor(vPosition.y) / (float)this.config.tileSize.y);
	}

	// Token: 0x06001652 RID: 5714 RVA: 0x000C6ADC File Offset: 0x000C4CDC
	private void GetTileFromPosition_Center(Vector2 vPosition, out int nTileX, out int nTileY)
	{
		nTileX = Mathf.FloorToInt(Mathf.Floor(vPosition.x + (float)this.config.tileSize.x * 0.5f) / (float)this.config.tileSize.x);
		nTileY = Mathf.FloorToInt(Mathf.Floor(vPosition.y + (float)this.config.tileSize.y * 0.5f) / (float)this.config.tileSize.y);
	}

	// Token: 0x06001653 RID: 5715 RVA: 0x000C6B6D File Offset: 0x000C4D6D
	private static bool IsHorizontal(MiniGameMaze.Direction nDirection)
	{
		return nDirection == MiniGameMaze.Direction.Left || nDirection == MiniGameMaze.Direction.Right;
	}

	// Token: 0x06001654 RID: 5716 RVA: 0x000C6B7C File Offset: 0x000C4D7C
	private static Vector2 GetDirFromDirection(MiniGameMaze.Direction nDirection)
	{
		Vector2 zero = Vector2.zero;
		switch (nDirection)
		{
		case MiniGameMaze.Direction.Up:
			zero.y = -1f;
			break;
		case MiniGameMaze.Direction.Down:
			zero.y = 1f;
			break;
		case (MiniGameMaze.Direction)3:
			break;
		case MiniGameMaze.Direction.Left:
			zero.x = -1f;
			break;
		default:
			if (nDirection == MiniGameMaze.Direction.Right)
			{
				zero.x = 1f;
			}
			break;
		}
		return zero;
	}

	// Token: 0x06001655 RID: 5717 RVA: 0x000C6BE4 File Offset: 0x000C4DE4
	private void GetMovedPosition(Vector2 vPosition, MiniGameMaze.Direction nDirection, float fSpeed, out Vector2 vMoved)
	{
		if (nDirection == MiniGameMaze.Direction.None)
		{
			vMoved = vPosition;
			return;
		}
		Vector2 dirFromDirection = MiniGameMaze.GetDirFromDirection(nDirection);
		vMoved = vPosition + dirFromDirection * fSpeed;
		int num;
		int num2;
		this.GetTileFromPosition_Center(vPosition, out num, out num2);
		int num3;
		int num4;
		int num5;
		int num6;
		this.m_map.GetMinMaxTilesMovement(num, num2, out num3, out num4, out num5, out num6);
		switch (nDirection)
		{
		case MiniGameMaze.Direction.Up:
			num6 = num2 + 1;
			break;
		case MiniGameMaze.Direction.Down:
			num5 = num2 - 1;
			break;
		case (MiniGameMaze.Direction)3:
			break;
		case MiniGameMaze.Direction.Left:
			num4 = num + 1;
			break;
		default:
			if (nDirection == MiniGameMaze.Direction.Right)
			{
				num3 = num - 1;
			}
			break;
		}
		vMoved.x = Mathf.Clamp(vMoved.x, (float)(num3 * this.config.tileSize.x), (float)(num4 * this.config.tileSize.x));
		vMoved.y = Mathf.Clamp(vMoved.y, (float)(num5 * this.config.tileSize.y), (float)(num6 * this.config.tileSize.y));
	}

	// Token: 0x06001656 RID: 5718 RVA: 0x000C6CF4 File Offset: 0x000C4EF4
	private Vector2 GetPositionFromTile(int nTileX, int nTileY)
	{
		Vector2 vector;
		vector.x = (float)(nTileX * this.config.tileSize.x);
		vector.y = (float)(nTileY * this.config.tileSize.y);
		return vector;
	}

	// Token: 0x06001657 RID: 5719 RVA: 0x000C6D3C File Offset: 0x000C4F3C
	private float GetRudiSpeedup()
	{
		float num = 0f;
		if (this.m_hRudi.m_nState == MiniGameMaze.CharacterRudi.State.Rush)
		{
			num += 1f;
		}
		return num;
	}

	// Token: 0x06001658 RID: 5720 RVA: 0x000C6D68 File Offset: 0x000C4F68
	private bool DoMoveTurn(ref MiniGameMaze.Direction nCurrentDirection, MiniGameMaze.Direction nDesiredTurnDirection, bool bAlwaysMove, ref float fCurrentPos, ref float fCurrentSpeed, float fTargetPos, int nTileX, int nTileY, int nTileSize)
	{
		float num = fTargetPos - fCurrentPos;
		float num2 = Mathf.Sign(num);
		float num3 = Mathf.Abs(num);
		for (float num4 = 0f; num4 <= num3; num4 += 1f)
		{
			int num5 = Mathf.FloorToInt(fCurrentPos + num4 * num2);
			if (num5 % nTileSize == 0)
			{
				int num6 = num5 / nTileSize;
				int num7 = nTileX;
				int num8 = nTileY;
				if (MiniGameMaze.IsHorizontal(nDesiredTurnDirection))
				{
					num8 = num6;
				}
				else
				{
					num7 = num6;
				}
				if (this.m_map.CanMoveInDir(nDesiredTurnDirection, num7, num8) || bAlwaysMove)
				{
					float num9 = (float)(num6 * nTileSize);
					fCurrentSpeed = Mathf.Max(0f, fCurrentSpeed - (num9 - fCurrentPos));
					fCurrentPos = num9;
					nCurrentDirection = nDesiredTurnDirection;
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06001659 RID: 5721 RVA: 0x000C6E10 File Offset: 0x000C5010
	private bool Game_UpdateCharacterMovement(MiniGameMaze.CharacterBase hCharacter, float fDeltaTime)
	{
		float num = 0f;
		MiniGameMaze.CharacterID nCharacter = hCharacter.m_nCharacter;
		if (nCharacter != MiniGameMaze.CharacterID.Lorelei)
		{
			if (nCharacter == MiniGameMaze.CharacterID.Rudi)
			{
				num += this.GetRudiSpeedup();
			}
		}
		else
		{
			num += this.GetCoffeeSpeedup();
		}
		float num2 = 1f + num + this.m_fMovementSpeedModifier;
		float num3 = hCharacter.m_fBaseMovementSpeed * num2 * fDeltaTime;
		bool flag = MiniGameMaze.IsHorizontal(hCharacter.m_nNextDirection);
		bool flag2 = MiniGameMaze.IsHorizontal(hCharacter.m_nDirection);
		if ((hCharacter.m_nNextDirection != MiniGameMaze.Direction.None || hCharacter.m_nDirection != MiniGameMaze.Direction.None) && flag != flag2)
		{
			int num4;
			int num5;
			this.GetTileFromPosition(hCharacter.m_vPosition, out num4, out num5);
			MiniGameMaze.Direction direction = MiniGameMaze.Direction.None;
			if (hCharacter.m_nCharacter == MiniGameMaze.CharacterID.Lorelei)
			{
				Vector2 vector;
				this.GetMovedPosition(hCharacter.m_vPosition, hCharacter.m_nDirection, num3, out vector);
				int num6 = Mathf.FloorToInt(hCharacter.m_vPosition.x);
				int num7 = Mathf.FloorToInt(hCharacter.m_vPosition.y);
				int num8 = Mathf.FloorToInt(vector.x);
				int num9 = Mathf.FloorToInt(vector.y);
				int num10 = Mathf.Min(num6, num8);
				int num11 = Mathf.Max(num6, num8);
				int num12 = Mathf.Min(num7, num9);
				int num13 = Mathf.Max(num7, num9);
				int num14 = num10;
				while (num14 <= num11 && direction == MiniGameMaze.Direction.None)
				{
					int num15 = num12;
					while (num15 <= num13 && direction == MiniGameMaze.Direction.None)
					{
						if (num14 % this.config.tileSize.x == 0 && num15 % this.config.tileSize.y == 0)
						{
							int num16 = num14 / this.config.tileSize.x;
							int num17 = num15 / this.config.tileSize.y;
							if (this.TryUnlockDoor(hCharacter.m_nNextDirection & MiniGameMaze.Direction.Left, num16, num17))
							{
								direction = MiniGameMaze.Direction.Left;
							}
							if (this.TryUnlockDoor(hCharacter.m_nNextDirection & MiniGameMaze.Direction.Right, num16, num17))
							{
								direction = MiniGameMaze.Direction.Right;
							}
							if (this.TryUnlockDoor(hCharacter.m_nNextDirection & MiniGameMaze.Direction.Up, num16, num17))
							{
								direction = MiniGameMaze.Direction.Up;
							}
							if (this.TryUnlockDoor(hCharacter.m_nNextDirection & MiniGameMaze.Direction.Down, num16, num17))
							{
								direction = MiniGameMaze.Direction.Down;
							}
							if (direction != MiniGameMaze.Direction.None)
							{
								hCharacter.m_vPosition.x = (float)(num16 * this.config.tileSize.x);
								hCharacter.m_vPosition.y = (float)(num17 * this.config.tileSize.y);
								hCharacter.m_nDirection = hCharacter.m_nNextDirection;
							}
						}
						num15++;
					}
					num14++;
				}
			}
			if (direction == MiniGameMaze.Direction.None)
			{
				Vector2 vector2;
				this.GetMovedPosition(hCharacter.m_vPosition, hCharacter.m_nDirection, num3, out vector2);
				if (flag2)
				{
					MiniGameMaze.Direction direction2 = hCharacter.m_nNextDirection & (MiniGameMaze.Direction)3;
					this.DoMoveTurn(ref hCharacter.m_nDirection, direction2, false, ref hCharacter.m_vPosition.x, ref num3, vector2.x, num4, num5, this.config.tileSize.x);
				}
				else
				{
					MiniGameMaze.Direction direction3 = hCharacter.m_nNextDirection & (MiniGameMaze.Direction)12;
					this.DoMoveTurn(ref hCharacter.m_nDirection, direction3, false, ref hCharacter.m_vPosition.y, ref num3, vector2.y, num4, num5, this.config.tileSize.y);
				}
			}
		}
		else
		{
			int num18;
			int num19;
			this.GetTileFromPosition_Center(hCharacter.m_vPosition, out num18, out num19);
			Vector2 vector3;
			this.GetMovedPosition(hCharacter.m_vPosition, hCharacter.m_nDirection, num3, out vector3);
			if (hCharacter.m_nCharacter == MiniGameMaze.CharacterID.Lorelei && hCharacter.m_vPosition == vector3)
			{
				int num20;
				int num21;
				this.GetTileFromPosition_Center(hCharacter.m_vPosition, out num20, out num21);
				this.TryUnlockDoor(hCharacter.m_nNextDirection & MiniGameMaze.Direction.Left, num20, num21);
				this.TryUnlockDoor(hCharacter.m_nNextDirection & MiniGameMaze.Direction.Right, num20, num21);
				this.TryUnlockDoor(hCharacter.m_nNextDirection & MiniGameMaze.Direction.Up, num20, num21);
				this.TryUnlockDoor(hCharacter.m_nNextDirection & MiniGameMaze.Direction.Down, num20, num21);
			}
			if (this.config.useNewTurnCode)
			{
				int num22;
				int num23;
				this.GetTileFromPosition(hCharacter.m_vPosition, out num22, out num23);
				int num24;
				this.GetTileFromPosition(hCharacter.m_vPosition + new Vector2((float)(this.config.tileSize.x - 1), 0f), out num24, out num23);
				int num25;
				this.GetTileFromPosition(hCharacter.m_vPosition, out num23, out num25);
				int num26;
				this.GetTileFromPosition(hCharacter.m_vPosition + new Vector2(0f, (float)(this.config.tileSize.y - 1)), out num23, out num26);
				MiniGameMaze.Direction nDirection = hCharacter.m_nDirection;
				switch (nDirection)
				{
				case MiniGameMaze.Direction.Up:
					if ((hCharacter.m_nNextDirection & MiniGameMaze.Direction.Down) != MiniGameMaze.Direction.None && this.m_map.CanMoveInDir(MiniGameMaze.Direction.Down, num18, num25))
					{
						bool flag3 = true;
						if (this.IsWindowTile(num18, num26) && !this.IsWindowActive(num18, num26))
						{
							flag3 = false;
						}
						if (flag3)
						{
							hCharacter.m_nDirection = MiniGameMaze.Direction.Down;
						}
					}
					break;
				case MiniGameMaze.Direction.Down:
					if ((hCharacter.m_nNextDirection & MiniGameMaze.Direction.Up) != MiniGameMaze.Direction.None && this.m_map.CanMoveInDir(MiniGameMaze.Direction.Up, num18, num26))
					{
						bool flag4 = true;
						if (this.IsWindowTile(num18, num25) && !this.IsWindowActive(num18, num25))
						{
							flag4 = false;
						}
						if (flag4)
						{
							hCharacter.m_nDirection = MiniGameMaze.Direction.Up;
						}
					}
					break;
				case (MiniGameMaze.Direction)3:
					break;
				case MiniGameMaze.Direction.Left:
					if ((hCharacter.m_nNextDirection & MiniGameMaze.Direction.Right) != MiniGameMaze.Direction.None && this.m_map.CanMoveInDir(MiniGameMaze.Direction.Right, num22, num19))
					{
						bool flag5 = true;
						if (this.IsWindowTile(num24, num19) && !this.IsWindowActive(num24, num19))
						{
							flag5 = false;
						}
						if (flag5)
						{
							hCharacter.m_nDirection = MiniGameMaze.Direction.Right;
						}
					}
					break;
				default:
					if (nDirection == MiniGameMaze.Direction.Right)
					{
						if ((hCharacter.m_nNextDirection & MiniGameMaze.Direction.Left) != MiniGameMaze.Direction.None && this.m_map.CanMoveInDir(MiniGameMaze.Direction.Left, num24, num19))
						{
							bool flag6 = true;
							if (this.IsWindowTile(num22, num19) && !this.IsWindowActive(num22, num19))
							{
								flag6 = false;
							}
							if (flag6)
							{
								hCharacter.m_nDirection = MiniGameMaze.Direction.Left;
							}
						}
					}
					break;
				}
			}
			else if (this.m_map.CanMoveInDir(hCharacter.m_nNextDirection & MiniGameMaze.Direction.Left, num18, num19))
			{
				hCharacter.m_nDirection = MiniGameMaze.Direction.Left;
			}
			else if (this.m_map.CanMoveInDir(hCharacter.m_nNextDirection & MiniGameMaze.Direction.Right, num18, num19))
			{
				hCharacter.m_nDirection = MiniGameMaze.Direction.Right;
			}
			else if (this.m_map.CanMoveInDir(hCharacter.m_nNextDirection & MiniGameMaze.Direction.Up, num18, num19))
			{
				hCharacter.m_nDirection = MiniGameMaze.Direction.Up;
			}
			else if (this.m_map.CanMoveInDir(hCharacter.m_nNextDirection & MiniGameMaze.Direction.Down, num18, num19))
			{
				hCharacter.m_nDirection = MiniGameMaze.Direction.Down;
			}
		}
		Vector2 positionFromTile;
		this.GetMovedPosition(hCharacter.m_vPosition, hCharacter.m_nDirection, num3, out positionFromTile);
		if (hCharacter.m_nCharacter == MiniGameMaze.CharacterID.Lorelei)
		{
			MiniGameMaze.TileCoord tileCoord = default(MiniGameMaze.TileCoord);
			this.GetTileFromPosition_Center(positionFromTile, out tileCoord.x, out tileCoord.y);
			MiniGameMaze.TileCoord tileCoord2;
			if (this.GetWindowTeleport(hCharacter.m_nDirection, tileCoord, out tileCoord2))
			{
				positionFromTile = this.GetPositionFromTile(tileCoord2.x, tileCoord2.y);
				this.SetWindowsState(MiniGameMaze.WindowsState.Breaking);
				if (this.config.ghost.spawnOnWindowTeleport && !this.AreGlassesActivated())
				{
					if (this.m_hGhost.m_bDead)
					{
						Vector2 zero = Vector2.zero;
						if (this.config.ghost.alwaysSpawnFromGrave)
						{
							zero.x = (float)(7 * this.config.tileSize.x);
							zero.y = (float)(7 * this.config.tileSize.y);
						}
						else
						{
							zero.x = (float)(tileCoord2.x * this.config.tileSize.x);
							zero.y = (float)(tileCoord2.y * this.config.tileSize.y);
						}
						this.m_hGhost.SetState(MiniGameMaze.CharacterGhost.State.Spawn);
						this.m_hGhost.m_bDead = false;
						this.m_hGhost.m_vPosition = zero;
					}
					else
					{
						this.m_hGhost.SetState(MiniGameMaze.CharacterGhost.State.Chasing);
					}
				}
				this.PlayAudioPreset(this.config.windowTeleportSound, true);
				this.m_fGameplayPause = this.config.windowTeleportPauseTime;
			}
		}
		bool flag7 = hCharacter.m_vPosition == positionFromTile;
		if (flag7)
		{
			hCharacter.m_fMovementTime = 0f;
		}
		else
		{
			hCharacter.m_fMovementTime += fDeltaTime * num2;
		}
		hCharacter.m_vPosition = positionFromTile;
		return flag7;
	}

	// Token: 0x0600165A RID: 5722 RVA: 0x000C7640 File Offset: 0x000C5840
	private bool TryUnlockDoor(MiniGameMaze.Direction nDirection, int nTileX, int nTileY)
	{
		if (nDirection == MiniGameMaze.Direction.None)
		{
			return false;
		}
		if (this.HasUnlockableDoor(nDirection, nTileX, nTileY) && this.m_map.OpenPath(nDirection, nTileX, nTileY, true, this.config))
		{
			this.PlayAudioPreset(this.config.doorsOpenSound, true);
			this.m_sessionState.m_nNumGameplayKeys = this.m_sessionState.m_nNumGameplayKeys - 1;
			return true;
		}
		return false;
	}

	// Token: 0x0600165B RID: 5723 RVA: 0x000C7699 File Offset: 0x000C5899
	private bool IsWindowActive(MiniGameMaze.TileCoord tileCoord)
	{
		return this.IsWindowActive(tileCoord.x, tileCoord.y);
	}

	// Token: 0x0600165C RID: 5724 RVA: 0x000C76B0 File Offset: 0x000C58B0
	private bool IsWindowTile(int nTileX, int nTileY)
	{
		if (nTileY == 0)
		{
			return nTileX == 0 || nTileX == this.config.numTiles.x - 1;
		}
		return nTileY == this.config.numTiles.y - 1 && (nTileX == 0 || nTileX == this.config.numTiles.x - 1);
	}

	// Token: 0x0600165D RID: 5725 RVA: 0x000C7718 File Offset: 0x000C5918
	private bool IsWindowActive(int nTileX, int nTileY)
	{
		if (nTileY == 0)
		{
			if (nTileX == 0)
			{
				return (this.m_nActiveWindowTiles & MiniGameMazeMap.WindowTiles.TopLeft) > MiniGameMazeMap.WindowTiles.None;
			}
			if (nTileX == this.config.numTiles.x - 1)
			{
				return (this.m_nActiveWindowTiles & MiniGameMazeMap.WindowTiles.TopRight) > MiniGameMazeMap.WindowTiles.None;
			}
		}
		if (nTileY == this.config.numTiles.y - 1)
		{
			if (nTileX == 0)
			{
				return (this.m_nActiveWindowTiles & MiniGameMazeMap.WindowTiles.BottomLeft) > MiniGameMazeMap.WindowTiles.None;
			}
			if (nTileX == this.config.numTiles.x - 1)
			{
				return (this.m_nActiveWindowTiles & MiniGameMazeMap.WindowTiles.BottomRight) > MiniGameMazeMap.WindowTiles.None;
			}
		}
		return false;
	}

	// Token: 0x0600165E RID: 5726 RVA: 0x000C77A7 File Offset: 0x000C59A7
	private void DeactivateWindow(MiniGameMaze.TileCoord tileCoord)
	{
		this.DeactivateWindow(tileCoord.x, tileCoord.y);
	}

	// Token: 0x0600165F RID: 5727 RVA: 0x000C77BC File Offset: 0x000C59BC
	private void DeactivateWindow(int nTileX, int nTileY)
	{
		if (nTileY == 0)
		{
			if (nTileX == 0)
			{
				this.m_nActiveWindowTiles &= (MiniGameMazeMap.WindowTiles)(-2);
			}
			if (nTileX == this.config.numTiles.x - 1)
			{
				this.m_nActiveWindowTiles &= (MiniGameMazeMap.WindowTiles)(-3);
			}
		}
		if (nTileY == this.config.numTiles.y - 1)
		{
			if (nTileX == 0)
			{
				this.m_nActiveWindowTiles &= (MiniGameMazeMap.WindowTiles)(-5);
			}
			if (nTileX == this.config.numTiles.x - 1)
			{
				this.m_nActiveWindowTiles &= (MiniGameMazeMap.WindowTiles)(-9);
			}
		}
	}

	// Token: 0x06001660 RID: 5728 RVA: 0x000C7858 File Offset: 0x000C5A58
	private void SetPositionFromTile(int nTileX, int nTileY, out Vector2 vPosition)
	{
		vPosition.x = (float)(nTileX * this.config.tileSize.x);
		vPosition.y = (float)(nTileY * this.config.tileSize.y);
	}

	// Token: 0x06001661 RID: 5729 RVA: 0x000C78A0 File Offset: 0x000C5AA0
	private void GotoGameplayState(MiniGameMaze.GameplayState nState)
	{
		switch (nState)
		{
		case MiniGameMaze.GameplayState.Intro:
		{
			this.m_hLorelei.m_nLastLocalFrame = 0;
			this.ApplyDefaults(this.m_hLorelei);
			this.ApplyDefaults(this.m_hGhost);
			this.ApplyDefaults(this.m_hRudi);
			this.ApplyDefaults(this.m_hRenzo);
			int i = 0;
			int count = this.m_hLorenzoPool.Count;
			while (i < count)
			{
				this.ApplyDefaults(this.m_hLorenzoPool[i]);
				i++;
			}
			int j = 0;
			int count2 = this.m_hActiveLorenzos.Count;
			while (j < count2)
			{
				this.ApplyDefaults(this.m_hActiveLorenzos[j]);
				j++;
			}
			this.PlayAudioPreset(this.config.getReadySound, false);
			this.ResetGameplay(this.m_nGameplayState == MiniGameMaze.GameplayState.LifeLost);
			break;
		}
		case MiniGameMaze.GameplayState.Normal:
			if (!this.m_hIngameMusic.IsPlaying())
			{
				this.m_hIngameMusic.PlayPreset(this.config.backgroundMusic, true, 0f);
			}
			if (this.m_nGameplayState == MiniGameMaze.GameplayState.LifeLost)
			{
				this.ResetGameplay(true);
			}
			break;
		case MiniGameMaze.GameplayState.CompleteGraveMission:
			this.m_fGameplayStateTime = 0f;
			this.invertColorsPost.enabled = false;
			this.m_hRoseMusic.Stop(0.1f);
			this.m_hGlassesMusic.Stop(0.1f);
			this.m_hGlassesMusicWarning.Stop(0.1f);
			this.m_hIngameMusic.Stop(0.1f);
			this.StopIngameSFX(0.1f);
			this.PlayAudioPreset(this.config.graveAnimationSound, false);
			this.Game_UpdateAnimateGraveCompletion();
			break;
		case MiniGameMaze.GameplayState.LevelComplete:
			this.GotoScoreMenuState(MiniGameMaze.ScoreMenuState.Initial);
			this.m_hRoseMusic.Stop(0.1f);
			this.m_hGlassesMusic.Stop(0.1f);
			this.m_hGlassesMusicWarning.Stop(0.1f);
			this.m_hIngameMusic.Stop(0.1f);
			this.StopIngameSFX(0.1f);
			this.m_nLevel++;
			if (this.IsGameCompleted())
			{
				this.PlayAudioPreset(this.config.gameCompleteJingle, false);
			}
			else
			{
				this.PlayAudioPreset(this.config.levelCompleteJingle, false);
			}
			this.m_fGlassesTimer = -1f;
			FuzzyAchievementHandler.ReportMazeScore(this.m_nLevel + 1, true);
			break;
		case MiniGameMaze.GameplayState.LifeLost:
			this.m_nLives--;
			this.m_nLastLifeScore = this.m_nScore;
			this.m_fLifeLostTransitionTriggerTime = -1f;
			this.m_map.CancelOpeningDoors();
			break;
		}
		this.m_nGameplayState = nState;
		this.m_fGameplayStateTime = 0f;
	}

	// Token: 0x06001662 RID: 5730 RVA: 0x000C7B2C File Offset: 0x000C5D2C
	private void InitRudiSpawnBehavior()
	{
		this.m_hRudi.Reset();
		if (!this.CharacterActiveOnLevel(MiniGameMaze.CharacterID.Rudi))
		{
			this.m_hRudi.m_bDead = true;
		}
		this.SetPositionFromTile(7, -1, out this.m_hRudi.m_vPosition);
		MiniGameMaze.CharacterRudi hRudi = this.m_hRudi;
		hRudi.m_vPosition.y = hRudi.m_vPosition.y - 1f;
		this.m_hRudi.SetState(MiniGameMaze.CharacterRudi.State.Spawn);
		MiniGameMazeConfig.RudiLevelSettings rudiLevelSettings;
		if (this.config.GetCharacterSetting<MiniGameMazeConfig.RudiLevelSettings>(MiniGameMaze.CharacterID.Rudi, this.m_nLevel, out rudiLevelSettings))
		{
			this.m_hRudi.m_fSpawnCountDown = rudiLevelSettings.spawnTime.GetRandom();
		}
		this.m_hRudi.m_fSpawnRoamWaitTime = 0.5f;
		this.m_hRudi.m_pathFind.m_vMoveTargetTile.x = 7;
		this.m_hRudi.m_pathFind.m_vMoveTargetTile.y = -1;
	}

	// Token: 0x06001663 RID: 5731 RVA: 0x000C7BFC File Offset: 0x000C5DFC
	private void ResetEnemies(bool bKeepGhost)
	{
		if (!bKeepGhost)
		{
			this.m_hGhost.Reset();
			this.m_hGhost.m_bDead = true;
		}
		this.m_hRenzo.Reset();
		if (!this.CharacterActiveOnLevel(MiniGameMaze.CharacterID.Renzo))
		{
			this.m_hRenzo.m_bDead = true;
		}
		this.m_hLorenzoPool.AddRange(this.m_hActiveLorenzos);
		this.m_hActiveLorenzos.Clear();
		this.InitRudiSpawnBehavior();
		this.m_hBullets.Clear();
	}

	// Token: 0x06001664 RID: 5732 RVA: 0x000C7C70 File Offset: 0x000C5E70
	private void ResetGameplay(bool bLifeLost)
	{
		this.SetPositionFromTile(7, -1, out this.m_hLorelei.m_vInitialPos);
		MiniGameMaze.CharacterBase hLorelei = this.m_hLorelei;
		hLorelei.m_vInitialPos.y = hLorelei.m_vInitialPos.y - 1f;
		this.m_hLorelei.Reset();
		this.m_hScorePopups.Clear();
		if (this.m_fRosesTimer >= 0f)
		{
			this.DespawnPickups(MiniGameMaze.PickupType.Rose);
			this.m_nPickedRosesSequence = 0;
			this.m_hRoseMusic.Stop(0.1f);
			this.m_fRosesTimer = -1f;
		}
		this.m_fLoreleiStuckTime = 0f;
		this.m_fNextCheckLoreleiStuckTime = -1f;
		if (bLifeLost)
		{
			if (!this.config.respawnEnemiesOnDeath)
			{
				this.m_fLoreleiInvincibleTimer = this.config.loreleiInvinsibleTime;
			}
			if (!this.m_hGhost.m_bDead && this.m_hGhost.m_bIsLoreleiStuckKiller)
			{
				this.m_hGhost.m_bDead = true;
				this.m_hGhost.m_bIsLoreleiStuckKiller = false;
			}
			for (int i = this.m_hActiveLorenzos.Count - 1; i >= 0; i--)
			{
				MiniGameMaze.CharacterLorenzo characterLorenzo = this.m_hActiveLorenzos[i];
				if (characterLorenzo.m_bIsStuckLoreleiKiller)
				{
					this.m_hLorenzoPool.Add(characterLorenzo);
					this.m_hActiveLorenzos.RemoveAt(i);
				}
			}
			if (this.config.respawnEnemiesOnDeath)
			{
				this.ResetEnemies(false);
			}
			if (this.IsCaffeinated())
			{
				this.m_fCoffeeTimer = -1f;
				this.m_fNextCoffeeSpawnTime = this.config.coffeesRandomSpawnTime.GetRandom();
			}
			this.SetWindowsState(MiniGameMaze.WindowsState.Whole);
			return;
		}
		this.invertColorsPost.enabled = false;
		this.SetPositionFromTile(1, 8, out this.m_hGhost.m_vInitialPos);
		this.SetPositionFromTile(this.config.numTiles.x - 1, 5, out this.m_hRenzo.m_vInitialPos);
		this.SetPositionFromTile(6, this.config.numTiles.y - 1, out this.m_hRudi.m_vInitialPos);
		int j = 0;
		int num = this.m_hNumPickupsOnField.Length;
		while (j < num)
		{
			this.m_hNumPickupsOnField[j] = 0;
			j++;
		}
		this.m_nLevelSpawnedInitialRoses = 0;
		this.m_fLoreleiInvincibleTimer = -1f;
		this.m_fMovementSpeedModifier = 0f;
		this.m_fGlassesTimer = -1f;
		this.m_fCoffeeTimer = -1f;
		this.m_fNextRoseSpawnTime = -1f;
		this.m_fNextGlassesSpawnTime = -1f;
		this.m_fNextCoffeeSpawnTime = -1f;
		this.m_fGameplayPause = -1f;
		this.m_nNumPickedLastDollar = 0;
		this.m_nGraveMissionState = MiniGameMaze.GraveMissionState.NotActive;
		this.SetWindowsState(MiniGameMaze.WindowsState.Whole);
		this.m_sessionState.Reset();
		this.ResetEnemies(false);
		this.m_hPickups.Clear();
		this.m_map.ResetTileInfo();
		this.m_map.ChangeTileInfo(7, 7, MiniGameMaze.TileInfo.HasGraveStone, true);
		this.m_map.ChangeTileInfo(0, 0, MiniGameMaze.TileInfo.HasWindow, true);
		this.m_map.ChangeTileInfo(this.config.numTiles.x - 1, 0, MiniGameMaze.TileInfo.HasWindow, true);
		this.m_map.ChangeTileInfo(0, this.config.numTiles.y - 1, MiniGameMaze.TileInfo.HasWindow, true);
		this.m_map.ChangeTileInfo(this.config.numTiles.x - 1, this.config.numTiles.y - 1, MiniGameMaze.TileInfo.HasWindow, true);
		this.m_map.ChangeTileInfo(7, 8, MiniGameMaze.TileInfo.Invalid, true);
		this.m_map.ChangeTileInfo(7, 9, MiniGameMaze.TileInfo.Invalid, true);
		this.SpawnKeys();
		this.SpawnEyes();
		this.SpawnDollars();
		this.m_map.ChangeTileInfo(7, 8, MiniGameMaze.TileInfo.Invalid, false);
		this.m_map.ChangeTileInfo(7, 9, MiniGameMaze.TileInfo.Invalid, false);
		this.RecalculateMovementSpeedModifier();
		this.m_fNextRoseSpawnTime = this.config.roseInitialSpawnTime.GetRandom();
		this.m_fNextGlassesSpawnTime = this.config.glassesInitialSpawnTime.GetRandom();
		this.m_fNextCoffeeSpawnTime = this.config.coffeesRandomSpawnTime.GetRandom();
		MiniGameMazeConfig.RenzoLevelSettings renzoLevelSettings;
		if (this.config.GetCharacterSetting<MiniGameMazeConfig.RenzoLevelSettings>(MiniGameMaze.CharacterID.Renzo, this.m_nLevel, out renzoLevelSettings))
		{
			Vector2Int renzoSpawnTile = this.GetRenzoSpawnTile((int)renzoLevelSettings.spawnSection);
			this.SetPositionFromTile(renzoSpawnTile.x, renzoSpawnTile.y, out this.m_hRenzo.m_vInitialPos);
			this.m_hRenzo.m_vPosition = this.m_hRenzo.m_vInitialPos;
		}
	}

	// Token: 0x06001665 RID: 5733 RVA: 0x000C80B0 File Offset: 0x000C62B0
	private void Game_InitGameSession()
	{
		this.m_fGameplayStateTime = 0f;
		this.m_nGameplayState = MiniGameMaze.GameplayState.Intro;
		this.GotoGameplayState(MiniGameMaze.GameplayState.Intro);
		this.m_nLives = this.config.defaultNumExtraLives;
		this.m_nLastLifeScore = (this.m_nScore = 0);
		this.m_nLevel = 0;
		this.ResetGameplay(false);
		this.m_sessionState.Reset();
	}

	// Token: 0x06001666 RID: 5734 RVA: 0x000C8110 File Offset: 0x000C6310
	private void SpawnDollars()
	{
		this.SpawnItemTypeEvenAcrossSections(MiniGameMaze.PickupType.Dollar, this.config.dollarCount);
	}

	// Token: 0x06001667 RID: 5735 RVA: 0x000C8124 File Offset: 0x000C6324
	private void SpawnKeys()
	{
		MiniGameMaze.l_hTempIndicesA.Clear();
		MiniGameMaze.l_hTempIndicesB.Clear();
		MiniGameMaze.l_hTempIndicesC.Clear();
		this.SpawnItemInSection(MiniGameMaze.PickupType.Key, 0, 0, 7, 0);
		this.SpawnItemInSection(MiniGameMaze.PickupType.Key, 0, 0, 7, 0);
		this.SpawnItemInSection(MiniGameMaze.PickupType.Key, 1, 0, 7, 0);
		this.SpawnItemInSection(MiniGameMaze.PickupType.Key, 1, 0, 7, 0);
		this.SpawnItemInSection(MiniGameMaze.PickupType.Key, 1, 0, 7, 0);
		this.SpawnItemInSection(MiniGameMaze.PickupType.Key, 1, 0, 7, 0);
		this.SpawnItemInSection(MiniGameMaze.PickupType.Key, 1, 0, 7, 0);
		this.m_map.ChangeTileInfo(10, 3, MiniGameMaze.TileInfo.Invalid, true);
		this.m_map.ChangeTileInfo(10, 4, MiniGameMaze.TileInfo.Invalid, true);
		this.SpawnItemInSection(MiniGameMaze.PickupType.Key, 2, 0, 7, 0);
		this.SpawnItemInSection(MiniGameMaze.PickupType.Key, 2, 0, 7, 0);
		this.m_map.ChangeTileInfo(10, 3, MiniGameMaze.TileInfo.Invalid, false);
		this.m_map.ChangeTileInfo(10, 4, MiniGameMaze.TileInfo.Invalid, false);
		MiniGameMaze.AddRange(MiniGameMaze.l_hTempIndicesA, 2, 4, 0, 1);
		this.SpawnPickupsFromSectionTiles(MiniGameMaze.PickupType.Key, 1, 0, 1, MiniGameMaze.l_hTempIndicesA);
		MiniGameMaze.l_hTempIndicesA.Clear();
		MiniGameMaze.AddRange(MiniGameMaze.l_hTempIndicesA, 0, 1, 0, 4);
		MiniGameMaze.AddRange(MiniGameMaze.l_hTempIndicesB, 3, 4, 2, 4);
		this.SpawnPickupsFromSectionTiles(MiniGameMaze.PickupType.Key, 3, 1, 1, MiniGameMaze.l_hTempIndicesA);
		this.SpawnPickupsFromSectionTiles(MiniGameMaze.PickupType.Key, 1, 1, 1, MiniGameMaze.l_hTempIndicesB);
		MiniGameMaze.l_hTempIndicesA.Clear();
		MiniGameMaze.l_hTempIndicesB.Clear();
		MiniGameMaze.AddRange(MiniGameMaze.l_hTempIndicesA, 0, 4, 0, 4);
		MiniGameMaze.AddRange(MiniGameMaze.l_hTempIndicesB, 0, 1, 0, 1);
		MiniGameMaze.l_hTempIndicesB.Add(new Vector2Int(2, 0));
		MiniGameMaze.l_hTempIndicesA.RemoveRange(MiniGameMaze.l_hTempIndicesB);
		this.SpawnPickupsFromSectionTiles(MiniGameMaze.PickupType.Key, 3, 2, 1, MiniGameMaze.l_hTempIndicesA);
		MiniGameMaze.l_hTempIndicesA.Clear();
		MiniGameMaze.l_hTempIndicesB.Clear();
		MiniGameMaze.AddRange(MiniGameMaze.l_hTempIndicesA, 0, 0, 0, 4);
		MiniGameMaze.AddRange(MiniGameMaze.l_hTempIndicesA, 2, 3, 2, 4);
		MiniGameMaze.AddRange(MiniGameMaze.l_hTempIndicesA, 4, 4, 3, 4);
		MiniGameMaze.AddRange(MiniGameMaze.l_hTempIndicesB, 2, 4, 0, 1);
		MiniGameMaze.l_hTempIndicesB.Add(new Vector2Int(4, 2));
		this.SpawnPickupsFromSectionTiles(MiniGameMaze.PickupType.Key, 3, 0, 2, MiniGameMaze.l_hTempIndicesA);
		this.SpawnPickupsFromSectionTiles(MiniGameMaze.PickupType.Key, 1, 0, 2, MiniGameMaze.l_hTempIndicesB);
		MiniGameMaze.l_hTempIndicesA.Clear();
		MiniGameMaze.l_hTempIndicesB.Clear();
		MiniGameMaze.AddRange(MiniGameMaze.l_hTempIndicesA, 0, 2, 3, 4);
		MiniGameMaze.AddRange(MiniGameMaze.l_hTempIndicesA, 2, 4, 2, 2);
		MiniGameMaze.AddRange(MiniGameMaze.l_hTempIndicesA, 4, 4, 0, 1);
		MiniGameMaze.AddRange(MiniGameMaze.l_hTempIndicesB, 2, 3, 0, 0);
		MiniGameMaze.AddRange(MiniGameMaze.l_hTempIndicesB, 0, 3, 1, 1);
		MiniGameMaze.AddRange(MiniGameMaze.l_hTempIndicesB, 0, 1, 2, 2);
		this.SpawnPickupsFromSectionTiles(MiniGameMaze.PickupType.Key, 3, 2, 2, MiniGameMaze.l_hTempIndicesA);
		this.SpawnPickupsFromSectionTiles(MiniGameMaze.PickupType.Key, 2, 2, 2, MiniGameMaze.l_hTempIndicesB);
	}

	// Token: 0x06001668 RID: 5736 RVA: 0x000C83C4 File Offset: 0x000C65C4
	private static void AddRange(List<Vector2Int> hList, int nStartX, int nEndXInclusive, int nStartY, int nEndYInclusive)
	{
		for (int i = nStartX; i <= nEndXInclusive; i++)
		{
			for (int j = nStartY; j <= nEndYInclusive; j++)
			{
				hList.Add(new Vector2Int(i, j));
			}
		}
	}

	// Token: 0x06001669 RID: 5737 RVA: 0x000C83F8 File Offset: 0x000C65F8
	private void SpawnPickupsFromSectionTiles(MiniGameMaze.PickupType nType, int nCount, int nSectionX, int nSectionY, List<Vector2Int> hTiles)
	{
		int num = 0;
		while (num < nCount && hTiles.Count > 0)
		{
			int num2 = global::UnityEngine.Random.Range(0, hTiles.Count);
			Vector2Int vector2Int = hTiles[num2];
			hTiles.RemoveCyclicAt(num2);
			int num3 = vector2Int.x + nSectionX * 5;
			int num4 = vector2Int.y + nSectionY * 5;
			int num5 = num3 + num4 * this.config.numTiles.x;
			if ((this.m_map.GetTileInfo(num5) & MiniGameMaze.TileInfo.ItemBlockers) == MiniGameMaze.TileInfo.None)
			{
				this.AddPickup(nType, num3, num4);
				num++;
			}
		}
	}

	// Token: 0x0600166A RID: 5738 RVA: 0x000C8494 File Offset: 0x000C6694
	private void SpawnEyes()
	{
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				this.SpawnItemInSection(MiniGameMaze.PickupType.Eye, i, j, 7, 0);
			}
		}
	}

	// Token: 0x0600166B RID: 5739 RVA: 0x000C84C8 File Offset: 0x000C66C8
	private void SpawnCoffee()
	{
		if (this.m_sessionState.m_nCoffeesSpawned >= this.GetCurrentLevelSettings().pickups.coffeeMaxSpawnCount)
		{
			return;
		}
		this.m_sessionState.m_nCoffeesSpawned = this.m_sessionState.m_nCoffeesSpawned + 1;
		int num;
		int num2;
		this.GetTileFromPosition_Center(this.m_hLorelei.m_vPosition, out num, out num2);
		int num3 = num / 5;
		int num4 = num2 / 5 * 3 + num3;
		num4 = SGHelpers.GetNextRandomIndexNoRepeat(num4, 9);
		this.SpawnItemInSection(MiniGameMaze.PickupType.Coffee, num4 % 3, num4 / 3, num, num2);
	}

	// Token: 0x0600166C RID: 5740 RVA: 0x000C8540 File Offset: 0x000C6740
	private void SpawnDisc()
	{
		int num;
		int num2;
		this.GetTileFromPosition_Center(this.m_hLorelei.m_vPosition, out num, out num2);
		int num3 = num / 5;
		int num4 = num2 / 5 * 3 + num3;
		num4 = SGHelpers.GetNextRandomIndexNoRepeat(num4, 9);
		this.SpawnItemInSection(MiniGameMaze.PickupType.Disc, num4 % 3, num4 / 3, num, num2);
	}

	// Token: 0x0600166D RID: 5741 RVA: 0x000C8588 File Offset: 0x000C6788
	private void SpawnItemTypeEvenAcrossSections(MiniGameMaze.PickupType nType, int nCount)
	{
		MiniGameMaze.l_hSectionIndices.Shuffle<int>();
		int num = nCount / 9;
		int num2 = nCount - num * 9;
		for (int i = 0; i < 9; i++)
		{
			int num3 = MiniGameMaze.l_hSectionIndices[i];
			int num4 = num3 % 3;
			int num5 = num3 / 3;
			int num6 = num;
			if ((num4 != 1 || num5 != 0) && num2 > 0)
			{
				num2--;
				num6++;
			}
			for (int j = 0; j < num6; j++)
			{
				this.SpawnItemInSection(nType, num4, num5, 7, 0);
			}
		}
	}

	// Token: 0x0600166E RID: 5742 RVA: 0x000C8604 File Offset: 0x000C6804
	private bool SpawnItemInSection(MiniGameMaze.PickupType nType, int nSectionX, int nSectionY, int nLoreleiTileX, int nLoreleiTileY)
	{
		int num = global::UnityEngine.Random.Range(0, 25);
		for (int i = 0; i < 25; i++)
		{
			int num2 = num + i;
			int num3 = num2 % 5 + nSectionX * 5;
			int num4 = num2 / 5 + nSectionY * 5;
			int num5 = num3 + num4 * this.config.numTiles.x;
			if ((this.m_map.GetTileInfo(num5) & MiniGameMaze.TileInfo.ItemBlockers) == MiniGameMaze.TileInfo.None)
			{
				if (nLoreleiTileX != num3 || nLoreleiTileY != num4)
				{
					this.AddPickup(nType, num3, num4);
					return true;
				}
			}
			else
			{
				int num6 = SGHelpers.GetNextRandomIndexNoRepeat(num, 25) + i;
				num3 = num6 % 5 + nSectionX * 5;
				num4 = num6 / 5 + nSectionY * 5;
				num5 = num3 + num4 * this.config.numTiles.x;
				if ((this.m_map.GetTileInfo(num5) & MiniGameMaze.TileInfo.ItemBlockers) == MiniGameMaze.TileInfo.None && (nLoreleiTileX != num3 || nLoreleiTileY != num4))
				{
					this.AddPickup(nType, num3, num4);
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600166F RID: 5743 RVA: 0x000C86E4 File Offset: 0x000C68E4
	private void SpawnGlasses()
	{
		if (this.m_sessionState.m_nNumScoreGlasses >= this.GetCurrentLevelSettings().pickups.glassesMaxSpawnCount)
		{
			return;
		}
		int num;
		int num2;
		this.GetTileFromPosition_Center(this.m_hLorelei.m_vPosition, out num, out num2);
		int num3 = num % 3 + num2 / 3;
		num3 = SGHelpers.GetNextRandomIndexNoRepeat(num3, 9);
		this.m_map.ChangeTileInfo(num - 1, num2, MiniGameMaze.TileInfo.Invalid, true);
		this.m_map.ChangeTileInfo(num + 1, num2, MiniGameMaze.TileInfo.Invalid, true);
		this.m_map.ChangeTileInfo(num, num2 - 1, MiniGameMaze.TileInfo.Invalid, true);
		this.m_map.ChangeTileInfo(num, num2 + 1, MiniGameMaze.TileInfo.Invalid, true);
		for (int i = 0; i < 8; i++)
		{
			int num4 = (num3 + i) % 9;
			int num5 = num4 % 3;
			int num6 = num4 / 3;
			if (this.SpawnItemInSection(MiniGameMaze.PickupType.Glasses, num5, num6, num, num2))
			{
				break;
			}
		}
		this.m_map.ChangeTileInfo(num - 1, num2, MiniGameMaze.TileInfo.Invalid, false);
		this.m_map.ChangeTileInfo(num + 1, num2, MiniGameMaze.TileInfo.Invalid, false);
		this.m_map.ChangeTileInfo(num, num2 - 1, MiniGameMaze.TileInfo.Invalid, false);
		this.m_map.ChangeTileInfo(num, num2 + 1, MiniGameMaze.TileInfo.Invalid, false);
	}

	// Token: 0x06001670 RID: 5744 RVA: 0x000C87F0 File Offset: 0x000C69F0
	private void SpawnInitalRose()
	{
		if (this.m_nLevelSpawnedInitialRoses >= this.GetCurrentLevelSettings().pickups.rosesMaxSpawnCount)
		{
			return;
		}
		this.m_nLevelSpawnedInitialRoses++;
		this.m_nPickedRosesSequence = 0;
		this.m_fRosesTimer = -1f;
		int num = this.config.numTiles.x * this.config.numTiles.y;
		int num2 = 1000;
		while (--num2 >= 0)
		{
			int num3 = global::UnityEngine.Random.Range(0, num);
			if ((this.m_map.GetTileInfo(num3) & MiniGameMaze.TileInfo.ItemBlockers) == MiniGameMaze.TileInfo.None)
			{
				int num4 = num3 % this.config.numTiles.x;
				int num5 = num3 / this.config.numTiles.x;
				if (Vector2.Distance(this.m_hLorelei.m_vPosition, new Vector2((float)num4, (float)num5)) >= 5f)
				{
					this.AddPickup(MiniGameMaze.PickupType.Rose, num4, num5);
					return;
				}
			}
		}
		Debug.LogError("SpawnInitalRose Failed");
	}

	// Token: 0x06001671 RID: 5745 RVA: 0x000C88F0 File Offset: 0x000C6AF0
	private bool GetRandomPosition(MiniGameMaze.TileCoord[] hTileStack, int nNumMoves, int nCurrentX, int nCurrentY, out MiniGameMaze.TileCoord pos)
	{
		nNumMoves++;
		MiniGameMaze.l_hActiveSearchTileStack = hTileStack;
		pos.x = (pos.y = -1);
		if (this.GetRandomPosition_Recursive(0, nNumMoves, new MiniGameMaze.TileCoord(nCurrentX, nCurrentY), MiniGameMaze.Direction.None))
		{
			pos = MiniGameMaze.l_hActiveSearchTileStack[nNumMoves];
		}
		MiniGameMaze.l_hActiveSearchTileStack = null;
		return pos.x >= 0;
	}

	// Token: 0x06001672 RID: 5746 RVA: 0x000C8954 File Offset: 0x000C6B54
	private void SpawnNextRose(int nLastRoseX, int nLastRoseY)
	{
		for (int i = 5; i > 2; i--)
		{
			MiniGameMaze.TileCoord tileCoord;
			if (this.GetRandomPosition(MiniGameMaze.l_hRoseTileStack, i, nLastRoseX, nLastRoseY, out tileCoord))
			{
				this.AddPickup(MiniGameMaze.PickupType.Rose, tileCoord.x, tileCoord.y);
				return;
			}
		}
	}

	// Token: 0x06001673 RID: 5747 RVA: 0x000C8993 File Offset: 0x000C6B93
	private static void RandomDirs(ref MiniGameMaze.Direction a, ref MiniGameMaze.Direction b, MiniGameMaze.Direction nPotentialA, MiniGameMaze.Direction nPotentialB, MiniGameMaze.Direction nBlockMask)
	{
		a = nPotentialA & ~nBlockMask;
		b = nPotentialB & ~nBlockMask;
		if (global::UnityEngine.Random.Range(0, 2) == 0)
		{
			SGHelpers.Swap<MiniGameMaze.Direction>(ref a, ref b);
		}
	}

	// Token: 0x06001674 RID: 5748 RVA: 0x000C89B4 File Offset: 0x000C6BB4
	private bool GetRandomPosition_Recursive(int nMoveCounter, int nRequestedMoves, MiniGameMaze.TileCoord coord, MiniGameMaze.Direction nDir)
	{
		int num = nMoveCounter++;
		MiniGameMaze.l_hActiveSearchTileStack[num] = coord;
		if (num == nRequestedMoves)
		{
			return (this.m_map.GetTileInfo(coord.x, coord.y) & MiniGameMaze.TileInfo.ItemBlockers) == MiniGameMaze.TileInfo.None;
		}
		if (nDir != MiniGameMaze.Direction.None)
		{
			if (!this.m_map.CanMoveInDir(nDir, coord.x, coord.y))
			{
				MiniGameMaze.l_hActiveSearchTileStack[num] = default(MiniGameMaze.TileCoord);
				return false;
			}
			if (this.m_map.HasOpenWallAt(nDir, coord.x, coord.y))
			{
				MiniGameMaze.l_hActiveSearchTileStack[num] = default(MiniGameMaze.TileCoord);
				return false;
			}
		}
		if (nDir != MiniGameMaze.Direction.None)
		{
			switch (nDir)
			{
			case MiniGameMaze.Direction.Up:
				coord.y--;
				nDir = MiniGameMaze.Direction.Down;
				break;
			case MiniGameMaze.Direction.Down:
				coord.y++;
				nDir = MiniGameMaze.Direction.Up;
				break;
			case (MiniGameMaze.Direction)3:
				break;
			case MiniGameMaze.Direction.Left:
				coord.x--;
				nDir = MiniGameMaze.Direction.Right;
				break;
			default:
				if (nDir == MiniGameMaze.Direction.Right)
				{
					coord.x++;
					nDir = MiniGameMaze.Direction.Left;
				}
				break;
			}
			for (int i = 0; i < num; i++)
			{
				if (MiniGameMaze.l_hActiveSearchTileStack[i].Compare(ref coord))
				{
					return false;
				}
			}
		}
		if (coord.x == 0)
		{
			if (coord.y == 0 || coord.y == this.config.numTiles.y - 1)
			{
				MiniGameMaze.l_hActiveSearchTileStack[num] = default(MiniGameMaze.TileCoord);
				return false;
			}
		}
		else if (coord.x == this.config.numTiles.x - 1 && (coord.y == 0 || coord.y == this.config.numTiles.y - 1))
		{
			MiniGameMaze.l_hActiveSearchTileStack[num] = default(MiniGameMaze.TileCoord);
			return false;
		}
		MiniGameMaze.Direction direction = MiniGameMaze.Direction.None;
		MiniGameMaze.Direction direction2 = MiniGameMaze.Direction.None;
		MiniGameMaze.Direction direction3 = MiniGameMaze.Direction.None;
		MiniGameMaze.Direction direction4 = MiniGameMaze.Direction.None;
		if (global::UnityEngine.Random.Range(0, 2) == 0)
		{
			MiniGameMaze.RandomDirs(ref direction, ref direction2, MiniGameMaze.Direction.Left, MiniGameMaze.Direction.Right, nDir);
			MiniGameMaze.RandomDirs(ref direction3, ref direction4, MiniGameMaze.Direction.Up, MiniGameMaze.Direction.Down, nDir);
		}
		else
		{
			MiniGameMaze.RandomDirs(ref direction, ref direction2, MiniGameMaze.Direction.Up, MiniGameMaze.Direction.Down, nDir);
			MiniGameMaze.RandomDirs(ref direction3, ref direction4, MiniGameMaze.Direction.Left, MiniGameMaze.Direction.Right, nDir);
		}
		if (direction != MiniGameMaze.Direction.None && this.GetRandomPosition_Recursive(nMoveCounter, nRequestedMoves, coord, direction))
		{
			return true;
		}
		if (direction2 != MiniGameMaze.Direction.None && this.GetRandomPosition_Recursive(nMoveCounter, nRequestedMoves, coord, direction2))
		{
			return true;
		}
		if (direction3 != MiniGameMaze.Direction.None && this.GetRandomPosition_Recursive(nMoveCounter, nRequestedMoves, coord, direction3))
		{
			return true;
		}
		if (direction4 != MiniGameMaze.Direction.None && this.GetRandomPosition_Recursive(nMoveCounter, nRequestedMoves, coord, direction4))
		{
			return true;
		}
		MiniGameMaze.l_hActiveSearchTileStack[num] = default(MiniGameMaze.TileCoord);
		return false;
	}

	// Token: 0x06001675 RID: 5749 RVA: 0x000C8C24 File Offset: 0x000C6E24
	private bool CanLorenzoKill(MiniGameMaze.CharacterLorenzo hLorenzo)
	{
		MiniGameMazeConfig.LorenzoLevelSettings lorenzoLevelSettings;
		return this.config.GetCharacterSetting<MiniGameMazeConfig.LorenzoLevelSettings>(MiniGameMaze.CharacterID.Lorenzo, this.m_nLevel, out lorenzoLevelSettings) && hLorenzo.m_nState > MiniGameMaze.CharacterLorenzo.State.Spawn && (hLorenzo.m_bIsStuckLoreleiKiller || hLorenzo.m_fLifeTime + this.config.lorenzo.despawnBlinkTime <= (float)lorenzoLevelSettings.maxLifeTime);
	}

	// Token: 0x06001676 RID: 5750 RVA: 0x000C8C80 File Offset: 0x000C6E80
	private void Game_PrepareFrame(MaterialPropertyBlock hSharedBlock)
	{
		if (this.m_nGameplayState == MiniGameMaze.GameplayState.LifeLost && this.m_fLifeLostTransitionTriggerTime >= 0f)
		{
			return;
		}
		Mesh imageMesh = SGHelpers.Rendering.Meshes.GetImageMesh();
		Mesh imageMeshTopLeft = SGHelpers.Rendering.Meshes.GetImageMeshTopLeft();
		if (this.config.maze != null)
		{
			hSharedBlock.Clear();
			hSharedBlock.SetTexture(SGShaderParam.MainTex, this.config.maze);
			Vector3 vector = new Vector3((float)this.config.maze.width, (float)this.config.maze.height, 1f);
			Vector2 vector2 = new Vector2(-2f, -2f);
			this.m_hCommandBuffer.DrawMesh(imageMeshTopLeft, this.m_mParentTransform * Matrix4x4.TRS(MiniGameMaze.GameplayCoordToRenderCoord(this.config.playingFieldPosition + vector2), Quaternion.identity, vector), this.config.material, 0, 0, hSharedBlock);
			this.m_map.DrawDoors(ref this.m_mParentTransform, this.m_hCommandBuffer, this.config, this.config.playingFieldPosition, hSharedBlock);
			this.m_map.DrawOpenPathModifiers(ref this.m_mParentTransform, this.m_hCommandBuffer, this.config, this.config.playingFieldPosition, hSharedBlock);
			int i = 0;
			int count = this.m_hActiveLorenzos.Count;
			while (i < count)
			{
				MiniGameMaze.CharacterLorenzo characterLorenzo = this.m_hActiveLorenzos[i];
				if (!characterLorenzo.m_bDead && characterLorenzo.m_nState == MiniGameMaze.CharacterLorenzo.State.RemoveWall)
				{
					this.m_map.DrawWallOpeningAnimation(characterLorenzo, characterLorenzo.m_fStateTime, ref this.m_mParentTransform, this.m_hCommandBuffer, this.config, this.config.playingFieldPosition, hSharedBlock);
				}
				i++;
			}
		}
		this.DrawWindows(hSharedBlock);
		SGSprite sgsprite = this.config.sprites.graveStoneSprite;
		MiniGameMaze.GraveMissionState nGraveMissionState = this.m_nGraveMissionState;
		float num;
		if (nGraveMissionState != MiniGameMaze.GraveMissionState.Active)
		{
			if (nGraveMissionState == MiniGameMaze.GraveMissionState.Completed)
			{
				sgsprite = this.config.sprites.graveStoneLitSprite;
			}
		}
		else if (SGHelpers.Jitter.GetCyclicDataFromFrequency(this.m_fStateTime, this.config.graveActiveBlinkFrequency, out num))
		{
			if ((int)num % 2 == 1)
			{
				sgsprite = this.config.sprites.graveStoneLitSprite;
			}
			else if (this.config.graveActiveBlinkWholeGrave)
			{
				sgsprite = null;
			}
		}
		if (sgsprite != null)
		{
			this.DrawSpriteAtTile(sgsprite, 7, 7, hSharedBlock);
		}
		SGSprite sgsprite2 = null;
		Vector3 one = Vector3.one;
		int j = 0;
		int count2 = this.m_hPickups.Count;
		while (j < count2)
		{
			MiniGameMaze.Pickup pickup = this.m_hPickups[j];
			SGSprite sgsprite3;
			Texture2D texture2D;
			int num2;
			this.config.sprites.GetSpriteDataFromPickupType(pickup.m_nPickupType, out sgsprite3, out texture2D, out num2);
			if (texture2D != null)
			{
				this.DrawSpriteFromAnimationAtlasAtTile(sgsprite3, texture2D, Time.time, num2, pickup.m_nTileX, pickup.m_nTileY, hSharedBlock);
				sgsprite2 = null;
			}
			else
			{
				if (sgsprite2 != sgsprite3)
				{
					float num3;
					float num4;
					sgsprite3.GetSize(out num3, out num4);
					sgsprite3.ApplyToBlock(hSharedBlock);
					one.x = num3;
					one.y = num4;
					sgsprite2 = sgsprite3;
				}
				this.DrawPropertyBlockAtTile(pickup.m_nTileX, pickup.m_nTileY, one, hSharedBlock);
			}
			j++;
		}
		this.DrawCharacter(this.m_hLorelei, hSharedBlock);
		if (this.m_nGameplayState != MiniGameMaze.GameplayState.Intro && this.m_nGameplayState != MiniGameMaze.GameplayState.LifeLost)
		{
			bool flag = true;
			if (!this.AreGlassesActivated() && this.m_hGhost.m_nState == MiniGameMaze.CharacterGhost.State.Spawn)
			{
				flag = Mathf.FloorToInt((float)this.config.spriteAnimFrameRate * this.m_hGhost.m_fStateTime) % 2 == 0;
			}
			if (flag)
			{
				this.DrawCharacter(this.m_hGhost, hSharedBlock);
			}
			this.DrawCharacter(this.m_hRudi, hSharedBlock);
			bool flag2 = true;
			if (this.m_hRenzo.m_nState == MiniGameMaze.CharacterRenzo.State.Spawn)
			{
				flag2 = Mathf.FloorToInt((float)this.config.spriteAnimFrameRate * this.m_hRenzo.m_fStateTime) % 2 == 0;
			}
			if (flag2)
			{
				this.DrawCharacter(this.m_hRenzo, hSharedBlock);
			}
			MiniGameMazeConfig.LorenzoLevelSettings lorenzoLevelSettings;
			if (this.config.GetCharacterSetting<MiniGameMazeConfig.LorenzoLevelSettings>(MiniGameMaze.CharacterID.Lorenzo, this.m_nLevel, out lorenzoLevelSettings))
			{
				int k = 0;
				int count3 = this.m_hActiveLorenzos.Count;
				while (k < count3)
				{
					bool flag3 = true;
					MiniGameMaze.CharacterLorenzo characterLorenzo2 = this.m_hActiveLorenzos[k];
					if (!this.AreGlassesActivated() && !characterLorenzo2.m_bIsStuckLoreleiKiller)
					{
						bool flag4 = characterLorenzo2.m_nState == MiniGameMaze.CharacterLorenzo.State.Spawn || characterLorenzo2.m_nState == MiniGameMaze.CharacterLorenzo.State.Respawn;
						if (lorenzoLevelSettings.maxLifeTime > 0)
						{
							flag4 |= characterLorenzo2.m_fLifeTime + this.config.lorenzo.despawnBlinkTime > (float)lorenzoLevelSettings.maxLifeTime;
						}
						if (flag4)
						{
							flag3 = Mathf.FloorToInt((float)this.config.spriteAnimFrameRate * this.m_fStateTime) % 2 == 0;
						}
					}
					if (flag3)
					{
						this.DrawCharacter(characterLorenzo2, hSharedBlock);
					}
					k++;
				}
			}
			if (this.config.renzo.bulletTexture != null)
			{
				hSharedBlock.Clear();
				hSharedBlock.SetTexture(SGShaderParam.MainTex, this.config.renzo.bulletTexture);
				Vector3 vector3 = new Vector3((float)this.config.renzo.bulletTexture.width, (float)this.config.renzo.bulletTexture.height, 1f);
				int l = 0;
				int count4 = this.m_hBullets.Count;
				while (l < count4)
				{
					Vector3 vector4 = MiniGameMaze.GameplayCoordToRenderCoord(this.m_hBullets[l].m_vPosition + this.config.playingFieldPosition);
					this.m_hCommandBuffer.DrawMesh(imageMeshTopLeft, this.m_mParentTransform * Matrix4x4.TRS(vector4, Quaternion.identity, vector3), this.config.material, 0, 0, hSharedBlock);
					l++;
				}
			}
			int m = 0;
			int count5 = this.m_hScorePopups.Count;
			while (m < count5)
			{
				MiniGameMaze.ScorePopUp scorePopUp = this.m_hScorePopups[m];
				float num5 = 0f;
				if (this.config.popupAnimationTime > 0f)
				{
					num5 = Mathf.Clamp01((scorePopUp.m_fLifeTime - this.config.popupAnimationWait) / this.config.popupAnimationTime) * (float)this.config.popupAnimationOffet;
				}
				this.DrawNumbers(this.config.menu.scoreFirstNumber, scorePopUp.m_vPosition.x, scorePopUp.m_vPosition.y - (int)num5, scorePopUp.m_nScore, 0, hSharedBlock, SGAlignmentHorizontal.Center);
				m++;
			}
		}
		this.Game_DrawScorePanel(hSharedBlock);
		if (this.m_nGameplayState == MiniGameMaze.GameplayState.CompleteGraveMission)
		{
			hSharedBlock.Clear();
			this.config.sprites.eyeSprite.ApplyToBlock(hSharedBlock);
			Vector3 vector5;
			this.config.sprites.eyeSprite.GetSize(out vector5.x, out vector5.y);
			vector5.z = 1f;
			int n = 0;
			int num6 = this.m_vGraveAnimationPositions.Length;
			while (n < num6)
			{
				Vector3 vector6 = MiniGameMaze.GameplayCoordToRenderCoord(this.m_vGraveAnimationPositions[n] + this.config.playingFieldPosition);
				this.m_hCommandBuffer.DrawMesh(imageMesh, this.m_mParentTransform * Matrix4x4.TRS(vector6, Quaternion.identity, vector5), this.config.material, 0, 0, hSharedBlock);
				n++;
			}
		}
		if (this.m_nGameplayState == MiniGameMaze.GameplayState.Intro)
		{
			if (this.m_fGameplayStateTime < this.config.ingameUI.levelTime)
			{
				int num7 = this.m_nLevel + 1;
				int num8 = SGFW.GameUtils.ExtractDigitsReversed(num7, MiniGameMaze.l_hNumCache);
				int num9 = (int)this.config.ingameUI.gameOverNumbersFirst.GetWidth();
				int num10;
				int num11;
				this.config.menu.highScoreStage.GetSize(out num10, out num11);
				int num12 = this.config.playingFieldPosition.x - 2 + this.config.maze.width / 2 - (num8 * num9 + num10 + num9) / 2;
				Vector2 vector7 = new Vector2(180f, this.config.ingameUI.getReady.GetHeight());
				Vector3 zero = Vector3.zero;
				zero.y = 90f + ((float)(-(float)this.config.ingameUI.messagesTextPosY) - vector7.y * 0.5f);
				hSharedBlock.SetTexture(SGShaderParam.MainTex, SGHelpers.Rendering.Textures.GetBlackTextureFullAlpha());
				this.m_hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMesh(), this.m_mParentTransform * Matrix4x4.TRS(zero, Quaternion.identity, vector7), this.config.material, 0, 0, hSharedBlock);
				this.DrawMenuSpriteTopLeftAlignedAt(this.config.menu.highScoreStage, num12, this.config.ingameUI.messagesTextPosY, hSharedBlock);
				this.DrawNumbers(this.config.ingameUI.gameOverNumbersFirst, num12 + num10 + num9, this.config.ingameUI.messagesTextPosY, num7, 0, hSharedBlock, SGAlignmentHorizontal.Left);
			}
			else if (this.m_fGameplayStateTime < this.config.ingameUI.levelTime + this.config.ingameUI.getReadyTime)
			{
				this.DrawMenuSpriteAt(this.config.ingameUI.getReady, this.config.ingameUI.messagesTextPosY, hSharedBlock, false, true, true);
			}
			else
			{
				this.DrawMenuSpriteAt(this.config.ingameUI.go, this.config.ingameUI.messagesTextPosY, hSharedBlock, false, true, true);
			}
		}
		if (this.m_nGameplayState == MiniGameMaze.GameplayState.LevelComplete)
		{
			this.Draw_IngameScoreScreen(hSharedBlock);
		}
	}

	// Token: 0x06001677 RID: 5751 RVA: 0x000C9600 File Offset: 0x000C7800
	private void DrawWindows(MaterialPropertyBlock hSharedBlock)
	{
		hSharedBlock.Clear();
		Vector3 vector;
		vector.x = (float)(this.config.playingFieldPosition.x - 90);
		vector.y = (float)(90 - this.config.playingFieldPosition.y);
		vector.z = 0f;
		Vector3 vector2;
		vector2.z = 1f;
		if (this.m_nWindowsState != MiniGameMaze.WindowsState.Whole)
		{
			this.config.sprites.windowBrokenSprite.ApplyToBlock(hSharedBlock);
		}
		else
		{
			this.config.sprites.windowSprite.ApplyToBlock(hSharedBlock);
		}
		this.config.sprites.windowSprite.GetSize(out vector2.x, out vector2.y);
		if (this.config.windowsAnimationSheet != null && (this.m_nWindowsState == MiniGameMaze.WindowsState.Reparing || this.m_nWindowsState == MiniGameMaze.WindowsState.Breaking))
		{
			int num = this.config.windowsAnimationFrames.Length;
			if (num > 0)
			{
				int num2 = num - 1;
				int num3 = Mathf.Min(Mathf.FloorToInt(this.m_fWindowsStateTime / this.config.windowsAnimationTime * (float)num2), num2);
				if (this.m_nWindowsState == MiniGameMaze.WindowsState.Reparing)
				{
					num3 = num2 - num3;
				}
				int num4 = this.config.windowsAnimationFrames[num3];
				if (num4 >= 0)
				{
					if (num4 == 0)
					{
						if (this.m_nWindowsState == MiniGameMaze.WindowsState.Reparing)
						{
							this.config.sprites.windowSprite.ApplyToBlock(hSharedBlock);
						}
						else
						{
							this.config.sprites.windowBrokenSprite.ApplyToBlock(hSharedBlock);
						}
					}
					else
					{
						vector.x -= (float)(this.config.tileSize.x / 2);
						vector.y += (float)(this.config.tileSize.y / 2);
						Vector4 uvtransformFromAutoSheet = SGSpriteSheet.GetUVTransformFromAutoSheet(this.config.windowsAnimationSheet, num4 - 1, 20, 20);
						hSharedBlock.SetTexture(SGShaderParam.MainTex, this.config.windowsAnimationSheet);
						hSharedBlock.SetVector(SGShaderParam.MainTex_ST, uvtransformFromAutoSheet);
						vector2.x = (vector2.y = 20f);
					}
				}
			}
		}
		if (!hSharedBlock.isEmpty)
		{
			Vector3 vector3 = Vector3.right * (float)(this.config.tileSize.x * (this.config.numTiles.x - 1));
			Vector3 vector4 = Vector3.down * (float)(this.config.tileSize.y * (this.config.numTiles.y - 1));
			Mesh imageMeshTopLeft = SGHelpers.Rendering.Meshes.GetImageMeshTopLeft();
			this.m_hCommandBuffer.DrawMesh(imageMeshTopLeft, this.m_mParentTransform * Matrix4x4.TRS(vector, Quaternion.identity, vector2), this.config.material, 0, 0, hSharedBlock);
			this.m_hCommandBuffer.DrawMesh(imageMeshTopLeft, this.m_mParentTransform * Matrix4x4.TRS(vector + vector3, Quaternion.identity, vector2), this.config.material, 0, 0, hSharedBlock);
			this.m_hCommandBuffer.DrawMesh(imageMeshTopLeft, this.m_mParentTransform * Matrix4x4.TRS(vector + vector4, Quaternion.identity, vector2), this.config.material, 0, 0, hSharedBlock);
			this.m_hCommandBuffer.DrawMesh(imageMeshTopLeft, this.m_mParentTransform * Matrix4x4.TRS(vector + vector3 + vector4, Quaternion.identity, vector2), this.config.material, 0, 0, hSharedBlock);
		}
	}

	// Token: 0x06001678 RID: 5752 RVA: 0x000C9989 File Offset: 0x000C7B89
	private bool IsGameCompleted()
	{
		return this.m_nLevel == 9;
	}

	// Token: 0x06001679 RID: 5753 RVA: 0x000C9998 File Offset: 0x000C7B98
	private void Draw_GameOverScreen(MaterialPropertyBlock hSharedBlock)
	{
		Mesh imageMeshTopLeft = SGHelpers.Rendering.Meshes.GetImageMeshTopLeft();
		hSharedBlock.Clear();
		int num = SGFW.GameUtils.ExtractDigitsReversed(this.m_nScore, MiniGameMaze.l_hNumCache);
		float num2;
		float num3;
		this.config.ingameUI.gameOverScoreText.GetSize(out num2, out num3);
		float num4;
		this.config.ingameUI.gameOverNumbersFirst.GetSize(out num4, out num3);
		if (this.IsGameCompleted())
		{
			this.config.ingameUI.finalScore.ApplyToBlock(hSharedBlock);
			float num5;
			float num6;
			this.config.ingameUI.finalScore.GetSize(out num5, out num6);
			this.DrawMenuSpriteTopLeftAlignedAt(this.config.ingameUI.finalScore, 90 - Mathf.FloorToInt(num5 * 0.5f), this.config.ingameUI.finalScoreOffsetY, hSharedBlock);
			int num7 = Mathf.FloorToInt(90f - (num4 * (float)num + 1f) * 0.5f);
			this.DrawNumbers(this.config.ingameUI.gameOverNumbersFirst, num7, this.config.ingameUI.finalScoreOffsetY + this.config.ingameUI.finalScoreScoreOffsetY, this.m_nScore, 0, hSharedBlock, SGAlignmentHorizontal.Left);
			return;
		}
		hSharedBlock.SetTexture(SGShaderParam.MainTex, this.config.ingameUI.gameOverTexture);
		Vector3 vector = new Vector3(-90f, 90f, 0f);
		Vector3 vector2 = new Vector3((float)this.config.ingameUI.gameOverTexture.width, (float)this.config.ingameUI.gameOverTexture.height, 1f);
		this.m_hCommandBuffer.DrawMesh(imageMeshTopLeft, this.m_mParentTransform * Matrix4x4.TRS(vector, Quaternion.identity, vector2), this.config.material, 0, 0, hSharedBlock);
		int num8 = Mathf.FloorToInt(90f - (num2 + (num4 * (float)num + 1f)) * 0.5f);
		this.DrawMenuSpriteTopLeftAlignedAt(this.config.ingameUI.gameOverScoreText, num8, this.config.ingameUI.gameOverScoreTextPosY, hSharedBlock);
		num8 += (int)num2 + (int)num4;
		this.DrawNumbers(this.config.ingameUI.gameOverNumbersFirst, num8, this.config.ingameUI.gameOverScoreTextPosY, this.m_nScore, 0, hSharedBlock, SGAlignmentHorizontal.Left);
	}

	// Token: 0x0600167A RID: 5754 RVA: 0x000C9BE4 File Offset: 0x000C7DE4
	private void GotoScoreMenuState(MiniGameMaze.ScoreMenuState nState)
	{
		this.m_nLastScoreCountSoundNumber = -1;
		this.m_nScoreMenuState = nState;
		this.m_fScoreMenuStateTimer = 0f;
		this.m_fScoreCountTimer = 0f;
		this.m_bInitScoreCountSoundNumber = true;
		this.m_fTimeSinceLastScoreSound = 0f;
		if (nState == MiniGameMaze.ScoreMenuState.Initial)
		{
			this.m_nBonus = 0;
			this.m_nBonusToAdd = 0;
		}
		if (nState > MiniGameMaze.ScoreMenuState.Initial && nState < MiniGameMaze.ScoreMenuState.AddBonus)
		{
			this.m_bIsInCountUp = true;
			this.m_fTimeSinceCountUpComplete = 0f;
		}
		if (nState == MiniGameMaze.ScoreMenuState.AddBonus)
		{
			this.m_nCountUpScore = this.m_nScore;
			this.m_nBonusToAdd = this.m_nBonus;
		}
	}

	// Token: 0x0600167B RID: 5755 RVA: 0x000C9C70 File Offset: 0x000C7E70
	private int GetScoreFromScoreMenuState(MiniGameMaze.ScoreMenuState nState)
	{
		switch (nState)
		{
		case MiniGameMaze.ScoreMenuState.Dollar:
			return this.m_sessionState.m_nNumScoreDollars;
		case MiniGameMaze.ScoreMenuState.Roses:
			return this.m_sessionState.m_nNumScoreRoses;
		case MiniGameMaze.ScoreMenuState.Glasses:
			return this.m_sessionState.m_nNumScoreGlasses;
		case MiniGameMaze.ScoreMenuState.Keys:
			return this.m_sessionState.m_nNumScoreKeys;
		case MiniGameMaze.ScoreMenuState.Rudi:
			return this.m_sessionState.m_nNumScoreKilledRudi;
		case MiniGameMaze.ScoreMenuState.Renzo:
			return this.m_sessionState.m_nNumScoreKilledRenzo;
		case MiniGameMaze.ScoreMenuState.Lorenzo:
			return this.m_sessionState.m_nNumScoreKilledLorenzo;
		case MiniGameMaze.ScoreMenuState.Ghost:
			return this.m_sessionState.m_nNumScoreKilledGhost;
		default:
			return -1;
		}
	}

	// Token: 0x0600167C RID: 5756 RVA: 0x000C9D08 File Offset: 0x000C7F08
	private void Game_UpdateScoreMenuState(float fDeltaTime, bool bInteractButtonDown)
	{
		this.m_fTimeSinceLastScoreSound += fDeltaTime;
		bool flag = false;
		MiniGameMaze.ScoreMenuState nScoreMenuState = this.m_nScoreMenuState;
		if (nScoreMenuState != MiniGameMaze.ScoreMenuState.Initial)
		{
			if (nScoreMenuState != MiniGameMaze.ScoreMenuState.AddBonus)
			{
				if (nScoreMenuState == MiniGameMaze.ScoreMenuState.BonusAdded)
				{
					if (this.m_fScoreMenuStateTimer > this.config.ingameScoreScreenUI.delayPostAddBonus)
					{
						flag = true;
					}
				}
			}
			else
			{
				if (this.m_bInitScoreCountSoundNumber)
				{
					this.m_bInitScoreCountSoundNumber = false;
					this.m_nLastScoreCountSoundNumber = this.m_nScore;
					this.m_fTimeSinceLastScoreSound = this.config.ingameScoreScreenUI.scoreCountMinSoundDelay + 1f;
				}
				int num = Mathf.Min(this.m_nBonusToAdd, (int)(this.m_fScoreMenuStateTimer * this.m_fScoreMenuStateTimer * 100f));
				this.m_nScore = this.m_nCountUpScore + num;
				this.m_nBonus = this.m_nBonusToAdd - num;
				if (num > 0)
				{
					this.m_fScoreCountTimer += fDeltaTime;
				}
				if (this.config.ingameScoreScreenUI.scoreCountMinSoundDelay > 0f && num > 0 && this.m_nScore != this.m_nLastScoreCountSoundNumber && this.m_fTimeSinceLastScoreSound > this.config.ingameScoreScreenUI.scoreCountMinSoundDelay)
				{
					this.m_nLastScoreCountSoundNumber = this.m_nScore;
					this.m_fTimeSinceLastScoreSound = 0f;
					this.PlayAudioPreset(this.config.ingameScoreScreenUI.scoreCount, false);
				}
				if (this.m_nBonus == 0)
				{
					flag = true;
					this.PlayAudioPreset(this.config.ingameScoreScreenUI.scoreCountEnd, false);
				}
			}
		}
		else if (this.m_fScoreMenuStateTimer > this.config.ingameScoreScreenUI.delayInitial)
		{
			flag = true;
		}
		if (this.m_nScoreMenuState > MiniGameMaze.ScoreMenuState.Initial && this.m_nScoreMenuState < MiniGameMaze.ScoreMenuState.AddBonus)
		{
			this.m_nVisualAdditionalBonus = 0;
			int scoreFromScoreMenuState = this.GetScoreFromScoreMenuState(this.m_nScoreMenuState);
			int countedScore = this.GetCountedScore(this.m_nScoreMenuState);
			if (this.m_bIsInCountUp && scoreFromScoreMenuState > 0)
			{
				if (this.m_bInitScoreCountSoundNumber)
				{
					this.m_bInitScoreCountSoundNumber = false;
					this.m_nLastScoreCountSoundNumber = countedScore;
					this.m_fTimeSinceLastScoreSound = this.config.ingameScoreScreenUI.scoreCountMinSoundDelay + 1f;
				}
				if (this.config.ingameScoreScreenUI.scoreCountMinSoundDelay > 0f)
				{
					this.m_fScoreCountTimer += fDeltaTime;
					if (this.m_nLastScoreCountSoundNumber != countedScore && this.m_fTimeSinceLastScoreSound > this.config.ingameScoreScreenUI.scoreCountMinSoundDelay)
					{
						this.m_nLastScoreCountSoundNumber = countedScore;
						this.m_fTimeSinceLastScoreSound = 0f;
						this.PlayAudioPreset(this.config.ingameScoreScreenUI.scoreCount, false);
					}
				}
			}
			if (scoreFromScoreMenuState == countedScore)
			{
				if (this.m_bIsInCountUp)
				{
					int nBonus = this.m_nBonus;
					switch (this.m_nScoreMenuState)
					{
					case MiniGameMaze.ScoreMenuState.Dollar:
						if (this.config.dollarForBonus > 0)
						{
							this.m_nBonus += this.m_sessionState.m_nNumScoreDollars / this.config.dollarForBonus * this.config.dollarPointPerBonus;
						}
						if (this.m_sessionState.m_nNumScoreDollars == this.config.dollarCount)
						{
							this.m_nBonus += this.config.dollatPointsPickupAll;
						}
						break;
					case MiniGameMaze.ScoreMenuState.Roses:
						if (this.config.rosesPickForBonus > 0)
						{
							this.m_nBonus += this.m_sessionState.m_nNumScoreRoses / this.config.rosesPickForBonus * this.config.rosesPointPerBonus;
						}
						break;
					case MiniGameMaze.ScoreMenuState.Glasses:
						if (this.config.glassesPickForBonus > 0)
						{
							this.m_nBonus += this.m_sessionState.m_nNumScoreGlasses / this.config.glassesPickForBonus * this.config.glassesPointPerBonus;
						}
						break;
					case MiniGameMaze.ScoreMenuState.Keys:
						if (this.config.keysForBonus > 0)
						{
							this.m_nBonus += this.m_sessionState.m_nNumScoreKeys / this.config.keysForBonus * this.config.keysPointPerBonus;
						}
						if (this.m_sessionState.m_nNumScoreKeys == this.config.doors.Length)
						{
							this.m_nBonus += this.config.keyPointsPickupAll;
						}
						break;
					case MiniGameMaze.ScoreMenuState.Rudi:
						if (this.config.rudiKillForBonus > 0)
						{
							this.m_nBonus += scoreFromScoreMenuState / this.config.rudiKillForBonus * this.config.rudiPointPerBonus;
						}
						break;
					case MiniGameMaze.ScoreMenuState.Renzo:
						if (this.config.renzoKillForBonus > 0)
						{
							this.m_nBonus += scoreFromScoreMenuState / this.config.renzoKillForBonus * this.config.renzoPointPerBonus;
						}
						break;
					case MiniGameMaze.ScoreMenuState.Lorenzo:
						if (this.config.lorenzoKillForBonus > 0)
						{
							this.m_nBonus += scoreFromScoreMenuState / this.config.lorenzoKillForBonus * this.config.lorenzoPointPerBonus;
						}
						break;
					case MiniGameMaze.ScoreMenuState.Ghost:
						if (this.config.ghostKillForBonus > 0)
						{
							this.m_nBonus += scoreFromScoreMenuState / this.config.ghostKillForBonus * this.config.ghostPointPerBonus;
						}
						break;
					}
					if (nBonus != this.m_nBonus)
					{
						this.PlayAudioPreset(this.config.ingameScoreScreenUI.scoreCountEndBonus, false);
					}
					else
					{
						this.PlayAudioPreset(this.config.ingameScoreScreenUI.scoreCountEnd, false);
					}
					this.m_nBonusToAdd = this.m_nBonus;
					this.m_bIsInCountUp = false;
					this.m_fTimeSinceCountUpComplete = 0f;
				}
			}
			else if (this.config.showBonusCount)
			{
				switch (this.m_nScoreMenuState)
				{
				case MiniGameMaze.ScoreMenuState.Dollar:
					if (this.config.dollarForBonus > 0)
					{
						this.m_nVisualAdditionalBonus += countedScore / this.config.dollarForBonus * this.config.dollarPointPerBonus;
					}
					break;
				case MiniGameMaze.ScoreMenuState.Roses:
					if (this.config.rosesPickForBonus > 0)
					{
						this.m_nVisualAdditionalBonus += countedScore / this.config.rosesPickForBonus * this.config.rosesPointPerBonus;
					}
					break;
				case MiniGameMaze.ScoreMenuState.Glasses:
					if (this.config.glassesPickForBonus > 0)
					{
						this.m_nVisualAdditionalBonus += countedScore / this.config.glassesPickForBonus * this.config.glassesPointPerBonus;
					}
					break;
				case MiniGameMaze.ScoreMenuState.Keys:
					if (this.config.keysForBonus > 0)
					{
						this.m_nVisualAdditionalBonus += countedScore / this.config.keysForBonus * this.config.keysPointPerBonus;
					}
					break;
				case MiniGameMaze.ScoreMenuState.Rudi:
					if (this.config.rudiKillForBonus > 0)
					{
						this.m_nVisualAdditionalBonus += countedScore / this.config.rudiKillForBonus * this.config.rudiPointPerBonus;
					}
					break;
				case MiniGameMaze.ScoreMenuState.Renzo:
					if (this.config.renzoKillForBonus > 0)
					{
						this.m_nVisualAdditionalBonus += countedScore / this.config.renzoKillForBonus * this.config.renzoPointPerBonus;
					}
					break;
				case MiniGameMaze.ScoreMenuState.Lorenzo:
					if (this.config.lorenzoKillForBonus > 0)
					{
						this.m_nVisualAdditionalBonus += countedScore / this.config.lorenzoKillForBonus * this.config.lorenzoPointPerBonus;
					}
					break;
				case MiniGameMaze.ScoreMenuState.Ghost:
					if (this.config.ghostKillForBonus > 0)
					{
						this.m_nVisualAdditionalBonus += countedScore / this.config.ghostKillForBonus * this.config.ghostPointPerBonus;
					}
					break;
				}
			}
			if (!this.m_bIsInCountUp)
			{
				if (this.m_fTimeSinceCountUpComplete > this.config.ingameScoreScreenUI.delayPostScoreCountUp)
				{
					flag = true;
				}
				this.m_fTimeSinceCountUpComplete += fDeltaTime;
			}
		}
		this.m_fScoreMenuStateTimer += fDeltaTime;
		if (flag)
		{
			this.GotoScoreMenuState(this.m_nScoreMenuState + 1);
		}
	}

	// Token: 0x0600167D RID: 5757 RVA: 0x000CA4F4 File Offset: 0x000C86F4
	private int GetCountedScore(MiniGameMaze.ScoreMenuState nScoreType)
	{
		int scoreFromScoreMenuState = this.GetScoreFromScoreMenuState(nScoreType);
		if (nScoreType == this.m_nScoreMenuState)
		{
			float num = Mathf.Max(this.m_fScoreMenuStateTimer - this.config.ingameScoreScreenUI.delayCountUp, 0f);
			return Mathf.Min(scoreFromScoreMenuState, (int)(num * num * 10f));
		}
		return scoreFromScoreMenuState;
	}

	// Token: 0x0600167E RID: 5758 RVA: 0x000CA548 File Offset: 0x000C8748
	private void Draw_IngameScoreScreen(MaterialPropertyBlock hSharedBlock)
	{
		Mesh imageMesh = SGHelpers.Rendering.Meshes.GetImageMesh();
		Mesh imageMeshTopLeft = SGHelpers.Rendering.Meshes.GetImageMeshTopLeft();
		hSharedBlock.Clear();
		Vector3 vector = MiniGameMaze.GameplayCoordToRenderCoord(new Vector2((float)(this.config.maze.width / 2 + this.config.playingFieldPosition.x - 2), (float)(this.config.maze.height / 2 + this.config.playingFieldPosition.y - 2 + this.config.ingameScoreScreenUI.centerOffsetY)));
		Vector3 vector2 = new Vector3((float)this.config.ingameScoreScreenUI.width, (float)this.config.ingameScoreScreenUI.height, 1f);
		vector.x = Mathf.Floor(vector.x);
		vector.y = Mathf.Floor(vector.y);
		Vector3 vector3 = vector;
		if (this.config.ingameScoreScreenUI.width % 2 == 1)
		{
			vector.x += 0.5f;
		}
		if (this.config.ingameScoreScreenUI.height % 2 == 1)
		{
			vector.y -= 0.5f;
		}
		hSharedBlock.SetTexture(SGShaderParam.MainTex, SGHelpers.Rendering.Textures.GetWhiteTextureFullAlpha());
		this.m_hCommandBuffer.DrawMesh(imageMesh, this.m_mParentTransform * Matrix4x4.TRS(vector, Quaternion.identity, vector2 + new Vector3(2f, 2f, 0f)), this.config.material, 0, 0, hSharedBlock);
		hSharedBlock.SetTexture(SGShaderParam.MainTex, SGHelpers.Rendering.Textures.GetBlackTextureFullAlpha());
		this.m_hCommandBuffer.DrawMesh(imageMesh, this.m_mParentTransform * Matrix4x4.TRS(vector, Quaternion.identity, vector2), this.config.material, 0, 0, hSharedBlock);
		SGSprite sgsprite = (this.IsGameCompleted() ? this.config.ingameUI.gameComplete : this.config.ingameUI.levelComplete);
		sgsprite.ApplyToBlock(hSharedBlock);
		float num;
		float num2;
		sgsprite.GetSize(out num, out num2);
		vector3.y = Mathf.Floor(vector3.y + (float)this.config.ingameScoreScreenUI.height * 0.5f - (float)this.config.ingameScoreScreenUI.paddingTop);
		vector3.y += 2f;
		vector = vector3;
		vector.x = Mathf.Floor(vector.x - num * 0.5f);
		vector2.x = num;
		vector2.y = num2;
		this.m_hCommandBuffer.DrawMesh(imageMeshTopLeft, this.m_mParentTransform * Matrix4x4.TRS(vector, Quaternion.identity, vector2), this.config.material, 0, 0, hSharedBlock);
		vector3.y = Mathf.Floor(vector3.y - num2);
		float num3;
		float num4;
		this.config.menu.scoreX.GetSize(out num3, out num4);
		if (this.m_nScoreMenuState >= MiniGameMaze.ScoreMenuState.Dollar)
		{
			this.ScoreLineUI(this.config.sprites.dollarSprite, this.config.ingameScoreScreenUI.dollarOffset, hSharedBlock, this.GetCountedScore(MiniGameMaze.ScoreMenuState.Dollar), ref vector3, num3, num4);
		}
		vector3.y -= num4 + (float)this.config.ingameScoreScreenUI.spacing;
		if (this.m_nScoreMenuState >= MiniGameMaze.ScoreMenuState.Roses)
		{
			this.ScoreLineUI(this.config.sprites.roseSprite, this.config.ingameScoreScreenUI.roseOffset, hSharedBlock, this.GetCountedScore(MiniGameMaze.ScoreMenuState.Roses), ref vector3, num3, num4);
		}
		vector3.y -= num4 + (float)this.config.ingameScoreScreenUI.spacing;
		if (this.m_nScoreMenuState >= MiniGameMaze.ScoreMenuState.Glasses)
		{
			this.ScoreLineUI(this.config.sprites.glassesSprite, this.config.ingameScoreScreenUI.glassesOffset, hSharedBlock, this.GetCountedScore(MiniGameMaze.ScoreMenuState.Glasses), ref vector3, num3, num4);
		}
		vector3.y -= num4 + (float)this.config.ingameScoreScreenUI.spacing;
		if (this.m_nScoreMenuState >= MiniGameMaze.ScoreMenuState.Keys)
		{
			this.ScoreLineUI(this.config.sprites.keySprite, this.config.ingameScoreScreenUI.keyOffset, hSharedBlock, this.GetCountedScore(MiniGameMaze.ScoreMenuState.Keys), ref vector3, num3, num4);
		}
		vector3.y -= num4 + (float)this.config.ingameScoreScreenUI.spacing;
		if (this.m_nScoreMenuState >= MiniGameMaze.ScoreMenuState.Rudi)
		{
			this.ScoreLineUI(this.config.sprites.rudiScoreSprite, this.config.ingameScoreScreenUI.rudiOffset, hSharedBlock, this.GetCountedScore(MiniGameMaze.ScoreMenuState.Rudi), ref vector3, num3, num4);
		}
		vector3.y -= num4 + (float)this.config.ingameScoreScreenUI.spacing;
		if (this.m_nScoreMenuState >= MiniGameMaze.ScoreMenuState.Renzo)
		{
			this.ScoreLineUI(this.config.sprites.renzoScoreSprite, this.config.ingameScoreScreenUI.renzoOffset, hSharedBlock, this.GetCountedScore(MiniGameMaze.ScoreMenuState.Renzo), ref vector3, num3, num4);
		}
		vector3.y -= num4 + (float)this.config.ingameScoreScreenUI.spacing;
		if (this.m_nScoreMenuState >= MiniGameMaze.ScoreMenuState.Lorenzo)
		{
			this.ScoreLineUI(this.config.sprites.lorenzoScoreSprite, this.config.ingameScoreScreenUI.lorenzoOffset, hSharedBlock, this.GetCountedScore(MiniGameMaze.ScoreMenuState.Lorenzo), ref vector3, num3, num4);
		}
		vector3.y -= num4 + (float)this.config.ingameScoreScreenUI.spacing;
		if (this.m_nScoreMenuState >= MiniGameMaze.ScoreMenuState.Ghost)
		{
			this.ScoreLineUI(this.config.sprites.ghostScoreSprite, this.config.ingameScoreScreenUI.ghostOffset, hSharedBlock, this.GetCountedScore(MiniGameMaze.ScoreMenuState.Ghost), ref vector3, num3, num4);
		}
		vector3.y -= num4 + (float)this.config.ingameScoreScreenUI.spacing;
		float num5;
		float num6;
		this.config.menu.scoreFirstNumber.GetSize(out num5, out num6);
		float num7;
		float num8;
		this.config.menu.bonusText.GetSize(out num7, out num8);
		vector3.y -= (float)this.config.ingameScoreScreenUI.preTotalScoreSpacing;
		int num9 = SGFW.GameUtils.ExtractDigits(this.m_nBonus + this.m_nVisualAdditionalBonus, MiniGameMaze.l_hNumCache);
		int num10 = (int)num7 + (int)num5 * (num9 + 1);
		vector = vector3;
		vector.x = Mathf.Floor(vector.x - (float)num10 * 0.5f);
		vector2.x = num7;
		vector2.y = num8;
		this.config.menu.bonusText.ApplyToBlock(hSharedBlock);
		this.m_hCommandBuffer.DrawMesh(imageMeshTopLeft, this.m_mParentTransform * Matrix4x4.TRS(vector, Quaternion.identity, vector2), this.config.material, 0, 0, hSharedBlock);
		vector3.y -= num8 + (float)this.config.ingameScoreScreenUI.bonusTextSpacing;
		float num11;
		float num12;
		this.config.menu.scoreText.GetSize(out num11, out num12);
		vector.x += num11 + num5;
		this.m_hTempSprite.spriteSheet = this.config.menu.scoreFirstNumber.spriteSheet;
		vector2.x = num5;
		vector2.y = num6;
		for (int i = 0; i < num9; i++)
		{
			this.m_hTempSprite.spriteIndex = this.config.menu.scoreFirstNumber.spriteIndex + MiniGameMaze.l_hNumCache[i];
			this.m_hTempSprite.ApplyToBlock(hSharedBlock);
			this.m_hCommandBuffer.DrawMesh(imageMeshTopLeft, this.m_mParentTransform * Matrix4x4.TRS(vector, Quaternion.identity, vector2), this.config.material, 0, 0, hSharedBlock);
			vector.x += num5;
		}
		num9 = SGFW.GameUtils.ExtractDigits(this.m_nScore, MiniGameMaze.l_hNumCache);
		num10 = (int)num11 + (int)num5 * (num9 + 1);
		vector = vector3;
		vector.x = Mathf.Floor(vector.x - (float)num10 * 0.5f);
		vector2.x = num11;
		vector2.y = num12;
		this.config.menu.scoreText.ApplyToBlock(hSharedBlock);
		this.m_hCommandBuffer.DrawMesh(imageMeshTopLeft, this.m_mParentTransform * Matrix4x4.TRS(vector, Quaternion.identity, vector2), this.config.material, 0, 0, hSharedBlock);
		vector.x += num11 + num5;
		this.m_hTempSprite.spriteSheet = this.config.menu.scoreFirstNumber.spriteSheet;
		vector2.x = num5;
		vector2.y = num6;
		for (int j = 0; j < num9; j++)
		{
			this.m_hTempSprite.spriteIndex = this.config.menu.scoreFirstNumber.spriteIndex + MiniGameMaze.l_hNumCache[j];
			this.m_hTempSprite.ApplyToBlock(hSharedBlock);
			this.m_hCommandBuffer.DrawMesh(imageMeshTopLeft, this.m_mParentTransform * Matrix4x4.TRS(vector, Quaternion.identity, vector2), this.config.material, 0, 0, hSharedBlock);
			vector.x += num5;
		}
	}

	// Token: 0x0600167F RID: 5759 RVA: 0x000CAE50 File Offset: 0x000C9050
	private void ScoreLineUI(SGSprite hIcon, Vector2Int vIconOffset, MaterialPropertyBlock hSharedBlock, int nScore, ref Vector3 vUIBasePositionTopCenter, float fScoreXWidth, float fScoreXHeight)
	{
		Mesh imageMeshTopLeft = SGHelpers.Rendering.Meshes.GetImageMeshTopLeft();
		float num;
		float num2;
		hIcon.GetSize(out num, out num2);
		hIcon.ApplyToBlock(hSharedBlock);
		float num3 = vUIBasePositionTopCenter.x - (float)this.config.ingameScoreScreenUI.scoreItemsCenterSpacing;
		float num4 = vUIBasePositionTopCenter.x + (float)this.config.ingameScoreScreenUI.scoreItemsCenterSpacing;
		Vector3 vector = new Vector3(num3 - num, vUIBasePositionTopCenter.y, 0f);
		Vector3 vector2 = new Vector3(num, num2, 1f);
		Vector3 vector3 = vector;
		vector3.x += (float)vIconOffset.x;
		vector3.y -= (float)vIconOffset.y;
		this.m_hCommandBuffer.DrawMesh(imageMeshTopLeft, this.m_mParentTransform * Matrix4x4.TRS(vector3, Quaternion.identity, vector2), this.config.material, 0, 0, hSharedBlock);
		this.config.menu.scoreX.ApplyToBlock(hSharedBlock);
		vector.x = Mathf.Floor(vUIBasePositionTopCenter.x - fScoreXWidth * 0.5f);
		vector2 = new Vector3(fScoreXWidth, fScoreXHeight, 1f);
		this.m_hCommandBuffer.DrawMesh(imageMeshTopLeft, this.m_mParentTransform * Matrix4x4.TRS(vector, Quaternion.identity, vector2), this.config.material, 0, 0, hSharedBlock);
		this.m_hTempSprite.spriteSheet = this.config.menu.scoreFirstNumber.spriteSheet;
		float num5;
		float num6;
		this.m_hTempSprite.GetSize(out num5, out num6);
		int num7 = SGFW.GameUtils.ExtractDigits(nScore, MiniGameMaze.l_hNumCache);
		vector.x = num4;
		vector2 = new Vector3(num5, num6, 1f);
		for (int i = 0; i < num7; i++)
		{
			this.m_hTempSprite.spriteIndex = this.config.menu.scoreFirstNumber.spriteIndex + MiniGameMaze.l_hNumCache[i];
			this.m_hTempSprite.ApplyToBlock(hSharedBlock);
			this.m_hCommandBuffer.DrawMesh(imageMeshTopLeft, this.m_mParentTransform * Matrix4x4.TRS(vector, Quaternion.identity, vector2), this.config.material, 0, 0, hSharedBlock);
			vector.x += num5;
		}
	}

	// Token: 0x06001680 RID: 5760 RVA: 0x000CB080 File Offset: 0x000C9280
	private bool HasUnlockableDoor(MiniGameMaze.Direction nDirection, int nTileX, int nTileY)
	{
		if (this.m_sessionState.m_nNumGameplayKeys == 0 || nDirection == MiniGameMaze.Direction.None)
		{
			return false;
		}
		MiniGameMazeMap.CorrectForPathModifier(ref nDirection, ref nTileX, ref nTileY);
		int i = 0;
		int num = this.config.doors.Length;
		while (i < num)
		{
			MiniGameMazeConfig.Door door = this.config.doors[i];
			if (door.tileX == nTileX && door.tileY == nTileY && door.direction == nDirection)
			{
				return !this.m_map.HasOpenDoorAt(nDirection, nTileX, nTileY);
			}
			i++;
		}
		return false;
	}

	// Token: 0x06001681 RID: 5761 RVA: 0x000CB104 File Offset: 0x000C9304
	private void Game_DrawScorePanel(MaterialPropertyBlock hSharedBlock)
	{
		int num = this.config.scoreUIPosition.x;
		int num2 = this.config.scoreUIPosition.y;
		this.DrawMenuSpriteTopLeftAlignedAt(this.config.menu.scoreText, num, num2, hSharedBlock);
		float num3;
		float num4;
		this.config.menu.scoreText.GetSize(out num3, out num4);
		num2 += (int)(num4 - 1f);
		this.m_hTempSprite.spriteSheet = this.config.menu.scoreFirstNumber.spriteSheet;
		this.m_hTempSprite.spriteIndex = this.config.menu.scoreFirstNumber.spriteIndex;
		float num5;
		this.config.menu.scoreFirstNumber.GetSize(out num5, out num3);
		int num6 = Mathf.Min(this.m_nScore, 99999);
		this.DrawNumbers(this.config.menu.scoreFirstNumber, num, num2, num6, 5, hSharedBlock, SGAlignmentHorizontal.Left);
		num2 += (int)num4 + this.config.scoreUIFirstScorePadding;
		num++;
		this.DrawMenuSpriteTopLeftAlignedAt(this.config.sprites.discSprite, num + this.config.scoreUIDiscOffset.x, num2 + this.config.scoreUIDiscOffset.y, hSharedBlock);
		float num7;
		this.config.sprites.discSprite.GetSize(out num7, out num4);
		int num8 = this.m_nLives;
		if (this.m_nGameplayState == MiniGameMaze.GameplayState.LifeLost)
		{
			num8++;
		}
		this.DrawNumbers(this.config.menu.scoreFirstNumber, num + (int)num7 + 1, num2, num8, 0, hSharedBlock, SGAlignmentHorizontal.Left);
		num2 += this.config.scoreUILineOffset;
		this.DrawMenuSpriteTopLeftAlignedAt(this.config.sprites.eyeSprite, num + this.config.scoreUIEyeOffset.x, num2 + this.config.scoreUIEyeOffset.y, hSharedBlock);
		this.config.sprites.eyeSprite.GetSize(out num7, out num4);
		this.DrawNumbers(this.config.menu.scoreFirstNumber, num + (int)num7 + 1, num2, this.m_sessionState.m_nNumScoreEyes, 0, hSharedBlock, SGAlignmentHorizontal.Left);
		num2 += this.config.scoreUILineOffset;
		this.DrawMenuSpriteTopLeftAlignedAt(this.config.sprites.keySprite, num + this.config.scoreUIKeyOffset.x, num2 + this.config.scoreUIKeyOffset.y, hSharedBlock);
		this.config.sprites.keySprite.GetSize(out num7, out num4);
		this.DrawNumbers(this.config.menu.scoreFirstNumber, num + (int)num7 + 1, num2, this.m_sessionState.m_nNumGameplayKeys, 0, hSharedBlock, SGAlignmentHorizontal.Left);
		num2 += this.config.scoreUILineOffset;
		this.DrawMenuSpriteTopLeftAlignedAt(this.config.sprites.coffeeSprite, num + this.config.scoreUICoffeeOffset.x, num2 + this.config.scoreUICoffeeOffset.y, hSharedBlock);
		this.config.sprites.coffeeSprite.GetSize(out num7, out num4);
		this.DrawNumbers(this.config.menu.scoreFirstNumber, num + (int)num7 + 1, num2, Mathf.Max(0, Mathf.CeilToInt(this.m_fCoffeeTimer)), 0, hSharedBlock, SGAlignmentHorizontal.Left);
		int num9;
		int num10;
		this.config.menu.levelText.GetSize(out num9, out num10);
		num = this.config.scoreUIPosition.x;
		num2 = this.config.playingFieldPosition.y + this.config.maze.height;
		num2 -= (int)this.config.menu.scoreFirstNumber.GetHeight();
		num2 -= num10;
		this.DrawMenuSpriteTopLeftAlignedAt(this.config.menu.levelText, num, num2, hSharedBlock);
		num2 += num10 - 1;
		int num11 = this.m_nLevel + 1;
		if (this.m_nGameplayState == MiniGameMaze.GameplayState.LevelComplete)
		{
			num11--;
		}
		this.DrawNumbers(this.config.menu.scoreFirstNumber, num + num9 - 1, num2, num11, 2, hSharedBlock, SGAlignmentHorizontal.Right);
	}

	// Token: 0x06001682 RID: 5762 RVA: 0x000CB50C File Offset: 0x000C970C
	private void DrawNumbers(SGSprite hFirstNumberSprite, int nPositionX, int nPositionY, int nNumbers, int nForcedDigitCount, MaterialPropertyBlock hSharedBlock, SGAlignmentHorizontal nAlign = SGAlignmentHorizontal.Left)
	{
		this.m_hTempSprite.spriteSheet = hFirstNumberSprite.spriteSheet;
		this.m_hTempSprite.spriteIndex = hFirstNumberSprite.spriteIndex;
		float num;
		float num2;
		hFirstNumberSprite.GetSize(out num, out num2);
		int num3 = SGFW.GameUtils.ExtractDigits(nNumbers, MiniGameMaze.l_hNumCache);
		if (nAlign != SGAlignmentHorizontal.Left)
		{
			float num4 = 0.5f;
			if (nAlign == SGAlignmentHorizontal.Right)
			{
				num4 = 1f;
			}
			if (num3 < nForcedDigitCount)
			{
				nPositionX = Mathf.FloorToInt((float)(nPositionX - (int)(num * (float)nForcedDigitCount * num4)));
			}
			else
			{
				nPositionX = Mathf.FloorToInt((float)(nPositionX - (int)(num * (float)num3 * num4)));
			}
		}
		int i = 0;
		int num5 = nForcedDigitCount - num3;
		while (i < num5)
		{
			this.DrawMenuSpriteTopLeftAlignedAt(this.m_hTempSprite, nPositionX, nPositionY, hSharedBlock);
			nPositionX += (int)num;
			i++;
		}
		for (int j = 0; j < num3; j++)
		{
			this.m_hTempSprite.spriteIndex = hFirstNumberSprite.spriteIndex + MiniGameMaze.l_hNumCache[j];
			this.DrawMenuSpriteTopLeftAlignedAt(this.m_hTempSprite, nPositionX, nPositionY, hSharedBlock);
			nPositionX += (int)num;
		}
	}

	// Token: 0x06001683 RID: 5763 RVA: 0x000CB600 File Offset: 0x000C9800
	private void DrawSpriteFromAnimationAtlasAtTile(SGSprite hSprite, Texture2D hAnimationSpriteSheet, float fTime, int nFirstFramePause, int nTileX, int nTileY, MaterialPropertyBlock hSharedBlock)
	{
		if (hSprite == null)
		{
			return;
		}
		float num;
		float num2;
		hSprite.GetSize(out num, out num2);
		if (hAnimationSpriteSheet != null)
		{
			int num3 = hAnimationSpriteSheet.width / (int)num + nFirstFramePause;
			int num4 = Mathf.Max(0, Mathf.FloorToInt(fTime * (float)this.config.sprites.animationFrameRate) % num3 - nFirstFramePause);
			Vector4 uvtransformFromAutoSheet = SGSpriteSheet.GetUVTransformFromAutoSheet(hAnimationSpriteSheet, num4, (int)num, (int)num2);
			hSharedBlock.SetTexture(SGShaderParam.MainTex, hAnimationSpriteSheet);
			hSharedBlock.SetVector(SGShaderParam.MainTex_ST, uvtransformFromAutoSheet);
		}
		else
		{
			hSprite.ApplyToBlock(hSharedBlock);
		}
		Vector3 vector = new Vector3(num, num2, 1f);
		Vector2 vector2 = new Vector2((float)(nTileX * this.config.tileSize.x), (float)(nTileY * this.config.tileSize.y));
		this.m_hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMeshTopLeft(), this.m_mParentTransform * Matrix4x4.TRS(MiniGameMaze.GameplayCoordToRenderCoord(this.config.playingFieldPosition + vector2), Quaternion.identity, vector), this.config.material, 0, 0, hSharedBlock);
	}

	// Token: 0x06001684 RID: 5764 RVA: 0x000CB728 File Offset: 0x000C9928
	private void DrawPropertyBlockAtTile(int nTileX, int nTileY, Vector3 vScale, MaterialPropertyBlock hSharedBlock)
	{
		Vector3 vector;
		vector.x = (float)(nTileX * this.config.tileSize.x + this.config.playingFieldPosition.x - 90);
		vector.y = (float)(90 - (nTileY * this.config.tileSize.y + this.config.playingFieldPosition.y));
		vector.z = 0f;
		this.m_hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMeshTopLeft(), this.m_mParentTransform * Matrix4x4.TRS(vector, Quaternion.identity, vScale), this.config.material, 0, 0, hSharedBlock);
	}

	// Token: 0x06001685 RID: 5765 RVA: 0x000CB7DC File Offset: 0x000C99DC
	private void DrawSpriteAtTile(SGSprite hSprite, int nTileX, int nTileY, MaterialPropertyBlock hSharedBlock)
	{
		if (hSprite == null)
		{
			return;
		}
		float num;
		float num2;
		hSprite.GetSize(out num, out num2);
		hSprite.ApplyToBlock(hSharedBlock);
		Vector3 vector = new Vector3(num, num2, 1f);
		Vector2 vector2 = new Vector2((float)(nTileX * this.config.tileSize.x), (float)(nTileY * this.config.tileSize.y));
		this.m_hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMeshTopLeft(), this.m_mParentTransform * Matrix4x4.TRS(MiniGameMaze.GameplayCoordToRenderCoord(this.config.playingFieldPosition + vector2), Quaternion.identity, vector), this.config.material, 0, 0, hSharedBlock);
	}

	// Token: 0x06001686 RID: 5766 RVA: 0x000CB898 File Offset: 0x000C9A98
	private void DrawMenuSpriteTopLeftAlignedAt(SGSprite hSprite, int nOffsetX, int nOffsetY, MaterialPropertyBlock hSharedBlock)
	{
		if (hSprite == null)
		{
			return;
		}
		float num;
		float num2;
		hSprite.GetSize(out num, out num2);
		hSprite.ApplyToBlock(hSharedBlock);
		Vector3 vector = new Vector3(num, num2, 1f);
		Vector3 zero = Vector3.zero;
		zero.x = -90f + (float)nOffsetX;
		zero.y = 90f - (float)nOffsetY;
		this.m_hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMeshTopLeft(), this.m_mParentTransform * Matrix4x4.TRS(zero, Quaternion.identity, vector), this.config.material, 0, 0, hSharedBlock);
	}

	// Token: 0x06001687 RID: 5767 RVA: 0x000CB924 File Offset: 0x000C9B24
	private void DrawMenuSpriteAt(SGSprite hSprite, int nOffsetY, MaterialPropertyBlock hSharedBlock, bool bSelected, bool bBlackBackground = false, bool bAnchorToPlayfield = false)
	{
		if (hSprite == null)
		{
			return;
		}
		float num;
		float num2;
		hSprite.GetSize(out num, out num2);
		Vector3 vector = new Vector3(num, num2, 1f);
		Vector3 zero = Vector3.zero;
		zero.y = 90f + ((float)(-(float)nOffsetY) - vector.y * 0.5f);
		if (bAnchorToPlayfield)
		{
			zero.x = Mathf.Floor(-90f + (float)(this.config.playingFieldPosition.x - 2) + (float)(this.config.maze.width / 2));
		}
		if ((int)num % 2 == 1)
		{
			zero.x -= 0.5f;
		}
		if (bBlackBackground)
		{
			Vector2 vector2 = vector;
			vector2.x = 180f;
			hSharedBlock.SetTexture(SGShaderParam.MainTex, SGHelpers.Rendering.Textures.GetBlackTextureFullAlpha());
			this.m_hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMesh(), this.m_mParentTransform * Matrix4x4.TRS(zero, Quaternion.identity, vector2), this.config.material, 0, 0, hSharedBlock);
		}
		hSprite.ApplyToBlock(hSharedBlock);
		this.m_hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMesh(), this.m_mParentTransform * Matrix4x4.TRS(zero, Quaternion.identity, vector), this.config.material, 0, 0, hSharedBlock);
		if (bSelected && this.config.menu.selector != null)
		{
			hSharedBlock.Clear();
			hSharedBlock.SetTexture(SGShaderParam.MainTex, this.config.menu.selector);
			vector.x = (float)this.config.menu.selector.width;
			vector.y = (float)this.config.menu.selector.height;
			float num3 = zero.x - num * 0.5f;
			zero.y = 90f + ((float)(-(float)nOffsetY) - vector.y * 0.5f - (float)this.config.menu.selectorOffset.y);
			zero.x = num3 - (vector.x * 0.5f + (float)this.config.menu.selectorOffset.x);
			this.m_hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMesh(), this.m_mParentTransform * Matrix4x4.TRS(zero, Quaternion.identity, vector), this.config.material, 0, 0, hSharedBlock);
			zero.x = num3 + (num + vector.x * 0.5f + (float)this.config.menu.selectorOffset.x);
			this.m_hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMesh(), this.m_mParentTransform * Matrix4x4.TRS(zero, Quaternion.identity, vector), this.config.material, 0, 0, hSharedBlock);
		}
	}

	// Token: 0x06001688 RID: 5768 RVA: 0x000CBBEC File Offset: 0x000C9DEC
	private void DrawCharacter(MiniGameMaze.CharacterBase hCharacter, MaterialPropertyBlock hSharedBlock)
	{
		if (hCharacter.m_bDead)
		{
			return;
		}
		int num = -1;
		SGSpriteSheet.SpriteFlip spriteFlip = SGSpriteSheet.SpriteFlip.None;
		MiniGameMazeConfig.MazeCharacterInfo characterInfo = this.config.GetCharacterInfo(hCharacter.m_nCharacter);
		SGSpriteSheet sgspriteSheet = ((characterInfo != null) ? characterInfo.spriteSheet : null);
		if (sgspriteSheet != null)
		{
			int num2 = 0;
			float num3 = hCharacter.m_fMovementTime;
			if (hCharacter.m_nCharacter == MiniGameMaze.CharacterID.Lorenzo && ((MiniGameMaze.CharacterLorenzo)hCharacter).m_nState == MiniGameMaze.CharacterLorenzo.State.RemoveWall)
			{
				num2 = 3;
				num3 = hCharacter.m_fStateTime;
			}
			MiniGameMaze.Direction direction = hCharacter.m_nDirection;
			if (hCharacter.m_nCharacter == MiniGameMaze.CharacterID.Rudi)
			{
				if (this.m_hRudi.m_nState == MiniGameMaze.CharacterRudi.State.Search)
				{
					num2 = this.config.rudi.searchSpriteRowOffset;
				}
				else if (this.m_hRudi.m_nState == MiniGameMaze.CharacterRudi.State.Sniff || this.m_hRudi.m_nState == MiniGameMaze.CharacterRudi.State.LoreleiDetectSniff)
				{
					direction = hCharacter.m_nDirection & (MiniGameMaze.Direction)(-4);
					num2 = this.config.rudi.sniffSpriteRowOffset;
				}
				else if (this.m_hRudi.m_nState == MiniGameMaze.CharacterRudi.State.LoreleiDetect)
				{
					direction = hCharacter.m_nDirection & (MiniGameMaze.Direction)(-4);
					num2 = this.config.rudi.loreleiDetectSpriteRowOffset;
				}
			}
			if (hCharacter.m_nCharacter == MiniGameMaze.CharacterID.Lorelei && this.m_nGameplayState == MiniGameMaze.GameplayState.LifeLost && this.m_fGameplayStateTime > this.config.loreleiDeathAnimationPreFreezeTime)
			{
				direction = hCharacter.m_nDirection & (MiniGameMaze.Direction)(-4);
				num = characterInfo.GetSpriteStartFrame(direction, out spriteFlip, this.config.loreleiDeathAnimationOffset);
			}
			else
			{
				num = characterInfo.GetSpriteStartFrame(direction, out spriteFlip, num2);
			}
			int num4 = 0;
			if (characterInfo.numAimationFrames > 1 && this.config.spriteAnimFrameRate > 0)
			{
				if (hCharacter.m_nCharacter == MiniGameMaze.CharacterID.Lorelei && this.m_nGameplayState == MiniGameMaze.GameplayState.LifeLost)
				{
					float num5 = this.m_fGameplayStateTime - this.config.loreleiDeathAnimationPreFreezeTime;
					if (num5 > 0f)
					{
						num4 = Mathf.FloorToInt(Mathf.Min(num5 / this.config.loreleiDeathAnimationTime * (float)characterInfo.numAimationFrames, (float)(characterInfo.numAimationFrames - 1)));
					}
					else
					{
						num4 = hCharacter.m_nLastLocalFrame;
					}
				}
				else
				{
					num4 = Mathf.FloorToInt(num3 * (float)this.config.spriteAnimFrameRate) % characterInfo.numAimationFrames;
				}
			}
			if (this.m_nGameplayState != MiniGameMaze.GameplayState.LifeLost && hCharacter.m_nCharacter == MiniGameMaze.CharacterID.Lorelei && hCharacter.m_nLastLocalFrame != num4)
			{
				hCharacter.m_nLastLocalFrame = num4;
				this.PlayAudioPreset(this.config.loreleiStep, false);
			}
			num += num4;
		}
		float num6;
		if (hCharacter.m_nCharacter == MiniGameMaze.CharacterID.Lorelei && this.IsLoreleiInvincible() && SGHelpers.Jitter.GetCyclicDataFromFrequency(this.config.loreleiInvinsibleTime - this.m_fLoreleiInvincibleTimer, (float)this.config.loreleiInvinsibleBlinkFrequency, out num6) && (int)num6 % 2 == 1)
		{
			return;
		}
		if (sgspriteSheet == null || num < 0)
		{
			return;
		}
		Vector3 vector = new Vector3(0f, 0f, 1f);
		sgspriteSheet.ApplyToBlock(num, hSharedBlock, spriteFlip);
		sgspriteSheet.GetSpriteSize(num, out vector.x, out vector.y);
		Vector2 vector2 = hCharacter.m_vPosition + this.config.playingFieldPosition;
		vector2.x = Mathf.Floor(vector2.x);
		vector2.y = Mathf.Floor(vector2.y);
		vector2 = MiniGameMaze.GameplayCoordToRenderCoord(vector2);
		this.m_hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMeshTopLeft(), this.m_mParentTransform * Matrix4x4.TRS(vector2, Quaternion.identity, vector), this.config.material, 0, 0, hSharedBlock);
	}

	// Token: 0x06001689 RID: 5769 RVA: 0x000CBF34 File Offset: 0x000CA134
	private void HighScoreMenu_Loop(float fDeltaTime, bool bInteractButtonDown)
	{
		if (bInteractButtonDown)
		{
			this.PlayAudioPreset(this.config.menu.menuBack, false);
			this.GotoState(MiniGameMaze.MiniGameState.Menu);
		}
	}

	// Token: 0x0600168A RID: 5770 RVA: 0x000CBF58 File Offset: 0x000CA158
	private void HighScoreMenu_PrepareFrame(MaterialPropertyBlock hSharedBlock)
	{
		Vector3 vector = new Vector3(0f, (float)(90 - this.config.menu.highScoreMenuPosY), 0f);
		Vector3 vector2;
		vector2.z = 0f;
		this.config.menu.highscore.ApplyToBlock(hSharedBlock);
		this.config.menu.highscore.GetSize(out vector2.x, out vector2.y);
		Vector3 vector3 = vector;
		vector3.x = Mathf.Floor(vector3.x - vector2.x * 0.5f);
		Mesh imageMeshTopLeft = SGHelpers.Rendering.Meshes.GetImageMeshTopLeft();
		this.m_hCommandBuffer.DrawMesh(imageMeshTopLeft, this.m_mParentTransform * Matrix4x4.TRS(vector3, Quaternion.identity, vector2), this.config.material, 0, 0, hSharedBlock);
		vector.x = 90f;
		vector.y = vector2.y + (float)this.config.menu.highScoreMenuPosY + (float)this.config.menu.highScoreMenuHeaderOffset;
		int num = 90;
		int num2 = 180 - this.config.menu.highScoreMenuScoreStageOffsetX;
		int highScoreMenuScorePlaceOffsetX = this.config.menu.highScoreMenuScorePlaceOffsetX;
		float num3 = this.config.ingameUI.gameOverNumbersFirst.GetWidth() * 0.5f;
		this.DrawMenuSpriteTopLeftAlignedAt(this.config.menu.highScoreRank, Mathf.FloorToInt((float)highScoreMenuScorePlaceOffsetX - 0.5f * this.config.menu.highScoreRank.GetWidth() - num3), (int)vector.y, hSharedBlock);
		this.DrawMenuSpriteTopLeftAlignedAt(this.config.menu.highScoreScore, Mathf.FloorToInt((float)num - 0.5f * this.config.menu.highScoreScore.GetWidth()), (int)vector.y, hSharedBlock);
		this.DrawMenuSpriteTopLeftAlignedAt(this.config.menu.highScoreStage, Mathf.FloorToInt((float)num2 - 0.5f * this.config.menu.highScoreStage.GetWidth() - num3), (int)vector.y, hSharedBlock);
		vector.y = vector2.y + (float)this.config.menu.highScoreMenuFirstScoreOffset + (float)this.config.menu.highScoreMenuPosY + (float)this.config.menu.highScoreMenuHeaderOffset;
		int num4 = 1;
		int i = 0;
		int count = this.m_hHighScores.Count;
		while (i < count)
		{
			MiniGameMaze.HighScore highScore = this.m_hHighScores[i];
			this.DrawNumbers(this.config.ingameUI.gameOverNumbersFirst, highScoreMenuScorePlaceOffsetX, (int)vector.y, num4++, 0, hSharedBlock, SGAlignmentHorizontal.Right);
			this.DrawNumbers(this.config.ingameUI.gameOverNumbersFirst, num, (int)vector.y, highScore.m_nScore, 5, hSharedBlock, SGAlignmentHorizontal.Center);
			if (highScore.m_nLevel == 10)
			{
				this.DrawMenuSpriteTopLeftAlignedAt(this.config.menu.highScoreMaxLevel, Mathf.FloorToInt((float)num2 - 0.5f * this.config.menu.highScoreMaxLevel.GetWidth() - num3) + 1, (int)vector.y, hSharedBlock);
			}
			else
			{
				this.DrawNumbers(this.config.ingameUI.gameOverNumbersFirst, num2, (int)vector.y, highScore.m_nLevel, 0, hSharedBlock, SGAlignmentHorizontal.Right);
			}
			vector.y += vector2.y + (float)this.config.menu.highscoreMenuSpacing;
			i++;
		}
		for (int j = this.m_hHighScores.Count; j < 10; j++)
		{
			this.DrawNumbers(this.config.ingameUI.gameOverNumbersFirst, highScoreMenuScorePlaceOffsetX, (int)vector.y, num4++, 0, hSharedBlock, SGAlignmentHorizontal.Right);
			this.DrawNumbers(this.config.ingameUI.gameOverNumbersFirst, num, (int)vector.y, 0, 5, hSharedBlock, SGAlignmentHorizontal.Center);
			this.DrawNumbers(this.config.ingameUI.gameOverNumbersFirst, num2, (int)vector.y, 0, 0, hSharedBlock, SGAlignmentHorizontal.Right);
			vector.y += vector2.y + (float)this.config.menu.highscoreMenuSpacing;
		}
	}

	// Token: 0x0600168B RID: 5771 RVA: 0x000CC39C File Offset: 0x000CA59C
	public override void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		this.m_hHighScores.Clear();
		MiniGameMaze.ScoreData scoreData;
		if (hLoadData.TryGetObjectState<MiniGameMaze.ScoreData>(this, out scoreData))
		{
			this.m_hHighScores.AddRange(scoreData.m_hHighScores);
		}
		int num = 0;
		int i = 0;
		int count = this.m_hHighScores.Count;
		while (i < count)
		{
			num = Mathf.Max(this.m_hHighScores[i].m_nLevel, num);
			i++;
		}
		this.OnReset(true);
		FuzzyAchievementHandler.ReportMazeScore(num, false);
	}

	// Token: 0x0600168C RID: 5772 RVA: 0x000CC410 File Offset: 0x000CA610
	public override void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		MiniGameMaze.ScoreData scoreData = new MiniGameMaze.ScoreData();
		scoreData.m_hHighScores.AddRange(this.m_hHighScores);
		hSaveData.hObjectStates.Add(this, scoreData);
	}

	// Token: 0x04001AE9 RID: 6889
	private static List<MiniGameMaze.TileCoord> l_hSharedPathFindTileCoordList = new List<MiniGameMaze.TileCoord>(64);

	// Token: 0x04001AEA RID: 6890
	private static int[] l_hNumCache = new int[16];

	// Token: 0x04001AEB RID: 6891
	[NonSerialized]
	private int[] m_hNumPickupsOnField = new int[7];

	// Token: 0x04001AEC RID: 6892
	private MiniGameMazeMap m_map;

	// Token: 0x04001AED RID: 6893
	private List<MiniGameMaze.ScorePopUp> m_hScorePopups = new List<MiniGameMaze.ScorePopUp>(16);

	// Token: 0x04001AEE RID: 6894
	private List<MiniGameMaze.HighScore> m_hHighScores = new List<MiniGameMaze.HighScore>(10);

	// Token: 0x04001AEF RID: 6895
	private SGSprite m_hTempSprite = new SGSprite();

	// Token: 0x04001AF0 RID: 6896
	public MiniGameMazeConfig config;

	// Token: 0x04001AF1 RID: 6897
	public Camera gameCamera;

	// Token: 0x04001AF2 RID: 6898
	public InvertColorsPostEffect invertColorsPost;

	// Token: 0x04001AF3 RID: 6899
	private MiniGameMaze.MiniGameState m_nState;

	// Token: 0x04001AF4 RID: 6900
	private MiniGameMaze.GameplayState m_nGameplayState;

	// Token: 0x04001AF5 RID: 6901
	private float m_fStateTime;

	// Token: 0x04001AF6 RID: 6902
	private float m_fGameplayStateTime;

	// Token: 0x04001AF7 RID: 6903
	private int m_nScore;

	// Token: 0x04001AF8 RID: 6904
	private int m_nLastLifeScore;

	// Token: 0x04001AF9 RID: 6905
	private float m_fMovementSpeedModifier = 1f;

	// Token: 0x04001AFA RID: 6906
	private List<MiniGameMaze.Pickup> m_hPickups = new List<MiniGameMaze.Pickup>(64);

	// Token: 0x04001AFB RID: 6907
	private List<MiniGameMaze.Bullet> m_hBullets = new List<MiniGameMaze.Bullet>(16);

	// Token: 0x04001AFC RID: 6908
	private float m_fGlassesTimer = -1f;

	// Token: 0x04001AFD RID: 6909
	private int m_nPickedRosesSequence;

	// Token: 0x04001AFE RID: 6910
	private int m_nLevelSpawnedInitialRoses;

	// Token: 0x04001AFF RID: 6911
	private float m_fLoreleiInvincibleTimer = -1f;

	// Token: 0x04001B00 RID: 6912
	private float m_fRosesTimer = -1f;

	// Token: 0x04001B01 RID: 6913
	private float m_fCoffeeTimer = -1f;

	// Token: 0x04001B02 RID: 6914
	private float m_fNextRoseSpawnTime = -1f;

	// Token: 0x04001B03 RID: 6915
	private float m_fNextGlassesSpawnTime = -1f;

	// Token: 0x04001B04 RID: 6916
	private float m_fNextCoffeeSpawnTime = -1f;

	// Token: 0x04001B05 RID: 6917
	private float m_fGameplayPause = -1f;

	// Token: 0x04001B06 RID: 6918
	private float m_fLoreleiStuckTime;

	// Token: 0x04001B07 RID: 6919
	private float m_fNextCheckLoreleiStuckTime = -1f;

	// Token: 0x04001B08 RID: 6920
	private int m_nLives = 1;

	// Token: 0x04001B09 RID: 6921
	private int m_nNumPickedLastDollar;

	// Token: 0x04001B0A RID: 6922
	private int m_nLevel;

	// Token: 0x04001B0B RID: 6923
	private MiniGameMaze.GraveMissionState m_nGraveMissionState;

	// Token: 0x04001B0C RID: 6924
	private SGPooledList<MiniGameMaze.MazeAudio> m_hManagedIngameSFX = new SGPooledList<MiniGameMaze.MazeAudio>(MiniGameMaze.MazeAudio.l_hPool);

	// Token: 0x04001B0D RID: 6925
	private MiniGameMaze.MazeAudio m_hMenuMusic = new MiniGameMaze.MazeAudio();

	// Token: 0x04001B0E RID: 6926
	private MiniGameMaze.MazeAudio m_hIngameMusic = new MiniGameMaze.MazeAudio();

	// Token: 0x04001B0F RID: 6927
	private MiniGameMaze.MazeAudio m_hRoseMusic = new MiniGameMaze.MazeAudio();

	// Token: 0x04001B10 RID: 6928
	private MiniGameMaze.MazeAudio m_hGlassesMusic = new MiniGameMaze.MazeAudio();

	// Token: 0x04001B11 RID: 6929
	private MiniGameMaze.MazeAudio m_hGlassesMusicWarning = new MiniGameMaze.MazeAudio();

	// Token: 0x04001B12 RID: 6930
	private SGMenuNavigator m_hMenuNavigator = new SGMenuNavigator(SGMenuNavigator.SelectionWrapMode.Clamp);

	// Token: 0x04001B13 RID: 6931
	private Vector2[] m_vGraveAnimationPositions = new Vector2[9];

	// Token: 0x04001B14 RID: 6932
	private float m_fWindowsStateTime = -1f;

	// Token: 0x04001B15 RID: 6933
	private MiniGameMaze.WindowsState m_nWindowsState;

	// Token: 0x04001B16 RID: 6934
	private MiniGameMazeMap.WindowTiles m_nActiveWindowTiles = (MiniGameMazeMap.WindowTiles)(-1);

	// Token: 0x04001B17 RID: 6935
	private Matrix4x4 m_mParentTransform = Matrix4x4.identity;

	// Token: 0x04001B18 RID: 6936
	private MiniGameMaze.CharacterBase m_hLorelei = new MiniGameMaze.CharacterBase(MiniGameMaze.CharacterID.Lorelei);

	// Token: 0x04001B19 RID: 6937
	private MiniGameMaze.CharacterRenzo m_hRenzo = new MiniGameMaze.CharacterRenzo();

	// Token: 0x04001B1A RID: 6938
	private MiniGameMaze.CharacterGhost m_hGhost = new MiniGameMaze.CharacterGhost();

	// Token: 0x04001B1B RID: 6939
	private MiniGameMaze.CharacterRudi m_hRudi = new MiniGameMaze.CharacterRudi();

	// Token: 0x04001B1C RID: 6940
	private List<MiniGameMaze.CharacterLorenzo> m_hLorenzoPool = new List<MiniGameMaze.CharacterLorenzo>(SGHelpers.AllocateArrayWithInstances<MiniGameMaze.CharacterLorenzo>(10));

	// Token: 0x04001B1D RID: 6941
	private List<MiniGameMaze.CharacterLorenzo> m_hActiveLorenzos = new List<MiniGameMaze.CharacterLorenzo>(10);

	// Token: 0x04001B1E RID: 6942
	private MiniGameMaze.PlaySessionState m_sessionState;

	// Token: 0x04001B1F RID: 6943
	private MiniGameMaze.TileCoord[] m_hWindowTiles = new MiniGameMaze.TileCoord[4];

	// Token: 0x04001B20 RID: 6944
	private CommandBuffer m_hCommandBuffer;

	// Token: 0x04001B21 RID: 6945
	private float m_fLifeLostTransitionTriggerTime = -1f;

	// Token: 0x04001B22 RID: 6946
	private MiniGameMaze.Direction m_nLastDigitalInput;

	// Token: 0x04001B23 RID: 6947
	private static List<MiniGameMaze.TileCoord> l_hTempTileCoords = new List<MiniGameMaze.TileCoord>(25);

	// Token: 0x04001B24 RID: 6948
	private static List<MiniGameMaze.TileCoord> l_hTempTileCoords2 = new List<MiniGameMaze.TileCoord>(25);

	// Token: 0x04001B25 RID: 6949
	private static List<Vector2Int> l_hTempIndicesA = new List<Vector2Int>(25);

	// Token: 0x04001B26 RID: 6950
	private static List<Vector2Int> l_hTempIndicesB = new List<Vector2Int>(25);

	// Token: 0x04001B27 RID: 6951
	private static List<Vector2Int> l_hTempIndicesC = new List<Vector2Int>(25);

	// Token: 0x04001B28 RID: 6952
	private static List<int> l_hSectionIndices = new List<int>(new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8 });

	// Token: 0x04001B29 RID: 6953
	private static MiniGameMaze.TileCoord[] l_hActiveSearchTileStack = null;

	// Token: 0x04001B2A RID: 6954
	private static MiniGameMaze.TileCoord[] l_hRoseTileStack = new MiniGameMaze.TileCoord[10];

	// Token: 0x04001B2B RID: 6955
	private MiniGameMaze.ScoreMenuState m_nScoreMenuState;

	// Token: 0x04001B2C RID: 6956
	private float m_fScoreMenuStateTimer;

	// Token: 0x04001B2D RID: 6957
	private float m_fScoreCountTimer;

	// Token: 0x04001B2E RID: 6958
	private float m_fTimeSinceCountUpComplete;

	// Token: 0x04001B2F RID: 6959
	private bool m_bIsInCountUp;

	// Token: 0x04001B30 RID: 6960
	private int m_nBonus;

	// Token: 0x04001B31 RID: 6961
	private int m_nBonusToAdd;

	// Token: 0x04001B32 RID: 6962
	private int m_nVisualAdditionalBonus;

	// Token: 0x04001B33 RID: 6963
	private int m_nCountUpScore;

	// Token: 0x04001B34 RID: 6964
	private float m_fTimeSinceLastScoreSound;

	// Token: 0x04001B35 RID: 6965
	private int m_nLastScoreCountSoundNumber = -1;

	// Token: 0x04001B36 RID: 6966
	private bool m_bInitScoreCountSoundNumber = true;

	// Token: 0x0200047F RID: 1151
	private class MazeAudio
	{
		// Token: 0x06002059 RID: 8281 RVA: 0x000F8FD8 File Offset: 0x000F71D8
		public void PlayPreset(AudioPreset hPreset, bool bLoop, float fFadeIn = 0f)
		{
			if (!this.m_hScriptAudio.IsPlaying() || this.m_hPreset != hPreset || this.m_bLooped != bLoop)
			{
				this.m_hScriptAudio.Stop(true, 0f, false);
			}
			this.m_bLooped = bLoop;
			this.m_hPreset = hPreset;
			this.m_hScriptAudio.audioPreset = this.m_hPreset;
			this.m_hScriptAudio.PrepareDedicated(this.m_bLooped, SGGameAudio.CHANNEL.ID.Unaffected, false);
			this.m_hScriptAudio.PlayDedicated(fFadeIn, 0f);
			this.m_fPauseOffset = -1f;
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x000F906C File Offset: 0x000F726C
		public void Resume(float fFadeIn = 0f)
		{
			if (this.IsPaused())
			{
				this.m_hScriptAudio.audioPreset = this.m_hPreset;
				this.m_hScriptAudio.PrepareDedicated(this.m_bLooped, SGGameAudio.CHANNEL.ID.Unaffected, false);
				this.m_hScriptAudio.PlayDedicated(fFadeIn, this.m_fPauseOffset);
				this.m_fPauseOffset = -1f;
			}
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x000F90C2 File Offset: 0x000F72C2
		public void Pause(float fFadeOut = 0f)
		{
			if (this.m_hScriptAudio.IsPlaying())
			{
				this.m_fPauseOffset = this.m_hScriptAudio.GetCurrentTime();
				this.m_hScriptAudio.Stop(true, fFadeOut, false);
			}
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x000F90F0 File Offset: 0x000F72F0
		public void Stop(float fFadeOut = 0f)
		{
			this.m_hScriptAudio.Stop(true, fFadeOut, false);
			this.m_fPauseOffset = -1f;
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x000F910B File Offset: 0x000F730B
		public bool IsPaused()
		{
			return this.m_fPauseOffset >= 0f;
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x000F911D File Offset: 0x000F731D
		public bool IsPlaying()
		{
			return this.m_hScriptAudio.IsPlaying();
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x000F912A File Offset: 0x000F732A
		public void StopIfPlayComplete()
		{
			if (this.m_hScriptAudio.IsPlaying() && this.m_hScriptAudio.GetCurrentTime() > this.m_hScriptAudio.GetPlaybackLength())
			{
				this.m_hScriptAudio.Clear();
			}
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x000F915C File Offset: 0x000F735C
		public static void ResetFunc(MiniGameMaze.MazeAudio hInstance)
		{
			hInstance.m_hScriptAudio.Clear();
			hInstance.m_fPauseOffset = -1f;
		}

		// Token: 0x04002C74 RID: 11380
		private SGScriptAudio m_hScriptAudio = new SGScriptAudio();

		// Token: 0x04002C75 RID: 11381
		private AudioPreset m_hPreset;

		// Token: 0x04002C76 RID: 11382
		private float m_fPauseOffset = -1f;

		// Token: 0x04002C77 RID: 11383
		private bool m_bLooped;

		// Token: 0x04002C78 RID: 11384
		public static SGObjectPool<MiniGameMaze.MazeAudio> l_hPool = new SGObjectPool<MiniGameMaze.MazeAudio>(new SGObjectPool<MiniGameMaze.MazeAudio>.ResetFunction(MiniGameMaze.MazeAudio.ResetFunc));
	}

	// Token: 0x02000480 RID: 1152
	private enum WindowsState
	{
		// Token: 0x04002C7A RID: 11386
		Whole,
		// Token: 0x04002C7B RID: 11387
		Breaking,
		// Token: 0x04002C7C RID: 11388
		Broken,
		// Token: 0x04002C7D RID: 11389
		Reparing
	}

	// Token: 0x02000481 RID: 1153
	private enum MiniGameState
	{
		// Token: 0x04002C7F RID: 11391
		Off,
		// Token: 0x04002C80 RID: 11392
		Menu,
		// Token: 0x04002C81 RID: 11393
		PauseMenu,
		// Token: 0x04002C82 RID: 11394
		GameOver,
		// Token: 0x04002C83 RID: 11395
		Gameplay,
		// Token: 0x04002C84 RID: 11396
		HighScoreMenu,
		// Token: 0x04002C85 RID: 11397
		ShutOff
	}

	// Token: 0x02000482 RID: 1154
	private enum GameplayState
	{
		// Token: 0x04002C87 RID: 11399
		Intro,
		// Token: 0x04002C88 RID: 11400
		Normal,
		// Token: 0x04002C89 RID: 11401
		CompleteGraveMission,
		// Token: 0x04002C8A RID: 11402
		LevelComplete,
		// Token: 0x04002C8B RID: 11403
		LifeLost
	}

	// Token: 0x02000483 RID: 1155
	private enum GraveMissionState
	{
		// Token: 0x04002C8D RID: 11405
		NotActive,
		// Token: 0x04002C8E RID: 11406
		Active,
		// Token: 0x04002C8F RID: 11407
		Completed
	}

	// Token: 0x02000484 RID: 1156
	public enum Direction
	{
		// Token: 0x04002C91 RID: 11409
		None,
		// Token: 0x04002C92 RID: 11410
		Up,
		// Token: 0x04002C93 RID: 11411
		Down,
		// Token: 0x04002C94 RID: 11412
		Left = 4,
		// Token: 0x04002C95 RID: 11413
		Right = 8
	}

	// Token: 0x02000485 RID: 1157
	public enum TileInfo
	{
		// Token: 0x04002C97 RID: 11415
		None,
		// Token: 0x04002C98 RID: 11416
		Dir_Up,
		// Token: 0x04002C99 RID: 11417
		Dir_Down,
		// Token: 0x04002C9A RID: 11418
		Dir_Left = 4,
		// Token: 0x04002C9B RID: 11419
		Dir_Right = 8,
		// Token: 0x04002C9C RID: 11420
		Dir_All = 15,
		// Token: 0x04002C9D RID: 11421
		HasWindow,
		// Token: 0x04002C9E RID: 11422
		HasGraveStone = 32,
		// Token: 0x04002C9F RID: 11423
		Invalid = 64,
		// Token: 0x04002CA0 RID: 11424
		HasKey = 256,
		// Token: 0x04002CA1 RID: 11425
		HasDollar = 512,
		// Token: 0x04002CA2 RID: 11426
		HasEye = 1024,
		// Token: 0x04002CA3 RID: 11427
		HasCoffee = 2048,
		// Token: 0x04002CA4 RID: 11428
		HasDisc = 4096,
		// Token: 0x04002CA5 RID: 11429
		HasRose = 8192,
		// Token: 0x04002CA6 RID: 11430
		HasGlasses = 16384,
		// Token: 0x04002CA7 RID: 11431
		HasItemMask = 65280,
		// Token: 0x04002CA8 RID: 11432
		ItemBlockers = 65392
	}

	// Token: 0x02000486 RID: 1158
	public enum CharacterID
	{
		// Token: 0x04002CAA RID: 11434
		Invalid = -1,
		// Token: 0x04002CAB RID: 11435
		Lorelei,
		// Token: 0x04002CAC RID: 11436
		Renzo,
		// Token: 0x04002CAD RID: 11437
		Rudi,
		// Token: 0x04002CAE RID: 11438
		Ghost,
		// Token: 0x04002CAF RID: 11439
		Lorenzo
	}

	// Token: 0x02000487 RID: 1159
	public enum PickupType
	{
		// Token: 0x04002CB1 RID: 11441
		Key,
		// Token: 0x04002CB2 RID: 11442
		Dollar,
		// Token: 0x04002CB3 RID: 11443
		Coffee,
		// Token: 0x04002CB4 RID: 11444
		Disc,
		// Token: 0x04002CB5 RID: 11445
		Glasses,
		// Token: 0x04002CB6 RID: 11446
		Rose,
		// Token: 0x04002CB7 RID: 11447
		Eye
	}

	// Token: 0x02000488 RID: 1160
	private struct Bullet
	{
		// Token: 0x06002063 RID: 8291 RVA: 0x000F91AA File Offset: 0x000F73AA
		public Bullet(MiniGameMaze.Direction nDirection, Vector2 vPosition)
		{
			this.m_nDirection = nDirection;
			this.m_vPosition = vPosition;
		}

		// Token: 0x04002CB8 RID: 11448
		public MiniGameMaze.Direction m_nDirection;

		// Token: 0x04002CB9 RID: 11449
		public Vector2 m_vPosition;
	}

	// Token: 0x02000489 RID: 1161
	private struct ScorePopUp
	{
		// Token: 0x04002CBA RID: 11450
		public int m_nScore;

		// Token: 0x04002CBB RID: 11451
		public Vector2Int m_vPosition;

		// Token: 0x04002CBC RID: 11452
		public float m_fLifeTime;
	}

	// Token: 0x0200048A RID: 1162
	private struct PathFindingHelper
	{
		// Token: 0x06002064 RID: 8292 RVA: 0x000F91BA File Offset: 0x000F73BA
		public PathFindingHelper(int nCapacity)
		{
			this.m_hTileCoords = new List<MiniGameMaze.TileCoord>(nCapacity);
			this.m_nNextTileIndex = 0;
			this.m_vMoveStartTile = default(Vector2Int);
			this.m_vMoveTargetTile = default(Vector2Int);
		}

		// Token: 0x06002065 RID: 8293 RVA: 0x000F91E7 File Offset: 0x000F73E7
		public void Reset()
		{
			this.m_hTileCoords.Clear();
			this.m_nNextTileIndex = 0;
		}

		// Token: 0x06002066 RID: 8294 RVA: 0x000F91FC File Offset: 0x000F73FC
		public bool GetCurrentDirection(out MiniGameMaze.Direction nDirection)
		{
			nDirection = MiniGameMaze.Direction.None;
			if (this.m_vMoveTargetTile.x != this.m_vMoveStartTile.x)
			{
				nDirection = ((this.m_vMoveTargetTile.x < this.m_vMoveStartTile.x) ? MiniGameMaze.Direction.Left : MiniGameMaze.Direction.Right);
			}
			else if (this.m_vMoveTargetTile.y != this.m_vMoveStartTile.y)
			{
				nDirection = ((this.m_vMoveTargetTile.y < this.m_vMoveStartTile.y) ? MiniGameMaze.Direction.Up : MiniGameMaze.Direction.Down);
			}
			return nDirection > MiniGameMaze.Direction.None;
		}

		// Token: 0x04002CBD RID: 11453
		public List<MiniGameMaze.TileCoord> m_hTileCoords;

		// Token: 0x04002CBE RID: 11454
		public int m_nNextTileIndex;

		// Token: 0x04002CBF RID: 11455
		public Vector2Int m_vMoveStartTile;

		// Token: 0x04002CC0 RID: 11456
		public Vector2Int m_vMoveTargetTile;
	}

	// Token: 0x0200048B RID: 1163
	public class CharacterBase
	{
		// Token: 0x06002067 RID: 8295 RVA: 0x000F927F File Offset: 0x000F747F
		public void OnKill()
		{
			this.m_bDead = true;
			this.m_fDeathTime = 0f;
		}

		// Token: 0x06002068 RID: 8296 RVA: 0x000F9294 File Offset: 0x000F7494
		public bool TickDeath(float fDeltaTime, int nLevel, MiniGameMazeConfig hConfig)
		{
			this.m_fDeathTime += fDeltaTime;
			MiniGameMazeConfig.EnemyLevelSettingsCommon enemyLevelSettingsCommon;
			if (hConfig.GetCharacterSetting<MiniGameMazeConfig.EnemyLevelSettingsCommon>(this.m_nCharacter, nLevel, out enemyLevelSettingsCommon) && this.m_fDeathTime > enemyLevelSettingsCommon.respawnTime)
			{
				this.m_bDead = false;
			}
			return this.m_bDead;
		}

		// Token: 0x06002069 RID: 8297 RVA: 0x000F92DB File Offset: 0x000F74DB
		public CharacterBase(MiniGameMaze.CharacterID nCharacter)
		{
			this.m_nCharacter = nCharacter;
		}

		// Token: 0x0600206A RID: 8298 RVA: 0x000F92EC File Offset: 0x000F74EC
		public virtual void Reset()
		{
			this.m_nDirection = (this.m_nNextDirection = MiniGameMaze.Direction.None);
			this.m_vPosition = this.m_vInitialPos;
			this.m_fMovementTime = 0f;
			this.m_fStateTime = 0f;
			this.m_bDead = false;
		}

		// Token: 0x04002CC1 RID: 11457
		public MiniGameMaze.CharacterID m_nCharacter;

		// Token: 0x04002CC2 RID: 11458
		public Vector2 m_vPosition;

		// Token: 0x04002CC3 RID: 11459
		public Vector2 m_vInitialPos;

		// Token: 0x04002CC4 RID: 11460
		public MiniGameMaze.Direction m_nDirection;

		// Token: 0x04002CC5 RID: 11461
		public MiniGameMaze.Direction m_nNextDirection;

		// Token: 0x04002CC6 RID: 11462
		public float m_fBaseMovementSpeed;

		// Token: 0x04002CC7 RID: 11463
		public float m_fMovementTime;

		// Token: 0x04002CC8 RID: 11464
		public bool m_bDead;

		// Token: 0x04002CC9 RID: 11465
		public float m_fStateTime;

		// Token: 0x04002CCA RID: 11466
		public float m_fDeathTime;

		// Token: 0x04002CCB RID: 11467
		public int m_nLastLocalFrame;
	}

	// Token: 0x0200048C RID: 1164
	private class CharacterRenzo : MiniGameMaze.CharacterBase
	{
		// Token: 0x0600206B RID: 8299 RVA: 0x000F9334 File Offset: 0x000F7534
		public CharacterRenzo()
			: base(MiniGameMaze.CharacterID.Renzo)
		{
			this.m_fStateTime = 0f;
			this.m_nState = MiniGameMaze.CharacterRenzo.State.Spawn;
			this.m_fTimeSinceShot = 0f;
		}

		// Token: 0x0600206C RID: 8300 RVA: 0x000F9380 File Offset: 0x000F7580
		public override void Reset()
		{
			base.Reset();
			this.m_nState = MiniGameMaze.CharacterRenzo.State.Spawn;
			this.m_nWalkedTiles = 0;
			this.m_pathFind.Reset();
		}

		// Token: 0x0600206D RID: 8301 RVA: 0x000F93A1 File Offset: 0x000F75A1
		public void ResetPathFinding()
		{
			this.m_pathFind.Reset();
		}

		// Token: 0x0600206E RID: 8302 RVA: 0x000F93AE File Offset: 0x000F75AE
		public void SetState(MiniGameMaze.CharacterRenzo.State nState)
		{
			this.m_nState = nState;
			this.m_fStateTime = 0f;
		}

		// Token: 0x0600206F RID: 8303 RVA: 0x000F93C2 File Offset: 0x000F75C2
		public bool IsInSpecialState()
		{
			return this.m_nState == MiniGameMaze.CharacterRenzo.State.PreShoot || this.m_nState == MiniGameMaze.CharacterRenzo.State.Shoot || this.m_nState == MiniGameMaze.CharacterRenzo.State.RandomShoot || this.m_nState == MiniGameMaze.CharacterRenzo.State.RandomPreShoot;
		}

		// Token: 0x04002CCC RID: 11468
		public MiniGameMaze.CharacterRenzo.State m_nState;

		// Token: 0x04002CCD RID: 11469
		public float m_fTimeSinceShot;

		// Token: 0x04002CCE RID: 11470
		public int m_nWalkedTiles;

		// Token: 0x04002CCF RID: 11471
		public int m_nRandomShotsTaken;

		// Token: 0x04002CD0 RID: 11472
		public int m_nNextRandomShotTileCount = -1;

		// Token: 0x04002CD1 RID: 11473
		public int m_nNumRandomShots = -1;

		// Token: 0x04002CD2 RID: 11474
		public MiniGameMaze.PathFindingHelper m_pathFind = new MiniGameMaze.PathFindingHelper(64);

		// Token: 0x02000533 RID: 1331
		public enum State
		{
			// Token: 0x04002FFD RID: 12285
			Spawn,
			// Token: 0x04002FFE RID: 12286
			Idle,
			// Token: 0x04002FFF RID: 12287
			Move,
			// Token: 0x04003000 RID: 12288
			PreShoot,
			// Token: 0x04003001 RID: 12289
			Shoot,
			// Token: 0x04003002 RID: 12290
			RandomPreShoot,
			// Token: 0x04003003 RID: 12291
			RandomShoot
		}
	}

	// Token: 0x0200048D RID: 1165
	private class CharacterLorenzo : MiniGameMaze.CharacterBase
	{
		// Token: 0x06002070 RID: 8304 RVA: 0x000F93EC File Offset: 0x000F75EC
		public CharacterLorenzo()
			: base(MiniGameMaze.CharacterID.Lorenzo)
		{
			this.m_fStateTime = 0f;
			this.m_nState = MiniGameMaze.CharacterLorenzo.State.Spawn;
			this.m_fLifeTime = 0f;
			this.m_fTimeSinceShot = 0f;
		}

		// Token: 0x06002071 RID: 8305 RVA: 0x000F9442 File Offset: 0x000F7642
		public override void Reset()
		{
			base.Reset();
			this.m_pathFind.Reset();
			this.m_nState = MiniGameMaze.CharacterLorenzo.State.Spawn;
			this.m_bIsStuckLoreleiKiller = false;
		}

		// Token: 0x06002072 RID: 8306 RVA: 0x000F9463 File Offset: 0x000F7663
		public void ResetLifeTime()
		{
			this.m_fLifeTime = 0f;
		}

		// Token: 0x06002073 RID: 8307 RVA: 0x000F9470 File Offset: 0x000F7670
		public void SetState(MiniGameMaze.CharacterLorenzo.State nState)
		{
			this.m_nState = nState;
			this.m_fStateTime = 0f;
		}

		// Token: 0x06002074 RID: 8308 RVA: 0x000F9484 File Offset: 0x000F7684
		public void ResetPathFinding()
		{
			this.m_pathFind.Reset();
		}

		// Token: 0x04002CD3 RID: 11475
		public MiniGameMaze.CharacterLorenzo.State m_nState;

		// Token: 0x04002CD4 RID: 11476
		public float m_fLifeTime;

		// Token: 0x04002CD5 RID: 11477
		public float m_fTimeSinceShot;

		// Token: 0x04002CD6 RID: 11478
		public bool m_bIsStuckLoreleiKiller;

		// Token: 0x04002CD7 RID: 11479
		public Vector2Int m_vSpawnTileBase = new Vector2Int(-1, -1);

		// Token: 0x04002CD8 RID: 11480
		public MiniGameMaze.PathFindingHelper m_pathFind = new MiniGameMaze.PathFindingHelper(64);

		// Token: 0x02000534 RID: 1332
		public enum State
		{
			// Token: 0x04003005 RID: 12293
			PreSpawn,
			// Token: 0x04003006 RID: 12294
			Spawn,
			// Token: 0x04003007 RID: 12295
			Pathfind,
			// Token: 0x04003008 RID: 12296
			Move,
			// Token: 0x04003009 RID: 12297
			RemoveWall,
			// Token: 0x0400300A RID: 12298
			Respawn
		}
	}

	// Token: 0x0200048E RID: 1166
	private class CharacterRudi : MiniGameMaze.CharacterBase
	{
		// Token: 0x06002075 RID: 8309 RVA: 0x000F9491 File Offset: 0x000F7691
		public CharacterRudi()
			: base(MiniGameMaze.CharacterID.Rudi)
		{
			this.m_nState = MiniGameMaze.CharacterRudi.State.Spawn;
			this.m_fSpawnCountDown = -1f;
			this.m_fSpawnRoamWaitTime = -1f;
			this.m_fTimeSinceSearch = 100f;
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x000F94CF File Offset: 0x000F76CF
		public override void Reset()
		{
			base.Reset();
			this.m_nState = MiniGameMaze.CharacterRudi.State.Idle;
			this.m_fTimeSinceSearch = 100f;
			this.m_pathFind.Reset();
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x000F94F4 File Offset: 0x000F76F4
		public void ResetPathFinding()
		{
			this.m_pathFind.Reset();
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x000F9501 File Offset: 0x000F7701
		public void SetState(MiniGameMaze.CharacterRudi.State nState)
		{
			if (this.m_nState == MiniGameMaze.CharacterRudi.State.Search)
			{
				this.m_fTimeSinceSearch = 0f;
			}
			this.m_nState = nState;
			this.m_fStateTime = 0f;
		}

		// Token: 0x06002079 RID: 8313 RVA: 0x000F952C File Offset: 0x000F772C
		public void BeginRush(int nCurrentX, int nCurrentY, int nTargetX, int nTargetY)
		{
			this.m_pathFind.m_vMoveStartTile.x = nCurrentX;
			this.m_pathFind.m_vMoveStartTile.y = nCurrentY;
			this.m_pathFind.m_vMoveTargetTile.x = nTargetX;
			this.m_pathFind.m_vMoveTargetTile.y = nTargetY;
			this.SetState(MiniGameMaze.CharacterRudi.State.PreRushBark);
		}

		// Token: 0x0600207A RID: 8314 RVA: 0x000F9586 File Offset: 0x000F7786
		public bool CanStartRush()
		{
			return this.m_nState == MiniGameMaze.CharacterRudi.State.Move || this.m_nState == MiniGameMaze.CharacterRudi.State.Idle || this.m_nState == MiniGameMaze.CharacterRudi.State.Search;
		}

		// Token: 0x04002CD9 RID: 11481
		public MiniGameMaze.CharacterRudi.State m_nState;

		// Token: 0x04002CDA RID: 11482
		public MiniGameMaze.PathFindingHelper m_pathFind = new MiniGameMaze.PathFindingHelper(64);

		// Token: 0x04002CDB RID: 11483
		public float m_fSpawnCountDown;

		// Token: 0x04002CDC RID: 11484
		public float m_fSpawnRoamWaitTime;

		// Token: 0x04002CDD RID: 11485
		public float m_fTimeSinceSearch;

		// Token: 0x02000535 RID: 1333
		public enum State
		{
			// Token: 0x0400300C RID: 12300
			Spawn,
			// Token: 0x0400300D RID: 12301
			GotoPlayfieldEntrance,
			// Token: 0x0400300E RID: 12302
			EnterPlayfield,
			// Token: 0x0400300F RID: 12303
			Idle,
			// Token: 0x04003010 RID: 12304
			Move,
			// Token: 0x04003011 RID: 12305
			Search,
			// Token: 0x04003012 RID: 12306
			LoreleiDetectSniff,
			// Token: 0x04003013 RID: 12307
			LoreleiDetect,
			// Token: 0x04003014 RID: 12308
			Sniff,
			// Token: 0x04003015 RID: 12309
			PreRushBark,
			// Token: 0x04003016 RID: 12310
			Rush,
			// Token: 0x04003017 RID: 12311
			CrashIntoWall
		}
	}

	// Token: 0x0200048F RID: 1167
	public class CharacterGhost : MiniGameMaze.CharacterBase
	{
		// Token: 0x0600207B RID: 8315 RVA: 0x000F95A8 File Offset: 0x000F77A8
		public CharacterGhost()
			: base(MiniGameMaze.CharacterID.Ghost)
		{
			this.m_nState = MiniGameMaze.CharacterGhost.State.Spawn;
			this.m_fStateTime = 0f;
			this.m_vGiveUpStart = (this.m_vGiveUpTarget = Vector2.zero);
		}

		// Token: 0x0600207C RID: 8316 RVA: 0x000F95E2 File Offset: 0x000F77E2
		public override void Reset()
		{
			base.Reset();
			this.m_bIsLoreleiStuckKiller = false;
		}

		// Token: 0x0600207D RID: 8317 RVA: 0x000F95F1 File Offset: 0x000F77F1
		public void SetState(MiniGameMaze.CharacterGhost.State nState)
		{
			this.m_nState = nState;
			this.m_fStateTime = 0f;
		}

		// Token: 0x04002CDE RID: 11486
		public MiniGameMaze.CharacterGhost.State m_nState;

		// Token: 0x04002CDF RID: 11487
		public Vector2 m_vGiveUpStart;

		// Token: 0x04002CE0 RID: 11488
		public Vector2 m_vGiveUpTarget;

		// Token: 0x04002CE1 RID: 11489
		public bool m_bIsLoreleiStuckKiller;

		// Token: 0x02000536 RID: 1334
		public enum State
		{
			// Token: 0x04003019 RID: 12313
			Spawn,
			// Token: 0x0400301A RID: 12314
			Chasing,
			// Token: 0x0400301B RID: 12315
			GiveUp
		}
	}

	// Token: 0x02000490 RID: 1168
	private struct Pickup
	{
		// Token: 0x04002CE2 RID: 11490
		public MiniGameMaze.PickupType m_nPickupType;

		// Token: 0x04002CE3 RID: 11491
		public int m_nTileX;

		// Token: 0x04002CE4 RID: 11492
		public int m_nTileY;
	}

	// Token: 0x02000491 RID: 1169
	private struct PlaySessionState
	{
		// Token: 0x0600207E RID: 8318 RVA: 0x000F9608 File Offset: 0x000F7808
		public void Reset()
		{
			this.m_nNumGameplayKeys = 0;
			this.m_nCoffeesSpawned = 0;
			this.m_nNumScoreKeys = 0;
			this.m_nNumScoreCoffee = 0;
			this.m_nNumScoreDisc = 0;
			this.m_nNumScoreEyes = 0;
			this.m_nNumScoreGlasses = 0;
			this.m_nNumScoreRoses = 0;
			this.m_nNumScoreDollars = 0;
			this.m_nNumScoreKilledRenzo = 0;
			this.m_nNumScoreKilledLorenzo = 0;
			this.m_nNumScoreKilledGhost = 0;
			this.m_nNumScoreKilledRudi = 0;
		}

		// Token: 0x04002CE5 RID: 11493
		public int m_nNumGameplayKeys;

		// Token: 0x04002CE6 RID: 11494
		public int m_nCoffeesSpawned;

		// Token: 0x04002CE7 RID: 11495
		public int m_nNumScoreKeys;

		// Token: 0x04002CE8 RID: 11496
		public int m_nNumScoreCoffee;

		// Token: 0x04002CE9 RID: 11497
		public int m_nNumScoreDisc;

		// Token: 0x04002CEA RID: 11498
		public int m_nNumScoreEyes;

		// Token: 0x04002CEB RID: 11499
		public int m_nNumScoreGlasses;

		// Token: 0x04002CEC RID: 11500
		public int m_nNumScoreRoses;

		// Token: 0x04002CED RID: 11501
		public int m_nNumScoreDollars;

		// Token: 0x04002CEE RID: 11502
		public int m_nNumScoreKilledRenzo;

		// Token: 0x04002CEF RID: 11503
		public int m_nNumScoreKilledLorenzo;

		// Token: 0x04002CF0 RID: 11504
		public int m_nNumScoreKilledGhost;

		// Token: 0x04002CF1 RID: 11505
		public int m_nNumScoreKilledRudi;
	}

	// Token: 0x02000492 RID: 1170
	private struct HighScore
	{
		// Token: 0x0600207F RID: 8319 RVA: 0x000F9670 File Offset: 0x000F7870
		public static int Sort(MiniGameMaze.HighScore a, MiniGameMaze.HighScore b)
		{
			if (a.m_nScore > b.m_nScore)
			{
				return -1;
			}
			if (a.m_nScore < b.m_nScore)
			{
				return 1;
			}
			if (a.m_nLevel > b.m_nLevel)
			{
				return -1;
			}
			if (a.m_nLevel < b.m_nLevel)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x04002CF2 RID: 11506
		public int m_nScore;

		// Token: 0x04002CF3 RID: 11507
		public int m_nLevel;

		// Token: 0x04002CF4 RID: 11508
		public static Comparison<MiniGameMaze.HighScore> l_hSorter = new Comparison<MiniGameMaze.HighScore>(MiniGameMaze.HighScore.Sort);
	}

	// Token: 0x02000493 RID: 1171
	public enum PathfindMode
	{
		// Token: 0x04002CF6 RID: 11510
		Normal,
		// Token: 0x04002CF7 RID: 11511
		Lorenzo,
		// Token: 0x04002CF8 RID: 11512
		Flags = 240,
		// Token: 0x04002CF9 RID: 11513
		AllowPartial = 16
	}

	// Token: 0x02000494 RID: 1172
	public enum PathFindMoveResult
	{
		// Token: 0x04002CFB RID: 11515
		Moving,
		// Token: 0x04002CFC RID: 11516
		NextPathIndex,
		// Token: 0x04002CFD RID: 11517
		PathComplete,
		// Token: 0x04002CFE RID: 11518
		MoveBlocked
	}

	// Token: 0x02000495 RID: 1173
	public struct TileCoord
	{
		// Token: 0x06002081 RID: 8321 RVA: 0x000F96D1 File Offset: 0x000F78D1
		public TileCoord(int x, int y)
		{
			this.x = x;
			this.y = y;
		}

		// Token: 0x06002082 RID: 8322 RVA: 0x000F96E1 File Offset: 0x000F78E1
		public void Get(ref Vector2Int vTiles)
		{
			vTiles.x = this.x;
			vTiles.y = this.y;
		}

		// Token: 0x06002083 RID: 8323 RVA: 0x000F96FB File Offset: 0x000F78FB
		public bool Compare(ref MiniGameMaze.TileCoord coord)
		{
			return this.x == coord.x && this.y == coord.y;
		}

		// Token: 0x04002CFF RID: 11519
		public int x;

		// Token: 0x04002D00 RID: 11520
		public int y;
	}

	// Token: 0x02000496 RID: 1174
	private enum ScoreMenuState
	{
		// Token: 0x04002D02 RID: 11522
		Initial,
		// Token: 0x04002D03 RID: 11523
		Dollar,
		// Token: 0x04002D04 RID: 11524
		Roses,
		// Token: 0x04002D05 RID: 11525
		Glasses,
		// Token: 0x04002D06 RID: 11526
		Keys,
		// Token: 0x04002D07 RID: 11527
		Rudi,
		// Token: 0x04002D08 RID: 11528
		Renzo,
		// Token: 0x04002D09 RID: 11529
		Lorenzo,
		// Token: 0x04002D0A RID: 11530
		Ghost,
		// Token: 0x04002D0B RID: 11531
		AddBonus,
		// Token: 0x04002D0C RID: 11532
		BonusAdded,
		// Token: 0x04002D0D RID: 11533
		Done
	}

	// Token: 0x02000497 RID: 1175
	private class ScoreData : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06002084 RID: 8324 RVA: 0x000F971C File Offset: 0x000F791C
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			int num = hBinaryReader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				MiniGameMaze.HighScore highScore = default(MiniGameMaze.HighScore);
				highScore.m_nScore = hBinaryReader.ReadInt32();
				highScore.m_nLevel = hBinaryReader.ReadInt32();
				this.m_hHighScores.Add(highScore);
			}
		}

		// Token: 0x06002085 RID: 8325 RVA: 0x000F976C File Offset: 0x000F796C
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.m_hHighScores.Count);
			int i = 0;
			int count = this.m_hHighScores.Count;
			while (i < count)
			{
				MiniGameMaze.HighScore highScore = this.m_hHighScores[i];
				hBinaryWriter.Write(highScore.m_nScore);
				hBinaryWriter.Write(highScore.m_nLevel);
				i++;
			}
		}

		// Token: 0x04002D0E RID: 11534
		public List<MiniGameMaze.HighScore> m_hHighScores = new List<MiniGameMaze.HighScore>();
	}
}
